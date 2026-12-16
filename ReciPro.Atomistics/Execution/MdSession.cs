using System.Diagnostics;
using ReciPro.Atomistics.Dynamics;
using ReciPro.Atomistics.Forces;
using ReciPro.Atomistics.Runs;

namespace ReciPro.Atomistics.Execution;

/// <summary>261217Cl 追加 (M6a、codex2 I30-D D178・I30-P P169): 背景実行の状態 (物理の段階 <see cref="HeatingPhase"/> とは別)。
/// Waiting は加熱待ち・完了で計算しない (完了でもスレッドは終えない。延長できる)。Stopped は終わり (再開は新しいセッション)</summary>
internal enum SessionState
{
    Created,
    Running,
    Paused,
    Waiting,
    Faulted,
    Stopped,
}

/// <summary>261217Cl 追加 (M6a)</summary>
internal enum SessionCommandKind
{
    Pause,
    Resume,
    Heat,
    Extend,
}

/// <summary>261217Cl 追加 (M6a、I30-D D180・I30-P P170): 計算スレッドが操作を受け付けた (または却下した) 記録。AtStep は受け付けた (却下した) ときの完成歩
/// (加熱なら要求の歩 n。確定は次の歩の成功で <see cref="RunProgress.HeatAppliedAtStep"/>)。延長は対象の区間と b、旧・新の終わり</summary>
internal sealed record SessionCommandRecord(long Number, SessionCommandKind Kind, bool Accepted, long AtStep, string? RejectedReason = null,
    RunSegment? Segment = null, long? BaseStep = null, long? OldEndStep = null, long? NewEndStep = null);

/// <summary>261217Cl 追加 (M6a)</summary>
internal enum SessionFailureKind
{
    Initialization,
    Integration,
    IntegrationException,
    Observer,
    ResultBuild,
}

/// <summary>261217Cl 追加 (M6a、I30-D D183): 止まった原因。完成歩と観測済みの歩は、積分の失敗 n/n・積分器の例外 n/n・観測者の例外 n+1/n・結果の作成 n+1/n+1・初期化 null/null</summary>
internal sealed record SessionFailure(SessionFailureKind Kind, long? CompletedStep, long? LastObservedStep, StepFailure? StepFailure = null, Exception? Exception = null);

/// <summary>261217Cl 追加 (M6a、I30-D D182・I30-P P171): UI へ渡す不変の状態。Number は発行の連番。CompletedResults は発行済みの区間の結果の写し (中の結果は不変で共有)。
/// Current は最後に観測した区間のいまの結果 (区間の途中なら版なし)。Snapshot は最大 statisticsPerSecond と、境目・要求の適用・待ち・失敗・停止で作り、Progress と Current は同じ時点
/// (フレームより遅れることがある。フレームの歩はフレームが持つ)</summary>
internal sealed record SessionSnapshot(Guid RunId, long Number, SessionState State, RunProgress? Progress, long? LastObservedStep, SessionFailure? Failure,
    IReadOnlyList<IntervalResult> CompletedResults, IntervalResult? Current, IReadOnlyList<SessionCommandRecord> Commands);

/// <summary>261217Cl 追加 (M6a、設計書 §8.12「M6a の設計」、codex2 I30-D D178〜D184・I30-P P169〜P173): 標準の加熱実験を専用の計算スレッド 1 本 (背景・BelowNormal) で進める。
/// 実験 (<see cref="HeatingExperiment"/>: 積分器・観測者・標本) は計算スレッドが作り、計算スレッドだけが触る (進めるのは HeatingExperiment.Advance(1) だけ)。
/// 操作 (一時停止・再開・加熱・延長) は番号つきの要求として受け、計算スレッドが完成状態の境目 (1 歩ごと) で順に適用の可否を検査する (古い・不適切な要求は却下。失敗にはしない)。
/// 一時停止は実行中の 1 歩の完了まで進み得る (時間の上限は保証しない)。表示は三重バッファのフレーム (<see cref="TryAcquireFrame"/>・<see cref="Frame"/>、最大 framesPerSecond)、
/// 状態は不変の <see cref="Snapshot"/> (途中の区間の結果は最大 statisticsPerSecond)。区間の境目・一時停止・待ち・失敗・停止では直ちに両方を発行する。
/// 表示の頻度と UI の読み方は軌跡・標本・結果を変えない。停止は <see cref="RequestStop"/> (待機中も起こす) と <see cref="Stop"/> (終わりを待つ。計算スレッドから呼べば InvalidOperationException)。
/// 停止の後はフレームも Snapshot も更新しない。UI は通知を受けず、タイマーで最新の Snapshot とフレームを読む</summary>
internal sealed class MdSession : IDisposable
{
    readonly StandardHeatingPlan plan;
    readonly Func<IForceProvider, IForceProvider>? wrapForces;
    readonly long frameTicks, statisticsTicks;
    readonly TripleBuffer<SessionFrame> frames;
    readonly object gate = new();
    readonly Queue<(long Number, SessionCommandKind Kind, RunSegment? Segment, long? BaseStep)> queue = new();
    long nextCommand;
    bool stopRequested, started, disposed;
    Thread? thread;
    SessionSnapshot snapshot;

