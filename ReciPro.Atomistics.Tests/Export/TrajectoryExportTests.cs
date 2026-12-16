using System.Diagnostics;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using ReciPro.Atomistics.Execution;
using ReciPro.Atomistics.Export;
using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Runs;

namespace ReciPro.Atomistics.Tests.Export;

/// <summary>261217Cl 追加 (A2a-1、設計書 §8.12「A2」、codex2 I48-D D257〜D272・I48-P P225〜P234): 軌跡の extxyz の書き出しと自己形式の厳密な読み手。
/// 往復のビット一致 (H・位置・像・歩・時刻・熱力学)・同じ歩の熱力学だけ・区間の目標・観測者の外側の失敗の後と転記の失敗の後の上限・捕捉の後の間引き・受理した操作の記録・
/// 折り返しの帯と大きな像・三斜のセル・カルチャ・行の順・元素と質量・空の書き出し・壊れた入力・宣言の上限・取り消し</summary>
public class TrajectoryExportTests
{
    /// <summary>4³ = 256 原子の 1 フレームの大きさ 36N + 80</summary>
    const long Frame256 = 36 * 256 + 80;

    static readonly Guid RunA = Guid.Parse("11111111-2222-3333-4444-555555555555");
    static readonly Guid ExportA = Guid.Parse("aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee");
    static readonly TimeSpan Limit = TimeSpan.FromSeconds(60);

    /// <summary>4³ で 1 区間の上限がちょうど k になる予算</summary>
    static long Budget(int k) => ObservationPlan.ConfigurationSegments * k * Frame256;

    sealed class InjectedException(string message) : Exception(message);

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

    static (byte[] Bytes, ExtxyzWriteResult Result) Write(TrajectoryExportLayout layout, CancellationToken cancellation = default)
    {
        using var stream = new MemoryStream();
        var result = ExtxyzWriter.Write(stream, layout, cancellation);
        return (stream.ToArray(), result);
    }

    static ExtxyzTrajectory Read(byte[] bytes, ExtxyzReadLimits? limits = null) => ExtxyzReader.Read(new MemoryStream(bytes), limits);

    static long[] Bits(ReadOnlySpan<double> values)
    {
        var a = new long[values.Length];
        for (var i = 0; i < a.Length; i++) a[i] = BitConverter.DoubleToInt64Bits(values[i]);
        return a;
    }

    static long[] Bits(Matrix3d h) => Bits([h.M00, h.M01, h.M02, h.M10, h.M11, h.M12, h.M20, h.M21, h.M22]);

    /// <summary>2 つのフレームの歩・H・位置・像がビットで同じ (負のゼロも区別する)</summary>
    static void SameBits(ConfigurationFrame expected, ConfigurationFrame actual)
    {
        Assert.Equal((expected.Step, expected.AtomCount), (actual.Step, actual.AtomCount));
        Assert.Equal(Bits(expected.H), Bits(actual.H));
        Assert.Equal(Bits(expected.PositionsA), Bits(actual.PositionsA));
        Assert.Equal(expected.Images.ToArray(), actual.Images.ToArray());
    }

    static ConfigurationFrame[] Frames(in ConfigurationView view)
    {
        var a = new ConfigurationFrame[view.Count];
        for (var i = 0; i < a.Length; i++) a[i] = view[i];
        return a;
    }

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

    static void RunToCompletion(HeatingExperiment x)
    {
        AdvanceTo(x, AdvanceStopReason.AwaitingHeating);
        x.Heat();
        AdvanceTo(x, AdvanceStopReason.Completed);
    }

    /// <summary>I48-D D265 の例: 平衡化 7 歩・統計 38 歩、配置 7 歩ごと・熱力学 5 歩ごと (加熱の要求は歩 45、確定は 46)</summary>
    static (StandardHeatingPlan Plan, ObservationPlan Observation) D265() =>
        (new StandardHeatingPlan(cellsPerEdge: 4, equilibrationSteps: 7, statisticsSteps: 38, extensionSteps: 11), new ObservationPlan(4, configurationStride: 7, configurationBudgetBytes: Budget(64)));

