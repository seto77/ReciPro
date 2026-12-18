using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace ReciPro;

/// <summary>261217Cl 追加: 基 (CO₃ など) の幾何の規則。中心の独立席の代表位置 (Atom[0]) から、配位子の原子を周期像つきで距離の昇順に d₁ ≤ d₂ ≤ … と並べ、
/// ① d₁ ≥ Min かつ d_Count ≤ Max ② d_(Count+1) > NextMin (無ければ Max、つまりちょうど Count 個) ③ Count 個の配位子どうしの X–中心–X の角がすべて AngleMin 以上、
/// を満たす席が 1 つ以上あれば一致。距離は Å</summary>
internal sealed record GroupRule(string Name, int Center, int Ligand, int Count, double Min, double Max, double? NextMin = null, double? AngleMin = null)
{
    /// <summary>次に近い配位子が越えるべき距離 (Å)</summary>
    public double Next => NextMin ?? Max;

    /// <summary>規則の短い説明 (英語。MCP の注記に使う)。名前つきの基は小数 2 桁、自由な指定は受けた値のまま</summary>
    public string Describe(bool named = true)
    {
        var inv = CultureInfo.InvariantCulture;
        string f(double v) => named ? v.ToString("0.00", inv) : v.ToString("G", inv);
        string c = AtomStatic.AtomicName(Center), l = AtomStatic.AtomicName(Ligand);
        var sb = new StringBuilder($"exactly {Count} {l} within {f(Max)} Å of {c}");
        if (Min > 0) sb.Append($", none closer than {f(Min)} Å");
        if (Next > Max) sb.Append($", no further {l} within {f(Next)} Å");
        if (AngleMin is { } a) sb.Append($", every {l}–{c}–{l} angle ≥ {a.ToString("0", inv)}°");
        return sb.ToString();
    }
}

/// <summary>261217Cl 追加: ケイ酸塩の分類 (Si を含む四面体の網の成分の形)。並びは表示の優先順 (主分類は現れたものの最後)。物理的な縮合度の厳密な順ではない</summary>
internal enum SilicateClass { Nesosilicate, Sorosilicate, Cyclosilicate, Inosilicate, Phyllosilicate, Tectosilicate }

/// <summary>261217Cl 追加: 網のつながりの警告 (codex2 a4 §4。分類や橋の数を変えず、疑わしい接続に印を付ける)</summary>
[Flags]
internal enum NetworkWarning
{
    None = 0,
    /// <summary>対象を含む成分に、網の元素の占有率の和が 0.5 未満の点がある (緑柱石の Be の席の 1 % の Al など)</summary>
    MinorityNetworkSite = 1,
    /// <summary>占有率 1 未満の O が橋になっている</summary>
    PartialBridgeOxygen = 2,
    /// <summary>同じ (T, 並進) の対が 2 個以上の O を共有する (多面体の稜の共有)</summary>
    SharedPolyhedronEdge = 4,
    /// <summary>1 個の O を 3 個以上の (T, 並進) が共有する</summary>
    OxygenSharedByThreeOrMoreCenters = 8,
    /// <summary>T が 2 点だけの有限の閉路 (稜の共有。普通の環ではない)</summary>
    TwoCenterRing = 16,
    /// <summary>T が 3 点以上の有限の閉路で、単純な環でない (複環。正当な場合もある)</summary>
    ComplexRing = 32,
}

/// <summary>261217Cl 追加: 1 つの結晶の判定の結果。
/// Sites = 一致した中心の独立席の数 (単位胞の中の基の数ではない)、Labels = その席のラベル、
/// MinDistance・MaxDistance = 一致した席の d₁ の最小と d_Count の最大 (Å)、
/// PartialSites = 部分占有の中心か配位子を含む一致席の数 (個々の元素の占有率で見る)、
/// 以下はつながりを調べたとき (Connected) だけ:
/// BridgeCounts = 一致した席の橋の数 (Qⁿ の n) の集合 (ビット n)、IsolatedSites・LinkedSites = 橋が 0 の席・1 以上の席の数、
/// Warnings = 網の警告、UnmatchedSilicon = SiO4 に一致しなかった Si の独立席の数 (SiO4 だけ)、
/// Silicate = ケイ酸塩の主分類 (SiO4 だけ)、Units = Si を含む成分の分類すべて、PartialLinkedSites = 連結した席のうち部分占有の中心か配位子を含む席の数</summary>
internal readonly record struct GroupMatch(int Sites, string[] Labels, double MinDistance, double MaxDistance, int PartialSites,
    bool Connected = false, ulong BridgeCounts = 0, int IsolatedSites = 0, int LinkedSites = 0, NetworkWarning Warnings = NetworkWarning.None,
    int UnmatchedSilicon = 0, SilicateClass? Silicate = null, SilicateClass[] Units = null, int PartialLinkedSites = 0)
{
    public bool PartialOnly => PartialSites == Sites;

    /// <summary>橋の数の集合 (昇順)</summary>
    public int[] Bridges
    {
        get
        {
            var b = BridgeCounts;
            return [.. Enumerable.Range(0, 64).Where(n => (b >> n & 1) != 0)];
        }
    }
}

