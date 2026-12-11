using System.Linq;
using System.Numerics;

namespace ReciPro;

/// <summary>261211Cl 追加: 結晶の幾何の計算 (面間隔・角度・晶帯軸・等価な面と方向・消滅則・構造因子)。
/// MCP の道具 crystal_geometry とマクロの Crystal の関数が共に使う (計算は 1 か所。作者 12-11「マクロにも、MCPにも」)。
/// 角度は面の法線 (逆格子ベクトル g = h a* + k b* + l c*) と方向 (実格子ベクトル r = u a + v b + w c) のなす角で、平行は 0°・反平行は 180°
/// (核の GetAnglePlanes は反平行でも 0 を返すので使わない)</summary>
internal static class CrystalGeometry
{
    /// <summary>面 (hkl) の逆格子ベクトル (1/nm、2π なし)</summary>
    public static Vector3DBase G(Crystal c, (int H, int K, int L) p) => p.H * c.A_Star + p.K * c.B_Star + p.L * c.C_Star;

    /// <summary>方向 [uvw] の実格子ベクトル (nm)</summary>
    public static Vector3DBase R(Crystal c, (int U, int V, int W) d) => d.U * c.A_Axis + d.V * c.B_Axis + d.W * c.C_Axis;

    /// <summary>2 つのベクトルのなす角 (度)。どちらかが 0 なら NaN</summary>
    public static double AngleDeg(Vector3DBase a, Vector3DBase b)
    {
        var n = a.Length * b.Length;
        return n > 0 ? Math.Acos(Math.Clamp(a * b / n, -1, 1)) * 180 / Math.PI : double.NaN;
    }

    /// <summary>外積を最小の整数に約したもの。2 面 → 晶帯軸 [uvw] = (h₁k₁l₁) × (h₂k₂l₂) (核の GetZoneAxis と同じ向き)、2 方向 → 両方を含む面 (hkl)。平行なら (0, 0, 0)</summary>
    public static (int X, int Y, int Z) Cross((int X, int Y, int Z) a, (int X, int Y, int Z) b)
    {
        long x = (long)a.Y * b.Z - (long)a.Z * b.Y, y = (long)a.Z * b.X - (long)a.X * b.Z, z = (long)a.X * b.Y - (long)a.Y * b.X;
        var g = Gcd(Gcd(Math.Abs(x), Math.Abs(y)), Math.Abs(z));
        return g == 0 ? (0, 0, 0) : ((int)(x / g), (int)(y / g), (int)(z / g));
    }

    static long Gcd(long a, long b) { while (b != 0) (a, b) = (b, a % b); return a; }

    /// <summary>Laue 群 (点群 + 反転) で等価な面。Friedel の法則のもとで回折が同じになる組 (粉末の多重度はこの数)</summary>
    public static (int H, int K, int L)[] EquivalentPlanes(Crystal c, (int H, int K, int L) p) => SymmetryStatic.GenerateEquivalentPlanes(p, c.Symmetry, addInversionCenter: true);

    /// <summary>Laue 群 (点群 + 反転) で等価な方向</summary>
    public static (int U, int V, int W)[] EquivalentAxes(Crystal c, (int U, int V, int W) d) => SymmetryStatic.GenerateEquivalentAxes(d, c.Symmetry, addInversionCenter: true);

    /// <summary>空間群の消滅則で禁制なら、その則 (例 "h+k=2n")。許されれば null</summary>
    public static string ExtinctionRule(Crystal c, (int H, int K, int L) p) => c.Symmetry.GetFirstExtinctionRule(p.H, p.K, p.L);

    /// <summary>運動学の構造因子 F (原子変位パラメータを含む)。electron: 電子の散乱因子 (中性原子は Kirkland、イオンは Peng) の和 (Å)。xray: X 線の散乱因子の和 (電子の数、異常分散なし)。
    /// 運動学の SAED (simulate_saed の kinematical) と同じ式。核の散乱因子は 0.1 倍の単位 (電子は nm、X 線は電子の数の 1/10) なので、ここで 10 倍する
    /// (Si (111) で電子 18.2 Å・X 線 58.9 電子。4√2 f の文献値と合う)</summary>
    public static Complex StructureFactor(Crystal c, (int H, int K, int L) p, WaveSource source)
    {
        var g = G(c, p);
        return 10 * Crystal.GetStructureFactor(source, c.Atoms, (p.H, p.K, p.L), g.Length2 / 4);
    }

    /// <summary>六方の 4 指数の面 (h k i l) を 3 指数 (h k l) に。i = −(h + k) でなければ null</summary>
    public static (int H, int K, int L)? PlaneFrom4((int H, int K, int I, int L) p) => p.I == -(p.H + p.K) ? (p.H, p.K, p.L) : null;

    /// <summary>3 指数の面 (h k l) を 4 指数 (h k −(h+k) l) に</summary>
    public static (int H, int K, int I, int L) PlaneTo4((int H, int K, int L) p) => (p.H, p.K, -(p.H + p.K), p.L);

    /// <summary>六方の 4 指数の方向 [u v t w] を 3 指数 [U V W] = [u−t, v−t, w] に (最小の整数に約す)。u + v + t = 0 でなければ null</summary>
    public static (int U, int V, int W)? AxisFrom4((int U, int V, int T, int W) d)
    {
        if (d.U + d.V + d.T != 0) return null;
        var (x, y, z) = (d.U - d.T, d.V - d.T, d.W);
        var g = (int)Gcd(Gcd(Math.Abs(x), Math.Abs(y)), Math.Abs(z));
        return g <= 1 ? (x, y, z) : (x / g, y / g, z / g);
    }

    /// <summary>3 指数の方向 [U V W] を 4 指数 [u v t w] = [(2U−V)/3, (2V−U)/3, −(U+V)/3, W] に (整数になるように 3 倍してから最小の整数に約す)</summary>
    public static (int U, int V, int T, int W) AxisTo4((int U, int V, int W) d)
    {
        int[] v = [2 * d.U - d.V, 2 * d.V - d.U, -(d.U + d.V), 3 * d.W];
        var g = (int)v.Aggregate(0L, (a, x) => Gcd(a, Math.Abs(x)));
        return g <= 1 ? (v[0], v[1], v[2], v[3]) : (v[0] / g, v[1] / g, v[2] / g, v[3] / g);
    }
}
