using System.Numerics;
using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Runs;
using ReciPro.Atomistics.Tests.Fixtures;

namespace ReciPro.Atomistics.Tests.Runs;

/// <summary>261217Cl 追加 (M5b-1、設計書 §8.12「M5b の統計の仕様」、codex2 I28-D D156・I28-P P152): 固定長のブロック・ジャックナイフ・3 段の比・隣接相関・4 つの状態。
/// 定数列・交互列・既知のブロック平均・ブロックの端・段の境 (4,999/5,000・19,999/20,000・39,999/40,000 歩)・端数・閾値・平均してから二乗・直接の除外との一致・
/// 二つの列を結んだ量・AR(1) の有限長の期待値、標準の加熱実験の ā と R₂₂₂ の状態 (LongRunning)</summary>
public class SegmentStatisticsTests(Xunit.Abstractions.ITestOutputHelper output)
{
    /// <summary>(b, b + span] の stride ごとの歩と、その歩の値</summary>
    static SampleChannel Channel(long b, long span, int stride, Func<long, double> value)
    {
        var steps = Enumerable.Range(1, (int)(span / stride)).Select(i => b + (long)i * stride).ToArray();
        return new SampleChannel(steps, steps.Select(s => value(s - b)).ToArray());
    }

    static Estimate Mean(SampleChannel channel, long b, long span, long length = 250) => BlockStatistics.Evaluate([channel], m => m[0], b, b + span, length);

    /// <summary>標準の間隔 5・10 歩の最小のブロック長は 250、一般には lcm を 250 以上へ切り上げた倍数</summary>
    [Theory]
    [InlineData(5, 10, 250)]
    [InlineData(1, 1, 250)]
    [InlineData(7, 3, 252)]
    [InlineData(300, 4, 300)]
    [InlineData(400, 600, 1200)]
    public void BaseBlockLengthIsAMultipleOfBothStrides(int a, int b, long expected) => Assert.Equal(expected, BlockStatistics.BaseBlockLength(a, b));

    /// <summary>定数列 (40,000 歩): 平均は値のまま、SE = 0 で ZeroVariance・暫定 (0/0 の比は計算しない、相関も無い)。
    /// 二進で正確でない値 (0.1・5.3・35.94 K・5.276399659024653 Å) も (I29-D D159・P155: 以前は SE ~10⁻¹⁵ で r₁ = 1、ZeroVariance でなかった)</summary>
    [Theory]
    [InlineData(3.25)]
    [InlineData(0.1)]
    [InlineData(5.3)]
    [InlineData(35.94)]
    [InlineData(59.9)]
    [InlineData(5.276399659024653)]
    public void ConstantSeries(double constant)
    {
        var e = Mean(Channel(7, 40_000, 5, _ => constant), 7, 40_000);
        Assert.Equal((0.0, EstimateStatus.Provisional, true, EstimateIssue.ZeroVariance), (e.StandardError, e.Status, e.ZeroVariance, e.Issue));
        Near.Relative(constant, e.Value!.Value, 1e-15, "mean");
        Assert.Equal((2000L, 20L, 40_007L), (e.BlockLengthSteps, e.BlockCount, e.SeThroughStep));
        Assert.Equal(((double?)null, (double?)null, (double?)null), (e.ShortRatio, e.LongRatio, e.LagOneCorrelation));
    }

    /// <summary>標本ごとの交互列 ±1: 偶数長のブロックでブロック平均がすべて 0、SE = 0 は ZeroVariance で暫定 (安定と誤認しない)</summary>
    [Fact]
    public void AlternatingSeries()
    {
        var e = Mean(Channel(0, 40_000, 5, k => k / 5 % 2 == 0 ? 1 : -1), 0, 40_000);
        Assert.Equal((0.0, 0.0, EstimateStatus.Provisional, true), (e.Value, e.StandardError, e.Status, e.ZeroVariance));
    }

    /// <summary>ブロック j の標本がすべて j (20 ブロック、5,000 歩): 平均 9.5、SE = √(Σ(j − 9.5)²/(20·19)) = √1.75。3 段がそろわないので暫定</summary>
    [Fact]
    public void KnownBlockMeans()
    {
        var e = Mean(Channel(13, 5000, 5, k => (k - 1) / 250), 13, 5000);
        Assert.Equal((EstimateStatus.Provisional, 250L, 20L, 5013L, 1000L), (e.Status, e.BlockLengthSteps, e.BlockCount, e.SeThroughStep, e.SampleCount));
        Near.Relative(9.5, e.Value!.Value, 1e-15, "mean");
        Near.Relative(Math.Sqrt(1.75), e.StandardError!.Value, 1e-13, "SE");
    }

    /// <summary>区間内の 250 歩目はブロック 0、5,000 歩目はブロック 19 (b = 7)。ブロック 19 の最後の標本だけを 1,000 にすると、ブロック平均は 19 番だけ 20</summary>
    [Fact]
    public void BlockBoundaryBelongsToPreviousBlock()
    {
        var e = Mean(Channel(7, 5000, 5, k => k == 5000 ? 1000 : 0), 7, 5000);
        var expected = Math.Sqrt(Enumerable.Range(0, 20).Select(j => j == 19 ? 20.0 : 0).Select(x => (x - 1) * (x - 1)).Sum() / (20 * 19));
        Near.Relative(expected, e.StandardError!.Value, 1e-13, "SE");
        var first = Mean(Channel(7, 5000, 5, k => k == 245 ? -1000 : k == 250 ? 1000 : 0), 7, 5000);
        Assert.Equal(0.0, first.StandardError); // 245・250 歩目はともにブロック 0 (250 歩目がブロック 1 へずれると 0 にならない)
    }

