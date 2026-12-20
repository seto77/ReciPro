using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Numerics;
using ReciPro.Atomistics.Runs;

namespace ReciPro.Atomistics.Tests.Runs;

/// <summary>261219Cl 追加 (A3a、設計書 §8.19、codex2 I84-D D606・D608): 相関シャッフルと散漫の図。シャッフルで平均振幅と Bragg が丸めの範囲で変わらないこと、
/// シャッフルの期待値が独立変位の対照に等しいこと (多くの置換の平均で)、一様な並進とセルの伸縮で散漫 0、空間的な縦波の散漫がその波数に集まること、
/// 直接の SinCos の計算との一致、消滅則と超格子反射、乱数の再現、フレームの選び方</summary>
public class DiffuseMapTests
{
    static readonly Dictionary<LatticeKind, (StandardHeatingPlan Plan, ConfigurationView View, long Through)> Runs = [];

    /// <summary>構造ごとに 1 回だけ短い実験 (平衡化 1,000 歩・統計 8,000 歩、配置は 50 歩ごと = 160 枚) を走らせ、低温の統計の区間の配置を返す</summary>
    static (StandardHeatingPlan Plan, ConfigurationView View, long Through) Run(LatticeKind kind)
    {
        lock (Runs)
        {
            if (Runs.TryGetValue(kind, out var done)) return done;
            //var model = kind == LatticeKind.L12 ? new LjModel(LjElementTable.Get("Cu").Species, LjElementTable.Get("Au").Species) : new LjModel(LjElementTable.Get("Ar").Species); // 261219Cl 変更前 (I89-D D651)
            //var a = kind == LatticeKind.Fcc ? StandardHeatingPlan.StaticLatticeConstantInSigma : StandardHeatingPlan.MinimizeStaticLatticeConstant(model, kind, 5, 0);
            //var plan = new StandardHeatingPlan(model: model, lattice: kind, cellsPerEdge: 5, latticeConstantInSigma: a, equilibrationSteps: 1_000, statisticsSteps: 8_000);
            // 261219Cl 変更 (I89-D D651): 固溶体 (Ar0.7Kr0.3) の動的な配置も
            var model = kind switch
            {
                LatticeKind.L12 => new LjModel(LjElementTable.Get("Cu").Species, LjElementTable.Get("Au").Species),
                LatticeKind.SolidSolution => new LjModel(LjElementTable.Get("Ar").Species, LjElementTable.Get("Kr").Species),
                _ => new LjModel(LjElementTable.Get("Ar").Species),
            };
            var x = kind == LatticeKind.SolidSolution ? 0.3 : 0;
            var a = kind == LatticeKind.Fcc ? StandardHeatingPlan.StaticLatticeConstantInSigma : StandardHeatingPlan.MinimizeStaticLatticeConstant(model, kind, 5, x);
            var plan = new StandardHeatingPlan(model: model, lattice: kind, cellsPerEdge: 5, latticeConstantInSigma: a, equilibrationSteps: 1_000, statisticsSteps: 8_000, fractionB: x);
            var experiment = new HeatingExperiment(plan);
            AdvanceStopReason reason;
            while ((reason = experiment.Advance(long.MaxValue).Reason) == AdvanceStopReason.SegmentBoundary) { }
            Assert.Equal(AdvanceStopReason.AwaitingHeating, reason);
            var low = experiment.CompletedResults.Last(r => r.Segment == RunSegment.LowStatistics);
            var view = experiment.ConfigurationViewsThrough(low.ThroughStep).Single(v => v.Segment == RunSegment.LowStatistics);
            return Runs[kind] = (plan, view, low.ThroughStep);
        }
    }

