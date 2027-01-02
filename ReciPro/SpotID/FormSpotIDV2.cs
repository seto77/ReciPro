#region using
using MathNet.Numerics;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using MQ = Crystallography.Marquardt;
// using ZLinq; // 261111Cl 削除: ZLinq を外したため
#endregion

namespace ReciPro;

public partial class FormSpotIDV2 : FormBase
{
    #region プロパティ、フィールド
    public object tagObsSpot = "ObsCross";
    public object tagCalcSpot = "Calc";
    public object tagScale = "Scale";

    /// <summary>261124Cl 追加 (GitHub #74): Shift + 左クリックで選んだスポット (端点 → 頂点 → 端点、最大 3 個)。
    /// 番号は削除で振り直されるので行そのものを持ち、番号は表示のたびに読む</summary>
    private readonly List<DataSetReciPro.DataTableSpotRow> angleSpots = [];

    /// <summary>261124Cl 追加 (GitHub #74): 測角の Shift + 左押下からボタンを離すまで true。この間のマウス移動 (パン) を消費する</summary>
    private bool angleMouseHeld = false;

    public FormSpotIDv2Details FormSpotDetails;

    public FormMain FormMain;

    private bool skipEvent = false;
    /// <summary>261126Cl 追加 (作者の決定 11-26): スポットの表に、旧い定義 (v.4.955 より前) の A・η を含む行がある (旧 CSV を読み込んだ)。
    /// 保存すると見出しを Direct_v2_mixed にする。表が空になってから新しく作った・読み込んだときに解除する</summary>
    internal bool spotTableHasLegacyIntensity = false;
    /// <summary>261126Cl 追加 (codex2 査読 s4 中): スポットの行を消した・表を空にした回数。同定の開始時に控え、完了時に変わっていたら結果 (古い番号の HKL) を捨てる</summary>
    private int spotTableRemovalVersion = 0;
    public PointD DirectSpot => dataSet.DataTableSpot.DirectSpotPosition;

    public double PixelSize
    {
        set => numericBoxPixelSize.Value = value;
        get
        {

            if (radioButtonPixelSizeUnitReal.Checked) return numericBoxPixelSize.Value;
            else return Math.Tan(2 * Math.Asin(WaveLength * numericBoxPixelSize.Value / 2)) * CameraLength;
        }
    }
    public double CameraLength { set => numericBoxCameraLength.Value = value; get => numericBoxCameraLength.Value; }

    /// <summary>261105Cl 追加 (監査 I23): ピクセルサイズ欄の単位が nm⁻¹ か (false なら mm)。レジストリに保存するため (PixelSize は取得と設定で単位が違うので使えない)</summary>
    public bool PixelSizeUnitInverse
    {
        get => radioButtonPixelSizeUnitInverse.Checked;
        set { if (value) radioButtonPixelSizeUnitInverse.Checked = true; else radioButtonPixelSizeUnitReal.Checked = true; }
    }

    /// <summary>261105Cl 追加 (監査 I23): ピクセルサイズ欄の数値そのもの (単位は PixelSizeUnitInverse)。レジストリに保存するため</summary>
    public double PixelSizeValue { get => numericBoxPixelSize.Value; set => numericBoxPixelSize.Value = value; }

    public double WaveLength => waveLengthControl1.WaveLength;

    public double ToleranceLength { get => numericBoxAcceptableError.Value * 0.01; set => numericBoxAcceptableError.Value = value * 100; }
    public double ToleranceAngle => Math.Asin(ToleranceLength) / 2;

    private readonly Lock lockObj = new();

    private readonly Stopwatch sw = new();

    public int NearestNeighbor { set => numericBoxNearestNeighbor.Value = value; get => numericBoxNearestNeighbor.ValueInteger; }
    public double FittingRange { set => numericBoxFittingRange.Value = value; get => numericBoxFittingRange.Value; }

    #endregion プロパティ、フィールド

    #region ロード, クローズ関連

    public FormSpotIDV2()
    {
        InitializeComponent();
        HelpPage = "11-spot-id-v2"; //260529Cl 追加

        scalablePictureBoxAdvanced.Symbols = new List<ScalablePictureBox.Symbol>();
        typeof(DataGridView).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(dataGridViewSpots, true, null);
        typeof(DataGridView).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(dataGridViewCandidates, true, null);
        typeof(DataGridView).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(dataGridViewGrains, true, null);

        waveLengthControl1.WaveSource = WaveSource.Electron;
        waveLengthControl1.Energy = 200;

        // 261105Cl 移動 (監査 I15): FormSpotID_Load から。このフォームは起動時に Visible = false で作られ、一度も開かないと Load が走らないので、
        //  マクロ SpotID.LoadFile() などで開く前に画像を読むと FormSpotDetails が null のまま参照されて例外になっていた
        FormSpotDetails = new FormSpotIDv2Details { FormSpotID = this }; // 261105Cl 移動
    }



    private void FormSpotID_Load(object sender, EventArgs e)
    {
        //FormSpotDetails = new FormSpotIDv2Details { FormSpotID = this }; // 261105Cl 変更前 (コンストラクタへ移動)
        checkBoxDetailsOfFunction.Checked = false;
    }

    private void FormSpotID_FormClosing(object sender, FormClosingEventArgs e)
    {
        e.Cancel = true;
        FormMain.toolStripButtonSpotIDv2.Checked = false;
        this.Visible = false;
        FormSpotDetails.Visible = false;
    }

    /// <summary>261105Cl 追加 (監査 I24): この窓を隠すと (× ボタンでも主窓のツールバーでも)、「詳細」の窓も閉じてチェックを外す。
    /// 旧は × ボタンで詳細の窓だけ隠してチェックを残し (次に開くとチェックが付いているのに窓は無く、1 回目のクリックは外すだけ)、
    /// ツールバーで隠したときは詳細の窓が出たまま残った</summary>
    protected override void OnVisibleChanged(EventArgs e)
    {
        base.OnVisibleChanged(e);
        if (!Visible && !Disposing && !IsDisposed && checkBoxDetailsOfSpot.Checked && FormSpotDetails is { IsDisposed: false })
            checkBoxDetailsOfSpot.Checked = false; // → checkBoxDetailsOfSpot_CheckedChanged が FormSpotDetails.Visible = false にする
        // 261105Cl 追加 (監査 I10): 隠れている間は主窓の結晶の変更で SetCrystal が呼ばれないので、開いたときに Debye リングを今の結晶で置き直す
        if (Visible && checkBoxShowDebyeRing.Checked)
            SetCrystal();
    }

    #endregion ロード, クローズ関連

    #region ステータスラベルのクリア
    private void clearStatusLabel() => toolStripStatusLabelFindSpot.Text = toolStripStatusLabelIdentifySpot.Text =
            toolStripStatusLabelImageFilter.Text = toolStripStatusLabelRefine.Text = "";

    #endregion

    #region 画像読み込み関連

    private void readImage(string fileName)
    {
        // 261105Cl 変更 (監査 I15): 先に画像を読み、読めたときだけ表を消して続ける。旧は表を消してから読み、読めないと
        //  PseudoBitmap が null (最初の 1 枚) のまま下の p.Width で例外、前の画像があればその画像のまま表だけ消えて、
        //  拡張子の分岐では前のファイルのメタデータ (Ring.*) を取り込むことがあった。読めたかどうかは PseudoBitmap が作り直されたかで見る
        //dataSet.DataTableSpot.Clear(); // 261105Cl 変更前 (読めた後へ移動)
        //
        //dataSet.DataTableCandidate.Clear(); // 261105Cl 変更前 (同上)
        //scalablePictureBoxAdvanced.Symbols.RemoveAll(s => s.Tag == tagCalcSpot); // 261105Cl 変更前 (同上)
        //
        //scalablePictureBoxAdvanced.ReadImage(fileName); // 261105Cl 変更前
        var before = scalablePictureBoxAdvanced.PseudoBitmap; // 261105Cl 追加
        try { scalablePictureBoxAdvanced.ReadImage(fileName); } catch { } // 261105Cl 追加 (形式によっては読込中に例外になる。読めなかったとして扱う)
        // 261105Cl 追加: 壊れたファイルでは ImageIO が中身の無い (0×0) 画像を作ることがあるので、それも読めなかったとして扱い、前の画像に戻す
        if (scalablePictureBoxAdvanced.PseudoBitmap == null || ReferenceEquals(scalablePictureBoxAdvanced.PseudoBitmap, before) // 261105Cl 追加
            || scalablePictureBoxAdvanced.PseudoBitmap.Width <= 0 || scalablePictureBoxAdvanced.PseudoBitmap.Height <= 0) // 261105Cl 追加
        {
            if (!ReferenceEquals(scalablePictureBoxAdvanced.PseudoBitmap, before)) // 261105Cl 追加 (最初の 1 枚なら null に戻す。null の Initialize が例外でも中の画像は null になる)
                try { scalablePictureBoxAdvanced.PseudoBitmap = before; } catch { } // 261105Cl 追加
            MessageBox.Show(this, Localization.Loc(en: "Could not read the file:", ja: "ファイルを読み込めませんでした:", de: "Die Datei konnte nicht gelesen werden:", // 261105Cl 追加
                fr: "Impossible de lire le fichier :", es: "No se pudo leer el archivo:", pt: "Não foi possível ler o arquivo:", it: "Impossibile leggere il file:",
                ru: "Не удалось прочитать файл:", zhHans: "无法读取文件:", zhHant: "無法讀取檔案:", ko: "파일을 읽을 수 없습니다:") + "\r\n" + fileName);
            return; // 261105Cl 追加
        }
        dataSet.DataTableSpot.Clear(); // 261105Cl 移動
        spotTableHasLegacyIntensity = false; // 261126Cl 追加: 表を空にしたので旧い定義の行は無い
        dataSet.DataTableCandidate.Clear(); // 261105Cl 移動
        scalablePictureBoxAdvanced.Symbols.RemoveAll(s => s.Tag == tagCalcSpot); // 261105Cl 移動

        // 261105Cl 変更 (監査 I15): 拡張子は大文字小文字を区別しない (ImageIO.ReadImage と同じ)。旧は "X.DM3" などで画像は読めても、ピクセルサイズ・加速電圧などを取り込まなかった
        //if (fileName.EndsWith("dm3") || fileName.EndsWith("dm4")) // 261105Cl 変更前
        if (fileName.EndsWith("dm3", StringComparison.OrdinalIgnoreCase) || fileName.EndsWith("dm4", StringComparison.OrdinalIgnoreCase)) // 261105Cl
        {//DigitalMicroGraphデータであればスケールの情報などを取得
            if (Ring.DigitalMicrographProperty.PixelUnit == LengthUnitEnum.NanoMeterInverse)
            {
                //radioButtonPixelSizeUnitReal.Checked = true;
                //waveLengthControl1.WaveSource = WaveSource.Electron;
                //waveLengthControl1.Energy = Ring.DigitalMicrographProperty.AccVoltage / 1000.0;
                //PixelSize = Ring.DigitalMicrographProperty.PixelSizeInMicron / 1000.0;
                //CameraLength = Ring.DigitalMicrographProperty.PixelSizeInMicron / 1000 / Math.Tan(2 * Math.Asin(waveLengthControl1.WaveLength * Ring.DigitalMicrographProperty.PixelScale / 2));

                waveLengthControl1.WaveSource = WaveSource.Electron;
                waveLengthControl1.Energy = Ring.DigitalMicrographProperty.AccVoltage / 1000.0;
                radioButtonPixelSizeUnitInverse.Checked = true;
                numericBoxPixelSize.Value = Ring.DigitalMicrographProperty.PixelScale;
            }
        }
        //else if (fileName.EndsWith("mrc")) // 261105Cl 変更前
        else if (fileName.EndsWith("mrc", StringComparison.OrdinalIgnoreCase)) // 261105Cl
        {
            if (Ring.MRC.Pixel_size_X > 1)
            {
                radioButtonPixelSizeUnitReal.Checked = true;
                waveLengthControl1.WaveSource = WaveSource.Electron;
                waveLengthControl1.Energy = Ring.MRC.HT / 1000.0;
                CameraLength = Ring.MRC.Camera_length * 1000;
                PixelSize = CameraLength * Math.Tan(2 * Math.Asin(waveLengthControl1.WaveLength * Ring.MRC.Pixel_size_X * 1E-9 / 2));
            }
        }
        //else if (fileName.EndsWith("ipa")) // 261105Cl 変更前
        else if (fileName.EndsWith("ipa", StringComparison.OrdinalIgnoreCase)) // 261105Cl
        {
            radioButtonPixelSizeUnitReal.Checked = true;
            waveLengthControl1.WaveSource = Ring.IP.WaveProperty.Source;
            waveLengthControl1.WaveLength = Ring.IP.WaveProperty.WaveLength;
            CameraLength = Ring.IP.FilmDistance;
            PixelSize = Ring.IP.PixSizeX;
            var direct = new PointD(Ring.IP.CenterX, Ring.IP.CenterY);
            var area = numericBoxFittingRange.Value;
            var r = fit(direct);
            dataSet.DataTableSpot.Add(true, area, r.PrmsPv, r.PrmsBg, r.R);
        }
        //else if (fileName.EndsWith("tif") && Ring.TIA_PixelSize != 0) // 261105Cl 変更前
        else if (fileName.EndsWith("tif", StringComparison.OrdinalIgnoreCase) && Ring.TIA_PixelSize != 0) // 261105Cl
        {
            radioButtonPixelSizeUnitReal.Checked = true; // 261231Cl 追加: 下の値は mm (単位が nm⁻¹ のままだと、nm⁻¹ の値として読まれていた)
            PixelSize = WaveLength * CameraLength / Ring.TIA_PixelSize * 1E-11;
        }

        var p = scalablePictureBoxAdvanced.PseudoBitmap;

        FormSpotDetails.SetData();

        dataSet.DataTableSpot.AreaDetector = new AreaDetector(p.Width, p.Height, PixelSize, DirectSpot, waveLengthControl1.Property, CameraLength);
    }

    /// <summary>ScalablePictureBoxAdvancedのフィルターが変更されたとき</summary>
    private void ScalablePictureBoxAdvanced_FilterChanged(object sender, EventArgs e)
    {
        if (FormSpotDetails.Visible)
            FormSpotDetails.SetData();
    }

