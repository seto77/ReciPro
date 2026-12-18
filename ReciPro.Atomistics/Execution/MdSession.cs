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

/// <summary>261217Cl 追加 (M6a、I30-D D183): 止まった原因 (最初の 1 つを保つ。I32-D D186・I32-P P174)。完成歩と観測済みの歩は、積分の失敗 n/n・積分器の例外 n/n・観測者の例外 n+1/n・
/// 結果の作成 n+1/n+1・初期化 null/null。ResultBuild は区間の結果・途中の結果・表示の作成の失敗 (積分と観測は済んでいる)</summary>
internal sealed record SessionFailure(SessionFailureKind Kind, long? CompletedStep, long? LastObservedStep, StepFailure? StepFailure = null, Exception? Exception = null);

/// <summary>261217Cl 追加 (M6a、I30-D D182・I30-P P171): UI へ渡す不変の状態。Number は発行の連番。CompletedResults は発行済みの区間の結果の読み取り専用の写し (中の結果は不変で共有)。
/// Current は最後に観測した区間のいまの結果 (区間の途中なら版なし。結果の作成に失敗した後は null)。Snapshot は最大 statisticsPerSecond と、境目・要求の適用・待ち・失敗・停止で作り、
/// Progress・LastObservedStep・Current は同じ時点 (フレームより遅れることがある。フレームの歩はフレームが持つ)。
/// Commands は受け付けた・却下した要求の記録。計算スレッドが停止を確認した時点で列に残っている要求は「停止で取り消し」として却下を記録する
/// (I32-D D188・I32-P P176。すでに取り出したまとまりは最後まで適用する。I33-P P180)。
/// 261217Cl 追加 (M6b、I34-D D196〜D198・I34-P D196・D197): Thermodynamic・Structural は時系列のグラフに渡す観測した標本の窓で、TimelineThroughStep までの標本を 2 列とも全部含む
/// (ふつうは LastObservedStep と同じ。結果の作成に失敗しても観測済みの標本は載る。転記そのものが失敗したら直前に両方そろった窓のまま。I35-D D202・I35-P P186)。
/// 窓はこの Snapshot の時点で固定 (後の追記で件数も内容も変わらない)。Current は LastObservedStep より先を含まない。
/// 261217Cl 追加 (A1b、codex2 I45-D D239・D243・D244・I45-P D238・D242): Configurations は TimelineThroughStep の時点の、観測を始めた区間ごとの完全な配置の窓 (順に。保持しない条件なら空。
/// 観測者が内側の観測の後に投げても、観測済みの歩の世代 = 間引きの前の窓)。転記と同時に更新し、転記が壊れたら直前の組のまま。InitialConfiguration は歩 0 の配置 (保持しない条件では null)</summary>
internal sealed record SessionSnapshot(Guid RunId, long Number, SessionState State, RunProgress? Progress, long? LastObservedStep, SessionFailure? Failure,
    IReadOnlyList<IntervalResult> CompletedResults, IntervalResult? Current, IReadOnlyList<SessionCommandRecord> Commands,
    SampleView<TimelineThermodynamic> Thermodynamic = default, SampleView<TimelineStructural> Structural = default, long? TimelineThroughStep = null,
    IReadOnlyList<ConfigurationView>? Configurations = null, ConfigurationFrame? InitialConfiguration = null);
// 変更前 (261217Cl、A1b で配置の窓を足した):
// internal sealed record SessionSnapshot(Guid RunId, long Number, SessionState State, RunProgress? Progress, long? LastObservedStep, SessionFailure? Failure,
//     IReadOnlyList<IntervalResult> CompletedResults, IntervalResult? Current, IReadOnlyList<SessionCommandRecord> Commands,
//     SampleView<TimelineThermodynamic> Thermodynamic = default, SampleView<TimelineStructural> Structural = default, long? TimelineThroughStep = null);
// 変更前 (261217Cl、M6b で時系列の窓を足した):
// internal sealed record SessionSnapshot(Guid RunId, long Number, SessionState State, RunProgress? Progress, long? LastObservedStep, SessionFailure? Failure,
//     IReadOnlyList<IntervalResult> CompletedResults, IntervalResult? Current, IReadOnlyList<SessionCommandRecord> Commands);

