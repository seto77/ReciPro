using System.Diagnostics;
using ReciPro.Atomistics.Execution;
using ReciPro.Atomistics.Forces;
using ReciPro.Atomistics.Runs;
using ReciPro.Atomistics.Tests.Fixtures;

namespace ReciPro.Atomistics.Tests.Execution;

/// <summary>261217Cl 追加 (M6a、設計書 §8.12「M6a の設計」、codex2 I30-D D184・I30-P P173): 背景実行。時間で待って歩数を比べない (同期は試験用の力場の待ちと、
/// Snapshot の条件を待つ繰り返し。期限は止まったときの検出だけ)。同期実行との一致、力場の評価中の一時停止、各状態からの停止、加熱の要求と確定、
/// 加熱直後の失敗、完了からの延長、古い・不適切な要求の却下、初期化の失敗、三重バッファの所有と整合</summary>
public class MdSessionTests
{
    /// <summary>短い区間の条件 (4³、7・13・11 歩)</summary>
    static StandardHeatingPlan Small => new(cellsPerEdge: 4, equilibrationSteps: 7, statisticsSteps: 13, extensionSteps: 11);

    static readonly TimeSpan Limit = TimeSpan.FromSeconds(60);

    /// <summary>Snapshot が条件を満たすまで待つ (期限を過ぎたら最後の Snapshot を添えて失敗)</summary>
    static SessionSnapshot WaitFor(MdSession session, Func<SessionSnapshot, bool> condition)
    {
        var clock = Stopwatch.StartNew();
        while (true)
        {
            var s = session.Snapshot;
            if (condition(s)) return s;
            if (clock.Elapsed > Limit) throw new TimeoutException($"The condition was not reached; last snapshot: {s}");
            Thread.Sleep(1);
        }
    }

    static bool IsCompleted(SessionSnapshot s) => s.State == SessionState.Waiting && s.Progress?.Phase == HeatingPhase.Completed;

    /// <summary>指定した回の評価で、到達を知らせて解放まで待つ力場の包み (初期の評価が 0 回目)</summary>
    sealed class BlockingProvider(IForceProvider inner, long blockAt, ManualResetEventSlim reached, ManualResetEventSlim release) : IForceProvider
    {
        public long Calls;

        public ForceCapabilities Capabilities => inner.Capabilities;

        public ForceResult Evaluate(in ForceInput input, in NeighborView neighbors, ForceOutput output)
        {
            if (Interlocked.Increment(ref Calls) - 1 == blockAt)
            {
                reached.Set();
                if (!release.Wait(Limit)) throw new TimeoutException("The test did not release the force evaluation.");
            }
            return inner.Evaluate(input, neighbors, output);
        }
    }

    /// <summary>指定した歩の OnCompleted で、内側へ渡す前に (afterInner なら内側が観測した後に) 投げる観測者の包み</summary>
    sealed class FailingObserver(IStepObserver inner, long failAt, bool afterInner = false) : IStepObserver
    {
        public void OnStarted(in CompletedStepView initial) => inner.OnStarted(initial);

        public void OnCompleted(in CompletedStepView step)
        {
            if (afterInner) inner.OnCompleted(step);
            if (step.Step == failAt) throw new InvalidOperationException("Observer failed.");
            if (!afterInner) inner.OnCompleted(step);
        }
    }

    /// <summary>261217Cl 追加 (M6b): 観測者の区間の標本を順に連結した時系列 (区間の基準からの漂いつき)</summary>
    static (TimelineThermodynamic[] Thermodynamic, TimelineStructural[] Structural) Expected(HeatingObserver o) =>
        (o.Segments.SelectMany(s => s.Thermodynamic.Select(x => new TimelineThermodynamic(s.Segment, s.BaseStep, x.EffectiveDriftEv - s.BaseDriftEv, x))).ToArray(),
         o.Segments.SelectMany(s => s.Structural.Select(x => new TimelineStructural(s.Segment, s.BaseStep, x))).ToArray());

    /// <summary>同期実行を reason まで進める (失敗・0 歩で別の理由なら試験の失敗。I35-D D207)</summary>
    static void AdvanceTo(HeatingExperiment x, AdvanceStopReason reason)
    {
        while (true)
        {
            var r = x.Advance(long.MaxValue);
            if (r.Reason == reason) return;
            Assert.NotEqual(AdvanceStopReason.Faulted, r.Reason);
            Assert.True(r.AdvancedSteps > 0, $"The run stopped at {r.Reason} without advancing.");
        }
    }

    static T[] All<T>(SampleView<T> view) where T : unmanaged
    {
        var a = new T[view.Count];
        Assert.Equal(a.Length, view.CopyTo(0, a));
        return a;
    }