    /// <summary>260801Cl 追加: 回折図形の画像、またはスポット一覧の CSV を拡張子で振り分けて読み込む。
    /// filename が空の場合はファイル選択ダイアログを開く。CSV は画像が未読み込みだと無視される (readCSV の仕様)。
    /// File &gt; Load メニュー・ドラッグ＆ドロップ・マクロ SpotID.LoadFile() の共通入口
    /// (旧: 同じ拡張子分岐がメニューとドラッグ＆ドロップに個別に書かれていた)。</summary>
    public void LoadFile(string filename = "")
    {
        if (string.IsNullOrEmpty(filename))//マクロから None (=null) が渡ることがあるので空文字だけでなく null も拾う
        {
            var dlg = new OpenFileDialog();
            if (dlg.ShowDialog() != DialogResult.OK) return;
            filename = dlg.FileName;
        }

        if (filename.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
            readCSV(filename);
        else
            readImage(filename);
    }

    #region ファイルメニュー
    private void loadToolStripMenuItem_Click(object sender, EventArgs e) => LoadFile(); // 260801Cl 変更: 本体を LoadFile() へ集約
    #endregion

    #region DragDrop関連

    private void FormSpotID_DragDrop(object sender, DragEventArgs e)
    {
        string[] fileName = (string[])e.Data.GetData(DataFormats.FileDrop, false);

        if (fileName.Length > 0)
            LoadFile(fileName[0]); // 260801Cl 変更: 拡張子分岐を LoadFile() へ集約
    }

    private void FormSpotID_DragEnter(object sender, DragEventArgs e) => e.Effect = (e.Data.GetData(DataFormats.FileDrop) != null) ? DragDropEffects.Copy : DragDropEffects.None;

    #endregion DragDrop関連

    #endregion 画像読み込み関連

    #region カメラ長、波長、ピクセルサイズが変更されたとき
    // 261105Cl 変更 (監査 I6): 波長・カメラ長・ピクセルサイズ (値と単位) のどれが変わっても、検出器の 3 つの値をまとめて設定し直す。
    //  ピクセルサイズを nm⁻¹ で入れているとき、mm に直した値 (PixelSize) は波長とカメラ長にもよるが、旧は波長・カメラ長の変更で Resolution を
    //  直さず、単位の切り替え (radioButtonPixelSizeUnitReal_CheckedChanged) では何も直さなかったので、表の d と同定に使う観測ベクトル
    //  (ReciprocalVectors) が古い分解能のままだった
    //private void WaveLengthControl1_WavelengthChanged(object sender, EventArgs e) // 261105Cl 変更前
    //{
    //    if (dataSet.DataTableSpot.AreaDetector != null)
    //        dataSet.DataTableSpot.AreaDetector.WaveLength = waveLengthControl1.WaveLength;
    //    dataSet.DataTableSpot.ResetDspacing();
    //}
    private void WaveLengthControl1_WavelengthChanged(object sender, EventArgs e) => NumericBoxPixelSize_ValueChanged(sender, e); // 261105Cl 変更

    private void NumericBoxPixelSize_ValueChanged(object sender, EventArgs e)
    {
        if (dataSet.DataTableSpot.AreaDetector != null)
        {// 261105Cl
            dataSet.DataTableSpot.AreaDetector.WaveLength = waveLengthControl1.WaveLength; // 261105Cl 追加
            dataSet.DataTableSpot.AreaDetector.CameraLength = numericBoxCameraLength.Value; // 261105Cl 追加
            dataSet.DataTableSpot.AreaDetector.Resolution = PixelSize; // 261105Cl 字下げ
        }// 261105Cl
        dataSet.DataTableSpot.ResetDspacing();
        discardStaleCandidates(); // 261231Cl 追加
        if (checkBoxShowDebyeRing.Checked) // 261105Cl 追加 (監査 I10): 校正が変わったら Debye リングの半径を計算し直す (面の一覧は作り直さない)
            SetCrystal(); // 261105Cl 追加
    }

    //private void NumericBoxCameraLength_ValueChanged(object sender, EventArgs e) // 261105Cl 変更前
    //{
    //    if (dataSet.DataTableSpot.AreaDetector != null)
    //        dataSet.DataTableSpot.AreaDetector.CameraLength = numericBoxCameraLength.Value;
    //    dataSet.DataTableSpot.ResetDspacing();
    //}
    private void NumericBoxCameraLength_ValueChanged(object sender, EventArgs e) => NumericBoxPixelSize_ValueChanged(sender, e); // 261105Cl 変更
    #endregion

    #region マウスイベント
    /// <summary>261124Cl 追加: 画像の点 pt から画面上 10 px 以内で最も近いスポットの番号 (No)。無ければ -1。座標が有限でないスポットは除く。
    /// 左クリック (選択)・Ctrl + 右クリック (削除)・Shift + 左クリック (角の測定) で共通</summary>
    private int findSpotNear(PointD pt)
    {
        var nearest = dataSet.DataTableSpot.Spots?.Where(s => double.IsFinite(s.X) && double.IsFinite(s.Y))
            .Select(s => (s.No, Distance: (new PointD(s.X, s.Y) - pt).Length)).DefaultIfEmpty((No: -1, Distance: double.MaxValue)).MinBy(s => s.Distance);
        return nearest is { No: >= 0 } n && n.Distance * scalablePictureBoxAdvanced.ZoomAndCenter.Zoom < 10 ? n.No : -1;
    }

    private bool scalablePictureBoxAdvanced1_MouseDown2(object sender, MouseEventArgs e, Crystallography.PointD pt)
    {
        skipEvent = false;
        var p = scalablePictureBoxAdvanced.PseudoBitmap;
        if (p == null)
            return true;

        // 261124Cl 追加 (GitHub #74): Shift + 左クリックで角を測るスポットを選ぶ (端点 → 頂点 → 端点)。4 回目は新しい測定を始める。
        //  ダブルクリックの判定より先に置き、Shift 付きの 2 打目でスポットが増えないようにする (2 打目は何もしない)。
        //  押したままの移動はボタンを離すまで MouseMove2 で消費する (測る操作の途中で画像を動かさない)。押すたびに決め直す (前の押下の MouseUp が届かなくても残らない)
        if (e.Button == MouseButtons.Left)
            angleMouseHeld = ModifierKeys == Keys.Shift;
        if (angleMouseHeld)
        {
            if (e.Clicks >= 2)
                return true;
            updateAngle(); // 表から外れた行 (削除・全消去) を先に捨てる (外れた行の値は読めない)
            // 261124Cl 変更 (作者指示): どのスポットからも離れた所 (画面上 10 px より遠い) を Shift + クリックしたら、選んだ点を全部解除する。
            //  旧 (同日): 空振りでは前の結果を残していた。スポットの近くなら吸着する。3 点そろった後は次の測定の 1 点目。
            //  測定の途中で、もう選んだスポットを指したときは何もしない (同じスポットを 2 度使う A–B–A は作らない)
            var no = findSpotNear(pt);
            if (no < 0 || angleSpots.Count == 3)
                angleSpots.Clear();
            if (no >= 0 && !angleSpots.Any(r => r.No == no))
                angleSpots.Add((DataSetReciPro.DataTableSpotRow)dataSet.DataTableSpot.Rows[no]);
            updateAngle();
            scalablePictureBoxAdvanced.Refresh();
            return true;
        }

        if (e.Button == MouseButtons.Left && e.Clicks == 2)//左ダブルクリック　スポット追加
        {
            skipEvent = true;
            sw.Restart();
            var r = fit(pt, FittingRange);

            if ((new PointD(r.PrmsPv[0], r.PrmsPv[1]) - pt).Length < 10)
            {
                bindingSourceObsSpots.DataMember = "";
                dataSet.DataTableSpot.Add(ModifierKeys == Keys.Control, FittingRange, r.PrmsPv, r.PrmsBg, r.R);
                bindingSourceObsSpots.DataMember = "DataTableSpot";
            }

            bindingSourceObsSpots.Position = dataSet.DataTableSpot.Rows.Count - 1;
            skipEvent = false;
            bindingSourceObsSpots_ListChanged(sender, new ListChangedEventArgs(ListChangedType.ItemAdded, dataSet.DataTableSpot.Rows.Count - 1));
            toolStripStatusLabelIdentifySpot.Text = $"  Fitting time (1 spot): {StatusBarHelper.FormatElapsed(sw.Elapsed)}";
            return true;
        }
        else if (e.Button == MouseButtons.Left && e.Clicks == 1)//左クリック スポット選択
        {
            //var spots = dataSet.DataTableSpot.Spots; // 261124Cl 変更前 (当たり判定は findSpotNear へまとめた)
            //if (spots != null && spots.Any())
            //{
            //    var min = spots.Min(s => (s.X - pt.X) * (s.X - pt.X) + (s.Y - pt.Y) * (s.Y - pt.Y));
            //    if (Math.Sqrt(min) * scalablePictureBoxAdvanced.ZoomAndCenter.Zoom < 10)
            //    {
            //        var num = spots.First(s => (s.X - pt.X) * (s.X - pt.X) + (s.Y - pt.Y) * (s.Y - pt.Y) == min).No;
            var num = findSpotNear(pt); // 261124Cl 変更
            {
                if (num >= 0) // 261124Cl 変更
                {
                    scalablePictureBoxAdvanced.FixZoomAndCenter = true;
                    bindingSourceObsSpots.Position = bindingSourceObsSpots.Find("No", num);
                    scalablePictureBoxAdvanced.FixZoomAndCenter = false;

                    return true;
                }
            }
        }
        else if (e.Button == MouseButtons.Right && ModifierKeys == Keys.Control)//右クリック
        {
            skipEvent = true;
            //var spots = dataSet.DataTableSpot.Spots; // 261124Cl 変更前 (当たり判定は findSpotNear へまとめた)
            //if (spots != null && spots.Count != 0)
            //{
            //    var min = spots.Min(s => (s.X - pt.X) * (s.X - pt.X) + (s.Y - pt.Y) * (s.Y - pt.Y));
            //    if (Math.Sqrt(min) * scalablePictureBoxAdvanced.ZoomAndCenter.Zoom < 10)
            //    {
            //        bindingSourceObsSpots.DataMember = "";
            //        dataSet.DataTableSpot.Remove(spots.First(s => (s.X - pt.X) * (s.X - pt.X) + (s.Y - pt.Y) * (s.Y - pt.Y) == min).No);
            //        bindingSourceObsSpots.DataMember = "DataTableSpot";
            //    }
            //}
            var num = findSpotNear(pt); // 261124Cl 変更
            if (num >= 0)
            {
                bindingSourceObsSpots.DataMember = "";
                dataSet.DataTableSpot.Remove(num);
                bindingSourceObsSpots.DataMember = "DataTableSpot";
            }

            if (dataSet.DataTableSpot.Rows.Count > 0)
                bindingSourceObsSpots.Position = 0;
            skipEvent = false;
            //bindingSourceObsSpots_ListChanged(sender, new ListChangedEventArgs(ListChangedType.ItemDeleted, 0)); // 261126Cl 変更前: スポットの無い所でも削除を知らせ、同定の結果を捨てていた (codex2 の査読 s5)
            bindingSourceObsSpots_ListChanged(sender, new ListChangedEventArgs(num >= 0 ? ListChangedType.ItemDeleted : ListChangedType.Reset, 0)); // 261126Cl
            return true;
        }
        return false;
    }
    #endregion

    #region 画像からスポットを検索、クリア、フィッティング

    /// <summary>
    /// 260524Cl 追加: --capture 用。指定画像 (SrTiO3 SAD の dm3) を読み込み、スポット検出を起動した状態で撮らせる。
    /// スポット検出は非同期かつ画像処理を伴うため、完了判定は GuiCapture 側の画面安定待ち (5秒ごとの画面比較) に委ねる。
    /// 通常操作には影響させず、呼び出し元は GuiCapture に限定する。
    /// </summary>
    internal void PrepareCaptureForGuiAudit(string imagePath)
    {
        if (string.IsNullOrEmpty(imagePath) || !System.IO.File.Exists(imagePath))
            return;
        readImage(imagePath);                                    // 画像読み込み (dm3、同期)
        buttonFindSpots_Click(buttonFindSpots, EventArgs.Empty); // スポット検出を起動 (async、完了は画面安定待ちで判定)
    }

    /// <summary>
    /// 260718Cl 追加: --capture 用。詳細フォーム (FormSpotDetails) を「スポット選択済み・画像＋プロファイルグラフ表示」の
    /// 代表状態にする。<see cref="PrepareCaptureForGuiAudit(string)"/> + 画面安定待ちでスポット検出が完了した後に呼ぶこと。
    /// ダイレクト(000, 1個目)は強度が飽和しプロファイルが潰れる (ユーザー指示) ため避け、2個目以降 = 最初の非ダイレクト
    /// スポットを選ぶ。呼び出し元は GuiCapture に限定する。
    /// </summary>
    internal void PrepareDetailsCaptureForGuiAudit()
    {
        var spots = dataSet.DataTableSpot.Spots;
        if (spots == null || spots.Count == 0) return;

        int selNo = -1;
        for (int i = 0; i < spots.Count; i++)
        {
            var p = dataSet.DataTableSpot.GetPrms(i);
            if (p.Direct) continue; // 1個目 (飽和したダイレクト) を避ける
            selNo = p.No;           // 2個目以降の最初 (= 最初の非ダイレクトスポット)
            break;
        }
        if (selNo < 0) selNo = dataSet.DataTableSpot.GetPrms(0).No; // 全てダイレクトなら先頭

        checkBoxDetailsOfSpot.Checked = true;                 // FormSpotDetails.Visible=true → VisibleChanged → SetData()
        var pos = bindingSourceObsSpots.Find("No", selNo);
        if (pos >= 0) bindingSourceObsSpots.Position = pos;   // CurrentChanged → SetData(false) + 選択スポットへズーム
        FormSpotDetails.SetData();                            // 画像 + 4方向プロファイルグラフを確実に生成
    }

    // 260428Cl async 化: フィッティングループを Task.Run + IProgress<int> でバックグラウンドへ移行 (261230Cl 訂正)
    private async void buttonFindSpots_Click(object sender, EventArgs e) => await findSpots(false); // 260801Cl 変更: 本体を findSpots() へ (同期実行をマクロから使えるようにするため)

    /// <summary>260801Cl 追加 (旧 buttonFindSpots_Click の本体): スポットを検出してフィッティングする。
    /// sync=true ではワーカースレッドを使わず呼び出しスレッド上で実行するので、戻った時点で検出が完了している
    /// (マクロ SpotID.FindSpots() / コマンドライン実行用)。sync=false は従来どおり Task.Run で非同期実行する。
    /// ★ sync=true の経路には await を置かないこと。FindSpots() が UI スレッドから戻り値の Task を同期待ちするため、
    ///    この経路で await が発生すると (継続が UI スレッドに戻れず) デッドロックする。</summary>
    private async Task findSpots(bool sync)
    {
        var p = scalablePictureBoxAdvanced.PseudoBitmap;
        if (p == null || p.SrcValuesGray == null) return;

        clearStatusLabel();
        sw.Restart();
        Enabled = false;
        var spots = ImageProcess.FindSpots(p.SrcValuesGray, p.Width, numericBoxNearestNeighbor.Value, (int)numericBoxNumberOfSpots.Value, dataSet.DataTableSpot.SpotPositions);
        if (DirectSpot.IsNaN)//ダイレクトが未決定の場合
            spots = spots.OrderBy(s => 1 / s.Int).ToList(); //優先順に並び替える。　条件は　①強度が大きい。(③鋭いピークである)
        else//ダイレクトが既に決められている場合
            spots = spots.Where(s => (new PointD(s.X, s.Y) - DirectSpot).Length > numericBoxNearestNeighbor.Value)//ダイレクトに近いものを除去
            .OrderBy(s => 1 / s.Int * (new PointD(s.X, s.Y) - DirectSpot).Length2).ToList(); //優先順に並び替える。　条件は　①なるべく逆格子原点に近い。②強度が大きい。(③鋭いピークである)

        toolStripStatusLabelIdentifySpot.Text = $" Search time ({spots.Count} spots): {StatusBarHelper.FormatElapsed(sw.Elapsed)}   ";
        sw.Restart();

        bindingSourceObsSpots.DataMember = "";

        // 260428Cl UI 状態をスナップショット → Task.Run でバックグラウンド実行
        int width = p.Width, height = p.Height;
        var srcValues = p.SrcValuesGray;
        var fittingRange = FittingRange;
        var nearestNeighbor = numericBoxNearestNeighbor.Value;
        var spotsCount = spots.Count;
        var max = toolStripProgressBar.Maximum;
        // 260801Cl 変更: 同期実行では UI スレッドがこのメソッドの中にいるため、Progress<T>.Report の Post は
        // 抜けるまで処理されず、最後に (完了済みの) プログレスバーを途中値へ巻き戻すだけの無駄になる。同期時は報告しない。
        // 旧: IProgress<int> progress = new Progress<int>(n => toolStripProgressBar.Value = n * max / spotsCount);
        IProgress<int> progress = sync ? null : new Progress<int>(n => toolStripProgressBar.Value = n * max / spotsCount);

        // 260801Cl 変更: 同期実行 (sync=true) ではワーカースレッドに逃がさず、その場でフィッティングする。
        // 旧: var results = await Task.Run(() => { ... }); (常に非同期)
        var results = sync ? fitAll() : await Task.Run(fitAll);

        List<(double[] PrmsPv, double[] PrmsBg, double R)> fitAll()
        {
            int counter = 0;
            return spots.Select(s =>
            {
                progress?.Report(counter++);
                return fitCore(new PointD(s.X, s.Y), fittingRange, width, height, srcValues);
            }).ToList();
        }

        for (int i = 0; i < results.Count; i++)
        {
            double x = results[i].PrmsPv[0], y = results[i].PrmsPv[1];
            for (int j = i + 1; j < results.Count; j++)
            {
                double x1 = results[j].PrmsPv[0], y1 = results[j].PrmsPv[1];

                if ((x1 - x) * (x1 - x) + (y1 - y) * (y1 - y) < nearestNeighbor * nearestNeighbor)
                    results.RemoveAt(j--);
            }
        }

        for (int i = 0; i < results.Count; i++)
            if (!double.IsPositiveInfinity(results[i].R))
                dataSet.DataTableSpot.Add(DirectSpot.IsNaN, fittingRange, results[i].PrmsPv, results[i].PrmsBg, results[i].R);
        toolStripProgressBar.Value = toolStripProgressBar.Maximum;
        bindingSourceObsSpots.DataMember = "DataTableSpot";
        toolStripStatusLabelIdentifySpot.Text += $" Fitting time ({spots.Count} spots): {StatusBarHelper.FormatElapsed(sw.Elapsed)}";
        Enabled = true;
    }

    /// <summary>スポットをフィッティングする。スポット位置のみが指定された場合。</summary>
    private (double[] PrmsPv, double[] PrmsBg, double R) fit(PointD pt, double radius = 0)//260718Cl: 実質効果のない AggressiveInlining を除去
    {
        //画像が読み込まれているか、チェック。
        //if (scalablePictureBoxAdvanced.PseudoBitmap == null || scalablePictureBoxAdvanced.PseudoBitmap.SrcValuesGray == null) // 261230Cl 変更前
        if (scalablePictureBoxAdvanced.PseudoBitmap is not { SrcValuesGray: { } srcValues } p) // 261230Cl 変更
            return (new[] { pt.X, pt.Y, 3, 3, 0, 0, 0 }, new[] { 0.0, 0, 0 }, double.PositiveInfinity);

        if (radius == 0)
            radius = numericBoxFittingRange.Value;

        //return fitCore(pt, radius, scalablePictureBoxAdvanced.PseudoBitmap.Width, scalablePictureBoxAdvanced.PseudoBitmap.Height, scalablePictureBoxAdvanced.PseudoBitmap.SrcValuesGray); // 261230Cl 変更前
        return fitCore(pt, radius, p.Width, p.Height, srcValues); // 261230Cl 変更
    }

    // 260428Cl 追加: UI 非依存の純粋計算版。Task.Run でバックグラウンドから呼べる。
    private static (double[] PrmsPv, double[] PrmsBg, double R) fitCore(PointD pt, double radius, int width, int height, double[] srcValues)
    {
        //外れすぎていないかをチェック (260718Cl: Func 生成をローカル関数に)
        bool exclude(double x, double y) => Math.Abs(pt.X - x) > 1000 || Math.Abs(pt.Y - y) > 1000 ||
                (pt.X - x) * (pt.X - x) + (pt.Y - y) * (pt.Y - y) > radius * radius;

        //検索対象のピクセルを粗く設定
        var margin = 5.0;
        var src = new List<(double[] x, double y)>();
        for (int y = (int)Math.Max(0, pt.Y - radius - margin + 0.5); y < (int)Math.Min(height, pt.Y + radius + margin + 0.5); y++)
            for (int x = (int)Math.Max(0, pt.X - radius - margin + 0.5); x < (int)Math.Min(width, pt.X + radius + margin + 0.5); x++)
                if ((x - pt.X) * (x - pt.X) + (y - pt.Y) * (y - pt.Y) <= (radius + margin) * (radius + margin))
                    src.Add((new double[] { x, y }, srcValues[y * width + x]));
        var srcP = src.AsParallel();

        //1回目. 粗く検索
        var pixels = getPixels(srcP, radius, pt.X, pt.Y);
        var funcs = new MQ.Function[]
            {
                new MQ.Function(MQ.FuncType.PV2E, pt.X, pt.Y, 3.1, 2.9, 0, 0.5, pixels.Sum(p => p.y)),//疑フォークト
                new MQ.Function(MQ.FuncType.Plane, 0, 0, 0)//バックグラウンド
            };
        var r = MQ.Solve(pixels, funcs, MQ.Precision.Low);
        if (double.IsInfinity(r.R) || exclude(r.Prms[0][0], r.Prms[0][1]))
            return (new[] { pt.X, pt.Y, 3.0, 3.0, 0, 0.0, 0 }, new[] { 0.0, 0, 0 }, double.PositiveInfinity);

        //2回目. 普通に検索
        pixels = getPixels(srcP, radius, r.Prms[0][0], r.Prms[0][1]);
        r = MQ.Solve(pixels, funcs, MQ.Precision.Medium);
        if (double.IsInfinity(r.R) || exclude(r.Prms[0][0], r.Prms[0][1]))
            return (new[] { pt.X, pt.Y, 3.0, 3.0, 0, 0.0, 0 }, new[] { 0.0, 0, 0 }, double.PositiveInfinity);

        return (r.Prms[0], r.Prms[1], r.R);
    }

    /// <summary>検索対象のピクセルを設定する</summary>
    private static (double[] x, double y, double w)[] getPixels(IEnumerable<(double[] x, double y)> src, double radius, double cX, double cY)
    {
        var rMax = (radius + Math.Sqrt(0.5)) * (radius + Math.Sqrt(0.5));
        var rMin = (radius - Math.Sqrt(0.5)) * (radius - Math.Sqrt(0.5));
        return src.Select(p =>
        {
            double x = p.x[0] - cX, y = p.x[1] - cY, l2 = x * x + y * y;
            if (l2 < rMin)
                return (p.x, p.y, 1);
            else if (l2 > rMax)
                return (p.x, p.y, 0);
            else
            {
                var vertices = new[] { (x - .5, y - .5), (x + .5, y - .5), (x + .5, y + .5), (x - .5, y + .5) };
                var l = Math.Sqrt(l2);
                vertices = Geometry.GetPolygonDividedByLine(vertices, -x / l, -y / l, -radius);
                return (p.x, p.y, w: vertices.Length > 2 ? Geometry.GetPolygonalArea(vertices) : 0);
            }
        }).Where(p => p.w != 0).ToArray();
    }

    // 261230Cl 変更前: 未使用のためコメントアウト (呼び出しはすべて上の fit(PointD, double))
    ///// <summary>スポットをフィッティングする。初期値を指定。</summary>
    //private (double X0, double Y0, double H1, double H2, double T, double Eta, double A, double B0, double Bx, double By, double R)
    //    fit((double[] x, double y, double w)[] pixels, double x0, double y0, double h1, double h2, double t, double eta, double a, double b0, double bx, double by,
    //    MQ.Precision precision = MQ.Precision.Medium)
    //{
    //    var r = MQ.Solve(pixels, new[] { new MQ.Function(MQ.FuncType.PV2E, x0, y0, h1, h2, t, eta, a), new MQ.Function(MQ.FuncType.Plane, b0, bx, by) }, precision);
    //
    //    if (double.IsInfinity(r.R) || Math.Abs(x0 - r.Prms[0][0]) > 1000 || Math.Abs(y0 - r.Prms[0][1]) > 1000)
    //        return (x0, y0, h1, h2, t, eta, a, b0, bx, by, double.PositiveInfinity);
    //    else
    //        return (r.Prms[0][0], r.Prms[0][1], r.Prms[0][2], r.Prms[0][3], r.Prms[0][4], r.Prms[0][5], r.Prms[0][6], r.Prms[1][0], r.Prms[1][1], r.Prms[1][2], r.R);
    //}

    private void buttonClearSpots_Click(object sender, EventArgs e)
    {
        dataSet.DataTableSpot.Clear();
        spotTableHasLegacyIntensity = false; // 261126Cl 追加: 表を空にしたので旧い定義の行は無い
        scalablePictureBoxAdvanced.Symbols?.RemoveAll(s => s.Tag == tagObsSpot);
        scalablePictureBoxAdvanced.Refresh();
    }

    private void buttonDeleteSpot_Click(object sender, EventArgs e)
    {
        if (bindingSourceObsSpots.Position > -1)
        {
            int no = (int)(((DataRowView)bindingSourceObsSpots.Current).Row[1]);
            if (no > -1)
            {
                skipEvent = true;
                bindingSourceObsSpots.DataMember = "";
                dataSet.DataTableSpot.Remove(no);
                bindingSourceObsSpots.DataMember = "DataTableSpot";
                skipEvent = false;
                bindingSourceObsSpots_ListChanged(sender, new ListChangedEventArgs(ListChangedType.ItemDeleted, 0));
            }
        }
    }

    // 260428Cl async 化: 再フィッティングループを Task.Run + IProgress<int> でバックグラウンドへ移行
    private async void buttonRefit_Click(object sender, EventArgs e)
    {
        if (dataSet.DataTableSpot.Rows.Count == 0) return; // 261231Cl 追加: スポットが無ければ何もしない (例外になり、フォームが無効のまま戻らなかった)
        var p = scalablePictureBoxAdvanced.PseudoBitmap;
        if (p == null || p.SrcValuesGray == null) return;

        Enabled = false;
        sw.Restart();
        bindingSourceObsSpots.DataMember = "";

        // UI 状態をスナップショット
        int width = p.Width, height = p.Height;
        var srcValues = p.SrcValuesGray;
        var spotsSnapshot = dataSet.DataTableSpot.Spots
            .Select((s, i) => (X: s.X, Y: s.Y, Area: dataSet.DataTableSpot.GetPrms(i).Range))
            .ToArray();
        var rowsSnapshot = dataSet.DataTableSpot.Rows.Cast<System.Data.DataRow>().ToArray(); // 261126Cl 追加 (codex2 の査読 s6): 書き戻す前に同じ行か (参照) を確かめる
        var max = toolStripProgressBar.Maximum;
        IProgress<int> progress = new Progress<int>(n => toolStripProgressBar.Value = n * max / spotsSnapshot.Length);

        var results = await Task.Run(() =>
        {
            int counter = 0;
            return spotsSnapshot.Select(s =>
            {
                progress.Report(counter++);
                return fitCore(new PointD(s.X, s.Y), s.Area, width, height, srcValues);
            }).ToArray();
        });

        // 261126Cl 追加 (codex2 の査読 s5): 計算の間に (マクロの LoadFile などで) 画像やスポットの表が替わっていたら書き戻さない
        bool sameInput = ReferenceEquals(scalablePictureBoxAdvanced.PseudoBitmap, p) && ReferenceEquals(p.SrcValuesGray, srcValues)
            && dataSet.DataTableSpot.Rows.Count == spotsSnapshot.Length
            && dataSet.DataTableSpot.Spots.Select((s, i) => s.X == spotsSnapshot[i].X && s.Y == spotsSnapshot[i].Y).All(x => x)
            && Enumerable.Range(0, rowsSnapshot.Length).All(i => ReferenceEquals(dataSet.DataTableSpot.Rows[i], rowsSnapshot[i]) && dataSet.DataTableSpot.GetPrms(i).Range == spotsSnapshot[i].Area); // 261126Cl: 行の参照と計算に使った範囲も
        for (int i = 0; i < results.Length && sameInput; i++) // 261126Cl && sameInput
            //if (!double.IsPositiveInfinity(results[i].R)) // 261126Cl 変更前: NaN も成功扱いだった
            if (double.IsFinite(results[i].R)) // 261126Cl
            {
                var area = dataSet.DataTableSpot.GetPrms(i).Range;
                dataSet.DataTableSpot.SetPrms(i, area, results[i].PrmsPv, results[i].PrmsBg, results[i].R);
                dataSet.DataTableSpot.ResetDspacing();
            }
        // 261126Cl 追加 (codex2 査読 s4 中): 全部の行を今の定義でフィットし直せたら、旧い定義の行は残っていない
        //if (results.Length == dataSet.DataTableSpot.Rows.Count && results.All(r => !double.IsPositiveInfinity(r.R))) // 261126Cl 変更前 (s4 の直しの版)
        if (sameInput && results.All(r => double.IsFinite(r.R)))
            spotTableHasLegacyIntensity = false;

        bindingSourceObsSpots.DataMember = "DataTableSpot";
        toolStripStatusLabelIdentifySpot.Text = $" Fitting time ({dataSet.DataTableSpot.Rows.Count} spots): {StatusBarHelper.FormatElapsed(sw.Elapsed)}";
        Enabled = true;
    }

    #region experimetal
    // 260428Cl async 化: 重い計算 (MQ.Solve + intensity 集計) を Task.Run でバックグラウンドへ移行
    private async void ButtonGlobalFit_Click(object sender, EventArgs e)
    {
        //if (dataSet.DataTableSpot.Spots.Count == 0) return; // 261124Cl 変更前: 全消去の直後は Spots が null を返し、ここで NullReferenceException (codex2 査読)
        if (dataSet.DataTableSpot.Rows.Count == 0) return; // 261124Cl 変更
        var p = scalablePictureBoxAdvanced.PseudoBitmap;
        if (p == null || p.SrcValuesGray == null) return;

        Enabled = false;
        sw.Restart();
        bindingSourceObsSpots.DataMember = "";

        // UI 状態をスナップショット
        int width = p.Width, height = p.Height;
        var srcValues = p.SrcValuesGray;
        var fittingRange = numericBoxFittingRange.Value;

        //まず、現在のスポットのパラメータを取得 && 検索対象のエリアの合計を抽出
        var prmsList = new List<(bool Direct, int No, double Range, double X0, double Y0, double H1, double H2, double Theta, double Eta, double A, double B0, double Bx, double By, double R)>();
        var functions = new List<MQ.Function>();
        var excludedArea = new bool[width * height];//260718Cl 変更: 重複可能な List<int>+Except を bool マスクに
        for (int i = 0; i < dataSet.DataTableSpot.Spots.Count; i++)
        {
            var prms = dataSet.DataTableSpot.GetPrms(i);
            prmsList.Add(prms);
            for (int y = Math.Max(0, (int)(prms.Y0 - prms.Range - 1)); y < Math.Min(height, (int)(prms.Y0 + prms.Range + 2)); y++)
                for (int x = Math.Max(0, (int)(prms.X0 - prms.Range - 1)); x < Math.Min(width, (int)(prms.X0 + prms.Range + 2)); x++)
                    if ((x - prms.X0) * (x - prms.X0) + (y - prms.Y0) * (y - prms.Y0) < prms.Range * prms.Range)
                        excludedArea[x + y * width] = true;

            if (prms.Direct)
            {
                var func1 = new MQ.Function(MQ.FuncType.PV2E, prms.X0, prms.Y0, width * 0.5, height * 0.51, 0.5, 0.5, 100000000);
                var func2 = new MQ.Function(MQ.FuncType.PV2E, prms.X0, prms.Y0, width * 1.0, height * 1.1, 0.5, 0.5, 100000000);
                var func3 = new MQ.Function(MQ.FuncType.PV2E, prms.X0, prms.Y0, width * 2.0, height * 2.1, 0.5, 0.5, 100000000);
                func1.Constraints = func2.Constraints = func3.Constraints = pp => new[] {
                        Math.Min(Math.Max(pp[0], prms.X0 - 100), prms.X0 + 100),//X0
                        Math.Min(Math.Max(pp[1], prms.Y0 - 100), prms.Y0 + 100),//Y0
                        Math.Max(pp[2], 30),//H1
                        Math.Max(pp[3], 30),//H2
                        pp[4],//Theta
                        // Math.Min(Math.Max(pp[5], 0), 1.5),//Eta // 261126Cl 変更前
                        Math.Min(Math.Max(pp[5], 0), 1),//Eta 261126Cl 変更: η は Lorentz の面積比 [0,1]
                        Math.Max(pp[6], 1E-10)//A
                    };
                functions.AddRange(new[] { func1, func2, func3 });
            }
        }

        // 260428Cl Direct スポットが無いと functions が空 → MQ.Solve が null を返してクラッシュしていたバグの修正
        if (functions.Count == 0)
        {
            MessageBox.Show("Global Fit requires a Direct (000) spot to be marked.\r\nNo Direct spot was found in the spot list.",
                "Global Fit", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            toolStripStatusLabelIdentifySpot.Text = "";
            bindingSourceObsSpots.DataMember = "DataTableSpot"; // 261124Cl 追加 (codex2 査読): 外したバインドを戻す。戻さないと表が空のままで、後の全消去なども ListChanged が届かない
            Enabled = true;
            return;
        }

        var intensities = await Task.Run(() =>
        {
            //260718Cl 変更: Except による included 集合の構築をやめ、マスクを直接走査
            // 261231Cl 変更前: 間引く前に全画素の配列を作り、大きな画像では 1 GB 前後を使っていた
            //var pixelsBGList = new List<(double[] x, double y, double w)>();
            //for (int index = 0; index < excludedArea.Length; index++)
            //{
            //    if (excludedArea[index]) continue;
            //    int x = index % width, y = index / width;
            //    if (x > fittingRange && x < width - fittingRange && y > fittingRange && y < height - fittingRange)
            //        pixelsBGList.Add((new double[] { x, y }, srcValues[index], 1));
            //}

            //pixelsBGの数が大きすぎる場合は時間がかかるので、減らす
            //260718Cl 変更: 半減 List を繰り返し再生成せず、必要な 2 の累乗 stride で一度に間引く (残る要素は旧実装と同一)
            // 261231Cl 変更: 先に数えて間隔を決め、使う画素の配列だけを作る (選ぶ画素は同じ)
            bool isBackground(int index) => !excludedArea[index] && index % width is var x && index / width is var y
                && x > fittingRange && x < width - fittingRange && y > fittingRange && y < height - fittingRange;
            int count = 0, stride = 1, n = 0;
            for (int index = 0; index < excludedArea.Length; index++)
                if (isBackground(index)) count++;
            while ((count - 1) / stride + 1 > 50000) stride *= 2; //260718Cl (codex 指摘): 間引き後の要素数 = ceil(count/stride) で見る
            var pixelsBGList = new List<(double[] x, double y, double w)>();
            for (int index = 0; index < excludedArea.Length; index++)
                if (isBackground(index) && n++ % stride == 0)
                    pixelsBGList.Add((new double[] { index % width, index / width }, srcValues[index], 1));
            // 261231Cl 変更前
            /*if (pixelsBGList.Count > 50000)
            {
                //260718Cl 修正 (codex 指摘): 停止判定は「間引き後の要素数 = ceil(count/stride)」で見る。
                //旧 `count / stride`(切り捨て=floor)だと 50001 で止まり旧実装(半減の繰り返し=2の累乗stride)と集合が食い違っていた。
                int stride = 1;
                while ((pixelsBGList.Count - 1) / stride + 1 > 50000) stride *= 2;
                var reduced = new List<(double[] x, double y, double w)>((pixelsBGList.Count - 1) / stride + 1);
                for (int i = 0; i < pixelsBGList.Count; i += stride)
                    reduced.Add(pixelsBGList[i]);
                pixelsBGList = reduced;
            }*/

            var r = MQ.Solve([.. pixelsBGList], [.. functions], MQ.Precision.Low);

            // 260428Cl 解が得られなかった場合は null を返してメインスレッド側でエラー表示
            if (r.Prms == null)
                return null;

            var result = new double[prmsList.Count];
            for (int i = 0; i < prmsList.Count; i++)
            {
                var intensity = 0.0;
                var prms = prmsList[i];
                var h = (prms.H1 + prms.H2) / 2.0 * 8.0;
                if (!(h > 0)) h = prms.Range; // 261124Cl 追加 (C2-01): 旧版で幅が 0 に上書きされた表でも 0 にしない (フィッティング半径で積分する)
                for (int y = Math.Max(0, (int)(prms.Y0 - h - 1)); y < Math.Min(height, (int)(prms.Y0 + h + 2)); y++)
                    for (int x = Math.Max(0, (int)(prms.X0 - h - 1)); x < Math.Min(width, (int)(prms.X0 + h + 2)); x++)
                        if ((x - prms.X0) * (x - prms.X0) + (y - prms.Y0) * (y - prms.Y0) < h * h)
                        {
                            var temp = srcValues[x + y * width];
                            foreach (var pp in r.Prms)
                                temp -= MQ.PseudoVoigt(new double[] { x, y }, pp[0], pp[1], pp[2], pp[3], pp[4], pp[5], pp[6]);
                            intensity += temp;
                        }
                result[i] = intensity;
            }
            return result;
        });

        if (intensities == null)
        {
            MessageBox.Show("Global Fit failed to converge (the background model could not be solved).\r\nCheck that the Direct spot position and Fitting Range are reasonable.",
                "Global Fit", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            toolStripStatusLabelIdentifySpot.Text = "";
            bindingSourceObsSpots.DataMember = "DataTableSpot"; // 261124Cl 追加 (codex2 査読): 同上
            Enabled = true;
            return;
        }

        for (int i = 0; i < prmsList.Count; i++)
        {
            var prms = prmsList[i];
            //dataSet.DataTableSpot.SetPrms(i, prms.Range, new[] { prms.X0, prms.Y0, 0.0, 0.0, 0.0, 0.0, intensities[i] }, new[] { 0.0, 0.0, 0.0 }, 0); // 261124Cl 変更前: 幅 (H1, H2) と θ, η を 0 で上書きしたので、続けて Global Fit すると積分半径が 0 になり全スポットの強度が 0 になった (codex2 査読 C2-01)
            dataSet.DataTableSpot.SetPrms(i, prms.Range, new[] { prms.X0, prms.Y0, prms.H1, prms.H2, prms.Theta, prms.Eta, intensities[i] }, new[] { 0.0, 0.0, 0.0 }, 0); // 261124Cl 変更 (作者の決定): 幅と形は残し、積分強度だけを更新する
        }
        bindingSourceObsSpots.DataMember = "DataTableSpot";

        toolStripStatusLabelIdentifySpot.Text = $" Fitting time ({dataSet.DataTableSpot.Rows.Count} spots): {StatusBarHelper.FormatElapsed(sw.Elapsed)}";
        Enabled = true;
    }


    // 260428Cl async 化: ピクセル積分ループを Task.Run でバックグラウンドへ移行
    private async void buttonDonut_Click(object sender, EventArgs e)
    {
        //if (dataSet.DataTableSpot.Spots.Count == 0) return; // 261124Cl 変更前: 全消去の直後は Spots が null を返し、ここで NullReferenceException (codex2 査読)
        if (dataSet.DataTableSpot.Rows.Count == 0) return; // 261124Cl 変更
        var p = scalablePictureBoxAdvanced.PseudoBitmap;
        if (p == null || p.SrcValuesGray == null) return;

        Enabled = false;
        sw.Restart();
        bindingSourceObsSpots.DataMember = "";

        // UI 状態をスナップショット
        int width = p.Width, height = p.Height;
        var srcValues = p.SrcValuesGray;
        var donutWidth = numericBoxDonut.Value;
        var prmsAll = Enumerable.Range(0, dataSet.DataTableSpot.Spots.Count)
            .Select(i => dataSet.DataTableSpot.GetPrms(i)).ToArray();

        var intensities = await Task.Run(() =>
        {
            var result = new double[prmsAll.Length];
            for (int i = 0; i < prmsAll.Length; i++)
            {
                var prms = prmsAll[i];
                List<double> core = new(), mantle = new();
                double range1 = prms.Range, range2 = range1 + donutWidth;
                for (int y = Math.Max(0, (int)(prms.Y0 - range2 - 2)); y < Math.Min(height, (int)(prms.Y0 + range2 + 2)); y++)
                    for (int x = Math.Max(0, (int)(prms.X0 - range2 - 2)); x < Math.Min(width, (int)(prms.X0 + range2 + 2)); x++)
                    {
                        var r = (x - prms.X0) * (x - prms.X0) + (y - prms.Y0) * (y - prms.Y0);

                        if (r < range1 * range1)
                            core.Add(srcValues[x + y * width]);
                        else if (r < range2 * range2)
                            mantle.Add(srcValues[x + y * width]);
                    }
                //result[i] = core.Sum() - (mantle.Sum() * core.Count / mantle.Count); // 261126Cl 変更前: 環が空 (画像の外) だと NaN を表に入れ、保存した CSV を読めなくなった (codex2 の査読 s6)
                result[i] = mantle.Count > 0 ? core.Sum() - (mantle.Sum() * core.Count / mantle.Count) : double.NaN; // 261126Cl: NaN = 更新しない印
            }
            return result;
        });
        int skippedDonut = 0; // 261126Cl 追加

        for (int i = 0; i < prmsAll.Length; i++)
        {
            var prms = prmsAll[i];
            //dataSet.DataTableSpot.SetPrms(i, prms.Range, new[] { prms.X0, prms.Y0, 0.0, 0.0, 0.0, 0.0, intensities[i] }, new[] { 0.0, 0.0, 0.0 }, 0); // 261124Cl 変更前: 幅 (H1, H2) と θ, η を 0 で上書きしたので、続けて Global Fit すると積分半径が 0 になり全スポットの強度が 0 になった (codex2 査読 C2-01)
            if (!double.IsFinite(intensities[i])) { skippedDonut++; continue; } // 261126Cl 追加: 背景の環に画素が無い行は強度を更新しない
            dataSet.DataTableSpot.SetPrms(i, prms.Range, new[] { prms.X0, prms.Y0, prms.H1, prms.H2, prms.Theta, prms.Eta, intensities[i] }, new[] { 0.0, 0.0, 0.0 }, 0); // 261124Cl 変更 (作者の決定): 幅と形は残し、積分強度だけを更新する
        }
        bindingSourceObsSpots.DataMember = "DataTableSpot";
        toolStripStatusLabelIdentifySpot.Text = $" Fitting time ({dataSet.DataTableSpot.Rows.Count} spots): {StatusBarHelper.FormatElapsed(sw.Elapsed)}";
        if (skippedDonut > 0) // 261126Cl 追加
            //toolStripStatusLabelIdentifySpot.Text += Localization.Loc(en: $"  ({skippedDonut} spots not updated: no background pixels in the ring)", ja: $"  ({skippedDonut} 個のスポットは背景の環に画素が無いので更新しませんでした)"); // 261126Cl 変更前 (理由を言い切っていた。NaN の画素でも起きる。codex2 の査読 s7)
            toolStripStatusLabelIdentifySpot.Text += Localization.Loc(en: $"  ({skippedDonut} spots not updated: the intensity could not be computed)", ja: $"  ({skippedDonut} 個のスポットは強度を算出できなかったので更新しませんでした)"); // 261126Cl
        Enabled = true;
    }

    #endregion

    #endregion 画像からスポットを検索、クリア、フィッティング

    #region スポット情報テーブルに関連するメソッド

    /// <summary>スポット情報テーブルの内容が変更したとき</summary>
    private void bindingSourceObsSpots_ListChanged(object sender, ListChangedEventArgs e)
    {
        if (skipEvent) return;
        // 261126Cl 追加 (codex2 査読 s13 中 4): スポットの行を消すと番号 (No) が振り直されるので、同定の候補 (古い番号で HKL を持つ) を捨てる
        if (e.ListChangedType == ListChangedType.ItemDeleted || dataSet.DataTableSpot.Count == 0)
        {
            //dataSet.DataTableCandidate.Clear(); // 261231Cl 変更前 (候補だけを消し、表の指数が残った)
            clearCandidates(); // 261231Cl 変更: 消した行がまだ表に残っている時点で呼ばれることがあるので、比べずに消す
            spotTableRemovalVersion++; // 261126Cl 追加: 同定中なら、その結果を捨てる
            if (dataSet.DataTableSpot.Count == 0) spotTableHasLegacyIntensity = false; // 261126Cl 追加: 旧い定義の行は残っていない
        }
        discardStaleCandidates(); // 261231Cl 追加
        //scalablePictureBoxAdvanced.Symbols?.RemoveAll(s => s.Tag == tagObsSpot); // 270102Cl 変更前
        scalablePictureBoxAdvanced.Symbols?.RemoveAll(s => s.Tag == tagObsSpot || s.Tag == tagScale); // 270102Cl 変更: スポットが無くなったら、ガイド円も消す (別の画像を読んでも、前の中心の円が残っていた)
        if (dataSet.DataTableSpot.Spots != null)
        {
            var current = -1;
            if (bindingSourceObsSpots.Current is DataRowView view)
                current = (int)view.Row["No"];

            var direct = dataSet.DataTableSpot.DirectSpotPosition;
            for (int i = 0; i < dataSet.DataTableSpot.Spots.Count; i++)
            {
                var p = dataSet.DataTableSpot.GetPrms(i);
                // 261230Cl 変更前
                //var symbol = !p.Direct ?
                //    new ScalablePictureBox.Symbol(i.ToString(), new PointD(p.X0, p.Y0), p.Range, Color.LightBlue, 5, Color.LightBlue, Color.DarkBlue) :
                //    new ScalablePictureBox.Symbol(i.ToString(), new PointD(p.X0, p.Y0), p.Range, Color.Pink, 5, Color.Pink, Color.DarkRed);
                //symbol.Tag = tagObsSpot;
                //symbol.Bold = i == current;
                //scalablePictureBoxAdvanced.Symbols.Add(symbol);
                var (color, darkColor) = p.Direct ? (Color.Pink, Color.DarkRed) : (Color.LightBlue, Color.DarkBlue); // 261230Cl 変更: 違うのは色だけ
                scalablePictureBoxAdvanced.Symbols.Add(new ScalablePictureBox.Symbol(i.ToString(), new PointD(p.X0, p.Y0), p.Range, color, 5, color, darkColor)
                    { Tag = tagObsSpot, Bold = i == current, SymbolVisible = checkBoxShowObsSpotSymbol.Checked, LabelVisible = checkBoxShowObsSpotLabel.Checked }); // 261230Cl 変更 // 270102Cl 変更: 表示のチェックに合わせる (作り直すたびに、消した記号・番号が戻っていた)
            }

            //scalablePictureBoxAdvanced.Symbols?.RemoveAll(s => s.Tag == tagScale); // 270102Cl 変更前 (上へ移した)
            if (checkBoxGuideCircles.Checked)
            {
                var max = (int)(scalablePictureBoxAdvanced.PseudoBitmap.Width / 2 / 50);
                //var step = 50 / scalablePictureBoxAdvanced.ZoomAndCenter.Zoom;
                for (int i = 1; i < max; i++)
                    scalablePictureBoxAdvanced.Symbols.Add(new ScalablePictureBox.Symbol("", direct, 50 * i, Color.Yellow) { Tag = tagScale });
            }
        }
        setDebyeRings(); // 261105Cl 追加 (監査 I10): 直接スポットの位置・校正 (ResetDspacing で d が書き換わる) が変わったら、Debye リングもガイド円と同じく置き直す
        updateAngle(); // 261124Cl 追加 (GitHub #74): 再フィット・Ctrl+矢印の移動・削除に角の表示を追従させる

        scalablePictureBoxAdvanced.Refresh();
        if (FormSpotDetails != null && FormSpotDetails.Visible)
            FormSpotDetails.SetData(false);
    }


    /// <summary>スポット情報テーブルのカレントが変更したとき</summary>
    private void bindingSourceSpot_CurrentChanged(object sender, EventArgs e)
    {
        if (skipEvent) return;

        if (bindingSourceObsSpots.Current is DataRowView view)
        {
            var index = ((int)view.Row["No"]);
            if (index < 0 || index >= dataSet.DataTableSpot.Spots.Count)
                return;

            //選択スポットをボールドに変更
            foreach (var s in scalablePictureBoxAdvanced.Symbols)
                if (s.Tag == tagObsSpot)
                    s.Bold = s.Label == index.ToString();

            //中心位置をシフト
            var spot = dataSet.DataTableSpot.Spots[index];
            var center = new PointD(spot.X, spot.Y);
            scalablePictureBoxAdvanced.ZoomAndCenter = (scalablePictureBoxAdvanced.ZoomAndCenter.Zoom, center);


            scalablePictureBoxAdvanced.Refresh();
            if (FormSpotDetails.Visible)
                FormSpotDetails.SetData(false);
        }
    }

    private void dataGridViewSpots_CellContentClick(object sender, DataGridViewCellEventArgs e)
    {
        if (dataSet.DataTableSpot.Rows.Count > 0 && e.RowIndex >= 0)
        {
            var pos = bindingSourceObsSpots.Position;
            var view = (DataRowView)bindingSourceObsSpots.Current;
            var currentIndex = (int)view.Row[1];
            if (!view.IsNew)
            {
                //Directチェックボックスを押したとき
                if (e.ColumnIndex == 0)
                {
                    skipEvent = true;
                    dataSet.DataTableSpot.SetDirectNo(currentIndex);
                    bindingSourceObsSpots.Position = pos;
                    skipEvent = false;
                    bindingSourceObsSpots_ListChanged(sender, new ListChangedEventArgs(ListChangedType.ItemChanged, pos));
                }
                //Fitボタンを押したとき
                //else if (dataGridViewSpots.Columns[e.ColumnIndex].HeaderText.Contains("Fit")) // 261105Cl 変更前
                // 261105Cl 変更 (監査 #37): 見出しの文字列でなく列そのもので判定する。見出しは resx で訳される (de "Anp."、fr "Ajust."、zh "拟合" など) ので、
                //  英語と ja (訳なし) 以外の 9 言語ではボタンを押しても何も起きなかった
                else if (dataGridViewSpots.Columns[e.ColumnIndex] == Column1) // 261105Cl
                {
                    sw.Restart();
                    skipEvent = true;
                    var p = dataSet.DataTableSpot.GetPrms(currentIndex);
                    var range = p.Range;
                    var r = fit(new PointD(p.X0, p.Y0), range);
                    dataSet.DataTableSpot.SetPrms(currentIndex, range, r.PrmsPv, r.PrmsBg, r.R);
                    dataSet.DataTableSpot.ResetDspacing(); // 261231Cl 追加: 位置が動いたので d 値も直す (直接スポットなら全部の d 値)
                    skipEvent = false;
                    bindingSourceObsSpots_ListChanged(sender, new ListChangedEventArgs(ListChangedType.ItemChanged, pos));
                    toolStripStatusLabelIdentifySpot.Text = $"  Fitting time (1 spot): {StatusBarHelper.FormatElapsed(sw.Elapsed)}";
                }
            }
        }
    }

    /// <summary>番号の欄がダブルクリックされたとき画像を拡大</summary>

    //private void DataGridViewSpots_RowHeaderMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e) // 261231Cl 変更前: 行のヘッダーは表示していないので、働かなかった
    private void DataGridViewSpots_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e) // 261231Cl 変更
    {
        //if (dataSet.DataTableSpot.Rows.Count > 0 && e.RowIndex >= 0) // 261231Cl 変更前
        if (dataSet.DataTableSpot.Rows.Count > 0 && e.RowIndex >= 0 && e.ColumnIndex == noDataGridViewTextBoxColumn.Index && e.Button == MouseButtons.Left) // 261231Cl 変更
        {
            var index = (int)((DataRowView)bindingSourceObsSpots.Current)["No"];
            var center = new PointD(dataSet.DataTableSpot.SpotPositions[index].X, dataSet.DataTableSpot.SpotPositions[index].Y);
            scalablePictureBoxAdvanced.ZoomAndCenter = (scalablePictureBoxAdvanced.ZoomAndCenter.Zoom * 2, center);
        }
    }


    private void ButtonResetRangeForAllSpots_Click(object sender, EventArgs e)
    {
        bindingSourceObsSpots.DataMember = "";
        for (int i = 0; i < dataSet.DataTableSpot.Rows.Count; i++)
        {
            (_, _, _, double X0, double Y0, double H1, double H2, double Theta, double Eta, double A, double B0, double Bx, double By, double R)
                = dataSet.DataTableSpot.GetPrms(i);
            dataSet.DataTableSpot.SetPrms(i, numericBoxFittingRange.Value, new[] { X0, Y0, H1, H2, Theta, Eta, A }, new[] { B0, Bx, By }, R);

        }
        bindingSourceObsSpots.DataMember = "DataTableSpot";
    }

    #endregion スポット情報テーブルに関連するメソッド

    #region　スポット情報のコピー、保存、読み込み

    private void buttonCopyToClipboard_Click(object sender, EventArgs e)
    {
        //if (dataSet.DataTableSpot.Rows.Count > 1) // 261105Cl 変更前
        if (dataSet.DataTableSpot.Rows.Count > 0) // 261105Cl 変更 (監査 I9): スポットが 1 個 (ダイレクトだけ) のときも Copy/Save する (旧は 1 個だと何もしなかった)
        {
            // 260801Cl 変更: テキスト生成を GetSpotListText() に移し、マクロ SpotID.SpotList() と同一内容にした。
            // 旧: ここで StringBuilder に組み立て、CSV 保存時は sb.ToString().Replace('\t', ',') していた。
            if ((sender as Button).Name.Contains("Clipboard"))
                Clipboard.SetDataObject(GetSpotListText('\t'));
            else
            {
                var dlg = new SaveFileDialog { Filter = "*.csv|*.csv" };
                if (dlg.ShowDialog() == DialogResult.OK)
                    using (var sw = new StreamWriter(dlg.FileName, false, Encoding.GetEncoding("UTF-8")))
                        sw.Write(GetSpotListText(','));
            }
        }
    }

    /// <summary>260801Cl 追加: 観測スポット表のテキストを生成して返す (delimiter が '\t' なら TSV, ',' なら CSV)。
    /// 出力される列は dataGridViewSpots の表示列に従い、CSV は File &gt; Load / マクロ SpotID.LoadFile() で読み戻せる。
    /// 数値の書式は GUI の表示 (現在のカルチャ) に従う点に注意 (読み戻し側 readCSV も同じ規約)。
    /// 261105Cl 変更 (監査 I9): CSV (delimiter が ',') の数値は InvariantCulture (小数点 '.') で書く。小数点が ',' の地域 (de, fr ほか) では
    /// 区切りの ',' と小数点が混ざって列がずれ、自分で保存した CSV を読み戻せなかった。TSV (クリップボード) は従来どおり現在のカルチャ</summary>
    public string GetSpotListText(char delimiter = ',')
    {
        var culture = delimiter == ',' ? System.Globalization.CultureInfo.InvariantCulture : System.Globalization.CultureInfo.CurrentCulture; // 261105Cl 追加
        var sb = new StringBuilder();
        //sb.Append("Direct" + delimiter); // 261126Cl 変更前 (4 行)
        //for (int i = 1; i < dataGridViewSpots.Columns.Count - 1; i++)
        //    if (dataGridViewSpots.Columns[i].Visible)
        //        sb.Append(dataGridViewSpots.Columns[i].HeaderText + delimiter);
        // 261126Cl 変更 (作者の決定 11-26): CSV の見出しは固定の 1 行。先頭を Direct_v2 (旧い定義の行が混ざっていれば Direct_v2_mixed) にして、
        //  2D 擬 Voigt の A・η の定義を替えた版のファイルだと分かるようにする (旧版は 1 行目が "Direct," でないので読まない = 旧い定義として誤読しない)。
        //  列名は画面の見出し (言語ごとの訳。日本語は改行を含み、CSV の 1 行目が割れていた) ではなく列のデータの名前。クリップボード (TSV) は画面の見出しのまま (改行は空白に)
        sb.Append((delimiter == ',' ? (spotTableHasLegacyIntensity ? "Direct_v2_mixed" : "Direct_v2") : "Direct") + delimiter);
        for (int i = 1; i < dataGridViewSpots.Columns.Count - 1; i++)
            if (delimiter == ',' || dataGridViewSpots.Columns[i].Visible) // 261126Cl 変更 (codex2 査読 s4 中): CSV は非表示の列も書く (読み込みは列の位置で読むので、列を隠すと値がずれていた)
                sb.Append((delimiter == ',' ? dataGridViewSpots.Columns[i].DataPropertyName : dataGridViewSpots.Columns[i].HeaderText.Replace("\r", "").Replace('\n', ' ')) + delimiter);
        sb.Append("\r\n");

        // 260801Cl 修正: 行ループの上限が Rows.Count - 1 で、末尾の 1 スポットが常に落ちていた
        // (AllowUserToAddRows = false なので新規行プレースホルダは存在せず、-1 する理由が無い。Designer.cs L267)。
        // 旧: for (int j = 0; j < dataGridViewSpots.Rows.Count - 1; j++)
        for (int j = 0; j < dataGridViewSpots.Rows.Count; j++)
        {
            sb.Append(((bool)dataGridViewSpots[0, j].Value ? "*" : "") + delimiter);
            for (int i = 1; i < dataGridViewSpots.ColumnCount - 1; i++)
                if (delimiter == ',' || dataGridViewSpots.Columns[i].Visible) // 261126Cl 変更: 同上
                    //sb.Append(dataGridViewSpots[i, j].Value.ToString() + delimiter); // 261105Cl 変更前
                    sb.Append(Convert.ToString(dataGridViewSpots[i, j].Value, culture) + delimiter); // 261105Cl
            sb.Append("\r\n");
        }
        return sb.ToString();
    }

    /// <summary>260723Cl 追加: 候補方位リスト (全候補×全grain の結晶名・オイラー角(Z-X-Z)・回転行列・残差・スポット割当) を
    /// TSV でクリップボードにコピー、または CSV でファイルに保存する (File メニューの Copy/Save 配下)。
    /// 数値は InvariantCulture (小数点=ピリオド)、CSV は引用符エスケープ付きで外部ツール交換に耐える形式とする (codex 指摘)。</summary>
    private void copyOrSaveCandidateListToolStripMenuItem_Click(object sender, EventArgs e)
    {
        if (dataSet.DataTableCandidate.Rows.Count == 0)
            return;

        // 260801Cl 変更: 行生成を GetCandidateListText() に移し、マクロ SpotID.CandidateList() と同一内容を返すようにした。
        if ((sender as ToolStripMenuItem).Name.Contains("copy"))
            Clipboard.SetDataObject(GetCandidateListText('\t'));
        else
        {
            var dlg = new SaveFileDialog { Filter = "*.csv|*.csv" };
            if (dlg.ShowDialog() == DialogResult.OK)
                using (var sw = new StreamWriter(dlg.FileName, false, Encoding.UTF8))
                    sw.Write(GetCandidateListText(','));
        }
    }

    /// <summary>260801Cl 追加: 候補方位リストのテキストを生成して返す (delimiter が '\t' なら TSV, ',' なら CSV)。
    /// GUI の File &gt; Copy/Save とマクロ SpotID.CandidateList() が完全に同じ内容を返すよう、行生成をここへ集約した。
    /// 候補が存在しない場合はヘッダ行のみを返す。</summary>
    public string GetCandidateListText(char delimiter = ',')
    {
        var inv = System.Globalization.CultureInfo.InvariantCulture;
        var rows = new List<string[]>
        {
            new[] { "CandidateRank", "GrainIndex", "Crystal", "EulerZXZ_phi(deg)", "EulerZXZ_theta(deg)", "EulerZXZ_psi(deg)",
                    "R11", "R12", "R13", "R21", "R22", "R23", "R31", "R32", "R33",
                    "ResidualMeanSquared(nm^-2)", "AssignedSpots", "Assignments (spotNo: h k l)" }
        };
        for (int i = 0; i < dataSet.DataTableCandidate.Rows.Count; i++)
        {
            var grains = (List<Grain>)dataSet.DataTableCandidate.Rows[i]["Candidate"];
            for (int j = 0; j < grains.Count; j++)
            {
                var g = grains[j];
                var (phi, theta, psi) = Euler.FromMatrix(g.Rotation);
                var m = g.Rotation;
                rows.Add([i.ToString(inv), j.ToString(inv), g.CrystalName ?? "",
                    (phi / Math.PI * 180).ToString(inv), (theta / Math.PI * 180).ToString(inv), (psi / Math.PI * 180).ToString(inv),
                    m.E11.ToString(inv), m.E12.ToString(inv), m.E13.ToString(inv),
                    m.E21.ToString(inv), m.E22.ToString(inv), m.E23.ToString(inv),
                    m.E31.ToString(inv), m.E32.ToString(inv), m.E33.ToString(inv),
                    g.Residual.ToString(inv), g.Indices.Length.ToString(inv),
                    string.Join("; ", g.Indices.Select(index => $"{index.No}: {index.H} {index.K} {index.L}"))]);
            }
        }

        //カンマ・引用符・改行を含むフィールド (結晶名等) は RFC 4180 流に引用符で囲む (TSV はタブ区切りのため対象外)
        var esc = new Func<string, string>(s => delimiter == ',' && (s.Contains(',') || s.Contains('"') || s.Contains('\n')) ? $"\"{s.Replace("\"", "\"\"")}\"" : s);
        return string.Join("\r\n", rows.Select(r => string.Join(delimiter, r.Select(esc)))) + "\r\n";
    }

