#region
using System.Buffers;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using static Crystallography.Localization;//260802Cl 追加: STEM-EDX の実行時文字列を 11 言語化 (方式②)
using static System.Math;
#endregion

namespace ReciPro;

public partial class FormImageSimulator : FormBase
{
    #region プロパティ

    public bool PresetVisible { get => checkBoxPreset.Checked; set => checkBoxPreset.Checked = value; }

    public bool CTFVisible { get => checkBoxCTF.Checked; set => checkBoxCTF.Checked = value; }

    public ImageSimulatorSetting Setting { get => new("", this); set => value.Apply(this); }
    //public bool Native => toolStripComboBoxCaclulationLibrary.SelectedIndex == 0; // 261105Cl 変更前
    //261105Cl 廃止 (監査 E12): 画面の計算ライブラリの切替 (Native / Managed) は HRTEM の像合成にしか効かず、起動のたびに Native に戻っていた。
    //切替は Designer で非表示にし、HRTEM の像合成は NativeWrapper.Enabled と主窓の Options の「Crystallography.Native を無効化」に従う
    //(GetHRTEMImage は native && BetheMethod.EigenEnabled で native を使う。EigenEnabled = 読み込めた かつ Options で無効にしていない)

    /// <summary>261105Cl 追加: 初期状態 (デザイナの値) の設定。TEM パラメータのファイルに無い項目 (古い版のファイル) はこの値にする。
    /// コンストラクタで InitializeComponent の直後 (レジストリから復元する前) に控える</summary>
    private readonly ImageSimulatorSetting defaultSetting;

    public ImageModes ImageMode
    {
        get => radioButtonHRTEM.Checked ? ImageModes.HRTEM : radioButtonProjectedPotential.Checked ? ImageModes.POTENTIAL : ImageModes.STEM;
        set
        {
            if (value == ImageModes.HRTEM)
                radioButtonHRTEM.Checked = true;
            else if (value == ImageModes.POTENTIAL)
                radioButtonProjectedPotential.Checked = true;
            else
                radioButtonSTEM.Checked = true;
        }
    }

    /// <summary>Bloch波の数</summary>
    public int BlochNum { get => numericBoxNumOfBlochWave.ValueInteger; set => numericBoxNumOfBlochWave.Value = value; }

    /// <summary>試料の厚み (nm) (シリアルモードではないとき)</summary>
    public double Thickness { get => numericBoxThickness.Value; set => numericBoxThickness.Value = value; }

    #region 電子顕微鏡の共通パラメータ

    /// <summary>電子の加速電圧 (kV)</summary>
    public double AccVol { get => numericBoxAccVol.Value; set => numericBoxAccVol.Value = value; }
    /// <summary>電子の波長 (nm)</summary>
    public double Lambda => UniversalConstants.Convert.EnergyToElectronWaveLength(AccVol);

    /// <summary>デフォーカス値 (nm) (シリアルモードではないとき)</summary>
    public double Defocus { get => numericBoxDefocus.Value; set => numericBoxDefocus.Value = value; }

    /// <summary>球面収差 Cs (nm) numericBoxCsで表示されているのはmm単位なので、1E6/1E-6 倍変換して get/set</summary>
    public double Cs { get => numericBoxCs.Value * 1E6; set => numericBoxCs.Value = value * 1E-6; }

    /// <summary>色収差 Cc (nm) numericBoxCcで表示されているのはmm単位なので、1E6/1E-6 倍変換して get/set</summary>
    public double Cc { get => numericBoxCc.Value * 1E6; set => numericBoxCc.Value = value * 1E-6; }

    /// <summary>電子の加速電圧の揺らぎの標準偏差 (kV)。numericBoxDeltaVの表示値は eV 単位の FWHM。DeltaVolFWHMで1000で割って eV→keV(=kV) とし、2 * Sqrt(2 * Log(2))（= 2·√(2·ln2) = 2.355、FWHM→σ の換算係数）で割って標準偏差に変換する (260521Cl コメント修正: 旧コメントは「1000倍してeV単位の標準偏差」と誤記)</summary>
    public double DeltaVol { get => DeltaVolFWHM / 2 / Sqrt(2 * Log(2)); set => DeltaVolFWHM = value * 2 * Sqrt(2 * Log(2)); }

    /// <summary>電子の加速電圧の揺らぎ FWHM (kV)</summary>
    public double DeltaVolFWHM { get => numericBoxDeltaV.Value / 1000; set => numericBoxDeltaV.Value = value * 1000; }

    /// <summary>Δ</summary>
    // public double Delta => Cc * DeltaVol / AccVol; // 261211Cl 変更前
    public double Delta => HrtemImaging.FocusSpreadNm(Cc, DeltaVolFWHM, AccVol); // 261211Cl 変更: 共通部 (MCP の simulate_hrtem と同じ式。値は同じ)

    /// <summary>Scherzer focus (nm) getのみ</summary>
    // public double Scherzer => Cs > 0 ? -Sqrt(4.0 / 3.0 * Cs * Lambda) : Sqrt(4.0 / 3.0 * -Cs * Lambda); // 261211Cl 変更前
    public double Scherzer => HrtemImaging.ScherzerNm(Cs, Lambda); // 261211Cl 変更: 共通部 (値は同じ)

    #endregion

    private BetheMethod.Beam[] Beams { get; set; }

    private BetheMethod.Beam[] BeamsInside { get; set; }

    #region 計算する画像サイズ、解像度に関するプロパティ
    /// <summary>イメージの解像度 (nm/pix)</summary>
    public double ImageResolution { get => numericBoxResolution.Value / 1000.0; set => numericBoxResolution.Value = value * 1000.0; }

    /// <summary>イメージサイズ</summary>
    // 260521Cl: numericBoxWidth/Height → sizeControl1 へ置換 (Value は Size なので 1:1)
    //public Size ImageSize { get => new(numericBoxWidth.ValueInteger, numericBoxHeight.ValueInteger); set { numericBoxWidth.Value = value.Width; numericBoxHeight.Value = value.Height; } }
    public Size ImageSize { get => sizeControl1.Value; set => sizeControl1.Value = value; }
    #endregion

    # region シリアルモードのプロパティ

    public bool SingleImageMode { get => radioButtonSingleMode.Checked; set => radioButtonSingleMode.Checked = value; }
    public bool SerialImageMode { get => radioButtonSerialMode.Checked; set => radioButtonSerialMode.Checked = value; }
    public bool SerialImageWithThickness { get => checkBoxSerialThickness.Checked; set => checkBoxSerialThickness.Checked = value; }
    public bool SerialImageWithDefocus { get => checkBoxSerialDefocus.Checked; set => checkBoxSerialDefocus.Checked = value; }

    public double SerialImageThicknessStart { get => numericBoxThicknessStart.Value; set => numericBoxThicknessStart.Value = value; }
    public double SerialImageThicknessStep { get => numericBoxThicknessStep.Value; set => numericBoxThicknessStep.Value = value; }
    // public int SerialImageThicknessNum { get => numericBoxThicknessNum.ValueInteger; set => numericBoxThicknessStep.Value = value; } // (260414Ch) 旧実装: setter が個数ではなく step を書き換えていた
    public int SerialImageThicknessNum { get => numericBoxThicknessNum.ValueInteger; set => numericBoxThicknessNum.Value = value; }

    public double SerialImageDefocusStart { get => numericBoxDefocusStart.Value; set => numericBoxDefocusStart.Value = value; }
    public double SerialImageDefocusStep { get => numericBoxDefocusStep.Value; set => numericBoxDefocusStep.Value = value; }
    // public int SerialImageDefocusNum { get => numericBoxDefocusNum.ValueInteger; set => numericBoxDefocusStep.Value = value; } // (260414Ch) 旧実装: setter が個数ではなく step を書き換えていた
    public int SerialImageDefocusNum { get => numericBoxDefocusNum.ValueInteger; set => numericBoxDefocusNum.Value = value; }
    /// <summary>261111Cl 追加: リスト欄の解析結果のキャッシュ (欄の文字列と書式のカルチャが同じ間は解析し直さない)。Values は読めない行があれば null</summary>
    private sealed record ParsedLineList(string Text, System.Globalization.CultureInfo Culture, double[] Values);
    private ParsedLineList thicknessListCache, defocusListCache; // 261111Cl 追加 (参照の代入なので別スレッドから読んでも組が崩れない)

    /// <summary>261111Cl 追加: "\r\n" 区切りの数値リストを読む。空の行は飛ばし、1 行でも読めなければ null。
    /// 旧の Split(["\r\n"], RemoveEmptyEntries) + double.Parse / Convert.ToDouble (どちらも現在のカルチャ・Float | AllowThousands) と同じ判定・同じ値</summary>
    private static double[] parseLineList(string text, System.Globalization.CultureInfo culture)
    {
        var list = new List<double>();
        foreach (var range in text.AsSpan().Split("\r\n"))
        {
            var s = text.AsSpan(range);
            if (s.IsEmpty) continue;
            if (!double.TryParse(s, System.Globalization.NumberStyles.Float | System.Globalization.NumberStyles.AllowThousands, culture, out var v))
                return null;
            list.Add(v);
        }
        return [.. list];
    }

    public double[] ThicknessArray
    {
        get
        {
            if (radioButtonSingleMode.Checked || !checkBoxSerialThickness.Checked)
                return [numericBoxThickness.Value];
            //try // 261111Cl 変更前 (ここから)
            //{
            //    //260317Cl 変更: Convert.ToDouble → double.Parse
            //    return textBoxThicknessList.Text.Split(["\r\n"], StringSplitOptions.RemoveEmptyEntries).Select(str => double.Parse(str)).ToArray();
            //}
            //catch
            //{
            //    MessageBox.Show("Values in Thickness list are invalid.");
            //    return null;
            //}
            // 261111Cl 変更前 (ここまで)
            // 261111Cl 変更: 例外 (Parse の失敗) で判定せず TryParse と span の分割で読み、欄が変わらない間は解析結果を使い回す。
            //  戻り値は毎回新しい配列 (旧と同じく呼び出し側が書き換えてもよい)。不正なときは旧と同じく毎回メッセージを出して null
            double[] values;
            try
            {
                var text = textBoxThicknessList.Text;
                var culture = System.Globalization.CultureInfo.CurrentCulture;
                var cache = thicknessListCache;
                if (cache == null || cache.Text != text || cache.Culture != culture)
                    thicknessListCache = cache = new(text, culture, parseLineList(text, culture));
                values = cache.Values;
            }
            catch { values = null; }
            if (values == null)
            {
                // MessageBox.Show("Values in Thickness list are invalid."); // 261220Cl 変更前
                notifyRun("Values in Thickness list are invalid.", "");
                return null;
            }
            return (double[])values.Clone();
        }
        set
        {
            if (value != null && value.Length > 0)
                textBoxThicknessList.Text = string.Join("\r\n", value);
        }
    }
    public double[] DefocusArray
    {
        get
        {
            if (radioButtonSingleMode.Checked || !checkBoxSerialDefocus.Checked)
                return [numericBoxDefocus.Value];
            //try // 261111Cl 変更前 (ここから)
            //{
            //    return textBoxDefocusList.Text.Split(["\r\n"], StringSplitOptions.RemoveEmptyEntries).Select(str => Convert.ToDouble(str)).ToArray();
            //}
            //catch
            //{
            //    MessageBox.Show("Values in Defocus list are invalid.");
            //    return null;
            //}
            // 261111Cl 変更前 (ここまで)
            // 261111Cl 変更: ThicknessArray と同じ (Convert.ToDouble(string) は double.Parse(s, 現在のカルチャ) と同じ)
            double[] values;
            try
            {
                var text = textBoxDefocusList.Text;
                var culture = System.Globalization.CultureInfo.CurrentCulture;
                var cache = defocusListCache;
                if (cache == null || cache.Text != text || cache.Culture != culture)
                    defocusListCache = cache = new(text, culture, parseLineList(text, culture));
                values = cache.Values;
            }
            catch { values = null; }
            if (values == null)
            {
                // MessageBox.Show("Values in Defocus list are invalid."); // 261220Cl 変更前
                notifyRun("Values in Defocus list are invalid.", "");
                return null;
            }
            return (double[])values.Clone();
        }
        set
        {
            if (value != null && value.Length > 0)
                textBoxDefocusList.Text = String.Join("\r\n", value);
        }
    }

    /// <summary>261105Cl 追加: シリーズ画像の厚みリストの中身 (単一/シリーズのモードに依らない)。読めない行があれば null (メッセージは出さない)。
    /// プリセット・起動時の復元の保存用 (ThicknessArray は単一モードでは単一の厚みを返すので、それを保存するとリストが 1 行に潰れていた)。
    /// 書き込みは ThicknessArray の setter (どちらのモードでもリストに書く) を使う</summary>
    public double[] SerialImageThicknessList
    {
        get
        {
            try { return [.. textBoxThicknessList.Text.Split(["\r\n"], StringSplitOptions.RemoveEmptyEntries).Select(str => double.Parse(str))]; }
            catch { return null; }
        }
    }

    /// <summary>261105Cl 追加: シリーズ画像のデフォーカスリストの中身 (単一/シリーズのモードに依らない)。読めない行があれば null。SerialImageThicknessList と同じ</summary>
    public double[] SerialImageDefocusList
    {
        get
        {
            try { return [.. textBoxDefocusList.Text.Split(["\r\n"], StringSplitOptions.RemoveEmptyEntries).Select(str => double.Parse(str))]; }
            catch { return null; }
        }
    }
    #endregion

    #region 画像関連
    public bool UnitCellVisible { get => checkBoxShowUnitcell.Checked; set => checkBoxShowUnitcell.Checked = value; }
    public bool LabelVisible { get => checkBoxShowLabel.Checked; set => checkBoxShowLabel.Checked = value; }
    public int LabelSize { get => numericBoxLabelFontSize.ValueInteger; set => numericBoxLabelFontSize.Value = value; }
    public bool ScaleBarVisible { get => checkBoxShowScale.Checked; set => checkBoxShowScale.Checked = value; }
    public double ScaleBarLength { get => numericBoxScaleLength.Value; set => numericBoxScaleLength.Value = value; }

    public bool OverprintSymbols { get => toolStripMenuItemOverprintSymbols.Checked; set => toolStripMenuItemOverprintSymbols.Checked = value; }
    public bool SaveIndividually { get => toolStripMenuItemSaveIndividually.Checked; set => toolStripMenuItemSaveIndividually.Checked = value; }

    public bool GaussianBlurEnabled { get => checkBoxGaussianBlur.Checked; set => checkBoxGaussianBlur.Checked = value; }
    public double GaussianBlurFWHM { get => numericBoxGaussianBlurRadius.Value; set => numericBoxGaussianBlurRadius.Value = value; }
    #endregion

    #region HRTEM固有プロパティ
    public HRTEM_Modes HRTEM_Mode
    {
        get => radioButtonModeQuasiCoherent.Checked ? HRTEM_Modes.Quasi : HRTEM_Modes.TCC;
        set
        {
            if (value == HRTEM_Modes.Quasi)
                radioButtonModeQuasiCoherent.Checked = true;
            else
                radioButtonModeTransmissionCrossCoefficient.Checked = true;
        }
    }
    /// <summary>対物絞りのサイズ (rad)</summary>
    public double HRTEM_ObjAperRadius
    {
        get => checkBoxOpenAperture.Checked ? double.PositiveInfinity : numericBoxObjAperRadius.Value / 1000;
        set
        {
            if (double.IsPositiveInfinity(value))
                checkBoxOpenAperture.Checked = true;
            else
            {
                //261105Cl 修正: 有限値でも絞り開放をオンにしていたため、プリセット適用やマクロ (HRTEM.ApertureSemiangle) で絞りが開放になっていた。
                //旧: checkBoxOpenAperture.Checked = true;
                checkBoxOpenAperture.Checked = false;
                numericBoxObjAperRadius.Value = value * 1000;
            }
        }
    }

    /// <summary>対物絞りの中心位置X (rad)</summary>
    public double HRTEM_ObjAperX { get => numericBoxHRTEM_ObjAperX.Value / 1000; set => numericBoxHRTEM_ObjAperX.Value = value * 1000; }
    /// <summary>対物絞りの中心位置Y (rad)</summary>
    public double HRTEM_ObjAperY { get => numericBoxHRTEM_ObjAperY.Value / 1000; set => numericBoxHRTEM_ObjAperY.Value = value * 1000; }

    /// <summary>絞りの開放状態</summary>
    public bool HRTEM_OpenObjAper { get => checkBoxOpenAperture.Checked; set => checkBoxOpenAperture.Checked = value; }

    /// <summary>β (illumination semiangle) (rad)</summary>
    public double HRTEM_Beta { get => numericBoxHRTEM_BetaAgnle.Value / 1000; set => numericBoxHRTEM_BetaAgnle.Value = value * 1000; }

    #endregion

    #region STEMモード固有

    /// <summary>STEMモードの時のみ有効.実効的光源サイズ (nm単位)</summary>
    public double STEM_SourceSizeFWHM { get => numericBoxSTEM_EffectiveSourceSize.Value / 1000; set => numericBoxSTEM_EffectiveSourceSize.Value = value * 1000; }

    /// <summary>STEMモードの時のみ有効. 実効光源サイズ (nm) (STEM計算に必要) 2 * Sqrt(2 * Log(2)) で割って、標準偏差に変換する</summary>
    public double STEM_SourceSizeSigma { get => STEM_SourceSizeFWHM / 2 / Sqrt(2 * Log(2)); set => STEM_SourceSizeFWHM = value * 2 * Sqrt(2 * Log(2)); }

    /// <summary>STEM検出器の内径角度 (rad)</summary>
    public double STEM_DetectorInnerAngle { get => numericBoxSTEM_DetectorInnerAngle.Value / 1000; set => numericBoxSTEM_DetectorInnerAngle.Value = value * 1000; }

    /// <summary>STEM検出器の外径角度 (rad)</summary>
    public double STEM_DetectorOuterAngle { get => numericBoxSTEM_DetectorOuterAngle.Value / 1000; set => numericBoxSTEM_DetectorOuterAngle.Value = value * 1000; }

    /// <summary>STEM時の収束角(rad)</summary>
    public double STEM_ConvergenceAngle { get => numericBoxSTEM_ConvergenceAngle.Value / 1000; set => numericBoxSTEM_ConvergenceAngle.Value = value * 1000; }

    /// <summary>STEMモードの時のみ有効. 収束ビームを分解する角度. Rad単位 (表示上は mrad なので1000倍に変換される)</summary>
    public double STEM_AngularResolution { get => numericBoxSTEM_AngleResolution.Value / 1000; set => numericBoxSTEM_AngleResolution.Value = value * 1000; }

    /// <summary>260802Cl 追加: プローブ方向グリッドの一辺の分割数。simulateSTEM が実際に使う値であり、
    /// STEM-EDX の事前警告表示も同じここを参照する (収束角を 1.05 倍しておくのは既存仕様)。</summary>
    private int StemProbeDivision()
        => (int)Ceiling(numericBoxSTEM_ConvergenceAngle.Value * 2 * 1.05 / numericBoxSTEM_AngleResolution.Value);

    /// <summary>STEMモードの時のみ有効. TDS計算の際の、サンプルのスライス厚み.　(nm単位)</summary>
    public double STEM_SliceThickness { get => numericBoxSTEM_SliceThicknessForInelastic.Value; set => numericBoxSTEM_SliceThicknessForInelastic.Value = value; }

    /// <summary>261210Cl 追加 (作者の判断 (2)、12-10): STEM で HOLZ を両側に入れる基底 (実験的)。画面には出さず、マクロ STEM.HolzBothSides から設定する。
    /// null = 研究用の環境変数 RECIPRO_STEM_HOLZ_BOTHSIDES=1 を読む (無ければ既定の片側)。保存しない (起動ごとに null)
    /// 261211Cl 変更 (作者の判断 12-11): null の既定は両側 (規則つき)。片側は false か環境変数 RECIPRO_STEM_HOLZ_BOTHSIDES=0</summary>
    public bool? STEM_HolzBothSides { get; set; }

    /// <summary>261210Cl 追加 (作者の判断 (3)、12-10): STEM の TDS の検出器の核 (実験的)。画面には出さず、マクロ STEM.TdsKernel から設定する。
    /// null = 研究用の環境変数 RECIPRO_STEM_TDS_NONLOCAL=1 を読む (無ければ既定の局所)。保存しない (起動ごとに null)</summary>
    public StemTdsKernel? STEM_TdsKernel { get; set; }

    /// <summary>261219Cl 追加: STEM の計算の方法 (Auto = 入射が晶帯軸に平行なら行列共有の方法、使えなければ入射方向別の方法)</summary>
    public StemMethod STEM_Method // 選択肢の並び = StemMethod の順
    {
        get => (StemMethod)Max(0, comboBoxStemMethod.SelectedIndex);
        set { comboBoxStemMethod.SelectedIndex = (int)value; ClearUnusableStemSettings(); RenewStemMethodForecast(); } // 同じ方法を選び直しても消す
    }

    /// <summary>261219Cl 追加 (codex2 a18 §C-1): マクロだけで設定する項目 (TDS の核・HOLZ の両側) のうち、今の方法が使えないものを既定へ戻す。
    /// 前の計算 (再現マクロなど) の値が画面に見えないまま残り、次の計算を断る・違う核で計算するのを防ぐ。自動では全部を既定に戻す</summary>
    private void ClearUnusableStemSettings()
    {
        if (STEM_Method != StemMethod.Conventional) STEM_HolzBothSides = null;
        if (STEM_Method == StemMethod.Auto || STEM_Method == StemMethod.Coset && STEM_TdsKernel == StemTdsKernel.Midpoint || STEM_Method == StemMethod.Conventional && STEM_TdsKernel == StemTdsKernel.Momentum)
            STEM_TdsKernel = null;
    }

    /// <summary>261219Cl 追加: 行列共有の方法で入れる HOLZ の層 (0 = 投影ポテンシャル、8 まで)。−1 = 自動 (第 1 ラウエ帯の環が見える条件のときだけ 1、ほかは 0)</summary>
    public int STEM_HolzLayers { get => Max(0, comboBoxStemHolzLayers.SelectedIndex) - 1; set => comboBoxStemHolzLayers.SelectedIndex = value + 1; } // 選択肢の並び = 自動, 0, 1, …, 8 (261220Cl: 3 → 8)

    /// <summary>261219Cl 追加: 行列共有の方法の弾性の像に入れる散乱角の上限 (rad、0 = 自動)。画面の『弾性散乱角の上限』(自動のときの数値欄は、今の条件で使う値の表示)</summary>
    public double STEM_ElasticLimit
    {
        get => checkBoxStemElasticLimitAuto.Checked ? 0 : numericBoxStemElasticLimit.Value / 1000;
        set
        {
            if (value > 0) numericBoxStemElasticLimit.Value = value * 1000; // 先に値を入れる (自動の間は値が変わっても予告は動かない)
            checkBoxStemElasticLimitAuto.Checked = !(value > 0);
            RenewStemMethodForecast();
        }
    }

    /// <summary>261210Cl 追加 (作者の指示 12-10「マクロの項目も足してください」): STEM の計算の並列の本数の上限。0 (既定) = 全 CPU。
    /// 画面には出さず、マクロ STEM.Threads から設定する。像は本数に依らない (丸め誤差の範囲)。保存しない (起動ごとに 0)</summary>
    public int STEM_Thread { get; set; }


    /// <summary>表示する STEM 信号。260802Cl 変更 (作者指示): EDX を 4 つ目として追加 (末尾追加なので既存値は不変)。
    /// EDX を選べるのは公開済み結果が EDX 信号を含むときだけ (それ以外は setter が無視する)。</summary>
    public STEM_ModeEnum STEM_Mode
    {
        get
        {
            if (radioButtonSTEM_target_both.Checked) return STEM_ModeEnum.Both;
            else if (radioButtonSTEM_target_elas.Checked) return STEM_ModeEnum.Elastic;
            else if (radioButtonSTEM_target_TDS.Checked) return STEM_ModeEnum.TDS;
            else return STEM_ModeEnum.EDX;
        }
        set
        {
            if (value == STEM_ModeEnum.Both) radioButtonSTEM_target_both.Checked = true;
            else if (value == STEM_ModeEnum.Elastic) radioButtonSTEM_target_elas.Checked = true;
            else if (value == STEM_ModeEnum.TDS) radioButtonSTEM_target_TDS.Checked = true;
            else if (EdxDisplayAvailable) radioButtonSTEM_target_EDX.Checked = true;//Enabled は実効値なので使わない
        }
    }
    #endregion

    #region STEM-EDX (STEM モード内の追加出力オプション。設計書 §5.9.1)
    //260801Cl 追加 / 260802Cl 変更: 当初 FormImageSimulator.Edx.cs に分けていたが、他フォームに partial を分割する例が
    //無く ReciPro の慣習に合わないため本体へ統合 (作者指示)。ドメイン側 (候補列挙・11 言語の状態文・推奨分割数) は
    //Crystallography の IonizationChannelInfo / IonizationDataProvider へ移した。ここに残るのは純粋に GUI の配線のみ。
    //STEM-EDX は独立モードではないので、判定はすべて「ImageMode==STEM かつ checkBoxCalculateEdx.Checked」で行う。

    /// <summary>特性 X 線 ComboBox を作り直している間、SelectedIndexChanged で再描画しないためのフラグ</summary>
    private bool edxSkipEvent;

    /// <summary>構成元素から列挙した EDX チャネル候補。260802Cl 変更 (作者指示): 元素×殻の選択 UI は廃止し、
    /// EDX チェックが ON なら**利用可能な候補を常に全部計算する**。この配列は「何を計算するか」そのもの。</summary>
    private IonizationChannelInfo[] edxCandidates = [];

    /// <summary>候補一覧を作り直した最後の条件 (同じ結晶・同じ電圧での再構築を省く)</summary>
    //private (Crystal Crystal, double AccVol) edxListKey;//260925Cl 変更前
    private (Crystal Crystal, double AccVol, bool LineSeries) edxListKey;//260925Cl 変更: 線の系列を含めるかも条件に入れる

    /// <summary>STEM-EDX マップを要求するチェックの状態。
    /// 260802Cl 変更: getter から <c>ImageMode == ImageModes.STEM</c> の条件を外した (旧: 両方の AND)。
    /// プリセットはこのプロパティを保存するので、モードを含めると「HRTEM 表示中に保存したプリセットは
    /// EDX 要求を落とす」ことになる。実際に EDX を計算するかの判定 (モードとの AND) は
    /// <see cref="BuildEdxRequests"/> 側に置く。</summary>
    public bool EdxEnabled
    {
        get => checkBoxCalculateEdx.Checked;
        set => checkBoxCalculateEdx.Checked = value;
    }

    /// <summary>260925Cl 追加: EDX で線の系列 (Kα・Kβ・Lα・Lβ・Mα) も計算するか (プリセットの保存・適用で使う)。</summary>
    public bool EdxLineSeries
    {
        get => checkBoxEdxLineSeries.Checked;
        set => checkBoxEdxLineSeries.Checked = value;
    }

    /// <summary>--capture 用: EDX 要求の GroupBox (スクロール下端に来て全体像に写らないため単体で撮る)</summary>
    internal Control EdxOptionGroup => groupBoxSTEMoption4;

    /// <summary>260802Cl 追加: --capture 用。run 完了後に表示信号を EDX へ切り替える。
    /// EDX を選べるようになるのは結果が公開されてからなので、Simulate を投げる前には設定できない。</summary>
    internal bool CaptureSelectEdxAfterRun;

    /// <summary>261128Cl 追加: --capture 用。EDX へ切り替えたあとに表示する特性 X 線 (ShortLabel の先頭一致、例 "Al")。null なら先頭のまま</summary>
    internal string CaptureEdxChannel;

    /// <summary>261128Cl 追加: --capture 用。README の見本の STEM-EDX 図にする (収差補正の条件・広い視野・厚み 30 nm で Al-K を出す)。
    /// 配色は Gray のまま (EDX は非負の量なので Cold-warm は不適、§5.9-5)。
    /// 方位は呼び出し元 (GuiCapture) が FormMain で決める。戻り値 = 元へ戻す処理</summary>
    internal Action PrepareCaptureStemEdxShowcase()
    {
        var (resolution, thickness, size, cs, defocus) = (ImageResolution, Thickness, ImageSize, Cs, Defocus);
        ImageSize = new Size(512, 512);
        Cs = 0; // 収差補正 STEM の条件。既定 (Cs 1 mm・Scherzer デフォーカス) のまま 25 mrad で収束させるとプローブが広がって像がぼける
        Defocus = 0;
        ImageResolution = 0.005; // 5 pm/px → 2.56 nm (スピネル [110] で 3 × 4 胞ほど)
        Thickness = 30;
        CaptureEdxChannel = "Al";
        return () =>
        {
            (ImageResolution, Thickness, ImageSize, Cs, Defocus) = (resolution, thickness, size, cs, defocus);
            CaptureEdxChannel = null;
        };
    }

    /// <summary>計算対象のチャネル = 候補のうち利用可能なもの全部 (260802Cl 変更、作者指示)。
    /// 旧実装は CheckedListBox のチェック状態から引いていた。</summary>
    private IonizationChannelSpec[] AvailableEdxChannels
        => [.. edxCandidates.Where(c => c.Status == IonizationAvailability.Available).Select(c => c.Channel)];

    /// <summary>候補一覧を作り直す。結晶・加速電圧が変わったときだけ実際に組み直す
    /// (元素ごとの Inspect は同梱リソースの展開を伴うため)。</summary>
    public void RenewEdxChannelList()
    {
        if (labelEdxSummary is null) return;
        //var key = (FormMain?.Crystal, AccVol);//260925Cl 変更前
        var key = (FormMain?.Crystal, AccVol, checkBoxEdxLineSeries is not null && checkBoxEdxLineSeries.Checked);//260925Cl 変更
        if (edxCandidates.Length == 0 || key != edxListKey)
        {
            //edxCandidates = IonizationDataProvider.EnumerateChannels(FormMain?.Crystal, AccVol);//260925Cl 変更前
            //260925Cl 変更: 「線の系列」をチェックしたときだけ Kα・Kβ・Lα・Lβ・Mα を殻の後に足す (XrayLineSeries。光子の生成数の地図)
            edxCandidates = IonizationDataProvider.EnumerateChannels(FormMain?.Crystal, AccVol, includeLineSeries: key.Item3);
            edxListKey = key;
        }
        RenewEdxSummary();
    }
    /// <summary>選択数・チャネル要約・probe grid 警告を更新する (実行時文字列)。</summary>
    public void RenewEdxSummary()
    {
        if (labelEdxSummary is null) return;

        //261105Cl 追加: EDX を計算しないときは空にする (旧: 起動直後は廃止した選択 UI の文言「No channel selected」が残り、
        //チェックを外した後は計算しないチャネルの一覧が残っていた)
        if (checkBoxCalculateEdx is { Checked: false })
        {
            labelEdxSummary.Text = "";
            RenewProbeGridLabel();
            return;
        }

        //260802Cl 変更 (作者指示): 「選択したチャネル」ではなく「これから計算する全チャネル」を並べる
        var names = AvailableEdxChannels.Select(spec => spec.ShortLabel).ToArray();
        labelEdxSummary.Text = names.Length == 0
            ? Loc(en: "No characteristic X-ray available for this crystal", ja: "この結晶で計算できる特性 X 線がありません",
                  de: "Keine charakteristische Röntgenlinie für diesen Kristall verfügbar",
                  fr: "Aucune raie X caractéristique disponible pour ce cristal",
                  es: "Ninguna línea de rayos X característica disponible para este cristal",
                  pt: "Nenhuma linha de raios X característica disponível para este cristal",
                  it: "Nessuna riga X caratteristica disponibile per questo cristallo",
                  ru: "Для этого кристалла нет доступных характеристических линий",
                  zhHans: "该晶体没有可计算的特征 X 射线", zhHant: "該晶體沒有可計算的特徵 X 射線",
                  ko: "이 결정에서 계산할 수 있는 특성 X 선이 없습니다")
            : Loc(en: "{0} map(s): {1}", ja: "{0} 個のマップ: {1}", de: "{0} Karte(n): {1}", fr: "{0} carte(s) : {1}",
                  es: "{0} mapa(s): {1}", pt: "{0} mapa(s): {1}", it: "{0} mappa/e: {1}", ru: "Число карт: {0} ({1})",
                  zhHans: "{0} 张图: {1}", zhHant: "{0} 張圖: {1}", ko: "{0} 개 맵: {1}")
              .Replace("{0}", names.Length.ToString()).Replace("{1}", string.Join(", ", names));

        RenewProbeGridLabel();
    }

