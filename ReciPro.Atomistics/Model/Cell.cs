namespace ReciPro.Atomistics.Model;

/// <summary>261216Cl 追加: 周期境界のセル (不変)。H = [a b c] は列ベクトルの規約で、直交座標 r = H·s (s は分率座標)。
/// 体積 V = det H > 0 (右手系) だけを受ける。逆行列・体積・面間の幅は作るときに 1 回だけ求め、H と食い違わせない。
/// 面間の幅 hₐ = V/‖b×c‖ (b 面と c 面が張る面の間隔) など。2π を含む逆格子は使わない。
/// 幾何として正しいかだけを見る。力場のカットオフとの条件 (2·r_list &lt; min h) は、力場の側が検査する。
/// 261216Cl 追加 (M1e): 計算した逆行列 B の残差 ρ ≥ ‖B·H − I‖∞ を作るときに求め、ρ ≥ 1/16 のセルは数値的に特異として拒む。
/// 計算した幅 (<see cref="HeightsA"/>) は丸めで真の幅より大きく出ることがあるので、カットオフとの比較には残差から作る真の幅の下限 (<see cref="SafeMinHeightA"/>) を使う
/// (codex2 I5-D・I5-P: 行列式の桁落ちで、真の幅 1.5×10⁻¹⁵ のセルを幅 5.4 と計算して受け、分率の差が 0.5 も狂った)</summary>
public sealed class Cell
{
    /// <summary>261216Cl 追加: セル行列 [a b c] (Å)</summary>
    public Matrix3d H { get; }

    /// <summary>261216Cl 追加: H⁻¹ (直交座標 → 分率座標)</summary>
    public Matrix3d InverseH { get; }

    /// <summary>261216Cl 追加: 体積 det H (Å³)</summary>
    public double VolumeA3 { get; }

    /// <summary>261216Cl 追加: 3 方向の面間の幅 (hₐ, h_b, h_c) (Å)</summary>
    public Vec3d HeightsA { get; }

    /// <summary>261216Cl 追加: 面間の幅の最小値 (Å。計算した幾何の量)。
    /// 261216Cl 変更 (I6): 以前は「周期像の数え漏れが無い条件 2·r_list &lt; min(h) に使う」と書いていたが、M1e で、これは計算した値で真の値より丸めの分だけ
    /// 大きいことがある (悪条件のセルで相対 10⁻⁵ ほど) と分かった。カットオフとの条件の判定は、力場と近接リストが真の幅の下限 (<see cref="SafeMinHeightA"/>) で行う</summary>
    public double MinHeightA => Math.Min(HeightsA.X, Math.Min(HeightsA.Y, HeightsA.Z));

    /// <summary>261216Cl 追加 (M1e): 計算した逆行列 B の残差の上限 ρ ≥ ‖B·H − I‖∞ (∞ ノルムは行の絶対値の和の最大。丸めを見込んだ安全側の値)。受けるセルは ρ &lt; <see cref="MaxInverseResidual"/>。
    /// 分率の差の計算値の誤差は、真の分率の差の大きさ S に対して ‖e‖∞ ≤ ρ·S (B·Δr − s = (B·H − I)s から。<see cref="RoundingImage"/> は 2 倍の余裕で 2ρ·S を使う)。261216Cl 変更 (I6)</summary>
    internal double InverseResidual { get; }

    /// <summary>261216Cl 追加 (M1e): 真の最小の面間の幅の下限 (Å)。(1 − ρ)/max‖Bᵢ‖₂ (Bᵢ は B の行) を丸めの分だけ下へ寄せた値。
    /// 根拠: B·H = I + E、‖E‖∞ ≤ ρ &lt; 1 なら H⁻¹ = (I + E)⁻¹B で、H⁻¹ の第 k 行 (長さ 1/hₖ) は B の行の重み和、重みの絶対値の和は ≤ 1/(1 − ρ)。
    /// よって 1/hₖ ≤ max‖Bᵢ‖₂/(1 − ρ)。通常のセルでは計算した幅より数十 ulp (相対 10⁻¹⁴ 以下) 小さいだけ (codex2 I5-D §3.1・I5-P §4。261216Cl 変更 (I6): 「数 ulp」を実測に合わせた)</summary>
    internal double SafeMinHeightA { get; }

    /// <summary>261216Cl 追加 (M1e): 最長の軸の長さ (Å)。変位の丸めの見積もりに使う</summary>
    internal double LongestAxisA { get; }

