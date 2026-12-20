using System.Numerics;
using ReciPro.Atomistics.Execution;
using ReciPro.Atomistics.Runs;
using ReciPro.Atomistics.Tests.Fixtures;

namespace ReciPro.Atomistics.Tests.Execution;

/// <summary>261217Cl 追加 (M6c、codex2 I34-D P183・P184・I34-P P183・P184): 時系列の表示の計算。反射は複素平均の強度 (累積・移動窓、区間をまたがない)、間引きは画素ごとの先頭・最小・最大・末尾</summary>
public class TimelineMathTests
{
    static TimelineStructural At(long step, Complex s222, RunSegment segment = RunSegment.LowStatistics, long baseStep = 7) =>
        new(segment, baseStep, new StructuralSample(step, 0, 0, Complex.Zero, s222, Complex.Zero));

    static TimelineStructural[] Alternating(int n) => [.. Enumerable.Range(1, n).Select(k => At(7 + 10 * k, k % 2 == 1 ? 1 : -1))];

    static double[] Cumulative(TimelineStructural[] s)
    {
        var r = new double[s.Length];
        TimelineMath.CumulativeIntensity(s, x => x.S222, r);
        return r;
    }

    static TimelineStructural[] Amplitudes(params Complex[] s) => [.. s.Select((v, k) => At(17 + 10 * k, v))];

    static double[] Moving(TimelineStructural[] s, int window)
    {
        var r = new double[s.Length];
        TimelineMath.MovingIntensity(s, x => x.S222, window, r);
        return r;
    }

    /// <summary>S = +1, −1, +1, −1 の累積は 1・0・1/9・0 (瞬間の |S|² はいつも 1)。全標本に共通の位相 e^{iθ} を掛けても同じ。区間 (種類か b) が替わると和を戻す</summary>
    [Fact]
    public void CumulativeIntensityOfAlternatingAmplitudes()
    {
        Assert.Equal([1, 0, 1.0 / 9, 0], Cumulative(Alternating(4)));
        var rotated = Alternating(4).Select(x => x with { Sample = x.Sample with { S222 = x.Sample.S222 * Complex.FromPolarCoordinates(1, 0.7) } }).ToArray();
        var r = Cumulative(rotated);
        Near.Absolute(1, r[0], 1e-15, "r0");
        Near.Absolute(0, r[1], 1e-15, "r1");
        Near.Absolute(1.0 / 9, r[2], 1e-15, "r2");
        Assert.Equal([1, 1, 1, 1], Cumulative([At(17, 1), At(27, 1), At(37, -1, baseStep: 30), At(47, -1, RunSegment.HighStatistics, 30)]));
    }

    /// <summary>窓 2 は NaN・0・0・0、窓 3 は NaN・NaN・1/9・1/9、窓 1 は瞬間の |S|²。窓は区間をまたがず、新しい区間で窓の数がそろうまで NaN。区間の最初の窓は累積と同じ。
    /// 実部と虚部が変わる振幅 (1, i, −i, 0.5, 0, 1) の窓 2 は NaN・0.5・0・0.3125・0.0625・0.25 (I38-P・I38-D D213)</summary>
    [Fact]
    public void MovingIntensityStaysInsideSegments()
    {
        var s = Alternating(4);
        Assert.Equal([double.NaN, 0, 0, 0], Moving(s, 2));
        Assert.Equal([double.NaN, double.NaN, 1.0 / 9, 1.0 / 9], Moving(s, 3));
        Assert.Equal([1, 1, 1, 1], Moving(s, 1));
        var two = new[] { At(17, 1), At(27, 1), At(37, 1), At(47, 1, baseStep: 40), At(57, 1, baseStep: 40) };
        Assert.Equal([double.NaN, double.NaN, 1, double.NaN, double.NaN], Moving(two, 3));
        Assert.Equal(Cumulative(s)[2], Moving(s, 3)[2]);
        // I38-P: 実部と虚部が変わる振幅で窓が滑ること (交互の列では最初の値の繰り返しを見逃す)。I38-D: [1, i, 1/2, 0] の窓 2
        Assert.Equal([double.NaN, 0.5, 0, 0.3125, 0.0625, 0.25], Moving(Amplitudes(1, Complex.ImaginaryOne, -Complex.ImaginaryOne, 0.5, 0, 1), 2));
        Assert.Equal([double.NaN, 0.5, 0.3125, 0.0625], Moving(Amplitudes(1, Complex.ImaginaryOne, 0.5, 0), 2));
        Assert.Throws<ArgumentOutOfRangeException>(() => Moving(s, 0));
        Assert.Throws<ArgumentException>(() => TimelineMath.MovingIntensity(s, x => x.S222, 2, new double[3]));
        Assert.Throws<ArgumentException>(() => TimelineMath.CumulativeIntensity(s, x => x.S222, new double[5]));
    }

