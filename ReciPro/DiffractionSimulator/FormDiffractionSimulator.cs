#region using
using BitMiracle.LibTiff.Classic;
using Crystallography.OpenGL;
using MathNet.Numerics;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using V3 = OpenTK.Mathematics.Vector3d;
using OpenTK.Mathematics;
// using ZLinq; // 261111Cl 削除: ZLinq を外したため
#endregion

namespace ReciPro;

public partial class FormDiffractionSimulator : FormBase
{
    #region フィールド、プロパティ

    #region 親/子フォーム、コントロールのField
    public FormMain formMain;
    public FormDiffractionSimulatorCBED FormDiffractionSimulatorCBED;
    public FormDiffractionSimulatorGeometry FormDiffractionSimulatorGeometry;
    public FormDiffractionSimulatorDynamicCompression FormDiffractionSimulatorDynamicCompression;
    public FormALCHEMI FormALCHEMI;//260807Cl 追加: ALCHEMI シミュレータ (設計 §5.5)
    public FormDiffractionSpotInfo FormDiffractionBeamTable;
    public FormDiffractionSimulatorHolder FormDiffractionSimulatorHolder;

    private GLControlAlpha glControl;
    private GLControlAlpha glControlZsort;
    private GLControlAlpha glControlPPLL;

    private readonly Timer timer = new();
    #endregion

    #region フォームのプロパティ
    // 260521Cl: numericBoxClientWidth/Height → sizeControl1 へ置換 (プロパティ名は Macro.cs が参照するため維持)
    //public int ClientWidth { get => numericBoxClientWidth.ValueInteger; set => numericBoxClientWidth.Value = value; }
    //public int ClientHeight { get => numericBoxClientHeight.ValueInteger; set => numericBoxClientHeight.Value = value; }
    public int ClientWidth { get => sizeControl1.ImageWidth; set => sizeControl1.ImageWidth = value; }
    public int ClientHeight { get => sizeControl1.ImageHeight; set => sizeControl1.ImageHeight = value; }
    //private Size lastPanelSize { get; set; } = new Size(0, 0); // 261230Cl 変更前 (代入だけで、どこからも読まれていない)
    #endregion

    #region 計算モード
    public enum CalcModes { Excitation, Kinematical, Dynamical }
    /// <summary>計算モードを取得/設定</summary>
    public CalcModes CalcMode
    {
        get
        {
            if (radioButtonIntensityExcitation.Checked) return CalcModes.Excitation;
            else if (radioButtonIntensityKinematical.Checked) return CalcModes.Kinematical;
            else return CalcModes.Dynamical;
        }
        set
        {
            if (value == CalcModes.Excitation)
                radioButtonIntensityExcitation.Checked = true;
            else if (value == CalcModes.Kinematical)
                radioButtonIntensityKinematical.Checked = true;
            else
            {
                Source = WaveSource.Electron;
                radioButtonIntensityDynamical.Checked = true;
            }
        }
    }
    #endregion

    #region 光学モード
    public enum BeamModes { Parallel, PrecessionElectron, PrecessionXray, Convergence }

    /// <summary>260723Cl 追加: Back Laue モードかどうか (BeamModes 列挙に含まれず BeamMode getter では判別できないため。マクロ SpotInfo の未対応ガード用)</summary>
    public bool IsBackLaue => radioButtonBeamBackLaue.Checked;

    /// <summary>光学系を取得/設定</summary>
    public BeamModes BeamMode
    {
        get
        {
            if (radioButtonBeamParallel.Checked) return BeamModes.Parallel;
            else if (radioButtonBeamPrecessionElectron.Checked) return BeamModes.PrecessionElectron;
            else if (radioButtonBeamPrecessionXray.Checked) return BeamModes.PrecessionXray;//260717Cl 修正: コピペミスで PrecessionElectron を返していた
            else return BeamModes.Convergence;
        }
        set
        {
            if (value == BeamModes.Parallel)
                radioButtonBeamParallel.Checked = true;
            else if (value == BeamModes.PrecessionXray)
            {
                Source = WaveSource.Xray;
                radioButtonBeamPrecessionXray.Checked = true;
            }
            else if (value == BeamModes.PrecessionElectron)
            {
                Source = WaveSource.Electron;
                radioButtonBeamPrecessionElectron.Checked = true;
            }
            else
            {
                Source = WaveSource.Electron;
                radioButtonBeamConvergence.Checked = true;
            }
        }
    }
    #endregion

    #region 線源
    public double EwaldRadius => 1 / WaveLength;
    public double WaveLength { get => waveLengthControl.WaveLength; set => waveLengthControl.WaveLength = value; }
    public double Energy { get => waveLengthControl.Energy; set => waveLengthControl.Energy = value; }

    public WaveSource Source { get => waveLengthControl.WaveSource; set => waveLengthControl.WaveSource = value; }

    #endregion

    #region 試料のプロパティ
    //public double ExcitationError => numericBoxSpotRadius.Value; // 260813Cl 旧: getterのみで、マクロから Spot radius を設定できなかった (清華大 Xinyue 氏指摘: SpotInfo() の cutoff が GUI 状態依存)
    public double ExcitationError { get => numericBoxSpotRadius.Value; set => numericBoxSpotRadius.Value = value; } // 260813Cl

    public double Thickness { get => numericBoxThickness.Value; set => numericBoxThickness.Value = value; }
    #endregion

    #region 歳差 (電子) の設定 // 261231Cl 追加
    /// <summary>歳差角 (mrad)</summary>
    public double PrecessionAngle { get => numericBoxPED_Semiangle.Value; set => numericBoxPED_Semiangle.Value = value; }

    /// <summary>歳差の円錐を分ける方位の数 (「自動」なら歳差角と厚さから決めた数)。0 を入れると「自動」になる</summary>
    public int PrecessionSteps
    {
        get => checkBoxPED_AutoStep.Checked ? BetheMethod.RecommendedPrecessionSteps(numericBoxPED_Semiangle.Value / 1000, numericBoxThickness.Value) : numericBoxPED_Step.ValueInteger;
        set
        {
            if (value != 0) pedManualSteps = Math.Clamp(value, (int)numericBoxPED_Step.Minimum, (int)numericBoxPED_Step.Maximum);
            if (checkBoxPED_AutoStep.Checked != (value == 0)) checkBoxPED_AutoStep.Checked = value == 0; // 切り替えの中で描き直す
            else if (value != 0) numericBoxPED_Step.Value = pedManualSteps;
        }
    }
    /// <summary>直前の描画で実際に使った方位の数</summary>
    internal int PrecessionStepsUsed => pedCoarse && checkBoxPED_AutoStep.Checked ? PedCoarseSteps : PrecessionSteps;

    /// <summary>「自動」で、マウスのボタンを押している間・主画面で自動で回している間に使う方位の数</summary>
    private const int PedCoarseSteps = 36;
    /// <summary>直前の描画が <see cref="PedCoarseSteps"/> で描いた途中の図か</summary>
    private bool pedCoarse;
    /// <summary>手で決めた方位の数 (「自動」を外したときに戻す)</summary>
    private int pedManualSteps = PedCoarseSteps;
    /// <summary>「自動」の数で最後に解いた条件 (厚さは固有解を使い回せるので入れない)。同じ条件なら、ボタンを押している間も粗くしない</summary>
    private (Crystal Crystal, string Key)? pedSolved;
    private readonly System.Windows.Forms.Timer timerPedRefine = new() { Interval = 150 };

    private (Crystal, string) PedSolutionKey() => (formMain.Crystal,
        FormattableString.Invariant($"{Energy}|{formMain.Crystal.RotationMatrix.Tuple}|{numericBoxPED_Semiangle.Value}|{numericBoxNumOfBlochWave.ValueInteger}|{PrecessionSteps}"));

    /// <summary>描く前に、方位の数を決めて欄に出す。screen = 画面に描くとき (画像の保存・コピーでは粗くしない)</summary>
    private void PreparePedSteps(bool screen)
    {
        if (!radioButtonBeamPrecessionElectron.Checked || !checkBoxPED_AutoStep.Checked) { pedCoarse = false; return; }
        var steps = PrecessionSteps;
        numericBoxPED_Step.Value = steps;
        pedCoarse = screen && !pedRefining && steps > PedCoarseSteps && (MouseButtons != MouseButtons.None || formMain.timer.Enabled) && pedSolved != PedSolutionKey();
        if (pedCoarse) timerPedRefine.Start();
    }

    /// <summary>直前の描画が途中の図なら、回している間でも自動の数で描き直す (マクロが強度を取り出す前)</summary>
    internal void RefinePrecession()
    {
        if (!pedCoarse || !checkBoxPED_AutoStep.Checked) return;
        pedRefining = true;
        try { Draw(); }
        finally { pedRefining = false; }
    }
    private bool pedRefining;
    /// <summary>描いている先が画面か (false = 画像の保存・コピー・印刷・動画)</summary>
    private bool drawingToScreen = true;
    /// <summary>歳差の固有解を持っている結晶 (描かなくなったら手放す)</summary>
    private readonly HashSet<Crystal> pedHolders = new(ReferenceEqualityComparer.Instance);

    /// <summary>ボタンを離した・自動で回すのを止めたら、自動の数で描き直す</summary>
    private void TimerPedRefine_Tick(object sender, EventArgs e)
    {
        if (MouseButtons != MouseButtons.None || formMain.timer.Enabled) return;
        timerPedRefine.Stop();
        if (Visible) Draw(); // 途中で画像を保存すると pedCoarse は戻っているので、見ない (固有解が残っていれば一瞬で終わる)
    }

    private void checkBoxPED_AutoStep_CheckedChanged(object sender, EventArgs e)
    {
        numericBoxPED_Step.ReadOnly = checkBoxPED_AutoStep.Checked;
        if (!checkBoxPED_AutoStep.Checked && numericBoxPED_Step.ValueInteger != pedManualSteps)
            numericBoxPED_Step.Value = pedManualSteps; // ここで描き直す
        else
            Draw();
    }

    private void numericBoxPED_Step_ValueChanged(object sender, EventArgs e)
    {
        if (checkBoxPED_AutoStep.Checked) return; // 自動の数は PreparePedSteps が描く前に入れる
        pedManualSteps = numericBoxPED_Step.ValueInteger;
        Draw();
    }

    private FormPrecessionStepComparison formPrecessionStepComparison;
    private void buttonPED_CompareSteps_Click(object sender, EventArgs e)
    {
        formPrecessionStepComparison ??= new FormPrecessionStepComparison { FormDiffractionSimulator = this, Owner = this, Icon = Icon };
        formPrecessionStepComparison.Visible = true;
        formPrecessionStepComparison.BringToFront();
    }
    #endregion

    #region 動力学計算のプロパティ
    public int NumberOfDiffractedWaves { get => numericBoxNumOfBlochWave.ValueInteger; set => numericBoxNumOfBlochWave.Value = value; }

    #endregion

    #region シミュレーション画面のプロパティ

    /// <summary>中心位置を固定するかどうか</summary>
    public bool IsCenterFixed
    {
        get => checkBoxFixCenter.Checked;
        set
        {
            if (checkBoxFixCenter.Checked != value)
            {
                checkBoxFixCenter.Checked = value;
                Draw();
            }
        }
    }

    /// <summary>シミュレーション画像を水平反転するかどうか</summary>
    public bool FlipHorizontally
    {
        get => checkBoxFlipHorizontally.Checked;
        set
        {
            if (checkBoxFlipHorizontally.Checked != value)
            {
                checkBoxFlipHorizontally.Checked = value;
                Draw();
            }
        }
    }
    /// <summary>シミュレーション画像を上下反転するかどうか</summary>
    public bool FlipVertically
    {
        get => checkBoxFlipVertically.Checked;
        set
        {
            if (checkBoxFlipVertically.Checked != value)
            {
                checkBoxFlipVertically.Checked = value;
                Draw();
            }
        }
    }

    /// <summary>シミュレーション画像を明暗反転させるかどうか</summary>
    public bool NegativeImage
    {
        get => checkBoxNegativeImage.Checked;
        set
        {
            if (checkBoxNegativeImage.Checked != value)
            {
                checkBoxNegativeImage.Checked = value;
                Draw();
            }
        }
    }

    public double ResolutionInNMinv
    {
        set
        {
            var val = radioButtonResoUnitMilliMeter.Checked ? CameraLength2 * Math.Tan(2 * Math.Asin(WaveLength * value / 2.0)) :
                 value;

            var skip = skipDrawing; // 270101Cl 追加: 外側が止めている描画を、ここで再開しない
            skipDrawing = true;
            // 261230Cl 変更前
            //if (val > numericBoxResolution.Maximum)
            //    numericBoxResolution.Value = numericBoxResolution.Maximum;
            //else if (val < numericBoxResolution.Minimum)
            //    numericBoxResolution.Value = numericBoxResolution.Minimum;
            //else
            //    numericBoxResolution.Value = val;
            numericBoxResolution.Value = Math.Clamp(val, numericBoxResolution.Minimum, numericBoxResolution.Maximum); // 261230Cl 変更
            skipDrawing = skip; // 270101Cl 変更 (旧: false)

            //SetProjection();
            SetVector();
            Draw();
        }
        get
        {
            if (radioButtonResoUnitNanometerInv.Checked)//単位がnm^-1/pixの時はそのまま返す
                return numericBoxResolution.Value;
            else//GUI上での表示単位が mm/pixの時 (261230Cl 訂正)
                return 2.0 * Math.Sin(Math.Atan(numericBoxResolution.Value / CameraLength2) / 2.0) / WaveLength;
        }

    }

    /// <summary>画面解像度 mm/pix</summary>
    public double Resolution
    {
        set
        {
            var val = radioButtonResoUnitMilliMeter.Checked ? value :
                 2.0 * Math.Sin(Math.Atan(value / CameraLength2) / 2.0) / WaveLength;

            var skip = skipDrawing; // 270101Cl 追加: 外側が止めている描画を、ここで再開しない
            skipDrawing = true;
            // 261230Cl 変更前
            //if (val > numericBoxResolution.Maximum)
            //    numericBoxResolution.Value = numericBoxResolution.Maximum;
            //else if (val < numericBoxResolution.Minimum)
            //    numericBoxResolution.Value = numericBoxResolution.Minimum;
            //else
            //    numericBoxResolution.Value = val;
            numericBoxResolution.Value = Math.Clamp(val, numericBoxResolution.Minimum, numericBoxResolution.Maximum); // 261230Cl 変更
            skipDrawing = skip; // 270101Cl 変更 (旧: false)

            //SetProjection();
            SetVector();
            Draw();
        }
        get
        {
            if (radioButtonResoUnitMilliMeter.Checked)//単位がmm/pixの時はそのまま返す
                return numericBoxResolution.Value;
            else//GUI上での表示単位が nm^-1/pixの時
                return CameraLength2 * Math.Tan(2 * Math.Asin(WaveLength * numericBoxResolution.Value / 2.0));

        }
    }
    public LengthUnitEnum ResolutionUnit
    {
        get => radioButtonResoUnitMilliMeter.Checked ? LengthUnitEnum.MilliMeter : LengthUnitEnum.NanoMeterInverse;
        set
        {
            if (value == LengthUnitEnum.MilliMeter)
            {
                radioButtonResoUnitNanometerInv.Checked = false;
                radioButtonResoUnitMilliMeter.Checked = true;
            }
            else
            {
                radioButtonResoUnitMilliMeter.Checked = false;
                radioButtonResoUnitNanometerInv.Checked = true;
            }
        }
    }

    #endregion 

    #region 検出器の幾何学パラメータ

    public double CameraLength2
    {
        set
        {
            numericBoxCameraLength2.Value = value;
            FormDiffractionSimulatorGeometry.CameraLength2 = value;
            //Draw(); // 270102Cl 変更前: 上の代入で、反射の作り直しと描画まで済んでいる (同じ図を何度も描いていた)
        }
        get => FormDiffractionSimulatorGeometry == null ? 0 : FormDiffractionSimulatorGeometry.CameraLength2;
    }

    public double Tau { set => FormDiffractionSimulatorGeometry.Tau = value; get => FormDiffractionSimulatorGeometry == null ? 0 : FormDiffractionSimulatorGeometry.Tau; }

    public double Phi { set => FormDiffractionSimulatorGeometry.Phi = value; get => FormDiffractionSimulatorGeometry == null ? 0 : FormDiffractionSimulatorGeometry.Phi; }

    public double CosTau => FormDiffractionSimulatorGeometry.CosTau;
    public double CosTauSquare => FormDiffractionSimulatorGeometry.CosTauSquare;
    public double SinTau => FormDiffractionSimulatorGeometry.SinTau;
    public double SinTauSquare => FormDiffractionSimulatorGeometry.SinTauSquare;
    public double CosPhi => FormDiffractionSimulatorGeometry.CosPhi;
    public double CosPhiSquare => FormDiffractionSimulatorGeometry.CosPhiSquare;
    public double SinPhi => FormDiffractionSimulatorGeometry.SinPhi;
    public double SinPhiSquare => FormDiffractionSimulatorGeometry.SinPhiSquare;

    /// <summary>
    /// (CosPhi, SinPhi, 0) の周りに Tau回転する行列
    ///  Cos2Phi * (1 - CosTau) + CosTau | CosPhi * SinPhi * (1 - CosTau)  |  SinPhi * SinTau
    ///  CosPhi * SinPhi * (1 - CosTau)  | Sin2Phi * (1 - CosTau) + CosTau | -CosPhi * SinTau
    /// -SinPhi * SinTau                 | cosPhi  * sinTau                |  CosTau 
    /// この行列をv＝(X,Y,CL2)に作用させると、検出器座標(X,Y)を実空間座標に変換できる。
    /// </summary>
    public Matrix3D DetectorRotation
        => FormDiffractionSimulatorGeometry == null ? new Matrix3D() : FormDiffractionSimulatorGeometry.DetectorRotation;


    public Matrix3D DetectorRotationInv => FormDiffractionSimulatorGeometry.DetectorRotationInv;
    /// <summary>画像の中心。検出器(Detector)座標系(Foot原点)で表現</summary>
    public PointD Foot { get; set; } = new PointD(0, 0);

    /// <summary>270102Cl 追加: 直接スポットを画像の中心にする <see cref="Foot"/>。検出器の傾きで投影できないときは (0, 0) (NaN を入れると、反射の探索が終わらない)</summary>
    private PointD DirectSpotCenter => ConvertReciprocalToDetector(new Vector3DBase(0, 0, 0)) is var p && p.IsNaN ? new PointD(0, 0) : -p;

    public PointD FixedCenter
    {
        get
        {

            if (comboBoxCenter.SelectedIndex == 0)//foot of perpendicular from sample (270102Cl 訂正: 次の行と逆だった)
                return new PointD(0, 0);
            else if (comboBoxCenter.SelectedIndex == 1)//direct spot
                //return -ConvertReciprocalToDetector(new Vector3DBase(0, 0, 0)); // 270102Cl 変更前
                return DirectSpotCenter; // 270102Cl 変更
            else//検出器の中心
            {
                var fdsg = FormDiffractionSimulatorGeometry;

                if (FormDiffractionSimulatorGeometry.ShowDetectorArea)
                    return new PointD(fdsg.FootX - fdsg.DetectorWidth / 2.0, fdsg.FootY - fdsg.DetectorHeight / 2.0) * fdsg.DetectorPixelSize;
                else
                    return new PointD(0, 0);
            }
        }
    }

    #endregion

    #region イベント制御
    /// <summary>コントロールイベントをスキップする</summary>
    public bool SkipEvent { get; set; } = false;

    private bool skipDrawing = false;
    /// <summary>描画をスキップする (Draw関数に入ったらすぐに判定) (コントロールイベントをスキップする場合は、SkipEventを使う)</summary>
    public bool SkipDrawing { set { skipDrawing = value; if (!value) Draw(); } get => skipDrawing; }

    /// <summary>スポット位置などは計算するが、最終的なレンダリングを行うかどうか。</summary>
    public bool SkipRendering { get; set; } = false;

    /// <summary>このフラグがtrueの時は、計算をキャンセルする</summary>
    public bool CancelSetVector { get; set; } = false;
    #endregion

    //260717Cl 変更: 呼び出しごとに new Font を生成し Dispose されず GDI リークしていたため、サイズ不変時は再利用するキャッシュに
    //旧: private Font font => new("Segoe UI", (float)(trackBarStrSize.Value / 8.0/* * Resolution */));
    private Font fontCache;
    private Font font
    {
        get
        {
            var size = (float)(trackBarStrSize.Value / 8.0);
            if (fontCache == null || fontCache.Size != size)
            {
                fontCache?.Dispose();
                fontCache = new("Segoe UI", size);
            }
            return fontCache;
        }
    }
    public bool DynamicCompressionMode { get; set; } = false;
    public List<double[]> DynamicCompression_SpotInformation = [];

    /// <summary>261105Cl 追加 (監査 C8): この画面の SetVector が作った各結晶の VectorOfG (配列の参照で比べる)。
    /// EBSD・ステレオ投影なども同じ結晶の VectorOfG を自分の条件で作り直す (Crystal.SetVectorOfG は毎回新しい配列) ので、
    /// Draw で違う配列になっていたら、この画面の条件 (d の範囲・禁制反射・色) で作り直してから描く</summary>
    private readonly System.Runtime.CompilerServices.ConditionalWeakTable<Crystal, Vector3D[]> ownVectorOfG = new();

    /// <summary>261105Cl 追加 (監査 C8): この画面の菊池線の候補。旧は formMain.Crystal.VectorOfG_KikuchiLine で、EBSD (表示・指数付け) と
    /// 同じリストを上書きし合っていた</summary>
    private List<Vector3D> kikuchiLines = [];

    // 261230Cl 変更前
    //public double MouseSpeedFactor
    //{
    //    get
    //    {
    //        return
    //            Source == WaveSource.Electron ?
    //            trackBarRotationSpeed.Value * trackBarRotationSpeed.Value / 2.0 :
    //            trackBarRotationSpeed.Value * trackBarRotationSpeed.Value / 100.0;
    //    }
    //}
    public double MouseSpeedFactor => trackBarRotationSpeed.Value * trackBarRotationSpeed.Value / (Source == WaveSource.Electron ? 2.0 : 100.0); // 261230Cl 変更

    #endregion

    #region コンストラクタ、ロード、クローズ

    public FormDiffractionSimulator()
    {
        InitializeComponent();
        HelpPage = "7-diffraction-simulator"; //260529Cl 追加
        // 260731Cl 追加: ダークモード時は 3D 表示の背景既定色をフォーム背景 (SystemColors.Control = #202020) に合わせる。
        // Draw3D が colorControl3D_Background.Color を glControl.BackgroundColor へ同期するため、色コントロール側の既定値を変える。
        if (Application.IsDarkModeEnabled)
            colorControl3D_Background.Color = SystemColors.Control;
        this.SetStyle(ControlStyles.DoubleBuffer, true);
        this.SetStyle(ControlStyles.UserPaint, true);
        this.SetStyle(ControlStyles.AllPaintingInWmPaint, true);

        timerBlinkSpot.Tag = true;
        timerBlinkKikuchiLine.Tag = true;
        timerBlinkDebyeRing.Tag = true;
        timerBlinkScale.Tag = true;

        //260805Cl 追加: 菊池表示モード・品質プリセット。Items はコード側で設定
        //(form resx への手書き文字列は VS 再シリアライズで消えるため)
        //260806Cl i18n: Items は Loc で 11 言語対応 (言語切替は再起動制なのでコンストラクタ設定で足りる)。
        //SelectedIndex の意味は KikuchiMode / KikuchiQuality enum が正 (表示文字列は意味キーではない)。
        //Scale の Linear/Log/Tanh は関数名なので全言語共通 (comboBoxScaleColorScale の Gray/Fire と同じ慣行)
        //comboBoxKikuchiMode.Items.AddRange(new object[] { "Geometric", "Kinematical", "Dynamical band" }); //260806Cl 変更前
        comboBoxKikuchiMode.Items.AddRange(new object[] {
            //260807Cl ru のみ形容詞形から名詞形へ: 形容詞形 (Геометрический 105px 等) は
            //コンボ 98px に収まらず実キャプチャで文字切れになった。名詞形なら意味を落とさず収まる
            Crystallography.Localization.Loc(en: "Geometric", ja: "幾何学的", de: "Geometrisch", fr: "Géométrique", es: "Geométrico",
                pt: "Geométrico", it: "Geometrico", ru: "Геометрия", zhHans: "几何", zhHant: "幾何", ko: "기하학적"),
            Crystallography.Localization.Loc(en: "Kinematical", ja: "運動学的", de: "Kinematisch", fr: "Cinématique", es: "Cinemático",
                pt: "Cinemático", it: "Cinematico", ru: "Кинематика", zhHans: "运动学", zhHant: "運動學", ko: "운동학적"),
            //260806Cl 変更 (作者指示): 3 項目目を "Dynamical band" → "Dynamical" (Geometric/Kinematical と語形を揃える)
            Crystallography.Localization.Loc(en: "Dynamical", ja: "動力学的", de: "Dynamisch", fr: "Dynamique", es: "Dinámico",
                pt: "Dinâmico", it: "Dinamico", ru: "Динамика", zhHans: "动力学", zhHant: "動力學", ko: "동역학적") });
        comboBoxKikuchiMode.SelectedIndex = (int)KikuchiMode.Kinematical; //既定 = Kinematical (旧 checkBoxKikuchiLine_Kinematical=ON と同じ見た目。作者決定 2026-08-05)
        //comboBoxKikuchiQuality.Items.AddRange(new object[] { "Fast", "Standard", "High" }); //260806Cl 変更前
        comboBoxKikuchiQuality.Items.AddRange(new object[] {
            Crystallography.Localization.Loc(en: "Fast", ja: "高速", de: "Schnell", fr: "Rapide", es: "Rápido",
                pt: "Rápido", it: "Veloce", ru: "Быстро", zhHans: "快速", zhHant: "快速", ko: "고속"),
            Crystallography.Localization.Loc(en: "Standard", ja: "標準", de: "Standard", fr: "Standard", es: "Estándar",
                pt: "Padrão", it: "Standard", ru: "Стандарт", zhHans: "标准", zhHant: "標準", ko: "표준"),
            Crystallography.Localization.Loc(en: "High", ja: "高品質", de: "Hoch", fr: "Élevée", es: "Alta",
                pt: "Alta", it: "Alta", ru: "Высокое", zhHans: "高", zhHant: "高", ko: "고품질") });
        comboBoxKikuchiQuality.SelectedIndex = (int)KikuchiQuality.Standard;
        comboBoxKikuchiScale.Items.AddRange(new object[] { "Linear", "Log", "Tanh" }); //260806Cl 追加 (作者提案: 強度スケール選択)
        comboBoxKikuchiScale.SelectedIndex = (int)KikuchiBandRenderer.ScaleMode.Tanh; //既定 = Tanh (設計 §4)
        timerKikuchiDebounce.Tick += TimerKikuchiDebounce_Tick;
        components.Add(timerKikuchiDebounce); //260806Cl /simplify2 (H1): 他の timer と同様に components へ登録し Dispose 経路に載せる
        timerPedRefine.Tick += TimerPedRefine_Tick; // 261231Cl 追加
        components.Add(timerPedRefine); // 261231Cl 追加

        if (FormDiffractionSimulatorGeometry == null)
        {
            //lastPanelSize = graphicsBox.ClientSize; // 261230Cl 変更前

            FormDiffractionSimulatorGeometry = new FormDiffractionSimulatorGeometry { FormDiffractionSimulator = this, Owner = this }; // 260521Cl Phase6: Owner統一(§2.7、兄弟 CBED/Holder に合わせる)
            FormDiffractionSimulatorGeometry.comboBoxGradient.SelectedIndex = 0;
            FormDiffractionSimulatorGeometry.comboBoxScale1.SelectedIndex = 1;
            FormDiffractionSimulatorGeometry.comboBoxScale2.SelectedIndex = 0;
            FormDiffractionSimulatorGeometry.VisibleChanged += FormDiffractionSimulatorGeometry_VisibleChanged;

            FormDiffractionBeamTable = new FormDiffractionSpotInfo { FormDiffractionSimulator = this, Owner = this }; // 260521Cl Phase6: Owner統一(§2.7)

            FormDiffractionSimulatorDynamicCompression = new FormDiffractionSimulatorDynamicCompression { FormDiffractionSimulator = this, Owner = this }; // 260521Cl Phase6: Owner統一(§2.7)

            //260807Cl 追加: ALCHEMI シミュレータ。CBED と同じ外殻 (Owner=this・メニュー起動) だが、
            //出力はロッキング曲線で親キャンバスに載らないので自前の出力領域を持つ (設計 §5.5)
            FormALCHEMI = new FormALCHEMI { FormDiffractionSimulator = this, Owner = this };
        }

        FormDiffractionSimulatorCBED ??= new FormDiffractionSimulatorCBED
        {
            FormDiffractionSimulator = this,
            Owner = this
        };

        FormDiffractionSimulatorHolder ??= new FormDiffractionSimulatorHolder
        {
            FormDiffractionSimulator = this,
            Owner = this
        };

        timer.Interval = 1000;
        timer.Tick += ((sender, e) => graphicsBox.Refresh());
        timer.Start();
    }

    public void FormElectronDiffraction_Load(object sender, EventArgs e)
    {
        comboBoxScaleColorScale.SelectedIndex = 0;
        comboBoxCenter.SelectedIndex = 0;
        splitContainer1.SplitterDistance = splitContainer1.Width / 2;
        splitContainer1.Panel2Collapsed = true;

        numericBoxKikuchiThresholdOfLength.ReadOnly = false;

        Draw();

        WaveLengthControl_WaveSourceChanged(sender, e);

        // 261209Cl 変更 (issue #75): PPLL の部品は「指数を表示」を外したときに初めて作る (checkBox3D_ShowIndices_CheckedChanged)。
        //  作るだけで GL 4.3 のコンテキストとシェーダーを用意し、当時は約 844 MiB の SSBO も確保していた (下の NodeCoefficient = 2 が効いておらず既定の 10 のまま)。
        //  AMD Radeon Vega 9 (Surface Laptop 3) で回折シミュレータを開くと落ちる件の、原因の候補 (確かめてはいない)。
        //  SSBO は GLControlAlpha が最初の描画で NodeCoefficient の値どおりに確保するように改めた (2 × 2560 × 1440 × 24 B ≒ 169 MiB)
        //glControlPPLL = new GLControlAlpha(GLControlAlpha.FragShaders.PPLL)
        //{
        //    AllowMouseRotation = true,
        //    AllowMouseScaling = true,
        //    AllowMouseTranslating = true,
        //    Name = "glControlAxes",
        //    ProjectionMode = GLControlAlpha.ProjectionModes.Orhographic,
        //    ProjWidth = 20,
        //    NodeCoefficient = 2,
        //    MaxHeight = 1440,
        //    MaxWidth = 2560,
        //    RotationMode = GLControlAlpha.RotationModes.Object,
        //    Dock = DockStyle.Fill,
        //    LightPosition = new V3(100, 100, 100),
        //    BorderStyle = BorderStyle.Fixed3D,
        //};

        glControlZsort = new GLControlAlpha() //(GLControlAlpha.FragShaders.ZSORT)
        {
            AllowMouseRotation = true,
            AllowMouseScaling = true,
            AllowMouseTranslating = true,
            Name = "glControlAxes",
            ProjectionMode = GLControlAlpha.ProjectionModes.Orhographic,
            ProjWidth = 100,
            RotationMode = GLControlAlpha.RotationModes.Object,
            Dock = DockStyle.Fill,
            LightPosition = new V3(100, 100, 100),
            BorderStyle = BorderStyle.Fixed3D,
        };
        glControl = glControlZsort;
        splitContainer1.Panel2.Controls.Add(glControl);
        glControl.BringToFront();

        // 261105Cl 追加 (作者決定 C20): スポットのラベルの d は主窓の Å/nm に従うので、切り替えたら描き直す (Load は一度しか来ないので購読も一度)
        if (formMain?.crystalControl != null) // 261105Cl
            //formMain.crystalControl.LengthUnitChanged += (s, ev) => { if (Visible && toolStripButtonDspacing.Checked) Draw(); }; // 261105Cl // 261106Cl 変更前: d のラベルだけ
            // 261106Cl 変更 (作者決定 C2): 1/d・Sg のラベルとマウス位置の d・d⁻¹ も Å/nm に従う。ラベルは描き直し、マウス位置の欄は次にマウスを動かしたときに書き直す
            formMain.crystalControl.LengthUnitChanged += (s, ev) => { if (Visible && (toolStripButtonDspacing.Checked || toolStripButtonDspacingInv.Checked || toolStripButtonExcitationError.Checked)) Draw(); }; // 261106Cl
    }

    private void FormElectronDiffraction_FormClosing(object sender, FormClosingEventArgs e)
    {
        e.Cancel = true;
        formMain.toolStripButtonDiffractionSingle.Checked = false;
        this.Visible = false;
    }

    #endregion

    #region VisibleChanged
    private void FormDiffractionSimulatorGeometry_VisibleChanged(object sender, EventArgs e)
        => numericBoxCameraLength2.Enabled = !FormDiffractionSimulatorGeometry.Visible;

    private void FormElectronDiffraction_VisibleChanged(object sender, EventArgs e)
    {
        if (Visible)
        {
            Foot = new PointD(0, 0);
            //SetVector(); // 270102Cl 変更前 (2 行): 「検出器の中心」「直接スポット」に固定していても、開き直すと中心が戻っていた
            //Draw();
            DetectorChanged(); // 270102Cl 変更

            if (radioButtonBeamConvergence.Checked)
                FormDiffractionSimulatorCBED.Visible = true;

            tabControl.BringToFront();

            formMain.toolStripButtonDiffractionSingle.Checked = true;

            SkipEvent = true;
            // 260521Cl: numericBoxClientWidth/Height → sizeControl1 へ置換
            //numericBoxClientWidth.Value = graphicsBox.ClientSize.Width;
            //numericBoxClientHeight.Value = graphicsBox.ClientSize.Height;
            sizeControl1.Value = graphicsBox.ClientSize;
            SkipEvent = false;
        }
        else
        {
            FormDiffractionBeamTable.Visible = false;
            FormDiffractionSimulatorGeometry.Visible = false;
            FormDiffractionSimulatorCBED.Visible = false;
            FormDiffractionSimulatorDynamicCompression.Visible = false; // 261105Cl 追加 (監査 C25): 本体を閉じても動的圧縮・試料ホルダー・ALCHEMI の窓が残っていた
            FormDiffractionSimulatorHolder.Visible = false; // 261105Cl
            FormALCHEMI.Visible = false; // 261105Cl
            formPrecessionStepComparison?.Hide(); // 261231Cl 追加
        }
    }

    /// <summary>
    /// 260524Cl 追加: --capture 用。Show しただけでは描画ボックスが空 (灰色) になるため、現在結晶で回折スポットを描画する
    /// (VisibleChanged と同じ SetVector()+Draw())。通常操作には影響させず、呼び出し元は GuiCapture に限定する。
    /// </summary>
    internal void PrepareCaptureForGuiAudit()
    {
        if (formMain?.Crystal == null)
            return;
        SetVector();
        Draw();
    }

    /// <summary>
    /// 260602Cl 追加: --capture 用。モード別の全体図を撮るため、波長・入射ビーム・強度計算を代表状態へ設定する。
    /// "saed"=電子線・平行・運動学的 / "ped"=電子線・歳差(BeamMode 設定で自動的に動力学的) / "xray"=X線・平行・運動学的。
    /// 呼び出し元は GuiCapture に限定する (通常操作には使わない)。
    /// </summary>
    internal void SetCaptureMode(string mode)
    {
        switch (mode)
        {
            case "saed": Source = WaveSource.Electron; BeamMode = BeamModes.Parallel; CalcMode = CalcModes.Kinematical; break;
            case "ped": Source = WaveSource.Electron; BeamMode = BeamModes.PrecessionElectron; break;
            case "xray": Source = WaveSource.Xray; WaveLength = 0.154; BeamMode = BeamModes.Parallel; CalcMode = CalcModes.Kinematical; break; // 0.154 nm ≒ Cu Kα。波長を設定しないと電子線の 0.0025 nm が残り X線回折図にならない
        }
    }

    /// <summary>
    /// 260807Cl 追加: --capture 用。菊池タブを Dynamical モードの「実際に使われる状態」にする。
    /// 単に comboBoxKikuchiMode を切り替えるだけでは足りない — 菊池レイヤーが OFF だと
    /// SetVector が kikuchiLines を作らず (toolStripButtonKikuchiLines.Checked の分岐)、Draw も DrawKikuchiLine を通らないため (261230Cl 訂正)
    /// バンド計算が一度も走らず、注記ラベルにバンド数が出ない状態のスクショになる (260807Cl 実測)。
    /// レイヤー ON → 波長/入射ビームを電子線の代表状態へ → モードを Dynamical、の順で整える。
    /// 戻り値 = 呼び出し前の状態 (呼び出し元が finally で RestoreCaptureKikuchiState へ渡す)。
    /// 呼び出し元は GuiCapture に限定する。
    /// </summary>
    // internal (bool Layer, int Mode) PrepareCaptureKikuchiDynamical() // 261118Cl シグネチャ変更前
    // 261118Cl 変更: 選ばれていたタブも返す。菊池レイヤーを ON にするとタブが菊池へ自動で切り替わり (6352929c)、戻さないと
    //   後のモード別の全体図 (-saed/-ped/-xray) が菊池タブのまま撮れていた (2026-11-18 の /pages)
    internal (bool Layer, int Mode, TabPage Tab) PrepareCaptureKikuchiDynamical()
    {
        // var previous = (toolStripButtonKikuchiLines.Checked, comboBoxKikuchiMode.SelectedIndex); // 261118Cl 変更前
        var previous = (toolStripButtonKikuchiLines.Checked, comboBoxKikuchiMode.SelectedIndex, tabControl.SelectedTab); // 261118Cl 変更
        SetCaptureMode("saed"); //X線モードのままだと kV が違い、菊池の計算キーが噛み合わない
        toolStripButtonKikuchiLines.Checked = true; //CheckedChanged → SetVector + Draw で候補反射が用意される
        comboBoxKikuchiMode.SelectedIndex = (int)KikuchiMode.DynamicalBand;
        return previous;
    }

