using ReciPro.Atomistics.Dynamics;
using ReciPro.Atomistics.Forces;
using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Neighbors;
using ReciPro.Atomistics.Numerics;
using ReciPro.Atomistics.Runs;
using ReciPro.Atomistics.Tests.Fixtures;

namespace ReciPro.Atomistics.Tests.Runs;

/// <summary>261217Cl 追加 (M5a-1、codex2 I26-D D123・I26-P P122): 標準の加熱実験の条件と同期実行の核。M4d の直接の実行との一致、区間 (b, e] の所属、加熱の要求と確定、
/// 延長、失敗と観測者の例外、再入、歩数の予算と境目、刻み方に依らない軌跡。短い試験は 4³ = 256 原子で、平衡化 7・統計 13・延長 11 歩 (観測の間隔で割り切れない長さ)</summary>
public class MdRunCoreTests
{
    static readonly LennardJonesScale Ar = LennardJonesScale.Argon;

    /// <summary>短い区間の条件 (4³、7・13・11 歩)</summary>
    static StandardHeatingPlan Small => new(cellsPerEdge: 4, equilibrationSteps: 7, statisticsSteps: 13, extensionSteps: 11);

    delegate void StepHandler(in CompletedStepView step);

    sealed class Observer(StepHandler handler) : IStepObserver
    {
        public void OnStarted(in CompletedStepView initial) { } // 261217Cl 追加 (M5a-2)

        public void OnCompleted(in CompletedStepView step) => handler(in step);
    }

    /// <summary>観測した 1 歩 (区間と番号、その時点の区間の終わり)</summary>
    sealed record Seen(long Step, RunSegment Segment, long Base, long End, long InSegment, bool IsEnd, bool IsStatistics);

    static (MdRunCore Run, List<Seen> Seen) Recorded(StandardHeatingPlan plan, Func<IForceProvider, IForceProvider>? wrap = null)
    {
        var seen = new List<Seen>();
        var run = new MdRunCore(plan, new Observer((in CompletedStepView v) =>
            seen.Add(new Seen(v.Step, v.Segment, v.SegmentBaseStep, v.SegmentEndStep, v.StepInSegment, v.IsSegmentEnd, v.IsStatistics))), wrap);
        return (run, seen);
    }

    static double[] State(in CompletedStepView v)
    {
        var images = new double[3 * v.AtomCount];
        for (var i = 0; i < v.AtomCount; i++) (images[3 * i], images[3 * i + 1], images[3 * i + 2]) = (v.ImageX[i], v.ImageY[i], v.ImageZ[i]);
        return [.. v.X, .. v.Y, .. v.Z, .. v.Vx, .. v.Vy, .. v.Vz, .. images, v.KineticEv, v.PotentialEv, v.EffectiveEnergyDriftEv, v.Cell.VolumeA3, v.Step];
    }

    static (double[] State, RandomStreamState Thermostat, RandomStreamState Barostat) Snapshot(MdRunCore run)
    {
        var v = run.Current;
        return (State(v), v.ThermostatRandomState, v.BarostatRandomState);
    }

    static void AssertSame((double[] State, RandomStreamState Thermostat, RandomStreamState Barostat) expected, (double[] State, RandomStreamState Thermostat, RandomStreamState Barostat) actual)
    {
        Assert.Equal(expected.State, actual.State);
        Assert.Equal((expected.Thermostat, expected.Barostat), (actual.Thermostat, actual.Barostat));
    }

    /// <summary>加熱を挟んで終わりまで、境目ごとに進める (待ちなら Heat)</summary>
    static void RunToCompletion(MdRunCore run, long chunk = long.MaxValue)
    {
        while (run.Phase != HeatingPhase.Completed)
        {
            var r = run.AdvanceUntilBoundary(chunk);
            Assert.NotEqual(AdvanceStopReason.Faulted, r.Reason);
            if (r.Reason == AdvanceStopReason.AwaitingHeating) run.Heat();
        }
    }

