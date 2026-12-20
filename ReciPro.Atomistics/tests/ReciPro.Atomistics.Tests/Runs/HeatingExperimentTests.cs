using ReciPro.Atomistics.Runs;
using ReciPro.Atomistics.Tests.Fixtures;

namespace ReciPro.Atomistics.Tests.Runs;

/// <summary>261217Cl 追加 (M5b-2a、設計書 §8.12、codex2 I29-D D162〜D164・D169・I29-P P158・P159): 区間の結果の発行と版。区間を終えるごとに 1 つ (待ちで繰り返し呼んでも同じ)、
/// 延長して終えれば次の版で前の版は不変、加熱の要求の直後は高温の結果を作らない、最後の歩の積分の失敗では終えていない区間の結果を出さない、
/// 刻み方と途中の結果の取り方で発行の結果が変わらない、同じ条件の 2 回の実行は RunId だけが違う。
/// 261217Cl 追加 (I30-D D170・I30-P P163): 標本が 1 つの高温の平衡化 (7 歩) は診断できず、印も立てない</summary>
public class HeatingExperimentTests
{
    /// <summary>短い区間の条件 (4³、7・13・11 歩)</summary>
    static StandardHeatingPlan Small => new(cellsPerEdge: 4, equilibrationSteps: 7, statisticsSteps: 13, extensionSteps: 11);

    /// <summary>区間の結果の数値の部分 (RunId を除く)</summary>
    static object Values(IntervalResult r) => (r.Segment, r.BaseStep, r.ThroughStep, r.EndStep, r.Version, r.ThermodynamicSamples, r.StructuralSamples,
        r.Statistics.TemperatureK, r.Statistics.LatticeConstantA, r.Statistics.R222, r.Drift, r.Equilibration);

    /// <summary>低温の平衡化 → 低温の統計 → 待ち (3 回呼んでも 0 歩で増えない) → 加熱 → 高温の 2 区間。区間ごとに版 1 が 1 つ、ThroughStep = EndStep、
    /// 平衡化の区間だけ平衡化の診断 (目標は低温・高温の熱浴の温度)。標本の数は区間内の番号が間隔の倍数の歩</summary>
    [Fact]
    public void EachCompletedSegmentIsPublishedOnce()
    {
        var x = new HeatingExperiment(Small);
        Assert.Null(x.CurrentResult());
        Assert.Equal(AdvanceStopReason.SegmentBoundary, x.Advance(100).Reason);
        for (var i = 0; i < 3; i++) Assert.Equal(AdvanceStopReason.AwaitingHeating, x.Advance(100).Reason);
        Assert.Equal(2, x.CompletedResults.Count);
        x.Heat();
        Assert.Equal(2, x.CompletedResults.Count); // I29-D D169: 加熱の要求の直後に高温の空の結果を作らない
        Assert.Equal(RunSegment.LowStatistics, x.CurrentResult()!.Segment);
        Assert.Equal(AdvanceStopReason.SegmentBoundary, x.Advance(100).Reason);
        Assert.Equal(AdvanceStopReason.Completed, x.Advance(100).Reason);
        Assert.Equal(AdvanceStopReason.Completed, x.Advance(100).Reason);
        var expected = new (RunSegment, long, long, long, long)[]
        {
            (RunSegment.LowEquilibration, 0, 7, 1, 0), (RunSegment.LowStatistics, 7, 20, 2, 1), (RunSegment.HighEquilibration, 20, 27, 1, 0), (RunSegment.HighStatistics, 27, 40, 2, 1),
        };
        Assert.Equal(expected, x.CompletedResults.Select(r => (r.Segment, r.BaseStep, r.ThroughStep, r.ThermodynamicSamples, r.StructuralSamples)));
        //Assert.All(x.CompletedResults, r => Assert.Equal((1L, true, x.RunId, 1, 1), (r.Version!.Value, r.IsComplete, r.RunId, r.ObservationVersion, r.StatisticsVersion))); // 261217Cl 変更前
        Assert.All(x.CompletedResults, r => Assert.Equal((1L, true, x.RunId, 2, 2), (r.Version!.Value, r.IsComplete, r.RunId, r.ObservationVersion, r.StatisticsVersion))); // 261217Cl 変更 (A1a: 版 2)
        Assert.Equal([true, false, true, false], x.CompletedResults.Select(r => r.Equilibration.HasValue));
        Assert.Equal(Small.Thermostat(true).TargetTemperatureK, x.CompletedResults[2].Equilibration!.Value.TargetTemperatureK);
        foreach (var r in new[] { x.CompletedResults[0], x.CompletedResults[2] })
        {
            var e = r.Equilibration!.Value;
            Assert.True(e.TemperatureDeviation.HasValue && !e.IsDiagnosable && !e.Flagged, $"{r.Segment}: {e}"); // 高温は B_T ≈ −0.74 でも印なし
        }
        Assert.Same(x.CompletedResults[^1], x.CurrentResult());
    }

