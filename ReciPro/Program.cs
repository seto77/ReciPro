global using Crystallography;
global using Crystallography.Controls;
global using System;
using Microsoft.Win32; // 260428Cl 追加: ダークモード設定の読込/書込のため
using System.Linq; // 261231Cl 追加
using System.Windows.Forms;

namespace ReciPro;

internal static class Program
{
    // 260428Cl 追加: ダークモード設定は Application.SetColorMode を Application.Run より前に呼ぶ必要があるため、
    // FormMain.Registry() の Reg.RW (MemoryPack+Brotli) 経路ではなく、独立した DWORD 値として保持する。
    private const string DarkModeRegPath = @"HKEY_CURRENT_USER\Software\Crystallography\ReciPro";
    private const string DarkModeRegName = "DarkMode";
    private const string DarkModeLastAppliedRegName = "DarkModeLastApplied"; //260731Cl 追加: 前回起動時に実際に適用されたモード

    /// <summary>260731Cl 追加: 今回の起動がカラーモード切替後の初回起動なら true。
    /// レジストリ保存された色関連設定を既定色へ破棄する判定に使う (Main 内の SetColorMode 直後に確定)。</summary>
    public static bool ColorModeChangedAtStartup { get; private set; }

    // 260523Cl 追加: GUI 監査用スクショ一括取得モードの起動引数 (Main 内で 2 箇所判定するため定数化)
    private const string CaptureArg = "--capture";

    // 260612Cl 追加: CI 用の起動診断モードの引数 (attach-arm64-experimental.yml の windows-11-arm smoke が使用)
    private const string SmokeArg = "--smoke";

    // 260617Cl 追加: 多言語化のオーバーフロー診断モードの引数 (GuiCapture.Diagnose)。
    private const string DiagnoseArg = "--diagnose";

    //260807Cl 追加: 単一フォームを画面なしで撮る開発者向けモードの引数 (GuiCapture.CaptureSingleForm)
    private const string CaptureFormArg = "--capture-form";

    // 261211Cl 追加: MCP サーバー (AI 連携) の引数。ReciPro.exe --mcp で、画面を出さずに stdio の MCP サーバーとして動く (Mcp/McpHost.cs)
    private const string McpArg = "--mcp";

    /// <summary>261220Cl 追加: run_saved_macro (Mcp/SavedMacroTools.cs) が起こす ReciPro の引数。次の引数が仕事のフォルダー (マクロ・引数・出力の受け渡し)</summary>
    internal const string McpMacroArg = "--mcp-macro";
    /// <summary>261220Cl 追加: show_result (Mcp/ShowResult.cs) が /m と共に渡す印。利用者が見て触るウィンドウだが、終了時に設定と結晶リストを保存しない</summary>
    internal const string McpShowArg = "--mcp-show";
    /// <summary>261220Cl 追加: --mcp-macro の仕事のフォルダー。ほかの起動では null</summary>
    internal static string McpMacroDirectory { get; private set; }
    /// <summary>261220Cl 追加: ReciPro 自身の設定 (レジストリ・Settings)・結晶リスト・登録マクロ・AppData の初期ファイルを保存しない起動 (読むだけ)。
    /// --mcp-macro と、受入試験 (環境変数 RECIPRO_MACRO_TEST_NO_SAVE=1 と /x)。マクロそのものが行うファイルの読み書きは制限しない</summary>
    internal static bool NoSave { get; private set; }
    /// <summary>261220Cl 追加: show_result が開いたウィンドウか。設定と結晶リストは保存しないが、利用者がこのウィンドウで登録したマクロは保存する (ほかのウィンドウの変更とは MacroList.Merge で合わせる)</summary>
    internal static bool McpShow { get; private set; }

