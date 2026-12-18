using ReciPro.Atomistics.Export;
using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Runs;
using ReciPro.Atomistics.Tests.Fixtures;

namespace ReciPro.Atomistics.Tests.Runs;

/// <summary>261218Cl 追加 (多元素化 E2、作者 12-18・codex2 I75): FCC・固溶体・L1₂・B2 の格子、計画の模型と質量と時間刻み、静的な格子定数、短い MD。
/// 参照値は I75-P の独立の計算 (静的 a₀: Cu₃Au 3.77246 Å・NiAl (σ_AB 0.94 倍) 2.87876 Å、Δt: 0.5931・0.4245 fs)</summary>
public class MultiElementPlanTests
{
    static LjModel Pair(string a, string b, double sigmaFactor = 1)
    {
        var (ea, eb) = (LjElementTable.Get(a), LjElementTable.Get(b));
        return sigmaFactor == 1 ? new LjModel(ea.Species, eb.Species) : new LjModel(ea.Species, eb.Species, sigmaABA: sigmaFactor * 0.5 * (ea.SigmaA + eb.SigmaA));
    }

    static readonly LjModel Cu3Au = Pair("Cu", "Au"), NiAl = Pair("Ni", "Al", LjElementTable.IllustrativeB2SigmaFactor);

    [Fact]
    public void LatticesHaveTheRightAtomsAndSpecies()
    {
        const double a = 4;
        var (fcc, fccSpecies) = CubicLattice.Build(LatticeKind.Fcc, a, 5);
        Assert.Equal(FccLattice.Build(a, 5, 5, 5).PositionsA, fcc.PositionsA); // 並び (ID) は従来の FCC と同じ
        Assert.All(fccSpecies, s => Assert.Equal(0, s));

        var (l12, l12Species) = CubicLattice.Build(LatticeKind.L12, a, 5);
        Assert.Equal(fcc.PositionsA, l12.PositionsA);
        Assert.Equal(125, l12Species.Count(s => s == 1)); // A₃B
        for (var i = 0; i < l12.PositionsA.Length; i++)
        {
            var p = l12.PositionsA[i] / a;
            var corner = IsInteger(p.X) && IsInteger(p.Y) && IsInteger(p.Z);
            Assert.Equal(corner ? 1 : 0, l12Species[i]); // B は角
        }

        var (b2, b2Species) = CubicLattice.Build(LatticeKind.B2, a, 6);
        Assert.Equal(432, b2.PositionsA.Length);
        Assert.Equal(216, b2Species.Count(s => s == 1));
        Assert.Equal(6 * a, b2.Cell.H.M00);
        for (var i = 0; i < b2.PositionsA.Length; i++)
        {
            var p = b2.PositionsA[i] / a;
            Assert.Equal(IsInteger(p.X) ? 0 : 1, b2Species[i]);
            Assert.Equal(IsInteger(p.X), IsInteger(p.Y));
            Assert.Equal(IsInteger(p.X), IsInteger(p.Z));
        }

        // 既定の対は原子 0 の最近接 (FCC 系 a/√2、B2 は √3a/2 の A-B)
        Assert.Equal(a / Math.Sqrt(2), (fcc.PositionsA[CubicLattice.DefaultPairB(LatticeKind.Fcc, 5)] - fcc.PositionsA[0]).Length, 12);
        var bb = CubicLattice.DefaultPairB(LatticeKind.B2, 6);
        Assert.Equal(Math.Sqrt(3) * a / 2, (b2.PositionsA[bb] - b2.PositionsA[0]).Length, 12);
        Assert.Equal((0, 1), (b2Species[0], b2Species[bb]));

        static bool IsInteger(double v) => Math.Abs(v - Math.Round(v)) < 1e-12;
    }

    [Fact]
    public void SolidSolutionHasTheRequestedCountAndDependsOnlyOnTheSeed()
    {
        var (_, s1) = CubicLattice.Build(LatticeKind.SolidSolution, 4, 5, 0.3, 11);
        var (_, s2) = CubicLattice.Build(LatticeKind.SolidSolution, 4, 5, 0.3, 11);
        var (_, s3) = CubicLattice.Build(LatticeKind.SolidSolution, 4, 5, 0.3, 12);
        Assert.Equal(150, s1.Count(s => s == 1));
        Assert.Equal(s1, s2);
        Assert.NotEqual(s1, s3);
        Assert.Throws<ArgumentOutOfRangeException>(() => CubicLattice.Build(LatticeKind.SolidSolution, 4, 5, 0, 11));
        Assert.Throws<ArgumentOutOfRangeException>(() => CubicLattice.Build(LatticeKind.SolidSolution, 4, 5, 1, 11));
    }