    /// <summary>261216Cl 追加 (M1e): 受ける残差の上限 1/16。
    /// 261216Cl 変更 (I6): 守りの上限 (異常の原因を明示する)。分率の誤差の上限 ρ·S は ρ &lt; 1 なら成り立ち、ほぼ特異の比 (幅の下限 ≥ 10⁻⁶·最長の軸) のもとでは
    /// ρ ≲ 0.01 なので、この上限で拒むセルは実際には無い (変異試験では等価な変異。codex2 I6-D §4・I6-P §5、ワークフローで乱数のセル 6 万個)</summary>
    internal const double MaxInverseResidual = 1.0 / 16;

    /// <summary>261216Cl 追加 (M1e): 丸めの単位 u = 2⁻⁵³</summary>
    internal const double RoundingUnit = 1.0 / 9007199254740992;

    /// <summary>261216Cl 追加: a・b・c がそれぞれ x・y・z 軸に沿う (H が対角)。直交座標の成分ごとに Δx − L·round(Δx/L) とする近道 (力の核で使う) はこのときだけ正しい。
    /// ⚠ 直交セルでも軸が回っていれば false (回した立方セルに直交座標の成分ごとの近道を使うと誤る。分率座標の丸めなら直交セルで正しい)</summary>
    public bool IsAxisAligned { get; }

    /// <summary>261216Cl 追加 (M1d で軸に沿うかを引数にした。Create で 1 回だけ判定し、幅と逆行列の作り方もそれで変える): 値の検査は <see cref="Create"/> が済ませる。
    /// 261216Cl 変更 (M1e): 逆行列の残差・真の幅の下限・最長の軸を足した</summary>
    //Cell(Matrix3d h, Matrix3d inverse, double volume, Vec3d heights, bool axisAligned) // 261216Cl 変更前 (M1e)
    Cell(Matrix3d h, Matrix3d inverse, double volume, Vec3d heights, bool axisAligned, double residual, double safeMinHeight, double longest)
    {
        (H, InverseH, VolumeA3, HeightsA, IsAxisAligned) = (h, inverse, volume, heights, axisAligned); // 261216Cl 変更 (M1d)
        (InverseResidual, SafeMinHeightA, LongestAxisA) = (residual, safeMinHeight, longest); // 261216Cl 追加 (M1e)
    }

