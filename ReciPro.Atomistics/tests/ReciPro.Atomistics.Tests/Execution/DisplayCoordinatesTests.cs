using ReciPro.Atomistics.Execution;
using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Runs;

namespace ReciPro.Atomistics.Tests.Execution;

/// <summary>261217Cl 追加 (V1a、codex2 I54-D D313・I54-P P256・P257・P259): 3D の表示の位置 r_display = H·[s⁰ + b + m·d′]。
/// 倍率は重心の漂いと一様な伸縮を増幅しない・像の変化で跳ばない・標本 (RMS・距離) は倍率に依らない・三斜のセルでも直接の式と一致</summary>
public class DisplayCoordinatesTests
{
    //static readonly double[] Magnifications = [1, 2, 5, 10]; // 261217Cl 変更前 (I57-P P324: 整数でない倍率も)
    static readonly double[] Magnifications = [1, 1.5, 2, 5, 10];

    sealed record Result(double[] X, double[] Y, double[] Z, StructuralSample Sample);

    //static Result Run(DisplayCoordinates d, Cell cell, Vec3d[] r, Int3[] image, double m) // 261217Cl 変更前 (V1b)
    static Result Run(DisplayCoordinates d, Cell cell, Vec3d[] r, Int3[] image, double m, PeriodicDisplay periodic = PeriodicDisplay.Continuous, bool follow = false)
    {
        var n = r.Length;
        var (x, y, z) = (r.Select(v => v.X).ToArray(), r.Select(v => v.Y).ToArray(), r.Select(v => v.Z).ToArray());
        var (ix, iy, iz) = (image.Select(v => v.X).ToArray(), image.Select(v => v.Y).ToArray(), image.Select(v => v.Z).ToArray());
        var (ox, oy, oz) = (new double[n], new double[n], new double[n]);
        //var sample = d.Compute(1, cell, x, y, z, ix, iy, iz, m, ox, oy, oz); // 261217Cl 変更前 (V1b)
        var sample = d.Compute(1, cell, x, y, z, ix, iy, iz, m, ox, oy, oz, periodic, follow);
        return new Result(ox, oy, oz, sample);
    }

    static DisplayCoordinates Equal(Vec3d[] reference, int cellsPerEdge = 1, int pairA = 0, int pairB = 1) =>
        new(reference, Enumerable.Repeat(39.948, reference.Length).ToArray(), cellsPerEdge, pairA, pairB);

    static void Close(double expected, double actual, double tolerance = 1e-12) =>
        Assert.True(Math.Abs(expected - actual) <= tolerance * Math.Max(1, Math.Abs(expected)), $"expected {expected:R}, actual {actual:R}");

    /// <summary>折り返して (r, 像) に分ける</summary>
    static (Vec3d[] R, Int3[] Image) Wrap(Cell cell, IEnumerable<Vec3d> unwrapped)
    {
        var list = unwrapped.Select(u =>
        {
            var s = Cell.WrapFractional(cell.ToFractional(u), out var image);
            return (cell.ToCartesian(s), image);
        }).ToArray();
        return (list.Select(p => p.Item1).ToArray(), list.Select(p => p.image).ToArray());
    }

    /// <summary>I54-P の 1 軸の例 (H = 10 Å、初期の分率 0.9・0.1、いまの折り返した分率 0.02・0.06、像 1・0)。重心の変位 0.04、d′ = ±0.08。
    /// ×1 は (10.2, 0.6) Å、×2 は (11.0, −0.2) Å (I54-P の「0.0」は 0.1 + 0.04 − 0.16 = −0.02 の写し違い)。最小像の距離は倍率に依らず 0.4 Å</summary>
    [Fact]
    public void OneAxisExample_SeparatesCentreImageAndMagnification()
    {
        var cell = Cell.Create(Matrix3d.Diagonal(10, 10, 10));
        var d = Equal([new(0.9, 0, 0), new(0.1, 0, 0)]);
        Vec3d[] r = [new(0.2, 0, 0), new(0.6, 0, 0)];
        Int3[] image = [new(1, 0, 0), new(0, 0, 0)];
        var one = Run(d, cell, r, image, 1);
        Close(10.2, one.X[0]);
        Close(0.6, one.X[1]);
        var two = Run(d, cell, r, image, 2);
        Close(11.0, two.X[0]);
        Close(-0.2, two.X[1]);
        Close(0.4, one.Sample.SelectedDistanceA);
        Assert.Equal(one.Sample, two.Sample);
        Assert.All(two.Y.Concat(two.Z), v => Assert.Equal(0, v));
    }