/// <summary>261217Cl 追加: 結晶の検索の計算 (元素の集合・基の幾何の判定・つながり・ケイ酸塩の分類)。MCP の道具 search_crystals が使う (マクロの入口は次の版)。
/// 元素の集合は原子番号のビット (1〜118) の UInt128</summary>
internal static class CrystalSearch
{
    /// <summary>同じ位置とみなす距離 (Å。実空間のユークリッド距離)</summary>
    const double SamePosition = 1e-6;

    /// <summary>1 つの位置について調べる周期像の数の上限 (異常に小さい格子の守り)</summary>
    const double MaxImages = 100_000;

    /// <summary>部分占有とみなす占有率の上限 (同じ位置の同じ元素の占有率は足してから比べる。丸めの誤差だけを許す)</summary>
    const double FullOccupancy = 1 - 1e-6;

    /// <summary>名前つきの基 (値は AMCSD の距離の分布から codex2 と決めた。.project-guidance/reports/codex2_261217_mcp_search/a2.md)</summary>
    public static readonly GroupRule[] Named =
    [
        new("CO3", 6, 8, 3, 1.00, 1.45, 1.45, 90),
        new("NO3", 7, 8, 3, 1.00, 1.40, 1.40, 90),
        new("BO3", 5, 8, 3, 1.20, 1.60, 2.20, 95), // 4 本目が 1.80〜2.20 Å の B は BO3 にも BO4 にもしない (保留帯。同じ席が両方に一致しない)
        new("BO4", 5, 8, 4, 1.20, 1.80, 2.00, 90),
        new("SiO4", 14, 8, 4, 1.35, 1.80, 1.95, 90), // 5 本目でスティショバイト・ブリッジマナイト・ザイフェルト石 (SiO6) を除く
        new("GeO4", 32, 8, 4, 1.50, 1.95, 2.15, 90),
        new("PO4", 15, 8, 4, 1.30, 1.75, 1.85, 90),
        new("AsO4", 33, 8, 4, 1.45, 1.85, 2.00, 90),
        new("VO4", 23, 8, 4, 1.40, 1.95, 2.45, 92), // 5 本目で VO5・VO6 を除く
        new("SO4", 16, 8, 4, 1.25, 1.70, 1.80, 92),
        new("SeO4", 34, 8, 4, 1.45, 1.75, 2.00, 90),
        new("CrO4", 24, 8, 4, 1.40, 1.90, 2.40, 95),
        new("MoO4", 42, 8, 4, 1.55, 1.90, 2.35, 90),
        new("WO4", 74, 8, 4, 1.55, 1.90, 2.30, 95),
    ];

    /// <summary>4 配位の Al (ケイ酸塩の網の点に入れる。長石・沸石・雲母の四面体の Al)。値は codex2 が AMCSD の Al 11,841 席の分布から決めた (a4 §1。
    /// d₄ だけでは 4 配位と高配位が重なるので、5 本目 2.25 Å と角度 92° で分ける)</summary>
    public static readonly GroupRule TetrahedralAl = new("AlO4", 13, 8, 4, 1.40, 1.90, 2.25, 92);

    /// <summary>少数の網の元素とみなす占有率の和 (これ未満の点を含む成分に警告。足切りはしない)</summary>
    const double MinorityOccupancy = 0.5;

    public static GroupRule FindNamed(string name)
    {
        var key = name.Normalize(NormalizationForm.FormKC).Replace(" ", "").ToUpperInvariant();
        return Named.FirstOrDefault(r => r.Name.ToUpperInvariant() == key);
    }

    /// <summary>基の網の点になる規則 (橋を数える相手)。ケイ酸塩は 4 配位の Al も (siliconOnly なら Si だけ)、ホウ酸塩は BO3 と BO4 を互いに。ほかは同じ基だけ</summary>
    static GroupRule[] NetworkRules(GroupRule r, bool siliconOnly) => r.Name switch
    {
        "SiO4" => siliconOnly ? [r] : [r, TetrahedralAl],
        "BO3" or "BO4" => [.. Named.Where(x => x.Name is "BO3" or "BO4")],
        _ => [r],
    };

    #region 元素の集合
    public static UInt128 Bit(int z) => z is >= 1 and <= 127 ? UInt128.One << z : UInt128.Zero;

