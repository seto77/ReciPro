#region using
using Crystallography.OpenGL;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using C4 = OpenTK.Mathematics.Color4;
using M3d = OpenTK.Mathematics.Matrix3d;
using V3 = OpenTK.Mathematics.Vector3d;
using V4 = OpenTK.Mathematics.Vector4d;
using OpenTK.Mathematics;
using System.Collections.Concurrent;
// using ZLinq; // 261111Cl 削除: ZLinq を外したため
#endregion

namespace ReciPro;

public partial class FormStructureViewer : FormBase
{
    #region フィールド、プロパティ、

    private enum TransparencyModes { ZSORT, DDP, PPLL } // (260319Ch) UI 上の index ではなく論理モードで透明描画を扱う

    private static readonly List<int> neighborKeys = [];

    public Crystal Crystal;

    public FormMain formMain;
    //private FormAtom formAtom;

    /// <summary>原子位置をシフトさせるベクトル. 単位格子の描画も、このベクトルに従ってシフトする</summary>
    private V3 shift;

    private Matrix3d axes;
    private List<(V4 prm, Color color)> bounds;

    public List<GLObject> GLObjects = [];
    private readonly ParallelQuery<GLObject> GLObjectsP;

    public readonly Lock lockObj1 = new();
    public readonly Lock lockObj2 = new();
    public readonly Lock lockObj3 = new();


    private bool skipSetCrystal = false;

    public bool SkipEvent { get; set; } = false;

    private BoundControl boundControl;
    private LatticePlaneControl latticePlaneControl;
    private AtomControl atomControl;
    private BondInputControl bondControl;

    private readonly List<GLControlAlpha> legendControls = [];
    private readonly List<Label> legendLabels = [];
    private readonly List<FlowLayoutPanel> legendPanels = [];

    private readonly Stopwatch sw = new();

    private ParallelQuery<(int Index, V3 Pos, Material Mat, double Radius)> enabledAtomsP;
    private Atoms[] enabledAtoms;

    private GLControlAlpha glControlLight;
    private GLControlAlpha glControlMain;
    private GLControlAlpha glControlMainZsort;
    private GLControlAlpha glControlMainDDP;
    private GLControlAlpha glControlMainPPLL;
    private GLControlAlpha glControlAxes;
    private readonly List<object> transparencyModeItems = []; // (260319Ch) comboBoxTransparency の元ラベルを保持し、DDP の表示/非表示を切り替える
    private ToolStripMenuItem enableDDPToolStripMenuItem = null;
    private bool ddpDeveloperModeEnabled = false;
    private bool updatingTransparencyModeItems = false;
    //private bool updatingProjWidthBox = false; // (260629Ch) → 260703Cl 削除: 既存の SkipEvent イディオムに一本化

    #endregion

    #region ローカルクラス
    private class atomID(in int index, in bool isInside, in int cellKey)
    {
        /// <summary>Boundsの内部かどうか</summary>
        public bool IsInside = isInside;
        /// <summary>結晶構造ファイルの何番目の原子か (等価なものは同じ番号になる)</summary>
        public int Index = index;
        /// <summary>所属しているセルの場所</summary>
        public int CellKey = cellKey;

        public static int ComposeKey(int a, int b, int c) => a * 512 * 512 + b * 512 + c;
        public static int ComposeKey(V3 v) => ComposeKey((short)v.X, (short)v.Y, (short)v.Z);
    }

    private class bondID(in int serialNumber1, in int serialNumber2)
    {
        public readonly int SerialNumber1 = serialNumber1, SerialNumber2 = serialNumber2;
    }

    private class cellID { }
    /// <summary>261105Cl 追加: 副格子 (Show Subcell) の線。cellID の一種なので単位胞と一緒に消される。3D モデル出力には含めない</summary>
    private class subCellID : cellID { }
    private class latticeID { }
    private class boundsID { }
    private class symmetryID { } // (260506Ch) 対称要素 GLObject を既存の原子・結合・格子タグと分離する
    /// <summary>261105Cl 追加: 配位多面体を面 (Polygon) に分解して描くとき、各面に分解前の Polyhedron を持たせる (3D モデル出力が閉じた立体として使う)</summary>
    private class polyhedronID(Polyhedron source) { public readonly Polyhedron Source = source; }
    #endregion

    #region コンストラクタ

    public FormStructureViewer()
    {
        InitializeComponent();
        HelpPage = "5-structure-viewer"; //260529Cl 追加
        // 260731Cl 追加: ダークモード時は凡例パネルの背景をフォーム背景 (SystemColors.Control = #202020) に合わせる。
        // (Designer では White 固定。中の Label 文字色は ambient 継承でダーク時に白へ再マップされる)
        if (Application.IsDarkModeEnabled)
            flowLayoutPanelLegend.BackColor = SystemColors.Control;
        GLObjectsP = GLObjects.AsParallel();

        if (neighborKeys.Count != 0) return; // 261105Cl 追加: static なので、2 個目のインスタンス (撮影ハーネスの生成など) で 27 個ずつ重複し、結合・多面体の頂点が二重に数えられていた
        for (int a = -1; a < 2; a++)
            for (int b = -1; b < 2; b++)
                for (int c = -1; c < 2; c++)
                    neighborKeys.Add(atomID.ComposeKey(a, b, c));
    }

    private void FormStructureViewer_Load(object sender, EventArgs e)
    {
        if (DesignMode) return;

        initializeDdpDeveloperMenu(); // (260319Ch) DDP は通常 UI では隠し、Tool メニューから開発者向けに切り替える

        #region デザイナが壊れないようにここでGLコントロールを追加

        // glControlAxes
        glControlAxes = new GLControlAlpha
        {
            AllowMouseRotation = false,
            AllowMouseScaling = false,
            AllowMouseTranslating = false,
            BorderStyle = BorderStyle.Fixed3D,
            MaxHeight = 1,
            MaxWidth = 1,
            Name = "glControlAxes",
            NodeCoefficient = 1,
            ProjectionMode = GLControlAlpha.ProjectionModes.Orhographic,
            ProjWidth = 4D,
            RotationMode = GLControlAlpha.RotationModes.Object,
            TranslatingMode = GLControlAlpha.TranslatingModes.View,
            Location = new Point(0, 0),
            Size = new Size(numericBoxAxesSize.ValueInteger, numericBoxAxesSize.ValueInteger),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left
        };
        glControlAxes.MouseMove += glControlAxes_MouseMove;
        glControlAxes.SuspendLayout();

        // glControlLight
        glControlLight = new GLControlAlpha
        {
            AllowMouseRotation = false,
            AllowMouseScaling = false,
            AllowMouseTranslating = false,
            BorderStyle = BorderStyle.Fixed3D,
            MaxHeight = 1,
            MaxWidth = 1,
            Name = "glControlLight",
            NodeCoefficient = 1,
            ProjectionMode = GLControlAlpha.ProjectionModes.Orhographic,
            ProjWidth = 4D,
            RotationMode = GLControlAlpha.RotationModes.Object,
            TranslatingMode = GLControlAlpha.TranslatingModes.View,
            Location = new Point(0, 0),
            Size = new Size(numericBoxLightSize.ValueInteger, numericBoxLightSize.ValueInteger),
            Anchor = AnchorStyles.Top | AnchorStyles.Left
        };
        glControlLight.SuspendLayout();
        glControlLight.MouseMove += glControlLight_MouseMove;

        // glControlMainZsort
        glControlMainZsort = new GLControlAlpha
        {
            AllowMouseRotation = false,
            AllowMouseScaling = true,
            AllowMouseTranslating = true,
            BorderStyle = BorderStyle.Fixed3D,
            MaxHeight = 1,
            MaxWidth = 1,
            Name = "glControlMainZsort",
            NodeCoefficient = 1,
            ProjectionMode = GLControlAlpha.ProjectionModes.Orhographic,
            ProjWidth = 4D,
            RotationMode = GLControlAlpha.RotationModes.Object,
            TranslatingMode = GLControlAlpha.TranslatingModes.View,
            Dock = DockStyle.Fill
        };
        glControlMainZsort.SuspendLayout();
        glControlMainZsort.MouseDown += glControlMain_MouseDown;
        glControlMainZsort.MouseMove += glControlMain_MouseMove;
        glControlMainZsort.ProjWidthChanged += glControlMain_ProjWidthChanged; // 260703Cl 追加: ズーム操作(右ドラッグ/ホイール)で numericBoxProjWidth を同期
        glControlMainZsort.ProjectionModeChanged += glControlMain_ProjectionModeChanged; // 261105Cl 追加: CTRL+右ダブルクリックの投影モード切替をコンボへ反映

        // 261209Cl 変更 (ReciPro issue #75、作者の決定「遅らせる」): DDP・PPLL の主表示は、透明描画の方式でそれを初めて選んだときに作る (createMainControl)。
        //  旧は開くたびに両方を作っており、PPLL は GL 4.3 のシェーダーの準備と約 844 MiB の確保まで行っていた (AMD の APU で開いた瞬間に落ちる疑い)。旧のコードは下に残す
        //// glControlMainDDP
        //glControlMainDDP = new GLControlAlpha(GLControlAlpha.FragShaders.DDP) // (260319Ch) DDP を StructureViewer の比較対象へ追加
        //{
        //    AllowMouseRotation = false,
        //    AllowMouseScaling = true,
        //    AllowMouseTranslating = true,
        //    BorderStyle = BorderStyle.Fixed3D,
        //    MaxHeight = 1440,
        //    MaxWidth = 2560,
        //    Name = "glControlMainDDP",
        //    NodeCoefficient = 1,
        //    ProjectionMode = GLControlAlpha.ProjectionModes.Orhographic,
        //    ProjWidth = 4D,
        //    RotationMode = GLControlAlpha.RotationModes.Object,
        //    TranslatingMode = GLControlAlpha.TranslatingModes.View,
        //    PostAntiAliasing = GLControlAlpha.PostAntiAliasingModes.FXAA, // (260319Ch) DDP でも MSAA の代わりに軽い後段 FXAA を既定で試す
        //    Dock = DockStyle.Fill
        //};
        //glControlMainDDP.SuspendLayout();
        //glControlMainDDP.MouseDown += glControlMain_MouseDown;
        //glControlMainDDP.MouseMove += glControlMain_MouseMove;
        //glControlMainDDP.ProjWidthChanged += glControlMain_ProjWidthChanged; // 260703Cl 追加
        //glControlMainDDP.ProjectionModeChanged += glControlMain_ProjectionModeChanged; // 261105Cl 追加
        //glControlMainDDP.Visible = false;

        //#region ARM64環境の対応待ちのため、PPLLは一旦コメントアウト (2025/12/10)
        ////glControlMainPPLL = new GLControlAlpha();
        ////comboBoxTransparency.Enabled = false;
        //glControlMainPPLL = new GLControlAlpha(GLControlAlpha.FragShaders.PPLL) // (260319Ch) ZSORT/PPLL 切替テストのため PPLL control を復帰
        //{
        //    AllowMouseRotation = false,
        //    AllowMouseScaling = true,
        //    AllowMouseTranslating = true,
        //    BorderStyle = BorderStyle.Fixed3D,
        //    MaxHeight = 1440,
        //    MaxWidth = 2560,
        //    Name = "glControlMainPPLL",
        //    NodeCoefficient = 10,
        //    ProjectionMode = GLControlAlpha.ProjectionModes.Orhographic,
        //    ProjWidth = 4D,
        //    RotationMode = GLControlAlpha.RotationModes.Object,
        //    TranslatingMode = GLControlAlpha.TranslatingModes.View,
        //    PostAntiAliasing = GLControlAlpha.PostAntiAliasingModes.FXAA, // (260319Ch) PPLL は MSAA の代わりに軽い後段 FXAA を既定で試す
        //    Dock = DockStyle.Fill
        //};
        comboBoxTransparency.Enabled = true; // (260319Ch) PPLL 非対応環境では SelectedIndexChanged 側で警告して ZSORT に戻す
        //glControlMainPPLL.SuspendLayout();
        //glControlMainPPLL.MouseDown += glControlMain_MouseDown;
        //glControlMainPPLL.MouseMove += glControlMain_MouseMove;
        //glControlMainPPLL.ProjWidthChanged += glControlMain_ProjWidthChanged; // 260703Cl 追加
        //glControlMainPPLL.ProjectionModeChanged += glControlMain_ProjectionModeChanged; // 261105Cl 追加
        //glControlMainPPLL.Visible = false;
        //#endregion

        glControlMain = glControlMainZsort;

        splitContainer1.SuspendLayout();
        splitContainer1.Panel1.Controls.Add(glControlAxes);
        splitContainer1.Panel1.Controls.Add(glControlLight);
        splitContainer1.Panel1.Controls.Add(glControlMainZsort);
        glControlAxes.Location = new Point(0, glControlMain.Height - glControlAxes.Height);

        #endregion

        #region GLコントロールの初期化
        glControlLight.AddObjects(new Sphere(new V3(0, 0, 0), 1.0, new Material(C4.Gray), DrawingMode.Surfaces));
        glControlMain.LightPosition = glControlLight.LightPosition = glControlAxes.LightPosition = new V3(100, 100, 100);
        glControlMain.ViewFrom = glControlLight.ViewFrom = glControlAxes.ViewFrom = new V3(0, 0, 50);
        glControlLight.ProjWidth = 2.2;
        glControlAxes.ProjWidth = 2.6;
        glControlMain.ProjWidth = 3f; // (260629Ch) numericBoxProjWidth と同期する基準値 (260703Cl set 時の ProjWidthChanged イベントで同期される)
        //UpdateProjWidthBoxFromProjection(); // (260629Ch) → 260703Cl 削除: ProjWidthChanged イベントに一本化

        glControlMainZsort.ToolTip = "Main viewer\r\n" +
            "  Left drag: Rotate objects\r\n" +
            "  Right drag up/down: Zoom in/out\r\n" +
            "  Wheel up/down: Zoom in/out\r\n" +
            "  Middle drag: Drag the image";

        glControlLight.ToolTip = "Light direction\r\n" +
            "  Left drag: Change the light direction";

        glControlAxes.ToolTip = "Crystal axes\r\n" +
            "  Left drag: Rotate objects";

        #endregion

        #region ビデオカードの設定
        foreach (var info in GLControlAlpha.GraphicsInfo)
        {
            labelGraphicsCard.Text += info.Product + "  ";
            labelGraphicsDriver.Text += info.Version + "  ";
        }
        //labelOpenGLversion.Text += GLControlAlpha.VersionStr;
        labelOpenGLversion.Text += $"{GLControlAlpha.VersionStr} (required {GLControlAlpha.VersionForZsortStr}+)"; // (260319Ch) 通常描画の下限を UI 上でも明示

        //260718Cl 変更: ToLower の一時文字列列を作らず OrdinalIgnoreCase 比較に
        if (GLControlAlpha.GraphicsInfo.Any(g => g.Product.Contains("nvidia", StringComparison.OrdinalIgnoreCase) || g.Product.Contains("amd", StringComparison.OrdinalIgnoreCase)))
            comboBoxRenderingQuality.SelectedIndex = 1;
        else
            comboBoxRenderingQuality.SelectedIndex = 0;

        // 261216Cl 変更前: 下の 2 行は、主窓・回転の窓など先に作られた窓の既定の球・円柱の VAO の登録まで消していた (G04)。
        // 登録の鍵は窓ごとに一意の CacheKey を含むので、消さなくても取り違えは起きない (この窓は起動時に 1 回だけ作られ、閉じても隠れるだけ)
        //Sphere.DefaultDictionary.Clear();
        //Cylinder.DefaultDictionary.Clear();

        #endregion

        #region 各種ユーザーコントロールの追加

        boundControl = formMain.crystalControl.boundControl;
        latticePlaneControl = formMain.crystalControl.latticePlaneControl;
        atomControl = formMain.crystalControl.atomControl;
        bondControl = formMain.crystalControl.bondControl;

        tabPageBond.SuspendLayout();
        tabPageBond.Controls.Add(bondControl);
        tabPageBoundPlane.SuspendLayout();
        tabPageBoundPlane.Controls.Add(boundControl);
        tabPageLatticePlane.SuspendLayout();
        tabPageLatticePlane.Controls.Add(latticePlaneControl);
        latticePlaneControl.BringToFront();


        boundControl.ItemsChanged += BoundControl_BoundsChanged;
        latticePlaneControl.ItemsChanged += LatticePlaneControl_LatticePlaneChanged;
        bondControl.ItemsChanged += BondControl_BondsChanged;
        atomControl.ItemsChanged += AtomControl_ItemsChanged;
        atomControl.GLEnableChanged += AtomControl_GLEnableChanged;

        #endregion

        #region コントロールの追加設定

        flowLayoutPanelLegend.AutoSize = true;
        flowLayoutPanelLegend.SendToBack();

        tabControlBoundOption.ItemSize = new Size(0, 1);

        comboBoxProjectionMode.SelectedIndex = 0;
        // comboBoxTransparency.SelectedIndex = 0;
        rebuildTransparencyModeItems(TransparencyModes.ZSORT); // (260319Ch) DDP/PPLL 可否に応じて透明描画モード一覧を組み立て直す

        checkBoxDepthCueing_CheckedChanged(this, EventArgs.Empty);

        #endregion

        #region ResumuLayout()

        //glControlMainPPLL.ResumeLayout(); // 261209Cl 変更前 (2 行): DDP・PPLL は使うときに作る (createMainControl)
        //glControlMainDDP.ResumeLayout();

        glControlMainZsort.ResumeLayout();
        glControlLight.ResumeLayout();
        glControlAxes.ResumeLayout();
        splitContainer1.ResumeLayout();
        tabPageBond.ResumeLayout();
        tabPageBoundPlane.ResumeLayout();
        tabPageLatticePlane.ResumeLayout();
        #endregion

        SkipEvent = true;
        // 260521Cl: numericBoxClientWidth/Height → sizeControl1 へ置換
        //numericBoxClientWidth.Value = splitContainer1.Panel1.Width;
        //numericBoxClientHeight.Value = splitContainer1.Panel1.Height;
        sizeControl1.Value = new Size(splitContainer1.Panel1.Width, splitContainer1.Panel1.Height);
        SkipEvent = false;
    }

