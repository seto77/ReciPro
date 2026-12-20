using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Tests.Fixtures;

namespace ReciPro.Atomistics.Tests.Model;

/// <summary>261216Cl 追加: 単原子 FCC の超格子 (M1b)。原子の並びは X2-P §6.1 の順 (a/2 単位の整数座標で x+y+z が偶数、z が最も速い)。
/// 近接の殻と対の数は、核と独立に NumPy の全対で数えた値 (I1-P の 78・86 近接、19,500・21,500 対と一致)</summary>
public class FccLatticeTests
{
    /// <summary>261216Cl 追加: 静的 FCC の格子定数 a₀ (殻の解析式から。I1-P §1.3・X2-P §2.1)</summary>
    const double A0 = 5.276399659024653;

    [Fact] // 261216Cl 追加
    public void FccIdentity()
    {
        var fcc = FccLattice.Build(A0, 5, 5, 5);
        var p = fcc.PositionsA;
        Assert.Equal(500, p.Length);
        Assert.True(fcc.Cell.IsAxisAligned);
        Near.Relative(5 * A0, fcc.Cell.HeightsA.X, 1e-15, "L");

        // 並び: (x, y, z) = (0,0,0), (0,0,2), (0,0,4), …, (0,1,1), …, 最後は (9,9,8) (a/2 単位)
        var half = A0 / 2;
        Assert.Equal(new Vec3d(0, 0, 0), p[0]);
        Assert.Equal(new Vec3d(0, 0, 2 * half), p[1]);
        Assert.Equal(new Vec3d(0, 0, 8 * half), p[4]);
        Assert.Equal(new Vec3d(0, half, half), p[5]);
        Assert.Equal(new Vec3d(9 * half, 9 * half, 8 * half), p[499]);

        // すべてセルの中で、a/2 の格子点の上にあり、x+y+z が偶数。重複なし
        var seen = new HashSet<(int, int, int)>();
        foreach (var r in p)
        {
            var s = fcc.Cell.ToFractional(r);
            Assert.True(s.X >= 0 && s.X < 1 && s.Y >= 0 && s.Y < 1 && s.Z >= 0 && s.Z < 1, $"outside the cell: {s}");
            var k = ((int)Math.Round(r.X / half), (int)Math.Round(r.Y / half), (int)Math.Round(r.Z / half));
            Assert.True((r - half * new Vec3d(k.Item1, k.Item2, k.Item3)).Length < 1e-14, $"off the lattice: {r}");
            Assert.Equal(0, (k.Item1 + k.Item2 + k.Item3) & 1);
            Assert.True(seen.Add(k), $"duplicate {k}");
        }

        // 261216Cl 追加 (M1d): 500 個すべての ID の位置 (a/2 単位で x = i/50、y = (i/5) mod 10、z = 2(i mod 5) + (x + y) mod 2。X2-P §6.1 の順)
        for (var i = 0; i < 500; i++)
        {
            int x = i / 50, y = i / 5 % 10, z = 2 * (i % 5) + (x + y) % 2;
            Assert.True((p[i] - half * new Vec3d(x, y, z)).Length < 1e-14, $"ID {i}: {p[i]}");
        }

        // 同じ条件で作り直すと、ID・順序・位置が同じ
        Assert.Equal(p, FccLattice.Build(A0, 5, 5, 5).PositionsA);

        // 方向ごとに数の違う超格子: 4·2·3·4 = 96 原子、セルは diag(2a, 3a, 4a)
        var box = FccLattice.Build(A0, 2, 3, 4);
        Assert.Equal(96, box.PositionsA.Length);
        Near.Relative(24 * A0 * A0 * A0, box.Cell.VolumeA3, 1e-14, "V of 2x3x4");
    }

