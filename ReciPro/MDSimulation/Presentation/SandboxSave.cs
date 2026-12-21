#nullable enable
using System.IO;
using System.Linq;
using System.Threading;
using System.Globalization;
using System.Text;
using Crystallography.MD.Execution;
using Crystallography.MD.Export;
using Crystallography.MD.Model;
using Crystallography.MD.Runs;

namespace ReciPro.MDSimulation.Presentation;

/// <summary>261218Cl 追加 (V3a、設計書 §8.15、codex2 I62-D D411・D414): ファイルの操作の軸 (表示元・再生とは別)。
/// Idle = 何もしていない、Choosing = 保存の内容を写し、名前を選び、確認している (窓のダイアログの間)、Saving = 背景で書いている、Cancelling = 取り消しを要求して終わりを待っている。
/// 261218Cl 追加 (V3b、I69-D D465・D468・D469): Opening = 背景で照合しながら読み、表示の準備をしている、Confirming = 読めたファイルへ切り替えてよいか (いまの実験を捨てるか) 確かめている</summary>
internal enum FileOperation
{
    Idle,
    Choosing,
    Saving,
    Cancelling,
    Opening,
    Confirming,
}

/// <summary>261218Cl 追加 (V3b、I69-D D469): ファイルの操作の種類 (取り消しているのが保存か読み込みかを区別する)。None は Idle の間</summary>
internal enum FileOperationKind
{
    None,
    Save,
    Open,
}

/// <summary>261218Cl 追加 (V3a、I62-D D414・D415、P381): 保存の操作 (同時に 1 件。WinForms に依らない)。
/// 状態の移り方: Idle →(<see cref="TryChoose"/>) Choosing →(<see cref="Begin"/>) Saving →(<see cref="Cancel"/>) Cancelling →(<see cref="Finish"/>) Idle。
/// Choosing からは <see cref="Abandon"/> で Idle に戻る。Saving から直接 <see cref="Finish"/> してもよい。
/// 主画面を閉じる操作は <see cref="HoldClose"/> で、書いている間なら取り消しを要求して閉じるのを保留する (UI のスレッドで待たない。終わりの <see cref="Finish"/> が閉じ直すかを返す)。
/// 261218Cl 追加 (V3b、I69-D D465・D469): 読み込みも同じ操作で扱う。Idle →(<see cref="TryChoose"/>(Open)) Choosing →(<see cref="Begin"/>) Opening →(<see cref="Cancel"/>) Cancelling →
/// (<see cref="Finish"/>(confirm: true)) 読めて取り消し・閉じる保留が無ければ Confirming、ほかは Idle。Confirming は <see cref="Abandon"/> で Idle (切り替えても、取りやめても)。
/// 読み込みの取り消しの後に読み終えたら、読んだものは捨てる (保存の取り消しの後に公開を終えたら成功とするのと違う。D469)</summary>
internal sealed class SaveOperation
{
    CancellationTokenSource? cancel;

    /// <summary>261218Cl 追加</summary>
    public FileOperation State { get; private set; }

    /// <summary>261218Cl 追加 (V3b、D469): いまの操作の種類 (Idle では None)</summary>
    public FileOperationKind Kind { get; private set; }

    /// <summary>261218Cl 追加: 書いている保存の進み具合 (Saving・Cancelling の間だけ)</summary>
    public TrajectoryExportProgress? Progress { get; private set; }

    /// <summary>261218Cl 追加: 書いている保存のフレームの総数 (Saving・Cancelling の間だけ意味がある)</summary>
    public long FrameCount { get; private set; }

    /// <summary>261218Cl 追加: 主画面を閉じるのを保留している</summary>
    public bool CloseRequested { get; private set; }

    /// <summary>261218Cl 追加: 書いている間 (Saving・Cancelling)。261218Cl 変更 (V3b): 読んでいる間 (Opening) も</summary>
    //public bool Busy => State is FileOperation.Saving or FileOperation.Cancelling; // 261218Cl 変更前 (V3b)
    public bool Busy => State is FileOperation.Saving or FileOperation.Cancelling or FileOperation.Opening;

