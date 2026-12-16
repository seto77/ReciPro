using ReciPro.Atomistics.Dynamics;
using ReciPro.Atomistics.Forces;
using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Neighbors;
using ReciPro.Atomistics.Numerics;
using ReciPro.Atomistics.Tests.Fixtures;

namespace ReciPro.Atomistics.Tests.Dynamics;

/// <summary>261216Cl 追加 (M4): 積分器の圧力浴 (段 4〜6 の等方 SCR)。既知の 1 歩、セルと乱数の所有、失敗と巻き戻し、条件の組と変更、有効エネルギー、理想気体の体積の分布</summary>
public class BarostatStepperTests(Xunit.Abstractions.ITestOutputHelper output)
{
    static readonly LennardJonesScale ArScale = LennardJonesScale.Argon;
    static readonly LennardJonesScale Unit = new(1, 1, 1);
    const double AWarm = 5.36259;

    /// <summary>換算単位の圧力浴の条件 (P₀*、τ_p*、κ*)</summary>
    static BarostatConditions Barostat(LennardJonesScale scale, double pressure = 0.10, double tau = 2, double kappa = 0.02)
        => new(pressure * scale.PressureEvPerA3, tau * scale.TimeFs, kappa / scale.PressureEvPerA3);

    static ThermostatConditions Thermostat(LennardJonesScale scale, double temperature = 0.30, double tau = 0.5) => new(temperature * scale.TemperatureK, tau * scale.TimeFs);

    /// <summary>codex2 I20-D D68・I20-P P72 の二原子 (L* = 8、x* = 2・3.2、v* = ±0.5、Δt* = 0.002、T₀* = 0.30、τ_T* = 0.5) に圧力浴 (P₀* = 0.10、τ_p* = 2、κ* = 0.02) を足したもの</summary>
    //static EnsembleStepper TwoAtoms(LennardJonesScale scale, ulong seed, bool verlet, double pressure = 0.10, Func<IForceProvider, IForceProvider>? wrap = null, // 261216Cl 変更前 (M4c)
    //    double tauP = 2, double kappa = 0.02)
    static EnsembleStepper TwoAtoms(LennardJonesScale scale, ulong seed, bool verlet, double pressure = 0.10, Func<IForceProvider, IForceProvider>? wrap = null,
        double tauP = 2, double kappa = 0.02, VerletList? list = null) // 261216Cl 変更 (M4c): 近接リストを渡せる
    {
        var lj = new LennardJonesTS(scale);
        var (sigma, tau) = (scale.SigmaA, scale.TimeFs);
        var cell = Cell.Create(Matrix3d.Diagonal(8 * sigma, 8 * sigma, 8 * sigma));
        Vec3d[] r = [new(2 * sigma, 0, 0), new(3.2 * sigma, 0, 0)];
        Vec3d[] v = [new(0.5 * sigma / tau, 0, 0), new(-0.5 * sigma / tau, 0, 0)];
        return new EnsembleStepper(wrap is null ? lj : wrap(lj), cell, r, v, [scale.MassU, scale.MassU], 0.002 * tau, verlet ? list ?? new VerletList(lj.CutoffA, 0.3 * sigma) : null,
            thermostat: Thermostat(scale), randomSeed: seed, barostat: Barostat(scale, pressure, tauP, kappa));
    }

    /// <summary>FCC nc³ の Ar (a = 5.36259 Å) を系列 0 の初期速度で始めた NPT。
    /// 261216Cl 追加 (M4d): 格子定数 a と、初速度の温度を合わせるか (exactTemperature) を選べる。261216Cl 追加 (M5a-1): 実行の守り (LJ の停止の距離・1 歩の移動の上限、σ 単位)</summary>
    //static EnsembleStepper ArFcc(int nc, ulong seed, double temperature = 0.30, double pressure = 0.10) // 261216Cl 変更前 (M4c)
    //static EnsembleStepper ArFcc(int nc, ulong seed, double temperature = 0.30, double pressure = 0.10, bool allPairs = false, VerletList? list = null) // 261216Cl 変更前 (M4d)
    static EnsembleStepper ArFcc(int nc, ulong seed, double temperature = 0.30, double pressure = 0.10, bool allPairs = false, VerletList? list = null,
        double a = AWarm, bool exactTemperature = true, double stopInSigma = LennardJonesTS.OverlapDistanceInSigma, double maxDriftInSigma = double.PositiveInfinity)
        // 261216Cl 変更 (M4c): 近接の方式を選ぶ。(M4d): 格子定数と初速度の温度合わせ。(M5a-1): stopInSigma・maxDriftInSigma を追加
    {
        var lattice = FccLattice.Build(a, nc, nc, nc);
        var n = lattice.PositionsA.Length;
        var masses = Enumerable.Repeat(ArScale.MassU, n).ToArray();
        var v = new Vec3d[n];
        var random = RandomStream.Create(seed, RandomStreams.InitialVelocity);
        InitialVelocities.Generate(v, masses, temperature * ArScale.TemperatureK, ref random, exactTemperature: exactTemperature);
        //var lj = new LennardJonesTS(ArScale); // 261216Cl 変更前 (M5a-1)
        var lj = new LennardJonesTS(ArScale, stopDistanceInSigma: stopInSigma);
        //return new EnsembleStepper(lj, lattice.Cell, lattice.PositionsA, v, masses, 0.002 * ArScale.TimeFs, new VerletList(lj.CutoffA, 0.3 * ArScale.SigmaA), // 261216Cl 変更前 (M4c)
        return new EnsembleStepper(lj, lattice.Cell, lattice.PositionsA, v, masses, 0.002 * ArScale.TimeFs, allPairs ? null : list ?? new VerletList(lj.CutoffA, 0.3 * ArScale.SigmaA),
            thermostat: Thermostat(ArScale, temperature), randomSeed: seed, barostat: Barostat(ArScale, pressure), maxDriftA: maxDriftInSigma * ArScale.SigmaA);
    }

    static void Advance(EnsembleStepper s, int steps)
    {
        for (var k = 0; k < steps; k++)
            Assert.True(s.TryAdvance(out var failure), failure?.Message);
    }

    //static double[] State(EnsembleStepper s) => [.. s.X, .. s.Y, .. s.Z, .. s.Vx, .. s.Vy, .. s.Vz, .. s.Fx, s.KineticEv, s.PotentialEv, s.ThermostatWorkEv, s.BarostatWorkEv,
    //    s.EffectiveEnergyDriftEv, s.Cell.VolumeA3, s.Cell.H.M00]; // 261216Cl 変更前 (I21-D D78)
    static double[] State(EnsembleStepper s) => [.. s.X, .. s.Y, .. s.Z, .. s.Vx, .. s.Vy, .. s.Vz, .. s.Fx, .. s.Fy, .. s.Fz, .. Images(s.ImageX), .. Images(s.ImageY), .. Images(s.ImageZ),
        s.KineticEv, s.PotentialEv, s.VirialEv ?? double.NaN, s.PressureEvPerA3 ?? double.NaN, s.ThermostatWorkEv, s.BarostatWorkEv, s.EffectiveEnergyDriftEv, s.Cell.VolumeA3, s.Cell.H.M00]; // 261216Cl 変更 (I21-D D78)

    static double[] Images(ReadOnlySpan<int> images) // 261216Cl 追加 (I21-D D78)
    {
        var result = new double[images.Length];
        for (var i = 0; i < images.Length; i++) result[i] = images[i];
        return result;
    }

    /// <summary>codex2 I20-P P72 (mpmath 70 桁) と I20-D D68 (十進 62 桁) の独立な二原子の 1 歩。seed 14 は膨張して両方の系列に予備の正規乱数が残り、seed 261216 は収縮する。
    /// 2 つの尺度 (σ = ε = m = 1 と Ar) で。seed 14 は近接リストあり (セルが変わるので作り直す)、261216 は全対</summary>
    [Theory]
    [InlineData(14UL, false)]
    [InlineData(14UL, true)]
    [InlineData(261216UL, false)]
    [InlineData(261216UL, true)]
    public void TwoAtomNptStepHasKnownValues(ulong seed, bool argon)
    {
        var e = seed == 14 ? Seed14 : Seed261216;
        var scale = argon ? ArScale : Unit;
        var (sigma, tau, energy, pressureUnit) = (scale.SigmaA, scale.TimeFs, scale.EpsilonEv, scale.PressureEvPerA3);
        var root = Math.Pow(sigma, 1.5); // y = √V の単位
        var s = TwoAtoms(scale, seed, verlet: seed == 14);
        var h0 = s.EffectiveEnergyEv;
        Assert.True(s.TryAdvance(out var failure), failure?.Message);
        var t = s.LastThermostatStep!.Value;
        var b = s.LastBarostatStep!.Value;
        Near.Relative(e.KineticA, t.KineticAfterFirstEv / energy, 1e-12, "Kₐ");
        Near.Relative(e.Alpha1, t.FirstScale, 1e-12, "α₁");
        Near.Relative(e.KineticHalf, b.KineticHalfEv / energy, 1e-12, "Kʰ");
        Near.Absolute(e.PressureHalf, b.PressureBeforeEvPerA3 / pressureUnit, 1e-13, "Pʰ");
        Near.Relative(e.Drive, b.Drive * root / energy, 1e-12, "g");
        Near.Absolute(e.Noise, b.Noise, 1e-12, "R_p");
        Near.Absolute(e.DeltaY, b.SqrtVolumeChange / root, 1e-14, "Δy");
        Near.Absolute(e.LogChange, b.LogVolumeChange, 1e-14, "Δℓ");
        Near.Absolute(e.Scale, b.Scale, 1e-14, "s");
        Near.Absolute(e.Drift, b.DriftFactor, 1e-14, "A");
        Near.Absolute(512, b.VolumeBeforeA3 / (sigma * sigma * sigma), 1e-11, "Vⁿ");
        Near.Absolute(e.Volume, b.VolumeAfterA3 / (sigma * sigma * sigma), 1e-11, "V′");
        Assert.Equal(s.Cell.VolumeA3, b.VolumeAfterA3);
        Near.Absolute(8 * e.Scale, s.Cell.H.M00 / sigma, 1e-13, "L′");
        Near.Relative(e.KineticHalfAfter, b.KineticHalfAfterEv / energy, 1e-12, "Kʰ′");
        Near.Relative(b.KineticHalfEv / (b.Scale * b.Scale), b.KineticHalfAfterEv, 1e-12, "Kʰ′ = Kʰ/s²");
        Near.Relative(e.Potential, s.PotentialEv / energy, 1e-12, "U′");
        Near.Relative(e.Force, s.Fx[0] / scale.ForceEvPerA, 1e-12, "F₁ₓ′");
        Near.Relative(e.Virial, s.VirialEv!.Value / energy, 1e-12, "W′");
        Near.Absolute(e.PressureHalfAfter, b.PressureAfterEvPerA3 / pressureUnit, 1e-13, "Pʰ′");
        Near.Relative(e.DriveAfter, b.DriveAfter * root / energy, 1e-12, "g′");
        Near.Relative(e.KineticB, t.KineticBeforeSecondEv / energy, 1e-12, "K_b");
        Near.Relative(e.Alpha2, t.SecondScale, 1e-12, "α₂");
        Near.Relative(e.Kinetic, s.KineticEv / energy, 1e-12, "Kⁿ⁺¹");
        Near.Relative(e.Velocity, s.Vx[0] * tau / sigma, 1e-12, "v₁ₓ′");
        Assert.Equal(-s.Vx[0], s.Vx[1]);
        Near.Relative(e.X1, s.X[0] / sigma, 1e-12, "x₁′");
        Near.Relative(e.X2, s.X[1] / sigma, 1e-12, "x₂′");
        Near.Relative(e.Temperature, s.TemperatureK / scale.TemperatureK, 1e-12, "Tⁿ⁺¹");
        Near.Absolute(e.Pressure, s.PressureEvPerA3!.Value / pressureUnit, 1e-13, "Pⁿ⁺¹");
        Near.Absolute(e.ThermostatWork, s.ThermostatWorkEv / energy, 1e-12, "ΔQ_T");
        Near.Absolute(e.BarostatWork, s.BarostatWorkEv / energy, 1e-12, "ΔQ_P");
        Assert.Equal(s.BarostatWorkEv, b.WorkEv);
        Near.Absolute(e.EffectiveChange, s.EffectiveEnergyDriftEv / energy, 1e-12, "ΔH_eff (累計)");
        Near.Absolute(e.EffectiveChange, (s.EffectiveEnergyEv - h0) / energy, 1e-12, "ΔH_eff (公開の差)");
        // 逆向きの遷移の正規乱数 R_back = (−Δy − a·g′)/b (試験の側で係数を作る)
        var theta = PhysicalConstants.BoltzmannEvPerK * s.Thermostat!.TargetTemperatureK;
        var a = s.Barostat!.CompressibilityA3PerEv * s.TimeStepFs / (4 * s.Barostat.TimeConstantFs);
        var back = (-b.SqrtVolumeChange - a * b.DriveAfter) / Math.Sqrt(2 * theta * a);
        Near.Absolute(e.NoiseBack, back, 1e-10, "R_back");
        Near.Absolute(b.WorkEv / energy, 0.5 * theta * (b.Noise * b.Noise - back * back + b.LogVolumeChange) / energy, 1e-12, "ΔQ_P (逆向きの遷移から)");
        // 乱数: 系列 2 は NextNormal 1 回 (整数 2 個、予備が残る)、系列 1 は M3 と同じ位置
        var barostatState = s.BarostatRandomState;
        Assert.True(barostatState.HasSpareNormal);
        Near.Absolute(e.Spare, barostatState.SpareNormal, 1e-12, "系列 2 の予備");
        var reference = RandomStream.Create(seed, RandomStreams.Barostat);
        Assert.Equal(e.FirstInteger, reference.NextUInt64());
        reference.NextUInt64();
        var after = RandomStream.FromState(barostatState);
        Assert.Equal(barostatState.SpareNormal, after.NextNormal());
        Assert.Equal(e.NextInteger, after.NextUInt64());
        var thermostatRandom = RandomStream.FromState(s.ThermostatRandomState);
        Assert.Equal(seed == 14, thermostatRandom.HasSpareNormal);
        if (thermostatRandom.HasSpareNormal) thermostatRandom.NextNormal();
        Assert.Equal(e.ThermostatNext, thermostatRandom.NextUInt64());
    }