    /// <summary>段の境: 4,999 歩は 19 ブロックで平均だけ、5,000 歩で SE (250 歩)。19,999 歩は 500 歩の段で 3 段がそろわず、20,000 歩で 1,000 歩の段と比。
    /// 39,999 歩は 1,000 歩、40,000 歩で 2,000 歩の段</summary>
    [Theory]
    [InlineData(4999, true, 250, 19, false)]
    [InlineData(5000, false, 250, 20, false)]
    [InlineData(19_999, false, 500, 39, false)]
    [InlineData(20_000, false, 1000, 20, true)]
    [InlineData(39_999, false, 1000, 39, true)]
    [InlineData(40_000, false, 2000, 20, true)]
    public void LevelBoundaries(long span, bool meanOnly, long length, long blocks, bool compared)
    {
        var random = new Random(261217);
        var values = Enumerable.Range(0, 20_000).Select(_ => random.NextDouble()).ToArray();
        var e = Mean(Channel(0, span, 5, k => values[(k - 1) / 5]), 0, span);
        output.WriteLine($"{span}: {e}");
        Assert.Equal((length, blocks), (e.BlockLengthSteps, e.BlockCount));
        Assert.Equal(compared, e.ShortRatio.HasValue && e.LongRatio.HasValue && e.LagOneCorrelation.HasValue);
        Assert.Equal(meanOnly, e.StandardError is null);
        if (meanOnly) Assert.Equal(EstimateStatus.MeanOnly, e.Status);
        else if (!compared) Assert.Equal(EstimateStatus.Provisional, e.Status); // 比べる段がそろわなければ暫定
        else Assert.Equal(BlockStatistics.MeetsStabilityCriterion(e.StandardError!.Value / e.LongRatio!.Value / e.ShortRatio!.Value,
            e.StandardError.Value / e.LongRatio.Value, e.StandardError.Value, e.LagOneCorrelation!.Value), e.Status == EstimateStatus.StabilityCriterionMet);
    }

    /// <summary>3 段の手計算 (b + 23,700 歩、250 歩のブロック j の標本はすべて yⱼ、端の 200 歩は 100): 採用は 1,000 歩・23 ブロック、
    /// 比べる 3 段は同じ (b, b + 23,000] にそろえる (500 歩の段は自分の完成ブロック 47 個でなく 46 個、250 歩は 94 個でなく 92 個)。
    /// SE は各段のブロック平均の SE、隣接相関は 500 歩の段のブロック平均の列の Pearson、平均は端も含む全標本</summary>
    [Fact]
    public void ThreeLevelsMatchHandComputation()
    {
        var y = Enumerable.Range(0, 94).Select(j => Math.Sin(0.7 * j) + 0.3 * (j % 3)).ToArray();
        var e = Mean(Channel(11, 23_700, 5, k => k > 23_500 ? 100 : y[(k - 1) / 250]), 11, 23_700);
        double[] Merge(int width) => Enumerable.Range(0, 92 / width).Select(i => y.Skip(i * width).Take(width).Average()).ToArray();
        double Se(double[] x) => Math.Sqrt(x.Sum(v => (v - x.Average()) * (v - x.Average())) / (x.Length * (x.Length - 1.0)));
        var (s, m, l) = (Merge(1), Merge(2), Merge(4));
        var lag = BlockStatistics.LagOneCorrelation(m);
        Assert.Equal((1000L, 23L, 23_011L, 4740L), (e.BlockLengthSteps, e.BlockCount, e.SeThroughStep, e.SampleCount));
        Near.Relative(Se(l), e.StandardError!.Value, 1e-12, "SE(1000)");
        Near.Relative(Se(m) / Se(s), e.ShortRatio!.Value, 1e-12, "ratio 1");
        Near.Relative(Se(l) / Se(m), e.LongRatio!.Value, 1e-12, "ratio 2");
        Near.Relative(lag, e.LagOneCorrelation!.Value, 1e-11, "r1");
        Near.Relative((50 * y.Sum() + 40 * 100.0) / 4740, e.Value!.Value, 1e-14, "mean");
        Assert.Equal(BlockStatistics.MeetsStabilityCriterion(Se(s), Se(m), Se(l), lag) ? EstimateStatus.StabilityCriterionMet : EstimateStatus.Provisional, e.Status);
        output.WriteLine($"{e}");
    }

    /// <summary>端数 (b + 5,123 歩まで): 平均は全標本、SE は完成した (b, b + 5,000] だけ (5,000 歩で切った列と同じ SE)</summary>
    [Fact]
    public void IncompleteTail()
    {
        var random = new Random(17);
        var values = Enumerable.Range(0, 2000).Select(_ => random.NextDouble()).ToArray();
        var full = Mean(Channel(3, 5123, 5, k => values[(k - 1) / 5]), 3, 5123);
        var cut = Mean(Channel(3, 5000, 5, k => values[(k - 1) / 5]), 3, 5000);
        Near.Relative(values.Take(1024).Average(), full.Value!.Value, 1e-14, "mean of every sample");
        Assert.Equal(cut.StandardError, full.StandardError);
        Assert.Equal((5003L, 1024L), (full.SeThroughStep, full.SampleCount));
    }

    /// <summary>安定の目安: 比は 0.80・1.25 を含み、その外は満たさない。|r₁| = 0.30 は含み、負の相関も絶対値で。0・NaN・∞ は満たさない</summary>
    [Fact]
    public void RatioAndCorrelationThresholds()
    {
        Assert.True(BlockStatistics.MeetsStabilityCriterion(1, 1.25, 1.25 * 1.25, 0.30));
        Assert.True(BlockStatistics.MeetsStabilityCriterion(1, 0.8, 0.8 * 0.8, -0.30));
        Assert.False(BlockStatistics.MeetsStabilityCriterion(1, Math.BitIncrement(1.25), 1.3, 0));
        Assert.False(BlockStatistics.MeetsStabilityCriterion(1, 1, Math.BitIncrement(1.25), 0));
        Assert.False(BlockStatistics.MeetsStabilityCriterion(1, Math.BitDecrement(0.8), 0.7, 0));
        Assert.False(BlockStatistics.MeetsStabilityCriterion(1, 1, 1, Math.BitIncrement(0.30)));
        Assert.False(BlockStatistics.MeetsStabilityCriterion(1, 1, 1, -Math.BitIncrement(0.30)));
        Assert.False(BlockStatistics.MeetsStabilityCriterion(1, 1, 1, double.NaN));
        Assert.False(BlockStatistics.MeetsStabilityCriterion(0, 0, 0, 0));
        Assert.False(BlockStatistics.MeetsStabilityCriterion(1, double.PositiveInfinity, double.PositiveInfinity, 0));
        Assert.Equal(-1, BlockStatistics.LagOneCorrelation([1, -1, 1, -1, 1, -1]), 12);
        Assert.True(double.IsNaN(BlockStatistics.LagOneCorrelation([2, 2, 2, 2])));
    }

