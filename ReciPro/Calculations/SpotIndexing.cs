using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace ReciPro;

/// <summary>261211Cl 追加: 実測の回折図形の指数づけ (作者の選んだ機能 2)。透過波から 2 つの斑点への距離 (d に直したもの) と、透過波を頂点とするその 2 本のなす角から、
/// 晶帯軸 [uvw] と 2 つの斑点の指数を誤差の小さい順に返す。複数の結晶で探せば候補の相の順位になる。MCP の道具 index_spot_pattern とマクロの Crystal.FindZoneAxes が共に使う。
/// 核の FindZoneAxis.GetZoneAxis は結晶の面の表 (SetPlanes) を書き換え、当てはまりの点数も持たないので使わない (同じ規則: 晶帯軸 = g₁ × g₂)。
/// 同じ解の重複は、順序つきの組 (g₁, g₂) に Laue 群 (点群 + 反転) の同じ操作を掛けて移り合うものを 1 つにまとめる。
/// 261211Cl 変更 (codex 査読 r_index): 重複の鍵を「面ごとの代表」から「組の軌道」に (P1 の (100)(010) と (100)(0-10) を誤ってまとめていた)・
/// 反射の数の上限を、調べる組の数と当てはまった組の数の上限に・箱の大きさの溢れ・d3 は点数に入れず照合だけに・禁制を許しても格子心の消滅は除く・入力の有限性。旧版は 47d6e03e</summary>
internal static class SpotIndexing
{
    /// <summary>1 つの解。D1・D2・D3 (Å)・AngleDeg は計算値。D3 は 2 つの斑点を結ぶ辺 g₁ − g₂ の d。
    /// Score は d1・d2・角度の誤差を許容幅で割った値の二乗平均の平方根 (どの解も各項は許容幅の中。Score は順位づけ用)</summary>
    public readonly record struct Solution((int U, int V, int W) Zone, (int H, int K, int L) G1, (int H, int K, int L) G2,
        double D1, double D2, double AngleDeg, double D3, double Score);

    /// <summary>箱の中の指数の数の上限 (これを超える探索は大きすぎる: 小さい d と大きい格子)</summary>
    public const long MaxIndices = 4_000_000;

    /// <summary>調べる組 (g₁ の代表 × g₂) の数の上限 (1 秒程度)</summary>
    public const long MaxPairs = 300_000_000;

    /// <summary>許容幅に入った組の数の上限。超えると 2 つの斑点からは絞れない (指数の大きい斑点か、許容幅が広すぎる)</summary>
    public const int MaxMatches = 200_000;

    /// <summary>格子心の消滅則の識別子 (Symmetry.SetExtinctionFunc)。二重回折でも現れないので、禁制を許すときも除く</summary>
    static readonly HashSet<string> latticeRules = ["A", "B", "C", "I", "F", "R"];