    [Fact]
    public void DefaultPlanIsTheOldArgonPlan()
    {
        var plan = new StandardHeatingPlan();
        Assert.Equal(LatticeKind.Fcc, plan.Lattice);
        Assert.Equal(LjModel.Single(LennardJonesScale.Argon), plan.Model);
        Assert.Equal(0.002 * LennardJonesScale.Argon.TimeFs, plan.TimeStepFs); // 演算の順も従来どおり
        Assert.Equal(500, plan.AtomCount);
        var (lattice, species) = plan.Build();
        Assert.Equal(FccLattice.Build(plan.LatticeConstantA, 5, 5, 5).PositionsA, lattice.PositionsA);
        Assert.All(plan.MassesU(species), m => Assert.Equal(LennardJonesScale.Argon.MassU, m));
        Assert.Equal(plan, new StandardHeatingPlan(model: LjModel.Single(LennardJonesScale.Argon)));
    }

    [Fact]
    public void PlanChecksTheModelAndTheLattice()
    {
        Assert.Throws<ArgumentException>(() => new StandardHeatingPlan(lattice: LatticeKind.L12)); // 単元素の模型で 2 種の格子
        Assert.Throws<ArgumentException>(() => new StandardHeatingPlan(model: Cu3Au)); // 2 種の模型で FCC
        Assert.Throws<ArgumentOutOfRangeException>(() => new StandardHeatingPlan(model: Cu3Au, lattice: LatticeKind.SolidSolution));
        Assert.Throws<ArgumentOutOfRangeException>(() => new StandardHeatingPlan(model: Cu3Au, lattice: LatticeKind.L12, fractionB: 0.25));
        Assert.Throws<ArgumentException>(() => new StandardHeatingPlan(scale: LennardJonesScale.Argon, model: Cu3Au, lattice: LatticeKind.L12));
        var plan = new StandardHeatingPlan(model: Cu3Au, lattice: LatticeKind.L12, latticeConstantInSigma: 3.77246 / 2.338);
        Assert.Equal(LjElementTable.Get("Cu").Species.Scale, plan.Scale); // 換算の単位は種 A
        var (_, species) = plan.Build();
        var masses = plan.MassesU(species);
        Assert.Equal(125, masses.Count(m => m == 196.96657));
        Assert.Equal(375, masses.Count(m => m == 63.546));
        Assert.Equal(432, new StandardHeatingPlan(model: NiAl, lattice: LatticeKind.B2, cellsPerEdge: 6, latticeConstantInSigma: 1.26).AtomCount);
    }

    [Fact]
    public void TimeStepUsesTheFastestPairWithTheReducedMass()
    {
        // I75-P P424 と Claude の独立の計算 (python): Cu₃Au 0.5931365875895948 fs、σ_AB 0.94 倍の NiAl 0.42451605188838515 fs
        Near.Relative(0.5931365875895948, new StandardHeatingPlan(model: Cu3Au, lattice: LatticeKind.L12, latticeConstantInSigma: 1.6).TimeStepFs, 1e-9, "Cu3Au");
        Near.Relative(0.42451605188838515, new StandardHeatingPlan(model: NiAl, lattice: LatticeKind.B2, latticeConstantInSigma: 1.26, cellsPerEdge: 6).TimeStepFs, 1e-9, "NiAl");
        // 同じ値の 2 種は単元素の時間の単位に (2μ = m)
        var same = new LjModel(new LjSpecies("Ar", LennardJonesScale.Argon), new LjSpecies("Kr", LennardJonesScale.Argon));
        Near.Relative(LennardJonesScale.Argon.TimeFs, new StandardHeatingPlan(model: same, lattice: LatticeKind.L12).TimeUnitFs, 1e-15, "identical species");
    }

