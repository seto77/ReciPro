#nullable enable
using System;
using System.Collections.Generic; // 261218Cl 追加 (E5)
using System.Windows.Forms;
using Crystallography.MD.Model; // 261218Cl 追加 (E5)
using ReciPro.MDSimulation.Presentation; // 261218Cl 追加 (E5)

namespace ReciPro.MDSimulation;

/// <summary>261217Cl 追加 (MD Sandbox の試作 V1a、設計書 ReciPro_MDサンドボックス_Preview設計_261216.md、codex2 I54-D D305・I54-P P271): 試作の窓の入口。
/// 旗あり (MdSandbox=true) の組み立てで <c>ReciPro.exe --md-sandbox</c> のときだけ使う (旗なしの配布物には、このフォルダごと入らない)。
/// 主画面の最初の Shown の後に MD Sandbox と 3D の窓を開き、主画面のメニューに再表示の項目を 1 つ足す (両方の窓を隠した後に戻るため。
/// 旗なしの配布物に入れないので Designer ではなく実行時に足す。Preview では主画面のボタン・メニューを Designer に置く)。
/// 主画面を閉じたら計算を止め、GL の後片付けをしてから窓を破棄する</summary>
internal static class MdSandbox
{
    /// <summary>261217Cl 追加</summary>
    public const string CommandLineArg = "--md-sandbox";

    static MDViewerController? controller;
    static FormMain? main; // 261219Cl 追加 (A4): 「T の結晶」を足す主画面

    /// <summary>261219Cl 追加 (作者の目視 12-19 の指摘 5): 主画面に入口をつないだ (--md-sandbox で起動した)。再起動で引数を引き継ぐため</summary>
    public static bool Attached => main is not null;

    /// <summary>261217Cl 追加: 主画面に入口をつなぐ (Application.Run の前に呼ぶ)</summary>
    public static void Attach(FormMain main)
    {
        ArgumentNullException.ThrowIfNull(main);
        MdSandbox.main = main; // 261219Cl 追加 (A4)
        var opened = false;
        main.Shown += (_, _) =>
        {
            if (opened) return;
            opened = true;
            if (main.MainMenuStrip is { } menu)
            {
                //var item = new ToolStripMenuItem("MD Sandbox (trial)"); // 261219Cl 変更前 (U1)
                var item = new ToolStripMenuItem(Crystallography.Localization.Loc(en: "MD Sandbox (Preview)", ja: "MD サンドボックス (プレビュー)", de: "MD-Sandbox (Vorschau)",
                    fr: "Bac à sable MD (aperçu)", es: "Entorno MD (vista previa)", pt: "Ambiente MD (prévia)", it: "MD Sandbox (anteprima)", ru: "MD-песочница (предварительная версия)",
                    zhHans: "MD 沙盒 (预览版)", zhHant: "MD 沙盒 (預覽版)", ko: "MD 샌드박스 (미리 보기)")); // 261219Cl 変更 (U1): 11 言語
                item.Click += (_, _) => Show(viewer: false);
                menu.Items.Add(item);
            }
            Show(viewer: true);
        };
        main.FormClosed += (_, _) =>
        {
            controller?.Dispose();
            controller = null;
        };
    }

    /// <summary>261218Cl 追加 (V3a、I67-D D448): 主画面を閉じる操作 (FormMain.OnFormClosing の入口から)。保存の間なら取り消しを要求して閉じるのを保留し true</summary>
    public static bool HoldClose(Form main) => controller?.HoldClose(main) == true;

    static IReadOnlyList<LjElementTable.Entry> table = LjElementTable.Entries; // 261218Cl 追加 (E5): 設定の窓で編集した LJ の表 (このプロセスの間だけ保つ)

