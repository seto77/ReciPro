using System.Numerics;
using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Runs;
using ReciPro.Atomistics.Tests.Fixtures;

namespace ReciPro.Atomistics.Tests.Runs;

/// <summary>261217Cl 追加 (M5a-2、codex2 I27-D D139・I27-P P139): 観測者。既知の配置での格子点 RMS・選んだ距離・反射の複素振幅 (完全な FCC・一様な伸縮・並進と像・置換・
/// 負号を見分ける配置・半分ずつ動かす配置)、区間内の番号での標本の採り方 (延長を含む)、区間の H_eff の基準、観測が軌跡を変えないこと、標準の加熱実験の参照値 (LongRunning)</summary>
public class HeatingObserverTests(Xunit.Abstractions.ITestOutputHelper output)
{
    static readonly LennardJonesScale Ar = LennardJonesScale.Argon;
    const double A = 5.3;
    const int Nc = 5;

    /// <summary>FCC 5³ の配置 (折り返した直交座標と整数像) と、その格子点の分率座標</summary>
    sealed record Configuration(Cell Cell, double[] X, double[] Y, double[] Z, int[] Ix, int[] Iy, int[] Iz, Vec3d[] Reference, double[] Masses);

    static Configuration Fcc(Func<int, Vec3d>? displacementA = null, double scale = 1, Vec3d shiftA = default)
    {
        var lattice = FccLattice.Build(A, Nc, Nc, Nc);
        var n = lattice.PositionsA.Length;
        var cell = Cell.Create(scale * lattice.Cell.H);
        var reference = lattice.PositionsA.Select(r => lattice.Cell.ToFractional(r)).ToArray();
        var (x, y, z, ix, iy, iz) = (new double[n], new double[n], new double[n], new int[n], new int[n], new int[n]);
        for (var i = 0; i < n; i++)
        {
            var r = scale * lattice.PositionsA[i] + (displacementA?.Invoke(i) ?? Vec3d.Zero) + shiftA;
            var s = Cell.WrapFractional(cell.ToFractional(r), out var image);
            var wrapped = cell.ToCartesian(s);
            (x[i], y[i], z[i], ix[i], iy[i], iz[i]) = (wrapped.X, wrapped.Y, wrapped.Z, image.X, image.Y, image.Z);
        }
        return new Configuration(cell, x, y, z, ix, iy, iz, reference, Enumerable.Repeat(Ar.MassU, n).ToArray());
    }

    static StructuralSample Measure(Configuration c, int pairA = 0, int pairB = Nc)
        => new StructureProbe(c.Reference, c.Masses, Nc, pairA, pairB).Measure(1, c.Cell, c.X, c.Y, c.Z, c.Ix, c.Iy, c.Iz);

    static void NearComplex(Complex expected, Complex actual, double tolerance, string what)
    {
        Near.Absolute(expected.Real, actual.Real, tolerance, what + " Re");
        Near.Absolute(expected.Imaginary, actual.Imaginary, tolerance, what + " Im");
    }

    /// <summary>完全な FCC: RMS = 0、3 つの反射とも 1、距離 a/√2。一様に 1.05 倍しても (分率が同じ) RMS = 0・反射は 1 のまま、距離だけ 1.05 倍。
    /// 全体を面をまたいで並進しても (像が変わる) RMS = 0・反射は 1 (重心のずれを引く)</summary>
    [Theory]
    [InlineData(1.0, 0.0, 0.0, 0.0)]
    [InlineData(1.05, 0.0, 0.0, 0.0)]
    [InlineData(1.0, 0.37, -0.81, 2.6)]
    [InlineData(0.97, -1.3, 0.2, 0.05)]
    public void RigidLatticeHasNoVibration(double scale, double tx, double ty, double tz)
    {
        var s = Measure(Fcc(scale: scale, shiftA: A * new Vec3d(tx, ty, tz)));
        Assert.True(s.MeanSquaredDisplacementA2 < 1e-24, $"M = {s.MeanSquaredDisplacementA2:E3}");
        NearComplex(Complex.One, s.S111, 1e-13, "S111");
        NearComplex(Complex.One, s.S222, 1e-13, "S222");
        NearComplex(Complex.One, s.S200, 1e-13, "S200");
        Near.Relative(scale * A / Math.Sqrt(2), s.SelectedDistanceA, 1e-14, "distance");
    }

