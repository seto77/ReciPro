using ReciPro.Atomistics.Execution;
using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Presentation;
using ReciPro.Atomistics.Runs;

namespace ReciPro.Atomistics.Tests.Runs;

/// <summary>261219Cl 追加 (A4、設計書 §8.18、codex2 I81-D D572〜D578): 「T の結晶」の記述。短い実験の確定した低温の区間を土台に、原子の表を手で差し替えて解析値で確かめる
/// (席の割り当て・席と元素ごとの U・L1₂ の 3c の軸・固溶体の静的なずれと実際の組成・席の移動・作れない理由・作成元の版の選び方・名前と Note)</summary>
public class TemperatureCrystalTests
{
    static LjModel Pair(string a, string b, double sigmaFactor = 1)
    {
        var (ea, eb) = (LjElementTable.Get(a), LjElementTable.Get(b));
        return sigmaFactor == 1 ? new LjModel(ea.Species, eb.Species) : new LjModel(ea.Species, eb.Species, sigmaABA: sigmaFactor * 0.5 * (ea.SigmaA + eb.SigmaA));
    }

    static readonly Dictionary<LatticeKind, (StandardHeatingPlan Plan, IntervalResult Low)> Runs = [];

    /// <summary>構造ごとに 1 回だけ短い実験 (平衡化 1,000 歩・統計 8,000 歩) を走らせ、確定した低温の区間を返す</summary>
    static (StandardHeatingPlan Plan, IntervalResult Low) Run(LatticeKind kind)
    {
        lock (Runs)
        {
            if (Runs.TryGetValue(kind, out var done)) return done;
            var (model, nc, x) = kind switch
            {
                LatticeKind.SolidSolution => (Pair("Ar", "Kr"), 5, 0.3),
                LatticeKind.L12 => (Pair("Cu", "Au"), 5, 0.0),
                LatticeKind.B2 => (Pair("Ni", "Al", LjElementTable.IllustrativeB2SigmaFactor), 6, 0.0),
                _ => (new LjModel(LjElementTable.Get("Ar").Species), 5, 0.0),
            };
            var a = kind == LatticeKind.Fcc ? StandardHeatingPlan.StaticLatticeConstantInSigma : StandardHeatingPlan.MinimizeStaticLatticeConstant(model, kind, nc, x);
            var plan = new StandardHeatingPlan(model: model, lattice: kind, cellsPerEdge: nc, latticeConstantInSigma: a, fractionB: x, equilibrationSteps: 1_000, statisticsSteps: 8_000);
            var experiment = new HeatingExperiment(plan);
            //while (experiment.Advance(long.MaxValue).Reason != AdvanceStopReason.AwaitingHeating) { } // 261219Cl 変更前
            AdvanceStopReason reason; // 261219Cl 変更 (I82-D D591: 失敗で止まっても無限に回らない)
            while ((reason = experiment.Advance(long.MaxValue).Reason) == AdvanceStopReason.SegmentBoundary) { }
            Assert.Equal(AdvanceStopReason.AwaitingHeating, reason);
            return Runs[kind] = (plan, experiment.CompletedResults.Last(r => r.Segment == RunSegment.LowStatistics));
        }
    }

    /// <summary>原子の表を差し替える (ID と歩 0 の格子点は元のまま)</summary>
    static IntervalResult WithAtoms(IntervalResult r, Func<AtomDisplacement, AtomDisplacement> change)
    {
        var d = r.Displacements!;
        return r with { Displacements = d with { Atoms = new AtomDisplacementTable([.. d.Atoms!.Select(change)]) } };
    }

    static SymmetricTensor3 Diag(double x, double y, double z) => new(x, y, z, 0, 0, 0);

    static int[] Parity(AtomDisplacement atom, int nc)
    {
        var p = 2 * nc * atom.ReferenceFractional;
        return [(int)Math.Abs(Math.Round(p.X)) % 2, (int)Math.Abs(Math.Round(p.Y)) % 2, (int)Math.Abs(Math.Round(p.Z)) % 2];
    }

