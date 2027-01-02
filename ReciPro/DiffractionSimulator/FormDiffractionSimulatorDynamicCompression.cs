using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace ReciPro;

public partial class FormDiffractionSimulatorDynamicCompression : FormBase
{
    public FormDiffractionSimulator FormDiffractionSimulator;
    public Crystal OriginalCrystal = null;

    public CrystalControl CrystalControl;
    public Crystal Crystal;

    private Dictionary<double, Profile> Profiles;

    //260801Cl 変更: HelpPage を設定 (未設定だと F1 がマニュアルのトップページを開いてしまう)。旧: => InitializeComponent();
    public FormDiffractionSimulatorDynamicCompression()
    {
        InitializeComponent();
        HelpPage = "7-diffraction-simulator";
    }

    private void FormDiffractionSimulatorDynamicCompression_Load(object sender, EventArgs e) => CrystalControl = FormDiffractionSimulator.formMain.crystalControl;

    // 261230Cl 変更前: 貼り付けのボタンは画面に無く、どこからも呼ばれていない
    ///// <summary>Pasteボタンを押したときの動作</summary>
    //private void buttonPaste_Click(object sender, EventArgs e)
    //{
    //    //260717Cl 変更: Clipboard.GetDataObject() の二重呼び出しを一次受け (null 応答にも防御)
    //    if (Clipboard.GetDataObject() is { } dataObj && dataObj.GetDataPresent(typeof(string)))
    //    {
    //        try
    //        {
    //            graphControl.Profile = new Profile();
    //            graphControl.VerticalLines = null;
    //
    //            var str1 = (string)dataObj.GetData(typeof(string));
    //
    //            var str2 = str1.Split(new[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);
    //
    //            var profile = new Profile();
    //            for (int i = 0; i < str2.Length; i++)
    //            {
    //                var str3 = str2[i].Split(new[] { '\t' });
    //                profile.Pt.Add(new Crystallography.PointD(Convert.ToDouble(str3[0]), Convert.ToDouble(str3[1])));
    //            }
    //            graphControl.VerticalLines = new PointD[] { new PointD(trackBarAdvancedFront.Value, double.NaN), new PointD(trackBarAdvancedBack.Value, double.NaN) };
    //
    //            graphControl.Profile = profile;
    //
    //            trackBarAdvancedFront.Minimum = profile.Pt[0].X;
    //            trackBarAdvancedBack.Minimum = profile.Pt[0].X;
    //            trackBarAdvancedFront.Maximum = profile.Pt[^1].X;
    //            trackBarAdvancedBack.Maximum = profile.Pt[^1].X;
    //        }
    //        catch
    //        {
    //            return;
    //        }
    //    }
    //}

    private bool skipEvent = false;

    private bool trackBarAdvancedBack_ValueChanged(object sender, double value)
    {
        if (skipEvent)
            return true;

        if (graphControl.Profile != null && graphControl.Profile.Pt.Count > 2)
        {
            skipEvent = true;

            graphControl.VerticalLines = new PointD[] { new PointD(trackBarAdvancedFront.Value, double.NaN), new PointD(trackBarAdvancedBack.Value, double.NaN) };
            graphControl.Draw();
            skipEvent = false;
        }

        return true;
    }

    private void graphControl1_LinePositionChanged()
    {
        if (skipEvent) return;

        skipEvent = true;
        trackBarAdvancedFront.Value = graphControl.VerticalLines[0].X;
        trackBarAdvancedBack.Value = graphControl.VerticalLines[1].X;
        skipEvent = false;
    }

    /// <summary>261105Cl 追加: P1 に展開した原子の、変形前 (OriginalCrystal の格子) の温度因子。execute で格子を変えるたびに、ここから Deform する</summary>
    private readonly List<DiffuseScatteringFactor> unstrainedDsf = [];

    public void SetCrystal()
    {
        CrystalControl.GenerateFromInterface();
        OriginalCrystal = Deep.Copy(CrystalControl.Crystal);
        OriginalCrystal.SetAxis();
        // 261105Cl 追加: Deep.Copy (XML) は等価位置 (Atoms.Atom、XmlIgnore) を持たないので作り直す。以前は下の P1 展開の原子が 0 個で、
        // 動的圧縮の計算に原子が無かった (tools/AdpCheck deepcopy で 8 → 0 を確認)
        foreach (var a in OriginalCrystal.Atoms)
            a.ResetSymmetry(OriginalCrystal.SymmetrySeriesNumber);
        var cell = OriginalCrystal.CellValue;

        CrystalControl.SymmetrySeriesNumber = 1;
        CrystalControl.Crystal.Atoms = Array.Empty<Atoms>();
        unstrainedDsf.Clear();
        for (int i = 0; i < OriginalCrystal.Atoms.Length; i++)
            for (int j = 0; j < OriginalCrystal.Atoms[i].Atom.Length; j++)
            {
                var atom = Deep.Copy(OriginalCrystal.Atoms[i]);
                atom.X = OriginalCrystal.Atoms[i].Atom[j].X;
                atom.Y = OriginalCrystal.Atoms[i].Atom[j].Y;
                atom.Z = OriginalCrystal.Atoms[i].Atom[j].Z;
                // 261105Cl 追加: 異方性の温度因子も、この等価位置を作った対称操作の回転部分 R で回す (β' = R β Rᵀ。CrystalControl.toSuperStructure と同じ)
                var op = OriginalCrystal.Atoms[i].Atom[j].Operation;
                (double X, double Y, double Z)[] cols = [op.ApplyMatrix(1, 0, 0), op.ApplyMatrix(0, 1, 0), op.ApplyMatrix(0, 0, 1)];
                var m = new double[3, 3];
                for (int k = 0; k < 3; k++)
                    (m[0, k], m[1, k], m[2, k]) = cols[k];
                atom.Dsf = OriginalCrystal.Atoms[i].Dsf?.Transform(m, cell, cell);
                unstrainedDsf.Add(atom.Dsf);
                CrystalControl.Crystal.AddAtoms(atom);
            }
        CrystalControl.SetToInterface();
    }

    public void RevertCrystal()
    {
        CrystalControl.Crystal = OriginalCrystal;

        CrystalControl.SetToInterface();
        FormDiffractionSimulator.SetVector();
        FormDiffractionSimulator.Draw();
    }

    private readonly Stopwatch sw = new();

