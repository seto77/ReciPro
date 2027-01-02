#region using
using MathNet.Numerics;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
#endregion

namespace ReciPro;

public partial class FormDiffractionSimulatorCBED : FormBase
{
    #region フィールド、プロパティ

    public FormDiffractionSimulator FormDiffractionSimulator;

    public bool LACBED => radioButtonLACBED.Checked;

    private double Voltage => FormDiffractionSimulator.waveLengthControl.Energy;
    private Crystal Crystal => FormDiffractionSimulator.formMain.Crystal;

    // 260416Cl Division が変わらない限り結果は同じなのでキャッシュ化。
    // 以前は毎呼び出しで Parallel.For が走り、ProgressChanged ハンドラ内で 4 回も参照されるため UI スレッドが周期的にフリーズしていた。
    private int _divisionNumberCache = -1;
    private int _divisionNumberCacheKey = -1;

    public int DivisionNumber
    {
        get
        {
            int div = Division;
            if (_divisionNumberCacheKey == div)
                return _divisionNumberCache;

            double radius = div / 2.0;
            if (radius > 3000)
            {
                _divisionNumberCacheKey = div;
                _divisionNumberCache = -1;
                return -1;
            }
            double radius2 = radius * radius;
            int count = 0;
            Parallel.For(0, div, h =>
            {
                double pY = h - radius + 0.5, pY2 = pY * pY;
                for (int w = 0; w < div; w++)
                {
                    double pX = w - radius + 0.5;
                    if (pX * pX + pY2 <= radius2)
                        Interlocked.Increment(ref count);
                }
            });
            _divisionNumberCacheKey = div;
            _divisionNumberCache = count;
            return count;
        }
    }

    public double ResolutionInverse { get; set; }
    public double ResolutionReal { get; set; }

    public double AlphaMax => numericBoxAlphaMax.Value / 1000.0;

    public bool DrawGuideCircles => checkBoxDrawGuideCircles.Checked;
    public int MaxNumOfBloch => numericBoxMaxNumOfG.ValueInteger;

    public int Division => (int)Math.Ceiling(numericBoxAlphaMax.Value * 2 / numericBoxDiskResolution.Value);

    public double[] ThicknessArray
    {
        get
        {
            var thicknessArray = new List<double>();
            // for (double thickness = numericBoxWholeThicknessStart.Value; thickness <= numericBoxThicknessEnd.Value; thickness += numericBoxThicknessStep.Value)
            //     thicknessArray.Add(thickness); // 261212Ch 変更前
            // 261212Ch MCP と同じく十進で刻み、1 + 3 × 1.1 nm のような終点を落とさない。
            double start = numericBoxWholeThicknessStart.Value, end = numericBoxThicknessEnd.Value, step = numericBoxThicknessStep.Value;
            if (!(start >= 1 && start <= end && end <= 1000 && step is >= 1 and <= 1000)) return [];
            decimal last = ParameterSeries.AsDecimal(end), increment = ParameterSeries.AsDecimal(step);
            for (decimal t = ParameterSeries.AsDecimal(start); t <= last; t += increment)
                thicknessArray.Add((double)t);
            return thicknessArray.ToArray();
        }
    }

    //public double ImagePixelSize { get; set; } = 0; // 270102Cl 変更前: 円盤の大きさ (tan α) と少し食い違っていた。画素の大きさは Size / PixelSize で求める

    /// <summary>中心付近の1ピクセル当たりの角度(radian)</summary>
    //public double AngleResolution { get; set; } // 270102Cl 変更前
    public double AngleResolution => Vector3DBase.AngleBetVectors(completedDirections[completedDirections.Length / 2], completedDirections[completedDirections.Length / 2 + 1]); // 270102Cl 変更: 表示中の結果を計算したときの入射方向から


    public (int H, int K, int L, PointD Center, SizeD Size, Size PixelSize, PseudoBitmap PBitmap, Bitmap Bitmap)[] Disks;


    private Vector3DBase[] Directions;

    /// <summary>261105Cl 追加 (監査 #32・D7・D8): 計算中の run の Bethe (開始時の結晶のもの)・収束半角 (rad)・厚みの列。null = 計算していない。
    /// 計算中に主窓で結晶を替えても、Stop と完了の処理はこの run に対して行う (以前は Crystal.Bethe = 新しい結晶の Bethe に対して行っていた)</summary>
    private BetheMethod runningBethe;
    private BetheMethod.CbedRunInfo runningRun; // 261118Cl 追加 (単位 5): 受理された run (進捗の分母 = 円の中の方向の数)
    private double runningAlphaMax;
    private double[] runningThicknesses = [];