    private void readCSV(string filename)
    {
        if (scalablePictureBoxAdvanced.PseudoBitmap == null || scalablePictureBoxAdvanced.PseudoBitmap.SrcValuesGray == null)
            return;
        try
        {
            bindingSourceObsSpots.DataMember = "";
            //var f = new Func<string, double>(x => Convert.ToDouble(x)); // 261105Cl 変更前
            var f = new Func<string, double>(x => Convert.ToDouble(x, System.Globalization.CultureInfo.InvariantCulture)); // 261105Cl 変更 (監査 I9): GetSpotListText の CSV と同じ InvariantCulture で読む

            var dataList = new List<string[]>();
            bool legacy = false; // 261126Cl 追加
            int headerLines = 0; // 261126Cl 追加: 旧い見出しの続きとして読み飛ばした行の数
            using (var sr = new StreamReader(filename))
            {
                //if (sr.ReadLine().StartsWith("Direct,")) // 261126Cl 変更前 (3 行)
                //    while (sr.Peek() > -1)
                //        dataList.Add(sr.ReadLine().Split(new[] { ',' }));
                // 261126Cl 変更 (作者の決定 11-26): Direct_v2 (今の定義) と Direct_v2_mixed (旧い定義の行を含む) と旧い Direct (v.4.955 より前) を読む。
                //  旧い見出しは日本語の列名に改行を含むので、データの行 (2 列目が整数の番号) が始まるまでの行は見出しの続きとして読み飛ばす
                var first = sr.ReadLine() ?? "";
                bool v2 = first.StartsWith("Direct_v2,") || first.StartsWith("Direct_v2_mixed,");
                bool jaSplitHeader = !v2 && first.TrimEnd(',', ' ').EndsWith("範囲"); // 261126Cl 追加: 旧版の日本語の見出し「…,範囲 / (半径),…」が改行で割れている
                legacy = first.StartsWith("Direct_v2_mixed,") || (!v2 && first.StartsWith("Direct,"));
                if (v2 || first.StartsWith("Direct,"))
                {
                    bool inData = v2;
                    while (sr.Peek() > -1)
                    {
                        var cells = sr.ReadLine().Split(new[] { ',' });
                        // 旧い見出しの続き (日本語の列名の改行で割れた行。高々 2 行) だけを読み飛ばす。それより多い・データの後の不正な行は下の検査で失敗にする (codex2 査読 s4 中)
                        // 261126Cl 変更 (codex2 の査読 s5): データの行の 1 列目は Direct の印 ("" か "*")。見出しの続きは列名で始まるので、それで見分ける (先頭のデータの行の No が壊れていても黙って捨てない)
                        //if (!inData && headerLines < 2 && !(cells.Length >= 14 && int.TryParse(cells[1], System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out _)))
                        //if (!inData && headerLines < 2 && cells[0] != "" && cells[0] != "*") // 261126Cl 変更前 (s5 の直しの版): Direct の印が壊れた先頭の行も黙って捨てた
                        // 261126Cl 変更 (codex2 の査読 s6): 見出しの続きは、旧版の日本語の列名「範囲\n(半径)」「A\n(強度)」が割れた行だけ (ほかの言語の列名に改行は無い)
                        // 261126Cl (codex2 の査読 s7): 1 行目が「範囲」で途中で切れた日本語の見出しのときだけ、17 列に満たない続きの行を読み飛ばす
                        if (!inData && jaSplitHeader && headerLines < 2 && cells.Length < 17 && (cells[0] == "(半径)" || cells[0] == "(強度)"))
                        {
                            headerLines++;
                            continue;
                        }
                        inData = true;
                        dataList.Add(cells);
                    }
                }
                else
                {// 261105Cl
                    // 261105Cl 追加 (監査 I9): スポット一覧でない CSV は知らせる (旧は黙って戻り、下の DataMember を戻さないので表が空のままだった。戻すのは finally で)
                    MessageBox.Show(this, Localization.Loc(en: "This CSV file is not a spot list saved by Spot ID v2 (its first line must start with \"Direct\").", // 261105Cl 追加
                        ja: "この CSV ファイルは Spot ID v2 で保存したスポット一覧ではありません (1 行目が \"Direct\" で始まる必要があります)。",
                        de: "Diese CSV-Datei ist keine mit Spot ID v2 gespeicherte Reflexliste (die erste Zeile muss mit \"Direct\" beginnen).",
                        fr: "Ce fichier CSV n'est pas une liste de taches enregistrée par Spot ID v2 (sa première ligne doit commencer par \"Direct\").",
                        es: "Este archivo CSV no es una lista de manchas guardada por Spot ID v2 (su primera línea debe empezar por \"Direct\").",
                        pt: "Este arquivo CSV não é uma lista de pontos salva pelo Spot ID v2 (a primeira linha deve começar com \"Direct\").",
                        it: "Questo file CSV non è un elenco di spot salvato da Spot ID v2 (la prima riga deve iniziare con \"Direct\").",
                        ru: "Этот CSV-файл не является списком рефлексов, сохранённым Spot ID v2 (первая строка должна начинаться с \"Direct\").",
                        zhHans: "此 CSV 文件不是由 Spot ID v2 保存的斑点列表 (第一行必须以 \"Direct\" 开头)。",
                        zhHant: "此 CSV 檔案不是由 Spot ID v2 儲存的斑點清單 (第一行必須以 \"Direct\" 開頭)。",
                        ko: "이 CSV 파일은 Spot ID v2에서 저장한 스폿 목록이 아닙니다 (첫 줄이 \"Direct\"로 시작해야 합니다)."));
                    return; // 261105Cl 字下げ
                }// 261105Cl
            }

            // 261126Cl 追加 (codex2 の査読 s6): 並べる前に各行の列数・末尾の空・No を検査する (列を隠した旧いファイルで、列不足の案内より先に並べ替えが失敗していた)
            foreach (var d in dataList)
            {
                if (d.Length != 17) throw new FormatException($"A spot row has {d.Length} columns (17 expected). Spot lists saved with hidden columns cannot be read; save them again with all columns shown.");
                if (d[16] != "") throw new FormatException($"Unexpected text after the last column: {d[16]}");
                if (!int.TryParse(d[1], System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out _)) throw new FormatException($"Invalid spot number: {d[1]}");
            }
            dataList.Sort((a, b) =>
            {
                //var c = Convert.ToInt32(a[1]) - Convert.ToInt32(b[1]); // 261126Cl 変更前 (2 行)
                //return (c > 0) ? 1 : (c < 0) ? -1 : 0;
                return int.Parse(a[1], System.Globalization.CultureInfo.InvariantCulture).CompareTo(int.Parse(b[1], System.Globalization.CultureInfo.InvariantCulture)); // 261126Cl: 検査済みの No で
            });

            var offset = dataSet.DataTableSpot.Rows.Count; // 261105Cl 追加 (監査 I9): 既にスポットがあるときは後ろに足されるので、hkl を書く行をずらす (旧は先頭の行に書いていた)
            // 261126Cl 追加 (codex2 査読 s4 高・中): 全行を変換して確かめてから足す (途中の行が壊れていると、前の行だけ足されて再試行で重複していた)。
            //  値は有限であること (θ が Infinity だと角度を π ずつ戻すループが終わらなかった)
            var parsed = new List<(bool Direct, double[] V, string Hkl)>();
            foreach (var d in dataList)
            {
                //if (d.Length < 14) throw new FormatException($"Too few columns ({d.Length}) in a spot row."); // 261126Cl 変更前 (s4 の直しの版)
                // 261126Cl 変更 (codex2 の査読 s5): 全列 (Direct, No, Range〜R, d, hkl) + 末尾の空 = 17。旧版で列を隠して保存したファイルは位置で読むと値がずれるので断る
                if (d.Length != 17) throw new FormatException($"A spot row has {d.Length} columns (17 expected). Spot lists saved with hidden columns cannot be read; save them again with all columns shown.");
                if (d[0] != "" && d[0] != "*") throw new FormatException($"Invalid Direct mark in a spot row: {d[0]}");
                if (!int.TryParse(d[1], System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out _)) throw new FormatException($"Invalid spot number: {d[1]}");
                var v = new double[12];
                for (int k = 0; k < 12; k++)
                    //if (!double.IsFinite(v[k] = f(d[k + 2]))) throw new FormatException($"Non-finite value in a spot row: {d[k + 2]}"); // 261126Cl 変更前 (s4 の直しの版)
                    // 261126Cl: R (k = 11) の +∞ はフィットの失敗の印 (手で置いたスポット)。アプリ自身が書くので許す
                    if (!double.IsFinite(v[k] = f(d[k + 2])) && !(k == 11 && double.IsPositiveInfinity(v[k]))) throw new FormatException($"Non-finite value in a spot row: {d[k + 2]}");
                parsed.Add((d[0] == "*", v, d.Length == 17 ? d[15] : ""));
            }
            // 261126Cl 追加: 空の表に読み込んだらそのファイルの印を、足したときは旧い定義の行が混ざるかを引き継ぐ。1 行も足さないときは変えない
            if (parsed.Count > 0)
                spotTableHasLegacyIntensity = (offset > 0 && spotTableHasLegacyIntensity) || legacy;
            for (int i = 0; i < parsed.Count; i++)
            {
                //var d = dataList[i]; // 261126Cl 変更前 (3 行。上で変換済み)
                //(double Range, double X0, double Y0, double H1, double H2, double Theta, double Eta, double A, double B0, double Bx, double By, double R) =
                //DataSetReciPro.DataTableSpotDataTable.ConvertPrmsToOriginalValues(f(d[2]), f(d[3]), f(d[4]), f(d[5]), f(d[6]), f(d[7]), f(d[8]), f(d[9]), f(d[10]), f(d[11]), f(d[12]), f(d[13]));
                var v = parsed[i].V; // 261126Cl
                (double Range, double X0, double Y0, double H1, double H2, double Theta, double Eta, double A, double B0, double Bx, double By, double R) =
                DataSetReciPro.DataTableSpotDataTable.ConvertPrmsToOriginalValues(v[0], v[1], v[2], v[3], v[4], v[5], v[6], v[7], v[8], v[9], v[10], v[11]); // 261126Cl

                dataSet.DataTableSpot.Add(parsed[i].Direct, Range, X0, Y0, H1, H2, Theta, Eta, A, B0, Bx, By, R); // 261126Cl d[0] == "*" → parsed[i].Direct
                //if (d.Length == 17 && d[15] != "") // 261126Cl 変更前
                if (parsed[i].Hkl != "") // 261126Cl
                    //dataSet.DataTableSpot.SetHKL(i, d[15]); // 261105Cl 変更前
                    //dataSet.DataTableSpot.SetHKL(offset + i, d[15]); // 261105Cl // 261126Cl 変更前
                    dataSet.DataTableSpot.SetHKL(offset + i, parsed[i].Hkl); // 261126Cl

            }

            //bindingSourceObsSpots.DataMember = "DataTableSpot"; // 261105Cl 変更前 (下の finally へ。例外・途中の return でも戻す)
            scalablePictureBoxAdvanced.Refresh();
            // 261126Cl 追加: 旧い定義の A・η は換算しないで読んだことを知らせる (マクロの LoadFile も通るので MessageBox は出さない)
            //if (legacy) // 261126Cl 変更前 (s4 の直しの版)
            if (legacy && parsed.Count > 0) // 261126Cl (codex2 の査読 s5): 見出しだけの旧い CSV では知らせない
                toolStripStatusLabelFindSpot.Text = Localization.Loc(
                    en: "Loaded a spot list with the old definition of A and η (before v.4.955). They are not converted; refit the spots to compare intensities.",
                    ja: "旧い定義 (v.4.955 より前) の A・η を含むスポット一覧を読み込みました。換算はしていません。強度を比べるにはスポットをフィットし直してください。");
        }
        //catch { MessageBox.Show("File open error"); } // 261105Cl 変更前
        catch (Exception ex) // 261105Cl 変更: 11 言語に
        {
            MessageBox.Show(this, Localization.Loc(en: "Could not read the file:", ja: "ファイルを読み込めませんでした:", de: "Die Datei konnte nicht gelesen werden:", // 261105Cl
                fr: "Impossible de lire le fichier :", es: "No se pudo leer el archivo:", pt: "Não foi possível ler o arquivo:", it: "Impossibile leggere il file:",
                ru: "Не удалось прочитать файл:", zhHans: "无法读取文件:", zhHant: "無法讀取檔案:", ko: "파일을 읽을 수 없습니다:") + "\r\n" + filename + "\r\n" + ex.Message);
        }
        finally { bindingSourceObsSpots.DataMember = "DataTableSpot"; } // 261105Cl 追加 (監査 I9): 旧は例外・スポット一覧でない CSV のとき "" のまま残り、表が空になった
    }

