using ReciPro.Atomistics.Execution;
using ReciPro.Atomistics.Model;

namespace ReciPro.Atomistics.Tests.Execution;

/// <summary>261217Cl 追加 (V1b、codex2 I56-D D336・I56-P P294): クリックの当たり判定。行列は OpenTK の行ベクトルの規約 (M = World·View·Proj、行優先)。
/// 正射影・透視投影・回転・平行移動・拡大で、見えている球 (視線が最初に当たる表面が最も手前の球) を選ぶ</summary>
public class RayPickTests
{
    // 4×4 (行優先) の積 a·b
    static double[] Mul(double[] a, double[] b)
    {
        var c = new double[16];
        for (var i = 0; i < 4; i++)
            for (var j = 0; j < 4; j++)
                for (var k = 0; k < 4; k++) c[4 * i + j] += a[4 * i + k] * b[4 * k + j];
        return c;
    }

    static double[] Ortho(double l, double r, double b, double t, double n, double f) =>
        [2 / (r - l), 0, 0, 0, 0, 2 / (t - b), 0, 0, 0, 0, -2 / (f - n), 0, -(r + l) / (r - l), -(t + b) / (t - b), -(f + n) / (f - n), 1];

    static double[] Perspective(double l, double r, double b, double t, double n, double f) =>
        [2 * n / (r - l), 0, 0, 0, 0, 2 * n / (t - b), 0, 0, (r + l) / (r - l), (t + b) / (t - b), -(f + n) / (f - n), -1, 0, 0, -2 * f * n / (f - n), 0];

    static double[] LookAt(Vec3d eye, Vec3d target, Vec3d up)
    {
        var z = eye - target;
        z /= z.Length;
        var x = Vec3d.Cross(up, z);
        x /= x.Length;
        var y = Vec3d.Cross(z, x);
        return [x.X, y.X, z.X, 0, x.Y, y.Y, z.Y, 0, x.Z, y.Z, z.Z, 0, -Vec3d.Dot(x, eye), -Vec3d.Dot(y, eye), -Vec3d.Dot(z, eye), 1];
    }

    static double[] RotateY(double t) => [Math.Cos(t), 0, -Math.Sin(t), 0, 0, 1, 0, 0, Math.Sin(t), 0, Math.Cos(t), 0, 0, 0, 0, 1];

    static double[] RotateX(double t) => [1, 0, 0, 0, 0, Math.Cos(t), Math.Sin(t), 0, 0, -Math.Sin(t), Math.Cos(t), 0, 0, 0, 0, 1];

    /// <summary>点 p の正規化座標 (x, y)</summary>
    static (double X, double Y) Project(double[] m, Vec3d p)
    {
        double[] v = [p.X, p.Y, p.Z, 1];
        var c = new double[4];
        for (var j = 0; j < 4; j++)
            for (var k = 0; k < 4; k++) c[j] += v[k] * m[4 * k + j];
        return (c[0] / c[3], c[1] / c[3]);
    }

    static int Pick(double[] m, (double X, double Y) click, Vec3d[] centres, double[] radii)
    {
        var ray = RayPick.Ray(m, click.X, click.Y);
        Assert.NotNull(ray);
        return RayPick.Nearest(ray.Value.Near, ray.Value.Far, centres.Select(c => c.X).ToArray(), centres.Select(c => c.Y).ToArray(), centres.Select(c => c.Z).ToArray(), radii);
    }

    /// <summary>視点 (0, 0, 20) から原点を見る正射影・透視投影と、回転したワールドの行列の組</summary>
    static IEnumerable<double[]> Cameras()
    {
        var view = LookAt(new(0, 0, 20), Vec3d.Zero, new(0, 1, 0));
        foreach (var proj in new[] { Ortho(-8, 8, -6, 6, -1000, 1000), Perspective(-0.4, 0.4, -0.3, 0.3, 1, 1000), Ortho(-2, 3, -1, 2.75, -1000, 1000) })
            foreach (var world in new[] { RotateY(0), Mul(RotateY(-0.12), RotateX(0.09)), Mul(RotateY(1.1), RotateX(-0.7)) })
                yield return Mul(Mul(world, view), proj);
    }

    /// <summary>I56-D D336 の例 (視線の上で、小さい球 A の中心が手前でも、大きい球 C の表面が先に当たる): 中心の奥行きの順なら A、見えているのは C</summary>
    [Fact]
    public void BiggerSphereBehind_IsHitFirst()
    {
        var view = LookAt(new(0, 0, 20), Vec3d.Zero, new(0, 1, 0));
        var m = Mul(view, Ortho(-8, 8, -6, 6, -1000, 1000));
        Vec3d[] centres = [new(0, 0, 0.5), new(0, 0, 0)];
        Assert.Equal(1, Pick(m, (0, 0), centres, [0.25, 1.0]));
        Assert.Equal(0, Pick(m, (0, 0), centres, [0.25, 0.1])); // C が小さければ A
    }

