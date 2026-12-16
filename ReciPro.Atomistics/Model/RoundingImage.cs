using System.Runtime.CompilerServices;

namespace ReciPro.Atomistics.Model;

/// <summary>261216Cl 追加 (M1e): カットオフのある力場と近接リスト (M2) が共有する周期像の求め方 (M1d で LJ の中に書いた式をここへ移し、丸めの保証を足した。codex2 I4-P P08・P09、I5-D・I5-P)。
/// 像の番号は分率の差の成分ごとの丸め n = round(ŝ) (ŝ = B·Δr、B は計算した H⁻¹)、変位は元の直交座標の差から格子並進 H·n を引いて作る。軸に沿うセルは直交座標の成分ごとに同じことをする。
/// 分率から作り直さず生の差から整数の H·n を引くので、格子ベクトルちょうどずれた重なりは厳密に 0 になり、n = 0 なら差がそのまま残る (軸に沿う向きの r_c ちょうどは厳密に r_c)。
///
/// 正しい理由: 半径 R の内側の像 m は、2R &lt; min h なら高々 1 つで、各成分 |sₖ − mₖ| ≤ R/hₖ (s は真の分率差。H⁻¹ の第 k 行の長さが 1/hₖ)。
/// ŝ の誤差 e が |eₖ| &lt; ½ − R/hₖ なら round(ŝₖ) = mₖ。誤差の上限は、セルの逆行列の残差 ρ (<see cref="Cell.InverseResidual"/>) と真の分率差の大きさ S から
/// ‖e‖∞ ≤ η·S、η = 2ρ (E = B·H − I とおくと、実数の演算で B·Δr − s = (B·H − I)s = E·s なので ‖B·Δr − s‖∞ ≤ ρ·S。座標の差と 3 項の内積の丸め γ₄·‖|B||H|‖∞·S は
/// ρ の余裕 16u(1 + ‖|B||H|‖∞) に含まれる。codex2 I6-D・I6-P の簡単な証明)。
/// S は原子の分率座標の計算値の最大 a から 2a/(1 − η) で抑える (折り返した座標なら S ≤ 2 ほど)。
///
/// 評価ごとに次の 3 つに分ける (作るときに決める):
/// ① 幅: 距離の丸め Δ = 64u·L·S (L は最長の軸) を見込み、2(R(1 + 10⁻¹²) + Δ) &lt; h_safe (真の幅の下限 <see cref="Cell.SafeMinHeightA"/>) でなければ ArgumentException。
///   10⁻¹² は計算した r² と R² の比較の丸めの帯を覆う余裕 (近接リストの作り直しの余裕とは別の定数。I5-D)。
/// ② 速い道: (R(1 + 10⁻¹²) + Δ)/h_safe + η·S &lt; ½ なら丸めだけで正しい (既定の FCC など通常のセルはここ)。
/// ③ 確かめる道: そうでなければ、|ŝₖ − nₖ| &gt; ½ − τ (τ = max(2⁻¹², η·S)) の成分だけ反対側の隣の整数も試し、直交座標の r² が最小の像を取る (高々 2³ 通り)。
///   R の内側の像 mₖ ≠ nₖ なら |ŝₖ − mₖ| &lt; ½ + η·S &lt; 1 なので mₖ は ŝₖ の次に近い整数 nₖ + sign(ŝₖ − nₖ) で、|ŝₖ − nₖ| &gt; ½ − η·S となり必ず試される。
///   η·S ≥ ½ (座標がセルから遠すぎる・セルが悪条件すぎる) は保証できないので ArgumentException (計算の前)。
/// 同点 (r² が等しい) は試す順 (反転する成分の集合の番号の小さい方) で決める。Δr → −Δr で ŝ・n・候補がそろって符号を変えるので、対を入れ替えると変位の符号がそのまま反転する。
/// 全対の力・近接リストの作成・リストの力の評価で必ずこれを使い、同じ対に同じ変位を与える。一般の最小像 (距離の測定・解析) は <see cref="Cell.NearestImage"/>。
/// 保証するのは「半径 R の内側に入りうる像を取り逃がさない」ことまで。対を数えるかどうかは、選んだ変位の倍精度の r² と R² の比較で決まり、
/// 真の距離が R にごく近い対 (相対 10⁻¹⁵ ほどの帯) は、直交座標の差を作る引き算の丸めで、同じ周期配置でも数えたり数えなかったりする (codex2 I6-D §3.3・I6-P §3.2。I5 で合意した規約)。
/// 261216Cl 追加 (I7): 相対 10⁻¹⁵ は通常のセル・折り返した座標での目安。帯の幅は座標の大きさとセルの形で決まり、Δ の範囲に収まる
/// (I7-D・I7-P の例: 一辺 12 Å の立方で原子を 10⁵ セル並進すると、相対 2×10⁻¹¹ の差で採否が変わる)。
/// <c>default(RoundingImage)</c> は変位をそのまま返すので使わない (必ずコンストラクタで作る。I6-D)</summary>
internal readonly struct RoundingImage
{
    /// <summary>261216Cl 追加 (M1e): 幅の条件の相対の余裕 (計算した r² と R² の比較の丸めの帯を覆う。I5-D・I5-P)</summary>
    internal const double WidthMargin = 1e-12;

    /// <summary>261216Cl 追加 (M1e): 確かめる道で ½ の近くとみなす幅 τ の下限 2⁻¹² (I5-P: τ = max(2⁻¹², η·S))</summary>
    internal const double MinNearHalfWidth = 1.0 / 4096;

    /// <summary>261216Cl 追加 (M1e): ③ 確かめる道か (false なら ② 速い道)</summary>
    internal bool Checked { get; }

    /// <summary>261216Cl 追加 (M1e): 確かめる道で ½ の近くとみなす幅 τ = max(2⁻¹², η·S)</summary>
    internal double NearHalfWidth { get; }

    /// <summary>261216Cl 追加 (M2a): 選んだ像の計算した距離 (倍精度の r² の平方根) と、その像の真の距離の差の上限 (Å) = R·10⁻¹² + Δ (Δ = 64u·L·S)。
    /// 近接リストの作り直しの条件の E_b・E_t に使う (codex2 I6-D §5.1・I6-P §6.2)。原子の移動量の誤差 E_δ には使えない (I6-D の反例)。
    /// 261216Cl 変更 (I9): 以前は「R の近くの対に使う」と書いた。選んだ像なら、対の距離や道 (速い道・確かめる道で反転した候補) によらず成り立つ。
    /// 導出 (I9 の Claude のワークフロー、261216Cl 変更 (I10-P P16): 以前の「γ₄·3L(2S + 1.5) ≤ 42u·L·S」は γ₄ = 4u/(1 − 4u) で詰めすぎだった):
    /// |ŝₗ| ≤ S + η·S &lt; S + ½、選ぶ整数は |nₗ − ŝₗ| ≤ 1 なので |nₗ| ≤ S + 1.5。座標の差の経路の丸めは 2 回、格子並進の積の経路は 4 回なので、
    /// 変位の誤差 ≤ γ₂‖Δx‖ + γ₄Σ|nₗ|‖hₗ‖ ≤ 3γ₂L·S + 3γ₄L(S + 1.5) &lt; 37u·L·S (‖Δx‖ ≤ 3L·S)。選んだ像は |sₗ − nₗ| &lt; 1.5 なので真の長さ ≤ 4.5L、
    /// 二乗の和と平方根の丸め (相対 2.51u 以下) は &lt; 12u·L·S。合わせて &lt; 49u·L·S &lt; 64u·L·S (S ≥ 1。軸に沿う道は演算が少ないので同じ上限)。
    /// R·10⁻¹² は reach と同じ帯の幅。正確な演算での照合は DistanceErrorBoundTests (誤差の最大は Δ の 2〜5 %)</summary>
    internal double DistanceErrorBoundA { get; }

    readonly bool aligned;
    readonly double nearHalf, lx, ly, lz, ilx, ily, ilz;
    readonly Matrix3d h, inverse;

    /// <summary>261216Cl 追加 (M1e): セル・求める半径 R (Å)・原子の分率座標の計算値の最大 a = maxᵢ ‖B·rᵢ‖∞ から、幅と精度を確かめて道を決める。
    /// 保証できないとき (幅が足りない・座標が遠すぎる) は ArgumentException</summary>
    public RoundingImage(Cell cell, double radiusA, double atomFractionalMax, string? paramName = null)
    {
        ArgumentNullException.ThrowIfNull(cell);
        if (!(radiusA > 0 && double.IsFinite(radiusA))) throw new ArgumentOutOfRangeException(paramName ?? nameof(radiusA), radiusA, "Radius must be positive and finite.");
        // 261216Cl 追加 (I6): 負の値 (−∞ を含む) は呼び出し側の誤り。NaN と +∞ は座標から測った値として下の「遠すぎる」で拒む (codex2 I6-D・I6-P)
        if (atomFractionalMax < 0) throw new ArgumentOutOfRangeException(nameof(atomFractionalMax), atomFractionalMax, "Largest fractional coordinate must not be negative.");
        //var eta = 2 * cell.InverseResidual;
        //var span = Math.Max(1, 2 * atomFractionalMax / (1 - eta)) * (1 + 4 * Cell.RoundingUnit);
        //var error = eta * span; // 261216Cl 変更前 (M4: Margins へ移した。積分器の幅の判定 Fits と同じ式を使う)
        var (span, error, reach) = Margins(cell, radiusA, atomFractionalMax);
        if (!(error < 0.5))
            throw new ArgumentException($"Positions are too far from the cell to determine periodic images reliably (largest fractional coordinate {atomFractionalMax}); wrap the positions into the cell.", paramName);
        //var reach = radiusA * (1 + WidthMargin) + 64 * Cell.RoundingUnit * cell.LongestAxisA * span; // 261216Cl 変更前 (M4: Margins へ移した)
        DistanceErrorBoundA = radiusA * WidthMargin + 64 * Cell.RoundingUnit * cell.LongestAxisA * span; // 261216Cl 追加 (M2a)
        if (!(2 * reach < cell.SafeMinHeightA))
            throw new ArgumentException($"Cell is too small for the interaction range: 2 x (r = {radiusA} A + rounding margin {reach - radiusA} A) must be less than the smallest plane spacing (lower bound {cell.SafeMinHeightA} A). The margin grows with the largest fractional coordinate ({atomFractionalMax}); wrap the positions into the cell if it is large.", paramName);
        Checked = !(reach / cell.SafeMinHeightA + error < 0.5);
        NearHalfWidth = Math.Max(MinNearHalfWidth, error);
        nearHalf = 0.5 - NearHalfWidth;
        aligned = cell.IsAxisAligned;
        (h, inverse) = (cell.H, cell.InverseH);
        (lx, ly, lz) = (h.M00, h.M11, h.M22);
        (ilx, ily, ilz) = (inverse.M00, inverse.M11, inverse.M22); // 軸に沿うセルの B は各成分の逆数 (Cell.Create)
    }

    /// <summary>261216Cl 追加 (M4): コンストラクタが例外なしに通るか (像の精度 η·S &lt; ½ と幅 2·reach &lt; 幅の下限) だけを判定する。
    /// 積分器が、縮んだセルの幅の不足を力場・近接リストの ArgumentException (ほかの誤りと区別できない) でなく数値の失敗として先に報告するため (codex2 I20-D D63)。
    /// atomFractionalMax について単調 (大きい値で通れば小さい値でも通る) なので、上限を渡して判定してよい。radiusA は正で有限 (呼び出し側が保証)</summary>
    internal static bool Fits(Cell cell, double radiusA, double atomFractionalMax)
    {
        var (_, error, reach) = Margins(cell, radiusA, atomFractionalMax);
        return error < 0.5 && 2 * reach < cell.SafeMinHeightA;
    }

    /// <summary>261216Cl 追加 (M4、コンストラクタから移した): 分率の差の大きさの上限 S (span)、像の誤差 η·S (error)、丸めの余裕を含む半径 reach</summary>
    static (double Span, double Error, double Reach) Margins(Cell cell, double radiusA, double atomFractionalMax)
    {
        var eta = 2 * cell.InverseResidual;
        var span = Math.Max(1, 2 * atomFractionalMax / (1 - eta)) * (1 + 4 * Cell.RoundingUnit);
        return (span, eta * span, radiusA * (1 + WidthMargin) + 64 * Cell.RoundingUnit * cell.LongestAxisA * span);
    }

    /// <summary>261216Cl 追加 (M1e): 直交座標の差 (dx, dy, dz) を、選んだ像の変位に置き換える</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Reduce(ref double dx, ref double dy, ref double dz)
    {
        if (aligned)
        {
            if (!Checked)
            {
                dx -= lx * Math.Round(dx * ilx);
                dy -= ly * Math.Round(dy * ily);
                dz -= lz * Math.Round(dz * ilz);
            }
            else
            {
                // 軸ごとに独立 (r² が成分の二乗の和) なので、½ の近くの成分は軸ごとに |d − L·n| の小さい方を取れば r² が最小
                dx -= lx * Pick(dx, lx, dx * ilx, nearHalf);
                dy -= ly * Pick(dy, ly, dy * ily, nearHalf);
                dz -= lz * Pick(dz, lz, dz * ilz, nearHalf);
            }
            return;
        }
        var ds = inverse * new Vec3d(dx, dy, dz);
        double n0 = Math.Round(ds.X), n1 = Math.Round(ds.Y), n2 = Math.Round(ds.Z);
        if (Checked && (Math.Abs(ds.X - n0) > nearHalf || Math.Abs(ds.Y - n1) > nearHalf || Math.Abs(ds.Z - n2) > nearHalf))
            (n0, n1, n2) = Nearest(dx, dy, dz, ds, n0, n1, n2);
        dx -= h.M00 * n0 + h.M01 * n1 + h.M02 * n2;
        dy -= h.M10 * n0 + h.M11 * n1 + h.M12 * n2;
        dz -= h.M20 * n0 + h.M21 * n1 + h.M22 * n2;

        // 261216Cl 追加 (M1e): 軸に沿うセルの 1 成分。½ の近くなら反対側の整数と |d − L·n| を比べる (同点は丸めの側。符号の反転に対称)
        static double Pick(double d, double l, double s, double nearHalf)
        {
            var n = Math.Round(s);
            if (!(Math.Abs(s - n) > nearHalf)) return n;
            var other = s > n ? n + 1 : n - 1; // Math.Sign は NaN で例外を投げるので比較で決める
            return Math.Abs(d - l * other) < Math.Abs(d - l * n) ? other : n;
        }
    }

    /// <summary>261216Cl 追加 (M1e): 一般のセルで ½ の近くの成分があるときの遅い道。反転してよい成分の集合を番号の順 (0〜7) に試し、直交座標の r² が最小の像を返す
    /// (同点は先のもの。変位の式は <see cref="Reduce"/> と同じ)</summary>
    [MethodImpl(MethodImplOptions.NoInlining)]
    (double, double, double) Nearest(double dx, double dy, double dz, Vec3d ds, double n0, double n1, double n2)
    {
        var free = (Math.Abs(ds.X - n0) > nearHalf ? 1 : 0) | (Math.Abs(ds.Y - n1) > nearHalf ? 2 : 0) | (Math.Abs(ds.Z - n2) > nearHalf ? 4 : 0);
        double o0 = ds.X > n0 ? n0 + 1 : n0 - 1, o1 = ds.Y > n1 ? n1 + 1 : n1 - 1, o2 = ds.Z > n2 ? n2 + 1 : n2 - 1; // 次に近い整数 (½ の近くの成分だけ使う)
        var best = (n0, n1, n2);
        var bestR2 = double.PositiveInfinity;
        for (var mask = 0; mask < 8; mask++)
        {
            if ((mask & ~free) != 0) continue;
            double m0 = (mask & 1) != 0 ? o0 : n0, m1 = (mask & 2) != 0 ? o1 : n1, m2 = (mask & 4) != 0 ? o2 : n2;
            double rx = dx - (h.M00 * m0 + h.M01 * m1 + h.M02 * m2), ry = dy - (h.M10 * m0 + h.M11 * m1 + h.M12 * m2), rz = dz - (h.M20 * m0 + h.M21 * m1 + h.M22 * m2);
            var r2 = rx * rx + ry * ry + rz * rz;
            if (r2 < bestR2) (best, bestR2) = ((m0, m1, m2), r2);
        }
        return best;
    }
}