    /// <summary>261217Cl 追加 (I29-D D161・P157): 隣接相関の手計算 ([1, 2, 4, 3, 8] は 14/√1660、[1, 2, 4, 8, 16] は 1、[1, 2, 3, 2, 1] は 0、定数 0.1 は定義なし)。
    /// 正の定数倍 (10⁻¹⁰⁰・10¹⁰⁰) で相関も推定の状態も変わらない (以前は 10¹⁰⁰ で積があふれて r₁ = 0 になり、暫定が目安を満たすに変わった)</summary>
    [Fact]
    public void LagOneCorrelationIsExactAndScaleFree()
    {
        Assert.Equal(14 / Math.Sqrt(1660), BlockStatistics.LagOneCorrelation([1, 2, 4, 3, 8]), 14);
        Assert.Equal(1, BlockStatistics.LagOneCorrelation([1, 2, 4, 8, 16]), 14);
        Assert.Equal(0, BlockStatistics.LagOneCorrelation([1, 2, 3, 2, 1]), 14);
        Assert.True(double.IsNaN(BlockStatistics.LagOneCorrelation([0.1, 0.1, 0.1, 0.1])));
        var random = new Random(17);
        var levels = Enumerable.Range(0, 80).Select(_ => random.NextDouble()).ToArray();
        var reference = Mean(Channel(0, 40_000, 5, k => levels[(k - 1) / 500]), 0, 40_000);
        Assert.NotNull(reference.LagOneCorrelation);
        foreach (var scale in new[] { 1e-100, 1e100 })
        {
            var x = levels.Select(v => v * scale).ToArray();
            Assert.Equal(BlockStatistics.LagOneCorrelation(levels), BlockStatistics.LagOneCorrelation(x), 12);
            var e = Mean(Channel(0, 40_000, 5, k => x[(k - 1) / 500]), 0, 40_000);
            Assert.Equal(reference.Status, e.Status);
            Assert.Equal(reference.LagOneCorrelation!.Value, e.LagOneCorrelation!.Value, 12);
            Near.Relative(reference.StandardError!.Value * scale, e.StandardError!.Value, 1e-12, "SE");
        }
    }

    /// <summary>261217Cl 追加 (I29-D D157・P153): 欠測。圧力が 40,000 歩で 2 標本だけなら平均だけ (MissingSamples。以前は目安を満たした)、1 標本も同じ、
    /// 一つおきに null (ブロックの標本数はそろう) でも一部が欠ければ平均だけ、全部 null なら Unavailable。一般の列でも、ブロックが 1 つ欠ける・端数にしか標本が無い・2 列の片方だけ欠けるなら SE を出さない</summary>
    [Fact]
    public void MissingSamplesHaveNoStandardError()
    {
        SegmentSamples Pressured(Func<long, double?> pressure)
        {
            var s = new SegmentSamples(RunSegment.LowStatistics, 0, 0) { LastStep = 40_000 };
            for (var k = 5; k <= 40_000; k += 5) s.Thermodynamic.Add(new ThermodynamicSample(k, 30, 0, 0, pressure(k), 1, 5.3, 0));
            return s;
        }
        var plan = new ObservationPlan(5);
        foreach (var pressure in new Func<long, double?>[] { k => k == 5 ? 0 : k == 2005 ? 1 : null, k => k == 5 ? 1 : null, k => k % 10 == 0 ? k % 7 : null })
        {
            var e = SegmentStatistics.From(Pressured(pressure), plan).PressureEvPerA3;
            Assert.Equal((EstimateStatus.MeanOnly, EstimateIssue.MissingSamples, (double?)null), (e.Status, e.Issue, e.StandardError));
            Assert.NotNull(e.Value);
        }
        Assert.Equal(EstimateStatus.Unavailable, SegmentStatistics.From(Pressured(_ => null), plan).PressureEvPerA3.Status);
        Assert.Equal(EstimateStatus.Provisional, SegmentStatistics.From(Pressured(k => k % 7), plan).PressureEvPerA3.Status);

        var gap = Channel(0, 40_000, 5, k => k % 3);
        var kept = Enumerable.Range(0, gap.Steps.Length).Where(i => gap.Steps[i] is <= 6000 or > 8000).ToArray();
        var missing = new SampleChannel(kept.Select(i => gap.Steps[i]).ToArray(), kept.Select(i => gap.Values[i]).ToArray());
        Assert.Equal(EstimateIssue.MissingSamples, Mean(missing, 0, 40_000).Issue);
        Assert.Equal(EstimateIssue.MissingSamples, Mean(new SampleChannel([5001, 5002], [1, 2]), 0, 5002, 250).Issue);
        Assert.Equal(EstimateIssue.MissingSamples, BlockStatistics.Evaluate([gap, missing], m => m[0] * m[1], 0, 40_000, 250).Issue);
        Assert.Equal(EstimateIssue.None, BlockStatistics.Evaluate([gap, Channel(0, 40_000, 10, k => k % 7)], m => m[0] * m[1], 0, 40_000, 250).Issue);
        // I30-D D172: 完成ブロックが 20 未満でも欠測の理由をそろえる (500 歩・2 ブロックに歩 5・10 だけ)。欠けなければ理由なし
        Assert.Equal((EstimateStatus.MeanOnly, EstimateIssue.MissingSamples), (Mean(new SampleChannel([5, 10], [1, 2]), 0, 500, 250).Status, Mean(new SampleChannel([5, 10], [1, 2]), 0, 500, 250).Issue));
        Assert.Equal((EstimateStatus.MeanOnly, EstimateIssue.None), (Mean(Channel(0, 500, 5, k => k % 3), 0, 500, 250).Status, Mean(Channel(0, 500, 5, k => k % 3), 0, 500, 250).Issue));
    }

    /// <summary>261217Cl 追加 (I29-D D158・P154): 端数の標本に NaN、または有限の 2 標本 (10³⁰⁸) の和があふれると、値も SE も出さない (Unavailable・NonFiniteValue。
    /// 以前は完成ブロックの SE だけで目安を満たした)。除外後の値だけが非有限なら SE を出さない (MeanOnly・NonFiniteResample)。負の b は ArgumentOutOfRangeException</summary>
    [Fact]
    public void NonFiniteValueIsUnavailable()
    {
        var random = new Random(0);
        var values = Enumerable.Range(0, 8002).Select(_ => random.NextDouble()).ToArray();
        var nan = Mean(Channel(0, 40_005, 5, k => k <= 40_000 ? values[(k - 1) / 5] : double.NaN), 0, 40_005);
        var overflow = Mean(Channel(0, 40_010, 5, k => k <= 40_000 ? values[(k - 1) / 5] : 1e308), 0, 40_010);
        foreach (var e in new[] { nan, overflow })
            Assert.Equal((EstimateStatus.Unavailable, EstimateIssue.NonFiniteValue, (double?)null, (double?)null), (e.Status, e.Issue, e.Value, e.StandardError));
        var resample = BlockStatistics.Evaluate([Channel(0, 5000, 5, k => (k - 1) / 250 == 3 ? 1.0 : 0)], m => 1 / m[0], 0, 5000, 250); // 全体は 1/0.05、ブロック 3 を除くと 1/0
        Assert.Equal((EstimateStatus.MeanOnly, EstimateIssue.NonFiniteResample), (resample.Status, resample.Issue));
        Assert.Throws<ArgumentOutOfRangeException>(() => Mean(new SampleChannel([1], [1.0]), -1, 1));
        Assert.Equal("structuralStride", Assert.Throws<ArgumentOutOfRangeException>(() => BlockStatistics.BaseBlockLength(5, 0)).ParamName);
    }