    /// <summary>261218Cl 追加: 保存を始めてよければ Choosing にして true (ほかの操作の間は false)。261218Cl 追加 (V3b): kind は保存か読み込みか</summary>
    //public bool TryChoose() // 261218Cl 変更前 (V3b)
    public bool TryChoose(FileOperationKind kind = FileOperationKind.Save)
    {
        if (kind == FileOperationKind.None) throw new ArgumentOutOfRangeException(nameof(kind), kind, "Choose a save or an open."); // 261218Cl 追加 (V3b)
        if (State != FileOperation.Idle) return false;
        //State = FileOperation.Choosing; // 261218Cl 変更前 (V3b)
        (State, Kind) = (FileOperation.Choosing, kind);
        return true;
    }

    /// <summary>261218Cl 追加: 名前を選ばなかった・確認で取りやめた・写せなかった (Choosing のときだけ Idle に戻す)。
    /// 261218Cl 追加 (V3b): Confirming (切り替えを確かめた後。切り替えても、取りやめても) も Idle に戻す</summary>
    public void Abandon()
    {
        //if (State == FileOperation.Choosing) State = FileOperation.Idle; // 261218Cl 変更前 (V3b)
        if (State is FileOperation.Choosing or FileOperation.Confirming) (State, Kind) = (FileOperation.Idle, FileOperationKind.None);
    }

    /// <summary>261218Cl 追加: 書き始める (Choosing のときだけ。ほかは InvalidOperationException)。返す取り消しの印を背景の書き出しに渡す。
    /// 261218Cl 追加 (V3b): 読み込みなら Opening へ (frameCount は 0 でよい。総数は progress から)</summary>
    public CancellationToken Begin(TrajectoryExportProgress progress, long frameCount)
    {
        ArgumentNullException.ThrowIfNull(progress);
        if (State != FileOperation.Choosing) throw new InvalidOperationException($"The save cannot begin in state {State}.");
        cancel = new CancellationTokenSource();
        //(Progress, FrameCount, State) = (progress, frameCount, FileOperation.Saving); // 261218Cl 変更前 (V3b)
        (Progress, FrameCount, State) = (progress, frameCount, Kind == FileOperationKind.Open ? FileOperation.Opening : FileOperation.Saving);
        return cancel.Token;
    }

    /// <summary>261218Cl 追加: 取り消しを要求する (Saving のときだけ true。終わりは <see cref="Finish"/> で。取り消しの後に公開まで終えたら成功として扱う。D414)。
    /// 261218Cl 追加 (V3b): Opening も (読み終えても読んだものは捨てる。D469)</summary>
    public bool Cancel()
    {
        //if (State != FileOperation.Saving) return false; // 261218Cl 変更前 (V3b)
        if (State is not (FileOperation.Saving or FileOperation.Opening)) return false;
        State = FileOperation.Cancelling;
        cancel!.Cancel();
        return true;
    }

    /// <summary>261218Cl 追加: 主画面を閉じる操作。書いている間なら取り消しを要求し、閉じるのを保留して true (呼び手は閉じるのを取りやめる)。
    /// ほか (Idle・Choosing) は false (そのまま閉じてよい)</summary>
    public bool HoldClose()
    {
        if (!Busy) return false;
        CloseRequested = true;
        Cancel();
        return true;
    }

    /// <summary>261218Cl 追加: 背景の書き出しが終わった (Saving・Cancelling のときだけ。ほかは InvalidOperationException)。Idle に戻し、閉じるのを保留していたら true。
    /// 261218Cl 追加 (V3b、D465・D469): confirm なら、取り消しも閉じる保留も無い読み込みは Confirming へ (呼び手は State を見て確認を出す。ほかは Idle)</summary>
    //public bool Finish() // 261218Cl 変更前 (V3b)
    public bool Finish(bool confirm = false)
    {
        if (!Busy) throw new InvalidOperationException($"The save cannot finish in state {State}.");
        var confirming = confirm && State == FileOperation.Opening && !CloseRequested; // 261218Cl 追加 (V3b): 取り消しの後 (Cancelling) は確かめない
        cancel!.Dispose();
        //(cancel, Progress, FrameCount, State) = (null, null, 0, FileOperation.Idle); // 261218Cl 変更前 (V3b)
        (cancel, Progress, FrameCount) = (null, null, 0);
        (State, Kind) = confirming ? (FileOperation.Confirming, FileOperationKind.Open) : (FileOperation.Idle, FileOperationKind.None);
        var close = CloseRequested;
        CloseRequested = false;
        return close;
    }
}

/// <summary>261218Cl 追加 (V3a、I62-P P381・I62-D D414・D415): 保存の確認・進み具合・結果の文言 (英語。WinForms に依らない)</summary>
internal static class SandboxSaveText
{
    static readonly CultureInfo Culture = CultureInfo.InvariantCulture;

