#nullable enable
using System;
using System.Windows.Forms;
using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Presentation;
using ReciPro.Atomistics.Runs;

namespace ReciPro.MDSimulation;

/// <summary>261219Cl 追加 (A4、設計書 §8.18、codex2 I74-D D507・D512・I81-D D577): 「T の結晶」の確認の箱。低温・高温の確定した最新版のどちらから作るか
/// (無い側は選べない)・固溶体だけ推定した静的なずれを U に足すか (既定は熱振動だけ)・足した後に選ぶか (既定 ON) を選び、要約・注意を示す。
/// 作れなければ理由を示し、Add を押せない。箱を開いた時点の記述 (<see cref="Crystal"/>) を返す (Controller が版を確かめ直す)</summary>
internal partial class FormMDAddCrystal : Form
{
    readonly StandardHeatingPlan plan;
    readonly IntervalResult? low, high;

    /// <summary>261219Cl 追加: low・high はそれぞれの確定した最新版 (無ければ null。両方 null にはしない)</summary>
    public FormMDAddCrystal(StandardHeatingPlan plan, IntervalResult? low, IntervalResult? high)
    {
        InitializeComponent();
        (this.plan, this.low, this.high) = (plan, low, high);
        radioButtonLow.Enabled = low is not null;
        radioButtonHigh.Enabled = high is not null;
        checkBoxStatic.Enabled = plan.Lattice == LatticeKind.SolidSolution;
        if (low is not null) radioButtonLow.Text = $"Low temperature ({plan.LowTemperatureK:F0} K target; v{low.Version}, through step {low.ThroughStep:N0})";
        if (high is not null) radioButtonHigh.Text = $"High temperature ({plan.HighTemperatureK:F0} K target; v{high.Version}, through step {high.ThroughStep:N0})";
        (high is not null ? radioButtonHigh : radioButtonLow).Checked = true; // 新しい方 (高温があれば高温)
        UpdateSummary();
    }

    /// <summary>261219Cl 追加: 選んだ条件の記述 (作れなければ null)</summary>
    public TemperatureCrystal? Crystal { get; private set; }

    /// <summary>261219Cl 追加: 足した後にその行を選ぶか</summary>
    public bool SelectNew => checkBoxSelect.Checked;

    void inputs_Changed(object? sender, EventArgs e)
    {
        if (sender is RadioButton { Checked: false }) return; // 外れた側の通知は飛ばす
        UpdateSummary();
    }

    void UpdateSummary()
    {
        var source = radioButtonHigh.Checked ? high : low;
        if (source is null)
        {
            (Crystal, buttonOK.Enabled, textBoxSummary.Text) = (null, false, "No completed statistics interval.");
            return;
        }
        var a = TemperatureCrystal.Assess(plan, source, checkBoxStatic.Checked);
        Crystal = a.Crystal;
        buttonOK.Enabled = a.Crystal is not null;
        textBoxSummary.Text = a.Crystal is { } c
            ? TemperatureCrystalText.Summary(c).Replace("\n", "\r\n").Replace("\r\r\n", "\r\n")
              + "\r\n\r\nThe crystal is added at the end of the main window's crystal list and is kept there (it is not updated when the run is extended or reset)."
            : $"This crystal cannot be made: {a.Reason}";
    }
}
