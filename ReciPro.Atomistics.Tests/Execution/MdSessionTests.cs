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

    /// <summary>同じ条件の同期実行 (加熱待ちで直ちに加熱) と、毎歩発行・30 fps の背景実行で、発行した区間の結果 (RunId を除く)・進行・最後のフレームの配置が同じ。
    /// 30 fps の側は UI が途中で一度もフレームを取らない (表示を落としても観測は落ちない)。加熱は待ちの 20 歩で受け付け、21 歩で確定。結果の RunId はセッションの RunId</summary>
    [Fact]
    public void BackgroundMatchesSynchronous()
    {
        var sync = new HeatingExperiment(Small);
        while (sync.Run.Phase != HeatingPhase.Completed)
        {
            var r = sync.Advance(long.MaxValue);
            Assert.NotEqual(AdvanceStopReason.Faulted, r.Reason);
            if (r.Reason == AdvanceStopReason.AwaitingHeating) sync.Heat();
        }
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
    /// 停止の後は Snapshot が変わらず、要求は 0 (受けない)、Start は InvalidOperationException。始めていないセッションの Stop も Stopped。Dispose は 2 回呼べ、その後の Start は ObjectDisposedException</summary>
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
    /// 加熱は受け付ける (一時停止のまま)、2 回目の加熱と加熱の後の低温の延長は段階が違うので却下、再開で高温の 2 区間を終える (加熱の確定は再開の後の 21 歩)</summary>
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
        s.RequestResume();
        var done = WaitFor(s, IsCompleted);
        Assert.Equal((21L, 4), (done.Progress!.Value.HeatAppliedAtStep!.Value, done.CompletedResults.Count));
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
