// 260807Cl 新規作成: ALCHEMI シミュレータ (A4′、設計 §5.5)。FormDiffractionSimulator の子フォーム。
//
// 外殻の先例 = FormDiffractionSimulatorCBED (Owner=this・メニュー起動・専用計算経路)、
// 中身の先例 = FormDiffractionSimulatorDynamicCompression (自前の出力領域 + GraphControl)。
// ⚠CBED は「操作パネルだけで結果は親キャンバス」なので中身の先例ではない (設計 §5.5 の補足)。
//
// backend は Crystallography 側で完結している。ここがやるのは
//   ①パラメータ収集 → AlchemiRequest ②Task.Run で RunAlchemi ③AlchemiResult を曲線として描く
// の 3 つだけで、物理は一切持たない。
//
// 実曲線 (AlchemiCheck curve の β-AlCo) を見て決めたレイアウト:
//   ・**厚みセレクタを曲線の直下に置く** — サイト信号は厚みで符号すら変わる (20nm で相関 +0.74、
//     50nm で −0.65)。奥に隠すと「サイト判別できない」と誤解される
//   ・Bragg 位置の縦線を既定 ON、x 軸は mrad と θ_B の切替
//   ・曲線の下にコントラストと相関の要約を出す (どのサイトが効いているか一目で分かる)
//   ・基底診断 (beams / expanded-basis / F(s) 要求 s / fit 適格性 = v1 は常に未評価) を常時表示 //260820Cl 用語更新
#region using
using Crystallography;
using Crystallography.Controls;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
#endregion

namespace ReciPro;

public partial class FormALCHEMI : FormBase
{
    #region フィールド・プロパティ

    public FormDiffractionSimulator FormDiffractionSimulator;

    private Crystal Crystal => FormDiffractionSimulator.formMain.Crystal;
    private double Voltage => FormDiffractionSimulator.waveLengthControl.Energy;

    /// <summary>直近の run の結果 (null = 未実行)。表示切替はこれを描き直すだけ</summary>
    private AlchemiResult result;
    private CancellationTokenSource cts;
    /// <summary>チャネル一覧の照会結果 (表示順 = checkedListBoxChannels の項目順)</summary>
    private IonizationChannelInfo[] channelInfos = [];
    /// <summary>run 時の反射列と θ_B [rad]。実行後にユーザーが入力を触っても表示がずれないよう結果と一緒に固定する</summary>
    private (int H, int K, int L) resultRow;
    private double resultThetaB = double.NaN;
    /// <summary>261105Cl 追加 (監査 D10): run 時の結晶 (名前 / 空間群)・格子定数の行と、走査の原点の方位 (親の結晶の RotationMatrix の写し)。
    /// CSV のヘッダは以前は出力した時点の結晶を書いていた (run の後に結晶を替えると、別の結晶の名前・格子定数が付いた) うえ、方位を書いていなかった</summary>
    private (string Crystal, string Cell) resultHeader;
    private Matrix3D resultRotation;
    /// <summary>261105Cl 追加 (作者決定 D ALCHEMI): run 時の結晶 (参照)。結晶か加速電圧 (result.IncidentEnergyKeV) が今と違えば <see cref="RefreshLists"/> で曲線を消す</summary>
    private Crystal resultCrystal;
    private readonly System.Diagnostics.Stopwatch sw = new();

    /// <summary>曲線の色 (サイト × チャネルの順に巡回)。GraphControl の凡例色と一致する</summary>
    private static readonly Color[] SeriesColors =
    [
        Color.FromArgb(30, 90, 200), Color.FromArgb(210, 50, 40), Color.FromArgb(220, 140, 20),
        Color.FromArgb(40, 150, 70), Color.FromArgb(140, 60, 180), Color.FromArgb(0, 150, 170),
        Color.FromArgb(180, 100, 40), Color.FromArgb(120, 120, 120),
    ];

    #endregion

    #region コンストラクタ・表示切替・クローズ

    public FormALCHEMI()
    {
        InitializeComponent();
        //260820Cl 追加 (/simplify2): 再描画タイマーは、下のコンボ初期化 (display_Changed → ScheduleRedraw → Start) より前に Tick を配線する
        //(未配線のまま tick が配送されると Enabled が立ったまま固着し、以後 ScheduleRedraw が何もしなくなる)。
        //components に載せて Dispose 経路に入れる (FormDiffractionSimulator.timerKikuchiDebounce と同じ規律)
        timerRedraw.Tick += (s, e) => { timerRedraw.Stop(); DrawCurves(); };
        components.Add(timerRedraw);
        //HelpPage = "7-diffraction-simulator"; //260807Cl 旧 (専用ページが無かったので親の概要ページ)
        //260809Cl: 専用ページ 7.4 を新設したので差し替え。⚠slug は実ページ名と一字一句一致必須 (ずれると F1 が 404)
        HelpPage = "7-diffraction-simulator/4-alchemi-simulation";

        //260807Cl: ARM64 には MKL/native Eigen の事情があるので CBED と同じ規律で選択肢を絞る
        comboBoxSolver.Items.AddRange([
            Localization.Loc(en: "Native", ja: "ネイティブ", de: "Nativ", fr: "Natif", es: "Nativo", pt: "Nativo",
                it: "Nativo", ru: "Нативный", zhHans: "本机", zhHant: "原生", ko: "네이티브"),
            Localization.Loc(en: "Managed", ja: "マネージド", de: "Verwaltet", fr: "Managé", es: "Gestionado", pt: "Gerido",
                it: "Gestito", ru: "Управляемый", zhHans: "托管", zhHant: "託管", ko: "관리형")]);
        comboBoxSolver.SelectedIndex = BetheMethod.EigenEnabled ? 0 : 1;
        comboBoxSolver.Enabled = BetheMethod.EigenEnabled;

        //§9-10 作者決定 (260807Cl): 既定は参照方位集合の加重平均 (v1 では走査全体の平均)。
        //per-maximum は**表示専用**なので、物理量そのものの raw と並べて明示的に選ばせる
        comboBoxNormalization.Items.AddRange([
            Localization.Loc(en: "Scan mean (ICP)", ja: "走査平均 (ICP)", de: "Scan-Mittel (ICP)", fr: "Moyenne du balayage (ICP)",
                es: "Media del barrido (ICP)", pt: "Média da varredura (ICP)", it: "Media della scansione (ICP)",
                ru: "Среднее по скану (ICP)", zhHans: "扫描平均 (ICP)", zhHant: "掃描平均 (ICP)", ko: "스캔 평균 (ICP)"),
            Localization.Loc(en: "Maximum = 1", ja: "最大値 = 1", de: "Maximum = 1", fr: "Maximum = 1", es: "Máximo = 1",
                pt: "Máximo = 1", it: "Massimo = 1", ru: "Максимум = 1", zhHans: "最大值 = 1", zhHant: "最大值 = 1", ko: "최댓값 = 1"),
            Localization.Loc(en: "Raw (per electron)", ja: "規格化なし (1 電子あたり)", de: "Roh (pro Elektron)",
                fr: "Brut (par électron)", es: "Bruto (por electrón)", pt: "Bruto (por elétron)", it: "Grezzo (per elettrone)",
                ru: "Сырое (на электрон)", zhHans: "原始值 (每电子)", zhHant: "原始值 (每電子)", ko: "원시값 (전자당)")]);
        comboBoxNormalization.SelectedIndex = 0;

        comboBoxXAxis.Items.AddRange(["mrad", "θ_B"]);
        comboBoxXAxis.SelectedIndex = 0;

        //260809Cl 追加: 角度広がり (設計 §3.6)。離散カーネル CSV は公開後なので v1 は 2 択
        comboBoxAngularSpread.Items.AddRange([
            Localization.Loc(en: "None", ja: "なし", de: "Keine", fr: "Aucun", es: "Ninguno", pt: "Nenhum",
                it: "Nessuno", ru: "Нет", zhHans: "无", zhHant: "無", ko: "없음"),
            "Gaussian"]);
        comboBoxAngularSpread.SelectedIndex = 0;
        comboBoxAngularSpread.SelectedIndexChanged += (s, e) =>
        {
            numericBoxSpreadFwhm.Enabled = comboBoxAngularSpread.SelectedIndex == 1;
            ScheduleRedraw(); //260820Cl 変更 (/simplify): 旧 DrawCurves()
        };
        //numericBoxSpreadFwhm.ValueChanged += (s, e) => { if (numericBoxSpreadFwhm.Enabled) DrawCurves(); }; //260820Cl 変更 (/simplify)
        numericBoxSpreadFwhm.ValueChanged += (s, e) => { if (numericBoxSpreadFwhm.Enabled) ScheduleRedraw(); };
        //timerRedraw.Tick += (s, e) => { timerRedraw.Stop(); DrawCurves(); }; //260820Cl 追加 (/simplify) → /simplify2 で InitializeComponent 直後へ移動

        ApplyLocalization();

        //値の変更で θ_B 表示を更新 (レイアウトではないのでコード側で配線する)
        //260820Cl 変更: 反射指数は IndexControl (統合 ValueChanged) に置き換えた
        //foreach (var nb in new[] { numericBoxAxisH, numericBoxAxisK, numericBoxAxisL, numericBoxRange, numericBoxPoints })
        //    nb.ValueChanged += (s, e) => UpdateScanLabel();
        indexControlRow.ValueChanged += (s, e) => UpdateScanLabel();
        foreach (var nb in new[] { numericBoxRange, numericBoxPoints })
            nb.ValueChanged += (s, e) => UpdateScanLabel();
        VisibleChanged += (s, e) => { if (Visible) RefreshLists(); };
        // 261105Cl 追加 (監査 D22): 励起できない・収録範囲外のチャネル (理由つきで並ぶ) はチェックできないようにする。
        //   ツールチップは「選択できません」と書いているのにチェックでき、計算では黙って外していた (BuildRequest の Status 判定)
        checkedListBoxChannels.ItemCheck += (s, e) =>
        {
            if (e.NewValue == CheckState.Checked && e.Index < channelInfos.Length && channelInfos[e.Index].Status != IonizationAvailability.Available)
                e.NewValue = CheckState.Unchecked;
        };
    }

