using ReciPro.Atomistics.Model;

namespace ReciPro.Atomistics.Runs;

/// <summary>261219Cl 追加 (A4、設計書 §8.16・§8.18、codex2 I74・I81): 「T の結晶」を作れない理由</summary>
internal enum TemperatureCrystalIssue
{
    /// <summary>統計の区間でない (平衡化の区間)</summary>
    NotStatistics,
    /// <summary>確定した版でない (区間の途中の結果)</summary>
    NotCompleted,
    /// <summary>原子ごとの表が無い</summary>
    NoAtoms,
    /// <summary>ā か U_iso の SE がまだ出ていない (標本が足りない)</summary>
    NoStandardError,
    /// <summary>値が非有限・非正</summary>
    NonFinite,
    /// <summary>原子の表が計画の格子 (原子数・ID・席・元素) と合わない</summary>
    AtomMismatch,
    /// <summary>平均の位置が理想の席から大きく外れた原子がある</summary>
    AtomLeftSite,
}

/// <summary>261219Cl 追加 (A4): 席に置く 1 つの元素。U は Å² で、等方なら UIsoA2 だけ、L1₂ の 3c だけ異方 (一意の軸 x の U∥ = U11、U⊥ = U22 = U33。UIsoA2 = (U∥ + 2U⊥)/3)。
/// UIsoStandardErrorA2 は単元素の FCC だけ (全体の U_iso の SE をそのまま。多元素の席ごとの SE は推定しない。I81-D D574)。
/// UStaticA2 は固溶体の推定した静的なずれ (I81-D の式。熱振動の U に足すかは <see cref="TemperatureCrystal.IncludesStatic"/>。足した値が UIsoA2)</summary>
internal sealed record TemperatureCrystalAtom(string Symbol, double Occupancy, double UIsoA2, double? UIsoStandardErrorA2 = null, double? UStaticA2 = null,
    double? UParallelA2 = null, double? UPerpendicularA2 = null)
{
    /// <summary>261219Cl 追加: 異方 (L1₂ の 3c)</summary>
    public bool Anisotropic => UParallelA2 is not null;
}

/// <summary>261219Cl 追加 (A4): 1 つの席 (Wyckoff の記号・親セルの分率の位置・置く元素。固溶体の 4a は 2 元素を同じ位置に)</summary>
internal sealed record TemperatureCrystalSite(string Wyckoff, Vec3d Position, IReadOnlyList<TemperatureCrystalAtom> Atoms);