    /// <summary>261218Cl 追加: 区間の名前 (画面)</summary>
    public static string SegmentName(RunSegment segment) => segment switch
    {
        RunSegment.LowEquilibration => "low-T equilibration",
        RunSegment.LowStatistics => "low-T statistics",
        RunSegment.HighEquilibration => "high-T equilibration",
        RunSegment.HighStatistics => "high-T statistics",
        _ => segment.ToString(),
    };

    /// <summary>261218Cl 追加 (P381): 保存の確認に出す中身 (写した上限の歩 = ThroughStep・最後の配置の歩・枚数・区間ごとの枚数と実効の間隔)。
    /// 歩 0 の配置を含むか、区間の窓が空なら書かない。261218Cl 変更 (I67-D D451): 上限は「観測した歩」ではない (転記の失敗の後は観測より手前)。
    /// 観測した歩が上限と違うときだけ添え、上限が無ければ歩 0 だけ。写した時点の保持した配置全体を書く (再生の位置まででない) と添える</summary>
    public static string Summary(TrajectoryExportLayout layout)
    {
        ArgumentNullException.ThrowIfNull(layout);
        var source = layout.Source;
        var ps = source.Plan.TimeStepFs / 1000;
        var last = layout.IncludesInitial ? 0L : -1L;
        foreach (var v in layout.Windows)
            if (v.Count > 0) last = v[v.Count - 1].Step;
        var b = new StringBuilder();
        if (source.ThroughStep is { } through)
        {
            b.Append(Culture, $"Captured through step {through:N0} ({through * ps:F2} ps)");
            if (last >= 0) b.Append(Culture, $"; the last saved frame is at step {last:N0} ({last * ps:F2} ps)");
            b.Append('.');
            if (source.LastObservedStep is { } observed && observed != through) b.Append(Culture, $" The simulation was observed through step {observed:N0}.");
        }
        else b.Append("Initial configuration only.");
        b.Append("\r\n");
        b.Append(Culture, $"{layout.FrameCount:N0} {(layout.FrameCount == 1 ? "frame" : "frames")}:");
        if (layout.IncludesInitial) b.Append("\r\n  initial configuration: 1");
        foreach (var v in layout.Windows)
            if (v.Count > 0) b.Append(Culture, $"\r\n  {SegmentName(v.Segment)}: {v.Count:N0} (every {v.EffectiveStride:N0} steps)");
        b.Append("\r\nThis saves the stored frames of the current run as captured when Save was pressed (not only up to the replayed frame).");
        return b.ToString();
    }

    /// <summary>261218Cl 追加 (D415): 進み具合 (書いたフレームの数と段階)</summary>
    /// 261218Cl 追加 (V3b、I69-D D475): 読み込みは段階 (Reading・Preparing) と配置の数 (総数は progress から)
    public static string Progress(FileOperation state, TrajectoryExportProgress? progress, long frameCount)
    {
        if (state == FileOperation.Opening && progress is not null) // 261218Cl 追加 (V3b)
            return progress.Stage == TrajectoryExportStage.Preparing ? string.Create(Culture, $"Opening: preparing graphs {progress.Frames:N0} / {progress.Total:N0} frames")
                : progress.Total > 0 ? string.Create(Culture, $"Opening: reading and verifying {progress.Frames:N0} / {progress.Total:N0} frames") : "Opening: reading the manifest";
        //if (state == FileOperation.Cancelling) return "Cancelling the save..."; // 261218Cl 変更前 (I67-D: 公開を始めた後は取り消せない)
        if (state == FileOperation.Cancelling) return "Cancellation requested...";
        if (state != FileOperation.Saving || progress is null) return "";
        return progress.Stage switch
        {
            TrajectoryExportStage.Writing => string.Create(Culture, $"Saving: {progress.Frames:N0} / {frameCount:N0} frames"),
            TrajectoryExportStage.Manifest => "Saving: writing the manifest",
            TrajectoryExportStage.Publishing => "Saving: publishing the files",
            _ => "Saving: done",
        };
    }

