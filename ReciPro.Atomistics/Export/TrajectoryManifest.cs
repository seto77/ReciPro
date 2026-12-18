using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Unicode;
using ReciPro.Atomistics.Dynamics;
using ReciPro.Atomistics.Execution; // 261218Cl 追加 (V3b): 実行の状態
using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Numerics;
using ReciPro.Atomistics.Runs;

namespace ReciPro.Atomistics.Export;

/// <summary>261217Cl 追加 (A2a-2、設計書 §8.12「A2」、codex2 I48-P P233・I48-D D267〜D269): 付属 JSON の破損 (書式・値・内部の整合) と、extxyz との食い違い。
/// 未対応の版は NotSupportedException、extxyz の破損は <see cref="ExtxyzFormatException"/> (どちらもこの型にしない)</summary>
//internal sealed class TrajectoryManifestException(string reason) : FormatException(reason) // 261217Cl 変更前 (I51)
internal sealed class TrajectoryManifestException(string reason, bool exceedsLimit = false) : FormatException(reason)
{
    /// <summary>261217Cl 追加</summary>
    public string Reason { get; } = reason;

    /// <summary>261217Cl 追加 (I51-D D293・I51-P P252): 読み手の上限 (JSON の大きさ) を超えた (中身は正しくても読まない)</summary>
    public bool ExceedsLimit { get; } = exceedsLimit;
}

/// <summary>261217Cl 追加 (A2a-2): 付属 JSON の 1 区間の窓 (捕捉した全部の窓。選ばなかった窓は Written = 0)。フレームの番号と歩は書いた最初と最後 (0 件は null)</summary>
internal sealed record TrajectoryManifestSegment(RunSegment Segment, bool Selected, long BaseStep, long ThroughStep, int Generation, long InitialStride, long EffectiveStride,
    int Retained, int Written, long? FirstFrame, long? LastFrame, long? FirstStep, long? LastStep, long ThermodynamicSamples, long StructuralSamples, double? MeanLatticeConstantA);

/// <summary>261217Cl 追加 (A2a-2): 付属 JSON の照合に使う値 (読んだ値。ほかの項目は来歴の記録で、照合しない)。
/// 261217Cl 変更 (I52-P P257・I52-D D302): 熱力学の観測の間隔 (照合で、各フレームが熱力学の値を持つ歩を決める) を足した</summary>
//internal sealed record TrajectoryManifest(Guid ExportId, Guid RunId, DateTime CreatedUtc, long FrameCount, bool IncludesInitial, IReadOnlyList<RunSegment> SelectedSegments,
//    string? ExtxyzFileName, long ExtxyzBytes, byte[] ExtxyzSha256, string Species, double MassU, bool MassesWritten, int AtomCount, double TimeStepFs,
//    double LowTemperatureK, double HighTemperatureK, double PressureEvPerA3, IReadOnlyList<TrajectoryManifestSegment> Segments); // 261217Cl 変更前 (I52)
/// 261218Cl 変更 (V3b、設計書 §8.15、codex2 I62-D D417・P373): 読み手が組み直して照合した計画と観測の条件、実行の状態・相・歩 (完成・観測・捕捉の上限・加熱の要求と確定) を足した
/// (保存した実験を開いたとき、表示全体の原本にする)
//internal sealed record TrajectoryManifest(Guid ExportId, Guid RunId, DateTime CreatedUtc, long FrameCount, bool IncludesInitial, IReadOnlyList<RunSegment> SelectedSegments,
//    string? ExtxyzFileName, long ExtxyzBytes, byte[] ExtxyzSha256, string Species, double MassU, bool MassesWritten, int AtomCount, double TimeStepFs,
//    double LowTemperatureK, double HighTemperatureK, double PressureEvPerA3, IReadOnlyList<TrajectoryManifestSegment> Segments, int ThermodynamicStride); // 261218Cl 変更前 (V3b)
// 261218Cl 変更 (多元素化 E4): Species・MassesU は種ごと (模型の種の順。変更前は string Species, double MassU)
internal sealed record TrajectoryManifest(Guid ExportId, Guid RunId, DateTime CreatedUtc, long FrameCount, bool IncludesInitial, IReadOnlyList<RunSegment> SelectedSegments,
    string? ExtxyzFileName, long ExtxyzBytes, byte[] ExtxyzSha256, IReadOnlyList<string> Species, IReadOnlyList<double> MassesU, bool MassesWritten, int AtomCount, double TimeStepFs,
    double LowTemperatureK, double HighTemperatureK, double PressureEvPerA3, IReadOnlyList<TrajectoryManifestSegment> Segments, int ThermodynamicStride,
    StandardHeatingPlan Plan, ObservationPlan Observation, SessionState? SessionState, HeatingPhase? Phase, long? CompletedStep, long? LastObservedStep, long? ThroughStep,
    long? HeatRequestedAtStep, long? HeatAppliedAtStep, IReadOnlyList<TrajectoryManifestResult>? Results = null); // 261219Cl 変更 (A3a、I84-D D594): 発行済みの結果の要約を足した

/// <summary>261219Cl 追加 (A3a、codex2 I84-D D594): 付属 JSON の発行済みの結果の要約 1 つ (区間・b・確定までの歩・予定の終わり・確定・版・捕捉の上限を越えるか)。
/// 開いたファイルで、確定した版の範囲 (延長の途中で保存した未確定の歩を含めない) を決めるのに使う</summary>
internal sealed record TrajectoryManifestResult(RunSegment Segment, long BaseStep, long ThroughStep, long EndStep, bool Complete, long? Version, bool BeyondCapture);

/// <summary>261217Cl 追加 (A2a-2、設計書 §8.12「A2」の JSON、codex2 I48-P P225・P233・I48-D D267〜D269・I49-P §4・§6): 1 回の書き出しの付属 JSON (来歴) を Stream へ書く。
/// UTF-8・BOM なし・改行 LF・字下げ 2、数値は最短の往復表現 (ビットで戻る)、非 ASCII の文字は \u でエスケープ (出力は ASCII だけ)。非有限の値は書かずに InvalidOperationException。
/// 中身: 形式と版・書き出し (ExportId・作成の UTC・Snapshot の番号・歩 0 の有無・選んだ区間・総数・extxyz のファイル名とバイト数と SHA-256・元素と質量と質量の列の有無)・
/// 実行 (RunId・状態・失敗の種類・完成と観測と上限の歩・加熱の要求と確定・受理した操作)・計画 (換算値が原本、物理値も)・模型・乱数 (seed は 10 進の文字列)・定数・観測の条件・
/// 区間の窓 (捕捉した全部。世代・間隔・保持件数・書いた件数・最初と最後のフレームと歩・窓の終わりまでの熱力学と構造の標本数・熱力学の全標本の格子定数の平均 ā を補償和で。
/// 保存した配置だけから求めると U が相対 +3.9×10⁻⁴ ずれる。P225)・発行済みの結果の要約 (統計そのものは含めない。上限を越える結果に印)・実行環境 (.NET の版とアーキテクチャ)。
/// 同期実行で結果の作成だけが失敗したとき RunFault は null (実行の核の失敗でない。結果の要約の終わりと窓の終わりの差で分かる。I49-P §4)</summary>
internal static class TrajectoryManifestWriter
{
    /// <summary>261217Cl 追加: 形式の名前</summary>
    public const string Format = "ReciPro MD Sandbox trajectory";

    /// <summary>261217Cl 追加: 形式の版 (変えたら上げる。読み手は同じ版だけを読む)</summary>
    /// <summary>261218Cl 追加 (I78-D): 版 2 の異種の対の規則の説明 (読み手は同じ文字列だけを読む)</summary>
    public const string MixingRule = "Lorentz-Berthelot (arithmetic mean of sigma, geometric mean of epsilon) unless overridden";

    //public const int FormatVersion = 1; // 261218Cl 変更前 (E4)
    public const int FormatVersion = 2; // 261218Cl 変更 (多元素化 E4、I76-D D550): 種の配列・異種の対・格子の種類。Preview の前なので版 1 は読まない (作者: 利用者は常に最新版)