    [Fact]
    public void StaticLatticeConstantsMatchTheIndependentValues()
    {
        Near.Absolute(StandardHeatingPlan.StaticLatticeConstantInSigma, StandardHeatingPlan.MinimizeStaticLatticeConstant(LjModel.Single(LennardJonesScale.Argon), LatticeKind.Fcc, 5), 1e-7, "Ar FCC");
        Near.Absolute(3.77246, 2.338 * StandardHeatingPlan.MinimizeStaticLatticeConstant(Cu3Au, LatticeKind.L12, 5), 1e-5, "Cu3Au L12 (A)");
        Near.Absolute(2.87876, 2.282 * StandardHeatingPlan.MinimizeStaticLatticeConstant(NiAl, LatticeKind.B2, 6), 1e-5, "NiAl B2 (A)");
    }

    [Fact]
    public void ShortRunsOfTheOrderedAlloysAndTheSolidSolutionStayFinite()
    {
        foreach (var (model, lattice, nc, x) in new (LjModel, LatticeKind, int, double)[] { (Cu3Au, LatticeKind.L12, 5, 0), (NiAl, LatticeKind.B2, 6, 0), (Pair("Ar", "Kr"), LatticeKind.SolidSolution, 5, 0.3) })
        {
            var a = StandardHeatingPlan.MinimizeStaticLatticeConstant(model, lattice, nc, x);
            var core = new MdRunCore(new StandardHeatingPlan(model: model, lattice: lattice, cellsPerEdge: nc, latticeConstantInSigma: a, fractionB: x));
            for (var k = 0; k < 300; k++) Assert.True(core.TryStep(), $"{lattice} step {k}");
            var view = core.Current;
            Assert.True(double.IsFinite(view.PotentialEv) && view.TemperatureK > 0, $"{lattice}");
        }
    }

    [Fact]
    public void ReflectionsAreWeightedByMassWhenTheMassesDiffer()
    {
        // 静的な B2 の NiAl: A (0,0,0) と B (½,½,½) で 111 の位相が逆 → S₁₁₁ = (m_A − m_B)/(m_A + m_B)。222・200 は 1 (I75-D D528: 同じ重みでは 111 が消える)
        var plan = new StandardHeatingPlan(model: NiAl, lattice: LatticeKind.B2, cellsPerEdge: 6, latticeConstantInSigma: 1.26);
        var (lattice, species) = plan.Build();
        var masses = plan.MassesU(species);
        var n = masses.Length;
        var reference = lattice.PositionsA.Select(p => lattice.Cell.ToFractional(p)).ToArray();
        var probe = new StructureProbe(reference, masses, 6, 0, CubicLattice.DefaultPairB(LatticeKind.B2, 6));
        Assert.True(probe.WeightedReflections);
        var sample = probe.Measure(0, lattice.Cell, [.. lattice.PositionsA.Select(p => p.X)], [.. lattice.PositionsA.Select(p => p.Y)], [.. lattice.PositionsA.Select(p => p.Z)],
            new int[n], new int[n], new int[n]);
        Near.Absolute((58.6934 - 26.9815384) / (58.6934 + 26.9815384), sample.S111.Real, 1e-12, "S111");
        Near.Absolute(0, sample.S111.Imaginary, 1e-12, "Im S111");
        Near.Absolute(1, sample.S222.Real, 1e-12, "S222");
        Near.Absolute(1, sample.S200.Real, 1e-12, "S200");
        Near.Absolute(Math.Sqrt(3) * plan.LatticeConstantA / 2, sample.SelectedDistanceA, 1e-12, "nearest A-B");
        // 単元素は重みなし (従来の演算)
        var ar = new StandardHeatingPlan();
        var (arLattice, arSpecies) = ar.Build();
        Assert.False(new StructureProbe([.. arLattice.PositionsA.Select(p => arLattice.Cell.ToFractional(p))], ar.MassesU(arSpecies), 5, 0, 5).WeightedReflections);
    }

    [Fact]
    public void IdenticalSpeciesInASolidSolutionRunLikeThePureCrystal()
    {
        // A と B が同じ値なら、元素の割り当てに依らず純元素の FCC と同じ軌跡 (時間の単位が丸めで違いうるので、ビットでなく近さで。I75-P P417)
        var same = new LjModel(new LjSpecies("Ar", LennardJonesScale.Argon), new LjSpecies("Kr", LennardJonesScale.Argon));
        var pure = new MdRunCore(new StandardHeatingPlan(cellsPerEdge: 4));
        var mixed = new MdRunCore(new StandardHeatingPlan(cellsPerEdge: 4, model: same, lattice: LatticeKind.SolidSolution, fractionB: 0.4));
        for (var k = 0; k < 200; k++) Assert.True(pure.TryStep() && mixed.TryStep());
        Near.Relative(pure.Current.PotentialEv, mixed.Current.PotentialEv, 1e-9, "U");
        Near.Relative(pure.Current.KineticEv, mixed.Current.KineticEv, 1e-9, "K");
    }