    /// <summary>261218Cl 追加 (V3b、I69-D D475): 読み込みの失敗の知らせ (取り消し・上限の超過・表示の上限・ファイルの不足・組の不一致や未対応の版・破損・読めない、を分ける)</summary>
    public static string OpenFailure(Exception error) => error switch
    {
        OperationCanceledException => "Opening was cancelled.",
        TrajectoryManifestException { ExceedsLimit: true } or ExtxyzFormatException { ExceedsLimit: true } => $"The files exceed the reader's limits: {error.Message}",
        NotSupportedException => $"The run cannot be shown: {error.Message}",
        FileNotFoundException or DirectoryNotFoundException => $"A file is missing: {error.Message}",
        TrajectoryManifestException => $"The trajectory and its manifest do not match, or the manifest is not supported: {error.Message}",
        ExtxyzFormatException => $"The trajectory file is damaged or is not an MD Sandbox trajectory: {error.Message}",
        IOException or UnauthorizedAccessException => $"The files could not be read: {error.Message}",
        _ => $"Opening failed: {error.Message}",
    };

    /// <summary>261218Cl 追加 (多元素化 E4・E5): 計画の元素 (模型の種の順に - でつなぐ。例 Cu-Au)</summary>
    public static string Elements(StandardHeatingPlan plan) => string.Join("-", Enumerable.Range(0, plan.Model.Count).Select(k => plan.Model.SpeciesAt(k).Symbol));

    /// <summary>261219Cl 追加 (作者の目視 12-19 の指摘 3): 計画の組成式 (Ar・Cu3Au・NiAl・Ar0.7Kr0.3。固溶体は計画の B の割合。L1₂ は A3B、B2 は AB)</summary>
    public static string Formula(StandardHeatingPlan plan)
    {
        var a = plan.Model.SpeciesAt(0).Symbol;
        return plan.Lattice switch
        {
            LatticeKind.SolidSolution => string.Format(Culture, "{0}{1:0.###}{2}{3:0.###}", a, 1 - plan.FractionB, plan.Model.SpeciesAt(1).Symbol, plan.FractionB),
            LatticeKind.L12 => a + "3" + plan.Model.SpeciesAt(1).Symbol,
            LatticeKind.B2 => a + plan.Model.SpeciesAt(1).Symbol,
            _ => a,
        };
    }

    /// <summary>261218Cl 追加 (多元素化 E4・E5): 格子の名前 (FCC・FCC solid solution with 30.0% Kr・L1_2・B2)</summary>
    public static string LatticeName(StandardHeatingPlan plan) => plan.Lattice switch
    {
        LatticeKind.SolidSolution => string.Format(Culture, "FCC solid solution with {0:P1} {1}", plan.FractionB, plan.Model.SpeciesAt(1).Symbol),
        LatticeKind.L12 => "L1_2",
        LatticeKind.B2 => "B2",
        _ => "FCC",
    };

