using ReciPro.Atomistics.Execution;
using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Runs;

namespace ReciPro.Atomistics.Tests.Execution;

/// <summary>261218Cl 追加 (V2、設計書 §8.14、codex2 I59-D D370〜D374・D382・D383・D388・I59-P P329〜P332・P334・P335・P347): 再生の表 (歩の順・窓の規則・間引き・熱力学の照合・楕円体の出典) と再生の時計
/// (端数を捨てない・時刻で探す・一時停止と速さの変更で飛ばない・終わりで止まる)</summary>
public class ReplayTimelineTests
{
    static readonly double Dt = new StandardHeatingPlan().TimeStepFs; // 4.312698831964424 fs

    static ConfigurationFrame F(long step, int atoms = 1)
    {
        var z = new double[atoms];
        var i = new int[atoms];
        return new ConfigurationFrame(step, Matrix3d.Identity, z, z, z, i, i, i);
    }

    static ConfigurationView View(RunSegment segment, long b, long q, int count, int atoms = 1, double? dt = null, long q0 = 0, int generation = 0) =>
        new([.. Enumerable.Range(0, count).Select(j => F(b + (j + 1) * q, atoms))], count, segment, b, b + count * q, q0 == 0 ? q : q0, q, generation, atoms, dt ?? Dt);

    /// <summary>標準の実験の形: 歩 0 + 低温の平衡化 (b = 0) 200 枚・低温の統計 (b = 10,000) 800 枚・高温の平衡化 (b = 50,000) 200 枚・高温の統計 (b = 60,000) 800 枚 = 2,001 枚</summary>
    static ReplayTimeline Standard() => new(Dt, F(0), [View(RunSegment.LowEquilibration, 0, 50, 200), View(RunSegment.LowStatistics, 10_000, 50, 800),
        View(RunSegment.HighEquilibration, 50_000, 50, 200), View(RunSegment.HighStatistics, 60_000, 50, 800)]);

    static long Shown(ReplayTimeline t, ReplayCursor c, double now) => t.StepAt(c.Resolve(t, now));

