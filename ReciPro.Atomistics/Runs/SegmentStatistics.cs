using System.Numerics;
using ReciPro.Atomistics.Numerics;

namespace ReciPro.Atomistics.Runs;

/// <summary>261217Cl 追加 (M5b-1、設計書 §8.12「M5b の統計の仕様」、codex2 I28-D D148・D153・I28-P P146・P147): 1 つの量の推定の状態。
/// 標本なし・平均だけ (最小のブロック長で完成ブロックが 20 未満)・暫定 (SE はあるが 3 段の比較ができない・目安を満たさない)・安定の目安を満たす。
/// 目安は経験的なもので、信頼区間の被覆率の保証ではない</summary>
internal enum EstimateStatus
{
    Unavailable,
    MeanOnly,
    Provisional,
    StabilityCriterionMet,
}

/// <summary>261217Cl 追加 (M5b-1、I28-D D153): 1 つの量の推定。Value は全標本の平均から (非線形の量は平均してから評価)、StandardError は採用した段
/// (完成ブロックが 20 以上の最長のブロック長 BlockLengthSteps) のジャックナイフの SE で、(b, SeThroughStep] の BlockCount 個のブロックから。
/// ShortRatio = SE(L/2)/SE(L/4)・LongRatio = SE(L)/SE(L/2) は同じ時間にそろえた比、LagOneCorrelation は一つ手前の段 (L/2) の除外後の値の隣接相関。
/// ZeroVariance は採用した段の SE が 0 (定数列・ブロック平均だけが定数の列。比は計算しない)</summary>
internal readonly record struct Estimate(double? Value, double? StandardError, EstimateStatus Status, long SampleCount, long BlockLengthSteps, long BlockCount,
    long SeThroughStep, double? LagOneCorrelation = null, double? ShortRatio = null, double? LongRatio = null, bool ZeroVariance = false);

/// <summary>261217Cl 追加 (M5b-1): 1 つの観測の列 (歩と値。歩は区間の (b, 最後の歩] の中で増える順)。同じ標本の列の別の量は歩の配列を共有してよい</summary>
internal readonly record struct SampleChannel(long[] Steps, double[] Values);

/// <summary>261217Cl 追加 (M5b-1、I28-D D148〜D152・I28-P P146〜P149): 区間の標本から、固定長のブロックとジャックナイフで量の平均・SE・安定の目安を求める (読むだけの同期の計算)。
/// ブロックは区間の b から長さ L₀·2ᵏ (L₀ = q·⌈250/q⌉、q は二つの観測間隔の最小公倍数)、ブロック j は (b + jL, b + (j+1)L]、標本の所属は (Step − b − 1)/L、
/// 完成ブロック数は (最後の歩 − b)/L (予定の区間の終わりでなく実際に観測した最後の歩)。量は列ごとの平均の関数 F (線形なら平均そのもの、R_h = |⟨S⟩|² など)。
/// SE はブロック j の時間の標本を全部の列から除いた F₋ⱼ で SE² = (m − 1)/m·Σ(F₋ⱼ − F̄)² (線形の量では通常のブロック平均の SE と同じ)</summary>
internal static class BlockStatistics
{
    /// <summary>261217Cl 追加: 最小のブロック長の目安 (歩)</summary>
    public const long MinimumBlockSteps = 250;

    /// <summary>261217Cl 追加: SE を採る段に要る完成ブロックの数</summary>
    public const int MinimumBlocks = 20;

    /// <summary>261217Cl 追加: SE の比の幅 (両端を含む) と隣接相関の絶対値の上限 (含む)</summary>
    public const double MinimumRatio = 0.80, MaximumRatio = 1.25, MaximumLagOneCorrelation = 0.30;

