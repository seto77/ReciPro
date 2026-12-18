#nullable enable
using System;
using System.Windows.Forms;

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

    /// <summary>261217Cl 追加: 主画面に入口をつなぐ (Application.Run の前に呼ぶ)</summary>
    public static void Attach(FormMain main)
    {
        ArgumentNullException.ThrowIfNull(main);
        var opened = false;
        main.Shown += (_, _) =>
        {
            if (opened) return;
            opened = true;
            if (main.MainMenuStrip is { } menu)
            {
                var item = new ToolStripMenuItem("MD Sandbox (trial)");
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

    static void Show(bool viewer)
    {
        controller ??= new MDViewerController();
        controller.ShowWindows(viewer);
    }
}
