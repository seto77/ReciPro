using System.Diagnostics;
using ReciPro.Atomistics.Execution;
using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Runs;
using ReciPro.Atomistics.Tests.Fixtures;

namespace ReciPro.Atomistics.Tests.Runs;

/// <summary>261217Cl 追加 (A1b、設計書 §8.12、codex2 I45-D D237〜D246・I45-P D237〜D243・P215〜P217): 完全な配置の保持。間引きの規則 (歩だけで決まる・I45 の表の例)・
/// 用意は何も変えない・観測者の外側の失敗では確定の前の世代を返す・古い窓は間引きの後も別スレッドから同じ内容・予算の境目、
/// 観測した配置と完全に一致・観測者の外側の失敗とモーメントの失敗の原子性・低温の集計の解放の時期・保持が軌跡を変えない・延長で間隔の位相を保つ・Snapshot の窓、
/// 保持した配置からの再集計 (同じ標本で A1a と一致・50 歩では周期の動きを取りこぼす・大きな像でも固定の原点で小さな変位を保つ)</summary>
public class ConfigurationLogTests
{
    /// <summary>4³ = 256 原子の 1 フレームの大きさ 36N + 80</summary>
    const long Frame256 = 36 * 256 + 80;

    static readonly TimeSpan Limit = TimeSpan.FromSeconds(60);

    /// <summary>4³ で 1 区間の上限がちょうど k になる予算</summary>
    static long Budget(int k) => ObservationPlan.ConfigurationSegments * k * Frame256;

    /// <summary>合成のフレーム (原子 3 つ。値は歩から決まる)</summary>
    static ConfigurationFrame Synthetic(long step)
    {
        double[] x = [step, step + 1, step + 2], y = [-step, 0.5, 0.25], z = [0.125 * step, 1, 2];
        int[] ix = [(int)(step % 5) - 2, 1, -1], iy = [0, (int)(step % 3), 0], iz = [1, 2, 3];
        return new ConfigurationFrame(step, Matrix3d.FromColumns(new(10 + step, 0, 0), new(0, 11, 0), new(0, 0, 12)), x, y, z, ix, iy, iz);
    }

    /// <summary>2 つのフレームの中身 (歩・H・位置・像) が同じ</summary>
    static void SameContent(ConfigurationFrame expected, ConfigurationFrame actual)
    {
        Assert.Equal((expected.Step, expected.H, expected.AtomCount), (actual.Step, actual.H, actual.AtomCount));
        Assert.Equal(expected.PositionsA.ToArray(), actual.PositionsA.ToArray());
        Assert.Equal(expected.Images.ToArray(), actual.Images.ToArray());
    }

    static ConfigurationFrame[] Frames(in ConfigurationView view)
    {
        var a = new ConfigurationFrame[view.Count];
        for (var i = 0; i < a.Length; i++) a[i] = view[i];
        return a;
    }

    /// <summary>区間内の番号 k まで観測したときの間隔 q = min{q₀·2ʲ : ⌊k/q⌋ ≤ K} と世代 j (I45-D D242 の式。実装と独立の期待値)</summary>
    static (long Stride, int Generation) Rule(long k, long q0, int capacity)
    {
        var (q, j) = (q0, 0);
        while (k / q > capacity) (q, j) = (2 * q, j + 1);
        return (q, j);
    }

    /// <summary>窓が規則どおり: 間隔・世代・件数 ⌊k/q⌋、フレームの歩は b + q, b + 2q, …</summary>
    static void AssertRule(in ConfigurationView v, int capacity)
    {
        var k = v.ThroughStep - v.BaseStep;
        var (q, j) = Rule(k, v.InitialStride, capacity);
        Assert.Equal((q, j, (int)(k / q)), (v.EffectiveStride, v.Generation, v.Count));
        for (var i = 0; i < v.Count; i++) Assert.Equal(v.BaseStep + (i + 1) * q, v[i].Step);
    }

    /// <summary>合成のフレームで through まで 1 歩ずつ確定する (作ったフレームを made に)</summary>
    static void Drive(ConfigurationLog log, long through, Dictionary<long, ConfigurationFrame>? made = null, Action? afterStep = null)
    {
        for (var step = log.ThroughStep + 1; step <= through; step++)
        {
            var frame = log.Keeps(step) ? Synthetic(step) : null;
            if (frame is not null) made?.Add(step, frame);
            log.Commit(log.Prepare(step, frame));
            afterStep?.Invoke();
        }
    }

    sealed class InjectedException(string message) : Exception(message);

    /// <summary>窓を Volatile で公開するための箱 (Snapshot と同じく参照で公開する)</summary>
    sealed class Published(ConfigurationView view)
    {
        public readonly ConfigurationView View = view;
    }

    /// <summary>指定した歩の OnCompleted で、内側の前に (afterInner なら内側が観測した後に) 投げる観測者の包み</summary>
    sealed class ThrowingObserver(IStepObserver inner, long failAt, bool afterInner) : IStepObserver
    {
        public void OnStarted(in CompletedStepView initial) => inner.OnStarted(initial);

        public void OnCompleted(in CompletedStepView step)
        {
            if (afterInner) inner.OnCompleted(step);
            if (step.Step == failAt) throw new InjectedException($"Observer failed at step {step.Step}.");
            if (!afterInner) inner.OnCompleted(step);
        }
    }

    /// <summary>観測者の包み: 歩 0 と各歩の完成状態 (H・位置・像) を製品の写しを使わずに記録する</summary>
    sealed class Recorder(IStepObserver inner) : IStepObserver
    {
        public readonly Dictionary<long, (Matrix3d H, double[] X, double[] Y, double[] Z, int[] IX, int[] IY, int[] IZ)> States = [];

        public void OnStarted(in CompletedStepView initial)
        {
            inner.OnStarted(initial);
            Record(initial);
        }

        public void OnCompleted(in CompletedStepView step)
        {
            inner.OnCompleted(step);
            Record(step);
        }

        void Record(in CompletedStepView v) => States[v.Step] = (v.Cell.H, v.X.ToArray(), v.Y.ToArray(), v.Z.ToArray(), v.ImageX.ToArray(), v.ImageY.ToArray(), v.ImageZ.ToArray());

        public void AssertSame(ConfigurationFrame f)
        {
            var s = States[f.Step];
            Assert.Equal(s.H, f.H);
            var r = f.PositionsA;
            var image = f.Images;
            for (var i = 0; i < s.X.Length; i++)
            {
                Assert.Equal((s.X[i], s.Y[i], s.Z[i]), (r[3 * i], r[3 * i + 1], r[3 * i + 2]));
                Assert.Equal((s.IX[i], s.IY[i], s.IZ[i]), (image[3 * i], image[3 * i + 1], image[3 * i + 2]));
            }
            Assert.Equal(3 * s.X.Length, r.Length);
        }
    }