    /// <summary>同じ条件の同期実行 (加熱待ちで直ちに加熱) と、毎歩発行・30 fps の背景実行で、発行した区間の結果 (RunId を除く)・進行・最後のフレームの配置が同じ。
    /// 30 fps の側は UI が途中で一度もフレームを取らない (表示を落としても観測は落ちない)。加熱は待ちの 20 歩で受け付け、21 歩で確定。結果の RunId はセッションの RunId。
    /// Snapshot の結果・記録の一覧は IList に読み替えても書き換えられない (I32-P P177)</summary>
    [Fact]
    public void BackgroundMatchesSynchronous()
    {
        var sync = new HeatingExperiment(Small);
        AdvanceTo(sync, AdvanceStopReason.AwaitingHeating);
        sync.Heat();
        AdvanceTo(sync, AdvanceStopReason.Completed);
        foreach (var rate in new[] { double.PositiveInfinity, 30 })
        {
            using var s = new MdSession(Small, rate, rate);
            Assert.Equal((SessionState.Created, 0L), (s.Snapshot.State, s.Frame.Number));
            s.Start();
            Assert.Equal(20L, WaitFor(s, x => x.State == SessionState.Waiting).Progress!.Value.Step);
            var heat = s.RequestHeat();
            var done = WaitFor(s, IsCompleted);
            Assert.Equal(sync.CompletedResults.Select(r => r with { RunId = Guid.Empty }), done.CompletedResults.Select(r => r with { RunId = Guid.Empty }));
            Assert.All(done.CompletedResults, r => Assert.Equal(s.RunId, r.RunId));
            Assert.Equal(sync.Run.Progress, done.Progress!.Value);
            Assert.Equal((21L, 40L), (done.Progress.Value.HeatAppliedAtStep!.Value, done.LastObservedStep!.Value));
            Assert.Equal([new SessionCommandRecord(heat, SessionCommandKind.Heat, true, 20)], done.Commands);
            Assert.Same(done.CompletedResults[^1], done.Current);
            Assert.Throws<NotSupportedException>(() => ((IList<IntervalResult>)done.CompletedResults)[0] = done.Current!);
            Assert.Throws<NotSupportedException>(() => ((IList<SessionCommandRecord>)done.Commands)[0] = done.Commands[0]);
            Assert.True(s.TryAcquireFrame());
            var f = s.Frame;
            var v = sync.Run.Current;
            Assert.Equal((s.RunId, 40L, RunSegment.HighStatistics, 27L), (f.RunId, f.Step, f.Segment, f.SegmentBaseStep));
            Assert.Equal(v.X.ToArray(), f.X.ToArray());
            Assert.Equal(v.ImageZ.ToArray(), f.ImageZ.ToArray());
            Assert.Equal((v.TemperatureK, v.PressureEvPerA3, Small.HighTemperatureK), (f.TemperatureK, f.PressureEvPerA3, f.TargetTemperatureK!.Value));
            Near.Relative(Math.Cbrt(v.Cell.VolumeA3) / 4, f.LatticeConstantA, 1e-15, "a");
        }
    }

    /// <summary>5 歩目の力場の評価中に一時停止を要求して解放すると、5 歩目を終えて止まる (6 歩目の評価を始めない)。受け付けた歩は 5。
    /// 一時停止中は Snapshot・フレームが 5 歩のまま。再開すると加熱待ち (20 歩) まで進む</summary>
    [Fact]
    public void PauseDuringForceEvaluation()
    {
        using ManualResetEventSlim reached = new(), release = new();
        BlockingProvider? forces = null;
        using var s = new MdSession(Small, double.PositiveInfinity, double.PositiveInfinity, lj => forces = new BlockingProvider(lj, 5, reached, release));
        try
        {
            s.Start();
            Assert.True(reached.Wait(Limit));
            var pause = s.RequestPause();
            release.Set();
            var paused = WaitFor(s, x => x.State == SessionState.Paused);
            Assert.Equal((5L, 6L), (paused.Progress!.Value.Step, Interlocked.Read(ref forces!.Calls)));
            Assert.Equal([new SessionCommandRecord(pause, SessionCommandKind.Pause, true, 5)], paused.Commands);
            Assert.True(s.TryAcquireFrame());
            Assert.Equal(5L, s.Frame.Step);
            Assert.Same(paused, s.Snapshot);
            var resume = s.RequestResume();
            var waiting = WaitFor(s, x => x.State == SessionState.Waiting);
            Assert.Equal((20L, true), (waiting.Progress!.Value.Step, waiting.Commands[^1] == new SessionCommandRecord(resume, SessionCommandKind.Resume, true, 5)));
        }
        finally
        {
            release.Set();
        }
    }

    /// <summary>止める: 力場の評価中 (その歩を終えて止まる)・一時停止中・加熱待ち・完了の各状態から Stop が終わりを待って true、状態は Stopped。
    /// 停止の後は Snapshot が変わらず、要求は 0 (受けない)、Start は InvalidOperationException。始めていないセッションの Stop も RequestStop も Stopped (I32-D D190)、
    /// 始める前の要求は 0 (I33-D D194・I33-P P179)。Dispose は 2 回呼べ、その後の Start は ObjectDisposedException</summary>
    [Fact]
    public void StopFromEachState()
    {
        using (ManualResetEventSlim reached = new(), release = new())
        {
            var s = new MdSession(Small, double.PositiveInfinity, double.PositiveInfinity, lj => new BlockingProvider(lj, 3, reached, release));
            s.Start();
            Assert.True(reached.Wait(Limit));
            s.RequestStop();
            release.Set();
            Assert.True(s.Stop(Limit));
            Assert.Equal((SessionState.Stopped, 3L), (s.Snapshot.State, s.Snapshot.Progress!.Value.Step));
            s.Dispose();
        }
        foreach (var setup in new Action<MdSession>[]
        {
            s => { WaitFor(s, x => x.State == SessionState.Waiting); s.RequestPause(); WaitFor(s, x => x.State == SessionState.Paused); },
            s => WaitFor(s, x => x.State == SessionState.Waiting),
            s => { WaitFor(s, x => x.State == SessionState.Waiting); s.RequestHeat(); WaitFor(s, IsCompleted); },
        })
        {
            var s = new MdSession(Small, double.PositiveInfinity, double.PositiveInfinity);
            s.Start();
            setup(s);
            Assert.True(s.Stop(Limit));
            var stopped = s.Snapshot;
            Assert.Equal(SessionState.Stopped, stopped.State);
            Assert.Equal(0L, s.RequestPause());
            Assert.Same(stopped, s.Snapshot);
            Assert.Throws<InvalidOperationException>(s.Start);
            s.Dispose();
            s.Dispose();
            Assert.Throws<ObjectDisposedException>(s.Start);
        }
        var never = new MdSession(Small);
        Assert.True(never.Stop());
        Assert.Equal(SessionState.Stopped, never.Snapshot.State);
        Assert.Throws<InvalidOperationException>(never.Start);
        never.Dispose();
        var requested = new MdSession(Small);
        Assert.Equal((0L, 0L), (requested.RequestPause(), requested.RequestHeat()));
        requested.RequestStop();
        Assert.Equal((SessionState.Stopped, 0L), (requested.Snapshot.State, requested.RequestPause()));
        Assert.Throws<InvalidOperationException>(requested.Start);
        requested.Dispose();
    }