    [Theory]
    [InlineData(LatticeKind.Fcc, 225, "4a")]
    [InlineData(LatticeKind.SolidSolution, 225, "4a")]
    [InlineData(LatticeKind.L12, 221, "1a,3c")]
    [InlineData(LatticeKind.B2, 221, "1a,1b")]
    public void RealRunsMakeTheRightSites(LatticeKind kind, int spaceGroup, string wyckoff)
    {
        var (plan, low) = Run(kind);
        var a = TemperatureCrystal.Assess(plan, low);
        Assert.Null(a.Issue);
        var c = a.Crystal!;
        Assert.Equal(spaceGroup, c.SpaceGroupNumber);
        Assert.Equal(wyckoff, string.Join(",", c.Sites.Select(s => s.Wyckoff)));
        Assert.Equal(low.Statistics.LatticeConstantA.Value!.Value / 10, c.LatticeConstantNm, 15);
        Assert.All(c.Sites.SelectMany(s => s.Atoms), x => Assert.True(x.UIsoA2 > 0.003 && x.UIsoA2 < 0.1, $"{x.Symbol} {x.UIsoA2}"));
        // SE は単元素の FCC だけ (I81-D D574)
        Assert.All(c.Sites.SelectMany(s => s.Atoms), x => Assert.Equal(kind == LatticeKind.Fcc ? low.Displacements!.UIsoA2.StandardError : null, x.UIsoStandardErrorA2));
        if (kind == LatticeKind.Fcc) Assert.Equal(low.Displacements!.UIsoA2.Value!.Value, c.Sites[0].Atoms[0].UIsoA2, 12); // 単元素は全体の U_iso と同じ
        if (kind == LatticeKind.L12)
        {
            var a3c = c.Sites[1].Atoms[0];
            Assert.Equal(("Cu", "Au"), (a3c.Symbol, c.Sites[0].Atoms[0].Symbol));
            Assert.True(a3c.UParallelA2 > 1.3 * a3c.UPerpendicularA2, $"U∥ {a3c.UParallelA2} U⊥ {a3c.UPerpendicularA2}"); // 面心の Cu は面に垂直に大きく振れる (測定 0.0206 / 0.0111)
        }
        if (kind == LatticeKind.B2) Assert.Equal(("Ni", "Al"), (c.Sites[0].Atoms[0].Symbol, c.Sites[1].Atoms[0].Symbol));
        Assert.False(c.IncludesStatic);
        Assert.Contains(TemperatureCrystalText.Formula(c), TemperatureCrystalText.Name(c));
        Assert.Contains("not a measured structure", TemperatureCrystalText.Note(c));
        Assert.Contains(TemperatureCrystalText.DiffractionNote, TemperatureCrystalText.Summary(c));
    }

    [Fact]
    public void SiteAndElementAveragesFollowTheTable()
    {
        // L1₂: 3c の原子は一意の軸 (親セルで整数の座標の軸) に 0.06、ほかに 0.02 → U∥ = 0.06・U⊥ = 0.02。角の B は 0.03 (I81-D D578)
        var (plan, low) = Run(LatticeKind.L12);
        var nc = plan.CellsPerEdge;
        var edited = WithAtoms(low, x =>
        {
            var odd = Parity(x, nc);
            if (odd.Sum() == 0) return x with { UA2 = Diag(0.03, 0.03, 0.03), MeanDisplacementFractional = default };
            var axis = Array.IndexOf(odd, 0);
            return x with { UA2 = Diag(axis == 0 ? 0.06 : 0.02, axis == 1 ? 0.06 : 0.02, axis == 2 ? 0.06 : 0.02), MeanDisplacementFractional = default };
        });
        var c = TemperatureCrystal.Assess(plan, edited).Crystal!;
        Assert.Equal(0.03, c.Sites[0].Atoms[0].UIsoA2, 14);
        var a3c = c.Sites[1].Atoms[0];
        Assert.Equal(0.06, a3c.UParallelA2!.Value, 14); // 和の丸め (一致は丸め誤差の範囲で)
        Assert.Equal(0.02, a3c.UPerpendicularA2!.Value, 14);
        Assert.Equal((0.06 + 2 * 0.02) / 3, a3c.UIsoA2, 14);
        Assert.Equal(0, c.MaxShiftA);

        // B2: 元素ごとに別の値
        var (b2Plan, b2Low) = Run(LatticeKind.B2);
        var b2 = TemperatureCrystal.Assess(b2Plan, WithAtoms(b2Low, x => x with { UA2 = Parity(x, b2Plan.CellsPerEdge).Sum() == 0 ? Diag(0.01, 0.02, 0.03) : Diag(0.04, 0.04, 0.04) })).Crystal!;
        Assert.Equal(0.02, b2.Sites[0].Atoms[0].UIsoA2, 14);
        Assert.Equal(0.04, b2.Sites[1].Atoms[0].UIsoA2, 14);
    }

