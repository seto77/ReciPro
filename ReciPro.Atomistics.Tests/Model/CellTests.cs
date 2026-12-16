using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Tests.Fixtures;

namespace ReciPro.Atomistics.Tests.Model;

/// <summary>261216Cl 追加: 行列・セル・最小像・折り返し (M1b)。
/// 三斜晶の既知値は codex2 の P2 §5 の共通の人工結晶 (P1、H の列が a・b・c)。期待値は 40 桁の mpmath で求め、整数像の総当たりで確かめたもの。
/// 査読 X2-D §3.4・§7.2、X2-P §1.1・§1.2・§6.2 の指摘 (回した直交セル、探索範囲の端、桁あふれ、単位によらない悪条件の判定) を試す</summary>
public class CellTests
{
    // P2 §5.1 の親セル (Å)。行で書くと [[4, 1.6, −0.8], [0, 5, 1.3], [0, 0, 6]]
    static readonly Matrix3d Triclinic = Matrix3d.FromColumns(new(4, 0, 0), new(1.6, 5, 0), new(-0.8, 1.3, 6)); // 261216Cl 追加
    static readonly Vec3d S11 = new(0.98, 0.10, 0.20), S22 = new(0.50, 0.68, 0.20), S33 = new(0.13, 0.26, 0.40); // 261216Cl 追加

    static Matrix3d RotationZ(double radians) => Matrix3d.FromColumns(new(Math.Cos(radians), Math.Sin(radians), 0), new(-Math.Sin(radians), Math.Cos(radians), 0), new(0, 0, 1)); // 261216Cl 追加

    /// <summary>261216Cl 追加: 整数像 n を [center − w, center + w]³ の箱で総当たりした最小の長さ (核の探索範囲の式を使わない独立の参照)</summary>
    static (double Length, Int3 Shift) Enumerate(Matrix3d h, Vec3d ds, int w)
    {
        var best = (Length: double.PositiveInfinity, Shift: default(Int3));
        int cx = (int)Math.Round(ds.X), cy = (int)Math.Round(ds.Y), cz = (int)Math.Round(ds.Z);
        for (var i = cx - w; i <= cx + w; i++)
            for (var j = cy - w; j <= cy + w; j++)
                for (var k = cz - w; k <= cz + w; k++)
                {
                    var length = (h * (ds - new Vec3d(i, j, k))).Length;
                    if (length < best.Length) best = (length, new Int3(i, j, k));
                }
        return best;
    }

    [Fact] // 261216Cl 追加
    public void MatrixColumnConvention()
    {
        // 取り違えの多い列と行の向きを先に固める (FromColumns の第 0 列が a 軸、H·e_x = a)
        Vec3d a = new(4, 0, 0), b = new(1.6, 5, 0), c = new(-0.8, 1.3, 6);
        var h = Matrix3d.FromColumns(a, b, c);
        Assert.Equal(a, h * new Vec3d(1, 0, 0));
        Assert.Equal(b, h * new Vec3d(0, 1, 0));
        Assert.Equal(c, h * new Vec3d(0, 0, 1));
        Assert.Equal((a, b, c), (h.Column0, h.Column1, h.Column2));
        Assert.Equal(h, Matrix3d.FromRows(a, b, c).Transpose());
        Assert.Equal(1.6, h.M01); // 0 行 1 列 = b の x 成分
        Near.Relative(120, h.Determinant, 1e-15, "det H");

        var product = h * h.Inverse();
        var identity = Matrix3d.Identity;
        foreach (var (x, y) in new[] { (product.Column0, identity.Column0), (product.Column1, identity.Column1), (product.Column2, identity.Column2) })
            Assert.True((x - y).Length < 1e-15, $"H H^-1 - I = {x - y}");

        // (A·B)·v = A·(B·v)
        var r = RotationZ(0.3);
        var v = new Vec3d(0.3, -1.7, 2.2);
        Assert.True(((r * h) * v - r * (h * v)).Length < 1e-14);
    }