    #endregion

    #region スポット同定
    private void buttonIdentifySpots_Click(object sender, EventArgs e)
    {
        // 261105Cl 追加 (監査 #30): 画像が無い・スポットが 2 個未満・結晶が未選択のときは始めない (マクロの Identify() と同じ条件)。
        //  旧は画像の読込前に押すと identifySpots の p.Width で、スポット 0 個だと ReciprocalVectors が null で例外になり、
        //  完了ハンドラの e.Result の参照でさらに例外になって、主窓が無効 (FormMain.Enabled = false) のまま戻らなかった
        if (scalablePictureBoxAdvanced.PseudoBitmap == null || dataSet.DataTableSpot.Rows.Count < 2) // 261105Cl 追加
        {
            MessageBox.Show(this, Localization.Loc(en: "Load a diffraction pattern and register at least two spots before identifying.", // 261105Cl 追加
                ja: "同定の前に回折図形を読み込み、スポットを 2 個以上登録してください。",
                de: "Laden Sie vor der Identifizierung ein Beugungsbild und registrieren Sie mindestens zwei Reflexe.",
                fr: "Chargez un cliché de diffraction et enregistrez au moins deux taches avant l'identification.",
                es: "Cargue un patrón de difracción y registre al menos dos manchas antes de identificar.",
                pt: "Carregue um padrão de difração e registre pelo menos dois pontos antes de identificar.",
                it: "Caricare un pattern di diffrazione e registrare almeno due spot prima dell'identificazione.",
                ru: "Перед идентификацией загрузите дифракционную картину и отметьте не менее двух рефлексов.",
                zhHans: "识别前请先读入衍射图样并登记至少两个斑点。", zhHant: "識別前請先讀入繞射圖樣並登錄至少兩個斑點。",
                ko: "식별하기 전에 회절 패턴을 불러오고 스폿을 두 개 이상 등록하세요."));
            return; // 261105Cl 追加
        }
        //var crystals = FormMain.listBox.SelectedItems.Cast<Crystal>().ToList(); // 261105Cl 追加 (旧は RunWorkerAsync の引数で直接作っていた) // 261126Cl 変更前
        //if (crystals.Count == 0) // 261105Cl 追加 // 261126Cl 変更前
        // 261126Cl 変更 (作者の決定 11-26): 同定には主画面の編集中の値 (FormMain.Crystals = 回折シミュレータと同じ) を使う。UI スレッドでここで取る
        var phases = captureIdentificationPhases();
        if (phases is null) return; // 格子・空間群が不正 (理由はステータスバー)
        if (phases.Count == 0)
        {
            MessageBox.Show(this, Localization.Loc(en: "Select at least one crystal in the crystal list of the main window.", // 261105Cl 追加
                ja: "メインウィンドウの結晶リストで結晶を 1 つ以上選んでください。",
                de: "Wählen Sie in der Kristallliste des Hauptfensters mindestens einen Kristall aus.",
                fr: "Sélectionnez au moins un cristal dans la liste des cristaux de la fenêtre principale.",
                es: "Seleccione al menos un cristal en la lista de cristales de la ventana principal.",
                pt: "Selecione pelo menos um cristal na lista de cristais da janela principal.",
                it: "Selezionare almeno un cristallo nell'elenco dei cristalli della finestra principale.",
                ru: "Выберите хотя бы один кристалл в списке кристаллов главного окна.",
                zhHans: "请在主窗口的晶体列表中选择至少一个晶体。", zhHant: "請在主視窗的晶體清單中選擇至少一個晶體。",
                ko: "메인 창의 결정 목록에서 결정을 하나 이상 선택하세요."));
            return; // 261105Cl 追加
        }

        sw.Restart();
        clearStatusLabel();
        FormMain.Enabled = false;
        buttonIdentifySpots.Visible = false;
        buttonStop.Visible = true;
        //260801Cl 変更: 選択結晶の収集を Cast<Crystal>() に (旧: for ループで 1 件ずつ Add。Identify() と同じ処理が二重にあった)
        //backgroundWorkerSpotID.RunWorkerAsync(FormMain.listBox.SelectedItems.Cast<Crystal>().ToList()); // 261105Cl 変更前
        //backgroundWorkerSpotID.RunWorkerAsync(crystals); // 261105Cl 変更 (上で集めた一覧を渡す) // 261126Cl 変更前
        identifyRemovalVersion = spotTableRemovalVersion; // 261126Cl 追加
        //backgroundWorkerSpotID.RunWorkerAsync(phases); // 261126Cl // 261231Cl 変更前
        backgroundWorkerSpotID.RunWorkerAsync(identifyInput = captureIdentificationInput(phases)); // 261231Cl 変更
    }

    private void buttonStop_Click(object sender, EventArgs e)
        => backgroundWorkerSpotID.CancelAsync();

    /// <summary>261126Cl 追加: 同定を始めたときの <see cref="spotTableRemovalVersion"/></summary>
    private int identifyRemovalVersion;
    private IdentificationInput identifyInput; // 261231Cl 追加: 同定を始めたときの条件

    //private void backgroundWorkerSpotID_DoWork(object sender, DoWorkEventArgs e) // 261124Cl 変更前: 停止 (CancelAsync) を e.Cancel に伝えず、途中までの候補を正常な結果として表に出していた (codex2 第 2 回 C2-15)
    //    => e.Result = identifySpots((List<Crystal>)(e.Argument));
    private void backgroundWorkerSpotID_DoWork(object sender, DoWorkEventArgs e)
    {
        //e.Result = identifySpots((List<Crystal>)(e.Argument)); // 261126Cl 変更前
        //e.Result = identifySpots((List<IdentificationPhase>)e.Argument); // 261126Cl // 261231Cl 変更前
        e.Result = identifySpots((IdentificationInput)e.Argument); // 261231Cl 変更
        if (backgroundWorkerSpotID.CancellationPending) e.Cancel = true; // 261124Cl 追加
    }

    private void backgroundWorkerSpotID_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
    {
        // 261105Cl 変更 (監査 #30): e.Error があるときに e.Result を読むと TargetInvocationException になり、下のボタン・主窓の復帰まで届かなかった。
        //  先に e.Error を見て知らせ、復帰は finally で必ず行う
        //if (e.Result != null && e.Result is List<List<Grain>> candidates) // 261105Cl 変更前
        //{
        //    setCandidates(candidates); // 260801Cl 変更: 表への反映を setCandidates() へ (マクロの同期実行と共通化)
        //    MessageBox.Show(candidates.Count.ToString() + " candidates found.");
        //}
        //
        //buttonIdentifySpots.Visible = true;
        //buttonStop.Visible = false;
        //FormMain.Enabled = true;
        try // 261105Cl
        {
            if (e.Error != null) // 261105Cl 追加
                MessageBox.Show(this, Localization.Loc(en: "Identification failed: ", ja: "同定に失敗しました: ", de: "Identifizierung fehlgeschlagen: ", // 261105Cl 追加
                    fr: "Échec de l'identification : ", es: "La identificación falló: ", pt: "A identificação falhou: ", it: "Identificazione non riuscita: ",
                    ru: "Ошибка идентификации: ", zhHans: "识别失败: ", zhHant: "識別失敗: ", ko: "식별 실패: ") + e.Error.Message);
            else if (e.Cancelled) // 261124Cl 追加: 停止したときは表を書き換えない (前の候補を残す)。e.Cancelled のとき e.Result は読めない
                toolStripStatusLabelIdentifySpot.Text = Localization.Loc(en: "  Identification stopped.", ja: "  同定を中止しました。", de: "  Identifizierung abgebrochen.",
                    fr: "  Identification interrompue.", es: "  Identificación detenida.", pt: "  Identificação interrompida.", it: "  Identificazione interrotta.",
                    ru: "  Идентификация остановлена.", zhHans: "  已停止识别。", zhHant: "  已停止識別。", ko: "  식별을 중지했습니다.");
            //else if (identifyRemovalVersion != spotTableRemovalVersion) // 261126Cl 追加 (codex2 査読 s4 中): 同定中にスポットの行を消した → 番号が変わったので結果を捨てる // 261231Cl 変更前
            // 261231Cl 変更: 行を消したときだけでなく、直接スポット・位置・校正の値を変えたときも、結果 (古い条件の指数と予測位置) を捨てる
            else if (identifyRemovalVersion != spotTableRemovalVersion || !dataSet.DataTableSpot.ReciprocalVectors.Select(v => (v.X, v.Y, v.Z)).SequenceEqual(identifyInput.Spots.Select(v => (v.X, v.Y, v.Z))))
            { // 261231Cl
                toolStripStatusLabelIdentifySpot.Text = Localization.Loc(en: "  The spots or the calibration changed during identification; identify again.", ja: "  同定中にスポットまたは校正値が変わったので、結果を捨てました。同定し直してください。",
                    de: "  Reflexe oder Kalibrierung wurden während der Identifizierung geändert; bitte erneut identifizieren.", fr: "  Les taches ou l'étalonnage ont changé pendant l'identification ; relancez-la.",
                    es: "  Las manchas o la calibración cambiaron durante la identificación; vuelva a identificar.", pt: "  Os pontos ou a calibração mudaram durante a identificação; identifique novamente.",
                    it: "  Gli spot o la calibrazione sono cambiati durante l'identificazione; ripeterla.", ru: "  Во время идентификации изменились рефлексы или калибровка; повторите идентификацию.",
                    zhHans: "  识别过程中斑点或校准值发生了变化，请重新识别。", zhHant: "  識別過程中斑點或校準值發生了變化，請重新識別。", ko: "  식별 중에 스폿 또는 보정값이 변경되었습니다. 다시 식별하세요.");
            } // 261231Cl
            //else if (e.Result is List<List<Grain>> candidates) // 261105Cl // 261231Cl 変更前
            else if (e.Result is IdentificationResult result) // 261231Cl 変更
            {
                setCandidates(result, identifyInput); // 260801Cl 変更: 表への反映を setCandidates() へ (マクロの同期実行と共通化) // 261105Cl 字下げ
                // MessageBox.Show(candidates.Count.ToString() + " candidates found."); // 261105Cl 字下げ // 261231Cl 変更前: 英語だけで、0 件のときに何を直せばよいか分からなかった
                var n = result.Candidates.Count; // 261231Cl 変更 (以下も): 11 言語にし、0 件のときは確かめる項目を画面の名前で示す
                MessageBox.Show(this, (result.Incomplete ? Localization.Loc( // 261231Cl 追加
                        en: "Too many orientations fit; not all were tried. Add spots closer to the direct spot.", ja: "合う方位が多すぎるため、一部だけを調べました。ダイレクトスポットに近いスポットを加えてください。",
                        de: "Zu viele passende Orientierungen; nicht alle wurden geprüft. Fügen Sie Reflexe näher am Direktstrahl hinzu.", fr: "Trop d'orientations conviennent ; toutes n'ont pas été essayées. Ajoutez des taches plus proches de la tache directe.",
                        es: "Demasiadas orientaciones coinciden; no se probaron todas. Añada manchas más cercanas a la mancha directa.", pt: "Muitas orientações se ajustam; nem todas foram testadas. Adicione pontos mais próximos do ponto direto.",
                        it: "Troppe orientazioni compatibili; non tutte sono state provate. Aggiungere spot più vicini allo spot diretto.", ru: "Подходит слишком много ориентаций; проверены не все. Добавьте рефлексы ближе к прямому.",
                        zhHans: "符合的取向过多，未能全部尝试。请添加更靠近直射斑点的斑点。", zhHant: "符合的取向過多，未能全部嘗試。請加入更靠近直射斑點的斑點。", ko: "맞는 방위가 너무 많아 일부만 확인했습니다. 다이렉트 스폿에 가까운 스폿을 추가하세요.") + "\r\n\r\n" : "") + (n > 0
                    ? Localization.Loc(en: $"{n} candidates found.", ja: $"{n} 個の候補が見つかりました。", de: $"{n} Kandidaten gefunden.", fr: $"{n} candidats trouvés.",
                        es: $"{n} candidatos encontrados.", pt: $"{n} candidatos encontrados.", it: $"{n} candidati trovati.", ru: $"Найдено кандидатов: {n}.",
                        zhHans: $"找到 {n} 个候选。", zhHant: $"找到 {n} 個候選。", ko: $"후보 {n}개를 찾았습니다.")
                    : string.Join("\r\n- ",
                        Localization.Loc(en: "No candidates found. Check the following:", ja: "候補が見つかりませんでした。次の項目を確認してください。", de: "Keine Kandidaten gefunden. Bitte prüfen:",
                            fr: "Aucun candidat trouvé. Vérifiez :", es: "No se encontraron candidatos. Compruebe:", pt: "Nenhum candidato encontrado. Verifique:",
                            it: "Nessun candidato trovato. Verificare:", ru: "Кандидаты не найдены. Проверьте:", zhHans: "未找到候选。请检查以下项目：", zhHant: "未找到候選。請檢查以下項目：", ko: "후보를 찾지 못했습니다. 다음 항목을 확인하세요."),
                        Localization.Loc(en: "Selected crystals", ja: "選択した結晶", de: "Ausgewählte Kristalle", fr: "Cristaux sélectionnés", es: "Cristales seleccionados", pt: "Cristais selecionados",
                            it: "Cristalli selezionati", ru: "Выбранные кристаллы", zhHans: "所选晶体", zhHant: "所選晶體", ko: "선택한 결정"),
                        Localization.Loc(en: "Direct spot", ja: "ダイレクトスポット", de: "Direktstrahl-Reflex", fr: "Tache directe", es: "Mancha directa", pt: "Ponto direto",
                            it: "Spot diretto", ru: "Прямой рефлекс", zhHans: "直射斑点", zhHant: "直射斑點", ko: "다이렉트 스폿"),
                        Localization.Loc(en: "Wavelength", ja: "波長", de: "Wellenlänge", fr: "Longueur d'onde", es: "Longitud de onda", pt: "Comprimento de onda",
                            it: "Lunghezza d'onda", ru: "Длина волны", zhHans: "波长", zhHant: "波長", ko: "파장"),
                        numericBoxCameraLength.HeaderText, numericBoxPixelSize.HeaderText, numericBoxAcceptableError.HeaderText)));
            }
        }
        finally // 261105Cl
        {
            buttonIdentifySpots.Visible = true; // 261105Cl 字下げ
            buttonStop.Visible = false; // 261105Cl 字下げ
            FormMain.Enabled = true; // 261105Cl 字下げ
        }
    }

    /// <summary>260801Cl 追加: 同定結果を候補テーブルへ反映する (GUI 実行とマクロ実行の共通処理)。
    /// 完了メッセージボックスは呼び出し側 (GUI のみ) が出す。</summary>
    //private void setCandidates(List<List<Grain>> candidates) // 261231Cl 旧シグネチャ
    private void setCandidates(IdentificationResult result, IdentificationInput input) // 261231Cl 変更
    {
        //dataSet.DataTableCandidate.Clear(); // 261231Cl 変更前
        clearCandidates(); // 261231Cl 変更
        SearchIncomplete = result.Incomplete; // 261231Cl 追加
        var candidates = result.Candidates; // 261231Cl 追加
        if (candidates.Count > 0) (candidateSpots, candidateRows) = (input.Spots, [.. dataSet.DataTableSpot.Rows.Cast<DataRow>().Take(input.Spots.Length)]); // 261231Cl 追加
        for (int i = 0; i < candidates.Count; i++)
            dataSet.DataTableCandidate.Add(i, candidates[i]);
        toolStripProgressBar.Value = toolStripProgressBar.Maximum;
        toolStripStatusLabelFindSpot.Text = $"Completed! Total time: {StatusBarHelper.FormatElapsed(sw.Elapsed)}";// 260520Cl 時間表記を統一
    }

    /// <summary>261231Cl 追加: 今の候補を求めたときのスポットの逆格子ベクトルと、その行。候補が無ければ null</summary>
    private Vector3DBase[] candidateSpots;
    private DataRow[] candidateRows;

    /// <summary>261231Cl 追加: 候補を求めた後に、そのスポット・直接スポット・校正値のどれかが変わっていたら、候補を消す (スポットを足しただけなら残す)</summary>
    private void discardStaleCandidates()
    {
        if (candidateSpots == null) return;
        var now = dataSet.DataTableSpot.ReciprocalVectors;
        if (now == null || now.Count < candidateSpots.Length || !candidateSpots.Select(v => (v.X, v.Y, v.Z)).SequenceEqual(now.Take(candidateSpots.Length).Select(v => (v.X, v.Y, v.Z))))
            clearCandidates();
    }

    /// <summary>261231Cl 追加: 前の同定の結果 (候補・粒・予測スポットの図形・同定に使ったスポットの指数) を消す。同定の結果が無ければ、ファイルから読んだ指数は残る</summary>
    private void clearCandidates()
    {
        var rows = candidateRows ?? [];
        (candidateSpots, candidateRows) = (null, null);
        dataSet.DataTableCandidate.Clear();
        dataSet.DataTableGrain.Clear();
        scalablePictureBoxAdvanced.Symbols?.RemoveAll(s => s.Tag == tagCalcSpot);
        scalablePictureBoxAdvanced.Title = default;
        SearchIncomplete = false;
        var skip = skipEvent;
        skipEvent = true;
        foreach (var row in rows)
            if (row.RowState is not (DataRowState.Detached or DataRowState.Deleted))
                row["HKL"] = (bool)row["Direct"] ? " 0 0 0" : "";
        skipEvent = skip;
        scalablePictureBoxAdvanced.Refresh();
    }

    private void backgroundWorkerSpotID_ProgressChanged(object sender, ProgressChangedEventArgs e)
    {
        if (skipProgressChangedEvent) return;
        skipProgressChangedEvent = true;
        try
        {
            double progress = (double)e.ProgressPercentage / 1000000;
            toolStripStatusLabelFindSpot.Text = $"Elapsed time: {(double)sw.ElapsedMilliseconds / 1000:f2} s";
            //+" Wait about: " + ((1 - progress) / progress * (sw.ElapsedMilliseconds / 1000.0)).ToString("f2") + "sec.";
            toolStripProgressBar.Value = (int)(toolStripProgressBar.Maximum * progress);
            // 260428Cl Application.DoEvents() を削除 (BackgroundWorker の ProgressChanged は UI スレッドで動作するため不要)
        }
        catch { }
        skipProgressChangedEvent = false;
    }

    /// <summary>261126Cl 追加 (作者の決定 11-26・codex2 の相談 n2 §3): 同定した相。開始の時点の、主画面の結晶リストの登録行 (Registered)・
    /// 実際に同定に使った結晶 (Effective = 編集中の値。主選択の行なら crystalControl の結晶、ほかの選択の行は登録行そのもの)・格子 6 値と空間群を持つ。
    /// 方位・厚さを主画面へ書き戻すのは、今の主選択の行と編集中の結晶がこの 3 つと一致するときだけ (別の結晶・同定後に編集した結晶へ書かない)</summary>
    internal sealed class IdentificationPhase(Crystal registered, Crystal effective)
    {
        internal readonly Crystal Registered = registered;
        internal readonly Crystal Effective = effective;
        internal readonly (double A, double B, double C, double Alpha, double Beta, double Gamma) Cell = effective.CellValue;
        internal readonly int Series = effective.SymmetrySeriesNumber;
        internal readonly string Name = effective.Name;
        internal readonly int Argb = effective.Argb;

        /// <summary>261126Cl 追加: selectedRow (主画面の主選択の行) と current (主画面の編集中の結晶) が、同定した時と同じか。
        /// 登録行を選び直した直後は行と編集中の結晶が同じ参照なので、phase.Matches(row, row) で「その行がこの相の登録行で、編集されていない」を確かめられる</summary>
        internal bool Matches(object selectedRow, Crystal current)
            => current is not null && ReferenceEquals(Registered, selectedRow)
                && ReferenceEquals(Effective, current) && current.CellValue == Cell
                && current.SymmetrySeriesNumber == Series;
    }

    /// <summary>261126Cl 追加: 同定できる格子と空間群か (辺は正、角は (0, π)、体積は正で有限、空間群の番号は範囲内)。編集の途中の不正な値で同定しない</summary>
    private static bool hasIdentificationCell(Crystal crystal)
    {
        if (crystal is null || (uint)crystal.SymmetrySeriesNumber >= (uint)SymmetryStatic.Symmetries.Length)
            return false;
        var (a, b, c, alpha, beta, gamma) = crystal.CellValue;
        if (!(a > 0 && b > 0 && c > 0 && alpha > 0 && alpha < Math.PI && beta > 0 && beta < Math.PI && gamma > 0 && gamma < Math.PI))
            return false;
        double ca = Math.Cos(alpha), cb = Math.Cos(beta), cg = Math.Cos(gamma);
        double volume2 = a * a * b * b * c * c * (1 - ca * ca - cb * cb - cg * cg + 2 * ca * cb * cg);
        return double.IsFinite(volume2) && volume2 > 0;
    }

    /// <summary>261126Cl 追加: 主画面で選んだ相を、編集中の値 (FormMain.Crystals。回折シミュレータと同じ規則) で取る。UI スレッドで呼ぶ。
    /// 格子・空間群が不正な相があれば、ステータスバーに理由を出して null</summary>
    private List<IdentificationPhase> captureIdentificationPhases()
    {
        var effective = FormMain.Crystals; // 選択が 1 行なら [編集中]、複数なら選択の順で、主選択の行だけ編集中に置き換えたもの
        var phases = new List<IdentificationPhase>(effective.Length);
        for (int i = 0; i < effective.Length; i++)
        {
            var registered = (Crystal)FormMain.listBox.SelectedItems[i];
            if (!hasIdentificationCell(effective[i]))
            {
                var name = effective[i]?.Name ?? registered?.Name;
                toolStripStatusLabelFindSpot.Text = Localization.Loc(
                    en: $"Cannot identify phase {i + 1} ({name}): invalid unit cell or space group.",
                    ja: $"相 {i + 1} ({name}) の格子または空間群が不正なため同定できません。");
                return null;
            }
            phases.Add(new IdentificationPhase(registered, effective[i]));
        }
        return phases;
    }