    private void FormStructureViewer_VisibleChanged(object sender, EventArgs e)
    {
        if (Visible)//現れたときメインウィンドウの結晶を表示する
        {
            if (formMain.crystalControl.Crystal != null)
                SetGLObjects(formMain.crystalControl.Crystal);
            formMain.toolStripButtonStructureViewer.Checked = true;
        }
        MoveAtomControl(Visible && tabControl.SelectedTab == tabPageAtom);
    }
    private void FormStructureViewer_FormClosing(object sender, FormClosingEventArgs e)
    {
        e.Cancel = true;
        formMain.toolStripButtonStructureViewer.Checked = false;
        this.Visible = false;
    }

    #endregion コンストラクタ

    #region 透明度のレンダリング関連
    private void initializeDdpDeveloperMenu()
    {
        if (enableDDPToolStripMenuItem != null)
            return;

        enableDDPToolStripMenuItem = new ToolStripMenuItem("Enable DDP")
        {
            Name = "enableDDPToolStripMenuItem",
            CheckOnClick = false,
            Enabled = GLControlAlpha.DdpEnabled
        };
        enableDDPToolStripMenuItem.Click += enableDDPToolStripMenuItem_Click;
        toolToolStripMenuItem.DropDownItems.Add(enableDDPToolStripMenuItem);

        if (transparencyModeItems.Count == 0)
            transparencyModeItems.AddRange(comboBoxTransparency.Items.Cast<object>());

        // ddpDeveloperModeEnabled = true; // (260319Ch) 旧案: DDP を常に表示していた
        //ddpDeveloperModeEnabled = !GLControlAlpha.PpllEnabled; // (260319Ch) PPLL が使えない環境では DDP を既定で出し、使える環境では隠す // 261209Cl 変更前
        ddpDeveloperModeEnabled = !GLControlAlpha.PpllEnabled && GLControlAlpha.DdpEnabled; // 261209Cl 変更: DDP も使えない (前の起動が DDP の準備中に落ちた) ときは出さない
        updateDdpDeveloperMenuState();
    }

    private void updateDdpDeveloperMenuState()
    {
        if (enableDDPToolStripMenuItem == null)
            return;

        enableDDPToolStripMenuItem.Checked = ddpDeveloperModeEnabled;
        enableDDPToolStripMenuItem.Text = "Enable DDP";
    }

    private TransparencyModes getTransparencyModeFromControl(GLControlAlpha control) =>
        control == glControlMainDDP ? TransparencyModes.DDP :
        control == glControlMainPPLL ? TransparencyModes.PPLL :
        TransparencyModes.ZSORT;

    private TransparencyModes getTransparencyModeFromComboIndex(int index)
    {
        if (index <= 0)
            return TransparencyModes.ZSORT;
        if (ddpDeveloperModeEnabled)
            return index == 1 ? TransparencyModes.DDP : TransparencyModes.PPLL;
        return TransparencyModes.PPLL;
    }

    private int getComboIndexFromTransparencyMode(TransparencyModes mode)
    {
        if (mode == TransparencyModes.DDP && !ddpDeveloperModeEnabled)
            mode = GLControlAlpha.PpllEnabled ? TransparencyModes.PPLL : TransparencyModes.ZSORT;
        if (mode == TransparencyModes.PPLL && !GLControlAlpha.PpllEnabled)
            mode = ddpDeveloperModeEnabled ? TransparencyModes.DDP : TransparencyModes.ZSORT;

        if (mode == TransparencyModes.ZSORT)
            return 0;
        if (ddpDeveloperModeEnabled)
            return mode == TransparencyModes.DDP ? 1 : 2;
        return 1;
    }

    private void rebuildTransparencyModeItems(TransparencyModes preferredMode)
    {
        if (transparencyModeItems.Count == 0)
            transparencyModeItems.AddRange(comboBoxTransparency.Items.Cast<object>());

        var targetIndex = getComboIndexFromTransparencyMode(preferredMode);
        updatingTransparencyModeItems = true;
        try
        {
            comboBoxTransparency.Items.Clear();
            comboBoxTransparency.Items.Add(transparencyModeItems[0]);
            if (ddpDeveloperModeEnabled)
                comboBoxTransparency.Items.Add(transparencyModeItems[1]);
            if (GLControlAlpha.PpllEnabled)
                comboBoxTransparency.Items.Add(transparencyModeItems[2]);
        }
        finally
        {
            updatingTransparencyModeItems = false;
        }

        comboBoxTransparency.SelectedIndex = targetIndex;
    }
    #endregion

    #region 結晶軸行列を設定
    private void initAxesMatrix()
    {
        axes.Row0 = new V3(Crystal.A_Axis.X, Crystal.B_Axis.X, Crystal.C_Axis.X);
        axes.Row1 = new V3(Crystal.A_Axis.Y, Crystal.B_Axis.Y, Crystal.C_Axis.Y);
        axes.Row2 = new V3(Crystal.A_Axis.Z, Crystal.B_Axis.Z, Crystal.C_Axis.Z);

        shift = axes.Column0 * numericBoxProjectionCenterX.Value
            + axes.Column1 * numericBoxProjectionCenterY.Value
            + axes.Column2 * numericBoxProjectionCenterZ.Value;
    }
    #endregion

    #region Bounds (境界面)を初期化
    private void initBounds()
    {
        sw.Restart();
        bounds = [];


        if (radioButtonBoundUnitCell.Checked)//境界条件としてUnit cellが選択されている場合
        {
            var inv = Matrix3d.Invert(axes);
            //bounds = // 261105Cl 変更前 (8 行): 範囲が (投影中心 − Center) ± Range になり、Center を正にすると −a (−b, −c) 側へ動いていた
            //    [
            //        (new V4(inv.Row0.Normalized(),1/inv.Row0.Length * (numericBoxACenter.Value + numericBoxARange.Value)) , Color.Red),
            //        (new V4(-inv.Row0.Normalized(),1/inv.Row0.Length *  -(numericBoxACenter.Value - numericBoxARange.Value)), Color.Red),
            //        (new V4(inv.Row1.Normalized(),1/inv.Row1.Length *  (numericBoxBCenter.Value + numericBoxBRange.Value)), Color.Green),
            //        (new V4(-inv.Row1.Normalized(),1/inv.Row1.Length * -(numericBoxBCenter.Value - numericBoxBRange.Value)), Color.Green),
            //        (new V4(inv.Row2.Normalized(),1/inv.Row2.Length * (numericBoxCCenter.Value + numericBoxCRange.Value)), Color.Blue),
            //        (new V4(-inv.Row2.Normalized(),1/inv.Row2.Length * -(numericBoxCCenter.Value - numericBoxCRange.Value)), Color.Blue),
            //    ];
            // 261105Cl 変更 (監査 H3): 範囲を (投影中心 + Center) ± Range にする (正の Center で +a, +b, +c の向きへ動く)。
            // 面は n·r' + D ≥ 0 が内側 (r' は投影中心からの座標)。u = inv.Row0·r' (投影中心から測った分率座標) として、+Row0 の面は u ≥ Center − Range、−Row0 の面は u ≤ Center + Range
            bounds =
                [
                    (new V4(inv.Row0.Normalized(),1/inv.Row0.Length * (numericBoxARange.Value - numericBoxACenter.Value)) , Color.Red),
                    (new V4(-inv.Row0.Normalized(),1/inv.Row0.Length * (numericBoxARange.Value + numericBoxACenter.Value)), Color.Red),
                    (new V4(inv.Row1.Normalized(),1/inv.Row1.Length * (numericBoxBRange.Value - numericBoxBCenter.Value)), Color.Green),
                    (new V4(-inv.Row1.Normalized(),1/inv.Row1.Length * (numericBoxBRange.Value + numericBoxBCenter.Value)), Color.Green),
                    (new V4(inv.Row2.Normalized(),1/inv.Row2.Length * (numericBoxCRange.Value - numericBoxCCenter.Value)), Color.Blue),
                    (new V4(-inv.Row2.Normalized(),1/inv.Row2.Length * (numericBoxCRange.Value + numericBoxCCenter.Value)), Color.Blue),
                ];

        }
        else//Planeが選択されている場合
        {
            foreach (var bc in boundControl.GetAll().Where(b => b.Enabled && b.PlaneParams != null && b.Index != (0, 0, 0)))
                foreach (var (X, Y, Z, D) in bc.PlaneParams)
                    //bounds.Add((new V4(X, Y, Z, D), bc.Color)); // 261106Cl 変更前: 面 (n, D) をそのまま「n·r + D ≥ 0 が内側」として使い、面は投影中心から −n の側にあった
                    bounds.Add((new V4(-X, -Y, -Z, D), bc.Color)); // 261106Cl 変更 (作者決定 D5): Bound.PlaneParams は「n·r ≤ D が内側」(面は投影中心から +n の側、距離 D)。ここの bounds は n·r + D ≥ 0 が内側なので法線を反転する
            if (!Geometry.Enclosed(bounds.Select(b => b.prm.ToArray()).ToArray()))//描画範囲が閉じていない場合
            {
                //球面に近いポリゴンを作成
                //さいころの6面方向
                var rot = new[] {
                new M3d(1, 0, 0, 0, 1, 0, 0, 0, 1),
                new M3d(1, 0, 0, 0, 0, -1, 0, 1, 0),
                new M3d(1, 0, 0, 0, -1, 0, 0, 0, -1),
                new M3d(1, 0, 0, 0, 0, 1, 0, -1, 0),
                new M3d(0, 0, 1, 0, 1, 0, -1, 0, 0),
                new M3d(0, 0, -1, 0, 1, 0, 1, 0, 0), };

                var slices = 3;
                var maxDistance = boundControl.MaximumDistance;
                for (int i = 0; i < rot.Length; i++)
                    for (int h = -slices; h <= slices; h++)
                        for (int w = -slices; w <= slices; w++)
                        {
                            var n = new V4(V3.Normalize(rot[i] * new V3(w, h, slices)), maxDistance);
                            bounds.Add((n, Color.Gray));
                        }

            }
        }

        textBoxCalcInformation.AppendText($"Initialization of bounds: {sw.ElapsedMilliseconds}ms.\r\n");
    }

    #endregion

    #region Bounds (境界面) の GLObjects の生成

    private void setBoundPlanes()
    {
        sw.Restart();
        if (bounds == null)
            return;
        if (checkBoxShowBoundPlanes.Checked)
        {
            var boundsArray = bounds.Select(b => b.prm.ToArray()).ToArray();
            for (int i = 0; i < bounds.Count; i++)
            //Parallel.For(0, bounds.Count, i =>
            {
                var vertices = Geometry.GetClippedPolygon(i, boundsArray);
                var mat = new Material(bounds[i].color, numericBoxBoundPlanesOpacity.Value);
                if (vertices != null && vertices.Length >= 3)
                {
                    var polygonBase = new Polygon(vertices.Select(v => new V3(v[0], v[1], v[2])).ToArray(), mat, DrawingMode.Surfaces)
                    {
                        Rendered = checkBoxShowBoundPlanes.Checked,
                        Tag = new boundsID()
                    };
                    // (260319Cl) ZSORT モードのみ Decompose; PPLL では元の Polygon (TriangleFan) をそのまま使う
                    // var polygon = ...Decompose(glControlMain.FragShader == GLControlAlpha.FragShaders.ZSORT ? 2 : 0);
                    Polygon[] polygon = glControlMain.FragShader == GLControlAlpha.FragShaders.ZSORT
                        ? polygonBase.Decompose(2)
                        : [polygonBase];

                    lock (lockObj1)
                        GLObjects.AddRange(polygon);
                }
            }
            //);
        }

        glControlMain.SetClip(checkBoxClipObjects.Checked ? new Clip(bounds.Select(b => b.prm).ToArray()) : null);

        textBoxCalcInformation.AppendText($"Generation of bound planes: {sw.ElapsedMilliseconds}ms.\r\n");
    }

    #endregion

    #region 原子 GLObjectsの生成

    public void setAtoms()
    {
        sw.Restart();

        if (!toolStripButtonAtomObjects.Checked) return;

        //閾値. 描画範囲がこの数値分超えたとしても、一応原子座標は計算しておいて、ボンドの有無を考慮し、必要なければ最終的に消す
        var threshold = -0.001;
        if (checkBoxShowBondedAtoms.Checked)
        {
            var bonds = bondControl.GetAll().Where(b => b.Enabled).ToArray();//260718Cl 変更: Any()+Max() の二重列挙を一度の materialize に
            //260731Cl 変更: 境界をまたぐ多面体(中心が境界のすぐ外・頂点はさらにその先)も完全に描けるよう、マージンを 2×MaxLength に拡大 (クランプも 0.5→1.0 nm)。
            //ただし 2× が要るのは多面体表示の定義がある場合のみ (ボンドのみなら境界跨ぎ結合は 1×MaxLength で全て拾える) — 余分な殻のセル探索・Sphere 生成を避ける
            var mag = bonds.Any(b => b.ShowPolyhedron) ? 2 : 1;
            threshold = bonds.Length > 0 ? -bonds.Max(b => b.MaxLength) * mag * 1.01 : -0.1;
            threshold = Math.Max(-0.5 * mag, threshold);
            //threshold = bonds.Length > 0 ? -bonds.Max(b => b.MaxLength) * 1.01 : -0.1;
            //threshold = Math.Max(-0.5, threshold);
        }

        //原子を追加
        List<V3> dirs = [new V3(1, 0, 0), new V3(-1, 0, 0), new V3(0, 1, 0), new V3(0, -1, 0), new V3(0, 0, 1), new V3(0, 0, -1)];
        List<V3> outer = [new(0, 0, 0)];
        HashSet<V3> whole = [];//260718Cl 変更: List.Contains の線形検索 (最大1万要素で O(n²)) を HashSet に
        var boundsPrm = bounds.Select(b => b.prm).ToArray();//260718Cl 追加: ホットループ内の LINQ Min 用に境界面パラメータを一次配列化

        while (outer.Count != 0 && whole.Count < 10000)
        {
            List<V3> outerNew = [];
            foreach (var baseCell in outer)
                foreach (var dir in whole.Count == 0 ? [new V3(0, 0, 0)] : dirs)
                {
                    var cell = baseCell + dir;
                    if (whole.Add(cell))
                    {
                        var spheres = new List<Sphere>();
                        //enabledAtomsP.ForAll(o => // 261111Cl 変更前
                        // 261111Cl 変更: セル (最大 1 万) ごとに PLINQ の ForAll を起動し、球ごとに lock していた。原子ごとの処理は軽いので逐次にする。
                        //  作る球の集合は同じ (GLObjects への追加順は旧は実行ごとに不定、新は enabledAtomsP の元のリストの順)
                        foreach (var o in enabledAtomsP.AsSequential())
                        {
                            var pos = axes * (cell + o.Pos) - shift;
                            //260718Cl 変更: LINQ Min (ラムダ呼び出し) を直接ループに (原子×セル数のホットパス)
                            var p4 = new V4(pos, 1);
                            var min = double.MaxValue;
                            foreach (var prm in boundsPrm)
                            {
                                var d = V4.Dot(p4, prm);
                                if (d < min) min = d;
                            }
                            if (min > threshold)
                            {
                                var sphere = new Sphere(pos, o.Radius, o.Mat, DrawingMode.Surfaces)
                                {
                                    Rendered = min > -0.0000001,
                                    Tag = new atomID(o.Index, min > -0.0000001, atomID.ComposeKey(cell))
                                };
                                //lock (lockObj1) // 261111Cl 削除 (逐次になったので不要)
                                spheres.Add(sphere);
                            }
                        //}); // 261111Cl 変更前
                        } // 261111Cl 変更

                        if (spheres.Count != 0)
                        {
                            outerNew.Add(cell);
                            GLObjects.AddRange(spheres);
                        }
                    }
                }
            outer = outerNew;
        }

        textBoxCalcInformation.AppendText($"Generation of aoms: {sw.ElapsedMilliseconds}ms.\r\n");
    }

    public void SetAtomsP()
    {
        sw.Restart();

        var list = new List<(int Index, V3 Pos, Material Mat, double Radius)>();
        //位置が全く同じ原子が存在する場合は、最もOccが大きいものを選ぶ。それが複数ある場合は、indexが若い方を選ぶ

        enabledAtoms = Crystal.Atoms.Where(a => a.GLEnabled).ToArray();

        for (int i = 0; i < enabledAtoms.Length; i++)
        {
            var a = enabledAtoms[i];
            if (enabledAtoms.Where((b, j) => i != j && a.X == b.X && a.Y == b.Y && a.Z == b.Z && (a.Occ < b.Occ || (a.Occ <= b.Occ && i > j))).Any() == false)
            {
                var mat = new Material(a.Argb, a.Texture);
                var radius = a.Radius * 0.1;//Åをnmに変換 (261230Cl 訂正)
                foreach (var pos in a.Atom.Select(v => new V3(v.X, v.Y, v.Z)))
                    list.Add((i, pos, mat, radius));
            }
        }
        enabledAtomsP = list.AsParallel();

        textBoxCalcInformation.AppendText($"Selection of enabled aoms: {sw.ElapsedMilliseconds}ms.\r\n");
    }

    #endregion

    #region Bonds(結合)とPolyhedra (配位多面体)オブジェクトの生成

    /// <summary>Bondの頂点を表すためのテンポラリーなクラス</summary>
    //260731Cl 変更: 描画範囲内かどうかの判定用に isInside を追加。旧シグネチャ:
    //private readonly struct bondVertex(in int objIndex, in int atomIndex, in int cellKey, in V3 origin, in int serial, in double r, in Material bondMat, in Material polyMat)
    private readonly struct bondVertex(in int objIndex, in int atomIndex, in int cellKey, in V3 origin, in int serial, in double r, in Material bondMat, in Material polyMat, in bool isInside)
    {
        public readonly int ObjIndex = objIndex, AtomIndex = atomIndex, Key = cellKey, Serial = serial;
        public readonly V3 O = origin;
        public readonly double R = r;
        public readonly Material BondMat = bondMat, PolyMat = polyMat;
        public readonly bool IsInside = isInside;//260731Cl 追加
    }

