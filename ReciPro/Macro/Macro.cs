#region using
using Crystallography;
using Crystallography.OpenGL; // 260805Cl 追加: StructureViewerClass (GLObject/MeshSnapshot)
using MathNet.Numerics;
using V3 = OpenTK.Mathematics.Vector3d; // 260805Cl 追加 (/simplify): 隣接ファイル (ModelExporter 等) と同じ別名
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks; // 270101Cl 追加: EBSDClass
using System.Windows.Forms;
using static System.FormattableString; // 260723Cl 追加: SpotInfo() の CSV をカルチャ非依存 (小数点=ピリオド) で出力するため
namespace ReciPro;
#endregion

public class Macro : MacroBase
{
    #region 基底クラス
    private readonly FormMain main;
    public FileClass File;
    public DirectionClass Dir;
    public DifSimClass DifSim;
    public SpotIDClass SpotID; // 260801Cl 追加
    public StructureViewerClass StructureViewer; // 260805Cl 追加 (P1-4)
    public CrystalListClass CrystalList;
    public CrystalClass Crystal;
    public STEMClass STEM;
    public HRTEMClass HRTEM;
    public PotentialClass Potential;
    public EBSDClass EBSD; // 270101Cl 追加

    public Macro(FormMain _main) : base(_main, "ReciPro")
    {
        main = _main;

        //260718Cl 統合: サブクラスごとに繰り返していた GenerateHelpText+ForEach を addHelp に集約 (### 置換は該当テキストが無ければ no-op なので一律適用しても無害)。
        //型付き field への代入だけ個別に残す。
        void addHelp(Type type, string name) => help.AddRange(HelpAttribute.GenerateHelpText(type, name).Select(s => s.Replace("###", name)));

        File = new FileClass(this);
        addHelp(File.GetType(), nameof(File));

        Dir = new DirectionClass(this);
        addHelp(Dir.GetType(), nameof(Dir));

        DifSim = new DifSimClass(this);
        addHelp(DifSim.GetType(), nameof(DifSim));

        SpotID = new SpotIDClass(this); // 260801Cl 追加
        addHelp(SpotID.GetType(), nameof(SpotID));

        StructureViewer = new StructureViewerClass(this); // 260805Cl 追加 (P1-4)
        addHelp(StructureViewer.GetType(), nameof(StructureViewer));

        Crystal = new CrystalClass(this);
        addHelp(Crystal.GetType(), nameof(Crystal));

        CrystalList = new CrystalListClass(this);
        addHelp(CrystalList.GetType(), nameof(CrystalList));

        STEM = new STEMClass(this);
        addHelp(STEM.GetType(), nameof(STEM));

        HRTEM = new HRTEMClass(this);
        addHelp(HRTEM.GetType(), nameof(HRTEM));

        Potential = new PotentialClass(this);
        addHelp(Potential.GetType(), nameof(Potential));

        EBSD = new EBSDClass(this); // 270101Cl 追加
        addHelp(EBSD.GetType(), nameof(EBSD));

        // 261105Cl 追加 (監査 J15): root クラス自身の Help (ReciPro.Sleep) も一覧・補完に載せる。PDIndexer の Macro と同じく名前なしで呼ぶと "ReciPro.Sleep(int millisec)" になる。
        //  以前は root を GenerateHelpText に渡していなかったので、Sleep は使えるのに一覧にも補完にも出なかった
        addHelp(GetType(), null);
    }

    // (260414Ch) Help text revised throughout this file to match the implementation and improve English.
    [Help("Pauses execution for the specified number of milliseconds.", "int millisec")]
    public static void Sleep(int millisec) => Thread.Sleep(millisec);


    // 261212Ch 追加。マクロ API の拡張時に整数を増やす。
    // [Help("Gets the macro API revision as an integer. Revision 1 includes CrystalList.SelectByName. Revision 2 adds DifSim holder tilts, CBED, TIFF and EMF.")] // 261218Cl 変更前
    // public int ApiVersion => 2;
    // [Help("Gets the macro API revision as an integer. Revision 1 includes CrystalList.SelectByName. Revision 2 adds DifSim holder tilts, CBED, TIFF and EMF. Revision 3 adds Dir.StereonetPosition and Crystal.ElectronTrajectoryStatistics.")] // 261230Cl 変更前
    // public int ApiVersion => 3; // 261218Cl 変更: ステレオ投影の位置と電子の軌跡の統計を足した
    [Help("Gets the macro API revision as an integer. Revision 1 includes CrystalList.SelectByName. Revision 2 adds DifSim holder tilts, CBED, TIFF and EMF. Revision 3 adds Dir.StereonetPosition and Crystal.ElectronTrajectoryStatistics. Revision 4 removes STEM.HolzLayers, STEM.ElasticLimit and the \"momentum\" value of STEM.TdsKernel, allows 0 (automatic) for STEM.AngularResolution, and adds SpotID.SearchIncomplete, DifSim.PrecessionAngle, DifSim.PrecessionSteps, Crystal.GetAtoms, Crystal.UpdateAtom, DifSim.CBEDDiskInfo, DifSim.CBEDDiskWidth, DifSim.GetCBEDDiskValues, the upAxis and upPlaneNormal of Dir.ProjectAlongPlane and Dir.ProjectAlongAxis, EBSD.FitOrientation and EBSD.SimulatePattern.")] // 261231Cl SearchIncomplete 追加、270101Cl EBSD.FitOrientation 追加、270102Cl Crystal.GetAtoms 以降を追加
    public int ApiVersion => 4; // 261230Cl 変更: 4 = STEM の HolzLayers・ElasticLimit・TdsKernel の "momentum" を消し、AngularResolution の 0 (自動) を足した (261225Cl の変更。番号 3 は v.4.957 まで)

    #region マクロサンプル集
    // 260415Cl 改修 英語/日本語を隣接ペア配置、1-2行の短いサンプルを統合、行幅を約1.5倍に拡大 (旧: 並列2配列・15件)
    // 260415Cl 言語判定は ReciPro 全体と統一して FormMain.Language を使用 (旧: 個別の CultureInfo 判定)
    // 261230Cl 変更: 01 の「print() は使えない」を「出力は表示されない」に (使うサンプル 09 がある。旧: "print() is not available here"・「print() は使えません」)、
    //  07-01〜07-03 の「08 のバリエーション」を 07 に (08 はスポット情報)
    public override (string name, string body)[] SampleMacros => FormMain.Language == Languages.Japanese ? _sampleMacrosJa : _sampleMacrosEn;

    // マスター配列: 各要素で英語版 (nameEn, bodyEn) と日本語版 (nameJa, bodyJa) を並べて定義することで、
    // 英語/日本語の内容対応を見失わずに保守できる。_sampleMacrosEn/Ja はこの配列から Array.ConvertAll で生成。
    private static readonly (string nameEn, string bodyEn, string nameJa, string bodyJa)[] _sampleMacros =
    [
        (
            "01. Basic loop and if",
            """
            # Loop 10 times computing the squares. Inside the loop, an if/else classifies 'i' as "even" or "odd"
            # and an if adds a "big" flag once 'sq' exceeds 25. Run with "Step by step" mode and watch
            # 'i', 'sq', 'kind', 'big' change in the debug panel (the macro editor does not show print() output).
            for i in range(10):
                sq = i * i
                if i % 2 == 0:
                    kind = "even"
                else:
                    kind = "odd"
                big = sq > 25
            """,
            "01. 基本的なループと条件分岐",
            """
            # 10 回ループして二乗を計算し、ループ内の if/else で 'i' を "even" / "odd" に分類しつつ、
            # 'sq' が 25 を超えたら 'big' フラグを立てます。「Step by step」モードで実行すると、デバッグ
            # パネルで i・sq・kind・big の値の変化を確認できます (マクロエディタでは print() の出力は表示されません)。
            for i in range(10):
                sq = i * i
                if i % 2 == 0:
                    kind = "even"
                else:
                    kind = "odd"
                big = sq > 25
            """
        ),
        (
            "02. Math functions",
            """
            # The math module is pre-imported, so you can use it directly without an explicit import statement.
            # This sample shows pi, trigonometric (sin/cos), sqrt, exponential (exp), and logarithm (log).
            # Run in Step mode to inspect each variable in the debug panel.
            r = 5.0
            area          = math.pi * r * r            # circle area
            circumference = 2 * math.pi * r            # circle circumference
            s   = math.sin(math.pi / 6)                # sin(30°) = 0.5
            c   = math.cos(math.pi / 3)                # cos(60°) = 0.5
            t   = math.tan(math.pi / 4)                # tan(45°) = 1.0
            rt2 = math.sqrt(2)                         # square root of 2
            e2  = math.exp(2)                          # e^2 ≈ 7.389
            ln  = math.log(math.e)                     # natural log of e = 1.0
            lg  = math.log10(1000)                     # base-10 log of 1000 = 3.0
            """,
            "02. 数学関数の使用",
            """
            # math モジュールはあらかじめ import 済みなので、明示的な import 文なしにそのまま使えます。
            # このサンプルでは pi, 三角関数 (sin/cos/tan), sqrt, 指数関数 (exp), 対数関数 (log) を扱います。
            # Step モードで実行して各変数の値をデバッグパネルで確認しましょう。
            r = 5.0
            area          = math.pi * r * r            # 円の面積
            circumference = 2 * math.pi * r            # 円周の長さ
            s   = math.sin(math.pi / 6)                # sin(30°) = 0.5
            c   = math.cos(math.pi / 3)                # cos(60°) = 0.5
            t   = math.tan(math.pi / 4)                # tan(45°) = 1.0
            rt2 = math.sqrt(2)                         # 2 の平方根
            e2  = math.exp(2)                          # e^2 ≒ 7.389
            ln  = math.log(math.e)                     # e の自然対数 = 1.0
            lg  = math.log10(1000)                     # 1000 の常用対数 = 3.0
            """
        ),
        (
            "03. Rotation and alignment",
            """
            # Rotate the crystal around the a-axis [100] by 30 degrees, then align the [001] zone axis to the
            # screen normal, and finally rotate so that the (110) plane becomes parallel to the screen.
            ReciPro.Dir.RotateAroundAxisInDeg(1, 0, 0, 30)
            ReciPro.Dir.ProjectAlongAxis(0, 0, 1)
            ReciPro.Dir.ProjectAlongPlane(1, 1, 0)
            """,
            "03. 回転と方位の整合",
            """
            # 結晶を a軸 [100] 周りに 30° 回転させ、続いて [001] 晶帯軸を画面法線方向に整合させ、
            # 最後に (110) 面が画面と平行になるよう回転させます。Step モードで各操作を順に確認できます。
            ReciPro.Dir.RotateAroundAxisInDeg(1, 0, 0, 30)
            ReciPro.Dir.ProjectAlongAxis(0, 0, 1)
            ReciPro.Dir.ProjectAlongPlane(1, 1, 0)
            """
        ),
        (
            "04. File I/O and crystal info",
            """
            # Load a crystal list (*.xml) or an individual crystal file (CIF / AMC), read the name,
            # chemical formula, and density of the selected crystal, and export it as CIF.
            # Each file operation opens a dialog. Run in Step mode to inspect the variables.
            ReciPro.File.ReadCrystalList()
            ReciPro.File.ReadCrystal()
            name    = ReciPro.Crystal.Name
            formula = ReciPro.Crystal.ChemicalFormula
            density = ReciPro.Crystal.Density
            ReciPro.File.ExportAsCIF()
            """,
            "04. ファイル入出力と結晶情報",
            """
            # 結晶リスト (*.xml) または個別の結晶ファイル (CIF / AMC) を読み込み、選択中の結晶の
            # 名前・化学式・密度を取得し、CIF 形式でエクスポートします。ファイル操作はダイアログで
            # パスを指定します。Step モードで実行して各変数の値を確認しましょう。
            ReciPro.File.ReadCrystalList()
            ReciPro.File.ReadCrystal()
            name    = ReciPro.Crystal.Name
            formula = ReciPro.Crystal.ChemicalFormula
            density = ReciPro.Crystal.Density
            ReciPro.File.ExportAsCIF()
            """
        ),
        (
            "05. Scan crystal list",
            """
            # Scan the crystal list: collect all names, and find the indices of every crystal whose
            # chemical formula is "Mg2SiO4". Use CrystalList.Count to iterate the whole list safely.
            # Run in Step mode to watch 'names' and 'mg2sio4' grow in the debug panel.
            names = []
            mg2sio4 = []
            for i in range(ReciPro.CrystalList.Count):
                ReciPro.CrystalList.SelectedIndex = i
                names.append(ReciPro.Crystal.Name)
                if ReciPro.Crystal.ChemicalFormula == "Mg2SiO4":
                    mg2sio4.append(i)
            """,
            "05. 結晶リストの走査",
            """
            # 結晶リスト全件を走査し、全結晶名を収集しつつ化学式が "Mg2SiO4" のものの index を集めます。
            # CrystalList.Count を使うと全件を安全にループできます。
            # Step モードで実行すると names と mg2sio4 が増えていく様子をデバッグパネルで確認できます。
            names = []
            mg2sio4 = []
            for i in range(ReciPro.CrystalList.Count):
                ReciPro.CrystalList.SelectedIndex = i
                names.append(ReciPro.Crystal.Name)
                if ReciPro.Crystal.ChemicalFormula == "Mg2SiO4":
                    mg2sio4.append(i)
            """
        ),
        (
            "06. Diffraction pattern setup",
            """
            # Open the Diffraction Simulator and display the [001] electron diffraction pattern of the first
            # crystal in the list at 200 keV. This demonstrates the typical simulation setup sequence.
            ReciPro.CrystalList.SelectedIndex = 0
            ReciPro.DifSim.Open()
            ReciPro.DifSim.Source_Electron()
            ReciPro.DifSim.Energy = 200
            ReciPro.Dir.ProjectAlongAxis(0, 0, 1)
            """,
            "06. 回折パターンシミュレーション設定",
            """
            # 回折シミュレーターを開き、リスト最初の結晶の [001] 入射電子回折パターンを 200 keV で表示します。
            # 一般的な回折シミュレーションのセットアップ手順を示したサンプルです。
            ReciPro.CrystalList.SelectedIndex = 0
            ReciPro.DifSim.Open()
            ReciPro.DifSim.Source_Electron()
            ReciPro.DifSim.Energy = 200
            ReciPro.Dir.ProjectAlongAxis(0, 0, 1)
            """
        ),
        (
            "07. Save diffraction image",
            """
            # Simulate the [001] electron diffraction pattern and save it as a PNG file.
            # When SaveAsPng() is called without a filename, a save dialog opens to choose the output path.
            ReciPro.DifSim.Open()
            ReciPro.DifSim.Source_Electron()
            ReciPro.DifSim.Energy = 200
            ReciPro.Dir.ProjectAlongAxis(0, 0, 1)
            ReciPro.DifSim.SaveAsPng()
            """,
            "07. 回折パターン画像の保存",
            """
            # [001] 入射の電子回折パターンをシミュレートして PNG ファイルとして保存します。
            # SaveAsPng() をファイル名なしで呼ぶと、保存ダイアログが開いて出力先を選択できます。
            ReciPro.DifSim.Open()
            ReciPro.DifSim.Source_Electron()
            ReciPro.DifSim.Energy = 200
            ReciPro.Dir.ProjectAlongAxis(0, 0, 1)
            ReciPro.DifSim.SaveAsPng()
            """
        ),
        (
            "07-01. Tilt series (rotate + save)",
            """
            # Variation of 07: rotate around the c-axis in 10° steps and save a PNG at each orientation.
            dir_path = ReciPro.File.GetDirectoryPath()
            ReciPro.DifSim.Open()
            ReciPro.DifSim.Source_Electron()
            ReciPro.DifSim.Energy = 200
            if dir_path:
                for i in range(36):
                    ReciPro.Dir.RotateAroundAxisInDeg(0, 0, 1, 10)
                    fname = dir_path + "tilt_" + str(i * 10).zfill(3) + ".png"
                    ReciPro.DifSim.SaveAsPng(fname)
            """,
            "07-01. 傾斜シリーズ (回転 + 保存)",
            """
            # 07 のバリエーション: c軸周りに 10° ずつ回転しながら各方位の PNG を連続保存します。
            dir_path = ReciPro.File.GetDirectoryPath()
            ReciPro.DifSim.Open()
            ReciPro.DifSim.Source_Electron()
            ReciPro.DifSim.Energy = 200
            if dir_path:
                for i in range(36):
                    ReciPro.Dir.RotateAroundAxisInDeg(0, 0, 1, 10)
                    fname = dir_path + "tilt_" + str(i * 10).zfill(3) + ".png"
                    ReciPro.DifSim.SaveAsPng(fname)
            """
        ),
        (
            "07-02. Multi-step rotation loop",
            """
            # Variation of 07: iterate b-axis rotations in Step mode to observe each orientation change.
            ReciPro.Dir.ProjectAlongAxis(0, 0, 1)
            for step in range(18):
                ReciPro.Dir.RotateAroundAxisInDeg(0, 1, 0, 5)
                angle = (step + 1) * 5
            """,
            "07-02. 複数ステップ回転ループ",
            """
            # 07 のバリエーション: b軸周りの回転を Step モードで観察します。
            ReciPro.Dir.ProjectAlongAxis(0, 0, 1)
            for step in range(18):
                ReciPro.Dir.RotateAroundAxisInDeg(0, 1, 0, 5)
                angle = (step + 1) * 5
            """
        ),
        (
            "07-03. Energy series",
            """
            # Variation of 07: save a PNG for each electron energy from 100 to 300 keV in 50 keV steps.
            dir_path = ReciPro.File.GetDirectoryPath()
            ReciPro.DifSim.Open()
            ReciPro.DifSim.Source_Electron()
            ReciPro.Dir.ProjectAlongAxis(0, 0, 1)
            if dir_path:
                for kev in range(100, 301, 50):
                    ReciPro.DifSim.Energy = kev
                    fname = dir_path + "energy_" + str(kev) + "keV.png"
                    ReciPro.DifSim.SaveAsPng(fname)
            """,
            "07-03. 加速電圧シリーズ",
            """
            # 07 のバリエーション: 加速電圧 100〜300 keV を 50 keV 刻みで変えながら PNG を連続保存します。
            dir_path = ReciPro.File.GetDirectoryPath()
            ReciPro.DifSim.Open()
            ReciPro.DifSim.Source_Electron()
            ReciPro.Dir.ProjectAlongAxis(0, 0, 1)
            if dir_path:
                for kev in range(100, 301, 50):
                    ReciPro.DifSim.Energy = kev
                    fname = dir_path + "energy_" + str(kev) + "keV.png"
                    ReciPro.DifSim.SaveAsPng(fname)
            """
        ),
        (
            "08. Spot info (dynamical)",
            """
            # Calculate dynamical diffraction for the [001] zone axis with 200 keV electrons, then save the
            # spot information (CSV: hkl, d-spacing, excitation error, amplitudes, intensities) as a text file.
            ReciPro.DifSim.Open()
            ReciPro.DifSim.Source_Electron()
            ReciPro.DifSim.Energy = 200
            ReciPro.Dir.ProjectAlongAxis(0, 0, 1)
            ReciPro.DifSim.Calc_Dynamical()
            csv = ReciPro.DifSim.SpotInfo()
            ReciPro.File.SaveText(csv)
            """,
            "08. スポット情報 (動力学計算)",
            """
            # [001] 晶帯軸に対して 200 keV の電子で動力学回折計算を行い、スポット情報
            # (hkl, 面間隔, 励起誤差, 振幅, 強度などを含む CSV) をテキストファイルとして保存します。
            ReciPro.DifSim.Open()
            ReciPro.DifSim.Source_Electron()
            ReciPro.DifSim.Energy = 200
            ReciPro.Dir.ProjectAlongAxis(0, 0, 1)
            ReciPro.DifSim.Calc_Dynamical()
            csv = ReciPro.DifSim.SpotInfo()
            ReciPro.File.SaveText(csv)
            """
        ),
        (//260805Cl 追加 (P1-3): 結晶の生成・編集 API のサンプル
            "09. Create a crystal and scan the lattice parameter",
            """
            # Build NaCl from scratch (space group, cell in angstroms, atoms in fractional coordinates),
            # then scan the lattice parameter by +-2 %. BeginEdit() starts from the current crystal,
            # so absolute values are set each iteration from the base cell read before the loop.
            # The macro editor does not show print() output; run ReciPro with the options /m and /o to save it to a file.
            ReciPro.Crystal.BeginCreate('NaCl')
            ReciPro.Crystal.SetSpaceGroup('Fm-3m')
            ReciPro.Crystal.SetCellInAng(5.6402)
            ReciPro.Crystal.AddAtom('Na', 'Na', 0, 0, 0)
            ReciPro.Crystal.AddAtom('Cl', 'Cl', 0.5, 0.5, 0.5)
            ReciPro.Crystal.Commit()
            print('density = %.4f g/cm^3' % ReciPro.Crystal.Density)

            base = ReciPro.Crystal.GetCellInAng()
            for k in range(-2, 3):
                ReciPro.Crystal.BeginEdit()
                ReciPro.Crystal.SetCellInAng(base[0] * (1 + 0.01 * k))
                ReciPro.Crystal.Commit()
                print('a = %.4f  density = %.4f' % (ReciPro.Crystal.GetCellInAng()[0], ReciPro.Crystal.Density))
            """,
            "09. 結晶の作成と格子定数スキャン",
            """
            # NaCl をゼロから作り (空間群、Å 単位のセル定数、分率座標の原子)、格子定数を ±2 % スキャンします。
            # BeginEdit() は「現在の結晶」を起点にするので、ループ前に読んだ基準セルから毎回絶対値を設定します。
            # マクロエディタでは print() の出力は表示されません。ReciPro をオプション /m と /o で実行すると、ファイルに保存できます。
            ReciPro.Crystal.BeginCreate('NaCl')
            ReciPro.Crystal.SetSpaceGroup('Fm-3m')
            ReciPro.Crystal.SetCellInAng(5.6402)
            ReciPro.Crystal.AddAtom('Na', 'Na', 0, 0, 0)
            ReciPro.Crystal.AddAtom('Cl', 'Cl', 0.5, 0.5, 0.5)
            ReciPro.Crystal.Commit()
            print('density = %.4f g/cm^3' % ReciPro.Crystal.Density)

            base = ReciPro.Crystal.GetCellInAng()
            for k in range(-2, 3):
                ReciPro.Crystal.BeginEdit()
                ReciPro.Crystal.SetCellInAng(base[0] * (1 + 0.01 * k))
                ReciPro.Crystal.Commit()
                print('a = %.4f  density = %.4f' % (ReciPro.Crystal.GetCellInAng()[0], ReciPro.Crystal.Density))
            """
        ),
        (//260805Cl 追加 (P1-4): StructureViewer クラスのサンプル
            "10. Batch 3D-print export",
            """
            # Export the displayed structure for 3D printing: the default solid model, and a variant
            # with the coordination polyhedra as edge frames (the atoms inside stay visible).
            # The file extension picks the format: .stl = single color, .3mf = colored by element.
            d = ReciPro.File.GetDirectoryPath()
            if d:
                ReciPro.StructureViewer.Export3DModel(d + 'model_60mm.stl', maxSizeInMM=60)
                ReciPro.StructureViewer.Export3DModel(d + 'model_edges_60mm.stl', maxSizeInMM=60, polyhedraAsEdges=True)
            """,
            "10. 3Dプリント用モデルの一括出力",
            """
            # 表示中の構造を 3D プリント用に出力します: 既定のソリッド模型と、配位多面体を稜線枠に
            # した変種 (中の原子が見えます)。拡張子で形式が決まります (.stl = 単色, .3mf = 元素色分け)。
            d = ReciPro.File.GetDirectoryPath()
            if d:
                ReciPro.StructureViewer.Export3DModel(d + 'model_60mm.stl', maxSizeInMM=60)
                ReciPro.StructureViewer.Export3DModel(d + 'model_edges_60mm.stl', maxSizeInMM=60, polyhedraAsEdges=True)
            """
        ),
    ];