    // 計算スレッドだけが触る
    HeatingExperiment? experiment;
    SessionState state = SessionState.Created;
    SessionFailure? failure;
    long frameNumber, snapshotNumber, lastFrameTimestamp, lastStatisticsTimestamp;
    IntervalResult[] completedCopy = [];
    IntervalResult? current;
    SessionCommandRecord[] commandRecords = [];

    /// <summary>261217Cl 追加: framesPerSecond・statisticsPerSecond は表示の頻度の上限 (∞ なら毎歩。試験用)。wrapForces は試験用に力場を包む口</summary>
    internal MdSession(StandardHeatingPlan plan, double framesPerSecond = 30, double statisticsPerSecond = 2, Func<IForceProvider, IForceProvider>? wrapForces = null)
    {
        ArgumentNullException.ThrowIfNull(plan);
        if (!(framesPerSecond > 0)) throw new ArgumentOutOfRangeException(nameof(framesPerSecond), framesPerSecond, "The frame rate must be positive.");
        if (!(statisticsPerSecond > 0)) throw new ArgumentOutOfRangeException(nameof(statisticsPerSecond), statisticsPerSecond, "The statistics rate must be positive.");
        (this.plan, this.wrapForces) = (plan, wrapForces);
        frameTicks = double.IsPositiveInfinity(framesPerSecond) ? 0 : (long)(Stopwatch.Frequency / framesPerSecond);
        statisticsTicks = double.IsPositiveInfinity(statisticsPerSecond) ? 0 : (long)(Stopwatch.Frequency / statisticsPerSecond);
        var n = plan.AtomCount;
        frames = new TripleBuffer<SessionFrame>(new SessionFrame(n), new SessionFrame(n), new SessionFrame(n));
        snapshot = new SessionSnapshot(RunId, 0, SessionState.Created, null, null, null, [], null, []);
    }

    /// <summary>261217Cl 追加: 実行の識別 (実験の RunId と同じ)</summary>
    public Guid RunId { get; } = Guid.NewGuid();

    /// <summary>261217Cl 追加: 最新の状態 (どのスレッドからも読める)</summary>
    public SessionSnapshot Snapshot => Volatile.Read(ref snapshot);

    /// <summary>261217Cl 追加: UI が持つフレーム (<see cref="TryAcquireFrame"/> で更新。まだ無ければ Number = 0)。UI のスレッドだけが使う</summary>
    public SessionFrame Frame => frames.Front;

    /// <summary>261217Cl 追加: 新しいフレームがあれば <see cref="Frame"/> をそれにして true (無ければ Frame を保つ)。UI のスレッドだけが呼ぶ (描画の途中で呼ばない)</summary>
    public bool TryAcquireFrame() => frames.TryAcquire();

    /// <summary>261217Cl 追加: 計算スレッドを始める (1 回だけ。2 回目・停止の後は InvalidOperationException、Dispose の後は ObjectDisposedException)</summary>
    public void Start()
    {
        lock (gate)
        {
            ObjectDisposedException.ThrowIf(disposed, this);
            if (started || stopRequested) throw new InvalidOperationException("The session can be started only once.");
            started = true;
            thread = new Thread(Run) { IsBackground = true, Priority = ThreadPriority.BelowNormal, Name = "MD Sandbox session" };
            thread.Start();
        }
    }

    /// <summary>261217Cl 追加: 一時停止を要求する (要求の番号。停止を要求した後は 0)</summary>
    public long RequestPause() => Enqueue(SessionCommandKind.Pause);

    /// <summary>261217Cl 追加</summary>
    public long RequestResume() => Enqueue(SessionCommandKind.Resume);

    /// <summary>261217Cl 追加: 加熱を要求する (加熱待ちでなければ却下)</summary>
    public long RequestHeat() => Enqueue(SessionCommandKind.Heat);

    /// <summary>261217Cl 追加: 統計の区間 (segment, baseStep) の延長を要求する (適用するときにその区間を延ばせなければ却下)</summary>
    public long RequestExtend(RunSegment segment, long baseStep) => Enqueue(SessionCommandKind.Extend, segment, baseStep);

    long Enqueue(SessionCommandKind kind, RunSegment? segment = null, long? baseStep = null)
    {
        lock (gate)
        {
            if (stopRequested || disposed) return 0;
            var number = ++nextCommand;
            queue.Enqueue((number, kind, segment, baseStep));
            Monitor.PulseAll(gate);
            return number;
        }
    }