    /// <summary>平均してから評価: M = 1, 9 の交互で RMS = √5 (⟨√M⟩ = 2 ではない)、S = +0.5, −0.5 の交互で R = 0 (⟨|S|²⟩ = 0.25 ではない)。
    /// 圧力の無い標本だけなら P は Unavailable、他の量はそのまま</summary>
    [Fact]
    public void ComplexMeanBeforeSquaring()
    {
        var samples = new SegmentSamples(RunSegment.LowStatistics, 100, 0) { LastStep = 100 + 5000 };
        for (var k = 5; k <= 5000; k += 5)
            samples.Thermodynamic.Add(new ThermodynamicSample(100 + k, 30, 0.01, -0.07, null, 15_000, 5.3, 0));
        for (var k = 10; k <= 5000; k += 10)
        {
            var odd = k / 10 % 2 == 1;
            samples.Structural.Add(new StructuralSample(100 + k, odd ? 1 : 9, 3.7, new Complex(odd ? 0.5 : -0.5, 0), new Complex(0.25, odd ? 0.25 : -0.25), Complex.One));
        }
        var s = SegmentStatistics.From(samples, new ObservationPlan(5));
        Near.Relative(Math.Sqrt(5), s.RmsDisplacementA.Value!.Value, 1e-15, "RMS");
        Assert.Equal(0.0, s.R111.Value);
        Near.Relative(0.0625, s.R222.Value!.Value, 1e-15, "R222");
        Assert.Equal(1.0, s.R200.Value);
        Assert.Equal(EstimateStatus.Unavailable, s.PressureEvPerA3.Status);
        Assert.Equal((30.0, EstimateStatus.Provisional, 1000L), (s.TemperatureK.Value, s.TemperatureK.Status, s.TemperatureK.SampleCount));
        Assert.Equal((EstimateStatus.Provisional, 500L), (s.R111.Status, s.R111.SampleCount));
    }

    /// <summary>非線形の量 (R = |⟨S⟩|²) のジャックナイフが、ブロック j の時間の標本を実際に除いて全標本から計算し直した値と一致する (乱数の複素列、6,123 歩)</summary>
    [Fact]
    public void JackknifeMatchesDirectDeletion()
    {
        var random = new Random(5);
        var (steps, re, im) = (new List<long>(), new List<double>(), new List<double>());
        for (long k = 10; k <= 6123; k += 10) steps.Add(k);
        foreach (var _ in steps) { re.Add(0.6 + 0.3 * random.NextDouble()); im.Add(0.2 * random.NextDouble() - 0.05); }
        var e = BlockStatistics.Evaluate([new SampleChannel([.. steps], [.. re]), new SampleChannel([.. steps], [.. im])], m => m[0] * m[0] + m[1] * m[1], 0, 6123, 250);
        var f = new double[24];
        for (var j = 0; j < 24; j++)
        {
            var keep = Enumerable.Range(0, steps.Count).Where(i => steps[i] <= 6000 && (steps[i] - 1) / 250 != j).ToArray();
            var (a, b) = (keep.Average(i => re[i]), keep.Average(i => im[i]));
            f[j] = a * a + b * b;
        }
        var se = Math.Sqrt(23.0 / 24 * f.Sum(x => (x - f.Average()) * (x - f.Average())));
        Assert.Equal((EstimateStatus.Provisional, 250L, 24L), (e.Status, e.BlockLengthSteps, e.BlockCount));
        Near.Relative(se, e.StandardError!.Value, 1e-11, "SE");
        Near.Relative(re.Average() * re.Average() + im.Average() * im.Average(), e.Value!.Value, 1e-14, "value");
    }

    /// <summary>二つの列 (5 歩ごとの a と 10 歩ごとの S) を結ぶ量 a²·ln(R) で、ブロック j を除くときは両方の列から同じ時間を除く (直接の除外と一致)</summary>
    [Fact]
    public void CoupledJackknife()
    {
        var random = new Random(11);
        var a = Channel(0, 5000, 5, k => 5.3 + 0.01 * Math.Sin(k / 400.0) + 0.002 * random.NextDouble());
        var s = Channel(0, 5000, 10, k => 0.8 + 0.05 * Math.Cos(k / 300.0) + 0.01 * random.NextDouble());
        double F(double am, double sm) => am * am * Math.Log(sm * sm);
        var e = BlockStatistics.Evaluate([a, s], m => F(m[0], m[1]), 0, 5000, 250);
        var f = Enumerable.Range(0, 20).Select(j =>
        {
            double Keep(SampleChannel c) => Enumerable.Range(0, c.Steps.Length).Where(i => (c.Steps[i] - 1) / 250 != j).Average(i => c.Values[i]);
            return F(Keep(a), Keep(s));
        }).ToArray();
        var se = Math.Sqrt(19.0 / 20 * f.Sum(x => (x - f.Average()) * (x - f.Average())));
        Near.Relative(se, e.StandardError!.Value, 1e-10, "SE");
        Assert.Equal(1000L, e.SampleCount);
    }

