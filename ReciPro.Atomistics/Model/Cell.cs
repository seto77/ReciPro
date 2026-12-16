namespace ReciPro.Atomistics.Model;

/// <summary>261216Cl 追加: 周期境界のセル (不変)。H = [a b c] は列ベクトルの規約で、直交座標 r = H·s (s は分率座標)。
/// 体積 V = det H > 0 (右手系) だけを受ける。逆行列・体積・面間の幅は作るときに 1 回だけ求め、H と食い違わせない。
/// 面間の幅 hₐ = V/‖b×c‖ (b 面と c 面が張る面の間隔) など。2π を含む逆格子は使わない。
/// 幾何として正しいかだけを見る。力場のカットオフとの条件 (2·r_list &lt; min h) は、力場の側が検査する</summary>
public sealed class Cell
{
    /// <summary>セル行列 [a b c] (Å)</summary>
    public Matrix3d H { get; }

    /// <summary>H⁻¹ (直交座標 → 分率座標)</summary>
    public Matrix3d InverseH { get; }

    /// <summary>体積 det H (Å³)</summary>
    public double VolumeA3 { get; }

    /// <summary>3 方向の面間の幅 (hₐ, h_b, h_c) (Å)</summary>
    public Vec3d HeightsA { get; }

    /// <summary>面間の幅の最小値 (Å)。周期像の数え漏れが無い条件 2·r_list &lt; min(h) に使う</summary>
    public double MinHeightA => Math.Min(HeightsA.X, Math.Min(HeightsA.Y, HeightsA.Z));

    /// <summary>a・b・c がそれぞれ x・y・z 軸に沿う (H が対角)。直交座標の成分ごとに Δx − L·round(Δx/L) とする近道 (力の核で使う) はこのときだけ正しい。
    /// ⚠ 直交セルでも軸が回っていれば false (回した立方セルに直交座標の成分ごとの近道を使うと誤る。分率座標の丸めなら直交セルで正しい)</summary>
    public bool IsAxisAligned { get; }

    Cell(Matrix3d h, Matrix3d inverse, double volume, Vec3d heights)
    {
        (H, InverseH, VolumeA3, HeightsA) = (h, inverse, volume, heights);
        IsAxisAligned = h.M01 == 0 && h.M02 == 0 && h.M10 == 0 && h.M12 == 0 && h.M20 == 0 && h.M21 == 0;
    }

    /// <summary>261216Cl 追加: セル行列からセルを作る。非有限・体積が 0 以下 (特異・左手系)・ほぼ特異は例外。
    /// ほぼ特異の判定は長さの単位によらない比 (最小の面間の幅 / 最長の軸 &lt; 10⁻⁶) で行う</summary>
    public static Cell Create(in Matrix3d h)
    {
        if (!h.IsFinite) throw new ArgumentException("Cell matrix has a non-finite element.", nameof(h));
        var volume = h.Determinant;
        if (!(volume > 0 && double.IsFinite(volume))) throw new ArgumentException($"Cell volume must be positive and finite (right-handed); det H = {volume}.", nameof(h));
        Vec3d a = h.Column0, b = h.Column1, c = h.Column2;
        var heights = new Vec3d(volume / Vec3d.Cross(b, c).Length, volume / Vec3d.Cross(c, a).Length, volume / Vec3d.Cross(a, b).Length);
        var longest = Math.Max(a.Length, Math.Max(b.Length, c.Length));
        if (!(heights.IsFinite && Math.Min(heights.X, Math.Min(heights.Y, heights.Z)) >= 1e-6 * longest)) throw new ArgumentException("Cell is nearly singular.", nameof(h));
        var inverse = h.Inverse();
        if (!inverse.IsFinite) throw new ArgumentException("Cell matrix has no finite inverse.", nameof(h));
        return new Cell(h, inverse, volume, heights);
    }

    /// <summary>261216Cl 追加: 等方に伸縮したセル (H′ = s·H)。逆行列と体積も作り直す</summary>
    public Cell ScaleIsotropically(double scale)
    {
        if (!(double.IsFinite(scale) && scale > 0)) throw new ArgumentOutOfRangeException(nameof(scale), scale, "Scale must be positive and finite.");
        return Create(scale * H);
    }