    private void setBondsAndPolyhedra()
    {
        sw.Restart();
        static bool within(double d, double max, double min) => d < max && d > min;
        //var dic1 = new Dictionary<string, bondVertex[]>(); // 261230Cl 変更前: 鍵が元素だけなので、同じ元素を含む 2 つ目以降の定義にも、最初の定義の透明度の材質が使われた
        var dic1 = new Dictionary<(string Element, float BondTrans, float PolyTrans), bondVertex[]>(); // 261230Cl 変更: 材質も入っているので、透明度も鍵に入れる
        //var dicMaterial = new ConcurrentDictionary<int, Material>(); // 261105Cl 変更前: 多面体の材質の鍵を Index + 1000 としていたので、原子サイトが 1000 を超えると結合の材質の鍵と衝突した
        //var dicMaterial = new ConcurrentDictionary<(int Index, bool Poly), Material>(); // 261105Cl 変更 // 261230Cl 変更前
        var dicMaterial = new ConcurrentDictionary<(int Index, bool Poly, float Trans), Material>(); // 261230Cl 変更: 透明度の違う材質を分ける
        //260731Cl 追加: 中心原子(Serial)ごとに多面体頂点と付随ボンド(円柱)を全ボンド定義にわたって統合するための辞書 (例: Cu-O と Cu-Cl の両定義から一つの多面体を生成)
        //構成原子(中心+頂点)がすべて描画範囲外の多面体は付随ボンドごと描かない (判定と原子の Rendered 設定は一括生成ループ側で行う)
        var polyDic = new Dictionary<int, (bondVertex c, List<bondVertex> vertices, List<GLObject> bondObjs, DrawingMode mode)>();
        //260731Cl 追加: 並列区間 (ForAll) 内の原子 Rendered 書込は、兄弟イテレーションの GLObjects.AddRange (lock 内) と並走する。
        //List のインデクサ読取と Add の並走は arm64 の weak memory model では grow 時に理論上 null 読取の窓があるため、
        //書込対象 (この時点で追加済みの Sphere。ObjIndex は追記オンリーで不変) のスナップショット配列経由でアクセスして競合を消す。
        var glSnap = GLObjects.ToArray();
        // 261105Cl 追加: 多面体の定義の「Show Center Atom」「Show Vertex Atoms」(従来は保存されるだけで描画に効いていなかった)。
        // 定義をまたいで統合する中心 (Serial) では、先に処理された定義の値が勝つ (PolyMat・mode と同じ規則)
        var polyShowAtoms = new Dictionary<int, (bool Center, bool Vertex)>();
        // 261105Cl 追加 (監査 H4): 多面体の稜線の太さ (px)。従来は Edge width を読まず、常に 1 px だった。統合する中心では先に処理された定義の値が勝つ (上と同じ規則)
        var polyEdgeWidth = new Dictionary<int, float>();
        // 261105Cl 追加: ボンドのみの定義で実際に描く結合の両端の原子 (多面体の定義の「隠す」より表示を優先する)
        var bondOnlyShown = new ConcurrentDictionary<int, byte>();
        bondControl.GetAll().Where(b => b.Enabled && (b.ShowPolyhedron || b.ShowBond)).ToList().ForEach(bond =>
        {
            double min = Math.Max(bond.MinLength, 0), min2 = min * min, max = bond.MaxLength, max2 = max * max, radius = bond.Radius;
            var polyhedronMode = bond.ShowEdges ? DrawingMode.SurfacesAndEdges : DrawingMode.Surfaces;
            var edgeWidth = Math.Clamp(bond.EdgeLineWidth, 1f, 5f); // 261105Cl 追加 (監査 H4): 範囲は 1〜5 px。旧版の値 (0〜1、「Like Vesta」は 0) は 1 px として描く (= 従来の見え方)
            float bondTrans = bond.BondTransParency, polyTrans = bond.PolyhedronTransParency;
            var showCylinder = bond.ShowBond && (!bond.ShowPolyhedron || bond.ShowInnerBonds); // 261105Cl 追加: 多面体の定義では「Show Inner Bonds」(中心と頂点を結ぶ結合) も見る

            //最初に、中心と頂点をdic1に格納する. こうしておけば、2回目に出てきたとき、再検索しなくて済む.
            //foreach (var element in (new[] { bond.Element1, bond.Element2 }).Where(element => !dic1.ContainsKey(element))) // 261230Cl 変更前 (3 行)
            //{
            //    dic1.Add(element,
            foreach (var element in (new[] { bond.Element1, bond.Element2 }).Where(element => !dic1.ContainsKey((element, bondTrans, polyTrans)))) // 261230Cl 変更
            {
                dic1.Add((element, bondTrans, polyTrans),
                    [
                        .. GLObjectsP.Select((GLObject Obj, int ObjIndex) => (Obj, ObjIndex))
                        .Where(e => e.Obj.Tag is atomID id && enabledAtoms[id.Index].ElementName == element).Select(e =>
                        {
                            var s = e.Obj as Sphere;
                            var id = s.Tag as atomID;
                            //if (!dicMaterial.TryGetValue(id.Index, out var bondMat)) // 261105Cl 変更前 (鍵 id.Index / id.Index + 1000)
                            //if (!dicMaterial.TryGetValue((id.Index, false), out var bondMat)) // 261105Cl 変更 // 261230Cl 変更前
                            if (!dicMaterial.TryGetValue((id.Index, false, bondTrans), out var bondMat)) // 261230Cl 変更
                            {
                                bondMat = new Material(s.Material.Color, bondTrans);
                                //dicMaterial.TryAdd(id.Index, bondMat); // 261105Cl 変更前
                                //dicMaterial.TryAdd((id.Index, false), bondMat); // 261105Cl 変更 // 261230Cl 変更前
                                dicMaterial.TryAdd((id.Index, false, bondTrans), bondMat); // 261230Cl 変更
                            }
                            //if (!dicMaterial.TryGetValue(id.Index + 1000, out var polyMat)) // 261105Cl 変更前
                            //if (!dicMaterial.TryGetValue((id.Index, true), out var polyMat)) // 261105Cl 変更 // 261230Cl 変更前
                            if (!dicMaterial.TryGetValue((id.Index, true, polyTrans), out var polyMat)) // 261230Cl 変更
                            {
                                polyMat = new Material(s.Material.Color, polyTrans);
                                //dicMaterial.TryAdd(id.Index + 1000, polyMat); // 261105Cl 変更前
                                //dicMaterial.TryAdd((id.Index, true), polyMat); // 261105Cl 変更 // 261230Cl 変更前
                                dicMaterial.TryAdd((id.Index, true, polyTrans), polyMat); // 261230Cl 変更
                            }
                            //return new bondVertex(e.ObjIndex, id.Index, id.CellKey, s.Origin, s.SerialNumber, s.Radius, bondMat, polyMat);
                            return new bondVertex(e.ObjIndex, id.Index, id.CellKey, s.Origin, s.SerialNumber, s.Radius, bondMat, polyMat, id.IsInside);//260731Cl 変更: IsInsideを追加
                        }).OrderBy(o => o.Key),
                    ]);
            }

            //中心頂点に対する、頂点のリストを一気に作成
            var dic2 = new Dictionary<int, int[]>();//中心に対する頂点リストのDictionary
            var coord = new Dictionary<int, int>(); //原子サイトの番号 (AtomIndex) と配位数を保存するDictionary (261230Cl 訂正)
            //var cArray = dic1[bond.Element1]; // 261230Cl 変更前 (2 行)
            //var vArray = dic1[bond.Element2];
            var cArray = dic1[(bond.Element1, bondTrans, polyTrans)]; // 261230Cl 変更
            var vArray = dic1[(bond.Element2, bondTrans, polyTrans)]; // 261230Cl 変更

            //260403Cl key→(Start,End)の辞書を事前構築 (FindIndex/FindLastIndexの線形検索を置換)
            var vRanges = new Dictionary<int, (int Start, int End)>();
            for (int i = 0; i < vArray.Length;)
            {
                int key = vArray[i].Key, s = i;
                while (i < vArray.Length && vArray[i].Key == key) i++;
                vRanges[key] = (s, i);
            }
            var cRanges = new Dictionary<int, (int Start, int End)>();
            for (int i = 0; i < cArray.Length;)
            {
                int key = cArray[i].Key, s = i;
                while (i < cArray.Length && cArray[i].Key == key) i++;
                cRanges[key] = (s, i);
            }

            Parallel.ForEach(cRanges.Keys, ckey =>
            {
                //260403Cl 検索対象の頂点のインデックスを作成 (辞書ルックアップに変更)
                var vertexList = new List<int>();
                foreach (var nk in neighborKeys)
                    if (vRanges.TryGetValue(nk + ckey, out var vr))
                        for (int j = vr.Start; j < vr.End; j++)
                            vertexList.Add(j);
                var vertexIndices = vertexList.ToArray();

                var (cStart, cEnd) = cRanges[ckey]; //260403Cl 辞書ルックアップに変更
                //int start = cArray.FindIndex(d => d.Key == ckey), end = Array.FindLastIndex(cArray, d => d.Key == ckey) + 1;
                for (int i = cStart; i < cEnd; i++)
                {
                    //ボンド長さの条件を満たす頂点インデックスを検索
                    // 旧: var vIndices = vertexIndices.Where(j => within((vArray[j].O - cArray[i].O).LengthSquared, max2, min2)).ToArray();
                    // 260514Cl: Parallel.ForEach 内の per-cArray[i] hot path。ZLinq の AsValueEnumerable で Where iterator 確保を回避。
                    // var vIndices = vertexIndices.AsValueEnumerable().Where(j => within((vArray[j].O - cArray[i].O).LengthSquared, max2, min2)).ToArray(); // 261111Cl 変更前
                    var vIndices = vertexIndices.Where(j => within((vArray[j].O - cArray[i].O).LengthSquared, max2, min2)).ToArray(); // 261111Cl 変更: ZLinq を外したので標準 LINQ
                    int m = vIndices.Length, index = cArray[i].AtomIndex;
                    if (m > 0)
                        lock (lockObj2)
                        {
                            if (!checkBoxShowBondedAtoms.Checked)//範囲外の結合している原子を描画しない場合 (261230Cl 訂正: 下の行のコメントから移した)
                                dic2.Add(i, vIndices);
                            else if (!coord.TryGetValue(index, out int n))//この原子サイトの配位数がまだ無い場合
                            {
                                dic2.Add(i, vIndices);
                                coord.Add(index, m);
                            }
                            else if (n <= m)
                            {
                                dic2.Add(i, vIndices);
                                if (n < m)//配位数の最大値が更新された場合は、配位数の不完全なverticesを消去
                                {
                                    coord[index] = m;
                                    dic2.Where(o => cArray[o.Key].AtomIndex == index && o.Value.Length < m).ToList().ForEach(o => dic2.Remove(o.Key));
                                }
                            }
                        }
                }
            });

            //頂点のRenderedをTrueに変更 //260731Cl 変更前 (下 2 行は旧コード。現在は円柱生成ループ内で描画される結合の参加原子だけ設定)
            //dic2P.SelectMany(d => d.Value.Select(v2 => vArray[v2].ObjIndex)).Distinct().ForAll(index => GLObjects[index].Rendered = true);
            //dic2P.Select(d => cArray[d.Key].ObjIndex).Distinct().ForAll(index => GLObjects[index].Rendered = true);

            //bondsとpolyhedraを追加
            var dic2P = dic2.AsParallel();
            dic2P.ForAll(d =>
            {
                var c = cArray[d.Key];
                var vIndices = d.Value;

                var objects = new GLObject[vIndices.Length * 2];
                int n = 0;
                foreach (var i in vIndices)
                {
                    var v = vArray[i];
                    //260731Cl 追加: ボンドのみ(多面体チェック無し)の定義では、両端とも描画範囲外の結合は描かず、
                    //実際に描画される結合の参加原子だけ Rendered を立てる (スキップされた結合の範囲外原子にラベルだけが残るのを防ぐ)。
                    //多面体チェック有りの定義は、統合後に描画可否が確定する一括生成ループ側で立てる。
                    if (!bond.ShowPolyhedron)
                    {
                        if (!c.IsInside && !v.IsInside)
                            continue;
                        glSnap[c.ObjIndex].Rendered = glSnap[v.ObjIndex].Rendered = true;
                        bondOnlyShown.TryAdd(c.ObjIndex, 0); // 261105Cl 追加
                        bondOnlyShown.TryAdd(v.ObjIndex, 0); // 261105Cl 追加
                    }
                    var vec = v.O - c.O;//中心間を結ぶベクトル
                    var m = (1 + (c.R - v.R) / vec.Length) * vec / 2;//中間地点
                    var tag = new bondID(c.Serial, v.Serial);
                    //objects[n++] = new Cylinder(c.O, m, radius, c.BondMat, DrawingMode.Surfaces) { Tag = tag, Rendered = bond.ShowBond }; // 261105Cl 変更前 (2 行)
                    //objects[n++] = new Cylinder(v.O, m - vec, radius, v.BondMat, DrawingMode.Surfaces) { Tag = tag, Rendered = bond.ShowBond };
                    objects[n++] = new Cylinder(c.O, m, radius, c.BondMat, DrawingMode.Surfaces) { Tag = tag, Rendered = showCylinder }; // 261105Cl 変更
                    objects[n++] = new Cylinder(v.O, m - vec, radius, v.BondMat, DrawingMode.Surfaces) { Tag = tag, Rendered = showCylinder }; // 261105Cl 変更
                }
                //lock (lockObj3)
                //    GLObjects.AddRange(objects);

                //260731Cl 変更: 多面体チェック有りの定義は、円柱もここでは GLObjects に追加せず、中心原子(Serial)ごとに polyDic へ統合蓄積し、
                //全ボンド定義の処理後に「構成原子(中心+統合頂点)のいずれかが範囲内」の場合のみ多面体と一緒に一括描画する。
                //ボンドのみの定義は従来通りここで追加 (上のループで結合単位のスキップ済み)。
                //マージ時の PolyMat と mode (ShowEdges 由来) は先に処理された定義の値が勝つ (定義リスト順で決定的)。
                if (bond.ShowPolyhedron)
                {
                    var verts = vIndices.Select(i => vArray[i]).ToArray();//lock 保持中の LINQ 遅延評価を避けるため事前 materialize
                    var bondSlice = objects[..n];
                    lock (lockObj3)
                    {
                        if (!polyDic.TryGetValue(c.Serial, out var p))
                        {
                            polyDic.Add(c.Serial, p = (c, [], [], polyhedronMode));
                            polyShowAtoms.Add(c.Serial, (bond.ShowCenterAtom, bond.ShowVertexAtom)); // 261105Cl 追加
                            polyEdgeWidth.Add(c.Serial, edgeWidth); // 261105Cl 追加 (監査 H4)
                        }
                        p.vertices.AddRange(verts);
                        p.bondObjs.AddRange(bondSlice);
                    }
                }
                else
                    lock (lockObj3)
                        GLObjects.AddRange(objects[..n]);
                //if (bond.ShowPolyhedron && vIndices.Length > 2)
                //{
                //    if (vIndices.Length == 3)
                //    {
                //        var poly = new Polygon(vIndices.Select(v => vArray[v].O), c.PolyMat, polyhedronMode) { Rendered = bond.ShowPolyhedron };
                //        lock (lockObj3)
                //            GLObjects.Add(poly);
                //    }
                //    else
                //    {
                //        var poly = new Polyhedron(vIndices.Select(v => vArray[v].O), c.PolyMat, polyhedronMode)
                //        { Rendered = bond.ShowPolyhedron, ShowClippedSection = false }.ToPolygons();//order=2で、12個くらいに分割 => 計算時間がかかりすぎるので、やっぱりやめ。
                //        lock (lockObj3)
                //            GLObjects.AddRange(poly);
                //    }
                //}

            });
        });

        //260731Cl 追加: チェックボックスON時のみ、サイト(AtomIndex)ごとに統合後の頂点数(元素種は問わない)の最大値を集計し、
        //描画範囲の端で頂点が欠けた不完全な多面体(最大値に満たない中心)をスキップする。OFF時は従来通りフィルタしない。
        bool filterIncomplete = checkBoxShowBondedAtoms.Checked;
        var maxVertexCount = new Dictionary<int, int>();
        if (filterIncomplete)
            foreach (var (c, vertices, _, _) in polyDic.Values)
                if (!maxVertexCount.TryGetValue(c.AtomIndex, out int n) || n < vertices.Count)
                    maxVertexCount[c.AtomIndex] = vertices.Count;

        //260731Cl 追加: 完全性フィルタ(ON時)に満たない中心は、多面体だけでなく付随ボンドと中心原子の表示ごと消し (クランプやセル数上限で
        //マージンが足りない極端な設定時に、境界際へ不完全な配位の房が現れるのを防ぐ)、それ以外で構成原子(中心+統合頂点)のいずれかが
        //範囲内のエントリだけを描画対象 (drawn) に集める。非表示化を先に全て済ませておき、後段で頂点を兼ねる原子は表示が優先されるようにする。
        //既知の制限: 不完全とした中心がボンドのみ定義の端点を兼ねる場合、その円柱は残るため原子の無いボンド断端が出得る (稀なので許容)。
        var drawn = new List<(bondVertex c, List<bondVertex> vertices, List<GLObject> bondObjs, DrawingMode mode)>();
        foreach (var e in polyDic.Values)
            if (filterIncomplete && e.vertices.Count < maxVertexCount[e.c.AtomIndex])
                glSnap[e.c.ObjIndex].Rendered = false;
            else if (e.c.IsInside || e.vertices.Any(v => v.IsInside))
                drawn.Add(e);

        //260731Cl 追加: 描画が確定した中心原子ごとに、構成原子の表示化と、付随ボンド(円柱)+統合頂点から成る多面体の生成を並列実行
        //(Polyhedron コンストラクタが重いので、旧コードの ForAll 内生成と同等の並列度を保つ。GLObjects への追加のみ lock)
        var shownAtoms = new ConcurrentDictionary<int, byte>(); // 261105Cl 追加
        var hiddenAtoms = new ConcurrentDictionary<int, byte>(); // 261105Cl 追加
        drawn.AsParallel().ForAll(e =>
        {
            //glSnap[e.c.ObjIndex].Rendered = true; // 261105Cl 変更前 (3 行): 中心・頂点を常に表示していた
            //foreach (var v in e.vertices)
            //    glSnap[v.ObjIndex].Rendered = true;
            // 261105Cl 変更: 中心・頂点を表示するか隠すかを集め、ループの後でまとめて設定する (隠すのは、表示を求める役割がどこにも無い原子だけ)
            var (showCenter, showVertex) = polyShowAtoms[e.c.Serial];
            (showCenter ? shownAtoms : hiddenAtoms).TryAdd(e.c.ObjIndex, 0);
            foreach (var v in e.vertices)
                (showVertex ? shownAtoms : hiddenAtoms).TryAdd(v.ObjIndex, 0);
            //IEnumerable<GLObject> polys = e.vertices.Count switch // 261105Cl 変更前: 分解後の面 (Polygon) しか残らず、3D モデル出力 (閉じた立体だけを拾う) に多面体が出なかった
            //{
            //    <= 2 => [],
            //    3 => [new Polygon(e.vertices.Select(v => v.O), e.c.PolyMat, e.mode) { Rendered = true }],
            //    _ => new Polyhedron(e.vertices.Select(v => v.O), e.c.PolyMat, e.mode)
            //         { Rendered = true, ShowClippedSection = false }.ToPolygons()//order=2で、12個くらいに分割 => 計算時間がかかりすぎるので、やっぱりやめ。
            //};
            // 261105Cl 変更: 4 頂点以上は、各面の Tag に分解前の Polyhedron を持たせる (ToPolygons は Tag を各面へ写す)
            IEnumerable<GLObject> polys = [];
            if (e.vertices.Count == 3)
                polys = [new Polygon(e.vertices.Select(v => v.O), e.c.PolyMat, e.mode) { Rendered = true }];
            else if (e.vertices.Count > 3)
            {
                var polyhedron = new Polyhedron(e.vertices.Select(v => v.O), e.c.PolyMat, e.mode) { Rendered = true, ShowClippedSection = false };
                polyhedron.Tag = new polyhedronID(polyhedron);
                polys = polyhedron.ToPolygons();//order=2で、12個くらいに分割 => 計算時間がかかりすぎるので、やっぱりやめ。
            }
            foreach (var p in polys) // 261105Cl 追加 (監査 H4): 稜線の太さ (ToPolygons は LineWidth を写さないので、分けた後の面それぞれに設定する)
                p.LineWidth = polyEdgeWidth[e.c.Serial];
            lock (lockObj3)
            {
                GLObjects.AddRange(e.bondObjs);
                GLObjects.AddRange(polys);
            }
        });
        // 261105Cl 追加: 他の多面体の中心・頂点として表示を求められた原子、ボンドのみの定義の結合の端の原子は隠さない
        foreach (var i in hiddenAtoms.Keys)
            if (!shownAtoms.ContainsKey(i) && !bondOnlyShown.ContainsKey(i))
                glSnap[i].Rendered = false;
        foreach (var i in shownAtoms.Keys)
            glSnap[i].Rendered = true;

        textBoxCalcInformation.AppendText($"Generation of bonds & polyhedra: {sw.ElapsedMilliseconds}ms.\r\n");
    }