    [Fact]
    public void SolidSolutionUsesTheRealizedFractionAndOptionalStaticShifts()
    {
        var (plan, low) = Run(LatticeKind.SolidSolution);
        var species = plan.Build().Species;
        var n = plan.AtomCount;
        var countB = species.Count(s => s == 1);
        var x = (double)countB / n;
        Assert.Equal(CubicLattice.SolidSolutionCount(0.3, n), countB);
        // 熱振動は A = 0.02・B = 0.01。平均の変位は B だけ x 方向に δ (分率) → μ̄ = x·δ、静的なずれ (I81-D の式)
        const double delta = 1e-3;
        var edited = WithAtoms(low, a => a with
        {
            UA2 = species[a.AtomId] == 0 ? Diag(0.02, 0.02, 0.02) : Diag(0.01, 0.01, 0.01),
            MeanDisplacementFractional = species[a.AtomId] == 1 ? new Vec3d(delta, 0, 0) : default,
        });
        var scale = plan.CellsPerEdge * low.Statistics.LatticeConstantA.Value!.Value;
        var staticA = scale * scale * (x * delta) * (x * delta) / 3;
        var staticB = scale * scale * ((1 - x) * delta) * ((1 - x) * delta) / 3;
        var thermal = TemperatureCrystal.Assess(plan, edited).Crystal!;
        var (ta, tb) = (thermal.Sites[0].Atoms[0], thermal.Sites[0].Atoms[1]);
        Assert.Equal(("Ar", "Kr"), (ta.Symbol, tb.Symbol));
        Assert.Equal((1 - x, x), (ta.Occupancy, tb.Occupancy)); // 要求の 0.3 でなく実際の比 (I81-D D572)
        Assert.Equal(x, thermal.RealizedFractionB);
        Assert.Equal(0.02, ta.UIsoA2, 14); // 既定は熱振動だけ (I81-D D577)
        Assert.Equal(0.01, tb.UIsoA2, 14);
        Assert.Equal(staticA, ta.UStaticA2!.Value, 15);
        Assert.Equal(staticB, tb.UStaticA2!.Value, 15);
        var both = TemperatureCrystal.Assess(plan, edited, includeStatic: true).Crystal!;
        Assert.True(both.IncludesStatic);
        Assert.Equal(0.02 + staticA, both.Sites[0].Atoms[0].UIsoA2, 15);
        Assert.Equal(0.01 + staticB, both.Sites[0].Atoms[1].UIsoA2, 15);
        Assert.Contains("+static", TemperatureCrystalText.Name(both));
        Assert.DoesNotContain("+static", TemperatureCrystalText.Name(thermal));
        Assert.Contains("realized 0.3", TemperatureCrystalText.Note(thermal));

        // 規則合金では静的なずれを足さない
        var (l12Plan, l12Low) = Run(LatticeKind.L12);
        Assert.False(TemperatureCrystal.Assess(l12Plan, l12Low, includeStatic: true).Crystal!.IncludesStatic);
    }