    /// <summary>261216Cl 追加: セル行列からセルを作る。非有限・体積が 0 以下 (特異・左手系)・ほぼ特異は例外。
    /// ほぼ特異の判定は長さの単位によらない比 (最小の面間の幅 / 最長の軸 &lt; 10⁻⁶) で行う。
    /// 261216Cl 追加 (M1e): 逆行列の残差 ρ ≥ 1/16 も数値的に特異として拒み、ほぼ特異の比は計算した幅と真の幅の下限の小さい方で判定する。
    /// 行列式の符号を丸めで取り違えたセル (真は左手系や特異) も、計算した B が H⁻¹ と符号ごと食い違うので残差で拒む</summary>
    public static Cell Create(in Matrix3d h)
    {
        if (!h.IsFinite) throw new ArgumentException("Cell matrix has a non-finite element.", nameof(h));
        var volume = h.Determinant;
        if (!(volume > 0 && double.IsFinite(volume))) throw new ArgumentException($"Cell volume must be positive and finite (right-handed); det H = {volume}.", nameof(h));
        Vec3d a = h.Column0, b = h.Column1, c = h.Column2;
        // 261216Cl 変更 (M1d): H が対角なら、幅は軸の長さそのもの、逆行列は各成分の逆数にする。V/‖b×c‖ は丸めで 1 ulp ずれることがあり
        // (diag(5, 6.1, 8.5) で hₐ = 5.000000000000001)、力場の厳密な条件 2·r_c < min h の等号を通してしまっていた (codex2 I3-D R05・I3-P P04)
        var aligned = h.M01 == 0 && h.M02 == 0 && h.M10 == 0 && h.M12 == 0 && h.M20 == 0 && h.M21 == 0;
        var heights = aligned ? new Vec3d(Math.Abs(h.M00), Math.Abs(h.M11), Math.Abs(h.M22))
            : new Vec3d(volume / Vec3d.Cross(b, c).Length, volume / Vec3d.Cross(c, a).Length, volume / Vec3d.Cross(a, b).Length); // 261216Cl 変更 (M1d)
        var longest = Math.Max(a.Length, Math.Max(b.Length, c.Length));
        //if (!(heights.IsFinite && Math.Min(heights.X, Math.Min(heights.Y, heights.Z)) >= 1e-6 * longest)) throw new ArgumentException("Cell is nearly singular.", nameof(h)); // 261216Cl 変更前 (M1e で逆行列の残差の後へ移した)
        var inverse = aligned ? Matrix3d.Diagonal(1 / h.M00, 1 / h.M11, 1 / h.M22) : h.Inverse(); // 261216Cl 変更 (M1d)
        if (!inverse.IsFinite) throw new ArgumentException("Cell matrix has no finite inverse.", nameof(h));

        // 261216Cl 追加 (M1e): 逆行列の残差 ρ = ‖fl(B·H − I)‖∞ + 16u(1 + ‖|B|·|H|‖∞)。各成分は 3 項の内積から 1 を引く計算で、その丸めは 4u(|B||H| + I) ほど (16 は余裕を含む)。
        // ‖|B|·|H|‖∞ の第 i 行は Σₖ |Bᵢₖ|·(H の第 k 行の絶対値の和) と同じ
        var bh = inverse * h;
        var residual = Math.Max(Math.Abs(bh.M00 - 1) + Math.Abs(bh.M01) + Math.Abs(bh.M02),
            Math.Max(Math.Abs(bh.M10) + Math.Abs(bh.M11 - 1) + Math.Abs(bh.M12), Math.Abs(bh.M20) + Math.Abs(bh.M21) + Math.Abs(bh.M22 - 1)));
        double h0 = Math.Abs(h.M00) + Math.Abs(h.M01) + Math.Abs(h.M02), h1 = Math.Abs(h.M10) + Math.Abs(h.M11) + Math.Abs(h.M12), h2 = Math.Abs(h.M20) + Math.Abs(h.M21) + Math.Abs(h.M22);
        var spread = Math.Max(Math.Abs(inverse.M00) * h0 + Math.Abs(inverse.M01) * h1 + Math.Abs(inverse.M02) * h2,
            Math.Max(Math.Abs(inverse.M10) * h0 + Math.Abs(inverse.M11) * h1 + Math.Abs(inverse.M12) * h2, Math.Abs(inverse.M20) * h0 + Math.Abs(inverse.M21) * h1 + Math.Abs(inverse.M22) * h2));
        residual += 16 * RoundingUnit * (1 + spread);
        if (!(residual < MaxInverseResidual)) throw new ArgumentException($"Cell matrix is numerically singular: the computed inverse has residual {residual} (must be below {MaxInverseResidual}).", nameof(h));
        // 真の幅の下限 (1 − ρ)/max‖Bᵢ‖₂。行の長さ (平方根) と割り算の丸めの分として 16u だけ下へ寄せる
        var rowLength = Math.Max(new Vec3d(inverse.M00, inverse.M01, inverse.M02).Length, Math.Max(new Vec3d(inverse.M10, inverse.M11, inverse.M12).Length, new Vec3d(inverse.M20, inverse.M21, inverse.M22).Length));
        var safeMinHeight = (1 - residual) / rowLength * (1 - 16 * RoundingUnit);
        if (!(heights.IsFinite && Math.Min(Math.Min(heights.X, Math.Min(heights.Y, heights.Z)), safeMinHeight) >= 1e-6 * longest)) throw new ArgumentException("Cell is nearly singular.", nameof(h)); // 261216Cl 変更 (M1e)
        //return new Cell(h, inverse, volume, heights, aligned); // 261216Cl 変更前 (M1e)
        return new Cell(h, inverse, volume, heights, aligned, residual, safeMinHeight, longest); // 261216Cl 変更 (M1e)
    }

    /// <summary>261216Cl 追加: 等方に伸縮したセル (H′ = s·H)。逆行列と体積も作り直す</summary>
    public Cell ScaleIsotropically(double scale)
    {
        if (!(double.IsFinite(scale) && scale > 0)) throw new ArgumentOutOfRangeException(nameof(scale), scale, "Scale must be positive and finite.");
        return Create(scale * H);
    }

    /// <summary>261216Cl 追加: 分率座標 → 直交座標 (Å)</summary>
    public Vec3d ToCartesian(in Vec3d fractional) => H * fractional;

    /// <summary>261216Cl 追加: 直交座標 (Å) → 分率座標</summary>
    public Vec3d ToFractional(in Vec3d cartesian) => InverseH * cartesian;