    /// <summary>同期実行を待ちごとに加熱して完了まで進める (失敗・0 歩の空回りは試験の失敗)</summary>
    static void RunToCompletion(HeatingExperiment x)
    {
        while (x.Run.Phase != HeatingPhase.Completed)
        {
            var r = x.Advance(long.MaxValue);
            Assert.NotEqual(AdvanceStopReason.Faulted, r.Reason);
            if (r.Reason == AdvanceStopReason.AwaitingHeating) x.Heat();
            else Assert.True(r.AdvancedSteps > 0, $"{r}");
        }
    }

    /// <summary>同期実行を reason まで進める</summary>
    static void AdvanceTo(HeatingExperiment x, AdvanceStopReason reason)
    {
        while (true)
        {
            var r = x.Advance(long.MaxValue);
            if (r.Reason == reason) return;
            Assert.NotEqual(AdvanceStopReason.Faulted, r.Reason);
            Assert.True(r.AdvancedSteps > 0, $"The run stopped at {r.Reason} without advancing.");
        }
    }

    /// <summary>Snapshot が条件を満たすまで待つ (期限を過ぎたら失敗)</summary>
    static SessionSnapshot WaitFor(MdSession session, Func<SessionSnapshot, bool> condition)
    {
        var clock = Stopwatch.StartNew();
        while (true)
        {
            var s = session.Snapshot;
            if (condition(s)) return s;
            if (clock.Elapsed > Limit) throw new TimeoutException($"The condition was not reached; last snapshot: {s}");
            Thread.Sleep(1);
        }
    }

    /// <summary>間引きの規則: 上限 K・最初の間隔 q₀・b の組で 1 歩ずつ進め、毎歩の窓が独立の式 (間隔・世代・件数・フレームの歩) と一致し、
    /// 残るフレームは作ったときの同じ参照 (写し直さない)。b が間隔の倍数でない区間・奇数の間隔・上限 64 の毎歩も</summary>
    [Theory]
    [InlineData(4, 50, 0, 2_000)]
    [InlineData(4, 10, 7, 1_000)]
    [InlineData(6, 3, 5, 600)]
    [InlineData(64, 1, 7, 2_000)]
    public void ThinningFollowsTheStepRule(int capacity, long stride, long baseStep, long through)
    {
        var log = new ConfigurationLog(RunSegment.LowStatistics, baseStep, stride, capacity, 3, 4.3);
        var made = new Dictionary<long, ConfigurationFrame>();
        AssertRule(log.View, capacity);
        Drive(log, through, made, () =>
        {
            var v = log.View;
            AssertRule(v, capacity);
            for (var i = 0; i < v.Count; i++) Assert.Same(made[v[i].Step], v[i]);
        });
        Assert.True(log.Generation >= 3, $"generation {log.Generation}");
        Assert.Equal((RunSegment.LowStatistics, baseStep, stride, 3, 4.3, ConfigurationLog.FormatVersion),
            (log.View.Segment, log.View.BaseStep, log.View.InitialStride, log.View.AtomCount, log.View.TimeStepFs, log.View.FormatVersion));
    }

    /// <summary>I45-D D242 の表 (上限 4、間隔 50): 200 歩で 50〜200、249 歩も同じ、250 歩で 100・200 (250 自身は残らない)、300・400 で足し、500 歩で 200・400</summary>
    [Fact]
    public void ThinningMatchesTheTableOfI45()
    {
        var log = new ConfigurationLog(RunSegment.HighStatistics, 0, 50, 4, 3, 1);
        foreach (var (through, steps, stride) in new (long, long[], long)[]
        {
            (200, [50, 100, 150, 200], 50), (249, [50, 100, 150, 200], 50), (250, [100, 200], 100), (300, [100, 200, 300], 100), (400, [100, 200, 300, 400], 100),
            (500, [200, 400], 200),
        })
        {
            Drive(log, through);
            Assert.Equal((through, stride), (log.ThroughStep, log.EffectiveStride));
            Assert.Equal(steps, Frames(log.View).Select(f => f.Step));
        }
    }

    /// <summary>用意 (Prepare) だけでは何も変わらない (表の拡張・間引きの歩も)。誤った使い方は例外: 確定済みの歩、保持しない歩のフレーム、保持する歩のフレームの欠け・
    /// 歩と原子数の違い、間引きの歩のフレーム、歩の飛び (I46-D D248・I46-P P223: b = 7・間隔 10 の新しい記録で最初に歩 27 を用意すると、歩 17 を飛ばして Count が規則より少なくなる)。
    /// 組み立ての検査 (奇数・2 未満の上限、間隔 0、負の b、原子 0、非有限・0 の時間刻み)</summary>
    [Fact]
    public void PrepareChangesNothingAndRejectsMisuse()
    {
        var log = new ConfigurationLog(RunSegment.LowEquilibration, 0, 1, 16, 3, 1);
        Drive(log, 16);
        foreach (var step in new long[] { 17, 18 }) // 17 は上限の次 = 間引きの歩 (表の拡張はその前の 16 歩目まで)
        {
            var before = (log.Count, log.ThroughStep, log.EffectiveStride, log.Generation, Frames(log.View));
            _ = log.Prepare(step, log.Keeps(step) ? Synthetic(step) : null);
            Assert.Equal((before.Count, before.ThroughStep, before.EffectiveStride, before.Generation), (log.Count, log.ThroughStep, log.EffectiveStride, log.Generation));
            Assert.Equal(before.Item5, Frames(log.View));
            if (step == 17) Drive(log, 17);
        }
        Assert.Equal((2L, 1, 8), (log.EffectiveStride, log.Generation, log.Count));
        Assert.Throws<ArgumentOutOfRangeException>(() => log.Prepare(17, null));
        Assert.Throws<ArgumentOutOfRangeException>(() => log.Prepare(19, null)); // 18 を飛ばす
        Assert.Throws<ArgumentNullException>(() => log.Prepare(18, null));
        Assert.Throws<ArgumentException>(() => log.Prepare(18, Synthetic(20)));
        var two = new ConfigurationFrame(18, Matrix3d.FromColumns(new(1, 0, 0), new(0, 1, 0), new(0, 0, 1)), [0.0, 0], [0.0, 0], [0.0, 0], [0, 0], [0, 0], [0, 0]);
        Assert.Throws<ArgumentException>(() => log.Prepare(18, two));
        Drive(log, 18);
        Assert.Throws<ArgumentException>(() => log.Prepare(19, Synthetic(19))); // 19 は 2 の倍数でない
        var skipped = new ConfigurationLog(RunSegment.LowStatistics, 7, 10, 64, 3, 1);
        Assert.Throws<ArgumentOutOfRangeException>(() => skipped.Prepare(27, Synthetic(27)));
        Assert.Equal((0, 7L), (skipped.Count, skipped.ThroughStep));
        var full = new ConfigurationLog(RunSegment.LowEquilibration, 0, 1, 2, 3, 1);
        Drive(full, 2);
        Assert.False(full.Keeps(3));
        Assert.Throws<ArgumentException>(() => full.Prepare(3, Synthetic(3)));
        Assert.Throws<ArgumentException>(() => new ConfigurationFrame(1, default, [0.0], [0.0, 1], [0.0], [0], [0], [0]));
        Assert.Throws<ArgumentException>(() => new ConfigurationFrame(1, default, [], [], [], [], [], []));
        foreach (var bad in new Action[]
        {
            () => new ConfigurationLog(RunSegment.LowStatistics, 0, 1, 3, 3, 1), () => new ConfigurationLog(RunSegment.LowStatistics, 0, 1, 0, 3, 1),
            () => new ConfigurationLog(RunSegment.LowStatistics, 0, 0, 4, 3, 1), () => new ConfigurationLog(RunSegment.LowStatistics, -1, 1, 4, 3, 1),
            () => new ConfigurationLog(RunSegment.LowStatistics, 0, 1, 4, 0, 1), () => new ConfigurationLog(RunSegment.LowStatistics, 0, 1, 4, 3, 0),
            () => new ConfigurationLog(RunSegment.LowStatistics, 0, 1, 4, 3, double.NaN),
        })
            Assert.Throws<ArgumentOutOfRangeException>(bad);
    }