    /// <summary>261217Cl 追加: layout の書き出しの付属 JSON を output へ書く (output は閉じない)。extxyz は同じ layout を書いた結果 (フレーム数が違えば ArgumentException)、
    /// createdUtc は作成の時刻 (UTC に直して書く)、extxyzFileName は extxyz のファイル名 (フォルダを含めない。null なら null)。戻り値は書いたバイト数。
    /// 261217Cl 変更 (I51-D D293・D294・D297・I51-P P249): cancellation は書き始めと受理した操作 4,096 件ごと。失敗したときは JSON の書き手を閉じない
    /// (閉じると残りを書き出す Flush が再び失敗し、最初の例外を置き換える)。模型に算法の版・アンサンブル・初速度、乱数に生成器の説明</summary>
    //public static long Write(Stream output, TrajectoryExportLayout layout, ExtxyzWriteResult extxyz, DateTimeOffset createdUtc, string? extxyzFileName = null) // 261217Cl 変更前 (I51)
    public static long Write(Stream output, TrajectoryExportLayout layout, ExtxyzWriteResult extxyz, DateTimeOffset createdUtc, string? extxyzFileName = null,
        CancellationToken cancellation = default)
    {
        ArgumentNullException.ThrowIfNull(output);
        ArgumentNullException.ThrowIfNull(layout);
        ArgumentNullException.ThrowIfNull(extxyz);
        if (extxyz.FrameCount != layout.FrameCount || extxyz.Bytes <= 0 || extxyz.Sha256.Length != SHA256.HashSizeInBytes)
            throw new ArgumentException($"The extxyz result ({extxyz.FrameCount} frames, {extxyz.Bytes} bytes) does not belong to a layout of {layout.FrameCount} frames.", nameof(extxyz));
        if (extxyzFileName is not null && (extxyzFileName.Length == 0 || extxyzFileName != Path.GetFileName(extxyzFileName)))
            throw new ArgumentException($"'{extxyzFileName}' is not a file name without a folder.", nameof(extxyzFileName));
        cancellation.ThrowIfCancellationRequested();
        var source = layout.Source;
        var plan = source.Plan;
        var observation = source.Observation;
        //using var w = new Utf8JsonWriter(output, new JsonWriterOptions { Indented = true, NewLine = "\n" }); // 261217Cl 変更前 (I51)
        var w = new Utf8JsonWriter(output, new JsonWriterOptions { Indented = true, NewLine = "\n" }); // 261217Cl 変更 (I51-D D294): 閉じるのは書き終えてから
        w.WriteStartObject();
        w.WriteString("format", Format);
        w.WriteNumber("formatVersion", FormatVersion);

        // 書き出し
        long? lastStep = layout.IncludesInitial ? 0 : null;
        foreach (var v in layout.Windows)
            if (v.Count > 0) lastStep = v[v.Count - 1].Step;
        w.WriteStartObject("export");
        w.WriteString("id", layout.ExportId.ToString("D"));
        w.WriteString("createdUtc", createdUtc.UtcDateTime.ToString("O", CultureInfo.InvariantCulture));
        Nullable(w, "snapshotNumber", source.SnapshotNumber);
        w.WriteBoolean("includesInitial", layout.IncludesInitial);
        w.WriteStartArray("selectedSegments");
        foreach (var s in layout.SelectedSegments) w.WriteStringValue(ExtxyzWriter.SegmentName(s));
        w.WriteEndArray();
        w.WriteNumber("frameCount", layout.FrameCount);
        Nullable(w, "lastStep", lastStep);
        w.WriteStartObject("extxyz");
        if (extxyzFileName is null) w.WriteNull("fileName");
        else w.WriteString("fileName", extxyzFileName);
        w.WriteNumber("rpVersion", ExtxyzWriter.FormatVersion);
        w.WriteNumber("bytes", extxyz.Bytes);
        w.WriteString("sha256", Convert.ToHexStringLower(extxyz.Sha256));
        //w.WriteString("species", layout.Species); // 261218Cl 変更前 (E4: ここから 2 行)
        //Number(w, "massU", layout.MassU);
        // 261218Cl 変更 (多元素化 E4): 種ごとの記号と質量 (模型の種の順。原子ごとの種は計画の格子から)
        w.WriteStartArray("species");
        foreach (var symbol in layout.Species) w.WriteStringValue(symbol);
        w.WriteEndArray();
        w.WriteStartArray("massesU");
        foreach (var mass in layout.MassesU) w.WriteNumberValue(mass); // 質量は LennardJonesScale が正で有限を保証
        w.WriteEndArray();
        w.WriteBoolean("massesWritten", layout.WritesMasses);
        w.WriteEndObject();
        w.WriteEndObject();

        // 実行
        w.WriteStartObject("run");
        w.WriteString("id", source.RunId.ToString("D"));
        Name(w, "sessionState", source.SessionState);
        Name(w, "sessionFailure", source.SessionFailure);
        Name(w, "phase", source.Phase);
        Name(w, "runFault", source.RunFault);
        Nullable(w, "completedStep", source.CompletedStep);
        Nullable(w, "lastObservedStep", source.LastObservedStep);
        Nullable(w, "throughStep", source.ThroughStep);
        Nullable(w, "heatRequestedAtStep", source.HeatRequestedAtStep);
        Nullable(w, "heatAppliedAtStep", source.HeatAppliedAtStep);
        w.WriteStartArray("commands");
        var commandCount = 0; // 261217Cl 追加 (I51-D D293)
        foreach (var c in source.Commands)
        {
            if ((++commandCount & 4095) == 0) cancellation.ThrowIfCancellationRequested(); // 261217Cl 追加 (I51-D D293): 操作の記録は数十万件になりうる
            w.WriteStartObject();
            w.WriteString("kind", c.Kind == ExperimentCommandKind.Heat ? "heat" : "extend");
            w.WriteNumber("atStep", c.AtStep);
            if (c.Kind == ExperimentCommandKind.Extend)
            {
                w.WriteString("segment", ExtxyzWriter.SegmentName(c.Segment!.Value));
                Nullable(w, "baseStep", c.BaseStep);
                Nullable(w, "oldEndStep", c.OldEndStep);
                Nullable(w, "newEndStep", c.NewEndStep);
            }
            w.WriteEndObject();
        }
        w.WriteEndArray();
        w.WriteEndObject();

        // 計画 (換算値が原本)
        var scale = plan.Scale;
        w.WriteStartObject("plan");
        w.WriteNumber("atomCount", plan.AtomCount);
        w.WriteNumber("cellsPerEdge", plan.CellsPerEdge);
        Number(w, "latticeConstantInSigma", plan.LatticeConstantInSigma);
        Number(w, "latticeConstantA", plan.LatticeConstantA);
        Number(w, "lowTemperature", plan.LowTemperature);
        Number(w, "lowTemperatureK", plan.LowTemperatureK);
        Number(w, "highTemperature", plan.HighTemperature);
        Number(w, "highTemperatureK", plan.HighTemperatureK);
        Number(w, "pressure", plan.Pressure);
        Number(w, "pressureEvPerA3", plan.PressureEvPerA3);
        Number(w, "timeStep", plan.TimeStep);
        Number(w, "timeStepFs", plan.TimeStepFs);
        Number(w, "thermostatTimeConstant", plan.ThermostatTimeConstant);
        Number(w, "barostatTimeConstant", plan.BarostatTimeConstant);
        Number(w, "compressibility", plan.Compressibility);
        Number(w, "cutoffInSigma", plan.CutoffInSigma);
        Number(w, "skinInSigma", plan.SkinInSigma);
        Number(w, "stopDistanceInSigma", plan.StopDistanceInSigma);
        Number(w, "maxDriftInSigma", plan.MaxDriftInSigma);
        w.WriteNumber("equilibrationSteps", plan.EquilibrationSteps);
        w.WriteNumber("statisticsSteps", plan.StatisticsSteps);
        w.WriteNumber("extensionSteps", plan.ExtensionSteps);
        // 261218Cl 追加 (多元素化 E4): 格子の種類・固溶体の B の割合・単位胞の原子数・種ごとの原子数
        w.WriteString("lattice", plan.Lattice.ToString());
        Number(w, "fractionB", plan.FractionB);
        w.WriteNumber("atomsPerCell", plan.AtomsPerCell);
        w.WriteStartArray("speciesCounts");
        foreach (var count in CubicLattice.SpeciesCounts(plan.Lattice, plan.AtomCount, plan.FractionB)) w.WriteNumberValue(count); // I78-D D556: 式で
        w.WriteEndArray();
        w.WriteEndObject();

        // 模型
        w.WriteStartObject("model");
        //w.WriteString("potential", "Lennard-Jones, single element"); // 261218Cl 変更前 (E4)
        w.WriteString("potential", "Lennard-Jones 12-6, cut at cutoffInSigma times the pair sigma"); // 261218Cl 変更 (多元素化 E4)
        w.WriteNumber("algorithmVersion", EnsembleStepper.AlgorithmVersion); // 261217Cl 追加 (I51-D D297・I51-P P249)
        w.WriteString("ensemble", "NPT"); // 261217Cl 追加 (I51-P P249)
        w.WriteString("initialVelocities", "Maxwell-Boltzmann at the low target temperature from random stream 0; center-of-mass velocity removed; not rescaled to the exact temperature"); // 261217Cl 追加 (I51-P P249)
        //Number(w, "sigmaA", scale.SigmaA); // 261218Cl 変更前 (E4: ここから 3 行)
        //Number(w, "epsilonEv", scale.EpsilonEv);
        //Number(w, "massU", scale.MassU);
        // 261218Cl 変更 (多元素化 E4): 種の配列 (記号は書き出しの記号)・異種の対の値と上書きの有無。単位の換算は種 A
        w.WriteStartArray("species");
        for (var k = 0; k < plan.Model.Count; k++)
        {
            var s = plan.Model.SpeciesAt(k).Scale;
            w.WriteStartObject();
            w.WriteString("symbol", layout.Species[k]);
            Number(w, "sigmaA", s.SigmaA);
            Number(w, "epsilonEv", s.EpsilonEv);
            Number(w, "massU", s.MassU);
            w.WriteEndObject();
        }
        w.WriteEndArray();
        if (plan.Model.Count == 1) w.WriteNull("unlikePair");
        else
        {
            var (sigmaAB, epsilonAB) = plan.Model.Pair(0, 1);
            w.WriteStartObject("unlikePair");
            w.WriteString("mixingRule", MixingRule);
            Number(w, "sigmaA", sigmaAB);
            Number(w, "epsilonEv", epsilonAB);
            w.WriteBoolean("sigmaOverridden", plan.Model.SigmaABOverrideA is not null);
            w.WriteBoolean("epsilonOverridden", plan.Model.EpsilonABOverrideEv is not null);
            w.WriteEndObject();
        }
        w.WriteBoolean("energyShiftedAtCutoff", true);
        w.WriteBoolean("forceShiftedAtCutoff", false);
        w.WriteBoolean("tailCorrection", false);
        //w.WriteString("lattice", "fcc; integer points (x, y, z) in units of a/2, each from 0 to 2n - 1, with an even coordinate sum; z fastest, then y, then x"); // 261218Cl 変更前 (E4)
        w.WriteString("lattice", plan.Lattice switch // 261218Cl 変更 (多元素化 E4)
        {
            LatticeKind.B2 => "B2 (CsCl); integer points (x, y, z) in units of a/2, each from 0 to 2n - 1, with x, y, z all even (A) or all odd (B); z fastest, then y, then x",
            var kind => "fcc; integer points (x, y, z) in units of a/2, each from 0 to 2n - 1, with an even coordinate sum; z fastest, then y, then x" + kind switch
            {
                LatticeKind.L12 => "; B where x, y, z are all even (cube corners), A elsewhere",
                LatticeKind.SolidSolution => "; round(fractionB N) points are B, chosen by a partial Fisher-Yates shuffle from random stream 7",
                _ => "",
            },
        });
        w.WriteString("atomIds", "1-based order of the lattice enumeration (extxyz id)");
        w.WriteBoolean("centerOfMassVelocityRemoved", true);
        w.WriteString("degreesOfFreedom", "3N - 3");
        w.WriteString("integrator", "velocity Verlet");
        w.WriteString("thermostat", "CSVR (canonical sampling through velocity rescaling)");
        w.WriteString("barostat", "isotropic stochastic cell rescaling (SCR)");
        w.WriteString("wrapping", "the integrator rewraps fractional coordinates only outside the band from -eta to 1 plus eta (eta = 4 rho plus 64 u, EnsembleStepper.WrapBand)");
        w.WriteEndObject();

        // 乱数
        w.WriteStartObject("random");
        w.WriteNumber("algorithmVersion", RandomStream.AlgorithmVersion);
        w.WriteString("generator", "xoshiro256** seeded by SplitMix64; stream n jumps n times; uniform from the top 52 bits; normal by Box-Muller, keeping the second value"); // 261217Cl 追加 (I51-P P249・I48-D D267)
        w.WriteString("seed", plan.Seed.ToString(CultureInfo.InvariantCulture));
        w.WriteStartArray("streams");
        //foreach (var (index, use) in ((int, string)[])[(RandomStreams.InitialVelocity, "initial velocities"), (RandomStreams.Thermostat, "thermostat"), (RandomStreams.Barostat, "barostat")]) // 261218Cl 変更前 (E4)
        foreach (var (index, use) in ((int, string)[])[(RandomStreams.InitialVelocity, "initial velocities"), (RandomStreams.Thermostat, "thermostat"), (RandomStreams.Barostat, "barostat"),
            .. plan.Lattice == LatticeKind.SolidSolution ? ((int, string)[])[(RandomStreams.Arrangement, "arrangement of the solid solution")] : []]) // 261218Cl 変更 (多元素化 E4)
        {
            w.WriteStartObject();
            w.WriteNumber("index", index);
            w.WriteString("use", use);
            w.WriteEndObject();
        }
        w.WriteEndArray();
        w.WriteEndObject();

        // 定数
        w.WriteStartObject("constants");
        w.WriteString("codata", PhysicalConstants.CodataEdition);
        Number(w, "boltzmannEvPerK", PhysicalConstants.BoltzmannEvPerK);
        Number(w, "atomicMassKg", PhysicalConstants.AtomicMassKg);
        Number(w, "electronVoltJ", PhysicalConstants.ElectronVoltJ);
        Number(w, "massVelocityToEv", PhysicalConstants.MassVelocityToEv);
        Number(w, "evPerA3ToGPa", PhysicalConstants.EvPerA3ToGPa);
        w.WriteEndObject();

        // 観測の条件 (対は交換の ID = 添字 + 1)
        w.WriteStartObject("observation");
        w.WriteNumber("version", IntervalResult.CurrentObservationVersion);
        w.WriteNumber("statisticsVersion", IntervalResult.CurrentStatisticsVersion);
        w.WriteNumber("thermodynamicStride", observation.ThermodynamicStride);
        w.WriteNumber("structuralStride", observation.StructuralStride);
        w.WriteNumber("configurationStride", observation.ConfigurationStride);
        w.WriteNumber("configurationBudgetBytes", observation.ConfigurationBudgetBytes);
        w.WriteNumber("configurationFramesPerSegment", observation.ConfigurationFramesPerSegment);
        w.WriteStartArray("pairIds");
        w.WriteNumberValue(observation.PairA + 1L);
        w.WriteNumberValue(observation.PairB + 1L);
        w.WriteEndArray();
        w.WriteEndObject();

        // 区間の窓 (捕捉した全部。フレームの番号は書いた順)
        var (thermodynamic, structural) = (source.Thermodynamic, source.Structural);
        long frame = layout.IncludesInitial ? 1 : 0;
        w.WriteStartArray("segments");
        foreach (var v in source.Configurations)
        {
            var selected = layout.SelectedSegments.Contains(v.Segment);
            var written = selected ? v.Count : 0;
            var lattice = new CompensatedSum();
            long thermodynamicCount = 0, structuralCount = 0;
            for (long i = 0; i < thermodynamic.Count; i++)
                if (thermodynamic[i] is var t && t.Segment == v.Segment && t.SegmentBaseStep == v.BaseStep && t.Sample.Step <= v.ThroughStep)
                {
                    lattice.Add(t.Sample.LatticeConstantA);
                    thermodynamicCount++;
                }
            for (long i = 0; i < structural.Count; i++)
                if (structural[i] is var s && s.Segment == v.Segment && s.SegmentBaseStep == v.BaseStep && s.Sample.Step <= v.ThroughStep)
                    structuralCount++;
            w.WriteStartObject();
            w.WriteString("name", ExtxyzWriter.SegmentName(v.Segment));
            w.WriteBoolean("selected", selected);
            w.WriteNumber("baseStep", v.BaseStep);
            w.WriteNumber("throughStep", v.ThroughStep);
            w.WriteNumber("generation", v.Generation);
            w.WriteNumber("initialStride", v.InitialStride);
            w.WriteNumber("effectiveStride", v.EffectiveStride);
            w.WriteNumber("retained", v.Count);
            w.WriteNumber("written", written);
            Nullable(w, "firstFrame", written > 0 ? frame : null);
            Nullable(w, "lastFrame", written > 0 ? frame + written - 1 : null);
            Nullable(w, "firstStep", written > 0 ? v[0].Step : null);
            Nullable(w, "lastStep", written > 0 ? v[written - 1].Step : null);
            w.WriteNumber("thermodynamicSamples", thermodynamicCount);
            w.WriteNumber("structuralSamples", structuralCount);
            if (thermodynamicCount > 0) Number(w, "meanLatticeConstantA", lattice.Value / thermodynamicCount);
            else w.WriteNull("meanLatticeConstantA");
            w.WriteEndObject();
            frame += written;
        }
        w.WriteEndArray();
        if (frame != layout.FrameCount) throw new InvalidOperationException($"The windows hold {frame} frames, but the layout has {layout.FrameCount}.");

        // 発行済みの結果の要約 (上限より先の結果に印。背景実行の転記の失敗の後。I48-D D257 の反例 2)
        var captureThrough = source.ThroughStep ?? 0;
        w.WriteStartArray("results");
        foreach (var r in source.CompletedResults)
        {
            w.WriteStartObject();
            w.WriteString("segment", ExtxyzWriter.SegmentName(r.Segment));
            w.WriteNumber("baseStep", r.BaseStep);
            w.WriteNumber("throughStep", r.ThroughStep);
            w.WriteNumber("endStep", r.EndStep);
            w.WriteBoolean("complete", r.IsComplete);
            Nullable(w, "version", r.Version);
            w.WriteNumber("observationVersion", r.ObservationVersion);
            w.WriteNumber("statisticsVersion", r.StatisticsVersion);
            w.WriteNumber("thermodynamicSamples", r.ThermodynamicSamples);
            w.WriteNumber("structuralSamples", r.StructuralSamples);
            w.WriteBoolean("beyondCapture", r.ThroughStep > captureThrough);
            w.WriteEndObject();
        }
        w.WriteEndArray();
        w.WriteBoolean("statisticsIncluded", false);
        w.WriteBoolean("restartable", false);

        // 実行環境
        w.WriteStartObject("environment");
        w.WriteString("runtime", RuntimeInformation.FrameworkDescription);
        w.WriteString("architecture", RuntimeInformation.ProcessArchitecture.ToString());
        w.WriteEndObject();

        w.WriteEndObject();
        cancellation.ThrowIfCancellationRequested(); // 261217Cl 追加 (I51-D D293)
        w.Flush();
        //return w.BytesCommitted; // 261217Cl 変更前 (I51)
        var committed = w.BytesCommitted; // 261217Cl 変更 (I51-D D294)
        w.Dispose();
        return committed;
    }