    private static readonly (string name, string body)[] _sampleMacrosEn = Array.ConvertAll(_sampleMacros, m => (name: m.nameEn, body: m.bodyEn));

    private static readonly (string name, string body)[] _sampleMacrosJa = Array.ConvertAll(_sampleMacros, m => (name: m.nameJa, body: m.bodyJa));
    #endregion
    
    #endregion

    #region ファイルクラス
    public class FileClass(Macro _p) : MacroSub(_p.main)
    {
        private FormMain main => _p.main;

        // (260414Ch) Help text revised to describe the actual return value and dialog behavior.
        // 261231Cl 変更: 取り消したときの戻り値を書き足した
        [Help("Returns a directory path ending with '\\'. If 'filename' is omitted, opens a folder selection dialog (an empty string is returned if canceled); otherwise returns the directory that contains 'filename'.", "string filename")]
        public string GetDirectoryPath(string filename = "") => Execute<string>(new Func<string>(() => getDirectoryPath(filename)));
        private static string getDirectoryPath(string filename = "")
        {
            string path;
            if (filename == "")
            {
                var dlg = new FolderBrowserDialog();
                path = dlg.ShowDialog() == DialogResult.OK ? dlg.SelectedPath : "";
            }
            else
                path = System.IO.Path.GetDirectoryName(filename);
            //return path + "\\"; // 261231Cl 変更前
            return string.IsNullOrEmpty(path) ? "" : path + "\\"; // 261231Cl 変更: 取り消したときは空文字 (以前は "\\" = 今のドライブの根を返していた)
        }

        [Help("Opens a file selection dialog and returns the full path of the selected file, or an empty string if canceled.")]
        // public string GetFileName() => Execute(() => getFileName()); // (260322Ch) 旧実装: 1 回しか使わない短い helper を経由していた
        public string GetFileName() => Execute<string>(new Func<string>(() =>
        {
            var dlg = new OpenFileDialog();
            return dlg.ShowDialog() == DialogResult.OK ? dlg.FileName : "";
        })); // (260322Ch) OpenFileDialog の取得処理をその場でインライン化

        [Help("Opens a file selection dialog, allows multiple selection, and returns the full paths of the selected files.")]
        // public string[] GetFileNames() => Execute<string[]>(new Func<string[]>(() => getFileNames())); // (260322Ch) 旧実装
        public string[] GetFileNames() => Execute<string[]>(new Func<string[]>(() =>
        {
            var dlg = new OpenFileDialog() { Multiselect = true };
            return dlg.ShowDialog() == DialogResult.OK ? dlg.FileNames : [];
        })); // (260322Ch) 複数選択の file dialog 取得処理をその場でインライン化

        [Help("Loads a crystal list file in XML format. If 'filename' is omitted, opens a file selection dialog.", "string filename")]
        public void ReadCrystalList(string filename = "") => Execute(() => main.ReadCrystalList(filename, false, false));

        //[Help("Loads a crystal file in CIF or AMC format. If 'filename' is omitted, opens a file selection dialog.", "string filename")]
        //public void ReadCrystal(string filename = "") => Execute(() => main.ReadCrystal(filename)); // 261125Cl 変更前
        // 261125Cl 変更 (作者の決定 11-25 22:1x = 例外で止める): 読めなかったときは前の結晶のまま黙って進んでいたので、一括処理で B の名前の出力に A の結晶が入った。
        //  ファイル名を指定して読めなければ例外でマクロを止める (ダイアログを取り消したときは従来どおり止めない)
        [Help("Loads a crystal file in CIF or AMC format. If 'filename' is omitted, opens a file selection dialog. Raises an error (stops the macro) if the named file cannot be read; the current crystal is then unchanged.", "string filename")]
        public void ReadCrystal(string filename = "")
        {
            if (!Execute(() => main.ReadCrystal(filename)) && filename != "")
                throw new InvalidOperationException($"Could not read a crystal from {filename}. The current crystal is unchanged.");
        }

        [Help("Exports the selected crystal in CIF format. If 'filename' is omitted, opens a save dialog.", "string filename")]
        public void ExportAsCIF(string filename = "") => Execute(() => main.ExportCIF(filename));

        //260805Cl 追加: SaveText の対。IronPython 埋め込み環境は Python 標準ライブラリの encodings を持たず
        //open(path, encoding=...) が使えない (LookupError) ため、テキスト読みはこの API が唯一の経路。
        [Help("Reads a text file as UTF-8 and returns its content as a string. If 'filename' is omitted, opens a file selection dialog. Pair it with Crystal.LoadCifText() or SaveText().", "string filename")]
        public string ReadText(string filename = "")
        {
            if (filename == "")
            {
                filename = GetFileName();
                if (filename == "")
                    return "";
            }
            return Execute(() => System.IO.File.ReadAllText(filename, Encoding.UTF8));
        }

        [Help("Saves text in UTF-8. If 'filename' is omitted, opens a save dialog.", "string textData, string filename")]
        public void SaveText(string textData, string filename = "")
        {
            if(filename == "")
            {
                var dlg = new SaveFileDialog();
                if (dlg.ShowDialog() == DialogResult.OK)
                    filename = dlg.FileName;
                else
                    return;
            }
            Execute(() => System.IO.File.WriteAllText(filename, textData,Encoding.UTF8));
        }
    }
    #endregion

    #region Crystal クラス
    public class CrystalClass(Macro _p) : MacroSub(_p.main)
    {
        private FormMain main => _p.main;

        // (260414Ch) Help text revised for clarity and to match the underlying properties.
        // 260805Cl: [Help] と宣言の間の空行を除去 (整備方針 §3-3)
        [Help("Gets the name of the selected crystal.")]
        public string Name { get => main.Crystal.Name; }

        [Help("Gets the chemical formula of the selected crystal.")]
        public string ChemicalFormula { get => main.Crystal.ChemicalFormulaSum; }

        [Help("Gets the density of the selected crystal in g/cm^3.")]
        public double Density { get => main.Crystal.Density; }

        //260805Cl 追加 (マクロ整備方針 P1-3。設計正本: .project-guidance/ReciPro/ReciPro_マクロCrystal編集API設計.md):
        //結晶の生成・編集 API。draft オブジェクト返却は補完が効かないため「Crystal 名前空間内の暗黙 pending 状態」方式 (codex 相談で確定)。
        //単位は交換レイヤ (CIF/Crystal2) と同じ Å・度・B(Å²) で受け、Commit 境界で内部 nm/rad/nm² へ換算する。
        //Commit は原子的: 全検証 → Crystal 構築 → crystalControl.Crystal 代入 (CIF 読込と同一経路) を一度だけ。失敗時は現結晶を変えず pending を保持する。

        [Help("Gets the cell constants of the current crystal as a six-element array [a, b, c, alpha, beta, gamma] in angstroms and degrees.")]
        public double[] GetCellInAng()
        {
            var c = main.Crystal;
            return [c.A * 10, c.B * 10, c.C * 10, c.Alpha / Math.PI * 180, c.Beta / Math.PI * 180, c.Gamma / Math.PI * 180];
        }

        [Help("Gets the Hermann-Mauguin space-group symbol of the current crystal, with the setting suffix (e.g. ':2', ':H') where the group has multiple settings.")]
        public string SpaceGroupName
        {
            get
            {
                var s = main.Crystal.Symmetry;
                return s.SpaceGroupHMStr + (s.SpaceGroupHMsubStr.Length > 0 ? ":" + s.SpaceGroupHMsubStr : "");
            }
        }

        [Help("Gets the International Tables space-group number (1-230) of the current crystal.")]
        public int SpaceGroupNumber => main.Crystal.Symmetry.SpaceGroupNumber;

        #region 261211Cl 追加: 結晶の幾何 (計算は CrystalGeometry に 1 か所。MCP の crystal_geometry と同じ値)
        [Help("Gets the d-spacing of the plane (h k l) of the current crystal in angstroms.", "int h, int k, int l")]
        public double GetDSpacingInAng(int h, int k, int l) => 10 / CrystalGeometry.G(main.Crystal, (h, k, l)).Length;

        [Help("Gets the angle in degrees between the normals of the planes (h1 k1 l1) and (h2 k2 l2) of the current crystal (0 = parallel, 180 = antiparallel).", "int h1, int k1, int l1, int h2, int k2, int l2")]
        public double GetAngleBetweenPlanes(int h1, int k1, int l1, int h2, int k2, int l2)
            => CrystalGeometry.AngleDeg(CrystalGeometry.G(main.Crystal, (h1, k1, l1)), CrystalGeometry.G(main.Crystal, (h2, k2, l2)));

        [Help("Gets the angle in degrees between the directions [u1 v1 w1] and [u2 v2 w2] of the current crystal.", "int u1, int v1, int w1, int u2, int v2, int w2")]
        public double GetAngleBetweenAxes(int u1, int v1, int w1, int u2, int v2, int w2)
            => CrystalGeometry.AngleDeg(CrystalGeometry.R(main.Crystal, (u1, v1, w1)), CrystalGeometry.R(main.Crystal, (u2, v2, w2)));

        [Help("Gets the angle in degrees between the normal of the plane (h k l) and the direction [u v w] of the current crystal (90 = the direction lies in the plane).", "int h, int k, int l, int u, int v, int w")]
        public double GetAngleBetweenPlaneAndAxis(int h, int k, int l, int u, int v, int w)
            => CrystalGeometry.AngleDeg(CrystalGeometry.G(main.Crystal, (h, k, l)), CrystalGeometry.R(main.Crystal, (u, v, w)));

        [Help("Gets the zone axis [u, v, w] = (h1 k1 l1) x (h2 k2 l2) of two planes, as the smallest integers; [0, 0, 0] if the planes are parallel.", "int h1, int k1, int l1, int h2, int k2, int l2")]
        public int[] GetZoneAxis(int h1, int k1, int l1, int h2, int k2, int l2)
        {
            var (u, v, w) = CrystalGeometry.Cross((h1, k1, l1), (h2, k2, l2));
            return [u, v, w];
        }

        [Help("Gets the plane (h, k, l) = [u1 v1 w1] x [u2 v2 w2] that contains two directions, as the smallest integers; [0, 0, 0] if the directions are parallel.", "int u1, int v1, int w1, int u2, int v2, int w2")]
        public int[] GetPlaneOfAxes(int u1, int v1, int w1, int u2, int v2, int w2)
        {
            var (h, k, l) = CrystalGeometry.Cross((u1, v1, w1), (u2, v2, w2));
            return [h, k, l];
        }

        [Help("Gets the planes equivalent to (h k l) under the Laue class of the current crystal (point group plus inversion) as an array of [h, k, l]; its length is the multiplicity.", "int h, int k, int l")]
        public int[][] GetEquivalentPlanes(int h, int k, int l) => [.. CrystalGeometry.EquivalentPlanes(main.Crystal, (h, k, l)).Select(p => new[] { p.H, p.K, p.L })];

        [Help("Gets the directions equivalent to [u v w] under the Laue class of the current crystal (point group plus inversion) as an array of [u, v, w].", "int u, int v, int w")]
        public int[][] GetEquivalentAxes(int u, int v, int w) => [.. CrystalGeometry.EquivalentAxes(main.Crystal, (u, v, w)).Select(d => new[] { d.U, d.V, d.W })];

        // [Help("Gets the extinction rule of the space group that forbids the reflection (h k l), or an empty string if the reflection is allowed.", "int h, int k, int l")] // 261211Cl 変更前
        [Help("Gets the identifier of the space-group extinction rule that forbids the reflection (h k l) (e.g. 'F' for the lattice, '4sub1//[100]' for a screw axis), or an empty string if no space-group rule forbids it.", "int h, int k, int l")] // 261211Cl 変更 (codex 査読): 識別子の例
        public string GetExtinctionRule(int h, int k, int l) => CrystalGeometry.ExtinctionRule(main.Crystal, (h, k, l)) ?? "";

        // [Help("Gets the kinematical structure factor of (h k l) of the current crystal as [amplitude, phase in degrees], including the displacement parameters. " +
        //     "source = 'electron' (amplitude in angstroms; Kirkland factors for neutral atoms, Peng for ions) or 'xray' (amplitude in electrons, without anomalous dispersion).", "int h, int k, int l, string source")] // 261211Cl 変更前
        [Help("Gets the kinematical structure factor of (h k l) of the current crystal as [amplitude, phase in degrees], including the displacement parameters; the phase is for exp(-2 pi i (hx+ky+lz)) with the crystal's origin. " +
            "source = 'electron' (default; amplitude in angstroms; Kirkland factors for neutral atoms, Peng's fit for ions without the 1/s^2 charge term) or 'xray' (amplitude in electrons, Waasmaier-Kirfel, without anomalous dispersion). " +
            "Systematic absences give exactly [0, 0] (the phase is 0 whenever the amplitude is 0). Beyond sin(theta)/lambda = 6 1/angstrom, the range of the scattering-factor fits, returns [NaN, NaN].", "int h, int k, int l, string source")] // 261211Cl 変更 (codex 査読)
        public double[] GetStructureFactor(int h, int k, int l, string source = "electron")
        {
            var f = CrystalGeometry.StructureFactor(main.Crystal, (h, k, l), source?.ToLowerInvariant() switch
            {
                "electron" => WaveSource.Electron,
                "xray" or "x-ray" => WaveSource.Xray,
                _ => throw new ArgumentException("source must be 'electron' or 'xray'."),
            });
            if (!CrystalGeometry.InScatteringFactorRange(main.Crystal, (h, k, l))) return [double.NaN, double.NaN]; // 261211Cl 追加 (codex 査読): 当てはめの範囲の外
            return [f.Magnitude, f.Magnitude > 1e-10 ? f.Phase * 180 / Math.PI : 0];
        }

        [Help("Indexes a measured spot pattern of the current crystal: from the d-spacings (angstroms) of two spots and the angle (degrees, 0 < angle < 180) between them, with the direct beam as the vertex, " +
            "returns candidate zone axes, best first, as rows [u, v, w, h1, k1, l1, h2, k2, l2, d1, d2, angle, score] with the calculated d-spacings and angle. " +
            "Every candidate has each error within its tolerance; score (root mean square of the errors divided by the tolerances) ranks them. zone axis = g1 x g2 (its sign follows the order of the spots); " +
            "assignments equivalent under the Laue class are listed once. dTolPercent and angleTolDeg are the tolerances (default 2 % and 2 degrees). " +
            "d3 (optional, 0 = not used) is the d-spacing of g1 - g2 (the distance between the two spots), a closure check that filters candidates. " +
            "Spots forbidden by the space group are excluded unless includeForbidden is true (then screw-axis and glide-plane absences are allowed; lattice-centring absences stay excluded). " +
            "Raises an error when the search is too large or two spots cannot single out a zone axis. The same search as the MCP tool index_spot_pattern.",
            "double d1, double d2, double angle, double dTolPercent, double angleTolDeg, int maxResults, double d3, bool includeForbidden")]
        public double[][] FindZoneAxes(double d1, double d2, double angle, double dTolPercent = 2, double angleTolDeg = 2, int maxResults = 10, double d3 = 0, bool includeForbidden = false) // 261211Cl 追加
            => [.. SpotIndexing.Search(main.Crystal, d1, d2, angle, dTolPercent / 100, angleTolDeg, d3 == 0 ? double.NaN : d3, includeForbidden, maxResults) // 入力の検査は Search (有限性・範囲)
                .Select(s => new double[] { s.Zone.U, s.Zone.V, s.Zone.W, s.G1.H, s.G1.K, s.G1.L, s.G2.H, s.G2.K, s.G2.L, s.D1, s.D2, s.AngleDeg, s.Score })];

        [Help("Gets the powder (polycrystal) diffraction peaks of the current crystal, as rows [peak, h, k, l, multiplicity, d, twoTheta, peakIntensity, reflectionIntensity]: " +
            "one row per reflection, in order of decreasing d-spacing (angstroms); peak numbers the peaks from 1, and the reflections with the same d-spacing share the peak number, twoTheta (degrees) and peakIntensity. " +
            "Intensities are relative (strongest peak in the range = 100), kinematical, with the Lorentz-polarization factor for X-rays (unpolarized, no monochromator) and 1/(sin 2theta sin theta) for neutrons and electrons (for electrons, per unit length of the ring), including displacement parameters; " +
            "no absorption, preferred orientation, extinction or peak profile. Reflections forbidden by the space group and peaks below 1e-6 of the strongest are left out; reflections equivalent under the Laue class (Friedel pairs included) are one row. " +
            "radiation = 'xray' (default), 'neutron' or 'electron'. wavelengthInAng = the wavelength in angstroms (0 = Cu Ka1 for X-rays, 200 kV for electrons; required for neutrons; " +
            "for electrons at another voltage, e.g. DifSim.Wavelength * 10 after setting DifSim.Energy). The range: 2theta up to twoThetaMaxDeg (default 120), and d down to dMinInAng (0 = not used; for electrons the default is 0.8). " +
            "anomalousDispersion: X-rays only, include f' and f'' at the photon energy. Intensities are NaN when they cannot be computed (no atoms). Raises an error when the range holds more than 20000 reflections. The same calculation as the MCP tool powder_pattern.",
            "string radiation, double wavelengthInAng, double twoThetaMaxDeg, double dMinInAng, bool anomalousDispersion")]
        public double[][] GetPowderPeaks(string radiation = "xray", double wavelengthInAng = 0, double twoThetaMaxDeg = 120, double dMinInAng = 0, bool anomalousDispersion = true) // 261211Cl 追加
        {
            var crystal = main.Crystal ?? throw new InvalidOperationException("GetPowderPeaks: no crystal is selected.");
            var source = radiation?.ToLowerInvariant() switch
            {
                "xray" or "x-ray" => WaveSource.Xray,
                "neutron" => WaveSource.Neutron,
                "electron" => WaveSource.Electron,
                _ => throw new ArgumentException("radiation must be 'xray', 'neutron' or 'electron'."),
            };
            if (!(wavelengthInAng == 0 || wavelengthInAng >= 0.001) || !double.IsFinite(wavelengthInAng)) throw new ArgumentException("wavelengthInAng must be 0 (default) or at least 0.001.");
            if (!(twoThetaMaxDeg > 0 && twoThetaMaxDeg <= 180)) throw new ArgumentException("twoThetaMaxDeg must be in (0, 180].");
            if (!(dMinInAng >= 0) || !double.IsFinite(dMinInAng)) throw new ArgumentException("dMinInAng must be 0 (not used) or a positive number.");
            var lambdaNm = wavelengthInAng > 0 ? wavelengthInAng / 10 : source switch
            {
                WaveSource.Xray => PowderPattern.CuKa1Nm,
                WaveSource.Electron => UniversalConstants.Convert.EnergyToElectronWaveLength(200),
                _ => throw new ArgumentException("For neutrons, give wavelengthInAng."),
            };
            var dMinNm = dMinInAng > 0 ? dMinInAng / 10 : source == WaveSource.Electron ? 0.08 : 0;
            dMinNm = Math.Max(dMinNm, lambdaNm / (2 * Math.Sin(twoThetaMaxDeg * Math.PI / 360)));
            var res = PowderPattern.Compute(crystal, source, lambdaNm, dMinNm, anomalousDispersion: anomalousDispersion);
            if (res.Truncated) throw new InvalidOperationException($"GetPowderPeaks: more than {PowderPattern.MaxPlanes} reflections in the range; raise dMinInAng above {res.DMinReachedNm * 10:0.####} angstroms.");
            return [.. res.Peaks.SelectMany((p, i) => p.Reflections.Select(x => new double[]
                { i + 1, x.Hkl.H, x.Hkl.K, x.Hkl.L, x.Multiplicity, p.DNm * 10, p.TwoThetaRad * 180 / Math.PI, p.Intensity, x.Intensity }))];
        }
        #endregion

        #region 261218Cl 追加: 電子の軌跡の統計 (計算は ElectronTrajectoryStatistics。MCP の electron_trajectory と同じ)
        [Help("Monte Carlo electron trajectories in a flat, thick sample of the current crystal's composition and density (as in an SEM; the model of the electron trajectory window), " +
            "at the accelerating voltage voltageKv (5 to 30 kV), the sample tilt tiltDeg (0 to 80 degrees between the beam and the surface normal) and the number of electrons (100 to 20000). Lengths in nm. Returns " +
            "[penetration depth p50, p90, p95 (the deepest point of each electron), energy-loss depth p50, p90, p95, energy-loss radius p50, p90, p95 (distance from the beam entry point along the surface), " +
            "backscatter coefficient, its 95% interval low, high, mean energy of the backscattered electrons (keV; NaN if none), Kanaya-Okayama range]. " +
            "The p90 of the energy loss is the depth (or radius) within which 90% of the energy deposited in the sample lies. Random sampling: the values change slightly from run to run. The same calculation as the MCP tool electron_trajectory.",
            "double voltageKv, double tiltDeg, int electrons")]
        public double[] ElectronTrajectoryStatistics(double voltageKv = 20, double tiltDeg = 0, int electrons = 5000)
        {
            var crystal = main.Crystal ?? throw new InvalidOperationException("ElectronTrajectoryStatistics: no crystal is selected.");
            var s = Crystallography.ElectronTrajectoryStatistics.Run(crystal, voltageKv, tiltDeg, electrons, paths: 0); // 入力の検査は Run
            return [s.PenetrationDepthNm.P50, s.PenetrationDepthNm.P90, s.PenetrationDepthNm.P95, s.EnergyLossDepthNm.P50, s.EnergyLossDepthNm.P90, s.EnergyLossDepthNm.P95,
                s.EnergyLossRadiusNm.P50, s.EnergyLossRadiusNm.P90, s.EnergyLossRadiusNm.P95, s.BackscatterCoefficient, s.BackscatterLow95, s.BackscatterHigh95,
                s.BseMeanEnergyKev ?? double.NaN, s.KanayaOkayamaRangeNm];
        }

        // 270102Cl 追加
        [Help("Returns the atoms of the current crystal as an array of objects, in the order of the atom list: Label, Element, X, Y, Z (fractional coordinates), Occ (occupancy), BIso (B in angstrom^2; the equivalent value for an anisotropic atom), " +
            "UAniso ([U11, U22, U33, U12, U13, U23] in angstrom^2; None for an isotropic atom), WyckoffLetter, Multiplicity, SiteSymmetry and EquivalentPositions (all equivalent positions [x, y, z] in the unit cell). The same values as the MCP tool crystal_structure; they are read-only, use UpdateAtom() to change an atom. " +
            "B = 8 * pi^2 * U. For an isotropic atom with BIso of 5e-5 or less (no value given), the calculations of EBSD patterns and of dynamical Kikuchi lines use 0.5 angstrom^2; the others use the value as it is. Changes in a pending draft appear only after Commit().")]
        public AtomSite[] GetAtoms() => [.. (main.Crystal ?? throw new InvalidOperationException("GetAtoms: no crystal is selected.")).Atoms.Select(a => new AtomSite(a))];
        #endregion

        [Help("Gets whether a pending crystal draft (started by BeginCreate(), BeginEdit(), or LoadCifText()) is open.")]
        public bool HasPending => pending != null;

        [Help("Starts a pending draft for a new crystal with the given name (identity orientation, random color, no symmetry until SetSpaceGroup). Throws if another draft is already pending -- Commit() or Cancel() it first.", "string name")]
        public void BeginCreate(string name)
        {
            RequireNoPending("BeginCreate");
            pending = new PendingCrystal { Name = name ?? "" };
        }

        [Help("Starts a pending draft from the currently selected crystal (cell, space group, atoms, orientation, color and bonds are carried over). Note that after a successful Commit(), the next BeginEdit() starts from the UPDATED crystal, so changes accumulate; for absolute scans, read the base values before the loop and set them explicitly each iteration.")]
        public void BeginEdit()
        {
            RequireNoPending("BeginEdit");
            pending = SnapshotOf(main.Crystal ?? throw new InvalidOperationException("BeginEdit: no crystal is selected."));
        }

