#nullable enable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Windows.Forms;
using Crystallography;
using Crystallography.Controls;
using ReciPro.Atomistics.Execution;
using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Runs;

namespace ReciPro.MDSimulation;

/// <summary>261217Cl 追加 (MD Sandbox の試作 V1a、設計書 §1.10・§8.12、codex2 I54-D D303・D314・D315・I54-P P260〜P265): 標準の加熱実験の操作と数値・グラフの窓。
/// 数値の欄はフレーム (いま見ている歩) から、状態・グラフは Snapshot (観測した標本) から (同じ歩とは限らない)。グラフの横軸は物理時間 (ps)。
/// 4 枚: T (目標の階段線つき。加熱の確定した歩で替わる)・a (低温の ā の水平線つき)・格子点からの RMS・反射 R₁₁₁・R₂₂₂・R₂₀₀
/// (既定は直近 50 構造標本の移動窓の複素平均の強度。累積に切り替えられる。どちらも区間をまたがず、間引きの前に全標本から求める)。
/// 区間の境目・欠測で線を切るため、線の切れ目ごとに別の Profile にする (GraphControl は NaN を除いて前後をつなぐ。D314・P261)。× は隠すだけ (隠れている間は計算を一時停止する。Controller)。
/// I55 の直し: 横軸は 4 枚とも 0〜いまの時刻 (データの範囲から自動で決めさせない。D322・P274)、マウスの操作 (対数軸など) は止め、軸の名前を出す (P275)。圧力は MPa (P282)。
/// 原子の ID は書き出し (extxyz・JSON の pairIds) と同じ 1 始まりで示す (D328・P291)</summary>
internal partial class FormMDSimulation : FormBase
{
    const int ReflectionWindow = 50;
    readonly MDViewerController controller;
    readonly StandardHeatingPlan plan;
    readonly ObservationPlan observation;
    readonly List<PlotPoint> work = [];
    double? lowLatticeConstantA;

    /// <summary>261217Cl 追加</summary>
    public FormMDSimulation(MDViewerController controller, StandardHeatingPlan plan, ObservationPlan observation)
    {
        InitializeComponent();
        (this.controller, this.plan, this.observation) = (controller, plan, observation);
        comboBoxMagnification.SelectedIndex = 1; // ×2
        comboBoxReflections.SelectedIndex = 0; // 移動窓
        labelPlan.Text = $"Ar (Lennard-Jones), {plan.AtomCount} atoms (FCC {plan.CellsPerEdge}×{plan.CellsPerEdge}×{plan.CellsPerEdge}), "
            + $"T = {plan.LowTemperatureK:F1} K → {plan.HighTemperatureK:F1} K, P = {plan.PressureEvPerA3 * MPa:F2} MPa, Δt = {plan.TimeStepFs:F2} fs, "
            + $"atoms A–B = {observation.PairA + 1}–{observation.PairB + 1} (IDs from 1, as in the exported files)";
        SetGraph(graphControlTemperature, "Temperature (grey: target)", "T (K)");
        SetGraph(graphControlLattice, "Lattice constant a = ∛V / nc (green: low-temperature ā)", "a (Å)");
        SetGraph(graphControlRms, "RMS displacement from the lattice points", "RMS (Å)");
        SetGraph(graphControlReflections, "Reflection intensity R (blue 111, red 222, green 200)", "R");
        UpdateButtons(null);
    }

    const double MPa = PhysicalConstants.EvPerA3ToGPa * 1000;

    static void SetGraph(GraphControl g, string title, string axisY)
    {
        g.GraphTitle = title;
        g.AllowMouseOperation = false; // 対数軸・範囲の変更は試作では使わない (時刻 0 の線と線形の間引きが壊れる。P275・D322)
        g.AxisLabelX = "Time (ps)";
        g.AxisLabelY = axisY;
    }