    /// <summary>往復 (D265 の 13 枚): 歩 0・7・14・21・28・35・42・52・59・66・73・80・87 を順に書き、読んだ H・位置・像・歩は保持した配置とビットで同じ。Time = 歩 × Δt、
    /// 区間・b・実効の間隔・役割、目標は区間の条件 (低温の 7 枚は低温、高温の平衡化の最初の 52 から高温)。熱力学は同じ (区間, b, 歩) の標本がある歩 42・87 だけ
    /// (歩 35 は全体の歩が 5 の倍数でも区間内で 28 歩目で無い)。値は全系 = N × 原子あたり、total = K + U、圧力は標本の値。元素は Ar で質量の列は無い。
    /// SHA-256 とバイト数は書いたバイト列そのもの</summary>
    [Fact]
    public void RoundTripReproducesTheRetainedConfigurations()
    {
        var (plan, observation) = D265();
        var x = new HeatingExperiment(plan, runId: RunA, observation: observation);
        RunToCompletion(x);
        Assert.Equal((45L, 46L), (x.Run.HeatRequestedAtStep!.Value, x.Run.HeatAppliedAtStep!.Value));
        var source = TrajectoryExportSource.Capture(x);
        var layout = TrajectoryExportLayout.Create(source, exportId: ExportA);
        Assert.Equal((13L, TrajectoryEmptyReason.None, "Ar", false), (layout.FrameCount, layout.EmptyReason, layout.Species, layout.WritesMasses));
        var (bytes, result) = Write(layout);
        Assert.Equal((13L, (long)bytes.Length), (result.FrameCount, result.Bytes));
        Assert.Equal(SHA256.HashData(bytes), result.Sha256);
        Assert.DoesNotContain((byte)'\r', bytes);
        var read = Read(bytes);
        Assert.Equal((RunA, ExportA, 256, plan.TimeStepFs), (read.RunId, read.ExportId, read.AtomCount, read.TimeStepFs));
        Assert.All(read.Species, s => Assert.Equal("Ar", s));
        Assert.Null(read.Masses);
        Assert.Equal([0L, 7, 14, 21, 28, 35, 42, 52, 59, 66, 73, 80, 87], read.Frames.Select(f => f.Configuration.Step));

        var expected = new List<(ConfigurationFrame Frame, RunSegment? Segment, long? Base, long? Stride)> { (x.Observer.InitialConfiguration!, null, null, null) };
        foreach (var v in source.Configurations) expected.AddRange(Frames(v).Select(f => (f, (RunSegment?)v.Segment, (long?)v.BaseStep, (long?)v.EffectiveStride)));
        Assert.Equal(13, expected.Count);
        var samples = x.Observer.Segments.SelectMany(s => s.Thermodynamic.Select(t => (s.Segment, s.BaseStep, t))).ToArray();
        for (var i = 0; i < 13; i++)
        {
            var (e, f) = (expected[i], read.Frames[i]);
            Assert.Equal(i, f.Index);
            SameBits(e.Frame, f.Configuration);
            Assert.Equal(BitConverter.DoubleToInt64Bits(e.Frame.Step * plan.TimeStepFs), BitConverter.DoubleToInt64Bits(f.TimeFs));
            Assert.Equal((e.Segment, e.Base, e.Stride), (f.Segment, f.SegmentBaseStep, f.Stride));
            Assert.Equal(i == 0 ? "initial" : "trajectory", f.Keys["rp_role"]);
            if (e.Segment is { } segment)
            {
                var high = segment is RunSegment.HighEquilibration or RunSegment.HighStatistics;
                Assert.Equal(high ? plan.HighTemperatureK : plan.LowTemperatureK, f.TargetTemperatureK);
                Assert.Equal(plan.PressureEvPerA3, f.TargetPressureEvPerA3);
                Assert.Equal(e.Frame.Step >= 52, high);
            }
            else Assert.Null(f.TargetTemperatureK);
            var match = samples.Where(s => s.t.Step == e.Frame.Step && s.Segment == e.Segment && s.BaseStep == e.Base).ToArray();
            if (match.Length == 0) Assert.Null(f.Thermodynamics);
            else
            {
                var t = match.Single().t;
                var th = f.Thermodynamics!;
                double u = 256.0 * t.PotentialPerAtomEv, k = 256.0 * t.KineticPerAtomEv;
                Assert.Equal(Bits([u, k, k + u, t.TemperatureK, t.PressureEvPerA3!.Value]), Bits([th.PotentialEv, th.KineticEv, th.TotalEv, th.TemperatureK, th.PressureEvPerA3!.Value]));
            }
        }
        Assert.Equal([42L, 87], read.Frames.Where(f => f.Thermodynamics is not null).Select(f => f.Configuration.Step));
        Assert.Equal(13, Regex.Matches(Encoding.ASCII.GetString(bytes), $" rp_export={ExportA:D} ").Count);
    }

    /// <summary>I46 の反例 (I48-D D257 の反例 1・I48-P P231): 毎歩・上限 64 で、低温の統計 (b = 7) の歩 72 で内側の観測者が間引きを確定した後に外側が投げる。
    /// 同期実行の捕捉は上限 71 で、低温の統計は世代 0 の 64 枚 (歩 8〜71) を書き、歩 72 の熱力学は無い (区間内の 5 の倍数の 12 枚だけ)。背景実行の捕捉も同じ上限と同じ配置</summary>
    [Fact]
    public void ExportAfterTheOuterObserverFailsUsesTheObservedWindow()
    {
        var plan = new StandardHeatingPlan(cellsPerEdge: 4, equilibrationSteps: 7, statisticsSteps: 200, extensionSteps: 11);
        var observation = new ObservationPlan(4, configurationStride: 1, configurationBudgetBytes: Budget(64));
        var x = new HeatingExperiment(plan, wrapObserver: o => new ThrowingObserver(o, 72, afterInner: true), observation: observation);
        Assert.Equal(AdvanceStopReason.SegmentBoundary, x.Advance(long.MaxValue).Reason);
        Assert.Throws<InjectedException>(() => x.Advance(long.MaxValue));
        Assert.Equal(1, x.Observer.Segments[1].Configurations!.Generation); // 内側は間引いた
        var sync = TrajectoryExportSource.Capture(x);
        Assert.Equal((72L, 71L, 71L, RunFaultKind.Observer), (sync.CompletedStep!.Value, sync.LastObservedStep!.Value, sync.ThroughStep!.Value, sync.RunFault!.Value));
        Assert.True(sync.Thermodynamic.Count > 0 && sync.Thermodynamic[sync.Thermodynamic.Count - 1].Sample.Step <= 71);
        var read = Read(Write(TrajectoryExportLayout.Create(sync, exportId: ExportA)).Bytes);
        var low = read.Frames.Where(f => f.Segment == RunSegment.LowStatistics).ToArray();
        Assert.Equal(Enumerable.Range(8, 64).Select(s => (long)s), low.Select(f => f.Configuration.Step));
        Assert.All(low, f => Assert.Equal(1L, f.Stride));
        Assert.Equal(Enumerable.Range(1, 12).Select(k => 7L + 5 * k), low.Where(f => f.Thermodynamics is not null).Select(f => f.Configuration.Step));

        using var s = new MdSession(plan, double.PositiveInfinity, double.PositiveInfinity, wrapObserver: o => new ThrowingObserver(o, 72, afterInner: true), observation: observation);
        s.Start();
        WaitFor(s, z => z.State == SessionState.Faulted);
        var background = TrajectoryExportSource.Capture(s);
        Assert.Equal((71L, 71L, SessionFailureKind.Observer), (background.LastObservedStep!.Value, background.ThroughStep!.Value, background.SessionFailure!.Value));
        Assert.Equal(s.RunId, background.RunId);
        var other = Read(Write(TrajectoryExportLayout.Create(background, exportId: ExportA)).Bytes);
        Assert.Equal(read.Frames.Count, other.Frames.Count);
        for (var i = 0; i < read.Frames.Count; i++)
        {
            SameBits(read.Frames[i].Configuration, other.Frames[i].Configuration);
            Assert.Equal(read.Frames[i].Thermodynamics, other.Frames[i].Thermodynamics);
        }
    }