    /// <summary>I38-D D213 ④: 補償和が要る [1, 2⁻⁵⁴, −1] の累積と窓 3 の最後は (2⁻⁵⁴/3)² (素の和なら 0)</summary>
    [Fact]
    public void IntensityUsesCompensatedSums()
    {
        var s = Amplitudes(1, Math.ScaleB(1, -54), -1);
        var m = Math.ScaleB(1, -54) / 3;
        Assert.Equal(m * m, Cumulative(s)[2]);
        Assert.Equal(m * m, Moving(s, 3)[2]);
    }

    /// <summary>I38-P・I38-D D213 ⑤: 平衡化 7・統計 493・延長 17 歩。低温の統計の構造の標本は延長の前 49・後 51 で、窓 50 は延長をまたいで続き有効な値が 2 つ。
    /// 版 1 (ThroughStep 500) と版 2 (517) の R111・R222・R200 は、それぞれの ThroughStep 以下の最後の標本の累積と相対 10⁻¹⁴ で同じ</summary>
    [Fact]
    public void WindowsContinueAcrossAnExtension()
    {
        var x = new HeatingExperiment(new StandardHeatingPlan(cellsPerEdge: 4, equilibrationSteps: 7, statisticsSteps: 493, extensionSteps: 17));
        void AdvanceToWaiting()
        {
            while (true)
            {
                var r = x.Advance(long.MaxValue);
                if (r.Reason == AdvanceStopReason.AwaitingHeating) return;
                Assert.NotEqual(AdvanceStopReason.Faulted, r.Reason);
                Assert.True(r.AdvancedSteps > 0);
            }
        }
        AdvanceToWaiting();
        x.Extend();
        AdvanceToWaiting();
        var low = x.Observer.Segments.Where(s => s.Segment == RunSegment.LowStatistics).Single();
        var timeline = low.Structural.Select(v => new TimelineStructural(low.Segment, low.BaseStep, v)).ToArray();
        Assert.Equal(51, timeline.Length);
        Assert.Equal(2, Moving(timeline, 50).Count(double.IsFinite));
        var versions = x.CompletedResults.Where(r => r.Segment == RunSegment.LowStatistics).ToArray();
        Assert.Equal([(1L, 500L), (2L, 517L)], versions.Select(r => (r.Version!.Value, r.ThroughStep)));
        foreach (var (amplitude, pick) in new (Func<StructuralSample, Complex>, Func<SegmentStatistics, Estimate>)[]
            { (v => v.S111, s => s.R111), (v => v.S222, s => s.R222), (v => v.S200, s => s.R200) })
        {
            var r = new double[timeline.Length];
            TimelineMath.CumulativeIntensity(timeline, amplitude, r);
            foreach (var result in versions)
                Near.Relative(pick(result.Statistics).Value!.Value, r[Array.FindLastIndex(timeline, v => v.Sample.Step <= result.ThroughStep)], 1e-14, $"version {result.Version}");
        }
    }

