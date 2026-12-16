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
        double a = 0;
        for (var i = 0; i < 2; i++) { var s = cell.InverseH * new Vec3d(x[i], y[i], z[i]); a = Math.Max(a, Math.Max(Math.Abs(s.X), Math.Max(Math.Abs(s.Y), Math.Abs(s.Z)))); }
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

    /// <summary>Auto の規則 2·Π min(nₖ, 3) ≤ Π nₖ (隣のビンだけで全体の半分以下) を、混ざったビンと等号で固定する (I11-D D10)</summary>
    [Theory] // 261216Cl 追加 (I11-D D10)
    [InlineData(1, 1, 1, false)]
    [InlineData(2, 2, 2, false)]
    [InlineData(3, 3, 3, false)]
    [InlineData(4, 4, 3, false)]
    [InlineData(5, 4, 3, true)]
    [InlineData(6, 3, 2, true)] // 等号 (36 = 36)
    [InlineData(6, 1, 1, true)] // 等号 (6 = 6)
    [InlineData(2, 2, 5, false)]
    [InlineData(2, 2, 6, true)] // 等号 (24 = 24)
    [InlineData(4, 4, 4, true)]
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

    /// <summary>作業の配列の使い回しと増加: 原子数を 2048 → 500 → 2048 → 2049 (配列がちょうど 1 つ足りない) → 4000 (FCC 10³ の一部) と変えて作り直しても、どの回も全対と同じ。原子数 0・1 も作れる</summary>
    [Fact] // 261216Cl 追加
    public void WorkArraysAreReusedAndGrown()
    {
        var fcc = FccLattice.Build(A0, 10, 10, 10);
        var list = new VerletList(Ar.CutoffA, ArSkin, NeighborBuildMethod.CellList);
        var all = new VerletList(Ar.CutoffA, ArSkin, NeighborBuildMethod.AllPairs);
        foreach (var count in new[] { 2048, 500, 2048, 2049, 4000, 1, 0 })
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