    /// <summary>
    /// 261128Cl 追加: --capture 用。README の見本の図にする: 電子線 200 kV・平行・動力学的な強度・Gauss の点・動力学の菊池バンド。
    /// 方位は呼び出し元 (GuiCapture) が FormMain で決める。画像の左上に重なる設定タブは後ろへ回す。
    /// モード別の全体図の後に撮るので、元へは戻さない (X 線モードのまま抜けるのと同じ扱い)
    /// </summary>
    internal void PrepareCaptureShowcase()
    {
        Source = WaveSource.Electron;
        Energy = 200; // 直前の X 線モードの波長を引き継がないように
        BeamMode = BeamModes.Parallel;
        CalcMode = CalcModes.Dynamical;
        radioButtonPointSpread.Checked = true; // Gaussian
        numericBoxSpotRadius.Value = 0.1; // Gauss の幅 (nm⁻¹)。既定 0.2 では中心付近の点が飽和して潰れる
        toolStripButtonIndexLabels.Checked = false; // 指数のラベルは出さない (点と菊池バンドを見せる)
        Resolution = 0.1; // 少し引いて、菊池バンドの交わりを広く見せる
        toolStripButtonKikuchiLines.Checked = true;
        comboBoxKikuchiMode.SelectedIndex = (int)KikuchiMode.DynamicalBand;
        comboBoxKikuchiQuality.SelectedIndex = (int)KikuchiQuality.High;
        numericBoxKikuchiBandNumber.Value = 50;
        HideCaptureSettingTabs();
    }

    /// <summary>261128Cl 追加: --capture 用。CBED (収束ビーム) の図にする。収束モードを選ぶと CBED の窓が開くので、それを返す</summary>
    internal FormDiffractionSimulatorCBED PrepareCaptureCbed()
    {
        toolStripButtonKikuchiLines.Checked = false;
        Source = WaveSource.Electron;
        Energy = 200;
        BeamMode = BeamModes.Convergence;
        HideCaptureSettingTabs();
        return FormDiffractionSimulatorCBED;
    }

    /// <summary>261128Cl 追加: --capture 用。画像の左上に重なる設定タブを後ろへ回す (マウスが画像の上へ出たときと同じ)</summary>
    internal void HideCaptureSettingTabs()
    {
        splitContainer1.BringToFront();
        graphicsBox.Refresh();
    }

    /// <summary>260807Cl 追加: <see cref="PrepareCaptureKikuchiDynamical"/> の戻り値で元の状態へ戻す</summary>
    // internal void RestoreCaptureKikuchiState((bool Layer, int Mode) previous) // 261118Cl シグネチャ変更前
    internal void RestoreCaptureKikuchiState((bool Layer, int Mode, TabPage Tab) previous) // 261118Cl 変更: タブも戻す
    {
        comboBoxKikuchiMode.SelectedIndex = previous.Mode;
        toolStripButtonKikuchiLines.Checked = previous.Layer;
        if (previous.Tab != null) tabControl.SelectedTab = previous.Tab; // 261118Cl 追加: レイヤーを戻した後で (ON→OFF の切り替えでもタブが動きうるので最後に)
    }

    /// <summary>260807Cl 追加: --capture 用。菊池タブとその注記ラベル (クロップ対象と採寸対象)。
    /// GuiCapture が Designer の private フィールドを名前検索で掘らずに済むようにする</summary>
    internal (TabPage Tab, Label Notice) CaptureKikuchiTab => (tabPageKikuchi, labelKikuchiNotice);

    /// <summary>
    /// 260524Cl 追加: --capture 用。回折スポット情報 (FormDiffractionBeamTable) の表は動力学計算をしないと空のまま。
    /// 「動力学効果」を選び、Bethe の回折波を計算 (UI の Draw 相当の計算部分) して配線済みの表を populate し、その表を返す。
    /// フォーム自体を表示しなくても表は埋まる (graphicsBox 描画は不要)。呼び出し元は GuiCapture (FormMain 経由) に限定する。
    /// </summary>
    internal FormDiffractionSpotInfo PrepareCaptureSpotInfoForGuiAudit()
    {
        var crystal = formMain?.Crystal;
        if (crystal == null || FormDiffractionBeamTable == null)
            return null;
        try
        {
            radioButtonIntensityDynamical.Checked = true; // 「動力学効果」を選択 (これが無いと表は空のまま)
            FormDiffractionBeamTable.Visible = true;        // Draw がこの表を populate する条件 (Draw 内 if (FormDiffractionBeamTable.Visible))
            // Draw は g-vector 探索 → 動力学(Bethe)計算 → SetTable を行うが、SetProjection に graphicsBox のサイズが要る。
            // FormMain 配下のこのインスタンスは未表示なので、画面外で一時的に表示してレイアウトさせてから Draw する。
            StartPosition = FormStartPosition.Manual;
            ShowInTaskbar = false;
            Location = new System.Drawing.Point(-32000, -32000);
            if (!Visible)
                Show();
            Application.DoEvents();
            SetVector();
            Draw(); // g-vector 探索 → 動力学(Bethe)計算 → FormDiffractionBeamTable.SetTable で表を populate
            Application.DoEvents();
        }
        catch { /* 計算失敗時は空表のまま撮らせる (キャプチャ全体は止めない) */ }
        return FormDiffractionBeamTable;
    }
    #endregion

    #region プロジェクション行列の設定
    /// <summary>プロジェクション行列の設定を行う。</summary>
    public bool SetProjection(Graphics g = null)
    {
        float xSign = FlipHorizontally ? -1 : 1;
        float ySign = FlipVertically ? -1 : 1;

        if (g != null && graphicsBox.ClientSize.Width != 0 && graphicsBox.ClientSize.Height != 0)
            try
            {
                //g.Transform = new Matrix(...); // (260611Ch) 旧: Matrix が未解放
                using var transform = new Matrix( // (260611Ch)
                (float)(xSign / Resolution), 0, 0, (float)(ySign / Resolution),
                (float)(graphicsBox.ClientSize.Width / 2.0 + xSign * Foot.X / Resolution),
                (float)(graphicsBox.ClientSize.Height / 2.0 + ySign * Foot.Y / Resolution));
                g.Transform = transform; // (260611Ch)
            }
            catch { return false; }
        return true;
    }
    #endregion

    #region Draw関数。ここから、DrawScale, DrawKikuchiLine, DrawDebyeRing, DrawDiffractionSpotsが呼び出される。

    private void Draw(object sender, EventArgs e) => Draw();

    /// <summary>261118Cl 追加 (codex2 第 11 回): 直前の <see cref="Draw(Graphics, bool, bool)"/> の結果。Completed = 今回描き終えたか (描画の一時停止・
    /// 投影の失敗などで描かなかったら false と理由)、LayerFailure = 今回描いた層のうち今回の条件の結果を出せなかったもの
    /// (動力学の斑点の失敗、CBED の最後の計算の失敗 (前の円盤を表示)、菊池の動力学の計算中・失敗 (前のプロファイルを表示))</summary>
    public sealed record DrawStatus(bool Completed, string Reason, string LayerFailure);
    /// <summary>261118Cl 追加 (codex2 第 11 回): 直前の描画の結果 (<see cref="DrawStatus"/>)。マクロの保存はこれで決める</summary>
    public DrawStatus LastDrawStatus { get; private set; } = new(false, "not drawn yet", null);

    /// <summary>逆空間描画関数</summary>
    /// <param name="g">Graphicsオブジェクトを指定</param>
    /// <param name="drawLabel">ラベルを書く時は、true</param>
    /// <param name="drawOverlappedImage">オーバーラップイメージを描く時はtrue. ただし、trueでも、画像がセットされていない場合は描かない　</param>
    /// <returns>261118Cl 追加 (codex2 第 11 回): 今回描き終えたら true (詳細は <see cref="LastDrawStatus"/>)</returns>
    // public void Draw(Graphics g = null, bool drawLabel = true, bool drawOverlappedImage = true) // 261118Cl 変更前
    public bool Draw(Graphics g = null, bool drawLabel = true, bool drawOverlappedImage = true)
    {
        if (this.InvokeRequired)//別スレッドから呼び出されたとき Invokeして呼びなおす
        {
            //this.Invoke(new Action(() => Draw(g, drawLabel, drawOverlappedImage)), null); // 261111Cl 変更前
            // this.Invoke(() => Draw(g, drawLabel, drawOverlappedImage)); // 261111Cl 変更 // 261118Cl 変更前
            // return;
            return this.Invoke(() => Draw(g, drawLabel, drawOverlappedImage)); // 261118Cl 変更: 結果を返す
        }

        // if (SkipDrawing) return; // 261118Cl 変更前 (以下の return 3 か所も同じ: 描かなかった理由を残す)
        // if (SkipDrawing) { LastDrawStatus = new(false, "drawing is suspended (a CBED calculation is running)", null); return false; } // 261118Cl (1 時間より前の版)
        if (SkipDrawing) { LastDrawStatus = new(false, "drawing is suspended (a calculation or a change of the settings is in progress)", null); return false; } // 261118Cl 変更 (codex2 第 12 回): 止める理由は CBED だけでない

        var sw = new Stopwatch();
        sw.Start();

        if (formMain == null || formMain.Crystal == null || FormDiffractionSimulatorGeometry == null || formMain.Crystal.A * formMain.Crystal.B * formMain.Crystal.C == 0)
        { LastDrawStatus = new(false, "no crystal or detector geometry", null); return false; }

        // 261105Cl 追加 (監査 C8): EBSD・ステレオ投影などが同じ結晶の VectorOfG を自分の条件 (d の範囲・Flag1・色なし) で作り直した後は、
        //  黒いスポット・禁制反射の設定の無視などになっていた。この画面の SetVector が作った配列でなければ作り直してから描く
        // 261121Cl 移動: g を取る前に済ませる。SetVector はステータスバーの文字を書き換え、レイアウトがまだ済んでいない画面
        //  (表示の拡大率 150 % で、起動中のまだ表示していないこの画面) ではそれで graphicsBox の大きさが変わる。大きさが変わると
        //  描画バッファが作り直されて先に取った g が破棄され、下の FillRectangle が "Parameter is not valid" で落ちて起動できなかった (v.4.952)
        //if (toolStripButtonDiffractionSpots.Checked && formMain.Crystals.Any(c => !ownVectorOfG.TryGetValue(c, out var own) || !ReferenceEquals(own, c.VectorOfG))) // 261105Cl // 270102Cl 変更前
        if ((toolStripButtonDiffractionSpots.Checked || toolStripButtonKikuchiLines.Checked || toolStripButtonDebyeRing.Checked) // 270102Cl 変更: 菊池線・デバイ環だけを描くときも
            && formMain.Crystals.Any(c => !ownVectorOfG.TryGetValue(c, out var own) || !ReferenceEquals(own, c.VectorOfG)))
            SetVector(); // 261105Cl

        PreparePedSteps(g == null); // 261231Cl 追加: 欄の書き換えは g を取る前に
        drawingToScreen = g == null; // 270101Cl 追加
        //グラフィックスボックスに描画する場合
        g ??= graphicsBox.Graphics;

        if (!SetProjection(g))
        { LastDrawStatus = new(false, "the projection could not be set", null); return false; }
        var layerFailures = new List<string>(); // 261118Cl 追加 (codex2 第 11 回)

        //if (toolStripButtonDiffractionSpots.Checked && formMain.Crystals.Any(c => !ownVectorOfG.TryGetValue(c, out var own) || !ReferenceEquals(own, c.VectorOfG))) // 261105Cl // 261121Cl 移動前 (g を取る前へ移した)
        //    SetVector(); // 261105Cl // 261121Cl 移動前

        //背景を描画
        //if (drawOverlappedImage) // 261105Cl 変更前 (監査 C10): 重ね画像を描かないとき (検出器範囲の保存・コピーで "No") は背景まで描かず、透明な画像になっていた
        {
            var topleft = convertScreenToDetector(new Point(0, 0));
            var bottomright = convertScreenToDetector(new Point(graphicsBox.ClientSize.Width, graphicsBox.ClientSize.Height));

            var left = (float)Math.Min(topleft.X, bottomright.X);
            var top = (float)Math.Min(topleft.Y, bottomright.Y);
            var width = (float)Math.Abs(topleft.X - bottomright.X);
            var height = (float)Math.Abs(topleft.Y - bottomright.Y);

            //g.FillRectangle(new SolidBrush(colorControlBackGround.Color), new RectangleF(left, top, width, height)); // (260611Ch) 旧: SolidBrush が未解放
            using var backgroundBrush = new SolidBrush(colorControlBackGround.Color); // (260611Ch)
            g.FillRectangle(backgroundBrush, new RectangleF(left, top, width, height));
            //g.Clear(colorControlBackGround.Color);
        }

        g.SmoothingMode = SmoothingMode.None;

        g.InterpolationMode = InterpolationMode.NearestNeighbor;
        g.PixelOffsetMode = PixelOffsetMode.Half;

        var fdsg = FormDiffractionSimulatorGeometry;
        var start = new PointD(-fdsg.DetectorPixelSize * fdsg.FootX, -fdsg.DetectorPixelSize * fdsg.FootY);
        var end = new PointD(fdsg.DetectorPixelSize * (fdsg.DetectorWidth - fdsg.FootX), fdsg.DetectorPixelSize * (fdsg.DetectorHeight - fdsg.FootY));
        //画像の重ね合わせ
        if (drawOverlappedImage && fdsg.ShowDetectorArea && fdsg.OverlappedImage != null)
        {
            var cm = new ColorMatrix();
            cm.Matrix00 = cm.Matrix11 = cm.Matrix22 = cm.Matrix44 = 1;
            cm.Matrix33 = fdsg.ImageOpacity;
            //var ia = new ImageAttributes();//ImageAttributesオブジェクトの作成 // (260611Ch) 旧: ImageAttributes が未解放
            using var ia = new ImageAttributes();//ImageAttributesオブジェクトの作成 // (260611Ch)
            ia.SetColorMatrix(cm);
            var dest = new PointF[] { start.ToPointF(), new((float)end.X, (float)start.Y), new((float)start.X, (float)end.Y) };//左上、右上、左下の順番
            g.DrawImage(fdsg.OverlappedImage, dest, new RectangleF(0, 0, fdsg.OverlappedImage.Width, fdsg.OverlappedImage.Height), GraphicsUnit.Pixel, ia);
        }

        //CBEDの重ね合わせ
        // 261118Cl 変更 (codex2 第 12 回): 最後の要求が成功で終わっていなければ (計算中・取消・拒否・失敗。円盤がまだ無いときも)、今回の条件の結果は無い
        if (FormDiffractionSimulatorCBED.Visible && FormDiffractionSimulatorCBED.LastRunFailure is { } cbedFailure)
            layerFailures.Add($"CBED: no result for the last request ({cbedFailure}); {(FormDiffractionSimulatorCBED.Disks != null ? "the disks shown are from the previous calculation" : "no disks are shown")}");
        else if (FormDiffractionSimulatorCBED.Visible && FormDiffractionSimulatorCBED.Disks != null && !FormDiffractionSimulatorCBED.CompletedMatchesCurrent) // 261118Cl 追加 (codex2 第 13 回): 成功の後に条件を変えた
            layerFailures.Add("CBED: the disks shown were computed for other conditions (run the CBED calculation again)");
        if (FormDiffractionSimulatorCBED.Visible && FormDiffractionSimulatorCBED.Disks != null)
        {
            // if (FormDiffractionSimulatorCBED.LastRunFailure is { } cbedFailure) // 261118Cl 追加 (codex2 第 11 回): 表示するのは前の計算の円盤 // 261118Cl 変更前 (第 12 回: 上へ)
            //     layerFailures.Add($"CBED: the last calculation failed and the disks shown are from the previous calculation ({cbedFailure})");
            FormDiffractionSimulatorCBED.PlaceDisks(); // 270102Cl 追加: カメラ長・電圧・検出器の傾きを変えた後も、ガイド円・菊池線と同じ位置に描く
            //foreach (var disk in FormDiffractionSimulatorCBED.Disks.Where(d => d.Bitmap != null)) // 270102Cl 変更前
            foreach (var disk in FormDiffractionSimulatorCBED.Disks.Where(d => d.Bitmap != null && Math.Abs(d.Center.X) + Math.Abs(d.Center.Y) < 1E6)) // 270102Cl 変更: 検出器の傾きが 90° に近いと、投影できない円盤がある
            {
                //260717Cl 変更: 外側の start/end を上書きしていたためローカル変数化 (後続の検出器枠線での再計算も不要に)
                PointD diskStart = disk.Center - disk.Size / 2, diskEnd = disk.Center + disk.Size / 2;
                var dest = new PointF[] { diskStart.ToPointF(), new((float)diskEnd.X, (float)diskStart.Y), new((float)diskStart.X, (float)diskEnd.Y) };//左上、右上、左下の順番
                g.DrawImage(disk.Bitmap, dest, new RectangleF(0, 0, disk.PixelSize.Width, disk.PixelSize.Width), GraphicsUnit.Pixel);
            }
        }

        g.SmoothingMode = SmoothingMode.HighQuality;
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;

        if (toolStripButtonScale.Checked && (bool)timerBlinkScale?.Tag)
            DrawScale(g);

        if (toolStripButtonKikuchiLines.Checked && (bool)timerBlinkKikuchiLine?.Tag)
        {
            DrawKikuchiLine(g);
            if (KikuchiDynamicalLayerFailure() is { } kikuchiFailure) layerFailures.Add(kikuchiFailure); // 261118Cl 追加 (codex2 第 11 回)
        }

        if (toolStripButtonDebyeRing.Checked && (bool)timerBlinkDebyeRing?.Tag)
            DrawDebyeRing(g);

        if (toolStripButtonDiffractionSpots.Checked && (bool)timerBlinkSpot?.Tag)
        {
            DrawDiffractionSpots(g, drawLabel);
            if (LastDynamicalFailure is { } spotFailure) layerFailures.Add(spotFailure.Trim()); // 261118Cl 追加 (codex2 第 11 回): 今回描いた斑点の失敗だけ数える
        }

        //検出器の枠線
        if (fdsg.ShowDetectorArea)
        {
            //260717Cl: start/end はメソッド冒頭の計算値がそのまま有効 (CBED ループの上書きをローカル化したため再計算を削除)
            using var pen = new Pen(Brushes.LightGreen, (float)Resolution); // (260611Ch)
            g.DrawRectangle(pen, (float)Math.Min(start.X, end.X), (float)Math.Min(start.Y, end.Y), (float)Math.Abs(start.X - end.X), (float)Math.Abs(start.Y - end.Y));
        }

        //マウスの選択範囲描画
        if (MouseRangingMode)
        {
            //var pen = new Pen(Brushes.Gray, (float)Resolution) { DashStyle = DashStyle.Dash }; // (260611Ch) 旧: Pen が未解放
            using var pen = new Pen(Brushes.Gray, (float)Resolution) { DashStyle = DashStyle.Dash }; // (260611Ch)
            var rangeStart = convertScreenToDetector(MouseRangeStart).ToPointF();
            var rangeEnd = convertScreenToDetector(MouseRangeEnd).ToPointF();
            g.DrawRectangle(pen, Math.Min(rangeStart.X, rangeEnd.X), Math.Min(rangeStart.Y, rangeEnd.Y), Math.Abs(rangeStart.X - rangeEnd.X), Math.Abs(rangeStart.Y - rangeEnd.Y));
        }

        //対物絞りの範囲を示す円
        //if (formMain.toolStripButtonImageSimulator.Checked && formMain.FormImageSimulator.ImageMode == FormImageSimulator.ImageModes.HRTEM // 270102Cl 変更前
        //    && !double.IsInfinity(formMain.FormImageSimulator.HRTEM_ObjAperRadius))
        if (DrawsObjectiveAperture) // 270102Cl 変更
        {
            var aperR = CameraLength2 * Math.Tan(formMain.FormImageSimulator.HRTEM_ObjAperRadius);
            var aperX = CameraLength2 * Math.Tan(formMain.FormImageSimulator.HRTEM_ObjAperX);
            var aperY = CameraLength2 * Math.Tan(formMain.FormImageSimulator.HRTEM_ObjAperY);

            //var pen = new Pen(Brushes.LightGreen, (float)Resolution); // (260611Ch) 旧: Pen が未解放
            using var pen = new Pen(Brushes.LightGreen, (float)Resolution); // (260611Ch)
            g.DrawEllipse(pen, (float)(aperX - aperR), (float)(-aperY - aperR), (float)(aperR * 2), (float)(aperR * 2));
        }

        graphicsBox.Refresh();
        LastDrawStatus = new(true, null, layerFailures.Count == 0 ? null : string.Join("; ", layerFailures)); // 261118Cl 追加 (codex2 第 11 回)

        toolStripStatusLabelTimeForDrawing.Text = $"Time for drawing objects: {StatusBarHelper.FormatElapsed(sw.Elapsed)}.  ";// 260520Cl 時間表記を統一
        if (betheStatusText is { } betheStatus) // 261230Cl 追加: DrawDiffractionSpots が控えた動力学の計算の文を、g を使い終えたここで書く
        {
            betheStatusText = null;
            toolStripStatusLabelTimeForBethe.Text = betheStatus;
        }

        //if (FormDiffractionBeamTable.Visible) // 270102Cl 変更前: 斑点の点滅で消えている間に方位を変えると、載せる反射の選び (Flag2) が前の方位のまま、表が新しい条件のものになっていた
        if (FormDiffractionBeamTable.Visible && (bool)timerBlinkSpot.Tag) // 270102Cl 変更
        {
            // if (radioButtonIntensityDynamical.Checked) // 261118Cl 変更前 (2 行)
            //     FormDiffractionBeamTable.SetTable(Energy, formMain.Crystal.Bethe.Beams);
            // if (FormDiffractionSimulatorCBED.Visible && FormDiffractionSimulatorCBED.CompletedBeams != null) // 261118Cl 変更 (codex2 第 6 回): 収束ビームの画面では表示中の CBED の結果の反射 // 261118Cl 変更前 (第 14 回)
            //     FormDiffractionBeamTable.SetTable(Energy, FormDiffractionSimulatorCBED.CompletedBeams);
            if (FormDiffractionSimulatorCBED.Visible) // 261118Cl 変更 (codex2 第 17 回): 完了の歴に依らず CBED の判定 (初回の失敗・未実行で平行ビームの表へ進まない)。旧: && FormDiffractionSimulatorCBED.CompletedBeams != null (第 14 回: 今の条件の CBED の結果だけ) (違えば空と理由。旧は前の反射に今の電圧を付けた)
                FormDiffractionBeamTable.SetTable(Energy, FormDiffractionSimulatorCBED.CurrentTableBeams.Beams, FormDiffractionSimulatorCBED.CurrentTableBeams.Reason); // 261118Cl 変更 (codex2 第 16 回): 最後の要求の成功も見る
                // FormDiffractionBeamTable.SetTable(Energy, FormDiffractionSimulatorCBED.CompletedMatchesCurrent ? FormDiffractionSimulatorCBED.CompletedBeams : [], // 261118Cl 変更前 (第 16 回、2 行)
                    // FormDiffractionSimulatorCBED.CompletedMatchesCurrent ? null : "The CBED disks shown were computed for other conditions (run the CBED calculation again).");
            // else if (radioButtonIntensityDynamical.Checked) // 261118Cl 変更前 (codex2 第 10 回: 失敗した後も前の結果の Beams を今回のものとして出していた)
            //     FormDiffractionBeamTable.SetTable(Energy, formMain.Crystal.Bethe.Beams);
            // else if (radioButtonIntensityDynamical.Checked) // 261118Cl 変更: 主の結晶が直前の描画で失敗したら空の表と失敗の文 // 261118Cl 変更前 (第 11 回)
            //     FormDiffractionBeamTable.SetTable(Energy, MainCrystalDynamicalFailure == null ? formMain.Crystal.Bethe.Beams : [], MainCrystalDynamicalFailure);
            // else if (radioButtonIntensityDynamical.Checked) // 261118Cl 変更 (codex2 第 11 回): 斑点を計算したときの主の結晶の反射の写し (共有の Bethe.Beams は像の画面などが書き換える) // 261118Cl 変更前 (第 12 回)
            //     FormDiffractionBeamTable.SetTable(Energy, MainCrystalDynamicalFailure == null ? MainCrystalDynamicalBeams ?? formMain.Crystal.Bethe.Beams : [], MainCrystalDynamicalFailure);
            else if (radioButtonIntensityDynamical.Checked) // 261118Cl 変更 (codex2 第 12 回): 今の条件で計算した反射だけ (未計算・失敗は空と理由)。261118Cl (第 14 回) 失敗も今の条件のものだけ
                FormDiffractionBeamTable.SetTable(Energy, CurrentMainCrystalDynamicalBeams ?? [], CurrentMainCrystalDynamicalFailure ?? (CurrentMainCrystalDynamicalBeams == null ? "The dynamical spots have not been computed for the current conditions (show the diffraction spots)." : null));
            else if (!toolStripButtonDiffractionSpots.Checked) // 270102Cl 追加: 斑点を描かないと、載せる反射の選び (Flag2) が前の方位のまま
                FormDiffractionBeamTable.SetTable(Energy, [], "The diffraction spots have not been computed for the current conditions (show the diffraction spots).");
            else
                FormDiffractionBeamTable.SetTable(Energy, formMain.Crystal);
        }

        Draw3D();
        return true;
    }

    /// <summary>与えられた点集合 list の中から、もっとも指定した方向に近い点を返す. deg 0 : 右, deg 90: 下, deg 180: 左, deg -90:上 (261230Cl 訂正)</summary>
    private static PointD getLabelPosition(IEnumerable<PointD> list, PointD origin, double deg)
    {
        var residual = double.PositiveInfinity;
        var result = new PointD(float.NaN, float.NaN);
        foreach (var p in list)
        {
            var dev = Math.Abs((deg / 180) * Math.PI - Math.Atan2(p.Y - origin.Y, p.X - origin.X));
            if (residual > dev)
            {
                residual = dev;
                result = p;
            }
        }
        return result;
    }
    #endregion

    #region DrawDiffractionSpots

    /// <summary>261118Cl 追加 (codex2 第 10 回): 直前の <see cref="DrawDiffractionSpots"/> で動力学の計算が数値の失敗をした結晶の文 (どの結晶も失敗しなければ null)。
    /// 失敗した結晶の斑点は描かれない。マクロの保存はこれを見て失敗を呼び出し元へ返す</summary>
    public string LastDynamicalFailure { get; private set; }
    /// <summary>261118Cl 追加 (codex2 第 10 回): 直前の描画で主の結晶 (formMain.Crystal) が失敗したときの文 (null = 成功か動力学でない)。
    /// 失敗の後の Crystal.Bethe.Beams は前に成功した計算の結果なので、反射の表とマクロの SpotInfo は今回のものとして使わない</summary>
    public string MainCrystalDynamicalFailure { get; private set; }
    /// <summary>261118Cl 追加 (codex2 第 11 回): 直前に斑点を計算したときの主の結晶の動力学の反射の写し (失敗・動力学でないときは null)。
    /// 共有の Crystal.Bethe.Beams は像の画面 (HRTEM) などが同じ所有元で計算し直すと書き換わるので、反射の表とマクロの SpotInfo はこれを使う</summary>
    public BetheMethod.Beam[] MainCrystalDynamicalBeams { get; private set; }
    /// <summary>261118Cl 追加 (codex2 第 12 回): <see cref="MainCrystalDynamicalBeams"/> を計算した条件 (結晶・エネルギー・厚さ・方位・PED の条件・N)</summary>
    // private (Crystal Crystal, double Energy, ...)? mainCrystalDynamicalConditions; // 261118Cl 変更前 (codex2 第 13 回: Crystal の == は温度因子を比べない値の比較で、計算の設定も入っていなかった)
    // private string mainCrystalDynamicalConditions; // 261118Cl 変更前 (codex2 第 14 回)
    private (Crystal Crystal, string Key)? mainCrystalDynamicalConditions;
    /// <summary>261118Cl 追加 (codex2 第 12 回): 今の条件で計算した主の結晶の動力学の反射 (今の条件で計算していなければ null。失敗は <see cref="CurrentMainCrystalDynamicalFailure"/>)</summary>
    public BetheMethod.Beam[] CurrentMainCrystalDynamicalBeams =>
        MainCrystalDynamicalBeams != null && MatchesCurrentDynamicalConditions() ? MainCrystalDynamicalBeams : null;
    /// <summary>261118Cl 追加 (codex2 第 14 回): 今の条件で計算して失敗したときの文 (別の条件の失敗は返さない。旧は条件 A の失敗を条件 B の未計算として報告しえた)</summary>
    public string CurrentMainCrystalDynamicalFailure => MainCrystalDynamicalFailure != null && MatchesCurrentDynamicalConditions() ? MainCrystalDynamicalFailure : null;
    private bool MatchesCurrentDynamicalConditions() =>
        mainCrystalDynamicalConditions is { } done && CurrentDynamicalConditions() is { } now && ReferenceEquals(done.Crystal, now.Crystal) && done.Key == now.Key;
    /// <summary>261118Cl 変更 (codex2 第 13 回): 条件の鍵。結晶は参照で比べ (同じインスタンスの編集は描き直しで計算し直される)、表面・模型・候補の打ち切り方も入れる。
    /// 261118Cl 変更 (codex2 第 14 回): 結晶は RuntimeHelpers.GetHashCode (衝突しうる) でなく参照そのものと組にし、数は文化に依らない書き方、候補の倍率・境界の規則も</summary>
    private (Crystal Crystal, string Key)? CurrentDynamicalConditions()
    {
        if (formMain.Crystal is not { } c) return null;
        var inv = System.Globalization.CultureInfo.InvariantCulture;
        return (c, string.Join("|", Energy.ToString("R", inv), numericBoxThickness.Value.ToString("R", inv),
            // c.RotationMatrix.Tuple.ToString(), radioButtonBeamPrecessionElectron.Checked, numericBoxPED_Semiangle.Value.ToString("R", inv), numericBoxPED_Step.ValueInteger, // 261231Cl 変更前
            c.RotationMatrix.Tuple.ToString(), radioButtonBeamPrecessionElectron.Checked, numericBoxPED_Semiangle.Value.ToString("R", inv), PrecessionStepsUsed, // 261231Cl 変更: 実際に使った方位の数
            FormDiffractionSimulatorCBED.Visible ? FormDiffractionSimulatorCBED.MaxNumOfBloch : numericBoxNumOfBlochWave.ValueInteger,
            // c.Bethe.Surface.Tuple.ToString(), BetheMethod.ElasticIonModel, BetheMethod.AbsorptionElasticModel, BetheMethod.BeamCandidateCut, BetheMethod.BeamCandidateMultiplier, BetheMethod.BeamBoundaryTieMode)); // 261128Cl 変更前
            c.Bethe.Surface.Tuple.ToString(), BetheMethod.ElasticIonModel, BetheMethod.AbsorptionElasticModel, BetheMethod.BeamCandidateCut, BetheMethod.BeamCandidateMultiplier, BetheMethod.BeamBoundaryTieMode,
            // BetheMethod.ElasticFactorTable)); // 261128Cl 追加: 弾性の散乱因子の表も計算結果の鍵に // 261201Cl 変更前
            BetheMethod.ElasticFactorTable, // 261128Cl 追加: 弾性の散乱因子の表も計算結果の鍵に
            BetheMethod.AnisotropicAbsorption, c.StructureVersion)); // 261201Cl 追加 (B1): 異方性の原子の吸収の形と、結晶の構造の版 (その場の編集の後、描き直す前の反射を今の結果として返さない)
    }

    /// <summary>261230Cl 追加: 動力学の計算について状態の欄に出す文 (null = 変えない)。描画の途中で状態の欄を書き換えると、レイアウトが済んでいない画面では
    /// graphicsBox の大きさが変わって描画中の Graphics が破棄されうる (v.4.952 の起動時の異常終了と同じ形) ので、Draw が描き終えてから書く</summary>
    private string betheStatusText;

