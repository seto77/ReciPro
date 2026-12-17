using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using ReciPro.Atomistics.Dynamics;
using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Numerics;
using ReciPro.Atomistics.Runs;

namespace ReciPro.Atomistics.Export;

/// <summary>261217Cl 追加 (A2a-2、設計書 §8.12「A2」、codex2 I48-P P233・I48-D D267〜D269): 付属 JSON の破損 (書式・値・内部の整合) と、extxyz との食い違い。
/// 未対応の版は NotSupportedException、extxyz の破損は <see cref="ExtxyzFormatException"/> (どちらもこの型にしない)</summary>
internal sealed class TrajectoryManifestException(string reason) : FormatException(reason)
{
    /// <summary>261217Cl 追加</summary>
    public string Reason { get; } = reason;
}

/// <summary>261217Cl 追加 (A2a-2): 付属 JSON の 1 区間の窓 (捕捉した全部の窓。選ばなかった窓は Written = 0)。フレームの番号と歩は書いた最初と最後 (0 件は null)</summary>
internal sealed record TrajectoryManifestSegment(RunSegment Segment, bool Selected, long BaseStep, long ThroughStep, int Generation, long InitialStride, long EffectiveStride,
    int Retained, int Written, long? FirstFrame, long? LastFrame, long? FirstStep, long? LastStep, long ThermodynamicSamples, long StructuralSamples, double? MeanLatticeConstantA);

