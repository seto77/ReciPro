#nullable enable
using System.Globalization;
using System.Text.RegularExpressions;
using Crystallography.MD.Dynamics;
using Crystallography.MD.Execution;
using Crystallography.MD.Forces;

namespace ReciPro.MDSimulation.Presentation;

/// <summary>261219Cl 追加 (作者の目視 12-19 の指摘 4): 実行が止まった理由を状態の欄の文にする (記録の型 StepFailure をそのまま出さない)。
/// 原子の番号は書き出したファイル・3D の選択と同じ 1 始まり (内部の添字 + 1)。symbolOf (内部の添字 → 元素の記号) があれば対の元素を添える。
/// 接近・重なり・1 歩の移動の超過は記録の値から文を作り、ほかの数値の失敗は記録の文 (Message) を使う</summary>
internal static class FailureText
{
    static readonly CultureInfo Culture = CultureInfo.InvariantCulture;

    /// <summary>261219Cl 追加: 止まった理由の文 (末尾に「続けられない、Reset で新しく始める」)</summary>
    public static string Text(SessionFailure failure, Func<int, string>? symbolOf = null)
    {
        ArgumentNullException.ThrowIfNull(failure);
        var reason = failure.StepFailure is { } s ? Step(s, symbolOf) : failure.Kind switch
        {
            SessionFailureKind.Initialization => "Stopped: the run could not be initialized",
            SessionFailureKind.IntegrationException => "Stopped: an error occurred while advancing the simulation",
            SessionFailureKind.Observer => "Stopped: an error occurred while recording the observations",
            _ => "Stopped: an error occurred while building the results",
        } + (failure.Exception?.Message is { Length: > 0 } m ? " (" + m.TrimEnd('.') + ")." : ".");
        return reason + " The run cannot continue; press Reset to start a new run.";
    }

    static string Step(StepFailure s, Func<int, string>? symbolOf)
    {
        string Id(int i) => i < 0 ? "?" : (i + 1).ToString(Culture);
        var pair = symbolOf is null || s.Atom < 0 || s.OtherAtom < 0 ? "" : $" ({symbolOf(s.Atom)}–{symbolOf(s.OtherAtom)})";
        var finite = double.IsFinite(s.Value) && s.Value >= 0;
        var what = (s.Kind, s.ForceKind) switch
        {
            // 力場の接近・重なりの Value は r² (Å²)
            (StepFailureKind.ForceEvaluation, ForceFailureKind.CloseApproach) when finite
                => string.Format(Culture, "atoms {0} and {1}{2} came closer than the stop distance (r = {3:F2} Å)", Id(s.Atom), Id(s.OtherAtom), pair, Math.Sqrt(s.Value)),
            (StepFailureKind.ForceEvaluation, ForceFailureKind.Overlap) when finite
                => string.Format(Culture, "atoms {0} and {1}{2} overlapped (r = {3:F2} Å)", Id(s.Atom), Id(s.OtherAtom), pair, Math.Sqrt(s.Value)),
            // 1 歩の移動の超過の Value は移動 (Å)
            (StepFailureKind.ExcessiveDrift, _) when finite
                => string.Format(Culture, "atom {0} moved {1:F2} Å in one step, more than allowed", Id(s.Atom), s.Value),
            // 261219Cl 変更 (I92-D D677): ほかの失敗は記録の文。文の中の内部の添字 (atom i・atoms i and j) も 1 始まりに
            _ => Regex.Replace(s.Message.TrimEnd('.'), @"\b([Aa]toms?) (\d+)(?: and (\d+))?", m => m.Groups[1].Value + " " + (long.Parse(m.Groups[2].Value, Culture) + 1).ToString(Culture)
                + (m.Groups[3].Success ? " and " + (long.Parse(m.Groups[3].Value, Culture) + 1).ToString(Culture) : "")),
        };
        return string.Format(Culture, "Stopped at step {0:N0}: {1}.", s.AttemptedStep, what);
    }
}
