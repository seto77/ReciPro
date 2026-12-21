#nullable enable
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Crystallography.MD.Execution;
using Crystallography.MD.Export;
using Crystallography.MD.Model;
using Crystallography.MD.Runs;

namespace ReciPro.MDSimulation.Presentation;

/// <summary>261218Cl 追加 (V3b-1、設計書 §8.15、codex2 I69-D D471): 保存した配置 1 枚の表示の値 (再生の表と同じ番号)。Segment は区間 (歩 0 は null)、BaseStep は区間の b (歩 0 は 0)。
/// a = ∛V / nc (その配置のセル)、Structure は計画の FCC を基準に <see cref="StructureProbe"/> で測った標本 (距離は保存した観測の 2 原子、倍率の前)。
/// Thermodynamics はファイルの熱力学の値 (全系。その歩に標本が無ければ null。圧力は値があっても null があり得る)。ドリフトは復元できないので持たない</summary>
internal readonly record struct SavedFrameValues(long Step, RunSegment? Segment, long BaseStep, double LatticeConstantA, StructuralSample Structure, ExtxyzThermodynamics? Thermodynamics)
{
    /// <summary>261218Cl 追加: 格子点からの RMS 変位 √M (Å)</summary>
    public double RmsDisplacementA => Math.Sqrt(Structure.MeanSquaredDisplacementA2);
}

/// <summary>261218Cl 追加 (V3b-1、設計書 §8.15、codex2 I69-D D462・D464・D467・D470〜D473): 開いた保存の組の表示の原本 (不変。どのスレッドからも読める)。
/// 照合済みの <see cref="SavedTrajectory"/> から、再生の表 (歩 0 と、書いた区間の窓。窓の終わりは付属 JSON の区間の ThroughStep)・配置ごとの表示の値・
/// 反射の強度の計算に渡す構造の標本 (歩 0 を除く、区間の順)・加熱の直前の番号・選ばなかった区間を作る。
/// 合成の SessionSnapshot は作らない (実行中の観測と要求の記録とは別物。D462)。計画・元素・原子数・時間刻み・観測の 2 原子はファイルの値に従う (Ne・256 原子も。D467)。
/// 表示できる原子数は <see cref="MaxDisplayedAtoms"/> まで (読み手の予算とは別の、3D の球の数の上限。超えたら NotSupportedException)</summary>
internal sealed class SavedRun
{
    /// <summary>261218Cl 追加 (D467): 表示できる原子数の上限 (3D の球を作り直さずに使える数)</summary>
    public const int MaxDisplayedAtoms = 500;

    //readonly SavedFrameValues[] values; // 261218Cl 変更前 (I70)
    readonly System.Collections.ObjectModel.ReadOnlyCollection<SavedFrameValues> values; // 261218Cl 変更 (I70-D D485): 配列へ戻して書き換えられないように包む (作るときに 1 回)
    readonly TimelineStructural[] structural;

    SavedRun(SavedTrajectory saved, ReplayTimeline timeline, SavedFrameValues[] values, TimelineStructural[] structural, long? beforeHeatingIndex)
        => (ExtxyzPath, ManifestPath, Manifest, Timeline, this.values, this.structural, BeforeHeatingIndex)
            = (saved.ExtxyzPath, saved.ManifestPath, saved.Manifest, timeline, Array.AsReadOnly(values), structural, beforeHeatingIndex);

    /// <summary>261219Cl 追加 (A3a、I84-D D594): 書いた区間の配置の窓 (区間の順。散漫の図はここから確定した版の範囲を選ぶ)</summary>
    public IReadOnlyList<ConfigurationView> Views { get; private init; } = [];

    /// <summary>261218Cl 追加</summary>
    public string ExtxyzPath { get; }

    /// <summary>261218Cl 追加</summary>
    public string ManifestPath { get; }

    /// <summary>261218Cl 追加: 照合した付属 JSON の値 (計画・観測の条件・来歴)</summary>
    public TrajectoryManifest Manifest { get; }

    /// <summary>261218Cl 追加</summary>
    public StandardHeatingPlan Plan => Manifest.Plan;

    /// <summary>261218Cl 追加</summary>
    public ObservationPlan Observation => Manifest.Observation;