/// <summary>261219Cl 追加 (A4、設計書 §8.16・§8.18、codex2 I74-D D498〜D516・I74-P P391〜P410・I81-D D572〜D582、作者 12-19「SE が出れば作る・暫定と明記」):
/// MD の確定した統計の区間 1 つから作る「T の結晶」(平均構造 + ADP) の記述。Crystallography に依らない (ReciPro 側で Crystal に詰め替える)。
/// 空間群は FCC・固溶体が Fm-3m (225)、L1₂・B2 が Pm-3m (221)。格子定数は ā (熱力学の標本の平均)、U は原子ごとの UA2 (平均セル H̄ = nc·ā·I で Å²) を席・元素ごとに平均する。
/// 重心とセルの一様な伸縮を除いた変位で、量子の零点振動を含まない。席・元素ごとの統計の基準は確かめていない (全体の ā と U_iso の状態だけ。I81-D D575)</summary>
internal sealed record TemperatureCrystal(StandardHeatingPlan Plan, Guid RunId, RunSegment Segment, long BaseStep, long ThroughStep, long Version,
    Estimate LatticeConstantA, Estimate UIsoA2, Estimate TemperatureK, Estimate PressureEvPerA3, double RealizedFractionB,
    IReadOnlyList<TemperatureCrystalSite> Sites, bool IncludesStatic, double MaxShiftA, int MaxShiftAtomId, double NearestNeighborA)
{
    /// <summary>261219Cl 追加: 席の移動とみなす平均の変位 (最近接距離に対する比。保守的な教材用の値。I81-D の 3・4)</summary>
    public const double LeftSiteFraction = 0.25;

    /// <summary>261219Cl 追加: 空間群の番号 (国際表)</summary>
    public int SpaceGroupNumber => Plan.Lattice is LatticeKind.L12 or LatticeKind.B2 ? 221 : 225;

    /// <summary>261219Cl 追加: 空間群の記号</summary>
    public string SpaceGroupSymbol => SpaceGroupNumber == 221 ? "Pm-3m" : "Fm-3m";

    /// <summary>261219Cl 追加 (作者 12-19): ā か U_iso の統計の基準 (StabilityCriterionMet) をまだ満たしていない (作ってよいが、暫定と明記する)</summary>
    public bool Provisional => LatticeConstantA.Status != EstimateStatus.StabilityCriterionMet || UIsoA2.Status != EstimateStatus.StabilityCriterionMet;

    /// <summary>261219Cl 追加 (I74-D D507): 確認した結果の鍵 (確認の後に同じ版か確かめる)</summary>
    public (Guid RunId, RunSegment Segment, long BaseStep, long ThroughStep, long Version) Key => (RunId, Segment, BaseStep, ThroughStep, Version);

    /// <summary>261219Cl 追加: 低温の区間か</summary>
    public bool Low => Segment == RunSegment.LowStatistics;

    /// <summary>261219Cl 追加: 目標の温度 (K)</summary>
    public double TargetTemperatureK => Low ? Plan.LowTemperatureK : Plan.HighTemperatureK;

    /// <summary>261219Cl 追加: 格子定数 (nm。ReciPro の Crystal の単位)</summary>
    public double LatticeConstantNm => LatticeConstantA.Value!.Value / 10;

    /// <summary>261219Cl 追加: 格子定数の SE (nm。3 軸とも同じ ā の推定なので完全に相関する)</summary>
    public double LatticeConstantErrorNm => (LatticeConstantA.StandardError ?? 0) / 10;

    /// <summary>261219Cl 追加 (I74-D D498・D506、I81-D D572〜D576、作者 12-19): 確定した統計の区間の結果から作る。作れなければ Crystal = null と理由。
    /// includeStatic は固溶体だけが使う (熱振動の U に推定した静的なずれを足す。既定は熱振動だけ。I81-D D577)</summary>
    public static TemperatureCrystalAssessment Assess(StandardHeatingPlan plan, IntervalResult result, bool includeStatic = false)
    {
        ArgumentNullException.ThrowIfNull(plan);
        ArgumentNullException.ThrowIfNull(result);
        TemperatureCrystalAssessment Fail(TemperatureCrystalIssue issue, string text) => new(null, issue, text);
        if (result.Segment is not (RunSegment.LowStatistics or RunSegment.HighStatistics)) return Fail(TemperatureCrystalIssue.NotStatistics, "Only a statistics interval makes a crystal.");
        //if (result.Version is not { } version || version <= 0) return Fail(TemperatureCrystalIssue.NotCompleted, "The interval is not complete yet."); // 261219Cl 変更前
        if (result.Version is not { } version || version <= 0 || !result.IsComplete) return Fail(TemperatureCrystalIssue.NotCompleted, "The interval is not complete yet."); // 261219Cl 変更 (I82-D D585)
        if (result.Displacements is not { Atoms: { } atoms } d) return Fail(TemperatureCrystalIssue.NoAtoms, "The interval has no per-atom displacements.");
        var (la, u) = (result.Statistics.LatticeConstantA, d.UIsoA2);
        //if (la.StandardError is null || u.StandardError is null) // 261219Cl 変更前
        static bool HasError(Estimate e) => e.Status is EstimateStatus.Provisional or EstimateStatus.StabilityCriterionMet
            && e.StandardError is { } se && double.IsFinite(se) && se >= 0; // 261219Cl 変更 (I82-D D585: 状態と SE の有限・非負も)
        if (!HasError(la) || !HasError(u))
            return Fail(TemperatureCrystalIssue.NoStandardError, "The lattice constant and Uiso have no standard error yet (too few samples).");
        if (la.Value is not { } aBar || !(double.IsFinite(aBar) && aBar > 0) || u.Value is not { } uIso || !(double.IsFinite(uIso) && uIso > 0))
            return Fail(TemperatureCrystalIssue.NonFinite, "The lattice constant or Uiso is not a positive finite number.");

        var nc = plan.CellsPerEdge;
        var n = plan.AtomCount;
        //var species = plan.Build().Species; // 261219Cl 変更前
        var (built, species) = plan.Build(); // 261219Cl 変更 (I82-D D586: ID ごとの基準の格子点も照合する)
        if (atoms.Count != n) return Fail(TemperatureCrystalIssue.AtomMismatch, $"The interval has {atoms.Count} atoms; the plan has {n}.");
        var kind = plan.Lattice;
        // 原子 → 席 (I81-D D573): 2·nc·(歩 0 の超格子の分率) を整数に丸め、残差と偶奇で決める。席の番号は 0 = 角の席 (4a・1a)、1 = 3c (L1₂ の A)、2 = 1b (B2 の B)
        var site = new int[n];
        var axis = new int[n]; // 3c の一意の軸 (0 = x, 1 = y, 2 = z)
        var seen = new bool[n];
        foreach (var atom in atoms)
        {
            var id = atom.AtomId;
            if ((uint)id >= (uint)n || seen[id]) return Fail(TemperatureCrystalIssue.AtomMismatch, $"Atom ID {id} is out of range or repeated.");
            seen[id] = true;
            var p = 2 * nc * atom.ReferenceFractional;
            var k = new[] { p.X, p.Y, p.Z };
            var q = built.PositionsA[id]; // 261219Cl 追加 (I82-D D586)
            var own = new[] { q.X, q.Y, q.Z };
            var odd = new bool[3];
            for (var c = 0; c < 3; c++)
            {
                var r = Math.Round(k[c]);
                if (!(Math.Abs(k[c] - r) < 1e-6)) return Fail(TemperatureCrystalIssue.AtomMismatch, $"Atom {id} does not start on a lattice site.");
                odd[c] = Math.Abs(r % 2) == 1;
                var expectedIndex = Math.Round(2 * own[c] / plan.LatticeConstantA); // 261219Cl 追加 (I82-D D586): 同じ元素の別の格子点との取り違え (L1_2 の面心同士など) を拒む
                if (((r - expectedIndex) % (2 * nc) + 2 * nc) % (2 * nc) != 0) return Fail(TemperatureCrystalIssue.AtomMismatch, $"Atom {id} does not start on its own lattice site.");
            }
            var oddCount = odd.Count(o => o);
            var expected = species[id];
            switch (kind)
            {
                case LatticeKind.B2:
                    if (oddCount is not (0 or 3)) return Fail(TemperatureCrystalIssue.AtomMismatch, $"Atom {id} is not on a B2 site.");
                    site[id] = oddCount == 0 ? 0 : 2;
                    if (expected != (oddCount == 0 ? 0 : 1)) return Fail(TemperatureCrystalIssue.AtomMismatch, $"Atom {id} has the wrong element for its B2 site.");
                    break;
                default:
                    if (oddCount is not (0 or 2)) return Fail(TemperatureCrystalIssue.AtomMismatch, $"Atom {id} is not on an FCC site.");
                    if (kind == LatticeKind.L12)
                    {
                        site[id] = oddCount == 0 ? 0 : 1;
                        axis[id] = Array.IndexOf(odd, false);
                        if (expected != (oddCount == 0 ? 1 : 0)) return Fail(TemperatureCrystalIssue.AtomMismatch, $"Atom {id} has the wrong element for its L1_2 site.");
                    }
                    break;
            }
        }

        // 平均の変位の中心 μ̄ (全原子の算術平均。I81-D の 2) と、席の移動の検査 (最近接距離の 0.25 倍。I81-D の 3・4)
        var scale = nc * aBar; // 超格子の分率 → Å
        var mean = default(Vec3d);
        foreach (var atom in atoms) mean += atom.MeanDisplacementFractional;
        mean /= n;
        var nearest = kind == LatticeKind.B2 ? Math.Sqrt(3) * aBar / 2 : aBar / Math.Sqrt(2);
        //var (maxShift, maxId) = (0.0, -1); // 261219Cl 変更前
        var (maxShift, maxId) = (0.0, 0); // 261219Cl 変更 (I82-D D592: ずれが全部 0 でも atom 0 と書かない)
        foreach (var atom in atoms)
        {
            var shift = scale * (atom.MeanDisplacementFractional - mean).Length;
            if (!double.IsFinite(shift) || !atom.UA2.IsFinite) return Fail(TemperatureCrystalIssue.NonFinite, $"Atom {atom.AtomId} has a non-finite displacement.");
            if (shift > maxShift) (maxShift, maxId) = (shift, atom.AtomId);
        }
        if (maxShift > LeftSiteFraction * nearest)
            return Fail(TemperatureCrystalIssue.AtomLeftSite, string.Format(System.Globalization.CultureInfo.InvariantCulture,
                "The mean position of atom {0} is {1:F3} Å from its ideal site (more than {2} × the nearest-neighbour distance {3:F3} Å); the run is too far from a crystal on ideal sites.",
                maxId + 1, maxShift, LeftSiteFraction, nearest));

        // 席・元素ごとの平均 (等方 = tr U/3、3c = 一意の軸の U∥ と残り 2 つの平均 U⊥。非対角は捨てる)
        var groups = new Dictionary<(int Site, int Species), (int Count, double Iso, double Par, double Perp, double Static)>();
        foreach (var atom in atoms)
        {
            var id = atom.AtomId;
            var key = (site[id], species[id]);
            groups.TryGetValue(key, out var g);
            var t = atom.UA2;
            var diag = new[] { t.XX, t.YY, t.ZZ };
            var par = diag[axis[id]];
            var perp = (t.Trace - par) / 2;
            var s = scale * scale * (atom.MeanDisplacementFractional - mean).LengthSquared / 3;
            groups[key] = (g.Count + 1, g.Iso + t.Trace / 3, g.Par + par, g.Perp + perp, g.Static + s);
        }
        var symbolA = plan.Model.SpeciesAt(0).Symbol;
        var symbolB = plan.Model.Count > 1 ? plan.Model.SpeciesAt(1).Symbol : symbolA;
        var countB = species.Count(s => s == 1);
        var realized = (double)countB / n;
        var withStatic = includeStatic && kind == LatticeKind.SolidSolution;
        TemperatureCrystalAtom Iso(int s, int e, double occupancy)
        {
            var g = groups[(s, e)];
            var thermal = g.Iso / g.Count;
            double? stat = kind == LatticeKind.SolidSolution ? g.Static / g.Count : null;
            return new(e == 0 ? symbolA : symbolB, occupancy, withStatic ? thermal + stat!.Value : thermal,
                kind == LatticeKind.Fcc ? u.StandardError : null, stat);
        }
        IReadOnlyList<TemperatureCrystalSite> sites = kind switch
        {
            LatticeKind.Fcc => [new("4a", default, [Iso(0, 0, 1)])],
            LatticeKind.SolidSolution => [new("4a", default, [Iso(0, 0, 1 - realized), Iso(0, 1, realized)])],
            LatticeKind.L12 => [new("1a", default, [Iso(0, 1, 1)]), new("3c", new Vec3d(0, 0.5, 0.5), [Aniso()])],
            _ => [new("1a", default, [Iso(0, 0, 1)]), new("1b", new Vec3d(0.5, 0.5, 0.5), [Iso(2, 1, 1)])],
        };
        TemperatureCrystalAtom Aniso()
        {
            var g = groups[(1, 0)];
            var (par, perp) = (g.Par / g.Count, g.Perp / g.Count);
            return new(symbolA, 1, (par + 2 * perp) / 3, null, null, par, perp);
        }
        var crystal = new TemperatureCrystal(plan, result.RunId, result.Segment, result.BaseStep, result.ThroughStep, version, la, u,
            result.Statistics.TemperatureK, result.Statistics.PressureEvPerA3, realized, sites, withStatic, maxShift, maxId, nearest);
        return new(crystal, null, "");
    }
}

/// <summary>261219Cl 追加 (A4、I74-D D505): 作れるかの判定。作れれば Crystal、作れなければ理由 (作れないのは正常な状態で、例外にしない)</summary>
internal sealed record TemperatureCrystalAssessment(TemperatureCrystal? Crystal, TemperatureCrystalIssue? Issue, string Reason);