        [Help("Starts a pending draft from the given CIF text (the content of a .cif file, not a file path). The draft can then be adjusted with the setter functions before Commit(). Throws if the text cannot be interpreted or another draft is already pending.", "string cifText")]
        public void LoadCifText(string cifText)
        {
            RequireNoPending("LoadCifText");
            var c = ConvertCrystalData.ConvertToCrystalFromCifText(cifText) ?? throw new ArgumentException("LoadCifText: the text could not be interpreted as a CIF.");
            pending = SnapshotOf(c);
        }

        [Help("Discards the pending draft (no effect on the current crystal).")]
        public void Cancel() => pending = null;

        [Help("Sets the name of the pending crystal.", "string name")]
        public void SetName(string name) => RequirePending("SetName").Name = name ?? "";

        [Help("Sets the pending cell constants in angstroms and degrees. Each call replaces the whole cell: omitted arguments are derived from the space-group constraints at Commit() -- e.g. SetCellInAng(4.05) is enough for a cubic crystal, and explicit values that contradict the constraints raise an error.", "double a, double b, double c, double alpha, double beta, double gamma")]
        public void SetCellInAng(double a, double b = double.NaN, double c = double.NaN, double alpha = double.NaN, double beta = double.NaN, double gamma = double.NaN)
        {
            var p = RequirePending("SetCellInAng");
            double[] v = [a, b, c, alpha, beta, gamma];
            for (int i = 0; i < 6; i++)
                p.Cell[i] = v[i];//NaN (省略) がそのまま「未指定」の符号になる
        }

        [Help("Sets the pending space group by symbol: Hermann-Mauguin short or full notation, Hall symbol, or an IT number as text. Spaces and '_' are ignored ('F m -3 m', 'P4_2/mnm'). If the group has multiple settings, append one (':1', ':2', ':H', ':R', ':b1', ...) -- an ambiguous symbol raises an error listing the candidates.", "string symbol")]
        public void SetSpaceGroup(string symbol)
        {
            var p = RequirePending("SetSpaceGroup");
            if (string.IsNullOrWhiteSpace(symbol))
                throw new ArgumentException("SetSpaceGroup: symbol is empty.");
            var text = symbol.Trim();

            //":setting" suffix を切り出す ("Fd-3m:2" / "R-3c:H" / "P21/c:b2" など)
            string setting = "";
            var colon = text.LastIndexOf(':');
            if (colon > 0)
            {
                setting = text[(colon + 1)..].Trim();
                text = text[..colon].Trim();
            }

            if (int.TryParse(text, out var it))
            {
                p.Series = ResolveSeriesByNumber(it, setting);
                return;
            }

            var key = CanonSG(text);
            var matches = new List<int>();
            for (int i = 1; i < SymmetryStatic.TotalSpaceGroupNumber; i++)//0 = Unknown はスキップ
                if (SymbolVariants(SymmetryStatic.Symmetries[i]).Any(n => CanonSG(n) == key))
                    matches.Add(i);
            if (setting.Length > 0)
                matches = [.. matches.Where(i => SymmetryStatic.Symmetries[i].SpaceGroupHMsubStr.Equals(setting, StringComparison.OrdinalIgnoreCase))];

            if (matches.Count == 0)
                throw new ArgumentException($"SetSpaceGroup: unknown space-group symbol '{symbol}'.");
            if (matches.Count > 1)
                throw new ArgumentException($"SetSpaceGroup: '{symbol}' matches {matches.Count} settings: {CandidateText(matches)} -- append a setting like ':{SymmetryStatic.Symmetries[matches[0]].SpaceGroupHMsubStr}'.");
            p.Series = matches[0];
        }

        [Help("Sets the pending space group by International Tables number (1-230). If the group has multiple settings (origin choices, unique axes, hexagonal/rhombohedral), pass one via 'setting' ('1', '2', 'H', 'R', 'b1', ...); with the default empty setting, an ambiguous number raises an error listing the candidates.", "int itNumber, string setting")]
        public void SetSpaceGroupByNumber(int itNumber, string setting = "")
        {
            var p = RequirePending("SetSpaceGroupByNumber");
            p.Series = ResolveSeriesByNumber(itNumber, setting ?? "");
        }

        [Help("Adds an atom to the pending draft: 'label' is a free label, 'element' is the element symbol (e.g. 'Mg'), x/y/z are fractional coordinates, 'occ' is the occupancy (0 < occ <= 1), and 'bIso' is the isotropic displacement parameter B in A^2. Equivalent positions, Wyckoff letters and multiplicities are derived automatically at Commit().", "string label, string element, double x, double y, double z, double occ, double bIso")]
        public void AddAtom(string label, string element, double x, double y, double z, double occ = 1.0, double bIso = 0.0)
            => RequirePending("AddAtom").Added.Add(new NewAtom(label ?? "", element ?? "", x, y, z, occ, bIso));

        // 270102Cl 追加
        [Help("Changes one atom of the pending draft. 'index' is the zero-based position in GetAtoms() right after BeginEdit(); atoms added by AddAtom follow. Only the arguments that are given are changed, e.g. UpdateAtom(0, occ=0.3); the units are those of AddAtom. Other atoms on the same site are not changed: update them too, so that the sum of the occupancies stays at most 1. " +
            "Anisotropic displacement parameters are kept unless 'bIso' is given, which makes the atom isotropic; at Commit() they are averaged over the symmetry of the site if they do not fit it (e.g. after the atom was moved to a special position). An atom with occupancy 0 is not allowed (0 < occ <= 1): use a small value such as 1e-6. " +
            "Multiplicity, Wyckoff letter and site symmetry are derived again at Commit(). For a draft made by LoadCifText(), Commit() it first and then use GetAtoms() and BeginEdit().", "int index, double x, double y, double z, double occ, double bIso")]
        public void UpdateAtom(int index, double? x = null, double? y = null, double? z = null, double? occ = null, double? bIso = null)
        {
            var p = RequirePending("UpdateAtom");
            var count = p.Carried.Count + p.Added.Count;
            if ((uint)index >= count) throw new ArgumentOutOfRangeException(nameof(index), $"UpdateAtom: index must be from 0 to {count - 1} (got {index}).");
            if ((x ?? y ?? z ?? occ ?? bIso) == null) throw new ArgumentException("UpdateAtom: give at least one of x, y, z, occ and bIso.");
            if (!double.IsFinite(x ?? 0) || !double.IsFinite(y ?? 0) || !double.IsFinite(z ?? 0)) throw new ArgumentException("UpdateAtom: x, y and z must be finite.");
            if (!((occ ?? 1) > 0 && (occ ?? 1) <= 1)) throw new ArgumentException(Invariant($"UpdateAtom: occupancy must be 0 < occ <= 1 (got {occ})."));
            if (!((bIso ?? 0) >= 0 && double.IsFinite(bIso ?? 0))) throw new ArgumentException(Invariant($"UpdateAtom: bIso must be >= 0 A^2 (got {bIso})."));

            if (index >= p.Carried.Count)
            {
                var n = p.Added[index - p.Carried.Count];
                p.Added[index - p.Carried.Count] = n with { X = x ?? n.X, Y = y ?? n.Y, Zf = z ?? n.Zf, Occ = occ ?? n.Occ, BisoAng2 = bIso ?? n.BisoAng2 };
                return;
            }
            var a = p.Carried[index]; // BeginEdit で複製したもの。変えた値の標準不確かさは 0 (不明) に戻す
            if (x is { } x1) (a.X, a.X_err) = (x1, 0);
            if (y is { } y1) (a.Y, a.Y_err) = (y1, 0);
            if (z is { } z1) (a.Z, a.Z_err) = (z1, 0);
            if (occ is { } occ1) (a.Occ, a.Occ_err) = (occ1, 0);
            // B 型・等方のものに置き換える (U 型のまま Iso に書くと 8π² 倍になる)。係数の格子は Commit の Crystal のコンストラクタが入れる
            if (bIso is { } b) (a.Dsf, a.AdpSymmetrized) = (new DiffuseScatteringFactor { UseIso = true, Iso = b / 100 }, false);
        }

        [Help("Removes all atoms from the pending draft (e.g. to replace them after BeginEdit()). Bonds are regenerated from the new atoms at Commit().")]
        public void ClearAtoms()
        {
            var p = RequirePending("ClearAtoms");
            p.Carried.Clear();
            p.Added.Clear();
        }

        [Help("Validates the pending draft, builds the crystal, and applies it as the current crystal in one step (the GUI and all open simulators update, as when a CIF file is loaded). All validation errors are reported together; on failure the current crystal is unchanged and the draft is kept, so it can be fixed and committed again.")]
        public void Commit()
        {
            var p = RequirePending("Commit");
            var errors = new List<string>();
            var sym = SymmetryStatic.Symmetries[p.Series];

            var cell = ResolveCell(p, sym, errors);

            //原子の検証 (エラーは全件集めてからまとめて投げる)
            foreach (var na in p.Added)
            {
                if (AtomStatic.AtomicNumber(na.Element, caseSensitive: false) <= 0)
                    errors.Add($"AddAtom '{na.Label}': unknown element '{na.Element}'.");
                if (!(na.Occ > 0 && na.Occ <= 1))
                    errors.Add($"AddAtom '{na.Label}': occupancy must be 0 < occ <= 1 (got {na.Occ}).");
                if (na.BisoAng2 < 0)
                    errors.Add($"AddAtom '{na.Label}': bIso must be >= 0 A^2 (got {na.BisoAng2}).");
            }
            if (errors.Count > 0)
                throw new ArgumentException("Commit failed:\n" + string.Join("\n", errors));

            //構築 (Å/度 → 内部 nm/rad、B: Å² → nm²)。引き継ぎ原子 (Carried) はそのまま渡す (異方性因子等を保持。Crystal ctor が ResetSymmetry を呼ぶ)
            var cellNmRad = (cell[0] / 10, cell[1] / 10, cell[2] / 10,
                             cell[3] / 180 * Math.PI, cell[4] / 180 * Math.PI, cell[5] / 180 * Math.PI);
            var atoms = new List<Atoms>(p.Carried);
            foreach (var na in p.Added)
            {
                var at = new Atoms(na.Label, AtomStatic.AtomicNumber(na.Element, caseSensitive: false), 0, 0, null, p.Series,
                    new Vector3DBase(na.X, na.Y, na.Zf), na.Occ,
                    new DiffuseScatteringFactor(DiffuseScatteringFactor.Type.B, true, na.BisoAng2 / 100.0, 0, new double[6], new double[6], cellNmRad));
                at.ResetVesta();//CIF 読込と同じ VESTA 既定色・半径
                atoms.Add(at);
            }

            //bonds: 引き継ぎ原子が残っていれば元の bonds を尊重、入れ替え/新規なら VESTA 規則で自動生成 (CIF 読込と同じ)
            var bonds = (p.Carried.Count > 0 && p.BondList is { Length: > 0 }) ? p.BondList
                      : Bonds.GetVestaBonds(atoms.Select(a => a.AtomicNumber));

            var built = new Crystal(cellNmRad, null, p.Series, p.Name, p.Col, p.Rot, [.. atoms], p.Reference, bonds);

            pending = null;//成功時のみ破棄 // 270102Cl 移動 (DoEvents の後から): 公開した結晶と下書きは同じ原子を持つので、先に手放す
            main.crystalControl.Crystal = built;//CIF 読込と同一の適用経路 (SetToInterface + CrystalChanged → 全シミュレータ更新)
            Application.DoEvents();
        }

        #region pending の内部実装 (260805Cl)

        private PendingCrystal pending;

        //260805Cl (/simplify): List<object> + AtomsReplaced フラグ + 元素番号キャッシュ辞書を、型付き 2 リストへ整理。
        //明示指定フラグ bool[6] も廃止 — SetCellInAng のデフォルト引数がそのまま NaN なので、Cell の NaN 自体を「未指定」の符号にする。
        private sealed class PendingCrystal
        {
            public string Name = "";
            public readonly double[] Cell = [double.NaN, double.NaN, double.NaN, double.NaN, double.NaN, double.NaN];//Å, Å, Å, 度, 度, 度。NaN = 未指定 (SG 制約から導出)
            public int Series = 0;//SymmetryStatic.Symmetries の系列番号。0 = Unknown (対称性なし。CIF に空間群が無いときと同じ既定)
            public readonly List<Atoms> Carried = [];//BeginEdit / LoadCifText で引き継いだ原子 (異方性因子等を保持したまま渡す)
            public readonly List<NewAtom> Added = [];//AddAtom で足した原子
            public Matrix3D Rot = new();
            public Color Col = Color.FromArgb(Random.Shared.Next(255), Random.Shared.Next(255), Random.Shared.Next(255));//CIF 読込と同じランダム色
            public (string Note, string Authors, string Journal, string Title) Reference = ("", "", "", "");
            public Bonds[] BondList = [];
        }

        private sealed record NewAtom(string Label, string Element, double X, double Y, double Zf, double Occ, double BisoAng2);

        private PendingCrystal RequirePending(string caller)
            => pending ?? throw new InvalidOperationException($"{caller}: no pending draft. Call BeginCreate(), BeginEdit(), or LoadCifText() first.");

        private void RequireNoPending(string caller)
        {
            if (pending != null)
                throw new InvalidOperationException($"{caller}: another draft is already pending. Call Commit() or Cancel() first.");
        }

        /// <summary>既存 Crystal を pending へ分解する (BeginEdit / LoadCifText 共用)</summary>
        private static PendingCrystal SnapshotOf(Crystal c)
        {
            var p = new PendingCrystal
            {
                Name = c.Name,
                Series = c.SymmetrySeriesNumber,
                Rot = new Matrix3D(c.RotationMatrix),
                Col = Color.FromArgb(c.Argb),
                Reference = (c.Note, c.PublAuthorName, c.Journal, c.PublSectionTitle),
                BondList = c.Bonds ?? [],
            };
            double[] cell = [c.A * 10, c.B * 10, c.C * 10, c.Alpha / Math.PI * 180, c.Beta / Math.PI * 180, c.Gamma / Math.PI * 180];
            for (int i = 0; i < 6; i++)
                p.Cell[i] = cell[i];
            //p.Carried.AddRange(c.Atoms); // 261231Cl 変更前
            p.Carried.AddRange(c.Atoms.Select(a => (Atoms)a.Clone())); // 261231Cl 変更: 複製して持つ (Commit で空間群や格子を変えると、一覧に残る元の結晶の原子まで書き換わっていた)
            return p;
        }

        /// <summary>空間群記号の照合用正規化 (空白・"_" を除去して小文字化)</summary>
        private static string CanonSG(string s) => s.Replace(" ", "").Replace("_", "").ToLowerInvariant();

        /// <summary>1 系列が名乗る記号のバリエーション (HM 短縮の "=" 別名・"(1)" 原点表示・"Hex"/"Rho" 軸表示・HM full・Hall)</summary>
        private static IEnumerable<string> SymbolVariants(Symmetry s)
        {
            foreach (var raw in s.SpaceGroupHMStr.Split('='))
            {
                var t = raw.Replace("sub", "");//DB は下付き添字を "sub" で表す ("P4sub2/mnm")
                yield return t;
                if (t.Length > 3 && t[^1] == ')' && char.IsDigit(t[^2]) && t[^3] == '(')
                    yield return t[..^3];//"Fd-3m(1)" → "Fd-3m"
                if (t.EndsWith("Hex", StringComparison.Ordinal) || t.EndsWith("Rho", StringComparison.Ordinal))
                    yield return t[..^3];//"R-3cHex" → "R-3c"
            }
            yield return s.SpaceGroupHMfullStr.Replace("sub", "");
            yield return s.SpaceGroupHallStr;
        }

        private static string CandidateText(List<int> series)
            => string.Join(", ", series.Select(i =>
            {
                var s = SymmetryStatic.Symmetries[i];
                return $"'{s.SpaceGroupHMStr}'" + (s.SpaceGroupHMsubStr.Length > 0 ? $" (setting '{s.SpaceGroupHMsubStr}')" : "");
            }));

        private static int ResolveSeriesByNumber(int itNumber, string setting)
        {
            var matches = new List<int>();
            for (int i = 1; i < SymmetryStatic.TotalSpaceGroupNumber; i++)
                if (SymmetryStatic.Symmetries[i].SpaceGroupNumber == itNumber)
                    matches.Add(i);
            if (matches.Count == 0)
                throw new ArgumentException($"SetSpaceGroupByNumber: no space group has IT number {itNumber}.");
            if (setting.Length > 0)
            {
                var filtered = matches.Where(i => SymmetryStatic.Symmetries[i].SpaceGroupHMsubStr.Equals(setting, StringComparison.OrdinalIgnoreCase)).ToList();
                if (filtered.Count == 0)
                    throw new ArgumentException($"SetSpaceGroupByNumber: IT {itNumber} has no setting '{setting}'. Available: {CandidateText(matches)}.");
                matches = filtered;
            }
            if (matches.Count > 1)
                throw new ArgumentException($"SetSpaceGroupByNumber: IT {itNumber} has {matches.Count} settings: {CandidateText(matches)} -- pass the 'setting' argument.");
            return matches[0];
        }

        /// <summary>セル 6 成分を SG 制約と明示/導出フラグから解決する (Å/度)。エラーは errors へ蓄積。</summary>
        private static double[] ResolveCell(PendingCrystal p, Symmetry sym, List<string> errors)
        {
            string[] names = ["a", "b", "c", "alpha", "beta", "gamma"];
            //eq[i] = 成分 i が等値に従う先頭成分 (-1 = 独立)。fix[i] = 固定角 (度, NaN = 固定なし)
            int[] eq = [-1, -1, -1, -1, -1, -1];
            double[] fix = [double.NaN, double.NaN, double.NaN, double.NaN, double.NaN, double.NaN];
            var system = sym.CrystalSystemStr;
            switch (system)
            {
                case "cubic": eq[1] = 0; eq[2] = 0; fix[3] = fix[4] = fix[5] = 90; break;
                case "tetragonal": eq[1] = 0; fix[3] = fix[4] = fix[5] = 90; break;
                case "orthorhombic": fix[3] = fix[4] = fix[5] = 90; break;
                case "hexagonal": eq[1] = 0; fix[3] = fix[4] = 90; fix[5] = 120; break;
                case "trigonal":
                    if (sym.SpaceGroupHMsubStr.Equals("R", StringComparison.OrdinalIgnoreCase))
                    { eq[1] = 0; eq[2] = 0; eq[4] = 3; eq[5] = 3; }//菱面体設定: b=c=a、β=γ=α (a と α が独立)
                    else
                    { eq[1] = 0; fix[3] = fix[4] = 90; fix[5] = 120; }//六方設定
                    break;
                case "monoclinic":
                    //系列の主軸設定 (unique axis) に従い、自由な角以外を 90° に固定する
                    var axis = sym.MainAxis.Length > 0 ? sym.MainAxis[0] : 'b';
                    fix[3] = fix[4] = fix[5] = 90;
                    fix[axis switch { 'a' => 3, 'c' => 5, _ => 4 }] = double.NaN;
                    break;
                default: break;//triclinic / Unknown: 全成分独立
            }

            var v = new double[6];
            const double tol = 1e-4;
            bool set(int i) => !double.IsNaN(p.Cell[i]);//260805Cl (/simplify): 明示指定フラグは Cell の NaN 自体で表す (旧: 並走する bool[6])
            //第 1 パス: 固定値と独立成分
            for (int i = 0; i < 6; i++)
            {
                if (!double.IsNaN(fix[i]))
                {
                    if (set(i) && Math.Abs(p.Cell[i] - fix[i]) > tol)
                        errors.Add($"{names[i]} must be {fix[i]}° for {system} '{sym.SpaceGroupHMStr}' (got {p.Cell[i]}°).");
                    v[i] = fix[i];
                }
                else if (eq[i] < 0)
                {
                    if (!set(i))
                        errors.Add($"{names[i]} is required for {system} '{sym.SpaceGroupHMStr}'.");
                    else
                        v[i] = p.Cell[i];
                }
            }
            //第 2 パス: 等値成分 (参照先は必ず独立成分)
            for (int i = 0; i < 6; i++)
            {
                if (double.IsNaN(fix[i]) && eq[i] >= 0)
                {
                    var j = eq[i];
                    if (set(i) && set(j) && Math.Abs(p.Cell[i] - p.Cell[j]) > tol * Math.Max(1, Math.Abs(p.Cell[j])))
                        errors.Add($"{names[i]} must equal {names[j]} for {system} '{sym.SpaceGroupHMStr}' ({names[j]} = {p.Cell[j]}, {names[i]} = {p.Cell[i]}).");
                    v[i] = v[j];
                }
            }
            //数値検証
            for (int i = 0; i < 3; i++)
                if (set(i) && v[i] <= 0)
                    errors.Add($"{names[i]} must be > 0 Å (got {v[i]}).");
            for (int i = 3; i < 6; i++)
                if (set(i) && (v[i] <= 0 || v[i] >= 180))
                    errors.Add($"{names[i]} must be within (0°, 180°) (got {v[i]}).");
            if (errors.Count == 0)
            {
                double ca = Math.Cos(v[3] / 180 * Math.PI), cb = Math.Cos(v[4] / 180 * Math.PI), cg = Math.Cos(v[5] / 180 * Math.PI);
                if (1 - ca * ca - cb * cb - cg * cg + 2 * ca * cb * cg <= 0)
                    errors.Add($"the cell angles (alpha = {v[3]}°, beta = {v[4]}°, gamma = {v[5]}°) are geometrically impossible.");
            }
            return v;
        }

        #endregion pending の内部実装
    }
    #endregion

    #region CrystalList クラス
    public class CrystalListClass(Macro _p) : MacroSub(_p.main)
    {
        private FormMain main => _p.main;

        // (260414Ch) Help text revised to use consistent property/method wording.
        //[Help("Gets or sets the index of the selected crystal in the crystal list.")] // 270102Cl 変更前 (2 行)
        //public int SelectedIndex { get => main.SelectedCrystalIndex; set => main.SelectedCrystalIndex = value; }
        [Help("Gets or sets the index of the selected crystal in the crystal list. Setting it always reads the crystal from the list again, so changes that were committed but not put in the list are discarded.")]
        public int SelectedIndex
        {
            get => main.SelectedCrystalIndex;
            set
            {
                // 270102Cl 変更: 同じ番号では選択の変化が起きず、Commit した結晶が残って、変更が黙って積み重なっていた。一覧の結晶を直接読み直す
                // (選択を外して選び直すと、変わっていない結晶でも、EBSD の画面のマスターパターンや、多結晶回折の画面の一覧まで作り直しになる)
                if (main.listBox.SelectedItems.Count == 1 && main.SelectedCrystalIndex == value)
                {
                    if (!ReferenceEquals(main.Crystal, main.listBox.SelectedItem)) main.Crystal = (Crystal)main.listBox.SelectedItem;
                }
                else main.SelectedCrystalIndex = value;
            }
        }

        // 261212Ch 追加。探索中に選択を変えず、複数選択モードでも一致した 1 件だけを選ぶ。
        //[Help("Selects the first exact, case-sensitive crystal name. Returns true on success or false without changing the selection if no name matches.", "string name")] // 270102Cl 変更前
        [Help("Selects the first exact, case-sensitive crystal name (spaces at both ends are ignored). Returns true on success or false without changing the selection if no name matches.", "string name")]
        public bool SelectByName(string name) => Execute(() =>
        {
            if (string.IsNullOrWhiteSpace(name)) return false;
            var list = main.listBox;
            for (int i = 0; i < list.Items.Count; i++)
                //if (list.Items[i] is Crystal item && string.Equals(item.Name, name, StringComparison.Ordinal)) // 270102Cl 変更前
                if (list.Items[i] is Crystal item && item.Name?.Trim() == name.Trim()) // 270102Cl 変更: 画面では見えない末尾の空白 (同梱の "Fe (alpha) ") で見つからず、前の結晶のまま進んでいた
                {
                    //list.ClearSelected(); // 270102Cl 変更前 (2 行)
                    //list.SelectedIndex = i;
                    SelectedIndex = i;
                    return true;
                }
            return false;
        });