    static void Number(Utf8JsonWriter w, string name, double value)
    {
        if (!double.IsFinite(value)) throw new InvalidOperationException($"The manifest value {name} is non-finite ({value}).");
        w.WriteNumber(name, value);
    }

    static void Nullable(Utf8JsonWriter w, string name, long? value)
    {
        if (value is { } v) w.WriteNumber(name, v);
        else w.WriteNull(name);
    }

    static void Name<T>(Utf8JsonWriter w, string name, T? value) where T : struct, Enum
    {
        if (value is { } v) w.WriteString(name, v.ToString());
        else w.WriteNull(name);
    }
}

/// <summary>261217Cl 追加 (A2a-2、codex2 I48-P P233・I48-D D263): 付属 JSON を読み、照合に使う値を検査して返す。上限 (既定 16 MiB) を超える入力・JSON の誤り・重複したキー・
/// 形式の名前の違い・必要な項目の欠け・型の違い・内部の不整合 (区間の順・選んだ区間・書いた件数と総数・フレームの番号の連続・最初と最後の歩と実効の間隔) は
/// <see cref="TrajectoryManifestException"/>、形式の版の違いは NotSupportedException (未対応と明示する)。照合に使わない項目 (来歴の記録) の中身と、知らない項目は検査しない</summary>
internal static class TrajectoryManifestReader
{
    /// <summary>261217Cl 追加: 読む JSON の大きさの上限。通常は数 KB。
    /// 261217Cl 変更 (I51-D D293・I51-P P252): 「操作の記録が多くても 1 MiB に届かない」は誤り。受理した延長 1 件は約 180 バイトで、10 万件で 18 MB になり超える
    /// (超えれば ExceedsLimit。照合には上限を渡せる)</summary>
    public const int DefaultMaxBytes = 1 << 24;