    [Fact] // 261216Cl 追加
    public void CellVolumeAndHeights()
    {
        var cell = Cell.Create(Triclinic);
        Near.Relative(120, cell.VolumeA3, 1e-15, "V");
        Near.Relative(3.7406483790523690773, cell.HeightsA.X, 1e-15, "h_a");
        Near.Relative(4.8866157001339860939, cell.HeightsA.Y, 1e-15, "h_b");
        Near.Relative(6.0, cell.HeightsA.Z, 1e-15, "h_c");
        Near.Relative(3.7406483790523690773, cell.MinHeightA, 1e-15, "min h");
        Assert.False(cell.IsAxisAligned);

        var cube = Cell.Create(Matrix3d.Diagonal(8, 9, 10));
        Assert.True(cube.IsAxisAligned);
        Assert.Equal(new Vec3d(8, 9, 10), cube.HeightsA);
        Assert.Equal(720, cube.VolumeA3);

        // 261216Cl 追加 (M1d): 対角のセルの幅は辺そのもの、逆行列は各辺の逆数。ここだけは厳密に一致させる
        // (力場の条件 2·r_c < min h は等号で分かれる。V/‖b×c‖ の丸めでは diag(5, 6.1, 8.5) の幅が 5.000000000000001 になった。codex2 I3-D R05・I3-P P04)
        var edge = Cell.Create(Matrix3d.Diagonal(5, 6.1, 8.5));
        Assert.Equal(new Vec3d(5, 6.1, 8.5), edge.HeightsA);
        Assert.Equal(Matrix3d.Diagonal(1 / 5.0, 1 / 6.1, 1 / 8.5), edge.InverseH);

        // 回した直交セルは直交だが軸に平行ではない (X2-P §1.1 ①)
        var rotated = Cell.Create(RotationZ(Math.PI / 4) * Matrix3d.Diagonal(8, 8, 8));
        Assert.False(rotated.IsAxisAligned);
        Near.Relative(512, rotated.VolumeA3, 1e-14, "rotated V");
        Near.Relative(8, rotated.MinHeightA, 1e-14, "rotated min h");

        // 等方の伸縮で体積は s³、幅は s 倍
        var scaled = cell.ScaleIsotropically(0.99);
        Near.Relative(120 * 0.99 * 0.99 * 0.99, scaled.VolumeA3, 1e-14, "scaled V");
        Near.Relative(0.99 * 3.7406483790523690773, scaled.HeightsA.X, 1e-14, "scaled h_a");
    }

    [Fact] // 261216Cl 追加
    public void CellRoundTrip()
    {
        var random = new Random(261216);
        foreach (var h in new[] { Triclinic, RotationZ(0.7) * Matrix3d.Diagonal(8, 9, 10), Matrix3d.Diagonal(26.381998295123267, 26.381998295123267, 26.381998295123267) })
        {
            var cell = Cell.Create(h);
            for (var t = 0; t < 1000; t++)
            {
                var s = new Vec3d(random.NextDouble() * 6 - 3, random.NextDouble() * 6 - 3, random.NextDouble() * 6 - 3);
                var back = cell.ToFractional(cell.ToCartesian(s));
                Assert.True((back - s).Length <= 1e-14 * Math.Max(1, s.Length), $"s -> r -> s: {s} -> {back}");
            }
        }
    }

    [Fact] // 261216Cl 追加
    public void TriclinicMinimumImage()
    {
        var cell = Cell.Create(Triclinic);
        // (対, 最小像距離 [Å], 成分ごとの丸めの距離 [Å])。11−22 と 22−33 は丸めだけでは誤る
        var cases = new[]
        {
            (From: S11, To: S22, Expected: 2.5283322566466615406, Rounded: 3.3359352511702021942),
            (From: S11, To: S33, Expected: 1.745856809706912934, Rounded: 1.745856809706912934),
            (From: S22, To: S33, Expected: 2.7703689285003179879, Rounded: 3.1891917471359416523),
        };
        foreach (var (from, to, expected, rounded) in cases)
        {
            var ds = to - from;
            var image = cell.NearestImage(ds);
            Near.Absolute(expected, image.DisplacementA.Length, 1e-11, $"d_min {from}->{to}");
            Near.Absolute(rounded, (Triclinic * (ds - new Vec3d(Math.Round(ds.X), Math.Round(ds.Y), Math.Round(ds.Z)))).Length, 1e-11, "component rounding");
            Assert.True((image.DisplacementA - Triclinic * (ds - image.ImageShift.AsVec3d)).Length < 1e-14, "displacement = H (ds - n)");

            // 対を入れ替えると変位の符号が反転する
            var swapped = cell.NearestImage(from - to);
            Assert.True((swapped.DisplacementA + image.DisplacementA).Length < 1e-13, "antisymmetry");
        }

        // P2 §5.4: 11 → 22 の向きでは n = (−1, 1, 0)、変位 (1.408, −2.100, 0) Å
        var d1122 = cell.NearestImage(S22 - S11);
        Assert.Equal(new Int3(-1, 1, 0), d1122.ImageShift);
        Assert.True((d1122.DisplacementA - new Vec3d(1.408, -2.1, 0)).Length < 1e-12);
    }