    #endregion

    #region 余分な原子を削除
    /// <summary>余分な原子を削除する</summary>
    private void removeObjects()
    {
        sw.Restart();
        //ボンドを構成する原子だが、描画範囲外のため孤立してしまった原子を削除

        //ボンドの両端の原子のシリアル番号を取得 (261230Cl 訂正)
        //var vertexSerials = GLObjectsP //260403Cl ToHashSetに変更 (線形検索→O(1)ルックアップ)
        //    .Where(obj => obj is Cylinder)
        //    .SelectMany(obj => new[] { (obj.Tag as bondID).SerialNumber1, (obj.Tag as bondID).SerialNumber2 })
        //    .Distinct().ToArray();
        var vertexSerials = GLObjectsP
            .Where(obj => obj is Cylinder)
            .SelectMany(obj => new[] { (obj.Tag as bondID).SerialNumber1, (obj.Tag as bondID).SerialNumber2 })
            .ToHashSet();

        //範囲外であり、なおかつ、上のシリアル番号に含まれない原子を取得
        int n = 0;
        GLObjectsP.ForAll(o =>
        {
            if (o.Tag is not atomID id || id.IsInside || vertexSerials.Contains(o.SerialNumber))
                return;
            o.Z = double.NegativeInfinity;
            Interlocked.Increment(ref n);
        });

        GLObjects.Sort((o1, o2) => o1.Z.CompareTo(o2.Z));//並列化じゃなくても十分早いみたい。。。

        GLObjects.RemoveRange(0, n);

        textBoxCalcInformation.AppendText($"Remove tentative atoms: {sw.ElapsedMilliseconds}ms.\r\n");
    }
    #endregion

    #region 対称要素 GLObjects の生成
    private void setSymmetryElements()
    {
        if (!checkBoxShowSymmetryElements.Checked || Crystal == null || bounds == null) return;
        sw.Restart();

        // 260513Cl: SymmetryDiagram に色・サイズ・種別 ON/OFF を渡す。numericBox*SymbolSize は % なので /100 で倍率に。
        var symmetryObjects = SymmetryDiagram.CreateObjects(Crystal, shift, [.. bounds.Select(b => b.prm)],
            axisSizeFactor: numericBoxAxisSymbolSize.Value / 100.0,
            planeSizeFactor: numericBoxPlaneSymbolSize.Value / 100.0,
            inversionSizeFactor: numericBoxInversionSymbolSize.Value / 100.0,
            axisLineWidth: (float)numericBoxAxisLineWidth.Value,
            planeLineWidth: (float)numericBoxPlaneLineWidth.Value,
            axisColor: colorControlAxisColor.Color.ToC4(),
            planeColor: colorControlPlane.Color.ToC4(),
            inversionColor: colorControlInversion.Color.ToC4(),
            showRotation: checkBoxSymElems_Rotation.Checked,
            showScrew: checkBoxSymElems_Screws.Checked,
            showRotoinversion: checkBoxSymElems_Rotinversions.Checked,
            showMirror: checkBoxSymElems_Mirrors.Checked,
            showGlide: checkBoxSymElems_Glides.Checked,
            showInversion: checkBoxSymElems_Inversions.Checked); // (260506Ch) 列挙済み対称要素を StructureViewer 座標へ変換する。
        foreach (var obj in symmetryObjects)
            obj.Tag = new symmetryID();
        GLObjects.AddRange(symmetryObjects);

        textBoxCalcInformation.AppendText($"Generation of symmetry elements: {sw.ElapsedMilliseconds}ms.\r\n");
    }

    // 260513Cl 追加: 対称要素 UI (色・サイズ・線幅) の変更で対称要素 GLObject のみを再生成する。
    private void symmetryElement_PropertyChanged(object sender, EventArgs e)
    {
        if (SkipEvent || glControlMain == null || Crystal == null || bounds == null) return;
        if (!checkBoxShowSymmetryElements.Checked) return;

        GLObjects.RemoveAll(o => o.Tag is symmetryID);
        setSymmetryElements();
        transferGLObjects();
        Draw();
    }
    #endregion

    #region ラベルの文字を描画
    private void setLabel()
    {
        sw.Restart();
        var labelSize = (float)numericBoxLabelSize.Value;
        var edge = checkBoxLabelWhiteEdge.Checked;
        var textObjects = GLObjectsP.Where(o => o.Rendered && o is Sphere);
        var glObjects = new List<TextObject>(textObjects.Count());
        glControlMain.MakeCurrent();//MakeCurrentは遅いので最初に一回だけ呼び出し、new TextObjectでは program/context key だけを入力
        foreach (var s in textObjects.Cast<Sphere>())
        {
            var index = (s.Tag as atomID).Index;
            var mat = radioButtonUseMaterialColor.Checked ? s.Material : new Material(colorControlLabelColor.Color, 1);
            // var text = new TextObject(enabledAtoms[index].Label, labelSize, s.Origin, s.Radius + 0.01, edge, mat, glControlMain.TextProgram > 0 ? glControlMain.TextProgram : glControlMain.Program) { Rendered = enabledAtoms[index].ShowLabel };
            // var textProgram = glControlMain.FragShader == GLControlAlpha.FragShaders.PPLL ? glControlMain.Program : glControlMain.TextProgram > 0 ? glControlMain.TextProgram : glControlMain.Program; // (260319Ch) PPLL text を linked-list 側へ戻した案
            var textProgram = glControlMain.TextProgram > 0 ? glControlMain.TextProgram : glControlMain.Program; // (260319Ch) PPLL text は depth prepass 後の overlay で描く
            var text = new TextObject(enabledAtoms[index].Label, labelSize, s.Origin, s.Radius + 0.01, edge, mat, glControlMain, textProgram) { Rendered = enabledAtoms[index].ShowLabel }; // (260319Ch) program 番号だけでなく context key も渡して text cache を分離する
            glObjects.Add(text);
        }
        GLObjects.AddRange(glObjects);
        textBoxCalcInformation.AppendText($"Generation of label objects: {sw.ElapsedMilliseconds}ms.\r\n");
    }

    #endregion

    #region GLObjectsをシェーダに転送
    private void transferGLObjects()
    {
        glControlMain.MakeCurrent();
        sw.Restart();
        glControlMain.DeleteAllObjects();
        glControlMain.AddObjects(GLObjects);
        //toolStripStatusLabelInitialization.Text += $" and sent to OpenGL ({StatusBarHelper.FormatElapsed(sw.Elapsed)}.)  ";// 260520Cl 時間表記を統一 // 261231Cl 変更前
        // 261231Cl 変更: 対称要素の設定だけを変えたときに、同じ文が後ろへ増え続けないよう、前の文を除いてから足す
        toolStripStatusLabelInitialization.Text = toolStripStatusLabelInitialization.Text.Split(" and sent to OpenGL")[0] + $" and sent to OpenGL ({StatusBarHelper.FormatElapsed(sw.Elapsed)}.)  ";
        textBoxCalcInformation.AppendText($"Trasfer: {sw.ElapsedMilliseconds}ms.\r\n");

    }
    #endregion

    #region 単位格子面オブジェクトを生成
    private void setUnitCellPlanes()
    {
        sw.Restart();

        //260718Cl 変更: while(Any)+First+Remove の反復全走査を、1 回の列挙 + RemoveAll に
        foreach (var obj in GLObjects.Where(obj => obj.Tag is cellID))
            glControlMain.DeleteObjects(obj);
        GLObjects.RemoveAll(obj => obj.Tag is cellID);

        //var t = axes * (new V3(numericBoxCellTranslationA.Value, numericBoxCellTranslationB.Value, numericBoxCellTranslationC.Value)) + shift; // 261105Cl 変更前: 単位胞の原点が分率座標 −Translation に来て、正の値で −a (−b, −c) 側へ動いていた
        // 261105Cl 変更 (監査 H18): 単位胞の原点を分率座標 +Translation に置く (正の値で +a, +b, +c の向きへ動く)。頂点は (e − t) なので t = shift − axes·Translation
        var t = shift - axes * (new V3(numericBoxCellTranslationA.Value, numericBoxCellTranslationB.Value, numericBoxCellTranslationC.Value));
        V3 zero = new(0), c0 = axes.Column0, c1 = axes.Column1, c2 = axes.Column2;

        //エッジの描画
        if (checkBoxUnitCell.Checked && checkBoxCellShowEdge.Checked)
        {
            V3[][][] axesArray = [
                    [[zero, c0], [c1, c1 + c0], [c2, c2 + c0], [c1 + c2, c1 + c2 + c0]],
                [[zero, c1], [c2, c2 + c1], [c0, c0 + c1], [c2 + c0, c2 + c0 + c1]],
                [[zero, c2], [c0, c0 + c2], [c1, c1 + c2], [c0 + c1, c0 + c1 + c2]]
                ];

            int[] colors = radioButtonCellEdgeColorAll.Checked ?
                [colorControlCellEdge.Argb, colorControlCellEdge.Argb, colorControlCellEdge.Argb] :
                [colorControlCellEdgeA.Argb, colorControlCellEdgeB.Argb, colorControlCellEdgeC.Argb];

            for (int i = 0; i < 3; i++)
                foreach (var edge in axesArray[i])
                {
                    var line = new Lines(edge.Select(e => e - t).ToArray(), trackBarCellEdgeWidth.Value, new Material(colors[i])) { Tag = new cellID() };
                    GLObjects.Add(line);
                    glControlMain.AddObjects(line);
                }
        }

        // 261105Cl 追加 (監査 H5): 副格子 (Show Subcell)。単位胞の各軸を a, b, c の欄の数で等分した格子線を、辺と同じ色 (All edges / Each edge) で
        // 辺より細く (辺の太さの半分、最小 1 px)・薄く (不透明度 0.5) 描く。「Show edges」とは独立。3D モデル出力には含めない (subCellID)
        if (checkBoxUnitCell.Checked && checkBoxShowSubCell.Checked)
        {
            int[] colors = radioButtonCellEdgeColorAll.Checked ?
                [colorControlCellEdge.Argb, colorControlCellEdge.Argb, colorControlCellEdge.Argb] :
                [colorControlCellEdgeA.Argb, colorControlCellEdgeB.Argb, colorControlCellEdgeC.Argb];
            var width = Math.Max(1f, trackBarCellEdgeWidth.Value / 2f);
            foreach (var (axis, start, end) in subCellLines(c0, c1, c2, numericBoxSubCellA.ValueInteger, numericBoxSubCellB.ValueInteger, numericBoxSubCellC.ValueInteger))
            {
                var line = new Lines([start - t, end - t], width, new Material(colors[axis], 0.5)) { Tag = new subCellID() };
                GLObjects.Add(line);
                glControlMain.AddObjects(line);
            }
        }

        if (checkBoxUnitCell.Checked && checkBoxCellShowPlane.Checked)
        {
            //面の描画
            V3[][][] planesArray = [
                    [[zero, c1, c1 + c2, c2], [c0, c0 + c1, c0 + c1 + c2, c2 + c0]],
                [[zero, c2, c2 + c0, c0], [c1, c1 + c2, c1 + c2 + c0, c0 + c1]],
                [[zero, c0, c0 + c1, c1], [c2, c2 + c0, c2 + c0 + c1, c1 + c2]]
                ];
            int[] colors = radioButtonCellPlaneColorAll.Checked ?
                   [colorControlCellPlane.Argb, colorControlCellPlane.Argb, colorControlCellPlane.Argb] :
                   [colorControlCellPlaneA.Argb, colorControlCellPlaneB.Argb, colorControlCellPlaneC.Argb];

            for (int i = 0; i < 3; i++)
                foreach (var edge in planesArray[i])
                {
                    var polygonBase = new Polygon(edge.Select(e => e - t).ToArray(), new Material(colors[i], numericBoxCellPlaneAlpha.Value), DrawingMode.Surfaces)
                    { Tag = new cellID() };
                    // (260319Cl) ZSORT モードのみ Decompose で半透明描画を改善; PPLL では元の Polygon (TriangleFan) をそのまま使う
                    // var plane = new Polygon(...){ Tag = new cellID() }.Decompose(glControlMain.FragShader == GLControlAlpha.FragShaders.ZSORT ? 3 : 0);
                    Polygon[] plane = glControlMain.FragShader == GLControlAlpha.FragShaders.ZSORT
                        ? polygonBase.Decompose(3)
                        : [polygonBase];
                    GLObjects.AddRange(plane);
                    glControlMain.AddObjects(plane);
                }
        }
        textBoxCalcInformation.AppendText("Generation of cell planes: " + sw.ElapsedMilliseconds + "ms.\r\n");

    }

    /// <summary>
    /// 261105Cl 追加: 副格子の線分を返す。単位胞の各軸 (辺のベクトル c0, c1, c2) を na, nb, nc 等分した格子の線のうち、単位胞の面上と内部のもの
    /// (単位胞の辺と重なる 4 本ずつは除く)。Axis は線の向き (0: a, 1: b, 2: c)、座標は単位胞の原点から。全軸 1 等分なら空。
    /// </summary>
    private static List<(int Axis, V3 Start, V3 End)> subCellLines(V3 c0, V3 c1, V3 c2, int na, int nb, int nc)
    {
        var lines = new List<(int Axis, V3 Start, V3 End)>();
        V3[] v = [c0, c1, c2];
        int[] n = [Math.Max(na, 1), Math.Max(nb, 1), Math.Max(nc, 1)];
        for (int i = 0; i < 3; i++)
        {
            int j = (i + 1) % 3, k = (i + 2) % 3;
            for (int p = 0; p <= n[j]; p++)
                for (int q = 0; q <= n[k]; q++)
                    if (!((p == 0 || p == n[j]) && (q == 0 || q == n[k])))//単位胞の辺と重なる線は除く
                    {
                        var o = (double)p / n[j] * v[j] + (double)q / n[k] * v[k];
                        lines.Add((i, o, o + v[i]));
                    }
        }
        return lines;
    }
    #endregion

    #region 結晶格子面 GLObjectsの生成