        // 260415Cl 追加 結晶リスト全件数 (マクロサンプル 05 等で利用)
        // 注: main.Crystals は選択中の結晶のみを返すので使用不可。listBox.Items.Count を返す main.CrystalCount を使う。
        [Help("Gets the number of crystals currently in the crystal list.")]
        public int Count { get => main.CrystalCount; }

        [Help("Adds the crystal currently shown in 'Crystal Information' to the end of the list.")]
        public void Add() => Execute(() => main.AddCrystal());

        [Help("Replaces the selected item in the list with the crystal currently shown in 'Crystal Information'.")]
        public void Replace() => Execute(() => main.ReplaceCrystal());

        [Help("Deletes the selected crystal from the list.")]
        public void Delete() => Execute(() => main.DeleteCrystal());

        [Help("Deletes all crystals from the list.")]
        public void ClearAll() => Execute(() => main.CrystalListClear());

        [Help("Moves the selected crystal up in the list.")]
        public void MoveUp() => Execute(() => main.MoveUp());

        [Help("Moves the selected crystal down in the list.")]
        public void MoveDown() => Execute(() => main.MoveDown());
    }
    #endregion

    #region Dir (Direction 方位)クラス
    public class DirectionClass(Macro _p) : MacroSub(_p.main)
    {
        private FormMain main => _p.main;

        // (260414Ch) Help text revised and corrected where axis/plane meanings were swapped.
        [Help("Sets the current crystal orientation from Euler angles in radians.", "double phi, double theta, double psi")]
        public void Euler(double phi, double theta, double psi)
        {
            main.SetRotation(phi, theta, psi);
            Application.DoEvents();
        }

        [Help("Sets the current crystal orientation from Euler angles in degrees.", "double phi, double theta, double psi")]
        public void EulerInDegree(double phi, double theta, double psi)
        {
            main.SetRotation(phi / 180.0 * Math.PI, theta / 180.0 * Math.PI, psi / 180.0 * Math.PI);
            Application.DoEvents();
        }

        [Help("Sets the current crystal orientation from Euler angles in degrees.", "double phi, double theta, double psi")]
        public void EulerInDeg(double phi, double theta, double psi)
        {
            main.SetRotation(phi / 180.0 * Math.PI, theta / 180.0 * Math.PI, psi / 180.0 * Math.PI);
            Application.DoEvents();
        }

        [Help("Rotates the current crystal around the specified axis vector (vX, vY, vZ) by the specified angle in radians.", 
            "double vX, double vY, double vZ, double angle")]
        //public void Rotate(double vX, double vY, double vZ, double angle) => main.Rotate((vX, vY, vZ), angle); // 270102Cl 変更前: 画面の「固定」がオンだと、指定した軸でなく固定した軸のまわりに回っていた (下の 2 つも)
        public void Rotate(double vX, double vY, double vZ, double angle) => main.Rotate((vX, vY, vZ), angle, ignoreFixedAxis: true);

        [Help("Rotates the current crystal around the specified axis vector (vX, vY, vZ) by the specified angle in degrees."
            , "double vX, double vY, double vZ, double angle")]
        public void RotateInDeg(double vX, double vY, double vZ, double angle) => Rotate(vX, vY, vZ, angle*Math.PI/180.0);

        [Help("Rotates the current crystal around the crystallographic direction [uvw] by the specified angle in radians.", 
            "int u, int v, int w, double angle")]
        public void RotateAroundAxis(int u, int v, int w, double angle)
        {
            Vector3DBase a = main.Crystal.A_Axis, b = main.Crystal.B_Axis, c = main.Crystal.C_Axis;
            var axis = main.Crystal.RotationMatrix * (u * a + v * b + w * c);
            main.Rotate(axis, angle, ignoreFixedAxis: true); // 270102Cl 変更
        }
        [Help("Rotates the current crystal around the crystallographic direction [uvw] by the specified angle in degrees."
            , "int u, int v, int w, double angle")]
        public void RotateAroundAxisInDeg(int u, int v, int w, double angle)=> RotateAroundAxis(u, v, w, angle * Math.PI / 180.0);

        [Help("Rotates the current crystal around the normal of the crystallographic plane (hkl) by the specified angle in radians.", "int h, int k, int l, double angle")]
        
        public void RotateAroundPlane(int h, int k, int l, double angle)
        {
            var rot = main.Crystal.MatrixInverse;
            var axis = main.Crystal.RotationMatrix * (h * rot.Row1 + k * rot.Row2 + l * rot.Row3);
            main.Rotate(axis, angle, ignoreFixedAxis: true); // 270102Cl 変更
        }

        [Help("Rotates the current crystal around the normal of the crystallographic plane (hkl) by the specified angle in degrees.", "int h, int k, int l, double angle")]
        public void RotateAroundPlaneInDeg(int h, int k, int l, double angle)=>RotateAroundPlane(h, k, l, angle * Math.PI / 180.0);

        //[Help("Rotates the current crystal so that the specified plane (hkl) becomes parallel to the screen.", "int h, int k, int l")] // 270102Cl 変更前 (2 行)
        //public void ProjectAlongPlane(int h, int k, int l)
        [Help("Rotates the current crystal so that the specified plane (hkl) becomes parallel to the screen, with its normal toward you. 'upAxis' is the direction [u, v, w] in this plane that points to the top of the screen, e.g. ProjectAlongPlane(1, 1, 0, upAxis=[1, -1, 0]); hu + kv + lw must be 0. " +
            "If it is omitted, the axis shown in the main window is used when it lies in the plane; otherwise the top is chosen automatically. For EBSD, the plane is the sample surface and upAxis points down the slope of the tilted sample.", "int h, int k, int l, IList<int> upAxis")]
        public void ProjectAlongPlane(int h, int k, int l, IList<int> upAxis = null) // 270102Cl 引数 upAxis を追加
        {
            (h, k, l) = Fit((h, k, l));
            if (upAxis != null)
            {
                var up = Fit(Indices(upAxis, "ProjectAlongPlane: upAxis must be three integers [u, v, w]."));
                var rotation = CrystalOrientation.FromSurface(main.Crystal, (h, k, l), up); // 零・晶帯則の検査もここ
                main.SetPlane(h, k, l); // 引数を省いたときと同じく、画面の指数の欄も変える
                main.SetAxis(up.Item1, up.Item2, up.Item3);
                main.SetRotation(rotation);
                Application.DoEvents();
                return;
            }
            main.SetPlane(h, k, l);
            main.ProjectAlongPlane();
            Application.DoEvents();
        }

        //[Help("Rotates the current crystal so that the specified direction [uvw] is normal to the screen.", "int u, int v, int w")] // 270102Cl 変更前 (2 行)
        //public void ProjectAlongAxis(int u, int v, int w)
        [Help("Rotates the current crystal so that the specified direction [uvw] is normal to the screen. 'upPlaneNormal' is the plane [h, k, l] whose normal points to the top of the screen, e.g. ProjectAlongAxis(1, -1, 0, upPlaneNormal=[1, 1, 0]); hu + kv + lw must be 0. " +
            "If it is omitted, the plane shown in the main window is used when it contains the direction; otherwise the top is chosen automatically.", "int u, int v, int w, IList<int> upPlaneNormal")]
        public void ProjectAlongAxis(int u, int v, int w, IList<int> upPlaneNormal = null) // 270102Cl 引数 upPlaneNormal を追加
        {
            (u, v, w) = Fit((u, v, w));
            if (upPlaneNormal != null)
            {
                var (h, k, l) = Fit(Indices(upPlaneNormal, "ProjectAlongAxis: upPlaneNormal must be three integers [h, k, l]."));
                if ((h, k, l) == (0, 0, 0) || (long)h * u + (long)k * v + (long)l * w != 0) // FromZoneAxis は黙って別の面を選ぶ
                    throw new ArgumentException("ProjectAlongAxis: the plane must not be zero and must contain the direction (hu+kv+lw must be 0).");
                var rotation = CrystalOrientation.FromZoneAxis(main.Crystal, (u, v, w), (h, k, l)).Rotation; // 零の検査もここ
                main.SetAxis(u, v, w);
                main.SetPlane(h, k, l);
                main.SetRotation(rotation);
                Application.DoEvents();
                return;
            }
            main.SetAxis(u, v, w);
            main.ProjectAlongAxis();
            Application.DoEvents();
        }

        // 270102Cl 追加: マクロのリストの 3 つの整数
        private static (int, int, int) Indices(IList<int> v, string message)
        {
            try { if (v.Count == 3) return (v[0], v[1], v[2]); }
            catch (InvalidCastException) { } // 整数でない要素
            throw new ArgumentException(message);
        }

        // 270102Cl 追加: 画面の指数の欄は -20〜20 で、はみ出す値は黙って切られ、別の面や軸になっていた。公約数で割っても収まらなければ止める
        private static (int, int, int) Fit((int, int, int) v)
        {
            if (v == (0, 0, 0)) throw new ArgumentException("The indices must not be zero."); // 画面の側は何もせずに戻り、前の方位のまま続いていた
            static bool inside((int A, int B, int C) p) => p.A is >= -20 and <= 20 && p.B is >= -20 and <= 20 && p.C is >= -20 and <= 20;
            if (inside(v)) return v;
            var g = (int)MathNet.Numerics.Euclid.GreatestCommonDivisor(v.Item1, v.Item2, v.Item3);
            v = (v.Item1 / g, v.Item2 / g, v.Item3 / g);
            return inside(v) ? v : throw new ArgumentException("The indices must be from -20 to 20, apart from a common factor.");
        }

        //260805Cl 追加 (マクロ整備方針 P1-2): 現在方位の取得系。正本は回転行列 — Euler は gimbal 位置 (θ=0, π) で
        //非一意のため、Euler→GetEuler の往復は「同じ姿勢」のみ保証し、同じ数値列は保証しない。
        //行列の規約は SpotID.CandidateList() の R11–R33 と同一 (結晶座標系→実験室座標系、列ベクトルに作用、行優先で列挙)。
        [Help("Gets the current crystal orientation as Z-X-Z Euler angles in radians, as a three-element array [phi, theta, psi]. Euler angles are not unique at gimbal positions (theta = 0 or pi), so setting them back reproduces the same attitude, not necessarily the same numbers; use GetRotationMatrix() for exact save/restore.")]
        public double[] GetEuler()
        {
            var (phi, theta, psi) = Crystallography.Euler.FromMatrix(main.Crystal.RotationMatrix);
            return [phi, theta, psi];
        }

        [Help("Gets the current crystal orientation as Z-X-Z Euler angles in degrees, as a three-element array [phi, theta, psi]. See GetEuler() for the uniqueness caveat.")]
        public double[] GetEulerInDeg()
        {
            var (phi, theta, psi) = Crystallography.Euler.FromMatrix(main.Crystal.RotationMatrix);
            return [phi / Math.PI * 180, theta / Math.PI * 180, psi / Math.PI * 180];
        }

        [Help("Gets the current crystal rotation matrix as a nine-element array [R11, R12, R13, R21, R22, R23, R31, R32, R33] (crystal frame to laboratory frame, applied to column vectors) -- the same convention as SpotID.CandidateList(). Pair it with SetRotationMatrix() to save and restore the orientation exactly.")]
        public double[] GetRotationMatrix() => main.Crystal.RotationMatrix.ToArrayRowMajorOrder();//260805Cl (/simplify): 手組みの配列化を既存 API へ

        [Help("Sets the crystal orientation from nine rotation-matrix elements, in the same convention and order as GetRotationMatrix(). The elements must form a proper rotation (orthonormal, determinant +1) within a tolerance of 0.01, and are re-orthonormalized before being applied (so slightly rounded values, e.g. copied from a CSV, are accepted).", "double r11, double r12, double r13, double r21, double r22, double r23, double r31, double r32, double r33")]
        public void SetRotationMatrix(double r11, double r12, double r13, double r21, double r22, double r23, double r31, double r32, double r33)
        {
            //検証: 各行の長さ・行間の直交性・右手系 (det=+1) を許容誤差 0.01 で確認 (CSV からの丸め値も通る緩さ。鏡映 det=-1 は拒否)
            double n1 = Math.Sqrt(r11 * r11 + r12 * r12 + r13 * r13);
            double n2 = Math.Sqrt(r21 * r21 + r22 * r22 + r23 * r23);
            double n3 = Math.Sqrt(r31 * r31 + r32 * r32 + r33 * r33);
            double d12 = r11 * r21 + r12 * r22 + r13 * r23;
            double d23 = r21 * r31 + r22 * r32 + r23 * r33;
            double d31 = r31 * r11 + r32 * r12 + r33 * r13;
            double det = r11 * (r22 * r33 - r23 * r32) - r12 * (r21 * r33 - r23 * r31) + r13 * (r21 * r32 - r22 * r31);
            const double tol = 0.01;
            // if (Math.Abs(n1 - 1) > tol || Math.Abs(n2 - 1) > tol || Math.Abs(n3 - 1) > tol ||
            //     Math.Abs(d12) > tol || Math.Abs(d23) > tol || Math.Abs(d31) > tol || Math.Abs(det - 1) > tol) // 270101Cl 変更前 (NaN が素通りし、方位が全部 NaN になった)
            if (!(Math.Abs(n1 - 1) <= tol && Math.Abs(n2 - 1) <= tol && Math.Abs(n3 - 1) <= tol &&
                Math.Abs(d12) <= tol && Math.Abs(d23) <= tol && Math.Abs(d31) <= tol && Math.Abs(det - 1) <= tol)) // 270101Cl 変更
                throw new ArgumentException("SetRotationMatrix: the nine elements do not form a proper rotation matrix (orthonormal, determinant +1).");

            //Gram-Schmidt で再直交化してから適用する (入力の丸め誤差を回転状態に持ち込まない。第 3 行は外積で右手系を保証)
            r11 /= n1; r12 /= n1; r13 /= n1;
            var p = r21 * r11 + r22 * r12 + r23 * r13;
            r21 -= p * r11; r22 -= p * r12; r23 -= p * r13;
            var n2b = Math.Sqrt(r21 * r21 + r22 * r22 + r23 * r23);
            r21 /= n2b; r22 /= n2b; r23 /= n2b;
            r31 = r12 * r23 - r13 * r22; r32 = r13 * r21 - r11 * r23; r33 = r11 * r22 - r12 * r21;

            //⚠ Matrix3D の 9 引数コンストラクタは列優先 (e11, e21, e31, …) なので、行の取り違えを避けるためフィールド初期化子で構築する
            main.SetRotation(new Matrix3D { E11 = r11, E12 = r12, E13 = r13, E21 = r21, E22 = r22, E23 = r23, E31 = r31, E32 = r32, E33 = r33 });
            Application.DoEvents();
        }

        #region 261211Cl 追加: 二軸傾斜ホルダーの傾斜の案内 (計算は HolderTilt。MCP の holder_tilt・画面の TEM holder 窓と同じ式)
        /// <summary>傾斜の案内の入力の検査と設定。今の方位は主窓の結晶の方位 (傾き tiltX, tiltY のときの方位とみなす)</summary>
        private HolderTilt.Settings holderSettings(double tiltX, double tiltY, double tiltXDirection, bool tiltYPlus, double limitX, double limitY)
        {
            if (!double.IsFinite(tiltX) || !double.IsFinite(tiltY) || Math.Abs(tiltX) > 90 || Math.Abs(tiltY) > 90)
                throw new ArgumentException("The current tilts are finite numbers from -90 to 90 degrees.");
            if (!double.IsFinite(tiltXDirection))
                throw new ArgumentException("tiltXDirection is a finite number (degrees).");
            if (!(limitX is >= 0 and <= 90) || !(limitY is >= 0 and <= 90))
                throw new ArgumentException("The tilt limits are numbers from 0 to 90 degrees.");
            return new HolderTilt.Settings(tiltXDirection, tiltYPlus, limitX, limitY);
        }

        private static double[][] holderRows(IEnumerable<HolderTilt.Solution> sols, int maxResults) =>
            [.. sols.OrderBy(s => !s.Reachable).ThenBy(s => s.AngleFromCurrentDeg).ThenBy(s => Math.Abs(s.ChangeXDeg) + Math.Abs(s.ChangeYDeg)).Take(maxResults)
                .Select(s => new double[] { s.Zone.U, s.Zone.V, s.Zone.W, s.TiltXDeg, s.TiltYDeg, s.AngleFromCurrentDeg, s.Reachable ? 1 : 0 })];

        [Help("Double-tilt holder guide: the Tilt X and Tilt Y (degrees) that bring the zone axis [uvw] (and, if includeEquivalent, its equivalents under the Laue class) along the beam, " +
            "taking the current crystal orientation as the orientation at the current tilts (tiltX, tiltY). Returns rows [u, v, w, Tilt X, Tilt Y, angle from the current beam direction, reachable (1 or 0)], " +
            "reachable ones first and nearest first (angles in degrees). The holder model is that of the TEM holder window: tiltXDirection is the screen direction toward which a positive Tilt X moves the beam over the crystal " +
            "(default -29 degrees; the Tilt X rotation axis is 90 degrees from it), tiltYPlus the polarity of Tilt Y (true: a positive Tilt Y moves the beam toward tiltXDirection + 90), limitX and limitY the tilt limits (default 30 degrees, a guide value). " +
            "[uvw] and [-u -v -w] are different targets; the equivalents include the inversion. The same calculation as the MCP tool holder_tilt.",
            "int u, int v, int w, double tiltX, double tiltY, double tiltXDirection, bool tiltYPlus, double limitX, double limitY, bool includeEquivalent")]
        public double[][] HolderTilts(int u, int v, int w, double tiltX = 0, double tiltY = 0, double tiltXDirection = HolderTilt.DefaultTiltXDirectionDeg, bool tiltYPlus = true,
            double limitX = HolderTilt.DefaultLimitDeg, double limitY = HolderTilt.DefaultLimitDeg, bool includeEquivalent = true)
        {
            var settings = holderSettings(tiltX, tiltY, tiltXDirection, tiltYPlus, limitX, limitY);
            if ((u, v, w) == (0, 0, 0)) throw new ArgumentException("The zone axis [0 0 0] has no direction.");
            if (Math.Abs((long)u) > 999 || Math.Abs((long)v) > 999 || Math.Abs((long)w) > 999) throw new ArgumentException("The indices are from -999 to 999.");
            var c = main.Crystal ?? throw new InvalidOperationException("No crystal is selected.");
            var t = CrystalOrientation.Reduce(u, v, w);
            var zones = includeEquivalent ? CrystalGeometry.EquivalentAxes(c, t) : [t];
            return holderRows(HolderTilt.Solve(c, c.RotationMatrix, tiltX, tiltY, settings, zones), int.MaxValue);
        }

        [Help("Double-tilt holder guide: the zone axes with |u|, |v|, |w| up to maxIndex (1 to 6) that can be reached within the tilt limits, nearest first, " +
            "taking the current crystal orientation as the orientation at the current tilts (tiltX, tiltY). Returns rows [u, v, w, Tilt X, Tilt Y, angle from the current beam direction, 1]. " +
            "See HolderTilts for the holder settings. The same search as the MCP tool holder_tilt without targets.",
            "int maxIndex, double tiltX, double tiltY, double tiltXDirection, bool tiltYPlus, double limitX, double limitY, int maxResults")]
        public double[][] ReachableZoneAxes(int maxIndex = 3, double tiltX = 0, double tiltY = 0, double tiltXDirection = HolderTilt.DefaultTiltXDirectionDeg, bool tiltYPlus = true,
            double limitX = HolderTilt.DefaultLimitDeg, double limitY = HolderTilt.DefaultLimitDeg, int maxResults = 20)
        {
            var settings = holderSettings(tiltX, tiltY, tiltXDirection, tiltYPlus, limitX, limitY);
            if (maxIndex is < 1 or > 6) throw new ArgumentException("maxIndex is from 1 to 6.");
            if (maxResults < 1) throw new ArgumentException("maxResults is 1 or more.");
            var c = main.Crystal ?? throw new InvalidOperationException("No crystal is selected.");
            return holderRows(HolderTilt.Solve(c, c.RotationMatrix, tiltX, tiltY, settings, HolderTilt.LowIndexAxes(maxIndex)).Where(s => s.Reachable), maxResults);
        }
        #endregion

        #region 261218Cl 追加: ステレオ投影の位置 (計算は StereonetProjection。MCP の stereonet と同じ式)
        [Help("Stereographic projection: the position of the pole of the plane (i1 i2 i3) (isPlane = true) or of the direction [i1 i2 i3] (isPlane = false) of the current crystal, " +
            "on a projection centered on the direction [centerU centerV centerW] (default [0 0 1]). Returns [x, y, angle from the center (degrees), azimuth (degrees, counterclockwise from right; NaN at the center), upper (1: on the viewer's side; 0: far side, plotted at the mirror position)]. " +
            "x and y are on the unit circle of the projection (right and up positive); Wulff (equal-angle) by default, Schmidt (equal-area) when schmidt is true. " +
            "Up is the c axis [0 0 1] projected on the picture, or the b axis [0 1 0] when the center is along c; this does not follow the main window's orientation. The same calculation as the MCP tool stereonet.",
            "int i1, int i2, int i3, bool isPlane, int centerU, int centerV, int centerW, bool schmidt")]
        public double[] StereonetPosition(int i1, int i2, int i3, bool isPlane = true, int centerU = 0, int centerV = 0, int centerW = 1, bool schmidt = false)
        {
            if ((i1, i2, i3) == (0, 0, 0)) throw new ArgumentException("The index 0 0 0 has no direction.");
            if ((centerU, centerV, centerW) == (0, 0, 0)) throw new ArgumentException("The center [0 0 0] has no direction.");
            var c = main.Crystal ?? throw new InvalidOperationException("No crystal is selected.");
            var (frame, _) = StereonetProjection.MakeFrame(c, CrystalGeometry.R(c, (centerU, centerV, centerW)), null);
            var p = StereonetProjection.Project(frame, StereonetProjection.Vector(c, isPlane ? StereonetProjection.Kind.Plane : StereonetProjection.Kind.Direction, (i1, i2, i3)), schmidt);
            return [p.X, p.Y, p.AngleFromCenterDeg, p.AzimuthDeg ?? double.NaN, p.Upper ? 1 : 0];
        }
        #endregion
    }
    #endregion

    #region DiffractionSimulatorクラス
    public class DifSimClass(Macro _p) : MacroSub(_p.main)
    {
        private FormDiffractionSimulator difSim => _p.main.FormDiffractionSimulator;
        private Crystal c => _p.main.Crystal;

        // (260414Ch) Help text revised for natural English and corrected units/semantics where needed.
        [Help("Opens the Diffraction Simulator window.")]
        public void Open() => Execute(new Action(() => difSim.Visible = true));
        
        [Help("Closes the Diffraction Simulator window.")] 
        public void Close() => Execute(new Action(() => difSim.Visible = false));


        [Help("Sets the incident wave source to X-ray.")]
        public void Source_Xray() { difSim.Source = WaveSource.Xray; }
        [Help("Sets the incident wave source to electrons.")]
        public void Source_Electron() { difSim.Source = WaveSource.Electron; }
        
        [Help("Sets the incident wave source to neutrons.")]
        public void Source_Neutron() { difSim.Source = WaveSource.Neutron; }

        [Help("Gets or sets the incident beam energy. Units: keV for X-rays and electrons, meV for neutrons.")]
        public double Energy { get => difSim.Energy; set => difSim.Energy = value; }