    /// <summary>261218Cl 追加 (I76-D D537・D549): 静的な格子定数は探索の端を極小として返さない。σ_AB = 2σ_A の L1₂ は真の極小 (旧範囲 2.4 の外) を見つけ、
    /// 極小が範囲の外 (σ_AB = 3σ_A) や種の数の違いは拒む</summary>
    [Fact]
    public void StaticSearchDoesNotReturnTheEdgeOfTheRange()
    {
        var (cu, au) = (LjElementTable.Get("Cu"), LjElementTable.Get("Au"));
        var wide = new LjModel(cu.Species, au.Species, sigmaABA: 2 * cu.SigmaA);
        var a = StandardHeatingPlan.MinimizeStaticLatticeConstant(wide, LatticeKind.L12, 5);
        Assert.True(a > 2.4 && a < 3.6, $"{a}");
        Assert.Throws<ArgumentException>(() => StandardHeatingPlan.MinimizeStaticLatticeConstant(new LjModel(cu.Species, au.Species, sigmaABA: 3 * cu.SigmaA), LatticeKind.L12, 5));
        Assert.Throws<ArgumentException>(() => StandardHeatingPlan.MinimizeStaticLatticeConstant(Cu3Au, LatticeKind.Fcc, 5));
        Assert.Throws<ArgumentException>(() => StandardHeatingPlan.MinimizeStaticLatticeConstant(LjModel.Single(LennardJonesScale.Argon), LatticeKind.B2, 6));
        // 261218Cl 追加 (I77-D D554): 範囲の内で、最良点の隣がセル不足 (nc = 2 では a/σ ≤ 2.5 が使えず、真の極小 1.55 に届かない)
        Assert.Throws<ArgumentException>(() => StandardHeatingPlan.MinimizeStaticLatticeConstant(LjModel.Single(LennardJonesScale.Argon), LatticeKind.Fcc, 2));
    }

    /// <summary>261218Cl 追加 (I77-D D554・I76-D D545): 混合した ε_AB = √(ε_A ε_B) が 0 へアンダーフローする・∞ へ桁あふれする組は拒む</summary>
    [Fact]
    public void MixedValuesMustBeFiniteAndPositive()
    {
        foreach (var epsilon in new[] { 1e-200, 1e200 })
        {
            var (a, b) = (new LjSpecies("Ne", new LennardJonesScale(2, epsilon, 20)), new LjSpecies("Xe", new LennardJonesScale(3, epsilon, 131)));
            Assert.Throws<ArgumentOutOfRangeException>(() => new LjModel(a, b));
        }
    }

    /// <summary>261218Cl 追加 (I76-D D539): 箱の幅は最大の r_c + skin の 2 倍を越える。σ_AB 0.94 倍の NiAl (a = 2.879 Å) は nc = 5 で足りず、6 で足りる</summary>
    [Fact]
    public void PlanNeedsABoxWiderThanTheCutoffAndTheSkin()
    {
        var a = 2.87876 / 2.282;
        var e = Assert.Throws<ArgumentOutOfRangeException>(() => new MdRunCore(new StandardHeatingPlan(model: NiAl, lattice: LatticeKind.B2, cellsPerEdge: 5, latticeConstantInSigma: a)));
        Assert.Contains("use more unit cells", e.Message);
        Assert.True(new MdRunCore(new StandardHeatingPlan(model: NiAl, lattice: LatticeKind.B2, cellsPerEdge: 6, latticeConstantInSigma: a)).TryStep());
    }