    /// <summary>二原子の 1 歩の期待値 (換算単位)</summary>
    sealed record Expected(double KineticA, double Alpha1, double KineticHalf, double PressureHalf, double Drive, double Noise, double DeltaY, double LogChange, double Scale,
        double Drift, double Volume, double X1, double X2, double KineticHalfAfter, double Potential, double Force, double Virial, double PressureHalfAfter, double DriveAfter,
        double KineticB, double Alpha2, double Kinetic, double Velocity, double Temperature, double Pressure, double ThermostatWork, double NoiseBack, double BarostatWork,
        double EffectiveChange, double Spare, ulong FirstInteger, ulong NextInteger, ulong ThermostatNext);

    static readonly Expected Seed14 = new(0.2381951293189587, 0.9761047675715116, 0.2403588653221488, -0.001414918151056899, -4.576257033490577, 0.2309470842923429,
        0.000377130798686777, 0.000033333690357943, 1.0000111112918493, 1.0000000000617297, 512.0170671339170, 2.001002750738015, 3.199055027979601, 0.2403535240161699,
        -0.8789377050964366, 2.192544145536942, -2.626782506513241, -0.001397137970741120, -4.575529095320618, 0.2425081586427886, 1.008739139466338, 0.2467653048515568,
        0.4967547733555832, 0.1645102032343712, -0.001388789576065818, -0.007547724472273176, -0.2045281533671677, 0.001730718587056317, -2.845208903648779e-7,
        -1.938997034584355, 0x260A65C629906D87UL, 0xFE401D1CE40018B9UL, 0xE5B8D6C0C5222D7CUL);

    static readonly Expected Seed261216 = new(0.2458765547212432, 0.9917188204753264, 0.2480748242212858, -0.001404871329573647, -4.575802366252166, -0.8020721876640230,
        -0.001412108792203268, -0.000124817857635882, 0.9999583949129703, 1.0000000008655276, 511.9360972450759, 2.000912932033963, 3.198870721513483, 0.2480954678589006,
        -0.8791448283916459, 2.191584939565457, -2.625426249658444, -0.001386393943436087, -4.574679010514103, 0.2502834919954283, 1.007174204279921, 0.2538875436872335,
        0.5038725470664516, 0.1692583624581557, -0.001378851236628861, -0.0005193935869516403, 0.8284873520944763, -0.006479447432100137, -3.227306970333289e-7,
        -0.6781946050391542, 0x93754163AA2F0C95UL, 0x155CF562C22C56DFUL, 0xCB89456F58DE6A82UL);

    /// <summary>I20-P P70 の 1 歩の恒等式 ΔH_eff = (K_b + Uⁿ⁺¹) − (Kₐ + Uⁿ) + P₀(Vⁿ⁺¹ − Vⁿ) − ΔQ_P と、逆向きの遷移からの ΔQ_P を、256 原子の Ar の各歩で。
    /// 途中で目標温度 (20 歩目) と目標圧力 (40 歩目) を変える: 新しい温度が熱浴と圧力浴の両方に入ること (D70 ChangedTemperatureFeedsBothBaths)、
    /// 圧力の変更の跳び ΔP₀·V を漂いに数えないこと (D70 ChangedPressureDoesNotAddVolumeTimesDeltaP)。中間量の圧力・体積の出所も確かめる</summary>
    [Fact]
    public void EveryStepSatisfiesTheEffectiveEnergyIdentity()
    {
        var s = ArFcc(4, 261216);
        var energy = ArScale.EpsilonEv;
        var tolerance = 1e-12 * s.AtomCount * energy;
        for (var step = 1; step <= 60; step++)
        {
            if (step == 21) s.SetThermostat(Thermostat(ArScale, 0.35));
            if (step == 41) s.SetBarostat(Barostat(ArScale, 0.20));
            var (u0, v0, w0, e0, qt0, qp0, drift0) = (s.PotentialEv, s.Cell.VolumeA3, s.VirialEv!.Value, s.TotalEnergyEv, s.ThermostatWorkEv, s.BarostatWorkEv, s.EffectiveEnergyDriftEv);
            var length = s.Cell.H.M00;
            Assert.True(s.TryAdvance(out var failure), failure?.Message);
            var t = s.LastThermostatStep!.Value;
            var b = s.LastBarostatStep!.Value;
            var target = s.Barostat!.TargetPressureEvPerA3;
            var identity = (t.KineticBeforeSecondEv + s.PotentialEv) - (t.KineticAfterFirstEv + u0) + target * (s.Cell.VolumeA3 - v0) - b.WorkEv;
            var before = e0 + target * v0 - qt0 - qp0; // 前の完成状態を、この歩の P₀ で測る
            Near.Absolute(identity, s.EffectiveEnergyEv - before, tolerance, $"歩 {step} の ΔH_eff");
            Near.Absolute(identity, s.EffectiveEnergyDriftEv - drift0, tolerance, $"歩 {step} の漂いの増分");
            var theta = PhysicalConstants.BoltzmannEvPerK * s.Thermostat!.TargetTemperatureK;
            var a = s.Barostat.CompressibilityA3PerEv * s.TimeStepFs / (4 * s.Barostat.TimeConstantFs);
            var back = (-b.SqrtVolumeChange - a * b.DriveAfter) / Math.Sqrt(2 * theta * a);
            Near.Absolute(b.WorkEv, 0.5 * theta * (b.Noise * b.Noise - back * back + b.LogVolumeChange), 1e-12 * energy, $"歩 {step} の ΔQ_P (逆向き)");
            Near.Absolute(b.WorkEv, s.BarostatWorkEv - qp0, 1e-15 * energy + 1e-15 * Math.Abs(qp0), $"歩 {step} の Q_P の増分");
            Assert.Equal(v0, b.VolumeBeforeA3);
            Assert.Equal(s.Cell.VolumeA3, b.VolumeAfterA3);
            Near.Relative((2 * b.KineticHalfEv + w0) / (3 * v0), b.PressureBeforeEvPerA3, 1e-14, "Pʰ (古いセル・古い W)");
            Near.Relative((2 * b.KineticHalfAfterEv + s.VirialEv!.Value) / (3 * s.Cell.VolumeA3), b.PressureAfterEvPerA3, 1e-14, "Pʰ′ (新しいセル・新しい W)");
            Near.Relative((2 * s.KineticEv + s.VirialEv.Value) / (3 * s.Cell.VolumeA3), s.PressureEvPerA3!.Value, 1e-14, "Pⁿ⁺¹ (段 10 の後の K)");
            Near.Relative(b.KineticHalfEv / (b.Scale * b.Scale), b.KineticHalfAfterEv, 1e-12, "Kʰ′ = Kʰ/s²");
            Assert.Equal(b.Scale * length, s.Cell.H.M00); // H′ = s·H
        }
        output.WriteLine($"V/V₀ {s.Cell.VolumeA3 / Math.Pow(4 * AWarm, 3):F6}, drift {s.EffectiveEnergyDriftEv / energy:E3} ε, H_eff {s.EffectiveEnergyEv / energy:F6} ε");
        // 速度 Verlet の有界な揺らぎ (1 原子あたり 10⁻⁵ ε ほど)。上限は M3 の有効エネルギーの CI の幅の上限 1.5×10⁻⁴ (I16-P P53)
        Assert.True(Math.Abs(s.EffectiveEnergyDriftEv) < 1.5e-4 * s.AtomCount * energy, $"drift {s.EffectiveEnergyDriftEv / energy} ε");
    }