    /// <summary>探索する。d1・d2・d3 は Å、angleDeg は度 (0 と 180 は除く: 一直線の 2 点からは晶帯軸が決まらない)。dTol は相対 (0.02 = 2 %)、angleTol は度。
    /// d3 (g₁ − g₂ の d、省略は NaN) は同じ三角形の閉じ具合の照合で、点数には入れない (d1・d2・角度から決まるので、同じ較正の誤差を 2 度数えないため)。
    /// includeForbidden = false なら空間群の消滅則で禁制の反射を除く。true でもらせん軸・映進面の消滅だけを許し、格子心の消滅は除く (二重回折で現れるのは前者だけ)。
    /// 大きすぎる探索・絞れない探索は <see cref="ArgumentException"/></summary>
    public static List<Solution> Search(Crystal c, double d1, double d2, double angleDeg, double dTol, double angleTol, double d3 = double.NaN,
        bool includeForbidden = false, int maxResults = 20, CancellationToken ct = default)
    {
        if (!(double.IsFinite(d1) && d1 > 0 && double.IsFinite(d2) && d2 > 0 && angleDeg > 0 && angleDeg < 180 && dTol > 0 && dTol < 1 && angleTol > 0 && angleTol <= 90
            && (double.IsNaN(d3) || double.IsFinite(d3) && d3 > 0) && maxResults > 0))
            throw new ArgumentException("Need finite d1, d2 > 0, 0 < angle < 180 degrees, 0 < d tolerance < 100 %, 0 < angle tolerance <= 90 degrees, d3 > 0 if given, and maxResults > 0.");

        // 逆格子ベクトルの長さ (1/nm) の範囲。g [1/nm] = 10 / d [Å]
        (double Lo, double Hi) range(double d) => (10 / (d * (1 + dTol)), 10 / (d * (1 - dTol)));
        var (r1, r2) = (range(d1), range(d2));
        var gMax = Math.Max(r1.Hi, r2.Hi);
        double hm = Math.Ceiling(gMax * c.A_Axis.Length), km = Math.Ceiling(gMax * c.B_Axis.Length), lm = Math.Ceiling(gMax * c.C_Axis.Length);
        if (!(double.IsFinite(hm) && double.IsFinite(km) && double.IsFinite(lm)) || (2 * hm + 1) * (2 * km + 1) * (2 * lm + 1) > MaxIndices) // 整数にする前に浮動小数点で判定 (溢れ)
            throw new ArgumentException($"The search box is too large (about {hm:0} x {km:0} x {lm:0} indices); the d-spacings are too small for this cell.");
        int hMax = (int)hm, kMax = (int)km, lMax = (int)lm;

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
                    var rule = CrystalGeometry.ExtinctionRule(c, (h, k, l));
                    if (rule != null && (!includeForbidden || latticeRules.Contains(rule))) continue;
                    if (in1) list1.Add(((h, k, l), g));
                    if (in2) list2.Add(((h, k, l), g));
                }
        }

        // 面の等価な組の代表 (辞書式で最大の指数)
        var planeClass = new Dictionary<(int, int, int), (int, int, int)>();
        (int, int, int) classOfPlane((int H, int K, int L) p)
        {
            if (planeClass.TryGetValue(p, out var key)) return key;
            var eq = CrystalGeometry.EquivalentPlanes(c, p).Select(x => (x.H, x.K, x.L)).ToArray();
            key = eq.Max();
            foreach (var e in eq) planeClass[e] = key;
            return planeClass[p] = key;
        }
        // 順序つきの組 (g₁, g₂) の軌道の代表。等価な面の生成は指数の符号つきの置換 (線形) なので、q = g₁ + M g₂ (M は指数の幅より大きい) に同じ操作を掛けて g₁ と g₂ に戻す
        var maxAbs = Math.Max(hMax, Math.Max(kMax, lMax));
        if (maxAbs > 20_000) throw new ArgumentException("The indices are too large to compare.");
        var M = 2 * maxAbs + 1;
        ((int, int, int), (int, int, int)) classOfPair((int H, int K, int L) a, (int H, int K, int L) b)
        {
            static (int A, int B) split(int q, int m) { var hi = (int)Math.Round((double)q / m); return (q - m * hi, hi); }
            return CrystalGeometry.EquivalentPlanes(c, (a.H + M * b.H, a.K + M * b.K, a.L + M * b.L)).Select(q =>
            {
                var (x, y, z) = (split(q.H, M), split(q.K, M), split(q.L, M));
                return ((x.A, y.A, z.A), (x.B, y.B, z.B));
            }).Max();
        }

        var reps = list1.Where(x => classOfPlane(x.P) == x.P).ToList(); // g₁ は等価な組の代表だけ (残りは対称で移る同じ解)
        if ((long)reps.Count * list2.Count > MaxPairs)
            throw new ArgumentException($"Too many spot pairs to test ({(long)reps.Count * list2.Count:N0}); two spots this far out cannot be indexed uniquely. Use spots with larger d-spacings (lower indices) or a tighter tolerance.");
        // 角度の窓を cos で先に絞る (単位ベクトルの内積だけ)
        double cosLo = Math.Cos(Math.Min(180, angleDeg + angleTol) * Math.PI / 180), cosHi = Math.Cos(Math.Max(0, angleDeg - angleTol) * Math.PI / 180);
        var unit2 = list2.Select(x => x.G / x.G.Length).ToArray();

        var best = new Dictionary<((int, int, int), (int, int, int)), Solution>();
        int matches = 0;
        long count = 0;
        foreach (var (p1, g1) in reps)
        {
            ct.ThrowIfCancellationRequested();
            var u1 = g1 / g1.Length;
            var e1 = (10 / g1.Length - d1) / d1 / dTol;
            for (int j = 0; j < list2.Count; j++)
            {
                if ((++count & 0xFFFFF) == 0) ct.ThrowIfCancellationRequested();
                var cos = u1 * unit2[j];
                if (cos < cosLo - 1e-12 || cos > cosHi + 1e-12) continue;
                var (p2, g2) = list2[j];
                var angle = CrystalGeometry.AngleDeg(g1, g2);
                if (Math.Abs(angle - angleDeg) > angleTol) continue;
                var zone = CrystalGeometry.Cross(p1, p2);
                if (zone == (0, 0, 0)) continue;
                var d3Calc = 10 / (g1 - g2).Length;
                if (!double.IsNaN(d3) && Math.Abs(d3Calc - d3) > dTol * d3) continue;
                if (++matches > MaxMatches)
                    throw new ArgumentException($"More than {MaxMatches:N0} spot pairs fit within the tolerances; two spots cannot single out a zone axis here. Use spots with larger d-spacings (lower indices), a tighter tolerance, or d3.");
                var e2 = (10 / g2.Length - d2) / d2 / dTol;
                var ea = (angle - angleDeg) / angleTol;
                var score = Math.Sqrt((e1 * e1 + e2 * e2 + ea * ea) / 3);
                var key = classOfPair(p1, p2);
                if (!best.TryGetValue(key, out var old) || score < old.Score)
                    best[key] = new Solution(zone, p1, p2, 10 / g1.Length, 10 / g2.Length, angle, d3Calc, score);
            }
        }
        ct.ThrowIfCancellationRequested();
        return [.. best.Values.OrderBy(s => s.Score).ThenBy(s => Math.Abs(s.Zone.U) + Math.Abs(s.Zone.V) + Math.Abs(s.Zone.W)).Take(maxResults)];
    }
}
