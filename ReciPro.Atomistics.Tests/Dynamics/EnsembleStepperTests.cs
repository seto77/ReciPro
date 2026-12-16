using ReciPro.Atomistics.Dynamics;
using ReciPro.Atomistics.Forces;
using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Neighbors;
using ReciPro.Atomistics.Tests.Fixtures;

namespace ReciPro.Atomistics.Tests.Dynamics;

/// <summary>261216Cl 追加 (M2c): 固定セルの NVE (velocity Verlet) と完成状態。期待値は核と独立に求めたもの
/// (二原子の 1 歩は codex2 X2-P §2.3・I13-D §6.3・I13-P §7 の高精度の計算、時間反転と保存の許容は X2-D §7.6・I13-P §5、
/// 調和振動子は解析式と velocity Verlet の離散の厳密解 (I13-P §6.2))</summary>
public class EnsembleStepperTests(Xunit.Abstractions.ITestOutputHelper output)
{
    static readonly LennardJonesScale ArScale = LennardJonesScale.Argon;
    static readonly LennardJonesScale Unit = new(1, 1, 1); // σ = 1 Å・ε = 1 eV・m = 1 u (τ = 10.1805 fs。換算の時間ではない)
    static readonly LennardJonesTS Ar = new(ArScale);
    static readonly double ArSkin = 0.3 * ArScale.SigmaA;
    /// <summary>低温 (T* = 0.30) の予備参照の格子定数 (設計書 §2.2)。保存と運動量の試験はこの格子から</summary>
    const double AWarm = 5.36259;
    /// <summary>静的 FCC の a₀ (Å)</summary>
    const double A0 = 5.276399659024653;

    /// <summary>Maxwell–Boltzmann の速度 (Å/fs)。System.Random と Box–Muller (試験側の乱数。製品の乱数の系列は M3)。
    /// 成分は原子の順に x・y・z。質量の重みで重心の速度を除き、f = 3N − 3 の温度がちょうど T になるよう倍率を掛ける (I13-P §5.5)</summary>
    static Vec3d[] MaxwellBoltzmann(int n, double temperatureK, double massU, int seed)
    {
        var random = new Random(seed);
        var sd = Math.Sqrt(PhysicalConstants.BoltzmannEvPerK * temperatureK / (PhysicalConstants.MassVelocityToEv * massU));
        double Normal() => Math.Sqrt(-2 * Math.Log(1 - random.NextDouble())) * Math.Cos(2 * Math.PI * random.NextDouble());
        var v = new Vec3d[n];
        var mean = Vec3d.Zero;
        for (var i = 0; i < n; i++) mean += v[i] = sd * new Vec3d(Normal(), Normal(), Normal());
        mean /= n; // 質量が同じなので質量の重みの平均と同じ
        double twice = 0;
        for (var i = 0; i < n; i++)
        {
            v[i] -= mean;
            twice += massU * v[i].LengthSquared;
        }
        var current = PhysicalConstants.MassVelocityToEv * twice / ((3 * n - 3) * PhysicalConstants.BoltzmannEvPerK);
        var factor = Math.Sqrt(temperatureK / current);
        for (var i = 0; i < n; i++) v[i] *= factor;
        return v;
    }

    static double[] Masses(int n, double massU) => Enumerable.Repeat(massU, n).ToArray();

    /// <summary>FCC nc³ の Ar を温度 T* の速度で始める</summary>
    static EnsembleStepper ArFcc(int nc, double a, double temperatureReduced, int seed, bool verlet = true, IForceProvider? forces = null, VerletList? list = null)
    {
        var lattice = FccLattice.Build(a, nc, nc, nc);
        var n = lattice.PositionsA.Length;
        var v = MaxwellBoltzmann(n, temperatureReduced * ArScale.TemperatureK, ArScale.MassU, seed);
        return new EnsembleStepper(forces ?? Ar, lattice.Cell, lattice.PositionsA, v, Masses(n, ArScale.MassU), 0.002 * ArScale.TimeFs,
            list ?? (verlet ? new VerletList(Ar.CutoffA, ArSkin) : null));
    }

    /// <summary>連続の位置 r + H·I (Å)</summary>
    static Vec3d Continuous(EnsembleStepper s, int i)
        => new Vec3d(s.X[i], s.Y[i], s.Z[i]) + s.Cell.H * new Vec3d(s.ImageX[i], s.ImageY[i], s.ImageZ[i]);

    /// <summary>完成状態の写し (失敗の前後の比較用)</summary>
    sealed record Snapshot(long Step, double[] X, double[] Y, double[] Z, int[] Ix, int[] Iy, int[] Iz, double[] Vx, double[] Vy, double[] Vz, double[] Fx, double[] Fy, double[] Fz,
        double U, double K, double T, double? W, double? P, long Pairs, Cell Cell)
    {
        public static Snapshot Of(EnsembleStepper s) => new(s.Step, s.X.ToArray(), s.Y.ToArray(), s.Z.ToArray(), s.ImageX.ToArray(), s.ImageY.ToArray(), s.ImageZ.ToArray(),
            s.Vx.ToArray(), s.Vy.ToArray(), s.Vz.ToArray(), s.Fx.ToArray(), s.Fy.ToArray(), s.Fz.ToArray(), s.PotentialEv, s.KineticEv, s.TemperatureK, s.VirialEv, s.PressureEvPerA3,
            s.PairsWithinCutoff, s.Cell);

        /// <summary>同じ計算の繰り返し (同じ入力・同じ順) なので、値は完全に同じになるはず</summary>
        public void AssertSame(Snapshot other)
        {
            Assert.Equal(Step, other.Step);
            Assert.Equal(Cell.H, other.Cell.H); // 別に組んだ参照の系とも比べるので、同じ実体でなく同じ格子を確かめる
            foreach (var (a, b) in new[] { (X, other.X), (Y, other.Y), (Z, other.Z), (Vx, other.Vx), (Vy, other.Vy), (Vz, other.Vz), (Fx, other.Fx), (Fy, other.Fy), (Fz, other.Fz) })
                Assert.Equal(a, b);
            Assert.Equal(Ix, other.Ix); Assert.Equal(Iy, other.Iy); Assert.Equal(Iz, other.Iz);
            Assert.Equal((U, K, T, W, P, Pairs), (other.U, other.K, other.T, other.W, other.P, other.Pairs));
        }
    }

    static void Advance(EnsembleStepper s, int steps)
    {
        for (var k = 0; k < steps; k++)
            Assert.True(s.TryAdvance(out var failure), failure?.Message);
    }

    // ───────── 二原子の 1 歩 ─────────

    /// <summary>X2-P §2.3・I13-P §4: L* = 8、x* = 2・3.2、v* = ±0.5 (x 成分だけ)、Δt* = 0.002 の 1 歩。換算の期待値 (decimal 60 桁)。
    /// 2 つの尺度 (σ = 1 Å・ε = 1 eV・m = 1 u と Ar) で、近接リストあり・なし (σ = ε = m = 1 で Δt = 0.002 fs と渡す誤りを拾う。I13-P §4.1)</summary>
    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void VelocityVerletOneStep(bool argon, bool verlet)
    {
        var scale = argon ? ArScale : Unit;
        var lj = new LennardJonesTS(scale);
        var (sigma, tau) = (scale.SigmaA, scale.TimeFs);
        var cell = Cell.Create(Matrix3d.Diagonal(8 * sigma, 8 * sigma, 8 * sigma));
        Vec3d[] r = [new(2 * sigma, 0, 0), new(3.2 * sigma, 0, 0)];
        Vec3d[] v = [new(0.5 * sigma / tau, 0, 0), new(-0.5 * sigma / tau, 0, 0)];
        var s = new EnsembleStepper(lj, cell, r, v, Masses(2, scale.MassU), 0.002 * tau, verlet ? new VerletList(lj.CutoffA, 0.3 * sigma) : null);
        Assert.Equal(3, s.DegreesOfFreedom);
        Near.Relative(2.211693342223078, s.Fx[0] / scale.ForceEvPerA, 1e-12, "F1x⁰");
        Assert.True(s.TryAdvance(out var failure), failure?.Message);
        Assert.Equal(1, s.Step);
        Near.Relative(0.002 * tau, s.TimeFs, 1e-15, "t");
        Near.Relative(2.001004423386684, s.X[0] / sigma, 1e-12, "x1'");
        Near.Relative(3.198995576613316, s.X[1] / sigma, 1e-12, "x2'");
        Near.Relative(0.5044036173018128, s.Vx[0] * tau / sigma, 1e-12, "v1x'");
        Near.Relative(-0.5044036173018128, s.Vx[1] * tau / sigma, 1e-12, "v2x'");
        Near.Relative(2.191923959589752, s.Fx[0] / scale.ForceEvPerA, 1e-12, "F1x'");
        Near.Relative(0.2544230091471537, s.KineticEv / scale.EpsilonEv, 1e-12, "K'");
        Near.Relative(-0.8790717032494803, s.PotentialEv / scale.EpsilonEv, 1e-12, "U'");
        Near.Relative(-0.6246486941023266, s.TotalEnergyEv / scale.EpsilonEv, 1e-12, "E'");
        Near.Relative(-2.625905512134011, s.VirialEv!.Value / scale.EpsilonEv, 1e-12, "W'");
        Near.Relative(0.1696153394314358, s.TemperatureK / scale.TemperatureK, 1e-12, "T'");
        Near.Relative(-0.001378293941301890, s.PressureEvPerA3!.Value / scale.PressureEvPerA3, 1e-12, "P'");
        foreach (var c in new[] { s.Y[0], s.Z[0], s.Y[1], s.Z[1], s.Vy[0], s.Vz[0], s.Vy[1], s.Vz[1] }) Assert.Equal(0, c);
        Assert.Equal(1, s.PairsWithinCutoff);
        if (argon) Near.Relative(20.31991766388601, s.TemperatureK, 1e-12, "T' (K)");
    }

    /// <summary>I13-D §6.3: 質量の違う二原子 (換算で m₁ = 1・m₂ = 2、x = 2・3.2、v = 0.5・−0.25 で重心の運動量 0、L = 8、Δt = 0.002、f = 3) の 1 歩 (十進 65 桁)。
    /// 全原子に同じ半キックの係数を使う誤りを拾う。時間の単位は m₁ を基準にする</summary>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void UnequalMassVelocityVerlet(bool argon)
    {
        var scale = argon ? ArScale : Unit;
        var lj = new LennardJonesTS(scale);
        var (sigma, tau) = (scale.SigmaA, scale.TimeFs);
        var cell = Cell.Create(Matrix3d.Diagonal(8 * sigma, 8 * sigma, 8 * sigma));
        Vec3d[] r = [new(2 * sigma, 0, 0), new(3.2 * sigma, 0, 0)];
        Vec3d[] v = [new(0.5 * sigma / tau, 0, 0), new(-0.25 * sigma / tau, 0, 0)];
        var s = new EnsembleStepper(lj, cell, r, v, [scale.MassU, 2 * scale.MassU], 0.002 * tau, new VerletList(lj.CutoffA, 0.3 * sigma));
        Assert.True(s.TryAdvance(out var failure), failure?.Message);
        Near.Relative(2.0010044233866844462, s.X[0] / sigma, 1e-12, "x1'");
        Near.Relative(3.1994977883066577769, s.X[1] / sigma, 1e-12, "x2'");
        Near.Relative(0.50440867791771222457, s.Vx[0] * tau / sigma, 1e-12, "v1'");
        Near.Relative(-0.25220433895885611229, s.Vx[1] * tau / sigma, 1e-12, "v2'");
        Near.Relative(-0.87796961932360261690, s.PotentialEv / scale.EpsilonEv, 1e-12, "U'");
        Near.Relative(-2.6330714365552659755, s.VirialEv!.Value / scale.EpsilonEv, 1e-12, "W'");
        Near.Relative(0.19082108576902076098, s.KineticEv / scale.EpsilonEv, 1e-12, "K'");
        Near.Relative(0.12721405717934717398, s.TemperatureK / scale.TemperatureK, 1e-12, "T'");
        Near.Relative(-0.0014657742610789221703, s.PressureEvPerA3!.Value / scale.PressureEvPerA3, 1e-12, "P'");
    }