    /// <summary>I48-D D257 の反例 2: 背景実行で、低温の平衡化の最後の歩 10 の構造の標本の転記が失敗する。結果は歩 10 まで発行済み (観測は 10) だが、時系列と配置の窓は歩 9 のまま。
    /// 捕捉の上限は TimelineThroughStep = 9 で、書くのは歩 0〜9 (歩 10 の配置も熱力学も書かない)。発行済みの結果は上限より先 (歩 10) を持つ</summary>
    [Fact]
    public void ExportAfterATimelineTransferFailureStopsAtTheTransferredStep()
    {
        var plan = new StandardHeatingPlan(cellsPerEdge: 4, equilibrationSteps: 10, statisticsSteps: 30, extensionSteps: 11);
        var observation = new ObservationPlan(4, configurationStride: 1, configurationBudgetBytes: Budget(64));
        using var s = new MdSession(plan, double.PositiveInfinity, double.PositiveInfinity, beforeStructuralTransfer: t =>
        {
            if (t.Step == 10) throw new InjectedException("Transfer failed.");
        }, observation: observation);
        s.Start();
        var f = WaitFor(s, z => z.State == SessionState.Faulted);
        Assert.Equal((SessionFailureKind.ResultBuild, 10L, 9L), (f.Failure!.Kind, f.LastObservedStep!.Value, f.TimelineThroughStep!.Value));
        var source = TrajectoryExportSource.Capture(s);
        Assert.Equal((10L, 9L), (source.LastObservedStep!.Value, source.ThroughStep!.Value));
        Assert.Equal([(RunSegment.LowEquilibration, 10L)], source.CompletedResults.Select(r => (r.Segment, r.ThroughStep)));
        var read = Read(Write(TrajectoryExportLayout.Create(source, exportId: ExportA)).Bytes);
        Assert.Equal(Enumerable.Range(0, 10).Select(z => (long)z), read.Frames.Select(z => z.Configuration.Step));
        Assert.Equal([5L], read.Frames.Where(z => z.Thermodynamics is not null).Select(z => z.Configuration.Step));
    }

    /// <summary>I48-D D272 (ExportFreezesSnapshotAcrossThinning): 歩 71 で捕捉した入力は、その後の歩 72 の間引きで変わらない (低温の統計は世代 0 の 64 枚)。歩 81 で捕捉し直すと世代 1 (間隔 2)</summary>
    [Fact]
    public void CapturedWindowsSurviveLaterThinning()
    {
        var plan = new StandardHeatingPlan(cellsPerEdge: 4, equilibrationSteps: 7, statisticsSteps: 200, extensionSteps: 11);
        var observation = new ObservationPlan(4, configurationStride: 1, configurationBudgetBytes: Budget(64));
        var x = new HeatingExperiment(plan, observation: observation);
        x.Advance(long.MaxValue);
        x.Advance(64);
        Assert.Equal(71L, x.Run.Step);
        var early = TrajectoryExportSource.Capture(x);
        var earlyBytes = Write(TrajectoryExportLayout.Create(early, exportId: ExportA)).Bytes;
        x.Advance(10);
        Assert.Equal(1, x.Observer.Segments[1].Configurations!.Generation);
        var again = Write(TrajectoryExportLayout.Create(early, exportId: ExportA)).Bytes;
        Assert.Equal(earlyBytes, again);
        var low = Read(again).Frames.Where(f => f.Segment == RunSegment.LowStatistics).ToArray();
        Assert.Equal(Enumerable.Range(8, 64).Select(s => (long)s), low.Select(f => f.Configuration.Step));
        var late = Read(Write(TrajectoryExportLayout.Create(TrajectoryExportSource.Capture(x), exportId: ExportA)).Bytes).Frames.Where(f => f.Segment == RunSegment.LowStatistics).ToArray();
        Assert.Equal(Enumerable.Range(1, 37).Select(k => 7L + 2 * k), late.Select(f => f.Configuration.Step));
        Assert.All(late, f => Assert.Equal(2L, f.Stride));
    }

