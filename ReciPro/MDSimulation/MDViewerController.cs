#nullable enable
using System;
using System.Drawing;
using System.Linq;
using ReciPro.Atomistics.Execution;
using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Runs;

namespace ReciPro.MDSimulation;

/// <summary>261217Cl 追加 (MD Sandbox の試作 V1a、codex2 I54-D D300〜D304・I54-P P256・P260・P269・P270・P272): 背景実行 (<see cref="MdSession"/>) の唯一の持ち主。
/// UI のスレッドのタイマー 1 本 (33 ms) で、フレームを取り (<see cref="MdSession.TryAcquireFrame"/> を呼ぶのはここだけ)、同じフレームを数値の欄と 3D の窓へ渡す。
/// フレームは次の取得までの借り物: Tick の中で読み終え、表示の位置は自前の配列へ写す (フレームそのものを保持しない・非同期に渡さない。D300・P270)。
/// 新着が無くても、倍率の変更・3D の窓の再表示では、いま手元にあるフレームで描き直す (D301・P269)。
/// 数値の欄 (歩・T・P・a・K/N・U/N・瞬間の RMS・距離) はフレームから、状態・グラフ・区間の結果は Snapshot から (同じ RunId でも同じ歩とは限らない。D303・P260)。
/// 表示の位置の基準は歩 0 の計画の FCC (UI が最初に受け取ったフレームではない。D304・P256)。
/// リセットは停止を要求して、終わりをタイマーで確かめてから (Stop(0))、破棄して新しい実験に (UI を固めない。D302・P272)。
/// I55 の直し: Snapshot を先に読み、低温の ā が替わったら数値とシーンの両方を描き直す (D323・P276)。表示の例外ではタイマーを止めず、表示だけを止めて計算の一時停止を要求し、
/// 停止の確認とリセットは続ける (D318・P278)。GL の描画の失敗は 3D の窓だけを無効にする (D321)。Sandbox の窓が隠れている間は、Running の Snapshot を見るたびに
/// 一時停止を要求する (× の時点の Snapshot は古く、適用待ちの開始・再開・加熱を取りこぼすため。加熱待ちの Waiting は Paused に変えない。D319・P277)。
/// 窓が破棄されていたら (FormBase の終了の経路) 後片付けをして止まる (D320・P289)。
/// 261217Cl 追加 (V1b、codex2 I56-D D335〜D348・I56-P P292〜P309):
/// ・選択 (A・B) は表示の概念で、Controller が原子の ID (0 始まり) で持つ (開始の前・走行中・停止中も替えられる。A ≠ B、B に A を指せば入れ替え)。替えたら表示の DisplayCoordinates を
///   その対で作り直す (瞬間の距離 = いまのセルの最小像、表示の設定に依らない)。統計の対 (ObservationPlan) は開始の時点の選択で作り、実験の間は替えない (D338・P292)。リセットの後も選択は保つ。
/// ・表示の設定 (倍率・周期像・重心の追従・楕円体) は実験の状態を変えない。替えたら手元のフレームで描き直す。
/// ・楕円体の出典は最新の統計の区間の確定した版 (CompletedResults の最後の LowStatistics・HighStatistics)。その版に原子の表が無ければ古い版へ戻らず「無い」とする (D341・P307)。
///   中心 = 表示の位置 + m·H(t)·(μᵢ − d′ᵢ) (球と同じ周期像。P297)、形 = m²·H(t)·Cᵢ·H(t)ᵀ の 50 % (P299)。
/// ・加熱・延長の要求は番号を覚え、その記録が Snapshot に現れるまで両方の釦を止める (D347・P308)。0 (受け付けなし) なら待たない</summary>
internal sealed class MDViewerController : IDisposable
{
    readonly StandardHeatingPlan plan = new();
    //readonly ObservationPlan observation; // 261217Cl 変更前 (V1b: 統計の対は開始の時点の選択で作る)
    //readonly DisplayCoordinates display; // 261217Cl 変更前 (V1b: 選択で作り直す)
    DisplayCoordinates display;
    ObservationPlan? statistics; // 261217Cl 追加 (V1b): 実行中の実験の観測の条件 (開始の時点の選択。リセットで null)
    readonly LatticeConfiguration initial;
    readonly double[] px, py, pz;
    readonly int[] zeroImages;
    readonly FormMDSimulation form;
    readonly FormMDViewer viewer;
    readonly System.Windows.Forms.Timer timer = new() { Interval = 33 };
    MdSession? session, stopping;
    long lastSnapshot = -1, pausedForHiddenAt = -1;
    bool valuesDirty = true, sceneDirty = true, graphsDirty = true, busy, disposed;
    Cell? displayedCell;
    double? lowLatticeConstantA;
    Exception? displayError;
    long pendingRequest; // 261217Cl 追加 (V1b、D347): 結果を待っている加熱・延長の要求の番号 (0 = 無し)
    IntervalResult? ellipsoidSource; // 261217Cl 追加 (V1b、D341): 楕円体の出典 (最新の統計の区間の確定した版)
    FormMDViewer.EllipsoidShape? ellipsoidA, ellipsoidB; // 261217Cl 追加 (V1b): いまの表示の楕円体
    string ellipsoidNote = ""; // 261217Cl 追加 (V1b): 楕円体の出典・描けない理由
    long displayedStep; // 261217Cl 追加 (V1b): いま表示している歩 (画像の説明)
    double? displayedTargetK; // 261217Cl 追加 (V1b、I57-P P323): いま表示している歩の目標温度 (初期の配置は null)