    /// <summary>I13-P §7: カットオフの外 (2.501σ) から内 (2.499σ) へ入る二原子の 1 歩 (decimal 60 桁)。F⁰ = 0・U⁰ = 0・力を計算した対 0 で、候補の一覧には既に 1 対ある。
    /// 1 歩の後は作り直しなしで対 1。古い力を使う・力の切断の誤り・候補の一覧と力を計算した対の取り違えを拾う</summary>
    [Fact]
    public void CutoffEntryWithoutRebuild()
    {
        var lj = new LennardJonesTS(Unit);
        var tau = Unit.TimeFs;
        var list = new VerletList(lj.CutoffA, 0.3);
        var s = new EnsembleStepper(lj, Cell.Create(Matrix3d.Diagonal(8, 8, 8)), [new(2, 0, 0), new(4.501, 0, 0)], [new(0.5 / tau, 0, 0), new(-0.5 / tau, 0, 0)],
            [1.0, 1.0], 0.002 * tau, list);
        Assert.Equal((0.0, 0.0, 0L, 1), (s.PotentialEv, s.Fx[0], s.PairsWithinCutoff, list.PairCount));
        var e0 = s.TotalEnergyEv;
        Assert.True(s.TryAdvance(out var failure), failure?.Message);
        Assert.Equal(1, list.Generation);
        Assert.Equal(1, s.PairsWithinCutoff);
        Near.Relative(0.03910807456842754, s.Fx[0], 1e-11, "F1x'");
        Near.Relative(0.5000391080745684, s.Vx[0] * tau, 1e-12, "v1x'");
        Near.Relative(-0.00003905374738160767, s.PotentialEv, 1e-10, "U'");
        Near.Relative(5.585662831631876e-8, s.TotalEnergyEv - e0, 1e-6, "E' − E⁰");
    }

    /// <summary>初期の力 F⁰ を評価している (初期の力をゼロと仮定すると 1 歩目から位置がずれる。X2-P §2.3)。力場を直接呼んだ値と同じ。速度 0 なら K = T = 0</summary>
    [Fact]
    public void InitialForceEvaluated()
    {
        var cell = Cell.Create(Matrix3d.Diagonal(8, 8, 8));
        var lj = new LennardJonesTS(Unit);
        var s = new EnsembleStepper(lj, cell, [new(2, 0, 0), new(3.2, 0, 0)], [Vec3d.Zero, Vec3d.Zero], Masses(2, 1), 0.01);
        double[] fx = new double[2], fy = new double[2], fz = new double[2];
        var direct = lj.Evaluate(new ForceInput(cell, [2, 3.2], [0, 0], [0, 0]), NeighborView.AllPairs, new ForceOutput(fx, fy, fz));
        Assert.True(Math.Abs(s.Fx[0]) > 0.1);
        Near.Relative(direct.PotentialEv, s.PotentialEv, 1e-15, "U⁰");
        Near.Relative(fx[0], s.Fx[0], 1e-15, "F⁰");
        Assert.Equal((0L, 0.0, 0.0), (s.Step, s.KineticEv, s.TemperatureK));
        Near.Relative(direct.VirialEv!.Value / (3 * cell.VolumeA3), s.PressureEvPerA3!.Value, 1e-15, "P⁰");
    }

    // ───────── 完成状態の一貫性 ─────────

    /// <summary>完成状態の K・T・P・E を公開した r・v から計算し直し、U・W・F を力場を直接呼んで求め直す (X2-D §7.6)。
    /// 公開する座標は折り返した直交座標で、分率は [0, 1) をわずかにしかはみ出さない</summary>
    [Fact]
    public void CompletedStateConsistency()
    {
        var s = ArFcc(5, AWarm, 0.58, 261216);
        Advance(s, 60);
        var n = s.AtomCount;
        double twice = 0;
        for (var i = 0; i < n; i++) twice += ArScale.MassU * (s.Vx[i] * s.Vx[i] + s.Vy[i] * s.Vy[i] + s.Vz[i] * s.Vz[i]);
        var kinetic = 0.5 * PhysicalConstants.MassVelocityToEv * twice;
        Near.Relative(kinetic, s.KineticEv, 1e-12, "K");
        Near.Relative(2 * kinetic / ((3 * n - 3) * PhysicalConstants.BoltzmannEvPerK), s.TemperatureK, 1e-12, "T");
        Near.Relative(s.KineticEv + s.PotentialEv, s.TotalEnergyEv, 1e-15, "E");
        Near.Relative(60 * 0.002 * ArScale.TimeFs, s.TimeFs, 1e-14, "t");

        double[] fx = new double[n], fy = new double[n], fz = new double[n];
        var direct = Ar.Evaluate(new ForceInput(s.Cell, s.X, s.Y, s.Z), NeighborView.AllPairs, new ForceOutput(fx, fy, fz));
        Near.Relative(direct.PotentialEv, s.PotentialEv, 1e-12, "U");
        Near.Relative(direct.VirialEv!.Value, s.VirialEv!.Value, 1e-12, "W");
        Assert.Equal(direct.PairsWithinCutoff, s.PairsWithinCutoff);
        Near.Relative((2 * kinetic + direct.VirialEv!.Value) / (3 * s.Cell.VolumeA3), s.PressureEvPerA3!.Value, 1e-12, "P");
        var unit = ArScale.ForceEvPerA;
        for (var i = 0; i < n; i++)
        {
            Near.Absolute(fx[i] / unit, s.Fx[i] / unit, 1e-12, $"Fx[{i}]");
            Near.Absolute(fy[i] / unit, s.Fy[i] / unit, 1e-12, $"Fy[{i}]");
            Near.Absolute(fz[i] / unit, s.Fz[i] / unit, 1e-12, $"Fz[{i}]");
            var f = s.Cell.InverseH * new Vec3d(s.X[i], s.Y[i], s.Z[i]);
            foreach (var c in new[] { f.X, f.Y, f.Z }) Assert.InRange(c, -1e-13, 1 + 1e-13);
        }
    }

    /// <summary>近接リストあり (作り直しを何度も含む) となし (毎歩すべての対) で、同じ軌跡・同じ力になる (リストの評価は全対と丸めまで同じ。M2a)。
    /// 対の数だけでは別の対の出入りを見逃すので、各原子の力も比べる (I13-D §6.4)</summary>
    [Fact]
    public void VerletPathMatchesAllPairsPath()
    {
        var list = new VerletList(Ar.CutoffA, ArSkin);
        var withList = ArFcc(5, AWarm, 0.58, 261217, list: list);
        var allPairs = ArFcc(5, AWarm, 0.58, 261217, verlet: false);
        var (sigma, velocity, energy, force) = (ArScale.SigmaA, ArScale.VelocityAPerFs, ArScale.EpsilonEv, ArScale.ForceEvPerA);
        for (var step = 1; step <= 300; step++)
        {
            Assert.True(withList.TryAdvance(out var f1), f1?.Message);
            Assert.True(allPairs.TryAdvance(out var f2), f2?.Message);
            Assert.Equal(allPairs.PairsWithinCutoff, withList.PairsWithinCutoff);
            if (step % 25 != 0) continue;
            Near.Absolute(allPairs.PotentialEv / energy, withList.PotentialEv / energy, 1e-12, $"U at {step}");
            Near.Absolute(allPairs.VirialEv!.Value / energy, withList.VirialEv!.Value / energy, 1e-12, $"W at {step}");
            for (var i = 0; i < withList.AtomCount; i++)
            {
                var d = Continuous(withList, i) - Continuous(allPairs, i);
                Assert.True(d.Length / sigma <= 1e-12, $"position of atom {i} at step {step} differs by {d.Length / sigma:E3} σ");
                var dv = new Vec3d(withList.Vx[i] - allPairs.Vx[i], withList.Vy[i] - allPairs.Vy[i], withList.Vz[i] - allPairs.Vz[i]);
                Assert.True(dv.Length / velocity <= 1e-12, $"velocity of atom {i} at step {step} differs by {dv.Length / velocity:E3} σ/τ");
                var df = new Vec3d(withList.Fx[i] - allPairs.Fx[i], withList.Fy[i] - allPairs.Fy[i], withList.Fz[i] - allPairs.Fz[i]);
                Assert.True(df.Length / force <= 1e-12, $"force on atom {i} at step {step} differs by {df.Length / force:E3} ε/σ");
            }
        }
        Assert.True(list.Generation >= 3, $"only {list.Generation} builds in 300 steps");
    }

    /// <summary>コンストラクタは入力の配列を写す (後で呼び出し側が書き換えても状態は変わらない)</summary>
    [Fact]
    public void ConstructorCopiesAllInputArrays()
    {
        var lattice = FccLattice.Build(AWarm, 4, 4, 4);
        var n = lattice.PositionsA.Length;
        var v = MaxwellBoltzmann(n, 0.3 * ArScale.TemperatureK, ArScale.MassU, 261224);
        var m = Masses(n, ArScale.MassU);
        var s = new EnsembleStepper(Ar, lattice.Cell, lattice.PositionsA, v, m, 0.002 * ArScale.TimeFs, new VerletList(Ar.CutoffA, ArSkin));
        var before = Snapshot.Of(s);
        Array.Fill(lattice.PositionsA, new Vec3d(1, 2, 3));
        Array.Fill(v, new Vec3d(9, 9, 9));
        Array.Fill(m, 1e9);
        before.AssertSame(Snapshot.Of(s));
        Assert.Equal(ArScale.MassU, s.MassesU[5]);
        var reference = ArFcc(4, AWarm, 0.3, 261224);
        Advance(s, 5);
        Advance(reference, 5);
        Snapshot.Of(reference).AssertSame(Snapshot.Of(s));
    }

    /// <summary>W を返さない力場 (Einstein 模型) は W・P とも null、W = 0 の力場 (力の無い粒子) は W = 0・P = 2K/(3V)。null と 0 を混同しない</summary>
    [Fact]
    public void MissingAndZeroVirialAreDistinct()
    {
        var cell = Cell.Create(Matrix3d.Diagonal(10, 10, 10));
        Vec3d[] r = [new(2, 2, 2), new(7, 7, 7)];
        Vec3d[] v = [new(0.01, 0, 0), new(-0.01, 0, 0)];
        var tethered = new EnsembleStepper(new EinsteinTether(0.5, r), cell, r, v, Masses(2, 4), 1, degreesOfFreedom: 6);
        Assert.Null(tethered.VirialEv);
        Assert.Null(tethered.PressureEvPerA3);
        var free = new EnsembleStepper(new FreeParticles(), cell, r, v, Masses(2, 4), 1);
        Assert.Equal(0, free.VirialEv);
        Near.Relative(2 * free.KineticEv / (3 * cell.VolumeA3), free.PressureEvPerA3!.Value, 1e-15, "P");
        Advance(tethered, 3);
        Advance(free, 3);
        Assert.Null(tethered.PressureEvPerA3);
        Near.Relative(2 * free.KineticEv / (3 * cell.VolumeA3), free.PressureEvPerA3!.Value, 1e-15, "P after 3 steps");
    }