    /// <summary>261217Cl 追加: 停止を要求する (待機中の計算スレッドも起こす。終わりは待たない)</summary>
    public void RequestStop()
    {
        lock (gate)
        {
            stopRequested = true;
            Monitor.PulseAll(gate);
        }
    }

    /// <summary>261217Cl 追加: 停止を要求して計算スレッドの終わりを待つ (終わったら true。始めていなければ Stopped にして true)。計算スレッドから呼べば InvalidOperationException</summary>
    public bool Stop(TimeSpan? timeout = null)
    {
        Thread? t;
        lock (gate)
        {
            if (thread is not null && Thread.CurrentThread == thread) throw new InvalidOperationException("Stop cannot be called from the session thread.");
            stopRequested = true;
            Monitor.PulseAll(gate);
            t = thread;
            if (t is null && snapshot.State != SessionState.Stopped)
                Volatile.Write(ref snapshot, snapshot with { Number = snapshot.Number + 1, State = SessionState.Stopped });
        }
        return t is null || t.Join(timeout ?? Timeout.InfiniteTimeSpan); // ロックの外で待つ
    }

    /// <summary>261217Cl 追加: 停止して終わりを待つ (何度でも)</summary>
    public void Dispose()
    {
        if (thread is not null && Thread.CurrentThread == thread) throw new InvalidOperationException("Dispose cannot be called from the session thread.");
        Stop();
        lock (gate) disposed = true;
    }

    /// <summary>計算スレッドの本体。想定外の例外 (発行の失敗など) でもプロセスを落とさず、Faulted を出して停止の要求を待つ</summary>
    void Run()
    {
        try
        {
            Loop();
            state = SessionState.Stopped;
            Publish(force: true);
        }
        catch (Exception e)
        {
            failure ??= new SessionFailure(SessionFailureKind.ResultBuild, experiment?.Run.Step, experiment?.Run.LastObservedStep, Exception: e);
            state = SessionState.Faulted;
            Volatile.Write(ref snapshot, snapshot with { Number = ++snapshotNumber, State = state, Failure = failure });
            lock (gate)
                while (!stopRequested) Monitor.Wait(gate);
            state = SessionState.Stopped;
            Volatile.Write(ref snapshot, snapshot with { Number = ++snapshotNumber, State = state });
        }
    }

    /// <summary>初期化と、停止の要求までの繰り返し</summary>
    void Loop()
    {
        try
        {
            experiment = new HeatingExperiment(plan, wrapForces, RunId);
            state = SessionState.Running;
        }
        catch (Exception e)
        {
            (failure, state) = (new SessionFailure(SessionFailureKind.Initialization, null, null, Exception: e), SessionState.Faulted);
        }
        Publish(force: true);
        while (true)
        {
            List<(long Number, SessionCommandKind Kind, RunSegment? Segment, long? BaseStep)>? received = null;
            lock (gate)
            {
                while (!stopRequested && queue.Count == 0 && state != SessionState.Running) Monitor.Wait(gate);
                if (stopRequested) break;
                if (queue.Count > 0)
                {
                    received = [.. queue];
                    queue.Clear();
                }
            }
            if (received is not null)
            {
                foreach (var command in received) Apply(command);
                Publish(force: true);
                continue; // 適用の後にもう一度、停止と次の要求を見る
            }
            StepOnce();
        }
    }

    /// <summary>1 歩進め、結果に応じて状態と発行を決める</summary>
    void StepOnce()
    {
        var x = experiment!;
        AdvanceResult result;
        try
        {
            result = x.Advance(1);
        }
        catch (Exception e)
        {
            // 積分器・観測者の例外は実行の核が Faulted にしている。核が Faulted でなければ区間の結果の作成の失敗
            failure = x.Run.Fault switch
            {
                { Kind: RunFaultKind.Observer } f => new SessionFailure(SessionFailureKind.Observer, x.Run.Step, x.Run.LastObservedStep, Exception: f.Exception),
                { Kind: RunFaultKind.IntegrationException } f => new SessionFailure(SessionFailureKind.IntegrationException, x.Run.Step, x.Run.LastObservedStep, Exception: f.Exception),
                _ => new SessionFailure(SessionFailureKind.ResultBuild, x.Run.Step, x.Run.LastObservedStep, Exception: e),
            };
            state = SessionState.Faulted;
            Publish(force: true);
            return;
        }
        var force = true;
        switch (result.Reason)
        {
            case AdvanceStopReason.Faulted:
                (failure, state) = (new SessionFailure(SessionFailureKind.Integration, x.Run.Step, x.Run.LastObservedStep, x.Run.LastFailure), SessionState.Faulted);
                break;
            case AdvanceStopReason.AwaitingHeating or AdvanceStopReason.Completed:
                state = SessionState.Waiting; // 再開の直後 (0 歩) も、Running から戻ったことを発行する
                break;
            case AdvanceStopReason.SegmentBoundary:
                break;
            default:
                force = false;
                break;
        }
        Publish(force);
    }