    /// <summary>加熱を受け付けた (20 歩) 後の最初の高温の歩 (21 歩、21 回目の評価) が失敗すると Faulted: 積分の失敗で完成歩・観測済みとも 20、要求は 20 で確定なし、
    /// 発行した最後の結果は低温の統計。失敗の後の要求は却下。積分器の想定外の例外 (3 歩目) は IntegrationException で完成歩 2</summary>
    [Fact]
    public void FailuresAreRecordedWithTheirSteps()
    {
        using (var s = new MdSession(Small, double.PositiveInfinity, double.PositiveInfinity, lj => new FailingProvider(lj) { FailAt = 21 }))
        {
            s.Start();
            WaitFor(s, x => x.State == SessionState.Waiting);
            var heat = s.RequestHeat();
            var f = WaitFor(s, x => x.State == SessionState.Faulted);
            Assert.Equal((SessionFailureKind.Integration, 20L, 20L, 21L), (f.Failure!.Kind, f.Failure.CompletedStep!.Value, f.Failure.LastObservedStep!.Value, f.Failure.StepFailure!.AttemptedStep));
            Assert.Equal((20L, (long?)null, HeatingPhase.Faulted), (f.Progress!.Value.HeatRequestedAtStep!.Value, f.Progress.Value.HeatAppliedAtStep, f.Progress.Value.Phase));
            Assert.Equal((2, RunSegment.LowStatistics), (f.CompletedResults.Count, f.CompletedResults[^1].Segment));
            Assert.Equal(new SessionCommandRecord(heat, SessionCommandKind.Heat, true, 20), f.Commands[0]);
            var resume = s.RequestResume();
            var rejected = WaitFor(s, x => x.Commands.Count == 2).Commands[1];
            Assert.Equal((resume, false, SessionState.Faulted), (rejected.Number, rejected.Accepted, s.Snapshot.State));
        }
        using (var s = new MdSession(Small, double.PositiveInfinity, double.PositiveInfinity, lj => new FailingProvider(lj) { FailAt = 3, Exception = () => new InvalidOperationException("Injected.") }))
        {
            s.Start();
            var f = WaitFor(s, x => x.State == SessionState.Faulted).Failure!;
            Assert.Equal((SessionFailureKind.IntegrationException, 2L, 2L, "Injected."), (f.Kind, f.CompletedStep!.Value, f.LastObservedStep!.Value, f.Exception!.Message));
        }
        using (var s = new MdSession(Small, wrapForces: _ => throw new InvalidOperationException("No forces.")))
        {
            s.Start();
            var f = WaitFor(s, x => x.State == SessionState.Faulted);
            Assert.Equal((SessionFailureKind.Initialization, (long?)null, (RunProgress?)null), (f.Failure!.Kind, f.Failure.CompletedStep, f.Progress));
            Assert.False(s.TryAcquireFrame());
            Assert.Equal(0L, s.Frame.Number);
        }
    }

    /// <summary>I32-D・I32-P: 観測者が 7 歩目で投げると Observer で完成歩 7・観測済み 6。区間の結果は無く、途中の結果は 6 歩まで、フレームは 7 歩。
    /// 停止の後も原因は同じ (同じ参照) で、状態は Stopped</summary>
    [Fact]
    public void ObserverFailureKeepsTheCompletedStep()
    {
        using var s = new MdSession(Small, double.PositiveInfinity, double.PositiveInfinity, wrapObserver: o => new FailingObserver(o, 7));
        s.Start();
        var f = WaitFor(s, x => x.State == SessionState.Faulted);
        Assert.Equal((SessionFailureKind.Observer, 7L, 6L, "Observer failed."), (f.Failure!.Kind, f.Failure.CompletedStep!.Value, f.Failure.LastObservedStep!.Value, f.Failure.Exception!.Message));
        Assert.Equal((0, 6L, (long?)null), (f.CompletedResults.Count, f.Current!.ThroughStep, f.Current.Version));
        Assert.True(s.TryAcquireFrame());
        Assert.Equal(7L, s.Frame.Step);
        Assert.True(s.Stop(Limit));
        Assert.Equal(SessionState.Stopped, s.Snapshot.State);
        Assert.Same(f.Failure, s.Snapshot.Failure);
    }