    // ───────── 時間反転・二次精度・運動量・相似則 ─────────

    /// <summary>n 歩進め、速度を反転して n 歩進めると、連続の位置と反転した初期速度に戻る (X2-P §2.5: 折り返した位置と整数の像は面の上の原子で変わりうるので、
    /// 連続の位置の差 Δr = (r − r₀) + H(I − I₀) で比べる。I13-P §5.3)。完全な FCC (a₀、面の上に原子が多い) から T* = 0.30</summary>
    [Fact]
    public void TimeReversal100() => output.WriteLine(RunTimeReversal(100, 1e-12)); // I14-P §6.3: 192 系列の最大 4.2×10⁻¹⁵ σ・8.5×10⁻¹⁴ σ/τ (以前の許容 10⁻¹⁰)

    /// <summary>同じく 1,000 歩 (許容 10⁻¹⁰。I14-P §6.3: 8 系列の最大 2.2×10⁻¹⁴ σ・3.6×10⁻¹³ σ/τ、以前の許容 10⁻⁸)</summary>
    [Fact]
    [Trait("Category", "LongRunning")]
    public void TimeReversal1000() => output.WriteLine(RunTimeReversal(1000, 1e-10));

    static string RunTimeReversal(int steps, double tolerance)
    {
        var s = ArFcc(5, A0, 0.30, 261216);
        var n = s.AtomCount;
        var start = Snapshot.Of(s);
        Vec3d Displacement(int i) => new Vec3d(s.X[i] - start.X[i], s.Y[i] - start.Y[i], s.Z[i] - start.Z[i])
            + s.Cell.H * new Vec3d((double)s.ImageX[i] - start.Ix[i], (double)s.ImageY[i] - start.Iy[i], (double)s.ImageZ[i] - start.Iz[i]);
        Advance(s, steps);
        var moved = Enumerable.Range(0, n).Max(i => Displacement(i).Length);
        Assert.True(moved > 0.05 * ArScale.SigmaA, $"atoms moved only {moved} A");
        s.NegateVelocities();
        Advance(s, steps);
        var (sigma, velocity) = (ArScale.SigmaA, ArScale.VelocityAPerFs);
        double worstR = 0, worstV = 0;
        for (var i = 0; i < n; i++)
        {
            var d = Displacement(i);
            worstR = Math.Max(worstR, Math.Max(Math.Abs(d.X), Math.Max(Math.Abs(d.Y), Math.Abs(d.Z))) / sigma);
            worstV = Math.Max(worstV, Math.Max(Math.Abs(s.Vx[i] + start.Vx[i]), Math.Max(Math.Abs(s.Vy[i] + start.Vy[i]), Math.Abs(s.Vz[i] + start.Vz[i]))) / velocity);
        }
        Assert.True(worstR <= tolerance, $"position error {worstR:E3} σ");
        Assert.True(worstV <= tolerance, $"velocity error {worstV:E3} σ/τ");
        return $"{steps} steps: position {worstR:E3} σ, velocity {worstV:E3} σ/τ";
    }

    /// <summary>Einstein 模型 (独立の調和振動子、質量 1 u と 4 u で角振動数が 2 倍違う) が、velocity Verlet の離散の厳密解と一致する (I13-P §6.2):
    /// z = ωΔt、θ = 2 asin(z/2)、Ω = ω√(1 − z²/4) として xₙ = x₀ cos nθ + (v₀/Ω) sin nθ、vₙ = v₀ cos nθ − Ωx₀ sin nθ。
    /// 半キックの位置・完成状態の速度・原子ごとの質量の取り違えを拾う。三斜晶で、面の近くの基準点 (振動で面を横切る) も含む (変位はセルより十分小さい)</summary>
    [Fact]
    public void HarmonicMatchesDiscreteSolution()
    {
        const double spring = 1.0, dt = 1.0;
        const int steps = 60;
        var cell = Cell.Create(Matrix3d.FromColumns(new(12, 0, 0), new(1.5, 11, 0), new(-1, 2, 13)));
        Vec3d[] anchors = [new(1, 1, 1), new(11.5, 10.5, 12.5), new(6, 5, 0.1), new(0.2, 10.9, 6)]; // 原子 2 は振動で z の面を往復する (I14-P P40。c = (−1, 2, 13) なので x・y にも並進が入る)
        Vec3d[] d0 = [new(0.3, -0.2, 0.1), new(-0.25, 0.35, 0.15), new(0, 0, 0.4), new(0.1, 0.2, -0.3)];
        Vec3d[] v0 = [new(0.01, 0.02, -0.015), new(-0.02, 0, 0.01), new(0.03, -0.01, 0), new(0, 0.025, 0.02)];
        double[] masses = [1, 4, 1, 4];
        var s = new EnsembleStepper(new EinsteinTether(spring, anchors), cell, anchors.Zip(d0, (a, d) => a + d).ToArray(), v0, masses, dt, degreesOfFreedom: 12);
        var crossed = false;
        for (var step = 0; step < steps; step++)
        {
            Advance(s, 1);
            crossed |= s.ImageZ[2] == -1;
        }
        Assert.True(crossed, "atom 2 never crossed the z face");
        Assert.Equal(0, s.ImageZ[2]);
        for (var i = 0; i < 4; i++)
        {
            var omega = Math.Sqrt(spring / (PhysicalConstants.MassVelocityToEv * masses[i]));
            var z = omega * dt;
            var (theta, bigOmega) = (2 * Math.Asin(z / 2), omega * Math.Sqrt(1 - z * z / 4));
            var x = d0[i] * Math.Cos(steps * theta) + Math.Sin(steps * theta) / bigOmega * v0[i];
            var v = v0[i] * Math.Cos(steps * theta) - bigOmega * Math.Sin(steps * theta) * d0[i];
            var d = Continuous(s, i) - anchors[i];
            Assert.True((d - x).Length <= 1e-12, $"atom {i}: position differs from the discrete solution by {(d - x).Length:E3} A");
            var dv = new Vec3d(s.Vx[i], s.Vy[i], s.Vz[i]) - v;
            Assert.True(dv.Length <= 1e-13, $"atom {i}: velocity differs from the discrete solution by {dv.Length:E3} A/fs");
        }
    }

    /// <summary>I13-P §6.3: m = 1 u、ω = 0.02 fs⁻¹ (k = Cmω²)、x₀ = 0.2 Å、v₀ = 0.003 Å/fs、一辺 10 Å の中央で 100 fs。
    /// 解析解からの誤差 D(h) = √[(xₙ − x(t))² + ((vₙ − v(t))/ω)²] が Δt = 5・2.5・1.25 fs で P の値と一致し、半分にするごとに比 3.9〜4.1 (二次精度)</summary>
    [Fact]
    public void HarmonicSecondOrder()
    {
        const double omega = 0.02, x0 = 0.2, v0 = 0.003, totalFs = 100;
        var spring = PhysicalConstants.MassVelocityToEv * 1 * omega * omega;
        Near.Relative(0.04145707866864322, spring, 1e-14, "k");
        var cell = Cell.Create(Matrix3d.Diagonal(10, 10, 10));
        Vec3d[] anchor = [new(5, 5, 5)];
        var (xExact, vExact) = (x0 * Math.Cos(omega * totalFs) + v0 / omega * Math.Sin(omega * totalFs), v0 * Math.Cos(omega * totalFs) - x0 * omega * Math.Sin(omega * totalFs));
        Near.Relative(0.05316524671442377, xExact, 1e-13, "x(100 fs)");
        Near.Relative(-0.004885630216944155, vExact, 1e-13, "v(100 fs)");
        double[] expected = [1.8607223721e-4, 4.6501612570e-5, 1.1624375878e-5];
        var errors = new List<double>();
        foreach (var (dt, k) in new[] { (5.0, 0), (2.5, 1), (1.25, 2) })
        {
            var s = new EnsembleStepper(new EinsteinTether(spring, anchor), cell, [new(5 + x0, 5, 5)], [new(v0, 0, 0)], [1.0], dt, degreesOfFreedom: 3);
            Advance(s, (int)Math.Round(totalFs / dt));
            var error = Math.Sqrt(Math.Pow(s.X[0] - 5 - xExact, 2) + Math.Pow((s.Vx[0] - vExact) / omega, 2));
            Near.Relative(expected[k], error, 1e-6, $"D({dt} fs)");
            errors.Add(error);
        }
        for (var k = 0; k + 1 < errors.Count; k++)
            Assert.InRange(errors[k] / errors[k + 1], 3.9, 4.1);
    }

    /// <summary>全運動量の無次元残差 η = ‖Σmv‖/√(Σm²‖v‖²) が 10⁻¹⁰ 以下 (X2-P §2.4。初期に重心の速度を除き、途中では除かない)</summary>
    [Fact]
    public void MomentumConservation()
    {
        var s = ArFcc(5, AWarm, 0.58, 261218);
        double worst = 0;
        for (var step = 0; step < 1000; step++)
        {
            Assert.True(s.TryAdvance(out var failure), failure?.Message);
            if (step % 50 == 49) worst = Math.Max(worst, MomentumResidual(s));
        }
        Assert.True(worst <= 1e-10, $"momentum residual {worst:E3}");
    }

    /// <summary>261216Cl 追加 (M5a-1、codex2 I13-P P31・I25-D D104 §4.4): 1 歩の移動の上限。自由粒子 (辺 10 Å) が 1 歩で 25 Å (面を 2 回以上またぐ) 動く。
    /// 折り返した後の位置だけを見ると 5 Å の移動に見えるが、上限 1 Å の守りは折り返しの前の Δt·‖v‖ = 25 Å で段 6 に止め、n のまま。守りが無ければ同じ歩は進む。
    /// 境目は「超えれば止める」(ちょうどは進む)。上限は正 (+∞ は検査しない)</summary>
    [Fact]
    public void ExcessiveDriftIsRejectedBeforeWrapping()
    {
        EnsembleStepper Free(double speed, double maxDrift = double.PositiveInfinity) =>
            new(new FreeParticles(), Cell.Create(Matrix3d.Diagonal(10, 10, 10)), [new(1, 1, 1), new(5, 5, 5)], [new(speed, 0, 0), new(-speed, 0, 0)], [1.0, 1.0], 1, maxDriftA: maxDrift);
        Assert.Equal(double.PositiveInfinity, Free(25).MaxDriftA);
        var unguarded = Free(25);
        Assert.True(unguarded.TryAdvance(out _));
        Assert.Equal(6.0, unguarded.X[0], 12);
        var s = Free(25, 1);
        Assert.False(s.TryAdvance(out var failure));
        Assert.Equal((StepStage.Drift, StepFailureKind.ExcessiveDrift, 0, 25.0), (failure.Stage, failure.Kind, failure.Atom, failure.Value));
        Assert.Equal((0L, 1.0), (s.Step, s.X[0]));
        Assert.True(Free(0.5, 0.5).TryAdvance(out _));
        var edge = Free(0.5, Math.BitDecrement(0.5));
        Assert.False(edge.TryAdvance(out var over));
        Assert.Equal((StepFailureKind.ExcessiveDrift, 0.5), (over.Kind, over.Value));
        foreach (var bad in new[] { 0.0, -1.0, double.NaN })
            Assert.Throws<ArgumentOutOfRangeException>(() => Free(0.5, bad));
    }