/// <summary>261217Cl 追加 (M6a、設計書 §8.12「M6a の設計」、codex2 I30-D D178〜D184・I30-P P169〜P173・I32-D D186〜D193・I32-P P174〜P178): 標準の加熱実験を専用の計算スレッド 1 本 (背景・BelowNormal) で進める。
/// 実験 (<see cref="HeatingExperiment"/>: 積分器・観測者・標本) は計算スレッドが作り、計算スレッドだけが触る (進めるのは HeatingExperiment.Advance(1) だけ)。
/// 操作 (一時停止・再開・加熱・延長) は番号つきの要求として受け、計算スレッドが完成状態の境目 (1 歩ごと) で順に適用の可否を検査する (古い・不適切な要求は却下。失敗にはしない)。
/// 一時停止は実行中の 1 歩の完了まで進み得る (時間の上限は保証しない)。表示は三重バッファのフレーム (<see cref="TryAcquireFrame"/>・<see cref="Frame"/>、最大 framesPerSecond)、
/// 状態は不変の <see cref="Snapshot"/> (途中の区間の結果は最大 statisticsPerSecond)。区間の境目・一時停止・待ち・失敗・停止では直ちに両方を発行する。
/// 表示の頻度と UI の読み方は軌跡・標本・結果を変えない (時系列のグラフはフレームから集めない。フレームは落ちる)。
/// 停止は <see cref="RequestStop"/> (待機中も起こす。始めていなければその場で Stopped) と <see cref="Stop"/> (終わりを待つ。期限を過ぎたら false で、もう一度呼べる。計算スレッドから呼べば InvalidOperationException)。
/// 最後の Snapshot は必ず Stopped (失敗していれば最初の原因を保つ)。停止の後はフレームも Snapshot も更新しない。UI は通知を受けず、タイマーで最新の Snapshot とフレームを読む</summary>
internal sealed class MdSession : IDisposable
{
    readonly StandardHeatingPlan plan;
    readonly Func<IForceProvider, IForceProvider>? wrapForces;
    readonly Func<IStepObserver, IStepObserver>? wrapObserver;
    readonly Action<SegmentSamples>? beforeBuild;
    readonly long frameTicks, statisticsTicks;
    readonly TripleBuffer<SessionFrame> frames;
    readonly object gate = new();
    readonly Queue<(long Number, SessionCommandKind Kind, RunSegment? Segment, long? BaseStep)> queue = new();
    long nextCommand;
    bool stopRequested, started, disposed, closed;
    Thread? thread;
    SessionSnapshot snapshot;

    // 計算スレッドだけが触る
    HeatingExperiment? experiment;
    SessionState state = SessionState.Created;
    SessionFailure? failure;
    long frameNumber, snapshotNumber, lastFrameTimestamp, lastStatisticsTimestamp;
    int completedCount;
    IReadOnlyList<IntervalResult> completedView = Array.AsReadOnly(Array.Empty<IntervalResult>());
    IntervalResult? current;
    bool resultBroken, recordsChanged;
    readonly List<SessionCommandRecord> records = [];
    IReadOnlyList<SessionCommandRecord> recordsView = Array.AsReadOnly(Array.Empty<SessionCommandRecord>());
    readonly SampleLog<TimelineThermodynamic> thermodynamicLog = new(); // 261217Cl 追加 (M6b)
    readonly SampleLog<TimelineStructural> structuralLog = new(); // 261217Cl 追加 (M6b)
    int transferSegment, thermodynamicCopied, structuralCopied; // 261217Cl 追加 (M6b): 写し終えた観測者の区間と、その区間で写した数
    bool timelineBroken; // 261217Cl 追加 (M6b): 写しに失敗したら繰り返さない
    SampleView<TimelineThermodynamic> thermodynamicView; // 261217Cl 追加 (I35-D D202・I35-P P186): 両方の転記が済んだ窓の対と、その観測歩
    SampleView<TimelineStructural> structuralView;
    long? timelineThroughStep;
    readonly Action<StructuralSample>? beforeStructuralTransfer; // 261217Cl 追加 (I35): 試験用に転記の失敗を注入する口
    readonly Action<long>? beforeFrame; // 261217Cl 追加 (I36): 試験用にフレームの失敗を注入する口 (引数は完成歩)
    readonly ObservationPlan observation; // 261217Cl 追加 (A1b)。261217Cl 変更 (I46-D D249): 既定もコンストラクタで決める
    IReadOnlyList<ConfigurationView>? configurationViews; // 261217Cl 追加 (A1b): 転記と同時に更新する配置の窓
    //static readonly IReadOnlyList<ConfigurationView> NoConfigurations = Array.AsReadOnly(Array.Empty<ConfigurationView>()); // 261217Cl 追加 (A1b)、変更前 (A2a-1: HeatingExperiment へ移した)

