using ReciPro.Atomistics.Dynamics;
using ReciPro.Atomistics.Forces;
using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Neighbors;
using ReciPro.Atomistics.Numerics;

namespace ReciPro.Atomistics.Runs;

/// <summary>261217Cl 追加 (M5a-1、codex2 I26-D D118・I26-P P119): 標準の加熱実験の進行。
/// AwaitingHeating は低温の統計を閉じて利用者の Heat か Extend を待つ (進めない)。HeatingPending は Heat を受け付けたが、高温の目標での最初の歩がまだ成功していない。
/// Completed は高温の統計を閉じた (Extend で続けられる)。Faulted は積分の失敗か観測者の例外で止まった (M5a-1 では再開しない)</summary>
public enum HeatingPhase
{
    LowEquilibration,
    LowStatistics,
    AwaitingHeating,
    HeatingPending,
    HighEquilibration,
    HighStatistics,
    Completed,
    Faulted,
}

/// <summary>261217Cl 追加 (M5a-1): 完成した歩が属する区間</summary>
public enum RunSegment
{
    LowEquilibration,
    LowStatistics,
    HighEquilibration,
    HighStatistics,
}

/// <summary>261217Cl 追加 (M5a-1、codex2 I26-D D117・I26-P P118): 実行の進行の値 (画面にも渡せる)。区間は (b, e] で、b = <see cref="SegmentBaseStep"/> (区間の最初の歩を試みる直前の完成歩)、
/// e = <see cref="SegmentEndStep"/> (最後に含める完成歩)。区間内の番号は Step − b。<see cref="Segment"/> は進めている区間 (AwaitingHeating・Completed・Faulted では最後の区間)。
/// 加熱の要求の歩と、高温の目標で最初に成功した歩 (確定) を別に持つ (成功の前は null)</summary>
public readonly record struct RunProgress(long Step, double TimeFs, HeatingPhase Phase, RunSegment Segment, long SegmentBaseStep, long SegmentEndStep,
    long? HeatRequestedAtStep, long? HeatAppliedAtStep)
{
    /// <summary>261217Cl 追加: 区間内の番号 Step − b</summary>
    public long StepInSegment => Step - SegmentBaseStep;
}

/// <summary>261217Cl 追加 (M5a-1): <see cref="MdRunCore.AdvanceUntilBoundary"/> が止まった理由。予算の最後と区間の最後が重なれば区間の側 (I26-D D122)</summary>
public enum AdvanceStopReason
{
    StepLimit,
    SegmentBoundary,
    AwaitingHeating,
    Completed,
    Faulted,
}

/// <summary>261217Cl 追加 (M5a-1): <see cref="MdRunCore.AdvanceUntilBoundary"/> の結果。AdvancedSteps は今回成功した歩数</summary>
public readonly record struct AdvanceResult(long AdvancedSteps, AdvanceStopReason Reason, long Step, HeatingPhase Phase);

/// <summary>261217Cl 追加 (M5a-1、codex2 I26-D D119・I26-P P120): 実行が止まった原因。Integration は積分の失敗 (完成状態は n のまま、Step は試みた n + 1、Failure にその内容)、
/// Observer は確定した歩 n + 1 の観測者の例外 (完成状態は n + 1、Step は n + 1、Exception にその例外。同じ歩を積分し直さない)。
/// 261217Cl 追加 (I27-D D126): IntegrationException は積分器が投げた想定外の例外 (完成状態は n のまま、Step は試みた n + 1、Exception にその例外)</summary>
internal sealed record RunFault(RunFaultKind Kind, long Step, StepFailure? Failure, Exception? Exception);

/// <summary>261217Cl 追加 (M5a-1)</summary>
internal enum RunFaultKind
{
    Integration,
    Observer,
    IntegrationException, // 261217Cl 追加 (I27-D D126)
}

