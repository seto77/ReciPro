using ReciPro.Atomistics.Execution;
using ReciPro.Atomistics.Runs;

namespace ReciPro.Atomistics.Export;

/// <summary>261217Cl 追加 (A2a-1、設計書 §8.12「A2」、codex2 I48-D D257・D258・I48-P P229・P231): 軌跡の書き出しの入力 (不変。どのスレッドからも読める)。
/// 実行の 1 つの時点の条件 (RunId・計画・観測の条件) と、その時点で観測を終えた歩 (<see cref="ThroughStep"/>) までの配置の窓・時系列の標本・受理した操作・発行済みの結果をそろえて持つ。
/// 作るのは <see cref="Capture(MdSession)"/> (背景実行。Snapshot を 1 回だけ読み、セッションが実際に使った計画・観測の条件と組む。上限は TimelineThroughStep) と
/// <see cref="Capture(HeatingExperiment)"/> (同期実行。計算スレッドの歩の境目で呼ぶ。上限は最後に観測した歩) だけ
/// (呼び手が Snapshot と別の計画・観測の条件を組み合わせない。D257。コンストラクタは試験が合成の入力を組むために internal)。
/// 発行済みの結果は上限より先まで進んでいることがある (背景実行の転記の失敗の後。D257 の反例 2)。書き出しはこの入力だけを読み、実験やセッションへ戻らない。
/// 配置の窓は書き出しの間、間引きの前の古い表を持ち続ける (D270。書き終えたら参照を外す)</summary>
internal sealed class TrajectoryExportSource
{
    /// <summary>261217Cl 追加: 値の整合 (配置の窓が上限までで、原子数・時間刻みが計画と同じ) を検査する。合わなければ ArgumentException。
    /// 261217Cl 追加 (codex2 I49-D D278): 区間は順に 1 回ずつで前の窓の終わり ≤ 次の b・上限 ≤ 観測した歩 ≤ 完成した歩・時系列の標本は上限まで (上限が無ければ 0 件)・
    /// 発行済みの結果は同じ実行で観測した歩まで・受理した操作は歩の順で完成した歩まで (結果と操作は上限より先でもよい。D257 の反例 2)・RunId は空でない。
    /// 一覧は写して読み取り専用で持つ (渡した一覧を後で変えても、この入力と作った後の書き出しの中身が食い違わない)</summary>
    internal TrajectoryExportSource(Guid runId, StandardHeatingPlan plan, ObservationPlan observation, long? snapshotNumber, SessionState? sessionState, HeatingPhase? phase,
        SessionFailureKind? sessionFailure, RunFaultKind? runFault, long? completedStep, long? lastObservedStep, long? throughStep, long? heatRequestedAtStep, long? heatAppliedAtStep,
        ConfigurationFrame? initialConfiguration, IReadOnlyList<ConfigurationView> configurations, SampleView<TimelineThermodynamic> thermodynamic,
        SampleView<TimelineStructural> structural, IReadOnlyList<ExperimentCommandRecord> commands, IReadOnlyList<IntervalResult> completedResults)
    {
        ArgumentNullException.ThrowIfNull(plan);
        ArgumentNullException.ThrowIfNull(observation);
        ArgumentNullException.ThrowIfNull(configurations);
        ArgumentNullException.ThrowIfNull(commands);
        ArgumentNullException.ThrowIfNull(completedResults);
        //if (observation.CellsPerEdge != plan.CellsPerEdge) // 261218Cl 変更前 (E2)
        if (observation.CellsPerEdge != plan.CellsPerEdge || observation.AtomsPerCell != plan.AtomsPerCell) // 261218Cl 変更 (E2)
            throw new ArgumentException($"The observation has {observation.CellsPerEdge} cells per edge ({observation.AtomsPerCell} atoms per cell), the plan {plan.CellsPerEdge} ({plan.AtomsPerCell}).", nameof(observation));
        var n = plan.AtomCount;
        if (initialConfiguration is { } initial && (initial.Step != 0 || initial.AtomCount != n))
            throw new ArgumentException($"The initial configuration (step {initial.Step}, {initial.AtomCount} atoms) is not step zero of {n} atoms.", nameof(initialConfiguration));
        long previousBase = -1;
        (RunSegment? previousSegment, long previousThrough) = (null, -1); // 261217Cl 追加 (I49-D D278)
        foreach (var v in configurations)
        {
            if (v.AtomCount != n || v.TimeStepFs != plan.TimeStepFs)
                throw new ArgumentException($"A configuration view of {v.AtomCount} atoms and time step {v.TimeStepFs} fs does not belong to the plan ({n} atoms, {plan.TimeStepFs} fs).", nameof(configurations));
            if (throughStep is not { } limit || v.ThroughStep > limit || v.BaseStep >= limit)
                throw new ArgumentException($"The view of {v.Segment} from step {v.BaseStep} through {v.ThroughStep} lies beyond the export limit {throughStep}.", nameof(configurations));
            if (v.BaseStep <= previousBase) throw new ArgumentException("The configuration views are not in the order of their segments.", nameof(configurations));
            // 261217Cl 追加 (I49-D D278): 区間は順に 1 回ずつ (同じ区間を 2 回・前へ戻らない) で、前の窓の観測の終わりは次の区間の b 以前
            if (v.Segment <= previousSegment || v.BaseStep < previousThrough)
                throw new ArgumentException($"The view of {v.Segment} from step {v.BaseStep} does not follow the view of {previousSegment} through step {previousThrough}.", nameof(configurations));
            previousBase = v.BaseStep;
            (previousSegment, previousThrough) = (v.Segment, v.ThroughStep);
        }
        // 261217Cl 追加 (I49-D D276・D278): 識別・歩の順・標本・結果・操作
        if (runId == Guid.Empty) throw new ArgumentException("The run identifier is empty.", nameof(runId));
        if (throughStep is { } limitStep && !(lastObservedStep >= limitStep) || lastObservedStep is { } observedStep && !(completedStep >= observedStep))
            throw new ArgumentException($"The steps are out of order (through {throughStep}, last observed {lastObservedStep}, completed {completedStep}).");
        if (thermodynamic.Count > 0 && !(thermodynamic[thermodynamic.Count - 1].Sample.Step <= throughStep)
            || structural.Count > 0 && !(structural[structural.Count - 1].Sample.Step <= throughStep))
            throw new ArgumentException($"A time-series sample lies beyond the export limit {throughStep}.");
        foreach (var r in completedResults)
            if (r.RunId != runId || !(r.ThroughStep <= lastObservedStep))
                throw new ArgumentException($"A published result (run {r.RunId}, through step {r.ThroughStep}) is not of run {runId} up to the observed step {lastObservedStep}.", nameof(completedResults));
        long previousAt = 0;
        foreach (var c in commands)
        {
            if (c.AtStep < previousAt || !(c.AtStep <= completedStep))
                throw new ArgumentException($"The command at step {c.AtStep} is not in the order of steps up to the completed step {completedStep}.", nameof(commands));
            previousAt = c.AtStep;
        }
        (RunId, Plan, Observation, SnapshotNumber, SessionState, Phase, SessionFailure, RunFault) = (runId, plan, observation, snapshotNumber, sessionState, phase, sessionFailure, runFault);
        (CompletedStep, LastObservedStep, ThroughStep, HeatRequestedAtStep, HeatAppliedAtStep) = (completedStep, lastObservedStep, throughStep, heatRequestedAtStep, heatAppliedAtStep);
        //(InitialConfiguration, Configurations, Thermodynamic, Structural, Commands, CompletedResults) = (initialConfiguration, configurations, thermodynamic, structural, commands, completedResults); // 261217Cl 変更前 (I49)
        (InitialConfiguration, Configurations, Thermodynamic, Structural, Commands, CompletedResults) = (initialConfiguration, Array.AsReadOnly(configurations.ToArray()), thermodynamic,
            structural, Array.AsReadOnly(commands.ToArray()), Array.AsReadOnly(completedResults.ToArray())); // 261217Cl 変更 (I49-D D278): 写して読み取り専用に
    }