    /// <summary>261217Cl 追加</summary>
    public MDViewerController()
    {
        //observation = new ObservationPlan(plan.CellsPerEdge); // 261217Cl 変更前 (V1b)
        //display = DisplayCoordinates.ForPlan(plan, observation);
        var defaults = new ObservationPlan(plan.CellsPerEdge); // 既定の対 (原子 0 と最近接の nc)
        (SelectedA, SelectedB) = (defaults.PairA, defaults.PairB);
        display = DisplayCoordinates.ForPlan(plan, defaults);
        initial = FccLattice.Build(plan.LatticeConstantA, plan.CellsPerEdge, plan.CellsPerEdge, plan.CellsPerEdge);
        var n = plan.AtomCount;
        (px, py, pz, zeroImages) = (new double[n], new double[n], new double[n], new int[n]);
        //form = new FormMDSimulation(this, plan, observation); // 261217Cl 変更前 (V1b: 対は Controller から読む)
        form = new FormMDSimulation(this, plan);
        //viewer = new FormMDViewer(this, n, observation.PairA, observation.PairB, plan.LatticeConstantA * plan.CellsPerEdge); // 261217Cl 変更前 (V1b)
        viewer = new FormMDViewer(this, n, plan.LatticeConstantA * plan.CellsPerEdge);
        timer.Tick += (_, _) => Tick();
        timer.Start();
    }

    /// <summary>261217Cl 追加: 表示の倍率 (表示だけ。物理量・標本・保存に影響しない)</summary>
    public double Magnification { get; private set; } = 2;

    /// <summary>261217Cl 追加 (V1b): 周期像の表示 (既定は格子点の近く)</summary>
    public PeriodicDisplay Periodic { get; private set; } = PeriodicDisplay.NearLatticePoint;

    /// <summary>261217Cl 追加 (V1b): 重心の並進を除いて表示するか (既定は除く)</summary>
    public bool FollowCenterOfMass { get; private set; } = true;

    /// <summary>261217Cl 追加 (V1b): 選んだ 2 原子の楕円体を出すか (既定は出さない)</summary>
    public bool ShowEllipsoids { get; private set; }

    /// <summary>261217Cl 追加 (V1b): 選んだ原子 A・B の ID (0 始まり。画面と書き出しは 1 始まり)</summary>
    public int SelectedA { get; private set; }

    /// <summary>261217Cl 追加 (V1b)</summary>
    public int SelectedB { get; private set; }

    /// <summary>261217Cl 追加 (V1b): 統計の対 (実験の間は開始の時点の選択、実験が無ければいまの選択 = 次の開始で固定する対)</summary>
    public (int A, int B) StatisticsPair => statistics is { } s ? (s.PairA, s.PairB) : (SelectedA, SelectedB);

    /// <summary>261217Cl 追加 (V1b): 統計の対が実験で固定されているか</summary>
    public bool StatisticsPairFixed => statistics is not null;