    [Fact] // 261216Cl 追加
    public void FccNeighbourShells()
    {
        var fcc = FccLattice.Build(A0, 5, 5, 5);
        var p = fcc.PositionsA;
        var s = Array.ConvertAll(p, r => fcc.Cell.ToFractional(r));
        double rc = 2.5 * 3.405, rList = rc + 0.3 * 3.405;
        int nc = 0, nList = 0, shell1 = 0, shell2 = 0, shell3 = 0, shell4 = 0;
        var shortest = double.PositiveInfinity;
        for (var i = 0; i < p.Length; i++)
            for (var j = i + 1; j < p.Length; j++)
            {
                var d = fcc.Cell.NearestImage(s[j] - s[i]).DisplacementA.Length / A0;
                shortest = Math.Min(shortest, d);
                if (d * A0 < rc) nc++;
                if (d * A0 < rList) nList++;
                if (Math.Abs(d - Math.Sqrt(0.5)) < 1e-9) shell1++;
                if (Math.Abs(d - 1) < 1e-9) shell2++;
                if (Math.Abs(d - Math.Sqrt(1.5)) < 1e-9) shell3++;
                if (Math.Abs(d - Math.Sqrt(2)) < 1e-9) shell4++;
            }
        // 殻の配位数 12・6・24・12 × N/2
        Assert.Equal((3000, 1500, 6000, 3000), (shell1, shell2, shell3, shell4));
        Near.Absolute(Math.Sqrt(0.5), shortest, 1e-14, "nearest neighbour / a");
        // 2.5σ の内側に 78 近接 (19,500 対)、r_list = 2.8σ の内側に 86 近接 (21,500 対)
        Assert.Equal(19500, nc);
        Assert.Equal(21500, nList);
    }

    [Fact] // 261216Cl 追加
    public void FccSizeValidation()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => FccLattice.Build(0, 5, 5, 5));
        Assert.Throws<ArgumentOutOfRangeException>(() => FccLattice.Build(-A0, 5, 5, 5));
        Assert.Throws<ArgumentOutOfRangeException>(() => FccLattice.Build(double.NaN, 5, 5, 5));
        Assert.Throws<ArgumentOutOfRangeException>(() => FccLattice.Build(double.PositiveInfinity, 5, 5, 5));
        Assert.Throws<ArgumentOutOfRangeException>(() => FccLattice.Build(A0, 0, 5, 5));
        Assert.Throws<ArgumentOutOfRangeException>(() => FccLattice.Build(A0, 5, -1, 5));
        Assert.Throws<ArgumentOutOfRangeException>(() => FccLattice.Build(A0, 1000, 1000, 1000)); // 4×10⁹ 原子
        // 261216Cl 追加 (M1d): 原子数が long も超える大きさ。以前は (2²¹)³ で 4n³ が 0 に戻り、(2³⁰)³ では原子 0 個の FCC を返した (codex2 I3-D R02・I3-P P03)
        foreach (var n in new[] { 1 << 21, 1 << 30, int.MaxValue })
            Assert.Throws<ArgumentOutOfRangeException>(() => FccLattice.Build(A0, n, n, n));

        // 幾何としては 1³〜5³ をすべて作れる。LJ に使えるか (2·r_list < min h) は力場の側で検査する (M1c)。
        // 3³ は min h = 15.829 Å < 2·r_list = 19.068 Å、4³ と 5³ は越える (X2-P §1.1)
        Assert.Equal(4, FccLattice.Build(A0, 1, 1, 1).PositionsA.Length);
        var twoRList = 2 * (2.5 + 0.3) * 3.405;
        Near.Relative(15.82919897707396, FccLattice.Build(A0, 3, 3, 3).Cell.MinHeightA, 1e-15, "3^3");
        Near.Relative(21.105598636098613, FccLattice.Build(A0, 4, 4, 4).Cell.MinHeightA, 1e-15, "4^3");
        Near.Relative(26.381998295123267, FccLattice.Build(A0, 5, 5, 5).Cell.MinHeightA, 1e-15, "5^3");
        Assert.True(FccLattice.Build(A0, 3, 3, 3).Cell.MinHeightA < twoRList);
        Assert.True(FccLattice.Build(A0, 4, 4, 4).Cell.MinHeightA > twoRList);
    }
}
