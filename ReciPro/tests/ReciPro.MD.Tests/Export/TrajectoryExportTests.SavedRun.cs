using Crystallography.MD.Execution;
using Crystallography.MD.Export;
using Crystallography.MD.Model;
using ReciPro.MDSimulation.Presentation;
using Crystallography.MD.Runs;
using static Crystallography.MD.Tests.Fixtures.TrajectoryFixture;

namespace ReciPro.MD.Tests.Export;

/// <summary>261218Cl 追加 (V3b-1、設計書 §8.15、codex2 I69-D D464・D467・D470〜D476): 照合済みの組から表示の原本 (<see cref="SavedRun"/>) を作る</summary>
public partial class TrajectoryExportTests
{
    /// <summary>261221Ch 追加 (I99): 多元素の走行を再生用に開き、ファイルの対と選び直した対の両方で表示する。</summary>
    [Fact]
    public void MultiElementSavedRunsRebuildDisplayCoordinates()
    {
        foreach (var (_, _, nc, plan, _, layout) in MultiElementRuns())
        {
            var saved = Open(layout);
            Assert.Equal(plan, saved.Plan);
            // I78-D D555: 画面が使う表示の座標 (ファイルの観測の条件そのもの・対の選び直し) も通る (B2 は単位胞 2 原子)
            _ = DisplayCoordinates.ForPlan(saved.Plan, saved.Observation);
            _ = DisplayCoordinates.ForPlan(saved.Plan, new ObservationPlan(nc, pairA: 1, pairB: 7, atomsPerCell: saved.Plan.AtomsPerCell));
        }
    }

    /// <summary>layout を書いて、照合しながら読み、SavedRun を作る (ファイルを経ない。tamper で JSON の文字列を替えられる)</summary>
    static SavedRun Open(TrajectoryExportLayout layout, Func<string, string>? tamper = null, ExtxyzReadLimits? limits = null, TrajectoryExportProgress? progress = null)
    {
        var (bytes, result) = Write(layout);
        var json = Manifest(layout, result);
        if (tamper is not null) json = System.Text.Encoding.UTF8.GetBytes(tamper(System.Text.Encoding.UTF8.GetString(json)));
        var (m, frames) = TrajectoryPairVerifier.Read(new MemoryStream(bytes), new MemoryStream(json), limits, progress: progress);
        return SavedRun.Create(new SavedTrajectory("run.extxyz", "run.extxyz.json", m, frames), progress: progress);
    }

