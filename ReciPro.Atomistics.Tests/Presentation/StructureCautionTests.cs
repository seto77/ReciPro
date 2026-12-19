using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Presentation;
using ReciPro.Atomistics.Runs;

namespace ReciPro.Atomistics.Tests.Presentation;

/// <summary>261219Cl 追加 (R1、codex2 I90-D D661・D662): 振動・平均位置のずれの注意。最近接の距離 (FCC 系 a/√2、B2 a√3/2)、Lindemann 比 √(3U)/d_nn と
/// MeanPositionRmsA/d_nn の値と境目 (0.2・0.25 ちょうどは注意しない)、値が無い・壊れているときは比を出さない、Ar の標準の短い実験では注意しない</summary>
public class StructureCautionTests
{
    [Fact]
    public void RatiosUseTheNearestNeighborDistanceOfTheLattice()
    {
        Assert.Equal(4 / Math.Sqrt(2), StructureCaution.NearestNeighborDistance(LatticeKind.Fcc, 4), 14);
        Assert.Equal(4 / Math.Sqrt(2), StructureCaution.NearestNeighborDistance(LatticeKind.L12, 4), 14);
        Assert.Equal(4 / Math.Sqrt(2), StructureCaution.NearestNeighborDistance(LatticeKind.SolidSolution, 4), 14);
        Assert.Equal(4 * Math.Sqrt(3) / 2, StructureCaution.NearestNeighborDistance(LatticeKind.B2, 4), 14);

        // FCC a = 4 Å: d_nn = 2√2。U = (0.2 d_nn)²/3 で Lindemann 比 0.2 ちょうど
        var d = 2 * Math.Sqrt(2);
        var (l, s) = StructureCaution.Ratios(LatticeKind.Fcc, 4, 0.04 * d * d / 3, 0.25 * d);
        Assert.Equal(0.2, l!.Value, 14);
        Assert.Equal(0.25, s!.Value, 14);
        var (lb, sb) = StructureCaution.Ratios(LatticeKind.B2, 4, 0.03, 0.5);
        Assert.Equal(Math.Sqrt(0.09) / (2 * Math.Sqrt(3)), lb!.Value, 14);
        Assert.Equal(0.5 / (2 * Math.Sqrt(3)), sb!.Value, 14);

        Assert.Equal((null, null), StructureCaution.Ratios(LatticeKind.Fcc, null, 0.01, 0.1));
        Assert.Equal((null, null), StructureCaution.Ratios(LatticeKind.Fcc, 0, 0.01, 0.1));
        Assert.Equal((null, null), StructureCaution.Ratios(LatticeKind.Fcc, double.NaN, 0.01, 0.1));
        var (li, si) = StructureCaution.Ratios(LatticeKind.Fcc, 4, double.PositiveInfinity, 0.1);
        Assert.Null(li);
        Assert.Equal(0.1 / d, si!.Value, 14);
        Assert.Equal((null, null), StructureCaution.Ratios(LatticeKind.Fcc, 4, -1, null));
    }

    [Fact]
    public void TheStandardArgonRunHasNoCautionAndTheTextNamesBothReasons()
    {
        var plan = new StandardHeatingPlan(equilibrationSteps: 1_000, statisticsSteps: 8_000);
        var experiment = new HeatingExperiment(plan);
        AdvanceStopReason reason;
        while ((reason = experiment.Advance(long.MaxValue).Reason) == AdvanceStopReason.SegmentBoundary) { }
        Assert.Equal(AdvanceStopReason.AwaitingHeating, reason);
        var low = experiment.CompletedResults.Last(r => r.Segment == RunSegment.LowStatistics);
        Assert.Null(StructureCaution.Text(plan.Lattice, low, "Low T v1"));
        var (l, s) = StructureCaution.Ratios(plan.Lattice, low.Displacements!.LatticeConstantA, low.Displacements.UIsoA2.Value, low.Displacements.MeanPositionRmsA);
        Assert.InRange(l!.Value, 0.04, 0.1);
        Assert.InRange(s!.Value, 0, 0.05);

        // 同じ結果で U と平均位置のばらつきを大きくすると、両方の理由を書く (小数点は . で)
        var d = low.Displacements;
        var a = d.LatticeConstantA!.Value;
        var big = low with { Displacements = d with { UIsoA2 = d.UIsoA2 with { Value = 0.3 * 0.3 * a * a / 6 }, MeanPositionRmsA = 0.3 * a / Math.Sqrt(2) } };
        var text = StructureCaution.Text(LatticeKind.Fcc, big, "High T v2");
        Assert.NotNull(text);
        Assert.StartsWith("Caution (High T v2): ", text);
        Assert.Contains("Lindemann ratio above 0.2 (0.30)", text);
        Assert.Contains("mean-position RMS above 0.25 d_nn (0.30)", text);
        Assert.Null(StructureCaution.Text(LatticeKind.Fcc, low with { Displacements = null }, "x"));

        // 境目 (I91-D D669): a = √2 で d_nn = 1。U = 0.04/3・RMS 0.25 ちょうどは注意しない。わずかに越えると、その理由だけを書き、丸めて閾値と同じ値は添えない
        IntervalResult With(double? u, double? rms) => low with { Displacements = d with { LatticeConstantA = Math.Sqrt(2), UIsoA2 = d.UIsoA2 with { Value = u }, MeanPositionRmsA = rms } };
        Assert.Equal(1, StructureCaution.NearestNeighborDistance(LatticeKind.Fcc, Math.Sqrt(2)), 15);
        Assert.Null(StructureCaution.Text(LatticeKind.Fcc, With(0.04 / 3, 0.25), "x"));
        var onlyL = StructureCaution.Text(LatticeKind.Fcc, With(0.04 / 3 * (1 + 1e-9), 0.25), "x");
        Assert.Equal("Caution (x): large atomic displacements or site shifts (Lindemann ratio above 0.2). The original crystal structure may have changed; interpret the displacement parameters with caution.", onlyL);
        var onlyShift = StructureCaution.Text(LatticeKind.Fcc, With(0.04 / 3, Math.BitIncrement(0.25)), "x");
        Assert.NotNull(onlyShift);
        Assert.Contains("(mean-position RMS above 0.25 d_nn)", onlyShift);
        Assert.DoesNotContain("Lindemann", onlyShift);
        Assert.Contains("mean-position RMS above 0.25 d_nn (0.40)", StructureCaution.Text(LatticeKind.Fcc, With(null, 0.4), "x"));
        Assert.DoesNotContain("mean-position", StructureCaution.Text(LatticeKind.Fcc, With(0.1, null), "x"));
        Assert.Equal((null, null), StructureCaution.Ratios(LatticeKind.Fcc, 1e-300, double.MaxValue, double.MaxValue));
    }
}
