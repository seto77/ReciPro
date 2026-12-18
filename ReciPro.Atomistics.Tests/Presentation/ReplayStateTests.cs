using ReciPro.Atomistics.Execution;
using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Presentation;
using ReciPro.Atomistics.Runs;

namespace ReciPro.Atomistics.Tests.Presentation;

/// <summary>261218Cl 追加 (D364、設計書 §8.15、codex2 I57-D D364・I62-D D422・I65-D D432〜D436・D441): 3D の再生の状態 (MDViewerController から切り出した判定)。
/// 表の交換と番号の確定・保留したドラッグと後の操作の順・描けない間の一時停止・解除の種類・更新の要求の取り出し</summary>
public class ReplayStateTests
{
    static readonly double Dt = new StandardHeatingPlan().TimeStepFs;
    static readonly Guid Run = Guid.NewGuid();

    static ConfigurationFrame F(long step)
    {
        var z = new double[1];
        var i = new int[1];
        return new ConfigurationFrame(step, Matrix3d.Identity, z, z, z, i, i, i);
    }

    static ConfigurationView View(RunSegment segment, long b, long q, int count, long q0 = 0, int generation = 0) =>
        new([.. Enumerable.Range(0, count).Select(j => F(b + (j + 1) * q))], count, segment, b, b + count * q, q0 == 0 ? q : q0, q, generation, 1, Dt);

    static SessionSnapshot Snap(long number, IReadOnlyList<ConfigurationView>? views, ConfigurationFrame? initial = null, long? heatApplied = null, Guid? run = null) =>
        new(run ?? Run, number, SessionState.Running,
            new RunProgress(0, 0, HeatingPhase.LowEquilibration, RunSegment.LowEquilibration, 0, 0, null, heatApplied), null, null, [], null, [],
            Configurations: views, InitialConfiguration: initial);

    /// <summary>標準の形 (歩 0 + 50 歩ごと、歩 100,000 まで 2,001 枚)。加熱は歩 50,001 に確定</summary>
    static SessionSnapshot Standard(long number = 1) => Snap(number, [View(RunSegment.LowEquilibration, 0, 50, 200), View(RunSegment.LowStatistics, 10_000, 50, 800),
        View(RunSegment.HighEquilibration, 50_000, 50, 200), View(RunSegment.HighStatistics, 60_000, 50, 800)], F(0), heatApplied: 50_001);

    static double Ps(long step) => step * Dt / 1000;

    /// <summary>不変条件 (D432): Live なら番号 −1、再生中なら表の中。表と Snapshot は同じ番号</summary>
    static void AssertInvariant(ReplayState r)
    {
        if (r.Mode == ReplayMode.Live) Assert.Equal(-1, r.Index);
        else Assert.InRange(r.Index, 0, r.Timeline!.Count - 1);
        if (r.Timeline is { } t) Assert.Equal((t.RunId, t.SnapshotNumber), (r.TimelineSnapshot!.RunId, r.TimelineSnapshot.Number));
    }

    static ReplayState Paused(SessionSnapshot s, long step)
    {
        var r = new ReplayState(Dt);
        r.Update(s, 0, true, true);
        r.SeekIndex((int)r.Timeline!.IndexAtOrBefore(step), 0, true);
        Assert.Equal((ReplayMode.Paused, step), (r.Mode, r.ShownStep));
        r.TakeChanges();
        return r;
    }

    /// <summary>I63-D D426: 間引きの直後に、新表の番号が旧表で表示していた番号と同じでも、時刻で選んだ配置へ作り直す (新旧の表の番号を比べない)</summary>
    [Fact]
    public void Drag_applied_after_thinning_uses_the_new_table_even_if_the_index_matches()
    {
        var before = Snap(1, [View(RunSegment.LowEquilibration, 0, 50, 4000)], F(0)); // 歩 50 i (i ≤ 4,000)
        var r = Paused(before, 55_000); // 番号 1,100
        Assert.Equal(1100, r.Index);
        r.SeekTime(Ps(110_000));
        var thinned = Snap(2, [View(RunSegment.LowEquilibration, 0, 100, 2000, q0: 50, generation: 1)], F(0)); // 歩 100 i: 歩 110,000 も番号 1,100
        r.Update(thinned, 1, true, true);
        Assert.Equal((ReplayMode.Paused, 1100L, 110_000L), (r.Mode, r.Index, r.ShownStep));
        Assert.True(r.TakeChanges().RecomputeScene);
        Assert.Equal("", r.Note);
        AssertInvariant(r);
    }