    /// <summary>codex2 I27-P P139 ①: 原子の 3/4 を x に +a/12、1/4 (添字が 4 の倍数) を −a/4 動かす (重心のずれは 0)。S₁₁₁ = 3√3/8 − i/8、S₂₂₂ = S₂₀₀ = 1/8 − 3√3i/8
    /// (虚部の符号で位相の負号を見分ける)、M = a²/48。選んだ距離は原子 0 (−a/4) と 5 (+a/12) で a·√(1/9 + 1/2)</summary>
    [Fact]
    public void KnownDisplacementFixesThePhaseSign()
    {
        var s = Measure(Fcc(i => new Vec3d(i % 4 == 0 ? -A / 4 : A / 12, 0, 0)));
        var r3 = Math.Sqrt(3);
        NearComplex(new Complex(3 * r3 / 8, -1.0 / 8), s.S111, 1e-13, "S111");
        NearComplex(new Complex(1.0 / 8, -3 * r3 / 8), s.S222, 1e-13, "S222");
        NearComplex(new Complex(1.0 / 8, -3 * r3 / 8), s.S200, 1e-13, "S200");
        Near.Relative(A * A / 48, s.MeanSquaredDisplacementA2, 1e-13, "M");
        Near.Relative(A * Math.Sqrt(1.0 / 9 + 0.5), s.SelectedDistanceA, 1e-14, "distance");
    }

    /// <summary>codex2 I27-D D139: 半分ずつ x に ±a/8 動かす。S₁₁₁ = cos(π/4) で強度 0.5、S₂₂₂ = S₂₀₀ = cos(π/2) = 0、M = a²/64</summary>
    [Fact]
    public void HalfDisplacedLatticeHasKnownAmplitudes()
    {
        var s = Measure(Fcc(i => new Vec3d(i % 2 == 0 ? A / 8 : -A / 8, 0, 0)));
        NearComplex(new Complex(Math.Sqrt(0.5), 0), s.S111, 1e-13, "S111");
        NearComplex(Complex.Zero, s.S222, 1e-13, "S222");
        NearComplex(Complex.Zero, s.S200, 1e-13, "S200");
        Near.Relative(A * A / 64, s.MeanSquaredDisplacementA2, 1e-13, "M");
    }

    /// <summary>261217Cl 追加 (I28-P P145): 半分ずつ y (または z) に ±a/8 動かす。S₁₁₁ = √2/2、S₂₂₂ = 0、S₂₀₀ = 1 (200 は x だけを見る)、M = a²/64。
    /// x の場合 (上) と合わせて、反射の指数の取り違えと成分の脱落を見分ける</summary>
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public void TransverseHalfDisplacementLeaves200(int axis)
    {
        var s = Measure(Fcc(i => (i % 2 == 0 ? A / 8 : -A / 8) * (axis == 1 ? new Vec3d(0, 1, 0) : new Vec3d(0, 0, 1))));
        NearComplex(new Complex(Math.Sqrt(0.5), 0), s.S111, 1e-13, "S111");
        NearComplex(Complex.Zero, s.S222, 1e-13, "S222");
        NearComplex(Complex.One, s.S200, 1e-13, "S200");
        Near.Relative(A * A / 64, s.MeanSquaredDisplacementA2, 1e-13, "M");
    }

    /// <summary>261217Cl 追加 (I28-D D143・I28-P P143): 全原子に共通の大きな整数像 (x に 2×10⁹) を足しても、±10⁻⁷ Å の変位の M と反射は変わらない
    /// (共通の像を long の差で先に除き、位相は c − round(c) で。以前は M が 10⁻³⁰ に潰れ、Im S₁₁₁ が −3×10⁻⁶ になった)</summary>
    [Fact]
    public void CommonLargeImageKeepsSmallDisplacements()
    {
        const double delta = 1e-7;
        var c = Fcc(i => new Vec3d(i % 2 == 0 ? delta : -delta, 0, 0));
        var a = Measure(c);
        for (var i = 0; i < c.Ix.Length; i++) c.Ix[i] += 2_000_000_000;
        var b = Measure(c);
        Near.Relative(delta * delta, a.MeanSquaredDisplacementA2, 1e-6, "M");
        Near.Relative(a.MeanSquaredDisplacementA2, b.MeanSquaredDisplacementA2, 1e-6, "M with the common image");
        NearComplex(a.S111, b.S111, 1e-13, "S111");
        NearComplex(a.S222, b.S222, 1e-13, "S222");
        NearComplex(a.S200, b.S200, 1e-13, "S200");
    }