    /// <summary>同期実行 (平衡化 50・統計 200 歩) の観測者の構造の標本で、統計の各区間の最後の累積の強度が、区間の結果の R111・R222・R200 と相対 10⁻¹⁴ で同じ
    /// (同じ補償和の順で足す)。区間を連結した列で求めても区間ごとに戻る</summary>
    [Fact]
    public void CumulativeIntensityMatchesIntervalResults()
    {
        var x = new HeatingExperiment(new StandardHeatingPlan(cellsPerEdge: 4, equilibrationSteps: 50, statisticsSteps: 200, extensionSteps: 50));
        while (x.Run.Phase != HeatingPhase.Completed)
        {
            var r = x.Advance(long.MaxValue);
            Assert.NotEqual(AdvanceStopReason.Faulted, r.Reason);
            if (r.Reason == AdvanceStopReason.AwaitingHeating) x.Heat();
        }
        var timeline = x.Observer.Segments.SelectMany(s => s.Structural.Select(v => new TimelineStructural(s.Segment, s.BaseStep, v))).ToArray();
        var statistics = x.CompletedResults.Where(r => r.Segment is RunSegment.LowStatistics or RunSegment.HighStatistics).ToArray();
        Assert.Equal(2, statistics.Length);
        foreach (var (amplitude, pick) in new (Func<StructuralSample, Complex>, Func<SegmentStatistics, Estimate>)[]
            { (v => v.S111, s => s.R111), (v => v.S222, s => s.R222), (v => v.S200, s => s.R200) })
        {
            var r = new double[timeline.Length];
            TimelineMath.CumulativeIntensity(timeline, amplitude, r);
            foreach (var result in statistics)
            {
                var last = Array.FindLastIndex(timeline, v => v.Segment == result.Segment && v.SegmentBaseStep == result.BaseStep);
                Near.Relative(pick(result.Statistics).Value!.Value, r[last], 1e-14, $"{result.Segment}");
            }
        }
    }

    static List<PlotPoint> Decimate(double[] x, double[] y, double x0, double x1, int pixels, long[]? keys = null)
    {
        var output = new List<PlotPoint>();
        Assert.Equal(TimelineMath.Decimate(x, y, x0, x1, pixels, output, keys), output.Count);
        return output;
    }

    /// <summary>1,000 点を 10 画素へ: 1 点だけの山 (500 で 10) と谷 (700 で −5) が残り、各画素は 4 点まで、時刻は昇順、線の始まりは最初の点だけ。
    /// 画素が点より多ければ全点を順に残す。1 画素の (5, 1, 9, 3) は 4 点、(1, 9, 9, 1) は先頭 (= 最小)・最初の最大・末尾の 3 点。足した点の数を返し、既存の点は残す</summary>
    [Fact]
    public void DecimationKeepsTheEnvelope()
    {
        var x = Enumerable.Range(0, 1000).Select(i => (double)i).ToArray();
        var y = new double[1000];
        (y[500], y[700]) = (10, -5);
        var d = Decimate(x, y, 0, 1000, 10);
        Assert.Contains(new PlotPoint(500, 10, false), d);
        Assert.Contains(new PlotPoint(700, -5, false), d);
        Assert.All(d.GroupBy(p => (int)(p.X / 100)), g => Assert.True(g.Count() <= 4));
        Assert.Equal(d.Select(p => p.X).Order(), d.Select(p => p.X));
        Assert.Equal([true], d.Where(p => p.StartsLine).Select(p => p.StartsLine));
        Assert.Equal(x, Decimate(x, y, 0, 1000, 5000).Select(p => p.X));
        Assert.Equal([0, 1, 2, 3], Decimate([0, 1, 2, 3], [5, 1, 9, 3], 0, 10, 1).Select(p => p.X));
        Assert.Equal([0, 1, 3], Decimate([0, 1, 2, 3], [1, 9, 9, 1], 0, 10, 1).Select(p => p.X));
        var existing = new List<PlotPoint> { new(-1, -1, true) };
        Assert.Equal(2, TimelineMath.Decimate([0, 1], [0, 0], 0, 10, 1, existing));
        Assert.Equal(3, existing.Count);
    }

    /// <summary>欠測 (NaN・∞) は点を出さず線を切る (次の点が線の始まり)。keys が替わる点 (区間の境目) も線の始まり。同じ画素の中でも切る</summary>
    [Fact]
    public void DecimationBreaksAtGapsAndSegments()
    {
        double[] x = [0, 1, 2, 3, 4, 5, 6, 7, 8, 9];
        double[] y = [0, 1, 2, double.NaN, 4, 5, double.PositiveInfinity, 7, 8, 9];
        var d = Decimate(x, y, 0, 10, 1000);
        Assert.Equal([0, 1, 2, 4, 5, 7, 8, 9], d.Select(p => p.X));
        Assert.Equal([0.0, 4, 7], d.Where(p => p.StartsLine).Select(p => p.X));
        var k = Decimate(x, [.. x], 0, 10, 1, [1, 1, 1, 1, 1, 2, 2, 2, 2, 2]);
        Assert.Equal([0.0, 4, 5, 9], k.Select(p => p.X));
        Assert.Equal([0.0, 5], k.Where(p => p.StartsLine).Select(p => p.X));
    }

