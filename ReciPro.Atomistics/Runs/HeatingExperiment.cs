using ReciPro.Atomistics.Forces;

namespace ReciPro.Atomistics.Runs;

/// <summary>261217Cl 追加 (A2a-1、設計書 §8.12「A2」、codex2 I48-D D258・I48-P P231): 実験が受理した操作の種類 (物理の進行に関わるものだけ。一時停止・再開・却下はセッションの記録)</summary>
internal enum ExperimentCommandKind
{
    Heat,
    Extend,
}

/// <summary>261217Cl 追加 (A2a-1、I48-D D258): 受理した Heat・Extend の記録。AtStep は受理したときの完成歩 (Heat は要求の歩で、確定は <see cref="MdRunCore.HeatAppliedAtStep"/>)。
/// Extend は対象の区間・b と旧・新の終わり (背景実行の <see cref="Execution.SessionCommandRecord"/> の受理した記録と同じ値)。
/// 261217Cl 変更 (I49): 記録するのは <see cref="MdRunCore.Commands"/> (実行の核。Run を直接呼んでも漏れない)</summary>
internal sealed record ExperimentCommandRecord(ExperimentCommandKind Kind, long AtStep, RunSegment? Segment = null, long? BaseStep = null, long? OldEndStep = null, long? NewEndStep = null);

/// <summary>261217Cl 追加 (M5b-2a、設計書 §8.12、codex2 I29-D D162・D163・I29-P P158): 標準の加熱実験の 1 回の実行 (RunId・実行の核・観測者・区間の結果)。
/// RunId は実行ごとに新しい Guid (同じ条件・同じ seed でも別。MD の乱数は使わない)。<see cref="Advance"/> が正常に戻った後 (261217Cl 変更 M6a: 以前は例外でも)、予定の終わりまで観測した区間の結果を
/// 版を付けて一度だけ発行する (待ちで何度呼んでも同じ ThroughStep なら作らない。延長して終わればその区間の次の版)。途中の結果は <see cref="CurrentResult"/> が
/// 呼ぶたびに作る (版なし)。計算スレッドの中で同期的に使う (背景実行と UI への写しは M6a)</summary>
internal sealed class HeatingExperiment
{
    readonly List<IntervalResult> completed = [];
    //readonly List<ExperimentCommandRecord> commands = []; // 261217Cl 追加 (A2a-1)、変更前 (I49: MdRunCore へ移した)
    static readonly IReadOnlyList<ConfigurationView> NoConfigurations = Array.AsReadOnly(Array.Empty<ConfigurationView>()); // 261217Cl 追加 (A2a-1: MdSession から移した)
    readonly Action<SegmentSamples>? beforeBuild; // 261217Cl 追加 (I32): 試験用に結果の作成の失敗を注入する口

    /// <summary>261217Cl 追加: 実験条件・観測の条件 (標準の間隔・対)</summary>
    public StandardHeatingPlan Plan { get; }

    /// <summary>261217Cl 追加</summary>
    public ObservationPlan Observation { get; }

    /// <summary>261217Cl 追加: 実行の識別</summary>
    public Guid RunId { get; }

    /// <summary>261217Cl 追加: 実行の核 (進めるのは <see cref="Advance"/> から。直接 TryStep・AdvanceUntilBoundary すると結果の発行が遅れ、
    /// 1 回に 2 区間を終えると前の区間の結果を発行しない。I30-D D174: 背景実行もこの型の Advance を通す)</summary>
    public MdRunCore Run { get; }

    /// <summary>261217Cl 追加</summary>
    public HeatingObserver Observer { get; }

    /// <summary>261217Cl 追加: 発行した区間の結果 (発行の順。延長した区間は版ごとに並ぶ)</summary>
    public IReadOnlyList<IntervalResult> CompletedResults => completed;