    /// <summary>261217Cl 追加 (I28-D D150): 最小のブロック長 L₀ = q·⌈250/q⌉ (q = lcm(二つの間隔))。標準の 5・10 歩なら 250</summary>
    public static long BaseBlockLength(int thermodynamicStride, int structuralStride)
    {
        if (thermodynamicStride < 1 || structuralStride < 1) throw new ArgumentOutOfRangeException(nameof(thermodynamicStride), "Strides must be at least one step.");
        long q = checked(thermodynamicStride / (int)BigInteger.GreatestCommonDivisor(thermodynamicStride, structuralStride) * (long)structuralStride);
        return checked(q * ((MinimumBlockSteps + q - 1) / q));
    }

    /// <summary>261217Cl 追加 (I28-D D148・I28-P P147): 3 段の SE (短い・中・長い) と中の段の隣接相関が安定の目安を満たすか
    /// (SE が全部正で有限、比 SE中/SE短・SE長/SE中 がともに 0.80〜1.25、|r₁| ≤ 0.30。NaN は満たさない)</summary>
    public static bool MeetsStabilityCriterion(double shortSe, double middleSe, double longSe, double lagOneCorrelation)
    {
        if (!(shortSe > 0 && middleSe > 0 && longSe > 0 && double.IsFinite(shortSe) && double.IsFinite(middleSe) && double.IsFinite(longSe))) return false;
        double first = middleSe / shortSe, second = longSe / middleSe;
        return first >= MinimumRatio && first <= MaximumRatio && second >= MinimumRatio && second <= MaximumRatio && Math.Abs(lagOneCorrelation) <= MaximumLagOneCorrelation;
    }

    /// <summary>261217Cl 追加: 列の平均の関数 quantity (引数は列ごとの平均) の推定。最初の列の標本数を SampleCount に。
    /// 歩が (b, lastStep] の外・増える順でない・列の長さが合わないときは ArgumentException</summary>
    public static Estimate Evaluate(ReadOnlySpan<SampleChannel> channels, Func<double[], double> quantity, long baseStep, long lastStep, long baseBlockSteps)
    {
        if (channels.Length == 0) throw new ArgumentException("At least one channel is needed.", nameof(channels));
        if (baseBlockSteps < 1) throw new ArgumentOutOfRangeException(nameof(baseBlockSteps), baseBlockSteps, "Blocks must be at least one step long.");
        if (lastStep < baseStep) throw new ArgumentOutOfRangeException(nameof(lastStep), lastStep, "The last step precedes the base step.");
        var c = channels.Length;
        var span = lastStep - baseStep;
        var m0 = span / baseBlockSteps;
        var sampleCount = channels[0].Steps.Length;
        var means = new double[c];
        var empty = false;
        for (var k = 0; k < c; k++)
        {
            var (steps, values) = channels[k];
            if (steps.Length != values.Length) throw new ArgumentException($"Channel {k} has {steps.Length} steps and {values.Length} values.", nameof(channels));
            var previous = baseStep;
            var sum = new CompensatedSum();
            for (var i = 0; i < steps.Length; i++)
            {
                if (steps[i] <= previous || steps[i] > lastStep) throw new ArgumentException($"Channel {k} step {steps[i]} is not in increasing order within ({baseStep}, {lastStep}].", nameof(channels));
                previous = steps[i];
                sum.Add(values[i]);
            }
            empty |= steps.Length == 0;
            means[k] = sum.Value / steps.Length;
        }
        if (empty) return new Estimate(null, null, EstimateStatus.Unavailable, sampleCount, baseBlockSteps, m0, baseStep);
        var value = quantity(means);
        if (m0 < MinimumBlocks) return new Estimate(value, null, EstimateStatus.MeanOnly, sampleCount, baseBlockSteps, m0, baseStep);

        // 最小の長さの完成ブロックの和と個数 (列ごと)
        var blocks = checked((int)m0);
        var sums = new double[blocks * c];
        var counts = new long[blocks * c];
        var region = baseStep + m0 * baseBlockSteps;
        for (var k = 0; k < c; k++)
        {
            var (steps, values) = channels[k];
            var accumulators = new CompensatedSum[blocks];
            for (var i = 0; i < steps.Length && steps[i] <= region; i++)
            {
                var j = (int)((steps[i] - baseStep - 1) / baseBlockSteps);
                accumulators[j].Add(values[i]);
                counts[j * c + k]++;
            }
            for (var j = 0; j < blocks; j++) sums[j * c + k] = accumulators[j].Value;
        }
        // 段ごとに隣の 2 つを足す。採用する段 = 完成ブロックが 20 以上の最長
        var levels = new List<(double[] Sums, long[] Counts, int Blocks)> { (sums, counts, blocks) };
        while (levels[^1].Blocks / 2 >= MinimumBlocks)
        {
            var (s, n, b) = levels[^1];
            var half = b / 2;
            var (s2, n2) = (new double[half * c], new long[half * c]);
            for (var j = 0; j < half; j++)
                for (var k = 0; k < c; k++)
                {
                    s2[j * c + k] = s[2 * j * c + k] + s[(2 * j + 1) * c + k];
                    n2[j * c + k] = n[2 * j * c + k] + n[(2 * j + 1) * c + k];
                }
            levels.Add((s2, n2, half));
        }
        var top = levels.Count - 1;
        var length = baseBlockSteps << top;
        var adopted = levels[top].Blocks;
        var (se, _) = Jackknife(levels[top].Sums, levels[top].Counts, adopted, c, quantity);
        var through = baseStep + adopted * length;
        var zero = se == 0;
        if (top < 2) return new Estimate(value, se, EstimateStatus.Provisional, sampleCount, length, adopted, through, ZeroVariance: zero);
        // 3 段の比較は採用した段の完成ブロックが覆う同じ時間で (中は 2m 個、短いは 4m 個)
        var (middleSe, middle) = Jackknife(levels[top - 1].Sums, levels[top - 1].Counts, 2 * adopted, c, quantity);
        var (shortSe, _) = Jackknife(levels[top - 2].Sums, levels[top - 2].Counts, 4 * adopted, c, quantity);
        var lag = LagOneCorrelation(middle);
        double? Ratio(double a, double b) => b > 0 && double.IsFinite(a / b) ? a / b : null;
        var status = MeetsStabilityCriterion(shortSe, middleSe, se, lag) ? EstimateStatus.StabilityCriterionMet : EstimateStatus.Provisional;
        return new Estimate(value, se, status, sampleCount, length, adopted, through, double.IsFinite(lag) ? lag : null, Ratio(middleSe, shortSe), Ratio(se, middleSe), zero);
    }