    /// <summary>静止した FCC (標準の計画の歩 0): どの倍率でも元の位置、格子点 RMS は 0</summary>
    [Fact]
    public void StaticLattice_IsUnchangedAtEveryMagnification()
    {
        var plan = new StandardHeatingPlan();
        var lattice = FccLattice.Build(plan.LatticeConstantA, plan.CellsPerEdge, plan.CellsPerEdge, plan.CellsPerEdge);
        var d = DisplayCoordinates.ForPlan(plan);
        Assert.Equal(500, d.AtomCount);
        var image = new Int3[lattice.PositionsA.Length];
        foreach (var m in Magnifications)
        {
            var result = Run(d, lattice.Cell, lattice.PositionsA, image, m);
            for (var i = 0; i < image.Length; i++)
            {
                Close(lattice.PositionsA[i].X, result.X[i], 1e-13);
                Close(lattice.PositionsA[i].Y, result.Y[i], 1e-13);
                Close(lattice.PositionsA[i].Z, result.Z[i], 1e-13);
            }
            Assert.True(result.Sample.MeanSquaredDisplacementA2 < 1e-24, $"{result.Sample.MeanSquaredDisplacementA2}");
        }
    }

    /// <summary>全原子の一様な平行移動 (境界をまたいで折り返す原子を含む): どの倍率でも同じ平行移動で、超格子の一辺分も跳ばない</summary>
    [Fact]
    public void UniformTranslation_IsNotMagnified()
    {
        var plan = new StandardHeatingPlan(cellsPerEdge: 2);
        var lattice = FccLattice.Build(plan.LatticeConstantA, 2, 2, 2);
        var d = DisplayCoordinates.ForPlan(plan);
        var t = new Vec3d(-1.3, 0.7, 12.9);
        var (r, image) = Wrap(lattice.Cell, lattice.PositionsA.Select(p => p + t));
        Assert.Contains(image, v => v != default);
        foreach (var m in Magnifications)
        {
            var result = Run(d, lattice.Cell, r, image, m);
            for (var i = 0; i < r.Length; i++)
            {
                var expected = lattice.PositionsA[i] + t;
                Close(expected.X, result.X[i], 1e-12);
                Close(expected.Y, result.Y[i], 1e-12);
                Close(expected.Z, result.Z[i], 1e-12);
            }
        }
    }

    /// <summary>分率を固定して H を 1.01 倍: どの倍率でも表示の長さが 1.01 倍、RMS はほぼ 0 (一様な伸縮を増幅しない)</summary>
    [Fact]
    public void UniformStrain_IsNotMagnified()
    {
        var plan = new StandardHeatingPlan(cellsPerEdge: 2);
        var lattice = FccLattice.Build(plan.LatticeConstantA, 2, 2, 2);
        var d = DisplayCoordinates.ForPlan(plan);
        var cell = lattice.Cell.ScaleIsotropically(1.01);
        var r = lattice.PositionsA.Select(p => 1.01 * p).ToArray();
        var image = new Int3[r.Length];
        foreach (var m in Magnifications)
        {
            var result = Run(d, cell, r, image, m);
            for (var i = 0; i < r.Length; i++)
            {
                Close(r[i].X, result.X[i], 1e-12);
                Close(r[i].Y, result.Y[i], 1e-12);
                Close(r[i].Z, result.Z[i], 1e-12);
            }
            Assert.True(result.Sample.MeanSquaredDisplacementA2 < 1e-24, $"{result.Sample.MeanSquaredDisplacementA2}");
        }
    }

