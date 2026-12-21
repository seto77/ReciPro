using Crystallography.MD.Execution;
using Crystallography.MD.Export;
using Crystallography.MD.Model;
using ReciPro.MDSimulation.Presentation;
using Crystallography.MD.Runs;
using static Crystallography.MD.Tests.Fixtures.TrajectoryFixture;

namespace ReciPro.MD.Tests.Export;

/// <summary>261219Cl 追加 (A3a、設計書 §8.19、codex2 I85-D D610・D611・D620): 散漫の窓の区間の選び方。実験と、それを保存したファイルで同じ判定になること
/// 261221Ch 分離 (I99): JSON の破損は核の ManifestRejectsInconsistentExtendedResults で検査する。</summary>
public partial class TrajectoryExportTests
{
    static SessionSnapshot Snapshot(TrajectoryExportSource s) => new(s.RunId, 1, SessionState.Running, null, s.LastObservedStep, null, s.CompletedResults, null, [],
        Configurations: s.Configurations);

    static (IReadOnlyList<DiffuseSource> Sources, IReadOnlyList<string> Reasons) FromFile(TrajectoryExportSource source)
    {
        var layout = TrajectoryExportLayout.Create(source, exportId: ExportA);
        return DiffuseSources.FromFile(Open(layout));
    }

    [Fact]
    public void DiffuseSourcesAgreeForTheExperimentAndItsSavedFile()
    {
        var (during, early, late) = ExtendedStatistics();
        var (plan, observation) = (late.Plan, late.Observation);

        foreach (var (s, version, through) in new[] { (during, 1L, 27L), (late, 2L, 38L) })
        {
            var (e, f) = (DiffuseSources.FromExperiment(Snapshot(s), plan), FromFile(s));
            foreach (var r in new[] { e, f })
            {
                Assert.Empty(r.Reasons);
                var d = Assert.Single(r.Sources);
                Assert.Equal((RunSegment.LowStatistics, version, through, 20 + (version - 1) * 11), (d.Segment, d.Version, d.Sample.ThroughStep, (long)d.Sample.Available));
            }
            Assert.Equal(e.Sources[0].Label, f.Sources[0].Label);
            Assert.Equal(e.Sources[0].Sample.Frames.Select(z => z.Step), f.Sources[0].Sample.Frames.Select(z => z.Step));
        }

        // v2 (歩 38) は確定したが、時系列と配置は歩 37 までしか転記されなかった: 実験もファイルも v1 へ戻らず、理由を出す
        var lost = new TrajectoryExportSource(RunA, plan, observation, null, null, late.Phase, null, null, 38, 38, 37, null, null, late.InitialConfiguration, early.Configurations,
            early.Thermodynamic, early.Structural, late.Commands, late.CompletedResults);
        var experiment = DiffuseSources.FromExperiment(Snapshot(lost), plan);
        Assert.Empty(experiment.Sources);
        Assert.Contains("statistics v2: the stored configurations do not reach step 38", Assert.Single(experiment.Reasons));
        var file = FromFile(lost);
        Assert.Empty(file.Sources);
        Assert.Contains("statistics v2: the result ends at step 38, after the configurations that were saved", Assert.Single(file.Reasons));
    }
}
