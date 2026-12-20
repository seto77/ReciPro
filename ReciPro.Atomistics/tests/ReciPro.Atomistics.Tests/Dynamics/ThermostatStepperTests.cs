using ReciPro.Atomistics.Dynamics;
using ReciPro.Atomistics.Forces;
using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Neighbors;
using ReciPro.Atomistics.Numerics;
using ReciPro.Atomistics.Tests.Fixtures;

namespace ReciPro.Atomistics.Tests.Dynamics;

/// <summary>261216Cl 追加 (M3): 積分器の熱浴 (段 2・10)。乱数の写しと確定、条件の変更、既知の乱数での 1 歩、自由度、有効エネルギー、カノニカル分布</summary>
public class ThermostatStepperTests(Xunit.Abstractions.ITestOutputHelper output)
{
    static readonly LennardJonesScale ArScale = LennardJonesScale.Argon;
    static readonly LennardJonesTS Ar = new(ArScale);
    static readonly double Dt = 0.002 * ArScale.TimeFs;
    const double AWarm = 5.36259;

    /// <summary>FCC nc³ の Ar を、系列 0 の初期速度 (T*・重心を引き、温度をちょうど合わせる) で始める</summary>
    static EnsembleStepper ArFcc(int nc, double temperatureReduced, ulong seed, ThermostatConditions? thermostat, IForceProvider? forces = null, bool verlet = true)
    {
        var lattice = FccLattice.Build(AWarm, nc, nc, nc);
        var n = lattice.PositionsA.Length;
        var masses = Enumerable.Repeat(ArScale.MassU, n).ToArray();
        var v = new Vec3d[n];
        var random = RandomStream.Create(seed, RandomStreams.InitialVelocity);
        InitialVelocities.Generate(v, masses, temperatureReduced * ArScale.TemperatureK, ref random, exactTemperature: true);
        return new EnsembleStepper(forces ?? Ar, lattice.Cell, lattice.PositionsA, v, masses, Dt, verlet ? new VerletList(Ar.CutoffA, 0.3 * ArScale.SigmaA) : null,
            thermostat: thermostat, randomSeed: seed);
    }

    static ThermostatConditions Target(double temperatureReduced, double tauFs = 500) => new(temperatureReduced * ArScale.TemperatureK, tauFs);

    static void Advance(EnsembleStepper s, int steps)
    {
        for (var k = 0; k < steps; k++)
            Assert.True(s.TryAdvance(out var failure), failure?.Message);
    }

    static double[] State(EnsembleStepper s) => [.. s.X, .. s.Y, .. s.Z, .. s.Vx, .. s.Vy, .. s.Vz, s.KineticEv, s.PotentialEv, s.ThermostatWorkEv];

    /// <summary>自由粒子 (力 0) で 1 歩: 段 2 は K₀ → K′(R₁, S₁)、段 9 は速度が変わらず K_b = Kₐ、段 10 は K_b → K′(R₂, S₂)。
    /// 乱数は熱浴の系列から試験の側で別に引き、K̄ = f·k_B·T₀/2 (f = 3N − 3 = 21) と c = exp(−(Δt/2)/τ) も試験の側で求める</summary>
    [Fact]
    public void OneStepFollowsTheCsvrFormula()
    {
        const int n = 8;
        const ulong seed = 31;
        var lattice = FccLattice.Build(AWarm, 1, 1, 2);
        var masses = Enumerable.Repeat(ArScale.MassU, n).ToArray();
        var v = new Vec3d[n];
        var initial = RandomStream.Create(seed, RandomStreams.InitialVelocity);
        InitialVelocities.Generate(v, masses, 120, ref initial);
        var conditions = new ThermostatConditions(300, 100);
        const double dt = 2;
        var s = new EnsembleStepper(new FreeParticles(), lattice.Cell, lattice.PositionsA, v, masses, dt, thermostat: conditions, randomSeed: seed);
        Assert.Equal(21, s.DegreesOfFreedom);
        var k0 = s.KineticEv;
        var kbar = 21 * PhysicalConstants.BoltzmannEvPerK * 300 / 2;
        var c = Math.Exp(-1.0 / 100);
        var oneMinusC = 1 - c; // h/τ = 0.01 では引き算でも 14 桁ほど残る
        var random = RandomStream.Create(seed, RandomStreams.Thermostat);
        Assert.Equal(random.State, s.ThermostatRandomState);
        var (r1, s1) = (random.NextNormal(), random.NextChiSquared(20));
        var (r2, s2) = (random.NextNormal(), random.NextChiSquared(20));
        var ka = CsvrThermostat.ScaledKinetic(k0, kbar, 21, c, oneMinusC, r1, s1);
        var k1 = CsvrThermostat.ScaledKinetic(ka, kbar, 21, c, oneMinusC, r2, s2);

        Assert.True(s.TryAdvance(out var failure), failure?.Message);
        var info = s.LastThermostatStep!.Value;
        Near.Relative(k0, info.KineticBeforeFirstEv, 0, "Kₙ");
        Near.Relative(ka, info.KineticAfterFirstEv, 1e-13, "Kₐ");
        Near.Relative(ka, info.KineticBeforeSecondEv, 1e-13, "K_b");
        Near.Relative(k1, s.KineticEv, 1e-13, "Kⁿ⁺¹");
        Assert.Equal(s.KineticEv, info.KineticAfterSecondEv);
        Near.Relative(Math.Sqrt(ka / k0), info.FirstScale, 1e-13, "α₁");
        Near.Relative(Math.Sqrt(k1 / ka), info.SecondScale, 1e-13, "α₂");
        Near.Absolute(k1 - k0, s.ThermostatWorkEv, 1e-13 * k0, "熱浴の累計");
        Near.Relative(s.PotentialEv + k0, s.EffectiveEnergyEv, 1e-13, "有効エネルギー");
        Assert.Equal(random.State, s.ThermostatRandomState); // 1 歩で 2 回の (R, S)。予備の正規乱数も含めて
        // 速度は一様な倍率なので向きが保たれ、全運動量 0 も保たれる
        var alpha = Math.Sqrt(k1 / k0);
        for (var i = 0; i < n; i++) Near.Relative(alpha * v[i].X, s.Vx[i], 1e-13, $"vx[{i}]");
    }

    /// <summary>熱浴が無いと乱数を消費せず、熱浴の累計は 0、有効エネルギーは E</summary>
    [Fact]
    public void NveConsumesNoRandom()
    {
        var s = ArFcc(4, 0.3, 5, null);
        var before = s.ThermostatRandomState;
        Advance(s, 50);
        Assert.Equal(before, s.ThermostatRandomState);
        Assert.Equal(0.0, s.ThermostatWorkEv);
        Assert.Equal(s.TotalEnergyEv, s.EffectiveEnergyEv);
        Assert.Null(s.LastThermostatStep);
        Assert.Null(s.Thermostat);
    }