    /// <summary>261217Cl 追加 (V1b): 加熱・延長の要求の結果を待っているか (その間は両方の釦を止める)</summary>
    public bool RequestPending => pendingRequest > 0;

    /// <summary>261217Cl 追加 (V1b、I57-D D361): 待っていた加熱・延長の要求が却下されたときの記録 (次の要求・リセットで消す)。
    /// 後の別の操作の記録に隠れないよう、要求の番号で拾ったものを持つ</summary>
    public SessionCommandRecord? RejectedRequest { get; private set; }

    /// <summary>261217Cl 追加 (V1b): 延長 1 回の歩数</summary>
    public long ExtensionSteps => plan.ExtensionSteps;

    /// <summary>261217Cl 追加: 反射のグラフを区間の始めからの累積にするか (false なら直近 50 構造標本の移動窓)</summary>
    public bool CumulativeReflections { get; private set; }

    /// <summary>261217Cl 追加 (V1b): グラフに区間の推定値 (平均と ±1 SE の線) を出すか</summary>
    public bool ShowIntervalEstimates { get; private set; } = true;

    /// <summary>261217Cl 追加: 実行中の実験があるか (リセットの途中は false)</summary>
    public bool HasSession => session is not null;

    /// <summary>261217Cl 追加: リセットの途中か</summary>
    public bool Resetting => stopping is not null;

    /// <summary>261217Cl 追加 (I55-D D318): 表示が例外で止まっているか (リセットで解除)</summary>
    public bool DisplayFailed => displayError is not null;

    /// <summary>261217Cl 追加 (V1b): 3D の窓の下の欄と画像の説明に使う、楕円体の出典 (出していなければ空)</summary>
    public string EllipsoidNote => ShowEllipsoids ? ellipsoidNote : "";

    /// <summary>261217Cl 追加 (V1b、I56-P P311): 画像の下に書く説明 (歩・時刻・目標温度・表示の設定・選択・楕円体)。
    /// I57-P P314: GL に最後に描いた時点の値 (描き終えたときに控える)。設定・選択を替えた直後や、隠している間に計算が進んだ後でも、画像と説明が食い違わない</summary>
    public string ImageCaption { get; private set; } = "";

    /// <summary>261217Cl 追加 (V1b): 保存の既定のファイル名 (歩を入れる。I57-P P314: 説明と同じく描いた時点の値)</summary>
    public string ImageFileName { get; private set; } = "MD_Sandbox.png";

    /// <summary>261217Cl 追加 (V1b、I57-P P314): いまの表示の設定・選択・歩から、画像の説明を作る (描き終えたときに控える)</summary>
    string CaptionNow()
    {
        var periodic = Periodic switch { PeriodicDisplay.InCell => "folded into the cell", PeriodicDisplay.Continuous => "continuous", _ => "near the lattice points" };
        var target = displayedTargetK is { } tk ? $", target T = {tk:F1} K" : "";
        var text = $"MD Sandbox (trial) · Ar (LJ) {plan.AtomCount} atoms · step {displayedStep:N0} (t = {displayedStep * plan.TimeStepFs / 1000:F2} ps{target}) · displacements ×{Magnification:0.#}, "
            + $"{periodic}{(FollowCenterOfMass ? ", centre of mass followed" : "")} · A #{SelectedA + 1}, B #{SelectedB + 1}";
        return EllipsoidNote.Length > 0 ? text + "\r\n" + EllipsoidNote : text;
    }

    /// <summary>261217Cl 追加: 窓を出す (viewer なら 3D の窓も)</summary>
    public void ShowWindows(bool viewer)
    {
        if (disposed || form.IsDisposed) return;
        form.Show();
        form.Activate();
        if (viewer) ShowViewer();
    }

    /// <summary>261217Cl 追加</summary>
    public void ShowViewer()
    {
        if (disposed || viewer.IsDisposed) return;
        viewer.Show();
        viewer.Activate();
        sceneDirty = true;
    }

    /// <summary>261217Cl 追加: 3D の窓が表示・大きさ・最小化を変えた (描き直す)</summary>
    public void MarkSceneDirty() => sceneDirty = true;