    /// <summary>260802Cl 追加 (作者指示): probe grid の読み出しを 1 行で角度分解能の真下に出す。
    /// 分割数は STEM 全般の量 (収束角と角度分解能だけで決まる) なので EDX の有無に関わらず表示し、
    /// 推奨値は EDX を計算するときだけ添える (EDX を使わないなら 48 以上という縛りは無いため)。</summary>
    private void RenewProbeGridLabel()
    {
        if (labelEdxProbeGrid is null) return;
        RenewSquareGridLabel(); // 261219Cl 変更: 行列共有の方法なら、次の予告がこの行を書き換える
        RenewStemMethodForecast(); // 261219Cl 追加: 電圧・収束角・角度分解能・EDX・モードの変更はここを通る
    }

    /// <summary>261219Cl 追加 (RenewProbeGridLabel から分けた): 入射方向別の方法の正方の格子の分割数</summary>
    private void RenewSquareGridLabel()
    {
        var division = StemProbeDivision();
        var edx = checkBoxCalculateEdx is not null && checkBoxCalculateEdx.Checked;
        labelEdxProbeGrid.Text = (edx
            ? Loc(en: "Grid: {0}² (recommended: ≥{1}²)", ja: "グリッド: {0}² (推奨: {1}² 以上)",
                  de: "Gitter: {0}² (empfohlen: ≥{1}²)", fr: "Grille : {0}² (recommandé : ≥{1}²)",
                  es: "Rejilla: {0}² (recomendado: ≥{1}²)", pt: "Grade: {0}² (recomendado: ≥{1}²)",
                  it: "Griglia: {0}² (consigliato: ≥{1}²)", ru: "Сетка: {0}² (рекомендуется: ≥{1}²)",
                  zhHans: "网格: {0}²（建议: ≥{1}²）", zhHant: "格點: {0}²（建議: ≥{1}²）",
                  ko: "그리드: {0}² (권장: {1}² 이상)")
            : Loc(en: "Grid: {0}²", ja: "グリッド: {0}²", de: "Gitter: {0}²", fr: "Grille : {0}²",
                  es: "Rejilla: {0}²", pt: "Grade: {0}²", it: "Griglia: {0}²", ru: "Сетка: {0}²",
                  zhHans: "网格: {0}²", zhHant: "格點: {0}²", ko: "그리드: {0}²"))
            .Replace("{0}", division.ToString())
            .Replace("{1}", StemIonizationRequest.RecommendedProbeDivision.ToString());
        labelEdxProbeGrid.ForeColor = edx && division < StemIonizationRequest.RecommendedProbeDivision
            ? Color.DarkOrange : SystemColors.ControlText;
    }

    /// <summary>261219Cl 追加: 計算の方法・HOLZ の層が変わったとき</summary>
    private void StemMethod_Changed(object sender, EventArgs e)
    {
        if (sender == comboBoxStemMethod) ClearUnusableStemSettings();
        RenewStemMethodForecast();
    }

    /// <summary>261219Cl 追加: 『弾性散乱角の上限』の値か『自動』が変わったとき。自動の間の値の変化は、予告が書き込む表示なので何もしない</summary>
    private void StemElasticLimit_Changed(object sender, EventArgs e)
    {
        numericBoxStemElasticLimit.ReadOnly = checkBoxStemElasticLimitAuto.Checked;
        if (sender == checkBoxStemElasticLimitAuto || !checkBoxStemElasticLimitAuto.Checked) RenewStemMethodForecast();
    }

    /// <summary>261220Cl 追加 (RenewStemMethodForecast から分けた): 今の条件で STEM をどの方法で計算するかの予測。条件の誤り (角度の刻みが収束角より大きいなど) は、例外にせずに error で返す (表示だけの予測なので、画面の操作は止めない)</summary>
    private StemMethodForecast ForecastStem(out string error)
    {
        error = ""; var crystal = FormMain.Crystal;
        try
        {
            return crystal.Bethe.ForecastStemMethod(StemOptions(), AccVol, crystal.RotationMatrix, STEM_ConvergenceAngle, ThicknessArray.Length * DefocusArray.Length, ImageSize.Width * ImageSize.Height,
                thread: STEM_Thread, edxChannels: EdxEnabled ? AvailableEdxChannels.Length : 0, tdsKernel: STEM_TdsKernel, conventionalBasis: STEM_HolzBothSides != null); // 261220Cl 変更: 旧 edx: EdxEnabled
        }
        catch (Exception ex) { error = ex.Message.Split('\r', '\n')[0]; return null; }
    }

    /// <summary>261219Cl 追加: 今の条件で STEM をどの方法で計算するかを、計算せずに調べて 1 行で出す (行列共有の方法が使えないときは理由も)。
    /// 使わない入力欄は隠す (作者の判断 12-19: 行列共有の方法では「回折波の数」を「弾性散乱角の上限」に入れ替える。TDS のスライス厚と HOLZ の層も同じ)</summary>
    private void RenewStemMethodForecast()
    {
        if (labelStemForecast is null || numericBoxNumOfBlochWave is null || FormMain?.Crystal is not { } crystal) return;
        if (comboBoxStemMethod.SelectedIndex < 0) { comboBoxStemMethod.SelectedIndex = 0; return; } // 初期値 = Auto (選ぶとここへ戻ってくる)
        if (comboBoxStemHolzLayers.SelectedIndex < 0) { comboBoxStemHolzLayers.SelectedIndex = 0; return; } // 同上 (自動)
        labelStemStaticLattice.Visible = crystal.Atoms.Length > 0 && crystal.IsStaticLattice; // 261220Cl 追加 (作者の決定 12-20): 有効な原子変位パラメータがない結晶では TDS が 0 になることを知らせる
        numericBoxStemElasticLimit.Minimum = Ceiling(numericBoxSTEM_ConvergenceAngle.Value * 10) / 10; // 上限は収束の円より内側にはできない
        string error = ""; var forecast = ImageMode == ImageModes.STEM ? ForecastStem(out error) : null; // 261220Cl 変更: 予測を ForecastStem へ移した (計算開始前の EDX の確認と共有)
        if (error != "") labelStemForecast.Text = error;
        // 使う入力欄だけを出す。自動で入射方向別の方法になるときも、行列共有の方法の設定を変えれば使えるようになる理由 (次元・メモリ・HOLZ) なら、その設定を残す
        var stem = ImageMode == ImageModes.STEM;
        groupBoxDiffractedWaves.Visible = numericBoxSTEM_SliceThicknessForInelastic.Visible = !stem || STEM_Method != StemMethod.Coset && forecast?.Method != StemMethod.Coset;
        labelStemHolzLayers.Visible = comboBoxStemHolzLayers.Visible = flowLayoutPanelStemElasticLimit.Visible = STEM_Method == StemMethod.Coset
            || STEM_Method == StemMethod.Auto && (forecast is null || forecast.Method == StemMethod.Coset || forecast.Obstacle is StemCosetObstacle.HolzOffGrid or StemCosetObstacle.TooManyBeams or StemCosetObstacle.Memory);
        if (displayedStemResult is null) RenewStemBasisLabels(); // 261220Cl 追加: 計算の前の「環へ届く弾性」の行は、方法の見通しが変わるたびに出し入れする
        if (forecast is null) return;
        if (forecast.Method == StemMethod.Coset) // 261219Cl 追加: 正方の格子の分割数の代わりに、逆格子にそろえた格子の入射方向の数と刻みを出す
        {
            labelEdxProbeGrid.ForeColor = SystemColors.ControlText;
            labelEdxProbeGrid.Text = Loc(en: "{0} incident directions, step {1} mrad", ja: "入射方向 {0} 個 (刻み {1} mrad)", de: "{0} Einfallsrichtungen, Schritt {1} mrad", fr: "{0} directions incidentes, pas {1} mrad",
                    es: "{0} direcciones incidentes, paso {1} mrad", pt: "{0} direções incidentes, passo {1} mrad", it: "{0} direzioni incidenti, passo {1} mrad", ru: "Направлений падения: {0}, шаг {1} мрад",
                    zhHans: "入射方向 {0} 个（步长 {1} mrad）", zhHant: "入射方向 {0} 個（步長 {1} mrad）", ko: "입사 방향 {0}개 (간격 {1} mrad)")
                .Replace("{0}", forecast.IncidentCount.ToString("#,0")).Replace("{1}", $"{forecast.AngularStep * 1000:0.###}");
        }
        else RenewSquareGridLabel();
        if (forecast.Method == StemMethod.Coset && checkBoxStemElasticLimitAuto.Checked) numericBoxStemElasticLimit.Value = Round(forecast.ElasticMaxAngle * 1000, 1); // 自動で使う値

        var unavailable = STEM_Method == StemMethod.Coset && forecast.Method != StemMethod.Coset;
        labelStemForecast.ForeColor = unavailable ? Color.DarkOrange : SystemColors.ControlText;
        if (forecast.Method == StemMethod.Coset)
            labelStemForecast.Text = Loc(en: "→ Shared matrix: up to {0} matrices, dimension about {1} (HOLZ layers: {2})", ja: "→ 行列共有: 行列 最大 {0} 個、次元 約 {1} (HOLZ の最高次数 {2})",
                    de: "→ Gemeinsame Matrix: bis zu {0} Matrizen, Dimension etwa {1} (HOLZ-Schichten: {2})", fr: "→ Matrice commune : jusqu'à {0} matrices, dimension environ {1} (couches HOLZ : {2})",
                    es: "→ Matriz común: hasta {0} matrices, dimensión aproximada {1} (capas HOLZ: {2})", pt: "→ Matriz comum: até {0} matrizes, dimensão cerca de {1} (camadas HOLZ: {2})",
                    it: "→ Matrice comune: fino a {0} matrici, dimensione circa {1} (strati HOLZ: {2})", ru: "→ Общая матрица: матриц до {0}, размерность около {1} (слоёв HOLZ: {2})",
                    zhHans: "→ 共享矩阵: 矩阵最多 {0} 个，维数约 {1}（HOLZ 层数 {2}）", zhHant: "→ 共用矩陣: 矩陣最多 {0} 個，維數約 {1}（HOLZ 層數 {2}）", ko: "→ 행렬 공유: 행렬 최대 {0}개, 차원 약 {1} (HOLZ 층 수 {2})")
                .Replace("{0}", forecast.Matrices.ToString()).Replace("{1}", forecast.Dimension.ToString()).Replace("{2}", forecast.HolzLayers.ToString())
                + (STEM_DetectorOuterAngle <= forecast.ElasticMaxAngle ? "" : Environment.NewLine + (STEM_DetectorInnerAngle > forecast.ElasticMaxAngle // 検出器が弾性の上限の外まで広がるとき
                    ? Loc(en: "Detector beyond the elastic limit: thermal diffuse scattering only", ja: "検出範囲が弾性散乱角の上限より外にあるため、熱散漫散乱だけの像です", de: "Detektor jenseits der elastischen Grenze: nur thermisch diffuse Streuung",
                        fr: "Détecteur au-delà de la limite élastique : diffusion thermique diffuse seule", es: "Detector más allá del límite elástico: solo dispersión difusa térmica", pt: "Detector além do limite elástico: apenas espalhamento difuso térmico",
                        it: "Rivelatore oltre il limite elastico: solo diffusione termica diffusa", ru: "Детектор за пределом упругого рассеяния: только тепловое диффузное", zhHans: "探测器在弹性上限之外：像只含热漫散射", zhHant: "偵測器在彈性上限之外：像只含熱漫散射", ko: "검출기가 탄성 상한 바깥에 있어 열 확산 산란만의 상입니다")
                    : Loc(en: "Elastic scattering beyond {0} mrad is left out on this detector", ja: "{0} mrad より高角の弾性散乱は、この検出器の信号に含まれません", de: "Elastische Streuung jenseits von {0} mrad fehlt auf diesem Detektor",
                        fr: "La diffusion élastique au-delà de {0} mrad manque sur ce détecteur", es: "En este detector falta la dispersión elástica más allá de {0} mrad", pt: "Neste detector falta o espalhamento elástico além de {0} mrad",
                        it: "Su questo rivelatore manca la diffusione elastica oltre {0} mrad", ru: "Упругое рассеяние за {0} мрад на этом детекторе не учтено", zhHans: "探测器上 {0} mrad 以外的弹性散射未计入", zhHant: "偵測器上 {0} mrad 以外的彈性散射未計入", ko: "검출기의 {0} mrad 바깥 탄성 산란은 들어가지 않음")
                        .Replace("{0}", $"{forecast.ElasticMaxAngle * 1000:f0}")));
        else if (forecast.Obstacle == StemCosetObstacle.None)
            labelStemForecast.Text = Loc(en: "→ Per direction", ja: "→ 入射方向別", de: "→ Je Richtung", fr: "→ Par direction", es: "→ Por dirección", pt: "→ Por direção",
                it: "→ Per direzione", ru: "→ По направлениям", zhHans: "→ 逐入射方向", zhHant: "→ 逐入射方向", ko: "→ 입사 방향별");
        else
            labelStemForecast.Text = (unavailable
                    ? Loc(en: "Shared matrix cannot be used: {0}", ja: "行列共有は使えません: {0}", de: "Gemeinsame Matrix nicht möglich: {0}", fr: "Matrice commune impossible : {0}",
                        es: "No se puede usar la matriz común: {0}", pt: "Não é possível usar a matriz comum: {0}", it: "Matrice comune non utilizzabile: {0}",
                        ru: "Общая матрица недоступна: {0}", zhHans: "无法使用共享矩阵: {0}", zhHant: "無法使用共用矩陣: {0}", ko: "행렬 공유를 사용할 수 없음: {0}")
                    // 261220Cl 変更 (作者の指摘): 方法と理由の区別が付くように (旧: "→ 入射方向別: {0}" など)
                    : Loc(en: "→ Per direction (reason: {0})", ja: "→ 入射方向別 (理由: {0})", de: "→ Je Richtung (Grund: {0})", fr: "→ Par direction (raison : {0})", es: "→ Por dirección (motivo: {0})", pt: "→ Por direção (motivo: {0})",
                        it: "→ Per direzione (motivo: {0})", ru: "→ По направлениям (причина: {0})", zhHans: "→ 逐入射方向（原因：{0}）", zhHant: "→ 逐入射方向（原因：{0}）", ko: "→ 입사 방향별 (이유: {0})"))
                .Replace("{0}", forecast.Obstacle switch
                {
                    StemCosetObstacle.NotZoneAxis => Loc(en: "the beam is not along a low-index zone axis", ja: "入射が指数の低い晶帯軸に平行でない",
                        de: "Strahl nicht entlang einer niedrig indizierten Zonenachse", fr: "faisceau non parallèle à un axe de zone de bas indices", es: "el haz no es paralelo a un eje de zona de índices bajos",
                        pt: "o feixe não é paralelo a um eixo de zona de índices baixos", it: "il fascio non è parallelo a un asse di zona a indici bassi", ru: "пучок не направлен вдоль оси зоны с малыми индексами",
                        zhHans: "入射束不平行于低指数晶带轴", zhHant: "入射束不平行於低指數晶帶軸", ko: "입사 빔이 저지수 정대축에 평행하지 않음"),
                    StemCosetObstacle.HolzOffGrid => Loc(en: "HOLZ does not fit the direction grid (0 HOLZ layers can be used)", ja: "この晶帯軸では HOLZ を含めた計算に使えない (HOLZ の最高次数 0 なら使える)",
                        de: "HOLZ passt nicht auf das Richtungsgitter (mit 0 HOLZ-Schichten möglich)", fr: "les HOLZ ne tombent pas sur la grille de directions (possible avec 0 couche HOLZ)",
                        es: "las HOLZ no coinciden con la malla de direcciones (posible con 0 capas HOLZ)", pt: "as HOLZ não coincidem com a malha de direções (possível com 0 camadas HOLZ)",
                        it: "le HOLZ non cadono sulla griglia delle direzioni (possibile con 0 strati HOLZ)", ru: "HOLZ не попадают на сетку направлений (возможно при 0 слоёв HOLZ)",
                        zhHans: "HOLZ 不落在方向网格上（HOLZ 层数为 0 时可用）", zhHant: "HOLZ 不落在方向格點上（HOLZ 層數為 0 時可用）", ko: "HOLZ가 방향 격자에 놓이지 않음 (HOLZ 층 수 0이면 사용 가능)"),
                    StemCosetObstacle.AnisotropicDisplacement => Loc(en: "anisotropic displacement parameters", ja: "異方性の原子変位パラメータ", de: "anisotrope Auslenkungsparameter",
                        fr: "paramètres de déplacement anisotropes", es: "parámetros de desplazamiento anisotrópicos", pt: "parâmetros de deslocamento anisotrópicos", it: "parametri di spostamento anisotropi",
                        ru: "анизотропные параметры смещения", zhHans: "各向异性原子位移参数", zhHant: "各向異性原子位移參數", ko: "비등방성 원자 변위 파라미터"),
                    StemCosetObstacle.TooManyBeams => Loc(en: "the matrices would be too large (large cell)", ja: "行列の次元が大きすぎる (単位胞が大きい)", de: "Matrizen zu groß (große Zelle)", fr: "matrices trop grandes (grande maille)",
                        es: "matrices demasiado grandes (celda grande)", pt: "matrizes grandes demais (célula grande)", it: "matrici troppo grandi (cella grande)", ru: "слишком большие матрицы (большая ячейка)",
                        zhHans: "矩阵维数过大（晶胞较大）", zhHant: "矩陣維數過大（晶胞較大）", ko: "행렬 차원이 너무 큼 (큰 단위포)"),
                    StemCosetObstacle.Memory => Loc(en: "not enough memory", ja: "メモリが足りない", de: "nicht genug Speicher", fr: "mémoire insuffisante", es: "memoria insuficiente", pt: "memória insuficiente",
                        it: "memoria insufficiente", ru: "недостаточно памяти", zhHans: "内存不足", zhHant: "記憶體不足", ko: "메모리 부족"),
                    _ => forecast.Reason, // まれな理由は英語のまま
                });
        // 261220Cl 追加 (codex2 a50 D-2): 入射方向別の EDX は、回折波の数の不足が STEM 像より大きく出る (48 分割の表示は角度の細かさで、これとは別)
        if (EdxEnabled && forecast.Method != StemMethod.Coset && !unavailable)
            labelStemForecast.Text += Environment.NewLine + Loc(en: "EDX: check the convergence with more diffracted waves", ja: "EDX は、回折波の数を増やして収束を確かめてください", de: "EDX: Konvergenz mit mehr gebeugten Wellen prüfen",
                fr: "EDX : vérifiez la convergence avec plus d'ondes diffractées", es: "EDX: compruebe la convergencia con más ondas difractadas", pt: "EDX: verifique a convergência com mais ondas difratadas",
                it: "EDX: verificare la convergenza con più onde diffratte", ru: "EDX: проверьте сходимость, увеличив число дифрагированных волн", zhHans: "EDX：请增加衍射波数并确认收敛", zhHant: "EDX：請增加繞射波數並確認收斂", ko: "EDX: 회절파 수를 늘려 수렴을 확인하세요");
    }

    /// <summary>261219Cl 追加: 画面の条件から作る STEM の計算の方法の指定 (計算と予測で共通)</summary>
    private StemCalculationOptions StemOptions() => new()
    {
        Method = STEM_Method,
        AngularStep = STEM_AngularResolution,
        HolzLayers = STEM_HolzLayers < 0 ? null : STEM_HolzLayers,
        PMax = STEM_ElasticLimit > 0 ? Sin(STEM_ElasticLimit) / UniversalConstants.Convert.EnergyToElectronWaveLength(AccVol) : double.NaN,
    };