    /// <summary>同じ seed なら同じ軌跡 (乱数の状態も)、seed を変えると別の軌跡</summary>
    [Fact]
    public void SameSeedReproduces()
    {
        var a = ArFcc(4, 0.3, 11, Target(0.3, 200));
        var b = ArFcc(4, 0.3, 11, Target(0.3, 200));
        Advance(a, 200);
        Advance(b, 200);
        Assert.Equal(State(a), State(b));
        Assert.Equal(a.ThermostatRandomState, b.ThermostatRandomState);
        var d = ArFcc(4, 0.3, 11, Target(0.3, 200));
        var e = new EnsembleStepper(Ar, FccLattice.Build(AWarm, 4, 4, 4).Cell, Continuous(d), Velocities(d), Enumerable.Repeat(ArScale.MassU, 256).ToArray(), Dt,
            new VerletList(Ar.CutoffA, 0.3 * ArScale.SigmaA), thermostat: Target(0.3, 200), randomSeed: 12);
        Advance(d, 20);
        Advance(e, 20);
        Assert.NotEqual(d.Vx[0], e.Vx[0]); // 同じ初期状態でも熱浴の seed が違えば別の軌跡
    }

    static Vec3d[] Continuous(EnsembleStepper s) => Enumerable.Range(0, s.AtomCount).Select(i => new Vec3d(s.X[i], s.Y[i], s.Z[i]) + s.Cell.H * new Vec3d(s.ImageX[i], s.ImageY[i], s.ImageZ[i])).ToArray();
    static Vec3d[] Velocities(EnsembleStepper s) => Enumerable.Range(0, s.AtomCount).Select(i => new Vec3d(s.Vx[i], s.Vy[i], s.Vz[i])).ToArray();

    /// <summary>段 8 で失敗した歩: 完成状態・乱数・熱浴の累計は n のまま。やり直すと失敗しなかった積分器と同じ軌跡 (乱数も巻き戻っている)</summary>
    [Fact]
    public void FailedStepRollsBackTheRandomStream()
    {
        var reference = ArFcc(4, 0.4, 21, Target(0.3, 300));
        Advance(reference, 60);
        var failing = new FailingProvider(Ar);
        var s = ArFcc(4, 0.4, 21, Target(0.3, 300), failing);
        Advance(s, 25);
        var (state, random, work) = (State(s), s.ThermostatRandomState, s.ThermostatWorkEv);
        failing.FailAt = failing.Calls;
        Assert.False(s.TryAdvance(out var failure));
        Assert.Equal(StepStage.Forces, failure.Stage);
        Assert.Equal(state, State(s));
        Assert.Equal(random, s.ThermostatRandomState);
        Assert.Equal(work, s.ThermostatWorkEv);
        Assert.Equal(25, s.Step);
        Advance(s, 35);
        Assert.Equal(State(reference), State(s));
        Assert.Equal(reference.ThermostatRandomState, s.ThermostatRandomState);
    }

    /// <summary>条件の変更は次の歩の段 1 で試行に写し、段 12 で確定する。失敗した歩では要求のまま残り、次の成功で確定する</summary>
    [Fact]
    public void ConditionChangeCommitsWithTheStep()
    {
        var first = Target(0.3, 300);
        var failing = new FailingProvider(Ar);
        var s = ArFcc(4, 0.3, 41, first, failing);
        Assert.Same(first, s.Thermostat);
        Advance(s, 5);
        var second = Target(0.5, 300);
        s.SetThermostat(second);
        Assert.Same(first, s.Thermostat);
        Assert.Same(second, s.RequestedThermostat);
        failing.FailAt = failing.Calls;
        Assert.False(s.TryAdvance(out _));
        Assert.Same(first, s.Thermostat);
        Assert.Same(second, s.RequestedThermostat);
        Advance(s, 1);
        Assert.Same(second, s.Thermostat);

        // 熱浴を止めると乱数を消費しない (NVT で平衡化してから NVE)
        s.SetThermostat(null);
        Advance(s, 1);
        Assert.Null(s.Thermostat);
        var (random, work) = (s.ThermostatRandomState, s.ThermostatWorkEv);
        Advance(s, 20);
        Assert.Equal(random, s.ThermostatRandomState);
        Assert.Equal(work, s.ThermostatWorkEv);
    }

    /// <summary>速度がすべて 0 (K = 0) では α が定まらない: 段 2 の失敗で、乱数も状態も変わらない</summary>
    [Fact]
    public void ZeroKineticEnergyFailsInTheFirstThermostat()
    {
        var lattice = FccLattice.Build(AWarm, 4, 4, 4);
        var n = lattice.PositionsA.Length;
        var s = new EnsembleStepper(Ar, lattice.Cell, lattice.PositionsA, new Vec3d[n], Enumerable.Repeat(ArScale.MassU, n).ToArray(), Dt, thermostat: Target(0.3));
        var random = s.ThermostatRandomState;
        Assert.False(s.TryAdvance(out var failure));
        Assert.Equal((1L, StepStage.FirstThermostat, StepFailureKind.ThermostatUndefined, -1, 0.0), (failure.AttemptedStep, failure.Stage, failure.Kind, failure.Atom, failure.Value));
        Assert.Equal(random, s.ThermostatRandomState);
        Assert.Equal(0, s.Step);
        // 熱浴を止めれば NVE として進められる (静的な格子なので力 0 で静止のまま)
        s.SetThermostat(null);
        Advance(s, 3);
    }

    /// <summary>非正規数の K (速度 ~1e-160 Å/fs) も段 2 で止める (Value にその K)。正の正規数なら α は √K′/√K で有限</summary>
    [Fact]
    public void SubnormalKineticEnergyFails()
    {
        var cell = Cell.Create(Matrix3d.Diagonal(30, 30, 30));
        Vec3d[] r = [new(1, 1, 1), new(10, 10, 10)];
        var masses = new[] { ArScale.MassU, ArScale.MassU };
        Vec3d[] tiny = [new(1e-160, 0, 0), new(-1e-160, 0, 0)];
        var s = new EnsembleStepper(new FreeParticles(), cell, r, tiny, masses, 1, thermostat: new ThermostatConditions(300, 100));
        Assert.True(s.KineticEv > 0 && !double.IsNormal(s.KineticEv));
        Assert.False(s.TryAdvance(out var failure));
        Assert.Equal((StepStage.FirstThermostat, StepFailureKind.ThermostatUndefined, s.KineticEv), (failure.Stage, failure.Kind, failure.Value));

        Vec3d[] small = [new(1e-150, 0, 0), new(-1e-150, 0, 0)];
        var t = new EnsembleStepper(new FreeParticles(), cell, r, small, masses, 1, thermostat: new ThermostatConditions(300, 100));
        Assert.True(double.IsNormal(t.KineticEv));
        Advance(t, 3);
        Assert.InRange(t.TemperatureK, 1e-3, 1e5); // 熱浴が速度を一気に持ち上げる (α ~ 1e148 でも有限)
    }