    // private static void Main() // 260521Cl 旧シグネチャ (--capture 引数対応のため string[] args を追加)
    [STAThread]
    private static void Main(string[] args)
    {
        // 261211Cl 追加: --mcp は最初に分岐する。stdout を MCP 専用にする前に何も読み込まない・書かない (native の DLL・MathNet の初期化もその後)。
        //   GUI の初期化・レジストリ (ダークモードの記録など) には一切触れない。完全一致の引数だけ (ほかの引数と組み合わせない)
        // 261212Ch 追加。計算専用の子プロセス。専用のパイプで親から 1 件の要求を受け取る。
        if (args is ["--mcp-worker", var jobId, var pipeName])
            Environment.Exit(Mcp.JobWorker.Run(jobId, pipeName));
        if (args.Length >= 1 && args[0] == McpArg)
            // Environment.Exit(Mcp.McpHost.Run(args)); // 261218Cl 変更前
            Environment.Exit(global::Crystallography.Mcp.McpHost.Run(Mcp.ReciProMcp.Create)); // 261218Cl 変更: 共有の McpHost に ReciPro の設定を作る関数を渡す (stdout を守った後に呼ばれる)

        // 261220Cl 追加: 保存しない起動かどうかは、何かを書く前に決める
        if (args is [McpMacroArg, var macroDirectory])
        {
            McpMacroDirectory = macroDirectory;
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException); // 例外の窓を出して答えを待たない (終わって、仕事は失敗になる)
        }
        McpShow = McpMacroDirectory == null && args.Contains(McpShowArg); // 261220Cl 追加
        NoSave = McpMacroDirectory != null || args.Contains(McpShowArg) || Environment.GetEnvironmentVariable("RECIPRO_MACRO_TEST_NO_SAVE") == "1" && args.Contains("/x");

        // 261213Ch 追加。通常の起動処理や設定の保存をせずに、登録画面だけを開く。
        if (args is ["--mcp-setup"])
        {
            if (Environment.GetEnvironmentVariable("RECIPRO_MCP_SETUP_HOME") != null)
            {
                if (Environment.GetEnvironmentVariable("RECIPRO_MCP_SETUP_CULTURE") is string language)
                    System.Globalization.CultureInfo.CurrentUICulture = new(SupportedCultures.Resolve(language).Name);
            }
            else
            {
                using var key = Registry.CurrentUser.OpenSubKey(@"Software\Crystallography\ReciPro");
                if (key != null) Reg.RW(key, Reg.Mode.Read, () => System.Threading.Thread.CurrentThread.CurrentUICulture.Name);
            }
            ApplicationConfiguration.Initialize();
            Application.SetColorMode(ReadDarkMode() ? SystemColorMode.Dark : SystemColorMode.Classic);
            Application.SetDefaultFont(FontHelper.GetUIFont());
            // using var setup = new FormMcpSetup(); // 261218Cl 変更前 (2 行)
            // setup.RefreshClients();
            using var setup = new global::Crystallography.Mcp.Setup.FormMcpSetup(); // 261218Cl 変更: 登録の窓は Crystallography.Mcp へ移した
            setup.RefreshClients(Mcp.ReciProMcp.Registration());
            Application.Run(setup);
            return;
        }

        // 261203Cl 変更前 (MKL 廃止前の設定):
        // 260711Cl 追加 (作者仕様): MathNet provider の一元初期化。MKL native DLL がダウンロード済みなら内側スレッド数 1 で
        // ロードし、大きい bLen の STEM で自動的に MKL EVD が使われる (BetheMethod.MklStemBlenThreshold)。未ダウンロードなら
        // managed を明示。旧: 各 static ctor の無条件 probe が「Use MKL」メニュー状態と食い違っていた (codex 調査)
        // 260712Cl 変更 (codex 指摘): --capture/--diagnose も通常起動と同じ provider 条件になるよう Main 冒頭へ移動
        // 261203Cl 変更: MKL の provider は廃止した (ダウンロードの機能も)。MathNet は常に managed で、大きな密行列の計算は Crystallography.Native の
        //   検査つきの入口が受け持つ (複素 EVD は同梱の ZGEEV か Eigen、CBED の着衣の裾は C/Z GEMM と一般化固有値問題)。
        //   以前にダウンロードされた MKL の DLL が実行フォルダに残っていても、ロードしない・消さない
        // 261203Cl: STEM Auto は旧 MKL の閾値 (MklStemBlenThreshold、撤去) を参照しない。固定核入りの親は実効次元で Eigen / ZGEEV を選ぶ。
        // MathNetProviderManager.Initialize(useMkl: MathNetProviderManager.MklNativeFilesExist()); // 261203Cl 変更前
        MathNetProviderManager.Initialize();