    /// <summary>周期境界の通過: 折り返す前後で表示が連続 (像が 0 → 1 に替わっても一辺分跳ばない)</summary>
    [Fact]
    public void CrossingTheBoundary_IsContinuous()
    {
        var cell = Cell.Create(Matrix3d.Diagonal(10, 10, 10));
        var d = Equal([new(0.99, 0.5, 0.5), new(0.5, 0.5, 0.5)]);
        foreach (var m in Magnifications)
        {
            var before = Run(d, cell, [new(9.995, 5, 5), new(5, 5, 5)], [default, default], m);
            var after = Run(d, cell, [new(0.005, 5, 5), new(5, 5, 5)], [new(1, 0, 0), default], m);
            Assert.True(Math.Abs(after.X[0] - before.X[0]) < 0.02 * m, $"m = {m}: {before.X[0]} → {after.X[0]}");
            Assert.True(Math.Abs(after.X[1] - before.X[1]) < 0.02 * m, $"m = {m}: {before.X[1]} → {after.X[1]}");
        }
    }

    /// <summary>三斜のセル・0 でない像・質量の違い: 分率で組んだ直接の式 H·[s⁰ + b + m·d′] と一致</summary>
    [Fact]
    public void TriclinicCell_MatchesTheDirectFormula()
    {
        var h = Matrix3d.FromColumns(new(9.7, 0, 0), new(1.9, 10.4, 0), new(-1.3, 2.2, 11.1));
        var cell = Cell.Create(h);
        Vec3d[] reference = [new(0.1, 0.2, 0.3), new(0.6, 0.15, 0.8), new(0.4, 0.7, 0.05), new(1.9, -0.6, 0.45)];
        double[] masses = [12, 40, 28, 7];
        var d = new DisplayCoordinates(reference, masses, 1, 0, 2);
        Vec3d[] fractional = [new(0.13, 0.18, 0.33), new(0.57, 0.19, 0.76), new(0.42, 0.66, 0.02), new(0.95, 0.38, 0.47)];
        Int3[] image = [new(0, 0, 0), new(0, 0, 0), new(1, 0, -1), new(1, -1, 0)];
        var r = fractional.Select(s => cell.ToCartesian(s)).ToArray();
        var unwrapped = fractional.Select((s, i) => s + new Vec3d(image[i].X, image[i].Y, image[i].Z)).ToArray();
        var total = masses.Sum();
        var b = Enumerable.Range(0, 4).Select(i => masses[i] / total * (unwrapped[i] - reference[i])).Aggregate((p, q) => p + q);
        foreach (var m in Magnifications)
        {
            var result = Run(d, cell, r, image, m);
            for (var i = 0; i < 4; i++)
            {
                var expected = h * (reference[i] + b + m * (unwrapped[i] - reference[i] - b));
                Close(expected.X, result.X[i], 1e-12);
                Close(expected.Y, result.Y[i], 1e-12);
                Close(expected.Z, result.Z[i], 1e-12);
            }
        }
    }