    /// <summary>261217Cl 追加 (codex2 I26 D111・P113): 移動の長さは二乗和がアンダーフロー・オーバーフローする尺度でも正しい。
    /// 自由粒子 2 個 (辺 10 Å、(0,1,1)・(0,5,5)、速度 ±(1,0,0) Å/fs) で、Δt = 10⁻¹⁷⁰ fs の移動 10⁻¹⁷⁰ Å は上限 5×10⁻¹⁷¹ Å を超えるので止める
    /// (二乗和が 0 になり確定していた)。Δt = 1.6×10⁻¹⁶² fs は上限 1.6×10⁻¹⁶²・1.8×10⁻¹⁶² Å で進む (二乗和が非正規数で長さを 2.2×10⁻¹⁶² Å と誤り止めていた)。
    /// 3 成分の移動 (3,4,0)×10⁻¹⁷⁰ Å は長さ 5×10⁻¹⁷⁰ Å。Δt = 10¹⁵⁵ fs の移動は二乗があふれても長さ 10¹⁵⁵ Å で報告する</summary>
    [Fact]
    public void DriftLimitHandlesUnderflowingSquares()
    {
        EnsembleStepper Free(double dt, double maxDrift, double vy = 0) =>
            new(new FreeParticles(), Cell.Create(Matrix3d.Diagonal(10, 10, 10)), [new(0, 1, 1), new(0, 5, 5)], [new(1, vy, 0), new(-1, -vy, 0)], [1.0, 1.0], dt, maxDriftA: maxDrift);
        var s = Free(1e-170, 5e-171);
        Assert.False(s.TryAdvance(out var failure));
        Assert.Equal((StepStage.Drift, StepFailureKind.ExcessiveDrift, 0, 1e-170), (failure.Stage, failure.Kind, failure.Atom, failure.Value));
        Assert.Equal((0L, 0.0), (s.Step, s.X[0]));
        foreach (var limit in new[] { 1.6e-162, 1.8e-162 })
        {
            var t = Free(1.6e-162, limit);
            Assert.True(t.TryAdvance(out var f), f?.Message);
            Assert.Equal(1L, t.Step);
        }
        Assert.True(Free(3e-170, 5.1e-170, vy: 4.0 / 3).TryAdvance(out _)); // 成分 (3, 4, 0)×10⁻¹⁷⁰ Å
        var three = Free(3e-170, 4.9e-170, vy: 4.0 / 3);
        Assert.False(three.TryAdvance(out var tilted));
        Assert.Equal(5e-170, tilted.Value, 5e-170 * 1e-14);
        var huge = Free(1e155, 1e154);
        Assert.False(huge.TryAdvance(out var over));
        Assert.Equal((StepFailureKind.ExcessiveDrift, 1e155), (over.Kind, over.Value));
    }

    /// <summary>261217Cl 追加 (codex2 I26 D112・P114): 周期の境界を挟んで近づく 2 原子 (σ = ε = m = 1、辺 10σ、x = 0.03σ と 9.27σ、±22σ/τ、Δt = 0.002τ) は、
    /// 停止距離 0.70σ・移動の上限 0.15σ の下で、全対・一覧の再使用 (skin 0.3σ)・作り直し (skin 0.04σ と 0.01σ の cell list) のどれでも同じ CloseApproach
    /// (r = 0.6781478717498253σ、r² = 0.45988453595881745) で段 8 に止まる。失敗の後も一覧は 0 歩目の 1 世代目のまま (試行の候補は捨てる)</summary>
    [Fact]
    public void CloseApproachAcrossTheBoundaryIsFoundByEveryNeighborPath()
    {
        var (sigma, tau) = (Unit.SigmaA, Unit.TimeFs);
        var lj = new LennardJonesTS(Unit, stopDistanceInSigma: 0.70);
        foreach (var list in new VerletList?[] { null, new(lj.CutoffA, 0.3 * sigma), new(lj.CutoffA, 0.04 * sigma), new(lj.CutoffA, 0.01 * sigma, NeighborBuildMethod.CellList) })
        {
            var s = new EnsembleStepper(lj, Cell.Create(Matrix3d.Diagonal(10 * sigma, 10 * sigma, 10 * sigma)), [new(0.03 * sigma, 5 * sigma, 5 * sigma), new(9.27 * sigma, 5 * sigma, 5 * sigma)],
                [new(-22 * sigma / tau, 0, 0), new(22 * sigma / tau, 0, 0)], Masses(2, Unit.MassU), 0.002 * tau, list, maxDriftA: 0.15 * sigma);
            Assert.False(s.TryAdvance(out var failure));
            Assert.Equal((StepStage.Forces, StepFailureKind.ForceEvaluation, ForceFailureKind.CloseApproach), (failure.Stage, failure.Kind, failure.ForceKind));
            Assert.Equal(0.45988453595881745, failure.Value, 1e-12);
            Assert.Equal(0L, s.Step);
            if (list is not null) Assert.Equal((1L, 0L), (list.Generation, list.BuiltAtStep));
        }
    }

    //static double MomentumResidual(EnsembleStepper s) // 261216Cl 変更前 (M4d: BarostatStepperTests からも使う)
    internal static double MomentumResidual(EnsembleStepper s)
    {
        double px = 0, py = 0, pz = 0, norm = 0;
        for (var i = 0; i < s.AtomCount; i++)
        {
            var m = s.MassesU[i];
            (px, py, pz) = (px + m * s.Vx[i], py + m * s.Vy[i], pz + m * s.Vz[i]);
            norm += m * m * (s.Vx[i] * s.Vx[i] + s.Vy[i] * s.Vy[i] + s.Vz[i] * s.Vz[i]);
        }
        return Math.Sqrt(px * px + py * py + pz * pz) / Math.Sqrt(norm);
    }

    /// <summary>相似な 2 つの LJ 系 (Ar と σ = 1 Å・ε = 1 eV・m = 1 u) を同じ換算の条件で走らせると、換算の位置・速度・U/(Nε)・W/(Nε)・T・P が一致する
    /// (単位の取り違えを見つける。設計書 §3 追加 2。I13-P §5.4 の実測で全系 W の差は 3.9×10⁻¹¹ なので、原子あたりで比べる)</summary>
    [Fact]
    public void MassScaledTrajectory()
    {
        var a = ArFcc(5, AWarm, 0.58, 261219);
        var n = a.AtomCount;
        var lattice = FccLattice.Build(AWarm / ArScale.SigmaA, 5, 5, 5);
        var vScale = Unit.VelocityAPerFs / ArScale.VelocityAPerFs;
        var v = Enumerable.Range(0, n).Select(i => vScale * new Vec3d(a.Vx[i], a.Vy[i], a.Vz[i])).ToArray();
        var lj = new LennardJonesTS(Unit);
        var b = new EnsembleStepper(lj, lattice.Cell, lattice.PositionsA, v, Masses(n, 1), 0.002 * Unit.TimeFs, new VerletList(lj.CutoffA, 0.3));
        Near.Relative(a.PotentialEv / ArScale.EpsilonEv, b.PotentialEv, 1e-12, "U⁰");
        for (var step = 1; step <= 200; step++)
        {
            Assert.True(a.TryAdvance(out var f1), f1?.Message);
            Assert.True(b.TryAdvance(out var f2), f2?.Message);
            Assert.Equal(a.PairsWithinCutoff, b.PairsWithinCutoff);
        }
        Near.Absolute(a.PotentialEv / ArScale.EpsilonEv / n, b.PotentialEv / n, 1e-12, "U/(Nε)");
        Near.Absolute(a.VirialEv!.Value / ArScale.EpsilonEv / n, b.VirialEv!.Value / n, 1e-12, "W/(Nε)");
        Near.Relative(a.TemperatureK / ArScale.TemperatureK, b.TemperatureK / Unit.TemperatureK, 1e-10, "T");
        Near.Relative(a.PressureEvPerA3!.Value / ArScale.PressureEvPerA3, b.PressureEvPerA3!.Value / Unit.PressureEvPerA3, 1e-10, "P");
        for (var i = 0; i < n; i++)
        {
            var d = Continuous(a, i) / ArScale.SigmaA - Continuous(b, i);
            Assert.True(d.Length <= 1e-10, $"reduced position of atom {i} differs by {d.Length:E3}");
            var dv = new Vec3d(a.Vx[i], a.Vy[i], a.Vz[i]) / ArScale.VelocityAPerFs - new Vec3d(b.Vx[i], b.Vy[i], b.Vz[i]) / Unit.VelocityAPerFs;
            Assert.True(dv.Length <= 1e-10, $"reduced velocity of atom {i} differs by {dv.Length:E3}");
        }
    }

    // ───────── 折り返しと整数の像 ─────────

    /// <summary>力の無い粒子が三斜晶のセルの面を何度も横切る。連続の位置 r + H·I が r⁰ + v·t と一致し、折り返した分率は [0, 1) をわずかにしかはみ出さない。
    /// 初めに折り返していない位置 (セルの外・負の側) を渡すと、折り返して像を初期値にする</summary>
    [Fact]
    public void WrapKeepsContinuousPositions()
    {
        var cell = Cell.Create(Matrix3d.FromColumns(new(10, 0, 0), new(3, 9, 0), new(-2, 1.5, 11)));
        Vec3d[] r0 = [new(1, 2, 3), new(-25.3, 41.2, -7.7), new(9.999999999999998, 0, 0), new(0, 0, 0)];
        Vec3d[] v = [new(0.37, -0.21, 0.13), new(-0.5, 0.45, 0.61), new(1e-3, 0, 0), new(-0.29, -0.33, -0.41)];
        var s = new EnsembleStepper(new FreeParticles(), cell, r0, v, Masses(4, 12), 0.75, degreesOfFreedom: 12);
        Assert.NotEqual(0, s.ImageX[1]);
        var crossings = 0;
        var previous = Enumerable.Range(0, 4).Select(i => (s.ImageX[i], s.ImageY[i], s.ImageZ[i])).ToArray();
        for (var step = 1; step <= 2000; step++)
        {
            Assert.True(s.TryAdvance(out var failure), failure?.Message);
            for (var i = 0; i < 4; i++)
            {
                if ((s.ImageX[i], s.ImageY[i], s.ImageZ[i]) != previous[i]) crossings++;
                previous[i] = (s.ImageX[i], s.ImageY[i], s.ImageZ[i]);
                var f = cell.InverseH * new Vec3d(s.X[i], s.Y[i], s.Z[i]);
                foreach (var c in new[] { f.X, f.Y, f.Z }) Assert.InRange(c, -1e-13, 1 + 1e-13);
                if (step % 100 != 0) continue;
                var expected = r0[i] + step * 0.75 * v[i];
                Assert.True((Continuous(s, i) - expected).Length <= 1e-10, $"atom {i} at step {step}: {(Continuous(s, i) - expected).Length:E3} A");
            }
        }
        Assert.True(crossings > 300, $"only {crossings} face crossings");
        Assert.Equal(0, s.PotentialEv);
    }

    /// <summary>I13-D D18: 7.9 → 8.1 → 8.3 → 8.5 (一辺 8 Å) と動く粒子の像は 0 → 1 → 1 → 1。面を横切らない歩でも像を試行の側へ書く (2 組の配列の古い値が戻らない)</summary>
    [Fact]
    public void ImageIsCarriedAcrossNonCrossingSteps()
    {
        var s = new EnsembleStepper(new FreeParticles(), Cell.Create(Matrix3d.Diagonal(8, 8, 8)), [new(7.9, 4, 4)], [new(0.2, 0, 0)], [1.0], 1, degreesOfFreedom: 3);
        int[] images = [s.ImageX[0], 0, 0, 0, 0];
        for (var k = 1; k < images.Length; k++)
        {
            Advance(s, 1);
            images[k] = s.ImageX[0];
            Near.Absolute(7.9 + 0.2 * k - 8, s.X[0], 1e-14, $"x at step {k}");
        }
        Assert.Equal(new[] { 0, 1, 1, 1, 1 }, images);
    }