        // 260612Cl 追加: CI 用の起動 smoke。NativeWrapper/Xraylib はロード失敗時に黙って Enabled=false へ
        // フォールバックする型のため、配布前検査として明示的に検査し、結果をファイルへ書き出す
        // (OutputType=WinExe のためコンソール出力は使えない)。GUI は一切起動しない。
        //   ReciPro.exe --smoke [出力ファイル]
        // 終了コード: 0=native・xraylib・glfw が有効で数値の自己検査も合格、2=どれかが不合格 (詳細は出力ファイル参照) (261230Cl 訂正)
        if (args.Length >= 1 && args[0] == SmokeArg)
            RunSmoke(args.Length >= 2 ? args[1] : "smoke-result.txt");

        // 260522Cl 追加 / 260525Cl 改修: --capture の言語指定を SetDefaultFont より前に反映する。
        //   ReciPro.exe --capture [出力ディレクトリ] [カルチャ(en/ja)]   (出力先を明示)
        //   ReciPro.exe --capture [カルチャ(en/ja)]                      (出力先省略=既定の docs/src/assets/cap-*-auto)
        // GetUIFont() / 各フォームの resx ローカライズが CurrentUICulture を参照するため、ここで先に確定させる。
        string captureDir = null, captureCulture = null;  // 260525Cl 追加
        if (args.Length >= 2 && args[0] == CaptureArg)
        {
            // args[1] が対応カルチャ名なら「カルチャのみ指定 (出力先は既定)」、それ以外なら出力先ディレクトリとみなす。
            // 260617Cl 変更: en/ja 固定判定から SupportedCultures 駆動へ (Phase 0。--capture <dir> de 等が通る)。
            // 旧: if (args[1] is "en" or "ja") captureCulture = args[1];
            if (Array.Exists(Crystallography.SupportedCultures.All, c => string.Equals(c.Name, args[1], StringComparison.OrdinalIgnoreCase)))
                captureCulture = args[1];
            else { captureDir = args[1]; captureCulture = args.Length >= 3 ? args[2] : null; }
        }
        // if (args.Length >= 3 && args[0] == CaptureArg) { var ci = new System.Globalization.CultureInfo(args[2]); ... } // 260525Cl 旧: dir 必須だった
        //260807Cl 追加: --capture-form <TypeName> <out.png> [カルチャ] のカルチャ指定。
        //--capture と同じく SetDefaultFont より前に確定させないとフォントとローカライズが噛み合わない
        if (args.Length >= 4 && args[0] == CaptureFormArg
            && Array.Exists(Crystallography.SupportedCultures.All, c => string.Equals(c.Name, args[3], StringComparison.OrdinalIgnoreCase)))
            captureCulture = args[3];

        if (captureCulture != null)
        {
            var ci = new System.Globalization.CultureInfo(captureCulture);
            System.Threading.Thread.CurrentThread.CurrentUICulture = ci;
            System.Globalization.CultureInfo.DefaultThreadCurrentUICulture = ci;
            GuiCapture.ForcedUICulture = ci;
        }

        // 260617Cl 追加: 多言語化のオーバーフロー診断モード。--capture 同様 SetDefaultFont 前に言語を確定させる。
        //   ReciPro.exe --diagnose [カルチャ] [水増し%]
        //   水増し%(疑似ローカライズ): 例 140 で「文字が 40% 長くなったら切れるか」を実翻訳が無くても先出しする。
        bool doDiagnose = false; double diagnoseInflate = 1.0;
        if (args.Length >= 1 && args[0] == DiagnoseArg)
        {
            doDiagnose = true;
            string diagnoseCulture = null;
            if (args.Length >= 2 && Array.Exists(Crystallography.SupportedCultures.All, c => string.Equals(c.Name, args[1], StringComparison.OrdinalIgnoreCase)))
                diagnoseCulture = args[1];
            // 水増し% は、カルチャを伴うなら args[2]、伴わない (= args[1] が数値) なら args[1]。
            var pctArg = diagnoseCulture != null ? (args.Length >= 3 ? args[2] : null) : (args.Length >= 2 ? args[1] : null);
            if (int.TryParse(pctArg, out var pct) && pct > 0) diagnoseInflate = pct / 100.0;
            if (diagnoseCulture != null)
            {
                var ci = new System.Globalization.CultureInfo(diagnoseCulture);
                System.Threading.Thread.CurrentThread.CurrentUICulture = ci;
                System.Globalization.CultureInfo.DefaultThreadCurrentUICulture = ci;
                GuiCapture.ForcedUICulture = ci;
            }
        }

