#region using
using Crystallography.OpenGL;
using IronPython.Hosting;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Linq.Expressions;//260415Cl 追加: Registry() 内の rw() ローカル関数のため
using System.Net;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Col4 = OpenTK.Mathematics.Color4;
using Vec3 = OpenTK.Mathematics.Vector3d;
#endregion

namespace ReciPro;

public partial class FormMain : FormBase
{
    #region LibraryImport
    // 261111Cl 変更: [DllImport] (実行時に IL スタブを生成) を [LibraryImport] (コンパイル時にソース生成) へ。シグネチャ・呼ぶ関数は同じ
    //[DllImport("user32")] // 261111Cl 変更前
    //private static extern short GetAsyncKeyState(int nVirtKey);
    //[LibraryImport("user32")] // 261231Cl 変更前: Shortcuts.cs へ移した
    //private static partial short GetAsyncKeyState(int nVirtKey);
    #endregion

    #region クリップボード監視

    private IntPtr NextHandle;
    private const int WM_DRAWCLIPBOARD = 0x0308;
    private const int WM_CHANGECBCHAIN = 0x030D;

    //[DllImport("user32")] // 261111Cl 変更前
    //private static extern IntPtr SetClipboardViewer(IntPtr hWndNewViewer);
    [LibraryImport("user32")] // 261111Cl 変更
    private static partial IntPtr SetClipboardViewer(IntPtr hWndNewViewer);

    //[DllImport("user32")] // 261111Cl 変更前
    //private static extern bool ChangeClipboardChain(IntPtr hWndRemove, IntPtr hWndNewNext);
    [LibraryImport("user32")] // 261111Cl 変更: bool は DllImport の既定と同じ 4 バイトの BOOL
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool ChangeClipboardChain(IntPtr hWndRemove, IntPtr hWndNewNext);

    //[DllImport("user32", CharSet = CharSet.Auto)] // 261111Cl 変更前
    //private extern static int SendMessage(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam);
    [LibraryImport("user32", EntryPoint = "SendMessageW")] // 261111Cl 変更: CharSet.Auto (Windows では Unicode) が選んでいた W 版を明示 (LibraryImport は A/W を探さない)
    private static partial int SendMessage(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam);

    protected override void WndProc(ref System.Windows.Forms.Message msg)
    {
        switch (msg.Msg)
        {
            case WM_DRAWCLIPBOARD:
                //260717Cl 変更: Clipboard.GetDataObject() の二重呼び出しを一次受け (null 応答にも防御)
                if (Clipboard.GetDataObject() is { } dataObj && dataObj.GetDataPresent(typeof(byte[])))
                {
                    var bytes = (byte[])dataObj.GetData(typeof(byte[]));
                    //if (bytes[0] == Crystal2.ID) // 261105Cl 変更前
                    // 261105Cl 変更 (監査 #23): 自分が「他のソフトへ送る」で置いた内容は受け取らない (以前は編集中の結晶を、送信用に削った複製で置き換えていた)。空の配列も無視
                    if (bytes is { Length: > 0 } && bytes[0] == Crystal2.ID && !(CrystalControl.LastSentToClipboard is { } sent && bytes.AsSpan().SequenceEqual(sent)))
                    {
                        var c2 = Crystal2.Deserialize(bytes[1..]);
                        //crystalControl.Crystal = Crystal2.GetCrystal(c2); // 261125Cl 変更前
                        // 261125Cl 変更 (codex2 の 11-25 の議論 観点 C §1-7): 読めなかったとき (版の違う姉妹アプリ・壊れたデータ) は null を代入して今の結晶を空にしていた。
                        //  今の結晶はそのままにし、状態欄に知らせる
                        Crystal received = null;
                        try { received = Crystal2.GetCrystal(c2); } catch { received = null; }
                        //if (received != null) // 261230Cl 変更前 (3 行)
                        //    crystalControl.Crystal = received;
                        //else
                        // 261230Cl 変更: 画面に反映する途中の例外 (この版の表に無い散乱因子の番号を持つ原子など) も受ける。以前は内部の結晶だけが替わったままになり、
                        //  下の、次のアプリへの知らせも止まっていた。元の結晶に戻し、読めなかったときと同じく状態欄に知らせる
                        var current = crystalControl.Crystal;
                        if (received != null)
                            try { crystalControl.Crystal = received; }
                            catch
                            {
                                received = null;
                                try { crystalControl.Crystal = current; } catch { }
                            }
                        if (received == null)
                            toolStripStatusLabel.Text = "Could not read the crystal sent from another application (a different version?). The current crystal is unchanged.";
                    }
                }

                if (NextHandle != IntPtr.Zero)
                    SendMessage(NextHandle, msg.Msg, msg.WParam, msg.LParam);
                break;

            case WM_CHANGECBCHAIN:
                if (msg.WParam == NextHandle)
                    NextHandle = msg.LParam;
                else if (NextHandle != IntPtr.Zero)
                    SendMessage(NextHandle, msg.Msg, msg.WParam, msg.LParam);
                break;
        }
        base.WndProc(ref msg);
    }

    #endregion クリップボード監視

    #region プロパティ、フィールド、イベントハンドラ

