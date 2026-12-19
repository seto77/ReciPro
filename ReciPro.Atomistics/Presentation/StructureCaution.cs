using System.Globalization;
using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Runs;

namespace ReciPro.Atomistics.Presentation;

/// <summary>261219Cl 追加 (R1、codex2 I90-D D661・D662、作者の回答 12-19「結果に応じて注意」): 統計の区間で振動や平均位置のずれが大きいときの注意。
/// Lindemann 比 √(3U_iso)/d_nn > 0.2 か、平均位置の原子間のばらつき MeanPositionRmsA/d_nn > 0.25 なら注意する (溶けたとは断定しない)。
/// d_nn は最近接の距離 (FCC・固溶体・L1₂ は a/√2、B2 は a√3/2)。内蔵の 190 条件の総当たりで、崩れた組はこの 2 つで拾えた (R1、設計書 §8.21)。実行は止めない</summary>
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
        return (lindemann, shift);
    }

    /// <summary>261219Cl 追加: 注意の文 (無ければ null)。区間の名前 (例 "High T v3") を頭に付ける</summary>
    public static string? Text(LatticeKind lattice, IntervalResult result, string name)
    {
        if (result.Displacements is not { } d) return null;
        var (lindemann, shift) = Ratios(lattice, d.LatticeConstantA ?? result.Statistics.LatticeConstantA.Value, d.UIsoA2.Value, d.MeanPositionRmsA);
        var reasons = new List<string>();
        if (lindemann > LindemannLimit) reasons.Add(string.Create(CultureInfo.InvariantCulture, $"Lindemann ratio {lindemann:F2} > {LindemannLimit:F2}"));
        if (shift > ShiftLimit) reasons.Add(string.Create(CultureInfo.InvariantCulture, $"mean-position RMS {shift:F2} d_nn > {ShiftLimit:F2} d_nn"));
        if (reasons.Count == 0) return null;
        return $"Caution ({name}): large atomic displacements or site shifts ({string.Join(", ", reasons)}). The original crystal structure may have changed; interpret the displacement parameters with caution.";
    }
}
