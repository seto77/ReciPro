#nullable enable
using System;
using System.Diagnostics; // 261218Cl 追加 (V2): 再生の時計
using System.Drawing;
using System.Linq;
using System.Threading.Tasks; // 261218Cl 追加 (V3a): 背景の保存
using System.Windows.Forms; // 261218Cl 追加 (V3a): 主画面を閉じるのを保留する
using ReciPro.Atomistics.Execution;
using ReciPro.Atomistics.Export; // 261218Cl 追加 (V3a)
using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Presentation; // 261218Cl 追加 (D364)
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
/// ・加熱・延長の要求は番号を覚え、その記録が Snapshot に現れるまで両方の釦を止める (D347・P308)。0 (受け付けなし) なら待たない
/// 261218Cl 追加 (V2、設計書 §8.14、codex2 I59-D D369〜D388・I59-P P328〜P348): 同じ実験の中で保持した配置の再生。
/// ・3D の表示は Live (最新のフレーム)・再生中・再生の一時停止の 3 つ (計算の状態と独立。<see cref="ReplayCursor"/>)。再生の間も計算は止めず、Sandbox の数値・釦は Live のまま (D376・D378・P340・P343)。
/// ・Live (Sandbox の数値) と 3D (描く配置と楕円体) は別の DisplayCoordinates と配列で計算する (CenteredDisplacement は最後の Compute の値なので、共有すると楕円体の中心がずれる。D375・P333)。
/// ・表は Snapshot ごとに作り直し (<see cref="ReplayTimeline"/>)、位置は歩で保つ (間引きの後も)。標本・結果も表と同じ Snapshot から読む (D370〜D372)。
/// ・歩・時刻・区間・目標温度・値・楕円体・グラフの縦線・画像の説明は、すべて表示した配置の歩にそろえる (P332)。楕円体はその配置の区間の、その歩を含む最新の確定版 (D382・P335)。
/// ・加熱・延長の要求は、釦の保留と番号の追跡を分ける (I58-D D365・I59-D D387・P345)</summary>
internal sealed class MDViewerController : IDisposable
{
    readonly StandardHeatingPlan plan = new();
    //readonly ObservationPlan observation; // 261217Cl 変更前 (V1b: 統計の対は開始の時点の選択で作る)
    //readonly DisplayCoordinates display; // 261217Cl 変更前 (V1b: 選択で作り直す)
    //DisplayCoordinates display; // 261218Cl 変更前 (V2: Live と 3D の作業領域を分ける。D375・P333)
    DisplayCoordinates liveDisplay, sceneDisplay; // 261218Cl 追加 (V2): Sandbox の数値用と、3D に描く配置用
    readonly double[] lx, ly, lz; // 261218Cl 追加 (V2): Live の表示の位置 (Sandbox の数値の計算の作業領域。描かない)
    readonly double[] rx, ry, rz; // 261218Cl 追加 (V2): 再生の配置の折り返した位置 (ConfigurationFrame の並べ替え先)
    readonly int[] rix, riy, riz; // 261218Cl 追加 (V2): 再生の配置の整数像
    // 261218Cl 変更前 (D364: 再生の状態は ReplayState へ移した)
    //readonly ReplayCursor cursor = new(); // 261218Cl 追加 (V2): Live・再生の状態と時計
    //ReplayTimeline? timeline, dragTimeline; // 261218Cl 追加 (V2): 最新の Snapshot の表と、トラックバーのドラッグを始めた時点の表 (D379)
    //SessionSnapshot? timelineSnapshot; // 261218Cl 追加 (V2): 表を作った Snapshot (熱力学の標本・区間の結果もここから。D370)
    //ConfigurationFrame? replayFrame; // 261218Cl 追加 (V2): いま 3D に作った再生の配置 (替わったら作り直す)
    //long replayIndex = -1; // 261218Cl 追加 (V2): いま 3D に作った再生の配置の番号 (Live は −1)
    readonly ReplayState replay; // 261218Cl 追加 (D364、I65-D D432〜D436): 再生の時計・表・表示する配置の番号・ドラッグの保留・注記・失敗の理由
    bool displayedReplay, sceneDataDirty = true, replayBarDirty = true; // 261218Cl 追加 (V2): 描いた配置が再生か・3D の配置を作り直すか・再生の操作欄を直すか
    //string sceneLabel = "", replayValues = "", replayWhere = "", replayNote = "", lowFrameNote = ""; // 261218Cl 追加 (V2): 3D の窓の再生の欄・再生の値・区間と間隔・注記・緑の枠の出典 // 261218Cl 変更前 (D364)
    string sceneLabel = "", replayValues = "", replayWhere = "", lowFrameNote = ""; // 261218Cl 追加 (V2): 3D の窓の再生の欄・再生の値・区間と間隔・緑の枠の出典
    //string replayError = ""; // 261218Cl 追加 (I60-D D393・I60-P P353): 再生を止めた失敗の理由 (Live に戻った後も出す。次の再生の操作・リセットで消す) // 261218Cl 変更前 (D364)
    //bool timelineFailed; // 261218Cl 追加 (I60-D D393): 直前の Snapshot で再生の表を作れなかった (作れたら replayError を消す)
    //bool? lastGLUsable; // 261218Cl 追加 (I60-D D392): 前の Tick の GL の可否 (替わったら操作欄を直す)
    //bool replayBarFailed; // 261218Cl 追加 (I61-D D400): 再生の操作欄の更新が失敗した (リセットまで再生を止め、更新を繰り返さない)
    //double? pendingSeekPs; // 261218Cl 追加 (I62-D D407): グラフの縦線のドラッグで最後に求めた時刻 (ps)。Tick でまとめて 1 回だけ配置を選ぶ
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
    //long pendingRequest; // 261217Cl 追加 (V1b、D347): 結果を待っている加熱・延長の要求の番号 (0 = 無し) // 261218Cl 変更前 (I58-D D365: 釦の保留と番号の追跡を分ける)
    //bool requestHeld; // 261218Cl 追加 (D365): 加熱・延長の釦を止めているか // 261218Cl 変更前 (D364)
    //long trackedRequest; // 261218Cl 追加 (D365): 記録を探している加熱・延長の要求の番号 (0 = 無し)
    readonly RequestTracker requests = new(); // 261218Cl 追加 (D364、I65-D D437): 加熱・延長の要求の追跡 (釦の保留・番号・却下の記録)
    readonly SaveOperation saving = new(); // 261218Cl 追加 (V3a、I62-D D411・D414): 保存の操作 (同時に 1 件)
    Form? closeAfterSave; // 261218Cl 追加 (V3a、D414): 保存の間に閉じるのを保留した主画面 (保存が終わったら閉じ直す)
    string saveProgress = ""; // 261218Cl 追加 (V3a): いま出している保存の進み具合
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
        //display = DisplayCoordinates.ForPlan(plan, defaults); // 261218Cl 変更前 (V2)
        (liveDisplay, sceneDisplay) = (DisplayCoordinates.ForPlan(plan, defaults), DisplayCoordinates.ForPlan(plan, defaults));
        initial = FccLattice.Build(plan.LatticeConstantA, plan.CellsPerEdge, plan.CellsPerEdge, plan.CellsPerEdge);
        var n = plan.AtomCount;
        (px, py, pz, zeroImages) = (new double[n], new double[n], new double[n], new int[n]);
        (lx, ly, lz, rx, ry, rz) = (new double[n], new double[n], new double[n], new double[n], new double[n], new double[n]); // 261218Cl 追加 (V2)
        (rix, riy, riz) = (new int[n], new int[n], new int[n]);
        replay = new ReplayState(plan.TimeStepFs); // 261218Cl 追加 (D364)
        //form = new FormMDSimulation(this, plan, observation); // 261217Cl 変更前 (V1b: 対は Controller から読む)
        form = new FormMDSimulation(this, plan);
        //viewer = new FormMDViewer(this, n, observation.PairA, observation.PairB, plan.LatticeConstantA * plan.CellsPerEdge); // 261217Cl 変更前 (V1b)
        viewer = new FormMDViewer(this, n, plan.LatticeConstantA * plan.CellsPerEdge);
        timer.Tick += (_, _) => Tick();
        timer.Start();
    }

    /// <summary>261218Cl 追加 (V3a、I62-D D421・I62-P P380): 次の開始で使う配置の保持の間隔 (歩。50 か 20。熱力学 5・構造 10・予算 256 MiB は替えない)</summary>
    public int ConfigurationStride { get; private set; } = 50;

    /// <summary>261218Cl 追加 (V3a): いまの実験の保持の間隔 (実験が無ければ次の開始で使う間隔)</summary>
    public int StoredFrameStride => statistics?.ConfigurationStride ?? ConfigurationStride;

    /// <summary>261218Cl 追加 (V3a): ファイルの操作</summary>
    public FileOperation FileState => saving.State;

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
    //public bool RequestPending => pendingRequest > 0; // 261218Cl 変更前 (I58-D D365)
    //public bool RequestPending => requestHeld; // 261218Cl 変更前 (D364)
    public bool RequestPending => requests.Held;

    /// <summary>261217Cl 追加 (V1b、I57-D D361): 待っていた加熱・延長の要求が却下されたときの記録 (次の要求・リセットで消す)。
    /// 後の別の操作の記録に隠れないよう、要求の番号で拾ったものを持つ</summary>
    //public SessionCommandRecord? RejectedRequest { get; private set; } // 261218Cl 変更前 (D364)
    public SessionCommandRecord? RejectedRequest => requests.Rejected;

    /// <summary>261218Cl 追加 (D364、I65-D D438): 表示元 (Controller の実体から導く。session・stopping と別に替える状態を増やさない)</summary>
    public SandboxSource Source => stopping is not null ? SandboxSource.Stopping : session is not null ? SandboxSource.Experiment : SandboxSource.Ready;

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

    // 261218Cl 変更前 (V2)
    //string CaptionNow()
    //{
    //    var periodic = Periodic switch { PeriodicDisplay.InCell => "folded into the cell", PeriodicDisplay.Continuous => "continuous", _ => "near the lattice points" };
    //    var target = displayedTargetK is { } tk ? $", target T = {tk:F1} K" : "";
    //    var text = $"MD Sandbox (trial) · Ar (LJ) {plan.AtomCount} atoms · step {displayedStep:N0} (t = {displayedStep * plan.TimeStepFs / 1000:F2} ps{target}) · displacements ×{Magnification:0.#}, "
    //        + $"{periodic}{(FollowCenterOfMass ? ", centre of mass followed" : "")} · A #{SelectedA + 1}, B #{SelectedB + 1}";
    //    return EllipsoidNote.Length > 0 ? text + "\r\n" + EllipsoidNote : text;
    //}
    /// <summary>261217Cl 追加 (V1b、I57-P P314): いまの表示の設定・選択・歩から、画像の説明を作る (描き終えたときに控える)。
    /// 261218Cl 変更 (V2、I59-D D381・I59-P P344・P336): 再生なら「replay of step N」・区間と間隔・その配置の値、緑の枠の出典 (版と歩) を添える</summary>
    string CaptionNow()
    {
        var periodic = Periodic switch { PeriodicDisplay.InCell => "folded into the cell", PeriodicDisplay.Continuous => "continuous", _ => "near the lattice points" };
        //var target = displayedTargetK is { } tk ? $", target T = {tk:F1} K" : ""; // 261218Cl 変更前 (I60-P P358: 画面と桁をそろえる)
        var target = displayedTargetK is { } tk ? $", target T = {tk:F2} K" : "";
        //var text = $"MD Sandbox (trial) · Ar (LJ) {plan.AtomCount} atoms · step {displayedStep:N0} (t = {displayedStep * plan.TimeStepFs / 1000:F2} ps{target}) · displacements ×{Magnification:0.#}, " // 261218Cl 変更前 (V2)
        var what = displayedReplay ? $"replay of step {displayedStep:N0} (t = {displayedStep * plan.TimeStepFs / 1000:F2} ps{target}; {replayWhere})"
            //: $"step {displayedStep:N0} (t = {displayedStep * plan.TimeStepFs / 1000:F2} ps{target})"; // 261218Cl 変更前 (I60-P P358)
            : $"{(displayedStep == 0 ? "" : "live ")}step {displayedStep:N0} (t = {displayedStep * plan.TimeStepFs / 1000:F2} ps{target}; {replayWhere})"; // 歩 0 は開始の前の初期配置 (I61-D D399)
        var text = $"MD Sandbox (trial) · Ar (LJ) {plan.AtomCount} atoms · {what} · displacements ×{Magnification:0.#}, "
            + $"{periodic}{(FollowCenterOfMass ? ", centre of mass followed" : "")} · A #{SelectedA + 1}, B #{SelectedB + 1}";
        if (displayedReplay) text += "\r\n" + replayValues;
        if (lowLatticeConstantA is not null && lowFrameNote.Length > 0) text += "\r\n" + lowFrameNote;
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
        //(valuesDirty, sceneDirty) = (true, true); // 261218Cl 変更前 (V2)
        (valuesDirty, sceneDataDirty) = (true, true); // 3D の配置も作り直す (Live・再生とも)
    }

    /// <summary>261217Cl 追加 (V1b)</summary>
    public void SetPeriodic(PeriodicDisplay value)
    {
        if (value == Periodic || !Enum.IsDefined(value)) return;
        Periodic = value;
        //(valuesDirty, sceneDirty) = (true, true); // 261218Cl 変更前 (V2)
        (valuesDirty, sceneDataDirty) = (true, true); // 3D の配置も作り直す (Live・再生とも)
    }

    /// <summary>261217Cl 追加 (V1b)</summary>
    public void SetFollowCenterOfMass(bool value)
    {
        if (value == FollowCenterOfMass) return;
        FollowCenterOfMass = value;
        //(valuesDirty, sceneDirty) = (true, true); // 261218Cl 変更前 (V2)
        (valuesDirty, sceneDataDirty) = (true, true); // 3D の配置も作り直す (Live・再生とも)
    }

    /// <summary>261217Cl 追加 (V1b)</summary>
    public void SetEllipsoids(bool value)
    {
        if (value == ShowEllipsoids) return;
        ShowEllipsoids = value;
        //(valuesDirty, sceneDirty) = (true, true); // 261218Cl 変更前 (V2)
        (valuesDirty, sceneDataDirty) = (true, true); // 3D の配置も作り直す (Live・再生とも)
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
        //display = DisplayCoordinates.ForPlan(plan, new ObservationPlan(plan.CellsPerEdge, pairA: a, pairB: b)); // 261218Cl 変更前 (V2: Live と 3D の両方)
        var pair = new ObservationPlan(plan.CellsPerEdge, pairA: a, pairB: b);
        (liveDisplay, sceneDisplay) = (DisplayCoordinates.ForPlan(plan, pair), DisplayCoordinates.ForPlan(plan, pair));
        (SelectedA, SelectedB) = (a, b);
        //(valuesDirty, sceneDirty) = (true, true); // 261218Cl 変更前 (V2)
        (valuesDirty, sceneDataDirty) = (true, true); // 3D の配置も作り直す (Live・再生とも)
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
        //statistics = new ObservationPlan(plan.CellsPerEdge, pairA: SelectedA, pairB: SelectedB); // 261218Cl 変更前 (V3a)
        statistics = new ObservationPlan(plan.CellsPerEdge, pairA: SelectedA, pairB: SelectedB, configurationStride: ConfigurationStride); // 保持の間隔は開始の時点で固定
        session = new MdSession(plan, observation: statistics);
        session.Start();
        //(lastSnapshot, pausedForHiddenAt, lowLatticeConstantA, pendingRequest, ellipsoidSource) = (-1, -1, null, 0, null); // 261218Cl 変更前 (D365)
        //(lastSnapshot, pausedForHiddenAt, lowLatticeConstantA, requestHeld, trackedRequest, ellipsoidSource) = (-1, -1, null, false, 0, null); // 261218Cl 変更前 (D364)
        (lastSnapshot, pausedForHiddenAt, lowLatticeConstantA, ellipsoidSource) = (-1, -1, null, null);
        requests.Clear();
        //(valuesDirty, sceneDirty, graphsDirty) = (true, true, true); // 261218Cl 変更前 (V2)
        (valuesDirty, sceneDataDirty, graphsDirty, replayBarDirty) = (true, true, true, true);
        form.UpdatePlan();
        form.RefreshButtons(); // 261218Cl 追加 (I67-D D453): 保持の間隔の選択を直ちに止める (次の Tick を待たない)
    }

    /// <summary>261217Cl 追加: 一時停止・再開・加熱の要求 (受け付けたかは Snapshot の Commands で分かる)</summary>
    public void Pause() => session?.RequestPause();

    /// <summary>261217Cl 追加</summary>
    public void Resume() => session?.RequestResume();

    /// <summary>261217Cl 追加。261217Cl 変更 (V1b、D347): 要求の番号を覚え、結果が届くまで加熱・延長を止める</summary>
    //public void Heat() => session?.RequestHeat(); // 261217Cl 変更前 (V1b)
    public void Heat()
    {
        //if (session is null || pendingRequest > 0) return; // 261218Cl 変更前 (D365)
        //if (session is null || requestHeld) return; // 261218Cl 変更前 (D364)
        //RejectedRequest = null;
        //pendingRequest = session.RequestHeat(); // 261218Cl 変更前 (D365)
        //trackedRequest = session.RequestHeat();
        //requestHeld = trackedRequest > 0; // 0 (受け付けなし) なら待たない
        if (session is null || requests.Held) return; // 二重の要求は出す前に拒む (I65-D D437)
        requests.Begin(session.RunId, session.RequestHeat()); // 0 (受け付けなし) なら待たない
        form.RefreshButtons();
    }

    /// <summary>261217Cl 追加 (V1b、D347・P308): いまの統計の区間を <see cref="StandardHeatingPlan.ExtensionSteps"/> 歩延ばす (最新の Snapshot の区間と b。適否は計算スレッドが決める)</summary>
    public void Extend()
    {
        //if (session is null || pendingRequest > 0 || session.Snapshot.Progress is not { } progress) return; // 261218Cl 変更前 (D365)
        //if (session is null || requestHeld || session.Snapshot.Progress is not { } progress) return; // 261218Cl 変更前 (D364)
        //RejectedRequest = null;
        //pendingRequest = session.RequestExtend(progress.Segment, progress.SegmentBaseStep); // 261218Cl 変更前 (D365)
        //trackedRequest = session.RequestExtend(progress.Segment, progress.SegmentBaseStep);
        //requestHeld = trackedRequest > 0;
        if (session is null || requests.Held || session.Snapshot.Progress is not { } progress) return;
        requests.Begin(session.RunId, session.RequestExtend(progress.Segment, progress.SegmentBaseStep));
        form.RefreshButtons();
    }

    /// <summary>261217Cl 追加: リセット (停止を要求し、終わったら表示を初期の配置に戻す。終わりはタイマーで確かめる)。実験が無くても表示の失敗の状態は解除する</summary>
    public void Reset()
    {
        //if (stopping is not null) return; // 261218Cl 変更前 (V3a)
        if (stopping is not null || saving.State != FileOperation.Idle) return; // 261218Cl 変更 (V3a、D414): 保存の間はリセットしない
        if (session is null)
        {
            if (displayError is null) return;
            displayError = null;
            //(valuesDirty, sceneDirty, graphsDirty) = (true, true, true); // 261218Cl 変更前 (V2)
            (valuesDirty, sceneDataDirty, graphsDirty) = (true, true, true);
            form.ClearRun();
            return;
        }
        session.RequestStop();
        (stopping, session) = (session, null);
        //pendingRequest = 0; // 261217Cl 追加 (V1b) // 261218Cl 変更前 (D365)
        //(requestHeld, trackedRequest) = (false, 0); // 261218Cl 変更前 (D364)
        //ClearReplay(); // 261218Cl 追加 (V2、D376): リセットで直ちに再生を解除して表を捨てる
        requests.Clear(); // 261218Cl 変更 (D364): 却下の記録もここで消す (停止を待つ間は Snapshot を出さないので見え方は替わらない)
        replay.Clear(); // リセットで直ちに再生を解除して表を捨てる (D376)
        ApplyReplayChanges(); // 後片付けを直ちに (停止を待つ間の Tick は先へ進まない。I65-D D433)
        form.ShowResetting();
    }

    #region 261218Cl 変更前 (V2: Live の数値と 3D の配置を分け、再生を足した。新しい Tick・UpdateEllipsoids・DrawScene は下)
    //void Tick()
    //{
    //    if (busy || disposed) return;
    //    if (form.IsDisposed || viewer.IsDisposed)
    //    {
    //        Dispose();
    //        return;
    //    }
    //    busy = true;
    //    try
    //    {
    //        if (stopping is not null)
    //        {
    //            if (!stopping.Stop(TimeSpan.Zero)) return;
    //            stopping.Dispose();
    //            stopping = null;
    //            (lastSnapshot, pausedForHiddenAt, lowLatticeConstantA, displayedCell, displayError) = (-1, -1, null, null, null);
    //            (statistics, ellipsoidSource, pendingRequest, RejectedRequest) = (null, null, 0, null); // 261217Cl 追加 (V1b): 統計の対・楕円体の出典・保留の要求を捨てる (選択は保つ)
    //            (valuesDirty, sceneDirty, graphsDirty) = (true, true, true);
    //            form.ClearRun();
    //            form.UpdatePlan(); // 261217Cl 追加 (V1b)
    //        }
    //        if (displayError is not null) return; // 表示は止めたまま。停止の確認とリセットだけ続ける (D318)
    //
    //        if (session is null)
    //        {
    //            if (valuesDirty)
    //            {
    //                var p = initial.PositionsA;
    //                var (x, y, z) = (p.Select(v => v.X).ToArray(), p.Select(v => v.Y).ToArray(), p.Select(v => v.Z).ToArray());
    //                //var sample = display.Compute(0, initial.Cell, x, y, z, zeroImages, zeroImages, zeroImages, Magnification, px, py, pz); // 261217Cl 変更前 (V1b)
    //                var sample = display.Compute(0, initial.Cell, x, y, z, zeroImages, zeroImages, zeroImages, Magnification, px, py, pz, Periodic, FollowCenterOfMass);
    //                (displayedCell, displayedStep, displayedTargetK) = (initial.Cell, 0, null);
    //                UpdateEllipsoids(initial.Cell); // 261217Cl 追加 (V1b): 出典が無いので楕円体は無い
    //                form.ShowInitial(sample);
    //                (valuesDirty, sceneDirty) = (false, true);
    //            }
    //            DrawScene();
    //            return;
    //        }
    //
    //        var snapshot = session.Snapshot;
    //        if (!form.Visible && snapshot.State == SessionState.Running && pausedForHiddenAt != snapshot.Number)
    //        {
    //            session.RequestPause(); // Sandbox の窓が隠れている間は進めない (D319・P277)
    //            pausedForHiddenAt = snapshot.Number;
    //        }
    //        var snapshotChanged = snapshot.Number != lastSnapshot;
    //        if (snapshotChanged)
    //        {
    //            var low = snapshot.CompletedResults.LastOrDefault(r => r.Segment == RunSegment.LowStatistics)?.Statistics.LatticeConstantA.Value;
    //            if (low != lowLatticeConstantA) (lowLatticeConstantA, valuesDirty, sceneDirty) = (low, true, true);
    //            // 261217Cl 追加 (V1b、D341・P307): 楕円体の出典 = 最新の統計の区間の確定した版 (ā が同じでも版が替われば替える)
    //            var source = snapshot.CompletedResults.LastOrDefault(r => r.Segment is RunSegment.LowStatistics or RunSegment.HighStatistics);
    //            if (!ReferenceEquals(source, ellipsoidSource)) (ellipsoidSource, valuesDirty, sceneDirty) = (source, true, true);
    //            // 261217Cl 追加 (V1b、D347): 待っている要求の記録が現れたか、計算が止まったら、待ちを解く
    //            //if (pendingRequest > 0 && (snapshot.Commands.Any(c => c.Number == pendingRequest) || snapshot.State is SessionState.Faulted or SessionState.Stopped))
    //            //    pendingRequest = 0; // 261217Cl 変更前 (I57-D D361: 却下ならその記録を残す)
    //            if (pendingRequest > 0)
    //            {
    //                var record = snapshot.Commands.FirstOrDefault(c => c.Number == pendingRequest);
    //                if (record is not null || snapshot.State is SessionState.Faulted or SessionState.Stopped)
    //                {
    //                    if (record is { Accepted: false }) RejectedRequest = record;
    //                    pendingRequest = 0;
    //                }
    //            }
    //        }
    //
    //        var acquired = session.TryAcquireFrame();
    //        var frame = session.Frame;
    //        if (frame.Number != 0 && frame.RunId == session.RunId && frame.Cell is { } cell && (acquired || valuesDirty))
    //        {
    //            //var sample = display.Compute(frame.Step, cell, frame.X, frame.Y, frame.Z, frame.ImageX, frame.ImageY, frame.ImageZ, Magnification, px, py, pz); // 261217Cl 変更前 (V1b)
    //            var sample = display.Compute(frame.Step, cell, frame.X, frame.Y, frame.Z, frame.ImageX, frame.ImageY, frame.ImageZ, Magnification, px, py, pz, Periodic, FollowCenterOfMass);
    //            (displayedCell, displayedStep, displayedTargetK) = (cell, frame.Step, frame.TargetTemperatureK);
    //            UpdateEllipsoids(cell); // 261217Cl 追加 (V1b)
    //            form.ShowFrame(frame, sample, lowLatticeConstantA);
    //            (valuesDirty, sceneDirty) = (false, true);
    //        }
    //
    //        if (snapshotChanged || graphsDirty)
    //        {
    //            lastSnapshot = snapshot.Number;
    //            graphsDirty = false;
    //            form.ShowSnapshot(snapshot, lowLatticeConstantA);
    //        }
    //        DrawScene();
    //    }
    //    catch (Exception ex)
    //    {
    //        displayError = ex;
    //        try
    //        {
    //            session?.RequestPause();
    //            form.ShowError(ex);
    //        }
    //        catch { } // 表示の失敗の知らせ自体が失敗しても、停止の確認は続ける
    //    }
    //    finally
    //    {
    //        busy = false;
    //    }
    //}
    //
    ///// <summary>261217Cl 追加 (V1b、D341・D342・P297・P299・P300・P302): 選んだ 2 原子の楕円体を、いまの表示 (直前の Compute) とセル H(t) から作る。
    ///// 中心 = 表示の位置 + m·H·(μᵢ − d′ᵢ) (球と同じ周期像)、形 = m²·H·Cᵢ·Hᵀ の 50 % (正定値でなければ描かない)。色は低温 = 緑、高温 = 赤</summary>
    //void UpdateEllipsoids(Cell cell)
    //{
    //    (ellipsoidA, ellipsoidB) = (null, null);
    //    if (ellipsoidSource is not { } source)
    //    {
    //        ellipsoidNote = "Ellipsoids: none yet (they come from a completed statistics interval).";
    //        return;
    //    }
    //    var label = $"{(source.Segment == RunSegment.LowStatistics ? "low" : "high")}-temperature statistics v{source.Version}, steps {source.BaseStep + 1:N0}–{source.ThroughStep:N0}";
    //    if (source.Displacements?.Atoms is not { } atoms)
    //    {
    //        ellipsoidNote = $"Ellipsoids: not available for the {label}."; // 古い版へ戻らない (D341・P307)
    //        return;
    //    }
    //    var color = source.Segment == RunSegment.LowStatistics ? Color.FromArgb(40, 150, 40) : Color.FromArgb(200, 40, 40);
    //    var h = cell.H;
    //    var m = Magnification;
    //    FormMDViewer.EllipsoidShape? Shape(int id, out string? u)
    //    {
    //        u = null;
    //        if (id >= atoms.Count) return null;
    //        var atom = atoms[id];
    //        if (atom.AtomId != id) return null; // 表は初期配置の順 (違えば描かない)
    //        var t = atom.UA2; // 区間の平均セルの Å² (倍率・瞬間のセルを掛けない。P302)
    //        u = $"#{id + 1}: U_eq = {t.Trace / 3:F4} Å² (U11 {t.XX:F4}, U22 {t.YY:F4}, U33 {t.ZZ:F4})";
    //        var dp = display.CenteredDisplacement(id);
    //        var centre = new Vec3d(px[id], py[id], pz[id]) + m * (h * (atom.MeanDisplacementFractional - dp));
    //        if (!ProbabilityEllipsoid.TryHalfAxes(ProbabilityEllipsoid.ToCartesian(atom.CovarianceFractional, h), m, out var half) || !centre.IsFinite) return null;
    //        return new FormMDViewer.EllipsoidShape(centre, half, color);
    //    }
    //    ellipsoidA = Shape(SelectedA, out var ua);
    //    ellipsoidB = Shape(SelectedB, out var ub);
    //    var missing = ellipsoidA is null || ellipsoidB is null ? " (not drawn where the covariance is not positive definite)" : "";
    //    ellipsoidNote = $"Gaussian 50 % ellipsoids, {label}, mapped to the current cell, ×{m:0} like the displacements{missing}. Not a maximum displacement.\r\n"
    //        + $"A {ua ?? "—"}   B {ub ?? "—"}";
    //}
    //
    ///// <summary>描ける (表示中・最小化でない・GL が使える) ときだけ、いまの表示の位置で描き直す。GL の失敗は 3D の窓だけを無効にする (D321)</summary>
    //void DrawScene()
    //{
    //    if (!sceneDirty || displayedCell is null) return;
    //    //viewer.ShowInfo(EllipsoidNote); // 261217Cl 追加 (V1b) // 261217Cl 変更前 (I57-D D356: 欄の出し入れで GL の領域が変わり描く。try の中へ)
    //    //if (!viewer.CanRender) return;
    //    try
    //    {
    //        // 描けないとき (隠れている・GL が無い) は説明だけを出す。描けるときは描いた後に出す (再表示の直後に前の絵と新しい説明が並ばない。I58-P P326)
    //        if (!viewer.CanRender)
    //        {
    //            viewer.ShowInfo(EllipsoidNote);
    //            return;
    //        }
    //        //viewer.UpdateScene(px, py, pz, displayedCell.H, lowLatticeConstantA * plan.CellsPerEdge); // 261217Cl 変更前 (V1b)
    //        viewer.UpdateScene(px, py, pz, displayedCell.H, lowLatticeConstantA * plan.CellsPerEdge, SelectedA, SelectedB,
    //            ShowEllipsoids ? ellipsoidA : null, ShowEllipsoids ? ellipsoidB : null);
    //        viewer.ShowInfo(EllipsoidNote);
    //        (ImageCaption, ImageFileName) = (CaptionNow(), $"MD_Sandbox_step{displayedStep}.png"); // 描き終えた配置の説明 (I57-P P314)
    //    }
    //    catch (Exception ex)
    //    {
    //        viewer.DisableGL($"3D drawing failed: {ex.Message}");
    //    }
    //    sceneDirty = false;
    //}
    #endregion

    const double MPa = PhysicalConstants.EvPerA3ToGPa * 1000; // 261218Cl 追加 (V2): eV/Å³ → MPa (Sandbox の窓と同じ)

    /// <summary>261218Cl 追加 (V2): 単調な時計の秒 (再生の時計に渡す)</summary>
    static double Now() => Stopwatch.GetTimestamp() / (double)Stopwatch.Frequency;

    /// <summary>261218Cl 変更 (V2、I59-D D375〜D377・I59-P P333・P343): Live の数値 (Sandbox) と 3D の配置を分けて計算する。3D は Live なら最新のフレーム、Replay なら保持した配置。
    /// 描き直しの理由を Live の数値 (valuesDirty)・3D の配置 (sceneDataDirty)・GL の描画 (sceneDirty)・再生の操作欄 (replayBarDirty) に分ける。
    /// TryAcquireFrame は Replay の間も 1 回だけ呼ぶ (Sandbox の Live の値のため)</summary>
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
            // 261218Cl 追加 (V3a、D415): 保存の進み具合 (書き手のスレッドの値を読む。替わったときだけ出す)
            var progressText = SandboxSaveText.Progress(saving.State, saving.Progress, saving.FrameCount);
            if (progressText != saveProgress) form.ShowSaveProgress(saveProgress = progressText);
            if (stopping is not null)
            {
                if (!stopping.Stop(TimeSpan.Zero)) return;
                stopping.Dispose();
                stopping = null;
                (lastSnapshot, pausedForHiddenAt, lowLatticeConstantA, displayedCell, displayError) = (-1, -1, null, null, null);
                //(statistics, ellipsoidSource, requestHeld, trackedRequest, RejectedRequest) = (null, null, false, 0, null); // 統計の対・楕円体の出典・保留の要求を捨てる (選択は保つ) // 261218Cl 変更前 (D364)
                //ClearReplay(); // 261218Cl 追加 (V2): 再生を解除して表を捨てる (D376)
                (statistics, ellipsoidSource) = (null, null); // 統計の対・楕円体の出典・保留の要求を捨てる (選択は保つ)
                requests.Clear();
                replay.Clear(); // 再生を解除して表を捨てる (D376)
                ApplyReplayChanges();
                (valuesDirty, sceneDataDirty, graphsDirty) = (true, true, true);
                form.ClearRun();
                form.UpdatePlan();
            }
            if (displayError is not null) return; // 表示は止めたまま。停止の確認とリセットだけ続ける (D318)

            if (session is null)
            {
                if (valuesDirty || sceneDataDirty)
                {
                    var p = initial.PositionsA;
                    var (x, y, z) = (p.Select(v => v.X).ToArray(), p.Select(v => v.Y).ToArray(), p.Select(v => v.Z).ToArray());
                    var sample = liveDisplay.Compute(0, initial.Cell, x, y, z, zeroImages, zeroImages, zeroImages, Magnification, lx, ly, lz, Periodic, FollowCenterOfMass);
                    form.ShowInitial(sample);
                    sceneDisplay.Compute(0, initial.Cell, x, y, z, zeroImages, zeroImages, zeroImages, Magnification, px, py, pz, Periodic, FollowCenterOfMass);
                    (displayedCell, displayedStep, displayedTargetK, displayedReplay) = (initial.Cell, 0, null, false);
                    replayWhere = "initial configuration, static FCC"; // 261218Cl 追加 (I61-D D399・I61-P P360): 前の実験の区間を画像の説明に残さない
                    UpdateEllipsoids(initial.Cell, null, "Ellipsoids: none yet (they come from a completed statistics interval).");
                    sceneLabel = "Initial configuration (static FCC, step 0). Start the run to see the atoms move; stored frames can then be replayed.";
                    (valuesDirty, sceneDataDirty, sceneDirty, replayBarDirty) = (false, false, true, true);
                }
                if (replayBarDirty) UpdateReplayBar(null);
                DrawScene();
                return;
            }

            var now = Now();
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
                if (low != lowLatticeConstantA) (lowLatticeConstantA, valuesDirty, sceneDataDirty) = (low, true, true);
                lowFrameNote = snapshot.CompletedResults.LastOrDefault(r => r.Segment == RunSegment.LowStatistics) is { } lowDone
                    ? $"Green frame: last completed low-T ā v{lowDone.Version} (steps {lowDone.BaseStep + 1:N0}–{lowDone.ThroughStep:N0})." : ""; // 再生の配置より後の結果も重ねるので版と歩を添える (D382・P336)
                // 楕円体の出典 (Live) = 最新の統計の区間の確定した版 (ā が同じでも版が替われば替える。D341・P307)
                var source = snapshot.CompletedResults.LastOrDefault(r => r.Segment is RunSegment.LowStatistics or RunSegment.HighStatistics);
                if (!ReferenceEquals(source, ellipsoidSource)) (ellipsoidSource, valuesDirty, sceneDataDirty) = (source, true, true);
                // 261218Cl 変更 (I58-D D365・I59-D D387・I59-P P345): 釦の保留と要求の番号の追跡を分ける。記録が現れたら両方を解き、却下ならその記録を残す。
                // 計算が止まった (Faulted・Stopped) ら釦は解くが、番号は探し続ける (止まった後の Snapshot に却下の記録が出ることがある)
                // 261218Cl 変更前 (D364: RequestTracker.Observe へ移した)
                //if (trackedRequest > 0)
                //{
                //    var record = snapshot.Commands.FirstOrDefault(c => c.Number == trackedRequest);
                //    if (record is not null)
                //    {
                //        if (!record.Accepted) RejectedRequest = record;
                //        (trackedRequest, requestHeld) = (0, false);
                //    }
                //    else if (snapshot.State is SessionState.Faulted or SessionState.Stopped) requestHeld = false;
                //}
                requests.Observe(snapshot);
                //RebuildTimeline(snapshot); // 261218Cl 追加 (V2): 保持した配置の表は Snapshot ごとに (D370) // 261218Cl 変更前 (I60)
                //RebuildTimeline(snapshot, now); // 保持した配置の表は Snapshot ごとに (D370)。時計はこの Tick の時刻で (I60-D D396) // 261218Cl 変更前 (D364: ReplayState.Update の中で)
            }

            // 261218Cl 追加 (V2、D376): 3D の窓が描けない (隠れた・最小化) ら再生を一時停止 (位置は保つ)。GL が使えない・表が空なら Live へ
            // 261218Cl 変更前 (I60)
            //if (cursor.Mode == ReplayMode.Playing && !viewer.CanRender)
            //{
            //    cursor.Pause(now);
            //    replayBarDirty = true;
            //}
            //if (cursor.Mode != ReplayMode.Live && (timeline is not { Count: > 0 } || !viewer.GLUsable))
            //{
            //    cursor.GoLive();
            //    (sceneDataDirty, replayBarDirty) = (true, true);
            //}
            // 261218Cl 変更 (I60-D D390・D392・I60-P P351・P352): 一時停止は配置が同じでも説明を Paused に直す。GL の可否が替わったら操作欄を直し、
            // GL が使えない・表が空なら再生を解除する (縦線・注記・ドラッグも。GL を無効にした経路 = 描画・Fit・初期化に依らない)
            // 261218Cl 変更前 (D364: ReplayState.Update へ移した)
            //var glUsable = viewer.GLUsable;
            //if (glUsable != lastGLUsable) (lastGLUsable, replayBarDirty) = (glUsable, true);
            //if (cursor.Mode == ReplayMode.Playing && !viewer.CanRender && timeline is { } playing)
            //{
            //    cursor.Pause(playing, now);
            //    (sceneDataDirty, replayBarDirty) = (true, true);
            //}
            //if (cursor.Mode != ReplayMode.Live && (timeline is not { Count: > 0 } || !glUsable)) StopReplay();
            //FlushPendingSeek(); // 261218Cl 追加 (I62-D D407): グラフの縦線のドラッグ (この Tick までの最後の要求だけ。最新の表で選ぶ)
            // 261218Cl 変更 (D364、I65-D D432): 表の作り直し (新しい Snapshot なら)・描けない間の一時停止・解除・保留したドラッグ・表示する番号の確定を 1 つの操作で。
            // 再生の時計から表示する配置を決めるのも (旧: Live の数値の後。再生の状態は Live の数値に依らないので順は替えてよい)
            replay.Update(snapshot, now, viewer.GLUsable, viewer.CanRender);
            ApplyReplayChanges();

            var acquired = session.TryAcquireFrame();
            var frame = session.Frame;
            var liveValid = frame.Number != 0 && frame.RunId == session.RunId && frame.Cell is not null;
            if (liveValid && (acquired || valuesDirty))
            {
                // Sandbox の数値は Live の作業領域で (3D の配置・楕円体の d′ と混ぜない。D375・P333)
                var sample = liveDisplay.Compute(frame.Step, frame.Cell!, frame.X, frame.Y, frame.Z, frame.ImageX, frame.ImageY, frame.ImageZ, Magnification, lx, ly, lz, Periodic, FollowCenterOfMass);
                form.ShowFrame(frame, sample, lowLatticeConstantA);
                valuesDirty = false;
                //if (cursor.Mode == ReplayMode.Live) sceneDataDirty = true; // 261218Cl 変更前 (D364)
                if (replay.Mode == ReplayMode.Live) sceneDataDirty = true;
            }

            // 261218Cl 変更前 (D364: ReplayState.Update へ移した)
            //// 261218Cl 追加 (V2、P329・P330): 再生の時計から表示する配置を決める (表示した配置が替わったら 3D を作り直す)
            //if (cursor.Mode != ReplayMode.Live)
            //{
            //    try // 261218Cl 追加 (I60-D D393・I60-P P353): 再生だけの失敗は計算を止めずに Live へ
            //    {
            //        var mode = cursor.Mode;
            //        var index = cursor.Resolve(timeline!, now);
            //        if (cursor.Mode != mode) sceneDataDirty = true; // 終わりで一時停止 (配置が同じでも説明を Paused に。I60-D D390)
            //        if (cursor.Mode != mode || index != replayIndex) replayBarDirty = true;
            //        if (!ReferenceEquals(timeline![index].Frame, replayFrame)) sceneDataDirty = true;
            //        replayIndex = index;
            //    }
            //    catch (Exception ex)
            //    {
            //        StopReplay($"Replay stopped after an error: {ex.Message}");
            //    }
            //}

            if (sceneDataDirty) ComputeScene(frame, liveValid, snapshot);

            if (snapshotChanged || graphsDirty)
            {
                lastSnapshot = snapshot.Number;
                graphsDirty = false;
                form.ShowSnapshot(snapshot, lowLatticeConstantA);
            }
            if (replayBarDirty) UpdateReplayBar(snapshot);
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

    // 261218Cl 変更前 (I60)
    //void RebuildTimeline(SessionSnapshot snapshot)
    //{
    //    if (timeline is { } old && old.RunId == snapshot.RunId && old.SnapshotNumber == snapshot.Number) return;
    //    var shownBefore = cursor.Mode == ReplayMode.Paused && replayFrame is { } f ? f.Step : (long?)null;
    //    (timeline, timelineSnapshot, replayBarDirty) = (ReplayTimeline.FromSnapshot(snapshot, plan.TimeStepFs), snapshot, true);
    //    if (cursor.Mode == ReplayMode.Live) return;
    //    sceneDataDirty = true; // 楕円体の出典・熱力学の標本・間隔の説明が替わり得る
    //    if (shownBefore is { } before && timeline.Count > 0 && cursor.Resolve(timeline, Now()) is var i and >= 0 && timeline.StepAt(i) != before)
    //        replayNote = $"Stored frames were thinned: showing step {timeline.StepAt(i):N0} instead of {before:N0}.";
    //}
    #region 261218Cl 変更前 (D364: 表の作り直し・解除は ReplayState.Update・Stop・Clear へ移した)
    /// <summary>261218Cl 追加 (V2、D370〜D372・P331): Snapshot の配置の窓から再生の表を作り直す (同じ Snapshot なら作り直さない)。
    /// 一時停止中に間引きで表示する配置の歩が替わったら知らせる (再生の位置は歩で保つので、時計は替えない)。
    /// 261218Cl 変更 (I60-D D391・D393・I60-P P350・P353): 知らせるのは、同じ一時停止の位置を旧表と新表で引いて、旧表の歩が新表で消えた (前へ戻った) ときだけ
    /// (直前に描いた配置と比べると、▶ の直後の通常の Snapshot を間引きと取り違える)。表を作れなければ再生を解除して Live を続ける (計算は止めない)</summary>
    //void RebuildTimeline(SessionSnapshot snapshot, double now)
    //{
    //    if (timeline is { } old && old.RunId == snapshot.RunId && old.SnapshotNumber == snapshot.Number) return;
    //    ReplayTimeline next;
    //    try
    //    {
    //        next = ReplayTimeline.FromSnapshot(snapshot, plan.TimeStepFs);
    //    }
    //    catch (Exception ex)
    //    {
    //        (timeline, timelineSnapshot, timelineFailed) = (null, null, true);
    //        StopReplay($"Replay is not available: {ex.Message}");
    //        return;
    //    }
    //    if (timelineFailed) (timelineFailed, replayError, sceneDataDirty) = (false, "", true);
    //    var before = cursor.Mode == ReplayMode.Paused && timeline is { Count: > 0 } previous && previous.RunId == next.RunId ? previous.StepAt(cursor.Resolve(previous, now)) : (long?)null;
    //    (timeline, timelineSnapshot, replayBarDirty) = (next, snapshot, true);
    //    if (cursor.Mode == ReplayMode.Live) return;
    //    sceneDataDirty = true; // 楕円体の出典・熱力学の標本・間隔の説明が替わり得る
    //    if (before is { } b && next.Count > 0 && next.StepAt(cursor.Resolve(next, now)) is var shown && shown < b)
    //        replayNote = $"Stored frames were thinned: showing step {shown:N0} instead of {b:N0}.";
    //}

    /// <summary>261218Cl 追加 (I60-D D392・D393・I60-P P352・P353): 再生を解除して Live へ (位置・配置・ドラッグを捨て、縦線を消し、次の Tick で Live の配置と説明を作り直す)。
    /// reason が空でなければ、失敗の理由として Live の説明と Sandbox の注記に出す</summary>
    //void StopReplay(string reason = "")
    //{
    //    cursor.GoLive();
    //    (replayIndex, replayFrame, dragTimeline, replayError) = (-1, null, null, reason);
    //    (sceneDataDirty, replayBarDirty) = (true, true);
    //    pendingSeekPs = null; // 261218Cl 追加 (I62-D D407)
    //    form.SetReplayMarker(null); // グラフの縦線のドラッグも終わる (GraphControl は線が無くなるとドラッグを終える。I62-D D402・I62-P P365)
    //    form.SetReplayNote(reason);
    //    viewer.EndReplayDrag();
    //}

    /// <summary>261218Cl 追加 (V2): 再生を解除して表と位置を捨てる (リセット)。グラフの縦線と Sandbox の注記も消す</summary>
    //void ClearReplay()
    //{
    //    cursor.GoLive();
    //    (timeline, timelineSnapshot, replayFrame, replayIndex, replayNote, dragTimeline) = (null, null, null, -1, "", null);
    //    (replayError, timelineFailed, replayBarFailed) = ("", false, false); // 261218Cl 追加 (I60・I61-D D400)
    //    pendingSeekPs = null; // 261218Cl 追加 (I62-D D407)
    //    form.SetReplayMarker(null);
    //    form.SetReplayNote("");
    //    viewer.EndReplayDrag(); // 261218Cl 追加 (I60-D D394・I60-P P357)
    //    replayBarDirty = true;
    //}
    #endregion

    /// <summary>261218Cl 追加 (V2、D375〜D378・D382・D383・P332〜P336): 3D の配置を作る。Replay なら表示する配置 (その歩にすべてをそろえる)、Live なら最新のフレーム。
    /// 再生だけの失敗は計算を止めずに Live へ戻す (D377)</summary>
    void ComputeScene(SessionFrame frame, bool liveValid, SessionSnapshot snapshot)
    {
        //if (cursor.Mode != ReplayMode.Live && timeline is { } t && replayIndex >= 0) // 261218Cl 変更前 (D364)
        if (replay.Mode != ReplayMode.Live && replay.Timeline is { } t && replay.Index >= 0)
        {
            try
            {
                //ComputeReplayScene(t[replayIndex], timelineSnapshot ?? snapshot); // 261218Cl 変更前 (D364)
                ComputeReplayScene(t[replay.Index], replay.TimelineSnapshot ?? snapshot);
            }
            catch (Exception ex)
            {
                //cursor.GoLive(); // 261218Cl 変更前 (I60-D D393・I60-P P353: 理由が Live の説明に出なかった)
                //(replayNote, replayBarDirty) = ($"Replay stopped after an error: {ex.Message}", true);
                //StopReplay($"Replay stopped after an error: {ex.Message}"); // 261218Cl 変更前 (D364)
                replay.Stop($"Replay stopped after an error: {ex.Message}");
                ApplyReplayChanges();
            }
        }
        //if (cursor.Mode == ReplayMode.Live) // 261218Cl 変更前 (D364)
        if (replay.Mode == ReplayMode.Live)
        {
            //replayFrame = null; // 261218Cl 変更前 (D364: 前に解いた配置は ReplayState が持つ。I65-D D434)
            if (liveValid)
            {
                var cell = frame.Cell!;
                sceneDisplay.Compute(frame.Step, cell, frame.X, frame.Y, frame.Z, frame.ImageX, frame.ImageY, frame.ImageZ, Magnification, px, py, pz, Periodic, FollowCenterOfMass);
                (displayedCell, displayedStep, displayedTargetK, displayedReplay) = (cell, frame.Step, frame.TargetTemperatureK, false);
                replayWhere = SegmentName(frame.Segment); // 261218Cl 追加 (I60-P P358): 画像の説明にも Live の区間
                UpdateEllipsoids(cell, ellipsoidSource, "Ellipsoids: none yet (they come from a completed statistics interval).");
                sceneLabel = $"LIVE · step {frame.Step:N0} · t = {frame.TimeFs / 1000:F2} ps · {SegmentName(frame.Segment)}. "
                    + "Play, ◀ ▶ or the slider replay the stored frames (the run continues)."
                    + GreenFrameLine() + (replay.Error.Length > 0 ? "\r\n" + replay.Error : ""); // 261218Cl 追加 (I60-P P354・I60-D D393)。261218Cl 変更 (D364): replay.Error
            }
            form.SetReplayMarker(null);
            //form.SetReplayNote(""); // 261218Cl 変更前 (I60)
            //form.SetReplayNote(replayError); // 261218Cl 変更前 (D364)
            form.SetReplayNote(replay.Error);
        }
        (sceneDataDirty, sceneDirty) = (false, true);
    }

    /// <summary>261218Cl 追加 (V2): 再生の 1 枚から 3D の配置・数値・楕円体・説明を作る (P332: 歩・時刻・区間・目標温度・値・縦線はすべてこの配置の歩)</summary>
    void ComputeReplayScene(in ReplayEntry entry, SessionSnapshot snapshot)
    {
        var f = entry.Frame;
        var n = f.AtomCount;
        if (n != plan.AtomCount) throw new InvalidOperationException($"The stored frame has {n} atoms, not {plan.AtomCount}.");
        var r = f.PositionsA;
        var im = f.Images;
        for (var i = 0; i < n; i++)
            (rx[i], ry[i], rz[i], rix[i], riy[i], riz[i]) = (r[3 * i], r[3 * i + 1], r[3 * i + 2], im[3 * i], im[3 * i + 1], im[3 * i + 2]);
        var cell = Cell.Create(f.H);
        var sample = sceneDisplay.Compute(f.Step, cell, rx, ry, rz, rix, riy, riz, Magnification, px, py, pz, Periodic, FollowCenterOfMass);
        var target = entry.Segment switch
        {
            RunSegment.LowEquilibration or RunSegment.LowStatistics => plan.LowTemperatureK,
            RunSegment.HighEquilibration or RunSegment.HighStatistics => plan.HighTemperatureK,
            _ => (double?)null, // 歩 0 (開始の前の表示に合わせて省く。D383)
        };
        //(displayedCell, displayedStep, displayedTargetK, displayedReplay, replayFrame) = (cell, f.Step, target, true, f); // 261218Cl 変更前 (D364)
        (displayedCell, displayedStep, displayedTargetK, displayedReplay) = (cell, f.Step, target, true);
        replayWhere = entry.Segment is null ? "initial configuration" : $"{SegmentName(entry.Segment)}, stored every {entry.Stride} steps";

        // 楕円体: その配置の区間の、その歩を含む最新の確定版 (D382・P335)
        var source = ReplayTimeline.EllipsoidSource(snapshot.CompletedResults, entry, snapshot.TimelineThroughStep, out var status);
        var latest = entry.Segment is { } seg ? ReplayTimeline.LatestCompleted(snapshot.CompletedResults, seg, entry.BaseStep) : null;
        var absent = status switch
        {
            ReplayEllipsoidStatus.NotStatistics => entry.Segment is null ? "Ellipsoids: none for the initial configuration."
                : "Ellipsoids: none for equilibration frames (they come from the completed statistics interval that holds the frame).",
            ReplayEllipsoidStatus.NotCompleted => "Ellipsoids: none yet for this interval (it has no completed version).",
            ReplayEllipsoidStatus.AfterCompleted => $"Ellipsoids: none for this step; the last completed version v{latest?.Version} ends at step {latest?.ThroughStep:N0} (the interval is being extended).",
            _ => $"Ellipsoids: not shown; the completed version v{latest?.Version} goes beyond the recorded frames.",
        };
        UpdateEllipsoids(cell, source, absent, replay: true);

        // 数値: a・RMS・距離は全部の配置で、T・P は同じ (区間, b, 歩) の熱力学の標本があるときだけ (補間・持ち越しをしない。D383・P334)
        var a = Math.Cbrt(cell.VolumeA3) / plan.CellsPerEdge;
        var thermo = ReplayTimeline.TryFindThermodynamic(snapshot.Thermodynamic, entry, out var ts)
            ? $"T = {ts.TemperatureK:F1} K · P = {(ts.PressureEvPerA3 is { } p ? $"{p * MPa:F1} MPa" : "—")} · " : "T, P: no sample at this step · ";
        //var count = timeline?.Count ?? 0; // 261218Cl 変更前 (D364)
        //var state = cursor.Mode == ReplayMode.Playing ? "Playing" : "Paused";
        var count = replay.Timeline?.Count ?? 0;
        var state = replay.Mode == ReplayMode.Playing ? "Playing" : "Paused";
        var targetText = target is { } tk ? $" · target {tk:F2} K" : "";
        var spacing = entry.Segment is null ? "Initial configuration (static FCC)."
            : entry.Stride == entry.InitialStride
                ? $"Stored every {entry.Stride} steps ({entry.Stride * plan.TimeStepFs / 1000:F3} ps): snapshots only; fast vibrations may appear slower or irregular."
                : $"Thinned to every {entry.Stride} steps ({entry.Stride * plan.TimeStepFs / 1000:F3} ps): fast vibrations may be aliased."; // P337
        replayValues = $"{thermo}a = {a:F4} Å · RMS = {Math.Sqrt(sample.MeanSquaredDisplacementA2):F3} Å · A #{SelectedA + 1}–B #{SelectedB + 1} = {sample.SelectedDistanceA:F3} Å (at this step)";
        sceneLabel = $"REPLAY · {state} · {SegmentName(entry.Segment)} · step {f.Step:N0} · t = {f.Step * plan.TimeStepFs / 1000:F2} ps{targetText} · frame {entry.Index + 1:N0} of {count:N0}\r\n"
            //+ replayValues + "\r\n" + spacing + (replayNote.Length > 0 ? "\r\n" + replayNote : "") // 261218Cl 変更前 (D364)
            + replayValues + "\r\n" + spacing + (replay.Note.Length > 0 ? "\r\n" + replay.Note : "")
            + GreenFrameLine(); // 261218Cl 追加 (I60-P P354)
        form.SetReplayMarker(f.Step * plan.TimeStepFs / 1000); // 縦線は表示した配置の時刻 (D380・P332)
        form.SetReplayNote($"3D replay {state.ToLowerInvariant()} at step {f.Step:N0} (t = {f.Step * plan.TimeStepFs / 1000:F2} ps). The values above and the buttons act on the live run.");
    }

    /// <summary>261218Cl 追加 (I60-P P354): 緑の枠の出典の行 (3D の窓にも。枠を描くときだけ、楕円体の表示に依らない)</summary>
    string GreenFrameLine() => lowLatticeConstantA is not null && lowFrameNote.Length > 0 ? "\r\n" + lowFrameNote : "";

    /// <summary>261218Cl 追加 (V2): 区間の名前 (画面)</summary>
    static string SegmentName(RunSegment? segment) => segment switch
    {
        RunSegment.LowEquilibration => "low-T equilibration",
        RunSegment.LowStatistics => "low-T statistics",
        RunSegment.HighEquilibration => "high-T equilibration",
        RunSegment.HighStatistics => "high-T statistics",
        _ => "initial configuration",
    };

    /// <summary>261218Cl 追加 (V2、D379): 再生の操作欄 (配置が 2 つ以上で、GL が使えるときだけ。トラックバーの値は表示している配置の番号、Live なら最後の配置)。
    /// 261218Cl 変更 (I61-D D400): 失敗したら再生を止め (計算は止めない)、リセットまで更新を繰り返さない</summary>
    void UpdateReplayBar(SessionSnapshot? snapshot)
    {
        replayBarDirty = false;
        //if (replayBarFailed) return; // 261218Cl 変更前 (D364)
        if (replay.BarFailed) return;
        try
        {
            //var t = timeline; // 261218Cl 変更前 (D364)
            var t = replay.Timeline;
            var count = t?.Count ?? 0;
            var enabled = t is not null && count >= 2 && viewer.GLUsable && !Resetting;
            //var index = cursor.Mode == ReplayMode.Live ? count - 1 : replayIndex; // 261218Cl 変更前 (D364)
            var index = replay.Mode == ReplayMode.Live ? count - 1 : replay.Index;
            var heat = snapshot?.Progress?.HeatAppliedAtStep is { } h && t is not null && t.IndexAtOrBefore(h - 1) >= 0;
            //viewer.UpdateReplayBar(new FormMDViewer.ReplayBarState(enabled, cursor.Mode, (int)Math.Min(int.MaxValue, count), (int)Math.Clamp(index, 0, int.MaxValue), enabled && heat)); // 261218Cl 変更前 (D364)
            viewer.UpdateReplayBar(new FormMDViewer.ReplayBarState(enabled, replay.Mode, (int)Math.Min(int.MaxValue, count), (int)Math.Clamp(index, 0, int.MaxValue), enabled && heat));
        }
        catch (Exception ex)
        {
            //replayBarFailed = true; // 261218Cl 変更前 (D364)
            //StopReplay($"Replay controls failed: {ex.Message} (Reset to try again)");
            replay.FailBar($"Replay controls failed: {ex.Message} (Reset to try again)");
            ApplyReplayChanges();
        }
    }

    #region 261218Cl 変更前 (D364: 再生の操作は ReplayState へ移した。新しい操作は下)
    /// <summary>261218Cl 追加: 再生と一時停止の切り替え</summary>
    //public void ReplayPlayPause()
    //{
    //    FlushPendingSeek(); // 261218Cl 追加 (I63-D D427・I63-P P388): ドラッグで選んだ位置から
    //    if (timeline is not { Count: >= 2 } t || !viewer.GLUsable || replayBarFailed) return; // 261218Cl 変更 (I61-D D400): replayBarFailed を足した
    //    var now = Now();
        //if (cursor.Mode == ReplayMode.Playing) cursor.Pause(now); // 261218Cl 変更前 (I60)
    //    if (cursor.Mode == ReplayMode.Playing) cursor.Pause(t, now); // 終わりを越えていれば最後の配置で止める (I60-D D389・I60-P P349)
    //    else cursor.Play(t, now);
    //    AfterReplayOperation();
    //}

    /// <summary>261218Cl 追加: Live へ (新着を待たず、手元のフレームで描き直す。P343)</summary>
    //public void ReplayLive()
    //{
    //    if (cursor.Mode == ReplayMode.Live) return;
    //    cursor.GoLive();
    //    (valuesDirty, replayIndex, pendingSeekPs) = (true, -1, null); // 261218Cl 変更 (I62-D D407): pendingSeekPs を足した
    //    AfterReplayOperation();
    //}

    /// <summary>261218Cl 追加: 1 枚送り (delta = ±1)。Live からは最後の配置を基準に</summary>
    //public void ReplayStep(int delta)
    //{
    //    FlushPendingSeek(); // 261218Cl 追加 (I63-D D427・I63-P P388): ドラッグで選んだ位置の次へ
    //    if (timeline is not { Count: >= 2 } t) return;
    //    var from = cursor.Mode == ReplayMode.Live ? t.Count - 1 : replayIndex;
    //    ReplaySeek(t, Math.Clamp(from + delta, 0, t.Count - 1));
    //}

    /// <summary>261218Cl 追加 (P328): 加熱の直前 (HeatAppliedAtStep − 1 以下の最後の配置) へ</summary>
    //public void ReplayBeforeHeating()
    //{
    //    pendingSeekPs = null; // 261218Cl 追加 (I63-D D427・I63-P P388): 位置を直接選ぶ操作は、古いドラッグの要求を捨てる
    //    if (timeline is not { Count: >= 2 } t || timelineSnapshot?.Progress?.HeatAppliedAtStep is not { } h) return;
    //    var i = t.IndexAtOrBefore(h - 1);
    //    if (i >= 0) ReplaySeek(t, i);
    //}

    /// <summary>261218Cl 追加 (D379): トラックバーの番号へ。ドラッグの間は始めた時点の表で番号を歩にする</summary>
    //public void ReplaySeekIndex(int index)
    //{
    //    pendingSeekPs = null; // 261218Cl 追加 (I63-D D427・I63-P P388)
    //    if ((dragTimeline ?? timeline) is not { Count: >= 2 } t) return;
    //    ReplaySeek(t, Math.Clamp(index, 0, t.Count - 1));
    //}

    /// <summary>261218Cl 追加: グラフの縦線のドラッグから。時刻 ps (歩 0 から) を控え、次の Tick で最も近い配置へ (I62-D D407: マウスの移動ごとに配置を作り直さない)。
    /// 番号でなく時刻で選ぶので、ドラッグの間に表が間引かれても位置はずれない (I62-D D406・I62-P P368)。縦線は再生の間だけ出るので、Live では何もしない</summary>
    //public void ReplaySeekTime(double ps)
    //{
    //    if (cursor.Mode == ReplayMode.Live || !double.IsFinite(ps)) return;
    //    pendingSeekPs = ps;
    //}

    /// <summary>261218Cl 追加 (I62-D D406・I62-P P368): グラフの縦線のドラッグの始まり (true) と終わり (false)。再生中につかんだら、その時点で一時停止する。
    /// 261218Cl 変更 (I63-D D428): 終わりでは、ドラッグの間に保留したグラフの更新を次の Tick に予約する (Tick の通常の描画の経路で最新の Snapshot から)</summary>
    //public void ReplayGraphDrag(bool dragging, bool graphsDeferred = false)
    //{
    //    if (!dragging)
    //    {
    //        if (graphsDeferred) graphsDirty = true;
    //        return;
    //    }
    //    if (cursor.Mode != ReplayMode.Playing || timeline is not { } t || replayBarFailed) return;
    //    cursor.Pause(t, Now());
    //    AfterReplayOperation();
    //}

    /// <summary>261218Cl 追加 (I62-P P367・I62-D D407・D408): 時刻 ps に最も近い配置へ (前後の配置の時刻と ps のまま比べる)。
    /// 261218Cl 変更 (I63-D D426・I63-P P386・P387): 同じ配置なら作り直さない省略をやめた (間引きの直後に新旧の表の番号を取り違え、つかんだ時点の一時停止とも食い違うため)。
    /// 選んだ配置を 3D・説明・縦線まで作り直す (保留を Tick ごとに 1 つにまとめているので、作り直しは Tick ごとに高々 1 回)</summary>
    //void ApplySeekTime(double ps)
    //{
    //    if (timeline is not { Count: >= 2 } t || cursor.Mode == ReplayMode.Live) return;
    //    ReplaySeek(t, t.IndexNearestTime(ps));
    //}

    /// <summary>261218Cl 追加 (I63-D D427・I63-P P388): 保留したドラッグの時刻を先に適用する (いまの位置を基準にする操作 = Play・1 枚送り・速さの前。後から受けた操作を古い要求で上書きしない)</summary>
    //void FlushPendingSeek()
    //{
    //    if (pendingSeekPs is not { } ps) return;
    //    pendingSeekPs = null;
    //    ApplySeekTime(ps);
    //}

    /// <summary>261218Cl 追加 (D379): トラックバーのドラッグの始まりと終わり</summary>
    //public void ReplayTrack(bool dragging) => (dragTimeline, replayBarDirty) = (dragging ? timeline : null, true);

    /// <summary>261218Cl 追加: 再生の速さ (ps/s)</summary>
    //public void SetReplaySpeed(double psPerSecond)
    //{
    //    FlushPendingSeek(); // 261218Cl 追加 (I63-D D427・I63-P P388)
        //cursor.SetSpeed(psPerSecond, Now()); // 261218Cl 変更前 (I60)
    //    var mode = cursor.Mode;
    //    cursor.SetSpeed(psPerSecond, timeline, Now()); // 終わりを越えていれば最後の配置で止める (I60-D D389)
    //    if (cursor.Mode != mode) sceneDataDirty = true;
    //    replayBarDirty = true;
    //}

    //void ReplaySeek(ReplayTimeline t, long index)
    //{
        //if (!viewer.GLUsable) return; // 261218Cl 変更前 (I61-D D400)
    //    if (!viewer.GLUsable || replayBarFailed) return;
        //cursor.Seek(t.StepAt(index)); // 261218Cl 変更前 (I60)
        //AfterReplayOperation();
    //    var step = t.StepAt(index);
    //    cursor.Seek(step);
    //    AfterReplayOperation();
        // 261218Cl 追加 (I60-P P350): ドラッグを始めた時点の表で選んだ歩が、いまの表で間引かれていたら知らせる
    //    if (replayIndex >= 0 && timeline is { } current && current.StepAt(replayIndex) is var shown && shown < step)
    //        replayNote = $"Stored frames were thinned: showing step {shown:N0} instead of {step:N0}.";
    //}

    /// <summary>操作の後: 注記を消し、配置と操作欄を作り直す (次の Tick を待たずに表示の番号を決める)</summary>
    //void AfterReplayOperation()
    //{
        //replayNote = ""; // 261218Cl 変更前 (I60)
    //    (replayNote, replayError) = ("", "");
    //    replayIndex = cursor.Mode == ReplayMode.Live || timeline is null ? -1 : cursor.Resolve(timeline, Now());
    //    (sceneDataDirty, replayBarDirty) = (true, true);
    //}
    #endregion

    #region 保存 (261218Cl 追加 V3a、設計書 §8.15、codex2 I62-D D413〜D415・I62-P P381)
    /// <summary>261218Cl 追加 (V3a): 次の開始で使う配置の保持の間隔 (実験の間は替えない。窓の選択は実験が無いときだけ)</summary>
    public void SetConfigurationStride(int steps)
    {
        if (steps is not (50 or 20)) throw new ArgumentOutOfRangeException(nameof(steps), steps, "The stored-frame interval is 50 or 20 steps.");
        if (Source != SandboxSource.Ready) return; // 261218Cl 追加 (I67-D D453): 実験の間は替えない (釦の更新の前の操作も)
        ConfigurationStride = steps;
    }

    /// <summary>261218Cl 追加 (V3a): いまの実験を run.extxyz と run.extxyz.json に保存する (同時に 1 件)。
    /// ダイアログを開く前に Snapshot を 1 回だけ写して中身を決め (D413)、名前を選んで確認した後に背景で書く (計算・加熱・延長は続けてよい。UI のスレッドで待たない)。
    /// 終わったら結果を示す。取り消しの要求の後でも公開を終えたら成功、失敗と取り消しでは残った可能性のあるパスを示して消さない (D414)。
    /// 261218Cl 変更 (I67-D D449): どの段で例外が出ても状態を戻す (選んでいる間なら Abandon、書き始めたら背景の終わりを待って必ず 1 回 Finish、閉じる保留は finally で)。
    /// 結果の表示の失敗は保存の失敗として扱わない。この Task は例外を出さない</summary>
    public async Task SaveAsync()
    {
        if (disposed || session is null || !saving.TryChoose()) return;
        var close = false;
        try
        {
            TrajectoryExportLayout layout;
            string? path;
            try
            {
                layout = TrajectoryExportLayout.Create(TrajectoryExportSource.Capture(session));
                if (layout.EmptyReason != TrajectoryEmptyReason.None)
                {
                    form.ShowSaveOutcome($"There is no frame to save ({layout.EmptyReason}).", false);
                    return;
                }
                path = form.ChooseSavePath(SandboxSaveText.Summary(layout));
            }
            catch (Exception e)
            {
                if (!disposed) form.ShowSaveOutcome($"The save could not be prepared: {e.Message}", false);
                return;
            }
            if (path is null || disposed) return;
            var progress = new TrajectoryExportProgress();
            var cancellation = saving.Begin(progress, layout.FrameCount);
            (TrajectoryExportPublished? published, Exception? error) = (null, null);
            try // Begin の後は、背景を起こせなかったときも含めて必ず 1 回 Finish (I68-D D457)
            {
                var task = Task.Run(() => TrajectoryExportFiles.Publish(layout, path, path + ".json", cancellation: cancellation, progress: progress));
                try
                {
                    form.RefreshButtons();
                }
                catch (Exception e)
                {
                    Debug.WriteLine($"MD Sandbox: the buttons could not be refreshed while saving: {e}");
                }
                published = await task;
            }
            catch (Exception e)
            {
                error = e;
            }
            finally
            {
                close = saving.Finish();
            }
            if (disposed || form.IsDisposed) return;
            var (text, saved) = SandboxSaveText.Outcome(published, error);
            // 閉じるのを保留していたら、ただの取り消し (残った可能性のあるパスが無い) は黙って閉じる。ほかは結果を示してから閉じる
            if (!close || saved || error is not OperationCanceledException || error.Data[TrajectoryExportFiles.LeftPathsKey] is string[] { Length: > 0 })
                form.ShowSaveOutcome(text, saved);
        }
        catch (Exception e)
        {
            Debug.WriteLine($"MD Sandbox: the save could not report its result: {e}");
        }
        finally
        {
            saving.Abandon(); // 選んでいる間に抜けたときだけ Idle に戻す (書いている間・終えた後は何もしない)
            try
            {
                if (!disposed && !form.IsDisposed) form.RefreshButtons();
            }
            catch (Exception e)
            {
                Debug.WriteLine($"MD Sandbox: the buttons could not be refreshed after saving: {e}");
            }
            var owner = closeAfterSave;
            if (close)
            {
                closeAfterSave = null;
                if (owner is { IsDisposed: false, Disposing: false, IsHandleCreated: true })
                {
                    try
                    {
                        owner.BeginInvoke(() =>
                        {
                            try
                            {
                                if (!owner.IsDisposed) owner.Close(); // 予約の後に閉じられていたら何もしない (I68-D D459)
                            }
                            catch (Exception e)
                            {
                                Debug.WriteLine($"MD Sandbox: the main window could not be closed after saving: {e}");
                            }
                        });
                    }
                    catch (Exception e)
                    {
                        Debug.WriteLine($"MD Sandbox: the main window could not be closed after saving: {e}");
                    }
                }
            }
        }
    }

    /// <summary>261218Cl 追加 (V3a): 保存の取り消しを要求する (終わりは Save が示す)</summary>
    public void CancelSave()
    {
        if (saving.Cancel()) form.RefreshButtons();
    }

    /// <summary>261218Cl 追加 (V3a、D414): 主画面を閉じる操作。保存の間なら取り消しを要求し、閉じるのを保留して true (保存が終わったら main を閉じ直す)。
    /// ほかは false (そのまま閉じてよい)</summary>
    public bool HoldClose(Form main)
    {
        if (disposed || !saving.HoldClose()) return false;
        closeAfterSave = main;
        try
        {
            form.RefreshButtons();
        }
        catch (Exception e) // 釦の更新の失敗で保留の判定を壊さない (I68-D D458)
        {
            Debug.WriteLine($"MD Sandbox: the buttons could not be refreshed while holding the close: {e}");
        }
        return true;
    }
    #endregion

    #region 再生の操作 (261218Cl 追加 V2、D376・D379・P328。261218Cl 変更 (D364、I65-D D432〜D436): 判定は ReplayState に。GL の可否は操作のたびに渡す)
    /// <summary>261218Cl 追加: 再生と一時停止の切り替え</summary>
    public void ReplayPlayPause()
    {
        replay.PlayPause(Now(), viewer.GLUsable);
        ApplyReplayChanges();
    }

    /// <summary>261218Cl 追加: Live へ (新着を待たず、手元のフレームで描き直す。P343)</summary>
    public void ReplayLive()
    {
        if (replay.Live()) valuesDirty = true;
        ApplyReplayChanges();
    }

    /// <summary>261218Cl 追加: 1 枚送り (delta = ±1)。Live からは最後の配置を基準に</summary>
    public void ReplayStep(int delta)
    {
        replay.Step(delta, Now(), viewer.GLUsable);
        ApplyReplayChanges();
    }

    /// <summary>261218Cl 追加 (P328): 加熱の直前 (HeatAppliedAtStep − 1 以下の最後の配置) へ</summary>
    public void ReplayBeforeHeating()
    {
        replay.BeforeHeating(Now(), viewer.GLUsable);
        ApplyReplayChanges();
    }

    /// <summary>261218Cl 追加 (D379): トラックバーの番号へ。ドラッグの間は始めた時点の表で番号を歩にする</summary>
    public void ReplaySeekIndex(int index)
    {
        replay.SeekIndex(index, Now(), viewer.GLUsable);
        ApplyReplayChanges();
    }

    /// <summary>261218Cl 追加: グラフの縦線のドラッグから。時刻 ps (歩 0 から) を控え、次の Tick で最も近い配置へ (I62-D D407: マウスの移動ごとに配置を作り直さない)</summary>
    public void ReplaySeekTime(double ps) => replay.SeekTime(ps);

    /// <summary>261218Cl 追加 (I62-D D406・I62-P P368): グラフの縦線のドラッグの始まり (true) と終わり (false)。再生中につかんだら、その時点で一時停止する。
    /// 261218Cl 変更 (I63-D D428): 終わりでは、ドラッグの間に保留したグラフの更新を次の Tick に予約する (Tick の通常の描画の経路で最新の Snapshot から)</summary>
    public void ReplayGraphDrag(bool dragging, bool graphsDeferred = false)
    {
        if (!dragging)
        {
            if (graphsDeferred) graphsDirty = true;
            return;
        }
        replay.GrabGraph(Now());
        ApplyReplayChanges();
    }

    /// <summary>261218Cl 追加 (D379): トラックバーのドラッグの始まりと終わり</summary>
    public void ReplayTrack(bool dragging)
    {
        replay.Track(dragging);
        ApplyReplayChanges();
    }

    /// <summary>261218Cl 追加: 再生の速さ (ps/s)</summary>
    public void SetReplaySpeed(double psPerSecond)
    {
        replay.SetSpeed(psPerSecond, Now(), viewer.GLUsable);
        ApplyReplayChanges();
    }

    /// <summary>261218Cl 追加 (D364、I65-D D433): 再生の状態の更新の要求を取り出して、自分の旗に足す。UI を触る前に取り出すので、後片付けの UI からの呼び戻し
    /// (縦線を消す → グラフのドラッグの終わり、トラックバーのドラッグの終わり) が足した要求は次の取り出しに残る。後片付け = 縦線を消し、注記を失敗の理由にし、トラックバーのドラッグを終える</summary>
    void ApplyReplayChanges()
    {
        var c = replay.TakeChanges();
        if (c.RecomputeScene) sceneDataDirty = true;
        if (c.RefreshBar) replayBarDirty = true;
        if (!c.Cleanup) return;
        form.SetReplayMarker(null); // グラフの縦線のドラッグも終わる (GraphControl は線が無くなるとドラッグを終える。I62-D D402・I62-P P365)
        form.SetReplayNote(replay.Error);
        viewer.EndReplayDrag();
    }
    #endregion

    /// <summary>261217Cl 追加 (V1b、D341・D342・P297・P299・P300・P302): 選んだ 2 原子の楕円体を、いまの 3D の配置 (直前の sceneDisplay.Compute) とセル H(t) から作る。
    /// 中心 = 表示の位置 + m·H·(μᵢ − d′ᵢ) (球と同じ周期像)、形 = m²·H·Cᵢ·Hᵀ の 50 % (正定値でなければ描かない)。色は低温 = 緑、高温 = 赤。
    /// 261218Cl 変更 (V2、D382・P335・P336): 出典と、無いときの説明を引数に (Live は最新の統計の区間の確定版、Replay はその配置の区間の版)</summary>
    void UpdateEllipsoids(Cell cell, IntervalResult? source, string absent, bool replay = false)
    {
        (ellipsoidA, ellipsoidB) = (null, null);
        if (source is null)
        {
            ellipsoidNote = absent;
            return;
        }
        var label = $"{(source.Segment == RunSegment.LowStatistics ? "low" : "high")}-temperature statistics v{source.Version}, steps {source.BaseStep + 1:N0}–{source.ThroughStep:N0}"
            + (replay ? " (the interval of this frame)" : "");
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
            var dp = sceneDisplay.CenteredDisplacement(id); // 3D の配置を計算した作業領域の d′ (Live の数値の計算と混ぜない。D375・P333)
            var centre = new Vec3d(px[id], py[id], pz[id]) + m * (h * (atom.MeanDisplacementFractional - dp));
            if (!ProbabilityEllipsoid.TryHalfAxes(ProbabilityEllipsoid.ToCartesian(atom.CovarianceFractional, h), m, out var half) || !centre.IsFinite) return null;
            return new FormMDViewer.EllipsoidShape(centre, half, color);
        }
        ellipsoidA = Shape(SelectedA, out var ua);
        ellipsoidB = Shape(SelectedB, out var ub);
        var missing = ellipsoidA is null || ellipsoidB is null ? " (not drawn where the covariance is not positive definite)" : "";
        ellipsoidNote = $"Gaussian 50 % ellipsoids, {label}, mapped to the {(replay ? "cell of this frame" : "current cell")}, ×{m:0} like the displacements{missing}. Not a maximum displacement.\r\n"
            + $"A {ua ?? "—"}   B {ub ?? "—"}";
    }

    /// <summary>描ける (表示中・最小化でない・GL が使える) ときだけ、いまの表示の位置で描き直す。GL の失敗は 3D の窓だけを無効にする (D321)。
    /// 261218Cl 変更 (V2・I59-P P346): 説明の欄と再生の欄は描いた後に替える。GL が使えて隠れているだけなら、最後に描いた絵の説明を保つ (GL が無いときだけ独立に替える)</summary>
    void DrawScene()
    {
        if (!sceneDirty || displayedCell is null) return;
        try
        {
            if (!viewer.CanRender)
            {
                if (!viewer.GLUsable)
                {
                    viewer.ShowInfo(EllipsoidNote);
                    viewer.ShowReplayText(sceneLabel);
                }
                return;
            }
            viewer.UpdateScene(px, py, pz, displayedCell.H, lowLatticeConstantA * plan.CellsPerEdge, SelectedA, SelectedB,
                ShowEllipsoids ? ellipsoidA : null, ShowEllipsoids ? ellipsoidB : null);
            viewer.ShowInfo(EllipsoidNote);
            viewer.ShowReplayText(sceneLabel);
            (ImageCaption, ImageFileName) = (CaptionNow(), displayedReplay ? $"MD_Sandbox_step{displayedStep}_replay.png" : $"MD_Sandbox_step{displayedStep}.png"); // 描き終えた配置の説明 (I57-P P314・I59-P P344)
        }
        catch (Exception ex)
        {
            viewer.DisableGL($"3D drawing failed: {ex.Message}");
            //cursor.GoLive(); // 261218Cl 追加 (V2、D376): GL が無ければ再生しない // 261218Cl 変更前 (I60)
            //replayBarDirty = true;
            //StopReplay(); // GL が無ければ再生しない (縦線・注記も消し、Live の説明を作り直す。I60-D D392・I60-P P352) // 261218Cl 変更前 (D364)
            replay.Stop(); // GL が無ければ再生しない (縦線・注記も消し、Live の説明を作り直す。I60-D D392・I60-P P352)
            ApplyReplayChanges();
        }
        sceneDirty = false;
    }

    /// <summary>261217Cl 追加: 終わり (主画面を閉じたとき・窓が破棄されたとき)。計算を止め (背景のスレッドなので待ちは短く)、GL の後片付けをしてから窓を破棄する
    /// (片付けが失敗しても窓は破棄する。D321・P290)</summary>
    public void Dispose()
    {
        if (disposed) return;
        disposed = true;
        saving.Cancel(); // 261218Cl 追加 (V3a): 閉じるのを保留しない終了 (Windows の終了など) では取り消しだけ要求する (背景のスレッドなのでプロセスの終了は妨げない)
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