    /// <summary>合成の配置の組 (超格子 = 立方の箱 nc·a、変位 Å を関数で与える。箱の伸縮 scale(t) も)</summary>
    static DiffuseSample Synthetic(StandardHeatingPlan plan, int frames, Func<int, Vec3d, Vec3d> displacement, Func<int, double>? scale = null)
    {
        var (lattice, _) = plan.Build();
        var n = plan.AtomCount;
        var list = new ConfigurationFrame[frames];
        var (x, y, z, ix, iy, iz) = (new double[n], new double[n], new double[n], new int[n], new int[n], new int[n]);
        for (var t = 0; t < frames; t++)
        {
            var g = scale?.Invoke(t) ?? 1;
            var edge = g * plan.CellsPerEdge * plan.LatticeConstantA;
            for (var i = 0; i < n; i++)
            {
                var r = g * lattice.PositionsA[i] + displacement(t, lattice.PositionsA[i]);
                double[] c = [r.X, r.Y, r.Z];
                int[] k = [0, 0, 0];
                for (var d = 0; d < 3; d++)
                {
                    k[d] = (int)Math.Floor(c[d] / edge);
                    c[d] -= k[d] * edge;
                }
                (x[i], y[i], z[i], ix[i], iy[i], iz[i]) = (c[0], c[1], c[2], k[0], k[1], k[2]);
            }
            list[t] = new ConfigurationFrame(1_000 + 50 * (t + 1), Matrix3d.Diagonal(edge, edge, edge), x, y, z, ix, iy, iz);
        }
        return DiffuseSample.Select(new ConfigurationView(list, frames, RunSegment.LowStatistics, 1_000, 1_000 + 50 * frames, 50, 50, 0, n, plan.TimeStepFs), long.MaxValue);
    }

    static void SameBragg(DiffuseMapResult r, int atoms)
    {
        for (var q = 0; q < r.Coherent.Length; q++) Assert.True(Math.Abs(r.Coherent[q] - r.CoherentShuffled[q]) / atoms <= 5e-12, $"point {q}");
    }

    [Fact]
    public void ShufflingKeepsBraggAndTheMdDiffuseIsStrongNearBragg()
    {
        var (plan, view, through) = Run(LatticeKind.Fcc);
        var r = DiffuseMap.Compute(plan, DiffuseSample.Select(view, through));
        Assert.Equal((160, 160, through), (r.FrameCount, r.Available, r.ThroughStep));
        Assert.False(r.Weighted);
        var (n, nc) = (plan.AtomCount, plan.CellsPerEdge);
        SameBragg(r, n);
        // 原点: Coherent = N、散漫 3 種は 0。消滅則: 親の 100 は 0、200 は N の程度
        Assert.Equal(n, r.At(r.Coherent, 0, 0), 9);
        Assert.Equal(0, r.At(r.Diffuse, 0, 0));
        Assert.Equal(0, r.At(r.DiffuseShuffled, 0, 0));
        Assert.Equal(0, r.At(r.DiffuseIndependent, 0, 0), 12);
        Assert.True(r.At(r.Coherent, nc, 0) < 1e-6 * n);
        Assert.True(r.At(r.Coherent, 2 * nc, 0) > 0.5 * n);
        // 散漫は負にならない。MD の散漫は親 200 の隣 (超格子 11 0 0) で独立変位の対照より大きい (音響の相関)
        Assert.All(r.Diffuse, v => Assert.True(v >= 0));
        double nearMd = r.At(r.Diffuse, 2 * nc + 1, 0), nearIndependent = r.At(r.DiffuseIndependent, 2 * nc + 1, 0);
        Assert.True(nearMd > 2 * nearIndependent, $"near 200: MD {nearMd}, independent {nearIndependent}");
        // シャッフル後は面全体で独立変位の対照に近い (傾向の確認。1 回のシャッフルの一致は保証されない)
        Assert.InRange(r.DiffuseShuffled.Average() / r.DiffuseIndependent.Average(), 0.9, 1.1);
    }