    /// <summary>X2-D §6.4: 分布の試験では f の取り違えが見えないので、τ を極小 (c ≈ 0) にして毎半歩カノニカルから引き直し、小さい系の ⟨K⟩ = f·k_B·T₀/2 と Var(K) = 2⟨K⟩²/f を確かめる
    /// (自由粒子。f = 3N − 3 を 3N と取り違えると平均が N = 2 で 2 倍、N = 8 で 8/7 倍)</summary>
    [Theory]
    [InlineData(2, 3)]
    [InlineData(8, 21)]
    [InlineData(32, 93)]
    public void FastThermostatSamplesTheCanonicalKineticEnergy(int n, int f)
    {
        const int steps = 20_000;
        var cell = Cell.Create(Matrix3d.Diagonal(40, 40, 40));
        var r = Enumerable.Range(0, n).Select(i => new Vec3d(1 + i, 2 + 0.5 * i, 3)).ToArray();
        var masses = Enumerable.Repeat(ArScale.MassU, n).ToArray();
        var v = new Vec3d[n];
        var initial = RandomStream.Create(7, RandomStreams.InitialVelocity);
        InitialVelocities.Generate(v, masses, 300, ref initial);
        var s = new EnsembleStepper(new FreeParticles(), cell, r, v, masses, 1, thermostat: new ThermostatConditions(300, 1e-3), randomSeed: 7);
        Assert.Equal(f, s.DegreesOfFreedom);
        double sum = 0, sum2 = 0;
        for (var k = 0; k < steps; k++)
        {
            Assert.True(s.TryAdvance(out var failure), failure?.Message);
            (sum, sum2) = (sum + s.KineticEv, sum2 + s.KineticEv * s.KineticEv);
        }
        var expected = f * PhysicalConstants.BoltzmannEvPerK * 300 / 2;
        var mean = sum / steps;
        var variance = sum2 / steps - mean * mean;
        var seMean = expected * Math.Sqrt(2.0 / f / steps);
        output.WriteLine($"N {n}: <K>/K̄ {mean / expected:F5} ({(mean - expected) / seMean:F2} SE), Var(K)·f/(2K̄²) {variance * f / (2 * expected * expected):F4}");
        Assert.True(Math.Abs(mean - expected) <= 4 * seMean, $"<K> = {mean}, expected {expected}");
        Assert.InRange(variance * f / (2 * expected * expected), 0.9, 1.1);
    }

    /// <summary>I16-D D43: 既存の二原子の 1 歩 (L* = 8、x* = 2・3.2、v* = ±0.5、Δt* = 0.002) に熱浴 (T₀* = 0.30、τ* = 0.5、f = 3、seed 14) を足した 1 歩。
    /// 期待値は codex2 D が乱数を Python と .NET の独立実装で照合し、相対距離の方程式を十進 56 桁で解いたもの。2 つの尺度 (σ = ε = m = 1 と Ar) で。
    /// seed 14 は後半の Gamma で 1 度棄却が起き、歩の終わりに予備の正規乱数が残る (保存・巻き戻しで予備を落とす実装を捕まえる)</summary>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void TwoAtomThermostatStepHasKnownValues(bool argon)
    {
        var scale = argon ? ArScale : new LennardJonesScale(1, 1, 1);
        var lj = new LennardJonesTS(scale);
        var (sigma, tau, energy) = (scale.SigmaA, scale.TimeFs, scale.EpsilonEv);
        var cell = Cell.Create(Matrix3d.Diagonal(8 * sigma, 8 * sigma, 8 * sigma));
        Vec3d[] r = [new(2 * sigma, 0, 0), new(3.2 * sigma, 0, 0)];
        Vec3d[] v = [new(0.5 * sigma / tau, 0, 0), new(-0.5 * sigma / tau, 0, 0)];
        var s = new EnsembleStepper(lj, cell, r, v, [scale.MassU, scale.MassU], 0.002 * tau, new VerletList(lj.CutoffA, 0.3 * sigma),
            thermostat: new ThermostatConditions(0.30 * scale.TemperatureK, 0.5 * tau), randomSeed: 14);
        Assert.True(s.TryAdvance(out var failure), failure?.Message);
        var info = s.LastThermostatStep!.Value;
        Near.Relative(0.25, info.KineticBeforeFirstEv / energy, 1e-12, "Kₙ");
        Near.Relative(0.23819512931895864, info.KineticAfterFirstEv / energy, 1e-12, "Kₐ");
        Near.Relative(0.2425133906896736, info.KineticBeforeSecondEv / energy, 1e-12, "K_b");
        Near.Relative(0.24677057679517095, s.KineticEv / energy, 1e-12, "Kⁿ⁺¹");
        Near.Relative(0.4880523837857558, info.FirstScale * 0.5, 1e-12, "α₁ v");
        Near.Relative(0.4967600797116964, s.Vx[0] * tau / sigma, 1e-12, "v₁ₓ′");
        Near.Relative(2.000980528154256, s.X[0] / sigma, 1e-12, "x₁′");
        Near.Relative(2.1924089595470297, s.Fx[0] / scale.ForceEvPerA, 1e-12, "F₁ₓ′");
        Near.Relative(-0.8789669385924512, s.PotentialEv / energy, 1e-12, "U′");
        Near.Relative(-2.626591314035478, s.VirialEv!.Value / energy, 1e-12, "W′");
        Near.Relative(0.1645137178634473, s.TemperatureK / scale.TemperatureK, 1e-12, "T′");
        Near.Relative(-0.007547684575543975, s.ThermostatWorkEv / energy, 1e-12, "Q");
        Near.Relative(-0.6246486772217363, s.EffectiveEnergyEv / energy, 1e-12, "H_eff");
        var state = s.ThermostatRandomState;
        Assert.Equal((0x9FDAA6B5F0D39907UL, 0xA50FE614EC1F845DUL, 0x15411DB0FAC97001UL, 0xAD7537AA9379B104UL, true), (state.S0, state.S1, state.S2, state.S3, state.HasSpareNormal));
        Near.Absolute(0.986984310683232, state.SpareNormal, 1e-12, "予備の正規乱数");
        var next = RandomStream.FromState(state);
        Assert.Equal(state.SpareNormal, next.NextNormal());
        Assert.Equal(0xE5B8D6C0C5222D7CUL, next.NextUInt64());
    }