    /// <summary>全原子に共通の大きな像 (±2²⁹): 倍率で増える部分 (×m − ×1) と RMS は共通の像の無いときと一致 (I43 の精度の工夫を表示でも使う)</summary>
    [Theory]
    [InlineData(1 << 29)]
    [InlineData(-(1 << 29))]
    public void LargeCommonImage_KeepsTheMagnifiedPart(int common)
    {
        var cell = Cell.Create(Matrix3d.Diagonal(10, 10, 10));
        var d = Equal([new(0.1, 0.1, 0.1), new(0.6, 0.6, 0.6), new(0.35, 0.85, 0.1)], pairA: 0, pairB: 2);
        Vec3d[] r = [new(1.03, 0.98, 1.01), new(5.96, 6.02, 6.04), new(3.51, 8.47, 0.99)];
        Int3[] plain = [default, default, default];
        Int3[] shifted = [new(common, 0, 0), new(common, 0, 0), new(common, 0, 0)];
        var (p1, p5) = (Run(d, cell, r, plain, 1), Run(d, cell, r, plain, 5));
        var (s1, s5) = (Run(d, cell, r, shifted, 1), Run(d, cell, r, shifted, 5));
        for (var i = 0; i < 3; i++)
        {
            Assert.True(Math.Abs((p5.X[i] - p1.X[i]) - (s5.X[i] - s1.X[i])) < 1e-5, $"atom {i}");
            Close(p5.Y[i], s5.Y[i]);
            Close(p5.Z[i], s5.Z[i]);
        }
        Close(p1.Sample.MeanSquaredDisplacementA2, s1.Sample.MeanSquaredDisplacementA2, 1e-9);
    }

    /// <summary>倍率は正の有限、出力は原子数の長さ (外れたら投げて、出力を変えない)</summary>
    [Fact]
    public void RejectsBadMagnificationAndOutputs()
    {
        var cell = Cell.Create(Matrix3d.Diagonal(10, 10, 10));
        var d = Equal([new(0.1, 0, 0), new(0.6, 0, 0)]);
        double[] x = [1, 6], y = [0, 0], z = [0, 0];
        int[] ix = [0, 0], iy = [0, 0], iz = [0, 0];
        double[] ox = [7, 7], oy = [7, 7], oz = [7, 7];
        foreach (var m in new[] { 0, -1, double.NaN, double.PositiveInfinity })
            Assert.Throws<ArgumentOutOfRangeException>(() => d.Compute(1, cell, x, y, z, ix, iy, iz, m, ox, oy, oz));
        Assert.Throws<ArgumentException>(() => d.Compute(1, cell, x, y, z, ix, iy, iz, 2, new double[1], oy, oz));
        Assert.Throws<ArgumentException>(() => d.Compute(1, cell, x, y, z, ix, iy, iz, 2, ox, ox, oz)); // 重なり (I55-P P280・D329)
        var wide = new double[4];
        Assert.Throws<ArgumentException>(() => d.Compute(1, cell, x, y, z, ix, iy, iz, 2, ox, wide.AsSpan(0, 2), wide.AsSpan(1, 2)));
        Assert.All(ox.Concat(oy).Concat(oz), v => Assert.Equal(7, v));
    }

    /// <summary>計画と観測の nc が違えば拒む (MdSession と同じ。I55-P P280・D329)</summary>
    [Fact]
    public void ForPlan_RejectsAMismatchedObservation()
    {
        var plan = new StandardHeatingPlan(cellsPerEdge: 3);
        Assert.Throws<ArgumentException>(() => DisplayCoordinates.ForPlan(plan, new ObservationPlan(2)));
        Assert.Equal(108, DisplayCoordinates.ForPlan(plan, new ObservationPlan(3)).AtomCount);
    }
    static readonly PeriodicDisplay[] Modes = [PeriodicDisplay.NearLatticePoint, PeriodicDisplay.InCell, PeriodicDisplay.Continuous];