    /// <summary>261216Cl 追加: 分率座標を [0, 1)³ に折り返す。s = 折り返した値 + image (image は整数の周期像の番号)。
    /// 番号は floor で求める (負の側もゼロ方向へ切り捨てない)。
    /// −10⁻¹⁷ のような負の微小値は s − floor(s) が丸めで 1.0 になるので、そのときは 0 にして番号を 1 つ進める (位置と番号を食い違わせない)</summary>
    public static Vec3d WrapFractional(in Vec3d s, out Int3 image)
    {
        var (x, ix) = Wrap(s.X);
        var (y, iy) = Wrap(s.Y);
        var (z, iz) = Wrap(s.Z);
        image = new Int3(ix, iy, iz);
        return new Vec3d(x, y, z);

        static (double, int) Wrap(double v) // 261216Cl 追加
        {
            if (!(double.IsFinite(v) && Math.Abs(v) < MaxImage)) throw new ArgumentOutOfRangeException(nameof(s), v, "Fractional coordinate is not finite or too large.");
            var n = Math.Floor(v);
            var w = v - n;
            if (w >= 1) { w = 0; n += 1; }
            return (w, (int)n);
        }
    }

    /// <summary>261216Cl 追加: 周期像の番号として受ける分率座標の大きさの上限 (int の範囲を十分に下回る。超えたら黙って桁あふれさせずに例外)</summary>
    const double MaxImage = 1 << 30;

    /// <summary>261216Cl 追加 (M1d): 一般のセルの最小像の探索で調べる候補の数の上限。超えるほど歪んだセルは例外 (黙って誤った像を返さない)</summary>
    internal const int MaxCandidates = 100_000;