    /// <summary>AR(1) (定常、分散 1) を n 標本ずつ m = 20 ブロックにした SE² の平均が、有限長の期待値 E[SE²] = [V(n) − V(mn)]/(m − 1)
    /// (V(n) = [n + 2Σₖ(n − k)φᵏ]/n²。ブロック間の相関が残っても成り立つ) と、系列間の平均の SE の 5 倍の中で一致する (固定 seed の 4,096 系列)</summary>
    [Theory]
    [InlineData(0.0)]
    [InlineData(0.5)]
    [InlineData(0.9)]
    [InlineData(0.99)]
    public void AutoregressiveExpectation(double phi)
    {
        const int n = 50, m = 20, series = 4096;
        double V(int len)
        {
            double sum = len, p = 1;
            for (var k = 1; k < len; k++) { p *= phi; sum += 2 * (len - k) * p; }
            return sum / ((double)len * len);
        }
        var expected = (V(n) - V(m * n)) / (m - 1);
        var random = new Random(261217 + (int)(phi * 100));
        double Gauss() => Math.Sqrt(-2 * Math.Log(1 - random.NextDouble())) * Math.Cos(2 * Math.PI * random.NextDouble());
        var steps = Enumerable.Range(1, m * n).Select(i => (long)i).ToArray();
        var se2 = new double[series];
        for (var r = 0; r < series; r++)
        {
            var x = new double[m * n];
            x[0] = Gauss();
            for (var i = 1; i < x.Length; i++) x[i] = phi * x[i - 1] + Math.Sqrt(1 - phi * phi) * Gauss();
            var e = BlockStatistics.Evaluate([new SampleChannel(steps, x)], v => v[0], 0, m * n, n);
            Assert.Equal((n * 1L, 20L), (e.BlockLengthSteps, e.BlockCount));
            se2[r] = e.StandardError!.Value * e.StandardError.Value;
        }
        var mean = se2.Average();
        var sem = Math.Sqrt(se2.Sum(v => (v - mean) * (v - mean)) / (series - 1) / series);
        output.WriteLine($"phi {phi}: mean SE² {mean:E6} expected {expected:E6} ({(mean - expected) / sem:F2} SEM)");
        Assert.InRange(mean, expected - 5 * sem, expected + 5 * sem);
    }

    /// <summary>261217Cl 追加 (M5b-2a、D154・P150): 既知の直線の H_eff (b = 1,000、傾き 2×10⁻⁷ ps⁻¹、区間 5,003 歩で間隔 5 で割り切れない) の傾き・終点差・時間。
    /// 終点差は最後の歩の累計から (最後の標本 5,000 歩ではない)。標本が 1 つなら傾きは null。
    /// 261217Cl 追加 (I29-P P159): b = 2⁵⁴ でも同じ (Step − b を long で取る。double にしてから引くと歩が 4 の倍数に丸まる)。
    /// 261217Cl 追加 (I30-D D177・I30-P P166): 2 標本 (b + 5・b + 10 で累計 5・10、N = 1・ε = 1・Δt = 1,000 fs) の傾きは 1 ps⁻¹・傾き × 時間 10
    /// (平均の時刻の側だけ double で引くと b = 2⁵⁴ で 0.735 になる)</summary>
    [Theory]
    [InlineData(1000L)]
    [InlineData(1L << 54)]
    public void KnownLinearDrift(long b)
    {
        const int n = 500;
        const double epsilon = 0.0104, dt = 4.3, slope = 2e-7, baseDrift = 0.3;
        double Drift(long k) => baseDrift + slope * (k * dt / 1000) * n * epsilon;
        var samples = new SegmentSamples(RunSegment.HighStatistics, b, baseDrift) { LastStep = b + 5003, LastDriftEv = Drift(5003) };
        for (var k = 5; k <= 5003; k += 5) samples.Thermodynamic.Add(new ThermodynamicSample(b + k, 50, 0, 0, 0, 1, 1, Drift(k)));
        var d = DriftDiagnostic.From(samples, n, epsilon, dt);
        Near.Relative(5003 * dt / 1000, d.DurationPs!.Value, 1e-15, "duration");
        Near.Relative(slope * 5003 * dt / 1000, d.EndpointPerAtomEpsilon!.Value, 1e-9, "endpoint");
        Near.Relative(slope, d.SlopePerPs!.Value, 1e-9, "slope");
        Near.Relative(slope * 5003 * dt / 1000, d.SlopeTimesDuration!.Value, 1e-9, "slope × duration");
        var single = new SegmentSamples(RunSegment.LowStatistics, 0, 0) { LastStep = 7, LastDriftEv = 1e-3 };
        single.Thermodynamic.Add(new ThermodynamicSample(5, 50, 0, 0, 0, 1, 1, 5e-4));
        Assert.Equal(new DriftDiagnostic(1e-3 / (n * epsilon), null, null, 7 * dt / 1000), DriftDiagnostic.From(single, n, epsilon, dt));
        var two = new SegmentSamples(RunSegment.HighStatistics, b, 0) { LastStep = b + 10, LastDriftEv = 10 };
        two.Thermodynamic.Add(new ThermodynamicSample(b + 5, 50, 0, 0, 0, 1, 1, 5));
        two.Thermodynamic.Add(new ThermodynamicSample(b + 10, 50, 0, 0, 0, 1, 1, 10));
        Assert.Equal(new DriftDiagnostic(10, 1, 10, 10), DriftDiagnostic.From(two, 1, 1, 1000));
    }

    /// <summary>261217Cl 追加 (I30-D D175・I30-P P165): 漂いの診断の非有限は null (Nε のあふれ、終点差のあふれ、有限の傾きと時間の積のあふれ)</summary>
    [Fact]
    public void NonFiniteDriftIsNull()
    {
        var overflowScale = new SegmentSamples(RunSegment.LowStatistics, 0, 0) { LastStep = 10, LastDriftEv = 1e308 };
        Assert.Equal(new DriftDiagnostic(null, null, null, 0.01), DriftDiagnostic.From(overflowScale, 2, 1e308, 1));
        var overflowEndpoint = new SegmentSamples(RunSegment.LowStatistics, 0, -1e308) { LastStep = 10, LastDriftEv = 1e308 };
        Assert.Null(DriftDiagnostic.From(overflowEndpoint, 1, 1e308, 1).EndpointPerAtomEpsilon);
        var overflowProduct = new SegmentSamples(RunSegment.LowStatistics, 0, 0) { LastStep = 10, LastDriftEv = 5e307 };
        overflowProduct.Thermodynamic.Add(new ThermodynamicSample(5, 50, 0, 0, 0, 1, 1, -5e307));
        overflowProduct.Thermodynamic.Add(new ThermodynamicSample(10, 50, 0, 0, 0, 1, 1, 5e307));
        Assert.Equal(new DriftDiagnostic(5e307, 1e308, null, 2), DriftDiagnostic.From(overflowProduct, 1, 1, 200));
    }