    /// <summary>261217Cl 追加 (V1b、d2 §4.3): 三斜のセル・質量の違い・格子点から 1 周期以上ずれた原子 (原子 3 の x は d′ ≈ 1.05) で、3 つの周期像と重心の追従が直接の式と一致。
    /// e = d′ − n (n = いまのセルの最小像の番号。連続・InCell は e = d′)、表示の分率 f = s⁰ + [b] + m·e、InCell は f を [0, 1) へ</summary>
    [Fact]
    public void AllModes_MatchTheDirectFormula()
    {
        var h = Matrix3d.FromColumns(new(9.7, 0, 0), new(1.9, 10.4, 0), new(-1.3, 2.2, 11.1));
        var cell = Cell.Create(h);
        Vec3d[] reference = [new(0.1, 0.2, 0.3), new(0.6, 0.15, 0.8), new(0.4, 0.7, 0.05), new(0.9, -0.6, 0.45)];
        double[] masses = [12, 40, 28, 7];
        var d = new DisplayCoordinates(reference, masses, 1, 0, 2);
        Vec3d[] fractional = [new(0.13, 0.18, 0.33), new(0.57, 0.19, 0.76), new(0.42, 0.66, 0.02), new(0.95, 0.38, 0.47)];
        Int3[] image = [new(0, 0, 0), new(0, 0, 0), new(1, 0, -1), new(1, -1, 0)];
        var r = fractional.Select(s => cell.ToCartesian(s)).ToArray();
        var unwrapped = fractional.Select((s, i) => s + new Vec3d(image[i].X, image[i].Y, image[i].Z)).ToArray();
        var total = masses.Sum();
        var b = Enumerable.Range(0, 4).Select(i => masses[i] / total * (unwrapped[i] - reference[i])).Aggregate((p, q) => p + q);
        static double Wrap(double f) => f - Math.Floor(f);
        var shifted = 0;
        foreach (var mode in Modes)
            foreach (var follow in new[] { false, true })
                foreach (var m in Magnifications)
                {
                    var result = Run(d, cell, r, image, m, mode, follow);
                    for (var i = 0; i < 4; i++)
                    {
                        var dp = unwrapped[i] - reference[i] - b;
                        var near = cell.NearestImage(dp).ImageShift.AsVec3d;
                        if (mode == PeriodicDisplay.NearLatticePoint && near != Vec3d.Zero) shifted++;
                        var e = mode == PeriodicDisplay.NearLatticePoint ? dp - near : dp; // InCell は連続の位置を最後に折り返す (I56-D D340)
                        var f = reference[i] + (follow ? Vec3d.Zero : b) + m * e;
                        if (mode == PeriodicDisplay.InCell) f = new Vec3d(Wrap(f.X), Wrap(f.Y), Wrap(f.Z));
                        var expected = h * f;
                        Close(expected.X, result.X[i], 1e-12);
                        Close(expected.Y, result.Y[i], 1e-12);
                        Close(expected.Z, result.Z[i], 1e-12);
                    }
                    Assert.Equal(Run(d, cell, r, image, 1).Sample, result.Sample); // 標本は表示に依らない
                }
        Assert.True(shifted > 0, "the fixture must have an atom more than half a period from its site");
    }

    /// <summary>261217Cl 追加 (V1b): I54-P の 1 軸の例で、重心の追従 (×2 は 10·(0.9 + 0.16) = 10.6、10·(0.1 − 0.16) = −0.6) と InCell (−0.6 → 9.4)</summary>
    [Fact]
    public void OneAxisExample_FollowAndInCell()
    {
        var cell = Cell.Create(Matrix3d.Diagonal(10, 10, 10));
        var d = Equal([new(0.9, 0, 0), new(0.1, 0, 0)]);
        Vec3d[] r = [new(0.2, 0, 0), new(0.6, 0, 0)];
        Int3[] image = [new(1, 0, 0), new(0, 0, 0)];
        var follow = Run(d, cell, r, image, 2, PeriodicDisplay.NearLatticePoint, follow: true);
        Close(10.6, follow.X[0]);
        Close(-0.6, follow.X[1]);
        var inCell = Run(d, cell, r, image, 2, PeriodicDisplay.InCell, follow: true);
        Close(0.6, inCell.X[0]); // 1.06 → 0.06
        Close(9.4, inCell.X[1]); // −0.06 → 0.94
        var plain = Run(d, cell, r, image, 2, PeriodicDisplay.InCell);
        Close(1.0, plain.X[0]); // 11.0 → 1.0
        Close(9.8, plain.X[1]); // −0.2 → 9.8
        Assert.All(inCell.Y.Concat(plain.Z), v => Assert.Equal(0, v));
    }