    /// <summary>I48-D D258: 同じ条件で延長を歩 10 と歩 20 で受理した 2 つの実行は、終わりの進行が同じでも記録の受理の歩が違う (旧と新の終わり 27 → 38)。
    /// 加熱は要求の歩 38 を記録する。受理しない操作 (平衡化の延長・加熱待ちでない加熱) は例外で、記録しない。捕捉は同期実行の記録の写しを持つ。
    /// 背景実行の捕捉は、受理した要求の記録 (一時停止などは除く) を同じ形にする</summary>
    [Fact]
    public void AcceptedCommandsAreRecordedWithTheirSteps()
    {
        var plan = new StandardHeatingPlan(cellsPerEdge: 4, equilibrationSteps: 7, statisticsSteps: 20, extensionSteps: 11);
        List<ExperimentCommandRecord> RecordsFor(long extendAt)
        {
            var x = new HeatingExperiment(plan);
            Assert.Throws<InvalidOperationException>(x.Extend);
            Assert.Throws<InvalidOperationException>(x.Heat);
            Assert.Empty(x.Commands);
            x.Advance(long.MaxValue);
            x.Advance(extendAt - 7);
            Assert.Equal(extendAt, x.Run.Step);
            x.Extend();
            AdvanceTo(x, AdvanceStopReason.AwaitingHeating);
            Assert.Equal(38L, x.Run.Step);
            x.Heat();
            x.Advance(1);
            var captured = TrajectoryExportSource.Capture(x).Commands;
            Assert.Equal(x.Commands, captured);
            return [.. captured];
        }
        Assert.Equal([new ExperimentCommandRecord(ExperimentCommandKind.Extend, 10, RunSegment.LowStatistics, 7, 27, 38), new ExperimentCommandRecord(ExperimentCommandKind.Heat, 38)], RecordsFor(10));
        Assert.Equal([new ExperimentCommandRecord(ExperimentCommandKind.Extend, 20, RunSegment.LowStatistics, 7, 27, 38), new ExperimentCommandRecord(ExperimentCommandKind.Heat, 38)], RecordsFor(20));

        using var s = new MdSession(plan, double.PositiveInfinity, double.PositiveInfinity);
        s.Start();
        WaitFor(s, z => z.State == SessionState.Waiting);
        s.RequestPause();
        s.RequestResume();
        s.RequestExtend(RunSegment.LowStatistics, 7);
        WaitFor(s, z => z.State == SessionState.Waiting && z.Progress!.Value.Step == 38);
        s.RequestHeat();
        WaitFor(s, z => z.Progress!.Value.HeatAppliedAtStep is not null);
        var commands = TrajectoryExportSource.Capture(s).Commands;
        Assert.Equal([new ExperimentCommandRecord(ExperimentCommandKind.Extend, 27, RunSegment.LowStatistics, 7, 27, 38), new ExperimentCommandRecord(ExperimentCommandKind.Heat, 38)], commands);
    }

    /// <summary>合成の入力 (nc = 1 の 4 原子、低温の統計 b = 0・間隔 1 の 2 枚と歩 0)。歩 1 は H = 8I で、分率が帯の端 (−2⁻⁵⁰・1・1 + 2⁻⁵⁰)・負のゼロ・最小の非正規数・
    /// 像 ±2²⁹・int の両端。歩 2 は三斜のセル (I48-P の例: a = (4, 0, 0)、b = (1.6, 5, 0)、c = (−0.8, 1.3, 6)、原子 1 は (3.92, 0.76, 1.2) で像 (1, −1, 0)) で、熱力学の標本がある</summary>
    static TrajectoryExportSource Synthetic(LennardJonesScale? scale = null)
    {
        var plan = new StandardHeatingPlan(scale, cellsPerEdge: 1);
        var observation = new ObservationPlan(1, configurationStride: 1, configurationBudgetBytes: 1 << 20);
        var dt = plan.TimeStepFs;
        var initial = new ConfigurationFrame(0, Matrix3d.Diagonal(8, 8, 8), [0, 0, 4, 4], [0, 4, 0, 4], [0, 4, 4, 0], [0, 0, 0, 0], [0, 0, 0, 0], [0, 0, 0, 0]);
        var e = Math.Pow(2, -47);
        var first = new ConfigurationFrame(1, Matrix3d.Diagonal(8, 8, 8), [-e, 8, 8 + e, -0.0], [0.5, double.Epsilon, 7.999999999999999, 1], [1, 2, 3, 4],
            [1 << 29, int.MinValue, 0, -1], [-(1 << 29), int.MaxValue, 0, 1], [0, 0, 0, 0]);
        var triclinic = Matrix3d.FromColumns(new(4, 0, 0), new(1.6, 5, 0), new(-0.8, 1.3, 6));
        var second = new ConfigurationFrame(2, triclinic, [3.92, 1, 2, 3], [0.76, 1, 2, 3], [1.2, 1, 2, 3], [1, 0, 0, 0], [-1, 0, 0, 0], [0, 0, 0, 0]);
        var log = new ConfigurationLog(RunSegment.LowStatistics, 0, 1, 64, 4, dt);
        log.Commit(log.Prepare(1, first));
        log.Commit(log.Prepare(2, second));
        var thermodynamic = new SampleLog<TimelineThermodynamic>();
        thermodynamic.Add(new TimelineThermodynamic(RunSegment.LowStatistics, 0, 0, new ThermodynamicSample(2, 12.5, 0.01, -0.07, 1e-4, 120, 4.9, 0)));
        return new TrajectoryExportSource(RunA, plan, observation, null, null, HeatingPhase.LowStatistics, null, null, 2, 2, 2, null, null, initial, [log.View],
            thermodynamic.View, default, [], []);
    }