    #region 261218Cl 変更前 (I79: 交換の手順を D563・D564・D566 で直した。新しい Setup は下)
    ///// <summary>261218Cl 追加 (多元素化 E5、I76-D D551): 設定の窓を出し、OK なら (実験・開いたファイルがあれば捨ててよいか確かめて) 新しい計画で Controller ごと作り直す。
    ///// 作り直しはクリックの処理を抜けてから (押した釦の窓も破棄するため)。窓の位置と 3D の窓の表示は引き継ぐ</summary>
    //public static void Setup(Form owner)
    //{
    //    if (controller is null) return;
    //    using var dialog = new FormMDSetup(table, controller.ExperimentPlan);
    //    if (dialog.ShowDialog(owner) != DialogResult.OK || dialog.Plan is not { } plan) return;
    //    table = dialog.Table;
    //    if (controller.Source != SandboxSource.Ready && MessageBox.Show(owner, $"Discard the current run and set up:\r\n{FormMDSetup.Describe(plan)}?", "MD Sandbox setup",
    //        MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK) return;
    //    owner.BeginInvoke(() =>
    //    {
    //        if (controller is null) return;
    //        var layout = controller.WindowLayout;
    //        controller.Dispose();
    //        controller = new MDViewerController(plan);
    //        controller.PlaceWindows(layout);
    //        controller.ShowWindows(layout.ViewerShown);
    //    });
    //}
    #endregion

    /// <summary>261218Cl 追加 (多元素化 E5、I76-D D551)、261218Cl 変更 (I79-D D563・D564・D566): 設定の窓を出し、OK なら (実験・開いたファイルがあれば捨ててよいか確かめて)
    /// 新しい計画で Controller ごと作り直す。実験は通常の Reset の経路で止め、止まってから (クリックの処理も抜けてから) 交換する。待つ間は MD Sandbox の窓の操作を止める。
    /// 新しい Controller を先に作り、できてから古いものを破棄する (作れなければ古いものを戻して理由を出す)。編集した表は交換できてから保つ。窓の位置と 3D の窓の表示は引き継ぐ</summary>
    public static void Setup(Form owner)
    {
        if (controller is not { } before || before.FileState != FileOperation.Idle || before.Source == SandboxSource.Stopping) return;
        using var dialog = new FormMDSetup(table, before.ExperimentPlan);
        if (dialog.ShowDialog(owner) != DialogResult.OK || dialog.Plan is not { } plan || !ReferenceEquals(controller, before)) return;
        if (before.Source != SandboxSource.Ready && MessageBox.Show(owner, $"Discard the current run and set up:\r\n{FormMDSetup.Describe(plan)}?", "MD Sandbox setup",
            MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK) return;
        // 確認の間に保存・読み込みが始まった・止め始めた・作り直されたなら、何もしない
        if (!ReferenceEquals(controller, before) || before.FileState != FileOperation.Idle || before.Source == SandboxSource.Stopping) return;
        var edited = dialog.Table;
        before.HoldForSetup(true);
        if (before.Source == SandboxSource.Experiment) before.Reset(); // 通常の停止 (止まるのは Controller の Tick が確かめる)
        var wait = new System.Windows.Forms.Timer { Interval = 50 };
        wait.Tick += (_, _) =>
        {
            if (!ReferenceEquals(controller, before)) // 主画面を閉じた等
            {
                wait.Dispose();
                return;
            }
            if (before.Source is SandboxSource.Stopping or SandboxSource.Experiment) return;
            wait.Dispose();
            var layout = before.WindowLayout;
            MDViewerController next;
            try
            {
                next = new MDViewerController(plan);
            }
            catch (Exception ex)
            {
                before.HoldForSetup(false);
                MessageBox.Show($"The new setup could not be opened; the previous one is kept.\r\n{ex.Message}", "MD Sandbox setup", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            (controller, table) = (next, edited);
            try
            {
                before.Dispose();
                next.PlaceWindows(layout);
                next.ShowWindows(layout.ViewerShown);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"The MD Sandbox windows could not be shown.\r\n{ex.Message}", "MD Sandbox setup", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        };
        wait.Start();
    }

    /// <summary>261219Cl 追加 (A4): 主画面の結晶の一覧へ足す (null = 成功、ほかは利用者への文)</summary>
    public static string? AddCrystal(Crystallography.Crystal crystal, bool select) =>
        main is { IsDisposed: false } m ? m.AddCrystalFromMdSandbox(crystal, select) : "The main window is not available.";

    static void Show(bool viewer)
    {
        controller ??= new MDViewerController();
        controller.ShowWindows(viewer);
    }
}