    /// <summary>回折スポットおよび指数ラベルの描画</summary>
    /// <param name="graphics">描画対象のグラフィックオブジェクト</param>
    /// <param name="drawLabel">ラベルを描画するかどうか</param>
    /// <param name="outputOnlySpotInformation">このフラグがTrueの場合は、画面描画は行わずにspotの情報だけを返す</param>
    public (double X, double Y, double Intensity, double Sigma)[] DrawDiffractionSpots(Graphics graphics, bool drawLabel = true, bool outputOnlySpotInformation = false)
    {
        if (radioButtonPointSpread.Checked && graphics != null)
            graphics.SmoothingMode = SmoothingMode.None;

        var spotInformation = new List<(double X, double Y, double Intensity, double Sigma)>();

        var alphaCoeff = (double)trackBarSpotOpacity.Value / trackBarSpotOpacity.Maximum;

        bool logScale = checkBoxLogScale.Checked;

        var radiusCBED = Math.Tan(FormDiffractionSimulatorCBED.AlphaMax) * CameraLength2;

        #region ガウス関数で描画するローカル関数
        //int bgR = colorControlBackGround.Color.R, bgG = colorControlBackGround.Color.G, bgB = colorControlBackGround.Color.B;
        int gradation = 32;
        var colorScaleIndex = comboBoxScaleColorScale.SelectedIndex; // 261111Cl 追加: 描画の冒頭で 1 回だけ読む (SelectedIndex は CB_GETCURSEL の SendMessage。スポット×階調 32 回読んでいた)
        //var reuseBrush = new SolidBrush(Color.Black); //260403Cl GDIオブジェクト再利用 // (260611Ch) 旧: メソッド終了時に未解放
        using var reuseBrush = new SolidBrush(Color.Black); //260403Cl GDIオブジェクト再利用 // (260611Ch)
        using var reusePath = new GraphicsPath(); //260403Cl GDIオブジェクト再利用 // (260611Ch)
        double fillCircleSpread(Color c, PointD pt, double intensity, double sigma)
        {
            //計算する二次元ガウス関数は、 f(x,y) = intensity/ (2 pi sigma^2) *  e^{- (x^2+y^2) /2/sigma^2)
            //intensityはスポットの積分強度、sigmaは標準偏差 (261230Cl 訂正)

            double sigma2 = sigma * sigma, coeff1 = 1 / (2 * Math.PI * sigma2);

            var maxI = intensity * coeff1;
            if (maxI <= 1.0 / gradation) return 0;//もし、最大強度が1/gradiationより小さかったら、何もせずに戻る

            double minRadius = 0;

            if (maxI > 1)//もし中心付近が飽和する場合(強度が1以上)は、強度が　1/gradiation ～ 1 の半径範囲をgradationで分割
                minRadius = sigma * Math.Sqrt(-2 * Math.Log(2 * Math.PI * sigma2 / intensity));

            var maxRadius = sigma * Math.Sqrt(-2 * Math.Log(1 / coeff1 / intensity * (1.0 / gradation))) * 1.5;//強度が　1/gradation　になる半径の 1.5 倍 (261230Cl 訂正)

            //minRからmaxRまで、円を描画
            for (int j = 0; j < gradation; j++)
            {
                double ratio1 = (double)(j + 1) / gradation, ratio2 = (double)(j + 2) / gradation;
                double radius1 = ratio1 * minRadius + (1 - ratio1) * maxRadius, radius2 = ratio2 * minRadius + (1 - ratio2) * maxRadius;

                var intensity2 = intensity * coeff1 * Math.Exp(-(radius1 * radius1) / 2 / sigma2);

                var alpha = (int)(255 * intensity2 * alphaCoeff);
                //if (comboBoxScaleColorScale.SelectedIndex != 0) // 261111Cl 変更前 (下の switch の対象も)
                if (colorScaleIndex != 0) // 261111Cl 変更
                {
                    var index = Math.Min((int)(intensity2 * 65535), 65535);
                    //c = comboBoxScaleColorScale.SelectedIndex switch // 261111Cl 変更前
                    c = colorScaleIndex switch // 261111Cl 変更
                    {
                        1 => Color.FromArgb(PseudoBitmap.ColorScaleColdWarmLiner[index].R, PseudoBitmap.ColorScaleColdWarmLiner[index].G, PseudoBitmap.ColorScaleColdWarmLiner[index].B),
                        2 => Color.FromArgb(PseudoBitmap.ColorScaleSpectrumLiner[index].R, PseudoBitmap.ColorScaleSpectrumLiner[index].G, PseudoBitmap.ColorScaleSpectrumLiner[index].B),
                        _ => Color.FromArgb(PseudoBitmap.ColorScaleFireLiner[index].R, PseudoBitmap.ColorScaleFireLiner[index].G, PseudoBitmap.ColorScaleFireLiner[index].B),
                    };
                    alpha = 255;
                }

                //var brush = new SolidBrush(Color.FromArgb(alpha, c)); //260403Cl Brush/Path再利用に変更
                reuseBrush.Color = Color.FromArgb(alpha, c);
                if (j < gradation - 1 && radius2 > 0)
                {
                    reusePath.Reset(); //260403Cl 再利用
                    reusePath.AddArc((float)(pt.X - radius1), (float)(pt.Y - radius1), (float)(radius1 * 2), (float)(radius1 * 2), 0, 360);
                    reusePath.AddArc((float)(pt.X - radius2), (float)(pt.Y - radius2), (float)(radius2 * 2), (float)(radius2 * 2), 0, -360);
                    graphics.FillPath(reuseBrush, reusePath);
                }
                else
                {
                    graphics.FillEllipse(reuseBrush, (float)(pt.X - radius1), (float)(pt.Y - radius1), (float)(2 * radius1), (float)(2 * radius1));
                    return maxRadius;
                }
            }
            return maxRadius;
        }
        #endregion

        #region 3次元ガウス関数のメモ書き

        /*  次の関数
        I/ { s^3 * (2 pi)^(3/2)} * exp{ -(x^2+y^2+z^2) /(2 s^2) }
        は、積分値が I で、σがsの3次元ガウス関数である。

        z=Z の平面で切り取った断面は、
         I/ { s^3 * (2 pi)^(3/2)} * exp{ -Z^2 /(2 s^2)} * exp{ -(x^2+y^2) /(2 s^2) }
        という形になる。
        これは、二次元積分値が I/{ s * (2pi)^(1/2)} * exp{ -Z^2 /(2 s^2)} で σがsの二次元ガウス関数と等しい  */

        #endregion 3次元ガウス関数のメモ書き

        var spotRadiusOnDetector = CameraLength2 * Math.Tan(2 * Math.Asin(WaveLength * ExcitationError / 2));
        var spotRadiusOnDetectorF = (float)spotRadiusOnDetector;
        var error2 = ExcitationError * ExcitationError;
        var sqrtTwoPI = Math.Sqrt(2 * Math.PI);
        var linearCoeff = Math.Pow(trackBarIntensityForPointSpread.Value / 400.0, 6) * 100;
        var logCoeff = 16.0 * trackBarIntensityForPointSpread.Value / trackBarIntensityForPointSpread.Maximum;

        //if (Source == WaveSource.Xray) // 261105Cl 変更前 (監査 C14): 中性子も X 線と同じ 0.1 nm 程度の波長でスポットの σ が大きいのに補正が無く、ガウス表示でほとんど描かれなかった
        if (Source != WaveSource.Electron) // 261105Cl
        {
            linearCoeff *= 1000;
            logCoeff *= 1000000;
        }

        var bethe = radioButtonIntensityDynamical.Checked;
        var sw = new Stopwatch();
        string betheFailure = null; // 261118Cl 追加 (codex2 第 9 回): 動力学の計算の数値の失敗 (後の結晶の成功の時間で上書きしない)
        string mainCrystalFailure = null; // 261118Cl 追加 (codex2 第 10 回): 主の結晶 (formMain.Crystal、反射の表とマクロの SpotInfo の対象) の失敗
        BetheMethod.Beam[] mainCrystalBeams = null; // 261118Cl 追加 (codex2 第 11 回): 主の結晶の反射の写し
        dynamicalSpots.Clear(); // 270102Cl 追加
        var startConditions = bethe && formMain.Crystal != null ? CurrentDynamicalConditions() : null; // 261201Cl 追加 (B1、codex2 第 31 回): 反射の条件は計算を始める前に控える (計算の間に設定・構造が変わったら、その反射を新しい条件の結果として返さない)
        foreach (var crystal in formMain.Crystals)
        {
            List<Vector3D> gVector;

            //BackLaueの場合
            if (radioButtonBeamBackLaue.Checked)
            {
                #region BackLaue
                var (_, max2Thta) = get2ThetaRange();
                double minCosTheta = Math.Cos(max2Thta / 2), minCosTheta2 = minCosTheta * minCosTheta;

                var maxEwaldR = 1 / UniversalConstants.Convert.EnergyToXrayWaveLength(50_000);
                gVector = crystal.VectorOfG_P
                    .Where(g => g.Flag1)//Flag1がtrueのものだけを取り出し、
                    .Select(g => new Vector3D(crystal.RotationMatrix * g) { Index = g.Index, Flag1 = true, RelativeIntensity = g.RelativeIntensity, Text = g.Text })//回転させて新しいリストを作る
                    .Where(g => g.Length2 - 2 * g.Z * maxEwaldR < 0 && g.Z2 / g.Length2 > minCosTheta2).ToList();//限界エワルド球に入り、後方散乱して検出器に入る可能性のある逆格子だけを選別
                // 261105Cl 変更 (監査 C17): 結晶ごとのループの中で return していたので、複数の結晶を選んでも 1 つ目しか描かれなかった。次の結晶へ進む
                //if (gVector.Count == 0) return null; // 261105Cl 変更前
                if (gVector.Count == 0) continue; // 261105Cl
                //260403Cl indexから位置へのDictionaryを構築 (IndexOfの線形検索→O(1)ルックアップ)
                //var indexList = gVector.Select(g => g.Index).ToList();
                var indexDict = new Dictionary<(int h, int k, int l), int>();
                for (int i = 0; i < gVector.Count; i++)
                    indexDict.TryAdd(gVector[i].Index, i);
                //原点を通る直線状にある逆格子ベクトルをまとめる
                #region 261111Cl 変更前
                //Parallel.ForEach(gVector, g =>
                //{
                //    var n = Algebra.Irreducible(g.Index);
                //    if (n != 1)
                //    {
                //        int h = g.Index.h / n, k = g.Index.k / n, l = g.Index.l / n;//既約なh,k,lを計算
                //        for (int m = 1; m < n; m++)//既約なh,k,lが存在するとは限らないので、h,k,lを整数倍して探索する
                //        {
                //            if (indexDict.TryGetValue((m * h, m * k, m * l), out var j)) //260403Cl Dictionary化
                //            {
                //                g.Flag1 = false;
                //                lock (lockObj)
                //                    gVector[j].RelativeIntensity += g.RelativeIntensity;
                //                break;
                //            }
                //        }
                //    }
                //    //ここでX,Yを検出器上の点に変換してしまう。
                //    var cosTwoTheta = 2 * (g.Z * g.Z / g.Length2) - 1;
                //    var scale = CameraLength2 * Math.Sqrt((1 - cosTwoTheta * cosTwoTheta) / g.X2Y2) / cosTwoTheta;
                //    g.X *= scale;
                //    g.Y *= -scale;
                //});
                #endregion
                // 261111Cl 変更: 要素ごとに lock して合算していた。並列の段では合算先 (同じ直線上で存在する最小の倍数) を配列に記録するだけにし、
                //  合算はあとで逐次に行う (合算の順が実行ごとに変わらなくなる。旧は並列の順で足していたので、和は丸め誤差の範囲で一致)。
                //  合算先は自分より小さい倍数を持たないので自分は合算されず、読む値 (合算元の強度) と書く値 (合算先の強度) は重ならない
                var mergeTo = new int[gVector.Count];
                Parallel.For(0, gVector.Count, i =>
                {
                    var g = gVector[i];
                    mergeTo[i] = -1;
                    var n = Algebra.Irreducible(g.Index);
                    if (n != 1)
                    {
                        int h = g.Index.h / n, k = g.Index.k / n, l = g.Index.l / n;//既約なh,k,lを計算
                        for (int m = 1; m < n; m++)//既約なh,k,lが存在するとは限らないので、h,k,lを整数倍して探索する
                        {
                            if (indexDict.TryGetValue((m * h, m * k, m * l), out var j)) //260403Cl Dictionary化
                            {
                                mergeTo[i] = j;
                                break;
                            }
                        }
                    }
                    //ここでX,Yを検出器上の点に変換してしまう。
                    var cosTwoTheta = 2 * (g.Z * g.Z / g.Length2) - 1;
                    var scale = CameraLength2 * Math.Sqrt((1 - cosTwoTheta * cosTwoTheta) / g.X2Y2) / cosTwoTheta;
                    g.X *= scale;
                    g.Y *= -scale;
                });
                for (int i = 0; i < gVector.Count; i++)
                    if (mergeTo[i] >= 0)
                    {
                        gVector[i].Flag1 = false;
                        gVector[mergeTo[i]].RelativeIntensity += gVector[i].RelativeIntensity;
                    }

                gVector = [.. gVector.Where(g => g.Flag1)];
                //if (gVector.Count == 0) return null; // 261105Cl 変更前 (監査 C17)
                if (gVector.Count == 0) continue; // 261105Cl
                var maxIntensity = gVector.Max(g => g.RelativeIntensity);
                //Parallel.ForEach(gVector, g => g.RelativeIntensity /= maxIntensity); // 261111Cl 変更前
                for (int i = 0; i < gVector.Count; i++) // 261111Cl 変更: 割り算だけの並列は起動のほうが重い
                    gVector[i].RelativeIntensity /= maxIntensity;

                //スポットを描画
                //var color = colorControlNoCondition.Color; // 261105Cl 変更前 (監査 C17)
                var color = formMain.Crystals.Length == 1 && !checkBoxUseCrystalColor.Checked ? colorControlNoCondition.Color : Color.FromArgb(crystal.Argb); // 261105Cl 他のモード (SetVector) と同じく、複数の結晶は結晶の色で
                foreach (var g in gVector.Where(g => g.RelativeIntensity > 0))
                {
                    var pt = new PointD(g.X, g.Y);
                    if (IsScreenArea(pt))
                    {
                        if (radioButtonPointSpread.Checked)//点広がり関数
                        {
                            //もしg.RelativeIntensity=1で、かつcoeff=1の時、sigmaの半分のところで強度が255になるように関数の形を調整
                            double sigma = spotRadiusOnDetector;
                            double intensity = !logScale ? g.RelativeIntensity / (sigma * sqrtTwoPI) * linearCoeff : (Math.Log10(g.RelativeIntensity) + logCoeff) / (sigma * sqrtTwoPI);
                            if (!double.IsNaN(intensity))
                            {
                                var radius = fillCircleSpread(color, pt, intensity, sigma);
                                if (drawLabel && trackBarStrSize.Value != 1 && intensity / (2 * Math.PI * sigma * sigma) > 0.5)
                                    DrawDiffractionSpotsLabel(graphics, g, pt, radius, 0);
                            }
                        }
                        else//円で塗りつぶすとき
                        {
                            var sectionRadius = ExcitationError * Math.Pow(g.RelativeIntensity, 1.0 / 3.0);//逆空間における逆格子点の半径 相対強度の1/3乗
                            var r = CameraLength2 * 0.07 * sectionRadius;
                            graphics.FillCircle(color, pt, r, (int)(alphaCoeff * 255));
                            if (drawLabel && trackBarStrSize.Value != 1 && sectionRadius > 0.3f * ExcitationError)
                                DrawDiffractionSpotsLabel(graphics, g, pt, r, 0);
                        }
                    }
                }

                //ダイレクトスポットの描画 → 261105Cl (監査 C17) 全結晶を描いた後 (foreach の後) へ移した
                //var origin = ConvertReciprocalToDetector(new Vector3DBase(0, 0, 0)); // 261105Cl 変更前 (以下 return null まで)
                //if (IsScreenArea(origin))
                //{
                //    //graphics.DrawCross(new Pen(colorControlOrigin.Color, (float)Resolution), origin, spotRadiusOnDetector); // (260611Ch) 旧: Pen が未解放
                //    using var originPen = new Pen(colorControlOrigin.Color, (float)Resolution); // (260611Ch)
                //    graphics.DrawCross(originPen, origin, spotRadiusOnDetector);
                //}
                //return null;
                continue; // 261105Cl
                #endregion
            }
            //ベーテ法による動力学回折の場合
            else if (bethe)
            {
                sw.Start();
                try // 261118Cl 追加 (codex2 第 9 回): 数値の失敗 (NumericFailureException) はこの結晶の動力学の斑点だけを省き、状態の欄に場所を出す (運動学への切り替えは利用者の操作で)
                { // 字下げは変えない

                var blochNum = FormDiffractionSimulatorCBED.Visible ? FormDiffractionSimulatorCBED.MaxNumOfBloch : numericBoxNumOfBlochWave.ValueInteger;

                if (radioButtonBeamPrecessionElectron.Checked)//電子プリセッションの場合
                {
                    var eigenValues = crystal.Bethe.EigenValuesPED;

                    var gPED = crystal.Bethe.GetPrecessionElectronDiffraction(blochNum, Energy, crystal.RotationMatrix, numericBoxThickness.Value,
                        //numericBoxPED_Semiangle.Value / 1000, numericBoxPED_Step.ValueInteger); // 261231Cl 変更前
                        numericBoxPED_Semiangle.Value / 1000, PrecessionStepsUsed); // 261231Cl 変更: 「自動」
                    gVector = [.. gPED.Select(g => g.ConvertToVector3D())];
                    if (ReferenceEquals(crystal, formMain.Crystal)) mainCrystalBeams = gPED; // 261118Cl 追加 (codex2 第 11 回)
                    dynamicalSpots.Add((crystal, gPED)); // 270102Cl 追加
                    if (ReferenceEquals(crystal, formMain.Crystal)) pedSolved = !pedCoarse && crystal.Bethe.EigenVectorsPED.Any(v => v != null) ? PedSolutionKey() : null; // 261231Cl 追加 (null = 粗い解に置き換わった、または大きすぎて固有解を残していない)
                    pedHolders.Add(crystal); // 270101Cl 追加

                    if (eigenValues == null || crystal.Bethe.EigenValuesPED[0] is not { } solved || eigenValues[0] != solved) // 270101Cl 変更: 固有解を残さないときは毎回解いている (旧: eigenValues[0] != crystal.Bethe.EigenValuesPED[0])
                        //toolStripStatusLabelTimeForBethe.Text = $"Time for solving dynamic effects (PED): {StatusBarHelper.FormatElapsed(sw.Elapsed)}.  {OverfilledSites.StatusText(crystal)}";// 260520Cl 時間表記を統一 // 261230Cl 変更前
                        betheStatusText = $"Time for solving dynamic effects (PED): {StatusBarHelper.FormatElapsed(sw.Elapsed)}.  {OverfilledSites.StatusText(crystal)}"; // 261230Cl 変更: 描き終えてから Draw が状態の欄へ書く
                }
                else//パラレルかCBEDの場合
                {
                    var eigenValues = crystal.Bethe.EigenValues;

                    var gBethe = crystal.Bethe.GetDifractedBeamAmpriltudes(blochNum, Energy, crystal.RotationMatrix, numericBoxThickness.Value);
                    gVector = [.. gBethe.Select(g => g.ConvertToVector3D())];
                    if (ReferenceEquals(crystal, formMain.Crystal)) mainCrystalBeams = gBethe; // 261118Cl 追加 (codex2 第 11 回)
                    dynamicalSpots.Add((crystal, gBethe)); // 270102Cl 追加

                    if (eigenValues != crystal.Bethe.EigenValues)
                        //toolStripStatusLabelTimeForBethe.Text = $"Time for solving dynamic effects: {StatusBarHelper.FormatElapsed(sw.Elapsed)}.  {OverfilledSites.StatusText(crystal)}";// 260520Cl 時間表記を統一 // 261230Cl 変更前
                        betheStatusText = $"Time for solving dynamic effects: {StatusBarHelper.FormatElapsed(sw.Elapsed)}.  {OverfilledSites.StatusText(crystal)}"; // 261230Cl 変更: 同上
                }
                }
                catch (NumericFailureException ex) // 261118Cl 追加
                {
                    betheFailure = $"Dynamical calculation failed for {crystal.Name?.Trim()}: {ex.Message}  ";
                    if (ReferenceEquals(crystal, formMain.Crystal)) mainCrystalFailure = betheFailure; // 261118Cl 追加 (codex2 第 10 回)
                    continue;
                }
                if (gVector.Count == 0) // 261118Cl 追加: 反射が無い (正当な空) ときは描かない (旧は下の Max で InvalidOperationException)
                    continue;
                var max = gVector.Max(g => double.IsInfinity(g.d) ? 0 : g.RawIntensity);
                // 261118Cl 追加 (codex2 第 10 回): 回折斑点の強度が全部 0 (000 だけ、など) のときは直進ビームを基準にする (旧は 0 で割って直進ビームの相対強度が ∞・NaN)。
                //   全部 0 なら描かない
                if (!(max > 0)) max = gVector.Max(g => g.RawIntensity);
                if (!(max > 0) || !double.IsFinite(max))
                    continue;
                //gVector = gVector.Select(g => { g.RelativeIntensity = g.RawIntensity / max; return g; }).ToList();
                //20220915以下に変更。合ってるかな。
                gVector.ForEach(g => g.RelativeIntensity = g.RawIntensity / max);

                //if (formMain.Crystals.Length == 1) // 260731Cl 変更前
                if (formMain.Crystals.Length == 1 && !checkBoxUseCrystalColor.Checked) // 260731Cl 変更: SetVector 側 (kinematical) と同条件にし、単結晶でも「結晶毎の指定色」を尊重する (GitHub issue #65)
                    foreach (var g in CollectionsMarshal.AsSpan(gVector))
                    {
                        var ext = crystal.Symmetry.CheckExtinctionRule(g.Index);
                        g.Argb = ext.Length == 0 ? colorControlNoCondition.Argb : colorControlScrewGlide.Argb;
                    }
                else
                    foreach (var g in CollectionsMarshal.AsSpan(gVector))
                        g.Argb = crystal.Argb;
            }
            else
                gVector = [.. crystal.VectorOfG];

            //もしdyamicalな計算で、SkipRenderingがtrueの時はここでおしまい
            // if (SkipRendering && bethe) // 270101Cl 変更前: 画像の保存・コピーでも斑点が抜けていた
            if (SkipRendering && bethe && drawingToScreen)
                gVector.Clear();

            if (gVector == null)
                break;

            gVector.ForEach(g => { g?.Flag2 = false; });

            foreach (var g in gVector.Where(g => g != null && g.Flag1))
            {
                var vec = bethe ? g : crystal.RotationMatrix * g;//ベーテ法で計算する際には、すでに回転後の座標になっている。

                //逆空間 <=> 実空間で、Y,Zの符号が反転していることに注意
                if (-vec.Z < (radioButtonPointSpread.Checked ? 3 * ExcitationError : ExcitationError))
                {
                    double L2 = (vec.X * vec.X) + (vec.Y * vec.Y), dev = 0.0;

                    if (radioButtonBeamPrecessionXray.Checked)//X線プリセッションの時
                        g.Tag = dev = -vec.Z;
                    else if (!bethe)//動力学電子回折ではないとき
                        g.Tag = dev = EwaldRadius - Math.Sqrt(L2 + (-vec.Z + EwaldRadius) * (-vec.Z + EwaldRadius));

                    var dev2 = dev * dev;

                    //if (SinPhi * SinTau * vec.X + CosPhi * SinTau * vec.Y + CosTau * (-vec.Z + EwaldRadius) > 0)
                    //(vec.X, -vec.Y, -vec.Z + EwaldRadius) と(SinPhi*SinTau, -CosPhi*sinTau, cosTau) の内積が0より大きい = 前方散乱)
                    {
                        var pt = ConvertReciprocalToDetector(vec);

                        if (IsScreenArea(pt))
                        {
                            //CBEDモードの時,黄色いガイドサークルを表示
                            if (FormDiffractionSimulatorCBED.Visible)
                            {
                                if (FormDiffractionSimulatorCBED.DrawGuideCircles)
                                {
                                    if (!FormDiffractionSimulatorCBED.LACBED || g.Index == (0, 0, 0))
                                        graphics.DrawCircle(Color.Yellow, pt, radiusCBED);
                                    else
                                    {
                                        //graphics.DrawCross(new Pen(Color.Yellow, (float)Resolution), pt, spotRadiusOnDetector); // (260611Ch) 旧: Pen が未解放
                                        using var guidePen = new Pen(Color.Yellow, (float)Resolution); // (260611Ch)
                                        graphics.DrawCross(guidePen, pt, spotRadiusOnDetector);
                                    }
                                }
                            }
                            //ダイナミックコンプレッションモードがONの時は、描画しないで強度と座標だけを格納する
                            else if (outputOnlySpotInformation && IsScreenArea(pt))
                            {
                                //double sigma = spotRadiusOnDetector, sigma2 = sigma * sigma; // 261230Cl 変更前 (sigma2 は使われていない)
                                double sigma = spotRadiusOnDetector; // 261230Cl 変更
                                var intensity = g.RelativeIntensity / (sigma * sqrtTwoPI) * Math.Exp(-dev2 / error2 / 2);
                                if (intensity > 1E-10)
                                    spotInformation.Add((pt.X, pt.Y, intensity, sigma));
                            }
                            //点広がり関数で描画するとき
                            else if (radioButtonPointSpread.Checked)
                            {
                                if (bethe || Math.Abs(dev) < 3 * ExcitationError)
                                {
                                    g.Flag2 = true;
                                    var rInt = g.RelativeIntensity;
                                    if (radioButtonIntensityExcitation.Checked)
                                        rInt = 1;

                                    if (checkBoxDrawSameSize.Checked && Math.Abs(dev) < 3 * ExcitationError)//全て同一サイズで描画する場合はここで dev2=0, rInt=1;
                                    {
                                        rInt = 1;
                                        dev2 = 0;
                                    }
                                    //もしg.RelativeIntensity=1で、かつcoeff=1の時、sigmaの半分のところで強度が255になるように関数の形を調整
                                    //double sigma = spotRadiusOnDetector, sigma2 = sigma * sigma, intensity; // 261230Cl 変更前 (sigma2 は使われていない)
                                    double sigma = spotRadiusOnDetector, intensity; // 261230Cl 変更
                                    if (!logScale)
                                        intensity = bethe ?
                                            rInt * linearCoeff :
                                            rInt / (sigma * sqrtTwoPI) * Math.Exp(-dev2 / error2 / 2) * linearCoeff;
                                    else
                                        intensity = bethe ?
                                            (Math.Log10(rInt) + logCoeff) :
                                            (Math.Log10(rInt) + logCoeff) / (sigma * sqrtTwoPI) * Math.Exp(-dev2 / error2 / 2);

                                    if (!double.IsNaN(intensity))
                                    {
                                        var radius = fillCircleSpread(Color.FromArgb(g.Argb), pt, intensity, sigma);
                                        if (drawLabel && trackBarStrSize.Value != 1 && intensity / (2 * Math.PI * sigma * sigma) > 0.5)
                                            DrawDiffractionSpotsLabel(graphics, g, pt, radius, (double)g.Tag);
                                    }
                                }
                            }
                            //円で塗りつぶすとき
                            else
                            {
                                //逆空間における逆格子点の半径
                                var sphereRadius = bethe ?
                                    ExcitationError * Math.Sqrt(g.RelativeIntensity) ://ベーテ法の場合は、相対強度の平方根が半径に比例
                                    ExcitationError * Math.Pow(g.RelativeIntensity, 1.0 / 3.0);//excitaion only あるいは Kinematicの場合は、半径に相対強度の1/3乗を掛ける

                                if (radioButtonIntensityExcitation.Checked)
                                    sphereRadius = ExcitationError;

                                if (bethe || Math.Abs(dev) < sphereRadius)
                                {
                                    g.Flag2 = true;

                                    if (checkBoxDrawSameSize.Checked)//全て同一サイズで描画する場合はここで dev2=0, sphereRadius = ExcitationError
                                    {
                                        dev2 = 0;
                                        sphereRadius = ExcitationError;
                                    }
                                    var sectionRadius = bethe ?
                                        sphereRadius : //ベーテ法の場合はそのまま
                                        Math.Sqrt(sphereRadius * sphereRadius - dev2);//excitaion only あるいは Kinematicの場合は、エワルド球に切られた断面上の、逆格子点の半径

                                    var r = CameraLength2 * WaveLength * sectionRadius;
                                    graphics.FillCircle(Color.FromArgb(g.Argb), pt, r, (int)(alphaCoeff * 255));
                                    if (drawLabel && trackBarStrSize.Value != 1 && r > spotRadiusOnDetector * 0.4f)
                                        DrawDiffractionSpotsLabel(graphics, g, pt, r, (double)g.Tag);
                                }
                            }
                        }
                    }
                }
            }
        }
        // 270101Cl 追加: 描かなくなった結晶の歳差の固有解 (既定の条件で約 400 MB) を手放す
        foreach (var c in pedHolders.Where(c => !formMain.Crystals.Any(x => ReferenceEquals(x, c))).ToArray())
        {
            c.Bethe.ReleasePrecessionEigen();
            pedHolders.Remove(c);
        }
        if (betheFailure != null) // 261118Cl 追加: 数値の失敗があれば状態の欄に残す
            //toolStripStatusLabelTimeForBethe.Text = betheFailure; // 261230Cl 変更前
            betheStatusText = betheFailure; // 261230Cl 変更: 描き終えてから Draw が状態の欄へ書く
        (LastDynamicalFailure, MainCrystalDynamicalFailure) = (betheFailure, mainCrystalFailure); // 261118Cl 追加 (codex2 第 10 回)
        // 261118Cl 追加 (codex2 第 11 回): 主の結晶の反射を写して残す (同じ所有元で像の画面が計算し直すと Psi が書き換わるので、参照でなく写し)
        MainCrystalDynamicalBeams = mainCrystalFailure == null && mainCrystalBeams != null
            ? [.. mainCrystalBeams.Select(b => new BetheMethod.Beam(b.Index, b.Vec, (b.Ureal, b.Uimag), (b.Q, b.P)) { Psi = b.Psi, intensity = b.intensity, Lenz = b.Lenz })]
            : null;
        // mainCrystalDynamicalConditions = bethe && formMain.Crystal != null ? CurrentDynamicalConditions() : null; // 261118Cl 追加 (codex2 第 12 回): 反射を計算した条件 // 261201Cl 変更前
        mainCrystalDynamicalConditions = startConditions; // 261201Cl 変更
        if (radioButtonBeamBackLaue.Checked) // 261105Cl 追加 (監査 C17): Back Laue のダイレクトスポット (入射ビームの穴) は全結晶を描いた後に 1 回だけ描く (旧は 1 つ目の結晶のループ内)
        {
            var origin = ConvertReciprocalToDetector(new Vector3DBase(0, 0, 0)); // 261105Cl
            if (IsScreenArea(origin)) // 261105Cl
            {
                using var originPen = new Pen(colorControlOrigin.Color, (float)Resolution); // 261105Cl
                graphics.DrawCross(originPen, origin, spotRadiusOnDetector); // 261105Cl
            }
            return null; // 261105Cl
        }
        if (outputOnlySpotInformation)
            return [.. spotInformation];

        graphics.SmoothingMode = SmoothingMode.HighQuality;

        if (FormDiffractionSimulatorCBED.Visible)//CBEDモードの時は、ここでキャンセル
            return null;

        //ダイレクトスポットの描画
        if (checkBoxShowDirectPosition.Checked)
        {
            var ptOrigin = ConvertReciprocalToDetector(new Vector3DBase(0, 0, 0));
            if (IsScreenArea(ptOrigin))
            {
                //graphics.DrawCross(new Pen(colorControlOrigin.Color, (float)Resolution), ptOrigin, spotRadiusOnDetector); // (260611Ch) 旧: Pen が未解放
                using var originPen = new Pen(colorControlOrigin.Color, (float)Resolution); // (260611Ch)
                graphics.DrawCross(originPen, ptOrigin, spotRadiusOnDetector);
                if (toolStripButtonIndexLabels.Checked && trackBarStrSize.Value != 1 && !radioButtonIntensityDynamical.Checked)
                {
                    var pt = convertDetectorToScreen(ptOrigin) + new PointD(spotRadiusOnDetectorF / 2.0, spotRadiusOnDetectorF / 2f) / Resolution;
                    graphics.DrawString("0 0 0", font, Color.FromArgb((int)(alphaCoeff * 255), colorControlOrigin.Color), pt, true);
                    //graphics.DrawString("0 0 0", font, new SolidBrush(Color.FromArgb((int)(alphaCoeff * 255), colorControlOrigin.Color)), (float)(ptOrigin.X + spotRadiusOnDetectorF / 2f), (float)(ptOrigin.Y + spotRadiusOnDetectorF / 2f));
                }
            }
        }

        //垂線の足の描画
        if (checkBoxShowFootPosition.Checked)
        {
            if (Tau != 0 && IsScreenArea(new PointD(0, 0)))
            {
                //graphics.DrawCross(new Pen(colorControlFoot.Color, (float)Resolution), 0, 0, spotRadiusOnDetector); // (260611Ch) 旧: Pen が未解放
                using var footPen = new Pen(colorControlFoot.Color, (float)Resolution); // (260611Ch)
                graphics.DrawCross(footPen, 0, 0, spotRadiusOnDetector);
                if (toolStripButtonIndexLabels.Checked && trackBarStrSize.Value != 1)
                {
                    var pt = new PointD(spotRadiusOnDetectorF / 2.0, spotRadiusOnDetectorF / 2f) / Resolution;
                    graphics.DrawString("foot", font, Color.FromArgb((int)(alphaCoeff * 255), colorControlFoot.Color), pt, true);
                    //graphics.DrawString("foot", font, new SolidBrush(Color.FromArgb((int)(alphaCoeff * 255), colorControlFoot.Color)), spotRadiusOnDetectorF / 2f, spotRadiusOnDetectorF / 2f);
                }
            }
        }
        return null;
    }
    #endregion

    #region DrawDiffractionSpotsLabel

    public void DrawDiffractionSpotsLabel(Graphics graphics, Vector3D g, PointD pt, double radius, double error)
    {
        double alphaCoeff = (double)trackBarSpotOpacity.Value / trackBarSpotOpacity.Maximum;
        var sb = new StringBuilder();
        if (toolStripButtonIndexLabels.Checked)
        {
            if (formMain.MillerBravaisActive) // (260426Ch) 1 行 wrapper をインライン化
                sb.AppendLine($"{g.Index.h} {g.Index.k} {-g.Index.h - g.Index.k} {g.Index.l}");
            else
                sb.AppendLine(g.Text);
        }
        //if (toolStripButtonDspacing.Checked) sb.AppendLine($"{g.d * 10:#.###} Å"); // 261105Cl 変更前: d だけ Å 固定 (ほかのラベルは nm)
        // 261105Cl 変更 (作者決定 C20): d の単位は主窓の格子定数の欄の Å/nm の切り替えに従う (切り替えたら Load で購読した LengthUnitChanged で描き直す)
        if (toolStripButtonDspacing.Checked) // 261105Cl
            sb.AppendLine(formMain?.crystalControl?.LengthUnit == LengthUnitEnum.NanoMeter ? $"{g.d:0.####} nm" : $"{g.d * 10:#.###} Å"); // 261105Cl
        //if (toolStripButtonDspacingInv.Checked) sb.AppendLine($"{1 / g.d:#.###} /nm"); // 261106Cl 変更前: 1/d は nm⁻¹ 固定
        // 261106Cl 変更 (作者決定 C2): 1/d と Sg も主窓の Å/nm に従う (Å なら Å⁻¹)。桁は d のラベルと同じ考え方で、値が 1/10 になる Å⁻¹ は小数を 1 桁多く
        var nanometer = formMain?.crystalControl?.LengthUnit == LengthUnitEnum.NanoMeter; // 261106Cl
        if (toolStripButtonDspacingInv.Checked) // 261106Cl
            sb.AppendLine(nanometer ? $"{1 / g.d:#.###} nm⁻¹" : $"{0.1 / g.d:0.####} Å⁻¹"); // 261106Cl
        //if (toolStripButtonDistance.Checked) sb.AppendLine($"{CameraLength2 * Math.Tan(2 * Math.Asin(WaveLength / g.d / 2)):#.###} mm"); // 261105Cl 変更前 (監査 C15)
        // 261105Cl 変更: CL·tan2θ は傾けていない平板の検出器でしか画面上の距離と合わない (検出器の傾斜・X 線プリセッション CL·λ/d・Back Laue で違う)。
        //  ツールチップのとおり「透過スポットまでの検出器上の距離」を、描いた位置 pt と透過スポットの位置 (Back Laue は入射ビームの穴 = 原点) から求める
        if (toolStripButtonDistance.Checked) // 261105Cl
        {
            var distance = (pt - ConvertReciprocalToDetector(new Vector3DBase(0, 0, 0))).Length; // 261105Cl
            if (!double.IsNaN(distance)) // 261105Cl 透過波が検出器に当たらないほど傾けたときは書かない
                sb.AppendLine($"{distance:#.###} mm"); // 261105Cl
        }
        if (toolStripButton2Theta.Checked || toolStripButtonAzimuth.Checked)//260703Cl 追加: 散乱角2θと方位角χのラベル (issue #64)。スケール(同心円/放射線)と同じ定義になるよう実空間座標から算出
        {
            var real = convertDetectorToReal(pt);
            //if (toolStripButton2Theta.Checked) sb.AppendLine($"2θ {Math.Acos(real.Z / real.Length) / Math.PI * 180:0.###}°");
            if (toolStripButton2Theta.Checked)//260703Cl X線プリセッション時はスケール同心円(get2ThetaRangeと同じ) 2θ=2·asin(r/2/CL2) の定義に合わせる
            {
                var twoTheta = radioButtonBeamPrecessionXray.Checked ? 2 * Math.Asin(Math.Sqrt(real.X2Y2) / CameraLength2 / 2) : Math.Acos(real.Z / real.Length);
                if (radioButtonBeamBackLaue.Checked) // 261105Cl 追加 (監査 C13): Back Laue の検出器は入射側にあり、軸からの角は 180° − 2θ (DrawDiffractionSpots の後方散乱の写像)
                    twoTheta = Math.PI - twoTheta; // 261105Cl
                if (!double.IsNaN(twoTheta))//260703Cl プリセッション時、r > 2·CL2 の定義域外スポット(スケール円が届かない領域)では NaN になるので省略
                    sb.AppendLine($"2θ {twoTheta / Math.PI * 180:0.###}°");
            }
            //if (toolStripButtonAzimuth.Checked && real.X * real.X + real.Y * real.Y > 1E-20)//直接スポット(000)では方位角が定義できないので省略
            if (toolStripButtonAzimuth.Checked && real.X2Y2 > 1E-20)//260703Cl 既存プロパティX2Y2を利用。直接スポット(000)では方位角が定義できないので省略
                sb.AppendLine($"χ {Math.Atan2(real.X, -real.Y) / Math.PI * 180:0.##}°");//画面上向きが0°、時計回りが正 (方位角スケール線と同じ定義)
        }
        //if (toolStripButtonExcitationError.Checked) sb.AppendLine($"{error:f3} /nm"); // 261106Cl 変更前
        if (toolStripButtonExcitationError.Checked) sb.AppendLine(nanometer ? $"{error:f3} nm⁻¹" : $"{error / 10:f4} Å⁻¹"); // 261106Cl 変更 (作者決定 C2): error は nm⁻¹

        if (toolStripButtonFg.Checked)
        {
            if (radioButtonIntensityKinematical.Checked)
                sb.AppendLine($"{g.RelativeIntensity * 100:#.#} %");
            if (radioButtonIntensityDynamical.Checked)
                sb.AppendLine($"{g.RelativeIntensity * 100:#.#} %, ({g.F.Real:0.###} + {g.F.Imaginary:0.###}i)");
        }

        var p = convertDetectorToScreen(pt) + new PointD(radius / 1.4142 / Resolution + 3, radius / 1.4142 / Resolution + 3);
        graphics.DrawString(sb.ToString(), font, Color.FromArgb((int)(alphaCoeff * 255), colorControlString.Color), p, true);

    }

    #endregion

    #region DrawKikuchiLine

    private void DrawKikuchiLine(Graphics graphics)
    {
        //260805Cl 追加: Dynamical band モード。プロファイルが揃っていればバンドを描き、
        //ラベル不要ならここで終了。未完成 (worker 計算中) は従来の幾何線で fallback する。
        //bool dynamicalDrawn = KikuchiModeSelected == KikuchiMode.DynamicalBand && DrawKikuchiDynamicalBands(graphics); //260806Cl enum 化 // 261105Cl 変更前 (監査 C9)
        // 261105Cl 変更: 動力学バンドは電子線の計算 (Energy を kV とみなす)。X 線 (keV)・中性子 (meV) では計算せず幾何の線で描く (注記は UpdateKikuchiNotice)
        bool dynamicalDrawn = KikuchiModeSelected == KikuchiMode.DynamicalBand && Source == WaveSource.Electron && DrawKikuchiDynamicalBands(graphics); // 261105Cl
        if (dynamicalDrawn && !toolStripButtonIndexLabels.Checked)
            return;

        //var penExcess = new Pen(new SolidBrush(colorControlExcessLine.Color), (float)(trackBarLineWidth.Value * Resolution / 2000f)); // (260611Ch) 旧: Pen/内部 SolidBrush が未解放
        //using var penExcess = new Pen(colorControlExcessLine.Color, ...); //260806Cl 変更前: 線色と Dynamical の excess 色が同一コントロールだった
        //260806Cl 変更 (作者指示): 幾何線/運動学線は colorControlKikuchiLine 専用 (colorControlExcessLine は Dynamical の excess 側専用)
        using var penKikuchi = new Pen(colorControlKikuchiLine.Color, (float)(trackBarLineWidth.Value * Resolution / 2000f)); // (260611Ch)
        //260807Cl /simplify: ループ不変量をここへホイスト。KikuchiModeSelected は ComboBox.SelectedIndex
        //(= ハンドル生成後は CB_GETCURSEL の window message) で、ColorControl.Color も getter が毎回色を組む。
        //菊池線 1 本ごと・再描画ごとに読んでいた
        bool kinematical = KikuchiModeSelected == KikuchiMode.Kinematical;
        Color kikuchiLineColor = colorControlKikuchiLine.Color, backGroundColor = colorControlBackGround.Color;
        //var diag = Resolution * Math.Sqrt(graphicsBox.ClientSize.Width * graphicsBox.ClientSize.Width + graphicsBox.ClientSize.Height * graphicsBox.ClientSize.Height) / 2; // 270102Cl 変更前
        int screenWidth = graphicsBox.ClientSize.Width, screenHeight = graphicsBox.ClientSize.Height; // 270102Cl 追加
        PointD[] corners = [convertScreenToDetector(0, 0), convertScreenToDetector(screenWidth, 0), convertScreenToDetector(0, screenHeight), convertScreenToDetector(screenWidth, screenHeight)]; // 270102Cl 追加
        //var font = new Font(WineCompat.Resolve("Tahoma"), (float)(trackBarStrSize.Value / 8.0 * Resolution)); //260610Cl Wine時フォント切替 // (260611Ch) 旧: 未解放
        using var font = new Font(WineCompat.Resolve("Tahoma"), (float)(trackBarStrSize.Value / 8.0 * Resolution)); //260610Cl Wine時フォント切替 // (260611Ch)
        using var brush = new SolidBrush(colorControlString.Color); // (260611Ch)
        var rotDetector = Matrix3D.Rot(new Vector3DBase(Math.Cos(Phi), -Math.Sin(Phi), 0), -Tau); // 261111Cl 追加: ループ不変 (Phi・Tau は幾何設定)。菊池線 1 本ごとに作っていた
        var ptsF = new List<PointF>(1001); // 261111Cl 追加: 描画用の点列を線どうしで使い回す
        //foreach (var g in formMain.Crystal.VectorOfG_KikuchiLine) // 261105Cl 変更前 (監査 C8)
        foreach (var g in kikuchiLines) // 261105Cl
        {
            double sinTheta = WaveLength * g.Length / 2, sin2Theta = sinTheta * sinTheta;

            Vector3DBase vec1 = formMain.Crystal.RotationMatrix * g;

            // 261230Cl 変更前 (sign は使われていない)
            ////bool excess は、excess の時に+1, そうでないときはfalse
            //int sign = Math.Abs(vec1.Z) < 1E-4 ? 0 : (vec1.Z > 0 ? 1 : -1);

            //vec2は、検出器法線がZ軸と一致するようにX軸を回転軸に回転させたベクトル
            //var (sinPhi, cosPhi)=Math.SinCos(Phi);
            //var vec2 = Matrix3D.Rot(new Vector3DBase(Math.Cos(Phi), -Math.Sin(Phi), 0), -Tau) * vec1; // 261111Cl 変更前
            var vec2 = rotDetector * vec1; // 261111Cl 変更

            //vec3は、検出器法線(Z軸)を軸としてpsiだけ回転させて、(0,y,z)の形になるようにしたベクトル
            var psi = Math.Atan2(vec2.X, vec2.Y);

            var (sinPsi, cosPsi) = Math.SinCos(psi);
            var vec3 = Matrix3D.Rot(new Vector3DBase(0, 0, 1), psi) * vec2;

            //vec3normは、vec3を規格化したベクトル
            var vec3norm = vec3.Normarize();
            double sinPhi = vec3norm.Y, sin2Phi = sinPhi * sinPhi;
            double cosPhi = vec3norm.Z;

            double P = (sin2Phi - sin2Theta) / (CameraLength2 * CameraLength2 * (1 - sin2Theta)), Psqrt = Math.Sqrt(P);
            double Q = P * (sin2Phi - sin2Theta) / sin2Theta, Qsqrt = Math.Sqrt(Q);
            double Y = CameraLength2 * sinPhi * cosPhi / (sin2Phi - sin2Theta);

            if (!double.IsNaN(Psqrt) && !double.IsNaN(Qsqrt))
            {
                // y= sinh(x) の逆関数は x = log{y+ sqrt(y*y+1)}
                //double omegaMax = Math.Log(diag * Psqrt + Math.Sqrt(diag * Psqrt * diag * Psqrt + 1)) * 2; // 270102Cl 変更前: 足 (原点) が画面の中にある前提で、中心が離れると線が途切れたり消えたりした
                // 270102Cl 変更: x は線に沿った座標。画面の四隅をその向きに射影した範囲を 1000 等分する
                double omega0 = Math.Asinh(corners.Min(c => cosPsi * c.X + sinPsi * c.Y) * Psqrt), omega1 = Math.Asinh(corners.Max(c => cosPsi * c.X + sinPsi * c.Y) * Psqrt);
                //var pts = new List<PointD>(1001);//260717Cl 容量指定 (ループ上限 = 1000 分割 + 1) // 261111Cl 変更前
                //for (double omega = -omegaMax; omega < omegaMax; omega += omegaMax / 500)
                //{
                //    double x = Math.Sinh(omega) / Psqrt, y = -Math.Cosh(omega) / Qsqrt;
                //    var pt = new PointD(cosPsi * x - sinPsi * (y - Y), sinPsi * x + cosPsi * (y - Y));
                //    if (IsScreenArea(pt))
                //        pts.Add(pt);
                //}
                // 261111Cl 変更: List<PointD>→ToArray→拡張 DrawLines 内の Select(ToPointF).ToArray の 2 回のコピーをやめ、
                //  使い回す List<PointF> に直接ためて span で描く。PointF への変換は PointD.ToPointF と同じ ((float)X, (float)Y)。
                //  ラベルの向き・位置は従来どおり double の両端点 (first/last) で求める
                ptsF.Clear();
                PointD first = default, last = default;
                //for (double omega = -omegaMax; omega < omegaMax; omega += omegaMax / 500) // 270102Cl 変更前
                for (int i = 0; i <= 1000; i++) // 270102Cl 変更
                {
                    double omega = omega0 + (omega1 - omega0) * i / 1000;
                    double x = Math.Sinh(omega) / Psqrt, y = -Math.Cosh(omega) / Qsqrt;
                    var pt = new PointD(cosPsi * x - sinPsi * (y - Y), sinPsi * x + cosPsi * (y - Y));
                    if (IsScreenArea(pt))
                    {
                        if (ptsF.Count == 0) first = pt;
                        last = pt;
                        ptsF.Add(new PointF((float)pt.X, (float)pt.Y));
                    }
                }

                //if (pts.Count > 1) // 261111Cl 変更前
                if (ptsF.Count > 1) // 261111Cl 変更
                {
                    //if (checkBoxKikuchiLine_Kinematical.Checked) //260805Cl 変更前 (モード選択に統合)
                    if (kinematical) //260806Cl enum 化 / 260807Cl ホイスト
                        penKikuchi.Color = Blend(kikuchiLineColor, backGroundColor, g.RelativeIntensity); //260806Cl 線色コントロールを分離
                    if (!dynamicalDrawn) //260805Cl 追加: バンド描画済みのときは線は引かずラベルのみ
                        //graphics.DrawLines(penKikuchi, pts.ToArray()); // 261111Cl 変更前
                        graphics.DrawLines(penKikuchi, (ReadOnlySpan<PointF>)CollectionsMarshal.AsSpan(ptsF)); // 261111Cl 変更

                    //ラベル描画
                    if (toolStripButtonIndexLabels.Checked)
                    {
                        //まず傾きをみて線のどちら側にラベルを付けるかを決める。θは -π ~ +πの範囲で調節
                        using var original = graphics.Transform;//260717Cl 追加: Transform getter が返す Matrix コピーを復元後に解放 (線ごとにリークしていた)
                        //var θ = Math.Atan2(pts[^1].Y - pts[0].Y, pts[^1].X - pts[0].X); // 261111Cl 変更前 (下の pts[0]・pts[^1] も first・last に)
                        var θ = Math.Atan2(last.Y - first.Y, last.X - first.X); // 261111Cl 変更
                        if (-Math.PI / 2 < θ && θ < Math.PI / 2)
                        {
                            graphics.TranslateTransform(first.X, first.Y); // 261111Cl
                            graphics.RotateTransform(θ);
                        }
                        else
                        {
                            graphics.TranslateTransform(last.X, last.Y); // 261111Cl
                            graphics.RotateTransform(θ + Math.PI);
                        }
                        //graphics.DrawString(g.Text, font, brush, new PointF(0, 0)); // 261105Cl 変更前 (監査 C23): 4 指数表記の設定でも 3 指数だった (スポットのラベルは 4 指数)
                        graphics.DrawString(formMain.MillerBravaisActive ? FormMain.PlaneString(g.Index.h, g.Index.k, g.Index.l, true) : g.Text, font, brush, new PointF(0, 0)); // 261105Cl
                        graphics.Transform = original;
                    }
                }
            }
        }

    }

