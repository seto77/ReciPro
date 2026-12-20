using ReciPro.Atomistics.Forces;
using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Tests.Fixtures;

namespace ReciPro.Atomistics.Tests.Model;

/// <summary>261216Cl 追加 (M1e): 力場と近接リストが共有する周期像の求め方 (RoundingImage)。速い道と確かめる道の選び方、確かめる道が 27 候補の総当たりと一致すること、
/// 対の入れ替えへの反対称、保証できない入力の拒否 (codex2 I4-P P08、I5-D・I5-P)</summary>
public class RoundingImageTests
{
    /// <summary>261216Cl 追加: I5-P の反例 ② (対角 A・非対角 K の対称行列、真の幅 5.000122、歪み 7×10⁵)。逆行列の誤差で分率の差が 1.5×10⁻⁵〜3.8×10⁻⁴ ずれる</summary>
    const double A = 2097156.0825829045, K = 2097152;
    static readonly Matrix3d IllConditioned = Matrix3d.FromColumns(new(A, K, K), new(K, A, K), new(K, K, A)); // 261216Cl 追加

    static Vec3d Reduce(in RoundingImage image, Vec3d d) // 261216Cl 追加
    {
        double x = d.X, y = d.Y, z = d.Z;
        image.Reduce(ref x, ref y, ref z);
        return new(x, y, z);
    }

    /// <summary>261216Cl 追加: 丸めの像 n = round(B·d) の周り 27 候補で、直交座標の r² が最小の変位 (変位の式は RoundingImage と同じ。同点は先のもの)</summary>
    static Vec3d BruteForce(Cell cell, Vec3d d)
    {
        var h = cell.H;
        var ds = cell.InverseH * d;
        double c0 = Math.Round(ds.X), c1 = Math.Round(ds.Y), c2 = Math.Round(ds.Z);
        var best = new Vec3d(double.NaN, double.NaN, double.NaN);
        var bestR2 = double.PositiveInfinity;
        for (var i = -1; i <= 1; i++)
            for (var j = -1; j <= 1; j++)
                for (var k = -1; k <= 1; k++)
                {
                    double m0 = c0 + i, m1 = c1 + j, m2 = c2 + k;
                    var r = new Vec3d(d.X - (h.M00 * m0 + h.M01 * m1 + h.M02 * m2), d.Y - (h.M10 * m0 + h.M11 * m1 + h.M12 * m2), d.Z - (h.M20 * m0 + h.M21 * m1 + h.M22 * m2));
                    if (r.LengthSquared < bestR2) (best, bestR2) = (r, r.LengthSquared);
                }
        return best;
    }

    /// <summary>261216Cl 追加: 受けられる最大の半径を二分法で探す (幅と精度の検査を通る範囲の端。そこでは余裕が丸めの誤差より小さく、確かめる道になる)</summary>
    //static double LargestRadius(Cell cell) // 261216Cl 変更前 (I6)
    static double LargestRadius(Cell cell, double fractionalMax = 1) // 261216Cl 変更 (I6): 試験で流す分率の差に合わせて a を渡す
    {
        double lo = cell.SafeMinHeightA / 2 * (1 - 1e-6), hi = cell.SafeMinHeightA / 2;
        for (var t = 0; t < 200; t++)
        {
            var mid = (lo + hi) / 2;
            if (mid == lo || mid == hi) break;
            try { _ = new RoundingImage(cell, mid, fractionalMax); lo = mid; }
            catch (ArgumentException) { hi = mid; }
        }
        return lo;
    }

    [Fact] // 261216Cl 追加
    public void OrdinaryCellsTakeTheFastPath()
    {
        // 既定の FCC 5³ (換算) と三斜晶は余裕が大きく、丸めだけで正しいと証明できる (½ の近くの比較をしない。FCC 500 は対の 27 % にちょうど ½ の成分があるので、毎回比べると遅い。I5-D §3.4)
        foreach (var (h, r) in new (Matrix3d, double)[]
        {
            (FccLattice.Build(1.549603424089472, 5, 5, 5).Cell.H, 2.5),
            (Matrix3d.FromRows(new(7, 1, 0), new(0, 6, 0), new(0, 0, 21)), 2.5),
            (Matrix3d.Diagonal(12, 12, 12), 2.5),
        })
        {
            var cell = Cell.Create(h);
            Assert.True(cell.InverseResidual < 1e-14, $"residual {cell.InverseResidual}");
            var image = new RoundingImage(cell, r, 1);
            Assert.False(image.Checked);
            Assert.Equal(RoundingImage.MinNearHalfWidth, image.NearHalfWidth);
        }
    }

