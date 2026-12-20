using ReciPro.Atomistics.Execution;
using ReciPro.Atomistics.Presentation;
using ReciPro.Atomistics.Runs;

namespace ReciPro.Atomistics.Tests.Presentation;

/// <summary>261218Cl 追加 (D364、codex2 I57-D D364・I58-D D365・I65-D D437〜D441): Sandbox の釦・加熱と延長の要求の追跡・統計の区間の版と緑の線 (MDViewerController・FormMDSimulation から切り出した判定)</summary>
public class SandboxPresentationTests
{
    static readonly Guid Run = Guid.NewGuid();

    static SessionSnapshot Snap(SessionState state, HeatingPhase? phase = null, IReadOnlyList<SessionCommandRecord>? commands = null, Guid? run = null,
        IReadOnlyList<IntervalResult>? completed = null, IntervalResult? current = null, long? through = null) =>
        new(run ?? Run, 1, state, phase is { } p ? new RunProgress(0, 0, p, RunSegment.LowEquilibration, 0, 0, null, null) : null, null, null,
            completed ?? [], current, commands ?? [], TimelineThroughStep: through);

    /// <summary>置き換えの前の FormMDSimulation.UpdateButtons の式 (a1a862a8) をそのまま写したもの (I65-D D442: 前後で同じ入力に同じ答え)</summary>
    static (bool Start, bool Pause, bool Resume, bool Heat, bool Extend, bool Reset) Before(bool hasSession, bool resetting, bool failed, bool pending, SessionSnapshot? s)
    {
        var has = hasSession && !resetting && !failed;
        var phase = s?.Progress?.Phase;
        return (!hasSession && !resetting && !failed,
            has && s?.State == SessionState.Running,
            has && s?.State == SessionState.Paused,
            has && !pending && s?.State is SessionState.Waiting or SessionState.Paused && s?.Progress?.Phase == HeatingPhase.AwaitingHeating,
            has && !pending && s?.State is SessionState.Running or SessionState.Paused or SessionState.Waiting
                && phase is HeatingPhase.LowStatistics or HeatingPhase.AwaitingHeating or HeatingPhase.HighStatistics or HeatingPhase.Completed,
            hasSession && !resetting || failed);
    }

    [Fact]
    public void Buttons_match_the_form_before_the_extraction_for_every_state()
    {
        var snapshots = new List<SessionSnapshot?> { null };
        foreach (var state in Enum.GetValues<SessionState>())
        {
            snapshots.Add(Snap(state));
            foreach (var phase in Enum.GetValues<HeatingPhase>()) snapshots.Add(Snap(state, phase));
        }
        var count = 0;
        foreach (var (source, hasSession, resetting) in new[] { (SandboxSource.Ready, false, false), (SandboxSource.Experiment, true, false), (SandboxSource.Stopping, false, true) })
            foreach (var failed in new[] { false, true })
                foreach (var held in new[] { false, true })
                    foreach (var s in snapshots)
                    {
                        var b = SandboxButtons.From(source, s, failed, held);
                        Assert.Equal(Before(hasSession, resetting, failed, held, s), (b.Start, b.Pause, b.Resume, b.Heat, b.Extend, b.Reset));
                        count++;
                    }
        Assert.Equal(3 * 2 * 2 * (1 + 6 * 9), count);
    }