    /// <summary>I63-D D427・I63-P P388: 保留したドラッグの位置を、位置を基準にする操作 (Play・1 枚送り・速さ) の前に適用する</summary>
    [Fact]
    public void Pending_drag_is_the_base_of_play_step_and_speed()
    {
        var s = Standard();
        var step = Paused(s, 5_000);
        step.SeekTime(Ps(19_200));
        step.Step(+1, 1, true);
        Assert.Equal(19_250, step.ShownStep);

        var play = Paused(s, 5_000);
        play.SeekTime(Ps(19_200));
        play.PlayPause(1, true);
        Assert.Equal((ReplayMode.Playing, 19_200L), (play.Mode, play.ShownStep));
        play.Update(s, 1 + Ps(525) / 2, true, true); // 2 ps/s で 525 歩分 (歩 19,725 → 表示は 19,700)
        Assert.Equal(19_700, play.ShownStep);

        var speed = Paused(s, 5_000);
        speed.SeekTime(Ps(19_200));
        speed.SetSpeed(20, 1, true);
        Assert.Equal((ReplayMode.Paused, 19_200L, 20.0), (speed.Mode, speed.ShownStep, speed.SpeedPsPerSecond));
        Assert.False(speed.HasPendingSeek);
    }

    /// <summary>I63-D D427: 位置を直接選ぶ操作 (加熱の直前・トラックバー・Live) は古いドラッグの保留を捨てる (次の Update で戻らない)</summary>
    [Fact]
    public void Direct_choices_discard_the_pending_drag()
    {
        var s = Standard();
        var heat = Paused(s, 5_000);
        heat.SeekTime(Ps(19_200));
        heat.BeforeHeating(1, true);
        heat.Update(s, 2, true, true);
        Assert.Equal((ReplayMode.Paused, 50_000L), (heat.Mode, heat.ShownStep));

        var bar = Paused(s, 5_000);
        bar.SeekTime(Ps(19_200));
        bar.SeekIndex(10, 1, true);
        bar.Update(s, 2, true, true);
        Assert.Equal(500, bar.ShownStep);

        var live = Paused(s, 5_000);
        live.SeekTime(Ps(19_200));
        Assert.True(live.Live());
        live.Update(s, 2, true, true);
        Assert.Equal((ReplayMode.Live, -1L), (live.Mode, live.Index));
        Assert.False(live.Live());
        live.SeekTime(Ps(19_200)); // Live では控えない
        Assert.False(live.HasPendingSeek);
    }

    /// <summary>I60-D D390: 描けない (隠れた・最小化) と、同じ配置のままでも一時停止にし、配置 (説明の Paused) と操作欄の作り直しを求める</summary>
    [Fact]
    public void Hidden_viewer_pauses_and_asks_for_the_scene_even_on_the_same_frame()
    {
        var s = Standard();
        var r = new ReplayState(Dt);
        r.Update(s, 0, true, true);
        r.PlayPause(10, true);
        r.Update(s, 10.001, true, true);
        var shown = r.ShownStep;
        r.TakeChanges();
        r.Update(s, 10.002, true, canRender: false);
        Assert.Equal((ReplayMode.Paused, shown), (r.Mode, r.ShownStep));
        Assert.Equal(new ReplayChanges(true, true, false), r.TakeChanges());
        r.Update(s, 500, true, canRender: false); // 一時停止の間の時間は足さない
        Assert.Equal(shown, r.ShownStep);
    }

