#nullable enable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Windows.Forms;
using Crystallography;
using Crystallography.Controls;
using Crystallography.MD.Execution;
using Crystallography.MD.Model;
using ReciPro.MDSimulation.Presentation; // 261218Cl 追加 (D364)
using Crystallography.MD.Runs;

namespace ReciPro.MDSimulation;

/// <summary>261217Cl 追加 (MD Sandbox の試作 V1a、設計書 §1.10・§8.12、codex2 I54-D D303・D314・D315・I54-P P260〜P265): 標準の加熱実験の操作と数値・グラフの窓。
/// 数値の欄はフレーム (いま見ている歩) から、状態・グラフは Snapshot (観測した標本) から (同じ歩とは限らない)。グラフの横軸は物理時間 (ps)。
/// 4 枚: T (目標の階段線つき。加熱の確定した歩で替わる)・a (低温の ā の水平線つき)・格子点からの RMS・反射 R₁₁₁・R₂₂₂・R₂₀₀
/// (既定は直近 50 構造標本の移動窓の複素平均の強度。累積に切り替えられる。どちらも区間をまたがず、間引きの前に全標本から求める)。
/// 区間の境目・欠測で線を切るため、線の切れ目ごとに別の Profile にする (GraphControl は NaN を除いて前後をつなぐ。D314・P261)。× は隠すだけ (隠れている間は計算を一時停止する。Controller)。
/// I55 の直し: 横軸は 4 枚とも 0〜いまの時刻 (データの範囲から自動で決めさせない。D322・P274)、マウスの操作 (対数軸など) は止め、軸の名前を出す (P275)。圧力は MPa (P282)。
/// 原子の ID は書き出し (extxyz・JSON の pairIds) と同じ 1 始まりで示す (D328・P291)。
/// 261217Cl 追加 (V1b、codex2 I56-D D338・D344〜D347・I56-P P292・P303〜P308): 選んだ対 (表示) と統計の対 (開始の時点で固定) を分けて示す (実験の条件は Controller から読み、複製を持たない)。
/// 区間の推定値 (統計の区間ごとに 1 組 = 確定した最新版か、同じ区間のより先まで観測した途中の結果) を、グラフに平均と ±1 SE の線で、状態の欄に値 ± SE と状態で示す
/// (平衡化の区間には出さない。グラフの終わりより先まで集計した結果は線にしない。SE を広げて見せない)。膨張率 ā_high/ā_low − 1 の SE は比の誤差伝播 (独立の近似)。
/// 延長の釦は段階で文言を替え、加熱・延長の要求の結果が届くまで両方を止める。
/// 261218Cl 追加 (V2、設計書 §8.14、codex2 I59-D D378・D380・I59-P P340〜P342): 3D の窓が保持した配置を再生している間も、この窓の数値と釦は Live の実験のもの
/// (数値の欄に「Live」と再生の位置を添える)。グラフ 4 枚に再生している配置の時刻の縦線 (GraphControl.VerticalLines。位置だけ替えるときは Draw だけで、全標本の集計をやり直さない)</summary>
internal partial class FormMDSimulation : FormBase
{
    const int ReflectionWindow = 50;
    readonly MDViewerController controller;
    readonly StandardHeatingPlan plan;
    //readonly ObservationPlan observation; // 261217Cl 変更前 (V1b: 対は Controller から)
    readonly List<PlotPoint> work = [];
    double? lowLatticeConstantA;
    SessionSnapshot? shownSnapshot; // 261217Cl 追加 (V1b): 釦の状態の再計算に使う最後の Snapshot
    string valuesText = "", replayNote = ""; // 261218Cl 追加 (V2): 数値の欄 (Live) と、3D の再生の位置の注記
    double? replayMarkerPs; // 261218Cl 追加 (V2): グラフの再生の位置の縦線 (ps、無ければ null)
    bool graphsDeferred; // 261218Cl 追加 (I62-D D406・I62-P P368・I63-D D428): 縦線のドラッグの間にグラフの更新を保留した (ドラッグの終わりに Controller の次の Tick で最新の Snapshot から)
    bool replayMarkerDirty; // 261218Cl 追加 (I63-P P387): 縦線をドラッグした (次の SetReplayMarker は同じ時刻でも 4 枚に設定し直す)

    /// <summary>261217Cl 追加</summary>
    //public FormMDSimulation(MDViewerController controller, StandardHeatingPlan plan, ObservationPlan observation) // 261217Cl 変更前 (V1b)
    public FormMDSimulation(MDViewerController controller, StandardHeatingPlan plan)
    {
        InitializeComponent();
        ApplyLocalization(); // 261219Cl 追加 (U1)
        //(this.controller, this.plan, this.observation) = (controller, plan, observation); // 261217Cl 変更前 (V1b)
        (this.controller, this.plan) = (controller, plan);
        //comboBoxMagnification.SelectedIndex = 1; // ×2 // 261217Cl 変更前 (V1b: 3D の窓へ)
        comboBoxReflections.SelectedIndex = 0; // 移動窓
        comboBoxStride.SelectedIndex = 0; // 261218Cl 追加 (V3a): 50 歩ごと
        //labelPlan.Text = $"Ar (Lennard-Jones), {plan.AtomCount} atoms (FCC {plan.CellsPerEdge}×{plan.CellsPerEdge}×{plan.CellsPerEdge}), "
        //    + $"T = {plan.LowTemperatureK:F1} K → {plan.HighTemperatureK:F1} K, P = {plan.PressureEvPerA3 * MPa:F2} MPa, Δt = {plan.TimeStepFs:F2} fs, "
        //    + $"atoms A–B = {observation.PairA + 1}–{observation.PairB + 1} (IDs from 1, as in the exported files)"; // 261217Cl 変更前 (V1b: UpdatePlan)
        UpdatePlan();
        FormMDSimulation_Resize(this, EventArgs.Empty); // 261219Cl 追加 (指摘 1): 最初の幅で折り返す
        SetGraph(graphControlTemperature, "Temperature (grey: target)", "T (K)");
        SetGraph(graphControlLattice, "Lattice constant a = ∛V / nc (green: low-temperature ā)", "a (Å)");
        SetGraph(graphControlRms, "RMS displacement from the lattice points", "RMS (Å)");
        //SetGraph(graphControlReflections, "Reflection intensity R (blue 111, red 222, green 200)", "R"); // 261218Cl 変更前 (I79)
        SetGraph(graphControlReflections, ReflectionTitle(), "R");
        // 261218Cl 追加: 再生の縦線をドラッグすると、その時刻に最も近い配置へ (Controller が次の Tick で選び、4 枚の縦線を配置の時刻へ揃え直す)。
        // つかんだら再生を一時停止し、ドラッグの間はグラフの系列 (横軸) を作り直さない (I62-D D406・I62-P P368)
        foreach (var g in Graphs)
        {
            g.LinePositionChanged += () =>
            {
                if (g.VerticalLines is not [var mark]) return;
                replayMarkerDirty = true; // 次に 4 枚を設定するとき、同じ時刻でも設定し直す (ドラッグした 1 枚を配置の時刻へ戻す。I63-P P387)
                controller.ReplaySeekTime(mark.X);
            };
            g.VerticalLineDragChanged += dragging =>
            {
                var deferred = !dragging && graphsDeferred && !Graphs.Any(x => x.IsDraggingVerticalLine);
                if (deferred) graphsDeferred = false;
                controller.ReplayGraphDrag(dragging, deferred); // 保留した更新は次の Tick で (I63-D D428)
            };
        }
        UpdateButtons(null);
    }

    const double MPa = PhysicalConstants.EvPerA3ToGPa * 1000;

    /// <summary>261217Cl 追加 (V1b、D338・P292): 計画の欄 (統計の対は、実験の間は開始の時点で固定、実験が無ければ次の開始で固定する対 = いまの選択)</summary>
    public void UpdatePlan()
    {
        if (controller.ShownFile is { } run) // 261218Cl 追加 (V3b、D467): 保存した組の計画・元素・観測の 2 原子・保持の間隔
        {
            var p = run.Plan;
            //labelPlan.Text = $"Saved run {System.IO.Path.GetFileName(run.ExtxyzPath)}: {run.Manifest.Species} (Lennard-Jones), {p.AtomCount} atoms (FCC {p.CellsPerEdge}×{p.CellsPerEdge}×{p.CellsPerEdge}), " // 261218Cl 変更前 (I78-D D558)
            labelPlan.Text = $"Saved run {System.IO.Path.GetFileName(run.ExtxyzPath)}: {controller.ShownSpecies} (Lennard-Jones), {p.AtomCount} atoms ({SandboxSaveText.LatticeName(p)} {p.CellsPerEdge}×{p.CellsPerEdge}×{p.CellsPerEdge}), "
                + $"T = {p.LowTemperatureK:F1} K → {p.HighTemperatureK:F1} K, P = {p.PressureEvPerA3 * MPa:F2} MPa, Δt = {p.TimeStepFs:F2} fs, "
                + $"statistics pair #{run.Observation.PairA + 1}–#{run.Observation.PairB + 1}, initial stored-frame interval {run.Observation.ConfigurationStride} steps.";
            // + "Close file returns to the standard experiment."; // 261218Cl 実機で右端が切れたので外す (ボタンの名が Close file)
            return;
        }
        var (a, b) = controller.StatisticsPair;
        var pair = controller.StatisticsPairFixed ? $"statistics pair #{a + 1}–#{b + 1} (fixed at Start)" : $"statistics pair at Start: #{a + 1}–#{b + 1} (the selected pair)";
        //labelPlan.Text = $"Ar (Lennard-Jones), {plan.AtomCount} atoms (FCC {plan.CellsPerEdge}×{plan.CellsPerEdge}×{plan.CellsPerEdge}), " // 261218Cl 変更前 (E5)
        labelPlan.Text = $"{controller.ShownSpecies} (Lennard-Jones), {plan.AtomCount} atoms ({SandboxSaveText.LatticeName(plan)} {plan.CellsPerEdge}×{plan.CellsPerEdge}×{plan.CellsPerEdge}), "
            + $"T = {plan.LowTemperatureK:F1} K → {plan.HighTemperatureK:F1} K, P = {plan.PressureEvPerA3 * MPa:F2} MPa, Δt = {plan.TimeStepFs:F2} fs, "
            //+ $"{pair}. Atom IDs from 1, as in the exported files."; // 261218Cl 変更前 (V3a)
            + $"{pair}, initial stored-frame interval {controller.StoredFrameStride} steps{(controller.StatisticsPairFixed ? "" : " at Start")}. Atom IDs from 1, as in the exported files."; // I67-D D452: 間引くと実効の間隔は倍になる
    }