/// <summary>261217Cl 追加 (M5a-1、codex2 I26-D D119): 成功した 1 歩の完成状態を、計算スレッドの中で同期的に読む観測者。
/// 観測者は読むだけで、積分器・浴の条件を変えられない (stepper を渡さない)。観測の中から <see cref="MdRunCore"/> の操作を呼べば InvalidOperationException。
/// 261217Cl 追加 (I27-P P124): 統計の標本は OnCompleted から採る (各歩に 1 回だけ渡る。<see cref="MdRunCore.Current"/> は表示・初期状態・進行の確認用)。
/// 例外を投げれば実行は Faulted になり (その歩は確定したまま)、例外は TryStep の呼び出し側へそのまま出る</summary>
internal interface IStepObserver
{
    /// <summary>261217Cl 追加 (M5a-2): 実行を組み立てた直後に 1 回 (歩 0 の初期状態。格子点の基準などを取る)。例外は MdRunCore のコンストラクタから出る</summary>
    void OnStarted(in CompletedStepView initial);

    /// <summary>261217Cl 追加: 確定した歩ごとに 1 回 (積分の失敗した歩では呼ばない)</summary>
    void OnCompleted(in CompletedStepView step);
}

/// <summary>261217Cl 追加 (M5a-1、codex2 I26-D D119): 確定した 1 歩の観測 (その歩が属する区間・番号と、完成状態)。
/// 配列の ReadOnlySpan は次の歩の始まりまで有効 (<see cref="EnsembleStepper"/> の契約)。ref struct なので保存できない (保存・別スレッドには写して渡す)。
/// 261217Cl 追加 (I27-D D127): 配列だけでなく**すべての性質**が、作ったときの歩の間だけ有効。区間は作ったときの値を持ち、状態は積分器のいまの値を読むので、
/// 次の歩の後に読むと食い違う。そのときは InvalidOperationException (観測者の中で標本に要る値を写す)</summary>
internal readonly ref struct CompletedStepView
{
    readonly EnsembleStepper s;
    readonly long step; // 261217Cl 追加 (I27-D D127): 作ったときの完成歩

    /// <summary>261217Cl 追加</summary>
    internal CompletedStepView(EnsembleStepper stepper, RunSegment segment, long segmentBaseStep, long segmentEndStep, long neighborListGeneration)
        => (s, step, Segment, SegmentBaseStep, SegmentEndStep, NeighborListGeneration) = (stepper, stepper.Step, segment, segmentBaseStep, segmentEndStep, neighborListGeneration);

    /// <summary>261217Cl 追加 (I27-D D127): 積分器が作ったときの歩のままか確かめてから返す</summary>
    EnsembleStepper S => s.Step == step ? s : throw new InvalidOperationException($"This view of step {step} was read after step {s.Step} was completed.");

    /// <summary>261217Cl 追加 (I27-D D124): 歩 0 の初期状態 (区間に属さない。区間内の番号は 0 で、統計の標本にならない)</summary>
    public bool IsInitialState => S.Step == 0;

    /// <summary>261217Cl 追加: その歩が属する区間と (b, e]。261217Cl 変更 (I28-P P142): 作ったときの値だが、古い view では読めない (配列と同じ契約)</summary>
    // 変更前: public RunSegment Segment { get; }
    public RunSegment Segment { get { _ = S; return field; } }

    /// <summary>261217Cl 追加</summary>
    // 変更前: public long SegmentBaseStep { get; }
    public long SegmentBaseStep { get { _ = S; return field; } }

    /// <summary>261217Cl 追加</summary>
    // 変更前: public long SegmentEndStep { get; }
    public long SegmentEndStep { get { _ = S; return field; } }

    /// <summary>261217Cl 追加: 近接リストの世代 (作り直しの数え上げ用)</summary>
    // 変更前: public long NeighborListGeneration { get; }
    public long NeighborListGeneration { get { _ = S; return field; } }

    /// <summary>261217Cl 追加: 完成した歩と区間内の番号 (1 から)、区間の最後の歩か、統計の区間か</summary>
    public long Step => S.Step;

    /// <summary>261217Cl 追加</summary>
    public long StepInSegment => S.Step - SegmentBaseStep;

    /// <summary>261217Cl 追加</summary>
    public bool IsSegmentEnd => S.Step == SegmentEndStep;

    /// <summary>261217Cl 追加</summary>
    public bool IsStatistics => Segment is RunSegment.LowStatistics or RunSegment.HighStatistics;

    /// <summary>261217Cl 追加: 完成状態 (<see cref="EnsembleStepper"/> の同名の性質)</summary>
    public double TimeFs => S.TimeFs;

    /// <summary>261217Cl 追加 (A1b): 時間刻み (fs)</summary>
    public double TimeStepFs => S.TimeStepFs;

    /// <summary>261217Cl 追加</summary>
    public Cell Cell => S.Cell;

    /// <summary>261217Cl 追加</summary>
    public int AtomCount => S.AtomCount;

    /// <summary>261217Cl 追加</summary>
    public ReadOnlySpan<double> X => S.X;

    /// <summary>261217Cl 追加</summary>
    public ReadOnlySpan<double> Y => S.Y;

    /// <summary>261217Cl 追加</summary>
    public ReadOnlySpan<double> Z => S.Z;

    /// <summary>261217Cl 追加</summary>
    public ReadOnlySpan<int> ImageX => S.ImageX;

    /// <summary>261217Cl 追加</summary>
    public ReadOnlySpan<int> ImageY => S.ImageY;

    /// <summary>261217Cl 追加</summary>
    public ReadOnlySpan<int> ImageZ => S.ImageZ;

    /// <summary>261217Cl 追加</summary>
    public ReadOnlySpan<double> Vx => S.Vx;

    /// <summary>261217Cl 追加</summary>
    public ReadOnlySpan<double> Vy => S.Vy;

    /// <summary>261217Cl 追加</summary>
    public ReadOnlySpan<double> Vz => S.Vz;

    /// <summary>261217Cl 追加</summary>
    public ReadOnlySpan<double> MassesU => S.MassesU;

    /// <summary>261217Cl 追加</summary>
    public double KineticEv => S.KineticEv;

    /// <summary>261217Cl 追加</summary>
    public double PotentialEv => S.PotentialEv;

    /// <summary>261217Cl 追加</summary>
    public double TemperatureK => S.TemperatureK;

    /// <summary>261217Cl 追加</summary>
    public double? VirialEv => S.VirialEv;

    /// <summary>261217Cl 追加</summary>
    public double? PressureEvPerA3 => S.PressureEvPerA3;

    /// <summary>261217Cl 追加</summary>
    public double EffectiveEnergyEv => S.EffectiveEnergyEv;

    /// <summary>261217Cl 追加: 1 歩ごとの H_eff の変化の累計 (区間の漂いは、この値と区間の b の歩の値との差。I26-D D117)</summary>
    public double EffectiveEnergyDriftEv => S.EffectiveEnergyDriftEv;

    /// <summary>261217Cl 追加: 確定して使った熱浴・圧力浴</summary>
    public ThermostatConditions? Thermostat => S.Thermostat;

    /// <summary>261217Cl 追加</summary>
    public BarostatConditions? Barostat => S.Barostat;

    /// <summary>261217Cl 追加: 乱数の状態 (再現の照合用)</summary>
    public RandomStreamState ThermostatRandomState => S.ThermostatRandomState;

    /// <summary>261217Cl 追加</summary>
    public RandomStreamState BarostatRandomState => S.BarostatRandomState;
}