    [Fact] // 261216Cl 追加
    public void MinimumImageAgainstEnumeration()
    {
        var random = new Random(261217);
        var cells = new List<Matrix3d> { Triclinic, RotationZ(0.4) * Triclinic };
        for (var t = 0; t < 20; t++)
        {
            // 対角 4〜8 Å、非対角は対角の ±60 % までの三斜晶 (上三角) を回したもの
            double d0 = 4 + 4 * random.NextDouble(), d1 = 4 + 4 * random.NextDouble(), d2 = 4 + 4 * random.NextDouble();
            var upper = Matrix3d.FromColumns(new(d0, 0, 0), new((random.NextDouble() - 0.5) * 1.2 * d1, d1, 0), new((random.NextDouble() - 0.5) * 1.2 * d2, (random.NextDouble() - 0.5) * 1.2 * d2, d2));
            cells.Add(RotationZ(random.NextDouble() * 6.3) * upper);
        }
        foreach (var h in cells)
        {
            var cell = Cell.Create(h);
            for (var t = 0; t < 200; t++)
            {
                var ds = new Vec3d(random.NextDouble() * 6 - 3, random.NextDouble() * 6 - 3, random.NextDouble() * 6 - 3);
                var image = cell.NearestImage(ds);
                // 総当たりの箱の幅 w は、より近い像が取りうる範囲 (丸めの候補の長さ / 面間の幅 + 1) を必ず覆うように取る
                var rounded = (h * (ds - new Vec3d(Math.Round(ds.X), Math.Round(ds.Y), Math.Round(ds.Z)))).Length;
                var w = (int)Math.Ceiling(rounded / cell.MinHeightA) + 2;
                var reference = Enumerate(h, ds, w);
                Near.Absolute(reference.Length, image.DisplacementA.Length, 1e-12, $"d_min ds={ds}");
            }
        }
    }

    [Fact] // 261216Cl 追加 (M1d)
    public void MinimumImageStronglySkewed()
    {
        // 非対角が対角の ±3 倍までの強く歪んだ三斜晶。丸めの像 n0 から 2 以上離れた像が最小になる例を必ず含める (codex2 I3-P P07)
        var random = new Random(261223);
        var farFromRounding = 0;
        for (var t = 0; t < 6; t++)
        {
            double d0 = 4 + 4 * random.NextDouble(), d1 = 4 + 4 * random.NextDouble(), d2 = 4 + 4 * random.NextDouble();
            var h = RotationZ(random.NextDouble() * 6.3) * Matrix3d.FromColumns(new(d0, 0, 0), new((random.NextDouble() * 2 - 1) * 3 * d1, d1, 0),
                new((random.NextDouble() * 2 - 1) * 3 * d2, (random.NextDouble() * 2 - 1) * 3 * d2, d2));
            var cell = Cell.Create(h);
            for (var s = 0; s < 30; s++)
            {
                var ds = new Vec3d(random.NextDouble() * 6 - 3, random.NextDouble() * 6 - 3, random.NextDouble() * 6 - 3);
                var image = cell.NearestImage(ds);
                var rounded = (h * (ds - new Vec3d(Math.Round(ds.X), Math.Round(ds.Y), Math.Round(ds.Z)))).Length;
                var reference = Enumerate(h, ds, (int)Math.Ceiling(rounded / cell.MinHeightA) + 2);
                Near.Absolute(reference.Length, image.DisplacementA.Length, 1e-12, $"d_min ds={ds}");
                var n = image.ImageShift;
                if (Math.Max(Math.Abs(n.X - Math.Round(ds.X)), Math.Max(Math.Abs(n.Y - Math.Round(ds.Y)), Math.Abs(n.Z - Math.Round(ds.Z)))) >= 2) farFromRounding++;
            }
        }
        Assert.True(farFromRounding > 0, "no sample needed an image two or more cells away from component rounding");
    }

