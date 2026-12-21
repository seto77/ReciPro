using Crystallography.MD.Execution;
using Crystallography.MD.Model;
using ReciPro.MDSimulation.Presentation;
using Crystallography.MD.Runs;
using static Crystallography.MD.Tests.Fixtures.TemperatureCrystalFixture;

namespace ReciPro.MD.Tests.Runs;

/// <summary>261221Ch 追加 (I99): 確定済みの温度ごとの結晶を、名前・注意とともに提示する。</summary>
public class TemperatureCrystalTests
{
    /// <summary>261221Ch 追加: 4 種類の格子の表示に組成と注意が入る。</summary>
    [Theory]
    [InlineData(LatticeKind.Fcc)]
    [InlineData(LatticeKind.SolidSolution)]
    [InlineData(LatticeKind.L12)]
    [InlineData(LatticeKind.B2)]
    public void RealRunsShowTheFormulaAndCautions(LatticeKind kind)
    {
        var (plan, low) = Run(kind);
        var c = TemperatureCrystal.Assess(plan, low).Crystal!;
        Assert.Contains(TemperatureCrystalText.Formula(c), TemperatureCrystalText.Name(c));
        Assert.Contains("not a measured structure", TemperatureCrystalText.Note(c));
        Assert.Contains(TemperatureCrystalText.DiffractionNote, TemperatureCrystalText.Summary(c));
    }

    /// <summary>261221Ch 追加: 固溶体は静的変位を含むかどうかと実現組成を表示する。</summary>
    [Fact]
    public void SolidSolutionNotesIncludeRealizedOccupancyAndStaticShifts()
    {
        var (plan, low) = Run(LatticeKind.SolidSolution);
        var edited = ShiftedSolution(plan, low, 1e-3);
        var thermal = TemperatureCrystal.Assess(plan, edited).Crystal!;
        var both = TemperatureCrystal.Assess(plan, edited, includeStatic: true).Crystal!;
        Assert.Contains("+static", TemperatureCrystalText.Name(both));
        Assert.DoesNotContain("+static", TemperatureCrystalText.Name(thermal));
        Assert.Contains("realized 0.3", TemperatureCrystalText.Note(thermal));
    }

    /// <summary>261221Ch 追加: 統計の安定性に合わせて暫定の表示を切り替える。</summary>
    [Fact]
    public void ProvisionalCrystalsAreMarkedUntilBothEstimatesStabilize()
    {
        var (plan, low) = Run(LatticeKind.L12);
        var provisional = low.Statistics.LatticeConstantA with { Status = EstimateStatus.Provisional };
        var p = TemperatureCrystal.Assess(plan, low with { Statistics = low.Statistics with { LatticeConstantA = provisional } }).Crystal!;
        Assert.Contains("provisional", TemperatureCrystalText.Name(p));
        Assert.Contains(TemperatureCrystalText.ProvisionalNote, TemperatureCrystalText.Summary(p));
        var met = low.Statistics.LatticeConstantA with { Status = EstimateStatus.StabilityCriterionMet };
        var u = low.Displacements!.UIsoA2 with { Status = EstimateStatus.StabilityCriterionMet };
        var stable = TemperatureCrystal.Assess(plan, low with { Statistics = low.Statistics with { LatticeConstantA = met }, Displacements = low.Displacements with { UIsoA2 = u } }).Crystal!;
        Assert.DoesNotContain("provisional", TemperatureCrystalText.Name(stable));
    }

    [Fact]
    public void TheSourceIsTheLatestCompletedVersionOfTheSameRun()
    {
        var (_, low) = Run(LatticeKind.Fcc);
        var run = low.RunId;
        var v1 = low with { Version = 1 };
        //var v2 = low with { Version = 2, ThroughStep = low.ThroughStep + 20_000 }; // 261219Cl 変更前
        var v2 = low with { Version = 2, ThroughStep = low.ThroughStep + 20_000, EndStep = low.EndStep + 20_000 }; // 261219Cl 変更 (I82-D D585: 確定した版は ThroughStep = EndStep)
        var other = low with { RunId = Guid.NewGuid(), Version = 3 };
        var current = low with { Version = null, ThroughStep = low.ThroughStep + 30_000 };
        SessionSnapshot Snap(params IntervalResult[] completed) => new(run, 1, SessionState.Running, null, null, null, completed, current, []);
        Assert.Same(v2, TemperatureCrystalText.LatestCompleted(Snap(v1, v2, other), RunSegment.LowStatistics)); // 途中の結果・別の実験は採らない
        Assert.Null(TemperatureCrystalText.LatestCompleted(Snap(v1, v2), RunSegment.HighStatistics));
        Assert.Null(TemperatureCrystalText.LatestCompleted(Snap(other), RunSegment.LowStatistics));
    }
}