    /// <summary>261231Cl 追加: 同定の条件。計算は別スレッドで行うので、始めるときに UI スレッドで画面の欄とスポットの表から取っておく
    /// (以前は計算の途中で読んでいたので、途中で欄や表を変えると、違う条件が混ざった)</summary>
    private sealed record IdentificationInput(List<IdentificationPhase> Phases, AreaDetector Detector, Vector3DBase[] Spots, double[] D,
        double ToleranceLength, double ToleranceAngle, bool IgnoreProhibited, int MaxGrains);

    /// <summary>261231Cl 追加: 今の画面の値で同定の条件を作る。UI スレッドで呼ぶ。画像とスポット 2 個以上があること</summary>
    private IdentificationInput captureIdentificationInput(List<IdentificationPhase> phases)
    {
        var p = scalablePictureBoxAdvanced.PseudoBitmap;
        var detector = new AreaDetector(p.Width, p.Height, PixelSize, dataSet.DataTableSpot.DirectSpotPosition, waveLengthControl1.Property, CameraLength);
        detector.setMaxReciprocalZ();
        return new(phases, detector, [.. dataSet.DataTableSpot.ReciprocalVectors], [.. dataSet.DataTableSpot.Dscacing], ToleranceLength, ToleranceAngle,
            checkBoxIgnoreMultipleDiffraction.Checked, radioButtonMultiGrain.Checked ? numericBoxMaxGrainNum.ValueInteger : 1);
    }

    /* 261126Cl 変更前: 主画面の結晶そのものを書き換え、終わったら戻していた。編集中の結晶を渡すと、表示中の回折シミュレータが同じ結晶の VectorOfG を
     * 作り直す割り込みと競合しうる (codex2 の相談 n2 §2) ので、同定は相ごとの作業用の結晶 (格子と空間群だけ) で行う
    /// <summary>261105Cl 追加 (監査 I7): 同定 (identifySpotsCore) は主窓の結晶リストの結晶オブジェクトそのものの AngleResolution (180°)・GrainSize (6 nm)・
    /// Crystallites (方位 1 つ)・VectorOfG (強度なし・消滅則で間引いたもの) を書き換える。旧はそのまま戻さなかったので、以後の多結晶回折は
    /// AngleResolution = 180° (SquareDiv = 0) の結晶子で空の図形になり、書き換えた値は結晶リストの保存にも残り、回折シミュレーターは
    /// 強度のない VectorOfG を使うことがあった。同定の間だけ書き換え、終わったら (例外でも) 元に戻す。
    /// 候補のスポット位置 (Grain.Spots) は同定の中で計算し終えているので、戻した後も表示に使える</summary>
    private List<List<Grain>> identifySpots(List<Crystal> crystals)
    {
        var saved = crystals.Select(c => (c.AngleResolution, c.GrainSize, c.Crystallites, c.VectorOfG, c.VectorOfG_P)).ToList();
        try
        {
            return identifySpotsCore(crystals);
        }
        finally
        {
            for (int j = 0; j < crystals.Count; j++)
                (crystals[j].AngleResolution, crystals[j].GrainSize, crystals[j].Crystallites, crystals[j].VectorOfG, crystals[j].VectorOfG_P) = saved[j];
        }
    }
    */

    //private List<List<Grain>> identifySpots(List<Crystal> crystals) // 261105Cl 変更前
    //private List<List<Grain>> identifySpotsCore(List<Crystal> crystals) // 261105Cl 変更: 本体はそのまま。上の identifySpots から呼ぶ // 261126Cl 変更前
    //private List<List<Grain>> identifySpots(List<IdentificationPhase> phases) // 261126Cl 変更 // 261231Cl 変更前
    // 261231Cl 追加: 相ごとに試す方位の数の目安、角度を比べる回数の上限、組にする反射の数の上限、精密化する方位の数の上限、残す候補の数の上限、1 つの粒の予測スポットの数の目安
    private const int MaxTrialOrientations = 300_000, MaxComparisons = 2_000_000_000, MaxSeedReflections = 2_000_000, MaxRefinedOrientations = 20_000, MaxCandidates = 1000, MaxPredictedSpots = 50_000;
    /// <summary>261231Cl 追加: 同定の結果。Incomplete は、合う方位が多すぎて一部しか調べられず、ほかにも同じくらいよい方位がありうること
    /// (複数の粒を探すときに上位の候補だけに粒を足すのは、探し方そのものなので数えない)</summary>
    private sealed record IdentificationResult(List<List<Grain>> Candidates, bool Incomplete);
    private IdentificationResult identifySpots(IdentificationInput input) // 261231Cl 変更: 計算中 (別スレッド) に画面の欄と表を読まない
    {
        var phases = input.Phases; // 261231Cl 追加
        // 261126Cl 追加: 位置の同定は格子と空間群だけで足りる (反射は WaveSource.None で作り、消滅則は空間群から。構造因子は使わない)。
        //  相ごとの作業用の結晶なので、主画面の結晶の AngleResolution・Crystallites・VectorOfG には触らない (旧の退避・復元は不要)
        var crystals = phases.Select(phase => new Crystal(phase.Cell, phase.Series, phase.Name, Color.FromArgb(phase.Argb))).ToList();
        //var p = scalablePictureBoxAdvanced.PseudoBitmap; // 261231Cl 変更前 (3 行。captureIdentificationInput へ)
        //var Detector = new AreaDetector(p.Width, p.Height, PixelSize, dataSet.DataTableSpot.DirectSpotPosition, waveLengthControl1.Property, CameraLength);
        //Detector.setMaxReciprocalZ();
        var Detector = input.Detector; // 261231Cl 変更
        var source = Detector.WaveSource; // 261231Cl 追加

        var crystalCount = crystals.Count;
        // 261231Cl 変更前: 相ごとに Crystallites.SetGVector で反射の表を作っていた (短いほうから 25000 個まで。大きな単位胞では外側のスポットに当たる反射が候補に無かった)
        //var vec = new List<List<Vector3D>>();
        //for (int j = 0; j < crystalCount; j++)
        //{ … Detector.WaveSource = WaveSource.None; c.Crystallites.SetGVector(Detector, false, checkBoxIgnoreMultipleDiffraction.Checked, false); … vec[j].Add((Vector3D)c.VectorOfG[i].Clone()); }
        // 261231Cl 変更: 表は、組にするための、どれかのスポットの長さに合う反射だけにする。割り当てる反射は逆格子から直接探す
        foreach (var c in crystals)
        {
            (c.AngleResolution, c.GrainSize) = (180, 6);
            c.SetCrystallites();
            c.Crystallites.SpotShapesAngleDivision = 1;
        }
        // 261105Cl (監査 #31): X 線と中性子は運動学的に扱い (多重回折による禁制反射は考えない)、消滅則で消える反射をすべて除く
        List<ReciprocalLattice> lattices = [.. crystals.Select(c => new ReciprocalLattice(c, source != WaveSource.Electron || input.IgnoreProhibited))];
        // スポットごとの、合う反射の長さの範囲 (ダイレクトスポットには無い)
        (double Min, double Max)[] lengths = [.. input.D.Select(d => d > 0 && double.IsFinite(d) ? (1 / (d * (1 + input.ToleranceLength)), 1 / (d * (1 - input.ToleranceLength))) : (double.NaN, double.NaN))];
        // 数が上限を超えるときは、短いほうの反射だけを使う (Listed までは全部ある)
        List<(ReciprocalLattice.Point[] Points, double Listed)> reflections = [.. lattices.Select(lattice =>
        {
            var points = lattice.InShells(lengths, MaxSeedReflections, out bool limited);
            return (points, limited ? points.Length == 0 ? 0 : points[^1].Length : double.PositiveInfinity);
        })];
        bool incomplete = false;
        //var obsSpots = dataSet.DataTableSpot.Spots; // 261231Cl 変更前 (使っていなかった)
        // 261231Cl 追加: 相ごとの、結晶を自分自身に重ねる回転 (恒等を含む。同じ方位の候補をまとめるのに使う)
        List<Matrix3D[]> rotations = [.. crystals.Select(c => (Matrix3D[])[Matrix3D.IdentityMatrix, .. EbsdDictionaryIndexer.GetProperRotations(c) ?? []])];

        var candidates = new List<List<Grain>>();

        //var func = new Func<int, List<Vector3DBase>, int[], List<Grain>>((id, v2, exceptedIndices) => // 261231Cl 変更前
        var func = new Func<int, int[], List<Grain>>((id, exceptedIndices) => // 261231Cl 変更
            {
                // 260801Cl 変更: 探索は並列実行のため列挙順が実行ごとに変わり、割当スポット数だけを鍵にすると
                // 同数の候補の順序、ひいては直後の近接方位の間引きでどの代表が残るかまで揺らいでいた。
                // 完全同点まで解決する全順序 (compareGrain) で並べ替えて再現性を確保する。
                // 旧: var cand = getRotationCandidatesFrom2Spots2(...).OrderByDescending(c => c.Indices.Length).ToList();
                //var cand = getRotationCandidatesFrom2Spots2(vec[id].ToArray(), v2.ToArray(), exceptedIndices); // 261105Cl 変更前
                //var cand = getRotationCandidatesFrom2Spots2(vec[id].ToArray(), v2.ToArray(), exceptedIndices, crystals[id].Symmetry); // 261105Cl 変更 (監査 I8): その結晶の対称性で代表指数を選ぶ // 261231Cl 変更前
                var cand = getRotationCandidatesFrom2Spots2(lattices[id], reflections[id], lengths, input, exceptedIndices, rotations[id], ref incomplete); // 261231Cl 変更
                if (cand == null)//260801Cl 追加: Stop 押下時は null が返る (旧実装はここで NullReferenceException になっていた)
                    return [];
                //cand.Sort(compareGrain); // 261231Cl 変更前
                // 261231Cl 変更: 足す粒は、まだ説明されていないスポットの多いものから
                int added(Grain g) => exceptedIndices == null ? 0 : g.Indices.Count(o => !exceptedIndices.Contains(o.No));
                cand.Sort((g1, g2) => added(g2).CompareTo(added(g1)) is int c && c != 0 ? c : compareGrain(g1, g2));
                var cosTolerance = Math.Cos(input.ToleranceAngle); // 261111Cl 追加: ループ不変。対ごとに求めていた // 261231Cl 変更: ToleranceAngle → input.ToleranceAngle
                for (int j = 0; j < cand.Count; j++)
                {
                    //for (int k = j + 1; k < cand.Count; k++) // 261111Cl 変更前
                    //    if (Math.Cos(ToleranceAngle) < Math.Abs(((cand[k].Rotation * cand[j].Rotation.Inverse()).SumOfDiagonalCompenent() - 1) / 2))
                    //        cand.RemoveAt(k--);
                    // 261111Cl 変更: 対ごとの Rk·Rj⁻¹ (行列 2 個の確保と一般逆行列) と RemoveAt (後ろの詰め直し) をやめる。
                    //  Rotation は Euler.ToMatrix の逆 (= 回転行列) なので Rj⁻¹ = Rjᵀ で、tr(Rk·Rjᵀ) = Σ Rk[a,b]·Rj[a,b]。
                    //  残すものを順序を保ったまま前へ詰め、最後に RemoveRange する (残る候補とその順序は旧と同じ。境界ちょうどの対は丸め誤差で入れ替わりうる)
                    // 261231Cl 変更: まとめるのは、結晶の対称操作で同じになる方位だけ。以前は (trace - 1) / 2 の絶対値で比べ、約 180° 離れた別の方位も捨てていた
                    //  (1 つの晶帯のスポットだけでは、晶帯軸のまわりに 180° 回した方位と区別できず、正しい方のほうが捨てられて一覧に出ないことがあった)
                    //var rj = cand[j].Rotation;
                    if (backgroundWorkerSpotID.CancellationPending) return []; // 261231Cl 追加
                    if (j == MaxCandidates) // 261231Cl 追加
                    {
                        incomplete |= exceptedIndices == null ? cand[j].Indices.Length == cand[0].Indices.Length : added(cand[j]) == added(cand[0]); // 最良のものと同じ数のスポットに合う方位を捨てる
                        cand.RemoveRange(j, cand.Count - j);
                        break;
                    }
                    Matrix3D[] equivalents = [.. rotations[id].Select(s => cand[j].Rotation * s)];
                    int w = j + 1;
                    for (int k = j + 1; k < cand.Count; k++)
                    {
                        var rk = cand[k].Rotation;
                        //var trace = rk.E11 * rj.E11 + rk.E12 * rj.E12 + rk.E13 * rj.E13
                        //          + rk.E21 * rj.E21 + rk.E22 * rj.E22 + rk.E23 * rj.E23
                        //          + rk.E31 * rj.E31 + rk.E32 * rj.E32 + rk.E33 * rj.E33;
                        //if (!(cosTolerance < Math.Abs((trace - 1) / 2)))
                        bool same = false;
                        foreach (var rj in equivalents)
                        {
                            var trace = rk.E11 * rj.E11 + rk.E12 * rj.E12 + rk.E13 * rj.E13
                                      + rk.E21 * rj.E21 + rk.E22 * rj.E22 + rk.E23 * rj.E23
                                      + rk.E31 * rj.E31 + rk.E32 * rj.E32 + rk.E33 * rj.E33;
                            if (same = cosTolerance < (trace - 1) / 2) break;
                        }
                        if (!same)
                            cand[w++] = cand[k];
                    }
                    cand.RemoveRange(w, cand.Count - w);
                    cand[j].ID = id;
                    // 261105Cl 変更 (監査 I8): 主窓のリストの「今の」選択 (FormMain.listBox.SelectedItems、別スレッドから読んでいた) でなく、同定を始めたときに集めた crystals[id] を使う。
                    //  同定中に選択を変えると、別の結晶の名前・スポット位置が付いていた
                    //cand[j].CrystalName = ((Crystal)FormMain.listBox.SelectedItems[id]).Name; // 261105Cl 変更前
                    //cand[j].Spots = ((Crystal)FormMain.listBox.SelectedItems[id]).Crystallites.GetSpotPosition(Detector, cand[j].Rotation); // 261105Cl 変更前
                    //cand[j].Crystal = crystals[id]; // 261105Cl 追加 (Grain.Crystal。精密化・粒の選択で、主窓の結晶と照合する) // 261126Cl 変更前
                    cand[j].Phase = phases[id]; // 261126Cl 追加
                    cand[j].Crystal = phases[id].Effective; // 261126Cl 変更: 作業用ではなく、同定に使った主画面の結晶 (編集中の値なら編集中の結晶)
                    cand[j].CrystalName = crystals[id].Name; // 261105Cl
                    //cand[j].Spots = crystals[id].Crystallites.GetSpotPosition(Detector, cand[j].Rotation); // 261105Cl // 261231Cl 変更前
                    cand[j].PredictSpots = g => predictSpots(crystals[id], lattices[id], Detector, g); // 261231Cl 変更: 予測スポットは、表示するときに初めて計算する
                }
                return cand;
            });

        //まず、最初の1回チャレンジ
        for (int i = 0; i < crystalCount; i++)
        {
            //var cand = func(i, dataSet.DataTableSpot.ReciprocalVectors, null); // 261231Cl 変更前
            var cand = func(i, null); // 261231Cl 変更
            for (int j = 0; j < cand.Count; j++)
                //candidates.Add(new List<Grain>(new[] { cand[j] })); // 261230Cl 変更前
                candidates.Add([cand[j]]); // 261230Cl 変更
        }

        //if (radioButtonMultiGrain.Checked) // 261231Cl 変更前
        if (input.MaxGrains > 1) // 261231Cl 変更
        {
            candidates.Sort(compareCandidate); // 261124Cl 追加: 相ごとに並べた候補を相の順に連結したまま先頭 5 件へ切っていたので、2 番目以降の相の最良候補から始める枝が消えていた (codex2 第 2 回 C2-02)
            if (candidates.Count > 5)
                candidates.RemoveRange(5, candidates.Count - 5);
            //for (int n = 1; n < numericBoxMaxGrainNum.Value; n++) // 261231Cl 変更前
            var finished = new List<List<Grain>>(); // 261231Cl 追加: どの相の粒も足せなくなった候補
            for (int n = 1; n < input.MaxGrains && candidates.Count > 0; n++) // 261231Cl 変更
            {
                if (n > 1 && candidates.Count > 20) { candidates.Sort(compareCandidate); candidates.RemoveRange(20, candidates.Count - 20); } // 261231Cl 追加: 3 つ目からの粒は、上位の候補だけに足す (以前は全部に足し、粒ごとに候補の数が掛け算で増えた)
                var candidates2 = new List<List<Grain>>();
                for (int i = 0; i < candidates.Count; i++)
                { // 261231Cl
                    int before = candidates2.Count; // 261231Cl 追加
                    for (int j = 0; j < crystalCount; j++)
                    {
                        // 261230Cl 変更前
                        //var exceptedIndices = new List<int>();
                        //foreach (Grain g in candidates[i])
                        //    exceptedIndices.AddRange(g.Indices.Select(o => o.No).ToArray());
                        //
                        //var cand = func(j, dataSet.DataTableSpot.ReciprocalVectors, exceptedIndices.ToArray());
                        int[] exceptedIndices = [.. candidates[i].SelectMany(g => g.Indices.Select(o => o.No))]; // 261230Cl 変更
                        //var cand = func(j, dataSet.DataTableSpot.ReciprocalVectors, exceptedIndices); // 261230Cl 変更 // 261231Cl 変更前
                        var cand = func(j, exceptedIndices); // 261231Cl 変更
                        //if (cand.Count == 0) // 261231Cl 変更前 (3 行): 相ごとに同じ候補を足していたので、足せる粒が無いと、粒ごとに相の数の倍に増えた
                        //{ candidates2.Add(candidates[i]); }
                        //else
                            for (int k = 0; k < cand.Count; k++)
                            // 261230Cl 変更前
                            //{
                            //    var temp = new List<Grain>();
                            //    for (int l = 0; l < candidates[i].Count; l++)
                            //        temp.Add(candidates[i][l]);
                            //    temp.Add(cand[k]);
                            //    candidates2.Add(temp);
                            //}
                                candidates2.Add([.. candidates[i], cand[k]]); // 261230Cl 変更
                    }
                    if (candidates2.Count == before) finished.Add(candidates[i]); // 261231Cl 追加
                    if (backgroundWorkerSpotID.CancellationPending) return new([], false); // 261231Cl 追加
                } // 261231Cl
                candidates = candidates2;
            }
            candidates.AddRange(finished); // 261231Cl 追加
        }
        // 260801Cl 変更: 決定論的な並べ替えに変更 (①説明するスポットの数 降順 → ②平均二乗残差 昇順 → ③回転行列の辞書順)。
        // 旧実装は割当スポット数の合計だけを鍵にしていたため、同数の候補どうしの順序が実行ごとに再現せず、
        // 外部ツールとの突き合わせ (ベンチマーク) で候補番号が一致しなかった。
        //旧:
        //return candidates.OrderByDescending(c1 =>
        //{
        //    //var indices = new List<int>();
        //    //foreach (var g in c1)
        //    //    indices = indices.Union(g.Indices).ToList();
        //    //return indices.Count();
        //    return c1.Sum(g => g.Indices.Length);
        //}).ToList();
        candidates.Sort(compareCandidate);
        //return candidates; // 261231Cl 変更前
        return new(candidates, incomplete); // 261231Cl 変更
    }

    /// <summary>261231Cl 追加: 粒の方位で現れるスポットの位置。エワルド球の近くの反射だけを調べるので、大きな単位胞でも検出器の端まで求まる
    /// (以前は短いほうから 25000 個までの反射だけを調べていた)。割り当てた反射は必ず調べる</summary>
    private static Vector3D[] predictSpots(Crystal crystal, ReciprocalLattice lattice, AreaDetector detector, Grain grain)
    {
        double radius = 1 / detector.WaveLength;
        double x = Math.Max(Math.Abs(detector.Center.X), Math.Abs(detector.ImageWidth - detector.Center.X)) * detector.Resolution;
        double y = Math.Max(Math.Abs(detector.Center.Y), Math.Abs(detector.ImageHeight - detector.Center.Y)) * detector.Resolution;
        double gMax = 2 * radius * Math.Sin(Math.Atan(Math.Sqrt(x * x + y * y) / detector.CameraLength) / 2); // 検出器の最も遠い隅
        var m = grain.Rotation;
        var reflections = lattice.NearSphere(radius * m.E31, radius * m.E32, radius * m.E33, 2 / crystal.GrainSize, gMax, MaxPredictedSpots)
            .Select(g => new Vector3D(g.X, g.Y, g.Z, false) { Index = (g.H, g.K, g.L) })
            .Concat(grain.Indices.Select(o => new Vector3D(o.H * crystal.A_Star + o.K * crystal.B_Star + o.L * crystal.C_Star) { Index = (o.H, o.K, o.L) })).DistinctBy(g => g.Index);
        lock (crystal) // 作業用の結晶は、同じ相の粒で共有している
        {
            crystal.Crystallites.SetGVector(detector, false, true, false, [.. reflections]);
            return crystal.Crystallites.GetSpotPosition(detector, m);
        }
    }

    /// <summary>260801Cl 追加: Grain の決定論的な比較。①割当スポット数 降順 → ②平均二乗残差 昇順 →
    /// ③回転行列成分 (E11..E33 を行優先) の辞書順。③は対称等価な方位などで ①② が完全に同点になった場合の
    /// 最終タイブレークで、これにより並列探索の列挙順によらず順序が一意に定まる。</summary>
    private static int compareGrain(Grain a, Grain b)
    {
        int c = b.Indices.Length.CompareTo(a.Indices.Length);//割当スポット数は降順
        if (c != 0) return c;
        c = a.Residual.CompareTo(b.Residual);//平均二乗残差は昇順
        if (c != 0) return c;

        //回転行列成分を直接比較する (ToArrayRowMajorOrder() は比較のたびに double[9] を 2 本確保するので使わない)
        var (m, n) = (a.Rotation, b.Rotation);
        c = m.E11.CompareTo(n.E11); if (c != 0) return c;
        c = m.E12.CompareTo(n.E12); if (c != 0) return c;
        c = m.E13.CompareTo(n.E13); if (c != 0) return c;
        c = m.E21.CompareTo(n.E21); if (c != 0) return c;
        c = m.E22.CompareTo(n.E22); if (c != 0) return c;
        c = m.E23.CompareTo(n.E23); if (c != 0) return c;
        c = m.E31.CompareTo(n.E31); if (c != 0) return c;
        c = m.E32.CompareTo(n.E32); if (c != 0) return c;
        return m.E33.CompareTo(n.E33);
    }

    /// <summary>261231Cl 追加: 候補 (= grain のリスト) が説明するスポットの数。2 つの grain に共通のスポットは 1 個と数える
    /// (以前は合計で、ほぼ同じスポットを説明する 2 つの方位の組が、別々のスポットを説明する正しい組より上に来た)</summary>
    internal static int CountAssignedSpots(List<Grain> candidate)
        => candidate.Count == 1 ? candidate[0].Indices.Length : candidate.SelectMany(g => g.Indices.Select(o => o.No)).Distinct().Count();

    /// <summary>260801Cl 追加: 候補 (= grain のリスト) の決定論的な比較。①説明するスポットの数 降順 (261231Cl 変更前: 割当スポット数の合計) →
    /// ②候補全体の平均二乗残差 (grain 毎の残差を割当スポット数で重み付けした平均) 昇順 → ③grain 毎の compareGrain。
    /// grain が 1 個だけの候補では ② はその grain の残差そのものになる。</summary>
    private static int compareCandidate(List<Grain> a, List<Grain> b)
    {
        int nA = a.Sum(g => g.Indices.Length), nB = b.Sum(g => g.Indices.Length);
        //int c = nB.CompareTo(nA);//割当スポット数の合計は降順 // 261231Cl 変更前
        int c = CountAssignedSpots(b).CompareTo(CountAssignedSpots(a)); // 261231Cl 変更
        if (c != 0) return c;

        c = (a.Sum(g => g.Residual * g.Indices.Length) / nA).CompareTo(b.Sum(g => g.Residual * g.Indices.Length) / nB);
        if (c != 0) return c;

        for (int i = 0; i < Math.Min(a.Count, b.Count); i++)
        {
            c = compareGrain(a[i], b[i]);
            if (c != 0) return c;
        }
        return a.Count.CompareTo(b.Count);
    }