    /// <summary>I16-P P51: 同じ二原子の 1 歩を seed 261216 (系列 1 の最初から) で。期待値は codex2 P が整数の乱数から mpmath 60 桁で正規乱数・Gamma・LJ・積分を計算したもの
    /// (D43 の seed 14 とは別の人・別の道具の独立な値)。歩の後は整数を 6 個消費し、予備なし</summary>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void TwoAtomThermostatStepMatchesIndependentReference(bool argon)
    {
        var scale = argon ? ArScale : new LennardJonesScale(1, 1, 1);
        var lj = new LennardJonesTS(scale);
        var (sigma, tau, energy) = (scale.SigmaA, scale.TimeFs, scale.EpsilonEv);
        var cell = Cell.Create(Matrix3d.Diagonal(8 * sigma, 8 * sigma, 8 * sigma));
        Vec3d[] r = [new(2 * sigma, 0, 0), new(3.2 * sigma, 0, 0)];
        Vec3d[] v = [new(0.5 * sigma / tau, 0, 0), new(-0.5 * sigma / tau, 0, 0)];
        var s = new EnsembleStepper(lj, cell, r, v, [scale.MassU, scale.MassU], 0.002 * tau, null,
            thermostat: new ThermostatConditions(0.30 * scale.TemperatureK, 0.5 * tau), randomSeed: 261216);
        var h0 = s.EffectiveEnergyEv;
        Assert.True(s.TryAdvance(out var failure), failure?.Message);
        var info = s.LastThermostatStep!.Value;
        Near.Relative(0.24587655472124318, info.KineticAfterFirstEv / energy, 1e-12, "Kₐ");
        Near.Relative(0.25026326497596097, info.KineticBeforeSecondEv / energy, 1e-12, "K_b");
        Near.Relative(0.25386719675219467, s.KineticEv / energy, 1e-12, "Kⁿ⁺¹");
        Near.Relative(0.50385235610463773, s.Vx[0] * tau / sigma, 1e-12, "v₁ₓ′");
        Near.Relative(2.0009961422071598, s.X[0] / sigma, 1e-12, "x₁′");
        Near.Relative(3.1990038577928402, s.X[1] / sigma, 1e-12, "x₂′");
        Near.Relative(2.1920921240960818, s.Fx[0] / scale.ForceEvPerA, 1e-12, "F₁ₓ′");
        Near.Relative(-0.87903539842513220, s.PotentialEv / energy, 1e-12, "U′");
        Near.Relative(-2.6261432779417090, s.VirialEv!.Value / energy, 1e-12, "W′");
        Near.Relative(0.16924479783479645, s.TemperatureK / scale.TemperatureK, 1e-12, "T′");
        Near.Relative(-0.0013791724508055466, s.PressureEvPerA3!.Value * sigma * sigma * sigma / energy, 1e-12, "P′");
        Near.Absolute(-0.00051951350252311423, s.ThermostatWorkEv / energy, 1e-12, "Q");
        Near.Absolute(-0.62464868817041441, s.EffectiveEnergyEv / energy, 1e-12, "H_eff");
        Near.Absolute(-2.9172333839662742e-7, (s.EffectiveEnergyEv - h0) / energy, 1e-12, "ΔH_eff");
        var state = s.ThermostatRandomState;
        Assert.False(state.HasSpareNormal);
        var reference = RandomStream.Create(261216, RandomStreams.Thermostat);
        for (var k = 0; k < 6; k++) reference.NextUInt64();
        Assert.Equal(reference.State, state);
        Assert.Equal(0xCB89456F58DE6A82UL, RandomStream.FromState(state).NextUInt64());
    }

    /// <summary>I16-P P47: K が正規数でも、速度の二乗が先に非正規数になると K の精度が失われる (質量 10¹⁶ u・速度 ±2×10⁻¹⁶² Å/fs で K の誤差 19 %)。
    /// 倍率を掛けた後に速度から求め直した K が式の K′ と合わないので、段 2 で止める</summary>
    [Fact]
    public void ImpreciseKineticEnergyFailsTheRescaleCheck()
    {
        var cell = Cell.Create(Matrix3d.Diagonal(30, 30, 30));
        var s = new EnsembleStepper(new FreeParticles(), cell, [new(1, 1, 1), new(10, 10, 10)], [new(2e-162, 0, 0), new(-2e-162, 0, 0)], [1e16, 1e16], 1,
            thermostat: new ThermostatConditions(300, 100));
        Assert.True(double.IsNormal(s.KineticEv));
        var random = s.ThermostatRandomState;
        Assert.False(s.TryAdvance(out var failure));
        Assert.Equal((StepStage.FirstThermostat, StepFailureKind.ThermostatUndefined), (failure.Stage, failure.Kind));
        Assert.Equal(random, s.ThermostatRandomState);
    }

    /// <summary>I16-D D38: 段 10 で K_b = 0 になる例。Einstein 模型の 1 原子 (f = 3)、m = 0.5/C u で半キックの係数がちょうど 1、ばね 1 eV/Å²、Δt = 1 fs、seed 14。
    /// 前半の熱浴の後の vₐ から x′ = vₐ、F′ = −vₐ、v_b = vₐ − vₐ = 0。段 10 の失敗で、完成状態・乱数 (前半で引いた分も)・仕事・近接リストは歩 0 のまま。
    /// 熱浴を止めれば NVE として進められる</summary>
    [Fact]
    public void ZeroKineticEnergyFailsInTheSecondThermostat()
    {
        var cell = Cell.Create(Matrix3d.Diagonal(12, 12, 12));
        var tether = new EinsteinTether(1, [Vec3d.Zero]);
        var mass = 0.5 / PhysicalConstants.MassVelocityToEv;
        var list = new VerletList(2.5, 0.3);
        var s = new EnsembleStepper(tether, cell, [Vec3d.Zero], [new Vec3d(0.25, 0, 0)], [mass], 1, list, degreesOfFreedom: 3,
            thermostat: new ThermostatConditions(300, 250), randomSeed: 14);
        var (random, generation, x0) = (s.ThermostatRandomState, list.Generation, s.X[0]);
        Assert.False(s.TryAdvance(out var failure));
        Assert.Equal((StepStage.SecondThermostat, StepFailureKind.ThermostatUndefined, 0.0), (failure.Stage, failure.Kind, failure.Value));
        Assert.Equal((0L, 0.25, x0, 0.0), (s.Step, s.Vx[0], s.X[0], s.ThermostatWorkEv));
        Assert.Equal(random, s.ThermostatRandomState);
        Assert.Equal(generation, list.Generation);
        s.SetThermostat(null);
        Advance(s, 1);
    }