    [Fact]
    public void Buttons_specific_cases()
    {
        // Waiting では一時停止できない。保留中でも一時停止・再開は止めない
        Assert.False(SandboxButtons.From(SandboxSource.Experiment, Snap(SessionState.Waiting, HeatingPhase.AwaitingHeating), false, false).Pause);
        Assert.True(SandboxButtons.From(SandboxSource.Experiment, Snap(SessionState.Paused, HeatingPhase.LowStatistics), false, true).Resume);
        // Waiting + Completed では高温を続けられる
        var done = SandboxButtons.From(SandboxSource.Experiment, Snap(SessionState.Waiting, HeatingPhase.Completed), false, false);
        Assert.Equal((true, ExtendKind.ContinueHigh, false), (done.Extend, done.ExtendKind, done.Heat));
        // 実験が無くても表示の失敗の後は Reset できる。停止を待つ間も (再入は Controller が拒む)
        Assert.True(SandboxButtons.From(SandboxSource.Ready, null, true, false).Reset);
        Assert.True(SandboxButtons.From(SandboxSource.Stopping, null, true, false).Reset);
        // ファイル (V3b) では計算の釦をすべて止める
        var file = SandboxButtons.From(SandboxSource.File, Snap(SessionState.Paused, HeatingPhase.AwaitingHeating), false, false);
        //Assert.Equal((false, false, false, false, false, false), (file.Start, file.Pause, file.Resume, file.Heat, file.Extend, file.Reset)); // 261218Cl 変更前 (V3b)
        Assert.Equal((false, false, false, false, false, true), (file.Start, file.Pause, file.Resume, file.Heat, file.Extend, file.Reset)); // 261218Cl 変更 (V3b、I69-D D468): Reset は「ファイルを閉じる」
        // 延長の釦の種類 (I65-D D447: 段階ごとに)
        foreach (var (phase, kind) in new[] { (HeatingPhase.LowEquilibration, ExtendKind.Generic), (HeatingPhase.LowStatistics, ExtendKind.ExtendLow),
            (HeatingPhase.AwaitingHeating, ExtendKind.ContinueLow), (HeatingPhase.HeatingPending, ExtendKind.Generic), (HeatingPhase.HighEquilibration, ExtendKind.Generic),
            (HeatingPhase.HighStatistics, ExtendKind.ExtendHigh), (HeatingPhase.Completed, ExtendKind.ContinueHigh), (HeatingPhase.Faulted, ExtendKind.Generic) })
            Assert.Equal(kind, SandboxButtons.From(SandboxSource.Experiment, Snap(SessionState.Running, phase), false, false).ExtendKind);
        Assert.Equal(ExtendKind.Generic, SandboxButtons.From(SandboxSource.Experiment, null, false, false).ExtendKind);
    }

    static SessionCommandRecord Record(long number, bool accepted) => new(number, SessionCommandKind.Heat, accepted, 0, accepted ? null : "not waiting");

    /// <summary>I58-D D365・I65-D D437 の表: Faulted の後に遅れて届く却下も拾い、別の記録に隠れず、実験ごとに区切る</summary>
    [Fact]
    public void Request_tracker_follows_the_number_across_a_fault_and_stops_at_the_run()
    {
        var t = new RequestTracker();
        t.Begin(Run, 7);
        Assert.Equal((true, 7L, (SessionCommandRecord?)null), (t.Held, t.Tracked, t.Rejected));
        t.Observe(Snap(SessionState.Running));
        Assert.True(t.Held);
        t.Observe(Snap(SessionState.Faulted)); // 記録なし: 釦は解くが番号は探し続ける
        Assert.Equal((false, 7L), (t.Held, t.Tracked));
        var rejected = Record(7, false);
        t.Observe(Snap(SessionState.Faulted, commands: [rejected]));
        Assert.Equal((false, 0L), (t.Held, t.Tracked));
        Assert.Same(rejected, t.Rejected);
        t.Observe(Snap(SessionState.Faulted, commands: [rejected, Record(8, true)])); // 後の別の記録に隠れない
        Assert.Same(rejected, t.Rejected);
        t.Clear();
        Assert.Equal((false, 0L, (SessionCommandRecord?)null), (t.Held, t.Tracked, t.Rejected));

        // 別の実験の同じ番号の記録は見ない
        var next = Guid.NewGuid();
        t.Begin(next, 7);
        t.Observe(Snap(SessionState.Running, commands: [Record(7, false)])); // 前の実験の Snapshot
        Assert.Equal((true, 7L, (SessionCommandRecord?)null), (t.Held, t.Tracked, t.Rejected));
        t.Observe(Snap(SessionState.Running, commands: [Record(7, true)], run: next));
        Assert.Equal((false, 0L, (SessionCommandRecord?)null), (t.Held, t.Tracked, t.Rejected));

        // 受け付けなし (番号 0) は待たず、却下も作らない。新しい要求は前の却下を消す
        t.Begin(next, 9);
        t.Observe(Snap(SessionState.Running, commands: [Record(9, false)], run: next));
        Assert.NotNull(t.Rejected);
        t.Begin(next, 0);
        Assert.Equal((false, 0L, (SessionCommandRecord?)null), (t.Held, t.Tracked, t.Rejected));
        t.Observe(Snap(SessionState.Faulted, commands: [Record(0, false)], run: next));
        Assert.Null(t.Rejected);

        // 停止 (Stopped) の後に遅れて届く却下も Faulted と同じ (I65-D D447)
        t.Begin(next, 11);
        t.Observe(Snap(SessionState.Stopped, run: next));
        Assert.Equal((false, 11L), (t.Held, t.Tracked));
        t.Observe(Snap(SessionState.Stopped, commands: [Record(11, false)], run: next));
        Assert.Equal((false, 0L, 11L), (t.Held, t.Tracked, t.Rejected?.Number));
    }