    [Fact]
    public void Standard_timeline_reads_steps_and_segments_in_order()
    {
        var t = Standard();
        Assert.Equal((2001L, 0L, 100_000L, 1), (t.Count, t.FirstStep!.Value, t.LastStep!.Value, t.AtomCount));
        Assert.Equal(((RunSegment?)null, 0L), (t[0].Segment, t[0].Stride));
        Assert.Equal((RunSegment.LowStatistics, 50_000L, 10_000L, 50L), (t[1000].Segment!.Value, t[1000].Frame.Step, t[1000].BaseStep, t[1000].Stride));
        Assert.Equal((RunSegment.HighEquilibration, 50_050L), (t[1001].Segment!.Value, t[1001].Frame.Step)); // 加熱の確定は歩 50,001、最初の高温の配置は 50,050 (P332)
        for (long i = 0; i < t.Count; i++) Assert.Equal(t[i].Frame.Step, t.StepAt(i));
        Assert.Equal(-1, new ReplayTimeline(Dt, null, [View(RunSegment.LowEquilibration, 0, 50, 3)]).IndexAtOrBefore(49));
        Assert.Equal(0, t.IndexAtOrBefore(49));
        Assert.Equal(1000, t.IndexAtOrBefore(50_000));
        Assert.Equal(1000, t.IndexAtOrBefore(50_049));
        Assert.Equal(1001, t.IndexAtOrBefore(50_050));
        Assert.Equal(2000, t.IndexAtOrBefore(1_000_000));
        Assert.Equal(-1, t.IndexAtOrBefore(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => t[2001]);
        Assert.Throws<ArgumentOutOfRangeException>(() => t.StepAt(-1));
    }

    /// <summary>261218Cl 追加 (グラフの縦線のドラッグ、I62-P P367・I62-D D408): 時刻から最も近い配置 (時刻の中点は前・その前後の 1 ulp で替わる・範囲の外は端・空は −1・
    /// 非有限は例外・配置の時刻からは同じ配置)。中点 (歩 1,950 と 2,000 の時刻の平均) を歩へ換算すると 1975.0000000000002 になり、歩で比べると後を選んでしまう</summary>
    [Fact]
    public void Nearest_frame_to_a_dragged_time()
    {
        var t = Standard();
        double Ps(long step) => t.ElapsedPs(0, step);
        var (i1950, i2000) = (t.IndexAtOrBefore(1950), t.IndexAtOrBefore(2000));
        Assert.Equal((39L, 40L), (i1950, i2000));
        var mid = (Ps(1950) + Ps(2000)) / 2;
        Assert.Equal(mid - Ps(1950), Ps(2000) - mid); // 標準の Δt で等距離 (0.10781747079911064 ps)
        Assert.NotEqual(1975.0, mid * 1000 / Dt); // 歩へ換算すると中点からずれる (P367 の反例)
        Assert.Equal((i1950, i1950, i2000), (t.IndexNearestTime(mid), t.IndexNearestTime(Math.BitDecrement(mid)), t.IndexNearestTime(Math.BitIncrement(mid))));
        var mid475 = (Ps(450) + Ps(500)) / 2; // D408 の反例 (歩 450 と 500)
        Assert.Equal(t.IndexAtOrBefore(450), t.IndexNearestTime(mid475));
        Assert.Equal((0L, 0L, 2000L), (t.IndexNearestTime(-1e12), t.IndexNearestTime(0), t.IndexNearestTime(1e12)));
        foreach (var i in new long[] { 0, 1, 199, 200, 999, 1000, 1001, 1500, 2000 })
            Assert.Equal(i, t.IndexNearestTime(Ps(t.StepAt(i)))); // 縦線は配置の時刻に置く
        var gap = new ReplayTimeline(Dt, F(0), [View(RunSegment.LowEquilibration, 0, 50, 0), View(RunSegment.LowStatistics, 100, 50, 2)]); // 歩 0・150・200
        Assert.Equal((0L, 0L, 1L, 2L), (gap.IndexNearestTime(gap.ElapsedPs(0, 74)), gap.IndexNearestTime(gap.ElapsedPs(0, 75)), gap.IndexNearestTime(gap.ElapsedPs(0, 76)), gap.IndexNearestTime(gap.ElapsedPs(0, 176))));
        Assert.Equal(-1L, new ReplayTimeline(Dt, null, null).IndexNearestTime(10));
        Assert.Throws<ArgumentOutOfRangeException>(() => t.IndexNearestTime(double.NaN));
        Assert.Throws<ArgumentOutOfRangeException>(() => t.IndexNearestTime(double.PositiveInfinity));
    }

    [Fact]
    public void Empty_initial_only_and_zero_frame_windows()
    {
        var empty = new ReplayTimeline(Dt, null, null);
        Assert.Equal((0L, (long?)null, (long?)null, -1L), (empty.Count, empty.FirstStep, empty.LastStep, empty.IndexAtOrBefore(5)));
        var c = new ReplayCursor();
        c.Play(empty, 0);
        Assert.Equal((ReplayMode.Live, -1L), (c.Mode, c.Resolve(empty, 0)));

        var only = new ReplayTimeline(Dt, F(0), []);
        Assert.Equal((1L, 0L), (only.Count, only.IndexAtOrBefore(100)));
        c.Play(only, 0); // 1 枚では再生しない
        Assert.Equal(ReplayMode.Live, c.Mode);

        var gap = new ReplayTimeline(Dt, F(0), [View(RunSegment.LowEquilibration, 0, 50, 0), View(RunSegment.LowStatistics, 100, 50, 2)]);
        Assert.Equal((3L, 0L, 1L, 150L), (gap.Count, gap.IndexAtOrBefore(149), gap.IndexAtOrBefore(150), gap.StepAt(1)));
    }

    [Fact]
    public void Disordered_or_inconsistent_windows_are_rejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new ReplayTimeline(0, null, null));
        Assert.Throws<ArgumentException>(() => new ReplayTimeline(Dt, null, [View(RunSegment.LowEquilibration, 0, 50, 4), View(RunSegment.LowStatistics, 150, 50, 2)])); // 重なり
        Assert.Throws<ArgumentException>(() => new ReplayTimeline(Dt, null, [View(RunSegment.LowStatistics, 1000, 50, 2), View(RunSegment.LowEquilibration, 0, 50, 2)])); // 逆順
        Assert.Throws<ArgumentException>(() => new ReplayTimeline(Dt, F(100), [View(RunSegment.LowEquilibration, 0, 50, 2)])); // 歩 0 の配置より前
        Assert.Throws<ArgumentException>(() => new ReplayTimeline(Dt, F(0, 2), [View(RunSegment.LowEquilibration, 0, 50, 2)])); // 原子数
        Assert.Throws<ArgumentException>(() => new ReplayTimeline(Dt, null, [View(RunSegment.LowEquilibration, 0, 50, 2, dt: 2 * Dt)])); // 時間刻み
        //var wrong = new ConfigurationView([F(50), F(120)], 2, RunSegment.LowEquilibration, 0, 100, 50, 50, 0, 1, Dt); // 窓の中の歩が規則と違う // 261218Cl 変更前 (I61-P P362: 窓の終わりの検査で先に拒まれていた)
        var wrong = new ConfigurationView([F(50), F(90)], 2, RunSegment.LowEquilibration, 0, 100, 50, 50, 0, 1, Dt); // 窓の中の歩が規則と違う (窓の終わりの中)
        Assert.Throws<ArgumentException>(() => new ReplayTimeline(Dt, null, [wrong]));
        // 261218Cl 追加 (I60-D D395・I60-P P355)
        Assert.Throws<ArgumentException>(() => new ReplayTimeline(Dt, F(100), [])); // 歩 0 でない最初の配置
        Assert.Throws<ArgumentException>(() => new ReplayTimeline(Dt, F(0), [View(RunSegment.LowEquilibration, 0, 50, 0, atoms: 2)])); // 0 件の窓の原子数
        Assert.Throws<ArgumentException>(() => new ReplayTimeline(Dt, null, [View(RunSegment.HighStatistics, 0, 50, 2), View(RunSegment.LowStatistics, 100, 50, 2)])); // 区間の種類の逆順
        var beyond = new ConfigurationView([F(50)], 1, RunSegment.LowEquilibration, 0, 49, 50, 50, 0, 1, Dt); // 配置が窓の終わりより後
        Assert.Throws<ArgumentException>(() => new ReplayTimeline(Dt, null, [beyond]));
        var observed = new ConfigurationView([F(50)], 1, RunSegment.LowEquilibration, 0, 99, 50, 50, 0, 1, Dt); // 観測は歩 99 まで、次の b = 60 (区間が重なる)
        Assert.Throws<ArgumentException>(() => new ReplayTimeline(Dt, null, [observed, View(RunSegment.LowStatistics, 60, 50, 1)]));
        Assert.Equal(3, new ReplayTimeline(Dt, null, [observed, View(RunSegment.LowStatistics, 99, 50, 2)]).Count);
        // 261218Cl 追加 (I61-P P363): 負の b、0 件の窓の直後の同じ b
        Assert.Throws<ArgumentException>(() => new ReplayTimeline(Dt, null, [View(RunSegment.LowEquilibration, -50, 50, 2)]));
        Assert.Throws<ArgumentException>(() => new ReplayTimeline(Dt, null, [View(RunSegment.LowEquilibration, 100, 50, 0), View(RunSegment.LowStatistics, 100, 50, 1)]));
    }

    [Theory]
    [InlineData(2.0, 1530, 1500)]
    [InlineData(0.5, 382, 350)]
    public void Clock_keeps_the_fraction_over_33_ms_ticks(double speed, long reached, long shown)
    {
        var t = Standard();
        var c = new ReplayCursor();
        c.SetSpeed(speed, t, 0);
        c.Play(t, 0);
        var steps = new List<long>();
        for (var i = 1; i <= 100; i++) steps.Add(Shown(t, c, i * 0.033));
        Assert.Equal(reached, (long)Math.Floor(100 * 0.033 * speed * 1000 / Dt));
        Assert.Equal(shown, steps[^1]);
        // 261218Cl 追加 (I60-D D398): 1 歩ごとの表で、同じ時計が実際にその歩へ届く
        var fine = new ReplayTimeline(Dt, F(0), [View(RunSegment.LowEquilibration, 0, 1, 2000)]);
        var f = new ReplayCursor();
        f.SetSpeed(speed, fine, 0);
        f.Play(fine, 0);
        long last = 0;
        for (var i = 1; i <= 100; i++) last = Shown(fine, f, i * 0.033);
        Assert.Equal(reached, last);
        Assert.True(steps.Distinct().Count() > 5); // 表示した歩から進め直すと 0 のまま動かない (P329・D373)
        // 1 回で渡しても分けて渡しても同じ
        var once = new ReplayCursor();
        once.SetSpeed(speed, t, 0);
        once.Play(t, 0);
        Assert.Equal(shown, Shown(t, once, 3.3));
    }

    [Fact]
    public void Exact_frame_time_selects_that_frame()
    {
        var t = Standard();
        var exact = t.ElapsedPs(0, 250) / 2; // 2 ps/s での経過秒。整数の歩を経由すると 249.99999999999997 → 歩 200 (P330)
        foreach (var (now, step) in new[] { (exact, 250L), (Math.BitDecrement(exact), 200L), (Math.BitIncrement(exact), 250L) })
        {
            var c = new ReplayCursor();
            c.Play(t, 0);
            Assert.Equal(step, Shown(t, c, now));
        }
    }

    [Fact]
    public void Pause_resume_and_speed_change_do_not_jump()
    {
        var t = Standard();
        var c = new ReplayCursor();
        c.Play(t, 10);
        Assert.Equal(450, Shown(t, c, 11)); // 2 ps = 463.7 歩
        c.Pause(t, 11);
        Assert.Equal((ReplayMode.Paused, 450L), (c.Mode, Shown(t, c, 500))); // 一時停止 (隠す・最小化) の間の時間は足さない
        c.Play(t, 500);
        Assert.Equal(650, Shown(t, c, 500.5)); // 計 3 ps = 695.6 歩
        c.SetSpeed(20, t, 500.5);
        Assert.Equal(1150, Shown(t, c, 500.6)); // 3 + 2 ps = 1,159.3 歩
        Assert.Throws<ArgumentOutOfRangeException>(() => c.SetSpeed(0, t, 501));
        //Assert.Throws<ArgumentOutOfRangeException>(() => c.Resolve(t, 400)); // 時計の逆行 // 261218Cl 変更前 (I60)
        Assert.Equal(1150, Shown(t, c, 400)); // 261218Cl 変更 (I60-D D396・I60-P P356): 前に受けた時刻より前は前の時刻とみなす (戻らない)
        Assert.Equal(1150, Shown(t, c, 500.55));
        Assert.Throws<ArgumentOutOfRangeException>(() => c.Resolve(t, double.NaN));
        // 261218Cl 追加 (I61-D D401・I61-P P364): 状態に依らず非有限の時刻を拒み、何も替えない
        var idle = new ReplayCursor();
        Assert.Throws<ArgumentOutOfRangeException>(() => idle.Resolve(t, double.NaN));
        Assert.Throws<ArgumentOutOfRangeException>(() => idle.Pause(t, double.PositiveInfinity));
        Assert.Throws<ArgumentOutOfRangeException>(() => idle.SetSpeed(5, t, double.NaN));
        Assert.Equal((ReplayMode.Live, 2.0), (idle.Mode, idle.SpeedPsPerSecond));
        c.GoLive();
        Assert.Equal((ReplayMode.Live, -1L), (c.Mode, c.Resolve(t, 600)));
    }

    [Fact]
    public void Time_runs_at_the_same_rate_across_a_change_of_stride()
    {
        var t = new ReplayTimeline(Dt, F(0), [View(RunSegment.LowEquilibration, 0, 50, 20), View(RunSegment.LowStatistics, 1000, 100, 10, q0: 50, generation: 1)]);
        foreach (var (target, step) in new[] { (1050L, 1000L), (1150L, 1100L), (1199L, 1100L), (1200L, 1200L) })
        {
            var c = new ReplayCursor();
            c.Play(t, 0);
            Assert.Equal(step, Shown(t, c, t.ElapsedPs(0, target) / 2));
        }
        Assert.Equal((100L, 50L), (t[25].Stride, t[25].InitialStride));
    }

    [Fact]
    public void End_pauses_and_play_continues_only_if_more_frames_arrived()
    {
        var small = new ReplayTimeline(Dt, F(0), [View(RunSegment.LowEquilibration, 0, 50, 4)]);
        var c = new ReplayCursor();
        c.Play(small, 0);
        Assert.Equal(200, Shown(small, c, 1e6));
        Assert.Equal((ReplayMode.Paused, 200L), (c.Mode, c.AnchorStep)); // 終わりで時計も止める (P330)
        var grown = new ReplayTimeline(Dt, F(0), [View(RunSegment.LowEquilibration, 0, 50, 8)]);
        Assert.Equal((200L, ReplayMode.Paused), (Shown(grown, c, 2e6), c.Mode)); // 増えても自動では再開しない (D374)
        c.Play(grown, 2e6);
        Assert.Equal(250, Shown(grown, c, 2e6 + grown.ElapsedPs(0, 75) / 2)); // 続きから (歩 200 + 75 歩相当)
        c.Pause(grown, 2e6 + 1);
        c.Play(small, 3e6); // 先が無ければ先頭から
        Assert.Equal(0, Shown(small, c, 3e6));
    }

    /// <summary>261218Cl 追加 (I60-D D389・I60-P P349): 次の Resolve より先に、終わりを越えてから一時停止・速さの変更をしても、越えた時間を持ち越さない
    /// (持ち越すと、後で配置が増えたときに一時停止のまま先の配置 = 加熱の後へ移る)</summary>
    [Fact]
    public void Pause_or_speed_change_past_the_end_stops_at_the_last_frame()
    {
        var small = new ReplayTimeline(Dt, F(0), [View(RunSegment.LowEquilibration, 0, 50, 4)]); // 歩 200 まで (0.86 ps)
        var grown = new ReplayTimeline(Dt, F(0), [View(RunSegment.LowEquilibration, 0, 50, 8)]);
        var c = new ReplayCursor();
        c.SetSpeed(20, small, 0);
        c.Play(small, 0);
        Assert.Equal(150, Shown(small, c, 0.04)); // 0.8 ps = 185 歩
        c.Pause(small, 0.06); // 1.2 ps = 278 歩 (終わりを越えた)
        Assert.Equal((ReplayMode.Paused, 200L), (c.Mode, c.AnchorStep));
        Assert.Equal(200, Shown(grown, c, 10));
        var s = new ReplayCursor();
        s.SetSpeed(20, small, 0);
        s.Play(small, 0);
        s.SetSpeed(5, small, 0.06);
        Assert.Equal((ReplayMode.Paused, 200L, 200L, 5.0), (s.Mode, s.AnchorStep, Shown(grown, s, 10), s.SpeedPsPerSecond));
        var m = new ReplayCursor(); // 途中の一時停止は端数を保つ
        m.SetSpeed(20, grown, 0);
        m.Play(grown, 0);
        m.Pause(grown, 0.06);
        Assert.Equal((ReplayMode.Paused, 250L), (m.Mode, Shown(grown, m, 10)));
    }

    [Fact]
    public void Thinning_keeps_the_step_and_a_failed_outer_observer_keeps_the_older_generation()
    {
        // I46 の例: b = 7、K = 64、q = 1。前の区間の最後の配置は歩 7
        var log = new ConfigurationLog(RunSegment.LowStatistics, 7, 1, 64, 1, Dt);
        for (long s = 8; s <= 71; s++) log.Commit(log.Prepare(s, log.Keeps(s) ? F(s) : null));
        var before = View(RunSegment.LowEquilibration, 0, 7, 1);
        var at71 = new ReplayTimeline(Dt, null, [before, log.View]);
        var c = new ReplayCursor();
        c.Seek(70);
        Assert.Equal(70, Shown(at71, c, 0));
        log.Commit(log.Prepare(72, null)); // 間引き (q = 2、歩 9, 11, …, 71)
        var thinned = new ReplayTimeline(Dt, null, [before, log.View]);
        Assert.Equal((69L, 70L), (Shown(thinned, c, 0), c.AnchorStep)); // 歩で保つ (D372・P331)
        Assert.Equal((2L, 1L), (thinned[thinned.IndexAtOrBefore(70)].Stride, thinned[thinned.IndexAtOrBefore(70)].InitialStride));
        Assert.Equal(RunSegment.LowEquilibration, thinned[thinned.IndexAtOrBefore(8)].Segment); // 歩 8 は消え、前の区間の歩 7 へ
        var failed = new ReplayTimeline(Dt, null, [before, log.ViewThrough(71)]); // 外側の観測者が失敗: Snapshot は間引きの前の世代
        Assert.Equal((70L, 1L), (Shown(failed, c, 0), failed[failed.IndexAtOrBefore(70)].Stride));
    }

    [Fact]
    public void Thermodynamic_values_need_the_same_segment_base_and_step()
    {
        var log = new SampleLog<TimelineThermodynamic>(chunkSize: 2);
        foreach (var (segment, b, step) in new[] { (RunSegment.LowEquilibration, 0L, 45L), (RunSegment.LowEquilibration, 0L, 50L), (RunSegment.LowStatistics, 50L, 55L), (RunSegment.LowStatistics, 50L, 100L) })
            log.Add(new TimelineThermodynamic(segment, b, 0, new ThermodynamicSample(step, step, 0, 0, null, 1, 1, 0)));
        var samples = log.View;
        var t = new ReplayTimeline(Dt, F(0), [View(RunSegment.LowEquilibration, 0, 50, 1), View(RunSegment.LowStatistics, 50, 50, 2)]);
        Assert.True(ReplayTimeline.TryFindThermodynamic(samples, t[1], out var s50));
        Assert.Equal(50, s50.TemperatureK);
        Assert.True(ReplayTimeline.TryFindThermodynamic(samples, t[2], out var s100));
        Assert.Equal(100, s100.Step);
        Assert.False(ReplayTimeline.TryFindThermodynamic(samples, t[3], out _)); // 歩 150 は標本が無い (持ち越さない)
        Assert.False(ReplayTimeline.TryFindThermodynamic(samples, t[0], out _)); // 歩 0
        var other = new ReplayEntry(1, F(50), RunSegment.LowStatistics, 0, 50, 50); // 同じ歩でも区間が違えば使わない
        Assert.False(ReplayTimeline.TryFindThermodynamic(samples, other, out _));
    }

    static IntervalResult Result(RunSegment segment, long b, long through, long version) =>
        new(Guid.Empty, segment, b, through, through, version, 0, 0, 0, 0, null!, default, null);

    [Fact]
    public void Replay_ellipsoids_come_from_the_completed_version_that_holds_the_step()
    {
        static ReplayEntry At(RunSegment? segment, long b, long step) => new(0, F(step), segment, b, 50, 50);
        var v1 = Result(RunSegment.LowStatistics, 10_000, 50_000, 1);
        IntervalResult[] collecting = [v1];
        // 低温 v1 (歩 50,000 まで) の後に 70,000 まで延長して集め直している (P335 の表)
        Assert.Same(v1, ReplayTimeline.EllipsoidSource(collecting, At(RunSegment.LowStatistics, 10_000, 30_000), 55_000, out var s));
        Assert.Equal(ReplayEllipsoidStatus.Available, s);
        Assert.Same(v1, ReplayTimeline.EllipsoidSource(collecting, At(RunSegment.LowStatistics, 10_000, 50_000), 55_000, out _));
        Assert.Null(ReplayTimeline.EllipsoidSource(collecting, At(RunSegment.LowStatistics, 10_000, 52_000), 55_000, out s));
        Assert.Equal(ReplayEllipsoidStatus.AfterCompleted, s);
        var v2 = Result(RunSegment.LowStatistics, 10_000, 70_000, 2);
        IntervalResult[] done = [v1, v2, Result(RunSegment.HighStatistics, 80_000, 120_000, 1)];
        Assert.Same(v2, ReplayTimeline.EllipsoidSource(done, At(RunSegment.LowStatistics, 10_000, 30_000), 120_000, out _));
        Assert.Same(v2, ReplayTimeline.EllipsoidSource(done, At(RunSegment.LowStatistics, 10_000, 52_000), 120_000, out _)); // 高温の確定の後も、低温の配置には低温の版
        Assert.Null(ReplayTimeline.EllipsoidSource(done, At(RunSegment.HighEquilibration, 70_000, 70_050), 120_000, out s));
        Assert.Equal(ReplayEllipsoidStatus.NotStatistics, s);
        Assert.Null(ReplayTimeline.EllipsoidSource(done, At(null, 0, 0), 120_000, out s));
        Assert.Equal(ReplayEllipsoidStatus.NotStatistics, s);
        Assert.Null(ReplayTimeline.EllipsoidSource([v1], At(RunSegment.HighStatistics, 60_000, 70_000), 80_000, out s));
        Assert.Equal(ReplayEllipsoidStatus.NotCompleted, s);
        Assert.Null(ReplayTimeline.EllipsoidSource([v1], At(RunSegment.LowStatistics, 10_000, 30_000), 49_999, out s)); // 転記の失敗で確定版が範囲を越える
        Assert.Equal(ReplayEllipsoidStatus.BeyondTimeline, s);
        Assert.Null(ReplayTimeline.EllipsoidSource([v1], At(RunSegment.LowStatistics, 0, 30_000), 55_000, out s)); // b が違う区間
        Assert.Equal(ReplayEllipsoidStatus.NotCompleted, s);
    }
}