    /// <summary>Blends the specified colors together.</summary>
    /// <param name="color">Color to blend onto the background color.</param>
    /// <param name="backColor">Color to blend the other color onto.</param>
    /// <param name="amount">How much of <paramref name="color"/> to keep,
    /// “on top of” <paramref name="backColor"/>.</param>
    /// <returns>The blended colors.</returns>
    public static Color Blend(Color color, Color backColor, double amount)
    {
        byte r = (byte)((color.R * amount) + backColor.R * (1 - amount));
        byte g = (byte)((color.G * amount) + backColor.G * (1 - amount));
        byte b = (byte)((color.B * amount) + backColor.B * (1 - amount));
        return Color.FromArgb(r, g, b);
    }

    #endregion

    #region 菊池動力学バンド (260805Cl 追加。設計正本 = ReciPro_菊池線動力学化設計.md §4-§5)

    /// <summary>260806Cl 追加 (i18n 前提の enum 化): comboBoxKikuchiMode の意味キー。
    /// Items の表示文字列は Loc で言語別なので、判定は必ずこの enum で行う (裸の int 比較禁止)</summary>
    private enum KikuchiMode { Geometric = 0, Kinematical = 1, DynamicalBand = 2 }

    /// <summary>260806Cl 追加: comboBoxKikuchiQuality の意味キー (KikuchiSampleCount が唯一の消費者)</summary>
    private enum KikuchiQuality { Fast = 0, Standard = 1, High = 2 }

    private KikuchiMode KikuchiModeSelected => (KikuchiMode)comboBoxKikuchiMode.SelectedIndex;

    private KikuchiPotentialSnapshot kikuchiSnapshot;
    private List<KikuchiBandProfile> kikuchiProfiles;
    /// <summary>261118Cl 追加 (codex2 第 11 回): 菊池の動力学のバンドの最後の計算の失敗の文 (成功で null)。失敗の後も前のプロファイルを表示する</summary>
    private string kikuchiFailure;

    /// <summary>261118Cl 追加 (codex2 第 11 回): 菊池の動力学のバンドの層が今回の条件の結果を出せていないとき、その理由 (計算中・失敗)。動力学のバンドでなければ null</summary>
    private string KikuchiDynamicalLayerFailure()
    {
        if (KikuchiModeSelected != KikuchiMode.DynamicalBand || Source != WaveSource.Electron || formMain?.Crystal is not { } crystal || kikuchiLines == null || kikuchiLines.Count == 0)
            return null;
        if (kikuchiFailure != null)
            return $"Kikuchi dynamical bands: the last calculation failed and the bands shown are from the previous calculation ({kikuchiFailure})";
        if (kikuchiProfiles == null || KikuchiCurrentKey(crystal) != kikuchiProfilesKey || kikuchiSnapshot?.Matches(crystal, Energy) != true)
            return "Kikuchi dynamical bands: the calculation for the current conditions has not finished";
        return null;
    }
    private KikuchiRequestKey kikuchiProfilesKey; //260806Cl /simplify: 5 つの鏡写しフィールド + O(N) ハッシュを合成キー 1 個へ集約
    private int kikuchiGeneration;
    private double kikuchiAutoScale;
    private bool kikuchiScaleDirty = true;
    private HashSet<(int H, int K, int L)> kikuchiPrevSelection;
    private readonly System.Windows.Forms.Timer timerKikuchiDebounce = new() { Interval = 300 };
    private KikuchiRequestKey kikuchiScheduledKey;
    /// <summary>261118Cl 追加 (codex2 第 14 回): 計算中の要求の鍵 (計算中に同じ条件で描き直しても予約し直さない。旧は予約し直して世代が進み、先の正常な結果を捨てた)</summary>
    private KikuchiRequestKey? kikuchiInFlightKey;
    private int kikuchiBandCount = -1;      //260806Cl /simplify: 注記は文字列でなく生データで保持し UpdateKikuchiNotice が組み立てる (i18n 障害の除去)
    private bool kikuchiUsedDefaultBiso;

    //private int KikuchiSampleCount => comboBoxKikuchiQuality.SelectedIndex switch { 0 => 65, 2 => 257, _ => KikuchiProfileCalculator.Options.DefaultSampleCount }; //260806Cl 変更前 (裸 int)
    private int KikuchiSampleCount => (KikuchiQuality)comboBoxKikuchiQuality.SelectedIndex switch
    { KikuchiQuality.Fast => 65, KikuchiQuality.High => 257, _ => KikuchiProfileCalculator.Options.DefaultSampleCount };

    /// <summary>スケールコンボのデコード。260807Cl 時点の消費者は描画 (Render 呼び出し) のみ
    /// — 注記ラベルからスケール名を落としたため (旧: 描画と注記で fallback が食い違っていたのを一箇所に集約した)</summary>
    private KikuchiBandRenderer.ScaleMode KikuchiScaleMode => (KikuchiBandRenderer.ScaleMode)comboBoxKikuchiScale.SelectedIndex;

    /// <summary>
    /// 260806Cl /simplify: 計算条件を 1 つの値として比較する (旧: 6 入力が freshness 判定・debounce キー・worker 取込・
    /// 交換の 4 箇所に別々に列挙されドリフトし得た)。GList は参照同一性で比較する —
    /// SetVector は候補が変わったときだけ kikuchiLines を新しい List に替えるため、O(N) の指数ハッシュなしで内容変化を検知できる。(261230Cl 訂正)
    /// </summary>
    private readonly record struct KikuchiRequestKey(
        (double E11, double E12, double E13, double E21, double E22, double E23, double E31, double E32, double E33) Rotation,
        double Thickness, int BandNum, int Samples, double KV, List<Vector3D> GList);

    private KikuchiRequestKey KikuchiCurrentKey(Crystal crystal) => new(
        //crystal.RotationMatrix.Tuple, Thickness, numericBoxKikuchiBandNumber.ValueInteger, KikuchiSampleCount, Energy, crystal.VectorOfG_KikuchiLine); // 261105Cl 変更前 (監査 C8)
        crystal.RotationMatrix.Tuple, Thickness, numericBoxKikuchiBandNumber.ValueInteger, KikuchiSampleCount, Energy, kikuchiLines); // 261220Ch SetVector は候補が変わったときだけ参照を更新する

    /// <summary>
    /// 動力学バンドを描画できたら true。プロファイル未完成のときは false (呼び出し側が幾何線 fallback)。
    /// 回転だけが変わった場合も旧プロファイルを現在の回転で再投影して描く (作者決定 2026-08-05: ドラッグ中は旧キャッシュ再投影)。
    /// 検出器座標 (x,y) ⇔ 方向 d̂ = norm(+x,−y,−L) = スポット投影 ConvertReciprocalToDetector の逆写像
    /// (260806Cl 確定。旧記載の norm(−x,+y,+L) はその −1 倍で、バンド位置は一致するが E/D 非対称だけが鏡映していた)。
    /// </summary>
    private bool DrawKikuchiDynamicalBands(Graphics graphics)
    {
        if (kikuchiLines is not { Count: > 0 }) { kikuchiBandCount = -1; UpdateKikuchiNotice(); } // 261212Cl 追加 (Q3、codex2 査読): 前の結果の帯の数と B の注記を残さない
        if (kikuchiLines == null || kikuchiLines.Count == 0) // 261118Cl 追加 (codex2 第 12 回): 候補が無いのは今回の正常な空 (前のプロファイルの帯を描かない)
            return false;
        ScheduleKikuchiComputeIfStale();
        var profiles = kikuchiProfiles;
        if (profiles == null || profiles.Count == 0 || formMain?.Crystal == null)
            return false;

        int w = graphicsBox.ClientSize.Width, h = graphicsBox.ClientSize.Height;
        if (w <= 0 || h <= 0)
            return false;

        //スクリーン画素 → 検出器座標のアフィン (flip 込みの現行投影をそのまま継承)
        var p00 = convertScreenToDetector(new Point(0, 0));
        var p10 = convertScreenToDetector(new Point(1, 0));
        var p01 = convertScreenToDetector(new Point(0, 1));

        //ĝ2 = 検出器 tilt 込みの回転済み単位法線 (DrawKikuchiLine の vec2 と同じ扱い)
        var bands = new List<KikuchiBandRenderer.BandInput>(profiles.Count);
        var tiltRot = Tau == 0 ? null : Matrix3D.Rot(new Vector3DBase(Math.Cos(Phi), -Math.Sin(Phi), 0), -Tau);
        foreach (var p in profiles)
        {
            var vec1 = formMain.Crystal.RotationMatrix * p.Family.Vec;
            var vec2 = tiltRot == null ? vec1 : tiltRot * vec1;
            bands.Add(new KikuchiBandRenderer.BandInput(p, vec2 / vec2.Length));
        }

        //スケールは「計算完了時に auto 再決定・ドラッグ中は固定」(設計 §4)。Fixed scale チェック時は常に固定
        var fixedScale = (checkBoxKikuchiFixedScale.Checked || !kikuchiScaleDirty) && kikuchiAutoScale > 0 ? kikuchiAutoScale : 0;
        var contrast = trackBarKikuchiContrast.Value / 50.0;
        //const double gamma = 2.5; //260805Cl 変更前: B=0 fallback を γ 飽和と誤診して入れた過剰補正 (実バンドでは全域飽和の二値画像になる)
        const double gamma = 1.0; //260805Cl §9-7 作者調整枠。まず素の圧縮カーブで様子を見る (弱部の持ち上げは Contrast トラックバー側で)
        //260806Cl /simplify2 (F-5): convertScreenToDetector は画素の左上角を返すが、DrawImage は PixelOffsetMode.Half で
        //画素中心を dest に置くため、そのままだと全バンド層が +0.5px ずれる。半画素シフトした原点でサンプルする
        var ddx = (X: p10.X - p00.X, Y: p10.Y - p00.Y);
        var ddy = (X: p01.X - p00.X, Y: p01.Y - p00.Y);
        var det00 = (X: p00.X + 0.5 * (ddx.X + ddy.X), Y: p00.Y + 0.5 * (ddx.Y + ddy.Y));
        //using var bmp = KikuchiBandRenderer.Render(bands, w, h, // 261111Cl 変更前 (以下 2 行)
        //    det00, ddx, ddy,
        //    CameraLength2, fixedScale, contrast, gamma, KikuchiScaleMode, colorControlExcessLine.Color, colorControlDeficientLine.Color, out var usedScale);
        // 261111Cl 変更: 画面と同じ大きさの Bitmap を毎フレーム new せず、レンダラー側で使い回す (所有はレンダラー。ここでは Dispose しない。
        //  下の DrawImage は同期で描き終わるので、次のフレームで上書きしてよい)
        var bmp = KikuchiBandRenderer.Render(bands, w, h,
            det00, ddx, ddy,
            CameraLength2, fixedScale, contrast, gamma, KikuchiScaleMode, colorControlExcessLine.Color, colorControlDeficientLine.Color, out var usedScale,
            reuseBitmap: true);
        kikuchiAutoScale = usedScale;
        kikuchiScaleDirty = false;

        //スクリーン全面の bitmap を検出器座標の平行四辺形へ貼る (OverlappedImage と同じ 3 点指定)。
        //260806Cl /simplify (効率レビュー): 写像は 1:1 ピクセルなので、Draw() が設定した HighQualityBicubic のままだと
        //1M ピクセルの無駄なリサンプルが毎フレーム走る。この blit だけ NearestNeighbor に落とす
        var pW0 = convertScreenToDetector(new Point(w, 0));
        var p0H = convertScreenToDetector(new Point(0, h));
        var dest = new PointF[] { p00.ToPointF(), pW0.ToPointF(), p0H.ToPointF() };
        var oldInterp = graphics.InterpolationMode;
        graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
        graphics.DrawImage(bmp, dest, new RectangleF(0, 0, w, h), GraphicsUnit.Pixel);
        graphics.InterpolationMode = oldInterp;
        return true;
    }

    /// <summary>計算条件 (結晶・kV・回転・厚み・本数・品質・静的候補) が最新プロファイルとずれていたら debounce 予約する。
    /// 260806Cl /simplify: キー比較を先・O(atoms) の Matches を最後にし、ドラッグ中の毎フレームでハッシュ計算しない</summary>
    private void ScheduleKikuchiComputeIfStale()
    {
        var crystal = formMain?.Crystal;
        //if (crystal?.VectorOfG_KikuchiLine == null || crystal.VectorOfG_KikuchiLine.Count == 0) // 261105Cl 変更前 (監査 C8)
        if (crystal == null || kikuchiLines == null || kikuchiLines.Count == 0) // 261105Cl
            return;
        var key = KikuchiCurrentKey(crystal);
        if (kikuchiProfiles != null && key == kikuchiProfilesKey && kikuchiSnapshot?.Matches(crystal, Energy) == true)
            return; //fresh
        if (key == kikuchiScheduledKey && timerKikuchiDebounce.Enabled)
            return; //同じ条件で予約済みなら restart しない (連続 Draw による timer 飢餓の防止)
        if (kikuchiInFlightKey == key)
            return; // 261118Cl 追加 (codex2 第 14 回): 同じ条件を計算中 (完了の通知で描き直す)
        kikuchiScheduledKey = key;
        timerKikuchiDebounce.Stop();
        timerKikuchiDebounce.Start();
    }

    // private void TimerKikuchiDebounce_Tick(object sender, EventArgs e)
    private async void TimerKikuchiDebounce_Tick(object sender, EventArgs e) // 261220Ch
    {
        timerKikuchiDebounce.Stop();
        await StartKikuchiCompute();
    }