    /// <summary>I48-P P226・I48-D D262 (ReaderPreservesBoundaryBand)・I48-D D271: 帯の端の分率・負のゼロ・最小の非正規数・像 ±2²⁹ と int の両端・三斜のセルがビットで戻る。
    /// Lattice は H の列の順 ("4 0 0 1.6 5 0 -0.8 1.3 6")。読んだ値から作る連続位置 r + H·I は独立の期待値 (6.32, −4.24, 1.2) Å (転置と像の符号の誤りを見分ける)。
    /// 帯の外の分率 (8.8 Å = 1.1) と、帯のすぐ外 (−10⁻⁶ Å) は拒む</summary>
    [Fact]
    public void WrapBandLargeImagesAndTriclinicCellsRoundTrip()
    {
        var source = Synthetic();
        var (bytes, _) = Write(TrajectoryExportLayout.Create(source, exportId: ExportA));
        var text = Encoding.ASCII.GetString(bytes);
        Assert.Contains("Lattice=\"4 0 0 1.6 5 0 -0.8 1.3 6\"", text);
        Assert.Contains("Ar -0 1 4 4 -1 1 0\n", text);
        var read = Read(bytes);
        SameBits(source.InitialConfiguration!, read.Frames[0].Configuration);
        SameBits(source.Configurations[0][0], read.Frames[1].Configuration);
        SameBits(source.Configurations[0][1], read.Frames[2].Configuration);
        var f = read.Frames[2].Configuration;
        var r = f.PositionsA;
        var image = f.Images;
        var continuous = new Vec3d(r[0], r[1], r[2]) + f.H * new Vec3d(image[0], image[1], image[2]);
        Assert.Equal(6.32, continuous.X, 12);
        Assert.Equal(-4.24, continuous.Y, 12);
        Assert.Equal(1.2, continuous.Z, 12);
        Assert.Contains("Ar 1 1 1 2 0 0 0\n", text);
        Assert.Throws<ExtxyzFormatException>(() => Read(Encoding.ASCII.GetBytes(text.Replace("Ar 1 1 1 2 0 0 0\n", "Ar 8.8 1 1 2 0 0 0\n"))));
        Assert.Throws<ExtxyzFormatException>(() => Read(Encoding.ASCII.GetBytes(text.Replace("Ar -0 1 4 4 -1 1 0\n", "Ar -1E-06 1 4 4 -1 1 0\n"))));
    }

    /// <summary>I48-D D271・I48-P P234 (InvariantFormatting): 書き出しのバイト列は、識別を固定すればカルチャ (de-DE・fr-FR・ar-SA・既定) に依らず同じ。de-DE でも読める</summary>
    [Fact]
    public void BytesDoNotDependOnTheCulture()
    {
        var layout = TrajectoryExportLayout.Create(Synthetic(), exportId: ExportA);
        var (expected, _) = Write(layout);
        var saved = (CultureInfo.CurrentCulture, CultureInfo.CurrentUICulture);
        try
        {
            foreach (var name in (string[])["de-DE", "fr-FR", "ar-SA", "sv-SE"])
            {
                CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(name);
                Assert.Equal(expected, Write(layout).Bytes);
                Assert.Equal(3, Read(expected).Frames.Count);
            }
        }
        finally
        {
            (CultureInfo.CurrentCulture, CultureInfo.CurrentUICulture) = saved;
        }
    }

    /// <summary>I48-P P230・I48-D D266 (CustomScalePreservesMass)・I48-P P232 (AtomIdsSurviveRowPermutation): Ar 以外の尺度では元素記号を渡さなければ拒み、渡せば質量の列を書く。
    /// 原子の行を逆の順に並べても、ID ごとの位置・像・元素・質量が戻る。正規でない記号は拒む。Ar の尺度は Ar で質量の列なし、Ar でも質量が違えば列を書く</summary>
    [Fact]
    public void SpeciesMassesAndRowOrder()
    {
        var neon = new LennardJonesScale(2.75, 0.0031, 20.1797);
        Assert.Throws<ArgumentException>(() => TrajectoryExportLayout.Create(Synthetic(neon)));
        foreach (var bad in (string[])["Xx", "ar", "AR", "Ar Ne", "A\"r", "", "X", "Uue", "Ä"])
            Assert.Throws<ArgumentException>(() => TrajectoryExportLayout.Create(Synthetic(neon), species: bad));
        var layout = TrajectoryExportLayout.Create(Synthetic(neon), species: "Ne", exportId: ExportA);
        Assert.Equal(("Ne", true, 20.1797), (layout.Species, layout.WritesMasses, layout.MassU));
        var (bytes, _) = Write(layout);
        var text = Encoding.ASCII.GetString(bytes);
        Assert.Contains("Properties=species:S:1:pos:R:3:id:I:1:map_shift:I:3:masses:R:1 ", text);
        var read = Read(bytes);
        Assert.Equal(["Ne", "Ne", "Ne", "Ne"], read.Species);
        Assert.Equal([20.1797, 20.1797, 20.1797, 20.1797], read.Masses!);
        // 各フレームの原子の行を逆に
        var frames = SplitFrames(text);
        foreach (var lines in frames) Array.Reverse(lines, 2, lines.Length - 2);
        var permuted = Read(Encoding.ASCII.GetBytes(Join(frames)));
        for (var i = 0; i < 3; i++) SameBits(read.Frames[i].Configuration, permuted.Frames[i].Configuration);
        Assert.Equal(read.Masses, permuted.Masses);

        Assert.False(TrajectoryExportLayout.Create(Synthetic()).WritesMasses);
        Assert.False(TrajectoryExportLayout.Create(Synthetic(), species: "Ar").WritesMasses);
        Assert.True(TrajectoryExportLayout.Create(Synthetic(new LennardJonesScale(3.405, LennardJonesScale.Argon.EpsilonEv, 40)), species: "Ar").WritesMasses);
        Assert.Equal(118, ElementSymbols.All.Count);
        Assert.Equal(118, ElementSymbols.All.Distinct().Count());
    }

