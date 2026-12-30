using MathNet.Numerics.LinearAlgebra.Double;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace ReciPro;

public partial class DiffractionPatternControl : UserControlBase
{
    public DiffractionPatternControl() => InitializeComponent();

    #region プロパティ, フィールド

    // public PseudoBitmap DiffractionPattern;
    private PseudoBitmap pseudoBitmap = new();

    private List<Crystal> crystals = null;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public List<Crystal> Crystals
    {
        set { crystals = value; SetPlaneIndex(); }
        get => crystals;
    }

    #region WaveProperty関連

    public double Cameralength
    {
        set => numericBoxCameraLength.Value = value;
        get => numericBoxCameraLength.Value;
    }

    public double Wavelength
    {
        set => waveLengthControl.WaveLength = value;
        get => waveLengthControl.WaveLength;
    }

    public WaveSource WaveSource
    {
        set => waveLengthControl.WaveSource = value;
        get => waveLengthControl.WaveSource;
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public WaveProperty WaveProperty
    {
        get => new(waveLengthControl.WaveSource, waveLengthControl.WaveLength, Monochromaticity, Convergence, false);
        set
        {
            waveLengthControl.WaveSource = value.Source;
            waveLengthControl.XrayWaveSourceElementNumber = value.XrayElementNumber;
            waveLengthControl.XrayWaveSourceLine = value.XrayLine;
            waveLengthControl.WaveLength = value.WaveLength;

            // 261230Cl 変更前
            //if (value.Convergence != 0)
            //    Convergence = value.Convergence;
            //else
            //    Convergence = Math.PI / 180.0 * 0.05;
            //
            //if (value.Monochromaticity != 0)
            //    Monochromaticity = value.Monochromaticity;
            //else
            //    Monochromaticity = 0.0001;
            Convergence = value.Convergence != 0 ? value.Convergence : Math.PI / 180.0 * 0.05; // 261230Cl 変更
            Monochromaticity = value.Monochromaticity != 0 ? value.Monochromaticity : 0.0001; // 261230Cl 変更
        }
    }

    public double Convergence
    {
        set => numericBoxConvergentAngle.RadianValue = value;
        get => numericBoxConvergentAngle.RadianValue;
    }

    public double ConvergenceDegree
    {
        set => numericBoxConvergentAngle.Value = value;
        get => numericBoxConvergentAngle.Value;
    }

    //private double monochromaticity = 0; // 261105Cl 変更前 (欄の値そのものを使うので不要)

    /// <summary>261105Cl 追加: 単色性 (Δλ/λ)。欄 numericBoxMonochromaticity は % で表示する</summary>
    public double Monochromaticity
    {
        set
        {
            //monochromaticity = value; // 261105Cl 変更前
            try
            {
                if (numericBoxMonochromaticity.Value != value * 100.0)
                    numericBoxMonochromaticity.Value = value * 100.0;
            }
            catch { }
        }
        //get => monochromaticity; // 261105Cl 変更前
        // 261105Cl 変更 (監査 I13): 欄の値 (%) から読む。旧は setter (参照パターンの読込) でしか変わらない別の変数を返したので、
        //  欄に入れた単色性は計算 (WaveProperty → Crystallite.SetGVector / SetDiffractedPixels) に効かず、シミュレーションのタブでは常に 0 だった
        get => numericBoxMonochromaticity.Value / 100.0; // 261105Cl
    }

    #endregion WaveProperty関連

    #region 画像のプロパティ関連

    /// <summary>イメージの横幅(ピクセル単位)</summary>
    // 260521Cl: numericBoxImageWidth → sizeControl1.ImageWidth へ置換
    public int ImageWidth
    {
        get => sizeControl1.ImageWidth;
        set => sizeControl1.ImageWidth = value;
    }

    /// <summary>イメージの高さ(ピクセル単位)</summary>
    // 260521Cl: numericBoxImageHeight → sizeControl1.ImageHeight へ置換
    public int ImageHeight
    {
        get => sizeControl1.ImageHeight;
        set => sizeControl1.ImageHeight = value;
    }

    /// <summary>イメージの全ピクセル数</summary>
    public int ImageLength => ImageHeight * ImageWidth;

    /// <summary>イメージの解像度 (mm/pixel)</summary>
    public double Resolution
    {
        get => numericBoxImageResolution.Value;
        set => numericBoxImageResolution.Value = value;
    }

    /// <summary>イメージの傾きPhi</summary>
    public double Phi
    {
        set => numericBoxPhi.RadianValue = value;
        get => numericBoxPhi.RadianValue;
    }

    /// <summary>イメージの傾きTau</summary>
    public double Tau
    {
        set => numericBoxTau.RadianValue = value;
        get => numericBoxTau.RadianValue;
    }

    /// <summary>イメージの傾き</summary>
    public Matrix3D Rotation => Matrix3D.Rot(new Vector3D(Math.Cos(Phi), Math.Sin(Phi), 0), Tau);

    //private delegate void callBack(); // 261111Cl 削除: 下の Invoke はラムダ (Action) に

    private PointD center;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public PointD Center
    {
        set
        {
            if (this.InvokeRequired)//別スレッドから呼び出されたとき
            {
                //this.Invoke(new callBack(delegate { Center = value; })); // 261111Cl 変更前
                this.Invoke(() => Center = value); // 261111Cl 変更
                return;
            }

            center = value;

            numericBoxCenterX.Value = center.X;
            numericBoxCenterY.Value = center.Y;
            DetectorProperty.Center = value;
        }
        get => new(numericBoxCenterX.Value, numericBoxCenterY.Value);
    }

    private AreaDetector detectorProperty = null;

    /// <summary>画像プロパティ</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public AreaDetector DetectorProperty
    {
        set => detectorProperty = value;
        get
        {
            if (detectorProperty == null)
                detectorProperty = new AreaDetector(ImageWidth, ImageHeight, Resolution, Center, WaveProperty, Cameralength);
            else
            {
                detectorProperty.Center = Center;
                detectorProperty.ImageHeight = ImageHeight;
                detectorProperty.ImageWidth = ImageWidth;
                detectorProperty.Resolution = Resolution;
                detectorProperty.CameraLength = Cameralength;
                detectorProperty.WaveProperty = WaveProperty;
            }
            return detectorProperty;
        }
    }

    #endregion 画像のプロパティ関連

    private bool isReferrenceImage = false;

    public bool IsReferrenceImage
    {
        set
        {
            isReferrenceImage = value;
            checkBoxInitialBackground.Enabled = value;
            buttonSaveBackGround.Enabled = value;
            if (value)
            {
                trackBarBgA.Value = Math.Min((int)(Math.Log(graphControlFrequency.Profile.Pt[^1].X, 7) * 100), trackBarBgA.Maximum);
                trackBarBgA.Value = 1;
                trackBarBgH.Maximum = ImageHeight / 3;
                trackBarBgH.Minimum = 1;
                trackBarBgH.Value = (int)(ImageHeight * 0.1);
                trackBarBgR.Maximum = ImageHeight * 2;
                trackBarBgR.Minimum = 0;
                trackBarBgR.Value = 0;
            }
        }
        get => isReferrenceImage;
    }

    public bool SimulationCheck
    {
        set => panelSimulationCheck.Enabled = value;
        get => panelSimulationCheck.Enabled;
    }

    /// <summary>フィルムにじみ量</summary>
    public double FilmBlur
    {
        set
        {
            if (this.InvokeRequired)//別スレッドから呼び出されたとき
            {
                //this.Invoke(new callBack(delegate { FilmBlur = value; })); // 261111Cl 変更前
                this.Invoke(() => FilmBlur = value); // 261111Cl 変更
                return;
            }
            numericBoxFilmBlur.Value = value;
        }
        get => numericBoxFilmBlur.Value;
    }

    #region ピクセル配列群

    /// <summary>フィルターされたピクセル配列</summary>
    public bool[] Filter;

    /// <summary>リファレンス画像のピクセル配列</summary>
    public double[] SrcPixels;

    /// <summary>trueがバックグランドのみからなる領域</summary>
    public bool[] BackgroundArea;

    /// <summary>バックグラウンドのピクセル配列</summary>
    public double[] BackgroundPixels;

    /// <summary>回折リングのピクセル配列</summary>
    public double[] DiffractionPixels;

    public double[] DiffractionPixelsTemp;

    /// <summary>バックグランド + 回折リング × スケール因子 のピクセル配列</summary>
    public double[] SimulatedPixels;

    /// <summary>最終的に描画するピクセル配列</summary>
    public double[] DestPixels;

    #endregion ピクセル配列群

    public double[] Weight;

    public double ScaleFactor;
    #endregion プロパティ, フィールド

    public void SetImage(double[] srcPixels, int width, PointD center, double resolution, (byte R, byte G, byte B)[] scale)
    {
        if (srcPixels != null)
            scalablePictureBox.PseudoBitmap = new PseudoBitmap(srcPixels, width, scale, true);

        Center = center;
        SrcPixels = srcPixels;
        Filter = new bool[srcPixels.Length];
        DiffractionPixels = new double[srcPixels.Length];
        BackgroundPixels = new double[srcPixels.Length];
        DestPixels = new double[srcPixels.Length];
        Weight = new double[srcPixels.Length];
        ImageWidth = width;
        ImageHeight = srcPixels.Length / width;
        Resolution = resolution;
        for (int j = 0; j < Weight.Length; j++)
            Weight[j] = SrcPixels[j] > 0.1 ? 1 / SrcPixels[j] : 10;

        numericBoxImageResolution.Value = resolution;
        numericBoxCenterX.Value = center.X;
        numericBoxCenterY.Value = center.Y;

        Profile p = setFrequencyProfile(srcPixels);

        numericBoxMaxInt.Maximum = Math.Max(p.Pt[^1].X, 2);                                                                                           // 260522Cl 変更: NumericBox 化に伴い (decimal) → double
        numericBoxMinInt.Maximum = Math.Max(p.Pt[^1].X - 1, 1);
        numericBoxMaxInt.Minimum = 1;
        numericBoxMinInt.Minimum = 0;
        scalablePictureBox.PseudoBitmap.MaxValue = (uint)((double)numericBoxMaxInt.Maximum);
        scalablePictureBox.PseudoBitmap.MinValue = (uint)((double)numericBoxMinInt.Minimum);

        graphControlFrequency.Profile = p;
        PointD[] pt = new PointD[] { new PointD((double)numericBoxMinInt.Minimum, double.NaN), new PointD((double)numericBoxMaxInt.Maximum, double.NaN) };
        graphControlFrequency.VerticalLines = pt;

        graphControlFrequency.Draw();

        scalablePictureBox_MouseUp2(new object(), new MouseEventArgs(new MouseButtons(), 0, 0, 0, 0), new PointD());
    }

    public void SetScale((byte R, byte G, byte B)[] scale, bool isNegative, bool isGray)
    {
        if (scalablePictureBox.PseudoBitmap != null)
        {
            scalablePictureBox.PseudoBitmap.ColorScale = scale;
            scalablePictureBox.PseudoBitmap.IsNegative = isNegative;
            scalablePictureBox.PseudoBitmap.GrayScale = isGray;
            scalablePictureBox.drawPictureBox();
        }
    }

    #region 頻度ダイアグラムおよび輝度調整

    private void graphControlFrequency_LinePositionChanged()
    {
        if (graphControlFrequency.VerticalLines.Length == 2)
        {
            if (graphControlFrequency.VerticalLines[1].X == graphControlFrequency.VerticalLines[0].X) return;

            double max = (int)Math.Max(graphControlFrequency.VerticalLines[0].X, graphControlFrequency.VerticalLines[1].X);    // 260522Cl 変更: decimal → double (NumericBox.Value/Maximum は double)
            if (numericBoxMaxInt.Maximum < max)
                numericBoxMaxInt.Value = numericBoxMaxInt.Maximum;
            else if (numericBoxMinInt.Minimum > max)
                numericBoxMaxInt.Value = numericBoxMaxInt.Minimum;
            else
                numericBoxMaxInt.Value = max;

            double min = (int)Math.Min(graphControlFrequency.VerticalLines[0].X, graphControlFrequency.VerticalLines[1].X);    // 260522Cl 変更: decimal → double
            if (numericBoxMinInt.Maximum < min)
                numericBoxMinInt.Value = numericBoxMinInt.Maximum;
            else if (numericBoxMinInt.Minimum > min)
                numericBoxMinInt.Value = numericBoxMinInt.Minimum;
            else
                numericBoxMinInt.Value = min;
        }
    }

    private readonly Lock lockObj = new();

    private Profile setFrequencyProfile(double[] pixels)
    {
        if (pixels == null || pixels.Length == 0) return null;
        #region 261111Cl 変更前
        //var frequency = new SortedList<uint, int>();//260718Cl: 旧 BeginInvoke 実装の残骸コメントと new 直後の Clear() を掃除
        //int thread = 16;
        //SortedList<uint, int> calcFreqDelegate(int start, int end)
        //{
        //    var freq = new SortedList<uint, int>();
        //    for (int j = start; j < end; j++)
        //    {
        //        if (!Filter[j])
        //        {
        //            uint value;
        //            value = (uint)(Math.Pow(1.003, Math.Round(Math.Log(pixels[j], 1.003))));
        //
        //            //260317Cl 変更: ContainsKey+indexer → TryGetValue
        //            if (freq.TryGetValue(value, out var fv))
        //                freq[value] = fv + 1;
        //            else
        //                freq.Add(value, 1);
        //        }
        //    }
        //    return freq;
        //};
        //Parallel.For(0, thread, i =>
        //{
        //    var temp = calcFreqDelegate(pixels.Length / thread * i, Math.Min(pixels.Length / thread * (i + 1), pixels.Length));
        //    lock (lockObj)
        //    {
        //        foreach (uint j in temp.Keys)
        //            if (frequency.TryGetValue(j, out int value))
        //                frequency[j] += temp[j];
        //            else
        //                frequency.Add(j, temp[j]);//260717Cl 修正: 初出キーの度数が out 既定値 0 で登録されていた
        //    }
        //});
        #endregion
        // 261111Cl 変更: 画素ごとの Pow と SortedList (二分探索) をやめ、ビン番号 r = Round(log_1.003 pixel) の度数を int 配列に数えて、
        //  キー (uint)1.003^r は最後に r ごとに 1 回だけ旧と同じ式で求める。分割 (16 等分・端数の画素は数えない) と Log・Round の式は旧と同じ。
        //  r < 0 (−∞ を含む) のキーは 1.003^r < 1 なので 0、r > rMax (+∞ を含む) は uint.MaxValue に飽和、NaN は (uint)NaN (= 0) で、どれも旧と同じ値
        int thread = 16;
        const int rMax = 8000; // 1.003^8000 ≈ 2.5e10 > uint.MaxValue
        // total[0]: r < 0、total[1 + r]: 0 ≤ r ≤ rMax、total[rMax + 2]: r > rMax、total[rMax + 3]: NaN
        var total = new int[rMax + 4];
        int chunk = pixels.Length / thread;
        Parallel.For(0, thread, () => new int[rMax + 4], (i, _, counts) =>
        {
            for (int j = chunk * i; j < chunk * (i + 1); j++)
                if (!Filter[j])
                {
                    var r = Math.Round(Math.Log(pixels[j], 1.003));
                    if (r >= 0) counts[r <= rMax ? 1 + (int)r : rMax + 2]++;
                    else if (r < 0) counts[0]++;
                    else counts[rMax + 3]++; // NaN
                }
            return counts;
        }, counts => { lock (lockObj) for (int k = 0; k < total.Length; k++) total[k] += counts[k]; });
        var frequency = new SortedList<uint, int>();
        for (int k = 0; k < total.Length; k++)
            if (total[k] > 0)
            {
                double r = k == 0 ? -1 : k <= rMax + 1 ? k - 1 : k == rMax + 2 ? double.PositiveInfinity : double.NaN;
                var key = (uint)Math.Pow(1.003, r);
                frequency[key] = frequency.GetValueOrDefault(key) + total[k];
            }
        Profile p = new Profile();
        //for (int i = 0; i < frequency.Count; i++) // 261230Cl 変更前 (2 行)
        //    p.Pt.Add(new PointD(frequency.Keys[i], frequency[frequency.Keys[i]]));
        foreach (var (value, count) in frequency) // 261230Cl 変更
            p.Pt.Add(new PointD(value, count));
        return p;
    }

    private void numericBoxMinInt_ValueChanged(object sender, EventArgs e)
    {
        if (scalablePictureBox.PseudoBitmap != null)
        {
            scalablePictureBox.PseudoBitmap.MinValue = (uint)((double)numericBoxMinInt.Value);
            if (scalablePictureBox.PseudoBitmap.MaxValue <= scalablePictureBox.PseudoBitmap.MinValue)
                numericBoxMaxInt.Value = numericBoxMinInt.Value + 1;
            if (graphControlFrequency.VerticalLines != null && graphControlFrequency.VerticalLines.Length == 2)
            {
                graphControlFrequency.VerticalLines[graphControlFrequency.VerticalLines[0].X < graphControlFrequency.VerticalLines[1].X ? 0 : 1].X = (double)numericBoxMinInt.Value;
                graphControlFrequency.Draw();
            }
            scalablePictureBox.drawPictureBox();
        }
    }

    private void numericBoxMaxInt_ValueChanged(object sender, EventArgs e)
    {
        if (scalablePictureBox.PseudoBitmap != null)
        {
            scalablePictureBox.PseudoBitmap.MaxValue = (uint)((double)numericBoxMaxInt.Value);
            if (scalablePictureBox.PseudoBitmap.MaxValue <= scalablePictureBox.PseudoBitmap.MinValue)
                if (numericBoxMinInt.Minimum <= numericBoxMaxInt.Value - 1)
                    numericBoxMinInt.Value = numericBoxMaxInt.Value - 1;
            if (graphControlFrequency.VerticalLines != null && graphControlFrequency.VerticalLines.Length == 2)
            {
                graphControlFrequency.VerticalLines[graphControlFrequency.VerticalLines[0].X < graphControlFrequency.VerticalLines[1].X ? 1 : 0].X = (double)numericBoxMaxInt.Value;
                graphControlFrequency.Draw();
            }
            scalablePictureBox.drawPictureBox();
        }
    }

    #endregion 頻度ダイアグラムおよび輝度調整

    #region Mask関連

    private void checkBoxRectangleMask_CheckedChanged(object sender, EventArgs e)
    {
        groupBoxRectangle.Enabled = checkBoxMaskRectangle.Checked;
        if (checkBoxMaskRectangle.Checked)
        {
            checkBoxMaskDonut.Checked = checkBoxMaskManual.Checked = checkBoxMaskDiffractionPeaks.Checked = false;
            setRectangleMask();
        }
        else
            scalablePictureBox.PseudoBitmap.Filter3 = new List<bool>(new bool[SrcPixels.Length]);
        scalablePictureBox.drawPictureBox();
    }

    private void checkBoxCircleMask_CheckedChanged(object sender, EventArgs e)
    {
        groupBoxCircleMask.Enabled = checkBoxMaskDonut.Checked;
        if (checkBoxMaskDonut.Checked)
        {
            checkBoxMaskRectangle.Checked = checkBoxMaskManual.Checked = checkBoxMaskDiffractionPeaks.Checked = false;
            setCircleMask();
        }
        else
            scalablePictureBox.PseudoBitmap.Filter3 = new List<bool>(new bool[SrcPixels.Length]);
        scalablePictureBox.drawPictureBox();
    }

    private void checkBoxManualMask_CheckedChanged(object sender, EventArgs e)
    {
        scalablePictureBox.ManualSpotMode = groupBoxManualSpot.Enabled = checkBoxMaskManual.Checked;

        if (checkBoxMaskManual.Checked)
            checkBoxMaskRectangle.Checked = checkBoxMaskDonut.Checked = checkBoxMaskDiffractionPeaks.Checked = false;
        else
            scalablePictureBox.PseudoBitmap.Filter3 = new List<bool>(new bool[ImageHeight * ImageWidth]);
        scalablePictureBox.drawPictureBox();
    }

    private void checkBoxDiffractionPeaks_CheckedChanged(object sender, EventArgs e)
    {
        groupBoxPeakIndices.Enabled = checkBoxMaskDiffractionPeaks.Checked;
        if (checkBoxMaskDiffractionPeaks.Checked)
            checkBoxMaskRectangle.Checked = checkBoxMaskDonut.Checked = checkBoxMaskManual.Checked = false;
        else
            scalablePictureBox.PseudoBitmap.Filter3 = new List<bool>(new bool[ImageHeight * ImageWidth]);
        scalablePictureBox.drawPictureBox();
    }

    private void comboBoxRectangleDirection_SelectedIndexChanged(object sender, EventArgs e)
    {
        // 261230Cl 変更前
        //switch ((string)comboBoxRectangleDirection.SelectedItem)
        //{
        //    case "Top":
        //        numericBoxRectangleAngle.Enabled = false;
        //        numericBoxRectangleBand.Enabled = true;
        //        checkBoxRectangleIsBothSide.Enabled = false;
        //        checkBoxRectangleIsBothSide.Checked = false;
        //        numericBoxRectangleAngle.Value = 270;
        //        break;
        //
        //    case "Bottom":
        //        numericBoxRectangleAngle.Enabled = false;
        //        numericBoxRectangleBand.Enabled = true;
        //        checkBoxRectangleIsBothSide.Enabled = false;
        //        checkBoxRectangleIsBothSide.Checked = false;
        //        numericBoxRectangleAngle.Value = 90;
        //        break;
        //
        //    case "Right":
        //        numericBoxRectangleAngle.Enabled = false;
        //        numericBoxRectangleBand.Enabled = true;
        //        checkBoxRectangleIsBothSide.Enabled = false;
        //        checkBoxRectangleIsBothSide.Checked = false;
        //        numericBoxRectangleAngle.Value = 0;
        //        break;
        //
        //    case "Left":
        //        numericBoxRectangleAngle.Enabled = false;
        //        numericBoxRectangleBand.Enabled = true;
        //        checkBoxRectangleIsBothSide.Enabled = false;
        //        checkBoxRectangleIsBothSide.Checked = false;
        //        numericBoxRectangleAngle.Value = 180;
        //        break;
        //
        //    case "Vertical":
        //        numericBoxRectangleAngle.Enabled = false;
        //        numericBoxRectangleBand.Enabled = true;
        //        checkBoxRectangleIsBothSide.Enabled = false;
        //        checkBoxRectangleIsBothSide.Checked = true;
        //        numericBoxRectangleAngle.Value = 90;
        //        break;
        //
        //    case "Horizontal":
        //        numericBoxRectangleAngle.Enabled = false;
        //        numericBoxRectangleBand.Enabled = true;
        //        checkBoxRectangleIsBothSide.Enabled = false;
        //        checkBoxRectangleIsBothSide.Checked = true;
        //        numericBoxRectangleAngle.Value = 0;
        //        break;
        //
        //    case "Free":
        //        numericBoxRectangleAngle.Enabled = true;
        //        numericBoxRectangleBand.Enabled = true;
        //        checkBoxRectangleIsBothSide.Enabled = true;
        //        numericBoxRectangleAngle.Value = 0;
        //        break;
        //}
        // 261230Cl 変更: 向きごとの (角度, 両側か) の表に。"Free" だけは角度と両側を利用者が選べる (両側のチェックは今のまま = null)
        (double Angle, bool? BothSide)? preset = (string)comboBoxRectangleDirection.SelectedItem switch
        {
            "Top" => (270, false),
            "Bottom" => (90, false),
            "Right" => (0, false),
            "Left" => (180, false),
            "Vertical" => (90, true),
            "Horizontal" => (0, true),
            "Free" => (0, null),
            _ => null
        };
        if (preset is (var angle, var bothSide))
        {
            numericBoxRectangleAngle.Enabled = bothSide == null;
            numericBoxRectangleBand.Enabled = true;
            checkBoxRectangleIsBothSide.Enabled = bothSide == null;
            if (bothSide is { } isBothSide)
                checkBoxRectangleIsBothSide.Checked = isBothSide;
            numericBoxRectangleAngle.Value = angle;
        }
        setRectangleMask();
    }

    private void checkBoxRectangleIsBothSide_CheckedChanged(object sender, EventArgs e) => setRectangleMask();

    private void numericBoxRectangleBand_ValueChanged(object sender, EventArgs e) => setRectangleMask();

    private void numericBoxRectangleAngle_ValueChanged(object sender, EventArgs e) => setRectangleMask();

    #region 矩形マスク

    private void setRectangleMask()
    {
        double CenterX = Center.X;
        double CenterY = Center.Y;
        double angle = (double)numericBoxRectangleAngle.Value / 180.0 * Math.PI;
        double bandWidth = (double)numericBoxRectangleBand.Value;
        bool isBothSide = checkBoxRectangleIsBothSide.Checked;
        int Width = ImageWidth;
        int Height = ImageHeight;

        scalablePictureBox.PseudoBitmap.Filter3 = new List<bool>(new bool[SrcPixels.Length]);

        bool IsXY = false;
        var (sin, cos) = Math.SinCos(angle);
        double tan = Math.Tan(angle);
        double wx = Math.Abs(bandWidth / sin);
        double wy = Math.Abs(bandWidth / cos);
        double cx, cy;
        if (Math.Abs(tan) > 1)
            IsXY = true;//縦方向に近い場合はTrue
        int jWidth;
        int startI, endI, midI;
        int startJ, endJ, midJ;
        if (IsXY)
        {
            double MinusCenterYPerTanPlusCenterX = -CenterY / tan + CenterX;

            if (isBothSide)
            {//IsXYがTrueで全直線モード
                for (int j = 0; j < Height; j++)
                {
                    cx = j / tan + MinusCenterYPerTanPlusCenterX;
                    startI = (int)(cx - wx + 0.5);
                    if (startI < 0) startI = 0;
                    endI = (int)(cx + wx + 1.5);
                    if (endI > Width) endI = Width;
                    jWidth = j * Width;
                    for (int i = startI; i < endI; i++)//バンドの内側のとき
                        scalablePictureBox.PseudoBitmap.Filter3[i + jWidth] = true;
                }
            }
            else
            {//IsXYがTrueで半直線モード
                double CenterXPerTanPlusCenterY = CenterX / tan + CenterY;
                if (sin > 0)//下に伸びた半直線のときは
                {
                    startJ = (int)(CenterY - bandWidth * Math.Abs(cos) + 0.5);//スタート地点
                    midJ = (int)(CenterY + bandWidth * Math.Abs(cos) + 0.5);//中間地点
                    for (int j = startJ; j < Height; j++)
                    {
                        cx = j / tan + MinusCenterYPerTanPlusCenterX;
                        startI = (int)(cx - wx + 0.5);
                        if (startI < 0) startI = 0;
                        endI = (int)(cx + wx + 1.5);
                        if (endI > Width) endI = Width;
                        jWidth = j * Width;
                        if (j > midJ)
                            for (int i = startI; i < endI; i++)//バンドの内側のとき
                                scalablePictureBox.PseudoBitmap.Filter3[i + jWidth] = true;
                        else
                            for (int i = startI; i < endI; i++)//バンドの内側のとき
                                if (j + i / tan > CenterXPerTanPlusCenterY)
                                    scalablePictureBox.PseudoBitmap.Filter3[i + jWidth] = true;
                    }
                }
                else//上に伸びた半直線のときは
                {
                    midJ = (int)(CenterY - bandWidth * Math.Abs(cos) + 0.5);
                    endJ = (int)(CenterY + bandWidth * Math.Abs(cos) + 0.5);
                    for (int j = 0; j < endJ; j++)
                    {
                        cx = j / tan + MinusCenterYPerTanPlusCenterX;
                        startI = (int)(cx - wx + 0.5);
                        if (startI < 0) startI = 0;
                        endI = (int)(cx + wx + 1.5);
                        if (endI > Width) endI = Width;
                        jWidth = j * Width;
                        if (j < midJ)
                            for (int i = startI; i < endI; i++)//バンドの内側のとき
                                scalablePictureBox.PseudoBitmap.Filter3[i + jWidth] = true;
                        else
                            for (int i = startI; i < endI; i++)//バンドの内側のとき
                                if (j + i / tan < CenterXPerTanPlusCenterY)
                                    scalablePictureBox.PseudoBitmap.Filter3[i + jWidth] = true;
                    }
                }
            }
        }
        else//IsXYがFalse
        {
            double CenterYMinusTanCenterX = CenterY - tan * CenterX;
            if (isBothSide)
            {
                for (int i = 0; i < Width; i++)
                {
                    cy = tan * i + CenterYMinusTanCenterX;
                    startJ = (int)(cy - wy + 0.5);
                    if (startJ < 0) startJ = 0;
                    endJ = (int)(cy + wy + 1.5);
                    if (endJ > Height) endJ = Height;
                    for (int j = startJ; j < endJ; j++)//バンドの内側のとき
                        scalablePictureBox.PseudoBitmap.Filter3[i + j * Width] = true;
                }
            }
            else
            {//半直線モードのとき
                double CenterYTanPlusCenterX = CenterY * tan + CenterX;

                if (cos > 0)//右に伸びた半直線のときは
                {
                    startI = (int)(CenterX - bandWidth * Math.Abs(sin) + 0.5);
                    midI = (int)(CenterX + bandWidth * Math.Abs(sin) + 0.5);
                    for (int i = startI; i < Width; i++)
                    {
                        cy = tan * i + CenterYMinusTanCenterX;
                        startJ = (int)(cy - wy + 0.5);
                        if (startJ < 0) startJ = 0;
                        endJ = (int)(cy + wy + 1.5);
                        if (endJ > Height) endJ = Height;
                        if (i > midI)
                            for (int j = startJ; j < endJ; j++)//バンドの内側のとき
                                scalablePictureBox.PseudoBitmap.Filter3[i + j * Width] = true;
                        else
                            for (int j = startJ; j < endJ; j++)
                                if (i + j * tan > CenterYTanPlusCenterX)
                                    scalablePictureBox.PseudoBitmap.Filter3[i + j * Width] = true;
                    }
                }
                else//左に伸びた半直線のときは
                {
                    midI = (int)(CenterX - bandWidth * Math.Abs(sin) + 0.5);
                    endI = (int)(CenterX + bandWidth * Math.Abs(sin) + 0.5);
                    for (int i = 0; i < endI; i++)
                    {
                        cy = tan * i + CenterYMinusTanCenterX;
                        startJ = (int)(cy - wy + 0.5);
                        if (startJ < 0) startJ = 0;
                        endJ = (int)(cy + wy + 1.5);
                        if (endJ > Height) endJ = Height;

                        if (i < midI)
                            for (int j = startJ; j < endJ; j++)//バンドの内側のとき
                                scalablePictureBox.PseudoBitmap.Filter3[i + j * Width] = true;
                        else
                            for (int j = startJ; j < endJ; j++)
                                if (i + j * tan < CenterYTanPlusCenterX)
                                    scalablePictureBox.PseudoBitmap.Filter3[i + j * Width] = true;
                    }
                }
            }
        }
        scalablePictureBox.drawPictureBox();
    }

    #endregion 矩形マスク

    private void numericBoxCircleStart_ValueChanged(object sender, EventArgs e) => setCircleMask();

    private void setCircleMask()
    {
        scalablePictureBox.PseudoBitmap.Filter3 = new List<bool>(new bool[SrcPixels.Length]);//260718Cl: 同一初期化が 2 回あったため 1 回に

        double CenterX = Center.X;
        double CenterY = Center.Y;
        double start = (double)numericBoxCircleStart.Value;
        double end = (double)numericBoxCircleEnd.Value;

        for (int h = 0; h < ImageHeight; h++)
            for (int w = 0; w < ImageWidth; w++)
            {
                double distance = (w - CenterX) * (w - CenterX) + (h - CenterY) * (h - CenterY);

                scalablePictureBox.PseudoBitmap.Filter3[h * ImageWidth + w] = start * start < distance && distance < end * end;
            }
        scalablePictureBox.drawPictureBox();
    }

    private void buttonMask_Click(object sender, EventArgs e)
    {
        for (int i = 0; i < scalablePictureBox.PseudoBitmap.Filter3.Count; i++)
            if (scalablePictureBox.PseudoBitmap.Filter3[i])
            {
                scalablePictureBox.PseudoBitmap.Filter1[i] = Filter[i] = true;
                scalablePictureBox.PseudoBitmap.Filter3[i] = false;
            }
        graphControlFrequency.ReplaceProfile(0, setFrequencyProfile(SrcPixels));
        scalablePictureBox.drawPictureBox();
    }

    private void buttonUnmask_Click(object sender, EventArgs e)
    {
        for (int i = 0; i < scalablePictureBox.PseudoBitmap.Filter3.Count; i++)
            if (scalablePictureBox.PseudoBitmap.Filter3[i])
            {
                scalablePictureBox.PseudoBitmap.Filter1[i] = Filter[i] = false;
                scalablePictureBox.PseudoBitmap.Filter3[i] = false;
            }
        graphControlFrequency.ReplaceProfile(0, setFrequencyProfile(SrcPixels));
        scalablePictureBox.drawPictureBox();
    }

    private void buttonClearMask_Click(object sender, EventArgs e)
    {
        for (int i = 0; i < scalablePictureBox.PseudoBitmap.Filter3.Count; i++)
            scalablePictureBox.PseudoBitmap.Filter1[i] = Filter[i] = false;
        scalablePictureBox.drawPictureBox();
    }

    private void buttonMaskAll_Click(object sender, EventArgs e)
    {
        for (int i = 0; i < scalablePictureBox.PseudoBitmap.Filter3.Count; i++)
            scalablePictureBox.PseudoBitmap.Filter1[i] = Filter[i] = true;
        scalablePictureBox.drawPictureBox();
    }

    private void checkBoxShowMaskedArea_CheckedChanged(object sender, EventArgs e)
    {
        scalablePictureBox.PseudoBitmap.Filter1Visible = checkBoxShowMaskedArea.Checked;
        scalablePictureBox.drawPictureBox();
    }

    private PointD startMaskPoint = new PointD(double.NaN, double.NaN);

    private bool scalablePictureBox_MouseDown2(object sender, MouseEventArgs e, PointD pt)
    {
        if (checkBoxMaskManual.Checked)
        {
            if (radioButtonManualSpot.Checked && (e.Button == MouseButtons.Left || e.Button == MouseButtons.Right))
            {
                int spotSize = Convert.ToInt16(comboBoxSpotSize.Text);
                for (int j = Math.Max((int)Math.Round(pt.Y - spotSize), 0); j <= Math.Min((int)Math.Round(pt.Y + spotSize), ImageHeight - 1); j++)
                    for (int i = Math.Max((int)Math.Round(pt.X - spotSize), 0); i <= Math.Min((int)Math.Round(pt.X + spotSize), ImageWidth - 1); i++)
                        if ((i - pt.X) * (i - pt.X) + (j - pt.Y) * (j - pt.Y) <= spotSize * spotSize)
                            scalablePictureBox.PseudoBitmap.Filter3[j * ImageWidth + i] = e.Button == MouseButtons.Left;
                scalablePictureBox.drawPictureBox();
            }
            else
                startMaskPoint = new PointD(pt);
        }
        return false;
    }

    private bool scalablePictureBox_MouseMove2(object sender, MouseEventArgs e, PointD pt)
    {
        if (checkBoxMaskManual.Checked)
        {
            if (radioButtonManualSpot.Checked)
            {
                var spotSize = Convert.ToInt16(comboBoxSpotSize.Text);
                for (int j = Math.Max((int)Math.Round(pt.Y - spotSize), 0); j <= Math.Min((int)Math.Round(pt.Y + spotSize), ImageHeight - 1); j++)
                    for (int i = Math.Max((int)Math.Round(pt.X - spotSize), 0); i <= Math.Min((int)Math.Round(pt.X + spotSize), ImageWidth - 1); i++)
                        if ((i - pt.X) * (i - pt.X) + (j - pt.Y) * (j - pt.Y) <= spotSize * spotSize)
                            if (e.Button == System.Windows.Forms.MouseButtons.None)
                                scalablePictureBox.PseudoBitmap.FilterTemporary[j * ImageWidth + i] = true;
                            else
                                scalablePictureBox.PseudoBitmap.Filter3[j * ImageWidth + i] = e.Button == MouseButtons.Left;
            }
            else if (radioButtonManualCircle.Checked && !double.IsNaN(startMaskPoint.X))
            {
                var r = (startMaskPoint - pt).Length;
                var top = Math.Max((int)(startMaskPoint.Y - r - 0.5), 0);
                var bottom = Math.Min((int)(startMaskPoint.Y + r + 0.5), ImageHeight - 1);
                var left = Math.Max((int)(startMaskPoint.X - r - 0.5), 0);
                var right = Math.Min((int)(startMaskPoint.X + r + 0.5), ImageWidth - 1);

                for (int j = top; j <= bottom; j++)
                    for (int i = left; i <= right; i++)
                        if ((new PointD(i, j) - startMaskPoint).Length < r)
                            scalablePictureBox.PseudoBitmap.FilterTemporary[j * ImageWidth + i] = true;
            }
            else if (radioButtonManualRectangle.Checked && !double.IsNaN(startMaskPoint.X))
            {
                var startPoint = new Point((int)Math.Round(startMaskPoint.X), (int)Math.Round(startMaskPoint.Y));
                var currentPoint = new Point((int)Math.Round(pt.X), (int)Math.Round(pt.Y));
                var top = Math.Min(startPoint.Y, currentPoint.Y);
                var bottom = Math.Max(startPoint.Y, currentPoint.Y);
                var left = Math.Min(startPoint.X, currentPoint.X);
                var right = Math.Max(startPoint.X, currentPoint.X);

                for (int j = Math.Max(top, 0); j <= Math.Min(bottom, ImageHeight - 1); j++)
                    for (int i = Math.Max(left, 0); i <= Math.Min(right, ImageWidth - 1); i++)
                        scalablePictureBox.PseudoBitmap.FilterTemporary[j * ImageWidth + i] = true;
            }
            else if (radioButtonManualDonut.Checked && !double.IsNaN(startMaskPoint.X))
            {
                var minR = Math.Min((center - pt).Length, (startMaskPoint - center).Length);
                var maxR = Math.Max((center - pt).Length, (startMaskPoint - center).Length);
                var top = (int)Math.Max(center.Y - maxR - 0.5, 0);
                var bottom = (int)Math.Min(center.Y + maxR + 0.5, ImageHeight - 1);
                var left = (int)Math.Max(center.X - maxR - 0.5, 0);
                var right = (int)Math.Min(center.X + maxR + 0.5, ImageWidth - 1);

                for (int j = top; j <= bottom; j++)
                    for (int i = left; i <= right; i++)
                    {
                        double r2 = (new PointD(i, j) - center).Length2;
                        if (r2 < maxR * maxR && r2 > minR * minR)
                            scalablePictureBox.PseudoBitmap.FilterTemporary[j * ImageWidth + i] = true;
                    }
            }
            scalablePictureBox.drawPictureBox();
        }
        return false;
    }

    private bool scalablePictureBox_MouseUp2(object sender, MouseEventArgs e, PointD pt)
    {
        if (checkBoxMaskManual.Checked)
        {
            if (radioButtonManualCircle.Checked && !double.IsNaN(startMaskPoint.X))
            {
                var r = (startMaskPoint - pt).Length;
                var top = Math.Max((int)(startMaskPoint.Y - r - 0.5), 0);
                var bottom = Math.Min((int)(startMaskPoint.Y + r + 0.5), ImageHeight - 1);
                var left = Math.Max((int)(startMaskPoint.X - r - 0.5), 0);
                var right = Math.Min((int)(startMaskPoint.X + r + 0.5), ImageWidth - 1);

                for (int j = top; j <= bottom; j++)
                    for (int i = left; i <= right; i++)
                        if ((new PointD(i, j) - startMaskPoint).Length < r)
                            scalablePictureBox.PseudoBitmap.Filter3[j * ImageWidth + i] = e.Button == System.Windows.Forms.MouseButtons.Left;
                scalablePictureBox.drawPictureBox();
            }
            //else if (radioButtonManualRectangle.Checked && startMaskPoint.X != int.MinValue) // 261105Cl 変更前
            else if (radioButtonManualRectangle.Checked && !double.IsNaN(startMaskPoint.X)) // 261105Cl 変更 (監査 I22): 未開始は NaN (int.MinValue ではない。MouseMove・円・ドーナツと同じ判定)
            {
                var startPoint = new Point((int)Math.Round(startMaskPoint.X), (int)Math.Round(startMaskPoint.Y));
                var currentPoint = new Point((int)Math.Round(pt.X), (int)Math.Round(pt.Y));
                int top = Math.Min(startPoint.Y, currentPoint.Y);
                int bottom = Math.Max(startPoint.Y, currentPoint.Y);
                int left = Math.Min(startPoint.X, currentPoint.X);
                int right = Math.Max(startPoint.X, currentPoint.X);

                for (int j = Math.Max(top, 0); j <= Math.Min(bottom, ImageHeight - 1); j++)
                    for (int i = Math.Max(left, 0); i <= Math.Min(right, ImageWidth - 1); i++)
                        scalablePictureBox.PseudoBitmap.Filter3[j * ImageWidth + i] = e.Button == System.Windows.Forms.MouseButtons.Left;
            }
            else if (radioButtonManualDonut.Checked && !double.IsNaN(startMaskPoint.X))
            {
                double minR = Math.Min((center - pt).Length, (startMaskPoint - center).Length);
                double maxR = Math.Max((center - pt).Length, (startMaskPoint - center).Length);
                int top = (int)Math.Max(center.Y - maxR - 0.5, 0);
                int bottom = (int)Math.Min(center.Y + maxR + 0.5, ImageHeight - 1);
                int left = (int)Math.Max(center.X - maxR - 0.5, 0);
                int right = (int)Math.Min(center.X + maxR + 0.5, ImageWidth - 1);

                for (int j = top; j <= bottom; j++)
                    for (int i = left; i <= right; i++)
                    {
                        //var r2 = (new PointD(j, i) - center).Length2; // 261105Cl 変更前
                        var r2 = (new PointD(i, j) - center).Length2; // 261105Cl 変更 (監査 I22): i が x、j が y (MouseMove の表示と同じ)。旧は x と y が逆で、中心が画像の中央でないと表示と違う所がマスクされた
                        if (r2 < maxR * maxR && r2 > minR * minR)
                            scalablePictureBox.PseudoBitmap.Filter3[j * ImageWidth + i] = e.Button == System.Windows.Forms.MouseButtons.Left;
                    }
            }

            scalablePictureBox.drawPictureBox();
            startMaskPoint = new PointD(double.NaN, double.NaN);
        }
        else
        {
            skipEvent = true;
            numericBoxMonitorResolution.Value = scalablePictureBox.Zoom * numericBoxImageResolution.Value;
            skipEvent = false;
        }

        return false;
    }

    private void buttonUnmaskSelectedPeaks_Click(object sender, EventArgs e)
    {
    }

    #endregion Mask関連

    /// <summary>261111Cl 追加: 今の DiffractionPixels・ScaleFactor・BackgroundPixels から「バックグラウンド + 回折リング × スケール因子」を新しい配列に作る
    /// (マスクした画素は 0)。LPO のワーカーが、表示用の写しを自分のスレッドで作るのにも使う</summary>
    public double[] GetSimulatedPixels()
    {
        var pixels = new double[DiffractionPixels.Length];
        for (int i = 0; i < DiffractionPixels.Length; i++)
            if (!Filter[i])
                pixels[i] = ScaleFactor * DiffractionPixels[i] + BackgroundPixels[i];
        return pixels;
    }

    //public void setSimulatedPixels() // 261111Cl 変更前
    /// <param name="simulatedPixels">261111Cl 追加: 渡すと、DiffractionPixels などから作らずに、これ (LPO のワーカーが作った写し) を表示する。
    /// 参照画像 (SrcPixels がある。LPO の対象) では、このときワーカーが使う配列 (DiffractionPixels・BackgroundPixels・ScaleFactor) を読まず、書き換えもしない
    /// (Filter・SrcPixels は読むだけ)</param>
    public void setSimulatedPixels(double[] simulatedPixels = null) // 261111Cl 変更
    {
        int length = simulatedPixels?.Length ?? DiffractionPixels.Length; // 261111Cl 追加
        //if (SrcPixels == null) // 261105Cl 変更前
        // 261105Cl 変更 (監査 I14): シミュレーションのタブ (参照画像なし) で Size を変えて計算し直すと、DiffractionPixels の大きさが前の SrcPixels と違い、
        //  下の Length の一致の判定で何もせずに戻って画像が更新されなかった。参照画像でないときは大きさが変わったら作り直す
        //if (SrcPixels == null || (!IsReferrenceImage && SrcPixels.Length != DiffractionPixels.Length)) // 261105Cl (261111Cl 変更前)
        if (SrcPixels == null || (!IsReferrenceImage && SrcPixels.Length != length)) // 261111Cl 変更: DiffractionPixels.Length → length (以下 4 行も)
        {
            //SrcPixels = new double[DiffractionPixels.Length]; // 261111Cl 変更前 (4 行)
            //Filter = new bool[DiffractionPixels.Length];
            //BackgroundPixels = new double[DiffractionPixels.Length];
            //DestPixels = new double[DiffractionPixels.Length];
            SrcPixels = new double[length];
            Filter = new bool[length];
            BackgroundPixels = new double[length];
            DestPixels = new double[length];
            scalablePictureBox.PseudoBitmap = new PseudoBitmap(SrcPixels, ImageWidth);
        }

        //if (DiffractionPixels.Length == SrcPixels.Length) // 261111Cl 変更前
        if (length == SrcPixels.Length) // 261111Cl 変更
        {
            //SimulatedPixels = new double[DiffractionPixels.Length]; // 261111Cl 変更前 (ここから)
            //
            //for (int i = 0; i < DiffractionPixels.Length; i++)
            //    if (!Filter[i])
            //        SimulatedPixels[i] = ScaleFactor * DiffractionPixels[i] + BackgroundPixels[i]; // 261111Cl 変更前 (ここまで)
            SimulatedPixels = simulatedPixels ?? GetSimulatedPixels(); // 261111Cl 変更: 計算は GetSimulatedPixels へ (同じ式)

            Profile p = setFrequencyProfile(SimulatedPixels);
            // 261105Cl 追加: 0 番目 (参照画像の頻度) は SetImage でしか入らないので、シミュレーションのタブでは空のまま。旧はこのとき下の
            //  ProfileList[1] で IndexOutOfRangeException になり、シミュレーションのタブの「Simulate Debye ring pattern」が毎回例外で止まっていた。空の 0 番目を置く
            if (graphControlFrequency.ProfileList.Length == 0) // 261105Cl 追加
                graphControlFrequency.AddProfile(new Profile()); // 261105Cl 追加
            if (graphControlFrequency.ProfileList.Length == 1)
                graphControlFrequency.AddProfile(p);
            else
                graphControlFrequency.ReplaceProfile(1, p);
            graphControlFrequency.ProfileList[1].Color = Color.Green;

            if (graphControlFrequency.VerticalLines.Length == 0)
            {
                PointD[] pt = new PointD[] { new PointD((double)numericBoxMinInt.Minimum, double.NaN), new PointD((double)numericBoxMaxInt.Maximum, double.NaN) };
                graphControlFrequency.VerticalLines = pt;
                numericBoxMaxInt_ValueChanged(new object(), new EventArgs());
            }

            graphControlFrequency.Draw();

            setDestPixels();
        }
    }

    private void setDestPixels()
    {
        if (SimulatedPixels != null)
        {
            if (checkBoxSimulation.Checked)//
            {
                double opacity = trackBarOpacity.Value / 100.0;

                for (int i = 0; i < SrcPixels.Length; i++)
                    DestPixels[i] = SrcPixels[i] * (1 - opacity) + SimulatedPixels[i] * opacity;
            }
            else if (checkBoxResidual.Checked)
            {
                double baseIntensity = 5000;
                if (numericBoxMaxInt.Maximum < 10000)
                    baseIntensity = (double)numericBoxMaxInt.Maximum / 2.0;

                for (int i = 0; i < SrcPixels.Length; i++)
                    if (!Filter[i])
                        DestPixels[i] = SrcPixels[i] - SimulatedPixels[i] + baseIntensity;
                    else
                        DestPixels[i] = 0;
            }
            else
            {
                for (int i = 0; i < SrcPixels.Length; i++)
                    DestPixels[i] = SrcPixels[i];
            }
            scalablePictureBox.PseudoBitmap.SrcValuesGray = DestPixels;
            scalablePictureBox.drawPictureBox();
        }
    }

    private void trackBarOpacity_Scroll(object sender, EventArgs e) => setDestPixels();

    private void checkBoxSimulation_CheckedChanged(object sender, EventArgs e)
    {
        if (checkBoxSimulation.Checked)
        {
            checkBoxResidual.Checked = false;
            trackBarOpacity.Enabled = true;
        }
        else
            trackBarOpacity.Enabled = false;
        setSimulatedPixels();
    }

    private void checkBoxResidual_CheckedChanged(object sender, EventArgs e)
    {
        if (checkBoxResidual.Checked)
            checkBoxSimulation.Checked = false;
        setSimulatedPixels();
    }

    #region Debyeリングシミュレーション関連

    public double[] GetDiffractionPixels(bool renewDiffractionPixels, bool renewRVector, bool renewGVector, double[] density = null)
    {
        if (renewRVector || detectorProperty == null)
        {
            detectorProperty = new AreaDetector(ImageWidth, ImageHeight, Resolution, Center, WaveProperty, Cameralength);
            detectorProperty.SetReciprocalSpace();
        }

        double[] diffractionPixels = new double[ImageLength];
        foreach (Crystal c in Crystals)
        {
            // 261105Cl 追加 (監査 A19): 結晶の欄を編集すると CrystalControl.GenerateFromInterface が新しい Crystal を作り、結晶子の集合 (Crystallites) は
            // 前の結晶から引き継ぐ。Crystallites.BaseCrystal が前の結晶のままだと、応力・歪み・Hill 係数・弾性定数・結晶子サイズの編集が計算に効かない。
            // 角度の分割 (配列の大きさを決める AngleResolution・SubDivision) が同じなら、計算する結晶に付け替える (違うときは従来どおり。Ctrl+Simulate で作り直す)
            //if (c.Crystallites?.BaseCrystal is Crystal b && !ReferenceEquals(b, c) && b.AngleResolution == c.AngleResolution && b.SubDivision == c.SubDivision)
            //    c.Crystallites.BaseCrystal = c; // 261106Cl 変更前
            // 261106Cl 変更 (作者の決定 C8-1): 角度の分割が違うとき (結晶の欄で角度分解能・分割数を変えた) は、結晶子の集合をこの結晶で作り直し、
            //  逆格子ベクトルと回折の画素も計算し直す (以前は Ctrl+Simulate を押すまで前の分割の集合のまま、応力などの編集が効かなかった)。
            //  配列の大きさが分割で決まるので前の集合の濃度 (方位の偏り) は引き継げず、一様に戻る (Ctrl+Simulate と同じ)
            bool rebuilt = false;
            if (c.Crystallites?.BaseCrystal is Crystal b && !ReferenceEquals(b, c))
            {
                if (b.AngleResolution == c.AngleResolution && b.SubDivision == c.SubDivision)
                    c.Crystallites.BaseCrystal = c;
                else
                {
                    c.SetCrystallites();
                    rebuilt = true;
                }
            }
            //if (renewGVector) // 261106Cl 変更前
            if (renewGVector || rebuilt) // 261106Cl 変更: 作り直した集合は逆格子ベクトルが未設定
            {
                if (c.Crystallites == null)
                    c.SetCrystallites();
                c.Crystallites.SetGVector(c, DetectorProperty);
                c.Crystallites.ValidIndex = null;
                //c.Crystallites.ValidSubRotNum = null;
            }
            //if (renewDiffractionPixels) // 261106Cl 変更前
            if (renewDiffractionPixels || rebuilt) // 261106Cl 変更: 作り直した集合は回折の画素が未計算
            {
                c.Crystallites.ProgressChanged += ProgressChanged;
                c.Crystallites.SetDiffractedPixels(DetectorProperty);
                c.Crystallites.ProgressChanged -= ProgressChanged;

            }

            //double[] temp = c.Crystallites.GetSimulatedPattern(DetectorProperty, density); // 261106Cl 変更前
            // 261106Cl 変更: 上で作り直すと結晶子の数が変わるので、前の数で作った濃度 (Debug の test) は使わない
            double[] temp = c.Crystallites.GetSimulatedPattern(DetectorProperty, density?.Length == c.Crystallites.TotalCrystalline ? density : null);

            for (int i = 0; i < ImageLength; i++)
                diffractionPixels[i] += temp[i];
        }
        return diffractionPixels;
    }

    public event ProgressChangedEventHandler ProgressChanged;

    public void Simulate(bool resetIndex, bool renewRvector, bool renewGvector, bool doFilter, YusaGonio gonio = null)
    {
        DiffractionPixels = GetDiffractionPixels(resetIndex, renewRvector, renewGvector);

        if (doFilter)
            DiffractionPixels = convoluteInstrumentsFunction(DiffractionPixels, FilmBlur);
    }

    private double lpo_residual;

    public double PartialDensity(int CrystalIndex, int[] densityIndex, double[] densityValue, double lpo_ratio, bool useBeforeParam = false)
    {
        if (!useBeforeParam)
        {
            double[] residualDiffrence2 = new double[ImageHeight];
            Parallel.For(10, ImageHeight - 10, y =>
            {
                double acc = 0; // 261111Cl 追加: 共有配列 residualDiffrence2[y] を画素ごとに読み書きせず、ローカルに足して最後に 1 回書く (加算順は同じ)
                for (int i = y * ImageWidth + 10; i < y * ImageWidth + ImageWidth - 10; i++)
                    if (!Filter[i] && DiffractionPixels[i] != 0)
                    {
                        double temp1 = DiffractionPixels[i] * ScaleFactor + BackgroundPixels[i] - SrcPixels[i];
                        double temp2 = temp1 - DiffractionPixels[i] * lpo_ratio * ScaleFactor;
                        //residualDiffrence2[y] += (temp2 * temp2 - temp1 * temp1) * Weight[i]; // 261111Cl 変更前
                        acc += (temp2 * temp2 - temp1 * temp1) * Weight[i]; // 261111Cl 変更
                    }
                residualDiffrence2[y] = acc; // 261111Cl 追加
            });
            lpo_residual = residualDiffrence2.Sum();
        }

        DiffractionPixelsTemp = Crystals[CrystalIndex].Crystallites.GetSimulatedPattern(DetectorProperty, densityIndex, densityValue);
        DiffractionPixelsTemp = convoluteInstrumentsFunction(DiffractionPixelsTemp, FilmBlur);

        double[] residualDiffrence = new double[ImageHeight];

        Parallel.For(10, ImageHeight - 10, y =>
        {
            double acc = 0; // 261111Cl 追加: ローカルに足して最後に 1 回書く (上と同じ)
            for (int i = y * ImageWidth + 10; i < y * ImageWidth + ImageWidth - 10; i++)
                if (!Filter[i] && DiffractionPixelsTemp[i] != 0)
                {
                    double temp1 = DiffractionPixels[i] * (1 - lpo_ratio) * ScaleFactor + BackgroundPixels[i] - SrcPixels[i];
                    double temp2 = temp1 + DiffractionPixelsTemp[i] * ScaleFactor;
                    //residualDiffrence[y] += (temp2 * temp2 - temp1 * temp1) * Weight[i]; // 261111Cl 変更前
                    acc += (temp2 * temp2 - temp1 * temp1) * Weight[i]; // 261111Cl 変更
                }
            residualDiffrence[y] = acc; // 261111Cl 追加
        });
        return residualDiffrence.Sum() + lpo_residual;
    }

    public void ApplyPartialDensity(int CrystalIndex, int[] densityIndices, double[] densityValues, double lpo_ratio)
    {
        DiffractionPixelsTemp = Crystals[CrystalIndex].Crystallites.GetSimulatedPattern(DetectorProperty, densityIndices, densityValues);

        DiffractionPixelsTemp = convoluteInstrumentsFunction(DiffractionPixelsTemp, FilmBlur);
        Parallel.For(10, ImageHeight - 10, y =>
        {
            for (int x = 10; x < ImageWidth - 10; x++)
            {
                int i = y * ImageWidth + x;
                if (!Filter[i] && DiffractionPixelsTemp[i] != 0)
                    DiffractionPixels[i] = DiffractionPixels[i] * (1 - lpo_ratio) + DiffractionPixelsTemp[i];
            }
        });
    }

    //private double[] blur = Array.Empty<double>(); // 261230Cl 変更前: 261111Cl の変更の後は、書き込むだけで読む所が無い

    /// <summary>画像を指定したfilmBlur量でにじませる</summary>
    private double[] convoluteInstrumentsFunction(double[] pixels, double filmBlur)
    {
        double filmBlurPixel = filmBlur / Resolution / 1000;//ピクセル単位でのフィルムにじみ半値幅
        int limit = (int)(filmBlurPixel * 4) * 4 + 1;
        int center = limit / 2;
        if (limit == 1)
        {
            double[] pixelsFilmBlur2 = new double[ImageWidth * ImageHeight];
            pixels.AsSpan().CopyTo(pixelsFilmBlur2);//260718Cl 変更: 手書きコピーを Span.CopyTo に
            return pixelsFilmBlur2;
        }
        else
        {
            #region 261111Cl 変更前
            //blur = new double[limit];
            //for (int h = 0; h < limit; h++)
            //    blur[h] = Math.Exp(-(h - center) * (h - center) / filmBlurPixel / filmBlurPixel * Math.Log(2));
            //double sum = blur.Sum();
            //for (int i = 0; i < blur.Length; i++)
            //    blur[i] /= sum;
            //
            //double[] pixelsFilmBlur1 = new double[ImageWidth * ImageHeight];
            //
            //Parallel.For(0, ImageWidth, w =>
            //{
            //    for (int h = 0; h < ImageHeight; h++)
            //        if (pixels[h * ImageWidth + w] != 0)
            //            for (int n = Math.Max(0, center - h); n < Math.Min(blur.Length, ImageHeight - h + center); n++)
            //                pixelsFilmBlur1[(h - center + n) * ImageWidth + w] += blur[n] * pixels[h * ImageWidth + w];
            //});
            //
            //double[] pixelsFilmBlur2 = new double[ImageWidth * ImageHeight];
            //Parallel.For(0, ImageHeight, h =>
            //{
            //    for (int w = 0; w < ImageWidth; w++)
            //        if (pixelsFilmBlur1[h * ImageWidth + w] != 0)
            //            for (int n = Math.Max(0, center - w); n < Math.Min(blur.Length, ImageWidth - w + center); n++)
            //                pixelsFilmBlur2[h * ImageWidth + w - center + n] += blur[n] * pixelsFilmBlur1[h * ImageWidth + w];
            //});
            //
            //return pixelsFilmBlur2;
            #endregion

            // 261111Cl 変更: 1 段目 (縦) は列ごとに行ストライドで散布していた (キャッシュに不利)。両段とも「出力の行ごとに集める」形にし、
            //  行方向に Vector<double> で積和する。出力 1 画素への寄与は旧と同じ順 (入力の行・列の昇順) に、同じ積を、乗算と加算を分けて足すので結果はビット一致
            //  (旧は 0 画素を飛ばしていたが、0 を足しても和は変わらない。比較ハーネスで 64 通りビット一致を確認)。
            //  中間バッファは ArrayPool から借りて使い回す (UI スレッドと LPO のワーカーから同時に呼ばれうるので、フィールドには持たない)。
            //  にじみの核はローカル変数で持つ (旧はフィールド blur を同時の呼び出しが差し替えうる)
            var kernel = new double[limit];
            for (int h = 0; h < limit; h++)
                kernel[h] = Math.Exp(-(h - center) * (h - center) / filmBlurPixel / filmBlurPixel * Math.Log(2));
            double sum = kernel.Sum();
            for (int i = 0; i < kernel.Length; i++)
                kernel[i] /= sum;
            //blur = kernel; // 261230Cl 変更前: 読む所の無いフィールドへの書き込み

            int width = ImageWidth, height = ImageHeight, nPix = width * height, vc = System.Numerics.Vector<double>.Count;
            var mid = System.Buffers.ArrayPool<double>.Shared.Rent(nPix);
            try
            {
                //1 段目 (縦): mid[y, x] = Σ_h kernel[y − h + center]·pixels[h, x] (h の昇順)
                Parallel.For(0, height, y =>
                {
                    var dst = mid.AsSpan(y * width, width);
                    dst.Clear();
                    int hStart = Math.Max(0, y + center - limit + 1), hEnd = Math.Min(height - 1, y + center);
                    for (int h = hStart; h <= hEnd; h++)
                    {
                        var b = kernel[y - h + center];
                        var src = pixels.AsSpan(h * width, width);
                        int x = 0;
                        if (System.Numerics.Vector.IsHardwareAccelerated)
                        {
                            var vb = new System.Numerics.Vector<double>(b);
                            for (; x <= width - vc; x += vc)
                                (new System.Numerics.Vector<double>(dst[x..]) + vb * new System.Numerics.Vector<double>(src[x..])).CopyTo(dst[x..]);
                        }
                        for (; x < width; x++)
                            dst[x] += b * src[x];
                    }
                });

                //2 段目 (横): result[y, x] = Σ_w kernel[x − w + center]·mid[y, w] (w の昇順)。行の両端に 0 を詰めた作業行で端を扱う
                var result = new double[nPix];
                int pad = limit;
                Parallel.For(0, height, () => new double[width + 2 * pad], (y, _, row) =>
                {
                    mid.AsSpan(y * width, width).CopyTo(row.AsSpan(pad));
                    var dst = result.AsSpan(y * width, width);
                    for (int o = center - limit + 1; o <= center; o++) // o = w − x。o の昇順 = w の昇順
                    {
                        var b = kernel[center - o];
                        var src = row.AsSpan(pad + o, width);
                        int x = 0;
                        if (System.Numerics.Vector.IsHardwareAccelerated)
                        {
                            var vb = new System.Numerics.Vector<double>(b);
                            for (; x <= width - vc; x += vc)
                                (new System.Numerics.Vector<double>(dst[x..]) + vb * new System.Numerics.Vector<double>(src[x..])).CopyTo(dst[x..]);
                        }
                        for (; x < width; x++)
                            dst[x] += b * src[x];
                    }
                    return row;
                }, _ => { });
                return result;
            }
            finally { System.Buffers.ArrayPool<double>.Shared.Return(mid); }
        }
    }

    #endregion Debyeリングシミュレーション関連

    /// <summary>スケールファクター（DiffractionPixelsを何倍にするか）の最適値をセットし、その残差を得る。</summary>
    public double RefineScaleFactor()
    {
        double[] squareSum = new double[ImageHeight], product = new double[ImageHeight];
        // for (int y = 10; y < ImageHeight - 10; y++)
        Parallel.For(10, ImageHeight - 10, y =>
        {
            double accSquare = 0, accProduct = 0; // 261111Cl 追加: ローカルに足して最後に 1 回書く (加算順は同じ)
            for (int x = 10; x < ImageWidth - 10; x++)
            {
                int i = y * ImageWidth + x;
                if (!Filter[i] && DiffractionPixels[i] != 0)
                {
                    //二乗の和と積を計算
                    //squareSum[y] += DiffractionPixels[i] * DiffractionPixels[i] * Weight[i]; // 261111Cl 変更前
                    //product[y] += DiffractionPixels[i] * (SrcPixels[i] - BackgroundPixels[i]) * Weight[i];
                    accSquare += DiffractionPixels[i] * DiffractionPixels[i] * Weight[i]; // 261111Cl 変更
                    accProduct += DiffractionPixels[i] * (SrcPixels[i] - BackgroundPixels[i]) * Weight[i]; // 261111Cl 変更
                }
            }
            squareSum[y] = accSquare; // 261111Cl 追加
            product[y] = accProduct; // 261111Cl 追加
        });
        ScaleFactor = product.Sum() / squareSum.Sum();
        return Residual();
    }

    /// <summary>現在のシミュレーション画像と生画像の残差を得る</summary>
    public double Residual()
    {
        double[] residual = new double[ImageHeight];
        Parallel.For(10, ImageHeight - 10, y =>
        {
            double acc = 0; // 261111Cl 追加: ローカルに足して最後に 1 回書く (加算順は同じ)
            for (int x = 10; x < ImageWidth - 10; x++)
            {
                int i = y * ImageWidth + x;
                if (!Filter[i])
                {
                    double temp = DiffractionPixels[i] * ScaleFactor + BackgroundPixels[i] - SrcPixels[i];
                    //residual[y] += temp * temp * Weight[i]; // 261111Cl 変更前
                    acc += temp * temp * Weight[i]; // 261111Cl 変更
                }
            }
            residual[y] = acc; // 261111Cl 追加
        });
        return residual.Sum();
    }

    /// <summary>生画像の二乗和を得る</summary>
    public double InitialResidual()
    {
        double residual = 0;
        for (int y = 10; y < ImageHeight - 10; y++)
            for (int x = 10; x < ImageWidth - 10; x++)
            {
                int i = y * ImageWidth + x;
                if (!Filter[i])
                    residual += SrcPixels[i] * SrcPixels[i] * Weight[i];
            }
        return residual;
    }

    /// <summary>バックグラウンド範囲を抽出する</summary>
    public void SetBackgroundArea()
    {
        if (Crystals.Count == 0) return;
        double[] pixels = new double[DetectorProperty.ImageLength];
        for (int i = 0; i < Crystals.Count; i++)
        {
            double[] tempPixels = new double[DetectorProperty.ImageLength];//Powder.GetSimulatedPattern(Crystals[i], new Crystallite(Crystallite.GenerateRandomOrientation(3000000), 100), true, DetectorProperty);
            for (int j = 0; j < DetectorProperty.ImageLength; j++)
                pixels[j] += tempPixels[j];
        }

        pixels = convoluteInstrumentsFunction(pixels, FilmBlur);

        BackgroundArea = new bool[pixels.Length];
        for (int i = 0; i < BackgroundArea.Length; i++)
            BackgroundArea[i] = pixels[i] == 0;

        for (int y = 0; y < ImageHeight; y++)
            for (int x = 0; x < ImageWidth; x++)
            {
                int i = y * ImageWidth + x;
                if (y < 10 || y > ImageHeight - 11 || x < 10 || x > ImageWidth - 11)
                    BackgroundArea[i] = false;
                else if (Filter[i])
                    BackgroundArea[i] = false;
            }
    }

    [Serializable()]
    public struct BackGroundParameter
    {
        public double H, X, Y, A, R, B1, B2, B3;
        /* public BackGroundParameter()
         {
             H = X = Y = A = R = C = B1 = B2 = B3;
         }*/

        public BackGroundParameter(double h, double x, double y, double a, double r, double b1, double b2, double b3)
        {
            H = h; X = x; Y = y; A = a; R = r; B1 = b1; B2 = b2; B3 = b3;
        }

        public double getBg(double x, double y)
        {
            double r = Math.Sqrt((x - X) * (x - X) + (y - Y) * (y - Y));
            return A / (1 + 4 * (r - R) / H * (r - R) / H) + B1 + B2 * r / 1000;
        }
    }

    public BackGroundParameter beforeParameter = new BackGroundParameter();

    public double RefineBackGround() => RefineBackGround(beforeParameter);

    /// <summary>バックグラウンドパラメータとスケールファクターを最適化し、最適化後の残差を返す</summary>
    public double RefineBackGround(BackGroundParameter prm)
    {
        #region

        if (BackgroundArea == null)
            SetBackgroundArea();

        var prmNew = new BackGroundParameter(0, 0, 0, 0, 0, 0, 0, 0);

        int prmNum = 7;
        double[][] diff = new double[prmNum][];
        for (int i = 0; i < diff.Length; i++)
            diff[i] = new double[ImageWidth * ImageHeight];

        double[] residualCurrent = new double[ImageWidth * ImageHeight], residualNew = new double[ImageWidth * ImageHeight];
        double ResidualSquareCurrent = 0, ResidualSquareNew = 0;

        //現在の残差を計算
        for (int y = 10; y < ImageHeight - 10; y++)
            for (int x = 10, pos = y * ImageWidth + x; x < ImageWidth - 10; x++, pos++)
                if (BackgroundArea[pos])
                {
                    residualCurrent[pos] = SrcPixels[pos] - prm.getBg(x, y);// -B3 / r;
                    ResidualSquareCurrent += residualCurrent[pos] * residualCurrent[pos] * Weight[pos]; //   1/ src[y * ImageWidth + x]は重み
                }

        int threadTotal = 16;
        //260718Cl 変更: delegate.BeginInvoke/EndInvoke は .NET Core 以降 PlatformNotSupportedException を投げるため
        //(このメソッドは .NET 移行後、呼ばれると必ず例外死していた)、ローカル関数 + Parallel.For に置換 (パーティション分割は従来と同一)
        Matrix[] calcAlphaBeta(int start, int end)
        {
                for (int y = start; y < end; y++)
                    for (int x = 10, pos = y * ImageWidth + x; x < ImageWidth - 10; x++, pos++)
                        if (BackgroundArea[pos])
                        {
                            double r = Math.Sqrt((x - prm.X) * (x - prm.X) + (y - prm.Y) * (y - prm.Y));
                            double rR = (r - prm.R), rR2 = rR * rR;
                            double h2 = prm.H * prm.H;
                            double denom = (h2 + 4 * rR2), denom2 = denom * denom;

                            diff[0][pos] = 1 / (1 + 4 * rR2 / h2);//∂F/∂A
                            diff[1][pos] = 8 * prm.A * prm.H * rR2 / denom2;//∂F/∂H
                            diff[4][pos] = 8 * prm.A * h2 * rR / denom2;//∂F/∂R
                            diff[2][pos] = diff[4][pos] * (x - prm.X) / r;//∂F/∂X
                            diff[3][pos] = diff[4][pos] * (y - prm.Y) / r;//∂F/∂Y
                            diff[5][pos] = 1;
                            diff[6][pos] = r / 1000;
                        }

                //var alpha = new DenseMatrix(prmNum, prmNum); // 261111Cl 変更前 (ここから)
                //var beta = new DenseMatrix(prmNum, 1);
                //
                //for (int y = start; y < end; y++)
                //    for (int x = 10, pos = y * ImageWidth + x; x < ImageWidth - 10; x++, pos++)
                //        if (BackgroundArea[pos])
                //            for (int k = 0; k < prmNum; k++)
                //            {
                //                beta[k, 0] += residualCurrent[pos] * diff[k][pos] * Weight[pos];
                //                for (int l = k; l < prmNum; l++)
                //                    alpha[k, l] += diff[k][pos] * diff[l][pos] * Weight[pos];
                //            }
                //return [alpha, beta]; // 261111Cl 変更前 (ここまで)

                // 261111Cl 変更: 画素ごとの MathNet のインデクサ (範囲検査つきの仮想呼び出し) をやめ、ローカルの double[] に足してから行列にする。
                //  配列は DenseMatrix と同じ列優先 ((k,l) → k + l·prmNum) で、要素ごとの加算順も同じ。DenseMatrix はこの配列をそのまま保持する
                var alphaStorage = new double[prmNum * prmNum];
                var betaStorage = new double[prmNum];
                for (int y = start; y < end; y++)
                    for (int x = 10, pos = y * ImageWidth + x; x < ImageWidth - 10; x++, pos++)
                        if (BackgroundArea[pos])
                            for (int k = 0; k < prmNum; k++)
                            {
                                betaStorage[k] += residualCurrent[pos] * diff[k][pos] * Weight[pos];
                                for (int l = k; l < prmNum; l++)
                                    alphaStorage[k + l * prmNum] += diff[k][pos] * diff[l][pos] * Weight[pos];
                            }
                return [new DenseMatrix(prmNum, prmNum, alphaStorage), new DenseMatrix(prmNum, 1, betaStorage)];
            }

        double ramda = 1;
        int count = 0;
        //var Alpha = new DenseMatrix(prmNum, prmNum); // 261111Cl 変更前 (2 行): while の外で 1 回だけ作るので、反復ごとに += と対角の *= (1+λ) が積み重なり、
        //var Beta = new DenseMatrix(prmNum, 1);       //  棄却されたステップの後は同じヤコビアンを二重に足していた
        // 261111Cl 追加: λ を掛ける前の JᵀWJ (上三角, 列優先 (k,l) → k + l·prmNum) と JᵀW·r。prm が変わったとき (初回と受理の後) だけ 0 から組み直す。
        //  棄却の後は prm も残差も同じなので、組み直しても同じ値になる (Marquardt.cs の renewAlpha と同じ扱い)
        var alphaSum = new double[prmNum * prmNum];
        var betaSum = new double[prmNum];
        bool renewAlpha = true;
        int eachHeight = (ImageHeight - 20) / threadTotal + 1;
        var partial = new Matrix[threadTotal][];//260718Cl: 各パーティションの (alpha, beta)
        while (ramda < 1000 && count++ < 100)
        {
            #region 261111Cl 変更前
            //Parallel.For(0, threadTotal, t =>
            //    partial[t] = calcAlphaBeta(Math.Max(10, eachHeight * t), Math.Min(eachHeight * (t + 1), ImageHeight - 10)));
            //
            //for (int t = 0; t < threadTotal; t++)
            //{
            //    Matrix[] m = partial[t];
            //    for (int k = 0; k < prmNum; k++)
            //    {
            //        Beta[k, 0] += m[1][k, 0];
            //        for (int l = 0; l < prmNum; l++)
            //            Alpha[k, l] += m[0][k, l];
            //    }
            //}
            //for (int k = 0; k < prmNum; k++)
            //{
            //    Alpha[k, k] *= (1 + ramda);
            //    for (int l = k + 1; l < prmNum; l++)
            //        Alpha[l, k] = Alpha[k, l];
            //}
            #endregion

            if (renewAlpha) // 261111Cl 変更: 反復ごとに 0 から足す (旧は前の反復の値に足し続けていた)
            {
                // 261111Cl 変更: 最後の区画は ImageHeight - 10 まで。旧の区画 [eachHeight·t, eachHeight·(t+1)) は 16·eachHeight < ImageHeight - 10 のとき
                //  下端の行 (最大 9 行。例: 高さ 2048 で 6 行) がヤコビアンに入らず、残差 (全行) と食い違っていた
                Parallel.For(0, threadTotal, t =>
                    partial[t] = calcAlphaBeta(Math.Max(10, eachHeight * t), t == threadTotal - 1 ? ImageHeight - 10 : Math.Min(eachHeight * (t + 1), ImageHeight - 10)));

                Array.Clear(alphaSum); // 261111Cl 追加
                Array.Clear(betaSum); // 261111Cl 追加
                for (int t = 0; t < threadTotal; t++)
                {
                    Matrix[] m = partial[t];
                    for (int k = 0; k < prmNum; k++)
                    {
                        betaSum[k] += m[1][k, 0]; // 261111Cl 変更
                        for (int l = 0; l < prmNum; l++)
                            alphaSum[k + l * prmNum] += m[0][k, l]; // 261111Cl 変更
                    }
                }
                renewAlpha = false; // 261111Cl 追加
            }

            // 261111Cl 変更: λ は、組んだ値の写しにこの反復の分だけ掛ける。下三角は上三角から写す
            var alphaStorage = (double[])alphaSum.Clone();
            for (int k = 0; k < prmNum; k++)
            {
                alphaStorage[k + k * prmNum] *= (1 + ramda);
                for (int l = k + 1; l < prmNum; l++)
                    alphaStorage[l + k * prmNum] = alphaStorage[k + l * prmNum];
            }
            var Alpha = new DenseMatrix(prmNum, prmNum, alphaStorage); // 261111Cl 変更
            var Beta = new DenseMatrix(prmNum, 1, betaSum); // 261111Cl 変更 (betaSum はこの後書き換えない。組み直すのは次の受理の後)

            var alphaInv = Alpha.TryInverse();
            if (alphaInv == null)
                break;

            var delta = alphaInv * Beta;//260718Cl 変更: TryInverse を二重計算していた (1 回目の結果を利用)

            prmNew.A = prm.A + delta[0, 0] > 1 ? prm.A + delta[0, 0] : prm.A;
            prmNew.H = prm.H + delta[1, 0] > 0.001 && prm.H + delta[1, 0] < ImageWidth ? prm.H + delta[1, 0] : prm.H;
            prmNew.X = Math.Abs(delta[2, 0] + prm.X - Center.X) < ImageWidth / 4.0 ? prm.X + delta[2, 0] : prm.X;
            prmNew.Y = Math.Abs(delta[3, 0] + prm.Y - Center.Y) < ImageHeight / 4.0 ? prm.Y + delta[3, 0] : prm.Y;
            prmNew.R = delta[4, 0] < ImageHeight ? prm.R + delta[4, 0] : prm.R;
            //prmNew.C = prm.C + delta[5, 0] > 0 ? prm.C + delta[5, 0] : prm.C;
            prmNew.B1 = prm.B1 + delta[5, 0];// > 0 ? C + delta[5, 0] : C;
            prmNew.B2 = prm.B2 + delta[6, 0];// > 0 ? C + delta[5, 0] : C;

            //あたらしいパラメータでの残差を計算
            ResidualSquareNew = 0;
            for (int y = 10; y < ImageHeight - 10; y++)
                for (int x = 10, pos = y * ImageWidth + x; x < ImageWidth - 10; x++, pos++)
                    if (BackgroundArea[pos])
                    {
                        residualNew[pos] = SrcPixels[y * ImageWidth + x] - prmNew.getBg(x, y);
                        ResidualSquareNew += residualNew[pos] * residualNew[pos] * Weight[pos]; //   1/ src[y * ImageWidth + x]は重み
                    }

            if (ResidualSquareCurrent > ResidualSquareNew)
            {
                prm = prmNew; //ScaleFactor = prmNew.C;
                renewAlpha = true; // 261111Cl 追加: prm が変わったので、次の反復でヤコビアンと残差から組み直す
                if ((ResidualSquareCurrent - ResidualSquareNew) / ResidualSquareCurrent / 0.0000001 > 1 || count < 5 || ramda > 100)
                {
                    ResidualSquareCurrent = ResidualSquareNew;
                    ramda *= 0.4;
                    //260317Cl 変更: Array.Copy → Span.CopyTo
                    residualNew.AsSpan().CopyTo(residualCurrent);
                }
                else
                    break;
            }
            else
                ramda *= 2.5;
        }

        for (int y = 0, pos = y * ImageWidth; y < ImageHeight; y++, pos = y * ImageWidth)
            for (int x = 0; x < ImageWidth; x++, pos++)
                BackgroundPixels[pos] = prm.getBg(x, y);

        beforeParameter = prm;

        return RefineScaleFactor();

        #endregion
    }

    public double filmBlurStep = 5;

    /// <summary>FilmBlurを最適化し、最適化後の残差を返す</summary>
    public double RefineFilmBlur()
    {
        double[] src = GetDiffractionPixels(false, false, false);

        double residualMinimul = double.MaxValue;
        double residual;
        double bestFilmBlur = FilmBlur;

        for (int i = -10; i < 10; i++)
        {
            double blur = FilmBlur + i * filmBlurStep;
            if (blur > 0)
            {
                DiffractionPixels = convoluteInstrumentsFunction(src, blur);
                residual = RefineScaleFactor();
                if (residual < residualMinimul)
                {
                    residualMinimul = residual;
                    bestFilmBlur = blur;
                }
            }
        }
        if (bestFilmBlur == FilmBlur)
            filmBlurStep = Math.Max(1, filmBlurStep * 0.95);
        FilmBlur = bestFilmBlur;

        DiffractionPixels = convoluteInstrumentsFunction(src, bestFilmBlur);
        return RefineScaleFactor();
    }

    public double offsetStep = 0.2;
    public int offsetSearchRange = 2;//

    /// <summary>CenterOffsetを最適化し、最適化後の残差を返す. ScaleFactorも同時に直す</summary>
    public double RefineCenterOffset()
    {
        double residualMinimul = double.MaxValue;
        PointD bestCenter = new PointD(Center.X, Center.Y);
        //PointD originalCenter = new PointD(Center.X, Center.Y); // 261230Cl 変更前: 使われていない

        //一旦Originalをコピー
        DiffractionPixels = GetDiffractionPixels(false, false, false);
        var originalDiffractionPixels = (double[])DiffractionPixels.Clone();//260718Cl 変更: 手書きコピーを Clone に

        ProgressChanged(this, new ProgressChangedEventArgs(0, new object[] { (double)0, "" }));

        for (double j = -offsetSearchRange; j <= offsetSearchRange; j++)
        {
            //まず、Y方向にズレた画像を作成
            double yDiv = j * offsetStep;
            double[] tempDiffractionPixels1 = new double[DiffractionPixels.Length];

            double a = yDiv < 0 ? 1 + yDiv : 1 - yDiv;
            int sign = yDiv < 0 ? 1 : -1;
            Parallel.For(1, ImageWidth - 1, x =>
            {
                for (int y = 1; y < ImageHeight - 1; y++)
                    if (originalDiffractionPixels[y * ImageWidth + x] != 0)
                    {
                        tempDiffractionPixels1[y * ImageWidth + x] += originalDiffractionPixels[y * ImageWidth + x] * a;
                        tempDiffractionPixels1[(y + sign) * ImageWidth + x] += originalDiffractionPixels[y * ImageWidth + x] * (1 - a);
                    }
            });

            for (int i = -offsetSearchRange; i <= offsetSearchRange; i++)
            {
                //まず、X方向にズレた画像を作成
                double xDiv = i * offsetStep;
                double[] tempDiffractionPixels2 = new double[DiffractionPixels.Length];

                a = xDiv < 0 ? 1 + xDiv : 1 - xDiv;
                sign = xDiv < 0 ? 1 : -1;
                Parallel.For(1, ImageHeight - 1, y =>
                {
                    for (int x = 1; x < ImageWidth - 1; x++)
                        if (tempDiffractionPixels1[y * ImageWidth + x] != 0)
                        {
                            tempDiffractionPixels2[y * ImageWidth + x] += tempDiffractionPixels1[y * ImageWidth + x] * a;
                            tempDiffractionPixels2[y * ImageWidth + x + sign] += tempDiffractionPixels1[y * ImageWidth + x] * (1 - a);
                        }
                });

                DiffractionPixels = convoluteInstrumentsFunction(tempDiffractionPixels2, FilmBlur);
                var residual = RefineScaleFactor();//260718Cl 変更: 最後の値しか使わない residuals List をスカラー化

                if (residual < residualMinimul)
                {
                    residualMinimul = residual;
                    bestCenter = new PointD(Center.X - xDiv, Center.Y - yDiv);
                }
            }
        }
        if (Center.X == bestCenter.X && Center.Y == bestCenter.Y)
        {
            offsetStep = Math.Max(0.001, 0.9 * offsetStep);
            DiffractionPixels = originalDiffractionPixels;
            DiffractionPixels = convoluteInstrumentsFunction(DiffractionPixels, FilmBlur);
            return RefineScaleFactor();
        }
        Center = bestCenter;

        for (int i = 0; i < Crystals.Count; i++)
            Crystals[i].Crystallites.SetGVector(Crystals[i], DetectorProperty);
        DiffractionPixels = GetDiffractionPixels(true, true, true);
        DiffractionPixels = convoluteInstrumentsFunction(DiffractionPixels, FilmBlur);

        return RefineScaleFactor();
    }

    #region バックグラウンド初期値関連

    private void checkBoxInitialBackground_CheckedChanged(object sender, EventArgs e)
    {
        if (checkBoxInitialBackground.Checked)
        {
            groupBoxBackground.Enabled = true;
            setSimulatedPixels();
        }
        else
        {
            groupBoxBackground.Enabled = false;
        }
    }

    private double bgH = 0, bgR = 0, bgA = 0;

    private void trackBarBg_Scroll(object sender, EventArgs e)
    {
        bgH = trackBarBgH.Value;
        bgR = trackBarBgR.Value;
        bgA = Math.Pow(10.0, trackBarBgA.Value / 100.0);

        beforeParameter = new BackGroundParameter(bgH, center.X, center.Y, bgA, bgR, 0, 0, 0);
        for (int y = 0; y < ImageHeight; y++)
            for (int x = 0; x < ImageWidth; x++)
                BackgroundPixels[y * ImageWidth + x] = beforeParameter.getBg(x, y);// +B3 / r;

        setSimulatedPixels();
    }

    //private void radioButtonBackground_CheckedChanged(object sender, EventArgs e) => setSimulatedPixels(); // 261230Cl 変更前: radioButtonBackground はもう無く、どこにも結ばれていない

    #endregion

    private bool skipEvent = false;

    private void numericBoxMonitorResolution_ValueChanged(object sender, EventArgs e)
    {
        if (skipEvent) return;
        scalablePictureBox.Zoom = numericBoxMonitorResolution.Value / numericBoxImageResolution.Value;
        scalablePictureBox_MouseUp2(new object(), new MouseEventArgs(new MouseButtons(), 0, 0, 0, 0), new PointD());
    }

    #region バックグランドファイル読み書き

    private void buttonSaveBackGround_Click(object sender, EventArgs e)
    {
        var dlg = new SaveFileDialog { Filter = "Background file; *.bg|*.bg" };
        if (dlg.ShowDialog() == DialogResult.OK)
        {
            var serializer = new XmlSerializer(typeof(BackGroundParameter));
            var fs = new System.IO.FileStream(dlg.FileName, System.IO.FileMode.Create);
            serializer.Serialize(fs, beforeParameter);//シリアル化し、XML ファイルに保存する (261230Cl 訂正)
            fs.Close();
        }
    }

    private void readBgFile(string fileName)
    {
        var serializer = new XmlSerializer(typeof(BackGroundParameter));
        var fs = new System.IO.FileStream(fileName, System.IO.FileMode.Open);
        beforeParameter = (BackGroundParameter)serializer.Deserialize(fs);
        fs.Close();
        for (int y = 0; y < ImageHeight; y++)
            for (int x = 0; x < ImageWidth; x++)
                BackgroundPixels[y * ImageWidth + x] = beforeParameter.getBg(x, y);// +B3 / r;
        setSimulatedPixels();
    }

    #endregion

    public void setBackgroundPixels()
    {
        if (BackgroundPixels != null)
            for (int y = 0; y < ImageHeight; y++)
                for (int x = 0; x < ImageWidth; x++)
                    BackgroundPixels[y * ImageWidth + x] = beforeParameter.getBg(x, y);// +B3 / r;
    }

    #region マスクファイル読み書き

    private void buttonSaveMask_Click(object sender, EventArgs e)
    {
        var dlg = new SaveFileDialog { Filter = "Mask file; *.mas|*.mas" };
        if (dlg.ShowDialog() == DialogResult.OK)
        {
            System.IO.BinaryWriter br = new System.IO.BinaryWriter(new System.IO.FileStream(dlg.FileName, System.IO.FileMode.Create, System.IO.FileAccess.ReadWrite));
            br.Write(Filter.Length);
            int n = 0;
            for (int i = 0; i < Filter.Length / 8; i++)
            {
                byte b = 0;
                byte m = 1;
                for (int j = 0; j < 8; j++)
                {
                    if (Filter[n++])
                        b += m;
                    m *= 2;
                }
                br.Write(b);
            }
            br.Close();
        }
    }

    private void readMaskFile(string filename)
    {
        try
        {
            System.IO.BinaryReader br = new System.IO.BinaryReader(new System.IO.FileStream(filename, System.IO.FileMode.Open, System.IO.FileAccess.ReadWrite));
            bool[] mask = new bool[br.ReadInt32()];
            int n = 0;
            for (int i = 0; i < mask.Length / 8; i++)
            {
                byte b = br.ReadByte();
                for (int j = 0; j < 8; j++)
                {
                    mask[n++] = (b & 1) == 1;
                    b >>= 1;
                }
            }
            br.Close();

            if (Filter != null && mask != null && mask.Length == Filter.Length)
            {
                for (int i = 0; i < mask.Length; i++)
                    scalablePictureBox.PseudoBitmap.Filter1[i] = Filter[i] = mask[i];

                scalablePictureBox.drawPictureBox();
                graphControlFrequency.ReplaceProfile(0, setFrequencyProfile(SrcPixels));
            }
        }
        catch { }
    }

    #endregion

    #region ドラッグドロップイベント

    private void DiffractionPatternControl_DragEnter(object sender, DragEventArgs e)
    {
        if (e.Data.GetDataPresent(DataFormats.FileDrop))
            e.Effect = DragDropEffects.Copy; //ドラッグされたデータ形式を調べ、ファイルのときはコピーとする
        else

            e.Effect = DragDropEffects.None;//ファイル以外は受け付けない
    }

    public void DiffractionPatternControl_DragDrop(object sender, DragEventArgs e)
    {
        string[] fileNames = (string[])e.Data.GetData(DataFormats.FileDrop, false);
        foreach (string filename in fileNames)
        {
            if (filename.EndsWith("mas"))
                readMaskFile(filename);
            else if (filename.EndsWith("bg"))
                readBgFile(filename);
        }
    }

    #endregion

    //public void ContolEnabled(bool flag) => groupBoxBackground.Enabled = groupBoxGeometry.Enabled = checkBoxInitialBackground.Enabled = flag; // 261105Cl 変更前
    // 261105Cl 変更 (監査 I13): 検出器の傾き (groupBoxGeometry の φ・τ) は計算のどこにも使われない (Rotation を読む所が無い) ので、Designer の Enabled = false のまま灰色にしておく。
    //  旧は方位探索の後 (ContolEnabled(true)) に有効になっていた
    public void ContolEnabled(bool flag) => groupBoxBackground.Enabled = checkBoxInitialBackground.Enabled = flag;

    private void numericBoxCenterX_ValueChanged(object sender, EventArgs e) => center = new PointD(numericBoxCenterX.Value, numericBoxCenterY.Value);

    //private delegate void SetPlaneIndexCallBack(); // 261111Cl 削除: 下の Invoke はラムダ (Action) に

    public void SetPlaneIndex()
    {
        if (this.InvokeRequired)//別スレッドから呼び出されたとき
        {
            //SetPlaneIndexCallBack d = new SetPlaneIndexCallBack(SetPlaneIndex); // 261111Cl 変更前
            //this.Invoke(d);
            this.Invoke(() => SetPlaneIndex()); // 261111Cl 変更
            return;
        }

        if (crystals == null || crystals.Count == 0) return;

        //double maxLength = Math.Sqrt(Math.Max(center.X * center.X, (ImageWidth - center.X) * (ImageWidth - center.X)) + Math.Max(center.Y * center.Y, (ImageHeight - center.Y) * (ImageHeight - center.Y))); // 261230Cl 変更前: 使うのは下のコメントアウトした所だけ

        //foreach (PolyCrystal p in polyCrystals)
        // {
        //     double minD = p.WaveLength / Math.Sin(Math.Atan(maxLength * Resolution / p.CameraLength) / 2) / 2;
        //     p.BaseCrystal.SetPlanes(double.MaxValue, minD, true, true, false, false, HorizontalAxis.d, 0, 0);
        // }

        //checkedListBoxPlaneList.Items.Clear();
        //for (int i = 0; i < polyCrystal.BaseCrystal.Plane.Count; i++)
        //    if(polyCrystal.BaseCrystal.Plane[i].strCondition.Length==0)
        //    checkedListBoxPlaneList.Items.Add(polyCrystal.BaseCrystal.Plane[i].strHKL);
    }

    private void scalablePictureBox_Paint2(object sender, PaintEventArgs e)
    {
    }

    private void buttonCheckAllIndices_Click(object sender, EventArgs e)
    {
        for (int i = 0; i < checkedListBoxPlaneList.Items.Count; i++)
            checkedListBoxPlaneList.SetItemChecked(i, true);
    }

    private void buttonUncheckAllIndices_Click(object sender, EventArgs e)
    {
        for (int i = 0; i < checkedListBoxPlaneList.Items.Count; i++)
            checkedListBoxPlaneList.SetItemChecked(i, false);
    }

    /// <summary>回折に寄与した結晶数と面指数の情報を表示する</summary>
    public void DiffractionInformation()
    {
    }

    private void buttonSaveImage_Click(object sender, EventArgs e)
    {
        var dlg = new SaveFileDialog { Filter = "*.ipa|*.ipa" };
        if (dlg.ShowDialog() == DialogResult.OK)
            ImageIO.IPAImageWriter(dlg.FileName, SimulatedPixels, Resolution, new Size(ImageWidth, ImageHeight), Center, Cameralength, new WaveProperty(WaveSource, Wavelength, 0, 0, 0));
    }
}