    [Fact]
    public void ShuffleNumbersAreReproducibleAndOnlyChangeTheShuffledMap()
    {
        var (plan, view, through) = Run(LatticeKind.Fcc);
        var sample = DiffuseSample.Select(view, through);
        var first = DiffuseMap.Compute(plan, sample, shuffleNumber: 1);
        var again = DiffuseMap.Compute(plan, sample, shuffleNumber: 1);
        var second = DiffuseMap.Compute(plan, sample, shuffleNumber: 2);
        Assert.Equal(first.DiffuseShuffled, again.DiffuseShuffled);
        Assert.Equal(first.Diffuse, second.Diffuse);
        Assert.Equal(first.DiffuseIndependent, second.DiffuseIndependent);
        Assert.NotEqual(first.DiffuseShuffled, second.DiffuseShuffled);
    }

    [Fact]
    public void MassWeightedL12KeepsBraggAndShowsTheSuperlatticeReflections()
    {
        var (plan, view, through) = Run(LatticeKind.L12);
        var r = DiffuseMap.Compute(plan, DiffuseSample.Select(view, through));
        Assert.True(r.Weighted);
        var (n, nc) = (plan.AtomCount, plan.CellsPerEdge);
        SameBragg(r, n);
        Assert.True(r.At(r.Coherent, nc, 0) > 0.01 * n); // 超格子の 100 (Cu と Au の質量の差)
        Assert.True(r.At(r.Coherent, nc, nc) > 0.01 * n); // 110
        // Friedel の対称 (実数の重み): I(−G) = I(G)
        for (var k = -r.HalfWidth; k <= r.HalfWidth; k += 3)
            for (var h = -r.HalfWidth; h <= r.HalfWidth; h += 3)
                Assert.Equal(r.At(r.Diffuse, h, k), r.At(r.Diffuse, -h, -k), 9);
    }

    /// <summary>一様な並進 (時間で変わる) と一様なセルの伸縮は散漫を作らない (重心と分率で除かれる)。D608-1</summary>
    [Fact]
    public void UniformTranslationAndCellScalingGiveNoDiffuse()
    {
        var plan = new StandardHeatingPlan(cellsPerEdge: 3);
        var sample = Synthetic(plan, 20, (t, _) => new Vec3d(0.3 * Math.Sin(t), 0.2 * t, -0.1 * t), t => 1 + 0.01 * Math.Sin(0.7 * t));
        var r = DiffuseMap.Compute(plan, sample, parentRange: 2);
        Assert.All(r.Diffuse, v => Assert.True(Math.Abs(v) < 1e-12, $"{v}"));
        Assert.All(r.DiffuseShuffled, v => Assert.True(Math.Abs(v) < 1e-12, $"{v}"));
        Assert.All(r.DiffuseIndependent, v => Assert.True(Math.Abs(v) < 1e-12, $"{v}"));
    }

    /// <summary>空間的に位相の変わる縦波 (x 方向の変位、波数 1/nc の x 方向) の散漫は親 200 の隣 (超格子 (2nc ± 1, 0)) に集まり、横の隣には出ない。
    /// シャッフル後はその点で小さくなる (独立変位の背景は残る)。D598・D608-2</summary>
    [Fact]
    public void ALongitudinalWaveGivesDiffuseAtItsWavevector()
    {
        var plan = new StandardHeatingPlan(cellsPerEdge: 5);
        var edge = plan.CellsPerEdge * plan.LatticeConstantA;
        var sample = Synthetic(plan, 64, (t, p) => new Vec3d(0.05 * Math.Cos(2 * Math.PI * p.X / edge + 2 * Math.PI * t / 7.3), 0, 0));
        var r = DiffuseMap.Compute(plan, sample, parentRange: 3);
        var nc = plan.CellsPerEdge;
        double longitudinal = r.At(r.Diffuse, 2 * nc + 1, 0), other = r.At(r.Diffuse, 2 * nc - 1, 0), transverse = r.At(r.Diffuse, 2 * nc, 1);
        Assert.True(longitudinal > 100 * Math.Abs(transverse) + 1e-6, $"longitudinal {longitudinal}, transverse {transverse}");
        Assert.True(other > 100 * Math.Abs(transverse) + 1e-6);
        Assert.True(r.At(r.DiffuseShuffled, 2 * nc + 1, 0) < 0.2 * longitudinal);
        SameBragg(r, plan.AtomCount);
    }

