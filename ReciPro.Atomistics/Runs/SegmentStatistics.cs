using System.Numerics;
using ReciPro.Atomistics.Numerics;

namespace ReciPro.Atomistics.Runs;

/// <summary>261217Cl 追加 (M5b-1、設計書 §8.12「M5b の統計の仕様」、codex2 I28-D D148・D153・I28-P P146・P147): 1 つの量の推定の状態。
/// 標本なし (値も無い。数値の異常を含む)・平均だけ (最小のブロック長で完成ブロックが 20 未満、欠測、除外後の値が非有限)・暫定 (SE はあるが 3 段の比較ができない・目安を満たさない)・
/// 安定の目安を満たす。目安は経験的なもので、信頼区間の被覆率の保証ではない。理由は <see cref="EstimateIssue"/></summary>
internal enum EstimateStatus
{
    Unavailable,
    MeanOnly,
    Provisional,
    StabilityCriterionMet,
}

/// <summary>261217Cl 追加 (M5b-1、codex2 I29-D D157〜D159・I29-P P153〜P155): 状態の理由。MissingSamples は完成ブロックの標本数が列の中でそろわない (欠測。SE を出さない)、
/// NonFiniteValue は標本・平均・値が非有限 (値も出さない)、NonFiniteResample は除外後の値か SE が非有限 (SE を出さない)、
/// ZeroVariance は採用した段の SE が 0 (除外後の値がすべて同じ。元の時系列が揺らいでいないことまでは意味しない)</summary>
internal enum EstimateIssue
{
    None,
    MissingSamples,
    NonFiniteValue,
    NonFiniteResample,
    ZeroVariance,
}

/// <summary>261217Cl 追加 (M5b-1、I28-D D153): 1 つの量の推定。Value は全標本の平均から (非線形の量は平均してから評価)、StandardError は採用した段
/// (完成ブロックが 20 以上の最長のブロック長 BlockLengthSteps) のジャックナイフの SE で、(b, SeThroughStep] の BlockCount 個のブロックから。
/// ShortRatio = SE(L/2)/SE(L/4)・LongRatio = SE(L)/SE(L/2) は同じ時間にそろえた比、LagOneCorrelation は一つ手前の段 (L/2) の除外後の値の隣接相関</summary>
internal readonly record struct Estimate(double? Value, double? StandardError, EstimateStatus Status, long SampleCount, long BlockLengthSteps, long BlockCount,
    long SeThroughStep, double? LagOneCorrelation = null, double? ShortRatio = null, double? LongRatio = null, EstimateIssue Issue = EstimateIssue.None)
{
    /// <summary>261217Cl 追加: 採用した段の SE が 0 (定数列・ブロック平均だけが定数の列。分母が 0 の比は計算しない。I30-P P167: LongRatio は 0 になり得る)</summary>
    public bool ZeroVariance => Issue == EstimateIssue.ZeroVariance;
}

/// <summary>261217Cl 追加 (M5b-1): 1 つの観測の列 (歩と値。歩は区間の (b, 最後の歩] の中で増える順)。同じ標本の列の別の量は歩の配列を共有してよい</summary>
internal readonly record struct SampleChannel(long[] Steps, double[] Values);