    /// <summary>261217Cl 追加: input の終わりまで読む (input は閉じない)。
    /// 261217Cl 変更 (I51、codex2 I51-D D289〜D293・I51-P P246〜P248・P251・P252): 上限の超過は ExceedsLimit、取り消しは塊ごと、UTF-8 と Unicode (キーと未知の項目も)、
    /// v1 の必須の節 (model・random・constants・observation・plan・run・results)、定数はこの版と同じ (違えば NotSupportedException)、
    /// 模型と計画の換算値から計画と観測の条件を組み直して (検査はそれぞれのコンストラクタ) 物理値・原子数・1 区間の上限 K をビットで照合、
    /// 質量は model と同じで、質量の列を省くのは Ar の尺度の Ar だけ (書き手の条件)、実行の歩の順、
    /// 窓は捕捉の上限の中で重ならず、初めの間隔 = 配置の間隔・実効 = 初め·2^世代・保持 = ⌊(終わり − b)/実効⌋ ≤ K で世代は最小 (ConfigurationLog の不変条件)、
    /// 書いた窓の最初の歩は b + 実効 (歩の積和は Int128)、標本数は非負で熱力学 0 件と ā の null が同値 (ā は正)、export.lastStep は最後に書いた歩</summary>
    public static TrajectoryManifest Read(Stream input, int maxBytes = DefaultMaxBytes, CancellationToken cancellation = default)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentOutOfRangeException.ThrowIfLessThan(maxBytes, 1);
        var bytes = new MemoryStream();
        var chunk = new byte[1 << 16];
        while (true)
        {
            cancellation.ThrowIfCancellationRequested();
            var read = input.Read(chunk, 0, chunk.Length);
            if (read == 0) break;
            if (bytes.Length + read > maxBytes) throw new TrajectoryManifestException($"The manifest is longer than {maxBytes} bytes.", exceedsLimit: true);
            bytes.Write(chunk, 0, read);
        }
        var text = bytes.GetBuffer().AsMemory(0, (int)bytes.Length);
        if (!Utf8.IsValid(text.Span)) throw new TrajectoryManifestException("The manifest is not valid UTF-8.");
        JsonDocument document;
        try
        {
            document = JsonDocument.Parse(text, new JsonDocumentOptions { MaxDepth = 8, AllowDuplicateProperties = false });
        }
        catch (InvalidOperationException e)
        {
            // 261217Cl 追加 (I51-D D292): 重複キーの検査はキーを復号するので、孤立したサロゲートのキーは解析の段で落ちる
            throw new TrajectoryManifestException($"The manifest is not valid Unicode: {e.Message}");
        }
        catch (JsonException e)
        {
            throw new TrajectoryManifestException($"The manifest is not valid JSON: {e.Message}");
        }
        using (document)
        {
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object) throw new TrajectoryManifestException("The manifest is not a JSON object.");
            CheckStrings(root);
            if (Text(root, "format") != TrajectoryManifestWriter.Format) throw new TrajectoryManifestException($"The manifest is not a {TrajectoryManifestWriter.Format} manifest.");
            var version = Long(root, "formatVersion");
            if (version != TrajectoryManifestWriter.FormatVersion)
                throw new NotSupportedException($"Manifest format version {version} is not supported (this version reads {TrajectoryManifestWriter.FormatVersion}).");
            var (model, random, constants, observationNode, planNode, run) = (Object(root, "model"), Object(root, "random"), Object(root, "constants"),
                Object(root, "observation"), Object(root, "plan"), Object(root, "run"));
            //foreach (var e in Array(root, "results")) // 261219Cl 変更前
            //    if (e.ValueKind != JsonValueKind.Object) throw new TrajectoryManifestException("A result of the manifest is not an object.");
            var results = new List<TrajectoryManifestResult>(); // 261219Cl 変更 (A3a、I84-D D594): 要約を読んで検査する
            foreach (var e in Array(root, "results"))
            {
                if (e.ValueKind != JsonValueKind.Object) throw new TrajectoryManifestException("A result of the manifest is not an object.");
                var summary = new TrajectoryManifestResult(Segment(Property(e, "segment"), "results.segment"), Long(e, "baseStep"), Long(e, "throughStep"), Long(e, "endStep"),
                    Bool(e, "complete"), NullableLong(e, "version"), Bool(e, "beyondCapture"));
                if (summary.BaseStep < 0 || summary.ThroughStep < summary.BaseStep || summary.EndStep < summary.ThroughStep || summary.Complete != (summary.ThroughStep == summary.EndStep) || summary.Version is <= 0
                    || summary.Complete != summary.Version.HasValue)
                    throw new TrajectoryManifestException($"A result of segment {ExtxyzWriter.SegmentName(summary.Segment)} has base {summary.BaseStep}, through {summary.ThroughStep}, end {summary.EndStep}, "
                        + $"complete {summary.Complete} and version {summary.Version?.ToString(CultureInfo.InvariantCulture) ?? "none"}.");
                results.Add(summary);
            }

            // 定数・算法の版・乱数の種
            if (Text(constants, "codata") != PhysicalConstants.CodataEdition)
                throw new NotSupportedException($"The manifest was written with the constants of {Text(constants, "codata")}; this version uses {PhysicalConstants.CodataEdition}.");
            foreach (var (name, value) in ((string, double)[])[("boltzmannEvPerK", PhysicalConstants.BoltzmannEvPerK), ("atomicMassKg", PhysicalConstants.AtomicMassKg),
                ("electronVoltJ", PhysicalConstants.ElectronVoltJ), ("massVelocityToEv", PhysicalConstants.MassVelocityToEv), ("evPerA3ToGPa", PhysicalConstants.EvPerA3ToGPa)])
                if (!SameBits(Double(constants, name), value)) throw new NotSupportedException($"The manifest was written with other physical constants (constants.{name}).");
            if (Long(model, "algorithmVersion") < 1 || Long(random, "algorithmVersion") < 1)
                throw new TrajectoryManifestException("model.algorithmVersion and random.algorithmVersion must be positive.");
            var seedText = Text(random, "seed");
            if (!ulong.TryParse(seedText, NumberStyles.None, CultureInfo.InvariantCulture, out var seed) || seed.ToString(CultureInfo.InvariantCulture) != seedText)
                throw new TrajectoryManifestException($"random.seed '{seedText}' is not a decimal 64-bit unsigned integer.");

            // 計画と観測の条件: 模型と換算値から組み直し、記録した物理値・原子数・1 区間の上限 K とビットで照合する (I51-P P247)
            StandardHeatingPlan plan;
            ObservationPlan observation;
            try
            {
                //var scale = new LennardJonesScale(Double(model, "sigmaA"), Double(model, "epsilonEv"), Double(model, "massU")); // 261218Cl 変更前 (E4)
                // 261218Cl 変更 (多元素化 E4): 種の配列と異種の対から模型を組み直し、記録した対の値とビットで照合する
                _ = Array(model, "species");
                if (Property(model, "species").GetArrayLength() is < 1 or > 2) throw new TrajectoryManifestException("model.species is not one or two objects."); // I78-D D559: 写す前に長さを
                JsonElement[] speciesNodes = [.. Array(model, "species")];
                if (speciesNodes.Any(e => e.ValueKind != JsonValueKind.Object))
                    throw new TrajectoryManifestException("model.species is not one or two objects.");
                var parts = speciesNodes.Select(e => new LjSpecies(Text(e, "symbol"), new LennardJonesScale(Double(e, "sigmaA"), Double(e, "epsilonEv"), Double(e, "massU")))).ToArray();
                var unlike = Property(model, "unlikePair");
                LjModel lj;
                if (parts.Length == 1)
                {
                    if (unlike.ValueKind != JsonValueKind.Null) throw new TrajectoryManifestException("model.unlikePair of a single element is not null.");
                    lj = new LjModel(parts[0]);
                }
                else
                {
                    if (unlike.ValueKind != JsonValueKind.Object) throw new TrajectoryManifestException("model.unlikePair is not an object.");
                    if (Text(unlike, "mixingRule") != TrajectoryManifestWriter.MixingRule) throw new TrajectoryManifestException("model.unlikePair.mixingRule is not the rule of this version."); // I78-D
                    var (sigmaAB, epsilonAB) = (Double(unlike, "sigmaA"), Double(unlike, "epsilonEv"));
                    lj = new LjModel(parts[0], parts[1], Bool(unlike, "sigmaOverridden") ? sigmaAB : null, Bool(unlike, "epsilonOverridden") ? epsilonAB : null);
                    if (!SameBits(lj.Pair(0, 1).SigmaA, sigmaAB) || !SameBits(lj.Pair(0, 1).EpsilonEv, epsilonAB))
                        throw new TrajectoryManifestException("model.unlikePair does not follow from the species and the mixing rule.");
                }
                var latticeName = Text(planNode, "lattice");
                if (!Enum.TryParse<LatticeKind>(latticeName, out var latticeKind) || latticeKind.ToString() != latticeName)
                    throw new TrajectoryManifestException($"plan.lattice '{latticeName}' is not a lattice kind.");
                //plan = new StandardHeatingPlan(scale, Int(planNode, "cellsPerEdge"), // 261218Cl 変更前 (E4)
                plan = new StandardHeatingPlan(null, Int(planNode, "cellsPerEdge"), Double(planNode, "latticeConstantInSigma"), Double(planNode, "lowTemperature"),
                    Double(planNode, "highTemperature"), Double(planNode, "pressure"), Double(planNode, "timeStep"), Double(planNode, "thermostatTimeConstant"),
                    Double(planNode, "barostatTimeConstant"), Double(planNode, "compressibility"), Double(planNode, "cutoffInSigma"), Double(planNode, "skinInSigma"),
                    Double(planNode, "stopDistanceInSigma"), Double(planNode, "maxDriftInSigma"), seed, Long(planNode, "equilibrationSteps"), Long(planNode, "statisticsSteps"),
                    Long(planNode, "extensionSteps"), lj, latticeKind, Double(planNode, "fractionB")); // 261218Cl 変更 (E4): 模型・格子・x
                //long[] pair = [.. Array(observationNode, "pairIds").Select(e => e.ValueKind == JsonValueKind.Number && e.TryGetInt64(out var id) ? id : 0)]; // 261217Cl 変更前 (I52)
                // 261217Cl 変更 (I52-D D303): 要素数を先に確かめる (長い配列を写さない)
                _ = Array(observationNode, "pairIds");
                var ids = Property(observationNode, "pairIds");
                long[] pair = ids.GetArrayLength() == 2 ? [Id(ids[0]), Id(ids[1])] : [];
                if (pair.Length != 2 || pair.Any(id => id < 1 || id > plan.AtomCount))
                    throw new TrajectoryManifestException($"observation.pairIds is not two atom IDs from 1 to {plan.AtomCount}.");
                observation = new ObservationPlan(plan.CellsPerEdge, Int(observationNode, "thermodynamicStride"), Int(observationNode, "structuralStride"), (int)pair[0] - 1,
                    (int)pair[1] - 1, Int(observationNode, "configurationStride"), Long(observationNode, "configurationBudgetBytes"), plan.AtomsPerCell); // 261218Cl 変更 (E4): atomsPerCell
            }
            catch (Exception e) when (e is ArgumentException or OverflowException)
            {
                throw new TrajectoryManifestException($"The plan of the manifest is not a valid plan: {e.Message}");
            }
            // 261217Cl 追加 (I52-D D300・I52-P P256): 配置の間隔 0 (配置を保持しない) の書き出しは無い (歩 0 も保持しない)。0 での割り算の前に拒む
            if (observation.ConfigurationStride == 0) throw new TrajectoryManifestException("observation.configurationStride is 0; an export keeps configurations at a positive stride.");
            var atoms = Long(planNode, "atomCount");
            //if (atoms != plan.AtomCount) throw new TrajectoryManifestException($"plan.atomCount {atoms} is not 4 nc^3 = {plan.AtomCount}."); // 261218Cl 変更前 (E4)
            if (atoms != plan.AtomCount) throw new TrajectoryManifestException($"plan.atomCount {atoms} is not {plan.AtomsPerCell} nc^3 = {plan.AtomCount}.");
            // 261218Cl 追加 (多元素化 E4): 単位胞の原子数と種ごとの原子数も計画から
            if (Long(planNode, "atomsPerCell") != plan.AtomsPerCell) throw new TrajectoryManifestException($"plan.atomsPerCell is not {plan.AtomsPerCell} for the {plan.Lattice} lattice.");
            //var builtSpecies = plan.Build().Species; // 261218Cl 変更前 (I78-D D556: 原子数の上限の検査の前に配置を作っていた。式で)
            var expectedCounts = CubicLattice.SpeciesCounts(plan.Lattice, plan.AtomCount, plan.FractionB);
            _ = Array(planNode, "speciesCounts");
            var counts = Property(planNode, "speciesCounts");
            if (counts.GetArrayLength() != expectedCounts.Length || Enumerable.Range(0, expectedCounts.Length).Any(k => Id(counts[k]) != expectedCounts[k]))
                throw new TrajectoryManifestException("plan.speciesCounts does not follow from the lattice and the fraction.");
            foreach (var (name, value) in ((string, double)[])[("latticeConstantA", plan.LatticeConstantA), ("lowTemperatureK", plan.LowTemperatureK),
                ("highTemperatureK", plan.HighTemperatureK), ("pressureEvPerA3", plan.PressureEvPerA3), ("timeStepFs", plan.TimeStepFs)])
                if (!SameBits(Double(planNode, name), value)) throw new TrajectoryManifestException($"plan.{name} does not follow from the reduced plan and the model.");
            if (Long(observationNode, "configurationFramesPerSegment") != observation.ConfigurationFramesPerSegment)
                throw new TrajectoryManifestException($"observation.configurationFramesPerSegment is not the {observation.ConfigurationFramesPerSegment} frames of the budget.");