    /// <summary>261217Cl 追加: 実行の識別</summary>
    public Guid RunId { get; }

    /// <summary>261217Cl 追加: 実行の計画 (実際に使った条件)</summary>
    public StandardHeatingPlan Plan { get; }

    /// <summary>261217Cl 追加: 観測の条件 (実際に使った条件)</summary>
    public ObservationPlan Observation { get; }

    /// <summary>261217Cl 追加: 背景実行の Snapshot の番号 (同期実行は null)</summary>
    public long? SnapshotNumber { get; }

    /// <summary>261217Cl 追加: 背景実行の状態 (同期実行は null)</summary>
    public SessionState? SessionState { get; }

    /// <summary>261217Cl 追加: 物理の段階 (背景実行の初期化の前・初期化の失敗では null)</summary>
    public HeatingPhase? Phase { get; }

    /// <summary>261217Cl 追加: 背景実行の止まった原因の種類 (止まっていない・同期実行は null)</summary>
    public SessionFailureKind? SessionFailure { get; }

    /// <summary>261217Cl 追加: 同期実行の止まった原因の種類 (止まっていない・背景実行は null)</summary>
    public RunFaultKind? RunFault { get; }

    /// <summary>261217Cl 追加: 完成した歩 (積分の済んだ最後の歩。観測の済んでいない歩を含みうる)。背景実行の初期化の前は null</summary>
    public long? CompletedStep { get; }

    /// <summary>261217Cl 追加: 観測者が正常に終えた最後の歩</summary>
    public long? LastObservedStep { get; }

    /// <summary>261217Cl 追加: 書き出せる上限の歩 (背景実行は時系列と配置の窓がそろった TimelineThroughStep、同期実行は最後に観測した歩)。観測した歩が無ければ null (歩 0 だけ書ける)</summary>
    public long? ThroughStep { get; }