        //Application.EnableVisualStyles(); // 261111Cl 変更前 (以下 3 行)
        ////Application.SetHighDpiMode(HighDpiMode.DpiUnawareGdiScaled); // 260329Cl 変更: csproj の PerMonitorV2 と統一
        //Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
        //Application.SetCompatibleTextRenderingDefault(true);
        // 261111Cl 変更: csproj の ApplicationVisualStyles=true / ApplicationHighDpiMode=PerMonitorV2 / ApplicationUseCompatibleTextRendering=true と
        //  同じ値を手書きしていたので、それらから生成される ApplicationConfiguration.Initialize() に一本化する (呼ぶ 3 つと値は同じ。下の SetColorMode 以降の順は従来どおり)
        ApplicationConfiguration.Initialize();
        // 260428Cl 変更: OS追従ではなくレジストリ保存値による手動切替
        //Application.SetColorMode(SystemColorMode.System);
        //Application.SetColorMode(ReadDarkMode() ? SystemColorMode.Dark : SystemColorMode.Classic); //260731Cl 変更前
        var darkMode = ReadDarkMode(); //260731Cl 変更: 適用値を LastApplied と比較するため一時変数化
        Application.SetColorMode(darkMode ? SystemColorMode.Dark : SystemColorMode.Classic);
        // 260731Cl 追加: カラーモード切替後の「初回起動」判定。前回起動時に実際に適用されたモード (LastApplied) と
        // 今回の適用値が異なる場合のみ true。レジストリ保存された色関連設定の破棄 (FormMain.Registry の Read ガード) に使う。
        // ・ここ (適用点) で記録するので、再起動前にメニューをトグルして元へ戻したケースでは切替扱いにならない。
        // ・LastApplied 未記録 (旧バージョンからの更新直後) は切替扱いにしない。
        ColorModeChangedAtStartup = Registry.GetValue(DarkModeRegPath, DarkModeLastAppliedRegName, null) is int last && (last is 1) != darkMode;
        // Registry.SetValue(DarkModeRegPath, DarkModeLastAppliedRegName, darkMode ? 1 : 0, RegistryValueKind.DWord); // 261212Ch 変更前
        // if (Environment.GetEnvironmentVariable("RECIPRO_MACRO_TEST_NO_SAVE") != "1" || !args.Contains("/x")) // 261212Ch // 261220Cl 変更前
        if (!NoSave) // 261220Cl 変更
            Registry.SetValue(DarkModeRegPath, DarkModeLastAppliedRegName, darkMode ? 1 : 0, RegistryValueKind.DWord);
        // 260428Cl 追加: 言語別 UI フォント (Designer 未指定コントロール用のデフォルト)。
        // Designer/resx で明示指定されたコントロールには適用されない (それらは文字列置換で対応済み)。
        Application.SetDefaultFont(Crystallography.Controls.FontHelper.GetUIFont());

        // 260621Cl 撤去: 多言語化の全体レバー(DefaultValueBoxWidth=54)を廃止。NumericBox の幅モデルを
        // HeaderWidth/FooterWidth/ValueBoxWidth(-1→Fill, >=0→固定幅+本体 AutoSize)へ整理したため、
        // 「全数値欄に最低 54px を強制+ヘッダ自動クリップ」する旧 M2/M3 機構ごと削除した。
        // 最低可読幅が要るフォームは各 NumericBox で ValueBoxWidth を明示設定する。
        //Crystallography.Controls.NumericBox.DefaultValueBoxWidth = 54;