            // 書き出し (質量は model と同じ。質量の列を省くのは Ar の尺度の Ar だけ。I51-D D289・I51-P P246)
            var export = Object(root, "export");
            var extxyz = Object(export, "extxyz");
            if (Long(extxyz, "rpVersion") != ExtxyzWriter.FormatVersion) throw new TrajectoryManifestException($"export.extxyz.rpVersion is not {ExtxyzWriter.FormatVersion}.");
            var created = Text(export, "createdUtc");
            if (!DateTime.TryParseExact(created, "O", CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var createdUtc) || createdUtc.Kind != DateTimeKind.Utc
                || createdUtc.ToString("O", CultureInfo.InvariantCulture) != created)
                throw new TrajectoryManifestException($"export.createdUtc '{created}' is not a UTC time in the round-trip format.");
            var sha = Text(extxyz, "sha256");
            if (sha.Length != 2 * SHA256.HashSizeInBytes || sha.Any(c => !char.IsAsciiHexDigitLower(c) && !char.IsAsciiDigit(c)))
                throw new TrajectoryManifestException("export.extxyz.sha256 is not 64 lowercase hexadecimal digits.");
            var fileName = Property(extxyz, "fileName").ValueKind == JsonValueKind.Null ? null : Text(extxyz, "fileName");
            //var species = Text(extxyz, "species"); // 261218Cl 変更前 (E4: ここから 8 行)
            //if (!ElementSymbols.TryCanonical(species, out var canonical) || canonical != species)
            //    throw new TrajectoryManifestException($"export.extxyz.species '{species}' is not an element symbol.");
            //var massU = Double(extxyz, "massU");
            //if (!SameBits(massU, plan.Scale.MassU)) throw new TrajectoryManifestException("export.extxyz.massU is not model.massU.");
            //var massesWritten = Bool(extxyz, "massesWritten");
            //if (massesWritten == (species == "Ar" && plan.Scale == LennardJonesScale.Argon))
            //    throw new TrajectoryManifestException($"export.extxyz.massesWritten is {massesWritten}; the mass column is left out exactly for Ar on the argon scale.");
            // 261218Cl 変更 (多元素化 E4): 種ごとの記号と質量は模型と同じ (記号は LjSpecies が検査済み)。質量の列を省くのは単元素の Ar の尺度の Ar だけ
            _ = Array(extxyz, "species");
            if (Property(extxyz, "species").GetArrayLength() != plan.Model.Count) // I78-D D559: 写す前に長さを
                throw new TrajectoryManifestException("export.extxyz.species are not the symbols of model.species.");
            JsonElement[] speciesArray = [.. Array(extxyz, "species")];
            var species = new string[speciesArray.Length];
            for (var k = 0; k < species.Length; k++)
            {
                species[k] = speciesArray[k].ValueKind == JsonValueKind.String ? speciesArray[k].GetString()! : "";
                if (!ElementSymbols.TryCanonical(species[k], out var canonical) || canonical != species[k])
                    throw new TrajectoryManifestException($"export.extxyz.species '{species[k]}' is not an element symbol.");
            }
            if (!species.SequenceEqual(Enumerable.Range(0, plan.Model.Count).Select(k => plan.Model.SpeciesAt(k).Symbol)))
                throw new TrajectoryManifestException("export.extxyz.species are not the symbols of model.species.");
            _ = Array(extxyz, "massesU");
            if (Property(extxyz, "massesU").GetArrayLength() != plan.Model.Count) // I78-D D559
                throw new TrajectoryManifestException("export.extxyz.massesU are not the masses of model.species.");
            JsonElement[] massArray = [.. Array(extxyz, "massesU")];
            var massesU = new double[massArray.Length];
            for (var k = 0; k < massesU.Length; k++) massesU[k] = massArray[k].ValueKind == JsonValueKind.Number ? massArray[k].GetDouble() : double.NaN;
            if (massesU.Length != plan.Model.Count || Enumerable.Range(0, massesU.Length).Any(k => !SameBits(massesU[k], plan.Model.SpeciesAt(k).Scale.MassU)))
                throw new TrajectoryManifestException("export.extxyz.massesU are not the masses of model.species.");
            var massesWritten = Bool(extxyz, "massesWritten");
            if (massesWritten == (plan.Model.Count == 1 && species[0] == "Ar" && plan.Scale == LennardJonesScale.Argon))
                throw new TrajectoryManifestException($"export.extxyz.massesWritten is {massesWritten}; the mass column is left out exactly for a single element Ar on the argon scale.");
            var selected = new List<RunSegment>();
            foreach (var e in Array(export, "selectedSegments"))
            {
                var s = Segment(e, "export.selectedSegments");
                if (selected.Count > 0 && s <= selected[^1]) throw new TrajectoryManifestException("export.selectedSegments are not in the segment order without repetition.");
                selected.Add(s);
            }
            var includesInitial = Bool(export, "includesInitial");
            var frameCount = Long(export, "frameCount");

            // 実行の歩 (捕捉の上限 ≤ 観測 ≤ 完成。TrajectoryExportSource と同じ)
            var (completed, observed, through) = (NullableLong(run, "completedStep"), NullableLong(run, "lastObservedStep"), NullableLong(run, "throughStep"));
            //if (completed < 0 || through < 0 || through is { } t && !(observed >= t) || observed is { } o && !(completed >= o)) // 261217Cl 変更前 (I52)
            if (completed < 0 || observed < 0 || through < 0 || through is { } t && !(observed >= t) || observed is { } o && !(completed >= o)) // 261217Cl 変更 (I52-D D301・I52-P P258)
                throw new TrajectoryManifestException($"run.completedStep {completed}, lastObservedStep {observed} and throughStep {through} are out of order.");
            // 261218Cl 追加 (V3b): 実行の状態・相 (名前は列挙の名前そのまま、null 可) と加熱の要求・確定の歩 (要求 ≤ 確定 ≤ 完成。確定は要求の後だけ)
            var sessionState = NullableName<SessionState>(run, "sessionState");
            var phase = NullableName<HeatingPhase>(run, "phase");
            var (heatRequested, heatApplied) = (NullableLong(run, "heatRequestedAtStep"), NullableLong(run, "heatAppliedAtStep"));
            if (heatRequested < 0 || heatRequested > completed || heatApplied is { } applied && !(heatRequested <= applied && applied <= completed))
                throw new TrajectoryManifestException($"run.heatRequestedAtStep {heatRequested} and heatAppliedAtStep {heatApplied} are out of order with completedStep {completed}.");

