#region using
using Crystallography.OpenGL;
using IronPython.Runtime;
using OpenTK.Mathematics;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
// using ZLinq; // 261111Cl 削除: ZLinq を外したため
using static IronPython.Modules._ast;
using V3 = OpenTK.Mathematics.Vector3d;
using V4 = OpenTK.Mathematics.Vector4d;
#endregion

namespace ReciPro;
public partial class FormTrajectory : FormBase
{
    #region フィールド、プロパティ
    public FormMain FormMain;

    private GLControlAlpha glControlTrajectory;

    //private readonly Lock lockObj = new(); // 261230Cl 変更前: 未使用

    List<(V3 p, double e)>[] Trajectories = [];
    private double calcTilt = 0, calcEnergy = 0; // 261105Cl 追加 (監査 G-11): Trajectories を計算したときの試料傾斜 (rad) と入射エネルギー (keV)。描き直しは画面の現在値でなくこの値で行う
    private double EnergyThreshold = 2;
    private readonly Stopwatch sw = new();
    #endregion

    #region コンストラクタ、Load, Closing
    public FormTrajectory()
    {
        InitializeComponent();
        HelpPage = "8-electron-trajectory"; //260529Cl 追加
    }

    private void FormEBSD_Load(object sender, EventArgs e)
    {
        glControlTrajectory = new GLControlAlpha()
        {
            AllowMouseRotation = true,
            AllowMouseScaling = true,
            AllowMouseTranslating = false,
            Name = "glControlAxes",
            ProjectionMode = GLControlAlpha.ProjectionModes.Orhographic,
            ProjWidth = 4.0,
            RotationMode = GLControlAlpha.RotationModes.Object,
            Dock = DockStyle.Fill,
            LightPosition = new V3(100, 100, 100),
            BorderStyle = BorderStyle.Fixed3D,
            DepthCueing = (false, 0, 0),

            WorldMatrix = Matrix4d.CreateRotationY(-Math.PI / 2) * Matrix4d.CreateRotationZ(-Math.PI / 2)

        };
        paneltTrajectory.Controls.Add(glControlTrajectory);
    }

    private void FormEBSD_FormClosing(object sender, FormClosingEventArgs e)
    {
        e.Cancel = true;
        FormMain.toolStripButtonTrajectorySimulator.Checked = false;
        this.Visible = false;
    }
    #endregion

    private void buttonCalculate_Click(object sender, EventArgs e)
    {
        CalcMonteCarlo();
        DrawStatistics();
        Draw3D();
    }

    /// <summary>
    /// (260523Ch) --capture 専用の事前描画処理。
    /// FormTrajectory はフォームを Show しただけでは GLControl に軌跡が存在せず、
    /// ユーザーが Simulate ボタンを押した後に CalcMonteCarlo / DrawStatistics / Draw3D が走って初めて代表画像になる。
    /// 一括キャプチャでは人間がボタンを押せないため、この関数で Simulate 相当の処理だけを明示的に実行する。
    /// 通常操作の初期状態やボタン挙動を変えないため、呼び出し元は GuiCapture に限定する。
    /// </summary>
    internal void PrepareCaptureForGuiAudit()
    {
        if (FormMain == null)
            return;

        // buttonCalculate_Click(buttonSimulate, EventArgs.Empty); // 旧実装相当: ユーザーが Simulate ボタンを押すまで GL 描画されない
        buttonCalculate_Click(buttonSimulate, EventArgs.Empty); // (260523Ch) --capture では FormTrajectory だけ代表軌跡を事前描画する
    }

    #region 3D描画をどの方向から眺めるかのボタン
    private void buttonViewFromX_Click(object sender, EventArgs e)
        => glControlTrajectory.WorldMatrix = Matrix4d.CreateRotationY(-Math.PI / 2) * Matrix4d.CreateRotationZ(-Math.PI / 2);
    private void buttonViewFromZ_Click(object sender, EventArgs e)
        => glControlTrajectory.WorldMatrix = Matrix4d.Identity;