    /// <summary>261217Cl 追加: framesPerSecond・statisticsPerSecond は表示の頻度の上限 (∞ なら毎歩。試験用)。wrapForces・wrapObserver・beforeBuild・beforeStructuralTransfer・beforeFrame は
    /// 試験用に失敗を注入する口 (力場・観測者を包む、区間の結果を作る直前に呼ぶ、構造の標本を時系列へ写す直前に呼ぶ、フレームを作る直前に呼ぶ)。
    /// 261217Cl 追加 (A1b): observation は観測の条件 (既定 = 計画の nc と既定の間隔・配置の保持)。
    /// 261217Cl 変更 (I46-D D249): 既定の条件の予算の拒否 (ArgumentOutOfRangeException) と nc の違い (ArgumentException) は、原子数分の三重バッファを確保する前にここで投げる
    /// (変更前は確保の後に計算スレッドの初期化の失敗。nc = 256 なら 6.75 GiB を確保してから拒んだ)</summary>
    //internal MdSession(StandardHeatingPlan plan, double framesPerSecond = 30, double statisticsPerSecond = 2, Func<IForceProvider, IForceProvider>? wrapForces = null,
    //    Func<IStepObserver, IStepObserver>? wrapObserver = null, Action<SegmentSamples>? beforeBuild = null, Action<StructuralSample>? beforeStructuralTransfer = null,
    //    Action<long>? beforeFrame = null) // 261217Cl 変更前
    internal MdSession(StandardHeatingPlan plan, double framesPerSecond = 30, double statisticsPerSecond = 2, Func<IForceProvider, IForceProvider>? wrapForces = null,
        Func<IStepObserver, IStepObserver>? wrapObserver = null, Action<SegmentSamples>? beforeBuild = null, Action<StructuralSample>? beforeStructuralTransfer = null,
        Action<long>? beforeFrame = null, ObservationPlan? observation = null)
    {
        ArgumentNullException.ThrowIfNull(plan);
        if (!(framesPerSecond > 0)) throw new ArgumentOutOfRangeException(nameof(framesPerSecond), framesPerSecond, "The frame rate must be positive.");
        if (!(statisticsPerSecond > 0)) throw new ArgumentOutOfRangeException(nameof(statisticsPerSecond), statisticsPerSecond, "The statistics rate must be positive.");
        (this.plan, this.wrapForces, this.wrapObserver, this.beforeBuild, this.beforeStructuralTransfer, this.beforeFrame) = (plan, wrapForces, wrapObserver, beforeBuild, beforeStructuralTransfer, beforeFrame);
        //this.observation = observation; // 261217Cl 追加 (A1b)、変更前
        //this.observation = observation ?? new ObservationPlan(plan.CellsPerEdge); // 261217Cl 変更 (I46-D D249) // 261218Cl 変更前 (E2)
        this.observation = observation ?? new ObservationPlan(plan.CellsPerEdge, atomsPerCell: plan.AtomsPerCell); // 261218Cl 変更 (E2)
        //if (this.observation.CellsPerEdge != plan.CellsPerEdge) // 261218Cl 変更前 (E2)
        if (this.observation.CellsPerEdge != plan.CellsPerEdge || this.observation.AtomsPerCell != plan.AtomsPerCell) // 261218Cl 変更 (E2): 単位胞の原子数も
            throw new ArgumentException($"The observation has {this.observation.CellsPerEdge} cells per edge ({this.observation.AtomsPerCell} atoms per cell), the plan {plan.CellsPerEdge} ({plan.AtomsPerCell}).", nameof(observation)); // 261217Cl 追加 (I46-D D249)
        frameTicks = double.IsPositiveInfinity(framesPerSecond) ? 0 : (long)(Stopwatch.Frequency / framesPerSecond);
        statisticsTicks = double.IsPositiveInfinity(statisticsPerSecond) ? 0 : (long)(Stopwatch.Frequency / statisticsPerSecond);
        var n = plan.AtomCount;
        frames = new TripleBuffer<SessionFrame>(new SessionFrame(n), new SessionFrame(n), new SessionFrame(n));
        snapshot = new SessionSnapshot(RunId, 0, SessionState.Created, null, null, null, completedView, null, recordsView);
    }

