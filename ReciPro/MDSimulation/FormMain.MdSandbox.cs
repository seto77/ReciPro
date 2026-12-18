#nullable enable
using System.Windows.Forms;

namespace ReciPro;

/// <summary>261218Cl 追加 (V3a、codex2 I67-D D448): 旗あり (MdSandbox=true) の組み立てだけに入る FormMain の部分 (MDSimulation\ ごと旗なしの組み立てから外れる)。
/// MD Sandbox の保存の間に主画面を閉じる操作は、主画面の終了処理 (FormMain_FormClosing: 設定・結晶リストの保存、マクロのパイプの停止など) より前に保留を決める
/// (イベントで保留すると、終了処理が保留の前と閉じ直しで 2 回走る)。保留するのは UserClosing (×・終了のメニュー・Close()) だけ。
/// ApplicationExitCall と Windows の終了・タスクマネージャーは FormBase の方針どおり止めない (取り消しの要求だけ。MdSandbox の FormClosed → Controller.Dispose)。
/// 言語・外観の切り替えの再起動 (RestartApplication) は新しいプロセスを起こしてから Close() するので UserClosing を通り、保存の間は古いプロセスの終了が保留される
/// (新しいプロセスは既に動いている。試作では許す。I68-D D460)</summary>
public partial class FormMain
{
    /// <summary>261218Cl 追加</summary>
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (e.CloseReason == CloseReason.UserClosing && MDSimulation.MdSandbox.HoldClose(this))
        {
            e.Cancel = true;
            return;
        }
        base.OnFormClosing(e);
    }

    /// <summary>261219Cl 追加 (A4、codex2 I74-D D508・D509・I74-P P407): MD Sandbox の「T の結晶」を結晶の一覧の末尾に足す。主画面の元の結晶は変えない。
    /// EBSD のマスターパターンの構築中 (窓を閉じていても計算が続く)・歪みの編集中・一覧が使えないときは足さずに理由を返す。
    /// select なら新しい行だけを選ぶ (複数選択の一覧でも前の行の選択を外す。主画面の未反映の編集は失われうる)。
    /// 足した後の選択・表示の更新の失敗は、足したことと分けて返す (行は ReferenceEquals で確かめ、自動で消さない)。戻り値は null = 成功、ほかは利用者への文</summary>
    internal string? AddCrystalFromMdSandbox(Crystal crystal, bool select)
    {
        ArgumentNullException.ThrowIfNull(crystal);
        if (IsDisposed || !listBox.Enabled || !crystalControl.Enabled || FormEBSD is { IsDisposed: false, IsBuildingForCapture: true })
            return "The crystal list is locked (an EBSD master pattern may be building). Try again later.";
        if (crystalControl.StrainControlVisible) return "The crystal list is locked while the strain is being edited. Close the strain editor and try again.";
        var index = listBox.Items.Add(crystal);
        if (!select) return null;
        try
        {
            listBox.ClearSelected();
            listBox.SelectedIndex = index;
            return null;
        }
        catch (Exception e)
        {
            var added = index < listBox.Items.Count && ReferenceEquals(listBox.Items[index], crystal);
            return added ? $"The crystal was added to the list, but selecting it failed: {e.Message}" : $"Adding the crystal failed: {e.Message}";
        }
    }
}