    private void buttonViewFromSurfaceNormal_Click(object sender, EventArgs e)
        //=> glControlTrajectory.WorldMatrix = Matrix4d.CreateRotationX(-numericBoxSampleTilt.RadianValue); // 261105Cl 変更前
        => glControlTrajectory.WorldMatrix = Matrix4d.CreateRotationX(-(Trajectories.Length > 0 ? calcTilt : numericBoxSampleTilt.RadianValue)); // 261105Cl 変更 (監査 G-11): 表示中の軌跡を計算したときの傾斜の表面法線から見る

    #endregion

    #region 指定した条件でモンテカルロ法による飛程計算をおこなう。結果はList<(V3 p, double e)>[] Trajectories に格納される (261230Cl 訂正)
    public void CalcMonteCarlo()
    {
        var cry = FormMain.Crystal;
        cry.GetFormulaAndDensity();
        // 260612Cl 平均原子番号 Z(質量加重)/平均原子量 A/平均価電子数 Nv は MonteCarlo.GetMeanAtomicParameters (Multiplicity×Occ 加重) に集約。
        // 旧: sum1/sum2/sum3 + EstimateAverageValenceElectronCount を直書きし、Multiplicity のみで Occ 抜け (部分占有・固溶体で実組成とずれた)。
        //var sum1 = cry.Atoms.Sum(a => AtomStatic.AtomicWeight(a.AtomicNumber) * a.Multiplicity * a.AtomicNumber);
        //var sum2 = cry.Atoms.Sum(a => AtomStatic.AtomicWeight(a.AtomicNumber) * a.Multiplicity);
        //var sum3 = cry.Atoms.Sum(a => a.Multiplicity);
        //double Z = sum1 / sum2;       //試料の平均原子番号. 各元素の重量比で加重平均//double Z = 79;// 79 29 13;
        //double A = sum2 / sum3;       //試料の平均原子量 (g/mol)。196.96 63.55 26.98;
        //var valenceElectronCount = MonteCarlo.EstimateAverageValenceElectronCount(
        //    cry.Atoms.Select(a => (a.AtomicNumber, AtomStatic.AtomicWeight(a.AtomicNumber) * a.Multiplicity))); // (260331Ch) Jablonski/TPP-2M 用の平均 Nv
        var (Z, A, valenceElectronCount, meanJEv) = MonteCarlo.GetMeanAtomicParameters(cry.Atoms);//260612Cl
        //260921Cl 変更: 重み付けの不整合を修正し J (Bragg 則) を受け取るようにした。旧シグネチャは 3 要素で J 無し
        // var (Z, A, valenceElectronCount) = MonteCarlo.GetMeanAtomicParameters(cry.Atoms);
        //試料の密度 (g/cm^3)
        double ρ = cry.Density; // 19.32 8.96 2.70

        //入射電子のエネルギー (kev)
        double energy = waveLengthControl.Energy;

        //サンプルの傾き
        //double tilt = numericBoxSampleTilt.RadianValue, cosTilt = Math.Cos(tilt), sinTilt = Math.Sin(tilt); // 261230Cl 変更前: cosTilt・sinTilt は未使用
        double tilt = numericBoxSampleTilt.RadianValue; // 261230Cl 変更
        var monte = new MonteCarlo(Z, A, ρ, energy, tilt,2,
            // MonteCarlo.StoppingPowerModels.JablonskiModified2008, // 261106Cl 変更前
            MonteCarlo.StoppingPowerModels.BetheRelativisticJoyLuo, // 261106Cl 既定の阻止能へ
            MonteCarlo.ElasticScatteringModels.MottNistSampler2023,
            MonteCarlo.InelasticScatteringModels.DiscreteBulkDiimfpApproximation,
            valenceElectronCount: valenceElectronCount,
            atoms: cry.Atoms,
            meanIonizationPotentialEv: meanJEv); // (260331Ch) 元素組成込みの Mott/NIST sampler を試せるようにする // 260921Cl J を明示

        var (_, CrossSection, MeanFreePath, StoppingPower) = monte.GetParameters(energy);
        //labelCrossSection.Text = $"{CrossSection:g3} nm² @ {energy} kev ({monte.ElasticScatteringModel})"; // (260331Ch) // 261105Cl 変更前
        //labelMeanFreePath.Text = $"{MeanFreePath:f2} nm @ {energy} kev"; // 261105Cl 変更前
        //labelStoppingPower.Text = $"{StoppingPower * 1000:f2} ev/nm @ {energy} kev ({monte.StoppingPowerModel}, {monte.InelasticScatteringModel})"; // (260331Ch) 現在の阻止能/非弾性モデルが分かるように表示 // 261105Cl 変更前
        // 261105Cl 変更 (監査 G-23): 単位の表記を keV・eV/nm に。エネルギーは波長から換算された値だと桁が長くなるので有効 6 桁で表示
        labelCrossSection.Text = $"{CrossSection:g3} nm² @ {energy:g6} keV ({monte.ElasticScatteringModel})"; // (260331Ch) // 261105Cl
        labelMeanFreePath.Text = $"{MeanFreePath:f2} nm @ {energy:g6} keV"; // 261105Cl
        labelStoppingPower.Text = $"{StoppingPower * 1000:f2} eV/nm @ {energy:g6} keV ({monte.StoppingPowerModel}, {monte.InelasticScatteringModel})"; // (260331Ch) 現在の阻止能/非弾性モデルが分かるように表示 // 261105Cl

        //飛程計算ループ
        sw.Restart();
        Trajectories = new List<(V3 p, double e)>[numericBoxCalcNum.ValueInteger];
        
        Parallel.For(0, Trajectories.Length, i => Trajectories[i] = monte.GetTrajectories());
        //Parallel.For(0, Trajectories.Length, i => Trajectories[i] = monte.GetTrajectoriesNative());
        (calcTilt, calcEnergy) = (tilt, energy); // 261105Cl 追加 (監査 G-11)

        toolStripStatusLabel1.Text = $"{StatusBarHelper.FormatElapsed(sw.Elapsed)} elapsed for {numericBoxCalcNum.ValueInteger} trajectories."; // 260520Cl: typo fix (ellapsed → elapsed)
    }
    #endregion