    /// <summary>261217Cl 追加 (M5b-2b、P151): 平衡化の診断。b = 0・最後の歩 10,000 の区間で、窓は (5,000, 10,000] を 7,500 で前後半に分ける
    /// (前半 T = 33・a = 5.30、後半 T = 35・a = 5.33、窓の外 (5,000 歩まで) は T = 100 で数えない)。目標 30 K に対し偏り 0.1333…・T の差 0.0666…・a の差 0.03/5.315。
    /// 区間が窓より短ければ区間全体を半分に</summary>
    [Fact]
    public void EquilibrationDiagnosticUsesTheLastWindow()
    {
        var samples = new SegmentSamples(RunSegment.LowEquilibration, 0, 0) { LastStep = 10_000 };
        for (var k = 5; k <= 10_000; k += 5)
            samples.Thermodynamic.Add(new ThermodynamicSample(k, k <= 5000 ? 100 : k <= 7500 ? 33 : 35, 0, 0, 0, 1, k <= 7500 ? 5.30 : 5.33, 0));
        var d = EquilibrationDiagnostic.From(samples, 30);
        Assert.Equal(5000L, d.WindowSteps);
        Near.Relative(34.0 / 30 - 1, d.TemperatureDeviation!.Value, 1e-13, "deviation");
        Near.Relative(2.0 / 30, d.TemperatureChange!.Value, 1e-13, "T change");
        Near.Relative(0.03 / 5.315, d.LatticeChange!.Value, 1e-10, "a change"); // (ā後 − ā前)/ā窓 (I29-P P161) // 平均の丸め (~1e-15) が差 0.0057 で約 180 倍に
        Assert.True(d.Flagged && d.IsDiagnosable);
        var drifting = new SegmentSamples(RunSegment.LowEquilibration, 0, 0) { LastStep = 10_000 };
        for (var k = 5; k <= 10_000; k += 5) drifting.Thermodynamic.Add(new ThermodynamicSample(k, k <= 7500 ? 29 : 31, 0, 0, 0, 1, 5.3, 0));
        var dt = EquilibrationDiagnostic.From(drifting, 30);
        Near.Relative(2.0 / 30, dt.TemperatureChange!.Value, 1e-13, "T change only");
        Assert.False(dt.Flagged); // 候補 A: 前後半の T の差 (6.7 %) は記録だけ (I29-P P161)
        var shortSegment = new SegmentSamples(RunSegment.HighEquilibration, 100, 0) { LastStep = 107 };
        shortSegment.Thermodynamic.Add(new ThermodynamicSample(105, 30.3, 0, 0, 0, 1, 5.3, 0));
        var s = EquilibrationDiagnostic.From(shortSegment, 30);
        Assert.Equal((7L, (double?)null, (double?)null), (s.WindowSteps, s.TemperatureChange, s.LatticeChange));
        Near.Relative(0.01, s.TemperatureDeviation!.Value, 1e-13, "deviation");
        Assert.False(s.Flagged || s.IsDiagnosable); // 前後半がそろわない: 診断できない (印は立てない)
        var farOff = new SegmentSamples(RunSegment.HighEquilibration, 100, 0) { LastStep = 107 };
        farOff.Thermodynamic.Add(new ThermodynamicSample(105, 15, 0, 0, 0, 1, 5.3, 0));
        var f = EquilibrationDiagnostic.From(farOff, 60);
        Assert.Equal(-0.75, f.TemperatureDeviation);
        Assert.False(f.Flagged || f.IsDiagnosable); // I30-D D170・I30-P P163: 標本 1 つの B_T (−75 %) だけで印を立てない
    }