    /// <summary>I32-D D186・D187・I32-P P174・P175: 区間の結果の作成 (7 歩目の平衡化の結果) が投げると ResultBuild で 7/7、Current は null、フレームは 7 歩。
    /// 作成は繰り返さず (失敗の直後の発行でも停止でも作り直さない。投げるのは 1 回だけ)、停止で Stopped になり原因は同じ参照</summary>
    [Fact]
    public void ResultFailureStopsCleanly()
    {
        var thrown = 0;
        using var s = new MdSession(Small, double.PositiveInfinity, double.PositiveInfinity, beforeBuild: x =>
        {
            if (x.LastStep < 7) return;
            Interlocked.Increment(ref thrown);
            throw new InvalidOperationException("Build failed.");
        });
        s.Start();
        var f = WaitFor(s, x => x.State == SessionState.Faulted);
        Assert.Equal((SessionFailureKind.ResultBuild, 7L, 7L, "Build failed."), (f.Failure!.Kind, f.Failure.CompletedStep!.Value, f.Failure.LastObservedStep!.Value, f.Failure.Exception!.Message));
        Assert.Equal((0, (IntervalResult?)null, 7L), (f.CompletedResults.Count, f.Current, f.Progress!.Value.Step));
        Assert.True(s.TryAcquireFrame());
        Assert.Equal(7L, s.Frame.Step);
        Assert.True(s.Stop(Limit));
        var stopped = s.Snapshot;
        Assert.Equal((SessionState.Stopped, (IntervalResult?)null, 1), (stopped.State, stopped.Current, Volatile.Read(ref thrown)));
        Assert.Same(f.Failure, stopped.Failure);
    }

    /// <summary>I32-D D186・I32-P P174: 区間の途中 (5 歩) で一時停止し、途中の結果の作成が投げるようにして止めると、最後の発行で ResultBuild (5/5) を記録しても
    /// 状態は Stopped (Faulted に戻らない)。Current は null</summary>
    [Fact]
    public void ResultFailureDuringStopStillStops()
    {
        var broken = false;
        using ManualResetEventSlim reached = new(), release = new();
        using var s = new MdSession(Small, double.PositiveInfinity, double.PositiveInfinity, lj => new BlockingProvider(lj, 5, reached, release), beforeBuild: _ =>
        {
            if (Volatile.Read(ref broken)) throw new InvalidOperationException("Build failed at stop.");
        });
        try
        {
            s.Start();
            Assert.True(reached.Wait(Limit));
            s.RequestPause();
            release.Set();
            var paused = WaitFor(s, x => x.State == SessionState.Paused);
            Assert.Equal((5L, 5L, (long?)null), (paused.Progress!.Value.Step, paused.Current!.ThroughStep, paused.Current.Version));
            Volatile.Write(ref broken, true);
            Assert.True(s.Stop(Limit));
            var stopped = s.Snapshot;
            Assert.Equal((SessionState.Stopped, SessionFailureKind.ResultBuild, 5L, (IntervalResult?)null), (stopped.State, stopped.Failure!.Kind, stopped.Failure.CompletedStep!.Value, stopped.Current));
        }
        finally
        {
            release.Set();
        }
    }

    /// <summary>I32-D D187・I32-P P175: フレームはほぼ出さない頻度 (10⁻⁶ fps)・統計は毎歩で、6 歩目の途中の結果の作成が投げると、その歩 (6) のフレームを必ず出す。Current は null。
    /// 停止でも作り直さない (投げるのは 1 回だけ) で Stopped</summary>
    [Fact]
    public void PreviewFailurePublishesTheLastFrame()
    {
        var thrown = 0;
        using var s = new MdSession(Small, 1e-6, double.PositiveInfinity, beforeBuild: x =>
        {
            if (x.LastStep != 6) return;
            Interlocked.Increment(ref thrown);
            throw new InvalidOperationException("Preview failed.");
        });
        s.Start();
        var f = WaitFor(s, x => x.State == SessionState.Faulted);
        Assert.Equal((SessionFailureKind.ResultBuild, 6L, 6L, (IntervalResult?)null), (f.Failure!.Kind, f.Failure.CompletedStep!.Value, f.Failure.LastObservedStep!.Value, f.Current));
        Assert.True(s.TryAcquireFrame());
        Assert.Equal((6L, 2L), (s.Frame.Step, s.Frame.Number));
        Assert.True(s.Stop(Limit));
        Assert.Equal((SessionState.Stopped, (IntervalResult?)null, 1), (s.Snapshot.State, s.Snapshot.Current, Volatile.Read(ref thrown)));
    }

    /// <summary>I32-D D186・I32-P P174: 積分器の例外 (7 歩目) の後に結果の作成も投げると、最初の原因 (IntegrationException、完成歩 6) を停止の後も保つ</summary>
    [Fact]
    public void FirstFailureSurvivesStop()
    {
        var broken = false;
        using var s = new MdSession(Small, double.PositiveInfinity, double.PositiveInfinity,
            lj => new FailingProvider(lj) { FailAt = 7, Exception = () => { Volatile.Write(ref broken, true); return new InvalidOperationException("Integration failed."); } },
            beforeBuild: _ => { if (Volatile.Read(ref broken)) throw new InvalidOperationException("Build failed."); });
        s.Start();
        var f = WaitFor(s, x => x.State == SessionState.Faulted);
        Assert.Equal((SessionFailureKind.IntegrationException, 6L, "Integration failed.", (IntervalResult?)null), (f.Failure!.Kind, f.Failure.CompletedStep!.Value, f.Failure.Exception!.Message, f.Current));
        Assert.True(s.Stop(Limit));
        Assert.Equal(SessionState.Stopped, s.Snapshot.State);
        Assert.Same(f.Failure, s.Snapshot.Failure);
    }