    /// <summary>I48-D D269: 保持しない条件 (間隔 0) は NotKept、選んだ区間と歩 0 に 1 枚も無ければ NothingSelected で、書き手は何も書かずに拒む。歩 0 だけは有効な 1 枚。
    /// 選ぶ順に依らず区間の順に書き、歩 0 を省けば最初に書いたフレームが rp_frame 0</summary>
    [Fact]
    public void EmptyAndSelectedExports()
    {
        var (plan, observation) = D265();
        var x = new HeatingExperiment(plan, observation: observation);
        RunToCompletion(x);
        var source = TrajectoryExportSource.Capture(x);
        var none = TrajectoryExportLayout.Create(source, segments: [], includeInitial: false);
        Assert.Equal((0L, TrajectoryEmptyReason.NothingSelected), (none.FrameCount, none.EmptyReason));
        using (var stream = new MemoryStream())
        {
            Assert.Throws<InvalidOperationException>(() => ExtxyzWriter.Write(stream, none));
            Assert.Equal(0, stream.Length);
        }
        var initialOnly = Read(Write(TrajectoryExportLayout.Create(source, segments: [])).Bytes);
        Assert.Equal([0L], initialOnly.Frames.Select(f => f.Configuration.Step));
        var chosen = Read(Write(TrajectoryExportLayout.Create(source, segments: [RunSegment.HighStatistics, RunSegment.LowStatistics, RunSegment.LowStatistics], includeInitial: false)).Bytes);
        Assert.Equal([14L, 21, 28, 35, 42, 59, 66, 73, 80, 87], chosen.Frames.Select(f => f.Configuration.Step));
        Assert.Equal("0", chosen.Frames[0].Keys["rp_frame"]);
        Assert.All(chosen.Frames, f => Assert.Equal("10", f.Keys["rp_frame_count"]));

        var notKept = new HeatingExperiment(plan, observation: new ObservationPlan(4, configurationStride: 0));
        notKept.Advance(10);
        var empty = TrajectoryExportLayout.Create(TrajectoryExportSource.Capture(notKept));
        Assert.Equal((0L, TrajectoryEmptyReason.NotKept), (empty.FrameCount, empty.EmptyReason));
        Assert.Throws<InvalidOperationException>(() => Write(empty));
    }

    /// <summary>入力の整合: 上限より先の窓・計画と違う原子数・区間の順の誤り・歩 0 でない初期配置・観測の条件の nc の違いは ArgumentException</summary>
    [Fact]
    public void SourceRejectsInconsistentParts()
    {
        var s = Synthetic();
        TrajectoryExportSource Make(long? through = 2, ConfigurationFrame? initial = null, IReadOnlyList<ConfigurationView>? views = null, ObservationPlan? observation = null)
            => new(RunA, s.Plan, observation ?? s.Observation, null, null, null, null, null, 2, 2, through, null, null, initial ?? s.InitialConfiguration, views ?? s.Configurations,
                s.Thermodynamic, s.Structural, [], []);
        Assert.NotNull(Make());
        Assert.Throws<ArgumentException>(() => Make(through: 1));
        Assert.Throws<ArgumentException>(() => Make(through: null));
        Assert.Throws<ArgumentException>(() => Make(views: [s.Configurations[0], s.Configurations[0]]));
        Assert.Throws<ArgumentException>(() => Make(initial: s.Configurations[0][0]));
        Assert.Throws<ArgumentException>(() => Make(observation: new ObservationPlan(2, configurationStride: 1, configurationBudgetBytes: 1 << 24)));
        var other = new ConfigurationLog(RunSegment.HighStatistics, 0, 1, 64, 8, s.Plan.TimeStepFs);
        Assert.Throws<ArgumentException>(() => Make(views: [other.View]));
    }

    /// <summary>フレームごとの行 (原子数・注釈・原子の行) に分ける</summary>
    static List<string[]> SplitFrames(string text)
    {
        var lines = text.Split('\n');
        Assert.Equal("", lines[^1]);
        var frames = new List<string[]>();
        for (var i = 0; i < lines.Length - 1;)
        {
            var n = int.Parse(lines[i], CultureInfo.InvariantCulture);
            frames.Add(lines[i..(i + n + 2)]);
            i += n + 2;
        }
        return frames;
    }

    static string Join(IEnumerable<string[]> frames) => string.Concat(frames.Select(f => string.Join("\n", f) + "\n"));

    /// <summary>注釈の行の key=値 (引用符なし) を置き換える (無ければ失敗)</summary>
    static string Set(string comment, string key, string value)
    {
        var pattern = $" {key}=[^ ]*";
        Assert.Matches(pattern, comment);
        return Regex.Replace(comment, pattern, $" {key}={value}");
    }

    static string Remove(string comment, string key) => Regex.Replace(comment, $" {key}=[^ ]*", "");

    /// <summary>合成の入力の正しいファイル (3 フレーム: 歩 0・1・2) を壊す方法</summary>
    public static TheoryData<string> Corruptions() =>
    [
        "atom count differs", "lattice of eight numbers", "singular lattice", "duplicate id", "id out of range", "species changes", "species not an element", "non-finite position",
        "position outside the band", "image beyond int", "step does not increase", "frame number gap", "truncated at a frame boundary", "truncated inside a line",
        "extra frame", "duplicate key", "unknown rp key", "carriage return", "non-ASCII byte", "tab", "time mismatch", "total is not K plus U", "negative temperature",
        "partial thermodynamics", "pressure without energies", "run id differs", "export id differs", "unknown version", "missing column", "duplicate column",
        "unknown column type", "properties differ between frames", "frame skipped in a segment", "segment order reversed", "stride changes in a segment",
        "target changes in a segment", "initial with thermodynamics", "initial not first", "trajectory frame named initial", "dt differs", "frame count differs",
        "too few values", "too many values", "unquoted lattice", "key without value", "line too long", "empty file", "pbc not periodic", "wrapped false",
    ];

