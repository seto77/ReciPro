using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Runs;
using ReciPro.Atomistics.Tests.Fixtures;

namespace ReciPro.Atomistics.Tests.Runs;

/// <summary>261217Cl 追加 (A1a、codex2 I40-D D214〜D220・I40-P P195〜P202): 原子ごとの平均位置と変位の共分散。モーメントの Welford と合わせ (2 パスとの一致・1 ± 2⁻³⁰・
/// 失敗した標本は何も変えない)、ブロックを合わせても結果が変わらない (159〜161・319〜321 ブロック)、既知の配置の解析値 (±a/8 の交互の変位・一様な伸縮と並進・一定の変位・
/// 相関の符号・平均セルの恒等式・原子の並べ替え)、観測者と区間の結果 (統計の区間だけ・原子の表は版のある結果だけ・延長の後も前の版は不変)</summary>
public class AtomicDisplacementTests
{
    const double A = 5.3;
    const int Nc = 2;
    static readonly long L0 = BlockStatistics.BaseBlockLength(5, 10);

    /// <summary>FCC 2³ (32 原子) の統計の区間を合成する: 熱力学の標本は 5 歩ごと (格子定数 = ∛V/nc)、構造の標本は 10 歩ごと (StructureProbe で測り、d′ を集計へ)。
    /// order は新しい番号 → 元の格子点の番号 (並べ替えの試験)。集計は合わせる (160) と合わせない (参照) の 2 つを同じ標本で作れる。
    /// offsetA は格子点の静的なずれ (Å、セルとともに伸縮。基準点にも入る: G·sᵢ⁰ の位相が整数でなくなる)。Recorded は構造の標本ごとの d′ の写し (総当たりの照合用)</summary>
    sealed class Synthetic
    {
        readonly LatticeConfiguration lattice;
        readonly int nc;
        readonly StructureProbe probe;
        readonly int[] order;
        readonly Vec3d[] sites;
        readonly double[] wx, wy, wz;
        readonly ObservationPlan plan;
        public readonly Vec3d[] Reference;
        public readonly List<SegmentSamples> Segments = [];
        public readonly List<(long Step, double[] X, double[] Y, double[] Z)> Recorded = [];
        public Func<long, bool>? SkipStructural, SkipThermodynamic;
        /// <summary>261217Cl 追加 (I41 P203 の反例): 包んだ後の整数像に足す (元の番号, 歩) → 像。位置は変えずに d′ だけを整数ずらす</summary>
        public Func<int, long, Int3>? Image;
        /// <summary>261217Cl 追加 (I41-D D221): 熱力学の標本の格子定数を差し替える (Å。非有限の尺度の試験)</summary>
        public double? LatticeConstant;

        /// <summary>nc は超胞の辺の単位胞の数 (261217Cl 追加 I42-P P207: 5 では 2nc が 2 の冪でない)</summary>
        public Synthetic(long baseStep, int[]? order = null, Func<int, Vec3d>? offsetA = null, int nc = Nc, params int[] compactAt)
        {
            (this.nc, lattice, plan) = (nc, FccLattice.Build(A, nc, nc, nc), new ObservationPlan(nc));
            var n = lattice.PositionsA.Length;
            this.order = order ?? Enumerable.Range(0, n).ToArray();
            sites = this.order.Select(i => lattice.PositionsA[i] + (offsetA?.Invoke(i) ?? Vec3d.Zero)).ToArray();
            Reference = sites.Select(r => lattice.Cell.ToFractional(r)).ToArray();
            probe = new StructureProbe(Reference, Enumerable.Repeat(LennardJonesScale.Argon.MassU, n).ToArray(), nc, 0, nc);
            (wx, wy, wz) = (new double[n], new double[n], new double[n]);
            foreach (var c in compactAt.Length == 0 ? [AtomDisplacementMoments.CompactionBlocks] : compactAt)
                Segments.Add(new SegmentSamples(RunSegment.LowStatistics, baseStep, 0) { Moments = new AtomDisplacementMoments(n, baseStep, L0, c), LastStep = baseStep });
        }

        public int AtomCount => order.Length;

        /// <summary>1 歩を足す (displacementA(元の番号, 歩) は Å、scale はセルと格子点の一様な倍率、shiftA は全原子の並進)</summary>
        public void Step(long step, Func<int, long, Vec3d>? displacementA = null, double scale = 1, Vec3d shiftA = default)
        {
            var k = step - Segments[0].BaseStep;
            ThermodynamicSample? thermodynamic = null;
            StructuralSample? structural = null;
            var cell = Cell.Create(scale * lattice.Cell.H);
            if (k % 5 == 0 && SkipThermodynamic?.Invoke(step) != true) thermodynamic = new ThermodynamicSample(step, 30, 0, 0, null, cell.VolumeA3, LatticeConstant ?? Math.Cbrt(cell.VolumeA3) / nc, 0);
            if (k % 10 == 0 && SkipStructural?.Invoke(step) != true)
            {
                var n = order.Length;
                var (x, y, z, ix, iy, iz) = (new double[n], new double[n], new double[n], new int[n], new int[n], new int[n]);
                for (var i = 0; i < n; i++)
                {
                    var r = scale * sites[i] + (displacementA?.Invoke(order[i], step) ?? Vec3d.Zero) + shiftA;
                    var s = Cell.WrapFractional(cell.ToFractional(r), out var image);
                    var wrapped = cell.ToCartesian(s);
                    var extra = Image?.Invoke(order[i], step) ?? default;
                    (x[i], y[i], z[i], ix[i], iy[i], iz[i]) = (wrapped.X, wrapped.Y, wrapped.Z, image.X + extra.X, image.Y + extra.Y, image.Z + extra.Z);
                }
                structural = probe.Measure(step, cell, x, y, z, ix, iy, iz, wx, wy, wz);
                Recorded.Add((step, wx.ToArray(), wy.ToArray(), wz.ToArray()));
            }
            foreach (var s in Segments)
            {
                if (thermodynamic is { } t) s.Thermodynamic.Add(t);
                if (structural is { } u)
                {
                    s.Structural.Add(u);
                    s.Moments!.Add(step, wx, wy, wz);
                }
                (s.LastStep, s.EndStep) = (step, step);
            }
        }

        public void Run(long through, Func<int, long, Vec3d>? displacementA = null, Func<long, double>? scale = null, Vec3d shiftA = default)
        {
            for (var step = Segments[0].LastStep + 1; step <= through; step++) Step(step, displacementA, scale?.Invoke(step) ?? 1, shiftA);
        }

