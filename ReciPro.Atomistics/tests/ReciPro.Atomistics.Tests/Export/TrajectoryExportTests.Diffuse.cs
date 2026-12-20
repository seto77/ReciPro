using System.Text.Json.Nodes;
using ReciPro.Atomistics.Execution;
using ReciPro.Atomistics.Export;
using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Presentation;
using ReciPro.Atomistics.Runs;

namespace ReciPro.Atomistics.Tests.Export;

/// <summary>261219Cl 追加 (A3a、設計書 §8.19、codex2 I85-D D610・D611・D620): 散漫の窓の区間の選び方。実験と、それを保存したファイルで同じ判定になること
/// (延長中の保存は v1 を採る・v2 が確定したが転記されなかったら古い版へ戻らず理由を出す・転記されていれば v2)。マニフェストの結果の要約の印・版の順の検査</summary>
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
        var plan = new StandardHeatingPlan(cellsPerEdge: 4, equilibrationSteps: 7, statisticsSteps: 20, extensionSteps: 11);
        var observation = new ObservationPlan(4, configurationStride: 1, configurationBudgetBytes: Budget(64));
        var x = new HeatingExperiment(plan, runId: RunA, observation: observation);
        AdvanceTo(x, AdvanceStopReason.AwaitingHeating);
        Assert.Equal(27L, x.Run.Step);
        x.Extend();
        x.Advance(6);
        // 延長中 (歩 33) の保存: v1 (歩 27 まで) を採る
        var during = TrajectoryExportSource.Capture(x);
        x.Advance(4);
        var early = TrajectoryExportSource.Capture(x); // 歩 37 まで
        AdvanceTo(x, AdvanceStopReason.AwaitingHeating);
        Assert.Equal(38L, x.Run.Step);
        var late = TrajectoryExportSource.Capture(x);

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

        // D610: 結果の要約の印・観測の上限・同じ区間と b の版の順を検査する
        var layout = TrajectoryExportLayout.Create(late, exportId: ExportA);
        var (_, result) = Write(layout);
        var json = Manifest(layout, result);
        static JsonNode Result(JsonNode n, long version) => n["results"]!.AsArray().Single(r => r!["segment"]!.GetValue<string>() == "low_statistics"
            && r["version"]?.GetValue<long>() == version)!;
        Assert.Contains("is marked beyondCapture True", Corrupt(EditJson(json, n => Result(n, 2)["beyondCapture"] = true)));
        Assert.Contains("last observed step 38", Corrupt(EditJson(json, n =>
        {
            var r = Result(n, 2);
            (r["throughStep"], r["endStep"], r["beyondCapture"]) = (39, 39, true);
        })));
        Assert.Contains("has version 1 through 38 after version 1", Corrupt(EditJson(json, n => Result(n, 2)["version"] = 1)));
        Assert.Contains("has version 2 through 38 after version 2", Corrupt(EditJson(json, n => Result(n, 1)["version"] = 2)));
        // I86-D D624・D625: 捕捉の内の結果は同じ区間と b の窓に収まる。同じ終わりの再発行も拒む
        Assert.Contains("from base 8 through 38 has no window that holds it", Corrupt(EditJson(json, n => Result(n, 2)["baseStep"] = 8)));
        // I87-D D628: 窓の終わり (低温の平衡化は歩 7) を越える結果も拒む (捕捉の上限 38 の内)
        Assert.Contains("segment low_equilibration from base 0 through 8 has no window that holds it", Corrupt(EditJson(json, n =>
        {
            var r = n["results"]!.AsArray().Single(x => x!["segment"]!.GetValue<string>() == "low_equilibration")!;
            (r["throughStep"], r["endStep"]) = (8, 8);
        })));
        Assert.Contains("has version 2 through 27 after version 1 through 27", Corrupt(EditJson(json, n =>
        {
            var r = Result(n, 2);
            (r["throughStep"], r["endStep"]) = (27, 27);
        })));
        Assert.Contains("has version 2 through 26 after version 1 through 27", Corrupt(EditJson(json, n =>
        {
            var r = Result(n, 2);
            (r["throughStep"], r["endStep"]) = (26, 26);
        })));
    }
}
