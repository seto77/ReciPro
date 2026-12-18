#nullable enable
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using Crystallography;
using Crystallography.Controls;
using Crystallography.OpenGL;
using OpenTK.Mathematics;
using ReciPro.Atomistics.Execution;
using MdMatrix = ReciPro.Atomistics.Model.Matrix3d;
using MdVec = ReciPro.Atomistics.Model.Vec3d;

namespace ReciPro.MDSimulation;

/// <summary>261217Cl 追加 (MD Sandbox の試作 V1a、codex2 I54-D D306〜D309・I54-P P267・P268): MD の 3D の窓 (通常の Structure Viewer とは別の GL の窓。独立に回せる)。
/// 球 (原子ごとに 1 つ、既定の共有メッシュ) と超格子の枠 (12 辺) を最初に 1 回だけ登録し、以後は行列だけを書き換える (球を個別に消さない: 既定の球は VAO を共有する。G05)。
/// 球の中心は ObjectMatrix の 4 行目・Origin・外接球の中心をそろえて動かす (I54-D D308: G10 の共通の口は公開の後。ここは既定メッシュの球だけ)。
/// 枠は中心を原点にした単位の立方体の 12 辺を、行列 (行 = H の列) で超格子の形に伸ばす。低温の平均セルの枠 (薄い色、nc·ā) は低温の統計の結果が出てから。
/// 回転の中心を超格子の中心にするため、球と枠の両方から H·(½, ½, ½) を引く。単位は Å。Sphere.DefaultSlices は変えない (通常の Viewer の品質の設定と共有。G06)。
/// GL が使えない (無効化・初期化の失敗) ときは 3D だけを諦め、数値とグラフは続ける (D306)。× は隠すだけ。
/// I55 の直し: 描画の失敗でも GL の部品を外して 3D だけを無効にする (D321)。登録の途中で失敗しても片付けは試みる (P290)。視点は Å の尺度で遠くに置く (透視投影に切り替えても欠けない。D324・P286)。
/// 既定メッシュの検査は 0 でない中心で作って 4 行目を確かめる (D325・P288)。枠の外接球は 8 頂点の最大の距離 (D326・P287)。閉じる操作は理由に依らず隠す (本当の終了は FormBase。D320・P289)。
/// 261217Cl 追加 (V1b、codex2 d2 §4.3〜§4.5・I56-D D335〜D343・D349・D350・I56-P P294・P297・P299・P301・P311): 表示の操作 (倍率・重心の追従・周期像・楕円体) は上の欄から Controller へ。
/// 原子の選択は左ダブルクリック (A) と Shift + 左ダブルクリック (B)。当たり判定は最後に描いた球の中心と半径に対して、視線が最初に当たる表面が最も手前の球 (<see cref="RayPick"/>。
/// 配置を一度も描いていない間・GL が使えない間は選ばない)。A・B は色を変え、楕円体を出している間は球を縮める (min(0.25 Å, 0.6 × 最短の半軸))。
/// 楕円体は A・B の 3 本の主軸の断面の楕円 (単位円の Lines を 1 回だけ作り、行列 = 半軸 × 3 と中心だけを書き換える)。
/// 画像は GenerateBitmap(renderBeforeRead: true) で、保存のダイアログを出す前に取る (D349)。歩・倍率・周期像・選択・楕円体の出典を画像の下に書く (P311)。
/// 261218Cl 追加 (V2、設計書 §8.14、codex2 I59-D D376・D379・I59-P P328・P340): 下の再生の欄 (前・再生/一時停止・次・加熱の直前へ・Live・速さ・トラックバー・説明)。
/// 状態は Controller が持ち、この窓は操作を伝えて、Controller が渡す状態 (<see cref="ReplayBarState"/>) と説明を出すだけ。トラックバーは利用者の操作 (Scroll) だけを伝え、
/// ドラッグの間は Controller からの最大値・値の更新で、つまみの意味を替えない (D379)</summary>
internal partial class FormMDViewer : FormBase
{
    const double SphereRadiusA = 1.0;
    const int CircleSegments = 48; // 261217Cl 追加 (V1b): 楕円の分割 (閉じた LineStrip は 49 頂点)
    readonly MDViewerController controller;
    readonly Sphere[] spheres;
    readonly Lines[] frameEdges = new Lines[12], lowFrameEdges = new Lines[12];
    readonly Lines[] ellipses = new Lines[6]; // 261217Cl 追加 (V1b): A の 3 本・B の 3 本
    //readonly double initialEdgeA; // 261218Cl 変更前 (V3b: 開いたファイルのセルに合わせて替える)
    double initialEdgeA;
    int activeAtoms; // 261218Cl 追加 (V3b、I69-D D467): 表示している原子の数 (先頭から。残りの球は描かず、当たり判定もしない)
    readonly Material plain = new(Color.FromArgb(150, 175, 210).ToArgb()), atomA = new(Color.FromArgb(230, 120, 40).ToArgb()), atomB = new(Color.FromArgb(150, 70, 190).ToArgb()); // 261217Cl 追加 (V1b)
    // 261218Cl 追加 (多元素化 E5、I75-D D532): 元素ごとの色 (種 A は従来の青灰、種 B は淡い金) と半径 (Å)、原子ごとの種 (単元素は null)
    readonly Material elementB = new(Color.FromArgb(225, 195, 120).ToArgb());
    int[]? speciesOfAtoms;
    double[] speciesRadiiA = [SphereRadiusA, SphereRadiusA];
    GLControlAlpha? gl;
    bool glFailed, sceneBuilt;
    bool sceneDrawn; // 261217Cl 追加 (V1b、I56-D D337): 有効な配置を一度でも描いたか (それまでは選ばない・画像を取らない)
    int markedA = -1, markedB = -1; // 261217Cl 追加 (V1b): いま色を変えている原子
    double outerRadiusA; // 261217Cl 追加 (V1b): 最後に描いた枠の外接球の半径 (Fit の視野)
    static readonly Matrix4d InitialWorld = Matrix4d.CreateRotationY(-0.12) * Matrix4d.CreateRotationX(0.09); // 261217Cl 追加 (V1b): [001] から少し傾けた初期の向き (Fit で戻す)
    bool skipEvents; // 261217Cl 追加 (V1b): 操作欄の初期化の間は Controller へ送らない
    bool trackDragging; // 261218Cl 追加 (V2、D379): トラックバーをドラッグしている間