        public AtomicDisplacementStatistics Result(int index = 0) => AtomicDisplacementStatistics.From(Segments[index], plan, Reference, true);
    }

    /// <summary>決まった乱数 (Box–Muller の正規分布)</summary>
    static Func<double> Gaussian(int seed)
    {
        var random = new Random(seed);
        return () => Math.Sqrt(-2 * Math.Log(1 - random.NextDouble())) * Math.Cos(2 * Math.PI * random.NextDouble());
    }

    /// <summary>Welford の更新と合わせ (長さ 7 のブロック・4 個で合わせる) の全体が、2 パスの平均 (相対 10⁻¹²) と中心化した二次モーメント (相対 10⁻¹⁰) と一致する。
    /// 1 ± 2⁻³⁰ の 2 標本の分散は正確に 2⁻⁶⁰ (素の二乗和の差では 0 になる。I40-P P196)。
    /// 261217Cl 追加 (I41): 射影 p = x + y + z の平均と二次モーメントも</summary>
    [Fact]
    public void MomentsMatchTwoPass()
    {
        const int n = 3, count = 200;
        var normal = Gaussian(1);
        const int w = AtomDisplacementMoments.Components;
        var data = new double[count, n, 4]; // x・y・z と p = x + y + z (集計と同じ順で足す)
        for (var t = 0; t < count; t++)
            for (var i = 0; i < n; i++)
            {
                for (var c = 0; c < 3; c++) data[t, i, c] = 1000 * i + 0.01 * normal() + (c == 0 ? 0.3 * data[Math.Max(t - 1, 0), i, 1] : 0);
                data[t, i, 3] = data[t, i, 0] + data[t, i, 1] + data[t, i, 2];
            }
        var moments = new AtomDisplacementMoments(n, 5, 7, 4);
        for (var t = 0; t < count; t++)
        {
            var (x, y, z) = (new double[n], new double[n], new double[n]);
            for (var i = 0; i < n; i++) (x[i], y[i], z[i]) = (data[t, i, 0], data[t, i, 1], data[t, i, 2]);
            moments.Add(5 + 3 * (t + 1), x, y, z);
        }
        Assert.Equal((200L, 605L), (moments.SampleCount, moments.LastSampleStep));
        Assert.True(moments.BlockSteps > 7 && moments.ClosedBlocks < 4, $"{moments.BlockSteps} {moments.ClosedBlocks}");
        var total = new double[n * w];
        long merged = 0;
        for (var j = 0; j < moments.ClosedBlocks; j++)
        {
            AtomDisplacementMoments.Merge(total, merged, moments.Block(j), moments.BlockCount(j));
            merged += moments.BlockCount(j);
        }
        AtomDisplacementMoments.Merge(total, merged, moments.Current, moments.CurrentCount);
        merged += moments.CurrentCount;
        Assert.Equal(count, merged);
        for (var i = 0; i < n; i++)
        {
            var mean = new double[4];
            for (var c = 0; c < 4; c++)
            {
                for (var t = 0; t < count; t++) mean[c] += data[t, i, c];
                mean[c] /= count;
                Near.Relative(mean[c], total[w * i + (c == 3 ? 9 : c)], 1e-12, $"mean {i} {c}");
            }
            double Moment(int p, int q)
            {
                var m = 0.0;
                for (var t = 0; t < count; t++) m += (data[t, i, p] - mean[p]) * (data[t, i, q] - mean[q]);
                return m;
            }
            // 平均 1000 に揺らぎ 0.01 (条件数 10⁵): 2 パスの参照も相対 10⁻¹¹ の丸めを持つ。非対角は √(M_pp·M_qq) を尺度に
            foreach (var (slot, p, q) in new[] { (3, 0, 0), (4, 1, 1), (5, 2, 2), (6, 0, 1), (7, 0, 2), (8, 1, 2), (10, 3, 3) })
                Near.Absolute(Moment(p, q), total[w * i + slot], 1e-10 * Math.Sqrt(Moment(p, p) * Moment(q, q)), $"moment {i} {p}{q}");
        }
        var tiny = new AtomDisplacementMoments(1, 0, 10);
        var e = Math.ScaleB(1, -30);
        tiny.Add(1, [1 + e], [0], [0]);
        tiny.Add(2, [1 - e], [0], [0]);
        Assert.Equal(Math.ScaleB(1, -60), tiny.Current[3] / tiny.CurrentCount);
        Assert.Equal(1.0, tiny.Current[0]);
    }

    /// <summary>261217Cl 追加 (I41-P P204・I41-D P205): 隣り合う 2 値 (0.375 + 2⁻⁵⁴, 0.375, 0)・(0.375, 0.375 + 2⁻⁵⁴, 0) の共分散は正確に
    /// Cxx = Cyy = u²/4・Cxy = −u²/4 (u = 2⁻⁵⁴)。成分ごとの丸めた平均との差を使うと Cxx·Cyy &lt; Cxy² になり得た。射影 p の分散は 0</summary>
    [Fact]
    public void AdjacentValuesKeepCovarianceConsistent()
    {
        var u = Math.ScaleB(1, -54);
        var moments = new AtomDisplacementMoments(1, 0, 10);
        moments.Add(1, [0.375 + u], [0.375], [0]);
        moments.Add(2, [0.375], [0.375 + u], [0]);
        var c = moments.Current;
        var (xx, yy, xy) = (c[3] / 2, c[4] / 2, c[6] / 2);
        Assert.Equal((u * u / 4, u * u / 4, -u * u / 4), (xx, yy, xy));
        Assert.True(xx * yy >= xy * xy);
        Assert.Equal(0.0, c[10]);
    }

    /// <summary>261217Cl 追加 (I41-D P203・I41-P P203): 原子 1・2 が交互に ±v の整数像を持つ (v = (100000001, 2, −100000003) と (99973879, −153265182, 53291303)、
    /// 成分の和は 0)。111・222 の G·v は整数で Var(p) = 0 なので、ガウス近似は 1、観測との差は 0、SE も 0 に近い (6 成分の二次形式では打ち消しで 139・0.25・10⁶⁷ に壊れた)。
    /// 200 では Cxx が大きく、2 原子の寄与は消える: R₂₀₀ = (30/32)²</summary>
    [Fact]
    public void GaussianProjectionSurvivesCancellation()
    {
        foreach (var v in new[] { new Int3(100000001, 2, -100000003), new Int3(99973879, -153265182, 53291303) })
        {
            var synthetic = new Synthetic(0)
            {
                Image = (i, step) => i is not (1 or 2) ? default : (i == 1) == (step / 10 % 2 == 0) ? v : new Int3(-v.X, -v.Y, -v.Z),
            };
            synthetic.Run(25 * L0);
            var r = synthetic.Result();
            Assert.True(r.UIsoA2.Value > 1e14, $"{r.UIsoA2}");
            foreach (var (g, name) in new[] { (r.G111, "111"), (r.G222, "222") })
            {
                Near.Absolute(1, g.GaussianIntensity!.Value, 1e-12, $"Gaussian {name}");
                Near.Absolute(0, g.Difference.Value!.Value, 1e-12, $"difference {name}");
                Assert.True(g.Difference.StandardError < 1e-12, $"{name} {g.Difference}");
            }
            Near.Relative(30.0 / 32 * (30.0 / 32), r.G200.GaussianIntensity!.Value, 1e-12, "Gaussian 200");
        }
    }