            // 区間の窓: 区間の順に 1 回ずつ、捕捉の上限の中で重ならず、件数は歩だけで決まり (ConfigurationLog の不変条件)、選んだ区間なら全部を書き、
            // フレームの番号は歩 0 の後から続く (I51-D D290・D291・I51-P P248)
            var segments = new List<TrajectoryManifestSegment>();
            long frame = includesInitial ? 1 : 0;
            long? lastStep = includesInitial ? 0 : null;
            var previousThrough = 0L;
            var previousBase = -1L; // 261217Cl 追加 (I52-D D301): b は前の窓の b より真に大きい (TrajectoryExportSource と同じ)
            var capacity = observation.ConfigurationFramesPerSegment;
            foreach (var e in Array(root, "segments"))
            {
                if (e.ValueKind != JsonValueKind.Object) throw new TrajectoryManifestException("A segment of the manifest is not an object.");
                var segment = Segment(Property(e, "name"), "segments.name");
                if (segments.Count > 0 && segment <= segments[^1].Segment) throw new TrajectoryManifestException("The segments are not in the segment order without repetition.");
                var x = new TrajectoryManifestSegment(segment, Bool(e, "selected"), Long(e, "baseStep"), Long(e, "throughStep"), Int(e, "generation"), Long(e, "initialStride"),
                    Long(e, "effectiveStride"), Int(e, "retained"), Int(e, "written"), NullableLong(e, "firstFrame"), NullableLong(e, "lastFrame"), NullableLong(e, "firstStep"),
                    NullableLong(e, "lastStep"), Long(e, "thermodynamicSamples"), Long(e, "structuralSamples"), NullableDouble(e, "meanLatticeConstantA"));
                var name = ExtxyzWriter.SegmentName(segment);
                if (x.Selected != selected.Contains(segment)) throw new TrajectoryManifestException($"Segment {name} is selected in one place and not in the other.");
                if (x.Retained < 0 || x.Written != (x.Selected ? x.Retained : 0)) throw new TrajectoryManifestException($"Segment {name} writes {x.Written} of {x.Retained} frames.");
                var stride = (Int128)x.InitialStride << Math.Clamp(x.Generation, 0, 62);
                //if (x.BaseStep < previousThrough || through is not { } limit || x.BaseStep >= limit || x.ThroughStep < x.BaseStep || x.ThroughStep > limit // 261217Cl 変更前 (I52)
                if (x.BaseStep < previousThrough || x.BaseStep <= previousBase || through is not { } limit || x.BaseStep >= limit || x.ThroughStep < x.BaseStep || x.ThroughStep > limit
                    || x.InitialStride != observation.ConfigurationStride || x.Generation is < 0 or > 62 || x.EffectiveStride != stride)
                    throw new TrajectoryManifestException($"Segment {name} has base {x.BaseStep}, through {x.ThroughStep} and strides {x.InitialStride}, {x.EffectiveStride} at generation {x.Generation} "
                        + $"(configuration stride {observation.ConfigurationStride}, previous window from {previousBase} through {previousThrough}, "
                        + $"capture limit {through?.ToString(CultureInfo.InvariantCulture) ?? "none"}).");
                var span = (Int128)x.ThroughStep - x.BaseStep;
                if (x.Retained != span / stride || x.Retained > capacity || x.Generation > 0 && span / (stride / 2) <= capacity)
                    throw new TrajectoryManifestException($"Segment {name} keeps {x.Retained} frames; from base {x.BaseStep} through {x.ThroughStep} at stride {x.EffectiveStride} "
                        + $"the window holds {span / stride}, at most {capacity} at the smallest generation.");
                if (x.Written == 0)
                {
                    if (x.FirstFrame is not null || x.LastFrame is not null || x.FirstStep is not null || x.LastStep is not null)
                        throw new TrajectoryManifestException($"Segment {name} writes no frame but gives frame numbers or steps.");
                }
                else if (x.FirstFrame != frame || x.LastFrame != frame + x.Written - 1 || x.FirstStep is not { } first || first != x.BaseStep + stride
                    || x.LastStep is not { } last || last != x.BaseStep + x.Written * stride)
                    throw new TrajectoryManifestException($"Segment {name} does not give {x.Written} consecutive frames from frame {frame} at stride {x.EffectiveStride}.");
                //if (x.ThermodynamicSamples < 0 || x.StructuralSamples < 0 || (x.ThermodynamicSamples == 0) != (x.MeanLatticeConstantA is null) || x.MeanLatticeConstantA <= 0) // 261217Cl 変更前 (I52)
                // 261217Cl 変更 (I52-D D302・I52-P P257): 標本は区間内の番号 k (1 ≤ k ≤ 終わり − b) が観測の間隔の倍数の歩 (HeatingObserver) なので、件数は ⌊(終わり − b)/間隔⌋
                var (thermodynamicSamples, structuralSamples) = (span / observation.ThermodynamicStride, span / observation.StructuralStride);
                if (x.ThermodynamicSamples != thermodynamicSamples || x.StructuralSamples != structuralSamples
                    || (x.ThermodynamicSamples == 0) != (x.MeanLatticeConstantA is null) || x.MeanLatticeConstantA <= 0)
                    throw new TrajectoryManifestException($"Segment {name} has {x.ThermodynamicSamples} thermodynamic and {x.StructuralSamples} structural samples "
                        + $"with the mean lattice constant {x.MeanLatticeConstantA?.ToString("R", CultureInfo.InvariantCulture) ?? "null"}; "
                        + $"the window holds {thermodynamicSamples} and {structuralSamples} at strides {observation.ThermodynamicStride} and {observation.StructuralStride}.");
                if (x.Written > 0) lastStep = x.LastStep;
                previousThrough = x.ThroughStep;
                previousBase = x.BaseStep; // 261217Cl 追加 (I52-D D301)
                frame += x.Written;
                segments.Add(x);
            }
            if (frame != frameCount || frameCount < 1) throw new TrajectoryManifestException($"export.frameCount {frameCount} is not the {frame} frames of the segments.");
            // 261218Cl 追加 (I70-D D479): 加熱の歩と区間の照合 (MdRunCore.Heat: 要求は AwaitingHeating の歩 n で高温の平衡化の b = n、確定は次の歩の成功で n + 1)。
            // 確定は要求の次の歩だけ。高温の窓 (選ばなかった窓も) は確定の後だけあり、高温の平衡化の b は要求の歩・高温の窓は要求の歩から。低温の窓は要求の歩までで終わる
            if (heatApplied is { } a && (heatRequested is not { } r || (Int128)r + 1 != a))
                throw new TrajectoryManifestException($"run.heatAppliedAtStep {a} is not the step after heatRequestedAtStep {heatRequested?.ToString(CultureInfo.InvariantCulture) ?? "null"}.");
            foreach (var x in segments)
            {
                var high = x.Segment is RunSegment.HighEquilibration or RunSegment.HighStatistics;
                if (high ? heatApplied is null || x.BaseStep < heatRequested || x.Segment == RunSegment.HighEquilibration && x.BaseStep != heatRequested
                         : heatRequested is { } requested && x.ThroughStep > requested)
                    throw new TrajectoryManifestException($"Segment {ExtxyzWriter.SegmentName(x.Segment)} from base {x.BaseStep} through {x.ThroughStep} is on the wrong side of the heating "
                        + $"(requested at step {heatRequested?.ToString(CultureInfo.InvariantCulture) ?? "null"}, applied at step {heatApplied?.ToString(CultureInfo.InvariantCulture) ?? "null"}).");
            }
            if (NullableLong(export, "lastStep") != lastStep)
                throw new TrajectoryManifestException($"export.lastStep is not the last written step {lastStep?.ToString(CultureInfo.InvariantCulture) ?? "null"}.");
            // 261219Cl 追加 (A3a、I85-D D610): 結果の要約を捕捉の上限・観測の上限と照合する。同じ区間と b では版が上がり、終わりは戻らない
            // (HeatingExperiment.Publish は結果を発行の順に足し、同じ区間と b の次の版は前の版 + 1)。
            // 261219Cl 追加 (I86-D D624): 捕捉の内の結果は同じ区間と b の窓 (選ばなかった窓も) を持ち、窓の終わりを越えない。D625: 同じ終わりの再発行は無い
            var latest = new Dictionary<(RunSegment, long), TrajectoryManifestResult>();
            foreach (var x in results)
            {
                var name = ExtxyzWriter.SegmentName(x.Segment);
                if (x.BeyondCapture != (x.ThroughStep > (through ?? 0)) || observed is not { } o2 || x.ThroughStep > o2)
                    throw new TrajectoryManifestException($"A result of segment {name} through {x.ThroughStep} is marked beyondCapture {x.BeyondCapture} "
                        + $"(capture limit {through?.ToString(CultureInfo.InvariantCulture) ?? "none"}, last observed step {observed?.ToString(CultureInfo.InvariantCulture) ?? "none"}).");
                if (!x.BeyondCapture && !segments.Exists(w => w.Segment == x.Segment && w.BaseStep == x.BaseStep && x.ThroughStep <= w.ThroughStep))
                    throw new TrajectoryManifestException($"A result of segment {name} from base {x.BaseStep} through {x.ThroughStep} has no window that holds it.");
                if (x.Version is null) continue;
                //if (latest.TryGetValue((x.Segment, x.BaseStep), out var p) && (x.Version <= p.Version || x.ThroughStep < p.ThroughStep)) // 261219Cl 変更前 (I86-D D625)
                if (latest.TryGetValue((x.Segment, x.BaseStep), out var p) && (x.Version <= p.Version || x.ThroughStep <= p.ThroughStep))
                    throw new TrajectoryManifestException($"A result of segment {name} from base {x.BaseStep} has version {x.Version} through {x.ThroughStep} "
                        + $"after version {p.Version} through {p.ThroughStep}.");
                latest[(x.Segment, x.BaseStep)] = x;
            }

