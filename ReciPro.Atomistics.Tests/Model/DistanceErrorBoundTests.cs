using System.Numerics;
using ReciPro.Atomistics.Model;

namespace ReciPro.Atomistics.Tests.Model;

/// <summary>261216Cl 追加 (M2a・I9): <see cref="RoundingImage.DistanceErrorBoundA"/> (E = R·10⁻¹² + Δ、Δ = 64u·L·S) を、保存した double を正確な実数とみなした
/// 二進有理数の演算で照合する (I9 の Claude のワークフローの探り P2・P8 を、乱数の種と組の数を固定して縮めたもの。探りは 109 万組で違反 0、誤差の最大は Δ の 5 %)。各組について
/// ① 選んだ像の計算した距離 √(fl r²) と、その像の真の距離の差 ≤ Δ (導出は ≤ 49u·L·S)、
/// ② 数えた (fl r² &lt; fl R²) なら選んだ像の真の距離 &lt; R + E、③ 数えないなら近くの像 (窓 ±2、悪条件のセルは ±3) の真の距離 ≥ R − E。
/// セルは立方・直方・回転・三斜・反例 ②・その 2 倍・ユニモジュラーの歪み・平たいセル・10⁻¹⁰⁰ と 10¹⁰⁰ の大きさ (軸に沿う。回したものは 10⁻⁶⁰ と 10⁶⁰。
/// 10^±100 で回すと Cell.Create の外積の長さが桁あふれして作れない。I10-D)・回転した反例 ②</summary>
public class DistanceErrorBoundTests
{
    const double A = 2097156.0825829045, K = 2097152;

    /// <summary>二進有理数 M·2^E (和・差・積は正確)</summary>
    readonly struct Dyadic(BigInteger m, int e)
    {
        public BigInteger M { get; } = m;
        public int E { get; } = e;

        public static Dyadic Of(double d)
        {
            Assert.True(double.IsFinite(d));
            if (d == 0) return new(BigInteger.Zero, 0);
            var bits = BitConverter.DoubleToInt64Bits(d);
            var exponent = (int)((bits >> 52) & 0x7FF);
            var mantissa = bits & 0xFFFFFFFFFFFFFL;
            if (exponent == 0) exponent = 1; else mantissa |= 1L << 52;
            return new(bits < 0 ? -new BigInteger(mantissa) : new BigInteger(mantissa), exponent - 1075);
        }

        public static Dyadic operator +(Dyadic a, Dyadic b)
        {
            if (a.M.IsZero) return b;
            if (b.M.IsZero) return a;
            var e = Math.Min(a.E, b.E);
            return new((a.M << (a.E - e)) + (b.M << (b.E - e)), e);
        }

        public static Dyadic operator -(Dyadic a, Dyadic b) => a + new Dyadic(-b.M, b.E);
        public static Dyadic operator *(Dyadic a, Dyadic b) => new(a.M * b.M, a.E + b.E);
        public static bool operator <(Dyadic a, Dyadic b) => (a - b).M.Sign < 0;
        public static bool operator >(Dyadic a, Dyadic b) => (a - b).M.Sign > 0;
    }

    static double Sym(Random r) => 2 * r.NextDouble() - 1;

    static Vec3d RandomUnit(Random r)
    {
        while (true)
        {
            var v = new Vec3d(Sym(r), Sym(r), Sym(r));
            if (v.Length is > 0.1 and <= 1) return v / v.Length;
        }
    }

    static Matrix3d RandomRotation(Random r)
    {
        double u1 = r.NextDouble(), u2 = r.NextDouble(), u3 = r.NextDouble();
        double w = Math.Sqrt(1 - u1) * Math.Sin(2 * Math.PI * u2), x = Math.Sqrt(1 - u1) * Math.Cos(2 * Math.PI * u2);
        double y = Math.Sqrt(u1) * Math.Sin(2 * Math.PI * u3), z = Math.Sqrt(u1) * Math.Cos(2 * Math.PI * u3);
        return Matrix3d.FromRows(
            new(1 - 2 * (y * y + z * z), 2 * (x * y - z * w), 2 * (x * z + y * w)),
            new(2 * (x * y + z * w), 1 - 2 * (x * x + z * z), 2 * (y * z - x * w)),
            new(2 * (x * z - y * w), 2 * (y * z + x * w), 1 - 2 * (x * x + y * y)));
    }