    /// <summary>261217Cl 追加 (I41-D D221・I41-P P205): 平均セルの尺度 (nc·ā)² があふれる (または ā = 0) と要約は NonFiniteValue で原子の表も出さない。
    /// 尺度は有限でも原子の U があふれれば表を出さない (NaN・∞ の入った表を公開しない)</summary>
    [Fact]
    public void NonFiniteValuesWithholdTheTable()
    {
        var huge = new Synthetic(0) { LatticeConstant = 1e155 };
        huge.Run(300, (i, step) => new Vec3d(0.01 * (i % 3) * (step / 10 % 2), 0, 0));
        var r = huge.Result();
        Assert.Equal((EstimateIssue.NonFiniteValue, (double?)null), (r.UIsoA2.Issue, r.LatticeConstantA));
        Assert.Null(r.Atoms);
        var zero = new Synthetic(0) { LatticeConstant = 0 }; // 尺度は有限 (0) でも ā ≤ 0 なら要約も表も出さない
        zero.Run(300, (i, step) => new Vec3d(0.01 * (i % 3) * (step / 10 % 2), 0, 0));
        var z = zero.Result();
        Assert.Equal((EstimateIssue.NonFiniteValue, (double?)null), (z.UIsoA2.Issue, z.LatticeConstantA));
        Assert.Null(z.Atoms);
        var v = new Int3(100000001, 2, -100000003);
        var overflow = new Synthetic(0) { LatticeConstant = 1e150, Image = (i, step) => i == 1 && step / 10 % 2 == 0 ? v : default };
        overflow.Run(300);
        var o = overflow.Result();
        Assert.Null(o.Atoms);
        Assert.Null(o.MeanUA2); // 261217Cl 追加 (I42-D D229・I42-P D228): 平均の U があふれたら出さない
        var tiny = new Synthetic(0) { LatticeConstant = 1e-170 }; // 261217Cl 追加 (I42-D D229): 正の ā でも尺度 (nc·ā)² が 0 へアンダーフロー
        tiny.Run(300, (i, step) => new Vec3d(0.01 * (i % 3) * (step / 10 % 2), 0, 0));
        var t = tiny.Result();
        Assert.Equal((EstimateIssue.NonFiniteValue, (double?)null), (t.UIsoA2.Issue, t.LatticeConstantA));
        Assert.Null(t.Atoms);
        var finite = new Synthetic(0) { Image = (i, step) => i == 1 && step / 10 % 2 == 0 ? v : default };
        finite.Run(300);
        Assert.Equal(32, finite.Result().Atoms!.Count);
    }

    /// <summary>261217Cl 追加 (I42-P P207・I42-D P210): nc = 5 (500 原子)、原子 0・1 は不動、残りは半数ずつ逆向きの静止した変位で、整数部分は像に持つ。
    /// ① x に ±(2³⁰ + δ) (δ = 52429·2⁻²²): 位相の積 f·m を先に丸めると小数部分が消えた。② (±2²⁹, ±0.0125, ∓2²⁹): p = x + y + z を素直に足すと小数部分が消えた。
    /// どちらも C = 0 なのでガウス近似と観測は一致する (差は 10⁻¹² 未満。直す前は 10⁻⁶)。nc = 4 では倍率が 2 の冪で差が出ない</summary>
    [Fact]
    public void GaussianPhaseKeepsTheFractionOfALargeImage()
    {
        const int nc = 5;
        var delta = 52429 * Math.ScaleB(1, -22);
        foreach (var (image, fraction) in new[] { (new Int3(1 << 30, 0, 0), new Vec3d(delta, 0, 0)), (new Int3(1 << 29, 0, -(1 << 29)), new Vec3d(0, 0.0125, 0)) })
        {
            var synthetic = new Synthetic(0, null, null, nc) { Image = (i, step) => i < 2 ? default : i % 2 == 0 ? image : new Int3(-image.X, -image.Y, -image.Z) };
            synthetic.Run(30, (i, step) => i < 2 ? Vec3d.Zero : (i % 2 == 0 ? 1 : -1) * nc * A * fraction);
            var r = synthetic.Result();
            Assert.Equal((500, 3L), (synthetic.AtomCount, r.SampleCount));
            Assert.Equal(0.0, r.UIsoA2.Value);
            foreach (var (g, name) in new[] { (r.G111, "111"), (r.G222, "222"), (r.G200, "200") })
                Near.Absolute(0, g.Difference.Value!.Value, 1e-12, $"{image} difference {name}");
            Assert.True(r.G200.GaussianIntensity < 0.9 || r.G222.GaussianIntensity < 0.9, $"{r.G200.GaussianIntensity} {r.G222.GaussianIntensity}"); // 位相が効く配置であること
        }
    }