    /// <summary>元素記号 (大文字小文字を問わない。D は H) → 原子番号 (1〜103。核の表の範囲)。知らない記号は 0</summary>
    public static int ElementNumber(string symbol)
    {
        var s = symbol?.Trim() ?? "";
        if (s.Equals("D", StringComparison.OrdinalIgnoreCase)) return 1;
        return s.Length is >= 1 and <= 3 ? AtomStatic.AtomicNumber(s, caseSensitive: false) : 0;
    }

    static readonly Regex rxFormulaToken = new(@"([A-Z][a-z]?)(\d*\.?\d*)", RegexOptions.Compiled);
    static readonly Regex rxFormulaSuffix = new(@"\*[\d/.]+$", RegexOptions.Compiled);

    /// <summary>化学式 ("Ca Mg C2 O6"、"Mg7.2 Fe0.8 Si4 O16") の元素の集合。係数 0 の元素 ("Si0") は含めない。末尾の "*9/3" (AMCSD の一部の記録) は無視する。
    /// 化学式として読めないか、知らない元素記号があれば null (空集合とは区別する)</summary>
    public static UInt128? FormulaElements(string formula)
    {
        if (string.IsNullOrWhiteSpace(formula)) return null;
        var s = rxFormulaSuffix.Replace(formula.Normalize(NormalizationForm.FormKC).Replace(" ", ""), "");
        var m = rxFormulaToken.Matches(s);
        if (m.Count == 0 || m.Sum(x => x.Length) != s.Length) return null;
        var set = UInt128.Zero;
        foreach (Match x in m)
        {
            var n = 1.0;
            if (x.Groups[2].Value.Length > 0 && !double.TryParse(x.Groups[2].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out n)) return null;
            var z = ElementNumber(x.Groups[1].Value);
            if (z == 0) return null;
            if (n > 0) set |= Bit(z);
        }
        return set;
    }

    /// <summary>原子の一覧の元素の集合 (AtomNo 255 = D は H)</summary>
    public static UInt128 AtomElements(Crystal2 c)
    {
        var set = UInt128.Zero;
        foreach (var a in c.atoms ?? [])
            set |= Bit(a.AtomNo == 255 ? 1 : a.AtomNo);
        return set;
    }
    #endregion

    #region 格子と周期像
    /// <summary>実格子の軸 (Å) と逆格子の軸の長さ (1/Å)</summary>
    sealed class Cell
    {
        public double Ax, Ay, Az, Bx, By, Bz, Cx, Cy, Cz, Ia, Ib, Ic;

        public static Cell Of(Crystal c)
        {
            if (c?.A_Axis == null || c.B_Axis == null || c.C_Axis == null || c.A_Star == null || c.B_Star == null || c.C_Star == null) return null;
            var g = new Cell
            {
                Ax = c.A_Axis.X * 10, Ay = c.A_Axis.Y * 10, Az = c.A_Axis.Z * 10,
                Bx = c.B_Axis.X * 10, By = c.B_Axis.Y * 10, Bz = c.B_Axis.Z * 10,
                Cx = c.C_Axis.X * 10, Cy = c.C_Axis.Y * 10, Cz = c.C_Axis.Z * 10,
                Ia = c.A_Star.Length / 10, Ib = c.B_Star.Length / 10, Ic = c.C_Star.Length / 10,
            };
            var ok = double.IsFinite(g.Ax + g.Ay + g.Az + g.Bx + g.By + g.Bz + g.Cx + g.Cy + g.Cz + g.Ia + g.Ib + g.Ic) && g.Ia > 0 && g.Ib > 0 && g.Ic > 0;
            return ok ? g : null;
        }

        public (double X, double Y, double Z) Cart(double u, double v, double w) =>
            (u * Ax + v * Bx + w * Cx, u * Ay + v * By + w * Cy, u * Az + v * Bz + w * Cz);

        /// <summary>分率座標の差 (fx, fy, fz) に整数の並進 n を足した像のうち、reach (Å) 以内のものを list に足す。
        /// 並進の範囲は |fᵢ + nᵢ| ≤ reach·|aᵢ*| (浮動小数点の誤差の分だけ外へ広げる)。像が多すぎれば false</summary>
        public bool Images(double fx, double fy, double fz, double reach, List<Image> list, int index = 0)
        {
            if (!double.IsFinite(fx + fy + fz) || !double.IsFinite(reach) || reach < 0) return false;
            double ra = reach * Ia + 1e-9, rb = reach * Ib + 1e-9, rc = reach * Ic + 1e-9;
            if ((2 * ra + 2) * (2 * rb + 2) * (2 * rc + 2) > MaxImages) return false;
            int x0 = (int)Math.Ceiling(-ra - fx), x1 = (int)Math.Floor(ra - fx);
            int y0 = (int)Math.Ceiling(-rb - fy), y1 = (int)Math.Floor(rb - fy);
            int z0 = (int)Math.Ceiling(-rc - fz), z1 = (int)Math.Floor(rc - fz);
            for (int nx = x0; nx <= x1; nx++)
                for (int ny = y0; ny <= y1; ny++)
                    for (int nz = z0; nz <= z1; nz++)
                    {
                        var (X, Y, Z) = Cart(fx + nx, fy + ny, fz + nz);
                        var d = Math.Sqrt(X * X + Y * Y + Z * Z);
                        if (d <= reach) list.Add(new Image(index, nx, ny, nz, d, X, Y, Z));
                    }
            return true;
        }
    }