    static IntervalResult Result(RunSegment segment, long b, long through, long end, long? version) =>
        new(Run, segment, b, through, end, version, 0, 0, 0, 0, null!, default, null);

    /// <summary>I57-D D364 (確定後の延長でどの版を使うか): 低温 v1 (歩 50,000) → 70,000 へ延長して集め直し → v2。版が替われば平均が同じでも替える</summary>
    [Fact]
    public void Latest_interval_follows_the_extension()
    {
        var v1 = Result(RunSegment.LowStatistics, 10_000, 50_000, 50_000, 1);
        Assert.Same(v1, Assert.Single(SandboxIntervals.Latest(Snap(SessionState.Waiting, completed: [v1]))));
        var collecting = Result(RunSegment.LowStatistics, 10_000, 55_000, 70_000, null);
        Assert.Same(collecting, Assert.Single(SandboxIntervals.Latest(Snap(SessionState.Running, completed: [v1], current: collecting))));
        var behind = Result(RunSegment.LowStatistics, 10_000, 50_000, 70_000, null); // 途中の結果が確定版より先へ進んでいなければ確定版
        Assert.Same(v1, Assert.Single(SandboxIntervals.Latest(Snap(SessionState.Running, completed: [v1], current: behind))));
        var v2 = Result(RunSegment.LowStatistics, 10_000, 70_000, 70_000, 2);
        var high = Result(RunSegment.HighStatistics, 80_000, 90_000, 120_000, null);
        var latest = SandboxIntervals.Latest(Snap(SessionState.Running, completed: [v1, v2], current: high));
        Assert.Equal([v2, high], latest);
        var equilibration = Result(RunSegment.HighEquilibration, 70_000, 75_000, 80_000, null); // 平衡化の区間は出さない
        Assert.Same(v2, Assert.Single(SandboxIntervals.Latest(Snap(SessionState.Running, completed: [v1, v2], current: equilibration))));
    }

    /// <summary>I57-D D366・I57-P P315 (転記の失敗でどの参照線を出せるか): 確定した最新の低温の版がグラフの範囲の先なら、緑の線を出さず古い版へも戻らない</summary>
    [Fact]
    public void Green_line_needs_the_last_completed_low_version_inside_the_graph()
    {
        var v1 = Result(RunSegment.LowStatistics, 10_000, 50_000, 50_000, 1);
        Assert.False(SandboxIntervals.LowLineOnGraph(Snap(SessionState.Waiting, completed: [v1], through: 49_999)));
        Assert.True(SandboxIntervals.LowLineOnGraph(Snap(SessionState.Waiting, completed: [v1], through: 50_000)));
        Assert.Empty(SandboxIntervals.OnGraph(Snap(SessionState.Waiting, completed: [v1], through: 49_999)));
        var v2 = Result(RunSegment.LowStatistics, 10_000, 70_000, 70_000, 2);
        var s = Snap(SessionState.Waiting, completed: [v1, v2], through: 60_000);
        Assert.False(SandboxIntervals.LowLineOnGraph(s)); // v1 は範囲内でも戻らない
        Assert.Same(v2, SandboxIntervals.LastCompletedLow(s));
        Assert.Empty(SandboxIntervals.OnGraph(s));
        Assert.False(SandboxIntervals.LowLineOnGraph(Snap(SessionState.Running, through: 100_000))); // 確定した版が無い
        Assert.False(SandboxIntervals.LowLineOnGraph(Snap(SessionState.Running, completed: [v1]))); // 転記の上限が無い
    }

