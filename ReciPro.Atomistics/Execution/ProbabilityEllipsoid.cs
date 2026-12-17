using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Runs;

namespace ReciPro.Atomistics.Execution;

/// <summary>261217Cl 追加 (V1b、設計書 §8.13、codex2 d2 §4.5): 変位の共分散から確率楕円体の主軸を求める (表示用)。
/// 3 次元の正規分布で、確率 50 % の楕円体は xᵀU⁻¹x ≤ χ²₃(0.5) = 2.36597… (半径の係数 c₅₀ = √χ²₃(0.5) = 1.53817…)。
/// 固有分解は 3×3 の対称行列の巡回 Jacobi 法 (値は昇順、主軸は正規直交で右手系)</summary>
internal static class ProbabilityEllipsoid
{
    /// <summary>261217Cl 追加: χ²₃ の 50 % 点の平方根 (√2.365973884375339)</summary>
    public const double Radius50 = 1.5381722544550527;

    /// <summary>261217Cl 追加: 分率の共分散 C を直交座標 (Å²) へ写す: H·C·Hᵀ (H の列 = セルの軸)</summary>
    public static SymmetricTensor3 ToCartesian(SymmetricTensor3 c, Matrix3d h)
    {
        var m = Matrix3d.FromRows(new(c.XX, c.XY, c.XZ), new(c.XY, c.YY, c.YZ), new(c.XZ, c.YZ, c.ZZ));
        var u = h * m * h.Transpose();
        // 丸めで生じる非対称は平均して捨てる
        return new SymmetricTensor3(u.M00, u.M11, u.M22, 0.5 * (u.M01 + u.M10), 0.5 * (u.M02 + u.M20), 0.5 * (u.M12 + u.M21));
    }

    /// <summary>261217Cl 追加: 対称行列 t の固有値 (昇順) と、対応する正規直交の固有ベクトル (右手系)。有限でなければ ArgumentException。
    /// 成分の最大の絶対値で割ってから分解し、値を掛け戻す (巨大な有限の成分で対角の和があふれ、収束の判定が誤るのを防ぐ。I57-P P321)</summary>
    public static (double[] Values, Vec3d[] Axes) Eigen(SymmetricTensor3 t)
    {
        if (!t.IsFinite) throw new ArgumentException("The tensor is not finite.", nameof(t));
        var norm = new[] { t.XX, t.YY, t.ZZ, t.XY, t.XZ, t.YZ }.Max(Math.Abs);
        var scale = norm > 0 ? norm : 1;
        var a = new double[3, 3] { { t.XX / scale, t.XY / scale, t.XZ / scale }, { t.XY / scale, t.YY / scale, t.YZ / scale }, { t.XZ / scale, t.YZ / scale, t.ZZ / scale } };
        var v = new double[3, 3] { { 1, 0, 0 }, { 0, 1, 0 }, { 0, 0, 1 } };
        for (var sweep = 0; sweep < 64; sweep++)
        {
            var off = Math.Abs(a[0, 1]) + Math.Abs(a[0, 2]) + Math.Abs(a[1, 2]);
            var diag = Math.Abs(a[0, 0]) + Math.Abs(a[1, 1]) + Math.Abs(a[2, 2]);
            if (off == 0 || off <= 1e-17 * diag) break;
            foreach (var (p, q) in new[] { (0, 1), (0, 2), (1, 2) })
            {
                if (a[p, q] == 0) continue;
                // 回転角: tan 2θ = 2a_pq / (a_qq − a_pp)。小さい方の根 (Numerical Recipes の jacobi と同じ)
                var theta = (a[q, q] - a[p, p]) / (2 * a[p, q]);
                var tan = Math.Sign(theta) / (Math.Abs(theta) + Math.Sqrt(theta * theta + 1));
                if (theta == 0) tan = 1;
                var cos = 1 / Math.Sqrt(tan * tan + 1);
                var sin = tan * cos;
                for (var k = 0; k < 3; k++)
                {
                    var (akp, akq) = (a[k, p], a[k, q]);
                    (a[k, p], a[k, q]) = (cos * akp - sin * akq, sin * akp + cos * akq);
                }
                for (var k = 0; k < 3; k++)
                {
                    var (apk, aqk) = (a[p, k], a[q, k]);
                    (a[p, k], a[q, k]) = (cos * apk - sin * aqk, sin * apk + cos * aqk);
                }
                for (var k = 0; k < 3; k++)
                {
                    var (vkp, vkq) = (v[k, p], v[k, q]);
                    (v[k, p], v[k, q]) = (cos * vkp - sin * vkq, sin * vkp + cos * vkq);
                }
            }
        }
        var order = new[] { 0, 1, 2 };
        Array.Sort(order, (i, j) => a[i, i].CompareTo(a[j, j]));
        var values = order.Select(i => a[i, i] * scale).ToArray();
        var axes = order.Select(i => new Vec3d(v[0, i], v[1, i], v[2, i])).ToArray();
        if (Vec3d.Dot(Vec3d.Cross(axes[0], axes[1]), axes[2]) < 0) axes[2] = -axes[2]; // 右手系に
        return (values, axes);
    }

    /// <summary>261217Cl 追加: 直交座標の共分散 u (Å²) の確率 50 % の楕円体の 3 本の主軸の半軸のベクトル (長さ = scale·c₅₀·√λ、昇順)。
    /// 正定値でなければ false (描かない): 最小の固有値が最大の 10⁻¹² 倍以下 (負・丸めの範囲の 0 = 階数の不足。標本が 3 つ以下の区間など。3 次元の 50 % の楕円体の意味が無い。
    /// codex2 I56-P P300) か、有限でないとき</summary>
    public static bool TryHalfAxes(SymmetricTensor3 u, double scale, out Vec3d[] halfAxes)
    {
        halfAxes = [];
        if (!u.IsFinite || !(double.IsFinite(scale) && scale > 0)) return false;
        var (values, axes) = Eigen(u);
        var max = values[2];
        if (!(max > 0 && values[0] > 1e-12 * max)) return false;
        var half = new Vec3d[3];
        for (var k = 0; k < 3; k++)
        {
            half[k] = scale * Radius50 * Math.Sqrt(values[k]) * axes[k];
            if (!half[k].IsFinite) return false; // 尺度を掛けてあふれた
        }
        halfAxes = half;
        return true;
    }
}