    /// <summary>小さい乱れた配置で、べきの表の全点を直接の SinCos による独立の実装と比べる (D608-3)。
    /// 多くの置換の平均は独立変位の対照に近づく (期待値の一致。D606)</summary>
    [Fact]
    public void PowerTablesMatchDirectSumsAndShufflesAverageToTheIndependentMap()
    {
        var plan = new StandardHeatingPlan(cellsPerEdge: 2);
        var random = RandomStream.Create(99, 0);
        var noise = new Dictionary<(int, Vec3d), Vec3d>();
        var sample = Synthetic(plan, 16, (t, p) =>
        {
            if (!noise.TryGetValue((t, p), out var v)) noise[(t, p)] = v = new Vec3d(0.15 * random.NextNormal(), 0.15 * random.NextNormal(), 0.15 * random.NextNormal());
            return v;
        });
        var r = DiffuseMap.Compute(plan, sample, parentRange: 2);
        // 直接の計算 (同じ変位の定義: 分率 − 格子点 − 質量の重心)
        var (lattice, _) = plan.Build();
        var n = plan.AtomCount;
        var edge = plan.CellsPerEdge * plan.LatticeConstantA;
        var frames = sample.Frames.Count;
        var m = r.HalfWidth;
        for (var k = -m; k <= m; k++)
            for (var h = -m; h <= m; h++)
            {
                var amplitudes = new System.Numerics.Complex[frames];
                for (var t = 0; t < frames; t++)
                {
                    var f = sample.Frames[t];
                    var (sx, sy, cx, cy) = (new double[n], new double[n], 0.0, 0.0);
                    for (var i = 0; i < n; i++)
                    {
                        sx[i] = f.PositionsA[3 * i] / edge + (f.Images[3 * i] - f.Images[0]) - lattice.PositionsA[i].X / edge;
                        sy[i] = f.PositionsA[3 * i + 1] / edge + (f.Images[3 * i + 1] - f.Images[1]) - lattice.PositionsA[i].Y / edge;
                        (cx, cy) = (cx + sx[i] / n, cy + sy[i] / n);
                    }
                    for (var i = 0; i < n; i++)
                    {
                        var arg = -2 * Math.PI * (h * (lattice.PositionsA[i].X / edge + sx[i] - cx) + k * (lattice.PositionsA[i].Y / edge + sy[i] - cy));
                        amplitudes[t] += new System.Numerics.Complex(Math.Cos(arg), Math.Sin(arg)) / n;
                    }
                }
                var mean = System.Numerics.Complex.Zero;
                foreach (var a in amplitudes) mean += a / frames;
                var diffuse = amplitudes.Sum(a => (a - mean).Magnitude * (a - mean).Magnitude) / frames * n;
                Assert.Equal(n * mean.Magnitude * mean.Magnitude, r.At(r.Coherent, h, k), 10);
                Assert.Equal(diffuse, r.At(r.Diffuse, h, k), 10);
            }
        // 置換の平均: 200 回のシャッフルの平均を、面の平均で独立変位の対照と比べる
        var sum = new double[r.DiffuseShuffled.Length];
        const int shuffles = 200;
        for (var s = 1; s <= shuffles; s++)
        {
            var x = DiffuseMap.Compute(plan, sample, shuffleNumber: s, parentRange: 2);
            for (var q = 0; q < sum.Length; q++) sum[q] += x.DiffuseShuffled[q] / shuffles;
        }
        Assert.InRange(sum.Average() / r.DiffuseIndependent.Average(), 0.98, 1.02);
    }