    /// <summary>261105Cl 追加 (監査 #32・D7・D8): 最後に完了した run の結果 (ディスク・入射方向・収束半角 (rad)・厚みの列)。表示・厚みの切り替え・保存はこれだけを見る。
    /// Bethe.Disks は Stop・例外のときに途中の状態 (振幅の無いディスク) で上書きされ、EBSD の計算でも上書きされるので見ない。
    /// 厚み・収束半角は計算したときの値で、計算の後に入力欄を変えても表示・ファイル名は変わらない</summary>
    private BetheMethod.CBED_Disk[][] completedDisks;
    /// <summary>261118Cl 追加 (codex2 第 6 回): 表示中の完了した CBED の結果のビーム (回折波の詳細の表に出す反射)。CBED は所有元の Beams (SAED の結果) を書かなくなったので、表はこれから作る</summary>
    public BetheMethod.Beam[] CompletedBeams { get; private set; }
    /// <summary>270102Cl 追加: 表示中の結果の計算の記録。まだ計算していなければ null</summary>
    internal RunInfo CompletedRun { get; private set; }
    /// <summary>270102Cl 追加: 表示中の円盤の厚さ (nm)</summary>
    internal double ShownThickness => CompletedThicknesses[trackBarOutputThickness.Value];
    /// <summary>270102Cl 追加: 表示中の厚さの円盤を保存するファイルに付ける文</summary>
    /// <param name="what">何の画像か</param>
    /// <param name="picture">true なら画素の値は表示の色、false なら計算した強度</param>
    /// <param name="geometry">画素の大きさなど</param>
    internal string DescribeDisks(string what, bool picture, string geometry) => "ReciPro: " + RunConditions.ToAscii([
        picture ? $"picture of the {what} (the pixel values are display colors, not intensities)" : $"intensity of the {what} (incident beam = 1{(CompletedRun.Conditions.Method == "CBED" ? ", the overlapping disks are added" : "")})",
        geometry, FormattableString.Invariant($"thickness {ShownThickness:g6} nm"), .. CompletedRun.Lines, $"ReciPro {Version.VersionAndDate}"]);
    /// <summary>270101Cl 追加: 表示中の結果の弱い回折波の補正 (on・off・not used と理由)。まだ計算していなければ空</summary>
    public string WeakBeamCorrection { get; private set; } = "";
    /// <summary>261118Cl 追加 (codex2 第 11 回): 最後の計算の失敗の文 (成功で null)。失敗の後も前の円盤を表示し続けるので、回折の画面のマクロの保存はこれを見る。
    /// 261118Cl 変更 (codex2 第 12 回): 最後の要求が成功で終わっていなければ理由 (計算中・取消・入力の拒否・失敗)。完了の通知では描画を再開する前に確定する</summary>
    public string LastRunFailure { get; private set; }
    /// <summary>261118Cl 追加 (codex2 第 13 回): 完了した run の条件 (<see cref="RunKey"/>)。今の条件と違えば、表示中の円盤は今の条件の結果ではない</summary>
    // private string completedRunKey, runningRunKey; // 261118Cl 変更前 (codex2 第 14 回: 鍵の結晶は RuntimeHelpers.GetHashCode で、別のインスタンスと衝突しうる)
    private (Crystal Crystal, string Key)? completedRunKey, runningRunKey;
    /// <summary>261118Cl 追加 (codex2 第 13 回): 表示中の円盤が今の条件で計算したものか (完了した run の条件と今の欄の条件が同じ)。
    /// 261118Cl 変更 (codex2 第 14 回): 結晶は参照の同一 (ReferenceEquals) で比べる</summary>
    public bool CompletedMatchesCurrent => completedRunKey is { } done && RunKey() is var now && ReferenceEquals(done.Crystal, now.Crystal) && done.Key == now.Key;
    /// <summary>261118Cl 追加 (codex2 第 16 回): 反射の表に出してよい CBED の反射と、出せないときの理由。最後の要求が成功で終わり (<see cref="LastRunFailure"/> が null)、
    /// かつ表示中の円盤が今の条件の結果のときだけ反射を返す (旧は条件だけを見て、同じ条件の再実行が失敗・取消した後も前の成功の反射を出した)。表の全部の入口がこれを使う</summary>
    public (BetheMethod.Beam[] Beams, string Reason) CurrentTableBeams =>
        LastRunFailure != null ? ([], $"The last CBED calculation did not succeed: {LastRunFailure}.")
        : completedRunKey == null ? ([], "The CBED calculation has not been run yet.") // 261118Cl 追加 (codex2 第 17 回): まだ一度も成功していない
        : !CompletedMatchesCurrent ? ([], "The CBED disks shown were computed for other conditions (run the CBED calculation again).")
        : (CompletedBeams, null);
    /// <summary>261118Cl 追加 (codex2 第 13 回): run の条件の鍵 (電圧・方位・N・収束角・分割・厚さ・LACBED・着衣の裾・候補の打ち切り方)。
    /// 261118Cl 変更 (codex2 第 14 回): 結晶の参照と組にし、文化に依らない数の書き方にし、表面・局所法線・非局所吸収・模型・倍率・境界の規則・解き方を足す</summary>
    private (Crystal Crystal, string Key) RunKey()
    {
        int legacyN = checkBoxDressedTail.Checked && legacyMaxNumOfG > 0 ? legacyMaxNumOfG : MaxNumOfBloch;
        var inv = System.Globalization.CultureInfo.InvariantCulture;
        var bethe = Crystal?.Bethe;
        return (Crystal, string.Join("|", Voltage.ToString("R", inv), Crystal?.RotationMatrix.Tuple.ToString(), legacyN, MaxNumOfBloch,
            AlphaMax.ToString("R", inv), Division, string.Join(";", (ThicknessArray ?? []).Select(t => t.ToString("R", inv))), LACBED, checkBoxDressedTail.Checked,
            BetheMethod.BeamCandidateCut, BetheMethod.BeamCandidateMultiplier, BetheMethod.BeamBoundaryTieMode, BetheMethod.ElasticIonModel, BetheMethod.AbsorptionElasticModel,
            BetheMethod.ElasticFactorTable, // 261128Cl 追加: 弾性の散乱因子の表も計算結果の鍵に
            Crystal?.StructureVersion, // 261129Cl 追加 (コード 8、codex2 第 13 回の B): 同じ結晶の参照のまま B・占有率などを書き換えたら別の条件 (計算中に書き換えた run の完了も今の結果にしない)
            // bethe?.Surface.Tuple.ToString(), bethe?.UseLocalSurfacePerBeamDirection, bethe?.UseNonLocalAbsorption, comboBoxSolver.Text)); // 261202Cl 変更前
            bethe?.Surface.Tuple.ToString(), bethe?.UseLocalSurfacePerBeamDirection, bethe?.UseNonLocalAbsorption, comboBoxSolver.Text,
            BetheMethod.AnisotropicAbsorption)); // 261202Cl 追加 (B1 の続き): 異方性の原子の吸収の形 (CBED も Tensor を使う。切り替えたら前の円盤を今の結果にしない)
    }
    private Vector3DBase[] completedDirections;
    private double completedAlphaMax;
    /// <summary>270102Cl 追加: 表示中の結果を計算した収束半角 (rad)</summary>
    internal double CompletedAlphaMax => completedAlphaMax;
    /// <summary>261105Cl 追加: 最後に完了した run の厚みの列 (nm)。trackBarOutputThickness の値はこの添字</summary>
    public double[] CompletedThicknesses { get; private set; } = [];

    private readonly Stopwatch sw1 = new();
    private readonly Stopwatch sw2 = new();

    private bool skipEvent { get; set; } = false;

    #endregion

    #region コンストラクタ、ロード、クローズ
    public FormDiffractionSimulatorCBED()
    {
        InitializeComponent();
        //HelpPage = "7-diffraction-simulator/4-cbed-simulation"; //260529Cl 追加 (旧: 実ページは 3-cbed-simulation、4- は x-ray-neutron)
        HelpPage = "7-diffraction-simulator/3-cbed-simulation"; //260623Cl: 実ページ名へ修正 (HelpCulture flip で 9 言語に 404 波及するため)
        NumericBoxDivision_ValueChanged(this, EventArgs.Empty);

        // 261203Cl 変更前 (MKL の provider の廃止で、選択肢は Auto / Eigenproblem / Matrix exponential の 3 つになった):
        ////260611Cl 追加: ARM64 には MKL ネイティブが存在しない (x86/x64 専用) ため、MKL の選択肢自体を出さない
        //if (System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture == System.Runtime.InteropServices.Architecture.Arm64)
        //    for (var i = comboBoxSolver.Items.Count - 1; i >= 0; i--)
        //        if ($"{comboBoxSolver.Items[i]}".Contains("MKL"))
        //            comboBoxSolver.Items.RemoveAt(i);
        //
        //if (!BetheMethod.EigenEnabled)
        //{
        //    //260611Cl 固定インデックスは ARM64 の MKL 項目除去後にずれるため、内容ベースの除去に変更
        //    for (var i = comboBoxSolver.Items.Count - 1; i >= 0; i--)
        //        if ($"{comboBoxSolver.Items[i]}".Contains("Eigen lib"))
        //            comboBoxSolver.Items.RemoveAt(i);
        //}
        // 261203Cl 変更: native が無いときは Auto だけを残す (残りの 2 つは native の解法。Auto は MathNet の managed の固有値問題で解く)
        if (!BetheMethod.EigenEnabled)
            while (comboBoxSolver.Items.Count > 1) comboBoxSolver.Items.RemoveAt(comboBoxSolver.Items.Count - 1);
        comboBoxSolver.SelectedIndex = 0;
        comboBoxScale.SelectedIndex = 0;
        comboBoxGradient.SelectedIndex = 0;
    }

    private void FormDiffractionSimulatorMultislice_FormClosing(object sender, FormClosingEventArgs e)
    {
        e.Cancel = true;
        //if (this.Visible && sender == this) // 261105Cl 変更前
        if (this.Visible && sender == this && e.CloseReason == CloseReason.UserClosing) // 261105Cl 変更: アプリの終了時には親のモードを切り替えない
            //FormDiffractionSimulator.radioButtonIntensityDynamical.Checked = true; // 261105Cl 変更前: 収束モードでは Dynamical はすでにチェックされているので何も起きず、× で閉じられなかった
            FormDiffractionSimulator.BeamMode = FormDiffractionSimulator.BeamModes.Parallel; // 261105Cl 変更 (監査 D20・C25): この窓は収束 (CBED) モードの操作パネルなので、× は平行ビームへ戻す (親のハンドラがこの窓を隠す)
    }
    #endregion