    private void buttonSimulate_Click(object sender, EventArgs e)
    {
        if (graphControl.Profile == null)
            return;
        setParameter();
        var main = FormDiffractionSimulator.formMain; // 270102Cl 追加
        int selected = main.SelectedCrystalIndex; // 270102Cl 追加
        //まず、初期状態の結晶の軸ベクトルなどをセット
        SetCrystal();

        int count = checkBoxOmegaStep.Checked ? numericBoxOmegaTimes.ValueInteger : 1;
        var initialRot = new Matrix3D(FormDiffractionSimulator.formMain.Crystal.RotationMatrix);
        var path = (folderBrowserDialog.SelectedPath.Length == 0 ? "" : folderBrowserDialog.SelectedPath + "\\") + textBoxFileName.Text;
        sw.Restart();

        //for (int i = 0; i < count; i++) // 261105Cl 変更前: 途中の例外 (画像・保存先の書き込みの失敗など) で抜けると、主窓の結晶が P1 に展開したまま、描画も止まったままだった
        //{
        //    ...
        //}
        //FormDiffractionSimulator.formMain.Crystal.RotationMatrix = initialRot;
        //
        //RevertCrystal();
        //toolStripStatusLabel1.Text = "Elapsed time: " + (sw.ElapsedMilliseconds / 1000.0).ToString("f1") + " s, Completed!";
        // 261105Cl 変更 (監査 D14): 例外でも結晶・方位・描画を必ず元に戻し、理由をステータスバーに出す
        trackBarAdvancedTime.Enabled = AllowDrop = false; // 261231Cl 追加: 計算の途中でプロファイルを替えると、Ω の段ごとに違うものを計算し、進捗も合わなくなる
        Form[] others = [.. Application.OpenForms.Cast<Form>().Where(f => f != this && f.Enabled)]; // 270102Cl 追加: 主画面・回折の画面・Spot ID・データベースなど
        setInputs(false); // 270102Cl 追加
        buttonSimulate.Enabled = false; // 261231Cl 追加: 計算の途中の Application.DoEvents でもう一度始まると、圧縮した途中の結晶が元の結晶として控えられ、元に戻らなくなる
        toolStripProgressBar.Value = 0; // 261231Cl 追加 (execute から移した): 進捗は Ω の全段の通し
        try
        {
            for (int i = 0; i < count; i++)
            {
                var filename = "";
                if (checkBoxSaveSimulatedPattern.Checked)
                    filename = count == 1 ? path + ".tif" : path + "(omega=" + (numericBoxOmegaStep.Value * i).ToString() + ").tif";

                FormDiffractionSimulator.formMain.Crystal.RotationMatrix = Matrix3D.Rot(new Vector3DBase(1, 0, 0), numericBoxOmegaStep.RadianValue * i) * initialRot;
                //execute(filename); // 261231Cl 変更前
                execute(filename, count); // 261231Cl 変更
            }
            toolStripStatusLabel1.Text = "Elapsed time: " + (sw.ElapsedMilliseconds / 1000.0).ToString("f1") + " s, Completed!";
        }
        catch (Exception ex)
        {
            toolStripStatusLabel1.Text = "Elapsed time: " + (sw.ElapsedMilliseconds / 1000.0).ToString("f1") + " s, Failed: " + ex.Message;
        }
        finally
        {
            // 270102Cl 変更: 欄とほかの画面を先に戻す (下の復元・描画で例外が出ても、使えないまま残さない)
            buttonSimulate.Enabled = trackBarAdvancedTime.Enabled = AllowDrop = true; // 261231Cl 追加
            setInputs(true); // 270102Cl 追加
            //FormDiffractionSimulator.formMain.Crystal.RotationMatrix = initialRot; // 270102Cl 変更前: 途中で結晶が替わっていると、その結晶の方位を書き換えた
            if (main.SelectedCrystalIndex != selected && selected < main.CrystalCount) main.SelectedCrystalIndex = selected; // 270102Cl 追加: 一覧の選択も戻す (ずれたままだと「置換」で別の行を上書きする)
            OriginalCrystal.RotationMatrix = initialRot; // 270102Cl 変更
            RevertCrystal();
            FormDiffractionSimulator.SkipDrawing = FormDiffractionSimulator.formMain.SkipDrawing = false;
        }

        // 270102Cl 追加: 層ごとの Application.DoEvents の間に条件 (回折の画面の線源も) を変えると、前後の条件の強度が 1 枚の像に足されていた。ほかの画面で別の結晶を選ぶと、その結晶を変形して計算を続けていた
        void setInputs(bool enabled)
        {
            groupBoxSampleParameters.Enabled = groupBoxCompressionModel.Enabled = groupBoxOutputParameters.Enabled = graphControl.Enabled
                = trackBarAdvancedFront.Enabled = trackBarAdvancedBack.Enabled = enabled;
            foreach (var form in others) form.Enabled = enabled;
        }
    }