    /// <summary>261217Cl 追加 (I55-D D330): グラフの窓の大きさが変わった (間引きをやり直す)</summary>
    public void MarkGraphsDirty() => graphsDirty = true;

    /// <summary>261217Cl 追加</summary>
    public void SetMagnification(double value)
    {
        if (!(double.IsFinite(value) && value > 0) || value == Magnification) return;
        Magnification = value;
        (valuesDirty, sceneDirty) = (true, true);
    }

    /// <summary>261217Cl 追加 (V1b)</summary>
    public void SetPeriodic(PeriodicDisplay value)
    {
        if (value == Periodic || !Enum.IsDefined(value)) return;
        Periodic = value;
        (valuesDirty, sceneDirty) = (true, true);
    }

    /// <summary>261217Cl 追加 (V1b)</summary>
    public void SetFollowCenterOfMass(bool value)
    {
        if (value == FollowCenterOfMass) return;
        FollowCenterOfMass = value;
        (valuesDirty, sceneDirty) = (true, true);
    }

    /// <summary>261217Cl 追加 (V1b)</summary>
    public void SetEllipsoids(bool value)
    {
        if (value == ShowEllipsoids) return;
        ShowEllipsoids = value;
        (valuesDirty, sceneDirty) = (true, true);
    }

    /// <summary>261217Cl 追加 (V1b、D338・P292): 原子を A (asB なら B) に選ぶ。同じ原子を両方にはしない (もう一方を指せば入れ替え、同じものを指せば何もしない)。
    /// 一時停止中・開始の前でも、数値・色・楕円体を手元のフレームで描き直す。統計の対は替えない</summary>
    public void Select(int id, bool asB)
    {
        if (disposed || stopping is not null || displayError is not null || id < 0 || id >= plan.AtomCount) return; // リセットの途中・表示の停止中は替えない (I57-P P314・D354)
        var (a, b) = (SelectedA, SelectedB);
        if (asB ? id == b : id == a) return;
        if (asB) (a, b) = id == a ? (b, a) : (a, id);
        else (a, b) = id == b ? (b, a) : (id, b);
        display = DisplayCoordinates.ForPlan(plan, new ObservationPlan(plan.CellsPerEdge, pairA: a, pairB: b));
        (SelectedA, SelectedB) = (a, b);
        (valuesDirty, sceneDirty) = (true, true);
        form.UpdatePlan();
    }

    /// <summary>261217Cl 追加</summary>
    public void SetCumulativeReflections(bool value)
    {
        if (value == CumulativeReflections) return;
        CumulativeReflections = value;
        graphsDirty = true;
    }

    /// <summary>261217Cl 追加 (V1b)</summary>
    public void SetIntervalEstimates(bool value)
    {
        if (value == ShowIntervalEstimates) return;
        ShowIntervalEstimates = value;
        graphsDirty = true;
    }

    /// <summary>261217Cl 追加: 開始 (実験が無いときだけ新しく作る。表示が止まっているときは始めない)。
    /// 261217Cl 変更 (V1b): 統計の対はいまの選択 (実験の間は替えない)</summary>
    public void Start()
    {
        if (disposed || session is not null || stopping is not null || displayError is not null) return;
        //session = new MdSession(plan, observation: observation); // 261217Cl 変更前 (V1b)
        statistics = new ObservationPlan(plan.CellsPerEdge, pairA: SelectedA, pairB: SelectedB);
        session = new MdSession(plan, observation: statistics);
        session.Start();
        (lastSnapshot, pausedForHiddenAt, lowLatticeConstantA, pendingRequest, ellipsoidSource) = (-1, -1, null, 0, null);
        (valuesDirty, sceneDirty, graphsDirty) = (true, true, true);
        form.UpdatePlan();
    }

    /// <summary>261217Cl 追加: 一時停止・再開・加熱の要求 (受け付けたかは Snapshot の Commands で分かる)</summary>
    public void Pause() => session?.RequestPause();

    /// <summary>261217Cl 追加</summary>
    public void Resume() => session?.RequestResume();