    /// <summary>D472 (D265 の 13 枚): 表は歩 0・7・…・42・52・…・87、配置ごとの a・RMS・距離は 13 件 (歩 0 は格子点そのもので RMS = 0、a は計画の値)、
    /// 熱力学は歩 42・87 の 2 件だけ (読んだ値そのもの)、反射に渡す標本は歩 0 を除く 12 件で区間の順。加熱の確定 46 の直前は歩 42 (番号 6、次は高温の 52)。
    /// 全区間を選んだので自動再生の歩は元の歩。進み具合は Preparing → Done で 13 / 13。256 原子 (nc = 4) の計画と観測の 2 原子はファイルの値</summary>
    [Fact]
    public void SavedRunHoldsTheD265SeriesAndTheHeatingStep()
    {
        var (_, source, layout, _, _, _) = Completed();
        var progress = new TrajectoryExportProgress();
        var run = Open(layout, progress: progress);
        Assert.Equal((TrajectoryExportStage.Done, 13L, 13L), (progress.Stage, progress.Frames, progress.Total));
        var t = run.Timeline;
        long[] steps = [0, 7, 14, 21, 28, 35, 42, 52, 59, 66, 73, 80, 87];
        Assert.Equal(13L, t.Count);
        Assert.Equal(steps, Enumerable.Range(0, 13).Select(i => t.StepAt(i)));
        Assert.Equal(steps, run.Values.Select(v => v.Step));
        Assert.Equal((256, 4, source.Observation.PairA, source.Observation.PairB), (t.AtomCount, run.Plan.CellsPerEdge, run.Observation.PairA, run.Observation.PairB));
        Assert.Equal([42L, 87], run.Values.Where(v => v.Thermodynamics is not null).Select(v => v.Step));
        Assert.All(run.Values, v => Assert.True(double.IsFinite(v.LatticeConstantA) && double.IsFinite(v.RmsDisplacementA) && v.Structure.SelectedDistanceA > 0));
        Assert.True(run.Values[0].RmsDisplacementA < 1e-12, $"RMS at step 0 is {run.Values[0].RmsDisplacementA} A.");
        Assert.Equal(run.Plan.LatticeConstantA, run.Values[0].LatticeConstantA, 12);
        Assert.Equal((RunSegment?)null, run.Values[0].Segment);
        var structural = run.Structural.ToArray();
        Assert.Equal(steps[1..], structural.Select(s => s.Sample.Step));
        Assert.Equal([RunSegment.LowEquilibration, RunSegment.LowStatistics, RunSegment.LowStatistics, RunSegment.LowStatistics, RunSegment.LowStatistics, RunSegment.LowStatistics,
            RunSegment.HighEquilibration, RunSegment.HighStatistics, RunSegment.HighStatistics, RunSegment.HighStatistics, RunSegment.HighStatistics, RunSegment.HighStatistics],
            structural.Select(s => s.Segment));
        Assert.Equal((long?)6, run.BeforeHeatingIndex);
        Assert.Empty(run.SkippedSegments);
        Assert.Equal(87L, run.Timeline.PlayStep(87));

        // R の累積は区間ごとに始め直す (区間の最初の標本の R は |S|²)。移動窓 50 は全区間で不足 (NaN)
        var cumulative = new double[structural.Length];
        TimelineMath.CumulativeIntensity(structural, s => s.S111, cumulative);
        foreach (var first in new[] { 0, 1, 6, 7 })
            Assert.Equal(structural[first].Sample.S111.Magnitude * structural[first].Sample.S111.Magnitude, cumulative[first], 12);
        var moving = new double[structural.Length];
        TimelineMath.MovingIntensity(structural, s => s.S111, 50, moving);
        Assert.All(moving, v => Assert.True(double.IsNaN(v)));
    }

    /// <summary>D464: 全フレームが正しく読めても、最後の SHA-256 だけが違えば何も返さない (読んだフレームを呼び手が持たない)。
    /// D475: 照合だけ (全部を持たない) は通る上限でも、全部を持つ読み込みは保持の上限を超えれば ExceedsLimit</summary>
    [Fact]
    public void SavedRunRefusesAMismatchedHashAndTheRetainedBudget()
    {
        var (_, _, layout, bytes, result, json) = Completed();
        var sha = Convert.ToHexStringLower(result.Sha256);
        var other = (sha[0] == '0' ? "1" : "0") + sha[1..];
        Assert.Throws<TrajectoryManifestException>(() => Open(layout, j => j.Replace(sha, other)));

        var limits = new ExtxyzReadLimits(maxRetainedBytes: 5 * (long)ConfigurationFrame.Bytes(256));
        TrajectoryPairVerifier.Verify(new MemoryStream(bytes), new MemoryStream(json), limits);
        Assert.True(Assert.Throws<ExtxyzFormatException>(() => Open(layout, limits: limits)).ExceedsLimit);
    }