/// <summary>261217Cl 追加 (M5a-1、設計書 §8.12、codex2 I26-D D116〜D122・I26-P P117〜P120): 標準の加熱実験の同期実行の核。積分器・近接リスト・乱数を所有し、外へ出さない。
/// 区間は (b, e] (<see cref="RunProgress"/>): 標準では低温の平衡化 (0, 10,000]・低温の統計 (10,000, 50,000]・高温の平衡化 (50,000, 60,000]・高温の統計 (60,000, 100,000]。
/// 歩が属する区間は**進める前に**決める (10,000 歩目は平衡化の最後、50,000 歩目は低温の統計の最後)。
///
/// 1 歩 (<see cref="TryStep"/>) の順: 再入と進められる段階かの検査 → この試行の区間 → <see cref="EnsembleStepper.TryAdvance"/> →
/// 失敗なら LastFailure を記録して Faulted (観測者は呼ばない) → 成功なら加熱の確定 (HeatingPending → HighEquilibration) → 観測者を 1 回 → 区間の最後なら次の段階へ。
/// 加熱 (<see cref="Heat"/>) は熱浴の目標温度だけを変える (速度・乱数・近接リストは作り直さない。圧力浴は熱浴の目標を使う)。
/// 延長 (<see cref="Extend"/>) は同じ統計の区間を続ける (b・観測の位相を保つ)。
///
/// 契約: スレッド安全ではない (1 つの計算スレッドから順に呼ぶ)。観測者の中から TryStep・Heat・Extend・AdvanceUntilBoundary を呼べば InvalidOperationException。
/// 進められない段階 (AwaitingHeating・Completed・Faulted) の TryStep、許されない段階の Heat・Extend も InvalidOperationException。TryStep の false は積分の数値の失敗だけ。
/// Faulted の後は自動で再試行しない (同じ状態・条件・乱数からは同じ失敗になる。利用者の再開は M6a)</summary>
internal sealed class MdRunCore
{
    readonly EnsembleStepper stepper;
    readonly VerletList list;
    readonly IStepObserver? observer;
    HeatingPhase phase = HeatingPhase.LowEquilibration;
    RunSegment segment = RunSegment.LowEquilibration;
    long segmentBase, segmentEnd;
    // 261217Cl 追加 (I27-D D124): 最後に確定した歩が属する区間 (Progress の「次に進める区間」と分ける。境目の後・Heat の後も、確定した歩の所属は変えない)
    RunSegment completedSegment = RunSegment.LowEquilibration;
    long completedBase, completedEnd;
    bool busy;
    readonly List<ExperimentCommandRecord> commands = []; // 261217Cl 追加 (A2a-1、I49: HeatingExperiment から移した)