/// <summary>261217Cl 追加 (A2a-2): 付属 JSON の照合に使う値 (読んだ値。ほかの項目は来歴の記録で、照合しない)</summary>
internal sealed record TrajectoryManifest(Guid ExportId, Guid RunId, DateTime CreatedUtc, long FrameCount, bool IncludesInitial, IReadOnlyList<RunSegment> SelectedSegments,
    string? ExtxyzFileName, long ExtxyzBytes, byte[] ExtxyzSha256, string Species, double MassU, bool MassesWritten, int AtomCount, double TimeStepFs,
    double LowTemperatureK, double HighTemperatureK, double PressureEvPerA3, IReadOnlyList<TrajectoryManifestSegment> Segments);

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
    public const int FormatVersion = 1;

    /// <summary>261217Cl 追加: layout の書き出しの付属 JSON を output へ書く (output は閉じない)。extxyz は同じ layout を書いた結果 (フレーム数が違えば ArgumentException)、
    /// createdUtc は作成の時刻 (UTC に直して書く)、extxyzFileName は extxyz のファイル名 (フォルダを含めない。null なら null)。戻り値は書いたバイト数</summary>
    public static long Write(Stream output, TrajectoryExportLayout layout, ExtxyzWriteResult extxyz, DateTimeOffset createdUtc, string? extxyzFileName = null)
    {
        ArgumentNullException.ThrowIfNull(output);
        ArgumentNullException.ThrowIfNull(layout);
        ArgumentNullException.ThrowIfNull(extxyz);
        if (extxyz.FrameCount != layout.FrameCount || extxyz.Bytes <= 0 || extxyz.Sha256.Length != SHA256.HashSizeInBytes)
            throw new ArgumentException($"The extxyz result ({extxyz.FrameCount} frames, {extxyz.Bytes} bytes) does not belong to a layout of {layout.FrameCount} frames.", nameof(extxyz));
        if (extxyzFileName is not null && (extxyzFileName.Length == 0 || extxyzFileName != Path.GetFileName(extxyzFileName)))
            throw new ArgumentException($"'{extxyzFileName}' is not a file name without a folder.", nameof(extxyzFileName));
        var source = layout.Source;
        var plan = source.Plan;
        var observation = source.Observation;
        using var w = new Utf8JsonWriter(output, new JsonWriterOptions { Indented = true, NewLine = "\n" });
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
        w.WriteString("species", layout.Species);
        Number(w, "massU", layout.MassU);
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
        foreach (var c in source.Commands)
        {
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
        w.WriteEndObject();

        // 模型
        w.WriteStartObject("model");
        w.WriteString("potential", "Lennard-Jones, single element");
        Number(w, "sigmaA", scale.SigmaA);
        Number(w, "epsilonEv", scale.EpsilonEv);
        Number(w, "massU", scale.MassU);
        w.WriteBoolean("energyShiftedAtCutoff", true);
        w.WriteBoolean("forceShiftedAtCutoff", false);
        w.WriteBoolean("tailCorrection", false);
        w.WriteString("lattice", "fcc; integer points (x, y, z) in units of a/2, each from 0 to 2n - 1, with an even coordinate sum; z fastest, then y, then x");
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
        w.WriteString("seed", plan.Seed.ToString(CultureInfo.InvariantCulture));
        w.WriteStartArray("streams");
        foreach (var (index, use) in ((int, string)[])[(RandomStreams.InitialVelocity, "initial velocities"), (RandomStreams.Thermostat, "thermostat"), (RandomStreams.Barostat, "barostat")])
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
        w.Flush();
        return w.BytesCommitted;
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
    /// <summary>261217Cl 追加: 読む JSON の大きさの上限 (操作の記録が多くても 1 MiB に届かない)</summary>
    public const int DefaultMaxBytes = 1 << 24;

    /// <summary>261217Cl 追加: input の終わりまで読む (input は閉じない)</summary>
    public static TrajectoryManifest Read(Stream input, int maxBytes = DefaultMaxBytes)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentOutOfRangeException.ThrowIfLessThan(maxBytes, 1);
        var bytes = new MemoryStream();
        var chunk = new byte[1 << 16];
        int read;
        while ((read = input.Read(chunk, 0, chunk.Length)) > 0)
        {
            if (bytes.Length + read > maxBytes) throw new TrajectoryManifestException($"The manifest is longer than {maxBytes} bytes.");
            bytes.Write(chunk, 0, read);
        }
        JsonDocument document;
        try
        {
            document = JsonDocument.Parse(bytes.GetBuffer().AsMemory(0, (int)bytes.Length), new JsonDocumentOptions { MaxDepth = 8, AllowDuplicateProperties = false });
        }
        catch (JsonException e)
        {
            throw new TrajectoryManifestException($"The manifest is not valid JSON: {e.Message}");
        }
        using (document)
        {
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object) throw new TrajectoryManifestException("The manifest is not a JSON object.");
            if (Text(root, "format") != TrajectoryManifestWriter.Format) throw new TrajectoryManifestException($"The manifest is not a {TrajectoryManifestWriter.Format} manifest.");
            var version = Long(root, "formatVersion");
            if (version != TrajectoryManifestWriter.FormatVersion)
                throw new NotSupportedException($"Manifest format version {version} is not supported (this version reads {TrajectoryManifestWriter.FormatVersion}).");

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
            var selected = new List<RunSegment>();
            foreach (var e in Array(export, "selectedSegments"))
            {
                var s = Segment(e, "export.selectedSegments");
                if (selected.Count > 0 && s <= selected[^1]) throw new TrajectoryManifestException("export.selectedSegments are not in the segment order without repetition.");
                selected.Add(s);
            }
            var includesInitial = Bool(export, "includesInitial");
            var frameCount = Long(export, "frameCount");

            var plan = Object(root, "plan");
            var atoms = Long(plan, "atomCount");
            if (atoms is < 1 or > int.MaxValue) throw new TrajectoryManifestException($"plan.atomCount {atoms} is not a positive int.");

            // 区間の窓: 区間の順に 1 回ずつ、選んだ区間なら全部を書き、フレームの番号は歩 0 の後から続く
            var segments = new List<TrajectoryManifestSegment>();
            long frame = includesInitial ? 1 : 0;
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
                if (x.BaseStep < 0 || x.ThroughStep < x.BaseStep || x.InitialStride < 1 || x.EffectiveStride < x.InitialStride)
                    throw new TrajectoryManifestException($"Segment {name} has base {x.BaseStep}, through {x.ThroughStep} and strides {x.InitialStride}, {x.EffectiveStride}.");
                if (x.Written == 0)
                {
                    if (x.FirstFrame is not null || x.LastFrame is not null || x.FirstStep is not null || x.LastStep is not null)
                        throw new TrajectoryManifestException($"Segment {name} writes no frame but gives frame numbers or steps.");
                }
                else if (x.FirstFrame != frame || x.LastFrame != frame + x.Written - 1 || x.FirstStep is not { } first || x.LastStep is not { } last
                    || first <= x.BaseStep || (first - x.BaseStep) % x.EffectiveStride != 0 || last != first + (x.Written - 1) * x.EffectiveStride || last > x.ThroughStep)
                    throw new TrajectoryManifestException($"Segment {name} does not give {x.Written} consecutive frames from frame {frame} at stride {x.EffectiveStride}.");
                frame += x.Written;
                segments.Add(x);
            }
            if (frame != frameCount || frameCount < 1) throw new TrajectoryManifestException($"export.frameCount {frameCount} is not the {frame} frames of the segments.");

            return new TrajectoryManifest(Guid(export, "id"), Guid(Object(root, "run"), "id"), createdUtc, frameCount, includesInitial, selected.AsReadOnly(), fileName,
                Long(extxyz, "bytes"), Convert.FromHexString(sha), Text(extxyz, "species"), Double(extxyz, "massU"), Bool(extxyz, "massesWritten"), (int)atoms,
                Double(plan, "timeStepFs"), Double(plan, "lowTemperatureK"), Double(plan, "highTemperatureK"), Double(plan, "pressureEvPerA3"), segments.AsReadOnly());
        }
    }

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
    /// <summary>261217Cl 追加: 照合して JSON の値を返す (どちらの Stream も閉じない)</summary>
    public static TrajectoryManifest Verify(Stream extxyz, Stream manifest, ExtxyzReadLimits? limits = null, CancellationToken cancellation = default)
    {
        ArgumentNullException.ThrowIfNull(extxyz);
        var m = TrajectoryManifestReader.Read(manifest);
        cancellation.ThrowIfCancellationRequested();
        using var hashing = new HashingReadStream(extxyz);
        var reader = new ExtxyzFrameReader(hashing, limits);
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
                if (reader.Species.Any(s => s != m.Species)) throw new TrajectoryManifestException($"The extxyz has elements other than the {m.Species} of the manifest.");
                if ((reader.Masses is not null) != m.MassesWritten
                    || reader.Masses is { } masses && masses.Any(x => BitConverter.DoubleToInt64Bits(x) != BitConverter.DoubleToInt64Bits(m.MassU)))
                    throw new TrajectoryManifestException($"The masses of the extxyz are not the mass column of the manifest ({(m.MassesWritten ? m.MassU.ToString("R", CultureInfo.InvariantCulture) + " u" : "none")}).");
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
            (inPart, index) = (inPart + 1, index + 1);
        }
        while (part < parts.Count && inPart == parts[part].Count) (part, inPart) = (part + 1, 0);
        if (part != parts.Count) throw new TrajectoryManifestException($"The extxyz ends after {index} frames, before the frames the manifest lists.");
        var (bytes, hash) = hashing.Complete();
        if (bytes != m.ExtxyzBytes || !hash.AsSpan().SequenceEqual(m.ExtxyzSha256))
            throw new TrajectoryManifestException($"The extxyz has {bytes} bytes with SHA-256 {Convert.ToHexStringLower(hash)}; the manifest gives {m.ExtxyzBytes} bytes with {Convert.ToHexStringLower(m.ExtxyzSha256)}.");
        return m;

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