    /// <summary>261218Cl 追加 (I70-D D479): extxyz を変えずに JSON の加熱の歩だけを変えると、SHA は合っても区間と食い違う → 拒む
    /// (確定 46 → 80・45・null、要求 45 → 44・null、両方 null。区間の側だけで捕まる組 = 要求 44・確定 45 と要求 46・確定 47)。元の組 (要求 45・確定 46、高温の平衡化の b = 45) は通る</summary>
    [Fact]
    public void SavedRunRefusesHeatingStepsThatDisagreeWithTheSegments()
    {
        var (_, _, layout, _, _, _) = Completed();
        Assert.Equal(((long?)45, (long?)46), (Open(layout).Manifest.HeatRequestedAtStep, Open(layout).Manifest.HeatAppliedAtStep));
        foreach (var (requested, applied) in new[] { ("45", "80"), ("45", "45"), ("45", "null"), ("44", "46"), ("null", "46"), ("null", "null"), ("44", "45"), ("46", "47") })
        {
            var e = Assert.Throws<TrajectoryManifestException>(() => Open(layout,
                j => j.Replace("\"heatRequestedAtStep\": 45", $"\"heatRequestedAtStep\": {requested}").Replace("\"heatAppliedAtStep\": 46", $"\"heatAppliedAtStep\": {applied}")));
            Assert.Matches("heating|heatAppliedAtStep", e.Message);
        }
    }

    /// <summary>261218Cl 追加 (I71-D D491): 歩 0 と高温の 2 区間だけを保存した組から、選ばなかった低温の統計の窓 (7, 45] を JSON から除くと、
    /// extxyz・SHA・枚数は同じでも再生の時計が 45 歩ずれる → 窓の隙間として拒む。末尾の窓を除いて上限の手前で終わる組も拒む (I72-D D496)</summary>
    [Fact]
    public void SavedRunRefusesMissingOrShortSegmentWindows()
    {
        var (_, source, _, _, _, _) = Completed();
        var layout = TrajectoryExportLayout.Create(source, segments: [RunSegment.HighEquilibration, RunSegment.HighStatistics], exportId: ExportA);
        Assert.Equal(7L, Open(layout).Timeline.PlayStep(52)); // 正常: 低温の 2 区間の 45 歩を飛ばす
        var gap = Assert.Throws<TrajectoryManifestException>(() => Open(layout, j =>
        {
            var n = System.Text.Json.Nodes.JsonNode.Parse(j)!;
            var segments = n["segments"]!.AsArray();
            segments.Remove(segments.First(s => (string)s!["name"]! == ExtxyzWriter.SegmentName(RunSegment.LowStatistics)));
            n["results"] = new System.Text.Json.Nodes.JsonArray(); // 261219Cl 追加 (I86-D D624): 結果の要約の窓の照合より先の、窓の隙間を見る
            return n.ToJsonString();
        }));
        Assert.Contains("gap", gap.Message);

        // 261218Cl 追加 (I72-D D496): 低温の 2 区間だけを保存した組から、選ばなかった高温の統計の窓 (52, 90] を除く → 途中の隙間は無いが、窓が上限 90 の手前 (52) で終わる
        var low = TrajectoryExportLayout.Create(source, segments: [RunSegment.LowEquilibration, RunSegment.LowStatistics], exportId: ExportA);
        Assert.Equal(42L, Open(low).Timeline.StepAt(Open(low).Timeline.Count - 1));
        var shortEnd = Assert.Throws<TrajectoryManifestException>(() => Open(low, j =>
        {
            var n = System.Text.Json.Nodes.JsonNode.Parse(j)!;
            var segments = n["segments"]!.AsArray();
            segments.Remove(segments.First(s => (string)s!["name"]! == ExtxyzWriter.SegmentName(RunSegment.HighStatistics)));
            n["results"] = new System.Text.Json.Nodes.JsonArray(); // 261219Cl 追加 (I86-D D624)
            return n.ToJsonString();
        }));
        Assert.Contains("end at step 52, not at the capture limit 90", shortEnd.Message);
    }

