using ReciPro.Atomistics.Execution;
using ReciPro.Atomistics.Export;
using ReciPro.Atomistics.Model; // 261219Cl 追加 (指摘 3)
using ReciPro.Atomistics.Presentation;
using ReciPro.Atomistics.Runs;

namespace ReciPro.Atomistics.Tests.Presentation;

/// <summary>261218Cl 追加 (V3a、設計書 §8.15、codex2 I62-D D411・D414・D415): 保存の操作の状態 (同時に 1 件・取り消し・主画面を閉じる保留)・保存の間の釦・進み具合と結果の文言</summary>
public class SandboxSaveTests
{
    [Fact]
    public void SaveOperationMovesThroughItsStates()
    {
        var op = new SaveOperation();
        Assert.Equal((FileOperation.Idle, false), (op.State, op.Busy));
        Assert.False(op.Cancel());
        Assert.False(op.HoldClose()); // 何もしていなければそのまま閉じる
        Assert.Throws<InvalidOperationException>(() => op.Begin(new TrajectoryExportProgress(), 10));
        Assert.Throws<InvalidOperationException>(() => op.Finish());

        Assert.True(op.TryChoose());
        Assert.False(op.TryChoose()); // 同時に 1 件
        Assert.False(op.HoldClose()); // 選んでいる間 (窓のダイアログ) は保留しない
        op.Abandon();
        Assert.Equal(FileOperation.Idle, op.State);

        Assert.True(op.TryChoose());
        var progress = new TrajectoryExportProgress();
        var token = op.Begin(progress, 13);
        Assert.Equal((FileOperation.Saving, true, progress, 13L, false), (op.State, op.Busy, op.Progress, op.FrameCount, token.IsCancellationRequested));
        Assert.False(op.TryChoose());
        op.Abandon(); // 書いている間は何もしない
        Assert.Equal(FileOperation.Saving, op.State);
        Assert.True(op.Cancel());
        Assert.Equal((FileOperation.Cancelling, true), (op.State, token.IsCancellationRequested));
        Assert.False(op.Cancel()); // 2 度目は無い
        Assert.False(op.Finish()); // 閉じるのを保留していない
        Assert.Equal((FileOperation.Idle, null, 0L), (op.State, op.Progress, op.FrameCount));
        Assert.True(op.TryChoose()); // 終われば次を始められる
    }

    /// <summary>D414: 書いている間に主画面を閉じると、取り消しを要求して閉じるのを保留し、終わりで閉じ直す (取り消しの要求の後でも、閉じる保留は 1 回だけ)</summary>
    [Fact]
    public void ClosingWhileSavingCancelsAndClosesAfterTheEnd()
    {
        var op = new SaveOperation();
        op.TryChoose();
        var token = op.Begin(new TrajectoryExportProgress(), 5);
        Assert.True(op.HoldClose());
        Assert.Equal((FileOperation.Cancelling, true, true), (op.State, op.CloseRequested, token.IsCancellationRequested));
        Assert.True(op.HoldClose()); // 終わるまでは何度閉じても保留
        Assert.True(op.Finish());
        Assert.Equal((FileOperation.Idle, false), (op.State, op.CloseRequested));
        Assert.False(op.HoldClose());

        // 取り消しを要求した後に閉じても同じ
        op.TryChoose();
        op.Begin(new TrajectoryExportProgress(), 5);
        op.Cancel();
        Assert.True(op.HoldClose());
        Assert.True(op.Finish());
    }

    /// <summary>D414: 保存は実験があって操作が無いとき、取り消しは書いている間だけ、保持の間隔は実験が無いときだけ。保存の間は Reset を止め、ほかの釦は替えない</summary>
    [Fact]
    public void ButtonsDuringSave()
    {
        var running = new SessionSnapshot(Guid.NewGuid(), 1, SessionState.Running, new RunProgress(0, 0, HeatingPhase.LowStatistics, RunSegment.LowStatistics, 0, 0, null, null),
            null, null, [], null, []);
        foreach (var source in Enum.GetValues<SandboxSource>())
            foreach (var failed in new[] { false, true })
                foreach (var file in Enum.GetValues<FileOperation>())
                {
                    var b = SandboxButtons.From(source, running, failed, false, file);
                    var idle = SandboxButtons.From(source, running, failed, false);
                    //Assert.Equal((idle.Start, idle.Pause, idle.Resume, idle.Heat, idle.Extend, idle.ExtendKind), (b.Start, b.Pause, b.Resume, b.Heat, b.Extend, b.ExtendKind)); // 261218Cl 変更前 (V3b)
                    Assert.Equal((idle.Pause, idle.Resume, idle.Heat, idle.Extend, idle.ExtendKind), (b.Pause, b.Resume, b.Heat, b.Extend, b.ExtendKind));
                    Assert.Equal(idle.Start && file == FileOperation.Idle, b.Start); // 261218Cl 追加 (V3b、I69-D D468): ファイルの操作の間は開始しない
                    Assert.Equal(idle.Reset && file == FileOperation.Idle, b.Reset);
                    Assert.Equal(source == SandboxSource.Experiment && file == FileOperation.Idle, b.Save);
                    Assert.Equal(file == FileOperation.Saving, b.CancelSave);
                    //Assert.Equal(source == SandboxSource.Ready, b.Stride); // 261218Cl 変更前 (V3b)
                    Assert.Equal(source == SandboxSource.Ready && file == FileOperation.Idle, b.Stride);
                }
        Assert.True(SandboxButtons.From(SandboxSource.Experiment, running, true, false).Save); // 表示が止まっても保存はできる
    }