        [Help("Gets or sets the incident wavelength in nm.")] 
        public double Wavelength { get => difSim.WaveLength; set => difSim.WaveLength = value; }

        [Help("Gets or sets the specimen thickness in nm.")]
        public double Thickness { get => difSim.Thickness; set => difSim.Thickness = value; }

        [Help("Gets or sets the number of diffracted waves used for dynamical calculations.")]
        public int NumberOfDiffractedWaves { get => difSim.NumberOfDiffractedWaves; set => difSim.NumberOfDiffractedWaves = value; }

        [Help("Sets the beam mode to a parallel beam.")]
        public void Beam_Parallel() => difSim.BeamMode = FormDiffractionSimulator.BeamModes.Parallel;

        [Help("Sets the beam mode to X-ray precession.")]
        public void Beam_PrecessionXray() => difSim.BeamMode = FormDiffractionSimulator.BeamModes.PrecessionXray;

        [Help("Sets the beam mode to electron precession.")]
        public void Beam_PrecessionElectron() => difSim.BeamMode = FormDiffractionSimulator.BeamModes.PrecessionElectron;

        // 261231Cl 追加 (2 つ)
        [Help("Gets or sets the precession angle (the half-angle of the cone) in mrad for electron precession.")]
        public double PrecessionAngle { get => difSim.PrecessionAngle; set => difSim.PrecessionAngle = value; }

        [Help("Gets or sets the number of beam directions on the precession cone for electron precession. Set 0 for the automatic number (default), which increases with the precession angle and the thickness.")]
        public int PrecessionSteps { get => difSim.PrecessionSteps; set => difSim.PrecessionSteps = value; }

        [Help("Sets the beam mode to a convergent electron beam.")]
        public void Beam_Convergence() => difSim.BeamMode = FormDiffractionSimulator.BeamModes.Convergence;

        [Help("Uses excitation error only for intensity calculations.")]
        public void Calc_Excitation() => difSim.CalcMode = FormDiffractionSimulator.CalcModes.Excitation;

        [Help("Uses excitation error and structure factors for intensity calculations.")]
        public void Calc_Kinematical() => difSim.CalcMode = FormDiffractionSimulator.CalcModes.Kinematical;

        [Help("Uses dynamical theory for intensity calculations.")]
        public void Calc_Dynamical() => difSim.CalcMode = FormDiffractionSimulator.CalcModes.Dynamical;

        // 261212Ch 追加
        [Help("Sets absolute holder tilts in degrees and returns the applied [X, Y]. Direction and polarity follow Dir.HolderTilts. With linkOnly=True, associate the current orientation with these tilts without rotating.", "double tiltX, double tiltY, double tiltXDirection, bool tiltYPlus, bool linkOnly")]
        public double[] SetHolderTiltsInDeg(double tiltX, double tiltY, double tiltXDirection = HolderTilt.DefaultTiltXDirectionDeg, bool tiltYPlus = true, bool linkOnly = false)
            => Execute(() => difSim.FormDiffractionSimulatorHolder.SetMacroTilts(tiltX, tiltY, tiltXDirection, tiltYPlus, linkOnly));

        // 261212Ch 追加
        [Help("Same as SetHolderTiltsInDeg with all angles (including the returned pair) in radians.", "double tiltX, double tiltY, double tiltXDirection, bool tiltYPlus, bool linkOnly")]
        public double[] SetHolderTilts(double tiltX, double tiltY, double tiltXDirection = HolderTilt.DefaultTiltXDirectionDeg * Math.PI / 180, bool tiltYPlus = true, bool linkOnly = false)
            => Array.ConvertAll(SetHolderTiltsInDeg(tiltX * 180 / Math.PI, tiltY * 180 / Math.PI, tiltXDirection * 180 / Math.PI, tiltYPlus, linkOnly), x => x * Math.PI / 180);

        // 261212Ch 追加
        [Help("Sets the convergence semi-angle and angular step (mrad; the disk is calculated with n = 2 * semi-angle / step pixels across, rounded up), thickness (nm), beam count (64), optional last thickness and step (nm), threads (1), LACBED and guide circles (both false). Call SimulateCBED to run. CBED is calculated for electrons: call Source_Electron() before setting Energy.", "double convergenceMrad, double angularStepMrad, double thicknessNm, int beams, double endNm, double stepNm, int threads, bool lacbed, bool guideCircles")]
        public void SetCBED(double convergenceMrad, double angularStepMrad, double thicknessNm, int beams = 64, double endNm = double.NaN, double stepNm = 1, int threads = 1, bool lacbed = false, bool guideCircles = false)
            => Execute(() => difSim.FormDiffractionSimulatorCBED.ConfigureMacro(convergenceMrad, angularStepMrad, thicknessNm, beams, endNm, stepNm, threads, lacbed, guideCircles));

        // 261212Ch 追加
        [Help("Opens the simulator in convergent electron mode, runs the CBED calculation to completion and returns the number of thicknesses. The first thickness is displayed.")]
        public int SimulateCBED() => Execute(() =>
        {
            difSim.Visible = true; // 初回 Load が平行ビームに戻すのでモードの設定はその後。
            difSim.BeamMode = FormDiffractionSimulator.BeamModes.Convergence;
            difSim.FormDiffractionSimulatorCBED.Visible = true;
            return difSim.FormDiffractionSimulatorCBED.RunMacro();
        });

        // 261212Ch 追加
        [Help("Displays one thickness from the completed CBED series by zero-based index and returns its value in nm.", "int index")]
        public double SelectCBEDThickness(int index) => Execute(() =>
        {
            var cbed = difSim.FormDiffractionSimulatorCBED;
            if (!cbed.Visible || cbed.CurrentTableBeams.Reason != null) throw new InvalidOperationException("Run SimulateCBED first with the current settings.");
            if ((uint)index >= cbed.CompletedThicknesses.Length) throw new ArgumentOutOfRangeException(nameof(index));
            cbed.trackBarOutputThickness.Value = index;
            return cbed.CompletedThicknesses[index];
        });

        // 270102Cl 追加
        [Help("Returns the intensity of every disk of the completed CBED calculation at every thickness as CSV text. Mean and maximum are taken over the calculated directions (the pixels inside the circle of GetCBEDDiskValues()), for an incident wave of intensity 1 in each direction, before overlapping disks are added. " +
            "No. is the number of the disk, ThicknessIndex the index for GetCBEDDiskValues(); d is Infinity for the direct beam. The same quantities as the table of the MCP tool simulate_cbed. LACBED gives the 000 disk only. Call SimulateCBED first and keep its window open.")]
        public string CBEDDiskInfo() => Execute(() =>
        {
            var cbed = difSim.FormDiffractionSimulatorCBED;
            var disks = cbed.DisksForMacro;
            var n = CBEDDiskWidth;
            var sb = new StringBuilder("No.,H,K,L,d(nm),gX(1/nm),gY(1/nm),gZ(1/nm),ThicknessIndex,Thickness(nm),MeanIntensity,MaxIntensity\n");
            for (int t = 0; t < disks.Length; t++)
                for (int i = 0; i < disks[t].Length; i++)
                {
                    var b = disks[t][i];
                    var (_, mean, max) = CbedGrid.Intensity(b, n);
                    sb.Append(Invariant($"{i},{b.H},{b.K},{b.L},{1 / b.G.Length},{b.G.X},{b.G.Y},{b.G.Z},{t},{cbed.CompletedThicknesses[t]},{mean},{max}\n"));
                }
            return sb.ToString();
        });

        // 270102Cl 追加
        [Help("Gets the number of pixels across a disk of the completed CBED calculation (the n of GetCBEDDiskValues()).")]
        public int CBEDDiskWidth => Execute(() => (int)Math.Sqrt(difSim.FormDiffractionSimulatorCBED.DisksForMacro[0][0].RawAmplitudes.Length));

        // 270102Cl 追加
        [Help("Returns the intensity of one disk of the completed CBED calculation, for an incident wave of intensity 1 in each direction and before overlapping disks are added. The disk is a square of n * n pixels (n = CBEDDiskWidth), returned row by row from the top, left to right: values[row * n + column]; pixels farther than n / 2 from the center are NaN. " +
            "The pixel spacing is 2 * sin(convergence semi-angle) / (n - 1) as the sine of the angle, and the center of the disk is at row = column = (n - 1) / 2, so the outermost pixels lie slightly outside the semi-angle (less with a finer step). 'thicknessIndex' is the zero-based index of the thickness. Fails if the reflection was not among the calculated beams. Call SimulateCBED first.", "int h, int k, int l, int thicknessIndex")]
        public double[] GetCBEDDiskValues(int h, int k, int l, int thicknessIndex = 0) => Execute(() =>
        {
            var disks = difSim.FormDiffractionSimulatorCBED.DisksForMacro;
            if ((uint)thicknessIndex >= disks.Length) throw new ArgumentOutOfRangeException(nameof(thicknessIndex), $"GetCBEDDiskValues: thicknessIndex must be from 0 to {disks.Length - 1} (got {thicknessIndex}).");
            var disk = disks[thicknessIndex].FirstOrDefault(b => b.H == h && b.K == k && b.L == l)
                ?? throw new ArgumentException($"GetCBEDDiskValues: ({h} {k} {l}) is not among the {disks[thicknessIndex].Length} calculated disks. See CBEDDiskInfo().");
            return CbedGrid.Intensity(disk, CBEDDiskWidth).Values;
        });

        [Help("Gets or sets the image resolution in mm/pixel.")]
        public double ImageResolutionInMM
        {
            get 
            {
                difSim.ResolutionUnit = LengthUnitEnum.MilliMeter;
                return difSim.Resolution; 
            }
            set
            {
                difSim.ResolutionUnit = LengthUnitEnum.MilliMeter;
                difSim.Resolution = value;
            }
        }

        [Help("Gets or sets the image resolution in nm^-1/pixel.")]
        public double ImageResolutionInNMinv
        {
            get
            {
                difSim.ResolutionUnit = LengthUnitEnum.NanoMeterInverse; 
                return difSim.ResolutionInNMinv;
            }
            set
            {
                difSim.ResolutionUnit = LengthUnitEnum.NanoMeterInverse;
                difSim.ResolutionInNMinv = value;
            }
        }
 
        [Help("Gets or sets the image width in pixels.")]
        public int ImageWidth { get => difSim.ClientWidth; set => difSim.ClientWidth = value; }

        [Help("Gets or sets the image height in pixels.")] 
        public int ImageHeight { get => difSim.ClientHeight; set => difSim.ClientHeight = value; }

        [Help("Sets the image size in pixels.", "int width, int height")] 
        public void ImageSize(int width, int height) { ImageWidth = width; ImageHeight = height; }

        [Help("Gets or sets CameraLength2, the sample-to-detector distance, in mm.")]
        public double CameraLength2 { get => difSim.CameraLength2; set => difSim.CameraLength2 = value; }

        [Help("Gets or sets the detector tilt angle Tau in radians.")]
        public double Tau { get => difSim.Tau; set => difSim.Tau = value; }

        [Help("Gets or sets the detector tilt angle Tau in degrees.")]
        public double TauInDeg { get => difSim.Tau/Math.PI*180; set => difSim.Tau = value*Math.PI / 180; }

        [Help("Gets or sets the detector tilt angle Phi in radians.")]
        public double Phi { get => difSim.Phi ; set => difSim.Phi = value; }

        [Help("Gets or sets the detector tilt angle Phi in degrees.")]
        public double PhiInDeg { get => difSim.Phi / Math.PI * 180; set => difSim.Phi = value * Math.PI / 180; }

        //[Help("Sets the detector-coordinate position of the image center in mm. (0, 0) corresponds to the foot of the perpendicular from the sample to the detector.", "double x, double y")] // 270102Cl 変更前 (符号が逆の説明だった)
        [Help("Sets the position in mm of the foot of the perpendicular from the sample to the detector, measured from the image center. Turns 'Fix' of the center off.", "double x, double y")] // 270102Cl 変更
        //public void Foot(double x, double y) { difSim.Foot = new PointD(x, y); } // 270102Cl 変更前
        public void Foot(double x, double y) { difSim.IsCenterFixed = false; difSim.Foot = new PointD(x, y); difSim.DetectorChanged(); } // 270102Cl 変更: 「中心を固定」を外す (外さないと、次に検出器の条件を変えたときに中心が戻る)。見える範囲の反射も作り直して描く

        [Help("Gets or sets whether the drawing of the dynamical spots on the screen is skipped. The spots are still calculated, and saved images contain them.")] // 270102Cl 変更
        public bool SkipRendering { get => difSim.SkipRendering; set => difSim.SkipRendering = value; }

        // 260813Cl 追加: SpotInfo() の出力範囲 (|Sg| < ExcitationError) がGUI状態にしか無く、マクロから制御できなかった (清華大 Xinyue 氏指摘)
        [Help("Gets or sets the spot radius (excitation-error tolerance) in nm^-1. In kinematical/excitation mode, SpotInfo() exports reflections whose |Sg| is within this value.")]
        public double ExcitationError { get => difSim.ExcitationError; set => difSim.ExcitationError = value; }

        [Help("Saves the current simulation image as a PNG file. If 'filename' is omitted, opens a save dialog.", "string filename")]
        // public void SaveAsPng(string filename = "") => difSim.SaveOrCopy(true, true, true, filename); // 261118Cl 変更前
        public void SaveAsPng(string filename = "") => difSim.SaveOrCopy(true, true, true, filename, failOnDynamicalFailure: true); // 261118Cl 変更 (codex2 第 10 回): 動力学の計算が失敗した結晶があれば保存せずにマクロへ失敗を返す




        // 261212Ch 追加
        [Help("Saves the rendered pattern (including overlays) as TIFF. Omit filename for a dialog. Pixel values are display colors.", "string filename")]
        public void SaveAsTif(string filename = "") => Execute(() => difSim.SaveOrCopy(true, true, true, filename, failOnDynamicalFailure: true, tiff: true));

        // 261212Ch 追加
        //[Help("Saves the rendered pattern as an enhanced metafile. Omit filename for a dialog.", "string filename")] // 261219Cl 変更前
        //[Help("Saves the rendered pattern as an enhanced metafile, or as SVG when 'filename' ends with '.svg'. Omit filename for a dialog.", "string filename")] // 261219Cl 変更: .svg なら SVG // 261219Cl 変更前 (PDF を足す前)
        [Help("Saves the rendered pattern as an enhanced metafile, or as SVG or PDF when 'filename' ends with '.svg' or '.pdf'. Omit filename for a dialog.", "string filename")] // 261219Cl 変更: .svg なら SVG、.pdf なら PDF
        public void SaveAsEmf(string filename = "") => Execute(() => difSim.SaveOrCopy(true, false, true, filename, failOnDynamicalFailure: true));

        // 270102Cl 追加
        [Help("Returns the conditions of the current pattern as text: the crystal, voltage or wavelength, thickness, number of beams, crystal rotation, models and settings that differ from the default, and the geometry of the detector. SaveAsPng and SaveAsTif record the same conditions in the file. In the CBED mode, these are the conditions of the calculated disks.")]
        public string RunInfo() => Execute(() => difSim.GetRunInfo());

        // 260723Cl Help文言更新 (旧: "Returns spot information for the current dynamical calculation as CSV text.")
        //   Kinematical/Excitation モード対応と検出器座標列 (detX, detY) の追加に伴い記述を拡張。
        // 261118Cl Help に追記 (codex2 第 12 回): 動力学では今の条件で描いた平行ビーム (または PED) の斑点の値で、CBED の円盤の反射ではないこと・未計算や失敗は例外になること
        // [Help("Returns spot information for the current calculation as CSV text. Units: d in nm, g and Sg in nm^-1, detX/detY in mm (detector coordinates; origin = foot of the perpendicular from the sample). In dynamical mode, dynamical quantities (Ug/Vg, Sg, φ) are included; in kinematical/excitation mode, |F|^2 and relative intensity are included for reflections whose excitation error is within the spot radius. In dynamical mode the values are those of the parallel-beam (or PED) spots drawn for the current conditions (not the CBED disks); an error is raised if they have not been computed for the current conditions or the calculation failed.")] // 261221Ch 変更前
        [Help("Returns spot information for the current calculation as CSV text. Units: d in nm, g and Sg in nm^-1, detX/detY in mm (detector coordinates; origin = foot of the perpendicular from the sample). In dynamical mode, dynamical quantities (Ug/Vg, Sg, φ) are included; in kinematical/excitation mode, |F|^2 and relative intensity are included for reflections whose excitation error is within the spot radius. In dynamical mode the values are those of the parallel-beam (or PED) spots drawn for the current conditions (not the CBED disks); an error is raised if they have not been computed for the current conditions or the calculation failed. In dynamical SAED, φ is the complex exit-surface amplitude. In PED, φ_re is the square root of the orientation-averaged intensity and φ_im is zero.")] // 261221Ch
        public string SpotInfo() => (Execute(() => spotInfo()));
        private string spotInfo()
        {
            // 260723Cl 追加: Back Laue は ConvertReciprocalToDetector が常に (0,0) を返し無効データになるため明示的に未対応とする (codex 指摘)
            if (difSim.IsBackLaue)
                return "Error: SpotInfo() does not support the Back Laue mode.";

            // 260723Cl 数値は全て InvariantCulture (小数点=ピリオド) で出力する (codex 指摘: 小数点=カンマのロケールで CSV が壊れる)
            var gamma = 1 + UniversalConstants.e0 * Energy * 1000 / UniversalConstants.m0 / UniversalConstants.c2;
            double coeff;
            var sb = new StringBuilder();
            if (difSim.CalcMode == FormDiffractionSimulator.CalcModes.Dynamical)
            {
                // 261118Cl 追加 (codex2 第 10 回): 直前の描画で主の結晶の動力学の計算が失敗していたら、前の結果の Beams を今回のものとして返さない
                // if (difSim.MainCrystalDynamicalFailure is { } failure) // 261118Cl 変更前 (codex2 第 14 回: 別の条件の失敗を今の条件の失敗として報告しえた)
                difSim.RefinePrecession(); // 270101Cl 追加: 結晶を自動で回している間の 36 方位の強度を返さない
                if (difSim.CurrentMainCrystalDynamicalFailure is { } failure)
                    throw new InvalidOperationException($"SpotInfo() has no result for the current conditions: {failure.Trim()}");
                // 261118Cl 追加 (codex2 第 11 回): 斑点を計算したときの主の結晶の反射の写し (共有の Bethe.Beams は像の画面などが書き換える)。まだ描いていなければ従来どおり
                // var spotBeams = difSim.MainCrystalDynamicalBeams ?? c.Bethe.Beams; // 261118Cl 変更前 (codex2 第 12 回: 別の条件・別の画面の計算を採り込みえた)
                var spotBeams = difSim.CurrentMainCrystalDynamicalBeams // 261118Cl 変更: 今の条件で計算した反射だけ
                    ?? throw new InvalidOperationException("SpotInfo() has no dynamical result for the current conditions: show the diffraction spots (dynamical) first.");
                if (difSim.FormDiffractionBeamTable.UnitOfPotential == FormDiffractionSpotInfo.UnitOfPotentialEnum.Vg)
                {
                    //sb.Append("No., R, H, K, L, d, gX, gY, gZ,|g|=1/d, Vg_re, Vg_im, V'g_re, V'g_im, Sg, Pg, Qg, φ_re, φ_im, |φ|^2\n"); // 260723Cl 旧: 検出器座標なし・区切り後空白あり
                    sb.Append("No.,R,H,K,L,d(nm),gX(1/nm),gY(1/nm),gZ(1/nm),|g|=1/d(1/nm),Vg_re,Vg_im,V'g_re,V'g_im,Sg(1/nm),Pg,Qg,φ_re,φ_im,|φ|^2,detX(mm),detY(mm)\n");
                    coeff = 1 / gamma * 6.62606896 * 6.62606896 / 2 / 9.1093897 / 1.60217733;
                }
                else
                {
                    //sb.Append("No., R, H, K, L, d, gX, gY, gZ,|g|=1/d, Ug_re, Ug_im, U'g_re, U'g_im, Sg, Pg, Qg, φ_re, φ_im, |φ|^2\n"); // 260723Cl 旧: 検出器座標なし・区切り後空白あり
                    sb.Append("No.,R,H,K,L,d(nm),gX(1/nm),gY(1/nm),gZ(1/nm),|g|=1/d(1/nm),Ug_re,Ug_im,U'g_re,U'g_im,Sg(1/nm),Pg,Qg,φ_re,φ_im,|φ|^2,detX(mm),detY(mm)\n");
                    coeff = 1 / gamma;
                }

                int n = 0;
                // foreach (var b in c.Bethe.Beams) // 261118Cl 変更前 (codex2 第 11 回)
                foreach (var b in spotBeams)
                {
                    var g = b.Vec.Length;
                    sb.Append(Invariant($"{n++},{b.Rating},{b.H},{b.K},{b.L},{1 / g},"));
                    sb.Append(Invariant($"{b.Vec.X},{b.Vec.Y},{b.Vec.Z},{g},"));
                    sb.Append(Invariant($"{b.Ureal.Real * coeff},{b.Ureal.Imaginary * coeff},{b.Uimag.Real * coeff},{b.Uimag.Imaginary * coeff},"));
                    sb.Append(Invariant($"{b.S},{b.P},{b.Q},"));
                    sb.Append(Invariant($"{b.Psi.Real},{b.Psi.Imaginary},{b.Psi.MagnitudeSquared()}"));
                    var pt = difSim.ConvertReciprocalToDetector(b.Vec); // 260723Cl 追加: 検出器座標 (mm)
                    sb.Append(Invariant($",{pt.X},{pt.Y}"));
                    sb.Append('\n');
                }
                return sb.ToString();
            }
            else // 260723Cl 追加: Kinematical / Excitation モード (旧: 未実装で空文字を返していた)
            {
                //描画ループ (FormDiffractionSimulator.Draw) と同じ規約で、結晶回転後の逆格子ベクトルから励起誤差 Sg を求め、
                //|Sg| が Spot radius (ExcitationError) 以内の反射のみ出力する (描画される集合とは点広がり表示等で厳密には一致しない)。
                difSim.SetVector(); // 270102Cl 追加: 画面を閉じている間に線源・波長を変えていても、今の条件の反射で
                difSim.Draw(); // 270102Cl 追加: 描いた反射の印 (Flag2) を付け直す (反射の表が読む)
                sb.Append("No.,H,K,L,d(nm),gX(1/nm),gY(1/nm),gZ(1/nm),|g|=1/d(1/nm),Sg(1/nm),|F|^2,RelativeIntensity,detX(mm),detY(mm)\n");
                int n = 0;
                double ewald = difSim.EwaldRadius;
                var precessionX = difSim.BeamMode == FormDiffractionSimulator.BeamModes.PrecessionXray;
                foreach (var g in c.VectorOfG.Where(g => g.Flag1))
                {
                    var vec = c.RotationMatrix * g;
                    var dev = precessionX ? -vec.Z : ewald - Math.Sqrt(vec.X * vec.X + vec.Y * vec.Y + (-vec.Z + ewald) * (-vec.Z + ewald));
                    if (Math.Abs(dev) < difSim.ExcitationError)
                    {
                        var pt = difSim.ConvertReciprocalToDetector(vec);
                        sb.Append(Invariant($"{n++},{g.Index.h},{g.Index.k},{g.Index.l},{g.d},"));
                        sb.Append(Invariant($"{vec.X},{vec.Y},{vec.Z},{1 / g.d},{dev},"));
                        sb.Append(Invariant($"{g.RawIntensity},{g.RelativeIntensity},{pt.X},{pt.Y}\n"));
                    }
                }
                return sb.ToString();
            }
            //return ""; // 260723Cl 旧: else 分岐が未実装だったときの到達コード
        }

    }



    #endregion