    /// <summary>261217Cl 追加。261217Cl 変更 (V1b、D347): 要求の番号を覚え、結果が届くまで加熱・延長を止める</summary>
    //public void Heat() => session?.RequestHeat(); // 261217Cl 変更前 (V1b)
    public void Heat()
    {
        if (session is null || pendingRequest > 0) return;
        RejectedRequest = null;
        pendingRequest = session.RequestHeat();
        form.RefreshButtons();
    }

    /// <summary>261217Cl 追加 (V1b、D347・P308): いまの統計の区間を <see cref="StandardHeatingPlan.ExtensionSteps"/> 歩延ばす (最新の Snapshot の区間と b。適否は計算スレッドが決める)</summary>
    public void Extend()
    {
        if (session is null || pendingRequest > 0 || session.Snapshot.Progress is not { } progress) return;
        RejectedRequest = null;
        pendingRequest = session.RequestExtend(progress.Segment, progress.SegmentBaseStep);
        form.RefreshButtons();
    }

    /// <summary>261217Cl 追加: リセット (停止を要求し、終わったら表示を初期の配置に戻す。終わりはタイマーで確かめる)。実験が無くても表示の失敗の状態は解除する</summary>
    public void Reset()
    {
        if (stopping is not null) return;
        if (session is null)
        {
            if (displayError is null) return;
            displayError = null;
            (valuesDirty, sceneDirty, graphsDirty) = (true, true, true);
            form.ClearRun();
            return;
        }
        session.RequestStop();
        (stopping, session) = (session, null);
        pendingRequest = 0; // 261217Cl 追加 (V1b)
        form.ShowResetting();
    }

    void Tick()
    {
        if (busy || disposed) return;
        if (form.IsDisposed || viewer.IsDisposed)
        {
            Dispose();
            return;
        }
        busy = true;
        try
        {
            if (stopping is not null)
            {
                if (!stopping.Stop(TimeSpan.Zero)) return;
                stopping.Dispose();
                stopping = null;
                (lastSnapshot, pausedForHiddenAt, lowLatticeConstantA, displayedCell, displayError) = (-1, -1, null, null, null);
                (statistics, ellipsoidSource, pendingRequest, RejectedRequest) = (null, null, 0, null); // 261217Cl 追加 (V1b): 統計の対・楕円体の出典・保留の要求を捨てる (選択は保つ)
                (valuesDirty, sceneDirty, graphsDirty) = (true, true, true);
                form.ClearRun();
                form.UpdatePlan(); // 261217Cl 追加 (V1b)
            }
            if (displayError is not null) return; // 表示は止めたまま。停止の確認とリセットだけ続ける (D318)

            if (session is null)
            {
                if (valuesDirty)
                {
                    var p = initial.PositionsA;
                    var (x, y, z) = (p.Select(v => v.X).ToArray(), p.Select(v => v.Y).ToArray(), p.Select(v => v.Z).ToArray());
                    //var sample = display.Compute(0, initial.Cell, x, y, z, zeroImages, zeroImages, zeroImages, Magnification, px, py, pz); // 261217Cl 変更前 (V1b)
                    var sample = display.Compute(0, initial.Cell, x, y, z, zeroImages, zeroImages, zeroImages, Magnification, px, py, pz, Periodic, FollowCenterOfMass);
                    (displayedCell, displayedStep, displayedTargetK) = (initial.Cell, 0, null);
                    UpdateEllipsoids(initial.Cell); // 261217Cl 追加 (V1b): 出典が無いので楕円体は無い
                    form.ShowInitial(sample);
                    (valuesDirty, sceneDirty) = (false, true);
                }
                DrawScene();
                return;
            }

            var snapshot = session.Snapshot;
            if (!form.Visible && snapshot.State == SessionState.Running && pausedForHiddenAt != snapshot.Number)
            {
                session.RequestPause(); // Sandbox の窓が隠れている間は進めない (D319・P277)
                pausedForHiddenAt = snapshot.Number;
            }
            var snapshotChanged = snapshot.Number != lastSnapshot;
            if (snapshotChanged)
            {
                var low = snapshot.CompletedResults.LastOrDefault(r => r.Segment == RunSegment.LowStatistics)?.Statistics.LatticeConstantA.Value;
                if (low != lowLatticeConstantA) (lowLatticeConstantA, valuesDirty, sceneDirty) = (low, true, true);
                // 261217Cl 追加 (V1b、D341・P307): 楕円体の出典 = 最新の統計の区間の確定した版 (ā が同じでも版が替われば替える)
                var source = snapshot.CompletedResults.LastOrDefault(r => r.Segment is RunSegment.LowStatistics or RunSegment.HighStatistics);
                if (!ReferenceEquals(source, ellipsoidSource)) (ellipsoidSource, valuesDirty, sceneDirty) = (source, true, true);
                // 261217Cl 追加 (V1b、D347): 待っている要求の記録が現れたか、計算が止まったら、待ちを解く
                //if (pendingRequest > 0 && (snapshot.Commands.Any(c => c.Number == pendingRequest) || snapshot.State is SessionState.Faulted or SessionState.Stopped))
                //    pendingRequest = 0; // 261217Cl 変更前 (I57-D D361: 却下ならその記録を残す)
                if (pendingRequest > 0)
                {
                    var record = snapshot.Commands.FirstOrDefault(c => c.Number == pendingRequest);
                    if (record is not null || snapshot.State is SessionState.Faulted or SessionState.Stopped)
                    {
                        if (record is { Accepted: false }) RejectedRequest = record;
                        pendingRequest = 0;
                    }
                }
            }

            var acquired = session.TryAcquireFrame();
            var frame = session.Frame;
            if (frame.Number != 0 && frame.RunId == session.RunId && frame.Cell is { } cell && (acquired || valuesDirty))
            {
                //var sample = display.Compute(frame.Step, cell, frame.X, frame.Y, frame.Z, frame.ImageX, frame.ImageY, frame.ImageZ, Magnification, px, py, pz); // 261217Cl 変更前 (V1b)
                var sample = display.Compute(frame.Step, cell, frame.X, frame.Y, frame.Z, frame.ImageX, frame.ImageY, frame.ImageZ, Magnification, px, py, pz, Periodic, FollowCenterOfMass);
                (displayedCell, displayedStep, displayedTargetK) = (cell, frame.Step, frame.TargetTemperatureK);
                UpdateEllipsoids(cell); // 261217Cl 追加 (V1b)
                form.ShowFrame(frame, sample, lowLatticeConstantA);
                (valuesDirty, sceneDirty) = (false, true);
            }

            if (snapshotChanged || graphsDirty)
            {
                lastSnapshot = snapshot.Number;
                graphsDirty = false;
                form.ShowSnapshot(snapshot, lowLatticeConstantA);
            }
            DrawScene();
        }
        catch (Exception ex)
        {
            displayError = ex;
            try
            {
                session?.RequestPause();
                form.ShowError(ex);
            }
            catch { } // 表示の失敗の知らせ自体が失敗しても、停止の確認は続ける
        }
        finally
        {
            busy = false;
        }
    }

