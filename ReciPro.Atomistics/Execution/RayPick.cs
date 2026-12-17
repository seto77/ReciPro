using ReciPro.Atomistics.Model;

namespace ReciPro.Atomistics.Execution;

/// <summary>261217Cl 追加 (V1b、codex2 I56-D D336・D337・I56-P P294): 3D の窓のクリックで原子を選ぶ当たり判定 (純 .NET。UI に依らず試験できる)。
/// 行列は OpenTK の行ベクトルの規約 (クリップ座標 = (x, y, z, 1)·M、M = WorldMatrix·ViewMatrix·ProjMatrix) を行優先の 16 要素で受ける。
/// クリックの正規化座標 (x, y) で、近いクリップ面 (z = −1) と遠いクリップ面 (z = +1) の点を M⁻¹ で戻して w で割り、その線分と各球の表面の最初の交点を求め、
/// 最も手前 (線分の上で最小の t) の球を選ぶ (中心の奥行きの順ではない。半径の違う球・縁をかすめる視線でも、見えている球を選ぶ)。
/// 同じ t なら ID の小さい方 (決定的)。逆行列が作れない・非有限・交点なしは −1 (選択を変えない)。正射影・透視投影・回転・平行移動・拡大を同じ式で扱う</summary>
internal static class RayPick
{
    /// <summary>261217Cl 追加: 窓の画素 (px, py。左上が原点) と描画の領域の大きさ (width, height) から、正規化座標 (x, y) ∈ [−1, 1] (上が +1)。大きさが 0 以下なら null</summary>
    public static (double X, double Y)? Normalized(double px, double py, int width, int height)
    {
        if (width <= 0 || height <= 0) return null;
        // 画素の中心で取る (OpenGL の窓座標の画素 (i, j) の中心は i + ½)
        return (2 * (px + 0.5) / width - 1, 1 - 2 * (py + 0.5) / height);
    }

    /// <summary>261217Cl 追加: 正規化座標 (x, y) の視線の線分 (近いクリップ面の点・遠いクリップ面の点。ワールドより前の、球の中心と同じ座標)。
    /// matrix は M = World·View·Proj (行優先、行ベクトルの規約)。逆行列が作れないか結果が非有限なら null</summary>
    public static (Vec3d Near, Vec3d Far)? Ray(ReadOnlySpan<double> matrix, double x, double y)
    {
        if (matrix.Length != 16) throw new ArgumentException("The matrix needs 16 elements.", nameof(matrix));
        var inverse = new double[16];
        if (!TryInvert(matrix, inverse)) return null;
        Vec3d? Unproject(double z)
        {
            // (x, y, z, 1)·M⁻¹
            double ox = 0, oy = 0, oz = 0, ow = 0;
            ReadOnlySpan<double> p = [x, y, z, 1];
            for (var k = 0; k < 4; k++)
            {
                ox += p[k] * inverse[4 * k];
                oy += p[k] * inverse[4 * k + 1];
                oz += p[k] * inverse[4 * k + 2];
                ow += p[k] * inverse[4 * k + 3];
            }
            if (!(double.IsFinite(ow) && ow != 0)) return null;
            var v = new Vec3d(ox / ow, oy / ow, oz / ow);
            return v.IsFinite ? v : null;
        }
        if (Unproject(-1) is not { } near || Unproject(1) is not { } far || (far - near).LengthSquared == 0) return null;
        return (near, far);
    }

    /// <summary>261217Cl 追加: 線分 near → far と、中心 (x, y, z)・半径 radius の球の、最初の交点が最も手前の球の番号 (無ければ −1)。
    /// 線分の始点が球の中にある (近いクリップ面が球を切る) ときは、見えているのは球の奥の面なので、奥の交点で比べる (I57-P P322。前は t = 0 で当たりにしていた)。
    /// 半径が正で有限でない球・中心が非有限の球は飛ばす</summary>
    public static int Nearest(Vec3d near, Vec3d far, ReadOnlySpan<double> x, ReadOnlySpan<double> y, ReadOnlySpan<double> z, ReadOnlySpan<double> radius)
    {
        var n = x.Length;
        if (y.Length != n || z.Length != n || radius.Length != n) throw new ArgumentException("The sphere arrays differ in length.");
        var segment = far - near;
        var length = segment.Length;
        if (!(length > 0 && double.IsFinite(length))) return -1;
        var d = segment / length;
        var (best, bestT) = (-1, double.PositiveInfinity);
        for (var i = 0; i < n; i++)
        {
            var r = radius[i];
            if (!(r > 0 && double.IsFinite(r))) continue;
            var oc = near - new Vec3d(x[i], y[i], z[i]);
            if (!oc.IsFinite) continue;
            var b = Vec3d.Dot(d, oc);
            var c = oc.LengthSquared - r * r;
            var q = b * b - c;
            if (q < 0) continue; // 視線が球に届かない (始点が球の中なら q ≥ 0)
            var root = Math.Sqrt(q);
            var t = -b - root; // 最初の交点
            if (t < 0) t = -b + root; // 始点が球の中 (近いクリップ面が球を切る): 見えるのは奥の面 (I57-P P322)
            if (t < 0) continue; // 球は始点の後ろ
            if (t > length) continue; // 遠いクリップ面の先
            if (t < bestT) (best, bestT) = (i, t); // 同じ t なら先の (小さい) ID を残す
        }
        return best;
    }

    /// <summary>4×4 の逆行列 (行優先。部分ピボットの Gauss–Jordan)。特異か非有限なら false</summary>
    static bool TryInvert(ReadOnlySpan<double> m, Span<double> inverse)
    {
        Span<double> a = stackalloc double[32]; // [M | I]
        for (var i = 0; i < 4; i++)
            for (var j = 0; j < 4; j++)
            {
                if (!double.IsFinite(m[4 * i + j])) return false;
                a[8 * i + j] = m[4 * i + j];
                a[8 * i + 4 + j] = i == j ? 1 : 0;
            }
        for (var col = 0; col < 4; col++)
        {
            var pivot = col;
            for (var row = col + 1; row < 4; row++)
                if (Math.Abs(a[8 * row + col]) > Math.Abs(a[8 * pivot + col])) pivot = row;
            var p = a[8 * pivot + col];
            if (p == 0 || !double.IsFinite(p)) return false;
            if (pivot != col)
                for (var j = 0; j < 8; j++) (a[8 * col + j], a[8 * pivot + j]) = (a[8 * pivot + j], a[8 * col + j]);
            for (var j = 0; j < 8; j++) a[8 * col + j] /= p;
            for (var row = 0; row < 4; row++)
            {
                if (row == col) continue;
                var f = a[8 * row + col];
                if (f == 0) continue;
                for (var j = 0; j < 8; j++) a[8 * row + j] -= f * a[8 * col + j];
            }
        }
        for (var i = 0; i < 4; i++)
            for (var j = 0; j < 4; j++)
            {
                var v = a[8 * i + 4 + j];
                if (!double.IsFinite(v)) return false;
                inverse[4 * i + j] = v;
            }
        return true;
    }
}