    /// <summary>I65-D D433: 後片付けの要求は一度だけ。後片付けの UI からの呼び戻し (ドラッグの終わり) が足した要求は次の取り出しに残る</summary>
    [Fact]
    public void Cleanup_is_taken_once_and_callbacks_during_it_are_kept()
    {
        var s = Standard();
        var r = Paused(s, 5_000);
        r.Track(true);
        r.TakeChanges();
        r.Stop("failed");
        Assert.Equal(new ReplayChanges(true, true, true), r.TakeChanges());
        r.Track(false); // 後片付けの EndReplayDrag → トラックバーのドラッグの終わり
        Assert.Equal(new ReplayChanges(false, true, false), r.TakeChanges());
        Assert.Equal(new ReplayChanges(false, false, false), r.TakeChanges());
        Assert.Equal((ReplayMode.Live, "failed"), (r.Mode, r.Error));
        AssertInvariant(r);
        r.Update(s, 1, false, true); // GL が無くなる: Live では何も解除しない (操作欄だけ直す)
        Assert.Equal(new ReplayChanges(false, true, false), r.TakeChanges());
        r.PlayPause(2, glUsable: false); // GL が無ければ再生しない
        Assert.Equal(ReplayMode.Live, r.Mode);
    }

    /// <summary>I60-D D392: 再生中に GL が使えなくなったら解除 (後片付けつき。表は保つ)。表が空になっても解除</summary>
    [Fact]
    public void Lost_gl_or_empty_table_stops_the_replay()
    {
        var s = Standard();
        var r = Paused(s, 5_000);
        r.Update(s, 1, glUsable: false, true);
        Assert.Equal((ReplayMode.Live, ""), (r.Mode, r.Error));
        Assert.True(r.TakeChanges().Cleanup);
        Assert.NotNull(r.Timeline);

        var e = Paused(s, 5_000);
        e.Update(Snap(2, [], null), 1, true, true);
        Assert.Equal((ReplayMode.Live, 0L), (e.Mode, e.Timeline!.Count));
        Assert.True(e.TakeChanges().Cleanup);
    }

    /// <summary>I61-D D400・I65-D D435: 操作欄の失敗の後は、正常な Snapshot が来ても Clear (リセット) まで再生しない</summary>
    [Fact]
    public void Failed_bar_blocks_replay_until_clear()
    {
        var s = Standard();
        var r = Paused(s, 5_000);
        r.FailBar("Replay controls failed: x (Reset to try again)");
        Assert.True(r.BarFailed);
        r.Update(Standard(2), 1, true, true);
        r.PlayPause(2, true);
        r.SeekIndex(10, 2, true);
        r.Step(+1, 2, true);
        r.BeforeHeating(2, true);
        Assert.Equal(ReplayMode.Live, r.Mode);
        Assert.StartsWith("Replay controls failed", r.Error);
        r.Clear();
        Assert.Equal((false, "", (ReplayTimeline?)null), (r.BarFailed, r.Error, r.Timeline));
        Assert.True(r.TakeChanges().Cleanup);
        r.Update(Standard(3), 3, true, true);
        r.PlayPause(3, true);
        Assert.Equal(ReplayMode.Playing, r.Mode);
    }

    /// <summary>I60-D D393: 表を作れない Snapshot は再生を解除して理由を残し (Live は続く)、次に作れたら理由を消す</summary>
    [Fact]
    public void Failed_table_keeps_live_and_the_reason_until_the_next_good_snapshot()
    {
        var r = Paused(Standard(), 5_000);
        var broken = Snap(2, [View(RunSegment.LowStatistics, 1000, 50, 2), View(RunSegment.LowEquilibration, 0, 50, 2)], null); // 逆順
        r.Update(broken, 1, true, true);
        Assert.Equal(ReplayMode.Live, r.Mode);
        Assert.StartsWith("Replay is not available", r.Error);
        Assert.Null(r.Timeline);
        Assert.True(r.TakeChanges().Cleanup);
        r.Update(broken, 2, true, true); // 同じ Snapshot では作り直さない (後片付けを繰り返さない)
        Assert.False(r.TakeChanges().Cleanup);
        r.Update(Standard(3), 3, true, true);
        Assert.Equal(("", 2001L), (r.Error, r.Timeline!.Count));
        Assert.True(r.TakeChanges().RecomputeScene);
        AssertInvariant(r);
    }