    /// <summary>I32-D D188・I32-P P176: 3 歩目の評価中に一時停止と加熱を要求してから停止を要求すると、2 つの要求は 3 歩で「停止で取り消し」と記録され、停止の後の要求は 0</summary>
    [Fact]
    public void StopWithPendingCommands()
    {
        using ManualResetEventSlim reached = new(), release = new();
        using var s = new MdSession(Small, double.PositiveInfinity, double.PositiveInfinity, lj => new BlockingProvider(lj, 3, reached, release));
        try
        {
            s.Start();
            Assert.True(reached.Wait(Limit));
            var pause = s.RequestPause();
            var heat = s.RequestHeat();
            s.RequestStop();
            Assert.Equal(0L, s.RequestResume());
            release.Set();
            Assert.True(s.Stop(Limit));
            const string cancelled = "Cancelled by the stop request.";
            Assert.Equal([new SessionCommandRecord(pause, SessionCommandKind.Pause, false, 3, cancelled), new SessionCommandRecord(heat, SessionCommandKind.Heat, false, 3, cancelled)], s.Snapshot.Commands);
            Assert.Equal((SessionState.Stopped, 3L), (s.Snapshot.State, s.Snapshot.Progress!.Value.Step));
        }
        finally
        {
            release.Set();
        }
    }

    /// <summary>I32-D・I32-P: 評価中に期限 0 の Stop は false (終わっていない)。解放してもう一度呼ぶと true で Stopped</summary>
    [Fact]
    public void TimedOutStopCanBeRetried()
    {
        using ManualResetEventSlim reached = new(), release = new();
        using var s = new MdSession(Small, double.PositiveInfinity, double.PositiveInfinity, lj => new BlockingProvider(lj, 3, reached, release));
        try
        {
            s.Start();
            Assert.True(reached.Wait(Limit));
            Assert.False(s.Stop(TimeSpan.Zero));
            release.Set();
            Assert.True(s.Stop(Limit));
            Assert.Equal(SessionState.Stopped, s.Snapshot.State);
        }
        finally
        {
            release.Set();
        }
    }

    /// <summary>I33-D・I33-P P182: 加熱待ちで計算スレッドを Interrupt すると、想定外の例外として外側で受ける: Faulted (ThreadInterruptedException)、以後の要求は 0、
    /// 停止で Stopped になり原因は同じ参照</summary>
    [Fact]
    public void UnexpectedFaultClosesAcceptance()
    {
        Thread? worker = null;
        using var s = new MdSession(Small, double.PositiveInfinity, double.PositiveInfinity, lj =>
        {
            worker = Thread.CurrentThread;
            return lj;
        });
        s.Start();
        WaitFor(s, x => x.State == SessionState.Waiting);
        worker!.Interrupt();
        var f = WaitFor(s, x => x.State == SessionState.Faulted);
        Assert.IsType<ThreadInterruptedException>(f.Failure!.Exception);
        Assert.Equal(0L, s.RequestPause());
        Assert.True(s.Stop(Limit));
        Assert.Equal(SessionState.Stopped, s.Snapshot.State);
        Assert.Same(f.Failure, s.Snapshot.Failure);
    }

    /// <summary>261217Cl 追加 (M6b、I34-D D201・I34-P P185): 同期実行の観測者の全標本 (区間・b・漂いつき) と、背景実行の完了の Snapshot の時系列が全要素で同じ。
    /// 毎歩発行・30 fps と 2 Hz・ほぼ発行しない (10⁻⁶) の 3 通りで、UI は途中で一度も読まない。熱力学 6 件 (5・12・17・25・32・37 歩)・構造 2 件 (17・37 歩)。待ちの Snapshot は 20 歩までの 3 件だけ</summary>
    [Fact]
    public void TimelineMatchesObserver()
    {
        var sync = new HeatingExperiment(Small);
        AdvanceTo(sync, AdvanceStopReason.AwaitingHeating);
        sync.Heat();
        AdvanceTo(sync, AdvanceStopReason.Completed);
        var (thermodynamic, structural) = Expected(sync.Observer);
        Assert.Equal((6, 2), (thermodynamic.Length, structural.Length));
        foreach (var (frames, statistics) in new[] { (double.PositiveInfinity, double.PositiveInfinity), (30, 2), (1e-6, 1e-6) })
        {
            using var s = new MdSession(Small, frames, statistics);
            s.Start();
            var waiting = WaitFor(s, x => x.State == SessionState.Waiting);
            Assert.Equal(thermodynamic.Where(x => x.Sample.Step <= 20), All(waiting.Thermodynamic));
            s.RequestHeat();
            var done = WaitFor(s, IsCompleted);
            Assert.Equal(thermodynamic, All(done.Thermodynamic));
            Assert.Equal(structural, All(done.Structural));
            Assert.Equal((40L, 20L), (done.TimelineThroughStep!.Value, waiting.TimelineThroughStep!.Value));
            Assert.Equal(3L, waiting.Thermodynamic.Count); // 古い窓は後の追記で変わらない
        }
    }