    /// <summary>261217Cl 追加 (I41-D D223・I41-P D221): 変位の出力は 3 つとも渡すか、どれも渡さない。一部だけ・長さ違い・重なりは例外で、何も書かない</summary>
    [Fact]
    public void MeasureRejectsInvalidDisplacementOutputs()
    {
        var lattice = FccLattice.Build(A, Nc, Nc, Nc);
        var n = lattice.PositionsA.Length;
        var reference = lattice.PositionsA.Select(r => lattice.Cell.ToFractional(r)).ToArray();
        var probe = new StructureProbe(reference, Enumerable.Repeat(LennardJonesScale.Argon.MassU, n).ToArray(), Nc, 0, Nc);
        var (x, y, z) = (lattice.PositionsA.Select(r => r.X).ToArray(), lattice.PositionsA.Select(r => r.Y).ToArray(), lattice.PositionsA.Select(r => r.Z).ToArray());
        var image = new int[n];
        var (a, b, c) = (Enumerable.Repeat(7.0, n).ToArray(), Enumerable.Repeat(7.0, n).ToArray(), Enumerable.Repeat(7.0, 2 * n).ToArray());
        Assert.Throws<ArgumentException>(() => probe.Measure(0, lattice.Cell, x, y, z, image, image, image, default, b, c.AsSpan(0, n)));
        Assert.Throws<ArgumentException>(() => probe.Measure(0, lattice.Cell, x, y, z, image, image, image, a, b, default));
        Assert.Throws<ArgumentException>(() => probe.Measure(0, lattice.Cell, x, y, z, image, image, image, a, b, c));
        Assert.Throws<ArgumentException>(() => probe.Measure(0, lattice.Cell, x, y, z, image, image, image, a, a, c.AsSpan(0, n)));
        Assert.Throws<ArgumentException>(() => probe.Measure(0, lattice.Cell, x, y, z, image, image, image, a, c.AsSpan(0, n), c.AsSpan(n / 2, n)));
        Assert.All(a.Concat(b).Concat(c), v => Assert.Equal(7.0, v));
        probe.Measure(0, lattice.Cell, x, y, z, image, image, image, a, b, c.AsSpan(n, n));
        Assert.All(a.Concat(b).Concat(c.Skip(n)), v => Assert.Equal(0.0, v, 1e-15));
    }

    /// <summary>261217Cl 追加 (I41-D P204): tr U の原子間の SD は分率で散らばりを求めてから尺度を掛ける。σ = 1 Å に対して 10⁻⁷⁹・10⁻⁸⁰・10⁸⁰ Å でも
    /// U_iso/σ² と SD/σ² が丸めの範囲で同じ (Å² で二乗すると 0 や null になった)。原子の表も有限</summary>
    [Fact]
    public void TraceSpreadDoesNotDependOnTheScale()
    {
        double[]? expected = null;
        foreach (var (sigma, epsilon) in new[] { (1.0, 1.0), (1e-79, 1e-12), (1e-80, 1e-12), (1e80, 1e20) })
        {
            var x = new HeatingExperiment(new StandardHeatingPlan(scale: new LennardJonesScale(sigma, epsilon, 1), cellsPerEdge: 4, equilibrationSteps: 7, statisticsSteps: 40));
            AdvanceTo(x, AdvanceStopReason.AwaitingHeating);
            var d = x.CompletedResults[^1].Displacements!;
            var actual = new[] { d.UIsoA2.Value!.Value / (sigma * sigma), d.TraceStandardDeviationA2!.Value / (sigma * sigma), d.MeanPositionRmsA!.Value / sigma, d.Atoms![5].UA2.Trace / (sigma * sigma) };
            Assert.All(actual, v => Assert.True(double.IsFinite(v) && v > 0, $"{sigma}: {string.Join(", ", actual)}"));
            expected ??= actual;
            for (var k = 0; k < actual.Length; k++) Near.Relative(expected[k], actual[k], 1e-9, $"{sigma} {k}");
        }
        Near.Relative(4.43831244e-5, expected![0], 1e-6, "U_iso/σ²");
        Near.Relative(9.545216e-5, expected[1], 1e-5, "SD/σ²");
    }

    /// <summary>失敗する標本 (非有限・歩の逆行・ブロックの飛び・長さの違い) は何も変えず、その後の正しい標本は失敗が無かったときと同じ結果になる (I40-D D214)</summary>
    [Fact]
    public void RejectedSamplesChangeNothing()
    {
        var (a, b) = (new AtomDisplacementMoments(2, 0, 10), new AtomDisplacementMoments(2, 0, 10));
        foreach (var m in new[] { a, b })
        {
            m.Add(3, [0.1, 0.2], [0.3, 0.4], [0.5, 0.6]);
            m.Add(12, [0.2, 0.1], [0.4, 0.3], [0.6, 0.5]);
        }
        var before = (a.SampleCount, a.LastSampleStep, a.ClosedBlocks, a.CurrentCount, a.Current.ToArray(), a.Block(0).ToArray());
        Assert.Throws<ArgumentException>(() => a.Add(13, [double.NaN, 0], [0, 0], [0, 0]));
        Assert.Throws<ArgumentException>(() => a.Add(13, [0, 0], [0, double.PositiveInfinity], [0, 0]));
        Assert.Throws<ArgumentOutOfRangeException>(() => a.Add(12, [0, 0], [0, 0], [0, 0]));
        Assert.Throws<InvalidOperationException>(() => a.Add(31, [0, 0], [0, 0], [0, 0]));
        Assert.Throws<ArgumentException>(() => a.Add(13, [0], [0], [0]));
        Assert.Equal(before.Item1, a.SampleCount);
        Assert.Equal((before.Item2, before.Item3, before.Item4), (a.LastSampleStep, a.ClosedBlocks, a.CurrentCount));
        Assert.Equal(before.Item5, a.Current.ToArray());
        Assert.Equal(before.Item6, a.Block(0).ToArray());
        foreach (var m in new[] { a, b }) m.Add(21, [0.3, 0.3], [0.2, 0.1], [0.0, 0.7]);
        Assert.Equal(b.Current.ToArray(), a.Current.ToArray());
        Assert.Equal((b.SampleCount, b.ClosedBlocks), (a.SampleCount, a.ClosedBlocks));
    }

    static void SameEstimate(Estimate expected, Estimate actual, string what)
    {
        Assert.True((expected.Status, expected.SampleCount, expected.BlockLengthSteps, expected.BlockCount, expected.SeThroughStep, expected.Issue)
            == (actual.Status, actual.SampleCount, actual.BlockLengthSteps, actual.BlockCount, actual.SeThroughStep, actual.Issue), $"{what}: {expected} vs {actual}");
        Near.Absolute(expected.Value!.Value, actual.Value!.Value, 1e-12 * Math.Max(1, Math.Abs(expected.Value.Value)), $"{what} value");
        if (expected.StandardError is double se) Near.Relative(se, actual.StandardError!.Value, 1e-9, $"{what} SE");
        else Assert.Null(actual.StandardError);
        foreach (var (e, x, name) in new[] { (expected.ShortRatio, actual.ShortRatio, "short"), (expected.LongRatio, actual.LongRatio, "long"), (expected.LagOneCorrelation, actual.LagOneCorrelation, "lag") })
            if (e is double v) Near.Absolute(v, x!.Value, 1e-9, $"{what} {name}");
            else Assert.Null(x);
    }