    /// <summary>261217Cl 追加 (V1b): 全原子に共通の大きな像 (±2²⁹) があっても、重心の追従と InCell の表示は像の無いときと同じ (精度を失わない)</summary>
    [Theory]
    [InlineData(1 << 29)]
    [InlineData(-(1 << 29))]
    public void LargeCommonImage_FollowAndInCellAreUnchanged(int common)
    {
        var cell = Cell.Create(Matrix3d.Diagonal(10, 10, 10));
        var d = Equal([new(0.1, 0.1, 0.1), new(0.6, 0.6, 0.6), new(0.35, 0.85, 0.1)], pairA: 0, pairB: 2);
        Vec3d[] r = [new(1.03, 0.98, 1.01), new(5.96, 6.02, 6.04), new(3.51, 8.47, 0.99)];
        Int3[] plain = [default, default, default];
        Int3[] shifted = [new(common, 0, 0), new(common, 0, 0), new(common, 0, 0)];
        foreach (var (mode, follow) in new[] { (PeriodicDisplay.NearLatticePoint, true), (PeriodicDisplay.InCell, true), (PeriodicDisplay.InCell, false) })
        {
            var (p, s) = (Run(d, cell, r, plain, 5, mode, follow), Run(d, cell, r, shifted, 5, mode, follow));
            for (var i = 0; i < 3; i++)
            {
                Close(p.X[i], s.X[i], 1e-9);
                Close(p.Y[i], s.Y[i], 1e-9);
                Close(p.Z[i], s.Z[i], 1e-9);
            }
        }
    }

    /// <summary>261217Cl 追加 (V1b): 静止した FCC は、重心の追従・InCell でも元の位置 (InCell は [0, 1) の内側で、0 の頂点は 0 のまま)</summary>
    [Fact]
    public void StaticLattice_AllModes()
    {
        var plan = new StandardHeatingPlan(cellsPerEdge: 2);
        var lattice = FccLattice.Build(plan.LatticeConstantA, 2, 2, 2);
        var d = DisplayCoordinates.ForPlan(plan);
        var image = new Int3[lattice.PositionsA.Length];
        foreach (var mode in Modes)
            foreach (var follow in new[] { false, true })
            {
                var result = Run(d, lattice.Cell, lattice.PositionsA, image, 10, mode, follow);
                for (var i = 0; i < image.Length; i++)
                {
                    Close(lattice.PositionsA[i].X, result.X[i], 1e-13);
                    Close(lattice.PositionsA[i].Y, result.Y[i], 1e-13);
                    Close(lattice.PositionsA[i].Z, result.Z[i], 1e-13);
                }
            }
    }