    /// <summary>261217Cl 追加 (M6b、I34-D D201 ①・I34-P P185): 低温の統計 (b = 7、20 歩まで) を加熱待ちで延長すると、同じ区間・b のまま採取の位相を保って 31 歩まで足す:
    /// 熱力学 12・17・22・27、構造 17・27。漂いの基準は 7 歩 (同期実行で同じ延長をした観測者と全要素で同じ)</summary>
    [Fact]
    public void ExtensionKeepsSamplingPhase()
    {
        var sync = new HeatingExperiment(Small);
        AdvanceTo(sync, AdvanceStopReason.AwaitingHeating);
        sync.Extend();
        AdvanceTo(sync, AdvanceStopReason.AwaitingHeating);
        using var s = new MdSession(Small, double.PositiveInfinity, double.PositiveInfinity);
        s.Start();
        WaitFor(s, x => x.State == SessionState.Waiting);
        s.RequestExtend(RunSegment.LowStatistics, 7);
        var extended = WaitFor(s, x => x.State == SessionState.Waiting && x.Progress!.Value.Step == 31);
        var low = All(extended.Thermodynamic).Where(x => x.Segment == RunSegment.LowStatistics).ToArray();
        Assert.Equal([12L, 17, 22, 27], low.Select(x => x.Sample.Step));
        Assert.All(low, x => Assert.Equal(7L, x.SegmentBaseStep));
        Assert.Equal([17L, 27], All(extended.Structural).Where(x => x.Segment == RunSegment.LowStatistics).Select(x => x.Sample.Step));
        var (thermodynamic, structural) = Expected(sync.Observer);
        Assert.Equal(thermodynamic, All(extended.Thermodynamic));
        Assert.Equal(structural, All(extended.Structural));
    }

    /// <summary>261217Cl 追加 (I35-D D207 ②): 標本の無い短い区間 (平衡化 1・統計 2 歩) を 3 歩ずつ 4 回延長すると、低温の統計 (b = 1) の熱力学は 6・11 歩、構造は 11 歩
    /// (同期実行で同じ延長をした観測者と全要素で同じ)。途中の待ちの窓も、その時点の観測者の分と同じ</summary>
    [Fact]
    public void RepeatedExtensionsOfAShortSegment()
    {
        var plan = new StandardHeatingPlan(cellsPerEdge: 4, equilibrationSteps: 1, statisticsSteps: 2, extensionSteps: 3);
        var sync = new HeatingExperiment(plan);
        AdvanceTo(sync, AdvanceStopReason.AwaitingHeating);
        using var s = new MdSession(plan, double.PositiveInfinity, double.PositiveInfinity);
        s.Start();
        WaitFor(s, x => x.State == SessionState.Waiting);
        for (var k = 1; k <= 4; k++)
        {
            sync.Extend();
            AdvanceTo(sync, AdvanceStopReason.AwaitingHeating);
            s.RequestExtend(RunSegment.LowStatistics, 1);
            var w = WaitFor(s, x => x.State == SessionState.Waiting && x.Progress!.Value.Step == 3 + 3 * k);
            var (thermodynamic, structural) = Expected(sync.Observer);
            Assert.Equal(thermodynamic, All(w.Thermodynamic));
            Assert.Equal(structural, All(w.Structural));
        }
        var last = s.Snapshot;
        Assert.Equal([6L, 11], All(last.Thermodynamic).Where(x => x.Segment == RunSegment.LowStatistics).Select(x => x.Sample.Step));
        Assert.Equal([11L], All(last.Structural).Where(x => x.Segment == RunSegment.LowStatistics).Select(x => x.Sample.Step));
    }

    /// <summary>261217Cl 追加 (I35-D D202・D203・I35-P P186): フレームはほぼ出さない (10⁻⁶ fps)・統計は毎歩、平衡化 15 歩で、10 歩目の構造の標本の転記が投げる。
    /// 熱力学の 10 歩は写せても公開しない: 窓は両方そろった 9 歩までの対 (熱力学 1 件・構造 0 件、TimelineThroughStep 9)、ResultBuild、その歩 (10) のフレームを出す。
    /// 停止の後も同じ窓と原因で Stopped (転記はやり直さない。投げるのは 1 回だけ)。途中の結果の作成が同じ歩で先に投げると、その原因を保つ</summary>
    [Fact]
    public void TransferFailureKeepsTheLastCompletePair()
    {
        var plan = new StandardHeatingPlan(cellsPerEdge: 4, equilibrationSteps: 15, statisticsSteps: 13, extensionSteps: 11);
        foreach (var buildFails in new[] { false, true })
        {
            var thrown = 0;
            using var s = new MdSession(plan, 1e-6, double.PositiveInfinity,
                beforeBuild: x => { if (buildFails && x.LastStep >= 10) throw new InvalidOperationException("Build failed."); },
                beforeStructuralTransfer: x =>
                {
                    if (x.Step != 10) return;
                    Interlocked.Increment(ref thrown);
                    throw new InvalidOperationException("Transfer failed.");
                });
            s.Start();
            var f = WaitFor(s, x => x.State == SessionState.Faulted);
            Assert.Equal((SessionFailureKind.ResultBuild, buildFails ? "Build failed." : "Transfer failed."), (f.Failure!.Kind, f.Failure.Exception!.Message));
            Assert.Equal((10L, 9L, 1L, 0L), (f.LastObservedStep!.Value, f.TimelineThroughStep!.Value, f.Thermodynamic.Count, f.Structural.Count));
            Assert.True(s.TryAcquireFrame());
            Assert.Equal(10L, s.Frame.Step);
            Assert.True(s.Stop(Limit));
            var stopped = s.Snapshot;
            Assert.Equal((SessionState.Stopped, 9L, 1L, 0L, 1), (stopped.State, stopped.TimelineThroughStep!.Value, stopped.Thermodynamic.Count, stopped.Structural.Count, Volatile.Read(ref thrown)));
            Assert.Same(f.Failure, stopped.Failure);
        }
    }