    /// <summary>VisualStudioデザイナーの編集の時はTrue</summary>
    public new bool DesignMode
    {
        get
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return true;
            Control ctrl = this;
            while (ctrl != null)
            {
                if (ctrl.Site != null && ctrl.Site.DesignMode)
                    return true;
                ctrl = ctrl.Parent;
            }
            return false;
        }
    }

    public FormStructureViewer FormStructureViewer;
    public FormDiffractionSimulator FormDiffractionSimulator;
    public FormStereonet FormStereonet;
    public FormSpotIDv1 FormSpotIDv1;
    public FormSpotIDV2 FormSpotIDv2;
    //260801Cl 削除: 電卓は ReciPro から廃止 (旧: public FormCalculator FormCalculator;)
    public FormPolycrystallineDiffractionSimulator FormPolycrystallineDiffractionSimulator;
    public FormRotationMatrix FormRotation;
    public FormImageSimulator FormImageSimulator;
    public FormCrystalDatabase FormCrystalDatabase;
    public FormMovie FormMovie;
    public FormTrajectory FormTrajectory;
    private Macro macro;
    public FormMacro FormMacro;
    public FormEBSD FormEBSD;

    private Crystallography.Controls.CommonDialog commonDialog;
    private GLControlAlpha glControlAxes;
    public bool DisableOpenGL
    {
        get => disableOpneGLToolStripMenuItem != null && disableOpneGLToolStripMenuItem.Checked;
        set => disableOpneGLToolStripMenuItem.Checked = value;
    }
    // 261105Cl 追加: Ctrl 押下起動・環境変数 CRYSTALLOGRAPHY_DISABLE_OPENGL による「今回の起動だけ」の OpenGL 無効化。
    //  メニューのチェック (DisableOpenGL = ユーザーが保存した設定、要再起動) には触らないので、終了時の Registry(Write) で
    //  保存されることも、Load 末尾の再読込 Registry(Read) でチェックが戻されることもない
    private bool disableOpenGLThisLaunch = false;
    public bool DisableTextRendering
    {
        get => toolStripMenuItemDisableTextRendering != null && toolStripMenuItemDisableTextRendering.Checked;
        set => toolStripMenuItemDisableTextRendering.Checked = value;
    }

    public bool DisableNative
    {
        get => toolStripMenuItemDisableNative != null && toolStripMenuItemDisableNative.Checked;
        set => toolStripMenuItemDisableNative.Checked = value;
    }

    // 260723Cl 追加: 外部マクロ命令の Named Pipe リスナー (MacroPipeListener.cs)。既定 OFF・レジストリ永続化
    private MacroPipeListener macroPipeListener;
    // Load 中の Registry(Read) による Checked 復元で CheckedChanged が発火しても開始しないためのガード (Load 末尾で許可)
    private bool macroPipeListenerStartAllowed = false;
    public bool MacroPipeListenerEnabled
    {
        get => toolStripMenuItemMacroPipeListener != null && toolStripMenuItemMacroPipeListener.Checked;
        set => toolStripMenuItemMacroPipeListener.Checked = value;
    }
    //260405Cl 追加
    //260711Cl 廃止 (作者仕様): 「Use MKL」トグル → 「Download MKL」化に伴い、チェック状態という概念自体を廃止
    //(DL 済み = 使う意思。provider は Program.cs の MathNetProviderManager.Initialize が一元管理)
    //public bool UseMKL
    //{
    //    get => toolStripMenuItemUseMKL != null && toolStripMenuItemUseMKL.Checked;
    //    set => toolStripMenuItemUseMKL.Checked = value;
    //}

    // 260428Cl 追加: ダークモード切替。Application.SetColorMode は Application.Run より前に呼ぶ必要があるため、
    // 永続化は Program.ReadDarkMode/WriteDarkMode (DWORD レジストリ) 側で行う。Reg.RW 経路は使わない。
    public bool DarkMode
    {
        get => toolStripMenuItemDarkMode != null && toolStripMenuItemDarkMode.Checked;
        set => toolStripMenuItemDarkMode.Checked = value;
    }
    
    // 4 指数 (Miller-Bravais) 表記を有効にするかどうか。レジストリに保存。
    // 実際の表示切替は MillerBravaisActive で「UseMillerBravais && 晶系が4指数可」を判定してから行う。 // (260426Ch) 名称 typo 修正
    public bool UseMillerBravais
    {
        get => toolStripMenuItemUseMillerBravais != null && toolStripMenuItemUseMillerBravais.Checked;
        set => toolStripMenuItemUseMillerBravais.Checked = value;
    }

    // 260613Cl 追加: 動力学計算でイオン散乱因子 (Peng IonFull) を使うか。OFF(既定)=中性原子 IAM。レジストリに保存。
    // 切替は BetheMethod.ElasticIonModel (static, 全結晶共有) を Neutral⇔IonFull に変える。詳細は ElasticIonModel enum。
    public bool UseIonicScattering
    {
        get => toolStripMenuItemIonicScattering != null && toolStripMenuItemIonicScattering.Checked;
        set => toolStripMenuItemIonicScattering.Checked = value;
    }

    // 261201Cl 追加 (B1): SAED・HRTEM・歳差 (PED) の吸収に、異方性の原子の変位テンソルをそのまま使うか。ON(既定) = Tensor、OFF = 従来 (反射の方向の B)。レジストリに保存。
    public bool UseTensorAbsorption
    {
        get => toolStripMenuItemTensorAbsorption == null || toolStripMenuItemTensorAbsorption.Checked;
        set => toolStripMenuItemTensorAbsorption.Checked = value;
    }

    /// <summary>UseMillerBravais が有効かつ現在結晶が 4 指数対応の場合のみ true</summary>
    // 260607Cl: 起動時の Registry(Read) で UseMillerBravais が復元されると結晶ロード前に
    // CheckedChanged → UpdatePlaneIndices が走り、Crystal が null で NRE になっていた。null ガードを追加。
    public bool MillerBravaisActive => UseMillerBravais && Crystal != null && Crystal.MillerBravaisCapable;

    //260421Cl 追加: 面 (hkl) を 3 指数 / 4 指数どちらで表示するかを useMB で切替えるヘルパー。
    public static string PlaneString(int h, int k, int l, bool useMB, string sep = " ")
        => useMB ? $"{h}{sep}{k}{sep}{-(h + k)}{sep}{l}" : $"{h}{sep}{k}{sep}{l}";
    //260618Cl 変更: 二値 (非en→Japanese) から「ja のみ Japanese・他は English fallback」へ (多言語化 §11.4 step5)。
    //  旧式だと新言語 (de/fr/…) で Macro サンプル等が日本語側へ落ちてしまうため、英語をフォールバックにする。
    //旧: public static Languages Language => Thread.CurrentThread.CurrentUICulture.Name == "en" ? Languages.English : Languages.Japanese;
    public static Languages Language => Thread.CurrentThread.CurrentUICulture.Name == "ja" ? Languages.Japanese : Languages.English;
    // 260519Cl 変更: NumericUpDown → NumericBox に伴い RadianValue で簡略化
    public double Phi { get => numericBoxEulerPhi.RadianValue; set => numericBoxEulerPhi.RadianValue = value; }
    public double Theta { get => numericBoxEulerTheta.RadianValue; set => numericBoxEulerTheta.RadianValue = value; }
    public double Psi { get => numericBoxEulerPsi.RadianValue; set => numericBoxEulerPsi.RadianValue = value; }

    /// <summary>261125Cl 追加: 起動時に default.xml を読めず初期リストを表示しているか (このときは終了時に原本を上書きしない)</summary>
    private bool defaultCrystalListUnreadable = false;

    /// <summary>261220Cl 追加: 利用者が保存した結晶リスト (default.xml) があるのに読めず、初期リストを出している。AI から頼まれたマクロ (Mcp/SavedMacroTools.cs) は、このとき実行しない
    /// (まだ保存したリストがない最初の起動では false)</summary>
    internal bool UserCrystalListUnreadable { get; private set; }

    public static string UserAppDataPath => new DirectoryInfo(Application.UserAppDataPath).Parent.FullName + @"\";

    //260717Cl 修正: setter が value ではなく Crystal (getter) を自己代入していた
    public Crystal Crystal { get => crystalControl.Crystal; set => crystalControl.Crystal = value; }

    public Crystal[] Crystals
    {
        get
        {
            if (listBox.SelectedItems.Count == 1)
                return [Crystal];
            else
            {
                var crystals = listBox.SelectedItems.Cast<Crystal>().ToArray();
                for (int i = 0; i < crystals.Length; i++)
                    //if (crystals[i] == (Crystal)listBox.SelectedItem) // 261105Cl 変更前
                    // 261105Cl 変更 (監査 A17): 同じオブジェクトだけを編集中の結晶に置き換える。== は Crystal.Equals (内容の比較) なので、
                    // 内容が同じ結晶を複数選ぶと全部が編集中の結晶 (同じオブジェクト) に置き換わっていた
                    if (ReferenceEquals(crystals[i], listBox.SelectedItem))
                        crystals[i] = Crystal;
                return crystals;
            }
        }
    }
    public bool SkipProgressEvent { get; set; } = false;
    private readonly IProgress<(long, long, long, string)> ip;
    public bool YusaGonioMode { get; set; }

    private readonly Stopwatch sw = new();
    /// <summary>260801Cl 追加: ダウンロード進捗 (MSI 自動更新 / MKL) の経過時間専用。
    /// 起動時間計測用の sw を使い回すと、ダウンロード中に走った別処理の Stop/Reset で残り時間表示が壊れる。</summary>
    private readonly Stopwatch swDownload = new();
    public bool SkipDrawing { get; set; } = false;

    public string CurrentZoneAxis { get; set; } = "";

    // public int SelectedCrystalIndex { get => listBox.SelectedIndex; set => listBox.SelectedIndex = value; } // 261231Cl 変更前
    // 261231Cl 変更: 複数選択のとき (回折シミュレータなどを開いている間) は SelectedIndex への代入が選択を足すだけで、先頭の選択行の結晶が表示され続ける。ほかの選択を外してから選ぶ
    public int SelectedCrystalIndex
    {
        get => listBox.SelectedIndex;
        set
        {
            if (listBox.SelectionMode != SelectionMode.One && value < listBox.Items.Count && (listBox.SelectedIndex != value || listBox.SelectedIndices.Count > 1))
                listBox.ClearSelected();
            listBox.SelectedIndex = value;
        }
    }
    // 260415Cl 追加 結晶リストの全件数 (listBox.Items.Count の公開ラッパー)。マクロ API の CrystalList.Count から使用。
    public int CrystalCount => listBox.Items.Count;

    #endregion

    #region コンストラクト、ロード

    public FormMain()
    {
        //カルチャーを決めるため、レジストリ読込 (InitializeComponentの前に読み込む)
        if (!DesignMode)
            Registry(Reg.Mode.Read);

        //260522Cl 追加: --capture で言語を強制指定された場合はレジストリ値より優先する (スクショ一括取得用)
        if (GuiCapture.ForcedUICulture != null)
            Thread.CurrentThread.CurrentUICulture = GuiCapture.ForcedUICulture;

        InitializeComponent();
        HelpPage = "0-main-window"; //260529Cl 追加

        //260529Cl 追加: F1 オンラインヘルプの URL 解決ロジックを登録 (起動時に 1 回)。
        //Controls 側フォームは ReciPro 固有の URL を知らないため、ここで一括して組み立てる。
        //260622Cl 変更: F1 ヘルプ URL を SupportedCultures.HelpCulture 駆動に (旧: ja/en 二値判定)。
        //  Pages マニュアルは mkdocs-static-i18n で英語(en)をサイトルート (/ReciPro/) へ、他言語を /ReciPro/<lang>/ へ出す。
        //  HelpCulture の値そのものが「そのマニュアルが整備済みか」を表す (未整備言語は "en" のまま英語マニュアルへ)。
        //FormBase.HelpUrlResolver = f =>
        //    string.IsNullOrEmpty(f.HelpPage) ? HelpBaseUrl() : $"{HelpBaseUrl()}{f.HelpPage}/"; // 261105Cl 変更前
        // 261105Cl 変更: 化学組成フォームは CrystalControl が初めて使う時に作る (破棄されたら作り直す) ので、下の FormSymmetryInformation の
        // ように HelpPage を入れておけない。型で主画面の頁の節 (0-main-window.md の {#chemical-composition}、11 言語で同じ id) へ向ける
        ShortcutRouter.Commands = Shortcuts.Create(this); // 261231Cl 追加: キー操作の一覧

        FormBase.HelpUrlResolver = f =>
            string.IsNullOrEmpty(f.HelpPage) ? (f is FormChemicalComposition ? $"{HelpBaseUrl()}0-main-window/#chemical-composition" : HelpBaseUrl())
            : $"{HelpBaseUrl()}{f.HelpPage}/";
        //260529Cl 旧コード (コメントアウト保存):
        //FormBase.HelpUrlResolver = f =>
        //{
        //    var lang = Thread.CurrentThread.CurrentUICulture.Name == "ja" ? "ja" : "en";
        //    return string.IsNullOrEmpty(f.HelpPage)
        //        ? (lang == "ja" ? "https://seto77.github.io/ReciPro/ja/" : "https://seto77.github.io/ReciPro/")
        //        : $"https://seto77.github.io/ReciPro/{lang}/{f.HelpPage}/";
        //};

        //260529Cl 追加: Crystallography.Controls 側 (CrystalControl 内) で生成される子フォームの
        //HelpPage は ReciPro からインスタンスに触れるここで設定する。
        crystalControl.FormSymmetryInformation.HelpPage = "2-symmetry-information";
        // 260623Cl: HelpPage スラッグを実ページ名へ修正。"3-scattering-factor" は存在せず (実ページは 3-beam-interaction)、
        //   ja のみ redirect_maps、en も /en/ stub だけで HelpBaseUrl() のルート URL は 404 だった。HelpCulture flip で
        //   9 言語に 404 が波及するため根本修正 (redirect 増設より実スラッグに合わせる)。
        //crystalControl.FormBeamInteraction.HelpPage = "3-scattering-factor"; // 旧 (260529Cl): 実ページと不一致
        crystalControl.FormBeamInteraction.HelpPage = "3-beam-interaction";

        //260413Cl DPI スケーリング補正 (ListBox.ColumnWidth は自動スケール対象外)
        listBox.ColumnWidth = (int)(listBox.ColumnWidth * DeviceDpi / 96.0);

        toolStripMenuItemDisableNative.Enabled = NativeWrapper.Enabled;
        if (!NativeWrapper.Enabled)
        {
            toolStripMenuItemDisableNative.Checked = true;
            if (!string.IsNullOrWhiteSpace(NativeWrapper.LastLoadError))
                toolStripMenuItemDisableNative.ToolTipText = NativeWrapper.LastLoadError;
        }

        //260611Cl 追加: ARM64 には MKL ネイティブが存在しない (x86/x64 専用、ダウンロード先 nupkg も x64 固定) ため
        //Use MKL メニューを非表示にする。
        //260711Cl 変更 (作者仕様): 「Download MKL」化に伴い、ダウンロード済み環境でもメニューを非表示にする
        //(provider は Program.cs 起動時の MathNetProviderManager.Initialize が一元管理し、大 bLen の STEM で自動使用)
        //260712Cl 変更 (codex 指摘): 判定を「ファイル存在」でなく「実ロード成功 (MklActive)」に変更。
        //DLL が存在してもロードに失敗した環境ではメニューを残し、再ダウンロード (修復) の導線とする
        //if (RuntimeInformation.ProcessArchitecture == Architecture.Arm64 || MklFilesExist()) //260712Cl 変更前
        // 261203Cl 廃止: Download MKL のメニューごと無くした (MKL の provider の廃止。Crystallography の MathNetProviderManager を参照)
        //if (RuntimeInformation.ProcessArchitecture == Architecture.Arm64 || MathNetProviderManager.MklActive || MathNetProviderManager.MklDisabledByEnvironment)
        //    toolStripMenuItemUseMKL.Visible = false;


        if (DesignMode)
            return;

        //MainWindowの場所を読み込むため (InitializeComponentの後に読み込む)
        //260711Cl: MKL 関連の初期化はここから撤去済み (provider は Program.cs の MathNetProviderManager.Initialize が一元管理)
        Registry(Reg.Mode.Read); //260524Cl: 強制カルチャ (--capture) の再適用は Registry() 内に集約済み (全 Read 呼び出しを一括カバー)

        sw.Restart();

        ip = new Progress<(long, long, long, string)>(reportProgress);

        //SetStyle(ResizeRedraw/DoubleBuffer/UserPaint/AllPaintingInWmPaint) は 20250804 にコメントアウトの後、削除 (浜根氏の問題に対処)
    }

    private void FormMain_Load(object sender, EventArgs e)
    {
        if (DesignMode) return;
        Application.Idle += lockCrystalEditingDuringEbsdBuild; // 261124Cl 追加 (作者の決定 2026-11-24、codex2 査読 C1-07)

        //260602Cl 追加: Portable ZIP 版は実行フォルダに README-PORTABLE.txt を同梱する (MSI 版には無い)。
        //         この場合 MSI ベースの自動更新は成り立たないため「Check Updates」メニューを隠す。
        //260805Cl 変更: メニューを隠すのをやめる。portable でも更新チェックは行い、新版があれば最新リリースページを
        //         ブラウザで開く (checkUpdatesToolStripMenuItem_Click / ProgramUpdates.Check の portable 引数参照)。
        //旧: if (File.Exists(Path.Combine(AppContext.BaseDirectory, "README-PORTABLE.txt")))
        //        checkUpdatesToolStripMenuItem.Visible = false;

        Crystallography.Controls.FormCaptureGUI.InstallShortcutFilter(); // 260323Cl 追加: Ctrl+Shift+Alt+C ショートカット

        // 260617Cl 変更 / 260618Cl: 二値 ja/en 判定から SupportedCultures 駆動へ。言語メニュー項目を
        //   Designer 固定でなく PopulateLanguageMenu で動的生成し、その後に現在カルチャのチェックを付ける
        //   (多言語化 §11.4 step6: 言語を増やすときは SupportedCultures.cs で Released=true にするだけ)。
        // 旧: englishToolStripMenuItem.Checked = ...Name != "ja"; japaneseToolStripMenuItem.Checked = ...Name == "ja";
        PopulateLanguageMenu(); // 260618Cl 追加
        UpdateLanguageMenuChecks(Crystallography.SupportedCultures.Current.Name);

        // 260428Cl 追加: ダークモード設定の復元 (CheckedChanged で書込が走らないようハンドラを一旦外す)。
        toolStripMenuItemDarkMode.CheckedChanged -= toolStripMenuItemDarkMode_CheckedChanged;
        toolStripMenuItemDarkMode.Checked = Program.ReadDarkMode();
        toolStripMenuItemDarkMode.CheckedChanged += toolStripMenuItemDarkMode_CheckedChanged;

        commonDialog = new Crystallography.Controls.CommonDialog
        {
            Owner = this,
            DialogMode = Crystallography.Controls.CommonDialog.DialogModeEnum.Initialize,
            Software = Version.Software,
            VersionAndDate = Version.VersionAndDate,
            Author = Version.Author,
            History = Version.History,
            Hint = Version.Hint,
            // 261004Cl 追加: Help › License の窓で、MIT の本文の前に同梱の Temari の表 (CC BY 4.0) の帰属の案内を出す
            LicenseNote = "The bundled Temari data tables (inner-shell ionization form factors and atomic scattering factors) are not covered by ReciPro's MIT licence: they are repacked forms of datasets published separately under CC BY 4.0, and their full attribution is listed in THIRD-PARTY-NOTICES.md (https://github.com/seto77/ReciPro/blob/master/THIRD-PARTY-NOTICES.md).",
            // 260519Cl 変更: 高 DPI で 600px が物理ピクセル扱いとなり日本語版で特に狭く見えていたため LogicalToDeviceUnits で論理→物理変換
            Width = LogicalToDeviceUnits(600),
            Location = new Point(this.Location.X, this.Location.Y)
        };

        commonDialog.Show();

        commonDialog.Progress = ("Now Loading...Initializing OpenGL.", 0.1);

        //OpenGLがDisableかどうかを決めるためレジストリ読込
        Registry(Reg.Mode.Read);
        //260801Cl 変更: Ctrl 押下起動による OpenGL 無効化をレジストリへ書かないようにした (今回の起動限りの緊急回避手段にする)。
        //旧実装は Registry(Reg.Mode.Write) で永続化していたため、誤って Ctrl を押しながら起動すると次回以降も 3D が無効のままになり、
        //Option メニューの Disable OpenGL を手で外すまで復帰しなかった (この挙動はメニューにもマニュアルにも案内が無い)。
        //下の環境変数 CRYSTALLOGRAPHY_DISABLE_OPENGL も永続化しない方針なので、これで両者が揃う。
        //旧: if ((ModifierKeys & Keys.Control) == Keys.Control) { DisableOpenGL = true; Registry(Reg.Mode.Write); }
        // 261105Cl 変更: 260801Cl の後もメニューのチェック (DisableOpenGL) を立てていたので、終了時の Registry(Write) がそれを保存していた
        //  (レジストリに値が無い初回起動などで次回以降も無効のまま)。逆に値がある場合は Load 末尾の Registry(Read) がチェックを戻し、
        //  3D 系ボタン (構造ビューア・回転) が無効化されなかった。メニューには触らず、今回の起動だけのフラグで扱う。
        if ((ModifierKeys & Keys.Control) == Keys.Control)//Controlキーが押されていた場合は強制的にOpenGLをDisableに。
            //DisableOpenGL = true; // 261105Cl 変更前
            disableOpenGLThisLaunch = true; // 261105Cl
        // 260612Cl 追加: CI の GUI 起動 smoke (attach-arm64-experimental.yml) 用に、環境変数でも 3D を無効化
        // できるようにする。GPU 無しの hosted runner では GL コンテキスト作成が WndProc 内で失敗して
        // ThreadExceptionDialog ("Microsoft .NET") がモーダル表示され、起動がブロックするため (run 27383602242)。
        // 変数名は GLControlAlpha の静的初期化スキップ (本丸のガード、同名変数を参照) と共通。
        // Ctrl キー強制と違い一時的な診断用なのでレジストリには保存しない
        if (Environment.GetEnvironmentVariable("CRYSTALLOGRAPHY_DISABLE_OPENGL") == "1")
            //DisableOpenGL = true; // 261105Cl 変更前
            disableOpenGLThisLaunch = true; // 261105Cl
        // 261209Cl 追加 (issue #75): 旧はメニューの「OpenGLによる全てのレンダリングを無効化」・Ctrl 起動が、主画面の軸表示と構造ビューア・回転のボタンにしか効かず、
        //  回折シミュレータ・EBSD・ステレオネットなどは GL の部品を作り続けていた (GLControlAlpha.DisablingOpenGL が立たない)。
        //  次の行が GLControlAlpha に最初に触れる所 (静的初期化が GL のコンテキストを作って版を調べる) なので、その前にスイッチで渡し、判定ごと飛ばす
        if (disableOpneGLToolStripMenuItem.Checked || disableOpenGLThisLaunch)
            AppContext.SetSwitch(GLControlAlpha.DisableOpenGLSwitch, true);
        GLControlAlpha.DisableTextRendering = DisableTextRendering;

        // 261209Cl 追加 (issue #75、作者の決定「段階の記録＋自動の切り替え」): 高品質の透明描画 (PPLL・DDP) の準備中にプロセスが消えたら、次の起動でその方式を止める。
        //  印のファイルは UserAppDataPath に置く (GLCrashGuard.*.txt)。止めた記録はドライバの版ごとで、ドライバが変われば試し直す
        // GLControlAlpha.CrashGuardDirectory = UserAppDataPath; // 261220Cl 変更前
        // 261220Cl 変更: MCP のマクロの起動では、止めた方式の記録だけを写して読み、印は仕事のフォルダーに置く (時間切れ・取消で止めたときに、利用者の次の起動で「途中で終了しました」と出さない)
        if (Program.McpMacroDirectory != null)
            try { File.Copy(UserAppDataPath + "GLCrashGuard.blocked.txt", Path.Combine(Program.McpMacroDirectory, "GLCrashGuard.blocked.txt"), true); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { } // 無いのが普通
        GLControlAlpha.CrashGuardDirectory = Program.McpMacroDirectory ?? UserAppDataPath;
        //  マクロ (/m・/x) や撮影 (--capture など) の無人の起動では、知らせの窓で止めない (止める記録はそのまま残る)
        if (GLControlAlpha.CrashGuardTrippedStage != null
            // && !Environment.GetCommandLineArgs().Any(a => a is "/m" or "/x" || a.StartsWith("--capture") || a == "--diagnose")) // 261220Cl 変更前
            && !Environment.GetCommandLineArgs().Any(a => a is "/m" or "/x" or Program.McpMacroArg || a.StartsWith("--capture") || a == "--diagnose")) // 261220Cl 変更
            MessageBox.Show(Crystallography.Localization.Loc(
                en: "The previous ReciPro session ended while preparing high-quality transparency rendering with OpenGL. On this PC, that rendering mode is no longer used and the approximate mode (Z sorting) is used instead. It will be tried again after the graphics driver is updated.",
                ja: "前回の ReciPro は、OpenGL による高品質な透明描画を準備している途中で終了しました。この PC では、その描画方式を使わず、近似の方式 (Z ソート) で描きます。グラフィックスのドライバーを更新すると、もう一度試します。",
                de: "Die vorige ReciPro-Sitzung wurde beendet, während die hochwertige Transparenzdarstellung mit OpenGL vorbereitet wurde. Auf diesem PC wird dieser Darstellungsmodus nicht mehr verwendet, stattdessen der Näherungsmodus (Z-Sortierung). Nach einer Aktualisierung des Grafiktreibers wird er erneut versucht.",
                fr: "La session précédente de ReciPro s'est terminée pendant la préparation du rendu de transparence haute qualité avec OpenGL. Sur ce PC, ce mode de rendu n'est plus utilisé ; le mode approximatif (tri en Z) est utilisé à la place. Il sera de nouveau essayé après la mise à jour du pilote graphique.",
                es: "La sesión anterior de ReciPro terminó mientras se preparaba el renderizado de transparencia de alta calidad con OpenGL. En este PC ya no se usa ese modo de renderizado y se usa el modo aproximado (ordenación en Z). Se volverá a probar después de actualizar el controlador gráfico.",
                pt: "A sessão anterior do ReciPro terminou enquanto preparava a renderização de transparência de alta qualidade com OpenGL. Neste PC, esse modo de renderização não é mais usado; em vez dele, usa-se o modo aproximado (ordenação em Z). Ele será testado novamente depois que o driver gráfico for atualizado.",
                it: "La sessione precedente di ReciPro si è chiusa durante la preparazione del rendering della trasparenza ad alta qualità con OpenGL. Su questo PC quella modalità di rendering non viene più usata e si usa invece la modalità approssimata (ordinamento in Z). Verrà provata di nuovo dopo l'aggiornamento del driver grafico.",
                ru: "Предыдущий сеанс ReciPro завершился во время подготовки высококачественной отрисовки прозрачности с OpenGL. На этом ПК этот режим отрисовки больше не используется; вместо него используется приближённый режим (сортировка по Z). Он будет снова опробован после обновления графического драйвера.",
                zhHans: "上次的 ReciPro 在准备 OpenGL 高质量透明渲染时结束。此电脑上将不再使用该渲染方式，改用近似方式（Z 排序）。更新显卡驱动程序后会再次尝试。",
                zhHant: "上次的 ReciPro 在準備 OpenGL 高品質透明算繪時結束。此電腦上將不再使用該算繪方式，改用近似方式（Z 排序）。更新顯示卡驅動程式後會再次嘗試。",
                ko: "이전 ReciPro 세션이 OpenGL 고품질 투명 렌더링을 준비하는 중에 종료되었습니다. 이 PC에서는 해당 렌더링 방식을 사용하지 않고 근사 방식(Z 정렬)을 사용합니다. 그래픽 드라이버를 업데이트하면 다시 시도합니다.")
                + "\r\n\r\n(" + GLControlAlpha.CrashGuardTrippedStage + ")", "ReciPro");

        #region ここでglControlコントロールを追加. Mac環境の対応のため。
        //if (!disableOpneGLToolStripMenuItem.Checked) // 261105Cl 変更前
        if (!disableOpneGLToolStripMenuItem.Checked && !disableOpenGLThisLaunch) // 261105Cl
        {
            try
            {
                glControlAxes = new GLControlAlpha
                {
                    AllowMouseRotation = false,
                    AllowMouseScaling = false,
                    AllowMouseTranslating = false,
                    Name = "glControlAxes",
                    ProjectionMode = GLControlAlpha.ProjectionModes.Orhographic,
                    ProjWidth = 2.7,
                    ProjCenter = new OpenTK.Mathematics.Vector2d(0, 0.2),
                    RotationMode = GLControlAlpha.RotationModes.Object,
                    LightPosition = new Vec3(100, 100, 100),
                };
                glControlAxes.MouseDown += panelAxes_MouseDown;
                glControlAxes.MouseMove += panelAxes_MouseMove;
                groupBoxCurrentDirection.Controls.Add(glControlAxes);
                //glControlAxes.BringToFront();
            }
            catch (Exception ex)
            {
                //MessageBox.Show("Error during initializing GLControl"); // 261105Cl 変更前
                // 261105Cl 変更 (作者決定「今回の起動だけ」): 今回だけ 3D を無効にしたことと、常に無効にする方法 (メニューの文言は FormMain.*.resx と同じ) を案内する
                MessageBox.Show("Error during initializing GLControl\r\n\r\n" + Crystallography.Localization.Loc(
                    en: "3D rendering (OpenGL) is turned off for this launch only. To turn it off permanently, tick Options › \"Disable all OpenGL rendering (requires restart)\".",
                    ja: "今回の起動に限り 3D 描画 (OpenGL) を無効にしました。常に無効にするには、オプション › 「OpenGLによる全てのレンダリングを無効化 (要再起動)」にチェックを入れてください。",
                    de: "Die 3D-Darstellung (OpenGL) ist nur für diesen Start deaktiviert. Um sie dauerhaft zu deaktivieren, aktivieren Sie Optionen › „Gesamtes OpenGL-Rendering deaktivieren (Neustart erforderlich)“.",
                    fr: "Le rendu 3D (OpenGL) est désactivé pour ce lancement uniquement. Pour le désactiver définitivement, cochez Options › « Désactiver tout le rendu OpenGL (redémarrage requis) ».",
                    es: "El renderizado 3D (OpenGL) está desactivado solo para este inicio. Para desactivarlo de forma permanente, marque Opciones › «Desactivar todo el renderizado OpenGL (requiere reinicio)».",
                    pt: "A renderização 3D (OpenGL) está desativada apenas nesta execução. Para desativá-la permanentemente, marque Opções › \"Desativar toda a renderização OpenGL (requer reinício)\".",
                    it: "Il rendering 3D (OpenGL) è disattivato solo per questo avvio. Per disattivarlo in modo permanente, seleziona Opzioni › \"Disabilita tutto il rendering OpenGL (richiede il riavvio)\".",
                    ru: "3D-отрисовка (OpenGL) отключена только для этого запуска. Чтобы отключить её навсегда, отметьте Параметры › «Отключить весь рендеринг OpenGL (требуется перезапуск)».",
                    zhHans: "仅本次启动禁用 3D 渲染 (OpenGL)。若要始终禁用，请勾选 选项 › “禁用全部 OpenGL 渲染（需要重启）”。",
                    zhHant: "僅本次啟動停用 3D 算繪 (OpenGL)。若要永久停用，請勾選 選項 › 「停用所有 OpenGL 算繪（需重新啟動）」。",
                    ko: "이번 실행에서만 3D 렌더링(OpenGL)을 사용하지 않습니다. 항상 사용하지 않으려면 옵션 › '모든 OpenGL 렌더링 사용 안 함 (재시작 필요)'에 체크하세요."));
                MessageBox.Show(ex.Message);
                //disableOpneGLToolStripMenuItem.Checked = true; // 261105Cl 変更前: 保存値が無ければ終了時に保存されて以後ずっと無効、保存値があれば Load 末尾の Registry(Read) で戻されて 3D ボタンが無効にならなかった
                disableOpenGLThisLaunch = true; // 261105Cl 変更 (作者決定): 今回の起動だけ。メニューのチェック (保存される設定) には触らない
                GLControlAlpha.DisablingOpenGL = true; // 261209Cl 追加 (issue #75): 案内のとおり今回の起動ではほかの窓 (回折シミュレータ・EBSD・ステレオネットなど) も GL を使わない
            }
        }

        if (glControlAxes != null)
        {
            labelCurrentIndex.Dock = DockStyle.None;

            glControlAxes.Dock = DockStyle.Top;
            glControlAxes.Height = glControlAxes.Width + 20;
            glControlAxes.SendToBack();

            //labelCurrentIndex.BackColor = Color.White; //260731Cl 変更前
            labelCurrentIndex.BackColor = CanvasBackColor; //260731Cl 変更: GL 背景 (ダーク時 #202020) と一致させる (FormBase の一元定義)
            labelCurrentIndex.BringToFront();
        }
        #endregion

        commonDialog.Progress = ("Now Loading...Initializing 'Macro' form.", 0.12);
        macro = new Macro(this);
        //260801Cl 変更: HelpPage を設定 (未設定だと F1 がマニュアルのトップページを開く)。FormMacro は共有ライブラリ側なので
        //slug をあちらに書くと、同じフォームを使う姉妹アプリで存在しないページを開いて 404 になる。ホスト側で設定する。
        FormMacro = new FormMacro(Python.CreateEngine(), macro) { Visible = false, HelpPage = "20-macro" };

        commonDialog.Progress = ("Now Loading...Initializing 'Rotation' form.", 0.14);
        FormRotation = new FormRotationMatrix { FormMain = this, Visible = false };

        commonDialog.Progress = ("Now Loading...Initializing 'Structure Viewer' form.", 0.18);
        FormStructureViewer = new FormStructureViewer { formMain = this, Visible = false };
        //FormStructureViewer.KeyDown += FormMain_KeyDown; // 261231Cl 変更前: 回転のキーは Shortcuts の一覧から全ウィンドウへ届く (下の 3 つも同じ)

        commonDialog.Progress = ("Now Loading...Initializing 'Stereonet' form.", 0.25);
        FormStereonet = new FormStereonet { formMain = this, Visible = false };
        //FormStereonet.KeyDown += FormMain_KeyDown; // 261231Cl 変更前

        commonDialog.Progress = ("Now Loading...Initializing 'Crystal database' form.", 0.30);
        FormCrystalDatabase = new FormCrystalDatabase { FormMain = this, Visible = false };

        commonDialog.Progress = ("Now Loading...Initializing 'Crystal diffraction' form.", 0.35);
        FormDiffractionSimulator = new FormDiffractionSimulator { formMain = this, Visible = false };
        //FormDiffractionSimulator.KeyDown += FormMain_KeyDown; // 261231Cl 変更前
        FormDiffractionSimulator.VisibleChanged += multiSelectionForms_VisibleChanged;

        commonDialog.Progress = ("Now Loading...Initializing 'HRTEM/STEM Image Simulator' form.", 0.40);
        FormImageSimulator = new FormImageSimulator { FormMain = this, Visible = false };

        commonDialog.Progress = ("Now Loading...Initializing 'Powder diffraction' form.", 0.45);
        FormPolycrystallineDiffractionSimulator = new FormPolycrystallineDiffractionSimulator { formMain = this, Visible = false };
        FormPolycrystallineDiffractionSimulator.VisibleChanged += multiSelectionForms_VisibleChanged;

        commonDialog.Progress = ("Now Loading...Initializing 'Movie' form.", 0.5);
        FormMovie = new FormMovie() { FormMain = this, Visible = false };

        commonDialog.Progress = ("Now Loading...Initializing 'Trajectory Simulator' form.", 0.53);
        FormTrajectory = new FormTrajectory() { FormMain = this, Visible = false };

        commonDialog.Progress = ("Now Loading...Initializing 'EBSD Simulator' form.", 0.57);
        FormEBSD = new FormEBSD() { FormMain = this, Visible = false };

        commonDialog.Progress = ("Now Loading...Initializing 'TEM ID' form.", 0.6);
        FormSpotIDv1 = new FormSpotIDv1 { formMain = this, Visible = false };
        //FormSpotIDv1.KeyDown += FormMain_KeyDown; // 261231Cl 変更前
        FormSpotIDv1.Visible = false;
        FormSpotIDv1.VisibleChanged += multiSelectionForms_VisibleChanged;

        commonDialog.Progress = ("Now Loading...Initializing 'Spot ID' form.", 0.65);
        FormSpotIDv2 = new FormSpotIDV2 { FormMain = this, Visible = false };
        FormSpotIDv2.VisibleChanged += multiSelectionForms_VisibleChanged; // 261105Cl 追加 (監査 I18): v2 も選択した複数の結晶で同定するので、開いている間は複数選択にする

        //260801Cl 削除: 電卓 (FormCalculator) を ReciPro から廃止 (作者判断)。開く手段は Ctrl 二度押しだけで、
        //その二度押し自体を廃止したため到達不能になっていた。FormCalculator 自体は共有ライブラリ側に残す
        //(姉妹アプリ 4 本が参照しているため)。
        //旧:
        //commonDialog.Progress = ("Now Loading...Initializing 'Calculator' form.", 0.70);
        //FormCalculator = new FormCalculator { Owner = this, Visible = false };
        //FormCalculator.KeyDown += FormMain_KeyDown;
        //FormCalculator.FormClosing += formCalculator_FormClosing;

        commonDialog.Progress = ("Now Loading...Initializing clipboard viewer.", 0.75);
        if (!Program.NoSave) // 261220Cl 追加: 保存しない起動は終了時に ChangeClipboardChain を通らず、マクロの途中でほかのアプリから結晶が届いても困るので、監視に加わらない
            NextHandle = SetClipboardViewer(this.Handle);

        commonDialog.Progress = ("Now Loading...Initialize Crystal class.", 0.80);
        Crystal = new Crystal();

        commonDialog.Progress = ("Now Loading...Setting default crystal list.", 0.85);
        //var appPath = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location) + @"\"; // 260612Cl 変更前
        // 260612Cl 変更: single-file publish では Assembly.Location が空文字になり (IL3000)、appPath が壊れて
        // 直後の initial.xml / AMCSD.cdb3 のコピーが失敗する。AppContext.BaseDirectory は single-file でも
        // 通常配置でも exe のフォルダを返す
        var appPath = AppContext.BaseDirectory;
        //実行フォルダのinitial.xmlをユーザーパスにコピー (261230Cl 訂正)
        // File.Copy(appPath + "initial.xml", UserAppDataPath + "initial.xml", true); // 261202Cl 変更前
        if (!Program.NoSave || !File.Exists(UserAppDataPath + "initial.xml")) // 261220Cl 追加: 保存しない起動では、無いときだけ写す
            try { File.Copy(appPath + "initial.xml", UserAppDataPath + "initial.xml", true); } // 261202Cl 変更 (作者の決定): 別の ReciPro が同時に写している・読んでいるときも起動を続ける (手元の写しを使う)
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }

        //ユーザーパスにdefault.xmlが存在しない場合、あるいは壊れている場合は、実行フォルダのinitial.xmlをdefault.xmlとしてユーザーパスにコピー
        // if (!File.Exists(UserAppDataPath + "default.xml") || new FileInfo(UserAppDataPath + "default.xml").Length < 200) // 261220Cl 変更前
        string brokenList = null; // 261220Cl 追加: 途中で切れていた default.xml を残したときの名前
        // 結晶が 1 つも無いことを正しく書いてあるリストか (全部を消して終わったとき)
        static bool isEmptyList(string path)
        {
            // try { return System.Xml.Linq.XDocument.Load(path).Root is { } root && root.Name.LocalName.StartsWith("ArrayOfCrystal", StringComparison.Ordinal) && !root.HasElements; } // 261220Cl 変更前
            // 261220Cl 変更 (codex2 a46 #2): 名前の前方一致と、要素の有無だけでは、壊れたものも空とみなしていた。空のリストは 200 バイトほどなので、大きいファイルは読まない
            try { return new FileInfo(path).Length < 1000 && System.Xml.Linq.XDocument.Load(path).Root is { } root && root.Name.LocalName is "ArrayOfCrystal" or "ArrayOfCrystal2" && !root.HasElements && string.IsNullOrWhiteSpace(root.Value); }
            catch (Exception ex) when (ex is System.Xml.XmlException or IOException or UnauthorizedAccessException) { return false; }
        }
        if (!Program.NoSave && (!File.Exists(UserAppDataPath + "default.xml") || new FileInfo(UserAppDataPath + "default.xml").Length < 200)) // 261220Cl 変更: 保存しない起動では作らない (下で初期リストを読む)
            // File.Copy(appPath + "initial.xml", UserAppDataPath + "default.xml", true); // 261202Cl 変更前
            // try { File.Copy(appPath + "initial.xml", UserAppDataPath + "default.xml", true); } // 261202Cl 変更 (作者の決定): 同時の起動で写せなくても続ける // 261220Cl 変更前
            // 261220Cl 変更 (codex2 a48 #2): 書きかけで切れたファイルを、断りなく初期リストで置き換えない。別の名前で残してから写す (残せなければ写さず、下の「読めなかった」扱いになる)
            try
            {
                if (File.Exists(UserAppDataPath + "default.xml") && !isEmptyList(UserAppDataPath + "default.xml"))
                {
                    var name = $"default_broken_{DateTime.Now:yyyyMMdd_HHmmss}.xml";
                    File.Move(UserAppDataPath + "default.xml", UserAppDataPath + name);
                    brokenList = name;
                }
                File.Copy(appPath + "initial.xml", UserAppDataPath + "default.xml", true);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }

        //初期結晶リストを読み込み
        if (!Program.NoSave || File.Exists(UserAppDataPath + "default.xml")) // 261220Cl 追加
            ReadCrystalList(UserAppDataPath + "default.xml", false, true);

        //何らかの理由(前回が不正終了だったなど)でdefalut.xmlが壊れている場合はinitial.xmlを読み込む
        //if (listBox.Items.Count == 0) // 261125Cl 変更前
        //    ReadCrystalList(UserAppDataPath + "initial.xml", false, true);
        // 261125Cl 変更 (codex2 の 11-25 の議論 観点 I §1-1、作者の決定「もう少し直して出す」): 200 バイト以上ある default.xml から 1 件も読めないのは、
        //  10 MB 超・30 秒の時間切れ・壊れた XML のどれか。旧はここで初期リストに切り替え、終了時にそれで原本を上書きしていた (多数の結晶を溜めた原本を失う)。
        //  初期リストを表示するのは同じだが、このセッションでは原本を上書きしない (終了時は別名で保存する。FormMain_FormClosing)
        if (listBox.Items.Count == 0)
        {
            defaultCrystalListUnreadable = true;
            UserCrystalListUnreadable = File.Exists(UserAppDataPath + "default.xml") && !isEmptyList(UserAppDataPath + "default.xml"); // 261220Cl 追加 (codex2 a43 #2: 200 バイト未満でも、途中で切れたファイルは壊れている)
            ReadCrystalList(UserAppDataPath + "initial.xml", false, true);
            toolStripStatusLabel.Text = $"Could not read the crystal list {UserAppDataPath}default.xml (too large, timed out or broken). Showing the initial list; the original file is kept and this session's list will be saved under another name.";
        }
        else if (brokenList != null) // 261220Cl 追加
            toolStripStatusLabel.Text = $"The crystal list default.xml was incomplete. It is kept as {UserAppDataPath}{brokenList}, and the initial list is shown.";

        //ReciProSetup.msiは削除 アンインストール出来なくなるかもしれないので、削除はやめた方がいいかも 20240208
        //if (File.Exists(UserAppDataPath + "ReciProSetup.msi"))
        //    File.Delete(UserAppDataPath + "ReciProSetup.msi");

        commonDialog.Progress = ("Now Loading...Setting crystal database.", 0.90);
        //AMCSDをコピー
        // File.Copy(appPath + "AMCSD.cdb3", UserAppDataPath + "AMCSD.cdb3", true); // 261201Cl 変更前
        // File.Copy(appPath + "AMCSD.cdb4", UserAppDataPath + "AMCSD.cdb4", true); // 261201Cl 変更 (cdb4) // 261202Cl 変更前
        if (!Program.NoSave || !File.Exists(UserAppDataPath + "AMCSD.cdb4")) // 261220Cl 追加: 保存しない起動では、無いときだけ写す
            try { File.Copy(appPath + "AMCSD.cdb4", UserAppDataPath + "AMCSD.cdb4", true); } // 261202Cl 変更 (作者の決定): 別の ReciPro がデータベースを読んでいる間 (や同時の起動) は写せない。起動は続け、手元の写しを使う
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }

        //UserAppDataPathに空フォルダがあったら削除
        // foreach (var dir in Directory.GetDirectories(UserAppDataPath)) // 261202Cl 変更前 (3 行): 2 つ同時に起動すると、もう一方が消したフォルダーを調べて例外になり、起動が途中で止まった
        //     if (!Directory.EnumerateFileSystemEntries(dir).Any())
        //         Directory.Delete(dir);
        foreach (var dir in Program.NoSave ? [] : Directory.GetDirectories(UserAppDataPath)) // 261220Cl 変更: 保存しない起動では消さない
            try
            {
                if (!Directory.EnumerateFileSystemEntries(dir).Any())
                    Directory.Delete(dir);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { } // 261202Cl 追加 (作者の決定): 消せなくても起動は続ける


        commonDialog.Progress = ("Now Loading...Reading registries again.", 0.98);

        Registry(Reg.Mode.Read);

        //260613Cl イオン散乱因子: Registry 復元後に static モデルを確定させ、以降のユーザー操作では Σq 警告を出す (起動復元では出さない)。
        BetheMethod.ElasticIonModel = UseIonicScattering ? ElasticIonModel.IonFull : ElasticIonModel.Neutral;
        ionMenuReady = true;
        BetheMethod.AnisotropicAbsorption = UseTensorAbsorption ? AnisotropicAbsorptionModel.Tensor : AnisotropicAbsorptionModel.DirectionalB; // 261201Cl 追加 (B1)

        // 260420Cl 追加: レジストリから復元した Bounds が画面外 (モニタ構成変更や最小化 Bounds=-32000 の残存) の場合にプライマリ画面へ再配置する (#55 関連)。
        WindowLocation.EnsureVisible(this);

        // 260612Cl 変更: タイトルは一括で組み立てて 1 回だけ代入する (+= の 2 段階追記だと FormBase の "(F1: Help)" 案内が中間に残り二重付与される)
        // 260703Cl 変更: どの配布版が動いているか特定できるよう、タイトルにアーキテクチャ (x64/arm64) と配布形態 (msi/zip) を付記する。
        //   例: "ReciPro  ver4.942(2026/07/01, x64msi)"。配布形態は README-PORTABLE.txt の有無で判定
        //   (portable ZIP のみ同梱・MSI staging は release.yml の leak 検査で排除済み。下の IsPortable と同じ判定)。 (261230Cl 訂正)
        var arch = RuntimeInformation.ProcessArchitecture.ToString().ToLowerInvariant(); // "x64" / "arm64"
        //var package = File.Exists(Path.Combine(AppContext.BaseDirectory, "README-PORTABLE.txt")) ? "zip" : "msi"; // 261230Cl 変更前
        var package = IsPortable ? "zip" : "msi"; // 261230Cl 変更: 同じ判定をしている IsPortable を使う
        Text = "ReciPro  " + Version.VersionAndDate[..^1] + $", {arch}{package})" + (glControlAxes == null ? "  (3D rendering disable mode)" : "");

        commonDialog.Progress = ("Initializing has been finished successfully. You can close this window.", 1.0);
        if (commonDialog.AutomaticallyClose)
            commonDialog.Visible = false;

        if (!defaultCrystalListUnreadable) // 261202Cl 追加 (作者の決定): 結晶リストを読めなかった知らせを上書きしない
            toolStripStatusLabel.Text = $"Startup time: {StatusBarHelper.FormatElapsed(sw.Elapsed)}";// 260520Cl 時間表記を StatusBarHelper.FormatElapsed で統一

        //if (disableOpneGLToolStripMenuItem.Checked) // 261105Cl 変更前
        if (disableOpneGLToolStripMenuItem.Checked || disableOpenGLThisLaunch) // 261105Cl
        {
            toolStripButtonStructureViewer.Enabled = false;
            toolStripButtonRotation.Enabled = false;
            glControlAxes?.Visible = false;
        }
        powderDiffractionFunctionsToolStripMenuItem_CheckedChanged(sender, e);


        // 261220Cl 追加: MCP の run_saved_macro。マクロを走らせ、結果を仕事のフォルダーに書いて閉じる
        if (Program.McpMacroDirectory != null)
        {
            Mcp.SavedMacroTools.RunInWindow(this, Program.McpMacroDirectory);
            Close();
            return;
        }

        //コマンドライン引数の解釈
        var args = Environment.GetCommandLineArgs();
        if (args.Contains("/m"))//mをつけるとマクロ
        {
            // 260723Cl 追加: /o <出力ファイル> 指定時は quiet 実行し、マクロの stdout/stderr とエラーをファイルへ書き出す。
            //   例: ReciPro.exe /m macro.mcr /o result.txt /x   (バッチ利用は /x 併用。失敗時は ExitCode=1)
            var oIndex = Array.IndexOf(args, "/o");
            // 値なし /o (次要素が無い・既知スイッチ) は通常実行に化けさせず失敗終了 (codex 指摘)
            var outFile = oIndex >= 0 && oIndex + 1 < args.Length && args[oIndex + 1] is not ("/m" or "/o" or "/x") ? args[oIndex + 1] : null;
            if (oIndex >= 0 && outFile == null)
            {
                Environment.ExitCode = 1;
            }
            else
            {
                //260717Cl 変更: First→FirstOrDefault (旧コードは .mcr 不在時に例外死。null 判定も到達不能だった)。StreamReader 未破棄も File.ReadAllText に置換
                //var filename = args.FirstOrDefault(a => a.EndsWith(".mcr") && File.Exists(a)); // 260723Cl 旧: /o の値 (出力ファイル名) を .mcr と誤認し得るため検索から除外
                var filename = args.Where((a, i) => outFile == null || i != oIndex + 1).FirstOrDefault(a => a.EndsWith(".mcr") && File.Exists(a));
                if (filename != null)
                {
                    if (args.Contains(Program.McpShowArg)) // 261220Cl 追加
                        Text += "  " + Crystallography.Localization.Loc(en: "(opened by an AI client; settings and the crystal list are not saved)", ja: "(AI アシスタントから開いたウィンドウ。設定と結晶リストは保存されません)",
                            // 261220Ch: 訳文を更新。
                            de: "(von einem KI-Client geöffnet; Einstellungen und Kristallliste werden nicht gespeichert)", fr: "(Fenêtre ouverte par un client IA. Réglages et liste des cristaux non enregistrés)",
                            es: "(abierto por un cliente de IA; la configuración y la lista de cristales no se guardan)", pt: "(aberto por um cliente de IA; as configurações e a lista de cristais não são salvas)",
                            it: "(aperto da un client IA; le impostazioni e l’elenco dei cristalli non vengono salvati)", ru: "(открыто клиентом ИИ без сохранения настроек и списка кристаллов)",
                            zhHans: "（由 AI 客户端打开；设置和晶体列表不会保存）", zhHant: "（由 AI 用戶端開啟；設定和晶體清單不會儲存）", ko: "(AI 클라이언트에서 연 창입니다. 설정과 결정 목록은 저장되지 않습니다)");
                    Visible = true;
                    // 260428Cl Thread.Sleep + Application.DoEvents の二重待機を Refresh + 短時間 Sleep に整理
                    Refresh();
                    Thread.Sleep(100);
                    if (outFile == null)
                        FormMacro.RunMacro(File.ReadAllText(filename, Encoding.UTF8));
                    else // 260723Cl 追加: quiet 実行 + 結果ファイル書き出し
                    {
                        string output = "", error = "";
                        try { (output, error) = FormMacro.RunMacro(File.ReadAllText(filename, Encoding.UTF8), quiet: true); }
                        catch (Exception ex) { error = ex.Message; } // マクロファイルの読み込み失敗など
                        var text = error.Length == 0 ? output : $"{output}{(output.Length == 0 || output.EndsWith('\n') ? "" : Environment.NewLine)}{error}";
                        try { File.WriteAllText(outFile, text); }
                        catch { error = "failed to write the result file"; } // 書き込み失敗も失敗終了にする (codex 指摘)
                        if (error.Length != 0) Environment.ExitCode = 1;
                    }
                }
                else if (outFile != null) // 260723Cl 追加: quiet 実行なのに .mcr 未発見なら無音成功にせず失敗終了 (codex 指摘)
                {
                    try { File.WriteAllText(outFile, "Error: no existing .mcr file was found in the command line arguments."); } catch { }
                    Environment.ExitCode = 1;
                }
            }
        }

        // 260723Cl 追加: 外部マクロ命令の Named Pipe リスナー (既定 OFF)。ここで初めて開始を許可する
        // (Registry(Read) の Checked 復元時は FormMacro 未生成のため CheckedChanged では開始しない)。
        // --capture/--diagnose の特殊起動では開始しない (GuiCapture が FormMain を生成するため)。/x のワンショット実行も不要。
        // macroPipeListenerStartAllowed = !args.Contains("--capture") && !args.Contains("--diagnose"); 変更前
        macroPipeListenerStartAllowed = !Program.NoSave && !args.Contains("--capture") && !args.Contains("--diagnose"); // 261220Ch
        if (macroPipeListenerStartAllowed && !args.Contains("/x") && MacroPipeListenerEnabled)
            (macroPipeListener = new MacroPipeListener(this)).Start();

        if (args.Contains("/x"))//xがあると、実行後に閉じる
            Close();
    }

    /// <summary>261124Cl 追加 (作者の決定 2026-11-24 = 計算中は編集を止める、codex2 査読 C1-07): EBSD のマスターパターンの構築 (前段の MC を含む) の間は、
    /// 結晶の編集欄と結晶リストを使えなくする。EBSD の窓を閉じていても計算は続くので、窓の表示ではなく計算中かどうかで決める。
    /// 構築の終わり方 (完了・取り消し・失敗) がいくつもあるので、始まりと終わりの両方に手を入れる代わりに、アイドルのたびに今の状態に合わせる</summary>
    private void lockCrystalEditingDuringEbsdBuild(object sender, EventArgs e)
    {
        bool building = FormEBSD is { IsDisposed: false } && FormEBSD.IsBuildingForCapture;
        if (crystalControl.Enabled == building)
            crystalControl.Enabled = listBox.Enabled = !building;
    }

    private void FormMain_FormClosing(object sender, FormClosingEventArgs e)
    {
        e.Cancel = false;
        windowsShutDown = e.CloseReason == CloseReason.WindowsShutDown; // 261220Cl 追加
        // 261230Cl 追加: 編集中で保存していないマクロがあれば聞き、キャンセルなら終了をやめる (以前は確認なしで消えていた)。
        //  Windows・タスクマネージャーによる終了と、マクロを保存しない起動 (MCP のマクロ・受入試験) では、窓を出して止めない
        if ((!Program.NoSave || Program.McpShow) && e.CloseReason is not (CloseReason.WindowsShutDown or CloseReason.TaskManagerClosing)
            && FormMacro?.ConfirmSaveDirty(closing: true) == false)
        {
            e.Cancel = true;
            return;
        }
        Application.Idle -= lockCrystalEditingDuringEbsdBuild; // 261124Cl 追加
        // 260723Cl 追加: Named Pipe リスナー停止 (Join しないのでデッドロックしない)。
        // 設定保存より前に止め、終了処理中に新しいリクエストを受け付けない (codex 指摘)
        macroPipeListener?.Stop();
        // (261212Ch) CLI 受入試験の結晶リストや設定で利用者の保存内容を上書きしない。
        // if (Environment.GetEnvironmentVariable("RECIPRO_MACRO_TEST_NO_SAVE") == "1" && Environment.GetCommandLineArgs().Contains("/x")) // 261220Cl 変更前
        if (Program.NoSave) // 261220Cl 変更: MCP のマクロの起動も
        {
            if (Program.McpShow) saveMacros(); // 261220Cl 追加 (codex2 a43 #4): 結果を見せるウィンドウで登録したマクロは残す
            return;
        }
        // 260420Cl 追加: 最小化状態で閉じると Bounds = {-32000, -32000, ...} が保存されて次回起動時に画面外になる (#55 関連)。
        // 最小化/最大化時は WindowState を一旦 Normal に戻し、RestoreBounds 相当を保存する。
        if (WindowState != FormWindowState.Normal)
            WindowState = FormWindowState.Normal;
        //261105Cl 修正: Options ▸ "Reset registry settings on exit" を処理するコードが無く、チェックしても何も起きなかった。
        //  チェック時は書き込まずにレジストリキーごと削除し、次回起動を初期設定にする。
        //  (このクラスには Registry(Reg.Mode) メソッドがあるので Microsoft.Win32.Registry は完全修飾で書く)
        //旧: Registry(Reg.Mode.Write);
        if (resetRegistryToolStripMenuItem.Checked)
        {
            //try { Microsoft.Win32.Registry.CurrentUser.DeleteSubKeyTree(@"Software\Crystallography\ReciPro", false); } // 261126Cl 変更前: 登録マクロも消していた
            // 261126Cl 変更 (作者の決定 11-26): 登録マクロ (値 "Macro") は残し、それ以外の値とサブキーを消す。キーごと消してから書き戻す形にしないのは、
            //  書き戻しに失敗したときにマクロを失わないため。このセッションで編集したマクロは通常の終了と同じく保存する
            try
            {
                using var key = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(@"Software\Crystallography\ReciPro");
                // key.SetValue("Macro", FormMacro.ZippedMacros); // 261220Cl 変更前
                saveMacros(); // 261220Cl 変更: ほかの ReciPro が保存したマクロを消さない
                // foreach (var name in key.GetValueNames().Where(n => !string.Equals(n, "Macro", StringComparison.OrdinalIgnoreCase))) // 値の名前は大小文字を区別しない (codex2 査読 r1) // 261220Cl 変更前
                foreach (var name in key.GetValueNames().Where(n => !n.Equals("Macro", StringComparison.OrdinalIgnoreCase) && !n.Equals(UnreadableMacro, StringComparison.OrdinalIgnoreCase))) // 261220Cl 変更 (codex2 a48 #1-A): 読めなかった記録も残す
                    key.DeleteValue(name, false);
                foreach (var sub in key.GetSubKeyNames())
                    key.DeleteSubKeyTree(sub, false);
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"Reset registry failed: {ex.Message}"); }
        }
        else
            Registry(Reg.Mode.Write);

        Properties.Settings.Default.Save();

        ChangeClipboardChain(this.Handle, NextHandle);

        //260717Cl 変更: List 経由の二段構築を Cast().ToArray() に短縮
        //ConvertCrystalData.SaveCrystalListXml(listBox.Items.Cast<Crystal>().ToArray(), UserAppDataPath + "default.xml"); // 261124Cl 変更前: 失敗しても黙っていた
        // 261124Cl 変更 (PDIndexer の査読 C-03 のアプリ側): 保存は書き切ってから置き換えるようになった (失敗しても前回の default.xml は残る)。失敗したらそのことを知らせる
        //if (!ConvertCrystalData.SaveCrystalListXml(listBox.Items.Cast<Crystal>().ToArray(), UserAppDataPath + "default.xml")) // 261125Cl 変更前
        // 261125Cl 変更: 起動時に default.xml を読めなかったセッションでは原本を上書きせず、別名 (default_recovered_日時.xml) に保存する
        // if (!ConvertCrystalData.SaveCrystalListXml(listBox.Items.Cast<Crystal>().ToArray(), // 261202Cl 変更前 (2 行)
        //     UserAppDataPath + (defaultCrystalListUnreadable ? $"default_recovered_{DateTime.Now:yyyyMMdd_HHmmss}.xml" : "default.xml")))
        // 261202Cl 変更 (作者の決定): リストを空にして終了したときは、空のリストを保存する (次の起動は初期リスト。261124Cl から「保存できませんでした」と出て、消したリストが戻っていた)
        var crystals = listBox.Items.Cast<Crystal>().ToArray();
        var listPath = UserAppDataPath + (defaultCrystalListUnreadable ? $"default_recovered_{DateTime.Now:yyyyMMdd_HHmmss}.xml" : "default.xml");
        if (!(crystals.Length > 0 ? ConvertCrystalData.SaveCrystalListXml(crystals, listPath)
            : defaultCrystalListUnreadable || XYFile.SaveReplacing(listPath, fs => new System.Xml.Serialization.XmlSerializer(typeof(Crystal[])).Serialize(fs, crystals))))
            MessageBox.Show(this, Crystallography.Localization.Loc(
                en: "Could not save the crystal list (default.xml). The changes made in this session are lost; the previous list is kept.",
                ja: "結晶リスト (default.xml) を保存できませんでした。今回の変更は失われます (前回のリストは残っています)。",
                de: "Die Kristallliste (default.xml) konnte nicht gespeichert werden. Die Änderungen dieser Sitzung gehen verloren; die vorherige Liste bleibt erhalten.",
                fr: "Impossible d'enregistrer la liste de cristaux (default.xml). Les modifications de cette session sont perdues ; la liste précédente est conservée.",
                es: "No se pudo guardar la lista de cristales (default.xml). Los cambios de esta sesión se pierden; se conserva la lista anterior.",
                pt: "Não foi possível salvar a lista de cristais (default.xml). As alterações desta sessão foram perdidas; a lista anterior foi mantida.",
                it: "Impossibile salvare l'elenco dei cristalli (default.xml). Le modifiche di questa sessione vanno perse; l'elenco precedente è conservato.",
                ru: "Не удалось сохранить список кристаллов (default.xml). Изменения этого сеанса потеряны; предыдущий список сохранён.",
                zhHans: "无法保存晶体列表 (default.xml)。本次的更改将丢失（保留之前的列表）。",
                zhHant: "無法儲存晶體清單 (default.xml)。本次的變更將遺失（保留先前的清單）。",
                ko: "결정 목록(default.xml)을 저장하지 못했습니다. 이번 세션의 변경 사항은 사라지며, 이전 목록은 유지됩니다."),
                "ReciPro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
    #endregion

    #region レジストリ操作
    private void Registry(Reg.Mode mode)
    {
        // using var key = Microsoft.Win32.Registry.CurrentUser.CreateSubKey("Software\\Crystallography\\ReciPro"); // 261220Cl 変更前
        if (mode == Reg.Mode.Write && Program.NoSave) return; // 261220Cl 追加
        using var key = Program.NoSave ? Microsoft.Win32.Registry.CurrentUser.OpenSubKey("Software\\Crystallography\\ReciPro") // 261220Cl 変更: 保存しない起動では読み取り専用で開く
            : Microsoft.Win32.Registry.CurrentUser.CreateSubKey("Software\\Crystallography\\ReciPro");
        try
        {
            if (key == null) return;

            if (mode == Reg.Mode.Write)
                key.SetValue("Version", Version.VersionValue);

            //260415Cl 追加: ラムダ式ショートハンド。owner 変数の一次受けを廃止し、
            //Reg.RW(key, mode, owner, nameof(owner.X), owner.X) という冗長な呼び出しをrw(() => owner.X) の一行にまとめるためのローカル関数。
            void rw<T>(Expression<Func<T>> e) => Reg.RW(key, mode, e);

            //260415Cl Reg.RW<string>(key, mode, Thread.CurrentThread.CurrentUICulture, "Name");
            rw(() => Thread.CurrentThread.CurrentUICulture.Name);

            //260524Cl 追加: --capture の強制カルチャは Registry(Read) のたびにレジストリ値で上書きされてしまう
            //(直上の rw が CultureInfo.Name を読むため)。Read の直後に必ず強制カルチャへ戻すことで、
            //ctor だけでなく FormMain_Load 内の Registry(Read) 後に生成される子フォーム
            //(FormStructureViewer など) も強制カルチャで構築させる。これをしないと英語ページに日本語 GUI 等が出る。 (261230Cl 訂正)
            if (mode == Reg.Mode.Read && GuiCapture.ForcedUICulture != null)
                Thread.CurrentThread.CurrentUICulture = GuiCapture.ForcedUICulture;

            //260415Cl owner 一次受け廃止 + rw() ラムダ式呼び出しに書き換え
            rw(() => Bounds);
            //WindowLocation.Adjust(this);//20250804にコメントアウト (浜根氏の問題に対処)
            rw(() => DisableOpenGL);
            rw(() => DisableTextRendering);

            if (commonDialog == null)
                return;

            //Crystallography.Native.dllを使うかどうか
            if (mode == Reg.Mode.Read && toolStripMenuItemDisableNative.Enabled)
            {
                rw(() => DisableNative);
                BetheMethod.EigenEnabled = !toolStripMenuItemDisableNative.Checked;
            }
            //260611Cl ロード失敗時 (メニュー無効+強制チェック) の状態をユーザー設定として永続化しない。
            //         native 欠落ビルドを一度起動すると DisableNative=true が保存され、以後 DLL が正常な起動でも
            //         EigenEnabled=false (CBED の Auto が Eigen_MKL=MathNet 経路に倒れる) が再現する事故が WoA 検証で発生
            else if (mode == Reg.Mode.Write && toolStripMenuItemDisableNative.Enabled)
                rw(() => DisableNative);

            //260711Cl 廃止 (作者仕様): UseMKL のチェック状態の永続化は廃止 (既存レジストリ値は放置で無害)

            //260421Cl Miller-Bravais (4指数) 表記を使うかどうか
            rw(() => UseMillerBravais);

            //260613Cl 動力学計算でイオン散乱因子 (Peng IonFull) を使うかどうか
            rw(() => UseIonicScattering);

            //261201Cl 追加 (B1): 吸収に変位テンソルをそのまま使うかどうか (SAED・HRTEM・PED)
            rw(() => UseTensorAbsorption);

            //260723Cl 外部マクロ命令の Named Pipe リスナーを有効にするか (commonDialog 生成後 = メニュー構築後のみ到達)
            rw(() => MacroPipeListenerEnabled);

            // 261105Cl 追加 (作者の決定 A20): Options ▸ Show Tooltips と、結晶の欄の格子定数の単位 (Å/nm) を次の起動でも残す
            rw(() => toolTipToolStripMenuItem.Checked); // 261105Cl 追加
            rw(() => crystalControl.symmetryControl.LengthUnit); // 261105Cl 追加

            //260415Cl Reg.RW(key, mode, commonDialog, nameof(commonDialog.AutomaticallyClose), commonDialog.AutomaticallyClose);
            rw(() => commonDialog.AutomaticallyClose);

            if (FormStereonet == null)
                return;

            #region Stereonet
            rw(() => FormStereonet.Bounds);
            #endregion

            #region StructureViewer 261105Cl 追加 (監査 H6): 窓の位置と大きさだけ保存する (FormStructureViewer は FormStereonet より先に作られるので、ここでは必ずある)
            rw(() => FormStructureViewer.Bounds);
            #endregion

            #region SpotIDv1
            rw(() => FormSpotIDv1.Bounds);
            #endregion

            #region DiffractionSimulator
            FormDiffractionSimulator.CancelSetVector = true;

            rw(() => FormDiffractionSimulator.Bounds);
            // 261105Cl 変更 (監査 C7): 解像度は下の波長・カメラ長の後に読む (下へ移した)。先に読むと、単位 nm⁻¹/pix の換算 (radioButtonResoUnit_CheckedChanged) が
            //  既定の波長・カメラ長で行われ、その後で実際の値を戻すので、次の起動で倍率 (mm/pix) が変わっていた
            //rw(() => FormDiffractionSimulator.Resolution); // 261105Cl 変更前 (2 行)
            //rw(() => FormDiffractionSimulator.ResolutionUnit);
            rw(() => FormDiffractionSimulator.FlipHorizontally);
            rw(() => FormDiffractionSimulator.FlipVertically);
            //rw(() => FormDiffractionSimulator.NegativeImage); //260731Cl 変更前
            // 260731Cl 変更: カラーモード切替後の初回起動では、レジストリ保存された色関連情報を破棄して既定色に戻す方針。
            // NegativeImage は復元時に ColorControl.Inversion 経由で 2D 実効背景色を変える唯一の保存済み色関連項目のため、
            // 切替後初回の Read のみスキップして既定 (ネガ無し) に戻す (Write は常に現在値を保存)。
            if (mode == Reg.Mode.Write || !Program.ColorModeChangedAtStartup)
                rw(() => FormDiffractionSimulator.NegativeImage);
            rw(() => FormDiffractionSimulator.IsCenterFixed);

            rw(() => FormDiffractionSimulator.waveLengthControl.WaveSource);
            rw(() => FormDiffractionSimulator.waveLengthControl.Energy);
            rw(() => FormDiffractionSimulator.waveLengthControl.XrayWaveSourceElementNumber);
            rw(() => FormDiffractionSimulator.waveLengthControl.XrayWaveSourceLine);

            rw(() => FormDiffractionSimulator.FormDiffractionSimulatorGeometry.FootX);
            rw(() => FormDiffractionSimulator.FormDiffractionSimulatorGeometry.FootY);
            rw(() => FormDiffractionSimulator.FormDiffractionSimulatorGeometry.CameraLength2);
            rw(() => FormDiffractionSimulator.FormDiffractionSimulatorGeometry.DetectorWidth);
            rw(() => FormDiffractionSimulator.FormDiffractionSimulatorGeometry.DetectorHeight);
            rw(() => FormDiffractionSimulator.FormDiffractionSimulatorGeometry.Tau);
            rw(() => FormDiffractionSimulator.FormDiffractionSimulatorGeometry.Phi);
            // 261105Cl 追加 (監査 C18): 検出器の画素寸法と「検出器の範囲を表示」が保存されず、画素単位で保存している Foot・検出器の大きさと食い違っていた
            rw(() => FormDiffractionSimulator.FormDiffractionSimulatorGeometry.DetectorPixelSize); // 261105Cl
            rw(() => FormDiffractionSimulator.FormDiffractionSimulatorGeometry.ShowDetectorArea); // 261105Cl
            // 261105Cl (監査 C7): 解像度は波長・カメラ長を戻した後に、単位 → 値の順で読む (Resolution の値は常に mm/pix で保存され、setter が今の単位へ換算する)
            rw(() => FormDiffractionSimulator.ResolutionUnit); // 261105Cl
            rw(() => FormDiffractionSimulator.Resolution); // 261105Cl
            FormDiffractionSimulator.CancelSetVector = false;
            #endregion

            #region ImageSimulator

            rw(() => FormImageSimulator.Bounds);
            rw(() => FormImageSimulator.Setting);
            rw(() => FormImageSimulator.FormPresets.Settings);
            #endregion

            #region SpotID_V2
            rw(() => FormSpotIDv2.NearestNeighbor);
            rw(() => FormSpotIDv2.FittingRange);
            rw(() => FormSpotIDv2.ToleranceLength);
            // 261105Cl 追加 (監査 I23): 窓の位置と校正値 (線源・エネルギー・カメラ長・ピクセルサイズの単位と値) も保存する。旧は毎回 200 kV・1000 mm・0.05 mm に戻った。
            //  単位は値より先に戻す (値は単位の欄で読み替えるため)。エネルギーは線源ごとの単位 (X 線・電子線 keV、中性子 meV)
            rw(() => FormSpotIDv2.Bounds); // 261105Cl 追加
            rw(() => FormSpotIDv2.Source); // 261105Cl 追加
            rw(() => FormSpotIDv2.Energy); // 261105Cl 追加
            rw(() => FormSpotIDv2.CameraLength); // 261105Cl 追加
            rw(() => FormSpotIDv2.PixelSizeUnitInverse); // 261105Cl 追加
            rw(() => FormSpotIDv2.PixelSizeValue); // 261105Cl 追加
            #endregion

            #region EBSD 260724Cl 追加: 検出器幾何 (中心座標・傾き・ピクセル定義)・試料傾斜・Flip L-R の永続化
            if (FormEBSD != null)
            {
                rw(() => FormEBSD.DetectorTiltDegree);
                rw(() => FormEBSD.DetectorX);
                rw(() => FormEBSD.DetectorY);
                rw(() => FormEBSD.DetectorZ);
                rw(() => FormEBSD.DetectorPixelWidth);
                rw(() => FormEBSD.DetectorPixelHeight);
                rw(() => FormEBSD.DetectorPixelSize);
                rw(() => FormEBSD.SampleTiltDegree);
                rw(() => FormEBSD.FlipDetectorLeftRight);
                rw(() => FormEBSD.AmorphousLayerThicknessNm); // 260919Cl 追加
                rw(() => FormEBSD.MonteCarloSourceDepthMode); // 260919Cl 追加
                rw(() => FormEBSD.PhosphorEnergyWeight); // 260919Cl 追加
                rw(() => FormEBSD.PhosphorDeadEnergyKeV); // 260919Cl 追加
                rw(() => FormEBSD.EnergyFilterMinKeV); // 260922Cl 追加 (エネルギーフィルター)
                rw(() => FormEBSD.EnergyHistogram); // 260925Cl 追加 (ビンごとのエネルギー分布を MC のヒストグラムで)
                rw(() => FormEBSD.FlattenBackground); // 260920Cl 追加
                rw(() => FormEBSD.FlattenBackgroundFwhmPx); // 260920Cl 追加
                rw(() => FormEBSD.ExpFlattenBackground); // 260920Cl 追加
                rw(() => FormEBSD.ExpFlattenBackgroundFwhmPx); // 260920Cl 追加
                rw(() => FormEBSD.CoherenceLossWeight); // 261105Cl 追加 (監査 F18・作者決定): 「損失でコントラストを減衰」のチェックだけ保存 (E_c は分布に合わせた既定値への追従を保つため保存しない)
                rw(() => FormEBSD.AcceleratingVoltageKV); // 261106Cl 追加 (作者決定 D4): 加速電圧も保存して次の起動で戻す (範囲の値より先に戻す。下の範囲は前回の電圧で決めたものなので、電圧も一緒に戻れば合う)
                rw(() => FormEBSD.RangesFromMonteCarlo); // 261105Cl 追加 (監査 F5・作者決定): 「範囲を MC から自動」のチェック (範囲の値そのものは保存しない)
                // 261106Cl 追加 (作者決定 C11): 手で入れた範囲の値も保存する。書き込みは常に (閉じたときの欄の値)、読み込みはチェックが OFF (手入力) で戻ったときだけ
                //   (ON なら範囲は MC が決めるので、前回の MC の値を戻しても次の MC で書き換わるだけ。既定値のまま始める)。チェックの後に読むので、欄は読み取り専用になっていない。
                //   別の加速電圧で起動して合わない範囲 (上限 > E0 など) が戻ったときは、構築の前の検査が構築を止めて知らせる
                if (mode == Reg.Mode.Write || !FormEBSD.RangesFromMonteCarlo) // 261106Cl
                {
                    rw(() => FormEBSD.EnergyRangeStartKeV); // 261106Cl
                    rw(() => FormEBSD.EnergyRangeEndKeV); // 261106Cl
                    rw(() => FormEBSD.EnergyRangeStepKeV); // 261106Cl
                    rw(() => FormEBSD.DepthRangeStartNm); // 261106Cl
                    rw(() => FormEBSD.DepthRangeEndNm); // 261106Cl
                    rw(() => FormEBSD.DepthRangeStepNm); // 261106Cl
                }
            }
            #endregion

            if (mode == Reg.Mode.Read)
            {
                // FormMacro.ZippedMacros = (byte[])key.GetValue("Macro", Array.Empty<byte>()); // 261220Cl 変更前
                try { if (key.GetValue("Macro") is byte[] zipped) FormMacro.ZippedMacros = zipped; }
                catch (Exception ex) when (ex is InvalidOperationException or InvalidDataException) { Debug.WriteLine($"Macro list: {ex.Message}"); } // 261220Cl 追加: 読めない記録があっても起動する (記録は saveMacros が残す)
                savedMacros = FormMacro.UnzipMacros(FormMacro.ZippedMacros); // 261220Cl 追加
            }
            else
                // key.SetValue("Macro", FormMacro.ZippedMacros); // 261220Cl 変更前
                saveMacros(); // 261220Cl 変更: ほかの ReciPro が保存したマクロを消さない
        }
        finally
        {
            key?.Close();//260717Cl: Dispose は using var に委譲 (旧: finally 内で Close+Dispose の二重呼び出し)
        }
    }
    #endregion レジストリ操作

    #region Axisの描画関連

    //軸の情報を表示する部分
    public void DrawAxes()
    {
        if (glControlAxes == null)
            return;
        glControlAxes.WorldMatrixEx = Crystal?.RotationMatrix.Transpose();
    }

    private void ResetAxes()
    {
        if (glControlAxes == null || Crystal.A == 0 || Crystal.B == 0 || Crystal.C == 0)
            return;

        var max = Math.Max(Crystal.A, Math.Max(Crystal.B, Crystal.C));//260717Cl 変更: 一時配列+LINQ を Math.Max に
        var vec = new[] { Crystal.A_Axis / max, Crystal.B_Axis / max, Crystal.C_Axis / max };
        var color = new[] { Col4.Red, Col4.Green, Col4.Blue };
        var label = new[] { "a", "b", "c" };
        var obj = new List<GLObject>(10);
        for (int i = 0; i < 3; i++)
        {
            obj.Add(new Cylinder(-vec[i], vec[i] * 2 - 0.3 * vec[i].Normarize(), 0.075, new Material(color[i]), DrawingMode.Surfaces));
            obj.Add(new Cone(vec[i], -0.3 * vec[i].Normarize(), 0.15, new Material(color[i]), DrawingMode.Surfaces));
            obj.Add(new TextObject(label[i], 13, vec[i] + 0.1 * vec[i].Normarize(), 0, true, new Material(color[i]), glControlAxes));
        }
        obj.Add(new Sphere(new Vec3(0, 0, 0), 0.2, new Material(Col4.Gray), DrawingMode.Surfaces));

        glControlAxes.DeleteAllObjects();
        glControlAxes.AddObjects(obj);

        DrawAxes();
    }

    private void panelAxes_MouseDown(object sender, MouseEventArgs e)
    {
        if (glControlAxes == null) return;

        glControlAxes.Focus();
        if (e.Button == MouseButtons.Right && e.Clicks == 2)
        {
            var bmp = glControlAxes.GenerateBitmap();
            if (bmp != null)
                Clipboard.SetDataObject(bmp, true, 10, 100);
        }
    }

    private Point lastPosAxes;

    private void panelAxes_MouseMove(object sender, MouseEventArgs e)
    {
        if (glControlAxes == null) return;

        if (e.Button == MouseButtons.Left)
        {
            int dx = e.X - lastPosAxes.X, dy = lastPosAxes.Y - e.Y;
            Rotate((-dy, dx, 0), Math.Sqrt(dx * dx + dy * dy) / 360 * Math.PI);
        }
        lastPosAxes = e.Location;
    }

    #endregion Axisの描画関連

    #region 回転操作

    /// <summary>回転軸と回転角度を指定して、全フォームに回転命令を出す (261230Cl 訂正)</summary>
    /// <param name="ignoreFixedAxis">261105Cl 追加: true なら「軸/面を固定」を無視して axis のまわりに回す (試料ホルダーの「180° 回転」)</param>
    //public void Rotate((double X, double Y, double Z) axis, double angle) => Rotate(new Vector3DBase(axis.X, axis.Y, axis.Z), angle); // 261105Cl 変更前
    public void Rotate((double X, double Y, double Z) axis, double angle, bool ignoreFixedAxis = false) => Rotate(new Vector3DBase(axis.X, axis.Y, axis.Z), angle, ignoreFixedAxis); // 261105Cl

    /// <summary>回転軸と回転角度を指定して、全フォームに回転命令を出す (261230Cl 訂正)</summary>
    /// <param name="ignoreFixedAxis">261105Cl 追加: true なら「軸/面を固定」を無視して axis のまわりに回す (試料ホルダーの「180° 回転」)</param>
    //public void Rotate(Vector3DBase axis, double angle) // 261105Cl 変更前
    public void Rotate(Vector3DBase axis, double angle, bool ignoreFixedAxis = false) // 261105Cl
    {
        //if (angle == 0) return; // 261105Cl 変更前
        // 261105Cl 変更 (監査 #29): 結晶リストが空 (または結晶が無い) なら何もしない。以前は下の crystals[0] で例外になり、アニメーション中は Timer のたびに出続けた
        //if (angle == 0 || Crystal == null || listBox.Items.Count == 0) return; // 270102Cl 変更前
        if (angle == 0 || Crystal == null) return;

        axis = axis.Normarize();

        // 261105Cl 追加 (監査 G-12): 「軸を固定」「面を固定」のときは、その結晶の固定した軸 (面法線) のまわりに回す。Link 中も同じ回転を FormRotation に渡すため、下のループから切り出した
        Matrix3D rotationFor(Crystal cry)
        {
            //if (!checkBoxFixAxis.Checked && !checkBoxFixePlane.Checked) // 261105Cl 変更前
            if (ignoreFixedAxis || (!checkBoxFixAxis.Checked && !checkBoxFixePlane.Checked)) // 261105Cl
                return Matrix3D.Rot(axis, angle);
            var (u, v, w) = indexControlAxis.Values;
            var (h, k, l) = indexControlPlane.Values;
            // 261231Cl 変更前: 格子の違う結晶を複数選んで回すと、2 つ目以降は指定した指数とずれた軸のまわりに回っていた
            //var newAxis = checkBoxFixAxis.Checked ?
            //     cry.RotationMatrix * (u * Crystal.A_Axis + v * Crystal.B_Axis + w * Crystal.C_Axis) :
            //     cry.RotationMatrix * (h * Crystal.A_Star + k * Crystal.B_Star + l * Crystal.C_Star);                // 260422Cl HKLControl revert
            if (cry.A_Axis == null || cry.A_Star == null) cry.SetAxis();
            var newAxis = checkBoxFixAxis.Checked ? // 261231Cl 変更: その結晶自身の軸を使う
                 cry.RotationMatrix * (u * cry.A_Axis + v * cry.B_Axis + w * cry.C_Axis) :
                 cry.RotationMatrix * (h * cry.A_Star + k * cry.B_Star + l * cry.C_Star);
            return Matrix3D.Rot(newAxis, Vector3DBase.AngleBetVectors(newAxis, axis) < Math.PI / 2 ? angle : -angle);
        }

        if (FormRotation.Linked)//FormRotationのリンクが有効な場合は、FormRotation側で回転状況を制御する
        {
            //FormRotation.SetRotation(Matrix3D.Rot(axis, angle) * Crystal.RotationMatrix); // 261105Cl 変更前: Link 中は「軸/面を固定」を無視していた
            FormRotation.SetRotation(rotationFor(Crystal) * Crystal.RotationMatrix); // 261105Cl 変更 (監査 G-12)
            return;
        }

        var crystals = Crystals;//260717Cl 追加: Crystals getter は呼ぶたびに listBox から配列を再構築するため一次受け (旧コードはループ内で毎回呼んでいた)
        if (crystals.Length == 0) crystals = [Crystal]; // 270102Cl 追加: 一覧が空なら黙って何もせず、一覧で何も選んでいなければ例外になっていた。今の結晶を回す (Euler 角の入力と同じ)
        for (int i = 0; i < crystals.Length; i++)
        {
            //Matrix3D rot; // 261105Cl 変更前 (ここから): 中身を rotationFor へ移した。条件の !FormRotation.Linked は上の return で常に真だった
            //if (!checkBoxFixAxis.Checked && !checkBoxFixePlane.Checked && !FormRotation.Linked)
            //    rot = Matrix3D.Rot(axis, angle);
            //else
            //{
            //    var (u, v, w) = indexControlAxis.Values;
            //    var (h, k, l) = indexControlPlane.Values;
            //    var newAxis = checkBoxFixAxis.Checked ?
            //         crystals[i].RotationMatrix * (u * Crystal.A_Axis + v * Crystal.B_Axis + w * Crystal.C_Axis) :
            //         crystals[i].RotationMatrix * (h * Crystal.A_Star + k * Crystal.B_Star + l * Crystal.C_Star);                // 260422Cl HKLControl revert
            //    if (Vector3DBase.AngleBetVectors(newAxis, axis) < Math.PI / 2)
            //        rot = Matrix3D.Rot(newAxis, angle);
            //    else
            //        rot = Matrix3D.Rot(newAxis, -angle);
            //} // 261105Cl 変更前 (ここまで)
            var rot = rotationFor(crystals[i]); // 261105Cl 変更
            crystals[i].RotationMatrix = rot * crystals[i].RotationMatrix;
        }
        SetRotation(crystals[0].RotationMatrix);
    }

    /// <summary>回転行列を指定して、全フォームの回転状態をセットする</summary>
    public void SetRotation(Matrix3D mat)
    {
        if (InvokeRequired)//別スレッドから呼び出されたとき Invokeして呼びなおす
        {
            Invoke(new Action(() => SetRotation(mat)), null);
            return;
        }
        if (Crystal == null) return; // 261105Cl 追加 (監査 #29): 結晶が無いとき (角度のリセットなど) に例外にしない
        Crystal.RotationMatrix = mat;
        if (FormStructureViewer.Visible)
            FormStructureViewer.Draw();

        if (FormStereonet.Visible)
            FormStereonet.Draw();

        if (FormDiffractionSimulator.Visible)
            FormDiffractionSimulator.RotationChanged();

        if (FormImageSimulator.Visible)
            FormImageSimulator.RotationChanged();

        if (FormEBSD.Visible)
            //FormEBSD.Draw(); // 261117Cl 変更前
            FormEBSD.Draw(rotating: true); // 261117Cl 変更 (issue #73): ドラッグで回している間は縮小ラスターで軽く描く

        if (SkipEulerChange && FormRotation.Visible)//Euler angle が直接入力された時
            FormRotation.SetRotation();

        DrawAxes();

        if (!SkipEulerChange)//Euler Angle が直接入力されてない時
        {
            var euler = Euler.FromMatrix(Crystal.RotationMatrix);
            SkipEulerChange = true;
            // 260519Cl 変更: NumericUpDown → NumericBox (RadianValue setter で簡略化)
            numericBoxEulerPhi.RadianValue = euler.Phi;
            numericBoxEulerTheta.RadianValue = euler.Theta;
            numericBoxEulerPsi.RadianValue = euler.Psi;
            SkipEulerChange = false;

            if (FormRotation.Visible)
                FormRotation.SetRotation();

            SetNearestUVW();
        }
    }


    public void SetRotation(double phi, double theta, double psi)
    {
        SetRotation(Matrix3D.Rot(phi, theta, psi));
    }

    #endregion

    #region 回転ボタン

    //角度リセットボタン
    private void ButtonReset_Click(object sender, EventArgs e)
    {
        timer.Stop();
        SetRotation(new Matrix3D());
    }

    private void ButtonDirection_Click(object sender, EventArgs e)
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

        if (checkBoxAnimation.Checked)
            StartAnimation(v);
        else
            Rotate(v, numericBoxStep.RadianValue);
    }

    private readonly Stopwatch stopwatchAnimation = new();
    private long ellapseTime = 0;

    private void StartAnimation(Vector3DBase v)
    {
        timer.Stop();
        stopwatchAnimation.Restart();
        ellapseTime = 0;
        rotationAxisAnimation = v;
        timer.Start();
    }

    private Vector3DBase rotationAxisAnimation = new Vector3D(0, 0, 1);
    private int timerCounter = 1;

    private void Timer_Tick(object sender, EventArgs e)
    {
        double differenceTime = stopwatchAnimation.ElapsedMilliseconds - ellapseTime;
        ellapseTime = stopwatchAnimation.ElapsedMilliseconds;
        if (timerCounter++ % 5 == 0)
        {
            toolStripStatusLabel.Text = $"Frame rate: {1000.0 / differenceTime:f1} frm/s";
            timerCounter = 1;
        }

        double angle = differenceTime / 1000.0 * numericBoxStep.RadianValue;
        Rotate(rotationAxisAnimation, angle);
    }
    private void CheckBoxAnimation_CheckedChanged(object sender, EventArgs e)
    {
        if (checkBoxAnimation.Checked)
            numericBoxStep.FooterText = "°/s";
        else
        {
            numericBoxStep.FooterText = "°";
            timer.Stop();
        }
    }

    #endregion 回転ボタン

    #region hklやuvwベクトルでの回転指定

    public void SetPlane(int h, int k, int l) => indexControlPlane.Values = (h, k, l);
    public void SetAxis(int u, int v, int w) => indexControlAxis.Values = (u, v, w);
    public void ProjectAlongAxis() => buttonSetVector_Click(buttonSetAxis, EventArgs.Empty);
    public void ProjectAlongPlane() => buttonSetVector_Click(buttonSetPlane, EventArgs.Empty);

    private void buttonSetVector_Click(object sender, EventArgs e)
    {
        if (Crystal == null) return;
        var (u, v, w) = indexControlAxis.Values;
        var (h, k, l) = indexControlPlane.Values;                                                         // 260422Cl HKLControl revert

        Vector3DBase xVector, yVector, zVector;
        Vector3DBase aAxis = Crystal.A_Axis, bAxis = Crystal.B_Axis, cAxis = Crystal.C_Axis;
        var matrixInverse = Matrix3D.Inverse(new Matrix3D(aAxis, bAxis, cAxis));
        var aStar = new Vector3D(matrixInverse.E11, matrixInverse.E12, matrixInverse.E13);
        //var bStar = new Vector3D(matrixInverse.E21, matrixInverse.E22, matrixInverse.E23); // 261230Cl 変更前: 未使用 (下の zVector は Crystal.B_Star を使う)
        var cStar = new Vector3D(matrixInverse.E31, matrixInverse.E32, matrixInverse.E33);
        //軸を立てるとき
        if (((Button)sender).Name == "buttonSetAxis" && !(u == 0 && v == 0 && w == 0))
        {
            // 261211Cl 変更: 晶帯軸から行列を作る処理を核の CrystalOrientation.FromZoneAxis へ移した (MCP サーバーと同じ則を使うため)。値は同じ
            SetRotation(CrystalOrientation.FromZoneAxis(Crystal, (u, v, w), (h, k, l)).Rotation);
            return;
            ////まず立てる軸のベクトルを探す // 261211Cl 変更前 (ここから)
            //zVector = u * aAxis + v * bAxis + w * cAxis;
            //zVector.NormarizeThis();
            ////上向きのベクトルを決める
            //if (u * h + v * k + w * l != 0 || (h == 0 && k == 0 && l == 0))//正しく設定されていないときはhkl面を設定してやる
            //{
            //    if (u == 0 && v != 0 && w != 0) { h = 1; k = 0; l = 0; }
            //    else if (u != 0 && v == 0 && w != 0) { h = 0; k = 1; l = 0; }
            //    else if (u != 0 && v != 0 && w == 0) { h = 0; k = 0; l = 1; }
            //    else if (u == 0 && v == 0 && w != 0) { h = 1; k = 0; l = 0; }
            //    else if (u != 0 && v == 0 && w == 0) { h = 0; k = 1; l = 0; }
            //    else if (u == 0 && v != 0 && w == 0) { h = 0; k = 0; l = 1; }
            //    else { h = v; k = -u; l = 0; }
            //}
            //yVector = h * aStar + k * bStar + l * cStar;
            //yVector.NormarizeThis(); // 261211Cl 変更前 (ここまで)
        }//面を立てるとき
        else if (((Button)sender).Name == "buttonSetPlane" && !(h == 0 && k == 0 && l == 0))
        {
            //まず立てる面のベクトルを探す
            zVector = h * aStar + k * Crystal.B_Star + l * cStar;
            zVector.NormarizeThis();
            //上向きのベクトルを決める
            if (u * h + v * k + w * l != 0 || (u == 0 && v == 0 && w == 0))//正しく設定されていないときはuvw方向を設定してやる (261230Cl 訂正)
            {
                if (h == 0 && k != 0 && l != 0) { u = 1; v = 0; w = 0; }
                else if (h != 0 && k == 0 && l != 0) { u = 0; v = 1; w = 0; }
                else if (h != 0 && k != 0 && l == 0) { u = 0; v = 0; w = 1; }
                else if (h == 0 && k == 0 && l != 0) { u = 1; v = 0; w = 0; }
                else if (h != 0 && k == 0 && l == 0) { u = 0; v = 1; w = 0; }
                else if (h == 0 && k != 0 && l == 0) { u = 0; v = 0; w = 1; }
                else { u = k; v = -h; w = 0; }
            }
            //yVector = u * aAxis + v * bAxis + w * cStar; // 261105Cl 変更前
            // 261105Cl 修正: 上向きベクトルは面 (hkl) 内の実空間の方向 [uvw] = u a + v b + w c (晶帯則 hu+kv+lw=0 で面法線に直交)。
            //  旧式は第 3 項だけ逆格子の c* で、w≠0 かつ c*∦c の格子 (単斜晶・三斜晶など) で面法線に直交せず、回転行列が直交行列でなくなっていた
            yVector = u * aAxis + v * bAxis + w * cAxis; // 261105Cl
            yVector.NormarizeThis();
        }
        else
            return;

        xVector = Vector3D.VectorProduct(yVector, zVector);
        //xVector,yVector,zVectorが(100),(010),(001)に一致すればいいのだから　
        var matrix = Matrix3D.Inverse(new Matrix3D(xVector, yVector, zVector));
        SetRotation(matrix);
    }

    #endregion ベクトルでの回転指定

    #region オイラー角度を直接入力した場合

    public bool SkipEulerChange = false;

    /// <summary>オイラー角の入力ボックスからの変更イベント</summary>
    // 260519Cl 変更: NumericUpDown → NumericBox (旧シグネチャ: numericUpDownEulerAngle_ValueChanged)
    private void numericBoxEulerAngle_ValueChanged(object sender, EventArgs e)
    {
        if (SkipEulerChange) return;
        SkipEulerChange = true;
        // 261230Cl 変更前: 3 つの角に同じ処理を並べていた
        //if (numericBoxEulerPhi.Value > 180)
        //    numericBoxEulerPhi.Value -= 360;
        //if (numericBoxEulerPhi.Value < -180)
        //    numericBoxEulerPhi.Value += 360;
        //
        //if (numericBoxEulerTheta.Value > 180)
        //    numericBoxEulerTheta.Value -= 360;
        //if (numericBoxEulerTheta.Value < -180)
        //    numericBoxEulerTheta.Value += 360;
        //
        //if (numericBoxEulerPsi.Value > 180)
        //    numericBoxEulerPsi.Value -= 360;
        //if (numericBoxEulerPsi.Value < -180)
        //    numericBoxEulerPsi.Value += 360;
        foreach (var box in new[] { numericBoxEulerPhi, numericBoxEulerTheta, numericBoxEulerPsi }) // 261230Cl 変更
        {
            if (box.Value > 180)
                box.Value -= 360;
            if (box.Value < -180)
                box.Value += 360;
        }

        SetRotation(Matrix3D.Rot(numericBoxEulerPhi.RadianValue, numericBoxEulerTheta.RadianValue, numericBoxEulerPsi.RadianValue));

        SkipEulerChange = false;
        SetNearestUVW();
    }




    #endregion オイラー角度を直接入力したばあい

    #region 他のFunctionを起動、連携
    private void powderDiffractionFunctionsToolStripMenuItem_CheckedChanged(object sender, EventArgs e)
    {
        // toolStripButtonDiffractionPoly.Visible = powderDiffractionFunctionToolStripMenuItem.Checked; // 261221Cl 変更前
        // toolStripSeparator19.Visible = powderDiffractionFunctionToolStripMenuItem.Checked; // 261221Cl 変更前
        toolStripButtonDiffractionPoly.Visible = toolStripSeparator19.Visible = false; // 261221Cl 変更: 粉末回折は ReciPro から外す (作者 12-21)。以前の版でチェックした設定が残っていても出さない
    }

    // 260323Cl 追加
    private void captureGUIToolStripMenuItem_Click(object sender, EventArgs e)
    {
        new Crystallography.Controls.FormCaptureGUI { Owner = this }.Show(); // 260521Cl Phase6: Owner統一(§2.7)
    }
    //260717Cl 統合: FormTEMID_VisibleChanged / FormElectronDiffraction_VisibleChanged / formPolycrystallineDiffractionSimulator_VisibleChanged の 3 ハンドラが同一本体だったため 1 つに
    private void multiSelectionForms_VisibleChanged(object sender, EventArgs e)
    {
        //listBox.SelectionMode = FormSpotIDv1.Visible || FormDiffractionSimulator.Visible || FormPolycrystallineDiffractionSimulator.Visible ? // 261105Cl 変更前
        //    SelectionMode.MultiExtended : SelectionMode.One;
        // 261105Cl 変更 (監査 I18): Spot ID v2 も加える (旧は v2 だけを開いていると単一選択で、複数の結晶での同定・多粒の探索ができなかった)。
        //  FormSpotIDv2 は FormSpotIDv1 より後に作るので、v1 の表示変更が先に来ても落ちないよう null を許す
        listBox.SelectionMode = FormSpotIDv1.Visible || (FormSpotIDv2?.Visible ?? false) || FormDiffractionSimulator.Visible || FormPolycrystallineDiffractionSimulator.Visible ? // 261105Cl
            SelectionMode.MultiExtended : SelectionMode.One; // 261105Cl
    }

    private void crystalControl_BeamInteraction_VisibleChanged(object sender, EventArgs e) => toolStripButtonBeamInteraction.Checked = crystalControl.FormBeamInteraction.Visible;

    private void CrystalControl_SymmetryInformation_VisibleChanged(object sender, EventArgs e) => toolStripButtonSymmetryInformation.Checked = crystalControl.FormSymmetryInformation.Visible;

    /// <summary>ToolStripボタンを押されたら、各機能を起動/終了する</summary>
    public void toolStripButtons_MouseDown(object sender, MouseEventArgs e)
    {
        var button = (ToolStripButton)sender;
        //260717Cl 変更: if-else 連鎖を switch 式に (判定は従来どおり Name の部分一致・同順)
        Form form = button.Name switch
        {
            var n when n.Contains("Structure") => FormStructureViewer,
            var n when n.Contains("Database") => FormCrystalDatabase,
            var n when n.Contains("Symmetry") => crystalControl.FormSymmetryInformation,
            var n when n.Contains("BeamInteraction") => crystalControl.FormBeamInteraction,
            var n when n.Contains("Rotation") => FormRotation,
            var n when n.Contains("Stereonet") => FormStereonet,
            var n when n.Contains("DiffractionSingle") => FormDiffractionSimulator,
            var n when n.Contains("ImageSimulator") => FormImageSimulator,
            var n when n.Contains("SpotIDv1") => FormSpotIDv1,
            var n when n.Contains("SpotIDv2") => FormSpotIDv2,
            var n when n.Contains("Trajectory") => FormTrajectory,
            var n when n.Contains("EBSD") => FormEBSD,
            _ => FormPolycrystallineDiffractionSimulator
        };

        if (e.Clicks == 1)
        {
            if (!form.Visible)
            {
                form.Visible = true;
                form.WindowState = FormWindowState.Normal;
                WindowLocation.Adjust(form);
            }
            else if (form.WindowState == FormWindowState.Minimized)
                form.WindowState = FormWindowState.Normal;
            else
                form.Visible = false;
        }
        else if (e.Clicks == 2)
        {
            form.Visible = true;
            form.WindowState = FormWindowState.Normal;
            form.BringToFront();
        }
        button.Checked = form.Visible;
    }

    private void toolStripButtonPolycrystallineDiffraction_CheckedChanged(object sender, EventArgs e)
    {
        FormPolycrystallineDiffractionSimulator.Visible = toolStripButtonDiffractionPoly.Checked;
        ListBox_SelectedIndexChanged(listBox, e);
    }

    //260801Cl 削除: 電卓の廃止に伴い不要 (旧: FormCalculator.Visible = false; e.Cancel = true;)
    //private void formCalculator_FormClosing(object sender, FormClosingEventArgs e) { ... }


    #endregion

    #region CrystalControlからのCrystalChangedイベント
    private void crystalControl_CrystalChanged(object sender, EventArgs e)
    {
        if (crystalControl.Crystal != null)
        {
            var euler = Euler.FromMatrix(Crystal.RotationMatrix);
            SkipEulerChange = true;
            // 260519Cl 変更: NumericUpDown → NumericBox (RadianValue setter で簡略化)
            numericBoxEulerPhi.RadianValue = euler.Phi;
            numericBoxEulerTheta.RadianValue = euler.Theta;
            numericBoxEulerPsi.RadianValue = euler.Psi;
            SkipEulerChange = false;

            numericBoxMaxUVW_ValueChanged(sender, e);

            UpdatePlaneIndices();                                                                                                                 // 260421Cl 結晶切替時に4指数表示を更新

            if (SkipDrawing) return;

            if (FormStructureViewer != null && FormStructureViewer.Visible)
                FormStructureViewer.SetGLObjects(crystalControl.Crystal);

            if (FormStereonet != null && FormStereonet.Visible)
                FormStereonet.SetCrystal();

            if (FormDiffractionSimulator != null && FormDiffractionSimulator.Visible)
                FormDiffractionSimulator.SetCrystal();

            if (FormSpotIDv2 != null && FormSpotIDv2.Visible)
                FormSpotIDv2.SetCrystal();

            if (FormRotation != null && FormRotation.Visible)
                FormRotation.SetRotation();

            if (FormImageSimulator != null && FormImageSimulator.Visible)
                FormImageSimulator.RotationChanged();

            if (FormEBSD != null && FormEBSD.Visible)
                FormEBSD.SetCrystal();
            else FormEBSD?.InvalidateIndexingResults(); // 270102Cl 追加: 較正の途中で EBSD の画面を閉じて結晶を替えると、前の結晶の方位が新しい結晶に入っていた

            ResetAxes();
        }
    }
    #endregion

    #region リストボックス関連

    // 260520Cl 改名: 内部命名を表示テキスト/機能に一致 — buttonUpper→buttonUp, buttonLower→buttonDown, buttonChange→buttonReplace (ハンドラ ButtonUpper_Click→ButtonUp_Click / ButtonLower_Click→ButtonDown_Click も)
    private void ButtonUp_Click(object sender, EventArgs e) => MoveUp();

    public void MoveUp()
    {
        var n = listBox.SelectedIndex;
        if (n <= 0) return;
        object o = listBox.SelectedItem;
        //listBox.Items.Remove(listBox.SelectedItem); // 261105Cl 変更前
        // 261105Cl 変更 (監査 A17): 行番号で消す。Remove(object) は Crystal.Equals (内容の比較) で最初に一致した行を消すので、
        // 内容が同じ結晶が上にあると、その結晶が消えて選択した結晶が 2 回入っていた
        listBox.Items.RemoveAt(n);
        listBox.Items.Insert(n - 1, o);
        listBox.SelectedIndex = n - 1;
        // 260428Cl Application.DoEvents() を削除 (リスト更新は WinForms 標準で十分)
    }

    private void ButtonDown_Click(object sender, EventArgs e) => MoveDown();
    public void MoveDown()
    {
        int n = listBox.SelectedIndex;
        //if (n >= listBox.Items.Count - 1) return; // 261105Cl 変更前
        if (n < 0 || n >= listBox.Items.Count - 1) return; // 261105Cl 変更: 選択なし (-1) で下の RemoveAt が例外にならないように
        object o = listBox.SelectedItem;
        //listBox.Items.Remove(listBox.SelectedItem); // 261105Cl 変更前
        listBox.Items.RemoveAt(n); // 261105Cl 変更 (監査 A17): 行番号で消す (MoveUp と同じ理由)
        listBox.Items.Insert(n + 1, o);
        listBox.SelectedIndex = n + 1;
        // 260428Cl Application.DoEvents() を削除
    }

    //[DllImport("USER32.DLL", CharSet = CharSet.Unicode)] // 261111Cl 変更前
    //public static extern IntPtr FindWindow(string lpClassName, string lpWindowName);
    [LibraryImport("USER32.DLL", EntryPoint = "FindWindowW", StringMarshalling = StringMarshalling.Utf16)] // 261111Cl 変更: CharSet.Unicode が選んでいた W 版を明示
    public static partial IntPtr FindWindow(string lpClassName, string lpWindowName);

    //[DllImport("USER32.DLL")] // 261111Cl 変更前
    //public static extern bool SetForegroundWindow(IntPtr hWnd);
    [LibraryImport("USER32.DLL")] // 261111Cl 変更
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool SetForegroundWindow(IntPtr hWnd);
    private void ButtonAdd_Click(object sender, EventArgs e)
    {

        //IntPtr calcWindow = FindWindow(null, "Power Automate"); // 261105Cl 変更前 (3 行)
        //if (SetForegroundWindow(calcWindow))
        //    SendKeys.Send("{ENTER}");
        // 261105Cl 変更 (監査 A15): 作者の自動化 (Power Automate) 用の処理をデバッグビルドだけに限る。配布版では、利用者が「Power Automate」の
        // 窓を開いていると、Add を押すたびにその窓が前面に出て Enter が送られていた (フローの実行などの操作になりうる)
        if (AssemblyState.IsDebug)
        {
            IntPtr calcWindow = FindWindow(null, "Power Automate");
            if (SetForegroundWindow(calcWindow))
                SendKeys.Send("{ENTER}");
        }

        AddCrystal();
    }

    public void AddCrystal()
    {
        if (crystalControl.StrainControlVisible) return;

        var previous = crystalControl.Crystal; // 261126Cl 追加
        crystalControl.GenerateFromInterface();
        // 261126Cl 追加 (codex2 査読 s13 中 3): 生成に失敗 (不正な格子) すると前の結晶がそのまま残る。それを足すと同じ結晶の参照がリストの 2 行に入り、
        //  編集・Spot ID の照合で行を区別できなくなる
        if (ReferenceEquals(previous, crystalControl.Crystal)) return;
        if (crystalControl.Crystal != null)
            listBox.Items.Add(crystalControl.Crystal);
        // listBox.SelectedIndex = listBox.Items.Count - 1; // 261231Cl 変更前
        SelectedCrystalIndex = listBox.Items.Count - 1; // 261231Cl 変更: 複数選択のときも、足した結晶を表示する
        // 260428Cl Application.DoEvents() を削除
    }

    private void buttonDuplicate_Click(object sender, EventArgs e) => DuplicateCrystal();

    //public void DuplicateCrystal() // 261105Cl 変更前
    /// <param name="index">261105Cl 追加: 複製する行 (省略時は今の選択行)。右クリックのメニューは右クリックした行を渡す (監査 #24)</param>
    public void DuplicateCrystal(int index = -1)
    {
        //if (listBox.SelectedIndex < 0) return; // 261105Cl 変更前 (2 行)
        //var c = (Crystal)listBox.SelectedItem;
        var n = (uint)index < (uint)listBox.Items.Count ? index : listBox.SelectedIndex; // 261105Cl 変更
        if (n < 0) return;
        var c = (Crystal)listBox.Items[n];
        var newCrystal = new Crystal(c);

        //var index = newCrystal.Name.LastIndexOf(" #"); // 261105Cl 変更前 (3 行。引数の index と名前が重なるので sharp に)
        //if (index >= 0 && int.TryParse(newCrystal.Name[(index + 2)..], out int num))
        //    newCrystal.Name = newCrystal.Name[0..(index + 2)] + (num + 1).ToString();
        var sharp = newCrystal.Name.LastIndexOf(" #");
        if (sharp >= 0 && int.TryParse(newCrystal.Name[(sharp + 2)..], out int num))
            newCrystal.Name = newCrystal.Name[0..(sharp + 2)] + (num + 1).ToString();
        else
            newCrystal.Name += " #1";

        //listBox.Items.Insert(listBox.SelectedIndex + 1, newCrystal); // 261105Cl 変更前 (2 行)
        //listBox.SelectedIndex++;
        listBox.Items.Insert(n + 1, newCrystal); // 261105Cl 変更: 複製元の行のすぐ下に入れて選ぶ
        // listBox.SelectedIndex = n + 1; // 261231Cl 変更前
        SelectedCrystalIndex = n + 1; // 261231Cl 変更: 複数選択のときも、複製した結晶を表示する
        // 260428Cl Application.DoEvents() を削除
    }


    private void ButtonDelete_Click(object sender, EventArgs e) => DeleteCrystal();

    //public void DeleteCrystal() // 261105Cl 変更前
    /// <param name="index">261105Cl 追加: 消す行 (省略時は今の選択行)。右クリックのメニューは右クリックした行を渡す (監査 #24)</param>
    public void DeleteCrystal(int index = -1)
    {
        //if (listBox.SelectedIndex >= 0) // 261105Cl 変更前 (3 行)
        //{
        //    var n = listBox.SelectedIndex;
        //    listBox.Items.Remove(listBox.SelectedItem);
        var n = (uint)index < (uint)listBox.Items.Count ? index : listBox.SelectedIndex; // 261105Cl 変更
        if (n >= 0)
        {
            listBox.Items.RemoveAt(n);
            if (listBox.Items.Count > n)
                listBox.SelectedIndex = n;
            else
                listBox.SelectedIndex = n - 1;
            // 260428Cl Application.DoEvents() を削除
        }
    }

    private void ButtonAllClear_Click(object sender, EventArgs e) => CrystalListClear();
    public void CrystalListClear() => listBox.Items.Clear();

    private void ButtonReplace_Click(object sender, EventArgs e) => ReplaceCrystal();
    public void ReplaceCrystal()
    {
        if (crystalControl.StrainControlVisible) return;

        if (listBox.SelectedIndex < 0) return;

        crystalControl.GenerateFromInterface();

        if (crystalControl.Crystal != null && listBox.SelectedIndex >= 0)
            listBox.Items[listBox.SelectedIndex] = crystalControl.Crystal;
    }


    private void ListBox_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (listBox.SelectedIndex >= 0)
            crystalControl.Crystal = (Crystal)listBox.SelectedItem;
        DrawAxes();
    }

    /// <summary>
    /// (260523Ch) --capture 専用の代表結晶選択。
    /// 通常起動時の初期選択は従来どおり変更しないが、マニュアル/GUI監査用スクリーンショットでは
    /// 初期値の Au だと「重元素かつ単純構造」の絵になり、典型例として偏りやすい。
    /// そのため一括キャプチャ時だけ、結晶リストから Spinel など指定名を含む結晶を探して選択する。
    /// FormTrajectory など FormMain.Crystal を参照して計算するフォームも、この選択結果を代表状態として使う。
    /// </summary>
    /// <param name="preferredName">結晶名に含まれていてほしい文字列。既定は "spinel"。</param>
    /// <returns>指定名を含む結晶を見つけて選択できた場合は true。</returns>
    internal bool PrepareCaptureCrystalSelection(string preferredName = "spinel") // 260919Cl: 外部ハーネスは InternalsVisibleTo で internal のまま使う
    {
        if (string.IsNullOrWhiteSpace(preferredName))
            return false;

        for (var i = 0; i < listBox.Items.Count; i++)
        {
            if (listBox.Items[i] is not Crystal crystal || string.IsNullOrEmpty(crystal.Name))
                continue;

            if (crystal.Name.Contains(preferredName, StringComparison.OrdinalIgnoreCase))
            {
                // SelectedCrystalIndex = 0; // 旧実装相当: --capture では初期選択 Au のまま撮影・計算していた
                SelectedCrystalIndex = i; // (260523Ch) --capture の代表結晶は Spinel にして構造/計算結果を典型例に近づける
                Application.DoEvents();
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// 260523Cl 追加: --capture 用。crystalControl が保持する結晶依存の子フォーム
    /// (FormSymmetryInformation / FormBeamInteraction) を返す。
    /// これらは Crystallography.Controls アセンブリにあり、かつ親から CrystalControl を注入されて
    /// 初めて動く (単独 reflection 生成では Load で NullReferenceException)。そのため --capture の
    /// reflection 列挙では撮れず、spinel 選択済みの FormMain が持つ配線済みインスタンスを GuiCapture へ渡す。
    /// </summary>
    internal IEnumerable<Form> EnumerateCaptureCrystalDependentForms()
    {
        if (crystalControl == null)
            yield break;
        if (crystalControl.FormSymmetryInformation != null)
            yield return crystalControl.FormSymmetryInformation;
        // 260705Cl 追加: group-subgroup 関係ブラウザ (Phase 2)。FormSymmetryInformation の「Group Relations...」ボタンと
        // 同じ経路 (ShowGroupRelations) でインスタンスを用意し、reflection 単独生成 (親結晶なし) を回避する。
        if (crystalControl.FormSymmetryInformation?.ShowGroupRelations() is { } groupRelations)
            yield return groupRelations;
        if (crystalControl.FormBeamInteraction != null)
            yield return crystalControl.FormBeamInteraction;
        // 261105Cl 追加: 化学組成の詳細 (CrystalControl の右クリックから開く)。初めて使う時に作るフォームなので、ここで作らせて
        // 配線済み (CrystalControl = 現在結晶) のインスタンスを撮る (reflection 単独生成だと CrystalControl が無く表が空)
        if (crystalControl.FormChemicalComposition != null)
            yield return crystalControl.FormChemicalComposition;
        // 260524Cl 追加: FormStructureViewer は reflection 単独生成だと formMain=null で結晶が無く、原子タブ等が空で
        // クロップされない。FormMain が保持する配線済みインスタンスを渡すと、Show 時の VisibleChanged で
        // 現在結晶 (spinel) が SetGLObjects され、原子タブ含め代表状態で撮れる (reflection 版を上書き)。
        if (FormStructureViewer != null)
            yield return FormStructureViewer;
        // 260805Cl 追加: 3Dモデル出力ダイアログ (FormExport3DModel) は表示中のメッシュを引数に取るので reflection 単独生成できない。
        // 直前に撮った FormStructureViewer (spinel が SetGLObjects 済み) のスナップショットから組み立てて撮る。
        if (FormStructureViewer?.PrepareCaptureExport3DModelDialog() is { } export3DModel)
            yield return export3DModel;
        // 260524Cl 追加: 回折スポット情報 (FormDiffractionBeamTable) の表は「動力学効果」で計算しないと空になる。
        // FormDiffractionSimulator 側で動力学計算を走らせて配線済みの表を populate し、それを撮る (reflection 単独生成の空表版を上書き)。
        if (FormDiffractionSimulator?.PrepareCaptureSpotInfoForGuiAudit() is { } diffractionSpotInfo)
            yield return diffractionSpotInfo;
    }

    private void listBox_MouseDown(object sender, MouseEventArgs e)
    {
        if (renameTextBox != null && groupBoxCrystalList.Controls.Contains(renameTextBox))
            renameTextBox_Leave(sender, e);

        var index = listBox.IndexFromPoint(e.Location);

        if (e.Button == MouseButtons.Right)
        {
            if ((uint)index < (uint)listBox.Items.Count)
            {
                if (listBox.SelectedIndex != index)
                    listBox.SelectedIndex = index;
                contextMenuTargetIndex = index; // 261105Cl 追加
                contextMenuStripListBox.Show(listBox, e.Location);
            }
        }
    }

    /// <summary>261105Cl 追加 (監査 #24): 右クリックした行。複数選択 (回折シミュレータなどを開いているとき) では SelectedIndex = index が選択に足すだけで、
    /// SelectedIndex を読むと一番上の選択行が返るので、右クリックした結晶でなく先頭の選択結晶が削除・改名・複製・出力されていた。
    /// ClearSelected は多結晶表示の選択も変えるので使わず、対象の行をここに持つ (メニューは listBox_MouseDown からしか開かない)</summary>
    private int contextMenuTargetIndex = -1;

    /// <summary>261105Cl 追加: 右クリックのメニューの対象の行 (無効なら今の選択行)</summary>
    private int ContextTargetIndex => (uint)contextMenuTargetIndex < (uint)listBox.Items.Count ? contextMenuTargetIndex : listBox.SelectedIndex;

    /// <summary>選択結晶をCIF形式で保存</summary>
    //private void exportAsCIFFormatToolStripMenuItem_Click(object sender, EventArgs e) => ExportCIF(); // 261105Cl 変更前 (3 行)
    //private void duplicateToolStripMenuItem_Click(object sender, EventArgs e) => DuplicateCrystal();
    //private void deleteToolStripMenuItem_Click(object sender, EventArgs e) => DeleteCrystal();
    // 261105Cl 変更: 右クリックした行の結晶を対象にする
    private void exportAsCIFFormatToolStripMenuItem_Click(object sender, EventArgs e) => ExportCIF(crystal: ContextTargetIndex >= 0 ? (Crystal)listBox.Items[ContextTargetIndex] : null);

    private void duplicateToolStripMenuItem_Click(object sender, EventArgs e) => DuplicateCrystal(ContextTargetIndex);

    private void deleteToolStripMenuItem_Click(object sender, EventArgs e) => DeleteCrystal(ContextTargetIndex);

    #region リストボックス上で結晶の名前を変更
    TextBox renameTextBox;
    private void renameToolStripMenuItem_Click(object sender, EventArgs e)
    {
        var target = ContextTargetIndex; // 261105Cl 追加 (監査 #24): 右クリックした行 (以前は SelectedIndex = 複数選択では先頭の選択行)
        if (target < 0) return; // 261105Cl 追加
        var pos = new Point(-1, -1);
        for (int x = 0; x < listBox.Width; x += listBox.ColumnWidth)
            for (int y = 0; y < listBox.Height; y += listBox.ItemHeight)
                //if (listBox.SelectedIndex == listBox.IndexFromPoint(x, y)) // 261105Cl 変更前
                if (target == listBox.IndexFromPoint(x, y)) // 261105Cl 変更
                    pos = new Point(x, y);

        if (pos.X < 0) return;

        if (renameTextBox == null)//初回だけ初期化
        {
            renameTextBox = new TextBox()
            {
                BorderStyle = BorderStyle.FixedSingle,
                Font = listBox.Font,
                Margin = new Padding(0),
                Padding = new Padding(0),
                BackColor = Color.LightYellow,
                Size = new Size(listBox.ColumnWidth + 2, listBox.ItemHeight),
            };
            renameTextBox.Leave += renameTextBox_Leave;
            renameTextBox.KeyDown += renameTextBox_KeyDown;
        }
        renameTextBox.Location = new Point(listBox.Location.X + pos.X, listBox.Location.Y + pos.Y);
        //renameTextBox.Text = listBox.SelectedItem.ToString(); // 261105Cl 変更前 (2 行)
        //renameTextBox.Tag = listBox.SelectedIndex;
        renameTextBox.Text = listBox.Items[target].ToString(); // 261105Cl 変更
        //renameTextBox.Tag = target; // 261231Cl 変更前
        renameTextBox.Tag = listBox.Items[target]; // 261231Cl 変更: 行の番号でなく結晶そのものを控える (改名の途中で一覧が入れ替わると、無関係な結晶の名前を書き換えるか、例外になっていた)
        groupBoxCrystalList.Controls.Add(renameTextBox);
        renameTextBox.BringToFront();
        renameTextBox.Focus();
    }
    void renameTextBox_Leave(object sender, EventArgs e)
    {
        // 261231Cl 変更前
        //if (groupBoxCrystalList.Controls.Contains(renameTextBox) && renameTextBox.Tag is int index)
        //{
        //    var crystal = (Crystal)listBox.Items[index];
        //    crystal.Name = renameTextBox.Text;
        //    listBox.Items[index] = crystal;
        //    groupBoxCrystalList.Controls.Remove(renameTextBox);
        //}
        if (groupBoxCrystalList.Controls.Contains(renameTextBox) && renameTextBox.Tag is Crystal crystal) // 261231Cl 変更
        {
            var index = listBox.Items.Cast<object>().ToList().FindIndex(o => ReferenceEquals(o, crystal));
            if (index >= 0) // 一覧に残っているときだけ名前を変える
            {
                crystal.Name = renameTextBox.Text;
                listBox.Items[index] = crystal;
            }
            groupBoxCrystalList.Controls.Remove(renameTextBox);
        }
    }

    void renameTextBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
            renameTextBox_Leave(sender, e);

        if (e.KeyCode == Keys.Escape)
        {
            //renameTextBox.Text = listBox.SelectedItem.ToString(); // 261105Cl 変更前
            // 261231Cl 変更前 (2 行)
            //if (renameTextBox.Tag is int index && (uint)index < (uint)listBox.Items.Count) // 261105Cl 変更: 改名している行の元の名前に戻す
            //    renameTextBox.Text = listBox.Items[index].ToString();
            if (renameTextBox.Tag is Crystal crystal) // 261231Cl 変更
                renameTextBox.Text = crystal.ToString();
            renameTextBox_Leave(sender, e);
        }
    }
    #endregion 

    #endregion リストボックス関連

    #region 結晶リストの読み込み/書き込み
    public void ReadCrystalList(string fileName = "", bool showSelectionDialog = false, bool clearPresentList = false)
    {
        if (fileName == "")
        {
            using var dlg = new OpenFileDialog { Filter = "xml|*.xml" };//260717Cl using 化
            if (dlg.ShowDialog() == DialogResult.OK)
                fileName = dlg.FileName;
            else
                return;
        }

        var list = ConvertCrystalData.ConvertToCrystalList(fileName);
        //if (list == null) // 261105Cl 変更前 (2 行)
        //    return;
        // 261105Cl 変更 (監査 A21): 1 つも読めなければ、選ぶダイアログ (空の一覧) を出さずに知らせる (ダイアログを出す呼び出し = メニューとドロップのときだけ。
        // 起動時の default.xml・マクロは黙って戻る。以前も結晶が 0 個なら何もしなかった)
        if (list == null || list.Length == 0)
        {
            if (showSelectionDialog)
            {
                var name = Path.GetFileName(fileName);
                MessageBox.Show(this, Crystallography.Localization.Loc(
                    en: $"No crystals could be read from {name}.",
                    ja: $"{name} から結晶を読み込めませんでした。",
                    de: $"Aus {name} konnten keine Kristalle gelesen werden.",
                    fr: $"Aucun cristal n'a pu être lu dans {name}.",
                    es: $"No se pudo leer ningún cristal de {name}.",
                    pt: $"Não foi possível ler nenhum cristal de {name}.",
                    it: $"Impossibile leggere cristalli da {name}.",
                    ru: $"Не удалось прочитать кристаллы из {name}.",
                    zhHans: $"无法从 {name} 读取晶体。",
                    zhHant: $"無法從 {name} 讀取晶體。",
                    ko: $"{name}에서 결정을 읽을 수 없습니다."),
                    Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            return;
        }
        var cry = new List<Crystal>(list);//260717Cl 変更: 空 List+AddRange の二段構築を集約
        if (showSelectionDialog)
        {
            using var formCrystalSelection = new FormCrystalSelection { LoadMode = true };//260717Cl using 化
            formCrystalSelection.SetCrystalList(cry);
            formCrystalSelection.Location = new Point(this.Location.X + this.Width / 2 - formCrystalSelection.Width / 2, this.Location.Y + this.Height / 2 - formCrystalSelection.Height / 2);
            if (formCrystalSelection.ShowDialog() == DialogResult.OK)
            {
                cry.Clear();
                cry.AddRange(formCrystalSelection.CheckedCrystalList);
            }
            else return;
        }

        if (cry.Count != 0)
        {
            if (clearPresentList)
                listBox.Items.Clear();

            foreach (var c in cry)
                listBox.Items.Add(c);

            if (listBox.Items.Count > 0)
                listBox.SelectedIndex = 0;
        }
    }

    private void SaveCrystalDataToolStripMenuItem_Click(object sender, EventArgs e)
    {
        var cry = listBox.Items.Cast<Crystal>().ToList();//260717Cl 変更: for ループ構築を Cast().ToList() に

        using var formCrystalSelection = new FormCrystalSelection { LoadMode = false };//260717Cl using 化
        formCrystalSelection.SetCrystalList(cry);
        if (formCrystalSelection.ShowDialog() == DialogResult.OK)
        {
            using var Dlg = new SaveFileDialog { Filter = "xml|*.xml" };//260717Cl using 化
            var saved = true; // 261105Cl 追加
            try
            {
                if (Dlg.ShowDialog() == DialogResult.OK)
                    //ConvertCrystalData.SaveCrystalListXml(formCrystalSelection.CheckedCrystalList, Dlg.FileName); // 261105Cl 変更前
                    // 261105Cl 変更 (監査 A21): 戻り値を見る。SaveCrystalListXml は書けなくても例外を出さず false を返すので、以前は失敗しても黙っていた
                    saved = ConvertCrystalData.SaveCrystalListXml(formCrystalSelection.CheckedCrystalList, Dlg.FileName);
            }
            catch
            {
                // 260617Cl 変更: 日本語固定リテラルは英語(neutral)UIで未翻訳に見えるため英語化 (Phase 0)。本格 localize は Phase 4。
                //MessageBox.Show("Failed to write the file."); // 旧: "ファイルが書き込みません" // 261105Cl 変更前
                saved = false; // 261105Cl 変更: 下で 11 言語の文で知らせる
            }
            if (!saved) // 261105Cl 追加 (監査 A21・A25)
            {
                var name = Path.GetFileName(Dlg.FileName);
                MessageBox.Show(this, Crystallography.Localization.Loc(
                    en: $"Could not write the crystal list to {name}.",
                    ja: $"結晶リストを {name} に書き込めませんでした。",
                    de: $"Die Kristallliste konnte nicht in {name} geschrieben werden.",
                    fr: $"Impossible d'écrire la liste de cristaux dans {name}.",
                    es: $"No se pudo escribir la lista de cristales en {name}.",
                    pt: $"Não foi possível gravar a lista de cristais em {name}.",
                    it: $"Impossibile scrivere l'elenco dei cristalli in {name}.",
                    ru: $"Не удалось записать список кристаллов в {name}.",
                    zhHans: $"无法将晶体列表写入 {name}。",
                    zhHant: $"無法將晶體清單寫入 {name}。",
                    ko: $"결정 목록을 {name}에 쓸 수 없습니다."),
                    Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    #endregion

    #region FileMenu

    private void readCrystalFromCIFOrAMCFileToolStripMenuItem_Click(object sender, EventArgs e) => ReadCrystal();


    //public void ReadCrystal(string fileName = "") // 261125Cl 旧シグネチャ
    /// <returns>261125Cl 追加: 結晶を読み込めたら true (ダイアログを取り消したときも false)</returns>
    public bool ReadCrystal(string fileName = "") // 261125Cl 変更: 成否を返す (マクロが失敗で止まれるように)
    {
        var interactive = fileName == ""; // 261105Cl 追加: ダイアログで選んだときだけ、読めなかったことを画面に出す (マクロは止めない)
        if (fileName == "")
        {
            using var dlg = new OpenFileDialog { Filter = "cif, amc|*.cif;*.amc" };//260717Cl using 化
            if (dlg.ShowDialog() == DialogResult.OK)
                fileName = dlg.FileName;
            else
                //return; // 261125Cl 変更前
                return false; // 261125Cl 変更
        }

        //crystalControl.ReadCrystal(fileName); // 261105Cl 変更前
        //crystalControl.ReadCrystal(fileName, showError: interactive); // 261105Cl 変更 // 261125Cl 変更前
        return crystalControl.ReadCrystal(fileName, showError: interactive); // 261125Cl 変更: 成否を返す
    }

    private void readCrystalDataToolStripMenuItem_Click(object sender, EventArgs e)
    {
        using var dlg = new OpenFileDialog { Filter = "xml, out|*.xml;*.out" };//260717Cl using 化
        if (dlg.ShowDialog() == DialogResult.OK)
            ReadCrystalList(dlg.FileName, true, true);
    }

    private void readCrystalDataAndAddtoolStripMenuItem_Click(object sender, EventArgs e)
    {
        using var dlg = new OpenFileDialog { Filter = "xml, out|*.xml;*.out" };//260717Cl using 化
        if (dlg.ShowDialog() == DialogResult.OK)
            ReadCrystalList(dlg.FileName, true, false);
    }

    private void ToolStripMenuItemReadInitialCrystalList_Click(object sender, EventArgs e)
        => ReadCrystalList(UserAppDataPath + "initial.xml", false, true);

    /// <summary>260622Cl 追加: 現在の UI 言語に対応する GitHub Pages マニュアルの基底 URL を返す。
    /// 英語(HelpCulture=="en")はサイトルート、他言語は /ReciPro/&lt;lang&gt;/ (mkdocs-static-i18n の出力構造)。
    /// マニュアル未整備の言語は SupportedCultures.HelpCulture が "en" のままなので英語マニュアルへ落ちる。</summary>
    public static string HelpBaseUrl()
    {
        var help = Crystallography.SupportedCultures.Current.HelpCulture;
        return help == "en" ? "https://seto77.github.io/ReciPro/" : $"https://seto77.github.io/ReciPro/{help}/";
    }

    /// <summary>261220Cl 追加: 登録マクロをレジストリに保存する (終了時・設定のリセット・AI 連携の設定を開くとき。MCP サーバーは別のプロセスで、保存したものだけを読む)。
    /// このウィンドウで変えていなければ書かない。別の ReciPro が後から保存していたら、このウィンドウでの変更だけをその一覧に加える (MacroList.Merge)</summary>
    private void saveMacros()
    {
        if (Program.NoSave && !Program.McpShow) return;
        // 261220Cl 変更 (codex2 a48 #1-B): 失敗の知らせは、鍵を放してから出す (答えを待つ間、ほかの ReciPro の終了を止めない)
        if (saveMacrosCore() is { } failed && !windowsShutDown)
            MessageBox.Show(this, Crystallography.Localization.Loc(
                en: "The macros could not be saved.", ja: "マクロを保存できませんでした。", de: "Die Makros konnten nicht gespeichert werden.", fr: "Impossible d'enregistrer les macros.", es: "No se pudieron guardar las macros.",
                pt: "Não foi possível salvar as macros.", it: "Impossibile salvare le macro.", ru: "Не удалось сохранить макросы.", zhHans: "无法保存宏。", zhHant: "無法儲存巨集。", ko: "매크로를 저장하지 못했습니다.") + "\r\n" + failed.Message,
                "ReciPro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    /// <summary>261220Cl 追加: saveMacros の本体。保存に失敗しても、終了の残りの処理 (結晶リストの保存など) は続けるので、例外は投げずに返す</summary>
    private Exception saveMacrosCore()
    {
        try
        {
            var mine = FormMacro.UnzipMacros(FormMacro.ZippedMacros);
            if (mine.SequenceEqual(savedMacros)) return null;
            using var gate = new Mutex(false, "ReciPro.SavedMacros", new NamedWaitHandleOptions { CurrentUserOnly = true, CurrentSessionOnly = false });
            var entered = false;
            // 鍵を取れないまま保存すると、ほかのウィンドウが同時に保存したマクロを消しうる (codex2 a43 #1)。ふつうは一瞬で空くので、空かないときだけ利用者に聞く
            while (!entered)
            {
                // Windows の終了は、答えを待って止めない (codex2 a46 #1)。複数の ReciPro が同時に閉じるので少しは待つが、Windows が「応答なし」とみなす 5 秒より短くする
                try { entered = gate.WaitOne(windowsShutDown ? 2000 : 5000); } catch (AbandonedMutexException) { entered = true; }
                if (!entered && windowsShutDown) return null;
                if (!entered && MessageBox.Show(this, Crystallography.Localization.Loc(
                    en: "Another ReciPro window is saving its macros, so the macros added or changed in this window could not be saved. Try again?\r\nIf you choose Cancel, these changes are lost when ReciPro closes.",
                    ja: "別の ReciPro がマクロを保存しているため、このウィンドウで追加・変更したマクロを保存できませんでした。もう一度試しますか？\r\n「キャンセル」を選ぶと、ReciPro を終了したときに変更が失われます。",
                    // 261220Ch: 訳文を更新。
                    de: "Ein anderes ReciPro-Fenster speichert gerade Makros. Die hier hinzugefügten oder geänderten Makros konnten daher nicht gespeichert werden. Erneut versuchen?\r\nBei „Abbrechen“ gehen diese Änderungen beim Beenden von ReciPro verloren.",
                    fr: "Une autre fenêtre de ReciPro est en train d'enregistrer ses macros ; les macros ajoutées ou modifiées dans cette fenêtre n'ont pas pu être enregistrées. Réessayer ?\r\nSi vous choisissez Annuler, ces modifications seront perdues à la fermeture de ReciPro.",
                    es: "Otra ventana de ReciPro está guardando sus macros, por lo que no se pudieron guardar las macros añadidas o modificadas en esta ventana. ¿Reintentar?\r\nSi elige Cancelar, estos cambios se perderán al cerrar ReciPro.",
                    pt: "Outra janela do ReciPro está salvando macros. Não foi possível salvar as macros adicionadas ou alteradas nesta janela. Tentar novamente?\r\nSe clicar em Cancelar, perderá as alterações ao fechar o ReciPro.",
                    it: "Un'altra finestra di ReciPro sta salvando le proprie macro, quindi le macro aggiunte o modificate in questa finestra non sono state salvate. Riprovare?\r\nSe si sceglie Annulla, queste modifiche andranno perse alla chiusura di ReciPro.",
                    ru: "В другом окне ReciPro идёт сохранение макросов. Не удалось сохранить макросы, добавленные или изменённые в этом окне. Повторить попытку?\r\nЕсли нажать «Отмена», при закрытии ReciPro эти изменения будут потеряны.",
                    zhHans: "另一个 ReciPro 窗口正在保存宏。本窗口中新增或修改的宏未能保存。是否重试？\r\n若选择“取消”，关闭 ReciPro 时将丢失这些更改。",
                    zhHant: "另一個 ReciPro 視窗正在儲存巨集，因此本視窗中新增或修改的巨集尚未儲存。要重試嗎？\r\n若選擇「取消」，關閉 ReciPro 時這些變更將會遺失。",
                    ko: "다른 ReciPro 창이 매크로를 저장하고 있어 이 창에서 추가하거나 변경한 매크로를 저장하지 못했습니다. 다시 시도하시겠습니까?\r\n'취소'를 선택하면 ReciPro를 종료할 때 변경 내용이 사라집니다."),
                    "ReciPro", MessageBoxButtons.RetryCancel, MessageBoxIcon.Warning) != DialogResult.Retry) return null;
            }
            try
            {
                using var key = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(@"Software\Crystallography\ReciPro");
                var stored = savedMacros;
                switch (key.GetValue("Macro"))
                {
                    case null or byte[] { Length: 0 }: stored = []; break;
                    case byte[] zipped:
                        try { stored = FormMacro.UnzipMacros(zipped); }
                        catch (Exception ex) when (ex is InvalidOperationException or InvalidDataException) { key.SetValue(UnreadableMacro, zipped); } // 読めない記録は別の名前で残し、このウィンドウの一覧で置き換える
                        break;
                    case var other: key.SetValue(UnreadableMacro, other); break; // 型が違う (codex2 a48 #1-A)
                }
                key.SetValue("Macro", FormMacro.ZipMacros(MacroList.Merge(savedMacros, mine, stored)));
                savedMacros = mine; // 次に比べる相手は、このウィンドウの一覧 (画面の一覧には、ほかで保存したものを加えない)
                return null;
            }
            finally { gate.ReleaseMutex(); }
        }
        catch (Exception ex) when (ex is UnauthorizedAccessException or System.Security.SecurityException or IOException or InvalidOperationException or InvalidDataException or WaitHandleCannotBeOpenedException) { return ex; }
    }
    private const string UnreadableMacro = "Macro_unreadable"; // 261220Cl 追加: 読めなかった登録マクロの記録を残すレジストリの値
    private List<KeyValuePair<string, string>> savedMacros = []; // 261220Cl 追加
    private bool windowsShutDown; // 261220Cl 追加

    // 261213Ch 追加。手動で開いたときだけクライアントを探索する。
    private void toolStripMenuItemMcpSetup_Click(object sender, EventArgs e)
    {
        // using var setup = new FormMcpSetup(); // 261218Cl 変更前 (2 行)
        // setup.RefreshClients();
        using var setup = new global::Crystallography.Mcp.Setup.FormMcpSetup(); // 261218Cl 変更: 登録の窓は Crystallography.Mcp へ移した
        // setup.RefreshClients(Mcp.ReciProMcp.Registration()); // 261220Cl 変更前
        setup.RefreshClients(Mcp.ReciProMcp.Registration(saveMacros)); // 261220Cl 変更: マクロの許可の窓は、この ReciPro で登録・編集したマクロも見せる
        setup.ShowDialog(this);
    }

    private void helpwebToolStripMenuItem_Click(object sender, EventArgs e)
    {
        // 260602Cl: yseto.net 旧 web マニュアル(現在は GitHub Pages への移転スタブ)と同梱の旧 PDF(2023年版) を廃止し、
        //           GitHub Pages のマニュアルを UI 言語別に開くよう変更。
        // 260622Cl: ja/en 二値判定を HelpBaseUrl() (SupportedCultures.HelpCulture 駆動) に統一。
        Process.Start(new ProcessStartInfo(HelpBaseUrl()) { UseShellExecute = true });
    }
    private void hintToolStripMenuItem_Click(object sender, EventArgs e)
    {
        commonDialog.DialogMode = Crystallography.Controls.CommonDialog.DialogModeEnum.Hint;
        commonDialog.Visible = true;

    }
    private void versionHistoryToolStripMenuItem_Click(object sender, EventArgs e)
    {
        commonDialog.DialogMode = Crystallography.Controls.CommonDialog.DialogModeEnum.History;
        commonDialog.Visible = true;
    }

    private void licenseToolStripMenuItem_Click(object sender, EventArgs e)
    {
        commonDialog.DialogMode = Crystallography.Controls.CommonDialog.DialogModeEnum.License;
        commonDialog.Visible = true;
    }

    private void exitToolStripMenuItem_Click(object sender, EventArgs e) => Close();

    //private void toolTipToolStripMenuItem_CheckedChanged(object sender, EventArgs e) => toolTip.Active = toolTipToolStripMenuItem.Checked; // 261105Cl 変更前: 主窓の toolTip だけに効いていた
    private void toolTipToolStripMenuItem_CheckedChanged(object sender, EventArgs e) => FormBase.ShowToolTips = toolTipToolStripMenuItem.Checked; // 261105Cl 変更 (作者の決定 A20): 全フォーム・部品のツールチップに効かせる
    private void toolStripMenuItem1_Click(object sender, EventArgs e) => listBox.Items.Clear();
    private void toolStripMenuItemExportCIF_Click(object sender, EventArgs e) => ExportCIF();

    //public void ExportCIF(string filename = "") // 261105Cl 変更前
    /// <param name="crystal">261105Cl 追加: 出力する結晶 (省略時は今の結晶)。右クリックのメニューは右クリックした行の結晶を渡す (監査 #24)</param>
    public void ExportCIF(string filename = "", Crystal crystal = null)
    {
        crystal ??= Crystal; // 261105Cl 追加
        if (filename == "")
        {
            //using var dlg = new SaveFileDialog { Filter = " *.cif| *.cif", FileName = Crystal.Name + ".cif" };//260717Cl using 化 // 261105Cl 変更前
            using var dlg = new SaveFileDialog { Filter = " *.cif| *.cif", FileName = crystal.Name + ".cif" }; // 261105Cl 変更
            if (dlg.ShowDialog() == DialogResult.OK)
                filename = dlg.FileName;
            else
                return;
        }
        //Crystal.ExportCIF(filename); // 261105Cl 変更前
        crystal.ExportCIF(filename); // 261105Cl 変更
    }


    private void languageToolStripMenuItem_Click(object sender, EventArgs e)
    {
        // 260617Cl 変更: english/japanese 二択固定から、項目の Tag (CultureInfo 名) 駆動の N 言語対応へ (Phase 0)。
        // 260623Cl 変更: 「再起動が必要」の手動再起動から自動再起動方式へ (作者承認・方針 §4-E)。
        //   構築済みフォームの live re-localize は ApplyResources/コード側 Loc/フォント/AutoScale の全再適用が要り
        //   投資対効果が悪いため採らない。代わりに、選択カルチャを CurrentUICulture へ入れてから Application.Restart()
        //   で自分を再起動する。Restart は FormClosing を発火 → Registry(Reg.Mode.Write) が CurrentUICulture.Name を
        //   永続化 → 再起動後の Registry(Reg.Mode.Read) が新言語を復元する、という既存の保存/復元経路にそのまま乗る。
        var culture = Crystallography.SupportedCultures.Resolve(LanguageMenuItemCulture((ToolStripMenuItem)sender));

        // 既に現在の言語を選んだだけなら何もしない (再クリックでの無用な再起動を防ぐ)。
        if (culture.Name == Crystallography.SupportedCultures.Current.Name)
        {
            UpdateLanguageMenuChecks(culture.Name);
            return;
        }

        // 切替には再起動が要る (作業中の状態は失われる) ことを、まだ切り替わっていない現在の言語で確認する。
        var msg = Crystallography.Localization.Loc(
            en: $"Switching the display language to \"{culture.NativeName}\" requires restarting ReciPro.\nUnsaved work will be lost. Restart now?",
            ja: $"表示言語を「{culture.NativeName}」に切り替えるには ReciPro の再起動が必要です。\n保存していない作業は失われます。今すぐ再起動しますか？");
        if (MessageBox.Show(this, msg, Crystallography.Localization.Loc(en: "Change language", ja: "言語の変更"),
                //MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) // 261230Cl 変更前
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes
            || !FormMacro.ConfirmSaveDirty(closing: true)) // 261230Cl 変更: 新しい ReciPro を起動する前に、編集中のマクロを確かめる (起動した後の終了の確認でキャンセルすると 2 つになる)
        {
            // キャンセル: メニューのチェックを現在の言語へ戻す (新言語に先走ってチェックされたままにしない)。
            UpdateLanguageMenuChecks(Crystallography.SupportedCultures.Current.Name);
            return;
        }

        Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(culture.Name);
        UpdateLanguageMenuChecks(culture.Name);
        RestartApplication(Crystallography.Localization.Loc(en: "Change language", ja: "言語の変更")); // 260625Ch Application.Restart() に頼らず、先に新プロセスを起動してから終了する (Restart は新プロセスが起動しない環境があった)
    }

    //260731Cl 変更: ダークモード切替でも使うため RestartApplicationForLanguageChange → RestartApplication へ改名し、
    //エラーダイアログのタイトルを引数化。旧シグネチャ:
    //private void RestartApplicationForLanguageChange()
    private void RestartApplication(string caption)
    {
        // 260625Ch 追加: 新プロセスが起動直後に新言語を読めるよう、FormClosing を待たずに言語値を先行保存する。
        // ここで CurrentUICulture は既に新言語へ切替済み。後続の FormClosing でも同じ値が保存されるため、言語値は競合しない。
        Registry(Reg.Mode.Write);

        var startInfo = new ProcessStartInfo
        {
            FileName = !string.IsNullOrEmpty(Application.ExecutablePath) ? Application.ExecutablePath : Environment.ProcessPath,
            WorkingDirectory = Environment.CurrentDirectory,
            UseShellExecute = true,
        };
#if MD_SANDBOX
        // 261219Cl 追加 (MD Sandbox、作者の目視 12-19 の指摘 5): --md-sandbox で起動していたら、言語・外観の切り替えの再起動でも MD Sandbox の窓を開く
        if (MDSimulation.MdSandbox.Attached) startInfo.Arguments = MDSimulation.MdSandbox.CommandLineArg;
#endif

        try
        {
            if (Process.Start(startInfo) == null)
                throw new InvalidOperationException("Process.Start returned null.");
        }
        catch (Exception ex)
        {
            MessageBox.Show(this,
                Crystallography.Localization.Loc(
                    en: $"Failed to restart ReciPro.\n{ex.Message}",
                    ja: $"ReciPro の再起動に失敗しました。\n{ex.Message}"),
                caption, //260731Cl 変更: 呼び出し元のタイトルを使う (旧: Loc(en: "Change language", ja: "言語の変更"))
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        Close();
    }

    // 260617Cl 追加: 言語メニュー各項目のチェックを現在カルチャに合わせて更新する (Load 時と切替時で共用。Phase 0)。
    private void UpdateLanguageMenuChecks(string currentName)
    {
        foreach (ToolStripItem it in languageToolStripMenuItem.DropDownItems)
            if (it is ToolStripMenuItem mi)
                mi.Checked = LanguageMenuItemCulture(mi) == currentName;
    }

    // 260618Cl 追加: 言語メニュー項目を中央 allow-list (SupportedCultures) から動的生成する (多言語化 §11.4 step6)。
    //   Released=true の言語だけを各々の自言語表記 (NativeName) で並べ、Tag に CultureInfo 名を入れて
    //   既存の Tag 駆動の切替 (languageToolStripMenuItem_Click) / チェック更新 (UpdateLanguageMenuChecks) に乗せる。
    //   → 言語を増やすときは SupportedCultures.cs で Released=true にするだけでメニューに出る (Designer 編集不要)。
    //   260623Cl: 切替は自動再起動方式になった (languageToolStripMenuItem_Click が確認の上 RestartApplication())。
    //   そのため各項目は自言語表記のみにする (旧: "(requires restart)" 注記付き → 再起動の案内は確認ダイアログへ移譲)。 (261230Cl 訂正)
    private void PopulateLanguageMenu()
    {
        languageToolStripMenuItem.DropDownItems.Clear();
        foreach (var c in Crystallography.SupportedCultures.All)
        {
            if (!c.Released)
                continue;
            //260623Cl 旧: var item = new ToolStripMenuItem($"{c.NativeName} (requires restart)") { ... };
            var item = new ToolStripMenuItem(c.NativeName) { Tag = c.Name, Name = c.Name + "ToolStripMenuItem" };
            item.Click += languageToolStripMenuItem_Click;
            languageToolStripMenuItem.DropDownItems.Add(item);
        }
    }

    // 260617Cl 追加 / 260618Cl: 言語メニュー項目が表すカルチャ名。PopulateLanguageMenu が生成する項目は
    //   Tag (CultureInfo 名) を必ず持つ。Name からの english/japanese 解決は旧 Designer 項目向けの後方互換。
    private static string LanguageMenuItemCulture(ToolStripMenuItem item)
        => (item.Tag as string) ?? (item.Name.Contains("english") ? "en" : item.Name.Contains("japanese") ? "ja" : null);
    private void githubPageToolStripMenuItem_Click(object sender, EventArgs e)
        => Process.Start(new ProcessStartInfo("https://github.com/seto77/ReciPro") { UseShellExecute = true });
    private void reportBugsRequestsOrCommentsToolStripMenuItem1_Click(object sender, EventArgs e)
        => Process.Start(new ProcessStartInfo("https://github.com/seto77/ReciPro/issues") { UseShellExecute = true });
    // 260602Cl: githubWikiToolStripMenuItem("Help (Manual)") は helpweb("使い方(WEB)") と同一の GitHub Pages を開く重複だったため削除。helpweb 側に統合。


    //260421Cl 追加: メニューチェック変更ハンドラ (Designer からバインド)
    private void toolStripMenuItemUseMillerBravais_CheckedChanged(object sender, EventArgs e)
    {
        UpdatePlaneIndices();
        FormSpotIDv2?.UpdatePlaneIndices(); // 270102Cl 追加
        // 現在の結晶が 4 指数非対応の場合、トグルしても描画結果は変わらないので Draw() 省略    // 260422Cl
        if (FormDiffractionSimulator != null && FormDiffractionSimulator.Visible && MillerBravaisActive)
            FormDiffractionSimulator.Draw();
    }

    // 260613Cl 追加: イオン散乱因子 (Peng IonFull) の有効/無効切替。BetheMethod.ElasticIonModel は static (全結晶の getU が参照)。
    // 動力学計算は開始時に uDictionary を Clear するが、計算せず表示だけ更新する経路 (SpotInfo 等) のため現結晶のキャッシュもここで破棄する。
    private bool ionMenuReady = false;// 起動時の Registry 復元では Σq 警告を出さないためのフラグ
    private void toolStripMenuItemIonicScattering_CheckedChanged(object sender, EventArgs e)
    {
        BetheMethod.ElasticIonModel = UseIonicScattering ? ElasticIonModel.IonFull : ElasticIonModel.Neutral;
        Crystal?.Bethe?.ClearUCache();
        // 260614Cl IonFull の g≠0 単極子は電荷中性 (Σq=0) を前提とする。非中性結晶では getU が自動的に単極子を落とし
        //   有限部分のみ (IonScreened) にフォールバックする。ここでは「そう振る舞う」ことをユーザーに知らせる (起動時の復元では出さない)。
        if (ionMenuReady && UseIonicScattering && Crystal?.Bethe != null)
        {
            double q = Crystal.Bethe.NetCellCharge();
            if (Math.Abs(q) > 1e-6)
            {
                bool ja = Thread.CurrentThread.CurrentUICulture.Name == "ja";
                MessageBox.Show(this,
                    ja ? $"単位胞の正味電荷が 0 ではありません (Σq = {q.ToString("+0.###;-0.###")})。\ng≠0 の単極子項は電荷中性 (Σq=0) を前提とするため、この結晶では単極子を加えず、割当イオンの有限部分のみ (遮蔽イオン形) で動力学計算します。"
                       : $"The unit cell is not charge-neutral (Σq = {q.ToString("+0.###;-0.###")}).\nThe g≠0 monopole term assumes a neutral cell (Σq = 0), so for this crystal the monopole is dropped and only the finite ionic parts (screened-ion form) are used in the dynamical calculation.",
                    ja ? "イオン散乱因子" : "Ionic scattering factor", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        FormImageSimulator?.CalculateInsideSpotInfo(false); // 261212Cl 追加: HRTEM のスポットの表と本数 (画面が閉じていれば何もしない)
        // 261212Cl 追加 (束 S1.4): 回折の窓も描き直す (吸収の形の切り替えと同じ)。以前は次に描き直すまで、切り替える前の因子の絵が残った
        if (FormDiffractionSimulator != null && FormDiffractionSimulator.Visible)
            FormDiffractionSimulator.Draw();
        if (FormEBSD != null && FormEBSD.Visible) FormEBSD.SetCrystal(); // 270102Cl 追加: 切り替える前の因子のマスターパターンで、表示と探索を続けていた (画面を開き直したときは捨てていた)
    }

    // 261201Cl 追加 (B1): 吸収の形の切替。BetheMethod.AnisotropicAbsorption は static で、SAED・HRTEM・PED が計算の始めに読む (固有解の使い回しの条件に入っている)。
    //  ほかの計算 (CBED・STEM・EBSD など) と等方の結晶の値は変わらない。回折シミュレータが開いていれば描き直す (動力学の SAED・PED の反射を新しい形で計算する)
    //  261202Cl 追記 (B1 の続き): CBED (LACBED・Spot ID の動力学の精密化を含む) も受理のときに読む。CBED の画面は結果の鍵に入れたので、切り替えた後の古い円盤は今の結果にしない (計算し直す)。STEM・EBSD は従来のまま
    //  261207Cl 追記 (B1 の STEM): STEM のプローブの伝播も受理のときに読む (環状の検出器の TDS と EDX の核は従来のまま。261222Cl: 入射方向別の検出器の TDS の核もこの設定に従い、行列共有の既定の核 (momentum) は常にテンソル、local の核はこの設定に従う)。STEM の像は実行ごとに作り直すので、切り替えた後は計算し直す。EBSD は従来のまま
    private void toolStripMenuItemTensorAbsorption_CheckedChanged(object sender, EventArgs e)
    {
        BetheMethod.AnisotropicAbsorption = UseTensorAbsorption ? AnisotropicAbsorptionModel.Tensor : AnisotropicAbsorptionModel.DirectionalB;
        FormImageSimulator?.CalculateInsideSpotInfo(false); // 261212Cl 追加: HRTEM のスポットの表の U'g・Φ (画面が閉じていれば何もしない)
        if (FormDiffractionSimulator != null && FormDiffractionSimulator.Visible)
            FormDiffractionSimulator.Draw();
    }

    // 260428Cl 追加: ダークモード切替ハンドラ。レジストリに保存し、再起動を促す。
    // Application.SetColorMode は Run 後にも呼べるが、既存コントロールの色は完全には更新されないため、再起動推奨。
    // 260731Cl 変更: 手動再起動 (促すのみ) から言語切替と同じ自動再起動方式へ。確認の上、値を保存して新プロセス起動→Close。
    // キャンセル時はチェックを元へ戻す (イベントを外してから戻すのは Load 時の復元と同じ流儀)。 (261230Cl 訂正)
    private void toolStripMenuItemDarkMode_CheckedChanged(object sender, EventArgs e)
    {
        //Program.WriteDarkMode(DarkMode); //260731Cl 変更前
        //Application.SetColorMode(DarkMode ? SystemColorMode.Dark : SystemColorMode.Classic); //260731Cl 変更前
        var caption = Crystallography.Localization.Loc(en: "Dark mode", ja: "ダークモード");
        var msg = Crystallography.Localization.Loc(
            en: $"Switching to {(DarkMode ? "dark" : "light")} mode requires restarting ReciPro.\nUnsaved work will be lost. Restart now?",
            ja: $"{(DarkMode ? "ダーク" : "ライト")}モードへの切り替えには ReciPro の再起動が必要です。\n保存していない作業は失われます。今すぐ再起動しますか？");
        //if (MessageBox.Show(this, msg, caption, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) // 261230Cl 変更前
        if (MessageBox.Show(this, msg, caption, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes
            || !FormMacro.ConfirmSaveDirty(closing: true)) // 261230Cl 変更: 言語の変更と同じ
        {
            toolStripMenuItemDarkMode.CheckedChanged -= toolStripMenuItemDarkMode_CheckedChanged;
            DarkMode = !DarkMode;
            toolStripMenuItemDarkMode.CheckedChanged += toolStripMenuItemDarkMode_CheckedChanged;
            return;
        }
        Program.WriteDarkMode(DarkMode);
        RestartApplication(caption);
    }

    // 260723Cl 追加: 外部マクロ命令の Named Pipe リスナーの ON/OFF (Load 中の Registry 復元では発火させず Load 末尾で一括開始)。
    // リスナーは 1 インスタンス = 1 回の Start の使い捨て (新旧スレッドで stopping フラグを共有しないため, codex 指摘)
    private void toolStripMenuItemMacroPipeListener_CheckedChanged(object sender, EventArgs e)
    {
        if (!macroPipeListenerStartAllowed) return;
        if (MacroPipeListenerEnabled)
            (macroPipeListener = new MacroPipeListener(this)).Start();
        else
        {
            var old = macroPipeListener;
            macroPipeListener = null;
            old?.Stop();
        }
    }

    #endregion FileMenu

    #region キーストロークイベント
    //260801Cl 変更: ウィンドウ開閉ショートカット (Ctrl+Shift+D/V/S/T) と Ctrl 二度押しの電卓表示を廃止 (作者判断)。
    //D/V/S/T は toolStripButtonXxx.Checked を反転するだけで、それらのボタンには CheckedChanged が配線されておらず
    //(開閉の実体は toolStripButtons_MouseDown 側にしかない)、ツールバーの点灯表示だけが実状態とズレる no-op だった。
    //Ctrl 二度押しは判定が `else if (e.Control)` で Ctrl+C 等でも発火し、かつ起動時間計測・更新ダウンロードと
    //Stopwatch を共有していてダウンロード中の進捗表示を壊していた。
    //旧:
    //    if (e.Control && e.Shift && e.KeyCode == Keys.D)
    //        toolStripButtonDiffractionSingle.Checked = !toolStripButtonDiffractionSingle.Checked;
    //    else if (e.Control && e.Shift && e.KeyCode == Keys.V)
    //        toolStripButtonStructureViewer.Checked = !toolStripButtonStructureViewer.Checked;
    //    else if (e.Control && e.Shift && e.KeyCode == Keys.S)
    //        toolStripButtonStereonet.Checked = !toolStripButtonStereonet.Checked;
    //    else if (e.Control && e.Shift && e.KeyCode == Keys.T)
    //        toolStripButtonSpotIDv2.Checked = !toolStripButtonSpotIDv2.Checked;
    //    else if (e.Control)//Ctrlを素早く2回おすと計算機をだす。
    //        if (sw.IsRunning) { sw.Stop(); if (sw.ElapsedMilliseconds < 100) FormCalculator.Visible = !FormCalculator.Visible; sw.Reset(); }
    // 261231Cl 変更: キーの割り当ては Shortcuts.cs の一覧へ移した。以前は KeyDown を主画面と 4 画面に配線していたので、ほかの画面では効かなかった
    //private void FormMain_KeyDown(object sender, KeyEventArgs e)
    //{
    //    //方向キーの制御　　Left = 37,Up = 38,Right = 39,Down = 40,
    //    if (e.Control && e.Shift)
    //    {
    /// <summary>261231Cl 追加 (FormMain_KeyDown から): いま押されている矢印キーの向きへ結晶を回す (2 つ同時なら斜め)</summary>
    internal bool RotateByArrowKeys()
    {
        //260801Cl 変更: GetAsyncKeyState の戻り値は最上位ビットが「今押されているか」で、最下位ビットは
        //「前回の呼び出し以降に押されたか」という履歴。旧 `!= 0` は履歴ビットまで拾うため、既に離した矢印で誤って回転していた。
        //旧: bool left = GetAsyncKeyState(37) != 0; (up/right/down も同様)
        //static bool pressed(int vk) => (GetAsyncKeyState(vk) & 0x8000) != 0; // 261231Cl 変更前: Shortcuts.IsKeyDown へ
        //bool left = pressed(37), up = pressed(38), right = pressed(39), down = pressed(40);
        bool left = Shortcuts.IsKeyDown(Keys.Left), up = Shortcuts.IsKeyDown(Keys.Up), right = Shortcuts.IsKeyDown(Keys.Right), down = Shortcuts.IsKeyDown(Keys.Down); // 261231Cl

        var button = (up, down, left, right) switch
        {
            (true, _, true, _) => buttonTopLeft,
            (true, _, _, true) => buttonTopRight,
            (_, true, true, _) => buttonBottomLeft,
            (_, true, _, true) => buttonBottomRight,
            (true, _, _, _) => buttonTop,
            (_, true, _, _) => buttonBottom,
            (_, _, _, true) => buttonRight,
            (_, _, true, _) => buttonLeft,
            _ => null,
        };
        button?.PerformClick();
        return true; //260801Cl: キーを止めないと、結晶名のリネーム入力中などに同じ打鍵で文字選択の拡張が同時に起きる (261231Cl: 戻り値に変更)
    }
    #endregion

    #region マクロメニュー関連
    private void editorToolStripMenuItem_Click(object sender, EventArgs e) => FormMacro.Visible = true;

    public void SetMacroToMenu(string[] name)
    {
        if (macroToolStripMenuItem.DropDownItems.Count == 1)
            macroToolStripMenuItem.DropDownItems.Add(new ToolStripSeparator());
        for (int i = macroToolStripMenuItem.DropDownItems.Count - 1; i > 1; i--)
            macroToolStripMenuItem.DropDownItems.RemoveAt(i);

        for (int i = 0; i < name.Length; i++)
        {
            var item = new ToolStripMenuItem(name[i]) { Name = name[i] };
            item.Click += macroMenuItem_Click;
            macroToolStripMenuItem.DropDownItems.Add(item);
        }
    }
    //void macroMenuItem_Click(object sender, EventArgs e) => FormMacro.RunMacroName(((ToolStripMenuItem)sender).Name, false); // 261230Cl 変更前
    void macroMenuItem_Click(object sender, EventArgs e)
    {
        if (!FormMacro.WarnIfRunning()) // 261230Cl 変更: マクロの実行中 (ステップの待ち・計算の途中) は、別のマクロを始めない
            FormMacro.RunMacroName(((ToolStripMenuItem)sender).Name, false);
    }

    #endregion

    #region ドラッグドロップ
    private void FormMain_DragDrop(object sender, DragEventArgs e)
    {
        var fileName = (string[])e.Data.GetData(DataFormats.FileDrop, false);
        if (fileName.Length == 1)
        {
            //260718Cl 変更: ToLower().EndsWith を拡張子の OrdinalIgnoreCase 判定に (CurrentCulture 非依存・一時文字列削減)
            var ext = Path.GetExtension(fileName[0]);
            //if (ext.Equals(".xml", StringComparison.OrdinalIgnoreCase) || ext.Equals(".out", StringComparison.OrdinalIgnoreCase) || ext.Equals(".cdb2", StringComparison.OrdinalIgnoreCase)) // 261105Cl 変更前
            // 261105Cl 変更 (監査 A21): .cdb2 (旧形式の結晶データベース) は結晶リストとして読めない (ConvertToCrystalList が扱うのは .xml と SMAP の .out だけ) ので受け付けない。
            // 以前は確認を出した後、空の選択ダイアログになっていた
            if (ext.Equals(".xml", StringComparison.OrdinalIgnoreCase) || ext.Equals(".out", StringComparison.OrdinalIgnoreCase))
            {
                //var dr = MessageBox.Show(this, "Read the list as a new list (if select 'No', add the list to the end of the present one", // 261105Cl 変更前 (2 行)
                //    "Option", MessageBoxButtons.YesNoCancel);
                // 261105Cl 変更 (監査 A25): 英語だけで括弧も閉じていなかった文を 11 言語に
                var dr = MessageBox.Show(this, Crystallography.Localization.Loc(
                    en: "Replace the present crystal list with the dropped list?\nYes: replace the list.  No: add its crystals to the end of the present list.",
                    ja: "ドロップした結晶リストで今のリストを置き換えますか？\nはい: 置き換えます。  いいえ: 今のリストの末尾に追加します。",
                    de: "Die aktuelle Kristallliste durch die abgelegte Liste ersetzen?\nJa: Liste ersetzen.  Nein: Kristalle am Ende der aktuellen Liste anfügen.",
                    fr: "Remplacer la liste de cristaux actuelle par la liste déposée ?\nOui : remplacer la liste.  Non : ajouter ses cristaux à la fin de la liste actuelle.",
                    es: "¿Reemplazar la lista de cristales actual por la lista soltada?\nSí: reemplazar la lista.  No: añadir sus cristales al final de la lista actual.",
                    pt: "Substituir a lista de cristais atual pela lista solta?\nSim: substituir a lista.  Não: adicionar os cristais ao fim da lista atual.",
                    it: "Sostituire l'elenco dei cristalli attuale con l'elenco trascinato?\nSì: sostituisce l'elenco.  No: aggiunge i cristalli alla fine dell'elenco attuale.",
                    ru: "Заменить текущий список кристаллов перетащенным списком?\nДа: заменить список.  Нет: добавить его кристаллы в конец текущего списка.",
                    zhHans: "用拖入的晶体列表替换当前列表吗？\n是：替换列表。  否：将其中的晶体添加到当前列表末尾。",
                    zhHant: "要以拖放的晶體清單取代目前的清單嗎？\n是：取代清單。  否：將其中的晶體加到目前清單的末尾。",
                    ko: "현재 결정 목록을 끌어 놓은 목록으로 바꾸시겠습니까?\n예: 목록을 바꿉니다.  아니요: 그 결정들을 현재 목록의 끝에 추가합니다."),
                    Crystallography.Localization.Loc(en: "Read crystal list", ja: "結晶リストの読み込み", de: "Kristallliste lesen", fr: "Lire la liste de cristaux",
                        es: "Leer lista de cristales", pt: "Ler lista de cristais", it: "Leggi elenco cristalli", ru: "Чтение списка кристаллов",
                        zhHans: "读取晶体列表", zhHant: "讀取晶體清單", ko: "결정 목록 읽기"),
                    MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (dr == DialogResult.Cancel)
                    return;
                else if (dr == DialogResult.Yes)
                    ReadCrystalList(fileName[0], true, true);
                else
                    ReadCrystalList(fileName[0], true, false);
            }
            else if (ext.Equals(".cif", StringComparison.OrdinalIgnoreCase) || ext.Equals(".amc", StringComparison.OrdinalIgnoreCase))
            {
                crystalControl.FormCrystal_DragDrop(sender, e);
            }
            else // 261230Cl 追加: ほかの種類のファイルは黙って捨てていたので、読める形式を知らせる
            {
                var name = Path.GetFileName(fileName[0]);
                MessageBox.Show(this, Crystallography.Localization.Loc(
                    en: $"{name} cannot be read here. Drop a CIF file (.cif), an AMC file (.amc) or a crystal list (.xml, .out).",
                    ja: $"{name} は読み込めません。CIF (.cif)、AMC (.amc)、結晶リスト (.xml、.out) のファイルをドロップしてください。",
                    de: $"{name} kann hier nicht gelesen werden. Legen Sie eine CIF-Datei (.cif), eine AMC-Datei (.amc) oder eine Kristallliste (.xml, .out) ab.",
                    fr: $"Impossible de lire {name} ici. Déposez un fichier CIF (.cif), un fichier AMC (.amc) ou une liste de cristaux (.xml, .out).",
                    es: $"{name} no se puede leer aquí. Suelte un archivo CIF (.cif), un archivo AMC (.amc) o una lista de cristales (.xml, .out).",
                    pt: $"{name} não pode ser lido aqui. Solte um arquivo CIF (.cif), um arquivo AMC (.amc) ou uma lista de cristais (.xml, .out).",
                    it: $"Impossibile leggere {name} qui. Trascinare un file CIF (.cif), un file AMC (.amc) o un elenco di cristalli (.xml, .out).",
                    ru: $"Здесь нельзя прочитать {name}. Перетащите файл CIF (.cif), файл AMC (.amc) или список кристаллов (.xml, .out).",
                    zhHans: $"无法在此读取 {name}。请拖入 CIF 文件 (.cif)、AMC 文件 (.amc) 或晶体列表 (.xml、.out)。",
                    zhHant: $"無法在此讀取 {name}。請拖放 CIF 檔案 (.cif)、AMC 檔案 (.amc) 或晶體清單 (.xml、.out)。",
                    ko: $"{name}은(는) 여기에서 읽을 수 없습니다. CIF 파일(.cif), AMC 파일(.amc) 또는 결정 목록(.xml, .out)을 끌어 놓으십시오."),
                    Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        else // 261231Cl 追加: 複数のファイルは黙って捨てていたので、1 つずつと知らせる
            MessageBox.Show(this, Crystallography.Localization.Loc(en: "Drop one file at a time.", ja: "ファイルは 1 つずつドロップしてください。", de: "Legen Sie die Dateien einzeln ab.",
                fr: "Déposez un seul fichier à la fois.", es: "Suelte los archivos de uno en uno.", pt: "Solte um arquivo de cada vez.", it: "Trascinare un file alla volta.",
                ru: "Перетаскивайте файлы по одному.", zhHans: "请一次只拖入一个文件。", zhHant: "請一次只拖放一個檔案。", ko: "파일은 한 번에 하나씩 끌어 놓으십시오."),
                Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void FormMain_DragEnter(object sender, DragEventArgs e)
        => e.Effect = (e.Data.GetData(DataFormats.FileDrop) != null) ? DragDropEffects.Copy : DragDropEffects.None;

    #endregion

    #region ProgramUpdates

    //260805Cl 追加: Portable ZIP 版判定 (README-PORTABLE.txt の同梱有無。release.yml / build-arm64-portable.yml が同梱する)
    //private static readonly bool IsPortable = File.Exists(Path.Combine(AppContext.BaseDirectory, "README-PORTABLE.txt")); // 261217Cl 変更前
    internal static readonly bool IsPortable = File.Exists(Path.Combine(AppContext.BaseDirectory, "README-PORTABLE.txt")); // 261217Cl 変更: 登録の窓 (FormMcpSetup) からも使う

    //260317Cl WebClient→HttpClient (ProgramUpdates.DownloadFileWithProgressAsync使用)
    //private void checkUpdatesToolStripMenuItem_Click(object sender, EventArgs e)
    private bool checkingUpdates; // 261111Cl 追加: 確認中の二重起動を防ぐ (旧は確認中 UI が止まっていたので二重には起きなかった)

    private async void checkUpdatesToolStripMenuItem_Click(object sender, EventArgs e)
    {
        if (checkingUpdates) return; // 261111Cl 追加
        toolStripProgressBar.Visible = !IsPortable; //260805Cl 変更: portable はダウンロード進捗が無い (旧: = true)

        //260613Cl アセット改名 (作者決定): 新クライアントは新名称 (ReciPro-setup.msi / ReciPro-setup_arm64.msi) を明示参照する。
        //         旧名 ReciProSetup.msi は旧クライアント (installerAsset 空 = ProgramUpdates 既定の {software}Setup.msi) の
        //         自動更新互換のため release に同一バイトのコピーとして数年間併置される (release.yml)
        var installerAsset = RuntimeInformation.ProcessArchitecture == Architecture.Arm64 ? "ReciPro-setup_arm64.msi" : "ReciPro-setup.msi";
        //260805Cl IsPortable 引数追加: Portable ZIP 版は新版があってもインストーラを DL せず、最新リリースページを案内する
        //(var Title, var Message, var NeedUpdate, var URL, var Path) = ProgramUpdates.Check(Version.Software, Version.VersionAndDate, installerAsset, IsPortable); // 261111Cl 変更前
        // 261111Cl 変更: Check は内部で .Result (同期の HTTP 待ち) を使うので、UI スレッドで呼ぶと通信中ずっと画面が止まっていた。
        //  Check は UI に触れない (結果の文字列を返すだけ。メッセージ表示は下のこのメソッド) ので、スレッドプールで呼んで待つ
        checkingUpdates = true;
        (string Title, string Message, bool NeedUpdate, string URL, string Path) result;
        try { result = await Task.Run(() => ProgramUpdates.Check(Version.Software, Version.VersionAndDate, installerAsset, IsPortable)); }
        finally { checkingUpdates = false; }
        (var Title, var Message, var NeedUpdate, var URL, var Path) = result;

        if (!NeedUpdate)
            MessageBox.Show(Message, Title, MessageBoxButtons.OK);
        else if (MessageBox.Show(Message, Title, MessageBoxButtons.YesNo) == DialogResult.Yes)
        {
            //260805Cl 追加: portable 版 (Path 空 = ダウンロード対象なし) は最新リリースページをブラウザで開くだけ
            if (IsPortable)
            {
                Process.Start(new ProcessStartInfo(URL) { UseShellExecute = true });
                return;
            }

            swDownload.Restart(); //260801Cl 変更: 起動時間計測用の sw との共有をやめる (旧: sw.Restart())
            try
            {
                var progress = new Progress<(long Current, long Total, long ElapsedMilliseconds, string Message)>(p => ip.Report(p));
                await ProgramUpdates.DownloadFileWithProgressAsync(URL, Path, progress, swDownload);
                if (!FormMacro.ConfirmSaveDirty(closing: true)) return; // 261230Cl 追加: インストーラを起動する前に、編集中のマクロを確かめる
                if (ProgramUpdates.Execute(Path))
                    Close();
                else
                    MessageBox.Show($"Failed to download {Path}. \r\nSorry!", "Error!");
            }
            catch
            {
                MessageBox.Show($"Failed update check. \r\nServer may be down. \r\nAccess https://github.com/seto77/{Version.Software}/releases/latest", "Error");
            }
        }

    }

    // 261203Cl 廃止 (ここから DownloadAndExtractMklAsync の終わりまで): MKL のダウンロード。MKL の provider を廃止し、大きな密行列の計算は Crystallography.Native が受け持つ
    ////260405Cl 追加: MKLライブラリのダウンロードと有効化
    //private static readonly string[] MklFileNames = ["libMathNetNumericsMKL.dll", "libiomp5md.dll"];
    //private static string MklDirectory => AppDomain.CurrentDomain.BaseDirectory;
    //
    //private static bool MklFilesExist() => MklFileNames.All(f => File.Exists(Path.Combine(MklDirectory, f)));
    //
    ////260711Cl 変更 (作者仕様): 「Use MKL」(CheckOnClick トグル) → 「Download MKL」(クリック=ダウンロード実行) へ。
    ////260712Cl 変更 (codex レビュー反映): DL 直後の provider 即時切替を廃止し「次回起動から有効」方式に。
    ////provider は process-global のため、他フォームの計算 (BackgroundWorker) が走っている最中の切替は危険。
    ////起動時の MathNetProviderManager.Initialize (Program.cs) が次回から自動有効化する。
    ////DL 済みだがロード失敗している環境ではメニューが残る (可視性判定が MklActive ベース) ので、再 DL = 修復の導線になる
    //private async void toolStripMenuItemUseMKL_Click(object sender, EventArgs e)
    //{
    //    var repair = MklFilesExist();//存在するのにここへ来た = 前回ロード失敗 → 再ダウンロードで修復
    //    var result = MessageBox.Show(
    //        repair ? "MKL files exist but failed to load. Re-download Intel MKL native library (~55 MB)?"
    //               : "Download Intel MKL native library (~55 MB)?\r\nOnce downloaded, MKL will be used automatically for large computations (from the next launch).",
    //        //"Download MKL Library", MessageBoxButtons.YesNo, MessageBoxIcon.Question); // 261105Cl 変更前
    //        "Download MKL library", MessageBoxButtons.YesNo, MessageBoxIcon.Question); // 261105Cl 変更 (作者決定 K5: メニュー項目の名前 (sentence case) と揃える)
    //    if (result != DialogResult.Yes)
    //        return;
    //
    //    toolStripMenuItemUseMKL.Enabled = false;//260712Cl 追加 (codex 指摘: 二重クリックによる多重ダウンロード防止)
    //    toolStripProgressBar.Visible = true;
    //    swDownload.Restart(); //260801Cl 変更: 起動時間計測用の sw との共有をやめる (旧: sw.Restart())
    //    try
    //    {
    //        var progress = new Progress<(long Current, long Total, long ElapsedMilliseconds, string Message)>(p => ip.Report(p));
    //        await DownloadAndExtractMklAsync(progress);
    //        toolStripProgressBar.Visible = false;
    //        //260712Cl: 即時有効化はしない (上記コメント参照)。次回起動時に Program.cs の Initialize が有効化する
    //        toolStripStatusLabel.Text = "MKL library downloaded. It will be used automatically from the next launch.";
    //        MessageBox.Show("MKL library was downloaded.\r\nIt will be used automatically for large computations from the next launch.",
    //            //"Download MKL Library", MessageBoxButtons.OK, MessageBoxIcon.Information); // 261105Cl 変更前
    //            "Download MKL library", MessageBoxButtons.OK, MessageBoxIcon.Information); // 261105Cl 変更 (作者決定 K5: メニュー項目の名前 (sentence case) と揃える)
    //        toolStripMenuItemUseMKL.Visible = false;
    //    }
    //    catch (Exception ex)
    //    {
    //        toolStripProgressBar.Visible = false;
    //        MessageBox.Show($"Failed to download MKL library.\r\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    //    }
    //    finally
    //    {
    //        toolStripMenuItemUseMKL.Enabled = true;
    //    }
    //}
    //
    //private static readonly System.Net.Http.HttpClient mklHttpClient = new();
    //
    //private async Task DownloadAndExtractMklAsync(IProgress<(long Current, long Total, long ElapsedMilliseconds, string Message)> progress)
    //{
    //    var nupkgUrl = "https://www.nuget.org/api/v2/package/MathNet.Numerics.MKL.Win-x64/3.0.0";
    //    var tempFile = Path.Combine(Path.GetTempPath(), "MathNet.Numerics.MKL.Win-x64.3.0.0.nupkg");
    //
    //    try
    //    {
    //        // NuGetパッケージをダウンロード
    //        using (var response = await mklHttpClient.GetAsync(new Uri(nupkgUrl), System.Net.Http.HttpCompletionOption.ResponseHeadersRead))
    //        {
    //            response.EnsureSuccessStatusCode();
    //            var totalBytes = response.Content.Headers.ContentLength ?? -1;
    //            using var contentStream = await response.Content.ReadAsStreamAsync();
    //            using var fileStream = new FileStream(tempFile, FileMode.Create, FileAccess.Write, FileShare.None, 8192, true);
    //            var buffer = new byte[8192];
    //            long bytesRead = 0;
    //            int read;
    //            long counter = 0;
    //            while ((read = await contentStream.ReadAsync(buffer)) > 0)
    //            {
    //                await fileStream.WriteAsync(buffer.AsMemory(0, read));
    //                bytesRead += read;
    //                if (counter++ % 10 == 0)
    //                    progress?.Report(ProgramUpdates.ProgressMessage(bytesRead, totalBytes, swDownload));
    //            }
    //        }
    //
    //        // nupkgはZIPファイルなので展開してDLLを取り出す
    //        using var archive = System.IO.Compression.ZipFile.OpenRead(tempFile);
    //        foreach (var fileName in MklFileNames)
    //        {
    //            var entry = archive.GetEntry($"runtimes/win-x64/native/{fileName}");
    //            if (entry != null)
    //            {
    //                var destPath = Path.Combine(MklDirectory, fileName);
    //                using var entryStream = entry.Open();
    //                using var destStream = new FileStream(destPath, FileMode.Create, FileAccess.Write, FileShare.None);
    //                entryStream.CopyTo(destStream);
    //            }
    //        }
    //    }
    //    finally
    //    {
    //        if (File.Exists(tempFile))
    //            File.Delete(tempFile);
    //    }
    //}

    /// <summary>進捗状況を更新 (Progress&lt;T&gt; 経由で UI スレッドから呼ばれる)</summary>
    // 260520Cl digit 引数を廃止 (SetProgress の正準書式に移行し未使用化)
    // 260717Cl 変更: 常に既定値だった sleep/showPercentage/showElapsedTime/showRemainTime 引数と long 版シグネチャを廃し、唯一の呼び出し形であるタプル版に一本化
    // 旧シグネチャ: private void reportProgress(long current, long total, long elapsedMilliseconds, string message, int sleep = 0, bool showPercentage = true, bool showElapsedTime = true, bool showRemainTime = true)
    private void reportProgress((long current, long total, long elapsedMilliseconds, string message) o)
    {
        if (SkipProgressEvent || o.current > o.total)
            return;
        SkipProgressEvent = true;
        try
        {
            // 260520Cl StatusBarHelper.SetProgress に集約 (旧実装は pct/elapsed/remaining を手書き連結)
            var ratio = o.total > 0 ? (double)o.current / o.total : 0;
            StatusBarHelper.SetProgress(toolStripProgressBar, toolStripStatusLabel, ratio, o.message,
                TimeSpan.FromMilliseconds(o.elapsedMilliseconds), showRemaining: true, showPercent: true);
            // 260428Cl Application.DoEvents() を削除 (Progress<T> 経由で UI スレッドにポストされるため不要、再入の元)
        }
        catch (Exception e)
        {
            if (AssemblyState.IsDebug)
                MessageBox.Show(e.Message);
        }
        SkipProgressEvent = false;
    }

    #endregion

    #region 最も近いUVWを検索
    private void labelCurrentIndex_DoubleClick(object sender, EventArgs e)
        => numericBoxMaxUVW.Visible = !numericBoxMaxUVW.Visible;
    private void numericBoxMaxUVW_ValueChanged(object sender, EventArgs e)
    {
        if (Crystal == null || Crystal.A == 0 || Crystal.B == 0 || Crystal.C == 0) return;
        if (Crystal.A_Axis == null)
            Crystal.SetAxis();

        uvwIndices.Clear();

        int limit = numericBoxMaxUVW.ValueInteger;
        for (int u = -limit; u <= limit; u++)
            for (int v = -limit + Math.Abs(u); v <= limit - Math.Abs(u); v++)
                for (int w = -limit + Math.Abs(u) + Math.Abs(v); w <= limit - Math.Abs(u) - Math.Abs(v); w++)
                {
                    //既約 (gcd(u,v,w)==1) のみ採用。260717Cl 変更: 2〜limit/2 の全数割り切り判定 + 単軸別条件を Euclid の互除法に集約 (gcd(0,0,0)=0 で原点も除外)
                    static int Gcd(int a, int b) { while (b != 0) (a, b) = (b, a % b); return a; }
                    if (Gcd(Gcd(Math.Abs(u), Math.Abs(v)), Math.Abs(w)) == 1)
                        uvwIndices.Add((u, v, w, (u * Crystal.A_Axis + v * Crystal.B_Axis + w * Crystal.C_Axis).Length));
                }
        SetNearestUVW();
    }

    private readonly List<(int U, int V, int W, double Length)> uvwIndices = [];

    private void SetNearestUVW()//最も近いuvwを検索
    {
        if (Crystal == null || Crystal.A == 0 || Crystal.B == 0 || Crystal.C == 0) return;
        if (Crystal.A_Axis == null)
            Crystal.SetAxis();

        if (uvwIndices.Count == 0)
            numericBoxMaxUVW_ValueChanged(this, EventArgs.Empty);
        else
        {
            double aZ = (Crystal.RotationMatrix * Crystal.A_Axis).Z, bZ = (Crystal.RotationMatrix * Crystal.B_Axis).Z, cZ = (Crystal.RotationMatrix * Crystal.C_Axis).Z;
            var (U, V, W, _) = uvwIndices.MaxBy(e => (e.U * aZ + e.V * bZ + e.W * cZ) / e.Length);

            CurrentZoneAxis = $"[{U} {V} {W}]";
            labelCurrentIndex.Text = CurrentZoneAxis;
        }
    }
    #endregion

    #region Miller-Bravais (4 指数) 表示の同期

    //260421Cl 追加: UseMillerBravais と晶系に応じて配下フォームの 4 指数表示を更新する。
    // Crystal 変更時 / メニューチェック変更時 などから呼ぶ。
    //260422Cl FormMain/FormMovie の Plane 入力は NumericBox ベースに revert したため、
    // 当時の 4 指数表示の切替対象は FormDiffractionSpotInfo の i 列のみ (今は FormMovie・crystalControl・indexControlPlane なども同期する)。 (261230Cl 訂正)
    //260425Cl FormStereonet / FormImageSimulator も同期対象に追加
    public void UpdatePlaneIndices()
    {
        var active = MillerBravaisActive;
        FormDiffractionSimulator?.UpdatePlaneIndices();
        // 260517Cl 削除: FormStructureViewer.UpdatePlaneIndices() は no-op だったため。crystalControl.MillerBravais の同期で十分。
        FormStereonet?.UpdatePlaneIndices();
        FormImageSimulator?.UpdatePlaneIndices();
        // if (FormMovie != null) FormMovie.MillerBravaisIndex = active; // 260517Cl 追加: FormMovie の i 軸表示も同期させる // (261106Ch) 変更前
        FormMovie?.MillerBravaisIndex = active; // (261106Ch) null 判定付きの単一代入に集約。
        crystalControl.MillerBravais = active;

        indexControlPlane.MillerBravais = active;
        indexControlPlane.BoxWidth = active ? (int)(indexControlAxis.BoxWidth * 0.8) : indexControlAxis.BoxWidth;      // 260424Cl 4指数表示時はI列分の幅を確保するため H/K/L を狭める
        indexControlPlane.UpDownWidth = active ? (int)(indexControlAxis.UpDownWidth * 0.8) : indexControlAxis.UpDownWidth;
    }


    #endregion

    #region 晶帯軸/結晶面 設定
    private void checkBoxFixAxis_CheckedChanged(object sender, EventArgs e)
    {
        if (indexControlAxis.IsZero)
        {
            checkBoxFixAxis.Checked = false;
            return;
        }
        if (checkBoxFixAxis.Checked)
            checkBoxFixePlane.Checked = false;
    }

    private void checkBoxFixPlane_CheckedChanged(object sender, EventArgs e)
    {
        if (indexControlPlane.IsZero)
        {
            checkBoxFixePlane.Checked = false;
            return;
        }
        if (checkBoxFixePlane.Checked)
            checkBoxFixAxis.Checked = false;
    }

    #endregion


}