    #region SpotIDクラス
    // 260801Cl 追加: Spot ID (v2) をマクロ/コマンドラインから駆動するためのクラス。
    // 画像またはスポット一覧を読み込み → スポット検出 → 方位同定 → 候補リストの取得、までを無人で実行できる。
    // FindSpots()/Identify() は完了を待って戻る (フォーム側で同期実行するように実装してある)。
    public class SpotIDClass(Macro _p) : MacroSub(_p.main)
    {
        private FormSpotIDV2 spotID => _p.main.FormSpotIDv2;

        [Help("Opens the Spot ID window.")]
        public void Open() => Execute(new Action(() => { spotID.Visible = true; _p.main.toolStripButtonSpotIDv2.Checked = true; }));

        [Help("Closes the Spot ID window.")]
        public void Close() => Execute(new Action(() => { spotID.Visible = false; _p.main.toolStripButtonSpotIDv2.Checked = false; }));

        [Help("Loads a file into the Spot ID window, as File > Load does: a '.csv' file is read as a spot list (an image must have been loaded first), and any other extension is read as a diffraction pattern image (dm3, dm4, mrc, ipa, tif, and other supported formats). If 'filename' is omitted, opens a file selection dialog.", "string filename")]
        public void LoadFile(string filename = "") => Execute(() => spotID.LoadFile(filename));

        [Help("Detects diffraction spots in the loaded image and fits them, as the 'Find spots' button does. Returns after the detection has finished.")]
        public void FindSpots() => Execute(() => spotID.FindSpots());

        [Help("Searches for orientations that explain the detected spots, as the 'Identify spots' button does, and returns the number of candidates found. The crystals to be tested are those selected in the crystal list of the main window (see CrystalList.SelectedIndex). Returns after the search has finished.")]
        public int Identify() => Execute(() => spotID.Identify());

        [Help("Returns the candidate orientation list as CSV text: crystal name, the Z-X-Z Euler angles (deg), the nine rotation-matrix elements R11-R33 (crystal frame to laboratory frame, applied to column vectors), the mean-squared residual (nm^-2), and the assignment of observed spots to hkl indices. The candidates are ordered by the total number of assigned spots (descending), then by the mean-squared residual (ascending). Numbers are written in invariant culture (decimal point = period).")]
        public string CandidateList() => Execute(() => spotID.GetCandidateListText(','));

        [Help("Returns the list of observed spots as CSV text, with the same columns as File > Save in the Spot ID window. Combine it with File.SaveText() to write the list to a file; the saved file can be read back with LoadFile().")]
        public string SpotList() => Execute(() => spotID.GetSpotListText(','));

        [Help("Gets the number of detected spots.")]
        public int NumberOfDetectedSpots => spotID.NumberOfDetectedSpots;

        [Help("Gets the number of candidates found by the last Identify() call.")]
        public int NumberOfCandidates => spotID.NumberOfCandidates;

        [Help("Gets whether the last Identify() call examined only part of the orientations that fit (large unit cells, or a wide acceptable error), so that other orientations may fit equally well.")] // 261231Cl 追加
        public bool SearchIncomplete => spotID.SearchIncomplete;

        [Help("Sets the incident wave source to X-ray.")]
        public void Source_Xray() => spotID.Source = WaveSource.Xray;

        [Help("Sets the incident wave source to electrons.")]
        public void Source_Electron() => spotID.Source = WaveSource.Electron;

        [Help("Sets the incident wave source to neutrons.")]
        public void Source_Neutron() => spotID.Source = WaveSource.Neutron;

        [Help("Gets or sets the incident beam energy. Units: keV for X-rays and electrons, meV for neutrons.")]
        public double Energy { get => spotID.Energy; set => spotID.Energy = value; }

        [Help("Gets or sets the camera length in mm.")]
        public double CameraLength { get => spotID.CameraLength; set => spotID.CameraLength = value; }

        //[Help("Gets or sets the pixel size of the image in mm. Reading or writing it also switches the pixel-size unit to mm.")] // 261105Cl 変更前
        // 261105Cl 変更 (監査 I6): 取得では単位を切り替えず、mm に換算した値を返すようにしたので説明を直す
        [Help("Gets or sets the pixel size of the image in mm. Writing it switches the pixel-size unit to mm; reading it returns the value converted to mm without changing the unit.")] // 261105Cl
        public double PixelSizeInMM { get => spotID.PixelSizeInMM; set => spotID.PixelSizeInMM = value; }

        //[Help("Gets or sets the pixel size of the image in nm^-1. Reading or writing it also switches the pixel-size unit to nm^-1.")] // 261105Cl 変更前
        [Help("Gets or sets the pixel size of the image in nm^-1. Writing it switches the pixel-size unit to nm^-1; reading it returns the value converted to nm^-1 without changing the unit.")] // 261105Cl
        public double PixelSizeInNMinv { get => spotID.PixelSizeInNMinv; set => spotID.PixelSizeInNMinv = value; }

        [Help("Gets or sets the maximum number of spots to be detected by FindSpots().")]
        public int MaxNumberOfSpots { get => spotID.MaxNumberOfSpots; set => spotID.MaxNumberOfSpots = value; }

        [Help("Gets or sets the minimum separation, in pixels, allowed between detected spots.")]
        public int NearestNeighbor { get => spotID.NearestNeighbor; set => spotID.NearestNeighbor = value; }

        [Help("Gets or sets the radius, in pixels, of the circular region around each spot used for peak fitting.")]
        public double FittingRange { get => spotID.FittingRange; set => spotID.FittingRange = value; }

        // 260801Cl: フォーム側の既存プロパティ ToleranceLength (比) をそのまま使い、ここで GUI 表示と同じ % に換算する
        // (同じコントロールを指す重複プロパティをフォーム側に増やさないため)。
        [Help("Gets or sets the tolerance, in %, of the relative d-spacing difference allowed when matching observed spots to candidate reflections.")]
        public double AcceptableError { get => spotID.ToleranceLength * 100; set => spotID.ToleranceLength = value / 100; }

        [Help("Gets or sets whether kinematically forbidden reflections, which can appear via multiple diffraction, are ignored.")]
        public bool IgnoreProhibitedReflections { get => spotID.IgnoreProhibitedReflections; set => spotID.IgnoreProhibitedReflections = value; }

        [Help("Gets or sets whether multiple grains are searched for. False means a single grain.")]
        public bool MultiGrain { get => spotID.MultiGrain; set => spotID.MultiGrain = value; }

        [Help("Gets or sets the maximum number of grain orientations searched for when MultiGrain is true.")]
        public int MaxNumberOfGrains { get => spotID.MaxNumberOfGrains; set => spotID.MaxNumberOfGrains = value; }
    }
    #endregion

    #region StructureViewer クラス
    //260805Cl 追加 (マクロ整備方針 P1-4): 結晶構造ビューア (FormStructureViewer) をマクロから駆動する。
    //SaveImage / Export3DModel は GL とモデルが表示時に初期化されるため、未表示なら先に Open() 相当を行う。
    public class StructureViewerClass(Macro _p) : MacroSub(_p.main)
    {
        private FormStructureViewer viewer => _p.main.FormStructureViewer;

        [Help("Opens the Structure Viewer window.")]
        public void Open() => Execute(new Action(() => { viewer.Visible = true; _p.main.toolStripButtonStructureViewer.Checked = true; Application.DoEvents(); }));

        [Help("Closes the Structure Viewer window.")]
        public void Close() => Execute(new Action(() => { viewer.Visible = false; _p.main.toolStripButtonStructureViewer.Checked = false; }));

        [Help("Saves the rendered main view as a PNG file, at the pixel size given by the Size (W x H) box of the window. The window is opened first when necessary. If 'filename' is omitted, opens a save dialog.", "string filename")]
        public void SaveImage(string filename = "")
        {
            Open();
            Execute(() => viewer.SaveMainImage(filename ?? ""));//260805Cl (/simplify): void ラムダは Execute(Action) に一意に束縛される
        }

        //[Help("Exports the displayed structure as a 3D-print model, like File > Export 3D Model (3MF/STL). The extension picks the format: '.stl' (single color) or '.3mf' (parts colored by element). The model is scaled so that its largest dimension becomes maxSizeInMM, or by the fixed scale fixedScaleInMMperNm when that is > 0. The include switches act only on element kinds actually displayed; polyhedraAsEdges outputs coordination polyhedra as edge frames of diameter polyEdgeDiaInMM; includeCellEdges turns the unit-cell frame into cylinders of diameter cellEdgeDiaInMM; bonds that would print thinner than thickenBondsToMM are thickened to that diameter (0 disables). The defaults equal the dialog defaults. Returns an information string with the triangle count and the printed size.", "string filename, double maxSizeInMM, double fixedScaleInMMperNm, bool includeAtoms, bool includeBonds, bool includePolyhedra, bool polyhedraAsEdges, double polyEdgeDiaInMM, bool includeCellEdges, double cellEdgeDiaInMM, double thickenBondsToMM")] // 261106Cl 変更前
        //[Help("Exports the displayed structure as a 3D-print model, like File > Export 3D model (3MF/STL). The extension picks the format: '.stl' (single color) or '.3mf' (parts colored by element). The model is scaled so that its largest dimension becomes maxSizeInMM, or by the fixed scale fixedScaleInMMperNm when that is > 0. The include switches act only on element kinds actually displayed; polyhedraAsEdges outputs coordination polyhedra as edge frames of diameter polyEdgeDiaInMM; includeCellEdges turns the unit-cell frame into cylinders of diameter cellEdgeDiaInMM; bonds that would print thinner than thickenBondsToMM are thickened to that diameter (0 disables). The defaults equal the dialog defaults. Returns an information string with the triangle count and the printed size.", "string filename, double maxSizeInMM, double fixedScaleInMMperNm, bool includeAtoms, bool includeBonds, bool includePolyhedra, bool polyhedraAsEdges, double polyEdgeDiaInMM, bool includeCellEdges, double cellEdgeDiaInMM, double thickenBondsToMM")] // 261106Cl 変更: メニューの表示名 (sentence case) に合わせる // 261219Cl 変更前
        // [Help("Exports the displayed structure as a 3D model, like File > Export 3D model (3MF/STL/GLB). The extension picks the format: '.stl' (single color), '.3mf' (parts colored by element) or '.glb' (glTF binary with the displayed colors and transparency, in the displayed orientation, for PowerPoint, web pages and AR; thickenBondsToMM is ignored, and a thinner cellEdgeDiaInMM such as 0.6 suits screens). The model is scaled so that its largest dimension becomes maxSizeInMM, or by the fixed scale fixedScaleInMMperNm when that is > 0. The include switches act only on element kinds actually displayed; polyhedraAsEdges outputs coordination polyhedra as edge frames of diameter polyEdgeDiaInMM; includeCellEdges turns the unit-cell frame into cylinders of diameter cellEdgeDiaInMM; bonds that would print thinner than thickenBondsToMM are thickened to that diameter (0 disables). The defaults equal the dialog defaults. Returns an information string with the triangle count and the printed size.", "string filename, double maxSizeInMM, double fixedScaleInMMperNm, bool includeAtoms, bool includeBonds, bool includePolyhedra, bool polyhedraAsEdges, double polyEdgeDiaInMM, bool includeCellEdges, double cellEdgeDiaInMM, double thickenBondsToMM")] // 261219Cl 変更: .glb (glTF) を追加 変更前
        // 261220Ch: GLB の画面とマクロの既定径を区別する。
        [Help("Exports the displayed structure as a 3D model, like File > Export 3D model (3MF/STL/GLB). The extension picks the format: '.stl' (single color), '.3mf' (parts colored by element) or '.glb' (glTF binary with the displayed colors and transparency, in the displayed orientation, for PowerPoint, web pages and AR; thickenBondsToMM is ignored, and a thinner cellEdgeDiaInMM such as 0.6 suits screens). The model is scaled so that its largest dimension becomes maxSizeInMM, or by the fixed scale fixedScaleInMMperNm when that is > 0. The include switches act only on element kinds actually displayed; polyhedraAsEdges outputs coordination polyhedra as edge frames of diameter polyEdgeDiaInMM; includeCellEdges turns the unit-cell frame into cylinders of diameter cellEdgeDiaInMM; bonds that would print thinner than thickenBondsToMM are thickened to that diameter (0 disables). For GLB, the macro keeps cellEdgeDiaInMM = 2.4 and polyEdgeDiaInMM = 2.0. The dialog changes both defaults to 0.6 mm for GLB. Returns an information string with the triangle count and the printed size.", "string filename, double maxSizeInMM, double fixedScaleInMMperNm, bool includeAtoms, bool includeBonds, bool includePolyhedra, bool polyhedraAsEdges, double polyEdgeDiaInMM, bool includeCellEdges, double cellEdgeDiaInMM, double thickenBondsToMM")] // 261220Ch
        public string Export3DModel(string filename, double maxSizeInMM = 80, double fixedScaleInMMperNm = 0,
            bool includeAtoms = true, bool includeBonds = true, bool includePolyhedra = true, bool polyhedraAsEdges = false,
            double polyEdgeDiaInMM = 2.0, bool includeCellEdges = true, double cellEdgeDiaInMM = 2.4, double thickenBondsToMM = 1.2)
        {
            Open();
            return Execute(export);

            //260805Cl (/simplify): 本体をローカル関数化 (旧: private メソッドへ 11 引数を転送し、シグネチャが三重に並んでいた)
            string export()
            {
                if (string.IsNullOrWhiteSpace(filename))
                    throw new ArgumentException("Export3DModel: filename is required.");
                bool use3mf;
                var useGlb = filename.EndsWith(".glb", StringComparison.OrdinalIgnoreCase); // 261219Cl 追加
                if (useGlb) use3mf = false; // 261219Cl 追加
                //if (filename.EndsWith(".3mf", StringComparison.OrdinalIgnoreCase)) use3mf = true; // 261219Cl 変更前
                else if (filename.EndsWith(".3mf", StringComparison.OrdinalIgnoreCase)) use3mf = true; // 261219Cl 変更
                else if (filename.EndsWith(".stl", StringComparison.OrdinalIgnoreCase)) use3mf = false;
                //else throw new ArgumentException("Export3DModel: the filename must end with '.stl' or '.3mf'."); // 261219Cl 変更前
                else throw new ArgumentException("Export3DModel: the filename must end with '.stl', '.3mf' or '.glb'."); // 261219Cl 変更

                //GLObject[] objs; // 261105Cl 変更前 (4 行): 分解後の多面体の面と対称要素も対象にしていた (多面体が出ず、対称要素が原子・枠として出た)
                //lock (viewer.lockObj1)
                //    objs = [.. viewer.GLObjects];
                //var snaps = ModelExporter.Collect(objs);
                //var lineSnaps = ModelExporter.CollectLines(objs);
                var (snaps, lineSnaps) = viewer.CollectExportSnapshots(); // 261105Cl 変更 (ダイアログ経由と同じ対象)

                //表示中の種類だけを対象にする (ダイアログの has* と同じ)
                static bool isAtom(MeshSnapshot s) => s.Kind is SnapshotKind.Sphere or SnapshotKind.Ellipsoid;
                static bool isPoly(MeshSnapshot s) => s.Kind == SnapshotKind.Polyhedron;
                includeAtoms &= snaps.Any(isAtom);
                includePolyhedra &= snaps.Any(isPoly);
                includeBonds &= snaps.Any(s => !isAtom(s) && !isPoly(s));
                includeCellEdges &= lineSnaps.Count > 0;
                if (!(includeAtoms || includeBonds || includePolyhedra || includeCellEdges))
                    throw new InvalidOperationException("Export3DModel: nothing to export (no displayed atoms, bonds, polyhedra, or unit-cell edges match the switches).");

                //含める要素の合成バウンディングからスケールを決める (ダイアログの SizeNm と同じ規約)。
                //260805Cl (/simplify): min/max は結合的なので、種類別 GetBounds ×3 + merge ではなく 1 回の GetBounds に畳む
                //var (min, max) = ModelExporter.GetBounds(snaps.Where(s => isAtom(s) ? includeAtoms : isPoly(s) ? includePolyhedra : includeBonds)); // 261105Cl 変更前 (12 行): 枠・稜線の円柱の太さを数えず、出力が maxSizeInMM を直径の分だけ超えていた
                //if (includeCellEdges)
                //    foreach (var (s, t) in lineSnaps.SelectMany(l => l.Segments))
                //    {
                //        min = V3.ComponentMin(V3.ComponentMin(min, s), t);
                //        max = V3.ComponentMax(V3.ComponentMax(max, s), t);
                //    }
                //var sizeNm = max - min;
                //var maxExtent = Math.Max(sizeNm.X, Math.Max(sizeNm.Y, sizeNm.Z));
                //var scale = fixedScaleInMMperNm > 0 ? fixedScaleInMMperNm
                //          : maxExtent > 0 ? maxSizeInMM / maxExtent
                //          : throw new InvalidOperationException("Export3DModel: the model extent is zero; pass fixedScaleInMMperNm.");
                // 261105Cl 変更: 要素ごとの範囲 (nm) と、円柱化して外へ張り出す量 (片側 mm) から、ダイアログと同じく円柱の太さを含めて最大寸法に合わせる
                //var (solidMin, solidMax) = ModelExporter.GetBounds(snaps.Where(s => isAtom(s) ? includeAtoms : !isPoly(s) && includeBonds)); // 261219Cl 変更前 (2 行)
                //var (polyMin, polyMax) = ModelExporter.GetBounds(snaps.Where(s => isPoly(s) && includePolyhedra));
                // 261219Cl 変更: GLB は表示の向きに回して書くので、寸法も回した後の範囲で合わせる (ダイアログと同じ)
                var rotation = useGlb ? viewer.Crystal?.RotationMatrix : null;
                var (solidMin, solidMax) = ModelExporter.GetBounds(snaps.Where(s => isAtom(s) ? includeAtoms : !isPoly(s) && includeBonds), rotation);
                var (polyMin, polyMax) = ModelExporter.GetBounds(snaps.Where(s => isPoly(s) && includePolyhedra), rotation);
                V3 lineMin = new(double.MaxValue), lineMax = new(double.MinValue);
                if (includeCellEdges)
                    //foreach (var (s, t) in lineSnaps.SelectMany(l => l.Segments)) // 261219Cl 変更前
                    foreach (var (s0, t0) in lineSnaps.SelectMany(l => l.Segments)) // 261219Cl 変更: GLB は回した後の端点
                    {
                        V3 s = ModelExporter.Rotate(rotation, s0), t = ModelExporter.Rotate(rotation, t0); // 261219Cl 追加
                        lineMin = V3.ComponentMin(V3.ComponentMin(lineMin, s), t);
                        lineMax = V3.ComponentMax(V3.ComponentMax(lineMax, s), t);
                    }
                List<(V3 Min, V3 Max, double PadMm)> boxes = [(solidMin, solidMax, 0), (polyMin, polyMax, polyhedraAsEdges ? polyEdgeDiaInMM / 2 : 0), (lineMin, lineMax, cellEdgeDiaInMM / 2)];
                var scale = fixedScaleInMMperNm > 0 ? fixedScaleInMMperNm
                          : ModelExporter.FitScale(boxes, maxSizeInMM) is var fit && fit > 0 ? fit
                          : throw new InvalidOperationException("Export3DModel: the model extent is zero; pass fixedScaleInMMperNm.");

                //return viewer.ExportModel(filename, use3mf, scale, // 261219Cl 変更前 (3 行)
                //    includeAtoms, includeBonds, includePolyhedra, polyhedraAsEdges, polyEdgeDiaInMM / 2 / scale,
                //    includeCellEdges, cellEdgeDiaInMM / 2 / scale, thickenBondsToMM > 0, thickenBondsToMM / 2 / scale, snaps, lineSnaps);
                return viewer.ExportModel(filename, use3mf, scale, // 261219Cl 変更: GLB は結合を太らせない (画面用)
                    includeAtoms, includeBonds, includePolyhedra, polyhedraAsEdges, polyEdgeDiaInMM / 2 / scale,
                    includeCellEdges, cellEdgeDiaInMM / 2 / scale, thickenBondsToMM > 0 && !useGlb, thickenBondsToMM / 2 / scale, snaps, lineSnaps, useGlb: useGlb);
            }
        }
    }
    #endregion

    #region ImageSimulatorクラス (HRTEMandSTEMとPotentialの親クラス)

    public abstract class ImageSimulationClass(Macro _p, FormImageSimulator.ImageModes mode) : MacroSub(_p.main)
    {
        //internal readonly Macro p = _p;
        internal FormImageSimulator sim => _p.main.FormImageSimulator;

        internal FormImageSimulator.ImageModes Mode = mode;

        // (260414Ch) Help text revised and corrected for actual exposed units.
        [Help("Gets or sets the electron accelerating voltage in kV.")]
        public double AccVol { get => sim.AccVol; set => sim.AccVol = value; }

        // [Help("Gets or sets the maximum number of diffracted waves (Bloch waves) used in dynamical scattering calculations.")] // 261212Cl 変更前
        [Help("Gets or sets the requested number of diffracted waves (Bloch waves) for dynamical scattering calculations.")] // 261212Cl 変更: 同点のビームは丸ごと採るので指定数を超えることがある
        public int NumberOfDiffractedWaves { get => sim.BlochNum; set => sim.BlochNum = value; }

        [Help("Gets or sets the simulated image width in pixels.")]
        public int ImageWidth { get => sim.ImageSize.Width; set => sim.ImageSize = new Size(value, sim.ImageSize.Height); }

        [Help("Gets or sets the simulated image height in pixels.")]
        public int ImageHeight { get => sim.ImageSize.Height; set => sim.ImageSize = new Size(sim.ImageSize.Width, value); }

        [Help("Sets the simulated image size in pixels.", "int width, int height")]
        public void ImageSize(int width, int height) => sim.ImageSize = new Size(width, height);

        [Help("Gets or sets the simulated image resolution in nm/pixel.")]
        public double ImageResolution { get => sim.ImageResolution; set => sim.ImageResolution = value; }

        [Help("Gets or sets whether the unit cell is displayed.")]
        public bool UnitCellVisible { get => sim.UnitCellVisible; set => sim.UnitCellVisible = value; }

        [Help($"Gets or sets whether the image label is displayed.")]
        public bool LabelVisible { get => sim.LabelVisible; set => sim.LabelVisible = value; }

        [Help($"Gets or sets the label font size.")]
        public int LabelSize { get => sim.LabelSize; set => sim.LabelSize = value; }

        [Help($"Gets or sets whether the scale bar is displayed.")]
        public bool ScaleBarVisible { get => sim.ScaleBarVisible; set => sim.ScaleBarVisible = value; }

        [Help($"Gets or sets the scale bar length in nm.")]
        public double ScaleBarLength { get => sim.ScaleBarLength; set => sim.ScaleBarLength = value; }

        [Help($"Gets or sets whether Gaussian blur is applied.")]
        public bool GaussianBlurEnabled { get => sim.GaussianBlurEnabled; set => sim.GaussianBlurEnabled = value; }

        [Help($"Gets or sets the Gaussian blur FWHM in pm.")]
        public double GaussianBlurFWHM { get => sim.GaussianBlurFWHM; set => sim.GaussianBlurFWHM = value; }

        [Help("Opens the ### simulator window.")]
        //public void Open() { sim.Visible = true; sim.ImageMode = Mode; } // 261126Cl 変更前
        public void Open() // 261126Cl 変更: STEM の計算中に別のモードへ替えない (完了の時に違うモードで描くことになる)
        {
            if (sim.StemRunning && sim.ImageMode != Mode)
                throw new InvalidOperationException(FormImageSimulator.StemBusyMessage);
            sim.Visible = true; sim.ImageMode = Mode;
        }

        [Help("Closes the ### simulator window.")]
        public void Close() => sim.Visible = false;