    public void SetLatticePlanes()
    {
        sw.Restart();

        //260718Cl 変更: while(Any)+First+Remove の反復全走査を、1 回の列挙 + RemoveAll に
        foreach (var obj in GLObjects.Where(obj => obj.Tag is latticeID))
            glControlMain.DeleteObjects(obj);
        GLObjects.RemoveAll(obj => obj.Tag is latticeID);

        var latticePlanes = new List<((double X, double Y, double Z, double D), double t, Color color)>();
        foreach (var p in latticePlaneControl.GetAll().Where(p => p.Enabled && p.Index != (0, 0, 0)))
            //latticePlanes.Add((p.PlaneParam, p.Translation, p.Color)); // 261106Cl 変更前: 面が ĝ·r = −(m + T)d に来て、正の Translation (T) で −ĝ 側へ動いていた
            // 261106Cl 変更 (作者決定 C5): 符号を反転し、正の T で +ĝ 側 (指定した (hkl) の法線の向き) へ動かす。下の t は −T なので、面は ĝ·r = −(m − T)d = (m' + T)d。
            //   保存済みの結晶リストの値は逆側に描かれる (作者承知。T が 0 と ±0.5 なら見た目は同じ)
            latticePlanes.Add((p.PlaneParam, -p.Translation, p.Color)); // 261106Cl

        var boundArray = bounds.Select(b => new[] { b.prm[0], b.prm[1], b.prm[2], b.prm[3] * 1.2 }).ToArray();

        foreach (var (prms, t, color) in latticePlanes)
        {
            var mat = new Material(color.ToArgb(), numericBoxLatticePlaneOpacity.Value);
            int n = 0;
            var flag = true;
            var prm = new[] { prms.X, prms.Y, prms.Z, 0 };
            // 261105Cl 追加: 面は ĝ·r' + W = 0 (r' は投影中心からの座標 = 原子と同じ r − shift)。格子面は結晶に固定する: ĝ·r = −(m + t)d → W = (m + t)d + ĝ·shift。
            // 旧コードは ĝ·shift を落としていたので、面が投影中心に固定され (投影中心を変えると面だけ画面に残る)、既定の投影中心 (½ ½ ½) では h+k+l が奇数の面が d/2 ずれていた。
            // 数え始め (m0) は投影中心に最も近い面
            var gShift = prms.X * shift.X + prms.Y * shift.Y + prms.Z * shift.Z;
            var m0 = -Math.Round(t + gShift / prms.D);
            while (flag)
            {
                var verticesList = new List<double[][]>();
                for (int i = 0; i < (n == 0 ? 1 : 2); i++)
                {
                    //var vertices = Geometry.GetClippedPolygon([prms.X, prms.Y, prms.Z, ((i == 0 ? n : -n) + t) * prms.D], boundArray); // 261105Cl 変更前
                    var vertices = Geometry.GetClippedPolygon([prms.X, prms.Y, prms.Z, (m0 + (i == 0 ? n : -n) + t) * prms.D + gShift], boundArray); // 261105Cl 変更
                    if (vertices != null)
                        verticesList.Add(vertices);
                }
                flag = false;
                foreach (var verticesArray in verticesList.Where(v => v.Length >= 3))
                {
                    var vertices = verticesArray.Select(v => new V3(v[0], v[1], v[2])).ToArray();

                    var plane = new Polygon(vertices, mat, DrawingMode.Surfaces);
                    var edge = new Polygon(vertices, mat, DrawingMode.Edges);

                    plane.Tag = edge.Tag = new latticeID();

                    // ZSortの時は、order = 3で72n個の三角形 (nは面の頂点の数) に分割 (261230Cl 訂正)
                    // (260319Cl) ZSORT モードのみ Decompose; PPLL では元の Polygon (TriangleFan) をそのまま使う
                    // var planesSub = plane.Decompose(glControlMain.FragShader == GLControlAlpha.FragShaders.ZSORT ? 3 : 0);
                    Polygon[] planesSub = glControlMain.FragShader == GLControlAlpha.FragShaders.ZSORT
                        ? plane.Decompose(3)
                        : [plane];

                    GLObjects.AddRange(planesSub);
                    glControlMain.AddObjects(planesSub);

                    GLObjects.Add(edge);
                    glControlMain.AddObjects(edge);

                    flag = true;
                }
                n++;
            }
        }
        textBoxCalcInformation.AppendText("Generation of lattice planes: " + sw.ElapsedMilliseconds + "ms.\r\n");
    }
    #endregion

    #region 結晶格子軸を生成

    private void setAxesControl()
    {
        sw.Restart();

        var cry = formMain.Crystal;
        var max = new[] { cry.A, cry.B, cry.C }.Max();
        var vec = new[] { cry.A_Axis / max, cry.B_Axis / max, cry.C_Axis / max };
        var color = new[] { C4.Red, C4.Green, C4.Blue };

        var obj = new List<GLObject>(10);
        var label = new[] { "a", "b", "c" };
        for (int i = 0; i < 3; i++)
        {
            obj.Add(new Cylinder(-vec[i], vec[i] * 2 - 0.3 * vec[i].Normarize(), 0.075, new Material(color[i]), DrawingMode.Surfaces));
            obj.Add(new Cone(vec[i], -0.3 * vec[i].Normarize(), 0.15, new Material(color[i]), DrawingMode.Surfaces));
            obj.Add(new TextObject(label[i], 11, vec[i] + 0.1 * vec[i].Normarize(), 0, true, new Material(color[i]), glControlAxes));
        }
        obj.Add(new Sphere(new V3(0, 0, 0), 0.12, new Material(C4.Gray), DrawingMode.Surfaces));

        glControlAxes.DeleteAllObjects();
        glControlAxes.AddObjects(obj);
    }
    #endregion

    #region 結晶構造をセッティング (SetGLObjects)

    /// <summary>結晶構造をセッティング</summary>
    /// <param name="_crystal">nullでない場合は、原子座標の表・凡例・表示する原子のリスト・ラベルのチェックも更新する (261230Cl 訂正)</param>
    public void SetGLObjects(Crystal _crystal = null)
    {
        if (skipSetCrystal) return;

        textBoxCalcInformation.Clear();

        var sw = new Stopwatch();
        sw.Start();

        Crystal = _crystal ?? formMain.Crystal;

        if (_crystal != null)
        {
            atomCoordinateTable1.Crystal = Crystal;
            textBoxCalcInformation.AppendText($"Calculate coordinates table: {sw.ElapsedMilliseconds} ms.\r\n");
        }

        GLObjects.Clear();

        initAxesMatrix();

        setUnitCellPlanes();

        initBounds();

        SetLatticePlanes();

        setBoundPlanes();

        if (_crystal != null)
        {
            SetLegend();
            SetAtomsP();
            setCheckBoxShowLabelState();
        }

        setAtoms();

        setBondsAndPolyhedra();

        setLabel();

        removeObjects();//余計な原子を削除

        setSymmetryElements();// (260506Ch) removeObjects は Cylinder を結合として扱うため、対称要素はその後で追加する

        toolStripStatusLabelInitialization.Text = GLObjects.Count + " objects were created (" + StatusBarHelper.FormatElapsed(sw.Elapsed) + ")";// 260520Cl 時間表記を統一

        transferGLObjects();

        setAxesControl();

        Draw();
    }
    #endregion

    #region Draw
    public void Draw()
    {
        var sw = new Stopwatch();
        sw.Start();

        var world = formMain.Crystal.RotationMatrix.Transpose();
        //WorldMatrixを代入したら自動でRender()も行われる
        glControlMain.WorldMatrixEx = world;
        glControlAxes.WorldMatrixEx = world;

        toolStripStatusLabelRendering.Text = $"Rendering time: {StatusBarHelper.FormatElapsed(sw.Elapsed)}.";// 260520Cl 時間表記を統一
    }


    #endregion Draw

    #region マウスイベント

    private Point lastPosMain;
    private Point lastPosLight;
    private Point lastPosAxes;

    //Point animatitonStartPt, animationEndPt;

    /// <summary>マウスドラッグで回転</summary>
    private void glControlMain_MouseMove(object sender, MouseEventArgs e)
    {
        if (e.X > tabControl.Width || e.Y > tabControl.Height - 20)
            tabControl.SendToBack();

        if (e.Button == MouseButtons.Left)
        {
            var rot = getRotation(e, glControlMain.ClientSize, lastPosMain, false);
            formMain.Rotate((rot.X, rot.Y, rot.Z), rot.W);
        }
        //if (e.Button == MouseButtons.Right && IsHandleCreated && !IsDisposed)
        //    BeginInvoke(new Action(UpdateProjWidthBoxFromProjection)); // (260629Ch) → 260703Cl 削除: ジェスチャ単位の同期をやめ、GLControlAlpha.ProjWidthChanged イベント(状態変化単位)に一本化 (ホイールズームの同期漏れも解消)
        lastPosMain = new Point(e.X, e.Y);
    }