    [Fact] // 261216Cl 追加
    public void IllConditionedCellMatchesBruteForce()
    {
        // 反例 ② のセルは確かめる道になる。r_c = 2.5 の内側の像を持つ対 (P の 2 対とその並べ替え・小さなずれ・格子並進) で、選んだ変位が 27 候補の総当たりと一致し、
        // 対を入れ替えると符号がそのまま反転する。丸めだけ (速い道) にすると近い対を、τ を 2⁻¹² に固定すると遠い対 (誤差 3.8×10⁻⁴) を取り違える
        var cell = Cell.Create(IllConditioned);
        Assert.True(cell.InverseResidual is > 1e-6 and < 1e-4, $"residual {cell.InverseResidual}");
        var image = new RoundingImage(cell, 2.5, 20);
        Assert.True(image.Checked);
        Assert.True(image.NearHalfWidth > RoundingImage.MinNearHalfWidth, $"tau {image.NearHalfWidth}");

        // 261216Cl 追加 (I6): 変異を見分ける前提を確かめる。近い対・遠い対とも丸めだけの像は r_c の外、遠い対の ½ の近くの成分は τ = 2⁻¹² の帯の外 (τ を固定すると試さない)
        foreach (var (x, y) in new[] { (4194306.041241298, 4194307.061963248), (123732047.61031649, 123732048.63103843) })
        {
            var d0 = new Vec3d(x, y, y);
            var s0 = cell.InverseH * d0;
            Assert.True((d0 - cell.H * new Vec3d(Math.Round(s0.X), Math.Round(s0.Y), Math.Round(s0.Z))).Length > 2.5, $"rounding alone for {d0}");
            if (x > 1e8) Assert.True(Math.Abs(s0.X - Math.Round(s0.X)) <= 0.5 - RoundingImage.MinNearHalfWidth, $"far pair s = {s0.X:R}");
        }
        var random = new Random(261216);
        var within = 0;
        foreach (var (x, y) in new[] { (4194306.041241298, 4194307.061963248), (123732047.61031649, 123732048.63103843) })
            foreach (var d0 in new Vec3d[] { new(x, y, y), new(y, x, y), new(y, y, x) })
                for (var t = 0; t < 200; t++)
                {
                    var shift = t < 100 ? Vec3d.Zero : IllConditioned * new Vec3d(random.Next(-2, 3), random.Next(-2, 3), random.Next(-2, 3));
                    var d = d0 + shift + 1e-7 * new Vec3d(random.NextDouble() - 0.5, random.NextDouble() - 0.5, random.NextDouble() - 0.5);
                    var reference = BruteForce(cell, d);
                    var chosen = Reduce(image, d);
                    if (reference.LengthSquared < 2.5 * 2.5)
                    {
                        within++;
                        Assert.True((chosen - reference).Length <= 1e-9, $"d = {d}: chosen {chosen} (|r| = {chosen.Length:R}), reference {reference} (|r| = {reference.Length:R})");
                    }
                    Assert.Equal(-chosen, Reduce(image, -d));
                }
        Assert.Equal(1200, within); // 261216Cl 変更 (I6): 全部 r_c の内側 (以前は within > 500)
    }