    #region 統計情報を計算
    private void DrawStatistics()
    {
        if (Trajectories.Length == 0) return; // 261105Cl 追加 (監査 #35): Simulate 前 (軌跡なし) に表示の設定を変えても何もしない (旧: Average/Max が空列で例外ダイアログ)
        sw.Restart();
        //double tilt = numericBoxSampleTilt.RadianValue, cosTilt = Math.Cos(tilt), sinTilt = Math.Sin(tilt); // 261105Cl 変更前: 計算後に傾斜を変えると「新しい傾斜 × 古い軌跡」で描き直していた
        //double energy = waveLengthControl.Energy; // 261105Cl 変更前
        double tilt = calcTilt, cosTilt = Math.Cos(tilt), sinTilt = Math.Sin(tilt); // 261105Cl 変更 (監査 G-11): 軌跡を計算したときの傾斜
        double energy = calcEnergy; // 261105Cl 変更 (監査 G-11): 軌跡を計算したときの入射エネルギー

        //260317Cl 変更: .Count()による再列挙を回避、ToArrayで具体化
        //var BSEs = Trajectories.AsParallel().Where(e => e[^1].e > EnergyThreshold);
        //var count = (double)BSEs.Count();
        var BSEs = Trajectories.AsParallel().Where(e => e[^1].e > EnergyThreshold).ToArray();
        var count = (double)BSEs.Length;

        labelBSEratio.Text = $"{100.0 * count / Trajectories.Length:f2} %";
        //labelBSEenergy.Text = $"{BSEs.Average(e => e[^1].e):f2} kev"; // 261105Cl 変更前
        labelBSEenergy.Text = count > 0 ? $"{BSEs.Average(e => e[^1].e):f2} keV" : "-"; // 261105Cl 変更 (監査 #35, G-23): BSE が 0 個なら平均は無い (旧: 例外)。単位は keV

        if (count == 0) // 261105Cl 追加 (監査 #35): BSE が 0 個なら下の 3 つの分布は描けないので空にする (方位分布は空のまま下で描く)
        {
            graphControlEnergyProfile.ClearProfile();
            graphControlDepthProfile.ClearProfile();
            graphControlDistance.ClearProfile();
        }

        //エネルギー分布を描画 ここから
        if (count > 0) // 261105Cl 追加 (監査 #35)
        {
            //var energies = BSEs.Select(e => energy - e[^1].e); // 261105Cl 変更前: 失ったエネルギー (E0 - E_escape) を数えていた
            var energies = BSEs.Select(e => e[^1].e); // 261105Cl 変更: 見出し・マニュアルどおり、脱出時にまだ持っているエネルギー (keV) を数える

            //double step = 0.1;//kev単位 // 261231Cl 変更前
            double step = Math.Min(0.1, energy - EnergyThreshold);//kev単位 // 261231Cl 変更: 入射エネルギーがしきい値に近いとき、ビンの上端が入射エネルギーを超えないように
            //double lower = 0, upper = energy - EnergyThreshold; // 261105Cl 変更前
            double lower = EnergyThreshold, upper = energy; // 261105Cl 変更: 脱出時のエネルギーはしきい値〜E0 (ビン数は従来と同じ)
            //int nBuckets = (int)((upper - lower) / step); // 261231Cl 変更前
            int nBuckets = Math.Max(1, (int)((upper - lower) / step)); // 261231Cl 変更: 入射エネルギーがしきい値に近いとき、0 個になって例外になっていた

            var hist = new MathNet.Numerics.Statistics.Histogram(energies, nBuckets, lower, lower + nBuckets * step);

            //var pts = ParallelEnumerable.Range(0, hist.BucketCount+1) // 261111Cl 変更前
            //    .Select(i => i== hist.BucketCount ? new PointD(energy + step / 2, 0) : new PointD((hist[i].UpperBound + hist[i].LowerBound) / 2, hist[i].Count / count));
            // 261111Cl 変更: AsOrdered の無い PLINQ では点の順序が保証されない (Profile の点列が x 順でなくなりうる)。逐次の Enumerable.Range にする
            var pts = Enumerable.Range(0, hist.BucketCount + 1)
                .Select(i => i == hist.BucketCount ? new PointD(energy + step / 2, 0) : new PointD((hist[i].UpperBound + hist[i].LowerBound) / 2, hist[i].Count / count));

            //var pts = new List<PointD>();
            //for (int i = 0; i < histogram.BucketCount; i++)
            //    pts.Add(new PointD((histogram[i].UpperBound + histogram[i].LowerBound) / 2, (double)histogram[i].Count / count));
            //pts.Add(new PointD(energy + step / 2, 0));

            graphControlEnergyProfile.ClearProfile();
            graphControlEnergyProfile.Profile = new Profile(pts);
            graphControlEnergyProfile.MaximalX = upper;
            //graphControlEnergyProfile.UpperX = upper*0.5; // 261105Cl 変更前 (損失の前半だけを表示していた)
            graphControlEnergyProfile.UpperX = upper; // 261105Cl 変更: 脱出時のエネルギーは E0 近くに集まるので 0〜E0 の全体を表示
            graphControlEnergyProfile.Draw();
        }
        //エネルギー分布を描画 ここまで

        //最大深さ分布　ここから
        if (count > 0) // 261105Cl 追加 (監査 #35)
        {
            //var depths = BSEs.Select(e1 => e1.Max(e2 => sinTilt * e2.p.Y - cosTilt * e2.p.Z)); // 261111Cl 変更前 (遅延評価のまま Max とヒストグラムで 2 回評価していた)
            //double lower = 0, upper = depths.Max();
            var depths = BSEs.Select(e1 => e1.Max(e2 => sinTilt * e2.p.Y - cosTilt * e2.p.Z)).ToArray(); // 261111Cl 変更: 1 回だけ評価する
            double lower = 0, upper = Enumerable.Max(depths); // 261111Cl 変更: 配列になったので、SimdLinq の Max (NaN の扱いが違う) でなく従来と同じ Enumerable.Max を明示
            //double step = (int)(upper * 100.0) / 400.0 / 50.0;//µm単位 // 261105Cl 変更前 (コメントの単位が誤り)
            double step = (int)(upper * 100.0) / 400.0 / 50.0;//nm単位 (軌跡の座標は nm) // 261105Cl 変更: コメントのみ
            int nBuckets = (int)((upper - lower) / step + 1);
            var hist = new MathNet.Numerics.Statistics.Histogram(depths, nBuckets, lower, lower + nBuckets * step);

            //var pts = ParallelEnumerable.Range(0, hist.BucketCount) // 261111Cl 変更前
            //    .Select(i => new PointD((hist[i].UpperBound + hist[i].LowerBound) / 2, hist[i].Count / count));
            var pts = Enumerable.Range(0, hist.BucketCount) // 261111Cl 変更: 順序を保証する (上のエネルギー分布と同じ理由)
                .Select(i => new PointD((hist[i].UpperBound + hist[i].LowerBound) / 2, hist[i].Count / count));

            //var pts = new List<PointD>();
            //for (int i = 0; i < histogram.BucketCount; i++)
            //    pts.Add(new PointD((histogram[i].UpperBound + histogram[i].LowerBound) / 2, (double)histogram[i].Count / count));

            graphControlDepthProfile.ClearProfile();
            graphControlDepthProfile.Profile = new Profile(pts);
            graphControlDepthProfile.UpperX = upper * 0.5;
            graphControlDepthProfile.Draw();

        }
        //ここまで

        //EBSDに寄与する電子深さ分布　ここから
        //{
        //    var depths = BSEs.Select(e => 1000 * (sinTilt * e[^2].p.Y - cosTilt * e[^2].p.Z));
        //    double lower = 0, upper = depths.Max();
        //    double step = (int)(upper * 100.0) / 100.0 / 50.0;//nm単位
        //    int nBuckets = (int)((upper - lower) / step + 1);
        //    var histogram = new MathNet.Numerics.Statistics.Histogram(depths, nBuckets, lower, lower + nBuckets * step);
        //    var pts = new List<PointD>();
        //    for (int i = 0; i < histogram.BucketCount; i++)
        //        pts.Add(new PointD((histogram[i].UpperBound + histogram[i].LowerBound) / 2, (double)histogram[i].Count / count));
        //    graphControlDepthEBSD.ClearProfile();
        //    graphControlDepthEBSD.Profile = new Profile(pts);
        //}
        //ここまで

        //表面に沿った方向の距離分布
        if (count > 0) // 261105Cl 追加 (監査 #35)
        {
            //var distances = BSEs.Select(e1 => e1.Max(e2 => // 261111Cl 変更前 (遅延評価のまま Max とヒストグラムで 2 回評価していた)
            //{
            //    var y = cosTilt * e2.p.Y + sinTilt * e2.p.Z;
            //    return Math.Sqrt(e2.p.X * e2.p.X + y * y);
            //}));
            //
            //double lower = 0, upper = distances.Max();
            var distances = BSEs.Select(e1 => e1.Max(e2 =>
            {
                var y = cosTilt * e2.p.Y + sinTilt * e2.p.Z;
                return Math.Sqrt(e2.p.X * e2.p.X + y * y);
            })).ToArray(); // 261111Cl 変更: 1 回だけ評価する

            double lower = 0, upper = Enumerable.Max(distances); // 261111Cl 変更: 従来と同じ Enumerable.Max を明示 (上の depths と同じ)
            //double step = (int)(upper * 100.0) / 100.0 / 50.0;//µm単位 // 261105Cl 変更前 (コメントの単位が誤り)
            double step = (int)(upper * 100.0) / 100.0 / 50.0;//nm単位 (軌跡の座標は nm) // 261105Cl 変更: コメントのみ
            int nBuckets = (int)((upper - lower) / step + 1);
            var hist = new MathNet.Numerics.Statistics.Histogram(distances, nBuckets, lower, lower + nBuckets * step);

            //var pts = ParallelEnumerable // 261111Cl 変更前
            //    .Range(0, hist.BucketCount)
            //    .Select(i => new PointD((hist[i].UpperBound + hist[i].LowerBound) / 2, hist[i].Count / count));
            var pts = Enumerable.Range(0, hist.BucketCount) // 261111Cl 変更: 順序を保証する (上のエネルギー分布と同じ理由)
                .Select(i => new PointD((hist[i].UpperBound + hist[i].LowerBound) / 2, hist[i].Count / count));

            //var pts = new List<PointD>();
            //for (int i = 0; i < histogram.BucketCount; i++)
            //    pts.Add(new PointD((histogram[i].UpperBound + histogram[i].LowerBound) / 2, (double)histogram[i].Count / count));
            
            graphControlDistance.ClearProfile();
            graphControlDistance.Profile = new Profile(pts);
        }
        //ここまで

        //ステレオネット描画
        if (radioButtonFrequency.Checked)
            poleFigureControl.DrawingMode = PoleFigureControl2.DrawingModeEnum.Histogram;
        else if (radioButtonAverageEnergy.Checked)
            poleFigureControl.DrawingMode = PoleFigureControl2.DrawingModeEnum.Average;
        else
            poleFigureControl.DrawingMode = PoleFigureControl2.DrawingModeEnum.Sigma;

        var rot = Matrix3d.CreateRotationX(tilt);

        //ステレオネット内にXYZ軸を描画
        if (checkBoxDrawAxesInStereonet.Checked)
            poleFigureControl.Circles = [
                // (Stereonet.ConvertVectorToSchmidt(new Vector3DBase(-1, 0,0)), 0.02, Color.OrangeRed, true, "+X"), // 260725Ch 変更前: PoleFigureControl2の旧X反転を補償
                (Stereonet.ConvertVectorToSchmidt(new Vector3DBase(1, 0,0)), 0.02, Color.OrangeRed, true, "+X"), // 260725Ch: FormStereonet準拠の+X=右へ
                (Stereonet.ConvertVectorToSchmidt((rot * new V3(0, -1, 0)).ToVector3DBase()), 0.02, Color.YellowGreen, true, "+Y"),
                (Stereonet.ConvertVectorToSchmidt((rot * new V3(0, 1, 0)).ToVector3DBase()), 0.02, Color.YellowGreen, true, "-Y"),
                (Stereonet.ConvertVectorToSchmidt((rot * new V3(0, 0, -1)).ToVector3DBase()), 0.02, Color.MediumPurple, true, "+Z"),
                (Stereonet.ConvertVectorToSchmidt((rot * new V3(0, 0, 1)).ToVector3DBase()), 0.02, Color.MediumPurple, true, "-Z")
                ];
        else
            poleFigureControl.Circles = [];

        poleFigureControl.Vectors = [.. BSEs.Select(e => new V4(rot * (e[^1].p - e[^2].p), e[^1].e))];
        //最大深さ分布を求めるためのテストコード
        // poleFigureControl.Vectors = BSEs.Select(e1 => new V4(rot.Mult(e1[^1].p - e1[^2].p), e1.Max(e2 => sinTilt * e2.p.Y - cosTilt * e2.p.Z))).ToArray();

        toolStripStatusLabel1.Text += $"   {StatusBarHelper.FormatElapsed(sw.Elapsed)} for graph drawing.";

    }
    #endregion