    #region 数値の欄
    /// <summary>261217Cl 追加: 開始の前 (歩 0 の静止した FCC)</summary>
    public void ShowInitial(StructuralSample sample)
    {
        labelStatus.Text = "Ready. Press Start to run the standard heating experiment.";
        labelValues.Text = $"Step 0 (static FCC, a = {plan.LatticeConstantA:F4} Å)\r\n"
            + $"distance A–B = {sample.SelectedDistanceA:F3} Å";
        UpdateButtons(null);
    }

    /// <summary>261217Cl 追加: いま見ている歩の瞬間の値 (フレームと、同じ配置から求めた構造の標本)</summary>
    public void ShowFrame(SessionFrame frame, StructuralSample sample, double? lowLatticeConstantA)
    {
        var pressure = frame.PressureEvPerA3 is { } p ? $"{p * MPa:F1} MPa" : "—";
        var targetT = frame.TargetTemperatureK is { } tt ? $" (target {tt:F1} K)" : "";
        var targetP = frame.TargetPressureEvPerA3 is { } tp ? $" (target {tp * MPa:F2} MPa)" : "";
        var strain = lowLatticeConstantA is { } low ? $"   instantaneous strain from the low-temperature ā = {100 * (frame.LatticeConstantA / low - 1):+0.000;-0.000} %" : "";
        labelValues.Text = $"Step {frame.Step:N0}   t = {frame.TimeFs / 1000:F2} ps   {frame.Segment}\r\n"
            + $"T = {frame.TemperatureK:F1} K{targetT}   P = {pressure}{targetP}\r\n"
            + $"a = {frame.LatticeConstantA:F4} Å{strain}\r\n"
            + $"K/N = {frame.KineticPerAtomEv * 1000:F2} meV   U/N = {frame.PotentialPerAtomEv * 1000:F2} meV\r\n"
            + $"RMS from the lattice points = {Math.Sqrt(sample.MeanSquaredDisplacementA2):F3} Å   distance A–B = {sample.SelectedDistanceA:F3} Å"
            + $"   (3D displacements ×{controller.Magnification:0}, display only)";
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
        if (lowLatticeConstantA is { } low) status += $"\r\nLow-temperature ā = {low:F4} Å (green frame and line)";
        if (s.CompletedResults.LastOrDefault(r => r.Segment == RunSegment.HighStatistics)?.Statistics.LatticeConstantA.Value is { } high)
            status += $"   high-temperature ā = {high:F4} Å";
        if (s.Commands.LastOrDefault() is { Accepted: false } rejected) status += $"\r\nRejected: {rejected.Kind} ({rejected.RejectedReason})";
        if (s.Failure is { } f) status += $"\r\nFailed: {f.Kind} {f.StepFailure?.ToString() ?? f.Exception?.Message ?? ""}";
        labelStatus.Text = status;
        UpdateButtons(s);
        UpdateGraphs(s);
    }

    void UpdateButtons(SessionSnapshot? s)
    {
        var failed = controller.DisplayFailed;
        var has = controller.HasSession && !controller.Resetting && !failed;
        buttonStart.Enabled = !controller.HasSession && !controller.Resetting && !failed;
        buttonPause.Enabled = has && s?.State == SessionState.Running;
        buttonResume.Enabled = has && s?.State == SessionState.Paused;
        buttonHeat.Enabled = has && s?.State is SessionState.Waiting or SessionState.Paused && s?.Progress?.Phase == HeatingPhase.AwaitingHeating; // Faulted では押せない (D327・P279)
        buttonReset.Enabled = controller.HasSession && !controller.Resetting || failed;
    }

    static long Key(RunSegment segment, long baseStep) => baseStep * 8 + (int)segment;

