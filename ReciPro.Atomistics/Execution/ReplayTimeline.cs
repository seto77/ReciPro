using ReciPro.Atomistics.Runs;

namespace ReciPro.Atomistics.Execution;

/// <summary>261218Cl 追加 (V2、設計書 §8.14、codex2 I59-D D370〜D372・I59-P P331): 再生の 1 枚。Index は表の通し番号、Segment は区間 (歩 0 の配置は null)、
/// BaseStep は区間の b、Stride はその窓のいまの間隔 q、InitialStride は最初の間隔 q₀ (間引いたかの説明に使う。歩 0 はどちらも 0)</summary>
internal readonly record struct ReplayEntry(long Index, ConfigurationFrame Frame, RunSegment? Segment, long BaseStep, long Stride, long InitialStride);

/// <summary>261218Cl 追加 (V2): 再生の楕円体の出典の判定 (<see cref="ReplayTimeline.EllipsoidSource"/>)</summary>
internal enum ReplayEllipsoidStatus
{
    /// <summary>その配置の区間の確定版があり、その歩を含む</summary>
    Available,
    /// <summary>歩 0・平衡化の区間 (統計の区間ではない)</summary>
    NotStatistics,
    /// <summary>その区間の確定版がまだ無い</summary>
    NotCompleted,
    /// <summary>確定版はあるが、その歩は確定版の後 (延長して集め直している部分)</summary>
    AfterCompleted,
    /// <summary>確定版の終わりがグラフ・配置の転記の範囲 (TimelineThroughStep) を越える (転記の失敗)</summary>
    BeyondTimeline,
}

/// <summary>261218Cl 追加 (V2、設計書 §8.14、codex2 I59-D D370〜D372・D383・I59-P P328・P330〜P332・P334・P335): 1 つの Snapshot の保持した配置を、歩の順に通し番号で読む表 (不変。どのスレッドからも読める)。
/// 歩 0 の配置 (無ければ無し) と、区間ごとの配置の窓 (<see cref="ConfigurationView"/>、区間の順) から作る。全件の表は作らず、窓の並びと各窓の先頭の通し番号だけを持ち、
/// 窓の中の j 番目の歩 sⱼ = b + (j + 1)q から添字を引く (窓は標準の実験で最大 4。D371)。フレームの位置・像の配列は写さない。
/// 並びの誤り (歩の逆行・重なり、窓の中の歩が規則と違う、原子数・時間刻みの違い) は拒み、並べ替えて直さない (D370・P331)。
/// 最後に保持した配置の歩 (<see cref="LastStep"/>) は、TimelineThroughStep・LastObservedStep とは別 (D370)。
/// 間引きの後も再生の位置は歩で持つ (表を作り直したら <see cref="IndexAtOrBefore"/> で引き直す。D372・P331)。
/// 標準の加熱実験の物理量 (目標温度など) はここでは解釈しない (P328: V3 で自己形式の読み込みにも使う)。
/// 261218Cl 追加 (I60-D D395・I60-P P355): 歩 0 の配置は歩 0 だけ。窓は区間の種類の順に 1 回ずつ、前の窓の観測の終わり (ThroughStep) ≤ 次の b、
/// 保持した最後の配置 ≤ その窓の ThroughStep、原子数は 0 件の窓も含めてそろう (TrajectoryExportSource と同じ規則)。b は 0 以上で狭義に増える (I61-P P363)</summary>
internal sealed class ReplayTimeline
{
    readonly ConfigurationFrame? initial;
    readonly ConfigurationView[] views;
    readonly long[] starts;
    readonly (long BaseStep, long ThroughStep)[] skipped; // 261218Cl 追加 (V3b、I69-D D473)