    /// <summary>I48-D D262・I48-P P232: 壊れた入力はどれも ExtxyzFormatException (読めたところまでを返さない)</summary>
    [Theory]
    [MemberData(nameof(Corruptions))]
    public void BrokenFilesAreRejected(string corruption)
    {
        var text = Encoding.ASCII.GetString(Write(TrajectoryExportLayout.Create(Synthetic(), exportId: ExportA)).Bytes);
        Assert.Equal(3, Read(Encoding.ASCII.GetBytes(text)).Frames.Count);
        var f = SplitFrames(text);
        string[] Atom(int frame, int atom) => f[frame][2 + atom].Split(' ');
        void SetAtom(int frame, int atom, int token, string value)
        {
            var t = Atom(frame, atom);
            t[token] = value;
            f[frame][2 + atom] = string.Join(' ', t);
        }
        void Comment(int frame, Func<string, string> change) => f[frame][1] = change(f[frame][1]);
        byte[]? raw = null;
        switch (corruption)
        {
            case "atom count differs": f[2] = [.. f[2][..^1]]; f[2][0] = "3"; break;
            case "lattice of eight numbers": Comment(1, c => c.Replace("Lattice=\"8 0 0 0 8 0 0 0 8\"", "Lattice=\"8 0 0 0 8 0 0 0\"")); break;
            case "singular lattice": Comment(1, c => c.Replace("Lattice=\"8 0 0 0 8 0 0 0 8\"", "Lattice=\"8 0 0 0 8 0 0 0 0\"")); break;
            case "duplicate id": SetAtom(1, 1, 4, "1"); break;
            case "id out of range": SetAtom(1, 1, 4, "5"); break;
            case "species changes": SetAtom(2, 0, 0, "Ne"); break;
            case "species not an element": SetAtom(0, 0, 0, "Q"); break;
            case "non-finite position": SetAtom(1, 3, 2, "NaN"); break;
            case "position outside the band": SetAtom(1, 0, 1, "-1E-06"); break;
            case "image beyond int": SetAtom(1, 0, 5, "2147483648"); break;
            case "step does not increase":
                var time1 = Regex.Match(f[1][1], " Time=([^ ]*)").Groups[1].Value;
                Comment(2, c => Set(Set(c, "Step", "1"), "Time", time1));
                break;
            case "frame number gap": Comment(2, c => Set(c, "rp_frame", "3")); break;
            case "truncated at a frame boundary": f.RemoveAt(2); break;
            case "truncated inside a line": raw = Encoding.ASCII.GetBytes(text[..^1]); break;
            case "extra frame": f.Add([.. f[2]]); break;
            case "duplicate key": Comment(1, c => c + " Step=1"); break;
            case "unknown rp key": Comment(1, c => c + " rp_unknown=1"); break;
            case "carriage return": raw = Encoding.ASCII.GetBytes(text.Replace("\n", "\r\n")); break;
            case "non-ASCII byte": raw = Encoding.UTF8.GetBytes(Join(f).Replace("rp_kind=md", "rp_kind=md rp_note=é")); break;
            case "tab": SetAtom(1, 2, 0, "Ar\t"); break;
            case "time mismatch": Comment(1, c => Set(c, "Time", "1")); break;
            case "total is not K plus U": Comment(2, c => Set(c, "rp_total_eV", "0")); break;
            case "negative temperature": Comment(2, c => Set(c, "rp_temp_K", "-1")); break;
            case "partial thermodynamics": Comment(2, c => Remove(c, "rp_temp_K")); break;
            case "pressure without energies": Comment(1, c => c + " rp_pressure_eVA3=0.001"); break;
            case "run id differs": Comment(2, c => Set(c, "rp_run", Guid.Empty.ToString("D"))); break;
            case "export id differs": Comment(2, c => Set(c, "rp_export", RunA.ToString("D"))); break;
            case "unknown version": foreach (var i in (int[])[0, 1, 2]) Comment(i, c => Set(c, "rp_version", "2")); break;
            case "missing column":
                foreach (var g in f)
                {
                    g[1] = g[1].Replace(":map_shift:I:3", "");
                    for (var a = 2; a < g.Length; a++) g[a] = string.Join(' ', g[a].Split(' ')[..5]);
                }
                break;
            case "duplicate column":
                foreach (var g in f)
                {
                    g[1] = g[1].Replace(":map_shift:I:3", ":map_shift:I:3:id:I:1");
                    for (var a = 2; a < g.Length; a++) g[a] += " 1";
                }
                break;
            case "unknown column type":
                foreach (var g in f)
                {
                    g[1] = g[1].Replace(":map_shift:I:3", ":map_shift:I:3:note:X:1");
                    for (var a = 2; a < g.Length; a++) g[a] += " 1";
                }
                break;
            case "properties differ between frames":
                f[2][1] = f[2][1].Replace(":map_shift:I:3", ":map_shift:I:3:note:R:1");
                for (var a = 2; a < f[2].Length; a++) f[2][a] += " 1";
                break;
            case "frame skipped in a segment":
                f.RemoveAt(1);
                Comment(1, c => Set(c, "rp_frame", "1"));
                foreach (var i in (int[])[0, 1]) Comment(i, c => Set(c, "rp_frame_count", "2"));
                break;
            case "segment order reversed": Comment(2, c => Set(c, "rp_segment", "low_equilibration")); break;
            case "stride changes in a segment": Comment(2, c => Set(c, "rp_stride", "2")); break;
            case "target changes in a segment": Comment(2, c => Set(c, "rp_target_K", "1000")); break;
            case "initial with thermodynamics": Comment(0, c => c + " energy=0 rp_kinetic_eV=0 rp_total_eV=0 rp_temp_K=0"); break;
            case "initial not first": (f[0], f[1]) = (f[1], f[0]); break;
            case "trajectory frame named initial": Comment(1, c => Set(c, "rp_segment", "initial")); break;
            case "dt differs": Comment(1, c => Set(c, "rp_dt_fs", "1")); break;
            case "frame count differs": Comment(2, c => Set(c, "rp_frame_count", "4")); break;
            case "too few values": f[1][3] = string.Join(' ', Atom(1, 1)[..7]); break;
            case "too many values": f[1][3] += " 0"; break;
            case "unquoted lattice": Comment(1, c => c.Replace("Lattice=\"8 0 0 0 8 0 0 0 8\"", "Lattice=8")); break;
            case "key without value": Comment(1, c => c + " flag"); break;
            case "line too long": f[1][3] += new string(' ', 2000); break;
            case "empty file": raw = []; break;
            case "pbc not periodic": Comment(1, c => c.Replace("pbc=\"T T T\"", "pbc=\"T T F\"")); break;
            case "wrapped false": Comment(1, c => Set(c, "rp_wrapped", "F")); break;
            default: throw new ArgumentOutOfRangeException(nameof(corruption), corruption, "Unknown corruption.");
        }
        raw ??= Encoding.ASCII.GetBytes(Join(f));
        Assert.Throws<ExtxyzFormatException>(() => Read(raw));
    }