    /// <summary>261217Cl 追加: 原子数・色を変える 2 原子 (距離を測る対)・初期の超格子の一辺 (視野の大きさ)</summary>
    //public FormMDViewer(MDViewerController controller, int atomCount, int pairA, int pairB, double initialEdgeA) // 261217Cl 変更前 (V1b: 色は描くときの選択から)
    public FormMDViewer(MDViewerController controller, int atomCount, double initialEdgeA)
    {
        InitializeComponent();
        this.controller = controller;
        this.initialEdgeA = initialEdgeA;
        //var plain = new Material(Color.FromArgb(150, 175, 210).ToArgb()); // 261217Cl 変更前 (V1b: フィールドへ)
        //var marked = new Material(Color.FromArgb(230, 120, 40).ToArgb());
        //spheres = new Sphere[atomCount]; // 261218Cl 変更前 (E5)
        spheres = new Sphere[Math.Max(atomCount, ReciPro.Atomistics.Presentation.SavedRun.MaxDisplayedAtoms)]; // 261218Cl 変更 (多元素化 E5): 開くファイルの原子数が計画と違っても足りるよう上限まで
        activeAtoms = atomCount; // 261218Cl 追加 (V3b)
        var probe = new Vector3d(1, 2, 3);
        //for (var i = 0; i < atomCount; i++) // 261218Cl 変更前 (E5)
        for (var i = 0; i < spheres.Length; i++)
        {
            //spheres[i] = new Sphere(probe, SphereRadiusA, i == pairA || i == pairB ? marked : plain, DrawingMode.Surfaces); // 261217Cl 変更前 (V1b)
            //spheres[i] = new Sphere(probe, SphereRadiusA, plain, DrawingMode.Surfaces); // 261218Cl 変更前 (E5)
            spheres[i] = new Sphere(probe, SphereRadiusA, plain, DrawingMode.Surfaces) { Rendered = i < atomCount }; // 261218Cl 変更 (E5): 表示する原子数より後の球は描かない
            // 既定の共有メッシュ (中心 = ObjectMatrix の 4 行目) でなければ、中心を行列だけで動かせない (頂点に中心を焼き込む経路では 4 行目は (0, 0, 0, 1))
            if (spheres[i].ObjectMatrix.Row3 != new Vector4(1, 2, 3, 1))
                throw new NotSupportedException("The sphere was not built on the shared default mesh, so its centre cannot be moved by its matrix.");
        }
        var current = new Material(Color.FromArgb(90, 90, 90).ToArgb());
        var low = new Material(Color.FromArgb(120, 190, 120).ToArgb());
        var e = 0;
        foreach (var (a, b) in CubeEdges())
        {
            frameEdges[e] = new Lines([a, b], 1.5f, current);
            lowFrameEdges[e++] = new Lines([a, b], 1f, low) { Rendered = false };
        }
        // 261217Cl 追加 (V1b): 単位円 (xy・yz・zx の面)。行列の行 = 半軸のベクトルで、主軸の断面の楕円になる
        for (var k = 0; k < ellipses.Length; k++)
        {
            var circle = new Vector3d[CircleSegments + 1];
            for (var j = 0; j <= CircleSegments; j++)
            {
                var (sin, cos) = Math.SinCos(2 * Math.PI * (j % CircleSegments) / CircleSegments); // 先頭を末尾にもう一度 (閉じる)
                circle[j] = (k % 3) switch { 0 => new Vector3d(cos, sin, 0), 1 => new Vector3d(0, cos, sin), _ => new Vector3d(cos, 0, sin) };
            }
            ellipses[k] = new Lines(circle, 1.5f, low) { Rendered = false };
        }
        skipEvents = true;
        comboBoxMagnification.SelectedIndex = 1; // ×2
        comboBoxPeriodic.SelectedIndex = 0; // 格子点の近く
        comboBoxSpeed.SelectedIndex = 1; // 261218Cl 追加 (V2): 2 ps/s (D384・P338)
        skipEvents = false;
        ShowInfo("");
        ShowReplayText(""); // 261218Cl 追加 (V2)
        UpdateTools();
        UpdateReplayBar(new ReplayBarState(false, ReplayMode.Live, 0, 0, false)); // 261218Cl 追加 (V2)
    }