/// <summary>261217Cl 追加 (M5b-1、I28-D D148〜D152・I28-P P146〜P149): 区間の標本から、固定長のブロックとジャックナイフで量の平均・SE・安定の目安を求める (読むだけの同期の計算)。
/// ブロックは区間の b から長さ L₀·2ᵏ (L₀ = q·⌈250/q⌉、q は二つの観測間隔の最小公倍数)、ブロック j は (b + jL, b + (j+1)L]、標本の所属は (Step − b − 1)/L、
/// 完成ブロック数は (最後の歩 − b)/L (予定の区間の終わりでなく実際に観測した最後の歩)。量は列ごとの平均の関数 F (線形なら平均そのもの、R_h = |⟨S⟩|² など)。
/// SE はブロック j の時間の標本を全部の列から除いた F₋ⱼ で SE² = (m − 1)/m·Σ(F₋ⱼ − F̄)² (線形の量では通常のブロック平均の SE と同じ)。
/// 各列の完成ブロックの標本数は正でそろっていなければならない (I29-D D157・P153: 欠測のブロックを等しい重みで扱わない。列どうしは違ってよい)。
/// 分散と相関は最初の値を引き最大の絶対値で割ってから (I29-D D159・P155: 定数列の丸め・尺度による積のあふれ)</summary>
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
        if (thermodynamicStride < 1) throw new ArgumentOutOfRangeException(nameof(thermodynamicStride), thermodynamicStride, "Strides must be at least one step.");
        if (structuralStride < 1) throw new ArgumentOutOfRangeException(nameof(structuralStride), structuralStride, "Strides must be at least one step.");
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
    /// 歩が (b, lastStep] の外・増える順でない・列の長さが合わない・b が負のときは ArgumentException</summary>
    public static Estimate Evaluate(ReadOnlySpan<SampleChannel> channels, Func<double[], double> quantity, long baseStep, long lastStep, long baseBlockSteps)
    {
        if (channels.Length == 0) throw new ArgumentException("At least one channel is needed.", nameof(channels));
        if (baseBlockSteps < 1) throw new ArgumentOutOfRangeException(nameof(baseBlockSteps), baseBlockSteps, "Blocks must be at least one step long.");
        if (baseStep < 0) throw new ArgumentOutOfRangeException(nameof(baseStep), baseStep, "Steps are not negative."); // I29-D D160
        if (lastStep < baseStep) throw new ArgumentOutOfRangeException(nameof(lastStep), lastStep, "The last step precedes the base step.");
        var c = channels.Length;
        var m0 = (lastStep - baseStep) / baseBlockSteps;
        var sampleCount = channels[0].Steps.Length;
        var means = new double[c];
        var (empty, finite) = (false, true);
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
                finite &= double.IsFinite(values[i]);
                sum.Add(values[i]);
            }
            empty |= steps.Length == 0;
            means[k] = sum.Value / steps.Length;
            finite &= double.IsFinite(means[k]); // 有限の標本の和のあふれ (I29-D D158・P154)
        }
        if (empty) return new Estimate(null, null, EstimateStatus.Unavailable, sampleCount, baseBlockSteps, m0, baseStep);
        var value = finite ? quantity(means) : double.NaN;
        if (!double.IsFinite(value)) return new Estimate(null, null, EstimateStatus.Unavailable, sampleCount, baseBlockSteps, m0, baseStep, Issue: EstimateIssue.NonFiniteValue);

        // 最小の長さの完成ブロックの和と個数 (列ごと)。各列でブロックの標本数が正でそろうこと (I30-D D172: ブロックが 20 未満でも先に検査し、欠測の理由をそろえる)
        var blocks = checked((int)m0);
        var sums = new double[checked(blocks * c)];
        var counts = new long[checked(blocks * c)];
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
            for (var j = 0; j < blocks; j++)
            {
                if (counts[j * c + k] == 0 || counts[j * c + k] != counts[k])
                    return new Estimate(value, null, EstimateStatus.MeanOnly, sampleCount, baseBlockSteps, m0, baseStep, Issue: EstimateIssue.MissingSamples);
                sums[j * c + k] = accumulators[j].Value;
            }
        }
        if (m0 < MinimumBlocks) return new Estimate(value, null, EstimateStatus.MeanOnly, sampleCount, baseBlockSteps, m0, baseStep);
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
        // 261217Cl 変更 (A1a、codex2 I40-D D218・I40-P P198): 段の選び方・SE・3 段の比・隣接相関を、除外後の値の列から作る共有の処理へ (原子ごとの U_iso も同じ判定を通す)
        return FromLeaveOneOut(value, sampleCount, baseBlockSteps, m0, baseStep, (k, m) => Jackknife(levels[k].Sums, levels[k].Counts, m, c, quantity));
        //var top = levels.Count - 1; // 261217Cl 変更前 (ここから FromLeaveOneOut へ移した)
        //var length = baseBlockSteps << top;
        //var adopted = levels[top].Blocks;
        //var (se, _) = Jackknife(levels[top].Sums, levels[top].Counts, adopted, c, quantity);
        //var through = baseStep + adopted * length;
        //if (!double.IsFinite(se)) return new Estimate(value, null, EstimateStatus.MeanOnly, sampleCount, length, adopted, through, Issue: EstimateIssue.NonFiniteResample);
        //var issue = se == 0 ? EstimateIssue.ZeroVariance : EstimateIssue.None;
        //if (top < 2) return new Estimate(value, se, EstimateStatus.Provisional, sampleCount, length, adopted, through, Issue: issue);
        //var (middleSe, middle) = Jackknife(levels[top - 1].Sums, levels[top - 1].Counts, 2 * adopted, c, quantity);
        //var (shortSe, _) = Jackknife(levels[top - 2].Sums, levels[top - 2].Counts, 4 * adopted, c, quantity);
        //var lag = LagOneCorrelation(middle);
        //double? Ratio(double a, double b) => b > 0 && double.IsFinite(a / b) ? a / b : null;
        //var status = MeetsStabilityCriterion(shortSe, middleSe, se, lag) ? EstimateStatus.StabilityCriterionMet : EstimateStatus.Provisional;
        //return new Estimate(value, se, status, sampleCount, length, adopted, through, double.IsFinite(lag) ? lag : null, Ratio(middleSe, shortSe), Ratio(se, middleSe), issue);
    }

    /// <summary>261217Cl 追加 (A1a、codex2 I40-D D218・I40-P P198): 全標本の値 value と、最小の長さ baseBlockSteps の完成ブロックの数 m0 から推定を作る (標本の検査は呼び手)。
    /// 段 k (長さ baseBlockSteps·2ᵏ) の最初の m 個のブロックを 1 つずつ除いた値の列 F₋ⱼ を leaveOneOut(k, m) が返す。採用する段 = 完成ブロックが 20 以上の最長 (m = ⌊m0/2ᵏ⌋)、
    /// SE² = (m − 1)/m·Σ(F₋ⱼ − F̄)²。3 段の比較は採用した段が覆う同じ時間で (中は 2m 個、短いは 4m 個)、隣接相関は中の段の列。列に非有限があれば SE は出さない</summary>
    internal static Estimate FromLeaveOneOut(double value, long sampleCount, long baseBlockSteps, long m0, long baseStep, Func<int, int, double[]> leaveOneOut)
    {
        if (m0 < MinimumBlocks) return new Estimate(value, null, EstimateStatus.MeanOnly, sampleCount, baseBlockSteps, m0, baseStep);
        var top = 0;
        while (m0 >> (top + 1) >= MinimumBlocks) top++;
        var length = baseBlockSteps << top;
        var adopted = checked((int)(m0 >> top));
        static double Se(double[] f)
        {
            foreach (var x in f)
                if (!double.IsFinite(x)) return double.NaN;
            return Math.Sqrt((f.Length - 1.0) / f.Length) * Spread(f, 0, f.Length);
        }
        var se = Se(leaveOneOut(top, adopted));
        var through = baseStep + adopted * length;
        if (!double.IsFinite(se)) return new Estimate(value, null, EstimateStatus.MeanOnly, sampleCount, length, adopted, through, Issue: EstimateIssue.NonFiniteResample);
        var issue = se == 0 ? EstimateIssue.ZeroVariance : EstimateIssue.None;
        if (top < 2) return new Estimate(value, se, EstimateStatus.Provisional, sampleCount, length, adopted, through, Issue: issue);
        var middle = leaveOneOut(top - 1, 2 * adopted);
        var (middleSe, shortSe) = (Se(middle), Se(leaveOneOut(top - 2, 4 * adopted)));
        var lag = LagOneCorrelation(middle);
        double? Ratio(double a, double b) => b > 0 && double.IsFinite(a / b) ? a / b : null;
        var status = MeetsStabilityCriterion(shortSe, middleSe, se, lag) ? EstimateStatus.StabilityCriterionMet : EstimateStatus.Provisional;
        return new Estimate(value, se, status, sampleCount, length, adopted, through, double.IsFinite(lag) ? lag : null, Ratio(middleSe, shortSe), Ratio(se, middleSe), issue);
    }

    /// <summary>261217Cl 追加: 最初の m 個のブロックのジャックナイフで、各ブロックを除いた値 F₋ⱼ の列を返す (非有限が出たらそこで返す)。
    /// 261217Cl 変更 (I41-D D224・I41-P D223): SE は FromLeaveOneOut が F₋ⱼ から求めるので、ここでは求めない (以前は SE を二度計算していた。
    /// 旧: 分散は F₋ⱼ − F₋₀ の補償和の平均で中心化し、最大の絶対値で割ってから二乗する。I29-D D159・P155)</summary>
    //static (double Se, double[] LeaveOneOut) Jackknife(double[] sums, long[] counts, int m, int c, Func<double[], double> quantity) // 261217Cl 変更前
    static double[] Jackknife(double[] sums, long[] counts, int m, int c, Func<double[], double> quantity)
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
            //if (!double.IsFinite(f[j])) return (double.NaN, f); // 261217Cl 変更前
            if (!double.IsFinite(f[j])) return f;
        }
        //return (Math.Sqrt((m - 1.0) / m) * Spread(f, 0, m), f); // 261217Cl 変更前
        return f;
    }

    /// <summary>261217Cl 追加 (I29-D D159・P155): √Σ(xᵢ − x̄)² (x[start..start+count))。最初の値を引いて補償和で平均し、偏差の最大の絶対値で割ってから二乗して戻す
    /// (定数列は正確に 0、尺度 10¹⁰⁰・10⁻¹⁰⁰ でもあふれない)。centered に規格化した偏差 (xᵢ − x̄)/最大 を返す (最大が 0 なら全部 0)</summary>
    //static double Spread(ReadOnlySpan<double> x, int start, int count, Span<double> centered = default) // 261217Cl 変更前
    internal static double Spread(ReadOnlySpan<double> x, int start, int count, Span<double> centered = default) // 261217Cl 変更 (I41-D P204): 原子の tr C の散らばりにも使うので internal に
    {
        var origin = x[start];
        var sum = new CompensatedSum();
        for (var i = 0; i < count; i++) sum.Add(x[start + i] - origin);
        var mean = sum.Value / count;
        var scale = 0.0;
        for (var i = 0; i < count; i++) scale = Math.Max(scale, Math.Abs(x[start + i] - origin - mean));
        if (scale == 0)
        {
            if (!centered.IsEmpty) centered[..count].Clear();
            return 0;
        }
        var squared = new CompensatedSum();
        for (var i = 0; i < count; i++)
        {
            var d = (x[start + i] - origin - mean) / scale;
            if (!centered.IsEmpty) centered[i] = d;
            squared.Add(d * d);
        }
        return scale * Math.Sqrt(squared.Value);
    }

    /// <summary>261217Cl 追加 (I28-P P147): 隣接相関 r₁ = Corr(x[0..m−2], x[1..m−1]) (ずらした 2 列の Pearson の相関。どちらかの分散が 0 なら NaN)。
    /// 261217Cl 変更 (I29-D D159・P155): 2 列をそれぞれ最初の値を引いて中心化し、最大の絶対値で割ってから (尺度によらない)</summary>
    internal static double LagOneCorrelation(ReadOnlySpan<double> x)
    {
        var m = x.Length - 1;
        if (m < 2) return double.NaN;
        Span<double> a = m <= 256 ? stackalloc double[m] : new double[m], b = m <= 256 ? stackalloc double[m] : new double[m];
        if (Spread(x, 0, m, a) == 0 || Spread(x, 1, m, b) == 0) return double.NaN;
        double cov = 0, va = 0, vb = 0;
        for (var j = 0; j < m; j++) (cov, va, vb) = (cov + a[j] * b[j], va + a[j] * a[j], vb + b[j] * b[j]);
        return Math.Clamp(cov / (Math.Sqrt(va) * Math.Sqrt(vb)), -1, 1);
    }
}