    #region 実行/停止ボタン
    // 261212Ch 追加。方向、厚さ、スレッド数を一括して設定する。画面の範囲を外れる値は丸めずに拒む。
    internal void ConfigureMacro(double convergenceMrad, double angularStepMrad, double thicknessNm, int beams,
        double endNm, double stepNm, int threads, bool lacbed, bool guideCircles)
    {
        if (runningBethe != null || macroRunning) throw new InvalidOperationException("CBED is already running.");
        if (double.IsNaN(endNm)) endNm = thicknessNm;
        if (!(convergenceMrad > 0 && convergenceMrad <= 100 && angularStepMrad >= 0.001 && angularStepMrad <= 100 &&
              Math.Ceiling(2 * convergenceMrad / angularStepMrad) is >= 2 and <= CbedGrid.MaxDivision))
            throw new ArgumentException("CBED requires a semi-angle in (0, 100] mrad, a step in [0.001, 100] mrad and 2 to 600 pixels across a disk.");
        if (beams is < 1 or > 2048 || threads is < 1 or > 128)
            throw new ArgumentException("CBED requires 1 to 2048 beams and 1 to 128 threads.");
        if (!(1 <= thicknessNm && thicknessNm <= endNm && endNm <= 1000 && stepNm is >= 1 and <= 1000))
            throw new ArgumentException("CBED requires 1 <= thicknessNm <= endNm <= 1000 and stepNm in [1, 1000].");
        // var intervals = (endNm - thicknessNm) / stepNm;
        // if (Math.Abs(intervals - Math.Round(intervals)) > 1e-9) // 261212Ch 変更前
        var intervals = (ParameterSeries.AsDecimal(endNm) - ParameterSeries.AsDecimal(thicknessNm)) / ParameterSeries.AsDecimal(stepNm);
        if (intervals != decimal.Truncate(intervals))
            throw new ArgumentException("stepNm must divide the thickness range.");
        numericBoxDiskResolution.Value = angularStepMrad;
        numericBoxAlphaMax.Value = convergenceMrad;
        numericBoxMaxNumOfG.Value = beams;
        if (checkBoxDressedTail.Checked) legacyMaxNumOfG = beams; // 270102Cl 追加: 弱い回折波の補正が使えず従来の方式に戻ったとき、前に画面で決めた本数でなく、指定した本数で計算する
        numericBoxWholeThicknessStart.Value = thicknessNm;
        numericBoxThicknessEnd.Value = endNm;
        numericBoxThicknessStep.Value = stepNm;
        numericBoxThread.Value = threads;
        checkBoxDrawGuideCircles.Checked = guideCircles;
        (lacbed ? radioButtonLACBED : radioButtonCBED).Checked = true;
        var thicknesses = ThicknessArray;
        if (numericBoxAlphaMax.Value != convergenceMrad || numericBoxDiskResolution.Value != angularStepMrad ||
            thicknesses.Length != (int)Math.Round(intervals) + 1 || Math.Abs(thicknesses[^1] - endNm) > 1e-8)
            throw new ArgumentException("The CBED controls cannot represent the requested angles or thickness series.");
    }

    /// <summary>270102Cl 追加: マクロが強度を読む円盤 [厚さ][円盤] (LACBED は 000 の 1 枚)。今の条件で最後まで計算したものだけ</summary>
    internal BetheMethod.CBED_Disk[][] DisksForMacro => Visible && CurrentTableBeams.Reason == null ? completedDisks : throw new InvalidOperationException("Run SimulateCBED first with the current settings, and read the results before the CBED window is closed or the beam is changed.");

    bool macroRunning;
    // 261212Ch 追加。画面の実行ボタンと同じ経路。完了・途中停止の通知は UI スレッドで処理する。
    internal int RunMacro()
    {
        if (runningBethe != null || macroRunning) throw new InvalidOperationException("CBED is already running.");
        if (Crystal == null) throw new InvalidOperationException("Select a crystal first.");
        if (Division is < 2 or > CbedGrid.MaxDivision || ThicknessArray.Length == 0 ||
            CbedGrid.AmplitudeBytes(MaxNumOfBloch, ThicknessArray.Length, DivisionNumber, Division) > CbedGrid.MaxAmplitudeBytes)
            throw new ArgumentException("CBED needs 2 to 600 pixels across a disk, at least one thickness and at most 2 GiB of amplitudes.");
        // 261212Ch 追加。完了通知とマクロ復帰の間に別の実行を受け付けない。Stop はそのまま使える。
        var enabled = buttonSimulate.Enabled;
        buttonSimulate.Enabled = false;
        macroRunning = true;
        try
        {
            buttonSimulate_Click(buttonSimulate, EventArgs.Empty);
            while (runningBethe != null)
            {
                Application.DoEvents();
                Thread.Sleep(10);
            }
            if (!Visible || !FormDiffractionSimulator.Visible || FormDiffractionSimulator.BeamMode != FormDiffractionSimulator.BeamModes.Convergence)
                throw new InvalidOperationException("The CBED window or beam mode changed during calculation.");
            if (CurrentTableBeams.Reason is { } reason) throw new InvalidOperationException(reason);
            trackBarOutputThickness.Value = 0;
            return CompletedThicknesses.Length;
        }
        finally { macroRunning = false; buttonSimulate.Enabled = enabled; }
    }