    /// <summary>261218Cl 追加 (I76-D D540・P の固定値): 丸めで B が 0 個か全部になる割合は拒む。種 261216・500 原子・x = 0.02 の B は 10 個で番号は固定</summary>
    [Fact]
    public void SolidSolutionNeedsBothElementsAndIsFixedBySeed()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CubicLattice.Build(LatticeKind.SolidSolution, 4, 5, 0.0009, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => CubicLattice.Build(LatticeKind.SolidSolution, 4, 5, 0.9999, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new StandardHeatingPlan(model: Pair("Ar", "Kr"), lattice: LatticeKind.SolidSolution, fractionB: 0.0009));
        var (_, species) = CubicLattice.Build(LatticeKind.SolidSolution, 4, 5, 0.02, 261216);
        Assert.Equal([81, 136, 166, 187, 238, 289, 329, 348, 395, 406], Enumerable.Range(0, species.Length).Where(i => species[i] == 1));
    }

    /// <summary>261218Cl 追加 (I76-D D541): 反射を質量で重みづけする多元素では、等重みのガウス近似 G111・G222・G200 は取得不能</summary>
    [Fact]
    public void GaussianReflectionsAreUnavailableWhenWeighted()
    {
        var x = new HeatingExperiment(new StandardHeatingPlan(model: NiAl, lattice: LatticeKind.B2, cellsPerEdge: 6, latticeConstantInSigma: 2.87876 / 2.282, equilibrationSteps: 7, statisticsSteps: 40));
        while (x.Advance(long.MaxValue) is var r && r.Reason != AdvanceStopReason.AwaitingHeating) Assert.NotEqual(AdvanceStopReason.Faulted, r.Reason);
        Assert.True(x.Observer.WeightedReflections);
        var d = x.CompletedResults[^1].Displacements!;
        Assert.True(double.IsFinite(d.UIsoA2.Value!.Value));
        foreach (var g in new[] { d.G111, d.G222, d.G200 })
            Assert.Equal((null, EstimateStatus.Unavailable), (g.GaussianIntensity, g.Difference.Status));
    }

    /// <summary>261218Cl 追加 (I76-D D544・D546): 表の Ar の質量を編集すると効く。元素記号は正規のものだけ。
    /// 261218Cl 変更 (E4): 多元素の書き出しを拒む検査 (D542) は E4 で外した (往復は TrajectoryExportTests.MultiElementRunsRoundTrip)</summary>
    [Fact]
    public void TableEditsAreHonoredAndSymbolsAreChecked() // 261218Cl 変更 (E4): 旧名 MultiElementExportIsRejectedAndTableEditsAreHonored
    {
        //var x = new HeatingExperiment(new StandardHeatingPlan(model: Cu3Au, lattice: LatticeKind.L12, latticeConstantInSigma: 3.77246 / 2.338)); // 261218Cl 変更前 (E4: ここから 2 行)
        //Assert.Throws<NotSupportedException>(() => TrajectoryExportLayout.Create(TrajectoryExportSource.Capture(x)));
        var ar = LjElementTable.Get("Ar");
        Assert.Equal(LennardJonesScale.Argon, ar.Species.Scale);
        Assert.Equal(40.0, (ar with { MassU = 40.0 }).Species.Scale.MassU);
        Assert.Throws<ArgumentException>(() => new LjSpecies("ar", LennardJonesScale.Argon));
        Assert.Throws<ArgumentException>(() => new LjSpecies("Qq", LennardJonesScale.Argon));
        // I78-D D557: 明示した単元素の模型は記号が正本 (Ne を省いても Ne、別の記号は拒む)。表で編集した Ar は Ar のまま質量の列を書く。旧い尺度だけの入口は従来どおり記号を求める
        var neon = new StandardHeatingPlan(model: new LjModel(LjElementTable.Get("Ne").Species));
        var source = TrajectoryExportSource.Capture(new HeatingExperiment(neon));
        Assert.Equal(["Ne"], TrajectoryExportLayout.Create(source).Species);
        Assert.Throws<ArgumentException>(() => TrajectoryExportLayout.Create(source, species: "Ar"));
        var edited = TrajectoryExportLayout.Create(TrajectoryExportSource.Capture(new HeatingExperiment(new StandardHeatingPlan(model: new LjModel((ar with { MassU = 40.0 }).Species)))));
        Assert.Equal(["Ar"], edited.Species);
        Assert.True(edited.WritesMasses);
        Assert.Throws<ArgumentException>(() => TrajectoryExportLayout.Create(TrajectoryExportSource.Capture(new HeatingExperiment(new StandardHeatingPlan(scale: LjElementTable.Get("Ne").Species.Scale)))));
    }
}