    /// <summary>261217Cl 追加 (V1b、D338・P292・P293): 選んだ対の瞬間の距離 (いまのセルの最小像。3D の表示に依らない)</summary>
    //string SelectionLine(StructuralSample sample) =>
    //    $"Selected A #{controller.SelectedA + 1} – B #{controller.SelectedB + 1}: {sample.SelectedDistanceA:F3} Å now (minimum image; not changed by the 3D display)"; // 261218Cl 変更前 (I59-P P340: 再生と区別して live)
    string SelectionLine(StructuralSample sample) =>
        $"Selected A #{controller.SelectedA + 1} – B #{controller.SelectedB + 1}: {sample.SelectedDistanceA:F3} Å live (minimum image; not changed by the 3D display)";

    static void SetGraph(GraphControl g, string title, string axisY)
    {
        g.GraphTitle = title;
        g.AllowMouseOperation = false; // 対数軸・範囲の変更は試作では使わない (時刻 0 の線と線形の間引きが壊れる。P275・D322)
        g.AllowVerticalLineDrag = true; // 261218Cl 追加: 再生の縦線のドラッグだけは受け付ける
        g.AxisLabelX = "Time (ps)";
        g.AxisLabelY = axisY;
    }

    #region 保存 (261218Cl 追加 V3a、設計書 §8.15、codex2 I62-D D413〜D415・I62-P P381)
    /// <summary>261218Cl 追加: 保存の進み具合</summary>
    public void ShowSaveProgress(string text) => labelSave.Text = text;

    /// <summary>261218Cl 追加: 保存する extxyz の名前を選び、写した中身と 2 つのファイルの名前を確かめてもらう (取りやめたら null)。
    /// 上書きしない: どちらかの名前が既にあれば選び直してもらう (書く直前にも Publish が確かめる)</summary>
    public string? ChooseSavePath(string summary)
    {
        using var dialog = new SaveFileDialog
        {
            Title = "Save the run (extxyz and its manifest)",
            Filter = "Extended XYZ (*.extxyz)|*.extxyz",
            DefaultExt = "extxyz",
            AddExtension = true,
            FileName = "run.extxyz",
            OverwritePrompt = false,
        };
        while (true)
        {
            if (dialog.ShowDialog(this) != DialogResult.OK) return null;
            var path = dialog.FileName;
            var existing = new[] { path, path + ".json" }.Where(p => System.IO.File.Exists(p) || System.IO.Directory.Exists(p)).ToArray();
            if (existing.Length > 0)
            {
                MessageBox.Show(this, "The save does not overwrite files. These already exist; choose another name:\r\n" + string.Join("\r\n", existing),
                    "Save the run", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dialog.FileName = System.IO.Path.GetFileName(path);
                continue;
            }
            var answer = MessageBox.Show(this, $"{summary}\r\n\r\nSaving does not pause the simulation. Files:\r\n{path}\r\n{path}.json",
                "Save the run", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
            return answer == DialogResult.OK ? path : null;
        }
    }

    /// <summary>261218Cl 追加 (V3b、I69-D D465): 開く extxyz を選ぶ (付属 JSON は同じ名前 + .json。取りやめたら null)</summary>
    public string? ChooseOpenPath()
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Open a saved run (extxyz with its .json manifest)",
            Filter = "Extended XYZ (*.extxyz)|*.extxyz",
            CheckFileExists = true,
        };
        return dialog.ShowDialog(this) == DialogResult.OK ? dialog.FileName : null;
    }

    /// <summary>261218Cl 追加 (V3b、D465): 読めた組の説明を示し、いまの実験を捨てて切り替えてよいか確かめる</summary>
    public bool ConfirmOpen(string description) =>
        !IsDisposed && MessageBox.Show(this, description, "Open the saved run", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) == DialogResult.OK;