    /// <summary>D470・D472・D473: 歩 0 だけ (1 枚。反射の標本・加熱の直前は無い。a・RMS・距離はある)、歩 0 なし (最初は歩 7)、
    /// 高温の区間だけ (低温の 2 区間は飛ばし、自動再生の歩は 52 → 52 − 45 = 7。加熱の直前は低温の配置が無いので無い)</summary>
    [Fact]
    public void SavedRunHandlesTheInitialOnlyAndSkippedSegments()
    {
        var (_, source, _, _, _, _) = Completed();
        var initialOnly = Open(TrajectoryExportLayout.Create(source, segments: [], exportId: ExportA));
        Assert.Equal((1L, 0L, 0, (long?)null), (initialOnly.Timeline.Count, initialOnly.Timeline.StepAt(0), initialOnly.Structural.Length, initialOnly.BeforeHeatingIndex));
        Assert.True(initialOnly.Values[0].Structure.SelectedDistanceA > 0);

        var noInitial = Open(TrajectoryExportLayout.Create(source, includeInitial: false, exportId: ExportA));
        Assert.Equal((12L, 7L, (long?)5), (noInitial.Timeline.Count, noInitial.Timeline.StepAt(0), noInitial.BeforeHeatingIndex));

        var high = Open(TrajectoryExportLayout.Create(source, segments: [RunSegment.HighEquilibration, RunSegment.HighStatistics], includeInitial: false, exportId: ExportA));
        Assert.Equal([52L, 59, 66, 73, 80, 87], Enumerable.Range(0, (int)high.Timeline.Count).Select(i => high.Timeline.StepAt(i)));
        Assert.Equal([(RunSegment.LowEquilibration, 0L, 7L), (RunSegment.LowStatistics, 7L, 45L)], high.SkippedSegments);
        Assert.Equal((7L, 42L, 0L), (high.Timeline.PlayStep(52), high.Timeline.PlayStep(87), high.Timeline.PlayStep(45)));
        Assert.Equal((high.Timeline.ElapsedPs(52, 87), high.Timeline.ElapsedPs(0, 52, play: true)), (high.Timeline.ElapsedPs(52, 87, play: true), high.Timeline.ElapsedPs(0, 7)));
        Assert.Null(high.BeforeHeatingIndex);

        // 261218Cl 追加 (実機の確認から): 説明の文 (飛ばした区間・保存の時点の段階を読める名前で・切り替えの確認の添え書き)
        var text = SandboxSaveText.Describe(high);
        Assert.Contains("Not saved (skipped when playing): low-T equilibration, low-T statistics.", text);
        Assert.EndsWith("State when saved: completed.", text);
        Assert.EndsWith("Opening it stops and discards the current run. Save the run first if you need it.", SandboxSaveText.Describe(high, discardsRun: true));
    }

    /// <summary>D467・D474: 501 原子は表示の上限を超える (配置の計算の前に NotSupportedException)。合成の大きな像 (±2²⁹・int の両端) と三斜のセルでも値は有限</summary>
    [Fact]
    public void SavedRunRefusesTooManyAtomsAndKeepsLargeImagesFinite()
    {
        var run = Open(TrajectoryExportLayout.Create(Synthetic(), exportId: ExportA));
        Assert.Equal(3L, run.Timeline.Count);
        Assert.All(run.Values, v => Assert.True(double.IsFinite(v.LatticeConstantA) && double.IsFinite(v.RmsDisplacementA) && double.IsFinite(v.Structure.SelectedDistanceA)));

        var (_, _, layout, bytes, result, json) = Completed();
        var (m, frames) = TrajectoryPairVerifier.Read(new MemoryStream(bytes), new MemoryStream(json));
        var saved = new SavedTrajectory("run.extxyz", "run.extxyz.json", m with { AtomCount = SavedRun.MaxDisplayedAtoms + 1 }, frames);
        Assert.Throws<NotSupportedException>(() => SavedRun.Create(saved));
        Assert.Throws<OperationCanceledException>(() => SavedRun.Create(saved with { Manifest = m }, new CancellationToken(canceled: true)));
    }
}