    [Fact] // 261216Cl 追加 (M1d)
    public void MinimumImageSearchLimit()
    {
        // 上限 (10⁵ 候補) を超える歪んだセル (幅 ≈ 0.035〜0.05、Δs = (½, ½, ½) で 85 × 60 × 60 ≈ 3×10⁵ 候補) は例外。
        // 上限が無くても数ミリ秒で終わる大きさにして、上限を外す誤りが試験の停止でなく失敗で見えるようにする
        Assert.Equal(100_000, Cell.MaxCandidates);
        var skewed = Cell.Create(Matrix3d.FromColumns(new(1, 0, 0), new(1, 0.05, 0), new(1, 0, 0.05)));
        Assert.Throws<InvalidOperationException>(() => skewed.NearestImage(new Vec3d(0.5, 0.5, 0.5)));
        // 候補の数の積が long を超えるほど歪んだセル (幅 ≈ 1.5×10⁻⁶ で各方向 10⁶ 程度)。以前は積が桁あふれして上限を素通りし、
        // 事実上終わらない探索に入った (codex2 I3-D R01・I3-P P02)。いまは上限で例外
        var thin = Cell.Create(Matrix3d.FromColumns(new(1, 0, 0), new(1, 1.5e-6, 0), new(1, 0, 1.5e-6)));
        Assert.Throws<InvalidOperationException>(() => thin.NearestImage(new Vec3d(0.5, 0.5, 0.5)));
    }

    [Fact] // 261216Cl 追加 (M1d)
    public void GeneralCellTieIsAntisymmetric()
    {
        // 一般のセルで最小像が 2 つある (等距離) とき、対を入れ替えると変位と番号の符号がそのまま反転する (codex2 I3-D R07・I3-P P06 の例)
        // 261216Cl 変更 (I4): Δs も組にして、yz 面の同点 Δs = (0, ½, ½) を足した (向きの判定を X 成分だけにする誤りを拾う。codex2 I4-P §6)
        foreach (var (h, ds) in new[]
        {
            (Matrix3d.FromColumns(new(8, 4, 0), new(4, 8, 0), new(0, 0, 12)), new Vec3d(0.5, 0.5, 0)), // I3-P: 最短は (2, −2, 0) と (−2, 2, 0)
            (Matrix3d.FromColumns(new(8, 0, 0), new(4, 8, 0), new(0, 0, 8)), new Vec3d(0.5, 0.5, 0)), // I3-D: 最短は (2, −4, 0) と (−2, 4, 0)
            (Matrix3d.FromColumns(new(12, 0, 0), new(0, 8, 4), new(0, 4, 8)), new Vec3d(0, 0.5, 0.5)), // I4-P: 最短は (0, −2, 2) と (0, 2, −2)
        })
        {
            var cell = Cell.Create(h);
            var forward = cell.NearestImage(ds);
            var backward = cell.NearestImage(-ds);
            Assert.True((forward.DisplacementA + backward.DisplacementA).Length <= 1e-14, $"{forward.DisplacementA} vs {backward.DisplacementA}");
            Assert.Equal(new Int3(-forward.ImageShift.X, -forward.ImageShift.Y, -forward.ImageShift.Z), backward.ImageShift);
            Near.Absolute(Enumerate(h, ds, 3).Length, forward.DisplacementA.Length, 1e-14, "tie length");
        }
    }