    /// <summary>位置 index の、並進 (NX, NY, NZ) の像。D・X・Y・Z は基準の点からの距離と差のベクトル (Å)</summary>
    readonly record struct Image(int Index, int NX, int NY, int NZ, double D, double X, double Y, double Z);

    /// <summary>単位胞の中の 1 つの位置 (分率座標は [0, 1) に寄せる)。同じ位置の同じ元素は 1 つにまとめ、占有率を足す</summary>
    readonly record struct Site(double X, double Y, double Z, double Occ);

    /// <summary>元素 z の、占有率 &gt; 0 の原子の単位胞の中の位置 (同じ位置は 1 つに)。位置が壊れていれば null</summary>
    static List<Site> Positions(Crystal c, Cell cell, int z)
    {
        var list = new List<Site>();
        foreach (var a in c.Atoms)
        {
            if (a.AtomicNumber != z || !(a.Occ > 0)) continue;
            foreach (var p in a.Atom)
            {
                if (!double.IsFinite(p.X + p.Y + p.Z)) return null;
                double x = p.X - Math.Floor(p.X), y = p.Y - Math.Floor(p.Y), w = p.Z - Math.Floor(p.Z);
                var k = list.FindIndex(s =>
                {
                    double dx = x - s.X, dy = y - s.Y, dz = w - s.Z;
                    var (X, Y, Z) = cell.Cart(dx - Math.Round(dx), dy - Math.Round(dy), dz - Math.Round(dz));
                    return X * X + Y * Y + Z * Z <= SamePosition * SamePosition;
                });
                if (k < 0) list.Add(new Site(x, y, w, a.Occ));
                else list[k] = list[k] with { Occ = list[k].Occ + a.Occ };
            }
        }
        return list;
    }

    /// <summary>点 (x, y, z) の周りの配位子の位置の像を、reach 以内で距離の昇順に (同じ位置 = 点そのものは除く)。像が多すぎれば null</summary>
    static List<Image> Around(Cell cell, List<Site> ligands, double x, double y, double z, double reach)
    {
        var near = new List<Image>();
        for (int i = 0; i < ligands.Count; i++)
            if (!cell.Images(ligands[i].X - x, ligands[i].Y - y, ligands[i].Z - z, reach, near, i)) return null;
        near.RemoveAll(m => m.D <= SamePosition);
        near.Sort((a, b) => a.D.CompareTo(b.D));
        return near;
    }

    /// <summary>規則の距離と角度の条件 (①〜③)</summary>
    static bool Fits(List<Image> near, GroupRule r)
    {
        var n = r.Count;
        if (near.Count < n || near[0].D < r.Min || near[n - 1].D > r.Max) return false;
        if (near.Count > n && near[n].D <= r.Next) return false;
        if (r.AngleMin is not { } am) return true;
        var cosMax = am == 90 ? 0 : Math.Cos(am * Math.PI / 180);
        for (int i = 0; i < n; i++)
            for (int j = i + 1; j < n; j++)
                if ((near[i].X * near[j].X + near[i].Y * near[j].Y + near[i].Z * near[j].Z) / (near[i].D * near[j].D) > cosMax + 1e-12) return false;
        return true;
    }
    #endregion

    #region 基の判定
    /// <summary>規則に一致する独立席と、その配位子 (距離の昇順の先頭 Count 個)。null は判定できなかった</summary>
    static List<(Atoms Site, List<Image> Ligands)> MatchSites(Crystal c, Cell cell, List<Site> ligands, GroupRule r)
    {
        var hits = new List<(Atoms, List<Image>)>();
        foreach (var s in c.Atoms)
        {
            if (s.AtomicNumber != r.Center || !(s.Occ > 0) || s.Atom.Length == 0) continue;
            var p = s.Atom[0]; // 代表位置は Atom[0] に固定 (codex2 a2 §5.2: 分裂位置のある Offretite の Si1 は、代表位置で合否が変わる)
            if (!double.IsFinite(p.X + p.Y + p.Z)) return null;
            // 単位胞の中へ寄せる (巨大な座標で並進の整数の範囲が折り返さないように。codex2 a5 §3)
            if (Around(cell, ligands, p.X - Math.Floor(p.X), p.Y - Math.Floor(p.Y), p.Z - Math.Floor(p.Z), Math.Max(r.Max, r.Next)) is not { } near) return null;
            if (Fits(near, r)) hits.Add((s, near.Take(r.Count).ToList()));
        }
        return hits;
    }

