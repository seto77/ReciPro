using System;
using System.Windows.Forms;

namespace ReciPro;

/// <summary>261231Cl 追加 (作者の決定): ReciPro のキー操作の一覧。キーの割り当てはここだけで決める (仕組みは Crystallography.Controls の ShortcutRouter)。
/// マニュアルの 21 章 (docs/src/*/21-shortcuts.md) と、キーの取り合いは、ReciPro.Tests の ShortcutTests が照合する</summary>
internal static partial class Shortcuts
{
    [System.Runtime.InteropServices.LibraryImport("user32.dll")]
    private static partial short GetAsyncKeyState(int nVirtKey);

    /// <summary>そのキーがいま押されているか。GetAsyncKeyState の最上位ビットだけを見る (最下位は「前回の呼び出しの後に押されたか」)。試験では差し替える</summary>
    internal static Func<Keys, bool> IsKeyDown = key => (GetAsyncKeyState((int)key) & 0x8000) != 0;

    private static Keys[] arrows(Keys modifiers) => [modifiers | Keys.Left, modifiers | Keys.Up, modifiers | Keys.Right, modifiers | Keys.Down];

    internal static ShortcutCommand[] Create(FormMain main) =>
    [
        // 結晶の回転。マクロのエディタでは、単語ごとの選択に使うので除く
        new() { Id = "crystal.rotate", Keys = arrows(Keys.Control | Keys.Shift), Except = [typeof(FormMacro)], Repeat = true, Execute = (_, _) => main.RotateByArrowKeys() },

        new() { Id = "structure.image.copy", Keys = [Keys.Control | Keys.Shift | Keys.C], Forms = [typeof(FormStructureViewer)], Execute = (f, _) => ((FormStructureViewer)f).CopyMainImage() },
        new() { Id = "hrtem.image.copy", Keys = [Keys.Control | Keys.C], Forms = [typeof(FormImageSimulator)], Execute = (f, _) => ((FormImageSimulator)f).CopyFocusedImage() },
        new() { Id = "spotid2.spot.move", Keys = arrows(Keys.Control), Forms = [typeof(FormSpotIDV2)], Repeat = true, Execute = (f, key) => ((FormSpotIDV2)f).MoveCurrentSpot(key & Keys.KeyCode) },
        new() { Id = "spotid2.angle.clear", Keys = [Keys.Escape], Forms = [typeof(FormSpotIDV2)], Execute = (f, _) => ((FormSpotIDV2)f).ClearAngle() },

        // ほかの仕組みが受けるキー
        new() { Id = "help", Keys = [Keys.F1] }, // FormBase
        new() { Id = "gui.capture", Keys = [Keys.Control | Keys.Shift | Keys.Alt | Keys.C] }, // FormCaptureGUI
        new() { Id = "holder.tilt", Keys = arrows(Keys.None), Forms = [typeof(FormDiffractionSimulatorHolder)] }, // IMessageFilter (部品のフォーカス移動より先に受けるため)
        new() { Id = "ebsd.image.load", Keys = [Keys.Control | Keys.O], Forms = [typeof(FormEBSD)] }, // メニューの ShortcutKeys
        new() { Id = "ebsd.pattern.save", Keys = [Keys.Control | Keys.S], Forms = [typeof(FormEBSD)] }, // 同上
        new() { Id = "macro.save", Keys = [Keys.Control | Keys.S], Forms = [typeof(FormMacro)] }, // FormMacro (姉妹アプリと共有)
        new() { Id = "macro.step", Keys = [Keys.F10], Forms = [typeof(FormMacro)] }, // 同上
    ];
}