    [Fact] // 261216Cl 追加
    public void RotatedOrthogonalCell()
    {
        // 一辺 8 の立方セルを z 軸の周りに 45° 回す。Δs = (0.9, 0, 0) の最小像は 0.8 (X2-P §1.1 ①)。
        // 直交座標の各成分に一辺 8 を当てる近道 (力の核で軸に平行なセルにだけ使う) では 4.1137 になるので、回したセルは IsAxisAligned = false でなければならない
        var cell = Cell.Create(RotationZ(Math.PI / 4) * Matrix3d.Diagonal(8, 8, 8));
        Assert.False(cell.IsAxisAligned);
        var image = cell.NearestImage(new Vec3d(0.9, 0, 0));
        Near.Absolute(0.8, image.DisplacementA.Length, 1e-14, "rotated cube");
        Assert.Equal(new Int3(1, 0, 0), image.ImageShift);
        var r = cell.ToCartesian(new Vec3d(0.9, 0, 0));
        var shortcut = new Vec3d(r.X - 8 * Math.Round(r.X / 8), r.Y - 8 * Math.Round(r.Y / 8), r.Z - 8 * Math.Round(r.Z / 8));
        Near.Absolute(4.113708498984761, shortcut.Length, 1e-12, "Cartesian shortcut is wrong for a rotated cell");

        // どの向きに回しても、最小像の長さは回す前と同じ
        var random = new Random(261218);
        var plain = Cell.Create(Matrix3d.Diagonal(8, 9, 10));
        for (var t = 0; t < 200; t++)
        {
            var turned = Cell.Create(RotationZ(random.NextDouble() * 6.3) * Matrix3d.Diagonal(8, 9, 10));
            var ds = new Vec3d(random.NextDouble() * 4 - 2, random.NextDouble() * 4 - 2, random.NextDouble() * 4 - 2);
            Near.Absolute(plain.NearestImage(ds).DisplacementA.Length, turned.NearestImage(ds).DisplacementA.Length, 1e-13, $"rotation invariance ds={ds}");
        }
    }

    [Fact] // 261216Cl 追加
    public void AxisAlignedTieIsAntisymmetric()
    {
        // ちょうど半周期 (等距離の像が 2 つ) でも、対を入れ替えれば符号が反転する (Math.Round は奇関数)
        var cell = Cell.Create(Matrix3d.Diagonal(8, 8, 8));
        foreach (var x in new[] { 0.5, 1.5, -2.5, 0.25 })
        {
            var forward = cell.NearestImage(new Vec3d(x, 0, 0)).DisplacementA;
            var backward = cell.NearestImage(new Vec3d(-x, 0, 0)).DisplacementA;
            Near.Absolute(-forward.X, backward.X, 1e-15, $"tie x={x}");
            Assert.True(Math.Abs(forward.X) <= 4);
        }
    }