    /// <summary>261217Cl 追加 (V1b): 定義に無い周期像の表示は拒む (出力を変えない)</summary>
    [Fact]
    public void RejectsUnknownPeriodicDisplay()
    {
        var cell = Cell.Create(Matrix3d.Diagonal(10, 10, 10));
        var d = Equal([new(0.1, 0, 0), new(0.6, 0, 0)]);
        double[] x = [1, 6], y = [0, 0], z = [0, 0], ox = [7, 7], oy = [7, 7], oz = [7, 7];
        int[] i0 = [0, 0];
        Assert.Throws<ArgumentOutOfRangeException>(() => d.Compute(1, cell, x, y, z, i0, i0, i0, 2, ox, oy, oz, (PeriodicDisplay)7));
        Assert.All(ox, v => Assert.Equal(7, v));
    }
    /// <summary>261217Cl 追加 (V1b、I56-D D339 の反例): a = (10, 0, 0)・b = (6, 8, 0)・c = (0, 0, 10)、d′ = (0.49, 0.40, 0)。成分ごとの round では動かさない (長さ 7.971 Å) が、
    /// いまのセルの最小像は a を 1 つ引いた (−2.7, 3.2, 0) Å (長さ 4.187 Å)。NearLatticePoint・×1・重心の追従でその像に置く</summary>
    [Fact]
    public void NearLatticePoint_UsesTheMetricOfTheCell()
    {
        var cell = Cell.Create(Matrix3d.FromColumns(new(10, 0, 0), new(6, 8, 0), new(0, 0, 10)));
        // 原子 1 は重い (重心はほぼ原子 1 に乗る) ので、原子 0 の d′ ≈ (0.49, 0.40, 0)
        var d = new DisplayCoordinates([new(0, 0, 0), new(0.5, 0.5, 0.5)], [1e-9, 1e9], 1, 0, 1);
        Vec3d[] fractional = [new(0.49, 0.40, 0), new(0.5, 0.5, 0.5)];
        var r = fractional.Select(s => cell.ToCartesian(s)).ToArray();
        var result = Run(d, cell, r, [default, default], 1, PeriodicDisplay.NearLatticePoint, follow: true);
        Close(-2.7, result.X[0], 1e-6);
        Close(3.2, result.Y[0], 1e-6);
        var continuous = Run(d, cell, r, [default, default], 1, PeriodicDisplay.Continuous, follow: true);
        Close(7.3, continuous.X[0], 1e-6);
        Close(3.2, continuous.Y[0], 1e-6);
    }

    /// <summary>261218Cl 追加 (I70-D D477・I71-D D490 の反例、保存した組を開く Controller の退避の前提): a = (1, 0, 0)・b = (0.25, 1, 0)・c = (0, 0, 4096) の極端なセルで、
    /// FCC の 4 点の分率の z を 0.25・0.25・0.75・0.25 にする。重心を除いた z の変位が約 ±0.25 (≈ 1,024 Å) なので、格子点の近くは最小像の候補の上限で InvalidOperationException。
    /// 同じ入力のセルへの折り返しは通る (選んだ対 #1–#2 は z の差 0)。z の差が 0.5 の対 #1–#3 は折り返しでも距離の探索が上限で失敗する (Controller は保存した対へ戻す)</summary>
    [Fact]
    public void ImageSearchLimit_FailsNearTheLatticePointsButNotFoldedIntoTheCell()
    {
        var cell = Cell.Create(Matrix3d.FromColumns(new(1, 0, 0), new(0.25, 1, 0), new(0, 0, 4096)));
        Vec3d[] reference = [new(0, 0, 0), new(0.5, 0.5, 0), new(0.5, 0, 0.5), new(0, 0.5, 0.5)];
        Vec3d[] fractional = [new(0, 0, 0.25), new(0.5, 0.5, 0.25), new(0.5, 0, 0.75), new(0, 0.5, 0.25)];
        var r = fractional.Select(s => cell.ToCartesian(s)).ToArray();
        var images = new Int3[4];
        var d = new DisplayCoordinates(reference, [1.0, 1.0, 1.0, 1.0], 1, 0, 1);
        Assert.Throws<InvalidOperationException>(() => Run(d, cell, r, images, 1, PeriodicDisplay.NearLatticePoint));
        var folded = Run(d, cell, r, images, 1, PeriodicDisplay.InCell);
        Assert.All(folded.X.Concat(folded.Y).Concat(folded.Z), v => Assert.True(double.IsFinite(v)));
        Close(0.625, folded.Sample.SelectedDistanceA, 1e-9); // 最小像は分率 (−0.5, 0.5, 0) = (−0.375, 0.5, 0) Å
        var far = new DisplayCoordinates(reference, [1.0, 1.0, 1.0, 1.0], 1, 0, 2);
        Assert.Throws<InvalidOperationException>(() => Run(far, cell, r, images, 1, PeriodicDisplay.InCell));
    }
}