    /// <summary>261217Cl 追加 (I36-D D208・I36-P P188): フレームは毎歩・統計はほぼ出さない (10⁻⁶ Hz)・平衡化 10 歩で、20 歩目のフレームの作成が投げる。
    /// 失敗で出す Snapshot は観測済みの 20 歩まで写す (TimelineThroughStep 20、熱力学 4 件・構造 2 件。直さないと境目の 10 歩の 2・1 件のまま)。フレームは 19 歩まで</summary>
    [Fact]
    public void FrameFailureStillTransfersTheTimeline()
    {
        var plan = new StandardHeatingPlan(cellsPerEdge: 4, equilibrationSteps: 10, statisticsSteps: 40, extensionSteps: 11);
        using var s = new MdSession(plan, double.PositiveInfinity, 1e-6, beforeFrame: step => { if (step == 20) throw new InvalidOperationException("Frame failed."); });
        s.Start();
        var f = WaitFor(s, x => x.State == SessionState.Faulted);
        Assert.Equal((SessionFailureKind.ResultBuild, "Frame failed."), (f.Failure!.Kind, f.Failure.Exception!.Message));
        Assert.Equal((20L, 20L, 4L, 2L), (f.LastObservedStep!.Value, f.TimelineThroughStep!.Value, f.Thermodynamic.Count, f.Structural.Count));
        Assert.True(s.TryAcquireFrame());
        Assert.Equal(19L, s.Frame.Step);
    }

    /// <summary>261217Cl 追加 (M6b、I34-D D196・D201 ②・I34-P D197): 平衡化 10 歩で 10 歩目に失敗させる。積分の失敗・観測者が観測の前に投げる・観測の後に投げるは
    /// 熱力学 1 件 (5 歩)・構造 0 件、区間の結果の作成の失敗は観測済みなので 2 件 (5・10 歩)・1 件 (10 歩)。観測の後に投げると Current は観測済み (9 歩) より先を出さず null。
    /// 停止の後も件数は同じで読める</summary>
    [Fact]
    public void FailuresKeepObservedSamples()
    {
        var plan = new StandardHeatingPlan(cellsPerEdge: 4, equilibrationSteps: 10, statisticsSteps: 13, extensionSteps: 11);
        var cases = new (Func<MdSession> Create, SessionFailureKind Kind, long Thermodynamic, long Structural)[]
        {
            (() => new MdSession(plan, double.PositiveInfinity, double.PositiveInfinity, lj => new FailingProvider(lj) { FailAt = 10 }), SessionFailureKind.Integration, 1, 0),
            (() => new MdSession(plan, double.PositiveInfinity, double.PositiveInfinity, wrapObserver: o => new FailingObserver(o, 10)), SessionFailureKind.Observer, 1, 0),
            (() => new MdSession(plan, double.PositiveInfinity, double.PositiveInfinity, wrapObserver: o => new FailingObserver(o, 10, afterInner: true)), SessionFailureKind.Observer, 1, 0),
            (() => new MdSession(plan, double.PositiveInfinity, double.PositiveInfinity, beforeBuild: x => { if (x.LastStep >= 10) throw new InvalidOperationException("Build failed."); }),
                SessionFailureKind.ResultBuild, 2, 1),
        };
        foreach (var (create, kind, thermodynamic, structural) in cases)
        {
            using var s = create();
            s.Start();
            var f = WaitFor(s, x => x.State == SessionState.Faulted);
            Assert.Equal((kind, thermodynamic, structural), (f.Failure!.Kind, f.Thermodynamic.Count, f.Structural.Count));
            Assert.Equal(5L, f.Thermodynamic[0].Sample.Step);
            Assert.True(f.Current is null || f.Current.ThroughStep <= f.LastObservedStep);
            Assert.Equal(f.LastObservedStep, f.TimelineThroughStep);
            if (kind == SessionFailureKind.ResultBuild) Assert.Equal((10L, 10L), (f.Thermodynamic[1].Sample.Step, f.Structural[0].Sample.Step));
            Assert.True(s.Stop(Limit));
            var stopped = s.Snapshot;
            Assert.Equal((SessionState.Stopped, thermodynamic, structural), (stopped.State, stopped.Thermodynamic.Count, stopped.Structural.Count));
            Assert.Equal(All(f.Thermodynamic), All(stopped.Thermodynamic));
        }
    }

    /// <summary>完了 (40 歩) から高温の統計 (b = 27) を延長すると走り直し、51 歩で版 2 を発行して待ちに戻る (版 1 は同じ参照のまま)。延長の記録は旧 40・新 51</summary>
    [Fact]
    public void ExtendAfterCompletion()
    {
        using var s = new MdSession(Small, double.PositiveInfinity, double.PositiveInfinity);
        s.Start();
        WaitFor(s, x => x.State == SessionState.Waiting);
        s.RequestHeat();
        var completed = WaitFor(s, IsCompleted);
        var first = completed.CompletedResults[3];
        var extend = s.RequestExtend(RunSegment.HighStatistics, 27);
        var done = WaitFor(s, x => IsCompleted(x) && x.CompletedResults.Count == 5);
        Assert.Same(first, done.CompletedResults[3]);
        var second = done.CompletedResults[4];
        Assert.Equal((RunSegment.HighStatistics, 27L, 51L, 2L), (second.Segment, second.BaseStep, second.ThroughStep, second.Version!.Value));
        Assert.Equal(new SessionCommandRecord(extend, SessionCommandKind.Extend, true, 40, null, RunSegment.HighStatistics, 27, 40, 51), done.Commands[^1]);
    }