    /// <summary>261218Cl 追加: 時間刻み (fs、正の有限)・歩 0 の配置 (null 可)・区間の順の窓 (null は空)・実験の識別と Snapshot の番号 (照合だけに使う)。
    /// 261218Cl 追加 (V3b、I69-D D473): skipped は自動再生の時計が飛ばす歩の範囲 (b, ThroughStep] (保存で選ばなかった区間。既定は無し)。
    /// 範囲は b ≥ 0・b &lt; ThroughStep・互いに重ならない昇順で、保持した配置を含まないこと (外れたら ArgumentException)</summary>
    //public ReplayTimeline(double timeStepFs, ConfigurationFrame? initial, IReadOnlyList<ConfigurationView>? views, Guid runId = default, long snapshotNumber = 0) // 261218Cl 変更前 (V3b)
    public ReplayTimeline(double timeStepFs, ConfigurationFrame? initial, IReadOnlyList<ConfigurationView>? views, Guid runId = default, long snapshotNumber = 0,
        IReadOnlyList<(long BaseStep, long ThroughStep)>? skipped = null)
    {
        if (!(double.IsFinite(timeStepFs) && timeStepFs > 0)) throw new ArgumentOutOfRangeException(nameof(timeStepFs), timeStepFs, "The time step must be positive and finite.");
        (TimeStepFs, this.initial, RunId, SnapshotNumber) = (timeStepFs, initial, runId, snapshotNumber);
        this.views = views is null ? [] : [.. views];
        starts = new long[this.views.Length];
        if (initial is not null && initial.Step != 0) throw new ArgumentException($"The initial configuration is step {initial.Step}, not step 0.", nameof(initial)); // 261218Cl 追加 (I60-D D395)
        var atoms = initial?.AtomCount ?? 0;
        long? previous = initial?.Step; // 直前に保持した配置の歩 (または直前の窓の b)
        RunSegment? previousSegment = null; // 261218Cl 追加 (I60-D D395・I60-P P355)
        long previousBase = -1; // 261218Cl 追加 (I61-P P363): b は 0 以上で狭義に増える (0 件の窓の直後に同じ b を通さない)
        long next = initial is null ? 0 : 1;
        for (var i = 0; i < this.views.Length; i++)
        {
            var v = this.views[i];
            if (v.TimeStepFs != timeStepFs) throw new ArgumentException($"Window {i} has the time step {v.TimeStepFs} fs, not {timeStepFs} fs.", nameof(views));
            if (v.EffectiveStride < 1 || v.Count < 0) throw new ArgumentException($"Window {i} has the stride {v.EffectiveStride} and {v.Count} frames.", nameof(views));
            if (previous is { } p && v.BaseStep < p) throw new ArgumentException($"Window {i} starts after step {v.BaseStep}, before step {p} of the previous frames.", nameof(views));
            // 261218Cl 追加 (I60-D D395・I60-P P355): 区間の種類の順、窓の終わり、0 件の窓の原子数
            if (v.Segment <= previousSegment) throw new ArgumentException($"Window {i} of {v.Segment} does not follow the window of {previousSegment}.", nameof(views));
            if (v.BaseStep <= previousBase) throw new ArgumentException($"Window {i} starts after step {v.BaseStep}, not after step {previousBase}.", nameof(views)); // 261218Cl 追加 (I61-P P363)
            if (v.ThroughStep < v.BaseStep || v.Count > 0 && v[v.Count - 1].Step > v.ThroughStep)
                throw new ArgumentException($"Window {i} from step {v.BaseStep} through {v.ThroughStep} holds a frame beyond its end.", nameof(views));
            if (atoms == 0) atoms = v.AtomCount;
            if (v.AtomCount != atoms) throw new ArgumentException($"Window {i} has {v.AtomCount} atoms, not {atoms}.", nameof(views));
            if (v.Count > 0)
            {
                //if (atoms == 0) atoms = v.AtomCount; // 261218Cl 変更前 (I60: 0 件の窓も検査するため上へ)
                //if (v.AtomCount != atoms) throw new ArgumentException($"Window {i} has {v.AtomCount} atoms, not {atoms}.", nameof(views));
                for (var j = 0; j < v.Count; j++)
                {
                    var f = v[j];
                    var expected = checked(v.BaseStep + (j + 1) * v.EffectiveStride);
                    if (f.Step != expected || f.AtomCount != atoms)
                        throw new ArgumentException($"Frame {j} of window {i} is step {f.Step} with {f.AtomCount} atoms; step {expected} with {atoms} atoms was expected.", nameof(views));
                }
            }
            //previous = v.Count > 0 ? v[v.Count - 1].Step : v.BaseStep; // 261218Cl 変更前 (I60-D D395: 前の窓の観測の終わりと重なる次の窓を通していた)
            (previous, previousSegment, previousBase) = (v.ThroughStep, v.Segment, v.BaseStep);
            starts[i] = next;
            next = checked(next + v.Count);
        }
        (Count, AtomCount) = (next, atoms);
        // 261218Cl 追加 (V3b、I69-D D473): 飛ばす範囲は昇順で重ならず、保持した配置を含まない
        this.skipped = skipped is null ? [] : [.. skipped];
        var end = -1L;
        foreach (var (b, through) in this.skipped)
        {
            if (b < 0 || through <= b || b < end) throw new ArgumentException($"The skipped steps ({b}, {through}] are empty or overlap the steps before {end}.", nameof(skipped));
            var i = IndexAtOrBefore(through);
            if (i >= 0 && StepAt(i) > b) throw new ArgumentException($"The skipped steps ({b}, {through}] hold the stored frame at step {StepAt(i)}.", nameof(skipped));
            end = through;
        }
    }