    /// <summary>要求を 1 つ適用する (計算スレッド)。却下は記録だけ</summary>
    void Apply((long Number, SessionCommandKind Kind, RunSegment? Segment, long? BaseStep) command)
    {
        var at = experiment?.Run.Step ?? 0;
        SessionCommandRecord Reject(string reason) => new(command.Number, command.Kind, false, at, reason, command.Segment, command.BaseStep);
        SessionCommandRecord record;
        if (experiment is null || state == SessionState.Faulted) record = Reject("The session has faulted.");
        else
        {
            var run = experiment.Run;
            switch (command.Kind)
            {
                case SessionCommandKind.Pause:
                    if (state is SessionState.Running or SessionState.Waiting)
                    {
                        state = SessionState.Paused;
                        record = new(command.Number, command.Kind, true, at);
                    }
                    else record = Reject($"Cannot pause in state {state}.");
                    break;
                case SessionCommandKind.Resume:
                    if (state == SessionState.Paused)
                    {
                        state = SessionState.Running; // 待ちの段階なら次の Advance が 0 歩で Waiting に戻す
                        record = new(command.Number, command.Kind, true, at);
                    }
                    else record = Reject($"Cannot resume in state {state}.");
                    break;
                case SessionCommandKind.Heat:
                    if (run.Phase == HeatingPhase.AwaitingHeating)
                    {
                        experiment.Heat();
                        if (state == SessionState.Waiting) state = SessionState.Running; // 一時停止中なら一時停止のまま (確定は再開の後の最初の成功した歩)
                        record = new(command.Number, command.Kind, true, at);
                    }
                    else record = Reject($"Heat is accepted only while awaiting heating (phase {run.Phase}).");
                    break;
                case SessionCommandKind.Extend:
                    var progress = run.Progress;
                    if (run.Phase is not (HeatingPhase.LowStatistics or HeatingPhase.AwaitingHeating or HeatingPhase.HighStatistics or HeatingPhase.Completed))
                        record = Reject($"Only a statistics interval can be extended (phase {run.Phase}).");
                    else if (progress.Segment != command.Segment || progress.SegmentBaseStep != command.BaseStep)
                        record = Reject($"The current interval is {progress.Segment} from step {progress.SegmentBaseStep}.");
                    else
                    {
                        try
                        {
                            experiment.Extend();
                            if (state == SessionState.Waiting) state = SessionState.Running;
                            record = new(command.Number, command.Kind, true, at, null, command.Segment, command.BaseStep, progress.SegmentEndStep, run.Progress.SegmentEndStep);
                        }
                        catch (OverflowException e)
                        {
                            record = Reject(e.Message);
                        }
                    }
                    break;
                default:
                    record = Reject($"Unknown command {command.Kind}.");
                    break;
            }
        }
        commandRecords = [.. commandRecords, record];
    }

    /// <summary>フレームと Snapshot を発行する (force でなければ頻度の上限まで)。停止の後は呼ばれない</summary>
    void Publish(bool force)
    {
        var now = Stopwatch.GetTimestamp();
        var x = experiment;
        if (x is not null && (force || now - lastFrameTimestamp >= frameTicks))
        {
            frames.Back.Fill(RunId, ++frameNumber, x.Run.Current, plan.CellsPerEdge);
            frames.Publish();
            lastFrameTimestamp = now;
        }
        var statistics = force || now - lastStatisticsTimestamp >= statisticsTicks;
        if (!force && !statistics && x is not null && x.CompletedResults.Count == completedCopy.Length) return; // 何も変わらなければ Snapshot を作らない
        if (x is not null)
        {
            if (x.CompletedResults.Count != completedCopy.Length) completedCopy = [.. x.CompletedResults];
            if (statistics)
            {
                try
                {
                    current = x.CurrentResult();
                }
                catch (Exception e)
                {
                    if (state != SessionState.Faulted) failure = new SessionFailure(SessionFailureKind.ResultBuild, x.Run.Step, x.Run.LastObservedStep, Exception: e);
                    state = SessionState.Faulted; // すでに失敗していれば最初の原因を保つ
                }
                lastStatisticsTimestamp = now;
            }
        }
        Volatile.Write(ref snapshot, new SessionSnapshot(RunId, ++snapshotNumber, state, x?.Run.Progress, x?.Run.LastObservedStep, failure, completedCopy, current, commandRecords));
    }
}
