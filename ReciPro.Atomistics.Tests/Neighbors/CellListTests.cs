using ReciPro.Atomistics.Forces;
using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Neighbors;
using ReciPro.Atomistics.Tests.Fixtures;

namespace ReciPro.Atomistics.Tests.Neighbors;

/// <summary>261216Cl 追加 (M2b): cell list で作った近接リストが、全対で作った近接リストと順まで同じであること (各軸のビンが 1・2・3・多数、
/// 周期の隣の重複除去、ビンの境界と負の微小値の座標、遠い座標、斜め・回転・悪条件のセル、セルの変化、疎な系のビンの上限、乱数の歩み)。
/// 試験の案は codex2 I1-D・X2-D §7.5</summary>
public class CellListTests
{
    static readonly LennardJonesTS Ar = new(LennardJonesScale.Argon);
    static readonly LennardJonesTS Reduced = new(new LennardJonesScale(1, 1, 1)); // r_c = 2.5 Å
    const double A0 = 5.276399659024653;
    static readonly double ArSkin = 0.3 * LennardJonesScale.Argon.SigmaA;
    const double A = 2097156.0825829045, K = 2097152;

    static List<(int, int)> PairsOf(in NeighborView view)
    {
        var pairs = new List<(int, int)>();
        for (var k = 0; k < view.First.Length; k++) pairs.Add((view.First[k], view.Second[k]));
        return pairs;
    }

    /// <summary>全対と cell list で作り (Prepare して Discard)、対の一覧が順まで同じことを確かめる。返り値は cell list のリスト (ビンの数を見るため) と対の数</summary>
    static (VerletList Cells, int Pairs) AssertSameAsAllPairs(double cutoffA, double skinA, Cell cell, double[] x, double[] y, double[] z, string what)
    {
        var input = new ForceInput(cell, x, y, z);
        var all = new VerletList(cutoffA, skinA, NeighborBuildMethod.AllPairs);
        var cells = new VerletList(cutoffA, skinA, NeighborBuildMethod.CellList);
        var expected = PairsOf(all.Prepare(input, 0));
        var actual = PairsOf(cells.Prepare(input, 0));
        Assert.False(all.LastBuildUsedCellList);
        Assert.True(cells.LastBuildUsedCellList);
        Assert.True(expected.SequenceEqual(actual), $"{what}: {expected.Count} pairs by all pairs, {actual.Count} by the cell list, bins {cells.LastBinCounts}");
        for (var k = 1; k < actual.Count; k++) Assert.True(actual[k - 1].CompareTo(actual[k]) < 0, $"{what}: order at {k}"); // 厳密な辞書順 (重複なし)
        all.Discard();
        cells.Discard();
        return (cells, actual.Count);
    }

    static (double[] X, double[] Y, double[] Z) Split(IReadOnlyList<Vec3d> positions)
        => (positions.Select(p => p.X).ToArray(), positions.Select(p => p.Y).ToArray(), positions.Select(p => p.Z).ToArray());

    /// <summary>セルの中に一様に散らした原子 (分率座標を乱数で選ぶ)</summary>
    static (double[] X, double[] Y, double[] Z) RandomGas(Cell cell, int count, Random random)
        => Split(Enumerable.Range(0, count).Select(_ => cell.H * new Vec3d(random.NextDouble(), random.NextDouble(), random.NextDouble())).ToList());

    /// <summary>既定の FCC 500 (一辺 26.4 Å、r_list 9.53 Å) は各軸 2 ビン。Auto は全対 (候補が減らない)、強制した cell list も 21,500 対で全対と同じ。
    /// 2 ビンの軸は −1 と +1 が同じビンなので、重複を除かなければ対が 2 度入る</summary>
    [Fact] // 261216Cl 追加
    public void TwoBinsPerAxis()
    {
        var fcc = FccLattice.Build(A0, 5, 5, 5);
        var (x, y, z) = Split(fcc.PositionsA);
        var (cells, pairs) = AssertSameAsAllPairs(Ar.CutoffA, ArSkin, fcc.Cell, x, y, z, "FCC 500");
        Assert.Equal((2, 2, 2), cells.LastBinCounts);
        Assert.Equal(21_500, pairs);
        var auto = new VerletList(Ar.CutoffA, ArSkin);
        auto.Prepare(new ForceInput(fcc.Cell, x, y, z), 0);
        Assert.Equal(NeighborBuildMethod.Auto, auto.Method);
        Assert.False(auto.LastBuildUsedCellList);
        auto.Discard();
    }