    /// <summary>結晶を規則で判定する。Assessed = false は判定できなかった (格子・座標が壊れている・周期像が多すぎる)。
    /// 配位子は周期像つきで集め、同じ位置 (1e-6 Å 以内) の配位子は 1 つにまとめ (占有率は足す)、中心と同じ位置のものは除く。占有率 0 の原子は使わない。
    /// connect = true (名前つきの基) なら、つながり (橋の数・警告) も調べ、SiO4 ならケイ酸塩の分類もする。siliconOnly = true なら SiO4 の網に 4 配位の Al を入れない</summary>
    public static (bool Assessed, GroupMatch? Match) Evaluate(Crystal c, GroupRule r, bool connect = false, bool siliconOnly = false)
    {
        if (c?.Atoms == null || Cell.Of(c) is not { } cell) return (false, null);
        // 中心・配位子・網の元素の原子に、null・非有限の占有率・正の占有率なのに位置が無い・壊れた位置があれば判定しない (codex2 a5 §4)
        var used = new HashSet<int> { r.Center, r.Ligand };
        if (connect) foreach (var nr in NetworkRules(r, siliconOnly)) used.Add(nr.Center);
        foreach (var a in c.Atoms)
        {
            if (a == null) return (false, null);
            if (!used.Contains(a.AtomicNumber)) continue;
            if (!double.IsFinite(a.Occ)) return (false, null);
            if (a.Occ > 0 && (a.Atom is not { Length: > 0 } || a.Atom.Any(p => p == null || !double.IsFinite(p.X + p.Y + p.Z)))) return (false, null);
        }
        if (Positions(c, cell, r.Ligand) is not { } ligands) return (false, null);
        if (MatchSites(c, cell, ligands, r) is not { } hits) return (false, null);
        if (hits.Count == 0) return (true, null);

        int partial = 0;
        double dMin = double.PositiveInfinity, dMax = 0;
        foreach (var (s, ligs) in hits)
        {
            dMin = Math.Min(dMin, ligs[0].D);
            dMax = Math.Max(dMax, ligs[^1].D);
            if (s.Occ < FullOccupancy || ligs.Any(l => ligands[l.Index].Occ < FullOccupancy)) partial++;
        }
        var m = new GroupMatch(hits.Count, [.. hits.Select(h => h.Site.Label)], dMin, dMax, partial);
        if (!connect) return (true, m);
        return Connect(c, cell, ligands, r, hits, siliconOnly, m) is { } n ? (true, n) : (false, null);
    }
    #endregion