    /// <summary>160 個で隣どうしを合わせた集計と合わせない集計で、U_iso とガウス近似との差の値・SE・状態・段、原子の表が丸めの範囲で同じ (159・160・161・319・320・321 ブロックと
    /// ブロックの途中。I40-D D215・I40-P D217)。揺らぐセルと、AR(1) で相関した変位で</summary>
    [Fact]
    public void CompactionDoesNotChangeTheResult()
    {
        var synthetic = new Synthetic(30, null, null, Nc, AtomDisplacementMoments.CompactionBlocks, 4096);
        var normal = Gaussian(2);
        var state = new Vec3d[synthetic.AtomCount];
        var lastStep = -1L;
        Vec3d Displacement(int i, long step)
        {
            if (step != lastStep && i == 0)
            {
                lastStep = step;
                for (var j = 0; j < state.Length; j++) state[j] = 0.9 * state[j] + 0.04 * new Vec3d(normal(), normal(), normal());
            }
            return state[i];
        }
        double Scale(long step) => 1 + 0.002 * Math.Sin(step / 1700.0) + 0.0005 * Math.Sin(step / 37.0);
        var checkpoints = new long[] { 159, 160, 161, 319, 320, 321 }.Select(m => 30 + m * L0).Append(30 + 160 * L0 + 130).Order().ToArray();
        var compacted = false;
        foreach (var through in checkpoints)
        {
            synthetic.Run(through, Displacement, Scale);
            var (x, y) = (synthetic.Result(0), synthetic.Result(1));
            compacted |= synthetic.Segments[0].Moments!.BlockSteps > L0;
            SameEstimate(y.UIsoA2, x.UIsoA2, $"U_iso at {through}");
            foreach (var (e, a, name) in new[] { (y.G111, x.G111, "111"), (y.G222, x.G222, "222"), (y.G200, x.G200, "200") })
            {
                SameEstimate(e.Difference, a.Difference, $"difference {name} at {through}");
                Near.Relative(e.GaussianIntensity!.Value, a.GaussianIntensity!.Value, 1e-12, $"Gaussian {name}");
            }
            Assert.True(x.UIsoA2.StandardError > 0 && x.UIsoA2.BlockCount >= 20, $"{x.UIsoA2}");
            for (var i = 0; i < synthetic.AtomCount; i++)
            {
                Near.Relative(y.Atoms![i].UA2.Trace, x.Atoms![i].UA2.Trace, 1e-12, $"tr U {i}");
                Near.Absolute(y.Atoms[i].MeanDisplacementFractional.X, x.Atoms[i].MeanDisplacementFractional.X, 1e-15, $"μx {i}");
                Near.Absolute(y.Atoms[i].CovarianceFractional.XY, x.Atoms[i].CovarianceFractional.XY, 1e-17, $"Cxy {i}");
            }
        }
        Assert.True(compacted);
        Assert.Equal(4 * L0, synthetic.Segments[0].Moments!.BlockSteps); // 160 と 320 ブロックで 2 回合わせた
        Assert.Equal(L0, synthetic.Segments[1].Moments!.BlockSteps);
    }

    /// <summary>半分ずつ逆向きに ±a/8 (x) の変位、次の標本で反転 (I40-D D220 の表): Uxx = a²/64、U_iso = a²/192、観測 R₁₁₁ = 0.5・R₂₂₂ = R₂₀₀ = 0、
    /// ガウス近似 R₁₁₁ = e^(−π²/16) = 0.5396…・R₂₂₂ = R₂₀₀ = e^(−π²/4) = 0.0848…</summary>
    [Fact]
    public void AlternatingDisplacementsGiveAnalyticValues()
    {
        var synthetic = new Synthetic(0);
        synthetic.Run(200, (i, step) => new Vec3d((i % 2 == 0 ? 1 : -1) * (step / 10 % 2 == 0 ? 1 : -1) * A / 8, 0, 0));
        var r = synthetic.Result();
        Assert.Equal((20L, EstimateStatus.MeanOnly), (r.SampleCount, r.UIsoA2.Status));
        Near.Relative(A * A / 192, r.UIsoA2.Value!.Value, 1e-12, "U_iso");
        Near.Relative(A * A / 64, r.MeanUA2!.Value.XX, 1e-12, "Uxx");
        foreach (var v in new[] { r.MeanUA2.Value.YY, r.MeanUA2.Value.ZZ, r.MeanUA2.Value.XY, r.MeanUA2.Value.XZ, r.MeanUA2.Value.YZ }) Near.Absolute(0, v, 1e-14, "other U");
        Near.Absolute(0, r.MeanPositionRmsA!.Value, 1e-12, "mean position");
        Near.Absolute(0, r.TraceStandardDeviationA2!.Value, 1e-12, "trace spread");
        var (g111, g4) = (Math.Exp(-Math.PI * Math.PI / 16), Math.Exp(-Math.PI * Math.PI / 4));
        Near.Relative(0.53964149, g111, 1e-8, "reference");
        Near.Relative(g111, r.G111.GaussianIntensity!.Value, 1e-12, "Gaussian 111");
        Near.Relative(g4, r.G222.GaussianIntensity!.Value, 1e-12, "Gaussian 222");
        Near.Relative(g4, r.G200.GaussianIntensity!.Value, 1e-12, "Gaussian 200");
        Near.Absolute(0.5 - g111, r.G111.Difference.Value!.Value, 1e-12, "difference 111");
        Near.Absolute(-g4, r.G222.Difference.Value!.Value, 1e-12, "difference 222");
        Near.Absolute(-g4, r.G200.Difference.Value!.Value, 1e-12, "difference 200");
        Assert.All(r.Atoms!, x => Near.Relative(A * A / 64, x.UA2.XX, 1e-12, "atom Uxx"));
    }