    private void glControlAxes_MouseMove(object sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            var rot = getRotation(e, glControlAxes.ClientSize, lastPosAxes, true);
            formMain.Rotate((rot.X, rot.Y, rot.Z), rot.W);
        }
        lastPosAxes = new Point(e.X, e.Y);
    }

    private void glControlLight_MouseMove(object sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            var rot = getRotation(e, glControlLight.ClientSize, lastPosLight, true);
            var rotMat = Matrix3d.CreateFromAxisAngle(-new V3(rot), rot.W);
            if (double.IsNaN(rotMat.M11)) return;
            var pos = rotMat * glControlLight.LightPosition;
            if (double.IsNaN(pos.X)) return;
            glControlLight.LightPosition = glControlMain.LightPosition = glControlAxes.LightPosition = pos;
            foreach (var c in legendControls)
                c.LightPosition = glControlLight.LightPosition;
        }
        lastPosLight = new Point(e.X, e.Y);
    }

    private static V4 getRotation(MouseEventArgs e, Size size, Point lastPos, bool ignoreZRotation)
    {
        double dx = e.X - lastPos.X, dy = lastPos.Y - e.Y;
        // 261230Cl 変更前
        //if (ignoreZRotation)
        //    return new V4(-dy, dx, 0, Math.Sqrt(dx * dx + dy * dy) / 360 * Math.PI);
        //else
        //{
        //    double x = e.X - size.Width / 2.0, y = e.Y - size.Height / 2.0, r = Math.Min(size.Width / 2.0, size.Height / 2.0);
        //    if (r * r * 0.7 > x * x + y * y)
        //        return new V4(-dy, dx, 0, Math.Sqrt(dx * dx + dy * dy) / 360 * Math.PI);
        //    else
        //    {
        //        double lastx = lastPos.X - size.Width / 2.0, lasty = lastPos.Y - size.Height / 2.0;
        //        var angle = Math.Atan2(x, y) - Math.Atan2(lastx, lasty);
        //        return new V4(0, 0, 1, angle);
        //    }
        //}
        // 261230Cl 変更: 同じ式を返す 2 つの分岐をまとめ、入れ子をなくした
        double x = e.X - size.Width / 2.0, y = e.Y - size.Height / 2.0, r = Math.Min(size.Width / 2.0, size.Height / 2.0);
        if (ignoreZRotation || r * r * 0.7 > x * x + y * y)
            return new V4(-dy, dx, 0, Math.Sqrt(dx * dx + dy * dy) / 360 * Math.PI);

        double lastx = lastPos.X - size.Width / 2.0, lasty = lastPos.Y - size.Height / 2.0;
        return new V4(0, 0, 1, Math.Atan2(x, y) - Math.Atan2(lastx, lasty));
    }

    /// <summary>原子を左ダブルクリックしたとき、その配位環境などを表示する (261230Cl 訂正)</summary>
    private void glControlMain_MouseDown(object sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left && e.Clicks == 2)
        {
            var index = SearchAtom(e.X, e.Y);
            //if (index > 0) // 261105Cl 変更前: GLObjects[0] の原子を無視していた (SearchAtom は見つからないとき -1 を返す)
            if (index >= 0) // 261105Cl 変更
            {
                tabControl.SelectedIndex = 6;

                List<string> result = [];
                var atom = GLObjects[index] as Sphere;
                var label = enabledAtoms[(atom.Tag as atomID).Index].Label.Trim();

                result.Add($"\r\n--------------------------------------------------------------\r\n");
                result.Add($"Selected Atom: {label} ({atom.Origin.X * 10:f3}, {atom.Origin.Y * 10:f3}, {atom.Origin.Z * 10:f3}) \t・・・0\r\n\r\n");

                //最近接原子を探索
                //var tmp = Crystal.Search(enabledAtoms[(atom.Tag as atomID).Index], 1); // 261105Cl 変更前: 常にそのサイトの第 1 等価位置の周りを探していたので、別の等価位置の原子をダブルクリックすると相対座標が画面の原子の周りと合わなかった (距離・角度は同じ)
                var clicked = atom.Origin + shift; // 261105Cl 追加: ダブルクリックした原子の位置 (Origin は投影中心からの座標)
                var tmp = Crystal.Search(enabledAtoms[(atom.Tag as atomID).Index], 1, Crystal.MatrixInverse * new Vector3DBase(clicked.X, clicked.Y, clicked.Z)); // 261105Cl 変更: その原子の周り
                for (int i = 0; i < tmp.Count - 1; i++)
                    if (tmp[i].X == tmp[i + 1].X && tmp[i].Y == tmp[i + 1].Y && tmp[i].Z == tmp[i + 1].Z)
                        tmp.RemoveAt(i--);


                tmp = tmp.Select(t => (t.X * 10, t.Y * 10, t.Z * 10, t.Distance * 10, t.Label.Trim())).ToList();
                result.Add("(The following coordinates are relative to the selected atom)\r\n");

                int n = 1;//0番目は自分自身なので、1からはじめる
                int count = 0;//結合角を求める上限数
                //for (int i = 1; n < 9 || i < 3; i++) // 261105Cl 変更前: 1 nm 以内の原子が少ないと tmp[n] が範囲外で例外
                for (int i = 1; (n < 9 || i < 3) && n < tmp.Count; i++) // 261105Cl 変更
                {
                    result.Add($"{Miscellaneous.Ordinal(i)} nearest: {tmp[n].Distance:f3} Å");
                    do
                    {
                        result.Add($"\t{tmp[n].Label} ({tmp[n].X:f3}, {tmp[n].Y:f3}, {tmp[n].Z:f3}) \t・・・{n} \r\n");
                        n++;
                    //} while (tmp[n].Distance - tmp[n - 1].Distance < 1E-4); // 261105Cl 変更前
                    } while (n < tmp.Count && tmp[n].Distance - tmp[n - 1].Distance < 1E-4); // 261105Cl 変更

                    if (count == 0 || tmp[n - 1].Distance / tmp[1].Distance < 1.2)
                        count = n;
                }

                for (int i = 1; i < result.Count; i++)
                    if (result[i - 1].StartsWith('\t') && result[i].StartsWith('\t'))
                        result[i] = result[i].Insert(0, "\t\t");

                result.Add($"\r\n");
                result.Add($"Bond angles");
                var angleMax = Math.Min(Math.Max(count, 3), tmp.Count); // 261105Cl 追加: 近接原子が 3 個未満のときの範囲外を防ぐ
                //for (int i = 1; i < Math.Max(count, 3); i++) // 261105Cl 変更前
                for (int i = 1; i < angleMax; i++) // 261105Cl 変更
                {
                    //for (int j = i + 1; j < Math.Max(count, 3); j++) // 261105Cl 変更前
                    for (int j = i + 1; j < angleMax; j++) // 261105Cl 変更
                    {
                        var angle = Vector3DBase.AngleBetVectors(new Vector3DBase(tmp[i].X, tmp[i].Y, tmp[i].Z), new Vector3DBase(tmp[j].X, tmp[j].Y, tmp[j].Z));
                        result.Add(i == 1 && j == 2 ? "\t\t" : "\t\t\t");
                        result.Add($"{tmp[i].Label}({i})-{label}(0)-{tmp[j].Label}({j}): {angle / Math.PI * 180:f2}°\r\n");
                    }
                }

                foreach (var res in result)
                    textBoxAtomInformation.AppendText(res);

                glControlMain.Render();
            }

        }
    }

    private int SearchAtom(int X, int Y)
    {
        //「幾何学」フォルダの「直線と点の距離.docx」を参照
        var ex = 2.0 * X / glControlMain.ClientSize.Width - 1;
        var ey = 1 - 2.0 * Y / glControlMain.ClientSize.Height;

        var m = Matrix4d.Transpose(glControlMain.ViewMatrix * glControlMain.ProjMatrix);
        double M11 = m.M11 - ex * m.M41, M12 = m.M12 - ex * m.M42, M13 = m.M13 - ex * m.M43, M14 = m.M14 - ex * m.M44;
        double M21 = m.M21 - ey * m.M41, M22 = m.M22 - ey * m.M42, M23 = m.M23 - ey * m.M43, M24 = m.M24 - ey * m.M44;

        double p = M13 * M22 - M23 * M12, q = M23 * M11 - M13 * M21, r = M12 * M21 - M22 * M11;
        double a = (M14 * M22 - M12 * M24) / r, b = (M24 * M11 - M14 * M21) / r, c = 0;
        double p2 = p * p, q2 = q * q, r2 = r * r, pq = p * q, qr = q * r, rp = r * p;

        var rot = Matrix4d.Transpose(glControlMain.WorldMatrix);

        var depthList = new SortedList<double, int>();
        for (int i = 0; i < GLObjects.Count; i++)
            //if (GLObjects[i] is Sphere sphere) // 261105Cl 変更前: 対称要素の反転中心 (Sphere, Tag は symmetryID) や表示していない原子も拾い、反転中心では呼び出し側の (Tag as atomID).Index で例外になっていた
            if (GLObjects[i] is Sphere { Tag: atomID, Rendered: true } sphere) // 261105Cl 変更: 表示中の原子だけ
            {
                var origin = rot * new V4(sphere.Origin, 1);
                double x = origin.X - a, y = origin.Y - b, z = origin.Z - c;
                if (sphere.Radius * sphere.Radius > ((q2 + r2) * x * x + (r2 + p2) * y * y + (p2 + q2) * z * z - 2 * (pq * x * y + qr * y * z + rp * z * x)) / (p2 + q2 + r2))
                    if (!depthList.ContainsKey(origin.Z))
                        depthList.Add(origin.Z, i);
            }

        return depthList.Count != 0 ? depthList.Last().Value : -1;

    }

    #endregion マウスイベント

    #region Unit cell タブ関連
    private void unitCell_PropertyChanged(object sender, EventArgs e)
    {
        if (SkipEvent) return;

        SkipEvent = true;
        groupBoxShowUnitCell.Enabled = checkBoxUnitCell.Checked;
        toolStripButtonUnitCell.Checked = checkBoxUnitCell.Checked;
        numericBoxSubCellA.Enabled = numericBoxSubCellB.Enabled = numericBoxSubCellC.Enabled = checkBoxShowSubCell.Checked; // 261105Cl 追加 (監査 H5): 分割数は Show Subcell のときだけ
        SkipEvent = false;


        setUnitCellPlanes();
        Draw();
    }
    #endregion

    #region イメージ保存orコピー

    private void saveImageToolStripMenuItem_Click(object sender, EventArgs e)
    {
        Bitmap bmp = null;
        var name = (sender as ToolStripMenuItem).Name.ToLower();
        // 261105Cl 変更: GenerateBitmap(true) で描き直してから読む (旧: GenerateBitmap() は SwapBuffers 後の back buffer をそのまま読むので、内容が保証されない)
        if (name.Contains("main"))
            //bmp = glControlMain.GenerateBitmap(); // 261105Cl 変更前
            bmp = glControlMain.GenerateBitmap(true); // 261105Cl 変更
        else if (name.Contains("axes"))
            //bmp = glControlAxes.GenerateBitmap(); // 261105Cl 変更前
            bmp = glControlAxes.GenerateBitmap(true); // 261105Cl 変更
        else if (name.Contains("light"))
            //bmp = glControlLight.GenerateBitmap(); // 261105Cl 変更前
            bmp = glControlLight.GenerateBitmap(true); // 261105Cl 変更
        else if (name.Contains("legend") && flowLayoutPanelLegend.Controls.Count > 0 && flowLayoutPanelLegend.ClientSize is { Width: > 0, Height: > 0 } size)
        {
            // 261105Cl 追加: 凡例 (原子ごとの GL の球 + ラベル) を 1 枚に合成する。
            // DrawToBitmap では GL の部分が空白になるので、球は GenerateBitmap で読み、ラベルは DrawToBitmap で描いて、画面上と同じ位置に重ねる
            bmp = new Bitmap(size.Width, size.Height);
            using var g = Graphics.FromImage(bmp);
            g.Clear(flowLayoutPanelLegend.BackColor);
            foreach (var c in flowLayoutPanelLegend.Controls.OfType<FlowLayoutPanel>().SelectMany(p => p.Controls.OfType<Control>()))
            {
                if (c.Width <= 0 || c.Height <= 0) continue;
                using var part = c is GLControlAlpha gl ? gl.GenerateBitmap(true) : new Bitmap(c.Width, c.Height);
                if (part == null) continue;
                if (c is not GLControlAlpha)
                    c.DrawToBitmap(part, new Rectangle(0, 0, c.Width, c.Height));
                g.DrawImage(part, new Rectangle(flowLayoutPanelLegend.PointToClient(c.PointToScreen(Point.Empty)), c.Size));
            }
        }

        if (bmp != null)
        try // 261124Cl 追加: 保存・コピーで例外が出ても Bitmap を解放する (codex2 第 3 回)
        {
            if (name.Contains("save"))
            {
                //var dialog = new SaveFileDialog { Filter = "Picture File[*.png]|*.png;" }; // 261124Cl 変更前: ダイアログと Bitmap を解放していなかった (codex2 第 2 回 C2-24)
                using var dialog = new SaveFileDialog { Filter = "Picture File[*.png]|*.png;" }; // 261124Cl
                if (dialog.ShowDialog() == DialogResult.OK)
                    bmp.Save(dialog.FileName, System.Drawing.Imaging.ImageFormat.Png);
            }
            else
                Clipboard.SetDataObject(bmp, true, 10, 100); // copy = true なのでこの後に解放してよい
        }
        finally { bmp.Dispose(); } // 261124Cl 追加
    }

    #endregion イメージ保存orコピー

    #region 3Dモデル (STL/3MF) エクスポート

    //260803Cl 追加: 表示中の構造モデルを 3D プリント用に書き出す (Phase 0: バイナリSTL / Phase 1: 3MF色分け)。
    //表示メッシュ (原子=Sphere, 結合=Cylinder, 配位多面体=Polyhedron など閉じた立体) をそのまま出力する。
    //ラベル (TextObject)・境界面/格子面 (Polygon) は印刷できないため対象外。単位胞枠 (Lines) は円柱に変換して含められる (261230Cl 訂正)。
    //260804Cl 変更: オプション選択フォーム全面化 (要素選択/多面体スタイル/細結合の増径/形式選択)。旧実装は commit 811e8396 参照
    private void exportModelToolStripMenuItem_Click(object sender, EventArgs e)
    {
        //GLObject[] objs; // 261105Cl 変更前 (4 行): 分解後の多面体の面と対称要素も対象にしていた
        //lock (lockObj1)
        //    objs = [.. GLObjects];
        //var snaps = ModelExporter.Collect(objs);
        //var lineSnaps = ModelExporter.CollectLines(objs);
        var (snaps, lineSnaps) = CollectExportSnapshots(); // 261105Cl 変更
        if (snaps.Count == 0 && lineSnaps.Count == 0)
        {
            //260805Cl 変更: メッセージを多言語化 (旧は英語直書き)
            MessageBox.Show(Localization.Loc(
                en: "No printable solid objects (atoms, bonds, or polyhedra) are displayed.",
                ja: "印刷できる立体 (原子・結合・配位多面体) が表示されていません。",
                de: "Es werden keine druckbaren Körper (Atome, Bindungen, Polyeder) angezeigt.",
                fr: "Aucun solide imprimable (atomes, liaisons, polyèdres) n'est affiché.",
                es: "No se muestra ningún sólido imprimible (átomos, enlaces o poliedros).",
                pt: "Nenhum sólido imprimível (átomos, ligações ou poliedros) está sendo exibido.",
                it: "Nessun solido stampabile (atomi, legami o poliedri) è visualizzato.",
                ru: "Не отображается ни одного печатаемого тела (атомы, связи, полиэдры).",
                zhHans: "未显示可打印的实体 (原子、键或多面体)。",
                zhHant: "未顯示可列印的實體 (原子、鍵或多面體)。",
                ko: "출력 가능한 입체 (원자, 결합, 다면체) 가 표시되어 있지 않습니다."),
                //Localization.Loc(en: "Export 3D Model", ja: "3Dモデルの出力", de: "3D-Modell exportieren", fr: "Exporter le modèle 3D", es: "Exportar modelo 3D", pt: "Exportar modelo 3D", it: "Esporta modello 3D", ru: "Экспорт 3D-модели", zhHans: "导出 3D 模型", zhHant: "匯出 3D 模型", ko: "3D 모델 내보내기"), // 261105Cl 変更前
                Localization.Loc(en: "Export 3D model", ja: "3Dモデルの出力", de: "3D-Modell exportieren", fr: "Exporter le modèle 3D", es: "Exportar modelo 3D", pt: "Exportar modelo 3D", it: "Esporta modello 3D", ru: "Экспорт 3D-модели", zhHans: "导出 3D 模型", zhHant: "匯出 3D 模型", ko: "3D 모델 내보내기"), // 261105Cl 変更 (作者決定 K5: 英語の表示を sentence case に)
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        //using var dlg = new FormExport3DModel(snaps, lineSnaps); // 261219Cl 変更前
        using var dlg = new FormExport3DModel(snaps, lineSnaps, Crystal?.RotationMatrix); // 261219Cl 変更: GLB の寸法は表示の向きに回した後の範囲で決める
        if (dlg.ShowDialog(this) != DialogResult.OK)
            return;

        //ファイル名に使えない文字を除去した結晶名を既定ファイル名にする
        var name = string.Concat((Crystal?.Name ?? "model").Split(System.IO.Path.GetInvalidFileNameChars()));
        //var sfd = new SaveFileDialog { Filter = dlg.Use3mf ? "3MF File[*.3mf]|*.3mf" : "STL File[*.stl]|*.stl", FileName = name }; // 261219Cl 変更前
        var sfd = new SaveFileDialog { Filter = dlg.UseGlb ? "glTF binary[*.glb]|*.glb" : dlg.Use3mf ? "3MF File[*.3mf]|*.3mf" : "STL File[*.stl]|*.stl", FileName = name }; // 261219Cl 変更: GLB を追加
        if (sfd.ShowDialog() != DialogResult.OK)
            return;

        //260805Cl 変更: 組み立て〜出力〜ログを ExportModel へ集約 (マクロ StructureViewer.Export3DModel と共用)。旧実装は本メソッド内に展開されていた (commit 71af90ee 参照)
        try // 261220Ch
        {
            ExportModel(sfd.FileName, dlg.Use3mf, dlg.MmPerNm,
                dlg.IncludeAtoms, dlg.IncludeBonds, dlg.IncludePolyhedra, dlg.PolyhedraAsEdges, dlg.PolyEdgeRadiusNm,
                dlg.IncludeCellEdges, dlg.EdgeRadiusNm, dlg.ThickenBonds, dlg.MinBondRadiusNm, snaps, lineSnaps,
                dlg.PolyhedraAsMesh, dlg.PolyPitchNm, dlg.PolyBarRadiusNm,//260805Cl 追加: 透かし格子 (バー径は稜線とは別指定)
                dlg.UseGlb);//261219Cl 追加: glTF (GLB)
        }
        catch (Exception ex) when (ex is System.IO.IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>
    /// 260805Cl 追加: エクスポート対象の組み立て → STL/3MF 書き出し → 情報欄へのログ (ダイアログ経由とマクロ経由の共通部)。
    /// 半径系の引数は nm。戻り値はログに出す情報文字列 (マクロ StructureViewer.Export3DModel が return する)。
    /// </summary>
    //260805Cl 変更: 透かし格子 (polyhedraAsMesh/polyPitchNm) を追加。旧シグネチャ:
    //internal string ExportModel(string filename, bool use3mf, double scale,
    //    bool includeAtoms, bool includeBonds, bool includePolyhedra, bool polyhedraAsEdges, double polyEdgeRadiusNm,
    //    bool includeCellEdges, double cellEdgeRadiusNm, bool thickenBonds, double minBondRadiusNm,
    //    List<MeshSnapshot> snaps, List<MeshSnapshot> lineSnaps)
    internal string ExportModel(string filename, bool use3mf, double scale,
        bool includeAtoms, bool includeBonds, bool includePolyhedra, bool polyhedraAsEdges, double polyEdgeRadiusNm,
        bool includeCellEdges, double cellEdgeRadiusNm, bool thickenBonds, double minBondRadiusNm,
        List<MeshSnapshot> snaps, List<MeshSnapshot> lineSnaps, bool polyhedraAsMesh = false, double polyPitchNm = 0,
        double polyBarRadiusNm = 0,//260805Cl 追加: メッシュバー径 (0 なら稜線径と同じ)
        bool useGlb = false)//261219Cl 追加: glTF (GLB) で書く (use3mf より優先)。旧シグネチャの末尾は double polyBarRadiusNm = 0)
    {
        //オプションに従ってエクスポート対象を組み立てる
        var export = new List<MeshSnapshot>();
        foreach (var s in snaps)
        {
            var isAtom = s.Kind is SnapshotKind.Sphere or SnapshotKind.Ellipsoid;
            var isPoly = s.Kind == SnapshotKind.Polyhedron;
            if (isAtom ? !includeAtoms : isPoly ? !includePolyhedra || polyhedraAsEdges || polyhedraAsMesh : !includeBonds)//260805Cl 変更: mesh 追加
                continue;
            //細すぎる結合 (円柱) は元プリミティブ情報から印刷可能な太さで再生成する
            if (!isAtom && !isPoly && thickenBonds && s.Kind == SnapshotKind.Cylinder && s.PipeRadius1 > 0 && s.PipeRadius1 < minBondRadiusNm)
                export.Add(MeshSnapshot.From(new Cylinder(s.PipeOrigin, s.PipeVector, minBondRadiusNm, new Material(s.Argb), DrawingMode.Surfaces)));
            else
                export.Add(s);
        }
        if (includePolyhedra && (polyhedraAsEdges || polyhedraAsMesh))//多面体を稜線枠 (円柱+頂点球) で出力
            export.AddRange(ModelExporter.CylinderizeLines(snaps.Where(s => s.Kind == SnapshotKind.Polyhedron), polyEdgeRadiusNm));
        if (includePolyhedra && polyhedraAsMesh && polyPitchNm > 0)//260805Cl 追加: 透かし格子 (面内メッシュバー。端は稜線円柱に埋まるので端点球なし)
            export.AddRange(ModelExporter.CylinderizeLines(
                ModelExporter.GenerateFaceGrids(snaps.Where(s => s.Kind == SnapshotKind.Polyhedron), polyPitchNm),
                polyBarRadiusNm > 0 ? polyBarRadiusNm : polyEdgeRadiusNm, cornerSpheres: false));//260805Cl 変更: バー径を独立指定可に
        if (includeCellEdges)//単位胞枠を円柱+角球に変換して追加
            export.AddRange(ModelExporter.CylinderizeLines(lineSnaps, cellEdgeRadiusNm));
        if (export.Count == 0)
            throw new InvalidOperationException("Export 3D Model: nothing to export.");//ダイアログ経由では到達しない (OK ボタンが無効化される)

        var name = string.Concat((Crystal?.Name ?? "model").Split(System.IO.Path.GetInvalidFileNameChars()));
        int count;
        //if (use3mf) // 261219Cl 変更前
        if (use3mf || useGlb) // 261219Cl 変更: GLB も材質の名前に元素名を使う
        {
            //RGB → 元素名のマップ (同色の複数元素は "/" 連結)。原子由来でない色 (対称要素・枠など) は #RRGGBB のまま
            var colorNames = new Dictionary<int, string>();
            foreach (var a in Crystal.Atoms.Where(a => a.GLEnabled))
            {
                var key = a.Argb & 0xFFFFFF;
                if (!colorNames.TryGetValue(key, out var nm))
                    colorNames[key] = a.ElementName;
                else if (!nm.Split('/').Contains(a.ElementName))
                    colorNames[key] = nm + "/" + a.ElementName;
            }
            //count = ModelExporter.Export3mf(filename, export, scale, name, colorNames); // 261219Cl 変更前
            count = useGlb // 261219Cl 変更: GLB は表示の向き (結晶の回転) で書く
                ? ModelExporter.ExportGlb(filename, export, scale, name, colorNames, Crystal?.RotationMatrix)
                : ModelExporter.Export3mf(filename, export, scale, name, colorNames);
        }
        else
            count = ModelExporter.ExportStl(filename, export, scale);

        //var (mn, mx) = ModelExporter.GetBounds(export); // 261219Cl 変更前
        var (mn, mx) = ModelExporter.GetBounds(export, useGlb ? Crystal?.RotationMatrix : null); // 261219Cl 変更: GLB は表示の向きに回して書くので、寸法も回した後の範囲で
        var size = mx - mn;
        var info = $"Exported {count} triangles to {System.IO.Path.GetFileName(filename)} " +
            $"({size.X * scale:f1} × {size.Y * scale:f1} × {size.Z * scale:f1} mm, {scale:f3} mm/nm).";
        textBoxCalcInformation.AppendText(info + "\r\n");
        return info;
    }

    /// <summary>260805Cl 追加: メインビューの描画画像を PNG 保存する (マクロ StructureViewer.SaveImage 用。filename が空ならダイアログ)。</summary>
    internal void SaveMainImage(string filename)
    {
        //using var bmp = glControlMain.GenerateBitmap(); // 261105Cl 変更前
        using var bmp = glControlMain.GenerateBitmap(true); // 261105Cl 変更: 描き直してから読む (保存・コピーのメニューと同じ)
        if (bmp == null)
            throw new InvalidOperationException("SaveImage: the 3D view is not ready.");
        if (string.IsNullOrEmpty(filename))
        {
            var dialog = new SaveFileDialog { Filter = "Picture File[*.png]|*.png;" };
            if (dialog.ShowDialog() == DialogResult.OK)
                bmp.Save(dialog.FileName, System.Drawing.Imaging.ImageFormat.Png);
        }
        else
            bmp.Save(filename, System.Drawing.Imaging.ImageFormat.Png);
    }

    /// <summary>
    /// 260805Cl 追加: --capture (GuiCapture) 用に、表示中のモデルから 3D モデル出力ダイアログを生成する。
    /// FormExport3DModel は引数付きコンストラクタしか持たないので reflection 単独生成では撮れない。
    /// 出力対象が何も無いときは null を返す。
    /// </summary>
    internal FormExport3DModel PrepareCaptureExport3DModelDialog()
    {
        //GLObject[] objs; // 261105Cl 変更前 (4 行)
        //lock (lockObj1)
        //    objs = [.. GLObjects];
        //var snaps = ModelExporter.Collect(objs);
        //var lineSnaps = ModelExporter.CollectLines(objs);
        var (snaps, lineSnaps) = CollectExportSnapshots(); // 261105Cl 変更
        return snaps.Count == 0 && lineSnaps.Count == 0 ? null : new FormExport3DModel(snaps, lineSnaps);
    }

    /// <summary>
    /// 261105Cl 追加: 3D モデル出力の対象 (閉じた立体と単位胞の枠の線) を、表示中の GLObjects から集める (メニュー・マクロ・撮影ハーネスで共用)。
    /// 配位多面体は描画用に面 (Polygon) へ分解してあるので、面の代わりに分解前の Polyhedron (polyhedronID.Source) を入れる (面のままだと閉じた立体でないため出力されなかった)。
    /// 対称要素 (symmetryID) は印刷の対象外 (反転中心の球が原子として、対称軸の線が単位胞の枠として出ていた)。
    /// </summary>
    internal (List<MeshSnapshot> Solids, List<MeshSnapshot> Lines) CollectExportSnapshots()
    {
        GLObject[] objs;
        lock (lockObj1)
            objs = [.. GLObjects];
        //GLObject[] targets = [.. objs.Where(o => o.Tag is not (symmetryID or polyhedronID)), // 261105Cl 変更前
        GLObject[] targets = [.. objs.Where(o => o.Tag is not (symmetryID or polyhedronID or subCellID)), // 261105Cl 変更 (監査 H5): 副格子の線は画面上の目安なので出力しない (単位胞の枠と同じ太さの棒になり原子を貫く)
            .. objs.Select(o => o.Tag).OfType<polyhedronID>().Select(t => t.Source).Distinct()];
        return (ModelExporter.Collect(targets), ModelExporter.CollectLines(targets));
    }

    #endregion 3Dモデル (STL/3MF) エクスポート

    #region toolStripButton ライト、結晶軸、凡例
    private void toolStripButtonCrystalAxes_CheckedChanged(object sender, EventArgs e) => glControlAxes.Visible = toolStripButtonCrystalAxes.Checked;

    private void toolStripButtonLightingBall_CheckedChanged(object sender, EventArgs e) => glControlLight.Visible = toolStripButtonLightDirection.Checked;

    private void toolStripButtonLegend_CheckedChanged(object sender, EventArgs e) => SetLegend();
    private void toolStripButtonAtomObjects_CheckedChanged(object sender, EventArgs e)
    {
        SetGLObjects(null);
        toolStripButtonAtomLabels.Enabled = toolStripButtonAtomObjects.Checked;
    }

    private void toolStripButtonUnitCell_CheckedChanged(object sender, EventArgs e)
    {
        if (SkipEvent) return;
        tabControl.SelectTab(tabPageUnitCell);
        checkBoxUnitCell.Checked = toolStripButtonUnitCell.Checked;
    }

    private void toolStripButtonAtomLabels_CheckedChanged(object sender, EventArgs e)
    {
        if (SkipEvent) return;
        tabControl.SelectTab(tabPageMisc);
        checkBoxShowLabel.Checked = toolStripButtonAtomLabels.Checked;
    }

    private void toolStripButtonSymmetryElements_CheckedChanged(object sender, EventArgs e)
    {
        if (SkipEvent) return;
        tabControl.SelectTab(tabPageSymElems);
        checkBoxShowSymmetryElements.Checked = toolStripButtonSymmetryElements.Checked;
    }
    #endregion

    #region 印刷関連

    private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
    {
        /*
        System.Drawing.Printing.PageSettings ps = printDocument1.PrinterSettings.DefaultPageSettings;
        //用紙サイズ取得 このサイズは1/100インチ
        float height = (ps.PaperSize.Height - ps.Margins.Top - ps.Margins.Bottom) / 100f;
        float width = (ps.PaperSize.Width - ps.Margins.Left - ps.Margins.Right) / 100f;

        if (printDocument1.PrinterSettings.DefaultPageSettings.Landscape)
        {//縦横を逆転
            float temp = width; width = height; height = temp;
        }
        //解像度300dpiのときのイメージサイズは
        Bitmap bmp = glAlpha.GenerateBitmap(glControlMain, (int)(width * 300), (int)(height * 300));

        bmp.SetResolution(300, 300);

        e.Graphics.PageUnit = GraphicsUnit.Inch;
        e.Graphics.DrawImage(bmp, new PointF(ps.Margins.Top / 100f, ps.Margins.Left / 100f));
        e.HasMorePages = false;
        */
    }

    // 261230Cl 変更前: 下の 3 つは、対応するメニュー項目が Designer に無く、どこからも呼ばれない
    //private void pageSetupToolStripMenuItem_Click(object sender, EventArgs e)
    //{
    //    if (pageSetupDialog1.ShowDialog() == DialogResult.OK)
    //        printDocument1.PrinterSettings = pageSetupDialog1.PrinterSettings;
    //}
    //
    //private void printPerviewToolStripMenuItem_Click(object sender, EventArgs e) =>
    //    // 印刷プレビューを表示
    //    printPreviewDialog1.ShowDialog();
    //
    //private void printToolStripMenuItem_Click(object sender, EventArgs e)
    //{
    //    if (printDialog1.ShowDialog() == DialogResult.OK)
    //        printDocument1.Print();
    //}

    #endregion 印刷関連

    #region Bounds(境界)　関連　イベント
    private void radioButtonUnitCell_CheckedChanged(object sender, EventArgs e)
    {
        if (SkipEvent)
            return;
        tabControlBoundOption.SelectedIndex = radioButtonBoundUnitCell.Checked ? 0 : 1;
        SetGLObjects();
    }
    private void numericBoxCMax_ValueChanged(object sender, EventArgs e)
    {
        if (SkipEvent)
            return;
        SetGLObjects();
    }

    private void buttonSetCenterOrRange_Click(object sender, EventArgs e)
    {
        if (sender is Button button)
        {
            SkipEvent = true;
            if (button.Name.Contains("Center"))
                numericBoxACenter.Value = numericBoxBCenter.Value = numericBoxCCenter.Value = Convert.ToDouble(button.Tag as string, System.Globalization.CultureInfo.InvariantCulture); // 261231Cl 変更: 小数点がコンマの地域でも "0.5" を 0.5 と読む
            else
                numericBoxARange.Value = numericBoxBRange.Value = numericBoxCRange.Value = Convert.ToDouble(button.Tag as string, System.Globalization.CultureInfo.InvariantCulture); // 261231Cl 変更: 小数点がコンマの地域でも "0.5" を 0.5 と読む
            SkipEvent = false;

            SetGLObjects();
        }
    }

    private void checkBoxShowBoundPlanes_CheckedChanged(object sender, EventArgs e)
    {
        SetGLObjects(null);
    }

    private void BoundControl_BoundsChanged(object sender, EventArgs e)
    {
        if (SkipEvent)
            return;
        if (formMain.crystalControl.SkipEvent)//crystalControlが更新中の時の変更はキャンセル
            return;
        SetGLObjects(null);
    }

    #endregion

    #region LatticePlane 関連　イベント
    private void LatticePlaneControl_LatticePlaneChanged(object sender, EventArgs e)
    {
        if (SkipEvent)
            return;
        if (formMain.crystalControl.SkipEvent)//crystalControlが更新中の時の変更はキャンセル
            return;
        SetGLObjects(null);
    }

    /// <summary>格子面・境界面の不透明度が変わったとき。261231Cl 変更: 図形は変わらないので、面の材質だけを差し替える (以前は原子・結合・ラベルまで全部を作り直した)</summary>
    private void numericBoxLatticePlaneOpacity_ValueChanged(object sender, EventArgs e)
    {
        if (SkipEvent)
            return;
        //SetGLObjects(null); // 261231Cl 変更前
        foreach (var o in GLObjects)
            if (o.Tag is latticeID or boundsID)
                o.Material = new Material(o.Material.Argb, (o.Tag is latticeID ? numericBoxLatticePlaneOpacity : numericBoxBoundPlanesOpacity).Value);
        Draw();
    }

    #endregion

    #region Bond 関連イベント
    private void BondControl_BondsChanged(object sender, EventArgs e)
    {
        if (SkipEvent || formMain.crystalControl.SkipEvent)//crystalControlが更新中の時の変更はキャンセル
            return;
        SetGLObjects(null);
    }

    #endregion

    #region Atom コントロール関連イベント
    private void tabControl_SelectedIndexChanged(object sender, EventArgs e)
        => MoveAtomControl(tabControl.SelectedTab == tabPageAtom);
    private void MoveAtomControl(bool flag)
    {
        if (flag)
        {
            TopMost = true;
            atomControl.DebyeWallerTabVisible = atomControl.ScatteringFactorTabVisible = false;
            atomControl.AppearanceTabVisible = true;
            atomControl.dataGridView.Columns["enabledColumn"].Visible = true;
            formMain.crystalControl.tabPageAtom.Controls.Add(labelMessage);
            tabPageAtom.Controls.Add(atomControl);
            TopMost = false;
        }
        else
        {
            atomControl.DebyeWallerTabVisible = atomControl.ScatteringFactorTabVisible = true;
            atomControl.AppearanceTabVisible = false;
            atomControl.dataGridView.Columns["enabledColumn"].Visible = false;

            tabPageAtom.Controls.Add(labelMessage);
            formMain.crystalControl.tabPageAtom.Controls.Add(atomControl);
        }
    }

    private void AtomControl_ItemsChanged(object sender, EventArgs e)
    {
        //AtomControlのItemsChangedイベントは拾わなくて良い。
        //CrystalControlでこのイベントが拾われ、GenerateFromInterface()されたあと、
        //FormMainから通知が来る。
    }
    private void AtomControl_GLEnableChanged(object sender, EventArgs e)
    {
        if (SkipEvent || formMain.crystalControl.SkipEvent)//crystalControlが更新中の時の変更はキャンセル
            return;
        SetGLObjects(formMain.crystalControl.Crystal);
    }
    #endregion

    #region 凡例の描画
    private void SetLegend()
    {
        sw.Restart();

        if (!toolStripButtonLegend.Checked)
        {
            flowLayoutPanelLegend.Controls.Clear();
        }
        else
        {
            var size = new Size(numericBoxLegendSize.ValueInteger, numericBoxLegendSize.ValueInteger);

            var atoms = atomControl.GetAll().Where(a => a.GLEnabled).ToList();
            if (atoms.Count == 0)
            {
                flowLayoutPanelLegend.Controls.Clear(); // 261105Cl 追加: 原子をすべて非表示にしたとき、前の凡例が残っていた
                return;
            }
            if (atoms.Count > 40 && !checkBoxGroupByElement.Checked)
            {
                checkBoxGroupByElement.Checked = true;
                return;
            }

            if (checkBoxGroupByElement.Checked)
            {
                //260718Cl 変更: 元素ごとの Count+First+Remove 反復 (O(n²)) を、元順序で最後の 1 つだけ残す RemoveAll に
                //(旧コードは First を繰り返し削除するため、各元素の「最後」の原子が残る挙動。lastIndex 判定で同じ結果になる)
                var lastIndex = new Dictionary<int, int>();
                for (int i = 0; i < atoms.Count; i++)
                    lastIndex[atoms[i].AtomicNumber] = i;
                var keep = new HashSet<int>(lastIndex.Values);
                var index = 0;
                atoms.RemoveAll(_ => !keep.Contains(index++));
            }

            //コントロールが足りなかったら追加
            if (legendControls.Count < atoms.Count)
                for (int i = legendControls.Count; i < atoms.Count; i++)
                {
                    legendControls.Add(new GLControlAlpha
                    {
                        AllowMouseRotation = false,
                        AllowMouseScaling = false,
                        AllowMouseTranslating = false,
                        Name = $"legend{i}",
                        ProjWidth = 2.2D,
                        LightPosition = glControlLight.LightPosition,
                        WorldMatrix = glControlLight.WorldMatrix,
                        ViewFrom = glControlLight.ViewFrom
                    });
                    legendControls[i].SkipRendering = true;
                    legendControls[i].MouseDown += legendControl_MouseClick;

                    legendLabels.Add(new Label { Font = Font, AutoSize = true });
                    legendPanels.Add(new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, FlowDirection = FlowDirection.TopDown, Margin = new Padding(1, 1, 1, 8), });
                    legendPanels[i].Controls.AddRange([legendControls[i], legendLabels[i]]);

                }

            glControlMain.SkipRendering = true;
            flowLayoutPanelLegend.SuspendLayout();

            //表示されているコントロールが多すぎたら削除
            while (atoms.Count < flowLayoutPanelLegend.Controls.Count)
                flowLayoutPanelLegend.Controls.RemoveAt(atoms.Count);

            var maxRadius = atoms.Max(a => a.Radius);
            //凡例を設定
            for (int i = 0; i < atoms.Count; i++)
            {
                var a = atoms[i];

                legendLabels[i].Text = checkBoxGroupByElement.Checked ? $"{a.AtomicNumber}: {AtomStatic.AtomicName(a.AtomicNumber)}" : a.Label;
                legendLabels[i].Margin = new Padding((size.Width - legendLabels[i].Size.Width) / 2, 0, 0, 0);

                legendControls[i].SkipRendering = true;
                legendControls[i].Tag = legendLabels[i].Text;
                legendControls[i].DeleteAllObjects();
                if (legendControls[i].Size != size)
                    legendControls[i].Size = size;
                legendControls[i].AddObjects(new Sphere(new V3(0, 0, 0), a.Radius / maxRadius, new Material(a.Argb, a.Texture), DrawingMode.Surfaces));
                legendControls[i].SkipRendering = false;
                legendControls[i].Render();

                legendControls[i].ToolTip = $"Legend for {legendLabels[i].Text}\r\n  Click to show/hide the label";

                if (flowLayoutPanelLegend.Controls.Count <= i)
                    flowLayoutPanelLegend.Controls.Add(legendPanels[i]);
            }

            flowLayoutPanelLegend.ResumeLayout();
            glControlMain.SkipRendering = false;
        }

        textBoxCalcInformation.AppendText($"Generation of legend control: {sw.ElapsedMilliseconds}ms.\r\n");

        SkipEvent = true;
        // 260521Cl: numericBoxClientWidth/Height → sizeControl1 へ置換
        //numericBoxClientWidth.Value = glControlMain.ClientSize.Width;
        //numericBoxClientHeight.Value = glControlMain.ClientSize.Height;
        sizeControl1.Value = glControlMain.ClientSize;
        SkipEvent = false;
    }

    private void legendControl_MouseClick(object sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            var s = (sender as GLControlAlpha).Tag as string;

            var list = enabledAtoms.Where(a => checkBoxGroupByElement.Checked ? a.ElementName == s : a.Label == s).ToList();

            if (list.Count != 0)
            {
                var showLabel = !list[0].ShowLabel;
                list.ForEach(a => a.ShowLabel = showLabel);
                SetGLObjects();
            }
            setCheckBoxShowLabelState();
        }
    }
    #endregion

    #region 凡例、光源方向、結晶軸のサイズ変更
    private void numericBoxLegendSize_ValueChanged(object sender, EventArgs e) => SetLegend();

    private void numericBoxAxesSize_ValueChanged(object sender, EventArgs e)
    {
        glControlAxes.Size = new Size(numericBoxAxesSize.ValueInteger, numericBoxAxesSize.ValueInteger);
        glControlAxes.Location = new Point(0, glControlMain.Size.Height - glControlAxes.Size.Height);
    }

    private void numericBoxLightSize_ValueChanged(object sender, EventArgs e)
    {
        glControlLight.Size = new Size(numericBoxLightSize.ValueInteger, numericBoxLightSize.ValueInteger);
    }
    #endregion

    #region Vestaと同じような見栄えにする。
    private void toolStripButtonLikeVesta_Click(object sender, EventArgs e)
    {
        skipSetCrystal = true;

        foreach (var atoms in formMain.crystalControl.Crystal.Atoms)
            atoms.ResetVesta();

        formMain.crystalControl.bondControl.Clear();
        ConvertCrystalData.SetOpenGL_property(formMain.crystalControl.Crystal);
        formMain.crystalControl.bondControl.AddRange(formMain.crystalControl.Crystal.Bonds);
        skipSetCrystal = false;
        SetGLObjects(formMain.crystalControl.Crystal);
    }
    #endregion

    #region 描画品質を決定
    private void comboBoxRenderingQuality_SelectedIndexChanged(object sender, EventArgs e)
    {
        // 261230Cl 変更前
        //if (comboBoxRenderingQuality.SelectedIndex == 0)
        //{
        //    Cone.Default = (1, 16);
        //    Cylinder.Default = (1, 16);
        //    Sphere.DefaultSlices = 3;
        //    if (glControlMainDDP != null)
        //        glControlMainDDP.DualDepthPeelingPasses = 24; // (260319Ch) 軽量設定でも前後 48 層までは peel できるようにする
        //}
        //else if (comboBoxRenderingQuality.SelectedIndex == 1)
        //{
        //    Cone.Default = (1, 24);
        //    Cylinder.Default = (1, 24);
        //    Sphere.DefaultSlices = 4;
        //    if (glControlMainDDP != null)
        //        glControlMainDDP.DualDepthPeelingPasses = 48; // (260319Ch) 標準設定では前後 96 層まで peel して色破綻を減らす
        //}
        //else
        //{
        //    Cone.Default = (1, 48);
        //    Cylinder.Default = (1, 48);
        //    Sphere.DefaultSlices = 6;
        //    if (glControlMainDDP != null)
        //        glControlMainDDP.DualDepthPeelingPasses = 96; // (260319Ch) 高品質設定では前後 192 層相当まで peel して重なりの深い場面に対応する
        //}
        // 261230Cl 変更: 同じ形の 3 つの分岐を、値の表にした
        var (stacks, sphereSlices, peelPasses) = comboBoxRenderingQuality.SelectedIndex switch
        {
            0 => (16, 3, 24), // (260319Ch) 軽量設定でも前後 48 層までは peel できるようにする
            1 => (24, 4, 48), // (260319Ch) 標準設定では前後 96 層まで peel して色破綻を減らす
            _ => (48, 6, 96), // (260319Ch) 高品質設定では前後 192 層相当まで peel して重なりの深い場面に対応する
        };
        Cone.Default = (1, stacks);
        Cylinder.Default = (1, stacks);
        Sphere.DefaultSlices = sphereSlices;
        glControlMainDDP?.DualDepthPeelingPasses = peelPasses;
        if (atomControl != null)
            SetGLObjects(formMain.crystalControl.Crystal);
    }

    /// <summary>261209Cl 追加 (ReciPro issue #75): 透明描画の DDP・PPLL の主表示を作る。透明描画の方式でそれを初めて選んだときに呼ぶ (旧は Load で両方作っていた)。
    /// 設定は旧 Load と同じ。DDP の peel の回数は描画品質のコンボに合わせる (comboBoxRenderingQuality_SelectedIndexChanged と同じ値)</summary>
    private GLControlAlpha createMainControl(TransparencyModes mode)
    {
        var ppll = mode == TransparencyModes.PPLL;
        var control = new GLControlAlpha(ppll ? GLControlAlpha.FragShaders.PPLL : GLControlAlpha.FragShaders.DDP)
        {
            AllowMouseRotation = false,
            AllowMouseScaling = true,
            AllowMouseTranslating = true,
            BorderStyle = BorderStyle.Fixed3D,
            MaxHeight = 1440,
            MaxWidth = 2560,
            Name = ppll ? "glControlMainPPLL" : "glControlMainDDP",
            NodeCoefficient = ppll ? 10 : 1,
            ProjectionMode = GLControlAlpha.ProjectionModes.Orhographic,
            ProjWidth = 4D,
            RotationMode = GLControlAlpha.RotationModes.Object,
            TranslatingMode = GLControlAlpha.TranslatingModes.View,
            PostAntiAliasing = GLControlAlpha.PostAntiAliasingModes.FXAA, // (260319Ch) PPLL・DDP は MSAA の代わりに軽い後段 FXAA を既定で試す
            Dock = DockStyle.Fill,
            Visible = false,
        };
        if (control.Program < 1) // GL の窓 (CreateGraphics) を用意できなかった: 何も描けない部品を成功として残さない (呼び出し元が知らせて元の方式に戻す)
            throw new InvalidOperationException("the OpenGL control could not be prepared.");
        if (!ppll)
            control.DualDepthPeelingPasses = comboBoxRenderingQuality.SelectedIndex switch { 0 => 24, 1 => 48, _ => 96 };
        control.MouseDown += glControlMain_MouseDown;
        control.MouseMove += glControlMain_MouseMove;
        control.ProjWidthChanged += glControlMain_ProjWidthChanged; // 260703Cl 追加
        control.ProjectionModeChanged += glControlMain_ProjectionModeChanged; // 261105Cl 追加
        return control;
    }

    private void enableDDPToolStripMenuItem_Click(object sender, EventArgs e)
    {
        var currentMode = glControlMain == null ? TransparencyModes.ZSORT : getTransparencyModeFromControl(glControlMain);
        ddpDeveloperModeEnabled = !ddpDeveloperModeEnabled; // (260319Ch) Tool menu から DDP の露出だけを切り替える
        updateDdpDeveloperMenuState();
        rebuildTransparencyModeItems(currentMode);
    }


    private void comboBoxTransparency_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (updatingTransparencyModeItems || comboBoxTransparency.SelectedIndex < 0)
            return;

        var selectedMode = getTransparencyModeFromComboIndex(comboBoxTransparency.SelectedIndex);
        if (selectedMode == getTransparencyModeFromControl(glControlMain))
            return;//変更が無かったら何もしない。

        if (selectedMode == TransparencyModes.PPLL && !GLControlAlpha.PpllEnabled)
        {
            MessageBox.Show("PPLL mode requires OpenGL 4.3 or later,\r\n" +
                " but the current version is " + GLControlAlpha.VersionStr + ". Sorry.", "Caution!");
            comboBoxTransparency.SelectedIndex = getComboIndexFromTransparencyMode(TransparencyModes.ZSORT);
            return;
        }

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

        // var gNew = comboBoxTransparency.SelectedIndex == 0 ? glControlMainZsort : glControlMainPPLL;
        //var gNew = selectedMode == TransparencyModes.ZSORT ? glControlMainZsort :
        //    selectedMode == TransparencyModes.DDP ? glControlMainDDP : glControlMainPPLL; // (260319Ch) combo の見た目 index ではなく論理モードで切り替える // 261209Cl 変更前
        // 261209Cl 変更 (issue #75): DDP・PPLL の主表示は、初めて選んだときにここで作る。作れなければ (シェーダーの失敗など) 知らせて ZSORT に戻す
        GLControlAlpha gNew;
        try
        {
            gNew = selectedMode == TransparencyModes.ZSORT ? glControlMainZsort :
                selectedMode == TransparencyModes.DDP ? glControlMainDDP ??= createMainControl(TransparencyModes.DDP) :
                glControlMainPPLL ??= createMainControl(TransparencyModes.PPLL);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"The {selectedMode} rendering could not be prepared:\r\n{ex.Message}", "Caution!");
            comboBoxTransparency.SelectedIndex = getComboIndexFromTransparencyMode(getTransparencyModeFromControl(glControlMain));
            return;
        }
        var gOld = glControlMain;

        gOld.Visible = false;
        splitContainer1.Panel1.Controls.Remove(gOld);

        gNew.DeleteAllObjects();
        gOld.DeleteAllObjects();
        gOld.SetClip(null); // 261216Cl 追加: 隠す窓の断面の面も消す (G03。戻るときは SetGLObjects が作り直す)

        swap(gNew, gOld);

        glControlMain = gNew;
        splitContainer1.Panel1.Controls.Add(gNew);
        flowLayoutPanelLegend.SendToBack();
        gNew.Visible = true;
        //UpdateProjWidthBoxFromProjection(); // (260629Ch) → 260703Cl 削除: swap() が ProjWidth を旧コントロールから複製するため box は既に一致している

        checkBoxDepthCueing_CheckedChanged(sender, e);

        if (atomControl != null)
            SetGLObjects(formMain.crystalControl.Crystal);
    }

    #endregion

    #region ProjectionMode (Perspectiveか、Orhographicか)などの設定
    private void comboBoxProjectionMode_SelectedIndexChanged(object sender, EventArgs e)
    {
        trackBarPerspective.Enabled = comboBoxProjectionMode.SelectedIndex == 1;

        glControlMain.ProjectionMode = comboBoxProjectionMode.SelectedIndex == 0 ?
                GLControlAlpha.ProjectionModes.Orhographic : GLControlAlpha.ProjectionModes.Perspective;
    }

    /// <summary>261105Cl 追加: CTRL+右ダブルクリックで GL 側の投影モードが切り替わったとき、コンボ (と遠近の強さのスライダの有効/無効) を合わせる</summary>
    private void glControlMain_ProjectionModeChanged(object sender, EventArgs e)
    {
        if (!ReferenceEquals(sender, glControlMain))
            return; // 透明モード切替の swap 中など、非アクティブな GL コントロールからの通知は無視
        var index = glControlMain.ProjectionMode == GLControlAlpha.ProjectionModes.Orhographic ? 0 : 1;
        if (comboBoxProjectionMode.SelectedIndex != index)
            comboBoxProjectionMode.SelectedIndex = index; // SelectedIndexChanged が同じモードを set し直すだけ (値が同じなのでイベントは再発しない)
    }

    private void trackBarPerspective_Scroll(object sender, EventArgs e)
    {
        var x = Math.Pow(51.0, 1.0 / 100.0);
        glControlMain.SetPerspectiveDistance(Math.Pow(x, trackBarPerspective.Value) - 1);
    }

    private void numericBoxProjWidth_ValueChanged(object sender, EventArgs e) // 260629Ch 追加
    {
        //if (SkipEvent || updatingProjWidthBox || glControlMain == null) // (260629Ch) → 260703Cl updatingProjWidthBox を SkipEvent に一本化
        if (SkipEvent || glControlMain == null)
            return;

        glControlMain.ProjWidth = Math.Max(numericBoxProjWidth.Value, 0.01); // (260629Ch)
    }

    //260703Cl 変更前: UpdateProjWidthBoxFromProjection() を MouseMove(右ドラッグ)から BeginInvoke で呼んでいた。
    //          GLControlAlpha.ProjWidthChanged イベント購読(状態変化単位)に変更し、ホイールズームでも同期されるようにした。
    private void glControlMain_ProjWidthChanged(object sender, EventArgs e) // 260703Cl 追加
    {
        if (!ReferenceEquals(sender, glControlMain))
            return; // 透明モード切替の swap 中など、非アクティブな GL コントロールからの通知は無視

        var skipEvent = SkipEvent;
        SkipEvent = true;
        numericBoxProjWidth.Value = glControlMain.ProjWidth;
        SkipEvent = skipEvent;
    }

    #endregion

    #region Depth cueingの設定
    private void checkBoxDepthCueing_CheckedChanged(object sender, EventArgs e)
    {
        groupBoxDepthCueing.Enabled = checkBoxDepthFadingOut.Checked;
        //なぜか更新されないことがあるので、2回実行する
        glControlMain.DepthCueing = (checkBoxDepthFadingOut.Checked, trackBarAdvancedDepthCueingFar.Value / 10.0, trackBarAdvancedDepthCueingNear.Value / 10.0);
        glControlMain.DepthCueing = (checkBoxDepthFadingOut.Checked, trackBarAdvancedDepthCueingFar.Value / 10.0, trackBarAdvancedDepthCueingNear.Value / 10.0);
    }
    private bool trackBarAdvanced2_ValueChanged(object sender, double value)
    {
        checkBoxDepthCueing_CheckedChanged(sender, EventArgs.Empty);
        return false;
    }


    #endregion

    #region ラベルの色やフォントサイズ関連
    private void numericBoxLabelSize_ValueChanged(object sender, EventArgs e)
    {
        colorControlLabelColor.Enabled = radioButtonLabelUseFixedColor.Checked;
        SetGLObjects();
    }

    private void checkBoxShowLabel_CheckedChanged(object sender, EventArgs e)
    {
        if (SkipEvent) return;
        if (enabledAtoms != null && enabledAtoms.Length != 0)
        {
            foreach (var a in enabledAtoms)
                a.ShowLabel = checkBoxShowLabel.Checked;
            SetGLObjects();
        }
    }

    private void setCheckBoxShowLabelState()
    {
        if (enabledAtoms == null || enabledAtoms.Length == 0)
            return;

        SkipEvent = true;
        if (enabledAtoms.All(e => e.ShowLabel))
            checkBoxShowLabel.CheckState = CheckState.Checked;
        else if (enabledAtoms.All(e => !e.ShowLabel))
            checkBoxShowLabel.CheckState = CheckState.Unchecked;
        else
            checkBoxShowLabel.CheckState = CheckState.Indeterminate;

        toolStripButtonAtomLabels.CheckState = checkBoxShowLabel.CheckState;
        SkipEvent = false;
    }


    #endregion

    #region その他イベント


    // 261231Cl 変更: キーの割り当ては Shortcuts.cs の一覧へ移し、メニューの「コピー」と同じ処理を呼ぶ
    //private void FormStructureViewer_KeyDown(object sender, KeyEventArgs e)
    //{
    //    if (e.Control && e.Shift && e.KeyCode == Keys.C)
    //        //Clipboard.SetDataObject(glControlMain.GenerateBitmap()); // 261105Cl 変更前
    //        Clipboard.SetDataObject(glControlMain.GenerateBitmap(true)); // 261105Cl 変更: 描き直してから読む
    //}
    /// <summary>261231Cl 追加: 主ビューの画像をコピーする (キー操作用)</summary>
    internal bool CopyMainImage()
    {
        saveImageToolStripMenuItem_Click(copyMainToolStripMenuItem, EventArgs.Empty);
        return true;
    }

    private void toolStripButtonResetRotation_Click(object sender, EventArgs e) => formMain.SetRotation(new Matrix3D());

    private void FormStructureViewer_ResizeBegin(object sender, EventArgs e)
    {
        SuspendLayout();
    }

    private void FormStructureViewer_ResizeEnd(object sender, EventArgs e)
    {
        ResumeLayout();

        SkipEvent = true;
        // 260521Cl: numericBoxClientWidth/Height → sizeControl1 へ置換
        //numericBoxClientWidth.Value = glControlMain.ClientSize.Width;
        //numericBoxClientHeight.Value = glControlMain.ClientSize.Height;
        sizeControl1.Value = glControlMain.ClientSize;
        SkipEvent = false;
    }
    //private void splitContainer1_Panel1_ClientSizeChanged(object sender, EventArgs e) // 261230Cl 変更前: 中身が空で、どこからも結ばれていない
    //{
    //
    //}

    // 260521Cl: numericBoxClientWidth_ValueChanged → sizeControl1_ValueChanged へ改名 (numericBoxClientWidth/Height を sizeControl1 に置換したため)
    private void sizeControl1_ValueChanged(object sender, EventArgs e)
    {
        if (SkipEvent) return;
        SkipEvent = true;

        var currentWidth = glControlMain.ClientSize.Width;
        var currentHeight = glControlMain.ClientSize.Height;

        //this.Size = new Size(this.Size.Width + numericBoxClientWidth.ValueInteger - currentWidth, this.Size.Height + numericBoxClientHeight.ValueInteger - currentHeight);
        this.Size = new Size(this.Size.Width + sizeControl1.ImageWidth - currentWidth, this.Size.Height + sizeControl1.ImageHeight - currentHeight);

        //numericBoxClientWidth.Value = glControlMain.ClientSize.Width;
        //numericBoxClientHeight.Value = glControlMain.ClientSize.Height;
        sizeControl1.Value = glControlMain.ClientSize;

        SkipEvent = false;

    }

    #endregion その他イベント

    #region 動画保存
    private void SaveMovieMainImageToolStripMenuItem_Click(object sender, EventArgs e)
    {
        formMain.FormMovie.Execute((sender as ToolStripMenuItem).Name.Contains("MainImage") ? glControlMain : glControlAxes, this);
    }
    #endregion

    #region 投影中心
    /// <summary>現在の投影中心 (分率座標)。</summary>
    public (double X, double Y, double Z) ProjectionCenter => (numericBoxProjectionCenterX.Value, numericBoxProjectionCenterY.Value, numericBoxProjectionCenterZ.Value); // (260628Ch) 追加

    /// <summary>投影中心を分率座標で設定する (各成分は [-0.5, 0.5] に折り畳まれる)。ラジオボタンを Custom に切り替え、CellTranslation の更新と GL オブジェクト再構築を伴う。FormMovie の平行移動動画から毎フレーム呼ばれる。</summary>
    public void SetProjectionCenter(double x, double y, double z) // 260628Ch 追加
    {
        x = WrapProjectionCenterValue(x); // (260628Ch)
        y = WrapProjectionCenterValue(y); // (260628Ch)
        z = WrapProjectionCenterValue(z); // (260628Ch)

        //260703Cl 変更前: radioButton 3個のイベント脱着 + CellTranslation 写像 (0.5-x) と SetGLObjects の複製を行っていた。
        //          radioButtonScreenCenter1_CheckedChanged に SkipEvent ガードを追加し、既存の SkipEvent イディオムに一本化。
        var skipEvent = SkipEvent;
        SkipEvent = true;
        radioButtonProjectionCenterCustom.Checked = true;
        flowLayoutPanelProjectionCenter.Enabled = true;
        numericBoxProjectionCenterX.Value = x;
        numericBoxProjectionCenterY.Value = y;
        numericBoxProjectionCenterZ.Value = z;
        SkipEvent = skipEvent;

        numericBoxProjectionCenterX_ValueChanged(this, EventArgs.Empty); // CellTranslation への写像 + SetGLObjects はこちらが担う
    }

    //260703Cl 変更前: NaN/±Inf の個別分岐 + while ループによる折り畳みを自前実装していた
    //private static double WrapProjectionCenterValue(double value)
    //{
    //    if (double.IsNaN(value)) return 0;
    //    if (double.IsPositiveInfinity(value)) return 0.5;
    //    if (double.IsNegativeInfinity(value)) return -0.5;
    //    while (value > 0.5) value -= 1.0;
    //    while (value < -0.5) value += 1.0;
    //    return value;
    //}
    private static double WrapProjectionCenterValue(double value) =>
        double.IsFinite(value) ? SymmetryElementsTable.CenterMod1(value) : 0; // 260703Cl 既存の [-0.5, 0.5] 折り畳み helper を再利用

    private void radioButtonScreenCenter1_CheckedChanged(object sender, EventArgs e)
    {
        if (SkipEvent) return; // 260703Cl 追加: SetProjectionCenter からの Checked 変更で発火しないように (兄弟ハンドラと同じ流儀)

        flowLayoutPanelProjectionCenter.Enabled = radioButtonProjectionCenterCustom.Checked;

        SkipEvent = true;
        if (radioButtonProjectionCenter1.Checked)
            numericBoxProjectionCenterX.Value = numericBoxProjectionCenterY.Value = numericBoxProjectionCenterZ.Value = 0;
        else if (radioButtonProjectionCenter2.Checked)
            numericBoxProjectionCenterX.Value = numericBoxProjectionCenterY.Value = numericBoxProjectionCenterZ.Value = 0.5;
        SkipEvent = false;

        numericBoxProjectionCenterX_ValueChanged(sender, e);
    }

    private void numericBoxProjectionCenterX_ValueChanged(object sender, EventArgs e)
    {
        if (SkipEvent) return;

        SkipEvent = true;
        //numericBoxCellTranslationA.Value = 0.5 - numericBoxProjectionCenterX.Value; // 261105Cl 変更前 (3 行)
        //numericBoxCellTranslationB.Value = 0.5 - numericBoxProjectionCenterY.Value;
        //numericBoxCellTranslationC.Value = 0.5 - numericBoxProjectionCenterZ.Value;
        // 261105Cl 変更 (監査 H18): 単位胞の Translation の符号を反転したので (正で +a の向き)、連動の式も Pc − 0.5 に。描かれる単位胞 (原点 = 分率座標 Pc − 0.5) は変更前と同じ
        numericBoxCellTranslationA.Value = numericBoxProjectionCenterX.Value - 0.5;
        numericBoxCellTranslationB.Value = numericBoxProjectionCenterY.Value - 0.5;
        numericBoxCellTranslationC.Value = numericBoxProjectionCenterZ.Value - 0.5;
        SkipEvent = false;

        SetGLObjects();
    }
    #endregion

    // 260517Cl 削除: 中身が no-op になっていたため (crystalControl.MillerBravais setter 経由で latticePlaneControl/boundControl は同期される)。
    // 呼び出し元 (FormMain.UpdatePlaneIndices / FormStructureViewer の初期化末尾) も同時に削除済み。

    private void checkBoxShowSymmetryElements_CheckedChanged(object sender, EventArgs e)
    {
        SkipEvent = true;
        try
        {
            toolStripButtonSymmetryElements.Checked = checkBoxShowSymmetryElements.Checked;
            groupBoxAxes.Enabled = groupBoxPlanes.Enabled = groupBoxInversion.Enabled = checkBoxShowSymmetryElements.Checked;

            // 260513Cl: 旧コードは早期 return で SkipEvent=true のまま抜けてしまうバグがあったため try/finally で必ず戻す。
            if (glControlMain != null && Crystal != null)
                SetGLObjects(null); // (260506Ch) 対称要素は bounds/shift と一緒に作るため、表示切替時は全 GLObjects を再生成する
        }
        finally { SkipEvent = false; }
    }
}