    /// <summary>261217Cl 追加: 条件 (検査済み)</summary>
    public StandardHeatingPlan Plan { get; }

    /// <summary>261217Cl 追加: 進行の段階</summary>
    public HeatingPhase Phase => phase;

    /// <summary>261217Cl 追加: 最後に確定した歩</summary>
    public long Step => stepper.Step;

    /// <summary>261217Cl 追加: 加熱を要求したときの完成歩と、高温の目標で最初に成功した歩 (成功の前は null)</summary>
    public long? HeatRequestedAtStep { get; private set; }

    /// <summary>261217Cl 追加</summary>
    public long? HeatAppliedAtStep { get; private set; }

    /// <summary>261217Cl 追加 (A2a-1、I48-D D258・I48-P P231。I49 で HeatingExperiment から移した): 受理した <see cref="Heat"/>・<see cref="Extend"/> の記録 (受理の順)。
    /// 延長を受理した歩は最後の状態から復元できない (歩 10 と 20 の延長で、終わりの進行・標本・結果が同じになる) ので、書き出しの来歴のために残す。
    /// 実行の核の中で記録するので、どの呼び手 (HeatingExperiment・MdSession・Run を直接) から受理しても漏れない。却下 (例外) は記録しない</summary>
    public IReadOnlyList<ExperimentCommandRecord> Commands => commands;

    /// <summary>261217Cl 追加: 最後に観測者が正常に終えた歩 (観測者が無い、またはまだ無ければ null)</summary>
    public long? LastObservedStep { get; private set; }

    /// <summary>261217Cl 追加: 最後の積分の失敗 (Faulted の原因が積分のとき)</summary>
    public StepFailure? LastFailure { get; private set; }

    /// <summary>261217Cl 追加: 止まった原因 (Faulted の間だけ)</summary>
    public RunFault? Fault { get; private set; }

    /// <summary>261217Cl 追加: 進行の値</summary>
    public RunProgress Progress => new(stepper.Step, stepper.TimeFs, phase, segment, segmentBase, segmentEnd, HeatRequestedAtStep, HeatAppliedAtStep);

    /// <summary>261217Cl 追加: いまの完成状態。観測者の中からも読める。
    /// 261217Cl 変更 (I27-D D124): 区間の情報は、最後に確定した歩が確定したときの所属 (Progress の次に進める区間とは別。7 歩目の後も LowEquilibration の 7/7、Heat の後も低温の統計)。
    /// 歩 0 は初期状態 (<see cref="CompletedStepView.IsInitialState"/>、低温の平衡化の b = 0)。延長は確定した歩の所属を書き換えない</summary>
    public CompletedStepView Current => new(stepper, completedSegment, completedBase, completedEnd, list.Generation);