    /// <summary>261217Cl 追加 (A2a-1、I48-D D258・I48-P P231): 受理した Heat・Extend の記録 (順に)。延長を受理した歩は最後の状態から復元できない
    /// (歩 10 と 20 の延長で、終わりの進行・標本・結果が同じになる) ので、書き出しの来歴のために残す。
    /// 261217Cl 変更 (I49): 実行の核の記録 (<see cref="MdRunCore.Commands"/>) を返す (同期実行で Run.Heat()・Run.Extend() を直接呼ぶと素通りしていた)</summary>
    //public IReadOnlyList<ExperimentCommandRecord> Commands => commands; // 261217Cl 変更前 (I49)
    public IReadOnlyList<ExperimentCommandRecord> Commands => Run.Commands;

    /// <summary>261217Cl 追加 (A1b): 低温の統計の原子ごとの変位のモーメントを解放したか (<see cref="Advance"/> の説明)</summary>
    public bool LowMomentsReleased { get; private set; }

    /// <summary>261217Cl 追加: wrapForces は試験用に力場を包む口。
    /// 261217Cl 追加 (M6a): runId はセッションが先に決めた識別 (既定 = 空なら新しい Guid)。
    /// 261217Cl 追加 (I32-D・I32-P): wrapObserver (観測者を包む) と beforeBuild (区間の結果を作る直前に呼ぶ) は試験用に失敗を注入する口。
    /// 261217Cl 追加 (A1b): observation は観測の条件 (既定 = 計画の nc と既定の間隔・配置の保持。nc が原子数と合わなければ MdRunCore の組み立てで ArgumentException)</summary>
    //internal HeatingExperiment(StandardHeatingPlan plan, Func<IForceProvider, IForceProvider>? wrapForces = null, Guid runId = default,
    //    Func<IStepObserver, IStepObserver>? wrapObserver = null, Action<SegmentSamples>? beforeBuild = null) // 261217Cl 変更前
    internal HeatingExperiment(StandardHeatingPlan plan, Func<IForceProvider, IForceProvider>? wrapForces = null, Guid runId = default,
        Func<IStepObserver, IStepObserver>? wrapObserver = null, Action<SegmentSamples>? beforeBuild = null, ObservationPlan? observation = null)
    {
        this.beforeBuild = beforeBuild;
        Plan = plan;
        RunId = runId == Guid.Empty ? Guid.NewGuid() : runId;
        //Observation = new ObservationPlan(plan.CellsPerEdge); // 261217Cl 変更前
        //Observation = observation ?? new ObservationPlan(plan.CellsPerEdge); // 261218Cl 変更前 (E2)
        Observation = observation ?? new ObservationPlan(plan.CellsPerEdge, atomsPerCell: plan.AtomsPerCell);
        Observer = new HeatingObserver(Observation);
        Run = new MdRunCore(plan, wrapObserver is null ? Observer : wrapObserver(Observer), wrapForces);
    }

    /// <summary>261217Cl 追加: 予算まで、または区間の境目・加熱の待ち・完了・失敗まで進め、終わった区間の結果を発行する (積分・観測の例外はそのまま投げ直す)。
    /// 261217Cl 変更 (M6a、codex2 I31-D・I31-P): 発行は正常に戻ったときだけ。AdvanceUntilBoundary は区間を終えた歩の直後に戻り、観測者が失敗した歩は観測していないので
    /// 区間は終わらない (例外の経路で新しく終わる区間は無い)。発行の例外が積分・観測の元の例外を隠さない。
    /// 261217Cl 追加 (A1b、codex2 I45-D D246・I45-P D239): 発行の後、高温の目標での最初の歩を観測し終え、低温の統計の最後に観測した歩までの版を発行済みなら、
    /// 低温の統計の原子ごとの変位のモーメントを一度だけ解放する (Heat の受理の時点では解放しない: その後の最初の積分・観測が失敗すれば低温のまま止まる)。
    /// 発行済みの版 (原子の表を含む) は残る。通常の経路は最後に観測した区間の結果だけを作るので、低温の結果を作り直すことは無い (作り直せば InvalidOperationException)。
    /// 観測者を直接使う計算は解放しない (呼び手が決める)</summary>
    public AdvanceResult Advance(long maxSteps)
    {
        //try { return Run.AdvanceUntilBoundary(maxSteps); } // 261217Cl 変更前 (finally で発行)
        //finally { Publish(); }
        var result = Run.AdvanceUntilBoundary(maxSteps);
        Publish();
        ReleaseLowMoments(); // 261217Cl 追加 (A1b)
        return result;
    }