    /// <summary>I20-D D60: NPT を 1 歩確定した後に圧力浴を止めた NVT の歩は、最後に確定したセル (同じ参照) を保つ。奇数・偶数の歩でセルが入れ替わる誤り
    /// (段 1 でセルを写さないと、試行の側に残った 2 歩前のセルが確定する) を捕まえる。圧力浴の乱数・仕事も NVT の間は進まず、再開の歩は予備の正規乱数から使う</summary>
    [Fact]
    public void LeavingNptKeepsTheLastCommittedCell()
    {
        var s = TwoAtoms(Unit, 14, verlet: true);
        var initial = s.Cell;
        Advance(s, 1);
        var committed = s.Cell;
        Assert.NotEqual(initial.VolumeA3, committed.VolumeA3);
        var (random, work) = (s.BarostatRandomState, s.BarostatWorkEv);
        Assert.True(random.HasSpareNormal);
        var barostat = s.Barostat;
        s.SetBarostat(null);
        Assert.Same(barostat, s.Barostat); // 要求だけ変わる
        for (var k = 0; k < 4; k++)
        {
            Advance(s, 1);
            Assert.Same(committed, s.Cell);
            Assert.Null(s.Barostat);
            Assert.Null(s.LastBarostatStep);
            Assert.Equal(random, s.BarostatRandomState);
            Assert.Equal(work, s.BarostatWorkEv);
        }
        s.SetBarostat(barostat);
        Advance(s, 1);
        var resumed = s.LastBarostatStep!.Value;
        Assert.Equal(random.SpareNormal, resumed.Noise);
        Assert.Equal(committed.VolumeA3, resumed.VolumeBeforeA3);
        Assert.NotSame(committed, s.Cell);
    }

    /// <summary>I20-D D60・I20-P P76 §8.3: NPT の歩を段 8 で失敗させると、セル・両方の乱数 (予備ごと)・両方の仕事・漂い・中間量がすべて n のまま。
    /// その後に圧力浴を止めても試行の側のセルは生き返らない。失敗しなかった参照と、やり直した歩が一致する</summary>
    [Fact]
    public void FailedNptStepRollsBackCellAndBothRandomStreams()
    {
        FailingProvider? failing = null;
        var s = TwoAtoms(Unit, 14, verlet: true, wrap: lj => failing = new FailingProvider(lj));
        var reference = TwoAtoms(Unit, 14, verlet: true);
        Advance(s, 1);
        Advance(reference, 2);
        var (cell, thermostatRandom, barostatRandom, state, thermostatStep, barostatStep) = (s.Cell, s.ThermostatRandomState, s.BarostatRandomState, State(s), s.LastThermostatStep, s.LastBarostatStep);
        Assert.True(thermostatRandom.HasSpareNormal);
        Assert.True(barostatRandom.HasSpareNormal);
        failing!.FailAt = failing.Calls;
        Assert.False(s.TryAdvance(out var failure));
        Assert.Equal((StepStage.Forces, StepFailureKind.ForceEvaluation, 2L), (failure.Stage, failure.Kind, failure.AttemptedStep));
        Assert.Same(cell, s.Cell);
        Assert.Equal(thermostatRandom, s.ThermostatRandomState);
        Assert.Equal(barostatRandom, s.BarostatRandomState);
        Assert.Equal(state, State(s));
        Assert.Equal((thermostatStep, barostatStep), (s.LastThermostatStep, s.LastBarostatStep));
        Advance(s, 1);
        Assert.Equal(State(reference), State(s));
        Assert.Equal(reference.BarostatRandomState, s.BarostatRandomState);
        Assert.Equal(reference.ThermostatRandomState, s.ThermostatRandomState);
        // 失敗した NPT の後に NVT へ: 試行の側の (失敗した歩の) セルが確定しない
        var committed = s.Cell;
        failing.FailAt = failing.Calls;
        Assert.False(s.TryAdvance(out _));
        s.SetBarostat(null);
        Advance(s, 3);
        Assert.Same(committed, s.Cell);
    }

    /// <summary>261216Cl 追加 (M4c、codex2 I20-P P75 §7.3): 同じ seed の 256 原子の Ar の NPT 300 歩を、全対・毎歩作り直し (<see cref="VerletList.AllowCellChange"/> = false、M4b の動作)・
    /// 伸縮での再使用の 3 つで走らせ、毎歩の状態 (位置・速度・力・像・K・U・W・P・仕事・体積) と両系列が丸めの内で一致する。再使用は作り直しを大きく減らす</summary>
    [Fact]
    public void ScaledReuseMatchesRebuildingAndAllPairs()
    {
        var lj = new LennardJonesTS(ArScale);
        var (rebuild, reuse) = (new VerletList(lj.CutoffA, 0.3 * ArScale.SigmaA) { AllowCellChange = false }, new VerletList(lj.CutoffA, 0.3 * ArScale.SigmaA));
        var steppers = new[] { ArFcc(4, 261216, allPairs: true), ArFcc(4, 261216, list: rebuild), ArFcc(4, 261216, list: reuse) };
        for (var k = 0; k < 300; k++)
        {
            foreach (var s in steppers) Advance(s, 1);
            var reference = State(steppers[0]);
            for (var j = 1; j < 3; j++)
            {
                var state = State(steppers[j]);
                for (var q = 0; q < reference.Length; q++)
                    Assert.True(Math.Abs(reference[q] - state[q]) <= 1e-9 * Math.Max(1, Math.Abs(reference[q])), $"step {k + 1}, way {j}, item {q}: {reference[q]} vs {state[q]}");
                Assert.Equal(steppers[0].BarostatRandomState, steppers[j].BarostatRandomState);
                Assert.Equal(steppers[0].ThermostatRandomState, steppers[j].ThermostatRandomState);
                Assert.Equal(steppers[0].PairsWithinCutoff, steppers[j].PairsWithinCutoff); // 261216Cl 追加 (I24-P P103)
            }
        }
        output.WriteLine($"generations: rebuild every cell change {rebuild.Generation}, scaled reuse {reuse.Generation}");
        Assert.Equal(301, rebuild.Generation);
        Assert.InRange(reuse.Generation, 2, 30);
        // 圧力浴を止めた NVT でも、再使用のリストは作ったときのセルを基準に伸縮の判定を続ける (codex2 I22-P P92 §6.3)
        foreach (var s in steppers) s.SetBarostat(null);
        for (var k = 0; k < 100; k++)
        {
            foreach (var s in steppers) Advance(s, 1);
            var reference = State(steppers[0]);
            for (var j = 1; j < 3; j++)
            {
                var state = State(steppers[j]);
                for (var q = 0; q < reference.Length; q++)
                    Assert.True(Math.Abs(reference[q] - state[q]) <= 1e-9 * Math.Max(1, Math.Abs(reference[q])), $"NVT step {k + 1}, way {j}, item {q}: {reference[q]} vs {state[q]}");
                Assert.Equal(steppers[0].BarostatRandomState, steppers[j].BarostatRandomState); // 261216Cl 追加 (I23-D D93): NVT でも両方の乱数の系列と対の数
                Assert.Equal(steppers[0].ThermostatRandomState, steppers[j].ThermostatRandomState);
                Assert.Equal(steppers[0].PairsWithinCutoff, steppers[j].PairsWithinCutoff);
            }
        }
    }

    /// <summary>261216Cl 追加 (M4c、codex2 I22-D D86): 伸縮で作り直した歩を段 8 で失敗させると、近接リストは作る前の基準 (世代・作った歩・対の数) のまま。
    /// やり直すと失敗しなかった参照と一致する (毎歩作り直すリストで)</summary>
    [Fact]
    public void FailedStepAfterARebuildKeepsTheListBase()
    {
        FailingProvider? failing = null;
        var list = new VerletList(2.5, 0.3) { AllowCellChange = false };
        var s = TwoAtoms(Unit, 14, verlet: true, wrap: lj => failing = new FailingProvider(lj), list: list);
        var reference = TwoAtoms(Unit, 14, verlet: true);
        Advance(s, 1);
        Advance(reference, 2);
        var (generation, built, pairs, state) = (list.Generation, list.BuiltAtStep, list.PairCount, State(s));
        failing!.FailAt = failing.Calls;
        Assert.False(s.TryAdvance(out var failure));
        Assert.Equal(StepStage.Forces, failure.Stage);
        Assert.Equal((generation, built, pairs), (list.Generation, list.BuiltAtStep, list.PairCount));
        Assert.Equal(state, State(s));
        Advance(s, 1);
        Assert.Equal(State(reference), State(s));
        Assert.Equal(generation + 1, list.Generation);
    }

    /// <summary>261216Cl 追加 (M4c、codex2 I22-D D84・I22-P P90 §4.3): 固定セルの NVE でも、折り返しで分率の最大が増えると作り直した直後の skin の余裕が足りなくなる
    /// (skin 7.7·10⁻¹² Å、辺 10 Å、y 方向に ±0.001 Å/fs で 1 原子が面を越える)。近接リストの ArgumentException でなく段 7 の NeighborSkinTooSmall で、n のまま</summary>
    [Fact]
    public void TinySkinFailsAsANumericalNeighborFailure()
    {
        var lj = new LennardJonesTS(Unit);
        var list = new VerletList(lj.CutoffA, 7.7e-12);
        var s = new EnsembleStepper(lj, Cell.Create(Matrix3d.Diagonal(10, 10, 10)), [new(2, 0, 0), new(3.2, 0, 0)], [new(0, 0.001, 0), new(0, -0.001, 0)], [40, 40], 1, list);
        var state = State(s);
        Assert.False(s.TryAdvance(out var failure));
        output.WriteLine(failure.Message);
        Assert.Equal((StepStage.Neighbors, StepFailureKind.NeighborSkinTooSmall, 7.7e-12), (failure.Stage, failure.Kind, failure.Value));
        Assert.Equal(state, State(s));
        Assert.Equal(1, list.Generation);
    }

