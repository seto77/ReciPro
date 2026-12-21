#nullable enable
using System.Linq;
using Crystallography.MD.Execution;
using Crystallography.MD.Runs;

namespace ReciPro.MDSimulation.Presentation;

/// <summary>261218Cl 追加 (D364、codex2 I62-D D411・I65-D D438): Sandbox の表示元 (計算の状態・再生の状態・ファイルの操作とは別の軸)。
/// Ready = 実験が無い (初期の配置)、Experiment = 実験がある、Stopping = リセットで停止を待っている、File = 保存した実験のファイル (V3b から)</summary>
internal enum SandboxSource
{
    Ready,
    Experiment,
    Stopping,
    File,
}

/// <summary>261218Cl 追加 (D364、I65-D D439): 延長の釦の種類 (文言と歩数は窓が作る)</summary>
internal enum ExtendKind
{
    Generic,
    ExtendLow,
    ContinueLow,
    ExtendHigh,
    ContinueHigh,
}

/// <summary>261218Cl 追加 (D364、I65-D D438・D439): Sandbox の釦の有効・無効と延長の釦の種類 (WinForms に依らない純粋な判定)。
/// 計算の操作は実験があって表示が止まっていないときだけ。加熱・延長は要求の結果を待つ間 (requestHeld) は止める (一時停止・再開は止めない。D347)。
/// Reset は実験がある間か、表示が止まったとき (停止を待つ間も押せる。再入は Controller が拒む)。File (V3b) では計算の釦をすべて止める。
/// 261218Cl 追加 (V3a、I62-D D414): 保存 (Save) は実験があってファイルの操作が無いとき (表示が止まっていても保存はできる)、保存の取り消し (CancelSave) は書いている間 (取り消しの要求の後は押せない)、
/// 保持の間隔 (Stride) は実験が無いときだけ (開始の時点で固定)。保存の間 (Idle 以外) は Reset を止める (計算・加熱・延長は続けてよい)。
/// 261218Cl 追加 (V3b、I69-D D468): 開く (Open) は Ready・Experiment・File でファイルの操作が無いとき、読み込みの取り消し (CancelOpen) は読んでいる間。
/// ファイルの操作の間 (Idle 以外) は Start・Stride・Reset・Save を止める (実験の計算の操作は従来どおり)。File の Reset は「ファイルを閉じる」(呼び手が文言を替える)</summary>
//internal readonly record struct SandboxButtons(bool Start, bool Pause, bool Resume, bool Heat, bool Extend, bool Reset, ExtendKind ExtendKind) // 261218Cl 変更前 (V3a)
//internal readonly record struct SandboxButtons(bool Start, bool Pause, bool Resume, bool Heat, bool Extend, bool Reset, ExtendKind ExtendKind, bool Save, bool CancelSave, bool Stride) // 261218Cl 変更前 (V3b)
/// 261219Cl 追加 (A4、I74-D D513): 「T の結晶」を足す (AddCrystal) は、実験があって表示が止まっておらず、計算中・一時停止・待ちで、ファイルの操作が無く、確定した統計の区間があるとき
/// (作れるかの判定は確認の箱で。Faulted・File・Ready・停止を待つ間は押せない)
internal readonly record struct SandboxButtons(bool Start, bool Pause, bool Resume, bool Heat, bool Extend, bool Reset, ExtendKind ExtendKind, bool Save, bool CancelSave, bool Stride,
    //bool Open, bool CancelOpen, bool AddCrystal = false) // 261219Cl 変更前 (A4)
    bool Open, bool CancelOpen, bool AddCrystal = false, bool Diffuse = false) // 261219Cl 変更 (A3a): 散漫の図 (Diffuse) は、表示が止まっておらずファイルの操作が無く、開いたファイルか、確定した統計の区間のある実験
{
    /// <summary>261218Cl 追加。261218Cl 変更 (V3a): file はファイルの操作</summary>
    //public static SandboxButtons From(SandboxSource source, SessionSnapshot? snapshot, bool displayFailed, bool requestHeld) // 261218Cl 変更前 (V3a)
    public static SandboxButtons From(SandboxSource source, SessionSnapshot? snapshot, bool displayFailed, bool requestHeld, FileOperation file = FileOperation.Idle)
    {
        var has = source == SandboxSource.Experiment && !displayFailed;
        var state = snapshot?.State;
        var phase = snapshot?.Progress?.Phase;
        var kind = phase switch
        {
            HeatingPhase.LowStatistics => ExtendKind.ExtendLow,
            HeatingPhase.AwaitingHeating => ExtendKind.ContinueLow,
            HeatingPhase.HighStatistics => ExtendKind.ExtendHigh,
            HeatingPhase.Completed => ExtendKind.ContinueHigh,
            _ => ExtendKind.Generic,
        };
        var idle = file == FileOperation.Idle; // 261218Cl 追加 (V3b)
        return new SandboxButtons(
            //Start: source == SandboxSource.Ready && !displayFailed, // 261218Cl 変更前 (V3b)
            Start: source == SandboxSource.Ready && !displayFailed && idle,
            Pause: has && state == SessionState.Running,
            Resume: has && state == SessionState.Paused,
            Heat: has && !requestHeld && state is SessionState.Waiting or SessionState.Paused && phase == HeatingPhase.AwaitingHeating, // Faulted では押せない (D327・P279)
            Extend: has && !requestHeld && state is SessionState.Running or SessionState.Paused or SessionState.Waiting && kind != ExtendKind.Generic,
            //Reset: source == SandboxSource.Experiment || displayFailed, // 261218Cl 変更前 (V3a)
            //Reset: (source == SandboxSource.Experiment || displayFailed) && file == FileOperation.Idle, // 261218Cl 変更前 (V3b)
            Reset: (source is SandboxSource.Experiment or SandboxSource.File || displayFailed) && idle,
            ExtendKind: kind,
            Save: source == SandboxSource.Experiment && file == FileOperation.Idle,
            CancelSave: file == FileOperation.Saving,
            //Stride: source == SandboxSource.Ready); // 261218Cl 変更前 (V3b)
            Stride: source == SandboxSource.Ready && idle,
            Open: source is SandboxSource.Ready or SandboxSource.Experiment or SandboxSource.File && !displayFailed && idle,
            CancelOpen: file == FileOperation.Opening,
            //AddCrystal: has && idle && state is SessionState.Running or SessionState.Paused or SessionState.Waiting // 261219Cl 追加 (A4)
            AddCrystal: has && idle && !requestHeld && state is SessionState.Running or SessionState.Paused or SessionState.Waiting // 261219Cl 変更 (I82-D D584: 加熱・延長の受理待ちでは押せない)
                && snapshot!.CompletedResults.Any(r => r.Segment is RunSegment.LowStatistics or RunSegment.HighStatistics && r.Version > 0),
            Diffuse: idle && !displayFailed && (source == SandboxSource.File // 261219Cl 追加 (A3a): 区間が使えるかは窓を開くときに確かめる
                || has && snapshot is not null && snapshot.CompletedResults.Any(r => r.Segment is RunSegment.LowStatistics or RunSegment.HighStatistics && r.Version > 0)));
    }
}