    /// <summary>261210Cl 追加 (作者の判断 (1)、12-10): 『STEM オプション』の末尾に、表示中の STEM の像で使ったビームの基底を 2 行で出す
    /// (本数と HOLZ の層ごとの内訳・中心が検出の環に入る弾性のビームの数)。計算の前は「—」。詳しい内訳は状態の欄のツールチップとマクロ STEM.BasisSummary()</summary>
    private void RenewStemBasisLabels()
    {
        if (labelStemBasis is null || labelStemRingBeams is null) return;
        var basis = displayedStemResult?.Basis;
        if (displayedStemResult?.Coset is { } coset) // 261219Cl 追加: 行列共有の方法の像
        {
            labelStemBasis.Text = Loc(en: "Used: {0} matrices, dimension up to {1} (HOLZ layers: {2}, elastic to {3} mrad)", ja: "計算した行列 {0} 個、次元 最大 {1} (HOLZ の最高次数 {2}、弾性 {3} mrad まで)",
                    de: "Verwendet: {0} Matrizen, Dimension bis {1} (HOLZ-Schichten: {2}, elastisch bis {3} mrad)", fr: "Utilisé : {0} matrices, dimension jusqu'à {1} (couches HOLZ : {2}, élastique jusqu'à {3} mrad)",
                    es: "Usado: {0} matrices, dimensión hasta {1} (capas HOLZ: {2}, elástica hasta {3} mrad)", pt: "Usado: {0} matrizes, dimensão até {1} (camadas HOLZ: {2}, elástico até {3} mrad)",
                    it: "Usato: {0} matrici, dimensione fino a {1} (strati HOLZ: {2}, elastica fino a {3} mrad)", ru: "Использовано: матриц {0}, размерность до {1} (слоёв HOLZ: {2}, упругое до {3} мрад)",
                    zhHans: "已计算: 矩阵 {0} 个，维数最大 {1}（HOLZ 层数 {2}，弹性到 {3} mrad）", zhHant: "已計算: 矩陣 {0} 個，維數最大 {1}（HOLZ 層數 {2}，彈性到 {3} mrad）", ko: "계산한 행렬 {0}개, 차원 최대 {1} (HOLZ 층 수 {2}, 탄성 {3} mrad까지)")
                .Replace("{0}", coset.EigenCount.ToString()).Replace("{1}", coset.MatrixMax.ToString()).Replace("{2}", coset.HolzLayers.ToString()).Replace("{3}", $"{coset.ElasticMaxAngle * 1e3:f0}");
            labelStemRingBeams.Visible = !double.IsNaN(coset.MissingFolzAngle);
            labelStemRingBeams.Text = (coset.FolzPartlyIncluded // 環の一部は入っているとき (codex2 a20 §2-3)
                ? Loc(en: "The HOLZ ring (up to {0} mrad) is not fully included", ja: "HOLZ リング ({0} mrad まで) の一部が計算に含まれていません", de: "Der HOLZ-Ring (bis {0} mrad) ist nicht vollständig enthalten", fr: "L'anneau HOLZ (jusqu'à {0} mrad) n'est pas entièrement inclus",
                    es: "El anillo HOLZ (hasta {0} mrad) no está incluido por completo", pt: "O anel HOLZ (até {0} mrad) não está totalmente incluído", it: "L'anello HOLZ (fino a {0} mrad) non è incluso per intero", ru: "Кольцо HOLZ (до {0} мрад) учтено не полностью",
                    zhHans: "HOLZ 环（到 {0} mrad）未完全计入", zhHant: "HOLZ 環（到 {0} mrad）未完全計入", ko: "HOLZ 고리({0} mrad까지)가 완전히 포함되지는 않음")
                : Loc(en: "The HOLZ ring at {0} mrad is not included", ja: "{0} mrad の HOLZ リングは計算に含まれていません", de: "Der HOLZ-Ring bei {0} mrad ist nicht enthalten",
                    fr: "L'anneau HOLZ à {0} mrad n'est pas inclus", es: "El anillo HOLZ a {0} mrad no está incluido", pt: "O anel HOLZ a {0} mrad não está incluído", it: "L'anello HOLZ a {0} mrad non è incluso",
                    ru: "Кольцо HOLZ при {0} мрад не учтено", zhHans: "未计入 {0} mrad 处的 HOLZ 环", zhHant: "未計入 {0} mrad 處的 HOLZ 環", ko: "{0} mrad의 HOLZ 고리는 포함되지 않음"))
                .Replace("{0}", $"{coset.MissingFolzAngle * 1e3:f0}");
            labelStemRingBeams.ForeColor = Color.DarkOrange;
            var cosetTip = Loc(
                en: "The basis used for the displayed STEM image (Shared matrix): the number of matrices solved, and their largest dimension, which is the number of beams in one matrix. Elastic scattering beyond the angle given here is not in the image; thermal diffuse scattering is included over the whole detector. An orange line means that a HOLZ ring that may be strong, because thermal vibrations are weak, is not, or only partly, in the basis; low-angle intensities of thick specimens may then be several percent too high. For details, point to the status bar or use the macro STEM.BasisSummary().",
                ja: "表示中の STEM 像の計算条件です (行列共有)。計算した行列の個数と、その次元 (1 つの行列に含まれる回折波の数) の最大値を示します。「弾性」の角度より高角の弾性散乱は像に含まれません。熱散漫散乱は検出器の全範囲で計算しています。オレンジ色の行は、熱振動が弱いために強く現れる可能性のある HOLZ リングの全体または一部が、計算に含まれていないことを示します。この場合、厚い試料では低角の強度が数 % 大きめに計算されることがあります。詳しい内訳は、ステータスバーにマウスポインターを合わせるか、マクロの STEM.BasisSummary() で確認できます。",
                de: "Die Basis des angezeigten STEM-Bildes (Gemeinsame Matrix): die Anzahl der gelösten Matrizen und ihre größte Dimension, also die Anzahl der Strahlen in einer Matrix. Elastische Streuung jenseits des angegebenen Winkels fehlt im Bild; thermisch diffuse Streuung ist über den ganzen Detektor enthalten. Eine orange Zeile bedeutet, dass ein HOLZ-Ring, der bei schwacher Wärmebewegung stark sein kann, ganz oder teilweise außerhalb der Basis liegt; die Intensitäten dicker Proben bei kleinen Winkeln können dann um einige Prozent zu hoch sein. Einzelheiten zeigt die Statusleiste beim Daraufzeigen oder das Makro STEM.BasisSummary().",
                fr: "Base utilisée pour l'image STEM affichée (Matrice commune) : le nombre de matrices résolues et leur plus grande dimension, c'est-à-dire le nombre de faisceaux dans une matrice. La diffusion élastique au-delà de l'angle indiqué n'est pas dans l'image ; la diffusion thermique diffuse est incluse sur tout le détecteur. Une ligne orange signale qu'un anneau HOLZ, qui peut être intense quand l'agitation thermique est faible, se trouve en tout ou en partie hors de la base ; les intensités à bas angle des échantillons épais peuvent alors être surestimées de quelques pour cent. Pour le détail, survolez la barre d'état ou utilisez la macro STEM.BasisSummary().",
                es: "Base usada para la imagen STEM mostrada (Matriz común): el número de matrices resueltas y su mayor dimensión, es decir, el número de haces en una matriz. La dispersión elástica más allá del ángulo indicado no está en la imagen; la dispersión difusa térmica se incluye en todo el detector. Una línea naranja indica que un anillo HOLZ, que puede ser intenso cuando la vibración térmica es débil, queda total o parcialmente fuera de la base; en muestras gruesas, las intensidades a ángulos bajos pueden sobrestimarse entonces en un pequeño porcentaje. Para más detalles, sitúe el puntero sobre la barra de estado o use la macro STEM.BasisSummary().",
                pt: "Base usada na imagem STEM exibida (Matriz comum): o número de matrizes resolvidas e a sua maior dimensão, isto é, o número de feixes numa matriz. O espalhamento elástico além do ângulo indicado não está na imagem; o espalhamento difuso térmico é incluído em todo o detector. Uma linha laranja indica que um anel HOLZ, que pode ser intenso quando a vibração térmica é fraca, está total ou parcialmente fora da base; as intensidades em baixo ângulo de amostras espessas podem então ficar alguns por cento altas. Para detalhes, aponte para a barra de status ou use a macro STEM.BasisSummary().",
                it: "Base usata per l'immagine STEM visualizzata (Matrice comune): il numero di matrici risolte e la loro dimensione massima, cioè il numero di fasci in una matrice. La diffusione elastica oltre l'angolo indicato non è nell'immagine; la diffusione termica diffusa è inclusa su tutto il rivelatore. Una riga arancione segnala che un anello HOLZ, che può essere intenso quando la vibrazione termica è debole, è in tutto o in parte fuori dalla base; le intensità a basso angolo di campioni spessi possono allora risultare di qualche percento troppo alte. Per i dettagli puntare sulla barra di stato o usare la macro STEM.BasisSummary().",
                ru: "Базис показанного STEM-изображения (Общая матрица): число решённых матриц и их наибольшая размерность, то есть число пучков в одной матрице. Упругое рассеяние за указанным углом в изображение не входит; тепловое диффузное рассеяние учтено по всему детектору. Оранжевая строка означает, что вне базиса полностью или частично лежит кольцо HOLZ, которое может быть сильным при слабых тепловых колебаниях; тогда малоугловые интенсивности толстых образцов могут быть завышены на несколько процентов. Подробности — при наведении на строку состояния или в макросе STEM.BasisSummary().",
                zhHans: "计算当前显示的 STEM 像所用的基组（共享矩阵）：求解的矩阵个数及其最大维数（一个矩阵所含的束数）。超出所示角度的弹性散射不在像中；热漫散射在整个探测器范围内都已计入。橙色的行表示有一个 HOLZ 环全部或部分在基组之外，热振动较弱时该环可能很强，此时厚试样的低角强度可能偏高百分之几。详细内容可将鼠标移到状态栏查看，或用宏 STEM.BasisSummary() 读取。",
                zhHant: "計算目前顯示的 STEM 像所用的基組（共用矩陣）：求解的矩陣個數及其最大維數（一個矩陣所含的束數）。超出所示角度的彈性散射不在像中；熱漫散射在整個偵測器範圍內都已計入。橙色的行表示有一個 HOLZ 環全部或部分在基組之外，熱振動較弱時該環可能很強，此時厚試樣的低角強度可能偏高百分之幾。詳細內容可將滑鼠移到狀態列查看，或用巨集 STEM.BasisSummary() 讀取。",
                ko: "표시 중인 STEM 상의 계산에 사용한 기저입니다(행렬 공유). 푼 행렬의 개수와 그 최대 차원(한 행렬에 들어가는 빔의 수)을 나타냅니다. 표시된 각도보다 바깥의 탄성 산란은 상에 들어 있지 않으며, 열 확산 산란은 검출기 전체에 포함됩니다. 주황색 줄은 열진동이 약해 강하게 나타날 수 있는 HOLZ 고리의 전부 또는 일부가 기저 밖에 있음을 뜻하며, 이때 두꺼운 시료의 저각 강도가 몇 % 크게 나올 수 있습니다. 자세한 내역은 아래 상태 표시줄에 마우스를 올리거나 매크로 STEM.BasisSummary()로 볼 수 있습니다.");
            toolTip.SetToolTip(labelStemBasis, cosetTip);
            toolTip.SetToolTip(labelStemRingBeams, cosetTip);
            return;
        }
        labelStemRingBeams.Visible = basis is not null || groupBoxDiffractedWaves.Visible; // 261219Cl 追加: 計算の前の「環へ届く弾性」は、入射方向別の方法になるときだけ
        if (basis is null)
        {
            labelStemBasis.Text = Loc(en: "Basis used: —", ja: "計算に使った回折波: —", de: "Verwendete Basis: —", fr: "Base utilisée : —",
                es: "Base usada: —", pt: "Base usada: —", it: "Base usata: —", ru: "Использованный базис: —",
                zhHans: "所用基组: —", zhHant: "所用基組: —", ko: "사용한 기저: —");
            labelStemRingBeams.Text = Loc(en: "Elastic beams in the ring: —", ja: "検出範囲内の回折波: —", de: "Elastische Strahlen im Ring: —",
                fr: "Faisceaux élastiques dans l'anneau : —", es: "Haces elásticos en el anillo: —", pt: "Feixes elásticos no anel: —",
                it: "Fasci elastici nell'anello: —", ru: "Упругие пучки в кольце: —", zhHans: "落在环内的弹性束: —",
                zhHant: "落在環內的彈性束: —", ko: "고리에 들어가는 탄성 빔: —");
        }
        else
        {
            var layers = basis.ZoneAxis is null
                ? Loc(en: "off zone axis", ja: "晶帯軸から外れている", de: "abseits der Zonenachse", fr: "hors axe de zone", es: "fuera del eje de zona",
                      pt: "fora do eixo de zona", it: "fuori asse di zona", ru: "вне оси зоны", zhHans: "偏离晶带轴", zhHant: "偏離晶帶軸", ko: "정대축에서 벗어남")
                : basis.LayerText;
            labelStemBasis.Text = Loc(en: "Basis used: {0} beams ({1})", ja: "計算に使った回折波: {0} 本 ({1})", de: "Verwendete Basis: {0} Strahlen ({1})",
                    fr: "Base utilisée : {0} faisceaux ({1})", es: "Base usada: {0} haces ({1})", pt: "Base usada: {0} feixes ({1})",
                    it: "Base usata: {0} fasci ({1})", ru: "Использованный базис, пучков: {0} ({1})", zhHans: "所用基组: {0} 个衍射束（{1}）",
                    zhHant: "所用基組: {0} 個繞射束（{1}）", ko: "사용한 기저: 빔 {0}개 ({1})")
                .Replace("{0}", basis.BeamCount.ToString()).Replace("{1}", layers)
                // + (basis.HolzBothSides ? Loc(en: ", HOLZ both sides", ja: "、HOLZ 両側", de: ", HOLZ beidseitig", fr: ", HOLZ des deux côtés", // 261211Cl 変更前 (3 行)
                //     es: ", HOLZ en ambos lados", pt: ", HOLZ dos dois lados", it: ", HOLZ su entrambi i lati", ru: ", HOLZ с обеих сторон",
                //     zhHans: "，HOLZ 双侧", zhHant: "，HOLZ 雙側", ko: ", HOLZ 양쪽") : "")
                + (!basis.HolzBothSides ? Loc(en: ", HOLZ one side", ja: "、HOLZ 片側", de: ", HOLZ einseitig", fr: ", HOLZ d'un seul côté", // 261211Cl 変更 (作者の判断 12-11): 既定が両側になったので、片側のときだけ句を足す
                    es: ", HOLZ en un solo lado", pt: ", HOLZ de um só lado", it: ", HOLZ su un solo lato", ru: ", HOLZ с одной стороны",
                    zhHans: "，HOLZ 单侧", zhHant: "，HOLZ 單側", ko: ", HOLZ 한쪽") : "")
                + (basis.TdsKernel == StemTdsKernel.Midpoint ? Loc(en: ", TDS kernel: midpoint", ja: "、TDS の核: 中点", de: ", TDS-Kern: Mittelpunkt",
                    fr: ", noyau TDS : point milieu", es: ", núcleo TDS: punto medio", pt: ", núcleo TDS: ponto médio", it: ", nucleo TDS: punto medio",
                    ru: ", ядро TDS: средняя точка", zhHans: "，TDS 核: 中点", zhHant: "，TDS 核: 中點", ko: ", TDS 커널: 중점") : "");
            labelStemRingBeams.Text = (basis.RingHolzBeams >= 0
                    ? Loc(en: "Elastic beams in the ring: {0} (HOLZ {1})", ja: "検出範囲内の回折波: {0} 本 (うち HOLZ {1} 本)",
                        de: "Elastische Strahlen im Ring: {0} (HOLZ {1})", fr: "Faisceaux élastiques dans l'anneau : {0} (HOLZ {1})",
                        es: "Haces elásticos en el anillo: {0} (HOLZ {1})", pt: "Feixes elásticos no anel: {0} (HOLZ {1})",
                        it: "Fasci elastici nell'anello: {0} (HOLZ {1})", ru: "Упругие пучки в кольце: {0} (HOLZ {1})",
                        zhHans: "落在环内的弹性束: {0}（其中 HOLZ {1}）", zhHant: "落在環內的彈性束: {0}（其中 HOLZ {1}）",
                        ko: "고리에 들어가는 탄성 빔: {0}개 (HOLZ {1}개)")
                    : Loc(en: "Elastic beams in the ring: {0}", ja: "検出範囲内の回折波: {0} 本", de: "Elastische Strahlen im Ring: {0}",
                        fr: "Faisceaux élastiques dans l'anneau : {0}", es: "Haces elásticos en el anillo: {0}", pt: "Feixes elásticos no anel: {0}",
                        it: "Fasci elastici nell'anello: {0}", ru: "Упругие пучки в кольце: {0}", zhHans: "落在环内的弹性束: {0}",
                        zhHant: "落在環內的彈性束: {0}", ko: "고리에 들어가는 탄성 빔: {0}개"))
                .Replace("{0}", basis.RingBeams.ToString()).Replace("{1}", basis.RingHolzBeams.ToString());
            // 261211Cl 追加 (作者の判断 12-11「開示を先に」): 検出器に届く最も低い HOLZ の環 (出口の角の範囲) と、その帯が基底に入っている数。帯の半分に満たないときは橙で示す (2・3 行目は同じラベル)
            if (basis.HolzRing is { } holzRing)
                labelStemRingBeams.Text += Environment.NewLine + Loc(en: "HOLZ ring {0} mrad (l={1}): {2} of {3} band beams", ja: "HOLZ リング {0} mrad (l={1}): 対象 {3} 本中 {2} 本を計算",
                        de: "HOLZ-Ring {0} mrad (l={1}): {2} von {3} Bandstrahlen", fr: "Anneau HOLZ {0} mrad (l={1}) : {2} des {3} faisceaux de la bande",
                        es: "Anillo HOLZ {0} mrad (l={1}): {2} de {3} haces de la banda", pt: "Anel HOLZ {0} mrad (l={1}): {2} de {3} feixes da faixa",
                        it: "Anello HOLZ {0} mrad (l={1}): {2} di {3} fasci della banda", ru: "Кольцо HOLZ {0} мрад (l={1}): {2} из {3} пучков полосы",
                        zhHans: "HOLZ 环 {0} mrad（l={1}）: 环带 {3} 个束中的 {2} 个", zhHant: "HOLZ 環 {0} mrad（l={1}）: 環帶 {3} 個束中的 {2} 個",
                        ko: "HOLZ 고리 {0} mrad (l={1}): 띠의 빔 {3}개 중 {2}개")
                    .Replace("{0}", $"{holzRing.Angle * 1e3:f0}–{holzRing.AngleMax * 1e3:f0}").Replace("{1}", holzRing.L.ToString())
                    .Replace("{2}", holzRing.InBasis.ToString()).Replace("{3}", (holzRing.Estimated ? "~" : "") + holzRing.BandBeams.ToString());
        }
        labelStemRingBeams.ForeColor = basis?.HolzRingUndercovered == true ? Color.DarkOrange : SystemColors.ControlText; // 261211Cl 追加
        var tip = Loc(
            en: "The beam basis used for the displayed STEM image. l is the Laue-zone layer of each beam with respect to the zone axis (positive on the Ewald-sphere side, where the HOLZ ring appears), followed by the number of beams in each layer. The second line counts the elastic beams whose centers fall inside the detector ring. After the calculation, point to the status bar for the full breakdown, or use the macro STEM.BasisSummary().",
            ja: "表示中の STEM 像の計算に使った回折波の内訳です。l は各回折波が属するラウエ帯の番号 (HOLZ リングが現れる、エワルド球側が正) で、続く数はそのラウエ帯の回折波の本数です。2 行目は、ディスクの中心が検出範囲に入る回折波の本数です。詳しい内訳は、計算後にステータスバーにマウスポインターを合わせると表示されます (マクロの STEM.BasisSummary() でも確認できます)。",
            de: "Die Strahlbasis, mit der das angezeigte STEM-Bild berechnet wurde. l ist die Laue-Zonen-Schicht jedes Strahls bezüglich der Zonenachse (positiv auf der Seite der Ewald-Kugel, wo der HOLZ-Ring erscheint), gefolgt von der Anzahl der Strahlen je Schicht. Die zweite Zeile zählt die elastischen Strahlen, deren Mitte im Detektorring liegt. Nach der Berechnung erscheint die vollständige Aufschlüsselung beim Zeigen auf die Statusleiste; das Makro STEM.BasisSummary() liefert sie ebenfalls.",
            fr: "Base de faisceaux utilisée pour l'image STEM affichée. l est la couche de zone de Laue de chaque faisceau par rapport à l'axe de zone (positive du côté de la sphère d'Ewald, où apparaît l'anneau HOLZ), suivie du nombre de faisceaux par couche. La deuxième ligne compte les faisceaux élastiques dont le centre tombe dans l'anneau du détecteur. Après le calcul, survolez la barre d'état pour le détail complet, ou utilisez la macro STEM.BasisSummary().",
            es: "Base de haces usada para la imagen STEM mostrada. l es la capa de zona de Laue de cada haz respecto al eje de zona (positiva en el lado de la esfera de Ewald, donde aparece el anillo HOLZ), seguida del número de haces por capa. La segunda línea cuenta los haces elásticos cuyo centro cae dentro del anillo del detector. Tras el cálculo, sitúe el puntero sobre la barra de estado para ver el desglose completo, o use la macro STEM.BasisSummary().",
            pt: "Base de feixes usada na imagem STEM exibida. l é a camada da zona de Laue de cada feixe em relação ao eixo de zona (positiva do lado da esfera de Ewald, onde aparece o anel HOLZ), seguida do número de feixes por camada. A segunda linha conta os feixes elásticos cujo centro cai dentro do anel do detector. Após o cálculo, aponte para a barra de status para ver o detalhamento completo, ou use a macro STEM.BasisSummary().",
            it: "Base di fasci usata per l'immagine STEM visualizzata. l è lo strato della zona di Laue di ciascun fascio rispetto all'asse di zona (positivo dal lato della sfera di Ewald, dove compare l'anello HOLZ), seguito dal numero di fasci per strato. La seconda riga conta i fasci elastici il cui centro cade nell'anello del rivelatore. Dopo il calcolo, puntare sulla barra di stato per il dettaglio completo, oppure usare la macro STEM.BasisSummary().",
            ru: "Базис пучков, использованный для показанного STEM-изображения. l — слой зоны Лауэ каждого пучка относительно оси зоны (положительный со стороны сферы Эвальда, где появляется кольцо HOLZ), за ним — число пучков в каждом слое. Вторая строка — число упругих пучков, центр которых попадает в кольцо детектора. Подробная разбивка появляется после расчёта при наведении на строку состояния; её также возвращает макрос STEM.BasisSummary().",
            zhHans: "计算当前显示的 STEM 像时所用的衍射束基组。l 是各束相对于晶带轴的劳厄带层号（出现 HOLZ 环的埃瓦尔德球一侧为正），其后是各层的束数。第二行是中心落在探测器环内的弹性束数。计算后将鼠标移到状态栏可查看完整明细，也可用宏 STEM.BasisSummary() 读取。",
            zhHant: "計算目前顯示的 STEM 像時所用的繞射束基組。l 是各束相對於晶帶軸的勞厄帶層號（出現 HOLZ 環的厄瓦爾德球一側為正），其後是各層的束數。第二行是中心落在偵測器環內的彈性束數。計算後將滑鼠移到狀態列可查看完整明細，也可用巨集 STEM.BasisSummary() 讀取。",
            ko: "표시 중인 STEM 상을 계산할 때 사용한 빔 기저입니다. l은 정대축에 대한 각 빔의 라우에 영역 층 번호(HOLZ 고리가 나타나는 에발트 구 쪽이 양수)이고, 이어지는 수는 층별 빔 수입니다. 둘째 줄은 중심이 검출기 고리 안에 들어가는 탄성 빔의 수입니다. 계산 후 상태 표시줄에 마우스를 올리면 전체 내역이 나타나며, 매크로 STEM.BasisSummary()로도 읽을 수 있습니다.")
            // 261211Cl 追加 (作者の判断 12-11「開示を先に」): 3 行目 (検出器に届く HOLZ の環と、その帯が基底に入っている数) の説明
            // 261212Cl 変更 (S1.3): 括弧の例を 12-12 の既定の基底 (重要度の順) の測定に替えた (11 言語)。
            // 旧 (en): "the total ADF is 3.7–4.7 % low with almost none of the band and 0.3–0.5 % low with half" (ほかの言語も同じ数値)
            + Loc(
            en: " The third line (on a zone axis) gives the lowest HOLZ ring whose beams can reach the detector, with its exit angles from the center to the edge of the probe cone, and how many beams of its band are in the basis; the band is the beams of that layer whose elastic structure factor is not negligible and that some incident direction in the cone excites exactly. The second and third lines turn orange while less than half of the band is in: few beams of this ring are then in the basis, so check the result by raising the number of beams (Si [001], 200 kV, 25 mrad, 80–200 mrad: the image mean was 1.5 % off with 68 of 352 band beams and 1.0 % off with 128).",
            ja: "3 行目は、晶帯軸入射のときに、検出器に届く最も低角の HOLZ リング (角度の範囲は、収束ビームの中心から端までに対応) と、そのリングに寄与する回折波のうち計算に含まれている本数です。リングに寄与する回折波とは、そのラウエ帯の回折波のうち、弾性散乱の構造因子が無視できず、収束ビーム内のいずれかの入射方向でブラッグ条件を厳密に満たすものです。計算に含まれる本数が半分に満たないときは、2・3 行目をオレンジ色で示します。この場合は、回折波の数を増やして結果が変わらないか確かめてください (例: Si [001]、200 kV、25 mrad、80–200 mrad では、352 本のうち 68 本で像の平均の誤差 1.5 %、128 本で 1.0 %)。",
            de: " Die dritte Zeile (auf einer Zonenachse) nennt den niedrigsten HOLZ-Ring, dessen Strahlen den Detektor erreichen können, mit seinen Austrittswinkeln von der Mitte bis zum Rand des Sondenkegels, und wie viele Strahlen seines Bandes in der Basis sind; das Band sind die Strahlen dieser Schicht mit nicht vernachlässigbarem elastischem Strukturfaktor, die eine Einfallsrichtung im Kegel exakt anregt. Solange weniger als die Hälfte des Bandes enthalten ist, sind die zweite und dritte Zeile orange: Dann sind nur wenige Strahlen dieses Rings in der Basis, also das Ergebnis mit mehr Strahlen prüfen (Si [001], 200 kV, 25 mrad, 80–200 mrad: der Bildmittelwert wich mit 68 von 352 Bandstrahlen um 1,5 % ab, mit 128 um 1,0 %).",
            fr: " La troisième ligne (sur un axe de zone) indique le plus bas anneau HOLZ dont les faisceaux peuvent atteindre le détecteur, avec ses angles de sortie du centre au bord du cône de la sonde, et combien de faisceaux de sa bande sont dans la base ; la bande regroupe les faisceaux de cette couche dont le facteur de structure élastique n'est pas négligeable et qu'une direction d'incidence du cône excite exactement. Les deuxième et troisième lignes sont orange tant que moins de la moitié de la bande est incluse : peu de faisceaux de cet anneau sont alors dans la base, vérifiez donc le résultat en augmentant le nombre de faisceaux (Si [001], 200 kV, 25 mrad, 80–200 mrad : la moyenne de l'image s'écartait de 1,5 % avec 68 des 352 faisceaux de la bande et de 1,0 % avec 128).",
            es: " La tercera línea (en un eje de zona) indica el anillo HOLZ más bajo cuyos haces pueden llegar al detector, con sus ángulos de salida desde el centro hasta el borde del cono de la sonda, y cuántos haces de su banda están en la base; la banda son los haces de esa capa cuyo factor de estructura elástico no es despreciable y que alguna dirección de incidencia del cono excita exactamente. La segunda y la tercera línea se muestran en naranja mientras haya menos de la mitad de la banda: entonces hay pocos haces de este anillo en la base, así que compruebe el resultado aumentando el número de haces (Si [001], 200 kV, 25 mrad, 80–200 mrad: la media de la imagen se desvió un 1,5 % con 68 de los 352 haces de la banda y un 1,0 % con 128).",
            pt: " A terceira linha (num eixo de zona) indica o anel HOLZ mais baixo cujos feixes podem chegar ao detector, com os seus ângulos de saída do centro à borda do cone da sonda, e quantos feixes da sua faixa estão na base; a faixa são os feixes dessa camada cujo fator de estrutura elástico não é desprezível e que alguma direção de incidência do cone excita exatamente. A segunda e a terceira linhas ficam laranja enquanto menos da metade da faixa estiver incluída: há então poucos feixes deste anel na base, por isso verifique o resultado aumentando o número de feixes (Si [001], 200 kV, 25 mrad, 80–200 mrad: a média da imagem desviou 1,5 % com 68 dos 352 feixes da faixa e 1,0 % com 128).",
            it: " La terza riga (su un asse di zona) indica l'anello HOLZ più basso i cui fasci possono raggiungere il rivelatore, con i suoi angoli di uscita dal centro al bordo del cono della sonda, e quanti fasci della sua banda sono nella base; la banda è l'insieme dei fasci di quello strato il cui fattore di struttura elastico non è trascurabile e che una direzione di incidenza del cono eccita esattamente. La seconda e la terza riga sono arancioni finché meno di metà della banda è inclusa: allora pochi fasci di questo anello sono nella base, quindi verificare il risultato aumentando il numero di fasci (Si [001], 200 kV, 25 mrad, 80–200 mrad: la media dell'immagine si scostava dell'1,5 % con 68 dei 352 fasci della banda e dell'1,0 % con 128).",
            ru: " Третья строка (на оси зоны) показывает самое низкое кольцо HOLZ, пучки которого могут попасть в детектор, с его углами выхода от центра до края конуса зонда, и сколько пучков его полосы входит в базис; полоса — это пучки этого слоя с непренебрежимо малым упругим структурным фактором, которые точно возбуждает какое-либо направление падения в конусе. Пока в базис входит меньше половины полосы, вторая и третья строки оранжевые: тогда в базисе мало пучков этого кольца, и результат следует проверить, увеличив число пучков (Si [001], 200 kV, 25 mrad, 80–200 mrad: среднее по изображению отличалось на 1,5 % при 68 из 352 пучков полосы и на 1,0 % при 128).",
            zhHans: "第三行（晶带轴入射时）给出其束能到达探测器的最低 HOLZ 环（出射角为探针会聚锥从中心到边缘的范围），以及该环带中有多少个束在基组内；环带是该层中弹性结构因子不可忽略、且被会聚锥内某个入射方向精确激发的束。基组所含的环带不足一半时，第二、三行显示为橙色：此时该环的束在基组中很少，请增加束数确认结果（Si [001]、200 kV、25 mrad、80–200 mrad：含环带 352 个束中的 68 个时像平均值的误差为 1.5 %，含 128 个时为 1.0 %）。",
            zhHant: "第三行（晶帶軸入射時）給出其束能到達偵測器的最低 HOLZ 環（出射角為探針會聚錐從中心到邊緣的範圍），以及該環帶中有多少個束在基組內；環帶是該層中彈性結構因子不可忽略、且被會聚錐內某個入射方向精確激發的束。基組所含的環帶不足一半時，第二、三行顯示為橙色：此時該環的束在基組中很少，請增加束數確認結果（Si [001]、200 kV、25 mrad、80–200 mrad：含環帶 352 個束中的 68 個時像平均值的誤差為 1.5 %，含 128 個時為 1.0 %）。",
            ko: " 셋째 줄(정대축 입사일 때)은 빔이 검출기에 닿을 수 있는 가장 낮은 HOLZ 고리(출구 각도는 프로브 수렴 원뿔의 중심부터 가장자리까지의 범위)와, 그 띠의 빔 중 기저에 들어 있는 수입니다. 띠는 그 층에서 탄성 구조 인자가 무시할 수 없는 크기이고 원뿔 안의 어떤 입사 방향이 정확히 여기하는 빔입니다. 띠의 절반도 들어 있지 않으면 둘째·셋째 줄이 주황색으로 표시됩니다. 이때는 이 고리의 빔이 기저에 거의 없으므로 빔 수를 늘려 결과를 확인하십시오(Si [001], 200 kV, 25 mrad, 80–200 mrad: 띠의 빔 352개 중 68개에서 상 평균의 오차 1.5 %, 128개에서 1.0 %).");
        toolTip.SetToolTip(labelStemBasis, tip);
        toolTip.SetToolTip(labelStemRingBeams, tip);
    }

    /// <summary>261210Cl 追加 (作者の判断 (1)): 表示中の STEM の結果で使った基底の詳しい要約 (英語、複数行。マクロ STEM.BasisSummary)</summary>
    public string GetStemBasisSummary()
        // => (displayedStemResult ?? throw new InvalidOperationException("No STEM image has been calculated.")) is { Coset: { } coset } ? coset.DetailText : displayedStemResult.Basis?.DetailText ?? ""; // 261219Cl 変更: 行列共有の方法の要約 // 261220Cl 変更前
        => string.Join("\r\n", [((displayedStemResult ?? throw new InvalidOperationException("No STEM image has been calculated.")) is { Coset: { } coset } ? coset.DetailText : displayedStemResult.Basis?.DetailText ?? "").TrimEnd(),
            .. displayedStemResult.NegativeNotes]); // 261220Cl 変更: 負の値を 0 にした注意も

    /// <summary>計算対象チャネルを backend 要求へ変換する。EDX OFF なら null (= EDX なし run)。
    /// 260802Cl 変更 (作者指示): 選択ではなく「この結晶・この電圧で利用可能なもの全部」。
    /// 並びは (Z, 殻) で決定的にする (プリセット間・run 間で結果の順序が揺れないように)。</summary>
    private StemIonizationRequest[] BuildEdxRequests()
    {
        //モード判定はここ (EdxEnabled はチェック状態そのもの)
        if (ImageMode != ImageModes.STEM || !EdxEnabled) return null;
        //投げる直前に候補を最新化する (結晶・電圧が変わった直後でも取りこぼさない。中身が同じなら再列挙は起きない)
        RenewEdxChannelList();
        return [.. AvailableEdxChannels.OrderBy(s => s.Z).ThenBy(s => s.Shell).Select(s => new StemIonizationRequest(s))];
    }

    /// <summary>run 開始前の検証 (§5.9.1-7: 判定は GUI のモードではなく「これから投げる要求」に対して行う)。
    /// 続行してよければ true。チャネル 0 件は hard block、div 不足は確認ダイアログ (実行自体は可能)。</summary>
    // private static bool ValidateEdxRequest(StemIonizationRequest[] requests, int division) // 261220Cl 変更前
    private bool ValidateEdxRequest(StemIonizationRequest[] requests, int division) // 261220Cl 変更: 知らせ方 (notifyRun) が、マクロからの実行かどうかで変わる
    {
        if (requests is null) return true;// EDX なしの通常 STEM run

        if (requests.Length == 0)
        {
            //260802Cl 変更 (作者指示): 選択 UI が無くなったので、0 件は「選び忘れ」ではなく
            //「この結晶・この加速電圧では計算できる特性 X 線が無い」を意味する
            notifyRun( // 261220Cl 変更: 旧 MessageBox.Show
                Loc(en: "STEM-EDX is enabled, but none of this crystal's elements has a characteristic X-ray line that can be calculated at this accelerating voltage. Clear the checkbox to run without EDX.",
                    ja: "STEM-EDX が有効ですが、この結晶の構成元素にはこの加速電圧で計算できる特性 X 線がありません。EDX なしで実行するにはチェックを外してください。",
                    de: "STEM-EDX ist aktiviert, aber keines der Elemente dieses Kristalls besitzt bei dieser Beschleunigungsspannung eine berechenbare charakteristische Röntgenlinie. Deaktivieren Sie das Kontrollkästchen, um ohne EDX zu rechnen.",
                    fr: "STEM-EDX est activé, mais aucun élément de ce cristal n'a de raie X caractéristique calculable à cette tension d'accélération. Décochez la case pour calculer sans EDX.",
                    es: "STEM-EDX está activado, pero ningún elemento de este cristal tiene una línea de rayos X característica calculable a esta tensión de aceleración. Desmarque la casilla para calcular sin EDX.",
                    pt: "O STEM-EDX está ativado, mas nenhum elemento deste cristal tem uma linha de raios X característica calculável a esta tensão de aceleração. Desmarque a caixa para calcular sem EDX.",
                    it: "STEM-EDX è attivo, ma nessun elemento di questo cristallo ha una riga X caratteristica calcolabile a questa tensione di accelerazione. Deselezionare la casella per calcolare senza EDX.",
                    ru: "STEM-EDX включён, но ни у одного элемента этого кристалла нет характеристической линии, которую можно рассчитать при этом ускоряющем напряжении. Снимите флажок, чтобы считать без EDX.",
                    zhHans: "已启用 STEM-EDX，但该晶体的元素在此加速电压下没有可计算的特征 X 射线。取消勾选可在不计算 EDX 的情况下运行。",
                    zhHant: "已啟用 STEM-EDX，但該晶體的元素在此加速電壓下沒有可計算的特徵 X 射線。取消勾選可在不計算 EDX 的情況下執行。",
                    ko: "STEM-EDX 가 활성화되어 있지만, 이 결정의 원소 중 이 가속 전압에서 계산할 수 있는 특성 X 선이 없습니다. EDX 없이 실행하려면 체크를 해제하세요."),
                "STEM-EDX");
            return false;
        }

        //260805Cl 追加 (作者承認): EDX は native ヘルパ必須 (managed 経路は非実装のまま確定)。backend の
        //ガード (BetheMethod の NotSupportedException) は worker の奥で英語の生例外ダイアログになるため、
        //実行前にここで説明付きで止める。実際に踏み得るのはポータブル版で native DLL が欠落したケース。
        //261105Cl 追加: native は読み込めたが、オプションの「Crystallography.Native を無効化」で止めている場合 (BetheMethod.EigenEnabled = false)。
        //旧: ここを素通りして worker の奥で NotSupportedException になり、StemCompleted が「スライス数が多すぎる」という古い案内を出していた
        if (NativeWrapper.Enabled && !BetheMethod.EigenEnabled)
        {
            notifyRun( // 261220Cl 変更: 旧 MessageBox.Show
                Loc(en: "STEM-EDX requires the native library (Crystallography.Native), which is turned off in Options > \"Disable Crystallography.Native library (requires restart)\". STEM itself runs without it, but EDX maps cannot be computed.\r\nClear that option and restart ReciPro, or clear the checkbox to run without EDX.",
                    ja: "STEM-EDX にはネイティブライブラリ (Crystallography.Native) が必要ですが、オプション >「Crystallography.Native.dll を無効化 (要再起動)」で止められています。STEM 自体は動作しますが、EDX マップは計算できません。\r\nその項目のチェックを外して ReciPro を再起動するか、EDX なしで実行するにはチェックを外してください。",
                    de: "STEM-EDX benötigt die native Bibliothek (Crystallography.Native), die unter Optionen > „Crystallography.Native-Bibliothek deaktivieren“ ausgeschaltet ist. STEM selbst funktioniert auch ohne sie, aber EDX-Karten können nicht berechnet werden.\r\nDeaktivieren Sie diese Option und starten Sie ReciPro neu, oder deaktivieren Sie das Kontrollkästchen, um ohne EDX zu rechnen.",
                    fr: "STEM-EDX nécessite la bibliothèque native (Crystallography.Native), qui est désactivée dans Options > « Désactiver la bibliothèque Crystallography.Native ». STEM fonctionne sans elle, mais les cartes EDX ne peuvent pas être calculées.\r\nDécochez cette option et redémarrez ReciPro, ou décochez la case pour calculer sans EDX.",
                    es: "STEM-EDX requiere la biblioteca nativa (Crystallography.Native), que está desactivada en Opciones > «Desactivar biblioteca Crystallography.Native». STEM funciona sin ella, pero los mapas EDX no se pueden calcular.\r\nDesmarque esa opción y reinicie ReciPro, o desmarque la casilla para calcular sin EDX.",
                    pt: "O STEM-EDX requer a biblioteca nativa (Crystallography.Native), que está desativada em Opções > \"Desativar biblioteca Crystallography.Native\". O STEM funciona sem ela, mas os mapas EDX não podem ser calculados.\r\nDesmarque essa opção e reinicie o ReciPro, ou desmarque a caixa para calcular sem EDX.",
                    it: "STEM-EDX richiede la libreria nativa (Crystallography.Native), che è disattivata in Opzioni > \"Disabilita la libreria Crystallography.Native\". STEM funziona anche senza, ma le mappe EDX non possono essere calcolate.\r\nDeselezionare tale opzione e riavviare ReciPro, oppure deselezionare la casella per calcolare senza EDX.",
                    ru: "Для STEM-EDX требуется нативная библиотека (Crystallography.Native), но она отключена в меню Параметры > «Отключить библиотеку Crystallography.Native». STEM работает и без неё, но карты EDX рассчитать нельзя.\r\nСнимите этот флажок в меню и перезапустите ReciPro или снимите флажок, чтобы считать без EDX.",
                    zhHans: "STEM-EDX 需要原生库 (Crystallography.Native)，但已在 选项 >「禁用 Crystallography.Native 库」中关闭。STEM 本身可以运行，但无法计算 EDX 分布图。\r\n请取消该选项并重新启动 ReciPro，或取消勾选以在不计算 EDX 的情况下运行。",
                    zhHant: "STEM-EDX 需要原生程式庫 (Crystallography.Native)，但已在 選項 >「停用 Crystallography.Native 程式庫」中關閉。STEM 本身可以執行，但無法計算 EDX 分布圖。\r\n請取消該選項並重新啟動 ReciPro，或取消勾選以在不計算 EDX 的情況下執行。",
                    ko: "STEM-EDX 에는 네이티브 라이브러리 (Crystallography.Native) 가 필요하지만 옵션 >「Crystallography.Native 라이브러리 사용 안 함」에서 꺼져 있습니다. STEM 자체는 동작하지만 EDX 맵은 계산할 수 없습니다.\r\n그 옵션을 해제하고 ReciPro 를 다시 시작하거나, EDX 없이 실행하려면 체크를 해제하세요."),
                "STEM-EDX");
            return false;
        }

        if (!NativeWrapper.Enabled)
        {
            notifyRun( // 261220Cl 変更: 旧 MessageBox.Show
                Loc(en: "STEM-EDX requires the native library (Crystallography.Native), which could not be loaded on this PC. STEM itself runs without it, but EDX maps cannot be computed.\r\nIf you are using the portable version, make sure the Crystallography.Native*.dll files are next to ReciPro.exe. Clear the checkbox to run without EDX.",
                    ja: "STEM-EDX にはネイティブライブラリ (Crystallography.Native) が必要ですが、この PC では読み込めませんでした。STEM 自体は動作しますが、EDX マップは計算できません。\r\nポータブル版をお使いの場合は、Crystallography.Native*.dll が ReciPro.exe と同じフォルダにあるか確認してください。EDX なしで実行するにはチェックを外してください。",
                    de: "STEM-EDX benötigt die native Bibliothek (Crystallography.Native), die auf diesem PC nicht geladen werden konnte. STEM selbst funktioniert auch ohne sie, aber EDX-Karten können nicht berechnet werden.\r\nWenn Sie die portable Version verwenden, stellen Sie sicher, dass die Crystallography.Native*.dll-Dateien neben ReciPro.exe liegen. Deaktivieren Sie das Kontrollkästchen, um ohne EDX zu rechnen.",
                    fr: "STEM-EDX nécessite la bibliothèque native (Crystallography.Native), qui n'a pas pu être chargée sur ce PC. STEM fonctionne sans elle, mais les cartes EDX ne peuvent pas être calculées.\r\nSi vous utilisez la version portable, vérifiez que les fichiers Crystallography.Native*.dll se trouvent à côté de ReciPro.exe. Décochez la case pour calculer sans EDX.",
                    es: "STEM-EDX requiere la biblioteca nativa (Crystallography.Native), que no se pudo cargar en este PC. STEM funciona sin ella, pero los mapas EDX no se pueden calcular.\r\nSi usa la versión portátil, compruebe que los archivos Crystallography.Native*.dll estén junto a ReciPro.exe. Desmarque la casilla para calcular sin EDX.",
                    pt: "O STEM-EDX requer a biblioteca nativa (Crystallography.Native), que não pôde ser carregada neste PC. O STEM funciona sem ela, mas os mapas EDX não podem ser calculados.\r\nSe estiver a usar a versão portátil, verifique se os ficheiros Crystallography.Native*.dll estão junto ao ReciPro.exe. Desmarque a caixa para calcular sem EDX.",
                    it: "STEM-EDX richiede la libreria nativa (Crystallography.Native), che non è stato possibile caricare su questo PC. STEM funziona anche senza, ma le mappe EDX non possono essere calcolate.\r\nSe si usa la versione portatile, verificare che i file Crystallography.Native*.dll siano accanto a ReciPro.exe. Deselezionare la casella per calcolare senza EDX.",
                    ru: "Для STEM-EDX требуется нативная библиотека (Crystallography.Native), которую не удалось загрузить на этом ПК. STEM работает и без неё, но карты EDX рассчитать нельзя.\r\nЕсли вы используете портативную версию, убедитесь, что файлы Crystallography.Native*.dll лежат рядом с ReciPro.exe. Снимите флажок, чтобы считать без EDX.",
                    zhHans: "STEM-EDX 需要原生库 (Crystallography.Native)，但在此电脑上无法加载。STEM 本身可以运行，但无法计算 EDX 分布图。\r\n如果使用便携版，请确认 Crystallography.Native*.dll 与 ReciPro.exe 位于同一文件夹。取消勾选可在不计算 EDX 的情况下运行。",
                    zhHant: "STEM-EDX 需要原生程式庫 (Crystallography.Native)，但在此電腦上無法載入。STEM 本身可以執行，但無法計算 EDX 分布圖。\r\n如果使用可攜版，請確認 Crystallography.Native*.dll 與 ReciPro.exe 位於同一資料夾。取消勾選可在不計算 EDX 的情況下執行。",
                    ko: "STEM-EDX 에는 네이티브 라이브러리 (Crystallography.Native) 가 필요하지만 이 PC 에서 로드할 수 없었습니다. STEM 자체는 동작하지만 EDX 맵은 계산할 수 없습니다.\r\n포터블 버전을 사용 중이라면 Crystallography.Native*.dll 파일이 ReciPro.exe 와 같은 폴더에 있는지 확인하세요. EDX 없이 실행하려면 체크를 해제하세요."),
                "STEM-EDX");
            return false;
        }

        // if (division < StemIonizationRequest.RecommendedProbeDivision) // 261220Cl 変更前
        // 261220Cl 変更: 推奨の分割数は、入射方向の間を補間する入射方向別の方法だけのもの (行列共有の方法には補間による ±q の残差が無い)
        // 261220Cl 変更 (codex2 a50 ⑧): 行列共有を指定して使えないときは、計算せずに理由を示すので、入射方向別の確認は出さない
        if (division < StemIonizationRequest.RecommendedProbeDivision && STEM_Method != StemMethod.Coset && ForecastStem(out _)?.Method == StemMethod.Conventional)
        {
            //±q Hermitian 残差は div に対し O(h²) なので、粗いグリッドでは backend が §3.4 で hard fail する。
            //ユーザーの角度分解能を黙って書き換えず、続行するかだけ尋ねる (§5.9.1-3)
            var msg = Loc(
                en: "The probe grid is {0} x {0}, below the {1} recommended for STEM-EDX.\r\nThe +/-q Hermitian residual may exceed the tolerance and abort the run.\r\nContinue anyway?",
                ja: "プローブ分割数が {0} × {0} で、STEM-EDX の推奨値 {1} を下回っています。\r\n±q の Hermitian 残差が許容値を超え、計算が中断される可能性があります。\r\nこのまま続行しますか?",
                de: "Das Sondenraster ist {0} x {0} und liegt unter den für STEM-EDX empfohlenen {1}.\r\nDas ±q-Hermitesche Residuum kann die Toleranz überschreiten und den Lauf abbrechen.\r\nTrotzdem fortfahren?",
                fr: "La grille de sonde est {0} x {0}, en dessous de {1} recommandé pour STEM-EDX.\r\nLe résidu hermitien ±q peut dépasser la tolérance et interrompre le calcul.\r\nContinuer quand même ?",
                es: "La rejilla de sonda es {0} x {0}, por debajo de {1} recomendado para STEM-EDX.\r\nEl residuo hermítico ±q puede superar la tolerancia y abortar el cálculo.\r\n¿Continuar de todos modos?",
                pt: "A grelha de sonda é {0} x {0}, abaixo dos {1} recomendados para STEM-EDX.\r\nO resíduo hermitiano ±q pode exceder a tolerância e abortar o cálculo.\r\nContinuar mesmo assim?",
                it: "La griglia della sonda è {0} x {0}, sotto i {1} consigliati per STEM-EDX.\r\nIl residuo hermitiano ±q può superare la tolleranza e interrompere il calcolo.\r\nContinuare comunque?",
                ru: "Сетка зонда {0} x {0}, меньше рекомендованных для STEM-EDX {1}.\r\nЭрмитов остаток ±q может превысить допуск и прервать расчёт.\r\nВсё равно продолжить?",
                zhHans: "探针网格为 {0} × {0}，低于 STEM-EDX 建议的 {1}。\r\n±q 厄米残差可能超出容差并中断计算。\r\n仍要继续吗？",
                zhHant: "探針網格為 {0} × {0}，低於 STEM-EDX 建議的 {1}。\r\n±q 厄米殘差可能超出容差並中斷計算。\r\n仍要繼續嗎？",
                ko: "프로브 격자가 {0} × {0} 로 STEM-EDX 권장값 {1} 보다 작습니다.\r\n±q 에르미트 잔차가 허용값을 초과하여 계산이 중단될 수 있습니다.\r\n계속하시겠습니까?")
                .Replace("{0}", division.ToString()).Replace("{1}", StemIonizationRequest.RecommendedProbeDivision.ToString());
            // if (MessageBox.Show(msg, "STEM-EDX", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) != DialogResult.OK) // 261220Cl 変更前
            if (!notifyRun(msg, "STEM-EDX", ask: true)) // 261220Cl 変更
                return false;
        }
        return true;
    }