    /// <summary>261217Cl 追加 (A1b): <see cref="Advance"/> の説明の条件を満たせば低温の統計の集計を解放する</summary>
    void ReleaseLowMoments()
    {
        if (LowMomentsReleased || Run.HeatAppliedAtStep is not { } applied || !(Run.LastObservedStep >= applied)) return;
        foreach (var s in Observer.Segments)
        {
            if (s.Segment != RunSegment.LowStatistics) continue;
            if (!completed.Exists(r => r.Segment == s.Segment && r.BaseStep == s.BaseStep && r.ThroughStep == s.LastStep)) return; // 最後の観測までの版が無ければ保つ
            s.ReleaseMoments();
            LowMomentsReleased = true;
            return;
        }
    }

    /// <summary>261217Cl 追加。261217Cl 変更 (I49): 受理の記録は実行の核 (<see cref="MdRunCore.Commands"/>) が持つので、委譲に戻した</summary>
    public void Heat() => Run.Heat();
    //public void Heat()
    //{
    //    commands.EnsureCapacity(commands.Count + 1);
    //    var at = Run.Step;
    //    Run.Heat();
    //    commands.Add(new ExperimentCommandRecord(ExperimentCommandKind.Heat, at));
    //} // 261217Cl 変更前 (A2a-1、I49 で核へ移した)

    /// <summary>261217Cl 追加: 統計の区間を延長する (前の結果は変えない。延長した区間を観測し終えたら次の版)。
    /// 261217Cl 変更 (I49): 受理の記録 (歩・区間・b・旧と新の終わり) は実行の核が持つ</summary>
    public void Extend() => Run.Extend();
    //public void Extend()
    //{
    //    commands.EnsureCapacity(commands.Count + 1);
    //    var before = Run.Progress;
    //    Run.Extend();
    //    commands.Add(new ExperimentCommandRecord(ExperimentCommandKind.Extend, before.Step, before.Segment, before.SegmentBaseStep, before.SegmentEndStep, Run.Progress.SegmentEndStep));
    //} // 261217Cl 変更前 (A2a-1、I49 で核へ移した)

    /// <summary>261217Cl 追加 (A2a-1、I48-D D257: MdSession の ConfigurationViews を移した。A1b、codex2 I45-D D244・I45-P D238): 観測を始めた区間 (b が limit より前) ごとの、
    /// 歩 limit の時点の配置の窓 (写さない。区間の順)。観測者が内側の観測の後に投げた歩では、その区間の確定の前の窓 (間引きの前の世代) を返す。その歩で開いた区間は含めない。
    /// limit は最後に観測した歩 (背景実行の転記・同期実行の書き出しの上限)。null (観測した歩が無い) なら空。計算スレッドから呼ぶ</summary>
    internal IReadOnlyList<ConfigurationView> ConfigurationViewsThrough(long? limit)
    {
        if (limit is not { } through) return NoConfigurations;
        var views = new List<ConfigurationView>(Observer.Segments.Count);
        foreach (var s in Observer.Segments)
            if (s.Configurations is { } log && s.BaseStep < through) views.Add(log.ViewThrough(through));
        return views.AsReadOnly();
    }

