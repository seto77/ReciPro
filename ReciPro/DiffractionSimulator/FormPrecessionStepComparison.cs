// 261231Cl 新規作成: 歳差 (電子) の方位の数による強度の違いを比べる画面
#region using
using Crystallography;
using Crystallography.Controls;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
#endregion

namespace ReciPro;

/// <summary>最大の方位の数 M で 1 回だけ解き、方位を間引いた M/4・M/2 の強度と並べる。回折シミュレータの表示中の結果は書き換えない</summary>
public partial class FormPrecessionStepComparison : FormBase
{
    public FormDiffractionSimulator FormDiffractionSimulator;

    /// <summary>表を計算した条件 (CSV の先頭の行)</summary>
    private string[] conditions = [];
    /// <summary>表を計算したときの <see cref="CurrentKey"/></summary>
    private (Crystal, string)? tableKey;
    private (Crystal, string) CurrentKey(FormDiffractionSimulator sim) => (sim.formMain.Crystal,
        FormattableString.Invariant($"{sim.Energy}|{sim.formMain.Crystal?.RotationMatrix.Tuple}|{sim.PrecessionAngle}|{sim.Thickness}|{sim.NumberOfDiffractedWaves}|{BetheMethod.ElasticIonModel}|{BetheMethod.AnisotropicAbsorption}|{sim.formMain.Crystal?.StructureVersion}")); // 270102Cl 変更: 散乱因子・吸収の模型と、結晶の構造の版も