    /// <summary>261218Cl 追加: 再生の表 (1 枚以上。RunId はファイルの実験、SnapshotNumber は 0。選ばなかった区間は自動再生の時計が飛ばす。D473)</summary>
    public ReplayTimeline Timeline { get; }

    /// <summary>261218Cl 追加: 配置ごとの表示の値 (表と同じ番号)</summary>
    public IReadOnlyList<SavedFrameValues> Values => values;

    /// <summary>261218Cl 追加 (D472): 反射の強度 (<see cref="TimelineMath"/>) に渡す構造の標本 (歩 0 を除く全配置。区間 (種類, b) の順)</summary>
    public ReadOnlySpan<TimelineStructural> Structural => structural;

    /// <summary>261218Cl 追加 (D470): 加熱の直前の配置の番号。加熱の確定の歩 h があり、h − 1 以下の最後の配置が低温の区間で、その次の配置が高温の区間のときだけ
    /// (歩 0 と高温だけのファイルで歩 0 を「加熱の直前」と呼ばない)</summary>
    public long? BeforeHeatingIndex { get; }

    /// <summary>261218Cl 追加 (D473): 保存で選ばなかった区間の歩の範囲 (b, ThroughStep] (観測が進んでいない区間は含めない)。自動再生の時計だけがこの長さを飛ばす</summary>
    public IEnumerable<(RunSegment Segment, long BaseStep, long ThroughStep)> SkippedSegments
        => Manifest.Segments.Where(s => !s.Selected && s.ThroughStep > s.BaseStep).Select(s => (s.Segment, s.BaseStep, s.ThroughStep));