    /// <summary>261217Cl 追加: 最初の m 個のブロックのジャックナイフ (SE と、各ブロックを除いた値 F₋ⱼ の列)</summary>
    static (double Se, double[] LeaveOneOut) Jackknife(double[] sums, long[] counts, int m, int c, Func<double[], double> quantity)
    {
        var (total, n) = (new double[c], new long[c]);
        for (var k = 0; k < c; k++)
        {
            var sum = new CompensatedSum();
            for (var j = 0; j < m; j++)
            {
                sum.Add(sums[j * c + k]);
                n[k] += counts[j * c + k];
            }
            total[k] = sum.Value;
        }
        var f = new double[m];
        var means = new double[c];
        for (var j = 0; j < m; j++)
        {
            for (var k = 0; k < c; k++) means[k] = (total[k] - sums[j * c + k]) / (n[k] - counts[j * c + k]);
            f[j] = quantity(means);
        }
        var mean = f.Average();
        var squared = new CompensatedSum();
        foreach (var x in f) squared.Add((x - mean) * (x - mean));
        return (Math.Sqrt((m - 1.0) / m * squared.Value), f);
    }

    /// <summary>261217Cl 追加 (I28-P P147): 隣接相関 r₁ = Corr(x[0..m−2], x[1..m−1]) (ずらした 2 列の Pearson の相関。分散が 0 なら NaN)</summary>
    internal static double LagOneCorrelation(ReadOnlySpan<double> x)
    {
        var m = x.Length - 1;
        if (m < 2) return double.NaN;
        double ma = 0, mb = 0;
        for (var j = 0; j < m; j++) (ma, mb) = (ma + x[j], mb + x[j + 1]);
        (ma, mb) = (ma / m, mb / m);
        double cov = 0, va = 0, vb = 0;
        for (var j = 0; j < m; j++)
        {
            double a = x[j] - ma, b = x[j + 1] - mb;
            (cov, va, vb) = (cov + a * b, va + a * a, vb + b * b);
        }
        return va > 0 && vb > 0 ? cov / Math.Sqrt(va * vb) : double.NaN;
    }
}