    /// <summary>中心を原点にした単位の立方体の 12 辺</summary>
    static (Vector3d A, Vector3d B)[] CubeEdges()
    {
        var edges = new (Vector3d, Vector3d)[12];
        var k = 0;
        for (var axis = 0; axis < 3; axis++)
            for (var u = -1; u <= 1; u += 2)
                for (var v = -1; v <= 1; v += 2)
                {
                    var a = new double[3];
                    var b = new double[3];
                    (a[axis], b[axis]) = (-0.5, 0.5);
                    var (i, j) = ((axis + 1) % 3, (axis + 2) % 3);
                    (a[i], b[i], a[j], b[j]) = (0.5 * u, 0.5 * u, 0.5 * v, 0.5 * v);
                    edges[k++] = (new Vector3d(a[0], a[1], a[2]), new Vector3d(b[0], b[1], b[2]));
                }
        return edges;
    }

    /// <summary>261217Cl 追加: いま描けるか (表示中・最小化でない・GL が使える)</summary>
    //public bool CanRender => Visible && WindowState != FormWindowState.Minimized && gl is not null && !glFailed && sceneBuilt; // 261218Cl 変更前 (V2)
    public bool CanRender => Visible && WindowState != FormWindowState.Minimized && GLUsable;

    /// <summary>261218Cl 追加 (V2、I59-P P346): GL が使える (登録を終え、無効にしていない。隠れているかは問わない)</summary>
    public bool GLUsable => gl is not null && !glFailed && sceneBuilt;

    /// <summary>261217Cl 追加 (V1b): 画像の釦は、描ける状態で配置を一度でも描いてから</summary>
    void UpdateTools() => buttonCopyImage.Enabled = buttonSaveImage.Enabled = buttonFit.Enabled = CanRender && sceneDrawn;

    /// <summary>261217Cl 追加 (V1b): 下の欄 (選択・楕円体の出典)</summary>
    public void ShowInfo(string text)
    {
        labelInfo.Text = text;
        labelInfo.Visible = text.Length > 0;
    }

    /// <summary>261218Cl 追加 (V2、P340): 再生の欄の説明 (LIVE・REPLAY、区間・歩・時刻・目標温度・値・間隔)</summary>
    public void ShowReplayText(string text)
    {
        if (labelReplay.Text != text) labelReplay.Text = text;
    }

    /// <summary>261218Cl 追加 (V2): 再生の欄の状態 (操作できるか・表示の状態・配置の数・表示している配置の番号・加熱の直前へ行けるか)</summary>
    /// 261218Cl 追加 (V3b、I69-D D463): LiveAvailable = Live へ戻れるか (保存したファイルには Live が無い)
    //public readonly record struct ReplayBarState(bool Enabled, ReplayMode Mode, int Count, int Index, bool CanBeforeHeating); // 261218Cl 変更前 (V3b)
    public readonly record struct ReplayBarState(bool Enabled, ReplayMode Mode, int Count, int Index, bool CanBeforeHeating, bool LiveAvailable = true);

    /// <summary>261218Cl 追加 (V2、D379): 再生の欄を状態に合わせる (0・1 枚では止める。ドラッグの間はトラックバーの最大値と値を替えない)</summary>
    public void UpdateReplayBar(ReplayBarState s)
    {
        var on = s.Enabled && s.Count >= 2;
        buttonPlay.Text = s.Mode == ReplayMode.Playing ? "Pause replay" : "Play replay";
        buttonPlay.Enabled = on;
        buttonPrevFrame.Enabled = on && s.Index > 0;
        buttonNextFrame.Enabled = on && s.Mode != ReplayMode.Live && s.Index < s.Count - 1;
        buttonBeforeHeating.Enabled = on && s.CanBeforeHeating;
        //buttonLive.Enabled = s.Mode != ReplayMode.Live; // 261218Cl 変更前 (V3b)
        buttonLive.Enabled = s.LiveAvailable && s.Mode != ReplayMode.Live;
        trackBarReplay.Enabled = on;
        if (trackDragging) return;
        trackBarReplay.Maximum = Math.Max(1, s.Count - 1); // 範囲 0〜0 にしない (D379)
        trackBarReplay.Value = Math.Clamp(s.Index, 0, trackBarReplay.Maximum);
    }

