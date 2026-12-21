#nullable enable
using System.Collections.Generic;
using System.Linq;
using Crystallography.MD.Execution;
using Crystallography.MD.Export;
using Crystallography.MD.Model;
using Crystallography.MD.Runs;

namespace ReciPro.MDSimulation.Presentation;

/// <summary>261219Cl 追加 (A3a、codex2 I85-D D611・D618・D620): 散漫の窓に渡す区間 (名前・版・計画・固定した配置の組・目標の温度)</summary>
internal sealed record DiffuseSource(RunSegment Segment, long Version, string Label, StandardHeatingPlan Plan, DiffuseSample Sample, double TargetK);

/// <summary>261219Cl 追加 (A3a、codex2 I85-D D611・D618・D620): 散漫の窓の区間の選び方 (WinForms に依らない)。低温・高温の統計の区間それぞれで、確定した最新の版を先に選び、
/// その版の終わりまで配置が届かなければ (保存の転記の上限を越える・窓が届かない・配置が少なすぎる) 理由を残して使わない (古い版へ戻らない)。
/// 実験と、それを保存したファイルで同じ判定になる。実験の Snapshot は呼ぶ側で 1 回だけ読む</summary>
internal static class DiffuseSources
{
    static readonly RunSegment[] Segments = [RunSegment.LowStatistics, RunSegment.HighStatistics];

    /// <summary>261219Cl 追加: 実験 (Snapshot 1 枚から。結果は同じ RunId の確定した版だけ)</summary>
    public static (IReadOnlyList<DiffuseSource> Sources, IReadOnlyList<string> Reasons) FromExperiment(SessionSnapshot snapshot, StandardHeatingPlan plan)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        ArgumentNullException.ThrowIfNull(plan);
        var (sources, reasons) = (new List<DiffuseSource>(), new List<string>());
        foreach (var segment in Segments)
            if (TemperatureCrystalText.LatestCompleted(snapshot, segment) is { } r)
                Add(sources, reasons, plan, segment, r.Version!.Value, r.BaseStep, r.ThroughStep, false, snapshot.Configurations ?? []);
        return (sources.AsReadOnly(), reasons.AsReadOnly());
    }

    /// <summary>261219Cl 追加: 保存したファイル (マニフェストの結果の要約から。転記の上限より先の版は使えない)</summary>
    public static (IReadOnlyList<DiffuseSource> Sources, IReadOnlyList<string> Reasons) FromFile(SavedRun run)
    {
        ArgumentNullException.ThrowIfNull(run);
        var (sources, reasons) = (new List<DiffuseSource>(), new List<string>());
        foreach (var segment in Segments)
            if (run.Manifest.Results?.Where(x => x.Segment == segment && x.Complete && x.Version is not null).MaxBy(x => x.Version) is { } r)
                Add(sources, reasons, run.Plan, segment, r.Version!.Value, r.BaseStep, r.ThroughStep, r.BeyondCapture, run.Views);
        return (sources.AsReadOnly(), reasons.AsReadOnly());
    }

    static void Add(List<DiffuseSource> sources, List<string> reasons, StandardHeatingPlan plan, RunSegment segment, long version, long baseStep, long through, bool beyondCapture,
        IReadOnlyList<ConfigurationView> views)
    {
        var low = segment == RunSegment.LowStatistics;
        var name = $"{(low ? "Low" : "High")}-temperature statistics v{version}";
        if (beyondCapture)
        {
            reasons.Add($"{name}: the result ends at step {through:N0}, after the configurations that were saved.");
            return;
        }
        ConfigurationView? found = null; // 値型なので既定値と区別する
        foreach (var v in views) if (v.Segment == segment && v.BaseStep == baseStep) found = v;
        if (found is not { } view || view.ThroughStep < through)
        {
            reasons.Add($"{name}: the stored configurations do not reach step {through:N0}.");
            return;
        }
        try
        {
            var target = low ? plan.LowTemperatureK : plan.HighTemperatureK;
            sources.Add(new DiffuseSource(segment, version, $"{name} ({target:F0} K target)", plan, DiffuseSample.Select(view, through), target));
        }
        catch (InvalidOperationException e)
        {
            reasons.Add($"{name}: {e.Message}");
        }
    }
}