    [Fact] // 261216Cl 追加 (I6)
    public void NonSymmetricIllConditionedCellMatchesBruteForce()
    {
        // ほかの確かめる道の試験は H が対称で、候補の変位 H·m を Hᵀ·m と取り違える誤りを拾えなかった (ワークフローの査読 tests-1 が変異で実証)。
        // 反例 ② を z 軸の周りに 90° 回したセル (Rz(v) = (−v.Y, v.X, v.Z) は浮動小数で厳密) と、同じく回した P の 2 対・その並べ替え。真の像は回す前と同じ
        static Vec3d Rz(Vec3d v) => new(-v.Y, v.X, v.Z);
        var h = Matrix3d.FromColumns(Rz(new(A, K, K)), Rz(new(K, A, K)), Rz(new(K, K, A)));
        var cell = Cell.Create(h);
        var image = new RoundingImage(cell, 2.5, 20);
        Assert.True(image.Checked);
        foreach (var (x, y, length) in new[] { (4194306.041241298, 4194307.061963248, 2.499999000534966), (123732047.61031649, 123732048.63103843, 2.499999008139182) })
            foreach (var d in new[] { Rz(new(x, y, y)), Rz(new(y, x, y)), Rz(new(y, y, x)) })
            {
                var s = cell.InverseH * d;
                Assert.True((d - h * new Vec3d(Math.Round(s.X), Math.Round(s.Y), Math.Round(s.Z))).Length > 2.5, $"rounding alone for {d}"); // 前提
                var reference = BruteForce(cell, d);
                Near.Absolute(length, reference.Length, 1e-8, $"reference for {d}");
                var chosen = Reduce(image, d);
                Assert.True((chosen - reference).Length <= 1e-9, $"d = {d}: chosen {chosen} (|r| = {chosen.Length:R}), reference {reference}");
                Assert.Equal(-chosen, Reduce(image, -d));
            }
    }

    [Fact] // 261216Cl 追加 (I6)
    public void P08CellsPickTheShorterNeighbor()
    {
        // I4-P P08 のセル (a = (3, 4.000000000000001, 0)、b = (−6, 4.5, 0)、c = (0, 0, 6.1 / 6.3)) を、受けられる最大の半径 (確かめる道) で使う。
        // P08 では丸めの ŝ がちょうど ½ になり、Δr と Δr − a で違う像を選んだ。確かめる道では、どちらの置き方でも r² の小さい Δr − a を選ぶ
        // (丸めだけにすると Δr 側が 6.250000000000005 の像を残す)。どちらの対も R の外なので、守るのは契約より強い「½ の近くでは r² の小さい方」という実装の性質
        foreach (var (c, dr, r2) in new[] { (6.1, new Vec3d(1.5, 2.0000000000000013, 0), 6.249999999999998), (6.3, new Vec3d(1.5000000000000009, 2.0000000000000004, 0), 6.249999999999999) })
        {
            Vec3d a = new(3, 4.000000000000001, 0);
            var cell = Cell.Create(Matrix3d.FromColumns(a, new(-6, 4.5, 0), new(0, 0, c)));
            var image = new RoundingImage(cell, LargestRadius(cell), 1);
            Assert.True(image.Checked);
            var direct = Reduce(image, dr);
            Assert.Equal(dr - a, direct);
            Assert.Equal(dr - a, Reduce(image, dr - a));
            Assert.Equal(r2, direct.LengthSquared);
        }
    }

    [Fact] // 261216Cl 追加
    public void TwoComponentsFlipTogether()
    {
        // H = diag(p, p, 350) + K·J (K = 2²¹、真の幅 5.0001) は B の第 0・1 行がほぼ逆向きで、½ の近くの 2 成分を丸めが同時に取り違える対がある
        // (真の距離 2.49999、丸めだけの像は 2.5003 で r_c の外)。1 成分ずつの反転だけでは正しい像に届かない (codex2 I5-D の挙げた変異)。
        // 対は有理数の厳密な計算で真の最近接の像を確かめたもの (2 成分の同時反転が要る 183 対のうちの 3 つ)
        const double K = 2097152, p = 3.5357385787647218;
        var cell = Cell.Create(Matrix3d.FromColumns(new(p + K, K, K), new(K, p + K, K), new(K, K, 350 + K)));
        var image = new RoundingImage(cell, 2.5, 500);
        Assert.True(image.Checked);
        foreach (var d in new Vec3d[]
        {
            new(-1338.2792458984675, 1154.416670826722, 18200.00416900485),
            new(2095944.5462830102, 2098490.278284767, 2084551.9977595983),
            new(-6292985.205777828, -6290029.328101396, -6282356.002539572),
        })
        {
            var reference = BruteForce(cell, d);
            Assert.True(reference.Length < 2.5, $"reference {reference.Length:R}");
            var ds = cell.InverseH * d;
            var rounded = d - cell.H * new Vec3d(Math.Round(ds.X), Math.Round(ds.Y), Math.Round(ds.Z));
            Assert.True(rounded.Length > 2.5, $"rounding alone gives {rounded.Length:R}"); // 丸めだけでは r_c の外の像になる (この試験が変異を見分ける前提)
            var chosen = Reduce(image, d);
            Assert.True((chosen - reference).Length <= 1e-9, $"d = {d}: chosen {chosen} (|r| = {chosen.Length:R}), reference {reference}");
            Assert.Equal(-chosen, Reduce(image, -d));
        }
    }

