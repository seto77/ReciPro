#nullable enable
using Crystallography.MD.Execution;
using Crystallography.MD.Runs;

namespace ReciPro.MDSimulation.Presentation;

/// <summary>261218Cl 追加 (D364、codex2 I65-D D433): 再生の状態から Controller への更新の要求 (<see cref="ReplayState.TakeChanges"/> で取り出すまで貯める)。
/// RecomputeScene = 3D の配置と説明を作り直す、RefreshBar = 再生の操作欄を直す、
/// Cleanup = 再生を解除した後片付け (グラフの縦線を消し、Sandbox の注記を <see cref="ReplayState.Error"/> にし、トラックバーのドラッグを終える。一度だけ)</summary>
internal readonly record struct ReplayChanges(bool RecomputeScene, bool RefreshBar, bool Cleanup);

/// <summary>261218Cl 追加 (D364、設計書 §8.15、codex2 I57-D D364・I65-D D432〜D436): 3D の再生の状態 (WinForms・GL・タイマーに依らない。UI のスレッドだけで使う)。
/// MDViewerController から、時計 (<see cref="ReplayCursor"/>)・表 (<see cref="ReplayTimeline"/>)・表示する配置の番号・ドラッグの保留・注記・失敗の理由を移した (振る舞いは変えない)。
/// 時刻 now は呼び手が単調な時計の秒で渡し、1 つの操作の中では同じ時刻を使う。GL の可否・描けるかも呼び手が操作のたびに渡す (直前の Tick の値に頼らない。D436)。
/// 表の交換と表示する番号の確定は <see cref="Update"/> 1 つで行い、外から見える状態はいつも同じ表の番号 (旧表の番号を新表で引かない。D426・D432)。
/// 不変条件: Live なら <see cref="Index"/> = −1。<see cref="Timeline"/> と <see cref="TimelineSnapshot"/> は同じ Snapshot から。
/// グラフのドラッグの保留の時刻は最新の表で、トラックバーの番号はドラッグを始めた時点の表で解く (D379・D406)。
/// 更新の要求はイベントにせず貯め、呼び手が UI を触る前に <see cref="TakeChanges"/> で取り出す (後片付けの UI からの呼び戻しが足した要求を消さない。D433)。
/// 解除の種類: <see cref="Live"/> (表を保ち、理由を消す)・<see cref="Stop"/> (表を保ち、理由を残す)・表を作れない (表を捨て、次に作れるまで理由を残す)・
/// <see cref="FailBar"/> (リセットまで再生しない)・<see cref="Clear"/> (表も理由も捨てる。速さは保つ)。D435。
/// 261218Cl 追加 (V3b、設計書 §8.15、codex2 I69-D D463・D466・D470): 保存したファイルの表示 (<see cref="OpenFile"/> → <see cref="UpdateFile"/>)。File では Live に戻らない
/// (表は 1 枚以上、番号はいつも表の中、Mode は Paused か Playing。GL が使えない・描けない・再生の失敗・操作欄の失敗では一時停止して理由を出す。1 枚だけでも表示する)。
/// 表示元の交換は必ず <see cref="Clear"/> → (Controller が後片付け) → <see cref="OpenFile"/> の順 (D466)</summary>
internal sealed class ReplayState(double timeStepFs)
{
    readonly ReplayCursor cursor = new();
    ReplayTimeline? dragTimeline; // トラックバーのドラッグを始めた時点の表 (D379)
    ConfigurationFrame? frame; // 前に解いた配置 (替わったら 3D の作り直しを求める。描画の成否は Controller が持つ。D434)
    double? pendingSeekPs; // グラフの縦線のドラッグで最後に求めた時刻 (ps)。次の Update・位置を基準にする操作の前に 1 回だけ適用する (I62-D D407)
    bool timelineFailed; // 直前の Snapshot で表を作れなかった (作れたら Error を消す。I60-D D393)
    bool? lastGLUsable; // 前の Update の GL の可否 (替わったら操作欄を直す。I60-D D392)
    Guid seenRunId;
    long seenNumber = -1; // 前の Update の Snapshot (替わったら表を作り直す。D370)
    bool recompute, refresh, cleanup;
    long? fileBeforeHeating; // 261218Cl 追加 (V3b、D470): ファイルの加熱の直前の番号

    /// <summary>261218Cl 追加 (V3b): 保存したファイルを表示している (<see cref="OpenFile"/> から <see cref="Clear"/> まで)</summary>
    public bool IsFile { get; private set; }