        // 260617Cl 追加: 多言語化のオーバーフロー診断モード本体。通常起動には一切影響しない。
        if (doDiagnose)
        {
            var cult = (GuiCapture.ForcedUICulture ?? System.Threading.Thread.CurrentThread.CurrentUICulture).Name;
            var outFile = System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"recipro-diagnose-{cult}-x{(int)(diagnoseInflate * 100)}.tsv");
            // GuiCapture.Diagnose(outFile, diagnoseInflate); // 260820Cl 旧 (static)
            new GuiCapture().Diagnose(outFile, diagnoseInflate); // 260820Cl: GuiCaptureHarness 派生のインスタンスへ
            Environment.Exit(0);
        }

        // 260521Cl 追加: GUI 監査用スクショ一括取得モード。通常起動 (引数なし) には一切影響しない。
        //   ReciPro.exe --capture [出力ディレクトリ] [カルチャ(en/ja)]
        if (args.Length >= 1 && args[0] == CaptureArg)
        {
            // GuiCapture.Run(captureDir); // 260820Cl 旧 (static)
            new GuiCapture().Run(captureDir);  // 260525Cl: captureDir が null なら docs/src/assets/cap-{en|ja}-auto が既定。260820Cl: インスタンス化
            // GuiCapture.Run(args.Length >= 2 ? args[1] : null); // 260525Cl 旧
            // return; // 旧実装: Main の return だけでは OpenTK/WinForms 周辺スレッドが残り DLL を掴むことがあった
            //Environment.Exit(0); // (260523Ch) --capture 完了後は開発者ツールとしてプロセスを確実に終了させる (この後に到達しないため旧 return; は削除)
            Environment.Exit(Environment.ExitCode); // 261123Cl 変更: ハーネスが画面を取れずに止めたときの 2 を返す (通常は 0)
        }

        //260807Cl 追加: **1 フォームだけを DrawToBitmap で撮る headless モード**。
        //--capture は CopyFromScreen なので対話デスクトップが要り、RDP 切断中・非対話セッションでは
        //撮影が全滅する (実際にそれで新規フォームの目視確認ができなかった)。DrawToBitmap は画面に出さずに
        //撮れるので「フォームが構築でき、レイアウトが崩れていない」ことだけなら画面なしで確認できる。
        //⚠GL / GraphicsBox など WM_PRINT に応じない描画は抜けるので、その種のフォームには使えない。
        //  ReciPro.exe --capture-form <FormTypeName> <出力png> [カルチャ]
        if (args.Length >= 3 && args[0] == CaptureFormArg)
        {
            // GuiCapture.CaptureSingleForm(args[1], args[2]); // 260820Cl 旧 (static)
            new GuiCapture().CaptureSingleForm(args[1], args[2]); // 260820Cl: インスタンス化
            //Environment.Exit(0); // 261124Cl 変更前: フォーム名が無いときハーネスが立てた終了コード 2 を 0 で上書きしていた (codex2 第 2 回 C2-25)
            Environment.Exit(Environment.ExitCode); // 261124Cl 変更: --capture と同じ
        }

        var mainForm = new FormMain(); // 261231Cl 変更: 終了の片づけのため、MD_SANDBOX でない組み立てでも変数に受ける
#if MD_SANDBOX
        // 261217Cl 追加 (MD Sandbox の試作 V1a、codex2 I54-D D305・D306): 旗あり (MdSandbox=true) の組み立てで --md-sandbox のときだけ、主画面を通常どおり起動し、
        //  最初の Shown の後に MD Sandbox の窓を開く (GL の無効化の判定など主画面の起動処理を先に済ませる。MCP・capture などの分岐の順はそのまま)
        if (args is [MDSimulation.MdSandbox.CommandLineArg])
            MDSimulation.MdSandbox.Attach(mainForm);
        // Application.Run(mainForm); // 261231Cl 変更前 (4 行)
        // #else
        // Application.Run(new FormMain());