    #region STEM-EDX 結果表示

    /// <summary>260802Cl 追加: 表示中の結果が EDX 信号を含むか (= 表示信号として EDX を選べるか)。
    /// **`radioButtonSTEM_target_EDX.Enabled` で代用しないこと**: Enabled の getter は親を含む実効値を返すので、
    /// 計算中 (splitContainer1.Enabled=false) は必ず false になる。</summary>
    private bool EdxDisplayAvailable => displayedStemResult?.EdxSignals is { Length: > 0 };

    /// <summary>表示する EDX 信号 = ComboBox で選んでいる特性 X 線 (EDX 結果が無ければ null)。
    /// **チェック状態ではなく公開済み結果から**引く (未計算チャネルや旧 run を誤表示しない契約、§5.9.1-5)。
    /// 260802Cl 変更: 参照元を表示中 snapshot へ (旧: 都度 FormMain.Crystal.Bethe.ResultStem を見ていた)。</summary>
    private StemSignalMap SelectedEdxSignal
    {
        get
        {
            var signals = displayedStemResult?.EdxSignals;
            if (signals is null || signals.Length == 0) return null;
            var i = comboBoxEdxDisplay.SelectedIndex;
            return i >= 0 && i < signals.Length ? signals[i] : null;
        }
    }

    /// <summary>261211Cl 追加: この画面で最後に計算し終えた HRTEM の像 ([厚さ][デフォーカス][画素])。結晶を切り替えても、その結晶の古い像を読まない (codex 査読)</summary>
    // private double[][][] displayedHrtemImages; // 261212Cl 変更前
    // 261212Cl 変更 (束 S1.4、codex2 の査読): 像だけでなく格子・条件も 1 組で持ち、描き直しもこの組から (STEM の displayedStemResult と同じ形)。
    //  旧は描き直しが「今の結晶の結果」を読んだので、別の結晶を選んで表示の設定を変えると、その結晶の前の像に入れ替わり、マクロはそれを最後に計算した像として保存した
    private (Size Size, double Resolution, double[] Thicknesses, double[] Defocusses, Matrix3D Mat, double[][][] Image, RunInfo Run)? displayedHrtem;

    /// <summary>261212Cl 追加 (束 S1.4): 最後に計算した STEM・HRTEM の像の、状態の欄のツールチップ。像の差し替え (SetPseudoBitamap) のときに、表示する種類のものに替える</summary>
    private string stemStatusTip = "", hrtemStatusTip = "";

    /// <summary>261212Cl 追加 (束 S1.4): 最後に計算した STEM・HRTEM の像の条件の全文 (英語、複数行)。マクロ STEM.RunInfo()・HRTEM.RunInfo() の口。
    /// GetStemImageValues・GetHrtemImageValues が読む像と同じ計算のもの</summary>
    public string GetRunInfo(ImageModes mode)
    {
        if (mode == ImageModes.STEM)
            return (displayedStemResult ?? throw new InvalidOperationException("No STEM image has been calculated.")).Run?.DetailText ?? "";
        return (displayedHrtem ?? throw new InvalidOperationException("No HRTEM image has been calculated.")).Run?.DetailText ?? "";
    }

    /// <summary>261211Cl 追加: 直前の HRTEM の像の生値 (入射を 1 とした強度、表示の正規化とぼかしの前、行 0 が上)。マクロ HRTEM.GetImageValues の口</summary>
    public double[] GetHrtemImageValues(int thicknessIndex, int defocusIndex)
    {
        // var r = FormMain.Crystal.Bethe.ResultHRTEM; // 261211Cl 変更前 (codex 査読: 結晶を切り替えると、その結晶で前に計算した像を返した)
        // if (r.Image is null) throw new InvalidOperationException("No HRTEM image has been calculated.");
        // if ((uint)thicknessIndex >= (uint)r.Image.Length || (uint)defocusIndex >= (uint)r.Image[0].Length)
        //     throw new ArgumentOutOfRangeException(nameof(thicknessIndex), $"thicknessIndex must be 0 to {r.Image.Length - 1} and defocusIndex 0 to {r.Image[0].Length - 1}.");
        // return [.. r.Image[thicknessIndex][defocusIndex]];
        // var images = displayedHrtemImages ?? throw new InvalidOperationException("No HRTEM image has been calculated."); // 261212Cl 変更前 (4 行)
        // if (!ReferenceEquals(images, FormMain.Crystal.Bethe.ResultHRTEM.Image)) // 261211Cl 追加 (codex 再査読): 画面の描き直しは今の結晶の結果を描く。食い違うときは返さない
        //     throw new InvalidOperationException("The last HRTEM image was calculated for another crystal; run HRTEM.Simulate() again.");
        var images = (displayedHrtem ?? throw new InvalidOperationException("No HRTEM image has been calculated.")).Image; // 261212Cl 変更: 描き直しも同じ組から描くので、結晶を選び直しても食い違わない
        if ((uint)thicknessIndex >= (uint)images.Length)
            throw new ArgumentOutOfRangeException(nameof(thicknessIndex), $"thicknessIndex must be 0 to {images.Length - 1}.");
        if ((uint)defocusIndex >= (uint)images[0].Length)
            throw new ArgumentOutOfRangeException(nameof(defocusIndex), $"defocusIndex must be 0 to {images[0].Length - 1}.");
        return [.. images[thicknessIndex][defocusIndex]];
    }

    /// <summary>261209Cl 追加 (マクロ STEM.GetImageValues): 表示中の STEM の像 (Both・Elastic・TDS・選んでいる EDX) の**生値**を、
    /// 表示の正規化とぼかしの前の値で返す (TIFF は既定で正規化の後の値なので、強度を数で比べる手段が無かった)。並びは行ごと (幅 × 高さ)。
    /// ADF (Both・Elastic・TDS) は入射電子 1 個あたりの検出確率。厚さ・デフォーカスの番号は計算した系列の順 (0 から)</summary>
    public double[] GetStemImageValues(int thicknessIndex, int defocusIndex)
    {
        var result = displayedStemResult ?? throw new InvalidOperationException("No STEM image has been calculated.");
        var stack = radioButtonSTEM_target_EDX.Checked ? SelectedEdxSignal?.Image
            : radioButtonSTEM_target_elas.Checked ? result.ImageEla
            : radioButtonSTEM_target_TDS.Checked ? result.ImageTDS
            : result.ImageBoth;
        if (stack is null)
            throw new InvalidOperationException("No EDX map is selected.");
        if ((uint)thicknessIndex >= (uint)stack.ThicknessCount || (uint)defocusIndex >= (uint)stack.DefocusCount)
            throw new ArgumentOutOfRangeException(nameof(thicknessIndex),
                $"thicknessIndex must be 0 to {stack.ThicknessCount - 1} and defocusIndex 0 to {stack.DefocusCount - 1}.");
        return [.. stack.Planes[thicknessIndex][defocusIndex]];
    }

    /// <summary>特性 X 線の ComboBox を「公開済み結果に含まれる EDX 信号」で作り直す。run 完了時に呼ぶ。
    /// 260802Cl 変更 (作者指示): EDX は Both/Elastic/TDS と並ぶ 4 つ目の表示信号になったので、ここでは
    /// **ラジオの選択可否**も決める。EDX 結果を持たない run を表示中に EDX を選べてしまうと空表示になるため。</summary>
    private void RenewEdxDisplayList()
    {
        var signals = displayedStemResult?.EdxSignals;
        var previous = comboBoxEdxDisplay.SelectedItem as string;
        edxSkipEvent = true;
        try
        {
            comboBoxEdxDisplay.Items.Clear();
            var has = signals is { Length: > 0 };
            radioButtonSTEM_target_EDX.Enabled = has;
            if (!has)
            {
                comboBoxEdxDisplay.Visible = false;
                //EDX を選んだまま EDX 無しの結果が来たら、参照像へ戻す (空表示にしない)
                if (radioButtonSTEM_target_EDX.Checked) radioButtonSTEM_target_both.Checked = true;
                return;
            }
            //260810Cl: dataset v5 は s > s_cert を**外挿せず 0 で打ち切り、上界 ε を宣言する**。
            //打ち切りが起きたチャネルには ⚠ を付け、上界をツールチップで数値として見せる
            //(silent extrapolation 禁止の契約は「黙って外挿しない」だけでなく
            // 「切ったなら切ったと見せる」までを含む)。s_cert は行ごとの運動学的上限なので、
            //低い加速電圧ほど起きやすい
            foreach (var sig in signals)
                comboBoxEdxDisplay.Items.Add(sig.Channel.ShortLabel + (sig.TruncatedBeyondSMax ? " ⚠" : ""));
            toolTip.SetToolTip(comboBoxEdxDisplay, EdxTruncationTip(signals));
            //前回と同じ特性 X 線が今回の結果にもあれば維持、無ければ先頭
            var idx = previous is null ? -1 : comboBoxEdxDisplay.Items.IndexOf(previous);
            comboBoxEdxDisplay.SelectedIndex = idx >= 0 ? idx : 0;
            comboBoxEdxDisplay.Visible = radioButtonSTEM_target_EDX.Checked;
        }
        finally { edxSkipEvent = false; }
    }

    /// <summary>260810Cl 追加: EDX 表示 ComboBox のツールチップ。打ち切りが起きたチャネルと
    /// その上界 ε を並べる。⚠**外挿と違って誤差の大きさが宣言される**のが v5 契約の要点なので、
    /// 「切った」だけでなく必ず ε を数値で出す。</summary>
    private static string EdxTruncationTip(StemSignalMap[] signals)
    {
        var hit = signals.Where(s => s.TruncatedBeyondSMax).ToArray();
        if (hit.Length == 0)
            return Loc(en: "Characteristic X-ray map to display.", ja: "表示する特性 X 線マップです。",
                de: "Anzuzeigende charakteristische Röntgenkarte.", fr: "Carte de rayons X caractéristiques à afficher.",
                es: "Mapa de rayos X característicos a mostrar.", pt: "Mapa de raios X característicos a exibir.",
                it: "Mappa di raggi X caratteristici da visualizzare.", ru: "Отображаемая карта характеристического рентгена.",
                zhHans: "要显示的特征 X 射线图。", zhHant: "要顯示的特徵 X 射線圖。", ko: "표시할 특성 X 선 맵입니다.");
        return Loc(
            en: "⚠ marks channels whose form factor was truncated to zero beyond the certified s range (not extrapolated). The bound on the discarded part is: {0}",
            ja: "⚠ の付いたチャネルは、保証された s の範囲より外の形状因子を 0 で打ち切っています (外挿はしません)。捨てた分の上界は: {0}",
            de: "⚠ kennzeichnet Kanäle, deren Formfaktor jenseits des zertifizierten s-Bereichs auf null gesetzt wurde (nicht extrapoliert). Schranke des verworfenen Anteils: {0}",
            fr: "⚠ marque les canaux dont le facteur de forme a été tronqué à zéro au-delà de la plage s certifiée (sans extrapolation). Borne de la part écartée : {0}",
            es: "⚠ marca los canales cuyo factor de forma se truncó a cero más allá del rango s certificado (sin extrapolar). Cota de la parte descartada: {0}",
            pt: "⚠ marca os canais cujo fator de forma foi truncado a zero além da faixa s certificada (sem extrapolação). Limite da parte descartada: {0}",
            it: "⚠ contrassegna i canali il cui fattore di forma è stato troncato a zero oltre l'intervallo s certificato (senza estrapolazione). Limite della parte scartata: {0}",
            ru: "⚠ отмечает каналы, у которых форм-фактор обнулён за пределами гарантированного диапазона s (без экстраполяции). Граница отброшенной части: {0}",
            zhHans: "⚠ 标记的通道，其形状因子在保证的 s 范围之外被截断为零（不外推）。被舍弃部分的上界: {0}",
            zhHant: "⚠ 標記的通道，其形狀因子在保證的 s 範圍之外被截斷為零（不外推）。被捨棄部分的上界: {0}",
            ko: "⚠ 가 붙은 채널은 보증된 s 범위 밖의 형상 인자를 0 으로 절단했습니다 (외삽하지 않음). 버린 부분의 상계: {0}")
            .Replace("{0}", string.Join(", ", hit.Select(s => $"{s.Channel.ShortLabel} |F| ≤ {s.TruncationBound:e1}")));
    }

    #endregion

    #region STEM-EDX イベントハンドラ

    private void NumericBoxSTEM_AngleResolution_ValueChanged(object sender, EventArgs e)
    {
        //260802Cl 変更: probe grid の表示は EDX と無関係に出すので、チェックの有無に関わらず更新する
        RenewProbeGridLabel();
        if (checkBoxCalculateEdx is not null && checkBoxCalculateEdx.Checked) RenewEdxSummary();
    }

    private void CheckBoxCalculateEdx_CheckedChanged(object sender, EventArgs e)
    {
        flowLayoutPanelEdxDetector.Visible = checkBoxCalculateEdx.Checked;
        if (checkBoxCalculateEdx.Checked)
            RenewEdxChannelList();
        else
            RenewEdxSummary();
    }

    /// <summary>260925Cl 追加: 「線の系列」の切り替え = 計算するチャネルの集合が変わる (候補一覧を作り直す)。</summary>
    private void CheckBoxEdxLineSeries_CheckedChanged(object sender, EventArgs e) => RenewEdxChannelList();