    void FormMDViewer_Load(object? sender, EventArgs e)
    {
        if (GLControlAlpha.DisablingOpenGL)
        {
            ShowUnavailable("OpenGL is disabled.");
            return;
        }
        try
        {
            gl = new GLControlAlpha(); // 生成と設定を分ける (設定の途中で投げても参照が残り、片付けられる。D321)
            panelGL.Controls.Add(gl);
            gl.MouseDown += gl_MouseDown; // 261217Cl 追加 (V1b): 原子の選択
            (gl.AllowMouseRotation, gl.AllowMouseScaling, gl.AllowMouseTranslating, gl.Name) = (true, true, true, "glControlMD");
            gl.ProjectionMode = GLControlAlpha.ProjectionModes.Orhographic;
            gl.ViewFrom = new Vector3d(0, 0, 4 * initialEdgeA); // 既定 (0, 0, 20) は Å の超格子より近い (D324・P286)
            //gl.ProjWidth = initialEdgeA * Math.Sqrt(3) * 1.15; // 261217Cl 変更前 (V1b: 横長の窓でも短辺に収める。Fit と同じ)
            outerRadiusA = initialEdgeA * Math.Sqrt(3) / 2;
            //gl.ProjWidth = FitWidth(); // 261217Cl 変更前 (I57-D D359: Dock の前は既定の 99×94 の縦横比になる)
            gl.RotationMode = GLControlAlpha.RotationModes.Object;
            gl.Dock = DockStyle.Fill;
            gl.ProjWidth = FitWidth(); // 実際の表示の領域の縦横比で (Fit と同じ)
            gl.LightPosition = new Vector3d(100, 100, 100);
            gl.DepthCueing = (false, 0, 0);
            //gl.WorldMatrix = Matrix4d.CreateRotationY(-0.12) * Matrix4d.CreateRotationX(0.09); // 261217Cl 変更前 (V1b: Fit と共有)
            gl.WorldMatrix = InitialWorld; // [001] から少し傾けた向き (原子の列が見え、振動は列の太りとして見える)
            if (gl.Program < 1)
            {
                //ShowUnavailable("OpenGL could not be initialised."); // 261217Cl 変更前 (I57-D D356: 片付けの経路を 1 つに)
                DisableGL("OpenGL could not be initialised.");
                return;
            }
            gl.AddObjects(spheres);
            gl.AddObjects(frameEdges);
            gl.AddObjects(lowFrameEdges);
            gl.AddObjects(ellipses); // 261217Cl 追加 (V1b)
            sceneBuilt = true;
            controller.MarkSceneDirty();
        }
        catch (Exception ex)
        {
            DisableGL($"OpenGL is not available: {ex.Message}");
        }
    }

    /// <summary>261217Cl 追加 (I55-D D321): 3D を無効にする (登録した物体の片付けを試み、GL の部品を外す。数値とグラフは続く)</summary>
    public void DisableGL(string message)
    {
        try
        {
            ReleaseScene();
        }
        catch { } // 片付けの失敗は無視して、表示だけを止める
        if (gl is not null)
        {
            gl.MouseDown -= gl_MouseDown; // 261217Cl 追加 (V1b、I56-D D350): 購読の解除・取り外し・破棄・参照の解除まで
            gl.Visible = false;
            panelGL.Controls.Remove(gl);
            try
            {
                gl.Dispose();
            }
            catch { } // 壊れた context の破棄の失敗は無視する
            gl = null;
        }
        ShowUnavailable(message);
        UpdateTools(); // 261217Cl 追加 (V1b)
    }

    void ShowUnavailable(string message)
    {
        glFailed = true;
        labelUnavailable.Text = message + " The calculation and the graphs continue.";
        labelUnavailable.Visible = true;
        labelUnavailable.BringToFront();
    }

    /// <summary>261217Cl 追加 (V1b): 楕円体 1 つの表示 (中心 Å・半軸のベクトル 3 本 Å・色)。中心は球と同じ周期像に置いたもの (I56-P P297)</summary>
    public readonly record struct EllipsoidShape(MdVec Centre, MdVec[] HalfAxes, Color Color);

