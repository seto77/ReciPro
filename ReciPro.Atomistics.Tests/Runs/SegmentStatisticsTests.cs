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

    /// <summary>定数列 (40,000 歩): 平均は正確、SE = 0 で ZeroVariance・暫定 (0/0 の比は計算しない、相関も無い)</summary>
    [Fact]
    public void ConstantSeries()
    {
        var e = Mean(Channel(7, 40_000, 5, _ => 3.25), 7, 40_000);
        Assert.Equal((3.25, 0.0, EstimateStatus.Provisional, true), (e.Value, e.StandardError, e.Status, e.ZeroVariance));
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
        Assert.Equal(meanOnly ? EstimateStatus.MeanOnly : compared ? e.Status : EstimateStatus.Provisional, e.Status); // 比べる段がそろわなければ暫定
        if (compared) Assert.Equal(BlockStatistics.MeetsStabilityCriterion(e.StandardError!.Value / e.LongRatio!.Value / e.ShortRatio!.Value,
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
    }
}