    /// <summary>ViewThrough (I45-D D244・I45-P D238): 間引きの歩 (50) を確定した後、49 歩の窓は間引きの前の世代 (4 件、同じフレーム)、50 歩以降はいまの窓。
    /// 追記の歩 (60) の後は 59 歩 = 間引きの後の 2 件。それより前の歩は例外。確定の前は b の窓 (0 件)</summary>
    [Fact]
    public void ViewThroughKeepsTheGenerationBeforeTheLastStep()
    {
        var log = new ConfigurationLog(RunSegment.LowStatistics, 0, 10, 4, 3, 1);
        Assert.Equal((0, 0L), (log.ViewThrough(0).Count, log.ViewThrough(0).ThroughStep));
        Drive(log, 49);
        var before = Frames(log.View);
        Drive(log, 50);
        var old = log.ViewThrough(49);
        Assert.Equal((4, 0, 10L, 49L), (old.Count, old.Generation, old.EffectiveStride, old.ThroughStep));
        Assert.Equal(before, Frames(old));
        foreach (var step in new long[] { 50, 51, 1_000 })
            Assert.Equal((2, 1, 20L, 50L), (log.ViewThrough(step).Count, log.ViewThrough(step).Generation, log.ViewThrough(step).EffectiveStride, log.ViewThrough(step).ThroughStep));
        Assert.Throws<ArgumentOutOfRangeException>(() => log.ViewThrough(48));
        Drive(log, 60);
        Assert.Equal((2, 59L), (log.ViewThrough(59).Count, log.ViewThrough(59).ThroughStep));
        Assert.Equal((3, 60L), (log.ViewThrough(60).Count, log.ViewThrough(60).ThroughStep));
        Assert.Throws<ArgumentOutOfRangeException>(() => log.ViewThrough(58));
    }

    /// <summary>古い窓 (I45-D D243・I45-P の OldConfigurationViewSurvivesCompaction): 書き手 (試験のスレッド) が上限 8・毎歩で確定し、毎歩の窓を Volatile で公開する
    /// (20,000 歩以上、読み手が 20,000 回読むまで)。読み手のスレッドは読むたびに規則と中身 (歩から決まる値) を確かめ、97 回ごとに窓を持ち続ける。
    /// 10 回以上間引いた後に、持ち続けた窓と最初の 3 世代の窓が写しと同じ中身・同じ件数のまま。
    /// I46-D D253: 書き手が投げても finally で読み手を止め、読み手の失敗は Volatile で受け渡し、終わった後に 20,000 回以上読んだことを確かめる</summary>
    [Fact]
    public void OldViewsSurviveThinningAcrossThreads()
    {
        const int capacity = 8;
        var log = new ConfigurationLog(RunSegment.HighEquilibration, 3, 1, capacity, 3, 1);
        var published = new Published(log.View);
        var held = new List<(ConfigurationView View, ConfigurationFrame[] Copy)>();
        var (done, reads) = (0, 0);
        Exception? failure = null;
        var reader = new Thread(() =>
        {
            try
            {
                while (Volatile.Read(ref done) == 0)
                {
                    var v = Volatile.Read(ref published).View;
                    AssertRule(v, capacity);
                    for (var i = 0; i < v.Count; i++) SameContent(Synthetic(v[i].Step), v[i]);
                    if (Interlocked.Increment(ref reads) % 97 == 0) held.Add((v, Frames(v).Select(f => Synthetic(f.Step)).ToArray()));
                }
            }
            catch (Exception e)
            {
                Volatile.Write(ref failure, e);
            }
        });
        reader.Start();
        var generations = new List<(ConfigurationView View, ConfigurationFrame[] Copy)>();
        var generation = -1;
        var clock = Stopwatch.StartNew();
        try
        {
            while ((log.ThroughStep < 20_003 || Volatile.Read(ref reads) < 20_000) && Volatile.Read(ref failure) is null && clock.Elapsed < Limit)
                Drive(log, log.ThroughStep + 1_000, afterStep: () =>
                {
                    var v = log.View;
                    Volatile.Write(ref published, new Published(v));
                    if (v.Generation != generation && generations.Count < 3) generations.Add((v, Frames(v).Select(f => Synthetic(f.Step)).ToArray()));
                    generation = v.Generation;
                });
        }
        finally
        {
            Volatile.Write(ref done, 1);
        }
        Assert.True(reader.Join(Limit));
        Assert.Null(Volatile.Read(ref failure));
        Assert.True(Volatile.Read(ref reads) >= 20_000, $"reads {reads}");
        Assert.True(log.Generation >= 10, $"generation {log.Generation}");
        Assert.Equal(3, generations.Count);
        Assert.NotEmpty(held);
        foreach (var (view, copy) in generations.Concat(held))
        {
            Assert.Equal(copy.Length, view.Count);
            for (var i = 0; i < copy.Length; i++) SameContent(copy[i], view[i]);
        }
    }