    /// <summary>I38-D D210・I38-P P190: 画素の境目の点は説明の式 (x − x0)·pixels / (x1 − x0) の画素に入る (幅で先に割ると 1 つ前に入り極値を落とした)。
    /// 0〜100,000 の 960 画素で 625 は画素 6 → 610〜635 の 6 点が全部残る。0〜66 の 18 画素で 55 は画素 15 → 52・54・55・56 (画素 14 の最大 9 が残る)。
    /// I38-D P191: 両端が ±10³⁰⁸ (幅があふれる)・0〜4ε (倍率があふれる) の 4 画素でも 5 点が全部残る</summary>
    [Fact]
    public void DecimationBucketsFollowTheStatedFormula()
    {
        Assert.Equal([610.0, 615, 620, 625, 630, 635], Decimate([610, 615, 620, 625, 630, 635], [0, 2, 1, 3, 4, 0], 0, 100000, 960).Select(p => p.X));
        Assert.Equal([52.0, 54, 55, 56], Decimate([52, 53, 54, 55, 56], [0, 1, 9, 10, 0], 0, 66, 18).Select(p => p.X));
        double[] huge = [-1e308, -5e307, 0, 5e307, 1e308];
        Assert.Equal(huge, Decimate(huge, [0, 1, 2, 3, 4], -1e308, 1e308, 4).Select(p => p.X));
        var e = double.Epsilon;
        double[] tiny = [0, e, 2 * e, 3 * e, 4 * e];
        Assert.Equal(tiny, Decimate(tiny, [0, 1, 2, 3, 4], 0, 4 * e, 4).Select(p => p.X));
    }

    /// <summary>I38-D D213 ⑥・I38-P: 同じ画素・同じ時刻の欠測で線を切る (前の 1 点と、後の 3 点の先頭 = 最小・最大・末尾)。既存の点は変わらない</summary>
    [Fact]
    public void GapInsideOnePixel()
    {
        var output = new List<PlotPoint> { new(-1, -1, true) };
        Assert.Equal(4, TimelineMath.Decimate([0, 0, 0, 0, 1, 1], [5, double.NaN, 1, 9, 3, 3], 0, 10, 1, output));
        Assert.Equal([new PlotPoint(-1, -1, true), new(0, 5, true), new(0, 1, true), new(0, 9, false), new(1, 3, false)], output);
    }

    /// <summary>画素 0・範囲が空・逆・非有限は ArgumentOutOfRangeException。時刻の逆行・非有限・長さの違いは ArgumentException (同じ時刻は可)。
    /// 後ろで逆行しても output は変えない (I38-D D211)</summary>
    [Fact]
    public void DecimationRejectsBadInput()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Decimate([0], [0], 0, 1, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => Decimate([0], [0], 1, 1, 10));
        Assert.Throws<ArgumentOutOfRangeException>(() => Decimate([0], [0], 2, 1, 10));
        Assert.Throws<ArgumentOutOfRangeException>(() => Decimate([0], [0], 0, double.PositiveInfinity, 10));
        Assert.Throws<ArgumentException>(() => Decimate([0, 2, 1], [0, 0, 0], 0, 3, 10));
        Assert.Throws<ArgumentException>(() => Decimate([0, double.NaN], [0, 0], 0, 3, 10));
        Assert.Throws<ArgumentException>(() => Decimate([0, 1], [0], 0, 3, 10));
        Assert.Throws<ArgumentException>(() => Decimate([0, 1], [0, 0], 0, 3, 10, [1]));
        Assert.Equal(2, Decimate([1, 1], [0, 1], 0, 3, 10).Count);
        Assert.Equal("x0", Assert.Throws<ArgumentOutOfRangeException>(() => Decimate([0], [0], double.NaN, 1, 10)).ParamName);
        var kept = new List<PlotPoint> { new(-1, -1, true) };
        Assert.Throws<ArgumentException>(() => TimelineMath.Decimate([0, 1, 2, 1], [0, 0, 0, 0], 0, 3, 10, kept));
        Assert.Single(kept);
    }
}