    void UpdateGraphs(SessionSnapshot s)
    {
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
        double? heat = s.Progress?.HeatAppliedAtStep is { } applied ? Ps(applied) : null;
        AddLine(temperature, 0, heat ?? end, plan.LowTemperatureK, Color.Gray);
        if (heat is { } h)
        {
            AddLine(temperature, h, end, plan.HighTemperatureK, Color.Gray);
            temperature.Add(new Profile([new PointD(h, plan.LowTemperatureK), new PointD(h, plan.HighTemperatureK)], Color.Gray)); // 加熱の確定した歩の印 (P284)
        }
        AddSeries(temperature, tT, thermo.Select(x => x.Sample.TemperatureK).ToArray(), kT, end, graphControlTemperature, Color.Firebrick);
        Show(graphControlTemperature, temperature, end);

        var lattice = new List<Profile>();
        if (lowLatticeConstantA is { } low) AddLine(lattice, 0, end, low, Color.SeaGreen);
        AddSeries(lattice, tT, thermo.Select(x => x.Sample.LatticeConstantA).ToArray(), kT, end, graphControlLattice, Color.Navy);
        Show(graphControlLattice, lattice, end, zoomY: true); // 1 % の伸びが見えるよう、縦軸は値の範囲に合わせる (0 から始めない。I54-D D314)

        var tS = structural.Select(x => Ps(x.Sample.Step)).ToArray();
        var kS = structural.Select(x => Key(x.Segment, x.SegmentBaseStep)).ToArray();
        var rms = new List<Profile>();
        AddSeries(rms, tS, structural.Select(x => Math.Sqrt(x.Sample.MeanSquaredDisplacementA2)).ToArray(), kS, end, graphControlRms, Color.DarkOrange);
        Show(graphControlRms, rms, end);

        var reflections = new List<Profile>();
        foreach (var (amplitude, color) in new (Func<StructuralSample, Complex>, Color)[] { (x => x.S111, Color.RoyalBlue), (x => x.S222, Color.Crimson), (x => x.S200, Color.ForestGreen) })
        {
            var r = new double[structural.Length];
            if (controller.CumulativeReflections) TimelineMath.CumulativeIntensity(structural, amplitude, r);
            else TimelineMath.MovingIntensity(structural, amplitude, ReflectionWindow, r);
            AddSeries(reflections, tS, r, kS, end, graphControlReflections, color);
        }
        Show(graphControlReflections, reflections, end);
    }

    GraphControl[] Graphs => [graphControlTemperature, graphControlLattice, graphControlRms, graphControlReflections];

    /// <summary>画素の幅に間引き、線の切れ目 (区間の境目・欠測) ごとに別の Profile にする</summary>
    void AddSeries(List<Profile> profiles, double[] x, double[] y, long[] keys, double end, GraphControl g, Color color)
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
    }

    static void AddLine(List<Profile> profiles, double x0, double x1, double y, Color color)
    {
        if (x1 > x0) profiles.Add(new Profile([new PointD(x0, y), new PointD(x1, y)], color));
    }

    /// <summary>zoomY なら縦軸を値の範囲 (上下に 10 % の余白) に合わせる</summary>
    static void Show(GraphControl g, List<Profile> profiles, double end, bool zoomY = false)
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
        g.AddProfiles([.. profiles], new RectangleD(0, y0, end, height), minimalX: 0, maximalX: end); // 4 枚とも横軸 0〜end (データの範囲から決めさせない。D322・P274)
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
        foreach (var g in Graphs) g.ClearProfile();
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

    void comboBoxMagnification_SelectedIndexChanged(object? sender, EventArgs e) =>
        controller.SetMagnification(comboBoxMagnification.SelectedIndex switch { 0 => 1, 2 => 5, 3 => 10, _ => 2 });

    void comboBoxReflections_SelectedIndexChanged(object? sender, EventArgs e) => controller.SetCumulativeReflections(comboBoxReflections.SelectedIndex == 1);

    /// <summary>閉じる操作は隠すだけ (隠れている間は Controller が計算を一時停止する)。本当の終了 (ApplicationExitCall・Windows の終了の問い合わせ) は FormBase が取り消しを外す (D320・P289)</summary>
    void FormMDSimulation_FormClosing(object? sender, FormClosingEventArgs e)
    {
        e.Cancel = true;
        Hide();
    }

    void FormMDSimulation_Resize(object? sender, EventArgs e) => controller?.MarkGraphsDirty();
    #endregion
}