    /// <summary>immutable なスナップショットを worker へ渡し、generation ID が一致したときだけ atomic に交換する (設計 §5)</summary>
    //private void StartKikuchiCompute() // 261111Cl 変更前のシグネチャ
    // 261111Cl 変更: async にし、計算は await Task.Run、結果の交換は await の後 (UI スレッド) で行う。
    //  呼び出しは WinForms の Timer の Tick (UI スレッド) だけなので、await の後は UI スレッドに戻る
    // private async void StartKikuchiCompute()
    private async Task StartKikuchiCompute() // 261220Ch: 検出器の範囲に合わせた再計算を保存側でも待つ
    {
        var crystal = formMain?.Crystal;
        //if (IsDisposed || crystal?.VectorOfG_KikuchiLine == null || KikuchiModeSelected != KikuchiMode.DynamicalBand) //260806Cl /simplify2 (H1): 破棄後の timer 発火を無害化。enum 化 // 261105Cl 変更前 (監査 C8)
        if (IsDisposed || crystal == null || kikuchiLines == null || KikuchiModeSelected != KikuchiMode.DynamicalBand || Source != WaveSource.Electron) // 261105Cl 電子線のみ (監査 C9。予約の後に線源を変えた場合)
            return;
        var key = KikuchiCurrentKey(crystal); //260806Cl /simplify: 取込条件は key と同一値から取る (4 箇所列挙のドリフト防止)
        var kV = key.KV;
        var thickness = key.Thickness;
        int bandNum = key.BandNum;
        var rotation = new Matrix3D(crystal.RotationMatrix); //ドラッグによる書き換えから独立させるコピー
        var gList = key.GList;
        var oldSnap = kikuchiSnapshot;
        bool snapFresh = oldSnap != null && oldSnap.Matches(crystal, kV);
        //260806Cl /simplify2 (C-8): snapshot 構築は UI スレッドで行う。ctor は live crystal を複数回走査するため、
        //worker 構築だと UI の原子編集と交錯して「カーネル・ハッシュ・サイトが食い違った」snapshot ができ得る
        //(コストは O(atoms)+getU(0) で 1ms 未満、結晶/kV 変更時のみ)
        var snap = snapFresh ? oldSnap : new KikuchiPotentialSnapshot(crystal, kV);
        var prev = snapFresh ? kikuchiPrevSelection : null; //結晶・電圧が変わったら順位ヒステリシスはリセット
        int gen = System.Threading.Interlocked.Increment(ref kikuchiGeneration);
        kikuchiInFlightKey = key; // 261118Cl 追加 (codex2 第 14 回)
        #region 261111Cl 変更前 (Task.Run の中から BeginInvoke で交換し、try と BeginInvoke が入れ子になっていた)
        //Task.Run(() =>
        //{
        //    try
        //    {
        //        //260806Cl /simplify (効率レビュー): 候補構築 (Pair + ソート) も worker へ (旧: debounce tick で UI スレッドを塞いでいた)
        //        var candidates = KikuchiBandFamily.Pair(gList)
        //            .OrderByDescending(f => f.RelativeIntensity).Take(bandNum * 3).ToList(); //静的候補 = 表示数の3倍 (設計 §4 の二段階選定)
        //        if (gen != System.Threading.Volatile.Read(ref kikuchiGeneration))
        //            return; //260806Cl /simplify2 (C-6): 追い越された計算は本体前に打ち切る
        //        var opt = new KikuchiProfileCalculator.Options { SampleCount = key.Samples };
        //        List<KikuchiBandProfile> profiles = candidates.Count == 0
        //            ? [] //260806Cl /simplify2 (C-7): 空でも「結果」として公開する (bare return だと key が更新されず毎 Draw 再計算し続ける)
        //            : KikuchiProfileCalculator.ComputeProfiles(snap, candidates, rotation, thickness, bandNum, opt, prev);
        //        BeginInvoke(() =>
        //        {
        //            if (gen != kikuchiGeneration || IsDisposed)
        //                return;
        //            kikuchiSnapshot = snap;
        //            kikuchiProfiles = profiles;
        //            kikuchiProfilesKey = key;
        //            kikuchiPrevSelection = [.. profiles.Select(p => p.Family.Index)];
        //            kikuchiScaleDirty = !checkBoxKikuchiFixedScale.Checked; //Auto 再決定は計算完了時のみ (ドラッグ中の明るさポンピング防止)
        //            //260805Cl 追加: worker の結果を注記ラベルで可視化 (バンド数 0 や B 代用の診断が GUI だけで付くように)
        //            kikuchiBandCount = profiles.Count;
        //            kikuchiUsedDefaultBiso = (snap.Kernel as KikuchiTdsEinsteinKernel)?.UsedDefaultBiso == true;
        //            UpdateKikuchiNotice();
        //            Draw();
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine("Kikuchi dynamical band computation failed: " + ex.Message);
        //        //260805Cl 追加: 例外を GUI に可視化。260806Cl /simplify2 (C-7): key も公開して毎 Draw の無限再計算を止める
        //        //(旧プロファイルは残すので、表示は直前の正常結果の再投影のまま)
        //        try
        //        {
        //            BeginInvoke(() =>
        //            {
        //                if (gen != kikuchiGeneration || IsDisposed)
        //                    return;
        //                kikuchiProfiles ??= []; //初回失敗でも freshness が成立するように (非 null が条件)
        //                kikuchiProfilesKey = key;
        //                labelKikuchiNotice.Text = Crystallography.Localization.Loc(en: "Dynamical band error: ", ja: "動力学バンド計算エラー: ") + ex.Message; //260806Cl i18n
        //            });
        //        }
        //        catch { }
        //    }
        //});
        #endregion
        List<KikuchiBandProfile> profiles;
        try
        {
            profiles = await Task.Run<List<KikuchiBandProfile>>(() =>
            {
                //260806Cl /simplify (効率レビュー): 候補構築 (Pair + ソート) も worker へ (旧: debounce tick で UI スレッドを塞いでいた)
                var candidates = KikuchiBandFamily.Pair(gList)
                    .OrderByDescending(f => f.RelativeIntensity).Take(bandNum * 3).ToList(); //静的候補 = 表示数の3倍 (設計 §4 の二段階選定)
                if (gen != System.Threading.Volatile.Read(ref kikuchiGeneration))
                    return null; //260806Cl /simplify2 (C-6): 追い越された計算は本体前に打ち切る (261111Cl: null で知らせ、交換しない)
                var opt = new KikuchiProfileCalculator.Options { SampleCount = key.Samples };
                return candidates.Count == 0
                    ? [] //260806Cl /simplify2 (C-7): 空でも「結果」として公開する (bare return だと key が更新されず毎 Draw 再計算し続ける)
                    : KikuchiProfileCalculator.ComputeProfiles(snap, candidates, rotation, thickness, bandNum, opt, prev);
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine("Kikuchi dynamical band computation failed: " + ex.Message);
            //260805Cl 追加: 例外を GUI に可視化。260806Cl /simplify2 (C-7): key も公開して毎 Draw の無限再計算を止める
            //(旧プロファイルは残すので、表示は直前の正常結果の再投影のまま)
            if (gen == kikuchiGeneration) kikuchiInFlightKey = null; // 261118Cl 追加 (codex2 第 14 回)
            if (gen != kikuchiGeneration || IsDisposed)
                return;
            kikuchiProfiles ??= []; //初回失敗でも freshness が成立するように (非 null が条件)
            kikuchiProfilesKey = key;
            kikuchiFailure = ex.Message; // 261118Cl 追加 (codex2 第 11 回)
            // labelKikuchiNotice.Text = Crystallography.Localization.Loc(en: "Dynamical band error: ", ja: "動力学バンド計算エラー: ") + ex.Message; //260806Cl i18n // 261231Cl 変更前
            labelKikuchiNotice.Text = Crystallography.Localization.Loc(en: "Dynamical band error: ", ja: "動力学バンド計算エラー: ", de: "Fehler der dynamischen Bandberechnung: ", // 261231Cl 変更: 残りの 9 言語を追加
                fr: "Erreur du calcul dynamique des bandes : ", es: "Error en el cálculo dinámico de bandas: ", pt: "Erro no cálculo dinâmico das bandas: ", it: "Errore nel calcolo dinamico delle bande: ",
                ru: "Ошибка динамического расчёта полос: ", zhHans: "动力学菊池带计算错误: ", zhHant: "動力學菊池帶計算錯誤: ", ko: "동역학 밴드 계산 오류: ") + ex.Message;
            return;
        }

        // ここからは UI スレッド (旧の成功時の BeginInvoke の中身と同じ)
        if (gen == kikuchiGeneration) kikuchiInFlightKey = null; // 261118Cl 追加 (codex2 第 14 回)
        if (profiles == null || gen != kikuchiGeneration || IsDisposed)
            return;
        kikuchiSnapshot = snap;
        kikuchiProfiles = profiles;
        kikuchiProfilesKey = key;
        kikuchiFailure = null; // 261118Cl 追加 (codex2 第 11 回)
        kikuchiPrevSelection = [.. profiles.Select(p => p.Family.Index)];
        kikuchiScaleDirty = !checkBoxKikuchiFixedScale.Checked; //Auto 再決定は計算完了時のみ (ドラッグ中の明るさポンピング防止)
        //260805Cl 追加: worker の結果を注記ラベルで可視化 (バンド数 0 や B 代用の診断が GUI だけで付くように)
        kikuchiBandCount = profiles.Count;
        // kikuchiUsedDefaultBiso = (snap.Kernel as KikuchiTdsEinsteinKernel)?.UsedDefaultBiso == true; // 261212Cl 変更前
        kikuchiUsedDefaultBiso = snap.AssumedB != ""; // 261212Cl 変更 (作者の決定 12-09 Q3): 源と伝播の両方で補う
        UpdateKikuchiNotice();
        Draw();
    }

    #endregion

    #region DrawDebyeRing
    private void DrawDebyeRing(Graphics g)
    {
        int width = graphicsBox.ClientSize.Width, height = graphicsBox.ClientSize.Height;
        if (width == 0 || height == 0)
            return;

        var cornerDetector = new[] { convertScreenToDetector(0, 0), convertScreenToDetector(width, 0), convertScreenToDetector(width, height), convertScreenToDetector(0, height) };
        if (FlipHorizontally)
        {
            (cornerDetector[0], cornerDetector[1]) = (cornerDetector[1], cornerDetector[0]);
            (cornerDetector[2], cornerDetector[3]) = (cornerDetector[3], cornerDetector[2]);
        }
        if (FlipVertically)
        {
            (cornerDetector[1], cornerDetector[2]) = (cornerDetector[2], cornerDetector[1]);
            (cornerDetector[0], cornerDetector[3]) = (cornerDetector[3], cornerDetector[0]);
        }

        var originSrc = ConvertReciprocalToDetector(new Vector3DBase(0, 0, 0));

        int bgR = colorControlBackGround.Color.R, bgG = colorControlBackGround.Color.G, bgB = colorControlBackGround.Color.B;
        int ringR = colorControlDebyeRing.Color.R, ringG = colorControlDebyeRing.Color.G, ringB = colorControlDebyeRing.Color.B;
        for (int n = 0; n < formMain.Crystal.Plane.Count; n++)
        {
            var intensity = formMain.Crystal.Plane[n].Intensity;
            if (checkBoxDebyeRingIgnoreIntensity.Checked)
                intensity = 1;

            var twoTheta = 2 * Math.Asin(WaveLength / 2 / formMain.Crystal.Plane[n].d);

            var ptsArray = Geometry.ConicSection(twoTheta, Phi, Tau, CameraLength2, cornerDetector[0], cornerDetector[2]);
            if (radioButtonBeamPrecessionXray.Checked) // 261105Cl 追加 (監査 C6): X 線プリセッションの写真は逆格子の 0 層の等倍像なので、リングの半径は CL·λ/d = 2·CL·sinθ
            {                                          //  (目盛の 2θ の同心円 DrawScale と同じ)。平板の円錐の式 CL·tan2θ では 2θ = 30° で約 11% 大きかった
                var ringRadius = 2 * CameraLength2 * Math.Sin(twoTheta / 2); // 261105Cl
                var circle = new PointD[3600]; // 261105Cl
                for (int i = 0; i < circle.Length; i++) // 261105Cl
                    circle[i] = ringRadius * new PointD(Math.Cos(i / 1800.0 * Math.PI), Math.Sin(i / 1800.0 * Math.PI)); // 261105Cl
                ptsArray = [[.. circle]]; // 261105Cl
            }

            var red = (int)(ringR * intensity + bgR * (1 - intensity));
            var green = (int)(ringG * intensity + bgG * (1 - intensity));
            var blue = (int)(ringB * intensity + bgB * (1 - intensity));
            //var pen = new Pen(new SolidBrush(Color.FromArgb(red, green, blue)), (float)(trackBarDebyeRingWidth.Value * Resolution / 2f)); // (260611Ch) 旧: Pen/内部 SolidBrush が未解放
            using var pen = new Pen(Color.FromArgb(red, green, blue), (float)(trackBarDebyeRingWidth.Value * Resolution / 2f)); // (260611Ch)

            foreach (var pts in ptsArray)
                g.DrawLines(pen, pts.ToArray());

            var labelPosition = getLabelPosition(ptsArray.SelectMany(p => p).Where(p => IsScreenArea(p, 5)), originSrc, -90);
            if (checkBoxDebyeRingLabel.Checked && !double.IsNaN(labelPosition.X))
            {

                //g.DrawString("{" + formMain.Crystal.Plane[n].strHKL.Replace(" + ", "} + {") + "}", font, colorControlString.Color, convertDetectorToScreen(labelPosition), true); // 261105Cl 変更前 (監査 C23)
                var hkl = formMain.Crystal.Plane[n].strHKL; // 261105Cl "h k l" または "h k l + h k l + …"
                if (formMain.MillerBravaisActive) // 261105Cl 4 指数表記の設定なら各面を "h k i l" に
                    hkl = string.Join(" + ", hkl.Split(" + ").Select(s => s.Split(' ', StringSplitOptions.RemoveEmptyEntries) is [var h, var k, var l] && int.TryParse(h, out var hi) && int.TryParse(k, out var ki) && int.TryParse(l, out var li)
                        ? FormMain.PlaneString(hi, ki, li, true) : s)); // 261105Cl
                g.DrawString("{" + hkl.Replace(" + ", "} + {") + "}", font, colorControlString.Color, convertDetectorToScreen(labelPosition), true); // 261105Cl
                //g.DrawString("{" + formMain.Crystal.Plane[n].strHKL.Replace(" + ", "} + {") + "}", font, new SolidBrush(colorControlString.Color), labelPosition.ToPointF());

            }
        }
    }
    #endregion

    #region DrawScale
    private void DrawScale(Graphics g)
    {
        int width = graphicsBox.ClientSize.Width, height = graphicsBox.ClientSize.Height;
        if (width == 0 || height == 0)
            return;

        var cornerDetector = new[] { convertScreenToDetector(0, 0), convertScreenToDetector(width, 0), convertScreenToDetector(width, height), convertScreenToDetector(0, height) };
        var cornerReals = new[] { convertScreenToReal(0, 0), convertScreenToReal(width, 0), convertScreenToReal(width, height), convertScreenToReal(0, height) };
        if (FlipHorizontally)
        {
            (cornerDetector[0], cornerDetector[1]) = (cornerDetector[1], cornerDetector[0]);
            (cornerDetector[2], cornerDetector[3]) = (cornerDetector[3], cornerDetector[2]);
            (cornerReals[0], cornerReals[1]) = (cornerReals[1], cornerReals[0]);
            (cornerReals[2], cornerReals[3]) = (cornerReals[3], cornerReals[2]);
        }
        if (FlipVertically)
        {
            (cornerDetector[1], cornerDetector[2]) = (cornerDetector[2], cornerDetector[1]);
            (cornerDetector[0], cornerDetector[3]) = (cornerDetector[3], cornerDetector[0]);
            (cornerReals[1], cornerReals[2]) = (cornerReals[2], cornerReals[1]);
            (cornerReals[0], cornerReals[3]) = (cornerReals[3], cornerReals[0]);
        }

        var originSrc = ConvertReciprocalToDetector(new Vector3DBase(0, 0, 0));
        var originInside = IsScreenArea(originSrc);

        //Azimuthのスケールライン ここから
        int azimuthStep = radioButtonScaleDivisionFine.Checked ? 5 : radioButtonScaleDivisionMedium.Checked ? 15 : 30;
        //var pen = new Pen(new SolidBrush(colorControlScaleAzimuth.Color), (float)(trackBarScaleLineWidth.Value * Resolution / 2f)); // (260611Ch) 旧: Pen/内部 SolidBrush が未解放
        using var pen = new Pen(colorControlScaleAzimuth.Color, (float)(trackBarScaleLineWidth.Value * Resolution / 2f)); // (260611Ch)

        var length = new[] { (cornerReals[0]- cornerReals[1]).Length, (cornerReals[1] - cornerReals[2]).Length,
                (cornerReals[2] - cornerReals[3]).Length, (cornerReals[3] - cornerReals[0]).Length };

        for (double n = 0; n < 180; n += azimuthStep)
        {
            pen.DashStyle = n % 10 == 0 ? DashStyle.Dash : DashStyle.Dot;

            var crossList = new List<(PointD pt, int index)>();
            double cos = Math.Cos(n / 180.0 * Math.PI), sin = Math.Sin(n / 180.0 * Math.PI);
            //n度傾いた平面と、画像のエッジの交点を求める
            for (int i = 0; i < 4; i++)
            {
                //  0 - 1
                //  |   |
                //  3 - 2 
                var j = i < 3 ? i + 1 : 0;
                var cross = Geometry.GetCrossPoint(cos, sin, 0, 0, cornerReals[i], cornerReals[j]);
                double length1 = (cornerReals[i] - cross).Length, length2 = (cornerReals[j] - cross).Length;
                if (length1 + length2 < length[i] * 1.001)
                    crossList.Add((length1 / length[i] * cornerDetector[j] + length2 / length[i] * cornerDetector[i], i));
                if (crossList.Count == 2)
                {
                    g.DrawLine(pen, crossList[0].pt.ToPointF(), crossList[1].pt.ToPointF());

                    if (checkBoxScaleLabel.Checked)//ラベル描画
                    {
                        if (!originInside)//ダイレクトスポットが描画範囲内に含まれていないときは 中心に近い点は削除
                            crossList.Remove((crossList[0].pt - originSrc).Length > (crossList[1].pt - originSrc).Length ?
                                crossList[1] : crossList[0]);

                        foreach (var (pt, index) in crossList)
                        {
                            //double xx = pt.X - originSrc.X, yy = pt.X - originSrc.X;
                            //var str = (xx > 1E-6) || (xx > -1E-6 && yy > 1E-6) ? n.ToString("g12") : (n - 180).ToString("g12");
                            //double xx = pt.X - originSrc.X, yy = pt.Y - originSrc.Y;//260703Cl yyがX成分を参照していたコピペミスを修正
                            //var str = (xx > 1E-6) || (xx > -1E-6 && yy < -1E-6) ? n.ToString("g12") : (n - 180).ToString("g12");//260703Cl 垂直線(n=0)の上端が-180°ではなく0°と表示されるよう条件を修正
                            var rl = convertDetectorToReal(pt);//260703Cl 旧コードはyyがX成分を参照するコピペミス。スケール線の平面 cos n·X + sin n·Y = 0 は実空間で定義されるので、端点の側の判定も実空間座標で行う (検出器チルト時に検出器座標では逆転し得る)
                            var str = (rl.X > 1E-6) || (rl.X > -1E-6 && rl.Y < -1E-6) ? n.ToString("g12") : (n - 180).ToString("g12");//260703Cl χ=n の方向は実空間で (X,Y)∝(sin n, -cos n)。n∈(0,180)ではX>0側、n=0では上端(Y<0)側が n、逆側が n-180
                            var shiftX = (!FlipHorizontally && index == 1) || (FlipHorizontally && index == 3) ? -3 * font.Size : 0;
                            var shiftY = (!FlipVertically && index == 2) || (FlipVertically && index == 0) ? -2 * font.Size : 0;


                            //var shift = new PointD(index == 1 ? -3 : 0, index == 2 ? -2 : 0) * font.Size;
                            //if (FlipHorizontally) shift.X = -shift.X;
                            //if (FlipVertically) shift.Y = -shift.Y;

                            g.DrawString(str + "°", font, colorControlScaleAzimuth.Color, convertDetectorToScreen(pt) + new PointD(shiftX, shiftY), true);
                            //g.DrawString(str + "°", font, new SolidBrush(colorControlScaleAzimuth.Color), (pt + shift).ToPointF());
                        }
                    }
                    break;
                }
            }
        }
        //Azimuthのスケールライン ここまで

        //ここから2θのスケールラインの描画

        //2θの最大/最小値
        var (min2Theta, max2Theta) = get2ThetaRange();
        max2Theta *= 180 / Math.PI;
        min2Theta *= 180 / Math.PI;

        //分割幅をきめる　ここから
        //fineのときは30分割以上、mediumは15分割以上、coarseは5分割以上になるように調節 (261230Cl 訂正)
        double dev = max2Theta - min2Theta;
        int thereshold = radioButtonScaleDivisionFine.Checked ? 30 : radioButtonScaleDivisionMedium.Checked ? 15 : 5;
        int stepInteger = 5, stepPow = 0;
        for (stepPow = (int)Math.Log10(dev) + 1; stepPow > -7; stepPow--)
        {
            if (dev / (stepInteger = 5) / Math.Pow(10, stepPow) > thereshold) break;
            if (dev / (stepInteger = 2) / Math.Pow(10, stepPow) > thereshold) break;
            if (dev / (stepInteger = 1) / Math.Pow(10, stepPow) > thereshold) break;
        }
        //分割幅をきめる　ここまで

        var stepScale = Math.Pow(10, stepPow);//260717Cl 追加: 確定した stepPow の Math.Pow を一度だけ計算 (旧: startN/endN/ループ内 twoTheta で計3+N回)
        int startN = (int)(min2Theta / stepInteger / stepScale);
        int endN = (int)(max2Theta / stepInteger / stepScale) + 1;

        //pen.Brush = new SolidBrush(colorControlScale2Theta.Color); // (260611Ch) 旧: 差し替え SolidBrush が未解放
        using var twoThetaPen = new Pen(colorControlScale2Theta.Color, (float)(trackBarScaleLineWidth.Value * Resolution / 2f)); // (260611Ch)

        if (originSrc.IsNaN)
            originSrc = ConvertReciprocalToDetector(new Vector3DBase(0, 0, 2 * EwaldRadius));

        for (double n = Math.Max(1, startN); n < endN; n++)
        {
            var twoTheta = n * stepInteger * stepScale;
            if (twoTheta == 180) break;
            var ptsArray = Geometry.ConicSection(twoTheta / 180 * Math.PI, Phi, Tau, CameraLength2, cornerDetector[0], cornerDetector[2]);
            if (radioButtonBeamPrecessionXray.Checked)//X線プリセッションの場合
            {
                //260717Cl 変更: Enumerable.Range+Select+展開を、半径を一次受けした直接 for に (3600 点の同心円)
                var ringR = 2 * CameraLength2 * Math.Sin(twoTheta / 360 * Math.PI);
                var circle = new PointD[3600];
                for (int i = 0; i < circle.Length; i++)
                    circle[i] = ringR * new PointD(Math.Cos(i / 1800.0 * Math.PI), Math.Sin(i / 1800.0 * Math.PI));
                ptsArray = [[.. circle]];
            }

            foreach (var pts in ptsArray)
                g.DrawLines(twoThetaPen, pts.ToArray()); // (260611Ch)

            //var labelPosition = getLabelPosition(ptsArray.SelectMany(p => p).Where(p => IsScreenArea(p, 20)), originSrc, -135);
            var labelPosition = getLabelPosition(ptsArray.SelectMany(p => p).Where(p => IsScreenArea(p, 20)), originSrc, -135);
            if (checkBoxScaleLabel.Checked && !double.IsNaN(labelPosition.X))
            {
                //g.DrawString($"{twoTheta:g12}°", font, colorControlScale2Theta.Color, convertDetectorToScreen(labelPosition), true); // 261105Cl 変更前 (監査 C13): Back Laue では軸からの角 (= 180° − 2θ) を 2θ として書いていた
                g.DrawString($"{(radioButtonBeamBackLaue.Checked ? 180 - twoTheta : twoTheta):g12}°", font, colorControlScale2Theta.Color, convertDetectorToScreen(labelPosition), true); // 261105Cl
                //g.DrawString(twoTheta.ToString("g12") + "°", font, new SolidBrush(colorControlScale2Theta.Color), labelPosition.ToPointF());
            }

        }
    }
    #endregion

    #region リサイズ関連イベント
    private void FormDiffractionSimulator_ResizeBegin(object sender, EventArgs e)
    {
        SuspendLayout();
    }

    private void FormElectronDiffraction_ResizeEnd(object sender, EventArgs e)
    {
        ResumeLayout();

        if (SkipEvent) return;

        if (graphicsBox.ClientSize.Width == 0 || graphicsBox.ClientSize.Height == 0) return; //最小化されたときなど
        SetVector();
        Draw();

        SkipEvent = true;
        // 260521Cl: numericBoxClientWidth/Height → sizeControl1 へ置換
        //numericBoxClientWidth.Value = graphicsBox.ClientSize.Width;
        //numericBoxClientHeight.Value = graphicsBox.ClientSize.Height;
        sizeControl1.Value = graphicsBox.ClientSize;
        SkipEvent = false;

        //lastPanelSize = graphicsBox.ClientSize; // 261230Cl 変更前

    }

    private void graphicsBox_ClientSizeChanged(object sender, EventArgs e)
    {
        SkipEvent = true;
        // 260521Cl: numericBoxClientWidth/Height → sizeControl1 へ置換
        //numericBoxClientWidth.Value = graphicsBox.ClientSize.Width;
        //numericBoxClientHeight.Value = graphicsBox.ClientSize.Height;
        sizeControl1.Value = graphicsBox.ClientSize;
        SkipEvent = false;
    }
    #endregion

    #region 一般的なイベント

    private void FormDiffractionSimulator_Paint(object sender, PaintEventArgs e) => Draw();

    //解像度が変更されたときに逆格子点を計算しなおす
    private void numericUpDownResolution_ValueChanged(object sender, EventArgs e)
    {
        //if (Visible == false || SkipEvent) return; // 261111Cl 変更前
        // 261111Cl 変更: skipDrawing 中の変更は Resolution / ResolutionInNMinv の setter からで、setter が直後に SetVector と Draw を自分で呼ぶ。
        //  ここでも SetVector を呼ぶと 1 回の変更で 2 回走っていた (Draw は SkipDrawing で既に素通り)。解像度欄を skipDrawing 中に変えるのはこの 2 つの setter だけ
        if (Visible == false || SkipEvent || skipDrawing) return;

        //SetProjection();
        SetVector();
        Draw();
    }

    /// <summary>画像サイズのnumericBoxが変更されたとき</summary>
    // 260521Cl: NumericBoxClientSize_ValueChanged → sizeControl1_ValueChanged へ改名 (numericBoxClientWidth/Height を sizeControl1 に置換)
    private void sizeControl1_ValueChanged(object sender, EventArgs e)
    {
        if (SkipEvent) return;

        //var dW = numericBoxClientWidth.ValueInteger - graphicsBox.ClientSize.Width;
        //var dH = numericBoxClientHeight.ValueInteger - graphicsBox.ClientSize.Height;
        var dW = sizeControl1.ImageWidth - graphicsBox.ClientSize.Width;
        var dH = sizeControl1.ImageHeight - graphicsBox.ClientSize.Height;
        this.Size = new Size(this.Size.Width + dW, this.Size.Height + dH);

    }

    /// <summary>カメラ長2がこのフォームから変更されたとき</summary>
    private void numericBoxCamaraLength2_ValueChanged(object sender, EventArgs e)
    {
        if (!FormDiffractionSimulatorGeometry.Visible)
            FormDiffractionSimulatorGeometry.CameraLength2 = numericBoxCameraLength2.Value;
    }

    private void buttonDetailedGeometry_Click(object sender, EventArgs e)
    {
        FormDiffractionSimulatorGeometry.Visible = true;
        FormDiffractionSimulatorGeometry.BringToFront();
    }


    private void checkBoxMousePositionDetailes_CheckedChanged(object sender, EventArgs e) => tableLayoutPanelMousePotionDetailed.Visible = checkBoxMousePositionDetailes.Checked;

    private void numericBoxKikuchiLineThreshold_ValueChanged(object sender, EventArgs e)
    {
        SetVector();
        Draw();
    }

    private void radioButtonKikuchiThresholdOfLength_CheckedChanged(object sender, EventArgs e)
    {
        if (!(sender as RadioButton).Checked) return;
        numericBoxKikuchiThresholdOfStructureFactor.ReadOnly = !radioButtonKikuchiThresholdOfStructureFactor.Checked;
        numericBoxKikuchiThresholdOfLength.ReadOnly = !radioButtonKikuchiThresholdOfLength.Checked;
        SetVector();
        Draw();
    }

    //private void checkBoxKikuchiLine_Kinematical_CheckedChanged(object sender, EventArgs e) => Draw(); //260805Cl 削除: comboBoxKikuchiMode に統合
    /// <summary>260805Cl 追加: 菊池表示モード / 強度スケール変更 (260806Cl /simplify: 同一処理の 2 ハンドラを統合)。
    /// 260807Cl: 注記からスケール名は落としたので、ここが表示するのは非整合タグと worker 結果のみ</summary>
    private void comboBoxKikuchiMode_SelectedIndexChanged(object sender, EventArgs e)
    {
        //260807Cl /simplify: パネル出し分けはモード専用の処理なので分離した。
        //本ハンドラは comboBoxKikuchiScale からも呼ばれており (Designer)、スケール変更のたびに
        //モード遷移処理まで走らせると、将来ここに状態リセット等を足したとき事故になる
        UpdateKikuchiModeVisibility();
        UpdateKikuchiNotice();
        if (ReferenceEquals(sender, comboBoxKikuchiMode) && Source == WaveSource.Electron && formMain?.Crystal?.Atoms.Any(a => DiffuseScatteringFactor.IsMissing(a.Dsf)) == true)
            SetVector(); // 261212Cl 追加 (Q3): B 未設定の席があると、候補の反射がモードで変わる (強度スケールの変更では作り直さない)
        Draw();
    }

    /// <summary>260807Cl 追加: モードで使わない側のパネルを隠す (作者指示)。
    /// Geometric/Kinematical = 線色 + 線幅 / Dynamical = バンド設定一式。
    /// コンストラクタの SelectedIndex 代入でも本ハンドラ経由で走るので起動時の初期状態もここで決まる</summary>
    private void UpdateKikuchiModeVisibility()
    {
        var dynamical = KikuchiModeSelected == KikuchiMode.DynamicalBand;
        flowLayoutPanelKikuchiKinematical.Visible = !dynamical;
        flowLayoutPanelKikuchiDynamical.Visible = dynamical;
    }

    /// <summary>260806Cl 追加: 注記ラベル = 非整合タグ + worker 結果 (バンド数・B 代用)。
    /// 表示文字列の組み立てはここに一元化 (worker は生データのみ更新)。ラベル幅 (7pt・247px) に収めるため、
    /// 他所に出ている情報 (ツールチップの説明・右上のスケールコンボ) は載せない。
    /// 旧: $"{Signed contrast}, {sc} / {DisplayNormalizedTag} ({n} bands, B=0→0.5 Å² assumed)"
    /// 旧 sc の対応: Linear→"linear (clipped)" / Log→"log scale" / Tanh→"tanh scale" (戻すときの参考)</summary>
    private void UpdateKikuchiNotice()
    {
        //260807Cl /simplify: Dynamical 以外では labelKikuchiNotice ごと隠れている
        //(UpdateKikuchiModeVisibility) ので、Text を空にする必要はない
        if (KikuchiModeSelected != KikuchiMode.DynamicalBand) //260806Cl enum 化
            return;
        if (Source != WaveSource.Electron) // 261105Cl 追加 (監査 C9): X 線・中性子では動力学バンドを計算せず線で描く (DrawKikuchiLine)
        {
            labelKikuchiNotice.Text = Crystallography.Localization.Loc(en: "Electron beam only: drawn as lines", ja: "電子線のみ: 線で表示", // 261105Cl
                de: "Nur Elektronen: als Linien", fr: "Électrons seulement : lignes", es: "Solo electrones: como líneas", pt: "Só elétrons: como linhas", // 261105Cl
                it: "Solo elettroni: come linee", ru: "Только электроны: линии", zhHans: "仅限电子束：以线显示", zhHant: "僅限電子束：以線顯示", ko: "전자선 전용: 선으로 표시"); // 261105Cl
            return; // 261105Cl
        }
        //260806Cl i18n: 組み立て部を Loc 化 (EN/JA。他言語は EN フォールバック)。
        //⚠表示するのは KikuchiProfileCalculator.DisplayNormalizedTag ("source-loss not balanced") と
        //同義の短縮形 "source-loss unbalanced"。定数そのものは幅に収まらないので参照していない
        //(実測 Segoe UI 7pt / ラベル 247px: 最長ケース "…(99 bands, B→0.5)" が収まる)。
        //B の単位 Å² はラベルから落としたぶんツールチップ側で補っている
        var bands = kikuchiBandCount < 0 ? "" :
            //$" ({kikuchiBandCount}{Crystallography.Localization.Loc(en: " bands", ja: " バンド")}{(kikuchiUsedDefaultBiso ? ", B→0.5" : "")})"; // 261212Cl 変更前
            $" ({kikuchiBandCount}{Crystallography.Localization.Loc(en: " bands", ja: " バンド")}{(kikuchiUsedDefaultBiso ? ", B→0.5 Å²" : "")})"; // 261212Cl 変更 (Q3): 源と伝播の両方に 0.5 Å² を使う
        labelKikuchiNotice.Text = Crystallography.Localization.Loc(
            en: "source-loss unbalanced", ja: "散乱源と吸収のモデルが異なる") + bands;
    }

    #endregion

    #region 逆格子ベクトル, 菊池線, デバイリングの初期化
    //逆格子ベクトルを設定する
    //public void SetVector(bool renewCrystal = false) // 270102Cl 旧シグネチャ
    /// <param name="detectorMinD">270102Cl 追加: 0 より大きければ、画面に見える範囲と表示の設定に依らず、この面間隔 (nm) 以上の反射を全部作る (動的圧縮の像)</param>
    public void SetVector(bool renewCrystal = false, double detectorMinD = 0)
    {
        if (formMain == null) return;
        if (CancelSetVector) return;

        //260606Cl X線異常分散トグルの有効状態を更新(単色X線=平行/X線歳差 のみ。Back Laue は多色で無効)。SetVector は全 beam/source 変更で呼ばれる単一ポイント。
        checkBoxAnomalousDispersion.Enabled = Source == WaveSource.Xray && !radioButtonBeamBackLaue.Checked;

        var sw = new Stopwatch();
        sw.Start();

        //int width = graphicsBox.ClientSize.Width, height = graphicsBox.ClientSize.Height; // 270102Cl 変更前: 0 だと、下の Max が例外になる
        int width = Math.Max(1, graphicsBox.ClientSize.Width), height = Math.Max(1, graphicsBox.ClientSize.Height); // 270102Cl 変更

        //最大、最小のd値を決定
        double minD, maxD;
        //180°散乱が画面内に含まれる場合
        if (IsScreenArea(ConvertReciprocalToDetector(new Vector3DBase(0, 0, 2 * EwaldRadius))))
            minD = WaveLength / 2;
        else
            minD = 1 / (new[] {
             // ValueEnumerable.Range(0,height).Select(h => convertScreenToReciprocal(0, h, false).Length ).Max(), // 261111Cl 変更前
             Enumerable.Range(0,height).Select(h => convertScreenToReciprocal(0, h, false).Length ).Max(), // 261111Cl 変更: ZLinq を外したので標準 LINQ
             // ValueEnumerable.Range(0,height).Select(h => convertScreenToReciprocal(width, h, false).Length ).Max(), // 261111Cl 変更前
             Enumerable.Range(0,height).Select(h => convertScreenToReciprocal(width, h, false).Length ).Max(), // 261111Cl 変更: ZLinq を外したので標準 LINQ
             // ValueEnumerable.Range(0,width).Select(w => convertScreenToReciprocal(w, 0, false).Length ).Max(), // 261111Cl 変更前
             Enumerable.Range(0,width).Select(w => convertScreenToReciprocal(w, 0, false).Length ).Max(), // 261111Cl 変更: ZLinq を外したので標準 LINQ
             // ValueEnumerable.Range(0,width).Select(w => convertScreenToReciprocal(w, height, false).Length ).Max(), // 261111Cl 変更前
             Enumerable.Range(0,width).Select(w => convertScreenToReciprocal(w, height, false).Length ).Max(), // 261111Cl 変更: ZLinq を外したので標準 LINQ
            }.Max());

        //ダイレクトスポットが画面内に含まれる場合
        if (IsScreenArea(ConvertReciprocalToDetector(new Vector3DBase(0, 0, 0))))
            maxD = double.PositiveInfinity;
        else
            maxD = 1 / (new[] {
             // ValueEnumerable.Range(0,height).Select(h => convertScreenToReciprocal(0, h, false).Length ).Min(), // 261111Cl 変更前
             Enumerable.Range(0,height).Select(h => convertScreenToReciprocal(0, h, false).Length ).Min(), // 261111Cl 変更: ZLinq を外したので標準 LINQ
             // ValueEnumerable.Range(0,height).Select(h => convertScreenToReciprocal(width, h, false).Length ).Min(), // 261111Cl 変更前
             Enumerable.Range(0,height).Select(h => convertScreenToReciprocal(width, h, false).Length ).Min(), // 261111Cl 変更: ZLinq を外したので標準 LINQ
             // ValueEnumerable.Range(0,width).Select(w => convertScreenToReciprocal(w, 0, false).Length ).Min(), // 261111Cl 変更前
             Enumerable.Range(0,width).Select(w => convertScreenToReciprocal(w, 0, false).Length ).Min(), // 261111Cl 変更: ZLinq を外したので標準 LINQ
             // ValueEnumerable.Range(0,width).Select(w => convertScreenToReciprocal(w, height, false).Length ).Min(), // 261111Cl 変更前
             Enumerable.Range(0,width).Select(w => convertScreenToReciprocal(w, height, false).Length ).Min(), // 261111Cl 変更: ZLinq を外したので標準 LINQ
            }.Min());
        //最大、最小のd値を決定 ここまで
        if (detectorMinD > 0) (minD, maxD) = (detectorMinD, double.PositiveInfinity); // 270102Cl 追加

        //260606Cl X線異常分散 f'/f'' を構造因子へ反映するか。上で設定した Enabled(単色X線=平行/X線歳差のみ。Back Laue 等で無効)に集約済みの条件を再利用し二重管理を避ける。
        //bool useAnomalousDispersion = checkBoxAnomalousDispersion.Checked && checkBoxAnomalousDispersion.Enabled; // 270102Cl 変更前
        bool useAnomalousDispersion = UseAnomalousDispersion; // 270102Cl 変更: 画面が無効の間 (動的圧縮の計算中など) は、子の Enabled も false になる

        //if (toolStripButtonDiffractionSpots.Checked) // 261105Cl 変更前 (監査 C12): Spots を外して菊池線だけのとき、菊池線の候補の元 (VectorOfG) が作り直されず、波長などを変えても古いまま (未作成なら何も出ない)
        //if (toolStripButtonDiffractionSpots.Checked || toolStripButtonKikuchiLines.Checked) // 261105Cl // 270102Cl 変更前
        // 270102Cl 変更: いつも作る。何も描かない設定のときに線源などを変えると、マクロの SpotInfo・動的圧縮が前の線源の強度を使っていた
        {
            if (radioButtonBeamBackLaue.Checked)//Back Laueのとき
            {
                maxD = double.PositiveInfinity;
                minD = UniversalConstants.Convert.EnergyToXrayWaveLength(50_000) / 2;//取りあえず50kV
            }

            foreach (var crystal in formMain.Crystals)
            {
                crystal.SetVectorOfG(minD, maxD, Source, xrayEnergyKeV: Energy, anomalousDispersion: useAnomalousDispersion);//260606Cl X線異常分散(f'/f'')を反映(既定ON, チェックOFF/非X線/Back Laue で無効)
                ownVectorOfG.AddOrUpdate(crystal, crystal.VectorOfG); // 261105Cl 追加 (監査 C8)

                var latticeType = crystal.Symmetry.LatticeTypeStr;

                //260403Cl 3回のWhere走査を1回のforeachに統合
                var noConditionColor = formMain.Crystals.Length == 1 && !checkBoxUseCrystalColor.Checked ? colorControlNoCondition.Color.ToArgb() : crystal.Argb;
                var latticeColor = colorControlForbiddenLattice.Color.ToArgb();
                var screwGlideColor = colorControlScrewGlide.Color.ToArgb();
                foreach (var gtemp in crystal.VectorOfG)
                {
                    if (gtemp.ExtinctionRule is null)//260605Cl 旧: gtemp.Extinction.Length == 0
                    {
                        gtemp.Flag1 = true;
                        gtemp.Argb = noConditionColor;
                    }
                    else if (gtemp.ExtinctionRule == latticeType)//260605Cl 旧: gtemp.Extinction[0] == latticeType
                    {
                        gtemp.Flag1 = !checkBoxExtinctionLattice.Checked;
                        gtemp.Argb = latticeColor;
                    }
                    else
                    {
                        gtemp.Flag1 = !checkBoxExtinctionAll.Checked;
                        gtemp.Argb = screwGlideColor;
                    }
                }
            }
        }

        if (toolStripButtonDebyeRing.Checked)
        {
            formMain.Crystal.SetPlanes(double.PositiveInfinity, minD, true, true, false, true, HorizontalAxis.d, 0.00000000, WaveLength);
            formMain.Crystal.SetPeakIntensity(Source, WaveColor.Monochrome, WaveLength, null, xrayEnergyKeV: Energy, anomalousDispersion: useAnomalousDispersion);//260606Cl Debye リングにも X線異常分散を反映
            // 261230Cl 変更前
            //for (int j = 0; j < formMain.Crystal.Plane.Count; j++)
            //    if (formMain.Crystal.Plane[j].Intensity < 1E-6)
            //        formMain.Crystal.Plane.RemoveAt(j--);
            formMain.Crystal.Plane.RemoveAll(p => p.Intensity < 1E-6); // 261230Cl 変更
        }

        if (toolStripButtonKikuchiLines.Checked)
        {
            // 261212Cl 追加 (Q3、codex2 査読): 動力学のバンドでは、候補の反射を選ぶ構造因子も、B 未設定の席を 0.5 Å² で補った写しから求める (プロファイルの計算と同じ B)。
            //   元の結晶の VectorOfG (スポットと幾何・運動学の線) は変えない
            //var lineCrystal = formMain.Crystal; // 270102Cl 変更前: 画面に見える範囲 (minD・maxD) の反射だけを候補にしていた
            // 270102Cl 変更: 候補は、画面の範囲に依らずに選ぶ。線は |g| の半分ほどの所を通るので、拡大したり中心をずらしたりすると、画面の中の線が消えていた
            var lineCrystal = new Crystal(formMain.Crystal);
            //if (KikuchiModeSelected == KikuchiMode.DynamicalBand && Source == WaveSource.Electron && lineCrystal.Atoms.Any(a => DiffuseScatteringFactor.IsMissing(a.Dsf))) // 270102Cl 変更前
            var fillB = KikuchiModeSelected == KikuchiMode.DynamicalBand && Source == WaveSource.Electron && lineCrystal.Atoms.Any(a => DiffuseScatteringFactor.IsMissing(a.Dsf));
            if (fillB) lineCrystal.FillMissingB();
            //lineCrystal.SetVectorOfG(minD, maxD, Source); // 270102Cl 変更前
            lineCrystal.SetVectorOfG(Math.Max(WaveLength / 2, radioButtonKikuchiThresholdOfLength.Checked ? 1 / numericBoxKikuchiThresholdOfLength.Value : 0), double.PositiveInfinity, Source,
                xrayEnergyKeV: Energy, anomalousDispersion: useAnomalousDispersion);
            // 261105Cl 変更 (監査 C8): formMain.Crystal.VectorOfG_KikuchiLine (EBSD と共有) でなく、この画面の kikuchiLines に入れる
            List<Vector3D> lines; // 261220Ch
            if (radioButtonKikuchiThresholdOfLength.Checked)
            {
                //formMain.Crystal.VectorOfG_KikuchiLine = // 261105Cl 変更前
                lines = // 261105Cl
                [.. lineCrystal.VectorOfG.Where(g => g.Length < numericBoxKikuchiThresholdOfLength.Value).OrderByDescending(g => g.Length)]; // 261212Cl (Q3): formMain.Crystal → lineCrystal
            }
            else
            {
                var list = lineCrystal.VectorOfG.OrderByDescending(g => g.RelativeIntensity).ToList(); // 261212Cl (Q3): formMain.Crystal → lineCrystal
                var max = Math.Min(numericBoxKikuchiThresholdOfStructureFactor.ValueInteger, lineCrystal.VectorOfG.Length); // 261212Cl (Q3)
                //while (max + 1 < lineCrystal.VectorOfG.Length) // 261212Cl (Q3) // 261231Cl 変更前: 等価な組が並びの最後まで続くとき、最後の 1 本が落ちていた
                while (max > 0 && max < lineCrystal.VectorOfG.Length) // 261231Cl 変更
                {
                    if (SymmetryStatic.CheckEquivalentPlanes(list[max - 1].Index, list[max].Index, formMain.Crystal.Symmetry))
                        max++;
                    else
                        break;
                }
                //formMain.Crystal.VectorOfG_KikuchiLine = list[0..max]; // 261105Cl 変更前
                //formMain.Crystal.VectorOfG_KikuchiLine.Reverse();
                lines = list[0..max]; // 261105Cl
                lines.Reverse(); // 261105Cl
            }
            // 261220Ch: 検出器の倍率だけが変わっても同じ候補なら計算結果を使える。Pair が読む値と順序を比較する。
            if (lines.Count != kikuchiLines.Count || !lines.Zip(kikuchiLines).All(pair =>
                pair.First.Index == pair.Second.Index && pair.First.X == pair.Second.X && pair.First.Y == pair.Second.Y
                && pair.First.Z == pair.Second.Z && pair.First.RelativeIntensity == pair.Second.RelativeIntensity))
                kikuchiLines = lines;
        }
        toolStripStatusLabelTimeForSearchingG.Text = $"Time for searching g-vectors: {StatusBarHelper.FormatElapsed(sw.Elapsed)}.  ";// 260520Cl 時間表記を統一
    }
    #endregion

    #region 座標変換関連の関数

    /// <summary>画面の中で最大と最小の2θを返す</summary>
    private (double min2Theta, double max2Theta) get2ThetaRange()
    {
        int width = graphicsBox.ClientSize.Width, height = graphicsBox.ClientSize.Height;
        if (width == 0 || height == 0)
            return (0, 0);

        var originSrc = ConvertReciprocalToDetector(new Vector3DBase(0, 0, 0));//逆空間原点の検出器座標
        var originInside = IsScreenArea(originSrc);//逆空間原点が検出器内にいるか

        var originInverseSrc = ConvertReciprocalToDetector(new Vector3DBase(0, 0, 2 * EwaldRadius));//逆空間原点と反対向き（すなわち入射ビームの反対向き）の検出器座標
        var originInverseInside = IsScreenArea(originInverseSrc);//逆空間原点と反対向きの点が検出器内にいるか

        //260717Cl 変更: 4 辺 2×(width+height) 点の List 構築 + LINQ 複数走査を、単一ループの min/max 同時更新に
        //(座標変換もエッジ点あたり 1 回に半減。NaN の扱いは旧 LINQ Min/Max と同じ: min 側は NaN 伝播、max 側は NaN 無視)
        var precession = radioButtonBeamPrecessionXray.Checked;
        double minT = double.PositiveInfinity, maxT = double.NegativeInfinity;
        var anyNaN = false;
        void accumulate(int x, int y)
        {
            var p = convertScreenToReal(x, y);
            var t = precession ? 2 * Math.Asin(Math.Sqrt(p.X2Y2) / CameraLength2 / 2) : Math.Atan2(Math.Sqrt(p.X2Y2), p.Z);
            if (double.IsNaN(t)) { anyNaN = true; return; }
            if (t < minT) minT = t;
            if (t > maxT) maxT = t;
        }
        for (int w = 0; w < width; w++) { accumulate(w, 0); accumulate(w, height); }
        for (int h = 0; h < height; h++) { accumulate(0, h); accumulate(width, h); }

        var min2Theta = originInside ? 0 : anyNaN ? double.NaN : minT;
        var max2Theta = !precession && originInverseInside ? Math.PI : maxT;
        if (double.IsNaN(min2Theta)) min2Theta = 0;
        if (double.IsNaN(max2Theta) || double.IsInfinity(max2Theta)) max2Theta = 175 / 180.0 * Math.PI;
        return (min2Theta, max2Theta);
    }

    /// <summary>座標変換 画面(Screen)上の点(pixel)を検出器(Detector)上の位置 (mm)に変換</summary>
    private PointD convertScreenToDetector(int x, int y)
    {
        if (FlipHorizontally) x = graphicsBox.ClientSize.Width - x;
        if ((FlipVertically)) y = graphicsBox.ClientSize.Height - y;
        return new(
            (x - graphicsBox.ClientSize.Width / 2.0) * Resolution - Foot.X,
            (y - graphicsBox.ClientSize.Height / 2.0) * Resolution - Foot.Y);
    }

    /// <summary>座標変換 画面(Screen)上の点(pixel)を検出器(Detector)上の位置 (mm)に変換</summary>
    private PointD convertScreenToDetector(in Point p) => convertScreenToDetector(p.X, p.Y);



    /// <summary>座標変換 画面(Screen)上の点(pixel) を 実空間座標(mm, ３次元座標)に変換</summary>
    private Vector3DBase convertScreenToReal(in int x, in int y)
    {
        var p = convertScreenToDetector(x, y);//まずフィルム上の位置を取得
        return convertDetectorToReal(p);//実空間の座標に変換
    }

    /// <summary>座標系変換 画面(Client)上の点(pixel) を 逆空間上の点(nm^-1)に変換 　回転している場合はOriginal座標系に戻して変換。 (261230Cl 訂正)</summary>
    private Vector3DBase convertScreenToReciprocal(int x, int y, bool originalCoordinate)
        => convertRealToReciprocal(convertScreenToReal(x, y), originalCoordinate);

    /// <summary>フィルム(Src)上の位置 (mm)を座標系変換 画面(Client)上の点(pixel)に変換</summary>
    private PointD convertDetectorToScreen(in double x, in double y)
    {
        double px = (x + Foot.X) / Resolution + graphicsBox.ClientSize.Width / 2.0;
        double py = (y + Foot.Y) / Resolution + graphicsBox.ClientSize.Height / 2.0;
        if (FlipHorizontally) px = graphicsBox.ClientSize.Width - px;
        if (FlipVertically) py = graphicsBox.ClientSize.Height - py;

        return new(px, py);
    }

    /// <summary>検出器(Detector)上の位置 (mm)を画面(Screen)上の点(pixel)に変換</summary>
    private PointD convertDetectorToScreen(in PointD pt) => convertDetectorToScreen(pt.X, pt.Y);

    /// <summary>座標変換 検出器(Detector)上の点(Foot中心, mm単位) を 実空間座標(mm単位, ３次元座標)に変換</summary>
    private Vector3DBase convertDetectorToReal(in double x, in double y) =>
    #region 座標変換の計算式
            // (CosPhi, SinPhi, 0) の周りに Tau回転する行列は、
            //   Cos2Phi * (1 - CosTau) + CosTau | CosPhi * SinPhi * (1 - CosTau)  |  SinPhi * SinTau
            //   CosPhi * SinPhi * (1 - CosTau)  | Sin2Phi * (1 - CosTau) + CosTau | -CosPhi * SinTau
            //  -SinPhi * SinTau                 | cosPhi  * sinTau                |  CosTau  
            //この行列を(x,y,CameraLength2)に作用させればよい
    #endregion
            radioButtonBeamPrecessionXray.Checked ? new Vector3DBase(x, y, CameraLength2) : DetectorRotation * new Vector3DBase(x, y, CameraLength2);

    private Vector3DBase convertDetectorToReal(in PointD pt) => convertDetectorToReal(pt.X, pt.Y);

    /// <summary>実空間座標(mm単位, ３次元座標)を逆空間座標に変換</summary>
    private Vector3DBase convertRealToReciprocal(Vector3DBase v, bool originalCoordinate)
    {
        if (radioButtonBeamPrecessionXray.Checked)
        {
            var rVec = new Vector3DBase(v.X, -v.Y, 0) / CameraLength2 * EwaldRadius;
            return originalCoordinate ? formMain.Crystal.RotationMatrix.Inverse() * rVec : rVec;
        }
        else
        {
            var len = Math.Sqrt(v.X2Y2);
            var twoTheta = Math.Atan2(len, v.Z);

            double sinTheta = Math.Sin(twoTheta / 2), sinThetaSquare = sinTheta * sinTheta;
            var Z = EwaldRadius * (1 - Math.Cos(twoTheta));

            var temp = 1 / len * Math.Sqrt((4 * sinThetaSquare * EwaldRadius * EwaldRadius) - Z * Z);
            double X = v.X * temp, Y = -v.Y * temp;

            return originalCoordinate ? formMain.Crystal.RotationMatrix.Inverse() * new Vector3DBase(X, Y, Z) : new Vector3DBase(X, Y, Z);
        }
    }

    /// <summary>逆空間座標を実空間座標に変換。　 逆空間座標のy,zの符号を反転することに注意</summary>
    public Vector3DBase ConvertReciprocalToReal(Vector3DBase g)
        => Geometry.GetCrossPoint(SinPhi * SinTau, -CosPhi * SinTau, CosTau, CameraLength2, new Vector3DBase(g.X, -g.Y, EwaldRadius - g.Z));

    // return p * d / (a * p.X + b * p.Y + c * p.Z);

    /// <summary>逆空間座標を検出器座標(mm, Foot原点)に変換。　 逆空間座標のy,zの符号を反転することに注意</summary>
    //private PointD convertReciprocalToDetector(Vector3DBase g) // 260723Cl 旧シグネチャ (マクロ SpotInfo から検出器座標を出力するため public 化)
    public PointD ConvertReciprocalToDetector(Vector3DBase g)
    {
        if (radioButtonBeamPrecessionXray.Checked)//X線プリセッション。　検出器の傾きは考慮しない。
        {
            if (g.X == 0 && g.Y == 0)
                return new PointD(0, 0);
            //Z=0平面 (=初期フィルム面)と、gのなす角をφとする
            var len = g.Length;
            var sinφ = g.Z / len;
            var cosφ = Math.Sqrt(1 - sinφ * sinφ);
            var sinθ = len / 2 / EwaldRadius;// 2d sinθ = 2/len sinθ = 1/EwaldRadius  ==> sinθ = len / 2 / EwaldRadius;
            var cosθ = Math.Sqrt(1 - sinθ * sinθ);

            var x = CameraLength2 / EwaldRadius * len * cosθ / (cosφ * cosθ - sinφ * sinθ);

            return new PointD(g.X, -g.Y) / Math.Sqrt(g.X2Y2) * x;
        }
        else if (radioButtonBeamBackLaue.Checked)//バックラウエの場合
        {
            return new PointD(0, 0);
        }
        else//通常の平面検出器の場合
        {
            var v = DetectorRotationInv * new Vector3DBase(g.X, -g.Y, EwaldRadius - g.Z);
            if (v.Z < 0) return new PointD(double.NaN, double.NaN);
            else
            {
                var coeff = CameraLength2 / v.Z;
                return new PointD(v.X * coeff, v.Y * coeff);
            }
        }
    }

    /// <summary>検出器座標で与えられた座標ptが、画面内に含まれるかどうかを返す</summary>
    private bool IsScreenArea(in PointD pt, int margin = 0)
    {
        var clientPt = convertDetectorToScreen(pt);
        return clientPt.X > margin && clientPt.Y > margin
            && clientPt.X < graphicsBox.ClientRectangle.Width - margin
            && clientPt.Y < graphicsBox.ClientRectangle.Height - margin;
    }

    #endregion 座標変換

    #region formMainから結晶を設定されたとき
    internal void SetCrystal()
    {
        SetVector(true);
        Draw();

        if (FormDiffractionSimulatorHolder.Visible)
            FormDiffractionSimulatorHolder.CrystalChanged();

        if (FormALCHEMI?.Visible == true) // 261105Cl 追加 (監査 #19): 開いたままの ALCHEMI のサイト・チャネル一覧を新しい結晶で作り直す
            FormALCHEMI.RefreshLists();
    }
    #endregion

    #region graphicsBoxのイベント (graphicsBox上のマウスイベントも含む)

    private bool MouseRangingMode = false;
    private Point MouseRangeStart, MouseRangeEnd;//, startAnimation;
    private void graphicsBox_MouseDown(object sender, MouseEventArgs e)
    {
        graphicsBox.Focus();
        //範囲選択拡大縮小モード
        if (e.Button == MouseButtons.Right && e.Button != MouseButtons.Left)
        {
            MouseRangingMode = true;
            MouseRangeStart = new Point(e.X, e.Y);
            return;
        }
        //スポット情報表示
        else if (e.Button == MouseButtons.Left && e.Button != MouseButtons.Right && e.Clicks == 2)
        {
            //バックラウエの時
            if (radioButtonBeamBackLaue.Checked)
            {
                //検出器座標に変換
                var detPos = convertScreenToDetector(e.X, e.Y);
                var v = new Vector3DBase(detPos.X, -detPos.Y, CameraLength2).Normarize() * EwaldRadius + new Vector3DBase(0, 0, EwaldRadius);

                //最も方向が近くて、逆格子原点からも近い点を表示
                #region 最大θを検索
                // 261105Cl 変更 (監査 C16): 描画 (DrawDiffractionSpots の Back Laue) と候補の条件が違っていた。描画は get2ThetaRange の最大角と cos² で
                //  選ぶのに、ここは画面の 2 倍の範囲の四隅から最大角を求め、cos² を cos と比べていた (端に描かれたスポットが候補から漏れる)。描画と同じ条件にする
                //260717Cl 変更: 一時配列 + LINQ Max を Math.Max ネストに
                //var L = Math.Max( // 261105Cl 変更前 (以下 minCosTheta まで)
                //    Math.Max(convertScreenToDetector(new Point(+graphicsBox.ClientSize.Width, +graphicsBox.ClientSize.Height)).Length,
                //             convertScreenToDetector(new Point(-graphicsBox.ClientSize.Width, +graphicsBox.ClientSize.Height)).Length),
                //    Math.Max(convertScreenToDetector(new Point(+graphicsBox.ClientSize.Width, -graphicsBox.ClientSize.Height)).Length,
                //             convertScreenToDetector(new Point(-graphicsBox.ClientSize.Width, -graphicsBox.ClientSize.Height)).Length));
                //var maxTwoTheta = Math.Atan(L / CameraLength2);
                //var minCosTheta = Math.Cos(maxTwoTheta / 2);
                var (_, maxTwoTheta) = get2ThetaRange(); // 261105Cl
                double minCosTheta = Math.Cos(maxTwoTheta / 2), minCosTheta2 = minCosTheta * minCosTheta; // 261105Cl
                #endregion

                var maxEwaldR = 1 / UniversalConstants.Convert.EnergyToXrayWaveLength(50_000);
                var crystal = formMain.Crystal;
                var gVector = crystal.VectorOfG_P
                  .Where(g => g.Flag1)//Flag1がtrueのものだけを取り出し、
                  .Select(g => new Vector3D(crystal.RotationMatrix * g) { Index = g.Index, Flag1 = true, RelativeIntensity = g.RelativeIntensity, F = g.F, Text = g.Text })//回転させて新しいリストを作る
                  //.Where(g => g.Length2 - 2 * g.Z * maxEwaldR < 0 && g.Z * g.Z / g.Length2 > minCosTheta)//限界エワルド球に入り、後方散乱して検出器に入る可能性のある逆格子だけを選別 // 261105Cl 変更前
                  .Where(g => g.Length2 - 2 * g.Z * maxEwaldR < 0 && g.Z * g.Z / g.Length2 > minCosTheta2)//限界エワルド球に入り、後方散乱して検出器に入る可能性のある逆格子だけを選別 // 261105Cl
                  .OrderByDescending(g => g * v / g.Length).ToList();//ベクトルv に近いもの順に並び替え
                if (gVector.Count == 0) return;

                var dev = gVector[0] * v / gVector[0].Length;
                // 261230Cl 変更前
                //var list = new List<Vector3D>();
                //for (int i = 0; i < gVector.Count; i++)
                //    if (dev - gVector[i] * v / gVector[i].Length < 1E-8)
                //        list.Add(gVector[i]);
                //list = [.. list.OrderBy(g => g.Length2)];
                List<Vector3D> list = [.. gVector.Where(g => dev - g * v / g.Length < 1E-8).OrderBy(g => g.Length2)]; // 261230Cl 変更

                //260421Cl Miller-Bravais 4 指数対応
                var useMB = formMain.MillerBravaisActive;
                var g0 = FormMain.PlaneString(list[0].Index.h, list[0].Index.k, list[0].Index.l, useMB);                                                  // 260422Cl list[0] の指数文字列を一度だけ計算
                var sb = new StringBuilder();
                sb.Append($"The spot is a superposition of multiple g vectors equivalent to g = {g0}\r\n"); // (260426Ch) typo 修正
                sb.Append($"Coordinates of g = {g0}: ({list[0].X:f4}, {list[0].Y:f4}, {list[0].Z:f4})  in nm⁻¹\r\n");
                for (int i = 0; i < list.Count; i++)
                    sb.Append($"  {i}   g = {FormMain.PlaneString(list[i].Index.h, list[i].Index.k, list[i].Index.l, useMB)};   F² = {list[i].F.MagnitudeSquared():f4}\r\n");

                MessageBox.Show(sb.ToString(), "Information on the clicked g vector");
            }
            else//バックラウエ以外の時
            {
                //フィルム上の位置を逆空間点に変換
                var inversePos = convertScreenToReciprocal(e.X, e.Y, true);
                //上で求めた逆空間点と、もっとも近い逆格子点を検索
                var g = formMain.Crystal.VectorOfG.MinBy(g => (g - inversePos).Length2);
                if (g is null) return; // 261231Cl 追加: 画面の範囲に反射が 1 つも無いとき (以前は NullReferenceException)

                var vec = formMain.Crystal.RotationMatrix * g;
                var dev = Math.Abs(EwaldRadius - Math.Sqrt(vec.Length2 - 2 * vec.Z * EwaldRadius + EwaldRadius * EwaldRadius));

                MessageBox.Show(
                    $"Index: g = {FormMain.PlaneString(g.Index.h, g.Index.k, g.Index.l, formMain.MillerBravaisActive)}\r\n" +                           // 260421Cl Miller-Bravais 対応
                    $"d-spacing: {g.d:f4} nm\r\n" +
                    $"Length: {1 / g.d:f4} nm⁻¹\r\n" +
                    $"Coordinate (nm⁻¹): {vec.X:f4}, {vec.Y:f4}, {vec.Z:f4}\r\n" +
                    $"Excitation error: {dev:f5} nm⁻¹\r\n" +
                    $"F (magnitude): {g.F.Magnitude:f5}\r\n" +
                    $"F (real, imaginary): {g.F.Real:f5}, {g.F.Imaginary:f5}\r\n" +
                    $"F²: {g.F.MagnitudeSquared():f5}",
                    "Information on the clicked g vector");
            }
        }
    }

    //260801Cl 追加: ホイールで拡大縮小する。GraphicsBox はホイールで何も起きない唯一のエンジンだった
    //(独自イベント MouseWheeled を公開しながら購読者がゼロ)。GraphicsBox 側は表示範囲を持たないので、
    //MouseWheelZoom = true のときに上がってくる標準の MouseWheel をここで受けて自分の表示範囲を変える。
    //増減量は ScalablePictureBox と同じ ×2 / ×0.5 (GraphicsBox.GetWheelZoomFactor)。ただし Resolution は
    //「画面 1 画素あたりの検出器上の長さ」で倍率とは逆向きなので、割る。
    //中心の扱いは右クリック縮小 (graphicsBox_MouseUp) と同じで、Fix center 指定時はそちらを優先する。
    //キーボード (+ / -) からの拡大縮小は入れない方針 (作者判断。GraphicsBox 側のコメント参照)。
    private void graphicsBox_MouseWheel(object sender, MouseEventArgs e)
    {
        if (e.Delta == 0) return;

        Foot = checkBoxFixCenter.Checked ? FixedCenter : -convertScreenToDetector(e.X, e.Y);
        Resolution /= GraphicsBox.GetWheelZoomFactor(e.Delta);
        //Draw(); // 261111Cl 削除: Resolution の setter が最後に必ず SetVector と Draw を呼ぶ (Foot は先に設定済み)。ホイール 1 目盛で 2 回描いていた
    }

    private void graphicsBox_MouseUp(object sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Middle)
        {
            //SetVector(); // 270102Cl 変更前 (2 行): Ctrl を押しながら検出器を傾けた後、固定している中心がずれたままだった
            //Draw();
            DetectorChanged(); // 270102Cl 変更
        }

        if (MouseRangingMode)
        {
            MouseRangingMode = false;
            MouseRangeEnd = new Point(e.X, e.Y);

            var ptStart = convertScreenToDetector(MouseRangeStart);
            var ptEnd = convertScreenToDetector(MouseRangeEnd);

            if (Math.Abs(MouseRangeEnd.X - MouseRangeStart.X) < 2 && Math.Abs(MouseRangeEnd.Y - MouseRangeStart.Y) < 2)
            {//選択範囲があまりに小さすぎたら縮小
                if (checkBoxFixCenter.Checked)
                    Foot = FixedCenter;
                else
                    Foot = -(ptStart + ptEnd) / 2;
                //Resolution *= 1.2; // 261124Cl 変更前
                Resolution *= GraphicsBox.ClickZoomOutFactor; // 261124Cl 変更: 右クリックの縮小率は全表示で共通の定数
            }
            else if (Math.Abs(MouseRangeEnd.X - MouseRangeStart.X) > 10 && Math.Abs(MouseRangeEnd.Y - MouseRangeStart.Y) > 10)
            {
                //現在のmagと中心位置から、新しいmagと中心位置を決定する

                if (checkBoxFixCenter.Checked)
                    Foot = FixedCenter;
                else
                    Foot = -(ptStart + ptEnd) / 2;
                Resolution = (Math.Abs(ptStart.X - ptEnd.X) / graphicsBox.ClientSize.Width + Math.Abs(ptStart.Y - ptEnd.Y) / graphicsBox.ClientSize.Height) / 2;
            }
        }
        else
            Draw();
    }

    private PointD lastMousePositionDetector = new();
    private Point lastMousePositionScreen = new();

    private void graphicsBox_MouseMove(object sender, System.Windows.Forms.MouseEventArgs e)
    {
        //マウスポインタの情報を表示

        var detectorPos = convertScreenToDetector(e.X, e.Y);
        labelMousePositionDetector.Text = $"({detectorPos.X:f3}, {detectorPos.Y:f3})";

        var realPos = convertDetectorToReal(detectorPos.X, detectorPos.Y);
        //labelMousePositionReal.Text = $"{realPos.X:f3}, {realPos.Y:f3}, {realPos.Z:f3})"; // 261105Cl 変更前: 開き括弧が無かった
        labelMousePositionReal.Text = $"({realPos.X:f3}, {realPos.Y:f3}, {realPos.Z:f3})"; // 261105Cl 修正

        var invPos = convertRealToReciprocal(realPos, false);
        labelMousePositionReciprocal.Text = radioButtonBeamBackLaue.Checked ? $"(-, -, -)" : $"({invPos.X:f3}, {invPos.Y:f3}, {invPos.Z:f3})";

        //labelDinv.Text = radioButtonBeamBackLaue.Checked ? "$d⁻¹: - nm⁻¹" : $"d⁻¹: {invPos.Length:f4} nm⁻¹"; // 261105Cl 変更前: Back Laue で "$" がそのまま出ていた
        //labelDinv.Text = radioButtonBeamBackLaue.Checked ? "d⁻¹: - nm⁻¹" : $"d⁻¹: {invPos.Length:f4} nm⁻¹"; // 261105Cl 修正 // 261106Cl 変更前: nm⁻¹ 固定
        // 261106Cl 変更 (作者決定 C2): マウス位置の d・d⁻¹ も主窓の Å/nm に従う (Å なら Å・Å⁻¹)。桁はスポットのラベルと同じく、値が 1/10 になる側を 1 桁多く
        var nanometer = formMain?.crystalControl?.LengthUnit == LengthUnitEnum.NanoMeter; // 261106Cl
        labelDinv.Text = radioButtonBeamBackLaue.Checked ? $"d⁻¹: - {(nanometer ? "nm⁻¹" : "Å⁻¹")}" // 261106Cl
            : nanometer ? $"d⁻¹: {invPos.Length:f4} nm⁻¹" : $"d⁻¹: {invPos.Length / 10:f5} Å⁻¹"; // 261106Cl (invPos は nm⁻¹)
        var d = 1.0 / invPos.Length;
        //labelD.Text = radioButtonBeamBackLaue.Checked ? "$\"d: - nm\" " : $"d: {d:f4} nm"; // 261105Cl 変更前: Back Laue で $"d: - nm" (引用符と末尾の空白込み) と出ていた
        //labelD.Text = radioButtonBeamBackLaue.Checked ? "d: - nm" : $"d: {d:f4} nm"; // 261105Cl 修正 // 261106Cl 変更前: nm 固定
        labelD.Text = radioButtonBeamBackLaue.Checked ? $"d: - {(nanometer ? "nm" : "Å")}" : nanometer ? $"d: {d:f4} nm" : $"d: {d * 10:f3} Å"; // 261106Cl 変更 (作者決定 C2)
        //var twoThetaRad = 2 * Math.Asin(WaveLength / 2 / d); // 261105Cl 変更前 (監査 C13): Back Laue では前方の写像の角 (= 180° − 2θ) が出ていた
        var twoThetaRad = radioButtonBeamBackLaue.Checked ? Math.PI - Math.Atan2(Math.Sqrt(realPos.X2Y2), realPos.Z) : 2 * Math.Asin(WaveLength / 2 / d); // 261105Cl 検出器は入射側
        var twoThetaDeg = twoThetaRad / Math.PI * 180;
        labelTwoThetaDeg.Text = $"2θ: {twoThetaDeg:g4}°";
        labelTwoThetaRad.Text = $"2θ: {(twoThetaRad < 0.1 ? $"{twoThetaRad * 1000:g4} mrad" : $"{twoThetaRad:g4} rad")}";

        // 261231Cl 変更前: graphicsBox は Panel1 のただ 1 つの子なので、タブの右側へ出たときには働かず、下側ではマウスが動くたびに描き直していた
        //if (splitContainer1.Panel1.Controls.GetChildIndex(graphicsBox) != 0 && e.X > tabControl.Width || e.Y > tabControl.Height - 20)
        if (splitContainer1.Parent.Controls.GetChildIndex(splitContainer1) != 0 && (e.X > tabControl.Width || e.Y > tabControl.Height - 20)) // 261231Cl 変更: 設定のタブが画像の前にあるときだけ、画像を前に出す
        {
            splitContainer1.BringToFront();
            graphicsBox.Refresh();
        }

        //左ボタンが押されながらマウスが動いたとき
        if (e.Button == MouseButtons.Left)
        {
            if ((e.X - graphicsBox.ClientSize.Width / 2) * (e.X - graphicsBox.ClientSize.Width / 2) + (e.Y - graphicsBox.ClientSize.Height / 2) * (e.Y - graphicsBox.ClientSize.Height / 2)
                < Math.Min(graphicsBox.ClientSize.Width, graphicsBox.ClientSize.Height) * Math.Min(graphicsBox.ClientSize.Width, graphicsBox.ClientSize.Height) * 0.18)
            {
                double angle = Math.Atan(new PointD(lastMousePositionDetector.X - detectorPos.X, lastMousePositionDetector.Y - detectorPos.Y).Length / CameraLength2 * Resolution) * MouseSpeedFactor;
                formMain.Rotate((detectorPos.Y - lastMousePositionDetector.Y, detectorPos.X - lastMousePositionDetector.X, 0), angle);
            }
            else
            {
                formMain.Rotate((0, 0, 1), -Math.Atan2(lastMousePositionDetector.X, lastMousePositionDetector.Y) + Math.Atan2(detectorPos.X, detectorPos.Y));
            }
        }
        //真ん中ボタンが押されながらマウスが動いたとき
        else if (e.Button == MouseButtons.Middle)
        {
            //コントロールキーが押されていなくて、かつ中心位置が固定でないとき
            if ((ModifierKeys & Keys.Control) != Keys.Control && !checkBoxFixCenter.Checked)
            {
                Foot = new PointD(Foot.X + (e.X - lastMousePositionScreen.X) * Resolution, Foot.Y + (e.Y - lastMousePositionScreen.Y) * Resolution);
                Draw(null, false);
            }
            //コントロールキーが押されていて、かつ検出器エリアが表示の時
            else if ((ModifierKeys & Keys.Control) == Keys.Control && FormDiffractionSimulatorGeometry.ShowDetectorArea)
            {
                SkipEvent = true; // 261105Cl 追加 (監査 D11): Geometry 窓の検出器の欄の ValueChanged (親を描き直す) を X・Y の 2 回走らせない。描画は下で 1 回
                FormDiffractionSimulatorGeometry.FootX += (lastMousePositionScreen.X - e.X) * Resolution / FormDiffractionSimulatorGeometry.DetectorPixelSize;
                FormDiffractionSimulatorGeometry.FootY += (lastMousePositionScreen.Y - e.Y) * Resolution / FormDiffractionSimulatorGeometry.DetectorPixelSize;
                SkipEvent = false; // 261105Cl 追加
                if (FormDiffractionSimulatorGeometry.Visible)
                    FormDiffractionSimulatorGeometry.Refresh();
                Draw(null, false);
            }
        }
        else if (e.Button == MouseButtons.Right && MouseRangingMode)
        {
            MouseRangeEnd = new Point(e.X, e.Y);
            Draw(null, false);
        }

        lastMousePositionDetector = detectorPos;
        lastMousePositionScreen = new Point(e.X, e.Y);
    }

    //private void graphicsBox_Resize(object sender, EventArgs e) => Draw(); // 270102Cl 変更前
    private void graphicsBox_Resize(object sender, EventArgs e) // 270102Cl 変更: 見える範囲の反射も作り直す (画面を広げると、外側の斑点が抜けたままだった)
    {
        ownVectorOfG.Clear(); // 次に描くとき (描画を止めている間・閉じている間なら、その後) に作り直す
        Draw();
    }

    #endregion graphicsBoxのイベント

    #region その他メニューアイテム
    private void dynamicCompressionToolStripMenuItem_Click(object sender, EventArgs e)
    {
        FormDiffractionSimulatorGeometry.Visible = true;
        FormDiffractionSimulatorDynamicCompression.Visible = true;
    }

    /// <summary>260807Cl 追加: ALCHEMI シミュレータを開く。</summary>
    private void alchemiToolStripMenuItem_Click(object sender, EventArgs e) => FormALCHEMI.Visible = true;

    /// <summary>ベーテ法(動力学回折)の解説をオンライン付録で開く</summary> // 260604Cl PDF同梱を廃止しGitHub Pages付録へ誘導
    private void basicConceptOfBethesMethodToolStripMenuItem_Click(object sender, EventArgs e)
    {
        // 260604Cl bethe.pdf の同梱・表示を廃止。GitHub Pages の動力学回折(Bloch波法)付録を既定ブラウザで開く。
        //var appPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
        //var f = new FormPDF(appPath + @"\doc\bethe.pdf");
        //f.ShowDialog();
        // 260622Cl: ja/en 二値＋旧 a2-bloch-wave 名を、HelpBaseUrl() (HelpCulture 駆動) ＋現行 a3-bloch-wave へ統一。
        Process.Start(new ProcessStartInfo($"{FormMain.HelpBaseUrl()}appendix/a3-bloch-wave/") { UseShellExecute = true });
        //var lang = System.Threading.Thread.CurrentThread.CurrentUICulture.Name == "ja" ? "ja" : "en"; // 260622Cl 旧
        //Process.Start(new ProcessStartInfo($"https://seto77.github.io/ReciPro/{lang}/appendix/a2-bloch-wave/") { UseShellExecute = true });
    }

    private void presetToolStripMenuItem_Click(object sender, EventArgs e)
    {
        // 261105Cl 変更 (監査 #36・C3): 翻訳後のメニュー文字列 ("Elektron 300 kV" など) を "Electron"/"X-ray" と比べていたため、
        //  de/es/fr/it/ko/pt/ru/zh の 8 言語では何も起きなかった。押されたメニュー項目そのもので判定する (値は英語の表示と同じ)。
        //var name = (sender as ToolStripMenuItem).Text.Split(" ", true); // 261105Cl 変更前 (以下 if 文の終わりまで)
        //if (name[0].Contains("Electron"))
        //{
        //    Source = WaveSource.Electron;
        //    Energy = name[1].ToDouble();
        //
        //}
        //else if (name[0].Contains("X-ray"))
        //{
        //    Source = WaveSource.Xray;
        //    if (name.Length == 3)
        //    {
        //        waveLengthControl.XrayWaveSourceElementNumber = 0;
        //        Energy = name[1].ToDouble();
        //    }
        //    else
        //    {
        //        if (name[3] == "(MoKα₁)")
        //        {
        //            waveLengthControl.XrayWaveSourceElementNumber = 42;
        //            waveLengthControl.XrayWaveSourceLine = XrayLine.Ka1;
        //        }
        //        else if (name[3] == "(CuKα₁)")
        //        {
        //            waveLengthControl.XrayWaveSourceElementNumber = 29;
        //            waveLengthControl.XrayWaveSourceLine = XrayLine.Ka1;
        //        }
        //
        //    }
        //}
        if (sender == electron300KVToolStripMenuItem || sender == electron200KVToolStripMenuItem || sender == electron120KeVToolStripMenuItem) // 261105Cl
        {
            Source = WaveSource.Electron; // 261105Cl
            Energy = sender == electron300KVToolStripMenuItem ? 300 : sender == electron200KVToolStripMenuItem ? 200 : 120; // 261105Cl kV
        }
        else if (sender == xray30KeVToolStripMenuItem || sender == xray20KeVToolStripMenuItem) // 261105Cl 特性 X 線でない単色 X 線
        {
            Source = WaveSource.Xray; // 261105Cl
            waveLengthControl.XrayWaveSourceElementNumber = 0; // 261105Cl
            Energy = sender == xray30KeVToolStripMenuItem ? 30 : 20; // 261105Cl keV
        }
        else if (sender == xrayMoKαToolStripMenuItem || sender == xrayCuKαToolStripMenuItem) // 261105Cl
        {
            Source = WaveSource.Xray; // 261105Cl
            waveLengthControl.XrayWaveSourceElementNumber = sender == xrayMoKαToolStripMenuItem ? 42 : 29; // 261105Cl Mo / Cu
            waveLengthControl.XrayWaveSourceLine = XrayLine.Ka1; // 261105Cl
        }

    }

    #endregion

    #region 印刷関係

    private void pageSetupToolStripMenuItem_Click(object sender, EventArgs e)
    {
        if (pageSetupDialog1.ShowDialog() == DialogResult.OK)
            printDocument1.PrinterSettings = pageSetupDialog1.PrinterSettings;
    }

    private void printPreviewToolStripMenuItem_Click(object sender, EventArgs e) =>
        printPreviewDialog1.ShowDialog();

    private void printToolStripMenuItem_Click(object sender, EventArgs e)
    {
        if (printDialog1.ShowDialog() == DialogResult.OK)
            printDocument1.Print();
    }

    private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
    {
        // 261105Cl 変更: 描画部分がコメントアウトされたままで白紙が印刷され、「Real scale」で変えた Resolution も戻していなかった。
        //  画面に表示中の図形を、Save/Copy image (SaveOrCopy) と同じ経路 (graphicsBox の大きさの Bitmap に Draw) で描き、
        //  余白の内側 (e.MarginBounds, 1/100 inch) に置く。Resolution などフォームの状態は一切変えない。
        //   Yes (Real scale): 画面の 1 ピクセル = Resolution (mm) として実寸 (カメラ長 CameraLength2 の検出面上の長さ) で印刷。余白からはみ出す部分は切る
        //   No: 縦横比を保って余白の内側いっぱいに拡大縮小
        //System.Drawing.Printing.PageSettings ps = printDocument1.PrinterSettings.DefaultPageSettings; // 261105Cl 変更前 (以下 if 文まで)
        ////用紙サイズ取得 このサイズは1/100インチ
        //float height = (ps.PaperSize.Height - ps.Margins.Top - ps.Margins.Bottom) / 100f;
        //float width = (ps.PaperSize.Width - ps.Margins.Left - ps.Margins.Right) / 100f;
        //
        //if (printDocument1.PrinterSettings.DefaultPageSettings.Landscape)
        //    (height, width) = (width, height);//縦横を逆転
        //double originalReso = Resolution;
        //switch (MessageBox.Show("Real scale printing ?", "Print Option", MessageBoxButtons.YesNoCancel))
        //{
        //    case DialogResult.Yes:
        //        Resolution = (300 / 25.4);
        //        break;
        //
        //    case DialogResult.Cancel: return;
        //}
        bool realScale; // 261105Cl
        switch (MessageBox.Show("Real scale printing ?", "Print Option", MessageBoxButtons.YesNoCancel)) // 261105Cl
        {
            case DialogResult.Yes: realScale = true; break; // 261105Cl
            case DialogResult.No: realScale = false; break; // 261105Cl
            default: e.Cancel = true; return; // 261105Cl 旧は return だけで、白紙のページが出ていた
        }
        if (graphicsBox.ClientSize.Width <= 0 || graphicsBox.ClientSize.Height <= 0) { e.Cancel = true; return; } // 261105Cl 最小化中などは描けない

        using var bmp = new Bitmap(graphicsBox.ClientSize.Width, graphicsBox.ClientSize.Height); // 261105Cl SaveOrCopy と同じ描き方
        using (var g = Graphics.FromImage(bmp)) // 261105Cl
            Draw(g, true, true); // 261105Cl

        var area = e.MarginBounds; // 261105Cl 1/100 inch 単位 (横置きも反映済み)
        var scale = realScale ? Resolution / 25.4 * 100 // 261105Cl (1/100 inch)/pixel: 1 pixel = Resolution mm
            : Math.Min(area.Width / (double)bmp.Width, area.Height / (double)bmp.Height); // 261105Cl
        float w = (float)(bmp.Width * scale), h = (float)(bmp.Height * scale); // 261105Cl
        e.Graphics.SetClip(area); // 261105Cl
        e.Graphics.DrawImage(bmp, new RectangleF(area.X + (area.Width - w) / 2f, area.Y + (area.Height - h) / 2f, w, h)); // 261105Cl 余白の内側の中央に置く
        e.HasMorePages = false; // 261105Cl

        /*
         //解像度300dpiのときのイメージサイズは
         glString.Font = new Font("Tahoma", trackBarStrSize.Value / 10f);
         Bitmap bmp = glAlpha.GenerateBitmap(panelSimulation, (int)(width * 300), (int)(height * 300));

         bmp.SetResolution(300, 300);

         e.Graphics.PageUnit = GraphicsUnit.Inch;
         e.Graphics.DrawImage(bmp, new PointF(ps.Margins.Top / 100f, ps.Margins.Left / 100f));
         e.HasMorePages = false;

         numericUpDownResolution.Value=originalReso;
         glString.Font = new Font("Tahoma", trackBarStrSize.Value / 10f);
         */
    }

    #endregion 印刷関係

    #region ToolStripButton, StatusStrip 関連のイベント
    private void ToolStripButtonDiffractionSpots_CheckedChanged(object sender, EventArgs e)
    {
        SetVector();

        if (sender is ToolStripButton button)
        {
            // 261105Cl 変更 (監査 #36・C4): 翻訳後の表示文字列で判定していたため、英語以外ではタブの自動選択が効かず、
            //  英語では Spots を外すと groupBoxSpotProperty ごと無効になり、菊池線・デバイリング・目盛が使う波長・光学系・厚さまで変えられなかった
            //  (他の 10 言語では一度も無効にならない)。ボタンそのもので判定し、Optics の欄は無効にしない。
            //var text = button.Text; // 261105Cl 変更前
            //if (text.Contains("Spot"))
            //    groupBoxSpotProperty.Enabled = button.Checked;
            //else if (text.Contains("Kikuchi") || text.Contains("Debye") || text.Contains("Scale"))//260717Cl 修正: 2 つ目の条件が "Kikuchi" の重複で、Debye Ring ボタンでタブが自動選択されなかった
            if (button == toolStripButtonKikuchiLines || button == toolStripButtonDebyeRing || button == toolStripButtonScale) // 261105Cl
            {
                TabPage page;
                //if (button.Name.Contains("Kikuchi")) // 261105Cl 変更前
                if (button == toolStripButtonKikuchiLines) // 261105Cl
                    page = tabPageKikuchi;
                //else if (button.Name.Contains("Debye")) // 261105Cl 変更前
                else if (button == toolStripButtonDebyeRing) // 261105Cl
                    page = tabPageDebye;
                else
                    page = tabPageScale;

                if (button.Checked)
                {
                    tabControl.SelectedTab = page;
                    tabControl.BringToFront();
                }
            }
            tabControl.Refresh();
        }
        Draw();
    }

    private void statusStrip1_MouseDown(object sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Right && e.Clicks == 2)
            Clipboard.SetDataObject(StatusText()); // 270102Cl 変更: 文は StatusText へ
    }