    [Fact]
    public void SelectionNeedsEnoughFramesOfAStatisticsIntervalAndThinsEvenly()
    {
        var (plan, view, through) = Run(LatticeKind.Fcc);
        Assert.Throws<InvalidOperationException>(() => DiffuseSample.Select(view, view.BaseStep + 50 * (DiffuseMap.MinimumFrames - 1)));
        Assert.Throws<InvalidOperationException>(() => DiffuseSample.Select(view, view.BaseStep));
        var equilibration = new ConfigurationView([view[0]], 1, RunSegment.LowEquilibration, 0, 1_000, 50, 50, 0, view.AtomCount, view.TimeStepFs);
        Assert.Throws<ArgumentException>(() => DiffuseSample.Select(equilibration, 1_000));
        // 確定した版までのフレームだけ (延長の途中の歩を含めない)。間引きは等間隔で決定的
        var part = DiffuseSample.Select(view, through - 1_000);
        Assert.Equal(140, part.Frames.Count);
        Assert.True(part.Frames[^1].Step <= through - 1_000);
        var thin = DiffuseSample.Select(view, through, maxFrames: 32);
        Assert.Equal((32, 160), (thin.Frames.Count, thin.Available));
        Assert.Equal(thin.Frames.Select(f => f.Step), DiffuseSample.Select(view, through, maxFrames: 32).Frames.Select(f => f.Step));
        Assert.Equal(view[0].Step, thin.Frames[0].Step);
        // 原子数の違う組は拒む
        var other = new StandardHeatingPlan(cellsPerEdge: 4);
        Assert.Throws<ArgumentException>(() => DiffuseMap.Compute(other, part));
        _ = plan;
    }