    /// <summary>軸ごとに 1・2・3 ビン (一辺 5.60000000001 Å は 2(r_list + E) にごく近く 1 ビン、5.7 Å は 2、8.5 Å は 3)。軸の順を入れ替えても同じ。
    /// 1 ビンの一辺は、分率座標 ≈ 1 の原子でも作れる (2·reach ≈ 5.6000000000058 Å &lt; 幅) が、ビンの幅の式は ½ を超える範囲 (&lt; 5.600000000017 Å)</summary>
    [Theory] // 261216Cl 追加
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void OneTwoThreeBins(int rotate)
    {
        double[] lengths = [5.60000000001, 5.7, 8.5];
        var l = Enumerable.Range(0, 3).Select(k => lengths[(k + rotate) % 3]).ToArray();
        var cell = Cell.Create(Matrix3d.Diagonal(l[0], l[1], l[2]));
        var (x, y, z) = RandomGas(cell, 80, new Random(2612160 + rotate));
        var (cells, pairs) = AssertSameAsAllPairs(Reduced.CutoffA, 0.3, cell, x, y, z, $"rotate {rotate}");
        int[] expected = [1, 2, 3];
        Assert.Equal((expected[rotate], expected[(1 + rotate) % 3], expected[(2 + rotate) % 3]), cells.LastBinCounts);
        Assert.True(pairs > 0);
    }

    /// <summary>ビンの数の境目: 一辺 3·r_list = 8.4 Å ちょうどは 2 ビン (幅 r_list のビンでは、真の距離が r_list + E の対を隣のビンの外に置きうる)、わずかに広げると 3 ビン。
    /// 判定の規約を固定する試験 (余裕の向きを逆にすると 8.4 Å で 3 になる)</summary>
    [Theory] // 261216Cl 追加
    [InlineData(8.4, 2)]
    [InlineData(8.4000001, 3)]
    [InlineData(11.2, 3)]
    [InlineData(11.2000001, 4)]
    public void BinCountAtTheBoundary(double length, int bins)
    {
        var cell = Cell.Create(Matrix3d.Diagonal(length, length, length));
        var (x, y, z) = RandomGas(cell, 40, new Random(26121611));
        var (cells, _) = AssertSameAsAllPairs(Reduced.CutoffA, 0.3, cell, x, y, z, $"L = {length}");
        Assert.Equal((bins, bins, bins), cells.LastBinCounts);
    }

    /// <summary>ビンの境界の上・1 ulp の両側・負の微小値 (折り返すと 1.0 に丸まり、最後のビンへ)・面の上の座標。一辺 12 Å は各軸 4 ビン (幅 3 Å)</summary>
    [Fact] // 261216Cl 追加
    public void PositionsOnBinEdges()
    {
        var cell = Cell.Create(Matrix3d.Diagonal(12, 12, 12));
        double[] edges = [0, -0.0, -1e-17, -1e-300, 3, Math.BitDecrement(3), Math.BitIncrement(3), 6, Math.BitDecrement(6), 9, 12, Math.BitDecrement(12), 0.2, 2.8, 5.8, 8.8, 11.8];
        var positions = new List<Vec3d>();
        var random = new Random(26121612);
        for (var k = 0; k < 400; k++) positions.Add(new(edges[random.Next(edges.Length)], edges[random.Next(edges.Length)], edges[random.Next(edges.Length)]));
        positions = positions.Distinct().ToList(); // 同じ座標の対は数えるが、LJ の評価はしないので重なりは問わない
        var (x, y, z) = Split(positions);
        var (cells, pairs) = AssertSameAsAllPairs(Reduced.CutoffA, 0.3, cell, x, y, z, "edges");
        Assert.Equal((4, 4, 4), cells.LastBinCounts);
        Assert.True(pairs > 1000);
    }