    /// <summary>261217Cl 追加: 標準の加熱実験を組み立てる (歩 0 の F⁰ まで評価する)。初速度は系列 0 で低温の温度から引き (重心は除く、温度は合わせない)、
    /// 熱浴は低温の目標、圧力浴は P₀、守りは停止の距離と 1 歩の移動の上限。wrapForces は試験用に力場を包む口 (失敗を注入する。公開の API には出さない)</summary>
    internal MdRunCore(StandardHeatingPlan plan, IStepObserver? observer = null, Func<IForceProvider, IForceProvider>? wrapForces = null)
    {
        ArgumentNullException.ThrowIfNull(plan);
        Plan = plan;
        this.observer = observer;
        // 261217Cl 変更 (I27-P P123): 力場と近接リストを先に作る (カットオフ・skin の誤りを、大きな配列を作る前に拒む)
        //var lj = new LennardJonesTS(plan.Scale, plan.CutoffInSigma, plan.StopDistanceInSigma); // 261218Cl 変更前 (E2: ここから 7 行)
        //list = new VerletList(lj.CutoffA, plan.SkinA);
        //var nc = plan.CellsPerEdge;
        //var lattice = FccLattice.Build(plan.LatticeConstantA, nc, nc, nc);
        //var n = lattice.PositionsA.Length;
        //var masses = new double[n];
        //Array.Fill(masses, plan.Scale.MassU);
        // 261218Cl 変更 (多元素化 E2): 格子と原子ごとの種を先に作る (力場は種の配列を持つ)。単元素の FCC は従来と同じ配置・質量・力 (ビットで同じ)
        var (lattice, species) = plan.Build();
        var lj = new LennardJonesTS(plan.Model, species, plan.CutoffInSigma, plan.StopDistanceInSigma);
        list = new VerletList(lj.CutoffA, plan.SkinA);
        // 261218Cl 追加 (I76-D D539): 立方の箱の幅が r_c + skin の 2 倍を越えること (現れる対の最大の r_c)。近接リストの「セルが小さい」より先に、直し方の分かる言葉で拒む。
        // 計画は書き出しの試験などで小さい nc も表すので、計画でなく走らせるときに検査する。格子定数は勝手に大きくしない。丸めの余裕の厳密な判定は近接リスト
        if (!(plan.CellsPerEdge * plan.LatticeConstantA > 2 * list.ListRadiusA))
            throw new ArgumentOutOfRangeException(nameof(plan), plan.CellsPerEdge,
                $"The box ({plan.CellsPerEdge * plan.LatticeConstantA:G6} A) must be wider than twice the cutoff plus the skin ({2 * list.ListRadiusA:G6} A); use more unit cells.");
        var n = lattice.PositionsA.Length;
        var masses = plan.MassesU(species);
        var v = new Vec3d[n];
        var random = RandomStream.Create(plan.Seed, RandomStreams.InitialVelocity);
        InitialVelocities.Generate(v, masses, plan.LowTemperatureK, ref random, exactTemperature: false);
        stepper = new EnsembleStepper(wrapForces is null ? lj : wrapForces(lj), lattice.Cell, lattice.PositionsA, v, masses, plan.TimeStepFs, list,
            thermostat: plan.Thermostat(high: false), randomSeed: plan.Seed, barostat: plan.Barostat, maxDriftA: plan.MaxDriftA);
        segmentEnd = completedEnd = plan.EquilibrationSteps;
        observer?.OnStarted(Current); // 261217Cl 追加 (M5a-2)
    }

