using ReciPro.Atomistics.Export;
using ReciPro.Atomistics.Runs;

namespace ReciPro.Atomistics.Tests.Export;

/// <summary>261218Cl 追加 (V3b、設計書 §8.15、codex2 I62-D D416・D417・P373・P382): 保存した組を照合しながら読む (照合したバイト列と表示する配置が同じ)・付属 JSON が組み直した計画と観測の条件・実行の歩</summary>
public partial class TrajectoryExportTests
{
    /// <summary>D265 の 13 枚: Load のフレームは同じバイト列を読み手で読んだものと歩・区間・H・位置・像がビットで同じ。計画・観測の条件はビットで元と同じ、実行の相・歩 (完成 90・観測 90・上限 90・
    /// 加熱の要求 45 と確定 46)、同期実行なので状態は null。進み具合は 13 / 13。1 バイト壊すと照合で例外 (何も返さない)</summary>
    [Fact]
    public void LoadVerifiesAndKeepsTheFramesWithThePlan()
    {
        var (_, source, layout, bytes, _, _) = Completed();
        var dir = Directory.CreateTempSubdirectory("recipro-md-export-").FullName;
        try
        {
            var (x, j) = (Path.Combine(dir, "run.extxyz"), Path.Combine(dir, "run.extxyz.json"));
            TrajectoryExportFiles.Publish(layout, x, j, Created);
            var progress = new TrajectoryExportProgress();
            var saved = TrajectoryExportFiles.Load(x, j, progress: progress);
            Assert.Equal((x, j, 13L, 13L), (saved.ExtxyzPath, saved.ManifestPath, progress.Frames, progress.Total));
            var expected = Read(bytes).Frames;
            Assert.Equal(expected.Count, saved.Frames.Count);
            for (var i = 0; i < expected.Count; i++)
            {
                SameBits(expected[i].Configuration, saved.Frames[i].Configuration);
                Assert.Equal((expected[i].Segment, expected[i].SegmentBaseStep, expected[i].Stride), (saved.Frames[i].Segment, saved.Frames[i].SegmentBaseStep, saved.Frames[i].Stride));
                Assert.Equal(expected[i].Thermodynamics, saved.Frames[i].Thermodynamics);
            }
            var m = saved.Manifest;
            var (plan, observation) = (source.Plan, source.Observation);
            Assert.Equal((plan.AtomCount, plan.CellsPerEdge, plan.Seed, plan.EquilibrationSteps, plan.StatisticsSteps, plan.ExtensionSteps),
                (m.Plan.AtomCount, m.Plan.CellsPerEdge, m.Plan.Seed, m.Plan.EquilibrationSteps, m.Plan.StatisticsSteps, m.Plan.ExtensionSteps));
            Assert.Equal(Bits([plan.LatticeConstantA, plan.LowTemperatureK, plan.HighTemperatureK, plan.PressureEvPerA3, plan.TimeStepFs, plan.Scale.SigmaA, plan.Scale.EpsilonEv, plan.Scale.MassU]),
                Bits([m.Plan.LatticeConstantA, m.Plan.LowTemperatureK, m.Plan.HighTemperatureK, m.Plan.PressureEvPerA3, m.Plan.TimeStepFs, m.Plan.Scale.SigmaA, m.Plan.Scale.EpsilonEv, m.Plan.Scale.MassU]));
            Assert.Equal((observation.ThermodynamicStride, observation.StructuralStride, observation.ConfigurationStride, observation.PairA, observation.PairB),
                (m.Observation.ThermodynamicStride, m.Observation.StructuralStride, m.Observation.ConfigurationStride, m.Observation.PairA, m.Observation.PairB));
            Assert.Equal(((ReciPro.Atomistics.Execution.SessionState?)null, (HeatingPhase?)HeatingPhase.Completed, (long?)90, (long?)90, (long?)90, (long?)45, (long?)46),
                (m.SessionState, m.Phase, m.CompletedStep, m.LastObservedStep, m.ThroughStep, m.HeatRequestedAtStep, m.HeatAppliedAtStep));

            var broken = File.ReadAllBytes(x);
            broken[^2] ^= 1; // 最後の原子の行の数字を 1 つ替える (形式は壊さない)
            File.WriteAllBytes(x, broken);
            Assert.ThrowsAny<FormatException>(() => TrajectoryExportFiles.Load(x, j));
        }
        finally
        {
            Directory.Delete(dir, recursive: true);
        }
    }
}