    public FormPrecessionStepComparison()
    {
        InitializeComponent();
        HelpPage = "7-diffraction-simulator/2-ped-simulation";

        Text = Localization.Loc(en: "Comparison of precession steps", ja: "歳差の分割数の比較", de: "Vergleich der Präzessionsschritte", fr: "Comparaison des pas de précession",
            es: "Comparación de pasos de precesión", pt: "Comparação dos passos de precessão", it: "Confronto dei passi di precessione", ru: "Сравнение шагов прецессии",
            zhHans: "进动步数的比较", zhHant: "進動步數的比較", ko: "세차 단계 수 비교");
        numericBoxMaxSteps.HeaderText = Localization.Loc(en: "Maximum steps", ja: "最大の分割数", de: "Max. Schrittzahl", fr: "Nombre max. de pas", es: "Máx. de pasos",
            pt: "Máx. de passos", it: "N. max. di passi", ru: "Макс. число шагов", zhHans: "最大步数", zhHant: "最大步數", ko: "최대 단계 수");
        buttonCompute.Text = Localization.Loc(en: "Calculate", ja: "計算", de: "Berechnen", fr: "Calculer", es: "Calcular", pt: "Calcular", it: "Calcola", ru: "Рассчитать",
            zhHans: "计算", zhHant: "計算", ko: "계산");
        buttonSaveCsv.Text = Localization.Loc(en: "Save as CSV", ja: "CSV で保存", de: "Als CSV speichern", fr: "Enregistrer en CSV", es: "Guardar como CSV", pt: "Salvar como CSV",
            it: "Salva come CSV", ru: "Сохранить как CSV", zhHans: "另存为 CSV", zhHant: "另存為 CSV", ko: "CSV로 저장");
        buttonCopy.Text = Localization.Loc(en: "Copy to clipboard", ja: "クリップボードにコピー", de: "In Zwischenablage kopieren", fr: "Copier dans le presse-papiers", es: "Copiar al portapapeles",
            pt: "Copiar p/ área de transf.", it: "Copia negli appunti", ru: "Копировать в буфер обмена", zhHans: "复制到剪贴板", zhHant: "複製到剪貼簿", ko: "클립보드로 복사");

        toolTip.SetToolTip(numericBoxMaxSteps, Localization.Loc(
            en: "Largest number of divisions of the precession cone (rounded up to a multiple of 4).\r\nThe intensities with 1/4 and 1/2 of this number are shown for comparison.",
            ja: "歳差の円錐の分割数の最大値です (4 の倍数に切り上げ)。\r\nこの 1/4 と 1/2 の分割数での強度を並べて比べます。",
            de: "Größte Anzahl der Unterteilungen des Präzessionskegels (auf ein Vielfaches von 4 aufgerundet).\r\nZum Vergleich werden die Intensitäten mit 1/4 und 1/2 dieser Anzahl angezeigt.",
            fr: "Nombre maximal de divisions du cône de précession (arrondi au multiple de 4 supérieur).\r\nLes intensités obtenues avec 1/4 et 1/2 de ce nombre sont affichées pour comparaison.",
            es: "Número máximo de divisiones del cono de precesión (redondeado al múltiplo de 4 superior).\r\nSe muestran para comparar las intensidades con 1/4 y 1/2 de este número.",
            pt: "Número máximo de divisões do cone de precessão (arredondado para o múltiplo de 4 superior).\r\nAs intensidades com 1/4 e 1/2 desse número são mostradas para comparação.",
            it: "Numero massimo di divisioni del cono di precessione (arrotondato al multiplo di 4 superiore).\r\nPer confronto sono mostrate le intensità con 1/4 e 1/2 di questo numero.",
            ru: "Наибольшее число делений конуса прецессии (округляется вверх до кратного 4).\r\nДля сравнения показаны интенсивности при 1/4 и 1/2 этого числа.",
            zhHans: "进动圆锥的最大分割数（向上取为 4 的倍数）。\r\n并列显示该数的 1/4 和 1/2 时的强度以供比较。",
            zhHant: "進動圓錐的最大分割數（向上取為 4 的倍數）。\r\n並列顯示該數的 1/4 與 1/2 時的強度以供比較。",
            ko: "세차 원뿔의 최대 분할 수입니다(4의 배수로 올림).\r\n이 수의 1/4과 1/2일 때의 강도를 나란히 비교합니다."));
        toolTip.SetToolTip(buttonCompute, Localization.Loc(
            en: "Calculates with the current crystal, orientation, precession angle, thickness,\r\nand number of diffracted waves of the diffraction simulator.",
            ja: "回折シミュレータの今の結晶・方位・歳差角・試料厚さ・回折波の数で計算します。",
            de: "Berechnet mit Kristall, Orientierung, Präzessionswinkel, Dicke und\r\nAnzahl der gebeugten Wellen des Beugungssimulators.",
            fr: "Calcule avec le cristal, l'orientation, l'angle de précession, l'épaisseur et\r\nle nombre d'ondes diffractées actuels du simulateur de diffraction.",
            es: "Calcula con el cristal, la orientación, el ángulo de precesión, el espesor y\r\nel número de ondas difractadas actuales del simulador de difracción.",
            pt: "Calcula com o cristal, a orientação, o ângulo de precessão, a espessura e\r\no número de ondas difratadas atuais do simulador de difração.",
            it: "Calcola con cristallo, orientazione, angolo di precessione, spessore e\r\nnumero di onde diffratte attuali del simulatore di diffrazione.",
            ru: "Расчёт с текущими кристаллом, ориентацией, углом прецессии, толщиной\r\nи числом дифрагированных волн симулятора дифракции.",
            zhHans: "使用衍射模拟器当前的晶体、取向、进动角、厚度和衍射波数进行计算。",
            zhHant: "以繞射模擬器目前的晶體、方位、進動角、厚度與繞射波數進行計算。",
            ko: "회절 시뮬레이터의 현재 결정, 방위, 세차 각, 두께, 회절파 수로 계산합니다."));
        toolTip.SetToolTip(labelTotal, Localization.Loc(
            en: "Sum of the absolute intensity differences from the maximum number of divisions,\r\ndivided by the total intensity (without the transmitted beam 000).",
            ja: "最大の分割数との強度の差の絶対値の合計を、強度の合計で割った値です (透過波 000 を除く)。",
            de: "Summe der absoluten Intensitätsunterschiede zur größten Anzahl der Unterteilungen,\r\ngeteilt durch die Gesamtintensität (ohne den durchgehenden Strahl 000).",
            fr: "Somme des écarts absolus d'intensité par rapport au nombre maximal de divisions,\r\ndivisée par l'intensité totale (sans le faisceau transmis 000).",
            es: "Suma de las diferencias absolutas de intensidad respecto al número máximo de divisiones,\r\ndividida por la intensidad total (sin el haz transmitido 000).",
            pt: "Soma das diferenças absolutas de intensidade em relação ao número máximo de divisões,\r\ndividida pela intensidade total (sem o feixe transmitido 000).",
            it: "Somma delle differenze assolute di intensità rispetto al numero massimo di divisioni,\r\ndivisa per l'intensità totale (senza il fascio trasmesso 000).",
            ru: "Сумма абсолютных отличий интенсивностей от расчёта с наибольшим числом делений,\r\nделённая на полную интенсивность (без прошедшего пучка 000).",
            zhHans: "与最大分割数的强度之差的绝对值总和除以总强度（不含透射束 000）。",
            zhHant: "與最大分割數的強度之差的絕對值總和除以總強度（不含透射束 000）。",
            ko: "최대 분할 수와의 강도 차이 절댓값의 합을 전체 강도로 나눈 값입니다(투과파 000 제외)."));
        dataGridView.CsvExporting += (_, e) => e.Comments.AddRange(conditions);
    }

