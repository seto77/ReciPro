#nullable enable
using System.Linq;
using Crystallography.MD.Execution;

namespace ReciPro.MDSimulation.Presentation;

/// <summary>261218Cl 追加 (D364、codex2 I58-D D365・I59-D D387・I59-P P345・I65-D D437): 加熱・延長の要求の追跡 (UI のスレッドだけで使う)。
/// 釦の保留 (<see cref="Held"/>) と、記録を探す番号を分ける。記録が現れたら両方を解き、却下ならその記録を <see cref="Rejected"/> に残す
/// (後の別の操作の記録に隠れないよう番号で拾う。I57-D D361)。計算が止まった (Faulted・Stopped) ら釦は解くが、番号は探し続ける
/// (止まった後の Snapshot に却下の記録が出ることがある)。要求の番号は実験ごとなので、別の実験 (RunId) の Snapshot は見ない。
/// 二重の要求は、要求を出す前に <see cref="Held"/> で拒む (呼び手の責任)</summary>
internal sealed class RequestTracker
{
    Guid runId;

    /// <summary>261218Cl 追加: 加熱・延長の釦を止めているか</summary>
    public bool Held { get; private set; }

    /// <summary>261218Cl 追加: 記録を探している要求の番号 (0 = 無し)</summary>
    public long Tracked { get; private set; }

    /// <summary>261218Cl 追加: 待っていた要求が却下されたときの記録 (次の要求・<see cref="Clear"/> で消す)</summary>
    public SessionCommandRecord? Rejected { get; private set; }

    /// <summary>261218Cl 追加: 要求を出した後に、その番号で (0 以下 = 受け付けなし: 待たず、却下も作らない)。前の却下の記録は消す</summary>
    public void Begin(Guid runId, long number)
    {
        Rejected = null;
        (this.runId, Tracked, Held) = (runId, Math.Max(number, 0), number > 0);
    }

    /// <summary>261218Cl 追加: 新しい Snapshot ごとに</summary>
    public void Observe(SessionSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        if (Tracked == 0 || snapshot.RunId != runId) return;
        var record = snapshot.Commands.FirstOrDefault(c => c.Number == Tracked);
        if (record is not null)
        {
            if (!record.Accepted) Rejected = record;
            (Tracked, Held) = (0, false);
        }
        else if (snapshot.State is SessionState.Faulted or SessionState.Stopped) Held = false;
    }

    /// <summary>261218Cl 追加: 実験の開始・リセット・停止の確認で</summary>
    public void Clear() => (runId, Tracked, Held, Rejected) = (Guid.Empty, 0, false, null);
}
