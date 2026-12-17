using ReciPro.Atomistics.Execution;
using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Runs;

namespace ReciPro.Atomistics.Tests.Execution;

/// <summary>261217Cl 追加 (V1b): 確率楕円体の主軸 (3×3 の対称行列の固有分解・50 % の係数・分率から直交座標への写し)</summary>
public class ProbabilityEllipsoidTests
{
    static void Close(double expected, double actual, double tolerance = 1e-12) =>
        Assert.True(Math.Abs(expected - actual) <= tolerance * Math.Max(1, Math.Abs(expected)), $"expected {expected:R}, actual {actual:R}");

    static Matrix3d Rotation(double ax, double ay, double az)
    {
        static Matrix3d X(double t) => Matrix3d.FromRows(new(1, 0, 0), new(0, Math.Cos(t), -Math.Sin(t)), new(0, Math.Sin(t), Math.Cos(t)));
        static Matrix3d Y(double t) => Matrix3d.FromRows(new(Math.Cos(t), 0, Math.Sin(t)), new(0, 1, 0), new(-Math.Sin(t), 0, Math.Cos(t)));
        static Matrix3d Z(double t) => Matrix3d.FromRows(new(Math.Cos(t), -Math.Sin(t), 0), new(Math.Sin(t), Math.Cos(t), 0), new(0, 0, 1));
        return Z(az) * Y(ay) * X(ax);
    }

    static SymmetricTensor3 Tensor(Matrix3d m) => new(m.M00, m.M11, m.M22, m.M01, m.M02, m.M12);

    static Matrix3d Full(SymmetricTensor3 t) => Matrix3d.FromRows(new(t.XX, t.XY, t.XZ), new(t.XY, t.YY, t.YZ), new(t.XZ, t.YZ, t.ZZ));

    /// <summary>Σλ e eᵀ で元に戻り、主軸は正規直交で右手系</summary>
    static void Reconstructs(SymmetricTensor3 t, double tolerance = 1e-13)
    {
        var (values, axes) = ProbabilityEllipsoid.Eigen(t);
        Assert.True(values[0] <= values[1] && values[1] <= values[2]);
        for (var i = 0; i < 3; i++)
            for (var j = 0; j < 3; j++)
                Close(i == j ? 1 : 0, Vec3d.Dot(axes[i], axes[j]), 1e-13);
        Close(1, Vec3d.Dot(Vec3d.Cross(axes[0], axes[1]), axes[2]), 1e-13);
        var full = Full(t);
        var scale = Math.Max(Math.Abs(values[0]), Math.Abs(values[2]));
        for (var k = 0; k < 3; k++)
        {
            var mv = full * axes[k];
            var lv = values[k] * axes[k];
            Assert.True((mv - lv).Length <= tolerance * scale, $"axis {k}: |Ue − λe| = {(mv - lv).Length:R}");
        }
    }

    [Fact]
    public void Radius50_IsTheMedianOfChiSquaredWithThreeDegrees()
    {
        // P(χ²₃ ≤ x) = erf(√(x/2)) − √(2x/π)·exp(−x/2)
        static double Erf(double z)
        {
            double sum = 0, term = z;
            for (var n = 0; n < 60; n++)
            {
                sum += term / (2 * n + 1);
                term *= -z * z / (n + 1);
            }
            return 2 / Math.Sqrt(Math.PI) * sum;
        }
        var x = ProbabilityEllipsoid.Radius50 * ProbabilityEllipsoid.Radius50;
        Close(0.5, Erf(Math.Sqrt(x / 2)) - Math.Sqrt(2 * x / Math.PI) * Math.Exp(-x / 2), 1e-14);
    }

    [Fact]
    public void Eigen_Diagonal_SortsAscending()
    {
        var (values, axes) = ProbabilityEllipsoid.Eigen(new SymmetricTensor3(3, 1, 2, 0, 0, 0));
        Assert.Equal([1.0, 2.0, 3.0], values);
        Close(1, Math.Abs(axes[0].Y));
        Close(1, Math.Abs(axes[1].Z));
        Close(1, Math.Abs(axes[2].X));
    }

    [Theory]
    [InlineData(0.01, 0.02, 0.03, 0.3, -0.7, 1.1)]
    [InlineData(1e-4, 1e-2, 1.0, 2.0, 0.4, -0.2)]
    [InlineData(0.02, 0.02, 0.05, 0.9, 0.1, 0.5)] // 2 つが縮退
    [InlineData(0.02, 0.02, 0.02, 0.9, 0.1, 0.5)] // 等方
    [InlineData(1e-30, 2e-30, 3e-30, 0.2, 0.3, 0.4)] // 尺度に依らない
    public void Eigen_RotatedDiagonal_RecoversValuesAndAxes(double l0, double l1, double l2, double ax, double ay, double az)
    {
        var r = Rotation(ax, ay, az);
        var t = Tensor(r * Matrix3d.Diagonal(l0, l1, l2) * r.Transpose());
        var (values, _) = ProbabilityEllipsoid.Eigen(t);
        var expected = new[] { l0, l1, l2 }.Order().ToArray();
        for (var k = 0; k < 3; k++) Assert.True(Math.Abs(expected[k] - values[k]) <= 1e-13 * l2, $"value {k}: {values[k]:R} vs {expected[k]:R}"); // 誤差は最大の固有値の尺度
        Reconstructs(t);
    }