    //private void execute(string filename = "") // 261231Cl 変更前のシグネチャ
    private void execute(string filename = "", int count = 1) // 261231Cl 変更: count = 進捗に使う Ω の段数 (始めたときのもの。計算中に画面で変えても合うように)
    {
        var n = 0;
        var initialRot = new Matrix3D(FormDiffractionSimulator.formMain.Crystal.RotationMatrix);
        var originalAxes = new Matrix3D(OriginalCrystal.A_Axis * 10, OriginalCrystal.B_Axis * 10, OriginalCrystal.C_Axis * 10);

        //データ数を減らす
        var numMax = 4;
        var ptTemp = graphControl.Profile.Pt;
        var pt = new List<PointD>();
        for (int i = 0; i < ptTemp.Count; i += numMax)
        {
            var num = Math.Min(numMax, ptTemp.Count - i);
            var p = new PointD();
            for (int j = i; j < i + num; j++)
                p += ptTemp[j];
            pt.Add(p / num);
        }

        //var pt = graphControl.Profile.Pt;

        var states = new List<(double depth, double pressure, double thickness)>();
        for (int i = 0; i < pt.Count - 1; i++)
            states.Add(((pt[i].X + pt[i + 1].X) / 2, (pt[i].Y + pt[i + 1].Y) / 2, pt[i + 1].X - pt[i].X));

        //int count = checkBoxOmegaStep.Checked ? numericBoxOmegaTimes.ValueInteger : 1; // 261231Cl 変更前
        toolStripProgressBar.Maximum = states.Count * count;
        //toolStripProgressBar.Value = 0; // 261231Cl 変更前: Ω の段ごとに 0 へ戻り、残り時間も大きすぎた


        //無回転の時の圧縮面の法線ベクトル
        int cH = numericBoxShockedPlaneH.ValueInteger, cK = numericBoxShockedPlaneK.ValueInteger, cL = numericBoxShockedPlaneL.ValueInteger;
        var compressedPlane = (cH * OriginalCrystal.A_Star + cK * OriginalCrystal.B_Star + cL * OriginalCrystal.C_Star).Normarize();
        //無回転の時の圧縮面の法線ベクトルを(1,0,0)方向に向ける回転行列 (261230Cl 訂正)
        var m1 = Matrix3D.Rot(Vector3DBase.VectorProduct(compressedPlane, new Vector3DBase(1, 0, 0)), Math.Acos(compressedPlane.X));
        // 261230Cl 変更前: v1・v2 はこの後どこでも使われていない
        ////無回転時の圧縮面と平行なベクトル
        //(int h, int k, int l, Vector3DBase vec) v1 = (-cK, cH, 0, (-cK * OriginalCrystal.A_Axis + cH * OriginalCrystal.B_Axis).Normarize());
        //(int h, int k, int l, Vector3DBase vec) v2 = (0, -cL, cK, (-cL * OriginalCrystal.B_Axis + cK * OriginalCrystal.C_Axis).Normarize());
        //if (v1.vec.Length2 < 0.1)
        //    v1 = (-cL, 0, cH, (-cL * OriginalCrystal.A_Axis + cH * OriginalCrystal.C_Axis).Normarize());
        //if (v2.vec.Length2 < 0.1)
        //    v2 = (-cL, 0, cH, (-cL * OriginalCrystal.A_Axis + cH * OriginalCrystal.C_Axis).Normarize());

        //回転状態の圧縮面の法線ベクトル
        var shockDirection = initialRot * compressedPlane;

        //無回転の時のスリップ面の法線ベクトル
        var slipPlane = (numericBoxSlipPlaneH.Value * OriginalCrystal.A_Star + numericBoxSlipPlaneK.Value * OriginalCrystal.B_Star + numericBoxSlipPlaneL.Value * OriginalCrystal.C_Star).Normarize();
        //回転時のスリップ面と圧縮面の外積ベクトル
        var rotationAxis2019 = Vector3DBase.AngleBetVectors(slipPlane, compressedPlane) < Math.PI / 2 ?
            initialRot * Vector3DBase.VectorProduct(slipPlane, compressedPlane) :
            initialRot * Vector3DBase.VectorProduct(compressedPlane, slipPlane);
        // 261231Cl 追加 (作者の決定): 外積の長さは sin(面の間の角) なので、下の Acos に渡す前に単位ベクトルにする。スリップ面が圧縮面に平行 (長さ 0) のときは軸が決まらず、以前と同じく (0,0,1) のまわり
        rotationAxis2019 = rotationAxis2019.Length2 > 1E-20 ? rotationAxis2019.Normarize() : new Vector3DBase(0, 0, 1);
        //(0,0,1)方向をrotationAxis2019に向ける回転行列 (261230Cl 訂正)
        //var m2 = Matrix3D.Rot(Vector3DBase.VectorProduct(new Vector3DBase(0, 0, 1), rotationAxis2019), Math.Acos(rotationAxis2019.Z)); // 261231Cl 変更前: ちょうど (0,0,−1) のとき、外積が 0 で回らなかった
        // 261231Cl 変更: (0,0,±1) のときは X 軸のまわりに回す
        var m2 = Matrix3D.Rot(rotationAxis2019.X == 0 && rotationAxis2019.Y == 0 ? new Vector3DBase(1, 0, 0) : Vector3DBase.VectorProduct(new Vector3DBase(0, 0, 1), rotationAxis2019), Math.Acos(Math.Clamp(rotationAxis2019.Z, -1, 1)));

        //2018モデル。結晶は圧縮軸に垂直な方向を回転軸として回転すると仮定。その回転軸のリストを設定
        List<Vector3DBase> rotationAxes2018 = new List<Vector3DBase>();
        var div1 = numericBoxDivisionOfRotationAxis.ValueInteger;//回転軸を分割する数
        var initialNormalDirection = Math.Abs(shockDirection.Z) < 0.5 ? new Vector3DBase(shockDirection.Y, -shockDirection.X, 0) : new Vector3DBase(0, -shockDirection.Z, shockDirection.Y);
        for (int rot = 0; rot < div1; rot++)
            rotationAxes2018.Add(Matrix3D.Rot(shockDirection, 2 * Math.PI * rot / div1) * initialNormalDirection);

        var div2 = numericBoxDivisionOfRotationAngle.ValueInteger;//回転量を分割する数

        double front = graphControl.VerticalLines[0].X, back = graphControl.VerticalLines[1].X;
        double omegaC = numericBoxCompressedOmega.RadianValue, sigmaOmegaC = numericBoxCompressedOmegaSigma.RadianValue;
        double omegaR = numericBoxReleasedOmega.RadianValue, sigmaOmegaR = numericBoxReleasedOmegaSigma.RadianValue;
        double thetaC_A = numericBoxCompressedThetaA.RadianValue, thetaC_B = numericBoxCompressedThetaB.RadianValue;
        double thetaR_A = numericBoxReleasedThetaA.RadianValue, thetaR_B = numericBoxReleasedThetaB.RadianValue;
        var absorption = 1.0;
        //var compiledImage = new double[FormDiffractionSimulator.FormDiffractionSimulatorGeometry.DetectorWidth * FormDiffractionSimulator.FormDiffractionSimulatorGeometry.DetectorHeight]; // 270102Cl 変更前
        var compiledImage = new double[fdsg.DetectorWidth * fdsg.DetectorHeight]; // 270102Cl 変更
        var spots = new List<SpotInformation>();
        //long beforeSec = 0; // 261231Cl 変更前
        long beforeSec = sw.ElapsedMilliseconds; // 261231Cl 変更: sw は Ω の全段の通しなので、この段の始まりから数える
        //メインループ開始
        for (int i = 0; i < states.Count; i++)
        {
            FormDiffractionSimulator.SkipDrawing = FormDiffractionSimulator.formMain.SkipDrawing = checkBoxSkipDrawing.Checked;
            var rotationList = new List<(Matrix3D rot, double weight)>();

            if (states[i].depth < front)//Uncompressedの時
                rotationList.Add((Matrix3D.IdentityMatrix, 1));
            else
            {
                var time1 = states[i].depth < back ? (states[i].depth - front) / numericBoxUp.Value : (back - front) / numericBoxUp.Value;
                var time2 = states[i].depth < back ? 0.0 : (states[i].depth - back) / numericBoxUr.Value;
                var omega = omegaC * time1 + omegaR * time2;
                var range = 2.0;

                if (radioButton2018Model.Checked)//2018モデルの時
                {
                    var sigmaOmega = Math.Sqrt(time1 * sigmaOmegaC * time1 * sigmaOmegaC + time2 * sigmaOmegaR * time2 * sigmaOmegaR);

                    double start = Math.Max(0, omega - range * sigmaOmega), end = omega + range * sigmaOmega, step = (end - start) / div2;
                    var rotationAngles = new List<PointD>();
                    //for (var speed = start; speed <= end + step / 2; speed += step) // 261105Cl 変更前
                    //    rotationAngles.Add(new PointD(speed, Math.Exp(-(speed - omega) * (speed - omega) / 2 / sigmaOmega / sigmaOmega)));
                    // 261105Cl 変更 (監査 #33): σ_ω = 0 (入力が 0、または圧縮面ちょうどの層で time = 0) だと step = 0 でこのループが終わらず UI が固まっていた。
                    //   幅が 0 なら回転角は ω の 1 点 (重み 1)。分割数 0 (step = ∞) も同じく 1 点にする (∞ を足してもループが終わらない)
                    if (step > 0 && double.IsFinite(step))
                        for (var speed = start; speed <= end + step / 2; speed += step)
                            rotationAngles.Add(new PointD(speed, Math.Exp(-(speed - omega) * (speed - omega) / 2 / sigmaOmega / sigmaOmega)));
                    else
                        rotationAngles.Add(new PointD(omega, 1));
                    foreach (var axis in rotationAxes2018)
                        foreach (var angle in rotationAngles)
                            rotationList.Add((Matrix3D.Rot(axis, angle.X), angle.Y));
                }
                else//2019モデルの時
                {
                    //double sigmaTheta = states[i].depth < back ? thetaC_A + thetaC_B * time1 : thetaC_A * time1 + thetaR_A + thetaR_B * time2, sigmaTheta2 = sigmaTheta * sigmaTheta; // 261231Cl 変更前
                    // 261231Cl 変更 (作者の決定): 解放域の σ_θ は、圧縮域の a + b·t と解放域の a + b·t の和
                    double sigmaTheta = thetaC_A + thetaC_B * time1 + (states[i].depth < back ? 0 : thetaR_A + thetaR_B * time2), sigmaTheta2 = sigmaTheta * sigmaTheta;
                    double sigmaOmega = sigmaOmegaC * time1 + sigmaOmegaR * time2, sigmaOmega2 = sigmaOmega * sigmaOmega;

                    double stepTheta = (range * sigmaTheta) / ((int)Math.Sqrt(div1) + 1);
                    double startR = Math.Max(0, omega - range * sigmaOmega), endR = omega + range * sigmaOmega, stepR = (endR - startR) / div2;
                    double stepPhi = (2 * Math.PI) / ((int)Math.Sqrt(div1) + 1);
                    //if (stepTheta == 0) // 261105Cl 変更前
                    //    stepTheta = double.PositiveInfinity;
                    //if (stepR == 0)
                    //    stepR = double.PositiveInfinity;
                    //
                    //for (var theta = stepTheta / 2; theta <= range * sigmaTheta; theta += stepTheta)
                    //    for (var phi = 0.0; phi < 2 * Math.PI; phi += stepPhi)
                    //        for (var r = startR; r <= endR; r += stepR)
                    //        {
                    //            var v = new Vector3DBase(Math.Sin(theta) * Math.Cos(phi), Math.Sin(theta) * Math.Sin(phi), Math.Cos(theta));
                    //            rotationList.Add((Matrix3D.Rot(m2 * v, r), Math.Exp(-(r - omega) * (r - omega) / 2 / sigmaOmega2 - theta * theta / 2 / sigmaTheta2) * r * r * Math.Sin(theta)));
                    //        }
                    // 261105Cl 変更 (監査 #33 と同じ σ = 0 の扱い): 重み exp(−(r−ω)²/2σ_ω²)·r² × exp(−θ²/2σ_θ²)·sinθ は r と θ で分かれるので、別々に標本化する。
                    //   以前は σ_θ = 0 で θ の点が 1 つもできずこの層が黙って抜け落ち、σ_ω = 0 で重みが 0/0 = NaN になって像全体が NaN だった。
                    //   幅が 0 (または分割数 0) の側は、その極限どおり 1 点 (θ = 0 / r = ω、重み 1) にする
                    var thetaSamples = new List<(double Theta, double Weight)>();
                    if (stepTheta > 0 && double.IsFinite(stepTheta))
                        for (var theta = stepTheta / 2; theta <= range * sigmaTheta; theta += stepTheta)
                            thetaSamples.Add((theta, Math.Exp(-theta * theta / 2 / sigmaTheta2) * Math.Sin(theta)));
                    else
                        thetaSamples.Add((0, 1));
                    var rSamples = new List<(double R, double Weight)>();
                    if (stepR > 0 && double.IsFinite(stepR))
                        for (var r = startR; r <= endR; r += stepR)
                            rSamples.Add((r, Math.Exp(-(r - omega) * (r - omega) / 2 / sigmaOmega2) * r * r));
                    else
                        rSamples.Add((omega, 1));

                    foreach (var (theta, wTheta) in thetaSamples)
                        for (var phi = 0.0; phi < 2 * Math.PI; phi += theta == 0 ? 2 * Math.PI : stepPhi) // θ = 0 では φ によらず同じ軸なので 1 回
                            foreach (var (r, wR) in rSamples)
                            {
                                var v = new Vector3DBase(Math.Sin(theta) * Math.Cos(phi), Math.Sin(theta) * Math.Sin(phi), Math.Cos(theta));
                                rotationList.Add((Matrix3D.Rot(m2 * v, r), wTheta * wR));
                            }
                }
            }
            var sum = rotationList.Sum(r => r.weight);
            for (int k = 0; k < rotationList.Count; k++)//260717Cl 変更: Select+ToList の再構築を in-place 正規化に
                rotationList[k] = (rotationList[k].rot, rotationList[k].weight / sum);

            //ここから、圧縮による格子定数の変化
            Matrix3D newAxes = originalAxes;
            if (states[i].depth >= front)
            {
                var volume = EOS.InverseThirdBirchMurnaghan(numericBoxEOS_K0.Value, numericBoxEOS_Kprime.Value, states[i].pressure * 100);
                if ((states[i].depth < back && radioButtonCompressedUniaxial.Checked) || (states[i].depth >= back && radioButtonReleasedUniaxial.Checked))
                    newAxes = m1.Inverse() * new Matrix3D(1 / volume, 0, 0, 0, 1, 0, 0, 0, 1) * m1 * originalAxes;
                else
                    newAxes = new Matrix3D(Math.Pow(1 / volume, 1.0 / 3.0), 0, 0, 0, Math.Pow(1 / volume, 1.0 / 3.0), 0, 0, 0, Math.Pow(1 / volume, 1.0 / 3.0)) * originalAxes;
            }
            var a = new Vector3DBase(newAxes.E11, newAxes.E21, newAxes.E31);
            var b = new Vector3DBase(newAxes.E12, newAxes.E22, newAxes.E32);
            var c = new Vector3DBase(newAxes.E13, newAxes.E23, newAxes.E33);
            FormDiffractionSimulator.SkipDrawing = FormDiffractionSimulator.formMain.SkipDrawing = true;
            //CrystalControl.CellConstants = (a.Length, b.Length, c.Length, Vector3DBase.AngleBetVectors(b, c), Vector3DBase.AngleBetVectors(c, a), Vector3DBase.AngleBetVectors(a, b)); // 261105Cl 変更前
            // 261105Cl 変更: (1) newAxes は Å なので nm にして渡す (CellConstants は nm)。
            // (2) CellConstants の setter はイベントを出さず結晶を作り直さないので、GenerateFromInterface で作り直す。以前は結晶が元の格子のままで、
            //     下の corrRot (= newAxes·旧軸⁻¹ = 実空間の変形 F) を逆格子ベクトルに掛けていた (正しくは F⁻ᵀ。圧縮で d が縮むはずが逆に伸びる)。
            //     作り直すと corrRot は新しい格子の標準の向きを newAxes の向きに合わせる回転だけになり、g は新しい格子から計算される。
            // (3) 温度因子は揺れの大きさ (Å²) を保つ (DiffuseScatteringFactor.Deform、作者の方針 2026-11-05)。原子表の原子 (= 今の結晶の原子) に先に入れておくと、
            //     GenerateFromInterface がそれを複製して新しい結晶を作る
            var newCell = (a.Length / 10, b.Length / 10, c.Length / 10, Vector3DBase.AngleBetVectors(b, c), Vector3DBase.AngleBetVectors(c, a), Vector3DBase.AngleBetVectors(a, b));
            // 261130Cl 変更前 (6 行。今の結晶の原子 (= 原子表の原子) に変形した B を入れてから作り直していた。古い結晶を持つ画面に「旧格子と新しい B」が見えた)
            //var tableAtoms = CrystalControl.Crystal.Atoms;
            //if (tableAtoms.Length == unstrainedDsf.Count)
            //    for (int k = 0; k < tableAtoms.Length; k++)
            //        tableAtoms[k].Dsf = unstrainedDsf[k]?.Deform(OriginalCrystal.CellValue, newCell);
            //CrystalControl.CellConstants = newCell;
            //CrystalControl.GenerateFromInterface();
            // 261130Cl 変更 (コード 8、codex2 第 15・16 回の中): 公開済みの結晶の原子は書き換えず、作り直しで複製した原子にだけ変形した B を入れる
            var deformDsf = CrystalControl.Crystal.Atoms.Length == unstrainedDsf.Count
                ? (Action<Atoms, int>)((atom, k) => { if (k < unstrainedDsf.Count) atom.Dsf = unstrainedDsf[k]?.Deform(OriginalCrystal.CellValue, newCell); })
                : null;
            CrystalControl.CellConstants = newCell;
            CrystalControl.GenerateFromInterface(deformDsf);
            var deformed = CrystalControl.Crystal; // 270102Cl 追加

            var corrRot = newAxes * new Matrix3D(CrystalControl.Crystal.A_Axis * 10, CrystalControl.Crystal.B_Axis * 10, CrystalControl.Crystal.C_Axis * 10).Inverse();

            // ここまで

            //候補となるgの絞り込み
            //FormDiffractionSimulator.SetVector(true); // 270102Cl 変更前: 回折の画面に見えている範囲の反射だけで計算し (検出器のほうが広いと外側が抜け、拡大率で像が変わる)、斑点も菊池線も表示していないと、反射が 1 つも無かった
            FormDiffractionSimulator.SetVector(true, detectorMinD); // 270102Cl 変更: 検出器に届く反射を全部使う
            // 270102Cl 変更前: 揺動の前の方位で検出器に入る反射だけを残していたので、揺動で検出器に入ってくる反射が抜けていた
            //List<Vector3D> gVector = new List<Vector3D>();
            //foreach (var g in FormDiffractionSimulator.formMain.Crystal.VectorOfG.Where(g => g.Flag1 && g.RelativeIntensity > 1E-6))
            //{
            //    var vec = initialRot * corrRot * g;
            //    vec.Y = -vec.Y; vec.Z = -vec.Z;//ここでベクトルのY,Zの符号を反転
                //if (-sinTau * vec.Y + cosTau * (vec.Z + ewaldRadius) > 0)//(vec.X, vec.Y, vec.Z + EwaldRadius) と(0, -sinTau, cosTau) の内積が0より大きい) // 261105Cl 変更前 (φ = 0 の式)
                //{
                //    //2020/02/03の変更対処済み
                //    var point = Geometry.GetCrossPoint(0, -sinTau, cosTau, cameraLength2, new Vector3D(0, 0, 0), new Vector3D(vec.X, vec.Y, vec.Z + ewaldRadius));
                //    if (IsDetectorArea(new PointD(point.X, point.Y * cosTau + point.Z * sinTau)))
                //        gVector.Add(g);
                //}
                // 261105Cl 変更 (監査 #17): 下の GetDiffractionSpots と同じく、親の検出器の変換 (DetectorRotationInv。τ と φ の両方) で検出器内かを判定する
            //    var v = detectorRotationInv * new Vector3DBase(vec.X, vec.Y, vec.Z + ewaldRadius);
            //    if (v.Z > 0 && IsDetectorArea(new PointD(v.X * cameraLength2 / v.Z, v.Y * cameraLength2 / v.Z)))
            //        gVector.Add(g);
            //}//ここまで
            var gVector = FormDiffractionSimulator.formMain.Crystal.VectorOfG.Where(g => g.Flag1 && g.RelativeIntensity > 1E-6).ToList(); // 270102Cl 変更: 検出器の外に落ちたものは、回した後に GetDiffractionSpots が除く

            //ここから揺動のループ
            //var effectiveThickness = states[i].thickness / (shockDirection * new Vector3DBase(0, 0, 1)); // 261231Cl 変更前: 圧縮面の法線が −z 側を向くと厚さが負になり、吸収で強くなった
            var effectiveThickness = states[i].thickness / Math.Abs(shockDirection * new Vector3DBase(0, 0, 1)); // 261231Cl 変更 (作者の決定)
            if (numericBoxMassAbsorption.Value != 0) // 261231Cl 追加: 圧縮面が入射に平行だと厚さが ∞ で、吸収なし (0) の設定でも 0 × ∞ = NaN になった
                absorption *= Math.Exp(-numericBoxMassAbsorption.Value * FormDiffractionSimulator.formMain.Crystal.Density * effectiveThickness / 10000);
            foreach (var (rot, weight) in rotationList)
            {
                var temp = GetDiffractionSpots(rot * initialRot * corrRot, gVector, states[i].thickness * absorption * absorption * weight);//入射と出射で二回absorptionをかける
                spots.AddRange(temp);
                if (n++ % 100 == 0 && !checkBoxSkipDrawing.Checked)
                    FormDiffractionSimulator.formMain.SetRotation(rot * initialRot * corrRot);
            }

            // if (spots.Count > 100 || i == states.Count - 1)
            {
                var image = getImageData(spots);
                for (int j = 0; j < compiledImage.Length; j++)
                    compiledImage[j] += image[j];
                spots.Clear();
            }

            toolStripProgressBar.Value++;
            toolStripStatusLabel1.Text =
                "Time elapsed: " + (sw.ElapsedMilliseconds / 1000.0).ToString("f1") + " s, per slice: " + (sw.ElapsedMilliseconds - beforeSec).ToString() + " ms, wait for more " +
                (sw.ElapsedMilliseconds / 1000.0 / toolStripProgressBar.Value * (toolStripProgressBar.Maximum - toolStripProgressBar.Value)).ToString("f1") + " s";
            beforeSec = sw.ElapsedMilliseconds;
            // 260428Cl 同期計算ループ内の UI ポンプ。Task.Run + IProgress<T> 化で除去予定。
            Application.DoEvents();
            if (!ReferenceEquals(CrystalControl.Crystal, deformed)) // 270102Cl 追加: 姉妹アプリからクリップボードで届いた結晶など
                throw new InvalidOperationException("the crystal was replaced during the calculation");
            if (radiation != (FormDiffractionSimulator.Source, FormDiffractionSimulator.Energy, FormDiffractionSimulator.UseAnomalousDispersion)) // 270102Cl 追加: マクロからは、画面が無効でも変えられる
                throw new InvalidOperationException("the radiation was changed during the calculation");
        }//メインループここまで

        for (int j = 0; j < compiledImage.Length; j++)//260717Cl 変更: Select+ToArray の再確保を in-place スケールに
            compiledImage[j] *= 1E6;
        PseudoBitmap pseud = new(compiledImage, fdsg.DetectorWidth); // 270102Cl 変更 (下も): 始めたときの大きさ (旧 FormDiffractionSimulator.FormDiffractionSimulatorGeometry)

        //Tiff.Writer("temp.tif", compiledImage, 2, FormDiffractionSimulator.FormDiffractionSimulatorGeometry.DetectorWidth); // 261105Cl 変更前: 作業ディレクトリ (インストール先など、書けないことがある) に書いていた
        //FormDiffractionSimulator.FormDiffractionSimulatorGeometry.ReadImage("temp.tif");
        //
        //if (filename != "") File.Copy("temp.tif", filename, true);
        var tempFile = Path.Combine(Path.GetTempPath(), "ReciPro_DynamicCompression.tif"); // 261105Cl 変更 (監査 D14): 一時ファイルは一時フォルダに置く
        Tiff.Writer(tempFile, compiledImage, 2, fdsg.DetectorWidth);
        FormDiffractionSimulator.FormDiffractionSimulatorGeometry.ReadImage(tempFile);

        if (filename != "") File.Copy(tempFile, filename, true);

        FormDiffractionSimulator.SkipDrawing = FormDiffractionSimulator.formMain.SkipDrawing = false;
    }