    /// <summary>表示文字列を 11 言語へ差し替える (Designer は英語のまま = VS で開いても壊れない)。</summary>
    private void ApplyLocalization()
    {
        Text = Localization.Loc(en: "ALCHEMI simulator", ja: "ALCHEMI シミュレータ", de: "ALCHEMI-Simulator",
            fr: "Simulateur ALCHEMI", es: "Simulador ALCHEMI", pt: "Simulador ALCHEMI", it: "Simulatore ALCHEMI",
            ru: "Симулятор ALCHEMI", zhHans: "ALCHEMI 模拟器", zhHant: "ALCHEMI 模擬器", ko: "ALCHEMI 시뮬레이터");
        groupBoxScan.Text = Localization.Loc(en: "Rocking scan", ja: "ロッキング走査", de: "Rocking-Scan", fr: "Balayage d'inclinaison",
            es: "Barrido de inclinación", pt: "Varredura de inclinação", it: "Scansione di rocking", ru: "Качательное сканирование",
            zhHans: "摇摆扫描", zhHant: "搖擺掃描", ko: "로킹 스캔");
        //260820Cl 変更 (作者指示): 入力は系統反射列 g の反射指数 (hkl) — 方向指数 [uvw] ではない — なので、
        //IndexControl の "(h k l)" ヘッダと組で「反射列 g = (h k l)」と読めるようにした。
        //旧: numericBoxAxisH.HeaderText = Localization.Loc(en: "Row  (", ja: "反射列  (", de: "Reihe  (", fr: "Rangée  (", es: "Fila  (",
        //    pt: "Fila  (", it: "Fila  (", ru: "Ряд  (", zhHans: "反射列  (", zhHant: "反射列  (", ko: "반사열  (");
        labelRow.Text = Localization.Loc(en: "Row  g =", ja: "反射列  g =", de: "Reihe  g =", fr: "Rangée  g =", es: "Fila  g =",
            pt: "Fila  g =", it: "Fila  g =", ru: "Ряд  g =", zhHans: "反射列  g =", zhHant: "反射列  g =", ko: "반사열  g =");
        numericBoxRange.HeaderText = Localization.Loc(en: "Range  ±", ja: "範囲  ±", de: "Bereich  ±", fr: "Plage  ±", es: "Rango  ±",
            pt: "Faixa  ±", it: "Intervallo  ±", ru: "Диапазон  ±", zhHans: "范围  ±", zhHant: "範圍  ±", ko: "범위  ±");
        numericBoxPoints.HeaderText = Localization.Loc(en: "Points", ja: "点数", de: "Punkte", fr: "Points", es: "Puntos",
            pt: "Pontos", it: "Punti", ru: "Точки", zhHans: "点数", zhHant: "點數", ko: "점 수");
        // 261105Cl 変更前 (2 行):
        //groupBoxThickness.Text = Localization.Loc(en: "Thickness", ja: "厚み", de: "Dicke", fr: "Épaisseur", es: "Espesor",
        //pt: "Espessura", it: "Spessore", ru: "Толщина", zhHans: "厚度", zhHant: "厚度", ko: "두께");
        groupBoxThickness.Text = Localization.Loc(en: "Thickness", ja: "試料厚さ", de: "Dicke", fr: "Épaisseur", es: "Espesor",
            pt: "Espessura", it: "Spessore", ru: "Толщина", zhHans: "厚度", zhHant: "厚度", ko: "두께"); // 261105Cl 変更 (作者決定 K1-A3: 試料厚さ)
        numericBoxThicknessStart.HeaderText = Localization.Loc(en: "from", ja: "開始", de: "von", fr: "de", es: "desde",
            pt: "de", it: "da", ru: "от", zhHans: "从", zhHant: "從", ko: "부터");
        numericBoxThicknessEnd.HeaderText = Localization.Loc(en: "to", ja: "終了", de: "bis", fr: "à", es: "hasta",
            pt: "até", it: "a", ru: "до", zhHans: "到", zhHant: "到", ko: "까지");
        numericBoxThicknessStep.HeaderText = Localization.Loc(en: "step", ja: "刻み", de: "Schritt", fr: "pas", es: "paso",
            pt: "passo", it: "passo", ru: "шаг", zhHans: "步长", zhHant: "步長", ko: "간격");
        groupBoxCalculation.Text = Localization.Loc(en: "Calculation", ja: "計算条件", de: "Berechnung", fr: "Calcul",
            es: "Cálculo", pt: "Cálculo", it: "Calcolo", ru: "Расчёт", zhHans: "计算", zhHant: "計算", ko: "계산");
        // 261105Cl 変更前 (2 行):
        //numericBoxMaxNumOfBloch.HeaderText = Localization.Loc(en: "Max. beams", ja: "最大波数", de: "Max. Strahlen", fr: "Faisceaux max.",
        //es: "Haces máx.", pt: "Feixes máx.", it: "Fasci max.", ru: "Макс. пучков", zhHans: "最大波数", zhHant: "最大波數", ko: "최대 빔 수");
        // 261106Cl 変更前 (2 行):
        //numericBoxMaxNumOfBloch.HeaderText = Localization.Loc(en: "Max. diffr. waves", ja: "回折波の最大数", de: "Max. Strahlen", fr: "Faisceaux max.",
        //    es: "Haces máx.", pt: "Feixes máx.", it: "Fasci max.", ru: "Макс. пучков", zhHans: "最大衍射波数", zhHant: "最大繞射波數", ko: "최대 빔 수"); // 261105Cl 変更 (作者決定 K1-A1: 「最大波数」は wavenumber と読める。en は欄 (166 px 固定) に収まる略記。zh も同じ理由で)
        // 261106Cl 変更 (作者決定 K1-A1 を残りの 7 言語へ: 「ビーム」でなく「回折波」)。欄は 166 px 固定で、見出しが約 107 px を超えると数値欄が
        //   "1600" より狭くなる。de・ru は「Max. gebeugte Wellen」「Макс. дифр. волн」が入らないので CBED の欄と同じ「Gebeugte Wellen」「Дифр. волны」
        //   (上限であることはツールチップ)
        numericBoxMaxNumOfBloch.HeaderText = Localization.Loc(en: "Max. diffr. waves", ja: "回折波の最大数", de: "Gebeugte Wellen", fr: "Ondes diffr. max.",
            es: "Ondas difr. máx.", pt: "Ondas difr. máx.", it: "Onde diffr. max.", ru: "Дифр. волны", zhHans: "最大衍射波数", zhHant: "最大繞射波數", ko: "최대 회절파 수"); // 261106Cl
        labelSolver.Text = Localization.Loc(en: "Solver", ja: "ソルバ", de: "Löser", fr: "Solveur", es: "Solucionador",
            pt: "Solucionador", it: "Risolutore", ru: "Решатель", zhHans: "求解器", zhHant: "求解器", ko: "솔버");
        labelAngularSpread.Text = Localization.Loc(en: "Angular spread", ja: "角度広がり", de: "Winkelverbreiterung",
            fr: "Étalement angulaire", es: "Dispersión angular", pt: "Espalhamento angular", it: "Allargamento angolare",
            ru: "Угловое размытие", zhHans: "角展宽", zhHant: "角展寬", ko: "각도 퍼짐");
        checkBoxDechannelling.Text = Localization.Loc(en: "Include the dechannelled component",
            ja: "非チャネリング成分を含める", de: "Dechannelling-Anteil einbeziehen", fr: "Inclure la composante déchenalisée",
            es: "Incluir la componente descanalizada", pt: "Incluir a componente descanalizada",
            it: "Includi la componente decanalizzata", ru: "Учитывать неканалированную составляющую",
            zhHans: "包含非沟道成分", zhHant: "包含非通道成分", ko: "비채널링 성분 포함");
        groupBoxChannels.Text = Localization.Loc(en: "Ionization channels", ja: "イオン化チャネル", de: "Ionisationskanäle",
            fr: "Canaux d'ionisation", es: "Canales de ionización", pt: "Canais de ionização", it: "Canali di ionizzazione",
            ru: "Каналы ионизации", zhHans: "电离通道", zhHant: "游離通道", ko: "이온화 채널");
        groupBoxSites.Text = Localization.Loc(en: "Site hypotheses", ja: "占有サイトの候補", de: "Platzhypothesen", fr: "Hypothèses de site",
            es: "Hipótesis de sitio", pt: "Hipóteses de sítio", it: "Ipotesi di sito", ru: "Гипотезы о позициях",
            zhHans: "位点假设", zhHant: "位點假設", ko: "자리 가설");
        buttonSimulate.Text = Localization.Loc(en: "Simulate", ja: "計算", de: "Simulieren", fr: "Simuler", es: "Simular",
            pt: "Simular", it: "Simula", ru: "Рассчитать", zhHans: "计算", zhHant: "計算", ko: "계산");
        buttonStop.Text = Localization.Loc(en: "Stop", ja: "中止", de: "Stopp", fr: "Arrêter", es: "Detener",
            pt: "Parar", it: "Ferma", ru: "Стоп", zhHans: "停止", zhHant: "停止", ko: "중지");
        tabPageCurve.Text = Localization.Loc(en: "Curve", ja: "曲線", de: "Kurve", fr: "Courbe", es: "Curva",
            pt: "Curva", it: "Curva", ru: "Кривая", zhHans: "曲线", zhHant: "曲線", ko: "곡선");
        //labelThickness.Text = groupBoxThickness.Text; //260820Cl 変更
        numericBoxThickness.HeaderText = groupBoxThickness.Text;
        labelNormalization.Text = Localization.Loc(en: "Normalization", ja: "規格化", de: "Normierung", fr: "Normalisation",
            es: "Normalización", pt: "Normalização", it: "Normalizzazione", ru: "Нормировка", zhHans: "归一化",
            zhHant: "歸一化", ko: "정규화");
        labelXAxis.Text = Localization.Loc(en: "X axis", ja: "X 軸", de: "X-Achse", fr: "Axe X", es: "Eje X",
            pt: "Eixo X", it: "Asse X", ru: "Ось X", zhHans: "X 轴", zhHant: "X 軸", ko: "X 축");
        checkBoxShowBragg.Text = Localization.Loc(en: "Bragg conditions", ja: "Bragg 条件", de: "Bragg-Bedingungen",
            fr: "Conditions de Bragg", es: "Condiciones de Bragg", pt: "Condições de Bragg", it: "Condizioni di Bragg",
            ru: "Условия Брэгга", zhHans: "Bragg 条件", zhHant: "Bragg 條件", ko: "Bragg 조건");
        buttonExport.Text = Localization.Loc(en: "Export CSV", ja: "CSV 出力", de: "CSV exportieren", fr: "Exporter en CSV",
            es: "Exportar CSV", pt: "Exportar CSV", it: "Esporta CSV", ru: "Экспорт CSV", zhHans: "导出 CSV",
            zhHant: "匯出 CSV", ko: "CSV 내보내기");

        //ツールチップ (監査方針: 新規コントロールには必ず付ける)
        //260820Cl 変更: numericBoxAxisH → indexControlRow (+ labelRow)。「方向指数ではない」ことを明記
        //旧: toolTip.SetToolTip(numericBoxAxisH, Localization.Loc(
        //    en: "The systematic row to sweep, as reflection indices. The tilt axis is taken perpendicular to both the beam and this g, so the scan sweeps this row through its Bragg conditions.",
        //    ja: "掃引する系統反射列を反射指数で指定します。傾斜軸はビームとこの g の両方に垂直に取られるので、走査はこの列を Bragg 条件を通して掃きます。"));
        var rowTip = Localization.Loc(
            en: "The systematic row to sweep, given as the reflection indices (h k l) of its reciprocal-lattice vector g = h a* + k b* + l c* - not a direction [u v w]. The tilt axis is taken perpendicular to both the beam and this g, so the scan sweeps this row (g, 2g, 3g, ...) through its Bragg conditions. The zero of the scan is the current orientation set in the diffraction simulator.",
            ja: "掃引する系統反射列を、その逆格子ベクトル g = h a* + k b* + l c* の反射指数 (h k l) で指定します (方向指数 [u v w] ではありません)。傾斜軸はビームとこの g の両方に垂直に取られるので、走査はこの列 (g, 2g, 3g, …) を Bragg 条件を通して掃きます。走査の原点は回折シミュレータで設定中の結晶方位です。");
        toolTip.SetToolTip(indexControlRow, rowTip);
        toolTip.SetToolTip(labelRow, rowTip);
        toolTip.SetToolTip(numericBoxRange, Localization.Loc(
            en: "Half width of the tilt scan, in mrad (0.01 to 60). When the full scan width exceeds 10 mrad, a fixed union basis is no longer guaranteed and the expanded-basis check becomes mandatory; when the full width exceeds 30 mrad, the result is outside the guaranteed range.",
            ja: "傾斜走査の半幅です (mrad、0.01〜60)。走査の全幅が 10 mrad を超えると、全方位に共通の反射集合では精度を保証できなくなり、expanded-basis の検証が必須になります。全幅が 30 mrad を超えると保証の範囲外です。"));
        //260810Cl: dataset v5 で表が s ≤ 16 Å⁻¹ になり、この上限 1600 と対になった。
        //実測の最大要求は 1600 波でも 10.54 Å⁻¹ (加速電圧に依らない) なので収録範囲は使い切れない
        toolTip.SetToolTip(numericBoxMaxNumOfBloch, Localization.Loc(
            //en: "Upper bound on the number of Bloch waves per orientation. The union over the whole scan is larger. The ionization form factor is tabulated to s = 16 A^-1, and this cap of 1600 is its counterpart: even at 1600 beams the basis only reaches about 10.5 A^-1. The diagnostic line below the graph reports how far it actually reached.", // 261105Cl 変更前
            en: "Requested number of diffracted beams per orientation. Ties at the cutoff are included, and the union over the whole scan is larger. The ionization form factor is tabulated to s = 16 Å⁻¹; in a β-AlCo test, requesting 1600 beams gave an upper bound of s of about 10.5 Å⁻¹. The diagnostic line below the graph reports the value for this calculation.", // 261105Cl 変更 (監査 K21): A^-1 → Å⁻¹ (ja と同じ表記)
            //ja: "1 方位あたりのブロッホ波数の上限です。走査全体の union はこれより大きくなります。イオン化形状因子は s = 16 Å⁻¹ まで収録されており、この上限 1600 はその対です (1600 波でも基底が要求する s は約 10.5 Å⁻¹ に留まります)。実際の到達値はグラフ下の診断行に出ます。")); // 261105Cl 変更前
            ja: "各方位で選択する回折波の本数の目安です。境界の同順位の反射も含め、走査全体では各方位の反射を合わせるので、これより多くなります。イオン化形状因子は s = 16 Å⁻¹ まで収録しています。β-AlCo の検証例では、1600 本を指定したときの s の上限は約 10.5 Å⁻¹ でした。この計算での値はグラフ下の診断の欄に表示します。")); // 261105Cl 変更 (作者決定 K1-A1: 「波数」は wavenumber と読める)
        toolTip.SetToolTip(checkBoxDechannelling, Localization.Loc(
            en: "Electrons removed from the coherent Bloch field by thermal-diffuse absorption are re-emitted as randomly directed electrons over the remaining thickness. Omitting this component can exaggerate the normalized site contrast.",
            //ja: "熱散漫吸収でコヒーレントなブロッホ場から失われた電子を、方向がランダム化された電子として残りの厚みぶん走らせます。省くと典型的な厚みでサイトコントラストが数十パーセント薄まります。")); // 261105Cl 変更前
            ja: "熱散漫吸収によってコヒーレントな電子波から失われた電子を、方向がランダムになった電子として、残りの厚さの中を進ませます。この成分を省くと、規格化後のサイトコントラストが過大になる場合があります。")); // 261220Cl 変更 (codex2 a45): 省いたときの変化の向きが逆だった (旧: 数十パーセント薄まります / dilutes the site contrast)
        //toolTip.SetToolTip(checkedListBoxChannels, Localization.Loc(//260925Cl 変更前
        //    en: "Element and shell to ionize. Cross sections are Bote-Salvat and the shape factors are self-generated DHFS tables; channels that cannot be excited or fall outside the tabulated range are listed with the reason and cannot be selected.",
        //    ja: "イオン化する元素と殻です。断面積は Bote-Salvat、形状因子は自前の DHFS テーブルです。励起できない、または収録範囲外のチャネルは理由付きで表示され選択できません。"));
        //toolTip.SetToolTip(checkedListBoxChannels, Localization.Loc(//261004Cl 変更前
        //    en: "Element and shell to ionize. Cross sections are Bote-Salvat and the shape factors are self-generated DHFS tables; channels that cannot be excited or fall outside the tabulated range are listed with the reason and cannot be selected. "
        //        + "The X-ray line series (Kα, Kβ, Lα, Lβ, Mα) follow the shells and count X-ray photons generated instead of vacancies: fluorescence yields, Coster–Kronig and radiative cascades and line branching come from xraylib 4.2.1, and the Auger cascade is not included (Mα about 5 % low). They are unchecked by default.",
        //    ja: "イオン化する元素と殻です。断面積は Bote-Salvat、形状因子は自前の DHFS テーブルです。励起できない、または収録範囲外のチャネルは理由付きで表示され選択できません。"
        //        + "殻の後に並ぶ線の系列 (Kα・Kβ・Lα・Lβ・Mα) は空孔ではなく発生する X 線の光子を数えます。蛍光収率・Coster–Kronig と放射の連鎖・線の分岐比は xraylib 4.2.1 のもので、Auger の連鎖は含みません (Mα は約 5 % 小さめ)。既定ではチェックしません。"));
        toolTip.SetToolTip(checkedListBoxChannels, Localization.Loc(//260925Cl 変更: 線の系列の説明を足した / 261004Cl 変更: 形状因子の出所を Temari と書く
            en: "Element and shell to ionize. Cross sections are Bote-Salvat and the shape factors are DHFS tables generated by Temari; channels that cannot be excited or fall outside the tabulated range are listed with the reason and cannot be selected. "
                + "The X-ray line series (Kα, Kβ, Lα, Lβ, Mα) follow the shells and count X-ray photons generated instead of vacancies: fluorescence yields, Coster–Kronig and radiative cascades and line branching come from xraylib 4.2.1, and the Auger cascade is not included (Mα about 5 % low). They are unchecked by default.",
            ja: "イオン化する元素と殻です。断面積は Bote-Salvat、形状因子は Temari が生成した DHFS テーブルです。励起できない、または収録範囲外のチャネルは理由付きで表示され選択できません。"
                + "殻の後に並ぶ特性 X 線 (Kα・Kβ・Lα・Lβ・Mα) のチャネルは、空孔の数ではなく、発生する X 線の光子数を表します。蛍光収率、Coster–Kronig 遷移と放射遷移によるカスケード、特性 X 線の分岐比には xraylib 4.2.1 の値を使います。Auger 遷移によるカスケードは含みません (Mα は約 5 % 小さめ)。既定ではチェックしません。"));
        toolTip.SetToolTip(checkedListBoxSites, Localization.Loc(
            en: "Atomic sites whose yield is computed separately. In the tracer picture a channel may be paired with any site, so a dopant channel on a host site is a legitimate hypothesis.",
            ja: "収量を別々に計算する原子サイトです。トレーサ近似ではチャネルとサイトの組み合わせは自由なので、ホストサイト上のドーパントチャネルも正当な仮説です。"));
        //260820Cl 追加 (/simplify2): Range と対で並ぶ Points、厚み列 3 個、主要アクション 2 個にチップが無かった
        toolTip.SetToolTip(numericBoxPoints, Localization.Loc(
            en: "Number of orientations sampled across the full scan (3 to 1001). They are spaced evenly from -Range to +Range, so an odd count places one sample exactly at the starting orientation (the spin buttons step by 2 to keep it odd). This sets the angular resolution of the curve, and the run time is proportional to it - unlike Range, which sets how far the scan goes.",
            ja: "走査全体で標本化する方位の個数です (3〜1001)。-Range から +Range まで等間隔に並ぶので、奇数にすると 1 点がちょうど出発方位に来ます (スピンボタンは奇数を保つため 2 刻みです)。曲線の角度分解能を決め、計算時間はこれに比例します。走査の広さを決める Range とは役割が違います。"));
        toolTip.SetToolTip(numericBoxThicknessStart, Localization.Loc(
            en: "First thickness of the series, in nm. from, to and step build the list of thicknesses computed in one run; every site/channel curve is evaluated at all of them and the Thickness box under the graph then picks which one is drawn. Site contrast can reverse sign with thickness, so start thin enough to see that.",
            //ja: "厚み列の最初の値です (nm)。開始・終了・刻みで 1 回の計算で扱う厚みの列を作り、各サイト / チャネル曲線をそのすべてについて求めます。どれをグラフに描くかはグラフ下の厚みボックスで選びます。サイトコントラストは厚みで符号が反転しうるので、それが見える程度に薄い値から始めてください。")); // 261105Cl 変更前
            ja: "厚さ列の最初の値です (nm)。開始・終了・刻みで 1 回の計算で扱う厚さの列を作り、各サイト / チャネル曲線をそのすべてについて求めます。どれをグラフに描くかはグラフ下の厚さボックスで選びます。サイトコントラストは厚さで符号が反転しうるので、それが見える程度に薄い値から始めてください。")); // 261105Cl 変更 (作者決定 K1-A3: 厚み → 厚さ)
        toolTip.SetToolTip(numericBoxThicknessEnd, Localization.Loc(
            en: "Last thickness of the series, in nm. The list runs from the start value up to this one in increments of step, and a value not on the grid is simply not reached. Extending it costs almost nothing in solve time - the Bloch-wave problem is solved once per orientation and only the thickness propagation is repeated - but it does enlarge the CSV export.",
            //ja: "厚み列の最後の値です (nm)。開始からこの値まで刻みぶんずつ進み、刻みに乗らない端数には到達しません。ここを伸ばしても対角化は方位ごとに 1 回で厚み伝播だけを繰り返すため計算時間はほとんど増えませんが、CSV 出力は大きくなります。")); // 261105Cl 変更前
            ja: "厚さ列の最後の値です (nm)。開始からこの値まで刻みぶんずつ進み、刻みに乗らない端数には到達しません。ここを伸ばしても対角化は方位ごとに 1 回で厚さ伝播だけを繰り返すため計算時間はほとんど増えませんが、CSV 出力は大きくなります。")); // 261105Cl 変更 (作者決定 K1-A3: 厚み → 厚さ)
        toolTip.SetToolTip(numericBoxThicknessStep, Localization.Loc(
            en: "Spacing of the thickness series, in nm. It also becomes the spin step of the Thickness box under the graph, so a coarse step makes it impossible to land between two thicknesses. A fine step multiplies the number of curves stored and exported without re-solving the Bloch-wave problem.",
            //ja: "厚み列の間隔です (nm)。この値がそのままグラフ下の厚みボックスのスピン刻みになるので、粗くすると 2 つの厚みの中間を選べません。細かくすると保存・出力される曲線の本数が増えますが、ブロッホ波の対角化はやり直しません。")); // 261105Cl 変更前
            ja: "厚さ列の間隔です (nm)。この値がそのままグラフ下の厚さボックスのスピン刻みになるので、粗くすると 2 つの厚さの中間を選べません。細かくすると保存・出力される曲線の本数が増えますが、ブロッホ波の対角化はやり直しません。")); // 261105Cl 変更 (作者決定 K1-A3: 厚み → 厚さ)
        toolTip.SetToolTip(buttonSimulate, Localization.Loc(
            en: "Run the ALCHEMI simulation with the settings on the left: for every orientation of the rocking scan a Bloch-wave calculation is solved, and the ionization yield of each selected site/channel pair is accumulated over the thickness series. Cost grows with Points x thicknesses x Max. beams^3, so a wide scan with many beams can take minutes; progress is shown in the status bar and Stop cancels it.",
            //ja: "左側の設定で ALCHEMI 計算を実行します。ロッキング走査の各方位についてブロッホ波計算を解き、選択したサイト / チャネルの組ごとにイオン化収量を厚みの列にわたって積算します。計算量は 点数 × 厚み数 × 最大波数³ で増えるので、広い走査と多波条件では数分かかります。進捗はステータスバーに出て、中止は Stop ボタンです。")); // 261105Cl 変更前
            ja: "左側の設定で ALCHEMI 計算を実行します。ロッキング走査の各方位についてブロッホ波計算を解き、選択したサイト / チャネルの組ごとにイオン化収量を厚さの列にわたって積算します。計算量は 点数 × 厚さの数 × 回折波の最大数³ で増えるので、広い走査と多波条件では数分かかります。進捗はステータスバーに出て、中止は Stop ボタンです。")); // 261105Cl 変更 (作者決定 K1-A1/A3)
        toolTip.SetToolTip(buttonStop, Localization.Loc(
            en: "Cancel the running simulation. The button only appears while a run is in progress. Cancellation takes effect at the next orientation, so it is not instantaneous; the graph and the diagnostics keep the result of the previous completed run.",
            ja: "実行中の計算を中止します。このボタンは計算中だけ表示されます。中止は次の方位の区切りで効くので即座ではありません。グラフと診断表示は直前に完了した計算の結果を保持します。"));
        //260820Cl 変更: trackBarThickness → numericBoxThickness
        //旧: toolTip.SetToolTip(trackBarThickness, Localization.Loc(
        //    en: "Thickness shown in the graph. The site contrast changes strongly - and can even reverse sign - between thin and thick specimens, so check several thicknesses before drawing conclusions.",
        //    ja: "グラフに表示する厚みです。サイトコントラストは薄い試料と厚い試料で大きく変わり符号すら反転しうるので、結論を出す前に複数の厚みを確認してください。"));
        toolTip.SetToolTip(numericBoxThickness, Localization.Loc(
            en: "Thickness shown in the graph. The spin buttons step through the computed thicknesses; a typed value snaps to the nearest one. The site contrast changes strongly - and can even reverse sign - between thin and thick specimens, so check several thicknesses before drawing conclusions.",
            //ja: "グラフに表示する厚みです。スピンボタンで計算済みの厚みを順送りし、直接入力した値は最寄りの計算済み厚みに揃えられます。サイトコントラストは薄い試料と厚い試料で大きく変わり符号すら反転しうるので、結論を出す前に複数の厚みを確認してください。")); // 261105Cl 変更前
            ja: "グラフに表示する厚さです。スピンボタンで計算済みの厚さを順送りし、直接入力した値は最寄りの計算済み厚さに揃えられます。サイトコントラストは薄い試料と厚い試料で大きく変わり符号すら反転しうるので、結論を出す前に複数の厚さを確認してください。")); // 261105Cl 変更 (作者決定 K1-A3: 厚み → 厚さ)
        //toolTip.SetToolTip(comboBoxNormalization, Localization.Loc(//260925Cl 変更前
        //    en: "Display normalization only; the stored quantity is always vacancies generated per incident electron. Maximum = 1 is for display and must not be used as an ICP reference.",
        //    ja: "表示上の規格化だけで、保存される量は常に入射電子 1 個あたりの発生空孔数です。最大値 = 1 は表示専用で、ICP の基準には使えません。"));
        toolTip.SetToolTip(comboBoxNormalization, Localization.Loc(//260925Cl 変更: 線の系列は光子
            en: "Display normalization only; the stored quantity is vacancies generated per incident electron for a shell channel and X-ray photons generated per incident electron for a line series. Maximum = 1 is for display and must not be used as an ICP reference.",
            ja: "表示上の規格化だけで、保存される量は殻のチャネルでは入射電子 1 個あたりの発生空孔数、特性 X 線のチャネルでは入射電子 1 個あたりに発生する X 線の光子数です。最大値 = 1 は表示専用で、ICP の基準には使えません。"));
        toolTip.SetToolTip(buttonExport, Localization.Loc(
            en: "Write the raw curves (dynamic, dechannelled and total, per incident electron) for every orientation, thickness, site and channel to a CSV file, together with a header that records the crystal, the voltage, the scan, the basis diagnostic, the angular spread and the data provenance.",
            //ja: "全方位・全厚み・全サイト・全チャネルの生の曲線 (動力学・非チャネリング・合計、入射電子 1 個あたり) を、結晶・電圧・走査・基底診断・角度広がり・データ出所を記録したヘッダとともに CSV に書き出します。")); // 261105Cl 変更前
            ja: "全方位・全厚さ・全サイト・全チャネルの生の曲線 (動力学・非チャネリング・合計、入射電子 1 個あたり) を、結晶・電圧・走査・基底診断・角度広がり・データ出所を記録したヘッダとともに CSV に書き出します。")); // 261105Cl 変更 (作者決定 K1-A3: 厚み → 厚さ)
        //260809Cl 追加
        toolTip.SetToolTip(comboBoxAngularSpread, Localization.Loc(
            en: "Convolution of the rocking curve with the angular spread of the incident beam (convergence semi-angle, drift). It is a post-process on the orientation axis and is applied BEFORE the display normalization. Nothing else about the experiment - thickness distribution, bending, self-absorption, detector response, background - is modelled, so this alone will not reproduce a measurement.",
            //ja: "入射ビームの角度広がり (収束半角・ドリフト) をロッキング曲線に畳み込みます。方位軸上の後処理で、表示の規格化より「前」に適用されます。厚み分布・曲げ・自己吸収・検出器応答・背景は一切モデル化していないので、これだけで実測を再現できるわけではありません。")); // 261105Cl 変更前
            ja: "入射ビームの角度広がり (収束半角・ドリフト) をロッキング曲線に畳み込みます。方位軸上の後処理で、表示の規格化より「前」に適用されます。厚さの分布・曲げ・自己吸収・検出器応答・背景は一切モデル化していないので、これだけで実測を再現できるわけではありません。")); // 261105Cl 変更 (作者決定 K1-A3)
        toolTip.SetToolTip(numericBoxSpreadFwhm, Localization.Loc(
            en: "Full width at half maximum of the Gaussian, in mrad. Ends of the scan are handled by renormalizing the kernel. Fitting this width together with thickness and occupancy makes them correlated, so use a measured value or a narrow prior.",
            //ja: "ガウシアンの半値全幅 (mrad) です。走査の端はカーネルを再規格化して扱います。この幅を厚みや占有率と一緒にフィットすると互いに相関するので、実測値か狭い事前範囲を使ってください。")); // 261105Cl 変更前
            ja: "ガウシアンの半値全幅 (mrad) です。走査の端はカーネルを再規格化して扱います。この幅を厚さや占有率と一緒にフィットすると互いに相関するので、実測値か狭い事前範囲を使ってください。")); // 261105Cl 変更 (作者決定 K1-A3: 厚み → 厚さ)
        //260820Cl 追加
        toolTip.SetToolTip(textBoxDiagnostics, Localization.Loc(
            en: "Diagnostics of the last run, one item per line: basis size and expanded-basis convergence, fit eligibility, the Experimental notice, any warnings, and the contrast (max−min)/mean of every site/channel curve with its correlation to the first one. Scroll for the rest; the text can be selected and copied.",
            ja: "直前の計算の診断を 1 項目 1 行で示します: 基底数と expanded-basis 収束、占有率の定量解析への適用可否、Experimental の注記、警告、各サイト/チャネル曲線のコントラスト (max−min)/mean と先頭曲線との相関。続きはスクロールで、文字列は選択してコピーできます。"));
    }