    /// <summary>261217Cl 追加 (V1b、D341・D342・P297・P299・P300・P302): 選んだ 2 原子の楕円体を、いまの表示 (直前の Compute) とセル H(t) から作る。
    /// 中心 = 表示の位置 + m·H·(μᵢ − d′ᵢ) (球と同じ周期像)、形 = m²·H·Cᵢ·Hᵀ の 50 % (正定値でなければ描かない)。色は低温 = 緑、高温 = 赤</summary>
    void UpdateEllipsoids(Cell cell)
    {
        (ellipsoidA, ellipsoidB) = (null, null);
        if (ellipsoidSource is not { } source)
        {
            ellipsoidNote = "Ellipsoids: none yet (they come from a completed statistics interval).";
            return;
        }
        var label = $"{(source.Segment == RunSegment.LowStatistics ? "low" : "high")}-temperature statistics v{source.Version}, steps {source.BaseStep + 1:N0}–{source.ThroughStep:N0}";
        if (source.Displacements?.Atoms is not { } atoms)
        {
            ellipsoidNote = $"Ellipsoids: not available for the {label}."; // 古い版へ戻らない (D341・P307)
            return;
        }
        var color = source.Segment == RunSegment.LowStatistics ? Color.FromArgb(40, 150, 40) : Color.FromArgb(200, 40, 40);
        var h = cell.H;
        var m = Magnification;
        FormMDViewer.EllipsoidShape? Shape(int id, out string? u)
        {
            u = null;
            if (id >= atoms.Count) return null;
            var atom = atoms[id];
            if (atom.AtomId != id) return null; // 表は初期配置の順 (違えば描かない)
            var t = atom.UA2; // 区間の平均セルの Å² (倍率・瞬間のセルを掛けない。P302)
            u = $"#{id + 1}: U_eq = {t.Trace / 3:F4} Å² (U11 {t.XX:F4}, U22 {t.YY:F4}, U33 {t.ZZ:F4})";
            var dp = display.CenteredDisplacement(id);
            var centre = new Vec3d(px[id], py[id], pz[id]) + m * (h * (atom.MeanDisplacementFractional - dp));
            if (!ProbabilityEllipsoid.TryHalfAxes(ProbabilityEllipsoid.ToCartesian(atom.CovarianceFractional, h), m, out var half) || !centre.IsFinite) return null;
            return new FormMDViewer.EllipsoidShape(centre, half, color);
        }
        ellipsoidA = Shape(SelectedA, out var ua);
        ellipsoidB = Shape(SelectedB, out var ub);
        var missing = ellipsoidA is null || ellipsoidB is null ? " (not drawn where the covariance is not positive definite)" : "";
        ellipsoidNote = $"Gaussian 50 % ellipsoids, {label}, mapped to the current cell, ×{m:0} like the displacements{missing}. Not a maximum displacement.\r\n"
            + $"A {ua ?? "—"}   B {ub ?? "—"}";
    }