    /// <summary>予算の境目 (I45-D D240・I45-P D237): 4³ で K = 64 ちょうどの予算は 64、1 バイト少ないと 62 で拒む (ParamName は予算)、65 件分は偶数の 64、66 件分は 66。
    /// 既定 (256 MiB) は 5³ で 3,710 件 (D の表)、19³ まで受け付け、20³ は拒む (保持しない 0 なら受け付ける)。巨大な予算は表の長さの上限 2³⁰ で止まり、桁あふれしない。
    /// 負の間隔・正でない予算は拒む。1 フレームは 36N + 80 バイト、モーメントの最大は 161 ブロック × 11 成分 × 8 バイト × N。
    /// I46-D D249: 背景実行は既定の条件の拒否と nc の違いをコンストラクタで投げる (原子数分の三重バッファの前。保持しない条件の 20³ は組み立てられる)</summary>
    [Fact]
    public void ConfigurationBudgetBoundaries()
    {
        Assert.Equal(64, new ObservationPlan(4, configurationStride: 1, configurationBudgetBytes: Budget(64)).ConfigurationFramesPerSegment);
        var low = Assert.Throws<ArgumentOutOfRangeException>(() => new ObservationPlan(4, configurationStride: 1, configurationBudgetBytes: Budget(64) - 1));
        Assert.Equal("configurationBudgetBytes", low.ParamName);
        Assert.Equal(64, new ObservationPlan(4, configurationBudgetBytes: Budget(65)).ConfigurationFramesPerSegment);
        Assert.Equal(66, new ObservationPlan(4, configurationBudgetBytes: Budget(66)).ConfigurationFramesPerSegment);
        var standard = new ObservationPlan(5);
        Assert.Equal((50, 256L << 20, 3_710), (standard.ConfigurationStride, standard.ConfigurationBudgetBytes, standard.ConfigurationFramesPerSegment));
        Assert.Equal((Int128)18_080, ConfigurationFrame.Bytes(500));
        Assert.Equal((Int128)(161 * 500 * 11 * 8), standard.MomentsPeakBytes);
        Assert.True(new ObservationPlan(19).ConfigurationFramesPerSegment >= ObservationPlan.MinimumConfigurationFrames);
        Assert.Throws<ArgumentOutOfRangeException>(() => new ObservationPlan(20));
        Assert.Equal(0, new ObservationPlan(20, configurationStride: 0).ConfigurationFramesPerSegment);
        Assert.Equal(1 << 30, new ObservationPlan(1, configurationBudgetBytes: long.MaxValue).ConfigurationFramesPerSegment);
        Assert.Throws<ArgumentOutOfRangeException>(() => new ObservationPlan(int.MaxValue));
        Assert.Throws<ArgumentOutOfRangeException>(() => new ObservationPlan(4, configurationStride: -1));
        foreach (var budget in new[] { 0L, -1L })
            Assert.Equal("configurationBudgetBytes", Assert.Throws<ArgumentOutOfRangeException>(() => new ObservationPlan(4, configurationBudgetBytes: budget)).ParamName);
        var large = new StandardHeatingPlan(cellsPerEdge: 20);
        Assert.Equal("configurationBudgetBytes", Assert.Throws<ArgumentOutOfRangeException>(() => new MdSession(large)).ParamName);
        Assert.Equal("observation", Assert.Throws<ArgumentException>(() => new MdSession(new StandardHeatingPlan(cellsPerEdge: 4), observation: new ObservationPlan(5))).ParamName);
        using var unretained = new MdSession(large, observation: new ObservationPlan(20, configurationStride: 0));
        Assert.Equal(SessionState.Created, unretained.Snapshot.State);
    }

    /// <summary>保持したフレームは観測した完成状態と完全に一致する (製品の写しを使わない記録と、H・位置・像の全要素)。4 区間とも間隔 10 の倍数の歩だけ、
    /// 窓の区間・b・ThroughStep・間隔・原子数・時間刻み・形式の版。歩 0 は区間の外に別に持つ</summary>
    [Fact]
    public void FramesAreTheObservedConfigurations()
    {
        var plan = new StandardHeatingPlan(cellsPerEdge: 4, equilibrationSteps: 30, statisticsSteps: 60, extensionSteps: 11);
        Recorder? recorder = null;
        var x = new HeatingExperiment(plan, wrapObserver: o => recorder = new Recorder(o), observation: new ObservationPlan(4, configurationStride: 10));
        RunToCompletion(x);
        var expected = new (RunSegment, long, long, int)[] { (RunSegment.LowEquilibration, 0, 30, 3), (RunSegment.LowStatistics, 30, 90, 6), (RunSegment.HighEquilibration, 90, 120, 3), (RunSegment.HighStatistics, 120, 180, 6) };
        Assert.Equal(expected, x.Observer.Segments.Select(s => (s.Segment, s.BaseStep, s.LastStep, s.Configurations!.Count)));
        foreach (var s in x.Observer.Segments)
        {
            var v = s.Configurations!.View;
            Assert.Equal((s.Segment, s.BaseStep, s.LastStep, 10L, 10L, 0, 256, plan.TimeStepFs, 1), (v.Segment, v.BaseStep, v.ThroughStep, v.InitialStride, v.EffectiveStride, v.Generation, v.AtomCount, v.TimeStepFs, v.FormatVersion));
            AssertRule(v, x.Observation.ConfigurationFramesPerSegment);
            foreach (var f in Frames(v)) recorder!.AssertSame(f);
        }
        var initial = x.Observer.InitialConfiguration!;
        Assert.Equal(0L, initial.Step);
        recorder!.AssertSame(initial);
    }

    /// <summary>I45-D D244・I45-P D238 (CompactionIsAtomicOnObserverFailure): 毎歩・上限 64 で、低温の統計 (b = 7) の 65 番目 = 歩 72 で間引く。内側の観測者が間引きを確定した後に
    /// 外側が投げると、最後に観測した歩は 71 で、その歩の窓は間引きの前の世代 (64 件、歩 8〜71。間引きの後に残るフレームは同じ参照)。背景実行の Snapshot も同じ窓を出す。
    /// 区間を開いた最初の歩 (8) で外側が投げたときは、その区間を Snapshot に入れない</summary>
    [Fact]
    public void ThinningIsAtomicWhenTheObserverFailsAfterIt()
    {
        var plan = new StandardHeatingPlan(cellsPerEdge: 4, equilibrationSteps: 7, statisticsSteps: 200, extensionSteps: 11);
        var observation = new ObservationPlan(4, configurationStride: 1, configurationBudgetBytes: Budget(64));
        var x = new HeatingExperiment(plan, wrapObserver: o => new ThrowingObserver(o, 72, afterInner: true), observation: observation);
        Assert.Equal(AdvanceStopReason.SegmentBoundary, x.Advance(long.MaxValue).Reason);
        Assert.Throws<InjectedException>(() => x.Advance(long.MaxValue));
        Assert.Equal((72L, 71L, RunFaultKind.Observer), (x.Run.Step, x.Run.LastObservedStep!.Value, x.Run.Fault!.Kind));
        var log = x.Observer.Segments[1].Configurations!;
        Assert.Equal((1, 32, 72L, 2L), (log.Generation, log.Count, log.ThroughStep, log.EffectiveStride));
        var old = log.ViewThrough(71);
        Assert.Equal((0, 64, 71L, 1L), (old.Generation, old.Count, old.ThroughStep, old.EffectiveStride));
        Assert.Equal(Enumerable.Range(8, 64).Select(s => (long)s), Frames(old).Select(f => f.Step));
        for (var i = 0; i < log.Count; i++) Assert.Same(old[2 * i + 1], log.View[i]);

        using (var s = new MdSession(plan, double.PositiveInfinity, double.PositiveInfinity, wrapObserver: o => new ThrowingObserver(o, 72, afterInner: true), observation: observation))
        {
            s.Start();
            var f = WaitFor(s, z => z.State == SessionState.Faulted);
            Assert.Equal((SessionFailureKind.Observer, 71L, 71L), (f.Failure!.Kind, f.LastObservedStep!.Value, f.TimelineThroughStep!.Value));
            var views = f.Configurations!;
            Assert.Equal([(RunSegment.LowEquilibration, 7, 7L, 0), (RunSegment.LowStatistics, 64, 71L, 0)], views.Select(v => (v.Segment, v.Count, v.ThroughStep, v.Generation)));
            Assert.Equal(Frames(old).Select(z => z.Step), Frames(views[1]).Select(z => z.Step));
            for (var i = 0; i < old.Count; i++) SameContent(old[i], views[1][i]);
        }
        using (var s = new MdSession(plan, double.PositiveInfinity, double.PositiveInfinity, wrapObserver: o => new ThrowingObserver(o, 8, afterInner: true), observation: observation))
        {
            s.Start();
            var f = WaitFor(s, z => z.State == SessionState.Faulted);
            Assert.Equal(7L, f.LastObservedStep!.Value);
            Assert.Equal([(RunSegment.LowEquilibration, 7)], f.Configurations!.Select(v => (v.Segment, v.Count)));
            Assert.Equal(0L, f.InitialConfiguration!.Step);
        }
    }