    private double[] getImageData(List<SpotInformation> spots)
    {
        //var fdsg = FormDiffractionSimulator.FormDiffractionSimulatorGeometry; // 270102Cl 変更前 (フィールドの fdsg を使う)
        //Src (mm)をピクセル座標に変換
        //var convSrcToPixelInt = new Func<PointD, Point>(p => new Point((int)(p.X / fdsg.DetectorPixelSize + fdsg.FootX + 0.5), (int)(p.Y / fdsg.DetectorPixelSize + fdsg.FootY + 0.5))); // 270102Cl 変更前: 負の側が 0 の向きに丸まり、左・上の外の斑点が 1 画素内側に描かれた
        var convSrcToPixelInt = new Func<PointD, Point>(p => new Point((int)Math.Floor(p.X / fdsg.DetectorPixelSize + fdsg.FootX + 0.5), (int)Math.Floor(p.Y / fdsg.DetectorPixelSize + fdsg.FootY + 0.5))); // 270102Cl 変更
        //Pixel座標をSrc座標に変換
        var convPixelToSrc = new Func<int, int, PointD>((x, y) => new PointD((x - fdsg.FootX) * fdsg.DetectorPixelSize, (y - fdsg.FootY) * fdsg.DetectorPixelSize));

        int width = fdsg.DetectorWidth, height = fdsg.DetectorHeight;
        double[] data = new double[width * height];
        if (spots.Count == 0)
            return data;

        var sigma = spots[0].Sigma;
        int range = 2;// (int)(s.Sigma * / fdsg.DetectorPixelSize + 0.5);//時間がかかりすぎる。どうするか。。。
        int range2 = range * range;
        //var coeff1 = 1 / 2 / sigma / sigma; // 261105Cl 変更前: 1 / 2 が整数除算で 0 になり、打点が半径 2 px の平らな円板になっていた
        var coeff1 = 1.0 / 2 / sigma / sigma; // 261105Cl 修正: exp(−d²/(2σ²))。sigma は検出器上の Gaussian の σ (mm)

        foreach (var s in spots)
        {
            var center = new PointD(s.X, s.Y);//検出器上の位置 (mm) (261230Cl 訂正)
            var centerPix = convSrcToPixelInt(center);
            int centerX = centerPix.X, centerY = centerPix.Y;
            int yMin = Math.Max(0, centerY - range), yMax = Math.Min(height, centerY + range + 1);
            int xMin = Math.Max(0, centerX - range), xMax = Math.Min(width, centerX + range + 1);
            for (int y = yMin; y < yMax; y++)
                for (int x = xMin; x < xMax; x++)
                {
                    if ((x - centerX) * (x - centerX) + (y - centerY) * (y - centerY) <= range2)
                    {
                        double dev2 = (center - convPixelToSrc(x, y)).Length2;
                        data[y * width + x] += s.Intensity * Math.Exp(-dev2 * coeff1);
                    }
                }
        }

        //data = ImageProcess.GaussianBlurFast(data, width, sigma / fdsg.DetectorPixelSize / 2);//半値幅なので、ちゃんと計算しなければ // 261105Cl 変更前
        // 261105Cl 修正: GaussianBlurFast の第 3 引数は半値半幅 (HWHM, px)。sigma は Gaussian の σ なので HWHM = σ·√(2 ln 2) ≈ 1.1774σ。
        //  旧式 (σ/2) ではぼかしの σ が 0.42σ しかなく、スポットが 2.3 倍ほど細かった (σ ≥ 3 px で σ_eff ≈ 0.43σ + 打点幅)
        //data = ImageProcess.GaussianBlurFast(data, width, sigma / fdsg.DetectorPixelSize * Math.Sqrt(2 * Math.Log(2))); // 261105Cl // 261105Cl 変更前 (5a7a3ac)
        // 261105Cl 変更 (作者承認): 上で置いた打点 (中心の画素から半径 range px の円内の Gaussian) 自身にも広がり σ_dot があり、ぼかしと分散が足されるので、
        //   ぼかしの σ を σ のままにすると σ ≲ 2 px でスポットが 12〜37 % 太かった。ぼかしの分散を σ² − σ_dot² にする (σ ≤ σ_dot ならぼかさない)。
        //   σ_dot² = 打点の、真の中心のまわりの 2 次モーメント (1 軸) を、中心の画素内の位置 16×16 点で平均した値。
        //   ぼかしの幅は、GaussianBlurFast の離散カーネル (半幅 floor(3·hwhm) px で打ち切って正規化。hwhm < 1/3 px では 1 点 = ぼかし無し) の分散が
        //   ちょうど σ² − σ_dot² になる hwhm を二分法で求める。名目の hwhm = σ_blur·√(2 ln2) では σ_blur ≲ 1 px でカーネルの分散が足りず、
        //   σ = 0.75 px で 7 % 細く、大きい σ でも打ち切りで 0.2 % 細かった
        double sigmaPx = sigma / fdsg.DetectorPixelSize, dotVar = 0;
        const int sub = 16;
        int subCount = 0;
        for (int a = 0; a < sub; a++)
            for (int b = 0; b < sub; b++)
            {
                double ox = (a + 0.5) / sub - 0.5, oy = (b + 0.5) / sub - 0.5, sw = 0, swx2 = 0;
                for (int dy = -range; dy <= range; dy++)
                    for (int dx = -range; dx <= range; dx++)
                        if (dx * dx + dy * dy <= range2)
                        {
                            var w = Math.Exp(-((dx - ox) * (dx - ox) + (dy - oy) * (dy - oy)) / (2 * sigmaPx * sigmaPx));
                            sw += w;
                            swx2 += w * (dx - ox) * (dx - ox);
                        }
                if (sw > 0) { dotVar += swx2 / sw; subCount++; } // σ ≪ 1 px で打点が消える (exp が 0 になる) 位置は数えない
            }
        if (subCount > 0) dotVar /= subCount;
        var blurVar = sigmaPx * sigmaPx - dotVar;
        if (blurVar > 0)
        {
            // GaussianBlurFast (Crystallography/Images/ImageProcessor.cs) と同じ離散カーネルの分散 (px²)
            static double kernelVar(double hwhm)
            {
                int limit = (int)(hwhm * 3) * 2 + 1, c = limit / 2;
                double s = 0, s2 = 0;
                for (int h = 0; h < limit; h++)
                {
                    var k = Math.Exp(-(h - c) * (h - c) / hwhm / hwhm * Math.Log(2));
                    s += k;
                    s2 += k * (h - c) * (h - c);
                }
                return s2 / s;
            }
            double lo = 0, hi = Math.Sqrt(2 * Math.Log(2) * blurVar) + 1;
            while (kernelVar(hi) < blurVar) hi *= 2;
            for (int it = 0; it < 50; it++)
            {
                var mid = (lo + hi) / 2;
                if (kernelVar(mid) < blurVar) lo = mid; else hi = mid;
            }
            data = ImageProcess.GaussianBlurFast(data, width, hi);
        }

        return data;
    }