    /// <summary>261216Cl 追加 (M4c、codex2 I23-D D87): リストの保証の半径 r_c (力場の 2.5 以上でよい) が 2.6〜3.0 のとき、P₀* = 50,000 の二原子で縮んだセル (L′ ≈ 5.04) は
    /// 力場の幅は通るが r_c の像が作れない。再使用の判定がそこで ArgumentException を投げず、作り直しの幅の不足として段 7 の CellTooSmallForNeighborList (Value = r_c + skin) になる。
    /// 再使用を切ったリストでも同じ。n のまま繰り返しても同じ失敗で、圧力浴を外せば同じ n から進む。
    /// 既定の P₀* = 0.10 でも、r_c = 3.9999・skin 5·10⁻⁶ のリストは L′ ≈ 7.99967 で同じ経路に入る (I23-P P94)</summary>
    [Theory]
    [InlineData(2.6, 0.3, 50_000.0, true)]
    [InlineData(2.6, 0.3, 50_000.0, false)]
    [InlineData(2.8, 0.3, 50_000.0, true)]
    [InlineData(3.0, 0.3, 50_000.0, true)]
    [InlineData(3.0, 0.3, 50_000.0, false)]
    [InlineData(3.9999, 0.000005, 0.10, true)]
    public void ListCutoffAboveTheForceRangeFailsAtTheNeighborStage(double cutoff, double skin, double pressure, bool allowCellChange)
    {
        var list = new VerletList(cutoff, skin) { AllowCellChange = allowCellChange };
        var s = TwoAtoms(Unit, 261216, verlet: true, pressure: pressure, list: list);
        var state = State(s);
        Assert.False(s.TryAdvance(out var failure));
        Assert.Equal((StepStage.Neighbors, StepFailureKind.CellTooSmallForNeighborList, 1L), (failure.Stage, failure.Kind, failure.AttemptedStep));
        Assert.Equal(cutoff + skin, failure.Value, 12);
        Assert.Equal((0L, 1L), (s.Step, list.Generation));
        Assert.Equal(state, State(s));
        Assert.False(s.TryAdvance(out var again));
        Assert.Equal(failure, again);
        s.SetBaths(Thermostat(Unit), null);
        Advance(s, 1);
        Assert.Equal(1L, s.Step);
    }

    /// <summary>261216Cl 追加 (M4c、codex2 I23-D D90): 固定セル (辺 5(1 + 1.03·10⁻¹²)) でも、原子 0 (x = 0.00005) が負の側へ動いて折り返されると分率の最大が 0.44 から 1 に増え、
    /// r_c = 2.5 の像の幅に足りなくなる。NVE・NVT とも段 7 の CellTooSmallForForces で n のまま (M4b では力場の ArgumentException まで進みえた)</summary>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void FixedCellWidthIsCheckedAfterWrapping(bool thermostat)
    {
        var lj = new LennardJonesTS(Unit);
        var l = 5 * (1 + 1.03e-12);
        var cell = Cell.Create(Matrix3d.Diagonal(l, l, l));
        Assert.True(RoundingImage.Fits(cell, lj.CutoffA, 0.44));
        Assert.False(RoundingImage.Fits(cell, lj.CutoffA, 1));
        var s = new EnsembleStepper(lj, cell, [new(0.00005, 0, 0), new(2.2, 0, 0)], [new(-0.001, 0, 0), new(0.001, 0, 0)], [40, 40], 1,
            thermostat: thermostat ? new ThermostatConditions(300, 1e8) : null);
        var state = State(s);
        Assert.False(s.TryAdvance(out var failure));
        Assert.Equal((StepStage.Neighbors, StepFailureKind.CellTooSmallForForces, 2.5), (failure.Stage, failure.Kind, failure.Value));
        Assert.Equal(0L, s.Step);
        Assert.Equal(state, State(s));
    }

    /// <summary>261216Cl 追加 (M4d): 静的平衡の格子定数 (r_c = 2.5σ の TS 模型、設計書 §2.2 の入力済みの値)</summary>
    const double AStatic = 5.276399659024653;

    /// <summary>261216Cl 追加 (M5a-1): 試験の実行の守り (σ 単位)。標準の加熱で最短の距離は 0.898σ・1 歩の移動は 0.0089σ まで (I25-D D104・I25-P P109)。
    /// 製品の既定の値は実行条件の層 (M5a-1 の後半) で決める</summary>
    const double GuardStopInSigma = 0.7, GuardDriftInSigma = 0.15;

    /// <summary>261216Cl 追加 (M5a-1): 守りは判定だけで数値を変えない。Ar 256 原子の NPT 300 歩が、守りの有無で状態・乱数まで同じ</summary>
    [Fact]
    public void RunGuardsDoNotChangeTheTrajectory()
    {
        var (plain, guarded) = (ArFcc(4, 261216), ArFcc(4, 261216, stopInSigma: GuardStopInSigma, maxDriftInSigma: GuardDriftInSigma));
        Assert.Equal(GuardDriftInSigma * ArScale.SigmaA, guarded.MaxDriftA);
        Advance(plain, 300);
        Advance(guarded, 300);
        Assert.Equal(State(plain), State(guarded));
        Assert.Equal((plain.ThermostatRandomState, plain.BarostatRandomState), (guarded.ThermostatRandomState, guarded.BarostatRandomState));
    }

    /// <summary>261216Cl 追加 (M5a-1、codex2 I25-D D104 §4.4・I25-P P109 §4): 1 歩の移動の上限を超えた NPT の歩は段 6 で止まり、セル・両方の乱数・仕事・近接リスト・Step は n のまま。
    /// 上限 0.001σ はふつうの熱運動 (0.004σ ほど) でも超える</summary>
    [Fact]
    public void RejectedDriftKeepsBathsCellAndList()
    {
        var list = new VerletList(new LennardJonesTS(ArScale).CutoffA, 0.3 * ArScale.SigmaA);
        var s = ArFcc(4, 261216, list: list, maxDriftInSigma: 0.001);
        var (cell, thermostatRandom, barostatRandom, state) = (s.Cell, s.ThermostatRandomState, s.BarostatRandomState, State(s));
        Assert.False(s.TryAdvance(out var failure));
        Assert.Equal((StepStage.Drift, StepFailureKind.ExcessiveDrift, 1L), (failure.Stage, failure.Kind, failure.AttemptedStep));
        Assert.True(failure.Atom >= 0 && failure.Value > 0.001 * ArScale.SigmaA, $"{failure.Atom} {failure.Value}");
        Assert.Same(cell, s.Cell);
        Assert.Equal((thermostatRandom, barostatRandom), (s.ThermostatRandomState, s.BarostatRandomState));
        Assert.Equal(state, State(s));
        Assert.Equal((0L, 1L), (s.Step, list.Generation));
        Assert.False(s.TryAdvance(out var again));
        Assert.Equal(failure, again);
    }

    /// <summary>261216Cl 追加 (M5a-1、変異 drift_after_scale): 1 歩の移動の上限は、セルの一様な伸縮を除いた A·Δt·‖vʰ‖ (vʰ は 1/s 倍する前) で測る (s·r の分を含めない)。
    /// 自由粒子 2 個の理想気体に極端に強い圧力浴 (κ/τ_p = 8,000 Å³/(eV·fs)、熱浴は τ_T = 10¹² fs でほぼ止める) をかけて 1 歩で s を 1 から大きく離し、
    /// 上限を A·Δt‖v‖ と s·A·Δt‖v‖ の間に置くと進み (s を掛ける誤りでは止まる)、A·Δt‖v‖ の少し下に置くと止まって Value がその移動</summary>
    [Fact]
    public void DriftLimitExcludesTheUniformScaling()
    {
        EnsembleStepper Gas(double maxDrift) => new(new FreeParticles(), Cell.Create(Matrix3d.Diagonal(10, 10, 10)), [new(2, 5, 5), new(7, 5, 5)], [new(0.01, 0, 0), new(-0.01, 0, 0)],
            [40, 40], 1, thermostat: new ThermostatConditions(300, 1e12), randomSeed: 261216, barostat: new BarostatConditions(0, 1, 8000), maxDriftA: maxDrift);
        var reference = Gas(double.PositiveInfinity);
        Advance(reference, 1);
        var info = reference.LastBarostatStep!.Value;
        output.WriteLine($"s = {info.Scale}, A = {info.DriftFactor}");
        Assert.True(Math.Abs(info.Scale - 1) > 0.02, $"s = {info.Scale}");
        var move = info.DriftFactor * 0.01; // Δt = 1、‖vʰ‖ = 0.01 (力は 0。熱浴の倍率は乱数の項 √(Δt/τ_T) ≈ 10⁻⁶ の分だけ 1 から離れ、実測で相対 3·10⁻⁸)
        Assert.True(Gas(0.5 * (move + info.Scale * move)).TryAdvance(out var failure), failure?.Message); // seed 261216 では s ≈ 1.53 で膨らむ
        var tight = Gas(0.999 * move);
        Assert.False(tight.TryAdvance(out var over));
        Assert.Equal(StepFailureKind.ExcessiveDrift, over.Kind);
        Assert.Equal(move, over.Value, 1e-6 * move);
    }

    /// <summary>261216Cl 追加 (M5a-1、codex2 I25-D D104 §4.4・I25-P P109 §4): 停止の距離 0.95σ の LJ で、0.96σ で近づく二原子 (±10 σ/τ) は試行の配置で 0.95σ を割り、
    /// 段 8 の ForceEvaluation (CloseApproach) で n のまま (セル・乱数・状態)。初めから 0.94σ の配置は構築で拒む (計算を始めない)</summary>
    [Fact]
    public void FiniteClosePairIsRejectedBeforeCommit()
    {
        EnsembleStepper Pair(double separation)
        {
            var lj = new LennardJonesTS(Unit, stopDistanceInSigma: 0.95);
            var (sigma, tau) = (Unit.SigmaA, Unit.TimeFs);
            return new EnsembleStepper(lj, Cell.Create(Matrix3d.Diagonal(8 * sigma, 8 * sigma, 8 * sigma)), [new(2 * sigma, 0, 0), new((2 + separation) * sigma, 0, 0)],
                [new(10 * sigma / tau, 0, 0), new(-10 * sigma / tau, 0, 0)], [Unit.MassU, Unit.MassU], 0.002 * tau, new VerletList(lj.CutoffA, 0.3 * sigma),
                thermostat: Thermostat(Unit), randomSeed: 261216, barostat: Barostat(Unit));
        }
        var s = Pair(0.96);
        var (cell, thermostatRandom, barostatRandom, state) = (s.Cell, s.ThermostatRandomState, s.BarostatRandomState, State(s));
        Assert.False(s.TryAdvance(out var failure));
        Assert.Equal((StepStage.Forces, StepFailureKind.ForceEvaluation, ForceFailureKind.CloseApproach), (failure.Stage, failure.Kind, failure.ForceKind));
        Assert.True(Math.Sqrt(failure.Value) < 0.95 * Unit.SigmaA, $"r = {Math.Sqrt(failure.Value)}");
        Assert.Same(cell, s.Cell);
        Assert.Equal((thermostatRandom, barostatRandom), (s.ThermostatRandomState, s.BarostatRandomState));
        Assert.Equal(state, State(s));
        Assert.Equal(0L, s.Step);
        var initial = Assert.Throws<ForceEvaluationException>(() => Pair(0.94));
        Assert.Equal(ForceFailureKind.CloseApproach, initial.Kind);
    }

    /// <summary>261216Cl 追加 (M4d): 1 区間の統計。平均の T・格子定数 (立方の辺/胞の数)・P*、H_eff/(Nε) の SD・最大 − 最小・終点の差・最小二乗の傾きによる区間の変化、
    /// 体積の 1 歩遅れの自己相関、運動量の残差の最大、近接リストの作り直しの回数。終点の差は採った最初の標本 (区間の 1 歩目の後) から最後まで (I25-D D99: 区間の前の状態からだと P74 の 1.88·10⁻⁵)</summary>
    sealed record Segment(double MeanTemperatureK, double MeanLatticeA, double MeanPressure, double EffectiveSd, double EffectiveRange, double EffectiveEndChange,
        double EffectiveTrend, double VolumeLag1, double Momentum, long Rebuilds);

