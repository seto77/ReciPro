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

    /// <summary>261216Cl 追加 (M4、codex2 I20-P P69 §1.3): 安定な log1p。参照値は mpmath (50 桁)。許容は相対 8u (I20-P の初期の許容)</summary>
    [Theory]
    [InlineData(1e-18, 1.000000000000000071e-18)]
    [InlineData(-1e-18, -1.000000000000000072e-18)]
    [InlineData(1e-12, 9.9999999999949997989e-13)]
    [InlineData(-1e-12, -1.0000000000004999799e-12)]
    [InlineData(1e-8, 9.9999999500000005426e-9)]
    [InlineData(-1e-8, -1.0000000050000000543e-8)]
    [InlineData(0.002, 0.0019980026626730560598)]
    [InlineData(-0.002, -0.0020020026706730773934)]
    [InlineData(-0.5, -0.69314718055994530942)]
    [InlineData(-0.9999999999999998, -36.04365338911715609)] // −1 + 2⁻⁵²
    [InlineData(3.0, 1.3862943611198906188)]
    [InlineData(1e300, 690.77552789821370526)]
    public void LogP1IsAccurate(double x, double expected)
    {
        var actual = StableMath.LogP1(x);
        var error = Math.Abs(actual - expected) / Math.Abs(expected);
        Assert.True(error <= 8 * Math.Pow(2, -53), $"log1p({x:R}) = {actual:R}, expected {expected:R}, relative error {error:E3}");
    }

    /// <summary>261216Cl 追加 (M4): log1p の端 (−1 は −∞、−1 より小さい・NaN は NaN、+∞ は +∞、極小はそのまま)</summary>
    [Fact]
    public void LogP1Limits()
    {
        Assert.Equal(0.0, StableMath.LogP1(0));
        Assert.Equal(double.NegativeInfinity, StableMath.LogP1(-1));
        Assert.True(double.IsNaN(StableMath.LogP1(-2)));
        Assert.True(double.IsNaN(StableMath.LogP1(double.NaN)));
        Assert.Equal(double.PositiveInfinity, StableMath.LogP1(double.PositiveInfinity));
        Assert.Equal(5e-324, StableMath.LogP1(5e-324));
        Assert.Equal(-5e-324, StableMath.LogP1(-5e-324));
    }
}