    /// <summary>261218Cl 追加</summary>
    public ReplayMode Mode => cursor.Mode;

    /// <summary>261218Cl 追加: 再生の速さ (ps/s。<see cref="Clear"/> でも保つ。D435)</summary>
    public double SpeedPsPerSecond => cursor.SpeedPsPerSecond;

    /// <summary>261218Cl 追加: 最新の Snapshot の表 (無ければ null)</summary>
    public ReplayTimeline? Timeline { get; private set; }

    /// <summary>261218Cl 追加: 表を作った Snapshot (熱力学の標本・区間の結果もここから。D370)</summary>
    public SessionSnapshot? TimelineSnapshot { get; private set; }

    /// <summary>261218Cl 追加: 表示する配置の番号 (Live は −1)</summary>
    public long Index { get; private set; } = -1;

    /// <summary>261218Cl 追加: 表示する配置の歩 (Live・番号が無ければ null)</summary>
    public long? ShownStep => Mode != ReplayMode.Live && Timeline is { } t && Index >= 0 && Index < t.Count ? t.StepAt(Index) : null;

    /// <summary>261218Cl 追加: 間引きの知らせ (次の操作で消す)</summary>
    public string Note { get; private set; } = "";

    /// <summary>261218Cl 追加 (I60-D D393・I60-P P353): 再生を止めた失敗の理由 (Live に戻った後も出す。次の再生の操作・<see cref="Clear"/> で消す)</summary>
    public string Error { get; private set; } = "";

    /// <summary>261218Cl 追加 (I61-D D400): 再生の操作欄の更新が失敗した (<see cref="Clear"/> まで再生しない)</summary>
    public bool BarFailed { get; private set; }

    /// <summary>261218Cl 追加: グラフのドラッグの時刻を保留しているか</summary>
    public bool HasPendingSeek => pendingSeekPs is not null;

    /// <summary>261218Cl 追加 (D433): 貯めた更新の要求を取り出して空にする</summary>
    public ReplayChanges TakeChanges()
    {
        var changes = new ReplayChanges(recompute, refresh, cleanup);
        (recompute, refresh, cleanup) = (false, false, false);
        return changes;
    }

