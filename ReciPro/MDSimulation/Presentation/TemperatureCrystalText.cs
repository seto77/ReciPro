#nullable enable
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Linq;
using Crystallography.MD.Execution;
using Crystallography.MD.Model;
using Crystallography.MD.Runs;

namespace ReciPro.MDSimulation.Presentation;

/// <summary>261219Cl 追加 (A4、設計書 §8.18、codex2 I74-D D506・D511・D512・I74-P P404・P405・I81-D D574〜D577): 「T の結晶」の作成元の区間の選び方と、名前・Note・確認の文
/// (WinForms・Crystallography に依らない。Crystal への詰め替えは ReciPro 側)</summary>
internal static class TemperatureCrystalText
{
    static readonly CultureInfo Culture = CultureInfo.InvariantCulture;
    const double MPa = PhysicalConstants.EvPerA3ToGPa * 1000;

    /// <summary>261219Cl 追加 (I74-D D506): その区間の種類の、確定した最新の版 (同じ実験・版あり)。途中の結果 (Current) は使わず、最新版が作れなくても古い版へ戻らない</summary>
    public static IntervalResult? LatestCompleted(SessionSnapshot snapshot, RunSegment segment)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        return snapshot.CompletedResults.LastOrDefault(r => r.Segment == segment && r.RunId == snapshot.RunId && r.Version > 0);
    }

    /// <summary>261219Cl 追加: 組成の式 (Ar・Cu3Au・NiAl・Ar0.7Kr0.3。固溶体は実際の原子数の比。I81-D D572)</summary>
    public static string Formula(TemperatureCrystal c)
    {
        var m = c.Plan.Model;
        var a = m.SpeciesAt(0).Symbol;
        return c.Plan.Lattice switch
        {
            LatticeKind.SolidSolution => string.Format(Culture, "{0}{1:0.###}{2}{3:0.###}", a, 1 - c.RealizedFractionB, m.SpeciesAt(1).Symbol, c.RealizedFractionB),
            LatticeKind.L12 => a + "3" + m.SpeciesAt(1).Symbol,
            LatticeKind.B2 => a + m.SpeciesAt(1).Symbol,
            _ => a,
        };
    }

    static string Structure(TemperatureCrystal c) => c.Plan.Lattice switch
    {
        LatticeKind.SolidSolution => "FCC s.s.",
        LatticeKind.L12 => "L1_2",
        LatticeKind.B2 => "B2",
        _ => "FCC",
    };

    static string Status(Estimate e) => e.Status == EstimateStatus.StabilityCriterionMet ? "stable" : "provisional";

    /// <summary>261219Cl 追加 (I74-D D511): 一覧の名前 (例: Cu3Au (LJ-MD L1_2, 1425 K, low v3, provisional))。目標の温度。暫定・静的なずれを含むなら名前にも残す (I81-D D577)</summary>
    public static string Name(TemperatureCrystal c) => string.Format(Culture, "{0} (LJ-MD {1}, {2:0} K, {3} v{4}{5}{6})", Formula(c), Structure(c), c.TargetTemperatureK,
        c.Low ? "low" : "high", c.Version, c.IncludesStatic ? ", +static" : "", c.Provisional ? ", provisional" : "");

    /// <summary>261219Cl 追加: 席ごとの U の行 (確認の箱と Note)</summary>
    static IEnumerable<string> SiteLines(TemperatureCrystal c)
    {
        foreach (var s in c.Sites)
            foreach (var a in s.Atoms)
            {
                var occupancy = a.Occupancy < 1 ? string.Format(Culture, " (occupancy {0:0.#####})", a.Occupancy) : "";
                if (a.Anisotropic)
                    yield return string.Format(Culture, "  {0} {1}{2}: U11 = {3:F5} Å² (along the unique axis x), U22 = U33 = {4:F5} Å²", s.Wyckoff, a.Symbol, occupancy, a.UParallelA2, a.UPerpendicularA2);
                else if (a.UStaticA2 is { } st)
                    yield return string.Format(Culture, "  {0} {1}{2}: U = {3:F5} Å² ({4}; thermal {5:F5} + estimated static {6:F5})", s.Wyckoff, a.Symbol, occupancy, a.UIsoA2,
                        c.IncludesStatic ? "thermal + static" : "thermal only", c.IncludesStatic ? a.UIsoA2 - st : a.UIsoA2, st);
                else if (a.UIsoStandardErrorA2 is { } se)
                    yield return string.Format(Culture, "  {0} {1}{2}: U = {3:F5} ± {4:F5} Å²", s.Wyckoff, a.Symbol, occupancy, a.UIsoA2, se);
                else
                    yield return string.Format(Culture, "  {0} {1}{2}: U = {3:F5} Å²", s.Wyckoff, a.Symbol, occupancy, a.UIsoA2);
            }
    }

    /// <summary>261219Cl 追加 (I74-D D512・I74-P P405): 回折に渡すときの注意 (確認の箱と Note)</summary>
    public const string DiffractionNote = "This crystal is the mean structure with the atomic displacement parameters from a classical Lennard-Jones simulation. "
        + "It contains no MD snapshots or displacement correlations. Diffraction simulations may use the displacement parameters in their own thermal diffuse scattering and absorption models.";

    /// <summary>261219Cl 追加 (作者 12-19): 暫定の注意</summary>
    //public const string ProvisionalNote = "Provisional: the lattice constant or Uiso has not met the statistical stability criterion; their standard errors may be underestimated. Extend the interval for a stable value."; // 261219Cl 変更前
    public const string ProvisionalNote = "Provisional: the lattice constant or Uiso has not met the statistical stability criterion; their standard errors may be underestimated. A longer interval may improve them."; // 261219Cl 変更 (I82-D D588: 加熱の後は低温を延長できない)

    /// <summary>261219Cl 追加 (I82-D D590): 静的なずれを足したときの注意</summary>
    public const string StaticNote = "The U values include an estimated static displacement (random-alloy relaxation); diffraction simulations may treat it as thermal motion in their diffuse scattering and absorption models.";

    /// <summary>261219Cl 追加: 確認の箱の要約 (値と状態・席ごとの U・測った T と P・診断・注意)</summary>
    public static string Summary(TemperatureCrystal c)
    {
        var b = new StringBuilder();
        void Line(string format, params object?[] args) => b.AppendLine(string.Format(Culture, format, args));
        Line("{0}", Name(c));
        Line("Space group {0} ({1}), a = {2:F5} ± {3:F5} Å ({4})", c.SpaceGroupSymbol, c.SpaceGroupNumber, c.LatticeConstantA.Value, c.LatticeConstantA.StandardError, Status(c.LatticeConstantA));
        Line("Overall Uiso = {0:F5} ± {1:F5} Å² ({2})", c.UIsoA2.Value, c.UIsoA2.StandardError, Status(c.UIsoA2));
        foreach (var line in SiteLines(c)) b.AppendLine(line);
        Line("{0} interval v{1}, steps {2:N0}–{3:N0}; T = {4:F2} K (target {5:F2} K), P = {6} MPa",
            c.Low ? "Low-temperature" : "High-temperature", c.Version, c.BaseStep + 1, c.ThroughStep, c.TemperatureK.Value, c.TargetTemperatureK,
            c.PressureEvPerA3.Value is { } p ? (p * MPa).ToString("F2", Culture) : "missing");
        Line("Largest mean shift from an ideal site: {0:F4} Å (atom {1}; limit {2:F3} Å)", c.MaxShiftA, c.MaxShiftAtomId + 1, TemperatureCrystal.LeftSiteFraction * c.NearestNeighborA);
        if (c.Plan.Model.Count > 1) b.AppendLine("Site and element values have no standard error; only the overall a and Uiso are checked against the statistical criterion.");
        if (c.Provisional) b.AppendLine(ProvisionalNote);
        if (c.IncludesStatic) b.AppendLine(StaticNote); // 261219Cl 追加 (I82-D D590)
        b.Append(DiffractionNote);
        return b.ToString();
    }

    /// <summary>261219Cl 追加 (I74-D D511・I74-P P404): 結晶の Note (出典・模型・条件・値と状態・診断・注意)。圧力が欠測なら欠測と書く</summary>
    public static string Note(TemperatureCrystal c)
    {
        var plan = c.Plan;
        var b = new StringBuilder();
        void Line(string format, params object?[] args) => b.AppendLine(string.Format(Culture, format, args));
        b.AppendLine("Model crystal from ReciPro MD Sandbox (classical Lennard-Jones 12-6 MD); not a measured structure.");
        for (var k = 0; k < plan.Model.Count; k++)
        {
            var s = plan.Model.SpeciesAt(k);
            Line("{0}: sigma = {1:G6} Å, epsilon/k = {2:G6} K, mass = {3:G6} u", s.Symbol, s.Scale.SigmaA, s.Scale.TemperatureK, s.Scale.MassU);
        }
        //if (plan.Model.Count > 1) // 261219Cl 変更前
        //    Line("Unlike pair: {0}", plan.Model.SigmaABOverrideA is { } sAB ? string.Format(Culture, "sigma_AB = {0:G6} Å (set), epsilon_AB by the Lorentz-Berthelot rule", sAB) : "Lorentz-Berthelot rule");
        if (plan.Model.Count > 1) // 261219Cl 変更 (I82-D D593: σ_AB・ε_AB の上書きをどちらも記録)
            Line("Unlike pair: sigma_AB {0}, epsilon_AB {1}",
                plan.Model.SigmaABOverrideA is { } sAB ? string.Format(Culture, "= {0:G6} Å (set)", sAB) : "by the Lorentz-Berthelot rule",
                plan.Model.EpsilonABOverrideEv is { } eAB ? string.Format(Culture, "= {0:G6} eV (set)", eAB) : "by the Lorentz-Berthelot rule");
        Line("Pair cutoff {0} sigma_ij, truncated and shifted, no tail correction. Isotropic NPT (stochastic cell rescaling), {1} atoms ({2} × {2} × {2} cells), seed {3}, time step {4:F3} fs.",
            plan.CutoffInSigma, plan.AtomCount, plan.CellsPerEdge, plan.Seed, plan.TimeStepFs);
        Line("Structure {0}{1}.", SandboxSaveText.LatticeName(plan), plan.Lattice == LatticeKind.SolidSolution
            ? string.Format(Culture, " (requested x_B = {0:0.#####}, realized {1:0.#####})", plan.FractionB, c.RealizedFractionB) : "");
        Line("Run {0}, {1} statistics v{2}, steps {3:N0}–{4:N0}.", c.RunId, c.Low ? "low-temperature" : "high-temperature", c.Version, c.BaseStep + 1, c.ThroughStep);
        Line("T = {0:F3} ± {1:F3} K (target {2:F2} K, {3:0.##} epsilon_A/k); P = {4}.", c.TemperatureK.Value, c.TemperatureK.StandardError, c.TargetTemperatureK,
            c.Low ? plan.LowTemperature : plan.HighTemperature,
            c.PressureEvPerA3.Value is { } p ? string.Format(Culture, "{0:F3} ± {1:F3} MPa (target {2:F3} MPa)", p * MPa, c.PressureEvPerA3.StandardError is { } pe ? (pe * MPa).ToString("F3", Culture) : "(no SE)", plan.PressureEvPerA3 * MPa) : "missing"); // 261219Cl 変更 (I82-D D588: SE が無いとき ± NaN を出さない)
        //Line("a = {0:F6} ± {1:F6} Å ({2}; 1 SE by block jackknife, {3} blocks of {4} steps; the three axes share one estimate).", // 261219Cl 変更前
        //    c.LatticeConstantA.Value, c.LatticeConstantA.StandardError, Status(c.LatticeConstantA), c.LatticeConstantA.BlockCount, c.LatticeConstantA.BlockLengthSteps);
        //Line("Overall Uiso = {0:F6} ± {1:F6} Å² ({2}; 1 SE by block jackknife).", c.UIsoA2.Value, c.UIsoA2.StandardError, Status(c.UIsoA2));
        // 261219Cl 変更 (I82-D D589): SE のブロックが届く歩 (平均の区間の終わりより手前になり得る) も書く
        Line("a = {0:F6} ± {1:F6} Å ({2}; 1 SE by block jackknife, {3} blocks of {4} steps through step {5:N0}; the three axes share one estimate).",
            c.LatticeConstantA.Value, c.LatticeConstantA.StandardError, Status(c.LatticeConstantA), c.LatticeConstantA.BlockCount, c.LatticeConstantA.BlockLengthSteps, c.LatticeConstantA.SeThroughStep);
        Line("Overall Uiso = {0:F6} ± {1:F6} Å² ({2}; 1 SE by block jackknife, {3} blocks of {4} steps through step {5:N0}).",
            c.UIsoA2.Value, c.UIsoA2.StandardError, Status(c.UIsoA2), c.UIsoA2.BlockCount, c.UIsoA2.BlockLengthSteps, c.UIsoA2.SeThroughStep);
        foreach (var line in SiteLines(c)) b.AppendLine(line.TrimStart());
        b.AppendLine("Displacements exclude the centre-of-mass motion and the uniform cell change; ADPs use the mean cell; no quantum zero-point motion.");
        if (plan.Model.Count > 1) b.AppendLine("Site and element values have no standard error; only the overall a and Uiso are checked against the statistical criterion.");
        Line("Largest mean shift from an ideal site {0:F4} Å (atom {1}).", c.MaxShiftA, c.MaxShiftAtomId + 1);
        if (c.Provisional) b.AppendLine(ProvisionalNote);
        if (c.IncludesStatic) b.AppendLine(StaticNote); // 261219Cl 追加 (I82-D D590)
        b.Append(DiffractionNote);
        return b.ToString();
    }
}
