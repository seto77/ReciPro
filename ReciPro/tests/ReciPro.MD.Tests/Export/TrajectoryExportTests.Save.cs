using Crystallography.MD.Execution;
using Crystallography.MD.Export;
using Crystallography.MD.Model;
using ReciPro.MDSimulation.Presentation;
using Crystallography.MD.Runs;
using static Crystallography.MD.Tests.Fixtures.TrajectoryFixture;

namespace ReciPro.MD.Tests.Export;

public partial class TrajectoryExportTests
{
    /// <summary>261221Ch 追加 (I99): 名前の変更中に取り消しても、公開できた組には成功と両方のパスを表示する。</summary>
    [Fact]
    public void PublishedFilesAreReportedAfterCancellation()
    {
        var (_, _, layout, _, _, _) = Completed();
        var dir = Directory.CreateTempSubdirectory("recipro-md-export-").FullName;
        try
        {
            var progress = new TrajectoryExportProgress();
            using var cancel = new CancellationTokenSource();
            var files = new InjectedFiles { BeforeMove = (_, _) => cancel.Cancel() };
            var (x, j) = (Path.Combine(dir, "run.extxyz"), Path.Combine(dir, "run.extxyz.json"));
            var published = TrajectoryExportFiles.Publish(layout, x, j, Created, cancel.Token, files, progress);
            Assert.Equal(($"Saved 13 frames.\r\n{x}\r\n{j}", true), SandboxSaveText.Outcome(published, null));
        }
        finally
        {
            Directory.Delete(dir, recursive: true);
        }
    }

    /// <summary>261221Ch 追加 (I99): 公開直前の取り消しと、背景の片付けに失敗した場合の表示を確かめる。</summary>
    [Fact]
    public async Task CancelledSaveReportsPossibleLeftovers()
    {
        var (_, _, layout, _, _, _) = Completed();
        var dir = Directory.CreateTempSubdirectory("recipro-md-export-").FullName;
        try
        {
            var progress = new TrajectoryExportProgress();
            using var cancel = new CancellationTokenSource();
            var files = new InjectedFiles { OnClosed = kind => { if (kind == "json") cancel.Cancel(); } };
            var e = Assert.ThrowsAny<OperationCanceledException>(() =>
                TrajectoryExportFiles.Publish(layout, Path.Combine(dir, "run.extxyz"), Path.Combine(dir, "run.extxyz.json"), Created, cancel.Token, files, progress));
            Assert.Equal(("The save was cancelled.", false), SandboxSaveText.Outcome(null, e));

            using var cancel2 = new CancellationTokenSource();
            var stuck = new InjectedFiles { FailDelete = true, OnClosed = kind => { if (kind == "json") cancel2.Cancel(); } };
            var (published, error) = ((TrajectoryExportPublished?)null, (Exception?)null);
            try
            {
                published = await Task.Run(() => TrajectoryExportFiles.Publish(layout, Path.Combine(dir, "run.extxyz"), Path.Combine(dir, "run.extxyz.json"), Created,
                    cancel2.Token, stuck, new TrajectoryExportProgress()));
            }
            catch (Exception caught)
            {
                error = caught;
            }
            var left = Assert.IsType<string[]>(error!.Data[TrajectoryExportFiles.LeftPathsKey]);
            var (text, saved) = SandboxSaveText.Outcome(published, error);
            Assert.False(saved);
            Assert.Equal("The save was cancelled.\r\nCheck the following paths. Files may remain there or may have been replaced by another operation. Verify their contents before deleting anything:"
                + string.Concat(left.Select(p => "\r\n  " + p)), text);
        }
        finally
        {
            Directory.Delete(dir, recursive: true);
        }
    }