    /// <summary>261218Cl 追加 (V3b-1): 照合済みの組から作る。原子数が <see cref="MaxDisplayedAtoms"/> を超えれば NotSupportedException (配置の計算の前に)。
    /// 配置ごとに取り消しを確かめ、progress に用意した配置の数を知らせる (段階は Preparing、終われば Done)</summary>
    public static SavedRun Create(SavedTrajectory saved, CancellationToken cancellation = default, TrajectoryExportProgress? progress = null)
    {
        ArgumentNullException.ThrowIfNull(saved);
        var m = saved.Manifest;
        var plan = m.Plan;
        var n = m.AtomCount;
        if (n > MaxDisplayedAtoms) throw new NotSupportedException($"The run has {n} atoms; the viewer shows up to {MaxDisplayedAtoms}.");
        if (plan.AtomCount != n || m.Observation.CellsPerEdge != plan.CellsPerEdge)
            throw new TrajectoryManifestException($"The plan has {plan.AtomCount} atoms in {plan.CellsPerEdge}³ cells; the run has {n} atoms observed in {m.Observation.CellsPerEdge}³ cells.");
        var frames = saved.Frames;
        progress?.Enter(TrajectoryExportStage.Preparing);
        progress?.ReportTotal(frames.Count);
        progress?.ReportFrames(0);

        // 再生の表: 歩 0 と、書いた区間の窓 (区間の順。照合が歩・区間・間隔を確かめている)
        var at = 0;
        var initial = m.IncludesInitial ? frames[at++].Configuration : null;
        var views = new List<ConfigurationView>();
        foreach (var s in m.Segments)
        {
            if (s.Written == 0) continue;
            var window = new ConfigurationFrame[s.Written];
            for (var j = 0; j < window.Length; j++) window[j] = frames[at++].Configuration;
            views.Add(new ConfigurationView(window, window.Length, s.Segment, s.BaseStep, s.ThroughStep, s.InitialStride, s.EffectiveStride, s.Generation, n, m.TimeStepFs));
        }
        if (at != frames.Count) throw new TrajectoryManifestException($"The manifest lists {at} frames; {frames.Count} were read.");
        // 261218Cl 追加 (I71-D D491): 再生の時計は選ばなかった窓の長さを飛ばすので、捕捉した窓 (選ばなかった窓も) が歩 0 から捕捉の上限まで隙間なく続くこと
        // (Capture は保持があれば選択によらず b < 上限 の全区間の窓を持つ。窓の隙間・欠けた窓は JSON の改変)
        var reach = 0L;
        foreach (var s in m.Segments)
        {
            if (s.BaseStep != reach) throw new TrajectoryManifestException($"The segment windows leave a gap: segment {ExtxyzWriter.SegmentName(s.Segment)} starts at step {s.BaseStep}, not {reach}.");
            reach = s.ThroughStep;
        }
        if (reach != (m.ThroughStep ?? 0)) throw new TrajectoryManifestException($"The segment windows end at step {reach}, not at the capture limit {m.ThroughStep?.ToString(System.Globalization.CultureInfo.InvariantCulture) ?? "none"}.");
        var skipped = m.Segments.Where(s => !s.Selected && s.ThroughStep > s.BaseStep).Select(s => (s.BaseStep, s.ThroughStep)).ToArray();
        var timeline = new ReplayTimeline(m.TimeStepFs, initial, views, m.RunId, skipped: skipped);
        if (timeline.Count == 0) throw new TrajectoryManifestException("The file holds no frames.");

        // 構造の標本の基準: 計画の FCC (DisplayCoordinates.ForPlan と同じ作り方。整数像は 0)。質量・2 原子はファイルの値
        var nc = plan.CellsPerEdge;
        //var lattice = FccLattice.Build(plan.LatticeConstantA, nc, nc, nc); // 261218Cl 変更前 (E2: ここから 5 行)
        //var reference = new Vec3d[n];
        //for (var i = 0; i < n; i++) reference[i] = lattice.Cell.ToFractional(lattice.PositionsA[i]);
        //var masses = new double[n];
        //Array.Fill(masses, m.MassU);
        var (lattice, species) = plan.Build(); // 261218Cl 変更 (多元素化 E2): 計画の格子と原子ごとの質量 (単元素は manifest の massU と同じ値。読み手が照合済み)
        if (lattice.PositionsA.Length != n) throw new TrajectoryManifestException($"The plan builds {lattice.PositionsA.Length} atoms, the file has {n}.");
        var reference = new Vec3d[n];
        for (var i = 0; i < n; i++) reference[i] = lattice.Cell.ToFractional(lattice.PositionsA[i]);
        var masses = plan.MassesU(species);
        var probe = new StructureProbe(reference, masses, nc, m.Observation.PairA, m.Observation.PairB);

        var (x, y, z, ix, iy, iz) = (new double[n], new double[n], new double[n], new int[n], new int[n], new int[n]);
        var values = new SavedFrameValues[frames.Count];
        var structural = new List<TimelineStructural>(frames.Count);
        for (var k = 0; k < frames.Count; k++)
        {
            cancellation.ThrowIfCancellationRequested();
            var f = frames[k];
            var c = f.Configuration;
            var r = c.PositionsA;
            var im = c.Images;
            for (var i = 0; i < n; i++)
                (x[i], y[i], z[i], ix[i], iy[i], iz[i]) = (r[3 * i], r[3 * i + 1], r[3 * i + 2], im[3 * i], im[3 * i + 1], im[3 * i + 2]);
            var cell = Cell.Create(c.H);
            var sample = probe.Measure(c.Step, cell, x, y, z, ix, iy, iz);
            var baseStep = f.SegmentBaseStep ?? 0;
            values[k] = new SavedFrameValues(c.Step, f.Segment, baseStep, Math.Cbrt(cell.VolumeA3) / nc, sample, f.Thermodynamics);
            if (f.Segment is { } segment) structural.Add(new TimelineStructural(segment, baseStep, sample));
            progress?.ReportFrames(k + 1);
        }

        // 加熱の直前 (D470): h − 1 以下の最後の配置が低温の区間で、次の配置が高温の区間
        long? before = null;
        if (m.HeatAppliedAtStep is { } h && timeline.IndexAtOrBefore(h - 1) is var i0 and >= 0 && i0 + 1 < timeline.Count
            && values[i0].Segment is RunSegment.LowEquilibration or RunSegment.LowStatistics
            && values[i0 + 1].Segment is RunSegment.HighEquilibration or RunSegment.HighStatistics)
            before = i0;
        progress?.Enter(TrajectoryExportStage.Done);
        //return new SavedRun(saved, timeline, values, [.. structural], before); // 261219Cl 変更前
        return new SavedRun(saved, timeline, values, [.. structural], before) { Views = views.AsReadOnly() }; // 261219Cl 変更 (A3a): 散漫の図のために窓も持つ
    }
}