    /// <summary>どの投影・回転でも、球の中心を投影した点をクリックするとその球。後ろに同じ大きさの球を並べても手前の球</summary>
    [Fact]
    public void ClickOnTheProjectedCentre_PicksTheFrontSphere()
    {
        var random = new Random(17);
        foreach (var m in Cameras())
        {
            var centres = Enumerable.Range(0, 60).Select(_ => new Vec3d(8 * random.NextDouble() - 4, 6 * random.NextDouble() - 3, 6 * random.NextDouble() - 3)).ToArray();
            var radii = Enumerable.Repeat(0.3, centres.Length).ToArray();
            for (var i = 0; i < centres.Length; i++)
            {
                var picked = Pick(m, Project(m, centres[i]), centres, radii);
                Assert.True(picked >= 0);
                // 選んだ球は、i の中心を通る視線に当たり、i より手前 (または i 自身)
                var ray = RayPick.Ray(m, Project(m, centres[i]).X, Project(m, centres[i]).Y)!.Value;
                var d = (ray.Far - ray.Near) / (ray.Far - ray.Near).Length;
                double Entry(int k)
                {
                    var oc = ray.Near - centres[k];
                    var b = Vec3d.Dot(d, oc);
                    return -b - Math.Sqrt(b * b - (oc.LengthSquared - 0.09));
                }
                Assert.True(Entry(picked) <= Entry(i) + 1e-9, $"picked {picked} behind {i}");
            }
        }
    }

    /// <summary>何も無い所のクリック・遠いクリップ面の先の球は −1</summary>
    [Fact]
    public void Blank_IsMinusOne()
    {
        var m = Mul(LookAt(new(0, 0, 20), Vec3d.Zero, new(0, 1, 0)), Ortho(-8, 8, -6, 6, 1, 30));
        Assert.Equal(-1, Pick(m, (0.9, 0.9), [new(0, 0, 0)], [1]));
        Assert.Equal(-1, Pick(m, (0, 0), [new(0, 0, -50)], [1])); // 視点から 70 (遠いクリップ面 30 の先)
        Assert.Equal(-1, Pick(m, (0, 0), [new(0, 0, 0)], [double.NaN]));
        Assert.Equal(-1, Pick(m, (0, 0), [new(0, 0, 0)], [0]));
    }

    /// <summary>同じ深さの球は ID の小さい方。近いクリップ面が球を切っていれば、その球の奥の面で比べる (I57-D D358・P322。I58-D D368)</summary>
    [Fact]
    public void TiesAndInside()
    {
        var m = Mul(LookAt(new(0, 0, 20), Vec3d.Zero, new(0, 1, 0)), Ortho(-8, 8, -6, 6, -1000, 1000));
        Assert.Equal(0, Pick(m, (0, 0), [new(0, 0, 0), new(0, 0, 0)], [1, 1]));
        var near = Mul(LookAt(new(0, 0, 20), Vec3d.Zero, new(0, 1, 0)), Ortho(-8, 8, -6, 6, 19.5, 100)); // 近いクリップ面は z = 0.5
        Assert.Equal(1, Pick(near, (0, 0), [new(0, 0, -5), new(0, 0, 0)], [1, 1]));
        // I57-P P322 の例: 近いクリップ面が A (中心は面から 0.5 奥、半径 1) を切ると、見えるのは A の奥の面 (t = 1.5)。B (中心 1.25 奥、半径 1) の表面 (t = 0.25) が先
        Assert.Equal(1, Pick(near, (0, 0), [new(0, 0, 0), new(0, 0, -0.75)], [1, 1]));
        // I57-D D358 の例 (近いクリップ面から A の中心は 0.4 奥・半径 1、B は 0.75 奥・半径 0.25): A の奥の面 t = 1.4、B の表面 t = 0.5 → B
        Assert.Equal(1, Pick(near, (0, 0), [new(0, 0, 0.1), new(0, 0, -0.25)], [1, 0.25]));
    }

    /// <summary>特異な行列・非有限の行列・長さの違う配列</summary>
    [Fact]
    public void Rejects()
    {
        Assert.Null(RayPick.Ray(new double[16], 0, 0));
        var bad = Ortho(-8, 8, -6, 6, -1000, 1000);
        bad[5] = double.NaN;
        Assert.Null(RayPick.Ray(bad, 0, 0));
        Assert.Throws<ArgumentException>(() => RayPick.Ray(new double[15], 0, 0));
        Assert.Throws<ArgumentException>(() => RayPick.Nearest(Vec3d.Zero, new(0, 0, 1), [0.0], [0.0, 1], [0.0], [1.0]));
    }

    [Fact]
    public void Normalized_UsesPixelCentres()
    {
        static void Near((double X, double Y) expected, (double X, double Y)? actual)
        {
            Assert.NotNull(actual);
            Assert.True(Math.Abs(expected.X - actual.Value.X) < 1e-15 && Math.Abs(expected.Y - actual.Value.Y) < 1e-15, $"{actual}");
        }
        Near((-1 + 1.0 / 400, 1 - 1.0 / 300), RayPick.Normalized(0, 0, 400, 300));
        Near((1 - 1.0 / 400, -1 + 1.0 / 300), RayPick.Normalized(399, 299, 400, 300));
        Assert.Null(RayPick.Normalized(0, 0, 0, 300));
    }
}