    /// <summary>描ける (表示中・最小化でない・GL が使える) ときだけ、いまの表示の位置で描き直す。GL の失敗は 3D の窓だけを無効にする (D321)</summary>
    void DrawScene()
    {
        if (!sceneDirty || displayedCell is null) return;
        //viewer.ShowInfo(EllipsoidNote); // 261217Cl 追加 (V1b) // 261217Cl 変更前 (I57-D D356: 欄の出し入れで GL の領域が変わり描く。try の中へ)
        //if (!viewer.CanRender) return;
        try
        {
            // 描けないとき (隠れている・GL が無い) は説明だけを出す。描けるときは描いた後に出す (再表示の直後に前の絵と新しい説明が並ばない。I58-P P326)
            if (!viewer.CanRender)
            {
                viewer.ShowInfo(EllipsoidNote);
                return;
            }
            //viewer.UpdateScene(px, py, pz, displayedCell.H, lowLatticeConstantA * plan.CellsPerEdge); // 261217Cl 変更前 (V1b)
            viewer.UpdateScene(px, py, pz, displayedCell.H, lowLatticeConstantA * plan.CellsPerEdge, SelectedA, SelectedB,
                ShowEllipsoids ? ellipsoidA : null, ShowEllipsoids ? ellipsoidB : null);
            viewer.ShowInfo(EllipsoidNote);
            (ImageCaption, ImageFileName) = (CaptionNow(), $"MD_Sandbox_step{displayedStep}.png"); // 描き終えた配置の説明 (I57-P P314)
        }
        catch (Exception ex)
        {
            viewer.DisableGL($"3D drawing failed: {ex.Message}");
        }
        sceneDirty = false;
    }

    /// <summary>261217Cl 追加: 終わり (主画面を閉じたとき・窓が破棄されたとき)。計算を止め (背景のスレッドなので待ちは短く)、GL の後片付けをしてから窓を破棄する
    /// (片付けが失敗しても窓は破棄する。D321・P290)</summary>
    public void Dispose()
    {
        if (disposed) return;
        disposed = true;
        timer.Stop();
        timer.Dispose();
        foreach (var s in new[] { session, stopping })
        {
            if (s is null) continue;
            s.RequestStop();
            if (s.Stop(TimeSpan.FromSeconds(2))) s.Dispose();
            else System.Diagnostics.Debug.WriteLine("MD Sandbox: the run did not stop within 2 s at exit."); // 背景のスレッドなのでプロセスの終了は妨げない
        }
        (session, stopping) = (null, null);
        try
        {
            if (!viewer.IsDisposed) viewer.ReleaseScene();
        }
        finally
        {
            if (!viewer.IsDisposed) viewer.Dispose();
            if (!form.IsDisposed) form.Dispose();
        }
    }
}