    /// <summary>原子数が多い系で Auto が cell list を選び、乱数の歩みの間、全対で作るリストと同じ判定・同じ一覧 (FCC 2048、一辺 42.2 Å で各軸 4 ビン)。
    /// LJ の評価も全対と丸めの範囲で一致</summary>
    [Fact] // 261216Cl 追加
    public void CellListMatchesAllPairsAlongARandomWalk()
    {
        var fcc = FccLattice.Build(A0, 8, 8, 8);
        var cell = fcc.Cell;
        var (x, y, z) = Split(fcc.PositionsA);
        var auto = new VerletList(Ar.CutoffA, ArSkin);
        var all = new VerletList(Ar.CutoffA, ArSkin, NeighborBuildMethod.AllPairs);
        var random = new Random(26121613);
        var length = cell.H.M00;
        int rebuilds = 0, reuses = 0;
        for (var step = 0; step < 10; step++)
        {
            if (step > 0)
                for (var i = 0; i < x.Length; i++)
                {
                    x[i] = Wrap(x[i] + 0.15 * (2 * random.NextDouble() - 1));
                    y[i] = Wrap(y[i] + 0.15 * (2 * random.NextDouble() - 1));
                    z[i] = Wrap(z[i] + 0.15 * (2 * random.NextDouble() - 1));
                }
            var input = new ForceInput(cell, x, y, z);
            var view = auto.Prepare(input, step);
            var reference = all.Prepare(input, step);
            Assert.Equal(all.PreparedRebuild, auto.PreparedRebuild);
            if (auto.PreparedRebuild)
            {
                rebuilds++;
                Assert.True(auto.LastBuildUsedCellList);
                Assert.Equal((4, 4, 4), auto.LastBinCounts);
            }
            else reuses++;
            Assert.True(PairsOf(reference).SequenceEqual(PairsOf(view)), $"step {step}");
            var n = x.Length;
            double[] f = new double[3 * n], g = new double[3 * n];
            var r1 = Ar.Evaluate(input, view, new ForceOutput(f.AsSpan(0, n), f.AsSpan(n, n), f.AsSpan(2 * n, n)));
            var r2 = Ar.Evaluate(input, NeighborView.AllPairs, new ForceOutput(g.AsSpan(0, n), g.AsSpan(n, n), g.AsSpan(2 * n, n)));
            Assert.Equal(r2.PairsWithinCutoff, r1.PairsWithinCutoff);
            Near.Relative(r2.PotentialEv, r1.PotentialEv, 1e-12, $"step {step} U");
            auto.Commit();
            all.Commit();
        }
        Assert.True(rebuilds >= 2 && reuses >= 2, $"rebuilds {rebuilds}, reuses {reuses}");

        double Wrap(double v) => v < 0 ? v + length : v >= length ? v - length : v;
    }