    #region つながりとケイ酸塩の分類
    /// <summary>網の点 (T) と配位子 (O) の二部グラフで、橋の数・警告・成分の形を調べる (codex2 a4 の定義。検証は .project-guidance/reports/codex2_261217_mcp_search/linkage/)。
    /// ① 網の点 = 網の規則に一致した席のすべての位置。同じ位置 (1e-6 Å) の点は 1 つにし (同じ位置の Si と Al も)、占有率は足す。足切りはしない。
    /// ② T–O の接触 = 各席の位置から、その席の規則の max 以内の O (O の並進つき)。片方の max を両側に使わない。
    /// ③ O を原点にして (T, 並進) が 2 個以上なら橋。3 個以上でも 1 個の O。Q は対象の席の代表位置で数える。
    /// ④ 対象の席を含む成分ごとに、全域木で各頂点に並進を割り当て、再訪の差の整数ベクトルの階数を求める。階数 1・2・3 = イノ・フィロ・テクト、
    /// 0 なら T が 1 点 = ネソ、二部グラフの辺の数 ≥ 頂点の数 (閉路) = サイクロ、それ以外 = ソロ。null は判定できなかった</summary>
    static GroupMatch? Connect(Crystal c, Cell cell, List<Site> oxygens, GroupRule r, List<(Atoms Site, List<Image> Ligands)> hits, bool siliconOnly, GroupMatch m)
    {
        // ① 網の点
        var pos = new List<(double X, double Y, double Z)>();
        var occ = new List<double>();
        var entries = new List<(int T, double Max, int Hit)>(); // Hit = 対象の一致席の番号 (その席の代表位置のときだけ。ほかは -1)
        var targets = new List<int>();
        foreach (var nr in NetworkRules(r, siliconOnly))
        {
            var nh = nr == r ? hits : MatchSites(c, cell, oxygens, nr);
            if (nh == null) return null;
            for (int h = 0; h < nh.Count; h++)
            {
                var s = nh[h].Site;
                for (int i = 0; i < s.Atom.Length; i++)
                {
                    var p = s.Atom[i];
                    if (!double.IsFinite(p.X + p.Y + p.Z)) return null;
                    double x = p.X - Math.Floor(p.X), y = p.Y - Math.Floor(p.Y), w = p.Z - Math.Floor(p.Z);
                    var t = pos.FindIndex(q =>
                    {
                        double dx = x - q.X, dy = y - q.Y, dz = w - q.Z;
                        var (X, Y, Z) = cell.Cart(dx - Math.Round(dx), dy - Math.Round(dy), dz - Math.Round(dz));
                        return X * X + Y * Y + Z * Z <= SamePosition * SamePosition;
                    });
                    if (t < 0) { t = pos.Count; pos.Add((x, y, w)); occ.Add(0); }
                    occ[t] += s.Occ;
                    entries.Add((t, nr.Max, nr == r && i == 0 ? h : -1));
                    if (nr == r) targets.Add(t);
                }
            }
        }

        // ② T–O の接触。to[t] = (O, O の並進)、ot[o] = (T, T の並進)。同じ接触は 1 回
        var reach = new double[pos.Count];
        foreach (var e in entries) reach[e.T] = Math.Max(reach[e.T], e.Max);
        var near = new List<Image>[pos.Count];
        var to = new HashSet<(int O, int X, int Y, int Z)>[pos.Count];
        var ot = new HashSet<(int T, int X, int Y, int Z)>[oxygens.Count];
        for (int t = 0; t < pos.Count; t++)
        {
            near[t] = [];
            to[t] = [];
            for (int o = 0; o < oxygens.Count; o++)
                if (!cell.Images(oxygens[o].X - pos[t].X, oxygens[o].Y - pos[t].Y, oxygens[o].Z - pos[t].Z, reach[t], near[t], o)) return null;
        }
        var own = new List<(int O, int X, int Y, int Z)>[hits.Count];
        foreach (var (t, max, hit) in entries)
        {
            var list = hit >= 0 ? own[hit] = [] : null;
            foreach (var im in near[t])
            {
                if (im.D <= SamePosition || im.D > max) continue;
                to[t].Add((im.Index, im.NX, im.NY, im.NZ));
                (ot[im.Index] ??= []).Add((t, -im.NX, -im.NY, -im.NZ));
                list?.Add((im.Index, im.NX, im.NY, im.NZ));
            }
        }
        int Degree(int o) => ot[o]?.Count ?? 0;

        // ③ 橋の数
        ulong counts = 0;
        int isolated = 0, linked = 0, partialLinked = 0;
        for (int h = 0; h < own.Length; h++)
        {
            // 代表位置から数え直した配位子の数が規則と違えば判定しない (同じ位置にまとめた点の微小なずれなど。異常な結果を隠さない)
            if (own[h] is not { } list || list.Count != r.Count) return null;
            var q = list.Count(k => Degree(k.O) > 1);
            counts |= 1UL << q; // q ≤ Count ≤ 4 (名前つきの基)
            if (q == 0) isolated++;
            else
            {
                linked++;
                var (site, ligs) = hits[h];
                if (site.Occ < FullOccupancy || ligs.Any(l => oxygens[l.Index].Occ < FullOccupancy)) partialLinked++;
            }
        }

        // 警告 (網全体)
        var warn = NetworkWarning.None;
        for (int o = 0; o < oxygens.Count; o++)
        {
            if (Degree(o) > 2) warn |= NetworkWarning.OxygenSharedByThreeOrMoreCenters;
            if (Degree(o) > 1 && oxygens[o].Occ < FullOccupancy) warn |= NetworkWarning.PartialBridgeOxygen;
        }
        var pairs = new HashSet<(int, int, int, int)>();
        for (int t = 0; t < pos.Count && (warn & NetworkWarning.SharedPolyhedronEdge) == 0; t++)
        {
            pairs.Clear();
            foreach (var (o, x, y, z) in to[t])
                foreach (var (v, a, b, d) in ot[o])
                {
                    if (v == t && x + a == 0 && y + b == 0 && z + d == 0) continue;
                    if (!pairs.Add((v, x + a, y + b, z + d))) { warn |= NetworkWarning.SharedPolyhedronEdge; break; }
                }
        }

        // ④ 対象を含む成分の形
        var offT = new (int X, int Y, int Z)?[pos.Count];
        var offO = new (int X, int Y, int Z)?[oxygens.Count];
        var units = new SortedSet<SilicateClass>();
        var stack = new Stack<(bool T, int I)>();
        var diffs = new HashSet<(long X, long Y, long Z)>();
        foreach (var start in targets)
        {
            if (offT[start] != null) continue;
            offT[start] = (0, 0, 0);
            stack.Push((true, start));
            diffs.Clear();
            int nt = 0, nodes = 0, edges = 0;
            var simple = true; // どの T も橋を 2 個だけ持つ (単純な環の条件)
            while (stack.Count > 0)
            {
                var (isT, i) = stack.Pop();
                nodes++;
                if (isT)
                {
                    nt++;
                    edges += to[i].Count;
                    if (occ[i] < MinorityOccupancy) warn |= NetworkWarning.MinorityNetworkSite;
                    if (to[i].Count(k => Degree(k.O) > 1) != 2) simple = false;
                    var b = offT[i].Value;
                    foreach (var (o, x, y, z) in to[i])
                    {
                        (int X, int Y, int Z) want = (b.X + x, b.Y + y, b.Z + z);
                        if (offO[o] is not { } have) { offO[o] = want; stack.Push((false, o)); }
                        else if (have != want) diffs.Add((want.X - have.X, want.Y - have.Y, want.Z - have.Z));
                    }
                }
                else
                {
                    var b = offO[i].Value;
                    foreach (var (t, x, y, z) in ot[i])
                    {
                        (int X, int Y, int Z) want = (b.X + x, b.Y + y, b.Z + z);
                        if (offT[t] is not { } have) { offT[t] = want; stack.Push((true, t)); }
                        else if (have != want) diffs.Add((want.X - have.X, want.Y - have.Y, want.Z - have.Z));
                    }
                }
            }
            var rank = Rank(diffs);
            var cls = rank > 0 ? (SilicateClass)(rank + 2)
                : nt == 1 ? SilicateClass.Nesosilicate
                : edges < nodes ? SilicateClass.Sorosilicate : SilicateClass.Cyclosilicate;
            if (cls == SilicateClass.Cyclosilicate)
            {
                if (nt < 3) warn |= NetworkWarning.TwoCenterRing;
                else if (edges != nodes || !simple) warn |= NetworkWarning.ComplexRing;
            }
            units.Add(cls);
        }

        var silicate = r.Name == "SiO4";
        return m with
        {
            Connected = true,
            BridgeCounts = counts,
            IsolatedSites = isolated,
            LinkedSites = linked,
            Warnings = warn,
            UnmatchedSilicon = silicate ? c.Atoms.Count(a => a.AtomicNumber == 14 && a.Occ > 0) - hits.Count : 0, // 位置の無い正の占有率の Si は入口で判定しないことにした
            Silicate = silicate ? units.Max : null,
            Units = silicate ? [.. units] : null,
            PartialLinkedSites = partialLinked,
        };
    }