    /// <summary>I60-D D391・I60-P P350・I65-D D446 (詳細 20 の低温の統計の最初の間引き。b = 10,000、3,710 枚 → 歩 84,220 で 1,855 枚、間隔 20 → 40):
    /// 一時停止の位置が新表で消えたときだけ知らせる。残る配置は新旧の表で同じもの (参照を共有)</summary>
    [Theory]
    [InlineData(84_180L, 84_160L, true)]
    [InlineData(84_200L, 84_200L, false)]
    public void First_thinning_while_paused_notes_only_a_vanished_step(long paused, long shown, bool noted)
    {
        var log = new ConfigurationLog(RunSegment.LowStatistics, 10_000, 20, 3_710, 1, Dt);
        for (long s = 10_001; s <= 84_219; s++) log.Commit(log.Prepare(s, log.Keeps(s) ? F(s) : null));
        var head = View(RunSegment.LowEquilibration, 0, 50, 200);
        var r = Paused(Snap(1, [head, log.View], F(0)), paused);
        var before = r.Timeline!;
        Assert.Equal((1 + 200 + 3_710L, 84_200L), (before.Count, before.LastStep));
        log.Commit(log.Prepare(84_220, null)); // 間引き
        r.Update(Snap(2, [head, log.View], F(0)), 1, true, true);
        var after = r.Timeline!;
        Assert.Equal((1 + 200 + 1_855L, 84_200L, 40L), (after.Count, after.LastStep, after[after.Count - 1].Stride));
        Assert.Same(before[before.IndexAtOrBefore(84_200)].Frame, after[after.IndexAtOrBefore(84_200)].Frame);
        Assert.Equal((ReplayMode.Paused, shown), (r.Mode, r.ShownStep));
        Assert.Equal(noted, r.Note.Contains($"showing step {shown:N0} instead of {paused:N0}"));
        AssertInvariant(r);
    }

    /// <summary>I65-D D443: 再生で表示する配置が進んだら 3D の作り直しを求め、同じ配置なら求めない。Snapshot だけ替われば (配置は同じでも) 説明のために求める</summary>
    [Fact]
    public void Playing_asks_for_the_scene_only_when_the_frame_or_snapshot_changes()
    {
        var s = Standard();
        var r = new ReplayState(Dt);
        r.Update(s, 0, true, true);
        r.PlayPause(0, true);
        Assert.Equal(0, r.ShownStep);
        r.TakeChanges();
        r.Update(s, 0.12, true, true); // 0.24 ps = 55.6 歩
        Assert.Equal(50, r.ShownStep);
        Assert.Equal(new ReplayChanges(true, true, false), r.TakeChanges());
        r.Update(s, 0.13, true, true); // 60.3 歩: 同じ配置
        Assert.Equal(50, r.ShownStep);
        Assert.Equal(new ReplayChanges(false, false, false), r.TakeChanges());
        r.Update(s with { Number = 2 }, 0.13, true, true); // 配置の参照は同じ、Snapshot だけ新しい (熱力学・楕円体・間隔の説明が替わり得る)
        Assert.Equal((50L, ReplayMode.Playing), (r.ShownStep, r.Mode));
        Assert.Equal(new ReplayChanges(true, true, false), r.TakeChanges());
    }

    /// <summary>I65-D D447: Clear の直後は、同じ実験・同じ番号の Snapshot でも表を作り直す</summary>
    [Fact]
    public void Clear_forgets_the_seen_snapshot()
    {
        var s = Standard();
        var r = new ReplayState(Dt);
        r.Update(s, 0, true, true);
        r.Clear();
        Assert.Null(r.Timeline);
        r.Update(s, 1, true, true);
        Assert.Equal(2001, r.Timeline!.Count);
    }