    /// <summary>観察されたスポットの内、2つのスポットを説明しうる回転を探索し、その回転行列リストを返す。</summary>
    //private List<Grain> getRotationCandidatesFrom2Spots2(Vector3D[] vectorOfG, Vector3DBase[] obsSpotsReciprocal, int[] exceptedIndices = null) // 261105Cl 変更前
    // 261105Cl 変更 (監査 I8): symmetry (vectorOfG の結晶の対称性) を追加。旧は下の代表指数の判定に常に主窓の結晶 (FormMain.Crystal) の対称性を使っていたので、
    //  複数の結晶で同定すると 2 番目以降の結晶も 1 番目 (主窓) の点群で代表指数を選び、点群が違うと探索する組み合わせが欠けたり余ったりした
    //private List<Grain> getRotationCandidatesFrom2Spots2(Vector3D[] vectorOfG, Vector3DBase[] obsSpotsReciprocal, int[] exceptedIndices = null, Symmetry? symmetry = null) // 261231Cl 変更前
    // 261231Cl 変更: symmetry を rotations (結晶を自分自身に重ねる回転) に替えた。代表指数の判定は反転・鏡映で重なる面も同じとみなすが、方位は回転だけなので、
    //  回転で重ならない面 (三斜晶の g と -g など) の一方が試されず、正しい方位に届かないことがあった
    private List<Grain> getRotationCandidatesFrom2Spots2(ReciprocalLattice lattice, (ReciprocalLattice.Point[] Points, double Listed) reflections, (double Min, double Max)[] lengths,
        IdentificationInput input, int[] exceptedIndices, Matrix3D[] rotations, ref bool incomplete)
    {
        var (points, listed) = reflections; // 261231Cl 追加
        var (obsSpotsReciprocal, toleranceAngle) = (input.Spots, input.ToleranceAngle); // 261231Cl 追加
        //var sym = symmetry ?? FormMain.Crystal.Symmetry; // 261105Cl 追加 (省略時は従来どおり主窓の結晶。Symmetry は構造体) // 261231Cl 変更前
        // 261231Cl 追加: 回転で重なる g のうちの代表 (成分を X・Y・Z の順に比べて最大のもの) か
        static bool isRepresentative(in ReciprocalLattice.Point g, Matrix3D[] group)
        {
            double eps = 1E-6 * g.Length;
            foreach (var s in group)
            {
                double dx = s.E11 * g.X + s.E12 * g.Y + s.E13 * g.Z - g.X, dy = s.E21 * g.X + s.E22 * g.Y + s.E23 * g.Z - g.Y, dz = s.E31 * g.X + s.E32 * g.Y + s.E33 * g.Z - g.Z;
                if (Math.Abs(dx) > eps ? dx > 0 : Math.Abs(dy) > eps ? dy > 0 : dz > eps) return false;
            }
            return true;
        }
        // 261231Cl 変更前: スポットごとに、長さの合う反射の一覧 (gVectors) を作り、使用済みのスポットを除いた一覧 (obsSpotsReciprocal2・gVectors2) を別に作っていた
        // 261231Cl 変更: 反射は長さの順に並んでいるので、スポットごとに番号の範囲だけを持つ
        int first(double length, bool orEqual) // length より長い (orEqual なら length 以上の) 最初の反射の番号
        {
            int low = 0, high = points.Length;
            while (low < high)
            {
                int mid = (low + high) / 2;
                if (points[mid].Length > length || orEqual && points[mid].Length == length) high = mid; else low = mid + 1;
            }
            return low;
        }
        (int Start, int End)[] range = [.. lengths.Select(l => l.Max > 0 ? (first(l.Min, false), first(l.Max, true)) : (0, 0))];
        var explained = new bool[obsSpotsReciprocal.Length]; // ほかの粒がすでに説明しているスポット
        foreach (var no in exceptedIndices ?? []) explained[no] = true;
        int[] rest = [.. Enumerable.Range(0, obsSpotsReciprocal.Length).Where(k => !explained[k])];

        // 261231Cl 変更: 組にする 2 つのスポットを先に並べ、方位の数を見積もってから作る (以前は表の順に、最初の 12 個のスポットの全部の組を使っていた)
        //for (int max = 1; max < obsSpotsReciprocal2.Count; max++)
        //{
        //    for (int i = 0; i < max; i++)
        //    { … angle が 30〜150° なら、vec1・vec2 の組ごとに mList へ足す … }
        //    if (max > 10 && mList.Any())
        //        break;
        //}
        var pairs = new List<(int I, int J, double Angle, double Count, bool Partial)>(); // Partial: 反射の一部が一覧に無い
        for (int max = 1; max < rest.Length; max++)
            for (int n = 0; n < max; n++)
            {
                int i = rest[n], j = rest[max];
                var angle = Vector3DBase.AngleBetVectors(obsSpotsReciprocal[i], obsSpotsReciprocal[j]);//2つのスポットのなす角度
                bool partial = lengths[i].Max > listed || lengths[j].Max > listed;
                double count = (double)(range[i].End - range[i].Start) * (range[j].End - range[j].Start) * Math.Sin(angle) * toleranceAngle / rotations.Length;
                if (angle > 30.0 / 180.0 * Math.PI && angle < 150.0 / 180.0 * Math.PI && (count > 0 || partial))
                    pairs.Add((i, j, angle, count, partial));
            }
        // 大きな単位胞では外側のスポットの組が何百万もの方位に合うので、方位の少なそうな組から、作った方位の数が目安になるまで使う
        const int EnoughPairs = 66; // 12 個のスポットの組の数。これだけ調べ終えて方位が見つかっていれば、足りるとみなす
        bool tooMany = pairs.Take(EnoughPairs).Any(p => p.Partial) || pairs.Take(EnoughPairs).Sum(p => p.Count) > MaxTrialOrientations;
        if (tooMany) pairs = [.. pairs.OrderBy(p => p.Partial).ThenBy(p => p.Count)];

        var mList = new List<Matrix3D>();
        int completed = 0;
        long comparisons = 0;
        double cosFixed = Math.Cos(1E-6);
        foreach (var (i, j, angle, count, partial) in pairs)
        {
            if (comparisons > MaxComparisons || mList.Count > MaxTrialOrientations * 2 || completed >= EnoughPairs && mList.Count >= (tooMany ? MaxTrialOrientations : 1)) break;
            if (count == 0) continue;
            var vX1 = Vector3DBase.VectorProduct(obsSpotsReciprocal[i], obsSpotsReciprocal[j]).Normarize();
            var vY1 = (obsSpotsReciprocal[i].Normarize() + obsSpotsReciprocal[j].Normarize()).Normarize();
            var m1Inverse = new Matrix3D(vX1, vY1, Vector3DBase.VectorProduct(vX1, vY1)).Inverse();
            double cosMax = Math.Cos(angle - toleranceAngle), cosMin = Math.Cos(angle + toleranceAngle);
            bool all = !partial;
            for (int n1 = range[i].Start; n1 < range[i].End; n1++)
            {
                if (backgroundWorkerSpotID.CancellationPending)
                    return null;
                if (comparisons > MaxComparisons || mList.Count > MaxTrialOrientations * 2) { all = false; break; }
                var g1 = points[n1];
                comparisons += rotations.Length;
                if (!isRepresentative(g1, rotations)) continue;
                comparisons += range[j].End - range[j].Start;
                Matrix3D[] fixing = [.. rotations.Where(s => (s.E11 * g1.X + s.E12 * g1.Y + s.E13 * g1.Z) * g1.X + (s.E21 * g1.X + s.E22 * g1.Y + s.E23 * g1.Z) * g1.Y
                    + (s.E31 * g1.X + s.E32 * g1.Y + s.E33 * g1.Z) * g1.Z > cosFixed * g1.Length * g1.Length)]; // g1 を動かさない回転。g2 は、これで重なるものの 1 つだけでよい
                Vector3DBase vec1 = null;
                for (int n2 = range[j].Start; n2 < range[j].End; n2++)
                {
                    ref readonly var g2 = ref points[n2];
                    double dot = g1.X * g2.X + g1.Y * g2.Y + g1.Z * g2.Z, product = g1.Length * g2.Length;
                    if (dot <= cosMin * product || dot >= cosMax * product || fixing.Length > 1 && !isRepresentative(g2, fixing)) continue;
                    vec1 ??= new Vector3DBase(g1.X, g1.Y, g1.Z).Normarize();
                    var vec2 = new Vector3DBase(g2.X, g2.Y, g2.Z);
                    var vX2 = Vector3DBase.VectorProduct(vec1, vec2).Normarize();
                    var vY2 = (vec1 + vec2.Normarize()).Normarize();
                    mList.Add(new Matrix3D(vX2, vY2, Vector3DBase.VectorProduct(vX2, vY2)) * m1Inverse);
                }
            }
            if (all) completed++;
        }
        incomplete |= completed < (mList.Count > 0 ? Math.Min(pairs.Count, EnoughPairs) : pairs.Count);

        // 261231Cl 追加: 方位が多いときは、そのまま重ねて多くのスポット (足す粒では、まだ説明されていないスポット) に合うもの、同数なら残差の小さいものだけを精密化する
        double cosMatch = Math.Cos(toleranceAngle * 2);
        if (mList.Count > MaxRefinedOrientations)
        {
            var score = new (int New, int Count, double Deviation)[mList.Count];
            Parallel.For(0, mList.Count, (n, state) =>
            {
                if (backgroundWorkerSpotID.CancellationPending) { state.Stop(); return; }
                var (found, _, _, deviation) = match(mList[n]);
                score[n] = (found.Count(o => !explained[o.No]), found.Count, deviation);
            });
            int[] order = [.. Enumerable.Range(0, mList.Count).OrderByDescending(n => score[n].New).ThenByDescending(n => score[n].Count).ThenBy(n => score[n].Deviation)];
            var (best, dropped) = (score[order[0]], score[order[MaxRefinedOrientations]]);
            incomplete |= dropped.New == best.New; // 最良のものと同じ数のスポットに合う方位を捨てる
            mList = [.. order.Take(MaxRefinedOrientations).Select(n => mList[n])];
        }

        var candidates = new List<Grain>();
        int counter = 0;
        Parallel.ForEach(mList, rot =>
        {
            var result = new Matrix3D(rot);
            var residual = 0.0;
            var indices = new List<(int No, int H, int K, int L)>();
            for (int n = 0; n < 4; n++)
            {
                if (backgroundWorkerSpotID.CancellationPending)
                    break;

                var (found, obsList, refList, _) = match(result); // 261231Cl 変更: 対応づけは下のローカル関数へ (以前は精密化した方位を使わず、4 回とも同じスポットの組になっていた)
                if (found.Count < indices.Count) // 261231Cl 追加: 精密化でスポットが減ったら、前の回の方位と組を使う
                    break;
                bool same = found.SequenceEqual(indices); // 261231Cl 追加
                indices = found; // 261231Cl 追加
                if (indices.Count > 1)
                    (result, residual) = GetRotationMatrix2(obsList.ToArray(), refList.ToArray(), result);
                //if (obsList.Count == beforeCount) // 261231Cl 変更前 (3 行)
                //    break;
                //beforeCount = obsList.Count;
                if (same) // 261231Cl 変更
                    break;
            }

            lock (lockObj)
            {
                //if (indices.Count > 1) // 261231Cl 変更前
                if (indices.Count > 1 && indices.Exists(o => !explained[o.No])) // 261231Cl 変更: 足す粒は、まだ説明されていないスポットを含むものだけ
                    candidates.Add(new Grain(result.Inverse(), residual, indices.ToArray()));
                // 260801Cl 変更: IsBusy 判定を追加。マクロからの同期実行では BackgroundWorker が走っていないため、
                // ReportProgress は AsyncOperation を介さず呼び出しスレッド (並列ワーカー) 上で直接発火し、
                // ProgressChanged が UI コントロールへクロススレッドアクセスしてしまう。
                // 旧: if (counter++ % 10 == 0)
                if (counter++ % 10 == 0 && backgroundWorkerSpotID.IsBusy)
                    backgroundWorkerSpotID.ReportProgress((int)(1000000.0 / mList.Count * counter));
            }
        }
        );

        return candidates;

        // 261231Cl 追加: 方位 m で、観測したスポットのそれぞれに、長さと角度 (許容角度の 2 倍以内) の条件に合う最も近い反射を割り当てるローカル関数。1 つの反射は 1 回だけ使う
        //  (以前は、角度を見ずに最も近い反射を選び、それが角度の条件に外れると、条件に合う次の反射があっても捨てていた)
        (List<(int No, int H, int K, int L)> Found, List<Vector3DBase> Observed, List<Vector3DBase> Reference, double Deviation) match(Matrix3D m)
        {
            var found = new List<(int No, int H, int K, int L)>();
            var obsList = new List<Vector3DBase>();
            var refList = new List<Vector3DBase>();
            var used = new HashSet<(int H, int K, int L)>();
            double deviation = 0;
            for (int k = 0; k < obsSpotsReciprocal.Length; k++)
            {
                if (!(lengths[k].Max > 0)) continue;
                if (backgroundWorkerSpotID.CancellationPending) break;
                var obsV = m * obsSpotsReciprocal[k];
                if (!lattice.TryFindNearest(obsV.X, obsV.Y, obsV.Z, lengths[k].Min, lengths[k].Max, cosMatch, used, out var g, out double distance2)) continue;
                used.Add((g.H, g.K, g.L));
                found.Add((k, g.H, g.K, g.L));
                obsList.Add(obsSpotsReciprocal[k]);
                refList.Add(new Vector3DBase(g.X, g.Y, g.Z));
                deviation += distance2;
            }
            return (found, obsList, refList, deviation);
        }

        // 3次元ベクトル集合 v1をなるべくv2に近づけるような回転行列を求めるローカル関数。戻り値は、残差の二乗和を個数で割ったもの
        (Matrix3D Rotation, double Residual) GetRotationMatrix2(Vector3DBase[] v1, Vector3DBase[] v2, Matrix3D initialRotation)
        {
            var func = new Func<double, double, double, double>((phi, theta, psi) =>
            {
                //double cosTheta = Math.Cos(theta), sinTheta = Math.Sin(theta), cosPsi = Math.Cos(psi), sinPsi = Math.Sin(psi), cosPhi = Math.Cos(phi), sinPhi = Math.Sin(phi); // 261111Cl 変更前
                // 261111Cl 変更: Cos/Sin 6 回 → SinCos 3 回
                var (sinTheta, cosTheta) = Math.SinCos(theta);
                var (sinPsi, cosPsi) = Math.SinCos(psi);
                var (sinPhi, cosPhi) = Math.SinCos(phi);
                double e11 = cosPhi * cosPsi - cosTheta * sinPhi * sinPsi, e12 = -cosPhi * sinPsi - cosTheta * sinPhi * cosPsi, e13 = sinTheta * sinPhi;
                double e21 = sinPhi * cosPsi + cosTheta * cosPhi * sinPsi, e22 = -sinPhi * sinPsi + cosTheta * cosPhi * cosPsi, e23 = -sinTheta * cosPhi;
                double e31 = sinPsi * sinTheta, e32 = cosPsi * sinTheta, e33 = cosTheta;

                //return v1.Select((v, i) => // 261111Cl 変更前
                //{
                //    var xDev = e11 * v.X + e12 * v.Y + e13 * v.Z - v2[i].X;
                //    var yDev = e21 * v.X + e22 * v.Y + e23 * v.Z - v2[i].Y;
                //    var zDev = e31 * v.X + e32 * v.Y + e33 * v.Z - v2[i].Z;
                //    return xDev * xDev + yDev * yDev + zDev * zDev;
                //}).Sum();
                // 261111Cl 変更: 評価ごとの Select イテレータとデリゲートの確保をやめ、for で足す (Enumerable.Sum と同じく 0 から先頭順に加算)
                var sum = 0.0;
                for (int i = 0; i < v1.Length; i++)
                {
                    var v = v1[i];
                    var xDev = e11 * v.X + e12 * v.Y + e13 * v.Z - v2[i].X;
                    var yDev = e21 * v.X + e22 * v.Y + e23 * v.Z - v2[i].Y;
                    var zDev = e31 * v.X + e32 * v.Y + e33 * v.Z - v2[i].Z;
                    sum += xDev * xDev + yDev * yDev + zDev * zDev;
                }
                return sum;
            });

            var (Phi, Theta, Psi) = Euler.FromMatrix(initialRotation);
            var (P0, P1, P2) = FindMinimum.OfFunction(func, Phi, Theta, Psi);

            return (Euler.ToMatrix(P0, P1, P2), func(P0, P1, P2) / v1.Length);
        }
    }

    #endregion

    #region Grain クラス
    public class Grain // 260801Cl 変更: IComparable の実装を撤去 (下記コメント参照)。旧: public class Grain : IComparable
    {
        //public Matrix3D Rotation; // 261231Cl 変更前
        public Matrix3D Rotation { get; set { field = value; spots = null; } } // 261231Cl 変更: 方位を変えたら (精密化)、予測スポットを計算し直す
        public double Residual;

        /// <summary>観測された回折スポット配列に対して、このGrainで説明可能であったindicesのリスト</summary>
        public (int No, int H, int K, int L)[] Indices;

        /// <summary>このGrainによって出現する全てのスポットの位置(x,y)と強度(z)</summary>
        //public Vector3D[] Spots; // 261231Cl 変更前
        public Vector3D[] Spots => spots ??= PredictSpots?.Invoke(this) ?? []; // 261231Cl 変更
        private Vector3D[] spots; // 261231Cl 追加
        internal Func<Grain, Vector3D[]> PredictSpots; // 261231Cl 追加

        public int ID;
        public string CrystalName;

        /// <summary>261105Cl 追加: この粒を同定した結晶 (同定に使った主窓の結晶。編集中の値で同定したときは編集中の結晶)。粒の選択・精密化で、主窓の結晶と同じものかを確かめるのに使う (261230Cl 訂正)</summary>
        public Crystal Crystal;
        /// <summary>261126Cl 追加: この粒を同定した相 (登録行・同定に使った結晶・格子と空間群)。主画面への書き戻しの照合に使う</summary>
        internal IdentificationPhase Phase;

        // 260801Cl 削除: 呼び出し箇所ゼロで、かつ新しい compareGrain (割当スポット数優先) と矛盾する順序だったため。
        // 残しておくと引数なしの Sort()/OrderBy() が意図と違う順序を黙って返す罠になる。
        // 旧: public int CompareTo(object obj) => Residual.CompareTo(((Grain)obj).Residual);

        public Grain(Matrix3D rotation, double residual, (int No, int H, int K, int L)[] indices, int id = -1)
        {
            Rotation = rotation;
            Residual = residual;
            Indices = indices;
            ID = id;
        }
    }
    #endregion

    #region 候補情報テーブルのイベント

    private void bindingSourceCandidates_CurrentChanged(object sender, EventArgs e)
    {
        try
        {
            dataSet.DataTableGrain.Clear(); // 261126Cl 移動 (codex2 査読 s13 中 4): 候補が無くなったときも前の粒を残さない
            if (bindingSourceCandidates.Current != null)
            {
                var c = (List<Grain>)((DataRowView)bindingSourceCandidates.Current).Row["Candidate"];
                //dataSet.DataTableGrain.Clear(); // 261126Cl 変更前 (上へ移動)
                for (int i = 0; i < c.Count; i++)
                    dataSet.DataTableGrain.Add(c[i]);
            }
        }
        catch { }
    }

    private void bindingSourceGrains_CurrentChanged(object sender, EventArgs e)
    {
        try
        {
            showPredictedSpots(); // 261231Cl 変更: 図形を作る所を下のメソッドへ分けた (精密化の後にも使う)
            string zoneAxis = null; // 261126Cl 追加: 主画面へ方位を書いたときだけ、その晶帯軸を題にする
            //if (dataGridViewGrains.SelectedRows.Count > 1) { … } else // 261231Cl 変更前
            if (dataGridViewGrains.SelectedRows.Count <= 1 && bindingSourceGrains.Current != null) // 261231Cl 変更
            {
                var g = (Grain)((DataRowView)bindingSourceGrains.Current).Row["Grain"];

                //hklを書き換え
                skipEvent = true;
                for (int i = 0; i < dataSet.DataTableSpot.Count; i++)
                {
                    var index = g.Indices.Where(index => index.No == i).ToArray();
                    dataSet.DataTableSpot.SetHKL(i, index.Length != 1 ? "" : $"{index[0].H} {index[0].K} {index[0].L}");
                }
                dataSet.DataTableSpot.SetHKL(dataSet.DataTableSpot.DirectSpotNo, " 0 0 0");
                foreach (var (No, H, K, L) in g.Indices)
                    dataSet.DataTableSpot.SetHKL(No, $" {H} {K} {L}");
                skipEvent = false;

                // 261105Cl 追加 (監査 I11): 複数の結晶で同定したとき、粒の結晶が主窓の結晶と違えば、主窓のリストでその結晶を選んでから方位を設定する
                //  (FormSpotIDv1Results のダブルクリックと同じ選び方)。旧は別の結晶の粒の方位を主窓の結晶に設定し、晶帯軸の表示・精密化もその結晶で行っていた
                //if (g.Crystal != null && g.Crystal != FormMain.Crystal && FormMain.listBox.Items.IndexOf(g.Crystal) is int listIndex && listIndex >= 0) // 261105Cl 追加 // 261125Cl 変更前
                // 261125Cl 変更 (codex2 の 11-25 の議論 観点 C §1-1): Crystal の == と IndexOf は中身の比較なので、中身が同じ別の行 (同じ結晶を 2 行に置いて
                //  方位・ADP を比べるとき) を選んでいた。粒が同定に使った実体そのもの (参照) で探す
                int listIndex = -1; // 261125Cl 追加
                //if (g.Crystal != null && !ReferenceEquals(g.Crystal, FormMain.Crystal)) // 261125Cl 追加 // 261126Cl 変更前 (3 行)
                //    for (int i = 0; i < FormMain.listBox.Items.Count; i++) // 261125Cl 追加
                //        if (ReferenceEquals(FormMain.listBox.Items[i], g.Crystal)) { listIndex = i; break; } // 261125Cl 追加
                // 261126Cl 変更 (作者の決定 11-26・codex2 の相談 n2 §1): 粒の相が今の主画面の結晶と違うときだけ、その相の登録行を選ぶ。
                //  ただし主画面に未登録の編集があるとき (主選択の行と編集中の結晶が別の参照) は切り替えない (選び直すと編集が消える)。
                //  探す行は「登録行がこの相の登録行で、同定の後に替わっていない」もの (Matches(row, row))
                var phase = g.Phase;
                //if (phase != null && phase.Matches(FormMain.listBox.SelectedItem, FormMain.Crystal) == false // 270102Cl 変更前
                if (phase != null && FormMain.listBox.Enabled && phase.Matches(FormMain.listBox.SelectedItem, FormMain.Crystal) == false // 270102Cl 変更: 主画面が結晶の選択を止めている間 (EBSD のマスターパターンの構築中など) は替えない
                    && ReferenceEquals(FormMain.listBox.SelectedItem, FormMain.Crystal))
                    for (int i = 0; i < FormMain.listBox.Items.Count; i++)
                        if (FormMain.listBox.Items[i] is Crystal row && phase.Matches(row, row)) { listIndex = i; break; }
                if (listIndex >= 0) // 261125Cl 追加
                {
                    var mode = FormMain.listBox.SelectionMode; // 261105Cl 追加
                    FormMain.listBox.SelectionMode = SelectionMode.One; // 261105Cl 追加
                    FormMain.listBox.SelectedIndex = listIndex; // 261105Cl 追加
                    FormMain.listBox.SelectionMode = mode; // 261105Cl 追加
                }
                //FormMain.SetRotation(g.Rotation); // 261105Cl 変更前
                //if (g.Crystal == null || g.Crystal == FormMain.Crystal) // 261105Cl 追加: 結晶がリストから消えているなど、主窓で選べなかったときは別の結晶へ方位を設定しない // 261125Cl 変更前
                //if (g.Crystal == null || ReferenceEquals(g.Crystal, FormMain.Crystal)) // 261125Cl 変更: 参照で比べる (上と同じ理由) // 261126Cl 変更前 (2 行)
                //    FormMain.SetRotation(g.Rotation); // 261105Cl 字下げ
                // 261126Cl 変更: 方位は、今の主選択の行と編集中の結晶が同定した相と同じとき (同定の後に替えていない) だけ書く。
                //  相の無い粒 (旧い経路) は従来どおり参照で比べる
                if (phase != null ? phase.Matches(FormMain.listBox.SelectedItem, FormMain.Crystal) : g.Crystal == null || ReferenceEquals(g.Crystal, FormMain.Crystal))
                {
                    FormMain.SetRotation(g.Rotation);
                    zoneAxis = FormMain.CurrentZoneAxis;
                }
            }

            //scalablePictureBoxAdvanced.Title = (FormMain.CurrentZoneAxis, new Font(WineCompat.Resolve("Arial"), 20f), Color.White, Color.Red); //260610Cl Wine時フォント切替 // 261126Cl 変更前
            // 261126Cl 変更: 主画面へ方位を書かなかった (別の相・複数の粒・同定の後に編集した) ときは、主画面の晶帯軸を題にしない
            scalablePictureBoxAdvanced.Title = zoneAxis is null ? default : (zoneAxis, new Font(WineCompat.Resolve("Arial"), 20f), Color.White, Color.Red);

            checkBoxShowObsSpots_CheckedChanged(sender, e);
            //scalablePictureBoxAdvanced.Refresh(); //上のイベントで呼ばれるので、コメントアウト
        }
        catch { }
    }

    /// <summary>261231Cl 追加: 選んでいる粒の予測スポットの図形を作り直す (bindingSourceGrains_CurrentChanged から分けた)。表示の有無は checkBoxShowObsSpots_CheckedChanged で決める</summary>
    private void showPredictedSpots()
    {
        scalablePictureBoxAdvanced.Symbols.RemoveAll(s => s.Tag == tagCalcSpot);//まず、全部削除
        // 粒と、図形の名札の前に付ける文字 (2 つ以上の粒を選んでいるときだけ、結晶の名前と番号)
        IEnumerable<(Grain Grain, string Prefix)> selected = dataGridViewGrains.SelectedRows.Count > 1
            ? dataGridViewGrains.Rows.Cast<DataGridViewRow>().Where(r => r.Selected && r.Cells is [{ Value: not null }, ..]).Select(r => (int)r.Cells[0].Value)
                .Select(n => ((Grain)dataSet.DataTableGrain.Rows[n]["Grain"], $"{dataSet.DataTableGrain.Rows[n]["CrystalName"]}{n}: "))
            : bindingSourceGrains.Current is DataRowView view ? [((Grain)view.Row["Grain"], "")] : [];
        foreach (var (g, prefix) in selected.ToList())
        {
            // 261126Cl 変更: 4 指数にするかは粒の相の晶系で決める (主画面の結晶とは別の相の粒もある)
            bool useMB = g.Phase is { } ph ? FormMain.UseMillerBravais && SymmetryStatic.MillerBravaisCapable(ph.Series) : FormMain.MillerBravaisActive;
            scalablePictureBoxAdvanced.Symbols.AddRange(g.Spots.Select(spot => new ScalablePictureBox.Symbol(
                prefix + FormMain.PlaneString(spot.Index.h, spot.Index.k, spot.Index.l, useMB), new PointD(spot.X, spot.Y), Color.LightGreen, Color.DarkGreen, 5) { Tag = tagCalcSpot }));
        }
    }

    #endregion

    #region 各種イベント

    /// <summary>270102Cl 追加: 主画面の 4 指数の切り替えを、計算したスポットの名札に伝える</summary>
    internal void UpdatePlaneIndices() { showPredictedSpots(); checkBoxShowObsSpots_CheckedChanged(this, EventArgs.Empty); }

    /// <summary>シンボル、ラベルの表示のチェックボックスイベント</summary>
    private void checkBoxShowObsSpots_CheckedChanged(object sender, EventArgs e)
    {
        checkBoxShowObsSpotLabel.Enabled = checkBoxShowObsSpotSymbol.Checked;
        checkBoxShowCalcSpotLabel.Enabled = checkBoxShowCalcSpotSymbol.Checked;

        for (int i = 0; i < scalablePictureBoxAdvanced.Symbols.Count; i++)
        {
            var s = scalablePictureBoxAdvanced.Symbols[i];
            if (s.Tag == tagObsSpot)
            {
                s.SymbolVisible = checkBoxShowObsSpotSymbol.Checked;
                s.LabelVisible = checkBoxShowObsSpotLabel.Checked;
            }
            if (s.Tag == tagCalcSpot)
            {
                s.SymbolVisible = checkBoxShowCalcSpotSymbol.Checked;
                s.LabelVisible = checkBoxShowCalcSpotLabel.Checked;
            }
        }
        scalablePictureBoxAdvanced.TitleVisible = checkBoxShowZoneAxis.Checked;

        scalablePictureBoxAdvanced.Refresh();
    }

    private void scalablePictureBoxAdvanced_StatusChanged(object sender, EventArgs e) => toolStripStatusLabelImageFilter.Text = scalablePictureBoxAdvanced.StatusLabel;

    private void radioButtonSingleGrain_CheckedChanged(object sender, EventArgs e) => numericBoxMaxGrainNum.Enabled = radioButtonMultiGrain.Checked;

    /// <summary>261105Cl 追加 (監査 I4): 電子線のときの「禁制反射を無視」のチェックの状態。X 線・中性子では、同定は運動学的に扱うので
    /// チェックによらず常に禁制反射を除く (identifySpots)。そのときはチェックを付けて無効 (灰色) にし、ここに覚えた状態へ電子線で戻す (261230Cl 訂正)</summary>
    private bool ignoreProhibitedForElectron;

    /// <summary>261105Cl 追加 (監査 I4): 「禁制反射を無視」を電子線以外のためにチェック済みの灰色に固定しているか
    /// (Control.Enabled は親が無効のときも false を返すので、状態はこちらで持つ)</summary>
    private bool ignoreProhibitedFixed;

    /// <summary>261105Cl 追加 (監査 I4): 線源が替わったとき、「禁制反射を無視」を電子線以外ではチェック済みの灰色にし、電子線に戻したら元の状態に戻す</summary>
    private void WaveLengthControl1_WaveSourceChanged(object sender, EventArgs e)
    {
        var fix = waveLengthControl1.WaveSource != WaveSource.Electron;
        if (fix == ignoreProhibitedFixed) return; // 状態は変わらない (線源のラジオボタンの切り替えでは 2 回呼ばれる)
        ignoreProhibitedFixed = fix;
        if (fix)
        {
            ignoreProhibitedForElectron = checkBoxIgnoreMultipleDiffraction.Checked;
            checkBoxIgnoreMultipleDiffraction.Checked = true;
            checkBoxIgnoreMultipleDiffraction.Enabled = false;
        }
        else
        {
            checkBoxIgnoreMultipleDiffraction.Enabled = true;
            checkBoxIgnoreMultipleDiffraction.Checked = ignoreProhibitedForElectron;
        }
    }