    [Fact] // 261216Cl 追加
    public void WrappingPreservesImages()
    {
        var random = new Random(261219);
        for (var t = 0; t < 10000; t++)
        {
            var s = new Vec3d(random.NextDouble() * 10 - 5, random.NextDouble() * 10 - 5, random.NextDouble() * 10 - 5);
            var w = Cell.WrapFractional(s, out var image);
            foreach (var (wk, nk, sk) in new[] { (w.X, image.X, s.X), (w.Y, image.Y, s.Y), (w.Z, image.Z, s.Z) })
            {
                Assert.True(wk >= 0 && wk < 1, $"wrapped {wk}");
                Assert.True(Math.Abs(wk + nk - sk) <= Math.Pow(2, -52) * Math.Max(1, Math.Abs(sk)), $"{wk} + {nk} != {sk}");
            }
        }

        // X2-P §1.2 の数値例 (換算単位): 一辺 8、x = 0.998、伸縮比 s = 0.99、vₓʰΔt = 0.04。
        // 折り返し前の q = s·rʷ + ½(s + 1/s)·vʰΔt を新しいセルで分率にし、像を 1 つ進めて折り返す
        var cell = Cell.Create(Matrix3d.Diagonal(8, 8, 8));
        var scaled = cell.ScaleIsotropically(0.99);
        var rw = cell.ToCartesian(new Vec3d(0.998, 0.5, 0.5));
        var a = (0.99 + 1 / 0.99) / 2;
        var q = 0.99 * rw + a * new Vec3d(0.04, 0, 0);
        Near.Absolute(7.944162020202020202, q.X, 1e-14, "q");
        var wrapped = Cell.WrapFractional(scaled.ToFractional(q), out var shift);
        Assert.Equal(new Int3(1, 0, 0), shift);
        Near.Absolute(0.0030507601265177022753, wrapped.X, 1e-15, "wrapped fractional x");
        var rWrapped = q - scaled.H * shift.AsVec3d;
        Near.Absolute(0.02416202020202020202, rWrapped.X, 1e-14, "wrapped Cartesian x");
        // 一様な収縮を除いた変位は ½(s + 1/s)·vʰΔt
        var displacement = (rWrapped + scaled.H * shift.AsVec3d) - 0.99 * rw;
        Near.Absolute(0.04000202020202020202, displacement.X, 1e-14, "displacement without uniform contraction");

        // P2 §5.5: 三斜晶で ID 11 を a 方向に分率 +0.04 動かすと、面を越えて像 (1, 0, 0)。真の移動は 0.16 Å
        var tri = Cell.Create(Triclinic);
        var moved = Cell.WrapFractional(S11 + new Vec3d(0.04, 0, 0), out var crossed);
        Assert.Equal(new Int3(1, 0, 0), crossed);
        Assert.True((tri.ToCartesian(moved) - new Vec3d(0.08, 0.76, 1.20)).Length < 1e-14, "stored Cartesian");
        Assert.True((tri.ToCartesian(moved + crossed.AsVec3d) - new Vec3d(4.08, 0.76, 1.20)).Length < 1e-14, "continuous Cartesian");
        Near.Absolute(0.16, (tri.ToCartesian(moved + crossed.AsVec3d) - tri.ToCartesian(S11)).Length, 1e-14, "true displacement");
    }

    [Fact] // 261216Cl 追加
    public void NegativeAndMultipleBoundaryCrossing()
    {
        // 負の側は floor (ゼロ方向へ切り捨てない)
        Assert.Equal(new Int3(-3, 7, 0), Image(new Vec3d(-2.3, 7.25, 0)));
        Near.Absolute(0.7, Cell.WrapFractional(new Vec3d(-2.3, 0, 0), out _).X, 1e-15, "-2.3");
        // 負の微小値: s − floor(s) が丸めで 1 になるので 0 と像 0 にそろえる
        var tiny = Cell.WrapFractional(new Vec3d(-1e-17, -0.0, 3.0), out var tinyImage);
        Assert.Equal(new Vec3d(0, 0, 0), tiny);
        Assert.Equal(new Int3(0, 0, 3), tinyImage);
        // 1 − 2⁻⁵⁴ は 1 に丸まるので像 0、1 − 2⁻⁵³ は 1 未満で表せるので像 −1 (どちらも位置と像は食い違わない)
        Assert.Equal(new Int3(0, 0, 0), Image(new Vec3d(-Math.Pow(2, -54), 0, 0)));
        Assert.Equal(new Int3(-1, 0, 0), Image(new Vec3d(-Math.Pow(2, -53), 0, 0)));
        Assert.Equal(1 - Math.Pow(2, -53), Cell.WrapFractional(new Vec3d(-Math.Pow(2, -53), 0, 0), out _).X);

        // 連続の軌跡が何度も面を越える: 0.1 から −0.37 ずつ 20 歩 (負の向きに 7 面ほど)、次に +0.61 ずつ 30 歩
        var s = 0.1;
        var steps = Enumerable.Repeat(-0.37, 20).Concat(Enumerable.Repeat(0.61, 30));
        foreach (var step in steps)
        {
            s += step;
            var w = Cell.WrapFractional(new Vec3d(s, 0, 0), out var image).X;
            Assert.Equal((int)Math.Floor(s), image.X);
            Assert.True(Math.Abs(w + image.X - s) <= 1e-15 * Math.Max(1, Math.Abs(s)));
        }

        static Int3 Image(Vec3d s) { Cell.WrapFractional(s, out var image); return image; }
    }