    /// <summary>261217Cl 追加: 表示の位置 (Å) と、いまのセル・低温の平均セルの一辺 (無ければ null) で描き直す (UI のスレッド)。
    /// 261217Cl 追加 (V1b): 選んだ 2 原子 (色を変える) と、その楕円体 (無ければ null。あれば球を縮める)</summary>
    //public void UpdateScene(double[] x, double[] y, double[] z, MdMatrix h, double? lowEdgeA) // 261217Cl 変更前 (V1b)
    public void UpdateScene(double[] x, double[] y, double[] z, MdMatrix h, double? lowEdgeA, int selectedA, int selectedB, EllipsoidShape? ellipsoidA, EllipsoidShape? ellipsoidB)
    {
        if (!CanRender) return;
        var (a, b, c) = (h.Column0, h.Column1, h.Column2);
        var centre = new Vector3d(0.5 * (a.X + b.X + c.X), 0.5 * (a.Y + b.Y + c.Y), 0.5 * (a.Z + b.Z + c.Z));
        // 261217Cl 追加 (V1b): 選択の色と球の大きさ (前の選択は元に戻す)
        //foreach (var i in new[] { markedA, markedB })
        //    if (i >= 0 && i != selectedA && i != selectedB) SetSphere(spheres[i], plain, SphereRadiusA);
        //SetSphere(spheres[selectedA], atomA, BallRadius(ellipsoidA));
        //SetSphere(spheres[selectedB], atomB, BallRadius(ellipsoidB)); // 261218Cl 変更前 (E5)
        // 261218Cl 変更 (多元素化 E5): 選択を外した球は元素の色と半径へ戻す。選んだ球は楕円体が無ければ元素の半径
        foreach (var i in new[] { markedA, markedB })
            if (i >= 0 && i != selectedA && i != selectedB) SetSphere(spheres[i], ElementMaterial(i), ElementRadius(i));
        SetSphere(spheres[selectedA], atomA, ellipsoidA is null ? ElementRadius(selectedA) : BallRadius(ellipsoidA));
        SetSphere(spheres[selectedB], atomB, ellipsoidB is null ? ElementRadius(selectedB) : BallRadius(ellipsoidB));
        (markedA, markedB) = (selectedA, selectedB);
        //for (var i = 0; i < spheres.Length; i++) // 261218Cl 変更前 (V3b)
        for (var i = 0; i < activeAtoms; i++) // 261218Cl 変更 (V3b、D467): 表示している原子だけ (位置の配列は先頭の activeAtoms 個)
        {
            var o = new Vector3d(x[i], y[i], z[i]) - centre;
            var s = spheres[i];
            s.Rendered = true; // 261218Cl 追加 (I70-D D477): 表示の失敗で隠した球を戻す
            s.ObjectMatrix.Row3 = new Vector4((float)o.X, (float)o.Y, (float)o.Z, 1);
            s.Origin = o;
            s.CircumscribedSphereCenter = new Vector4d(o, 1);
        }
        SetEllipses(0, ellipsoidA, centre); // 261217Cl 追加 (V1b)
        SetEllipses(3, ellipsoidB, centre);
        var frame = new Matrix4((float)a.X, (float)a.Y, (float)a.Z, 0, (float)b.X, (float)b.Y, (float)b.Z, 0, (float)c.X, (float)c.Y, (float)c.Z, 0, 0, 0, 0, 1);
        var corner = 0.0; // 枠の中心から 8 頂点までの最大の距離 (三斜でも外接球になる。D326・P287)
        foreach (var (sa, sb) in new[] { (1, 1), (1, -1), (-1, 1), (-1, -1) })
            corner = Math.Max(corner, 0.5 * new Vector3d(a.X + sa * b.X + sb * c.X, a.Y + sa * b.Y + sb * c.Y, a.Z + sa * b.Z + sb * c.Z).Length);
        outerRadiusA = corner; // 261217Cl 追加 (V1b)
        foreach (var line in frameEdges)
            (line.Rendered, line.ObjectMatrix, line.CircumscribedSphereCenter, line.CircumscribedSphereRadius) = (true, frame, new Vector4d(0, 0, 0, 1), corner); // 261218Cl 変更 (I70-D D477): 隠した枠を戻す
        var showLow = lowEdgeA is > 0;
        var edge = (float)(lowEdgeA ?? 0);
        foreach (var line in lowFrameEdges)
        {
            line.Rendered = showLow;
            (line.ObjectMatrix, line.CircumscribedSphereCenter, line.CircumscribedSphereRadius) = (Matrix4.CreateScale(edge), new Vector4d(0, 0, 0, 1), edge * Math.Sqrt(3) / 2);
        }
        gl!.Render();
        // 261217Cl 追加 (V1b): 最初の描画の後に、選択と画像を許す
        if (!sceneDrawn)
        {
            sceneDrawn = true;
            UpdateTools();
        }
    }

    /// <summary>261218Cl 追加 (多元素化 E5): 原子ごとの種 (単元素は null) と種ごとの球の半径 (Å) を替える (表示元の交換のとき。選択は次の UpdateScene で付け直す)</summary>
    public void SetSpecies(int[]? species, double[] radiiA)
    {
        (speciesOfAtoms, speciesRadiiA, markedA, markedB) = (species, radiiA, -1, -1);
        for (var i = 0; i < spheres.Length; i++) SetSphere(spheres[i], ElementMaterial(i), ElementRadius(i));
    }

    // 261218Cl 追加 (E5): 原子 i の元素の色と半径
    Material ElementMaterial(int i) => speciesOfAtoms is { } s && i < s.Length && s[i] == 1 ? elementB : plain;
    double ElementRadius(int i) => speciesRadiiA[speciesOfAtoms is { } s && i < s.Length ? s[i] : 0];

    /// <summary>261217Cl 追加 (V1b、I56-D D337・D343・I56-P P301): 球の色と半径 (ObjectMatrix の上 3 行・Radius・半径のベクトル・外接球をそろえる)</summary>
    static void SetSphere(Sphere s, Material material, double radius)
    {
        s.Material = material;
        var r = (float)radius;
        (s.ObjectMatrix.Row0, s.ObjectMatrix.Row1, s.ObjectMatrix.Row2) = (new Vector4(r, 0, 0, 0), new Vector4(0, r, 0, 0), new Vector4(0, 0, r, 0));
        s.Radius = radius;
        (s.RadiusVector1, s.RadiusVector2, s.RadiusVector3) = (new Vector3d(radius, 0, 0), new Vector3d(0, radius, 0), new Vector3d(0, 0, radius));
        s.CircumscribedSphereRadius = radius;
    }

