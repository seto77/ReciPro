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
        // return n > 0 ? Math.Acos(Math.Clamp(a * b / n, -1, 1)) * 180 / Math.PI : double.NaN; // 261211Cl 変更前 (codex 査読: 反平行が 179.999999° になる)
        return n > 0 ? Math.Atan2(a.Cross(b).Length, a * b) * 180 / Math.PI : double.NaN; // 261211Cl 変更: 0° と 180° の近くでも丸めの誤差が小さい
    }

    /// <summary>外積を最小の整数に約したもの。2 面 → 晶帯軸 [uvw] = (h₁k₁l₁) × (h₂k₂l₂) (核の GetZoneAxis と同じ向き)、2 方向 → 両方を含む面 (hkl)。平行なら (0, 0, 0)</summary>
    public static (int X, int Y, int Z) Cross((int X, int Y, int Z) a, (int X, int Y, int Z) b)
    {
        long x = (long)a.Y * b.Z - (long)a.Z * b.Y, y = (long)a.Z * b.X - (long)a.X * b.Z, z = (long)a.X * b.Y - (long)a.Y * b.X;
        var g = Gcd(Gcd(Math.Abs(x), Math.Abs(y)), Math.Abs(z));
        // return g == 0 ? (0, 0, 0) : ((int)(x / g), (int)(y / g), (int)(z / g)); // 261211Cl 変更前 (codex 査読: 大きい指数で int が溢れて符号が化ける)
        return g == 0 ? (0, 0, 0) : (checked((int)(x / g)), checked((int)(y / g)), checked((int)(z / g))); // 261211Cl 変更: 溢れたら OverflowException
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
        if (ExtinctionRule(c, p) != null) return Complex.Zero; // 261211Cl 追加 (codex 査読): 空間群の消滅則で禁制なら厳密に 0 (原子の和の丸めの残りを返さない)
        var g = G(c, p);
        return 10 * Crystal.GetStructureFactor(source, c.Atoms, (p.H, p.K, p.L), g.Length2 / 4);
    }

    /// <summary>261211Cl 追加 (codex 査読): 散乱因子の当てはめの範囲 s = sinθ/λ ≤ 6 Å⁻¹ (Waasmaier–Kirfel・Kirkland・Peng とも) に入るか。外では構造因子を返さない</summary>
    public static bool InScatteringFactorRange(Crystal c, (int H, int K, int L) p) => G(c, p).Length / 20 <= MaxS;

    /// <summary>261211Cl 追加: 散乱因子の当てはめの上限 s = sinθ/λ (Å⁻¹)</summary>
    public const double MaxS = 6;

    /// <summary>261211Cl 追加 (codex 査読): 方向 [uvw] の周期 (nm) = その向きの最短の格子の並進の長さ。指数を約し、格子心 (A・B・C・I・F・六方設定の R) の並進も考える。
    /// 例: Si (F) の [110] は (a + b)/2 で a/√2</summary>
    public static double RepeatNm(Crystal c, (int U, int V, int W) d)
    {
        var (u, v, w) = CrystalOrientation.Reduce(d.U, d.V, d.W);
        var sym = c.Symmetry;
        (double X, double Y, double Z)[] t = sym.LatticeTypeStr switch
        {
            "A" => [(0, 0.5, 0.5)],
            "B" => [(0.5, 0, 0.5)],
            "C" => [(0.5, 0.5, 0)],
            "I" => [(0.5, 0.5, 0.5)],
            "F" => [(0, 0.5, 0.5), (0.5, 0, 0.5), (0.5, 0.5, 0)],
            "R" when sym.SpaceGroupHMStr.Contains("Hex") => [(2 / 3.0, 1 / 3.0, 1 / 3.0), (1 / 3.0, 2 / 3.0, 2 / 3.0)], // 消滅則 (−h+k+l=3n) と同じ判定
            _ => [],
        };
        static bool integer(double x) => Math.Abs(x - Math.Round(x)) < 1e-9;
        var m = new[] { 3, 2 }.FirstOrDefault(m => t.Any(s => integer((double)u / m - s.X) && integer((double)v / m - s.Y) && integer((double)w / m - s.Z)));
        return R(c, (u, v, w)).Length / (m == 0 ? 1 : m);
    }

    /// <summary>261211Cl 追加 (codex 査読): 六方の軸か (a = b、α = β = 90°、γ = 120°)。4 指数を受けてよいか</summary>
    public static bool IsHexagonalAxes(Crystal c)
    {
        const double deg = 180 / Math.PI;
        return Math.Abs(c.A - c.B) <= 1e-6 * c.A && Math.Abs(c.Alpha * deg - 90) < 1e-6 && Math.Abs(c.Beta * deg - 90) < 1e-6 && Math.Abs(c.Gamma * deg - 120) < 1e-6;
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