    /// <summary>M4d の標準実験 (BarostatStepperTests.ArFcc と StandardHeatingExperiment) を、製品の条件の型を使わずに組んだ積分器</summary>
    static EnsembleStepper DirectM4d()
    {
        var lattice = FccLattice.Build(5.276399659024653, 5, 5, 5);
        var n = lattice.PositionsA.Length;
        var masses = Enumerable.Repeat(Ar.MassU, n).ToArray();
        var v = new Vec3d[n];
        var random = RandomStream.Create(261216, RandomStreams.InitialVelocity);
        InitialVelocities.Generate(v, masses, 0.30 * Ar.TemperatureK, ref random);
        var lj = new LennardJonesTS(Ar, stopDistanceInSigma: 0.7);
        return new EnsembleStepper(lj, lattice.Cell, lattice.PositionsA, v, masses, 0.002 * Ar.TimeFs, new VerletList(lj.CutoffA, 0.3 * Ar.SigmaA),
            thermostat: new ThermostatConditions(0.30 * Ar.TemperatureK, 0.5 * Ar.TimeFs), randomSeed: 261216,
            barostat: new BarostatConditions(0.10 * Ar.PressureEvPerA3, 2 * Ar.TimeFs, 0.02 / Ar.PressureEvPerA3), maxDriftA: 0.15 * Ar.SigmaA);
    }

    static (double[] State, RandomStreamState Thermostat, RandomStreamState Barostat) Snapshot(EnsembleStepper s)
        => Snapshot(new CompletedStepView(s, RunSegment.LowEquilibration, 0, 0, 0));

    static (double[] State, RandomStreamState Thermostat, RandomStreamState Barostat) Snapshot(in CompletedStepView v) => (State(v), v.ThermostatRandomState, v.BarostatRandomState);

    /// <summary>既定の条件は M4d の標準実験と同じ: 物理単位の値、歩 0 の状態 (瞬間の T* = 0.3023354926868107。codex2 I26-P P117)、300 歩後の状態と乱数</summary>
    [Fact]
    public void StandardPlanMatchesM4d()
    {
        var plan = new StandardHeatingPlan();
        Assert.Equal(5.276399659024653, plan.LatticeConstantA);
        Assert.Equal((500, 100_000L), (plan.AtomCount, plan.TotalSteps));
        Assert.Equal((0.30 * Ar.TemperatureK, 0.50 * Ar.TemperatureK), (plan.LowTemperatureK, plan.HighTemperatureK));
        Assert.Equal(0.002 * Ar.TimeFs, plan.TimeStepFs);
        Assert.Equal(new ThermostatConditions(0.50 * Ar.TemperatureK, 0.5 * Ar.TimeFs), plan.Thermostat(high: true));
        Assert.Equal(new BarostatConditions(0.10 * Ar.PressureEvPerA3, 2 * Ar.TimeFs, 0.02 / Ar.PressureEvPerA3), plan.Barostat);
        Assert.Equal((0.3 * Ar.SigmaA, 0.15 * Ar.SigmaA), (plan.SkinA, plan.MaxDriftA));
        var run = new MdRunCore(plan);
        var direct = DirectM4d();
        Assert.Equal(0.3023354926868107, run.Current.TemperatureK / Ar.TemperatureK, 1e-14);
        AssertSame(Snapshot(direct), Snapshot(run));
        for (var k = 0; k < 300; k++)
        {
            Assert.True(run.TryStep(), run.LastFailure?.Message);
            Assert.True(direct.TryAdvance(out var failure), failure?.Message);
        }
        AssertSame(Snapshot(direct), Snapshot(run));
        Assert.Equal(new RunProgress(300, direct.TimeFs, HeatingPhase.LowEquilibration, RunSegment.LowEquilibration, 0, 10_000, null, null), run.Progress);
    }

