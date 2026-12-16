namespace ReciPro.Atomistics.Tests.Fixtures;

/// <summary>261216Cl 追加: 数値の一致の判定 (丸め誤差の範囲で判定し、ビット一致は求めない)</summary>
internal static class Near
{
    /// <summary>261216Cl 追加: 相対誤差 |actual − expected| ≤ tolerance·|expected|。expected がゼロなら使わない (絶対誤差の <see cref="Absolute"/> を使う)</summary>
    public static void Relative(double expected, double actual, double tolerance, string? what = null)
    {
        Assert.True(double.IsFinite(actual), $"{what}: not finite ({actual})");
        var error = Math.Abs(actual - expected) / Math.Abs(expected);
        Assert.True(error <= tolerance, $"{what}: expected {expected:R}, actual {actual:R}, relative error {error:E3} > {tolerance:E1}");
    }

    /// <summary>261216Cl 追加: 絶対誤差 |actual − expected| ≤ tolerance</summary>
    public static void Absolute(double expected, double actual, double tolerance, string? what = null)
    {
        Assert.True(double.IsFinite(actual), $"{what}: not finite ({actual})");
        var error = Math.Abs(actual - expected);
        Assert.True(error <= tolerance, $"{what}: expected {expected:R}, actual {actual:R}, absolute error {error:E3} > {tolerance:E1}");
    }
}