    /// <summary>低温の統計を終えて版 1 を受け取り、延長して終えると同じ区間 (b = 7) の版 2 (ThroughStep 31)。版 1 の値は延長の前に取った値のまま。
    /// 延長の直後 (まだ進めていない) は版 1 のまま、延長した区間の途中の結果は版なし (IsComplete でない)</summary>
    [Fact]
    public void ExtendKeepsThePreviousResult()
    {
        var x = new HeatingExperiment(Small);
        x.Advance(100);
        x.Advance(100);
        var first = x.CompletedResults[1];
        var before = Values(first);
        x.Extend();
        Assert.Equal(0, x.Advance(0).AdvancedSteps);
        Assert.Same(first, x.CurrentResult());
        Assert.Equal(AdvanceStopReason.StepLimit, x.Advance(5).Reason);
        var middle = x.CurrentResult()!;
        Assert.Equal((RunSegment.LowStatistics, 7L, 25L, 31L, (long?)null, false), (middle.Segment, middle.BaseStep, middle.ThroughStep, middle.EndStep, middle.Version, middle.IsComplete));
        Assert.Equal(AdvanceStopReason.AwaitingHeating, x.Advance(100).Reason);
        Assert.Equal(3, x.CompletedResults.Count);
        var second = x.CompletedResults[2];
        Assert.Equal((RunSegment.LowStatistics, 7L, 31L, 2L, 2L), (second.Segment, second.BaseStep, second.ThroughStep, second.Version!.Value, second.StructuralSamples));
        Assert.Same(first, x.CompletedResults[1]);
        Assert.Equal(before, Values(first));
    }

    /// <summary>低温の平衡化の最後の歩 (7) の積分が失敗すると Faulted で、平衡化の結果は発行しない (観測したのは 6 歩まで)。途中の結果は 6 歩までの版なし</summary>
    [Fact]
    public void FailedLastStepDoesNotPublishTheSegment()
    {
        FailingProvider? forces = null;
        var x = new HeatingExperiment(Small, lj => forces = new FailingProvider(lj) { FailAt = 7 });
        Assert.Equal(AdvanceStopReason.Faulted, x.Advance(100).Reason);
        Assert.Empty(x.CompletedResults);
        var current = x.CurrentResult()!;
        Assert.Equal((RunSegment.LowEquilibration, 6L, 7L, (long?)null), (current.Segment, current.ThroughStep, current.EndStep, current.Version));
        Assert.NotNull(forces);
    }

    /// <summary>1 歩ずつ (途中の結果を毎回作る) と 1 回で進めた実行で、発行した結果が RunId を除いて同じ。同じ条件の 2 回の実行の RunId は違う。
    /// 261217Cl 追加 (I30-D D176): 失敗・0 歩の繰り返しで止まらないよう、毎回の理由と進んだ歩を検査し、結果全体を RunId だけ消して比べる</summary>
    [Fact]
    public void ResultsDoNotDependOnChunkingOrDisplay()
    {
        var (a, b) = (new HeatingExperiment(Small), new HeatingExperiment(Small));
        foreach (var (x, budget, display) in new[] { (a, 1L, true), (b, long.MaxValue, false) })
            while (x.Run.Phase != HeatingPhase.Completed)
            {
                var r = x.Advance(budget);
                Assert.NotEqual(AdvanceStopReason.Faulted, r.Reason);
                if (r.Reason == AdvanceStopReason.AwaitingHeating) x.Heat();
                else Assert.True(r.AdvancedSteps > 0, $"{r}");
                if (display) _ = x.CurrentResult();
            }
        Assert.NotEqual(a.RunId, b.RunId);
        Assert.Equal(a.CompletedResults.Select(r => r with { RunId = Guid.Empty }), b.CompletedResults.Select(r => r with { RunId = Guid.Empty }));
        Assert.Equal(4, a.CompletedResults.Count);
    }
}