    /// <summary>270102Cl 追加 (statusStrip1_MouseDown から切り出し): 今の条件の一覧 (状態の欄の右ダブルクリックでコピーする文)</summary>
    private string StatusText()
    {
        var fdsg = FormDiffractionSimulatorGeometry;
        var sb = new StringBuilder();
        sb.AppendLine($"Crystal:\t{formMain.Crystal.Name}");
        sb.AppendLine($"Euler Phi:\t{formMain.Phi / Math.PI * 180:f3}");
        sb.AppendLine($"Euler Theta:\t{formMain.Theta / Math.PI * 180:f3}");
        sb.AppendLine($"Euler Psi:\t{formMain.Psi / Math.PI * 180:f3}");
        sb.AppendLine($"Monitor resolution:\t{Resolution}");
        sb.AppendLine($"Camera Length2:  {CameraLength2}");

        // 261105Cl 追加 (監査 C24): 線源・エネルギー・波長・光学系 (旧は無く、計算の条件を再現できなかった)
        sb.AppendLine($"Source:\t{Source}"); // 261105Cl
        sb.AppendLine($"Energy:\t{Energy} {(Source == WaveSource.Electron ? "kV" : Source == WaveSource.Xray ? "keV" : "meV")}"); // 261105Cl
        sb.AppendLine($"Wavelength:\t{WaveLength} nm"); // 261105Cl
        sb.AppendLine($"Optics:\t{(radioButtonBeamBackLaue.Checked ? "Back Laue" : BeamMode.ToString())}"); // 261105Cl BeamModes に Back Laue は無い
        sb.AppendLine($"Spot shape:\t{(radioButtonCircleArea.Checked ? "Solid sphere" : "Gaussian")}");
        sb.AppendLine($"Radius or Sigma:\t{numericBoxSpotRadius.Value}");
        //sb.AppendLine($"Intensity calculation:\t{(radioButtonIntensityExcitation.Checked ? "Excitation error only" : "Kinematical")}"); // 261105Cl 変更前: 動力学でも "Kinematical" と書いていた
        sb.AppendLine($"Intensity calculation:\t{CalcMode switch { CalcModes.Excitation => "Excitation error only", CalcModes.Kinematical => "Kinematical", _ => "Dynamical" }}"); // 261105Cl
        if (CalcMode == CalcModes.Dynamical) // 261105Cl 追加: 動力学の計算条件
        {
            //sb.AppendLine($"Thickness:\t{Thickness} nm"); // 261105Cl // 270102Cl 変更前 (2 行): 収束ビームでも、使っていない平行ビームの欄の値を書いていた
            //sb.AppendLine($"Number of diffracted waves:\t{NumberOfDiffractedWaves}"); // 261105Cl
            var cbed = BeamMode == BeamModes.Convergence ? FormDiffractionSimulatorCBED : null; // 270102Cl 追加
            sb.AppendLine($"Thickness:\t{(cbed != null ? string.Join(", ", cbed.ThicknessArray) : Thickness.ToString())} nm"); // 270102Cl 変更: 収束ビームでは、収束ビームの画面の欄の値 (ほかの行と同じく、今の条件)
            sb.AppendLine($"Number of diffracted waves:\t{cbed?.MaxNumOfBloch ?? NumberOfDiffractedWaves}"); // 270102Cl 変更
            if (cbed != null) // 270102Cl 追加: 表示中の円盤は、前の条件で計算したものでありうる
            {
                sb.AppendLine($"Convergence semi-angle:\t{cbed.AlphaMax * 1000:g6} mrad");
                sb.AppendLine($"CBED disks shown:\t{(cbed.Disks == null ? "none" : FormattableString.Invariant($"thickness {cbed.ShownThickness:g6} nm; ") + string.Join("; ", cbed.CompletedRun.Lines))}{(cbed.CurrentTableBeams.Reason is { } reason ? $" ({reason})" : "")}");
            }
            if (BeamMode == BeamModes.PrecessionElectron) // 261105Cl
                //sb.AppendLine($"Precession semi-angle:\t{numericBoxPED_Semiangle.Value} mrad"); // 261105Cl // 261106Cl 変更前
            {
                sb.AppendLine($"Precession angle:\t{numericBoxPED_Semiangle.Value} mrad"); // 261106Cl 変更 (作者決定 D1): 欄の名前を「歳差角 (Precession angle)」にしたのに合わせる
                sb.AppendLine($"Precession steps:\t{PrecessionStepsUsed}"); // 261231Cl 追加
            }
        }
        sb.AppendLine($"Tau:\t{Tau / Math.PI * 180}");
        sb.AppendLine($"Phi:\t{Phi / Math.PI * 180}"); // 270102Cl 追加: 傾斜の軸の向きが無いと、配置を再現できない
        sb.AppendLine($"Image name:\t{fdsg.textBoxFileName.Text}");
        sb.AppendLine($"Detector width:\t{fdsg.DetectorWidth}");
        sb.AppendLine($"Detector height:\t{fdsg.DetectorHeight}");
        sb.AppendLine($"Detector pixel size:\t{fdsg.DetectorPixelSize}");
        sb.AppendLine($"Detector foot X:\t{fdsg.FootX}");
        sb.AppendLine($"Detector foot Y:\t{fdsg.FootY}");
        return sb.ToString();
    }
    #endregion

    #region TabControl関連のイベント
    private void tabControl_Click(object sender, EventArgs e)
    {
        tabControl.BringToFront();
        graphicsBox.Refresh();
    }

    private void tabControl_Selecting(object sender, TabControlCancelEventArgs e)
    {
        if (
            (!toolStripButtonDebyeRing.Checked && e.TabPage.Name == tabPageDebye.Name) ||
            (!toolStripButtonScale.Checked && e.TabPage.Name == tabPageScale.Name) ||
             (!toolStripButtonKikuchiLines.Checked && e.TabPage.Name == tabPageKikuchi.Name)
            )
            e.Cancel = true;

    }

    private void tabControl_DrawItem(object sender, DrawItemEventArgs e)
    {
        var tab = (TabControl)sender;
        var txt = tab.TabPages[e.Index].Text;

        //StringFormatを作成 //水平垂直方向の中央に表示する
        using var sf = new StringFormat() // (260611Ch) DrawItem ごとの GDI オブジェクトを確実に解放
        {
            LineAlignment = StringAlignment.Center,
            Alignment = StringAlignment.Center,
            //FormatFlags = StringFormatFlags.LineLimit // 260611Cl 変更前
            FormatFlags = StringFormatFlags.NoWrap | StringFormatFlags.NoClip // 260611Ch: 高 DPI で高さ不足でも単一行タブ文字を描く
        };
        e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
        e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
        //背景の描画
        //if (tab.SelectedIndex == e.Index) e.Graphics.FillRectangle(new SolidBrush(Color.White), e.Bounds); else e.Graphics.FillRectangle(new SolidBrush(tabControl.BackColor), e.Bounds); // (260611Ch) 旧: SolidBrush が未解放
        //using var backBrush = new SolidBrush(tab.SelectedIndex == e.Index ? Color.White : tabControl.BackColor); // (260611Ch) //260731Cl 変更前
        using var backBrush = new SolidBrush(tab.SelectedIndex == e.Index
            ? (Application.IsDarkModeEnabled ? SystemColors.Window : Color.White) //260731Cl 変更: ダーク時の選択タブは白でなく明るめグレー (#323232)
            : tabControl.BackColor);
        e.Graphics.FillRectangle(backBrush, e.Bounds);

        //文字色を設定
        var disabledTab = (!toolStripButtonDebyeRing.Checked && txt == tabPageDebye.Text) || // (260611Ch)
            (!toolStripButtonScale.Checked && txt == tabPageScale.Text) ||
             (!toolStripButtonKikuchiLines.Checked && txt == tabPageKikuchi.Text);
        //var brush = new SolidBrush(tabControl.ForeColor); if (disabledTab) brush = new SolidBrush(Color.Gray); // (260611Ch) 旧: 再代入時も含め SolidBrush が未解放
        using var brush = new SolidBrush(disabledTab ? Color.Gray : tabControl.ForeColor); // (260611Ch)

        e.Graphics.DrawString(txt, tabControl.Font, brush, e.Bounds, sf);

    }

    #endregion

    #region ドラッグドロップイベント
    public void FormDiffractionSimulator_DragDrop(object sender, DragEventArgs e)
        => FormDiffractionSimulatorGeometry.FormDiffractionSimulatorGeometry_DragDrop(sender, e);

    private void FormDiffractionSimulator_DragEnter(object sender, DragEventArgs e)
        => e.Effect = (e.Data.GetData(DataFormats.FileDrop) != null) ? DragDropEffects.Copy : DragDropEffects.None;
    #endregion

    #region ビーム光学系の設定変更イベント

    #region 波長コントロールのイベント
    private void waveLengthControl_WavelengthChanged(object sender, EventArgs e)
    {
        if (FormALCHEMI?.Visible == true) // 261105Cl 追加 (監査 #19): ALCHEMI のチャネル一覧 (励起できるか・過電圧比 U) は加速電圧で変わる
            FormALCHEMI.RefreshLists();
        //if (this.Visible == false) return; // 270102Cl 変更前
        if (!Visible) { ownVectorOfG.Clear(); return; } // 270102Cl 変更: 閉じている間に線源・波長を変えたら、次に描くときに反射を作り直す (前の線源の強度で描いていた)

        SetVector();
        Draw();
    }

    private void WaveLengthControl_WaveSourceChanged(object sender, EventArgs e)
    {
        //線源が変更されたら無条件で平行ビームに変更
        radioButtonBeamParallel.Checked = true;

        if (Source == WaveSource.Electron)//電子線が選択された場合
        {
            radioButtonBeamConvergence.Visible = radioButtonBeamPrecessionElectron.Visible = true;
            radioButtonBeamPrecessionXray.Visible = false;
            radioButtonBeamBackLaue.Visible = false;
            radioButtonIntensityDynamical.Visible = true;
            checkBoxAnomalousDispersion.Visible = false;
        }
        else if (Source == WaveSource.Xray)//X線が選択された場合
        {
            radioButtonBeamConvergence.Visible = radioButtonBeamPrecessionElectron.Visible = false;
            radioButtonBeamPrecessionXray.Visible = true;
            radioButtonBeamBackLaue.Visible = true;
            radioButtonIntensityDynamical.Visible = false;

            if (radioButtonIntensityDynamical.Checked)//動力学計算が選択されていた場合は運動学に変更
                radioButtonIntensityKinematical.Checked = true;

            checkBoxAnomalousDispersion.Visible = true;

        }
        else//中性子が選択された場合
        {
            radioButtonBeamConvergence.Visible = radioButtonBeamPrecessionElectron.Visible = false;
            radioButtonBeamPrecessionXray.Visible = false;
            radioButtonBeamBackLaue.Visible = false;
            radioButtonIntensityDynamical.Visible = false;
            if (radioButtonIntensityDynamical.Checked)//動力学計算が選択されていた場合は運動学に変更
                radioButtonIntensityKinematical.Checked = true;
            checkBoxAnomalousDispersion.Visible = false;

        }
        UpdateKikuchiNotice(); // 261105Cl 追加 (監査 C9): 動力学バンドは電子線のみ。線源に合わせて注記を替える
    }
    #endregion

    /// <summary>カラースケールの変更</summary>
    private void comboBoxScaleColorScale_SelectedIndexChanged(object sender, EventArgs e)
    {
        flowLayoutPanelSpotColor.Visible = comboBoxScaleColorScale.SelectedIndex == 0;
        Draw();
    }

    private void checkBoxUseCrystalColor_CheckedChanged(object sender, EventArgs e)
    {
        SetVector();
        Draw();
    }

    /// <summary>Gaussian / Solid sphereの切り替え</summary>
    private void radioButtonPointSpread_CheckedChanged(object sender, EventArgs e)
    {
        flowLayoutPanelGaussianOption.Visible = radioButtonPointSpread.Checked;
        SetVector();
        trackBarIntensityForPointSpread.Enabled = radioButtonPointSpread.Checked;
        checkBoxLogScale.Enabled = radioButtonPointSpread.Checked;

        Draw();
    }

