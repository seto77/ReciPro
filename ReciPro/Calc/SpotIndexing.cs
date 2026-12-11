using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace ReciPro;

/// <summary>261211Cl 追加: 実測の回折図形の指数づけ (作者の選んだ機能 2)。透過波から 2 つの斑点への距離 (d に直したもの) と、その 2 本のなす角から、
/// 晶帯軸 [uvw] と 2 つの斑点の指数を誤差の小さい順に返す。複数の結晶で探せば相の同定になる。MCP の道具 index_spot_pattern とマクロの Crystal.FindZoneAxes が共に使う。
/// 核の FindZoneAxis.GetZoneAxis は結晶の面の表 (SetPlanes) を書き換え、当てはまりの点数も持たないので使わない (同じ規則: 晶帯軸 = g₁ × g₂)。
/// 同じ解の重複は、Laue 群 (点群 + 反転) で等価な晶帯軸と、等価な 2 つの面の組で 1 つにまとめる</summary>
internal static class SpotIndexing
{
    /// <summary>1 つの解。D1・D2・D3 (Å)・AngleDeg は計算値。D3 は 2 つの斑点を結ぶ辺 g₁ − g₂ の d。
    /// Score は誤差を許容幅で割った値の二乗平均の平方根 (1 以下なら全部が許容幅の中)</summary>
    public readonly record struct Solution((int U, int V, int W) Zone, (int H, int K, int L) G1, (int H, int K, int L) G2,
        double D1, double D2, double AngleDeg, double D3, double Score);

    /// <summary>箱の中の指数の数の上限 (これを超える探索は大きすぎる: 小さい d と大きい格子)</summary>
    public const long MaxIndices = 4_000_000;

    /// <summary>d の範囲に入る反射の数の上限 (これを超えると組の数が増えすぎ、答えも絞れない)</summary>
    public const int MaxSpots = 5_000;

    /// <summary>探索する。d1・d2・d3 は Å、angleDeg は度。dTol は相対 (0.02 = 2 %)、angleTol は度。d3 は省略可 (NaN)。
    /// includeForbidden = false なら空間群の消滅則で禁制の反射を除く (動力学の二重回折で禁制の斑点が出ることはある)</summary>
    public static List<Solution> Search(Crystal c, double d1, double d2, double angleDeg, double dTol, double angleTol, double d3 = double.NaN,
        bool includeForbidden = false, int maxResults = 20, CancellationToken ct = default)
    {
        // 逆格子ベクトルの長さ (1/nm) の範囲。g [1/nm] = 10 / d [Å]
        (double Lo, double Hi) range(double d) => (10 / (d * (1 + dTol)), 10 / (d * (1 - dTol)));
        var (r1, r2) = (range(d1), range(d2));
        var gMax = Math.Max(r1.Hi, r2.Hi);
        int hMax = (int)Math.Ceiling(gMax * c.A_Axis.Length), kMax = (int)Math.Ceiling(gMax * c.B_Axis.Length), lMax = (int)Math.Ceiling(gMax * c.C_Axis.Length);
        if ((2L * hMax + 1) * (2L * kMax + 1) * (2L * lMax + 1) > MaxIndices)
            throw new ArgumentException($"The search box is too large ({hMax} x {kMax} x {lMax} indices); the d-spacings are too small for this cell.");

        var list1 = new List<((int H, int K, int L) P, Vector3DBase G)>();
        var list2 = new List<((int H, int K, int L) P, Vector3DBase G)>();
        for (int h = -hMax; h <= hMax; h++)
        {
            ct.ThrowIfCancellationRequested();
            for (int k = -kMax; k <= kMax; k++)
                for (int l = -lMax; l <= lMax; l++)
                {
                    if (h == 0 && k == 0 && l == 0) continue;
                    var g = CrystalGeometry.G(c, (h, k, l));
                    var len = g.Length;
                    bool in1 = len >= r1.Lo && len <= r1.Hi, in2 = len >= r2.Lo && len <= r2.Hi;
                    if (!in1 && !in2) continue;
                    if (!includeForbidden && CrystalGeometry.ExtinctionRule(c, (h, k, l)) != null) continue;
                    if (in1) list1.Add(((h, k, l), g));
                    if (in2) list2.Add(((h, k, l), g));
                }
        }

        if (list1.Count > MaxSpots || list2.Count > MaxSpots)
            throw new ArgumentException($"Too many reflections ({Math.Max(list1.Count, list2.Count)}) have d-spacings within the tolerance; the pattern cannot be indexed from two spots. Use spots with larger d-spacings or a tighter tolerance.");

        // 等価な面・方向の組の代表 (辞書式で最大の指数)
        var planeClass = new Dictionary<(int, int, int), (int, int, int)>();
        var axisClass = new Dictionary<(int, int, int), (int, int, int)>();
        (int, int, int) classOfPlane((int H, int K, int L) p)
        {
            if (planeClass.TryGetValue(p, out var key)) return key;
            var eq = CrystalGeometry.EquivalentPlanes(c, p).Select(x => (x.H, x.K, x.L)).ToArray();
            key = eq.Max();
            foreach (var e in eq) planeClass[e] = key;
            return planeClass[p] = key;
        }
        (int, int, int) classOfAxis((int U, int V, int W) u)
        {
            if (axisClass.TryGetValue(u, out var key)) return key;
            var eq = CrystalGeometry.EquivalentAxes(c, u).Select(x => (x.U, x.V, x.W)).ToArray();
            key = eq.Max();
            foreach (var e in eq) axisClass[e] = key;
            return axisClass[u] = key;
        }

        var best = new Dictionary<((int, int, int) Zone, (int, int, int) A, (int, int, int) B), Solution>();
        var terms = double.IsNaN(d3) ? 3 : 4;
        foreach (var (p1, g1) in list1)
        {
            ct.ThrowIfCancellationRequested();
            if (classOfPlane(p1) != p1) continue; // g₁ は等価な組の代表だけ (残りは対称で移る同じ解)
            var e1 = (10 / g1.Length - d1) / d1 / dTol;
            foreach (var (p2, g2) in list2)
            {
                var angle = CrystalGeometry.AngleDeg(g1, g2);
                if (Math.Abs(angle - angleDeg) > angleTol) continue;
                var zone = CrystalGeometry.Cross(p1, p2);
                if (zone == (0, 0, 0)) continue;
                var d3Calc = 10 / (g1 - g2).Length;
                if (!double.IsNaN(d3) && Math.Abs(d3Calc - d3) > dTol * d3) continue;
                var e2 = (10 / g2.Length - d2) / d2 / dTol;
                var ea = (angle - angleDeg) / angleTol;
                var e3 = double.IsNaN(d3) ? 0 : (d3Calc - d3) / d3 / dTol;
                var score = Math.Sqrt((e1 * e1 + e2 * e2 + ea * ea + e3 * e3) / terms);
                var (ca, cb) = (classOfPlane(p1), classOfPlane(p2));
                var key = (classOfAxis(zone), ca.CompareTo(cb) >= 0 ? ca : cb, ca.CompareTo(cb) >= 0 ? cb : ca);
                if (!best.TryGetValue(key, out var old) || score < old.Score)
                    best[key] = new Solution(zone, p1, p2, 10 / g1.Length, 10 / g2.Length, angle, d3Calc, score);
            }
        }
        return [.. best.Values.OrderBy(s => s.Score).ThenBy(s => Math.Abs(s.Zone.U) + Math.Abs(s.Zone.V) + Math.Abs(s.Zone.W)).Take(maxResults)];
    }
}