    /// <summary>261216Cl 追加 (M4d): steps 歩を進めながら <see cref="Segment"/> を集める (毎歩)</summary>
    static Segment Collect(EnsembleStepper s, VerletList list, int cells, int steps)
    {
        var scale = (double)s.AtomCount * ArScale.EpsilonEv;
        var (h, v) = (new double[steps], new double[steps]);
        double t = 0, a = 0, p = 0, momentum = 0;
        var generation = list.Generation;
        for (var k = 0; k < steps; k++)
        {
            Advance(s, 1);
            (t, a, p) = (t + s.TemperatureK, a + Math.Cbrt(s.Cell.VolumeA3) / cells, p + s.PressureEvPerA3!.Value / ArScale.PressureEvPerA3);
            (h[k], v[k]) = (s.EffectiveEnergyEv / scale, s.Cell.VolumeA3);
            if (k % 100 == 99) momentum = Math.Max(momentum, EnsembleStepperTests.MomentumResidual(s));
        }
        double hm = h.Average(), vm = v.Average(), km = (steps - 1) / 2.0, hv = 0, sxy = 0, sxx = 0, c0 = 0, c1 = 0;
        for (var k = 0; k < steps; k++)
        {
            (hv, sxy, sxx) = (hv + (h[k] - hm) * (h[k] - hm), sxy + (k - km) * (h[k] - hm), sxx + (k - km) * (k - km));
            c0 += (v[k] - vm) * (v[k] - vm);
            if (k > 0) c1 += (v[k] - vm) * (v[k - 1] - vm);
        }
        return new(t / steps, a / steps, p / steps, Math.Sqrt(hv / steps), h.Max() - h.Min(), h[^1] - h[0], sxy / sxx * (steps - 1), c1 / c0, momentum, list.Generation - generation);
    }

    /// <summary>261216Cl 追加 (M4d、codex2 I20-P P74 §6.1・6.2): LJ の短い NPT。Ar FCC 500 原子を静的平衡の格子 (a₀ = 5.276399659024653 Å) から、
    /// 温度を合わせない系列 0 の初速度 (重心は除く) で始め、T* 0.30・P* 0.10・τ_T* 0.5・τ_p* 2・κ* 0.02・Δt* 0.002・Verlet (skin 0.3σ)。5,000 歩を捨てて 2,000 歩。
    /// 合格: ⟨T⟩/T₀ 0.94〜1.06、ā 5.33〜5.40 Å、⟨P*⟩ −0.20〜0.40 (粗い異常の検出だけ: 正しい式でも 2,000 歩の平均は 0.005 になった。圧力浴の厳密な検査は理想気体と 1 歩の既知値)、
    /// H_eff/(Nε) の SD ≤ 4·10⁻⁵・最大 − 最小 ≤ 1.5·10⁻⁴・終点の差 ≤ 10⁻⁴、運動量の残差 η ≤ 10⁻¹⁰ (P の独立の計算は 1.0006・5.36662 Å・0.0050・6.63·10⁻⁶・4.32·10⁻⁵・1.88·10⁻⁵)。
    /// 体積の 1 歩遅れの自己相関も正であること (強すぎる圧力浴では SCR の離散化が崩れて体積が 1 歩ごとに振動し負になる。I23-P P98)。
    /// 261216Cl 追加 (M5a-1): 実行の守り (停止 <see cref="GuardStopInSigma"/>σ・1 歩 <see cref="GuardDriftInSigma"/>σ) をつけて走らせる (守りは数値を変えない)</summary>
    [Fact]
    public void LennardJonesNptShortRun()
    {
        var lj = new LennardJonesTS(ArScale);
        var list = new VerletList(lj.CutoffA, 0.3 * ArScale.SigmaA);
        var s = ArFcc(5, 261216, list: list, a: AStatic, exactTemperature: false, stopInSigma: GuardStopInSigma, maxDriftInSigma: GuardDriftInSigma);
        Advance(s, 5000);
        var r = Collect(s, list, 5, 2000);
        output.WriteLine($"{r}");
        Assert.InRange(r.MeanTemperatureK / (0.30 * ArScale.TemperatureK), 0.94, 1.06);
        Assert.InRange(r.MeanLatticeA, 5.33, 5.40);
        Assert.InRange(r.MeanPressure, -0.20, 0.40);
        Assert.True(r.EffectiveSd <= 4e-5, $"SD {r.EffectiveSd:E3}");
        Assert.True(r.EffectiveRange <= 1.5e-4, $"range {r.EffectiveRange:E3}");
        Assert.True(Math.Abs(r.EffectiveEndChange) <= 1e-4, $"end {r.EffectiveEndChange:E3}");
        Assert.True(r.Momentum <= 1e-10, $"momentum {r.Momentum:E3}");
        Assert.True(r.VolumeLag1 > 0, $"volume lag-1 correlation {r.VolumeLag1}");
    }

    /// <summary>261216Cl 追加 (M4d、設計書 §2.2・codex2 I20-P P74 §6.3、LongRunning): 標準の加熱実験。上の短い NPT と同じ系・条件で、35.94 K (T* 0.30) に 10,000 歩の平衡化 + 40,000 歩の統計、
    /// 熱浴の目標を 59.90 K (T* 0.50) に変えて (圧力浴は熱浴の目標を使う) 同じ系列のまま 10,000 + 40,000 歩。
    /// 合格の初期案: 平均温度が目標から 2 % 以内、ā は低温 5.35〜5.38 Å・高温 5.42〜5.46 Å、伸び 0.9〜2.0 %、各統計区間の H_eff/(Nε) の回帰の変化 5·10⁻⁴ 以内
    /// (TS 模型の予備参照値は 5.36259 → 5.44079 Å・+1.458 %。正式な参照値への一致は設計書 §3 の 8 系列の試験に残す)</summary>
    [Fact]
    [Trait("Category", "LongRunning")]
    public void StandardHeatingExperiment()
    {
        var lj = new LennardJonesTS(ArScale);
        var list = new VerletList(lj.CutoffA, 0.3 * ArScale.SigmaA);
        var s = ArFcc(5, 261216, list: list, a: AStatic, exactTemperature: false, stopInSigma: GuardStopInSigma, maxDriftInSigma: GuardDriftInSigma); // 261216Cl 変更 (M5a-1): 守りをつけて 100,000 歩で止まらない
        Advance(s, 10_000);
        var low = Collect(s, list, 5, 40_000);
        s.SetThermostat(Thermostat(ArScale, 0.50));
        Advance(s, 10_000);
        var high = Collect(s, list, 5, 40_000);
        var expansion = high.MeanLatticeA / low.MeanLatticeA - 1;
        output.WriteLine($"low {low}");
        output.WriteLine($"high {high}");
        output.WriteLine($"expansion {expansion:P3}");
        Assert.InRange(low.MeanTemperatureK / (0.30 * ArScale.TemperatureK), 0.98, 1.02);
        Assert.InRange(high.MeanTemperatureK / (0.50 * ArScale.TemperatureK), 0.98, 1.02);
        Assert.InRange(low.MeanLatticeA, 5.35, 5.38);
        Assert.InRange(high.MeanLatticeA, 5.42, 5.46);
        Assert.InRange(expansion, 0.009, 0.020);
        Assert.True(Math.Abs(low.EffectiveTrend) <= 5e-4, $"low trend {low.EffectiveTrend:E3}");
        Assert.True(Math.Abs(high.EffectiveTrend) <= 5e-4, $"high trend {high.EffectiveTrend:E3}");
        Assert.True(Math.Max(low.Momentum, high.Momentum) <= 1e-10);
        Assert.True(low.VolumeLag1 > 0 && high.VolumeLag1 > 0, $"volume lag-1 correlations {low.VolumeLag1} {high.VolumeLag1}"); // I25-D D100: 高温の側だけの振動も拾う
    }

    /// <summary>I20-D D68: 同じ二原子 (seed 261216) の外圧を極端に大きくした試験専用の入力で、段 5・7 の失敗を作る。
    /// P₀* = 50,000 は L′* ≈ 5.04 で r_c = 2.5 は通るが近接リストの半径 2.8 は通らない (近接リストが無ければ成功する)、60,000 は L′* ≈ 4.34 で力の幅も足りない、
    /// 120,000 は y′ &lt; 0。どれも乱数・セルを n のまま返し、同じ n からやり直せば同じ失敗になる (乱数を引き直さない)</summary>
    [Theory]
    [InlineData(50_000.0, true, StepStage.Neighbors, StepFailureKind.CellTooSmallForNeighborList)]
    [InlineData(60_000.0, true, StepStage.Neighbors, StepFailureKind.CellTooSmallForForces)]
    [InlineData(60_000.0, false, StepStage.Neighbors, StepFailureKind.CellTooSmallForForces)]
    [InlineData(120_000.0, true, StepStage.BarostatVolume, StepFailureKind.BarostatUndefined)]
    public void ExtremePressureFailsAtTheRightStage(double pressure, bool verlet, StepStage stage, StepFailureKind kind)
    {
        var s = TwoAtoms(Unit, 261216, verlet, pressure);
        var (cell, thermostatRandom, barostatRandom, state) = (s.Cell, s.ThermostatRandomState, s.BarostatRandomState, State(s));
        Assert.False(s.TryAdvance(out var failure));
        Assert.Equal((stage, kind, 1L), (failure.Stage, failure.Kind, failure.AttemptedStep));
        if (kind == StepFailureKind.CellTooSmallForNeighborList) Assert.Equal(2.8, failure.Value, 12);
        if (kind == StepFailureKind.CellTooSmallForForces) Assert.Equal(2.5, failure.Value, 12);
        if (kind == StepFailureKind.BarostatUndefined) Assert.True(failure.Value < 0, $"y′ = {failure.Value}");
        Assert.Same(cell, s.Cell);
        Assert.Equal((thermostatRandom, barostatRandom), (s.ThermostatRandomState, s.BarostatRandomState));
        Assert.Equal(state, State(s));
        Assert.Equal(0L, s.Step);
        Assert.False(s.TryAdvance(out var again));
        Assert.Equal(failure, again);
    }

    /// <summary>D68 の 50,000 は近接リストの半径だけが足りない: 全対なら同じ歩が成功し、L′* ≈ 5.039 に縮む (力の幅の判定を近接リストの半径で行う誤りを捕まえる)</summary>
    [Fact]
    public void ExtremePressureWithoutNeighborListShrinksTheCell()
    {
        var s = TwoAtoms(Unit, 261216, verlet: false, pressure: 50_000);
        Advance(s, 1);
        Assert.InRange(s.Cell.H.M00, 5.03, 5.05);
        output.WriteLine($"L′ = {s.Cell.H.M00:R}");
    }

