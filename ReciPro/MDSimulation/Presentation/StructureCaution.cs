#nullable enable
using System.Collections.Generic;
using System.Globalization;
using Crystallography.MD.Model;
using Crystallography.MD.Runs;

namespace ReciPro.MDSimulation.Presentation;

/// <summary>261219Cl 追加 (R1、codex2 I90-D D661・D662、作者の回答 12-19「結果に応じて注意」): 統計の区間で振動や平均位置のずれが大きいときの注意。
/// Lindemann 比 √(3U_iso)/d_nn > 0.2 か、平均位置の原子間のばらつき MeanPositionRmsA/d_nn > 0.25 なら注意する (溶けたとは断定しない)。
/// d_nn は最近接の距離 (FCC・固溶体・L1₂ は a/√2、B2 は a√3/2)。内蔵の 190 条件の総当たりでは、完走した 182 条件のうち 90 条件に注意が出て、92 条件は両方の閾値の内だった (構造の維持を独立に判定したわけではない。R1、設計書 §8.21、I91-D D671)。実行は止めない</summary>
internal static class StructureCaution
{
    /// <summary>261219Cl 追加: 注意する Lindemann 比の下限 (これより大きければ注意)</summary>
    public const double LindemannLimit = 0.2;

    /// <summary>261219Cl 追加: 注意する平均位置のばらつき (d_nn の割合) の下限</summary>
    public const double ShiftLimit = 0.25;

    /// <summary>261219Cl 追加: 最近接の距離 (Å)</summary>
    public static double NearestNeighborDistance(LatticeKind lattice, double latticeConstantA) => lattice == LatticeKind.B2 ? latticeConstantA * Math.Sqrt(3) / 2 : latticeConstantA / Math.Sqrt(2);

    /// <summary>261219Cl 追加: Lindemann 比と平均位置のばらつき (d_nn の割合)。値が無い・有限でない・a が正でなければ null</summary>
    public static (double? Lindemann, double? Shift) Ratios(LatticeKind lattice, double? latticeConstantA, double? uIsoA2, double? meanPositionRmsA)
    {
        if (latticeConstantA is not { } a || !double.IsFinite(a) || a <= 0) return (null, null);
        var d = NearestNeighborDistance(lattice, a);
        double? lindemann = uIsoA2 is { } u && double.IsFinite(u) && u >= 0 ? Math.Sqrt(3 * u) / d : null;
        double? shift = meanPositionRmsA is { } m && double.IsFinite(m) && m >= 0 ? m / d : null;
        // 有限の入力でもあふれれば比は出さない (I91-D D670)
        return (lindemann is { } l && double.IsFinite(l) ? l : null, shift is { } s && double.IsFinite(s) ? s : null);
    }

    /// <summary>261219Cl 追加: 注意の文 (無ければ null)。区間の名前 (例 "High T v3") を頭に付ける</summary>
    public static string? Text(LatticeKind lattice, IntervalResult result, string name)
    {
        if (result.Displacements is not { } d) return null;
        var (lindemann, shift) = Ratios(lattice, d.LatticeConstantA ?? result.Statistics.LatticeConstantA.Value, d.UIsoA2.Value, d.MeanPositionRmsA);
        var reasons = new List<string>();
        // 閾値は文で書き、値は丸めて閾値と同じに見えるときは添えない (0.201 で「0.20 > 0.20」と出さない。I91-D D668)
        static string Value(double x, double limit) => x.ToString("F2", CultureInfo.InvariantCulture) is var t && t != limit.ToString("F2", CultureInfo.InvariantCulture) ? $" ({t})" : "";
        if (lindemann is { } l && l > LindemannLimit) reasons.Add($"Lindemann ratio above 0.2{Value(l, LindemannLimit)}");
        if (shift is { } s && s > ShiftLimit) reasons.Add($"mean-position RMS above 0.25 d_nn{Value(s, ShiftLimit)}");
        if (reasons.Count == 0) return null;
        return $"Caution ({name}): large atomic displacements or site shifts ({string.Join(", ", reasons)}). The original crystal structure may have changed; interpret the displacement parameters with caution.";
    }
}