    /// <summary>斜め・回転・ユニモジュラーで歪めた基底・悪条件 (反例 ②) のセル、折り返さない遠い座標 (分率 10³ まで) で、cell list と全対が同じ一覧。
    /// 乱数のセルと座標を 40 通り。少なくとも一部は各軸 3 ビン以上</summary>
    [Fact] // 261216Cl 追加
    public void GeneralCellsAndFarCoordinates()
    {
        var random = new Random(26121614);
        int manyBins = 0, rejected = 0;
        for (var trial = 0; trial < 40; trial++)
        {
            Matrix3d h = (trial % 4) switch
            {
                0 => Matrix3d.FromColumns(new(14 + 6 * random.NextDouble(), 0, 0), new(3 * random.NextDouble(), 13 + 6 * random.NextDouble(), 0), new(-2 * random.NextDouble(), 2 * random.NextDouble(), 12 + 6 * random.NextDouble())),
                1 => Rotation(random) * Matrix3d.Diagonal(12 + 8 * random.NextDouble(), 12 + 8 * random.NextDouble(), 12 + 8 * random.NextDouble()),
                2 => Matrix3d.FromColumns(new(30, 0, 0), new(30 * random.Next(-1, 2), 30, 0), new(30 * random.Next(-1, 2), 30 * random.Next(-1, 2), 30)), // 幅 ≥ 30/√6 Å
                _ => Matrix3d.FromColumns(new(A, K, K), new(K, A, K), new(K, K, A)),
            };
            var cell = Cell.Create(h);
            var count = trial % 4 == 3 ? 60 : 150;
            var (x, y, z) = RandomGas(cell, count, random);
            var far = trial % 3 == 0 ? 0 : trial % 3 == 1 ? 1 : 1000;
            for (var i = 0; i < count; i++)
            {
                var shift = h * new Vec3d(random.Next(-far, far + 1), random.Next(-far, far + 1), random.Next(-far, far + 1));
                (x[i], y[i], z[i]) = (x[i] + shift.X, y[i] + shift.Y, z[i] + shift.Z);
            }
            var (cutoff, skin) = trial % 4 == 3 ? (2.0, 0.45) : (Reduced.CutoffA, 0.3);
            // 遠すぎる座標・狭すぎるセルは、どちらの作り方も同じ例外 (RoundingImage) で作らない
            var input = new ForceInput(cell, x, y, z);
            var rejectedByAll = Rejects(new VerletList(cutoff, skin, NeighborBuildMethod.AllPairs), input);
            Assert.Equal(rejectedByAll, Rejects(new VerletList(cutoff, skin, NeighborBuildMethod.CellList), input));
            if (rejectedByAll) { rejected++; continue; }
            var (b0, b1, b2) = AssertSameAsAllPairs(cutoff, skin, cell, x, y, z, $"trial {trial}").Cells.LastBinCounts;
            if (b0 >= 3 && b1 >= 3 && b2 >= 3) manyBins++;
        }
        Assert.True(manyBins >= 10 && rejected <= 10, $"trials with at least 3 bins per axis {manyBins}, rejected {rejected}");

        static bool Rejects(VerletList list, in ForceInput input)
        {
            try { list.Prepare(input, 0); list.Discard(); return false; }
            catch (ArgumentException) { return true; }
        }

        static Matrix3d Rotation(Random r)
        {
            var axis = new Vec3d(r.NextDouble() - 0.5, r.NextDouble() - 0.5, r.NextDouble() - 0.5);
            axis /= axis.Length;
            var t = 2 * Math.PI * r.NextDouble();
            double c = Math.Cos(t), s = Math.Sin(t), v = 1 - c;
            return Matrix3d.FromRows(
                new(c + axis.X * axis.X * v, axis.X * axis.Y * v - axis.Z * s, axis.X * axis.Z * v + axis.Y * s),
                new(axis.Y * axis.X * v + axis.Z * s, c + axis.Y * axis.Y * v, axis.Y * axis.Z * v - axis.X * s),
                new(axis.Z * axis.X * v - axis.Y * s, axis.Z * axis.Y * v + axis.X * s, c + axis.Z * axis.Z * v));
        }
    }

    /// <summary>分率座標の誤差 ε が大きいと、ビンの幅の式 q = (R + E)·(1/h の上限) + 2ε + 10⁻¹² が 1 を超え、floor(1/q) は 0 になる。そのときは 1 ビン (その軸を全域で探す) に倒す。
    /// codex2 I10-D §4 の例 (悪条件のセル ②、r_c 1.5・skin 0.5、原子 H·(5000, 0, 0) と (1.25, 0, 0): ε ≈ 0.389・q ≈ 1.18、全対は 1 対) と
    /// I10-P P18 の例 (r_c 1.7・skin 0.3、原子 0 と H·(4200.001, 0, 0): ε ≈ 0.326・q ≈ 1.05、分率の差の和が 0.001 なので真の距離は 3600 Å 超で 0 対)。どちらも全対と同じ一覧</summary>
    [Theory] // 261216Cl 追加
    [InlineData(1.5, 0.5, 5000.0, 1.25, 1)]
    [InlineData(1.7, 0.3, 4200.001, 0.0, 0)]
    public void LargeFractionalErrorFallsBackToOneBin(double cutoff, double skin, double far, double near, int expectedPairs)
    {
        var cell = Cell.Create(Matrix3d.FromColumns(new(A, K, K), new(K, A, K), new(K, K, A)));
        var p0 = cell.H * new Vec3d(far, 0, 0);
        double[] x = [p0.X, near], y = [p0.Y, 0], z = [p0.Z, 0];
        var (cells, pairs) = AssertSameAsAllPairs(cutoff, skin, cell, x, y, z, $"far {far}");
        Assert.Equal((1, 1, 1), cells.LastBinCounts);
        Assert.Equal(expectedPairs, pairs);
    }