    /// <summary>Optics (平行、歳差(電子)、歳差(X線)、収束)が変更されたとき</summary>
    private void radioButtonBeamParallel_CheckedChanged(object sender, EventArgs e)
    {
        if (radioButtonBeamParallel.Checked)//平行
        {
            waveLengthControl.Monochrome = true;

            radioButtonIntensityExcitation.Visible = radioButtonIntensityKinematical.Visible = true;

            flowLayoutPanelPED.Visible = false;
            FormDiffractionSimulatorCBED.Visible = false;

            flowLayoutPanelBethe.Enabled = flowLayoutPanelAppearance.Enabled = true;//260717Cl: 直前の flowLayoutPanelBethe.Enabled = true と重複していたため 1 行に

            numericBoxSpotRadius.FooterText = "nm⁻¹";
        }
        else if (radioButtonBeamPrecessionElectron.Checked)//歳差(電子)
        {
            waveLengthControl.Monochrome = true;

            radioButtonIntensityExcitation.Visible = radioButtonIntensityKinematical.Visible = false;

            radioButtonIntensityDynamical.Checked = true;

            flowLayoutPanelPED.Visible = true;
            FormDiffractionSimulatorCBED.Visible = false;

            flowLayoutPanelBethe.Enabled = flowLayoutPanelAppearance.Enabled = true;

            numericBoxSpotRadius.FooterText = "nm⁻¹";
        }
        else if (radioButtonBeamConvergence.Checked)//収束
        {
            waveLengthControl.Monochrome = true;

            radioButtonIntensityExcitation.Visible = radioButtonIntensityKinematical.Visible = false;

            radioButtonIntensityDynamical.Checked = true;

            flowLayoutPanelPED.Visible = false;

            FormDiffractionSimulatorCBED.Visible = true;

            flowLayoutPanelBethe.Enabled = flowLayoutPanelAppearance.Enabled = false;

            numericBoxSpotRadius.FooterText = "nm⁻¹";
        }
        else if (radioButtonBeamPrecessionXray.Checked)//歳差(X線)
        {
            waveLengthControl.Monochrome = true;

            radioButtonIntensityExcitation.Visible = true;
            radioButtonIntensityKinematical.Visible = true;

            flowLayoutPanelPED.Visible = false;

            FormDiffractionSimulatorCBED.Visible = false;
            flowLayoutPanelBethe.Enabled = flowLayoutPanelAppearance.Enabled = true;

            numericBoxSpotRadius.FooterText = "nm⁻¹";
        }
        else if (radioButtonBeamBackLaue.Checked)
        {
            waveLengthControl.Monochrome = false;

            radioButtonIntensityExcitation.Visible = true;
            radioButtonIntensityKinematical.Visible = true;
            flowLayoutPanelPED.Visible = false;
            FormDiffractionSimulatorCBED.Visible = false;

            flowLayoutPanelBethe.Enabled = flowLayoutPanelAppearance.Enabled = true;

            numericBoxSpotRadius.FooterText = "";
        }

        //PEDラジオボタンのチェック状況によって、PED設定パネルの表示変更
        flowLayoutPanelPED.Visible = radioButtonBeamPrecessionElectron.Checked;
        if (!radioButtonBeamPrecessionElectron.Checked) formPrecessionStepComparison?.Hide(); // 261231Cl 追加

        //ブロッホ波設定パネルの表示変更
        flowLayoutPanelBethe.Visible = radioButtonIntensityDynamical.Checked;

        //SetVector(); // 270102Cl 変更前 (2 行): 直接スポットの位置は光学系で変わる (X 線の歳差は検出器の傾きを見ない) ので、固定している中心がずれたままだった
        //Draw();
        DetectorChanged(); // 270102Cl 変更
    }


    /// <summary>計算方法 (励起誤差、運動学、動力学)のラジオボタンが変更されたとき</summary>
    private void radioButtonIntensityCalculationMethod_CheckedChanged(object sender, EventArgs e)
    {
        //ファイルメニューアイテムの変更
        saveDetectorAreaToolStripMenuItem.Visible = copyDetectorAreaToolStripMenuItem.Visible = FormDiffractionSimulatorGeometry.ShowDetectorArea;
        saveCBEDPatternToolStripMenuItem.Visible = copyCBEDPatternToolStripMenuItem.Visible = radioButtonBeamConvergence.Checked;

        if (radioButtonIntensityExcitation.Checked) //励起誤差のみの場合
        {
            flowLayoutPanelExtinctionOption.Visible = true;

            flowLayoutPanelBethe.Visible = false;

            checkBoxDrawSameSize.Visible = true;
        }
        else if (radioButtonIntensityKinematical.Checked)  // 運動学的
        {
            flowLayoutPanelExtinctionOption.Visible = false;

            flowLayoutPanelBethe.Visible = false;

            checkBoxDrawSameSize.Visible = false;
            checkBoxDrawSameSize.Checked = false;


        }
        else //動力学的 
        {
            flowLayoutPanelExtinctionOption.Visible = false;
            flowLayoutPanelBethe.Visible = true;

            checkBoxDrawSameSize.Visible = false;
            checkBoxDrawSameSize.Checked = false;
        }

        SetVector();
        Draw();
    }

    private void CheckBoxExtinctionAll_CheckedChanged(object sender, EventArgs e)
    {
        if (checkBoxExtinctionAll.Checked)
        {
            checkBoxExtinctionLattice.Enabled = false;
            checkBoxExtinctionLattice.Checked = true;
        }
        else
            checkBoxExtinctionLattice.Enabled = true;
        SetVector();
        Draw();
    }

    //260606Cl 追加: X線異常分散(f'/f'')の ON/OFF。OFF で従来動作(分散なし)に戻る。
    private void checkBoxAnomalousDispersion_CheckedChanged(object sender, EventArgs e)
    {
        SetVector();
        Draw();
    }


    /// <summary>ビーム詳細情報がクリックされたとき</summary>
    private void ButtonDetailsOfSpots_Click(object sender, EventArgs e)
    {
        FormDiffractionBeamTable.Visible = true;
        FormDiffractionBeamTable.BringToFront();
        if (!(bool)timerBlinkSpot.Tag) return; // 270102Cl 追加: 点滅で消えている間は、次に描くときに Draw が書く
        // if (radioButtonIntensityDynamical.Checked) // 261118Cl 変更前 (2 行)
        //     FormDiffractionBeamTable.SetTable(Energy, formMain.Crystal.Bethe.Beams);
        // if (FormDiffractionSimulatorCBED.Visible && FormDiffractionSimulatorCBED.CompletedBeams != null) // 261118Cl 変更 (codex2 第 6 回) // 261118Cl 変更前 (第 14 回)
        //     FormDiffractionBeamTable.SetTable(Energy, FormDiffractionSimulatorCBED.CompletedBeams);
        if (FormDiffractionSimulatorCBED.Visible) // 261118Cl 変更 (codex2 第 17 回): 完了の歴に依らず CBED の判定 (初回の失敗・未実行で平行ビームの表へ進まない)。旧: && FormDiffractionSimulatorCBED.CompletedBeams != null (第 14 回: 今の条件の CBED の結果だけ)
            FormDiffractionBeamTable.SetTable(Energy, FormDiffractionSimulatorCBED.CurrentTableBeams.Beams, FormDiffractionSimulatorCBED.CurrentTableBeams.Reason); // 261118Cl 変更 (codex2 第 16 回): 最後の要求の成功も見る
                // FormDiffractionBeamTable.SetTable(Energy, FormDiffractionSimulatorCBED.CompletedMatchesCurrent ? FormDiffractionSimulatorCBED.CompletedBeams : [], // 261118Cl 変更前 (第 16 回、2 行)
                // FormDiffractionSimulatorCBED.CompletedMatchesCurrent ? null : "The CBED disks shown were computed for other conditions (run the CBED calculation again).");
        // else if (radioButtonIntensityDynamical.Checked) // 261118Cl 変更前 (codex2 第 10 回: 失敗した後も前の結果の Beams を今回のものとして出していた)
        //     FormDiffractionBeamTable.SetTable(Energy, formMain.Crystal.Bethe.Beams);
        // else if (radioButtonIntensityDynamical.Checked) // 261118Cl 変更: 主の結晶が直前の描画で失敗したら空の表と失敗の文 // 261118Cl 変更前 (第 11 回)
        //     FormDiffractionBeamTable.SetTable(Energy, MainCrystalDynamicalFailure == null ? formMain.Crystal.Bethe.Beams : [], MainCrystalDynamicalFailure);
        // else if (radioButtonIntensityDynamical.Checked) // 261118Cl 変更 (codex2 第 11 回): 斑点を計算したときの主の結晶の反射の写し // 261118Cl 変更前 (第 12 回)
        //     FormDiffractionBeamTable.SetTable(Energy, MainCrystalDynamicalFailure == null ? MainCrystalDynamicalBeams ?? formMain.Crystal.Bethe.Beams : [], MainCrystalDynamicalFailure);
        else if (radioButtonIntensityDynamical.Checked) // 261118Cl 変更 (codex2 第 12 回): 今の条件で計算した反射だけ。261118Cl (第 14 回) 失敗も今の条件のものだけ
            FormDiffractionBeamTable.SetTable(Energy, CurrentMainCrystalDynamicalBeams ?? [], CurrentMainCrystalDynamicalFailure ?? (CurrentMainCrystalDynamicalBeams == null ? "The dynamical spots have not been computed for the current conditions (show the diffraction spots)." : null));
        else if (!toolStripButtonDiffractionSpots.Checked) // 270102Cl 追加 (Draw と同じ)
            FormDiffractionBeamTable.SetTable(Energy, [], "The diffraction spots have not been computed for the current conditions (show the diffraction spots).");
        else
            FormDiffractionBeamTable.SetTable(Energy, formMain.Crystal);
    }

    #endregion

    #region 中心位置設定関連

    private void ButtonResetCenter_Click(object sender, EventArgs e)
    {
        Foot = FixedCenter;
        SetVector(); // 270102Cl 追加: 見える範囲が変わるので、反射を作り直す (直接スポットのまわりの反射が抜けたままだった)
        Draw();
    }

    /// <summary>270102Cl 追加: 検出器の条件 (カメラ長・傾き・大きさ・位置) が変わったとき、中心を固定していれば合わせ直し、見える範囲の反射を作り直して描く</summary>
    internal void DetectorChanged()
    {
        if (IsCenterFixed) Foot = FixedCenter;
        SetVector();
        Draw();
    }

    private void CheckBoxFixCenter_CheckedChanged(object sender, EventArgs e)
    {
        if (IsCenterFixed)
            ButtonResetCenter_Click(sender, e);
        buttonResetCenter.Enabled = !checkBoxFixCenter.Checked;
    }