    //private double cosTau, sinTau, excitationError, ewaldRadius, cameraLength2, waveLength; // 261105Cl 変更前
    private double excitationError, ewaldRadius, cameraLength2, waveLength; // 261105Cl 変更: cosTau・sinTau (φ = 0 の式) は detectorRotationInv に置き換えた
    /// <summary>270102Cl 追加: 計算を始めたときの検出器。setParameter で控える (計算の途中で大きさや位置を変えると、ずれた像や例外になっていた)</summary>
    private (int DetectorWidth, int DetectorHeight, double DetectorPixelSize, double FootX, double FootY) fdsg;
    /// <summary>270102Cl 追加: 検出器に届く反射の面間隔の下限 (nm)</summary>
    private double detectorMinD;
    /// <summary>270102Cl 追加: 始めたときの線源・エネルギー・異常分散</summary>
    private (WaveSource Source, double Energy, bool Anomalous) radiation;
    /// <summary>261105Cl 追加 (監査 #17): 親の検出器の回転 (τ, φ) の逆行列 (<see cref="FormDiffractionSimulator.DetectorRotationInv"/>)。setParameter で控える</summary>
    private Matrix3D detectorRotationInv = new();
    //private double spotRadiusOnDetector, error2, error3; // 261230Cl 変更前: error3 は使われていない
    private double spotRadiusOnDetector, error2; // 261230Cl 変更
    static readonly double sqrt2PI = Math.Sqrt(2 * Math.PI);