    /// <summary>セルを縮めると作り直し、ビンの数も作り直す (一辺 21.1 Å の FCC 4³ を 0.95 倍、r_list = 3.4 Å で各軸 6 → 5 ビン): 縮める前後とも全対と同じ</summary>
    [Fact] // 261216Cl 追加
    public void CellListRebuildAfterCompression()
    {
        var fcc = FccLattice.Build(A0, 4, 4, 4);
        var (x, y, z) = Split(fcc.PositionsA);
        var list = new VerletList(3.1, 0.3, NeighborBuildMethod.CellList);
        var all = new VerletList(3.1, 0.3, NeighborBuildMethod.AllPairs);
        list.Prepare(new ForceInput(fcc.Cell, x, y, z), 0); list.Commit();
        all.Prepare(new ForceInput(fcc.Cell, x, y, z), 0); all.Commit();
        Assert.Equal((6, 6, 6), list.LastBinCounts);
        var small = fcc.Cell.ScaleIsotropically(0.95);
        double[] xs = x.Select(v => 0.95 * v).ToArray(), ys = y.Select(v => 0.95 * v).ToArray(), zs = z.Select(v => 0.95 * v).ToArray();
        var view = list.Prepare(new ForceInput(small, xs, ys, zs), 1);
        var reference = all.Prepare(new ForceInput(small, xs, ys, zs), 1);
        Assert.True(list.PreparedRebuild);
        Assert.Equal((5, 5, 5), list.LastBinCounts);
        Assert.True(PairsOf(reference).SequenceEqual(PairsOf(view)));
        list.Commit();
        all.Commit();
    }

    /// <summary>疎な系はビンの合計を max(27, 2N) に抑える (一辺 1000 Å に 10 原子: 抑えなければ各軸 357 ビン)。一覧は全対と同じ</summary>
    [Fact] // 261216Cl 追加
    public void SparseSystemCapsTheBins()
    {
        var cell = Cell.Create(Matrix3d.Diagonal(1000, 1000, 1000));
        var random = new Random(26121615);
        var positions = new List<Vec3d>();
        for (var c = 0; c < 5; c++)
        {
            var p = new Vec3d(1000 * random.NextDouble(), 1000 * random.NextDouble(), 1000 * random.NextDouble());
            positions.Add(p);
            positions.Add(p + new Vec3d(1.5, 0.5, -0.5)); // 対になる近い原子
        }
        var (x, y, z) = Split(positions);
        var (cells, pairs) = AssertSameAsAllPairs(Reduced.CutoffA, 0.3, cell, x, y, z, "sparse");
        var (b0, b1, b2) = cells.LastBinCounts;
        Assert.True((long)b0 * b1 * b2 <= 27, $"bins {cells.LastBinCounts}");
        Assert.True(pairs >= 5);
    }

    /// <summary>作業の配列の使い回しと増加: 原子数を 2048 → 500 → 2048 → 4000 (FCC 10³ の一部) と変えて作り直しても、どの回も全対と同じ。原子数 0・1 も作れる</summary>
    [Fact] // 261216Cl 追加
    public void WorkArraysAreReusedAndGrown()
    {
        var fcc = FccLattice.Build(A0, 10, 10, 10);
        var list = new VerletList(Ar.CutoffA, ArSkin, NeighborBuildMethod.CellList);
        var all = new VerletList(Ar.CutoffA, ArSkin, NeighborBuildMethod.AllPairs);
        foreach (var count in new[] { 2048, 500, 2048, 4000, 1, 0 })
        {
            var (x, y, z) = Split(fcc.PositionsA.Take(count).ToList());
            var input = new ForceInput(fcc.Cell, x, y, z);
            var view = list.Prepare(input, count);
            var reference = all.Prepare(input, count);
            Assert.True(list.PreparedRebuild);
            Assert.True(PairsOf(reference).SequenceEqual(PairsOf(view)), $"{count} atoms");
            list.Commit();
            all.Commit();
        }
    }

    /// <summary>作り方の引数の検査</summary>
    [Fact] // 261216Cl 追加
    public void UnknownMethodIsRejected()
        => Assert.Throws<ArgumentOutOfRangeException>(() => new VerletList(2.5, 0.3, (NeighborBuildMethod)99));
}