    /// <summary>261218Cl 追加 (D432): 実験がある間の Tick ごとに 1 回。順に、GL の可否の変化 → 新しい Snapshot なら表を作り直す (一時停止中の間引きの知らせ) →
    /// 描けなければ一時停止 (配置が同じでも説明を Paused に。D390) → 表が空か GL が使えなければ解除 → 保留したドラッグを最新の表で → 時計から表示する番号を解く。
    /// 再生だけの失敗は <see cref="Stop"/> へ (計算は止めない)</summary>
    public void Update(SessionSnapshot snapshot, double now, bool glUsable, bool canRender)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        if (IsFile) throw new InvalidOperationException("A file is shown; clear the replay before following a run."); // 261218Cl 追加 (V3b)
        if (glUsable != lastGLUsable) (lastGLUsable, refresh) = (glUsable, true);
        if (snapshot.RunId != seenRunId || snapshot.Number != seenNumber)
        {
            (seenRunId, seenNumber) = (snapshot.RunId, snapshot.Number);
            Rebuild(snapshot, now);
        }
        if (Mode == ReplayMode.Playing && !canRender && Timeline is { } playing)
        {
            cursor.Pause(playing, now);
            (recompute, refresh) = (true, true);
        }
        if (Mode != ReplayMode.Live && (Timeline is not { Count: > 0 } || !glUsable)) Stop();
        FlushPendingSeek(now, glUsable);
        //if (Mode == ReplayMode.Live) return; // 261218Cl 変更前 (V3b: 番号を解く処理を File と共用するため ResolveShown へ移した。中身は同じ)
        //try
        //{
        //    var mode = Mode;
        //    var index = cursor.Resolve(Timeline!, now);
        //    if (Mode != mode) recompute = true; // 終わりで一時停止 (配置が同じでも説明を Paused に。I60-D D390)
        //    if (Mode != mode || index != Index) refresh = true;
        //    var f = Timeline![index].Frame;
        //    if (!ReferenceEquals(f, frame)) recompute = true;
        //    (Index, frame) = (index, f);
        //}
        //catch (Exception ex)
        //{
        //    Stop($"Replay stopped after an error: {ex.Message}");
        //}
        ResolveShown(now);
    }

    /// <summary>261218Cl 追加 (V3b、Update から移した): 時計から表示する番号を解く (Live なら何もしない)。再生だけの失敗は <see cref="Stop"/> へ</summary>
    void ResolveShown(double now)
    {
        if (Mode == ReplayMode.Live) return;
        try
        {
            var mode = Mode;
            var index = cursor.Resolve(Timeline!, now);
            if (Mode != mode) recompute = true; // 終わりで一時停止 (配置が同じでも説明を Paused に。I60-D D390)
            if (Mode != mode || index != Index) refresh = true;
            var f = Timeline![index].Frame;
            if (!ReferenceEquals(f, frame)) recompute = true;
            (Index, frame) = (index, f);
        }
        catch (Exception ex)
        {
            Stop($"Replay stopped after an error: {ex.Message}");
        }
    }

    /// <summary>261218Cl 追加 (V3b、I69-D D463・D466・D470): 保存したファイルの表を表示する (先に <see cref="Clear"/> しておくこと。表示中なら InvalidOperationException)。
    /// 先頭の配置で一時停止する (I62-D D411)。beforeHeatingIndex は加熱の直前の番号 (無ければ null)</summary>
    public void OpenFile(ReplayTimeline timeline, long? beforeHeatingIndex = null)
    {
        ArgumentNullException.ThrowIfNull(timeline);
        if (timeline.Count < 1) throw new ArgumentException("The file holds no frames.", nameof(timeline));
        if (beforeHeatingIndex is { } h && (h < 0 || h >= timeline.Count)) throw new ArgumentOutOfRangeException(nameof(beforeHeatingIndex), h, $"The file holds {timeline.Count} frames.");
        if (IsFile || Timeline is not null) throw new InvalidOperationException("Clear the replay before opening a file.");
        cursor.Seek(timeline.StepAt(0));
        (Timeline, TimelineSnapshot, IsFile, fileBeforeHeating) = (timeline, null, true, beforeHeatingIndex);
        (Index, frame) = (0, timeline[0].Frame);
        (recompute, refresh) = (true, true);
    }

    /// <summary>261218Cl 追加 (V3b、I69-D D463): File の Tick ごとに 1 回 (<see cref="Update"/> の代わり)。GL の可否の変化 → GL が使えないか描けなければ一時停止 →
    /// 保留したドラッグ → 時計から表示する番号を解く。Live には戻らない</summary>
    public void UpdateFile(double now, bool glUsable, bool canRender)
    {
        if (!IsFile) throw new InvalidOperationException("No file is shown.");
        if (glUsable != lastGLUsable) (lastGLUsable, refresh) = (glUsable, true);
        if (Mode == ReplayMode.Playing && !(canRender && glUsable))
        {
            cursor.Pause(Timeline!, now);
            (recompute, refresh) = (true, true);
        }
        FlushPendingSeek(now, glUsable);
        ResolveShown(now);
    }

    /// <summary>Snapshot の配置の窓から表を作り直す (V2、D370〜D372・P331)。一時停止中に、同じ位置を旧表と新表で引いて旧表の歩が新表で消えた (前へ戻った) ら知らせる
    /// (位置は歩で保つので時計は替えない。I60-D D391・I60-P P350)。表を作れなければ再生を解除して Live を続ける (I60-D D393)</summary>
    void Rebuild(SessionSnapshot snapshot, double now)
    {
        ReplayTimeline next;
        try
        {
            next = ReplayTimeline.FromSnapshot(snapshot, timeStepFs);
        }
        catch (Exception ex)
        {
            (Timeline, TimelineSnapshot, timelineFailed) = (null, null, true);
            Stop($"Replay is not available: {ex.Message}");
            return;
        }
        if (timelineFailed) (timelineFailed, Error, recompute) = (false, "", true);
        var before = Mode == ReplayMode.Paused && Timeline is { Count: > 0 } previous && previous.RunId == next.RunId ? previous.StepAt(cursor.Resolve(previous, now)) : (long?)null;
        (Timeline, TimelineSnapshot, refresh) = (next, snapshot, true);
        if (Mode == ReplayMode.Live) return;
        recompute = true; // 楕円体の出典・熱力学の標本・間隔の説明が替わり得る
        if (before is { } b && next.Count > 0 && next.StepAt(cursor.Resolve(next, now)) is var shown && shown < b)
            Note = $"Stored frames were thinned: showing step {shown:N0} instead of {b:N0}.";
    }

    /// <summary>261218Cl 追加 (I60-D D392・D393・I60-P P352・P353): 再生を解除して Live へ (位置・ドラッグ・保留を捨て、後片付けを求める。表は保つ)。
    /// reason が空でなければ、失敗の理由として Live の説明と Sandbox の注記に出す</summary>
    public void Stop(string reason = "")
    {
        if (IsFile) // 261218Cl 追加 (V3b、I69-D D463): File では、いまの配置で一時停止して理由を出す (Live に戻らない。縦線は残す)
        {
            Index = Math.Clamp(Index, 0, Timeline!.Count - 1);
            cursor.Seek(Timeline.StepAt(Index));
            (frame, dragTimeline, Error, pendingSeekPs) = (Timeline[Index].Frame, null, reason, null);
            (recompute, refresh) = (true, true);
            return;
        }
        cursor.GoLive();
        (Index, frame, dragTimeline, Error, pendingSeekPs) = (-1, null, null, reason, null);
        (recompute, refresh, cleanup) = (true, true, true);
    }

    /// <summary>261218Cl 追加 (I61-D D400): 再生の操作欄の更新が失敗した。再生を止め、<see cref="Clear"/> まで再生しない (表が正常に戻っても解かない。D435)</summary>
    public void FailBar(string reason)
    {
        BarFailed = true;
        Stop(reason);
    }

    /// <summary>261218Cl 追加 (V2、D376): リセット。再生を解除して表・位置・注記・理由・失敗を捨て、後片付けを求める (速さは保つ。D435)</summary>
    public void Clear()
    {
        cursor.GoLive();
        (Timeline, TimelineSnapshot, frame, Index, Note, dragTimeline, pendingSeekPs) = (null, null, null, -1, "", null, null);
        (IsFile, fileBeforeHeating, lastGLUsable) = (false, null, null); // 261218Cl 追加 (V3b)
        (Error, timelineFailed, BarFailed) = ("", false, false);
        (seenRunId, seenNumber) = (Guid.Empty, -1);
        (refresh, cleanup) = (true, true);
    }

    /// <summary>261218Cl 追加: 再生と一時停止の切り替え (保留したドラッグの位置から。I63-D D427)。終わりを越えていれば最後の配置で止める (I60-D D389)</summary>
    public void PlayPause(double now, bool glUsable)
    {
        FlushPendingSeek(now, glUsable);
        if (Timeline is not { Count: >= 2 } t || !glUsable || BarFailed) return;
        if (Mode == ReplayMode.Playing) cursor.Pause(t, now);
        else cursor.Play(t, now);
        AfterOperation(now);
    }

    /// <summary>261218Cl 追加 (P343): Live へ (表を保ち、注記・理由・保留を消す)。替わったら true (呼び手は手元のフレームで Live の値を描き直す)</summary>
    public bool Live()
    {
        //if (Mode == ReplayMode.Live) return false; // 261218Cl 変更前 (V3b)
        if (Mode == ReplayMode.Live || IsFile) return false; // 261218Cl 変更 (V3b、D463): File には Live が無い
        cursor.GoLive();
        (Index, frame, pendingSeekPs, Note, Error) = (-1, null, null, "", "");
        (recompute, refresh) = (true, true);
        return true;
    }

    /// <summary>261218Cl 追加: 1 枚送り (delta = ±1)。保留したドラッグの位置の次へ (I63-D D427)。Live からは最後の配置を基準に</summary>
    public void Step(int delta, double now, bool glUsable)
    {
        FlushPendingSeek(now, glUsable);
        if (Timeline is not { Count: >= 2 } t) return;
        var from = Mode == ReplayMode.Live ? t.Count - 1 : Index;
        Seek(t, Math.Clamp(from + delta, 0, t.Count - 1), now, glUsable);
    }

    /// <summary>261218Cl 追加 (P328): 加熱の直前 (表を作った Snapshot の HeatAppliedAtStep − 1 以下の最後の配置) へ。位置を直接選ぶので古いドラッグの保留は捨てる (I63-D D427)</summary>
    public void BeforeHeating(double now, bool glUsable)
    {
        pendingSeekPs = null;
        if (IsFile) // 261218Cl 追加 (V3b、D470): 加熱の確定の前後に低温・高温の配置があるときだけ (SavedRun.BeforeHeatingIndex)
        {
            if (Timeline is { Count: >= 2 } file && fileBeforeHeating is { } fh) Seek(file, fh, now, glUsable);
            return;
        }
        if (Timeline is not { Count: >= 2 } t || TimelineSnapshot?.Progress?.HeatAppliedAtStep is not { } h) return;
        var i = t.IndexAtOrBefore(h - 1);
        if (i >= 0) Seek(t, i, now, glUsable);
    }

    /// <summary>261218Cl 追加 (D379): トラックバーの番号へ。ドラッグの間は始めた時点の表で番号を歩にする。古いドラッグの保留は捨てる</summary>
    public void SeekIndex(int index, double now, bool glUsable)
    {
        pendingSeekPs = null;
        if ((dragTimeline ?? Timeline) is not { Count: >= 2 } t) return;
        Seek(t, Math.Clamp(index, 0, t.Count - 1), now, glUsable);
    }

    /// <summary>261218Cl 追加 (I62-D D406・D407・I62-P P368): グラフの縦線のドラッグの時刻 ps (歩 0 から) を控える (次の Update か、位置を基準にする操作の前に最も近い配置へ)。
    /// 番号でなく時刻なので、ドラッグの間に表が間引かれても位置はずれない。縦線は再生の間だけ出るので、Live では何もしない</summary>
    public void SeekTime(double ps)
    {
        if (Mode == ReplayMode.Live || !double.IsFinite(ps)) return;
        pendingSeekPs = ps;
    }

    /// <summary>261218Cl 追加 (I62-D D406・I62-P P368): グラフの縦線をつかんだ。再生中なら、その時点で一時停止する</summary>
    public void GrabGraph(double now)
    {
        if (Mode != ReplayMode.Playing || Timeline is not { } t || BarFailed) return;
        cursor.Pause(t, now);
        AfterOperation(now);
    }

    /// <summary>261218Cl 追加 (D379): トラックバーのドラッグの始まりと終わり</summary>
    public void Track(bool dragging) => (dragTimeline, refresh) = (dragging ? Timeline : null, true);

    /// <summary>261218Cl 追加: 再生の速さ (ps/s。正で有限)。保留したドラッグの位置から (I63-D D427)。終わりを越えていれば最後の配置で止める (I60-D D389)</summary>
    public void SetSpeed(double psPerSecond, double now, bool glUsable)
    {
        FlushPendingSeek(now, glUsable);
        var mode = Mode;
        cursor.SetSpeed(psPerSecond, Timeline, now);
        if (Mode != mode) recompute = true;
        refresh = true;
    }

    /// <summary>保留したドラッグの時刻を、いまの表で最も近い配置へ (I62-P P367・I62-D D408)。同じ配置でも作り直す (I63-D D426・I63-P P386・P387)</summary>
    void FlushPendingSeek(double now, bool glUsable)
    {
        if (pendingSeekPs is not { } ps) return;
        pendingSeekPs = null;
        //if (Timeline is not { Count: >= 2 } t || Mode == ReplayMode.Live) return; // 261218Cl 変更前 (I70)
        if (Timeline is not { Count: >= 2 } t || Mode == ReplayMode.Live)
        {
            recompute |= Mode != ReplayMode.Live; // 261218Cl 追加 (I70-D D481): 動かせない (1 枚など) ドラッグも、縦線を表示している配置へ戻させる
            return;
        }
        Seek(t, t.IndexNearestTime(ps), now, glUsable);
    }

    /// <summary>表 t の index 番目の歩で一時停止する。ドラッグを始めた時点の表で選んだ歩が、いまの表で間引かれていたら知らせる (I60-P P350)</summary>
    void Seek(ReplayTimeline t, long index, double now, bool glUsable)
    {
        //if (!glUsable || BarFailed) return; // 261218Cl 変更前 (I70)
        if (!glUsable || BarFailed)
        {
            recompute = true; // 261218Cl 追加 (I70-D D481): 拒んだ操作も、縦線を表示している配置へ戻させる (ドラッグの途中で GL が失敗した場合も)
            return;
        }
        var step = t.StepAt(index);
        cursor.Seek(step);
        AfterOperation(now);
        if (Index >= 0 && Timeline is { } current && current.StepAt(Index) is var shown && shown < step)
            Note = $"Stored frames were thinned: showing step {shown:N0} instead of {step:N0}.";
    }

    /// <summary>操作の後: 注記と理由を消し、表示する番号を直ちに決め、配置と操作欄の作り直しを求める</summary>
    void AfterOperation(double now)
    {
        (Note, Error) = ("", "");
        Index = Mode == ReplayMode.Live || Timeline is null ? -1 : cursor.Resolve(Timeline, now);
        frame = Index >= 0 ? Timeline![Index].Frame : null;
        (recompute, refresh) = (true, true);
    }
}