    /// <summary>未知の列 (型 S・R・I・L) は幅を数えて読み飛ばし、未知の rp_ でないキーは注釈の辞書に残す</summary>
    [Fact]
    public void UnknownColumnsAndKeysAreTolerated()
    {
        var text = Encoding.ASCII.GetString(Write(TrajectoryExportLayout.Create(Synthetic(), exportId: ExportA)).Bytes);
        var f = SplitFrames(text);
        foreach (var g in f)
        {
            g[1] = g[1].Replace(":map_shift:I:3", ":map_shift:I:3:note:S:1:flags:L:2:extra:R:3") + " comment=\"a b\"";
            for (var a = 2; a < g.Length; a++) g[a] += " x T F 1 2 3";
        }
        var read = Read(Encoding.ASCII.GetBytes(Join(f)));
        var plain = Read(Encoding.ASCII.GetBytes(text));
        for (var i = 0; i < 3; i++) SameBits(plain.Frames[i].Configuration, read.Frames[i].Configuration);
        Assert.Equal("a b", read.Frames[1].Keys["comment"]);
    }

    /// <summary>I48-D D261 (ReaderRejectsOversizedDeclarations): 巨大な原子数・フレーム数・保持の総量・長い行は、大きな確保の前に拒む (この試験のスレッドの確保が 4 MB 未満)</summary>
    [Fact]
    public void OversizedDeclarationsAreRejectedBeforeAllocation()
    {
        var text = Encoding.ASCII.GetString(Write(TrajectoryExportLayout.Create(Synthetic(), exportId: ExportA)).Bytes);
        void Rejected(string input, ExtxyzReadLimits? limits = null)
        {
            var bytes = Encoding.ASCII.GetBytes(input);
            var before = GC.GetAllocatedBytesForCurrentThread();
            Assert.Throws<ExtxyzFormatException>(() => Read(bytes, limits));
            Assert.True(GC.GetAllocatedBytesForCurrentThread() - before < 4 << 20, "The reader allocated before rejecting.");
        }
        Rejected("67108864\n" + text[(text.IndexOf('\n') + 1)..]);
        Rejected(Regex.Replace(text, "rp_frame_count=3", "rp_frame_count=1000000000"));
        Rejected(text, new ExtxyzReadLimits(maxFrames: 2));
        Rejected(text, new ExtxyzReadLimits(maxRetainedBytes: 3 * (36 * 4 + 80) - 1));
        Assert.Equal(3, Read(Encoding.ASCII.GetBytes(text), new ExtxyzReadLimits(maxRetainedBytes: 3 * (36 * 4 + 80))).Frames.Count);
        Rejected(text, new ExtxyzReadLimits(maxAtoms: 3));
        Rejected("4\n" + new string('x', 4 << 20));
        Rejected("4\n" + new string('x', 4 << 20) + "\n");
        // 1 枚ずつ読む読み手は保持の総量を見ない
        var frames = new ExtxyzFrameReader(new MemoryStream(Encoding.ASCII.GetBytes(text)), new ExtxyzReadLimits(maxRetainedBytes: 1));
        var count = 0;
        while (frames.TryRead(out _)) count++;
        Assert.Equal(3, count);
    }

    /// <summary>書いたバイト数を数え、閾値を超えたら取り消すストリーム</summary>
    sealed class CancellingStream(CancellationTokenSource source, long after) : MemoryStream
    {
        public override void Write(byte[] buffer, int offset, int count)
        {
            base.Write(buffer, offset, count);
            if (Length > after) source.Cancel();
        }
    }

    /// <summary>I48-D D270・D272 (ExportCancellationDoesNotStopRun): 書き出しの途中の取り消しは OperationCanceledException で、実験はそのまま進められる (入力は不変)。
    /// 始める前に取り消してあれば何も書かない</summary>
    [Fact]
    public void CancellationStopsOnlyTheExport()
    {
        var plan = new StandardHeatingPlan(cellsPerEdge: 4, equilibrationSteps: 7, statisticsSteps: 200, extensionSteps: 11);
        var x = new HeatingExperiment(plan, observation: new ObservationPlan(4, configurationStride: 1, configurationBudgetBytes: Budget(64)));
        x.Advance(long.MaxValue);
        x.Advance(40);
        var layout = TrajectoryExportLayout.Create(TrajectoryExportSource.Capture(x));
        using (var cts = new CancellationTokenSource())
        {
            var stream = new CancellingStream(cts, 1 << 17);
            Assert.ThrowsAny<OperationCanceledException>(() => ExtxyzWriter.Write(stream, layout, cts.Token));
            Assert.True(stream.Length > 1 << 17);
        }
        using (var cts = new CancellationTokenSource())
        {
            cts.Cancel();
            using var stream = new MemoryStream();
            Assert.ThrowsAny<OperationCanceledException>(() => ExtxyzWriter.Write(stream, layout, cts.Token));
            Assert.Equal(0, stream.Length);
        }
        Assert.Equal(AdvanceStopReason.StepLimit, x.Advance(5).Reason);
        Assert.Equal(52L, x.Run.Step);
    }
}