    [Fact]
    public void AnAtomFarFromItsSiteStopsTheCrystal()
    {
        var (plan, low) = Run(LatticeKind.Fcc);
        var scale = plan.CellsPerEdge * low.Statistics.LatticeConstantA.Value!.Value;
        var limit = TemperatureCrystal.LeftSiteFraction * low.Statistics.LatticeConstantA.Value!.Value / Math.Sqrt(2);
        // 原子 7 だけ動かす (ほかは 0)。μ̄ = μ₇/N なので、中心からのずれは (1 − 1/N)·|μ₇|
        var n = plan.AtomCount;
        IntervalResult Shift(double shiftA) => WithAtoms(low, a => a with { MeanDisplacementFractional = a.AtomId == 7 ? new Vec3d(0, shiftA / scale / (1 - 1.0 / n), 0) : default });
        var inside = TemperatureCrystal.Assess(plan, Shift(0.99 * limit));
        Assert.Null(inside.Issue);
        Assert.Equal((0.99 * limit, 7), (inside.Crystal!.MaxShiftA, inside.Crystal.MaxShiftAtomId), new ShiftComparer());
        var outside = TemperatureCrystal.Assess(plan, Shift(1.01 * limit));
        Assert.Equal(TemperatureCrystalIssue.AtomLeftSite, outside.Issue);
        Assert.Null(outside.Crystal);
        Assert.Contains("atom 8", outside.Reason); // 画面の番号は 1 から
    }

    sealed class ShiftComparer : IEqualityComparer<(double, int)>
    {
        public bool Equals((double, int) a, (double, int) b) => Math.Abs(a.Item1 - b.Item1) < 1e-12 && a.Item2 == b.Item2;
        public int GetHashCode((double, int) obj) => obj.Item2;
    }