            return new TrajectoryManifest(Guid(export, "id"), Guid(run, "id"), createdUtc, frameCount, includesInitial, selected.AsReadOnly(), fileName,
                Long(extxyz, "bytes"), Convert.FromHexString(sha), System.Array.AsReadOnly(species), System.Array.AsReadOnly(massesU), massesWritten, plan.AtomCount, // 261218Cl 変更 (E4): 種ごと
                plan.TimeStepFs, plan.LowTemperatureK, plan.HighTemperatureK,
                plan.PressureEvPerA3, segments.AsReadOnly(), observation.ThermodynamicStride,
                //plan, observation, sessionState, phase, completed, observed, through, heatRequested, heatApplied); // 261218Cl 追加 (V3b) // 261219Cl 変更前
                plan, observation, sessionState, phase, completed, observed, through, heatRequested, heatApplied, results.AsReadOnly()); // 261219Cl 変更 (A3a、D594)
        }
    }

    /// <summary>261218Cl 追加 (V3b): 列挙の名前 (書き手の ToString() そのまま) か null</summary>
    static T? NullableName<T>(JsonElement e, string name) where T : struct, Enum
    {
        if (Property(e, name).ValueKind == JsonValueKind.Null) return null;
        var text = Text(e, name);
        foreach (var v in Enum.GetValues<T>())
            if (v.ToString() == text) return v;
        throw new TrajectoryManifestException($"{name} '{text}' is not a {typeof(T).Name}.");
    }

    /// <summary>261217Cl 追加 (I51-D D292・I51-P P251): キーと文字列の値 (未知の項目も) が Unicode として読める (孤立したサロゲートの \u エスケープを拒む)</summary>
    static void CheckStrings(JsonElement element)
    {
        try
        {
            Walk(element);
        }
        catch (InvalidOperationException e)
        {
            throw new TrajectoryManifestException($"The manifest has a string that is not valid Unicode: {e.Message}");
        }

        static void Walk(JsonElement e)
        {
            switch (e.ValueKind)
            {
                case JsonValueKind.Object:
                    foreach (var p in e.EnumerateObject())
                    {
                        _ = p.Name;
                        Walk(p.Value);
                    }
                    break;
                case JsonValueKind.Array:
                    foreach (var x in e.EnumerateArray()) Walk(x);
                    break;
                case JsonValueKind.String:
                    _ = e.GetString();
                    break;
            }
        }
    }

    static bool SameBits(double a, double b) => BitConverter.DoubleToInt64Bits(a) == BitConverter.DoubleToInt64Bits(b);

    /// <summary>261217Cl 追加 (I52-D D303): 交換の ID (整数でなければ 0 = 範囲の外)</summary>
    static long Id(JsonElement e) => e.ValueKind == JsonValueKind.Number && e.TryGetInt64(out var id) ? id : 0;

    // 261217Cl 変更前 (I51): 旧い Read
    ///// <summary>261217Cl 追加: input の終わりまで読む (input は閉じない)</summary>
    //public static TrajectoryManifest Read(Stream input, int maxBytes = DefaultMaxBytes)
    //{
    //    ArgumentNullException.ThrowIfNull(input);
    //    ArgumentOutOfRangeException.ThrowIfLessThan(maxBytes, 1);
    //    var bytes = new MemoryStream();
    //    var chunk = new byte[1 << 16];
    //    int read;
    //    while ((read = input.Read(chunk, 0, chunk.Length)) > 0)
    //    {
    //        if (bytes.Length + read > maxBytes) throw new TrajectoryManifestException($"The manifest is longer than {maxBytes} bytes.");
    //        bytes.Write(chunk, 0, read);
    //    }
    //    JsonDocument document;
    //    try
    //    {
    //        document = JsonDocument.Parse(bytes.GetBuffer().AsMemory(0, (int)bytes.Length), new JsonDocumentOptions { MaxDepth = 8, AllowDuplicateProperties = false });
    //    }
    //    catch (JsonException e)
    //    {
    //        throw new TrajectoryManifestException($"The manifest is not valid JSON: {e.Message}");
    //    }
    //    using (document)
    //    {
    //        var root = document.RootElement;
    //        if (root.ValueKind != JsonValueKind.Object) throw new TrajectoryManifestException("The manifest is not a JSON object.");
    //        if (Text(root, "format") != TrajectoryManifestWriter.Format) throw new TrajectoryManifestException($"The manifest is not a {TrajectoryManifestWriter.Format} manifest.");
    //        var version = Long(root, "formatVersion");
    //        if (version != TrajectoryManifestWriter.FormatVersion)
    //            throw new NotSupportedException($"Manifest format version {version} is not supported (this version reads {TrajectoryManifestWriter.FormatVersion}).");

    //        var export = Object(root, "export");
    //        var extxyz = Object(export, "extxyz");
    //        if (Long(extxyz, "rpVersion") != ExtxyzWriter.FormatVersion) throw new TrajectoryManifestException($"export.extxyz.rpVersion is not {ExtxyzWriter.FormatVersion}.");
    //        var created = Text(export, "createdUtc");
    //        if (!DateTime.TryParseExact(created, "O", CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var createdUtc) || createdUtc.Kind != DateTimeKind.Utc
    //            || createdUtc.ToString("O", CultureInfo.InvariantCulture) != created)
    //            throw new TrajectoryManifestException($"export.createdUtc '{created}' is not a UTC time in the round-trip format.");
    //        var sha = Text(extxyz, "sha256");
    //        if (sha.Length != 2 * SHA256.HashSizeInBytes || sha.Any(c => !char.IsAsciiHexDigitLower(c) && !char.IsAsciiDigit(c)))
    //            throw new TrajectoryManifestException("export.extxyz.sha256 is not 64 lowercase hexadecimal digits.");
    //        var fileName = Property(extxyz, "fileName").ValueKind == JsonValueKind.Null ? null : Text(extxyz, "fileName");
    //        var selected = new List<RunSegment>();
    //        foreach (var e in Array(export, "selectedSegments"))
    //        {
    //            var s = Segment(e, "export.selectedSegments");
    //            if (selected.Count > 0 && s <= selected[^1]) throw new TrajectoryManifestException("export.selectedSegments are not in the segment order without repetition.");
    //            selected.Add(s);
    //        }
    //        var includesInitial = Bool(export, "includesInitial");
    //        var frameCount = Long(export, "frameCount");

    //        var plan = Object(root, "plan");
    //        var atoms = Long(plan, "atomCount");
    //        if (atoms is < 1 or > int.MaxValue) throw new TrajectoryManifestException($"plan.atomCount {atoms} is not a positive int.");

    //        // 区間の窓: 区間の順に 1 回ずつ、選んだ区間なら全部を書き、フレームの番号は歩 0 の後から続く
    //        var segments = new List<TrajectoryManifestSegment>();
    //        long frame = includesInitial ? 1 : 0;
    //        foreach (var e in Array(root, "segments"))
    //        {
    //            if (e.ValueKind != JsonValueKind.Object) throw new TrajectoryManifestException("A segment of the manifest is not an object.");
    //            var segment = Segment(Property(e, "name"), "segments.name");
    //            if (segments.Count > 0 && segment <= segments[^1].Segment) throw new TrajectoryManifestException("The segments are not in the segment order without repetition.");
    //            var x = new TrajectoryManifestSegment(segment, Bool(e, "selected"), Long(e, "baseStep"), Long(e, "throughStep"), Int(e, "generation"), Long(e, "initialStride"),
    //                Long(e, "effectiveStride"), Int(e, "retained"), Int(e, "written"), NullableLong(e, "firstFrame"), NullableLong(e, "lastFrame"), NullableLong(e, "firstStep"),
    //                NullableLong(e, "lastStep"), Long(e, "thermodynamicSamples"), Long(e, "structuralSamples"), NullableDouble(e, "meanLatticeConstantA"));
    //            var name = ExtxyzWriter.SegmentName(segment);
    //            if (x.Selected != selected.Contains(segment)) throw new TrajectoryManifestException($"Segment {name} is selected in one place and not in the other.");
    //            if (x.Retained < 0 || x.Written != (x.Selected ? x.Retained : 0)) throw new TrajectoryManifestException($"Segment {name} writes {x.Written} of {x.Retained} frames.");
    //            if (x.BaseStep < 0 || x.ThroughStep < x.BaseStep || x.InitialStride < 1 || x.EffectiveStride < x.InitialStride)
    //                throw new TrajectoryManifestException($"Segment {name} has base {x.BaseStep}, through {x.ThroughStep} and strides {x.InitialStride}, {x.EffectiveStride}.");
    //            if (x.Written == 0)
    //            {
    //                if (x.FirstFrame is not null || x.LastFrame is not null || x.FirstStep is not null || x.LastStep is not null)
    //                    throw new TrajectoryManifestException($"Segment {name} writes no frame but gives frame numbers or steps.");
    //            }
    //            else if (x.FirstFrame != frame || x.LastFrame != frame + x.Written - 1 || x.FirstStep is not { } first || x.LastStep is not { } last
    //                || first <= x.BaseStep || (first - x.BaseStep) % x.EffectiveStride != 0 || last != first + (x.Written - 1) * x.EffectiveStride || last > x.ThroughStep)
    //                throw new TrajectoryManifestException($"Segment {name} does not give {x.Written} consecutive frames from frame {frame} at stride {x.EffectiveStride}.");
    //            frame += x.Written;
    //            segments.Add(x);
    //        }
    //        if (frame != frameCount || frameCount < 1) throw new TrajectoryManifestException($"export.frameCount {frameCount} is not the {frame} frames of the segments.");

    //        return new TrajectoryManifest(Guid(export, "id"), Guid(Object(root, "run"), "id"), createdUtc, frameCount, includesInitial, selected.AsReadOnly(), fileName,
    //            Long(extxyz, "bytes"), Convert.FromHexString(sha), Text(extxyz, "species"), Double(extxyz, "massU"), Bool(extxyz, "massesWritten"), (int)atoms,
    //            Double(plan, "timeStepFs"), Double(plan, "lowTemperatureK"), Double(plan, "highTemperatureK"), Double(plan, "pressureEvPerA3"), segments.AsReadOnly());
    //    }
    //}

    static JsonElement Property(JsonElement e, string name)
    {
        if (!e.TryGetProperty(name, out var value)) throw new TrajectoryManifestException($"The manifest has no {name}.");
        return value;
    }

    static JsonElement Object(JsonElement e, string name)
    {
        var value = Property(e, name);
        if (value.ValueKind != JsonValueKind.Object) throw new TrajectoryManifestException($"{name} is not an object.");
        return value;
    }

    static JsonElement.ArrayEnumerator Array(JsonElement e, string name)
    {
        var value = Property(e, name);
        if (value.ValueKind != JsonValueKind.Array) throw new TrajectoryManifestException($"{name} is not an array.");
        return value.EnumerateArray();
    }

    static string Text(JsonElement e, string name)
    {
        var value = Property(e, name);
        if (value.ValueKind != JsonValueKind.String) throw new TrajectoryManifestException($"{name} is not a string.");
        return value.GetString()!;
    }

    static bool Bool(JsonElement e, string name) => Property(e, name).ValueKind switch
    {
        JsonValueKind.True => true,
        JsonValueKind.False => false,
        _ => throw new TrajectoryManifestException($"{name} is not true or false."),
    };

    static long Long(JsonElement e, string name)
    {
        var value = Property(e, name);
        if (value.ValueKind != JsonValueKind.Number || !value.TryGetInt64(out var v)) throw new TrajectoryManifestException($"{name} is not an integer.");
        return v;
    }

    static int Int(JsonElement e, string name)
    {
        var v = Long(e, name);
        if (v is < int.MinValue or > int.MaxValue) throw new TrajectoryManifestException($"{name} is not an int.");
        return (int)v;
    }

    static long? NullableLong(JsonElement e, string name) => Property(e, name).ValueKind == JsonValueKind.Null ? null : Long(e, name);

    static double Double(JsonElement e, string name)
    {
        var value = Property(e, name);
        if (value.ValueKind != JsonValueKind.Number || !value.TryGetDouble(out var v) || !double.IsFinite(v)) throw new TrajectoryManifestException($"{name} is not a finite number.");
        return v;
    }

    static double? NullableDouble(JsonElement e, string name) => Property(e, name).ValueKind == JsonValueKind.Null ? null : Double(e, name);

    static Guid Guid(JsonElement e, string name)
    {
        var text = Text(e, name);
        if (!System.Guid.TryParseExact(text, "D", out var v) || v == System.Guid.Empty || v.ToString("D") != text)
            throw new TrajectoryManifestException($"{name} '{text}' is not a lowercase non-empty GUID in the D format.");
        return v;
    }

    static RunSegment Segment(JsonElement e, string where)
    {
        if (e.ValueKind == JsonValueKind.String)
            foreach (var s in Enum.GetValues<RunSegment>())
                if (ExtxyzWriter.SegmentName(s) == e.GetString()) return s;
        throw new TrajectoryManifestException($"{where} has an unknown segment.");
    }
}

/// <summary>261217Cl 追加 (A2a-2、設計書 §8.12「A2」、codex2 I48-D D263・I49-D D283・I49-P P239): extxyz と付属 JSON の組を照合する (extxyz は全フレームを持たずに 1 枚ずつ検査する。
/// 大きな正常なファイルも全部を持つ読み手の予算に依らない。I50-D D285)。extxyz の読み手の検査に加えて、ExportId・RunId・宣言と JSON のフレーム数・原子数・刻み・
/// 元素と質量の列の有無と値 (ビット)・各フレームの区間・b・実効の間隔・歩 (JSON の窓の最初の歩から実効の間隔で)・目標 (計画の値とビット)・
/// extxyz のバイト数と SHA-256 (読んだバイト列そのもの) を照合する。extxyz は TryRead が false を返す (ファイルの終わり) まで読む (I49-D D283)。
/// 食い違いは <see cref="TrajectoryManifestException"/>、extxyz の破損は <see cref="ExtxyzFormatException"/> (上限の超過は ExceedsLimit)</summary>
internal static class TrajectoryPairVerifier
{
    /// <summary>261217Cl 追加: 照合して JSON の値を返す (どちらの Stream も閉じない)。
    /// 261217Cl 変更 (I51-D D293・I51-P P252): maxManifestBytes は JSON の大きさの上限、取り消しは JSON を読む間も</summary>
    //public static TrajectoryManifest Verify(Stream extxyz, Stream manifest, ExtxyzReadLimits? limits = null, CancellationToken cancellation = default) // 261217Cl 変更前 (I51)
    public static TrajectoryManifest Verify(Stream extxyz, Stream manifest, ExtxyzReadLimits? limits = null, CancellationToken cancellation = default,
        int maxManifestBytes = TrajectoryManifestReader.DefaultMaxBytes)
        => Check(extxyz, manifest, limits, cancellation, maxManifestBytes, retain: false, progress: null).Manifest; // 261218Cl 変更 (V3b): 中身は Check へ