    /// <summary>261217Cl 追加: 最後に観測した区間の、いまの結果 (区間を終えていれば発行済みの版、途中なら版なしで作る。観測した区間が無ければ null)。
    /// 261217Cl 追加 (I46-D D247): 観測者の内側が観測した後に外側が投げた歩では、標本は実行の最後の観測歩より先まで入っているので null
    /// (MdSession の Current と同じ。変更前は観測していない歩を含む結果を作り、区間の最後の歩なら完成した結果として返した)</summary>
    public IntervalResult? CurrentResult()
    {
        if (Observer.Segments.Count == 0) return null;
        var s = Observer.Segments[^1];
        if (s.LastStep != Run.LastObservedStep) return null; // 261217Cl 追加 (I46-D D247)
        return completed.LastOrDefault(r => r.Segment == s.Segment && r.BaseStep == s.BaseStep && r.ThroughStep == s.LastStep) ?? Build(s, null);
    }

    /// <summary>261217Cl 追加: 予定の終わりまで観測し、同じ (区間, b, ThroughStep) の結果がまだ無い区間の結果を作る。
    /// 261217Cl 追加 (I30-D D173・I30-P P168): AdvanceUntilBoundary は 1 回に高々 1 区間しか終えないので、最後に観測した区間と最後に発行した結果だけを比べる
    /// (毎歩呼んでも割り当て無し)。同じ区間・b で ThroughStep が違えば延長の次の版、それ以外は版 1。
    /// 261217Cl 追加 (I46-D D247): 区間の最後の歩を観測者の内側が観測した後に外側が投げると、失敗の後の Advance(0) が観測していない歩までの版を発行した。
    /// 最後に観測した区間の最後の歩が実行の最後の観測歩と一致するときだけ発行する</summary>
    void Publish()
    {
        if (Observer.Segments.Count == 0) return;
        var s = Observer.Segments[^1];
        //if (s.LastStep != s.EndStep) return; // 261217Cl 変更前
        if (s.LastStep != s.EndStep || s.LastStep != Run.LastObservedStep) return; // 261217Cl 変更 (I46-D D247)
        var previous = completed.Count > 0 ? completed[^1] : null;
        var same = previous is not null && previous.Segment == s.Segment && previous.BaseStep == s.BaseStep;
        if (same && previous!.ThroughStep == s.LastStep) return;
        completed.Add(Build(s, same ? previous!.Version + 1 : 1));
    }

    /// <summary>261217Cl 追加。261217Cl 追加 (A1a、codex2 I40-D D217): 統計の区間には原子ごとの変位の結果 (原子ごとの表は版のある結果だけ)</summary>
    IntervalResult Build(SegmentSamples s, long? version)
    {
        if (s.MomentsReleased) throw new InvalidOperationException($"The displacement moments of {s.Segment} from step {s.BaseStep} were released; its result cannot be rebuilt."); // 261217Cl 追加 (A1b、I45-D D246)
        beforeBuild?.Invoke(s);
        var equilibration = s.Segment is RunSegment.LowEquilibration or RunSegment.HighEquilibration
            ? EquilibrationDiagnostic.From(s, Plan.Thermostat(s.Segment == RunSegment.HighEquilibration).TargetTemperatureK) : (EquilibrationDiagnostic?)null;
        //var displacements = s.Moments is null ? null : AtomicDisplacementStatistics.From(s, Observation, Observer.ReferenceFractional, version.HasValue); // 261218Cl 変更前 (I76-D D541)
        var displacements = s.Moments is null ? null : AtomicDisplacementStatistics.From(s, Observation, Observer.ReferenceFractional, version.HasValue, !Observer.WeightedReflections);
        return new IntervalResult(RunId, s.Segment, s.BaseStep, s.LastStep, s.EndStep, version, IntervalResult.CurrentObservationVersion, IntervalResult.CurrentStatisticsVersion,
            s.Thermodynamic.Count, s.Structural.Count, SegmentStatistics.From(s, Observation),
            DriftDiagnostic.From(s, Plan.AtomCount, Plan.Scale.EpsilonEv, Plan.TimeStepFs), equilibration, displacements);
    }
}
