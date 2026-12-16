namespace ReciPro.Atomistics.Model;

/// <summary>261216Cl 追加: 倍精度の 3×3 行列。成分 Mrc は r 行 c 列。
/// ⚠ 取り違えを防ぐため、作るときは <see cref="FromColumns"/> か <see cref="FromRows"/> で向きを明示する (位置の引数だけのコンストラクタは置かない)。
/// セル行列は列ベクトルの規約 (H = [a b c]、r = H·s)</summary>
public readonly record struct Matrix3d
{
    public double M00 { get; private init; } // 261216Cl 追加
    public double M01 { get; private init; } // 261216Cl 追加
    public double M02 { get; private init; } // 261216Cl 追加
    public double M10 { get; private init; } // 261216Cl 追加
    public double M11 { get; private init; } // 261216Cl 追加
    public double M12 { get; private init; } // 261216Cl 追加
    public double M20 { get; private init; } // 261216Cl 追加
    public double M21 { get; private init; } // 261216Cl 追加
    public double M22 { get; private init; } // 261216Cl 追加

    /// <summary>261216Cl 追加: 列ベクトル c0・c1・c2 を並べた行列 [c0 c1 c2]</summary>
    public static Matrix3d FromColumns(Vec3d c0, Vec3d c1, Vec3d c2) => new()
    {
        M00 = c0.X, M01 = c1.X, M02 = c2.X,
        M10 = c0.Y, M11 = c1.Y, M12 = c2.Y,
        M20 = c0.Z, M21 = c1.Z, M22 = c2.Z,
    };

    /// <summary>261216Cl 追加: 行ベクトル r0・r1・r2 を積んだ行列</summary>
    public static Matrix3d FromRows(Vec3d r0, Vec3d r1, Vec3d r2) => new()
    {
        M00 = r0.X, M01 = r0.Y, M02 = r0.Z,
        M10 = r1.X, M11 = r1.Y, M12 = r1.Z,
        M20 = r2.X, M21 = r2.Y, M22 = r2.Z,
    };

    /// <summary>261216Cl 追加: 対角行列</summary>
    public static Matrix3d Diagonal(double d0, double d1, double d2) => new() { M00 = d0, M11 = d1, M22 = d2 };

    /// <summary>261216Cl 追加: 単位行列</summary>
    public static Matrix3d Identity => Diagonal(1, 1, 1);

    /// <summary>261216Cl 追加: 第 0 列 (セル行列なら a 軸)</summary>
    public Vec3d Column0 => new(M00, M10, M20);
    /// <summary>261216Cl 追加: 第 1 列 (セル行列なら b 軸)</summary>
    public Vec3d Column1 => new(M01, M11, M21);
    /// <summary>261216Cl 追加: 第 2 列 (セル行列なら c 軸)</summary>
    public Vec3d Column2 => new(M02, M12, M22);

    /// <summary>261216Cl 追加: 行列式</summary>
    public double Determinant => M00 * (M11 * M22 - M12 * M21) - M01 * (M10 * M22 - M12 * M20) + M02 * (M10 * M21 - M11 * M20);

    /// <summary>261216Cl 追加: 転置</summary>
    public Matrix3d Transpose() => FromColumns(new(M00, M01, M02), new(M10, M11, M12), new(M20, M21, M22));

    /// <summary>261216Cl 追加: 逆行列 (余因子 / 行列式)。行列式が 0 や非有限なら例外</summary>
    public Matrix3d Inverse()
    {
        var det = Determinant;
        if (!(double.IsFinite(det) && det != 0)) throw new InvalidOperationException($"Matrix is singular or not finite (det = {det}).");
        var r = 1 / det;
        return new()
        {
            M00 = (M11 * M22 - M12 * M21) * r, M01 = (M02 * M21 - M01 * M22) * r, M02 = (M01 * M12 - M02 * M11) * r,
            M10 = (M12 * M20 - M10 * M22) * r, M11 = (M00 * M22 - M02 * M20) * r, M12 = (M02 * M10 - M00 * M12) * r,
            M20 = (M10 * M21 - M11 * M20) * r, M21 = (M01 * M20 - M00 * M21) * r, M22 = (M00 * M11 - M01 * M10) * r,
        };
    }

    /// <summary>261216Cl 追加: 9 成分とも有限か</summary>
    public bool IsFinite => double.IsFinite(M00) && double.IsFinite(M01) && double.IsFinite(M02)
        && double.IsFinite(M10) && double.IsFinite(M11) && double.IsFinite(M12)
        && double.IsFinite(M20) && double.IsFinite(M21) && double.IsFinite(M22);

    public static Vec3d operator *(Matrix3d m, Vec3d v) => new( // 261216Cl 追加
        m.M00 * v.X + m.M01 * v.Y + m.M02 * v.Z,
        m.M10 * v.X + m.M11 * v.Y + m.M12 * v.Z,
        m.M20 * v.X + m.M21 * v.Y + m.M22 * v.Z);

    public static Matrix3d operator *(Matrix3d a, Matrix3d b) => FromColumns(a * b.Column0, a * b.Column1, a * b.Column2); // 261216Cl 追加

    public static Matrix3d operator *(double s, Matrix3d m) => FromColumns(s * m.Column0, s * m.Column1, s * m.Column2); // 261216Cl 追加
}
