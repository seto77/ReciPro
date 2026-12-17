namespace ReciPro.Atomistics.Execution;

/// <summary>261218Cl 追加 (V2、codex2 I59-D D376): 3D の表示の状態 (計算の SessionState とは独立)。Live = 最新のフレーム、Playing・Paused = 保持した配置の再生</summary>
internal enum ReplayMode
{
    Live,
    Playing,
    Paused,
}

/// <summary>261218Cl 追加 (V2、設計書 §8.14、codex2 I59-D D373・D374・D376・I59-P P329・P330・P343): 再生の時計 (UI のスレッドだけで使う。時刻は呼び手が単調な時計の秒で渡す)。
/// 位置は「基準の歩 + 端数を含む経過の物理時間 (ps)」で持ち、表示する配置は <see cref="ReplayTimeline.IndexAtTime"/> で時刻から探す
/// (表示した配置の歩から毎回進め直すと、2 ps/s・q = 50 では 33 ms ごとに 15 歩しか進まず永久に動かない。毎回整数に切り捨てると 0.5 ps/s で 22 % 遅れる。P329・D373)。
/// 基準は再生・一時停止・速さの変更・Seek でだけ替える (Snapshot の更新・表の作り直しでは替えない。間引きの後も位置は歩で保つ。D372)。
/// 一時停止の間の時間は足さない (隠す・最小化での一時停止も同じ)。終わりに追いついたら一時停止にし、時計も最後の配置で止める
/// (後で配置が増えても自動では再開しない。Play で先に配置があれば続きから、無ければ先頭から。自動で Live に戻さない。D374・P330・P343)</summary>
internal sealed class ReplayCursor
{
    long anchorStep;
    double anchorPs, anchorSeconds;

    /// <summary>261218Cl 追加</summary>
    public ReplayMode Mode { get; private set; }

    /// <summary>261218Cl 追加: 再生の速さ (実時間 1 秒あたりの物理時間 ps。既定 2)</summary>
    public double SpeedPsPerSecond { get; private set; } = 2;

    /// <summary>261218Cl 追加: 基準の歩 (Seek した歩、または再生を始めた配置の歩)</summary>
    public long AnchorStep => anchorStep;

    /// <summary>基準からの経過の物理時間 (ps)。再生中だけ now まで進める (now は基準の時刻以上の有限)</summary>
    double ElapsedPs(double now)
    {
        if (Mode != ReplayMode.Playing) return anchorPs;
        if (!double.IsFinite(now) || now < anchorSeconds) throw new ArgumentOutOfRangeException(nameof(now), now, $"The clock went back from {anchorSeconds} s.");
        return anchorPs + SpeedPsPerSecond * (now - anchorSeconds);
    }

    /// <summary>261218Cl 追加: いま表示する配置の番号 (Live・空の表なら −1)。再生中に最後の配置の時刻に達したら一時停止にし、基準を最後の配置へ移す</summary>
    public long Resolve(ReplayTimeline timeline, double now)
    {
        ArgumentNullException.ThrowIfNull(timeline);
        if (Mode == ReplayMode.Live || timeline.Count == 0) return -1;
        var elapsed = ElapsedPs(now);
        var last = timeline.Count - 1;
        var lastStep = timeline.StepAt(last);
        if (Mode == ReplayMode.Playing && elapsed >= timeline.ElapsedPs(anchorStep, lastStep))
        {
            (Mode, anchorStep, anchorPs) = (ReplayMode.Paused, lastStep, 0); // 終わりで止める (超過の時間を持ち越さない。P330)
            return last;
        }
        var index = timeline.IndexAtTime(anchorStep, elapsed);
        return index < 0 ? 0 : index; // 基準が最初の配置より前 (歩 0 の無い表) なら最初の配置
    }

    /// <summary>261218Cl 追加: 再生 (配置が 2 つ以上のときだけ)。Live からは先頭から、一時停止からは続きから (終わりにいれば先頭から)</summary>
    public void Play(ReplayTimeline timeline, double now)
    {
        ArgumentNullException.ThrowIfNull(timeline);
        if (!double.IsFinite(now)) throw new ArgumentOutOfRangeException(nameof(now), now, "The clock must be finite.");
        if (Mode == ReplayMode.Playing || timeline.Count < 2) return;
        if (Mode == ReplayMode.Live || Resolve(timeline, now) >= timeline.Count - 1) (anchorStep, anchorPs) = (timeline.StepAt(0), 0);
        (Mode, anchorSeconds) = (ReplayMode.Playing, now);
    }

    /// <summary>261218Cl 追加: 再生の一時停止 (端数を含めて位置を保つ。再生中でなければ何もしない)</summary>
    public void Pause(double now)
    {
        if (Mode != ReplayMode.Playing) return;
        anchorPs = ElapsedPs(now);
        Mode = ReplayMode.Paused;
    }

    /// <summary>261218Cl 追加: 歩 step の位置で一時停止 (トラックバー・1 枚送り・加熱の直前へ。表示はその歩以前の最後の配置)</summary>
    public void Seek(long step) => (Mode, anchorStep, anchorPs) = (ReplayMode.Paused, step, 0);

    /// <summary>261218Cl 追加: 速さを替える (再生中なら、それまでの速さで now まで進めてから。位置は飛ばない)</summary>
    public void SetSpeed(double psPerSecond, double now)
    {
        if (!(double.IsFinite(psPerSecond) && psPerSecond > 0)) throw new ArgumentOutOfRangeException(nameof(psPerSecond), psPerSecond, "The speed must be positive and finite.");
        if (Mode == ReplayMode.Playing) (anchorPs, anchorSeconds) = (ElapsedPs(now), now);
        SpeedPsPerSecond = psPerSecond;
    }

    /// <summary>261218Cl 追加: Live へ (位置を捨てる)</summary>
    public void GoLive() => (Mode, anchorStep, anchorPs) = (ReplayMode.Live, 0, 0);
}