    /// <summary>低温の集計の解放 (I45-D D246・I45-P D239、HeatReleasesOnlyPublishedLowMoments): 加熱の要求の直後・0 歩では保ち、高温の最初の歩を観測した後に解放する
    /// (発行済みの低温の版と原子の表は残る、作り直しは InvalidOperationException、平衡化と高温の統計は解放しない)。
    /// 高温の最初の積分の失敗・観測者の失敗 (内側の前・後) では保つ。低温の結果の作成が失敗して版が無いまま加熱しても保つ。延長して版 2 を発行した後の加熱では解放する。
    /// 低温の統計は (7, 30] (構造の標本 2 つ。1 つでは原子の表を作らない)、加熱の確定は歩 31。
    /// I46-D D252: 統計の途中 (歩 20) で集計を直接解放すると、途中結果の作成 (Build) が InvalidOperationException (検査が無ければ変位の結果を黙って省く)</summary>
    [Fact]
    public void LowMomentsAreReleasedOnlyAfterHeatingIsObserved()
    {
        var small = new StandardHeatingPlan(cellsPerEdge: 4, equilibrationSteps: 7, statisticsSteps: 23, extensionSteps: 11);
        var x = new HeatingExperiment(small);
        AdvanceTo(x, AdvanceStopReason.AwaitingHeating);
        var low = x.Observer.Segments[1];
        Assert.NotNull(low.Moments);
        x.Heat();
        Assert.Equal(0, x.Advance(0).AdvancedSteps);
        Assert.False(x.LowMomentsReleased || low.MomentsReleased);
        Assert.Equal(1, x.Advance(1).AdvancedSteps);
        Assert.Equal(31L, x.Run.HeatAppliedAtStep);
        Assert.True(x.LowMomentsReleased && low.MomentsReleased);
        Assert.Null(low.Moments);
        Assert.NotNull(x.CompletedResults[1].Displacements!.Atoms);
        Assert.NotNull(low.Configurations);
        Assert.Throws<InvalidOperationException>(() => AtomicDisplacementStatistics.From(low, x.Observation, x.Observer.ReferenceFractional, true));
        AdvanceTo(x, AdvanceStopReason.Completed);
        Assert.Equal([false, true, false, false], x.Observer.Segments.Select(s => s.MomentsReleased));
        Assert.NotNull(x.Observer.Segments[3].Moments);
        Assert.NotNull(x.CompletedResults[3].Displacements!.Atoms);

        var failures = new Func<HeatingExperiment>[]
        {
            () => new HeatingExperiment(small, lj => new FailingProvider(lj) { FailAt = 31 }),
            () => new HeatingExperiment(small, wrapObserver: o => new ThrowingObserver(o, 31, afterInner: false)),
            () => new HeatingExperiment(small, wrapObserver: o => new ThrowingObserver(o, 31, afterInner: true)),
        };
        foreach (var create in failures)
        {
            var y = create();
            AdvanceTo(y, AdvanceStopReason.AwaitingHeating);
            y.Heat();
            try
            {
                Assert.Equal(AdvanceStopReason.Faulted, y.Advance(1).Reason);
            }
            catch (InjectedException)
            {
            }
            Assert.Equal(HeatingPhase.Faulted, y.Run.Phase);
            Assert.False(y.LowMomentsReleased);
            Assert.NotNull(y.Observer.Segments[1].Moments);
        }

        var broken = true;
        var unpublished = new HeatingExperiment(small, beforeBuild: s => { if (broken && s.Segment == RunSegment.LowStatistics && s.LastStep == 30) throw new InjectedException("Build failed."); });
        AdvanceTo(unpublished, AdvanceStopReason.SegmentBoundary);
        Assert.Throws<InjectedException>(() => unpublished.Advance(long.MaxValue));
        broken = false;
        Assert.Equal(HeatingPhase.AwaitingHeating, unpublished.Run.Phase);
        unpublished.Heat();
        AdvanceTo(unpublished, AdvanceStopReason.Completed);
        Assert.DoesNotContain(unpublished.CompletedResults, r => r.Segment == RunSegment.LowStatistics);
        Assert.False(unpublished.LowMomentsReleased);
        Assert.NotNull(unpublished.Observer.Segments[1].Moments);

        var extended = new HeatingExperiment(small);
        AdvanceTo(extended, AdvanceStopReason.AwaitingHeating);
        extended.Extend();
        AdvanceTo(extended, AdvanceStopReason.AwaitingHeating);
        extended.Heat();
        extended.Advance(1);
        Assert.True(extended.LowMomentsReleased);
        Assert.Equal([1L, 2L], extended.CompletedResults.Where(r => r.Segment == RunSegment.LowStatistics).Select(r => r.Version!.Value));

        var direct = new HeatingExperiment(small);
        Assert.Equal(AdvanceStopReason.SegmentBoundary, direct.Advance(long.MaxValue).Reason);
        Assert.Equal(13, direct.Advance(13).AdvancedSteps);
        Assert.NotNull(direct.CurrentResult()!.Displacements);
        direct.Observer.Segments[1].ReleaseMoments();
        Assert.Throws<InvalidOperationException>(() => direct.CurrentResult());
    }

    /// <summary>I46-D D247: 同期実行の結果は実行の最後の観測歩まで。低温の統計 (7, 27] の最後の歩 27 で、内側が観測した後に外側が投げると、
    /// 観測者の区間は 27 まで進むが最後の観測歩は 26 で、途中結果は null、失敗の後の Advance(0) は版を発行しない (直す前は歩 27 までの完成した版 1 を発行した)。
    /// 内側の前に投げたときは歩 26 までの版なしの途中結果。背景実行の Current も null</summary>
    [Fact]
    public void SynchronousResultsStopAtTheLastObservedStep()
    {
        var plan = new StandardHeatingPlan(cellsPerEdge: 4, equilibrationSteps: 7, statisticsSteps: 20, extensionSteps: 11);
        foreach (var afterInner in new[] { true, false })
        {
            var x = new HeatingExperiment(plan, wrapObserver: o => new ThrowingObserver(o, 27, afterInner));
            Assert.Equal(AdvanceStopReason.SegmentBoundary, x.Advance(long.MaxValue).Reason);
            Assert.Throws<InjectedException>(() => x.Advance(long.MaxValue));
            Assert.Equal((27L, 26L), (x.Run.Step, x.Run.LastObservedStep!.Value));
            Assert.Equal(afterInner ? 27L : 26L, x.Observer.Segments[1].LastStep);
            var current = x.CurrentResult();
            if (afterInner) Assert.Null(current);
            else Assert.Equal((26L, (long?)null, false), (current!.ThroughStep, current.Version, current.IsComplete));
            var r = x.Advance(0);
            Assert.Equal((0L, AdvanceStopReason.Faulted), (r.AdvancedSteps, r.Reason));
            Assert.Equal([RunSegment.LowEquilibration], x.CompletedResults.Select(z => z.Segment));
        }
        using var s = new MdSession(plan, double.PositiveInfinity, double.PositiveInfinity, wrapObserver: o => new ThrowingObserver(o, 27, afterInner: true));
        s.Start();
        var f = WaitFor(s, z => z.State == SessionState.Faulted);
        Assert.Equal((26L, (IntervalResult?)null), (f.LastObservedStep!.Value, f.Current));
        Assert.Equal([RunSegment.LowEquilibration], f.CompletedResults.Select(z => z.Segment));
    }