    /// <summary>整数ベクトルの集合の階数 (0〜3)。外積と内積だけで求める (誤差の許容が要らない)</summary>
    static int Rank(HashSet<(long X, long Y, long Z)> vs)
    {
        if (vs.Count == 0) return 0;
        var u = vs.First();
        foreach (var v in vs)
        {
            (long X, long Y, long Z) w = (u.Y * v.Z - u.Z * v.Y, u.Z * v.X - u.X * v.Z, u.X * v.Y - u.Y * v.X);
            if (w == (0, 0, 0)) continue;
            return vs.Any(t => w.X * t.X + w.Y * t.Y + w.Z * t.Z != 0) ? 3 : 2;
        }
        return 1;
    }
    #endregion

    #region 格子定数と d 値 (261217Cl 追加)
    /// <summary>格子定数の条件。null の項目は問わない。長さ Å・角度 度・体積 Å³。LengthTolerance は比 (0.01 = 1 %、体積はその 3 倍の比)、AngleTolerance は度。
    /// AnyOrder = true なら、軸の順 (a・b・c とその対角) の入れ替えと、軸の向きの反転も許す (同じ格子の別の設定)。
    /// 261218Cl 変更 (codex2 の指摘): 軸を 1 本反転すると、その軸を挟む 2 つの角が一緒に 180° − θ になる。許す補角の組は「なし・(β,γ)・(α,γ)・(α,β)」の 4 通りだけ
    /// (以前は 3 つの角それぞれに独立に補角を許していて、体積の違う別の格子 (例: α だけ補角) も当てていた)</summary>
    internal sealed record CellQuery(double? A, double? B, double? C, double? Alpha, double? Beta, double? Gamma, double? Volume,
        double LengthTolerance, double AngleTolerance, bool AnyOrder);