    /// <summary>I20-P P71 の反例のセル (RoundingImageTests の反例 ② の 2 倍: 2·[[A, K, K], [K, A, K], [K, K, A]]、A = 2097156.0825829045、K = 2097152) では、
    /// H′ = s·H の行列式が s³V から 10⁻⁶ ほどずれる。積分器は提案の体積との食い違いで段 6 に止まり、セル・乱数を n のまま返す</summary>
    [Fact]
    public void IllConditionedCellFailsTheVolumeCheck()
    {
        const double a = 2097156.0825829045, k = 2097152;
        var h = Matrix3d.FromColumns(new(2 * a, 2 * k, 2 * k), new(2 * k, 2 * a, 2 * k), new(2 * k, 2 * k, 2 * a));
        var cell = Cell.Create(h);
        Vec3d[] r = [cell.ToCartesian(new Vec3d(0.25, 0.25, 0.25)), cell.ToCartesian(new Vec3d(0.75, 0.5, 0.5))];
        var s = new EnsembleStepper(new FreeParticles(), cell, r, [new(1e-3, 0, 0), new(-1e-3, 0, 0)], [40, 40], 1,
            thermostat: new ThermostatConditions(300, 100), barostat: new BarostatConditions(0, 100, 1000));
        var (random, state) = (s.BarostatRandomState, State(s));
        Assert.False(s.TryAdvance(out var failure));
        Assert.Equal((StepStage.Drift, StepFailureKind.CellUpdateFailed), (failure.Stage, failure.Kind));
        output.WriteLine(failure.Message);
        Assert.Same(cell, s.Cell);
        Assert.Equal(random, s.BarostatRandomState);
        Assert.Equal(state, State(s));
    }

    /// <summary>I20-D D61・D66・I20-P P76: 熱浴と圧力浴の組。圧力浴だけ (NPH) は拒む、熱浴を止めると圧力浴が残るなら拒む、不正な要求は前の要求を消さない、
    /// 両方を一度に変える SetBaths は途中の組を経ない</summary>
    [Fact]
    public void BathCombinationsAreValidated()
    {
        var lj = new LennardJonesTS(Unit);
        var cell = Cell.Create(Matrix3d.Diagonal(8, 8, 8));
        Vec3d[] r = [new(2, 0, 0), new(3.2, 0, 0)];
        Vec3d[] v = [new(0.05, 0, 0), new(-0.05, 0, 0)];
        double[] m = [1, 1];
        var (thermostat, barostat) = (Thermostat(Unit), Barostat(Unit));
        Assert.Throws<ArgumentException>(() => new EnsembleStepper(lj, cell, r, v, m, 0.02, barostat: barostat));
        Assert.Throws<ArgumentException>(() => new EnsembleStepper(lj, cell, r, v, m, 0.02, degreesOfFreedom: 6, thermostat: thermostat, barostat: barostat));
        Assert.Throws<ArgumentException>(() => new EnsembleStepper(new FreeParticles(), cell, [r[0]], [default], [1], 0.02, degreesOfFreedom: 3, thermostat: thermostat, barostat: barostat));

        var s = new EnsembleStepper(lj, cell, r, v, m, 0.02, thermostat: thermostat, barostat: barostat);
        Assert.Throws<ArgumentException>(() => s.SetThermostat(null));
        Assert.Equal((thermostat, barostat), (s.RequestedThermostat, s.RequestedBarostat));
        var other = Barostat(Unit, 0.5);
        s.SetBarostat(other);
        Assert.Throws<ArgumentException>(() => s.SetBaths(null, barostat));
        Assert.Equal((thermostat, other), (s.RequestedThermostat, s.RequestedBarostat));
        s.SetBaths(null, null); // NPT → NVE を一度に
        Assert.Null(s.RequestedThermostat);
        Assert.Null(s.RequestedBarostat);
        Assert.Throws<ArgumentException>(() => s.SetBarostat(barostat));
        Assert.Null(s.RequestedThermostat);
        Assert.Null(s.RequestedBarostat);
        s.SetBaths(thermostat, barostat);
        Assert.Equal((thermostat, barostat), (s.RequestedThermostat, s.RequestedBarostat));
        Assert.Equal((thermostat, barostat), (s.Thermostat, s.Barostat)); // 確定は段 12
    }

    /// <summary>I20-D D66: 圧力浴は、セルの変形を受け (Isotropic・General)、W が体積の微分と整合する力場にだけ使える (コンストラクタと後からの有効化の両方で)</summary>
    [Theory]
    [InlineData(CellChangeSupport.FixedOnly, VirialKind.ExtensiveEnergyConsistent)]
    [InlineData(CellChangeSupport.General, VirialKind.DiagnosticOnly)]
    [InlineData(CellChangeSupport.Isotropic, VirialKind.Unavailable)]
    public void BarostatNeedsCellChangeAndConsistentVirial(CellChangeSupport change, VirialKind virial)
    {
        var provider = new Declared(change, virial);
        var cell = Cell.Create(Matrix3d.Diagonal(8, 8, 8));
        Vec3d[] r = [new(2, 0, 0), new(3.2, 0, 0)];
        Vec3d[] v = [new(0.05, 0, 0), new(-0.05, 0, 0)];
        var thermostat = Thermostat(Unit);
        Assert.Throws<NotSupportedException>(() => new EnsembleStepper(provider, cell, r, v, [1, 1], 0.02, thermostat: thermostat, barostat: Barostat(Unit)));
        var s = new EnsembleStepper(provider, cell, r, v, [1, 1], 0.02, thermostat: thermostat);
        Assert.Throws<NotSupportedException>(() => s.SetBarostat(Barostat(Unit)));
        Assert.Null(s.RequestedBarostat);
        var isotropic = new EnsembleStepper(new Declared(CellChangeSupport.Isotropic, VirialKind.ExtensiveEnergyConsistent), cell, r, v, [1, 1], 0.02, thermostat: thermostat);
        isotropic.SetBarostat(Barostat(Unit));
        Advance(isotropic, 2);
        Assert.NotEqual(cell.VolumeA3, isotropic.Cell.VolumeA3);
    }

    /// <summary>力 0 で、宣言だけを変えた力場 (W は宣言に合わせる)</summary>
    sealed class Declared(CellChangeSupport change, VirialKind virial) : IForceProvider
    {
        public ForceCapabilities Capabilities { get; } = new(NeighborRequirement.None, change, virial, null);

        public ForceResult Evaluate(in ForceInput input, in NeighborView neighbors, ForceOutput output)
        {
            output.Fx.Clear(); output.Fy.Clear(); output.Fz.Clear();
            return new ForceResult(0, virial == VirialKind.Unavailable ? null : 0, 0);
        }
    }

    /// <summary>261216Cl 追加 (M4、変異試験の生き残り): 原子 0 に +F、1 に −F (x 方向) を返し、W を評価の回ごと (初期の評価が 0 回目) に選べる力場。最後に受け取ったセルを覚える</summary>
    sealed class Scripted(double force, Func<long, double> virial) : IForceProvider
    {
        long calls;

        public Cell? LastCell { get; private set; }

        public ForceCapabilities Capabilities { get; } = new(NeighborRequirement.None, CellChangeSupport.General, VirialKind.ExtensiveEnergyConsistent, null);

        public ForceResult Evaluate(in ForceInput input, in NeighborView neighbors, ForceOutput output)
        {
            output.Fx.Clear(); output.Fy.Clear(); output.Fz.Clear();
            (output.Fx[0], output.Fx[1]) = (force, -force);
            LastCell = input.Cell;
            return new ForceResult(0, virial(calls++), 0);
        }
    }

    /// <summary>辺 L の立方体の二原子 (原子 0 は x = x₀、1 は中心。速度は ±10⁻³ Å/fs を y 方向に)、Ar の質量、Δt = 1 fs、300 K、τ_p = 100 fs</summary>
    static EnsembleStepper Pair(IForceProvider forces, double length, double x0, double pressure, double kappa = 1e-2)
    {
        var cell = Cell.Create(Matrix3d.Diagonal(length, length, length));
        var c = length / 2;
        return new EnsembleStepper(forces, cell, [new(x0, c, c), new(c, c, c)], [new(0, 1e-3, 0), new(0, -1e-3, 0)], [40, 40], 1,
            thermostat: new ThermostatConditions(300, 100), randomSeed: 261216, barostat: new BarostatConditions(pressure, 100, kappa));
    }

    /// <summary>261216Cl 追加 (I21-D D72・I21-P P78): 歩 0 の有効エネルギー E + P₀V が非有限なら構築を拒み、近接リストを確定しない (P₀V⁰ = 4·10³⁰⁵·512 があふれる)。
    /// 同じリストは正常な条件でそのまま使える</summary>
    [Fact]
    public void InitialEffectiveEnergyMustBeFinite()
    {
        var lj = new LennardJonesTS(Unit);
        var list = new VerletList(lj.CutoffA, 0.3);
        var cell = Cell.Create(Matrix3d.Diagonal(8, 8, 8));
        Vec3d[] r = [new(2, 0, 0), new(3.2, 0, 0)], v = [new(0.5, 0, 0), new(-0.5, 0, 0)];
        EnsembleStepper Make(BarostatConditions barostat) => new(lj, cell, r, v, [1, 1], 0.002, list, thermostat: Thermostat(Unit), randomSeed: 261216, barostat: barostat);
        Assert.Throws<ArgumentException>(() => Make(Barostat(Unit, 4e305, 0.002, 5e-307)));
        Assert.Equal(0, list.Generation);
        Assert.False(list.HasList);
        var s = Make(Barostat(Unit));
        Assert.Equal(1, list.Generation);
        Assert.True(double.IsFinite(s.EffectiveEnergyEv));
    }

    /// <summary>261216Cl 追加 (I21-D D72・D78・I21-P P79): 有限の H_eff (P₀V = −1.64·10³⁰⁸ eV) から始めた歩で、膨らんだ V′ の P₀V′ だけがあふれる (g・Δy・ΔQ_P は κ が小さく有限)。
    /// 段 11 で失敗し、新しく要求した条件は要求のまま、確定した条件・セル・両系列・両仕事・累計は n のまま (変異 effective_guard_without_pv)</summary>
    [Fact]
    public void EffectiveEnergyOverflowFromPressureVolumeDoesNotCommit()
    {
        var s = TwoAtoms(Unit, 261216, verlet: true);
        Advance(s, 1);
        var (committed, cell, thermostatRandom, barostatRandom, state) = (s.Barostat, s.Cell, s.ThermostatRandomState, s.BarostatRandomState, State(s));
        var requested = Barostat(Unit, -3.2e305, 0.002, 5e-307);
        s.SetBarostat(requested);
        Assert.False(s.TryAdvance(out var failure));
        output.WriteLine(failure.Message);
        Assert.Equal((StepStage.Check, StepFailureKind.NonFiniteState), (failure.Stage, failure.Kind));
        Assert.Same(committed, s.Barostat);
        Assert.Same(requested, s.RequestedBarostat);
        Assert.Same(cell, s.Cell);
        Assert.Equal((thermostatRandom, barostatRandom), (s.ThermostatRandomState, s.BarostatRandomState));
        Assert.Equal(state, State(s));
        Assert.Equal(1, s.Step);
    }