    /// <summary>261217Cl 追加 (I30-D D170・D171・I30-P P163・P164): 平衡化の診断の境目と非有限。前半 (5,000, 7,500]・後半 (7,500, 10,000] に定数を置く。
    /// 目標 20 K に 21・19 K はちょうど ±5 % で印なし (100 K に 95・105 K も)。目標と同じ定数列 (35.94 K) は B_T = D_T = 0 ちょうど。
    /// a は 399/64 → 401/64 Å で D_a = 0.005 ちょうど (印なし)。T・a の NaN は診断できず印なし。値を直接与えた NaN・∞ も同じ。
    /// 261217Cl 変更 (I31-P・I31-D D185、I32-D D192 で旧い「1 ulp 外で印あり」を除いた): 目安は丸めの範囲 (相対 10⁻¹²) まで通す。目安からの相対 10⁻⁹ 外で印あり、10⁻¹³ 外は印なし。
    /// 平均の丸めで外へ出ていた例 (T₀ = 35.334 に 37.1007 K、a 4.8587028 → 4.8830572 Å、前半 5 Å × 400・4.9375 Å × 100 と後半 5 Å × 400・5.0625 Å × 100) は印なし</summary>
    [Fact]
    public void EquilibrationDiagnosticBoundaries()
    {
        static EquilibrationDiagnostic Diagnose(double target, double t1, double t2, double a1 = 5.3, double a2 = 5.3)
        {
            var samples = new SegmentSamples(RunSegment.LowEquilibration, 0, 0) { LastStep = 10_000 };
            for (var k = 5; k <= 10_000; k += 5)
                samples.Thermodynamic.Add(new ThermodynamicSample(k, k <= 5000 ? 1000 : k <= 7500 ? t1 : t2, 0, 0, 0, 1, k <= 7500 ? a1 : a2, 0));
            return EquilibrationDiagnostic.From(samples, target);
        }
        foreach (var (target, t, deviation) in new[] { (20.0, 21.0, 0.05), (20, 19, -0.05), (100, 105, 0.05), (100, 95, -0.05) })
        {
            var d = Diagnose(target, t, t);
            Assert.Equal((deviation, 0.0, 0.0, true, false), (d.TemperatureDeviation!.Value, d.TemperatureChange!.Value, d.LatticeChange!.Value, d.IsDiagnosable, d.Flagged));
            var (beyond, within) = (t + (t - target) * 1e-9, t + (t - target) * 1e-13);
            Assert.True(Diagnose(target, beyond, beyond).Flagged, $"{beyond:R} K against {target} K");
            Assert.False(Diagnose(target, within, within).Flagged, $"{within:R} K against {target} K");
        }
        var rounded = Diagnose(35.334, 37.1007, 37.1007); // I31-P: 20T = 21T₀ が double で成り立つ
        Near.Relative(0.05, rounded.TemperatureDeviation!.Value, 1e-14, "rounded deviation");
        Assert.False(rounded.Flagged);
        var roundedLattice = Diagnose(20, 20, 20, 4.8587028, 4.8830572); // I31-P: 399a₂ = 401a₁
        Near.Relative(0.005, roundedLattice.LatticeChange!.Value, 1e-13, "rounded lattice change");
        Assert.False(roundedLattice.Flagged);
        var mixed = new SegmentSamples(RunSegment.LowEquilibration, 0, 0) { LastStep = 10_000 }; // I31-D D185: 前後半の平均 4.9875・5.0125 Å は二進で表せない
        for (var k = 5; k <= 10_000; k += 5)
            mixed.Thermodynamic.Add(new ThermodynamicSample(k, 20, 0, 0, 0, 1, k is > 5000 and <= 5500 ? 4.9375 : k is > 7500 and <= 8000 ? 5.0625 : 5, 0));
        var m = EquilibrationDiagnostic.From(mixed, 20);
        Near.Relative(0.005, m.LatticeChange!.Value, 1e-13, "mixed lattice change");
        Assert.False(m.Flagged);
        var exact = Diagnose(35.94, 35.94, 35.94);
        Assert.Equal((0.0, 0.0), (exact.TemperatureDeviation!.Value, exact.TemperatureChange!.Value));
        // D_T も u の平均の差から: 前半の T が一つおきに 1 ulp 高い (平均の差は ulp の半分。T₀ を足してから引くと丸めで消えるか 1 ulp になる)
        var up = Math.BitIncrement(35.94);
        var alternating = new SegmentSamples(RunSegment.LowEquilibration, 0, 0) { LastStep = 10_000 };
        for (var k = 5; k <= 10_000; k += 5) alternating.Thermodynamic.Add(new ThermodynamicSample(k, k is > 5000 and <= 7500 && k % 10 == 0 ? up : 35.94, 0, 0, 0, 1, 5.3, 0));
        var sub = EquilibrationDiagnostic.From(alternating, 35.94);
        Near.Relative(-(up - 35.94) / 2 / 35.94, sub.TemperatureChange!.Value, 1e-12, "sub-ulp T change");
        Near.Relative((up - 35.94) / 4 / 35.94, sub.TemperatureDeviation!.Value, 1e-12, "sub-ulp deviation");
        var lattice = Diagnose(20, 20, 20, 399.0 / 64, 401.0 / 64);
        Assert.Equal((0.005, false), (lattice.LatticeChange!.Value, lattice.Flagged));
        Assert.True(Diagnose(20, 20, 20, 399.0 / 64, 401.0 / 64 * (1 + 1e-9)).Flagged);
        Assert.False(new EquilibrationDiagnostic(10, 20, 0, 0, 0.005 * (1 + 5e-13)).Flagged);
        Assert.True(new EquilibrationDiagnostic(10, 20, 0, 0, 0.005 * (1 + 5e-12)).Flagged);
        Assert.False(new EquilibrationDiagnostic(10, 20, -0.05 * (1 + 5e-13), 0, 0).Flagged);
        Assert.True(new EquilibrationDiagnostic(10, 20, -0.05 * (1 + 5e-12), 0, 0).Flagged);
        foreach (var d in new[] { Diagnose(20, double.NaN, 20), Diagnose(20, 20, 20, double.NaN), Diagnose(20, 20, 20, -5.3, 5.3), Diagnose(20, 20, 20, -5.3, -5.3) })
            Assert.False(d.IsDiagnosable || d.Flagged);
        Assert.Null(Diagnose(20, double.NaN, 20).TemperatureDeviation);
        Assert.Null(Diagnose(20, 20, 20, -5.3, 5.3).LatticeChange); // ā窓 ≤ 0 (0・負) は分母にしない
        Assert.Null(Diagnose(20, 20, 20, -5.3, -5.3).LatticeChange);
        foreach (var v in new[] { double.NaN, double.PositiveInfinity })
            Assert.False(new EquilibrationDiagnostic(10, 20, v, 0, 0).IsDiagnosable || new EquilibrationDiagnostic(10, 20, 0, 0, v).Flagged);
    }