    /// <summary>261217Cl 追加: 実行の識別 (実験の RunId と同じ)</summary>
    public Guid RunId { get; } = Guid.NewGuid();

    /// <summary>261217Cl 追加 (A2a-1、codex2 I48-D D257): セッションが実際に使う計画と観測の条件 (不変。書き出しの入力を Snapshot と同じセッションの条件で組むため。
    /// <see cref="Export.TrajectoryExportSource.Capture(MdSession)"/>)</summary>
    internal StandardHeatingPlan Plan => plan;

    /// <summary>261217Cl 追加 (A2a-1)</summary>
    internal ObservationPlan Observation => observation;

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

    /// <summary>261217Cl 追加: 一時停止を要求する (要求の番号。始める前・停止を要求した後・計算スレッドが想定外の失敗で受付を閉じた後は 0。I33-D D194・I33-P P179)</summary>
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
            if (!started || stopRequested || disposed || closed) return 0;
            var number = ++nextCommand;
            queue.Enqueue((number, kind, segment, baseStep));
            Monitor.PulseAll(gate);
            return number;
        }
    }

    /// <summary>261217Cl 追加: 停止を要求する (待機中の計算スレッドも起こす。終わりは待たない)。始めていなければその場で Stopped にする (I32-D D190)</summary>
    public void RequestStop()
    {
        lock (gate)
        {
            stopRequested = true;
            Monitor.PulseAll(gate);
            if (thread is null && snapshot.State != SessionState.Stopped)
                Volatile.Write(ref snapshot, snapshot with { Number = snapshot.Number + 1, State = SessionState.Stopped });
        }
    }

    /// <summary>261217Cl 追加: 停止を要求して計算スレッドの終わりを待つ (終わったら true。期限を過ぎたら false で、もう一度呼べる。始めていなければ Stopped にして true)。
    /// 計算スレッドから呼べば InvalidOperationException。ロックの外で待つ</summary>
    public bool Stop(TimeSpan? timeout = null)
    {
        if (thread is { } own && Thread.CurrentThread == own) throw new InvalidOperationException("Stop cannot be called from the session thread.");
        RequestStop();
        Thread? t;
        lock (gate) t = thread;
        return t is null || t.Join(timeout ?? Timeout.InfiniteTimeSpan);
    }

    /// <summary>261217Cl 追加: 停止して終わりを待つ (何度でも)</summary>
    public void Dispose()
    {
        if (thread is { } own && Thread.CurrentThread == own) throw new InvalidOperationException("Dispose cannot be called from the session thread.");
        Stop();
        lock (gate) disposed = true;
    }

    /// <summary>計算スレッドの本体。最後は必ず Stopped を発行する。想定外の例外 (発行の失敗など) でもプロセスを落とさず、受付を閉じて Faulted を出し、停止の要求を待つ</summary>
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
            List<(long Number, SessionCommandKind Kind, RunSegment? Segment, long? BaseStep)> pending;
            lock (gate)
            {
                closed = true; // I32-D D189・I32-P P178: 以後の要求は受けない
                pending = [.. queue];
                queue.Clear();
            }
            foreach (var c in pending) Record(new(c.Number, c.Kind, false, experiment?.Run.Step ?? 0, "The session has faulted.", c.Segment, c.BaseStep));
            if (state != SessionState.Stopped) state = SessionState.Faulted;
            if (experiment is not null) TransferTimeline(experiment);
            WriteSnapshot();
            if (state != SessionState.Stopped)
            {
                lock (gate)
                    while (!stopRequested) Monitor.Wait(gate);
                state = SessionState.Stopped;
                WriteSnapshot();
            }
        }
    }

    /// <summary>初期化と、停止の要求までの繰り返し。停止の要求の時点で未適用の要求は取り消しとして却下を記録する</summary>
    void Loop()
    {
        try
        {
            //experiment = new HeatingExperiment(plan, wrapForces, RunId, wrapObserver, beforeBuild); // 261217Cl 変更前
            experiment = new HeatingExperiment(plan, wrapForces, RunId, wrapObserver, beforeBuild, observation);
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
            bool stopping;
            lock (gate)
            {
                while (!stopRequested && queue.Count == 0 && state != SessionState.Running) Monitor.Wait(gate);
                stopping = stopRequested;
                if (queue.Count > 0)
                {
                    received = [.. queue];
                    queue.Clear();
                }
            }
            if (stopping)
            {
                foreach (var c in received ?? []) Record(new(c.Number, c.Kind, false, experiment?.Run.Step ?? 0, "Cancelled by the stop request.", c.Segment, c.BaseStep));
                return;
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
            failure ??= x.Run.Fault switch
            {
                { Kind: RunFaultKind.Observer } f => new SessionFailure(SessionFailureKind.Observer, x.Run.Step, x.Run.LastObservedStep, Exception: f.Exception),
                { Kind: RunFaultKind.IntegrationException } f => new SessionFailure(SessionFailureKind.IntegrationException, x.Run.Step, x.Run.LastObservedStep, Exception: f.Exception),
                _ => new SessionFailure(SessionFailureKind.ResultBuild, x.Run.Step, x.Run.LastObservedStep, Exception: e),
            };
            if (x.Run.Fault is null) resultBroken = true; // 同じ結果を作り直しても同じ失敗
            state = SessionState.Faulted;
            Publish(force: true);
            return;
        }
        var force = true;
        switch (result.Reason)
        {
            case AdvanceStopReason.Faulted:
                failure ??= new SessionFailure(SessionFailureKind.Integration, x.Run.Step, x.Run.LastObservedStep, x.Run.LastFailure);
                state = SessionState.Faulted;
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
        records.EnsureCapacity(records.Count + 1); // 261217Cl 追加 (A2a-1、codex2 I49-D D274): 適用の前に記録の場所を確保する (適用した後の Record の確保の失敗で受理が漏れない)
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
                        record = new(command.Number, command.Kind, true, at); // 261217Cl 変更 (A2a-1、I49-D D274): 受理の記録を適用の前に作る
                        experiment.Heat();
                        if (state == SessionState.Waiting) state = SessionState.Running; // 一時停止中なら一時停止のまま (確定は再開の後の最初の成功した歩)
                        //record = new(command.Number, command.Kind, true, at); // 261217Cl 変更前 (I49)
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
                            // 261217Cl 変更 (A2a-1、I49-D D274): 受理の記録を適用の前に作る (新しい終わりは実行の核の Extend と同じ「終わり + 延長の歩数」。溢れれば適用せずに却下)
                            var accepted = new SessionCommandRecord(command.Number, command.Kind, true, at, null, command.Segment, command.BaseStep, progress.SegmentEndStep,
                                checked(progress.SegmentEndStep + experiment.Plan.ExtensionSteps));
                            experiment.Extend();
                            if (state == SessionState.Waiting) state = SessionState.Running;
                            //record = new(command.Number, command.Kind, true, at, null, command.Segment, command.BaseStep, progress.SegmentEndStep, run.Progress.SegmentEndStep); // 261217Cl 変更前 (I49)
                            record = accepted;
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
        Record(record);
    }

    /// <summary>要求の記録を足す (Snapshot の読み取り専用の写しは次の発行で作る。I32-D D191)</summary>
    void Record(SessionCommandRecord record)
    {
        records.Add(record);
        recordsChanged = true;
    }

    /// <summary>途中の結果・フレーム・Snapshot の順に発行する (force でなければ頻度の上限まで)。I32-D D186・D187・I32-P P174・P175: 途中の結果の作成に失敗したら
    /// Current を null にして失敗を記録 (最初の原因を保つ。Stopped は変えない) し、その歩のフレームを必ず出す。一度失敗した作成は繰り返さない。
    /// フレームの作成に失敗しても Snapshot は出す (その歩で途中の結果を作っていなければ Current は null)</summary>
    void Publish(bool force)
    {
        var now = Stopwatch.GetTimestamp();
        var x = experiment;
        var statistics = force || now - lastStatisticsTimestamp >= statisticsTicks;
        if (x is not null && statistics)
        {
            if (!resultBroken)
            {
                try
                {
                    current = x.CurrentResult();
                    if (current is not null && !(current.ThroughStep <= x.Run.LastObservedStep)) current = null; // 261217Cl 追加 (I34-P): 観測者が内側の観測の後に投げると、観測者の区間は観測済みより先を持つ
                }
                catch (Exception e)
                {
                    failure ??= new SessionFailure(SessionFailureKind.ResultBuild, x.Run.Step, x.Run.LastObservedStep, Exception: e);
                    if (state != SessionState.Stopped) state = SessionState.Faulted;
                    (current, resultBroken, force) = (null, true, true);
                }
            }
            else current = null;
            lastStatisticsTimestamp = now;
        }
        // I35-D D203・I35-P P186: Snapshot を出す歩はフレームの判定の前に写し、写しに失敗したらその歩のフレームも出す
        if (x is not null && (force || statistics || x.CompletedResults.Count != completedCount || recordsChanged) && !TransferTimeline(x)) force = true;
        if (x is not null && (force || now - lastFrameTimestamp >= frameTicks))
        {
            try
            {
                beforeFrame?.Invoke(x.Run.Step);
                frames.Back.Fill(RunId, ++frameNumber, x.Run.Current, plan.CellsPerEdge);
                frames.Publish();
            }
            catch (Exception e)
            {
                failure ??= new SessionFailure(SessionFailureKind.ResultBuild, x.Run.Step, x.Run.LastObservedStep, Exception: e);
                if (state != SessionState.Stopped) state = SessionState.Faulted;
                if (!statistics) current = null; // I33-D D195・I33-P P181: この歩で作っていない途中の結果を最新と取り違えない
                if (timelineThroughStep != x.Run.LastObservedStep) TransferTimeline(x); // I36-D D208・I36-P P188: フレームだけ出す歩でも、失敗で Snapshot を出すなら観測済みまで写す
                force = true;
            }
            lastFrameTimestamp = now;
        }
        if (!force && !statistics && x is not null && x.CompletedResults.Count == completedCount && !recordsChanged) return; // 何も変わらなければ Snapshot を作らない
        WriteSnapshot();
    }

    /// <summary>最新の進行・観測済みの歩・結果の写し・記録と、両方の転記が済んだ時系列の窓から Snapshot を作る (集計も転記もしない)</summary>
    void WriteSnapshot()
    {
        var x = experiment;
        if (x is not null && x.CompletedResults.Count != completedCount)
        {
            completedCount = x.CompletedResults.Count;
            completedView = Array.AsReadOnly(x.CompletedResults.ToArray());
        }
        if (recordsChanged) (recordsView, recordsChanged) = (Array.AsReadOnly(records.ToArray()), false);
        Volatile.Write(ref snapshot, new SessionSnapshot(RunId, ++snapshotNumber, state, x?.Run.Progress, x?.Run.LastObservedStep, failure, completedView, current, recordsView,
            thermodynamicView, structuralView, timelineThroughStep, configurationViews, x?.Observer.InitialConfiguration)); // 261217Cl 変更 (A1b): 配置の窓と歩 0 の配置
        // 変更前 (261217Cl、M6b): Volatile.Write(ref snapshot, new SessionSnapshot(RunId, ++snapshotNumber, state, x?.Run.Progress, x?.Run.LastObservedStep, failure, completedView, current, recordsView));
    }

    /// <summary>261217Cl 追加 (I35-D D202・I35-P P186): 観測済みの歩までを写し、両方の列が成功したときだけ公開する窓の対と観測歩を更新する (true)。
    /// 失敗は ResultBuild として記録し (最初の原因を保つ。Stopped は変えない)、直前の対を保って以後は写さない (false)。一度失敗した後は何もしない (true)。
    /// 261217Cl 追加 (A1b): 配置の窓も同じ観測歩で作り、同時に更新する</summary>
    bool TransferTimeline(HeatingExperiment x)
    {
        if (timelineBroken) return true;
        try
        {
            Transfer(x);
            var configurations = ConfigurationViews(x); // 261217Cl 追加 (A1b)
            //(thermodynamicView, structuralView, timelineThroughStep) = (thermodynamicLog.View, structuralLog.View, x.Run.LastObservedStep); // 261217Cl 変更前
            (thermodynamicView, structuralView, configurationViews, timelineThroughStep) = (thermodynamicLog.View, structuralLog.View, configurations, x.Run.LastObservedStep);
            return true;
        }
        catch (Exception e)
        {
            failure ??= new SessionFailure(SessionFailureKind.ResultBuild, x.Run.Step, x.Run.LastObservedStep, Exception: e);
            if (state != SessionState.Stopped) state = SessionState.Faulted;
            timelineBroken = true;
            return false;
        }
    }

    /// <summary>261217Cl 追加 (A1b、codex2 I45-D D244・I45-P D238): 観測を始めた区間 (b が観測済みの歩より前) ごとの、観測済みの歩の時点の配置の窓 (写さない)。
    /// 観測者が内側の観測の後に投げた歩では、その区間の確定の前の窓 (間引きの前の世代) を返す。その歩で開いた区間は含めない。
    /// 261217Cl 変更 (A2a-1): 同期実行の書き出しと共有するため、中身を <see cref="HeatingExperiment.ConfigurationViewsThrough"/> へ移した</summary>
    //static IReadOnlyList<ConfigurationView> ConfigurationViews(HeatingExperiment x)
    //{
    //    if (x.Run.LastObservedStep is not { } limit) return NoConfigurations;
    //    var views = new List<ConfigurationView>(x.Observer.Segments.Count);
    //    foreach (var s in x.Observer.Segments)
    //        if (s.Configurations is { } log && s.BaseStep < limit) views.Add(log.ViewThrough(limit));
    //    return views.AsReadOnly();
    //} // 261217Cl 変更前
    static IReadOnlyList<ConfigurationView> ConfigurationViews(HeatingExperiment x) => x.ConfigurationViewsThrough(x.Run.LastObservedStep);

    /// <summary>261217Cl 追加 (M6b、I34-D D196・I34-P D197): 観測者の区間を順に通り、観測済みの歩 (LastObservedStep) までの未転記の標本を写す。
    /// 区間を写し終えてから次の区間へ進む (観測済みより先の標本は次の機会。失敗の後は写さない)</summary>
    void Transfer(HeatingExperiment x)
    {
        if (x.Run.LastObservedStep is not { } limit) return;
        var segments = x.Observer.Segments;
        while (transferSegment < segments.Count)
        {
            var s = segments[transferSegment];
            for (; thermodynamicCopied < s.Thermodynamic.Count && s.Thermodynamic[thermodynamicCopied].Step <= limit; thermodynamicCopied++)
            {
                var sample = s.Thermodynamic[thermodynamicCopied];
                thermodynamicLog.Add(new TimelineThermodynamic(s.Segment, s.BaseStep, sample.EffectiveDriftEv - s.BaseDriftEv, sample));
            }
            for (; structuralCopied < s.Structural.Count && s.Structural[structuralCopied].Step <= limit; structuralCopied++)
            {
                beforeStructuralTransfer?.Invoke(s.Structural[structuralCopied]);
                structuralLog.Add(new TimelineStructural(s.Segment, s.BaseStep, s.Structural[structuralCopied]));
            }
            if (transferSegment == segments.Count - 1 || thermodynamicCopied < s.Thermodynamic.Count || structuralCopied < s.Structural.Count) return;
            (transferSegment, thermodynamicCopied, structuralCopied) = (transferSegment + 1, 0, 0);
        }
    }
}
