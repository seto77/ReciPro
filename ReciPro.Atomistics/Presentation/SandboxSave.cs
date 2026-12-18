using System.Globalization;
using System.Text;
using ReciPro.Atomistics.Export;
using ReciPro.Atomistics.Runs;

namespace ReciPro.Atomistics.Presentation;

/// <summary>261218Cl 追加 (V3a、設計書 §8.15、codex2 I62-D D411・D414): ファイルの操作の軸 (表示元・再生とは別)。
/// Idle = 何もしていない、Choosing = 保存の内容を写し、名前を選び、確認している (窓のダイアログの間)、Saving = 背景で書いている、Cancelling = 取り消しを要求して終わりを待っている</summary>
internal enum FileOperation
{
    Idle,
    Choosing,
    Saving,
    Cancelling,
}

/// <summary>261218Cl 追加 (V3a、I62-D D414・D415、P381): 保存の操作 (同時に 1 件。WinForms に依らない)。
/// 状態の移り方: Idle →(<see cref="TryChoose"/>) Choosing →(<see cref="Begin"/>) Saving →(<see cref="Cancel"/>) Cancelling →(<see cref="Finish"/>) Idle。
/// Choosing からは <see cref="Abandon"/> で Idle に戻る。Saving から直接 <see cref="Finish"/> してもよい。
/// 主画面を閉じる操作は <see cref="HoldClose"/> で、書いている間なら取り消しを要求して閉じるのを保留する (UI のスレッドで待たない。終わりの <see cref="Finish"/> が閉じ直すかを返す)</summary>
internal sealed class SaveOperation
{
    CancellationTokenSource? cancel;

    /// <summary>261218Cl 追加</summary>
    public FileOperation State { get; private set; }

    /// <summary>261218Cl 追加: 書いている保存の進み具合 (Saving・Cancelling の間だけ)</summary>
    public TrajectoryExportProgress? Progress { get; private set; }

    /// <summary>261218Cl 追加: 書いている保存のフレームの総数 (Saving・Cancelling の間だけ意味がある)</summary>
    public long FrameCount { get; private set; }

    /// <summary>261218Cl 追加: 主画面を閉じるのを保留している</summary>
    public bool CloseRequested { get; private set; }

    /// <summary>261218Cl 追加: 書いている間 (Saving・Cancelling)</summary>
    public bool Busy => State is FileOperation.Saving or FileOperation.Cancelling;

    /// <summary>261218Cl 追加: 保存を始めてよければ Choosing にして true (ほかの操作の間は false)</summary>
    public bool TryChoose()
    {
        if (State != FileOperation.Idle) return false;
        State = FileOperation.Choosing;
        return true;
    }

    /// <summary>261218Cl 追加: 名前を選ばなかった・確認で取りやめた・写せなかった (Choosing のときだけ Idle に戻す)</summary>
    public void Abandon()
    {
        if (State == FileOperation.Choosing) State = FileOperation.Idle;
    }

    /// <summary>261218Cl 追加: 書き始める (Choosing のときだけ。ほかは InvalidOperationException)。返す取り消しの印を背景の書き出しに渡す</summary>
    public CancellationToken Begin(TrajectoryExportProgress progress, long frameCount)
    {
        ArgumentNullException.ThrowIfNull(progress);
        if (State != FileOperation.Choosing) throw new InvalidOperationException($"The save cannot begin in state {State}.");
        cancel = new CancellationTokenSource();
        (Progress, FrameCount, State) = (progress, frameCount, FileOperation.Saving);
        return cancel.Token;
    }

    /// <summary>261218Cl 追加: 取り消しを要求する (Saving のときだけ true。終わりは <see cref="Finish"/> で。取り消しの後に公開まで終えたら成功として扱う。D414)</summary>
    public bool Cancel()
    {
        if (State != FileOperation.Saving) return false;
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

    /// <summary>261218Cl 追加: 背景の書き出しが終わった (Saving・Cancelling のときだけ。ほかは InvalidOperationException)。Idle に戻し、閉じるのを保留していたら true</summary>
    public bool Finish()
    {
        if (!Busy) throw new InvalidOperationException($"The save cannot finish in state {State}.");
        cancel!.Dispose();
        (cancel, Progress, FrameCount, State) = (null, null, 0, FileOperation.Idle);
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
    public static string Progress(FileOperation state, TrajectoryExportProgress? progress, long frameCount)
    {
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
