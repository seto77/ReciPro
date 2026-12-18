using System.Diagnostics;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using ReciPro.Atomistics.Dynamics;
using ReciPro.Atomistics.Execution;
using ReciPro.Atomistics.Export;
using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Runs;

namespace ReciPro.Atomistics.Tests.Export;

/// <summary>261217Cl 追加 (A2a-1、設計書 §8.12「A2」、codex2 I48-D D257〜D272・I48-P P225〜P234): 軌跡の extxyz の書き出しと自己形式の厳密な読み手。
/// 往復のビット一致 (H・位置・像・歩・時刻・熱力学)・同じ歩の熱力学だけ・区間の目標・観測者の外側の失敗の後と転記の失敗の後の上限・捕捉の後の間引き・受理した操作の記録・
/// 折り返しの帯と大きな像・三斜のセル・カルチャ・行の順・元素と質量・空の書き出し・壊れた入力・宣言の上限・取り消し</summary>
//public class TrajectoryExportTests // 261217Cl 変更前 (A2a-2)
public partial class TrajectoryExportTests // 261217Cl 変更 (A2a-2): 付属 JSON と 2 ファイルの公開の試験 (TrajectoryExportTests.Manifest.cs) と補助を共有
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
        Assert.Equal((13L, TrajectoryEmptyReason.None, "Ar", false), (layout.FrameCount, layout.EmptyReason, string.Join(",", layout.Species), layout.WritesMasses)); // 261218Cl 変更 (E4): 種は配列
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
        // 261217Cl 追加 (I49): 同期の捕捉の熱力学・構造の標本 (区間の b からのドリフトを含む) は、背景の時系列と同じ
        Assert.Equal(background.Thermodynamic.Count, sync.Thermodynamic.Count);
        for (long i = 0; i < sync.Thermodynamic.Count; i++) Assert.Equal(background.Thermodynamic[i], sync.Thermodynamic[i]);
        Assert.Contains(Enumerable.Range(0, (int)sync.Thermodynamic.Count), i => sync.Thermodynamic[i].SegmentDriftEv != 0);
        Assert.Equal(background.Structural.Count, sync.Structural.Count);
        for (long i = 0; i < sync.Structural.Count; i++) Assert.Equal(background.Structural[i], sync.Structural[i]);
    }

    /// <summary>261217Cl 追加 (I49): 同期実行の捕捉は、観測者の外側が投げた歩の標本 (内側は熱力学も構造も足した) を写さない。
    /// 歩 77 = 低温の統計 (b = 7) の 70 歩目で、熱力学 (5 の倍数) と構造 (10 の倍数) の両方の歩</summary>
    [Fact]
    public void SyncCaptureExcludesTheSamplesOfTheFailedStep()
    {
        var plan = new StandardHeatingPlan(cellsPerEdge: 4, equilibrationSteps: 7, statisticsSteps: 200, extensionSteps: 11);
        var x = new HeatingExperiment(plan, wrapObserver: o => new ThrowingObserver(o, 77, afterInner: true),
            observation: new ObservationPlan(4, configurationStride: 1, configurationBudgetBytes: Budget(64)));
        Assert.Equal(AdvanceStopReason.SegmentBoundary, x.Advance(long.MaxValue).Reason);
        Assert.Throws<InjectedException>(() => x.Advance(long.MaxValue));
        var low = x.Observer.Segments[1];
        Assert.Equal((77L, 77L), (low.Thermodynamic[^1].Step, low.Structural[^1].Step)); // 内側は足した
        var sync = TrajectoryExportSource.Capture(x);
        Assert.Equal(76L, sync.ThroughStep);
        Assert.Equal(72L, sync.Thermodynamic[sync.Thermodynamic.Count - 1].Sample.Step);
        Assert.Equal(67L, sync.Structural[sync.Structural.Count - 1].Sample.Step);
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
        // 261218Cl 追加 (I67-D D451): 保存の確認は上限 (歩 9) を「写した」歩とし、観測した歩 10 を別に添える
        var ps = plan.TimeStepFs / 1000;
        Assert.StartsWith(FormattableString.Invariant($"Captured through step 9 ({9 * ps:F2} ps); the last saved frame is at step 9 ({9 * ps:F2} ps). The simulation was observed through step 10.\r\n10 frames:\r\n  initial configuration: 1\r\n  low-T equilibration: 9 (every 1 steps)\r\n"),
            ReciPro.Atomistics.Presentation.SandboxSaveText.Summary(TrajectoryExportLayout.Create(source, exportId: ExportA)));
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
        //List<ExperimentCommandRecord> RecordsFor(long extendAt) // 261217Cl 変更前 (I49)
        List<ExperimentCommandRecord> RecordsFor(long extendAt, bool direct = false)
        {
            var x = new HeatingExperiment(plan);
            Assert.Throws<InvalidOperationException>(x.Extend);
            Assert.Throws<InvalidOperationException>(x.Heat);
            Assert.Empty(x.Commands);
            x.Advance(long.MaxValue);
            x.Advance(extendAt - 7);
            Assert.Equal(extendAt, x.Run.Step);
            if (direct) x.Run.Extend(); // 261217Cl 追加 (I49): 実行の核を直接呼んでも記録される
            else x.Extend();
            AdvanceTo(x, AdvanceStopReason.AwaitingHeating);
            Assert.Equal(38L, x.Run.Step);
            if (direct) x.Run.Heat();
            else x.Heat();
            x.Advance(1);
            var captured = TrajectoryExportSource.Capture(x).Commands;
            Assert.Equal(x.Commands, captured);
            return [.. captured];
        }
        Assert.Equal([new ExperimentCommandRecord(ExperimentCommandKind.Extend, 10, RunSegment.LowStatistics, 7, 27, 38), new ExperimentCommandRecord(ExperimentCommandKind.Heat, 38)], RecordsFor(10));
        Assert.Equal([new ExperimentCommandRecord(ExperimentCommandKind.Extend, 20, RunSegment.LowStatistics, 7, 27, 38), new ExperimentCommandRecord(ExperimentCommandKind.Heat, 38)], RecordsFor(20));
        Assert.Equal(RecordsFor(20), RecordsFor(20, direct: true)); // 261217Cl 追加 (I49)

        using var s = new MdSession(plan, double.PositiveInfinity, double.PositiveInfinity);
        s.Start();
        WaitFor(s, z => z.State == SessionState.Waiting);
        s.RequestPause();
        s.RequestResume();
        s.RequestExtend(RunSegment.HighStatistics, 99); // 261217Cl 追加 (I49): 却下 (区間が違う) は書き出しの記録に含めない
        s.RequestExtend(RunSegment.LowStatistics, 7);
        WaitFor(s, z => z.State == SessionState.Waiting && z.Progress!.Value.Step == 38);
        s.RequestHeat();
        WaitFor(s, z => z.Progress!.Value.HeatAppliedAtStep is not null);
        Assert.Contains(s.Snapshot.Commands, c => c.Kind == SessionCommandKind.Extend && !c.Accepted); // 261217Cl 追加 (I49)
        var commands = TrajectoryExportSource.Capture(s).Commands;
        Assert.Equal([new ExperimentCommandRecord(ExperimentCommandKind.Extend, 27, RunSegment.LowStatistics, 7, 27, 38), new ExperimentCommandRecord(ExperimentCommandKind.Heat, 38)], commands);
    }

    /// <summary>合成の入力 (nc = 1 の 4 原子、低温の統計 b = 0・間隔 1 の 2 枚と歩 0)。歩 1 は H = 8I で、分率が帯の端 (−2⁻⁵⁰・1・1 + 2⁻⁵⁰)・負のゼロ・最小の非正規数・
    /// 像 ±2²⁹・int の両端。歩 2 は三斜のセル (I48-P の例: a = (4, 0, 0)、b = (1.6, 5, 0)、c = (−0.8, 1.3, 6)、原子 1 は (3.92, 0.76, 1.2) で像 (1, −1, 0)) で、熱力学の標本がある</summary>
    static TrajectoryExportSource Synthetic(LennardJonesScale? scale = null)
    {
        var plan = new StandardHeatingPlan(scale, cellsPerEdge: 1);
        //var observation = new ObservationPlan(1, configurationStride: 1, configurationBudgetBytes: 1 << 20); // 261217Cl 変更前 (I52)
        // 261217Cl 変更 (I52-P P257): 熱力学の標本 (歩 2) が観測の間隔の倍数の歩になるように、熱力学の間隔は 2 (窓 b = 0〜2 で 1 件)。構造の標本は無いので構造の間隔は 3 (0 件)
        var observation = new ObservationPlan(1, thermodynamicStride: 2, structuralStride: 3, configurationStride: 1, configurationBudgetBytes: 1 << 20);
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
    /// 帯の外 (三斜のフレームの原子 2 の x を 8.8 Å にすると分率 x = 2.17。261217Cl 変更 I49-P: 説明の「1.1」は誤り) と、帯のすぐ外 (−10⁻⁶ Å) は拒む</summary>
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
        //foreach (var bad in (string[])["Xx", "ar", "AR", "Ar Ne", "A\"r", "", "X", "Uue", "Ä"]) // 261217Cl 変更前 (I49)
        foreach (var bad in (string[])["Xx", "ar", "AR", "Ar Ne", "A\"r", "", "X", "Uue", "Ä", "H\0", "Ar\0", " H", "H "])
            Assert.Throws<ArgumentException>(() => TrajectoryExportLayout.Create(Synthetic(neon), species: bad));
        var layout = TrajectoryExportLayout.Create(Synthetic(neon), species: "Ne", exportId: ExportA);
        //Assert.Equal(("Ne", true, 20.1797), (layout.Species, layout.WritesMasses, layout.MassU)); // 261218Cl 変更前 (E4)
        Assert.Equal(("Ne", true, 20.1797), (string.Join(",", layout.Species), layout.WritesMasses, layout.MassesU[0]));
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
        // 261217Cl 追加 (I49-D D281・I49-P P239): 質量が Ar と同じでも σ が違う尺度は列を書く (設計書どおり、省くのは Ar の尺度だけ)
        var argon = LennardJonesScale.Argon;
        Assert.True(TrajectoryExportLayout.Create(Synthetic(new LennardJonesScale(3.41, argon.EpsilonEv, argon.MassU)), species: "Ar").WritesMasses);
        // 261217Cl 追加 (I49): 読み手が使うバイト列の判定 (空・3 文字・NUL 付き・小文字は拒む)
        foreach (var bad in (byte[][])[[], "Arx"u8.ToArray(), "H\0"u8.ToArray(), "ar"u8.ToArray()])
            Assert.False(ElementSymbols.TryCanonical(bad.AsSpan(), out _));
        Assert.True(ElementSymbols.TryCanonical("Ne"u8, out var ne) && ReferenceEquals(ElementSymbols.All[9], ne));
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

    /// <summary>入力の整合: 上限より先の窓・計画と違う原子数・区間の順の誤り・歩 0 でない初期配置・観測の条件の nc の違いは ArgumentException。
    /// 261217Cl 追加 (I49-D D278): 区間の重複・前の窓の終わりより前に始まる区間・歩の順 (上限 ≤ 観測 ≤ 完成)・上限より先の標本・別の実行や観測より先の結果・
    /// 順でない操作や完成より先の操作・空の RunId も拒み、渡した一覧を後で変えても入力は変わらない</summary>
    [Fact]
    public void SourceRejectsInconsistentParts()
    {
        var s = Synthetic();
        //TrajectoryExportSource Make(long? through = 2, ConfigurationFrame? initial = null, IReadOnlyList<ConfigurationView>? views = null, ObservationPlan? observation = null) // 261217Cl 変更前 (I49)
        //    => new(RunA, s.Plan, observation ?? s.Observation, null, null, null, null, null, 2, 2, through, null, null, initial ?? s.InitialConfiguration, views ?? s.Configurations,
        //        s.Thermodynamic, s.Structural, [], []);
        TrajectoryExportSource Make(long? through = 2, ConfigurationFrame? initial = null, IReadOnlyList<ConfigurationView>? views = null, ObservationPlan? observation = null,
            long? completed = 2, long? observed = 2, SampleView<TimelineThermodynamic>? thermodynamic = null, SampleView<TimelineStructural>? structural = null,
            IReadOnlyList<ExperimentCommandRecord>? commands = null, IReadOnlyList<IntervalResult>? results = null, Guid? run = null)
            => new(run ?? RunA, s.Plan, observation ?? s.Observation, null, null, null, null, null, completed, observed, through, null, null, initial ?? s.InitialConfiguration,
                views ?? s.Configurations, thermodynamic ?? s.Thermodynamic, structural ?? s.Structural, commands ?? [], results ?? []);
        Assert.NotNull(Make());
        Assert.Throws<ArgumentException>(() => Make(through: 1));
        Assert.Throws<ArgumentException>(() => Make(through: null));
        Assert.Throws<ArgumentException>(() => Make(views: [s.Configurations[0], s.Configurations[0]]));
        Assert.Throws<ArgumentException>(() => Make(initial: s.Configurations[0][0]));
        Assert.Throws<ArgumentException>(() => Make(observation: new ObservationPlan(2, configurationStride: 1, configurationBudgetBytes: 1 << 24)));
        var other = new ConfigurationLog(RunSegment.HighStatistics, 0, 1, 64, 8, s.Plan.TimeStepFs);
        Assert.Throws<ArgumentException>(() => Make(views: [other.View]));
        // 261217Cl 追加 (I49): 上限の歩で開いた区間 (BaseStep = 上限) の窓と、時間刻みの違う窓は拒み、上限より前に開いた空の窓は受ける
        var dt = s.Plan.TimeStepFs;
        ConfigurationView Empty(RunSegment segment, long b, double step = 0) => new ConfigurationLog(segment, b, 1, 64, 4, step == 0 ? dt : step).View;
        var throughOne = new ConfigurationLog(RunSegment.LowStatistics, 0, 1, 64, 4, dt); // 歩 1 までの窓
        throughOne.Commit(throughOne.Prepare(1, s.Configurations[0][0]));
        Assert.Throws<ArgumentException>(() => Make(views: [throughOne.View, Empty(RunSegment.HighEquilibration, 2)]));
        Assert.Throws<ArgumentException>(() => Make(views: [throughOne.View, Empty(RunSegment.HighEquilibration, 1, 2 * dt)]));
        Assert.NotNull(Make(views: [throughOne.View, Empty(RunSegment.HighEquilibration, 1)]));
        // 261217Cl 追加 (I49-D D278): 区間の種類が戻る・同じ区間が 2 回・前の窓の終わり (2) より前に次の区間が始まる (1)
        Assert.Throws<ArgumentException>(() => Make(views: [Empty(RunSegment.LowStatistics, 0), Empty(RunSegment.LowEquilibration, 1)]));
        Assert.Throws<ArgumentException>(() => Make(views: [Empty(RunSegment.LowStatistics, 0), Empty(RunSegment.LowStatistics, 1)]));
        Assert.NotNull(Make(views: [Empty(RunSegment.LowStatistics, 0), Empty(RunSegment.HighEquilibration, 1)]));
        Assert.Throws<ArgumentException>(() => Make(views: [s.Configurations[0], Empty(RunSegment.HighEquilibration, 1)]));
        // 歩の順
        Assert.Throws<ArgumentException>(() => Make(observed: 1));
        Assert.Throws<ArgumentException>(() => Make(observed: null));
        Assert.Throws<ArgumentException>(() => Make(completed: 1));
        Assert.NotNull(Make(completed: 5));
        // 標本は上限まで (上限が無ければ 0 件)
        var noThermodynamic = new SampleLog<TimelineThermodynamic>().View;
        Assert.Throws<ArgumentException>(() => Make(through: null, views: []));
        Assert.NotNull(Make(through: null, views: [], thermodynamic: noThermodynamic));
        Assert.Throws<ArgumentException>(() => Make(through: 1, views: [throughOne.View]));
        Assert.NotNull(Make(through: 1, views: [throughOne.View], thermodynamic: noThermodynamic));
        var structural = new SampleLog<TimelineStructural>();
        structural.Add(new TimelineStructural(RunSegment.LowStatistics, 0, new StructuralSample(2, 0, 0, default, default, default)));
        Assert.NotNull(Make(structural: structural.View));
        Assert.Throws<ArgumentException>(() => Make(through: 1, views: [throughOne.View], thermodynamic: noThermodynamic, structural: structural.View));
        // 発行済みの結果は同じ実行で、観測した歩まで (上限より先は可)
        var x = new HeatingExperiment(D265().Plan, runId: RunA);
        x.Advance(long.MaxValue);
        var result = x.CompletedResults[0];
        Assert.NotNull(Make(results: [result with { ThroughStep = 2 }]));
        Assert.NotNull(Make(through: 1, views: [throughOne.View], thermodynamic: noThermodynamic, results: [result with { ThroughStep = 2 }]));
        Assert.Throws<ArgumentException>(() => Make(results: [result with { ThroughStep = 3 }]));
        Assert.Throws<ArgumentException>(() => Make(results: [result with { RunId = ExportA, ThroughStep = 2 }]));
        // 受理した操作は歩の順で、完成した歩まで
        var extend = new ExperimentCommandRecord(ExperimentCommandKind.Extend, 1, RunSegment.LowStatistics, 0, 2, 13);
        var heat = new ExperimentCommandRecord(ExperimentCommandKind.Heat, 2);
        Assert.NotNull(Make(commands: [extend, heat]));
        Assert.Throws<ArgumentException>(() => Make(commands: [heat, extend]));
        Assert.Throws<ArgumentException>(() => Make(commands: [heat with { AtStep = 3 }]));
        Assert.Throws<ArgumentException>(() => Make(run: Guid.Empty));
        // 一覧は写す
        var viewList = new List<ConfigurationView>(s.Configurations);
        var commandList = new List<ExperimentCommandRecord> { heat };
        var resultList = new List<IntervalResult> { result with { ThroughStep = 2 } };
        var copied = Make(views: viewList, commands: commandList, results: resultList);
        viewList.Clear();
        commandList.Clear();
        resultList.Clear();
        Assert.Equal((1, 1, 1), (copied.Configurations.Count, copied.Commands.Count, copied.CompletedResults.Count));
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

    /// <summary>合成の入力の正しいファイル (3 フレーム: 歩 0・1・2) を壊す方法と、拒む理由 (<see cref="ExtxyzFormatException.Reason"/> に含まれる語句)。
    /// 261217Cl 変更 (I49): 理由も確かめ、壊し方を足した (狙った検査を外しても別の検査が拾い、変異 35 通りが生き残っていた)</summary>
    public static TheoryData<string, string> Corruptions() => new()
    {
        { "atom count differs", "the first frame has 4" },
        { "lattice of eight numbers", "Lattice has 8 numbers" },
        { "lattice of ten numbers", "Lattice has 10 numbers" },
        { "singular lattice", "Lattice is not a valid cell" },
        { "duplicate id", "id 1 appears twice" },
        { "id out of range", "id 5 is outside 1 to 4" },
        { "id zero", "id 0 is outside 1 to 4" },
        { "species changes", "changes its species" },
        { "species not an element", "not an element symbol" },
        { "species of three letters", "not an element symbol" },
        { "non-finite position", "A real value is not a finite number" },
        { "position outside the band", "outside the wrapped range" },
        { "z outside the band", "outside the wrapped range" },
        { "image beyond int", "A value of map_shift is not an int" },
        { "step does not increase", "does not follow step 1" },
        { "frame number gap", "rp_frame is 3" },
        { "truncated at a frame boundary", "ends after 2 of 3 frames" },
        { "truncated inside a line", "ends inside a line" },
        { "extra frame", "more frames than the declared 3" },
        { "duplicate key", "The key Step appears twice" },
        { "unknown rp key", "Unknown key rp_unknown" },
        { "too many keys", "more than 64 keys" }, // 261217Cl 追加 (I49-D D273)
        { "carriage return", "0x0D" },
        { "non-ASCII byte", "0xC3" },
        { "tab", "0x09" },
        { "time mismatch", "is not Step" },
        { "total is not K plus U", "is not rp_kinetic_eV + energy" },
        { "negative temperature", "must not be negative" },
        { "partial thermodynamics", "must appear together" },
        { "pressure without energies", "appears without the energies" },
        { "run id differs", "rp_run or rp_export differs" },
        { "export id differs", "rp_run or rp_export differs" },
        { "unknown version", "rp_version must be 1" },
        { "unknown version with a new key", "rp_version must be 1" }, // 261217Cl 追加 (I49-D D282)
        { "run id with 0x", "lowercase D format" }, // 261217Cl 追加 (I49-D D276・I49-P P241)
        { "run id with a plus sign", "lowercase D format" },
        { "export id in upper case", "lowercase D format" },
        { "empty run id", "lowercase D format" },
        { "empty column name", "is not a name" }, // 261217Cl 追加 (I49-D D282・I49-P P236)
        { "column name starting with a digit", "is not a name" },
        { "column named positions", "would give ASE" },
        { "column named Z", "would give ASE" },
        { "column named symbols", "would give ASE" },
        { "column named numbers", "would give ASE" },
        { "missing column", "Column map_shift is missing" },
        { "duplicate column", "Column id appears twice" },
        { "column of the wrong shape", "Column pos must be pos:R:3" },
        { "unknown column type", "unknown type X" },
        { "too many declared values", "values per atom" },
        { "properties differ between frames", "Properties differs from the first frame" },
        { "frame skipped in a segment", "skips frames after step 1" },
        { "segment starts late", "is not at base 0 plus stride 1" },
        { "segment order reversed", "follows a later segment" },
        { "segment base before the previous frame", "begins at step 0, before the previous frame" },
        { "adjacent segment misses its last frame", "has no frame after step 1 at stride 1" }, // 261217Cl 追加 (I49-D D275)
        { "stride changes in a segment", "changes within a segment" },
        { "base changes in a segment", "changes within a segment" },
        { "step off the stride", "positive multiple of stride 2" },
        { "target changes in a segment", "differs from an earlier frame" }, // 261217Cl 変更 (I49-P P240): 区間をまたぐ検査に含めた
        { "target differs between the low segments", "differs from an earlier frame" }, // 261217Cl 追加 (I49-P P240)
        { "target differs between the high segments", "differs from an earlier frame" },
        { "pressure target differs between segments", "differs from an earlier frame" },
        { "target temperature zero", "rp_target_K must be positive" },
        { "initial with thermodynamics", "The initial configuration has energy" },
        { "initial not first", "does not follow step 1" },
        { "initial not at step zero", "Only the first frame can be the initial configuration" },
        { "initial in a trajectory segment", "Only the first frame can be the initial configuration" },
        { "trajectory frame named initial", "cannot be in the initial segment" },
        { "unknown role", "rp_role display is unknown" },
        { "dt differs", "rp_dt_fs 1 differs from the first frame" },
        { "dt zero", "rp_dt_fs must be positive" },
        { "frame count differs", "rp_frame_count 4 differs" },
        { "too few values", "An atom line has 7 values" },
        { "too many values", "An atom line has 9 values" },
        { "unquoted lattice", "Lattice has 1 numbers" },
        { "key without value", "key without a value" },
        { "quote inside a value", "contains a quote" },
        { "text after a quoted value", "followed by other characters" },
        { "empty value", "has an empty value" },
        { "line too long", "longer than 1024 bytes" },
        { "empty file", "has no frame" },
        { "pbc not periodic", "pbc must be T T T" },
        { "wrapped false", "rp_wrapped must be T" },
    };

    /// <summary>I48-D D262・I48-P P232: 壊れた入力はどれも ExtxyzFormatException (読めたところまでを返さない)。261217Cl 変更 (I49): 拒む理由も確かめる</summary>
    [Theory]
    [MemberData(nameof(Corruptions))]
    public void BrokenFilesAreRejected(string corruption, string reason)
    {
        var source = Synthetic();
        var dt = source.Plan.TimeStepFs;
        var text = Encoding.ASCII.GetString(Write(TrajectoryExportLayout.Create(source, exportId: ExportA)).Bytes);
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
        void AddColumn(string spec, string values) // 261217Cl 追加 (I49): 全フレームの Properties と原子の行に列を足す
        {
            foreach (var g in f)
            {
                g[1] = g[1].Replace(":map_shift:I:3", ":map_shift:I:3" + spec);
                for (var a = 2; a < g.Length; a++) g[a] += " " + values;
            }
        }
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
            //case "run id differs": Comment(2, c => Set(c, "rp_run", Guid.Empty.ToString("D"))); break; // 261217Cl 変更前 (I49: 空の Guid は形の誤りになった)
            case "run id differs": Comment(2, c => Set(c, "rp_run", ExportA.ToString("D"))); break;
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
            case "segment starts late": // 261217Cl 変更 (I49): 旧「frame skipped in a segment」(区間の最初のフレームが b + q でない)
                f.RemoveAt(1);
                Comment(1, c => Set(c, "rp_frame", "1"));
                foreach (var i in (int[])[0, 1]) Comment(i, c => Set(c, "rp_frame_count", "2"));
                break;
            // 261217Cl 追加 (I49): 区間の中の飛び (歩 2 → 3)・その他の狙った検査
            case "frame skipped in a segment": Comment(2, c => Set(Set(c, "Step", "3"), "Time", (3 * dt).ToString(CultureInfo.InvariantCulture))); break;
            case "base changes in a segment": Comment(2, c => Set(c, "rp_segment_base", "1")); break;
            case "segment base before the previous frame": Comment(2, c => Set(c, "rp_segment", "high_equilibration")); break;
            case "step off the stride": foreach (var i in (int[])[1, 2]) Comment(i, c => Set(c, "rp_stride", "2")); break;
            case "target temperature zero": foreach (var i in (int[])[1, 2]) Comment(i, c => Set(c, "rp_target_K", "0")); break;
            case "initial not at step zero":
                var firstTime = Regex.Match(f[1][1], " Time=([^ ]*)").Groups[1].Value;
                Comment(0, c => Set(Set(c, "Step", "1"), "Time", firstTime));
                break;
            case "initial in a trajectory segment": Comment(0, c => Set(c, "rp_segment", "low_statistics")); break;
            case "unknown role": Comment(1, c => Set(c, "rp_role", "display")); break;
            case "dt zero": foreach (var i in (int[])[0, 1, 2]) Comment(i, c => Set(Set(c, "rp_dt_fs", "0"), "Time", "0")); break;
            case "id zero": SetAtom(1, 1, 4, "0"); break;
            case "species of three letters": SetAtom(0, 0, 0, "Arx"); break;
            case "z outside the band": SetAtom(1, 0, 3, "-1E-06"); break;
            case "lattice of ten numbers": Comment(1, c => c.Replace("Lattice=\"8 0 0 0 8 0 0 0 8\"", "Lattice=\"8 0 0 0 8 0 0 0 8 0\"")); break;
            case "column of the wrong shape": Comment(0, c => c.Replace("pos:R:3", "pos:R:2")); break;
            case "too many declared values": // 既定の原子の行 1,024 バイトは 512 値まで。8 + 57 × 9 = 521
                Comment(0, c => c.Replace(":map_shift:I:3", ":map_shift:I:3" + string.Concat(Enumerable.Range(0, 57).Select(k => $":x{k}:R:9"))));
                break;
            case "quote inside a value": Comment(1, c => c + " note=a\"b"); break;
            case "text after a quoted value": Comment(1, c => c + " note=\"a\"b"); break;
            case "empty value": Comment(1, c => c + " note="); break;
            case "segment order reversed": Comment(2, c => Set(c, "rp_segment", "low_equilibration")); break;
            case "stride changes in a segment": Comment(2, c => Set(c, "rp_stride", "2")); break;
            case "target changes in a segment": Comment(2, c => Set(c, "rp_target_K", "1000")); break;
            case "initial with thermodynamics": Comment(0, c => c + " energy=0 rp_kinetic_eV=0 rp_total_eV=0 rp_temp_K=0"); break;
            case "initial not first": // 261217Cl 変更 (I49): rp_frame を付け直す (付け直さないと rp_frame の検査が先に拾っていた)
                (f[0], f[1]) = (f[1], f[0]);
                foreach (var i in (int[])[0, 1]) Comment(i, c => Set(c, "rp_frame", i.ToString(CultureInfo.InvariantCulture)));
                break;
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
            // 261217Cl 追加 (I49-D D273・D275・D276・D282・I49-P P236・P240・P241)
            case "too many keys": Comment(1, c => c + string.Concat(Enumerable.Range(0, 50).Select(k => $" k{k}=x"))); break;
            case "unknown version with a new key":
                foreach (var i in (int[])[0, 1, 2]) Comment(i, c => Set(c, "rp_version", "2"));
                Comment(0, c => c + " rp_flag=T");
                break;
            case "run id with 0x": foreach (var i in (int[])[0, 1, 2]) Comment(i, c => c.Replace(" rp_run=11111111-", " rp_run=0x111111-")); break;
            case "run id with a plus sign": foreach (var i in (int[])[0, 1, 2]) Comment(i, c => c.Replace(" rp_run=11111111-", " rp_run=+1111111-")); break;
            case "export id in upper case": foreach (var i in (int[])[0, 1, 2]) Comment(i, c => Set(c, "rp_export", ExportA.ToString("D").ToUpperInvariant())); break;
            case "empty run id": foreach (var i in (int[])[0, 1, 2]) Comment(i, c => Set(c, "rp_run", Guid.Empty.ToString("D"))); break;
            case "empty column name": AddColumn("::I:1", "1"); break;
            case "column name starting with a digit": AddColumn(":1x:R:1", "1"); break;
            case "column named positions": AddColumn(":positions:R:3", "0 0 0"); break;
            case "column named Z": AddColumn(":Z:I:1", "10"); break;
            case "column named symbols": AddColumn(":symbols:S:1", "Ne"); break;
            case "column named numbers": AddColumn(":numbers:I:1", "10"); break;
            case "adjacent segment misses its last frame": // 低温の平衡化 (b = 0) の歩 1 の後、低温の統計が b = 2 で始まる (平衡化の歩 2 が無い)
                Comment(1, c => Set(c, "rp_segment", "low_equilibration"));
                Comment(2, c => Set(Set(Set(c, "rp_segment_base", "2"), "Step", "3"), "Time", (3 * dt).ToString(CultureInfo.InvariantCulture)));
                break;
            case "target differs between the low segments": // 低温の平衡化 (歩 1) と低温の統計 (b = 1、歩 2) の目標温度が違う
                Comment(1, c => Set(c, "rp_segment", "low_equilibration"));
                Comment(2, c => Set(Set(c, "rp_segment_base", "1"), "rp_target_K", "1000"));
                break;
            case "target differs between the high segments": // 高温の平衡化 (歩 1) と高温の統計 (b = 1、歩 2) の目標温度が違う
                Comment(1, c => Set(c, "rp_segment", "high_equilibration"));
                Comment(2, c => Set(Set(Set(c, "rp_segment", "high_statistics"), "rp_segment_base", "1"), "rp_target_K", "1000"));
                break;
            case "pressure target differs between segments": Comment(2, c => Set(Set(Set(c, "rp_segment", "high_statistics"), "rp_segment_base", "1"), "rp_target_eVA3", "0.5")); break;
            default: throw new ArgumentOutOfRangeException(nameof(corruption), corruption, "Unknown corruption.");
        }
        raw ??= Encoding.ASCII.GetBytes(Join(f));
        //Assert.Throws<ExtxyzFormatException>(() => Read(raw)); // 261217Cl 変更前 (I49)
        var e = Assert.Throws<ExtxyzFormatException>(() => Read(raw));
        Assert.Contains(reason, e.Reason);
    }

    /// <summary>261217Cl 追加 (I49): 質量の列は ID ごとに全フレームで同じで、正 (Ne の尺度の 3 フレーム)</summary>
    [Fact]
    public void MassColumnIsChecked()
    {
        var neon = new LennardJonesScale(2.75, 0.0031, 20.1797);
        var text = Encoding.ASCII.GetString(Write(TrajectoryExportLayout.Create(Synthetic(neon), species: "Ne", exportId: ExportA)).Bytes);
        Assert.Equal(3, Read(Encoding.ASCII.GetBytes(text)).Frames.Count);
        byte[] Change(int frame, string mass)
        {
            var f = SplitFrames(text);
            var t = f[frame][2].Split(' ');
            Assert.Equal("20.1797", t[8]);
            t[8] = mass;
            f[frame][2] = string.Join(' ', t);
            return Encoding.ASCII.GetBytes(Join(f));
        }
        Assert.Contains("changes its mass", Assert.Throws<ExtxyzFormatException>(() => Read(Change(2, "20.1798"))).Reason);
        Assert.Contains("A mass is not positive", Assert.Throws<ExtxyzFormatException>(() => Read(Change(0, "0"))).Reason);
    }

    /// <summary>261217Cl 追加 (I49): 熱力学の標本は歩だけでなく区間と b も窓と同じときだけ付ける (合成の入力の歩 2 の標本の区間か b を変えると、どのフレームにも付かない)</summary>
    [Fact]
    public void ThermodynamicsNeedTheSameSegmentAndBase()
    {
        var s = Synthetic();
        Assert.NotNull(Read(Write(TrajectoryExportLayout.Create(s, exportId: ExportA)).Bytes).Frames[2].Thermodynamics);
        foreach (var (segment, b) in ((RunSegment, long)[])[(RunSegment.LowEquilibration, 0), (RunSegment.LowStatistics, 1)])
        {
            var thermodynamic = new SampleLog<TimelineThermodynamic>();
            thermodynamic.Add(s.Thermodynamic[0] with { Segment = segment, SegmentBaseStep = b });
            var other = new TrajectoryExportSource(RunA, s.Plan, s.Observation, null, null, HeatingPhase.LowStatistics, null, null, 2, 2, 2, null, null, s.InitialConfiguration,
                s.Configurations, thermodynamic.View, default, [], []);
            Assert.All(Read(Write(TrajectoryExportLayout.Create(other, exportId: ExportA)).Bytes).Frames, f => Assert.Null(f.Thermodynamics));
        }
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

    /// <summary>I48-D D261 (ReaderRejectsOversizedDeclarations): 巨大な原子数・フレーム数・保持の総量・長い行は、大きな確保の前に拒む (この試験のスレッドの確保が 4 MB 未満)。
    /// 261217Cl 追加 (I49-D D273・D280・D284): 2²⁰ 原子を宣言した最初の注釈の誤り (Step = −1) は原子の配列を作る前に拒み、2²⁰ フレームを宣言して 1 枚で終わるファイルは一覧を宣言の大きさで作らない。
    /// 全フレームを持つ読み手は注釈の行の和も上限で拒む (1 枚ずつの読み手は見ない)。上限は溢れない範囲に限る</summary>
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
        // 261217Cl 追加 (I49-D D280)
        var f = SplitFrames(text);
        Rejected("1048576\n" + Set(f[0][1], "Step", "-1") + "\n");
        Rejected(Join([[f[0][0], Set(f[0][1], "rp_frame_count", "1048576"), .. f[0][2..]]]));
        // 261217Cl 追加 (I49-D D273・I49-P P238): 保持する注釈の量
        var commentBytes = f.Sum(g => (long)g[1].Length);
        Rejected(text, new ExtxyzReadLimits(maxRetainedCommentBytes: commentBytes - 1));
        Assert.Equal(3, Read(Encoding.ASCII.GetBytes(text), new ExtxyzReadLimits(maxRetainedCommentBytes: commentBytes)).Frames.Count);
        // キーの数の上限はちょうどまで受ける (歩 2 は熱力学と圧力を持つ 26 キー)
        var keyCount = f.Max(g => g[1].Count(ch => ch == '='));
        Assert.Equal(26, keyCount);
        Assert.Equal(3, Read(Encoding.ASCII.GetBytes(text), new ExtxyzReadLimits(maxCommentKeys: keyCount)).Frames.Count);
        Rejected(text, new ExtxyzReadLimits(maxCommentKeys: keyCount - 1));
        // 261217Cl 追加 (I49-D D284): 溢れる上限は作れない。上限の最大でも読める
        Assert.Throws<ArgumentOutOfRangeException>(() => new ExtxyzReadLimits(maxAtomLineBytes: int.MaxValue));
        Assert.Throws<ArgumentOutOfRangeException>(() => new ExtxyzReadLimits(maxCommentBytes: int.MaxValue));
        Assert.Throws<ArgumentOutOfRangeException>(() => new ExtxyzReadLimits(maxAtoms: (1 << 28) + 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new ExtxyzReadLimits(maxFrames: long.MaxValue));
        Assert.Throws<ArgumentOutOfRangeException>(() => new ExtxyzReadLimits(maxCommentKeys: 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new ExtxyzReadLimits(maxRetainedCommentBytes: 0));
        Assert.Equal(3, Read(Encoding.ASCII.GetBytes(text), new ExtxyzReadLimits(maxAtoms: 1 << 28, maxFrames: Array.MaxLength, maxCommentBytes: 1 << 24, maxAtomLineBytes: 1 << 24)).Frames.Count);
        // 1 枚ずつ読む読み手は保持の総量を見ない
        //var frames = new ExtxyzFrameReader(new MemoryStream(Encoding.ASCII.GetBytes(text)), new ExtxyzReadLimits(maxRetainedBytes: 1)); // 261217Cl 変更前 (I49)
        var frames = new ExtxyzFrameReader(new MemoryStream(Encoding.ASCII.GetBytes(text)), new ExtxyzReadLimits(maxRetainedBytes: 1, maxRetainedCommentBytes: 1));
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

    /// <summary>261217Cl 追加 (I49): 1 枚の中の取り消し。4·11³ = 5,324 原子の歩 0 だけを書き、最初の 64 KiB を出した後に取り消すと、
    /// 次のバッファを出す前の確認で止まる (フレームの境目まで待たない。1 枚だけなので境目の確認では止まらない。261217Cl 変更 I49-D D279: 変更前は 4,096 原子目の確認)</summary>
    [Fact]
    public void CancellationStopsInsideALargeFrame()
    {
        var plan = new StandardHeatingPlan(cellsPerEdge: 11);
        var n = plan.AtomCount;
        Assert.Equal(5324, n);
        var zeros = new double[n];
        var images = new int[n];
        var initial = new ConfigurationFrame(0, Matrix3d.Diagonal(60, 60, 60), zeros, zeros, zeros, images, images, images);
        var source = new TrajectoryExportSource(RunA, plan, new ObservationPlan(11), null, null, null, null, null, 0, null, null, null, null, initial, [],
            new SampleLog<TimelineThermodynamic>().View, default, [], []);
        var layout = TrajectoryExportLayout.Create(source, exportId: ExportA);
        var full = Write(layout).Result.Bytes;
        using var cts = new CancellationTokenSource();
        var stream = new CancellingStream(cts, 0);
        Assert.ThrowsAny<OperationCanceledException>(() => ExtxyzWriter.Write(stream, layout, cts.Token));
        Assert.True(stream.Length < full, $"{stream.Length} of {full} bytes were written.");
    }

    /// <summary>261217Cl 追加 (I49-D D279・I49-P P244): 最後の書き込みの間の取り消し。合成の入力の 3 枚は 1 回の書き込みで出るので、その書き込みの中で取り消すと、
    /// 全部を書き終えていても OperationCanceledException</summary>
    [Fact]
    public void CancellationDuringTheLastWriteIsReported()
    {
        var layout = TrajectoryExportLayout.Create(Synthetic(), exportId: ExportA);
        var full = Write(layout).Result.Bytes;
        using var cts = new CancellationTokenSource();
        var stream = new CancellingStream(cts, 0);
        Assert.ThrowsAny<OperationCanceledException>(() => ExtxyzWriter.Write(stream, layout, cts.Token));
        Assert.Equal(full, stream.Length);
    }

    /// <summary>261217Cl 追加 (I49-P P237): 書き手は自分の読み手が拒むフレームを書かない。H が 0・行列式が負・ほぼ特異のセルは何も書かずに、帯の外の座標 (8.8 Å = 分率 1.1) は
    /// その原子の行の前で InvalidOperationException</summary>
    [Fact]
    public void FramesTheReaderWouldRejectAreNotWritten()
    {
        var s = Synthetic();
        TrajectoryExportLayout Layout(Matrix3d h, double x0) => TrajectoryExportLayout.Create(new TrajectoryExportSource(RunA, s.Plan, s.Observation, null, null, null, null, null, 0,
            null, null, null, null, new ConfigurationFrame(0, h, [x0, 0, 4, 4], [0, 4, 0, 4], [0, 4, 4, 0], [0, 0, 0, 0], [0, 0, 0, 0], [0, 0, 0, 0]), [],
            new SampleLog<TimelineThermodynamic>().View, default, [], []), exportId: ExportA);
        Assert.Single(Read(Write(Layout(Matrix3d.Diagonal(8, 8, 8), 0)).Bytes).Frames);
        foreach (var h in (Matrix3d[])[default, Matrix3d.Diagonal(-8, 8, 8), Matrix3d.Diagonal(8, 8, 1e-7)])
        {
            using var stream = new MemoryStream();
            Assert.Contains("is not valid", Assert.Throws<InvalidOperationException>(() => ExtxyzWriter.Write(stream, Layout(h, 0))).Message);
            Assert.Equal(0, stream.Length);
        }
        Assert.Contains("outside the wrapped range", Assert.Throws<InvalidOperationException>(() => Write(Layout(Matrix3d.Diagonal(8, 8, 8), 8.8))).Message);
    }

    /// <summary>261217Cl 追加 (I49-P P243): 帯の厳密な端。H = 8I で分率がちょうど −η と 1 + η の座標 (−8η・8(1 + η)) は書けて同じビットで戻り、
    /// 1 ulp 外は書き手も読み手も拒む</summary>
    [Fact]
    public void TheBandEdgesAreExact()
    {
        var s = Synthetic();
        var h = Matrix3d.Diagonal(8, 8, 8);
        var eta = EnsembleStepper.WrapBand(Cell.Create(h));
        Assert.True(eta > 0);
        double lo = -8 * eta, hi = 8 * (1 + eta);
        ConfigurationFrame Frame(double a, double b) => new(0, h, [a, b, 0, 4], [0, 0, hi, 4], [0, 0, lo, 4], [0, 0, 0, 0], [0, 0, 0, 0], [0, 0, 0, 0]);
        TrajectoryExportLayout Layout(ConfigurationFrame frame) => TrajectoryExportLayout.Create(new TrajectoryExportSource(RunA, s.Plan, s.Observation, null, null, null, null, null,
            0, null, null, null, null, frame, [], new SampleLog<TimelineThermodynamic>().View, default, [], []), exportId: ExportA);
        var bytes = Write(Layout(Frame(lo, hi))).Bytes;
        SameBits(Frame(lo, hi), Read(bytes).Frames[0].Configuration);
        foreach (var (atom, outside) in ((int, double)[])[(0, Math.BitDecrement(lo)), (1, Math.BitIncrement(hi))])
        {
            var frame = atom == 0 ? Frame(outside, hi) : Frame(lo, outside);
            Assert.Contains("outside the wrapped range", Assert.Throws<InvalidOperationException>(() => Write(Layout(frame))).Message);
            var f = SplitFrames(Encoding.ASCII.GetString(bytes));
            var t = f[0][2 + atom].Split(' ');
            t[1] = outside.ToString(CultureInfo.InvariantCulture);
            f[0][2 + atom] = string.Join(' ', t);
            var e = Assert.Throws<ExtxyzFormatException>(() => Read(Encoding.ASCII.GetBytes(Join(f))));
            Assert.Contains("outside the wrapped range", e.Reason);
            Assert.Equal(3 + atom, e.Line);
        }
        // z の下の端 (原子 3)
        var below = Math.BitDecrement(lo);
        Assert.Contains("outside the wrapped range", Assert.Throws<InvalidOperationException>(() =>
            Write(Layout(new ConfigurationFrame(0, h, [lo, hi, 0, 4], [0, 0, hi, 4], [0, 0, below, 4], [0, 0, 0, 0], [0, 0, 0, 0], [0, 0, 0, 0])))).Message);
        var g = SplitFrames(Encoding.ASCII.GetString(bytes));
        var z = g[0][4].Split(' ');
        z[3] = below.ToString(CultureInfo.InvariantCulture);
        g[0][4] = string.Join(' ', z);
        Assert.Equal(5, Assert.Throws<ExtxyzFormatException>(() => Read(Encoding.ASCII.GetBytes(Join(g)))).Line);
    }

    /// <summary>261217Cl 追加 (I49-D D277・I49-P P242): 例外は誤りのある行と読んでいたフレームを指す (合成の 3 枚 = 18 行。フレーム k の原子 i は行 6k + 3 + i)。
    /// 帯の外の原子はその行 (変更前はフレームの最後の行)、行を読む段の誤り (タブ・LF なし) もフレームの番号を持ち、行が足りなければ来るはずだった行</summary>
    [Fact]
    public void ErrorsPointAtTheLineAndTheFrame()
    {
        var text = Encoding.ASCII.GetString(Write(TrajectoryExportLayout.Create(Synthetic(), exportId: ExportA)).Bytes);
        (long, long?) Where(string broken)
        {
            var e = Assert.Throws<ExtxyzFormatException>(() => Read(Encoding.ASCII.GetBytes(broken)));
            return (e.Line, e.Frame);
        }
        string Change(int frame, int atom, int token, string value)
        {
            var f = SplitFrames(text);
            var t = f[frame][2 + atom].Split(' ');
            t[token] = value;
            f[frame][2 + atom] = string.Join(' ', t);
            return Join(f);
        }
        Assert.Equal((9L, (long?)1), Where(Change(1, 0, 1, "-1E-06")));
        Assert.Equal((11L, (long?)1), Where(Change(1, 2, 0, "Ar\t")));
        Assert.Equal((2L, (long?)0), Where(text.Replace("rp_version=1", "rp_version=2")));
        var frames = SplitFrames(text);
        Assert.Equal((18L, (long?)2), Where(Join([frames[0], frames[1], frames[2][..^1]])));
        Assert.Equal((13L, (long?)2), Where(Join([frames[0], frames[1]])));
        Assert.Equal((14L, (long?)2), Where(Join([frames[0], frames[1]]) + "4\n"));
        Assert.Equal((18L, (long?)2), Where(text[..^1]));
        Assert.Equal((1L, (long?)0), Where(""));
    }

    /// <summary>261217Cl 追加 (I49-D D283): 1 枚ずつの読み手は例外の後は使えない (正常な 3 枚の後の「!」で破損 → 次は InvalidOperationException で、正常な EOF を返さない)。
    /// 元素と質量は読み取り専用の包みで、外から書き換えられない</summary>
    [Fact]
    public void TheReaderStopsAfterAnException()
    {
        var neon = new LennardJonesScale(2.75, 0.0031, 20.1797);
        var text = Encoding.ASCII.GetString(Write(TrajectoryExportLayout.Create(Synthetic(neon), species: "Ne", exportId: ExportA)).Bytes);
        var reader = new ExtxyzFrameReader(new MemoryStream(Encoding.ASCII.GetBytes(text + "!\n")));
        for (var i = 0; i < 3; i++) Assert.True(reader.TryRead(out _));
        Assert.Throws<ExtxyzFormatException>(() => reader.TryRead(out _));
        Assert.Throws<InvalidOperationException>(() => reader.TryRead(out _));
        Assert.Throws<NotSupportedException>(() => ((IList<string>)reader.Species)[0] = "He");
        Assert.Throws<NotSupportedException>(() => ((IList<double>)reader.Masses!)[0] = 1);
        Assert.Equal(["Ne", "Ne", "Ne", "Ne"], reader.Species);
    }

    /// <summary>261217Cl 追加 (I49-D D275・I49-P P240): 続く区間の正しい境目 (低温の平衡化の歩 1 → 低温の統計 b = 1) と、区間を飛ばした選び方
    /// (低温の統計の歩 1 → 高温の統計 b = 1、目標温度は高温の最初のフレームで決まる) は受ける</summary>
    [Fact]
    public void ValidSegmentBoundariesAndTargetsAreAccepted()
    {
        var text = Encoding.ASCII.GetString(Write(TrajectoryExportLayout.Create(Synthetic(), exportId: ExportA)).Bytes);
        var f = SplitFrames(text);
        f[1][1] = Set(f[1][1], "rp_segment", "low_equilibration");
        f[2][1] = Set(f[2][1], "rp_segment_base", "1");
        Assert.Equal([RunSegment.LowEquilibration, RunSegment.LowStatistics], Read(Encoding.ASCII.GetBytes(Join(f))).Frames.Skip(1).Select(z => z.Segment!.Value));
        var g = SplitFrames(text);
        g[2][1] = Set(Set(Set(g[2][1], "rp_segment", "high_statistics"), "rp_segment_base", "1"), "rp_target_K", "59.9");
        Assert.Equal(59.9, Read(Encoding.ASCII.GetBytes(Join(g))).Frames[2].TargetTemperatureK);
    }

    /// <summary>261217Cl 追加 (I49): 書き手は非有限の値 (位置) を書かずに InvalidOperationException (自分の読み手が拒むファイルを作らない)。
    /// 261217Cl 追加 (I49-P P237): 位置は帯の検査が先に拾うので、熱力学の非有限 (温度の NaN・圧力の ∞・N 倍で溢れる K) も確かめる</summary>
    [Fact]
    public void NonFiniteValuesAreNotWritten()
    {
        foreach (var bad in (double[])[double.NaN, double.PositiveInfinity, double.NegativeInfinity])
        {
            var s = Synthetic();
            var initial = new ConfigurationFrame(0, Matrix3d.Diagonal(8, 8, 8), [0, 0, 4, bad], [0, 4, 0, 4], [0, 4, 4, 0], [0, 0, 0, 0], [0, 0, 0, 0], [0, 0, 0, 0]);
            var other = new TrajectoryExportSource(RunA, s.Plan, s.Observation, null, null, null, null, null, 0, null, null, null, null, initial, [],
                new SampleLog<TimelineThermodynamic>().View, default, [], []);
            Assert.Throws<InvalidOperationException>(() => Write(TrajectoryExportLayout.Create(other, exportId: ExportA)));
        }
        // 261217Cl 追加 (I49-P P237)
        var synthetic = Synthetic();
        var t = synthetic.Thermodynamic[0];
        foreach (var sample in (ThermodynamicSample[])[t.Sample with { TemperatureK = double.NaN }, t.Sample with { PressureEvPerA3 = double.PositiveInfinity },
            t.Sample with { KineticPerAtomEv = double.MaxValue }])
        {
            var log = new SampleLog<TimelineThermodynamic>();
            log.Add(t with { Sample = sample });
            var other = new TrajectoryExportSource(RunA, synthetic.Plan, synthetic.Observation, null, null, HeatingPhase.LowStatistics, null, null, 2, 2, 2, null, null,
                synthetic.InitialConfiguration, synthetic.Configurations, log.View, default, [], []);
            Assert.Contains("non-finite", Assert.Throws<InvalidOperationException>(() => Write(TrajectoryExportLayout.Create(other, exportId: ExportA))).Message);
        }
    }

    /// <summary>261217Cl 追加 (codex2 I50-P P245・I50-D D286): 自分の読み手が拒む合成の入力は書かない。負の K・T (−0 は書けて符号ごと読める)、
    /// 続く物理区間の境目で前の区間の最後のフレームが欠けた窓の並び (低温の平衡化が歩 2 まで・間隔 1 で、低温の統計の b が 3。歩 0 を書かなくても同じ)。
    /// b が 2 なら書けて読める。区間を飛ばした並び (歩 0 → 低温の統計、低温の平衡化 → 0 件の低温の統計 → 高温の平衡化) は書けて読める。
    /// 前の窓が間引かれていれば実効の間隔で比べる (64 件の上限で歩 65 に間隔 2 へ間引いた低温の平衡化の最後は歩 64、次の b = 65 は初めの間隔 1 なら欠けに見える)</summary>
    [Fact]
    public void NegativeEnergiesAndMissingBoundaryFramesAreNotWritten()
    {
        var synthetic = Synthetic();
        var t = synthetic.Thermodynamic[0];
        TrajectoryExportSource WithSample(ThermodynamicSample sample)
        {
            var log = new SampleLog<TimelineThermodynamic>();
            log.Add(t with { Sample = sample });
            return new TrajectoryExportSource(RunA, synthetic.Plan, synthetic.Observation, null, null, HeatingPhase.LowStatistics, null, null, 2, 2, 2, null, null,
                synthetic.InitialConfiguration, synthetic.Configurations, log.View, default, [], []);
        }
        foreach (var sample in (ThermodynamicSample[])[t.Sample with { TemperatureK = -1 }, t.Sample with { KineticPerAtomEv = -0.125 },
            t.Sample with { TemperatureK = -double.Epsilon }])
            Assert.Contains("is negative", Assert.Throws<InvalidOperationException>(() => Write(TrajectoryExportLayout.Create(WithSample(sample), exportId: ExportA))).Message);
        var zero = Read(Write(TrajectoryExportLayout.Create(WithSample(t.Sample with { TemperatureK = -0.0, KineticPerAtomEv = -0.0 }), exportId: ExportA)).Bytes)
            .Frames[2].Thermodynamics!;
        Assert.True(zero.TemperatureK == 0 && double.IsNegative(zero.TemperatureK));
        Assert.True(zero.KineticEv == 0 && double.IsNegative(zero.KineticEv));

        var dt = synthetic.Plan.TimeStepFs;
        static ConfigurationFrame Frame(long step) => new(step, Matrix3d.Diagonal(8, 8, 8), [0, 0, 4, 4], [0, 4, 0, 4], [0, 4, 4, 0], [0, 0, 0, 0], [0, 0, 0, 0], [0, 0, 0, 0]);
        ConfigurationLog Log(RunSegment segment, long b, long through)
        {
            var log = new ConfigurationLog(segment, b, 1, 64, 4, dt);
            for (var step = b + 1; step <= through; step++) log.Commit(log.Prepare(step, log.Keeps(step) ? Frame(step) : null));
            return log;
        }
        TrajectoryExportSource Boundary(long statisticsBase)
        {
            var through = statisticsBase + 1;
            return new TrajectoryExportSource(RunA, synthetic.Plan, synthetic.Observation, null, null, HeatingPhase.LowStatistics, null, null, through, through, through, null, null,
                synthetic.InitialConfiguration, [Log(RunSegment.LowEquilibration, 0, 2).View, Log(RunSegment.LowStatistics, statisticsBase, through).View],
                new SampleLog<TimelineThermodynamic>().View, default, [], []);
        }
        long[] Steps(TrajectoryExportLayout layout) => Read(Write(layout).Bytes).Frames.Select(f => f.Configuration.Step).ToArray();
        var gap = Boundary(3);
        Assert.Contains("has no frame after step 2 at stride 1", Assert.Throws<InvalidOperationException>(() => Write(TrajectoryExportLayout.Create(gap, exportId: ExportA))).Message);
        Assert.Contains("has no frame after step 2 at stride 1",
            Assert.Throws<InvalidOperationException>(() => Write(TrajectoryExportLayout.Create(gap, includeInitial: false, exportId: ExportA))).Message);
        Assert.Equal([0L, 4L], Steps(TrajectoryExportLayout.Create(gap, [RunSegment.LowStatistics], exportId: ExportA)));
        Assert.Equal([0L, 1L, 2L, 3L], Steps(TrajectoryExportLayout.Create(Boundary(2), exportId: ExportA)));
        var skipped = new TrajectoryExportSource(RunA, synthetic.Plan, synthetic.Observation, null, null, HeatingPhase.HighEquilibration, null, null, 6, 6, 6, null, null,
            synthetic.InitialConfiguration, [Log(RunSegment.LowEquilibration, 0, 2).View, Log(RunSegment.LowStatistics, 3, 3).View, Log(RunSegment.HighEquilibration, 5, 6).View],
            new SampleLog<TimelineThermodynamic>().View, default, [], []);
        Assert.Equal([0L, 1L, 2L, 6L], Steps(TrajectoryExportLayout.Create(skipped, exportId: ExportA)));
        var thinned = new TrajectoryExportSource(RunA, synthetic.Plan, synthetic.Observation, null, null, HeatingPhase.LowStatistics, null, null, 66, 66, 66, null, null,
            synthetic.InitialConfiguration, [Log(RunSegment.LowEquilibration, 0, 65).View, Log(RunSegment.LowStatistics, 65, 66).View],
            new SampleLog<TimelineThermodynamic>().View, default, [], []);
        Assert.Equal((2L, 1L), (thinned.Configurations[0].EffectiveStride, thinned.Configurations[0].InitialStride));
        long[] expected = [0, .. Enumerable.Range(1, 32).Select(i => 2L * i), 66];
        Assert.Equal(expected, Steps(TrajectoryExportLayout.Create(thinned, exportId: ExportA)));
    }
}