    [Fact] // 261216Cl 追加 (I6)
    public void ThreeComponentsFlipTogether()
    {
        // codex2 I6-P §4: B の 3 行がほぼ同じ向きになるセル (行で書いた H、h_safe = 5.00056、ρ = 8.9×10⁻⁷) で、3 成分の丸めが同時に誤る対。
        // 丸めの像 (751, 751, −749) は 2.5055 Å で r_c の外、3 成分とも反転した (750, 750, −750) が 2.49999 Å (真は 64 桁で 2.4999901227593357 Å)。
        // 一部だけの反転は 195 万 Å 以上。8 候補の最後 (mask = 7) を試さない誤りを拾う (I6-P の変異 mask &lt; 7 は 56 本では生き残った)
        var cell = Cell.Create(Matrix3d.FromRows(new(800040.9633, 799960.9633, -1599999.0367), new(799960.9633, 800040.9633, -1599999.0367), new(-1599999.0367, -1599999.0367, 3200000.9633)));
        var d = new Vec3d(2400000723.91837, 2400000723.91837, -4799999276.08163);
        var ds = cell.InverseH * d;
        var rounded = d - cell.H * new Vec3d(Math.Round(ds.X), Math.Round(ds.Y), Math.Round(ds.Z));
        Assert.True(rounded.Length > 2.5, $"rounding alone gives {rounded.Length:R}"); // 前提: 丸めだけでは r_c の外
        var image = new RoundingImage(cell, 2.5, Math.Max(Math.Abs(ds.X), Math.Max(Math.Abs(ds.Y), Math.Abs(ds.Z))));
        Assert.True(image.Checked);
        var reference = BruteForce(cell, d);
        Near.Absolute(2.4999901227593357, reference.Length, 1e-5, "reference distance"); // 座標 4.8×10⁹ Å の丸め (ulp ≈ 10⁻⁶ Å) で倍精度の距離は 1.8×10⁻⁷ Å ずれる。許容は Δ = 64uLS の桁
        var chosen = Reduce(image, d);
        Assert.True((chosen - reference).Length <= 1e-9, $"chosen {chosen} (|r| = {chosen.Length:R}), reference {reference}");
        Assert.Equal(-chosen, Reduce(image, -d));

        // 力場でも 1 対 (原子の順を入れ替えても)。W = r·F は引力の側 (r &gt; 2^⅙σ) なので負
        var lj = new LennardJonesTS(new LennardJonesScale(1, 1, 1));
        foreach (var (first, second) in new[] { (Vec3d.Zero, d), (d, Vec3d.Zero) })
        {
            double[] x = [first.X, second.X], y = [first.Y, second.Y], z = [first.Z, second.Z], fx = new double[2], fy = new double[2], fz = new double[2];
            var result = lj.Evaluate(new ForceInput(cell, x, y, z), NeighborView.AllPairs, new ForceOutput(fx, fy, fz));
            Assert.Equal(1, result.PairsWithinCutoff);
            Assert.True(result.VirialEv < 0, $"W = {result.VirialEv}");
        }
    }