    /// <summary>一様な伸縮だけ・全原子の共通の並進 (周期の境界をまたぐ) では μ・C・U が丸めの範囲で 0、ガウス近似と観測の R が 1 で差が 0。
    /// 時間的に一定の異なる変位では μ が重心を除いた変位、C は正確に 0 (I40-P P201 の表)</summary>
    [Fact]
    public void RigidMotionsAndStaticDisplacements()
    {
        foreach (var shift in new[] { Vec3d.Zero, new Vec3d(0.37 * A, -1.2 * A, 2.9 * Nc * A) })
        {
            var synthetic = new Synthetic(0);
            synthetic.Run(300, null, step => 1 + 0.01 * Math.Sin(step / 23.0), shift);
            var r = synthetic.Result();
            Near.Absolute(0, r.UIsoA2.Value!.Value, 1e-24, "U_iso");
            Near.Absolute(0, r.MeanPositionRmsA!.Value, 1e-12, "mean position");
            foreach (var g in new[] { r.G111, r.G222, r.G200 })
            {
                Near.Absolute(1, g.GaussianIntensity!.Value, 1e-13, "Gaussian");
                Near.Absolute(0, g.Difference.Value!.Value, 1e-13, "difference");
            }
        }
        var normal = Gaussian(3);
        var fixedDisplacement = Enumerable.Range(0, 32).Select(_ => 0.05 * new Vec3d(normal(), normal(), normal())).ToArray();
        var still = new Synthetic(0);
        still.Run(300, (i, _) => fixedDisplacement[i]);
        var s = still.Result();
        Assert.Equal(0.0, s.UIsoA2.Value!.Value);
        Assert.All(s.Atoms!, x => Assert.Equal(default, x.CovarianceFractional));
        var mean = fixedDisplacement.Aggregate(Vec3d.Zero, (p, q) => p + q) / 32;
        for (var i = 0; i < 32; i++)
        {
            var expected = (fixedDisplacement[i] - mean) / (Nc * A);
            var actual = s.Atoms![i].MeanDisplacementFractional;
            Near.Absolute(0, (expected - actual).Length, 1e-15, $"μ {i}");
            Assert.Equal(s.Atoms[i].ReferenceFractional + actual, s.Atoms[i].MeanFractional);
        }
        Near.Relative(Math.Sqrt(fixedDisplacement.Select(d => (d - mean).LengthSquared).Average()), s.MeanPositionRmsA!.Value, 1e-12, "mean position RMS");
    }

    /// <summary>固定のセルでは (1/N)Σ⟨|H d′ᵢ|²⟩ = ⟨M⟩ = 3U_iso + (平均位置の RMS)² (I40-P P197)。(1, ±1, 0) に沿った変位の xy の共分散の符号。
    /// 原子の順を基準点と一緒に並べ替えると、原子の表は同じ並べ替え・平均と反射は丸めの範囲で不変 (I40-D D220)</summary>
    [Fact]
    public void IdentitiesCorrelationsAndPermutation()
    {
        Vec3d Random3(int seed, int i, long step)
        {
            var random = new Random(unchecked((int)(seed * 1_000_003L + i * 7_919L + step * 104_729L)));
            return 0.06 * new Vec3d(random.NextDouble() - 0.5, random.NextDouble() - 0.5, random.NextDouble() - 0.5) + new Vec3d(0.01 * (i % 5), 0, -0.02 * (i % 3));
        }
        var plain = new Synthetic(0);
        plain.Run(2000, (i, step) => Random3(4, i, step));
        var r = plain.Result();
        var m = plain.Segments[0].Structural.Average(x => x.MeanSquaredDisplacementA2);
        Near.Relative(m, 3 * r.UIsoA2.Value!.Value + r.MeanPositionRmsA!.Value * r.MeanPositionRmsA.Value, 1e-12, "identity");
        Near.Relative(r.UIsoA2.Value.Value, r.MeanUA2!.Value.Trace / 3, 1e-12, "trace of mean U");

        foreach (var sign in new[] { 1, -1 })
        {
            var correlated = new Synthetic(0);
            correlated.Run(1000, (i, step) => Random3(5, i, step).X * new Vec3d(1, sign, 0));
            Assert.All(correlated.Result().Atoms!, x => Near.Relative(sign * x.CovarianceFractional.XX, x.CovarianceFractional.XY, 1e-12, "Cxy"));
        }

        var order = Enumerable.Range(0, 32).Select(i => (i * 13 + 7) % 32).ToArray();
        var permuted = new Synthetic(0, order);
        permuted.Run(2000, (i, step) => Random3(4, i, step));
        var p = permuted.Result();
        Near.Relative(r.UIsoA2.Value.Value, p.UIsoA2.Value!.Value, 1e-13, "U_iso");
        Near.Relative(r.G222.GaussianIntensity!.Value, p.G222.GaussianIntensity!.Value, 1e-13, "Gaussian 222");
        Near.Absolute(r.G200.Difference.Value!.Value, p.G200.Difference.Value!.Value, 1e-13, "difference 200");
        for (var i = 0; i < 32; i++)
        {
            Assert.Equal(i, p.Atoms![i].AtomId);
            Assert.Equal(r.Atoms![order[i]].ReferenceFractional, p.Atoms[i].ReferenceFractional);
            Near.Relative(r.Atoms[order[i]].UA2.Trace, p.Atoms[i].UA2.Trace, 1e-12, $"tr U {i}");
        }
    }

    /// <summary>(from, to] の標本から、(skipFrom, skipTo] を除いて、U_iso と [観測 − ガウス近似] の 3 反射を 2 パスで素直に求める (総当たりの参照)</summary>
    static double[] Direct(Synthetic s, long from, long to, long skipFrom = -1, long skipTo = -1)
    {
        bool In(long step) => step > from && step <= to && !(step > skipFrom && step <= skipTo);
        var segment = s.Segments[0];
        var a = segment.Thermodynamic.Where(x => In(x.Step)).Average(x => x.LatticeConstantA);
        var samples = s.Recorded.Where(x => In(x.Step)).ToArray();
        var observed = segment.Structural.Where(x => In(x.Step)).ToArray();
        var n = s.AtomCount;
        Vec3d[] g = [new(Nc, Nc, Nc), new(2 * Nc, 2 * Nc, 2 * Nc), new(2 * Nc, 0, 0)];
        var trace = 0.0;
        var amplitude = new System.Numerics.Complex[3];
        for (var i = 0; i < n; i++)
        {
            var mu = new Vec3d(samples.Average(x => x.X[i]), samples.Average(x => x.Y[i]), samples.Average(x => x.Z[i]));
            var c = new double[3, 3];
            foreach (var x in samples)
            {
                var d = new[] { x.X[i] - mu.X, x.Y[i] - mu.Y, x.Z[i] - mu.Z };
                for (var p = 0; p < 3; p++)
                    for (var q = 0; q < 3; q++) c[p, q] += d[p] * d[q] / samples.Length;
            }
            trace += c[0, 0] + c[1, 1] + c[2, 2];
            for (var r = 0; r < 3; r++)
            {
                var gv = new[] { g[r].X, g[r].Y, g[r].Z };
                var quadratic = 0.0;
                for (var p = 0; p < 3; p++)
                    for (var q = 0; q < 3; q++) quadratic += gv[p] * c[p, q] * gv[q];
                amplitude[r] += System.Numerics.Complex.FromPolarCoordinates(Math.Exp(-2 * Math.PI * Math.PI * quadratic), -2 * Math.PI * Vec3d.Dot(g[r], s.Reference[i] + mu));
            }
        }
        var result = new double[4];
        result[0] = Nc * a * (Nc * a) * trace / n / 3;
        var mean = new[] { observed.Aggregate(System.Numerics.Complex.Zero, (p, x) => p + x.S111), observed.Aggregate(System.Numerics.Complex.Zero, (p, x) => p + x.S222),
            observed.Aggregate(System.Numerics.Complex.Zero, (p, x) => p + x.S200) };
        for (var r = 0; r < 3; r++) result[1 + r] = Math.Pow((mean[r] / observed.Length).Magnitude, 2) - Math.Pow((amplitude[r] / n).Magnitude, 2);
        return result;
    }