    [Fact]
    public void MissingOrWrongInputsAreReasonsNotExceptions()
    {
        var (plan, low) = Run(LatticeKind.L12);
        Assert.Equal(TemperatureCrystalIssue.NotCompleted, TemperatureCrystal.Assess(plan, low with { Version = null }).Issue);
        Assert.Equal(TemperatureCrystalIssue.NotStatistics, TemperatureCrystal.Assess(plan, low with { Segment = RunSegment.LowEquilibration }).Issue);
        Assert.Equal(TemperatureCrystalIssue.NoAtoms, TemperatureCrystal.Assess(plan, low with { Displacements = low.Displacements! with { Atoms = null } }).Issue);
        var noSe = low.Statistics.LatticeConstantA with { StandardError = null, Status = EstimateStatus.MeanOnly };
        Assert.Equal(TemperatureCrystalIssue.NoStandardError, TemperatureCrystal.Assess(plan, low with { Statistics = low.Statistics with { LatticeConstantA = noSe } }).Issue);
        // 暫定でも作る (作者 12-19)。名前と文に暫定と書く
        var provisional = low.Statistics.LatticeConstantA with { Status = EstimateStatus.Provisional };
        var p = TemperatureCrystal.Assess(plan, low with { Statistics = low.Statistics with { LatticeConstantA = provisional } }).Crystal!;
        Assert.True(p.Provisional);
        Assert.Contains("provisional", TemperatureCrystalText.Name(p));
        Assert.Contains(TemperatureCrystalText.ProvisionalNote, TemperatureCrystalText.Summary(p));
        var met = low.Statistics.LatticeConstantA with { Status = EstimateStatus.StabilityCriterionMet };
        var u = low.Displacements!.UIsoA2 with { Status = EstimateStatus.StabilityCriterionMet };
        var stable = TemperatureCrystal.Assess(plan, low with { Statistics = low.Statistics with { LatticeConstantA = met }, Displacements = low.Displacements with { UIsoA2 = u } }).Crystal!;
        Assert.False(stable.Provisional);
        Assert.DoesNotContain("provisional", TemperatureCrystalText.Name(stable));
        // 原子の表が計画と合わない: 原子が 1 つ欠ける・角の B を面心へ動かした (元素が席と合わない)・ID の重複
        var atoms = low.Displacements.Atoms!.ToArray();
        Assert.Equal(TemperatureCrystalIssue.AtomMismatch, TemperatureCrystal.Assess(plan, low with { Displacements = low.Displacements with { Atoms = new AtomDisplacementTable(atoms[1..]) } }).Issue);
        var nc = plan.CellsPerEdge;
        var corner = atoms.First(x => Parity(x, nc).Sum() == 0);
        var face = atoms.First(x => Parity(x, nc).Sum() == 2);
        var swapped = atoms.Select(x => x.AtomId == corner.AtomId ? x with { ReferenceFractional = face.ReferenceFractional } : x).ToArray();
        Assert.Equal(TemperatureCrystalIssue.AtomMismatch, TemperatureCrystal.Assess(plan, low with { Displacements = low.Displacements with { Atoms = new AtomDisplacementTable(swapped) } }).Issue);
        var repeated = atoms.Select(x => x.AtomId == 3 ? x with { AtomId = 2 } : x).ToArray();
        Assert.Equal(TemperatureCrystalIssue.AtomMismatch, TemperatureCrystal.Assess(plan, low with { Displacements = low.Displacements with { Atoms = new AtomDisplacementTable(repeated) } }).Issue);
        // 261219Cl 追加 (I82-D D585): 終わっていない区間 (版はあるが ThroughStep < EndStep)、SE が NaN・負、状態が平均だけ
        Assert.Equal(TemperatureCrystalIssue.NotCompleted, TemperatureCrystal.Assess(plan, low with { EndStep = low.EndStep + 1 }).Issue);
        foreach (var bad in new[] { double.NaN, -1e-9 })
        {
            var badSe = low.Statistics.LatticeConstantA with { StandardError = bad };
            Assert.Equal(TemperatureCrystalIssue.NoStandardError, TemperatureCrystal.Assess(plan, low with { Statistics = low.Statistics with { LatticeConstantA = badSe } }).Issue);
        }
        var meanOnly = low.Displacements.UIsoA2 with { Status = EstimateStatus.MeanOnly };
        Assert.Equal(TemperatureCrystalIssue.NoStandardError, TemperatureCrystal.Assess(plan, low with { Displacements = low.Displacements with { UIsoA2 = meanOnly } }).Issue);
        // 261219Cl 追加 (I82-D D586): 同じ元素 (A) の面心同士を入れ替える (偶奇は合うが、3c の一意の軸を取り違える)
        var faceX = atoms.First(x => Parity(x, nc) is [0, 1, 1]);
        var faceY = atoms.First(x => Parity(x, nc) is [1, 0, 1]);
        var exchanged = atoms.Select(x => x.AtomId == faceX.AtomId ? x with { ReferenceFractional = faceY.ReferenceFractional }
            : x.AtomId == faceY.AtomId ? x with { ReferenceFractional = faceX.ReferenceFractional } : x).ToArray();
        Assert.Equal(TemperatureCrystalIssue.AtomMismatch, TemperatureCrystal.Assess(plan, low with { Displacements = low.Displacements with { Atoms = new AtomDisplacementTable(exchanged) } }).Issue);
    }

    [Fact]
    public void TheSourceIsTheLatestCompletedVersionOfTheSameRun()
    {
        var (_, low) = Run(LatticeKind.Fcc);
        var run = low.RunId;
        var v1 = low with { Version = 1 };
        //var v2 = low with { Version = 2, ThroughStep = low.ThroughStep + 20_000 }; // 261219Cl 変更前
        var v2 = low with { Version = 2, ThroughStep = low.ThroughStep + 20_000, EndStep = low.EndStep + 20_000 }; // 261219Cl 変更 (I82-D D585: 確定した版は ThroughStep = EndStep)
        var other = low with { RunId = Guid.NewGuid(), Version = 3 };
        var current = low with { Version = null, ThroughStep = low.ThroughStep + 30_000 };
        SessionSnapshot Snap(params IntervalResult[] completed) => new(run, 1, SessionState.Running, null, null, null, completed, current, []);
        Assert.Same(v2, TemperatureCrystalText.LatestCompleted(Snap(v1, v2, other), RunSegment.LowStatistics)); // 途中の結果・別の実験は採らない
        Assert.Null(TemperatureCrystalText.LatestCompleted(Snap(v1, v2), RunSegment.HighStatistics));
        Assert.Null(TemperatureCrystalText.LatestCompleted(Snap(other), RunSegment.LowStatistics));
    }
}