    /// <summary>261216Cl 追加 (I17-D D52・P P58): 段 10 の P47。Einstein 模型の 1 原子 (f = 3)、ばね 2⁶⁰ eV/Å²、m = 2⁶⁰·0.5/C u (半キックの係数 2⁻⁶⁰ とばねの積がちょうど 1)、
    /// 位置 (0, y, 0)、速度 (10⁻¹⁰, 0, 0)、Δt = 1 fs、τ = 10⁻³ fs、seed 14。段 9 で x の速度が消えて y だけ (|v| = y) が残る。
    /// y = 2×10⁻¹⁶² では二乗が非正規数で K_b の精度が失われ、速度からの K が式の K′₂ と 19 % ずれるので段 10 で止める (式の K′ をそのまま確定する変異を捕まえる)。
    /// y = 2×10⁻¹⁵⁷ では検査を通り、完成状態の K は公開の速度から求め直した K と丸めの範囲で一致する (式の K′ との差は 3.6×10⁻¹¹ 残る)</summary>
    [Theory]
    [InlineData(2e-162, false)]
    [InlineData(2e-157, true)]
    public void ImpreciseKineticEnergyFailsInTheSecondThermostat(double y, bool succeeds)
    {
        var cell = Cell.Create(Matrix3d.Diagonal(12, 12, 12));
        var spring = Math.ScaleB(1, 60);
        var mass = Math.ScaleB(0.5 / PhysicalConstants.MassVelocityToEv, 60);
        var s = new EnsembleStepper(new EinsteinTether(spring, [Vec3d.Zero]), cell, [new Vec3d(0, y, 0)], [new Vec3d(1e-10, 0, 0)], [mass], 1, degreesOfFreedom: 3,
            thermostat: new ThermostatConditions(300, 1e-3), randomSeed: 14);
        var random = s.ThermostatRandomState;
        Assert.Equal(succeeds, s.TryAdvance(out var failure));
        if (!succeeds)
        {
            Assert.Equal((StepStage.SecondThermostat, StepFailureKind.ThermostatUndefined), (failure!.Stage, failure.Kind));
            Assert.Equal((0L, 0.0, random), (s.Step, s.ThermostatWorkEv, s.ThermostatRandomState));
            return;
        }
        var fromVelocities = 0.5 * PhysicalConstants.MassVelocityToEv * mass * (s.Vx[0] * s.Vx[0] + s.Vy[0] * s.Vy[0] + s.Vz[0] * s.Vz[0]);
        Near.Relative(fromVelocities, s.KineticEv, 1e-12, "K");
    }

    /// <summary>261216Cl 追加 (I17-D D47・P P57・D53・P59): 1 原子の数値の異常を注入する力場。i 回目の評価 (初期の評価が 0 回目) で Fx = forceX[min(i, 末尾)]、Fy = Fz = 0、U = potentialEv、W は無し</summary>
    sealed class ScriptedForce(double potentialEv, params double[] forceX) : IForceProvider
    {
        long calls;
        public ForceCapabilities Capabilities { get; } = new(NeighborRequirement.None, CellChangeSupport.FixedOnly, VirialKind.Unavailable, null);
        public ForceResult Evaluate(in ForceInput input, in NeighborView neighbors, ForceOutput output)
        {
            (output.Fx[0], output.Fy[0], output.Fz[0]) = (forceX[(int)Math.Min(calls++, forceX.Length - 1)], 0, 0);
            return new ForceResult(potentialEv, null, 0);
        }
    }

    /// <summary>261216Cl 追加 (I17-D D47・P P57): 段 9 の速度は有限 (4.8×10¹⁵³ Å/fs) でも K_b の和があふれる。「0 か非正規数」ではなく段 9 の NonFiniteState と報告し、歩 0 のまま</summary>
    [Fact]
    public void NonFiniteKineticEnergyIsReportedAsNonFinite()
    {
        var s = new EnsembleStepper(new ScriptedForce(0, 0, 1e156), Cell.Create(Matrix3d.Diagonal(12, 12, 12)), [Vec3d.Zero], [new Vec3d(0.01, 0, 0)], [1.0], 1, degreesOfFreedom: 3,
            thermostat: new ThermostatConditions(300, 1e-4), randomSeed: 261216);
        var random = s.ThermostatRandomState;
        Assert.False(s.TryAdvance(out var failure));
        Assert.Equal((StepStage.SecondHalfKick, StepFailureKind.NonFiniteState, double.PositiveInfinity), (failure!.Stage, failure.Kind, failure.Value));
        Assert.Equal((0L, 0.0, random), (s.Step, s.ThermostatWorkEv, s.ThermostatRandomState));
    }

    /// <summary>261216Cl 追加 (I18-D D56): 速度は有限でも、熱浴の倍率を掛けた後の二乗の和があふれる (質量 2×10⁻¹⁶⁰ u・速度 ~1.5×10¹⁵⁴ Å/fs で v² が先にあふれる。√double.MaxValue ≈ 1.34×10¹⁵⁴)。
    /// seed 14 は段 2 (Kₐ)、seed 2 は段 10 (Kⁿ⁺¹) で NonFiniteState (ThermostatUndefined ではない)。Value は補償和の ∞ − ∞ で NaN になりうるので非有限だけを見る。歩 0 のまま、熱浴を切れば進める</summary>
    [Theory]
    [InlineData(14UL, StepStage.FirstThermostat)]
    [InlineData(2UL, StepStage.SecondThermostat)]
    public void NonFiniteKineticEnergyAfterTheThermostatIsReportedAsNonFinite(ulong seed, StepStage stage)
    {
        var list = new VerletList(2.5, 0.3);
        var s = new EnsembleStepper(new FreeParticles(), Cell.Create(Matrix3d.Diagonal(12, 12, 12)), [Vec3d.Zero], [new Vec3d(1, 0, 0)], [2e-160], 1e-154, list, degreesOfFreedom: 3,
            thermostat: new ThermostatConditions(3e154, 1e-158), randomSeed: seed);
        var random = s.ThermostatRandomState;
        Assert.False(s.TryAdvance(out var failure));
        Assert.Equal((stage, StepFailureKind.NonFiniteState), (failure!.Stage, failure.Kind));
        Assert.False(double.IsFinite(failure.Value));
        Assert.Equal((0L, 0.0, random, 1L), (s.Step, s.ThermostatWorkEv, s.ThermostatRandomState, list.Generation));
        Assert.Null(s.LastThermostatStep);
        s.SetThermostat(null);
        Advance(s, 1);
    }

    /// <summary>261216Cl 追加 (I17-D D53・P P59): E = 10³⁰⁸ eV と Q (段 9 で作った約 10³⁰⁸ eV の K を段 10 の熱浴が取り去る) はどちらも有限でも、H_eff = E − Q はあふれる。
    /// 段 11 の有効エネルギーの検査で止め、Q・乱数・歩は前のまま (この検査を外す変異を捕まえる)</summary>
    [Fact]
    public void EffectiveEnergyOverflowDoesNotCommit()
    {
        var s = new EnsembleStepper(new ScriptedForce(1e308, 0, 3e155), Cell.Create(Matrix3d.Diagonal(12, 12, 12)), [Vec3d.Zero], [new Vec3d(0.01, 0, 0)], [1.0], 1, degreesOfFreedom: 3,
            thermostat: new ThermostatConditions(300, 1e-4), randomSeed: 261216);
        var (random, effective) = (s.ThermostatRandomState, s.EffectiveEnergyEv);
        Assert.False(s.TryAdvance(out var failure));
        Assert.Equal((StepStage.Check, StepFailureKind.NonFiniteState, double.PositiveInfinity), (failure!.Stage, failure.Kind, failure.Value));
        Assert.Equal((0L, 0.0, random, effective), (s.Step, s.ThermostatWorkEv, s.ThermostatRandomState, s.EffectiveEnergyEv));
    }