    /// <summary>分率座標 → 直交座標 (Å)</summary>
    public Vec3d ToCartesian(in Vec3d fractional) => H * fractional;

    /// <summary>直交座標 (Å) → 分率座標</summary>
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

        static (double, int) Wrap(double v)
        {
            if (!(double.IsFinite(v) && Math.Abs(v) < MaxImage)) throw new ArgumentOutOfRangeException(nameof(s), v, "Fractional coordinate is not finite or too large.");
            var n = Math.Floor(v);
            var w = v - n;
            if (w >= 1) { w = 0; n += 1; }
            return (w, (int)n);
        }
    }

    /// <summary>周期像の番号として受ける分率座標の大きさの上限 (int の範囲を十分に下回る。超えたら黙って桁あふれさせずに例外)</summary>
    const double MaxImage = 1 << 30;

    /// <summary>261216Cl 追加: 分率座標の差 Δs の最小像。戻り値の DisplacementA = H·(Δs − ImageShift) が、全ての整数 n のうち長さが最小のもの。
    /// 軸に平行なセルは成分ごとの丸めで厳密に決まる。それ以外は、まず成分ごとの丸めで候補の長さ d を得て、
    /// それより近い像の n が満たす |Δsₖ − nₖ| ≤ d/hₖ の範囲 (端は丸めで内側へ切らないよう少し広げる) を全部調べる (三斜晶でも正しい。H⁻¹ の第 k 行の長さが 1/hₖ のため)。
    /// 丸めは Math.Round (偶数への丸め) で、Δs → −Δs に対して奇関数なので、軸に平行なセルでは対を入れ替えると変位の符号がそのまま反転する。
    /// 等距離の像が複数あるときは丸めの候補を残し、次に列挙の先のものを残す (決定的)。等距離が起きるのは距離が min(h)/2 以上のときだけで、
    /// 力場はその距離を使わない (2·r_list &lt; min h のため)</summary>
    public MinimumImage NearestImage(in Vec3d deltaFractional)
    {
        if (!deltaFractional.IsFinite) throw new ArgumentException("Fractional displacement is not finite.", nameof(deltaFractional));
        if (!(Math.Abs(deltaFractional.X) < MaxImage && Math.Abs(deltaFractional.Y) < MaxImage && Math.Abs(deltaFractional.Z) < MaxImage))
            throw new ArgumentOutOfRangeException(nameof(deltaFractional), deltaFractional, "Fractional displacement is too large.");
        var n0 = new Int3((int)Math.Round(deltaFractional.X), (int)Math.Round(deltaFractional.Y), (int)Math.Round(deltaFractional.Z));
        var best = new MinimumImage(H * (deltaFractional - n0.AsVec3d), n0);
        if (IsAxisAligned) return best;

        var bestD2 = best.DisplacementA.LengthSquared;
        var reach = Math.Sqrt(bestD2) * (1 + 1e-12); // 端を丸めで内側へ切らない (広げすぎても候補が増えるだけ)
        var (lo0, hi0) = Range(deltaFractional.X, reach / HeightsA.X);
        var (lo1, hi1) = Range(deltaFractional.Y, reach / HeightsA.Y);
        var (lo2, hi2) = Range(deltaFractional.Z, reach / HeightsA.Z);
        if ((long)(hi0 - lo0 + 1) * (hi1 - lo1 + 1) * (hi2 - lo2 + 1) > 100_000) throw new InvalidOperationException("Cell is too skewed for the minimum-image search.");

        for (var i = lo0; i <= hi0; i++)
            for (var j = lo1; j <= hi1; j++)
                for (var k = lo2; k <= hi2; k++)
                {
                    var r = H * (deltaFractional - new Vec3d(i, j, k));
                    var r2 = r.LengthSquared;
                    if (r2 < bestD2) (best, bestD2) = (new MinimumImage(r, new Int3(i, j, k)), r2);
                }
        return best;

        static (int, int) Range(double ds, double w) => ((int)Math.Ceiling(ds - w - 1e-12), (int)Math.Floor(ds + w + 1e-12));
    }
}

/// <summary>261216Cl 追加: 最小像の結果。DisplacementA = H·(Δs − ImageShift) (Å)</summary>
public readonly record struct MinimumImage(Vec3d DisplacementA, Int3 ImageShift);