    private void FormALCHEMI_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (e.CloseReason == CloseReason.UserClosing)
        {
            e.Cancel = true;
            cts?.Cancel();
            Visible = false;
        }
    }

    #endregion

    #region チャネル・サイト一覧の更新

    /// <summary>261105Cl 追加 (監査 #19): チャネル・サイトの一覧を作ったときの結晶と加速電圧 (kV)。<see cref="BuildRequest"/> で今の値と比べる</summary>
    private Crystal listsCrystal = null;
    private double listsVoltage = double.NaN;

    /// <summary>結晶や加速電圧が変わったときにチャネル候補とサイト候補を作り直す。
    /// 収録範囲 (K は Z=6-50 等) は Crystallography 側の照会に任せ、GUI にハードコードしない (設計 §5.9-3)。
    /// 261105Cl 変更 (監査 #19): 以前は再表示 (VisibleChanged) でしか呼ばれず、窓を開いたまま結晶・電圧を変えると古い一覧のまま計算していた
    /// (サイトの番号を新しい結晶の Atoms に当てるので、サイトが減ると例外、そうでなければ黙って別のサイト。チャネルも古い結晶の元素)。
    /// 親 (FormDiffractionSimulator) の SetCrystal・波長の変更から呼ぶので internal にした</summary>
    //private void RefreshLists() // 261105Cl 変更前
    internal void RefreshLists()
    {
        if (FormDiffractionSimulator == null || Crystal?.Atoms == null) return;
        (listsCrystal, listsVoltage) = (Crystal, Voltage); // 261105Cl 追加 (監査 #19)

        //var checkedChannels = checkedListBoxChannels.CheckedItems.Cast<string>().ToHashSet();//260925Cl 変更前
        //260925Cl 変更 (codex2 の指摘): チェックの保持を表示文字列ではなく (Z, 殻) で行う。表示文字列には U = E0/edge が入るので、
        //電圧を変えると一致しなくなり、選んだチャネル (線の系列を含む) が外れていた。一覧の行と channelInfos は同じ順に作っている
        var checkedChannels = Enumerable.Range(0, Math.Min(checkedListBoxChannels.Items.Count, channelInfos.Length))
            .Where(checkedListBoxChannels.GetItemChecked).Select(i => channelInfos[i].Channel).ToHashSet();
        checkedListBoxChannels.Items.Clear();
        //channelInfos = IonizationDataProvider.EnumerateChannels(Crystal, Voltage);//260925Cl 変更前
        channelInfos = IonizationDataProvider.EnumerateChannels(Crystal, Voltage, includeLineSeries: true);//260925Cl 変更: 線の系列も一覧に並べる
        foreach (var info in channelInfos)
        {
            var text = info.ToListItemText();
            //checkedListBoxChannels.Items.Add(text,//260925Cl 変更前
            //    info.Status == IonizationAvailability.Available && (checkedChannels.Count == 0 || checkedChannels.Contains(text)));
            //260925Cl 変更: 最初に一覧を作るとき、線の系列は既定でチェックしない (チャネルが増える = 計算時間が増えるため)
            checkedListBoxChannels.Items.Add(text, info.Status == IonizationAvailability.Available
                && (checkedChannels.Count == 0 ? !XrayLineSeries.IsLineSeries(info.Channel.Shell) : checkedChannels.Contains(info.Channel)));
        }

        var checkedSites = checkedListBoxSites.CheckedItems.Cast<string>().ToHashSet();
        checkedListBoxSites.Items.Clear();
        foreach (var atoms in Crystal.Atoms)
        {
            var text = $"{atoms.Label}   {AtomStatic.AtomicName(atoms.AtomicNumber)}   "
                + $"({atoms.X:f4}, {atoms.Y:f4}, {atoms.Z:f4})   ×{atoms.Atom.Length}   Occ {atoms.Occ:f3}";
            checkedListBoxSites.Items.Add(text, checkedSites.Count == 0 || checkedSites.Contains(text));
        }
        UpdateScanLabel();
        ClearResultIfStale(); // 261105Cl 追加 (作者決定 D ALCHEMI): 親の結晶・波長の変更と再表示はここを通る
    }

    /// <summary>261105Cl 追加 (作者決定 D ALCHEMI): 表示中の曲線を計算したときの結晶・加速電圧が今のものと違えば、曲線・診断・厚みの選択を消す。
    /// 以前は結晶や電圧を替えても前の曲線が残り、今の条件の結果と見分けがつかなかった (CSV のヘッダは計算時の条件を書く)。
    /// 結晶は参照で比べる (主窓で格子定数などを編集して適用すると別の Crystal になる)</summary>
    private void ClearResultIfStale()
    {
        if (result == null || (ReferenceEquals(resultCrystal, Crystal) && result.IncidentEnergyKeV == Voltage)) return;
        result = null;
        headerResult = null; headerLines = null; tiltCache = null; lastDiagnosticsText = null; runError = null;
        resultThetaB = double.NaN;
        resultCrystal = null;
        graphControl.VerticalLines = [];
        graphControl.ClearProfile();
        textBoxDiagnostics.Text = "";
        numericBoxThickness.Enabled = false;
        toolStripStatusLabel.Text = Localization.Loc(
            en: "The crystal or the accelerating voltage has changed, so the previous curves were cleared.",
            ja: "結晶または加速電圧が変わったので、前の曲線を消しました。",
            de: "Kristall oder Beschleunigungsspannung wurde geändert; die bisherigen Kurven wurden gelöscht.",
            fr: "Le cristal ou la tension d'accélération a changé ; les courbes précédentes ont été effacées.",
            es: "El cristal o el voltaje de aceleración ha cambiado; se han borrado las curvas anteriores.",
            pt: "O cristal ou a tensão de aceleração mudou; as curvas anteriores foram apagadas.",
            it: "Il cristallo o la tensione di accelerazione è cambiato; le curve precedenti sono state cancellate.",
            ru: "Кристалл или ускоряющее напряжение изменились, поэтому прежние кривые удалены.",
            zhHans: "晶体或加速电压已更改，已清除之前的曲线。",
            zhHant: "晶體或加速電壓已變更，已清除先前的曲線。",
            ko: "결정 또는 가속 전압이 바뀌어 이전 곡선을 지웠습니다.");
    }

    /// <summary>選んだ反射列の θ_B と走査刻みを表示する (実行前に「何 θ_B ぶん振るのか」が分かるように)。</summary>
    private void UpdateScanLabel()
    {
        if (FormDiffractionSimulator == null || Crystal == null) { labelThetaB.Text = "-"; return; }
        if (FormDiffractionSimulator.waveLengthControl.WaveSource != WaveSource.Electron) { labelThetaB.Text = NotElectronNotice(); return; } // 261105Cl 追加 (監査 D9): X 線・中性子のエネルギーで θ_B を出さない
        //var (h, k, l) = (numericBoxAxisH.ValueInteger, numericBoxAxisK.ValueInteger, numericBoxAxisL.ValueInteger); //260820Cl 変更
        var (h, k, l) = indexControlRow.Values;
        var range = numericBoxRange.Value * 1e-3;
        var step = 2 * range / Math.Max(1, numericBoxPoints.ValueInteger - 1);
        var kvac = UniversalConstants.Convert.EnergyToElectronWaveNumber(Voltage);
        var g = Crystal.RotationMatrix * (Crystal.MatrixInverseTransposed * (h, k, l));
        if (g.Length < 1e-9)
        {
            labelThetaB.Text = Localization.Loc(en: "Specify a non-zero reflection row.", ja: "0 でない反射列を指定してください。",
                de: "Geben Sie eine Reihe ungleich null an.", fr: "Indiquez une rangée non nulle.",
                es: "Indique una fila no nula.", pt: "Indique uma fila não nula.", it: "Indicare una fila non nulla.",
                ru: "Укажите ненулевой ряд.", zhHans: "请指定非零反射列。", zhHant: "請指定非零反射列。", ko: "0 이 아닌 반사열을 지정하세요.");
            return;
        }
        var thetaB = g.Length / (2 * kvac);
        labelThetaB.Text = $"θ_B({h} {k} {l}) = {thetaB * 1e3:f3} mrad   →   ±{range / thetaB:f2} θ_B,   "
            + $"{Localization.Loc(en: "step", ja: "刻み", de: "Schritt", fr: "pas", es: "paso", pt: "passo", it: "passo", ru: "шаг", zhHans: "步长", zhHant: "步長", ko: "간격")} {step * 1e3:f3} mrad";
    }

    #endregion

    #region 実行

    /// <summary>260809Cl 追加: GUI の入力から run 1 回ぶんの要求を組む (null = チャネル/サイト未選択、または軸が縮退)。
    /// <see cref="buttonSimulate_Click"/> と <see cref="PrepareCaptureForGuiAudit"/> で共用するため切り出した。
    /// 旧: この処理は buttonSimulate_Click に inline だった。</summary>
    //private AlchemiRequest BuildRequest(out (int H, int K, int L) row, out double thetaB) // 261105Cl 変更前
    /// <param name="header">261105Cl 追加 (監査 D10): CSV のヘッダに書く、この run の結晶 (名前 / 空間群) と格子定数の行</param>
    private AlchemiRequest BuildRequest(out (int H, int K, int L) row, out double thetaB, out (string Crystal, string Cell) header)
    {
        //row = (numericBoxAxisH.ValueInteger, numericBoxAxisK.ValueInteger, numericBoxAxisL.ValueInteger); //260820Cl 変更
        row = indexControlRow.Values;
        thetaB = double.NaN;
        header = default; // 261105Cl 追加

        // 261105Cl 追加 (監査 D9): ALCHEMI は電子線専用。X 線・中性子のときは Energy (光子・中性子のエネルギー) を電子の加速電圧として計算し、CSV にも書いていた
        if (FormDiffractionSimulator.waveLengthControl.WaveSource != WaveSource.Electron)
        {
            toolStripStatusLabel.Text = NotElectronNotice();
            return null;
        }

        // 261105Cl 追加 (監査 #19): 一覧が今の結晶・電圧のものでなければ (親が隠れていて通知が来なかったときなど) 先に作り直す。
        //   チェックはチャネルが (Z, 殻)、サイトが表示文字列で引き継がれ、新しい結晶に無いサイトのチェックは外れる (→ 下の「選んでください」で止まる)
        if (!ReferenceEquals(listsCrystal, Crystal) || listsVoltage != Voltage)
            RefreshLists();

        var channels = Enumerable.Range(0, checkedListBoxChannels.Items.Count)
            .Where(checkedListBoxChannels.GetItemChecked)
            .Select(i => channelInfos[i])
            .Where(c => c.Status == IonizationAvailability.Available)
            .Select(c => c.Channel).ToArray();
        var siteIndices = Enumerable.Range(0, checkedListBoxSites.Items.Count).Where(checkedListBoxSites.GetItemChecked).ToArray();
        if (channels.Length == 0 || siteIndices.Length == 0)
        {
            toolStripStatusLabel.Text = Localization.Loc(
                en: "Select at least one ionization channel and one site.", ja: "イオン化チャネルとサイトを 1 つ以上選んでください。",
                de: "Wählen Sie mindestens einen Ionisationskanal und einen Platz.", fr: "Sélectionnez au moins un canal d'ionisation et un site.",
                es: "Seleccione al menos un canal de ionización y un sitio.", pt: "Selecione ao menos um canal de ionização e um sítio.",
                it: "Selezionare almeno un canale di ionizzazione e un sito.", ru: "Выберите хотя бы один канал ионизации и одну позицию.",
                zhHans: "请至少选择一个电离通道和一个位点。", zhHant: "請至少選擇一個游離通道與一個位點。", ko: "이온화 채널과 자리를 각각 하나 이상 선택하세요.");
            return null;
        }

        var (h, k, l) = row;
        var rotation = new Matrix3D(Crystal.RotationMatrix);
        var beam = new Vector3DBase(0, 0, -1);
        //掃く反射列 g に対し、傾斜軸は「ビームと g の両方に垂直」= その軸まわりに振ると s_g が動く
        var g = rotation * (Crystal.MatrixInverseTransposed * (h, k, l));
        var axis = Vector3DBase.VectorProduct(beam, g);
        //if (axis.Length < 1e-9) { UpdateScanLabel(); return null; } // 261105Cl 変更前: 何も表示せずに止まっていた
        if (axis.Length < 1e-9) // 261105Cl 変更 (監査 D22): g がビームと平行 (傾斜軸が作れない) なら理由を出す
        {
            UpdateScanLabel();
            toolStripStatusLabel.Text = Localization.Loc(
                en: "The row g is parallel to the beam, so the scan cannot tilt it through its Bragg conditions. Choose a row that is not along the beam.",
                ja: "反射列 g がビームと平行なので、走査で Bragg 条件を通して振れません。ビーム方向でない反射列を選んでください。",
                de: "Die Reihe g ist parallel zum Strahl und kann daher nicht durch ihre Bragg-Bedingungen gekippt werden. Wählen Sie eine Reihe, die nicht entlang des Strahls liegt.",
                fr: "La rangée g est parallèle au faisceau ; le balayage ne peut donc pas la faire passer par ses conditions de Bragg. Choisissez une rangée qui n'est pas le long du faisceau.",
                es: "La fila g es paralela al haz, por lo que el barrido no puede inclinarla a través de sus condiciones de Bragg. Elija una fila que no esté a lo largo del haz.",
                pt: "A fila g é paralela ao feixe, portanto a varredura não pode incliná-la através de suas condições de Bragg. Escolha uma fila que não esteja ao longo do feixe.",
                it: "La fila g è parallela al fascio, quindi la scansione non può inclinarla attraverso le sue condizioni di Bragg. Scegliere una fila non lungo il fascio.",
                ru: "Ряд g параллелен пучку, поэтому сканирование не может провести его через условия Брэгга. Выберите ряд, не направленный вдоль пучка.",
                zhHans: "反射列 g 与电子束平行，扫描无法使其通过布拉格条件。请选择不沿电子束方向的反射列。",
                zhHant: "反射列 g 與電子束平行，掃描無法使其通過布拉格條件。請選擇不沿電子束方向的反射列。",
                ko: "반사열 g 가 빔과 평행하므로 스캔으로 Bragg 조건을 통과시킬 수 없습니다. 빔 방향이 아닌 반사열을 선택하세요.");
            return null;
        }
        thetaB = g.Length / (2 * UniversalConstants.Convert.EnergyToElectronWaveNumber(Voltage));

        var range = numericBoxRange.Value * 1e-3;
        var scan = AlchemiScan.Rocking1D(beam, axis, -range, range, numericBoxPoints.ValueInteger);
        var thicknesses = new List<double>();
        for (var t = numericBoxThicknessStart.Value; t <= numericBoxThicknessEnd.Value + 1e-9; t += numericBoxThicknessStep.Value)
            thicknesses.Add(t);
        var sites = siteIndices.Select(i => new AlchemiSiteBasis(Crystal.Atoms[i].Label, [i])).ToArray();

        // 261105Cl 追加 (監査 D10): 旧 buttonExport_Click の "crystal"・"cell_nm" の行と同じ書式 (InvariantCulture) で、run の時点の値を控える
        header = ($"{Crystal.Name} / {Crystal.Symmetry.SpaceGroupHMStr}",
            string.Create(CultureInfo.InvariantCulture, $"a {Crystal.A:f6} b {Crystal.B:f6} c {Crystal.C:f6} "
                + $"alpha {Crystal.Alpha * 180 / Math.PI:f4} beta {Crystal.Beta * 180 / Math.PI:f4} gamma {Crystal.Gamma * 180 / Math.PI:f4} deg"));

        return new AlchemiRequest(Voltage, rotation, scan, [.. thicknesses], sites, channels)
        {
            MaxNumOfBloch = numericBoxMaxNumOfBloch.ValueInteger,
            IncludeDechannelledComponent = checkBoxDechannelling.Checked,
            UseNativeSolver = comboBoxSolver.SelectedIndex == 0,
        };
    }

    private async void buttonSimulate_Click(object sender, EventArgs e)
    {
        if (cts != null) return;

        //var request = BuildRequest(out var row, out var thetaB); // 261105Cl 変更前
        var request = BuildRequest(out var row, out var thetaB, out var header); // 261105Cl 変更 (監査 D10)
        if (request == null) return;
        // 261225Cl 追加: 原子が重なって占有率の和が 1 を超える結晶は、続けるかを尋ねる
        if (!OverfilledSites.Confirm(Crystal, (text, caption) => MessageBox.Show(this, text, caption, MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK) || cts != null) return;

        cts = new CancellationTokenSource();
        buttonStop.Visible = true;
        buttonSimulate.Enabled = false;
        toolStripProgressBar.Value = 0;
        sw.Restart();
        var progress = new Progress<AlchemiProgress>(ReportProgress);
        var runCrystal = Crystal; // 261105Cl 追加 (作者決定 D ALCHEMI): 計算する結晶 (計算中に主窓で替えられても、結果はこの結晶のもの)
        var bethe = Crystal.Bethe;
        try
        {
            // result = await Task.Run(() => bethe.RunAlchemi(request, ((IProgress<AlchemiProgress>)progress).Report, cts.Token), cts.Token); // 261118Cl 変更前
            // 261118Cl 変更 (codex2 第 3・4 回の単位 4): 入力 (要求・結晶・全体の設定) は Task.Run に渡す前に UI のスレッドで確定し、専用の BetheMethod で計算する
            var run = bethe.PrepareAlchemi(request);
            result = await Task.Run(() => run.Run(((IProgress<AlchemiProgress>)progress).Report, cts.Token), cts.Token);
            sw.Stop();
            resultRow = row;
            resultThetaB = thetaB;
            (resultHeader, resultRotation) = (header, request.BaseRotation); // 261105Cl 追加 (監査 D10)
            resultCrystal = runCrystal; // 261105Cl 追加 (作者決定 D ALCHEMI)
            runError = null; //260820Cl 追加 (/simplify2)
            toolStripStatusLabel.Text = $"{sw.ElapsedMilliseconds / 1000.0:f2} s";
            SetupThicknessSelector();
            DrawCurves();
            ClearResultIfStale(); // 261105Cl 追加 (作者決定 D ALCHEMI): 計算中に結晶・電圧を替えていたら、描いた曲線はもう今の条件のものではないので消す
        }
        catch (OperationCanceledException)
        {
            toolStripStatusLabel.Text = Localization.Loc(en: "Interrupted.", ja: "中断しました。", de: "Abgebrochen.",
                fr: "Interrompu.", es: "Interrumpido.", pt: "Interrompido.", it: "Interrotto.", ru: "Прервано.",
                zhHans: "已中断。", zhHant: "已中斷。", ko: "중단되었습니다.");
        }
        catch (Exception ex)
        {
            //backend は「収録範囲外を黙って外挿しない」ので拒否が起こり得る。理由をそのまま見せる
            toolStripStatusLabel.Text = ex.Message;
            //labelStats.Text = ex.Message; //260820Cl 変更
            textBoxDiagnostics.Text = ex.Message;
            runError = ex.Message; headerResult = null; lastDiagnosticsText = null; //260820Cl 追加 (/simplify2): 次の再描画で見出し先頭に残す
        }
        finally
        {
            cts.Dispose();
            cts = null;
            buttonStop.Visible = false;
            buttonSimulate.Enabled = true;
            toolStripProgressBar.Value = toolStripProgressBar.Maximum;
        }
    }

    private void buttonStop_Click(object sender, EventArgs e) => cts?.Cancel();

    /// <summary>260809Cl 追加: <c>--capture</c> 用に「曲線が出た状態」を作る。
    /// 空のフォームではマニュアルの説明図にならない (Pages 編集方針 §5) が、自動キャプチャは Show した直後に撮るので、
    /// ここで代表計算まで済ませる。撮影ループは BackgroundWorker/await の完了を待てないため、
    /// <see cref="BetheMethod.RunAlchemi"/> を **UI スレッドで同期に**呼ぶ (進捗・キャンセルは不要)。
    /// 入力値は既定のまま = マニュアルの表に載せている既定値と図が一致する。</summary>
    public void PrepareCaptureForGuiAudit()
    {
        RefreshLists(); //VisibleChanged 経由の初期化に頼らない (撮影順で Visible が前後するため)
        //var request = BuildRequest(out var row, out var thetaB); // 261105Cl 変更前
        var request = BuildRequest(out var row, out var thetaB, out var header); // 261105Cl 変更 (監査 D10)
        if (request == null) return;

        sw.Restart();
        result = Crystal.Bethe.RunAlchemi(request);
        sw.Stop();
        resultRow = row;
        resultThetaB = thetaB;
        (resultHeader, resultRotation) = (header, request.BaseRotation); // 261105Cl 追加 (監査 D10)
        resultCrystal = Crystal; // 261105Cl 追加 (作者決定 D ALCHEMI)
        runError = null; //260820Cl 追加 (/simplify2)
        toolStripStatusLabel.Text = $"{sw.ElapsedMilliseconds / 1000.0:f2} s";
        toolStripProgressBar.Value = toolStripProgressBar.Maximum;
        SetupThicknessSelector();
        DrawCurves();
    }

    private void ReportProgress(AlchemiProgress p)
    {
        //ステージ名は backend が持たない (表示都合の文字列は GUI 側の責務)
        var stage = p.Stage switch
        {
            AlchemiStage.ResolvingIonizationData => Localization.Loc(en: "Resolving ionization data", ja: "イオン化データを取得中",
                de: "Ionisationsdaten werden aufgelöst", fr: "Résolution des données d'ionisation", es: "Resolviendo datos de ionización",
                pt: "Resolvendo dados de ionização", it: "Risoluzione dei dati di ionizzazione", ru: "Разрешение данных ионизации",
                zhHans: "正在解析电离数据", zhHant: "正在解析游離資料", ko: "이온화 데이터 해결 중"),
            AlchemiStage.BuildingUnionBasis => Localization.Loc(en: "Building the union basis", ja: "全方位に共通の反射集合を作成中",
                de: "Vereinigungsbasis wird aufgebaut", fr: "Construction de la base union", es: "Construyendo la base unión",
                pt: "Construindo a base união", it: "Costruzione della base unione", ru: "Построение объединённого базиса",
                zhHans: "正在构建并集基组", zhHant: "正在建構聯集基組", ko: "합집합 기저 구성 중"),
            AlchemiStage.BuildingMuMatrices => Localization.Loc(en: "Building the ionization matrices", ja: "イオン化行列を構築中",
                de: "Ionisationsmatrizen werden aufgebaut", fr: "Construction des matrices d'ionisation", es: "Construyendo las matrices de ionización",
                pt: "Construindo as matrizes de ionização", it: "Costruzione delle matrici di ionizzazione", ru: "Построение матриц ионизации",
                zhHans: "正在构建电离矩阵", zhHant: "正在建構游離矩陣", ko: "이온화 행렬 구성 중"),
            AlchemiStage.SolvingOrientations => Localization.Loc(en: "Solving orientations", ja: "各方位の収量を計算中",
                de: "Orientierungen werden gelöst", fr: "Résolution des orientations", es: "Resolviendo orientaciones",
                pt: "Resolvendo orientações", it: "Risoluzione delle orientazioni", ru: "Расчёт ориентаций",
                zhHans: "正在计算取向", zhHant: "正在計算取向", ko: "방위 계산 중"),
            _ => Localization.Loc(en: "Checking the expanded basis", ja: "拡張基底を検証中",
                de: "Erweiterte Basis wird geprüft", fr: "Vérification de la base élargie", es: "Verificando la base ampliada",
                pt: "Verificando a base ampliada", it: "Verifica della base ampliata", ru: "Проверка расширенного базиса",
                zhHans: "正在检验扩展基组", zhHant: "正在檢驗擴展基組", ko: "확장 기저 검증 중"),
        };
        toolStripProgressBar.Value = Math.Clamp((int)(p.Fraction * 100), 0, 100);
        toolStripStatusLabel.Text = $"{stage}  {p.Fraction:p0}   ({sw.ElapsedMilliseconds / 1000.0:f1} s)";
    }

    #endregion

    #region 描画

    /// <summary>260820Cl 追加: 表示中の厚みの index (計算済み厚みへの添字)。モデルはこの値で、numericBoxThickness は入力口。
    /// /simplify 指摘で「DrawCurves が毎回 NumericBox から逆算して書き戻す」構造をやめ、スナップは ValueChanged の 1 か所に寄せた。</summary>
    private int thicknessIndex;

    /// <summary>260820Cl 追加: <see cref="SetupThicknessSelector"/> / スナップの書き戻しで ValueChanged が再入するのを止める
    /// (隣接フォームと同じ名前。旧名 thicknessSelectorBusy)。</summary>
    private bool skipEvent;

    /// <summary>260820Cl 追加 (/simplify): 再描画の合流。スピンボタンの自動リピート (50 ms) や連続した表示切替を 1 本のタイマーに
    /// 集め、Interval に 1 回しか <see cref="DrawCurves"/> を走らせない (角度広がり ON の畳み込みは O(N²))。
    /// 起動中は再始動しないので、最後の変更のあと Interval 以内に必ず 1 回描く。計算完了時と撮影時は直接 DrawCurves を呼ぶ。</summary>
    private readonly System.Windows.Forms.Timer timerRedraw = new() { Interval = 60 };
    private void ScheduleRedraw() { if (!timerRedraw.Enabled) timerRedraw.Start(); } //260820Cl 追加

    private void SetupThicknessSelector()
    {
        //260820Cl 変更 (作者指示): TrackBar (index) → NumericBox (nm)。範囲は計算済み厚みの両端、スピン刻みは厚みの刻み
        //旧: trackBarThickness.Maximum = Math.Max(0, result.ThicknessesNm.Length - 1);
        //    trackBarThickness.Value = trackBarThickness.Maximum;
        var ts = result.ThicknessesNm;
        if (ts.Length == 0) return; //backend の Validate が弾くので到達しないが、skipEvent を立てたまま例外で抜けないよう先に見る (/simplify2)
        thicknessIndex = ts.Length - 1;
        skipEvent = true;
        try
        {
            //260820Cl 変更: NumericBox.SetRange (同日追加) で両端を一括設定。旧は setter の「Minimum < Maximum」黙殺を避けるため
            //Maximum を +∞ に解放してから個別に入れていた:
            //numericBoxThickness.Maximum = double.PositiveInfinity;
            //numericBoxThickness.Minimum = ts.Length > 1 ? ts[0] : double.NegativeInfinity;
            //if (ts.Length > 1) numericBoxThickness.Maximum = ts[^1];
            //厚みが 1 点だけなら選ぶものがないので範囲を外して無効化する (/simplify: 偽の ±0.5 nm 範囲は作らない)
            if (ts.Length > 1) numericBoxThickness.SetRange(ts[0], ts[^1]);
            else numericBoxThickness.SetRange(double.NegativeInfinity, double.PositiveInfinity);
            var step = ts.Length > 1 ? ts[1] - ts[0] : 1;
            numericBoxThickness.UpDown_Increment = step;
            //表示桁は刻みに合わせる (/simplify2): 刻み 0.15 nm で "10.2" と丸めて見せると CSV の 10.1500 と食い違う
            numericBoxThickness.DecimalPlaces = step > 0 ? Math.Clamp(-(int)Math.Floor(Math.Log10(step)), 1, 4) : 1;
            numericBoxThickness.Enabled = ts.Length > 1;
            numericBoxThickness.Value = ts[^1];
        }
        finally { skipEvent = false; }
    }

    //private void trackBarThickness_Scroll(object sender, EventArgs e) => DrawCurves(); //260820Cl 変更
    /// <summary>260820Cl 追加: 入力値を最寄りの計算済み厚みへ揃え (スナップ)、index が変わったときだけ再描画を予約する。</summary>
    private void numericBoxThickness_ValueChanged(object sender, EventArgs e)
    {
        if (skipEvent || result == null) return;
        var ts = result.ThicknessesNm;
        var v = numericBoxThickness.Value;
        var t = Enumerable.Range(0, ts.Length).MinBy(i => Math.Abs(ts[i] - v));
        skipEvent = true;
        numericBoxThickness.Value = ts[t]; //グリッド上なら同値代入 = NumericBox は無反応
        skipEvent = false;
        if (t == thicknessIndex) return;
        thicknessIndex = t;
        ScheduleRedraw();
    }
    //private void display_Changed(object sender, EventArgs e) => DrawCurves(); //260820Cl 変更 (/simplify)
    private void display_Changed(object sender, EventArgs e) => ScheduleRedraw();

    /// <summary>260820Cl 追加 (/simplify): run に対して不変な診断行 (basis / fit 適格性 / Experimental / 告知 / Warnings) は
    /// result が替わったときだけ組み立てる。NonFiniteNotice は結果テンソル 3 本の全走査なので再描画ごとに回さない。</summary>
    private AlchemiResult headerResult;
    private string[] headerLines; //260820Cl 追加
    private double[] tiltCache; //260820Cl 追加 (/simplify2): 走査の傾斜角 [rad]。run 不変なので headerLines と同じ契機で作る
    private string[] BuildDiagnosticsHeader() //260820Cl 追加
    {
        var b = result.Basis;
        //260809Cl 変更: 「fit 適格 / 不適格」の 2 値表示をやめ、AlchemiBasisDiagnostic.Eligibility (常に未評価) を出す。
        //旧: b.AcceptedForFit ? "fit 適格" : "⚠ fit 不適格"。偽陽性 (指示書 §2-8 ⑦) がある状態で「適格」と
        //保証表示するのは誤りの方向が悪い、という作者決定。生の診断値 (expanded-basis) は先頭行に出したままにする
        var lines = new List<string>
        {
            $"basis {b.BeamCount} ({b.CenterOnlyBeamCount} + {b.AddedByUnion})   "
                + $"s ≤ {b.MaxShapeArgumentAngstromInv:f2} Å⁻¹   expanded-basis {b.ExpandedBasisMaxRelDiff:e1}",
            FitEligibilityText(b.Eligibility),
        };
        //各 Notice は素の文 ("" = 該当なし) を返し、⚠ はここで一律に付ける (/simplify: 装飾を 1 層に)
        lines.AddRange(new[] { ExperimentalNotice(), LowVoltageNotice(), TruncationNotice(), NonFiniteNotice() }
            .Concat(b.Warnings).Where(n => n.Length > 0).Select(n => "⚠ " + n));
        if (runError != null) //260820Cl 追加 (/simplify2)
            lines.Insert(0, "⚠ " + Localization.Loc(
                en: "the last run failed - the curves and the lines below are from the previous successful run: ",
                ja: "直前の計算は失敗しました。曲線と以下の行は前回成功した計算のものです: ") + runError);
        return [.. lines];
    }

    private void DrawCurves()
    {
        if (result == null) return;
        var s = result.Shape;
        //int t = Math.Clamp(trackBarThickness.Value, 0, s.ThicknessCount - 1); //260820Cl 変更
        //labelThicknessValue.Text = $"{result.ThicknessesNm[t]:f1} nm";
        //int t = Math.Clamp(SelectedThicknessIndex(), 0, s.ThicknessCount - 1); //260820Cl 変更 (/simplify): index は常に範囲内
        int t = thicknessIndex;

        var thetaB = resultThetaB;
        var inThetaB = comboBoxXAxis.SelectedIndex == 1 && !double.IsNaN(thetaB);
        //double XOf(int o) => inThetaB ? result.Orientations[o].TiltRad / thetaB : result.Orientations[o].TiltRad * 1e3; //260820Cl 変更 (/simplify)
        //260820Cl 変更 (/simplify): 傾斜角と x 座標は全曲線で共通なので 1 回だけ作る (旧は曲線ごとに配列生成・変換していた)
        //double[] tilt = [.. result.Orientations.Select(o => o.TiltRad)]; //260820Cl 変更 (/simplify2): run 不変なのでキャッシュ、collection expression の 2 段確保もやめる
        //double[] xs = [.. tilt.Select(r => inThetaB ? r / thetaB : r * 1e3)];
        if (!ReferenceEquals(headerResult, result))
        {
            //run 不変のもの (診断見出し・傾斜角配列) は result が替わったときだけ作る
            headerLines = BuildDiagnosticsHeader();
            tiltCache = new double[s.OrientationCount];
            for (int o = 0; o < tiltCache.Length; o++) tiltCache[o] = result.Orientations[o].TiltRad;
            headerResult = result;
        }
        var tilt = tiltCache;
        var xs = new double[tilt.Length];
        var xScale = inThetaB ? 1 / thetaB : 1e3;
        for (int o = 0; o < xs.Length; o++) xs[o] = tilt[o] * xScale;

        var profiles = new List<Profile>();
        var stats = new StringBuilder();
        double[] first = null;
        int color = 0;
        for (int si = 0; si < s.SiteCount; si++)
            for (int c = 0; c < s.ChannelCount; c++)
            {
                //260809Cl: 処理順は「畳み込み → 規格化」に固定 (作者決定)。逆にすると ICP の基準が畳み込み前の
                //走査平均のままになって意味が変わる
                var y = Normalize(Spread(result.Curve(result.Total, t, si, c), tilt));
                var p = new Profile { Color = SeriesColors[color++ % SeriesColors.Length], LineWidth = 2f,
                    text = $"{result.Sites[si].Label} / {result.ChannelData[c].Target.ShortLabel}" };
                p.Pt.Capacity = s.OrientationCount; //260820Cl 追加 (/simplify2): 1001 点 × 15 曲線の倍々再確保を避ける
                for (int o = 0; o < s.OrientationCount; o++)
                    p.Pt.Add(new PointD(xs[o], y[o])); //260820Cl 変更 (/simplify): 旧 XOf(o)
                profiles.Add(p);
                first ??= y;
                // var contrast = y.Max() - y.Min(); // 261111Cl 変更前 (SimdLinq)
                var (yMin, yMax) = y.MinMaxIgnoreNaN(); // 261111Cl 変更: NaN を除いた最小・最大 (作者判断。強度プロファイル)
                var contrast = yMax - yMin; // 261111Cl 変更
                var mean = y.Average();
                stats.Append($"{p.text}: {(mean > 0 ? contrast / mean : 0):p1}");
                if (!ReferenceEquals(y, first)) stats.Append($" (r = {Correlation(first, y):f2})");
                stats.Append("    ");
            }

        //Bragg 位置 = 掃いた反射列の整数倍 (θ = n·θ_B)。実曲線でいちばん効いた表示要素。
        //260809Cl 修正: VerticalLines の setter は**再描画しない** (呼び出し側が AddProfiles/Draw で一括描画する規約。
        //GraphControl.Annotations と FormBeamInteraction.DrawElectronTransportGraph の注記) ので、AddProfiles より**前**に設定する (261230Cl 訂正)。
        //旧: AddProfiles の後に代入していたため縦線が 1 回も描かれていなかった
        graphControl.VerticalLines = checkBoxShowBragg.Checked && !double.IsNaN(thetaB)
            ? [.. BraggPositions(thetaB, inThetaB)] : [];
        graphControl.AddProfiles([.. profiles], showLegend: true);

        //260820Cl 変更 (作者決定): labelStats / labelBasis (AutoSize 1 行ラベル) を廃止し、ReadOnly・Multiline・
        //縦スクロールの textBoxDiagnostics 1 個に統合した。1 行ラベルでは親パネル幅を超えた分が黙ってクリップされ、
        //⑧⑬ で「全 run に出す」と決めた Experimental タグや条件付き警告が画面外に出ていた (docs のキャプチャで確認)。
        //★並び順も変えた: 保証事項 (basis 診断 → fit 適格性 → Experimental → 条件付き警告) を先頭に 1 項目 1 行で置き、
        //スクロールしなくても見えるようにする。項目数がサイト×チャネルで増えるコントラスト統計は末尾 (折り返しで流す)。
        //旧:
        //labelStats.Text = Localization.Loc(en: "Contrast (max−min)/mean", ja: "コントラスト (max−min)/mean",
        //    de: "Kontrast (max−min)/Mittel", fr: "Contraste (max−min)/moyenne", es: "Contraste (max−min)/media",
        //    pt: "Contraste (max−min)/média", it: "Contrasto (max−min)/media", ru: "Контраст (max−min)/среднее",
        //    zhHans: "对比度 (max−min)/mean", zhHant: "對比度 (max−min)/mean", ko: "대비 (max−min)/평균") + " —  " + stats;
        //labelBasis.Text = $"basis {b.BeamCount} ({b.CenterOnlyBeamCount} + {b.AddedByUnion})   "
        //    + $"F(s) ≤ {b.MaxShapeArgumentAngstromInv:f2} Å⁻¹   expanded-basis {b.ExpandedBasisMaxRelDiff:e1}   "
        //    + FitEligibilityText(b.Eligibility) + ExperimentalNotice() + LowVoltageNotice() + TruncationNotice() + NonFiniteNotice()
        //    + (b.Warnings.Length == 0 ? "" : "   ⚠ " + string.Join(" / ", b.Warnings));
        //260820Cl 変更 (/simplify): run 不変の見出し行はキャッシュ (BuildDiagnosticsHeader)、ここで足すのはコントラスト行だけ。
        //旧は毎回 6 行を組み直し (NonFiniteNotice のテンソル全走査を含む)、Trim で Notice の旧区切りを落とし、ScrollToCaret を呼んでいた
        //(Text 代入で先頭へ戻るので不要)。
        //if (!ReferenceEquals(headerResult, result)) { headerLines = BuildDiagnosticsHeader(); headerResult = result; } //260820Cl (/simplify2) 先頭へ移動
        var contrastLine = Localization.Loc(en: "Contrast (max−min)/mean", ja: "コントラスト (max−min)/mean",
            de: "Kontrast (max−min)/Mittel", fr: "Contraste (max−min)/moyenne", es: "Contraste (max−min)/media",
            pt: "Contraste (max−min)/média", it: "Contrasto (max−min)/media", ru: "Контраст (max−min)/среднее",
            zhHans: "对比度 (max−min)/mean", zhHant: "對比度 (max−min)/mean", ko: "대비 (max−min)/평균") + " —  " + stats.ToString().TrimEnd();
        //textBoxDiagnostics.Text = string.Join(Environment.NewLine, [.. headerLines, contrastLine]); //260820Cl 変更 (/simplify2)
        var text = string.Join(Environment.NewLine, [.. headerLines, contrastLine]);
        if (text != lastDiagnosticsText) { textBoxDiagnostics.Text = text; lastDiagnosticsText = text; } //x 軸切替等で文字列が同じなら WM_SETTEXT を飛ばさない
    }

    /// <summary>260820Cl 追加 (/simplify2): 直前に流した診断文字列 (同値なら再代入しない)。エラー表示で上書きしたら null に戻す。</summary>
    private string lastDiagnosticsText;

    /// <summary>260820Cl 追加 (/simplify2): 直前の run が失敗したときのメッセージ。result は前回成功分のまま残るので、
    /// 次の再描画で見出しの先頭に差し込み、失敗した run を成功と誤読させない。成功した run で null に戻す。</summary>
    private string runError;

    /// <summary>260809Cl 追加: fit 適格性の表示文。v1 は常に「未評価」だが、⑦⑤⑥ を直したら
    /// <see cref="AlchemiFitEligibility"/> の 3 値がそのまま出るように書いてある。</summary>
    private static string FitEligibilityText(AlchemiFitEligibility e) => e switch
    {
        AlchemiFitEligibility.Eligible => Localization.Loc(en: "fit-eligible", ja: "fit 適格", de: "fit-tauglich",
            fr: "apte au fit", es: "apto para ajuste", pt: "apto para ajuste", it: "idoneo al fit",
            ru: "пригодно для подгонки", zhHans: "可用于拟合", zhHant: "可用於擬合", ko: "피팅 적격"),
        AlchemiFitEligibility.NotEligible => "⚠ " + Localization.Loc(en: "NOT fit-eligible", ja: "fit 不適格",
            de: "NICHT fit-tauglich", fr: "NON apte au fit", es: "NO apto para ajuste", pt: "NÃO apto para ajuste",
            it: "NON idoneo al fit", ru: "НЕ пригодно для подгонки", zhHans: "不可用于拟合", zhHant: "不可用於擬合",
            ko: "피팅 부적격"),
        _ => "⚠ " + Localization.Loc(
            en: "fit eligibility NOT evaluated (v1 does not certify quantitative occupancy fits)",
            ja: "占有率の定量解析への適用可否は未評価です",
            de: "Fit-Tauglichkeit NICHT bewertet (v1 zertifiziert keine quantitativen Besetzungsfits)",
            fr: "aptitude au fit NON évaluée (la v1 ne certifie pas les ajustements quantitatifs d'occupation)",
            es: "aptitud para ajuste NO evaluada (v1 no certifica ajustes cuantitativos de ocupación)",
            pt: "aptidão para ajuste NÃO avaliada (a v1 não certifica ajustes quantitativos de ocupação)",
            it: "idoneità al fit NON valutata (la v1 non certifica fit quantitativi di occupazione)",
            ru: "пригодность для подгонки НЕ оценивалась (v1 не гарантирует количественную подгонку заселённостей)",
            zhHans: "拟合适用性未评估（v1 不保证定量占有率拟合）",
            zhHant: "擬合適用性未評估（v1 不保證定量占有率擬合）",
            ko: "피팅 적격성 미평가 (v1 은 정량 점유율 피팅을 보증하지 않습니다)"),
    };

    /// <summary>260809Cl 追加 (作者決定): 重元素 L 等をホワイトリストで塞ぐのではなく、
    /// **収録範囲内でも「定量検証済み」ではない**ことを常に示す (指示書 ⑧⑬)。
    /// 定量検証は β-AlCo [001] 250 keV の Al-K / Co-K / Co-L しか済んでいないので、
    /// 「この run は検証済み」と言える場面は事実上ないため、条件分岐せず常に出す。</summary>
    //260809Cl 変更: 「定量検証済み」だけでは**実験と照合済み**と読まれ得る。作者決定で文献 (OAR 1999) との
    //比較を公開後に回したので、**照合相手が独立 multislice コードであること**を文面に出す (指示書 §1-10②)。
    //⚠あわせて**チャネル名を落として短くした** — 当時の診断行は右端で切れていて (docs のキャプチャで確認)、
    //  ⑧⑬ で「常に出す」と決めた Experimental タグが実際には見えていなかった。チャネルはマニュアルと GUI にある。
    //  ★260820Cl: 切れの問題は labelBasis を廃止して textBoxDiagnostics (Multiline・縦スクロール) に統合し、
    //  タグを独立行として先頭側に置くことで解消した (作者決定)。文面は短いまま据え置く。
    //旧文面: en "Experimental: quantitatively verified only for beta-AlCo [001] at 250 keV (Al-K / Co-K / Co-L)" ほか 10 言語
    private static string ExperimentalNotice() => Localization.Loc( //260820Cl 変更 (/simplify): 旧 "   ⚠ " + … — 記号は呼び出し側で付ける
        en: "Experimental: cross-checked against a multislice code only (beta-AlCo [001], 250 keV)",
        ja: "Experimental: 検証は multislice コードとの比較のみ (β-AlCo [001] 250 keV)",
        de: "Experimental: nur gegen einen Multislice-Code geprüft (beta-AlCo [001], 250 keV)",
        fr: "Experimental : vérifié uniquement face à un code multislice (beta-AlCo [001], 250 keV)",
        es: "Experimental: contrastado solo frente a un código multislice (beta-AlCo [001], 250 keV)",
        pt: "Experimental: confrontado apenas com um código multislice (beta-AlCo [001], 250 keV)",
        it: "Experimental: confrontato solo con un codice multislice (beta-AlCo [001], 250 keV)",
        ru: "Experimental: сверено только с multislice-кодом (beta-AlCo [001], 250 кэВ)",
        zhHans: "Experimental：仅与 multislice 程序对比验证（beta-AlCo [001], 250 keV）",
        zhHant: "Experimental：僅與 multislice 程式對比驗證（beta-AlCo [001], 250 keV）",
        ko: "Experimental: multislice 코드와의 대조만 수행 (beta-AlCo [001], 250 keV)");

    /// <summary>261105Cl 追加 (監査 D9): 線源が電子線でないときの案内 (θ_B の表示欄とステータスバー)</summary>
    private static string NotElectronNotice() => Localization.Loc(
        en: "ALCHEMI is for electrons. Set the wave source of the diffraction simulator to Electron.",
        ja: "ALCHEMI は電子線専用です。回折シミュレータの線源を電子線にしてください。",
        de: "ALCHEMI ist nur für Elektronen. Stellen Sie die Strahlungsquelle des Beugungssimulators auf Elektronen.",
        fr: "ALCHEMI est réservé aux électrons. Réglez la source du simulateur de diffraction sur Électron.",
        es: "ALCHEMI es solo para electrones. Ajuste la fuente del simulador de difracción a Electrón.",
        pt: "O ALCHEMI é apenas para elétrons. Defina a fonte do simulador de difração como Elétron.",
        it: "ALCHEMI è solo per elettroni. Impostare la sorgente del simulatore di diffrazione su Elettroni.",
        ru: "ALCHEMI работает только с электронами. Выберите электроны в качестве источника в симуляторе дифракции.",
        zhHans: "ALCHEMI 仅适用于电子。请将衍射模拟器的线源设为电子。",
        zhHant: "ALCHEMI 僅適用於電子。請將繞射模擬器的線源設為電子。",
        ko: "ALCHEMI 는 전자선 전용입니다. 회절 시뮬레이터의 선원을 전자로 설정하세요.");

    /// <summary>260809Cl 追加 (⑪): 非有限値を**黙って通さない**。表示は NaN を落として描けてしまうので、
    /// 結果テンソルに NaN/Inf が混じったら診断行で明示する。</summary>
    private string NonFiniteNotice()
    {
        if (result.Total.All(double.IsFinite) && result.Dynamic.All(double.IsFinite) && result.Dechannelled.All(double.IsFinite))
            return "";
        return Localization.Loc( //260820Cl 変更 (/simplify): 旧 "   ⚠ " + …
            en: "the result contains non-finite values (NaN or infinity) - do not use it",
            ja: "結果に非有限値 (NaN または無限大) が含まれています。使用しないでください",
            de: "das Ergebnis enthält nicht-endliche Werte (NaN oder unendlich) - nicht verwenden",
            fr: "le résultat contient des valeurs non finies (NaN ou infini) - ne pas l'utiliser",
            es: "el resultado contiene valores no finitos (NaN o infinito): no lo utilice",
            pt: "o resultado contém valores não finitos (NaN ou infinito) - não o utilize",
            it: "il risultato contiene valori non finiti (NaN o infinito) - non utilizzarlo",
            ru: "результат содержит неконечные значения (NaN или бесконечность) - не используйте его",
            zhHans: "结果中含有非有限值（NaN 或无穷大），请勿使用",
            zhHant: "結果中含有非有限值（NaN 或無窮大），請勿使用",
            ko: "결과에 비유한 값 (NaN 또는 무한대) 이 포함되어 있습니다. 사용하지 마십시오");
    }

    /// <summary>260810Cl 追加: 80 kV 未満の告知。**hard gate にはしない** (作者決定) —
    /// s の要求が s_kin(E0) に収まる限り計算そのものは正しいので、電圧で弾くのは過剰。
    /// 「16 Å⁻¹ を保証できる下限が 80 kV」という事実だけを伝える。</summary>
    //private string LowVoltageNotice() => Voltage >= 80 ? "" : Localization.Loc( //260820Cl 変更 (/simplify): 旧 "   ⚠ " + … // 261105Cl 変更前: 今の電圧 (run の後に電圧を変えると、表示中の結果と合わない告知)
    private string LowVoltageNotice() => result.IncidentEnergyKeV >= 80 ? "" : Localization.Loc( // 261105Cl 変更 (監査 D10): 結果を計算した電圧で判定する / 261105Cl 変更 (監査 K21): 各言語の A^-1 → Å⁻¹ (ja・診断行の 1 行目と同じ表記)
        en: "below 80 kV: the form factor table cannot guarantee s up to 16 Å⁻¹ at this voltage",
        ja: "80 kV 未満: この電圧では形状因子テーブルが s = 16 Å⁻¹ までを保証できません",
        de: "unter 80 kV: die Formfaktortabelle kann s bis 16 Å⁻¹ bei dieser Spannung nicht garantieren",
        fr: "sous 80 kV : la table de facteurs de forme ne garantit pas s jusqu'à 16 Å⁻¹ à cette tension",
        es: "por debajo de 80 kV: la tabla de factores de forma no garantiza s hasta 16 Å⁻¹ a esta tensión",
        pt: "abaixo de 80 kV: a tabela de fatores de forma não garante s até 16 Å⁻¹ nesta tensão",
        it: "sotto 80 kV: la tabella dei fattori di forma non garantisce s fino a 16 Å⁻¹ a questa tensione",
        ru: "ниже 80 кВ: таблица форм-факторов не гарантирует s до 16 Å⁻¹ при этом напряжении",
        zhHans: "低于 80 kV：该电压下形状因子表无法保证 s 至 16 Å⁻¹",
        zhHant: "低於 80 kV：該電壓下形狀因子表無法保證 s 至 16 Å⁻¹",
        ko: "80 kV 미만: 이 전압에서는 형상 인자 표가 s = 16 Å⁻¹ 까지를 보장하지 못합니다");

    /// <summary>260810Cl 追加: s &gt; s_cert を 0 で打ち切った場合の告知 (dataset v5)。
    /// **外挿と違って誤差の大きさが宣言される**ので、上界 ε を必ず数値で見せる。
    /// 打ち切りは形状オブジェクトの状態なので、run 後の <see cref="AlchemiResult.ChannelData"/> から読む。</summary>
    private string TruncationNotice()
    {
        double bound = 0;
        var hit = new List<string>();
        foreach (var d in result.ChannelData)
        {
            //BetheMethod.ShapeFlags (BetheMethod.StemCosetRun.cs) が StemSignalMap へ配線しているのと同じ場合分け (261230Cl 訂正)
            var (truncated, eps) = d.Shape switch
            {
                IonizationTableShape ts => (ts.TruncatedBeyondSMax, ts.TruncationBound),
                IonizationLTotalShape ls => (ls.TruncatedBeyondSMax, ls.TruncationBound),
                _ => (false, 0.0),
            };
            if (!truncated) continue;
            hit.Add(d.Target.ShortLabel);
            bound = Math.Max(bound, eps);
        }
        return hit.Count == 0 ? "" : Localization.Loc( //260820Cl 変更 (/simplify): 旧 "   ⚠ " + …
            en: "F(s) truncated to zero beyond the certified range for {0} (bound |F| <= {1})",
            ja: "{0} で保証範囲の外の F(s) を 0 で打ち切りました (上界 |F| ≤ {1})",
            de: "F(s) jenseits des zertifizierten Bereichs für {0} auf null gesetzt (Schranke |F| <= {1})",
            fr: "F(s) tronqué à zéro au-delà de la plage certifiée pour {0} (borne |F| <= {1})",
            es: "F(s) truncado a cero más allá del rango certificado para {0} (cota |F| <= {1})",
            pt: "F(s) truncado a zero além da faixa certificada para {0} (limite |F| <= {1})",
            it: "F(s) troncato a zero oltre l'intervallo certificato per {0} (limite |F| <= {1})",
            ru: "F(s) обнулён за пределами гарантированного диапазона для {0} (граница |F| <= {1})",
            zhHans: "{0} 在保证范围之外的 F(s) 已截断为零（上界 |F| ≤ {1}）",
            zhHant: "{0} 在保證範圍之外的 F(s) 已截斷為零（上界 |F| ≤ {1}）",
            ko: "{0} 에서 보증 범위 밖의 F(s) 를 0 으로 절단했습니다 (상계 |F| ≤ {1})")
            .Replace("{0}", string.Join(", ", hit)).Replace("{1}", bound.ToString("e1"));
    }

    private IEnumerable<PointD> BraggPositions(double thetaB, bool inThetaB)
    {
        //var maxN = (int)(result.Orientations[^1].TiltRad / thetaB); //260820Cl 変更 (/simplify2): 巨大セル × 広い走査で縦線が 1e4 本にならないよう上限
        var maxN = Math.Min((int)(result.Orientations[^1].TiltRad / thetaB), 200);
        for (int n = -maxN; n <= maxN; n++)
            yield return new PointD(inThetaB ? n : n * thetaB * 1e3, double.NaN);
    }

    /// <summary>260809Cl 追加: 選択中の角度広がりを 1 本の曲線に掛ける (None ならそのまま返す)。
    /// カーネルは方位軸上で評価するので、走査の傾斜角をそのまま渡す。</summary>
    //private double[] Spread(double[] y) => comboBoxAngularSpread.SelectedIndex == 1 //260820Cl 変更 (/simplify): 傾斜角配列は呼び出し側で 1 回作って渡す
    //    ? AlchemiAngularSpread.Gaussian(y, [.. result.Orientations.Select(o => o.TiltRad)], numericBoxSpreadFwhm.Value * 1e-3)
    //    : y;
    private double[] Spread(double[] y, double[] tiltRad) => comboBoxAngularSpread.SelectedIndex == 1
        ? AlchemiAngularSpread.Gaussian(y, tiltRad, numericBoxSpreadFwhm.Value * 1e-3)
        : y;

    //private double[] Normalize(double[] y) => comboBoxNormalization.SelectedIndex switch //260820Cl 変更 (/simplify): 旧は要素ごとに Average()/Max() を再計算 (O(N²))
    //{
    //    0 => y.Average() > 0 ? [.. y.Select(v => v / y.Average())] : y,
    //    1 => y.Max() > 0 ? [.. y.Select(v => v / y.Max())] : y,
    //    _ => y,
    //};
    private double[] Normalize(double[] y)
    {
        var d = comboBoxNormalization.SelectedIndex switch { 0 => y.Average(), 1 => y.Max(), _ => 0.0 };
        return d > 0 ? [.. y.Select(v => v / d)] : y;
    }

    private static double Correlation(double[] x, double[] y)
    {
        double mx = x.Average(), my = y.Average(), sxy = 0, sxx = 0, syy = 0;
        for (int i = 0; i < x.Length; i++)
        {
            sxy += (x[i] - mx) * (y[i] - my);
            sxx += (x[i] - mx) * (x[i] - mx);
            syy += (y[i] - my) * (y[i] - my);
        }
        return sxx > 0 && syy > 0 ? sxy / Math.Sqrt(sxx * syy) : 0;
    }

    #endregion

    #region CSV 出力

    /// <summary>260809Cl 全面改稿 (指示書 ⑩⑪): **そのファイルだけで再現できる**ヘッダを付ける。
    /// 旧版は 2 行 (電圧・反射列・model・basis) しか書いていなかった。
    /// ヘッダは機械可読にするため `# key: value` の 1 行 1 項目に統一し、規約 (角度の符号・単位・hkl・
    /// 原点・占有率と多重度・処理順) と、保証していないもの (自己吸収・検出器・背景・厚み分布・曲げ) を明記する。
    /// 本文は long-format。角度広がりが有効なときだけ *_conv 列が増える (作者決定: 生値と畳み込み後の両方)。</summary>
    private void buttonExport_Click(object sender, EventArgs e)
    {
        if (result == null || saveFileDialog.ShowDialog() != DialogResult.OK) return;
        var s = result.Shape;
        var b = result.Basis;
        var inv = CultureInfo.InvariantCulture;
        var spread = comboBoxAngularSpread.SelectedIndex == 1;
        var fwhmMrad = numericBoxSpreadFwhm.Value;
        var sb = new StringBuilder();

        void Key(string key, string value) => sb.Append("# ").Append(key).Append(": ").AppendLine(value);

        Key("generator", $"ReciPro ALCHEMI, {Version.VersionAndDate}");
        Key("model", $"{result.ModelTier} (local form-factor approximation; NOT the two-momentum MDFF)");
        //Key("quantity", $"{result.Quantity} ({result.Normalization})");//260925Cl 変更前
        //260925Cl 変更: 線の系列を含む run では、チャネルごとの量を書く (殻 = 空孔、線の系列 = X 線の光子)
        var hasLineSeries = result.ChannelData.Any(d => XrayLineSeries.IsLineSeries(d.Target.Shell));
        Key("quantity", hasLineSeries
            ? $"per channel ({result.Normalization}): " + string.Join("; ", result.ChannelData.Select((d, c) => $"{d.Target.ShortLabel} {result.QuantityOf(c)}"))
            : $"{result.Quantity} ({result.Normalization})");
        if (hasLineSeries)
            Key("line_series_model", "X-ray photons generated (all directions, before detection) = sum_i B_i sigma_i over the primary subshells i, "
                + "with the shape F = sum_i B_i sigma_i F_i / sum_i B_i sigma_i; B_i = fluorescence yield x line branching after the Coster-Kronig "
                + "and radiative cascades (xraylib 4.2.1). The Auger cascade is NOT included (M-alpha about 5 % low, L-alpha up to 2 % low for Z <= 50). "
                + "Supply from subshells outside the F table (K above Z = 50) is left out");
        //Key("crystal", $"{Crystal.Name} / {Crystal.Symmetry.SpaceGroupHMStr}"); // 261105Cl 変更前: 出力した時点の結晶
        //Key("cell_nm", $"a {Crystal.A:f6} b {Crystal.B:f6} c {Crystal.C:f6} " //260820Cl 変更 (/simplify2): この 1 行だけ既定カルチャだった (de/fr では小数点がカンマになり conventions 行と矛盾)
        //    + $"alpha {Crystal.Alpha * 180 / Math.PI:f4} beta {Crystal.Beta * 180 / Math.PI:f4} gamma {Crystal.Gamma * 180 / Math.PI:f4} deg");
        //Key("cell_nm", string.Create(inv, $"a {Crystal.A:f6} b {Crystal.B:f6} c {Crystal.C:f6} " // 261105Cl 変更前
        //    + $"alpha {Crystal.Alpha * 180 / Math.PI:f4} beta {Crystal.Beta * 180 / Math.PI:f4} gamma {Crystal.Gamma * 180 / Math.PI:f4} deg"));
        Key("crystal", resultHeader.Crystal); // 261105Cl 変更 (監査 D10): run の時点の結晶 (BuildRequest で控えた値)
        Key("cell_nm", resultHeader.Cell); // 261105Cl 変更 (監査 D10)
        Key("cell_volume_nm3", result.UnitCellVolumeNm3.ToString("e8", inv));
        Key("accelerating_voltage_kV", result.IncidentEnergyKeV.ToString("f3", inv));
        // 261105Cl 追加 (監査 D10): 走査の原点 (tilt = 0) の方位。以前は書いておらず、ファイルだけでは計算を再現できなかった
        var r = resultRotation;
        Key("scan_origin_rotation_matrix", string.Create(inv, $"{r.E11:f9} {r.E12:f9} {r.E13:f9} {r.E21:f9} {r.E22:f9} {r.E23:f9} {r.E31:f9} {r.E32:f9} {r.E33:f9} "
            + $"(row-major; the crystal orientation of the parent diffraction simulator at the run, mapping the crystal's Cartesian frame to the laboratory frame, in which the beam travels along -z)"));
        Key("scan_row_hkl", $"{resultRow.H} {resultRow.K} {resultRow.L}");
        Key("theta_B_mrad", (resultThetaB * 1e3).ToString("f6", inv));
        Key("scan_points", s.OrientationCount.ToString(inv));
        Key("thicknesses_nm", string.Join(" ", result.ThicknessesNm.Select(t => t.ToString("f4", inv))));
        Key("angular_spread", spread ? $"Gaussian1D FWHM {fwhmMrad.ToString("f4", inv)} mrad (kernel renormalized at the scan ends)" : "None");
        Key("processing_order", "forward yield -> angular spread convolution -> (display normalization, NOT applied to these columns)");
        Key("basis", $"{b.BeamCount} beams ({b.CenterOnlyBeamCount} centre-only + {b.AddedByUnion} added by the union), hash {b.BasisHash}");
        Key("basis_max_shape_argument_A-1", b.MaxShapeArgumentAngstromInv.ToString("f4", inv));
        Key("expanded_basis_max_rel_diff", b.ExpandedBasisMaxRelDiff.ToString("e3", inv));
        Key("fit_eligibility", $"{b.Eligibility} (v1 does not certify quantitative occupancy fits; "
            + $"raw diagnostic AcceptedForFit={b.AcceptedForFit} at tolerance 3e-3)");
        Key("dechannelled_component", result.Dechannelled.Any(v => v != 0) ? "included" : "excluded");
        //260811Cl 追加: 何を「まだ試料内にいる電子」として再注入したのかを書き残す。
        //TDS 以外が混じった状態では非チャネリング項は計算されない (AlchemiReduction.Yield が落ちる) ので、
        //この行は「再注入した流束の出所」を一意に示す
        Key("absorption_source", $"{result.AbsorptionSources} "
            + "(only thermal diffuse scattering may be re-injected as the dechannelled component; "
            + "no mean absorption, true inelastic loss or empirical damping is mixed into the imaginary potential)");
        Key("occupancy_coupling", "Tracer (dilute limit; site responses may be combined linearly). VCA is not implemented");
        //260809Cl 変更: 「実験と照合済み」と読まれないよう、照合相手と厚み範囲を明示する (指示書 §1-10②)
        Key("verification", "Experimental. Cross-checked ONLY against an independent multislice + frozen-phonon implementation "
            + "(py_multislice), for beta-AlCo [001] at 250 keV (Al-K / Co-K / Co-L) over t = 2-30 nm. "
            + "NO comparison with experimental data has been made. "
            // + "Light or weakly scattering sites and t <= 5 nm agree to 1-3 %; " // 261220Cl 変更前 (3 行。1 つの系での結果を一般化していた。codex2 a45)
            // + "heavy columns with t >= 10 nm carry a systematic error of 6-17 % of the ICP modulation, "
            // + "because the dechannelled term carries no site correlation");
            + "In this comparison the RMS residuals relative to the ICP modulation were at most 4 % at 2 and 4 nm, and 5-17 % for Co-K and Co-L at 10, 20 and 30 nm. "
            + "The dechannelled term carries no site correlation");
        //Key("not_modelled", "X-ray self-absorption, detector efficiency and solid angle, fluorescence yield and line branching, "//260925Cl 変更前
        //    + "background, specimen thickness distribution, specimen bending");
        Key("not_modelled", "X-ray self-absorption, detector efficiency and solid angle, "//260925Cl 変更: 線の系列では蛍光収率・線の分岐は入っている
            + (hasLineSeries ? "fluorescence yield and line branching for shell channels, the Auger cascade for line series, "
                             : "fluorescence yield and line branching, ")
            + "background, specimen thickness distribution, specimen bending");
        foreach (var d in result.ChannelData)
        {
            var (truncated, eps) = d.Shape switch
            {
                IonizationTableShape ts => (ts.TruncatedBeyondSMax, ts.TruncationBound),
                IonizationLTotalShape ls => (ls.TruncatedBeyondSMax, ls.TruncationBound),
                _ => (false, 0.0),
            };
            Key($"channel[{d.Target.ShortLabel}]", $"edge {d.EdgeEnergyKeV.ToString("f4", inv)} keV, "
                + $"sigma {d.TotalCrossSectionNm2.ToString("e6", inv)} nm2, "
                + $"sigma_source {d.CrossSectionSource?.ModelId} {d.CrossSectionSource?.DatasetVersion}, "
                + $"F(s)_source {d.ShapeSource?.ModelId} {d.ShapeSource?.DatasetVersion} "
                + $"(tabulated to s = {IonizationFsTable.SMaxAngstromInv.ToString("f1", inv)} A^-1), "
                + (truncated ? $"TRUNCATED beyond s_cert with |F| <= {eps.ToString("e3", inv)}" : "not truncated"));
        }
        foreach (var site in result.Sites)
            Key($"site[{site.Label}]", $"atom indices {string.Join(" ", site.AtomsIndices)}"
                + (site.OccupancyFraction is double occ ? $", occupancy override {occ.ToString("f6", inv)}" : ", occupancy from the crystal"));
        foreach (var w in b.Warnings)
            Key("warning", w);
        if (!result.Total.All(double.IsFinite))
            Key("warning", "the result contains non-finite values (NaN or infinity)");
        Key("conventions", "tilt is the signed rotation about the axis perpendicular to both the beam and g(scan_row_hkl), "
            + "positive toward +g; angles in mrad; lengths in nm; hkl are Miller indices of the crystal as set in the parent "
            + "diffraction simulator; site positions are fractional coordinates of that setting; yields already include "
            + "site multiplicity and occupancy; the decimal separator is always a period");

        sb.Append("tilt_mrad,thickness_nm,site,channel,dynamic,dechannelled,total");
        if (spread) sb.Append(",dynamic_conv,dechannelled_conv,total_conv");
        sb.AppendLine();

        //畳み込みは (厚み, サイト, チャネル) ごとに方位軸上で 1 回。方位ループの内側で毎回やらないよう先に作る
        var tilt = result.Orientations.Select(o => o.TiltRad).ToArray();
        double[][] Convolved(double[] tensor) => !spread ? null :
            [.. Enumerable.Range(0, s.ThicknessCount * s.SiteCount * s.ChannelCount).Select(k =>
                AlchemiAngularSpread.Gaussian(
                    result.Curve(tensor, k / (s.SiteCount * s.ChannelCount), k / s.ChannelCount % s.SiteCount, k % s.ChannelCount),
                    tilt, fwhmMrad * 1e-3))];
        var dynConv = Convolved(result.Dynamic);
        var dechConv = Convolved(result.Dechannelled);
        var totConv = Convolved(result.Total);

        for (int o = 0; o < s.OrientationCount; o++)
            for (int t = 0; t < s.ThicknessCount; t++)
                for (int si = 0; si < s.SiteCount; si++)
                    for (int c = 0; c < s.ChannelCount; c++)
                    {
                        var i = s.Index(o, t, si, c);
                        sb.Append((result.Orientations[o].TiltRad * 1e3).ToString("f6", inv)).Append(',')
                          .Append(result.ThicknessesNm[t].ToString("f4", inv)).Append(',')
                          .Append(result.Sites[si].Label).Append(',')
                          .Append(result.ChannelData[c].Target.ShortLabel).Append(',')
                          .Append(result.Dynamic[i].ToString("e8", inv)).Append(',')
                          .Append(result.Dechannelled[i].ToString("e8", inv)).Append(',')
                          .Append(result.Total[i].ToString("e8", inv));
                        if (spread)
                        {
                            var k = (t * s.SiteCount + si) * s.ChannelCount + c;
                            sb.Append(',').Append(dynConv[k][o].ToString("e8", inv))
                              .Append(',').Append(dechConv[k][o].ToString("e8", inv))
                              .Append(',').Append(totConv[k][o].ToString("e8", inv));
                        }
                        sb.AppendLine();
                    }
        File.WriteAllText(saveFileDialog.FileName, sb.ToString());
    }

    #endregion
}