    private void checkBoxShowDebyeRing_CheckedChanged(object sender, EventArgs e)
    {
        SetCrystal();
        // 261105Cl 変更 (監査 I10 の決定: Debye リングの描画を戻す): リングは SetCrystal (setDebyeRings) がチェックに従って置き直すので、表示の切り替えは要らない
        //for (int i = 0; i < scalablePictureBoxAdvanced.Symbols.Count; i++) // 261105Cl 変更前 (5 行)
        //    //if (scalablePictureBoxAdvanced.Symbols[i].Shape == ScalablePictureBox.SymbolShape.Circle) // 261105Cl 変更前
        //    // 261105Cl 変更 (監査 I10): ガイド円 (Guide circles, tagScale) も同じ Circle の記号なので、このチェックを外すとガイド円まで消えていた。
        //    //  Debye リングの描画 (SetCrystal の本体) は以前から無効なので、ガイド円以外の円 (= Debye リング) だけを対象にする
        //    if (scalablePictureBoxAdvanced.Symbols[i].Shape == ScalablePictureBox.SymbolShape.Circle && scalablePictureBoxAdvanced.Symbols[i].Tag != tagScale) // 261105Cl
        //        scalablePictureBoxAdvanced.Symbols[i].SymbolVisible = checkBoxShowDebyeRing.Checked;
        //scalablePictureBoxAdvanced.Refresh(); // 261105Cl 変更前 (SetCrystal の中へ)
    }

    /// <summary>主窓の結晶 (選択) が替わったときに FormMain から呼ばれる。261105Cl 変更 (監査 I10): Debye リングを置き直して描き直す</summary>
    internal void SetCrystal()
    {
        //if (scalablePictureBoxAdvanced.PseudoBitmap == null || scalablePictureBoxAdvanced.PseudoBitmap.Width == 0) // 261105Cl 変更前 (画像の有無は setDebyeRings の中で見る)
        //    return;
        //260718Cl: 全体がコメントアウトされていた Debye リング描画の旧実装を削除 (履歴は git 参照)
        // 261126Cl 追加: 主画面の結晶を替えた・編集したら、選んでいる粒がもう主画面の結晶と一致しないとき、晶帯軸の題を消す (別の結晶の晶帯軸を残さない)
        if (bindingSourceGrains?.Current is not DataRowView current || current.Row.RowState is DataRowState.Deleted or DataRowState.Detached
            || current.Row["Grain"] is not Grain grain || FormMain is null || grain.Phase?.Matches(FormMain.listBox.SelectedItem, FormMain.Crystal) != true)
            scalablePictureBoxAdvanced.Title = default;
        setDebyeRings(); // 261105Cl 追加
        scalablePictureBoxAdvanced.Refresh(); // 261105Cl 追加
    }

    /// <summary>261105Cl 追加 (監査 I10): Debye リングの記号の Tag</summary>
    private readonly object tagDebyeRing = "DebyeRing";

    /// <summary>261105Cl 追加 (監査 I10): Debye リングの色 (主窓で選んだ結晶の順)。ガイド円 (黄)・観測スポット (水色・桃)・計算スポット (緑) と区別できる色</summary>
    private static readonly Color[] debyeRingColors = [Color.Orange, Color.Magenta, Color.Cyan, Color.Red, Color.White, Color.Lime];

    /// <summary>261105Cl 追加 (監査 I10): 結晶ごとの面間隔の一覧 (Debye リングの元)。面の一覧の生成は重いので、格子定数・空間群 (Key) が変わらず、
    /// 一覧を作った d の下限 (DMin) より小さい d が要らない限り作り直さない (校正や直接スポットが変わっても、半径の計算だけをやり直す)。
    /// 鍵は主窓で選んだ結晶のオブジェクト、編集中なら編集中の結晶 (261230Cl 訂正)。Crystal の Equals・GetHashCode は格子定数などの内容で比べる (格子定数を変えるとハッシュが変わる) ので、
    /// 参照の同一性で引く。D は d の大きい順</summary>
    private readonly Dictionary<Crystal, (string Key, double DMin, double[] D)> debyeRingCache = new(ReferenceEqualityComparer.Instance);

    /// <summary>261105Cl 追加 (監査 I10): 主窓の結晶リストで選んだ結晶 (複数なら各結晶) の Debye リングを、今の校正 (波長・カメラ長・ピクセルサイズ) と
    /// 直接スポットの位置で記号として置く (描画 = Refresh は呼び出し側)。チェックが無い・画像や直接スポットが無いときはリングを消すだけ。
    /// 結晶オブジェクトは書き換えない: 旧実装 (コメントアウトの後 260718Cl に削除) は FormMain.Crystal.SetPlanes で主窓の結晶の面の一覧 (Plane) を
    /// 書き換えていたので、ここでは格子定数と空間群だけを写した一時的な結晶で面の一覧を作る</summary>
    private void setDebyeRings()
    {
        scalablePictureBoxAdvanced.Symbols?.RemoveAll(s => s.Tag == tagDebyeRing);
        var p = scalablePictureBoxAdvanced.PseudoBitmap;
        if (!checkBoxShowDebyeRing.Checked || FormMain == null || scalablePictureBoxAdvanced.Symbols == null || p == null || p.Width <= 0 || p.Height <= 0)
            return;
        var direct = DirectSpot;
        double waveLength = WaveLength, cameraLength = CameraLength, pixelSize = PixelSize;
        if (direct.IsNaN || !(waveLength > 0) || !(cameraLength > 0) || !(pixelSize > 0))
            return;

        // 直接スポットから画像の四隅のうち最も遠い所までのリングを置く (それより小さい d のリングは画像に入らない。旧実装と同じ下限)
        var maxR = new[] { new PointD(0, 0), new PointD(p.Width, 0), new PointD(0, p.Height), new PointD(p.Width, p.Height) }.Max(corner => (corner - direct).Length);
        var dMin = waveLength / 2 / Math.Sin(Math.Atan(maxR * pixelSize / cameraLength) / 2);

        //var crystals = FormMain.listBox.SelectedItems.Cast<Crystal>().ToList(); // 261126Cl 変更前
        var crystals = FormMain.Crystals; // 261126Cl 変更 (作者の決定 11-26): 同定と同じく、編集中の値 (回折シミュレータと同じ規則) のリングを描く
        foreach (var c in debyeRingCache.Keys.Where(c => !crystals.Any(s => ReferenceEquals(s, c))).ToList())
            debyeRingCache.Remove(c); // 選択から外れた結晶の一覧は捨てる
        //for (int j = 0; j < crystals.Count; j++) // 261126Cl 変更前
        for (int j = 0; j < crystals.Length; j++) // 261126Cl
        {
            var c = crystals[j];
            if (!hasIdentificationCell(c)) continue; // 261126Cl 追加: 編集の途中の不正な格子ではリングを作らない
            var key = $"{c.A} {c.B} {c.C} {c.Alpha} {c.Beta} {c.Gamma} {c.SymmetrySeriesNumber}";
            if (!debyeRingCache.TryGetValue(c, out var cache) || cache.Key != key || cache.DMin > dMin)
            {
                var temp = new Crystal((c.A, c.B, c.C, c.Alpha, c.Beta, c.Gamma), c.SymmetrySeriesNumber, c.Name, Color.Black);
                // 旧実装と同じ条件: 等価な面・消滅則で消える面・面間隔のまったく同じ面を除き、d の差が 0.0001 nm 以下の面をまとめる
                temp.SetPlanes(double.MaxValue, dMin, true, true, true, true, HorizontalAxis.d, 0.0001, 0);
                debyeRingCache[c] = cache = (key, dMin, temp.Plane.Select(plane => plane.d).ToArray());
            }
            var color = debyeRingColors[j % debyeRingColors.Length];
            var lastRadius = double.NegativeInfinity;
            foreach (var d in cache.D) // d の大きい順 = 半径の小さい順
            {
                if (d < dMin) break;
                var radius = cameraLength * Math.Tan(2 * Math.Asin(waveLength / 2 / d)) / pixelSize; // 旧実装と同じ式 (ピクセル単位)
                if (radius - lastRadius < 1) continue; // 1 ピクセル未満で隣り合うリングは描き分けられないので間引く (描画の負担を抑える)
                scalablePictureBoxAdvanced.Symbols.Add(new ScalablePictureBox.Symbol(c.Name, direct, radius, color) { Tag = tagDebyeRing });
                lastRadius = radius;
            }
        }
    }

    private void checkBoxDetailsOfSpot_CheckedChanged(object sender, EventArgs e) => FormSpotDetails.Visible = checkBoxDetailsOfSpot.Checked;

    private void checkBoxDetailsOfFunction_CheckedChanged(object sender, EventArgs e) => pictureBox1.Visible = checkBoxDetailsOfFunction.Checked;

    #endregion

    #region Refine thickness and direction機能
    /// <summary>261105Cl 追加 (監査 I11): 精密化を計算している結晶。完了ハンドラは、その間に主窓の結晶が替わっても、この結晶の Bethe から結果を読む</summary>
    private Crystal refineCrystal;
    /// <summary>261130Cl 追加 (コード 8、codex2 第 15 回の高): 精密化を受理した時点の結晶の構造の版。完了の時点で違えば (計算中に B・占有率などを書き換えた)、結果を適用しない</summary>
    private long refineStructureVersion;
    /// <summary>261202Cl 追加 (B1 の続き、codex2 第 44 回): 精密化を受理した時点の異方性の吸収の形 (CBED も Tensor を使う)。完了の時点で違えば (計算中にオプションを切り替えた)、結果を適用しない</summary>
    private AnisotropicAbsorptionModel refineAbsorption;
    private ElasticIonModel refineIonModel; // 270102Cl 追加: 同じく、イオンの散乱因子の使い方
    /// <summary>261118Cl 追加 (codex2 の単位 5): 受理された精密化の CBED の run (進捗の分母) と、開始時に選んでいた粒 (完了の処理で読み直さない)</summary>
    private BetheMethod.CbedRunInfo refineRun;
    private Grain refineGrain;

    private void ButtonRefineThicknessAndDirection_Click(object sender, EventArgs e)
    {
        // if (FormMain.Crystal.Bethe.IsCBED_Busy) return; // 261118Cl 変更前
        if (FormMain.Crystal.Bethe.IsCBED_Busy) { toolStripStatusLabelRefine.Text = "The previous CBED calculation has not finished yet."; return; } // 261118Cl 変更 (単位 5): 黙って捨てずに理由を出す
        // 261105Cl 追加: 粒が選ばれていないときは何もしない (旧は下の bindingSourceGrains.Current で例外になり、splitContainer1 が無効のまま残った)
        if (bindingSourceGrains.Current is not DataRowView) return;
        // 261105Cl 追加 (監査 I11): この精密化は電子線の動力学回折 (Bethe 法) と比べるので、電子線のときだけ行う (旧は X 線・中性子でも 200 kV の電子線で計算していた)
        if (waveLengthControl1.WaveSource != WaveSource.Electron)
        {
            toolStripStatusLabelRefine.Text = "Refinement compares the spots with dynamical electron diffraction; set the source in Optics to electrons."; // 261105Cl 追加
            return; // 261105Cl 追加
        }
        // 261105Cl 追加 (監査 I11): 粒を同定した結晶が主窓の結晶と違うときは計算しない (旧は主窓の結晶で計算していた)。粒を選ぶと主窓でもその結晶が選ばれるので、通常は一致する
        var selectedGrain = (Grain)((DataRowView)bindingSourceGrains.Current).Row["Grain"]; // 261105Cl 追加
        //if (selectedGrain.Crystal != null && selectedGrain.Crystal != FormMain.Crystal) // 261125Cl 変更前
        //if (selectedGrain.Crystal != null && !ReferenceEquals(selectedGrain.Crystal, FormMain.Crystal)) // 261125Cl 変更: 中身が同じ別の結晶でも別とみなす // 261126Cl 変更前
        // 261126Cl 変更 (作者の決定 11-26): 同定した相 (登録行・同定に使った結晶・格子と空間群) と、今の主選択の行・編集中の結晶が一致するときだけ精密化する。
        //  同定の後に格子・空間群を編集した・別の行を選んだ・入れ替えたときは同定し直す。相の無い粒 (旧い経路) は従来どおり参照で比べる
        if (selectedGrain.Phase != null ? !selectedGrain.Phase.Matches(FormMain.listBox.SelectedItem, FormMain.Crystal)
            : selectedGrain.Crystal != null && !ReferenceEquals(selectedGrain.Crystal, FormMain.Crystal))
        {
            //toolStripStatusLabelRefine.Text = $"The selected grain belongs to {selectedGrain.CrystalName}, not to the crystal in the main window. Select the grain again (this selects its crystal) and retry."; // 261105Cl 追加 // 261125Cl 変更前
            // 261125Cl 変更 (codex2 の査読 L2 §3): 参照で比べるようになったので、結晶を「入れ替え」た (新しい実体になった) 後は選び直しても戻らない。その場合は同定し直す
            //toolStripStatusLabelRefine.Text = $"The selected grain belongs to {selectedGrain.CrystalName}, not to the crystal in the main window. Select the grain again (this selects its crystal) and retry; if the crystal was replaced or edited in the list, identify the spots again."; // 261126Cl 変更前
            // 261126Cl 変更 (codex2 査読 s13 低): 主画面に未登録の編集があると、粒を選び直しても結晶は切り替わらない (編集を守るため) ので、案内を実際の手順に
            toolStripStatusLabelRefine.Text = Localization.Loc(
                en: $"The selected grain belongs to {selectedGrain.CrystalName}, which is not the crystal (or not its values) in the main window. Save or discard pending edits, select {selectedGrain.CrystalName} in the main window, and retry; if the crystal was edited or replaced after identification, identify the spots again.",
                ja: $"選んだ粒は {selectedGrain.CrystalName} のもので、主画面の結晶 (またはその値) と一致しません。主画面の未登録の編集を確定するか取り消し、{selectedGrain.CrystalName} を選んでからやり直してください。同定の後に結晶を編集・入れ替えたときは、同定し直してください。");
            return; // 261105Cl 追加
        }
        refineCrystal = FormMain.Crystal; // 261105Cl 追加
        refineStructureVersion = refineCrystal.StructureVersion; // 261130Cl 追加 (コード 8)
        refineAbsorption = BetheMethod.AnisotropicAbsorption; // 261202Cl 追加 (B1 の続き): RunCBED が受理のときに読む値と同じ
        refineIonModel = BetheMethod.ElasticIonModel; // 270102Cl 追加
        clearStatusLabel();
        toolStripProgressBar.Value = toolStripProgressBar.Minimum; // 261221Ch 追加: 方向の採点を 1 段で表示
        sw.Restart(); // 261105Cl 追加: 進捗表示の経過時間をこの計算の開始から数える (旧はスポット検出・同定のときの時刻からの経過を表示していた)

        splitContainer1.Enabled = false;

        //イベント追加
        //FormMain.Crystal.Bethe.CBED_Completed += Bethe_CbedCompleted; // 261105Cl 変更前
        //FormMain.Crystal.Bethe.CBED_ProgressChanged += Bethe_CbedProgressChanged; // 261105Cl 変更前
        refineCrystal.Bethe.CBED_Completed += Bethe_CbedCompleted; // 261105Cl
        refineCrystal.Bethe.CBED_ProgressChanged += Bethe_CbedProgressChanged; // 261105Cl

        //ローテーション配列を作る //半径1の円の中に一辺1/Nの長さの正方形を詰め込み、一つの正方形の中心は、円の中心と一致するような問題を考える
        var directions = new List<Vector3DBase>();
        var side = 2.0 / 30;//30分割
        //var alphaMax = numericBoxSemiangle.Value * Math.PI / 1000;// 3 mrad; // 261105Cl 変更前
        // 261105Cl 修正: 入力欄 "Search angle range" の単位は mrad なので rad へは /1000 だけ (旧式は余分に π 倍で、2 mrad 指定が 6.28 mrad になっていた)
        var alphaMax = numericBoxSemiangle.Value / 1000;// 3 mrad; // 261105Cl
        var max = (int)(1 / side) + 1;

        for (int h = -max; h <= max; h++)
            for (int w = max; w >= -max; w--)
                // 261105Cl 変更前:
                //if (h * h + w * w <= max * max)
                //    directions.Add(Matrix3D.Rot(new Vector3DBase(h, -w, 0), Math.Sqrt(w * side * w * side + h * side * h * side) * alphaMax) * new Vector3DBase(0, 0, -1));
                //else
                //    directions.Add(null);
                // 261105Cl 変更: 正方格子の全点に方向を入れる (null を入れない)。円の内外は BetheMethod.cbed_DoWork の inside() が決め、外の点は計算されず振幅 0 のまま
                //  (完了時の比較で denom == 0 として飛ばされる)。旧は円 h²+w² ≤ max² の外に null を入れていたが、
                //  (1) inside() の円 (h²+w² ≤ (max+0.5)²) の方が一回り大きく、間の 64 点は null = 晶帯軸の方向として重複して計算され、
                //  (2) ディスク位置の計算 (kvac * BeamDirections[r]) が null で NullReferenceException になって、Amplitudes が null のまま完了していた
                directions.Add(Matrix3D.Rot(new Vector3DBase(h, -w, 0), Math.Sqrt(w * side * w * side + h * side * h * side) * alphaMax) * new Vector3DBase(0, 0, -1)); // 261105Cl
        var rotArray = directions.ToArray();
        // var thicknessArray = ValueEnumerable.Range(50, 500).Select(v => (double)v).ToArray(); // 261111Cl 変更前
        var thicknessArray = Enumerable.Range(50, 500).Select(v => (double)v).ToArray(); // 261111Cl 変更: ZLinq を外したので標準 LINQ

        //var g = (Grain)((DataRowView)bindingSourceGrains.Current).Row["Grain"]; // 261105Cl 変更前 (上で selectedGrain として取得済み)
        var g = selectedGrain; // 261105Cl
        //FormMain.Crystal.Bethe.RunCBED(numericBoxDiffractedWaves.ValueInteger, 200, g.Rotation, thicknessArray, rotArray, false, BetheMethod.Solver.Auto); // 261105Cl 変更前
        // 261105Cl 修正: 加速電圧を 200 kV 固定でなく Optics 欄の値 (電子線のとき waveLengthControl1.Energy = kV) にする。
        //  電子線以外の線源ではこの動力学計算は意味を持たないので、従来どおり 200 kV のままにしておく
        var accVoltage = waveLengthControl1.WaveSource == WaveSource.Electron ? waveLengthControl1.Energy : 200; // 261105Cl
        //FormMain.Crystal.Bethe.RunCBED(numericBoxDiffractedWaves.ValueInteger, accVoltage, g.Rotation, thicknessArray, rotArray, false, BetheMethod.Solver.Auto); // 261105Cl 変更前 (1 時間以上前の別セッションの変更なので残す)
        // refineCrystal.Bethe.RunCBED(numericBoxDiffractedWaves.ValueInteger, accVoltage, g.Rotation, thicknessArray, rotArray, false, BetheMethod.Solver.Auto); // 261105Cl // 261118Cl 変更前
        // 261118Cl 変更 (codex2 の単位 5): CBED 画面の方式を受け継がず従来の選び方で。結果は完了の処理で使い切るので、前回の結果は受理の時点で手放す
        //   (次の精密化の間に前回の大きな Disks を持ち続けない)。受理されなければ状態を戻して理由を出す
        refineGrain = selectedGrain;
        try
        {
            // 261221Ch 変更前
            // refineRun = refineCrystal.Bethe.RunCBED(numericBoxDiffractedWaves.ValueInteger, accVoltage, g.Rotation, thicknessArray, rotArray, false, BetheMethod.Solver.Auto,
                // beamSelection: BetheMethod.CbedBeamSelectionMethod.Legacy, releasePreviousResult: true);
            // 261221Ch 変更: 観測も計算開始時に固定する。最大値はこの粒に採用しなかった点も含む。
            var spots = dataSet.DataTableSpot.Spots;
            var maxA = spots.Count > 0 ? spots.Max(s => s.A) : 1.0;
            var observed = g.Indices.Select(i => (i.H, i.K, i.L, (double)(spots[i.No].A / maxA))).ToArray();
            refineRun = refineCrystal.Bethe.RunCBED(numericBoxDiffractedWaves.ValueInteger, accVoltage, g.Rotation, thicknessArray, rotArray, false, BetheMethod.Solver.Auto,
                beamSelection: BetheMethod.CbedBeamSelectionMethod.Legacy, releasePreviousResult: true, spots: observed);
        }
        // catch (Exception ex) when (ex is ArgumentException or InvalidOperationException) // 261118Cl 変更前 (1 時間より前の版)
        catch (Exception ex) // 261118Cl 変更 (レビュー): どの例外でも UI を戻す
        {
            refineCrystal.Bethe.CBED_Completed -= Bethe_CbedCompleted;
            refineCrystal.Bethe.CBED_ProgressChanged -= Bethe_CbedProgressChanged;
            refineRun = null; refineGrain = null;
            splitContainer1.Enabled = true;
            toolStripStatusLabelRefine.Text = ex.Message;
        }
    }