    private void buttonSimulate_Click(object sender, EventArgs e)
    {
        // 261225Cl 追加: 原子が重なって占有率の和が 1 を超える結晶は、続けるかを尋ねる (マクロでは出さない)
        if (!macroRunning && runningBethe == null && !OverfilledSites.Confirm(Crystal, (text, caption) => MessageBox.Show(this, text, caption, MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK)) return;
        //if (Crystal.Bethe.IsCBED_Busy) return; // 261105Cl 変更前
        //if (runningBethe != null || Crystal.Bethe.IsCBED_Busy) return; // 261105Cl 変更: 別の結晶の Bethe で計算中のときも二重に始めない // 261118Cl 変更前
        // 261118Cl 変更 (単位 5): 計算中・止めている途中は、黙って捨てずに理由を出す
        toolStripStatusLabel1.ToolTipText = ""; // 261221Ch 追加: 実行中や失敗時に前回の対称・吸収を表示しない。
        if (runningBethe != null || Crystal.Bethe.IsCBED_Busy)
        {
            toolStripStatusLabel2.Text = runningBethe != null && !buttonStop.Visible ? "Stopping...  " : "Busy:  ";
            toolStripStatusLabel1.Text = "the previous CBED calculation has not finished yet.";
            if (runningBethe == null) LastRunFailure = "a CBED calculation of another window is using this crystal"; // 261118Cl 追加 (codex2 第 14 回): 別の画面の計算中の拒否も今回の結果なしとして残す (自分の計算中なら「計算中」のまま)
            return;
        }
        // if (Division < 2) { toolStripStatusLabel2.Text = "Failed:  "; toolStripStatusLabel1.Text = "the disk resolution is too coarse for the convergence angle (fewer than 2 pixels across)."; return; } // 261118Cl 追加: 1 画素では方向が NaN になる // 261118Cl 変更前 (第 12 回)
        if (Division < 2) { toolStripStatusLabel2.Text = "Failed:  "; toolStripStatusLabel1.Text = LastRunFailure = "the disk resolution is too coarse for the convergence angle (fewer than 2 pixels across)."; return; } // 261118Cl 変更 (codex2 第 12 回): 拒否も今回の結果が無いとして残す

        LastRunFailure = "the CBED calculation is running"; // 261118Cl 追加 (codex2 第 12 回)
        runningRunKey = RunKey(); // 261118Cl 追加 (codex2 第 13 回)
        // 261118Cl 変更 (codex2 第 14 回): 準備 (描画の停止・購読・方向の配列) の例外も下の catch で戻す (旧は try の前で、「計算中」と描画の停止が残った)
        try { // 字下げは変えない (この try は下の RunCBED の後の catch まで)
        buttonStop.Visible = true;
        sw2.Reset();
        sw1.Restart();
        FormDiffractionSimulator.SkipDrawing = true;
        //Crystal.Bethe.CBED_Completed += Bethe_CbedCompleted; // 261105Cl 変更前
        //Crystal.Bethe.CBED_ProgressChanged += Bethe_CbedProgressChanged;
        runningBethe = Crystal.Bethe; // 261105Cl 追加 (監査 #32)
        runningAlphaMax = AlphaMax; // 261105Cl 追加 (監査 D7)
        runningThicknesses = ThicknessArray; // 261105Cl 追加 (監査 D7)
        runningBethe.CBED_Completed += Bethe_CbedCompleted; // 261105Cl 変更
        runningBethe.CBED_ProgressChanged += Bethe_CbedProgressChanged; // 261105Cl 変更

        //ローテーション配列を作る //一辺が2.の正方形の中に一辺1/Nのピクセルを詰め込み、中心ピクセルが、円の中心とちょうど一致するような問題を考える
        //260717Cl 変更: List+spread を固定長配列の直接構築に (要素数 = Division² で既知)
        /* 261212Ch 変更前。共通の CbedGrid に移動
        var radius = Division / 2.0;
        Directions = new Vector3DBase[Division * Division];
        for (int h = 0; h < Division; h++)
            for (int w = 0; w < Division; w++)
            {
                var x = (w - radius + 0.5) / (radius - 0.5) * Math.Sin(AlphaMax);
                var y = -(h - radius + 0.5) / (radius - 0.5) * Math.Sin(AlphaMax);//結晶の座標系は、X軸が右、Y軸が上、Z軸が手前なのでYを反転
                Directions[h * Division + w] = new Vector3DBase(x, y, -Math.Sqrt(1 - x * x - y * y));
            }
        */
        Directions = CbedGrid.Directions(Division, AlphaMax);
        // 261203Cl 変更前 (項目の文字列で選んでいた。Auto は else の枝で MtxExp_Eigen になり、native が無ければ RunCBED の中で Auto と同じ扱いになった):
        //BetheMethod.Solver solver;
        //if (comboBoxSolver.Text.Contains("Eigenproblem"))
        //    solver = comboBoxSolver.Text.Contains("MKL") ? BetheMethod.Solver.Eigen_MKL : BetheMethod.Solver.Eigen_Eigen;
        //else
        //    solver = comboBoxSolver.Text.Contains("MKL") ? BetheMethod.Solver.MtxExp_MKL : BetheMethod.Solver.MtxExp_Eigen;
        // 261203Cl 変更: 項目の順で選ぶ (0 = Auto、1 = 固有値問題、2 = 行列指数。項目の名前は言語ごとに訳すので、文字列では選ばない)
        var solver = comboBoxSolver.SelectedIndex switch { 1 => BetheMethod.Solver.Eigen_Eigen, 2 => BetheMethod.Solver.MtxExp_Eigen, _ => BetheMethod.Solver.Auto };
        // 261212Ch 追加。Auto は核で全 CPU を指定するため、マクロでは同じ解法を明示し threads を守る。
        if (macroRunning && solver == BetheMethod.Solver.Auto)
            solver = BetheMethod.EigenEnabled ? BetheMethod.Solver.MtxExp_Eigen : BetheMethod.Solver.Eigen_MKL;

        // 261110Cl 追加: ビーム選択の方式。新方式では「回折波の数」の欄 = E1 の基準の本数 N (既定 300、遅い反射の繰り上げで明示は増える)
        // runningBethe.CbedBeamSelection = checkBoxDressedTail.Checked ? BetheMethod.CbedBeamSelectionMethod.DressedTail : BetheMethod.CbedBeamSelectionMethod.Legacy; // 261118Cl 変更前 (3 行。所有元に残り続けた)
        // if (checkBoxDressedTail.Checked)
        //     runningBethe.CbedDressedTail = BetheMethod.CbedDressedTailDefaults with { N = MaxNumOfBloch };
        // 261118Cl 変更 (単位 5): 方式と着衣の設定は RunCBED の引数で、この run にだけ渡す
        var beamSelection = checkBoxDressedTail.Checked ? BetheMethod.CbedBeamSelectionMethod.DressedTail : BetheMethod.CbedBeamSelectionMethod.Legacy;
        var dressedTail = checkBoxDressedTail.Checked ? BetheMethod.CbedDressedTailDefaults with { N = MaxNumOfBloch } : null;

        //Crystal.Bethe.RunCBED(MaxNumOfBloch, Voltage, Crystal.RotationMatrix, ThicknessArray, Directions, LACBED, solver, numericBoxThread.ValueInteger); // 261105Cl 変更前
        // runningBethe.RunCBED(MaxNumOfBloch, Voltage, Crystal.RotationMatrix, runningThicknesses, Directions, LACBED, solver, numericBoxThread.ValueInteger); // 261105Cl 変更 // 261110Cl 変更前
        // 261110Cl 変更 (codex2 第 37 回): 新方式では欄の値は新方式の N。従来へ戻るときの最大の Bloch 波の数は、覚えている従来の値 (切り替える前の欄の値)
        int legacyN = checkBoxDressedTail.Checked && legacyMaxNumOfG > 0 ? legacyMaxNumOfG : MaxNumOfBloch;
        // runningBethe.RunCBED(legacyN, Voltage, Crystal.RotationMatrix, runningThicknesses, Directions, LACBED, solver, numericBoxThread.ValueInteger); // 261118Cl 変更前
        // try // 261118Cl 変更 (単位 5): 受理されなかった (入力の検査・二重起動) ときは、始めた状態を戻して理由を出す // 261118Cl 変更前 (第 14 回: try を準備の前へ移した)
        {
            runningRun = runningBethe.RunCBED(legacyN, Voltage, Crystal.RotationMatrix, runningThicknesses, Directions, LACBED, solver, numericBoxThread.ValueInteger,
                beamSelection: beamSelection, dressedTail: dressedTail);
        }
        }
        // catch (Exception ex) when (ex is ArgumentException or InvalidOperationException) // 261118Cl 変更前 (1 時間より前の版)
        catch (Exception ex) // 261118Cl 変更 (レビュー): どの例外でも UI を戻す (固まった状態で別の run の結果を取り込まない)
        {
            if (runningBethe != null) // 261118Cl 変更 (codex2 第 14 回): 準備の途中 (購読の前) の例外もここへ来る
            {
                runningBethe.CBED_Completed -= Bethe_CbedCompleted;
                runningBethe.CBED_ProgressChanged -= Bethe_CbedProgressChanged;
            }
            runningBethe = null; runningRun = null;
            LastRunFailure = ex.Message; // 261118Cl 追加 (codex2 第 13 回): 描画を再開する前に、起動できなかった理由を残す (旧は「計算中」のままだった)
            FormDiffractionSimulator.SkipDrawing = false;
            buttonStop.Visible = false;
            toolStripStatusLabel2.Text = "Failed:  ";
            toolStripStatusLabel1.Text = ex.Message;
        }
    }
    /// <summary>261128Cl 追加: --capture 用。厚み 1 つ・回折波の数を指定して計算を始める (Simulate ボタンと同じ)</summary>
    internal void RunForCapture(double thickness, int beams)
    {
        numericBoxWholeThicknessStart.Value = thickness;
        numericBoxThicknessEnd.Value = thickness;
        numericBoxMaxNumOfG.Value = beams;
        checkBoxDrawGuideCircles.Checked = false; // 見本の図では円盤の縁の黄色い線を描かない
        trackBarGamma.Value = 500; // 外側の円盤を持ち上げる (中心から 20 mm 先で約 3 倍)
        buttonSimulate_Click(buttonSimulate, EventArgs.Empty);
    }

    /// <summary>261128Cl 追加: --capture 用。計算中か (完了の通知で runningBethe が null に戻る)</summary>
    internal bool IsRunningForCapture => runningBethe != null;

    private void buttonStop_Click(object sender, EventArgs e)
    {
        //Crystal.Bethe.CancelCBED(); // 261105Cl 変更前
        runningBethe?.CancelCBED(); // 261105Cl 変更 (監査 #32): 計算を始めた結晶の Bethe を止める
        if (runningBethe != null) { stopping = true; toolStripStatusLabel2.Text = "Stopping...  "; toolStripStatusLabel1.Text = "waiting for the current step to finish."; } // 261118Cl 追加 (単位 5): 止まるまでの間を見せる
        //buttonSimulate.Text = "Simulate"; // 260520Cl: Execute→Simulate (用語統一) // 261105Cl 削除 (監査 D23): 計算中に文言を変えていないのに、英語の "Simulate" で上書きして ja などの訳 (「開始」) を消していた
        buttonStop.Visible = false;
    }
    #endregion

    #region BackgroundWorkerからのProgressChanged, Completed

    private bool skipProgressChangedEvent = false;
    private bool stopping; // 261118Cl 追加 (レビュー): Stop を押した後は進捗で「Stopping...」を上書きしない

    private void Bethe_CbedProgressChanged(object sender, ProgressChangedEventArgs e)
    {
        if (skipProgressChangedEvent) return;
        if (stopping) return; // 261118Cl 追加 (レビュー)

        skipProgressChangedEvent = true;

        var current = e.ProgressPercentage;
        var message = (string)e.UserState;
        if (message.StartsWith("Compiling disks", StringComparison.Ordinal))
        {
            if (sw1.IsRunning)
            {
                sw1.Stop();
                sw2.Restart();
            }
            var sec = sw2.ElapsedMilliseconds / 1000.0;
            var totalsec = sec + sw1.ElapsedMilliseconds / 1000.0;
            toolStripProgressBar.Value = current / 10;
            toolStripStatusLabel2.Text = "Compiling disks:";
            toolStripStatusLabel1.Text = $"Elapsed time : {totalsec:f2} s,  ";
            toolStripStatusLabel1.Text += $"{current / 10.0:f1} % completed,  wait for more {sec * (1000 - current) / current:f2} s";
        }
        else
        {
            var sec = sw1.ElapsedMilliseconds / 1000.0;
            var total = runningRun?.ValidDirectionCount ?? DivisionNumber; // 261118Cl 変更 (単位 5): 分母はこの run の円の中の方向の数 (計算中に欄を変えてもずれない)
            if (total <= 0 || current <= 0) { skipProgressChangedEvent = false; return; }
            // var progress = (int)(100.0 * current / DivisionNumber); // 261118Cl 変更前 (DivisionNumber → total、以下 4 か所)
            var progress = (int)(100.0 * current / total);
            if (progress <= 100)
                toolStripProgressBar.Value = progress;
            toolStripStatusLabel2.Text = message;
            toolStripStatusLabel1.Text = $"Elapsed time : {sec:f2} s,  time/pixel: ";
            toolStripStatusLabel1.Text += sec / current > 0.9 ? $"{sec / current:f2} s,  " : $"{sec / current * 1000:f2} ms, ";
            toolStripStatusLabel1.Text += $"{100.0 * current / total:f1} % completed,  wait for {sec * (total - current) / current:f2} s";
        }
        // 260428Cl Application.DoEvents() を削除 (BackgroundWorker の ProgressChanged は UI スレッドで動作するため不要)
        skipProgressChangedEvent = false;
    }

    private void Bethe_CbedCompleted(object sender, RunWorkerCompletedEventArgs e)
    {
        buttonStop.Visible = false;
        // 261118Cl 追加 (codex2 第 12 回): 描画を再開する前に、この run の結果の有無を確定する (下の SkipDrawing = false が描き直す)
        // LastRunFailure = e.Error != null ? e.Error.Message : e.Cancelled || e.Result is not BetheMethod.CbedSimulationResult ? "the CBED calculation was cancelled" : null; // 261118Cl 変更前 (codex2 第 13 回)
        // 261118Cl 変更 (codex2 第 13 回): 成功は新しい円盤と画像を公開してから確定する (旧は先に成功の印を付け、下の SkipDrawing = false の再描画が前の円盤を成功として描いた)
        LastRunFailure = e.Error != null ? e.Error.Message : e.Cancelled || e.Result is not BetheMethod.CbedSimulationResult ? "the CBED calculation was cancelled" : "the CBED result is being published";
        FormDiffractionSimulator.SkipDrawing = false;
        //Crystal.Bethe.CBED_Completed -= Bethe_CbedCompleted; // 261105Cl 変更前
        //Crystal.Bethe.CBED_ProgressChanged -= Bethe_CbedProgressChanged;
        var bethe = runningBethe; // 261105Cl 変更 (監査 #32): 計算を始めた結晶の Bethe から外す
        var run = runningRun; // 261118Cl 追加 (単位 5)
        stopping = false; // 261118Cl 追加 (レビュー)
        runningBethe = null; runningRun = null;
        bethe.CBED_Completed -= Bethe_CbedCompleted;
        bethe.CBED_ProgressChanged -= Bethe_CbedProgressChanged;
        sw1.Stop(); // 261105Cl 追加: Bloch の段階で中止・例外になったとき、経過時間が流れ続けないように
        sw2.Stop();
        var sec1 = sw1.ElapsedMilliseconds / 1000.0;
        var sec2 = sw2.ElapsedMilliseconds / 1000.0;

        // 261105Cl 追加 (監査 D8): 計算中の例外 (e.Error) を成功 (「100% completed!」) として扱い、途中のディスクで画像を作っていた。
        //   前回の結果 (completedDisks) はそのまま残す
        if (e.Error != null)
        {
            toolStripStatusLabel2.Text = "Failed:  ";
            toolStripStatusLabel1.Text = $"Time elapsed: {sec1 + sec2:f2} s,  {e.Error.Message}";
            groupBoxOutput.Enabled = completedDisks != null;
            // LastRunFailure = e.Error.Message; // 261118Cl 追加 (codex2 第 11 回): 表示している円盤は前の計算のもの // 261118Cl 変更前 (第 12 回: 冒頭で確定する)
        }
        //if (!e.Cancelled) // 261105Cl 変更前
        // else if (!e.Cancelled) // 261105Cl 変更 // 261118Cl 変更前
        else if (!e.Cancelled && e.Result is BetheMethod.CbedSimulationResult result) // 261118Cl 変更 (単位 5): 結果はこの run の e.Result から読む (所有元のプロパティは、通知の中の描画で SAED などが書き換えうる)
        {
            // 261105Cl 追加 (監査 #32・D7): 完了した run だけを結果として公開する。厚みの選択の範囲も、計算した厚みの列に合わせる
            // completedDisks = bethe.Disks; // 261118Cl 変更前
            completedDisks = result.Disks;
            CompletedBeams = result.Beams; // 261118Cl 追加 (codex2 第 6 回)
            CompletedRun = result.Run; // 270102Cl 追加
            // LastRunFailure = null; // 261118Cl 追加 (codex2 第 11 回) // 261118Cl 変更前 (第 12 回: 冒頭で確定する)
            completedDirections = Directions;
            completedAlphaMax = runningAlphaMax;
            CompletedThicknesses = runningThicknesses;
            skipEvent = true; // ここでは画像を作らない (下の generateImage で 1 回だけ作る)
            trackBarOutputThickness.Maximum = Math.Max(0, CompletedThicknesses.Length - 1);
            trackBarOutputThickness.Value = Math.Min(trackBarOutputThickness.Value, trackBarOutputThickness.Maximum);
            skipEvent = false;
            if (CompletedThicknesses.Length > 0)
                textBoxThickness.Text = CompletedThicknesses[trackBarOutputThickness.Value].ToString();

            toolStripStatusLabel2.Text = "100% completed!  ";
            toolStripStatusLabel1.Text = $"Total time: {sec1 + sec2:f2} s   ";
            toolStripStatusLabel1.Text += $"Bloch problem: {sec1:f2} s (";
            // toolStripStatusLabel1.Text += sec1 / DivisionNumber > 1 ? $"{sec1 / DivisionNumber:f2} s " : $"{sec1 / DivisionNumber * 1000:f2} ms "; // 261118Cl 変更前
            int nPix = Math.Max(1, result.ValidDirectionCount); // 261118Cl 変更 (単位 5): この run の方向の数
            toolStripStatusLabel1.Text += sec1 / nPix > 1 ? $"{sec1 / nPix:f2} s " : $"{sec1 / nPix * 1000:f2} ms ";
            toolStripStatusLabel1.Text += $"/pixel).   Compiling disks: {sec2:f2} s"; // 260520Cl: typo fix (pixes → pixel)
            // 261110Cl 追加: ビーム選択の方式 (新方式を要求して従来へ戻ったら理由も)。内訳はステータスの説明に
            // 261118Cl 変更 (単位 5): 方式・ビーム数・理由・内訳・対称はこの run の結果から (旧は所有元の bethe.* を読んだ。以下 5 行の変更前は bethe.CbedBeamSelectionUsed・bethe.Beams.Length・bethe.CbedBeamSelection・bethe.CbedBeamSelectionFallbackReason・bethe.CbedBeamSelectionDetail・bethe.CbedSymmetryDetail)
            if (result.Used == BetheMethod.CbedBeamSelectionMethod.DressedTail)
                toolStripStatusLabel1.Text += $".   Weak-beam correction: on ({result.Beams.Length} disks)"; // 270101Cl 変更: 画面の名前にそろえる (旧 "Beam selection: dressed tail")
            else if (result.Requested == BetheMethod.CbedBeamSelectionMethod.DressedTail)
                toolStripStatusLabel1.Text += $".   Weak-beam correction: not used ({result.FallbackReason})"; // 270101Cl 変更
            // 270101Cl 追加: 表の CSV・コピーに残す
            WeakBeamCorrection = result.Used == BetheMethod.CbedBeamSelectionMethod.DressedTail ? $"on ({BetheMethod.CbedDressedTailSettings.Version})"
                : result.Requested == BetheMethod.CbedBeamSelectionMethod.DressedTail ? $"not used ({result.FallbackReason})" : "off";
            toolStripStatusLabel1.ToolTipText = result.Used == BetheMethod.CbedBeamSelectionMethod.DressedTail ? result.Detail : "";
            // 261221Ch 変更前
            // if (!string.IsNullOrEmpty(result.SymmetryDetail)) toolStripStatusLabel1.Text += $".   Zone-axis {result.SymmetryDetail}"; // 261111Cl 追加: 晶帯軸の対称で代表の方向だけを解いたとき
            // 261221Ch 変更: 検査・展開は RunCBED に任せる。長い条件表示で末尾が隠れてもツールチップで読めるようにする。
            var symmetry = result.SymmetrySkipReason switch
            {
                BetheMethod.CbedSymmetrySkipReason.NoVerifiedMapping => Localization.Loc(
                    en: "All directions (no verified symmetry)",
                    ja: "全方向を計算（対称を確認できませんでした）",
                    de: "Alle Richtungen (keine Symmetrie bestätigt)",
                    fr: "Toutes les directions (aucune symétrie confirmée)",
                    es: "Todas las direcciones (sin simetría confirmada)",
                    pt: "Todas as direções (sem simetria confirmada)",
                    it: "Tutte le direzioni (nessuna simmetria confermata)",
                    ru: "Все направления (симметрия не подтверждена)",
                    zhHans: "计算所有方向（未能确认对称性）",
                    zhHant: "計算所有方向（未能確認對稱性）",
                    ko: "모든 방향 계산(대칭을 확인할 수 없음)"),
                BetheMethod.CbedSymmetrySkipReason.TensorAbsorption => Localization.Loc(
                    en: "All directions (tensor absorption)",
                    ja: "全方向を計算（テンソル吸収）",
                    de: "Alle Richtungen (Tensorabsorption)",
                    fr: "Toutes les directions (absorption tensorielle)",
                    es: "Todas las direcciones (absorción tensorial)",
                    pt: "Todas as direções (absorção tensorial)",
                    it: "Tutte le direzioni (assorbimento tensoriale)",
                    ru: "Все направления (тензорное поглощение)",
                    zhHans: "计算所有方向（张量吸收）",
                    zhHant: "計算所有方向（張量吸收）",
                    ko: "모든 방향 계산(텐서 흡수)"),
                BetheMethod.CbedSymmetrySkipReason.NonLocalAbsorption => Localization.Loc(
                    en: "All directions (non-local absorption)",
                    ja: "全方向を計算（非局所吸収）",
                    de: "Alle Richtungen (nichtlokale Absorption)",
                    fr: "Toutes les directions (absorption non locale)",
                    es: "Todas las direcciones (absorción no local)",
                    pt: "Todas as direções (absorção não local)",
                    it: "Tutte le direzioni (assorbimento non locale)",
                    ru: "Все направления (нелокальное поглощение)",
                    zhHans: "计算所有方向（非局域吸收）",
                    zhHant: "計算所有方向（非局域吸收）",
                    ko: "모든 방향 계산(비국소 흡수)"),
                BetheMethod.CbedSymmetrySkipReason.Disabled => Localization.Loc(
                    en: "All directions (symmetry off)",
                    ja: "全方向を計算（対称を使わない指定）",
                    de: "Alle Richtungen (Symmetrie deaktiviert)",
                    fr: "Toutes les directions (symétrie désactivée)",
                    es: "Todas las direcciones (simetría desactivada)",
                    pt: "Todas as direções (simetria desativada)",
                    it: "Tutte le direzioni (simmetria disattivata)",
                    ru: "Все направления (симметрия отключена)",
                    zhHans: "计算所有方向（已停用对称性）",
                    zhHant: "計算所有方向（已停用對稱性）",
                    ko: "모든 방향 계산(대칭 사용 안 함)"),
                _ => $"Zone-axis {result.SymmetryDetail}"
            };
            toolStripStatusLabel1.Text += ".   " + symmetry;
            toolStripStatusLabel1.ToolTipText = string.Join("\n", new[] { toolStripStatusLabel1.ToolTipText, symmetry }.Where(x => !string.IsNullOrEmpty(x)));
            // 261202Cl 追加 (B1 の続き、codex2 第 44 回): 異方性の原子の吸収に実際に使った形 (Tensor・着衣の裾で従来のまま・方向ごとに直接求めた数)。欄は短く、詳細はツールチップ
            if (!string.IsNullOrEmpty(result.AbsorptionDetail))
            {
                toolStripStatusLabel1.Text += result.AbsorptionDetail.StartsWith("tensor") ? ".   Absorption: displacement tensor" : ".   Absorption: directional B";
                toolStripStatusLabel1.ToolTipText = string.Join("\n", new[] { toolStripStatusLabel1.ToolTipText, "Absorption: " + result.AbsorptionDetail }.Where(x => !string.IsNullOrEmpty(x)));
            }

            groupBoxOutput.Enabled = true;
            try { generateImage(); } // 261118Cl 変更 (codex2 第 14 回): 画像の生成の失敗は「公開中」のまま残さず失敗として確定する
            catch (Exception ex) { LastRunFailure = $"the CBED result could not be displayed: {ex.Message}"; toolStripStatusLabel2.Text = "Failed:  "; toolStripStatusLabel1.Text = ex.Message; FormDiffractionSimulator.Draw(); return; }

            // FormDiffractionSimulator.FormDiffractionBeamTable.SetTable(FormDiffractionSimulator.waveLengthControl.Energy); // 261118Cl 変更前: 表は前に渡された配列のまま (所有元の Beams = SAED の反射になりえた)
            // FormDiffractionSimulator.FormDiffractionBeamTable.SetTable(FormDiffractionSimulator.waveLengthControl.Energy, CompletedBeams); // 261118Cl 変更 (codex2 第 6 回): 表示中の CBED の結果の反射 // 261118Cl 変更前 (第 16 回)
            (completedRunKey, LastRunFailure) = (runningRunKey, null); // 261118Cl 追加 (codex2 第 13 回): 円盤・画像を公開した後に成功を確定 (下の Draw で描く)
            // 261118Cl 変更 (codex2 第 16 回): 表は成功を確定してから、ほかの入口と同じ判定 (CurrentTableBeams) で書く (UI のスレッドの同じ処理の中なので、間に別の処理は入らない)
            var (tableBeams, tableReason) = CurrentTableBeams;
            FormDiffractionSimulator.FormDiffractionBeamTable.SetTable(FormDiffractionSimulator.waveLengthControl.Energy, tableBeams, tableReason);
        }
        else
        {
            toolStripStatusLabel1.Text = $"Time elapsed: {sec1 + sec2:f2} s,  Manually interrupted."; // 260520Cl: typo fix (ellapsed → elapsed, interupted → interrupted)
            //groupBoxOutput.Enabled = false; // 261105Cl 変更前: 前回のディスクは表示したまま出力の欄だけ無効にしていた
            groupBoxOutput.Enabled = completedDisks != null; // 261105Cl 変更 (監査 #32): 中止した run は公開せず、前回完了した結果をそのまま使えるようにする
        }
        toolStripProgressBar.Value = toolStripProgressBar.Maximum;
        FormDiffractionSimulator.Draw();
        // 260428Cl Application.DoEvents() を削除 (RunWorkerCompleted は UI スレッドで動作するため不要)
    }

    #endregion

    #region 生画像や表示画像の構築
    // 270102Cl 変更前 (γ は出射の向きから直接求めるので、要らなくなった)
    //private void setImagePixelSize()
    //{
        //以下の二つのパラメータはγ値の調整のところで使う。（あまり意味のないパラメータなので、廃止したい）
        //AngleResolution = Math.Acos(Vector3DBase.AngleBetVectors(Directions[Directions.Length / 2], Directions[Directions.Length / 2 + 1]) / 2);// (260715Ch) 旧: 既に radian の角度へ回転行列 trace 用 acos を二重適用していた
        //AngleResolution = Vector3DBase.AngleBetVectors(Directions[Directions.Length / 2], Directions[Directions.Length / 2 + 1]);// (260715Ch) // 261105Cl 変更前
        //AngleResolution = Vector3DBase.AngleBetVectors(completedDirections[completedDirections.Length / 2], completedDirections[completedDirections.Length / 2 + 1]); // 261105Cl 変更 (監査 D7): 表示中の結果を計算したときの入射方向 (次の run の Simulate で Directions が替わっても、中止すれば表示は前の結果)
        //ImagePixelSize = FormDiffractionSimulator.CameraLength2 * Math.Tan(AngleResolution);
    //}

    private void generateImage(bool resetDisks = true)
    {
        //if (skipEvent || FormDiffractionSimulator == null || Crystal == null || Crystal.Bethe.Disks == null) // 261105Cl 変更前
        if (skipEvent || FormDiffractionSimulator == null || completedDisks == null) // 261105Cl 変更 (監査 #32): 完了した run の結果だけを見る
            return;

        //setImagePixelSize(); // 270102Cl 変更前

        if (resetDisks || Disks == null)
            setDisks();
        if (Disks == null)
            return;
        PlaceDisks(); // 270102Cl 追加

        //γ値の調整
        var gamma = trackBarGamma.Value * AngleResolution;
        // 270102Cl 変更前: 検出器の上の距離で決めていたので、カメラ長・検出器の傾きで強さが変わり、円盤の中では点対称に裏返っていた (中心に近い側が明るい)
        //Parallel.For(0, Disks.Length, i =>
        //{
        //    if (Disks[i].PBitmap != null)
        //    {
        //        var pb = Disks[i].PBitmap;
        //        var cPos = Disks[i].Center + Disks[i].Size / 2;
        //        pb.SrcValuesGray = pb.SrcValuesGrayOriginal.Select((v, n) =>
        //        {
        //            (int Division, int Modulus) = Miscellaneous.DivMod(n, Disks[i].PixelSize.Width);
        //            var pos = cPos - new PointD(Modulus, Division) * ImagePixelSize;
        //            return v * Math.Exp(pos.Length * gamma);
        //        }).ToArray();
        //    }
        //});
        // 270102Cl 変更: 画素ごとの出射の向き (入射の向き + g) が、直接の方向となす角 (mrad) だけで決める (カメラ長 1000 mm・傾き 0 の旧の強さと同じ)
        var k = UniversalConstants.Convert.EnergyToElectronWaveNumber(CompletedRun.Conditions.VoltageKv);
        Parallel.For(0, Disks.Length, i =>
        {
            if (Disks[i].PBitmap != null)
            {
                var pb = Disks[i].PBitmap;
                var g = completedDisks[0][i].G; // G は厚さに依らず同じ
                pb.SrcValuesGray = pb.SrcValuesGrayOriginal.Select((v, n) =>
                {
                    if (v == 0) return 0;
                    var d = completedDirections[n];
                    double x = k * d.X + g.X, y = k * d.Y + g.Y, z = k * d.Z + g.Z;
                    return v * Math.Exp(Math.Min(600, Math.Atan2(Math.Sqrt(x * x + y * y), -z) * 1000 * gamma)); // 無限大にしない (無限大は最も暗い色になる)
                }).ToArray();
            }
        });

        var maxOverall = Disks.Max(d => d.PBitmap.SrcValuesGrayOriginal.Max());
        var maxRatio = Math.Pow((double)trackBarIntensityBrightnessMax.Value / trackBarIntensityBrightnessMax.Maximum, 4);
        var minRatio = Math.Pow((double)trackBarIntensityBrightnessMin.Value / trackBarIntensityBrightnessMin.Maximum, 4);
        var colorScale = comboBoxScale.SelectedIndex;
        var negative = comboBoxGradient.SelectedIndex == 1;

        Parallel.For(0, Disks.Length, i =>
        {
            //輝度Max,Min調整
            if (radioButtonAllDisks.Checked)
            {
                Disks[i].PBitmap.MaxValue = maxOverall * maxRatio;
                Disks[i].PBitmap.MinValue = maxOverall * minRatio;
            }
            else
            {
                Disks[i].PBitmap.MaxValue = Disks[i].PBitmap.SrcValuesGray.Max() * maxRatio;
                //Disks[i].PBitmap.MinValue = Disks[i].PBitmap.SrcValuesGray.Max() * maxOverall * minRatio; // 261105Cl 変更前: maxOverall が余分 (強度の 2 乗の次元)。最小値スライダーの効きが maxOverall 倍に弱まっていた
                Disks[i].PBitmap.MinValue = Disks[i].PBitmap.SrcValuesGray.Max() * minRatio; // 261105Cl 修正: Max と同じく各ディスクの最大値が基準 (全ディスク共通モードの maxOverall × ratio と対)
            }
            //GrayかColorか
            if (colorScale == 0)
                Disks[i].PBitmap.SetScaleGray();
            else if (colorScale == 1)
                Disks[i].PBitmap.SetScaleColdWarm();
            else if (colorScale == 2)
                Disks[i].PBitmap.SetScaleSpectrum();
            else
                Disks[i].PBitmap.SetScaleFire();
            Disks[i].PBitmap.IsNegative = negative;
            Disks[i].Bitmap = Disks[i].PBitmap.GetImage();
        }
        );

        FormDiffractionSimulator.Draw();
        // 260428Cl Application.DoEvents() を削除 (UI スレッドでの単純な再描画後の DoEvents は不要)
    }

    private void setDisks()
    {
        //if (Crystal.Bethe.Disks == null || trackBarOutputThickness.Value >= Crystal.Bethe.Disks.Length) // 261105Cl 変更前
        if (completedDisks == null || trackBarOutputThickness.Value >= completedDisks.Length) // 261105Cl 変更 (監査 #32)
        {
            Disks = null;
            return;
        }
        //var disks = Crystal.Bethe.Disks[trackBarOutputThickness.Value]; // 261105Cl 変更前
        var disks = completedDisks[trackBarOutputThickness.Value]; // 261105Cl 変更 (監査 #32)
        Disks = new (int H, int K, int L, PointD Center, SizeD Size, Size PixelSize, PseudoBitmap PBitmap, Bitmap Bitmap)[disks.Length];
        var pixWidth = (int)Math.Sqrt(disks[0].Amplitudes.Length);
        Parallel.For(0, disks.Length, i =>
        //for (int i = 0; i < disks.Length; i++)
        {
            if (disks[i].Amplitudes != null)
            {
                // 270102Cl 変更前 (2 行): 位置と大きさはここで一度だけ決まり、カメラ長・電圧・検出器の傾きを変えても動かなかった。PlaceDisks で決める
                //var v = new { x = disks[i].G.X, y = -disks[i].G.Y, z = -disks[i].G.Z };//ここでベクトルのY,Zの符号を反転
                //var center = Geometry.GetCrossPoint(0, 0, 1, FormDiffractionSimulator.CameraLength2, new Vector3D(0, 0, 0), new Vector3D(v.x, v.y, v.z + FormDiffractionSimulator.EwaldRadius));
                var pbmp = new PseudoBitmap(disks[i].Amplitudes.Select(amp => amp.MagnitudeSquared()).ToArray(), pixWidth)
                {
                    ReserveSrcValuesGrayOriginal = true,
                    AlphaEnabled = true,
                    FilterAlfha = disks[i].Amplitudes.Select(intensity => intensity == 0 ? (byte)0 : (byte)255).ToList()
                };

                //var realWidth = Math.Tan(AlphaMax) * FormDiffractionSimulator.CameraLength2 * 2; // 261105Cl 変更前
                //var realWidth = Math.Tan(completedAlphaMax) * FormDiffractionSimulator.CameraLength2 * 2; // 261105Cl 変更 (監査 D7): 計算したときの収束半角 (計算後に欄を変えるとディスクの大きさが中身と合わなくなっていた)

                //Disks[i] = (disks[i].H, disks[i].K, disks[i].L, center.ToPointD, new SizeD(realWidth, realWidth), new Size(pixWidth, pixWidth), pbmp, null); // 270102Cl 変更前
                Disks[i] = (disks[i].H, disks[i].K, disks[i].L, default, default, new Size(pixWidth, pixWidth), pbmp, null); // 270102Cl 変更
            }
        }
        );
    }

    /// <summary>270102Cl 追加: 円盤の中心と大きさを、今のカメラ長・波長・検出器の傾きに合わせる (回折の画面が描くたびに呼ぶ)。
    /// 中心はガイド円・菊池線と同じ変換。大きさはガイド円と同じく、傾きを見ない (傾き 5° でのずれは半径の 2 % 未満)</summary>
    internal void PlaceDisks()
    {
        var width = Math.Tan(completedAlphaMax) * FormDiffractionSimulator.CameraLength2 * 2; // 計算したときの収束半角
        for (int i = 0; i < Disks.Length; i++) // G は厚さに依らず同じ
            (Disks[i].Center, Disks[i].Size) = (FormDiffractionSimulator.ConvertReciprocalToDetector(completedDisks[0][i].G), new SizeD(width, width));
    }

    private void TrackBarOutputThickness_Scroll(object sender, EventArgs e)
    {
        //if (Crystal.Bethe.Disks == null || trackBarOutputThickness.Value >= Crystal.Bethe.Disks.Length) // 261105Cl 変更前
        if (skipEvent || completedDisks == null || trackBarOutputThickness.Value >= completedDisks.Length) // 261105Cl 変更 (監査 #32)
            return;
        if (trackBarOutputThickness.Value < 0)
            return;
        //textBoxThickness.Text = ThicknessArray[trackBarOutputThickness.Value].ToString(); // 261105Cl 変更前: 今の入力欄の厚み (計算後に範囲を変えると中身と違う値)
        textBoxThickness.Text = CompletedThicknesses[trackBarOutputThickness.Value].ToString(); // 261105Cl 変更 (監査 D7): 計算した厚み
        generateImage();
        // FormDiffractionSimulator.FormDiffractionBeamTable.SetTable(FormDiffractionSimulator.waveLengthControl.Energy); // 261118Cl 変更前
        // FormDiffractionSimulator.FormDiffractionBeamTable.SetTable(FormDiffractionSimulator.waveLengthControl.Energy, CompletedBeams); // 261118Cl 変更 (codex2 第 6 回) // 261118Cl 変更前 (第 15 回)
        // 261118Cl 変更 (codex2 第 15 回): 回折の画面の表 (FormDiffractionSimulator の表の更新) と同じ判定。今の条件の結果でなければ空と理由
        //   (旧は描き直しの後に、前の CompletedBeams に今の電圧を付けて表を上書きした)
        // FormDiffractionSimulator.FormDiffractionBeamTable.SetTable(FormDiffractionSimulator.waveLengthControl.Energy, CompletedMatchesCurrent ? CompletedBeams : [],
        //     CompletedMatchesCurrent ? null : "The CBED disks shown were computed for other conditions (run the CBED calculation again)."); // 261118Cl 変更前 (第 16 回)
        var (tableBeams, tableReason) = CurrentTableBeams; // 261118Cl 変更 (codex2 第 16 回): 最後の要求の成功も見る
        FormDiffractionSimulator.FormDiffractionBeamTable.SetTable(FormDiffractionSimulator.waveLengthControl.Energy, tableBeams, tableReason);
    }


    private void trackBarIntensityBrightnessMax_ValueChanged(object sender, EventArgs e) => generateImage(false);
    private void trackBarGamma_ValueChanged(object sender, EventArgs e) => generateImage(false);

    private void radioButtonAllDisks_CheckedChanged(object sender, EventArgs e)
    {
        if (radioButtonIndividualDisk.Checked)
        {
            skipEvent = true;
            trackBarGamma.Value = 0;
            skipEvent = false;
        }
        trackBarGamma.Enabled = labelGamma.Enabled = radioButtonAllDisks.Checked;
        generateImage(false);
    }
    #endregion

    #region 入力パラメータ関連のイベント

    private void numericBoxAlphaMax_ValueChanged(object sender, EventArgs e)
    {
        FormDiffractionSimulator.Draw();
        NumericBoxDivision_ValueChanged(sender, e);
    }

    private void radioButtonCBED_CheckedChanged(object sender, EventArgs e) => FormDiffractionSimulator.Draw();
    private void numericBoxMaxNumOfG_ValueChanged(object sender, EventArgs e) => FormDiffractionSimulator.Draw();

    private void CheckBoxDrawGuideCircles_CheckedChanged(object sender, EventArgs e) => FormDiffractionSimulator.Draw();

    /// <summary>261110Cl 追加: 新方式 (着衣つきの裾) の切り替え。「回折波の数」の欄は新方式では E1 の基準の本数 N (既定 300)、従来では最大の Bloch 波の数 (既定 64)。
    /// 切り替えのたびに両方の値を覚えて入れ替える (FormEBSD と同じ)</summary>
    // 261231Cl 変更 (作者の決定 2026-12-31): 11-15 から隠していたチェックボックスを、研究用に出す。既定はオフ (従来の方式)
    int legacyMaxNumOfG = -1, dressedTailMaxNumOfG = BetheMethod.CbedDressedTailDefaults.N;
    private void checkBoxDressedTail_CheckedChanged(object sender, EventArgs e)
    {
        if (checkBoxDressedTail.Checked) { legacyMaxNumOfG = numericBoxMaxNumOfG.ValueInteger; numericBoxMaxNumOfG.Value = dressedTailMaxNumOfG; }
        else { dressedTailMaxNumOfG = numericBoxMaxNumOfG.ValueInteger; if (legacyMaxNumOfG > 0) numericBoxMaxNumOfG.Value = legacyMaxNumOfG; }
    }

    private void NumericBoxDivision_ValueChanged(object sender, EventArgs e) =>
        labelDivisionNumber.Text = $"{DivisionNumber:#,0}";

    // 261105Cl 削除 (監査 D7): 厚みの範囲 (と、配線の誤りでスレッド数) の欄を変えるたびに、表示する厚みの選択を今の欄の列に作り直して 0 に戻していた。
    //   選択は計算した厚みの列の添字なので、計算の完了時 (Bethe_CbedCompleted) にだけ作る。Designer の配線 4 本も外した
    //private void NumericBoxWholeThicknessStart_ValueChanged(object sender, EventArgs e)
    //{
    //    trackBarOutputThickness.Maximum = ThicknessArray.Length - 1;
    //    trackBarOutputThickness.Value = 0;
    //}

    private void ComboBoxSolver_SelectedIndexChanged(object sender, EventArgs e)
    {
        numericBoxThread.Enabled = comboBoxSolver.SelectedIndex != 0;
        //numericBoxThread.Value = comboBoxSolver.Text.Contains("MKL") ? Math.Max(1, Environment.ProcessorCount / 4) : Environment.ProcessorCount;//260717Cl: 冗長な二重代入 (…: numericBoxThread.Value = …) を整理 // 261203Cl 変更前
        numericBoxThread.Value = Environment.ProcessorCount; // 261203Cl 変更: MKL の選択肢は無くなった
    }
    #endregion

    private void FormDiffractionSimulatorCBED_VisibleChanged(object sender, EventArgs e)
    {
        FormDiffractionSimulator.saveCBEDPatternToolStripMenuItem.Visible = Visible;
        FormDiffractionSimulator.copyCBEDPatternToolStripMenuItem.Visible = Visible;
    }
}