    /// <summary>261217Cl 追加 (V1b、I56-P P301): 楕円体を出している原子の球の半径 = min(0.25 Å, 0.6 × 最短の半軸)。出していなければ通常の大きさ</summary>
    static double BallRadius(EllipsoidShape? e) => e is { } s ? Math.Min(0.25, 0.6 * Math.Min(s.HalfAxes[0].Length, Math.Min(s.HalfAxes[1].Length, s.HalfAxes[2].Length))) : SphereRadiusA;

    /// <summary>261217Cl 追加 (V1b): 楕円の 3 本 (first から) を、半軸 3 本と中心 (超格子の中心を引く) で置く。null なら隠す</summary>
    void SetEllipses(int first, EllipsoidShape? shape, Vector3d centre)
    {
        for (var k = 0; k < 3; k++)
        {
            var line = ellipses[first + k];
            line.Rendered = shape is not null;
            if (shape is not { } e) continue;
            var o = new Vector3d(e.Centre.X, e.Centre.Y, e.Centre.Z) - centre;
            var (u, v, w) = (e.HalfAxes[0], e.HalfAxes[1], e.HalfAxes[2]);
            line.ObjectMatrix = new Matrix4((float)u.X, (float)u.Y, (float)u.Z, 0, (float)v.X, (float)v.Y, (float)v.Z, 0, (float)w.X, (float)w.Y, (float)w.Z, 0, (float)o.X, (float)o.Y, (float)o.Z, 1);
            line.Material = new Material(e.Color.ToArgb());
            line.CircumscribedSphereCenter = new Vector4d(o, 1);
            line.CircumscribedSphereRadius = Math.Max(u.Length, Math.Max(v.Length, w.Length));
        }
    }

    /// <summary>261218Cl 追加 (V3b、I69-D D466・D467): 表示元を替えた (保存したファイルを開いた・閉じた)。先頭の atomCount 個の球だけを描き (残りは Rendered = false)、
    /// 視野を超格子の一辺 edgeA に合わせて Fit し直す。新しい表示元を最初に描くまで、当たり判定と画像の取得を止める (前の配置が GL に残っているため)。
    /// 261218Cl 変更 (I70-D D482・I71-D D489): すべて隠してから Fit するので、描いても空の絵 (古い配置・枠・楕円体を出さない。最初に配置を描くのは次の UpdateScene)。
    /// 261218Cl 追加 (I70-D D477): blank なら球・枠・楕円体をすべて隠して空の絵を描く (配置を計算できなかったとき。視野は替えない)</summary>
    //public void ResetScene(double edgeA, int atomCount) // 261218Cl 変更前 (I70)
    public void ResetScene(double edgeA, int atomCount, bool blank = false)
    {
        if (atomCount < 2 || atomCount > spheres.Length) throw new ArgumentOutOfRangeException(nameof(atomCount), atomCount, $"The viewer shows 2 to {spheres.Length} atoms.");
        (initialEdgeA, activeAtoms, sceneDrawn) = (edgeA, atomCount, false);
        //for (var i = 0; i < spheres.Length; i++) spheres[i].Rendered = i < atomCount; // 261218Cl 変更前 (I70)
        // 261218Cl 変更 (I71-D D487・D489): 球・枠・低温の枠・楕円体をいったんすべて隠す (次の UpdateScene が要るものを戻す)。
        // こうすれば Fit の描画や、次の UpdateScene までの Paint・Resize の描画も空の絵で、古い配置は出ない (SkipRendering を退避しない)
        foreach (var s in spheres) s.Rendered = false;
        foreach (var line in (Lines[])[.. frameEdges, .. lowFrameEdges, .. ellipses]) line.Rendered = false;
        UpdateTools();
        if (!blank)
        {
            outerRadiusA = edgeA * Math.Sqrt(3) / 2;
            buttonFit_Click(null, EventArgs.Empty); // 向き・中心・視野を戻す (GL の失敗は中で 3D の窓だけを無効にする)
            return;
        }
        if (!CanRender) return;
        try
        {
            gl!.Render();
        }
        catch (Exception ex)
        {
            DisableGL($"3D drawing failed: {ex.Message}"); // 空の絵の失敗も 3D の窓だけに閉じ込める (D356)
        }
    }

    /// <summary>261217Cl 追加 (V1b、I56-D D350・I56-P P311): 視野の幅 = 1.15 × 枠の外接球の直径 × max(1, 幅/高さ) (横長の窓でも短辺に収める)</summary>
    double FitWidth() => gl is { ClientSize: { Width: > 0, Height: > 0 } size } ? 2.3 * outerRadiusA * Math.Max(1, (double)size.Width / size.Height) : 2.3 * outerRadiusA;

    /// <summary>261217Cl 追加 (V1b、I56-D D350): 初期の向き・中心・投影・視点・視野へ戻す。
    /// I57-D D356: 各 setter が描くので、まとめて設定して最後に 1 回だけ描く。GL の失敗は 3D の窓だけを無効にする</summary>
    void buttonFit_Click(object? sender, EventArgs e)
    {
        if (gl is null || glFailed) return;
        try
        {
            var skip = gl.SkipRendering;
            gl.SkipRendering = true;
            try
            {
                gl.ProjectionMode = GLControlAlpha.ProjectionModes.Orhographic;
                gl.ViewFrom = new Vector3d(0, 0, 4 * initialEdgeA);
                gl.ProjCenter = new Vector2d(0, 0);
                gl.ProjWidth = FitWidth();
                gl.WorldMatrix = InitialWorld;
            }
            finally
            {
                gl.SkipRendering = skip;
            }
            gl.Render();
        }
        catch (Exception ex)
        {
            DisableGL($"3D drawing failed: {ex.Message}");
        }
        //controller.MarkSceneDirty(); // 視野だけの変更なので、上の Render で足りる (I58-D D367)
    }