    /// <summary>261218Cl 追加 (V3b、D465・D467・D470): 開いたファイルの説明 (ファイル名・元素と原子数・Δt・温度・枚数と歩の範囲・保存しなかった区間・保存の時点の相)。
    /// discardsRun ならいまの実験を止めて捨てると添える (切り替えの確認に使う)</summary>
    public static string Describe(SavedRun run, bool discardsRun = false)
    {
        ArgumentNullException.ThrowIfNull(run);
        var (m, t, plan) = (run.Manifest, run.Timeline, run.Plan);
        var ps = plan.TimeStepFs / 1000;
        var (first, last) = (t.StepAt(0), t.StepAt(t.Count - 1));
        var b = new StringBuilder(Path.GetFileName(run.ExtxyzPath));
        //b.Append(Culture, $"\r\n{m.Species}, {m.AtomCount:N0} atoms ({plan.CellsPerEdge}x{plan.CellsPerEdge}x{plan.CellsPerEdge} FCC cells), time step {plan.TimeStepFs:G4} fs, "); // 261218Cl 変更前 (E4)
        // 261218Cl 変更 (多元素化 E4): 元素を並べ、格子の種類 (固溶体は B の割合) を添える
        //b.Append(Culture, $"\r\n{Elements(plan)}, {m.AtomCount:N0} atoms ({LatticeName(plan)}, {plan.CellsPerEdge}x{plan.CellsPerEdge}x{plan.CellsPerEdge} cells), time step {plan.TimeStepFs:G4} fs, "); // 261219Cl 変更前 (指摘 3)
        b.Append(Culture, $"\r\n{Formula(plan)}, {m.AtomCount:N0} atoms ({LatticeName(plan)}, {plan.CellsPerEdge}x{plan.CellsPerEdge}x{plan.CellsPerEdge} cells), time step {plan.TimeStepFs:G4} fs, ");
        b.Append(Culture, $"{plan.LowTemperatureK:F1} K -> {plan.HighTemperatureK:F1} K.");
        b.Append(Culture, $"\r\n{t.Count:N0} {(t.Count == 1 ? "frame" : "frames")}, step {first:N0} ({first * ps:F2} ps)");
        if (t.Count > 1) b.Append(Culture, $" to {last:N0} ({last * ps:F2} ps)");
        b.Append('.');
        var skipped = run.SkippedSegments.Select(s => SegmentName(s.Segment)).ToArray();
        if (skipped.Length > 0) b.Append("\r\nNot saved (skipped when playing): ").Append(string.Join(", ", skipped)).Append('.');
        // if (m.Phase is { } phase) b.Append(Culture, $"\r\nThe run was in {phase} when saved.");
        // 261218Cl 実機で内部の段階名がそのまま出ていたので読める名前に。I70-D D483: 実行の状態 (背景の実行のときだけある) は段階と分けて添え、
        // 観測した歩が配置の捕捉の上限より先なら添える (失敗した実験・転記の失敗が分かるように)
        if (m.Phase is not null || m.SessionState is not null)
        {
            b.Append("\r\nState when saved: ").Append(m.Phase switch
            {
                HeatingPhase.LowEquilibration => "low-T equilibration",
                HeatingPhase.LowStatistics => "low-T statistics",
                HeatingPhase.AwaitingHeating => "waiting for heating",
                HeatingPhase.HeatingPending => "heating requested",
                HeatingPhase.HighEquilibration => "high-T equilibration",
                HeatingPhase.HighStatistics => "high-T statistics",
                HeatingPhase.Completed => "completed",
                HeatingPhase.Faulted => "faulted",
                _ => "unknown stage",
            });
            if (m.SessionState is { } state)
                b.Append(" (run ").Append(state switch
                {
                    SessionState.Created => "not started",
                    SessionState.Running => "running",
                    SessionState.Paused => "paused",
                    SessionState.Waiting => "waiting",
                    SessionState.Faulted => "failed",
                    _ => "stopped",
                }).Append(')');
            b.Append('.');
        }
        if (m.ThroughStep is { } captured && m.LastObservedStep is { } observed && observed != captured)
            b.Append(Culture, $"\r\nFrames were captured through step {captured:N0}; the run was observed through step {observed:N0}.");
        else if (m.ThroughStep is null && m.LastObservedStep is { } seen and > 0) // 261218Cl 追加 (I71-D D492): 配置を 1 歩も写せなかった (歩 0 だけ)
            b.Append(Culture, $"\r\nOnly the initial configuration was captured; the run was observed through step {seen:N0}.");
        if (discardsRun) b.Append("\r\n\r\nOpening it stops and discards the current run. Save the run first if you need it.");
        return b.ToString();
    }

    /// <summary>261218Cl 追加 (D414): 保存の結果。published が null でなければ成功 (取り消しの要求の後でも)。
    /// 失敗・取り消しでは、Publish が例外の Data に載せたパス (<see cref="TrajectoryExportFiles.LeftPathsKey"/>) を示す (自動で消さない)。
    /// 261218Cl 変更 (I67-D D450): 載るのは公開・片付けを試みた名前で、いまの存在・所有者は保証しない (別の処理が入れ替えた場合もある。I53-D D304) ので、確かめてから消すよう促す</summary>
    public static (string Text, bool Saved) Outcome(TrajectoryExportPublished? published, Exception? error)
    {
        if (published is not null)
            return (string.Create(Culture, $"Saved {published.Extxyz.FrameCount:N0} {(published.Extxyz.FrameCount == 1 ? "frame" : "frames")}.\r\n{published.ExtxyzPath}\r\n{published.ManifestPath}"), true); // 単数 (I68-D D461)
        var b = new StringBuilder(error is OperationCanceledException ? "The save was cancelled." : $"The save failed: {error?.Message}");
        if (error?.Data[TrajectoryExportFiles.LeftPathsKey] is string[] { Length: > 0 } left)
        {
            //b.Append("\r\nThese files were left behind and have not been deleted:"); // 261218Cl 変更前 (I67-D D450)
            b.Append("\r\nCheck the following paths. Files may remain there or may have been replaced by another operation. Verify their contents before deleting anything:");
            foreach (var path in left) b.Append("\r\n  ").Append(path);
        }
        return (b.ToString(), false);
    }
}