        //[Help("Runs the ### simulation with the current settings.")] // 261126Cl 変更前
        [Help("Runs the ### simulation with the current settings. Raises an error if a STEM calculation is still running in the image simulator.")] // 261126Cl
        // public void Simulate() { Open(); sim.Simulate(true); } // 261118Cl 変更前
        public void Simulate() // 261118Cl 変更 (codex2 第 10 回): 失敗したら前の像を残したまま正常に戻らず、失敗をマクロへ返す (続く保存で前の像を今回のものとして保存させない)
        {
            Open(); sim.Simulate(true);
            // if (sim.LastSimulationFailure is { } failure) // 261118Cl 変更前 (codex2 第 11 回: 取消・入力の拒否・絞りの中の反射の不足では、失敗の文が無くても今回の像が無い)
            //     throw new InvalidOperationException(failure);
            if (!sim.LastSimulationCompleted)
                throw new InvalidOperationException(sim.LastSimulationFailure ?? "The simulation did not produce a new image (cancelled, rejected, or nothing to compute); the previous image is kept.");
        }

        [Help("Gets or sets whether the unit cell, labels, and scale bar are overprinted on saved images.")]
        public bool OverprintSymbols { get => sim.OverprintSymbols; set => sim.OverprintSymbols = value; }

        [Help("Gets or sets whether each image is saved separately in serial-image mode.")]
        public bool SaveIndividually { get => sim.SaveIndividually; set => sim.SaveIndividually = value; }

        [Help("Saves the simulated image as a PNG file. If 'filename' is omitted, opens a save dialog.", "string filename")]//260805Cl: Argument 追加 (引数を取るのにヘルプが SaveImageAsPng() と表示していた)
        // public void SaveImageAsPng(string filename = null) => sim.Save(FormImageSimulator.FormatEnum.PNG, FormImageSimulator.ActionEnum.Save, filename); // 261118Cl 変更前 (codex2 第 12 回、下の 2 つも)
        public void SaveImageAsPng(string filename = null) { RequireImage(); sim.Save(FormImageSimulator.FormatEnum.PNG, FormImageSimulator.ActionEnum.Save, filename); }
        /// <summary>261118Cl 追加 (codex2 第 12 回): 直前の像の計算が今回の像を作っていなければ (取消・失敗・未計算) 保存しない</summary>
        //private void RequireImage() // 261209Cl 変更前
        //private protected void RequireImage() // 261209Cl 変更: STEM.GetImageValues からも使う // 261210Cl 変更前
        /// <param name="failure">261210Cl 追加 (査読 12-10): 例外の文の頭。保存しない読み出し (GetImageValues・BasisSummary) は "The image was not saved" と書かない</param>
        //private protected void RequireImage(string failure = "The image was not saved") // 261212Cl 変更前
        private protected void RequireImage(string failure = null) // 261212Cl 変更: null = 保存 (表示している像の種類も確かめる)
        {
            bool saving = failure == null; failure ??= "The image was not saved";
            if (!sim.LastSimulationCompleted)
                // throw new InvalidOperationException("The image was not saved: " + (sim.LastSimulationFailure ?? "the last simulation did not produce an image.")); // 261210Cl 変更前
                throw new InvalidOperationException(failure + ": " + (sim.LastSimulationFailure ?? "the last simulation did not produce an image."));
            if (sim.LastCompletedImageMode != Mode) // 261118Cl 追加 (codex2 第 13 回): 別のモードの像を、このモードの像として保存しない
                // throw new InvalidOperationException($"The image was not saved: the last completed image is {sim.LastCompletedImageMode}, not {Mode}."); // 261210Cl 変更前
                throw new InvalidOperationException($"{failure}: the last completed image is {sim.LastCompletedImageMode}, not {Mode}.");
            // 261212Cl 追加 (束 S1.4、codex2 の査読): 計算の後で別のモードに戻すと、そのモードの前の像を表示し直すことがある。その像をこのモードの像として保存しない
            if (saving && sim.DisplayedImageMode != Mode)
                throw new InvalidOperationException($"{failure}: the displayed image is {sim.DisplayedImageMode}, not {Mode}. Run {Mode}.Simulate() again.");
        }
        
        [Help("Saves the simulated image as a TIFF file. If 'filename' is omitted, opens a save dialog.", "string filename")]//260805Cl: Argument 追加 
        // public void SaveImageAsTif(string filename = null) => sim.Save(FormImageSimulator.FormatEnum.TIFF, FormImageSimulator.ActionEnum.Save, filename); // 261118Cl 変更前
        public void SaveImageAsTif(string filename = null) { RequireImage(); sim.Save(FormImageSimulator.FormatEnum.TIFF, FormImageSimulator.ActionEnum.Save, filename); }

        //[Help("Saves the simulated image as an EMF file. If 'filename' is omitted, opens a save dialog.", "string filename")]//260805Cl: Argument 追加 // 261219Cl 変更前
        //[Help("Saves the simulated image as an EMF file, or as SVG when 'filename' ends with '.svg'. If 'filename' is omitted, opens a save dialog.", "string filename")] // 261219Cl 変更: .svg なら SVG // 261219Cl 変更前 (PDF を足す前)
        // [Help("Saves the simulated image as an EMF file, or as SVG or PDF when 'filename' ends with '.svg' or '.pdf'. If 'filename' is omitted, opens a save dialog.", "string filename")] // 261219Cl 変更: .svg なら SVG、.pdf なら PDF 変更前
        [Help("Saves an EMF file. An explicit filename gets '.emf' appended if needed, including after '.svg' or '.pdf'. Omit the filename to choose EMF, SVG or PDF in the save dialog.", "string filename")] // 261220Ch
        // public void SaveImageAsEmf(string filename = null) => sim.Save(FormImageSimulator.FormatEnum.Meta, FormImageSimulator.ActionEnum.Save, filename); // 261118Cl 変更前
        public void SaveImageAsEmf(string filename = null) { RequireImage(); sim.Save(FormImageSimulator.FormatEnum.Meta, FormImageSimulator.ActionEnum.Save, filename); }

    }

    #endregion

    #region STEMとHRTEMの親クラスであり、ImageSimulatorの子クラス。
    public class STEMandHRTEM_class(Macro _p, FormImageSimulator.ImageModes mode) : ImageSimulationClass(_p, mode)
    {
        // (260414Ch) Help text revised and corrected where the public API exposed different units than the old text claimed.
        [Help("Gets or sets the specimen thickness in nm.")]
        public double Thickness { get => sim.Thickness; set => sim.Thickness = value; }

        [Help("Gets or sets the defocus in nm.")]
        public double Defocus { get => sim.Defocus; set => sim.Defocus = value; }

        [Help("Gets or sets the spherical aberration coefficient Cs in mm.")]
        public double Cs { get => sim.Cs * 1E-6; set => sim.Cs = value * 1E6; }

        [Help("Gets or sets the chromatic aberration coefficient Cc in mm.")]
        public double Cc { get => sim.Cc * 1E-6; set => sim.Cc = value * 1E6; }

        [Help("Gets or sets the energy spread ΔV as FWHM in eV.")]
        public double DeltaV { get => sim.DeltaVolFWHM * 1000.0; set => sim.DeltaVolFWHM = value / 1000.0; }

        [Help("Gets the Scherzer defocus in nm.")]
        public double Scherzer => sim.Scherzer;

        [Help("Switches to single-image mode.")]
        public void SingleImageMode() => sim.SingleImageMode = true;

        [Help("Switches to serial-image mode and chooses whether thickness and defocus are varied.", "bool withThickness, bool withDefocus")]
        public void SerialImageMode(bool withThickness, bool withDefocus)
        {
            sim.SerialImageMode = true;
            sim.SerialImageWithThickness = withThickness;
            sim.SerialImageWithDefocus = withDefocus;
        }

        [Help("Gets or sets the starting thickness in serial-image mode, in nm.")]
        public double SerialImageThicknessStart { get => sim.SerialImageThicknessStart; set => sim.SerialImageThicknessStart = value; }

        [Help("Gets or sets the thickness step in serial-image mode, in nm.")]
        public double SerialImageThicknessStep { get => sim.SerialImageThicknessStep; set => sim.SerialImageThicknessStep = value; }

        [Help("Gets or sets the number of thickness values in serial-image mode.")]
        public int SerialImageThicknessNum { get => sim.SerialImageThicknessNum; set => sim.SerialImageThicknessNum = value; }

        [Help("Gets or sets the starting defocus in serial-image mode, in nm.")]
        public double SerialImageDefocusStart { get => sim.SerialImageDefocusStart; set => sim.SerialImageDefocusStart = value; }

        [Help("Gets or sets the defocus step in serial-image mode, in nm.")]
        public double SerialImageDefocusStep { get => sim.SerialImageDefocusStep; set => sim.SerialImageDefocusStep = value; }

        // public int SerialImageDefocusNum { get => sim.SerialImageDefocusNum; set => sim.SerialImageDefocusStep = value; } // (260414Ch) 旧実装: setter が個数ではなく step を書き換えていた
        [Help("Gets or sets the number of defocus values in serial-image mode.")]
        public int SerialImageDefocusNum { get => sim.SerialImageDefocusNum; set => sim.SerialImageDefocusNum = value; }

        // 261212Cl 追加 (束 S1.4): 最後に計算した像の条件の記録
        [Help("Returns the conditions of the last ### calculation as text: the crystal (with an identifier of its structure), voltage, requested and actual number of beams, optics, crystal rotation, scattering-factor and absorption models, solver, and the settings of the model that differ from the default. These are the conditions used in that calculation, not the current ones. Fails if the last calculation was not a ### image or did not finish. The TIFF files contain the same items on one line.")]
        public string RunInfo()
        {
            RequireImage($"No {Mode} image is available");
            return Execute(() => sim.GetRunInfo(Mode));
        }
    }
    #endregion

    #region STEMクラス
    public class STEMClass(Macro _p) : STEMandHRTEM_class(_p, FormImageSimulator.ImageModes.STEM)
    {
        // (260414Ch) Help text revised for terminology and unit consistency.
        [Help("Gets or sets the convergence semi-angle in mrad.")]
        public double ConvergenceAngle { get => sim.STEM_ConvergenceAngle * 1000; set => sim.STEM_ConvergenceAngle = value / 1000; }

        [Help("Gets or sets the inner semi-angle of the annular detector in mrad.")]
        public double DetectorInnerAngle { get => sim.STEM_DetectorInnerAngle * 1000; set => sim.STEM_DetectorInnerAngle = value / 1000; }
        
        [Help("Gets or sets the outer semi-angle of the annular detector in mrad.")]
        public double DetectorOuterAngle { get => sim.STEM_DetectorOuterAngle * 1000; set => sim.STEM_DetectorOuterAngle = value / 1000; }

        [Help("Gets or sets the effective source size as FWHM in pm.")]
        public double EffectiveSourceSize { get => sim.STEM_SourceSizeFWHM * 1000; set => sim.STEM_SourceSizeFWHM = value / 1000; }
        
        [Help("Gets or sets the angular resolution of the convergent beam in mrad. 0 (default) is automatic: \"shared_matrix\" solves the waves in the crystal for a coarse set of incident directions, interpolates between them, and includes the lens aberrations at a finer step; \"per_direction\" uses 0.4 mrad, or a finer step for a small ConvergenceAngle. With a positive value (0.001 to 1, and smaller than ConvergenceAngle), every incident direction of a grid with this step is solved.")] // 261225Cl 変更: 0 = 自動 (旧 0 は不可)
        public double AngularResolution { get => sim.STEM_AngularResolution * 1000; set => sim.STEM_AngularResolution = value >= 0 ? value / 1000 : throw new ArgumentException("AngularResolution must be 0 (automatic) or a positive angle in mrad."); } // 261225Cl 変更

        [Help("Gets or sets the slice thickness for TDS calculations in nm.")] 
        public double SliceThickness { get => sim.STEM_SliceThickness; set => sim.STEM_SliceThickness = value; }

        [Help("Displays both the elastic and TDS (inelastic) components.")]
        public void DisplayBoth() => sim.STEM_Mode = FormImageSimulator.STEM_ModeEnum.Both;
        
        [Help("Displays only the elastic component.")]
        public void DisplayElastic() => sim.STEM_Mode = FormImageSimulator.STEM_ModeEnum.Elastic;
        
        [Help("Displays only the TDS (inelastic) component.")]
        public void DisplayTDS() => sim.STEM_Mode = FormImageSimulator.STEM_ModeEnum.TDS;

        // [Help("Gets or sets whether the STEM calculation also computes EDX maps (all characteristic X-ray lines available for the crystal and voltage).")] // 261218Cl 追加 (MCP の show_result が前回の EDX の設定を切る) 変更前
        [Help("Enables EDX maps of vacancies created in the available inner shells. Select Line series (Kα, Lα…) in the STEM window to calculate characteristic X-ray photon maps as well.")] // 261220Ch
        public bool EdxEnabled { get => sim.EdxEnabled; set => sim.EdxEnabled = value; }

        // 261209Cl 追加: 像の生値を読む口 (TIFF は既定で表示の正規化の後の値なので、強度を数で比べる手段が無かった)
        [Help("Returns the raw values of the displayed STEM signal (Both, Elastic, TDS, or the selected EDX map) of the last STEM calculation, row by row (width × height), before the display normalization and blur. Both, Elastic and TDS are the fraction of incident electrons that reach the detector. The indices (from 0) follow the thicknesses and defocus values of the serial images; use 0, 0 for a single image.", "int thicknessIndex, int defocusIndex")]
        public double[] GetImageValues(int thicknessIndex = 0, int defocusIndex = 0)
        {
            // RequireImage(); // 261210Cl 変更前
            RequireImage("No STEM image is available"); // 261210Cl 変更 (査読 12-10): 保存しない読み出しなので「保存しなかった」と書かない
            return Execute(() => sim.GetStemImageValues(thicknessIndex, defocusIndex));
        }

        // 261210Cl 追加 (作者の判断 (2)、12-10): HOLZ を両側に入れる基底 (実験的。画面には出さない。起動ごとに既定の片側へ戻る)
        // 261211Cl 変更 (作者の判断 12-11): 既定を両側 (規則つき = 閉じた後の総数が要求の本数) に。false で旧の片側。起動ごとに既定の true へ戻る
        // [Help("Experimental. Gets or sets whether the STEM beam basis includes the higher-order Laue zones on both sides of the zero layer. When true, the default selection is kept and every selected beam g is joined by its Friedel mate -g, so the basis has as many beams in layer -l as in layer +l (the default basis keeps mainly the Ewald-sphere side). The number of beams grows up to about twice, and the time grows faster than the number of beams (the eigenvalue problem scales as the cube of the number of beams). Not saved; resets to false when ReciPro starts (unless the environment variable RECIPRO_STEM_HOLZ_BOTHSIDES=1 is set).")] // 261211Cl 変更前
        // [Help("Gets or sets whether the STEM beam basis includes the higher-order Laue zones on both sides of the zero layer (default true). When true, the candidate beams are closed under g -> -g (every beam g is joined by its Friedel mate -g) and the smallest |g| shells are taken up to the requested number of beams, so the basis has as many beams in layer -l as in layer +l and about the same number of beams (and time) as the one-sided basis. When false, the beams are taken in |g| order in the Ewald-shell window, which keeps the HOLZ mainly on the Ewald-sphere side; this one-sided basis underestimates the thermal diffuse scattering by a few percent however many beams are used. Not saved; resets to true when ReciPro starts (unless the environment variable RECIPRO_STEM_HOLZ_BOTHSIDES=0 is set).")] // 261212Cl 変更前
        [Help("Gets or sets whether the STEM beam basis includes the higher-order Laue zones on both sides of the zero layer (default true). When true, the candidate beams are closed under g -> -g (every beam g is joined by its Friedel mate -g) and each pair (g, -g) is ranked by the sum of the estimated importance of its two beams; the ranking fixes the number of beams in each Laue layer, up to about the requested number of beams, so the basis has as many beams in layer -l as in layer +l. For the same number of beams the calculation can take longer than with the one-sided basis. When false, the beams are taken in |g| order in the Ewald-shell window, which keeps the HOLZ mainly on the Ewald-sphere side; in tests, this one-sided basis gave a thermal diffuse scattering that was a few percent too low, even with many beams. Not saved; resets to true when ReciPro starts (unless the environment variable RECIPRO_STEM_HOLZ_BOTHSIDES=0 is set).")] // 261212Cl 変更: 12-12 の既定の規則 (重要度の順) に合わせた
        public bool HolzBothSides
        {
            // get => sim.STEM_HolzBothSides ?? Environment.GetEnvironmentVariable("RECIPRO_STEM_HOLZ_BOTHSIDES") == "1"; // 261211Cl 変更前
            get => sim.STEM_HolzBothSides ?? Environment.GetEnvironmentVariable("RECIPRO_STEM_HOLZ_BOTHSIDES") != "0"; // 261211Cl 変更: 既定 true
            set => sim.STEM_HolzBothSides = value;
        }

        // 261210Cl 追加 (作者の判断 (3)、12-10): TDS の検出器の核 (実験的。画面には出さない)
// [Help("Experimental. Gets or sets the detector kernel of the TDS calculation: \"local\" (default; the kernel depends only on the momentum transfer q + g_i - g_j of each cross term, as if every beam travelled along the optical axis) or \"midpoint\" (non-local; the detector ring is shifted by the mean momentum (g_i + g_j)/2 of each beam pair). The midpoint kernel brings the generation of diffuse electrons in deep layers closer to the physics, but ReciPro does not redistribute the diffuse electrons after they are generated, so the exit image near 40-85 mrad can move away from a frozen-phonon reference. The time is about the same as with the local kernel. Not saved; resets to \"local\" when ReciPro starts (unless the environment variable RECIPRO_STEM_TDS_NONLOCAL=1 is set).", "string kernel")] // 261219Cl 変更前
        // 261225Cl 変更: 行列共有だけの "momentum" を外した (新しい計算では、散乱した電子の波を出口まで追うので、核の選択が無い)
        [Help("Gets or sets the detector kernel of the TDS calculation in the per-direction method: \"default\" (the same as \"local\"), \"local\" (the kernel depends only on the momentum transfer between the two interfering waves, as if every beam travelled along the optical axis; it can give negative diffuse intensity in a narrow bright-field detector) or \"midpoint\" (experimental; the detector ring is shifted by the mean momentum of each beam pair). For anisotropic displacement parameters, \"local\" follows the absorption option of the main window, and \"midpoint\" uses the B value along each reflection. The shared-matrix method has no such choice, so set Method to \"per_direction\" first. Not saved; resets to \"default\" when ReciPro starts.", "string kernel")]
        public string TdsKernel
        {
            // get => (sim.STEM_TdsKernel ?? (Environment.GetEnvironmentVariable("RECIPRO_STEM_TDS_NONLOCAL") == "1" ? StemTdsKernel.Midpoint : StemTdsKernel.Local)) == StemTdsKernel.Midpoint ? "midpoint" : "local"; // 261219Cl 変更前
            get => sim.STEM_TdsKernel?.ToString().ToLowerInvariant() ?? "default"; // 261219Cl 変更: 既定の核は計算の方法で違う
            set => sim.STEM_TdsKernel = value?.Trim().ToLowerInvariant() switch
            {
                "local" => StemTdsKernel.Local,
                "midpoint" => StemTdsKernel.Midpoint,
                "default" or "" or null => null, // 261219Cl 追加
                // _ => throw new ArgumentException("TdsKernel must be \"local\" or \"midpoint\".") // 261219Cl 変更前
                _ => throw new ArgumentException("TdsKernel must be \"default\", \"local\" or \"midpoint\".")
            };
        }

        // 261219Cl 追加: 計算の方法 // 261225Cl 変更: 行列共有の基底 (HolzLayers・ElasticLimit) は無くなった
        [Help("Gets or sets the calculation method of STEM: \"auto\" (default; \"shared_matrix\", unless a setting that only \"per_direction\" has is given), \"shared_matrix\" (the crystal is divided into layers of atoms parallel to a lattice plane, and the waves of all incident directions pass through them with shared scattering matrices; higher-order Laue zones, elastic scattering at high angles and the diffraction of diffusely scattered electrons are included, for any beam direction) or \"per_direction\" (Bloch waves; one matrix per incident direction with NumberOfDiffractedWaves beams). Setting \"auto\" or \"shared_matrix\" also returns TdsKernel and HolzBothSides to their defaults, so set Method first. RunInfo tells which method the last calculation used.", "string method")] // 261225Cl 変更
        public string Method
        {
            get => sim.STEM_Method switch { StemMethod.Coset => "shared_matrix", StemMethod.Conventional => "per_direction", _ => "auto" };
            set => sim.STEM_Method = value?.Trim().ToLowerInvariant() switch
            {
                "auto" => StemMethod.Auto,
                "shared_matrix" => StemMethod.Coset,
                "per_direction" => StemMethod.Conventional,
                _ => throw new ArgumentException("Method must be \"auto\", \"shared_matrix\" or \"per_direction\".")
            };
        }

        // 261225Cl 削除: HolzLayers・ElasticLimit (行列共有の新しい計算は、HOLZ も高角の弾性散乱もすべて含む)

        // 261210Cl 追加 (作者の指示 12-10「マクロの項目も足してください」): STEM の計算の並列の本数の上限 (画面には出さない。起動ごとに 0 = 全 CPU へ戻る)
        [Help("Gets or sets the maximum number of threads used by the STEM calculation. 0 (default) uses all logical processors. A positive value caps the parallel work, which helps when other heavy programs run at the same time; the calculation takes longer, but the image does not change (within round-off). Not saved; resets to 0 when ReciPro starts.")]
        public int Threads
        {
            get => sim.STEM_Thread;
            set => sim.STEM_Thread = value >= 0 ? value : throw new ArgumentException("Threads must be 0 (all logical processors) or a positive number.");
        }

        // 261210Cl 追加 (作者の判断 (1)、12-10): 表示中の STEM の像で使った基底の要約
        // [Help("Returns a summary of the beam basis used for the STEM image of the last STEM calculation (the image GetImageValues reads): the number of beams (and the number requested), the zone axis and its deviation from the incident beam, the number of beams in each Laue-zone layer l with their in-plane range, the number of elastic beams centered inside the detector ring, and the options used (HolzBothSides, TdsKernel). Lines are separated by line breaks.")] // 261211Cl 変更前
        [Help("Returns a summary of the beam basis used for the STEM image of the last STEM calculation (the image GetImageValues reads). For the shared-matrix method: the layers of atoms, the number and the spacing of the incident directions solved, and the atoms whose thermal vibration was limited. For the per-direction method: the number of beams (and the number requested), the zone axis and its deviation from the incident beam, the number of beams in each Laue-zone layer l with their in-plane range, the number of elastic beams centered inside the detector ring, the lowest HOLZ ring inside the detector with the number of beams of its band in the basis, and the options used (HolzBothSides, TdsKernel). Lines are separated by line breaks.")] // 261211Cl 変更: HOLZ の環の行
        public string BasisSummary()
        {
            // RequireImage(); // 261210Cl 変更前
            RequireImage("No STEM image is available"); // 261210Cl 変更 (査読 12-10)
            return Execute(() => sim.GetStemBasisSummary());
        }
    }
    #endregion

    #region HRTEMクラス
    public class HRTEMClass(Macro _p) : STEMandHRTEM_class(_p, FormImageSimulator.ImageModes.HRTEM)
    {
        // (260414Ch) Help text corrected to the actual public units (radians, not mrad).
        [Help("Gets or sets the illumination semi-angle beta in radians.")]
        public double Beta { get => sim.HRTEM_Beta; set => sim.HRTEM_Beta = value; }
   
        [Help("Gets or sets the objective-aperture semi-angle in radians.")]
        public double ApertureSemiangle { get => sim.HRTEM_ObjAperRadius; set => sim.HRTEM_ObjAperRadius = value; }
        
        [Help("Gets or sets the x shift of the objective aperture in radians.")]
        public double ApertureShiftX { get => sim.HRTEM_ObjAperX; set => sim.HRTEM_ObjAperX = value; }

        [Help("Gets or sets the y shift of the objective aperture in radians.")]
        public double ApertureShiftY { get => sim.HRTEM_ObjAperY; set => sim.HRTEM_ObjAperY = value; }