    /// <summary>条件の検査はコンストラクタ (積分器を作る前)。歩数の合計のあふれは OverflowException</summary>
    [Fact]
    public void PlanRejectsInvalidValues()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new StandardHeatingPlan(cellsPerEdge: 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new StandardHeatingPlan(lowTemperature: 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new StandardHeatingPlan(highTemperature: double.NaN));
        Assert.Throws<ArgumentOutOfRangeException>(() => new StandardHeatingPlan(pressure: double.PositiveInfinity));
        Assert.Throws<ArgumentOutOfRangeException>(() => new StandardHeatingPlan(timeStep: -0.002));
        Assert.Throws<ArgumentOutOfRangeException>(() => new StandardHeatingPlan(stopDistanceInSigma: 2.5));
        Assert.Throws<ArgumentOutOfRangeException>(() => new StandardHeatingPlan(stopDistanceInSigma: 1e-7));
        Assert.Throws<ArgumentOutOfRangeException>(() => new StandardHeatingPlan(maxDriftInSigma: 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new StandardHeatingPlan(statisticsSteps: 0));
        Assert.Throws<OverflowException>(() => new StandardHeatingPlan(equilibrationSteps: long.MaxValue / 2, statisticsSteps: 1));
        Assert.Equal(new StandardHeatingPlan(), new StandardHeatingPlan() with { });
        Assert.Equal(-0.05, new StandardHeatingPlan(pressure: -0.05).Pressure); // 引張も受ける
    }

    /// <summary>各歩はちょうど一つの区間に属し、欠落・重複が無い。区間の最後の歩 (7・20・27・40) は元の区間に属し、区間内の番号は Step − b (1 から)。
    /// 境目ごとの理由は SegmentBoundary → AwaitingHeating → (Heat) → SegmentBoundary → Completed</summary>
    [Fact]
    public void EveryCompletedStepBelongsToOneSegment()
    {
        var (run, seen) = Recorded(Small);
        var reasons = new List<(long, AdvanceStopReason, long, HeatingPhase)>();
        while (run.Phase != HeatingPhase.Completed)
        {
            var r = run.AdvanceUntilBoundary(1000);
            Assert.NotEqual(AdvanceStopReason.Faulted, r.Reason); // I27-D D129: 回帰で止まったら 0 歩を足し続けない
            reasons.Add((r.AdvancedSteps, r.Reason, r.Step, r.Phase));
            if (r.Reason == AdvanceStopReason.AwaitingHeating) run.Heat();
        }
        Assert.Equal(new (long, AdvanceStopReason, long, HeatingPhase)[]
        {
            (7, AdvanceStopReason.SegmentBoundary, 7, HeatingPhase.LowStatistics),
            (13, AdvanceStopReason.AwaitingHeating, 20, HeatingPhase.AwaitingHeating),
            (7, AdvanceStopReason.SegmentBoundary, 27, HeatingPhase.HighStatistics),
            (13, AdvanceStopReason.Completed, 40, HeatingPhase.Completed),
        }, reasons);
        Assert.Equal(Enumerable.Range(1, 40).Select(k => (long)k), seen.Select(s => s.Step));
        foreach (var s in seen)
        {
            var (segment, b, e) = s.Step switch
            {
                <= 7 => (RunSegment.LowEquilibration, 0L, 7L),
                <= 20 => (RunSegment.LowStatistics, 7L, 20L),
                <= 27 => (RunSegment.HighEquilibration, 20L, 27L),
                _ => (RunSegment.HighStatistics, 27L, 40L),
            };
            Assert.Equal(new Seen(s.Step, segment, b, e, s.Step - b, s.Step == e, segment is RunSegment.LowStatistics or RunSegment.HighStatistics), s);
        }
        Assert.Equal((20L, 21L), (run.HeatRequestedAtStep, run.HeatAppliedAtStep));
        Assert.Equal(new RunProgress(40, run.Current.TimeFs, HeatingPhase.Completed, RunSegment.HighStatistics, 27, 40, 20, 21), run.Progress);
        Assert.Equal(40L, run.LastObservedStep);
    }

    /// <summary>Heat は要求だけ (完成状態の熱浴は低温のまま、HeatingPending)。高温の目標で最初の歩が成功して確定 (要求の歩 20、確定の歩 21)。
    /// Pending の間の二度目の Heat と Extend、待ち以外の Heat は InvalidOperationException</summary>
    [Fact]
    public void HeatingIsRequestedThenCommitted()
    {
        var plan = Small;
        var run = new MdRunCore(plan);
        Assert.Throws<InvalidOperationException>(run.Heat);
        Assert.Equal(AdvanceStopReason.SegmentBoundary, run.AdvanceUntilBoundary(100).Reason);
        Assert.Equal(AdvanceStopReason.AwaitingHeating, run.AdvanceUntilBoundary(100).Reason);
        Assert.Throws<InvalidOperationException>(() => run.TryStep());
        run.Heat();
        Assert.Equal(HeatingPhase.HeatingPending, run.Phase);
        Assert.Equal((20L, (long?)null), (run.HeatRequestedAtStep, run.HeatAppliedAtStep));
        Assert.Equal(plan.Thermostat(high: false), run.Current.Thermostat);
        Assert.Equal(new RunProgress(20, run.Current.TimeFs, HeatingPhase.HeatingPending, RunSegment.HighEquilibration, 20, 27, 20, null), run.Progress);
        Assert.Throws<InvalidOperationException>(run.Heat);
        Assert.Throws<InvalidOperationException>(run.Extend);
        Assert.True(run.TryStep());
        Assert.Equal((HeatingPhase.HighEquilibration, 20L, (long?)21), (run.Phase, run.HeatRequestedAtStep, run.HeatAppliedAtStep));
        Assert.Equal(plan.Thermostat(high: true), run.Current.Thermostat);
        Assert.Throws<InvalidOperationException>(run.Heat);
        Assert.Throws<InvalidOperationException>(run.Extend);
    }

    /// <summary>加熱の最初の歩 (21) の積分が失敗すれば、TryStep は false で Faulted。完成状態は 20 のまま、熱浴は低温で確定したまま (要求だけ残る)、確定の歩は null、
    /// 観測者は 21 を見ない。その後の TryStep・Heat・Extend は InvalidOperationException、AdvanceUntilBoundary は 0 歩で Faulted</summary>
    [Fact]
    public void FailedHeatingDoesNotOpenHighInterval()
    {
        FailingProvider? failing = null;
        var plan = Small;
        var (run, seen) = Recorded(plan, lj => failing = new FailingProvider(lj));
        Assert.Equal(AdvanceStopReason.SegmentBoundary, run.AdvanceUntilBoundary(100).Reason);
        Assert.Equal(AdvanceStopReason.AwaitingHeating, run.AdvanceUntilBoundary(100).Reason);
        run.Heat();
        failing!.FailAt = failing.Calls; // 次の評価 = 21 歩目
        Assert.False(run.TryStep());
        Assert.Equal(HeatingPhase.Faulted, run.Phase);
        Assert.Equal((StepStage.Forces, StepFailureKind.ForceEvaluation, 21L), (run.LastFailure!.Stage, run.LastFailure.Kind, run.LastFailure.AttemptedStep));
        Assert.Equal(new RunFault(RunFaultKind.Integration, 21, run.LastFailure, null), run.Fault);
        Assert.Equal((20L, 20L, (long?)null), (run.Step, run.HeatRequestedAtStep!.Value, run.HeatAppliedAtStep));
        Assert.Equal(plan.Thermostat(high: false), run.Current.Thermostat);
        Assert.Equal(20L, seen[^1].Step);
        Assert.Equal((RunSegment.HighEquilibration, 0L), (run.Progress.Segment, run.Progress.StepInSegment)); // 区間は要求で決まるが、標本は無い
        Assert.Throws<InvalidOperationException>(() => run.TryStep());
        Assert.Throws<InvalidOperationException>(run.Heat);
        Assert.Throws<InvalidOperationException>(run.Extend);
        Assert.Equal(new AdvanceResult(0, AdvanceStopReason.Faulted, 20, HeatingPhase.Faulted), run.AdvanceUntilBoundary(100));
        Assert.Equal(20L, run.Step);
    }

    /// <summary>延長は同じ統計の区間を続ける。統計の途中 (歩 10) で延ばしても、待ち (歩 20) から延ばしても、各歩の区間・b・番号と終わりの状態・乱数は同じ
    /// (低温の統計は (7, 31]、加熱の要求は 31、高温は (31, 38]・(38, 51])。完了 (51) からの延長は高温の統計 (38, 62] に戻る。
    /// 平衡化の間と、加熱を要求して確定を待つ間 (HeatingPending) の延長は拒む (AwaitingHeating からの延長は許す)</summary>
    [Fact]
    public void ExtendKeepsTheOriginalSegment()
    {
        (MdRunCore, List<Seen>) Extended(long at)
        {
            var (run, seen) = Recorded(Small);
            Assert.Throws<InvalidOperationException>(run.Extend); // 平衡化
            while (run.Step < at) Assert.True(run.TryStep());
            run.Extend();
            Assert.Equal((HeatingPhase.LowStatistics, 7L, 31L), (run.Phase, run.Progress.SegmentBaseStep, run.Progress.SegmentEndStep));
            RunToCompletion(run);
            Assert.Equal((31L, 32L, 51L), (run.HeatRequestedAtStep!.Value, run.HeatAppliedAtStep!.Value, run.Step));
            run.Extend();
            Assert.Equal(new RunProgress(51, run.Current.TimeFs, HeatingPhase.HighStatistics, RunSegment.HighStatistics, 38, 62, 31, 32), run.Progress);
            Assert.Equal(new AdvanceResult(11, AdvanceStopReason.Completed, 62, HeatingPhase.Completed), run.AdvanceUntilBoundary(100));
            return (run, seen);
        }
        var (middle, seenMiddle) = Extended(10);
        var (waiting, seenWaiting) = Extended(20);
        AssertSame(Snapshot(middle), Snapshot(waiting));
        Assert.Equal(seenMiddle.Select(s => (s.Step, s.Segment, s.Base, s.InSegment)), seenWaiting.Select(s => (s.Step, s.Segment, s.Base, s.InSegment)));
        Assert.Equal(Enumerable.Range(1, 62).Select(k => (long)k), seenWaiting.Select(s => s.Step));
        Assert.True(seenWaiting[19].IsEnd && !seenMiddle[19].IsEnd); // 20 歩目は、延ばす前に渡した区間では最後の歩だった (渡した観測は書き換えない)
        Assert.Equal((RunSegment.LowStatistics, 31L), (seenWaiting[30].Segment, seenWaiting[30].End));
    }

    /// <summary>観測者の中からの TryStep・Heat・Extend・AdvanceUntilBoundary は InvalidOperationException (読むのは許す)。観測者が捕まえれば実行は続く</summary>
    [Fact]
    public void ObserverCannotReenterRun()
    {
        MdRunCore? run = null;
        var rejected = 0;
        void Try(Action action)
        {
            try { action(); }
            catch (InvalidOperationException) { rejected++; }
        }
        run = new MdRunCore(Small, new Observer((in CompletedStepView v) =>
        {
            Assert.Equal(v.Step, run!.Progress.Step);
            Assert.Equal(v.Step, run.Current.Step);
            if (v.Step != 3) return;
            Try(() => run.TryStep());
            Try(run.Heat);
            Try(run.Extend);
            Try(() => run.AdvanceUntilBoundary(1));
        }));
        Assert.Equal(new AdvanceResult(7, AdvanceStopReason.SegmentBoundary, 7, HeatingPhase.LowStatistics), run.AdvanceUntilBoundary(100));
        Assert.Equal(4, rejected);
        Assert.Equal(7L, run.LastObservedStep);
    }

    /// <summary>観測者の例外 (歩 5): 例外はそのまま出て、歩 5 は確定したまま Faulted (Fault は Observer・歩 5、LastFailure は無い)、最後に観測を終えた歩は 4。
    /// 同じ歩を積分し直さない (力場の評価は初期 + 5 回)。その後の操作は InvalidOperationException</summary>
    [Fact]
    public void ObserverFailureKeepsCommittedStep()
    {
        FailingProvider? counter = null;
        var thrown = new InvalidDataException("observer failed");
        var run = new MdRunCore(Small, new Observer((in CompletedStepView v) => { if (v.Step == 5) throw thrown; }), lj => counter = new FailingProvider(lj));
        var e = Assert.Throws<InvalidDataException>(() => run.AdvanceUntilBoundary(100));
        Assert.Same(thrown, e);
        Assert.Equal((HeatingPhase.Faulted, 5L, (long?)4), (run.Phase, run.Step, run.LastObservedStep));
        Assert.Equal(new RunFault(RunFaultKind.Observer, 5, null, thrown), run.Fault);
        Assert.Null(run.LastFailure);
        Assert.Equal(6L, counter!.Calls);
        Assert.Throws<InvalidOperationException>(() => run.TryStep());
        Assert.Equal((5L, 6L), (run.Step, counter.Calls));
    }

    /// <summary>261217Cl 追加 (I28-D D147・I28-P P142): 区間の最後の歩 (平衡化の 7) の観測者が Progress を読むと、まだ平衡化の区間の 7 番目
    /// (区間の切り替えは観測の後)。そこで例外を投げると Faulted で、Progress も平衡化の 7 番目のまま (切り替えを観測者より先にすると統計の 0 番目になる)</summary>
    [Fact]
    public void ObserverFailureAtSegmentBoundary()
    {
        MdRunCore? run = null;
        RunProgress seen = default;
        var thrown = new InvalidDataException("boundary");
        run = new MdRunCore(Small, new Observer((in CompletedStepView v) => { if (v.Step == 7) { seen = run!.Progress; throw thrown; } }));
        Assert.Same(thrown, Assert.Throws<InvalidDataException>(() => run.AdvanceUntilBoundary(100)));
        Assert.Equal((RunSegment.LowEquilibration, 7L), (seen.Segment, seen.StepInSegment));
        Assert.Equal((HeatingPhase.Faulted, 7L, (long?)6), (run.Phase, run.Step, run.LastObservedStep));
        Assert.Equal((RunSegment.LowEquilibration, 7L), (run.Progress.Segment, run.Progress.StepInSegment));
    }

    /// <summary>予算の最後が区間の最後と重なれば境目を返す。予算 0 は 0 歩、負は ArgumentOutOfRangeException、待ちでは 0 歩で AwaitingHeating</summary>
    [Fact]
    public void StepBudgetEndsAtBoundary()
    {
        var run = new MdRunCore(Small);
        Assert.Throws<ArgumentOutOfRangeException>(() => run.AdvanceUntilBoundary(-1));
        Assert.Equal(new AdvanceResult(0, AdvanceStopReason.StepLimit, 0, HeatingPhase.LowEquilibration), run.AdvanceUntilBoundary(0));
        Assert.Equal(new AdvanceResult(5, AdvanceStopReason.StepLimit, 5, HeatingPhase.LowEquilibration), run.AdvanceUntilBoundary(5));
        Assert.Equal(new AdvanceResult(2, AdvanceStopReason.SegmentBoundary, 7, HeatingPhase.LowStatistics), run.AdvanceUntilBoundary(2));
        Assert.Equal(new AdvanceResult(13, AdvanceStopReason.AwaitingHeating, 20, HeatingPhase.AwaitingHeating), run.AdvanceUntilBoundary(13));
        Assert.Equal(new AdvanceResult(0, AdvanceStopReason.AwaitingHeating, 20, HeatingPhase.AwaitingHeating), run.AdvanceUntilBoundary(5));
        run.Heat();
        Assert.Equal(new AdvanceResult(7, AdvanceStopReason.SegmentBoundary, 27, HeatingPhase.HighStatistics), run.AdvanceUntilBoundary(7));
        Assert.Equal(new AdvanceResult(13, AdvanceStopReason.Completed, 40, HeatingPhase.Completed), run.AdvanceUntilBoundary(long.MaxValue));
        Assert.Equal(new AdvanceResult(0, AdvanceStopReason.Completed, 40, HeatingPhase.Completed), run.AdvanceUntilBoundary(1));
        Assert.Throws<InvalidOperationException>(() => run.TryStep());
    }

    /// <summary>刻み方 (1 歩ずつ・3 歩ずつ・境目ごと) で、各歩の観測と終わりの状態・乱数が同じ</summary>
    [Fact]
    public void ChunkingDoesNotChangeTheTrajectory()
    {
        var (single, seenSingle) = Recorded(Small);
        while (single.Phase != HeatingPhase.Completed)
        {
            if (single.Phase == HeatingPhase.AwaitingHeating) single.Heat();
            else Assert.True(single.TryStep());
        }
        var (three, seenThree) = Recorded(Small);
        RunToCompletion(three, 3);
        var (whole, seenWhole) = Recorded(Small);
        RunToCompletion(whole);
        AssertSame(Snapshot(single), Snapshot(three));
        AssertSame(Snapshot(single), Snapshot(whole));
        Assert.Equal(seenSingle, seenThree);
        Assert.Equal(seenSingle, seenWhole);
    }

    /// <summary>同じ条件の二つの実行を交互に進めても、一つだけ進めたものと同じ (積分器・近接リスト・乱数を共有しない)</summary>
    [Fact]
    public void TwoRunsDoNotShareState()
    {
        var plan = Small;
        var (a, b, alone) = (new MdRunCore(plan), new MdRunCore(plan), new MdRunCore(plan));
        foreach (var run in new[] { a, b })
            Assert.Equal(new AdvanceResult(0, AdvanceStopReason.StepLimit, 0, HeatingPhase.LowEquilibration), run.AdvanceUntilBoundary(0));
        for (var k = 0; k < 25; k++)
            foreach (var run in new[] { a, b })
            {
                if (run.Phase == HeatingPhase.AwaitingHeating) run.Heat();
                Assert.True(run.TryStep());
            }
        while (alone.Step < 25)
        {
            if (alone.Phase == HeatingPhase.AwaitingHeating) alone.Heat();
            Assert.True(alone.TryStep());
        }
        AssertSame(Snapshot(alone), Snapshot(a));
        AssertSame(Snapshot(alone), Snapshot(b));
    }

    /// <summary>261217Cl 追加 (I27-D D124・P124): Current の区間は最後に確定した歩が確定したときの所属。区間の最後の歩 (7・20) の後も、観測者に渡したものと同じ
    /// (Progress は次に進める区間)。Heat の後と、加熱の最初の歩の失敗の後も、完成した歩は低温の統計の 13/13 で熱浴は低温。歩 0 は初期状態で統計に入らない</summary>
    [Fact]
    public void CurrentKeepsCompletedSegment()
    {
        FailingProvider? failing = null;
        var plan = Small;
        var (run, seen) = Recorded(plan, lj => failing = new FailingProvider(lj));
        Seen Now()
        {
            var v = run.Current;
            return new Seen(v.Step, v.Segment, v.SegmentBaseStep, v.SegmentEndStep, v.StepInSegment, v.IsSegmentEnd, v.IsStatistics);
        }
        var initial = run.Current;
        Assert.True(initial.IsInitialState);
        Assert.Equal(new Seen(0, RunSegment.LowEquilibration, 0, 7, 0, false, false), Now());
        while (run.Phase != HeatingPhase.AwaitingHeating)
        {
            Assert.True(run.TryStep());
            Assert.Equal(seen[^1], Now());
            Assert.False(run.Current.IsInitialState);
        }
        Assert.Equal(new Seen(7, RunSegment.LowEquilibration, 0, 7, 7, true, false), seen[6]);
        Assert.Equal((RunSegment.LowStatistics, 7L), (run.Progress.Segment, run.Progress.SegmentBaseStep));
        run.Heat();
        Assert.Equal(new Seen(20, RunSegment.LowStatistics, 7, 20, 13, true, true), Now());
        Assert.Equal(RunSegment.HighEquilibration, run.Progress.Segment);
        failing!.FailAt = failing.Calls;
        Assert.False(run.TryStep());
        Assert.Equal(new Seen(20, RunSegment.LowStatistics, 7, 20, 13, true, true), Now());
        Assert.Equal(plan.Thermostat(high: false), run.Current.Thermostat);
    }

    /// <summary>261217Cl 追加 (I27-D D127・P124): view は作ったときの歩の間だけ読める。保持したまま次の歩を進めて読めば InvalidOperationException (区間は古いまま状態だけが進んだ値を返していた)</summary>
    [Fact]
    public void StaleViewIsRejected()
    {
        var run = new MdRunCore(Small);
        var view = run.Current;
        Assert.Equal(0L, view.Step);
        Assert.True(run.TryStep());
        var rejected = 0;
        try { _ = view.Step; } catch (InvalidOperationException) { rejected++; }
        try { _ = view.TemperatureK; } catch (InvalidOperationException) { rejected++; }
        try { _ = view.X.Length; } catch (InvalidOperationException) { rejected++; }
        try { _ = view.Segment; } catch (InvalidOperationException) { rejected++; } // 261217Cl 追加 (I28-P P142): 区間の値も
        try { _ = view.SegmentEndStep; } catch (InvalidOperationException) { rejected++; }
        // 変更前: Assert.Equal(3, rejected);
        Assert.Equal(5, rejected);
        Assert.Equal(1L, run.Current.Step);
    }

    /// <summary>261217Cl 追加 (I27-D D126): 加熱の最初の歩で積分器が想定外の例外を投げたら、例外はそのまま出て Faulted (IntegrationException・歩 21)。
    /// 完成状態・観測は 20 のまま、確定の歩は null。次の TryStep は進まない (以前は Faulted にならず 21 へ進めた)</summary>
    [Fact]
    public void IntegrationExceptionFaultsRun()
    {
        FailingProvider? failing = null;
        var thrown = new InvalidOperationException("injected");
        var (run, seen) = Recorded(Small, lj => failing = new FailingProvider(lj) { Exception = () => thrown });
        Assert.Equal(AdvanceStopReason.SegmentBoundary, run.AdvanceUntilBoundary(100).Reason);
        Assert.Equal(AdvanceStopReason.AwaitingHeating, run.AdvanceUntilBoundary(100).Reason);
        run.Heat();
        failing!.FailAt = failing.Calls;
        Assert.Same(thrown, Assert.Throws<InvalidOperationException>(() => run.TryStep()));
        Assert.Equal(new RunFault(RunFaultKind.IntegrationException, 21, null, thrown), run.Fault);
        Assert.Equal((HeatingPhase.Faulted, 20L, (long?)20, (long?)null), (run.Phase, run.Step, run.LastObservedStep, run.HeatAppliedAtStep));
        Assert.Null(run.LastFailure);
        Assert.NotSame(thrown, Assert.Throws<InvalidOperationException>(() => run.TryStep()));
        Assert.Equal((20L, 20L), (run.Step, seen[^1].Step));
    }

    /// <summary>261217Cl 追加 (I27-P P127): 加熱の最初の歩 (21) の観測者の例外。歩 21 は確定し、加熱も確定 (21)、最後に観測を終えた歩は 20、Faulted</summary>
    [Fact]
    public void ObserverFailureOnFirstHeatedStepKeepsTheHeating()
    {
        var plan = Small;
        var run = new MdRunCore(plan, new Observer((in CompletedStepView v) => { if (v.Step == 21) throw new InvalidDataException("observer"); }));
        Assert.Equal(AdvanceStopReason.SegmentBoundary, run.AdvanceUntilBoundary(100).Reason);
        Assert.Equal(AdvanceStopReason.AwaitingHeating, run.AdvanceUntilBoundary(100).Reason);
        run.Heat();
        Assert.Throws<InvalidDataException>(() => run.TryStep());
        Assert.Equal((HeatingPhase.Faulted, 21L, (long?)21, (long?)20), (run.Phase, run.Step, run.HeatAppliedAtStep, run.LastObservedStep));
        Assert.Equal(plan.Thermostat(high: true), run.Current.Thermostat);
        Assert.Equal(RunFaultKind.Observer, run.Fault!.Kind);
    }

    /// <summary>261217Cl 追加 (I27-D D125・P123・P128): 換算値は正で有限でも、物理単位にすると表せない条件はコンストラクタで拒む
    /// (高温 double.MaxValue は Heat で初めて、移動の上限 double.MaxValue は +∞ になって守りが外れていた)。カットオフは σ より大きく、高温は低温より高く、半歩は正規数</summary>
    [Fact]
    public void PlanRejectsUnrepresentablePhysicalValues()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new StandardHeatingPlan(highTemperature: double.MaxValue));
        Assert.Throws<ArgumentOutOfRangeException>(() => new StandardHeatingPlan(maxDriftInSigma: double.MaxValue));
        Assert.Throws<ArgumentOutOfRangeException>(() => new StandardHeatingPlan(lowTemperature: 0.30, highTemperature: 1e307));
        Assert.Throws<ArgumentOutOfRangeException>(() => new StandardHeatingPlan(cutoffInSigma: 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new StandardHeatingPlan(highTemperature: 0.25));
        Assert.Throws<ArgumentOutOfRangeException>(() => new StandardHeatingPlan(highTemperature: 0.30));
        Assert.Throws<ArgumentOutOfRangeException>(() => new StandardHeatingPlan(timeStep: 1e-320));
        Assert.Throws<ArgumentOutOfRangeException>(() => new StandardHeatingPlan(latticeConstantInSigma: double.MaxValue));
        Assert.Throws<ArgumentOutOfRangeException>(() => new StandardHeatingPlan(compressibility: double.MaxValue));
    }

