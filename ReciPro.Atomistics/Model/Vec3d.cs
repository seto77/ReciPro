namespace ReciPro.Atomistics.Model;

/// <summary>261216Cl 追加: 倍精度の 3 次元ベクトル (直交座標 Å・分率座標・速度・力に共通)。
/// System.Numerics.Vector3 は単精度なので、力・積分・統計の原本には使わない</summary>
public readonly record struct Vec3d(double X, double Y, double Z)
{
    /// <summary>261216Cl 追加: 零ベクトル</summary>
    public static Vec3d Zero => default;

    public static Vec3d operator +(Vec3d a, Vec3d b) => new(a.X + b.X, a.Y + b.Y, a.Z + b.Z); // 261216Cl 追加
    public static Vec3d operator -(Vec3d a, Vec3d b) => new(a.X - b.X, a.Y - b.Y, a.Z - b.Z); // 261216Cl 追加
    public static Vec3d operator -(Vec3d a) => new(-a.X, -a.Y, -a.Z); // 261216Cl 追加
    public static Vec3d operator *(double s, Vec3d a) => new(s * a.X, s * a.Y, s * a.Z); // 261216Cl 追加
    public static Vec3d operator *(Vec3d a, double s) => new(s * a.X, s * a.Y, s * a.Z); // 261216Cl 追加
    public static Vec3d operator /(Vec3d a, double s) => new(a.X / s, a.Y / s, a.Z / s); // 261216Cl 追加

    /// <summary>261216Cl 追加: 内積</summary>
    public static double Dot(Vec3d a, Vec3d b) => a.X * b.X + a.Y * b.Y + a.Z * b.Z;

    /// <summary>261216Cl 追加: 外積 a × b</summary>
    public static Vec3d Cross(Vec3d a, Vec3d b) => new(a.Y * b.Z - a.Z * b.Y, a.Z * b.X - a.X * b.Z, a.X * b.Y - a.Y * b.X);

    /// <summary>261216Cl 追加: 長さの二乗</summary>
    public double LengthSquared => X * X + Y * Y + Z * Z;

    /// <summary>261216Cl 追加: 長さ</summary>
    public double Length => Math.Sqrt(LengthSquared);

    /// <summary>261216Cl 追加: 3 成分とも有限か</summary>
    public bool IsFinite => double.IsFinite(X) && double.IsFinite(Y) && double.IsFinite(Z);
}

/// <summary>261216Cl 追加: 整数の 3 つ組 (周期像の番号・超格子の整数並進・超格子の倍率)。足し引きは桁あふれを例外にする (周期像の番号を黙って壊さない)</summary>
public readonly record struct Int3(int X, int Y, int Z)
{
    public static Int3 operator +(Int3 a, Int3 b) => checked(new(a.X + b.X, a.Y + b.Y, a.Z + b.Z)); // 261216Cl 追加
    public static Int3 operator -(Int3 a, Int3 b) => checked(new(a.X - b.X, a.Y - b.Y, a.Z - b.Z)); // 261216Cl 追加

    /// <summary>261216Cl 追加: 実数のベクトルとして</summary>
    public Vec3d AsVec3d => new(X, Y, Z);
}