    [Fact] // 261216Cl 追加
    public void NearLimitRadiusChecksBothNeighbors()
    {
        // 軸に沿うセルで、受けられる最大の半径 (確かめる道) では、各軸で |d − L·n| の小さい方を取るので、半周期の近く (½ ± 数 ulp) でも
        // 27 候補の最小と同じ r² になる (丸めだけだと計算した ŝ がちょうど ½ に丸まり、2 ulp 長い側を取ることがある)。符号の反転にも対称
        var cell = Cell.Create(Matrix3d.Diagonal(5, 6.1, 8.5));
        //var image = new RoundingImage(cell, LargestRadius(cell), 1); // 261216Cl 変更前 (I6)
        var image = new RoundingImage(cell, LargestRadius(cell, 4), 4); // 261216Cl 変更 (I6): 流す分率の差は最大 4 ほど (格子並進 ±3) なので a = 4 で作る (契約の内側。ワークフロー numerics-3)
        Assert.True(image.Checked);
        var halves = new[] { 2.5, 3.05, 4.25 };
        var lengths = new[] { 5, 6.1, 8.5 };
        var random = new Random(261217);
        for (var t = 0; t < 3000; t++)
        {
            var v = new double[3];
            for (var k = 0; k < 3; k++)
            {
                // 半周期 L/2 から数 ulp ずらした値 (4 回に 1 回は半周期から離れた値) に、符号と格子並進を付ける
                var value = halves[k];
                var ulps = random.Next(-6, 7);
                for (var u = 0; u < Math.Abs(ulps); u++) value = ulps > 0 ? Math.BitIncrement(value) : Math.BitDecrement(value);
                if (random.Next(4) == 0) value = random.NextDouble() * lengths[k];
                v[k] = (random.Next(2) == 0 ? value : -value) + lengths[k] * random.Next(-3, 4);
            }
            var d = new Vec3d(v[0], v[1], v[2]);
            var chosen = Reduce(image, d);
            Assert.True(chosen.LengthSquared <= BruteForce(cell, d).LengthSquared, $"d = {d}: chosen {chosen}, reference {BruteForce(cell, d)}");
            Assert.Equal(-chosen, Reduce(image, -d));
        }
    }

    [Fact] // 261216Cl 追加
    public void TiesAreAntisymmetric()
    {
        // 一般のセルで等距離の候補が 2 つある (I3-P の例 H = [(8, 4, 0), (4, 8, 0), (0, 0, 12)]、Δs = (½, ½, 0) の像 (2, −2, 0) と (−2, 2, 0))。
        // 確かめる道では試す順 (反転する成分の集合の番号) で決めるので、対を入れ替えると変位の符号がそのまま反転する
        var cell = Cell.Create(Matrix3d.FromColumns(new(8, 4, 0), new(4, 8, 0), new(0, 0, 12)));
        var image = new RoundingImage(cell, LargestRadius(cell), 1);
        Assert.True(image.Checked);
        foreach (var s in new Vec3d[] { new(0.5, 0.5, 0), new(0.5, -0.5, 0), new(-0.5, 0.5, 0.5), new(0.5, 0.5, 0.5), new(1.5, -0.5, 0.25) })
        {
            var d = cell.H * s;
            var chosen = Reduce(image, d);
            Assert.Equal(-chosen, Reduce(image, -d));
            Near.Absolute(BruteForce(cell, d).Length, chosen.Length, 1e-14, $"tie length for s = {s}");
        }
    }