    /// <summary>261219Cl 追加 (I86-D D626): 原子ごとに ±2²⁹ の大きな像と時間で変わる小さな変位。位相は折り返した分率から c − round(c) を引いた座標 (D615) で、
    /// 重心の整数部分を long で分けた直接和と比べる。重心は観測者と同じく倍精度の補償和なので、像の差 2³⁰ では約 1e-8 の丸め (全原子に共通の位相) が残り、
    /// Bragg から離れた点で約 7e-8 ずれる。許容は 2e-7 (格子点を足し戻す旧い経路は原子ごとに約 1e-7 の分率を失い、4e-7 ずれる。変異で確かめた)、Bragg の点は N で割って 1e-7 (I87-D D629)</summary>
    [Fact]
    public void LargeImagesKeepThePhasesOfTheWrappedPositions()
    {
        var plan = new StandardHeatingPlan(cellsPerEdge: 2);
        var (lattice, _) = plan.Build();
        var (n, edge, frames) = (plan.AtomCount, plan.CellsPerEdge * plan.LatticeConstantA, 16);
        var random = RandomStream.Create(261219, 0);
        var list = new ConfigurationFrame[frames];
        for (var t = 0; t < frames; t++)
        {
            var (x, y, z, ix, iy, iz) = (new double[n], new double[n], new double[n], new int[n], new int[n], new int[n]);
            for (var i = 0; i < n; i++)
            {
                var r = lattice.PositionsA[i] + new Vec3d(0.15 * random.NextNormal(), 0.15 * random.NextNormal(), 0.15 * random.NextNormal());
                double[] c = [r.X, r.Y, r.Z];
                int[] k = new int[3];
                for (var d = 0; d < 3; d++)
                {
                    var f = (int)Math.Floor(c[d] / edge);
                    (c[d], k[d]) = (c[d] - f * edge, f + ((i + d) % 2 == 0 ? 1 : -1) * (1 << 29));
                }
                (x[i], y[i], z[i], ix[i], iy[i], iz[i]) = (c[0], c[1], c[2], k[0], k[1], k[2]);
            }
            list[t] = new ConfigurationFrame(1_000 + 50 * (t + 1), Matrix3d.Diagonal(edge, edge, edge), x, y, z, ix, iy, iz);
        }
        var sample = DiffuseSample.Select(new ConfigurationView(list, frames, RunSegment.LowStatistics, 1_000, 1_000 + 50 * frames, 50, 50, 0, n, plan.TimeStepFs), long.MaxValue);
        var result = DiffuseMap.Compute(plan, sample, parentRange: 2);
        var m = result.HalfWidth;
        var amplitudes = new System.Numerics.Complex[frames, 2 * m + 1, 2 * m + 1];
        for (var t = 0; t < frames; t++)
        {
            var f = sample.Frames[t];
            var (px, py) = (Shift(f, 0), Shift(f, 1));
            for (var i = 0; i < n; i++)
            {
                var (ux, uy) = (f.PositionsA[3 * i] / edge - px, f.PositionsA[3 * i + 1] / edge - py);
                for (var k = -m; k <= m; k++)
                    for (var h = -m; h <= m; h++)
                    {
                        var arg = -2 * Math.PI * (h * ux + k * uy);
                        amplitudes[t, h + m, k + m] += new System.Numerics.Complex(Math.Cos(arg), Math.Sin(arg)) / n;
                    }
            }
        }
        var (off, bragg) = (0.0, 0.0);
        for (var k = -m; k <= m; k++)
            for (var h = -m; h <= m; h++)
            {
                var mean = System.Numerics.Complex.Zero;
                for (var t = 0; t < frames; t++) mean += amplitudes[t, h + m, k + m] / frames;
                var diffuse = 0.0;
                for (var t = 0; t < frames; t++) diffuse += Math.Pow((amplitudes[t, h + m, k + m] - mean).Magnitude, 2) / frames * n;
                var coherent = n * mean.Magnitude * mean.Magnitude;
                var error = Math.Max(Math.Abs(result.At(result.Diffuse, h, k) - diffuse), Math.Abs(result.At(result.Coherent, h, k) - coherent));
                if (coherent > 0.01 * n) bragg = Math.Max(bragg, error / n);
                else off = Math.Max(off, error);
            }
        Assert.True(off <= 2e-7 && bragg <= 1e-7, $"off-Bragg {off:G3}, Bragg {bragg:G3} (normalized by N)"); // 実測は 7.0e-8・1.2e-8 (旧い経路は 4.1e-7・2.4e-8)

        // 重心 c (単元素なので単純な平均) の c − round(c)。像の差の和は long で、余りと小数部分を合わせてから丸める
        double Shift(ConfigurationFrame f, int d)
        {
            long images = 0;
            var fraction = 0.0;
            for (var i = 0; i < n; i++)
            {
                images += (long)f.Images[3 * i + d] - f.Images[d];
                fraction += f.PositionsA[3 * i + d] / edge - (d == 0 ? lattice.PositionsA[i].X : lattice.PositionsA[i].Y) / edge;
            }
            var c = (double)(images % n) / n + fraction / n;
            return c - Math.Round(c);
        }
    }

