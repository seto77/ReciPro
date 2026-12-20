using ReciPro.Atomistics.Export;
using ReciPro.Atomistics.Presentation;
using ReciPro.Atomistics.Runs;

namespace ReciPro.Atomistics.Tests.Export;

/// <summary>261218Cl 追加 (V3a、設計書 §8.15、codex2 I62-D D414・D415・I62-P P381・I67-D D451・D454・D455): 保存の進み具合 (段階と書いたフレームの数)・取り消しと公開の順・
/// 保存の確認の中身。名前は窓と同じ run.extxyz と run.extxyz.json</summary>
public partial class TrajectoryExportTests
{
    /// <summary>D415: 段階は Writing (extxyz を作るとき 0 枚) → Manifest (JSON を作るとき全 13 枚) → Publishing (名前の変更の間) → Done。
    /// 公開の途中 (最初の名前の変更の入口) の取り消しは見ない (D414: 取り消しの要求の後の公開の成功は成功)。進み具合を渡さなくても同じバイト列</summary>
    [Fact]
    public void PublishReportsStagesAndFramesAndIgnoresCancelDuringPublishing()
    {
        var (_, _, layout, _, _, _) = Completed();
        var dir = Directory.CreateTempSubdirectory("recipro-md-export-").FullName;
        try
        {
            var progress = new TrajectoryExportProgress();
            using var cancel = new CancellationTokenSource();
            var seen = new List<(string, TrajectoryExportStage, long)>();
            var files = new InjectedFiles
            {
                OnCreate = kind => seen.Add(("create:" + kind, progress.Stage, progress.Frames)),
                BeforeMove = (_, to) =>
                {
                    seen.Add(("move:" + Path.GetFileName(to), progress.Stage, progress.Frames));
                    cancel.Cancel(); // 公開を始めた後の取り消し
                },
            };
            var (x, j) = (Path.Combine(dir, "run.extxyz"), Path.Combine(dir, "run.extxyz.json"));
            var published = TrajectoryExportFiles.Publish(layout, x, j, Created, cancel.Token, files, progress);
            Assert.Equal(
                [("create:extxyz", TrajectoryExportStage.Writing, 0L), ("create:json", TrajectoryExportStage.Manifest, 13L),
                 ("move:run.extxyz", TrajectoryExportStage.Publishing, 13L), ("move:run.extxyz.json", TrajectoryExportStage.Publishing, 13L)], seen);
            Assert.Equal((TrajectoryExportStage.Done, 13L, 13L), (progress.Stage, progress.Frames, published.Extxyz.FrameCount));
            Assert.Equal(["run.extxyz", "run.extxyz.json"], Directory.GetFiles(dir).Select(f => Path.GetFileName(f)!).Order(StringComparer.Ordinal));
            Assert.Equal(ExportA, TrajectoryExportFiles.Verify(x, j).ExportId);
            Assert.Equal(($"Saved 13 frames.\r\n{x}\r\n{j}", true), SandboxSaveText.Outcome(published, null));

            var plain = TrajectoryExportFiles.Publish(layout, Path.Combine(dir, "plain.extxyz"), Path.Combine(dir, "plain.extxyz.json"), Created);
            Assert.Equal(File.ReadAllBytes(x), File.ReadAllBytes(plain.ExtxyzPath));
        }
        finally
        {
            Directory.Delete(dir, recursive: true);
        }
    }

    /// <summary>I67-D D454: JSON を閉じた直後 (公開の直前の確かめの前) の取り消しは取り消し (名前の変更は 0 回、一時ファイルは残らない、段階は Manifest のまま)。
    /// 同じ時点の取り消しで片付けに失敗したら、残った可能性のあるパス (2 つの一時ファイル) を例外の Data に載せ、背景の Task を通しても結果の文に出る (消さない。D414・D450)</summary>
    [Fact]
    public async Task CancelRightBeforePublishingCancelsAndReportsWhatMayRemain()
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
            Assert.Equal((0, 2, TrajectoryExportStage.Manifest, 13L), (files.Moved.Count, files.Deleted.Count, progress.Stage, progress.Frames));
            Assert.Empty(Directory.GetFiles(dir));
            Assert.Null(e.Data[TrajectoryExportFiles.LeftPathsKey]);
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
            Assert.Null(published);
            Assert.IsAssignableFrom<OperationCanceledException>(error);
            var left = Assert.IsType<string[]>(error!.Data[TrajectoryExportFiles.LeftPathsKey]);
            Assert.Equal(stuck.CreatedPaths, left);
            Assert.Equal(2, Directory.GetFiles(dir).Length);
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