    private void buttonSetFolder_Click(object sender, EventArgs e) => folderBrowserDialog.ShowDialog();

    private void checkBoxSaveSimulatedPattern_CheckedChanged(object sender, EventArgs e) => flowLayoutPanelSavePatterns.Enabled = checkBoxSaveSimulatedPattern.Checked;

    private void checkBoxOmegaStep_CheckedChanged(object sender, EventArgs e) => flowLayoutPanelOmegaStep.Enabled = checkBoxOmegaStep.Checked;

    private void radioButton2019Model_CheckedChanged(object sender, EventArgs e) => groupBoxSlipPlane.Enabled = numericBoxCompressedThetaA.Enabled = numericBoxCompressedThetaB.Enabled =
            numericBoxReleasedThetaA.Enabled = numericBoxReleasedThetaB.Enabled = radioButton2019Model.Checked;

    private void FormDiffractionSimulatorDynamicCompression_FormClosing(object sender, FormClosingEventArgs e)
    {
        e.Cancel = true;
        this.Visible = false;
    }

    private void FormDiffractionSimulatorDynamicCompression_DragEnter(object sender, DragEventArgs e) => e.Effect = (e.Data.GetData(DataFormats.FileDrop) != null) ? DragDropEffects.Copy : DragDropEffects.None;