    /// <summary>保持の非干渉 (I45-P P217・ConfigurationRetentionDoesNotChangeTrajectory): 保持しない・既定 (50 歩)・毎歩で上限 64 (低温・高温の統計とも 2 回間引く) の 3 通りで、
    /// 最後の位置・速度・像・両方の乱数と、発行した区間の結果 (RunId を除く) が同じ。保持しない条件では歩 0 の配置も持たない</summary>
    [Fact]
    public void RetentionDoesNotChangeTheRun()
    {
        var plan = new StandardHeatingPlan(cellsPerEdge: 4, equilibrationSteps: 7, statisticsSteps: 150, extensionSteps: 11);
        var runs = new[] { new ObservationPlan(4, configurationStride: 0), new ObservationPlan(4), new ObservationPlan(4, configurationStride: 1, configurationBudgetBytes: Budget(64)) }
            .Select(o => new HeatingExperiment(plan, observation: o)).ToArray();
        foreach (var x in runs) RunToCompletion(x);
        Assert.All(runs[0].Observer.Segments, s => Assert.Null(s.Configurations));
        Assert.Null(runs[0].Observer.InitialConfiguration);
        Assert.All(runs[1..], x => Assert.Equal(0L, x.Observer.InitialConfiguration!.Step));
        Assert.Equal([0, 2, 0, 2], runs[2].Observer.Segments.Select(s => s.Configurations!.Generation));
        var a = runs[0].Run.Current;
        foreach (var x in runs[1..])
        {
            var b = x.Run.Current;
            Assert.Equal((a.Step, a.ThermostatRandomState, a.BarostatRandomState, a.Cell.H), (b.Step, b.ThermostatRandomState, b.BarostatRandomState, b.Cell.H));
            foreach (var (u, w) in new[] { (a.X.ToArray(), b.X.ToArray()), (a.Y.ToArray(), b.Y.ToArray()), (a.Z.ToArray(), b.Z.ToArray()),
                (a.Vx.ToArray(), b.Vx.ToArray()), (a.Vy.ToArray(), b.Vy.ToArray()), (a.Vz.ToArray(), b.Vz.ToArray()) })
                Assert.Equal(u, w);
            foreach (var (u, w) in new[] { (a.ImageX.ToArray(), b.ImageX.ToArray()), (a.ImageY.ToArray(), b.ImageY.ToArray()), (a.ImageZ.ToArray(), b.ImageZ.ToArray()) })
                Assert.Equal(u, w);
            Assert.Equal(runs[0].CompletedResults.Select(r => r with { RunId = Guid.Empty }), x.CompletedResults.Select(r => r with { RunId = Guid.Empty }));
        }
    }

    /// <summary>延長 (I45-P の ExtensionKeepsConfigurationPhase): b = 7 (間隔の倍数でない) の低温の統計を 3 回、高温の統計を 2 回延長し、待ちごとに全区間の窓が規則どおり
    /// (毎歩・上限 64 は間引きを重ね、間隔 10 は間引かない)。延長は区間の番号を数え直さない</summary>
    [Theory]
    [InlineData(1, 64)]
    [InlineData(10, 0)]
    public void ExtensionKeepsTheConfigurationPhase(int stride, int capacity)
    {
        var plan = new StandardHeatingPlan(cellsPerEdge: 4, equilibrationSteps: 7, statisticsSteps: 40, extensionSteps: 30);
        var observation = capacity > 0 ? new ObservationPlan(4, configurationStride: stride, configurationBudgetBytes: Budget(capacity)) : new ObservationPlan(4, configurationStride: stride);
        var x = new HeatingExperiment(plan, observation: observation);
        void Check()
        {
            foreach (var s in x.Observer.Segments)
            {
                var v = s.Configurations!.View;
                Assert.Equal(s.LastStep, v.ThroughStep);
                AssertRule(v, observation.ConfigurationFramesPerSegment);
            }
        }
        AdvanceTo(x, AdvanceStopReason.AwaitingHeating);
        Check();
        for (var i = 0; i < 3; i++)
        {
            x.Extend();
            AdvanceTo(x, AdvanceStopReason.AwaitingHeating);
            Check();
        }
        Assert.Equal(137L, x.Observer.Segments[1].LastStep);
        x.Heat();
        AdvanceTo(x, AdvanceStopReason.Completed);
        for (var i = 0; i < 2; i++)
        {
            x.Extend();
            AdvanceTo(x, AdvanceStopReason.Completed);
            Check();
        }
        if (stride == 1) Assert.Equal(2, x.Observer.Segments[1].Configurations!.Generation);
    }

    /// <summary>背景実行の Snapshot (I45-D D239・D243): 毎歩発行の実行を UI 側から読み続け、どの Snapshot の窓も規則どおり (最後の区間は TimelineThroughStep まで)。
    /// 最初にフレームを持った Snapshot の窓は完了の後も同じ中身。完了の窓 4 つと歩 0 の配置は同じ条件の同期実行と同じ中身</summary>
    [Fact]
    public void SnapshotCarriesConfigurationViews()
    {
        var plan = new StandardHeatingPlan(cellsPerEdge: 4, equilibrationSteps: 7, statisticsSteps: 60, extensionSteps: 11);
        var observation = new ObservationPlan(4, configurationStride: 10);
        var sync = new HeatingExperiment(plan, observation: observation);
        RunToCompletion(sync);
        using var s = new MdSession(plan, double.PositiveInfinity, double.PositiveInfinity, observation: observation);
        s.Start();
        (ConfigurationView View, ConfigurationFrame[] Copy)? early = null;
        var heated = false;
        var clock = Stopwatch.StartNew();
        SessionSnapshot last;
        while (true)
        {
            last = s.Snapshot;
            if (last.Configurations is { } views)
            {
                foreach (var v in views) AssertRule(v, observation.ConfigurationFramesPerSegment);
                if (views.Count > 0) Assert.Equal(last.TimelineThroughStep, views[^1].ThroughStep);
                if (early is null && views.Count > 0 && views[^1].Count > 0) early = (views[^1], Frames(views[^1]));
            }
            if (last.State == SessionState.Waiting && last.Progress?.Phase == HeatingPhase.Completed) break;
            if (!heated && last.State == SessionState.Waiting && last.Progress?.Phase == HeatingPhase.AwaitingHeating) heated = s.RequestHeat() > 0;
            Assert.NotEqual(SessionState.Faulted, last.State);
            if (clock.Elapsed > Limit) throw new TimeoutException($"The run did not complete; last snapshot: {last}");
        }
        Assert.NotNull(early);
        Assert.Equal(early.Value.Copy, Frames(early.Value.View));
        var done = last.Configurations!;
        Assert.Equal(4, done.Count);
        for (var k = 0; k < 4; k++)
        {
            var expected = sync.Observer.Segments[k].Configurations!.View;
            Assert.Equal((expected.Segment, expected.BaseStep, expected.ThroughStep, expected.Count), (done[k].Segment, done[k].BaseStep, done[k].ThroughStep, done[k].Count));
            for (var i = 0; i < expected.Count; i++) SameContent(expected[i], done[k][i]);
        }
        SameContent(sync.Observer.InitialConfiguration!, last.InitialConfiguration!);
    }