    /// <summary>261217Cl 追加: 1 歩進める。成功なら true (観測者を 1 回呼び、区間の最後なら次の段階へ)。積分の失敗なら false で Faulted (完成状態は n のまま、LastFailure・Fault に記録)。
    /// 観測者の例外は Faulted にして (歩は確定したまま) そのまま投げ直す。進められない段階・再入は InvalidOperationException。
    /// 261217Cl 追加 (I27-D D126): 積分器の想定外の例外も Faulted (RunFaultKind.IntegrationException、完成状態は n) にして投げ直す</summary>
    public bool TryStep()
    {
        Enter();
        if (phase is HeatingPhase.AwaitingHeating or HeatingPhase.Completed or HeatingPhase.Faulted)
        {
            busy = false;
            throw new InvalidOperationException($"The run cannot advance in phase {phase}.");
        }
        try
        {
            // この試行が属する区間 (segment・segmentBase・segmentEnd) は、前の歩の終わりか Heat・Extend で決まっている
            bool advanced;
            StepFailure? failure;
            try
            {
                advanced = stepper.TryAdvance(out failure);
            }
            catch (Exception e)
            {
                // 261217Cl 追加 (I27-D D126): 積分器の想定外の例外も Faulted にして投げ直す (完成状態は n のまま。以前は記録せず、次の TryStep で進めてしまった)
                (Fault, phase) = (new RunFault(RunFaultKind.IntegrationException, stepper.Step + 1, null, e), HeatingPhase.Faulted);
                throw;
            }
            if (!advanced)
            {
                (LastFailure, Fault, phase) = (failure!, new RunFault(RunFaultKind.Integration, failure!.AttemptedStep, failure, null), HeatingPhase.Faulted);
                return false;
            }
            if (phase == HeatingPhase.HeatingPending) (HeatAppliedAtStep, phase) = (stepper.Step, HeatingPhase.HighEquilibration);
            (completedSegment, completedBase, completedEnd) = (segment, segmentBase, segmentEnd); // 261217Cl 追加 (I27-D D124): 観測者の前に確定した歩の所属を決める
            if (observer is not null)
            {
                try
                {
                    observer.OnCompleted(Current);
                }
                catch (Exception e)
                {
                    (Fault, phase) = (new RunFault(RunFaultKind.Observer, stepper.Step, null, e), HeatingPhase.Faulted);
                    throw;
                }
                LastObservedStep = stepper.Step;
            }
            if (stepper.Step == segmentEnd) CloseSegment();
            return true;
        }
        finally
        {
            busy = false;
        }
    }

    /// <summary>261217Cl 追加: 区間の最後の歩の後の遷移 (平衡化 → 統計は次の区間を開く。低温の統計 → 加熱待ち、高温の統計 → 完了は区間を保つ)</summary>
    void CloseSegment()
    {
        var step = stepper.Step;
        switch (phase)
        {
            case HeatingPhase.LowEquilibration:
                (phase, segment, segmentBase, segmentEnd) = (HeatingPhase.LowStatistics, RunSegment.LowStatistics, step, checked(step + Plan.StatisticsSteps));
                break;
            case HeatingPhase.LowStatistics:
                phase = HeatingPhase.AwaitingHeating;
                break;
            case HeatingPhase.HighEquilibration:
                (phase, segment, segmentBase, segmentEnd) = (HeatingPhase.HighStatistics, RunSegment.HighStatistics, step, checked(step + Plan.StatisticsSteps));
                break;
            case HeatingPhase.HighStatistics:
                phase = HeatingPhase.Completed;
                break;
        }
    }

    /// <summary>261217Cl 追加: 加熱を要求する (AwaitingHeating だけ)。熱浴の目標を高温にし、高温の平衡化の区間 (b = いまの歩) を開いて HeatingPending にする。
    /// 確定は次の歩の成功 (<see cref="HeatAppliedAtStep"/>)。その歩が失敗すれば Faulted のまま区間を進めない</summary>
    public void Heat()
    {
        Enter();
        try
        {
            if (phase != HeatingPhase.AwaitingHeating) throw new InvalidOperationException($"Heat is accepted only while awaiting heating (phase {phase}).");
            var step = stepper.Step;
            var end = checked(step + Plan.EquilibrationSteps);
            // 261217Cl 追加 (I49、codex2 I49-D D274・I49-P P235): 記録 (参照型) を作り一覧の容量を確保してから状態を変え、変えた後は確保済みの一覧へ足すだけ (変えた後の確保の失敗で記録が漏れない)
            var record = new ExperimentCommandRecord(ExperimentCommandKind.Heat, step);
            commands.EnsureCapacity(commands.Count + 1);
            stepper.SetThermostat(Plan.Thermostat(high: true));
            (HeatRequestedAtStep, phase, segment, segmentBase, segmentEnd) = (step, HeatingPhase.HeatingPending, RunSegment.HighEquilibration, step, end);
            commands.Add(record);
        }
        finally
        {
            busy = false;
        }
    }