/// <summary>261217Cl 追加 (M5b-1、I28-D D152・I28-P P149): 1 つの区間の観測量の推定 (区間の標本を読むだけ。延長の後に作り直せば、同じ b からの同じブロックで続く)。
/// 熱力学: T・原子あたりの K と U・P・V・格子定数 ā。構造: 格子点 RMS = √⟨M⟩、選んだ距離 ⟨d⟩、反射 R_h = |⟨S_h⟩|² (⟨√M⟩・⟨|S|²⟩ とは違う量)。
/// 圧力は標本が全部 null なら Unavailable、一部だけ null なら取得できた標本の平均だけ (MeanOnly・MissingSamples。I29-D D157・P153)</summary>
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
        var pressure = Mean(pressured.Select(x => x.Step).ToArray(), pressured.Select(x => x.PressureEvPerA3!.Value).ToArray());
        if (pressured.Length > 0 && pressured.Length < thermodynamic.Count && pressure.Status != EstimateStatus.Unavailable)
            pressure = new Estimate(pressure.Value, null, EstimateStatus.MeanOnly, pressured.Length, length, (last - b) / length, b, Issue: EstimateIssue.MissingSamples);
        return new SegmentStatistics(samples.Segment, b, last, Thermo(x => x.TemperatureK), Thermo(x => x.KineticPerAtomEv), Thermo(x => x.PotentialPerAtomEv),
            pressure, Thermo(x => x.VolumeA3), Thermo(x => x.LatticeConstantA),
            BlockStatistics.Evaluate([new SampleChannel(ss, structural.Select(x => x.MeanSquaredDisplacementA2).ToArray())], m => Math.Sqrt(m[0]), b, last, length),
            Mean(ss, structural.Select(x => x.SelectedDistanceA).ToArray()), Intensity(x => x.S111), Intensity(x => x.S222), Intensity(x => x.S200));
    }
}