    /// <summary>総当たりのジャックナイフの SE (段の長さ length・最初の m 個のブロック)</summary>
    static double[] DirectSe(Synthetic s, long length, long m)
    {
        var b = s.Segments[0].BaseStep;
        var f = Enumerable.Range(0, (int)m).Select(j => Direct(s, b, b + m * length, b + j * length, b + (j + 1) * length)).ToArray();
        return Enumerable.Range(0, 4).Select(w =>
        {
            var mean = f.Average(x => x[w]);
            return Math.Sqrt((m - 1.0) / m * f.Sum(x => (x[w] - mean) * (x[w] - mean)));
        }).ToArray();
    }

    /// <summary>除外後のモーメントを前後の累積から作るジャックナイフが、各ブロックを除いて 2 パスで素直に求めた U_iso と [観測 − ガウス近似] の SE・3 段の比・値と一致する
    /// (I40-P P198・P200)。格子点に静的なずれ (G·sᵢ⁰ の位相が効く)、xy の相関した変位 (非対角の GᵀCG)、揺らぐセル (ā も同じブロックで除く) で。原子の表の μ・C も 2 パスと一致</summary>
    [Fact]
    public void LeaveOneOutMatchesBruteForce()
    {
        var normal = Gaussian(6);
        var offsets = Enumerable.Range(0, 32).Select(_ => 0.15 * new Vec3d(normal(), normal(), normal())).ToArray();
        var synthetic = new Synthetic(30, null, i => offsets[i]);
        var state = new Vec3d[32];
        var lastStep = -1L;
        Vec3d Displacement(int i, long step)
        {
            if (step != lastStep && i == 0)
            {
                lastStep = step;
                for (var j = 0; j < 32; j++)
                {
                    var e = new Vec3d(normal(), normal(), normal());
                    state[j] = 0.8 * state[j] + 0.05 * new Vec3d(e.X + 0.6 * e.Y, e.Y, e.Z);
                }
            }
            return state[i];
        }
        synthetic.Run(30 + 80 * L0 + 37, Displacement, step => 1 + 0.003 * Math.Sin(step / 900.0));
        var r = synthetic.Result();
        var estimates = new[] { r.UIsoA2, r.G111.Difference, r.G222.Difference, r.G200.Difference };
        var u = r.UIsoA2;
        Assert.Equal((4 * L0, 20L), (u.BlockLengthSteps, u.BlockCount)); // m0 = 80: 採用は 4L₀ × 20、比は 2L₀ × 40 と L₀ × 80
        var full = Direct(synthetic, 30, synthetic.Segments[0].LastStep);
        var (top, middle, shortest) = (DirectSe(synthetic, 4 * L0, 20), DirectSe(synthetic, 2 * L0, 40), DirectSe(synthetic, L0, 80));
        for (var w = 0; w < 4; w++)
        {
            var e = estimates[w];
            Near.Absolute(full[w], e.Value!.Value, 1e-12 * Math.Max(1e-3, Math.Abs(full[0])), $"value {w}");
            Near.Relative(top[w], e.StandardError!.Value, 1e-8, $"SE {w}");
            Near.Relative(middle[w] / shortest[w], e.ShortRatio!.Value, 1e-8, $"short ratio {w}");
            Near.Relative(top[w] / middle[w], e.LongRatio!.Value, 1e-8, $"long ratio {w}");
        }
        Assert.True(Math.Abs(r.MeanUA2!.Value.XY) > 0.1 * r.MeanUA2.Value.XX, $"{r.MeanUA2}");
    }

    /// <summary>構造の標本か熱力学の標本 (ā) が 1 つ欠けると、完成ブロックの標本数がそろわないので SE を出さない (MeanOnly・MissingSamples。I29-D D157 と同じ規則)。
    /// 欠けなければ SE を出す</summary>
    [Fact]
    public void MissingSampleWithholdsTheSe()
    {
        foreach (var (structural, thermodynamic) in new[] { (1230L, -1L), (-1L, 1235L), (-1L, -1L) })
        {
            var normal = Gaussian(7);
            var synthetic = new Synthetic(0) { SkipStructural = step => step == structural, SkipThermodynamic = step => step == thermodynamic };
            synthetic.Run(25 * L0, (i, step) => 0.05 * new Vec3d(normal(), normal(), normal()), step => 1 + 0.002 * Math.Sin(step / 300.0));
            var r = synthetic.Result();
            var complete = structural < 0 && thermodynamic < 0;
            foreach (var e in new[] { r.UIsoA2, r.G111.Difference, r.G222.Difference, r.G200.Difference })
                if (complete) Assert.True(e.StandardError > 0 && e.Issue == EstimateIssue.None, $"{e}");
                else Assert.Equal((EstimateStatus.MeanOnly, EstimateIssue.MissingSamples, (double?)null), (e.Status, e.Issue, e.StandardError));
            Assert.NotNull(r.UIsoA2.Value);
        }
    }

    static AdvanceResult AdvanceTo(HeatingExperiment x, AdvanceStopReason stop)
    {
        while (true)
        {
            var r = x.Advance(long.MaxValue);
            Assert.NotEqual(AdvanceStopReason.Faulted, r.Reason);
            if (r.Reason == stop) return r;
            Assert.True(r.AdvancedSteps > 0, $"{r}"); // 261217Cl 追加 (I41-D D225): 進まずに別の理由で止まり続けたら無限の繰り返しにしない
        }
    }