    /// <summary>261221Ch 追加 (I99): 構造の転記が失敗したときの保存前と開いた後の表示を比べる。</summary>
    [Fact]
    public void CaptureLimitAndObservedStepAreReported()
    {
        var plan = new StandardHeatingPlan(cellsPerEdge: 4, equilibrationSteps: 10, statisticsSteps: 30, extensionSteps: 11);
        var observation = new ObservationPlan(4, configurationStride: 1, configurationBudgetBytes: Budget(64));
        using var s = new MdSession(plan, double.PositiveInfinity, double.PositiveInfinity, beforeStructuralTransfer: t =>
        {
            if (t.Step == 10) throw new InjectedException("Transfer failed.");
        }, observation: observation);
        s.Start();
        WaitFor(s, z => z.State == SessionState.Faulted);
        var source = TrajectoryExportSource.Capture(s);
        var layout = TrajectoryExportLayout.Create(source, exportId: ExportA);
        // 261218Cl 追加 (I67-D D451): 保存の確認は上限 (歩 9) を「写した」歩とし、観測した歩 10 を別に添える
        var ps = plan.TimeStepFs / 1000;
        Assert.StartsWith(FormattableString.Invariant($"Captured through step 9 ({9 * ps:F2} ps); the last saved frame is at step 9 ({9 * ps:F2} ps). The simulation was observed through step 10.\r\n10 frames:\r\n  initial configuration: 1\r\n  low-T equilibration: 9 (every 1 steps)\r\n"),
            ReciPro.MDSimulation.Presentation.SandboxSaveText.Summary(TrajectoryExportLayout.Create(source, exportId: ExportA)));
        // 261218Cl 追加 (I70-D D483): 開いたときの説明は実行の失敗と、観測 (歩 10) が捕捉の上限 (歩 9) より先なことを示す
        var text = ReciPro.MDSimulation.Presentation.SandboxSaveText.Describe(Open(layout));
        Assert.Contains(" (run failed).", text);
        Assert.EndsWith("Frames were captured through step 9; the run was observed through step 10.", text);
    }

    /// <summary>261221Ch 追加 (I99): 初期配置だけを保存したときも、観測できた終端の歩を知らせる。</summary>
    [Fact]
    public void InitialOnlyCaptureReportsTheLastObservation()
    {
        var completed = Completed().Source;
        var r = completed.CompletedResults[0];
        var synthetic = new TrajectoryExportSource(RunA, completed.Plan, completed.Observation, null, null, HeatingPhase.LowStatistics, null, null, 7, 7, null, null, null,
            completed.InitialConfiguration, [], new SampleLog<TimelineThermodynamic>().View, default, [], [r]);
        var layout7 = TrajectoryExportLayout.Create(synthetic, exportId: ExportA);
        // 261218Cl 追加 (I71-D D492): 開いたときの説明は、歩 0 だけを写して実験は歩 7 まで観測したことを示す
        Assert.EndsWith("Only the initial configuration was captured; the run was observed through step 7.", ReciPro.MDSimulation.Presentation.SandboxSaveText.Describe(Open(layout7)));
    }

    /// <summary>P381・I67-D D451: 保存の確認の中身 (D265: 写した上限 = 観測した歩 90・最後の配置は歩 87・13 枚 = 歩 0 の 1 + 区間ごとの枚数と間隔)。
    /// 選ばなかった区間・空の窓は書かない。上限が無ければ歩 0 だけ (観測した歩 0 とは書かない)</summary>
    [Fact]
    public void SaveSummaryListsStepsFramesAndSegments()
    {
        var (_, source, layout, _, _, _) = Completed();
        var ps = source.Plan.TimeStepFs / 1000;
        const string Note = "\r\nThis saves the stored frames of the current run as captured when Save was pressed (not only up to the replayed frame).";
        Assert.Equal(FormattableString.Invariant($"Captured through step 90 ({90 * ps:F2} ps); the last saved frame is at step 87 ({87 * ps:F2} ps).\r\n13 frames:\r\n  initial configuration: 1\r\n  low-T equilibration: 1 (every 7 steps)\r\n  low-T statistics: 5 (every 7 steps)\r\n  high-T equilibration: 1 (every 7 steps)\r\n  high-T statistics: 5 (every 7 steps)") + Note,
            SandboxSaveText.Summary(layout));
        var low = TrajectoryExportLayout.Create(source, [RunSegment.LowStatistics], includeInitial: false, exportId: ExportA);
        Assert.Equal(FormattableString.Invariant($"Captured through step 90 ({90 * ps:F2} ps); the last saved frame is at step 42 ({42 * ps:F2} ps).\r\n5 frames:\r\n  low-T statistics: 5 (every 7 steps)") + Note,
            SandboxSaveText.Summary(low));

        var s = Synthetic();
        var initialOnly = new TrajectoryExportSource(RunA, s.Plan, s.Observation, null, null, null, null, null, 0, null, null, null, null, s.InitialConfiguration, [],
            default, default, [], []);
        Assert.Equal("Initial configuration only.\r\n1 frame:\r\n  initial configuration: 1" + Note, SandboxSaveText.Summary(TrajectoryExportLayout.Create(initialOnly, exportId: ExportA)));
    }
}