    /// <summary>保持したフレームからの再集計 (2 パス、原子ごとの固定の原点 = 最初のフレームの像を long で引く)。重心は質量の重みで除く。
    /// 戻り値の平均は原点の分 (oᵢ − ō) を戻した値 (I45-P P215)</summary>
    static (Vec3d[] Mean, SymmetricTensor3[] Covariance) Reaggregate(IReadOnlyList<ConfigurationFrame> frames, ReadOnlySpan<Vec3d> reference, ReadOnlySpan<double> masses, int originFrame = 0)
    {
        var (n, m) = (reference.Length, frames.Count);
        var origin = frames[originFrame].Images.ToArray();
        var total = 0.0;
        foreach (var w in masses) total += w;
        var d = new Vec3d[m, n];
        for (var t = 0; t < m; t++)
        {
            var f = frames[t];
            var inverse = Cell.Create(f.H).InverseH;
            var r = f.PositionsA;
            var image = f.Images;
            var q = new Vec3d[n];
            var c = Vec3d.Zero;
            for (var i = 0; i < n; i++)
            {
                var s = inverse * new Vec3d(r[3 * i], r[3 * i + 1], r[3 * i + 2]);
                var shift = new Vec3d((long)image[3 * i] - origin[3 * i], (long)image[3 * i + 1] - origin[3 * i + 1], (long)image[3 * i + 2] - origin[3 * i + 2]);
                q[i] = s + shift - reference[i];
                c += masses[i] / total * q[i];
            }
            for (var i = 0; i < n; i++) d[t, i] = q[i] - c;
        }
        var offset = Vec3d.Zero;
        for (var i = 0; i < n; i++) offset += masses[i] / total * new Vec3d(origin[3 * i], origin[3 * i + 1], origin[3 * i + 2]);
        var (mean, covariance) = (new Vec3d[n], new SymmetricTensor3[n]);
        for (var i = 0; i < n; i++)
        {
            var mu = Vec3d.Zero;
            for (var t = 0; t < m; t++) mu += d[t, i];
            mu = 1.0 / m * mu;
            double xx = 0, yy = 0, zz = 0, xy = 0, xz = 0, yz = 0;
            for (var t = 0; t < m; t++)
            {
                var e = d[t, i] - mu;
                (xx, yy, zz, xy, xz, yz) = (xx + e.X * e.X, yy + e.Y * e.Y, zz + e.Z * e.Z, xy + e.X * e.Y, xz + e.X * e.Z, yz + e.Y * e.Z);
            }
            mean[i] = mu + new Vec3d(origin[3 * i], origin[3 * i + 1], origin[3 * i + 2]) - offset;
            covariance[i] = new SymmetricTensor3(xx / m, yy / m, zz / m, xy / m, xz / m, yz / m);
        }
        return (mean, covariance);
    }

    /// <summary>共分散の 6 成分が相対 relative·√(CppCqq) (と 10⁻²⁰ の絶対) で一致</summary>
    static void NearCovariance(SymmetricTensor3 expected, SymmetricTensor3 actual, string what, double relative = 1e-10)
    {
        double[] e = [expected.XX, expected.YY, expected.ZZ, expected.XY, expected.XZ, expected.YZ], a = [actual.XX, actual.YY, actual.ZZ, actual.XY, actual.XZ, actual.YZ];
        double[] scale = [expected.XX, expected.YY, expected.ZZ, Math.Sqrt(expected.XX * expected.YY), Math.Sqrt(expected.XX * expected.ZZ), Math.Sqrt(expected.YY * expected.ZZ)];
        for (var c = 0; c < 6; c++) Near.Absolute(e[c], a[c], relative * scale[c] + 1e-20, $"{what} component {c}");
    }

    /// <summary>同じ標本での一致 (I45-D P216・I45-P P216): 配置と構造の標本を同じ 10 歩ごとにし、低温の統計 (300 歩、30 標本) の保持したフレームから 2 パスで再集計した
    /// 原子ごとの平均 (分率の絶対 10⁻¹²)・共分散 (相対 10⁻¹⁰)・U (同じ熱力学の ā で (nc·ā)²C) が、A1a のオンラインの集計 (版のある結果の原子の表) と一致</summary>
    [Fact]
    public void ReaggregatedFramesMatchTheOnlineMoments()
    {
        var plan = new StandardHeatingPlan(cellsPerEdge: 4, equilibrationSteps: 20, statisticsSteps: 300, extensionSteps: 11);
        var x = new HeatingExperiment(plan, observation: new ObservationPlan(4, configurationStride: 10));
        AdvanceTo(x, AdvanceStopReason.AwaitingHeating);
        var result = x.CompletedResults[1].Displacements!;
        var atoms = result.Atoms!;
        var frames = Frames(x.Observer.Segments[1].Configurations!.View);
        Assert.Equal(30L, result.SampleCount);
        Assert.Equal(30, frames.Length);
        var masses = Enumerable.Repeat(plan.Scale.MassU, plan.AtomCount).ToArray();
        var (mean, covariance) = Reaggregate(frames, x.Observer.ReferenceFractional, masses);
        var scale = 4 * result.LatticeConstantA!.Value * (4 * result.LatticeConstantA!.Value);
        for (var i = 0; i < plan.AtomCount; i++)
        {
            var a = atoms[i];
            Near.Absolute(a.MeanDisplacementFractional.X, mean[i].X, 1e-12, "mean x");
            Near.Absolute(a.MeanDisplacementFractional.Y, mean[i].Y, 1e-12, "mean y");
            Near.Absolute(a.MeanDisplacementFractional.Z, mean[i].Z, 1e-12, "mean z");
            NearCovariance(a.CovarianceFractional, covariance[i], $"atom {i}");
            NearCovariance(a.UA2, scale * covariance[i], $"U of atom {i}");
        }
    }