    /// <summary>261217Cl 追加: 加熱を要求した歩と、高温の目標で最初に成功した歩 (無ければ null)</summary>
    public long? HeatRequestedAtStep { get; }

    /// <summary>261217Cl 追加</summary>
    public long? HeatAppliedAtStep { get; }

    /// <summary>261217Cl 追加: 歩 0 の配置 (保持しない条件では null)</summary>
    public ConfigurationFrame? InitialConfiguration { get; }

    /// <summary>261217Cl 追加: 観測を始めた区間ごとの、上限の時点の配置の窓 (区間の順)</summary>
    public IReadOnlyList<ConfigurationView> Configurations { get; }

    /// <summary>261217Cl 追加: 上限までの熱力学の標本 (歩の順)</summary>
    public SampleView<TimelineThermodynamic> Thermodynamic { get; }

    /// <summary>261217Cl 追加: 上限までの構造の標本 (歩の順)</summary>
    public SampleView<TimelineStructural> Structural { get; }

    /// <summary>261217Cl 追加: 受理した Heat・Extend (順に。背景実行は受理した要求の記録から。上限より後に受理したものも含む)</summary>
    public IReadOnlyList<ExperimentCommandRecord> Commands { get; }

    /// <summary>261217Cl 追加: 発行済みの区間の結果 (発行の順。上限より先まで進んでいることがある)</summary>
    public IReadOnlyList<IntervalResult> CompletedResults { get; }

    /// <summary>261217Cl 追加 (I48-D D257): 背景実行の Snapshot を 1 回だけ読み、セッションが実際に使った計画・観測の条件と組む (どのスレッドからも呼べる)。
    /// 上限は Snapshot の TimelineThroughStep (配置の窓と時系列が同じ観測歩でそろっている)。受理した操作は Snapshot の要求の記録の受理した Heat・Extend から</summary>
    public static TrajectoryExportSource Capture(MdSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        var s = session.Snapshot;
        var p = s.Progress;
        var commands = s.Commands.Where(c => c.Accepted && c.Kind is SessionCommandKind.Heat or SessionCommandKind.Extend)
            .Select(c => c.Kind == SessionCommandKind.Heat ? new ExperimentCommandRecord(ExperimentCommandKind.Heat, c.AtStep)
                : new ExperimentCommandRecord(ExperimentCommandKind.Extend, c.AtStep, c.Segment, c.BaseStep, c.OldEndStep, c.NewEndStep)).ToArray();
        return new TrajectoryExportSource(s.RunId, session.Plan, session.Observation, s.Number, s.State, p?.Phase, s.Failure?.Kind, null, p?.Step, s.LastObservedStep,
            s.TimelineThroughStep, p?.HeatRequestedAtStep, p?.HeatAppliedAtStep, s.InitialConfiguration, s.Configurations ?? [], s.Thermodynamic, s.Structural,
            Array.AsReadOnly(commands), s.CompletedResults);
    }

    /// <summary>261217Cl 追加 (I48-D D257・I48-P P231): 同期実行から。計算スレッドの歩の境目 (Advance の間) で呼ぶ。上限は最後に観測した歩で、
    /// 配置は BaseStep が上限より前の区間の <see cref="ConfigurationLog.ViewThrough"/>、熱力学・構造の標本は上限までを写す (観測者の一覧は渡さない。
    /// 観測者の外側が内側の観測の後に投げた歩の標本と間引きの後の世代を含めない。I46 の反例)</summary>
    public static TrajectoryExportSource Capture(HeatingExperiment experiment)
    {
        ArgumentNullException.ThrowIfNull(experiment);
        var run = experiment.Run;
        var limit = run.LastObservedStep;
        var thermodynamic = new SampleLog<TimelineThermodynamic>();
        var structural = new SampleLog<TimelineStructural>();
        if (limit is { } through)
            foreach (var s in experiment.Observer.Segments)
            {
                foreach (var t in s.Thermodynamic)
                {
                    if (t.Step > through) break;
                    thermodynamic.Add(new TimelineThermodynamic(s.Segment, s.BaseStep, t.EffectiveDriftEv - s.BaseDriftEv, t));
                }
                foreach (var t in s.Structural)
                {
                    if (t.Step > through) break;
                    structural.Add(new TimelineStructural(s.Segment, s.BaseStep, t));
                }
            }
        var p = run.Progress;
        return new TrajectoryExportSource(experiment.RunId, experiment.Plan, experiment.Observation, null, null, p.Phase, null, run.Fault?.Kind, p.Step, limit, limit,
            p.HeatRequestedAtStep, p.HeatAppliedAtStep, experiment.Observer.InitialConfiguration, experiment.ConfigurationViewsThrough(limit), thermodynamic.View, structural.View,
            Array.AsReadOnly(experiment.Commands.ToArray()), Array.AsReadOnly(experiment.CompletedResults.ToArray()));
    }
}