    /// <summary>格子の体積 (Å³)</summary>
    public static double Volume((double A, double B, double C, double Alpha, double Beta, double Gamma) c)
    {
        double ca = Math.Cos(c.Alpha * Math.PI / 180), cb = Math.Cos(c.Beta * Math.PI / 180), cg = Math.Cos(c.Gamma * Math.PI / 180);
        return c.A * c.B * c.C * Math.Sqrt(Math.Max(0, 1 - ca * ca - cb * cb - cg * cg + 2 * ca * cb * cg));
    }

    static readonly int[][] AxisOrders = [[0, 1, 2], [0, 2, 1], [1, 0, 2], [1, 2, 0], [2, 0, 1], [2, 1, 0]];

    /// <summary>261218Cl 追加: 軸の反転で補角になる角 (α・β・γ の順)。反転なし、a・b・c のどれか 1 本 (2 本・3 本の反転はこのどれかと同じ)</summary>
    static readonly bool[][] AngleFlips = [[false, false, false], [false, true, true], [true, false, true], [true, true, false]];

    /// <summary>登録の格子定数 cell (Å・度) が条件 q に合うか (境界は相対 1e-9 の余裕で含む)</summary>
    public static bool CellMatches(CellQuery q, (double A, double B, double C, double Alpha, double Beta, double Gamma) cell)
    {
        if (q.Volume is { } v && Math.Abs(Volume(cell) - v) > (3 * q.LengthTolerance + 1e-9) * v) return false;
        double[] l = [cell.A, cell.B, cell.C], g = [cell.Alpha, cell.Beta, cell.Gamma];
        double?[] ql = [q.A, q.B, q.C], qg = [q.Alpha, q.Beta, q.Gamma];
        // foreach (var o in q.AnyOrder ? AxisOrders : AxisOrders[..1]) // 261218Cl 変更前 (角ごとに独立に補角を許していた)
        // {
        //     var ok = true;
        //     for (int i = 0; i < 3 && ok; i++)
        //     {
        //         if (ql[i] is { } x && Math.Abs(l[o[i]] - x) > (q.LengthTolerance + 1e-9) * x) ok = false;
        //         if (qg[i] is { } y && Math.Abs(g[o[i]] - y) > q.AngleTolerance + 1e-9 && !(q.AnyOrder && Math.Abs(180 - g[o[i]] - y) <= q.AngleTolerance + 1e-9)) ok = false;
        //     }
        //     if (ok) return true;
        // }
        // return false;
        // 261218Cl 変更: 軸の並べ替え (6 通り) と、許される補角の組 (4 通り) の組み合わせ。並べ替えた後の角 i は、元の軸 o[i] に向かい合う角
        foreach (var o in q.AnyOrder ? AxisOrders : AxisOrders[..1])
            foreach (var f in q.AnyOrder ? AngleFlips : AngleFlips[..1])
            {
                var ok = true;
                for (int i = 0; i < 3 && ok; i++)
                {
                    if (ql[i] is { } x && Math.Abs(l[o[i]] - x) > (q.LengthTolerance + 1e-9) * x) ok = false;
                    if (qg[i] is { } y && Math.Abs((f[i] ? 180 - g[o[i]] : g[o[i]]) - y) > q.AngleTolerance + 1e-9) ok = false;
                }
                if (ok) return true;
            }
        return false;
    }

    /// <summary>各 d (Å) に、相対 tolerance 以内の線 (Å) があるか。すべてにあれば、各 d に最も近い線と、相対のずれの絶対値の平均を返す。1 つでも無ければ null</summary>
    public static (double[] Lines, double MeanDeviation)? MatchLines(double[] query, IReadOnlyList<double> lines, double tolerance)
    {
        if (lines == null || lines.Count == 0) return null;
        var best = new double[query.Length];
        var sum = 0.0;
        for (int i = 0; i < query.Length; i++)
        {
            double d = query[i], dev = double.PositiveInfinity;
            foreach (var x in lines)
                if (Math.Abs(x - d) / d is var r && r < dev) { dev = r; best[i] = x; }
            if (dev > tolerance + 1e-9) return null;
            sum += dev;
        }
        return (best, sum / query.Length);
    }
    #endregion

    /// <summary>空間群の番号から晶系 (英語の小文字)</summary>
    public static string CrystalSystem(int spaceGroup) => spaceGroup switch
    {
        <= 0 => "unknown",
        <= 2 => "triclinic",
        <= 15 => "monoclinic",
        <= 74 => "orthorhombic",
        <= 142 => "tetragonal",
        <= 167 => "trigonal",
        <= 194 => "hexagonal",
        <= 230 => "cubic",
        _ => "unknown",
    };

    public static string Name(SilicateClass c) => c.ToString().ToLowerInvariant();
}