    /// <summary>261216Cl 追加: 分率座標の差 Δs の最小像。戻り値の DisplacementA = H·(Δs − ImageShift) が、全ての整数 n のうち長さが最小のもの。
    /// 軸に平行なセルは成分ごとの丸めで厳密に決まる。それ以外は、まず成分ごとの丸めで候補の長さ d を得て、
    /// それより近い像の n が満たす |Δsₖ − nₖ| ≤ d/hₖ の範囲 (端は丸めで内側へ切らないよう少し広げる) を全部調べる (三斜晶でも正しい。H⁻¹ の第 k 行の長さが 1/hₖ のため)。
    /// 丸めは Math.Round (偶数への丸め) で、Δs → −Δs に対して奇関数なので、軸に平行なセルでは対を入れ替えると変位の符号がそのまま反転する。
    /// 等距離の像が複数あるときは丸めの候補を残し、次に列挙の先のものを残す (決定的)。等距離が起きるのは距離が min(h)/2 以上のときだけで、
    /// 力場はその距離を使わない (2·r_list &lt; min h のため)。
    /// 261216Cl 追加 (M1d): 一般のセルでも Δs → −Δs で変位と番号の符号がそのまま反転するよう、Δs の最初の非ゼロ成分が正になる向きで探し、最後に符号を戻す
    /// (等距離の像があっても対の入れ替えに反対称。codex2 I3-D R07・I3-P P06)。軸に平行なセルでは符号を戻した結果が従来と数値として同じ (符号付きゼロは −0 と +0 が入れ替わりうる。codex2 I4-D・I4-P)。
    /// ⚠ 力場の内側のループには使わない: カットオフのある力場は <see cref="RoundingImage"/> (成分ごとの丸めと、½ の近くの成分だけの隣の整数の比較) を使う。これは距離の測定・解析用。
    /// 261216Cl 変更 (I6): 以前は「成分ごとの丸めで足りる」と書いていたが、M1e で丸めの誤差を見込んだ候補の比較を足した (codex2 I6-D・I6-P)。
    /// 261216Cl 追加 (I7): 長さは倍精度で計算した値どうしで比べる。探索の範囲は、計算した長さが今の候補より短い像をすべて含む (codex2 I7-P)。
    /// 真の長さの差が丸めの程度しかない像どうしでは、真の最短と違う番号を返しうる (I7-P の例: 真の差 2.6×10⁻¹² Å で、計算した長さでは逆順)。距離の測定・解析では丸めの範囲の一致とみなす</summary>
    public MinimumImage NearestImage(in Vec3d deltaFractional)
    {
        if (!deltaFractional.IsFinite) throw new ArgumentException("Fractional displacement is not finite.", nameof(deltaFractional));
        if (!(Math.Abs(deltaFractional.X) < MaxImage && Math.Abs(deltaFractional.Y) < MaxImage && Math.Abs(deltaFractional.Z) < MaxImage))
            throw new ArgumentOutOfRangeException(nameof(deltaFractional), deltaFractional, "Fractional displacement is too large.");
        // 261216Cl 変更 (M1d): 向きをそろえた ds で探す
        var flip = deltaFractional.X < 0 || (deltaFractional.X == 0 && (deltaFractional.Y < 0 || (deltaFractional.Y == 0 && deltaFractional.Z < 0)));
        var ds = flip ? -deltaFractional : deltaFractional;
        var n0 = new Int3((int)Math.Round(ds.X), (int)Math.Round(ds.Y), (int)Math.Round(ds.Z));
        var best = new MinimumImage(H * (ds - n0.AsVec3d), n0);
        if (IsAxisAligned) return flip ? new MinimumImage(-best.DisplacementA, new Int3(-n0.X, -n0.Y, -n0.Z)) : best;

        var bestD2 = best.DisplacementA.LengthSquared;
        var reach = Math.Sqrt(bestD2) * (1 + 1e-12); // 端を丸めで内側へ切らない (広げすぎても候補が増えるだけ)
        //var (lo0, hi0) = Range(ds.X, reach / HeightsA.X); // 261216Cl 変更前 (I6)
        //var (lo1, hi1) = Range(ds.Y, reach / HeightsA.Y); // 261216Cl 変更前 (I6)
        //var (lo2, hi2) = Range(ds.Z, reach / HeightsA.Z); // 261216Cl 変更前 (I6)
        // 261216Cl 変更 (I6): 計算した幅 HeightsA は悪条件のセルで真の幅を上回り (相対 10⁻⁵ ほど)、範囲が狭すぎて最小の像を外すことがあった (ワークフローの査読が再現)。
        // 各軸の真の幅の逆数の上限 1/hₖ ≤ ‖Bₖ‖ + ρ/(1 − ρ)·maxᵢ‖Bᵢ‖ (H⁻¹ = (I + E)⁻¹B、‖(I + E)⁻¹ − I‖∞ ≤ ρ/(1 − ρ)) で取り、丸めの分 16u だけ広げる
        double b0 = new Vec3d(InverseH.M00, InverseH.M01, InverseH.M02).Length, b1 = new Vec3d(InverseH.M10, InverseH.M11, InverseH.M12).Length, b2 = new Vec3d(InverseH.M20, InverseH.M21, InverseH.M22).Length;
        var spill = InverseResidual / (1 - InverseResidual) * Math.Max(b0, Math.Max(b1, b2));
        var widen = reach * (1 + 16 * RoundingUnit);
        var (lo0, hi0) = Range(ds.X, widen * (b0 + spill)); // 261216Cl 変更 (I6)
        var (lo1, hi1) = Range(ds.Y, widen * (b1 + spill)); // 261216Cl 変更 (I6)
        var (lo2, hi2) = Range(ds.Z, widen * (b2 + spill)); // 261216Cl 変更 (I6)
        // 261216Cl 変更 (M1d): 3 つの積を long で取ると、long を超えて負に桁あふれし、上限を素通りして事実上終わらない探索に入っていた (codex2 I3-D R01・I3-P P02)。
        // 各方向の候補数は高々 3×10⁶ ほど (幅の下限 10⁻⁶·最長の軸による) なので、積は Int128 に必ず収まる
        if ((Int128)(hi0 - lo0 + 1) * (hi1 - lo1 + 1) * (hi2 - lo2 + 1) > MaxCandidates) throw new InvalidOperationException("Cell is too skewed for the minimum-image search.");

        for (var i = lo0; i <= hi0; i++)
            for (var j = lo1; j <= hi1; j++)
                for (var k = lo2; k <= hi2; k++)
                {
                    var r = H * (ds - new Vec3d(i, j, k)); // 261216Cl 変更 (M1d)
                    var r2 = r.LengthSquared;
                    if (r2 < bestD2) (best, bestD2) = (new MinimumImage(r, new Int3(i, j, k)), r2);
                }
        return flip ? new MinimumImage(-best.DisplacementA, new Int3(-best.ImageShift.X, -best.ImageShift.Y, -best.ImageShift.Z)) : best; // 261216Cl 変更 (M1d)

        static (int, int) Range(double ds, double w) => ((int)Math.Ceiling(ds - w - 1e-12), (int)Math.Floor(ds + w + 1e-12)); // 261216Cl 追加
    }
}

/// <summary>261216Cl 追加: 最小像の結果。DisplacementA = H·(Δs − ImageShift) (Å)</summary>
public readonly record struct MinimumImage(Vec3d DisplacementA, Int3 ImageShift);