    /// <summary>261217Cl 追加 (I42-P・I43 の D・P が A1b の前に勧めた ObserverFailureBeforeMomentCommit): 統計の区間の構造標本の歩 (区間の 20 歩目 = 歩 27) で
    /// Moments.Add を失敗させる (試験の側から同じ歩の標本を先に入れておく)。観測者の失敗で Faulted (例外は投げ直される)、完成した歩は 27 でも最後に観測した歩は 26 のまま、
    /// 熱力学・構造の標本・集計・区間の LastStep は失敗の前と同じ (標本 2 列と集計が一緒に残る)。
    /// 差し込んだ標本は集計と構造の標本の数をずらすので、途中の結果は差し込む前にだけ作る。
    /// 261217Cl 追加 (A1b、codex2 I45-D D245・I45-P の MomentFailureDoesNotPublishConfiguration): 配置の間隔 10 では失敗の歩が配置の歩でもあり (写しは済んでいる)、
    /// 配置の窓 (件数・最後の歩・世代・フレーム) も失敗の前と同じ。既定の 50 では配置の歩でない</summary>
    [Theory]
    [InlineData(10)]
    [InlineData(50)]
    public void ObserverFailureBeforeMomentCommit(int configurationStride)
    {
        var x = new HeatingExperiment(new StandardHeatingPlan(cellsPerEdge: 4, equilibrationSteps: 7, statisticsSteps: 40), observation: new ObservationPlan(4, configurationStride: configurationStride));
        while (x.Run.Step < 26)
        {
            var r = x.Advance(26 - x.Run.Step);
            Assert.True(r.Reason != AdvanceStopReason.Faulted && r.AdvancedSteps > 0, $"{r}");
        }
        var segment = x.Observer.Segments[^1];
        Assert.Equal((26L, RunSegment.LowStatistics, 7L, 26L), (x.Run.Step, segment.Segment, segment.BaseStep, segment.LastStep));
        Assert.NotNull(x.CurrentResult()!.Displacements);
        var moments = segment.Moments!;
        var n = x.Observer.ReferenceFractional.Length;
        moments.Add(27, new double[n], new double[n], new double[n]); // 観測者の Add(27) は歩の逆行で失敗する
        var before = (segment.Thermodynamic.Count, segment.Structural.Count, segment.LastStep, moments.SampleCount, moments.LastSampleStep, moments.CurrentCount, moments.Current.ToArray());
        Assert.Equal((3, 1, 2L), (before.Item1, before.Item2, before.Item4)); // 区間の 19 歩目まで: 熱力学は 5・10・15、構造は 10。集計は 10 と試験が入れた 20 歩目
        var log = segment.Configurations!; // 261217Cl 追加 (A1b): 配置は区間の 10 歩目 (歩 17) の 1 件 (間隔 10) か 0 件 (50)
        var view = log.View;
        var frames = Enumerable.Range(0, view.Count).Select(i => view[i]).ToArray();
        Assert.Equal((configurationStride == 10 ? 1 : 0, 26L, configurationStride == 10), (view.Count, view.ThroughStep, log.Keeps(27)));
        var thrown = Assert.Throws<ArgumentOutOfRangeException>(() => x.Advance(1)); // 観測者の失敗は記録してから投げ直す
        Assert.Equal((RunFaultKind.Observer, 27L, HeatingPhase.Faulted), (x.Run.Fault!.Kind, x.Run.Fault.Step, x.Run.Phase));
        Assert.Same(thrown, x.Run.Fault.Exception);
        Assert.Equal((27L, 26L), (x.Run.Step, x.Run.LastObservedStep));
        Assert.Same(segment, x.Observer.Segments[^1]);
        Assert.Equal(before.Item1, segment.Thermodynamic.Count);
        Assert.Equal(before.Item2, segment.Structural.Count);
        Assert.Equal((before.Item3, before.Item4, before.Item5, before.Item6), (segment.LastStep, moments.SampleCount, moments.LastSampleStep, moments.CurrentCount));
        Assert.Equal(before.Item7, moments.Current.ToArray());
        Assert.Equal((view.Count, view.ThroughStep, view.Generation), (log.Count, log.ThroughStep, log.Generation)); // 261217Cl 追加 (A1b)
        Assert.Equal(frames, Enumerable.Range(0, log.Count).Select(i => log.View[i]));
    }

    /// <summary>観測者と区間の結果: 平衡化の区間は変位の結果なし、統計の区間は版のある結果だけ原子の表 (途中の結果は要約だけ)。集計の標本数 = 構造の標本数。
    /// 延長した版 2 は版 1 の表を変えない (版 1 は 4 標本、版 2 は 7 標本)。1 歩ずつ進めて途中の結果を毎回作っても、同じ結果 (表を中身で比べる)</summary>
    [Fact]
    public void ObserverPublishesDisplacements()
    {
        var plan = new StandardHeatingPlan(cellsPerEdge: 4, equilibrationSteps: 7, statisticsSteps: 40, extensionSteps: 30);
        var x = new HeatingExperiment(plan);
        AdvanceTo(x, AdvanceStopReason.AwaitingHeating);
        var first = x.CompletedResults[^1];
        Assert.Null(x.CompletedResults[0].Displacements);
        Assert.Equal((RunSegment.LowStatistics, 4L, 256), (first.Segment, first.Displacements!.SampleCount, first.Displacements.Atoms!.Count));
        Assert.Equal(first.StructuralSamples, x.Observer.Segments[^1].Moments!.SampleCount);
        var table = first.Displacements.Atoms!.ToArray();
        x.Extend();
        x.Advance(15);
        var partial = x.CurrentResult()!;
        Assert.Null(partial.Version);
        Assert.Null(partial.Displacements!.Atoms);
        Assert.NotNull(partial.Displacements.UIsoA2.Value);
        AdvanceTo(x, AdvanceStopReason.AwaitingHeating);
        var second = x.CompletedResults[^1];
        Assert.Equal((2L, 7L), (second.Version!.Value, second.Displacements!.SampleCount));
        Assert.Equal(table, first.Displacements.Atoms.ToArray());
        Assert.NotEqual(first.Displacements.UIsoA2.Value, second.Displacements.UIsoA2.Value);
        Assert.Equal(x.Observer.ReferenceFractional.ToArray(), second.Displacements.Atoms!.Select(a => a.ReferenceFractional).ToArray());
        x.Heat();
        AdvanceTo(x, AdvanceStopReason.Completed);
        Assert.Null(x.CompletedResults[^2].Displacements);
        Assert.Equal(4L, x.CompletedResults[^1].Displacements!.SampleCount);

        var y = new HeatingExperiment(plan);
        AdvanceTo(y, AdvanceStopReason.AwaitingHeating);
        y.Extend();
        while (y.Run.Phase != HeatingPhase.Completed)
        {
            var r = y.Advance(1);
            Assert.NotEqual(AdvanceStopReason.Faulted, r.Reason);
            if (r.Reason == AdvanceStopReason.AwaitingHeating && y.CompletedResults[^1].Version == 2) y.Heat();
            _ = y.CurrentResult();
        }
        Assert.Equal(x.CompletedResults.Select(r => r with { RunId = Guid.Empty }), y.CompletedResults.Select(r => r with { RunId = Guid.Empty }));
    }
}
