#nullable enable
using System;
using System.Drawing;
using System.Windows.Forms;
using Crystallography;
using Crystallography.Controls;
using Crystallography.OpenGL;
using OpenTK.Mathematics;
using MdMatrix = ReciPro.Atomistics.Model.Matrix3d;

namespace ReciPro.MDSimulation;

/// <summary>261217Cl 追加 (MD Sandbox の試作 V1a、codex2 I54-D D306〜D309・I54-P P267・P268): MD の 3D の窓 (通常の Structure Viewer とは別の GL の窓。独立に回せる)。
/// 球 (原子ごとに 1 つ、既定の共有メッシュ) と超格子の枠 (12 辺) を最初に 1 回だけ登録し、以後は行列だけを書き換える (球を個別に消さない: 既定の球は VAO を共有する。G05)。
/// 球の中心は ObjectMatrix の 4 行目・Origin・外接球の中心をそろえて動かす (I54-D D308: G10 の共通の口は公開の後。ここは既定メッシュの球だけ)。
/// 枠は中心を原点にした単位の立方体の 12 辺を、行列 (行 = H の列) で超格子の形に伸ばす。低温の平均セルの枠 (薄い色、nc·ā) は低温の統計の結果が出てから。
/// 回転の中心を超格子の中心にするため、球と枠の両方から H·(½, ½, ½) を引く。単位は Å。Sphere.DefaultSlices は変えない (通常の Viewer の品質の設定と共有。G06)。
/// GL が使えない (無効化・初期化の失敗) ときは 3D だけを諦め、数値とグラフは続ける (D306)。× は隠すだけ。
/// I55 の直し: 描画の失敗でも GL の部品を外して 3D だけを無効にする (D321)。登録の途中で失敗しても片付けは試みる (P290)。視点は Å の尺度で遠くに置く (透視投影に切り替えても欠けない。D324・P286)。
/// 既定メッシュの検査は 0 でない中心で作って 4 行目を確かめる (D325・P288)。枠の外接球は 8 頂点の最大の距離 (D326・P287)。閉じる操作は理由に依らず隠す (本当の終了は FormBase。D320・P289)</summary>
internal partial class FormMDViewer : FormBase
{
    const double SphereRadiusA = 1.0;
    readonly MDViewerController controller;
    readonly Sphere[] spheres;
    readonly Lines[] frameEdges = new Lines[12], lowFrameEdges = new Lines[12];
    readonly double initialEdgeA;
    GLControlAlpha? gl;
    bool glFailed, sceneBuilt;

    /// <summary>261217Cl 追加: 原子数・色を変える 2 原子 (距離を測る対)・初期の超格子の一辺 (視野の大きさ)</summary>
    public FormMDViewer(MDViewerController controller, int atomCount, int pairA, int pairB, double initialEdgeA)
    {
        InitializeComponent();
        this.controller = controller;
        this.initialEdgeA = initialEdgeA;
        var plain = new Material(Color.FromArgb(150, 175, 210).ToArgb());
        var marked = new Material(Color.FromArgb(230, 120, 40).ToArgb());
        spheres = new Sphere[atomCount];
        var probe = new Vector3d(1, 2, 3);
        for (var i = 0; i < atomCount; i++)
        {
            spheres[i] = new Sphere(probe, SphereRadiusA, i == pairA || i == pairB ? marked : plain, DrawingMode.Surfaces);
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
    public bool CanRender => Visible && WindowState != FormWindowState.Minimized && gl is not null && !glFailed && sceneBuilt;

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
            (gl.AllowMouseRotation, gl.AllowMouseScaling, gl.AllowMouseTranslating, gl.Name) = (true, true, true, "glControlMD");
            gl.ProjectionMode = GLControlAlpha.ProjectionModes.Orhographic;
            gl.ViewFrom = new Vector3d(0, 0, 4 * initialEdgeA); // 既定 (0, 0, 20) は Å の超格子より近い (D324・P286)
            gl.ProjWidth = initialEdgeA * Math.Sqrt(3) * 1.15;
            gl.RotationMode = GLControlAlpha.RotationModes.Object;
            gl.Dock = DockStyle.Fill;
            gl.LightPosition = new Vector3d(100, 100, 100);
            gl.DepthCueing = (false, 0, 0);
            gl.WorldMatrix = Matrix4d.CreateRotationY(-0.12) * Matrix4d.CreateRotationX(0.09); // [001] から少し傾けた向き (原子の列が見え、振動は列の太りとして見える)
            if (gl.Program < 1)
            {
                ShowUnavailable("OpenGL could not be initialised.");
                return;
            }
            gl.AddObjects(spheres);
            gl.AddObjects(frameEdges);
            gl.AddObjects(lowFrameEdges);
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
            gl.Visible = false;
            panelGL.Controls.Remove(gl);
        }
        ShowUnavailable(message);
    }

    void ShowUnavailable(string message)
    {
        glFailed = true;
        labelUnavailable.Text = message + " The calculation and the graphs continue.";
        labelUnavailable.Visible = true;
        labelUnavailable.BringToFront();
    }

    /// <summary>261217Cl 追加: 表示の位置 (Å) と、いまのセル・低温の平均セルの一辺 (無ければ null) で描き直す (UI のスレッド)</summary>
    public void UpdateScene(double[] x, double[] y, double[] z, MdMatrix h, double? lowEdgeA)
    {
        if (!CanRender) return;
        var (a, b, c) = (h.Column0, h.Column1, h.Column2);
        var centre = new Vector3d(0.5 * (a.X + b.X + c.X), 0.5 * (a.Y + b.Y + c.Y), 0.5 * (a.Z + b.Z + c.Z));
        for (var i = 0; i < spheres.Length; i++)
        {
            var o = new Vector3d(x[i], y[i], z[i]) - centre;
            var s = spheres[i];
            s.ObjectMatrix.Row3 = new Vector4((float)o.X, (float)o.Y, (float)o.Z, 1);
            s.Origin = o;
            s.CircumscribedSphereCenter = new Vector4d(o, 1);
        }
        var frame = new Matrix4((float)a.X, (float)a.Y, (float)a.Z, 0, (float)b.X, (float)b.Y, (float)b.Z, 0, (float)c.X, (float)c.Y, (float)c.Z, 0, 0, 0, 0, 1);
        var corner = 0.0; // 枠の中心から 8 頂点までの最大の距離 (三斜でも外接球になる。D326・P287)
        foreach (var (sa, sb) in new[] { (1, 1), (1, -1), (-1, 1), (-1, -1) })
            corner = Math.Max(corner, 0.5 * new Vector3d(a.X + sa * b.X + sb * c.X, a.Y + sa * b.Y + sb * c.Y, a.Z + sa * b.Z + sb * c.Z).Length);
        foreach (var line in frameEdges)
            (line.ObjectMatrix, line.CircumscribedSphereCenter, line.CircumscribedSphereRadius) = (frame, new Vector4d(0, 0, 0, 1), corner);
        var showLow = lowEdgeA is > 0;
        var edge = (float)(lowEdgeA ?? 0);
        foreach (var line in lowFrameEdges)
        {
            line.Rendered = showLow;
            (line.ObjectMatrix, line.CircumscribedSphereCenter, line.CircumscribedSphereRadius) = (Matrix4.CreateScale(edge), new Vector4d(0, 0, 0, 1), edge * Math.Sqrt(3) / 2);
        }
        gl!.Render();
    }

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

    void FormMDViewer_VisibleChanged(object? sender, EventArgs e) => controller.MarkSceneDirty();

    void FormMDViewer_Resize(object? sender, EventArgs e) => controller.MarkSceneDirty();
}
