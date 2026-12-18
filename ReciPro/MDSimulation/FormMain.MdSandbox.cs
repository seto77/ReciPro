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
}