/// <summary>261217Cl 追加 (M5b-1、I28-D D152・I28-P P149): 1 つの区間の観測量の推定 (区間の標本を読むだけ。延長の後に作り直せば、同じ b からの同じブロックで続く)。
/// 熱力学: T・原子あたりの K と U・P (標本に圧力が無ければ Unavailable)・V・格子定数 ā。構造: 格子点 RMS = √⟨M⟩、選んだ距離 ⟨d⟩、反射 R_h = |⟨S_h⟩|²
/// (⟨√M⟩・⟨|S|²⟩ とは違う量)。H_eff の傾き・不変の区間の結果と版は M5b-2a</summary>
internal sealed record SegmentStatistics(RunSegment Segment, long BaseStep, long LastStep, Estimate TemperatureK, Estimate KineticPerAtomEv, Estimate PotentialPerAtomEv,
    Estimate PressureEvPerA3, Estimate VolumeA3, Estimate LatticeConstantA, Estimate RmsDisplacementA, Estimate SelectedDistanceA, Estimate R111, Estimate R222, Estimate R200)
{
    /// <summary>261217Cl 追加: 区間の標本と観測の条件 (間隔から最小のブロック長) から</summary>
    public static SegmentStatistics From(SegmentSamples samples, ObservationPlan plan)
    {
        var (b, last) = (samples.BaseStep, samples.LastStep);
        var length = BlockStatistics.BaseBlockLength(plan.ThermodynamicStride, plan.StructuralStride);
        var thermodynamic = samples.Thermodynamic;
        var structural = samples.Structural;
        var ts = thermodynamic.Select(x => x.Step).ToArray();
        var ss = structural.Select(x => x.Step).ToArray();
        Estimate Mean(long[] steps, double[] values) => BlockStatistics.Evaluate([new SampleChannel(steps, values)], m => m[0], b, last, length);
        Estimate Thermo(Func<ThermodynamicSample, double> f) => Mean(ts, thermodynamic.Select(f).ToArray());
        Estimate Intensity(Func<StructuralSample, Complex> f) => BlockStatistics.Evaluate(
            [new SampleChannel(ss, structural.Select(x => f(x).Real).ToArray()), new SampleChannel(ss, structural.Select(x => f(x).Imaginary).ToArray())],
            m => m[0] * m[0] + m[1] * m[1], b, last, length);
        var pressured = thermodynamic.Where(x => x.PressureEvPerA3.HasValue).ToArray();
        return new SegmentStatistics(samples.Segment, b, last, Thermo(x => x.TemperatureK), Thermo(x => x.KineticPerAtomEv), Thermo(x => x.PotentialPerAtomEv),
            Mean(pressured.Select(x => x.Step).ToArray(), pressured.Select(x => x.PressureEvPerA3!.Value).ToArray()), Thermo(x => x.VolumeA3), Thermo(x => x.LatticeConstantA),
            BlockStatistics.Evaluate([new SampleChannel(ss, structural.Select(x => x.MeanSquaredDisplacementA2).ToArray())], m => Math.Sqrt(m[0]), b, last, length),
            Mean(ss, structural.Select(x => x.SelectedDistanceA).ToArray()), Intensity(x => x.S111), Intensity(x => x.S222), Intensity(x => x.S200));
    }
}