    private void comboBoxCenter_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (IsCenterFixed)
            ButtonResetCenter_Click(sender, e);
    }

    #endregion

    #region タイマー関連
    private void toolStripButtonDiffractionSpots_MouseDown(object sender, MouseEventArgs e)
    {
        if (e.Clicks == 2 && e.Button == MouseButtons.Right && ((ToolStripButton)sender).Checked)
        {
            // 261230Cl 変更前
            //System.Windows.Forms.Timer timer;
            //if ((ToolStripButton)sender == toolStripButtonDiffractionSpots)
            //    timer = timerBlinkSpot;
            //else if ((ToolStripButton)sender == toolStripButtonKikuchiLines)
            //    timer = timerBlinkKikuchiLine;
            //else if ((ToolStripButton)sender == toolStripButtonDebyeRing)
            //    timer = timerBlinkDebyeRing;
            //else
            //    timer = timerBlinkScale;
            var timer = sender == toolStripButtonDiffractionSpots ? timerBlinkSpot // 261230Cl 変更
                : sender == toolStripButtonKikuchiLines ? timerBlinkKikuchiLine
                : sender == toolStripButtonDebyeRing ? timerBlinkDebyeRing
                : timerBlinkScale;

            if (!timer.Enabled)
                timer.Start();
            else
            {
                ((ToolStripButton)sender).ForeColor = SystemColors.MenuHighlight;
                timer.Stop();
                timer.Tag = true;
                Draw();
            }
        }
    }

    private void timerBlinkSpot_Tick(object sender, EventArgs e)
    {
        var timer = (System.Windows.Forms.Timer)sender;
        timer.Tag = !(bool)timer.Tag;
        toolStripButtonDiffractionSpots.ForeColor = (bool)timer.Tag ? SystemColors.MenuHighlight : SystemColors.Info;
        Draw();
    }

    private void timerBlinkKikuchiLine_Tick(object sender, EventArgs e)
    {
        var timer = (System.Windows.Forms.Timer)sender;
        timer.Tag = !(bool)timer.Tag;
        toolStripButtonKikuchiLines.ForeColor = (bool)timer.Tag ? SystemColors.MenuHighlight : SystemColors.Info;
        Draw();
    }

    private void timerBlinkDebyering_Tick(object sender, EventArgs e)
    {
        var timer = (System.Windows.Forms.Timer)sender;
        timer.Tag = !(bool)timer.Tag;
        toolStripButtonDebyeRing.ForeColor = (bool)timer.Tag ? SystemColors.MenuHighlight : SystemColors.Info;
        Draw();
    }

    private void timerBlinkScale_Tick(object sender, EventArgs e)
    {
        var timer = (System.Windows.Forms.Timer)sender;
        timer.Tag = !(bool)timer.Tag;
        toolStripButtonScale.ForeColor = (bool)timer.Tag ? SystemColors.MenuHighlight : SystemColors.Info;
        Draw();
    }
    #endregion

    #region 保存、コピー関連
    private void SaveAsImageToolStripMenuItem_Click(object sender, EventArgs e) => SaveOrCopy(true, true, true);

    private void SaveAsMetafileToolStripMenuItem_Click(object sender, EventArgs e) => SaveOrCopy(true, false, true);

    // private void SaveDetectorAsImageToolStripMenuItem_Click(object sender, EventArgs e) => SaveOrCopyDetector(true, true);
    private async void SaveDetectorAsImageToolStripMenuItem_Click(object sender, EventArgs e) => await SaveOrCopyDetector(true, true); // 261220Ch

    // private void SaveDetectorAsMetafileToolStripMenuItem_Click(object sender, EventArgs e) => SaveOrCopyDetector(true, false);
    private async void SaveDetectorAsMetafileToolStripMenuItem_Click(object sender, EventArgs e) => await SaveOrCopyDetector(true, false); // 261220Ch

    private void CopyAsImageToolStripMenuItem1_Click(object sender, EventArgs e) => SaveOrCopy(false, true, true);

    private void CopyAsMetafileToolStripMenuItem1_Click(object sender, EventArgs e) => SaveOrCopy(false, false, true);

    // private void CopyDetectorAsImageWithOverlappeImageToolStripMenuItem_Click(object sender, EventArgs e) => SaveOrCopyDetector(false, true);
    private async void CopyDetectorAsImageWithOverlappeImageToolStripMenuItem_Click(object sender, EventArgs e) => await SaveOrCopyDetector(false, true); // 261220Ch

    // private void CopyDetectorAsMetafileWithOverlappedImageToolStripMenuItem_Click(object sender, EventArgs e) => SaveOrCopyDetector(false, false);
    private async void CopyDetectorAsMetafileWithOverlappedImageToolStripMenuItem_Click(object sender, EventArgs e) => await SaveOrCopyDetector(false, false); // 261220Ch

    // 261220Ch 追加: 円盤を直接読む経路では通常の描画時の保存検査を通らない。
    private bool CanSaveCbedDisks()
    {
        var cbed = FormDiffractionSimulatorCBED;
        if (!cbed.Visible) return false;
        if (cbed.CurrentTableBeams.Reason is { } reason)
        {
            MessageBox.Show(this, reason, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
        return cbed.Disks is { Length: > 0 };
    }

    private void SaveCBEDasPngToolStripMenuItem_Click(object sender, EventArgs e) => SaveCBEDasTiffToolStripMenuItem_Click(sender, e);

    /// <summary>270102Cl 追加: X 線の異常分散を構造因子に入れるか</summary>
    internal bool UseAnomalousDispersion => checkBoxAnomalousDispersion.Checked && Source == WaveSource.Xray && !radioButtonBeamBackLaue.Checked;
    /// <summary>270102Cl 追加: 消滅則で消える反射を描くか (励起誤差だけの計算で効く。強度のある計算では 0)</summary>
    internal string AbsentReflectionsText => $"absent by the lattice centering {(checkBoxExtinctionLattice.Checked ? "hidden" : "drawn")}, by screw axes and glide planes {(checkBoxExtinctionAll.Checked ? "hidden" : "drawn")}";
    /// <summary>270102Cl 追加: 像シミュレータの対物絞りの円を描くか</summary>
    private bool DrawsObjectiveAperture => formMain.toolStripButtonImageSimulator.Checked && formMain.FormImageSimulator.ImageMode == FormImageSimulator.ImageModes.HRTEM
        && !double.IsInfinity(formMain.FormImageSimulator.HRTEM_ObjAperRadius);

    /// <summary>270102Cl 追加: 直前の描画で動力学の斑点を計算した結晶と反射 (<see cref="DescribeFigure"/> が使う)</summary>
    private readonly List<(Crystal Crystal, BetheMethod.Beam[] Beams)> dynamicalSpots = [];

    /// <summary>270102Cl 追加: 直前に描いた図の条件 (項目ごと)。保存する画像とマクロの DifSim.RunInfo に使う。描いた直後に呼ぶ</summary>
    /// <param name="drawOverlappedImage">この描画で、読み込んだ画像を重ねたか</param>
    private List<string> DescribeFigure(bool drawOverlappedImage = true)
    {
        var cbed = FormDiffractionSimulatorCBED;
        var lines = new List<string> { "picture of a diffraction pattern (the pixel values are display colors, not intensities)" };
        var spots = toolStripButtonDiffractionSpots.Checked && (bool)timerBlinkSpot.Tag;
        if (cbed.Visible && cbed.Disks != null)
        {
            lines.Add(FormattableString.Invariant($"disks at thickness {cbed.ShownThickness:g6} nm"));
            lines.AddRange(cbed.CompletedRun.Lines);
        }
        else if (spots && !cbed.Visible && CalcMode == CalcModes.Dynamical)
        {
            var precession = radioButtonBeamPrecessionElectron.Checked;
            foreach (var (crystal, beams) in dynamicalSpots)
                lines.AddRange(crystal.Bethe.DescribeRun(precession ? "Precession electron diffraction" : "Parallel-beam electron diffraction", beams, Energy, crystal.RotationMatrix, NumberOfDiffractedWaves,
                    [FormattableString.Invariant($"thickness {Thickness:g6} nm"), .. precession ? [FormattableString.Invariant($"precession angle {PrecessionAngle:g6} mrad in {PrecessionStepsUsed} steps (the beams of all the steps are counted)")] : Array.Empty<string>()]).Lines);
        }
        else
        {
            if (cbed.Visible) lines.Add("no CBED disks (not calculated yet)");
            var drawn = spots && !cbed.Visible; // 斑点は全部の結晶、ほかの要素 (菊池線・デバイ環) は主の結晶だけ
            foreach (var crystal in drawn ? formMain.Crystals : [formMain.Crystal])
                lines.AddRange([$"{(!drawn ? "Diffraction pattern" : IsBackLaue ? "Back-reflection Laue spots" : CalcMode == CalcModes.Excitation ? "Spots from the excitation error only" : "Kinematical diffraction spots")} of {RunConditions.CrystalText(crystal)}",
                    RunConditions.RotationText(crystal.RotationMatrix),
                    .. drawn && IsBackLaue && crystal.VectorOfG.Length >= 50000 ? [FormattableString.Invariant($"only the reflections of |g| <= {crystal.VectorOfG.Max(g => g.Length):g4} nm^-1 are included")] : Array.Empty<string>()]); // SetVectorOfG の上限 (短い順に 25000 組)
            lines.Add(IsBackLaue ? "white X-rays (up to 50 keV, the intensities of reflections at the same position are added), projected onto a plane perpendicular to the beam"
                : FormattableString.Invariant($"{Source} {Energy:g6} {(Source == WaveSource.Electron ? "kV" : Source == WaveSource.Xray ? "keV" : "meV")}, wavelength {WaveLength:g6} nm")
                    + (BeamMode == BeamModes.PrecessionXray ? ", precession" : "") + (Source == WaveSource.Xray ? $", anomalous dispersion {(UseAnomalousDispersion ? "on" : "off")}" : ""));
            if (drawn && IsBackLaue)
                lines.Add(radioButtonCircleArea.Checked ? FormattableString.Invariant($"radius of the spots {CameraLength2 * 0.07 * ExcitationError:g6} mm x (relative intensity)^(1/3)")
                    : FormattableString.Invariant($"sigma of the spots {CameraLength2 * Math.Tan(2 * Math.Asin(WaveLength * ExcitationError / 2)):g6} mm"));
            else if (drawn)
            {
                lines.Add(FormattableString.Invariant($"{(radioButtonCircleArea.Checked ? "radius" : "sigma")} of the reciprocal-lattice spots {ExcitationError:g6} nm^-1"));
                if (CalcMode == CalcModes.Excitation) lines.Add($"reflections {AbsentReflectionsText}");
            }
        }
        if (cbed.Visible && spots && cbed.DrawGuideCircles)
            lines.Add(FormattableString.Invariant($"guide circles: semi-angle {cbed.AlphaMax * 1000:g6} mrad{(dynamicalSpots.Count > 0 ? $", {dynamicalSpots.Sum(s => s.Beams.Length)} reflections" : "")}{(cbed.LACBED ? " at 0 0 0, crosses at the other reflections" : "")}")
                + (formMain.Crystals.Length > 1 ? $", for {string.Join(", ", formMain.Crystals.Select(c => c.Name?.Trim()))}" : ""));
        var main = formMain.Crystals.Length > 1 ? $" of {formMain.Crystal.Name?.Trim()}" : ""; // 菊池線・デバイ環は主の結晶だけ
        if (toolStripButtonKikuchiLines.Checked && (bool)timerBlinkKikuchiLine.Tag)
            lines.Add((KikuchiModeSelected == KikuchiMode.DynamicalBand && Source == WaveSource.Electron && (kikuchiLines.Count == 0 || kikuchiProfiles is { Count: > 0 }) // 帯が 1 本も計算できない向きでは、幾何の線を描いている
                ? FormattableString.Invariant($"Kikuchi bands{main}: dynamical, thickness {Thickness:g6} nm, up to {numericBoxKikuchiBandNumber.ValueInteger} bands{(kikuchiUsedDefaultBiso ? ", B = 0.5 A^2 for the atoms without B" : "")}")
                : $"Kikuchi lines{main}: {(KikuchiModeSelected == KikuchiMode.Kinematical ? "kinematical" : "geometrical")}")
                + (kikuchiLines.Count == 0 ? ", no reflection"
                    : radioButtonKikuchiThresholdOfLength.Checked ? FormattableString.Invariant($", reflections of |g| < {numericBoxKikuchiThresholdOfLength.Value:g6} nm^-1")
                    : $", the {numericBoxKikuchiThresholdOfStructureFactor.ValueInteger} strongest reflections and their equivalents"));
        if (toolStripButtonDebyeRing.Checked && (bool)timerBlinkDebyeRing.Tag) lines.Add($"Debye rings{main}" + (checkBoxDebyeRingIgnoreIntensity.Checked ? " (intensities ignored)" : ""));
        if (drawOverlappedImage && FormDiffractionSimulatorGeometry is { ShowDetectorArea: true, OverlappedImage: not null } fdsg)
            lines.Add(FormattableString.Invariant($"overlapped with the image {Path.GetFileName(fdsg.textBoxFileName.Text)}, opacity {fdsg.ImageOpacity:g3}"));
        if (DrawsObjectiveAperture)
        {
            var image = formMain.FormImageSimulator;
            lines.Add(FormattableString.Invariant($"circle of the objective aperture: semi-angle {image.HRTEM_ObjAperRadius * 1000:g6} mrad, center {image.HRTEM_ObjAperX * 1000:g6}, {image.HRTEM_ObjAperY * 1000:g6} mrad"));
        }
        if (FlipHorizontally) lines.Add("flipped horizontally");
        if (FlipVertically) lines.Add("flipped vertically");
        lines.Add(GeometryText(graphicsBox.ClientSize.Width, graphicsBox.ClientSize.Height, Resolution, convertDetectorToScreen(0, 0)));
        return lines;
    }

    /// <summary>270102Cl 追加: カメラ長・検出器の傾き・画素の大きさと、試料から検出器へ下ろした垂線の足の画素の位置</summary>
    private string GeometryText(int width, int height, double pixelSize, PointD foot) =>
        FormattableString.Invariant($"camera length {CameraLength2:g6} mm; {(IsBackLaue || BeamMode == BeamModes.PrecessionXray ? "" : FormattableString.Invariant($"detector tilt tau {Tau / Math.PI * 180:g6} deg, phi {Phi / Math.PI * 180:g6} deg; "))}{width} x {height} pixels of {pixelSize:g6} mm; foot of the perpendicular from the sample at pixel {foot.X:f1}, {foot.Y:f1}");

    /// <summary>270102Cl 追加: マクロの DifSim.RunInfo。今の条件で描き直して、図の条件を返す</summary>
    internal string GetRunInfo()
    {
        Draw();
        RefinePrecession();
        if (!LastDrawStatus.Completed || LastDrawStatus.LayerFailure != null)
            throw new InvalidOperationException($"RunInfo() has no result for the current conditions: {LastDrawStatus.LayerFailure ?? LastDrawStatus.Reason}");
        return string.Join("\r\n", DescribeFigure());
    }

    private void SaveCBEDasTiffToolStripMenuItem_Click(object sender, EventArgs e)
    {
        //var png = ((ToolStripItem)sender).Text.Contains("PNG"); // 261105Cl 変更前
        var png = sender == saveCBEDasPngToolStripMenuItem; // 261105Cl 変更 (作者決定 K5: 表示文字列で形式を判定しない (呼ばれるのは PNG と TIFF の 2 項目だけ))

        if (!CanSaveCbedDisks()) return; // 261220Ch
        using SaveFileDialog dlg = new() { Filter = png ? "*.png|*.png" : "*.tif|*.tif" };

        if (dlg.ShowDialog() == DialogResult.OK && CanSaveCbedDisks()) // 261220Ch
            TrySaveCbed(() => SaveCbedDisks(dlg.FileName[0..^4], png)); // 270102Cl 変更: 書く部分は SaveCbedDisks へ
    }

    /// <summary>270102Cl 追加 (メニューの処理から切り出し): CBED の円盤を、厚さと反射ごとのファイルに保存する</summary>
    /// <param name="name">ファイル名の前半 (拡張子なし)</param>
    private void SaveCbedDisks(string name, bool png)
    {
        var cbed = FormDiffractionSimulatorCBED; // 270102Cl 追加
        // 270102Cl 追加: 画素は入射方向の方向余弦 (x, y) の等間隔。角度の間隔は中心から離れるほど広がる
        var cosineStep = 2 * Math.Sin(cbed.CompletedAlphaMax) / (cbed.Disks[0].PixelSize.Width - 1);
        var step = FormattableString.Invariant($"pixels equally spaced by {cosineStep:g6} in the direction cosines of the incident beam (about {cosineStep * 1000:g6} mrad at the center of the disk)");
        for (int t = FormDiffractionSimulatorCBED.trackBarOutputThickness.Minimum; t <= FormDiffractionSimulatorCBED.trackBarOutputThickness.Maximum; t++)
        {
            FormDiffractionSimulatorCBED.trackBarOutputThickness.Value = t;
            //var thickness = FormDiffractionSimulatorCBED.ThicknessArray[t]; // 261105Cl 変更前: 今の入力欄の厚み (計算の後に範囲を変えるとファイル名の厚さが中身と違った)
            var thickness = FormDiffractionSimulatorCBED.CompletedThicknesses[t]; // 261105Cl 変更 (監査 D7): 計算した厚み
            foreach (var disk in FormDiffractionSimulatorCBED.Disks)
            {
                var info = $" ({thickness}nm_{disk.H}_{disk.K}_{disk.L})";
                var description = cbed.DescribeDisks(FormattableString.Invariant($"{disk.H} {disk.K} {disk.L} disk"), png, step); // 270102Cl 追加
                if (png)
                {
                    BitmapConverter.SetDescription(disk.Bitmap, description); // 270102Cl 追加
                    disk.Bitmap.Save(name + info + ".png", ImageFormat.Png);
                }
                else
                {
                    //Crystallography.Tiff.Writer(name + info + ".tif", disk.PBitmap.SrcValuesGray, 3, disk.PixelSize.Width);

                    //var src = disk.PBitmap.SrcValuesGray.Select(v => (float)v).ToArray(); // 270102Cl 変更前: 画面の γ を掛けた値だった
                    WriteFloatTiff(name + info + ".tif", [.. disk.PBitmap.SrcValuesGrayOriginal.Select(v => (float)v)], disk.PixelSize.Width, disk.PixelSize.Width, description); // 270102Cl 変更 (作者の決定): 計算した強度
                }
            }
        }
    }

    /// <summary>270102Cl 追加 (円盤ごとの保存と 1 枚に並べた保存の同じ処理をまとめた): 32 bit 浮動小数の TIFF を書く。書けなければ IOException</summary>
    private static void WriteFloatTiff(string path, float[] src, int width, int height, string description)
    {
        using var image = BitMiracle.LibTiff.Classic.Tiff.Open(path, "w") ?? throw new IOException($"The file could not be written: {path}");
        image.SetField(TiffTag.IMAGEWIDTH, width);
        image.SetField(TiffTag.IMAGELENGTH, height);
        image.SetField(TiffTag.SAMPLESPERPIXEL, 1);
        image.SetField(TiffTag.SAMPLEFORMAT, SampleFormat.IEEEFP);
        image.SetField(TiffTag.BITSPERSAMPLE, 32);
        image.SetField(TiffTag.ROWSPERSTRIP, width);
        //image.SetField(TiffTag.PLANARCONFIG, PlanarConfig.CONTIG);
        image.SetField(TiffTag.PHOTOMETRIC, Photometric.MINISBLACK);
        image.SetField(TiffTag.COMPRESSION, Compression.LZW);
        image.SetField(TiffTag.IMAGEDESCRIPTION, description);
        //image.SetField(TiffTag.FILLORDER, FillOrder.MSB2LSB);
        var buffer = new byte[width * sizeof(float)]; // 260402Cl ループ外に移動
        for (int i = 0; i < height; i++)
        {
            //var buffer = new byte[width * sizeof(float)]; // 260402Cl 変更前
            Buffer.BlockCopy(src, i * width * sizeof(float), buffer, 0, buffer.Length);
            if (!image.WriteScanline(buffer, i)) throw new IOException($"The file could not be written: {path}");
        }
    }

    /// <summary>270102Cl 追加: 円盤の TIFF・PNG の保存。書けなかったときは画面で知らせる</summary>
    private void TrySaveCbed(Action save)
    {
        try { save(); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Runtime.InteropServices.ExternalException)
        {
            MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>Collective image, TIFF</summary>
    private void AsCollectiveImageTiffFormatToolStripMenuItem_Click(object sender, EventArgs e)
    {
        // if (!FormDiffractionSimulatorCBED.Visible || FormDiffractionSimulatorCBED.Disks == null) return;
        if (!CanSaveCbedDisks()) return; // 261220Ch
        using SaveFileDialog dlg = new() { Filter = "*.tif|*.tif" };
        //if (dlg.ShowDialog() != DialogResult.OK || !CanSaveCbedDisks()) return; // 270102Cl 変更前 (2 行)
        //var name = dlg.FileName[0..^4];//拡張子を除去
        if (dlg.ShowDialog() == DialogResult.OK && CanSaveCbedDisks())
            TrySaveCbed(() => SaveCbedPattern(dlg.FileName[0..^4])); // 270102Cl 変更: 書く部分は SaveCbedPattern へ
    }

    /// <summary>270102Cl 追加 (メニューの処理から切り出し): CBED の円盤を 1 枚に並べた強度の画像 (TIFF) を、厚さごとに保存する</summary>
    /// <param name="name">ファイル名の前半 (拡張子なし)</param>
    private void SaveCbedPattern(string name)
    {
        for (int t = FormDiffractionSimulatorCBED.trackBarOutputThickness.Minimum; t <= FormDiffractionSimulatorCBED.trackBarOutputThickness.Maximum; t++)
        {
            FormDiffractionSimulatorCBED.trackBarOutputThickness.Value = t;
            //var thickness = FormDiffractionSimulatorCBED.ThicknessArray[t]; // 261105Cl 変更前
            var thickness = FormDiffractionSimulatorCBED.CompletedThicknesses[t]; // 261105Cl 変更 (監査 D7): 計算した厚み

            var disk0 = FormDiffractionSimulatorCBED.Disks.Where(d => d.Bitmap != null).First();
            var resolution = disk0.Size.Width / disk0.PixelSize.Width;//1ピクセル辺りの長さ (mm/pixel)

            //まず、作成する画像の縦横ピクセル数を決める
            var top_left = convertScreenToDetector(0, 0);
            var bottom_rihgt = convertScreenToDetector(graphicsBox.ClientSize.Width, graphicsBox.ClientSize.Height);
            // 261231Cl 変更前: 水平・垂直反転のとき、差が負になって例外になっていた
            //var width = (int)((bottom_rihgt.X - top_left.X) / resolution + 1);
            //var height = (int)((bottom_rihgt.Y - top_left.Y) / resolution + 1);
            //var width = (int)(Math.Abs(bottom_rihgt.X - top_left.X) / resolution + 1); // 261231Cl 変更: 反転していても検出器の座標の向きで書く (円盤ごとの保存と同じ) // 270102Cl 変更前 (2 行)
            //var height = (int)(Math.Abs(bottom_rihgt.Y - top_left.Y) / resolution + 1);
            double columns = Math.Floor(Math.Abs(bottom_rihgt.X - top_left.X) / resolution + 1), rows = Math.Floor(Math.Abs(bottom_rihgt.Y - top_left.Y) / resolution + 1); // 270102Cl 変更
            if (columns * rows > int.MaxValue / sizeof(float)) // 270102Cl 追加: 広い範囲を細かい円盤の画素で並べると、配列に入らない
                throw new IOException(FormattableString.Invariant($"The image would be {columns:f0} x {rows:f0} pixels, which is too large. Zoom in, or calculate the disks with a coarser angular resolution."));
            int width = (int)columns, height = (int)rows;
            //作成する画像の中心座標
            //var center = new PointD(-top_left.X, -top_left.Y) / resolution; // 261231Cl 変更前
            var center = new PointD(-Math.Min(top_left.X, bottom_rihgt.X), -Math.Min(top_left.Y, bottom_rihgt.Y)) / resolution; // 261231Cl 変更

            //画像の情報を格納する行列を作成
            var imageArray = new float[width * height];

            if (FormDiffractionSimulatorCBED.Visible && FormDiffractionSimulatorCBED.Disks != null)
                //foreach (var disk in FormDiffractionSimulatorCBED.Disks.Where(d => d.Bitmap != null)) // 270102Cl 変更前
                foreach (var disk in FormDiffractionSimulatorCBED.Disks.Where(d => d.Bitmap != null && Math.Abs(d.Center.X) + Math.Abs(d.Center.Y) < 1E6)) // 270102Cl 変更 (Draw と同じ)
                {
                    var diskCenterInPixel = new Point((int)(disk.Center.X / resolution + center.X + 0.5), (int)(disk.Center.Y / resolution + center.Y + 0.5));
                    var diskWidthInPixel = disk.PixelSize.Width;
                    var diskHeightInPixel = disk.PixelSize.Height;

                    //var src = disk.PBitmap.SrcValuesGray.Select(v => (float)v).ToArray(); // 270102Cl 変更前: 画面の γ を掛けた値だった
                    var src = disk.PBitmap.SrcValuesGrayOriginal.Select(v => (float)v).ToArray(); // 270102Cl 変更 (作者の決定): 計算した強度
                    for (int y = 0; y < diskHeightInPixel; y++)
                        for (int x = 0; x < diskWidthInPixel; x++)
                        {
                            var posX = diskCenterInPixel.X + x - diskWidthInPixel / 2;
                            var posY = diskCenterInPixel.Y + y - diskHeightInPixel / 2;
                            if ((uint)posX < (uint)width && (uint)posY < (uint)height && imageArray[posY * width + posX] == 0)
                                imageArray[posY * width + posX] = src[y * diskWidthInPixel + x];
                        }
                }


            var info = $" ({thickness}nm)";
            WriteFloatTiff(name + info + ".tif", imageArray, width, height, FormDiffractionSimulatorCBED.DescribeDisks("pattern", false, "0 outside the disks; " + GeometryText(width, height, resolution, center))); // 270102Cl 変更
        }


    }

    //private void SaveCBEDasMetafileToolStripMenuItem_Click(object sender, EventArgs e) => SaveOrCopyDetector(true, false); // 261105Cl 変更前 (3 行): CBED のメニューも検出器範囲の分岐に入り得た
    //private void CopyCBEDasImageToolStripMenuItem_Click(object sender, EventArgs e) => SaveOrCopyDetector(false, true);
    // private void SaveCBEDasMetafileToolStripMenuItem_Click(object sender, EventArgs e) => SaveOrCopyDetector(true, false, cbed: true); // 261105Cl
    // 261230Cl 変更前 (使われていない: このメニューの項目は Designer に無い)
    //private async void SaveCBEDasMetafileToolStripMenuItem_Click(object sender, EventArgs e) => await SaveOrCopyDetector(true, false, cbed: true); // 261105Cl // 261220Ch
    // private void CopyCBEDasImageToolStripMenuItem_Click(object sender, EventArgs e) => SaveOrCopyDetector(false, true, cbed: true); // 261105Cl
    private async void CopyCBEDasImageToolStripMenuItem_Click(object sender, EventArgs e) => await SaveOrCopyDetector(false, true, cbed: true); // 261105Cl // 261220Ch

    //private void copyCBEDasMetafileToolStripMenuItem_Click(object sender, EventArgs e) => SaveOrCopyDetector(false, false);
    //private void SaveCBEDasCollectiveImageToolStripMenuItem_Click(object sender, EventArgs e) => SaveOrCopyDetector(true, true); // 261105Cl 変更前
    // private void SaveCBEDasCollectiveImageToolStripMenuItem_Click(object sender, EventArgs e) => SaveOrCopyDetector(true, true, cbed: true); // 261105Cl
    private async void SaveCBEDasCollectiveImageToolStripMenuItem_Click(object sender, EventArgs e) => await SaveOrCopyDetector(true, true, cbed: true); // 261105Cl // 261220Ch

    // public void SaveOrCopy(bool save, bool isImage, bool drawOverlappedImage, string filename = "") // 261118Cl 変更前
    /// <param name="failOnDynamicalFailure">261118Cl 追加 (codex2 第 10 回): true なら描いた結果に動力学の計算の失敗 (<see cref="LastDynamicalFailure"/>) があるとき、
    /// 保存・コピーせずに <see cref="InvalidOperationException"/> を投げる (マクロ用。対話の操作では、保存は同じく止めて画面で知らせ、コピーは、図を描けなかったときだけ止める) (270102Cl 訂正)</param>
    // public void SaveOrCopy(bool save, bool isImage, bool drawOverlappedImage, string filename = "", bool failOnDynamicalFailure = false) // 261212Ch 変更前
    public void SaveOrCopy(bool save, bool isImage, bool drawOverlappedImage, string filename = "", bool failOnDynamicalFailure = false, bool tiff = false)
    {
        // 261212Ch 追加。TIFF と EMF も PNG と同じ描画の成否を保存前に確かめる。
        void Render(Graphics g)
        {
            Draw(g, true, drawOverlappedImage);
            // if (failOnDynamicalFailure && LastDrawStatus is { } status && (!status.Completed || status.LayerFailure != null))
            //if ((save || failOnDynamicalFailure) && LastDrawStatus is { } status && (!status.Completed || status.LayerFailure != null)) // 261220Ch // 270102Cl 変更前 (2 行): 描けなかった空の画像がクリップボードに入っていた
            //    throw new InvalidOperationException($"The image was not saved: {(status.Completed ? status.LayerFailure : status.Reason)}");
            if (LastDrawStatus is { } status && (!status.Completed || (save || failOnDynamicalFailure) && status.LayerFailure != null)) // 270102Cl 変更
                throw new InvalidOperationException($"The image was not {(save ? "saved" : "copied")}: {(status.Completed ? status.LayerFailure : status.Reason)}");
        }
        // 261220Ch: マクロには例外を返し、メニューからの保存なら画面で失敗を知らせる。
        var interactive = !failOnDynamicalFailure && string.IsNullOrEmpty(filename);
        try
        {
            if (save && FormDiffractionSimulatorCBED.IsRunningForCapture)
                throw new InvalidOperationException("Wait for the CBED calculation to finish before saving.");
            if (isImage)
            {
                //var bmp = new Bitmap(graphicsBox.ClientSize.Width, graphicsBox.ClientSize.Height); // 旧: 保存・永続コピー後も Bitmap が未解放
                using var bmp = new Bitmap(graphicsBox.ClientSize.Width, graphicsBox.ClientSize.Height); // (260715Ch)
                //var g = Graphics.FromImage(bmp); // (260611Ch) 旧: Graphics が未解放
                using (var g = Graphics.FromImage(bmp)) // (260611Ch) Bitmap は Clipboard に渡す場合があるため Graphics だけ先に解放
                    Render(g); // 261212Ch 旧 Draw(g, true, drawOverlappedImage);
                if (save) BitmapConverter.SetDescription(bmp, "ReciPro: " + RunConditions.ToAscii([.. DescribeFigure(drawOverlappedImage), $"ReciPro {Version.VersionAndDate}"])); // 270102Cl 追加: この描画の条件をファイルの説明に
                // if (failOnDynamicalFailure && LastDynamicalFailure is { } failure) // 261118Cl 追加 (codex2 第 10 回) // 261118Cl 変更前 (第 11 回: 保存する描画と失敗の印を付けた描画が同じとは限らなかった)
                //     throw new InvalidOperationException($"The image was not saved: {failure.Trim()}");
                // 261118Cl 変更 (codex2 第 11 回): この Bitmap を描いた Draw の結果で決める (描かなかった・今回の条件の結果を出せなかった層がある)
                // 261212Ch 上の Render に移した。
                if (save)
                {
                    if (filename == "")
                    {
                        //SaveFileDialog dlg = new() { Filter = "*.png|*.png" }; // 旧: ダイアログが未解放
                        using SaveFileDialog dlg = new() { Filter = tiff ? "*.tif|*.tif;*.tiff" : "*.png|*.png" }; // (260715Ch)
                        if (dlg.ShowDialog() != DialogResult.OK)
                            return; // (260715Ch) キャンセル後に空ファイル名を処理しない
                        filename = dlg.FileName;
                    }

                    //if (!filename.EndsWith(".png")) // 旧: 大文字拡張子を重複付加
                    // if (!filename.EndsWith(".png", StringComparison.OrdinalIgnoreCase)) // 261212Ch 変更前
                    if (!Directory.Exists(Path.GetDirectoryName(Path.GetFullPath(filename)))) // 270102Cl 追加: PNG は何も知らせずに終わっていた (マクロ)
                        throw new DirectoryNotFoundException($"The folder does not exist: {Path.GetDirectoryName(Path.GetFullPath(filename))}");
                    if (tiff)
                    {
                        if (!filename.EndsWith(".tif", StringComparison.OrdinalIgnoreCase) && !filename.EndsWith(".tiff", StringComparison.OrdinalIgnoreCase))
                            filename += ".tif";
                        bmp.Save(filename, ImageFormat.Tiff);
                        return;
                    }
                    if (!filename.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
                        filename += ".png";

                    //if (Path.Exists(Path.GetDirectoryName(filename))) // 旧: 相対ファイル名は DirectoryName が空になり保存されない
                    //if (Directory.Exists(Path.GetDirectoryName(Path.GetFullPath(filename)))) // (260715Ch) // 270102Cl 変更前
                    bmp.Save(filename, ImageFormat.Png);
                }
                else
                {
                    //Clipboard.SetDataObject(bmp); // 旧: Bitmap の寿命を Clipboard 任せにして未解放
                    Clipboard.SetDataObject(bmp, true); // (260715Ch) 永続コピー完了後に using で安全に解放
                }
            }
            else
            {
                // 260716Cl 旧: using Graphics grfx = CreateGraphics(); using MemoryStream ms = new(); ipHdc = grfx.GetHdc();
                //   try { mf = new Metafile(ms, ipHdc, EmfType.EmfPlusDual); } finally { grfx.ReleaseHdc(ipHdc); } using (mf) { Draw → 保存 or PutEnhMetafileOnClipboard }
                //   と HDC→Metafile 定型を自前実装していた (260715Ch)。同型が 3 箇所に複製されていたため
                //   ClipboardMetafileHelper.SaveOrCopyDrawingAsEnhMetafile へ集約し、ファイル名確定 (ダイアログ) を録画より先に行う (キャンセル時に無駄な録画をしない)。
                if (save)
                {
                    if (filename == "")
                    {
                        //SaveFileDialog dlg = new() { Filter = "*.emf|*.emf" }; // 旧: ダイアログが未解放、キャンセル後も空名で続行
                        //using SaveFileDialog dlg = new() { Filter = "*.emf|*.emf" }; // (260715Ch) // 261219Cl 変更前
                        //using SaveFileDialog dlg = new() { Filter = "EMF (*.emf)|*.emf|SVG (*.svg)|*.svg" }; // 261219Cl 変更: SVG も選べる (記録した EMF+ を変換する) // 261219Cl 変更前 (PDF を足す前)
                        using SaveFileDialog dlg = new() { Filter = ClipboardMetafileHelper.VectorFileFilter }; // 261219Cl 変更: SVG・PDF も選べる (記録した EMF+ を変換する)
                        if (dlg.ShowDialog() != DialogResult.OK)
                            return; // (260715Ch)
                        filename = dlg.FileName;
                    }
                    //if (filename.EndsWith(".emf")) filename += ".emf"; // 旧: 正しい拡張子に .emf を重複付加
                    //if (!filename.EndsWith(".emf", StringComparison.OrdinalIgnoreCase)) // (260715Ch) // 261219Cl 変更前
                    //if (!filename.EndsWith(".emf", StringComparison.OrdinalIgnoreCase) && !filename.EndsWith(".svg", StringComparison.OrdinalIgnoreCase)) // 261219Cl 変更: .svg はそのまま (SVG で書く) // 261219Cl 変更前 (PDF を足す前)
                    if (!ClipboardMetafileHelper.HasVectorExtension(filename)) // 261219Cl 変更: .svg・.pdf はそのまま (その形式で書く)
                        filename += ".emf";
                }
                // ClipboardMetafileHelper.SaveOrCopyDrawingAsEnhMetafile(this.Handle, g => Draw(g, true, drawOverlappedImage), save ? filename : ""); // 261212Ch 変更前
                ClipboardMetafileHelper.SaveOrCopyDrawingAsEnhMetafile(Handle, Render, save ? filename : "");
            }
        }
        catch (Exception ex) when (interactive && ex is InvalidOperationException or IOException or UnauthorizedAccessException or System.Runtime.InteropServices.ExternalException)
        {
            MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    //private void SaveOrCopyDetector(bool save, bool asImage, bool asTiff = false) // 261105Cl 変更前のシグネチャ
    /// <param name="cbed">261105Cl 追加: CBED のメニューから呼ぶときは true (検出器範囲の分岐に入れない)</param>
    // private void SaveOrCopyDetector(bool save, bool asImage, bool asTiff = false, bool cbed = false)
    private async Task SaveOrCopyDetector(bool save, bool asImage, bool asTiff = false, bool cbed = false, string filename = "") // 261220Ch
    {
        // 261220Ch: ダイアログの間に CBED が完了しても、描画停止中の値を復元しない。
        if (FormDiffractionSimulatorCBED.IsRunningForCapture)
        {
            MessageBox.Show(this, "Wait for the CBED calculation to finish.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        bool drawOverlappedImage;
        // 261105Cl 変更 (監査 C10): 重ね画像が無いと検出器範囲の Save/Copy は何もしなかった (メニューは検出器範囲の表示中なら出ている)。
        //  重ね画像が無ければ尋ねずに、シミュレーションだけを検出器の範囲・画素で出す
        //if (FormDiffractionSimulatorGeometry.ShowDetectorArea && FormDiffractionSimulatorGeometry.OverlappedImage != null) // 261105Cl 変更前
        //{
        //    drawOverlappedImage = MessageBox.Show("Include the overlapped image?", "Copy option", MessageBoxButtons.YesNo) == DialogResult.Yes;
        if (!cbed && FormDiffractionSimulatorGeometry.ShowDetectorArea) // 261105Cl
        {
            drawOverlappedImage = FormDiffractionSimulatorGeometry.OverlappedImage != null // 261105Cl
                && MessageBox.Show("Include the overlapped image?", "Copy option", MessageBoxButtons.YesNo) == DialogResult.Yes; // 261105Cl

            var originalSize = graphicsBox.Size;
            var originalResolution = Resolution;
            var originalFoot = new PointD(Foot.X, Foot.Y);
            var originalStringSize = trackBarStrSize.Value;
            var originalSkip = skipDrawing; // 261118Cl 追加 (codex2 第 14 回): Resolution の setter は描画の停止を外すので、元の状態を戻す

            var fdsg = FormDiffractionSimulatorGeometry;

            // 261118Cl 変更 (codex2 第 12・13 回): 最初に表示を変えるところから保護し、保存・コピーが例外で抜けても一時に変えた表示の設定
            //   (大きさ・解像度・足・文字の大きさ) を戻して、先に画面を再表示する (旧は画面が隠れたまま残りえた)
            try
            {
                graphicsBox.Visible = false;
                Resolution = fdsg.DetectorPixelSize;
                graphicsBox.ClientSize = new Size(fdsg.DetectorWidth, fdsg.DetectorHeight);
                Foot = new PointD((fdsg.FootX - fdsg.DetectorWidth / 2.0) * fdsg.DetectorPixelSize, (fdsg.FootY - fdsg.DetectorHeight / 2.0) * fdsg.DetectorPixelSize);

                int strSize = (int)(originalResolution / Resolution * originalStringSize);
                // 261230Cl 変更前
                //if (strSize > trackBarStrSize.Maximum)
                //    trackBarStrSize.Value = trackBarStrSize.Maximum;
                //else if (strSize < trackBarStrSize.Minimum)
                //    trackBarStrSize.Value = trackBarStrSize.Minimum;
                //else
                //    trackBarStrSize.Value = strSize;
                trackBarStrSize.Value = Math.Clamp(strSize, trackBarStrSize.Minimum, trackBarStrSize.Maximum); // 261230Cl 変更

                SetVector();
                // 261220Ch: 一時的な検出器の範囲で必要な反射が変わった場合は、保存する前にその範囲で計算する。
                if (toolStripButtonKikuchiLines.Checked && KikuchiDynamicalLayerFailure() != null)
                {
                    var wasEnabled = Enabled;
                    try
                    {
                        Enabled = false;
                        timerKikuchiDebounce.Stop();
                        await StartKikuchiCompute();
                    }
                    finally { if (!IsDisposed) Enabled = wasEnabled; }
                    if (IsDisposed) return;
                }
                SaveOrCopy(save, asImage, drawOverlappedImage, filename, tiff: asTiff);
            }
            finally
            {
                if (!IsDisposed) // 261220Ch
                {
                    graphicsBox.Visible = true; // 261118Cl 変更 (codex2 第 14 回): 先に再表示する (下の setter が描いて例外を出しても隠れたまま残らない)
                    graphicsBox.Size = originalSize;
                    Resolution = originalResolution;
                    trackBarStrSize.Value = originalStringSize;
                    Foot = originalFoot;
                    skipDrawing = originalSkip; // 261118Cl 追加 (codex2 第 14 回)
                    // graphicsBox.Visible = true; // 261118Cl 変更前 (上へ)
                    SetVector();
                    Draw();
                    graphicsBox.Refresh();
                }
            }
        }
        //else if (FormDiffractionSimulatorCBED.Visible && FormDiffractionSimulatorCBED.Disks != null) // 261105Cl 変更前
        else if (cbed && FormDiffractionSimulatorCBED.Visible && FormDiffractionSimulatorCBED.Disks != null) // 261105Cl
        {
            drawOverlappedImage = true;

            var originalSize = graphicsBox.Size;
            var originalResolution = Resolution;
            var originalFoot = new PointD(Foot.X, Foot.Y);
            var originalSkip = skipDrawing; // 261118Cl 追加 (codex2 第 14 回)
            // 270102Cl 追加 (下の try の中から移動): 円盤の画素の大きさで、画面と同じ範囲を描く
            var pixelSize = FormDiffractionSimulatorCBED.Disks[0].Size.Width / FormDiffractionSimulatorCBED.Disks[0].PixelSize.Width;
            double columns = Math.Max(1, Math.Floor(originalSize.Width * originalResolution / pixelSize)), rows = Math.Max(1, Math.Floor(originalSize.Height * originalResolution / pixelSize));
            if (columns * rows > 1 << 28)
            {
                MessageBox.Show(this, FormattableString.Invariant($"The image would be {columns:f0} x {rows:f0} pixels, which is too large. Zoom in, or calculate the disks with a coarser angular resolution."), Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try // 261118Cl 変更 (codex2 第 12・13 回): 最初に表示を変えるところから保護し、例外でも表示の設定を戻して先に再表示する
            {
                graphicsBox.Visible = false;
                //Resolution = FormDiffractionSimulatorCBED.ImagePixelSize; // 270102Cl 変更前
                Resolution = pixelSize; // 270102Cl 変更: 円盤の画素の大きさ

                //var coeff = originalResolution / Resolution; // 270102Cl 変更前 (2 行)
                //graphicsBox.ClientSize = new Size((int)(originalSize.Width * coeff), (int)(originalSize.Height * coeff));
                graphicsBox.ClientSize = new Size((int)columns, (int)rows); // 270102Cl 変更
                //Foot = new PointD(0, 0); // 270102Cl 変更前
                Foot = DirectSpotCenter; // 270102Cl 変更: 直接スポットを中心に (検出器の傾きが無ければ旧と同じ)
                SetVector(); // 270102Cl 追加: この範囲に入る反射 (菊池線・デバイ環) を作り直す

                SaveOrCopy(save, asImage, drawOverlappedImage, filename, tiff: asTiff); // 261220Ch
            }
            finally
            {
                graphicsBox.Visible = true; // 261118Cl 変更 (codex2 第 14 回): 先に再表示する
                graphicsBox.Size = originalSize;
                Resolution = originalResolution;
                Foot = originalFoot;
                skipDrawing = originalSkip; // 261118Cl 追加 (codex2 第 14 回)
                // graphicsBox.Visible = true; // 261118Cl 変更前 (上へ)
                SetVector();
                Draw();
                graphicsBox.Refresh();
            }
        }
    }

    #endregion

    #region テスト用コード
    private void Button1_Click(object sender, EventArgs e)
    {
        var step = 0.1;
        var range = 4;
        //-4シグマから+4シグマまで、0.1シグマステップで。

        var sum = new double[graphicsBox.ClientSize.Width * graphicsBox.ClientSize.Height];

        for (double s = -range; s <= range; s += step)
        {
            waveLengthControl.Energy = numericBoxAcc.Value + numericBoxAcc.Value * numericBoxDev.Value / 100.0 * s;

            //var bmp = new Bitmap(graphicsBox.ClientSize.Width, graphicsBox.ClientSize.Height); // (260611Ch) 旧: ループ内 Bitmap/Graphics が未解放
            using var bmp = new Bitmap(graphicsBox.ClientSize.Width, graphicsBox.ClientSize.Height); // (260611Ch)
            using var g = Graphics.FromImage(bmp); // (260611Ch)
            Draw(g, false, false);
            var gray = BitmapConverter.ToByteGray(bmp);

            //260717Cl 変更: Select+ToArray の一時配列を除き、画素不変の Gaussian 係数を先に計算して直接加算
            var coeff = step / Math.Sqrt(2.0 * Math.PI) * Math.Exp(-s * s / 2);
            for (int i = 0; i < sum.Length; i++)
                sum[i] += gray[i] * coeff;
        }
        var destBmp = BitmapConverter.FromArrayToBitmap([.. sum.Select(s => (byte)Math.Min(s, 255))], graphicsBox.ClientSize.Width, graphicsBox.ClientSize.Height);
        // graphicsBox.ClearGraphicsLayer(); // (260322Ch) GraphicBox2 仮名時点の説明
        graphicsBox.ClearGraphicsLayer(); // (260322Ch) GraphicBox へ切り替え後、以前の直接描画レイヤーが平均像へ重ならないようにする
        graphicsBox.Image = destBmp;
        Clipboard.SetDataObject(destBmp);

    }

    private void flowLayoutPanelAppearance_Paint(object sender, PaintEventArgs e)
    {

    }



    private void Button2_Click(object sender, EventArgs e)
    {
        if (radioButtonBeamParallel.Checked && radioButtonIntensityDynamical.Checked)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < 300; i++)
            {
                numericBoxThickness.Value = i;
                Draw();
                // var intensity = formMain.Crystal.Bethe.Beams[0].Psi.MagnitudeSquared(); // 261118Cl 変更前 (codex2 第 11 回: 失敗の後も前の結果を読んでいた)
                // if (MainCrystalDynamicalBeams is not { Length: > 0 } beams) break; // 261118Cl 変更: この厚さの計算が失敗したら止める // 261118Cl 変更前 (第 12 回)
                if (CurrentMainCrystalDynamicalBeams is not { Length: > 0 } beams) break; // 261118Cl 変更 (codex2 第 12 回): この厚さで計算した結果が無ければ (失敗・斑点を描かなかった) 止める
                var intensity = beams[0].Psi.MagnitudeSquared();

                sb.AppendLine($"{i}\t{intensity}");
            }

            Clipboard.SetDataObject(sb.ToString());

        }
    }

    #endregion

    #region ReciprocalSpaceの描画関連
    private void checkBoxReciprocalSpace_CheckedChanged(object sender, EventArgs e)
    {
        splitContainer1.Panel2Collapsed = !checkBoxReciprocalSpace.Checked;
    }

    private readonly System.Threading.Lock lockObj = new();
    private readonly List<GLObject> ewaldList = [];
    //private (double maxAngle, double ewaldRadius, bool Precession) beforeEwald = (0, 0, false); // 270102Cl 変更前
    private (double maxAngle, double ewaldRadius, bool Precession, int Argb) beforeEwald = (0, 0, false, 0); // 270102Cl 変更: 球の色を変えても作り直されなかった
    private void Draw3D()
    {
        var r = EwaldRadius;
        var ewaldCenter = new Vector3D(0, 0, r);


        if (glControl == null || splitContainer1.Panel2Collapsed) return;
        glControl.DeleteAllObjects();
        if (glControl.BackgroundColor != colorControl3D_Background.Color)
            glControl.BackgroundColor = colorControl3D_Background.Color;

        var glObjects = new List<GLObject>();

        var precession = radioButtonBeamPrecessionXray.Checked;

        List<Vector3D> gVector;

        gVector = [.. formMain.Crystal.VectorOfG];
        gVector.Sort((g1, g2) => g1.Length2.CompareTo(g2.Length2));

        var maxG = gVector.Count > 0 ? Math.Sqrt(gVector.Max(g => g.Length2)) * 0.75 : Math.PI / 4;

        var maxAngle = precession ? Math.Atan(maxG / r) : Math.Asin(maxG / 2 / r) * 2;

        var shift = precession ? new V3(0, 0, 0) : new V3(0, 0, -r * (1 - Math.Cos(maxAngle)) / 2);
        #region エワルド球の描画
        if (checkBox3D_EwaldSphere.Checked)
        {
            var ewald = (maxAngle, r, precession, colorControl3D_EwaldSphere.Color.ToArgb()); // 270102Cl 変更
            if (beforeEwald != ewald)
            {
                beforeEwald = ewald;
                ewaldList.Clear();
                int div1 = 45, div2 = 60;
                // var rot = ValueEnumerable.Range(0, div2 + 1).Select(n => Matrix3D.Rot(new V3(0, 0, 1), 2 * Math.PI * n / div2)).ToList(); // 261111Cl 変更前
                var rot = Enumerable.Range(0, div2 + 1).Select(n => Matrix3D.Rot(new V3(0, 0, 1), 2 * Math.PI * n / div2)).ToList(); // 261111Cl 変更: ZLinq を外したので標準 LINQ

                //X-ray precessionの時はsinではなくtanで計算することに注意
                // var sin = ValueEnumerable.Range(0, div1).Select(n => precession ? Math.Tan(maxAngle / div1 * n) : Math.Sin(maxAngle / div1 * n)).ToList(); // 261111Cl 変更前
                var sin = Enumerable.Range(0, div1).Select(n => precession ? Math.Tan(maxAngle / div1 * n) : Math.Sin(maxAngle / div1 * n)).ToList(); // 261111Cl 変更: ZLinq を外したので標準 LINQ
                //X-ray precessionの時はcosではなくすべて1として計算することに注意
                // var cos = ValueEnumerable.Range(0, div1).Select(n => precession ? 1 : Math.Cos(maxAngle / div1 * n)).ToList(); // 261111Cl 変更前
                var cos = Enumerable.Range(0, div1).Select(n => precession ? 1 : Math.Cos(maxAngle / div1 * n)).ToList(); // 261111Cl 変更: ZLinq を外したので標準 LINQ

                Parallel.For(1, div1, j =>
                {
                    var listObj = new List<GLObject>();
                    var mat = new Material(colorControl3D_EwaldSphere.Color, ((float)(div1 - j) / div1 + 0.3f) / 1.3f);
                    if (j % 5 == 0)
                        listObj.Add(new Disk(new V3(0, 0, r * (1 - cos[j])) + shift, new V3(0, 0, 1), r * sin[j], 1f, mat, DrawingMode.Edges, 90));

                    V3 v1 = new V3(r * sin[j - 1], 0, r * (1 - cos[j - 1])) + shift, v2 = new V3(r * sin[j], 0, r * (1 - cos[j])) + shift;
                    for (int i = 0; i < div2; i++)
                    {
                        V3 rot1V1 = rot[i] * v1, rot1V2 = rot[i] * v2;
                        if (j == 1)
                            listObj.Add(new Triangle(rot1V1, rot1V2, rot[i + 1] * v2, mat, DrawingMode.Surfaces));
                        else
                            listObj.Add(new Polygon([rot1V1, rot1V2, rot[i + 1] * v2, rot[i + 1] * v1], mat, DrawingMode.Surfaces));

                        if (i % 5 == 0)
                            listObj.Add(new Lines([rot1V1, rot1V2], 1f, mat));
                    }
                    lock (lockObj)
                        ewaldList.AddRange(listObj);
                });
            }
            glObjects.AddRange(ewaldList);
        }
        #endregion

        var spotRadius = numericBox3D_SpotRadius.Value;
        var matText = new Material(colorControl3D_lText.Color);

        #region 逆格子点の描画

        if (gVector.Count > 0)
        {
            var spotList = new List<Sphere>();
            var textList = new List<(string text, float fontSize, V3 position, double popout, bool whiteEdge, Material mat)>();

            var maxF = radioButtonIntensityExcitation.Checked ? 1 : gVector.Max(g => g.F.MagnitudeSquared());

            var thredshold = numericBoxReciprocalThreshold.Value * 0.01;
            spotList.Add(new Sphere(new V3(0, 0, 0) + shift, spotRadius, new Material(colorControl3D_Origin.Color, 1), DrawingMode.Surfaces));

            Color colNear = colorControl3D_SpotsNear.Color, colFar = colorControl3D_SpotsFar.Color;
            Color colScrewOrGlide = colorControlScrewGlide.Color, colLattice = colorControlForbiddenLattice.Color, colGeneral = colorControlNoCondition.Color;

            var transCoef = trackBar3D_Transparency.Value * trackBar3D_Transparency.Value;
            //260717Cl 変更: MaxDegreeOfParallelism=1 の Parallel.ForEach (実質逐次) を通常の foreach にし、不要になった lock と重複した BlendColor 判定を除去
            foreach (var g in gVector.Where(g => g.Length2 < maxG * maxG && (g.Flag1 || radioButtonIntensityExcitation.Checked)))
            {
                var vec = formMain.Crystal.RotationMatrix * g;
                double dev = precession ? Math.Abs(vec.Z) : Math.Abs((vec - ewaldCenter).Length - r);

                //スポット強度。励起誤差モードの時は、中心からの距離に比例。kinematicalモードの時は構造因子の二乗
                var F2 = radioButtonIntensityExcitation.Checked ? Math.Max(0.1, maxF * (1 - g.Length / maxG)) : g.F.MagnitudeSquared();
                if (F2 < maxF * thredshold || F2 == 0)
                    continue;

                var col = colFar;
                if (radioButtonIntensityExcitation.Checked)
                {
                    if (g.ExtinctionRule is null)//260605Cl 旧: g.Extinction.Length == 0
                        col = colGeneral;
                    else if (g.ExtinctionRule.Length == 1)//260605Cl 旧: g.Extinction[0].Length == 1
                    {
                        if (checkBoxExtinctionLattice.Checked)
                            continue;
                        col = colLattice;
                    }
                    else
                    {
                        if (checkBoxExtinctionAll.Checked)
                            continue;
                        col = colScrewOrGlide;
                    }
                }

                if (checkBox3D_EwaldSphere.Checked && dev < spotRadius)
                    col = Miscellaneous.BlendColor(colFar, colNear, dev / spotRadius);

                var trans = dev / spotRadius > 1 && checkBox3D_MakeSpotsTransparent.Checked ? Math.Min(1 - dev / r * transCoef / 100.0, 1.0) : 1.0;
                if (trans <= 0)
                    continue;

                var radius = Math.Pow(F2 / maxF, 1.0 / 3.0) * spotRadius; //逆格子点（構造因子の二乗の1/3状の半径）
                spotList.Add(new Sphere(vec.ToOpenTK() + shift, radius, new Material(col, trans), DrawingMode.Surfaces));

                if (checkBox3D_ShowIndices.Checked && dev < spotRadius)
                    //textList.Add((g.Text, 9f, vec.ToOpenTK() + shift, radius + 0.1, false, matText)); // 261105Cl 変更前 (監査 C23)
                    textList.Add((formMain.MillerBravaisActive ? FormMain.PlaneString(g.Index.h, g.Index.k, g.Index.l, true) : g.Text, 9f, vec.ToOpenTK() + shift, radius + 0.1, false, matText)); // 261105Cl
            }
            glObjects.AddRange(spotList);
            glObjects.AddRange(textList.Select(e => new TextObject(e.text, e.fontSize, e.position, e.popout, e.whiteEdge, e.mat, glControl)));
        }
        #endregion


        #region ガイドの描画
        if (checkBox3D_DirectionGuide.Checked)
        {
            glObjects.AddRange(
            [
                new Cylinder(new V3(0, 0, 0.5 + spotRadius) + shift, new V3(0, 0, 2), 0.075, new Material(colorControl3D_beamDirection.Color), DrawingMode.Surfaces),
                new Cone(new V3(0, 0, spotRadius) + shift, new V3(0, 0, 0.5), 0.2, new Material(colorControl3D_beamDirection.Color), DrawingMode.Surfaces),

                new Cylinder(new V3(0, 0, 0) + shift, new V3(0, 1.5, 0), 0.075, new Material(colorControl3D_topDirection.Color), DrawingMode.Surfaces),
                new Cone(new V3(0, 2, 0) + shift, new V3(0, -0.5, 0), 0.2, new Material(colorControl3D_topDirection.Color), DrawingMode.Surfaces),

                new Cylinder(new V3(0, 0, 0) + shift, new V3(1.5, 0, 0), 0.075, new Material(colorControl3D_rightDirection.Color), DrawingMode.Surfaces),
                new Cone(new V3(2, 0, 0) + shift, new V3(-0.5, 0, 0), 0.2, new Material(colorControl3D_rightDirection.Color), DrawingMode.Surfaces),
            ]);

            if (checkBox3D_ShowIndices.Checked)
                glObjects.AddRange(
                [
                    new TextObject("Beam", 10f, new V3(0, 0, 2.5 + spotRadius) + shift, 5, true, matText, glControl),
                    new TextObject("Top",10f, new V3(0, 2, 0) + shift, 5, true, matText, glControl),
                    new TextObject("Right",10f, new V3(2, 0, 0) + shift, 5, true, matText, glControl)
                ]);
        }
        #endregion

        glControl.AddObjects(glObjects);
        glControl.Refresh();
    }

    private void checkBoxShowEwaldSphere_CheckedChanged(object sender, EventArgs e) => Draw3D();

    private void buttonTopLeft_Click(object sender, EventArgs e)
    {
        var v = (sender as Button).Name switch
        {
            "buttonTopRight" => new Vector3DBase(-1, 1, 0),
            "buttonRight" => new Vector3DBase(0, 1, 0),
            "buttonBottomRight" => new Vector3DBase(1, 1, 0),
            "buttonBottom" => new Vector3DBase(1, 0, 0),
            "buttonBottomLeft" => new Vector3DBase(1, -1, 0),
            "buttonLeft" => new Vector3DBase(0, -1, 0),
            "buttonTopLeft" => new Vector3DBase(-1, -1, 0),
            "buttonTop" => new Vector3DBase(-1, 0, 0),
            "buttonClock" => new Vector3DBase(0, 0, -1),
            "buttonAntiClock" => new Vector3DBase(0, 0, 1),
            _ => new Vector3DBase(0, 0, 1)
        };
        var rot = Matrix3D.Rot(v, numericBoxStep.RadianValue);
        glControl.WorldMatrix *= new Matrix4d(rot.ToMatrix());
    }

    private void buttonResetAngle_Click(object sender, EventArgs e)
    {
        glControl.WorldMatrix = Matrix4d.Identity;
    }

    private void colorControlReciprocalBackground_ColorChanged(object sender, EventArgs e) => Draw3D();

    private void trackBar1_ValueChanged(object sender, EventArgs e) => Draw3D();

    private void numericBoxReciprocalThreshold_ValueChanged(object sender, EventArgs e) => Draw3D();

    private void numericBox3D_SpotRadius_ValueChanged(object sender, EventArgs e) => Draw3D();

    private void checkBox3D_ShowIndices_CheckedChanged(object sender, EventArgs e)
    {
        var swap = new Action<GLControlAlpha, GLControlAlpha>((g1, g2) =>
        {
            g1.ViewFrom = g2.ViewFrom;
            g1.ViewMatrix = g2.ViewMatrix;
            g1.WorldMatrix = g2.WorldMatrix;
            g1.ProjMatrix = g2.ProjMatrix;
            g1.LightPosition = g2.LightPosition;
            g1.ProjWidth = g2.ProjWidth;
            g1.ProjCenter = g2.ProjCenter;
            g1.ProjectionMode = g2.ProjectionMode;
        });

        // 261209Cl 追加 (issue #75): PPLL の部品は初めて要るときに作る (旧は Load で作っていた)。作れなければ ZSORT のまま続ける
        //if (!checkBox3D_ShowIndices.Checked && glControlPPLL == null) // 261209Cl 変更前
        if (!checkBox3D_ShowIndices.Checked && glControlPPLL == null && GLControlAlpha.PpllEnabled) // 261209Cl 変更 (codex2 の査読): PPLL を使えない (版・前の起動で落ちた) ときは作らず ZSORT のまま
            try
            {
                glControlPPLL = new GLControlAlpha(GLControlAlpha.FragShaders.PPLL)
                {
                    AllowMouseRotation = true,
                    AllowMouseScaling = true,
                    AllowMouseTranslating = true,
                    Name = "glControlAxes",
                    ProjectionMode = GLControlAlpha.ProjectionModes.Orhographic,
                    ProjWidth = 20,
                    NodeCoefficient = 2,
                    MaxHeight = 1440,
                    MaxWidth = 2560,
                    RotationMode = GLControlAlpha.RotationModes.Object,
                    Dock = DockStyle.Fill,
                    LightPosition = new V3(100, 100, 100),
                    BorderStyle = BorderStyle.Fixed3D,
                };
                if (glControlPPLL.Program < 1) // 261209Cl 追加 (codex2 の査読): GL の窓を用意できなかった部品は使わない (ZSORT のまま)
                    glControlPPLL = null;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"FormDiffractionSimulator: PPLL control could not be created, staying with ZSORT: {ex.Message}");
            }

        //var gNew = checkBox3D_ShowIndices.Checked ? glControlZsort : glControlPPLL; // 261209Cl 変更前 (2 行)
        //var gOld = checkBox3D_ShowIndices.Checked ? glControlPPLL : glControlZsort;
        var gNew = checkBox3D_ShowIndices.Checked || glControlPPLL == null ? glControlZsort : glControlPPLL; // 261209Cl 変更: PPLL を作れなかったときは ZSORT
        if (gNew == glControl) // 261209Cl 追加: 入れ替える相手が無い (PPLL を作れなかった後の切り替え)
        {
            Draw3D();
            return;
        }
        var gOld = glControl; // 261209Cl 変更: いま表示している方

        gOld.Visible = false;
        splitContainer1.Panel2.Controls.Remove(gOld);

        gNew.DeleteAllObjects();
        gOld.DeleteAllObjects();

        swap(gNew, gOld);

        glControl = gNew;
        splitContainer1.Panel2.Controls.Add(glControl);
        glControl.BringToFront();
        gNew.Visible = true;
        Draw3D();
    }
    #endregion

    #region 動画関連
    private void toolStripMenuItemSaveMovieReciprocalSpace_Click(object sender, EventArgs e)
    {

        formMain.FormMovie.Execute(glControl, this);
    }

    private void toolStripMenuItemSaveMovieDiffractionPattern_Click(object sender, EventArgs e)
    {
        var func = new Func<Bitmap>(() =>
        {
            var bmp = new Bitmap(graphicsBox.ClientSize.Width, graphicsBox.ClientSize.Height);
            //Draw(Graphics.FromImage(bmp), true, true); // (260611Ch) 旧: Graphics が未解放
            using var g = Graphics.FromImage(bmp); // (260611Ch)
            Draw(g, true, true);
            return bmp;
        });
        formMain.FormMovie.Execute(func, this);
    }
    #endregion

    #region 解像度
    private void radioButtonResoUnit_CheckedChanged(object sender, EventArgs e)
    {
        if (sender is RadioButton a && a.Checked)
        {
            var skip = skipDrawing; // 270101Cl 追加: 外側が止めている描画を、ここで再開しない
            skipDrawing = SkipEvent = true;

            var val = numericBoxResolution.Value;
            if (radioButtonResoUnitMilliMeter.Checked)
                numericBoxResolution.Value = CameraLength2 * Math.Tan(2 * Math.Asin(WaveLength * val / 2.0));
            else
                numericBoxResolution.Value = 2.0 * Math.Sin(Math.Atan(val / CameraLength2) / 2.0) / WaveLength;

            // SkipEvent = skipDrawing = false; // 270101Cl 変更前
            (SkipEvent, skipDrawing) = (false, skip); // 270101Cl 変更
        }
    }
    #endregion

    #region 水平/垂直反転、ネガ/ポジ
    private void checkBoxFlipHorizontally_CheckedChanged(object sender, EventArgs e)
    {
        SetVector();
        Draw();
    }

    private void checkBoxNegativeImage_CheckedChanged(object sender, EventArgs e)
    {
        colorControlBackGround.Inversion = colorControlNoCondition.Inversion = colorControlString.Inversion = colorControlExcessLine.Inversion =
            colorControlDeficientLine.Inversion = //260805Cl 追加: Deficient 色も反転連鎖に含める
            colorControlKikuchiLine.Inversion = //260806Cl 追加: 幾何線/運動学線の色も反転連鎖に含める (色コントロール分離に伴う)
            colorControlForbiddenLattice.Inversion = colorControlScrewGlide.Inversion = colorControlOrigin.Inversion = colorControlFoot.Inversion = // 261105Cl 追加 (監査 C21): 禁制反射 2 色・ダイレクトスポット・垂線の足・
            colorControlDebyeRing.Inversion = colorControlScale2Theta.Inversion = colorControlScaleAzimuth.Inversion = // 261105Cl デバイリング・目盛 2 色が反転せず、背景とともに反転した画面で他の色と食い違っていた
            checkBoxNegativeImage.Checked;
        SetVector();
        Draw();
    }
    #endregion

    private void buttonHolderSimulation_Click(object sender, EventArgs e)
    {
        FormDiffractionSimulatorHolder.Visible = true;
        System.Threading.Thread.Sleep(100);
        FormDiffractionSimulatorHolder.Draw();
    }

    /// <summary>メインウィンドウから回転行列が変更されたときに呼び出される。</summary>
    internal void RotationChanged()
    {
        Draw();
        if (FormDiffractionSimulatorHolder.Visible)
            FormDiffractionSimulatorHolder.RotationChanged();
    }

    public void UpdatePlaneIndices()
    {
        FormDiffractionBeamTable?.UpdatePlaneIndices(formMain.MillerBravaisActive); // (260426Ch)
        formPrecessionStepComparison?.UpdatePlaneIndices(); // 270102Cl 追加
        Draw();
    }

    //260807Cl /simplify 削除: 空の tabPageKikuchi_Click (Designer のダブルクリックで生まれた no-op)。
    //Designer 側の tabPageKikuchi.Click += も併せて削除した (片方だけ消すとビルドが通らない)
}