    /// <summary>I13-P §9: 1 歩で面を 3 回横切る (一辺 8 Å、x = 1 Å、v = −19.25 Å/fs、Δt = 1 fs) と x = 5.75 Å・Iₓ = −3 (二進で正確な値)。±1 だけ直す誤りを拾う</summary>
    [Fact]
    public void MultipleBoxCrossingsInOneStep()
    {
        var s = new EnsembleStepper(new FreeParticles(), Cell.Create(Matrix3d.Diagonal(8, 8, 8)), [new(1, 2, 2)], [new(-19.25, 0, 0)], [1.0], 1, degreesOfFreedom: 3);
        Advance(s, 1);
        Assert.Equal((5.75, -3), (s.X[0], s.ImageX[0]));
        Assert.Equal(-18.25, Continuous(s, 0).X);
    }

    /// <summary>I13-D D18・I13-P §3.5: 一辺 8 Å の LJ (σ = 1) で x₀ = −10⁻¹⁷・x₁ = 2.5 の 1 ulp 内側。帯の中なので折り返さず (8 に丸めると対が消える)、対 1・F₀ₓ は P の値</summary>
    [Fact]
    public void NearNegativeBoundaryDoesNotChangeAStationaryPair()
    {
        var lj = new LennardJonesTS(Unit);
        var s = new EnsembleStepper(lj, Cell.Create(Matrix3d.Diagonal(8, 8, 8)), [new(-1e-17, 4, 4), new(Math.BitDecrement(2.5), 4, 4)], [Vec3d.Zero, Vec3d.Zero], [1.0, 1.0], 0.002 * Unit.TimeFs,
            new VerletList(lj.CutoffA, 0.3));
        Assert.Equal((-1e-17, 0), (s.X[0], s.ImageX[0]));
        Assert.Equal(1, s.PairsWithinCutoff);
        Near.Relative(0.03899947745280005, s.Fx[0], 1e-12, "F0x");
        Advance(s, 1);
        Assert.Equal(1, s.PairsWithinCutoff);
        Assert.Equal(0, s.ImageX[0]);

        // 帯の中 (|s| ≤ 4ρ + 64u) は折り返さない: −10⁻¹⁵ は端の規則 (s − n が 1 に丸まる) では救われない大きさ、8 + 2×10⁻¹⁵ は面の外側 (変異試験で帯を外した版を捕まえる)
        var edge = new EnsembleStepper(new FreeParticles(), Cell.Create(Matrix3d.Diagonal(8, 8, 8)), [new(-1e-15, 4, 4), new(8 + 2e-15, 4, 4)], [Vec3d.Zero, Vec3d.Zero], [1.0, 1.0], 1, degreesOfFreedom: 6);
        for (var step = 0; step < 3; step++)
        {
            Assert.Equal((-1e-15, 8 + 2e-15), (edge.X[0], edge.X[1]));
            Assert.Equal((0, 0), (edge.ImageX[0], edge.ImageX[1]));
            Advance(edge, 1);
        }
    }

    /// <summary>折り返しは格子ベクトル H·n を引くだけで、面を越えない成分と動かない成分には丸めを入れない (I13-P §3.1)。
    /// L = 10 (2 の冪でない) の軸に沿うセルで、x が面を越える原子は x′ − 10n が Sterbenz の補題で正確、y・z は進めた値のまま。
    /// 分率から H·(s − n) で作り直す版はこの一致を壊す</summary>
    [Fact]
    public void WrapSubtractsLatticeVectorsExactly()
    {
        const int n = 24;
        var r = new Vec3d[n];
        var v = new Vec3d[n];
        var random = new Random(261225);
        for (var i = 0; i < n; i++)
        {
            var up = i % 2 == 0;
            r[i] = new Vec3d(up ? 9.9 + 0.09 * random.NextDouble() : 0.01 + 0.09 * random.NextDouble(), 1 + 8 * random.NextDouble(), 1 + 8 * random.NextDouble());
            v[i] = new Vec3d(up ? 0.1 + 0.05 * random.NextDouble() : -0.1 - 0.05 * random.NextDouble(), i % 3 == 0 ? 0 : 0.01 * random.NextDouble(), 0);
        }
        var s = new EnsembleStepper(new FreeParticles(), Cell.Create(Matrix3d.Diagonal(10, 10, 10)), r, v, Masses(n, 1), 1, degreesOfFreedom: 3 * n);
        Advance(s, 1);
        for (var i = 0; i < n; i++)
        {
            var image = i % 2 == 0 ? 1 : -1;
            Assert.Equal((image, 0, 0), (s.ImageX[i], s.ImageY[i], s.ImageZ[i]));
            Assert.Equal(r[i].X + v[i].X - 10 * image, s.X[i]);
            Assert.Equal((r[i].Y + v[i].Y, r[i].Z), (s.Y[i], s.Z[i]));
        }
    }

    /// <summary>I13-P P29: 悪条件のセル (2 × [[A, K, K], [K, A, K], [K, K, A]]、真の幅の下限 10 Å) で、
    /// (a) 面のわずかに外の点を一度折り返した後、静止したまま歩を重ねても面の上で行き来しない (帯 4ρ + 64u の中)、
    /// (b) 遠い点 H·(10⁶, 0.25, 0.25) は 1 回では収まらないが、引き直しの上限の中で収まる、(c) 像が int を超える遠さは拒む</summary>
    [Fact]
    public void WrapInIllConditionedCell()
    {
        const double a = 2097156.0825829045, k = 2097152;
        var h = Matrix3d.FromColumns(new(2 * a, 2 * k, 2 * k), new(2 * k, 2 * a, 2 * k), new(2 * k, 2 * k, 2 * a));
        var cell = Cell.Create(h);
        var band = 4 * cell.InverseResidual + 64 * Cell.RoundingUnit;
        Assert.InRange(band, 1e-5, 1e-3);

        var s = new EnsembleStepper(new FreeParticles(), cell, [h * new Vec3d(1.0002, 1.0002, 0.25)], [Vec3d.Zero], [1.0], 1, degreesOfFreedom: 3);
        Assert.Equal((1, 1, 0), (s.ImageX[0], s.ImageY[0], s.ImageZ[0]));
        var (x, y, z) = (s.X[0], s.Y[0], s.Z[0]);
        for (var step = 0; step < 6; step++)
        {
            Advance(s, 1);
            Assert.Equal((x, y, z, 1, 1, 0), (s.X[0], s.Y[0], s.Z[0], s.ImageX[0], s.ImageY[0], s.ImageZ[0]));
        }

        // 帯の中 (面の外側へ band/2) の点は、B の残差 ρ (≤ band/4) があっても折り返さない
        var inside = h * new Vec3d(1 + band / 2, 0.25, 0.25);
        var near = new EnsembleStepper(new FreeParticles(), cell, [inside], [Vec3d.Zero], [1.0], 1, degreesOfFreedom: 3);
        Advance(near, 3);
        Assert.Equal((inside.X, inside.Y, inside.Z, 0, 0, 0), (near.X[0], near.Y[0], near.Z[0], near.ImageX[0], near.ImageY[0], near.ImageZ[0]));

        var far = new EnsembleStepper(new FreeParticles(), cell, [h * new Vec3d(1e6, 0.25, 0.25)], [Vec3d.Zero], [1.0], 1, degreesOfFreedom: 3);
        var f = cell.InverseH * new Vec3d(far.X[0], far.Y[0], far.Z[0]);
        foreach (var c in new[] { f.X, f.Y, f.Z }) Assert.InRange(c, -band, 1 + band);
        Assert.InRange(far.ImageX[0], 999_990, 1_000_010);

        Assert.Throws<ArgumentException>(() => new EnsembleStepper(new FreeParticles(), cell, [h * new Vec3d(3e9, 0.25, 0.25)], [Vec3d.Zero], [1.0], 1, degreesOfFreedom: 3));

        // I14-D D26・I14-P P37: 引き直しの多い例 (以前は 4 回目の後を確かめずに拒んでいた)。I15-D D35: D の例は正確な並進で 3 回に縮み、P の例が 4 回目の確認を通る
        // I15-P P46: 剰余は D・P が正確な有理数で求めた値 (D は 10⁻⁸ Å、P は 10⁻⁶ Å まで。座標の大きさの丸めの範囲)
        foreach (var (diagonal, off, start, images, remainder, tolerance) in new[]
        {
            (2097155.4660083815, 2097152.0, new Vec3d(6932016763, -6932016763, 0), (2000000000, -2000000001, 0),
                new Vec3d(2097152.0951771736, 2097155.370831208, 2097152), 1e-8), // D (q = (t, −t, 0) なので真の分率の z は 0。H·n の積の丸めのままだと像 −1・分率 ≈ 1 になっていた)
            (12345695.487282516, 12345678.0, new Vec3d(74074102974528000, 74074102974528000, 74074102974528000), (1999999999, 1999999999, 1999999999),
                new Vec3d(37000018.61770511, 37000018.61770511, 37000018.61770511), 1e-6), // P (回数だけ増やして H·n の丸めのままだと 37000013.69)
        })
        {
            var hh = Matrix3d.FromColumns(new(diagonal, off, off), new(off, diagonal, off), new(off, off, diagonal));
            var c = Cell.Create(hh);
            var b = 4 * c.InverseResidual + 64 * Cell.RoundingUnit;
            var w = new EnsembleStepper(new FreeParticles(), c, [start], [Vec3d.Zero], [1.0], 1, degreesOfFreedom: 3);
            Assert.Equal(images, (w.ImageX[0], w.ImageY[0], w.ImageZ[0]));
            Assert.True((new Vec3d(w.X[0], w.Y[0], w.Z[0]) - remainder).Length <= tolerance, $"remainder differs by {(new Vec3d(w.X[0], w.Y[0], w.Z[0]) - remainder).Length:E3} A");
            var g = c.InverseH * new Vec3d(w.X[0], w.Y[0], w.Z[0]);
            foreach (var e in new[] { g.X, g.Y, g.Z }) Assert.InRange(e, -b, 1 + b);
            // 連続の位置 r + H·I が入力に戻る (H·I の積の丸めを避けて、成分ごとに補償和で比べる。差は入力の大きさの丸め 10⁻¹⁶·|q| ほど)
            double[] r0 = [w.X[0], w.Y[0], w.Z[0]], q = [start.X, start.Y, start.Z], n = [images.Item1, images.Item2, images.Item3];
            for (var i = 0; i < 3; i++)
            {
                // r + H·I − q を、積の丸めの残差 (FMA) まで補償和で足して求める (素の double の H·I は積と和の丸めだけで 0.5 Å ほど狂う)
                var sum = new ReciPro.Atomistics.Numerics.CompensatedSum();
                sum.Add(r0[i]);
                sum.Add(-q[i]);
                for (var j = 0; j < 3; j++)
                {
                    var hij = i == j ? diagonal : off;
                    var product = hij * n[j];
                    sum.Add(product);
                    sum.Add(Math.FusedMultiplyAdd(hij, n[j], -product));
                }
                Assert.True(Math.Abs(sum.Value) <= 1e-14 * start.Length, $"continuous position {i} differs by {sum.Value:E3} A");
            }
        }
    }