    /// <summary>D379・I60-P P350: トラックバーのドラッグの間は始めた時点の表で番号を歩にし、いまの表で消えていたら知らせる (b = 7、q = 1 → 2 で歩 70 → 69)</summary>
    [Fact]
    public void Trackbar_drag_uses_the_table_at_its_start()
    {
        var head = View(RunSegment.LowEquilibration, 0, 7, 1);
        var r = new ReplayState(Dt);
        r.Update(Snap(1, [head, View(RunSegment.LowStatistics, 7, 1, 64)]), 0, true, true); // 歩 7, 8, …, 71
        r.Track(true);
        r.Update(Snap(2, [head, View(RunSegment.LowStatistics, 7, 2, 32, q0: 1, generation: 1)]), 0, true, true); // 歩 7, 9, …, 71
        r.SeekIndex(63, 1, true); // 始めた時点の表の番号 63 = 歩 70
        Assert.Equal((ReplayMode.Paused, 69L), (r.Mode, r.ShownStep));
        Assert.Contains("showing step 69 instead of 70", r.Note);
        r.Track(false);
        r.SeekIndex(31, 2, true); // ドラッグの後はいまの表の番号 (31 = 歩 69)
        Assert.Equal((69L, ""), (r.ShownStep, r.Note));
    }

    /// <summary>D374・I65-D D435: 終わりで一時停止し、配置が増えても自動で再開しない。Clear (リセット) でも選んだ速さを保つ</summary>
    [Fact]
    public void End_pauses_without_auto_resume_and_clear_keeps_the_speed()
    {
        var r = new ReplayState(Dt);
        var small = Snap(1, [View(RunSegment.LowEquilibration, 0, 50, 4)], F(0));
        r.Update(small, 0, true, true);
        r.SetSpeed(20, 0, true);
        r.PlayPause(0, true);
        r.TakeChanges();
        r.Update(small, 10, true, true);
        Assert.Equal((ReplayMode.Paused, 200L), (r.Mode, r.ShownStep));
        Assert.Equal(new ReplayChanges(true, true, false), r.TakeChanges()); // 配置が同じでも説明を Paused に (I60-D D390)
        r.Update(Snap(2, [View(RunSegment.LowEquilibration, 0, 50, 8)], F(0)), 20, true, true);
        Assert.Equal((ReplayMode.Paused, 200L), (r.Mode, r.ShownStep));
        r.Clear();
        Assert.Equal((ReplayMode.Live, 20.0, -1L), (r.Mode, r.SpeedPsPerSecond, r.Index));
    }

    /// <summary>I62-D D406・I62-P P368: グラフの縦線をつかんだら、再生中はその時点で一時停止する (一時停止中・Live では何もしない)</summary>
    [Fact]
    public void Grabbing_the_graph_line_pauses_a_playing_replay()
    {
        var s = Standard();
        var r = new ReplayState(Dt);
        r.Update(s, 0, true, true);
        r.PlayPause(0, true);
        r.GrabGraph(Ps(1_025) / 2); // 歩 1,025 → 表示は 1,000
        Assert.Equal((ReplayMode.Paused, 1_000L), (r.Mode, r.ShownStep));
        r.TakeChanges();
        r.GrabGraph(5);
        Assert.Equal(new ReplayChanges(false, false, false), r.TakeChanges());
        r.SeekTime(Ps(2_000));
        r.Update(s, 6, true, true);
        Assert.Equal(2_000, r.ShownStep);
        AssertInvariant(r);
    }

    /// <summary>新しい実験 (別の RunId) の Snapshot は、番号が同じでも表を作り直す</summary>
    [Fact]
    public void A_new_run_rebuilds_even_with_the_same_number()
    {
        var r = new ReplayState(Dt);
        r.Update(Standard(5), 0, true, true);
        var other = Snap(5, [View(RunSegment.LowEquilibration, 0, 50, 4)], F(0), run: Guid.NewGuid());
        r.Update(other, 1, true, true);
        Assert.Equal((other.RunId, 5L, 5L), (r.Timeline!.RunId, r.Timeline.SnapshotNumber, r.Timeline.Count));
    }
}