    #region OpenGLを用いて三次元の飛程を表示
    private void Draw3D()
    {
        sw.Restart();

        //double tilt = numericBoxSampleTilt.RadianValue, cosTilt = Math.Cos(tilt), sinTilt = Math.Sin(tilt); // 261105Cl 変更前
        //double energy = waveLengthControl.Energy; // 261105Cl 変更前
        double tilt = calcTilt, cosTilt = Math.Cos(tilt), sinTilt = Math.Sin(tilt); // 261105Cl 変更 (監査 G-11): 軌跡を計算したときの傾斜
        double energy = calcEnergy; // 261105Cl 変更 (監査 G-11): 軌跡を計算したときの入射エネルギー

        // 261230Cl 変更前
        //var list = new List<List<(V3 p, double e)>>();
        //for (int i = 0; i < Trajectories.Length && list.Count < numericBoxDrawNum.ValueInteger; i++)
        //{
        //    if (checkBoxDrawAbsorved.Checked || Trajectories[i][^1].e > EnergyThreshold)
        //        list.Add(Trajectories[i]);
        //}
        var list = Trajectories.Where(t => checkBoxDrawAbsorved.Checked || t[^1].e > EnergyThreshold).Take(numericBoxDrawNum.ValueInteger).ToList(); // 261230Cl 変更

        if (list.Count == 0) // 261105Cl 追加 (監査 #35): Simulate 前、または BSE が 0 個で吸収電子を描かない設定のときは何も描かない (旧: 下の Max() が空列で例外)
        {
            glControlTrajectory.DeleteAllObjects();
            glControlTrajectory.Refresh();
            return;
        }

        double maxLength = list.Max(e1 => e1.Max(e2 =>
        {
            var y = cosTilt * e2.p.Y + sinTilt * e2.p.Z;
            return Math.Sqrt(e2.p.X * e2.p.X + y * y);
        }));

        //ここから OpenGL描画
        List<GLObject> glObjects = [];
        int colorDiv = 16;//16段階で色を変化させていく
        foreach (var trajectory in CollectionsMarshal.AsSpan(list))
        {
            int start = 0, end = 0;
            //var mat = new Material(Color4.Black); // 261230Cl 変更前: ループの中で必ず入れ直すので、この値は使われない
            for (int j = colorDiv; j >= 1 && end < trajectory.Count; j--)
            {
                // 261230Cl 変更前
                //if (trajectory[^1].e > EnergyThreshold)
                //    mat = new Material(new Color4(255, (byte)(255 * (colorDiv - j) / colorDiv), (byte)(255 * (colorDiv - j) / colorDiv), (byte)(255 * j / colorDiv)));
                //else
                //    mat = new Material(new Color4((byte)(255 * (colorDiv - j) / colorDiv), (byte)(255 * (colorDiv - j) / colorDiv), 255, (byte)(255 * j / colorDiv)));
                byte fade = (byte)(255 * (colorDiv - j) / colorDiv), alpha = (byte)(255 * j / colorDiv); // 261230Cl 変更
                var mat = new Material(trajectory[^1].e > EnergyThreshold ? new Color4(255, fade, fade, alpha) : new Color4(fade, fade, 255, alpha)); // 261230Cl 変更: 脱出した電子は赤、吸収された電子は青
                end = trajectory.FindIndex(t => t.e < (double)(j - 1) / colorDiv * energy);
                if (end == -1)
                    end = trajectory.Count;
                glObjects.Add(new Lines([.. trajectory[start..end].Select(e => e.p)], 1f, mat));

                start = end - 1;
            }


            if (checkBoxDrawPathAfterEscape.Checked && trajectory[^1].e > EnergyThreshold && trajectory.Count> 1)
            {
                //var r = trajectory[^2].e / waveLengthControl.Energy; // 261105Cl 変更前
                var r = trajectory[^2].e / energy; // 261105Cl 変更 (監査 G-11): 計算したときの入射エネルギーで割る
                var v = (trajectory[^1].p - trajectory[^2].p).Normalized() * r * maxLength / 2;
                var matBackScattered = new Material(new Color4(255, (byte)(128 * (1 - r) + 127), (byte)(255 * (1 - r)), (byte)(200 * r)));
                glObjects.Add(new Lines([trajectory[^2].p, trajectory[^2].p + v], 1f, matBackScattered));
            }
        }

        var scaleStep = maxLength switch { < 1_000 => 10, < 5_000 => 50, < 10_000 => 100, < 50_000 => 500, < 100_000 => 1_000, _ => 5000 };
        var limit = (int)(maxLength / scaleStep + 1);
        if (checkBoxDrawGuidCircles.Checked)
        {
            // var circleArray = ValueEnumerable.Range(0, 361) // 261111Cl 変更前
            var circleArray = Enumerable.Range(0, 361) // 261111Cl 変更: ZLinq を外したので標準 LINQ
                .Select(e => new V3(Math.Cos(e / 180.0 * Math.PI), Math.Sin(e / 180.0 * Math.PI) * cosTilt, Math.Sin(e / 180.0 * Math.PI) * sinTilt));
            for (int i = 1; i <= limit; i++)
            {
                glObjects.Add(new Lines(circleArray.Select(e => e * i * scaleStep).ToArray(), i % 5 == 0 ? 2f : 1f, new Material(Color4.LightGray)));
                if (i % 10 == 0)
                {
                    // 261230Cl 変更前
                    //if(maxLength<1000)
                    //    glObjects.Add(new TextObject($"{i * scaleStep:0.0} nm", 10f, new V3(0, cosTilt, sinTilt) * i * scaleStep, 1000, true, new Material(Color4.Black), glControlTrajectory));
                    //else
                    //    glObjects.Add(new TextObject($"{i * scaleStep/1000.0:0.0} μm", 10f, new V3(0, cosTilt, sinTilt) * i * scaleStep, 1000, true, new Material(Color4.Black), glControlTrajectory));
                    var label = maxLength < 1000 ? $"{i * scaleStep:0.0} nm" : $"{i * scaleStep / 1000.0:0.0} μm"; // 261230Cl 変更
                    glObjects.Add(new TextObject(label, 10f, new V3(0, cosTilt, sinTilt) * i * scaleStep, 1000, true, new Material(Color4.Black), glControlTrajectory));
                }
            }
        }

        if (checkBoxDrawAxes.Checked)
        {
            var len = limit * scaleStep * 0.5;
            //X軸
            glObjects.Add(new Lines([new V3(0, 0, 0), new V3(len, 0, 0)], 3f, new Material(Color4.OrangeRed)));
            glObjects.Add(new TextObject("+X", 10f, new V3(len, 0, 0), 1000, true, new Material(Color4.OrangeRed), glControlTrajectory));

            //Y軸
            glObjects.Add(new Lines([new V3(0, 0, 0), new V3(0, -len, 0)], 3f, new Material(Color4.YellowGreen)));
            glObjects.Add(new TextObject("+Y", 10f, new V3(0, -len, 0), 1000, true, new Material(Color4.YellowGreen), glControlTrajectory));

            //Z軸 = beam
            glObjects.Add(new Lines([new V3(0, 0, 0), new V3(0, 0, -len)], 3f, new Material(Color4.MediumPurple)));
            glObjects.Add(new TextObject("+Z (=beam)", 10f, new V3(0, 0, -len), 1000, true, new Material(Color4.MediumPurple), glControlTrajectory));
        }

        glControlTrajectory.ProjWidth = maxLength * 2.05;
        glControlTrajectory.DeleteAllObjects();
        glControlTrajectory.AddObjects(glObjects);
        glControlTrajectory.Refresh();
        //OpenGLここまで

        toolStripStatusLabel1.Text += $"   {StatusBarHelper.FormatElapsed(sw.Elapsed)} for 3D drawing.";

    }
    #endregion

    #region イベント処理
    private void checkBoxDrawAxes_CheckedChanged(object sender, EventArgs e) => Draw3D();
    private void checkBoxDrawAxesInStereonet_CheckedChanged(object sender, EventArgs e) => DrawStatistics();

    private void radioButtonFrequency_CheckedChanged(object sender, EventArgs e)
    {
        if (sender is RadioButton radioButton && radioButton.Checked)
            DrawStatistics();
    }
    #endregion
}