    private void FormDiffractionSimulatorDynamicCompression_DragDrop(object sender, DragEventArgs e)
    {
        string[] fileName = (string[])e.Data.GetData(DataFormats.FileDrop, false);
        if (fileName.Length == 1 && fileName[0].EndsWith("txt", StringComparison.OrdinalIgnoreCase))//260717Cl ToLower を OrdinalIgnoreCase に
        {
            Profiles = new Dictionary<double, Profile>();

            foreach (var line in File.ReadLines(fileName[0]))//260717Cl 変更: 未破棄だった StreamReader を File.ReadLines に
            {
                var values = line.Split(new[] { '\t' }, StringSplitOptions.RemoveEmptyEntries);
                if (values.Length == 3 &&
                    double.TryParse(values[0], out double pos) &&
                    double.TryParse(values[1], out double time) &&
                    double.TryParse(values[2], out double pressure))
                {
                    if (!Profiles.TryGetValue(time, out var profile))//260717Cl ContainsKey+indexer → TryGetValue
                        Profiles.Add(time, profile = new Profile());
                    profile.Pt.Add(new PointD(pos, pressure));
                }
            }
            //if (Profiles.Count > 1) // 261231Cl 変更前: 時刻が 1 種類だけのファイルは表示されず、前のグラフのまま計算できた
            if (Profiles.Count > 0) // 261231Cl 変更
            {
                trackBarAdvancedTime.Minimum = Profiles.Keys.Min();
                trackBarAdvancedTime.Maximum = Profiles.Keys.Max();
                trackBarAdvancedTime.Value = Profiles.Keys.First();
                trackBarAdvancedTime_ValueChanged(this, trackBarAdvancedTime.Value); // 261231Cl 追加: コードからの代入では ValueChanged が起きず、最初の時刻のプロファイルがグラフに出なかった
            }
            else graphControl.ClearProfile(); // 261231Cl 追加: 読めるデータの無いファイルのとき、前のグラフのまま計算しない
        }
    }

    private bool trackBarAdvancedTime_ValueChanged(object sender, double value)
    {
        if (Profiles == null || Profiles.Count == 0)
            return false;

        if (!Profiles.ContainsKey(trackBarAdvancedTime.Value))
        {
            var dev = double.MaxValue;
            var time = Profiles.Keys.First();
            foreach (var t in Profiles.Keys)
            {
                if (Math.Abs(t - trackBarAdvancedTime.Value) < dev)
                {
                    dev = Math.Abs(t - trackBarAdvancedTime.Value);
                    time = t;
                }
            }

            bool flag = trackBarAdvancedTime.SkipNumericBoxEvent;
            trackBarAdvancedTime.SkipNumericBoxEvent = false;
            trackBarAdvancedTime.Value = time;
            trackBarAdvancedTime.SkipNumericBoxEvent = flag;
        }

        graphControl.Profile = Profiles[trackBarAdvancedTime.Value];

        trackBarAdvancedFront.Minimum = graphControl.Profile.Pt[0].X;
        trackBarAdvancedBack.Minimum = graphControl.Profile.Pt[0].X;
        trackBarAdvancedFront.Maximum = graphControl.Profile.Pt[^1].X;
        trackBarAdvancedBack.Maximum = graphControl.Profile.Pt[^1].X;
        trackBarAdvancedBack_ValueChanged(sender, value); // 261231Cl 追加: 縦線 2 本を今の値で引く (値が範囲の中に収まったままだと引かれず、計算が添字の例外で止まった)

        return false;
    }