    [Fact] // 261216Cl 追加
    public void InputsOutsideTheGuaranteeAreRejected()
    {
        var cube = Cell.Create(Matrix3d.Diagonal(12, 12, 12));
        // 座標が遠いほど誤差の見積もり η·S が育ち、τ = max(2⁻¹², η·S) も育つ (τ を固定にする誤りを拾う)
        var far = new RoundingImage(cube, 2.5, 1e11);
        Near.Relative(2 * cube.InverseResidual * 2 * 1e11 / (1 - 2 * cube.InverseResidual), far.NearHalfWidth, 1e-12, "tau = eta S");
        Assert.True(far.NearHalfWidth > RoundingImage.MinNearHalfWidth);
        // η·S ≥ ½ (遠すぎる・非有限) は保証できないので拒む
        foreach (var a in new[] { 1e300, double.PositiveInfinity, double.NaN })
            Assert.Throws<ArgumentException>(() => new RoundingImage(cube, 2.5, a));
        // 負の a (−∞ を含む) は呼び出し側の誤り (codex2 I6-D・I6-P)
        foreach (var a in new[] { -1, double.NegativeInfinity })
            Assert.Throws<ArgumentOutOfRangeException>(() => new RoundingImage(cube, 2.5, a));
        // 半径の検査
        foreach (var r in new[] { 0, -1, double.NaN, double.PositiveInfinity })
            Assert.Throws<ArgumentOutOfRangeException>(() => new RoundingImage(cube, r, 1));
        Assert.Throws<ArgumentNullException>(() => new RoundingImage(null!, 2.5, 1));
        // 座標が遠いと距離の丸めの余裕 64u·L·S も育つ (a = 10⁶ で 10⁻⁷ Å)。幅が 2r_c を 10⁻⁸ Å だけ上回るセルは、近い座標なら受け、遠い座標なら拒む
        var thin = Cell.Create(Matrix3d.Diagonal(5 + 1e-8, 6, 7));
        _ = new RoundingImage(thin, 2.5, 1);
        Assert.Throws<ArgumentException>(() => new RoundingImage(thin, 2.5, 1e6));
        // 幅は計算した幅でなく真の幅の下限と比べる (I5-P: 計算した幅 5.000000000005 > 5 だが真は 4.99999999999989)
        var skewed = Cell.Create(Matrix3d.FromColumns(new(514.0824901326172, 510, 510), new(510, 514.0824901326172, 510), new(510, 510, 514.0824901326172)));
        Assert.True(skewed.MinHeightA > 5);
        Assert.Throws<ArgumentException>(() => new RoundingImage(skewed, 2.5, 1));
        // 反例 ② のセルは計算した幅 5.000171 が真の幅 5.0001225 を丸めの余裕 (約 10⁻⁷) より大きく上回る。その間の半径は、計算した幅と比べると通ってしまう
        var ill = Cell.Create(IllConditioned);
        Assert.True(ill.MinHeightA > 2 * 2.50007 + 1e-5 && ill.SafeMinHeightA < 2 * 2.50007, $"computed {ill.MinHeightA:R}, safe {ill.SafeMinHeightA:R}");
        Assert.Throws<ArgumentException>(() => new RoundingImage(ill, 2.50007, 1));
        _ = new RoundingImage(ill, 2.5, 1);
        // 誤差の見積もり ηS が ½ に届けば、幅に余裕があっても拒む (同じセルで ρ = 1.9×10⁻⁵。半径 2 Å なら幅の余裕は 1 Å、a = 10⁴ で ηS ≈ 0.78・Δ ≈ 5×10⁻⁴ Å、a = 5000 で ηS ≈ 0.39)
        _ = new RoundingImage(ill, 2, 5000);
        Assert.Throws<ArgumentException>(() => new RoundingImage(ill, 2, 1e4));
    }

    /// <summary>261216Cl 追加 (M4): 積分器が縮んだセルの幅を先に判定する <see cref="RoundingImage.Fits"/> は、コンストラクタが例外なしに通るときにだけ true。
    /// 幅の境目 (余裕 10⁻¹² と丸めの項の内側・外側) と、座標が遠すぎる側の境目で照合する (余裕を落とした判定は境目のすぐ内側で食い違う)</summary>
    [Fact]
    public void FitsAgreesWithTheConstructor()
    {
        var cubic = Cell.Create(Matrix3d.Diagonal(10, 10, 10));
        var ill = Cell.Create(IllConditioned);
        foreach (var (cell, fractional) in new[] { (cubic, 1.0), (cubic, 1 + 1e-14), (cubic, 300.0), (ill, 1.0), (ill, 5000.0), (ill, 1e4) })
            foreach (var relative in new[] { 0.99, 1 - 1e-11, 1 - 2e-12, 1 - 1e-12, 1 - 5e-13, 1 - 1e-13, 1.0, 1.01 })
            {
                var radius = 0.5 * cell.SafeMinHeightA * relative;
                bool constructs;
                try
                {
                    _ = new RoundingImage(cell, radius, fractional);
                    constructs = true;
                }
                catch (ArgumentException)
                {
                    constructs = false;
                }
                Assert.True(constructs == RoundingImage.Fits(cell, radius, fractional), $"cell {cell.SafeMinHeightA}, a {fractional}, r/(h/2) {relative}: constructor {constructs}");
            }
        Assert.True(RoundingImage.Fits(cubic, 4.999999999, 1));
        Assert.False(RoundingImage.Fits(cubic, 0.5 * (10 - 1e-11), 1)); // 2r < h でも余裕 10⁻¹² の内側
    }
}