    /// <summary>11 の族のセル (作れなければ null)。悪条件の族 (反例 ②・ユニモジュラー・平たい) は true</summary>
    static (Cell? Cell, bool IllConditioned) MakeCell(Random r, int family)
    {
        Matrix3d h;
        switch (family)
        {
            case 0: { var l = 5 + 40 * r.NextDouble(); h = Matrix3d.Diagonal(l, l, l); break; }
            case 1: h = Matrix3d.Diagonal(5 + 30 * r.NextDouble(), 5 + 30 * r.NextDouble(), 5 + 30 * r.NextDouble()); break;
            case 2: h = (5 + 40 * r.NextDouble()) * RandomRotation(r); break;
            case 3:
                {
                    var m = Matrix3d.FromRows(new(1 + 0.4 * Sym(r), 0.5 * Sym(r), 0.5 * Sym(r)), new(0.5 * Sym(r), 1 + 0.4 * Sym(r), 0.5 * Sym(r)), new(0.5 * Sym(r), 0.5 * Sym(r), 1 + 0.4 * Sym(r)));
                    h = (5 + 30 * r.NextDouble()) * (RandomRotation(r) * m);
                    break;
                }
            case 4: h = Matrix3d.FromColumns(new(A, K, K), new(K, A, K), new(K, K, A)); break;
            case 5: h = Matrix3d.FromColumns(new(2 * A, 2 * K, 2 * K), new(2 * K, 2 * A, 2 * K), new(2 * K, 2 * K, 2 * A)); break;
            case 6:
                {
                    var l = 5 + 20 * r.NextDouble();
                    h = Matrix3d.FromColumns(new(l, 0, 0), new(r.Next(-30, 31) * l, l, 0), new(r.Next(-30, 31) * l, r.Next(-30, 31) * l, l));
                    if (r.NextDouble() < 0.5) h = RandomRotation(r) * h;
                    break;
                }
            case 7:
                {
                    var l = 10 + 10 * r.NextDouble();
                    var t = Math.Pow(10, -3 - 2 * r.NextDouble());
                    h = Matrix3d.FromColumns(new(l, 0, 0), new(l * Math.Cos(t), l * Math.Sin(t), 0), new(0.3 * l, 0.2 * l, l));
                    if (r.NextDouble() < 0.5) h = RandomRotation(r) * h;
                    break;
                }
            case 8: { var l = 5 + 40 * r.NextDouble(); h = r.NextDouble() < 0.5 ? Matrix3d.Diagonal(l * 1e-100, l * 1e-100, l * 1e-100) : l * 1e-60 * RandomRotation(r); break; }
            case 9: { var l = 5 + 40 * r.NextDouble(); h = r.NextDouble() < 0.5 ? Matrix3d.Diagonal(l * 1e100, l * 1e100, l * 1e100) : l * 1e60 * RandomRotation(r); break; }
            default: h = RandomRotation(r) * Matrix3d.FromColumns(new(A, K, K), new(K, A, K), new(K, K, A)); break;
        }
        if (h.Determinant < 0) h = Matrix3d.FromColumns(h.Column1, h.Column0, h.Column2);
        try { return (Cell.Create(h), family is 4 or 5 or 6 or 7 or 10); } catch (ArgumentException) { return (null, false); }
    }