    /// <summary>261216Cl 追加 (I17-P P60・D D51): 熱浴の仕事 Q は補償和の補償項ごと歩をまたいで足す。各歩の増分 (Kₐ − Kₙ、Kⁿ⁺¹ − K_b) を同じ順に 1 つの補償和へ足した値と、100 歩すべてで完全に一致する
    /// (同じ項を同じ順に足すのでビット一致を求めてよい。毎歩 Value から作り直す変異は 100 歩中 43 歩で末桁がずれる)。自由粒子 1 原子、m = 1 u、τ = 10⁻⁴ fs</summary>
    [Fact]
    public void ThermostatWorkKeepsCompensationAcrossSteps()
    {
        var s = new EnsembleStepper(new FreeParticles(), Cell.Create(Matrix3d.Diagonal(12, 12, 12)), [Vec3d.Zero], [new Vec3d(0.01, 0, 0)], [1.0], 1, degreesOfFreedom: 3,
            thermostat: new ThermostatConditions(300, 1e-4), randomSeed: 261216);
        var sum = new CompensatedSum();
        var differs = 0;
        for (var step = 0; step < 100; step++)
        {
            Advance(s, 1);
            var info = s.LastThermostatStep!.Value;
            sum.Add(info.KineticAfterFirstEv - info.KineticBeforeFirstEv);
            sum.Add(info.KineticAfterSecondEv - info.KineticBeforeSecondEv);
            if (sum.Value != s.ThermostatWorkEv) differs++;
        }
        Assert.Equal(0, differs);
    }

    /// <summary>261216Cl 追加 (I17-P P61): 予備の正規乱数を持った状態からの失敗と巻き戻し。D43 の二原子 (seed 14、v* = ±0.5 を Å/fs に換算。I18-P P66) は 1 歩の後に予備を持つ。2 歩目を段 11 で失敗させても予備ごと戻り、
    /// やり直すと中断の無かった積分器と同じ</summary>
    [Fact]
    public void FailedStepKeepsTheSpareNormal()
    {
        var scale = new LennardJonesScale(1, 1, 1);
        var lj = new LennardJonesTS(scale);
        EnsembleStepper Create(IForceProvider forces) => new(forces, Cell.Create(Matrix3d.Diagonal(8, 8, 8)), [new(2, 0, 0), new(3.2, 0, 0)], [new(0.5 * scale.VelocityAPerFs, 0, 0), new(-0.5 * scale.VelocityAPerFs, 0, 0)],
            [scale.MassU, scale.MassU], 0.002 * scale.TimeFs, new VerletList(lj.CutoffA, 0.3), thermostat: new ThermostatConditions(0.30 * scale.TemperatureK, 0.5 * scale.TimeFs), randomSeed: 14);
        var reference = Create(lj);
        var bad = new InfinitePotential(lj);
        var s = Create(bad);
        Advance(reference, 1);
        Advance(s, 1);
        var (state, random, work) = (State(s), s.ThermostatRandomState, s.ThermostatWorkEv);
        Assert.True(random.HasSpareNormal);
        bad.FailAt = bad.Calls;
        Assert.False(s.TryAdvance(out var failure));
        Assert.Equal(StepStage.Check, failure!.Stage);
        Assert.Equal(state, State(s));
        Assert.Equal((random, work), (s.ThermostatRandomState, s.ThermostatWorkEv));
        Advance(reference, 3);
        Advance(s, 3);
        Assert.Equal(State(reference), State(s));
        Assert.Equal(reference.ThermostatRandomState, s.ThermostatRandomState);
    }

    /// <summary>261216Cl 追加 (I17-D D49・P P62): 熱浴は半歩 Δt/2 を使うので、半歩が 0 に丸まる Δt (double.Epsilon) はコンストラクタで拒む
    /// (m = 10⁻¹⁰ u なら半キックの係数は正で、以前は通ってから TryAdvance で引数の例外になった)</summary>
    [Fact]
    public void HalfTimeStepMustBeRepresentable()
    {
        var e = Assert.Throws<ArgumentOutOfRangeException>(() => new EnsembleStepper(new FreeParticles(), Cell.Create(Matrix3d.Diagonal(12, 12, 12)), [Vec3d.Zero], [new Vec3d(0.01, 0, 0)], [1e-10],
            double.Epsilon, degreesOfFreedom: 3));
        Assert.Equal("timeStepFs", e.ParamName);
    }

    /// <summary>力・W は正しく、指定した評価だけ U = +∞ を返す包み (段 11 の検査で止める)</summary>
    sealed class InfinitePotential(IForceProvider inner) : IForceProvider
    {
        public long FailAt = -1;
        public long Calls;
        public ForceCapabilities Capabilities => inner.Capabilities;
        public ForceResult Evaluate(in ForceInput input, in NeighborView neighbors, ForceOutput output)
        {
            var result = inner.Evaluate(input, neighbors, output);
            if (Calls++ != FailAt) return result;
            FailAt = -1;
            return new ForceResult(double.PositiveInfinity, result.VirialEv, result.PairsWithinCutoff);
        }
    }

    /// <summary>I16-D D38: 両方の熱浴を引いた後の段 11 の失敗。乱数 (予備を含む)・仕事・条件の要求・近接リストが巻き戻り、やり直すと失敗しなかった積分器と同じ</summary>
    [Fact]
    public void FailedCheckAfterBothThermostatsRollsBack()
    {
        var reference = ArFcc(4, 0.4, 23, Target(0.3, 300));
        Advance(reference, 40);
        var bad = new InfinitePotential(Ar);
        var s = ArFcc(4, 0.4, 23, Target(0.3, 300), bad);
        Advance(s, 15);
        var requested = Target(0.3, 300);
        s.SetThermostat(requested); // 同じ値の別の実体: 確定するまで Thermostat は前の実体
        var (state, random, work, conditions) = (State(s), s.ThermostatRandomState, s.ThermostatWorkEv, s.Thermostat);
        bad.FailAt = bad.Calls;
        Assert.False(s.TryAdvance(out var failure));
        Assert.Equal((StepStage.Check, StepFailureKind.NonFiniteState, double.PositiveInfinity), (failure.Stage, failure.Kind, failure.Value));
        Assert.Equal(state, State(s));
        Assert.Equal(random, s.ThermostatRandomState);
        Assert.Equal(work, s.ThermostatWorkEv);
        Assert.Same(conditions, s.Thermostat);
        Assert.Same(requested, s.RequestedThermostat);
        Advance(s, 25);
        Assert.Same(requested, s.Thermostat);
        Assert.Equal(State(reference), State(s));
        Assert.Equal(reference.ThermostatRandomState, s.ThermostatRandomState);
    }