    /// <summary>261217Cl 追加 (I27-D D128・P125): 低温の延長は、後に続く高温の 2 区間の歩数も long に収まるときだけ。あふれれば OverflowException で、段階と区間は変えない</summary>
    [Fact]
    public void LowExtensionReservesTheHighSegments()
    {
        var run = new MdRunCore(new StandardHeatingPlan(cellsPerEdge: 4, equilibrationSteps: 1, statisticsSteps: 1, extensionSteps: long.MaxValue - 2));
        Assert.Equal(AdvanceStopReason.SegmentBoundary, run.AdvanceUntilBoundary(10).Reason);
        Assert.Equal(AdvanceStopReason.AwaitingHeating, run.AdvanceUntilBoundary(10).Reason);
        var before = run.Progress;
        Assert.Throws<OverflowException>(run.Extend);
        Assert.Equal(before, run.Progress);
        run.Heat();
        Assert.True(run.TryStep());
    }

    /// <summary>LongRunning: 標準の条件の全 100,000 歩 (低温 50,000 → 加熱 → 高温 50,000) が、M4d の直接の実行 (50,000 歩で熱浴の目標を変える) と状態・乱数まで同じ。
    /// 261217Cl 追加 (I27-D D129): 途中の 10,000・50,000・50,001・60,000 歩でも照合する (取り違えの場所を絞る)</summary>
    [Fact]
    [Trait("Category", "LongRunning")]
    public void StandardHeatingMatchesDirectStepper()
    {
        long[] checkpoints = [10_000, 50_000, 50_001, 60_000];
        var taken = new Dictionary<long, (double[] State, RandomStreamState Thermostat, RandomStreamState Barostat)>();
        var run = new MdRunCore(new StandardHeatingPlan(), new Observer((in CompletedStepView v) => { if (checkpoints.Contains(v.Step)) taken[v.Step] = Snapshot(v); }));
        RunToCompletion(run);
        var direct = DirectM4d();
        for (var k = 0; k < 100_000; k++)
        {
            if (k == 50_000) direct.SetThermostat(new ThermostatConditions(0.50 * Ar.TemperatureK, 0.5 * Ar.TimeFs));
            Assert.True(direct.TryAdvance(out var failure), failure?.Message);
            if (checkpoints.Contains(direct.Step)) AssertSame(Snapshot(direct), taken[direct.Step]);
        }
        AssertSame(Snapshot(direct), Snapshot(run));
        Assert.Equal((50_000L, 50_001L, 100_000L), (run.HeatRequestedAtStep!.Value, run.HeatAppliedAtStep!.Value, run.Step));
    }
}
