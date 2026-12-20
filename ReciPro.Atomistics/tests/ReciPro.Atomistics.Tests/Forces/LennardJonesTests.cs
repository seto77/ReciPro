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
    /// <summary>261216Cl 追加: 換算単位そのもの (σ = 1 Å、ε = 1 eV、m = 1 u)。換算値と物理値が一致する</summary>
    static readonly LennardJonesScale Reduced = new(1, 1, 1);
    static readonly LennardJonesTS Lj = new(Reduced); // 261216Cl 追加

    /// <summary>261216Cl 追加: 静的 FCC の a₀/σ と a₀ (Å)</summary>
    const double A0Star = 1.549603424089472, A0 = 5.276399659024653;

    static (ForceResult Result, Vec3d[] Forces) Evaluate(LennardJonesTS lj, Cell cell, IReadOnlyList<Vec3d> positions, double fill = 0) // 261216Cl 追加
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

    static double Energy(LennardJonesTS lj, Cell cell, IReadOnlyList<Vec3d> positions) => Evaluate(lj, cell, positions).Result.PotentialEv; // 261216Cl 追加

    /// <summary>261216Cl 追加: 軸 axis の周りに angle 回す (Rodrigues)</summary>
    static Matrix3d Rotation(Vec3d axis, double angle)
    {
        var k = axis / axis.Length;
        double c = Math.Cos(angle), s = Math.Sin(angle), t = 1 - c;
        return Matrix3d.FromRows(
            new(t * k.X * k.X + c, t * k.X * k.Y - s * k.Z, t * k.X * k.Z + s * k.Y),
            new(t * k.X * k.Y + s * k.Z, t * k.Y * k.Y + c, t * k.Y * k.Z - s * k.X),
            new(t * k.X * k.Z - s * k.Y, t * k.Y * k.Z + s * k.X, t * k.Z * k.Z + c));
    }

    /// <summary>261216Cl 追加: FCC の各原子を [−amplitude, amplitude]³ の一様乱数で動かす</summary>
    static Vec3d[] Perturbed(LatticeConfiguration fcc, double amplitude, int seed)
    {
        var random = new Random(seed);
        return Array.ConvertAll(fcc.PositionsA, r => r + amplitude * new Vec3d(2 * random.NextDouble() - 1, 2 * random.NextDouble() - 1, 2 * random.NextDouble() - 1));
    }

    static void AssertMixed(double expected, double actual, string what) // 261216Cl 追加
        => Assert.True(double.IsFinite(expected) && double.IsFinite(actual) // 261216Cl 追加 (M1d): NaN どうしの比較は偽なので、非有限も明示して落とす
            && Math.Abs(actual - expected) <= 1e-8 + 1e-7 * Math.Max(Math.Abs(expected), Math.Abs(actual)), $"{what}: analytic {expected:R}, finite difference {actual:R}");

    /// <summary>261216Cl 追加 (M1d): 丸めの範囲の一致 (値の大きさに比例した 10⁻¹⁴、ゼロの近くは絶対 10⁻¹⁴)</summary>
    static void AssertRounding(double expected, double actual, string what) => Near.Absolute(expected, actual, 1e-14 * Math.Max(1, Math.Abs(expected)), what);

    [Fact] // 261216Cl 追加
    public void Capabilities()
    {
        Assert.Equal(new ForceCapabilities(NeighborRequirement.DynamicPairs, CellChangeSupport.General, VirialKind.ExtensiveEnergyConsistent, 2.5), Lj.Capabilities);
        var ar = new LennardJonesTS(LennardJonesScale.Argon);
        Near.Relative(8.5125, ar.CutoffA, 1e-15, "r_c [A]");
        Near.Relative(8.5125, ar.Capabilities.InteractionRangeA!.Value, 1e-15, "interaction range [A]"); // 261216Cl 追加 (M1d): 周期像の条件に使う距離は Å (σ 単位でない)
        Assert.Throws<ArgumentOutOfRangeException>(() => new LennardJonesTS(Reduced, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new LennardJonesTS(Reduced, double.NaN));
        // 261216Cl 追加 (I6): 倍精度で扱えない尺度。σ = 10⁻¹⁷⁰ Å は (10⁻⁶σ)² がアンダーフローして重なりを見逃し、σ = 10¹⁶⁰ Å は r_c² が桁あふれする (codex2 I6-D・I6-P)
        foreach (var sigma in new[] { 1e-170, 1e160 })
            Assert.Throws<ArgumentOutOfRangeException>(() => new LennardJonesTS(new LennardJonesScale(sigma, 1, 1)));
    }

    [Fact] // 261216Cl 追加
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
            // 261216Cl 変更 (M1d): 作用反作用とゼロの成分も、ビット一致でなく丸めの範囲で判定する (作者の方針)
            Assert.True((forces[0] + forces[1]).Length <= 1e-14 * Math.Max(1, Math.Abs(f)), $"F_i + F_j = {forces[0] + forces[1]}");
            Assert.True(Math.Abs(forces[0].Y) <= 1e-14 * Math.Max(1, Math.Abs(f)) && Math.Abs(forces[0].Z) <= 1e-14 * Math.Max(1, Math.Abs(f)), $"F_y, F_z = {forces[0]}");

            // 原子の順序を入れ替えても U・W は同じ、力は入れ替わるだけ
            var (swapped, swappedForces) = Evaluate(Lj, cell, [new(r, 0, 0), new(0, 0, 0)]);
            AssertRounding(result.PotentialEv, swapped.PotentialEv, "U swapped"); // 261216Cl 変更 (M1d): 絶対 10⁻¹⁵ は W = 24 の 1 ulp (3.6×10⁻¹⁵) より厳しかった
            AssertRounding(result.VirialEv.Value, swapped.VirialEv!.Value, "W swapped"); // 261216Cl 変更 (M1d)
            AssertRounding(forces[0].X, swappedForces[1].X, "F swapped"); // 261216Cl 変更 (M1d)
        }
    }

    [Fact] // 261216Cl 追加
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

    [Fact] // 261216Cl 追加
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

    [Fact] // 261216Cl 追加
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
        var (clusterResult, forces) = Evaluate(Lj, cell, cluster); // 261216Cl 変更 (M1d): W も使う
        for (var i = 0; i < cluster.Length; i++)
            for (var k = 0; k < 3; k++)
                AssertMixed(Component(forces[i], k), FiniteDifference(cluster, i, k), $"cluster atom {i} component {k}");
        // 261216Cl 追加 (M1d): 周期像を越えない塊では W = Σ rᵢⱼ·Fᵢⱼ = Σ rᵢ·Fᵢ (W の符号と対の向きの検査。codex2 I3-P P07)
        Assert.True(cluster.All(r => r.X < 3.5 && r.Y < 3.5 && r.Z < 3.5)); // 差の各成分が L/2 = 6 未満 → 丸めの像は 0
        Near.Relative(cluster.Zip(forces, Vec3d.Dot).Sum(), clusterResult.VirialEv!.Value, 1e-12, "W = sum r_i . F_i");

        double FiniteDifference(Vec3d[] positions, int atom, int k) // 261216Cl 追加
        {
            var plus = (Vec3d[])positions.Clone();
            var minus = (Vec3d[])positions.Clone();
            var e = k == 0 ? new Vec3d(h, 0, 0) : k == 1 ? new Vec3d(0, h, 0) : new Vec3d(0, 0, h);
            plus[atom] += e;
            minus[atom] -= e;
            return -(Energy(Lj, cell, plus) - Energy(Lj, cell, minus)) / (2 * h);
        }
        static double Component(Vec3d v, int k) => k == 0 ? v.X : k == 1 ? v.Y : v.Z; // 261216Cl 追加
        static bool Acceptable(Vec3d[] p) // 261216Cl 追加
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

    [Fact] // 261216Cl 追加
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

        double Derivative(double eta) // 261216Cl 追加
        {
            double up = Math.Exp(eta), down = Math.Exp(-eta);
            var plus = Energy(Lj, fcc.Cell.ScaleIsotropically(up), Array.ConvertAll(displaced, r => up * r));
            var minus = Energy(Lj, fcc.Cell.ScaleIsotropically(down), Array.ConvertAll(displaced, r => down * r));
            return -(plus - minus) / (2 * eta);
        }
    }

    [Fact] // 261216Cl 追加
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

    [Fact] // 261216Cl 追加
    public void RoundedLatticeResidualPressure()
    {
        // 表示値 5.27639966 Å を厳密な入力にすると P* = −3.8627422354×10⁻⁸ (I1-P §3.4)。a₀ の丸めの検査
        var ar = new LennardJonesTS(LennardJonesScale.Argon);
        var fcc = FccLattice.Build(5.27639966, 5, 5, 5);
        var w = Evaluate(ar, fcc.Cell, fcc.PositionsA).Result.VirialEv!.Value;
        var pStar = w / (3 * fcc.Cell.VolumeA3) / LennardJonesScale.Argon.PressureEvPerA3;
        Near.Absolute(-3.8627422354e-8, pStar, 1e-11, "P* at a = 5.27639966 A");
    }

    [Fact] // 261216Cl 追加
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
        // 261216Cl 変更 (M1d): 期待値を 30 桁の独立計算 (double の入力を正確に写したもの) に替え、許容を 10⁻⁹ → 10⁻¹¹ に締めた。
        // 以前の 0.2805775943861 は double の計算から来ていて 7×10⁻¹¹ ずれており、10⁻⁹ では W の小さな誤りを見逃した (codex2 I3-P P07)
        Near.Absolute(0.2805775944595232, result.VirialEv!.Value, 1e-11, "W/eps");
        Near.Absolute(2.010758983475004e-4, result.VirialEv.Value / (3 * fcc.Cell.VolumeA3), 1e-14, "P_conf*");
        // 261216Cl 追加 (M1d): 静的格子との差。全系の大きな和の共通の丸めが打ち消すので、差はさらに締められる
        var (staticResult, _) = Evaluate(Lj, fcc.Cell, fcc.PositionsA);
        Near.Absolute(0.2805775944357878, result.VirialEv.Value - staticResult.VirialEv!.Value, 1e-12, "Delta W/eps");
        Near.Absolute(0.01724192910384159, result.PotentialEv - staticResult.PotentialEv, 1e-10, "Delta U/eps");

        // 全系の U の差分でも (U ≈ −3700 の差なので丸めは 10⁻⁸ 程度。混合許容に収まる)
        const double h = 5e-6;
        var plus = (Vec3d[])p.Clone(); plus[0] += new Vec3d(h, 0, 0);
        var minus = (Vec3d[])p.Clone(); minus[0] -= new Vec3d(h, 0, 0);
        AssertMixed(forces[0].X, -(Energy(Lj, fcc.Cell, plus) - Energy(Lj, fcc.Cell, minus)) / (2 * h), "F_x* finite difference");
    }

    [Fact] // 261216Cl 追加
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

    [Fact] // 261216Cl 追加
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

    [Fact] // 261216Cl 追加
    public void StaticCompressibility()
    {
        // κ₀* = −(1/V) dV/dP = −3 / (dP/dη)、静的 FCC (K = 0) を exp(±η) に伸縮。解析値 0.01435644915358475 (X2-P §2.1) と相対 10⁻⁵
        // 261216Cl 変更 (M1d): 相対 0.1 % → 10⁻⁵ (0.1 % では圧力の小さな誤りを見逃した。codex2 I3-P P07)。
        // 261216Cl 追加 (I4): 中心差分の相対の打ち切り誤差は約 73.5η² ≈ 7.4×10⁻⁷ (実測 7.35×10⁻⁷。codex2 I4-P §4)。許容 10⁻⁵ はその 14 倍ほど
        const double eta = 1e-4;
        var fcc = FccLattice.Build(A0Star, 5, 5, 5);
        var dPdEta = (Pressure(eta) - Pressure(-eta)) / (2 * eta);
        Near.Relative(0.01435644915358475, -3 / dPdEta, 1e-5, "kappa_0*");

        double Pressure(double e) // 261216Cl 追加
        {
            var cell = fcc.Cell.ScaleIsotropically(Math.Exp(e));
            return Evaluate(Lj, cell, Array.ConvertAll(fcc.PositionsA, r => Math.Exp(e) * r)).Result.VirialEv!.Value / (3 * cell.VolumeA3);
        }
    }

    [Fact] // 261216Cl 追加
    public void OverlappingAtomsFail()
    {
        var cell = Cell.Create(Matrix3d.Diagonal(12, 12, 12));
        var e = Assert.Throws<ForceEvaluationException>(() => Evaluate(Lj, cell, [new(1, 1, 1), new(5, 5, 5), new(1, 1, 1)]));
        Assert.Equal((ForceFailureKind.Overlap, 0, 2), (e.Kind, e.Atom, e.OtherAtom));
        // 周期像の上で重なる (x = 0 と x = L)
        var image = Assert.Throws<ForceEvaluationException>(() => Evaluate(Lj, cell, [new(0, 1, 1), new(12, 1, 1)]));
        Assert.Equal(ForceFailureKind.Overlap, image.Kind);

        // 261216Cl 追加 (M1d): 軸に沿わないセルの周期像の上の重なり。以前は直交 → 分率 → 直交の往復の丸めで r ≈ 10⁻¹⁴ が残り、
        // 10¹⁹⁶ ほどの有限の力を返していた (同じ系を軸に沿って書けば止まるのに。codex2 I3-D R03・I3-P P01)
        var rotation = Rotation(new Vec3d(1, 2, 3), 0.7);
        var rotated = Cell.Create(rotation * Matrix3d.Diagonal(12, 12, 12));
        var p0 = rotation * new Vec3d(1, 2, 3);
        foreach (var shift in new[] { rotated.H.Column0, rotated.H.Column0 + rotated.H.Column1 - rotated.H.Column2 })
        {
            var e2 = Assert.Throws<ForceEvaluationException>(() => Evaluate(Lj, rotated, [p0, new(4, 5, 6), p0 + shift]));
            Assert.Equal((ForceFailureKind.Overlap, 0, 2), (e2.Kind, e2.Atom, e2.OtherAtom));
            Assert.True(e2.Value < 1e-24, $"r^2 = {e2.Value}"); // 残るのは丸めだけ
        }
        // 三斜晶で、変位がちょうど格子ベクトル b (codex2 I3-D の例 H = [[6, 1, 0], [0, 7, 0], [0, 0, 10]])。丸めの像を直交座標の差から引くので厳密に 0
        var triclinic = Cell.Create(Matrix3d.FromRows(new(6, 1, 0), new(0, 7, 0), new(0, 0, 10)));
        var b = Assert.Throws<ForceEvaluationException>(() => Evaluate(Lj, triclinic, [new(0, 0, 0), new(1, 7, 0)]));
        Assert.Equal((ForceFailureKind.Overlap, 0.0), (b.Kind, b.Value));
        // 重なりの距離 10⁻⁶σ の内側は重なりで止まる (σ = 1)。261216Cl 変更 (I4): 外側は計算する (巨大でも有限なら値を返す。σ ≠ 1 の境界は OverlapThresholdScalesWithSigma。codex2 I4-D)
        var near = Assert.Throws<ForceEvaluationException>(() => Evaluate(Lj, cell, [new(0, 0, 0), new(0.9e-6, 0, 0)]));
        Assert.Equal(ForceFailureKind.Overlap, near.Kind);
        Assert.Equal(1e-6, LennardJonesTS.OverlapDistanceInSigma);
    }

    /// <summary>261216Cl 追加 (M5a-1、codex2 I13-P P31・I25): 停止の距離。既定は重なりの距離 (以前と同じ)。0.7σ にすると、σ = 3.4 Å でも 0.7σ の直前は CloseApproach (Value = r²)、
    /// ちょうどと直後は計算する (重なりと同じ境界の規約)。重なりの内側は Overlap のまま (種類の順)。範囲外の停止の距離は拒む。
    /// ふつうの配置では U・W・F が既定と丸めまで同じ (判定だけを足し、模型は変えない)</summary>
    [Fact]
    public void StopDistanceRejectsFiniteCloseApproach()
    {
        Assert.Equal(LennardJonesTS.OverlapDistanceInSigma, Lj.StopDistanceInSigma);
        var scale = new LennardJonesScale(3.4, 1, 1);
        var lj = new LennardJonesTS(scale, stopDistanceInSigma: 0.7);
        var cell = Cell.Create(Matrix3d.Diagonal(20, 20, 20));
        var limit = 0.7 * 3.4;
        var close = Assert.Throws<ForceEvaluationException>(() => Evaluate(lj, cell, [new(0, 0, 0), new(5, 5, 5), new(Math.BitDecrement(limit), 0, 0)]));
        Assert.Equal((ForceFailureKind.CloseApproach, 0, 2), (close.Kind, close.Atom, close.OtherAtom));
        Assert.Equal(Math.BitDecrement(limit) * Math.BitDecrement(limit), close.Value);
        foreach (var r in new[] { limit, Math.BitIncrement(limit) })
            Assert.Equal(1, Evaluate(lj, cell, [new(0, 0, 0), new(r, 0, 0)]).Result.PairsWithinCutoff);
        var overlap = Assert.Throws<ForceEvaluationException>(() => Evaluate(lj, cell, [new(0, 0, 0), new(1e-7, 0, 0)]));
        Assert.Equal(ForceFailureKind.Overlap, overlap.Kind);
        foreach (var bad in new[] { 0.5e-6, 2.5, 3, double.NaN, double.PositiveInfinity })
            Assert.Throws<ArgumentOutOfRangeException>(() => new LennardJonesTS(scale, stopDistanceInSigma: bad));
        // ふつうの配置 (乱した FCC) では既定と同じ値
        var lattice = FccLattice.Build(1.6, 4, 4, 4);
        var random = new Random(261216);
        var r0 = lattice.PositionsA.Select(p => p + new Vec3d(0.05 * random.NextDouble(), 0.05 * random.NextDouble(), 0.05 * random.NextDouble())).ToArray();
        var (a, fa) = Evaluate(Lj, lattice.Cell, r0);
        var (b, fb) = Evaluate(new LennardJonesTS(Reduced, stopDistanceInSigma: 0.7), lattice.Cell, r0);
        Assert.Equal((a.PotentialEv, a.VirialEv, a.PairsWithinCutoff), (b.PotentialEv, b.VirialEv, b.PairsWithinCutoff));
        Assert.Equal(fa, fb);
    }

    [Fact] // 261216Cl 追加 (I4)
    public void OverlapThresholdScalesWithSigma()
    {
        // σ = 2 Å (ε = 1 eV) で、重なりの距離 10⁻⁶σ = 2×10⁻⁶ Å の直前は重なり、ちょうどと直後は計算する (有限の巨大な値)。
        // 閾値から σ² を落とす誤り・比較を ≥ から > にする誤りを拾う。閾値の長さを先に作って二乗するので、ちょうどの r² は閾値の二乗と同じ double になる (codex2 I4-D・I4-P §5・§6)
        foreach (var sigma in new[] { 2, 3.4 }) // 261216Cl 変更 (M1e): σ = 3.4 も (旧い 10⁻⁶·10⁻⁶·σ² の順では、ちょうどの r が重なり側に入る値。codex2 I5-D)
        {
            var lj = new LennardJonesTS(new LennardJonesScale(sigma, 1, 1));
            //var cell = Cell.Create(Matrix3d.Diagonal(12, 12, 12)); // 261216Cl 変更前 (σ = 3.4 では r_c = 8.5 Å で 2·r_c > 12)
            var cell = Cell.Create(Matrix3d.Diagonal(20, 20, 20)); // 261216Cl 変更 (M1e)
            var limit = LennardJonesTS.OverlapDistanceInSigma * sigma;
            var inside = Assert.Throws<ForceEvaluationException>(() => Evaluate(lj, cell, [new(0, 0, 0), new(Math.BitDecrement(limit), 0, 0)]));
            Assert.Equal((ForceFailureKind.Overlap, 0, 1), (inside.Kind, inside.Atom, inside.OtherAtom));
            foreach (var r in new[] { limit, Math.BitIncrement(limit) })
            {
                var (result, forces) = Evaluate(lj, cell, [new(0, 0, 0), new(r, 0, 0)]);
                Assert.Equal(1, result.PairsWithinCutoff);
                Assert.True(double.IsFinite(result.PotentialEv) && result.PotentialEv > 1e72 && double.IsFinite(forces[0].X), $"sigma = {sigma}, r = {r:R}: U = {result.PotentialEv}");
            }
        }
    }

    [Fact] // 261216Cl 追加 (M1d)
    public void TriclinicCutoffAndImages()
    {
        // 三斜晶 H = [[7, 1, 0], [0, 6, 0], [0, 0, 21]] (行で書いた。列 a = (7, 0, 0)、b = (1, 6, 0)、c = (0, 0, 21)。min h = 6 > 2 r_c)。
        // r_c ちょうどは周期像を通っても厳密にゼロ、その 1 ulp 内側は力が出る (以前は往復の丸めで境界が 1 ulp 動いた。codex2 I3-P P01)
        var cell = Cell.Create(Matrix3d.FromRows(new(7, 1, 0), new(0, 6, 0), new(0, 0, 21)));
        Assert.False(cell.IsAxisAligned);
        foreach (var r in new Vec3d[] { new(2.5, 0, 0), new(3.5, 6, 0), new(-3.5, -6, 0) }) // 直接、b を足した像、−b を足した像 (どれも最小像は x 方向に r_c ちょうど)
        {
            var (result, forces) = Evaluate(Lj, cell, [new(0, 0, 0), r]);
            Assert.Equal(0, result.PairsWithinCutoff);
            Assert.True(result.PotentialEv == 0 && result.VirialEv == 0 && forces[0] == Vec3d.Zero && forces[1] == Vec3d.Zero, $"r = {r}: U = {result.PotentialEv}, W = {result.VirialEv}, F = {forces[0]}");
        }
        foreach (var r in new Vec3d[] { new(Math.BitDecrement(2.5), 0, 0), new(1 + Math.BitDecrement(2.5), 6, 0) })
        {
            var (result, forces) = Evaluate(Lj, cell, [new(0, 0, 0), r]);
            Assert.Equal(1, result.PairsWithinCutoff);
            Near.Absolute(-0.0389994774528, -forces[0].X, 1e-12, $"F_r(r_c-) via image {r}");
        }
        var overlap = Assert.Throws<ForceEvaluationException>(() => Evaluate(Lj, cell, [new(0, 0, 0), new(1, 6, 0)]));
        Assert.Equal(ForceFailureKind.Overlap, overlap.Kind);
    }

    [Fact] // 261216Cl 追加 (M1d)
    public void ShearedFcc500()
    {
        // 静的 FCC 5³ (換算) のセルと位置に、せん断 A = [[1, 0.25, 0], [0, 1, 0], [0, 0, 1]] を掛ける。各原子は同等 (Bravais 格子) なので力はゼロ。
        // 期待値は 30 桁の独立計算 (double の入力を正確に写したもの)。対の数が 19,500 から変わり、三斜晶の経路の U・W を値で押さえる (codex2 I3-P P07)
        var fcc = FccLattice.Build(A0Star, 5, 5, 5);
        var shear = Matrix3d.FromRows(new(1, 0.25, 0), new(0, 1, 0), new(0, 0, 1));
        var cell = Cell.Create(shear * fcc.Cell.H);
        Assert.False(cell.IsAxisAligned);
        var (result, forces) = Evaluate(Lj, cell, Array.ConvertAll(fcc.PositionsA, r => shear * r));
        Assert.Equal(18500, result.PairsWithinCutoff);
        Near.Absolute(-2680.4956634063852, result.PotentialEv, 1e-9, "U/eps sheared");
        // 261216Cl 追加 (I4): W の許容 10⁻⁸ は W ≈ 15,570 に対する相対 6.4×10⁻¹³ (見出しの全系 W の 10⁻⁹ は |W| が小さい静的 FCC 向け。実測の誤差 2.5×10⁻¹²。codex2 I4-D・I4-P §4)
        Near.Absolute(15569.720334157216, result.VirialEv!.Value, 1e-8, "W/eps sheared");
        Assert.True(forces.Max(f => Math.Max(Math.Abs(f.X), Math.Max(Math.Abs(f.Y), Math.Abs(f.Z)))) <= 1e-11, "forces vanish by symmetry");
    }

    [Fact] // 261216Cl 追加 (M1d)
    public void NonDefaultCutoff()
    {
        // r_c = 3σ: r = 2.5σ でも U はずらした値、力はずらさない値 (40 桁の mpmath)。r_c ちょうどはゼロ、1 ulp 内側は力が出る
        var lj3 = new LennardJonesTS(Reduced, 3);
        Assert.Equal(3.0, lj3.Capabilities.InteractionRangeA!.Value);
        var cell = Cell.Create(Matrix3d.Diagonal(12, 12, 12));
        var (result, forces) = Evaluate(lj3, cell, [new(0, 0, 0), new(2.5, 0, 0)]);
        Near.Absolute(-0.010837449391761223, result.PotentialEv, 1e-12, "U(2.5) with r_c = 3");
        Near.Absolute(-0.0389994774528, -forces[0].X, 1e-12, "F_r(2.5) with r_c = 3");
        Near.Absolute(-0.097498693632, result.VirialEv!.Value, 1e-12, "W(2.5) with r_c = 3");
        Assert.Equal(0, Evaluate(Lj, cell, [new(0, 0, 0), new(2.5, 0, 0)]).Result.PairsWithinCutoff); // 既定の 2.5σ では寄与ゼロ
        Assert.Equal(0, Evaluate(lj3, cell, [new(0, 0, 0), new(3, 0, 0)]).Result.PairsWithinCutoff);
        var (edge, edgeForces) = Evaluate(lj3, cell, [new(0, 0, 0), new(Math.BitDecrement(3.0), 0, 0)]);
        Assert.Equal(1, edge.PairsWithinCutoff);
        Assert.True(Math.Abs(edge.PotentialEv) < 1e-14, $"U(r_c-) = {edge.PotentialEv}");
        Near.Absolute(-0.01094383007709229, -edgeForces[0].X, 1e-12, "F_r(r_c-) with r_c = 3");
    }

    [Fact] // 261216Cl 追加
    public void NonFiniteInputFails()
    {
        var cell = Cell.Create(Matrix3d.Diagonal(12, 12, 12));
        //foreach (var bad in new[] { double.NaN, double.PositiveInfinity, double.NegativeInfinity }) // 261216Cl 変更前 (I4: ここから)
        //{
        //    var e = Assert.Throws<ForceEvaluationException>(() => Evaluate(Lj, cell, [new(1, 1, 1), new(2, 2, 2), new(3, 3, 3), new(4, bad, 4)]));
        //    Assert.Equal((ForceFailureKind.NonFiniteInput, 3), (e.Kind, e.Atom));
        //    Assert.Equal(bad, e.Value);
        //} // 261216Cl 変更前 (I4: ここまで)
        foreach (var bad in new[] { double.NaN, double.PositiveInfinity, double.NegativeInfinity })
            for (var k = 0; k < 3; k++) // 261216Cl 変更 (I4): Y だけでなく X・Z の成分も (報告の値を常に Y にする誤りを拾う。codex2 I4-P §6)
            {
                var p = new Vec3d(k == 0 ? bad : 4, k == 1 ? bad : 4, k == 2 ? bad : 4);
                var e = Assert.Throws<ForceEvaluationException>(() => Evaluate(Lj, cell, [new(1, 1, 1), new(2, 2, 2), new(3, 3, 3), p]));
                Assert.Equal((ForceFailureKind.NonFiniteInput, 3), (e.Kind, e.Atom));
                Assert.Equal(bad, e.Value); // 261216Cl 追加 (M1d): 値は非有限の成分そのもの (NaN も Equal で一致とみなす)
            }
        // 261216Cl 変更 (M1d): 極端な近さ (r = 10⁻³⁰σ) は重なりの距離 10⁻⁶σ の内側なので重なりで止まる (以前は q² の無限大で非有限の結果)
        var tiny = Assert.Throws<ForceEvaluationException>(() => Evaluate(Lj, cell, [new(0, 0, 0), new(1e-30, 0, 0)]));
        Assert.Equal(ForceFailureKind.Overlap, tiny.Kind);
        // 10⁻⁵σ は重なりの外なので計算し、q² (10⁶⁰) の和が有限でも力 (10⁶⁶ 程度) は有限のまま返る。止めるのは積分器の近接の距離 (M2)
        Assert.True(double.IsFinite(Evaluate(Lj, cell, [new(0, 0, 0), new(1e-5, 0, 0)]).Forces[0].X));

        // 261216Cl 追加 (M1d): 座標は有限でも差が非有限 (±double.MaxValue) なら、軸に沿うセルでも三斜晶でも非有限の結果で止まる
        var tri = Cell.Create(Matrix3d.FromRows(new(12, 1, 0), new(0, 12, 0), new(0, 0, 12)));
        //foreach (var c in new[] { cell, tri }) // 261216Cl 変更前 (M1e で FarCoordinatesRejectedBeforeWriting へ: ここから)
        //{
        //    var far = Assert.Throws<ForceEvaluationException>(() => Evaluate(Lj, c, [new(double.MaxValue, 0, 0), new(-double.MaxValue, 0, 0)]));
        //    Assert.Equal((ForceFailureKind.NonFiniteResult, 0, 1), (far.Kind, far.Atom, far.OtherAtom));
        //} // 261216Cl 変更前 (M1e: ここまで)
        // 261216Cl 変更 (M1e): 像を確かに決められないほど遠い座標は、非有限の結果になる前に ArgumentException で拒む (FarCoordinatesRejectedBeforeWriting)
        foreach (var c in new[] { cell, tri })
            Assert.Throws<ArgumentException>(() => Evaluate(Lj, c, [new(double.MaxValue, 0, 0), new(-double.MaxValue, 0, 0)]));
    }

    [Fact] // 261216Cl 追加 (M1e)
    public void FarCoordinatesRejectedBeforeWriting()
    {
        // 分率座標の誤差は座標の大きさに比例する。像を確かに決められない座標 (±double.MaxValue、7·2⁶⁰⁰) は、出力を書く前に ArgumentException (codex2 I4-D・I5-D・I5-P)。
        // M1d では像を引いた残りの r² が +∞ になって NonFiniteResult だった。今は誤差の見積もり 2ρ·S ≥ ½ で計算の前に止まる
        foreach (var c in new[] { Cell.Create(Matrix3d.Diagonal(12, 12, 12)), Cell.Create(Matrix3d.FromRows(new(12, 1, 0), new(0, 12, 0), new(0, 0, 12))) })
            foreach (var far in new[] { (double.MaxValue, -double.MaxValue), (Math.ScaleB(7.0, 600), 0.0) })
                for (var k = 0; k < 3; k++) // 遠い値を X・Y・Z の成分に順に置く (分率座標の最大を 1 成分だけで測る誤りを拾う)
                {
                    double[][] r = [[0, 0], [0, 0], [0, 0]];
                    r[k] = [far.Item1, far.Item2];
                    double[] fx = [7, 7], fy = [7, 7], fz = [7, 7];
                    Assert.Throws<ArgumentException>(() => Lj.Evaluate(new ForceInput(c, r[0], r[1], r[2]), NeighborView.AllPairs, new ForceOutput(fx, fy, fz)));
                    Assert.Equal(new double[] { 7, 7, 7, 7, 7, 7 }, fx.Concat(fy).Concat(fz).ToArray()); // 出力は書いていない
                }

        // 遠くても確かに決められる座標 (セル 10⁵ 個ぶん離した対。位置の丸め ulp(1.2×10⁶) ≈ 2×10⁻¹⁰ Å の分だけずれる) は、近くに置いた同じ対と丸めの範囲で一致する
        var cube = Cell.Create(Matrix3d.Diagonal(12, 12, 12));
        var near = Evaluate(Lj, cube, [new(0.5, 0.25, 0.75), new(1.7, 0.25, 0.75)]);
        var shifted = Evaluate(Lj, cube, [new(0.5 + 12e5, 0.25 - 12e5, 0.75), new(1.7 - 12e5, 0.25, 0.75 + 12e5)]);
        Assert.Equal(1, shifted.Result.PairsWithinCutoff);
        Near.Relative(near.Result.PotentialEv, shifted.Result.PotentialEv, 1e-8, "U far vs near");
        Near.Relative(near.Forces[0].X, shifted.Forces[0].X, 1e-8, "F far vs near");
    }

    [Fact] // 261216Cl 追加
    public void CellTooSmallAndBadArraysRejected()
    {
        // 2·r_c ≥ min h のセルは全対の最小像で数え漏れが起きるので拒む。3³ (Ar 15.83 Å < 17.025 Å) は拒み、4³ は受ける
        var ar = new LennardJonesTS(LennardJonesScale.Argon);
        var small = FccLattice.Build(A0, 3, 3, 3);
        Assert.Throws<ArgumentException>(() => Evaluate(ar, small.Cell, small.PositionsA));
        var four = FccLattice.Build(A0, 4, 4, 4);
        Assert.Equal(256 * 78 / 2, Evaluate(ar, four.Cell, four.PositionsA).Result.PairsWithinCutoff);

        var cell = Cell.Create(Matrix3d.Diagonal(12, 12, 12));
        // 261216Cl 変更 (M1d): 長さの検査は、出力を別々の配列にして試す (同じ配列だと重なりの検査でも落ちて、長さの検査を確かめられない)
        double[] x = [0, 1], y = [0, 0], z = [0, 0], fx = new double[2], fy = new double[2], fz = new double[2], f3 = new double[3];
        Assert.Throws<ArgumentException>(() => Lj.Evaluate(new ForceInput(cell, x, y, z), NeighborView.AllPairs, new ForceOutput(fx, fy, f3)));
        Assert.Throws<ArgumentException>(() => Lj.Evaluate(new ForceInput(cell, x, y, [0]), NeighborView.AllPairs, new ForceOutput(fx, fy, fz)));

        // 261216Cl 追加 (M1d): 幅が 2 r_c ちょうどのセルは拒む。対角のセルの幅は辺そのもの (以前は V/‖b×c‖ の丸めで 5.000000000000001 になり通っていた。codex2 I3-D R05・I3-P P04)
        Assert.Throws<ArgumentException>(() => Evaluate(Lj, Cell.Create(Matrix3d.Diagonal(5, 6.1, 8.5)), [new(0, 0, 0), new(1.2, 0, 0)]));
        Assert.Throws<ArgumentException>(() => Evaluate(Lj, Cell.Create(Matrix3d.Diagonal(Math.BitDecrement(5.0), 6.1, 8.5)), [new(0, 0, 0), new(1.2, 0, 0)]));
        //Assert.Equal(1, Evaluate(Lj, Cell.Create(Matrix3d.Diagonal(Math.BitIncrement(5.0), 6.1, 8.5)), [new(0, 0, 0), new(1.2, 0, 0)]).Result.PairsWithinCutoff); // 261216Cl 変更前 (M1e で余裕の内側になった)

        // 261216Cl 追加 (M1e): 幅は真の幅の下限と比べ、r_c に相対 10⁻¹² と距離の丸めを足す (codex2 I5-D・I5-P)。
        // 対角の 1 ulp 上と 5(1 + 5×10⁻¹³) は余裕の内側なので拒み、5(1 + 2×10⁻¹²) は受ける
        foreach (var l in new[] { Math.BitIncrement(5.0), 5 * (1 + 5e-13) })
            Assert.Throws<ArgumentException>(() => Evaluate(Lj, Cell.Create(Matrix3d.Diagonal(l, 6.1, 8.5)), [new(0, 0, 0), new(1.2, 0, 0)]));
        Assert.Equal(1, Evaluate(Lj, Cell.Create(Matrix3d.Diagonal(5 * (1 + 2e-12), 6.1, 8.5)), [new(0, 0, 0), new(1.2, 0, 0)]).Result.PairsWithinCutoff);
        // 一般のセルで、計算した幅は 5 を超えるのに真の幅が 5 以下のもの (列で書く)。どれも拒む:
        // I4-P P09 (a = (5, 1, 0)、真の幅はちょうど 5)、P08 (真の幅 5 + 7×10⁻¹⁶ で余裕の内側) の 2 つ、
        // I5-P (対角 514.0824901326172・非対角 510、真の幅 4.99999999999989)、I5-D (対角 10⁴ と 10012.252451266355 の L 型、真の幅 4.99999999985)
        foreach (var (a, b, c) in new (Vec3d, Vec3d, Vec3d)[]
        {
            (new(5, 1, 0), new(0, 6.1, 0), new(0, 0, 8.5)),
            (new(3, 4.000000000000001, 0), new(-6, 4.5, 0), new(0, 0, 6.1)),
            (new(3, 4.000000000000001, 0), new(-6, 4.5, 0), new(0, 0, 6.3)),
            (new(514.0824901326172, 510, 510), new(510, 514.0824901326172, 510), new(510, 510, 514.0824901326172)),
            (new(1e4, 1e4, 1e4), new(1e4, 10012.252451266355, 1e4), new(1e4, 1e4, 10012.252451266355)),
        })
        {
            var general = Cell.Create(Matrix3d.FromColumns(a, b, c));
            Assert.True(general.MinHeightA >= 5, $"computed min h {general.MinHeightA:R} (the old check would pass)");
            Assert.Throws<ArgumentException>(() => Evaluate(Lj, general, [new(0, 0, 0), new(1.2, 0, 0)]));
        }
    }

    [Fact] // 261216Cl 追加 (M1e)
    public void NearLimitCellIsTranslationInvariant()
    {
        // I4-P P08 の形のセルを余裕の外まで広げたもの (a = (3, 4 + 10⁻¹¹, 0)、真の幅 ≈ 5 + 8×10⁻¹²)。a/2 の近くの対は、
        // 原子を格子ベクトル a だけずらして置いても同じ結果になる。
        // 261216Cl 変更 (I6): このセルは幅の余裕を通るので速い道 (丸めだけで正しいと証明できる) で、P08 の誤り (丸めの ŝ がちょうど ½ になり片方だけ対を落とす) は
        // そもそも起きない。この試験が確かめるのは「幅の余裕を通ったセルでは並進で結果が変わらない」こと。P08 の誤りそのものは RoundingImageTests.P08CellsPickTheShorterNeighbor で拾う (ワークフロー tests-3)
        Vec3d a = new(3, 4 + 1e-11, 0);
        var cell = Cell.Create(Matrix3d.FromColumns(a, new(-6, 4.5, 0), new(0, 0, 6.1)));
        foreach (var k in new[] { -3, -1, 0, 1, 3 })
            foreach (var inward in new[] { 0.0, 1e-15, 1e-12 })
            {
                var r = new Vec3d(1.5, Math.BitIncrement(2.0 + 5e-12) + k * 4e-16, 0) - inward * a;
                var direct = Evaluate(Lj, cell, [new(0, 0, 0), r]);
                var image = Evaluate(Lj, cell, [new(0, 0, 0), r - a]);
                Assert.Equal(direct.Result.PairsWithinCutoff, image.Result.PairsWithinCutoff);
                Near.Absolute(direct.Result.PotentialEv, image.Result.PotentialEv, 1e-15, $"U k={k} inward={inward}");
                Near.Absolute(direct.Forces[0].X, image.Forces[0].X, 1e-12, $"Fx k={k} inward={inward}");
            }
    }

    [Fact] // 261216Cl 追加 (M1e)
    public void IllConditionedCellUsesCheckedImages()
    {
        // I5-P の反例 ②: 対角 A = 2097156.0825829045・非対角 K = 2²¹ の対称行列 (真の幅 5.000122、歪み 7×10⁵)。逆行列の誤差で分率の差が 1.5×10⁻⁵ (近い対)・
        // 3.8×10⁻⁴ (セル 20 個ぶん遠い対) ずれ、丸めだけでは r_c の内側の像 (距離 2.4999990) を取り違える。確かめる道 (½ の近くの成分の隣も比べる) で拾う。
        // 遠い対は誤差 ηS = 1.5×10⁻³ が τ の下限 2⁻¹² を超えるので、τ を固定にすると取り逃がす (60 桁の独立計算で確認)
        const double A = 2097156.0825829045, K = 2097152;
        var cell = Cell.Create(Matrix3d.FromColumns(new(A, K, K), new(K, A, K), new(K, K, A)));
        //foreach (var (x, y) in new[] { (4194306.041241298, 4194307.061963248), (123732047.61031649, 123732048.63103843) }) // 261216Cl 変更前 (I6: ここから)
        //{
        //    var (result, forces) = Evaluate(Lj, cell, [new(0, 0, 0), new(x, y, y)]);
        //    Assert.Equal(1, result.PairsWithinCutoff);
        //    Near.Absolute(0.0389994774528, forces[0].Length, 1e-6, $"|F| at r = 2.4999990 for ({x}, {y}, {y})");
        //} // 261216Cl 変更前 (I6: ここまで)
        // 261216Cl 変更 (I6): 期待値は対ごとの真の距離の |F| (60 桁)。以前の 0.0389994774528 は r_c ちょうどの値で、許容 10⁻⁶ がずれ 1.1×10⁻⁷ を隠していた (ワークフロー tests-2)
        foreach (var (x, y, r, f) in new[] { (4194306.041241298, 4194307.061963248, 2.4999990009151768, 0.0389995857791855), (123732047.61031649, 123732048.63103843, 2.4999990069985475, 0.0389995851195912) })
        {
            var (result, forces) = Evaluate(Lj, cell, [new(0, 0, 0), new(x, y, y)]);
            Assert.Equal(1, result.PairsWithinCutoff);
            Near.Absolute(f, forces[0].Length, 1e-8, $"|F| at r = {r} for ({x}, {y}, {y})");
        }
    }

    [Fact] // 261216Cl 追加 (M1d)
    public void OverlappingBuffersRejected()
    {
        // 出力の 3 成分どうし、出力と座標が領域を共有すると、Clear で座標を消したり 3 成分を 1 つに足したりする。計算の前に拒み、座標は変えない (codex2 I3-D R04・I3-P P05)
        var cell = Cell.Create(Matrix3d.Diagonal(12, 12, 12));
        double[] x = [0, 1.2], y = [0, 0], z = [0, 0], fx = new double[2], fy = new double[2], fz = new double[2];
        var buffer = new double[3];
        var packed = new double[] { 0, 1.2, 0 };
        Assert.Throws<ArgumentException>(() => Lj.Evaluate(new ForceInput(cell, x, y, z), NeighborView.AllPairs, new ForceOutput(x, fy, fz))); // 出力 = 座標
        Assert.Throws<ArgumentException>(() => Lj.Evaluate(new ForceInput(cell, x, y, z), NeighborView.AllPairs, new ForceOutput(fx, fy, z)));
        Assert.Throws<ArgumentException>(() => Lj.Evaluate(new ForceInput(cell, x, y, z), NeighborView.AllPairs, new ForceOutput(fx, fx, fz))); // 出力どうし
        Assert.Throws<ArgumentException>(() => Lj.Evaluate(new ForceInput(cell, x, y, z), NeighborView.AllPairs, new ForceOutput(fx, fy, fy)));
        Assert.Throws<ArgumentException>(() => Lj.Evaluate(new ForceInput(cell, x, y, z), NeighborView.AllPairs, new ForceOutput(buffer.AsSpan(0, 2), buffer.AsSpan(1, 2), fz))); // 一部だけ重なる
        Assert.Throws<ArgumentException>(() => Lj.Evaluate(new ForceInput(cell, packed.AsSpan(0, 2), y, z), NeighborView.AllPairs, new ForceOutput(fx, fy, packed.AsSpan(1, 2))));
        Assert.Equal(new double[] { 0, 1.2 }, x);
        Assert.Equal(new double[] { 0, 1.2, 0 }, packed);

        // 261216Cl 追加 (I4): 出力どうし 3 通りと出力・座標 9 通りの部分重複を総当たり (どれか 1 つの検査を消すと落ちる。codex2 I4-P §6)。
        // 役 0〜2 = 座標 x・y・z、3〜5 = 出力 fx・fy・fz。役 p は共有の配列の [0, 2)、役 q は [1, 3) を使う (向きも入れ替える)
        for (var p = 3; p < 6; p++)
            for (var q = 0; q < 6; q++)
            {
                if (q == p || (q >= 3 && q < p)) continue; // 出力どうしは組を 1 回ずつ (向きは下の swap で両方)
                foreach (var swap in new[] { false, true })
                {
                    var shared = new double[] { 0, 1.2, 2.4 };
                    var own = new double[6][];
                    for (var k = 0; k < 6; k++) own[k] = k == 0 ? new double[] { 0, 1.2 } : new double[2];
                    var (first, second) = swap ? (q, p) : (p, q);
                    Assert.Throws<ArgumentException>(() => Lj.Evaluate(new ForceInput(cell, Role(0), Role(1), Role(2)), NeighborView.AllPairs, new ForceOutput(Role(3), Role(4), Role(5))));
                    Assert.Equal(new double[] { 0, 1.2, 2.4 }, shared); // 計算の前に拒むので座標は変わらない

                    Span<double> Role(int k) => k == first ? shared.AsSpan(0, 2) : k == second ? shared.AsSpan(1, 2) : own[k]; // 261216Cl 追加
                }
            }

        // 座標どうしの共有は読むだけなので許す
        var zeros = new double[2];
        Assert.Equal(1, Lj.Evaluate(new ForceInput(cell, x, zeros, zeros), NeighborView.AllPairs, new ForceOutput(fx, fy, fz)).PairsWithinCutoff);

        // 作っていない近接情報 (default) は黙って全対に戻らず拒む (codex2 I3-D §4.1)
        Assert.Throws<ArgumentException>(() => Lj.Evaluate(new ForceInput(cell, x, y, z), default, new ForceOutput(fx, fy, fz)));
    }
}