    /// <summary>nearHalf = false は半径を幅の 5〜50 %、true は幅の半分のすぐ下に置き (確かめる道)、組を最も狭い面の法線の近くの向きに離す</summary>
    [Theory] // 261216Cl 追加
    [InlineData(1216002, false)]
    [InlineData(1216008, true)]
    public void BoundHoldsInExactArithmetic(int seed, bool nearHalf)
    {
        var r = new Random(seed);
        int samples = 0, checkedPath = 0, counted = 0, attempts = 0;
        while (samples < 3000)
        {
            Assert.True(++attempts < 100_000, "too many rejected samples");
            var (cell, ill) = MakeCell(r, r.Next(11));
            if (cell is null) continue;
            var (h, inverse) = (cell.H, cell.InverseH);
            var safe = cell.SafeMinHeightA;
            // 最も狭い面の法線 (B の最も長い行) と、その幅
            Vec3d[] rows = [new(inverse.M00, inverse.M01, inverse.M02), new(inverse.M10, inverse.M11, inverse.M12), new(inverse.M20, inverse.M21, inverse.M22)];
            var normal = rows.MaxBy(v => v.Length);
            var height = 1 / normal.Length;
            normal /= normal.Length;

            var radius = nearHalf ? safe / 2 * (1 - Math.Pow(10, -(2 + 12 * r.NextDouble()))) : safe * (0.05 + 0.449 * r.NextDouble());
            var far = r.Next(6) switch { 0 => 0.0, 1 => 1, 2 => 10, 3 => 1e3, 4 => 1e6, _ => 1e9 };
            var xj = h * new Vec3d(r.NextDouble() + Math.Round(far * Sym(r)), r.NextDouble() + Math.Round(far * Sym(r)), r.NextDouble() + Math.Round(far * Sym(r)));
            var shift = r.NextDouble() < 0.3 ? new Vec3d(Math.Round(far * Sym(r)), Math.Round(far * Sym(r)), Math.Round(far * Sym(r))) : new Vec3d(r.Next(-3, 4), r.Next(-3, 4), r.Next(-3, 4));
            var distance = r.Next(4) switch
            {
                0 => radius * (1 + Math.Pow(10, -16 + 6 * r.NextDouble()) * Sym(r)),
                1 => radius * (1 + 1e-12 * Sym(r)),
                2 => radius * 2 * r.NextDouble(),
                _ => safe * 0.5 * (1 + 1e-9 * Sym(r)),
            };
            var direction = nearHalf && r.NextDouble() < 0.7 ? normal + Math.Pow(10, -(1 + 8 * r.NextDouble())) * RandomUnit(r) : RandomUnit(r);
            direction /= direction.Length;
            if (nearHalf && r.NextDouble() < 0.5) distance = height / 2 * (1 + Math.Pow(10, -(3 + 13 * r.NextDouble())) * Sym(r));
            var xi = xj + h * shift + distance * direction;
            if (!(xi.IsFinite && xj.IsFinite)) continue;

            // a は 2 原子の分率の最大 (2 割は遠くの 3 つめの原子を模して大きくする)
            var (si, sj) = (inverse * xi, inverse * xj);
            var a = new[] { si.X, si.Y, si.Z, sj.X, sj.Y, sj.Z }.Max(Math.Abs);
            if (r.NextDouble() < 0.2) a = Math.Max(a, Math.Pow(10, 6 * r.NextDouble()));
            RoundingImage image;
            try { image = new RoundingImage(cell, radius, a); } catch (ArgumentException) { continue; } // 幅か精度が足りない
            if (image.Checked) checkedPath++;

            double dx = xi.X - xj.X, dy = xi.Y - xj.Y, dz = xi.Z - xj.Z;
            double rx = dx, ry = dy, rz = dz;
            image.Reduce(ref rx, ref ry, ref rz);
            // 選んだ像の番号を引き戻し、同じ式で同じ変位になることを確かめる (正確な真の変位はこの番号で作る)
            var g = inverse * new Vec3d(dx - rx, dy - ry, dz - rz);
            double n0 = Math.Round(g.X), n1 = Math.Round(g.Y), n2 = Math.Round(g.Z);
            var (vx, vy, vz) = cell.IsAxisAligned
                ? (dx - h.M00 * n0, dy - h.M11 * n1, dz - h.M22 * n2)
                : (dx - (h.M00 * n0 + h.M01 * n1 + h.M02 * n2), dy - (h.M10 * n0 + h.M11 * n1 + h.M12 * n2), dz - (h.M20 * n0 + h.M21 * n1 + h.M22 * n2));
            Assert.True(vx == rx && vy == ry && vz == rz, "image number not recovered");
            samples++;

            Dyadic Distance2(double m0, double m1, double m2)
            {
                var ex = Dyadic.Of(xi.X) - Dyadic.Of(xj.X) - (Dyadic.Of(h.M00) * Dyadic.Of(m0) + Dyadic.Of(h.M01) * Dyadic.Of(m1) + Dyadic.Of(h.M02) * Dyadic.Of(m2));
                var ey = Dyadic.Of(xi.Y) - Dyadic.Of(xj.Y) - (Dyadic.Of(h.M10) * Dyadic.Of(m0) + Dyadic.Of(h.M11) * Dyadic.Of(m1) + Dyadic.Of(h.M12) * Dyadic.Of(m2));
                var ez = Dyadic.Of(xi.Z) - Dyadic.Of(xj.Z) - (Dyadic.Of(h.M20) * Dyadic.Of(m0) + Dyadic.Of(h.M21) * Dyadic.Of(m1) + Dyadic.Of(h.M22) * Dyadic.Of(m2));
                return ex * ex + ey * ey + ez * ez;
            }
            var picked = Distance2(n0, n1, n2);
            var e = image.DistanceErrorBoundA;
            var delta = e - radius * RoundingImage.WidthMargin;
            var computed = Math.Sqrt(rx * rx + ry * ry + rz * rz);
            var what = $"seed {seed} sample {samples} R {radius:R} a {a:R} xi {xi} xj {xj}";

            // ① |√(fl r²) − 真の距離| ≤ Δ (二乗で比べる)
            var (lo, hi) = (Dyadic.Of(computed) - Dyadic.Of(delta), Dyadic.Of(computed) + Dyadic.Of(delta));
            Assert.False(picked > hi * hi, "① above: " + what);
            Assert.False(lo.M.Sign > 0 && picked < lo * lo, "① below: " + what);

            var isCounted = rx * rx + ry * ry + rz * rz < radius * radius;
            if (isCounted)
            {
                counted++;
                var bound = Dyadic.Of(radius) + Dyadic.Of(e);
                Assert.True(picked < bound * bound, "② " + what);
            }
            else if (radius - e > 0)
            {
                var w = ill ? 3 : 2;
                var bound = Dyadic.Of(radius) - Dyadic.Of(e);
                for (var k0 = -w; k0 <= w; k0++)
                    for (var k1 = -w; k1 <= w; k1++)
                        for (var k2 = -w; k2 <= w; k2++)
                            Assert.False(Distance2(n0 + k0, n1 + k1, n2 + k2) < bound * bound, $"③ image ({k0}, {k1}, {k2}) " + what);
            }
        }
        Assert.True(counted > 300 && counted < samples - 300, $"counted {counted} of {samples}");
        if (nearHalf) Assert.True(checkedPath > 100, $"checked path {checkedPath}");
    }
}