    /// <summary>I14-P P36: 遠い座標の折り返しで H·n の積の丸めが残りの座標を変えない。x = 2000000200000000 Å を L = 1000000.1 Å で N = 2000000000 回引いた正確な剰余は
    /// 390625/8388608 = 0.04656612873077392578125 Å (以前の fl(q − fl(L·n)) は 0 で、Ar の対 (真の距離 8.503 Å &lt; r_c = 8.5125 Å) が消えた)。剰余を直接渡した系と同じ U・F・対の数</summary>
    [Fact]
    public void FarCoordinateWrapKeepsThePair()
    {
        var cell = Cell.Create(Matrix3d.Diagonal(1000000.1, 20, 20));
        var far = new EnsembleStepper(Ar, cell, [new(2000000200000000, 2, 2), new(8.55, 2, 2)], [Vec3d.Zero, Vec3d.Zero], Masses(2, ArScale.MassU), 1, new VerletList(Ar.CutoffA, ArSkin));
        var near = new EnsembleStepper(Ar, cell, [new(0.046566128730773926, 2, 2), new(8.55, 2, 2)], [Vec3d.Zero, Vec3d.Zero], Masses(2, ArScale.MassU), 1, new VerletList(Ar.CutoffA, ArSkin));
        Assert.Equal((0.046566128730773926, 2000000000), (far.X[0], far.ImageX[0]));
        Assert.Equal(1, far.PairsWithinCutoff);
        Near.Relative(-1.0759751144e-6, far.PotentialEv, 1e-9, "U");
        Near.Relative(1.1912087467e-4, far.Fx[0], 1e-9, "F0x");
        Assert.Equal((near.PotentialEv, near.Fx[0], near.Fx[1]), (far.PotentialEv, far.Fx[0], far.Fx[1]));
    }

    /// <summary>I14-P P36: 三斜のセル (成分は 2 進で端数のある値) の遠い座標 (分率 ±2×10⁹ まで) を折り返した r と像 I が、q = r + H·I を正確に満たす。
    /// 比べる値は BigInteger の正確な有理数で求める (double の H·I は積と和の丸めで 10⁻⁶ Å ほど狂うので、比べる側を double で作らない)。
    /// 実装は積の残差 (FMA) と補償和で 10⁻¹⁴ Å ほど。素の和 (補償なし) なら 10⁻⁶ Å ほどずれて捕まる</summary>
    [Fact]
    public void FarWrapMatchesExactTranslation()
    {
        var random = new Random(261231);
        double worst = 0;
        for (var trial = 0; trial < 200; trial++)
        {
            double R(double lo, double hi) => lo + (hi - lo) * random.NextDouble();
            var h = Matrix3d.FromColumns(new(R(12, 20), R(-2, 2), R(-2, 2)), new(R(-3, 3), R(12, 20), R(-2, 2)), new(R(-3, 3), R(-3, 3), R(12, 20)));
            var cell = Cell.Create(h);
            var q = h * new Vec3d(R(-2e9, 2e9), R(-2e9, 2e9), R(-2e9, 2e9));
            var s = new EnsembleStepper(new FreeParticles(), cell, [q], [Vec3d.Zero], [1.0], 1, degreesOfFreedom: 3);
            double[] r = [s.X[0], s.Y[0], s.Z[0]], qq = [q.X, q.Y, q.Z];
            int[] n = [s.ImageX[0], s.ImageY[0], s.ImageZ[0]];
            double[,] hh = { { h.M00, h.M01, h.M02 }, { h.M10, h.M11, h.M12 }, { h.M20, h.M21, h.M22 } };
            for (var i = 0; i < 3; i++)
            {
                // e = r + Σ Hᵢⱼ nⱼ − q を正確に (各 double を m·2ᵉ に分けて、共通の 2 の冪で整数にして足す)
                var terms = new List<(System.Numerics.BigInteger M, int E)> { Split(r[i]), Split(-qq[i]) };
                for (var j = 0; j < 3; j++)
                {
                    var (m, e) = Split(hh[i, j]);
                    terms.Add((m * n[j], e));
                }
                var lowest = terms.Min(t => t.E);
                var total = System.Numerics.BigInteger.Zero;
                foreach (var (m, e) in terms) total += m << (e - lowest);
                var error = Math.Abs(Math.ScaleB((double)total, lowest));
                worst = Math.Max(worst, error);
                Assert.True(error <= 1e-12, $"trial {trial}, axis {i}: r + H·I − q = {error:E3} A");
            }
        }
        output.WriteLine($"largest |r + H·I − q| = {worst:E3} A");

        static (System.Numerics.BigInteger M, int E) Split(double d)
        {
            var bits = BitConverter.DoubleToInt64Bits(d);
            var exponent = (int)((bits >> 52) & 0x7FF);
            var mantissa = bits & 0xFFFFFFFFFFFFFL;
            if (exponent == 0) exponent = 1; else mantissa |= 1L << 52;
            return (bits < 0 ? -new System.Numerics.BigInteger(mantissa) : new System.Numerics.BigInteger(mantissa), exponent - 1075);
        }
    }

    /// <summary>I14-D D26・I14-P P38: 像の範囲は int の全体 (int.MinValue も受ける)。一辺 8 Å で 1 歩に −8 Å ずつ動かし、int.MinValue までは進み、その先は WrapFailed (Value はあふれる像の候補)</summary>
    [Fact]
    public void ImageRangeIncludesIntMinValue()
    {
        var s = new EnsembleStepper(new FreeParticles(), Cell.Create(Matrix3d.Diagonal(8, 8, 8)), [new(8.0 * (int.MinValue + 1) + 0.5, 4, 4)], [new(-8, 0, 0)], [1.0], 1, degreesOfFreedom: 3);
        Assert.Equal((0.5, int.MinValue + 1), (s.X[0], s.ImageX[0]));
        Advance(s, 1);
        Assert.Equal((0.5, int.MinValue), (s.X[0], s.ImageX[0]));
        Assert.False(s.TryAdvance(out var failure));
        Assert.Equal((StepStage.Drift, StepFailureKind.WrapFailed, 0, int.MinValue - 1.0), (failure.Stage, failure.Kind, failure.Atom, failure.Value));
        Assert.Equal(int.MinValue, s.ImageX[0]);
    }

    /// <summary>像が int を超える歩は WrapFailed で、完成状態は n のまま</summary>
    [Fact]
    public void ImageOverflowKeepsCompletedState()
    {
        var s = new EnsembleStepper(new FreeParticles(), Cell.Create(Matrix3d.Diagonal(8, 8, 8)), [new(8.0 * int.MaxValue + 7.5, 4, 4)], [new(1.0, 0, 0)], [1.0], 1, degreesOfFreedom: 3);
        Assert.Equal(int.MaxValue, s.ImageX[0]);
        var before = Snapshot.Of(s);
        Assert.False(s.TryAdvance(out var failure));
        Assert.Equal((StepStage.Drift, StepFailureKind.WrapFailed, 0), (failure.Stage, failure.Kind, failure.Atom));
        Assert.Equal(int.MaxValue + 1.0, failure.Value); // I14-D D28: 以前は x 座標だった
        before.AssertSame(Snapshot.Of(s));
    }

    /// <summary>I14-D D28・I14-P P41: StepFailure.Value は異常を起こした値そのもの。時刻の桁あふれ (Δt = double.MaxValue の 2 歩目) は +∞ (以前は K = 0)、
    /// b 軸の像のあふれは像の候補 (以前は x 座標)</summary>
    [Fact]
    public void FailureValueIsTheOffendingValue()
    {
        var cell = Cell.Create(Matrix3d.Diagonal(8, 8, 8));
        var time = new EnsembleStepper(new FreeParticles(), cell, [new(4, 4, 4)], [Vec3d.Zero], [1.0], double.MaxValue, degreesOfFreedom: 3);
        Advance(time, 1);
        Assert.False(time.TryAdvance(out var f1));
        Assert.Equal((StepStage.Check, StepFailureKind.NonFiniteState, double.PositiveInfinity), (f1.Stage, f1.Kind, f1.Value));
        Assert.Contains("time", f1.Message);
        var image = new EnsembleStepper(new FreeParticles(), cell, [new(1, 8.0 * int.MaxValue + 7.5, 4)], [new(0, 1, 0)], [1.0], 1, degreesOfFreedom: 3);
        Assert.False(image.TryAdvance(out var f2));
        Assert.Equal((StepFailureKind.WrapFailed, int.MaxValue + 1.0), (f2.Kind, f2.Value));
        Assert.Contains("image along b", f2.Message);
    }

    /// <summary>I14-D §4.1: cell list が実際に候補を間引く系 (L = 12 Å、σ = 1 Å、r_list = 2.8 Å で各軸 4 ビン) で、面の上・帯の中の座標
    /// (−10⁻¹⁷・−10⁻¹⁵・12 + 2×10⁻¹⁵ Å) を含めて 100 歩、全対で作るリストと U・W・対の数・位置・速度・力がすべて同じ (一覧が順まで同じなので和も同じ)</summary>
    [Fact]
    public void CellListPathMatchesAllPairsListNearFaces()
    {
        var lj = new LennardJonesTS(Unit);
        var random = new Random(261227);
        var r = new List<Vec3d>();
        for (var a = 0; a < 6; a++)
            for (var b = 0; b < 6; b++)
                for (var c = 0; c < 6; c++)
                    r.Add(new Vec3d(2 * a + 0.1 * (random.NextDouble() - 0.5), 2 * b + 0.1 * (random.NextDouble() - 0.5), 2 * c + 0.1 * (random.NextDouble() - 0.5)));
        (r[0], r[1], r[2]) = (new(-1e-17, 0, 0), new(-1e-15, 0, 2), new(12 + 2e-15, 0, 4)); // 格子点 (0, 0, 0)・(0, 0, 2)・(0, 0, 4) を面の上・帯の中へ
        var v = MaxwellBoltzmann(r.Count, 0.8 * Unit.TemperatureK, 1, 261228);
        var cell = Cell.Create(Matrix3d.Diagonal(12, 12, 12));
        var cells = new VerletList(lj.CutoffA, 0.3, NeighborBuildMethod.CellList);
        var allPairs = new VerletList(lj.CutoffA, 0.3, NeighborBuildMethod.AllPairs);
        var a1 = new EnsembleStepper(lj, cell, r.ToArray(), v, Masses(r.Count, 1), 0.002 * Unit.TimeFs, cells);
        var a2 = new EnsembleStepper(lj, cell, r.ToArray(), v, Masses(r.Count, 1), 0.002 * Unit.TimeFs, allPairs);
        Assert.Equal((4, 4, 4), cells.LastBinCounts);
        Assert.True(cells.LastBuildUsedCellList);
        for (var step = 0; step < 100; step++)
        {
            Advance(a1, 1);
            Advance(a2, 1);
            Snapshot.Of(a2).AssertSame(Snapshot.Of(a1));
        }
        Assert.True(cells.Generation >= 3, $"only {cells.Generation} builds in 100 steps");
        Assert.Equal(allPairs.Generation, cells.Generation);
    }

    // ───────── 失敗とやり直し ─────────

    /// <summary>k 歩目 (近接リストを再使用する歩) の力の評価で例外: false と failure を返し、完成状態 (r・I・v・F・U・W・K・Step) と近接リストは n のまま。
    /// やり直すと中断なしの実行と同じ</summary>
    [Fact]
    public void FailedForceDoesNotAdvance()
    {
        var referenceList = new VerletList(Ar.CutoffA, ArSkin);
        var reference = ArFcc(5, AWarm, 0.58, 261220, list: referenceList);
        Advance(reference, 9);
        var generation9 = referenceList.Generation;
        Advance(reference, 1);
        Assert.Equal(generation9, referenceList.Generation); // 10 歩目は再使用の歩
        Advance(reference, 20);

        var list = new VerletList(Ar.CutoffA, ArSkin);
        var failing = new FailingProvider(Ar);
        var s = ArFcc(5, AWarm, 0.58, 261220, forces: failing, list: list);
        Advance(s, 9);
        var before = Snapshot.Of(s);
        var listBefore = (list.Generation, list.BuiltAtStep, list.PairCount);
        failing.FailAt = failing.Calls; // 10 歩目の評価
        Assert.False(s.TryAdvance(out var failure));
        Assert.Equal((10L, StepStage.Forces, StepFailureKind.ForceEvaluation, 3, 7, 0.25, (ForceFailureKind?)ForceFailureKind.Overlap),
            (failure.AttemptedStep, failure.Stage, failure.Kind, failure.Atom, failure.OtherAtom, failure.Value, failure.ForceKind));
        before.AssertSame(Snapshot.Of(s));
        Assert.Equal(listBefore, (list.Generation, list.BuiltAtStep, list.PairCount));
        Advance(s, 21);
        Snapshot.Of(reference).AssertSame(Snapshot.Of(s));
    }