    /// <summary>261216Cl 追加 (M4c の直し、codex2 I22-D D80): 初期の力は 0、更新した後だけ ±1 eV/Å を x 方向に返す力場 (W = 0)</summary>
    sealed class KickedLater : IForceProvider
    {
        long calls;

        public ForceCapabilities Capabilities { get; } = new(NeighborRequirement.None, CellChangeSupport.General, VirialKind.ExtensiveEnergyConsistent, null);

        public ForceResult Evaluate(in ForceInput input, in NeighborView neighbors, ForceOutput output)
        {
            output.Fx.Clear(); output.Fy.Clear(); output.Fz.Clear();
            if (calls++ > 0) (output.Fx[0], output.Fx[1]) = (1, -1);
            return new ForceResult(0, 0, 0);
        }
    }

    /// <summary>261216Cl 追加 (M4c の直し): 伸縮の後の Kʰ/s² の端。(a) codex2 I22-P P86: Kʰ ≈ 1.8·10³⁰⁴ eV を s = 0.01 で縮めると Kʰ/s/s = +∞ (速度から求めた Kʰ′ は有限)
    /// → 段 6 の NonFiniteState (以前は相対差の比較を通り段 8 で止まった)。(b) I22-D D80: Kʰ ≈ 10⁻³⁰⁴ eV を s ≈ 10¹² で膨らませると Kʰ′ も Kʰ/s/s も 0
    /// → 段 6 の CellUpdateFailed (以前は 0 と 0 で比較を通った)</summary>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ExpectedRescaledKineticEnergyMustBeFiniteAndPositive(bool overflow)
    {
        EnsembleStepper s;
        if (overflow)
        {
            var cell = Cell.Create(Matrix3d.Diagonal(8, 8, 16));
            s = new EnsembleStepper(new FreeParticles(), cell, [new(2, 0, 0), new(3.2, 0, 0)], [new(0, 0.10612753262564442, 0), new(0, -0.10612753262564442, 0)], [1.54e304, 1.54e304], 1,
                thermostat: new ThermostatConditions(300, 1e80), randomSeed: 261216, barostat: new BarostatConditions(2.2418817418622552e301, 1, 1.8646607097694313e-301));
        }
        else
            s = new EnsembleStepper(new KickedLater(), Cell.Create(Matrix3d.Diagonal(10, 10, 10)), [new(2, 0, 0), new(3.2, 0, 0)], [new(1e-153, 0, 0), new(-1e-153, 0, 0)], [1, 1], 1,
                thermostat: new ThermostatConditions(300, 1e308), randomSeed: 261216, barostat: new BarostatConditions(-2e18, 1, 1));
        var (cell0, state) = (s.Cell, State(s));
        Assert.False(s.TryAdvance(out var failure));
        output.WriteLine(failure.Message);
        Assert.Equal((StepStage.Drift, overflow ? StepFailureKind.NonFiniteState : StepFailureKind.CellUpdateFailed), (failure.Stage, failure.Kind));
        Assert.Same(cell0, s.Cell);
        Assert.Equal(state, State(s));
    }

    /// <summary>261216Cl 追加 (I21-D D75): 辺 5(1 + 1.03·10⁻¹²) Å のセルは r_c = 2.5 に、分率の上限 1 + band では足りないが実際の分率 (≤ 0.45) では足りる。
    /// 倍率が 1 に丸まる NPT (κ = 10⁻¹⁰⁰) の歩は、上限で落ちたら実際の分率で判定し直して成功する (NVT で通る計算を止めない)</summary>
    [Fact]
    public void WidthIsRecheckedWithTheActualFractions()
    {
        var length = 5 * (1 + 1.03e-12);
        var cell = Cell.Create(Matrix3d.Diagonal(length, length, length));
        Assert.True(RoundingImage.Fits(cell, 2.5, 0.5));
        Assert.False(RoundingImage.Fits(cell, 2.5, 1));
        var s = new EnsembleStepper(new LennardJonesTS(Unit), cell, [new(1, 0, 0), new(2.2, 0, 0)], [new(0.001, 0, 0), new(-0.001, 0, 0)], [40, 40], 1,
            thermostat: new ThermostatConditions(300, 100), randomSeed: 261216, barostat: new BarostatConditions(0, 1, 1e-100));
        Advance(s, 3);
        Assert.Equal(length, s.Cell.H.M00);
    }

    /// <summary>力の無い二原子 (x = x₀・x₁、y = z = 0、辺 10 Å) の NPT</summary>
    static EnsembleStepper Free(double mass, double speed, bool alongY, double x0, double x1, double dt, double tauT, BarostatConditions barostat)
    {
        var cell = Cell.Create(Matrix3d.Diagonal(10, 10, 10));
        Vec3d[] v = alongY ? [new(0, speed, 0), new(0, -speed, 0)] : [new(speed, 0, 0), new(-speed, 0, 0)];
        return new EnsembleStepper(new FreeParticles(), cell, [new(x0, 0, 0), new(x1, 0, 0)], v, [mass, mass], dt,
            thermostat: new ThermostatConditions(300, tauT), randomSeed: 261216, barostat: barostat);
    }

    /// <summary>261216Cl 追加 (I21-D D73・I21-P P80): 伸縮の後の Kʰ′ は 1/s 倍した速度から求め、段 6 で確かめる。
    /// (a) 速度の二乗が非正規数 (質量 2¹⁰⁰⁰ u、v = ±2⁻⁵³⁷ Å/fs、P₀ = 0.3 で縮む) では Kʰ′ が Kʰ/s² から約 20 % ずれる → CellUpdateFailed。
    /// (b) 縮めた速度 ±10¹⁵⁴/s の二乗があふれる → NonFiniteState (Kʰ/s² で済ませると段 9 まで進む。変異 kinetic_half_after_formula)。どちらも n のまま</summary>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RescaledKineticEnergyIsCheckedAtTheDrift(bool overflow)
    {
        var s = overflow
            ? Free(1e-306, 1e154, alongY: true, 2, 3.2, 1e-154, 100, new BarostatConditions(8.2, 1e-154, 1))
            : Free(Math.ScaleB(1.0, 1000), Math.ScaleB(1.0, -537), alongY: false, 1, 4, 1, 1e80, new BarostatConditions(0.3, 1, 1));
        var (cell, random, state) = (s.Cell, s.BarostatRandomState, State(s));
        Assert.False(s.TryAdvance(out var failure));
        output.WriteLine(failure.Message);
        Assert.Equal((StepStage.Drift, overflow ? StepFailureKind.NonFiniteState : StepFailureKind.CellUpdateFailed), (failure.Stage, failure.Kind));
        Assert.Equal(overflow, !double.IsFinite(failure.Value));
        Assert.Same(cell, s.Cell);
        Assert.Equal(random, s.BarostatRandomState);
        Assert.Equal(state, State(s));
    }

    /// <summary>261216Cl 追加 (M4、変異試験の生き残り force_input_old_cell・wrap_old_cell): 膨らむ歩では、面のすぐ内側 (分率 1 − 10⁻¹⁰) の原子も
    /// 新しいセルの同じ分率に残る (古いセルで折り返すと 1/s を越えて隣の像へ移る)。力場は新しいセルを受け取る</summary>
    [Fact]
    public void ExpandingStepWrapsAndEvaluatesInTheNewCell()
    {
        var forces = new Scripted(0, _ => 0);
        var s = Pair(forces, 10, 10 - 1e-9, pressure: -10);
        Advance(s, 1);
        var length = s.Cell.H.M00;
        output.WriteLine($"L′ = {length:R}, x = {s.X[0]:R}, image {s.ImageX[0]}");
        Assert.InRange(length, 10.0001, 10.01);
        Assert.Same(s.Cell, forces.LastCell);
        Assert.Equal(0, s.ImageX[0]);
        Assert.InRange(s.X[0], length * (1 - 1e-9), length);
    }

    /// <summary>261216Cl 追加 (M4、変異試験の生き残り): 圧力浴の入力が有限でないときの段と種類。
    /// (a) 大きな力で Kʰ があふれる → 段 3、(b) Kʰ ≈ 1.2·10³⁰⁸ eV (有限) で 2Kʰ があふれる → 段 4 (初期の圧力は有限でないと構築で拒まれる)、(c) 大きな κ で Δy があふれる → 段 5 の NonFiniteState (定まらない、ではない)、
    /// (d) 伸縮の後の W′ が NaN → 段 8。どれも乱数・セルを n のまま返す</summary>
    [Theory]
    [InlineData("kinetic", StepStage.FirstHalfKick)]
    [InlineData("pressure", StepStage.BarostatPressure)]
    [InlineData("proposal", StepStage.BarostatVolume)]
    [InlineData("after", StepStage.Forces)]
    public void NonFiniteBarostatInputsFailAtTheirStage(string which, StepStage stage)
    {
        var (forces, length, kappa) = which switch
        {
            "kinetic" => (new Scripted(1e200, _ => 0), 10.0, 1e-2),
            "pressure" => (new Scripted(Math.Sqrt(4 * PhysicalConstants.MassVelocityToEv * 40) * Math.Sqrt(1.2e308), _ => 0), 10.0, 1e-2), // Kʰ = F²/(4Cm)
            "proposal" => (new Scripted(0, _ => 1e308), 10.0, 1e100),
            _ => (new Scripted(0, call => call == 0 ? 0 : double.NaN), 10.0, 1e-2),
        };
        var s = Pair(forces, length, length / 4, pressure: 0, kappa);
        var (cell, random, state) = (s.Cell, s.BarostatRandomState, State(s));
        Assert.False(s.TryAdvance(out var failure));
        output.WriteLine(failure.Message);
        Assert.Equal((stage, StepFailureKind.NonFiniteState), (failure.Stage, failure.Kind));
        Assert.Same(cell, s.Cell);
        Assert.Equal(random, s.BarostatRandomState);
        Assert.Equal(state, State(s));
    }

    /// <summary>I20-P P77 §9.2: 積分には κ/τ_p の比だけが入るので、κ と τ_p を同時に 2 倍しても同じ乱数なら同じ軌跡 (2 倍は 2 進で正確なので数値も同じ)</summary>
    [Fact]
    public void DoublingCompressibilityAndTimeConstantKeepsTheTrajectory()
    {
        var s = TwoAtoms(Unit, 14, verlet: true);
        var doubled = TwoAtoms(Unit, 14, verlet: true, tauP: 4, kappa: 0.04);
        var faster = TwoAtoms(Unit, 14, verlet: true, kappa: 0.04);
        Advance(s, 20);
        Advance(doubled, 20);
        Advance(faster, 20);
        Assert.Equal(State(s), State(doubled));
        Assert.NotEqual(s.Cell.VolumeA3, faster.Cell.VolumeA3);
    }