    /// <summary>261218Cl 追加 (V3b、I62-D D416・P382、I69-D D464): 照合しながら全フレームを読み、JSON の値とフレームを返す (全部を持つ読み手で読み、上限は MaxRetainedBytes。
    /// 照合したバイト列と表示する配置を同じにする)。フレームは EOF・総数・バイト数・SHA-256 の一致を確かめた後にだけ、読み取り専用で返す (途中で失敗したら何も返さない)。
    /// progress には照合を通ったフレームの数と総数を知らせる</summary>
    public static (TrajectoryManifest Manifest, IReadOnlyList<ExtxyzFrame> Frames) Read(Stream extxyz, Stream manifest, ExtxyzReadLimits? limits = null,
        CancellationToken cancellation = default, int maxManifestBytes = TrajectoryManifestReader.DefaultMaxBytes, TrajectoryExportProgress? progress = null)
    {
        var (m, frames) = Check(extxyz, manifest, limits, cancellation, maxManifestBytes, retain: true, progress);
        return (m, frames!.AsReadOnly());
    }

    /// <summary>261218Cl 追加 (V3b): 照合の本体 (Verify から移した)。retain なら照合を通ったフレームを内部の一覧へ足し、最後の照合まで通ったときだけ返す</summary>
    static (TrajectoryManifest Manifest, List<ExtxyzFrame>? Frames) Check(Stream extxyz, Stream manifest, ExtxyzReadLimits? limits, CancellationToken cancellation,
        int maxManifestBytes, bool retain, TrajectoryExportProgress? progress)
    {
        ArgumentNullException.ThrowIfNull(extxyz);
        //var m = TrajectoryManifestReader.Read(manifest); // 261217Cl 変更前 (I51)
        var m = TrajectoryManifestReader.Read(manifest, maxManifestBytes, cancellation);
        cancellation.ThrowIfCancellationRequested();
        using var hashing = new HashingReadStream(extxyz);
        //var reader = new ExtxyzFrameReader(hashing, limits); // 261218Cl 変更前 (V3b)
        var reader = new ExtxyzFrameReader(hashing, limits, retaining: retain);
        var frames = retain ? new List<ExtxyzFrame>((int)Math.Min(m.FrameCount, 1024)) : null; // 261218Cl 追加 (V3b): 初期容量は ExtxyzReader.Read と同じ
        progress?.ReportTotal(m.FrameCount); // 261218Cl 追加 (V3b)
        var parts = new List<(RunSegment? Segment, long Base, long Stride, long FirstStep, long Count)>();
        if (m.IncludesInitial) parts.Add((null, 0, 0, 0, 1));
        foreach (var s in m.Segments)
            if (s.Written > 0) parts.Add((s.Segment, s.BaseStep, s.EffectiveStride, s.FirstStep!.Value, s.Written));
        var (part, inPart, index) = (0, 0L, 0L);
        while (reader.TryRead(out var f, cancellation))
        {
            if (index == 0)
            {
                if (reader.ExportId != m.ExportId || reader.RunId != m.RunId)
                    throw new TrajectoryManifestException($"The extxyz is export {reader.ExportId:D} of run {reader.RunId:D}; the manifest is export {m.ExportId:D} of run {m.RunId:D}.");
                if (reader.DeclaredFrameCount != m.FrameCount || reader.AtomCount != m.AtomCount
                    || BitConverter.DoubleToInt64Bits(reader.TimeStepFs) != BitConverter.DoubleToInt64Bits(m.TimeStepFs))
                    throw new TrajectoryManifestException($"The extxyz declares {reader.DeclaredFrameCount} frames of {reader.AtomCount} atoms at {reader.TimeStepFs} fs; "
                        + $"the manifest gives {m.FrameCount} frames of {m.AtomCount} atoms at {m.TimeStepFs} fs.");
                //if (reader.Species.Any(s => s != m.Species)) throw new TrajectoryManifestException($"The extxyz has elements other than the {m.Species} of the manifest."); // 261218Cl 変更前 (E4: ここから 4 行)
                //if ((reader.Masses is not null) != m.MassesWritten
                //    || reader.Masses is { } masses && masses.Any(x => BitConverter.DoubleToInt64Bits(x) != BitConverter.DoubleToInt64Bits(m.MassU)))
                //    throw new TrajectoryManifestException($"The masses of the extxyz are not the mass column of the manifest ({(m.MassesWritten ? m.MassU.ToString("R", CultureInfo.InvariantCulture) + " u" : "none")}).");
                // 261218Cl 変更 (多元素化 E4): ID ごとの元素と質量を、計画の格子の種 (単元素は全部 0) と照合する
                var kinds = m.Species.Count > 1 ? m.Plan.Build().Species : new int[reader.AtomCount];
                var (readSpecies, readMasses) = (reader.Species, reader.Masses); // I78-D D560: 取得のたびに写さない
                for (var i = 0; i < reader.AtomCount; i++)
                    if (readSpecies[i] != m.Species[kinds[i]])
                        throw new TrajectoryManifestException($"Atom {i + 1} of the extxyz is {readSpecies[i]}; the manifest gives {m.Species[kinds[i]]}.");
                if ((readMasses is not null) != m.MassesWritten)
                    throw new TrajectoryManifestException($"The extxyz {(readMasses is null ? "has no" : "has a")} mass column; the manifest says massesWritten is {m.MassesWritten}.");
                if (readMasses is { } masses)
                    for (var i = 0; i < reader.AtomCount; i++)
                        if (BitConverter.DoubleToInt64Bits(masses[i]) != BitConverter.DoubleToInt64Bits(m.MassesU[kinds[i]]))
                            throw new TrajectoryManifestException($"The mass of atom {i + 1} of the extxyz is not the {m.MassesU[kinds[i]].ToString("R", CultureInfo.InvariantCulture)} u of the manifest.");
            }
            while (part < parts.Count && inPart == parts[part].Count) (part, inPart) = (part + 1, 0);
            if (part == parts.Count) throw new TrajectoryManifestException($"Frame {index} is after the frames the manifest lists.");
            var e = parts[part];
            var step = checked(e.FirstStep + inPart * e.Stride);
            if (f.Segment != e.Segment || f.Configuration.Step != step || e.Segment is not null && (f.SegmentBaseStep != e.Base || f.Stride != e.Stride))
                throw new TrajectoryManifestException($"Frame {index} is step {f.Configuration.Step} of {Name(f.Segment)} (base {f.SegmentBaseStep}, stride {f.Stride}); "
                    + $"the manifest lists step {step} of {Name(e.Segment)} (base {e.Base}, stride {e.Stride}).");
            if (e.Segment is { } segment)
            {
                var targetK = segment is RunSegment.HighEquilibration or RunSegment.HighStatistics ? m.HighTemperatureK : m.LowTemperatureK;
                if (BitConverter.DoubleToInt64Bits(f.TargetTemperatureK!.Value) != BitConverter.DoubleToInt64Bits(targetK)
                    || BitConverter.DoubleToInt64Bits(f.TargetPressureEvPerA3!.Value) != BitConverter.DoubleToInt64Bits(m.PressureEvPerA3))
                    throw new TrajectoryManifestException($"The targets of frame {index} are not the plan of the manifest ({targetK} K, {m.PressureEvPerA3} eV/A^3).");
            }
            // 261217Cl 追加 (I52-P P257): 熱力学の値は区間のフレームのうち区間内の番号が熱力学の間隔の倍数の歩だけ (歩 0 のフレームには無い)
            var sampled = e.Segment is not null && (step - e.Base) % m.ThermodynamicStride == 0;
            if ((f.Thermodynamics is not null) != sampled)
                throw new TrajectoryManifestException($"Frame {index} (step {step}) {(sampled ? "lacks" : "has")} thermodynamic values; "
                    + $"the manifest samples every {m.ThermodynamicStride} steps of a segment from its base {e.Base}.");
            (inPart, index) = (inPart + 1, index + 1);
            frames?.Add(f); // 261218Cl 追加 (V3b)
            progress?.ReportFrames(index);
        }
        while (part < parts.Count && inPart == parts[part].Count) (part, inPart) = (part + 1, 0);
        if (part != parts.Count) throw new TrajectoryManifestException($"The extxyz ends after {index} frames, before the frames the manifest lists.");
        var (bytes, hash) = hashing.Complete();
        if (bytes != m.ExtxyzBytes || !hash.AsSpan().SequenceEqual(m.ExtxyzSha256))
            throw new TrajectoryManifestException($"The extxyz has {bytes} bytes with SHA-256 {Convert.ToHexStringLower(hash)}; the manifest gives {m.ExtxyzBytes} bytes with {Convert.ToHexStringLower(m.ExtxyzSha256)}.");
        //return m; // 261218Cl 変更前 (V3b)
        return (m, frames);

        static string Name(RunSegment? s) => s is { } x ? ExtxyzWriter.SegmentName(x) : ExtxyzWriter.InitialSegmentName;
    }

    /// <summary>読んだバイト列の数と SHA-256 を数えながら読む (内側の Stream は閉じない)</summary>
    sealed class HashingReadStream(Stream inner) : Stream
    {
        readonly IncrementalHash hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        long bytes;

        public override bool CanRead => true;
        public override bool CanSeek => false;
        public override bool CanWrite => false;
        public override long Length => throw new NotSupportedException();
        public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
        public override void Flush() { }
        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
        public override void SetLength(long value) => throw new NotSupportedException();
        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
        public override int Read(byte[] buffer, int offset, int count) => Read(buffer.AsSpan(offset, count));

        public override int Read(Span<byte> buffer)
        {
            var read = inner.Read(buffer);
            hash.AppendData(buffer[..read]);
            bytes += read;
            return read;
        }

        /// <summary>残り (読み手がファイルの終わりで止まった後は 0 バイト) を読んで、バイト数と SHA-256</summary>
        public (long Bytes, byte[] Hash) Complete()
        {
            var rest = new byte[1 << 12];
            while (Read(rest, 0, rest.Length) > 0) { }
            return (bytes, hash.GetHashAndReset());
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) hash.Dispose();
            base.Dispose(disposing);
        }
    }
}