    /// <summary>261218Cl 追加 (V3b、I69-D D473): 飛ばす範囲を除いた歩 (自動再生の時計の位置。範囲が無ければ step そのもの)。歩の順を保つ</summary>
    public long PlayStep(long step)
    {
        var removed = 0L;
        foreach (var (b, through) in skipped)
            if (step > b) removed += Math.Min(step, through) - b;
        return step - removed;
    }

    /// <summary>261218Cl 追加: Snapshot の歩 0 の配置と配置の窓から (標本・結果も同じ Snapshot から読むこと。D370)</summary>
    public static ReplayTimeline FromSnapshot(SessionSnapshot snapshot, double timeStepFs)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        return new ReplayTimeline(timeStepFs, snapshot.InitialConfiguration, snapshot.Configurations, snapshot.RunId, snapshot.Number);
    }

    /// <summary>261218Cl 追加</summary>
    public Guid RunId { get; }

    /// <summary>261218Cl 追加</summary>
    public long SnapshotNumber { get; }

    /// <summary>261218Cl 追加: 時間刻み (fs)</summary>
    public double TimeStepFs { get; }

    /// <summary>261218Cl 追加: 配置の数 (歩 0 を含む)</summary>
    public long Count { get; }

    /// <summary>261218Cl 追加: 原子数 (空なら 0)</summary>
    public int AtomCount { get; }

    /// <summary>261218Cl 追加: 最初・最後に保持した配置の歩 (空なら null)</summary>
    public long? FirstStep => Count > 0 ? StepAt(0) : null;

    /// <summary>261218Cl 追加</summary>
    public long? LastStep => Count > 0 ? StepAt(Count - 1) : null;

    /// <summary>261218Cl 追加: index 番目 (0 ≤ index &lt; Count。外なら ArgumentOutOfRangeException)</summary>
    public ReplayEntry this[long index]
    {
        get
        {
            if ((ulong)index >= (ulong)Count) throw new ArgumentOutOfRangeException(nameof(index), index, $"The timeline holds {Count} frames.");
            if (initial is not null && index == 0) return new ReplayEntry(0, initial, null, initial.Step, 0, 0);
            var i = Window(index);
            var v = views[i];
            return new ReplayEntry(index, v[(int)(index - starts[i])], v.Segment, v.BaseStep, v.EffectiveStride, v.InitialStride);
        }
    }

    /// <summary>index (歩 0 ではない) を含む窓の番号</summary>
    int Window(long index)
    {
        for (var i = views.Length - 1; i >= 0; i--)
            if (views[i].Count > 0 && index >= starts[i]) return i;
        throw new InvalidOperationException($"No window holds frame {index}.");
    }

    /// <summary>261218Cl 追加: index 番目の歩</summary>
    public long StepAt(long index)
    {
        if ((ulong)index >= (ulong)Count) throw new ArgumentOutOfRangeException(nameof(index), index, $"The timeline holds {Count} frames.");
        if (initial is not null && index == 0) return initial.Step;
        var i = Window(index);
        return views[i].BaseStep + (index - starts[i] + 1) * views[i].EffectiveStride;
    }

    /// <summary>261218Cl 追加 (D371): 歩 step 以前の最後の配置の番号 (無ければ −1)。後ろの窓から n = min(Count, ⌊(step − b)/q⌋) を求める</summary>
    public long IndexAtOrBefore(long step)
    {
        for (var i = views.Length - 1; i >= 0; i--)
        {
            var v = views[i];
            if (v.Count == 0 || step <= v.BaseStep) continue;
            var n = Math.Min(v.Count, (step - v.BaseStep) / v.EffectiveStride);
            if (n > 0) return starts[i] + n - 1;
        }
        return initial is not null && step >= initial.Step ? 0 : -1;
    }

    /// <summary>261218Cl 追加 (グラフの縦線のドラッグ、codex2 I62-P P367・I62-D D408): 歩 0 からの時刻 ps に最も近い配置の番号。等しく近ければ前の配置。
    /// 前後の配置の時刻 (<see cref="ElapsedPs"/>) との差を ps のまま比べる (歩へ換算してから比べると、中点の時刻が 1975.0000000000002 歩になり、等距離の規則が崩れる)。
    /// 最初より前は最初、最後より後は最後の配置。空なら −1。ps が非有限なら例外。時刻が double で区別できないほど大きな歩 (2⁵³ 付近) では、同じ時刻の配置のうち後のもの</summary>
    public long IndexNearestTime(double ps)
    {
        if (!double.IsFinite(ps)) throw new ArgumentOutOfRangeException(nameof(ps), ps, "The time must be finite.");
        if (Count == 0) return -1;
        var before = IndexAtTime(0, ps);
        if (before < 0) return 0;
        if (before >= Count - 1) return Count - 1;
        return ps - ElapsedPs(0, StepAt(before)) <= ElapsedPs(0, StepAt(before + 1)) - ps ? before : before + 1;
    }

    /// <summary>261218Cl 追加 (P330): 基準の歩 anchorStep からの物理時間 (ps)。歩の差は long で取ってから時刻にする</summary>
    //public double ElapsedPs(long anchorStep, long step) => checked(step - anchorStep) * TimeStepFs / 1000; // 261218Cl 変更前 (V3b)
    /// 261218Cl 追加 (V3b、I69-D D473): play なら飛ばす範囲を除いた歩 (<see cref="PlayStep"/>) の差 (自動再生の時計だけが使う。グラフ・縦線は物理の時刻)
    public double ElapsedPs(long anchorStep, long step, bool play = false) => (play ? checked(PlayStep(step) - PlayStep(anchorStep)) : checked(step - anchorStep)) * TimeStepFs / 1000;

    /// <summary>261218Cl 追加 (I59-P P330): 基準の歩から elapsedPs (ps、有限) 進んだ時点の、それ以前の最後の配置の番号 (無ければ −1)。
    /// 整数の歩を経由せず、配置の時刻 (Stepⱼ − anchorStep)·Δt/1000 を直接比べる (歩 250 のちょうどの時刻が 249.99999999999997 歩になり、1 つ前の配置を選ぶことを避ける)</summary>
    /// 261218Cl 追加 (V3b): play なら飛ばす範囲を除いた時刻で (<see cref="ElapsedPs"/>)
    //public long IndexAtTime(long anchorStep, double elapsedPs) // 261218Cl 変更前 (V3b)
    public long IndexAtTime(long anchorStep, double elapsedPs, bool play = false)
    {
        if (!double.IsFinite(elapsedPs)) throw new ArgumentOutOfRangeException(nameof(elapsedPs), elapsedPs, "The elapsed time must be finite.");
        var (lo, hi) = (0L, Count - 1); // 時刻 ≤ elapsedPs の最後を二分探索
        var found = -1L;
        while (lo <= hi)
        {
            var mid = lo + (hi - lo) / 2;
            //if (ElapsedPs(anchorStep, StepAt(mid)) <= elapsedPs) (found, lo) = (mid, mid + 1); // 261218Cl 変更前 (V3b)
            if (ElapsedPs(anchorStep, StepAt(mid), play) <= elapsedPs) (found, lo) = (mid, mid + 1);
            else hi = mid - 1;
        }
        return found;
    }

    /// <summary>261218Cl 追加 (D383・P334): その配置と同じ (区間, b, 歩) の熱力学の標本 (歩 0・標本の無い歩は false。前後の補間・持ち越しをしない)。標本は歩の順</summary>
    public static bool TryFindThermodynamic(in SampleView<TimelineThermodynamic> samples, in ReplayEntry entry, out ThermodynamicSample sample)
    {
        sample = default;
        if (entry.Segment is not { } segment) return false;
        var step = entry.Frame.Step;
        var (lo, hi) = (0L, samples.Count - 1);
        while (lo <= hi)
        {
            var mid = lo + (hi - lo) / 2;
            var s = samples[mid];
            if (s.Sample.Step == step)
            {
                if (s.Segment != segment || s.SegmentBaseStep != entry.BaseStep) return false;
                sample = s.Sample;
                return true;
            }
            if (s.Sample.Step < step) lo = mid + 1;
            else hi = mid - 1;
        }
        return false;
    }

    /// <summary>261218Cl 追加 (D382・P335): 再生の楕円体の出典 = その配置の区間 (種類と b) の最新の確定版で、b &lt; 歩 ≤ ThroughStep のもの。
    /// 歩 0・平衡化・その区間の確定版が無い・延長して集め直している部分 (確定版の後)・確定版の終わりが転記の範囲を越える場合は null。
    /// 原子ごとの表が無い場合の扱い (古い版へ戻らない) は呼び手が決める (V1b と同じ)</summary>
    public static IntervalResult? EllipsoidSource(IReadOnlyList<IntervalResult> completed, in ReplayEntry entry, long? timelineThroughStep, out ReplayEllipsoidStatus status)
    {
        ArgumentNullException.ThrowIfNull(completed);
        if (entry.Segment is not ({ } segment and (RunSegment.LowStatistics or RunSegment.HighStatistics)))
        {
            status = ReplayEllipsoidStatus.NotStatistics;
            return null;
        }
        var latest = LatestCompleted(completed, segment, entry.BaseStep);
        var step = entry.Frame.Step;
        status = latest is null ? ReplayEllipsoidStatus.NotCompleted
            : !(latest.BaseStep < step && step <= latest.ThroughStep) ? ReplayEllipsoidStatus.AfterCompleted
            : timelineThroughStep is not { } through || latest.ThroughStep > through ? ReplayEllipsoidStatus.BeyondTimeline
            : ReplayEllipsoidStatus.Available;
        return status == ReplayEllipsoidStatus.Available ? latest : null;
    }

    /// <summary>261218Cl 追加 (D382): 出典が使えなかったときの最新の確定版 (説明に版と歩を出す。Available でなくても返す)</summary>
    public static IntervalResult? LatestCompleted(IReadOnlyList<IntervalResult> completed, RunSegment segment, long baseStep)
    {
        ArgumentNullException.ThrowIfNull(completed);
        IntervalResult? latest = null;
        foreach (var r in completed)
            if (r.Segment == segment && r.BaseStep == baseStep) latest = r; // 後の版が上書き
        return latest;
    }
}
