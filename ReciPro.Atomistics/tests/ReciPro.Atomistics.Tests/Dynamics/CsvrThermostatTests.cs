using ReciPro.Atomistics.Dynamics;
using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Numerics;
using ReciPro.Atomistics.Tests.Fixtures;

namespace ReciPro.Atomistics.Tests.Dynamics;

/// <summary>261216Cl 追加 (M3): CSVR の式 (乱数を与えて試す) と条件付きの分布・緩和、初期速度。
/// 既知値は codex2 I1-P §6 と、こちらの Python (I16 §1) で一致を確かめたもの</summary>
public class CsvrThermostatTests(Xunit.Abstractions.ITestOutputHelper output)
{
    /// <summary>h/τ = 0.002 (半歩 1 fs・τ = 500 fs) の c と 1 − c、極小の h/τ でも 1 − c が桁落ちしない</summary>
    [Fact]
    public void DecayHasKnownValues()
    {
        var (c, oneMinusC) = CsvrThermostat.Decay(1, 500);
        Near.Relative(0.9980019986673331, c, 2e-16, "c");
        Near.Relative(0.001998001332666933, oneMinusC, 4e-16, "1 − c");
        var (c2, small) = CsvrThermostat.Decay(1e-6, 1e12);
        Assert.Equal(1.0, c2);
        Near.Relative(1e-18, small, 4e-16, "1 − c (h/τ = 1e-18)");
        Assert.Throws<ArgumentOutOfRangeException>(() => CsvrThermostat.Decay(0, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => CsvrThermostat.Decay(1, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => CsvrThermostat.Decay(1, double.PositiveInfinity));
    }

    /// <summary>500 原子 (f = 1497)、T* = 0.30 (K̄* = 224.55)、h/τ = 0.002 で K* = 220、R = 0.5、S = 1496 → K′* = 220.26538573575957 (換算単位と Ar の eV の両方。式は K と K̄ について 1 次の同次)</summary>
    [Fact]
    public void ScaledKineticHasKnownValue()
    {
        var (c, oneMinusC) = CsvrThermostat.Decay(1, 500);
        Near.Relative(220.26538573575957, CsvrThermostat.ScaledKinetic(220, 1497 * 0.30 / 2, 1497, c, oneMinusC, 0.5, 1496), 1e-15, "K′*");
        var epsilon = LennardJonesScale.Argon.EpsilonEv;
        Near.Relative(220.26538573575957 * epsilon, CsvrThermostat.ScaledKinetic(220 * epsilon, 224.55 * epsilon, 1497, c, oneMinusC, 0.5, 1496), 1e-14, "K′ (eV)");
    }

    /// <summary>括弧が負になる例 (K* = 10⁻⁶、R = −1、S = 2): 括弧 −0.01631285092917444 でも K′ ≥ 0、α = +√(K′/K) = 29.419542913470757 (符号を付けない)。K = 0 なら K′ = b(R² + S)</summary>
    [Fact]
    public void NegativeBracketKeepsPositiveScale()
    {
        var (c, oneMinusC) = CsvrThermostat.Decay(1, 500);
        var b = oneMinusC * 224.55 / 1497;
        var bracket = Math.Sqrt(c * 1e-6) - Math.Sqrt(b);
        Near.Relative(-0.01631285092917444, bracket, 1e-14, "bracket");
        var kp = CsvrThermostat.ScaledKinetic(1e-6, 224.55, 1497, c, oneMinusC, -1, 2);
        Near.Relative(29.419542913470757, Math.Sqrt(kp) / Math.Sqrt(1e-6), 1e-13, "α");
        Near.Relative(b * (0.25 + 3), CsvrThermostat.ScaledKinetic(0, 224.55, 1497, c, oneMinusC, 0.5, 3), 1e-15, "K′ (K = 0)");
    }

    /// <summary>R を先に、続けて S = χ²(f − 1) を引く (この順。f = 1 では S = 0 で R だけ)</summary>
    [Fact]
    public void DrawOrder()
    {
        var random = RandomStream.Create(RandomStream.DefaultSeed, RandomStreams.Thermostat);
        var reference = random;
        var (r, s) = CsvrThermostat.Draw(ref random, 1497);
        Assert.Equal(reference.NextNormal(), r);
        Assert.Equal(reference.NextChiSquared(1496), s);
        Assert.Equal(reference.State, random.State);
        var (r1, s1) = CsvrThermostat.Draw(ref random, 1);
        Assert.Equal(reference.NextNormal(), r1);
        Assert.Equal(0.0, s1);
        Assert.Equal(reference.State, random.State);
        Assert.Throws<ArgumentOutOfRangeException>(() => { var copy = random; CsvrThermostat.Draw(ref copy, 0); });
    }

    /// <summary>条件付きの平均 cK + (1 − c)K̄ と分散 4cKb + 2fb² (K* = 220: 220.0090909061・0.2634781524)。M = 10⁵、4 SE (分散の SE は標本の 4 次の中心積率から)</summary>
    [Fact]
    public void ConditionalMomentsMatchTheory()
    {
        const int m = 100_000, f = 1497;
        const double k = 220, kbar = 224.55;
        var (c, oneMinusC) = CsvrThermostat.Decay(1, 500);
        var b = oneMinusC * kbar / f;
        var (expectedMean, expectedVariance) = (c * k + oneMinusC * kbar, 4 * c * k * b + 2 * f * b * b);
        Near.Relative(220.0090909061, expectedMean, 1e-11, "theory mean");
        Near.Relative(0.2634781524, expectedVariance, 1e-9, "theory variance");
        var random = RandomStream.Create(RandomStream.DefaultSeed, RandomStreams.Thermostat);
        var x = new double[m];
        for (var j = 0; j < m; j++)
        {
            var (r, s) = CsvrThermostat.Draw(ref random, f);
            x[j] = CsvrThermostat.ScaledKinetic(k, kbar, f, c, oneMinusC, r, s);
        }
        var mean = x.Average();
        var variance = x.Sum(v => (v - mean) * (v - mean)) / (m - 1);
        var fourth = x.Sum(v => Math.Pow(v - mean, 4)) / m;
        var (seMean, seVariance) = (Math.Sqrt(expectedVariance / m), Math.Sqrt((fourth - variance * variance) / m));
        output.WriteLine($"mean {mean:F6} ({(mean - expectedMean) / seMean:F2} SE), variance {variance:F6} ({(variance - expectedVariance) / seVariance:F2} SE)");
        Assert.True(Math.Abs(mean - expectedMean) <= 4 * seMean);
        Assert.True(Math.Abs(variance - expectedVariance) <= 4 * seVariance);
    }

    /// <summary>力の無い K を CSVR の半歩だけで n 回繰り返すと、cₙ = cⁿ、bₙ = (1 − cₙ)K̄/f として E[Kₙ] = cₙK₀ + (1 − cₙ)K̄、Var[Kₙ] = 4cₙK₀bₙ + 2fbₙ² (I16-P P52)。
    /// f = 21、h/τ = 0.05、K₀ = 0.25K̄ と 4K̄、n = 1・5・20・60、各 2×10⁴ 本の鎖で、平均を理論の SE の 4 倍以内</summary>
    [Theory]
    [InlineData(0.25)]
    [InlineData(4.0)]
    public void RepeatedHalfStepsRelaxTheMean(double k0)
    {
        const int chains = 20_000, f = 21;
        const double kbar = 1;
        int[] checkpoints = [1, 5, 20, 60];
        var (c, oneMinusC) = CsvrThermostat.Decay(1, 20);
        var sums = new double[checkpoints.Length];
        var random = RandomStream.Create(RandomStream.DefaultSeed, RandomStreams.Thermostat);
        for (var chain = 0; chain < chains; chain++)
        {
            var k = k0;
            for (int step = 1, j = 0; j < checkpoints.Length; step++)
            {
                var (r, s) = CsvrThermostat.Draw(ref random, f);
                k = CsvrThermostat.ScaledKinetic(k, kbar, f, c, oneMinusC, r, s);
                if (step == checkpoints[j]) sums[j++] += k;
            }
        }
        for (var j = 0; j < checkpoints.Length; j++)
        {
            var cn = Math.Pow(c, checkpoints[j]);
            var bn = (1 - cn) * kbar / f;
            var expected = cn * k0 + (1 - cn) * kbar;
            var se = Math.Sqrt((4 * cn * k0 * bn + 2 * f * bn * bn) / chains);
            var mean = sums[j] / chains;
            output.WriteLine($"K₀ {k0}, n {checkpoints[j]}: mean {mean:F5}, expected {expected:F5} ({(mean - expected) / se:F2} SE)");
            Assert.True(Math.Abs(mean - expected) <= 4 * se, $"n = {checkpoints[j]}");
        }
    }

    [Fact]
    public void ConditionsAreValidated()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new ThermostatConditions(0, 100));
        Assert.Throws<ArgumentOutOfRangeException>(() => new ThermostatConditions(-1, 100));
        Assert.Throws<ArgumentOutOfRangeException>(() => new ThermostatConditions(double.NaN, 100));
        Assert.Throws<ArgumentOutOfRangeException>(() => new ThermostatConditions(300, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new ThermostatConditions(300, double.PositiveInfinity));
        var conditions = new ThermostatConditions(300, 100);
        Assert.Equal((300.0, 100.0), (conditions.TargetTemperatureK, conditions.TimeConstantFs));
    }

    // ───────── 初期速度 ─────────

    /// <summary>Ar (39.948 u) を 35.94 K: 成分の標準偏差 0.000864885483995454 Å/fs (Decimal 40 桁と I1-P §6)。重心を引かなければ最初の原子は σ·(系列 0 の正規乱数) そのもの</summary>
    [Fact]
    public void InitialVelocitiesHaveKnownFirstAtom()
    {
        const double sd = 0.000864885483995454;
        var masses = Enumerable.Repeat(39.948, 4).ToArray();
        var v = new Vec3d[4];
        var random = RandomStream.Create(RandomStream.DefaultSeed, RandomStreams.InitialVelocity);
        InitialVelocities.Generate(v, masses, 35.94, ref random, removeCenterOfMass: false);
        Near.Relative(sd * -1.3115056420339688, v[0].X, 1e-12, "vx");
        Near.Relative(sd * -0.5962680952120331, v[0].Y, 1e-12, "vy");
        var reference = RandomStream.Create(RandomStream.DefaultSeed, RandomStreams.InitialVelocity);
        for (var i = 0; i < 12; i++) reference.NextNormal();
        Assert.Equal(reference.State, random.State); // 3N 個の正規乱数を消費して呼び出し側の値を進めた
        Assert.Equal(reference.HasSpareNormal, random.HasSpareNormal);
    }

    /// <summary>重心を引いた速度は積分器の既定 (f = 3N − 3) の検査を通り、exactTemperature なら T が丸めの範囲で T₀。質量が違っても質量の重みで引く</summary>
    [Fact]
    public void InitialVelocitiesRemoveTheCenterOfMass()
    {
        var lattice = FccLattice.Build(5.36259, 3, 3, 3);
        var n = lattice.PositionsA.Length;
        var masses = Enumerable.Range(0, n).Select(i => i % 2 == 0 ? 39.948 : 4.0026).ToArray();
        var v = new Vec3d[n];
        var random = RandomStream.Create(261217, RandomStreams.InitialVelocity);
        InitialVelocities.Generate(v, masses, 80, ref random, exactTemperature: true);
        double px = 0, py = 0, pz = 0, norm = 0;
        for (var i = 0; i < n; i++)
            (px, py, pz, norm) = (px + masses[i] * v[i].X, py + masses[i] * v[i].Y, pz + masses[i] * v[i].Z, norm + masses[i] * masses[i] * v[i].LengthSquared);
        Assert.True(Math.Sqrt(px * px + py * py + pz * pz) <= 1e-14 * Math.Sqrt(norm));
        var s = new EnsembleStepper(new FreeParticles(), lattice.Cell, lattice.PositionsA, v, masses, 1);
        Near.Relative(80, s.TemperatureK, 1e-14, "T");
    }

    [Fact]
    public void InitialVelocitiesEdgeCases()
    {
        var masses = new[] { 1.0, 2.0 };
        var v = new[] { new Vec3d(1, 1, 1), new Vec3d(1, 1, 1) };
        var random = RandomStream.Create(RandomStream.DefaultSeed, RandomStreams.InitialVelocity);
        var state = random.State;
        InitialVelocities.Generate(v, masses, 0, ref random);
        Assert.All(v, x => Assert.Equal(Vec3d.Zero, x)); // T₀ = 0 は全 0 で乱数を消費しない
        Assert.Equal(state, random.State);
        Assert.Throws<ArgumentOutOfRangeException>(() => { var r = random; InitialVelocities.Generate(new Vec3d[1], [1.0], 300, ref r); }); // N = 1 で重心を引くと f = 0
        Assert.Throws<ArgumentException>(() => { var r = random; InitialVelocities.Generate(new Vec3d[1], [1.0], 300, ref r, degreesOfFreedom: 3); }); // f を渡しても速度は 0
        // 例外のときは呼び出し側の乱数を進めない (引数の検査の例外。乱数を引いた後の例外は InitialVelocitiesRejectUnrepresentableResults)
        var kept = random;
        try { InitialVelocities.Generate(new Vec3d[2], [1.0, double.NaN], 300, ref kept); } catch (ArgumentOutOfRangeException) { }
        Assert.Equal(random.State, kept.State);
        Assert.Throws<ArgumentException>(() => { var r = random; InitialVelocities.Generate(new Vec3d[2], [1.0], 300, ref r); });
        Assert.Throws<ArgumentOutOfRangeException>(() => { var r = random; InitialVelocities.Generate(new Vec3d[2], [1.0, -1], 300, ref r); });
        Assert.Throws<ArgumentOutOfRangeException>(() => { var r = random; InitialVelocities.Generate(new Vec3d[2], masses, double.NaN, ref r); });
        // 重心を引かない 1 原子は f = 3 で exactTemperature できる
        var one = new Vec3d[1];
        var r1 = random;
        InitialVelocities.Generate(one, [39.948], 50, ref r1, removeCenterOfMass: false, exactTemperature: true);
        Near.Relative(50, PhysicalConstants.MassVelocityToEv * 39.948 * one[0].LengthSquared / (3 * PhysicalConstants.BoltzmannEvPerK), 1e-14, "T (N = 1)");
    }

    /// <summary>261216Cl 追加 (I17-D D46・P P56): 極端な質量・温度で表せない速度は、正常終了で返さず InvalidOperationException にする (呼び出し側の乱数は進まない)。
    /// 261216Cl 変更 (I18): 原子ごとの分散 θ/m が正の正規数でない例 (D55・P64) と、分散は正規数でも速度の二乗の和があふれる例を足した。
    /// θ/m のあふれ (質量 10⁻³¹² u)、総質量のあふれ (10³⁰⁸ u)、θ のアンダーフロー (10⁻³²⁰ K)、速度の二乗が非正規数で exactTemperature の K が 58 % ずれる (10¹⁶ u・10⁻³⁰¹ K)、
    /// K が 0 に落ちる (10⁻³⁰² K)、質量比 10¹⁶ で重心が残る。速度と質量の記憶領域の重なりは ArgumentException</summary>
    [Fact]
    public void InitialVelocitiesRejectUnrepresentableResults()
    {
        var random = RandomStream.Create(RandomStream.DefaultSeed, RandomStreams.InitialVelocity);
        void Rejects(double[] masses, double temperatureK, bool exactTemperature = false, bool removeCenterOfMass = true)
        {
            var r = random;
            Assert.Throws<InvalidOperationException>(() => InitialVelocities.Generate(new Vec3d[masses.Length], masses, temperatureK, ref r, removeCenterOfMass, exactTemperature));
            Assert.Equal(random.State, r.State);
        }
        Rejects([1e-312, 1], 300);
        Rejects([1e308, 1e308], 300);
        Rejects([1, 1], 1e-320);
        Rejects([1e16, 1e16], 1e-301, exactTemperature: true);
        Rejects([1e16, 1e16], 1e-302);
        Rejects([1e16, 1], 300);
        Rejects([1e16, 1], 300, exactTemperature: true);
        // 重心を引かなければ、捕まえるのは最後の K の検査だけ (−∞ の速度・全 0 の速度)
        Rejects([1e-312, 1], 300, removeCenterOfMass: false);
        Rejects([1, 1], 1e-320, removeCenterOfMass: false);
        Rejects([1e16, 1], 1e-302, exactTemperature: true, removeCenterOfMass: false); // I18-D D55: 原子 0 だけ θ/m が 0 (原子 1 が K を持つ)
        Rejects([1e16, 1e16], 3.961495922234553e-302, exactTemperature: true); // I18-P P64 反例 A: θ/m が最小の非正規数。温度合わせの前後の K が同じに丸まり、実際の温度は 24 % 低い
        Rejects([1e300, 1e300, 1], 1e-20, exactTemperature: true); // I18-P P64 反例 B: 重い 2 原子の分散だけ 0 (相対運動が消える)
        Rejects([2e-312, 1], 300, removeCenterOfMass: false); // I18-P: 分散は正規数 (1.25×10³⁰⁸) でも速度の二乗の和があふれる (最後の K の検査だけが捕まえる)
        // I19-D D58: 分散はどちらも正規数でも、重心を引くと相対速度が小さく温度合わせの前の K が非正規数 (1.7×10⁻³¹³ eV)。倍率 4797 で最終の K が相対 6.9×10⁻¹⁰ ずれる (一致の検査だけが捕まえる)
        var d58 = RandomStream.Create(6744481, RandomStreams.InitialVelocity);
        var d58Kept = d58;
        Assert.Throws<InvalidOperationException>(() => InitialVelocities.Generate(new Vec3d[2], [1.0, 0.07002], 3e-302, ref d58Kept, exactTemperature: true));
        Assert.Equal(d58.State, d58Kept.State);
        // I19-P P68: 1 原子・10³⁰⁰ u・0.036 K で分散は正規数でも、Box–Muller の極小の正規乱数で温度合わせの前の ‖v‖² が 2·double.Epsilon (倍率を掛けた後の温度は 34.5 % 高い)
        var p68 = RandomStream.FromState(new RandomStreamState(0, 0x4FC71C71C71C71C7, 0x4FC71C71C71C71C7, 0x77249249249271C7, 261216, RandomStreams.InitialVelocity, false, 0));
        var p68Kept = p68;
        Assert.Throws<InvalidOperationException>(() => InitialVelocities.Generate(new Vec3d[1], [1e300], 0.036, ref p68Kept, removeCenterOfMass: false, exactTemperature: true));
        Assert.Equal(p68.State, p68Kept.State);
        // 通常の尺度の近くでは受ける (同じ 2 原子・同じ seed)
        var ok = random;
        var v = new Vec3d[2];
        InitialVelocities.Generate(v, [39.948, 39.948], 1e-6, ref ok, exactTemperature: true);
        Assert.NotEqual(random.State, ok.State);

        var shared = new Vec3d[2];
        shared[0] = new Vec3d(1, 1, 0);
        var kept = random;
        var thrown = false;
        try { InitialVelocities.Generate(shared, System.Runtime.InteropServices.MemoryMarshal.Cast<Vec3d, double>(shared.AsSpan())[..2], 300, ref kept); }
        catch (ArgumentException) { thrown = true; }
        Assert.True(thrown);
        Assert.Equal(random.State, kept.State);
    }
}