    /// <summary>特性 X 線 (EDX チャネル) の選択が変わったとき。</summary>
    private void ComboBoxEdxDisplay_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (edxSkipEvent) return;
        GeneratePseudBitmap();
    }

    #endregion

    #endregion

    #endregion プロパティ

    #region フィールド、enum

    public FormMain FormMain;
    public FormDiffractionSpotInfo FormDiffractionSpotInfo;

    //260425Cl 追加: FormMain から呼ばれて配下フォーム (FormDiffractionSpotInfo) の i 列を切替
    public void UpdatePlaneIndices() => FormDiffractionSpotInfo?.UpdatePlaneIndices(FormMain.MillerBravaisActive); // (260426Ch) 1 行 wrapper をインライン化

    public FormPresets FormPresets;
    public FormCTF FormCTF;

    //260801Cl 変更: sw5 = STEM-EDX の別 q パス (Stage 5) 用。旧: sw1..sw4
    readonly Stopwatch sw1 = new(), sw2 = new(), sw3 = new(), sw4 = new(), sw5 = new();

    /// <summary>260801Cl 追加: 実行中の run を開始した BetheMethod (run 中に結晶が切り替わっても購読解除・結果取得が取り違えないよう snapshot)</summary>
    private BetheMethod stemBethe;

    //260802Cl 削除: private int stemEdxChannelCount (実行中の run の EDX チャネル数)。
    //StemProgressInfo.ChannelCount が全ステージに載るようになったので、GUI 側に run 状態を持たなくてよくなった
    //private static readonly double Pi2 = PI * PI;

    /// <summary>260802Cl 追加: 表示中の STEM 結果 (設計書 §5.9.1-5)。ComboBox・左像・右像・厚み/デフォーカスのラベルを
    /// **すべて同じ 1 個の snapshot から**作るための参照。都度 <c>FormMain.Crystal.Bethe.ResultStem</c> を見に行くと、
    /// 結晶を切り替えた後や失敗 run の後に「左は旧 run・右は新 run」といった食い違いが起こり得た (codex 22巡)。
    /// 失敗・cancel した run では更新しない = 次の成功 run まで前回の表示を保つ、という §5.9.1-5 の契約もこれで表現される。</summary>
    private StemSimulationResult displayedStemResult;

    /// <summary>表示セル。折返しで空くセルは null になり得る</summary>
    private ScalablePictureBox[,] pictureBoxes = new ScalablePictureBox[0, 0];

    /// <summary>PseudoBitmap を持つセルだけ (折返しの空セルを除く)</summary>
    private IEnumerable<ScalablePictureBox> Boxes
        => pictureBoxes.Cast<ScalablePictureBox>().Where(b => b?.PseudoBitmap is not null);

    private PseudoBitmap scaleImage;
    public enum ImageModes { HRTEM, POTENTIAL, STEM }

    /// <summary>260802Cl 追加: 画像の表示上の役割。輝度レンジ・カラースケールをどの操作系が支配するかを決める。
    /// 既存の <see cref="ImageInfo.LockIntensity"/> (ポテンシャルの位相像) とは別概念 — あちらは「一切変えない」で、
    /// EDX は「参照像とは別の操作系に属する」。ぼかしは両方に効かせる (同じ実空間座標の表示フィルタなので)。</summary>
    public enum ImageRole { Reference, EdxSignal }

    public enum HRTEM_Modes { Quasi, TCC }

    public enum STEM_ModeEnum { Both, Elastic, TDS, EDX }//260802Cl EDX 追加 (末尾追加)

    #endregion フィールド

    #region 起動、終了、フォームイベントの関連
    public FormImageSimulator()
    {
        InitializeComponent();
        // 261210Cl 追加 (査読 12-10、FormEBSD の issue #68 と同じ): 状態の欄 (AutoSize=False + Spring) の幅を小さく戻す。この幅が「本来ほしい幅」になり、
        //   入らないと欄が丸ごと隠れる。VS デザイナで保存し直すと resx の Size にレイアウト後の幅が書かれるので、ここで毎回戻す
        toolStripStatusLabel1.Size = new Size(1, toolStripStatusLabel1.Height);
        HelpPage = "9-hrtem-stem-simulator"; //260529Cl 追加
        defaultSetting = new ImageSimulatorSetting("", this);//261105Cl 追加: 初期状態を控える (TEM パラメータのファイルに無い項目の既定値)

        FormDiffractionSpotInfo = new FormDiffractionSpotInfo { Visible = false, FormImageSimulator = this };

        FormPresets = new FormPresets() { Visible = false, Owner = this, TopMost = true, FormImageSimulator = this };

        FormCTF = new FormCTF() { Visible = false, Owner = this, TopMost = true, FormImageSimulator = this };

        //260802Cl 追加: Dock 済みコントロールは Visible を切り替えると WinForms が子インデックスを前へ動かすため、
        //デザイナで並べた順と実行時の積み上がり順がずれる (実測: panelDisplaySettings の groupBoxSTEMoption3 が
        //index 4 → 0 へ、panelModeOptions の STEM オプションが Single/serial の下へ回り込んでいた)。
        //まだ何も表示していないこの時点の並び = デザイナの並びなので控えておき、モード切替のたびに復元する。
        //親を列挙して控える方式にしているので、作者がデザイナで並べ替えても自動的に追随する。
        foreach (var parent in new Control[] { panelModeOptions, groupBoxOpticalProperty, groupBoxSTEMoption1, panelDisplaySettings })
            designerChildOrder[parent] = [.. parent.Controls.Cast<Control>()];

        //260802Cl 追加: 検出器プリセットの既定選択。Designer.cs 側に書くと VS の再シリアライズで落ちうるので
        //コード側に置く。実装されるまでは Enabled=false の場所取りで、値は結果に反映されない。
        if (comboBoxEdxDetectorWindow.Items.Count > 1)
            comboBoxEdxDetectorWindow.SelectedIndex = 1;//薄膜高分子窓 (現代の SDD 相当)

    }

    private void FormImageSimulator_FormClosing(object sender, FormClosingEventArgs e)
    {
        e.Cancel = true;
        Visible = false;
    }

    private void FormImageSimulator_Load(object sender, EventArgs e)
    {
        //toolStripComboBoxCaclulationLibrary.SelectedIndex = 0; // 261105Cl 変更前 (監査 E12: 起動のたびに Native に戻していた。切替は廃止した)

        //260718Cl 変更: 小さな UI スケール画像 2 枚の生成に ParallelEnumerable は過剰なため、単純 for に
        static double[] gradient(int width, int height)
        {
            var values = new double[width * height];
            for (int n = 0; n < values.Length; n++)
                values[n] = (double)(n % width) / width;
            return values;
        }
        //260802Cl 追加: ClientRectangle が 0 の間は作らない。幅か高さが 0 のまま PseudoBitmap を組むと
        //GetImage() が不正な Bitmap を返し、PictureBox.OnPaint が "Parameter is not valid." で落ちる
        //(WinForms は描画例外を握り潰さないので通常起動では未処理例外ダイアログになる)。
        //レイアウト前に Load が来ると起こり得るので、そのときは次の SizeChanged で作り直す
        void buildScale(PictureBox box, bool rotation)
        {
            var r = box.ClientRectangle;
            if (r.Width <= 0 || r.Height <= 0) { box.Image = null; return; }
            var bmp = new PseudoBitmap(gradient(r.Width, r.Height), r.Width) { MaxValue = 1, MinValue = 0 };
            //if (rotation) bmp.SetScaleRotation(); else bmp.SetScaleGray(); // 261105Cl 変更前
            //scaleImage = bmp; // 261105Cl 変更前
            //261105Cl 変更: scaleImage は強度のスケールだけを指す (旧: 位相のスケールを作り直すと scaleImage が位相の画像に替わり、
            //カラースケールの切替で強度の欄に位相の画像が入っていた)。強度のスケールは今のカラースケールで作る (旧: 大きさが変わると Gray に戻った)
            if (rotation) bmp.SetScaleRotation();
            else
            {
                if (comboBoxScaleColorScale.SelectedIndex == 1) bmp.SetScaleColdWarm(); else bmp.SetScaleGray();
                scaleImage = bmp;
            }
            box.Image = bmp.GetImage();
        }
        buildScale(pictureBoxPhaseScale, true);
        buildScale(pictureBoxScaleOfIntensity, false);
        pictureBoxPhaseScale.SizeChanged += (_, _) => buildScale(pictureBoxPhaseScale, true);
        pictureBoxScaleOfIntensity.SizeChanged += (_, _) => buildScale(pictureBoxScaleOfIntensity, false);

        comboBoxScaleColorScale.SelectedIndex = 0;

        //260802Cl 追加: EDX はまだ計算結果が無いので選べない (run 完了時に RenewEdxDisplayList が有効化する)
        radioButtonSTEM_target_EDX.Enabled = false;
        checkBoxEdxCommonScale.Visible = false;
        RenewEdxSummary();//261105Cl 追加: 要約の初期表示 (EDX を計算しないなら空、計算するならチャネルの一覧)
        RenewStemBasisLabels();//261210Cl 追加: 基底の 2 行の初期表示 (「—」。モードを切り替える前に撮るときも空の行にしない)

        //260802Cl 変更: 検出器角が STEM 参照像専用である旨 (§5.9.1-4) は、Load でツールチップへ実行時追記していたのをやめ、
        //11 言語 resx の numericBoxSTEM_Detector*Angle.ToolTip 本文へ直接書いた (Designer コントロールの静的な文は resx = 方式①。
        //コード側追記だと翻訳ツール・文字溢れ診断のどちらからも見えないうえ、ハンドル再生成で二重に付く)

        NumericBoxAccVol_ValueChanged(sender, e);
    }

    /// <summary>このフォームのVisibleが変更されたとき。</summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void FormImageSimulator_VisibleChanged(object sender, EventArgs e)
    {
        if (this.Visible)
        {
            CalculateInsideSpotInfo();
            if (FormCTF.Visible)
                FormCTF.Renew();
            //260802Cl 追加: 非表示の間に結晶が変わっていても RotationChanged は来ない (Visible 時のみ呼ばれる) ので、
            //表示に戻った時点で候補を突き合わせる (中身が同じなら実際の再構築は起きない)
            if (checkBoxCalculateEdx is not null && checkBoxCalculateEdx.Checked)
                RenewEdxChannelList();
            RenewStemMethodForecast(); // 261219Cl 追加
            FormMain.toolStripButtonImageSimulator.Checked = true;
        }
        else
        {
            FormDiffractionSpotInfo.Visible = false;
            FormMain.toolStripButtonImageSimulator.Checked = false;
        }
    }
    #endregion 起動、終了関連

    #region PseudoBitmapに格納する情報
    public class ImageInfo(int width, int height, double resolution, Matrix3D mat, string text, bool lockIntensity = false,
        //ImageRole role = ImageRole.Reference, string signalKey = null)//260802Cl role/signalKey 追加 // 261212Cl 変更前
        ImageRole role = ImageRole.Reference, string signalKey = null, string valueMeaning = null)//260802Cl role/signalKey 追加 //261212Cl valueMeaning 追加
    {
        public int Width = width, Height = height;
        public double Resolution = resolution;
        public PointD A = new(mat.E11, mat.E21), B = new(mat.E12, mat.E22), C = new(mat.E13, mat.E23);
        public Matrix3D Mat = mat;
        public string Text = text;
        public bool LockIntensity = lockIntensity;
        /// <summary>260802Cl 追加: 表示上の役割 (輝度・カラーの操作系をどちらに属させるか)</summary>
        public ImageRole Role = role;
        /// <summary>260802Cl 追加: 個別保存のファイル名に使う安定キー (翻訳文字列を使わない)。例 "Reference-Both" / "EDX-Z08-K"</summary>
        public string SignalKey = signalKey;
        /// <summary>261212Cl 追加: 画素の値の意味 (量と単位、表示用に規格化したか)。像を作った時点で決め、TIFF の ImageDescription に書く。英語・ASCII だけ</summary>
        public string ValueMeaning = valueMeaning;
        /// <summary>261212Cl 追加: 掛かっているぼかしの FWHM (pm)。0 = なし</summary>
        public double BlurFwhmPm = 0;
        /// <summary>261212Cl 追加 (束 S1.4): この像を計算した条件 (RunInfo.AsciiText。英語・ASCII・1 行)。TIFF の ImageDescription に書く。無ければ null</summary>
        public string Conditions;
    }
    #endregion PseudoBitmapに格納する情報

    #region Simulateボタン
    /// <summary>Simulateボタンが押されたとき</summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    public void ButtonSimulate_Click(object sender, EventArgs e)
    {
        Simulate();
    }

    /// <summary>261126Cl 追加: この窓で STEM を計算中 (RunSTEM の開始から完了の通知まで、stemBethe が実行中のインスタンスを指す)</summary>
    //  261126Cl 変更 (codex2 査読 r1): simulateSTEM の中 (EDX の続行の確認のダイアログ・同期の待ち) も含める。ダイアログは Named Pipe の要求を処理するので、
    //  stemBethe を入れる前でもモード替えや 2 本目が入りえた
    internal bool StemRunning => insideStemCall || stemBethe is not null;
    private bool insideStemCall; // 261126Cl 追加
    /// <summary>261126Cl 追加 (codex2 査読 r1): 計算を始めた時の結晶の格子 (完了の時に、その間に主窓で選んだ別の結晶の格子を A の像に重ねない)</summary>
    private Matrix3D runningStemMatrixReal, displayedStemMatrixReal;
    /// <summary>261126Cl 追加: 2 本目の要求を断るときの文 (マクロへは例外で返す)</summary>
    internal const string StemBusyMessage = "STEM is still running in the image simulator; the new request was not started. Wait for it to finish or press Stop.";

    /// <summary>261220Cl 追加: マクロからの同期実行の途中か</summary>
    private bool macroRun;

    /// <summary>261220Cl 追加: 計算できない理由を知らせる・続けるかを尋ねる (ask)。続けてよければ true。マクロからの同期実行では画面を出さず (閉じる人がいないと、マクロが止まったままになる)、
    /// 理由は LastSimulationFailure に残してマクロの例外にし、続けるかの問いには「続ける」とする</summary>
    private bool notifyRun(string text, string caption, bool ask = false)
    {
        if (!macroRun)
            return MessageBox.Show(text, caption, ask ? MessageBoxButtons.OKCancel : MessageBoxButtons.OK, MessageBoxIcon.Warning) == DialogResult.OK;
        if (!ask) LastSimulationFailure ??= text;
        return true;
    }

    public void Simulate(bool sync = false)
    {
        // 261126Cl 追加 (作者の決定 11-26: 画像窓ごとに 1 本): STEM の計算中は、どのモードの要求も断る。以前は進捗を 0 に戻してから
        //  今の結晶の Bethe だけを見ていたので、別の結晶を選んでから呼ぶと 2 本目が始まり、stemBethe が上書きされて 1 本目の完了の処理が
        //  2 本目の購読を外し・2 本目の結果を表示に使っていた。1 本目の進捗・失敗の文 (LastSimulationFailure) には触らない
        if (StemRunning)
        {
            if (sync) throw new InvalidOperationException(StemBusyMessage);
            toolTip.Show(StemBusyMessage, this, 3000);
            return;
        }
        toolStripStatusLabel1.Text = "";
        toolStripStatusLabel1.ToolTipText = ""; // 261210Cl 追加 (査読 12-10): 前の STEM の基底の詳細を、HRTEM・ポテンシャルや次の計算の間に出さない
        toolStripProgressBar.Value = 0;

        macroRun = sync; // 261220Cl 追加 (同期の実行は、終わるまでここから戻らない)
        try
        {
            if (ImageMode == ImageModes.HRTEM)
                SimulateHRTEM();
            else if (ImageMode == ImageModes.POTENTIAL)
                simulatePotential();
            else if (ImageMode == ImageModes.STEM)
            //    simulateSTEM(sync); // 261126Cl 変更前
            {
                insideStemCall = true; // 261126Cl 変更: 準備 (EDX の確認) から戻るまで窓を予約する
                try { simulateSTEM(sync); }
                finally { insideStemCall = false; }
            }
        }
        finally { macroRun = false; }
    }

    /// <summary>
    /// 260524Cl 追加: --capture 用。Show しただけでは画像が無いため、現在のモードの Simulate を起動するだけ。
    /// 計算完了の判定は凝ったことをせず、GuiCapture 側が「画面が変化しなくなったら完了」と見なす (5秒ごとの画面比較)。
    /// 通常操作には影響させず、呼び出し元は GuiCapture に限定する。
    /// </summary>
    internal void PrepareCaptureForGuiAudit()
    {
        if (FormMain?.Crystal == null)
            return;
        Simulate(); // Simulate ボタン相当を起動 (STEM は非同期、HRTEM/POTENTIAL は同期)。完了判定は GuiCapture の画面安定待ちに委ねる。
        // 261219Cl 追加: STEM は終わりまで待つ (上限 300 秒)。行列共有の方法は始まってしばらく画面が動かないので、画面の安定だけで見ると計算の途中で撮っていた
        for (var deadline = Environment.TickCount64 + 300_000; stemBethe is not null && Environment.TickCount64 < deadline;) { Application.DoEvents(); Thread.Sleep(50); }
    }

    #endregion

    #region STEMシミュレーション

    int stemDirectionTotal = 0;
    private void simulateSTEM(bool sync = false)
    {
        //260802Cl 変更: sw5 も reset する (旧: sw1..sw4 のみ)。RunSTEM が同期 throw した run では StemCompleted が
        //呼ばれず reset が走らないため、前回の EDX 時間が次の run の表示に混ざっていた
        sw1.Reset(); sw2.Reset(); sw3.Reset(); sw4.Reset(); sw5.Reset();
        sw1.Restart();
        LastSimulationFailure = null; // 261118Cl 追加 (codex2 第 10 回)
        LastSimulationCompleted = false; // 261118Cl 追加 (codex2 第 11 回): 完了の通知の成功の枝で true
        //if (ThicknessArray == null || DefocusArray == null) return; // 261124Cl 変更前: 空のリストで長さ 0 の配列を計算へ渡していた (HRTEM と同じ。codex2 第 3 回)
        if (ThicknessArray is not { Length: > 0 } || DefocusArray is not { Length: > 0 }) return; // 261124Cl

        // 261220Cl 追加 (codex2 a31 §1-3): 角度の指定の誤り (検出器の内角 ≥ 外角、細かすぎる刻みなど) は、入射方向の配列を作る前に分かる文で断る (以前は巨大な配列で止まることがあった)
        try { BetheMethod.CheckStemInput(STEM_ConvergenceAngle, STEM_DetectorInnerAngle, STEM_DetectorOuterAngle, STEM_AngularResolution); }
        catch (ArgumentException ex)
        {
            toolStripStatusLabel1.Text = ex.Message;
            LastSimulationFailure = $"STEM failed: {ex.Message}";
            notifyRun(ex.Message, "STEM");
            return;
        }

        //ローテーション配列を作る //一辺が2.の正方形の中に一辺1/Nのピクセルを詰め込み、中心ピクセルが、円の中心とちょうど一致するような問題を考える
        //260718Cl 変更: List+spread を固定長配列に、円内ピクセル数 (stemDirectionTotal) も同じループで数える (旧: inside ローカル関数で全 index を再走査)
        //260802Cl 変更: 式を StemProbeDivision() へ (旧: ここに直書き。EDX の警告表示が同じ式を別に持っていて、
        //片方だけ編集すると「警告に出る分割数」と「実際に走る分割数」が食い違い得た)
        var division = StemProbeDivision();
        var sin = Sin(numericBoxSTEM_ConvergenceAngle.Value * 1.05 / 1000);

        var radius = division / 2.0;
        var directions = new Vector3DBase[division * division];
        stemDirectionTotal = 0;
        for (int h = 0; h < division; h++)
            for (int w = 0; w < division; w++)
            {
                var x = (w - radius + 0.5) / (radius - 0.5) * sin;
                var y = -(h - radius + 0.5) / (radius - 0.5) * sin;//結晶の座標系は、X軸が右、Y軸が上、Z軸が手前なのでYを反転

                directions[h * division + w] = new Vector3DBase(x, y, -Sqrt(1 - x * x - y * y));
                if ((w - radius + 0.5) * (w - radius + 0.5) + (h - radius + 0.5) * (h - radius + 0.5) <= radius * radius)
                    stemDirectionTotal++;
            }

        //260801Cl 追加: EDX 要求は購読前に検証する (エラーで抜けるときに購読解除の後始末が要らない)
        var crystalAtRequest = FormMain.Crystal; // 261126Cl 追加
        var edxRequests = BuildEdxRequests();
        if (!ValidateEdxRequest(edxRequests, division)) return;
        // 261126Cl 追加 (codex2 査読 r2): 続行の確認の間に (Named Pipe などで) 結晶が替わったら始めない。EDX のチャネルは確認の前の結晶の元素で決めてある
        if (!ReferenceEquals(FormMain.Crystal, crystalAtRequest))
        {
            toolStripStatusLabel1.Text = LastSimulationFailure = "The crystal changed before STEM started; the request was not started.";
            return;
        }

        // 261118Cl 追加 (codex2 第 12 回): 計算中の STEM があれば、RunSTEM は黙って戻り、先の run の完了を今回の成功に数えてしまう → 理由を残して止める
        if (FormMain.Crystal.Bethe.IsSTEM_Busy)
        {
            toolStripStatusLabel1.Text = LastSimulationFailure = "STEM is already running; the new request was not started.";
            return;
        }
        //260801Cl 追加: run 中に別の結晶へ切り替わっても購読解除・結果取得が同じインスタンスを指すよう snapshot する (codex 20巡)
        stemBethe = FormMain.Crystal.Bethe;
        runningStemMatrixReal = new Matrix3D(FormMain.Crystal.MatrixReal); // 261126Cl 追加
        //260802Cl 削除: stemEdxChannelCount = edxRequests?.Length ?? 0; (StemProgressInfo.ChannelCount が全ステージに載るため不要)

        toolStripProgressBar.Maximum = stemDirectionTotal;
        stemBethe.StemProgressChanged += stemProgressChanged;
        stemBethe.StemCompleted += StemCompleted;

        try
        {
            stemBethe.RunSTEM(
                BlochNum,
                AccVol,
                Cs,
                Delta,
                STEM_SliceThickness,
                ImageSize,
                ImageResolution,
                STEM_SourceSizeFWHM,
                FormMain.Crystal.RotationMatrix,
                ThicknessArray,
                DefocusArray,
                directions,
                STEM_ConvergenceAngle,
                STEM_DetectorInnerAngle,
                STEM_DetectorOuterAngle,
                thread: STEM_Thread, // 261210Cl 追加: マクロ STEM.Threads の値 (0 = 全 CPU)
                ionizations: edxRequests,
                holzBothSides: STEM_HolzBothSides, // 261210Cl 追加 (作者の判断 (2)): マクロで設定したときだけ値がある (null = 環境変数か既定)
                // tdsKernel: STEM_TdsKernel // 261210Cl 追加 (作者の判断 (3)) // 261219Cl 変更前
                tdsKernel: STEM_TdsKernel,
                options: StemOptions()); // 261219Cl 追加: 計算の方法
        }
        catch (Exception ex)
        {
            //260801Cl 追加: RunSTEM は worker 起動前に同期 throw し得る (未収録 Z・E0 範囲外・重複チャネル)。
            //購読したまま抜けると次の run で二重購読になるので、必ず解除して UI を戻す (codex 20巡)
            stemBethe.StemProgressChanged -= stemProgressChanged;
            stemBethe.StemCompleted -= StemCompleted;
            stemBethe = null;
            toolStripStatusLabel1.Text = ex.Message;
            LastSimulationFailure = $"STEM failed: {ex.Message}"; // 261118Cl 追加 (codex2 第 10 回)
            // MessageBox.Show(ex.Message, "STEM", MessageBoxButtons.OK, MessageBoxIcon.Warning); // 261219Cl 変更: 見出しを "STEM-EDX" から (行列共有の方法が使えないときもここへ来る) // 261220Cl 変更前
            notifyRun(ex.Message, "STEM"); // 261220Cl 変更
            return;
        }

        this.buttonSimulate.Visible = false;
        this.buttonStop.Visible = true;
        this.splitContainer1.Enabled = false;
        //261105Cl 追加: 計算中はプリセット窓も操作できなくする (別窓なので splitContainer1 の無効化が及ばず、
        //計算中にプリセットでモードや条件が変わると、完了時に結果が描かれない・表示中の条件と結果が食い違うことがあった)
        FormPresets.Enabled = false;

        if (sync)
            // 260428Cl 同期マクロ呼び出し用の UI ポンプ。Macro 自体が同期 API のため、ここでは DoEvents を残す (Macro の async 化時に削除予定)
            //260802Cl 変更: 待つ相手をローカルに退避する (旧: stemBethe.IsSTEM_Busy)。DoEvents 中に StemCompleted が
            //走ると stemBethe は null になるので、次のループ条件で NullReferenceException になり得た
            //for (var running = stemBethe; running.IsSTEM_Busy;) // 261126Cl 変更前
            // 261126Cl 変更 (codex2 査読 r1): 画面の完了の処理 (StemCompleted) が終わるまで待つ。worker の IsBusy は完了の通知が BeginInvoke に
            //  積まれた (--capture) 時点で false になり、LastSimulationCompleted を立てる前にマクロへ戻っていた。stemBethe は StemCompleted の finally で null
            while (stemBethe is not null)
            {
                Application.DoEvents();
                Thread.Sleep(100);
            }
    }

    private void buttonStop_Click(object sender, EventArgs e)
    {
        //260801Cl 変更: cancel 要求だけ出し、UI の復帰は StemCompleted に任せる (worker が止まる前に設定 UI を戻すと、
        //実行中の run と食い違う条件で再実行できてしまう。codex 20巡)。旧: ここで buttonSimulate/splitContainer を戻していた
        //260802Cl 変更: 旧 `stemBethe ?? FormMain.Crystal.Bethe` は「今の結晶」へ落ちるので snapshot の意味を打ち消していた
        if (stemBethe is null) return;
        stemBethe.CancelSTEM();
        buttonStop.Enabled = false;
    }

    #region BackgroundWorkerからのProgressChanged
    private bool skipProgressChangedEvent = false;
    private void stemProgressChanged(object sender, ProgressChangedEventArgs e)
    {

        if (skipProgressChangedEvent) return;
        //260802Cl 追加: StemCompleted と同じ理由 (--capture は Application.Run 無し = 通知がスレッドプールで来る)
        if (InvokeRequired) { BeginInvoke(() => stemProgressChanged(sender, e)); return; }
        //260802Cl 変更: 文字列前方一致 (旧: var message = (string)e.UserState; message.StartsWith("Calculating I_EDX(Q)") …) を廃し
        //型付き StemProgressInfo で分岐する (設計書 §5.9-8)。旧実装は Stage5 のチャネル番号を " (ch i/n)" から
        //Substring でパースしており、書式が変わると負長で落ちる経路が残っていた。
        if (e.UserState is not StemProgressInfo info) return;
        //260802Cl 追加: 以降は必ず finally でフラグを戻す (途中で例外が出るとフラグが立ちっぱなしになり、
        //以後の進捗表示が一切更新されなくなっていた。codex 22巡)
        skipProgressChangedEvent = true;
        try
        {

        long s1 = sw1.ElapsedMilliseconds, s2 = sw2.ElapsedMilliseconds, s3 = sw3.ElapsedMilliseconds, s4 = sw4.ElapsedMilliseconds;

        var current = info.Fraction;//ステージ内進捗 0-1 (旧: 0-1E6 の ProgressPercentage)
        //260801Cl 追加: Stage4 と Stage5 (EDX) の配分。EDX チャネル 1 本を Stage4 の 1/3 の重みとみなす (§5.9-8。
        //暫定係数で、実測 ETA モデルではない)。ch=0 なら Stage4 が従来どおり 20-100%
        //260802Cl 変更: チャネル数は GUI のチェック状態 (旧 stemEdxChannelCount フィールド) ではなく run の要求そのものから取る
        var edxCh = info.ChannelCount;
        var stage4Span = 0.80 * 3 / (3 + edxCh);
        var edxSpan = 0.80 / (3 + edxCh);
        //残り時間は etaFrac==0 で 0 除算になるので、進捗が出るまでは「推定中」にする。
        //260802Cl 変更: 残り時間の基準を「表示している %」と分けた。Stage5 の sw5 は全チャネル通算で進むので、
        //チャネル内 Fraction で割ると 2 本目以降の残り時間が大幅な過大評価になる (codex 22巡)
        double etaFrac = current;
        string Remaining(double sec) => etaFrac > 0 ? $"wait for more {sec * (1 - etaFrac) / etaFrac:f1} s" : "estimating…";

        //ステージ表示・進捗バー・残り時間の組み立ては全ステージ共通なので、分岐では「どの時計を動かすか」と
        //「バーの位置」と「ステージ文」だけを決める
        double sec, totalsec, bar;
        string stage;
        switch (info.Stage)
        {
            case StemStage.IonizationQ://Stage 5 (STEM-EDX の別 q パス)
                if (sw1.IsRunning) sw1.Stop();
                if (sw2.IsRunning) sw2.Stop();
                if (sw3.IsRunning) sw3.Stop();
                if (sw4.IsRunning) sw4.Stop();
                if (!sw5.IsRunning) sw5.Restart();
                sec = sw5.ElapsedMilliseconds / 1000.0;
                totalsec = (s1 + s2 + s3 + s4) / 1000.0 + sec;
                etaFrac = edxCh > 0 ? (info.ChannelIndex + current) / edxCh : current;//sw5 は全チャネル通算なので分母も全チャネル
                bar = Math.Min(0.20 + stage4Span + (info.ChannelIndex + current) * edxSpan, 1.0);
                //260802Cl: 型付きになったのでチャネル名も出せる (旧: 番号だけ)
                stage = $"Stage 5: Calculating I_EDX(Q) {info.Channel?.ShortLabel} {(edxCh > 1 ? $"({info.ChannelIndex + 1}/{edxCh}) " : "")}. ";
                break;
            case StemStage.InelasticQ:
                if (sw1.IsRunning) sw1.Stop();
                if (sw2.IsRunning) sw2.Stop();
                if (sw3.IsRunning) sw3.Stop();
                if (!sw4.IsRunning) sw4.Restart();
                sec = s4 / 1000.0;
                totalsec = sec + (s1 + s2 + s3) / 1000.0;
                bar = current * stage4Span + 0.2;
                stage = "Stage 4: Calculating I_inelastic(Q).  ";
                break;
            case StemStage.PotentialMatrix:
                if (sw1.IsRunning) sw1.Stop();
                if (sw2.IsRunning) sw2.Stop();
                if (!sw3.IsRunning) sw3.Restart();
                sec = s3 / 1000.0;
                totalsec = sec + (s1 + s2) / 1000.0;
                bar = current * 0.01 + 0.19;
                stage = "Stage 3: Calculating U' matrix.  ";
                break;
            case StemStage.ElasticQ:
                if (sw1.IsRunning) sw1.Stop();
                if (!sw2.IsRunning) sw2.Restart();
                sec = s2 / 1000.0;
                totalsec = sec + s1 / 1000.0;
                bar = current * 0.01 + 0.18;
                stage = "Stage 2: Calculating I_elastic(Q).  ";
                break;
            case StemStage.EigenSolve:
                sec = totalsec = s1 / 1000.0;
                bar = current * 0.18;
                stage = $"Stage 1: Calculating Tg for {stemDirectionTotal} directions ({info.SolverLabel}).";
                break;
            case StemStage.CosetMatrix: // 261219Cl 追加: 行列共有の方法は段が 1 つ (弾性と TDS を 1 つの行列ごとに一度に求める)
                sec = totalsec = s1 / 1000.0;
                bar = current;
                stage = $"Calculating scattering matrices ({info.SolverLabel}).";
                break;
            //260802Cl 変更: 未知のステージを Stage1 として表示しない (旧: default が EigenSolve 扱いだったので、
            //将来ステージが増えたとき「Stage 1」と誤表示し、しかも sw1 を動かしてしまう。codex 22巡)
            default:
                return;
        }
        toolStripProgressBar.Value = (int)(bar * toolStripProgressBar.Maximum);
        toolStripStatusLabel1.Text = $"Elapsed time : {totalsec:f1} s  {stage}";
        toolStripStatusLabel2.Text = $"{current * 100:f1} % completed,  {Remaining(sec)}";
        // 260428Cl Application.DoEvents() を削除 (BackgroundWorker の ProgressChanged は UI スレッドで動作するため不要)
        }
        finally { skipProgressChangedEvent = false; }
    }
    #endregion

    #region BackgroundWorkerからのstemCompleted
    private void StemCompleted(object sender, RunWorkerCompletedEventArgs e)
    {
        //260802Cl 追加: --capture は Application.Run を回さないため UI スレッドに SynchronizationContext が無く、
        //BackgroundWorker の完了通知がスレッドプールで来る。そのまま UI を触ると「別スレッドで作られたコントロールは
        //親にできない」で落ちたり、描画しても画面に反映されなかったりする (実機で両方踏んだ)。
        //通常起動 (Application.Run あり) では InvokeRequired=false なので、この分岐は素通りする
        if (InvokeRequired) { BeginInvoke(() => StemCompleted(sender, e)); return; }

        //260801Cl 変更: 購読解除は run を開始したインスタンスに対して行う (run 中に結晶が切り替わっても取り違えない)。
        //旧: FormMain.Crystal.Bethe を都度参照していた
        //260802Cl 変更: フォールバックを外す (run を開始したインスタンス以外から購読解除すると取り違える)
        var bethe = stemBethe;
        if (bethe is not null)
        {
            bethe.StemCompleted -= StemCompleted;
            bethe.StemProgressChanged -= stemProgressChanged;
        }
        try // 261126Cl 追加 (codex2 査読 r1): 描画などで例外が出ても、ボタンの復帰と窓の予約の解除 (stemBethe = null) は必ず行う (同期の待ちが終わらなくなる)
        {
            long s1 = sw1.ElapsedMilliseconds, s2 = sw2.ElapsedMilliseconds, s3 = sw3.ElapsedMilliseconds, s4 = sw4.ElapsedMilliseconds, s5 = sw5.ElapsedMilliseconds;

            //260801Cl 追加: e.Error を e.Cancelled より先に見る (旧実装は e.Error を確認しておらず、
            //worker が例外で落ちても「完了」として旧結果を再描画していた。codex 20巡)
            if (e.Error is not null)
            {
                toolStripStatusLabel1.Text = $"Failed: {e.Error.Message}";
                LastSimulationFailure = $"STEM failed (the previous image is kept): {e.Error.Message}"; // 261118Cl 追加 (codex2 第 10 回)
                //260802Cl 追加: STEM-EDX は native 全スライス streaming 経路限定で、条件を外れると NotSupportedException になる。
                //生の英語メッセージだけでは何を直せばよいか分からないので、操作に翻訳して案内する (設計書 §5.9.1-7)。
                //260802Cl 変更: 経路一本化で slice 数や波数の制約は消えた。残るのは native ヘルパ (Crystallography.Native) が
                //無い環境だけで、これは利用者の操作では直せないので案内文もその旨に寄せる。
                //var msg = e.Error is NotSupportedException // 261105Cl 変更前 (案内が経路一本化の前の「スライス数が多すぎる」のままだった)
                //    ? Loc(en: "STEM-EDX could not run with these settings: the number of depth slices is too large for the calculation path it needs.\r\nIncrease 'Slice thickness (TDS)', reduce the specimen thickness, or increase 'Diffracted waves'.",
                //          ja: "この設定では STEM-EDX を実行できません。深さ方向のスライス数が、必要な計算経路に対して多すぎます。\r\n「スライス厚 (TDS)」を大きくするか、試料の厚さを減らすか、「回折波」の数を増やしてください。",
                //          de: "STEM-EDX konnte mit diesen Einstellungen nicht laufen: die Zahl der Tiefenschichten ist für den benötigten Rechenweg zu groß.\r\nErhöhen Sie 'Schichtdicke (TDS)', verringern Sie die Probendicke oder erhöhen Sie 'Wellen'.",
                //          fr: "STEM-EDX n'a pas pu s'exécuter avec ces réglages : le nombre de tranches en profondeur est trop grand pour le chemin de calcul requis.\r\nAugmentez « Épaisseur de tranche (TDS) », réduisez l'épaisseur de l'échantillon ou augmentez le nombre d'ondes.",
                //          es: "STEM-EDX no pudo ejecutarse con estos ajustes: el número de capas en profundidad es demasiado grande para la ruta de cálculo necesaria.\r\nAumente 'Espesor de capa (TDS)', reduzca el espesor de la muestra o aumente el número de ondas.",
                //          pt: "O STEM-EDX não pôde ser executado com estas definições: o número de fatias em profundidade é grande demais para o caminho de cálculo necessário.\r\nAumente 'Espessura da fatia (TDS)', reduza a espessura da amostra ou aumente o número de ondas.",
                //          it: "STEM-EDX non ha potuto essere eseguito con queste impostazioni: il numero di fette in profondità è troppo grande per il percorso di calcolo richiesto.\r\nAumentare 'Spessore della fetta (TDS)', ridurre lo spessore del campione o aumentare il numero di onde.",
                //          ru: "STEM-EDX не удалось запустить с этими настройками: число слоёв по глубине слишком велико для требуемого пути расчёта.\r\nУвеличьте «Толщина слоя (TDS)», уменьшите толщину образца или увеличьте число волн.",
                //          zhHans: "当前设置无法运行 STEM-EDX：深度方向的切片数对所需的计算路径而言过多。\r\n请增大「切片厚度 (TDS)」、减小试样厚度，或增加衍射波数。",
                //          zhHant: "目前設定無法執行 STEM-EDX：深度方向的切片數對所需的計算路徑而言過多。\r\n請增大「切片厚度 (TDS)」、減小試樣厚度，或增加繞射波數。",
                //          ko: "현재 설정으로는 STEM-EDX 를 실행할 수 없습니다. 깊이 방향 슬라이스 수가 필요한 계산 경로에 비해 너무 많습니다.\r\n「슬라이스 두께 (TDS)」를 크게 하거나, 시료 두께를 줄이거나, 회절파 수를 늘리세요.")
                //    : e.Error.Message;
                //261105Cl 変更: NotSupportedException は今は「native ヘルパが使えない」ときだけ (BetheMethod.StemDoWork)。
                //実行前の ValidateEdxRequest で止めるようにしたので通常は来ないが、来たときも実際の原因を案内する
                var msg = e.Error is NotSupportedException
                    ? Loc(en: "STEM-EDX could not run: it requires the native library (Crystallography.Native), which is not available in this session (it could not be loaded, or it is turned off in Options).\r\nClear the checkbox to run without EDX.",
                          ja: "STEM-EDX を実行できませんでした。ネイティブライブラリ (Crystallography.Native) が必要ですが、このセッションでは使えません (読み込めなかったか、オプションで無効にされています)。\r\nEDX なしで実行するにはチェックを外してください。",
                          de: "STEM-EDX konnte nicht laufen: es benötigt die native Bibliothek (Crystallography.Native), die in dieser Sitzung nicht verfügbar ist (sie konnte nicht geladen werden oder ist in den Optionen ausgeschaltet).\r\nDeaktivieren Sie das Kontrollkästchen, um ohne EDX zu rechnen.",
                          fr: "STEM-EDX n'a pas pu s'exécuter : il nécessite la bibliothèque native (Crystallography.Native), qui n'est pas disponible dans cette session (elle n'a pas pu être chargée ou elle est désactivée dans les Options).\r\nDécochez la case pour calculer sans EDX.",
                          es: "STEM-EDX no pudo ejecutarse: requiere la biblioteca nativa (Crystallography.Native), que no está disponible en esta sesión (no se pudo cargar o está desactivada en Opciones).\r\nDesmarque la casilla para calcular sin EDX.",
                          pt: "O STEM-EDX não pôde ser executado: requer a biblioteca nativa (Crystallography.Native), que não está disponível nesta sessão (não pôde ser carregada ou está desativada em Opções).\r\nDesmarque a caixa para calcular sem EDX.",
                          it: "STEM-EDX non ha potuto essere eseguito: richiede la libreria nativa (Crystallography.Native), che non è disponibile in questa sessione (non è stato possibile caricarla oppure è disattivata in Opzioni).\r\nDeselezionare la casella per calcolare senza EDX.",
                          ru: "Не удалось выполнить STEM-EDX: требуется нативная библиотека (Crystallography.Native), которая недоступна в этом сеансе (её не удалось загрузить или она отключена в меню Параметры).\r\nСнимите флажок, чтобы считать без EDX.",
                          zhHans: "无法运行 STEM-EDX：需要原生库 (Crystallography.Native)，但本次会话中不可用（无法加载，或已在选项中关闭）。\r\n取消勾选可在不计算 EDX 的情况下运行。",
                          zhHant: "無法執行 STEM-EDX：需要原生程式庫 (Crystallography.Native)，但本次工作階段中無法使用（無法載入，或已在選項中關閉）。\r\n取消勾選可在不計算 EDX 的情況下執行。",
                          ko: "STEM-EDX 를 실행할 수 없습니다. 네이티브 라이브러리 (Crystallography.Native) 가 필요하지만 이 세션에서는 사용할 수 없습니다 (로드할 수 없었거나 옵션에서 꺼져 있습니다).\r\nEDX 없이 실행하려면 체크를 해제하세요.")
                    : e.Error.Message;
                // MessageBox.Show(msg, "STEM", MessageBoxButtons.OK, MessageBoxIcon.Warning); // 261220Cl 変更前
                notifyRun(msg, "STEM"); // 261220Cl 変更
            }
            else if (!e.Cancelled)
            {
                //260802Cl 追加: 表示元をこの run の結果 1 個に固定する (設計書 §5.9.1-5)。
                //失敗・cancel では更新しない = 次の成功 run まで前回の表示を保つ。以後 ComboBox も左右の像も
                //厚み/デフォーカスのラベルも、すべてこの snapshot から作る
                displayedStemResult = bethe?.ResultStem;
                displayedStemMatrixReal = runningStemMatrixReal; // 261126Cl 追加: 表示の結果と格子は同じ run のもの
                //260801Cl 追加: 特性 X 線の ComboBox は「今回の run が公開した EdxSignals」から作る (GeneratePseudBitmap より先に)
                RenewEdxDisplayList();
                //260802Cl 追加: --capture が元素マップのスクショを撮るための切替 (通常操作では常に false)
                //判定に radioButtonSTEM_target_EDX.Enabled は使えない: Enabled の getter は「実効値」で、
                //この時点ではまだ splitContainer1.Enabled=false (計算中の UI ロック) なので必ず false になる
                if (CaptureSelectEdxAfterRun && EdxDisplayAvailable)
                {
                    radioButtonSTEM_target_EDX.Checked = true;
                    // 261128Cl 追加: 見本の図では表示する特性 X 線も選ぶ
                    if (CaptureEdxChannel != null)
                        for (int i = 0; i < comboBoxEdxDisplay.Items.Count; i++)
                            if ($"{comboBoxEdxDisplay.Items[i]}".StartsWith(CaptureEdxChannel, StringComparison.Ordinal)) { comboBoxEdxDisplay.SelectedIndex = i; break; }
                }
                //SendImage(ThicknessArray.Length, DefocusArray.Length, FormMain.Crystal.Bethe.STEM_Image, ImageSize.Width, ImageSize.Height);
                GeneratePseudBitmap();


                toolStripProgressBar.Value = toolStripProgressBar.Maximum;
                LastSimulationCompleted = true; // 261118Cl 追加 (codex2 第 11 回)
                LastCompletedImageMode = ImageModes.STEM; // 261118Cl 追加 (codex2 第 13 回)
                toolStripStatusLabel1.Text = $"Completed! Total elapsed time: {(s1 + s2 + s3 + s4 + s5) / 1000.0:f1} s"; // 260520Cl: typo fix (ellapsed → elapsed)
                if (displayedStemResult?.NegativeNotes is { Length: > 0 }) // 261220Cl 追加 (codex2 a31 §1-1): 欄は右端で切れるので前のほうに。詳細はツールチップ
                    toolStripStatusLabel1.Text += "  Negative intensities were set to 0 (see the tooltip)";
                if (displayedStemResult?.Coset is { EdxBasisReduced: true }) toolStripStatusLabel1.Text += "  EDX basis reduced (see the tooltip)"; // 261220Cl 追加 (codex2 a50 ②): メモリなどの都合で、EDX の基底を既定より狭めたとき
                if (displayedStemResult?.Method != StemMethod.Coset) // 261219Cl 追加: 行列共有の方法は段が 1 つ
                    toolStripStatusLabel1.Text += $"  Stage 1: {s1 / 1000.0:f1} s  Stage 2: {s2 / 1000.0:f1} s  Stage 3: {s3 / 1000.0:f1} s  Stage 4: {s4 / 1000.0:f1} s";
                if (s5 > 0) toolStripStatusLabel1.Text += $"  Stage 5 (EDX): {s5 / 1000.0:f1} s";//260801Cl 追加
                // 261207Cl 追加 (B1 の STEM): 異方性の原子のプローブの伝播に使った吸収の形。欄は短く、詳細はツールチップ (CBED と同じ)
                //if (!string.IsNullOrEmpty(displayedStemResult?.AbsorptionDetail))
                //{
                //    toolStripStatusLabel1.Text += "  Absorption: displacement tensor";
                //    toolStripStatusLabel1.ToolTipText = "Absorption: " + displayedStemResult.AbsorptionDetail;
                //}
                //else toolStripStatusLabel1.ToolTipText = "";
                // 261210Cl 変更 (作者の判断 (1)): 使った基底の短い句を欄の末尾に足し、詳しい内訳を吸収の詳細と並べてツールチップへ
                var tips = new List<string>();
                //if (!string.IsNullOrEmpty(displayedStemResult?.AbsorptionDetail)) // 261212Cl 変更前 (5 行)
                //{
                //    toolStripStatusLabel1.Text += "  Absorption: displacement tensor";
                //    tips.Add("Absorption: " + displayedStemResult.AbsorptionDetail);
                //}
                // 261212Cl 変更 (束 S1.4): 変位テンソルの吸収に加えて、既定と違う設定 (イオンの散乱因子・研究用の環境変数など) も欄に出し、条件の全文をツールチップに
                if (displayedStemResult?.Run is { } run)
                {
                    if (run.Conditions.StaticLattice) toolStripStatusLabel1.Text += "  Static lattice (TDS = 0)"; // 261220Cl 追加
                    if (run.ShortText != "") toolStripStatusLabel1.Text += "  " + run.ShortText;
                    tips.Add(run.DetailText);
                }
                if (displayedStemResult?.Basis is { } basis)
                {
                    if (displayedStemResult.MethodReason != "") toolStripStatusLabel1.Text += $"  Per direction ({displayedStemResult.MethodReason})"; // 261219Cl 追加
                    toolStripStatusLabel1.Text += "  " + basis.ShortText;
                    tips.Add(basis.DetailText);
                }
                if (displayedStemResult?.Coset is { } coset) // 261219Cl 追加
                {
                    toolStripStatusLabel1.Text += "  " + coset.ShortText;
                    tips.Add(coset.DetailText);
                }
                // 261210Cl 追加 (codex2 第 11 回 §2): プローブの伝播で晶帯軸の対称を使ったとき、解いた代表の方向の数
                if (!string.IsNullOrEmpty(displayedStemResult?.SymmetryDetail))
                    tips.Add("Probe propagation: " + displayedStemResult.SymmetryDetail);
                tips.AddRange(displayedStemResult?.NegativeNotes ?? []); // 261220Cl 追加
                tips.Insert(0, toolStripStatusLabel1.Text.Trim()); // 261210Cl 追加 (査読 12-10): 欄の全文 (Spring の欄は右端で切れるので)
                // toolStripStatusLabel1.ToolTipText = string.Join(Environment.NewLine + Environment.NewLine, tips); // 261212Cl 変更前
                toolStripStatusLabel1.ToolTipText = stemStatusTip = string.Join(Environment.NewLine + Environment.NewLine, tips); // 261212Cl 変更
                RenewStemBasisLabels();

            }
            else
            {
                toolStripStatusLabel1.Text = $"Interrupted! Total elapsed time: {(s1 + s2 + s3 + s4 + s5) / 1000.0:f1} s"; // 260520Cl: typo fix (Interupted → Interrupted, ellapsed → elapsed)
            }
        }
        finally // 261126Cl 追加
        {
            toolStripStatusLabel2.Text = "";
            this.buttonSimulate.Visible = true;
            this.buttonStop.Visible = false;
            this.buttonStop.Enabled = true;//260801Cl 追加 (buttonStop_Click で無効化した分を戻す)
            this.splitContainer1.Enabled = true;
            FormPresets.Enabled = true;//261105Cl 追加 (simulateSTEM で無効化した分を戻す)
            stemBethe = null;//260801Cl 追加
            //260801Cl 修正: sw3 の Stop/Reset が 2 回書かれ sw4 が reset されていなかった (旧: sw3.Reset(); sw3.Reset();)
            sw1.Stop(); sw1.Reset(); sw2.Stop(); sw2.Reset(); sw3.Stop(); sw3.Reset(); sw4.Stop(); sw4.Reset(); sw5.Stop(); sw5.Reset();
        }
        // 260428Cl Application.DoEvents() を削除 (RunWorkerCompleted は UI スレッドで動作するため不要)
    }

    #endregion

    #endregion;

    #region HREMシミュレーション
    /// <summary>261118Cl 追加 (codex2 第 10 回): 直前の像の計算 (HRTEM・ポテンシャル・STEM) の失敗の文 (成功・計算中は null)。
    /// 失敗しても前の像は残るので、マクロの Simulate はこれを見て失敗を呼び出し元へ返す (前の像を今回のものとして保存させない)</summary>
    public string LastSimulationFailure { get; private set; }
    /// <summary>261118Cl 追加 (codex2 第 11 回): 直前の像の計算が今回の像を作り終えたか (取消・入力の拒否・絞りの中の反射の不足などで像を作らなかったら false)。
    /// マクロの Simulate はこれで決める (失敗の文が無くても、今回の像が無ければ前の像を保存させない)</summary>
    public bool LastSimulationCompleted { get; private set; }
    /// <summary>261118Cl 追加 (codex2 第 13 回): 最後に作り終えた像のモード (HRTEM・ポテンシャル・STEM)。マクロの保存はモードも照合する</summary>
    public ImageModes? LastCompletedImageMode { get; private set; }
    /// <summary>261212Cl 追加 (束 S1.4): 今グリッドに表示している (保存する) 像の種類。最後に計算した種類と違うことがある (モードを戻して表示だけを作り直したとき)</summary>
    public ImageModes? DisplayedImageMode { get; private set; }

    public void SimulateHRTEM(bool realtimeMode = false)
    {
        // 261118Cl 追加 (codex2 第 9 回): 動力学の計算の数値の失敗は操作全体で受け、今回の像を出さずに状態の欄へ出す (前の像は残るのでその旨も)
        LastSimulationFailure = null; // 261118Cl 追加 (codex2 第 10 回)
        LastSimulationCompleted = false; // 261118Cl 追加 (codex2 第 11 回)
        try { SimulateHRTEMCore(realtimeMode); }
        // catch (NumericFailureException ex) { toolStripStatusLabel1.Text = $"HRTEM failed (the previous image is kept): {ex.Message}"; } // 261118Cl 変更前
        catch (NumericFailureException ex) { toolStripStatusLabel1.Text = LastSimulationFailure = $"HRTEM failed (the previous image is kept): {ex.Message}"; } // 261118Cl 変更: 文を残す
    }

    /// <summary>261118Cl 追加: SimulateHRTEM の本体 (旧の SimulateHRTEM の中身。数値の失敗の受けを外側に置くため分けた)</summary>
    private void SimulateHRTEMCore(bool realtimeMode)
    {
        sw1.Restart();

        //if (ThicknessArray == null || DefocusArray == null) return; // 261124Cl 変更前: 連続膜厚で欄が空だと長さ 0 の配列が返り、次の ThicknessArray[0] で例外になった (codex2 第 2 回 C2-11)
        if (ThicknessArray is not { Length: > 0 } || DefocusArray is not { Length: > 0 }) return; // 261124Cl

        Beams = FormMain.Crystal.Bethe.GetDifractedBeamAmpriltudes(BlochNum, AccVol, FormMain.Crystal.RotationMatrix, ThicknessArray[0]);

        //LTF(レンズ伝達関数)を計算 && apertureの外にあるbeamを除外
        BeamsInside = BetheMethod.ExtractInsideBeams(Beams, AccVol, HRTEM_ObjAperRadius, HRTEM_ObjAperX, HRTEM_ObjAperY);
        if (BeamsInside.Length < 2)//絞りに入るスポットが2未満の時は、警告を出してリターン
        {
            if (!realtimeMode)
                // MessageBox.Show("Obj. Aper. size is too small. Try again after increase the value!"); // 261220Cl 変更前
                notifyRun("Obj. Aper. size is too small. Try again after increase the value!", ""); // 261220Cl 変更
            return;
        }

        FormMain.Crystal.Bethe.GetHRTEMImage(
            BlochNum,
            AccVol,
            FormMain.Crystal.RotationMatrix,
            (HRTEM_ObjAperRadius, HRTEM_ObjAperX, HRTEM_ObjAperY),
            ImageSize,
            ImageResolution,
            Cs,
            HRTEM_Beta,
            Delta,
            ThicknessArray,
            DefocusArray,
            HRTEM_Mode == HRTEM_Modes.Quasi,
            //Native); // 261105Cl 変更前
            native: true);//261105Cl 変更 (監査 E12): 画面の切替を廃止。実際に native を使うかは BetheMethod.EigenEnabled (NativeWrapper.Enabled と Options) が決める

        var temp = sw1.ElapsedMilliseconds;
        //toolStripStatusLabel1.Text += $"Generation of HRTEM images: {sw1.ElapsedMilliseconds} ms,   "; // 261105Cl 変更前
        //261105Cl 変更: 追記でなく代入 (リアルタイム計算の RotationChanged → SimulateHRTEM(true) は Simulate() を通らず欄を空にしないので、
        //回転のたびに文字列が伸び続けていた。ポテンシャル像と同じ書き方)
        toolStripStatusLabel1.Text = $"Generation of HRTEM images: {sw1.ElapsedMilliseconds} ms,   ";

        // displayedHrtemImages = FormMain.Crystal.Bethe.ResultHRTEM.Image; // 261211Cl 追加 (マクロ HRTEM.GetImageValues が読む) // 261212Cl 変更前
        var r = FormMain.Crystal.Bethe.ResultHRTEM; // 261212Cl 変更: 描き直しとマクロが読む 1 組
        displayedHrtem = (r.Size, r.Resolution, r.Thicknesses, r.Defocusses, r.rot * FormMain.Crystal.MatrixReal, r.Image, FormMain.Crystal.Bethe.HrtemRunInfo);
        GeneratePseudBitmap();

        toolStripStatusLabel1.Text += $"Drawing: {sw1.ElapsedMilliseconds - temp} ms";
        // 261212Cl 追加 (束 S1.4): 既定と違う設定を欄に、条件の全文をツールチップに (STEM と同じ)
        if (displayedHrtem?.Run is { } run)
        {
            if (run.ShortText != "") toolStripStatusLabel1.Text += "  " + run.ShortText;
            toolStripStatusLabel1.ToolTipText = hrtemStatusTip = toolStripStatusLabel1.Text.Trim() + "\r\n\r\n" + run.DetailText;
        }
        LastSimulationCompleted = true; // 261118Cl 追加 (codex2 第 11 回): 今回の像を作り終えた
        LastCompletedImageMode = ImageModes.HRTEM; // 261118Cl 追加 (codex2 第 13 回)
    }
    #endregion

    #region ポテンシャルシミュレーション
    /// <summary>261105Cl 追加: 最後に計算したポテンシャル像と、その計算条件 (表示の切替で、計算し直さずに描き直すため)</summary>
    private (double[][] Images, bool MagAndPhase, Matrix3D Mat, Size Size, double Resolution)? potentialResult;

    //private void simulatePotential(bool realtimeMode = false) // 261105Cl 変更前
    /// <param name="redrawOnly">261105Cl 追加: true なら前回の計算結果 (potentialResult) を今の表示の選択で描き直すだけ</param>
    private void simulatePotential(bool realtimeMode = false, bool redrawOnly = false)
    {
        // 261118Cl 追加 (codex2 第 9 回): 数値の失敗は操作全体で受ける (今回の像を出さない)
        LastSimulationFailure = null; // 261118Cl 追加 (codex2 第 10 回)
        // LastSimulationCompleted = false; // 261118Cl 追加 (codex2 第 11 回) // 261118Cl 変更前 (第 14 回)
        if (!redrawOnly) LastSimulationCompleted = false; // 261118Cl 変更 (codex2 第 14 回): 表示だけの描き直しは、前の計算の成功の印を変えない
        try { simulatePotentialCore(realtimeMode, redrawOnly); }
        // catch (NumericFailureException ex) { toolStripStatusLabel1.Text = $"Potential image failed (the previous image is kept): {ex.Message}"; } // 261118Cl 変更前
        catch (NumericFailureException ex) { toolStripStatusLabel1.Text = LastSimulationFailure = $"Potential image failed (the previous image is kept): {ex.Message}"; } // 261118Cl 変更: 文を残す
    }

    /// <summary>261118Cl 追加: simulatePotential の本体 (旧の中身)</summary>
    private void simulatePotentialCore(bool realtimeMode, bool redrawOnly)
    {
        sw1.Restart();

        if (!checkBoxPotentialUg.Checked && !checkBoxPotentialUgPrime.Checked) return;

        //261105Cl 変更: 計算は redrawOnly でないとき、または前回と量が違うとき (振幅・位相 ⇔ 実部・虚部) だけ
        if (!redrawOnly || potentialResult is not { } last || last.MagAndPhase != radioButtonPotentialModeMagAndPhase.Checked)
        {
            //Beams = FormMain.Crystal.Bethe.GetDifractedBeamAmpriltudes(BlochNum, AccVol, FormMain.Crystal.RotationMatrix, ThicknessArray[0]); // 261105Cl 変更前
            //261105Cl 変更: ポテンシャル像は Ug・U'g だけで決まり厚みに依らないので、単一モードの厚みを渡す。
            //旧: ThicknessArray はこのモードでは隠れているシリーズ画像の厚みリストを読み、リストが不正だと null → NullReferenceException
            Beams = FormMain.Crystal.Bethe.GetDifractedBeamAmpriltudes(BlochNum, AccVol, FormMain.Crystal.RotationMatrix, Thickness);
            //var images = FormMain.Crystal.Bethe.GetPotentialImage(Beams, ImageSize, ImageResolution, radioButtonPotentialModeMagAndPhase.Checked); // 261105Cl 変更前
            potentialResult = (FormMain.Crystal.Bethe.GetPotentialImage(Beams, ImageSize, ImageResolution, radioButtonPotentialModeMagAndPhase.Checked),
                radioButtonPotentialModeMagAndPhase.Checked, FormMain.Crystal.RotationMatrix * FormMain.Crystal.MatrixReal, ImageSize, ImageResolution);
        }
        //261105Cl 変更: 以降は計算したときの像・方位・大きさ・解像度で描く (描き直しで今の入力欄の値と混ざらないように)
        var (images, _, mat, size, resolution) = potentialResult.Value;

        //画像が上下左右反転 (180度回転) しているみたいなので、処理 20230304
        //なぜかまた上下左右反転 (180度回転) しているみたいなので、削除 20241101
        //for (int i = 0; i < images.Length; i++)
        //    images[i] = [.. images[i].Reverse()];


        var temp = sw1.ElapsedMilliseconds;
        toolStripStatusLabel1.Text = $"Generation of Potential images: {temp} ms,   ";

        //最大値、最小値の設定
        // double max = radioButtonPotentialModeMagAndPhase.Checked ? Max(images[0].Max(), images[2].Max()) : Max(Abs(images.Max(d => d.Max())), Abs(images.Min(d => d.Min()))); // 261111Cl 変更前 (SimdLinq)
        double max = radioButtonPotentialModeMagAndPhase.Checked ? Max(images[0].Max(), images[2].Max()) : Max(Abs(images.Max(d => d.Max())), Abs(DoubleEx.Min(images))); // 261111Cl 変更: 最小は NaN を除いて求める (作者判断。Max は標準 LINQ が NaN を無視する)
        double min = radioButtonPotentialModeMagAndPhase.Checked ? 0 : -max;

        //トラックバー設定
        SkipEvent = true;
        trackBarAdvancedMax.Value = trackBarAdvancedMin.Maximum = trackBarAdvancedMax.Maximum = max;
        trackBarAdvancedMin.Value = trackBarAdvancedMin.Minimum = trackBarAdvancedMax.Minimum = min;
        trackBarAdvancedMax.UpDown_Increment = trackBarAdvancedMin.UpDown_Increment = (max - min) / 100.0;
        SkipEvent = false;

        //作成したイメージをPseudoBitmapに変換
        //var mat = FormMain.Crystal.RotationMatrix * FormMain.Crystal.MatrixReal; // 261105Cl 変更前 (mat は potentialResult から)
        //int width = ImageSize.Width, height = ImageSize.Height; // 261105Cl 変更前
        int width = size.Width, height = size.Height; // 261105Cl 変更
        var range = Enumerable.Range(0, 2).ToList();
        var pseudo = range.Select(_ => range.Select(_ => new PseudoBitmap()).ToList()).ToList();

        //振幅と位相モードの時
        if (radioButtonPotentialModeMagAndPhase.Checked)
            //foreach (var (i, j, text) in new[] { (0, 0, "Ug magnitude"), (0, 1, "Ug phase"), (1, 0, "U'g magnitude"), (1, 1, "Ug phase") }) // 261105Cl 変更前: U'g の位相ペインが "Ug phase" になっていた
            foreach (var (i, j, text) in new[] { (0, 0, "Ug magnitude"), (0, 1, "Ug phase"), (1, 0, "U'g magnitude"), (1, 1, "U'g phase") }) // 261105Cl 修正
            {
                var src = j == 0 ? images[i * 2 + j] : images[i * 2 + j].Select(d => d / Math.PI * 180).ToArray();
                pseudo[i][j] = new PseudoBitmap(src, width)
                {
                    MaxValue = j == 0 ? max : 180,
                    MinValue = j == 0 ? min : -180,
                    //Tag = new ImageInfo(width, height, ImageResolution, mat, text, j == 1), // 261105Cl 変更前
                    Tag = new ImageInfo(width, height, resolution, mat, text, j == 1, valueMeaning: $"{text} of the crystal potential in {(j == 0 ? "nm^-2" : "degrees")}"), // 261105Cl 変更: 計算したときの解像度 // 261212Cl valueMeaning
                    Scale = j == 0 ?
                    (comboBoxScaleColorScale.SelectedIndex == 0 ? PseudoBitmap.Scales.GrayLinear : PseudoBitmap.Scales.ColdWarmLinear) :
                    PseudoBitmap.Scales.RotationLinear
                };
            }
        //実数と虚数モードの時
        else
            foreach (var (i, j, text) in new[] { (0, 0, "Ug real"), (0, 1, "Ug imag"), (1, 0, "U'g real"), (1, 1, "U'g imag") })
                pseudo[i][j] = new PseudoBitmap(images[i * 2 + j], width)
                {
                    MaxValue = max,
                    MinValue = min,
                    //Tag = new ImageInfo(width, height, ImageResolution, mat, text), // 261105Cl 変更前
                    Tag = new ImageInfo(width, height, resolution, mat, text, valueMeaning: $"{text} of the crystal potential in nm^-2"), // 261105Cl 変更: 計算したときの解像度 // 261212Cl valueMeaning
                    Scale = comboBoxScaleColorScale.SelectedIndex == 0 ? PseudoBitmap.Scales.GrayLinear : PseudoBitmap.Scales.ColdWarmLinear
                };

        //チェック状況に応じて、削除
        if (!checkBoxPotentialUg.Checked)
            pseudo.RemoveAt(0);
        else if (!checkBoxPotentialUgPrime.Checked)
            pseudo.RemoveAt(1);

        if ((radioButtonPotentialModeRealAndImag.Checked && radioButtonPotentialShowReal.Checked) ||
            (radioButtonPotentialModeMagAndPhase.Checked && radioButtonPotentialShowMag.Checked))
            pseudo.ForEach(p => p.RemoveAt(1));
        else if ((radioButtonPotentialModeRealAndImag.Checked && radioButtonPotentialShowImag.Checked) ||
            (radioButtonPotentialModeMagAndPhase.Checked && radioButtonPotentialShowPhase.Checked))
            pseudo.ForEach(p => p.RemoveAt(0));

        //resultに格納して、ScalablePictureboxに転送
        var result = new PseudoBitmap[pseudo.Count, pseudo[0].Count];
        for (int r = 0; r < pseudo.Count; r++)
            for (int c = 0; c < pseudo[0].Count; c++)
                result[r, c] = pseudo[r][c];

        SetPseudoBitamap(result);
        //261105Cl 追加: ぼかしにチェックが入っていれば、作り直した像にも掛ける (HRTEM/STEM の GeneratePseudBitmap と同じ)
        if (checkBoxGaussianBlur.Checked)
            ApplyGaussianBlur();
        toolStripStatusLabel1.Text += $"Drawing: {sw1.ElapsedMilliseconds - temp} ms";
        TrackBarAdvancedMin_ValueChanged(new object(), 0);
        //260802Cl 追加: 位相像は LockIntensity なのでトラックバー経路が飛ばす。ここで全セルを描かないと
        //「PseudoBitmap は差し替わったのに描画されていない」セルが残る (差し替え時に Image を外す仕様と対で必要)
        foreach (var b in Boxes)
            b.drawPictureBox();
        if (!redrawOnly) // 261118Cl 変更 (codex2 第 14 回): 表示だけの描き直しで成功の印を立て直さない
        {
            LastSimulationCompleted = true; // 261118Cl 追加 (codex2 第 11 回): 今回の像を作り終えた
            LastCompletedImageMode = ImageModes.POTENTIAL; // 261118Cl 追加 (codex2 第 13 回)
        }
    }
    #endregion

    #region 計算結果をPictureBoxにセット

    /// <summary>計算結果から PseudoBitmap を作り、グリッドへ転送する。
    /// 260802Cl 変更 (作者指示): 二ペイン並置は廃止し 1 ペインへ戻した。STEM の表示信号は
    /// Both / Elastic / TDS / **EDX** の 4 択で、EDX を選んだときだけ直下の ComboBox で特性 X 線を選ぶ。
    /// 表示に使う値はすべて <see cref="displayedStemResult"/> という 1 個の snapshot から取る
    /// (旧実装は厚み・デフォーカスのラベルだけ現在の GUI 入力 ThicknessArray/DefocusArray を使っており、
    /// 旧 run を表示したまま入力を変えると画像とラベルが食い違っていた)。</summary>
    public void GeneratePseudBitmap()
    {
        if (ImageMode == ImageModes.POTENTIAL)
            return;

        // var bethe = FormMain.Crystal.Bethe; // 261212Cl 変更前
        if (ImageMode == ImageModes.STEM)
        {
            var result = displayedStemResult;
            if (result?.ImageBoth is null)
                return;
            //var mat = result.Rotation * FormMain.Crystal.MatrixReal; // 261126Cl 変更前
            var mat = result.Rotation * (displayedStemMatrixReal ?? FormMain.Crystal.MatrixReal); // 261126Cl 変更: 像を計算した時の結晶の格子

            //EDX を選んでいる間だけ、特性 X 線の選択と EDX 専用の表示オプションを出す
            var edx = radioButtonSTEM_target_EDX.Checked ? SelectedEdxSignal : null;
            comboBoxEdxDisplay.Visible = radioButtonSTEM_target_EDX.Checked && comboBoxEdxDisplay.Items.Count > 0;
            checkBoxEdxCommonScale.Visible = edx is not null && result.EdxSignals.Length > 1;

            if (edx is not null)
                FillEdxGrid(edx, result, mat);
            else
            {
                var (planes, key) =
                    radioButtonSTEM_target_elas.Checked ? (result.ImageEla.Planes, "Elastic") :
                    radioButtonSTEM_target_TDS.Checked ? (result.ImageTDS.Planes, "TDS") :
                                                         (result.ImageBoth.Planes, "Both");
                FillReferenceGrid(planes, result.Size, result.Resolution, mat, result.Thicknesses, result.Defocusses, key, result.Run); // 261212Cl Run
            }
        }
        else if (ImageMode == ImageModes.HRTEM)
        {
            // if (bethe.ResultHRTEM.Image == null) // 261212Cl 変更前 (4 行)
            //     return;
            // var r = bethe.ResultHRTEM;
            // FillReferenceGrid(r.Image, r.Size, r.Resolution, r.rot * FormMain.Crystal.MatrixReal, r.Thicknesses, r.Defocusses, "HRTEM");
            if (displayedHrtem is not { } r) // 261212Cl 変更 (束 S1.4、codex2 の査読): 今の結晶の結果ではなく、最後に計算し終えた像
                return;
            FillReferenceGrid(r.Image, r.Size, r.Resolution, r.Mat, r.Thicknesses, r.Defocusses, "HRTEM", r.Run);
        }

        //261105Cl 追加: ぼかしにチェックが入っていれば、作り直した像にも掛ける (旧: 新しい像はぼけないまま表示・保存されていた)
        if (checkBoxGaussianBlur.Checked)
            ApplyGaussianBlur();

        //260802Cl 追加: **レイアウトが確定してから**描く。SetPseudoBitamap の中で描くと、新規生成直後のセルは
        //まだ 1x1 で ScalablePictureBox.drawPictureBox が何もせずに戻り、画像が出ないまま残る
        foreach (var b in Boxes)
            b.drawPictureBox();
    }

    /// <summary>260802Cl 追加: 弾性・TDS・その合成 / HRTEM 像の生成。従来どおり値そのものを Normalize してから
    /// 1 本の表示レンジを与える (既存の輝度調整 UI の意味を変えない)。</summary>
    private void FillReferenceGrid(double[][][] images, Size size, double resolution, Matrix3D mat,
        // double[] thicknesses, double[] defocusses, string signalKey) // 261212Cl 変更前
        double[] thicknesses, double[] defocusses, string signalKey, RunInfo run)
    {
        int tLen = thicknesses.Length, dLen = defocusses.Length;
        var _images = new double[tLen][][];
        for (int t = 0; t < tLen; t++)
            _images[t] = new double[dLen][];

        //全体でノーマライズ
        if (!checkBoxNormarizeIndividually.Checked)
            _images = Normalize(images, checkBoxIntensityMin.Checked, checkBoxIntensityMax.Checked);
        else
            for (int t = 0; t < tLen; t++)
                for (int d = 0; d < dLen; d++)
                    _images[t][d] = Normalize(images[t][d], checkBoxIntensityMin.Checked, checkBoxIntensityMax.Checked);

        //260802Cl 変更: レンジを先に確定してからセルを作る (旧: 古いトラックバー値でセルを作り、最後に
        //TrackBarAdvancedMin_ValueChanged で上書きしていた)
        double max = checkBoxIntensityMax.Checked ? numericBoxIntensityMax.Value : _images.Max();
        double min = checkBoxIntensityMin.Checked ? numericBoxIntensityMin.Value : _images.Min();
        if (max <= min) max = min + 1;//定数画像でも表示できるようにする (0 除算・全黒回避)

        // 261212Cl 追加 (束 S1.2): 画素の値の意味。規格化を掛けた像は計算の強度そのものではない
        var meaning = signalKey == "HRTEM" ? "HRTEM intensity (incident beam = 1)" : $"STEM {(signalKey == "Both" ? "Elastic+TDS" : signalKey)}, fraction of the incident electrons that reach the detector";
        if (checkBoxIntensityMin.Checked || checkBoxIntensityMax.Checked)
            meaning += $"; rescaled for display ({(checkBoxNormarizeIndividually.Checked ? "each image" : "all images together")}), not the computed values";

        SetPseudoBitamap(BuildPseudoGrid(_images, size, resolution, mat, thicknesses, defocusses,
            ImageRole.Reference, signalKey, (_, _) => (min, max),
            comboBoxScaleColorScale.SelectedIndex == 0 ? PseudoBitmap.Scales.GrayLinear : PseudoBitmap.Scales.ColdWarmLinear, meaning, run)); // 261212Cl meaning・run
        SetAdjustRange(min, max);
    }

    /// <summary>260802Cl 追加: EDX 元素マップの生成。**生値は変換しない** (設計書 §5.9-5・codex 22/23巡):
    /// Normalize を通すとチャネル間の振幅情報が消え、TIFF 出力も「生成空孔量」でなくなる。表示レンジだけを与える。
    /// 下限は 0 固定 (負値 clamp 済みの非負量。各マップの最小値を黒にすると背景の強弱の比較が壊れる)。
    /// 上限は t/d 軸 (checkBoxNormarizeIndividually) × チャネル軸 (checkBoxEdxCommonScale) の 2 軸直交で決める。</summary>
    private void FillEdxGrid(StemSignalMap edx, StemSimulationResult result, Matrix3D mat)
    {
        var planes = edx.Image.Planes;
        int tLen = result.Thicknesses.Length, dLen = result.Defocusses.Length;
        //チャネル軸: 共通なら「表示していないチャネルも含めた」全 EDX 信号が母集団 (§5.9-5)
        //var scope = checkBoxEdxCommonScale.Checked && checkBoxEdxCommonScale.Visible ? result.EdxSignals : [edx];//260925Cl 変更前
        //260925Cl 変更: 共通の尺度は**同じ量**のチャネルどうしに限る (殻の空孔の地図と線の系列の光子の地図を 1 つの尺度に混ぜない)
        var scope = checkBoxEdxCommonScale.Checked && checkBoxEdxCommonScale.Visible
            ? [.. result.EdxSignals.Where(s => s.Quantity == edx.Quantity)] : new[] { edx };

        double allMax = 0;
        foreach (var s in scope)
            foreach (var byT in s.Image.Planes)
                foreach (var img in byT)
                    for (int i = 0; i < img.Length; i++)
                        if (img[i] > allMax) allMax = img[i];

        double[,] tdMax = null;
        if (checkBoxNormarizeIndividually.Checked)
        {
            tdMax = new double[tLen, dLen];
            foreach (var s in scope)
                for (int t = 0; t < tLen; t++)
                    for (int d = 0; d < dLen; d++)
                    {
                        var img = s.Image.Planes[t][d];
                        for (int i = 0; i < img.Length; i++)
                            if (img[i] > tdMax[t, d]) tdMax[t, d] = img[i];
                    }
        }

        var key = $"EDX-Z{edx.Channel.Z:d2}-{edx.Channel.Shell}";
        SetPseudoBitamap(BuildPseudoGrid(planes, result.Size, result.Resolution, mat, result.Thicknesses, result.Defocusses,
            ImageRole.EdxSignal, key,
            (t, d) => (0, Math.Max(tdMax is null ? allMax : tdMax[t, d], double.Epsilon)),
            //EDX 既定は Gray (非負量に ColdWarm は不適、§5.9-5)。ラジオを EDX へ切り替えたとき comboBoxScaleColorScale を
            //Gray へ寄せてあるので、ここは素直に ComboBox に従えばよい (ユーザーが明示的に ColdWarm を選べば従う)
            comboBoxScaleColorScale.SelectedIndex == 0 ? PseudoBitmap.Scales.GrayLinear : PseudoBitmap.Scales.ColdWarmLinear,
            $"STEM-EDX Z={edx.Channel.Z} {edx.Channel.Shell}, {(edx.Quantity == SignalQuantity.IonizationVacanciesGenerated ? "inner-shell vacancies" : "X-ray photons")} generated per incident electron", result.Run)); // 261212Cl 追加: 値の意味・計算の条件
        SetAdjustRange(0, Math.Max(allMax, double.Epsilon));
    }

    /// <summary>260802Cl 追加: [t][d][pix] から表示用の PseudoBitmap 行列を組む (折返しを含む)。</summary>
    private PseudoBitmap[,] BuildPseudoGrid(double[][][] images, Size size, double resolution, Matrix3D mat,
        double[] thicknesses, double[] defocusses, ImageRole role, string signalKey,
        //Func<int, int, (double Min, double Max)> range, PseudoBitmap.Scales scale) // 261212Cl 変更前
        Func<int, int, (double Min, double Max)> range, PseudoBitmap.Scales scale, string valueMeaning = null, RunInfo run = null)
    {
        int tLen = thicknesses.Length, dLen = defocusses.Length;
        var horizontalDefocus = radioButtonHorizontalDefocus.Checked;
        var pseudo = horizontalDefocus ? new PseudoBitmap[tLen, dLen] : new PseudoBitmap[dLen, tLen];

        var conditions = run?.AsciiText; // 261212Cl 追加: 全部のセルで同じ文
        for (int t = 0; t < tLen; t++)
            for (int d = 0; d < dLen; d++)
            {
                var (min, max) = range(t, d);
                pseudo[horizontalDefocus ? t : d, horizontalDefocus ? d : t] = new PseudoBitmap(images[t][d], size.Width)
                {
                    //ラベルは表示中 result の厚み・デフォーカス (旧: 現在の GUI 入力値 ThicknessArray/DefocusArray)
                    Tag = new ImageInfo(size.Width, size.Height, resolution, mat,
                        $"t={thicknesses[t]:f2}\r\nf={defocusses[d]:f2}", false, role, $"{signalKey} t{t:d3}-d{d:d3}",
                        FormattableString.Invariant($"{valueMeaning}; thickness {thicknesses[t]:g6} nm; defocus {defocusses[d]:g6} nm")) { Conditions = conditions }, // 261212Cl valueMeaning・Conditions
                    MaxValue = max,
                    MinValue = min,
                    Scale = scale
                };
            }

        //1列あるいは1行で、他の要素が多いときは適当に折り返し
        if ((dLen == 1 && tLen > 2) || (tLen == 1 && dLen > 2))
        {
            var newCol = Ceiling(Sqrt(pseudo.Length));
            var newRow = Ceiling(pseudo.Length / newCol);
            var newPseudo = new PseudoBitmap[(int)newRow, (int)newCol];
            var oldPseudo = pseudo.Cast<PseudoBitmap>().ToList();
            for (int r = 0, n = 0; r < newRow; r++)
                for (int c = 0; c < newCol; c++, n++)
                    newPseudo[r, c] = n < pseudo.Length ? oldPseudo[n] : null;
            pseudo = newPseudo;
        }
        return pseudo;
    }

    /// <summary>260802Cl 追加: 輝度トラックバーを今の表示レンジに合わせる (イベントは飛ばさない)。</summary>
    private void SetAdjustRange(double min, double max)
    {
        SkipEvent = true;
        trackBarAdvancedMax.Value = trackBarAdvancedMin.Maximum = trackBarAdvancedMax.Maximum = max;
        trackBarAdvancedMin.Value = trackBarAdvancedMin.Minimum = trackBarAdvancedMax.Minimum = min;
        trackBarAdvancedMax.UpDown_Increment = trackBarAdvancedMin.UpDown_Increment = (max - min) / 100.0;
        SkipEvent = false;
    }

    #region normarize関数
    public double[] Normalize(double[] image, bool normalizeMin, bool normalizeMax)
    {
        if (!normalizeMin && !normalizeMax)
            return [.. image];

        // double min = image.Min(), max = image.Max(); // 261111Cl 変更前 (SimdLinq)
        var (min, max) = image.MinMaxIgnoreNaN(); // 261111Cl 変更: NaN を除いた最小・最大 (作者判断)
        double destMin = normalizeMin ? numericBoxIntensityMin.Value : min;
        double destMax = normalizeMax ? numericBoxIntensityMax.Value : max;

        return image.Select(d => (d - min) / (max - min) * (destMax - destMin) + destMin).ToArray();
    }

    public double[][][] Normalize(double[][][] image, bool normalizeMin, bool normalizeMax)
    {
        var _image = new double[image.Length][][];

        double min = image.Min(), max = image.Max();
        double destMin = normalizeMin ? numericBoxIntensityMin.Value : min;
        double destMax = normalizeMax ? numericBoxIntensityMax.Value : max;

        for (int i = 0; i < image.Length; i++)
        {
            _image[i] = new double[image[i].Length][];
            for (int j = 0; j < image[i].Length; j++)
                if (normalizeMin || normalizeMax)
                    _image[i][j] = image[i][j].Select(d => (d - min) / (max - min) * (destMax - destMin) + destMin).ToArray();
                else
                    _image[i][j] = [.. image[i][j]];
        }
        return _image;
    }
    #endregion

    //作成したPseutoBitmapをscalablePictureBoxに転送
    //セル数・折返しが変わったときだけ作り直す。折返しで空くセル (null) も許容する。
    private void SetPseudoBitamap(PseudoBitmap[,] image)
    {
        DisplayedImageMode = ImageMode; // 261212Cl 追加 (束 S1.4)
        toolStripStatusLabel1.ToolTipText = ImageMode switch { ImageModes.STEM => stemStatusTip, ImageModes.HRTEM => hrtemStatusTip, _ => "" }; // 261212Cl 追加 (束 S1.4): 表示する像と別の計算の条件を残さない
        var row = image.GetLength(0);
        var col = image.GetLength(1);

        if (pictureBoxes.GetLength(0) == row && pictureBoxes.GetLength(1) == col)
        {
            for (int r = 0; r < row; r++)
                for (int c = 0; c < col; c++)
                {
                    pictureBoxes[r, c].SkipEvent = true;
                    pictureBoxes[r, c].PseudoBitmap = image[r, c];
                    pictureBoxes[r, c].SkipEvent = false;
                }
        }
        else
        {
            tableLayoutPanel.SuspendLayout();
            pictureBoxes = new ScalablePictureBox[row, col];
            tableLayoutPanel.Controls.Clear();
            tableLayoutPanel.RowCount = row;
            tableLayoutPanel.ColumnCount = col;
            //260802Cl 追加: RowCount/ColumnCount を増やしても Row/ColumnStyles は自動では増えない。
            //Designer の LayoutSettings が持っている本数 (20) を超えると添字で落ちるので、足りない分をここで補う
            //(厚み 20 点超の run で実際に落ちる経路だった)
            while (tableLayoutPanel.RowStyles.Count < row) tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 1f));
            while (tableLayoutPanel.ColumnStyles.Count < col) tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 1f));
            for (int r = 0; r < row; r++) tableLayoutPanel.RowStyles[r].Height = 1f;//260718Cl Range().ToList().ForEach → for
            for (int c = 0; c < col; c++) tableLayoutPanel.ColumnStyles[c].Width = 1f;

            for (int r = 0; r < row; r++)
                for (int c = 0; c < col; c++)
                {
                    pictureBoxes[r, c] = new ScalablePictureBox
                    {
                        SkipEvent = true,
                        Size = new Size(1, 1),
                        MouseScaling = true,
                        MouseTranslation = true,
                        PseudoBitmap = image[r, c],
                        ZoomAndCenter = (0, new PointD(0, 0))
                    };
                    tableLayoutPanel.Controls.Add(pictureBoxes[r, c], c, r);
                    pictureBoxes[r, c].Dock = DockStyle.Fill;
                    pictureBoxes[r, c].SkipEvent = false;

                    pictureBoxes[r, c].DrawingAreaChanged += PictureBox_DrawingAreaChanged;
                    pictureBoxes[r, c].Paint2 += PictureBox_Paint2;
                    pictureBoxes[r, c].MouseMove2 += FormImageSimulator_MouseMove2;
                    pictureBoxes[r, c].MouseDown2 += FormImageSimulator_MouseDown2;
                }
            tableLayoutPanel.ResumeLayout();
        }

        pictureBoxes[0, 0].ZoomAndCenter = (0, new PointD(0, 0));
    }
    #endregion

    #region マウス操作

    private bool FormImageSimulator_MouseMove2(object sender, MouseEventArgs e, PointD pt)
    {
        var pseud = (sender as ScalablePictureBox).PseudoBitmap;
        if (pseud?.Tag is not ImageInfo info) return false;//260802Cl 追加: 折返しの空セルは Tag を持たない
        labelMousePositionX.Text = $"X: {(pt.X - info.Width / 2.0) * info.Resolution * 1000:f2} pm";
        labelMousePositionY.Text = $"Y: {(-pt.Y + info.Height / 2.0) * info.Resolution * 1000:f2} pm";
        //260802Cl 変更: EDX は「モデル上の生成空孔量」であって実測 X 線カウントではないので、値だけ出すと誤読される
        labelMousePositionValue.Text = info.Role == ImageRole.EdxSignal
            ? $"Value: {pseud.GetPixelRawValue(pt):g6} (model)"
            : $"Value: {pseud.GetPixelRawValue(pt):g6}";
        return false;
    }
    private bool FormImageSimulator_MouseDown2(object sender, MouseEventArgs e, PointD pt)
    {
        if (e.Clicks == 2 && e.Button == MouseButtons.Left)
        {
            int rows = pictureBoxes.GetLength(0), cols = pictureBoxes.GetLength(1);
            if (rows == 1 && cols == 1)
                return false;

            for (int targetR = 0; targetR < rows; targetR++)
                for (int targetC = 0; targetC < cols; targetC++)
                    if ((ScalablePictureBox)sender == pictureBoxes[targetR, targetC])//まずターゲットを見つける
                    {
                        var restore = tableLayoutPanel.RowStyles[targetR].Height == 100f;
                        tableLayoutPanel.SuspendLayout();
                        SkipEvent = true;
                        for (int row = 0; row < rows; row++)
                            tableLayoutPanel.RowStyles[row].Height = restore ? 1f : (targetR == row ? 100f : 0f);
                        for (int col = 0; col < cols; col++)
                            tableLayoutPanel.ColumnStyles[col].Width = restore ? 1f : (targetC == col ? 100f : 0f);
                        if (restore && pictureBoxes[0, 0] is not null)
                            pictureBoxes[0, 0].ZoomAndCenter = (0, new PointD(0, 0));
                        SkipEvent = false;
                        tableLayoutPanel.ResumeLayout();
                        return false;
                    }
        }
        return false;
    }
    #endregion

    #region 電子顕微鏡の各種光学パラメータや試料パラメータのイベント

    /// <summary>電子顕微鏡の各種光学パラメータが変更されたとき。レンズ関数を描画</summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void NumericBoxTEMproperty_ValueChanged(object sender, EventArgs e) => FormCTF.Renew();

    /// <summary>加速電圧が変更されたとき。波長を変更、シェルツァーフォーカス変更、レンズ関数描画、ビームの個数計算</summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void NumericBoxAccVol_ValueChanged(object sender, EventArgs e)
    {
        textBoxScherzer.Text = Scherzer.ToString("f2");

        numericBoxSTEM_ConvergenceAngle_ValueChanged(sender, e);
        NumericBoxObjAperRadius_ValueChanged(sender, e);

        //260801Cl 追加: E0 は EDX の吸収端判定・過電圧・データ範囲 (30-400 kV) を左右するので候補表を作り直す
        if (checkBoxCalculateEdx is not null && checkBoxCalculateEdx.Checked)
            RenewEdxChannelList();
    }
    /// <summary>球面収差が変更されたとき。シェルツァーフォーカス変更、レンズ関数描画</summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void NumericBoxCs_ValueChanged(object sender, EventArgs e)
    {
        textBoxScherzer.Text = Scherzer.ToString("f2");
        FormCTF.Renew();
    }

    /// <summary>STEMの収束角、検出器範囲が変更されたとき、半径(nm^-1)の換算値を変更</summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void numericBoxSTEM_ConvergenceAngle_ValueChanged(object sender, EventArgs e)
    {
        textBoxConvRadius.Text = (Sin(STEM_ConvergenceAngle) / Lambda).ToString("f3");
        textBoxInnerRadius.Text = (Sin(STEM_DetectorInnerAngle) / Lambda).ToString("f3");
        textBoxOuterRadius.Text = (Sin(STEM_DetectorOuterAngle) / Lambda).ToString("f3");
        FormCTF.Renew();

        //260801Cl 追加: 収束角・角度分解能は probe grid の division を決めるので表示を更新
        //260802Cl 変更: 読み出し自体は EDX と無関係なので常に更新し、要約は EDX のときだけ
        RenewProbeGridLabel();
        if (checkBoxCalculateEdx is not null && checkBoxCalculateEdx.Checked)
            RenewEdxSummary();
    }


    /// <summary>デフォーカスが変更されたとき。シリアルモードのデフォーカス開始値変更、レンズ関数描画</summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void NumericBoxDefocus_ValueChanged(object sender, EventArgs e)
    {
        numericBoxDefocusStart.Value = numericBoxDefocus.Value;
        FormCTF.Renew();
    }
    /// <summary>試料厚みが変更されたとき。シリアルモードの試料厚み開始値変更</summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    // private void NumericBoxThickness_ValueChanged(object sender, EventArgs e) => numericBoxThicknessStart.Value = numericBoxThickness.Value; // 261212Cl 変更前
    private void NumericBoxThickness_ValueChanged(object sender, EventArgs e)
    {
        numericBoxThicknessStart.Value = numericBoxThickness.Value;
        if (FormDiffractionSpotInfo is { Visible: true }) // 261212Cl 追加: 開いている表の Φ を新しい厚さに (固有解は使い回す)
            CalculateInsideSpotInfo(false);
    }

    /// <summary>対物絞りの半径やシフトが変更されたとき。絞り半径のnm^-1換算値を設定、内側ビームの個数計算</summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void NumericBoxObjAperRadius_ValueChanged(object sender, EventArgs e)
    {
        FormCTF.Renew();

        numericBoxObjAperRadius.Enabled = numericBoxHRTEM_ObjAperX.Enabled = numericBoxHRTEM_ObjAperY.Enabled = !checkBoxOpenAperture.Checked;

        textBoxObjAperRadius.Text = checkBoxOpenAperture.Checked ? HRTEM_ObjAperRadius.ToString() : (Sin(HRTEM_ObjAperRadius) / Lambda).ToString("f3");

        CalculateInsideSpotInfo();
    }

    /// <summary>シリアルモードの試料厚み、ステップ、個数が変更されたとき。厚みリストを変更</summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void NumericBoxThicknessSerial_ValueChanged(object sender, EventArgs e)
    {
        //textBoxThicknessList.Text = numericBoxThicknessStart.Value.ToString(); // 261111Cl 変更前
        //for (int i = 1; i < numericBoxThicknessNum.ValueInteger; i++)
        //    textBoxThicknessList.Text += "\r\n" + (numericBoxThicknessStart.Value + numericBoxThicknessStep.Value * i).ToString();
        // 261111Cl 変更: 行ごとに Text へ足す (WM_SETTEXT と読み戻しが行数ぶん) のをやめ、組み立ててから 1 回だけ代入する (文字列は同じ)
        double start = numericBoxThicknessStart.Value, step = numericBoxThicknessStep.Value;
        var lines = new string[Math.Max(1, numericBoxThicknessNum.ValueInteger)];
        lines[0] = start.ToString();
        for (int i = 1; i < lines.Length; i++)
            lines[i] = (start + step * i).ToString();
        textBoxThicknessList.Text = string.Join("\r\n", lines);
    }
    /// <summary>シリアルモードのデフォーカス、ステップ、個数が変更されたとき。デフォーカスリストを変更</summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void NumericBoxDefocusSerial_ValueChanged(object sender, EventArgs e)
    {
        //textBoxDefocusList.Text = numericBoxDefocusStart.Value.ToString(); // 261111Cl 変更前
        //for (int i = 1; i < numericBoxDefocusNum.ValueInteger; i++)
        //    textBoxDefocusList.Text += "\r\n" + (numericBoxDefocusStart.Value + numericBoxDefocusStep.Value * i).ToString();
        // 261111Cl 変更: 厚みと同じく組み立ててから 1 回だけ代入する
        double start = numericBoxDefocusStart.Value, step = numericBoxDefocusStep.Value;
        var lines = new string[Math.Max(1, numericBoxDefocusNum.ValueInteger)];
        lines[0] = start.ToString();
        for (int i = 1; i < lines.Length; i++)
            lines[i] = (start + step * i).ToString();
        textBoxDefocusList.Text = string.Join("\r\n", lines);
    }
    /// <summary>ブロッホ波の個数が変更されたとき。FormDiffractionSimulator中のブロッホ波個数を変更、スポット情報更新</summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void NumericBoxNumOfBlochWave_ValueChanged(object sender, EventArgs e)
    {
        if (FormMain.FormDiffractionSimulator.Visible)
            FormMain.FormDiffractionSimulator.numericBoxNumOfBlochWave.Value = numericBoxNumOfBlochWave.Value;
        CalculateInsideSpotInfo();
    }

    /// <summary>現在のパラメータに従って、対物絞り内のスポット情報を計算。SpotInfoのテーブルを更新。FormDiffractionSimulatorが表示されていれば更新</summary>
    /// <param name="redrawDiffraction">261111Cl 追加: false なら回折シミュレータを描き直さない (RotationChanged 用。回転時は FormMain が先に FDS.RotationChanged→Draw を呼んでいるため)</param>
    //public void CalculateInsideSpotInfo() // 261111Cl 変更前
    public void CalculateInsideSpotInfo(bool redrawDiffraction = true) // 261111Cl 変更
    {
        // 261118Cl 追加 (codex2 第 9 回): 数値の失敗は操作全体で受ける (反射の詳細の表を更新しない)
        try { CalculateInsideSpotInfoCore(redrawDiffraction); }
        // catch (NumericFailureException ex) { toolStripStatusLabel1.Text = $"Spot information failed: {ex.Message}"; } // 261212Cl 変更前: 開いている表に前の条件の値が残った
        catch (NumericFailureException ex)
        {
            toolStripStatusLabel1.Text = $"Spot information failed: {ex.Message}";
            if (FormDiffractionSpotInfo.Visible) // 261212Cl 追加: 表は今の条件で解いた値か、空 (理由つき) のどちらか
                FormDiffractionSpotInfo.SetTable(AccVol, [], toolStripStatusLabel1.Text);
        }
    }

    /// <summary>261118Cl 追加: CalculateInsideSpotInfo の本体 (旧の中身)</summary>
    private void CalculateInsideSpotInfoCore(bool redrawDiffraction)
    {
        if (!this.Visible)
            return;
        // 261212Cl 変更 (束 S1.1、C4・C11): 表は必ず今の条件で解いた値 (Φ・U'g) で作る。旧は、表を閉じたまま回転や N の変更をすると
        //  未求解の候補 (Φ = 0・U'g は DirectionalB の値) を BeamsInside に入れ、次に表を開くとそれを出していた。
        //  本数の欄は候補を数える (EVD は不要)。k0 は本計算と同じく屈折込み (旧は真空の 1/λ)
        // var beams = FormMain.Crystal.Bethe.Find_gVectors(FormMain.Crystal.RotationMatrix, new Vector3DBase(0, 0, -1 / Lambda), BlochNum); // 261212Cl 変更前
        // BeamsInside = BetheMethod.ExtractInsideBeams(beams, AccVol, HRTEM_ObjAperRadius, HRTEM_ObjAperX, HRTEM_ObjAperY);
        // textBoxNumOfSpots.Text = BeamsInside.Length.ToString();
        var bethe = FormMain.Crystal.Bethe;
        var vecK0 = bethe.getVecK0(UniversalConstants.Convert.EnergyToElectronWaveNumber(AccVol), bethe.getU(AccVol).Real.Real);
        var candidates = bethe.Find_gVectors(FormMain.Crystal.RotationMatrix, vecK0, BlochNum);
        textBoxNumOfSpots.Text = BetheMethod.ExtractInsideBeams(candidates, AccVol, HRTEM_ObjAperRadius, HRTEM_ObjAperX, HRTEM_ObjAperY).Length.ToString();

        //if (FormDiffractionSpotInfo.Visible) // 261105Cl 変更前 (下の Beams の行も)
        //{
        //    Beams = FormMain.Crystal.Bethe.GetDifractedBeamAmpriltudes(BlochNum, AccVol, FormMain.Crystal.RotationMatrix, ThicknessArray[0]);
        // 261105Cl 変更 (監査 E): シリーズの厚みリストが不正 (null) や空のとき、回転のたびに NullReferenceException / IndexOutOfRange になっていた。
        // if (FormDiffractionSpotInfo.Visible && ThicknessArray is { Length: > 0 } thicknesses) // 261212Cl 変更前
        if (FormDiffractionSpotInfo.Visible) // 261212Cl 変更
        {
            // ThicknessArray と同じ値。ただし入力の途中でも呼ばれるので、リストが不正でもメッセージは出さない
            double[] thicknesses = radioButtonSingleMode.Checked || !checkBoxSerialThickness.Checked ? [numericBoxThickness.Value] : SerialImageThicknessList;
            if (thicknesses is { Length: > 0 })
            {
                Beams = bethe.GetDifractedBeamAmpriltudes(BlochNum, AccVol, FormMain.Crystal.RotationMatrix, thicknesses[0]);
                BeamsInside = BetheMethod.ExtractInsideBeams(Beams, AccVol, HRTEM_ObjAperRadius, HRTEM_ObjAperX, HRTEM_ObjAperY);
                // FormDiffractionSpotInfo.SetTable(AccVol, BeamsInside); // 261212Cl 変更前
                // 261212Cl 変更: 表には写しを渡す。Bethe は同じ Beam の Psi を厚さごとに書き換えるので、別の厚さの計算 (連続膜厚の像・回折シミュレータ) の後に
                //  表の単位 (Vg/Ug) を切り替えると、その厚さの Φ に入れ替わっていた
                FormDiffractionSpotInfo.SetTable(AccVol, [.. BeamsInside.Select(b => new BetheMethod.Beam(b.Index, b.Vec, (b.Ureal, b.Uimag), (b.Q, b.P)) { Psi = b.Psi })]);
            }
            else
                FormDiffractionSpotInfo.SetTable(AccVol, [], "The thickness list is empty or invalid.");
        }

        //if (FormMain.FormDiffractionSimulator.Visible) // 261111Cl 変更前
        if (redrawDiffraction && FormMain.FormDiffractionSimulator.Visible) // 261111Cl 変更
            FormMain.FormDiffractionSimulator.Draw();
    }

    #endregion

    #region 他のフォームで結晶回転状態が変更されたとき
    public void RotationChanged()
    {
        if (checkBoxRealTimeSimulation.Checked)
        {
            if (ImageMode == ImageModes.HRTEM)
                SimulateHRTEM(true);
            else if (ImageMode == ImageModes.POTENTIAL)
                simulatePotential(true);
        }

        //if (ImageMode == ImageModes.HRTEM) // 261111Cl 変更前
        //    CalculateInsideSpotInfo();
        // 261111Cl 変更: 呼び出し元 (FormMain.SetRotation / crystalControl_CrystalChanged) は、この直前に回折シミュレータを
        //  RotationChanged→Draw / SetCrystal→Draw で最新の方位・結晶で描いている。ここで描き直すと 1 回の回転で 2 回描いていた。
        //  回折シミュレータが読むのは絞りの半径・位置 (数値欄の値) だけで、ここで計算する BeamsInside は読まないので、描き直しは要らない
        // if (ImageMode == ImageModes.HRTEM) // 261212Cl 変更前: 表を開いたまま STEM・Potential に替えると、回転・結晶の変更が表に届かなかった
        if (ImageMode == ImageModes.HRTEM || FormDiffractionSpotInfo.Visible)
            CalculateInsideSpotInfo(false);

        RenewStemMethodForecast(); // 261219Cl 追加
        //260802Cl 追加: FormMain はこのメソッドを結晶切替 (crystalControl_CrystalChanged) でも呼ぶ。
        //EDX 候補は構成元素で決まるので、ここで作り直さないと前の結晶の元素が並んだままになり、
        //その状態で Simulate すると「今の結晶に居ない元素」の要求が backend へ行ってしまう。
        //候補の作り直しは (結晶, 加速電圧) が変わったときだけ実際に走るので、回転ドラッグ中の連打は素通りする
        if (checkBoxCalculateEdx is not null && checkBoxCalculateEdx.Checked)
            RenewEdxChannelList();
    }
    #endregion

    #region スポット情報ボタン
    /// <summary>スポット情報ボタン</summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void ButtonDetailsOfSpots_Click(object sender, EventArgs e)
    {
        // FormDiffractionSpotInfo.SetTable(AccVol, BeamsInside); // 261212Cl 変更前: BeamsInside が未求解のことがあった
        FormDiffractionSpotInfo.Visible = true;
        CalculateInsideSpotInfo(false); // 261212Cl 追加: 開いてから今の条件で解く (条件が前の計算と同じなら固有解を使い回す)
    }
    #endregion

    #region チェックボックス On/Offやボタン押下イベントに伴うパネル類のEnabled, visible設定

    /// <summary>連続画像モード関連のチェックボックス</summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void CheckBoxSerialDefocus_CheckedChanged(object sender, EventArgs e)
    {
        panelSerial.Enabled = radioButtonSerialMode.Checked;

        panelSerialThickness.Enabled = checkBoxSerialThickness.Checked;
        panelSerialDefocus.Enabled = checkBoxSerialDefocus.Checked;
        flowLayoutPanelHorizontalDirection.Enabled = checkBoxSerialThickness.Checked && checkBoxSerialDefocus.Checked;

        groupBoxSampleProperty.Enabled = !(radioButtonSerialMode.Checked && checkBoxSerialThickness.Checked);
        numericBoxDefocus.Enabled = !(radioButtonSerialMode.Checked && checkBoxSerialDefocus.Checked);

        if (FormDiffractionSpotInfo is { Visible: true }) // 261212Cl 追加: 単一・連続の切り替えで表の厚さが変わる
            CalculateInsideSpotInfo(false);
    }

    /// <summary>261212Cl 追加: 連続膜厚のリストの変更を、開いているスポットの表に伝える</summary>
    private void TextBoxThicknessList_TextChanged(object sender, EventArgs e)
    {
        if (radioButtonSerialMode.Checked && checkBoxSerialThickness.Checked && FormDiffractionSpotInfo is { Visible: true })
            CalculateInsideSpotInfo(false);
    }

    private void CheckBoxShowLabel_CheckedChanged(object sender, EventArgs e)
    {
        colorControlLabel.Enabled = numericBoxLabelFontSize.Enabled = checkBoxShowLabel.Checked;
        colorControlScale.Enabled = numericBoxScaleLength.Enabled = checkBoxShowScale.Checked;

        foreach (var box in Boxes)
            box.Refresh();
    }

    /// <summary>260802Cl 追加: デザイナで並べた子コントロールの順序 (親 → 並び)。</summary>
    private readonly Dictionary<Control, Control[]> designerChildOrder = [];

    /// <summary>260802Cl 追加: 控えておいたデザイナの並びへ子インデックスを戻す。
    /// 親が変わった子は飛ばす (SetChildIndex は子でない相手に投げると例外になり、
    /// SuspendLayout 中だとレイアウトごと止まってしまう)。</summary>
    private void RestoreDesignerChildOrder()
    {
        foreach (var (parent, order) in designerChildOrder)
            for (int i = 0; i < order.Length; i++)
                if (ReferenceEquals(order[i].Parent, parent))
                    parent.Controls.SetChildIndex(order[i], i);
    }

    private void RadioButtonHRTEM_CheckedChanged(object sender, EventArgs e)
    {
        //260801Cl 追加: RadioButton の CheckedChanged は「外れた側」でも発火するので、外れた側の分を捨てて二重更新を避ける
        if (sender is RadioButton { Checked: false }) return;

        this.SuspendLayout();
        //260802Cl 追加: 途中で例外が出ると ResumeLayout に到達せず、フォームのレイアウトが恒久的に
        //停止する (「ウィンドウをリサイズしても中身が追従しない」という分かりにくい壊れ方をする)。実際に発生した。
        try
        {
            //260801Cl 追加: モード判定をローカルへ (STEM-EDX は独立モードでなく STEM 内オプション。設計書 §5.9.1-1)
            var mode = ImageMode;
            var isStem = mode == ImageModes.STEM;

            //numericBoxDefocus.Enabled = mode != ImageModes.POTENTIAL; // 261105Cl 変更前
            //261105Cl 変更: シリーズ画像でデフォーカスを振っている間は無効のまま (CheckBoxSerialDefocus_CheckedChanged と同じ条件。
            //旧: モードを切り替えるとシリーズ中でも入力できる状態に戻り、入れた値は計算に使われなかった)
            numericBoxDefocus.Enabled = mode != ImageModes.POTENTIAL && !(radioButtonSerialMode.Checked && checkBoxSerialDefocus.Checked);

            numericBoxHRTEM_BetaAgnle.Enabled = mode == ImageModes.HRTEM;

            numericBoxCs.Enabled = numericBoxCc.Enabled = numericBoxDeltaV.Enabled =
            groupBoxSampleProperty.Visible = groupBoxNormalization.Visible
                   = groupBoxSerialImage.Visible = mode != ImageModes.POTENTIAL;

            checkBoxRealTimeSimulation.Visible = !isStem;

            groupBoxPotentialOption.Visible = mode == ImageModes.POTENTIAL;
            groupBoxHREMoption1.Visible = groupBoxHREMoption2.Visible = mode == ImageModes.HRTEM;
            //260801Cl 変更: option4 (EDX 要求) を STEM 系 GroupBox に追加。表の中身はチェック時のみ展開 (progressive disclosure)
            groupBoxSTEMoption1.Visible = groupBoxSTEMoption2.Visible = groupBoxSTEMoption3.Visible = groupBoxSTEMoption4.Visible = isStem;
            flowLayoutPanelEdxDetector.Visible = checkBoxCalculateEdx.Checked;
            //260802Cl 追加: EDX チャネル間の共通スケールは groupBoxNormalization (HRTEM でも見える) の中にあるので、
            //STEM で EDX を表示しているときだけに絞る (groupBoxSTEMoption3 側は GroupBox ごと消えるので不要)
            checkBoxEdxCommonScale.Visible = isStem && radioButtonSTEM_target_EDX.Checked
                && (displayedStemResult?.EdxSignals.Length ?? 0) > 1;
            if (isStem)
            {
                RenewProbeGridLabel();//260802Cl 追加: EDX off で STEM に入ったときも読み出しを出す
                RenewStemBasisLabels();//261210Cl 追加 (作者の判断 (1)): 計算の前は「—」、計算の後は使った基底
            }
            if (isStem && checkBoxCalculateEdx.Checked)
                RenewEdxChannelList();

            if (mode == ImageModes.POTENTIAL)
                checkBoxCTF.Checked = false;
            checkBoxCTF.Enabled = mode != ImageModes.POTENTIAL;

            //260802Cl 追加: 上の Visible 切替で子インデックスが動くので、デザイナの並びへ戻す
            RestoreDesignerChildOrder();
        }
        finally
        {
            this.ResumeLayout(true);
        }

        FormCTF.Renew();

        if (ImageMode == ImageModes.HRTEM) // 261212Cl 追加: ほかのモードの間の回転・結晶の変更は、本数の欄に届いていない
            CalculateInsideSpotInfo(false);
    }

    #endregion

    #region 画像の描画、コピー/保存関連

    private void PictureBox_Paint2(object sender, PaintEventArgs e)
    {
        var box = sender as ScalablePictureBox;
        if (box.PseudoBitmap != null && box.PseudoBitmap.Tag != null && box.PseudoBitmap.Tag is ImageInfo info)
        {
            var conv = new Func<PointD, PointD>(src => box.ConvertToClientPt(src));
            var zoom = box.Zoom;
            drawSymbols(e.Graphics, conv, zoom, info);
        }
    }

    private void drawSymbols(Graphics g, Func<PointD, PointD> conv, double zoom, ImageInfo imageInfo, bool merge = false)
    {
        var reso = imageInfo.Resolution;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;

        //ユニットセル
        if (checkBoxShowUnitcell.Checked)
        {
            using Pen penA = new(Color.Red, 1), penB = new(Color.Green, 1), penC = new(Color.Blue, 1);//260718Cl using 化 (描画ごとにリークしていた)
            var zero = new PointD(0, 0);
            var a = new PointD(imageInfo.A.X, -imageInfo.A.Y) / reso * zoom;
            var b = new PointD(imageInfo.B.X, -imageInfo.B.Y) / reso * zoom;
            var c = new PointD(imageInfo.C.X, -imageInfo.C.Y) / reso * zoom;

            var ptOrigin = conv(new PointD(0.5 * imageInfo.Width, 0.5 * imageInfo.Height)) - (a + b + c) / 2;

            foreach (var t in new[] { zero, b, c, b + c })
                g.DrawLine(penA, (ptOrigin + t).ToPointF(), (ptOrigin + t + a).ToPointF());

            foreach (var t in new[] { zero, c, a, c + a })
                g.DrawLine(penB, (ptOrigin + t).ToPointF(), (ptOrigin + t + b).ToPointF());

            foreach (var t in new[] { zero, a, b, a + b })
                g.DrawLine(penC, (ptOrigin + t).ToPointF(), (ptOrigin + t + c).ToPointF());
        }

        //ラベル
        if (checkBoxShowLabel.Checked)
        {
            //var font = new Font(WineCompat.Resolve("Segoe UI Symbol"), (float)numericBoxLabelFontSize.Value); //260610Cl Wine時フォント切替 // (260611Ch) 旧: 未解放
            using var font = new Font(WineCompat.Resolve("Segoe UI Symbol"), (float)numericBoxLabelFontSize.Value); //260610Cl Wine時フォント切替 // (260611Ch)
            using var sb = new SolidBrush(colorControlLabel.Color); // (260611Ch)
            g.DrawString(imageInfo.Text, font, sb, merge ? conv(new PointD(4, 8)).ToPointF() : new PointF(4f, 8f));
        }

        //スケールバー

        if (checkBoxShowScale.Checked)
        {
            //var pen = new Pen(colorControlScale.Color, 3); // (260611Ch) 旧: Pen が未解放
            using var pen = new Pen(colorControlScale.Color, 3); // (260611Ch)
            var pt1 = merge ? conv(new PointD(4, 4)) : new PointD(4f, 4f);
            var pt2 = new PointD(pt1.X + numericBoxScaleLength.Value / reso * zoom, pt1.Y);
            g.DrawLine(pen, (float)pt1.X, (float)pt1.Y, (float)pt2.X, (float)pt2.Y);
        }


    }
    public enum FormatEnum { Meta, PNG, TIFF }
    public enum ActionEnum { Save, Copy }
    public void Save(FormatEnum format, ActionEnum action, string _filename = null)
    {
        //260802Cl 変更: 表示中のグリッド 1 枚分を保存する (1 ペイン構成)。旧: 二ペインを横に連結していた。
        //null 安全と個別保存名は残す (折返しで空くセルがあり得るため / 同じ t/d を別信号で保存したときの上書き防止)
        var row = pictureBoxes.GetLength(0);
        var col = pictureBoxes.GetLength(1);
        if (row == 0 || col == 0)
            return;

        var pseudo = new PseudoBitmap[row, col];
        int width = 0, height = 0;
        for (int r = 0; r < row; r++)
            for (int c = 0; c < col; c++)
            {
                pseudo[r, c] = pictureBoxes[r, c]?.PseudoBitmap;
                if (width == 0 && pseudo[r, c] is { Width: > 0 } first)
                    (width, height) = (first.Width, first.Height);
            }
        if (width == 0 || height == 0)
            return;

        var cells = pseudo.Cast<PseudoBitmap>().Where(c => c is { Width: > 0 }).ToArray();

        //イメージを生成するAction. p が null の場合は全画像、非 null の場合は 1 枚画像
        var draw = new Action<Graphics, PseudoBitmap>((g, p) =>
        {
            if (p != null)
            {
                g.DrawImage(p.GetImage(), new Point(0, 0));
                if (toolStripMenuItemOverprintSymbols.Checked && p.Tag is ImageInfo one)
                    drawSymbols(g, new Func<PointD, PointD>(pt => pt), 1, one);
                return;
            }
            for (int r = 0; r < row; r++)
                for (int c = 0; c < col; c++)
                    if (pseudo[r, c] is { Width: > 0 } cell)
                    {
                        var origin = new Point(c * width, r * height);
                        g.DrawImage(cell.GetImage(), origin);
                        if (toolStripMenuItemOverprintSymbols.Checked && cell.Tag is ImageInfo info)
                            drawSymbols(g, new Func<PointD, PointD>(pt => pt + new PointD(origin.X, origin.Y)), 1, info, true);
                    }
        });

        //メタファイルをセーブしたりコピーしたりするときのアクション (filename が "" の時はコピー)
        // 260716Cl 旧: using var grfx = CreateGraphics(); ipHdc = grfx.GetHdc(); using var ms = new MemoryStream();
        //   try { mf = new Metafile(ms, ipHdc, EmfType.EmfPlusDual); } finally { grfx.ReleaseHdc(ipHdc); } using (mf) { draw → PutEnhMetafileOnClipboard or FileStream 書き出し }
        //   と HDC→Metafile 定型を自前実装していた (260715Ch)。同型が 3 箇所に複製されていたため ClipboardMetafileHelper.SaveOrCopyDrawingAsEnhMetafile へ集約。
        var actionForMetafile = new Action<PseudoBitmap, string>((p, filename) =>
            ClipboardMetafileHelper.SaveOrCopyDrawingAsEnhMetafile(this.Handle, g => draw(g, p), filename)); // 260716Cl

        //260802Cl 追加: 個別保存の 1 枚分のファイル名。ImageInfo.SignalKey (翻訳されない安定キー + t/d index) を含める。
        //旧は "t=..., f=..." だけだったので、同じ t/d を別の信号で保存すると同名になり後者が前者を上書きしていた
        static string CellName(PseudoBitmap cell)
        {
            if (cell.Tag is not ImageInfo info) return "image";
            var td = info.Text.Replace("\r\n", ", ");
            return info.SignalKey is null ? td : $"{info.SignalKey}, {td}";
        }

        //ここから、実際の処理

        //先にファイルダイアログの処理をしてしまう
        var filename = _filename;

        if (_filename == null && action == ActionEnum.Save)
        {
            //var dlg = new SaveFileDialog { Filter = ... }; // 旧: ダイアログが未解放
            //using var dlg = new SaveFileDialog { Filter = format switch { FormatEnum.Meta => "*.emf|*.emf", FormatEnum.PNG => "*.png|*.png", _ => "*.tif|*.tif" } }; // (260715Ch) // 261219Cl 変更前
            //using var dlg = new SaveFileDialog { Filter = format switch { FormatEnum.Meta => "EMF (*.emf)|*.emf|SVG (*.svg)|*.svg", FormatEnum.PNG => "*.png|*.png", _ => "*.tif|*.tif" } }; // 261219Cl 変更: メタファイルの保存は SVG も選べる (記録した EMF+ を変換する) // 261219Cl 変更前 (PDF を足す前)
            using var dlg = new SaveFileDialog { Filter = format switch { FormatEnum.Meta => ClipboardMetafileHelper.VectorFileFilter, FormatEnum.PNG => "*.png|*.png", _ => "*.tif|*.tif" } }; // 261219Cl 変更: メタファイルの保存は SVG・PDF も選べる (記録した EMF+ を変換する)
            if (dlg.ShowDialog() == DialogResult.OK)
                filename = dlg.FileName;
            else
                return;
        }
        //
        if (action == ActionEnum.Save)
        {
            if (string.IsNullOrWhiteSpace(filename))
                return; // (260715Ch) プログラム呼出しで空名が渡された場合も GetFullPath 例外にしない
            //if (!Path.Exists(Path.GetDirectoryName(filename))) // 旧: 相対ファイル名は DirectoryName が空になり、保存せず無言 return
            filename = Path.GetFullPath(filename); // (260715Ch) 相対指定も現在ディレクトリ基準の保存先として扱う
            if (!Directory.Exists(Path.GetDirectoryName(filename))) // (260715Ch)
                return;
            //if (format == FormatEnum.PNG && !filename.ToLower().EndsWith(".png")) // 旧: CurrentCulture 依存
            if (format == FormatEnum.PNG && !filename.EndsWith(".png", StringComparison.OrdinalIgnoreCase)) // (260715Ch)
                filename += ".png";
            else if (format == FormatEnum.TIFF && !filename.EndsWith(".tif", StringComparison.OrdinalIgnoreCase)
                && !filename.EndsWith(".tiff", StringComparison.OrdinalIgnoreCase)) // (260715Ch)
                filename += ".tif";
            //else if (format == FormatEnum.Meta && !filename.EndsWith(".emf", StringComparison.OrdinalIgnoreCase)) // (260715Ch) // 261219Cl 変更前
            //else if (format == FormatEnum.Meta && !filename.EndsWith(".emf", StringComparison.OrdinalIgnoreCase) // 261219Cl 変更: .svg はそのまま (SVG で書く) // 261219Cl 変更前 (2 行、PDF を足す前)
            //    && !filename.EndsWith(".svg", StringComparison.OrdinalIgnoreCase))
            else if (format == FormatEnum.Meta && !ClipboardMetafileHelper.HasVectorExtension(filename)) // 261219Cl 変更: .svg・.pdf はそのまま (その形式で書く)
                filename += ".emf";
        }

        var individually = action == ActionEnum.Save && cells.Length > 1 && toolStripMenuItemSaveIndividually.Checked;
        var (dir, stem) = (Path.GetDirectoryName(filename ?? ""), Path.GetFileNameWithoutExtension(filename ?? "")); // 260716Cl ループ不変のパス演算を巻き上げ

        //メタファイル形式の時
        if (format == FormatEnum.Meta)
        {
            if (individually)
                foreach (var cell in cells)
                    //actionForMetafile(cell, Path.Combine(dir, $"{stem} ({CellName(cell)}).emf")); // 261219Cl 変更前
                    actionForMetafile(cell, Path.Combine(dir, $"{stem} ({CellName(cell)}){Path.GetExtension(filename)}")); // 261219Cl 変更: 選んだ形式 (.emf・.svg・.pdf) で 1 枚ずつ書く
            else//全体保存 or 全体コピー
                actionForMetafile(null, action == ActionEnum.Save ? filename : "");//filename を "" にすると、コピー
        }
        //Png形式の時
        else if (format == FormatEnum.PNG)
        {
            if (individually)
                foreach (var cell in cells)
                {
                    //var bmp = new Bitmap(width, height); // (260611Ch) 旧: 保存後も Bitmap/Graphics が未解放
                    using var bmp = new Bitmap(width, height); // (260611Ch)
                    using (var g = Graphics.FromImage(bmp)) // (260611Ch)
                        draw(g, cell);
                    bmp.Save(Path.Combine(dir, $"{stem} ({CellName(cell)}).png"), ImageFormat.Png); // (260715Ch)
                }
            else//全体保存 or 全体コピー
            {
                //var bmp = new Bitmap(col * width, row * height); // 旧: Clipboard コピー時に Bitmap が未解放
                using var bmp = new Bitmap(col * width, row * height); // (260715Ch)
                //draw(Graphics.FromImage(bmp), null); // (260611Ch) 旧: Graphics が未解放
                using (var g = Graphics.FromImage(bmp)) // (260611Ch) Bitmap は Clipboard に渡す場合があるため Graphics だけ先に解放
                {
                    g.Clear(Color.White);//260802Cl 追加: 折返しで空くセルを白で埋める (旧は全面を画像が覆う前提だった)
                    draw(g, null);
                }
                if (action == ActionEnum.Save)
                    bmp.Save(filename, ImageFormat.Png);
                else
                    //Clipboard.SetDataObject(bmp); // 旧: 非永続参照のため Bitmap を解放できなかった
                    Clipboard.SetDataObject(bmp, true); // (260715Ch) 永続コピー完了後に using で解放
            }
        }
        else if (format == FormatEnum.TIFF)//Tiff形式 個別保存のみ。**表示レンジではなく生値**を書き出す契約は従来どおり
        {
            foreach (var cell in cells)
            {
                // Tiff.Writer(cells.Length == 1 ? filename : Path.Combine(dir, $"{stem} ({CellName(cell)}).tif"),
                //     cell.SrcValuesGray, 3, width); // 261212Cl 変更前
                // 261212Cl 変更 (束 S1.2): 画素の値の意味を ImageDescription に書く (像を作った時点の値。今の画面の設定は読まない)
                Tiff.IFD[] tags = cell.Tag is ImageInfo { ValueMeaning: { } meaning } info
                    ? [new(270, typeof(string), [FormattableString.Invariant($"ReciPro: {meaning}; pixel size {info.Resolution:g6} nm")
                        + (info.BlurFwhmPm > 0 ? FormattableString.Invariant($"; Gaussian blur FWHM {info.BlurFwhmPm:g6} pm") : "")
                        + (info.Conditions is { } conditions ? $"; {conditions}; ReciPro {Version.VersionAndDate}" : "")])] // 261212Cl 追加 (束 S1.4): 計算の条件と版
                    : null;
                Tiff.Writer(cells.Length == 1 ? filename : Path.Combine(dir, $"{stem} ({CellName(cell)}).tif"),
                    cell.SrcValuesGray, 3, width, tags);
            }
        }
    }

    bool tableLayoutPanelFocused = false;
    private void TableLayoutPanel_Enter(object sender, EventArgs e) => tableLayoutPanelFocused = true;

    private void TableLayoutPanel_Leave(object sender, EventArgs e) => tableLayoutPanelFocused = false;

    private void FormImageSimulator_KeyDown(object sender, KeyEventArgs e)
    {
        if (tableLayoutPanelFocused && e.Control && e.KeyCode == Keys.C)
            ToolStripMenuItemCopyMetafile_Click(sender, new EventArgs());
    }
    private void ToolStripMenuItemSavePNG_Click(object sender, EventArgs e) => Save(FormatEnum.PNG, ActionEnum.Save);
    private void ToolStripMenuItemSaveTIFF_Click(object sender, EventArgs e) => Save(FormatEnum.TIFF, ActionEnum.Save);
    private void ToolStripMenuItemSaveMetafile_Click(object sender, EventArgs e) => Save(FormatEnum.Meta, ActionEnum.Save);
    private void ToolStripMenuItemCopyImage_Click(object sender, EventArgs e) => Save(FormatEnum.PNG, ActionEnum.Copy);
    private void ToolStripMenuItemCopyMetafile_Click(object sender, EventArgs e) => Save(FormatEnum.Meta, ActionEnum.Copy);
    #endregion 画像のコピー/保存

    #region TEM パラメータのファイルの読み書き 261105Cl 追加 (監査 E7: 旧はメニューが常に灰色で未配線)
    //中身はプリセットと同じ範囲 (ImageSimulatorSetting)。形式は XML (ImageSimulatorSetting.SaveXml / LoadXml)

    /// <summary>261105Cl 追加: File > Load TEM parameters</summary>
    private void loadTEMParameterToolStripMenuItem_Click(object sender, EventArgs e)
    {
        var ext = "*" + ImageSimulatorSetting.FileExtension;
        using var dlg = new OpenFileDialog { Filter = $"{ext}|{ext}|*.*|*.*" };
        if (dlg.ShowDialog() != DialogResult.OK) return;

        ImageSimulatorSetting setting;
        try
        {
            setting = ImageSimulatorSetting.LoadXml(dlg.FileName, defaultSetting);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                Loc(en: "This file could not be read as TEM parameters. Choose a file saved with \"Save TEM parameters...\" ({0}).",
                    ja: "このファイルは TEM パラメータとして読み込めませんでした。「TEMパラメータを保存...」で保存したファイル ({0}) を選んでください。",
                    de: "Diese Datei konnte nicht als TEM-Parameter gelesen werden. Wählen Sie eine mit „TEM-Parameter speichern“ gespeicherte Datei ({0}).",
                    fr: "Impossible de lire ce fichier comme paramètres TEM. Choisissez un fichier enregistré avec « Enregistrer les paramètres TEM » ({0}).",
                    es: "No se pudo leer este archivo como parámetros TEM. Elija un archivo guardado con «Guardar parámetros TEM» ({0}).",
                    pt: "Não foi possível ler este arquivo como parâmetros TEM. Escolha um arquivo salvo com \"Salvar parâmetros TEM\" ({0}).",
                    it: "Impossibile leggere questo file come parametri TEM. Scegliere un file salvato con \"Salva parametri TEM\" ({0}).",
                    ru: "Не удалось прочитать этот файл как параметры ПЭМ. Выберите файл, сохранённый командой «Сохранить параметры ПЭМ» ({0}).",
                    zhHans: "无法将此文件读取为 TEM 参数。请选择用「保存 TEM 参数」保存的文件 ({0})。",
                    zhHant: "無法將此檔案讀取為 TEM 參數。請選擇以「儲存 TEM 參數」儲存的檔案 ({0})。",
                    ko: "이 파일을 TEM 파라미터로 읽을 수 없습니다. 'TEM 파라미터 저장'으로 저장한 파일 ({0}) 을 선택하세요.")
                .Replace("{0}", ext) + $"\r\n\r\n{dlg.FileName}\r\n{ex.Message}",
                loadTEMParameterToolStripMenuItem.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        // 261126Cl 追加 (codex2 査読 r1): STEM の計算中は読み込まない (メニューは無効にした splitContainer1 の外にあり、画像のモードも替えるので、
        //  完了の時に別のモードのまま STEM の成功として記録し、マクロの保存が古い像を書いていた)
        if (StemRunning) { toolTip.Show(StemBusyMessage, this, 3000); return; }
        Setting = setting;
    }

    /// <summary>261105Cl 追加: File > Save TEM parameters</summary>
    private void saveTEMParametersToolStripMenuItem_Click(object sender, EventArgs e)
    {
        var ext = "*" + ImageSimulatorSetting.FileExtension;
        using var dlg = new SaveFileDialog { Filter = $"{ext}|{ext}" };
        if (dlg.ShowDialog() != DialogResult.OK) return;
        try
        {
            Setting.SaveXml(dlg.FileName);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                Loc(en: "The TEM parameters could not be saved.", ja: "TEM パラメータを保存できませんでした。",
                    de: "Die TEM-Parameter konnten nicht gespeichert werden.", fr: "Impossible d'enregistrer les paramètres TEM.",
                    es: "No se pudieron guardar los parámetros TEM.", pt: "Não foi possível salvar os parâmetros TEM.",
                    it: "Impossibile salvare i parametri TEM.", ru: "Не удалось сохранить параметры ПЭМ.",
                    zhHans: "无法保存 TEM 参数。", zhHant: "無法儲存 TEM 參數。", ko: "TEM 파라미터를 저장할 수 없습니다.")
                + $"\r\n\r\n{dlg.FileName}\r\n{ex.Message}",
                saveTEMParametersToolStripMenuItem.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
    #endregion

    #region その他イベント
    private void DetailsOfHRTEMSimulationToolStripMenuItem_Click(object sender, EventArgs e)
    {
        // 260604Cl hrtem.pdf の同梱・表示を廃止。GitHub Pages の HRTEM像形成 付録を既定ブラウザで開く。
        //var appPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
        //new FormPDF(appPath + @"\doc\hrtem.pdf").ShowDialog();
        // 260622Cl: ja/en 二値＋旧 a2-bloch-wave 名を、HelpBaseUrl() (HelpCulture 駆動) ＋現行 a3-bloch-wave へ統一。
        Process.Start(new ProcessStartInfo($"{FormMain.HelpBaseUrl()}appendix/a3-bloch-wave/hrtem/") { UseShellExecute = true });
        //var lang = Thread.CurrentThread.CurrentUICulture.Name == "ja" ? "ja" : "en"; // 260622Cl 旧
        //Process.Start(new ProcessStartInfo($"https://seto77.github.io/ReciPro/{lang}/appendix/a2-bloch-wave/hrtem/") { UseShellExecute = true });
    }


    private void PictureBox_DrawingAreaChanged(object sender, double zoom, PointD center)
    {
        if (SkipEvent) return;

        var box = sender as ScalablePictureBox;
        if (box.PseudoBitmap is null || box.PseudoBitmap.Width == 0)
            return;

        foreach (var b in Boxes)
            if (b != (ScalablePictureBox)sender)
            {
                b.DrawingAreaChanged -= PictureBox_DrawingAreaChanged;
                b.ZoomAndCenter = (zoom, center);
                b.DrawingAreaChanged += PictureBox_DrawingAreaChanged;
            }
    }
    #endregion

    #region 画像表示関連、画像の輝度、カラースケール、ガウシアンぼかし

    public bool SkipEvent = false;

    /// <summary>表示信号 (Both / Elastic / TDS / EDX) が変わったとき。
    /// 260802Cl 変更 (作者指示): EDX を 4 つ目の選択肢にしたので、EDX を選んだときだけ特性 X 線の ComboBox を出し、
    /// カラースケールを Gray へ寄せる (非負量に ColdWarm は不適。設計書 §5.9-5 の「EDX 既定 Gray」)。</summary>
    private void radioButtonSTEM_target_both_CheckedChanged(object sender, EventArgs e)
    {
        //RadioButton の CheckedChanged は「外れた側」でも発火するので、外れた分は捨てて二重更新を避ける
        if (sender is RadioButton { Checked: false }) return;

        if (radioButtonSTEM_target_EDX.Checked && comboBoxScaleColorScale.SelectedIndex != 0)
        {
            SkipEvent = true;
            comboBoxScaleColorScale.SelectedIndex = 0;
            SkipEvent = false;
            //261105Cl 追加: 上の SkipEvent でスケールの見本が ColdWarm のまま残っていた (像は GeneratePseudBitmap で Gray になる)
            if (scaleImage is not null)
            {
                scaleImage.SetScaleGray();
                pictureBoxScaleOfIntensity.Image = scaleImage.GetImage();
            }
        }
        GeneratePseudBitmap();
    }

    private void checkBoxIntensityMin_CheckedChanged(object sender, EventArgs e)
    {
        numericBoxIntensityMin.Enabled = checkBoxIntensityMin.Checked;
        numericBoxIntensityMax.Enabled = checkBoxIntensityMax.Checked;
        GeneratePseudBitmap();
    }
    private void RadioButtonPotentialAsMagnitudeAndPhase_CheckedChanged(object sender, EventArgs e)
    {
        flowLayoutPanelMagAndPhase.Visible = panelPhaseScale.Visible = radioButtonPotentialModeMagAndPhase.Checked;
        flowLayoutPanelRealAndImaiginary.Visible = radioButtonPotentialModeRealAndImag.Checked;
        //261105Cl 追加: 振幅・位相 ⇔ 実部・虚部 の切替も像に反映する (このハンドラは Mag 側にだけ配線されていて、切替 1 回につき 1 回来る)
        DisplaySelection_Changed(this, e);
    }

    /// <summary>261105Cl 追加: 表示の選択 (ポテンシャルの振幅・位相 / 実部・虚部と表示する成分、Ug・U'g、シリーズ画像の横方向) が
    /// 変わったときに像を描き直す (旧: 次の Simulate まで像が変わらなかった)。ポテンシャルは前回の計算結果から描き直し
    /// (量が変わるときだけ計算し直す)、HRTEM/STEM は保持している結果から作り直す。</summary>
    private void DisplaySelection_Changed(object sender, EventArgs e)
    {
        if (sender is RadioButton { Checked: false }) return;//RadioButton の CheckedChanged は外れた側でも来るので捨てる
        if (ImageMode == ImageModes.POTENTIAL)
        {
            if (potentialResult is not null)
                simulatePotential(redrawOnly: true);
        }
        else
            GeneratePseudBitmap();
    }

    private bool TrackBarAdvancedMin_ValueChanged(object sender, double value)
    {
        if (SkipEvent) return false;
        foreach (var box in Boxes)
            if (box.PseudoBitmap.Tag is ImageInfo { LockIntensity: false })
            {
                box.PseudoBitmap.MaxValue = trackBarAdvancedMax.Value;
                box.PseudoBitmap.MinValue = trackBarAdvancedMin.Value;
                box.drawPictureBox();
            }
        return false;
    }

    private void ComboBoxScaleColorScale_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (SkipEvent) return;

        //261105Cl 変更: 強度のスケールがまだ無い (欄の大きさが 0 の間) ときは飛ばす (大きさが決まったときに今のカラースケールで作られる)
        if (scaleImage is not null)
        {
            if (comboBoxScaleColorScale.SelectedIndex == 0)
                scaleImage.SetScaleGray();

            else
                scaleImage.SetScaleColdWarm();
            pictureBoxScaleOfIntensity.Image = scaleImage.GetImage();
        }

        foreach (var box in Boxes)
            if (box.PseudoBitmap.Tag is ImageInfo { LockIntensity: false })
            {
                if (comboBoxScaleColorScale.SelectedIndex == 0)
                    box.PseudoBitmap.SetScaleGray();
                else
                    box.PseudoBitmap.SetScaleColdWarm();
                box.drawPictureBox();
            }
    }
    private void CheckBoxGaussianBlur_CheckedChanged(object sender, EventArgs e)
    {
        if (SkipEvent) return;

        numericBoxGaussianBlurRadius.Enabled = checkBoxGaussianBlur.Checked;

        //foreach (var box in Boxes)
        //    if (box.PseudoBitmap.Tag is ImageInfo { LockIntensity: false })
        //    {
        //        if (checkBoxGaussianBlur.Checked)
        //            //261105Cl 修正: SetBlurImage の引数は半値半幅 (HWHM)。UI は FWHM なので 1/2 にする (ScalablePictureBoxAdvanced と同じ)。
        //            //旧: box.PseudoBitmap.SetBlurImage(numericBoxGaussianBlurRadius.Value / numericBoxResolution.Value, PseudoBitmap.BlurModeEnum.Gaussian);
        //            box.PseudoBitmap.SetBlurImage(numericBoxGaussianBlurRadius.Value / numericBoxResolution.Value / 2, PseudoBitmap.BlurModeEnum.Gaussian);
        //        else
        //            box.PseudoBitmap.SetOriginalGray();
        //
        //        box.drawPictureBox();
        //    }
        //261105Cl 変更: ぼかしの適用を ApplyGaussianBlur へ (Simulate で作り直した像にも同じ処理を掛けるため)
        ApplyGaussianBlur();
        foreach (var box in Boxes)
            if (box.PseudoBitmap.Tag is ImageInfo { LockIntensity: false })
                box.drawPictureBox();
    }

    /// <summary>261105Cl 追加: 表示用の Gaussian ぼかしを、今のチェックの状態に合わせて全セルに掛ける (外す) 。描画はしない。
    /// チェックの切替・FWHM の変更のほか、Simulate や表示の切替で PseudoBitmap を作り直した後にも呼ぶ
    /// (旧: チェックの切替時にしか掛けず、チェックを入れたまま Simulate した新しい像はぼけないまま表示・保存されていた)。
    /// 画素の大きさは**その像を計算したときの解像度** (ImageInfo.Resolution, nm/pix) を使う
    /// (旧: 今の入力欄の値 numericBoxResolution。計算後に入力欄を変えるとぼかしの幅がずれた)。</summary>
    private void ApplyGaussianBlur()
    {
        foreach (var box in Boxes)
            if (box.PseudoBitmap.Tag is ImageInfo { LockIntensity: false } info)
            {
                if (checkBoxGaussianBlur.Checked)
                    //SetBlurImage の引数は半値半幅 (HWHM, pix)。入力欄は FWHM (pm)、info.Resolution は nm/pix
                    box.PseudoBitmap.SetBlurImage(numericBoxGaussianBlurRadius.Value / (info.Resolution * 1000) / 2, PseudoBitmap.BlurModeEnum.Gaussian);
                else
                    box.PseudoBitmap.SetOriginalGray();
                info.BlurFwhmPm = checkBoxGaussianBlur.Checked ? numericBoxGaussianBlurRadius.Value : 0; // 261212Cl 追加
            }
    }
    #endregion 画像の輝度、カラースケール、ガウシアンぼかし

    #region 右クリックメニュー
    private void setZeroDefocusToolStripMenuItem_Click(object sender, EventArgs e) => numericBoxDefocus.Value = 0;

    private void setScherzerDefocusToolStripMenuItem_Click(object sender, EventArgs e) => numericBoxDefocus.Value = Scherzer;

    private void zeroAllToolStripMenuItem_Click(object sender, EventArgs e) => numericBoxCc.Value = numericBoxCs.Value = numericBoxHRTEM_BetaAgnle.Value = numericBoxDeltaV.Value = numericBoxDefocus.Value = 0;

    private void presets1ToolStripMenuItem_Click(object sender, EventArgs e)
    {//ARM300F
        AccVol = 300;
        Cs = 0 * 1000000;
        Cc = 2.8 * 1000000;
        DeltaVol = 0.3 / 1000 / 2 / Sqrt(2 * Log(2));
        Defocus = Scherzer;

    }

    private void presets2ToolStripMenuItem_Click(object sender, EventArgs e)
    {//Schottky JEM2100F UHR
        AccVol = 200;
        Cs = 0.5 * 1000000;
        Cc = 1.1 * 1000000;
        DeltaVol = 0.8 / 1000 / 2 / Sqrt(2 * Log(2));
        Defocus = Scherzer;
    }

    private void presets3ToolStripMenuItem_Click(object sender, EventArgs e)
    {//Schottky JEM2100F HR
        AccVol = 200;
        Cs = 1.0 * 1000000;
        Cc = 1.4 * 1000000;
        DeltaVol = 0.8 / 1000 / 2 / Sqrt(2 * Log(2));
        Defocus = Scherzer;
    }

    private void presets4ToolStripMenuItem_Click(object sender, EventArgs e)
    {//LAB6 JEM2010 HR
        AccVol = 200;
        Cs = 1.0 * 1000000;
        Cc = 1.4 * 1000000;
        DeltaVol = 2.0 / 1000 / 2 / Sqrt(2 * Log(2));
        Defocus = Scherzer;
    }


    private void typicalBF02MradToolStripMenuItem_Click(object sender, EventArgs e)
    {
        STEM_ConvergenceAngle = 25.0 / 1000;
        STEM_DetectorInnerAngle = 0;
        STEM_DetectorOuterAngle = 5.0 / 1000;
    }

    private void typicalABF1224MradToolStripMenuItem_Click(object sender, EventArgs e)
    {
        STEM_ConvergenceAngle = 25.0 / 1000;
        STEM_DetectorInnerAngle = 12.0 / 1000;
        STEM_DetectorOuterAngle = 24.0 / 1000;
    }

    private void typicalLAADF2560MradToolStripMenuItem_Click(object sender, EventArgs e)
    {
        STEM_ConvergenceAngle = 25.0 / 1000;
        STEM_DetectorInnerAngle = 26.0 / 1000;
        STEM_DetectorOuterAngle = 60.0 / 1000;
    }

    private void typicalHAADF80250MradToolStripMenuItem_Click(object sender, EventArgs e)
    {
        STEM_ConvergenceAngle = 25.0 / 1000;
        STEM_DetectorInnerAngle = 80.0 / 1000;
        STEM_DetectorOuterAngle = 250.0 / 1000;

    }

    #endregion

    #region プリセットフォーム、CTFグラフフォームの表示/非表示
    private void checkBoxPreset_CheckedChanged(object sender, EventArgs e)
    {
        FormPresets.Visible = checkBoxPreset.Checked;
    }

    private void checkBoxShowLensFunctionGraph_CheckedChanged(object sender, EventArgs e)
    {
        FormCTF.Visible = checkBoxCTF.Checked;
    }
    #endregion

    //261105Cl 削除: 空のハンドラ。radioButtonPotentialShowPhase は DisplaySelection_Changed へ配線し直した
    //private void radioButtonPotentialShowPhase_CheckedChanged(object sender, EventArgs e)
    //{
    //
    //}
}