    /// <summary>261219Cl 追加 (I85-D D614・D621): 静止した 512 枚 (全原子に共通の大きな像と、原子ごとに違う大きな像) では、MD・シャッフル後・独立した原子の 3 図とも
    /// 丸めの範囲で 0 (1e-12 以下。窓は 1e-9 以下を黒にする)。B2 の静止した配置の超格子反射 100 は質量の重みの直接和 N((m_A − m_B)/(m_A + m_B))²</summary>
    [Fact]
    public void StaticConfigurationsGiveNoDiffuseEvenWithLargeImages()
    {
        var plan = new StandardHeatingPlan(cellsPerEdge: 5);
        var (a, edge) = (plan.LatticeConstantA, plan.CellsPerEdge * plan.LatticeConstantA);
        var sample = Synthetic(plan, DiffuseMap.MaxFrames, (_, r) =>
            edge * new Vec3d(100_000 + 37 * Math.Round(2 * r.X / a), -50_000 + 11 * Math.Round(2 * r.Y / a), 7 * Math.Round(2 * r.Z / a)));
        Assert.Equal(DiffuseMap.MaxFrames, sample.Frames.Count);
        var r = DiffuseMap.Compute(plan, sample);
        var n = plan.AtomCount;
        foreach (var map in new[] { r.Diffuse, r.DiffuseShuffled, r.DiffuseIndependent })
            Assert.True(map.Max(Math.Abs) <= 1e-12, $"max {map.Max(Math.Abs)}");
        SameBragg(r, n);
        Assert.Equal(n, r.At(r.Coherent, 2 * plan.CellsPerEdge, 0), 9);

        var (ni, al) = (LjElementTable.Get("Ni"), LjElementTable.Get("Al"));
        var model = new LjModel(ni.Species, al.Species, sigmaABA: LjElementTable.IllustrativeB2SigmaFactor * 0.5 * (ni.SigmaA + al.SigmaA));
        var b2 = new StandardHeatingPlan(model: model, lattice: LatticeKind.B2, cellsPerEdge: 4, latticeConstantInSigma: 2.87876 / 2.282);
        var x = DiffuseMap.Compute(b2, Synthetic(b2, DiffuseMap.MinimumFrames, (_, _) => default), parentRange: 2);
        var masses = b2.MassesU(b2.Build().Species);
        var (ma, mb) = (masses.Max(), masses.Min());
        var expected = b2.AtomCount * Math.Pow((ma - mb) / (ma + mb), 2);
        Assert.True(x.Weighted);
        Assert.Equal(1, x.At(x.Coherent, b2.CellsPerEdge, 0) / expected, 12);
        Assert.Equal(1, x.At(x.Coherent, 2 * b2.CellsPerEdge, 0) / b2.AtomCount, 12);
        foreach (var map in new[] { x.Diffuse, x.DiffuseShuffled, x.DiffuseIndependent })
            Assert.True(map.Max(Math.Abs) <= 1e-12, $"max {map.Max(Math.Abs)}");
    }

