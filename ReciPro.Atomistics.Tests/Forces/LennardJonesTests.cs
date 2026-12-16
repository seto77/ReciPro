using ReciPro.Atomistics.Forces;
using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Tests.Fixtures;

namespace ReciPro.Atomistics.Tests.Forces;

/// <summary>261216Cl 追加: 全対の LJ (truncated-shifted、r_c = 2.5σ) (M1c)。
/// 二原子の期待値は 40 桁の mpmath、静的 FCC・変位した FCC の値は codex2 の I1-P §3.3〜3.5 (X2-D §6.2・X2-P §2.1 で独立に再計算済み)。
/// 許容は X2-D §6.2・X2-P §2.1〜2.2 の統一案: 二原子の U・F・W は換算で絶対 10⁻¹²、FCC の U/(Nε) は 10⁻¹¹、全系の W は 10⁻⁹、
/// 有限差分は h = 5×10⁻⁶σ で |F − F_FD| ≤ 10⁻⁸ + 10⁻⁷ max(|F|, |F_FD|)</summary>
public class LennardJonesTests
{
    /// <summary>換算単位そのもの (σ = 1 Å、ε = 1 eV、m = 1 u)。換算値と物理値が一致する</summary>
    static readonly LennardJonesScale Reduced = new(1, 1, 1);
    static readonly LennardJonesTS Lj = new(Reduced);

    /// <summary>静的 FCC の a₀/σ と a₀ (Å)</summary>
    const double A0Star = 1.549603424089472, A0 = 5.276399659024653;

    static (ForceResult Result, Vec3d[] Forces) Evaluate(LennardJonesTS lj, Cell cell, IReadOnlyList<Vec3d> positions, double fill = 0)
    {
        var n = positions.Count;
        double[] x = new double[n], y = new double[n], z = new double[n];
        for (var i = 0; i < n; i++) (x[i], y[i], z[i]) = positions[i];
        double[] fx = Enumerable.Repeat(fill, n).ToArray(), fy = Enumerable.Repeat(fill, n).ToArray(), fz = Enumerable.Repeat(fill, n).ToArray();
        var result = lj.Evaluate(new ForceInput(cell, x, y, z), NeighborView.AllPairs, new ForceOutput(fx, fy, fz));
        var forces = new Vec3d[n];
        for (var i = 0; i < n; i++) forces[i] = new Vec3d(fx[i], fy[i], fz[i]);
        return (result, forces);
    }

    static double Energy(LennardJonesTS lj, Cell cell, IReadOnlyList<Vec3d> positions) => Evaluate(lj, cell, positions).Result.PotentialEv;

    /// <summary>軸 axis の周りに angle 回す (Rodrigues)</summary>
    static Matrix3d Rotation(Vec3d axis, double angle)
    {
        var k = axis / axis.Length;
        double c = Math.Cos(angle), s = Math.Sin(angle), t = 1 - c;
        return Matrix3d.FromRows(
            new(t * k.X * k.X + c, t * k.X * k.Y - s * k.Z, t * k.X * k.Z + s * k.Y),
            new(t * k.X * k.Y + s * k.Z, t * k.Y * k.Y + c, t * k.Y * k.Z - s * k.X),
            new(t * k.X * k.Z - s * k.Y, t * k.Y * k.Z + s * k.X, t * k.Z * k.Z + c));
    }

    /// <summary>FCC の各原子を [−amplitude, amplitude]³ の一様乱数で動かす</summary>
    static Vec3d[] Perturbed(LatticeConfiguration fcc, double amplitude, int seed)
    {
        var random = new Random(seed);
        return Array.ConvertAll(fcc.PositionsA, r => r + amplitude * new Vec3d(2 * random.NextDouble() - 1, 2 * random.NextDouble() - 1, 2 * random.NextDouble() - 1));
    }

    static void AssertMixed(double expected, double actual, string what)
        => Assert.True(Math.Abs(actual - expected) <= 1e-8 + 1e-7 * Math.Max(Math.Abs(expected), Math.Abs(actual)), $"{what}: analytic {expected:R}, finite difference {actual:R}");

