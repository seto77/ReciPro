#nullable enable
using System.Collections.Generic;
using System.Linq;
using Crystallography.MD.Execution;
using Crystallography.MD.Runs;

namespace ReciPro.MDSimulation.Presentation;

/// <summary>261218Cl 追加 (D364、codex2 I57-D D364・D366・I65-D D440): Sandbox に出す統計の区間の版と、低温の参照線の可否 (WinForms に依らない純粋な判定)</summary>
internal static class SandboxIntervals
{
    /// <summary>261218Cl 追加 (FormMDSimulation.LatestIntervals から移した。V1b、D344・P307): 統計の区間ごとに 1 つ
    /// (確定した最新版か、同じ区間のより先まで観測した途中の結果)。区間の順</summary>
    public static List<IntervalResult> Latest(SessionSnapshot s)
    {
        ArgumentNullException.ThrowIfNull(s);
        var map = new Dictionary<(RunSegment, long), IntervalResult>();
        foreach (var r in s.CompletedResults)
            if (r.Segment is RunSegment.LowStatistics or RunSegment.HighStatistics) map[(r.Segment, r.BaseStep)] = r; // 後の版が上書き
        if (s.Current is { Segment: RunSegment.LowStatistics or RunSegment.HighStatistics } c
            && (!map.TryGetValue((c.Segment, c.BaseStep), out var v) || c.ThroughStep > v.ThroughStep))
            map[(c.Segment, c.BaseStep)] = c;
        return [.. map.Values.OrderBy(r => r.BaseStep)];
    }

    /// <summary>261218Cl 追加 (P309): グラフに重ねる区間 (グラフの範囲 = TimelineThroughStep までに収まるものだけ)</summary>
    public static List<IntervalResult> OnGraph(SessionSnapshot s) => [.. Latest(s).Where(r => r.ThroughStep <= (s.TimelineThroughStep ?? 0))];

    /// <summary>261218Cl 追加: 最後に確定した低温の版 (緑の枠・ひずみの基準。途中の結果は使わない)</summary>
    public static IntervalResult? LastCompletedLow(SessionSnapshot s) => s.CompletedResults.LastOrDefault(r => r.Segment == RunSegment.LowStatistics);

    /// <summary>261218Cl 追加 (I57-D D366・I57-P P315): グラフに緑の線を引けるか。確定した最新の低温の版がグラフの範囲に収まるときだけ
    /// (転記の失敗で標本が欠けたグラフに先の標本の平均を重ねない。古い版へは戻らない)。3D の緑の枠はこの条件に依らない</summary>
    public static bool LowLineOnGraph(SessionSnapshot s) => LastCompletedLow(s) is { } low && low.ThroughStep <= (s.TimelineThroughStep ?? 0);
}