    /// <summary>LongRunning (I28-D D149・I28-P P148): 標準の加熱実験の 40,000 歩の統計区間。ā は低温・高温とも暫定 (2,000 歩の段・20 ブロック、
    /// 3 段の SE と比と一つ手前の段の隣接相関が D・P の独立の計算と同じ桁)、高温の R₂₂₂ の状態と値は出力して記録</summary>
    [Fact]
    [Trait("Category", "LongRunning")]
    public void StandardHeatingBlockStatistics()
    {
        var plan = new StandardHeatingPlan();
        var observation = new ObservationPlan(plan.CellsPerEdge);
        var observer = new HeatingObserver(observation);
        var run = new MdRunCore(plan, observer);
        while (run.Phase != HeatingPhase.Completed)
        {
            var r = run.AdvanceUntilBoundary(long.MaxValue);
            Assert.NotEqual(AdvanceStopReason.Faulted, r.Reason);
            if (r.Reason == AdvanceStopReason.AwaitingHeating) run.Heat();
        }
        var statistics = observer.Segments.Where(s => s.IsStatistics).Select(s => SegmentStatistics.From(s, observation)).ToArray();
        // 261217Cl 追加 (A1b、I45-D D237 の表): 既定の 50 歩ごとの配置は 200・800・200・800 件で間引かない (上限 3,710)。観測者を直接使う計算は集計を解放しない
        Assert.Equal([200, 800, 200, 800], observer.Segments.Select(s => s.Configurations!.Count));
        Assert.All(observer.Segments, s => Assert.Equal((0, false), (s.Configurations!.Generation, s.MomentsReleased)));
        // (SE(L), 比 1, 比 2, r₁) は D149・P148 の表 (ā、Å)
        var expected = new[] { (Se: 0.001285, Short: 1.362, Long: 1.296, Lag: 0.643), (Se: 0.001711, Short: 1.338, Long: 1.305, Lag: 0.545) };
        for (var k = 0; k < 2; k++)
        {
            var s = statistics[k];
            foreach (var (name, e) in new[] { ("T", s.TemperatureK), ("P", s.PressureEvPerA3), ("a", s.LatticeConstantA), ("RMS", s.RmsDisplacementA), ("d", s.SelectedDistanceA),
                ("R111", s.R111), ("R222", s.R222), ("R200", s.R200) })
                output.WriteLine($"{s.Segment} {name}: {e.Value:R} ± {e.StandardError:R} {e.Status} L {e.BlockLengthSteps} m {e.BlockCount} ratios {e.ShortRatio:F3} {e.LongRatio:F3} r1 {e.LagOneCorrelation:F3}");
            var a = s.LatticeConstantA;
            Assert.Equal((EstimateStatus.Provisional, 2000L, 20L, 8000L), (a.Status, a.BlockLengthSteps, a.BlockCount, a.SampleCount));
            Near.Relative(expected[k].Se, a.StandardError!.Value, 1e-3, "SE(ā)");
            Near.Absolute(expected[k].Short, a.ShortRatio!.Value, 1.5e-3, "ratio 1");
            Near.Absolute(expected[k].Long, a.LongRatio!.Value, 1.5e-3, "ratio 2");
            Near.Absolute(expected[k].Lag, a.LagOneCorrelation!.Value, 1.5e-3, "r1");
        }
        // 量ごとの状態 (P148: 低温の R₁₁₁ は比が範囲内でも一つ手前の相関 0.344 で暫定。D149: 高温の R₂₂₂ は ā が暫定でも目安を満たす)
        Assert.Equal((EstimateStatus.Provisional, EstimateStatus.StabilityCriterionMet), (statistics[0].R111.Status, statistics[1].R222.Status));
        Near.Absolute(0.344, statistics[0].R111.LagOneCorrelation!.Value, 1.5e-3, "r1 of low R111");
        // 平衡化の診断 (記録だけ。P121: 低温の末尾 2,500 歩の T は目標より約 2.6 % 高い)
        foreach (var e in observer.Segments.Where(s => !s.IsStatistics))
            output.WriteLine($"{e.Segment} equilibration: {EquilibrationDiagnostic.From(e, plan.Thermostat(e.Segment == RunSegment.HighEquilibration).TargetTemperatureK)}");
        // H_eff の診断 (P150 の表: 終点差・傾き ps⁻¹・傾き × 172.507953 ps)
        var drift = new[] { (End: 1.70586e-6, Slope: 1.97621e-7, Product: 3.40911e-5), (End: 2.39400e-5, Slope: 3.75633e-7, Product: 6.47997e-5) };
        var segments = observer.Segments.Where(s => s.IsStatistics).ToArray();
        for (var k = 0; k < 2; k++)
        {
            var d = DriftDiagnostic.From(segments[k], plan.AtomCount, plan.Scale.EpsilonEv, plan.TimeStepFs);
            output.WriteLine($"{segments[k].Segment} drift: {d}");
            Near.Relative(172.507953, d.DurationPs!.Value, 1e-8, "duration");
            Near.Relative(drift[k].End, d.EndpointPerAtomEpsilon!.Value, 1e-5, "endpoint");
            Near.Relative(drift[k].Slope, d.SlopePerPs!.Value, 1e-5, "slope");
            Near.Relative(drift[k].Product, d.SlopeTimesDuration!.Value, 1e-5, "slope × duration");
        }
        // 261217Cl 追加 (A1a、codex2 I40-D D216・I40-P P198〜P200 の独立の計算): 原子ごとの変位の U_iso・SE (ā も同じブロックで除く)・比・相関・状態、
        // 平均位置の RMS・tr U の原子間の SD、反射のガウス近似 (同じ seed・同じ軌跡なので値は 10 桁、SE は表示の桁)
        var adp = new[]
        {
            (U: 0.02117304193, Se: 0.0001602940, Short: 1.336, Long: 1.244, Lag: 0.449, Status: EstimateStatus.Provisional, Position: 0.005230663, Spread: 0.002461057,
                Gaussian: new[] { 0.9162018657, 0.7046975013, 0.8907750263 }, DifferenceSe: new[] { 5.33e-6, 6.55e-5, 8.79e-6 }),
            (U: 0.04620242497, Se: 0.0002938366, Short: 1.220, Long: 1.093, Lag: 0.247, Status: EstimateStatus.StabilityCriterionMet, Position: 0.011059915, Spread: 0.006041111,
                Gaussian: new[] { 0.8323922162, 0.4802869781, 0.7812627738 }, DifferenceSe: new[] { 2.33e-5, 2.13e-4, 3.39e-5 }),
        };
        for (var k = 0; k < 2; k++)
        {
            var x = AtomicDisplacementStatistics.From(segments[k], observation, observer.ReferenceFractional, true);
            var u = x.UIsoA2;
            output.WriteLine($"{segments[k].Segment} U_iso: {u.Value:R} ± {u.StandardError:R} {u.Status} L {u.BlockLengthSteps} ratios {u.ShortRatio:F3} {u.LongRatio:F3} r1 {u.LagOneCorrelation:F3}");
            Assert.Equal((adp[k].Status, 2000L, 20L, 4000L, 500), (u.Status, u.BlockLengthSteps, u.BlockCount, u.SampleCount, x.Atoms!.Count));
            Near.Relative(adp[k].U, u.Value!.Value, 1e-9, "U_iso");
            Near.Relative(adp[k].Se, u.StandardError!.Value, 1e-6, "SE(U_iso)");
            Near.Absolute(adp[k].Short, u.ShortRatio!.Value, 1.5e-3, "U ratio 1");
            Near.Absolute(adp[k].Long, u.LongRatio!.Value, 1.5e-3, "U ratio 2");
            Near.Absolute(adp[k].Lag, u.LagOneCorrelation!.Value, 1.5e-3, "U r1");
            Near.Relative(adp[k].Position, x.MeanPositionRmsA!.Value, 1e-6, "mean position RMS");
            Near.Relative(adp[k].Spread, x.TraceStandardDeviationA2!.Value, 1e-6, "trace SD");
            Near.Relative(statistics[k].LatticeConstantA.Value!.Value, x.LatticeConstantA!.Value, 1e-15, "ā");
            var reflections = new[] { x.G111, x.G222, x.G200 };
            var observed = new[] { statistics[k].R111, statistics[k].R222, statistics[k].R200 };
            for (var r = 0; r < 3; r++)
            {
                output.WriteLine($"  G{r}: {reflections[r].GaussianIntensity:R} difference {reflections[r].Difference.Value:R} ± {reflections[r].Difference.StandardError:R}");
                Near.Relative(adp[k].Gaussian[r], reflections[r].GaussianIntensity!.Value, 1e-9, $"Gaussian R {r}");
                Near.Relative(adp[k].DifferenceSe[r], reflections[r].Difference.StandardError!.Value, 1e-2, $"SE of difference {r}");
                Near.Absolute(observed[r].Value!.Value - reflections[r].GaussianIntensity!.Value, reflections[r].Difference.Value!.Value, 1e-15, $"difference {r}");
            }
        }
    }
}