    /// <summary>I16-D D39: 1 歩の有効エネルギーの変化は、熱浴の前後を除いた力学の変化 (K_b + Uⁿ⁺¹) − (Kₐ + Uⁿ) に丸めの範囲で等しい (仕事の符号・前半の足し忘れ・Kₐ と K_b の取り違えを直接捕まえる)。
    /// 途中で熱浴を止めた歩では E の変化そのもの</summary>
    [Fact]
    public void EffectiveEnergyStepIdentity()
    {
        var s = ArFcc(4, 0.5, 33, Target(0.3, 100));
        for (var k = 0; k < 300; k++)
        {
            if (k == 200) s.SetThermostat(null);
            var (h0, u0, e0) = (s.EffectiveEnergyEv, s.PotentialEv, s.TotalEnergyEv);
            Assert.True(s.TryAdvance(out var failure), failure?.Message);
            var scale = Math.Abs(s.TotalEnergyEv) + s.KineticEv;
            if (s.LastThermostatStep is { } info)
                Near.Absolute((info.KineticBeforeSecondEv + s.PotentialEv) - (info.KineticAfterFirstEv + u0), s.EffectiveEnergyEv - h0, 1e-13 * scale, $"step {s.Step}");
            else
                Near.Absolute(s.TotalEnergyEv - e0, s.EffectiveEnergyEv - h0, 1e-13 * scale, $"step {s.Step}");
        }
    }

    /// <summary>有効エネルギー e = H_eff/(Nε) の漂い (I16-P P53): 500 原子の Ar を T* = 0.30 ちょうどの系列 0 の初期速度で始め、τ* = 0.5 の熱浴で warmup 歩ならした後の measure 歩の
    /// SD・最大−最小・終点と測定開始点の差。基準点はならしの終わり (完全格子からの初期の変化を含めない)。あわせて平均 T と T の分散の桁 (分散の消失) も見る</summary>
    static (double Sd, double Range, double End, double MeanT, double VarianceRatio) EffectiveDrift(ulong seed, int warmup, int measure)
    {
        var s = ArFcc(5, 0.30, seed, Target(0.30, 0.5 * ArScale.TimeFs));
        Advance(s, warmup);
        var n = s.AtomCount;
        var e0 = s.EffectiveEnergyEv / (n * ArScale.EpsilonEv);
        var e = new double[measure];
        var t = new double[measure];
        for (var k = 0; k < measure; k++)
        {
            Assert.True(s.TryAdvance(out var failure), failure?.Message);
            (e[k], t[k]) = (s.EffectiveEnergyEv / (n * ArScale.EpsilonEv), s.TemperatureK / ArScale.TemperatureK);
        }
        var mean = e.Average();
        var meanT = t.Average();
        var varianceT = t.Sum(x => (x - meanT) * (x - meanT)) / measure;
        return (Math.Sqrt(e.Sum(x => (x - mean) * (x - mean)) / measure), e.Max() - e.Min(), Math.Abs(e[^1] - e0), meanT / 0.30, varianceT * s.DegreesOfFreedom / (2 * 0.30 * 0.30));
    }

    /// <summary>CI (I16-P P53): seed 261216、5,000 + 2,000 歩で SD ≤ 3×10⁻⁵、最大−最小 ≤ 1.2×10⁻⁴、終点差 ≤ 10⁻⁴ (8 seed の実測の最大の約 2.5 倍)。
    /// 分布は桁だけ: 平均 T/T₀ が 0.9〜1.1、分散比が 0.2〜3</summary>
    [Fact]
    public void EffectiveEnergyIsConserved()
    {
        var (sd, range, end, meanT, ratio) = EffectiveDrift(261216, 5000, 2000);
        output.WriteLine($"SD {sd:E3}, max-min {range:E3}, |end - start| {end:E3}, <T>/T₀ {meanT:F4}, variance ratio {ratio:F3}");
        Assert.True(sd <= 3e-5, $"SD = {sd:E3}");
        Assert.True(range <= 1.2e-4, $"max − min = {range:E3}");
        Assert.True(end <= 1e-4, $"|end − start| = {end:E3}");
        Assert.InRange(meanT, 0.9, 1.1);
        Assert.InRange(ratio, 0.2, 3);
    }

    /// <summary>LongRunning (I16-P P53): 8 seed、5,000 + 10,000 歩で SD ≤ 5×10⁻⁵、最大−最小 ≤ 2×10⁻⁴、終点差 ≤ 1.5×10⁻⁴</summary>
    [Theory]
    [Trait("Category", "LongRunning")]
    [InlineData(261216UL)] [InlineData(261217UL)] [InlineData(261218UL)] [InlineData(261219UL)]
    [InlineData(261220UL)] [InlineData(261221UL)] [InlineData(261222UL)] [InlineData(261223UL)]
    public void EffectiveEnergyIsConservedLong(ulong seed)
    {
        var (sd, range, end, meanT, ratio) = EffectiveDrift(seed, 5000, 10000);
        output.WriteLine($"seed {seed}: SD {sd:E3}, max-min {range:E3}, |end - start| {end:E3}, <T>/T₀ {meanT:F4}, variance ratio {ratio:F3}");
        Assert.True(sd <= 5e-5, $"SD = {sd:E3}");
        Assert.True(range <= 2e-4, $"max − min = {range:E3}");
        Assert.True(end <= 1.5e-4, $"|end − start| = {end:E3}");
    }

    /// <summary>熱浴が大きな K を抜く間も有効エネルギーは保存する: 500 原子の Ar を T_init* = 0.58 から NVE で 500 歩ならし、目標 T* = 0.15 (τ = 200 fs) で 2,000 歩冷やす。
    /// 有効エネルギーの最大−最小を、同じ初期状態で熱浴なしの E の最大−最小と並べて記録する (実測は NVE 3.6×10⁻⁵、NVT 7.7×10⁻⁵、抜いた K は 0.42 ε/原子)</summary>
    [Fact]
    public void EffectiveEnergyIsConservedWhileCooling()
    {
        (double Range, double Removed, double T) Run(ThermostatConditions? thermostat)
        {
            var s = ArFcc(5, 0.58, 51, null);
            Advance(s, 500);
            s.SetThermostat(thermostat);
            var n = s.AtomCount;
            var w0 = s.ThermostatWorkEv;
            double min = double.MaxValue, max = double.MinValue;
            for (var k = 0; k < 2000; k++)
            {
                Assert.True(s.TryAdvance(out var failure), failure?.Message);
                var e = s.EffectiveEnergyEv / (n * ArScale.EpsilonEv);
                (min, max) = (Math.Min(min, e), Math.Max(max, e));
            }
            return (max - min, -(s.ThermostatWorkEv - w0) / (n * ArScale.EpsilonEv), s.TemperatureK / ArScale.TemperatureK);
        }
        var nve = Run(null);
        var nvt = Run(Target(0.15, 200));
        output.WriteLine($"NVE: range {nve.Range:E3}, T* {nve.T:F4}; NVT: range {nvt.Range:E3}, removed {nvt.Removed:F4} ε/atom, T* {nvt.T:F4}");
        Assert.Equal(0.0, nve.Removed);
        Assert.True(nvt.Removed > 0.1, $"thermostat removed only {nvt.Removed}");
        Assert.True(nvt.Range <= 1.5e-4, $"H_eff range = {nvt.Range:E3}");
        Assert.InRange(nvt.T, 0.1, 0.2);
    }