        [Help("Gets or sets whether the objective aperture is open.")]
        public bool OpenAperture { get => sim.HRTEM_OpenObjAper; set => sim.HRTEM_OpenObjAper = value; }

        [Help("Uses the linear image model for partial-coherency calculations.")]
        public void Mode_LinearImage() => sim.HRTEM_Mode = FormImageSimulator.HRTEM_Modes.Quasi;

        [Help("Uses the TCC (transmission cross coefficient) model for partial-coherency calculations.")]
        public void Mode_TCC() => sim.HRTEM_Mode = FormImageSimulator.HRTEM_Modes.TCC;

        #region 261211Cl 追加: HRTEM の像の生値と光学の量 (計算は HrtemImaging。MCP の simulate_hrtem と同じ)
        // [Help("Returns the raw values of the last HRTEM image, row by row (width × height, row 0 at the top), before the display normalization and blur: the intensity with the incident beam = 1. " +
        //     "thicknessIndex and defocusIndex select the image in serial-image mode (0 in single-image mode).", "int thicknessIndex, int defocusIndex")] // 261211Cl 変更前 (codex 査読)
        [Help("Returns the raw values of the last HRTEM image calculated in the image simulator, row by row (width × height, row 0 at the top), before the display normalization and blur: the intensity with the incident beam = 1. " +
            "thicknessIndex and defocusIndex select the image in serial-image mode (0 in single-image mode). Fails if the last calculation was not an HRTEM image or did not finish.", "int thicknessIndex, int defocusIndex")] // 261212Cl 変更: 結晶を選び直しても、最後に計算した像の値を返す
        public double[] GetImageValues(int thicknessIndex = 0, int defocusIndex = 0)
        {
            RequireImage("No HRTEM image is available");
            return Execute(() => sim.GetHrtemImageValues(thicknessIndex, defocusIndex));
        }

        [Help("Gets the Scherzer point resolution 0.66 Cs^(1/4) lambda^(3/4) in nm for the current Cs and voltage (NaN when Cs = 0).")]
        public double PointResolution => HrtemImaging.PointResolutionNm(sim.Cs, sim.Lambda);

        [Help("Gets the information limit in nm for the current Cc, energy spread and voltage: sqrt(pi lambda Delta / 2), where the temporal-coherence envelope falls to exp(-2) (NaN when Cc or the energy spread is 0).")]
        public double InformationLimit => HrtemImaging.InformationLimitNm(sim.Delta, sim.Lambda);
        #endregion
    }
    #endregion

    #region Potentialクラス
    // 261230Cl 変更前
    //public class PotentialClass : ImageSimulationClass
    //{
    //    public PotentialClass(Macro _p) : base(_p, FormImageSimulator.ImageModes.POTENTIAL)
    //    {
    //    }
    //}
    public class PotentialClass(Macro _p) : ImageSimulationClass(_p, FormImageSimulator.ImageModes.POTENTIAL); // 261230Cl 変更: STEMClass・HRTEMClass と同じ書き方に

    #endregion

    #region EBSDクラス
    // 270101Cl 追加: 実測の EBSD 像への方位の当てはめ。計算は EbsdOrientationFit、像の読み込みと検出器の換算は EbsdMeasuredPattern (どちらも MCP の fit_ebsd_orientation と同じ)
    public class EBSDClass(Macro _p) : MacroSub(_p.main)
    {
        private FormMain main => _p.main;
        private EbsdSimulationConditions conditions = new() { IncidentElectrons = 2_000_000 }; // MCP の fit_ebsd_orientation の既定と同じ。マクロの試験はここを小さくする
        // マスターパターンと電子 (1 GB ほど) は、結晶・電圧・試料の傾斜が同じ間は使い回す
        private EbsdSimulation simulation;
        private string simulationKey;
        private bool running;

        /// <summary>方位の候補 1 つ。欄の意味は FitOrientation の Help</summary>
        public sealed record Candidate(double[] Rotation, double Rmse, double Correlation, double PatternCenterX, double PatternCenterY, double DistanceInMM, double DetectorX, double DetectorY, double DetectorZ)
        {
            public override string ToString() => Invariant($"Rmse {Rmse:G5}, Correlation {Correlation:F3}, Rotation [{string.Join(", ", Rotation.Select(v => Invariant($"{v:F5}")))}], ") +
                Invariant($"PatternCenter ({PatternCenterX:F4}, {PatternCenterY:F4}), DistanceInMM {DistanceInMM:F3}, Detector ({DetectorX:F3}, {DetectorY:F3}, {DetectorZ:F3})");
        }

        /// <summary>FitOrientation の結果</summary>
        // public sealed record FitResult(string Status, string Warning, Candidate[] Candidates) // 270102Cl 変更前
        public sealed record FitResult(string Status, string Warning, Candidate[] Candidates, int PatternWidth, int PatternHeight, string[] FigurePaths)
        {
            public override string ToString() => string.Join("\n", Candidates.Select(c => c.ToString()).Prepend(Warning == "" ? Status : $"{Status} ({Warning})"));
        }

        // 270102Cl 追加 (この下の 4 つ): FitOrientation に直接書いていたものを、SimulatePattern と共通にするために分けた
        private static void Check(string caller, bool ok, string message) { if (!ok) throw new ArgumentException($"{caller}: {message}"); }

        private void CheckConditions(string caller, double pixelSizeInMM, double patternCenterX, double patternCenterY, double distanceInMM, double voltageKv, double sampleTiltDeg, double detectorTiltDeg)
        {
            void check(bool ok, string message) => Check(caller, ok, message);
            check(pixelSizeInMM is > 0 and <= 10, "pixelSizeInMM must be greater than 0 and at most 10 (mm).");
            check(patternCenterX is >= -5 and <= 6 && patternCenterY is >= -5 and <= 6, "patternCenterX and patternCenterY are fractions of the image width and height (0.5 = the center), not pixels or mm.");
            check(distanceInMM >= pixelSizeInMM && distanceInMM <= 1000, "distanceInMM must be from pixelSizeInMM to 1000 (mm).");
            check(voltageKv is >= 5 and <= 30, "voltageKv must be from 5 to 30.");
            check(sampleTiltDeg is >= -80 and <= 0, "sampleTiltDeg must be from -80 to 0; the usual tilt of 70 degrees toward the detector is -70.");
            check(detectorTiltDeg is >= 0 and <= 180, "detectorTiltDeg must be from 0 to 180; 90 is a vertical detector.");
            check(main.Crystal is { Atoms.Length: > 0 }, "the current crystal has no atoms.");
            if (running) throw new InvalidOperationException($"{caller}: another calculation is in progress."); // 待つ間に Timer などから呼ばれた
        }

        private static EbsdDetectorGeometry Geometry(double pixelSizeInMM, double patternCenterX, double patternCenterY, double distanceInMM, int width, int height, double sampleTiltDeg, double detectorTiltDeg, bool flipLeftRight)
        {
            var (x, y, z) = EbsdMeasuredPattern.DetectorCenter(patternCenterX, patternCenterY, distanceInMM, pixelSizeInMM, width, height, detectorTiltDeg, flipLeftRight);
            return new EbsdDetectorGeometry(detectorTiltDeg * Math.PI / 180, x, y, z, pixelSizeInMM, width, height, flipLeftRight ? 1 : -1, sampleTiltDeg * Math.PI / 180);
        }

        /// <summary>今の結晶のマスターパターンを (無ければ作って) work に渡し、別のスレッドで計算して終わるまで待つ。結晶の写し・取り消し・進み具合の知らせも渡す</summary>
        private T Calculate<T>(string caller, double voltageKv, double sampleTiltDeg, Func<EbsdSimulation, Crystal, CancellationToken, Action<string, int>, T> work)
        {
            var crystal = new Crystal(main.Crystal); // 計算の間に画面の結晶が変わっても影響しないように、写しで計算する
            string key() => main.Crystal is not { } c ? "" : Invariant($"{MasterPatternFile.CrystalFingerprint(c, fullPrecision: true)} {voltageKv:R} {sampleTiltDeg:R}"); // イオン散乱因子の種類も入る
            var wanted = key();
            if (simulationKey != wanted) (simulation, simulationKey) = (null, null); // 次を作る前に手放す
            var kept = simulation;
            var changed = false;
            using var cancel = new CancellationTokenSource();
            var (list, editor, label) = (main.listBox.Enabled, main.crystalControl.Enabled, main.toolStripStatusLabel.Text);
            var status = label;
            void progress(string stage, int percent) => status = $"EBSD: {stage}, {percent} %"; // 計算の糸から呼ばれる
            running = true;
            try
            {
                var task = Task.Run(() =>
                {
                    // マスターパターンは検出器によらない。電子の集計の範囲だけが検出器の位置で少し変わるので、像の順番で結果が変わらないように、標準の位置で作る
                    kept ??= EbsdSimulation.Run(crystal, conditions with { Detector = EbsdSimulationConditions.DefaultDetector(sampleTiltDeg), VoltageKeV = voltageKv }, progress: progress, cancellationToken: cancel.Token);
                    return work(kept, crystal, cancel.Token, progress);
                });
                while (!task.IsCompleted) // STEM のマクロと同じ待ち方
                {
                    if (!main.IsDisposed) main.listBox.Enabled = main.crystalControl.Enabled = false; // EBSD の画面の計算中と同じ。計算中に別の画面を開くと FormMain が使えるように戻すので、毎回
                    Application.DoEvents();
                    if (!main.IsDisposed) changed |= key() != wanted; // 結晶はデータベースの画面やファイルのドロップでも替わる。そのまま返すと、方位が別の結晶に使われてしまう
                    if (main.IsDisposed || changed) cancel.Cancel(); // IsDisposed = 計算の間に ReciPro が閉じられた
                    else if (main.toolStripStatusLabel.Text != status) main.toolStripStatusLabel.Text = status;
                    Thread.Sleep(50);
                }
                if (changed) throw new InvalidOperationException($"{caller}: the current crystal or the kind of electron scattering factors was changed during the calculation.");
                cancel.Token.ThrowIfCancellationRequested();
                (simulation, simulationKey) = (kept, wanted);
                return task.GetAwaiter().GetResult();
            }
            finally
            {
                running = false;
                if (!main.IsDisposed) (main.listBox.Enabled, main.crystalControl.Enabled, main.toolStripStatusLabel.Text) = (list, editor, label);
            }
        }

        // 270102Cl 追加
        [Help("Calculates the EBSD pattern of the current crystal in its current orientation (Dir) and saves it to filename: .tif (the calculated values as 32-bit floating-point numbers), .png (for viewing: the smooth background is subtracted, and the gray scale is stretched for each image) or .csv (the values, one line per row of the detector, after comment lines with the conditions). " +
            "width and height: the number of pixels of the detector (32 to 2048). The other arguments are those of FitOrientation(), so an orientation and a pattern center found there can be used as they are; voltageKv and the arguments after it can be omitted. " +
            "The values in .tif and .csv include the smooth background of backscattered electrons, in arbitrary units that do not include the backscattering yield: compare values only between orientations of the same crystal calculated with the same arguments. They change slightly each time the master pattern is calculated again (Monte Carlo). Pixels below the plane of the sample surface are 0. " +
            "The orientation is that of the crystal relative to the sample, so do not add the sample tilt to it: in the main window, the sample surface is parallel to the screen and the top of the screen points down the slope of the tilted sample; see Dir.ProjectAlongPlane(). " +
            "The master pattern is calculated first if the crystal, the voltage or the sample tilt differs from the previous call (one or two minutes), and is shared with FitOrientation().",
            "string filename, double pixelSizeInMM, double patternCenterX, double patternCenterY, double distanceInMM, int width, int height, double voltageKv, double sampleTiltDeg, double detectorTiltDeg, bool flipLeftRight")]
        public void SimulatePattern(string filename, double pixelSizeInMM, double patternCenterX, double patternCenterY, double distanceInMM, int width, int height,
            double voltageKv = 20, double sampleTiltDeg = -70, double detectorTiltDeg = 90, bool flipLeftRight = false) => Execute(() =>
        {
            void check(bool ok, string message) => Check(nameof(SimulatePattern), ok, message);
            CheckConditions(nameof(SimulatePattern), pixelSizeInMM, patternCenterX, patternCenterY, distanceInMM, voltageKv, sampleTiltDeg, detectorTiltDeg);
            check(Math.Min(width, height) >= 32 && Math.Max(width, height) <= 2048, "width and height must be from 32 to 2048 (pixels).");
            var type = System.IO.Path.GetExtension(filename).ToLowerInvariant();
            check(type is ".tif" or ".tiff" or ".png" or ".csv", "filename must end with .tif, .png or .csv.");
            filename = System.IO.Path.GetFullPath(filename); // 計算の間にファイルのダイアログを使うと、今のフォルダが変わりうる
            check(System.IO.Directory.Exists(System.IO.Path.GetDirectoryName(filename)), $"the folder of {filename} does not exist.");
            var d = Geometry(pixelSizeInMM, patternCenterX, patternCenterY, distanceInMM, width, height, sampleTiltDeg, detectorTiltDeg, flipLeftRight);
            check(Mcp.EbsdCalculation.ShadowedPixels(d) < width * height, "the whole detector lies below the plane of the sample surface, so no electron reaches it. Check the pattern center and the tilts.");
            var (name, rotation) = (main.Crystal.Name, new Matrix3D(main.Crystal.RotationMatrix));

            var (values, flat, used) = Calculate(nameof(SimulatePattern), voltageKv, sampleTiltDeg, (simulation, _, _, _) => (simulation.Pattern(rotation, detector: d),
                type == ".png" ? simulation.Pattern(rotation, 0.25 * Math.Max(width, height), d) : null, simulation.Conditions)); // ぼかしの幅は、画面の既定 (400 画素に 100 画素)・MCP の図と同じ割合
            if (!values.All(double.IsFinite)) throw new InvalidOperationException("SimulatePattern: some values of the pattern are not finite.");
            if (type == ".png")
            {
                // 背景を引かないと、帯の変化が 1 階調に満たず、見えない
                using var bmp = Mcp.EbsdCalculation.Gray([.. flat.Select((v, i) => values[i] == 0 ? float.NaN : (float)v)], width, height); // 電子の届かない画素は黒
                bmp.Save(filename, System.Drawing.Imaging.ImageFormat.Png);
            }
            else if (type == ".csv")
            {
                var sb = new StringBuilder(); // 見出しの形は EBSD の画面の CSV に合わせる
                sb.Append($"# ReciPro EBSD pattern values\n# crystal = {name?.ReplaceLineEndings(" ")}\n");
                sb.Append(Invariant($"# raster = {width} x {height} (detector pixel grid), detector pixel size = {pixelSizeInMM} mm\n"));
                sb.Append(Invariant($"# voltage = {voltageKv} kV, detector tilt = {detectorTiltDeg} deg, sample tilt = {sampleTiltDeg} deg\n"));
                sb.Append(Invariant($"# pattern center X/Y = {patternCenterX} / {patternCenterY} (fractions from the left and the top), distance = {distanceInMM} mm, flip left-right = {flipLeftRight}\n"));
                sb.Append(Invariant($"# detector X/Y/Z = {d.DetX} / {d.DetY} / {d.DetZ} mm\n"));
                sb.Append($"# rotation matrix (row by row) = {string.Join(" ", rotation.ToArrayRowMajorOrder().Select(v => Invariant($"{v}")))}\n");
                sb.Append(Invariant($"# beams = {used.Beams}, master pattern grid = {used.GridSize}, incident electrons = {used.IncidentElectrons}\n"));
                for (int y = 0; y < height; y++) sb.AppendJoin(',', values.Skip(y * width).Take(width).Select(v => v.ToString(System.Globalization.CultureInfo.InvariantCulture))).Append('\n');
                System.IO.File.WriteAllText(filename, sb.ToString());
            }
            else Tiff.Writer(filename, values, 3, width);
        });

        [Help("Finds the orientation of the current crystal that best explains a measured EBSD pattern, with the same calculation as the MCP tool fit_ebsd_orientation. filename: the pattern of one grain as a grayscale image (TIFF, PNG, BMP or JPEG, 64 to 2048 pixels on each side); no background correction is needed. " +
            "pixelSizeInMM: width of the detector / width of the image. patternCenterX, patternCenterY: pattern center from the left and the top edges, as fractions of the image width and height (if your value is counted from the bottom, give 1 - y). distanceInMM: from the beam spot to the detector. " +
            "voltageKv: 5 to 30. sampleTiltDeg: -80 to 0; the usual tilt of 70 degrees toward the detector is -70. detectorTiltDeg: 90 is vertical. flipLeftRight: False for an image seen from the detector toward the specimen. refineDetector: also refines the detector position, which takes about ten times as long; for several images of the same geometry, refine it on one image and pass the result to the others with False. " +
            "maskRadius, maskColumn, maskRow: only the pixels inside this circle are used (pixels; radius 0 = the whole image; the center is that of the image if omitted). " +
            "figureFilename: a PNG file (.png) for a figure of the measured and the fitted image side by side, as they are and without the smooth background; those of the second and later candidates get _2, _3 and so on before the extension. Nothing is saved if no orientation is found, and files left from an earlier call are not deleted: see FigurePaths. The fitted image includes the smooth background of the measured one and is not the image of SimulatePattern(). " +
            "voltageKv and the arguments after it can be omitted: 20, -70, 90, False, True, the whole image and no figure. " +
            "Returns an object with Status (\"found\", \"ambiguous\" or \"not_found\"), Warning (codes; empty if there is none) and Candidates (best first; empty if not found). Each candidate has Rotation (nine elements from crystal to specimen frame, in the order of Dir.SetRotationMatrix), Rmse (gray levels), Correlation, " +
            "PatternCenterX, PatternCenterY and DistanceInMM (refined, in the units of the arguments), and DetectorX, DetectorY and DetectorZ (mm, the detector center in the EBSD window). PatternWidth and PatternHeight are the pixels of the image, FigurePaths the saved figures in the order of the candidates. " +
            "A wrong phase, tilt or flip can go unnoticed even if Status is \"found\". Atoms without a temperature factor are calculated with B = 0.5 angstrom^2. " +
            "If the crystal, the voltage or the sample tilt differs from the previous call, the master pattern is calculated first (one or two minutes). Only the latest one is kept (about 1 GB of memory), so put a loop over phases outside a loop over images.",
            "string filename, double pixelSizeInMM, double patternCenterX, double patternCenterY, double distanceInMM, double voltageKv, double sampleTiltDeg, double detectorTiltDeg, bool flipLeftRight, bool refineDetector, double maskRadius, double maskColumn, double maskRow, string figureFilename")]
        public FitResult FitOrientation(string filename, double pixelSizeInMM, double patternCenterX, double patternCenterY, double distanceInMM,
            double voltageKv = 20, double sampleTiltDeg = -70, double detectorTiltDeg = 90, bool flipLeftRight = false, bool refineDetector = true,
            double maskRadius = 0, double maskColumn = double.NaN, double maskRow = double.NaN, string figureFilename = "") => Execute(() =>
        {
            void check(bool ok, string message) => Check(nameof(FitOrientation), ok, message);
            figureFilename ??= ""; // マクロの None
            CheckConditions(nameof(FitOrientation), pixelSizeInMM, patternCenterX, patternCenterY, distanceInMM, voltageKv, sampleTiltDeg, detectorTiltDeg);
            check(maskRadius is >= 0 and <= 10000, "maskRadius must be from 0 (the whole image) to 10000 (pixels).");
            check(maskRadius > 0 || double.IsNaN(maskColumn) && double.IsNaN(maskRow), "maskColumn and maskRow need maskRadius.");
            check(figureFilename == "" || figureFilename.EndsWith(".png", StringComparison.OrdinalIgnoreCase), "figureFilename must end with .png.");

            var name = System.IO.Path.GetFileName(filename);
            double[] image;
            int width, height;
            check(new System.IO.FileInfo(filename).Length <= EbsdMeasuredPattern.MaxBytes, $"{name}: the file is larger than {EbsdMeasuredPattern.MaxBytes >> 20} MB.");
            try { (image, width, height) = EbsdMeasuredPattern.Decode(System.IO.File.ReadAllBytes(filename)); }
            catch (EbsdImageException e) { throw new ArgumentException($"FitOrientation: {name}: {e.Message} {e.Suggestion}".TrimEnd(), e); }
            var valid = maskRadius == 0 ? null : EbsdMeasuredPattern.Circle(width, height, double.IsNaN(maskColumn) ? (width - 1) / 2.0 : maskColumn, double.IsNaN(maskRow) ? (height - 1) / 2.0 : maskRow, maskRadius);
            check(maskRadius == 0 || valid != null, $"{name}: less than a tenth of the image lies inside the circle.");
            if (figureFilename != "")
            {
                figureFilename = System.IO.Path.GetFullPath(figureFilename); // 計算の間にファイルのダイアログを使うと、今のフォルダが変わりうる
                var (figure, measured) = (figureFilename[..^4], System.IO.Path.GetFullPath(filename));
                check(!measured.StartsWith(figure, StringComparison.OrdinalIgnoreCase) || !System.Text.RegularExpressions.Regex.IsMatch(measured[figure.Length..], @"^(_\d+)?\.png$", System.Text.RegularExpressions.RegexOptions.IgnoreCase),
                    "the figure would overwrite the measured image. Use another figureFilename.");
                check(System.IO.Directory.Exists(System.IO.Path.GetDirectoryName(figure)), $"the folder of {figureFilename} does not exist."); // 長い計算の前に止める
            }
            var detector = Geometry(pixelSizeInMM, patternCenterX, patternCenterY, distanceInMM, width, height, sampleTiltDeg, detectorTiltDeg, flipLeftRight);

            EbsdOrientationFit fit;
            byte[][] figures;
            try
            {
                (fit, figures) = Calculate(nameof(FitOrientation), voltageKv, sampleTiltDeg, (simulation, crystal, token, progress) =>
                {
                    var f = EbsdOrientationFit.Run(simulation, crystal, image, valid, refineDetector, token, progress, detector);
                    if (figureFilename == "" || f.Status == EbsdOrientationFitStatus.NotFound) return (f, Array.Empty<byte[]>());
                    var title = Invariant($"{crystal.Name?.Trim()}  {voltageKv:0.###} kV  sample tilt {sampleTiltDeg:0.###}°");
                    return (f, f.Candidates.Select((x, i) => Mcp.EbsdFitCalculation.Comparison(f, image, i, f.Residual.Fitted(f.Simulated(x)), title)).ToArray());
                });
            }
            catch (ArgumentException e) when (e.ParamName is "measured" or "valid")
            {
                throw new ArgumentException($"FitOrientation: {name}: the image is uniform, or too few of its pixels can be used. Check the pattern center, the distance, the tilts and the circle.", e);
            }
            string[] paths = [.. figures.Select((_, i) => i == 0 ? figureFilename : $"{figureFilename[..^4]}_{i + 1}{figureFilename[^4..]}")];
            for (int i = 0; i < paths.Length; i++) System.IO.File.WriteAllBytes(paths[i], figures[i]);

            if (fit.Status == EbsdOrientationFitStatus.NotFound) return new FitResult("not_found", string.Join("; ", EbsdMeasuredPattern.Warnings(fit, image)), [], width, height, paths);
            return new FitResult(fit.Status == EbsdOrientationFitStatus.Found ? "found" : "ambiguous", string.Join("; ", EbsdMeasuredPattern.Warnings(fit, image)), [.. fit.Candidates.Select(c =>
            {
                var (x, y, distance) = EbsdMeasuredPattern.PatternCenter(c.Detector);
                return new Candidate(c.Rotation.ToArrayRowMajorOrder(), c.Residual.Rmse, c.Residual.Correlation, x, y, distance, c.Detector.DetX, c.Detector.DetY, c.Detector.DetZ);
            })], width, height, paths);
        });
    }
    #endregion

}