    /// <summary>261217Cl 追加: 統計の区間を <see cref="StandardHeatingPlan.ExtensionSteps"/> 歩延ばす。LowStatistics・HighStatistics は終わりを延ばし、
    /// AwaitingHeating は LowStatistics に、Completed は HighStatistics に戻す (区間の b・観測の位相を保つ)。ほかの段階は InvalidOperationException。
    /// 261217Cl 追加 (I27-D D128): 低温の側は、延ばした後に高温の平衡化・統計の歩数を足しても long に収まらなければ OverflowException (段階は変えない)</summary>
    public void Extend()
    {
        Enter();
        try
        {
            var next = phase switch
            {
                HeatingPhase.LowStatistics or HeatingPhase.AwaitingHeating => HeatingPhase.LowStatistics,
                HeatingPhase.HighStatistics or HeatingPhase.Completed => HeatingPhase.HighStatistics,
                _ => throw new InvalidOperationException($"Only a statistics interval can be extended (phase {phase})."),
            };
            var end = checked(segmentEnd + Plan.ExtensionSteps);
            if (next == HeatingPhase.LowStatistics) _ = checked(end + Plan.EquilibrationSteps + Plan.StatisticsSteps); // 261217Cl 追加 (I27-D D128): 高温の 2 区間の歩数も表せること
            // 261217Cl 追加 (I49、I49-D D274): Heat と同じく、記録を作り容量を確保してから状態を変える (受理の歩・区間・b・旧と新の終わり)
            var record = new ExperimentCommandRecord(ExperimentCommandKind.Extend, stepper.Step, segment, segmentBase, segmentEnd, end);
            commands.EnsureCapacity(commands.Count + 1);
            (segmentEnd, phase) = (end, next);
            commands.Add(record); // 261217Cl 追加 (I49)
        }
        finally
        {
            busy = false;
        }
    }

    /// <summary>261217Cl 追加: 最大 maxSteps 歩、区間の境目か失敗まで進める (I26-D D122)。進められない段階なら 0 歩でその理由。
    /// 予算の最後の歩が区間の最後でもあれば境目の理由を返す。観測者の例外はそのまま出る (Faulted)。maxSteps が負なら ArgumentOutOfRangeException</summary>
    public AdvanceResult AdvanceUntilBoundary(long maxSteps)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(maxSteps);
        if (busy) throw new InvalidOperationException("The run was re-entered from its observer.");
        long done = 0;
        while (true)
        {
            var stopped = phase switch
            {
                HeatingPhase.AwaitingHeating => AdvanceStopReason.AwaitingHeating,
                HeatingPhase.Completed => AdvanceStopReason.Completed,
                HeatingPhase.Faulted => AdvanceStopReason.Faulted,
                _ => (AdvanceStopReason?)null,
            };
            if (stopped is { } reason) return new(done, reason, stepper.Step, phase);
            if (done == maxSteps) return new(done, AdvanceStopReason.StepLimit, stepper.Step, phase);
            var boundary = stepper.Step + 1 == segmentEnd;
            if (!TryStep()) return new(done, AdvanceStopReason.Faulted, stepper.Step, phase);
            done++;
            if (boundary && phase is not (HeatingPhase.AwaitingHeating or HeatingPhase.Completed)) return new(done, AdvanceStopReason.SegmentBoundary, stepper.Step, phase);
        }
    }

    /// <summary>261217Cl 追加: 操作の入口 (再入と Faulted の検査)。Faulted では TryStep・Heat・Extend とも InvalidOperationException (I26-D D121)</summary>
    void Enter()
    {
        if (busy) throw new InvalidOperationException("The run was re-entered from its observer.");
        if (phase == HeatingPhase.Faulted) throw new InvalidOperationException("The run has faulted; it cannot continue (restart is planned for M6a).");
        busy = true;
    }
}
