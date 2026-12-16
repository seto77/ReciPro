using System.Numerics; // 261216Cl 追加 (TG2: 正確な二進有理数)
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
        //Assert.True(expected.SequenceEqual(actual), $"{what}: {expected.Count} pairs by all pairs, {actual.Count} by the cell list, bins {cells.LastBinCounts}"); // 261216Cl 変更前
        Assert.True(expected.SequenceEqual(actual), $"{what}: {expected.Count} pairs by all pairs, {actual.Count} by the cell list, bins {cells.LastBinCounts}, first difference {FirstDifference(expected, actual)}"); // 261216Cl 変更 (I11 のワークフロー F13)
        for (var k = 1; k < actual.Count; k++) Assert.True(actual[k - 1].CompareTo(actual[k]) < 0, $"{what}: order at {k}"); // 厳密な辞書順 (重複なし)
        all.Discard();
        cells.Discard();
        return (cells, actual.Count);
    }

    /// <summary>261216Cl 追加 (I11 のワークフロー F13): 2 つの一覧が最初に違う位置と、その対 (失敗の文に使う)</summary>
    static string FirstDifference(List<(int, int)> expected, List<(int, int)> actual)
    {
        var k = 0;
        while (k < expected.Count && k < actual.Count && expected[k] == actual[k]) k++;
        return $"at {k}: {(k < expected.Count ? expected[k].ToString() : "end")} by all pairs, {(k < actual.Count ? actual[k].ToString() : "end")} by the cell list";
    }

    /// <summary>261216Cl 追加: 計算した分率座標の絶対値の最大 a (VerletList.Build と同じ式)</summary>
    static double FractionalMax(Cell cell, double[] x, double[] y, double[] z)
    {
        double a = 0;
        for (var i = 0; i < x.Length; i++)
        {
            var s = cell.InverseH * new Vec3d(x[i], y[i], z[i]);
            a = Math.Max(a, Math.Max(Math.Abs(s.X), Math.Max(Math.Abs(s.Y), Math.Abs(s.Z))));
        }
        return a;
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

    /// <summary>軸ごとに 1・2・3 ビン (一辺 5.600000000014 Å は 2(r_list + E) にごく近く 1 ビン、5.7 Å は 2、8.5 Å は 3)。軸の順を入れ替えても同じ。
    /// 1 ビンの一辺は、分率座標 ≈ 1 の原子でも作れる (2·reach ≈ 5.6000000000058 Å &lt; 幅) が、ビンの幅の式は ½ を超える範囲 (&lt; 5.600000000017 Å)。
    /// 261216Cl 変更 (I11 のワークフロー F7): 以前の 5.60000000001 Å は、到達距離から E を落としても 1 ビンのままだった。E を落とすと 2 ビンになるのは 5.6000000000114 Å より上なので、
    /// 窓 (5.6000000000114, 5.600000000017) の中の 5.600000000014 にした。窓の両端は RoundingImage の定数 (幅の余裕・E の 64u) とこの式の余裕で決まるので、それらを変えたら検算し直す</summary>
    [Theory] // 261216Cl 追加
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void OneTwoThreeBins(int rotate)
    {
        //double[] lengths = [5.60000000001, 5.7, 8.5]; // 261216Cl 変更前 (I11 のワークフロー F7)
        double[] lengths = [5.600000000014, 5.7, 8.5]; // 261216Cl 変更
        var l = Enumerable.Range(0, 3).Select(k => lengths[(k + rotate) % 3]).ToArray();
        var cell = Cell.Create(Matrix3d.Diagonal(l[0], l[1], l[2]));
        var (x, y, z) = RandomGas(cell, 80, new Random(2612160 + rotate));
        var (cells, pairs) = AssertSameAsAllPairs(Reduced.CutoffA, 0.3, cell, x, y, z, $"rotate {rotate}");
        int[] expected = [1, 2, 3];
        Assert.Equal((expected[rotate], expected[(1 + rotate) % 3], expected[(2 + rotate) % 3]), cells.LastBinCounts);
        Assert.True(pairs > 0);
    }

    /// <summary>ビンの数の境目: 一辺 3·r_list = 8.4 Å ちょうどは 2 ビン、わずかに広げると 3 ビン。判定の規約を固定する試験 (余裕の向きを逆にすると 8.4 Å で 3 になる)。
    /// 261216Cl 変更 (I11 のワークフロー F6): 各軸 3 ビン以下ではすべてのビンが隣なので、2 でも 3 でも一覧は同じ (漏れが起きうるのは 4 ビンから。<see cref="FourBinsJustBelowTheThreshold"/>)。
    /// 以前は「幅 r_list のビンでは、真の距離が r_list + E の対を隣のビンの外に置きうる」と書いていたが、それは 4 ビン以上の話。8.4 と 11.2 の窓も RoundingImage の定数に依る</summary>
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

        // 261216Cl 追加 (I11 のワークフロー F11): r² = R² ちょうどの対 (2.5 + 0.3 = 2.8 が正確で、境界の座標に差 2.8 の組がある) を含むので、判定の < と ≤ の違いを捕まえる
        var image = new RoundingImage(cell, cells.ListRadiusA, FractionalMax(cell, x, y, z));
        var radius2 = cells.ListRadiusA * cells.ListRadiusA;
        var exact = 0;
        for (var i = 0; i < x.Length; i++)
            for (var j = i + 1; j < x.Length; j++)
            {
                double dx = x[i] - x[j], dy = y[i] - y[j], dz = z[i] - z[j];
                image.Reduce(ref dx, ref dy, ref dz);
                if (dx * dx + dy * dy + dz * dz == radius2) exact++;
            }
        Assert.True(exact > 0, "no pair at exactly r_list");
    }

    /// <summary>原子数が多い系で Auto が cell list を選び、乱数の歩みの間、全対で作るリストと同じ判定・同じ一覧 (FCC 4000、一辺 52.8 Å で各軸 5 ビン)。
    /// LJ の評価も全対と丸めの範囲で一致。261216Cl 変更 (I11 のワークフロー P1): Auto の規則を締めたので FCC 8³ (各軸 4 ビン、Auto は全対) から 10³ にした</summary>
    [Fact] // 261216Cl 追加
    public void CellListMatchesAllPairsAlongARandomWalk()
    {
        //var fcc = FccLattice.Build(A0, 8, 8, 8); // 261216Cl 変更前 (P1)
        var fcc = FccLattice.Build(A0, 10, 10, 10); // 261216Cl 変更 (P1)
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
                //Assert.Equal((4, 4, 4), auto.LastBinCounts); // 261216Cl 変更前 (P1)
                Assert.Equal((5, 5, 5), auto.LastBinCounts); // 261216Cl 変更 (P1)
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
    /// 乱数のセルと座標を 40 通り。少なくとも一部はどこかの軸が 4 ビン以上 (3 ビン以下はすべてが隣で、漏れは起きない)。
    /// 261216Cl 変更 (I11 のワークフロー F4): 悪条件のセル ② の回は 4 倍に広げ、原子を一辺 8 Å の塊に置く (以前は体積 10⁸ Å³ に 60 原子を散らし、対が 0 で何も比べていなかった)。
    /// 拒まれる配置 (分率 3×10⁴) を 1 つ足し、両方の作り方が同じ例外になることも確かめる (以前は 40 回とも拒まれず、その枝を通らなかった)</summary>
    [Fact] // 261216Cl 追加
    public void GeneralCellsAndFarCoordinates()
    {
        var random = new Random(26121614);
        //int manyBins = 0, rejected = 0; // 261216Cl 変更前 (F4)
        int manyBins = 0, rejected = 0, illPairs = 0; // 261216Cl 変更 (F4)
        for (var trial = 0; trial < 40; trial++)
        {
            Matrix3d h = (trial % 4) switch
            {
                0 => Matrix3d.FromColumns(new(14 + 6 * random.NextDouble(), 0, 0), new(3 * random.NextDouble(), 13 + 6 * random.NextDouble(), 0), new(-2 * random.NextDouble(), 2 * random.NextDouble(), 12 + 6 * random.NextDouble())),
                1 => Rotation(random) * Matrix3d.Diagonal(12 + 8 * random.NextDouble(), 12 + 8 * random.NextDouble(), 12 + 8 * random.NextDouble()),
                2 => Matrix3d.FromColumns(new(30, 0, 0), new(30 * random.Next(-1, 2), 30, 0), new(30 * random.Next(-1, 2), 30 * random.Next(-1, 2), 30)), // 幅 ≥ 30/√6 Å
                //_ => Matrix3d.FromColumns(new(A, K, K), new(K, A, K), new(K, K, A)), // 261216Cl 変更前 (F4)
                _ => 4 * Matrix3d.FromColumns(new(A, K, K), new(K, A, K), new(K, K, A)), // 261216Cl 変更 (F4)
            };
            var cell = Cell.Create(h);
            var count = trial % 4 == 3 ? 60 : 150;
            //var (x, y, z) = RandomGas(cell, count, random); // 261216Cl 変更前 (F4)
            var (x, y, z) = trial % 4 == 3 ? Cluster(cell, count, random) : RandomGas(cell, count, random); // 261216Cl 変更 (F4)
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
            //var (b0, b1, b2) = AssertSameAsAllPairs(cutoff, skin, cell, x, y, z, $"trial {trial}").Cells.LastBinCounts;
            //if (b0 >= 3 && b1 >= 3 && b2 >= 3) manyBins++; // 261216Cl 変更前 (F4)
            var (built, pairs) = AssertSameAsAllPairs(cutoff, skin, cell, x, y, z, $"trial {trial}"); // 261216Cl 変更 (F4)
            var (b0, b1, b2) = built.LastBinCounts;
            if (Math.Max(b0, Math.Max(b1, b2)) >= 4 && pairs > 0) manyBins++;
            if (trial % 4 == 3) illPairs += pairs;
        }
        //Assert.True(manyBins >= 10 && rejected <= 10, $"trials with at least 3 bins per axis {manyBins}, rejected {rejected}"); // 261216Cl 変更前 (F4)
        Assert.True(manyBins >= 20 && rejected <= 10 && illPairs > 0, $"trials with 4 or more bins on an axis and pairs {manyBins}, rejected {rejected}, pairs in the ill-conditioned cells {illPairs}"); // 261216Cl 変更 (F4)

        // 261216Cl 追加 (F4): 拒まれる配置 (悪条件のセル ② に分率 3×10⁴ の原子) は、どちらの作り方も ArgumentException
        var ill = Cell.Create(Matrix3d.FromColumns(new(A, K, K), new(K, A, K), new(K, K, A)));
        var farAtom = ill.H * new Vec3d(30000, 0, 0);
        var rejectedInput = new ForceInput(ill, [farAtom.X, 0], [farAtom.Y, 0], [farAtom.Z, 1.25]);
        Assert.True(Rejects(new VerletList(2.0, 0.45, NeighborBuildMethod.AllPairs), rejectedInput));
        Assert.True(Rejects(new VerletList(2.0, 0.45, NeighborBuildMethod.CellList), rejectedInput));

        static bool Rejects(VerletList list, in ForceInput input)
        {
            try { list.Prepare(input, 0); list.Discard(); return false; }
            catch (ArgumentException) { return true; }
        }

        // 261216Cl 追加 (F4): 分率の乱数の中心のまわり、一辺 8 Å の立方体に散らした塊
        static (double[] X, double[] Y, double[] Z) Cluster(Cell cell, int count, Random r)
        {
            var center = cell.H * new Vec3d(r.NextDouble(), r.NextDouble(), r.NextDouble());
            return Split(Enumerable.Range(0, count).Select(_ => center + 8 * new Vec3d(r.NextDouble() - 0.5, r.NextDouble() - 0.5, r.NextDouble() - 0.5)).ToList());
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

    /// <summary>分率座標の誤差 ε が大きい配置 (悪条件のセル ②) で 1 ビンになり、全対と同じ。codex2 I10-D §4 の例 (r_c 1.5・skin 0.5、原子 H·(5000, 0, 0) と (1.25, 0, 0)、1 対) と
    /// I10-P P18 の例 (r_c 1.7・skin 0.3、原子 0 と H·(4200.001, 0, 0)、分率の差の和が 0.001 なので真の距離は 3600 Å 超で 0 対)。
    /// I10 の試算 (2ε = 2η·span) では q ≈ 1.18・1.05 で floor(1/q) = 0 だったが、実装の ε は原子ごと (2ε = η·span) なので q ≈ 0.789・0.726 で floor(1/q) = 1。
    /// ε を落とすと 2 ビンになる (q ≈ 0.4・0.4)。floor(1/q) = 0 になる配置は <see cref="ZeroBinFormulaFallsBackToOneBin"/></summary>
    [Theory] // 261216Cl 追加
    [InlineData(1.5, 0.5, 5000.0, 1.25, 1)]
    [InlineData(1.7, 0.3, 4200.001, 0.0, 0)]
    public void LargeFractionalErrorGivesOneBin(double cutoff, double skin, double far, double near, int expectedPairs)
    {
        var cell = Cell.Create(Matrix3d.FromColumns(new(A, K, K), new(K, A, K), new(K, K, A)));
        var p0 = cell.H * new Vec3d(far, 0, 0);
        double[] x = [p0.X, near], y = [p0.Y, 0], z = [p0.Z, 0];
        var (cells, pairs) = AssertSameAsAllPairs(cutoff, skin, cell, x, y, z, $"far {far}");
        Assert.Equal((1, 1, 1), cells.LastBinCounts);
        Assert.Equal(expectedPairs, pairs);
    }

    /// <summary>ビンの幅の式 q ≥ 1 (floor(1/q) = 0) になる配置でも 1 ビンに倒して、全対と同じ 1 対。q &lt; 1 + 10⁻¹² なので、q ≥ 1 は RoundingImage の 2 つの条件
    /// (分率の誤差 η·S &lt; ½ と 2·reach &lt; 幅の下限) がともに限界の 10⁻¹² 以内のときだけ起きる: 2ε = η·S、到達の項 ≈ reach/幅の下限。
    /// 悪条件のセル ② で、原子 0 を f·(A − K)·(1, −1, 0) (f ≈ 6434.4、計算した分率座標 a ≈ 6434.549) に置いて η·S = ½ − 2.0×10⁻¹³、
    /// r_c = 2.1997047908081515 Å・skin 0.3 Å で reach が幅の下限の ½ の直下 → q ≈ 1 + 8×10⁻¹³ (3 軸とも)。原子 1 は原子 0 から (1.25, 0, 0)。
    /// (座標が 10¹⁰ Å 級の H·(f, 0, 0) の向きでは a が丸めで 5×10⁻⁷ ずつしか動かず、窓に入らない)</summary>
    [Fact] // 261216Cl 追加
    public void ZeroBinFormulaFallsBackToOneBin()
    {
        var cell = Cell.Create(Matrix3d.FromColumns(new(A, K, K), new(K, A, K), new(K, K, A)));
        const double x0 = 26269.002459973653, cutoff = 2.1997047908081515;
        double[] x = [x0, x0 + 1.25], y = [-x0, -x0], z = [0, 0];
        var (cells, pairs) = AssertSameAsAllPairs(cutoff, 0.3, cell, x, y, z, "zero-bin formula");
        Assert.Equal((1, 1, 1), cells.LastBinCounts);
        Assert.Equal(1, pairs);

        // 前提: この配置が q ≥ 1 の枝を通る (CellListBuilder.BinCounts の式を書き下したもの)
        //double a = 0;
        //for (var i = 0; i < 2; i++) { var s = cell.InverseH * new Vec3d(x[i], y[i], z[i]); a = Math.Max(a, Math.Max(Math.Abs(s.X), Math.Max(Math.Abs(s.Y), Math.Abs(s.Z)))); } // 261216Cl 変更前
        var a = FractionalMax(cell, x, y, z); // 261216Cl 変更: 補助へ
        var radius = cells.ListRadiusA;
        var reach = radius + new RoundingImage(cell, radius, a).DistanceErrorBoundA;
        var inverse = cell.InverseH;
        double rho = cell.InverseResidual, u = Cell.RoundingUnit, row = new Vec3d(inverse.M00, inverse.M01, inverse.M02).Length;
        var rowMax = Math.Max(row, Math.Max(new Vec3d(inverse.M10, inverse.M11, inverse.M12).Length, new Vec3d(inverse.M20, inverse.M21, inverse.M22).Length));
        var q = reach * (1 + 16 * u) * (row + rho / (1 - rho) * rowMax) + 2 * (2 * rho * Math.Max(1, a) / (1 - 2 * rho) * (1 + 4 * u)) + CellListBuilder.BinMargin;
        Assert.True(q >= 1 && q < 1 + 1e-12, $"q = {q:R}");
    }

    /// <summary>ビンの数の式の余裕の項を、境目の両側で固定する (悪条件のセル ②、原子は H·(0.3, 0.3, 0.3) と そこから (1.25, 0, 0)、skin 0.3 Å)。
    /// r_c = 2.1996483954283508 Å は q − ½ ≈ +1.0×10⁻⁹ で 1 ビン、2.199648385428351 Å は −1.0×10⁻⁹ で 2 ビン。
    /// 境目のすぐ上なので、spill ρ/(1 − ρ)·max‖B̂ᵢ‖ (q を約 10⁻⁵ 下げる)・2ε を ε に (約 4×10⁻⁵)・到達距離から E_b を落とす (約 5×10⁻⁹) の
    /// どれを欠いても 2 ビンになる。(1 + 16u) は 10⁻¹⁶ 級で、10⁻¹² の余裕が覆うので固定しない。2 ビンでも候補は全体なので、一覧はどちらも全対と同じ</summary>
    [Theory] // 261216Cl 追加
    [InlineData(2.1996483954283508, 1)]
    [InlineData(2.199648385428351, 2)]
    public void BinCountKeepsEachMarginAtTheBoundary(double cutoff, int bins)
    {
        var cell = Cell.Create(Matrix3d.FromColumns(new(A, K, K), new(K, A, K), new(K, K, A)));
        var p0 = cell.H * new Vec3d(0.3, 0.3, 0.3);
        double[] x = [p0.X, p0.X + 1.25], y = [p0.Y, p0.Y], z = [p0.Z, p0.Z];
        var (cells, pairs) = AssertSameAsAllPairs(cutoff, 0.3, cell, x, y, z, $"r_c {cutoff}");
        Assert.Equal((bins, bins, bins), cells.LastBinCounts);
        Assert.Equal(1, pairs);
    }

    /// <summary>ビンの数の端: q ≥ 1・NaN・+∞ (到達距離や分率座標が巨大・非有限) は 1 ビン (0 にしない)、極小の到達距離は軸ごと 1024・合計 2²¹ までに抑える</summary>
    [Fact] // 261216Cl 追加
    public void BinCountsOfExtremeInputs()
    {
        var cell = Cell.Create(Matrix3d.Diagonal(10, 10, 10));
        foreach (var (reach, a) in new[] { (1e300, 0.0), (5.0, 0.0), (double.NaN, 0.0), (double.PositiveInfinity, 0.0), (1.0, 1e300), (1.0, double.NaN), (1.0, double.PositiveInfinity) })
            Assert.Equal((1, 1, 1), CellListBuilder.BinCounts(cell, reach, a, 1000));
        var (n0, n1, n2) = CellListBuilder.BinCounts(cell, 1e-300, 0, 1 << 22);
        Assert.True(n0 <= CellListBuilder.MaxBinsPerAxis && n1 <= CellListBuilder.MaxBinsPerAxis && n2 <= CellListBuilder.MaxBinsPerAxis && (long)n0 * n1 * n2 <= CellListBuilder.MaxBins && n0 >= 64, $"bins ({n0}, {n1}, {n2})");
    }

    /// <summary>分率座標の誤差 ε の項が、実際に LJ の力の対の欠落を防ぐ (悪条件のセル ②、2 原子)。原子 1 は原子 0 から格子ベクトル H·shift (大きい) と
    /// 長さ d の (−1, −1, 2)/√6 方向の変位だけ離す (この順で足す)。計算した分率座標に B̂ の誤差が大きく現れ、ε を落とすとビンが細かくなって 2 原子が隣でないビンに入る。
    /// ① I11-D D07 (σ 0.5 Å・r_c 0.989 Å・skin 0.001 Å、ビン (2, 2, 4) で実際に候補を絞って拾う。ε を落とすと (2, 2, 5) で 0 対)、
    /// ② I11-P P19 (σ 0.4 Å・r_c 1.0 Å・skin 0.12 Å、(1, 1, 1)。ε を落とすと (2, 2, 4) で z の分率 0.24・0.527 が 0 番と 2 番のビンに分かれ 0 対)、
    /// ③ I11-P P22 (skin 0.10 Å、(2, 2, 4) で折り返した z の分率 0.990・0.187 が 3 番と 0 番 (周期の隣) のビン)。
    /// どれも cell list の一覧は全対と同じ 1 対、LJ が数える対も 1</summary>
    [Theory] // 261216Cl 追加 (I11-D D07・I11-P P19・P22)
    [InlineData(0.5, 1.978, 0.001, 0.1998, 400, 0, 0.9875, 2, 4)]
    [InlineData(0.4, 2.5, 0.12, 0.24, 5000, 5000, 0.95, 1, 1)]
    [InlineData(0.4, 2.5, 0.10, 0.99, 350, 350, 0.95, 2, 4)]
    public void FractionalErrorPreventsAMissedPair(double sigma, double cutoffInSigma, double skin, double z0, int shiftX, int shiftY, double d, int binsXY, int binsZ)
    {
        var cell = Cell.Create(Matrix3d.FromColumns(new(A, K, K), new(K, A, K), new(K, K, A)));
        var lj = new LennardJonesTS(new LennardJonesScale(sigma, 1, 1), cutoffInSigma);
        var r0 = cell.H * new Vec3d(0, 0, z0);
        var r1 = r0 + cell.H * new Vec3d(shiftX, shiftY, 0) + d / Math.Sqrt(6) * new Vec3d(-1, -1, 2);
        double[] x = [r0.X, r1.X], y = [r0.Y, r1.Y], z = [r0.Z, r1.Z];
        var (cells, pairs) = AssertSameAsAllPairs(lj.CutoffA, skin, cell, x, y, z, $"sigma {sigma}");
        Assert.Equal((binsXY, binsXY, binsZ), cells.LastBinCounts);
        Assert.Equal(1, pairs);

        var input = new ForceInput(cell, x, y, z);
        var view = cells.Prepare(input, 0);
        var f = new double[6];
        var listResult = lj.Evaluate(input, view, new ForceOutput(f.AsSpan(0, 2), f.AsSpan(2, 2), f.AsSpan(4, 2)));
        var allResult = lj.Evaluate(input, NeighborView.AllPairs, new ForceOutput(f.AsSpan(0, 2), f.AsSpan(2, 2), f.AsSpan(4, 2)));
        Assert.Equal(1, allResult.PairsWithinCutoff);
        Assert.Equal(1, listResult.PairsWithinCutoff);
        Near.Absolute(allResult.PotentialEv, listResult.PotentialEv, 1e-15, "U");
        Assert.True(allResult.PotentialEv < 0);
        cells.Discard();
    }

    /// <summary>極端な尺度の立方 (一辺 2×10⁻¹⁰⁸ Å と 5×10¹⁰² Å、r_list = 0.18 L で各軸 5 ビン) と、細長いセル (一辺 3000 × 6 × 6 Å に 2100 原子、(1024, 2, 2) ビン) でも全対と同じ (I11-P P22)</summary>
    [Theory] // 261216Cl 追加 (I11-P P22)
    [InlineData(2e-108, 3000, 0)]
    [InlineData(5e102, 3000, 0)]
    [InlineData(1.0, 3000, 1)]
    public void ExtremeScalesAndElongatedCells(double length, int count, int kind)
    {
        var random = new Random(26121617 + kind);
        if (kind == 0)
        {
            var cell = Cell.Create(Matrix3d.Diagonal(length, length, length));
            var (x, y, z) = RandomGas(cell, 1000, random);
            var (cells, pairs) = AssertSameAsAllPairs(0.15 * length, 0.03 * length, cell, x, y, z, $"L = {length}");
            Assert.Equal((5, 5, 5), cells.LastBinCounts);
            Assert.True(pairs > 1000, $"{pairs} pairs");
        }
        else
        {
            var cell = Cell.Create(Matrix3d.Diagonal(count, 6, 6));
            var (x, y, z) = RandomGas(cell, 2100, random);
            var (cells, pairs) = AssertSameAsAllPairs(Reduced.CutoffA, 0.3, cell, x, y, z, "elongated");
            Assert.Equal((1024, 2, 2), cells.LastBinCounts);
            Assert.True(pairs > 100, $"{pairs} pairs");
        }
    }

    /// <summary>Auto の規則 20·Π cₖ ≤ 7·Π nₖ (cₖ = 1 (nₖ = 1)・3 (nₖ ≥ 2)。隣のビンの重みが全体の 0.35 以下) を、混ざったビンと境目の両側で固定する (I11-D D10)。
    /// 261216Cl 変更 (I11 のワークフロー P1・I12): 以前の規則は 2·Π min(nₖ, 3) ≤ Π nₖ (半分以下)、次に 20·Π min(nₖ, 3) ≤ 7·Π nₖ。7 は Π cₖ (3 の冪) を割らないので等号は起きない</summary>
    [Theory] // 261216Cl 追加 (I11-D D10)
    [InlineData(1, 1, 1, false)]
    [InlineData(2, 2, 2, false)]
    [InlineData(3, 3, 3, false)]
    [InlineData(4, 4, 3, false)]
    //[InlineData(5, 4, 3, true)]
    //[InlineData(6, 3, 2, true)] // 等号 (36 = 36)
    //[InlineData(6, 1, 1, true)] // 等号 (6 = 6)
    //[InlineData(2, 2, 5, false)]
    //[InlineData(2, 2, 6, true)] // 等号 (24 = 24)
    //[InlineData(4, 4, 4, true)] // 261216Cl 変更前 (P1)
    [InlineData(5, 4, 3, false)] // f = 0.45 (261216Cl 変更 (P1))
    [InlineData(6, 3, 2, false)] // 0.5
    [InlineData(4, 4, 4, false)] // 0.42
    [InlineData(6, 4, 3, false)] // 0.375
    [InlineData(2, 2, 8, false)] // 0.375
    [InlineData(1, 1, 8, false)] // 0.375
    [InlineData(5, 4, 4, true)] // 0.3375
    [InlineData(4, 4, 5, true)] // 0.3375
    //[InlineData(2, 2, 9, true)] // 0.333 (261216Cl 変更前 (I12))
    [InlineData(2, 2, 9, false)] // 2 ビンの軸を 3 と数えて 27/36 (261216Cl 変更 (I12-D D13・I12-P P27))
    [InlineData(2, 2, 20, true)] // 27/80 = 0.3375
    [InlineData(2, 2, 19, false)] // 27/76 = 0.355
    [InlineData(6, 2, 6, false)] // 27/72 = 0.375
    [InlineData(1, 1, 9, true)] // 0.333
    [InlineData(5, 5, 4, true)] // 0.27
    [InlineData(1024, 1024, 2, true)]
    public void AutoRule(int n0, int n1, int n2, bool cellList)
        => Assert.Equal(cellList, CellListBuilder.Worthwhile((n0, n1, n2)));

    /// <summary>作り直しが作った直後の判定で失敗しても、診断の値 (ビンの数・cell list を使ったか) は前の成功した作り直しのまま (I11-D D06・I11-P P23)</summary>
    [Fact] // 261216Cl 追加 (I11-D D06)
    public void FailedBuildKeepsTheDiagnostics()
    {
        var cell = Cell.Create(Matrix3d.Diagonal(12, 12, 12));
        var list = new VerletList(2.5, 8.2e-12);
        list.Prepare(new ForceInput(cell, [1, 2.5], [1, 1], [1, 1]), 0);
        list.Commit();
        var before = (list.LastBinCounts, list.LastBuildUsedCellList);
        var (x, y, z) = RandomGas(cell, 100, new Random(26121618));
        x[7] += 12e6; // 遠い座標で余裕が skin を超え、作った直後の判定で ArgumentException
        Assert.Throws<ArgumentException>(() => list.Prepare(new ForceInput(cell, x, y, z), 1));
        Assert.Equal(before, (list.LastBinCounts, list.LastBuildUsedCellList));
        Assert.False(list.NeedsRebuild(new ForceInput(cell, [1, 2.5], [1, 1], [1, 1]))); // 確定したリストはそのまま再使用できる
    }

    /// <summary>セルを縮めると作り直し、ビンの数も作り直す (一辺 21.1 Å の FCC 4³ を 0.90 倍、r_list = 3.4 Å で各軸 6 → 5 ビン): 縮める前後とも全対と同じ。
    /// 最近接 3.731 Å は r_list の外 (0 対) から、縮めると 3.358 Å で内側 (256·12/2 = 1,536 対) になる (I11-D D08: 0.95 倍では前後とも 0 対だった)</summary>
    [Fact] // 261216Cl 追加
    public void CellListRebuildAfterCompression()
    {
        var fcc = FccLattice.Build(A0, 4, 4, 4);
        var (x, y, z) = Split(fcc.PositionsA);
        var list = new VerletList(3.1, 0.3, NeighborBuildMethod.CellList);
        var all = new VerletList(3.1, 0.3, NeighborBuildMethod.AllPairs);
        Assert.Empty(PairsOf(list.Prepare(new ForceInput(fcc.Cell, x, y, z), 0))); list.Commit();
        all.Prepare(new ForceInput(fcc.Cell, x, y, z), 0); all.Commit();
        Assert.Equal((6, 6, 6), list.LastBinCounts);
        //var small = fcc.Cell.ScaleIsotropically(0.95); // 261216Cl 変更前 (I11-D D08)
        //double[] xs = x.Select(v => 0.95 * v).ToArray(), ys = y.Select(v => 0.95 * v).ToArray(), zs = z.Select(v => 0.95 * v).ToArray();
        var small = fcc.Cell.ScaleIsotropically(0.90); // 261216Cl 変更 (I11-D D08)
        double[] xs = x.Select(v => 0.90 * v).ToArray(), ys = y.Select(v => 0.90 * v).ToArray(), zs = z.Select(v => 0.90 * v).ToArray();
        var view = list.Prepare(new ForceInput(small, xs, ys, zs), 1);
        var reference = all.Prepare(new ForceInput(small, xs, ys, zs), 1);
        Assert.True(list.PreparedRebuild);
        Assert.Equal((5, 5, 5), list.LastBinCounts);
        Assert.True(PairsOf(reference).SequenceEqual(PairsOf(view)));
        Assert.Equal(1536, view.First.Length); // 261216Cl 追加 (I11-D D08)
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

    /// <summary>作業の配列の使い回しと増加: 原子数を 2048 → 500 → 2048 → 2049 (配列がちょうど 1 つ足りない) → 4000 (FCC 10³ の一部) と変えて作り直しても、どの回も全対と同じ。原子数 0・1 も作れる。
    /// 261216Cl 変更 (I11 のワークフロー F3): 先に原子 1 個 (ビンの合計の上限で (2, 2, 5)) で作ってから 4000 個 ((5, 5, 5)) へ移し、ビンの配列が増える回を通す。
    /// 捨てた (Discard) 作り直しの後も同じ (以前は最初の回が最大のビンで、ビンの配列を作り直す枝を 1 度しか通らなかった)</summary>
    [Fact] // 261216Cl 追加
    public void WorkArraysAreReusedAndGrown()
    {
        var fcc = FccLattice.Build(A0, 10, 10, 10);
        var list = new VerletList(Ar.CutoffA, ArSkin, NeighborBuildMethod.CellList);
        var all = new VerletList(Ar.CutoffA, ArSkin, NeighborBuildMethod.AllPairs);
        //foreach (var count in new[] { 2048, 500, 2048, 2049, 4000, 1, 0 }) // 261216Cl 変更前 (F3)
        foreach (var (count, discard) in new[] { (1, false), (4000, true), (4000, false), (30, false), (2048, false), (500, false), (2048, false), (2049, false), (4000, false), (0, false) }) // 261216Cl 変更 (F3)
        {
            var (x, y, z) = Split(fcc.PositionsA.Take(count).ToList());
            var input = new ForceInput(fcc.Cell, x, y, z);
            var view = list.Prepare(input, count);
            var reference = all.Prepare(input, count);
            Assert.True(list.PreparedRebuild);
            Assert.True(PairsOf(reference).SequenceEqual(PairsOf(view)), $"{count} atoms");
            if (count is 1 or 4000) Assert.Equal(count == 1 ? (2, 2, 5) : (5, 5, 5), list.LastBinCounts); // 261216Cl 追加 (F3)
            //list.Commit();
            //all.Commit(); // 261216Cl 変更前 (F3)
            if (discard) { list.Discard(); all.Discard(); } // 261216Cl 変更 (F3)
            else { list.Commit(); all.Commit(); }
        }
    }

    /// <summary>261216Cl 追加 (I11 のワークフロー F6): 4 ビンの境目のすぐ下 (一辺 11.2(1 − 10⁻¹³) Å は 3 ビン) で、各境界 k·L/4 とその ±10 ulp に原子を置く。
    /// 境界をまたいで 2 つ先のビンに入る対の距離は L/4 + 数十 ulp &lt; r_list なので、余裕の符号を逆にして 4 ビンにすると隣でないビンに分かれて漏れる
    /// (一覧の食い違いで捕まる。3 ビン以下の試験はビンの数の Assert でしか捕まえられない)</summary>
    [Fact] // 261216Cl 追加 (F6)
    public void FourBinsJustBelowTheThreshold()
    {
        var length = 11.2 * (1 - 1e-13);
        var cell = Cell.Create(Matrix3d.Diagonal(length, length, length));
        var xs = new List<double>();
        for (var k = 1; k <= 4; k++)
        {
            double e = k * length / 4, down = e, up = e;
            xs.Add(e);
            for (var t = 0; t < 10; t++) xs.AddRange([down = Math.BitDecrement(down), up = Math.BitIncrement(up)]);
        }
        var x = xs.Select(v => v >= length ? v - length : v).Distinct().ToArray();
        var (cells, pairs) = AssertSameAsAllPairs(Reduced.CutoffA, 0.3, cell, x, new double[x.Length], new double[x.Length], "four-bin edges");
        Assert.Equal((3, 3, 3), cells.LastBinCounts);
        Assert.True(pairs > 2000, $"{pairs} pairs");
    }

    /// <summary>261216Cl 追加 (I11 のワークフロー TG1): ビンの合計の上限を外したビンの数でも、2 原子の最小例で全対と同じ 1 対。VerletList を通すと 2 原子は 27 ビンまでに
    /// 半分にされるので、BinCounts と Build を直接呼ぶ。どちらも余裕を弱めると漏れる配置 (ワークフローの探索 F): ① 三斜、余裕をすべて外すと (4, 4, 4) で漏れる、
    /// ② 悪条件のセル ② の族 (遠い座標)、2ε を外すと (12, 12, 12) で漏れる。一覧を先に比べるので、ビンの数の固定値を合わせ直す形で余裕を弱めても一覧の食い違いで落ちる</summary>
    [Theory] // 261216Cl 追加 (TG1)
    [InlineData(0)]
    [InlineData(1)]
    public void UncappedBinsKeepTheMinimalPairs(int example)
    {
        const double p = 24404507.02230746, q = 24404459.513481583;
        var (h, cutoff, skin, x, y, z, bins) = example == 0
            ? (Matrix3d.FromRows(new(20.40877084861246, -9.94320192676244, 2.1465175817507722), new(0, 17.521290540322056, -5.945313474270995), new(0, 0, 20.547212203171345)),
                3.5644239115363097, 0.6432976770484687, new[] { -2.5719469063560165, -2.5719469063560165 }, new[] { 27.833617304447447, 23.79169563747942 }, new[] { 9.77588314302653, 8.606357510499898 }, (4, 3, 4))
            : (Matrix3d.FromRows(new(p, q, q), new(q, p, q), new(q, q, p)),
                3.9215992567695674, 0.9271402377820269, new[] { -293946693.6855201, 1365559686.8342469 }, new[] { -293944057.36135054, 1365557863.267253 }, new[] { -293944986.32405406, 1365559683.8779814 }, (11, 11, 11));
        var cell = Cell.Create(h);
        var all = new VerletList(cutoff, skin, NeighborBuildMethod.AllPairs);
        var expected = PairsOf(all.Prepare(new ForceInput(cell, x, y, z), 0));
        var a = FractionalMax(cell, x, y, z);
        var image = new RoundingImage(cell, all.ListRadiusA, a);
        var uncapped = CellListBuilder.BinCounts(cell, all.ListRadiusA + image.DistanceErrorBoundA, a, 1 << 20);
        var buffer = new PairListBuffer();
        new CellListBuilder().Build(cell, x, y, z, image, all.ListRadiusA * all.ListRadiusA, uncapped, buffer);
        var actual = new List<(int, int)>();
        for (var k = 0; k < buffer.Count; k++) actual.Add((buffer.First[k], buffer.Second[k]));
        Assert.True(expected.SequenceEqual(actual), $"example {example}: bins {uncapped}, first difference {FirstDifference(expected, actual)}");
        Assert.Single(expected);
        Assert.Equal(bins, uncapped);
    }

    /// <summary>261216Cl 追加 (I11 のワークフロー TG2): ビンの幅の証明の 2 つの補題を、正確な二進有理数で照合する (H⁻¹ = adj(H)/det(H) を BigInteger で作る)。
    /// ① 原子ごとの計算した分率座標の誤差 |fl(B̂x)ₖ − (H⁻¹x)ₖ| ≤ ε = 2ρ·max(1, a)/(1 − 2ρ)·(1 + 4u)。
    /// ② (R + E_b)·‖H⁻¹ の第 k 行‖ ≤ fl(R + E_b)·(1 + 16u)·(‖B̂ₖ‖ + ρ/(1 − ρ)·maxᵢ‖B̂ᵢ‖) (ビンの幅の到達の項。R + E_b は正確な和)。
    /// どちらも上限にかなり届く (ワークフローの照合で ① は ε の 0.4999 倍、② は 1 − 5×10⁻¹⁵ 倍) ので、式を変えると破れやすい。
    /// セルは立方・三斜・回転・ユニモジュラー・悪条件 ② (½・1・2 倍)、尺度 10⁰・10^±30・10^±60、座標は分率 10³ までの遠い像。RoundingImage が拒む配置は数えない</summary>
    [Fact] // 261216Cl 追加 (TG2)
    public void BinWidthLemmasHoldExactly()
    {
        var random = new Random(26121620);
        var u = Cell.RoundingUnit;
        int configs = 0;
        double worstAtom = 0, worstRow = 0;
        int[] exponents = [0, 0, 0, 30, -30, 60, -60];
        for (var trial = 0; trial < 3000; trial++)
        {
            var scale = Math.Pow(10, exponents[trial % exponents.Length]);
            var family = trial / exponents.Length % 5;
            var shape = family switch
            {
                0 => Matrix3d.Diagonal(10 + 20 * random.NextDouble(), 10 + 20 * random.NextDouble(), 10 + 20 * random.NextDouble()),
                1 => Matrix3d.FromColumns(new(14 + 6 * random.NextDouble(), 0, 0), new(3 * random.NextDouble(), 13 + 6 * random.NextDouble(), 0), new(-2 * random.NextDouble(), 2 * random.NextDouble(), 12 + 6 * random.NextDouble())),
                2 => Rotation(random) * Matrix3d.Diagonal(12 + 8 * random.NextDouble(), 12 + 8 * random.NextDouble(), 12 + 8 * random.NextDouble()),
                3 => Matrix3d.FromColumns(new(30, 0, 0), new(30 * random.Next(-2, 3), 30, 0), new(30 * random.Next(-2, 3), 30 * random.Next(-2, 3), 30)),
                _ => new[] { 0.5, 1, 2 }[random.Next(3)] * Matrix3d.FromColumns(new(A, K, K), new(K, A, K), new(K, K, A)),
            };
            var cell = Cell.Create(scale * shape);
            var radius = cell.SafeMinHeightA * (0.02 + 0.45 * random.NextDouble());
            var far = new[] { 0, 1, 1000 }[random.Next(3)];
            var count = random.Next(2, 13);
            var positions = Enumerable.Range(0, count).Select(_ => cell.H * new Vec3d(random.NextDouble() + random.Next(-far, far + 1), random.NextDouble() + random.Next(-far, far + 1), random.NextDouble() + random.Next(-far, far + 1))).ToList();
            var (x, y, z) = Split(positions);
            var a = FractionalMax(cell, x, y, z);
            RoundingImage image;
            try { image = new RoundingImage(cell, radius, a); }
            catch (ArgumentException) { continue; }
            configs++;

            // 正確な H、余因子 adj (H⁻¹ = adj/det)、行列式
            var m = cell.H;
            Dyadic h00 = Dyadic.Of(m.M00), h01 = Dyadic.Of(m.M01), h02 = Dyadic.Of(m.M02), h10 = Dyadic.Of(m.M10), h11 = Dyadic.Of(m.M11), h12 = Dyadic.Of(m.M12), h20 = Dyadic.Of(m.M20), h21 = Dyadic.Of(m.M21), h22 = Dyadic.Of(m.M22);
            Dyadic[][] adj =
            [
                [h11 * h22 - h12 * h21, h02 * h21 - h01 * h22, h01 * h12 - h02 * h11],
                [h12 * h20 - h10 * h22, h00 * h22 - h02 * h20, h02 * h10 - h00 * h12],
                [h10 * h21 - h11 * h20, h01 * h20 - h00 * h21, h00 * h11 - h01 * h10],
            ];
            var det = h00 * adj[0][0] + h01 * adj[1][0] + h02 * adj[2][0];
            var absDet = det.Abs;

            // ① 原子ごとの分率座標の誤差 (CellListBuilder.Build と同じ式で計算した分率座標)
            var rho = cell.InverseResidual;
            var epsilon = 2 * rho * Math.Max(1, a) / (1 - 2 * rho) * (1 + 4 * u);
            var epsilonDet = Dyadic.Of(epsilon) * absDet;
            for (var i = 0; i < count; i++)
            {
                var s = cell.InverseH * new Vec3d(x[i], y[i], z[i]);
                double[] computed = [s.X, s.Y, s.Z];
                for (var k = 0; k < 3; k++)
                {
                    var error = (Dyadic.Of(computed[k]) * det - (adj[k][0] * Dyadic.Of(x[i]) + adj[k][1] * Dyadic.Of(y[i]) + adj[k][2] * Dyadic.Of(z[i]))).Abs;
                    worstAtom = Math.Max(worstAtom, Dyadic.Ratio(error, epsilonDet));
                    Assert.True((error - epsilonDet).Sign <= 0, $"trial {trial} atom {i} axis {k}: error / epsilon {Dyadic.Ratio(error, epsilonDet):R}");
                }
            }

            // ② 到達の項 (VerletList が渡す fl(R + E_b) と BinCounts の式)
            var inverse = cell.InverseH;
            double[] rows = [new Vec3d(inverse.M00, inverse.M01, inverse.M02).Length, new Vec3d(inverse.M10, inverse.M11, inverse.M12).Length, new Vec3d(inverse.M20, inverse.M21, inverse.M22).Length];
            var spill = rho / (1 - rho) * rows.Max();
            var widen = (radius + image.DistanceErrorBoundA) * (1 + 16 * u);
            var reach = Dyadic.Of(radius) + Dyadic.Of(image.DistanceErrorBoundA);
            for (var k = 0; k < 3; k++)
            {
                var fraction = Dyadic.Of(widen * (rows[k] + spill));
                var left = reach * reach * (adj[k][0] * adj[k][0] + adj[k][1] * adj[k][1] + adj[k][2] * adj[k][2]);
                var right = fraction * fraction * det * det;
                worstRow = Math.Max(worstRow, Math.Sqrt(Dyadic.Ratio(left, right)));
                Assert.True((left - right).Sign <= 0, $"trial {trial} axis {k}: (R + E_b)·|row| / reach fraction {Math.Sqrt(Dyadic.Ratio(left, right)):R}");
            }
        }
        Assert.True(configs >= 2000, $"{configs} configurations accepted");
        Assert.True(worstAtom > 0.1 && worstRow > 0.9, $"worst error / epsilon {worstAtom:R}, worst (R + E_b)·|row| / reach fraction {worstRow:R}"); // 照合が空振りしていない (上限の近くまで届く配置がある)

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

    /// <summary>261216Cl 追加 (TG2): 正確な二進有理数 M·2^E (double は正確に表せる。和・差・積も正確)</summary>
    readonly struct Dyadic(BigInteger mantissa, int exponent)
    {
        readonly BigInteger m = mantissa;
        readonly int e = exponent;

        public static Dyadic Of(double d)
        {
            if (d == 0) return default;
            var bits = BitConverter.DoubleToInt64Bits(d);
            var biased = (int)((bits >> 52) & 0x7FF);
            var fraction = bits & 0xFFFFFFFFFFFFFL;
            if (biased == 0) biased = 1; else fraction |= 1L << 52; // 非正規化数
            return new(bits < 0 ? -new BigInteger(fraction) : new BigInteger(fraction), biased - 1075);
        }

        public static Dyadic operator +(Dyadic a, Dyadic b)
        {
            if (a.m.IsZero) return b;
            if (b.m.IsZero) return a;
            var e = Math.Min(a.e, b.e);
            return new((a.m << (a.e - e)) + (b.m << (b.e - e)), e);
        }

        public static Dyadic operator -(Dyadic a, Dyadic b) => a + new Dyadic(-b.m, b.e);
        public static Dyadic operator *(Dyadic a, Dyadic b) => new(a.m * b.m, a.e + b.e);
        public Dyadic Abs => new(BigInteger.Abs(m), e);
        public int Sign => m.Sign;

        /// <summary>a/b の近似 (診断の表示と最大値の記録だけに使う)</summary>
        public static double Ratio(Dyadic a, Dyadic b)
        {
            if (a.m.IsZero) return 0;
            var (ma, ea) = Top(a);
            var (mb, eb) = Top(b);
            return Math.ScaleB(ma / mb, (int)Math.Clamp(ea - eb, -3000, 3000));

            static (double, long) Top(Dyadic v)
            {
                var abs = BigInteger.Abs(v.m);
                var shift = (long)abs.GetBitLength() - 62;
                return ((double)(shift >= 0 ? abs >> (int)shift : abs << (int)-shift) * v.m.Sign, v.e + shift);
            }
        }
    }

    /// <summary>261216Cl 追加 (I11 のワークフロー P2): 密な塊 (一辺 7 Å に 400 原子、r_list 2.8 Å) では、原子 i ごとの通った j が挿入整列の上限 (64) を超える原子と超えない原子の両方がある。
    /// 番号は空間の順と無関係 (乱数)。どちらの整列でも一覧は全対と同じ</summary>
    [Fact] // 261216Cl 追加 (P2)
    public void DenseClusterUsesBothSorts()
    {
        var cell = Cell.Create(Matrix3d.Diagonal(60, 60, 60));
        var random = new Random(26121621);
        var (x, y, z) = Split(Enumerable.Range(0, 400).Select(_ => new Vec3d(27 + 7 * random.NextDouble(), 27 + 7 * random.NextDouble(), 27 + 7 * random.NextDouble())).ToList());
        var (cells, _) = AssertSameAsAllPairs(Reduced.CutoffA, 0.3, cell, x, y, z, "dense cluster");
        var (b0, b1, b2) = cells.LastBinCounts;
        Assert.True(Math.Max(b0, Math.Max(b1, b2)) >= 4, $"bins {cells.LastBinCounts}");
        var all = new VerletList(Reduced.CutoffA, 0.3, NeighborBuildMethod.AllPairs);
        var perAtom = PairsOf(all.Prepare(new ForceInput(cell, x, y, z), 0)).GroupBy(p => p.Item1).Select(g => g.Count()).ToList();
        Assert.Contains(perAtom, c => c > CellListBuilder.InsertionSortLimit);
        Assert.Contains(perAtom, c => c > 1 && c <= CellListBuilder.InsertionSortLimit);
    }

    /// <summary>作り方の引数の検査</summary>
    [Fact] // 261216Cl 追加
    public void UnknownMethodIsRejected()
        => Assert.Throws<ArgumentOutOfRangeException>(() => new VerletList(2.5, 0.3, (NeighborBuildMethod)99));
}