    /// <summary>261217Cl 追加 (V1b、I56-D D336・D337): 左ダブルクリックで A、Shift + 左ダブルクリックで B。最後に描いた球 (中心 = Origin、半径 = Radius) に対して当たり判定し、ID だけを Controller へ</summary>
    void gl_MouseDown(object? sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left || e.Clicks != 2 || !CanRender || !sceneDrawn || gl is null) return;
        if (RayPick.Normalized(e.X, e.Y, gl.ClientSize.Width, gl.ClientSize.Height) is not { } click) return;
        var m = gl.WorldMatrix * gl.ViewMatrix * gl.ProjMatrix; // 行ベクトルの規約: クリップ座標 = (x, y, z, 1)·World·View·Proj
        double[] matrix = [m.M11, m.M12, m.M13, m.M14, m.M21, m.M22, m.M23, m.M24, m.M31, m.M32, m.M33, m.M34, m.M41, m.M42, m.M43, m.M44];
        if (RayPick.Ray(matrix, click.X, click.Y) is not { } ray) return;
        //var n = spheres.Length; // 261218Cl 変更前 (V3b、D467: 描いていない球を拾わない)
        var n = activeAtoms;
        var (x, y, z, r) = (new double[n], new double[n], new double[n], new double[n]);
        for (var i = 0; i < n; i++) (x[i], y[i], z[i], r[i]) = (spheres[i].Origin.X, spheres[i].Origin.Y, spheres[i].Origin.Z, spheres[i].Radius);
        var id = RayPick.Nearest(ray.Near, ray.Far, x, y, z, r);
        if (id >= 0) controller.Select(id, asB: (ModifierKeys & Keys.Shift) == Keys.Shift);
    }

    /// <summary>261217Cl 追加 (V1b、I56-D D349・I56-P P311): 見えている配置の画像 (描き直してから back buffer を読む)。下に説明を書く。取れなければ null</summary>
    Bitmap? CaptureImage()
    {
        if (!CanRender || !sceneDrawn || gl is null) return null;
        // 説明は GL に最後に描いた時点の値 (Controller が描き終えたときに控えたもの。I57-D D354・P314)
        using var image = gl.GenerateBitmap(renderBeforeRead: true); // 途中で投げても元の画像は捨てる (I57-D D360)
        if (image is null) return null;
        var caption = controller.ImageCaption;
        if (caption.Length == 0) return new Bitmap(image);
        using var font = new Font(FontFamily.GenericSansSerif, 9f);
        // 説明は画像の幅で折り返す (長い行が右で切れていた)
        const TextFormatFlags flags = TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix | TextFormatFlags.Left | TextFormatFlags.Top;
        var textWidth = Math.Max(1, image.Width - 8);
        var size = TextRenderer.MeasureText(caption, font, new Size(textWidth, int.MaxValue), flags);
        var framed = new Bitmap(image.Width, image.Height + size.Height + 8, PixelFormat.Format32bppArgb);
        try
        {
            using var g = Graphics.FromImage(framed);
            g.Clear(Color.White);
            g.DrawImage(image, 0, 0, image.Width, image.Height);
            TextRenderer.DrawText(g, caption, font, new Rectangle(4, image.Height + 4, textWidth, size.Height), Color.Black, flags);
            return framed;
        }
        catch
        {
            framed.Dispose(); // 作りかけの画像も捨てる (I57-D D360)
            throw;
        }
    }

    void buttonCopyImage_Click(object? sender, EventArgs e)
    {
        Bitmap? image = null;
        try
        {
            image = CaptureImage();
            //if (image is not null) Clipboard.SetImage(image); // 261217Cl 変更前 (I57-D D357: 取れなかったことも伝える)
            if (image is null) MessageBox.Show(this, "The image could not be taken (the 3D view is not drawn).", "MD Sandbox", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else Clipboard.SetImage(image);
        }
        catch (Exception ex)
        {
            //ShowInfo($"Copying the image failed: {ex.Message}"); // 261217Cl 変更前 (I57-D D357: 次の描画で消えていた。計算は止めない)
            MessageBox.Show(this, $"Copying the image failed: {ex.Message}", "MD Sandbox", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            image?.Dispose();
        }
    }

    void buttonSaveImage_Click(object? sender, EventArgs e)
    {
        Bitmap? image = null;
        try
        {
            image = CaptureImage(); // ダイアログの前に取る (ダイアログの間も計算は進む。D349)
            if (image is null)
            {
                MessageBox.Show(this, "The image could not be taken (the 3D view is not drawn).", "MD Sandbox", MessageBoxButtons.OK, MessageBoxIcon.Warning); // I57-D D357
                return;
            }
            using var dialog = new SaveFileDialog { Filter = "PNG image (*.png)|*.png", FileName = controller.ImageFileName };
            if (dialog.ShowDialog(this) == DialogResult.OK) image.Save(dialog.FileName, ImageFormat.Png);
        }
        catch (Exception ex)
        {
            //ShowInfo($"Saving the image failed: {ex.Message}"); // 261217Cl 変更前 (I57-D D357)
            MessageBox.Show(this, $"Saving the image failed: {ex.Message}", "MD Sandbox", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            image?.Dispose();
        }
    }

    #region 表示の操作 (261217Cl 追加 V1b)
    void comboBoxMagnification_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!skipEvents) controller.SetMagnification(comboBoxMagnification.SelectedIndex switch { 0 => 1, 2 => 5, 3 => 10, _ => 2 });
    }

    void checkBoxFollow_CheckedChanged(object? sender, EventArgs e)
    {
        if (!skipEvents) controller.SetFollowCenterOfMass(checkBoxFollow.Checked);
    }

    void comboBoxPeriodic_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!skipEvents) controller.SetPeriodic(comboBoxPeriodic.SelectedIndex switch { 1 => PeriodicDisplay.InCell, 2 => PeriodicDisplay.Continuous, _ => PeriodicDisplay.NearLatticePoint });
    }

    void checkBoxEllipsoids_CheckedChanged(object? sender, EventArgs e)
    {
        if (!skipEvents) controller.SetEllipsoids(checkBoxEllipsoids.Checked);
    }
    #endregion

    #region 再生の操作 (261218Cl 追加 V2)
    void buttonPlay_Click(object? sender, EventArgs e) => controller.ReplayPlayPause();

    void buttonPrevFrame_Click(object? sender, EventArgs e) => controller.ReplayStep(-1);

    void buttonNextFrame_Click(object? sender, EventArgs e) => controller.ReplayStep(+1);

    void buttonBeforeHeating_Click(object? sender, EventArgs e) => controller.ReplayBeforeHeating();

    void buttonLive_Click(object? sender, EventArgs e) => controller.ReplayLive();

    void comboBoxSpeed_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!skipEvents) controller.SetReplaySpeed(comboBoxSpeed.SelectedIndex switch { 0 => 0.5, 2 => 5, 3 => 20, _ => 2 });
    }

    /// <summary>利用者の操作 (ドラッグ・矢印キー・クリック) だけ。プログラムで値を替えても Scroll は出ない (再生を始めない。D379)</summary>
    void trackBarReplay_Scroll(object? sender, EventArgs e) => controller.ReplaySeekIndex(trackBarReplay.Value);

    void trackBarReplay_MouseDown(object? sender, MouseEventArgs e)
    {
        trackDragging = true;
        controller.ReplayTrack(true);
    }

    //void trackBarReplay_MouseUp(object? sender, MouseEventArgs e) // 261218Cl 変更前 (I60)
    //{
    //    trackDragging = false;
    //    controller.ReplayTrack(false);
    //}
    void trackBarReplay_MouseUp(object? sender, MouseEventArgs e) => EndReplayDrag();

    /// <summary>261218Cl 追加 (I60-D D394・I60-P P357): マウスの捕捉を失ったらドラッグを終える (MouseUp が届かない場合。自分への捕捉の付け直しは除く)</summary>
    void trackBarReplay_MouseCaptureChanged(object? sender, EventArgs e)
    {
        if (!trackBarReplay.Capture) EndReplayDrag();
    }

    /// <summary>261218Cl 追加 (I60-D D394・I60-P P357): トラックバーのドラッグを終える (MouseUp・捕捉の喪失・リセット・再生の解除から。何度呼んでもよい)</summary>
    public void EndReplayDrag()
    {
        if (!trackDragging) return;
        trackDragging = false;
        controller.ReplayTrack(false);
    }
    #endregion

    /// <summary>261217Cl 追加: GL の後片付け (context が生きている間に UI のスレッドで。共有の VAO は一度だけ消す)</summary>
    public void ReleaseScene()
    {
        sceneBuilt = false;
        gl?.DeleteAllObjects(); // 登録の途中で失敗した場合も、登録済みの分を消す (空なら何もしない。P290)
    }

    void FormMDViewer_FormClosing(object? sender, FormClosingEventArgs e)
    {
        e.Cancel = true;
        Hide();
    }

    //void FormMDViewer_VisibleChanged(object? sender, EventArgs e) => controller.MarkSceneDirty(); // 261217Cl 変更前 (V1b)
    void FormMDViewer_VisibleChanged(object? sender, EventArgs e)
    {
        controller?.MarkSceneDirty();
        UpdateTools(); // 261217Cl 追加 (V1b)
    }

    //void FormMDViewer_Resize(object? sender, EventArgs e) => controller.MarkSceneDirty(); // 261217Cl 変更前 (V1b)
    void FormMDViewer_Resize(object? sender, EventArgs e)
    {
        controller?.MarkSceneDirty();
        if (buttonFit is not null) UpdateTools(); // 261217Cl 追加 (V1b): 最小化の間は画像を取らない
    }
}