    /// <summary>標本の違い (I45-D P216・I45-P P217): 等質量の 2 原子を逆向きに動かし、10 歩ごとの分率変位を (+δ, −δ, +δ, −δ, 0) の繰り返しにする。
    /// 10 歩ごとの集計 (A1a のモーメント) は Cxx = 4δ²/5、50 歩ごとの配置は常に同じ位相 (0) なので再集計の共分散は 0 (50 歩と 10 歩で同じ ADP を期待してはいけない)</summary>
    [Fact]
    public void CoarseFramesMissPeriodicMotion()
    {
        const double delta = 1.0 / 128;
        double[] pattern = [1, -1, 1, -1, 0];
        var h = Matrix3d.FromColumns(new(8, 0, 0), new(0, 8, 0), new(0, 0, 8));
        Vec3d[] reference = [new(0.25, 0.25, 0.25), new(0.75, 0.75, 0.75)];
        var log = new ConfigurationLog(RunSegment.LowStatistics, 0, 50, 64, 2, 1);
        var moments = new AtomDisplacementMoments(2, 0, 100_000);
        for (long step = 1; step <= 1_000; step++)
        {
            var p = step % 10 == 0 ? pattern[(step / 10 - 1) % 5] * delta : double.NaN;
            if (step % 10 == 0) moments.Add(step, [p, -p], [0.0, 0], [0.0, 0]);
            ConfigurationFrame? frame = null;
            if (log.Keeps(step))
            {
                double[] x = [8 * (reference[0].X + p), 8 * (reference[1].X - p)], y = [8 * reference[0].Y, 8 * reference[1].Y], z = [8 * reference[0].Z, 8 * reference[1].Z];
                frame = new ConfigurationFrame(step, h, x, y, z, [0, 0], [0, 0], [0, 0]);
            }
            log.Commit(log.Prepare(step, frame));
        }
        Assert.Equal(100L, moments.CurrentCount);
        foreach (var i in new[] { 0, 1 }) Near.Relative(4 * delta * delta / 5, moments.Current[i * AtomDisplacementMoments.Components + 3] / moments.CurrentCount, 1e-12, "Cxx of 10-step samples");
        var (mean, covariance) = Reaggregate(Frames(log.View), reference, [1.0, 1.0]);
        Assert.Equal(20, log.Count);
        Assert.All(covariance, c => Assert.Equal(0.0, c.XX));
        Assert.All(mean, mu => Assert.Equal(0.0, mu.X));
    }

    /// <summary>大きな整数像 (I44 D236・P214、I45-P P215・P217): 原子 0 は像 2²⁹ のまま格子点 1 − 2⁻¹⁴ の周りで境界を行き来し (像が 2²⁹ と 2²⁹ + 1)、原子 1 は像 −2²⁹ + 3。
    /// 変位は 2⁻⁴⁰ の倍数 (位置は正確に表せる)。折り返した位置と像を別に持つフレームから固定の原点で整数を先に引けば、共分散は生成した変位の 2 パスと相対 10⁻¹² で一致し、
    /// 原点を別のフレーム (間引きの後の最初のフレームに相当) にしても同じ。像を足した double の連続座標からでは小数部分が 2²⁹ 付近で 2⁻²³ (−2²⁹ + 3 付近は 2⁻²⁴) に丸まり、
    /// 相対 10⁻⁶ より大きくずれる。I46-P P224: 6 成分とも成分ごとの尺度 √(CppCqq) で比べる。
    /// 基準は歩 0 の折り返した分率 (像を含めない)。像を含む基準を渡すと最後の引き算で小数部分を失う (I46-P P219。再集計を製品に置く段で基準と初期の像を分ける)</summary>
    [Fact]
    public void FixedOriginKeepsSmallDisplacementsOfLargeImages()
    {
        const int big = 1 << 29;
        var random = new Random(45);
        var h = Matrix3d.FromColumns(new(8, 0, 0), new(0, 8, 0), new(0, 0, 8));
        Vec3d[] reference = [new(1 - Math.ScaleB(1, -14), 0.5, 0.5), new(0.25, 0.25, 0.25)];
        int[] baseImage = [big, -big + 3];
        double Small() => Math.ScaleB(random.Next(-(1 << 28), 1 << 28), -40); // |δ| < 2⁻¹²、2⁻⁴⁰ の倍数
        var frames = new List<ConfigurationFrame>();
        var deltas = new List<(Vec3d, Vec3d)>();
        var crossed = false;
        for (long step = 1; step <= 40; step++)
        {
            Vec3d[] delta = [new(Small(), Small(), Small()), new(Small(), Small(), Small())];
            deltas.Add((delta[0], delta[1]));
            double[] x = new double[2], y = new double[2], z = new double[2];
            int[] ix = new int[2], iy = new int[2], iz = new int[2];
            for (var i = 0; i < 2; i++)
            {
                var s = reference[i] + delta[i];
                var wrap = s.X >= 1 ? 1 : 0;
                crossed |= wrap == 1;
                (x[i], y[i], z[i]) = (8 * (s.X - wrap), 8 * s.Y, 8 * s.Z);
                (ix[i], iy[i], iz[i]) = (baseImage[i] + wrap, 0, 0);
            }
            frames.Add(new ConfigurationFrame(step, h, x, y, z, ix, iy, iz));
        }
        Assert.True(crossed);
        // 生成した変位からの期待値 (重心を除き 2 パス)
        var truth = new SymmetricTensor3[2];
        for (var i = 0; i < 2; i++)
        {
            var e = deltas.Select(d => (i == 0 ? d.Item1 : d.Item2) - 0.5 * (d.Item1 + d.Item2)).ToArray();
            var mu = 1.0 / e.Length * e.Aggregate(Vec3d.Zero, (a, b) => a + b);
            var c = e.Select(v => v - mu).ToArray();
            truth[i] = new SymmetricTensor3(c.Average(v => v.X * v.X), c.Average(v => v.Y * v.Y), c.Average(v => v.Z * v.Z), c.Average(v => v.X * v.Y), c.Average(v => v.X * v.Z), c.Average(v => v.Y * v.Z));
        }
        foreach (var origin in new[] { 0, 7 })
        {
            var (_, covariance) = Reaggregate(frames, reference, [1.0, 1.0], origin);
            for (var i = 0; i < 2; i++) NearCovariance(truth[i], covariance[i], $"origin {origin} atom {i}", 1e-12);
        }
        // 像を double に足した連続座標 (原点を引かない) は小数部分を失う
        var naive = frames.Select(f => Enumerable.Range(0, 2).Select(i => (f.PositionsA[3 * i] / 8 + f.Images[3 * i]) - (reference[i].X + baseImage[i])).ToArray()).ToArray();
        var naiveX = naive.Select(u => u[0] - 0.5 * (u[0] + u[1])).ToArray();
        var naiveMean = naiveX.Average();
        var naiveXX = naiveX.Average(v => (v - naiveMean) * (v - naiveMean));
        Assert.True(Math.Abs(naiveXX - truth[0].XX) > 1e-6 * truth[0].XX, $"naive {naiveXX:R} vs {truth[0].XX:R}");
    }
}