    /// <summary>熱浴は一様な倍率なので、重心の運動を除いた速度の全運動量は丸めの範囲で 0 のまま</summary>
    [Fact]
    public void ThermostatKeepsZeroMomentum()
    {
        var s = ArFcc(4, 0.3, 61, Target(0.5, 100));
        for (var k = 0; k < 500; k++)
        {
            Assert.True(s.TryAdvance(out var failure), failure?.Message);
            if (k % 50 != 49) continue;
            double px = 0, py = 0, pz = 0, norm = 0;
            for (var i = 0; i < s.AtomCount; i++)
                (px, py, pz, norm) = (px + s.Vx[i], py + s.Vy[i], pz + s.Vz[i], norm + s.Vx[i] * s.Vx[i] + s.Vy[i] * s.Vy[i] + s.Vz[i] * s.Vz[i]);
            Assert.True(Math.Sqrt(px * px + py * py + pz * pz) <= 1e-12 * Math.Sqrt(norm), $"step {s.Step}");
        }
    }

    /// <summary>歩の途中 (力場の評価の中) からの SetThermostat は拒む</summary>
    [Fact]
    public void SetThermostatDuringAStepIsRejected()
    {
        EnsembleStepper? s = null;
        var probe = new Probe(() => s!.SetThermostat(null));
        var lattice = FccLattice.Build(AWarm, 4, 4, 4);
        var n = lattice.PositionsA.Length;
        var v = new Vec3d[n];
        var random = RandomStream.Create(3, RandomStreams.InitialVelocity);
        InitialVelocities.Generate(v, Enumerable.Repeat(ArScale.MassU, n).ToArray(), 50, ref random);
        s = new EnsembleStepper(probe, lattice.Cell, lattice.PositionsA, v, Enumerable.Repeat(ArScale.MassU, n).ToArray(), Dt, thermostat: Target(0.3));
        probe.Armed = true;
        Assert.Throws<InvalidOperationException>(() => s.TryAdvance(out _));
        Assert.NotNull(s.RequestedThermostat);
    }

    sealed class Probe(Action action) : IForceProvider
    {
        public bool Armed;
        public ForceCapabilities Capabilities => Ar.Capabilities;
        public ForceResult Evaluate(in ForceInput input, in NeighborView neighbors, ForceOutput output)
        {
            if (Armed) action();
            return Ar.Evaluate(input, neighbors, output);
        }
    }

    /// <summary>NVT のカノニカル分布 (LongRunning、I16-P P54 の条件): 256 原子 (f = 765) の Ar、T* = 0.30、τ* = 0.1、8 seed × (5,000 + 100,000) 歩を<b>まとめて</b>判定する
    /// (単独の seed では分散比が 0.946 になった例がある)。平均 T が 0.5 % かつ 3 SE (SE は seed ごとの平均から)、T の分散が 2T₀²/f の 5 %、
    /// 速度の軸ごとの分散が (k_B T₀/(C m))·(1 − 1/N) (重心の拘束の補正) の 2 %、標準化した 4 次の積率 (尖度) が 3 ± 0.1。速度は 10 歩ごと</summary>
    [Fact]
    [Trait("Category", "LongRunning")]
    public void CanonicalDistributionOnLennardJones()
    {
        const int warmup = 5000, measure = 100_000, seeds = 8;
        var t0 = 0.3 * ArScale.TemperatureK;
        var seedMeans = new double[seeds];
        double sumT = 0, sumT2 = 0;
        long countT = 0;
        var (v2, v4, countV) = (new double[3], new double[3], 0L);
        int f = 0, n = 0;
        for (var seed = 0; seed < seeds; seed++)
        {
            var s = ArFcc(4, 0.3, 261216UL + (ulong)seed, Target(0.3, 0.1 * ArScale.TimeFs));
            (f, n) = (s.DegreesOfFreedom, s.AtomCount);
            Advance(s, warmup);
            double seedSum = 0;
            for (var k = 0; k < measure; k++)
            {
                Assert.True(s.TryAdvance(out var failure), failure?.Message);
                var t = s.TemperatureK;
                (seedSum, sumT, sumT2, countT) = (seedSum + t, sumT + t, sumT2 + t * t, countT + 1);
                if (k % 10 != 0) continue;
                for (var i = 0; i < n; i++)
                {
                    double x = s.Vx[i], y = s.Vy[i], z = s.Vz[i];
                    (v2[0], v2[1], v2[2]) = (v2[0] + x * x, v2[1] + y * y, v2[2] + z * z);
                    (v4[0], v4[1], v4[2]) = (v4[0] + x * x * x * x, v4[1] + y * y * y * y, v4[2] + z * z * z * z);
                }
                countV += n;
            }
            seedMeans[seed] = seedSum / measure;
        }
        var mean = sumT / countT;
        var variance = sumT2 / countT - mean * mean;
        var se = Math.Sqrt(seedMeans.Sum(x => (x - mean) * (x - mean)) / (seeds - 1) / seeds);
        var sigma2 = PhysicalConstants.BoltzmannEvPerK * t0 / (PhysicalConstants.MassVelocityToEv * ArScale.MassU) * (1 - 1.0 / n);
        output.WriteLine($"<T>/T₀ {mean / t0:F5} ({(mean - t0) / se:F2} SE), Var(T)·f/(2T₀²) {variance * f / (2 * t0 * t0):F4}");
        Assert.True(Math.Abs(mean / t0 - 1) <= 0.005, $"<T>/T₀ = {mean / t0}");
        Assert.True(Math.Abs(mean - t0) <= 3 * se, $"<T> − T₀ = {(mean - t0) / se:F2} SE");
        Assert.InRange(variance * f / (2 * t0 * t0), 0.95, 1.05);
        for (var axis = 0; axis < 3; axis++)
        {
            var (variance2, kurtosis) = (v2[axis] / countV, v4[axis] / countV / Math.Pow(v2[axis] / countV, 2));
            output.WriteLine($"axis {"xyz"[axis]}: <v²>/σ² {variance2 / sigma2:F4}, kurtosis {kurtosis:F4}");
            Assert.InRange(variance2 / sigma2, 0.98, 1.02);
            Assert.InRange(kurtosis, 2.9, 3.1);
        }
    }
}