    /// <summary>NPT の 2 つの尺度 (σ = ε = m = 1 と Ar) の 20 歩が換算単位で一致する (κ・圧力・時間・速度の単位の取り違えを捕まえる。I20-D D70 EquivalentReducedNptTrajectories)</summary>
    [Fact]
    public void ReducedTrajectoriesAgreeAcrossScales()
    {
        var unit = TwoAtoms(Unit, 261216, verlet: true);
        var argon = TwoAtoms(ArScale, 261216, verlet: true);
        Advance(unit, 20);
        Advance(argon, 20);
        var (sigma, tau, energy) = (ArScale.SigmaA, ArScale.TimeFs, ArScale.EpsilonEv);
        Near.Relative(unit.Cell.VolumeA3, argon.Cell.VolumeA3 / (sigma * sigma * sigma), 1e-11, "V");
        Near.Relative(unit.X[0], argon.X[0] / sigma, 1e-11, "x₁");
        Near.Relative(unit.Vx[0] * Unit.TimeFs / Unit.SigmaA, argon.Vx[0] * tau / sigma, 1e-11, "v₁");
        Near.Absolute(unit.EffectiveEnergyEv, argon.EffectiveEnergyEv / energy, 1e-11, "H_eff");
        Near.Absolute(unit.BarostatWorkEv, argon.BarostatWorkEv / energy, 1e-11, "Q_P");
    }

    // ---- 理想気体 (codex2 I20-P P73・I20-D D69)。p(V) ∝ V^(N−1)·exp(−P₀V/θ) (f = 3N − 3)。θ = P₀ = κ = 1 (σ = ε = m = 1)、τ_T = 0.5τ、τ_p = τ

    /// <summary>理想気体の K・V だけの模型 (I20-P P73 の A): 製品の CSVR と SCR の純関数を通し、自由粒子では Kʰ = Kₐ、Kʰ′ = K_b = Kʰ/s²</summary>
    struct ScalarGas(int n, double kinetic, double volume, ulong seed, double dtFs)
    {
        public double Kinetic = kinetic, Volume = volume;
        RandomStream thermostat = RandomStream.Create(seed, RandomStreams.Thermostat), barostat = RandomStream.Create(seed, RandomStreams.Barostat);
        readonly int f = 3 * n - 3;
        readonly double dt = dtFs;

        public void Step()
        {
            var (temperature, tauT, tauP, kappa, target) = GasConditions();
            var theta = PhysicalConstants.BoltzmannEvPerK * temperature;
            var kbar = 0.5 * f * PhysicalConstants.BoltzmannEvPerK * temperature;
            var (c, oneMinusC) = CsvrThermostat.Decay(0.5 * dt, tauT);
            var (r, s) = CsvrThermostat.Draw(ref thermostat, f);
            var half = CsvrThermostat.ScaledKinetic(Kinetic, kbar, f, c, oneMinusC, r, s);
            var y = Math.Sqrt(Volume);
            var (a, b) = ScrBarostat.Coefficients(theta, dt, tauP, kappa);
            var g = ScrBarostat.Drive(y, Volume, 2 * half / (3 * Volume), target, theta);
            Assert.Equal(ProposalStatus.Valid, ScrBarostat.Propose(y, theta, a, b, g, barostat.NextNormal(), out var p, out _));
            Volume = p.VolumeA3;
            var kb = half / (p.Scale * p.Scale);
            (r, s) = CsvrThermostat.Draw(ref thermostat, f);
            Kinetic = CsvrThermostat.ScaledKinetic(kb, kbar, f, c, oneMinusC, r, s);
        }
    }

    static (double TemperatureK, double TauT, double TauP, double Kappa, double Pressure) GasConditions()
        => (Unit.TemperatureK, 0.5 * Unit.TimeFs, Unit.TimeFs, 1 / Unit.PressureEvPerA3, Unit.PressureEvPerA3);

    static EnsembleStepper Gas(int n, ulong seed, double dtReduced)
    {
        var (temperature, tauT, tauP, kappa, pressure) = GasConditions();
        var side = Math.Cbrt(n * Unit.SigmaA * Unit.SigmaA * Unit.SigmaA);
        var cell = Cell.Create(Matrix3d.Diagonal(side, side, side));
        var r = new Vec3d[n];
        for (var i = 0; i < n; i++) r[i] = cell.ToCartesian(new Vec3d((i + 0.5) / n, (i * 0.618034 + 0.25) % 1, (i * 0.414214 + 0.75) % 1));
        var masses = Enumerable.Repeat(Unit.MassU, n).ToArray();
        var v = new Vec3d[n];
        var random = RandomStream.Create(seed, RandomStreams.InitialVelocity);
        InitialVelocities.Generate(v, masses, temperature, ref random, exactTemperature: true);
        return new EnsembleStepper(new FreeParticles(), cell, r, v, masses, dtReduced * Unit.TimeFs, thermostat: new ThermostatConditions(temperature, tauT), randomSeed: seed,
            barostat: new BarostatConditions(pressure, tauP, kappa));
    }

    /// <summary>I20-P P73 の B (CI): 実際の粒子を通す積分器と、K・V だけの模型が、各 16 系列の最初の 500 歩で毎歩 K・V・P を相対 10⁻¹⁰ で一致し、乱数の状態が同じ</summary>
    [Theory]
    [InlineData(8)]
    [InlineData(32)]
    public void IdealGasParticlesFollowTheScalarModel(int n)
    {
        for (var series = 0; series < 16; series++)
        {
            var seed = 261216UL + (ulong)series;
            var s = Gas(n, seed, 0.005);
            var model = new ScalarGas(n, s.KineticEv, s.Cell.VolumeA3, seed, s.TimeStepFs);
            for (var step = 1; step <= 500; step++)
            {
                Advance(s, 1);
                model.Step();
                Near.Relative(model.Volume, s.Cell.VolumeA3, 1e-10, $"系列 {series} 歩 {step} の V");
                Near.Relative(model.Kinetic, s.KineticEv, 1e-10, $"系列 {series} 歩 {step} の K");
                Near.Relative(2 * model.Kinetic / (3 * model.Volume), s.PressureEvPerA3!.Value, 1e-10, $"系列 {series} 歩 {step} の P");
            }
            var reference = RandomStream.Create(seed, RandomStreams.Barostat);
            for (var k = 0; k < 500; k++) reference.NextNormal();
            Assert.Equal(reference.State, s.BarostatRandomState);
        }
    }

    /// <summary>I20-P P73 の A (CI): N = 8・32、各 512 系列 (seed 261216 + 系列番号)、Δt* = 0.005、2,000 歩を捨てて 4,000 歩を集計。
    /// ⟨V⟩/N・⟨P⟩・⟨K⟩/(f/2)・(N − 1)⟨1/V⟩ は 3 % と 4 SE、⟨(V − N)²⟩/N は 8 % と 4 SE、K と V の規格化した共分散は |·| ≤ 0.05
    /// (速度の 1/s 倍を落とすと体積の分散が 20 % 増え、瞬間の K を目標の K̄ にすると共分散が −0.26 になる。I20-P §5.6)</summary>
    [Theory]
    [InlineData(8)]
    [InlineData(32)]
    public void IdealGasVolumeFollowsTheGammaDistribution(int n) => CheckIdealGas(n, 512, 0.005, 2000, 4000, 0.03, 0.08);

    /// <summary>I20-P P73 の A (LongRunning): 各 4,096 系列、Δt* = 0.0025、4,000 歩を捨てて 6,000 歩。平均 2 %、分散 5 %、各 4 SE</summary>
    [Theory]
    [InlineData(8)]
    [InlineData(32)]
    [Trait("Category", "LongRunning")]
    public void IdealGasVolumeFollowsTheGammaDistributionLong(int n) => CheckIdealGas(n, 4096, 0.0025, 4000, 6000, 0.02, 0.05);

    void CheckIdealGas(int n, int seriesCount, double dtReduced, int skip, int steps, double meanTolerance, double varianceTolerance)
    {
        var (temperature, _, _, _, pressure) = GasConditions();
        var theta = PhysicalConstants.BoltzmannEvPerK * temperature;
        var f = 3 * n - 3;
        var (vTheory, kTheory, invTheory) = (n * theta / pressure, 0.5 * f * theta, pressure / ((n - 1) * theta));
        var (sdV, sdK) = (Math.Sqrt(n) * theta / pressure, theta * Math.Sqrt(0.5 * f));
        var means = new double[5][]; // V/N の比、P、K、1/V、(V − V̄)²
        for (var q = 0; q < 5; q++) means[q] = new double[seriesCount];
        double sumK = 0, sumV = 0, sumKV = 0;
        long count = 0;
        for (var series = 0; series < seriesCount; series++)
        {
            var model = new ScalarGas(n, kTheory, vTheory, 261216UL + (ulong)series, dtReduced * Unit.TimeFs);
            for (var k = 0; k < skip; k++) model.Step();
            double v = 0, p = 0, kk = 0, inv = 0, second = 0;
            for (var k = 0; k < steps; k++)
            {
                model.Step();
                var (vol, kin) = (model.Volume, model.Kinetic);
                (v, p, kk, inv, second) = (v + vol, p + 2 * kin / (3 * vol), kk + kin, inv + 1 / vol, second + (vol - vTheory) * (vol - vTheory));
                (sumK, sumV, sumKV) = (sumK + kin, sumV + vol, sumKV + kin * vol);
            }
            count += steps;
            means[0][series] = v / steps / vTheory;
            means[1][series] = p / steps / pressure;
            means[2][series] = kk / steps / kTheory;
            means[3][series] = inv / steps / invTheory;
            means[4][series] = second / steps / (sdV * sdV); // 理論の平均 V_theory のまわりの二次モーメント ⟨(V − V_theory)²⟩/Var_theory (261216Cl 追加 (I21-P P84) の注記)
        }
        var covariance = (sumKV / count - sumK / count * (sumV / count)) / (sdK * sdV);
        string[] names = ["<V>/(Nθ/P₀)", "<P>/P₀", "<K>/(fθ/2)", "(N−1)θ<1/V>/P₀", "<(V−Nθ/P₀)²>/(N(θ/P₀)²)"];
        for (var q = 0; q < 5; q++)
        {
            var mean = means[q].Average();
            var se = Math.Sqrt(means[q].Sum(x => (x - mean) * (x - mean)) / (seriesCount - 1) / seriesCount);
            output.WriteLine($"N {n}: {names[q]} = {mean:F5} ± {se:F5} ({(mean - 1) / se:F2} SE)");
            var tolerance = q == 4 ? varianceTolerance : meanTolerance;
            Assert.True(Math.Abs(mean - 1) <= tolerance && Math.Abs(mean - 1) <= 4 * se, $"{names[q]} = {mean} ± {se}");
        }
        output.WriteLine($"N {n}: Cov(K, V)/(σ_K σ_V) = {covariance:F4}");
        Assert.True(Math.Abs(covariance) <= 0.05, $"Cov(K, V)/(σ_K σ_V) = {covariance}");
    }
}