    /// <summary>近接リストを作り直す歩で失敗させる: 確定したリスト (Generation・BuiltAtStep) は変わらず、候補は捨てる。やり直すと中断なしの実行と同じ</summary>
    [Fact]
    public void FailedStepDoesNotCommitNeighborList()
    {
        var referenceList = new VerletList(Ar.CutoffA, ArSkin);
        var reference = ArFcc(5, AWarm, 0.58, 261221, list: referenceList);
        var rebuildStep = 0;
        for (var step = 1; rebuildStep == 0; step++)
        {
            var generation = referenceList.Generation;
            Assert.True(reference.TryAdvance(out var f), f?.Message);
            if (referenceList.Generation != generation) rebuildStep = step;
            Assert.True(step < 500, "no rebuild in 500 steps");
        }
        Advance(reference, 10);

        var list = new VerletList(Ar.CutoffA, ArSkin);
        var failing = new FailingProvider(Ar);
        var s = ArFcc(5, AWarm, 0.58, 261221, forces: failing, list: list);
        Advance(s, rebuildStep - 1);
        var (generation0, built0, pairs0) = (list.Generation, list.BuiltAtStep, list.PairCount);
        var before = Snapshot.Of(s);
        failing.FailAt = failing.Calls;
        Assert.False(s.TryAdvance(out var failure));
        Assert.Equal(rebuildStep, failure.AttemptedStep);
        Assert.False(list.PreparedRebuild);
        Assert.Equal((generation0, built0, pairs0), (list.Generation, list.BuiltAtStep, list.PairCount));
        before.AssertSame(Snapshot.Of(s));
        Advance(s, 11);
        Assert.Equal(referenceList.Generation, list.Generation);
        Snapshot.Of(reference).AssertSame(Snapshot.Of(s));
    }

    /// <summary>力場の想定外の例外 (ForceEvaluationException 以外) は、近接リストを Discard してから投げ直す。完成状態は n のままで、次の歩はふつうに進む</summary>
    [Fact]
    public void UnexpectedExceptionKeepsStateAndDiscards()
    {
        var failing = new FailingProvider(Ar) { Exception = () => new InvalidOperationException("injected") };
        var list = new VerletList(Ar.CutoffA, ArSkin);
        var s = ArFcc(4, AWarm, 0.3, 261222, forces: failing, list: list);
        Advance(s, 3);
        var before = Snapshot.Of(s);
        failing.FailAt = failing.Calls;
        Assert.Throws<InvalidOperationException>(() => s.TryAdvance(out _));
        before.AssertSame(Snapshot.Of(s));
        Assert.False(list.PreparedRebuild);
        Advance(s, 2); // Prepare を 2 度呼んだことにならない (Discard 済み)
        Assert.Equal(5, s.Step);
    }

    /// <summary>I13-D D16: 近接リストの Prepare 自体が拒まれた (契約に反して外から試行が始められていた) ときは、その試行を捨てない (自分が始めた試行だけを Discard する)</summary>
    [Fact]
    public void FailedPrepareDoesNotDiscardAnExistingTrial()
    {
        var list = new VerletList(Ar.CutoffA, ArSkin);
        var s = ArFcc(4, AWarm, 0.3, 261225, list: list);
        var before = Snapshot.Of(s);
        list.Prepare(new ForceInput(s.Cell, s.X, s.Y, s.Z), 99); // 契約違反: 外から試行を始める
        Assert.Throws<InvalidOperationException>(() => s.TryAdvance(out _));
        before.AssertSame(Snapshot.Of(s));
        list.Commit(); // 外の試行は残っている (Discard されていれば "Commit without Prepare")
    }

    /// <summary>I13-D D17: 初期の力の評価が失敗したら、近接リストを確定しない (例外のまま)</summary>
    [Fact]
    public void InitialEvaluationFailureDoesNotCommit()
    {
        var list = new VerletList(Ar.CutoffA, ArSkin);
        var failing = new FailingProvider(Ar) { FailAt = 0 };
        Assert.Throws<ForceEvaluationException>(() => ArFcc(4, AWarm, 0.3, 261226, forces: failing, list: list));
        Assert.False(list.HasList);
        Assert.False(list.PreparedRebuild);
        Assert.Equal(0, list.Generation);
    }

    /// <summary>I14-D D27・I14-P P42: 力場が非有限の F⁰ を (例外なしに) 返せば、コンストラクタは ForceEvaluationException (NonFiniteResult) で、近接リストを確定しない
    /// (以前は NaN の F⁰ を確定し、最初の半キックで毎回落ちてやり直せなかった)</summary>
    [Fact]
    public void InitialNonFiniteForceDoesNotCommit()
    {
        var list = new VerletList(Ar.CutoffA, ArSkin);
        var e = Assert.Throws<ForceEvaluationException>(() => ArFcc(4, AWarm, 0.3, 261229, forces: new NonFiniteForce(Ar, 5), list: list));
        Assert.Equal((ForceFailureKind.NonFiniteResult, 5), (e.Kind, e.Atom));
        Assert.True(double.IsNaN(e.Value));
        Assert.Equal(0, list.Generation);
        Assert.False(list.PreparedRebuild);
    }

    /// <summary>I14-D D30: 力場の評価の中から同じ積分器の TryAdvance を呼ぶ (再入) と InvalidOperationException で、完成状態は n のまま、その後はふつうに進む
    /// (以前は内側の確定で完成状態と試行が同じ組になり、次の失敗で完成状態が壊れた)</summary>
    [Fact]
    public void ReentryIsRejected()
    {
        var reentrant = new Reentrant(Ar);
        var s = ArFcc(4, AWarm, 0.3, 261230, forces: reentrant);
        Advance(s, 2);
        var before = Snapshot.Of(s);
        reentrant.Target = s;
        var e = Assert.Throws<InvalidOperationException>(() => s.TryAdvance(out _));
        Assert.Contains("re-entry", e.Message);
        before.AssertSame(Snapshot.Of(s));
        reentrant.Target = null;
        var reference = ArFcc(4, AWarm, 0.3, 261230);
        Advance(reference, 5);
        Advance(s, 3);
        Snapshot.Of(reference).AssertSame(Snapshot.Of(s));
    }

    sealed class NonFiniteForce(IForceProvider inner, int atom) : IForceProvider
    {
        public ForceCapabilities Capabilities => inner.Capabilities;
        public ForceResult Evaluate(in ForceInput input, in NeighborView neighbors, ForceOutput output)
        {
            var result = inner.Evaluate(input, neighbors, output);
            output.Fy[atom] = double.NaN;
            return result;
        }
    }

    sealed class Reentrant(IForceProvider inner) : IForceProvider
    {
        public EnsembleStepper? Target { get; set; }
        public ForceCapabilities Capabilities => inner.Capabilities;
        public ForceResult Evaluate(in ForceInput input, in NeighborView neighbors, ForceOutput output)
        {
            Target?.TryAdvance(out _);
            return inner.Evaluate(input, neighbors, output);
        }
    }

    /// <summary>力の評価が成功した後の段の失敗 (段 9: 非有限の速度、段 11: 有限の速度から K が桁あふれ) でも、完成状態と近接リストは n のまま。条件を戻せば次の歩はふつうに進む</summary>
    [Theory]
    [InlineData(double.PositiveInfinity, StepStage.SecondHalfKick)]
    [InlineData(1e300, StepStage.Check)]
    public void LateFailureDoesNotAdvance(double factor, StepStage stage)
    {
        var huge = new ScaledForces(Ar);
        var list = new VerletList(Ar.CutoffA, ArSkin);
        var s = ArFcc(4, AWarm, 0.3, 261223, forces: huge, list: list);
        Advance(s, 2);
        var before = Snapshot.Of(s);
        var listBefore = (list.Generation, list.BuiltAtStep, list.PairCount);
        huge.Factor = factor;
        Assert.False(s.TryAdvance(out var failure));
        Assert.Equal((StepFailureKind.NonFiniteState, stage), (failure.Kind, failure.Stage));
        before.AssertSame(Snapshot.Of(s));
        Assert.Equal(listBefore, (list.Generation, list.BuiltAtStep, list.PairCount));
        Assert.False(list.PreparedRebuild);
        huge.Factor = 1;
        Advance(s, 1);
        Assert.Equal(3, s.Step);
    }

    /// <summary>力に倍率を掛ける包み (非有限の試験用)</summary>
    sealed class ScaledForces(IForceProvider inner) : IForceProvider
    {
        public double Factor { get; set; } = 1;
        public ForceCapabilities Capabilities => inner.Capabilities;
        public ForceResult Evaluate(in ForceInput input, in NeighborView neighbors, ForceOutput output)
        {
            var result = inner.Evaluate(input, neighbors, output);
            for (var i = 0; i < output.Fx.Length; i++) (output.Fx[i], output.Fy[i], output.Fz[i]) = (Factor * output.Fx[i], Factor * output.Fy[i], Factor * output.Fz[i]);
            return result;
        }
    }

    // ───────── 引数と契約 ─────────