    [Fact] // 261216Cl 追加
    public void InvalidCellRejected()
    {
        Assert.Throws<ArgumentException>(() => Cell.Create(Matrix3d.Diagonal(double.NaN, 1, 1)));
        Assert.Throws<ArgumentException>(() => Cell.Create(Matrix3d.Diagonal(double.PositiveInfinity, 1, 1)));
        Assert.Throws<ArgumentException>(() => Cell.Create(default));
        Assert.Throws<ArgumentException>(() => Cell.Create(Matrix3d.FromColumns(new(0, 1, 0), new(1, 0, 0), new(0, 0, 1)))); // 左手系
        Assert.Throws<ArgumentException>(() => Cell.Create(Matrix3d.FromColumns(new(1, 0, 0), new(0, 1, 0), new(1, 1, 0)))); // 特異
        Assert.Throws<ArgumentException>(() => Cell.Create(Matrix3d.FromColumns(new(1, 0, 0), new(0, 1, 0), new(0.3, 0.2, 1e-7)))); // ほぼ平ら
        Assert.Throws<ArgumentException>(() => Cell.Create(Matrix3d.Diagonal(1e200, 1e200, 1e200))); // 体積が無限大

        // 悪条件の判定は長さの単位によらない: 一様に小さく・大きくしたセルは受ける
        Near.Relative(1e-8, Cell.Create(Matrix3d.Diagonal(1e-8, 1e-8, 1e-8)).MinHeightA, 1e-14, "tiny cell");
        Near.Relative(1e8 * 3.7406483790523690773, Cell.Create(1e8 * Triclinic).MinHeightA, 1e-14, "large cell");

        var cell = Cell.Create(Triclinic);
        Assert.Throws<ArgumentOutOfRangeException>(() => cell.ScaleIsotropically(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => cell.ScaleIsotropically(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => cell.ScaleIsotropically(double.NaN));
        Assert.Throws<ArgumentException>(() => cell.NearestImage(new Vec3d(double.NaN, 0, 0)));
        Assert.Throws<ArgumentOutOfRangeException>(() => cell.NearestImage(new Vec3d(1e10, 0, 0)));
        Assert.Throws<ArgumentOutOfRangeException>(() => Cell.WrapFractional(new Vec3d(0, double.NaN, 0), out _));
        Assert.Throws<ArgumentOutOfRangeException>(() => Cell.WrapFractional(new Vec3d(0, 0, 3e9), out _));
        Assert.Throws<OverflowException>(() => new Int3(int.MaxValue, 0, 0) + new Int3(1, 0, 0));
        Assert.Throws<OverflowException>(() => new Int3(0, int.MinValue, 0) - new Int3(0, 1, 0));
    }

    [Fact] // 261216Cl 追加 (M1e)
    public void NumericallySingularCellsRejected()
    {
        // 真は特異なのに、行列式が丸めで正になり、計算した幅も大きく出るセル (codex2 I5-D: 対角 B・ほかは L の対称行列、真の最小の幅 1.45×10⁻¹⁵ が計算では 5.43。
        // I5-P: 第 1・2 行が同じで真の体積 0 が計算では 24.4、幅 57.6)。M1d までは受けていた。逆行列の残差 (M1e) で拒む
        const double L = 18.000000000000004, B = 18.000000000000007;
        foreach (var h in new[]
        {
            Matrix3d.FromColumns(new(L, L, L), new(L, B, L), new(L, L, B)),
            Matrix3d.FromRows(new(1e6, 1.2e6, 1.3e6), new(1e6, 1.2e6, 1.3e6), new(1e6, 1200000.0000001, 1300000.0000003)),
        })
        {
            Assert.True(h.Determinant > 0, $"det {h.Determinant}"); // 左手系として拒んだのではないことを先に確かめる
            var e = Assert.Throws<ArgumentException>(() => Cell.Create(h));
            Assert.Contains("numerically singular", e.Message); // 261216Cl 変更 (I6): 残差の検査で拒んだことまで確かめる (以前は "singular" で、ほぼ特異の比とも区別しなかった)
        }

        // ほぼ特異の比 (最小の幅 / 最長の軸 ≥ 10⁻⁶) は、計算した幅と真の幅の下限の小さい方で判定する。diag(1, 10⁶, 10⁶) は計算した幅がちょうど 10⁻⁶·最長だが、
        // 下限は 1 − 5×10⁻¹⁵ なので拒む。少し太いセルは受ける
        Assert.Throws<ArgumentException>(() => Cell.Create(Matrix3d.Diagonal(1, 1e6, 1e6)));
        _ = Cell.Create(Matrix3d.Diagonal(1.00001, 1e6, 1e6));
    }

    [Fact] // 261216Cl 追加 (M1e)
    public void SafeHeightIsALowerBound()
    {
        // 真の最小の幅 (40〜50 桁の有理数・Decimal で求めた値) に対し、SafeMinHeightA は常に下限で、普通のセルでは 10⁻¹⁴ の桁まで締まる。
        // 悪条件のセル (I5-P の対角 514.08・非対角 510、I5-D の L 型、I5-P の反例 ②) では、計算した幅 MinHeightA が真の幅を上回る (力場の幅の検査に使えない理由)
        const double A = 2097156.0825829045, K = 2097152;
        foreach (var (h, exact, ordinary) in new (Matrix3d, double, bool)[]
        {
            (Matrix3d.Diagonal(12, 12, 12), 12, true),
            (Triclinic, 3.74064837905236904968, true), // 261216Cl 変更 (I6): 十進の 1.6・−0.8・1.3 でなく、double を入れたセルの真の幅
            (Matrix3d.FromColumns(new(5, 1, 0), new(0, 6.1, 0), new(0, 0, 8.5)), 5, true),
            (Matrix3d.FromColumns(new(514.0824901326172, 510, 510), new(510, 514.0824901326172, 510), new(510, 510, 514.0824901326172)), 4.999999999999889862, false),
            (Matrix3d.FromColumns(new(1e4, 1e4, 1e4), new(1e4, 10012.252451266355, 1e4), new(1e4, 1e4, 10012.252451266355)), 4.9999999998517542640, false),
            (Matrix3d.FromColumns(new(A, K, K), new(K, A, K), new(K, K, A)), 5.0001224743065059867, false),
        })
        {
            var cell = Cell.Create(h);
            Assert.True(cell.SafeMinHeightA <= exact, $"safe {cell.SafeMinHeightA:R} > exact {exact:R}");
            if (ordinary)
            {
                Assert.True(cell.InverseResidual < 2e-14, $"residual {cell.InverseResidual}");
                Assert.True(cell.SafeMinHeightA >= exact * (1 - 3e-14), $"safe {cell.SafeMinHeightA:R} too loose for exact {exact:R}");
            }
            else Assert.True(cell.MinHeightA > exact, $"computed {cell.MinHeightA:R} vs exact {exact:R}");
        }
    }

    [Fact] // 261216Cl 追加 (I6)
    public void NearestImageSearchesWithTrueHeights()
    {
        // 計算した幅 HeightsA が真の幅を上回る悪条件のセル (60° で |A1| = 3|A0| の層を K(1, 1, 1) で積んだもの。HeightsA.X = 5.0000326、真の幅 4.99999999977) で、
        // 探索の範囲を計算した幅で切ると最小の像 (0, 0, 0) を外し、9.8×10⁻⁶ Å 長い (1, 0, −1) を返していた (ワークフローの査読 numerics-2 が再現)。整数像の総当たりと一致する
        var h = Matrix3d.FromRows(new(2158057.9878953244, 2158050.153176581, 2158054.9457442095), new(2158056.5432667523, 2158068.864765183, 2158054.9457442095),
            new(2158050.3060705517, 2158045.8192908643, 2158054.9457442095));
        var cell = Cell.Create(h);
        foreach (var ds in new Vec3d[] { new(0.6666653645969726, -0.11111089409800053, -0.555554470498972), new(-0.6666653645969726, 0.11111089409800053, 0.555554470498972) })
        {
            var found = cell.NearestImage(ds);
            var (length, _) = Enumerate(h, ds, 3);
            Near.Absolute(length, found.DisplacementA.Length, 1e-9, $"nearest for {ds}");
            Assert.True(found.DisplacementA.Length < 3.33333, $"|r| = {found.DisplacementA.Length:R}");
        }
    }
}