    /// <summary>加熱待ちで: 待ち中の再開は却下。一時停止 → 再開で待ちに戻る (Snapshot も Waiting)。一時停止中に届いた要求を順に検査する: b の違う延長は却下、
    /// 加熱は受け付ける (一時停止のまま。フレームの目標温度は低温のまま)、2 回目の加熱と加熱の後の低温の延長は段階が違うので却下、再開で高温の 2 区間を終える
    /// (加熱の確定は再開の後の 21 歩、完了のフレームの目標は高温)</summary>
    [Fact]
    public void StaleCommandsAreRejected()
    {
        using var s = new MdSession(Small, double.PositiveInfinity, double.PositiveInfinity);
        s.Start();
        WaitFor(s, x => x.State == SessionState.Waiting);
        var early = s.RequestResume();
        Assert.False(WaitFor(s, x => x.Commands.Count == 1).Commands[0].Accepted);
        s.RequestPause();
        WaitFor(s, x => x.State == SessionState.Paused);
        s.RequestResume();
        var back = WaitFor(s, x => x.Commands.Count == 3 && x.State == SessionState.Waiting);
        Assert.Equal((early, 20L, true), (back.Commands[0].Number, back.Progress!.Value.Step, back.Commands[2].Accepted));
        s.RequestPause();
        WaitFor(s, x => x.State == SessionState.Paused);
        var wrongBase = s.RequestExtend(RunSegment.LowStatistics, 0);
        var heat = s.RequestHeat();
        var again = s.RequestHeat();
        var late = s.RequestExtend(RunSegment.LowStatistics, 7);
        var paused = WaitFor(s, x => x.Commands.Count == 8);
        Assert.Equal([(wrongBase, false), (heat, true), (again, false), (late, false)], paused.Commands.Skip(4).Select(c => (c.Number, c.Accepted)));
        Assert.Equal((SessionState.Paused, HeatingPhase.HeatingPending, 20L), (paused.State, paused.Progress!.Value.Phase, paused.Progress.Value.Step));
        Assert.True(s.TryAcquireFrame());
        Assert.Equal((20L, Small.LowTemperatureK), (s.Frame.Step, s.Frame.TargetTemperatureK!.Value));
        s.RequestResume();
        var done = WaitFor(s, IsCompleted);
        Assert.Equal((21L, 4), (done.Progress!.Value.HeatAppliedAtStep!.Value, done.CompletedResults.Count));
        Assert.True(s.TryAcquireFrame());
        Assert.Equal((40L, Small.HighTemperatureK), (s.Frame.Step, s.Frame.TargetTemperatureK!.Value));
    }

    /// <summary>三重バッファ: 読み手が持つ Front は書き手が何度発行しても書き換わらない。次の取得は最新、未読が無ければ Front を保つ (古いものに戻らない)。同じ入れ物は拒む</summary>
    [Fact]
    public void HeldFrontIsNeverWritten()
    {
        var b = new TripleBuffer<int[]>(new int[8], new int[8], new int[8]);
        Assert.False(b.TryAcquire());
        Array.Fill(b.Back, 1);
        b.Publish();
        Assert.True(b.TryAcquire());
        var held = b.Front;
        for (var k = 2; k <= 100; k++)
        {
            Assert.NotSame(held, b.Back);
            Array.Fill(b.Back, k);
            b.Publish();
        }
        Assert.All(held, v => Assert.Equal(1, v));
        Assert.True(b.TryAcquire());
        Assert.All(b.Front, v => Assert.Equal(100, v));
        Assert.False(b.TryAcquire());
        Assert.All(b.Front, v => Assert.Equal(100, v));
        var same = new int[1];
        Assert.Throws<ArgumentException>(() => new TripleBuffer<int[]>(same, new int[1], same));
    }

    /// <summary>三重バッファの競合: 書き手が 100,000 回、全成分に番号を書いて発行し、読み手が取るたびに全成分が同じ番号で、番号が増えていく (裂けない・戻らない)</summary>
    [Fact]
    public void FramesNeverTear()
    {
        const int frames = 100_000, length = 256;
        var b = new TripleBuffer<long[]>(new long[length], new long[length], new long[length]);
        var writer = new Thread(() =>
        {
            for (long k = 1; k <= frames; k++)
            {
                Array.Fill(b.Back, k);
                b.Publish();
            }
        }) { IsBackground = true };
        writer.Start();
        long last = 0, acquired = 0;
        var clock = Stopwatch.StartNew();
        while (last < frames)
        {
            Assert.True(clock.Elapsed < Limit, "The reader did not see the last frame.");
            if (!b.TryAcquire()) continue;
            var f = b.Front;
            var k = f[0];
            for (var i = 1; i < length; i++)
                if (f[i] != k) Assert.Fail($"Frame {k} was torn at {i} ({f[i]}).");
            Assert.True(k > last, $"Frame {k} after {last}.");
            (last, acquired) = (k, acquired + 1);
        }
        Assert.True(writer.Join(Limit));
        Assert.True(acquired > 0);
    }
}