    private void FormPrecessionStepComparison_VisibleChanged(object sender, EventArgs e)
    {
        if (!Visible || FormDiffractionSimulator is not { } sim || !buttonCompute.Enabled || tableKey is { } key && ReferenceEquals(key.Item1, sim.formMain.Crystal) && key == CurrentKey(sim)) return;
        // 開き直したときに条件が違えば、前の表を消す
        dataGridView.Rows.Clear();
        labelTotal.Text = toolStripStatusLabel.Text = "";
        buttonSaveCsv.Enabled = buttonCopy.Enabled = false;
        tableKey = null;
        numericBoxMaxSteps.Value = BetheMethod.RecommendedPrecessionSteps(sim.PrecessionAngle / 1000, sim.Thickness);
    }

    private void FormPrecessionStepComparison_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (e.CloseReason != CloseReason.UserClosing) return;
        e.Cancel = true;
        Visible = false;
    }

    private async void buttonCompute_Click(object sender, EventArgs e) => await ComputeAsync();

    /// <summary>270102Cl 追加: i の列の表示を、主画面の 4 指数の設定と、表の結晶に合わせる</summary>
    internal void UpdatePlaneIndices() => columnI.Visible = tableKey is { } key && FormDiffractionSimulator.formMain.UseMillerBravais && key.Item1.MillerBravaisCapable;

    /// <summary>いまの条件で計算して表に出す</summary>
    internal async Task ComputeAsync()
    {
        var sim = FormDiffractionSimulator;
        if (sim.formMain.Crystal is not { } crystal || !buttonCompute.Enabled) return;
        var steps = (numericBoxMaxSteps.ValueInteger + 3) / 4 * 4;
        numericBoxMaxSteps.Value = steps;
        var (beams, energy, rotation, thickness, angle) = (sim.NumberOfDiffractedWaves, sim.Energy, new Matrix3D(crystal.RotationMatrix), sim.Thickness, sim.PrecessionAngle);
        var waves = Localization.Loc(en: "Diffracted waves", ja: "回折波の数", de: "Gebeugte Wellen", fr: "Ondes diffractées", es: "Ondas difractadas", pt: "Ondas difratadas", it: "Onde diffratte",
            ru: "Дифраг. волны", zhHans: "衍射波数", zhHant: "繞射波數", ko: "회절파 수");
        var main = sim.formMain;
        var summary = $"{crystal.Name?.Trim()}, Φ {main.Phi * 180 / Math.PI:f1}°, Θ {main.Theta * 180 / Math.PI:f1}°, Ψ {main.Psi * 180 / Math.PI:f1}°, {energy:g6} kV, {angle:g4} mrad, {thickness:g5} nm, {waves} {beams}";
        var inv = System.Globalization.CultureInfo.InvariantCulture;
        conditions =
        [
            $"crystal: {crystal.Name?.Trim()} / {crystal.Symmetry.SpaceGroupHMStr}",
            string.Create(inv, $"accelerating_voltage_kV: {energy}"), string.Create(inv, $"thickness_nm: {thickness}"), string.Create(inv, $"precession_angle_mrad: {angle}"),
            string.Create(inv, $"number_of_diffracted_waves: {beams}"), string.Create(inv, $"precession_steps: {steps / 4} {steps / 2} {steps}"),
            string.Create(inv, $"rotation_matrix (E11 E12 E13 E21 ... E33): {rotation.E11} {rotation.E12} {rotation.E13} {rotation.E21} {rotation.E22} {rotation.E23} {rotation.E31} {rotation.E32} {rotation.E33}"),
            $"models: elastic ion model {BetheMethod.ElasticIonModel}, anisotropic absorption {BetheMethod.AnisotropicAbsorption}", // 270102Cl 追加: 反射の表と同じく、計算したときの模型も残す
        ];
        tableKey = CurrentKey(sim);
        var bethe = crystal.Bethe.CreateDetached(); // 結晶と設定の写し (計算の間に画面で変えても混ざらない)
        //columnI.Visible = sim.formMain.MillerBravaisActive; // 270102Cl 変更前
        UpdatePlaneIndices(); // 270102Cl 変更
        dataGridView.Rows.Clear();
        labelTotal.Text = "";
        toolStripStatusLabel.Text = summary;
        buttonCompute.Enabled = buttonSaveCsv.Enabled = buttonCopy.Enabled = false;
        UseWaitCursor = true;
        var sw = Stopwatch.StartNew();
        try
        {
            var rows = await Task.Run(() => bethe.ComparePrecessionSteps(beams, energy, rotation, thickness, angle / 1000, steps));
            if (IsDisposed) return;
            (columnIntensityQuarter.HeaderText, columnIntensityHalf.HeaderText, columnIntensityFull.HeaderText) = ($"I ({steps / 4})", $"I ({steps / 2})", $"I ({steps})");
            (columnDifferenceQuarter.HeaderText, columnDifferenceHalf.HeaderText) = ($"ΔI ({steps / 4}) %", $"ΔI ({steps / 2}) %");
            dataGridView.Rows.AddRange([.. rows.Select(r =>
            {
                var row = new DataGridViewRow();
                row.CreateCells(dataGridView, r.Index.H, r.Index.K, -r.Index.H - r.Index.K, r.Index.L, r.Quarter, r.Half, r.Full,
                    r.Full > 0 ? (r.Quarter / r.Full - 1) * 100 : null, r.Full > 0 ? (r.Half / r.Full - 1) * 100 : null);
                return row;
            })]);
            dataGridView.ClearSelection();
            var total = rows.Sum(r => r.Full);
            var (quarter, half) = (rows.Sum(r => Math.Abs(r.Quarter - r.Full)) / total * 100, rows.Sum(r => Math.Abs(r.Half - r.Full)) / total * 100);
            if (total > 0) // 回折強度がすべて 0 なら比べられない
            labelTotal.Text = Localization.Loc(en: "Total difference", ja: "全体の差", de: "Gesamtabweichung", fr: "Écart total", es: "Diferencia total", pt: "Diferença total", it: "Differenza totale",
                ru: "Общее отличие", zhHans: "总体差异", zhHant: "整體差異", ko: "전체 차이") + $":  {steps / 4} → {quarter:0.00} %,  {steps / 2} → {half:0.00} %";
            if (total > 0) conditions = [.. conditions, string.Create(inv, $"total_difference_percent: {quarter} {half}")];
            toolStripStatusLabel.Text = $"{summary}  ({StatusBarHelper.FormatElapsed(sw.Elapsed)})";
            buttonSaveCsv.Enabled = buttonCopy.Enabled = rows.Length > 0;
        }
        catch (Exception ex) when (ex is NumericFailureException or OutOfMemoryException or AggregateException) { if (!IsDisposed) toolStripStatusLabel.Text = ex.Message; } // 固有値計算の失敗・メモリの不足。表は空のまま
        finally
        {
            if (!IsDisposed) { buttonCompute.Enabled = true; UseWaitCursor = false; }
        }
    }

    /// <summary>--capture 用。回折シミュレータの今の条件で計算した表を出す。呼び出し元は GuiCapture に限定する</summary>
    internal void PrepareCaptureForGuiAudit()
    {
        var task = ComputeAsync();
        while (!task.IsCompleted) { Application.DoEvents(); System.Threading.Thread.Sleep(10); }
    }

    private void buttonSaveCsv_Click(object sender, EventArgs e) => dataGridView.SaveCsvWithDialog();

    private void buttonCopy_Click(object sender, EventArgs e) => Clipboard.SetDataObject(dataGridView.ToTabSeparatedText());
}