    [Fact]
    public void Eigen_RandomTensors_Reconstruct()
    {
        var random = new Random(20261217);
        for (var trial = 0; trial < 500; trial++)
        {
            double R() => 2 * random.NextDouble() - 1;
            Reconstructs(new SymmetricTensor3(R(), R(), R(), R(), R(), R()));
        }
    }

    [Fact]
    public void Eigen_NonFinite_Throws() =>
        Assert.Throws<ArgumentException>(() => ProbabilityEllipsoid.Eigen(new SymmetricTensor3(1, double.NaN, 1, 0, 0, 0)));

    [Fact]
    public void TryHalfAxes_LengthsAreScaledRadius50()
    {
        var r = Rotation(0.4, -0.3, 0.8);
        var u = Tensor(r * Matrix3d.Diagonal(0.01, 0.04, 0.09) * r.Transpose());
        Assert.True(ProbabilityEllipsoid.TryHalfAxes(u, 2, out var half));
        Close(2 * ProbabilityEllipsoid.Radius50 * 0.1, half[0].Length);
        Close(2 * ProbabilityEllipsoid.Radius50 * 0.2, half[1].Length);
        Close(2 * ProbabilityEllipsoid.Radius50 * 0.3, half[2].Length);
        // 主軸の端は楕円体 xᵀU⁻¹x = (2c₅₀)² の上
        var inverse = Full(u).Inverse();
        foreach (var h in half) Close(4 * ProbabilityEllipsoid.Radius50 * ProbabilityEllipsoid.Radius50, Vec3d.Dot(h, inverse * h), 1e-12);
    }

    [Theory]
    [InlineData(-0.01, 0.02, 0.03)] // 負の固有値
    [InlineData(0, 0, 0)] // 0
    [InlineData(-0.01, -0.02, -0.03)]
    public void TryHalfAxes_NotPositive_IsRejected(double l0, double l1, double l2)
    {
        Assert.False(ProbabilityEllipsoid.TryHalfAxes(new SymmetricTensor3(l0, l1, l2, 0, 0, 0), 1, out var half));
        Assert.Empty(half);
    }

    /// <summary>階数の不足 (丸めの範囲の負・0・極端に細い) は描かない (I56-P P300)。細くても 10⁻¹² 倍を超えれば描く</summary>
    [Theory]
    [InlineData(-1e-16)]
    [InlineData(0)]
    [InlineData(4e-14)]
    public void TryHalfAxes_RankDeficient_IsRejected(double smallest) =>
        Assert.False(ProbabilityEllipsoid.TryHalfAxes(new SymmetricTensor3(0.04, smallest, 0.01, 0, 0, 0), 1, out _));

    /// <summary>261217Cl 追加 (I57-P P321): 成分は有限でも対角の和があふれる尺度。固有値 0・8e307・1.6e308 を求め、階数の不足として描かない</summary>
    [Fact]
    public void Eigen_HugeFiniteTensor_IsNormalized()
    {
        const double k = 8e307;
        var t = new SymmetricTensor3(k, k, k, k, 0, 0);
        var (values, _) = ProbabilityEllipsoid.Eigen(t);
        Assert.True(Math.Abs(values[0]) <= 1e-12 * k);
        Assert.Equal(k, values[1], k * 1e-12);
        Assert.Equal(2 * k, values[2], 2 * k * 1e-12);
        Assert.False(ProbabilityEllipsoid.TryHalfAxes(t, 1, out _));
    }

    [Fact]
    public void TryHalfAxes_ThinButFull_IsDrawn() =>
        Assert.True(ProbabilityEllipsoid.TryHalfAxes(new SymmetricTensor3(0.04, 1e-12, 0.01, 0, 0, 0), 1, out _));

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(double.PositiveInfinity)]
    public void TryHalfAxes_BadScale_IsRejected(double scale) =>
        Assert.False(ProbabilityEllipsoid.TryHalfAxes(new SymmetricTensor3(0.01, 0.01, 0.01, 0, 0, 0), scale, out _));

    [Fact]
    public void ToCartesian_MatchesHCHt()
    {
        var c = new SymmetricTensor3(1e-4, 2e-4, 3e-4, 0.5e-4, -0.2e-4, 0.1e-4);
        Assert.Equal(26.0 * 26.0 * c, ProbabilityEllipsoid.ToCartesian(c, Matrix3d.Diagonal(26, 26, 26)), new TensorComparer()); // 立方: a²C
        var h = Matrix3d.FromColumns(new(26, 0, 0), new(1.5, 25, 0), new(-0.7, 2.1, 27));
        var expected = h * Full(c) * h.Transpose();
        var u = ProbabilityEllipsoid.ToCartesian(c, h);
        Assert.Equal(Tensor(expected), u, new TensorComparer());
    }

    sealed class TensorComparer : IEqualityComparer<SymmetricTensor3>
    {
        static bool Near(double a, double b) => Math.Abs(a - b) <= 1e-14 * Math.Max(1e-3, Math.Abs(a));
        public bool Equals(SymmetricTensor3 a, SymmetricTensor3 b) =>
            Near(a.XX, b.XX) && Near(a.YY, b.YY) && Near(a.ZZ, b.ZZ) && Near(a.XY, b.XY) && Near(a.XZ, b.XZ) && Near(a.YZ, b.YZ);
        public int GetHashCode(SymmetricTensor3 t) => 0;
    }
}