    private void setParameter()
    {
        excitationError = FormDiffractionSimulator.ExcitationError;
        ewaldRadius = FormDiffractionSimulator.EwaldRadius;
        radiation = (FormDiffractionSimulator.Source, FormDiffractionSimulator.Energy, FormDiffractionSimulator.UseAnomalousDispersion); // 270102Cl 追加
        cameraLength2 = FormDiffractionSimulator.CameraLength2;
        waveLength = FormDiffractionSimulator.WaveLength;
        //cosTau = FormDiffractionSimulator.CosTau; // 261105Cl 変更前
        //sinTau = FormDiffractionSimulator.SinTau;
        detectorRotationInv = new Matrix3D(FormDiffractionSimulator.DetectorRotationInv); // 261105Cl 追加 (監査 #17): 親と同じ検出器の変換 (φ も含む)
        //startArea = new PointD(double.NaN, double.NaN); // 270102Cl 変更前 // 261105Cl 追加 (監査 D13): 検出器の範囲は IsDetectorArea が初回に控えたまま二度と作り直さず、Geometry 窓で検出器の大きさ・Foot・画素サイズを変えても 1 回目の範囲で判定していた。実行のたびに作り直す
        spotRadiusOnDetector = cameraLength2 * Math.Tan(2 * Math.Asin(waveLength * excitationError / 2));
        error2 = excitationError * excitationError;
        // 270102Cl 追加: 散乱角が最大になるのは検出器の四隅のどれか (検出器の全体が前方にあるとき)。励起誤差の範囲 (3σ) の分だけ広げる
        var geometry = FormDiffractionSimulator.FormDiffractionSimulatorGeometry;
        fdsg = (geometry.DetectorWidth, geometry.DetectorHeight, geometry.DetectorPixelSize, geometry.FootX, geometry.FootY);
        double maxG = 0;
        foreach (var x in new[] { -fdsg.FootX, fdsg.DetectorWidth - fdsg.FootX })
            foreach (var y in new[] { -fdsg.FootY, fdsg.DetectorHeight - fdsg.FootY })
                maxG = Math.Max(maxG, 2 * Math.Sin(Vector3DBase.AngleBetVectors(FormDiffractionSimulator.DetectorRotation * new Vector3DBase(x * fdsg.DetectorPixelSize, y * fdsg.DetectorPixelSize, cameraLength2), new Vector3DBase(0, 0, 1)) / 2) / waveLength);
        if (maxG * waveLength > Math.Sqrt(2)) maxG = 2 / waveLength; // 散乱角が 90° を超える隅があれば、上限 (180°) まで
        detectorMinD = 1 / (maxG + 3 * excitationError);
        //error3 = excitationError * excitationError * excitationError; // 261230Cl 変更前
    }

    /// <summary>回折スポットの検出器上の位置・強度・σ を計算して返す (描画はしない) (261230Cl 訂正)</summary>
    public List<SpotInformation> GetDiffractionSpots(Matrix3D rotation, IEnumerable<Vector3D> gVector, double coeff)
    {
        var spotInformation = new List<SpotInformation>();
        double sigma = spotRadiusOnDetector;
        //描画するスポットを決める
        foreach (Vector3D g in gVector)
        {
            Vector3DBase vec = rotation * g;
            if (vec.Z > -3 * excitationError)
            {
                vec.Y = -vec.Y; vec.Z = -vec.Z;//ここでベクトルのY,Zの符号を反転
                double L2 = vec.X * vec.X + vec.Y * vec.Y;
                double dev = ewaldRadius - Math.Sqrt(L2 + (vec.Z + ewaldRadius) * (vec.Z + ewaldRadius)), dev2 = dev * dev;
                if (dev2 < 9 * error2)
                {
                    //if (-sinTau * vec.Y + cosTau * (vec.Z + ewaldRadius) > 0)//(vec.X, vec.Y, vec.Z + EwaldRadius) と(0, -sinTau, cosTau) の内積が0より大きい) // 261105Cl 変更前
                    //{
                    //    //2020/02/03の変更対処済み
                    //    var point = Geometry.GetCrossPoint(0, sinTau, -cosTau, cameraLength2, new Vector3D(0, 0, 0), new Vector3D(vec.X, vec.Y, vec.Z + ewaldRadius));
                    //    PointD pt = new PointD(point.X, point.Y * cosTau + point.Z * sinTau);
                    // 261105Cl 変更 (監査 #17): 親 (FormDiffractionSimulator.ConvertReciprocalToDetector の平面検出器) と同じ変換にする。
                    //   旧式は平面 (0, sinτ, −cosτ)·r = L (法線の向きが逆、= n·r = −L) との交点なので、本来の交点 P ではなく −P (原点に対して点対称の位置) を返していた
                    //   (上の候補の絞り込みは正しい向きの平面なので、検出器内と判定した反射を反対側に描いていた)。τ≠0 では傾きによる歪みも反対側に出て、φ は使っていなかった。
                    //   (vec.X, vec.Y, vec.Z + EwaldRadius) は Y・Z を反転した後の vec なので、親の (g.X, −g.Y, EwaldRadius − g.Z) と同じ
                    var v = detectorRotationInv * new Vector3DBase(vec.X, vec.Y, vec.Z + ewaldRadius);
                    if (v.Z > 0) // 検出器の側へ散乱するもの (親は v.Z < 0 を NaN にする)
                    {
                        PointD pt = new PointD(v.X * cameraLength2 / v.Z, v.Y * cameraLength2 / v.Z);

                        //if (IsDetectorArea(pt))
                        double px = pt.X / fdsg.DetectorPixelSize + fdsg.FootX, py = pt.Y / fdsg.DetectorPixelSize + fdsg.FootY; // 270102Cl 追加
                        if (px > -3 && py > -3 && px < fdsg.DetectorWidth + 3 && py < fdsg.DetectorHeight + 3) // 270102Cl 追加: getImageData の描き込み (半径 2 画素) が届かないものは控えない
                        {
                            double intensity = g.RelativeIntensity / (sigma * sqrt2PI) * Math.Exp(-dev2 / error2 / 2);
                            if (intensity > 1E-3)
                                spotInformation.Add(new SpotInformation(pt.X, pt.Y, intensity * coeff, sigma));
                        }
                    }
                }
            }
        }
        return spotInformation;
    }

    // 270102Cl 変更前 (候補の絞り込みをやめたので、使わなくなった)
    //private PointD startArea = new PointD(double.NaN, double.NaN), endArea;
    //
    ///// <summary>フィルム座標で与えられたptが、検出器内に含まれるかどうかを返す (261230Cl 訂正)</summary>
    //public bool IsDetectorArea(PointD pt)
    //{
    //    if (startArea.IsNaN)
    //    {
    //        var fdsg = FormDiffractionSimulator.FormDiffractionSimulatorGeometry;
    //        startArea = new PointD(-fdsg.DetectorPixelSize * fdsg.FootX, -fdsg.DetectorPixelSize * fdsg.FootY);
    //        endArea = new PointD(fdsg.DetectorPixelSize * (fdsg.DetectorWidth - fdsg.FootX), fdsg.DetectorPixelSize * (fdsg.DetectorHeight - fdsg.FootY));
    //    }
    //    return pt.X > startArea.X && pt.Y > startArea.Y && pt.X < endArea.X && pt.Y < endArea.Y;
    //}

    public struct SpotInformation(double x, double y, double intensity, double sigma)
    {
        public double X = x, Y = y, Intensity = intensity, Sigma = sigma;
    }
}