    [Fact]
    public void ProgressAndOutcomeTexts()
    {
        var p = new TrajectoryExportProgress();
        Assert.Equal("", SandboxSaveText.Progress(FileOperation.Idle, p, 10));
        Assert.Equal("Saving: 0 / 5,001 frames", SandboxSaveText.Progress(FileOperation.Saving, p, 5001));
        p.ReportFrames(1234);
        Assert.Equal("Saving: 1,234 / 5,001 frames", SandboxSaveText.Progress(FileOperation.Saving, p, 5001));
        p.Enter(TrajectoryExportStage.Manifest);
        Assert.Equal("Saving: writing the manifest", SandboxSaveText.Progress(FileOperation.Saving, p, 5001));
        p.Enter(TrajectoryExportStage.Publishing);
        Assert.Equal("Saving: publishing the files", SandboxSaveText.Progress(FileOperation.Saving, p, 5001));
        Assert.Equal("Cancellation requested...", SandboxSaveText.Progress(FileOperation.Cancelling, p, 5001));

        // 1 枚の成功は単数 (I68-D D461)
        Assert.Equal(("Saved 1 frame.\r\nC:\\a\\run.extxyz\r\nC:\\a\\run.extxyz.json", true),
            SandboxSaveText.Outcome(new TrajectoryExportPublished(@"C:\a\run.extxyz", @"C:\a\run.extxyz.json", new ExtxyzWriteResult(1, 100, new byte[32]), 50, DateTime.UnixEpoch), null));

        // 失敗・取り消しで残ったファイルを示す (消さない)
        var failure = new IOException("Disk full.");
        failure.Data[TrajectoryExportFiles.LeftPathsKey] = new[] { @"C:\a\.run.extxyz.1.tmp", @"C:\a\run.extxyz" };
        Assert.Equal(("The save failed: Disk full.\r\nCheck the following paths. Files may remain there or may have been replaced by another operation. Verify their contents before deleting anything:\r\n  C:\\a\\.run.extxyz.1.tmp\r\n  C:\\a\\run.extxyz", false),
            SandboxSaveText.Outcome(null, failure));
        var cancelled = new OperationCanceledException();
        cancelled.Data[TrajectoryExportFiles.LeftPathsKey] = new[] { @"C:\a\.run.json.2.tmp" };
        Assert.Equal(("The save was cancelled.\r\nCheck the following paths. Files may remain there or may have been replaced by another operation. Verify their contents before deleting anything:\r\n  C:\\a\\.run.json.2.tmp", false), SandboxSaveText.Outcome(null, cancelled));
        Assert.Equal(("The save failed: Disk full.", false), SandboxSaveText.Outcome(null, new IOException("Disk full.")));
    }

    /// <summary>261219Cl 追加 (作者の目視 12-19 の指摘 3): 計画の組成式 (L1₂ は A3B、B2 は AB、固溶体は計画の B の割合)</summary>
    [Fact]
    public void FormulaFollowsTheLattice()
    {
        static LjModel Pair(string a, string b) => new(LjElementTable.Get(a).Species, LjElementTable.Get(b).Species);
        Assert.Equal("Ar", SandboxSaveText.Formula(new StandardHeatingPlan()));
        Assert.Equal("Cu3Ar", SandboxSaveText.Formula(new StandardHeatingPlan(model: Pair("Cu", "Ar"), lattice: LatticeKind.L12)));
        Assert.Equal("NiAl", SandboxSaveText.Formula(new StandardHeatingPlan(model: Pair("Ni", "Al"), lattice: LatticeKind.B2)));
        Assert.Equal("Ar0.7Kr0.3", SandboxSaveText.Formula(new StandardHeatingPlan(model: Pair("Ar", "Kr"), lattice: LatticeKind.SolidSolution, fractionB: 0.3)));
    }
}