    private void Bethe_CbedCompleted(object sender, RunWorkerCompletedEventArgs e)
    {
        //イベント削除
        //FormMain.Crystal.Bethe.CBED_Completed -= Bethe_CbedCompleted; // 261105Cl 変更前
        //FormMain.Crystal.Bethe.CBED_ProgressChanged -= Bethe_CbedProgressChanged; // 261105Cl 変更前
        // 261105Cl 変更 (監査 I11): 計算を始めた結晶 (refineCrystal) の Bethe から外し、結果も読む。旧は完了時の主窓の結晶を見たので、
        //  計算中に主窓の結晶を替えると購読が外れず、別の結晶の Disks を読んでいた
        var bethe = refineCrystal.Bethe; // 261105Cl 追加
        bethe.CBED_Completed -= Bethe_CbedCompleted; // 261105Cl
        bethe.CBED_ProgressChanged -= Bethe_CbedProgressChanged; // 261105Cl

        // 261105Cl 追加: 計算が失敗・中断したときは結果を使わずに戻る (旧は不完全な Disks のまま下へ進んだ)
        if (e.Error != null || e.Cancelled)
        {
            splitContainer1.Enabled = true;
            toolStripStatusLabelRefine.Text = e.Error != null ? $"Refinement failed: {e.Error.Message}" : "Refinement cancelled.";
            return;
        }

        // 261221Ch 変更前
        //検出しているスポットの強度を取得
        // var spots = dataSet.DataTableSpot.Spots;

        //現在選択しているグレインと対応させる
        // var grain = (Grain)((DataRowView)bindingSourceGrains.Current).Row["Grain"]; // 261118Cl 変更前: 完了の時点で選ばれている粒を読んでいた
        var grain = refineGrain ?? (Grain)((DataRowView)bindingSourceGrains.Current).Row["Grain"]; // 261118Cl 変更 (単位 5): 開始時の粒
        // 261221Ch 変更前
        // var result = (BetheMethod.CbedSimulationResult)e.Result; // 261118Cl 追加 (単位 5): この run の結果 (失敗・取消は上で戻っている)

        //Bethe.Disk中のインデックスと、g.Indicesの対応付け
        //260718Cl 変更: index ごとの disk 全走査 + spots.Max の反復を、(H,K,L)→index 辞書 (重複キーは旧挙動どおり不採用) と maxA の一次計算に
        //var disks = FormMain.Crystal.Bethe.Disks; // 261105Cl 変更前
        // var disks = bethe.Disks; // 261105Cl // 261118Cl 変更前
        // var disks = result.Disks; // 261118Cl 変更 (単位 5)
        // var maxA = spots.Count > 0 ? spots.Max(s => s.A) : 1.0;//260718Cl (codex 指摘): 旧は foreach 内で呼ぶため空 spots で Max が走らなかった。ループ前 hoist に伴い空ガード
        // var diskIndex = new Dictionary<(int H, int K, int L), int>();
        // for (int i = 0; i < disks[0].Length; i++)
            // if (!diskIndex.TryAdd((disks[0][i].H, disks[0][i].K, disks[0][i].L), i))
                // diskIndex[(disks[0][i].H, disks[0][i].K, disks[0][i].L)] = -1;//重複 HKL は対応付け対象外
        // var corrTable = new List<(int index, double intensity)>();
        // foreach (var (No, H, K, L) in grain.Indices)
            // if (diskIndex.TryGetValue((H, K, L), out var di) && di >= 0)
                // corrTable.Add((di, spots[No].A / maxA));

        // var bestResidual = double.PositiveInfinity;
        // var bestThickness = 0.0;
        // var bestDirection = new Vector3DBase();

        // R = (oI_1 - a * cI_1)^2 + (oI_2 - a * cI_2)^2 + .... + (oI_n - a * cI_n)^2 の最小化問題
        //この時 a = (oI_1 * cI_1 + oI_2 * cI_2 + ... oI_n * cI_n) / (cI_1^2 + cI_2^2 + ... cI_n^2)
        //for (int t = 0; t < FormMain.Crystal.Bethe.Thicknesses.Length; t++) // 261105Cl 変更前
        // for (int t = 0; t < result.Thicknesses.Length; t++) // 261105Cl // 261118Cl 変更 (単位 5): bethe.Thicknesses → result.Thicknesses (以下 3 か所も同じ)
        // {
            //for (int r = 0; r < FormMain.Crystal.Bethe.BeamDirections.Length; r++) // 261105Cl 変更前
            // for (int r = 0; r < result.BeamDirections.Length; r++) // 261105Cl
            // {
                //var numer = corrTable.Sum(c => c.intensity * disks[t][c.index].Amplitudes[r].MagnitudeSquared()); // 261105Cl 変更前
                //var denom = corrTable.Sum(c => Math.Pow(disks[t][c.index].Amplitudes[r].MagnitudeSquared(), 2)); // 261105Cl 変更前
                // 261105Cl 変更: Amplitudes (CBED の表示用に、検出器上で重なった他のディスクの強度を足し込んだもの) ではなく、入射方向 r ごとの振幅 RawAmplitudes を使う。
                //  SAED は平行照射なので r ごとに独立した 1 枚の回折図形であり、重なりを足すと別の入射方向の強度が混ざる (ディスクが重ならなければ両者は一致する)
                // var numer = corrTable.Sum(c => c.intensity * disks[t][c.index].RawAmplitudes[r].MagnitudeSquared()); // 261105Cl
                // var denom = corrTable.Sum(c => Math.Pow(disks[t][c.index].RawAmplitudes[r].MagnitudeSquared(), 2)); // 261105Cl
                // if (denom != 0)
                // {
                    // var a = numer / denom;
                    //var residual = corrTable.Sum(c => Math.Pow(c.intensity - a * disks[t][c.index].Amplitudes[r].MagnitudeSquared(), 2)); // 261105Cl 変更前
                    // var residual = corrTable.Sum(c => Math.Pow(c.intensity - a * disks[t][c.index].RawAmplitudes[r].MagnitudeSquared(), 2)); // 261105Cl
                    // if (bestResidual > residual)
                    // {
                        // bestResidual = residual;
                        //bestThickness = FormMain.Crystal.Bethe.Thicknesses[t]; // 261105Cl 変更前
                        //bestDirection = FormMain.Crystal.Bethe.BeamDirections[r]; // 261105Cl 変更前
                        // bestThickness = result.Thicknesses[t]; // 261105Cl
                        // bestDirection = result.BeamDirections[r]; // 261105Cl
                    // }
                // }
            // }
        // }
        // 261221Ch 変更: 全ディスクを保持せず、方向ごとに求めた最良値だけを受け取る。
        var result = (BetheMethod.CbedSpotFit)e.Result;
        var (bestResidual, bestThickness, bestDirection) = (result.Residual, result.Thickness, result.Direction);

        splitContainer1.Enabled = true;
        //2022/08/04 書き直す必要あり
        //FormMain.SetRotation(bestDirection * grain.Rotation);
        //FormMain.SetRotation(grain.Rotation); // 261105Cl 変更前: 方位は元のまま (bestDirection は使われず、厚みだけが反映されていた)

        // 261105Cl 追加: 比較できるスポットが無かったときは何も変えずに戻る (旧は厚み 0 nm を回折シミュレーターへ設定していた)
        if (double.IsPositiveInfinity(bestResidual))
        {
            toolStripStatusLabelRefine.Text = "Refinement failed: no indexed spot could be compared with the calculation.";
            return;
        }

        // 261105Cl 追加: 方位の精密化。BeamDirections[r] は、結晶を grain.Rotation で回した状態での入射方向 (画面座標系: 右 +X、上 +Y、手前 +Z。基準は (0,0,-1))。
        //  bestDirection を (0,0,-1) へ重ねる最小の回転 (軸 = bestDirection × (0,0,-1) で面内、角度 = 傾き) を grain.Rotation に左から掛ける
        //  (FormMain の回転ボタンと同じく、画面座標系の回転を左から掛ける流儀)。軸が面内なので、面内の回転 (スポットの位置) は 1 次では変わらない
        // 261130Cl 追加 (コード 8、codex2 第 15 回の高): 計算中に同じ結晶の構造 (B・占有率・原子・格子) を書き換えたら、編集前の構造の結果なので
        //  粒の方位・主画面の方位・厚さのどれにも適用しない (主画面の結晶の参照・格子・空間群が同じでも、構造の版で見分ける)
        if (refineCrystal.StructureVersion != refineStructureVersion)
        {
            toolStripStatusLabelRefine.Text = Localization.Loc(
                en: "Refinement not applied: the crystal's structure (atoms, occupancies, B, or cell) was edited during the calculation. Refine again.",
                ja: "精密化の結果は適用しませんでした。計算の間に結晶の構造 (原子・占有率・B・格子) が編集されました。もう一度精密化してください。");
            return;
        }
        // 261202Cl 追加 (B1 の続き、codex2 第 44 回): 計算中に吸収の形 (オプション ▸ 吸収に原子変位テンソルをそのまま使う) を切り替えたら、前の形の結果なので適用しない
        //if (BetheMethod.AnisotropicAbsorption != refineAbsorption) // 270102Cl 変更前
        if (BetheMethod.AnisotropicAbsorption != refineAbsorption || BetheMethod.ElasticIonModel != refineIonModel) // 270102Cl 変更: イオンの散乱因子の切り替えも同じ扱い
        {
            toolStripStatusLabelRefine.Text = Localization.Loc(
                en: "Refinement not applied: the option of the ionic scattering factors or of the absorption (full displacement tensor) was switched during the calculation. Refine again.",
                ja: "精密化の結果は適用しませんでした。計算の間に、イオン散乱因子または吸収 (原子変位テンソル) のオプションが切り替えられました。もう一度精密化してください。");
            return;
        }
        // 270102Cl 追加: 計算の間に別の画像を読むなどして、候補の表から消えた粒の結果は使わない
        if (!dataSet.DataTableCandidate.Rows.Cast<DataRow>().Any(r => ((List<Grain>)r["Candidate"]).Contains(grain)))
        {
            toolStripStatusLabelRefine.Text = Localization.Loc(
                en: "Refinement not applied: the grain is no longer in the list of candidates.",
                ja: "精密化の結果は適用しませんでした。この粒は、もう候補の一覧にありません。");
            return;
        }
        var tilt = Math.Asin(Math.Min(1, Math.Sqrt(bestDirection.X * bestDirection.X + bestDirection.Y * bestDirection.Y))); // 261105Cl 追加
        // grain.Rotation = Matrix3D.Rot(Vector3DBase.VectorProduct(bestDirection, new Vector3DBase(0, 0, -1)), tilt) * grain.Rotation; // 261105Cl 追加 // 261118Cl 変更前
        // 261118Cl 変更 (codex2 第 6 回): 補正の基準は計算した方位 (result.BaseRotation)。完了の時点の粒の方位は、計算中に変わりうる
        grain.Rotation = Matrix3D.Rot(Vector3DBase.VectorProduct(bestDirection, new Vector3DBase(0, 0, -1)), tilt) * result.BaseRotation;
        var observed = dataSet.DataTableSpot.ReciprocalVectors; // 270102Cl 追加: 位置の残差も、新しい方位で測り直す (同定と同じ定義。前の方位の値が、新しい方位と並んで書き出されていた)
        grain.Residual = grain.Indices.Average(o => (grain.Rotation * (o.H * refineCrystal.A_Star + o.K * refineCrystal.B_Star + o.L * refineCrystal.C_Star) - observed[o.No]).Length2); // 270102Cl 追加
        // 261105Cl 変更 (監査 I11): 主窓の結晶が計算した結晶のままのときだけ方位を主窓へ設定する (計算中に替えられたときは粒の方位だけ更新する)
        //var applied = FormMain.Crystal == refineCrystal; // 261105Cl 追加 // 261125Cl 変更前
        //var applied = ReferenceEquals(FormMain.Crystal, refineCrystal); // 261125Cl 変更 (codex2 の 11-25 の議論 観点 C §1-1): 中身が同じ別の結晶へ方位・厚さを書かない // 261126Cl 変更前
        // 261126Cl 変更: 加えて、計算の間に主選択の行・格子・空間群が替わっていないこと (同定した相と一致すること)
        var applied = ReferenceEquals(FormMain.Crystal, refineCrystal)
            && (grain.Phase == null || grain.Phase.Matches(FormMain.listBox.SelectedItem, FormMain.Crystal));
        if (applied) // 261105Cl 追加
        {
            FormMain.SetRotation(grain.Rotation); // 261105Cl 追加 // 261105Cl 字下げ
            //scalablePictureBoxAdvanced.Title = (FormMain.CurrentZoneAxis, new Font(WineCompat.Resolve("Arial"), 20f), Color.White, Color.Red); // 261105Cl 追加: 晶帯軸の表示を更新 // 261105Cl 字下げ // 261126Cl 変更前
            // 261126Cl 変更 (codex2 査読 s13 低): 晶帯軸の題は、精密化した粒だけを表示しているときに出す (複数の粒の重ね描きには出さない)
            var rows = dataGridViewGrains.SelectedRows;
            scalablePictureBoxAdvanced.Title = rows.Count == 1 && rows[0].DataBoundItem is DataRowView view && ReferenceEquals(view["Grain"], grain)
                ? (FormMain.CurrentZoneAxis, new Font(WineCompat.Resolve("Arial"), 20f), Color.White, Color.Red) : default;
            scalablePictureBoxAdvanced.Refresh(); // 261105Cl 追加 // 261105Cl 字下げ
        }

        showPredictedSpots(); // 261231Cl 追加: 予測スポットの図形も、精密化した方位に合わせる
        checkBoxShowObsSpots_CheckedChanged(this, EventArgs.Empty); // 261231Cl 追加

        // FormMain.FormDiffractionSimulator.Thickness = bestThickness; // 261118Cl 変更前: 主窓の結晶が替わっていても厚さを書いていた
        if (applied) FormMain.FormDiffractionSimulator.Thickness = bestThickness; // 261118Cl 変更 (codex2 第 6 回): 方位と同じ所属の判定
        toolStripProgressBar.Value = toolStripProgressBar.Maximum; // 261221Ch 追加: 途中の通知は数方向おき

        // 261105Cl 追加: 結果をステータスバーへ。最良の方向が探索範囲の外周 (傾きが Search angle range 以上。外周の点はすべてこれに入る) にあるときは、
        //  真の最適が範囲の外にあり得ることを知らせる。粒の方位は更新済みなので、もう一度押せば新しい方位のまわりを探す
        //toolStripStatusLabelRefine.Text = $"Refined: thickness {bestThickness:f0} nm, beam tilt {tilt * 1000:f2} mrad, zone axis {FormMain.CurrentZoneAxis}, residual {bestResidual:g3}"; // 261105Cl 変更前 (別セッションの 1 時間以上前の追加なので残す)
        toolStripStatusLabelRefine.Text = applied // 261105Cl 変更 (監査 I11)
            ? $"Refined: thickness {bestThickness:f0} nm, beam tilt {tilt * 1000:f2} mrad, zone axis {FormMain.CurrentZoneAxis}, residual {bestResidual:g3}" // 261105Cl
            : $"Refined: thickness {bestThickness:f0} nm, beam tilt {tilt * 1000:f2} mrad, residual {bestResidual:g3}. The crystal in the main window changed during the calculation, so the orientation was only stored in the grain."; // 261105Cl 追加
        if (tilt >= numericBoxSemiangle.Value / 1000 * (1 - 1e-9)) // 261105Cl 追加
            toolStripStatusLabelRefine.Text += $". The best direction is at the edge of the search range ({numericBoxSemiangle.Value:f1} mrad); the optimum may lie outside. Refine again or widen the range."; // 261105Cl 追加
    }

    bool skipProgressChangedEvent = false;
    private void Bethe_CbedProgressChanged(object sender, ProgressChangedEventArgs e)
    {

        if (skipProgressChangedEvent) return;
        skipProgressChangedEvent = true;
        var current = e.ProgressPercentage;
        // 261221Ch 変更前
        // var solver = (string)e.UserState; var sec = sw.ElapsedMilliseconds / 1000.0;
        var sec = sw.ElapsedMilliseconds / 1000.0; // 261221Ch 変更: 精密化はディスクを組み立てない。
        //var divisionNumber = FormMain.Crystal.Bethe.RotationArrayValidLength; // 261105Cl 変更前
        // var divisionNumber = refineCrystal.Bethe.RotationArrayValidLength; // 261105Cl (監査 I11: 計算している結晶の Bethe) // 261118Cl 変更前
        var divisionNumber = refineRun?.ValidDirectionCount ?? refineCrystal.Bethe.RotationArrayValidLength; // 261118Cl 変更 (単位 5): この run の分母
        // if (solver != null && solver.StartsWith("Compiling disks", StringComparison.Ordinal)) divisionNumber = 1000; // 261118Cl 追加 (1 時間より前の版)
        // 261118Cl 変更 (レビュー): 円盤の組み立ては千分率で届く。経過時間は精密化の開始からなので、この段は進み具合だけを出す (time/pixel・残り時間は誤るので出さない)
        // 261221Ch 変更前
        // if (solver != null && solver.StartsWith("Compiling disks", StringComparison.Ordinal))
        // {
            // if (current > 0 && current <= 1000) toolStripProgressBar.Value = toolStripProgressBar.Maximum * current / 1000;
            // toolStripStatusLabelRefine.Text = $"Compiling disks: {current / 10.0:f1} % completed";
            // skipProgressChangedEvent = false; return;
        // }
        if (divisionNumber <= 0 || current <= 0) { skipProgressChangedEvent = false; return; } // 261118Cl 追加
        var progress = (int)(100.0 * current / divisionNumber);
        if (progress <= 100)
            toolStripProgressBar.Value = toolStripProgressBar.Maximum * current / divisionNumber;
        toolStripStatusLabelRefine.Text = $"Elapsed time : {sec:f2} s,  time/pixel: ";
        toolStripStatusLabelRefine.Text += sec / current > 0.9 ? $"{sec / current:f2} s,  " : $"{sec / current * 1000:f2} ms, ";
        toolStripStatusLabelRefine.Text += $"{100.0 * current / divisionNumber:f1} % completed,  wait for {sec * (divisionNumber - current) / current:f2} s";

        // 260428Cl Application.DoEvents() を削除 (BackgroundWorker の ProgressChanged は UI スレッドで動作するため不要)
        skipProgressChangedEvent = false;
    }

    #endregion

    #region 表示画像のコピー、保存
    private void saveAsMetafileToolStripMenuItem_Click(object sender, EventArgs e) => scalablePictureBoxAdvanced.SaveAsMetafile();

    private void saveAsBitmapToolStripMenuItem1_Click(object sender, EventArgs e) => scalablePictureBoxAdvanced.SaveAsPNG();

    private void copyAsMetafileToolStripMenuItem_Click(object sender, EventArgs e) => scalablePictureBoxAdvanced.copyAsMetafile();

    private void copyAsBitmapToolStripMenuItem_Click(object sender, EventArgs e) => scalablePictureBoxAdvanced.CopyAsBitmap();

    #endregion

    private void radioButtonPixelSizeUnitReal_CheckedChanged(object sender, EventArgs e)
    {
        numericBoxCameraLength.Enabled = radioButtonPixelSizeUnitReal.Checked;
        NumericBoxPixelSize_ValueChanged(sender, e); // 261105Cl 追加 (監査 I6): 単位を替えると同じ数値でも mm での値が変わるので、検出器と d を直す
    }

    // 261231Cl 変更: キーの割り当ては Shortcuts.cs の一覧へ移した (FormSpotIDV2_KeyDown を次の 2 つに分けた)。Ctrl+Shift+矢印は結晶の回転になった
    //private void FormSpotIDV2_KeyDown(object sender, KeyEventArgs e)
    //{
    //    if (e.KeyCode == Keys.Escape && angleSpots.Count != 0) // 261124Cl 追加 (GitHub #74): Esc で角の測定を消す
    //    {
    //        angleSpots.Clear();
    //        updateAngle();
    //        scalablePictureBoxAdvanced.Refresh();
    //        e.Handled = e.SuppressKeyPress = true;
    //        return;
    //    }

    //    if (bindingSourceObsSpots.Current != null && bindingSourceObsSpots.Current is DataRowView view)
    //    {
    //        if (e.Control && (e.KeyCode == Keys.Up || e.KeyCode == Keys.Down || e.KeyCode == Keys.Right || e.KeyCode == Keys.Left))
    //        {
    //            var step = 1 / scalablePictureBoxAdvanced.ZoomAndCenter.Zoom;

    //            try
    //            {
    //                if (e.KeyCode == Keys.Up)
    //                    view.Row["Y0"] = (double)view.Row["Y0"] - step;
    //                if (e.KeyCode == Keys.Down)
    //                    view.Row["Y0"] = (double)view.Row["Y0"] + step;
    //                if (e.KeyCode == Keys.Right)
    //                    view.Row["X0"] = (double)view.Row["X0"] + step;
    //                if (e.KeyCode == Keys.Left)
    //                    view.Row["X0"] = (double)view.Row["X0"] - step;

    //                dataSet.DataTableSpot.ResetDspacing();
    //                bindingSourceObsSpots_ListChanged(sender, new ListChangedEventArgs(ListChangedType.ItemChanged, bindingSourceObsSpots.Position));
    //            }
    //            catch { }
    //            e.SuppressKeyPress = true;
    //        }
    //    }
    //}
    /// <summary>261124Cl 追加 (GitHub #74): 角の測定を消す (キー操作用)。測定が無ければ false</summary>
    internal bool ClearAngle()
    {
        if (angleSpots.Count == 0) return false;
        angleSpots.Clear();
        updateAngle();
        scalablePictureBoxAdvanced.Refresh();
        return true;
    }

    /// <summary>選んでいるスポットを、画面の 1 画素分だけ矢印の向きへ動かす (キー操作用)。選んでいなければ false</summary>
    internal bool MoveCurrentSpot(Keys arrow)
    {
        if (bindingSourceObsSpots.Current is not DataRowView view) return false;
        var step = 1 / scalablePictureBoxAdvanced.ZoomAndCenter.Zoom;
        try
        {
            if (arrow is Keys.Up or Keys.Down)
                view.Row["Y0"] = (double)view.Row["Y0"] + (arrow == Keys.Down ? step : -step);
            else
                view.Row["X0"] = (double)view.Row["X0"] + (arrow == Keys.Right ? step : -step);

            dataSet.DataTableSpot.ResetDspacing();
            bindingSourceObsSpots_ListChanged(this, new ListChangedEventArgs(ListChangedType.ItemChanged, bindingSourceObsSpots.Position));
        }
        catch { }
        return true;
    }

    /// <summary>261124Cl 追加 (GitHub #74): 選んだスポットの番号と、3 個そろえば画像上の角 ∠A–B–C (頂点 B、0〜180°) をステータスバーに出す。
    /// 削除・全消去・CSV の読み込みで行が表から外れていたら測定を捨てる</summary>
    private void updateAngle()
    {
        if (angleSpots.Any(r => r.RowState is DataRowState.Detached or DataRowState.Deleted))
            angleSpots.Clear();
        if (angleSpots.Count == 0)
        {
            toolStripStatusLabelAngle.Text = "";
            return;
        }
        var text = "∠" + string.Join("–", angleSpots.Select(r => r.No.ToString()).Concat(Enumerable.Repeat("?", 3 - angleSpots.Count)));
        if (angleSpots.Count == 3)
        {
            var angle = imageAngle();
            text += double.IsNaN(angle) ? " = —" : $" = {angle:f2}°";
        }
        toolStripStatusLabelAngle.Text = text;
    }

    /// <summary>261124Cl 追加 (GitHub #74): 測角の Shift + 左押下のあと、離すまでの移動を消費する (画像が跳ばないように)</summary>
    private bool scalablePictureBoxAdvanced_MouseMove2(object sender, MouseEventArgs e, Crystallography.PointD pt)
        => angleMouseHeld && (e.Button & MouseButtons.Left) == MouseButtons.Left;

    /// <summary>261124Cl 追加 (GitHub #74): 左ボタンを離したら消費をやめる (離す処理そのものはコントロール本体に任せる)</summary>
    private bool scalablePictureBoxAdvanced_MouseUp2(object sender, MouseEventArgs e, Crystallography.PointD pt)
    {
        if (e.Button == MouseButtons.Left)
            angleMouseHeld = false;
        return false;
    }

    /// <summary>261124Cl 追加 (GitHub #74): 画像の画素座標 (フィットした x0, y0) での角 ∠A–B–C (度、0〜180°)。頂点と端点が重なれば NaN</summary>
    private double imageAngle()
    {
        PointD b = new(angleSpots[1].x0, angleSpots[1].y0), u = new PointD(angleSpots[0].x0, angleSpots[0].y0) - b, v = new PointD(angleSpots[2].x0, angleSpots[2].y0) - b;
        if (u.Length == 0 || v.Length == 0)
            return double.NaN;
        return Math.Atan2(Math.Abs(u.X * v.Y - u.Y * v.X), u * v) / Math.PI * 180;
    }

    /// <summary>261124Cl 追加 (GitHub #74): 選んだスポットに丸、順に結ぶ線、3 個そろえば頂点の弧と角の値を描く</summary>
    private void scalablePictureBoxAdvanced_Paint2(object sender, PaintEventArgs e)
    {
        if (angleSpots.Count == 0 || angleSpots.Any(r => r.RowState is DataRowState.Detached or DataRowState.Deleted))
            return;
        var pts = angleSpots.Select(r => scalablePictureBoxAdvanced.ConvertToClientPt(new PointD(r.x0, r.y0)).ToPointF()).ToArray();
        if (pts.Any(p => !float.IsFinite(p.X) || !float.IsFinite(p.Y))) // 再フィットで座標が NaN になったスポットは描かない (GDI+ が例外を出す)
            return;
        var s = DeviceDpi / 96f; // 丸・弧・余白・線幅は画面の拡大率に合わせる
        var g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        using var pen = new Pen(Color.Orange, 2f * s);
        foreach (var p in pts)
            g.DrawEllipse(pen, p.X - 9 * s, p.Y - 9 * s, 18 * s, 18 * s);
        for (int i = 1; i < pts.Length; i++)
            g.DrawLine(pen, pts[i - 1], pts[i]);

        var angle = pts.Length == 3 ? imageAngle() : double.NaN;
        if (!double.IsNaN(angle))
        {
            // 画面の座標 (y 下向き) で x 軸から時計回りの角。DrawArc も同じ向きに測る
            var a1 = Math.Atan2(pts[0].Y - pts[1].Y, pts[0].X - pts[1].X) / Math.PI * 180;
            var a2 = Math.Atan2(pts[2].Y - pts[1].Y, pts[2].X - pts[1].X) / Math.PI * 180;
            var sweep = a2 - a1;
            if (sweep > 180) sweep -= 360;
            else if (sweep <= -180) sweep += 360;
            // 弧の半径は 28 px (拡大率倍)。縮小表示で辺が短いときは辺の 6 割まで縮め、弧が線からはみ出さないようにする
            var r = (float)Math.Min(28 * s, 0.6 * Math.Min(double.Hypot(pts[0].X - pts[1].X, pts[0].Y - pts[1].Y), double.Hypot(pts[2].X - pts[1].X, pts[2].Y - pts[1].Y)));
            if (r >= 2) g.DrawArc(pen, pts[1].X - r, pts[1].Y - r, 2 * r, 2 * r, (float)a1, (float)sweep);

            // 角の値は、弧の二等分線の上で弧の外側に置く
            var mid = (a1 + sweep / 2) / 180 * Math.PI;
            var label = $"{angle:f2}°"; // ステータスバーと同じ小数 2 桁 (画像を保存して転記した値と照合できるように)
            using var font = new Font(Font.FontFamily, 11f, FontStyle.Bold);
            var size = g.MeasureString(label, font);
            var c = new PointF(pts[1].X + (float)Math.Cos(mid) * (r + 6 * s + size.Width / 2), pts[1].Y + (float)Math.Sin(mid) * (r + 4 * s + size.Height / 2));
            g.DrawString(label, font, Brushes.Black, c.X - size.Width / 2 + 1, c.Y - size.Height / 2 + 1);
            g.DrawString(label, font, Brushes.Orange, c.X - size.Width / 2, c.Y - size.Height / 2);
        }
    }

    private void checkBoxGuideCircles_CheckedChanged(object sender, EventArgs e)
    {
        bindingSourceObsSpots_ListChanged(sender, new ListChangedEventArgs(ListChangedType.ItemChanged, 0));
    }

    #region 260801Cl 追加: マクロ (ReciPro.SpotID クラス) 用の公開 API
    // マクロは UI スレッド上で同期実行されるため、時間のかかる処理 (FindSpots / Identify) も
    // BackgroundWorker を使わずその場で実行し、戻った時点で結果が確定しているようにする。

    /// <summary>スポットを検出してフィッティングする (Find spots ボタン相当)。戻った時点で完了している。</summary>
    public void FindSpots() => findSpots(true).GetAwaiter().GetResult();

    /// <summary>結晶リストで選択されている結晶を対象に方位同定を実行し (Identify spots ボタン相当)、見つかった候補数を返す。
    /// 結晶が 1 つも選択されていない場合は何もせず 0 を返す。</summary>
    public int Identify()
    {
        //画像とスポットが揃っていない状態で呼ばれても落ちないようにする。
        //スポットが 0 件だと DataTableSpot.ReciprocalVectors が null を返して同定処理が NullReferenceException になり、
        //1 件でも方位は決まらない (getRotationCandidatesFrom2Spots2 は 2 スポットの組で回転を求める) ので閾値は 2。
        if (scalablePictureBoxAdvanced.PseudoBitmap == null || dataSet.DataTableSpot.Rows.Count < 2)
            return 0;

        //var crystals = FormMain.listBox.SelectedItems.Cast<Crystal>().ToList(); // 261126Cl 変更前 (3 行)
        //if (crystals.Count == 0)
        //    return 0;
        var phases = captureIdentificationPhases(); // 261126Cl 変更 (作者の決定 11-26): GUI と同じく編集中の値で同定する
        if (phases is null || phases.Count == 0)
            return 0;

        sw.Restart();
        clearStatusLabel();
        //var candidates = identifySpots(crystals); // 261126Cl 変更前
        //var candidates = identifySpots(phases); // 261126Cl // 261231Cl 変更前
        var input = captureIdentificationInput(phases); // 261231Cl 追加
        var result = identifySpots(input); // 261231Cl 変更
        setCandidates(result, input); // 261231Cl 変更 (旧: candidates が null なら 0 を返し、setCandidates(candidates))
        return result.Candidates.Count; // 261231Cl 変更
    }

    /// <summary>検出済みスポットの個数。</summary>
    public int NumberOfDetectedSpots => dataSet.DataTableSpot.Rows.Count;

    /// <summary>同定された候補の個数。</summary>
    public int NumberOfCandidates => dataSet.DataTableCandidate.Rows.Count;

    /// <summary>261231Cl 追加: 最後の同定で、合う方位が多すぎて一部しか調べられず、ほかにも同じくらいよい方位がありうるか</summary>
    public bool SearchIncomplete { get; private set; }

    /// <summary>入射線のエネルギー。単位は X 線・電子線では keV、中性子線では meV。</summary>
    public double Energy { get => waveLengthControl1.Energy; set => waveLengthControl1.Energy = value; }

    /// <summary>入射線の種類。</summary>
    public WaveSource Source { get => waveLengthControl1.WaveSource; set => waveLengthControl1.WaveSource = value; }

    // 既存の PixelSize は「取得時は必ず mm へ換算、設定時は選択中の単位のまま」という非対称な仕様で
    // (AreaDetector が mm を要求するため)、外部から読み書きすると値が往復しない。単位ごとに対称な入口を用意する。
    // DifSim の ImageResolutionInMM / ImageResolutionInNMinv と同じ形。

    /// <summary>ピクセルサイズを mm 単位で取得/設定する (設定すると単位表示も mm へ切り替わる。取得では切り替えない)。</summary>
    public double PixelSizeInMM
    {
        //get { radioButtonPixelSizeUnitReal.Checked = true; return numericBoxPixelSize.Value; } // 261105Cl 変更前
        // 261105Cl 変更 (監査 I6): 取得するだけで単位を mm に切り替えると、欄の数値 (nm⁻¹ の値) がそのまま mm と読み替えられて校正が変わっていた。
        //  単位は替えずに mm へ換算した値を返す (PixelSize の getter と同じ換算)
        get => PixelSize; // 261105Cl
        set { radioButtonPixelSizeUnitReal.Checked = true; numericBoxPixelSize.Value = value; }
    }

    /// <summary>ピクセルサイズを nm^-1 単位で取得/設定する (設定すると単位表示も nm^-1 へ切り替わる。取得では切り替えない)。</summary>
    public double PixelSizeInNMinv
    {
        //get { radioButtonPixelSizeUnitInverse.Checked = true; return numericBoxPixelSize.Value; } // 261105Cl 変更前
        // 261105Cl 変更 (監査 I6): 同上。mm で入れているときは PixelSize の換算 (mm = L tan(2 asin(λ p / 2))) の逆 p = 2 sin(atan(mm / L) / 2) / λ で返す
        get => radioButtonPixelSizeUnitInverse.Checked ? numericBoxPixelSize.Value : 2 * Math.Sin(Math.Atan(numericBoxPixelSize.Value / CameraLength) / 2) / WaveLength; // 261105Cl
        set { radioButtonPixelSizeUnitInverse.Checked = true; numericBoxPixelSize.Value = value; }
    }

    /// <summary>検出するスポットの最大個数。</summary>
    public int MaxNumberOfSpots { get => numericBoxNumberOfSpots.ValueInteger; set => numericBoxNumberOfSpots.Value = value; }

    /// <summary>多重回折で現れる消滅則違反の反射を無視するかどうか。
    /// 261105Cl 追記 (監査 I4): X 線・中性子では常に無視するので true を返し、そのときに設定した値は電子線に戻したときの状態として覚える。</summary>
    //public bool IgnoreProhibitedReflections { get => checkBoxIgnoreMultipleDiffraction.Checked; set => checkBoxIgnoreMultipleDiffraction.Checked = value; } // 261105Cl 変更前
    public bool IgnoreProhibitedReflections // 261105Cl 変更 (監査 I4)
    {
        get => checkBoxIgnoreMultipleDiffraction.Checked;
        set { if (ignoreProhibitedFixed) ignoreProhibitedForElectron = value; else checkBoxIgnoreMultipleDiffraction.Checked = value; }
    }

    /// <summary>複数グレインを探索するかどうか。false なら単一グレイン。</summary>
    public bool MultiGrain
    {
        get => radioButtonMultiGrain.Checked;
        set { radioButtonMultiGrain.Checked = value; radioButtonSingleGrain.Checked = !value; }
    }

    /// <summary>複数グレイン探索時に探すグレイン方位の最大個数。</summary>
    public int MaxNumberOfGrains { get => numericBoxMaxGrainNum.ValueInteger; set => numericBoxMaxGrainNum.Value = value; }

    #endregion
}