    [Fact]
    public void Capabilities()
    {
        Assert.Equal(new ForceCapabilities(NeighborRequirement.DynamicPairs, CellChangeSupport.General, VirialKind.ExtensiveEnergyConsistent, 2.5), Lj.Capabilities);
        var ar = new LennardJonesTS(LennardJonesScale.Argon);
        Near.Relative(8.5125, ar.CutoffA, 1e-15, "r_c [A]");
        Assert.Throws<ArgumentOutOfRangeException>(() => new LennardJonesTS(Reduced, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new LennardJonesTS(Reduced, double.NaN));
    }

    [Fact]
    public void LennardJonesTwoAtoms()
    {
        var cell = Cell.Create(Matrix3d.Diagonal(12, 12, 12));
        // (r/σ, U/ε, F_r/(ε/σ), W/ε)。F_r は反発が正
        var table = new[]
        {
            (R: 1.0, U: 0.016316891136, F: 24.0, W: 24.0),
            (R: Math.Pow(2, 1.0 / 6), U: -0.983683108864, F: 0.0, W: 0.0),
            (R: 1.2, U: -0.87464839644707601408, F: -2.211693342223078385, W: -2.654032010667694062),
            (R: 2.49999999, U: -3.8999477994927219488e-10, F: -0.038999478537054444693, W: -0.097498695952641326361),
        };
        foreach (var (r, u, f, w) in table)
        {
            // i を原点、j を +x の r に置く (差の引き算に丸めが入らない)。rᵢⱼ = rᵢ − rⱼ は −x 向きなので、F_r = −Fᵢ,ₓ
            var (result, forces) = Evaluate(Lj, cell, [new(0, 0, 0), new(r, 0, 0)]);
            Near.Absolute(u, result.PotentialEv, 1e-12, $"U({r})");
            Near.Absolute(w, result.VirialEv!.Value, 1e-12, $"W({r})");
            Near.Absolute(f, -forces[0].X, 1e-12, $"F_r({r})");
            Assert.Equal(1, result.PairsWithinCutoff);
            Assert.Equal(Vec3d.Zero, forces[0] + forces[1]);
            Assert.Equal(0, forces[0].Y);

            // 原子の順序を入れ替えても U・W は同じ、力は入れ替わるだけ
            var (swapped, swappedForces) = Evaluate(Lj, cell, [new(r, 0, 0), new(0, 0, 0)]);
            Near.Absolute(result.PotentialEv, swapped.PotentialEv, 1e-15, "U swapped");
            Near.Absolute(result.VirialEv.Value, swapped.VirialEv!.Value, 1e-15, "W swapped");
            Near.Absolute(forces[0].X, swappedForces[1].X, 1e-15, "F swapped");
        }
    }

    [Fact]
    public void LennardJonesTwoAtomsArgonUnits()
    {
        var ar = new LennardJonesTS(LennardJonesScale.Argon);
        var eps = LennardJonesScale.Argon.EpsilonEv;
        var cell = Cell.Create(Matrix3d.Diagonal(40, 40, 40));
        var table = new[]
        {
            (R: 3.405, U: 0.00016844849028782342279, F: 0.072765217607400335264, W: 0.24776556595319814157),
            (R: 3.8219832744934150018, U: -0.010155116757762099143, F: 0.0, W: 0.0),
            (R: 4.086, U: -0.0090294897898236253021, F: -0.0067055978053208682775, W: -0.027399072632541067782),
        };
        foreach (var (r, u, f, w) in table)
        {
            var (result, forces) = Evaluate(ar, cell, [new(0, 0, 0), new(r, 0, 0)]);
            Near.Absolute(u, result.PotentialEv, 1e-12 * eps, $"U({r} A) [eV]");
            Near.Absolute(w, result.VirialEv!.Value, 1e-12 * eps, $"W({r} A) [eV]");
            Near.Absolute(f, -forces[0].X, 1e-12 * eps / 3.405, $"F_r({r} A) [eV/A]");
        }
    }

    [Fact]
    public void CutoffAtAndAroundRc()
    {
        var cell = Cell.Create(Matrix3d.Diagonal(12, 12, 12));
        // r ≥ r_c は正確にゼロ (r_c と、その直後に表せる値、10⁻⁸σ 外)
        foreach (var r in new[] { 2.5, Math.BitIncrement(2.5), 2.50000001, 3.0 })
        {
            var (result, forces) = Evaluate(Lj, cell, [new(0, 0, 0), new(r, 0, 0)]);
            Assert.Equal((0.0, 0.0, 0L), (result.PotentialEv, result.VirialEv!.Value, result.PairsWithinCutoff));
            Assert.Equal(Vec3d.Zero, forces[0]);
        }
        // r_c の直前に表せる値: U は 0 に連続、力は −0.0389994774528 ε/σ (TS は力が不連続)
        var (inside, insideForces) = Evaluate(Lj, cell, [new(0, 0, 0), new(Math.BitDecrement(2.5), 0, 0)]);
        Assert.Equal(1, inside.PairsWithinCutoff);
        Assert.True(Math.Abs(inside.PotentialEv) < 1e-14, $"U(r_c-) = {inside.PotentialEv}");
        Near.Absolute(-0.0389994774528, -insideForces[0].X, 1e-12, "F_r(r_c-)");

        // Ar の単位でも、格納した r_c ちょうどはゼロ、その直前は力が出る
        var ar = new LennardJonesTS(LennardJonesScale.Argon);
        var arCell = Cell.Create(Matrix3d.Diagonal(40, 40, 40));
        Assert.Equal(0, Evaluate(ar, arCell, [new(0, 0, 0), new(ar.CutoffA, 0, 0)]).Result.PairsWithinCutoff);
        Assert.Equal(1, Evaluate(ar, arCell, [new(0, 0, 0), new(Math.BitDecrement(ar.CutoffA), 0, 0)]).Result.PairsWithinCutoff);
        // 周期像を通っても同じ: x = L − r_c は −r_c の像
        Assert.Equal(0, Evaluate(Lj, cell, [new(0, 0, 0), new(12 - 2.5, 0, 0)]).Result.PairsWithinCutoff);
        Assert.Equal(1, Evaluate(Lj, cell, [new(0, 0, 0), new(12 - 2.4, 0, 0)]).Result.PairsWithinCutoff);
    }

    [Fact]
    public void ForceFiniteDifference()
    {
        const double h = 5e-6;
        var cell = Cell.Create(Matrix3d.Diagonal(12, 12, 12));

        // 二原子を一般の向き (0.6, 0.48, 0.64) に置き、j の 3 成分を差分する。2^(1/6) は真の力がゼロ (h = 10⁻⁵ では打ち切り誤差だけで 10⁻⁸ を越える。X2-P §2.2)
        var u = new Vec3d(0.6, 0.48, 0.64);
        foreach (var r in new[] { 1.0, Math.Pow(2, 1.0 / 6), 1.2, 1.8 })
        {
            var p = new[] { new Vec3d(3, 3, 3), new Vec3d(3, 3, 3) + r * u };
            var analytic = Evaluate(Lj, cell, p).Forces[1];
            for (var k = 0; k < 3; k++)
                AssertMixed(Component(analytic, k), FiniteDifference(p, 1, k), $"two atoms r={r} component {k}");
        }

        // 8 原子の乱雑な塊 (r ≥ 0.95σ、どの対も r_c から 2×10⁻³σ 以上離す)。全 24 成分
        var random = new Random(261220);
        Vec3d[] cluster;
        do cluster = Enumerable.Range(0, 8).Select(_ => new Vec3d(3.5 * random.NextDouble(), 3.5 * random.NextDouble(), 3.5 * random.NextDouble())).ToArray();
        while (!Acceptable(cluster));
        var forces = Evaluate(Lj, cell, cluster).Forces;
        for (var i = 0; i < cluster.Length; i++)
            for (var k = 0; k < 3; k++)
                AssertMixed(Component(forces[i], k), FiniteDifference(cluster, i, k), $"cluster atom {i} component {k}");

        double FiniteDifference(Vec3d[] positions, int atom, int k)
        {
            var plus = (Vec3d[])positions.Clone();
            var minus = (Vec3d[])positions.Clone();
            var e = k == 0 ? new Vec3d(h, 0, 0) : k == 1 ? new Vec3d(0, h, 0) : new Vec3d(0, 0, h);
            plus[atom] += e;
            minus[atom] -= e;
            return -(Energy(Lj, cell, plus) - Energy(Lj, cell, minus)) / (2 * h);
        }
        static double Component(Vec3d v, int k) => k == 0 ? v.X : k == 1 ? v.Y : v.Z;
        static bool Acceptable(Vec3d[] p)
        {
            for (var i = 0; i < p.Length; i++)
                for (var j = i + 1; j < p.Length; j++)
                {
                    var r = (p[i] - p[j]).Length;
                    if (r < 0.95 || Math.Abs(r - 2.5) < 2e-3) return false;
                }
            return true;
        }
    }

    [Fact]
    public void VirialFromIsotropicStrain()
    {
        // 分率位置を固め、H と全位置を exp(η) 倍 (r_c は固定)。W = −dU/dη を中心差分 (η, η/2) と Richardson 補外で
        var fcc = FccLattice.Build(A0Star, 5, 5, 5);
        var displaced = (Vec3d[])fcc.PositionsA.Clone();
        displaced[0] += new Vec3d(0.01, 0, 0);
        var direct = Evaluate(Lj, fcc.Cell, displaced).Result.VirialEv!.Value;
        var extrapolated = (4 * Derivative(1e-5 / 2) - Derivative(1e-5)) / 3;
        // 全系の U (約 −3,700 ε) の差なので、補外値は丸めで 10⁻⁸ ほど揺れる。I1-P の補外値 (0.28057756178) との細かい比較はしない
        Near.Relative(direct, extrapolated, 1e-6, "W direct vs Richardson");

        double Derivative(double eta)
        {
            double up = Math.Exp(eta), down = Math.Exp(-eta);
            var plus = Energy(Lj, fcc.Cell.ScaleIsotropically(up), Array.ConvertAll(displaced, r => up * r));
            var minus = Energy(Lj, fcc.Cell.ScaleIsotropically(down), Array.ConvertAll(displaced, r => down * r));
            return -(plus - minus) / (2 * eta);
        }
    }

    [Fact]
    public void StaticFcc500()
    {
        var fcc = FccLattice.Build(A0Star, 5, 5, 5);
        var (result, forces) = Evaluate(Lj, fcc.Cell, fcc.PositionsA, fill: double.NaN); // 出力の前の値 (NaN) は上書きされる
        Near.Absolute(-7.463262038440652, result.PotentialEv / 500, 1e-11, "U/(N eps)");
        Assert.Equal(19500, result.PairsWithinCutoff);
        // 静的平衡: 配置圧力 P* = W/(3V) がゼロ。完全格子では原子の力は対称性で必ずゼロなので、ビリアルの確認が要る (I1-P §3.4)
        Assert.True(Math.Abs(result.VirialEv!.Value / (3 * fcc.Cell.VolumeA3)) <= 1e-11, $"P* = {result.VirialEv.Value / (3 * fcc.Cell.VolumeA3)}");
        foreach (var f in forces)
            Assert.True(Math.Abs(f.X) <= 1e-11 && Math.Abs(f.Y) <= 1e-11 && Math.Abs(f.Z) <= 1e-11, $"force {f}");

        // 同じ配置を Ar の単位で: U/N = −0.07704747261713614 eV
        var ar = new LennardJonesTS(LennardJonesScale.Argon);
        var arFcc = FccLattice.Build(A0, 5, 5, 5);
        var arResult = Evaluate(ar, arFcc.Cell, arFcc.PositionsA).Result;
        Near.Relative(-0.07704747261713614, arResult.PotentialEv / 500, 1e-12, "U/N [eV]");
        Assert.Equal(19500, arResult.PairsWithinCutoff);
    }

    [Fact]
    public void RoundedLatticeResidualPressure()
    {
        // 表示値 5.27639966 Å を厳密な入力にすると P* = −3.8627422354×10⁻⁸ (I1-P §3.4)。a₀ の丸めの検査
        var ar = new LennardJonesTS(LennardJonesScale.Argon);
        var fcc = FccLattice.Build(5.27639966, 5, 5, 5);
        var w = Evaluate(ar, fcc.Cell, fcc.PositionsA).Result.VirialEv!.Value;
        var pStar = w / (3 * fcc.Cell.VolumeA3) / LennardJonesScale.Argon.PressureEvPerA3;
        Near.Absolute(-3.8627422354e-8, pStar, 1e-11, "P* at a = 5.27639966 A");
    }

    [Fact]
    public void DisplacedFccAtom()
    {
        // 静的 FCC の原子 0 (原点) を +0.01σ x へ (I1-P §3.5)
        var fcc = FccLattice.Build(A0Star, 5, 5, 5);
        var p = (Vec3d[])fcc.PositionsA.Clone();
        p[0] += new Vec3d(0.01, 0, 0);
        var (result, forces) = Evaluate(Lj, fcc.Cell, p);
        Near.Absolute(-3731.613777291222, result.PotentialEv, 500 * 1e-11, "U/eps");
        Near.Absolute(-3.45110296960112, forces[0].X, 1e-11, "F_x* of the moved atom");
        Assert.True(Math.Abs(forces[0].Y) <= 1e-12 && Math.Abs(forces[0].Z) <= 1e-12, $"F_y, F_z = {forces[0]}");
        Near.Absolute(0.2805775943861, result.VirialEv!.Value, 1e-9, "W/eps");
        Near.Absolute(0.000201075898295, result.VirialEv.Value / (3 * fcc.Cell.VolumeA3), 2e-12, "P_conf*");

        // 全系の U の差分でも (U ≈ −3700 の差なので丸めは 10⁻⁸ 程度。混合許容に収まる)
        const double h = 5e-6;
        var plus = (Vec3d[])p.Clone(); plus[0] += new Vec3d(h, 0, 0);
        var minus = (Vec3d[])p.Clone(); minus[0] -= new Vec3d(h, 0, 0);
        AssertMixed(forces[0].X, -(Energy(Lj, fcc.Cell, plus) - Energy(Lj, fcc.Cell, minus)) / (2 * h), "F_x* finite difference");
    }

    [Fact]
    public void NetForce()
    {
        // 一般の配置で ‖ΣFᵢ‖ ≤ 10⁻¹² Σ‖Fᵢ‖ (静的 FCC のように右辺が極小になる配置ではこの相対条件を使わない。X2-P §2.1)
        var fcc = FccLattice.Build(A0Star, 4, 4, 4);
        var forces = Evaluate(Lj, fcc.Cell, Perturbed(fcc, 0.05, 261221)).Forces;
        var net = forces.Aggregate(Vec3d.Zero, (a, b) => a + b);
        var total = forces.Sum(f => f.Length);
        Assert.True(total > 10, $"sum |F| = {total}");
        Assert.True(net.Length <= 1e-12 * total, $"|sum F| = {net.Length}, sum |F| = {total}");
    }

    [Fact]
    public void TriclinicAndRotatedDescriptionsAgree()
    {
        // 同じ周期系を、(a, b + a, c) の三斜晶のセルで書いても、全体を回しても、U・W・力は同じ (軸に平行でない経路の検査)
        var fcc = FccLattice.Build(A0Star, 5, 5, 5);
        var p = Perturbed(fcc, 0.05, 261222);
        var (reference, referenceForces) = Evaluate(Lj, fcc.Cell, p);

        var h = fcc.Cell.H;
        var sheared = Cell.Create(Matrix3d.FromColumns(h.Column0, h.Column1 + h.Column0, h.Column2));
        Assert.False(sheared.IsAxisAligned);
        Assert.True(2 * Lj.CutoffA < sheared.MinHeightA);
        var (shearResult, shearForces) = Evaluate(Lj, sheared, p);
        Near.Absolute(reference.PotentialEv, shearResult.PotentialEv, 1e-10, "U sheared");
        Near.Absolute(reference.VirialEv!.Value, shearResult.VirialEv!.Value, 1e-10, "W sheared");
        Assert.Equal(reference.PairsWithinCutoff, shearResult.PairsWithinCutoff);
        for (var i = 0; i < p.Length; i++)
            Assert.True((shearForces[i] - referenceForces[i]).Length < 1e-11, $"force {i} sheared");

        var rotation = Rotation(new Vec3d(1, 2, 3), 0.7);
        var rotated = Cell.Create(rotation * h);
        var (rotResult, rotForces) = Evaluate(Lj, rotated, Array.ConvertAll(p, r => rotation * r));
        Near.Absolute(reference.PotentialEv, rotResult.PotentialEv, 1e-10, "U rotated");
        Near.Absolute(reference.VirialEv.Value, rotResult.VirialEv!.Value, 1e-10, "W rotated");
        for (var i = 0; i < p.Length; i++)
            Assert.True((rotForces[i] - rotation * referenceForces[i]).Length < 1e-11, $"force {i} rotated");
    }

    [Fact]
    public void StaticCompressibility()
    {
        // κ₀* = −(1/V) dV/dP = −3 / (dP/dη)、静的 FCC (K = 0) を exp(±η) に伸縮。解析値 0.01435644915358475 (X2-P §2.1) と相対 0.1 %
        const double eta = 1e-4;
        var fcc = FccLattice.Build(A0Star, 5, 5, 5);
        var dPdEta = (Pressure(eta) - Pressure(-eta)) / (2 * eta);
        Near.Relative(0.01435644915358475, -3 / dPdEta, 1e-3, "kappa_0*");

        double Pressure(double e)
        {
            var cell = fcc.Cell.ScaleIsotropically(Math.Exp(e));
            return Evaluate(Lj, cell, Array.ConvertAll(fcc.PositionsA, r => Math.Exp(e) * r)).Result.VirialEv!.Value / (3 * cell.VolumeA3);
        }
    }

    [Fact]
    public void OverlappingAtomsFail()
    {
        var cell = Cell.Create(Matrix3d.Diagonal(12, 12, 12));
        var e = Assert.Throws<ForceEvaluationException>(() => Evaluate(Lj, cell, [new(1, 1, 1), new(5, 5, 5), new(1, 1, 1)]));
        Assert.Equal((ForceFailureKind.Overlap, 0, 2), (e.Kind, e.Atom, e.OtherAtom));
        // 周期像の上で重なる (x = 0 と x = L)
        var image = Assert.Throws<ForceEvaluationException>(() => Evaluate(Lj, cell, [new(0, 1, 1), new(12, 1, 1)]));
        Assert.Equal(ForceFailureKind.Overlap, image.Kind);
    }

    [Fact]
    public void NonFiniteInputFails()
    {
        var cell = Cell.Create(Matrix3d.Diagonal(12, 12, 12));
        foreach (var bad in new[] { double.NaN, double.PositiveInfinity, double.NegativeInfinity })
        {
            var e = Assert.Throws<ForceEvaluationException>(() => Evaluate(Lj, cell, [new(1, 1, 1), new(2, 2, 2), new(3, 3, 3), new(4, bad, 4)]));
            Assert.Equal((ForceFailureKind.NonFiniteInput, 3), (e.Kind, e.Atom));
        }
        // 極端な近さ (r = 10⁻³⁰σ) で q² が無限大になれば、結果の検査で止まる (原点に置いて差の丸めを避ける)
        var tiny = Assert.Throws<ForceEvaluationException>(() => Evaluate(Lj, cell, [new(0, 0, 0), new(1e-30, 0, 0)]));
        Assert.Equal(ForceFailureKind.NonFiniteResult, tiny.Kind);
    }

    [Fact]
    public void CellTooSmallAndBadArraysRejected()
    {
        // 2·r_c ≥ min h のセルは全対の最小像で数え漏れが起きるので拒む。3³ (Ar 15.83 Å < 17.025 Å) は拒み、4³ は受ける
        var ar = new LennardJonesTS(LennardJonesScale.Argon);
        var small = FccLattice.Build(A0, 3, 3, 3);
        Assert.Throws<ArgumentException>(() => Evaluate(ar, small.Cell, small.PositionsA));
        var four = FccLattice.Build(A0, 4, 4, 4);
        Assert.Equal(256 * 78 / 2, Evaluate(ar, four.Cell, four.PositionsA).Result.PairsWithinCutoff);

        var cell = Cell.Create(Matrix3d.Diagonal(12, 12, 12));
        double[] x = [0, 1], y = [0, 0], z = [0, 0], f2 = new double[2], f3 = new double[3];
        Assert.Throws<ArgumentException>(() => Lj.Evaluate(new ForceInput(cell, x, y, z), NeighborView.AllPairs, new ForceOutput(f2, f2, f3)));
        Assert.Throws<ArgumentException>(() => Lj.Evaluate(new ForceInput(cell, x, y, [0]), NeighborView.AllPairs, new ForceOutput(f2, f2, f2)));
    }
}