    /// <summary>261219Cl 追加 (A4、I74-D D513): 「T の結晶」の釦は、実験があって計算中・一時停止・待ちで、ファイルの操作が無く、確定した統計の区間 (版あり) があるときだけ</summary>
    [Fact]
    public void Add_crystal_needs_a_completed_statistics_interval()
    {
        var v1 = Result(RunSegment.LowStatistics, 10_000, 50_000, 50_000, 1);
        var running = Result(RunSegment.LowStatistics, 10_000, 30_000, 50_000, null);
        var equilibration = Result(RunSegment.LowEquilibration, 0, 10_000, 10_000, 1);
        bool Add(SandboxSource source, SessionSnapshot s, bool failed = false, FileOperation file = FileOperation.Idle) => SandboxButtons.From(source, s, failed, false, file).AddCrystal;
        foreach (var state in new[] { SessionState.Running, SessionState.Paused, SessionState.Waiting })
            Assert.True(Add(SandboxSource.Experiment, Snap(state, HeatingPhase.AwaitingHeating, completed: [equilibration, v1])));
        Assert.False(Add(SandboxSource.Experiment, Snap(SessionState.Running, HeatingPhase.LowStatistics, completed: [equilibration], current: running))); // 途中の結果・平衡化だけ
        Assert.False(Add(SandboxSource.Experiment, Snap(SessionState.Faulted, HeatingPhase.Faulted, completed: [v1])));
        Assert.False(Add(SandboxSource.Experiment, Snap(SessionState.Waiting, HeatingPhase.AwaitingHeating, completed: [v1]), failed: true)); // 表示が止まった
        Assert.False(Add(SandboxSource.Experiment, Snap(SessionState.Waiting, HeatingPhase.AwaitingHeating, completed: [v1]), file: FileOperation.Saving));
        Assert.False(SandboxButtons.From(SandboxSource.Experiment, Snap(SessionState.Waiting, HeatingPhase.AwaitingHeating, completed: [v1]), false, true).AddCrystal); // 261219Cl 追加 (I82-D D584): 加熱・延長の受理待ち
        Assert.False(Add(SandboxSource.File, Snap(SessionState.Waiting, HeatingPhase.AwaitingHeating, completed: [v1])));
        Assert.False(Add(SandboxSource.Stopping, Snap(SessionState.Waiting, HeatingPhase.AwaitingHeating, completed: [v1])));
    }

    /// <summary>261219Cl 追加 (A3a): 散漫の図の釦は、開いたファイル (区間は窓を開くときに確かめる) か、確定した統計の区間のある実験 (失敗の後も) で、
    /// 表示が止まっておらずファイルの操作が無いとき。受理待ちでも押せる (配置を読むだけ)</summary>
    [Fact]
    public void Diffuse_needs_a_file_or_a_completed_statistics_interval()
    {
        var v1 = Result(RunSegment.HighStatistics, 60_000, 100_000, 100_000, 1);
        bool Diffuse(SandboxSource source, SessionSnapshot? s, bool failed = false, bool held = false, FileOperation file = FileOperation.Idle) => SandboxButtons.From(source, s, failed, held, file).Diffuse;
        foreach (var state in new[] { SessionState.Running, SessionState.Paused, SessionState.Waiting, SessionState.Faulted, SessionState.Stopped })
            Assert.True(Diffuse(SandboxSource.Experiment, Snap(state, completed: [v1])));
        Assert.True(Diffuse(SandboxSource.Experiment, Snap(SessionState.Running, completed: [v1]), held: true));
        Assert.False(Diffuse(SandboxSource.Experiment, Snap(SessionState.Running, completed: [Result(RunSegment.LowEquilibration, 0, 10_000, 10_000, 1)])));
        Assert.False(Diffuse(SandboxSource.Experiment, Snap(SessionState.Running, completed: [v1]), failed: true));
        Assert.False(Diffuse(SandboxSource.Experiment, Snap(SessionState.Running, completed: [v1]), file: FileOperation.Saving));
        Assert.True(Diffuse(SandboxSource.File, null));
        Assert.False(Diffuse(SandboxSource.File, null, file: FileOperation.Opening));
        Assert.False(Diffuse(SandboxSource.Ready, null));
        Assert.False(Diffuse(SandboxSource.Stopping, Snap(SessionState.Running, completed: [v1])));
    }
}