    [Fact]
    public void ArgumentsAreChecked()
    {
        var cell = Cell.Create(Matrix3d.Diagonal(20, 20, 20));
        Vec3d[] r = [new(1, 1, 1), new(5, 1, 1)];
        Vec3d[] v = [Vec3d.Zero, Vec3d.Zero];
        double[] m = [1, 1];
        Assert.Throws<ArgumentNullException>(() => new EnsembleStepper(null!, cell, r, v, m, 1));
        Assert.Throws<ArgumentNullException>(() => new EnsembleStepper(Ar, null!, r, v, m, 1));
        Assert.Throws<ArgumentException>(() => new EnsembleStepper(Ar, cell, [], [], [], 1));
        Assert.Throws<ArgumentException>(() => new EnsembleStepper(Ar, cell, r, [Vec3d.Zero], m, 1));
        Assert.Throws<ArgumentException>(() => new EnsembleStepper(Ar, cell, r, v, [1.0], 1));
        foreach (var dt in new[] { 0, -1, double.NaN, double.PositiveInfinity })
            Assert.Throws<ArgumentOutOfRangeException>(() => new EnsembleStepper(Ar, cell, r, v, m, dt));
        foreach (var mass in new[] { 0, -1, double.NaN, double.PositiveInfinity, 1e-320 }) // 1e-320 は有限で正でも半キックの係数が ∞ になる
            Assert.Throws<ArgumentOutOfRangeException>(() => new EnsembleStepper(Ar, cell, r, v, [1, mass], 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new EnsembleStepper(Ar, cell, r, v, m, 1, degreesOfFreedom: 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new EnsembleStepper(Ar, cell, r, v, m, 1, degreesOfFreedom: 7)); // > 3N
        Assert.Throws<ArgumentOutOfRangeException>(() => new EnsembleStepper(Ar, cell, [new(1, 1, 1)], [Vec3d.Zero], [1.0], 1)); // 3N − 3 = 0
        Assert.Throws<ArgumentException>(() => new EnsembleStepper(Ar, cell, r, [Vec3d.Zero, new(double.NaN, 0, 0)], m, 1));
        Assert.Throws<ArgumentException>(() => new EnsembleStepper(Ar, cell, [new(1, 1, 1), new(double.PositiveInfinity, 0, 0)], v, m, 1));
        Assert.Throws<ArgumentException>(() => new EnsembleStepper(Ar, cell, [new(1, 1, 1), new(1e300, 0, 0)], v, m, 1)); // 像が int を超える
        Assert.Throws<NotSupportedException>(() => new EnsembleStepper(new BondedStub(), cell, r, v, m, 1));
        // 近接リストの r_c が力場より小さい: F⁰ の評価で力場が拒む
        Assert.Throws<ArgumentException>(() => new EnsembleStepper(Ar, cell, r, v, m, 1, new VerletList(Ar.CutoffA - 0.1, ArSkin)));
        // 初期の重なり: 力場の例外のまま
        Assert.Throws<ForceEvaluationException>(() => new EnsembleStepper(Ar, cell, [new(1, 1, 1), new(1, 1, 1)], v, m, 1));
        // 3V が桁あふれするセル
        Assert.Throws<ArgumentException>(() => new EnsembleStepper(new FreeParticles(), Cell.Create(Matrix3d.Diagonal(4e106, 4.4e100, 4.8e100)), r, v, m, 1));
        // W の有無が宣言と食い違う力場は力場の誤り (両向き)
        Assert.Throws<InvalidOperationException>(() => new EnsembleStepper(new LyingVirial(VirialKind.ExtensiveEnergyConsistent, null), cell, r, v, m, 1));
        Assert.Throws<InvalidOperationException>(() => new EnsembleStepper(new LyingVirial(VirialKind.Unavailable, 0.0), cell, r, v, m, 1));
        // I14-D D32: 参考の W (DiagnosticOnly) も W を返す。null は力場の誤り (以前は受けた)
        Assert.Throws<InvalidOperationException>(() => new EnsembleStepper(new LyingVirial(VirialKind.DiagnosticOnly, null), cell, r, v, m, 1));
        Assert.Null(new EnsembleStepper(new LyingVirial(VirialKind.DiagnosticOnly, -1.0), cell, r, v, m, 1).PressureEvPerA3);
        // I14-D D32: 使用済みの近接リスト (Generation ≠ 0) は拒む
        var used = new VerletList(Ar.CutoffA, ArSkin);
        _ = new EnsembleStepper(Ar, cell, r, v, m, 1, used);
        Assert.Throws<ArgumentException>(() => new EnsembleStepper(Ar, cell, r, v, m, 1, used));
    }

    /// <summary>I13-D D19・I13-P P30: 既定の f = 3N − 3 は重心の運動を除いた初速度が前提 (残っていれば拒む)。f = 3N なら受ける。速度がすべて 0 は受ける (K = T = 0)</summary>
    [Fact]
    public void CenterOfMassContract()
    {
        var cell = Cell.Create(Matrix3d.Diagonal(10, 10, 10));
        Vec3d[] r = [new(2, 2, 2), new(7, 7, 7)];
        Vec3d[] drifting = [new(0.01, 0, 0), new(0.01, 0, 0)];
        Assert.Throws<ArgumentException>(() => new EnsembleStepper(new FreeParticles(), cell, r, drifting, [1.0, 1.0], 1));
        Assert.Throws<ArgumentException>(() => new EnsembleStepper(new FreeParticles(), cell, r, [new(0.01, 0, 0), new(-0.01, 0, 0)], [1.0, 2.0], 1)); // 質量が違えば単純平均 0 でも運動量は残る
        var kept = new EnsembleStepper(new FreeParticles(), cell, r, drifting, [1.0, 1.0], 1, degreesOfFreedom: 6);
        Assert.True(kept.TemperatureK > 0);
        var balanced = new EnsembleStepper(new FreeParticles(), cell, r, [new(0.02, 0, 0), new(-0.01, 0, 0)], [1.0, 2.0], 1);
        Assert.Equal(3, balanced.DegreesOfFreedom);
        var still = new EnsembleStepper(new FreeParticles(), cell, r, [Vec3d.Zero, Vec3d.Zero], [1.0, 1.0], 1);
        Assert.Equal((0.0, 0.0), (still.KineticEv, still.TemperatureK));
        Advance(still, 2);
        Assert.Equal(0.0, still.TemperatureK);
        // I14-D D29・I14-P P39: 極端な質量でも η を正しく求める (以前は m² が 0 に落ちて全運動が重心の運動の系を受け、m² が ∞ で K = 0 の系を拒んだ)
        Assert.Throws<ArgumentException>(() => new EnsembleStepper(new FreeParticles(), cell, r, [new(1e90, 0, 0), new(1e90, 0, 0)], [1e-180, 1e-180], 1e-90));
        Assert.Throws<ArgumentException>(() => new EnsembleStepper(new FreeParticles(), cell, r, [new(1e60, 0, 0), new(1e60, 0, 0)], [1e-250, 1e-250], 1e-250)); // p = 10⁻¹⁹⁰ の二乗は 0 に落ちる (規格化が要る)
        // I15-D D34: 運動量を先に作る ((m/scale)·v だと 10²⁰⁰/10⁻¹²⁵ が ∞ になり ∞·0 = NaN で素通りした)。運動量がすべて 0 に落ちれば検査できないので拒む
        Assert.Throws<ArgumentException>(() => new EnsembleStepper(new FreeParticles(), cell, r, [Vec3d.Zero, new(1e125, 0, 0)], [1e200, 1e-250], 1));
        Assert.Throws<ArgumentException>(() => new EnsembleStepper(new FreeParticles(), cell, r, [new(1e-310, 1e-310, 1e-310), new(1e141, 0, 0)], [1e200, 1e-250], 1)); // p = 10⁻¹¹⁰ (3 成分)・10⁻¹⁰⁹ で η ≈ 1.09。割り算を先にすると m/scale = ∞ から ∞ ≤ ∞ で通る
        Assert.Throws<ArgumentException>(() => new EnsembleStepper(new FreeParticles(), cell, r, [new(1e-30, 0, 0), new(1e-30, 0, 0)], [1e-300, 1e-300], 1e-300));
        Assert.Equal(6, new EnsembleStepper(new FreeParticles(), cell, r, [new(1e-30, 0, 0), new(1e-30, 0, 0)], [1e-300, 1e-300], 1e-300, degreesOfFreedom: 6).DegreesOfFreedom);
        var heavy = new EnsembleStepper(new FreeParticles(), cell, [new(5, 5, 5)], [Vec3d.Zero], [1e160], 1, degreesOfFreedom: 3);
        Assert.Equal(0.0, heavy.KineticEv);
        var heavyPair = new EnsembleStepper(new FreeParticles(), cell, r, [Vec3d.Zero, Vec3d.Zero], [1e200, 1e200], 1, degreesOfFreedom: 6);
        Assert.Equal(0.0, heavyPair.KineticEv);
    }

    sealed class BondedStub : IForceProvider
    {
        public ForceCapabilities Capabilities { get; } = new(NeighborRequirement.FixedBonds, CellChangeSupport.FixedOnly, VirialKind.Unavailable, null);
        public ForceResult Evaluate(in ForceInput input, in NeighborView neighbors, ForceOutput output) => throw new InvalidOperationException();
    }

    sealed class LyingVirial(VirialKind declared, double? returned) : IForceProvider
    {
        public ForceCapabilities Capabilities { get; } = new(NeighborRequirement.None, CellChangeSupport.General, declared, null);
        public ForceResult Evaluate(in ForceInput input, in NeighborView neighbors, ForceOutput output)
        {
            output.Fx.Clear(); output.Fy.Clear(); output.Fz.Clear();
            return new ForceResult(0, returned, 0);
        }
    }

    // ───────── エネルギーの保存 ─────────

    /// <summary>X2-P §2.4 の作り方: FCC 500 (a = 5.36259 Å) を T_init* = 0.58 で始め (等分配で約 0.30 になる)、warmup 歩の後の measure 歩で
    /// e = E/(Nε) の標準偏差・最大−最小・回帰直線の区間の変化 (歩の番号を中心化した最小二乗の傾き × (M − 1)。I13-P §5.2)、全運動量の残差を測る</summary>
    static (double Sd, double Range, double Drift, double Momentum, double MeanT) Conservation(int warmup, int measure, int seed)
    {
        var s = ArFcc(5, AWarm, 0.58, seed);
        Advance(s, warmup);
        var n = s.AtomCount;
        var e = new double[measure];
        double momentum = 0, meanT = 0;
        for (var k = 0; k < measure; k++)
        {
            Assert.True(s.TryAdvance(out var failure), failure?.Message);
            e[k] = s.TotalEnergyEv / (n * ArScale.EpsilonEv);
            meanT += s.TemperatureK / ArScale.TemperatureK / measure;
            if (k % 100 == 99) momentum = Math.Max(momentum, MomentumResidual(s));
        }
        var mean = e.Average();
        var sd = Math.Sqrt(e.Sum(x => (x - mean) * (x - mean)) / measure);
        var tMean = (measure - 1) / 2.0;
        var slope = Enumerable.Range(0, measure).Sum(k => (k - tMean) * (e[k] - mean)) / Enumerable.Range(0, measure).Sum(k => (k - tMean) * (k - tMean));
        return (sd, e.Max() - e.Min(), slope * (measure - 1), momentum, meanT);
    }

    /// <summary>X2-D §7.6・I13-P §5.2 の合格: 5,000 + 10,000 歩で SD(e) ≤ 5×10⁻⁵、最大−最小 ≤ 2×10⁻⁴、回帰の変化 ≤ 10⁻⁴、運動量 ≤ 10⁻¹⁰</summary>
    [Theory]
    [Trait("Category", "LongRunning")]
    [InlineData(261216)]
    [InlineData(261217)]
    [InlineData(261218)]
    [InlineData(261219)]
    public void NveEnergyConservation(int seed)
    {
        var (sd, range, drift, momentum, meanT) = Conservation(5000, 10000, seed);
        output.WriteLine($"seed {seed}: mean T* {meanT:F5}, SD(e) {sd:E3}, max-min {range:E3}, drift {drift:E3}, momentum {momentum:E3}");
        Assert.InRange(meanT, 0.25, 0.35);
        Assert.True(sd <= 5e-5, $"SD(e) = {sd:E3}");
        Assert.True(range <= 2e-4, $"max − min = {range:E3}");
        Assert.True(Math.Abs(drift) <= 1e-4, $"drift = {drift:E3}");
        Assert.True(momentum <= 1e-10, $"momentum = {momentum:E3}");
    }

    /// <summary>CI 用の短い保存の試験 (500 + 2,000 歩、約 8.6 ps)。許容は I13-P §5.2 (24 系列の実測の最大の約 2 倍)</summary>
    [Fact]
    public void ShortNveEnergyConservation()
    {
        var (sd, range, drift, momentum, meanT) = Conservation(500, 2000, 261216);
        output.WriteLine($"mean T* {meanT:F5}, SD(e) {sd:E3}, max-min {range:E3}, drift {drift:E3}, momentum {momentum:E3}");
        Assert.True(sd <= 2.5e-5, $"SD(e) = {sd:E3}");
        Assert.True(range <= 1e-4, $"max − min = {range:E3}");
        Assert.True(Math.Abs(drift) <= 8e-5, $"drift = {drift:E3}");
        Assert.True(momentum <= 1e-10, $"momentum = {momentum:E3}");
    }
}
