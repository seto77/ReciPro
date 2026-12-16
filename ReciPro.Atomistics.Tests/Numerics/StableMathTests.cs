using ReciPro.Atomistics.Numerics;

namespace ReciPro.Atomistics.Tests.Numerics;

/// <summary>261216Cl 追加 (M3): 安定な expm1。参照値は Python の Decimal (50 桁) で求めたもの。極小でも相対誤差で比べる (絶対の許容だと 0 を返しても通る。X2-D §2)</summary>
public class StableMathTests
{
    [Theory]
    [InlineData(-1e-18, -1e-18)]
    [InlineData(-1e-12, -9.999999999995e-13)]
    [InlineData(-1e-8, -9.99999995e-09)]
    [InlineData(-0.002, -0.001998001332666933)]
    [InlineData(-0.01, -0.009950166250831947)]
    [InlineData(-0.5, -0.3934693402873666)]
    [InlineData(1e-18, 1e-18)]
    [InlineData(1e-12, 1.0000000000005e-12)]
    [InlineData(1e-8, 1.000000005e-08)]
    [InlineData(0.002, 0.002002001334000267)]
    [InlineData(704.0, 5.537519389284594e305)] // 積を先に作ると ∞ (I16-D D44・I16-P P48)
    [InlineData(709.0, 8.218407461554972e307)]
    public void ExpM1IsAccurate(double x, double expected)
    {
        var actual = StableMath.ExpM1(x);
        var error = Math.Abs(actual - expected) / Math.Abs(expected);
        Assert.True(error <= 4 * Math.Pow(2, -53), $"expm1({x:R}) = {actual:R}, expected {expected:R}, relative error {error:E3}");
    }

    [Fact]
    public void ExpM1Limits()
    {
        Assert.Equal(0.0, StableMath.ExpM1(0));
        Assert.Equal(-1.0, StableMath.ExpM1(-800));
        Assert.Equal(double.PositiveInfinity, StableMath.ExpM1(800));
        Assert.Equal(double.PositiveInfinity, StableMath.ExpM1(double.PositiveInfinity));
        Assert.Equal(-1.0, StableMath.ExpM1(double.NegativeInfinity));
        Assert.True(double.IsNaN(StableMath.ExpM1(double.NaN)));
        Assert.Equal(5e-324, StableMath.ExpM1(5e-324));
    }
}