    /// <summary>261218Cl 追加 (V3b、D475): 開けなかった理由 (取り消しを含む)</summary>
    public void ShowOpenOutcome(string text)
    {
        if (IsDisposed) return;
        MessageBox.Show(this, text, "Open the saved run", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    /// <summary>261218Cl 追加: 保存の結果 (成功・取り消し・失敗と残ったファイル)</summary>
    public void ShowSaveOutcome(string text, bool saved)
    {
        if (IsDisposed) return;
        MessageBox.Show(this, text, "Save the run", MessageBoxButtons.OK, saved ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
    }
    #endregion

    #region 数値の欄
    /// <summary>261217Cl 追加: 開始の前 (歩 0 の静止した FCC)</summary>
    public void ShowInitial(StructuralSample sample)
    {
        labelStatus.Text = "Ready. Press Start to run the standard heating experiment.";
        //labelValues.Text = $"Step 0 (static FCC, a = {plan.LatticeConstantA:F4} Å)\r\n"
        //    + $"distance A–B = {sample.SelectedDistanceA:F3} Å"; // 261217Cl 変更前 (V1b)
        //labelValues.Text = $"Step 0 (static FCC, a = {plan.LatticeConstantA:F4} Å)\r\n" + SelectionLine(sample); // 261218Cl 変更前 (V2)
        //valuesText = $"Step 0 (static FCC, a = {plan.LatticeConstantA:F4} Å)\r\n" + SelectionLine(sample); // 261218Cl 変更前 (E5)
        valuesText = $"Step 0 (static {SandboxSaveText.LatticeName(plan)}, a = {plan.LatticeConstantA:F4} Å)\r\n" + SelectionLine(sample);
        ShowValues();
        UpdateButtons(null);
    }

    /// <summary>261217Cl 追加: いま見ている歩の瞬間の値 (フレームと、同じ配置から求めた構造の標本)</summary>
    public void ShowFrame(SessionFrame frame, StructuralSample sample, double? lowLatticeConstantA)
    {
        var pressure = frame.PressureEvPerA3 is { } p ? $"{p * MPa:F1} MPa" : "—";
        var targetT = frame.TargetTemperatureK is { } tt ? $" (target {tt:F1} K)" : "";
        var targetP = frame.TargetPressureEvPerA3 is { } tp ? $" (target {tp * MPa:F2} MPa)" : "";
        var strain = lowLatticeConstantA is { } low ? $"   instantaneous strain from the low-temperature ā = {100 * (frame.LatticeConstantA / low - 1):+0.000;-0.000} %" : "";
        //labelValues.Text = $"Step {frame.Step:N0}   t = {frame.TimeFs / 1000:F2} ps   {frame.Segment}\r\n" // 261218Cl 変更前 (V2: Live と明示。P340)
        valuesText = $"Live simulation — step {frame.Step:N0}   t = {frame.TimeFs / 1000:F2} ps   {frame.Segment}\r\n"
            + $"T = {frame.TemperatureK:F1} K{targetT}   P = {pressure}{targetP}\r\n"
            + $"a = {frame.LatticeConstantA:F4} Å{strain}\r\n"
            + $"K/N = {frame.KineticPerAtomEv * 1000:F2} meV   U/N = {frame.PotentialPerAtomEv * 1000:F2} meV\r\n"
            //+ $"RMS from the lattice points = {Math.Sqrt(sample.MeanSquaredDisplacementA2):F3} Å   distance A–B = {sample.SelectedDistanceA:F3} Å"
            //+ $"   (3D displacements ×{controller.Magnification:0}, display only)"; // 261217Cl 変更前 (V1b)
            + $"RMS from the lattice points = {Math.Sqrt(sample.MeanSquaredDisplacementA2):F3} Å   (3D: displacements ×{controller.Magnification:0}, display only)\r\n"
            + SelectionLine(sample);
        ShowValues(); // 261218Cl 追加 (V2)
    }

    /// <summary>261218Cl 追加 (V3b): 保存した組の表示している配置の値 (Live の値の代わり)</summary>
    public void ShowFileValues(string text)
    {
        valuesText = text;
        ShowValues();
    }

    /// <summary>261218Cl 追加 (V2): 数値の欄 = Live の値 + 3D の再生の位置の注記</summary>
    void ShowValues()
    {
        var text = replayNote.Length > 0 ? valuesText + "\r\n" + replayNote : valuesText;
        if (labelValues.Text != text) labelValues.Text = text;
    }

    /// <summary>261218Cl 追加 (V2、D378・P340): 3D の再生の位置の注記 (Live なら空)</summary>
    public void SetReplayNote(string note)
    {
        if (note == replayNote) return;
        replayNote = note;
        ShowValues();
    }
    #endregion

    #region 状態とグラフ
    /// <summary>261217Cl 追加: Snapshot (状態・要求の記録・観測した標本・区間の結果)</summary>
    public void ShowSnapshot(SessionSnapshot s, double? lowLatticeConstantA)
    {
        this.lowLatticeConstantA = lowLatticeConstantA;
        var status = $"State: {s.State}   Phase: {s.Progress?.Phase.ToString() ?? "—"}   observed through step {s.LastObservedStep?.ToString("N0") ?? "—"}";
        if (s.TimelineThroughStep != s.LastObservedStep) status += $"   graphs through step {s.TimelineThroughStep?.ToString("N0") ?? "—"}"; // 転記の失敗 (D331・P279)
        if (s.Progress?.HeatRequestedAtStep is { } requested && s.Progress?.HeatAppliedAtStep is null) status += $"   heating requested at step {requested:N0}";
        if (s.Progress?.HeatAppliedAtStep is { } applied) status += $"   heated at step {applied:N0}";
        //if (lowLatticeConstantA is { } low) status += $"\r\nLow-temperature ā = {low:F4} Å (green frame and line)";
        //if (s.CompletedResults.LastOrDefault(r => r.Segment == RunSegment.HighStatistics)?.Statistics.LatticeConstantA.Value is { } high)
        //    status += $"   high-temperature ā = {high:F4} Å"; // 261217Cl 変更前 (I57-P P316: 確定した版の出典を添える)
        var lowDone = s.CompletedResults.LastOrDefault(r => r.Segment == RunSegment.LowStatistics);
        var highDone = s.CompletedResults.LastOrDefault(r => r.Segment == RunSegment.HighStatistics);
        if (lowLatticeConstantA is { } low && lowDone is not null)
            //status += $"\r\nLast completed low-T ā = {low:F4} Å (v{lowDone.Version}, through step {lowDone.ThroughStep:N0}; green frame{(lowDone.ThroughStep <= (s.TimelineThroughStep ?? 0) ? " and line" : "")}, strain reference)"; // 線はグラフの範囲内だけ (I57-D D366) // 261218Cl 変更前 (D364)
            status += $"\r\nLast completed low-T ā = {low:F4} Å (v{lowDone.Version}, through step {lowDone.ThroughStep:N0}; green frame{(SandboxIntervals.LowLineOnGraph(s) ? " and line" : "")}, strain reference)"; // 線はグラフの範囲内だけ (I57-D D366)。261218Cl 変更 (D364): 判定を SandboxIntervals へ
        if (highDone?.Statistics.LatticeConstantA.Value is { } high)
            status += $"   last completed high-T ā = {high:F4} Å (v{highDone.Version}, through step {highDone.ThroughStep:N0})";
        // 261217Cl 追加 (V1b、D347・P308): 加熱待ちの案内と、最後に受理した延長
        //if (s.Progress?.Phase == HeatingPhase.AwaitingHeating && s.Progress is { } waiting) // 261217Cl 変更前 (I57-P P317: 失敗した実験に加熱を勧めない)
        if (s.Progress is { Phase: HeatingPhase.AwaitingHeating } waiting && s.State is SessionState.Waiting or SessionState.Paused)
            //status += $"\r\nLow-temperature statistics complete at step {waiting.Step:N0}. Heat now, or continue at the same temperature to step {waiting.SegmentEndStep + controller.ExtensionSteps:N0}."; // 261219Cl 変更前 (A4)
            status += $"\r\nLow-temperature statistics complete at step {waiting.Step:N0}. Heat now, or continue at the same temperature to step {waiting.SegmentEndStep + controller.ExtensionSteps:N0}."
                //+ " A low-temperature crystal can be added now (Add crystal...); after heating, the low-temperature statistics cannot be extended."; // 261219Cl 変更 (A4、I74-D D498・P396)
                + " Check whether a low-temperature crystal can be added (Add crystal...); after heating, the low-temperature statistics cannot be extended."; // 261219Cl 変更 (I82-D D587)
        if (s.Commands.LastOrDefault(c => c is { Kind: SessionCommandKind.Extend, Accepted: true }) is { } extended)
            status += $"\r\nExtended the {(extended.Segment == RunSegment.LowStatistics ? "low" : "high")}-temperature statistics: end step {extended.OldEndStep:N0} → {extended.NewEndStep:N0}"
                //+ (s.State == SessionState.Paused ? " (paused; press Resume to continue)" : ""); // 261217Cl 変更前 (I57-P P317: 過去の延長に今の一時停止を付けない)
                + (s.State == SessionState.Paused && s.Progress is { } now && now.Segment == extended.Segment && now.SegmentBaseStep == extended.BaseStep
                    && now.SegmentEndStep == extended.NewEndStep && now.Step < extended.NewEndStep ? " (paused; press Resume to continue)" : "");
        //status += IntervalText(s); // 261217Cl 追加 (V1b、P303〜P306) // 261219Cl 変更前 (R1)
        status += IntervalText(s, controller.ShownPlan.Lattice); // 261219Cl 変更 (R1、I90-D D662): 振動・平均位置のずれの注意に格子の種類を渡す
        //if (s.Commands.LastOrDefault() is { Accepted: false } rejected) status += $"\r\nRejected: {rejected.Kind} ({rejected.RejectedReason})"; // 261217Cl 変更前 (I57-D D361)
        // 待っていた加熱・延長の却下は、後の別の操作の記録に隠れないよう Controller が番号で拾ったものを出す
        if ((controller.RejectedRequest ?? (s.Commands.LastOrDefault() is { Accepted: false } last ? last : null)) is { } rejected)
            status += $"\r\nRejected: {rejected.Kind} ({rejected.RejectedReason})";
        //if (s.Failure is { } f) status += $"\r\nFailed: {f.Kind} {f.StepFailure?.ToString() ?? f.Exception?.Message ?? ""}"; // 261219Cl 変更前 (指摘 4)
        if (s.Failure is { } f) // 261219Cl 変更 (作者の目視 12-19 の指摘 4): 記録の型をそのまま出さず、1 始まりの原子の番号・対の元素・距離の文に
        {
            var p = controller.ShownPlan;
            var species = f.StepFailure is null ? null : p.Build().Species; // 原子の並びは計画から決まる (実行と同じ乱数の種)
            status += "\r\n" + FailureText.Text(f, species is null ? null : i => (uint)i < (uint)species.Length ? p.Model.SpeciesAt(species[i]).Symbol : "?");
        }
        labelStatus.Text = status;
        shownSnapshot = s; // 261217Cl 追加 (V1b)
        UpdateButtons(s);
        UpdateGraphs(s);
    }

    /// <summary>261217Cl 追加 (V1b): 要求の後に釦の状態だけを直ちに直す (加熱・延長を二重に押させない)</summary>
    public void RefreshButtons() => UpdateButtons(shownSnapshot);

    // 261218Cl 変更前 (D364、I65-D D440: SandboxIntervals.Latest へ移した。試験のため)
    ///// <summary>261217Cl 追加 (V1b、D344・P307): 統計の区間ごとに 1 つ (確定した最新版か、同じ区間のより先まで観測した途中の結果)。区間の順</summary>
    //static List<IntervalResult> LatestIntervals(SessionSnapshot s)
    //{
    //    var map = new Dictionary<(RunSegment, long), IntervalResult>();
    //    foreach (var r in s.CompletedResults)
    //        if (r.Segment is RunSegment.LowStatistics or RunSegment.HighStatistics) map[(r.Segment, r.BaseStep)] = r; // 後の版が上書き
    //    if (s.Current is { Segment: RunSegment.LowStatistics or RunSegment.HighStatistics } c
    //        && (!map.TryGetValue((c.Segment, c.BaseStep), out var v) || c.ThroughStep > v.ThroughStep))
    //        map[(c.Segment, c.BaseStep)] = c;
    //    return [.. map.Values.OrderBy(r => r.BaseStep)];
    //}

    /// <summary>261217Cl 追加 (V1b、P303・P305): 推定値の文字 (状態ごと。SE を出せなければ平均だけ。SE が区間の終わりより前までなら、その歩を添える)</summary>
    static string Format(Estimate e, string format, string unit, long throughStep)
    {
        if (e.Value is not { } v || e.Status == EstimateStatus.Unavailable) return "—";
        var u = unit.Length > 0 ? " " + unit : "";
        if (e.StandardError is not { } se || e.Status == EstimateStatus.MeanOnly) return $"{v.ToString(format)}{u} (mean only)";
        var state = e.Status == EstimateStatus.StabilityCriterionMet ? "SE criterion met" : "provisional";
        var through = e.SeThroughStep < throughStep ? $", SE through step {e.SeThroughStep:N0}" : "";
        return $"{v.ToString(format)} ± {se.ToString(format)}{u} ({state}{through})";
    }

    /// <summary>261217Cl 追加 (V1b、P303〜P306): 低温・高温の区間の推定値と、平均の格子定数の変化 (比の誤差伝播。独立の近似)</summary>
    //static string IntervalText(SessionSnapshot s) // 261219Cl 変更前のシグネチャ (R1)
    static string IntervalText(SessionSnapshot s, LatticeKind lattice)
    {
        var text = "";
        //foreach (var r in LatestIntervals(s)) // 261218Cl 変更前 (D364)
        foreach (var r in SandboxIntervals.Latest(s))
        {
            var name = r.Segment == RunSegment.LowStatistics ? "Low T" : "High T";
            var version = r.Version is { } v ? $"v{v}" : "collecting";
            var st = r.Statistics;
            text += $"\r\n{name} interval ({version}, steps {r.BaseStep + 1:N0}–{r.ThroughStep:N0}): T = {Format(st.TemperatureK, "F2", "K", r.ThroughStep)} · "
                + $"ā = {Format(st.LatticeConstantA, "F4", "Å", r.ThroughStep)} · R₂₂₂ = {Format(st.R222, "F3", "", r.ThroughStep)}";
            // 261217Cl 追加 (I57-P P316): 延長で集め直している区間は、確定した前の版 (緑の枠・楕円体・変化の出典) を添える
            if (r.Version is null && s.CompletedResults.LastOrDefault(c => c.Segment == r.Segment && c.BaseStep == r.BaseStep) is { } done)
                text += $" — last completed {name} v{done.Version} through step {done.ThroughStep:N0}";
        }
        // 確定した最新版どうしで比べる
        var lowDone = s.CompletedResults.LastOrDefault(r => r.Segment == RunSegment.LowStatistics); // 261217Cl 変更 (I57-P P316: 版を名前に出す)
        var highDone = s.CompletedResults.LastOrDefault(r => r.Segment == RunSegment.HighStatistics);
        // 261219Cl 追加 (R1、I90-D D661・D662、作者の回答「結果に応じて注意」): 確定した最新版で振動や平均位置のずれが大きければ注意 (実行は止めない)
        foreach (var (done, name) in new[] { (lowDone, "Low T"), (highDone, "High T") })
            if (done is not null && StructureCaution.Text(lattice, done, $"{name} v{done.Version}") is { } caution)
                text += "\r\n" + caution;
        var low = lowDone?.Statistics.LatticeConstantA;
        var high = highDone?.Statistics.LatticeConstantA;
        if (low is { Value: { } aL } el && high is { Value: { } aH } eh && aL > 0)
        {
            var ratio = aH / aL;
            //var change = $"\r\nChange of the mean lattice constant, low → high: {100 * (ratio - 1):+0.000;-0.000} %"; // 261217Cl 変更前 (I57-P P316)
            var change = $"\r\nChange of the completed means (low v{lowDone!.Version} → high v{highDone!.Version}): {100 * (ratio - 1):+0.000;-0.000} %";
            if (el.StandardError is { } sL && eh.StandardError is { } sH && el.Status >= EstimateStatus.Provisional && eh.Status >= EstimateStatus.Provisional)
            {
                var se = ratio * Math.Sqrt(Math.Pow(sH / aH, 2) + Math.Pow(sL / aL, 2));
                var state = el.Status == EstimateStatus.StabilityCriterionMet && eh.Status == EstimateStatus.StabilityCriterionMet ? "SE criterion met" : "provisional";
                change += $" ± {100 * se:0.000} % ({state}; approx. SE assuming independent intervals)";
            }
            text += change;
        }
        return text;
    }

    /// <summary>261218Cl 変更 (D364、I65-D D438・D439): 有効・無効と延長の種類は SandboxButtons で (純粋な判定)。文言と歩数は窓で</summary>
    void UpdateButtons(SessionSnapshot? s)
    {
        //var b = SandboxButtons.From(controller.Source, s, controller.DisplayFailed, controller.RequestPending); // 261218Cl 変更前 (V3a)
        var b = SandboxButtons.From(controller.Source, s, controller.DisplayFailed, controller.RequestPending, controller.FileState);
        (buttonStart.Enabled, buttonPause.Enabled, buttonResume.Enabled, buttonHeat.Enabled, buttonExtend.Enabled, buttonReset.Enabled) = (b.Start, b.Pause, b.Resume, b.Heat, b.Extend, b.Reset);
        //(buttonSave.Enabled, buttonCancelSave.Enabled, comboBoxStride.Enabled) = (b.Save, b.CancelSave, b.Stride); // 261218Cl 追加 (V3a) // 261218Cl 変更前 (V3b)
        (buttonSave.Enabled, buttonCancelSave.Enabled, comboBoxStride.Enabled, buttonOpen.Enabled) = (b.Save, b.CancelSave || b.CancelOpen, b.Stride, b.Open);
        buttonSetup.Enabled = b.Open; // 261218Cl 追加 (E5): 設定は開くのと同じ条件 (ファイルの操作が無いとき)
        (buttonExtendLong.Enabled, buttonAddCrystal.Enabled) = (b.Extend, b.AddCrystal); // 261219Cl 追加 (A4)
        buttonDiffuse.Enabled = b.Diffuse; // 261219Cl 追加 (A3a)
        // 261219Cl 変更前 (U1: 下で 11 言語)
        //buttonExtendLong.Text = $"+{5 * controller.ExtensionSteps:N0} steps"; // 261219Cl 追加 (A4): 延長 5 回分
        //buttonCancelSave.Text = controller.FileKind == FileOperationKind.Open ? "Cancel open" : "Cancel save"; // 261218Cl 追加 (V3b)
        //buttonReset.Text = controller.Source == SandboxSource.File ? "Close file" : "Reset"; // 261218Cl 追加 (V3b、D468)
        //var steps = $"(+{controller.ExtensionSteps:N0} steps)";
        //buttonExtend.Text = b.ExtendKind switch
        //{
        //    ExtendKind.ExtendLow => $"Extend low-T statistics {steps}",
        //    ExtendKind.ContinueLow => $"Continue at low T {steps}",
        //    ExtendKind.ExtendHigh => $"Extend high-T statistics {steps}",
        //    ExtendKind.ContinueHigh => $"Continue at high T {steps}",
        //    _ => $"Extend {steps}",
        //};
        var c = System.Globalization.CultureInfo.InvariantCulture;
        var stepsFormat = L("+{0:N0} steps", "+{0:N0} 歩", "+{0:N0} Schritte", "+{0:N0} pas", "+{0:N0} pasos", "+{0:N0} passos", "+{0:N0} passi", "+{0:N0} шагов", "+{0:N0} 步", "+{0:N0} 步", "+{0:N0} 스텝");
        buttonExtendLong.Text = string.Format(c, stepsFormat, 5 * controller.ExtensionSteps); // 延長 5 回分
        buttonCancelSave.Text = controller.FileKind == FileOperationKind.Open
            ? L("Cancel open", "読み込みを取り消す", "Öffnen abbrechen", "Annuler l'ouverture", "Cancelar apertura", "Cancelar abertura", "Annulla apertura", "Отменить открытие", "取消打开", "取消開啟", "열기 취소")
            : L("Cancel save", "保存を取り消す", "Speichern abbrechen", "Annuler l'enregistrement", "Cancelar guardado", "Cancelar gravação", "Annulla salvataggio", "Отменить сохранение", "取消保存", "取消儲存", "저장 취소");
        buttonReset.Text = controller.Source == SandboxSource.File
            ? L("Close file", "ファイルを閉じる", "Datei schließen", "Fermer le fichier", "Cerrar archivo", "Fechar arquivo", "Chiudi file", "Закрыть файл", "关闭文件", "關閉檔案", "파일 닫기")
            : L("Reset", "リセット", "Zurücksetzen", "Réinitialiser", "Reiniciar", "Reiniciar", "Azzera", "Сброс", "重置", "重設", "초기화");
        var steps = "(" + string.Format(c, stepsFormat, controller.ExtensionSteps) + ")";
        buttonExtend.Text = string.Format(c, b.ExtendKind switch
        {
            ExtendKind.ExtendLow => L("Extend low-T statistics {0}", "低温の統計を延長 {0}", "Niedrig-T-Statistik verlängern {0}", "Prolonger les statistiques à basse T {0}", "Extender la estadística a baja T {0}", "Estender a estatística a baixa T {0}", "Estendi la statistica a bassa T {0}", "Продлить статистику при низкой T {0}", "延长低温统计 {0}", "延長低溫統計 {0}", "저온 통계 연장 {0}"),
            ExtendKind.ContinueLow => L("Continue at low T {0}", "低温で続ける {0}", "Bei niedriger T fortsetzen {0}", "Continuer à basse T {0}", "Continuar a baja T {0}", "Continuar a baixa T {0}", "Continua a bassa T {0}", "Продолжить при низкой T {0}", "在低温下继续 {0}", "在低溫下繼續 {0}", "저온에서 계속 {0}"),
            ExtendKind.ExtendHigh => L("Extend high-T statistics {0}", "高温の統計を延長 {0}", "Hoch-T-Statistik verlängern {0}", "Prolonger les statistiques à haute T {0}", "Extender la estadística a alta T {0}", "Estender a estatística a alta T {0}", "Estendi la statistica ad alta T {0}", "Продлить статистику при высокой T {0}", "延长高温统计 {0}", "延長高溫統計 {0}", "고온 통계 연장 {0}"),
            ExtendKind.ContinueHigh => L("Continue at high T {0}", "高温で続ける {0}", "Bei hoher T fortsetzen {0}", "Continuer à haute T {0}", "Continuar a alta T {0}", "Continuar a alta T {0}", "Continua ad alta T {0}", "Продолжить при высокой T {0}", "在高温下继续 {0}", "在高溫下繼續 {0}", "고온에서 계속 {0}"),
            _ => L("Extend {0}", "延長 {0}", "Verlängern {0}", "Prolonger {0}", "Extender {0}", "Estender {0}", "Estendi {0}", "Продлить {0}", "延长 {0}", "延長 {0}", "연장 {0}"),
        }, steps);
    }

    /// <summary>261219Cl 追加 (U1): 11 言語の文字の選択 (Localization.Loc)</summary>
    static string L(string en, string ja, string de, string fr, string es, string pt, string it, string ru, string zhHans, string zhHant, string ko)
        => Localization.Loc(en: en, ja: ja, de: de, fr: fr, es: es, pt: pt, it: it, ru: ru, zhHans: zhHans, zhHant: zhHant, ko: ko);

    /// <summary>261219Cl 追加 (U1、設計書 §8.20): 表示の文字とツールチップを 11 言語へ (Designer は英語のまま。状態・数値の欄とグラフの題は英語)</summary>
    void ApplyLocalization()
    {
        Text = L("MD Sandbox (Preview)", "MD サンドボックス (プレビュー)", "MD-Sandbox (Vorschau)", "Bac à sable MD (aperçu)", "Entorno MD (vista previa)", "Ambiente MD (prévia)", "MD Sandbox (anteprima)", "MD-песочница (предварительная версия)", "MD 沙盒 (预览版)", "MD 沙盒 (預覽版)", "MD 샌드박스 (미리 보기)");
        buttonStart.Text = L("Start", "開始", "Start", "Démarrer", "Iniciar", "Iniciar", "Avvia", "Старт", "开始", "開始", "시작");
        buttonPause.Text = L("Pause simulation", "計算を一時停止", "Simulation anhalten", "Mettre la simulation en pause", "Pausar la simulación", "Pausar a simulação", "Sospendi la simulazione", "Приостановить расчёт", "暂停模拟", "暫停模擬", "시뮬레이션 일시 정지");
        buttonResume.Text = L("Resume simulation", "計算を再開", "Simulation fortsetzen", "Reprendre la simulation", "Reanudar la simulación", "Retomar a simulação", "Riprendi la simulazione", "Продолжить расчёт", "继续模拟", "繼續模擬", "시뮬레이션 재개");
        buttonHeat.Text = L("Heat", "加熱", "Heizen", "Chauffer", "Calentar", "Aquecer", "Riscalda", "Нагреть", "加热", "加熱", "가열");
        buttonShow3D.Text = L("Show 3D", "3D を表示", "3D anzeigen", "Afficher la 3D", "Mostrar 3D", "Mostrar 3D", "Mostra 3D", "Показать 3D", "显示 3D", "顯示 3D", "3D 표시");
        checkBoxEstimates.Text = L("Interval estimates (±1 SE)", "区間の推定値 (±1 SE)", "Intervallschätzungen (±1 SE)", "Estimations par intervalle (±1 SE)", "Estimaciones por intervalo (±1 SE)", "Estimativas por intervalo (±1 SE)", "Stime per intervallo (±1 SE)", "Оценки по интервалам (±1 SE)", "区间估计 (±1 SE)", "區間估計 (±1 SE)", "구간 추정 (±1 SE)");
        labelReflections.Text = L("Reflections", "反射", "Reflexe", "Réflexions", "Reflexiones", "Reflexões", "Riflessi", "Рефлексы", "衍射峰", "繞射峰", "반사"); // 261219Cl 変更 (I88-D D642)
        labelStride.Text = L("Stored frames", "保持する配置", "Gespeicherte Konfigurationen", "Configurations conservées", "Configuraciones guardadas", "Configurações guardadas", "Configurazioni memorizzate", "Сохраняемые конфигурации", "保存的构型", "保存的構型", "저장할 배치");
        buttonSave.Text = L("Save run...", "実行を保存...", "Lauf speichern...", "Enregistrer le calcul...", "Guardar ejecución...", "Salvar execução...", "Salva esecuzione...", "Сохранить расчёт...", "保存运行...", "儲存執行...", "실행 저장...");
        buttonOpen.Text = L("Open run...", "実行を開く...", "Lauf öffnen...", "Ouvrir un calcul...", "Abrir ejecución...", "Abrir execução...", "Apri esecuzione...", "Открыть расчёт...", "打开运行...", "開啟執行...", "실행 열기...");
        buttonSetup.Text = L("Setup...", "設定...", "Einstellungen...", "Configuration...", "Configuración...", "Configuração...", "Impostazioni...", "Настройка...", "设置...", "設定...", "설정...");
        buttonAddCrystal.Text = L("Add crystal...", "結晶を追加...", "Kristall hinzufügen...", "Ajouter un cristal...", "Añadir cristal...", "Adicionar cristal...", "Aggiungi cristallo...", "Добавить кристалл...", "添加晶体...", "新增晶體...", "결정 추가...");
        buttonDiffuse.Text = L("Diffuse...", "散漫散乱...", "Diffuse Streuung...", "Diffusion diffuse...", "Dispersión difusa...", "Espalhamento difuso...", "Diffusione diffusa...", "Диффузное рассеяние...", "漫散射...", "漫散射...", "확산 산란...");
        comboBoxReflections.Items.Clear(); // 選択は番号で使う (SelectedIndex は構築子で後から決める)
        comboBoxReflections.Items.AddRange([
            L("Moving (last 50 samples)", "移動窓 (直近 50 標本)", "Gleitend (letzte 50 Proben)", "Glissante (50 derniers échantillons)", "Móvil (últimas 50 muestras)", "Móvel (últimas 50 amostras)", "Mobile (ultimi 50 campioni)", "Скользящее (последние 50 отсчётов)", "滑动 (最近 50 个样本)", "滑動 (最近 50 個樣本)", "이동 (최근 50개 표본)"),
            L("Cumulative (from the segment start)", "累積 (区間の始めから)", "Kumulativ (ab Abschnittsbeginn)", "Cumulée (depuis le début du segment)", "Acumulada (desde el inicio del tramo)", "Cumulativa (desde o início do trecho)", "Cumulativa (dall'inizio del tratto)", "Накопленное (с начала отрезка)", "累积 (从区段开始)", "累積 (從區段開始)", "누적 (구간 시작부터)")]);
        comboBoxStride.Items.Clear(); // 選択は番号で使う (SelectedIndex は構築子で後から決める)
        comboBoxStride.Items.AddRange([
            L("Every 50 steps", "50 歩ごと", "Alle 50 Schritte", "Tous les 50 pas", "Cada 50 pasos", "A cada 50 passos", "Ogni 50 passi", "Каждые 50 шагов", "每 50 步", "每 50 步", "50 스텝마다"),
            L("Every 20 steps (finer replay, more memory)", "20 歩ごと (再生が細かい・メモリを多く使う)", "Alle 20 Schritte (feinere Wiedergabe, mehr Speicher)", "Tous les 20 pas (relecture plus fine, plus de mémoire)", "Cada 20 pasos (reproducción más fina, más memoria)", "A cada 20 passos (reprodução mais fina, mais memória)", "Ogni 20 passi (riproduzione più fine, più memoria)", "Каждые 20 шагов (точнее воспроизведение, больше памяти)", "每 20 步 (回放更细，占用更多内存)", "每 20 步 (重播更細，佔用更多記憶體)", "20 스텝마다 (더 세밀한 재생, 메모리 더 사용)")]);
        foreach (var box in new[] { comboBoxReflections, comboBoxStride }) // 261219Cl 追加 (I88-D D639): 長い訳の項目もドロップダウンで切れない
            box.DropDownWidth = Math.Max(box.Width, box.Items.Cast<object>().Max(o => TextRenderer.MeasureText(o.ToString(), box.Font).Width) + SystemInformation.VerticalScrollBarWidth);

        toolTip.SetToolTip(buttonStart, L("Start the standard heating experiment: equilibration and statistics at the low temperature, then it waits for Heat.", "標準の加熱実験を始める。低温で平衡化と統計をとり、加熱を待つ。", "Das Standard-Heizexperiment starten: Äquilibrierung und Statistik bei niedriger Temperatur, dann wird auf Heizen gewartet.", "Démarrer l'expérience de chauffage standard : équilibrage et statistiques à basse température, puis attente de Chauffer.", "Iniciar el experimento de calentamiento estándar: equilibrado y estadística a baja temperatura; luego espera a Calentar.", "Iniciar o experimento de aquecimento padrão: equilíbrio e estatística a baixa temperatura; depois aguarda Aquecer.", "Avvia l'esperimento di riscaldamento standard: equilibratura e statistica a bassa temperatura, poi attende Riscalda.", "Запустить стандартный эксперимент с нагревом: уравновешивание и статистика при низкой температуре, затем ожидание «Нагреть».", "开始标准加热实验：在低温下平衡并统计，然后等待加热。", "開始標準加熱實驗：在低溫下平衡並統計，然後等待加熱。", "표준 가열 실험 시작: 저온에서 평형화와 통계를 수행한 뒤 가열을 기다림."));
        toolTip.SetToolTip(buttonPause, L("Pause the computation (it can be resumed).", "計算を一時停止する (再開できる)。", "Die Rechnung anhalten (sie kann fortgesetzt werden).", "Mettre le calcul en pause (il peut être repris).", "Pausar el cálculo (se puede reanudar).", "Pausar o cálculo (pode ser retomado).", "Sospendi il calcolo (può essere ripreso).", "Приостановить расчёт (его можно продолжить).", "暂停计算 (可以继续)。", "暫停計算 (可以繼續)。", "계산을 일시 정지 (재개 가능)."));
        toolTip.SetToolTip(buttonResume, L("Resume the paused computation.", "一時停止した計算を再開する。", "Die angehaltene Rechnung fortsetzen.", "Reprendre le calcul en pause.", "Reanudar el cálculo pausado.", "Retomar o cálculo pausado.", "Riprendi il calcolo sospeso.", "Продолжить приостановленный расчёт.", "继续已暂停的计算。", "繼續已暫停的計算。", "일시 정지한 계산을 재개."));
        toolTip.SetToolTip(buttonHeat, L("Raise the target temperature to the high temperature; equilibration and statistics at the high temperature follow.", "目標の温度を高温へ上げる。続いて高温で平衡化と統計をとる。", "Die Zieltemperatur auf die hohe Temperatur anheben; Äquilibrierung und Statistik bei hoher Temperatur folgen.", "Porter la température cible à la haute température ; équilibrage et statistiques à haute température suivent.", "Subir la temperatura objetivo a la alta temperatura; siguen el equilibrado y la estadística a alta temperatura.", "Elevar a temperatura alvo para a alta temperatura; seguem o equilíbrio e a estatística a alta temperatura.", "Porta la temperatura obiettivo a quella alta; seguono equilibratura e statistica ad alta temperatura.", "Поднять целевую температуру до высокой; затем уравновешивание и статистика при высокой температуре.", "将目标温度升到高温，随后在高温下平衡并统计。", "將目標溫度升到高溫，隨後在高溫下平衡並統計。", "목표 온도를 고온으로 올림. 이어서 고온에서 평형화와 통계를 수행."));
        toolTip.SetToolTip(buttonExtend, L("Add more steps to the current statistics interval (its results get a new version).", "いまの統計の区間に歩を足す (結果は新しい版になる)。", "Dem aktuellen Statistikintervall weitere Schritte hinzufügen (die Ergebnisse erhalten eine neue Version).", "Ajouter des pas à l'intervalle statistique en cours (ses résultats reçoivent une nouvelle version).", "Añadir pasos al intervalo estadístico actual (sus resultados reciben una nueva versión).", "Adicionar passos ao intervalo estatístico atual (os resultados recebem uma nova versão).", "Aggiungi passi all'intervallo statistico corrente (i risultati ricevono una nuova versione).", "Добавить шаги к текущему статистическому интервалу (результаты получают новую версию).", "为当前统计区间增加步数 (结果成为新版本)。", "為目前統計區間增加步數 (結果成為新版本)。", "현재 통계 구간에 스텝을 추가 (결과는 새 버전이 됨)."));
        toolTip.SetToolTip(buttonExtendLong, L("Add five extensions at once to the current statistics interval.", "いまの統計の区間に延長 5 回分を一度に足す。", "Dem aktuellen Statistikintervall fünf Verlängerungen auf einmal hinzufügen.", "Ajouter cinq prolongations d'un coup à l'intervalle statistique en cours.", "Añadir cinco extensiones a la vez al intervalo estadístico actual.", "Adicionar cinco extensões de uma vez ao intervalo estatístico atual.", "Aggiungi cinque estensioni in una volta all'intervallo statistico corrente.", "Добавить сразу пять продлений к текущему статистическому интервалу.", "一次为当前统计区间增加 5 次延长。", "一次為目前統計區間增加 5 次延長。", "현재 통계 구간에 연장 5회분을 한 번에 추가."));
        toolTip.SetToolTip(buttonReset, L("Stop the run and return to the initial state (with a file open: close the file).", "計算を止めて初めの状態へ戻す (ファイルを開いているときはファイルを閉じる)。", "Den Lauf beenden und zum Anfangszustand zurückkehren (bei geöffneter Datei: Datei schließen).", "Arrêter le calcul et revenir à l'état initial (avec un fichier ouvert : fermer le fichier).", "Detener la ejecución y volver al estado inicial (con un archivo abierto: cerrarlo).", "Parar a execução e voltar ao estado inicial (com um arquivo aberto: fechá-lo).", "Ferma l'esecuzione e torna allo stato iniziale (con un file aperto: chiudilo).", "Остановить расчёт и вернуться в исходное состояние (если открыт файл — закрыть его).", "停止运行并回到初始状态 (打开文件时关闭文件)。", "停止執行並回到初始狀態 (開啟檔案時關閉檔案)。", "실행을 멈추고 초기 상태로 돌아감 (파일을 연 경우 파일을 닫음)."));
        toolTip.SetToolTip(buttonShow3D, L("Show the 3D window of the atoms.", "原子の 3D の窓を出す。", "Das 3D-Fenster der Atome anzeigen.", "Afficher la fenêtre 3D des atomes.", "Mostrar la ventana 3D de los átomos.", "Mostrar a janela 3D dos átomos.", "Mostra la finestra 3D degli atomi.", "Показать 3D-окно атомов.", "显示原子的 3D 窗口。", "顯示原子的 3D 視窗。", "원자의 3D 창을 표시."));
        toolTip.SetToolTip(checkBoxEstimates, L("Draw the mean and ±1 standard error of each statistics interval on the graphs.", "各統計の区間の平均と ±1 標準誤差をグラフに描く。", "Mittelwert und ±1 Standardfehler jedes Statistikintervalls in die Graphen zeichnen.", "Tracer la moyenne et ±1 erreur type de chaque intervalle statistique sur les graphes.", "Dibujar la media y ±1 error estándar de cada intervalo estadístico en los gráficos.", "Desenhar a média e ±1 erro padrão de cada intervalo estatístico nos gráficos.", "Disegna la media e ±1 errore standard di ogni intervallo statistico sui grafici.", "Рисовать на графиках среднее и ±1 стандартную ошибку каждого статистического интервала.", "在图中绘制各统计区间的平均值和 ±1 标准误差。", "在圖中繪製各統計區間的平均值和 ±1 標準誤差。", "각 통계 구간의 평균과 ±1 표준 오차를 그래프에 그림."));
        toolTip.SetToolTip(comboBoxReflections, L("Reflection intensities from a moving window of the last 50 structural samples, or cumulative from the start of the segment.", "反射の強度を、直近 50 の構造の標本の移動窓から、または区間の始めからの累積で求める。", "Reflexintensitäten aus einem gleitenden Fenster der letzten 50 Strukturproben oder kumulativ ab Abschnittsbeginn.", "Intensités des réflexions sur une fenêtre glissante des 50 derniers échantillons structuraux, ou cumulées depuis le début du segment.", "Intensidades de las reflexiones con una ventana móvil de las últimas 50 muestras estructurales, o acumuladas desde el inicio del tramo.", "Intensidades das reflexões numa janela móvel das últimas 50 amostras estruturais, ou acumuladas desde o início do trecho.", "Intensità dei riflessi su una finestra mobile degli ultimi 50 campioni strutturali, o cumulative dall'inizio del tratto.", "Интенсивности рефлексов по скользящему окну из последних 50 структурных выборок или накопленные с начала отрезка.", "衍射强度取自最近 50 个结构样本的滑动窗口，或从区段开始累积。", "繞射強度取自最近 50 個結構樣本的滑動視窗，或從區段開始累積。", "반사 강도를 최근 50개 구조 표본의 이동 창에서, 또는 구간 시작부터 누적하여 구함."));
        toolTip.SetToolTip(comboBoxStride, L("How often configurations are stored for replay, saving and diffuse maps. Fixed when the run starts.", "再生・保存・散漫の図のために配置を保持する間隔。開始の時点で決まる。", "Wie oft Konfigurationen für Wiedergabe, Speichern und Diffuskarten gespeichert werden. Wird beim Start festgelegt.", "Fréquence de conservation des configurations pour la relecture, l'enregistrement et les cartes de diffusion. Fixée au démarrage.", "Cada cuánto se guardan configuraciones para la reproducción, el guardado y los mapas difusos. Se fija al iniciar.", "Com que frequência as configurações são guardadas para reprodução, gravação e mapas difusos. Fixada ao iniciar.", "Ogni quanto vengono memorizzate le configurazioni per riproduzione, salvataggio e mappe diffuse. Fissato all'avvio.", "Как часто сохранять конфигурации для воспроизведения, записи и карт диффузного рассеяния. Задаётся при старте.", "为回放、保存和漫散射图保存构型的间隔。在开始时确定。", "為重播、儲存和漫散射圖保存構型的間隔。在開始時確定。", "재생, 저장, 확산 산란 지도를 위해 배치를 저장하는 간격. 시작할 때 정해짐."));
        toolTip.SetToolTip(buttonSave, L("Save the run as an extxyz trajectory with a JSON manifest.", "実行を extxyz の軌跡と JSON の付属情報として保存する。", "Den Lauf als extxyz-Trajektorie mit JSON-Manifest speichern.", "Enregistrer le calcul comme trajectoire extxyz avec un manifeste JSON.", "Guardar la ejecución como trayectoria extxyz con un manifiesto JSON.", "Salvar a execução como trajetória extxyz com um manifesto JSON.", "Salva l'esecuzione come traiettoria extxyz con un manifesto JSON.", "Сохранить расчёт как траекторию extxyz с JSON-манифестом.", "将运行保存为 extxyz 轨迹和 JSON 清单。", "將執行儲存為 extxyz 軌跡和 JSON 清單。", "실행을 extxyz 궤적과 JSON 매니페스트로 저장."));
        toolTip.SetToolTip(buttonCancelSave, L("Cancel saving or opening.", "保存・読み込みを取り消す。", "Speichern oder Öffnen abbrechen.", "Annuler l'enregistrement ou l'ouverture.", "Cancelar el guardado o la apertura.", "Cancelar a gravação ou a abertura.", "Annulla il salvataggio o l'apertura.", "Отменить сохранение или открытие.", "取消保存或打开。", "取消儲存或開啟。", "저장 또는 열기를 취소."));
        toolTip.SetToolTip(buttonOpen, L("Open a saved run for replay.", "保存した実行を開いて再生する。", "Einen gespeicherten Lauf zur Wiedergabe öffnen.", "Ouvrir un calcul enregistré pour le relire.", "Abrir una ejecución guardada para reproducirla.", "Abrir uma execução salva para reprodução.", "Apri un'esecuzione salvata per riprodurla.", "Открыть сохранённый расчёт для воспроизведения.", "打开保存的运行进行回放。", "開啟儲存的執行進行重播。", "저장한 실행을 열어 재생."));
        toolTip.SetToolTip(buttonSetup, L("Choose the structure, elements, Lennard-Jones parameters and size of the model.", "模型の構造・元素・Lennard-Jones のパラメータ・大きさを選ぶ。", "Struktur, Elemente, Lennard-Jones-Parameter und Größe des Modells wählen.", "Choisir la structure, les éléments, les paramètres de Lennard-Jones et la taille du modèle.", "Elegir la estructura, los elementos, los parámetros de Lennard-Jones y el tamaño del modelo.", "Escolher a estrutura, os elementos, os parâmetros de Lennard-Jones e o tamanho do modelo.", "Scegli struttura, elementi, parametri di Lennard-Jones e dimensione del modello.", "Выбрать структуру, элементы, параметры Леннард-Джонса и размер модели.", "选择模型的结构、元素、Lennard-Jones 参数和大小。", "選擇模型的結構、元素、Lennard-Jones 參數和大小。", "모델의 구조, 원소, Lennard-Jones 매개변수, 크기를 선택."));
        toolTip.SetToolTip(buttonAddCrystal, L("Add the crystal at the low or high temperature (mean lattice constant and U) to the main window's crystal list.", "低温・高温の結晶 (平均の格子定数と U) を主画面の結晶の一覧へ足す。", "Den Kristall bei niedriger oder hoher Temperatur (mittlere Gitterkonstante und U) zur Kristallliste des Hauptfensters hinzufügen.", "Ajouter le cristal à basse ou haute température (paramètre de maille moyen et U) à la liste des cristaux de la fenêtre principale.", "Añadir el cristal a baja o alta temperatura (constante de red media y U) a la lista de cristales de la ventana principal.", "Adicionar o cristal a baixa ou alta temperatura (constante de rede média e U) à lista de cristais da janela principal.", "Aggiungi il cristallo a bassa o alta temperatura (parametro reticolare medio e U) all'elenco dei cristalli della finestra principale.", "Добавить кристалл при низкой или высокой температуре (средний параметр решётки и U) в список кристаллов главного окна.", "将低温或高温下的晶体 (平均晶格常数和 U) 添加到主窗口的晶体列表。", "將低溫或高溫下的晶體 (平均晶格常數和 U) 新增到主視窗的晶體清單。", "저온 또는 고온의 결정(평균 격자 상수와 U)을 주 창의 결정 목록에 추가."));
        toolTip.SetToolTip(buttonDiffuse, L("Diffuse scattering maps from the stored configurations, compared with a correlation shuffle.", "保持した配置から散漫散乱の図を描き、相関シャッフルと比べる。", "Diffuse Streukarten aus den gespeicherten Konfigurationen, verglichen mit einem Korrelations-Shuffle.", "Cartes de diffusion diffuse à partir des configurations enregistrées, comparées à un mélange des corrélations.", "Mapas de dispersión difusa a partir de las configuraciones guardadas, comparados con una mezcla de correlaciones.", "Mapas de espalhamento difuso a partir das configurações guardadas, comparados com um embaralhamento das correlações.", "Mappe di diffusione diffusa dalle configurazioni memorizzate, confrontate con un rimescolamento delle correlazioni.", "Карты диффузного рассеяния по сохранённым конфигурациям в сравнении с перемешиванием корреляций.", "由保存的构型绘制漫散射图，并与相关性打乱对比。", "由保存的構型繪製漫散射圖，並與相關性打亂對比。", "저장된 배치로 확산 산란 지도를 그리고 상관 셔플과 비교."));
    }

    #region 261218Cl 変更前 (D364: 判定を SandboxButtons へ移した)
    //void UpdateButtons(SessionSnapshot? s)
    //{
    //    var failed = controller.DisplayFailed;
    //    var has = controller.HasSession && !controller.Resetting && !failed;
    //    buttonStart.Enabled = !controller.HasSession && !controller.Resetting && !failed;
    //    buttonPause.Enabled = has && s?.State == SessionState.Running;
    //    buttonResume.Enabled = has && s?.State == SessionState.Paused;
        //buttonHeat.Enabled = has && s?.State is SessionState.Waiting or SessionState.Paused && s?.Progress?.Phase == HeatingPhase.AwaitingHeating; // Faulted では押せない (D327・P279) // 261217Cl 変更前 (V1b)
    //    var pending = controller.RequestPending; // 261217Cl 追加 (V1b、D347): 加熱・延長の結果を待つ間は両方を止める
    //    buttonHeat.Enabled = has && !pending && s?.State is SessionState.Waiting or SessionState.Paused && s?.Progress?.Phase == HeatingPhase.AwaitingHeating; // Faulted では押せない (D327・P279)
        // 261217Cl 追加 (V1b、D347・P308): 延長 (統計の区間で、計算が生きているとき)。文言は段階で替える
    //    var phase = s?.Progress?.Phase;
    //    var steps = $"(+{controller.ExtensionSteps:N0} steps)";
    //    buttonExtend.Text = phase switch
    //    {
    //        HeatingPhase.LowStatistics => $"Extend low-T statistics {steps}",
    //        HeatingPhase.AwaitingHeating => $"Continue at low T {steps}",
    //        HeatingPhase.HighStatistics => $"Extend high-T statistics {steps}",
    //        HeatingPhase.Completed => $"Continue at high T {steps}",
    //        _ => $"Extend {steps}",
    //    };
    //    buttonExtend.Enabled = has && !pending && s?.State is SessionState.Running or SessionState.Paused or SessionState.Waiting
    //        && phase is HeatingPhase.LowStatistics or HeatingPhase.AwaitingHeating or HeatingPhase.HighStatistics or HeatingPhase.Completed;
    //    buttonReset.Enabled = controller.HasSession && !controller.Resetting || failed;
    //}
    #endregion

    static long Key(RunSegment segment, long baseStep) => baseStep * 8 + (int)segment;

    void UpdateGraphs(SessionSnapshot s)
    {
        // 261218Cl 追加 (I62-D D406・I62-P P368): 縦線のドラッグの間は横軸を変えない (計算が進んでも、同じ画素が同じ時刻を指す)。終わりに最新の Snapshot で
        if (Graphs.Any(g => g.IsDraggingVerticalLine))
        {
            graphsDeferred = true;
            return;
        }
        double Ps(long step) => step * plan.TimeStepFs / 1000; // フレームの TimeFs / 1000 と同じ順 (P283)
        var end = Ps(s.TimelineThroughStep ?? 0);
        var thermo = new TimelineThermodynamic[s.Thermodynamic.Count];
        s.Thermodynamic.CopyTo(0, thermo);
        var structural = new TimelineStructural[s.Structural.Count];
        s.Structural.CopyTo(0, structural);
        if (!(end > 0) || thermo.Length == 0)
        {
            foreach (var g in Graphs) g.ClearProfile();
            return;
        }

        var tT = thermo.Select(x => Ps(x.Sample.Step)).ToArray();
        var kT = thermo.Select(x => Key(x.Segment, x.SegmentBaseStep)).ToArray();
        var temperature = new List<Profile>();
        //double? heat = s.Progress?.HeatAppliedAtStep is { } applied ? Ps(applied) : null; // 261217Cl 変更前 (I57-P P315: グラフの範囲の先の印は描かない)
        double? heat = s.Progress?.HeatAppliedAtStep is { } applied && applied <= (s.TimelineThroughStep ?? 0) ? Ps(applied) : null;
        AddLine(temperature, 0, heat ?? end, plan.LowTemperatureK, Color.Gray);
        if (heat is { } h)
        {
            AddLine(temperature, h, end, plan.HighTemperatureK, Color.Gray);
            temperature.Add(new Profile([new PointD(h, plan.LowTemperatureK), new PointD(h, plan.HighTemperatureK)], Color.Gray)); // 加熱の確定した歩の印 (P284)
        }
        AddSeries(temperature, tT, thermo.Select(x => x.Sample.TemperatureK).ToArray(), kT, end, graphControlTemperature, Color.Firebrick);
        //var intervals = controller.ShowIntervalEstimates ? LatestIntervals(s).Where(r => r.ThroughStep <= (s.TimelineThroughStep ?? 0)).ToList() : []; // 261217Cl 追加 (V1b、P309) // 261218Cl 変更前 (D364)
        var intervals = controller.ShowIntervalEstimates ? SandboxIntervals.OnGraph(s) : []; // 261217Cl 追加 (V1b、P309)。261218Cl 変更 (D364): 判定を SandboxIntervals へ
        AddEstimates(temperature, intervals, r => r.Statistics.TemperatureK, Ps, Color.Black, withSe: true); // 261217Cl 追加 (V1b)
        Show(graphControlTemperature, temperature, end);

        var lattice = new List<Profile>();
        //if (lowLatticeConstantA is { } low) AddLine(lattice, 0, end, low, Color.SeaGreen); // 261217Cl 変更前 (I57-P P315)
        // 緑の線は、確定した最新の低温の版がグラフの範囲 (TimelineThroughStep) に収まるときだけ (転記の失敗で標本が欠けたグラフに、先の標本の平均を重ねない。古い版へは戻らない)
        //if (lowLatticeConstantA is { } low && s.CompletedResults.LastOrDefault(r => r.Segment == RunSegment.LowStatistics) is { } lowDone && lowDone.ThroughStep <= (s.TimelineThroughStep ?? 0)) // 261218Cl 変更前 (D364)
        if (lowLatticeConstantA is { } low && SandboxIntervals.LowLineOnGraph(s)) // 261218Cl 変更 (D364、I65-D D440): 判定を SandboxIntervals へ
            AddLine(lattice, 0, end, low, Color.SeaGreen);
        AddSeries(lattice, tT, thermo.Select(x => x.Sample.LatticeConstantA).ToArray(), kT, end, graphControlLattice, Color.Navy);
        AddEstimates(lattice, intervals, r => r.Statistics.LatticeConstantA, Ps, Color.Black, withSe: true); // 261217Cl 追加 (V1b)
        Show(graphControlLattice, lattice, end, zoomY: true); // 1 % の伸びが見えるよう、縦軸は値の範囲に合わせる (0 から始めない。I54-D D314)

        var tS = structural.Select(x => Ps(x.Sample.Step)).ToArray();
        var kS = structural.Select(x => Key(x.Segment, x.SegmentBaseStep)).ToArray();
        var rms = new List<Profile>();
        AddSeries(rms, tS, structural.Select(x => Math.Sqrt(x.Sample.MeanSquaredDisplacementA2)).ToArray(), kS, end, graphControlRms, Color.DarkOrange);
        AddEstimates(rms, intervals, r => r.Statistics.RmsDisplacementA, Ps, Color.Black, withSe: true); // 261217Cl 追加 (V1b): 区間の √⟨M⟩ (瞬間の RMS の平均ではない。P304)
        Show(graphControlRms, rms, end);

        var reflections = new List<Profile>();
        foreach (var (amplitude, color) in new (Func<StructuralSample, Complex>, Color)[] { (x => x.S111, Color.RoyalBlue), (x => x.S222, Color.Crimson), (x => x.S200, Color.ForestGreen) })
        {
            var r = new double[structural.Length];
            if (controller.CumulativeReflections) TimelineMath.CumulativeIntensity(structural, amplitude, r);
            else TimelineMath.MovingIntensity(structural, amplitude, ReflectionWindow, r);
            AddSeries(reflections, tS, r, kS, end, graphControlReflections, color);
        }
        // 261217Cl 追加 (V1b、P304): 区間の |⟨S⟩|² (3 本とも平均の線、SE の線は R₂₂₂ だけ。混み合わせない)
        AddEstimates(reflections, intervals, r => r.Statistics.R111, Ps, Color.DarkBlue, withSe: false);
        AddEstimates(reflections, intervals, r => r.Statistics.R222, Ps, Color.DarkRed, withSe: true);
        AddEstimates(reflections, intervals, r => r.Statistics.R200, Ps, Color.DarkGreen, withSe: false);
        Show(graphControlReflections, reflections, end);
    }

    /// <summary>261218Cl 追加 (V3b、設計書 §8.15、codex2 I69-D D471・D472): 保存した組の状態とグラフ。a・RMS は全配置、T は熱力学の値がある配置だけ (欠測は結ばない)、
    /// 反射は歩 0 を除く配置から (移動窓は直近 50 枚の保存した配置)。区間の推定値・緑の線は無い (ファイルに区間の結果が無い)。
    /// 孤立した 1 点も見えるよう、前後と結ばない点は短い横線にする (GraphControl は 2 点未満の線を描かない)</summary>
    public void ShowFile(SavedRun run)
    {
        labelStatus.Text = SandboxSaveText.Describe(run);
        shownSnapshot = null;
        lowLatticeConstantA = null;
        UpdateButtons(null);
        if (Graphs.Any(g => g.IsDraggingVerticalLine))
        {
            graphsDeferred = true;
            return;
        }
        var p = run.Plan;
        double Ps(long step) => step * p.TimeStepFs / 1000;
        var t = run.Timeline;
        var through = Math.Max(run.Manifest.ThroughStep ?? 0, t.StepAt(t.Count - 1));
        var end = Ps(Math.Max(1, through)); // 歩 0 だけでも横軸の幅を 0 にしない
        var values = run.Values;
        var x = values.Select(v => Ps(v.Step)).ToArray();
        var keys = values.Select(v => v.Segment is { } s ? Key(s, v.BaseStep) : -1).ToArray();
        var tick = end * 2.0 / Math.Max(100, graphControlTemperature.Width); // 孤立点の横線の半幅 (約 2 画素)

        var temperature = new List<Profile>();
        double? heat = run.Manifest.HeatAppliedAtStep is { } applied && applied <= through ? Ps(applied) : null;
        AddLine(temperature, 0, heat ?? end, p.LowTemperatureK, Color.Gray);
        if (heat is { } h)
        {
            AddLine(temperature, h, end, p.HighTemperatureK, Color.Gray);
            temperature.Add(new Profile([new PointD(h, p.LowTemperatureK), new PointD(h, p.HighTemperatureK)], Color.Gray));
        }
        AddSeries(temperature, x, values.Select(v => v.Thermodynamics?.TemperatureK ?? double.NaN).ToArray(), keys, end, graphControlTemperature, Color.Firebrick, tick);
        Show(graphControlTemperature, temperature, end);

        var lattice = new List<Profile>();
        AddSeries(lattice, x, values.Select(v => v.LatticeConstantA).ToArray(), keys, end, graphControlLattice, Color.Navy, tick);
        Show(graphControlLattice, lattice, end, zoomY: true);

        var rms = new List<Profile>();
        AddSeries(rms, x, values.Select(v => v.RmsDisplacementA).ToArray(), keys, end, graphControlRms, Color.DarkOrange, tick);
        //Show(graphControlRms, rms, end); // 261218Cl 変更前 (I70)
        Show(graphControlRms, rms, end, flatHeight: 0.3); // 261218Cl 変更 (I70-D D484): 歩 0 だけ (RMS = 0) でも縦軸に幅を持たせて点を描く

        var structural = run.Structural.ToArray();
        var tS = structural.Select(s => Ps(s.Sample.Step)).ToArray();
        var kS = structural.Select(s => Key(s.Segment, s.SegmentBaseStep)).ToArray();
        var reflections = new List<Profile>();
        foreach (var (amplitude, color) in new (Func<StructuralSample, Complex>, Color)[] { (x => x.S111, Color.RoyalBlue), (x => x.S222, Color.Crimson), (x => x.S200, Color.ForestGreen) })
        {
            var r = new double[structural.Length];
            if (controller.CumulativeReflections) TimelineMath.CumulativeIntensity(structural, amplitude, r);
            else TimelineMath.MovingIntensity(structural, amplitude, ReflectionWindow, r);
            AddSeries(reflections, tS, r, kS, end, graphControlReflections, color, tick);
        }
        Show(graphControlReflections, reflections, end);
        //graphControlReflections.GraphTitle = controller.CumulativeReflections ? "Reflection intensity R (blue 111, red 222, green 200; cumulative over the saved frames)"
        //    : "Reflection intensity R (blue 111, red 222, green 200; moving: last 50 saved frames)"; // 261218Cl 変更前 (I79)
        graphControlReflections.GraphTitle = ReflectionTitle(controller.CumulativeReflections ? "; cumulative over the saved frames" : "; moving: last 50 saved frames");
    }

    /// <summary>261218Cl 追加 (I79-D D568): 反射のグラフの題。元素で質量が違えば反射は質量で重みづけしている (HeatingObserver.WeightedReflections と同じ条件)</summary>
    string ReflectionTitle(string tail = "")
    {
        var model = controller.ShownPlan.Model;
        var weighted = model.Count > 1 && model.SpeciesAt(1).Scale.MassU != model.SpeciesAt(0).Scale.MassU;
        return $"Reflection intensity R (blue 111, red 222, green 200{(weighted ? "; mass-weighted" : "")}{tail})";
    }

    GraphControl[] Graphs => [graphControlTemperature, graphControlLattice, graphControlRms, graphControlReflections];

    /// <summary>261218Cl 追加 (V2、D380・P341・P342): 再生している配置の時刻 (ps) の縦線を 4 枚に (null なら消す)。系列は作り直さず Draw だけ。
    /// D380・P341 の案の Annotations の点線 (不透明度 90 で固定) は実機で見えにくかったので、色を選べる実線の VerticalLines にした (交点の値の表示は既定で出ない)。
    /// 縦線は系列の更新 (AddProfiles) でも残る。ClearProfile では消えないので、消すときは空にする。
    /// 261218Cl 変更 (I63-P P387): 縦線をドラッグした後は、同じ時刻でも 4 枚に設定し直す (replayMarkerDirty)</summary>
    public void SetReplayMarker(double? ps)
    {
        //if (ps == replayMarkerPs) return; // 261218Cl 変更前
        if (ps == replayMarkerPs && !replayMarkerDirty) return;
        (replayMarkerPs, replayMarkerDirty) = (ps, false);
        PointD[] marks = ps is { } x ? [new PointD(x, double.NaN)] : [];
        foreach (var g in Graphs)
        {
            g.VerticalLineColor = Color.DarkSlateBlue;
            g.VerticalLines = marks;
            g.Draw();
        }
    }

    /// <summary>画素の幅に間引き、線の切れ目 (区間の境目・欠測) ごとに別の Profile にする。
    /// 261218Cl 追加 (V3b、I69-D D472): isolatedTick &gt; 0 なら、1 点だけの Profile を半幅 isolatedTick の短い横線にする (GraphControl は 2 点未満を描かない)</summary>
    //void AddSeries(List<Profile> profiles, double[] x, double[] y, long[] keys, double end, GraphControl g, Color color) // 261218Cl 変更前 (V3b)
    void AddSeries(List<Profile> profiles, double[] x, double[] y, long[] keys, double end, GraphControl g, Color color, double isolatedTick = 0)
    {
        if (x.Length == 0) return;
        work.Clear();
        TimelineMath.Decimate(x, y, 0, end, Math.Max(50, g.Width - 60), work, keys);
        Profile? p = null;
        foreach (var q in work)
        {
            if (q.StartsLine || p is null)
            {
                if (p is { Pt.Count: > 0 }) profiles.Add(p);
                p = new Profile(color);
            }
            p.Pt.Add(new PointD(q.X, q.Y));
        }
        if (p is { Pt.Count: > 0 }) profiles.Add(p);
        if (isolatedTick > 0) // 261218Cl 追加 (V3b)
            foreach (var single in profiles.Where(s => s.Pt.Count == 1 && s.Color == color))
            {
                var q = single.Pt[0];
                single.Pt.Clear();
                single.Pt.AddRange([new PointD(q.X - isolatedTick, q.Y), new PointD(q.X + isolatedTick, q.Y)]);
            }
    }

    /// <summary>261217Cl 追加 (V1b、P304・D345): 区間ごとに、区間の時間 (b, 観測の終わり] の平均の線と ±1 SE の線 (SE が無ければ平均だけ。取得不能なら出さない)</summary>
    static void AddEstimates(List<Profile> profiles, List<IntervalResult> intervals, Func<IntervalResult, Estimate> select, Func<long, double> ps, Color color, bool withSe)
    {
        foreach (var r in intervals)
        {
            var e = select(r);
            if (e.Value is not { } v || !double.IsFinite(v) || e.Status == EstimateStatus.Unavailable) continue;
            var (x0, x1) = (ps(r.BaseStep), ps(r.ThroughStep));
            AddLine(profiles, x0, x1, v, color);
            if (withSe && e.StandardError is { } se && double.IsFinite(se) && e.Status != EstimateStatus.MeanOnly)
            {
                var light = Color.FromArgb(Math.Min(255, color.R + 120), Math.Min(255, color.G + 120), Math.Min(255, color.B + 120));
                AddLine(profiles, x0, x1, v - se, light);
                AddLine(profiles, x0, x1, v + se, light);
            }
        }
    }

    static void AddLine(List<Profile> profiles, double x0, double x1, double y, Color color)
    {
        if (x1 > x0) profiles.Add(new Profile([new PointD(x0, y), new PointD(x1, y)], color));
    }

    /// <summary>zoomY なら縦軸を値の範囲 (上下に 10 % の余白) に合わせる。
    /// 261218Cl 追加 (I70-D D484): flatHeight &gt; 0 なら、全点が同じ値 (歩 0 だけの RMS = 0 など) のときの縦軸を min(0, 値) から高さ h = max(flatHeight, 1.2|値|) に、上下に 5 % の余白をつけて (高さ 0 では描かれない)</summary>
    //static void Show(GraphControl g, List<Profile> profiles, double end, bool zoomY = false) // 261218Cl 変更前 (I70)
    static void Show(GraphControl g, List<Profile> profiles, double end, bool zoomY = false, double flatHeight = 0)
    {
        if (profiles.Count == 0)
        {
            g.ClearProfile();
            return;
        }
        var (y0, height) = (double.NaN, double.NaN);
        if (zoomY)
        {
            var (min, max) = (profiles.Min(p => p.Pt.Min(q => q.Y)), profiles.Max(p => p.Pt.Max(q => q.Y)));
            var pad = Math.Max(0.1 * (max - min), 1e-4 * Math.Abs(max));
            if (double.IsFinite(pad) && pad > 0) (y0, height) = (min - pad, max - min + 2 * pad);
        }
        else if (flatHeight > 0) // 261218Cl 追加 (I70-D D484)
        {
            var finite = profiles.SelectMany(p => p.Pt).Select(q => q.Y).Where(double.IsFinite).ToArray();
            var h = finite.Length > 0 ? Math.Max(flatHeight, 1.2 * Math.Abs(finite[0])) : 0;
            if (finite.Length > 0 && finite.Min() == finite.Max())
            {
                (y0, height) = (Math.Min(0, finite[0]) - 0.05 * h, 1.1 * h); // 下に 5 % の余白 (値 0 の線を軸の線に重ねない)
                // GraphControl はデータの範囲の外の表示範囲を無視するので、見えない縦の線でデータの範囲を広げる (共有の部品は替えない)
                profiles.Add(new Profile([new PointD(0, y0), new PointD(0, y0 + height)], Color.Transparent));
            }
        }
        //g.AddProfiles([.. profiles], new RectangleD(0, y0, end, height), minimalX: 0, maximalX: end); // 4 枚とも横軸 0〜end (データの範囲から決めさせない。D322・P274) // 261218Cl 変更前 (I61)
        // 261218Cl 変更 (I60-D D397・I61-P P361): 横軸の右に約 4 画素の余白 (上端 end ちょうどは画像の幅の外に写り、最後の配置の再生の縦線が見えない。
        // 縦線の位置を内側へ寄せると、加熱の直後の配置の線が加熱の段より左に出るので、位置は替えずに軸を広げる。系列・推定値の線の終わりは end のまま)
        var axisEnd = end * (1 + 4.0 / Math.Max(100, g.Width));
        g.AddProfiles([.. profiles], new RectangleD(0, y0, axisEnd, height), minimalX: 0, maximalX: axisEnd);
    }
    #endregion

    #region リセット・失敗
    /// <summary>261217Cl 追加</summary>
    public void ShowResetting()
    {
        labelStatus.Text = "Stopping the run…";
        UpdateButtons(null);
    }

    /// <summary>261217Cl 追加: リセットの後 (前の実験のグラフ・値・低温の値を消す)</summary>
    public void ClearRun()
    {
        lowLatticeConstantA = null;
        shownSnapshot = null; // 261217Cl 追加 (V1b)
        foreach (var g in Graphs) g.ClearProfile();
        //graphControlReflections.GraphTitle = "Reflection intensity R (blue 111, red 222, green 200)"; // 261218Cl 追加 (V3b): File の題を戻す // 261218Cl 変更前 (I79)
        graphControlReflections.GraphTitle = ReflectionTitle();
        SetReplayMarker(null); // 261218Cl 追加 (V2)
        SetReplayNote("");
        UpdateButtons(null);
    }

    /// <summary>261217Cl 追加: 表示の更新が失敗した (タイマーは止まる)</summary>
    public void ShowError(Exception ex)
    {
        labelStatus.Text = $"The display stopped after an error (the run was asked to pause; Reset to start again): {ex.GetType().Name}: {ex.Message}";
        UpdateButtons(null);
    }
    #endregion

    #region 操作
    void buttonStart_Click(object? sender, EventArgs e) => controller.Start();

    void buttonPause_Click(object? sender, EventArgs e) => controller.Pause();

    void buttonResume_Click(object? sender, EventArgs e) => controller.Resume();

    void buttonHeat_Click(object? sender, EventArgs e) => controller.Heat();

    void buttonReset_Click(object? sender, EventArgs e) => controller.Reset();

    void buttonShow3D_Click(object? sender, EventArgs e) => controller.ShowViewer();

    //void comboBoxMagnification_SelectedIndexChanged(object? sender, EventArgs e) =>
    //    controller.SetMagnification(comboBoxMagnification.SelectedIndex switch { 0 => 1, 2 => 5, 3 => 10, _ => 2 }); // 261217Cl 変更前 (V1b: 3D の窓へ)

    void buttonExtend_Click(object? sender, EventArgs e) => controller.Extend(); // 261217Cl 追加 (V1b)

    void buttonExtendLong_Click(object? sender, EventArgs e) => controller.Extend(5); // 261219Cl 追加 (A4、作者 12-19): 延長 5 回分 (+100,000 歩) をまとめて

    void buttonAddCrystal_Click(object? sender, EventArgs e) => controller.AddCrystal(); // 261219Cl 追加 (A4): 「T の結晶」を主画面の一覧へ

    void buttonDiffuse_Click(object? sender, EventArgs e) => controller.ShowDiffuse(); // 261219Cl 追加 (A3a): 散漫散乱と相関シャッフル

    void checkBoxEstimates_CheckedChanged(object? sender, EventArgs e) => controller?.SetIntervalEstimates(checkBoxEstimates.Checked); // 261217Cl 追加 (V1b)

    void comboBoxReflections_SelectedIndexChanged(object? sender, EventArgs e) => controller.SetCumulativeReflections(comboBoxReflections.SelectedIndex == 1);

    /// <summary>261218Cl 追加 (V3a): 次の開始で使う保持の間隔 (窓の作成中は Controller の form がまだ無いので、計画の欄は窓が直す)</summary>
    void comboBoxStride_SelectedIndexChanged(object? sender, EventArgs e)
    {
        controller.SetConfigurationStride(comboBoxStride.SelectedIndex == 1 ? 20 : 50);
        UpdatePlan();
    }

    async void buttonSave_Click(object? sender, EventArgs e) => await controller.SaveAsync(); // 261218Cl 追加 (V3a。SaveAsync は例外を出さない。I67-D D449)

    void buttonCancelSave_Click(object? sender, EventArgs e) => controller.CancelSave(); // 261218Cl 追加 (V3a)。261218Cl 変更 (V3b): 読み込みの取り消しも

    async void buttonOpen_Click(object? sender, EventArgs e) => await controller.OpenAsync(); // 261218Cl 追加 (V3b。OpenAsync は例外を出さない)

    void buttonSetup_Click(object? sender, EventArgs e) => MdSandbox.Setup(this); // 261218Cl 追加 (多元素化 E5): 元素・構造を選ぶ窓 (決めたら Controller ごと作り直す)

    /// <summary>閉じる操作は隠すだけ (隠れている間は Controller が計算を一時停止する)。本当の終了 (ApplicationExitCall・Windows の終了の問い合わせ) は FormBase が取り消しを外す (D320・P289)</summary>
    void FormMDSimulation_FormClosing(object? sender, FormClosingEventArgs e)
    {
        e.Cancel = true;
        Hide();
    }

    //void FormMDSimulation_Resize(object? sender, EventArgs e) => controller?.MarkGraphsDirty(); // 261219Cl 変更前 (指摘 1)
    void FormMDSimulation_Resize(object? sender, EventArgs e)
    {
        // 261219Cl 追加 (作者の目視 12-19 の指摘 1): 計画の行・状態の欄・値の欄を窓の幅で折り返す (AutoSize の Label は MaximumSize の幅で折り返す)
        foreach (var label in (Label[])[labelPlan, labelStatus, labelValues])
            label.MaximumSize = new Size(Math.Max(1, ClientSize.Width), 0);
        controller?.MarkGraphsDirty();
    }
    #endregion
}