#endif
        // 261231Cl 追加 (作者の決定): 終了の途中でまれに落ちるのを防ぐ。主画面が閉じ、メッセージループが終わるときに片づける (再現の手順は .project-guidance/reports/codex2_261231_round3/a7.md)
        var (thread, ui) = (Environment.CurrentManagedThreadId, System.Threading.SynchronizationContext.Current as WindowsFormsSynchronizationContext); // ui は、FormMain を作ったときに WinForms が入れたもの
        Application.ThreadExit += (_, _) =>
        {
            if (Environment.CurrentManagedThreadId != thread) return;
            // (1) 閉じた後に計算 (菊池線など) が終わると、await の続きが、もう無い部品へ投稿されて例外になる。Dispose の後の投稿は何もしない
            ui?.Dispose();
            // (2) WinForms が破棄するのは表示中のウィンドウだけ。隠したウィンドウが残ると、プロセスの終了処理の途中で画面読み取りの問い合わせ (WM_GETOBJECT) に答えようとして例外になる
            foreach (var form in Application.OpenForms.Cast<Form>().ToArray())
                try { if (!form.InvokeRequired) form.Dispose(); }
                catch { } // 終わる直前なので、片づけの失敗は知らせない (WinForms の片づけと同じ)
        };
        Application.Run(mainForm);
    }

    // 260612Cl 追加: --smoke の本体。Enabled プロパティの参照が static ctor (DLL ロード + self-test) を
    // 起動するので、これだけで「実機で native/xraylib が本当にロードできるか」の検査になる。
    private static void RunSmoke(string outPath)
    {
        // glfw3.dll は single-file exe のバンドル内にあり、3D フォームを開くまでロードされない。
        // GL コンテキストは作らず glfwInit/Terminate だけで「バンドルから抽出した実物がロード・初期化できる」
        // ことを検査する (codex レビュー指摘: リポ側 DLL の LoadLibrary では配布物の検査にならない)
        var glfwEnabled = false;
        string glfwError;
        try
        {
            glfwEnabled = OpenTK.Windowing.GraphicsLibraryFramework.GLFW.Init();
            if (glfwEnabled)
                OpenTK.Windowing.GraphicsLibraryFramework.GLFW.Terminate();
            glfwError = glfwEnabled ? "" : "glfwInit returned false";
        }
        catch (Exception ex) { glfwError = ex.Message; }

        // 261118Cl 追加 (codex2 第 15 回「配布物の native の数値検査」): 読み込んだ native DLL そのもので検査つきの入口を確かめる
        //   (入口と ABI、正常な EVD・EBSD・CBED、NaN の入力・未収束・特異・あふれを状態で返すこと)。旧い DLL や有限性の判定が畳まれた DLL は False
        var (numericSelfTest, numericSelfTestDetail) = NativeWrapper.NumericSelfTest();

        System.IO.File.WriteAllLines(outPath,
        [
            $"arch={System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture}",
            $"baseDir={AppContext.BaseDirectory}",
            $"nativeEnabled={NativeWrapper.Enabled}",
            $"nativeLibrary={NativeWrapper.LoadedNativeLibrary}",
            $"nativeError={NativeWrapper.LastLoadError}",
            $"xraylibEnabled={Xraylib.Enabled}",
            $"xraylibError={Xraylib.LastLoadError}",
            $"glfwEnabled={glfwEnabled}",
            $"glfwError={glfwError}",
            $"numericChecks={NativeWrapper.NumericChecksAvailable}", // 261118Cl 追加
            $"numericSelfTest={numericSelfTest}", // 261118Cl 追加
            $"numericSelfTestDetail={numericSelfTestDetail}", // 261118Cl 追加
        ]);
        // Environment.Exit(NativeWrapper.Enabled && Xraylib.Enabled && glfwEnabled ? 0 : 2); // 261118Cl 変更前
        Environment.Exit(NativeWrapper.Enabled && Xraylib.Enabled && glfwEnabled && numericSelfTest ? 0 : 2); // 261118Cl 変更: 数値の自己検査も
    }

    // 260428Cl 追加
    public static bool ReadDarkMode()
        => Registry.GetValue(DarkModeRegPath, DarkModeRegName, 0) is 1;

    // 260428Cl 追加
    public static void WriteDarkMode(bool dark)
    {
        // => Registry.SetValue(DarkModeRegPath, DarkModeRegName, dark ? 1 : 0, RegistryValueKind.DWord); // 261220Cl 変更前
        if (!NoSave) // 261220Cl 変更
            Registry.SetValue(DarkModeRegPath, DarkModeRegName, dark ? 1 : 0, RegistryValueKind.DWord);
    }
}