    /// <summary>261219Cl 追加 (I89-D D653): 実際の置換 (ShuffleTargets) は原子ごとに完全な置換で、決定的、原子と回で違う。固溶体 (Ar0.7Kr0.3) の MD の配置を
    /// 原子ごとにその置換で並べ替えても、原子ごとの平均の変位 (像を戻した直交座標)・Uij・複素の平均振幅 F̄ (平均の FCC では禁制となる 100 の位置を含む。有限の乱数固溶体では組成のばらつきで 0 にはならない。261219Cl 変更 I90-D D665) が規格化した差 1e-11 以下で同じ。
    /// 地図でも Bragg が全点で同じで、シャッフル後の散漫は MD と違う (同じ時刻の相関が変わる)</summary>
    [Fact]
    public void ShufflesArePermutationsThatKeepTheMeansTheUijAndTheComplexAmplitudes()
    {
        var (plan, view, through) = Run(LatticeKind.SolidSolution);
        var sample = DiffuseSample.Select(view, through);
        var (n, frames) = (plan.AtomCount, sample.Frames.Count);
        var targets = DiffuseMap.ShuffleTargets(plan.Seed, n, frames, 1);
        var again = DiffuseMap.ShuffleTargets(plan.Seed, n, frames, 1);
        var second = DiffuseMap.ShuffleTargets(plan.Seed, n, frames, 2);
        var (identity, sameAsPrevious, sameAsSecond) = (0, 0, 0);
        for (var i = 0; i < n; i++)
        {
            Assert.Equal(Enumerable.Range(0, frames), targets[i].Order());
            Assert.Equal(targets[i], again[i]);
            Assert.Equal(Enumerable.Range(0, frames), second[i].Order());
            if (targets[i].SequenceEqual(Enumerable.Range(0, frames))) identity++;
            if (i > 0 && targets[i].SequenceEqual(targets[i - 1])) sameAsPrevious++;
            if (targets[i].SequenceEqual(second[i])) sameAsSecond++;
        }
        Assert.Equal(0, identity);
        Assert.Equal(0, sameAsPrevious);
        Assert.Equal(0, sameAsSecond);

        // 原子 i のシャッフル後のフレーム τᵢ(t) は元のフレーム t の位置を持つ
        var (_, species) = plan.Build();
        var mass = plan.MassesU(species);
        var p = mass.Select(m => m / mass.Sum()).ToArray();
        var r = new Vec3d[frames][];
        var s = new Vec3d[frames][];
        for (var t = 0; t < frames; t++)
        {
            var f = sample.Frames[t];
            var inverse = Cell.Create(f.H).InverseH;
            (r[t], s[t]) = (new Vec3d[n], new Vec3d[n]);
            for (var i = 0; i < n; i++)
            {
                var w = new Vec3d(f.PositionsA[3 * i], f.PositionsA[3 * i + 1], f.PositionsA[3 * i + 2]);
                r[t][i] = w + f.H * new Vec3d(f.Images[3 * i], f.Images[3 * i + 1], f.Images[3 * i + 2]);
                s[t][i] = inverse * w;
            }
        }
        var shuffled = new Vec3d[frames][];
        var shuffledS = new Vec3d[frames][];
        for (var t = 0; t < frames; t++) (shuffled[t], shuffledS[t]) = (new Vec3d[n], new Vec3d[n]);
        for (var i = 0; i < n; i++)
            for (var t = 0; t < frames; t++) (shuffled[targets[i][t]][i], shuffledS[targets[i][t]][i]) = (r[t][i], s[t][i]);

        var scale = plan.CellsPerEdge * plan.LatticeConstantA;
        static double C(Vec3d v, int d) => d == 0 ? v.X : d == 1 ? v.Y : v.Z;
        for (var i = 0; i < n; i++)
        {
            Vec3d Mean(Vec3d[][] x) { var m = new Vec3d(0, 0, 0); for (var t = 0; t < frames; t++) m += x[t][i]; return m / frames; }
            var (m0, m1) = (Mean(r), Mean(shuffled));
            Assert.True((m0 - m1).Length / scale <= 1e-11, $"atom {i} mean");
            for (var a = 0; a < 3; a++)
                for (var b = a; b < 3; b++)
                {
                    double U(Vec3d[][] x, Vec3d m) { var c = 0.0; for (var t = 0; t < frames; t++) c += C(x[t][i] - m, a) * C(x[t][i] - m, b); return c / frames; }
                    Assert.True(Math.Abs(U(r, m0) - U(shuffled, m1)) <= 1e-11 * plan.LatticeConstantA * plan.LatticeConstantA, $"atom {i} U{a}{b}");
                }
        }
        var nc = plan.CellsPerEdge;
        foreach (var (h, k, l) in new[] { (1, 1, 1), (2, 0, 0), (1, 0, 0), (2, 2, 2), (3, 1, 0) })
        {
            (double Re, double Im) Mean(Vec3d[][] x)
            {
                var (re, im) = (0.0, 0.0);
                for (var t = 0; t < frames; t++)
                    for (var i = 0; i < n; i++)
                    {
                        var phase = 2 * Math.PI * nc * (h * x[t][i].X + k * x[t][i].Y + l * x[t][i].Z);
                        (re, im) = (re + p[i] * Math.Cos(phase), im + p[i] * Math.Sin(phase));
                    }
                return (re / frames, im / frames);
            }
            var (f0, f1) = (Mean(s), Mean(shuffledS));
            Assert.True(Math.Abs(f0.Re - f1.Re) <= 1e-11 && Math.Abs(f0.Im - f1.Im) <= 1e-11, $"{h}{k}{l}: {f0} {f1}");
        }

        var map = DiffuseMap.Compute(plan, sample, parentRange: 2);
        Assert.True(map.Weighted);
        SameBragg(map, n);
        var differs = 0;
        for (var q = 0; q < map.Diffuse.Length; q++)
            if (Math.Abs(map.Diffuse[q] - map.DiffuseShuffled[q]) > 1e-6 * Math.Max(map.Diffuse[q], 1e-9)) differs++;
        Assert.True(differs > map.Diffuse.Length / 2, $"{differs} of {map.Diffuse.Length} points differ");
    }
}