    /// <summary>261217Cl 追加 (I28-D D144): 予約値でない負の pairB、範囲外の pairB (ParamName は pairB)、非有限の基準位置、総質量のあふれは拒む</summary>
    [Fact]
    public void ProbeRejectsInvalidInputs()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new ObservationPlan(4, pairB: -2));
        Assert.Equal(4, new ObservationPlan(4).PairB);
        var c = Fcc();
        var n = c.Masses.Length;
        Assert.Equal("pairB", Assert.Throws<ArgumentOutOfRangeException>(() => new StructureProbe(c.Reference, c.Masses, Nc, 0, n)).ParamName);
        Assert.Equal("pairA", Assert.Throws<ArgumentOutOfRangeException>(() => new StructureProbe(c.Reference, c.Masses, Nc, n, 1)).ParamName);
        var reference = c.Reference.ToArray();
        reference[3] = new Vec3d(0, double.NaN, 0);
        Assert.Throws<ArgumentException>(() => new StructureProbe(reference, c.Masses, Nc, 0, Nc));
        var heavy = Enumerable.Repeat(1e306, n).ToArray();
        Assert.Throws<ArgumentOutOfRangeException>(() => new StructureProbe(c.Reference, heavy, Nc, 0, Nc));
    }

    /// <summary>重心のずれは質量の重み: 1/4 の原子 (質量 3) を x に −a/12、3/4 (質量 1) を +a/12 動かすと質量の重みの重心は動かず、
    /// M = (a/12)²、S₁₁₁ = (3/4)e^{−iπ/6} + (1/4)e^{iπ/6} = √3/2 − i/4 (重みなしの平均を引くと a/24 ずれて違う値)。
    /// 261218Cl 変更 (多元素化 E3): 質量が原子で違うと反射も質量の重み → 両群の重みが 3·¼ = 1·¾ で等しく S₁₁₁ = cos(π/6) = √3/2 (虚部 0)</summary>
    [Fact]
    public void CenterOfMassIsMassWeighted()
    {
        var c = Fcc(i => new Vec3d(i % 4 == 0 ? -A / 12 : A / 12, 0, 0));
        for (var i = 0; i < c.Masses.Length; i++) c.Masses[i] = i % 4 == 0 ? 3 : 1;
        var s = Measure(c);
        Near.Relative(A * A / 144, s.MeanSquaredDisplacementA2, 1e-13, "M");
        //NearComplex(new Complex(Math.Sqrt(3) / 2, -0.25), s.S111, 1e-13, "S111"); // 261218Cl 変更前 (E3)
        NearComplex(new Complex(Math.Sqrt(3) / 2, 0), s.S111, 1e-13, "S111");
    }

    /// <summary>原子・格子点・質量・選んだ 2 原子を一緒に並べ替えても同じ標本 (足す順だけ違う)。質量が違えば重心の重みも一緒に動く</summary>
    [Fact]
    public void PermutationWithSiteIdsIsInvariant()
    {
        var random = new Random(261217);
        var c = Fcc(_ => new Vec3d(random.NextDouble() - 0.5, random.NextDouble() - 0.5, random.NextDouble() - 0.5) * 0.4);
        for (var i = 0; i < c.Masses.Length; i++) c.Masses[i] = 10 + 50 * random.NextDouble();
        var n = c.X.Length;
        var order = Enumerable.Range(0, n).OrderBy(_ => random.Next()).ToArray(); // 新しい添字 j に元の原子 order[j]
        int[] P(int[] v) => order.Select(i => v[i]).ToArray();
        double[] Pd(double[] v) => order.Select(i => v[i]).ToArray();
        var permuted = new Configuration(c.Cell, Pd(c.X), Pd(c.Y), Pd(c.Z), P(c.Ix), P(c.Iy), P(c.Iz), order.Select(i => c.Reference[i]).ToArray(), Pd(c.Masses));
        var (a, b) = (Measure(c), Measure(permuted, Array.IndexOf(order, 0), Array.IndexOf(order, Nc)));
        Near.Relative(a.MeanSquaredDisplacementA2, b.MeanSquaredDisplacementA2, 1e-13, "M");
        Assert.Equal(a.SelectedDistanceA, b.SelectedDistanceA);
        NearComplex(a.S111, b.S111, 1e-14, "S111");
        NearComplex(a.S222, b.S222, 1e-14, "S222");
        NearComplex(a.S200, b.S200, 1e-14, "S200");
        Assert.True(a.MeanSquaredDisplacementA2 > 0.01);
    }

    /// <summary>短い区間 (平衡化 7・統計 13・延長 11、間隔 5・10) で、標本は区間内の番号 k = Step − b が間隔の倍数の歩だけ (区間の最後が倍数でなくても足さない)。
    /// 待ちから延長した低温の統計は同じ区間に足し続ける ((7, 31]: 12・17・22・27 と 17・27)</summary>
    [Fact]
    public void SamplingUsesTheSegmentOrdinal()
    {
        var observer = new HeatingObserver(new ObservationPlan(4));
        var run = new MdRunCore(new StandardHeatingPlan(cellsPerEdge: 4, equilibrationSteps: 7, statisticsSteps: 13, extensionSteps: 11), observer);
        Assert.Equal(AdvanceStopReason.SegmentBoundary, run.AdvanceUntilBoundary(100).Reason);
        Assert.Equal(AdvanceStopReason.AwaitingHeating, run.AdvanceUntilBoundary(100).Reason);
        run.Extend();
        Assert.Equal(AdvanceStopReason.AwaitingHeating, run.AdvanceUntilBoundary(100).Reason);
        run.Heat();
        Assert.Equal(AdvanceStopReason.SegmentBoundary, run.AdvanceUntilBoundary(100).Reason);
        Assert.Equal(AdvanceStopReason.Completed, run.AdvanceUntilBoundary(100).Reason);
        var expected = new (RunSegment, long, long, long[], long[])[]
        {
            (RunSegment.LowEquilibration, 0, 7, [5], []),
            (RunSegment.LowStatistics, 7, 31, [12, 17, 22, 27], [17, 27]),
            (RunSegment.HighEquilibration, 31, 38, [36], []),
            (RunSegment.HighStatistics, 38, 51, [43, 48], [48]),
        };
        Assert.Equal(expected.Length, observer.Segments.Count);
        for (var i = 0; i < expected.Length; i++)
        {
            var (segment, b, e, thermodynamic, structural) = expected[i];
            var s = observer.Segments[i];
            Assert.Equal((segment, b, e, e), (s.Segment, s.BaseStep, s.EndStep, s.LastStep));
            Assert.Equal(thermodynamic, s.Thermodynamic.Select(t => t.Step));
            Assert.Equal(structural, s.Structural.Select(t => t.Step));
        }
    }

    /// <summary>区間の H_eff の基準は b の歩の累計 (直前の区間の最後の歩。最初の区間は歩 0 の 0)、最後は e の歩の累計 (I27-D D133・P129: 最初の標本を基準にすると 5 歩分が抜ける)。
    /// 観測者があってもなくても軌跡・乱数は同じ</summary>
    [Fact]
    public void SegmentDriftUsesTheBaseStepAndObservationKeepsTheTrajectory()
    {
        var plan = new StandardHeatingPlan(cellsPerEdge: 4, equilibrationSteps: 7, statisticsSteps: 13, extensionSteps: 11);
        var observer = new HeatingObserver(new ObservationPlan(4));
        var drift = new Dictionary<long, double>();
        var (observed, recorded) = (new MdRunCore(plan, observer), new MdRunCore(plan, new DriftRecorder(drift)));
        var plain = new MdRunCore(plan);
        foreach (var run in new[] { observed, recorded, plain })
            while (run.Phase != HeatingPhase.Completed)
            {
                if (run.Phase == HeatingPhase.AwaitingHeating) run.Heat();
                else Assert.True(run.TryStep());
            }
        Assert.Equal(0.0, drift[0]);
        foreach (var s in observer.Segments)
            Assert.Equal((drift[s.BaseStep], drift[s.EndStep]), (s.BaseDriftEv, s.LastDriftEv));
        Assert.NotEqual(0.0, observer.Segments[^1].LastDriftEv);
        var a = observed.Current;
        var b = plain.Current;
        Assert.Equal(b.X.ToArray(), a.X.ToArray());
        Assert.Equal(b.Vz.ToArray(), a.Vz.ToArray());
        Assert.Equal((b.ThermostatRandomState, b.BarostatRandomState, b.Cell.VolumeA3), (a.ThermostatRandomState, a.BarostatRandomState, a.Cell.VolumeA3));
    }

    sealed class DriftRecorder(Dictionary<long, double> drift) : IStepObserver
    {
        public void OnStarted(in CompletedStepView initial) => drift[initial.Step] = initial.EffectiveEnergyDriftEv;

        public void OnCompleted(in CompletedStepView step) => drift[step.Step] = step.EffectiveEnergyDriftEv;
    }

    /// <summary>開始の前の観測・2 回目の開始・歩の取りこぼしは InvalidOperationException</summary>
    [Fact]
    public void ObserverRejectsMissingSteps()
    {
        var run = new MdRunCore(new StandardHeatingPlan(cellsPerEdge: 4, equilibrationSteps: 7, statisticsSteps: 13));
        var observer = new HeatingObserver(new ObservationPlan(4));
        var rejected = 0;
        try { observer.OnCompleted(run.Current); } catch (InvalidOperationException) { rejected++; }
        observer.OnStarted(run.Current);
        try { observer.OnStarted(run.Current); } catch (InvalidOperationException) { rejected++; }
        Assert.True(run.TryStep());
        Assert.True(run.TryStep());
        try { observer.OnCompleted(run.Current); } catch (InvalidOperationException) { rejected++; }
        Assert.Equal(3, rejected);
        Assert.Empty(observer.Segments);
    }

    /// <summary>同じ区間の中の取りこぼし (歩 1 の次に歩 3)、歩 0 でない開始 (261217Cl 変更 I28-D D141・I28-P P141: 区間の境目の歩 7 からでも拒む)、
    /// 歩は続いていても新しい区間の最初の歩が k ≠ 1 (平衡化 2 歩の実行の歩 1・2 の後に、平衡化 1 歩の実行の歩 3 = 統計の k = 2) は InvalidOperationException
    /// (三つの検査は互いの代わりにならない)</summary>
    [Fact]
    public void ObserverRejectsGapsWithinAndAtTheStartOfASegment()
    {
        var run = new MdRunCore(new StandardHeatingPlan(cellsPerEdge: 4, equilibrationSteps: 7, statisticsSteps: 13));
        var within = new HeatingObserver(new ObservationPlan(4));
        within.OnStarted(run.Current);
        Assert.True(run.TryStep());
        within.OnCompleted(run.Current);
        Assert.True(run.TryStep());
        Assert.True(run.TryStep());
        var rejected = 0;
        try { within.OnCompleted(run.Current); } catch (InvalidOperationException) { rejected++; }
        while (run.Step < 7) Assert.True(run.TryStep());
        var late = new HeatingObserver(new ObservationPlan(4));
        try { late.OnStarted(run.Current); } catch (InvalidOperationException) { rejected++; }
        Assert.True(run.TryStep());
        try { late.OnCompleted(run.Current); } catch (InvalidOperationException) { rejected++; }
        Assert.Empty(late.Segments);
        var (two, one) = (new MdRunCore(new StandardHeatingPlan(cellsPerEdge: 4, equilibrationSteps: 2, statisticsSteps: 13)),
            new MdRunCore(new StandardHeatingPlan(cellsPerEdge: 4, equilibrationSteps: 1, statisticsSteps: 13)));
        var spliced = new HeatingObserver(new ObservationPlan(4));
        spliced.OnStarted(two.Current);
        for (var i = 0; i < 2; i++)
        {
            Assert.True(two.TryStep());
            spliced.OnCompleted(two.Current);
        }
        for (var i = 0; i < 3; i++) Assert.True(one.TryStep());
        Assert.Equal((RunSegment.LowStatistics, 2L), (one.Current.Segment, one.Current.StepInSegment));
        try { spliced.OnCompleted(one.Current); } catch (InvalidOperationException) { rejected++; }
        Assert.Equal(4, rejected);
        Assert.Equal((RunSegment.LowEquilibration, 2L), (spliced.Segments.Single().Segment, spliced.Segments.Single().LastStep));
    }

    /// <summary>261217Cl 追加 (I28-D D140・I28-P P140): 観測の単位胞の数が実行と違えば (4³ の実行を 5³ で、5³ の実行を 4³ で) 構築のときに ArgumentException。
    /// 区間・標本は作らない (以前は例外なしに格子定数 4.22 Å・反射ほぼ 0 を記録した)</summary>
    [Fact]
    public void ObserverRejectsMismatchedCells()
    {
        foreach (var (runCells, observedCells) in new[] { (4, 5), (5, 4) })
        {
            var observer = new HeatingObserver(new ObservationPlan(observedCells));
            Assert.Throws<ArgumentException>(() => new MdRunCore(new StandardHeatingPlan(cellsPerEdge: runCells, equilibrationSteps: 7, statisticsSteps: 13), observer));
            Assert.Empty(observer.Segments);
            Assert.Throws<InvalidOperationException>(() => observer.OnCompleted(new MdRunCore(new StandardHeatingPlan(cellsPerEdge: observedCells)).Current));
        }
    }

    /// <summary>261217Cl 追加 (I28-D D142・I28-P P143): 構造の測定が失敗した歩 (別の原子数の配置) は何も足さない (区間も熱力学の標本も最後の歩も)。
    /// その後に正しい歩 1 を渡せば、区間 1 つ・標本は 1 つずつ</summary>
    [Fact]
    public void ObservationFailureCommitsNothing()
    {
        var (run, other) = (new MdRunCore(new StandardHeatingPlan(cellsPerEdge: 4)), new MdRunCore(new StandardHeatingPlan(cellsPerEdge: 5)));
        var observer = new HeatingObserver(new ObservationPlan(4, thermodynamicStride: 1, structuralStride: 1));
        observer.OnStarted(run.Current);
        Assert.True(other.TryStep());
        Assert.Throws<ArgumentException>(() => observer.OnCompleted(other.Current));
        Assert.Empty(observer.Segments);
        Assert.True(run.TryStep());
        observer.OnCompleted(run.Current);
        var s = observer.Segments.Single();
        Assert.Equal((1, 1, 1L), (s.Thermodynamic.Count, s.Structural.Count, s.LastStep));
    }

    /// <summary>LongRunning (codex2 I27-P P133): 標準の加熱実験の統計区間の観測が、P の独立な観測者と同じ軌跡で一致する (表示の桁の半分まで)。
    /// 熱力学 8,000・構造 4,000 標本、R_h = |⟨S_h⟩|²、RMS = √⟨M⟩、ΔH_eff/(Nε) = (累計(e) − 累計(b))/(Nε)。物理の傾向の幅 (P139) も</summary>
    [Fact]
    [Trait("Category", "LongRunning")]
    public void StandardHeatingReferenceObservables()
    {
        var plan = new StandardHeatingPlan();
        var observer = new HeatingObserver(new ObservationPlan(plan.CellsPerEdge));
        var run = new MdRunCore(plan, observer);
        while (run.Phase != HeatingPhase.Completed)
        {
            var r = run.AdvanceUntilBoundary(long.MaxValue);
            Assert.NotEqual(AdvanceStopReason.Faulted, r.Reason);
            if (r.Reason == AdvanceStopReason.AwaitingHeating) run.Heat();
        }
        var statistics = observer.Segments.Where(s => s.IsStatistics).ToArray();
        Assert.Equal(2, statistics.Length);
        var expected = new[]
        {
            (T: 35.825858, A: 5.36151784, P: 0.130142, Rms: 0.252091, D: 3.797596, R111: 0.91620495, R222: 0.70473517, R200: 0.89080729, Drift: 1.706e-6),
            (T: 59.767338, A: 5.44219034, P: 0.050874, Rms: 0.372476, D: 3.858115, R111: 0.83242751, R222: 0.48059604, R200: 0.78156656, Drift: 2.394e-5),
        };
        for (var k = 0; k < 2; k++)
        {
            var (s, e) = (statistics[k], expected[k]);
            Assert.Equal((8000, 4000), (s.Thermodynamic.Count, s.Structural.Count));
            double Mean(IEnumerable<double> v) => v.Average();
            double Intensity(Func<StructuralSample, Complex> f) => Complex.Abs(s.Structural.Aggregate(Complex.Zero, (acc, x) => acc + f(x)) / s.Structural.Count) is var m ? m * m : 0;
            var (t, a, p) = (Mean(s.Thermodynamic.Select(x => x.TemperatureK)), Mean(s.Thermodynamic.Select(x => x.LatticeConstantA)),
                Mean(s.Thermodynamic.Select(x => x.PressureEvPerA3!.Value / Ar.PressureEvPerA3)));
            var rms = Math.Sqrt(Mean(s.Structural.Select(x => x.MeanSquaredDisplacementA2)));
            var distance = Mean(s.Structural.Select(x => x.SelectedDistanceA));
            var (r111, r222, r200) = (Intensity(x => x.S111), Intensity(x => x.S222), Intensity(x => x.S200));
            var drift = (s.LastDriftEv - s.BaseDriftEv) / (plan.AtomCount * Ar.EpsilonEv);
            output.WriteLine($"{s.Segment}: T {t:R} a {a:R} P* {p:R} RMS {rms:R} d {distance:R} R111 {r111:R} R222 {r222:R} R200 {r200:R} drift {drift:R}");
            Near.Absolute(e.T, t, 0.6e-6, "T");
            Near.Absolute(e.A, a, 0.6e-8, "a");
            Near.Absolute(e.P, p, 0.6e-6, "P*");
            Near.Absolute(e.Rms, rms, 0.6e-6, "RMS");
            Near.Absolute(e.D, distance, 0.6e-6, "distance");
            Near.Absolute(e.R111, r111, 0.6e-8, "R111");
            Near.Absolute(e.R222, r222, 0.6e-8, "R222");
            Near.Absolute(e.R200, r200, 0.6e-8, "R200");
            Near.Absolute(e.Drift, drift, 0.6e-3 * Math.Abs(e.Drift), "ΔH_eff/(Nε)");
        }
        // 物理の傾向 (P139 の初期の幅): 高温で RMS が増え、反射が弱まり、222 が最も大きく弱まる
        var (low, high) = (statistics[0], statistics[1]);
        // 変更前: double R222(SegmentSamples s) => Complex.Abs(s.Structural.Aggregate(Complex.Zero, (acc, x) => acc + x.S222) / s.Structural.Count) is var m ? m * m : 0;
        // 変更前: Assert.InRange(1 - R222(high) / R222(low), 0.25, 0.40);
        // 261217Cl 変更 (I28-D D146): 傾向を参照値と別に直接確かめる (RMS の増加、3 反射の減少、222 の減少率が最大)
        double R(SegmentSamples s, Func<StructuralSample, Complex> f) => Complex.Abs(s.Structural.Aggregate(Complex.Zero, (acc, x) => acc + f(x)) / s.Structural.Count) is var m ? m * m : 0;
        double Rms(SegmentSamples s) => Math.Sqrt(s.Structural.Average(x => x.MeanSquaredDisplacementA2));
        Assert.True(Rms(high) > Rms(low), "RMS increases on heating");
        var drop = new[] { (Func<StructuralSample, Complex>)(x => x.S111), x => x.S222, x => x.S200 }.Select(f => 1 - R(high, f) / R(low, f)).ToArray();
        Assert.All(drop, d => Assert.True(d > 0, $"reflection weakens ({d})"));
        Assert.True(drop[1] > drop[0] && drop[1] > drop[2], "222 weakens most");
        Assert.InRange(drop[1], 0.25, 0.40);
    }
}
