using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using ReciPro.Atomistics.Execution;
using ReciPro.Atomistics.Export;
using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Runs;

namespace ReciPro.Atomistics.Tests.Export;

/// <summary>261217Cl 追加 (A2a-2、設計書 §8.12「A2」、codex2 I48-P P225・P233・P234・I48-D D260・D267〜D269・I49-D §5・§7・I49-P §4・I50-D D285): 付属 JSON・extxyz との組の照合・2 ファイルの公開。
/// JSON の中身 (書き出し・実行・区間の窓・平均の格子定数・結果の要約・操作)・カルチャ・転記の失敗の後の印・同じ歩の延長と未確定の加熱・組の食い違いと JSON の破損・
/// 公開の成功と、作る・出す・閉じる・名前を変えるの各段の失敗と取り消しの後に何も残らないこと・上限の超過と破損の区別</summary>
public partial class TrajectoryExportTests
{
    static readonly Guid ExportB = Guid.Parse("bbbbbbbb-cccc-dddd-eeee-ffffffffffff");
    static readonly DateTimeOffset Created = new(2026, 12, 17, 1, 2, 3, TimeSpan.Zero);

    static byte[] Manifest(TrajectoryExportLayout layout, ExtxyzWriteResult result, string? fileName = "run.extxyz")
    {
        var output = new MemoryStream();
        var written = TrajectoryManifestWriter.Write(output, layout, result, Created, fileName);
        Assert.Equal(output.Length, written);
        return output.ToArray();
    }

    static TrajectoryManifest Pair(byte[] extxyz, byte[] manifest, ExtxyzReadLimits? limits = null)
        => TrajectoryPairVerifier.Verify(new MemoryStream(extxyz), new MemoryStream(manifest), limits);

    static string Mismatch(byte[] extxyz, byte[] manifest) => Assert.Throws<TrajectoryManifestException>(() => Pair(extxyz, manifest)).Message;

    /// <summary>JSON だけを読んで拒む理由</summary>
    static string Corrupt(byte[] manifest) => Assert.Throws<TrajectoryManifestException>(() => TrajectoryManifestReader.Read(new MemoryStream(manifest))).Message;

    /// <summary>JSON を木で直して書き直す (字下げなし)</summary>
    static byte[] EditJson(byte[] json, Action<JsonNode> edit)
    {
        var node = JsonNode.Parse(json)!;
        edit(node);
        return Encoding.UTF8.GetBytes(node.ToJsonString());
    }

    /// <summary>文字列で 1 か所だけ置き換える</summary>
    static byte[] Replace(byte[] bytes, string from, string to)
    {
        var text = Encoding.ASCII.GetString(bytes);
        Assert.Equal(1, (text.Length - text.Replace(from, "").Length) / from.Length);
        return Encoding.ASCII.GetBytes(text.Replace(from, to));
    }

    static long DoubleBits(JsonElement e) => BitConverter.DoubleToInt64Bits(e.GetDouble());

    /// <summary>D265 の完了した実験 (13 枚) の書き出しと JSON</summary>
    static (HeatingExperiment X, TrajectoryExportSource Source, TrajectoryExportLayout Layout, byte[] Extxyz, ExtxyzWriteResult Result, byte[] Json) Completed()
    {
        var (plan, observation) = D265();
        var x = new HeatingExperiment(plan, runId: RunA, observation: observation);
        RunToCompletion(x);
        var source = TrajectoryExportSource.Capture(x);
        var layout = TrajectoryExportLayout.Create(source, exportId: ExportA);
        var (bytes, result) = Write(layout);
        return (x, source, layout, bytes, result, Manifest(layout, result));
    }

    /// <summary>D265 の JSON: 書き出し (ExportId・作成の UTC・歩 0・選んだ区間・13 枚・最後の歩 87・extxyz のバイト数と SHA-256・Ar・質量の列なし)・
    /// 実行 (RunId・Completed・歩 90・加熱の要求 45 と確定 46・操作は加熱だけ)・計画の値 (ビット)・乱数の seed は 10 進の文字列・対の ID は (1, 5)。
    /// 区間の窓は 4 つで、書いた件数・最初と最後のフレームと歩は extxyz の並び (歩 7 | 14〜42 | 52 | 59〜87)、標本の数は観測者の数、ā は熱力学の全標本の平均
    /// (統計の区間は結果の原子変位の統計の ā とビットで同じ)。出力は ASCII と LF だけで、カルチャに依らない。照合は通り、読んだ値は書いた値</summary>
    [Fact]
    public void ManifestRecordsTheExportAndPairsWithTheExtxyz()
    {
        var (x, source, layout, bytes, result, json) = Completed();
        var plan = source.Plan;
        Assert.All(json, b => Assert.True(b == '\n' || b is >= 0x20 and <= 0x7E, $"byte 0x{b:X2}"));
        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;
        //Assert.Equal(("ReciPro MD Sandbox trajectory", 1), (root.GetProperty("format").GetString(), root.GetProperty("formatVersion").GetInt32())); // 261218Cl 変更前 (E4)
        Assert.Equal(("ReciPro MD Sandbox trajectory", 2), (root.GetProperty("format").GetString(), root.GetProperty("formatVersion").GetInt32()));
        // 261217Cl 追加 (I51-D D297・I51-P P249): 模型の算法の版・アンサンブル・初速度、乱数の生成器
        var model = root.GetProperty("model");
        Assert.Equal((1, "NPT"), (model.GetProperty("algorithmVersion").GetInt32(), model.GetProperty("ensemble").GetString()));
        Assert.StartsWith("Maxwell-Boltzmann at the low target temperature", model.GetProperty("initialVelocities").GetString());
        Assert.StartsWith("xoshiro256** seeded by SplitMix64", root.GetProperty("random").GetProperty("generator").GetString());
        var export = root.GetProperty("export");
        Assert.Equal((ExportA.ToString("D"), "2026-12-17T01:02:03.0000000Z", JsonValueKind.Null, true, 13L, 87L),
            (export.GetProperty("id").GetString(), export.GetProperty("createdUtc").GetString(), export.GetProperty("snapshotNumber").ValueKind,
             export.GetProperty("includesInitial").GetBoolean(), export.GetProperty("frameCount").GetInt64(), export.GetProperty("lastStep").GetInt64()));
        Assert.Equal(["low_equilibration", "low_statistics", "high_equilibration", "high_statistics"], export.GetProperty("selectedSegments").EnumerateArray().Select(e => e.GetString()!));
        var extxyz = export.GetProperty("extxyz");
        Assert.Equal(("run.extxyz", 1, (long)bytes.Length, Convert.ToHexStringLower(SHA256.HashData(bytes)), "Ar", false),
            (extxyz.GetProperty("fileName").GetString(), extxyz.GetProperty("rpVersion").GetInt32(), extxyz.GetProperty("bytes").GetInt64(), extxyz.GetProperty("sha256").GetString(),
             string.Join(",", extxyz.GetProperty("species").EnumerateArray().Select(e => e.GetString())), extxyz.GetProperty("massesWritten").GetBoolean())); // 261218Cl 変更 (E4): 種は配列
        //Assert.Equal(BitConverter.DoubleToInt64Bits(plan.Scale.MassU), DoubleBits(extxyz.GetProperty("massU"))); // 261218Cl 変更前 (E4)
        Assert.Equal(BitConverter.DoubleToInt64Bits(plan.Scale.MassU), DoubleBits(extxyz.GetProperty("massesU")[0]));
        // 261218Cl 追加 (多元素化 E4): 単元素の模型・計画の格子
        Assert.Equal(("Ar", JsonValueKind.Null), (model.GetProperty("species")[0].GetProperty("symbol").GetString(), model.GetProperty("unlikePair").ValueKind));
        Assert.Equal(("Fcc", 4, 256), (root.GetProperty("plan").GetProperty("lattice").GetString(), root.GetProperty("plan").GetProperty("atomsPerCell").GetInt32(),
            root.GetProperty("plan").GetProperty("speciesCounts")[0].GetInt32()));

        var run = root.GetProperty("run");
        Assert.Equal((RunA.ToString("D"), "Completed", JsonValueKind.Null, JsonValueKind.Null, 90L, 90L, 90L, 45L, 46L),
            (run.GetProperty("id").GetString(), run.GetProperty("phase").GetString(), run.GetProperty("sessionState").ValueKind, run.GetProperty("runFault").ValueKind,
             run.GetProperty("completedStep").GetInt64(), run.GetProperty("lastObservedStep").GetInt64(), run.GetProperty("throughStep").GetInt64(),
             run.GetProperty("heatRequestedAtStep").GetInt64(), run.GetProperty("heatAppliedAtStep").GetInt64()));
        var command = Assert.Single(run.GetProperty("commands").EnumerateArray().ToArray());
        Assert.Equal(("heat", 45L, false), (command.GetProperty("kind").GetString(), command.GetProperty("atStep").GetInt64(), command.TryGetProperty("segment", out _)));

        var p = root.GetProperty("plan");
        Assert.Equal((256, 4, 7L, 38L, 11L), (p.GetProperty("atomCount").GetInt32(), p.GetProperty("cellsPerEdge").GetInt32(), p.GetProperty("equilibrationSteps").GetInt64(),
            p.GetProperty("statisticsSteps").GetInt64(), p.GetProperty("extensionSteps").GetInt64()));
        Assert.Equal(Bits([plan.LowTemperatureK, plan.HighTemperatureK, plan.PressureEvPerA3, plan.TimeStepFs, plan.LatticeConstantA, plan.Compressibility]),
            ((string[])["lowTemperatureK", "highTemperatureK", "pressureEvPerA3", "timeStepFs", "latticeConstantA", "compressibility"]).Select(k => DoubleBits(p.GetProperty(k))));
        Assert.Equal(plan.Seed.ToString(CultureInfo.InvariantCulture), root.GetProperty("random").GetProperty("seed").GetString());
        Assert.Equal([1, 5], root.GetProperty("observation").GetProperty("pairIds").EnumerateArray().Select(e => e.GetInt32()));
        Assert.Equal((false, false), (root.GetProperty("statisticsIncluded").GetBoolean(), root.GetProperty("restartable").GetBoolean()));

        var segments = root.GetProperty("segments").EnumerateArray().ToArray();
        long[][] frames = [[0, 7, 1, 1, 7, 7], [7, 45, 5, 2, 14, 42], [45, 52, 1, 7, 52, 52], [52, 90, 5, 8, 59, 87]]; // b・終わり・書いた件数・最初のフレーム・最初と最後の歩
        Assert.Equal(4, segments.Length);
        for (var k = 0; k < 4; k++)
        {
            var (s, v, samples) = (segments[k], source.Configurations[k], x.Observer.Segments[k]);
            Assert.Equal(ExtxyzWriter.SegmentName(v.Segment), s.GetProperty("name").GetString());
            Assert.True(s.GetProperty("selected").GetBoolean());
            Assert.Equal(frames[k], ((string[])["baseStep", "throughStep", "written", "firstFrame", "firstStep", "lastStep"]).Select(n => s.GetProperty(n).GetInt64()));
            Assert.Equal(frames[k][3] + frames[k][2] - 1, s.GetProperty("lastFrame").GetInt64());
            Assert.Equal((v.Generation, v.InitialStride, v.EffectiveStride, v.Count), (s.GetProperty("generation").GetInt32(), s.GetProperty("initialStride").GetInt64(),
                s.GetProperty("effectiveStride").GetInt64(), s.GetProperty("retained").GetInt32()));
            Assert.Equal(((long)samples.Thermodynamic.Count, (long)samples.Structural.Count), (s.GetProperty("thermodynamicSamples").GetInt64(), s.GetProperty("structuralSamples").GetInt64()));
            var mean = s.GetProperty("meanLatticeConstantA").GetDouble();
            Assert.Equal(samples.Thermodynamic.Average(t => t.LatticeConstantA), mean, 1e-12);
            if (source.CompletedResults.SingleOrDefault(r => r.Segment == v.Segment)?.Displacements?.LatticeConstantA is { } a)
                Assert.Equal(BitConverter.DoubleToInt64Bits(a), BitConverter.DoubleToInt64Bits(mean));
        }
        Assert.Equal(2, source.CompletedResults.Count(r => r.Displacements?.LatticeConstantA is not null));
        var results = root.GetProperty("results").EnumerateArray().ToArray();
        Assert.Equal(source.CompletedResults.Select(r => (ExtxyzWriter.SegmentName(r.Segment), r.ThroughStep, r.IsComplete, false)),
            results.Select(r => (r.GetProperty("segment").GetString()!, r.GetProperty("throughStep").GetInt64(), r.GetProperty("complete").GetBoolean(), r.GetProperty("beyondCapture").GetBoolean())));

        var m = Pair(bytes, json);
        Assert.Equal((ExportA, RunA, Created.UtcDateTime, 13L, (long)bytes.Length, "run.extxyz", "Ar", false, 256), (m.ExportId, m.RunId, m.CreatedUtc, m.FrameCount, m.ExtxyzBytes,
            m.ExtxyzFileName, string.Join(",", m.Species), m.MassesWritten, m.AtomCount)); // 261218Cl 変更 (E4): 種は配列
        Assert.Equal(SHA256.HashData(bytes), m.ExtxyzSha256);
        Assert.Equal(4, m.Segments.Count);

        var saved = (CultureInfo.CurrentCulture, CultureInfo.CurrentUICulture);
        try
        {
            foreach (var name in (string[])["de-DE", "ar-SA", "fa-IR", "ja-JP"])
            {
                CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(name);
                Assert.Equal(json, Manifest(layout, result));
            }
        }
        finally
        {
            (CultureInfo.CurrentCulture, CultureInfo.CurrentUICulture) = saved;
        }
        Assert.Contains("\"fileName\": null", Encoding.ASCII.GetString(Manifest(layout, result, null)));
        Assert.DoesNotContain("\\u", Encoding.ASCII.GetString(json));
        var japanese = Manifest(layout, result, "加熱 1.extxyz");
        Assert.All(japanese, b => Assert.True(b == '\n' || b is >= 0x20 and <= 0x7E));
        Assert.Equal("加熱 1.extxyz", Pair(bytes, japanese).ExtxyzFileName);
        Assert.Throws<ArgumentException>(() => Manifest(layout, result, Path.Combine("folder", "run.extxyz")));
        Assert.Throws<ArgumentException>(() => Manifest(layout, result with { FrameCount = 12 }));
    }

    /// <summary>I48-D D257 の反例 2 (背景実行の転記の失敗): 結果は歩 10 まで発行済み、時系列と配置は歩 9 まで。JSON は状態 Faulted・失敗 ResultBuild・観測 10・上限 9 で、
    /// 結果に上限を越える印。窓は低温の平衡化の 9 枚、熱力学の標本は歩 5 の 1 件で ā はその値。Snapshot の番号を持つ。照合は通る</summary>
    [Fact]
    public void ManifestMarksResultsBeyondTheCapturedTimeline()
    {
        var plan = new StandardHeatingPlan(cellsPerEdge: 4, equilibrationSteps: 10, statisticsSteps: 30, extensionSteps: 11);
        var observation = new ObservationPlan(4, configurationStride: 1, configurationBudgetBytes: Budget(64));
        using var s = new MdSession(plan, double.PositiveInfinity, double.PositiveInfinity, beforeStructuralTransfer: t =>
        {
            if (t.Step == 10) throw new InjectedException("Transfer failed.");
        }, observation: observation);
        s.Start();
        WaitFor(s, z => z.State == SessionState.Faulted);
        var source = TrajectoryExportSource.Capture(s);
        var layout = TrajectoryExportLayout.Create(source, exportId: ExportA);
        var (bytes, result) = Write(layout);
        var json = Manifest(layout, result);
        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;
        var run = root.GetProperty("run");
        Assert.Equal(("Faulted", "ResultBuild", 10L, 9L), (run.GetProperty("sessionState").GetString(), run.GetProperty("sessionFailure").GetString(),
            run.GetProperty("lastObservedStep").GetInt64(), run.GetProperty("throughStep").GetInt64()));
        Assert.Equal(source.SnapshotNumber!.Value, root.GetProperty("export").GetProperty("snapshotNumber").GetInt64());
        var r = Assert.Single(root.GetProperty("results").EnumerateArray().ToArray());
        Assert.Equal(("low_equilibration", 10L, true), (r.GetProperty("segment").GetString(), r.GetProperty("throughStep").GetInt64(), r.GetProperty("beyondCapture").GetBoolean()));
        var read = Assert.Single(TrajectoryManifestReader.Read(new MemoryStream(json)).Results!); // 261219Cl 追加 (A3a、I84-D D594): 読み手も要約を返す
        Assert.Equal((RunSegment.LowEquilibration, 10L, true, r.GetProperty("complete").GetBoolean()), (read.Segment, read.ThroughStep, read.BeyondCapture, read.Complete));
        var w = Assert.Single(root.GetProperty("segments").EnumerateArray().ToArray());
        Assert.Equal((9L, 9, 1L, 9L, 1L, 0L), (w.GetProperty("throughStep").GetInt64(), w.GetProperty("written").GetInt32(), w.GetProperty("firstStep").GetInt64(),
            w.GetProperty("lastStep").GetInt64(), w.GetProperty("thermodynamicSamples").GetInt64(), w.GetProperty("structuralSamples").GetInt64()));
        var five = source.Thermodynamic[0].Sample;
        Assert.Equal(5L, five.Step);
        Assert.Equal(BitConverter.DoubleToInt64Bits(five.LatticeConstantA), DoubleBits(w.GetProperty("meanLatticeConstantA")));
        Pair(bytes, json);

        // 261218Cl 追加 (I70-D D483): 開いたときの説明は実行の失敗と、観測 (歩 10) が捕捉の上限 (歩 9) より先なことを示す
        var text = ReciPro.Atomistics.Presentation.SandboxSaveText.Describe(Open(layout));
        Assert.Contains(" (run failed).", text);
        Assert.EndsWith("Frames were captured through step 9; the run was observed through step 10.", text);
    }

    /// <summary>I49-D §7: 同じ歩 10 の 2 回の延長 (27 → 38 → 49) と、要求して未確定の加熱 (歩 49、HeatingPending)。JSON の操作は受理の順に 3 件、加熱の確定は null。
    /// 低温の統計の窓は b = 7・終わり 49・世代 0 で、件数 ⌊(49 − 7)/7⌋ = 6。照合は通る</summary>
    [Fact]
    public void ManifestListsTheAcceptedCommands()
    {
        var plan = new StandardHeatingPlan(cellsPerEdge: 4, equilibrationSteps: 7, statisticsSteps: 20, extensionSteps: 11);
        var observation = new ObservationPlan(4, configurationStride: 7, configurationBudgetBytes: Budget(64));
        var x = new HeatingExperiment(plan, runId: RunA, observation: observation);
        x.Advance(long.MaxValue);
        x.Advance(3);
        Assert.Equal(10L, x.Run.Step);
        x.Extend();
        x.Extend();
        AdvanceTo(x, AdvanceStopReason.AwaitingHeating);
        Assert.Equal(49L, x.Run.Step);
        x.Heat();
        var source = TrajectoryExportSource.Capture(x);
        Assert.Equal(HeatingPhase.HeatingPending, source.Phase);
        var layout = TrajectoryExportLayout.Create(source, exportId: ExportA);
        var (bytes, result) = Write(layout);
        var json = Manifest(layout, result);
        using var document = JsonDocument.Parse(json);
        var run = document.RootElement.GetProperty("run");
        Assert.Equal(("HeatingPending", 49L, JsonValueKind.Null), (run.GetProperty("phase").GetString(), run.GetProperty("heatRequestedAtStep").GetInt64(),
            run.GetProperty("heatAppliedAtStep").ValueKind));
        Assert.Equal(["extend 10 low_statistics 7 27 38", "extend 10 low_statistics 7 38 49", "heat 49"], run.GetProperty("commands").EnumerateArray().Select(c =>
            c.GetProperty("kind").GetString() == "heat" ? $"heat {c.GetProperty("atStep").GetInt64()}"
            : $"extend {c.GetProperty("atStep").GetInt64()} {c.GetProperty("segment").GetString()} {c.GetProperty("baseStep").GetInt64()} {c.GetProperty("oldEndStep").GetInt64()} {c.GetProperty("newEndStep").GetInt64()}"));
        var low = document.RootElement.GetProperty("segments")[1];
        Assert.Equal(("low_statistics", 7L, 49L, 0, 6, 14L, 49L), (low.GetProperty("name").GetString(), low.GetProperty("baseStep").GetInt64(), low.GetProperty("throughStep").GetInt64(),
            low.GetProperty("generation").GetInt32(), low.GetProperty("retained").GetInt32(), low.GetProperty("firstStep").GetInt64(), low.GetProperty("lastStep").GetInt64()));
        Pair(bytes, json);
    }

    /// <summary>I48-D D263・I49-D §7・I49-P P239: 組の食い違い (別の ExportId・別の RunId・SHA-256・バイト数・形式を保つ座標の書き換え・質量の列・目標・刻み・原子数・元素・
    /// 区間の b) と JSON の破損 (版 → NotSupportedException・形式の名前・重複したキー・作成の時刻の形・大文字の GUID・総数・選んだ区間の食い違い・窓の歩の不整合・大きさの上限) は拒む。
    /// extxyz の破損 (最後のフレームの欠け) は ExtxyzFormatException のまま</summary>
    [Fact]
    public void PairsThatDoNotBelongTogetherAreRejected()
    {
        var (_, source, _, bytes, _, json) = Completed();
        var other = TrajectoryExportLayout.Create(source, exportId: ExportB);
        var (otherBytes, otherResult) = Write(other);
        var otherJson = Manifest(other, otherResult);
        Pair(otherBytes, otherJson);
        Assert.Contains("is export", Mismatch(bytes, otherJson));
        Assert.Contains("is export", Mismatch(otherBytes, json));
        Assert.Contains("is export", Mismatch(bytes, EditJson(json, n => n["run"]!["id"] = ExportB.ToString("D"))));

        var sha = Convert.ToHexStringLower(SHA256.HashData(bytes));
        Assert.Contains("SHA-256", Mismatch(bytes, Replace(json, sha, sha[..^1] + (sha[^1] == '0' ? '1' : '0'))));
        Assert.Contains("SHA-256", Mismatch(bytes, Replace(json, $"\"bytes\": {bytes.Length}", $"\"bytes\": {bytes.Length + 1}")));
        Assert.Contains("SHA-256", Mismatch(Replace(bytes, "\nAr 0 0 0 1 0 0 0\n", "\nAr 1E-300 0 0 1 0 0 0\n"), json));
        //Assert.Contains("mass column", Mismatch(bytes, EditJson(json, n => n["export"]!["extxyz"]!["massesWritten"] = true))); // 261217Cl 変更前 (I51)
        //Assert.Contains("elements", Mismatch(bytes, EditJson(json, n => n["export"]!["extxyz"]!["species"] = "Ne"))); // 261217Cl 変更前 (I51)
        //Assert.Contains("targets", Mismatch(bytes, EditJson(json, n => n["plan"]!["lowTemperatureK"] = Math.BitIncrement(source.Plan.LowTemperatureK)))); // 261217Cl 変更前 (I51)
        //Assert.Contains("targets", Mismatch(bytes, EditJson(json, n => n["plan"]!["pressureEvPerA3"] = Math.BitIncrement(source.Plan.PressureEvPerA3)))); // 261217Cl 変更前 (I51)
        //Assert.Contains("declares", Mismatch(bytes, EditJson(json, n => n["plan"]!["timeStepFs"] = Math.BitIncrement(source.Plan.TimeStepFs)))); // 261217Cl 変更前 (I51)
        //Assert.Contains("declares", Mismatch(bytes, EditJson(json, n => n["plan"]!["atomCount"] = 257))); // 261217Cl 変更前 (I51)
        //Assert.Contains("the manifest lists step 14 of low_statistics (base 0", Mismatch(bytes, EditJson(json, n => n["segments"]![1]!["baseStep"] = 0))); // 261217Cl 変更前 (I51)
        // 261217Cl 変更 (I51-D D289・D290・I51-P P246〜P248): JSON の質量の列・元素・計画の物理値・原子数・b の書き換えは、読み手が JSON の内部の整合で拒む。
        // 照合の目標の検査は extxyz の書き換え (低温の目標を全フレームで 1 ulp 上げる。SHA-256 の照合より先に当たる) で
        Assert.Contains("massesWritten", Mismatch(bytes, EditJson(json, n => n["export"]!["extxyz"]!["massesWritten"] = true)));
        //Assert.Contains("massesWritten", Mismatch(bytes, EditJson(json, n => n["export"]!["extxyz"]!["species"] = "Ne"))); // 261218Cl 変更前 (E4)
        // 261218Cl 変更 (多元素化 E4): 記号は模型と書き出しの両方にある。両方を Ne にすると質量の列の規則で、片方だけなら模型との不一致で拒む
        Assert.Contains("massesWritten", Mismatch(bytes, EditJson(json, n => { n["model"]!["species"]![0]!["symbol"] = "Ne"; n["export"]!["extxyz"]!["species"] = new JsonArray("Ne"); })));
        Assert.Contains("not the symbols of model.species", Mismatch(bytes, EditJson(json, n => n["export"]!["extxyz"]!["species"] = new JsonArray("Ne"))));
        Assert.Contains("species is not an array", Mismatch(bytes, EditJson(json, n => n["export"]!["extxyz"]!["species"] = "Ar")));
        Assert.Contains("plan.lowTemperatureK does not follow", Mismatch(bytes, EditJson(json, n => n["plan"]!["lowTemperatureK"] = Math.BitIncrement(source.Plan.LowTemperatureK))));
        Assert.Contains("plan.pressureEvPerA3 does not follow", Mismatch(bytes, EditJson(json, n => n["plan"]!["pressureEvPerA3"] = Math.BitIncrement(source.Plan.PressureEvPerA3))));
        Assert.Contains("plan.timeStepFs does not follow", Mismatch(bytes, EditJson(json, n => n["plan"]!["timeStepFs"] = Math.BitIncrement(source.Plan.TimeStepFs))));
        Assert.Contains("plan.atomCount 257", Mismatch(bytes, EditJson(json, n => n["plan"]!["atomCount"] = 257)));
        Assert.Contains("has base 0, through 45", Mismatch(bytes, EditJson(json, n => n["segments"]![1]!["baseStep"] = 0)));
        var text = Encoding.ASCII.GetString(bytes);
        var low = $" rp_target_K={source.Plan.LowTemperatureK.ToString(CultureInfo.InvariantCulture)} rp_target_eVA3=";
        Assert.Contains(low, text);
        Assert.Contains("targets", Mismatch(Encoding.ASCII.GetBytes(text.Replace(low,
            $" rp_target_K={Math.BitIncrement(source.Plan.LowTemperatureK).ToString(CultureInfo.InvariantCulture)} rp_target_eVA3=")), json));

        //Assert.Throws<NotSupportedException>(() => Pair(bytes, Replace(json, "\"formatVersion\": 1", "\"formatVersion\": 2"))); // 261218Cl 変更前 (E4: 版 2 へ。版 1 も読まない)
        Assert.Throws<NotSupportedException>(() => Pair(bytes, Replace(json, "\"formatVersion\": 2", "\"formatVersion\": 3")));
        Assert.Throws<NotSupportedException>(() => Pair(bytes, Replace(json, "\"formatVersion\": 2", "\"formatVersion\": 1")));
        Assert.Contains("is not a ReciPro", Mismatch(bytes, Replace(json, "\"format\": \"ReciPro MD Sandbox trajectory\"", "\"format\": \"ReciPro\"")));
        Assert.Contains("not valid JSON", Mismatch(bytes, Replace(json, "\"formatVersion\": 2,", "\"formatVersion\": 2,\n  \"formatVersion\": 2,"))); // 261218Cl 変更 (E4): 版 2
        Assert.Contains("createdUtc", Mismatch(bytes, Replace(json, "2026-12-17T01:02:03.0000000Z", "2026-12-17T01:02:03Z")));
        Assert.Contains("GUID", Mismatch(bytes, Replace(json, $"\"id\": \"{ExportA:D}\"", $"\"id\": \"{ExportA.ToString("D").ToUpperInvariant()}\"")));
        Assert.Contains("frameCount", Mismatch(bytes, Replace(json, "\"frameCount\": 13", "\"frameCount\": 12")));
        Assert.Contains("selected in one place", Mismatch(bytes, EditJson(json, n => n["segments"]![1]!["selected"] = false)));
        Assert.Contains("consecutive frames", Mismatch(bytes, EditJson(json, n => n["segments"]![1]!["lastStep"] = 49)));
        Assert.Contains("consecutive frames", Mismatch(bytes, EditJson(json, n => n["segments"]![1]!["firstFrame"] = 3)));
        Assert.Contains("no frame but", Mismatch(bytes, EditJson(json, n =>
        {
            n["export"]!["selectedSegments"] = new JsonArray("low_equilibration", "high_equilibration", "high_statistics");
            n["segments"]![1]!["selected"] = false;
            n["segments"]![1]!["written"] = 0;
        })));
        //Assert.Contains("the manifest lists step 21", Mismatch(bytes, EditJson(json, n => // 261217Cl 変更前 (I51)
        Assert.Contains("keeps 5 frames", Mismatch(bytes, EditJson(json, n => // 261217Cl 変更 (I51-D D290): 窓の件数は歩だけで決まる (⌊(49 − 7)/7⌋ = 6)
        {
            n["segments"]![1]!["firstStep"] = 21;
            n["segments"]![1]!["lastStep"] = 49;
            n["segments"]![1]!["throughStep"] = 49;
        })));
        Assert.Contains("rpVersion", Mismatch(bytes, Replace(json, "\"rpVersion\": 1", "\"rpVersion\": 2")));
        Assert.Contains("createdUtc", Mismatch(bytes, Replace(json, "2026-12-17T01:02:03.0000000Z", "2026-12-17T01:02:03.0000000")));
        Assert.Contains("sha256", Mismatch(bytes, Replace(json, sha, sha[..^1])));
        Assert.Contains("sha256", Mismatch(bytes, Replace(json, sha, sha.ToUpperInvariant())));
        Assert.Contains("GUID", Mismatch(bytes, EditJson(json, n => n["run"]!["id"] = Guid.Empty.ToString("D"))));
        Assert.Contains("selectedSegments", Mismatch(bytes, EditJson(json, n =>
            n["export"]!["selectedSegments"] = new JsonArray("low_equilibration", "low_statistics", "low_statistics", "high_equilibration", "high_statistics"))));
        Assert.Contains("writes 5 of 6", Mismatch(bytes, EditJson(json, n => n["segments"]![1]!["retained"] = 6)));
        Assert.Contains("strides 14, 7", Mismatch(bytes, EditJson(json, n => n["segments"]![1]!["initialStride"] = 14)));
        Assert.Contains("has base 7, through 6", Mismatch(bytes, EditJson(json, n => n["segments"]![1]!["throughStep"] = 6)));
        //foreach (var (key, value) in ((string, long)[])[("throughStep", 40), ("lastFrame", 7), ("lastStep", 35)]) // 261217Cl 変更前 (I51)
        //    Assert.Contains("consecutive frames", Mismatch(bytes, EditJson(json, n => n["segments"]![1]![key] = value))); // 261217Cl 変更前 (I51)
        foreach (var (key, value, reason) in ((string, long, string)[])[("throughStep", 40, "keeps 5 frames"), ("lastFrame", 7, "consecutive frames"), ("lastStep", 35, "consecutive frames")])
            Assert.Contains(reason, Mismatch(bytes, EditJson(json, n => n["segments"]![1]![key] = value)));
        foreach (var (first, last) in ((long, long)[])[(7, 35), (15, 43)])
            Assert.Contains("consecutive frames", Mismatch(bytes, EditJson(json, n =>
            {
                n["segments"]![1]!["firstStep"] = first;
                n["segments"]![1]!["lastStep"] = last;
            })));
        // 変異試験で足した (A2a-2): 宣言の総数・区間の名前と間隔の取り違え (低温の平衡化だけの 1 枚、歩 7・間隔 7)・型と範囲・深さ・往復しない時刻・有限でない数・総数 0
        var part = TrajectoryExportLayout.Create(source, [RunSegment.LowStatistics], includeInitial: false, exportId: ExportA);
        Assert.Contains("declares 5 frames", Mismatch(Write(part).Bytes, json));
        var early = TrajectoryExportLayout.Create(source, [RunSegment.LowEquilibration], includeInitial: false, exportId: ExportA);
        var (earlyBytes, earlyResult) = Write(early);
        var earlyJson = Manifest(early, earlyResult);
        Pair(earlyBytes, earlyJson);
        Assert.Contains("lists step 7 of low_statistics (base 0", Mismatch(earlyBytes, EditJson(earlyJson, n =>
        {
            n["export"]!["selectedSegments"] = new JsonArray("low_statistics");
            n["segments"]!.AsArray().RemoveAt(1);
            n["segments"]![0]!["name"] = "low_statistics";
            n["results"] = new JsonArray(); // 261219Cl 追加 (I86-D D624): 結果の要約の窓の照合より先の、組の照合を見る
        })));
        //Assert.Contains("lists step 7 of low_equilibration (base 0, stride 1)", Mismatch(earlyBytes, EditJson(earlyJson, n => // 261217Cl 変更前 (I51)
        Assert.Contains("strides 1, 1", Mismatch(earlyBytes, EditJson(earlyJson, n => // 261217Cl 変更 (I51-D D290): 初めの間隔は配置の間隔 (7)
        {
            n["segments"]![0]!["initialStride"] = 1;
            n["segments"]![0]!["effectiveStride"] = 1;
        })));
        Assert.Contains("not a JSON object", Corrupt("[]"u8.ToArray()));
        Assert.Contains("not valid JSON", Corrupt(EditJson(json, n => n["deep"] = JsonNode.Parse("[[[[[[[[[[1]]]]]]]]]]"))));
        Assert.Contains("createdUtc", Corrupt(Replace(json, "2026-12-17T01:02:03.0000000Z", "2026-12-16T24:00:00.0000000Z")));
        Assert.Contains("timeStepFs is not a finite number", Corrupt(EditJson(json, n => n["plan"]!["timeStepFs"] = JsonNode.Parse("1e400"))));
        Assert.Contains("plan.atomCount 0", Corrupt(EditJson(json, n => n["plan"]!["atomCount"] = 0)));
        Assert.Contains("plan.atomCount 2147483648", Corrupt(EditJson(json, n => n["plan"]!["atomCount"] = 2147483648L)));
        Assert.Contains("frameCount is not an integer", Corrupt(EditJson(json, n => n["export"]!["frameCount"] = "13")));
        Assert.Contains("retained is not an int", Corrupt(EditJson(json, n => n["segments"]![0]!["retained"] = 2147483648L)));
        Assert.Contains("A segment of the manifest is not an object", Corrupt(EditJson(json, n => n["segments"]!.AsArray().Add(1))));
        Assert.Contains("strides 0, 0", Corrupt(EditJson(json, n =>
        {
            n["segments"]![1]!["initialStride"] = 0;
            n["segments"]![1]!["effectiveStride"] = 0;
        })));
        Assert.Contains("frameCount 0", Corrupt(EditJson(json, n =>
        {
            n["export"]!["includesInitial"] = false;
            n["export"]!["selectedSegments"] = new JsonArray();
            n["export"]!["frameCount"] = 0;
            foreach (var s in n["segments"]!.AsArray())
            {
                s!["selected"] = false;
                s["written"] = 0;
                foreach (var key in (string[])["firstFrame", "lastFrame", "firstStep", "lastStep"]) s[key] = null;
            }
        })));
        Assert.Contains("longer than", Assert.Throws<TrajectoryManifestException>(() => TrajectoryManifestReader.Read(new MemoryStream(json), json.Length - 1)).Message);
        TrajectoryManifestReader.Read(new MemoryStream(json), json.Length);

        // 261217Cl 追加 (I51-D D293・I51-P P252): JSON の大きさの上限は ExceedsLimit (照合にも渡せる)、破損は ExceedsLimit でない。読む前の取り消し
        Assert.True(Assert.Throws<TrajectoryManifestException>(() => TrajectoryManifestReader.Read(new MemoryStream(json), json.Length - 1)).ExceedsLimit);
        Assert.True(Assert.Throws<TrajectoryManifestException>(() => TrajectoryPairVerifier.Verify(new MemoryStream(bytes), new MemoryStream(json),
            maxManifestBytes: json.Length - 1)).ExceedsLimit);
        Assert.False(Assert.Throws<TrajectoryManifestException>(() => Pair(bytes, Replace(json, "\"frameCount\": 13", "\"frameCount\": 12"))).ExceedsLimit);
        Assert.Throws<OperationCanceledException>(() => TrajectoryManifestReader.Read(new MemoryStream(json), cancellation: new CancellationToken(true)));

        // 261217Cl 追加 (I51-D D289・I51-P P246): 質量は model と同じ (質量の列の無い Ar でも)
        //Assert.Contains("massU is not model.massU", Corrupt(EditJson(json, n => n["export"]!["extxyz"]!["massU"] = 40))); // 261218Cl 変更前 (E4: ここから 3 行)
        //Assert.Contains("massU is not model.massU", Corrupt(EditJson(json, n => n["export"]!["extxyz"]!["massU"] = -1)));
        //Assert.Contains("plan.timeStepFs does not follow", Corrupt(EditJson(json, n => n["model"]!["massU"] = 40)));
        // 261218Cl 変更 (多元素化 E4): 質量は種の配列
        Assert.Contains("massesU are not the masses of model.species", Corrupt(EditJson(json, n => n["export"]!["extxyz"]!["massesU"] = new JsonArray(40))));
        Assert.Contains("massesU are not the masses of model.species", Corrupt(EditJson(json, n => n["export"]!["extxyz"]!["massesU"] = new JsonArray(-1))));
        Assert.Contains("massesU are not the masses of model.species", Corrupt(EditJson(json, n => n["export"]!["extxyz"]!["massesU"] = new JsonArray(LennardJonesScale.Argon.MassU, 40))));
        Assert.Contains("plan.timeStepFs does not follow", Corrupt(EditJson(json, n => n["model"]!["species"]![0]!["massU"] = 40)));
        // 261217Cl 追加 (I51-P P247): 計画の換算値・模型・定数・乱数の種・観測の条件・必須の節
        Assert.Contains("plan.lowTemperatureK does not follow", Corrupt(EditJson(json, n => n["plan"]!["lowTemperature"] = source.Plan.LowTemperature * 1.25)));
        Assert.Contains("plan.timeStepFs does not follow", Corrupt(EditJson(json, n => n["plan"]!["timeStep"] = source.Plan.TimeStep * 1.5)));
        //Assert.Contains("plan.latticeConstantA does not follow", Corrupt(EditJson(json, n => n["model"]!["sigmaA"] = 3.406))); // 261218Cl 変更前 (E4)
        Assert.Contains("plan.latticeConstantA does not follow", Corrupt(EditJson(json, n => n["model"]!["species"]![0]!["sigmaA"] = 3.406)));
        // 261218Cl 追加 (多元素化 E4): 模型の種・異種の対・格子の検査
        Assert.Contains("model.species is not one or two objects", Corrupt(EditJson(json, n => n["model"]!["species"] = new JsonArray())));
        Assert.Contains("unlikePair of a single element is not null", Corrupt(EditJson(json, n => n["model"]!["unlikePair"] = new JsonObject())));
        Assert.Contains("not a valid plan", Corrupt(EditJson(json, n => n["model"]!["species"]![0]!["symbol"] = "ar")));
        Assert.Contains("plan.lattice 'fcc' is not a lattice kind", Corrupt(EditJson(json, n => n["plan"]!["lattice"] = "fcc")));
        Assert.Contains("not a valid plan", Corrupt(EditJson(json, n => n["plan"]!["lattice"] = "L12")));
        Assert.Contains("not a valid plan", Corrupt(EditJson(json, n => n["plan"]!["fractionB"] = 0.5)));
        Assert.Contains("plan.atomsPerCell", Corrupt(EditJson(json, n => n["plan"]!["atomsPerCell"] = 2)));
        Assert.Contains("plan.speciesCounts", Corrupt(EditJson(json, n => n["plan"]!["speciesCounts"] = new JsonArray(255))));
        Assert.Contains("not a valid plan", Corrupt(EditJson(json, n => n["plan"]!["highTemperature"] = source.Plan.LowTemperature)));
        Assert.Contains("not a valid plan", Corrupt(EditJson(json, n => n["observation"]!["pairIds"] = new JsonArray(1, 1))));
        Assert.Contains("pairIds", Corrupt(EditJson(json, n => n["observation"]!["pairIds"] = new JsonArray(1, 257))));
        Assert.Contains("pairIds", Corrupt(EditJson(json, n => n["observation"]!["pairIds"] = new JsonArray(1))));
        Assert.Contains("pairIds", Corrupt(EditJson(json, n => n["observation"]!["pairIds"] = new JsonArray(0, 2))));
        Assert.Contains("pairIds", Corrupt(EditJson(json, n => n["observation"]!["pairIds"] = new JsonArray(1, 2, 3)))); // 261217Cl 追加 (I52-D D303)
        // 261217Cl 追加 (I52-D D300・I52-P P256): 配置の間隔 0 (K・最初の窓の 2 つの間隔も 0) は 0 での割り算の前に拒む
        Assert.Contains("observation.configurationStride is 0", Corrupt(EditJson(json, n =>
        {
            (n["observation"]!["configurationStride"], n["observation"]!["configurationFramesPerSegment"]) = (0, 0);
            (n["segments"]![0]!["initialStride"], n["segments"]![0]!["effectiveStride"]) = (0, 0);
        })));
        // 261217Cl 追加 (I52-D D302・I52-P P257): 標本数は ⌊(終わり − b)/観測の間隔⌋ (低温の統計の窓 b = 7〜45: 熱力学 5 歩ごと 7 件・構造 10 歩ごと 3 件)
        Assert.Contains("has 8 thermodynamic and 3 structural samples", Corrupt(EditJson(json, n => n["segments"]![1]!["thermodynamicSamples"] = 8)));
        Assert.Contains("has 7 thermodynamic and 4 structural samples", Corrupt(EditJson(json, n => n["segments"]![1]!["structuralSamples"] = 4)));
        Assert.Contains("has 9223372036854775807 thermodynamic", Corrupt(EditJson(json, n => n["segments"]![1]!["thermodynamicSamples"] = long.MaxValue)));
        Assert.Contains("the window holds 9 and 3 at strides 4 and 10", Corrupt(EditJson(json, n => n["observation"]!["thermodynamicStride"] = 4)));
        Assert.Contains("the window holds 7 and 4 at strides 5 and 9", Corrupt(EditJson(json, n => n["observation"]!["structuralStride"] = 9)));
        // 261217Cl 追加 (I52-D D301): 窓の b は前の窓の b より真に大きい (低温の平衡化を b = 0〜0 の 0 件の窓にして、低温の統計の b も 0 に)
        Assert.Contains("has base 0, through 45 and strides 7, 7 at generation 0 (configuration stride 7, previous window from 0 through 0", Corrupt(EditJson(json, n =>
        {
            var s = n["segments"]![0]!;
            (s["throughStep"], s["retained"], s["written"], s["thermodynamicSamples"], s["structuralSamples"]) = (0, 0, 0, 0, 0);
            s["firstFrame"] = null;
            s["lastFrame"] = null;
            s["firstStep"] = null;
            s["lastStep"] = null;
            s["meanLatticeConstantA"] = null;
            n["segments"]![1]!["baseStep"] = 0;
        })));
        Assert.Contains("configurationFramesPerSegment", Corrupt(EditJson(json, n => n["observation"]!["configurationBudgetBytes"] = 2 * Budget(64))));
        Assert.Contains("random.seed", Corrupt(EditJson(json, n => n["random"]!["seed"] = "0" + source.Plan.Seed.ToString(CultureInfo.InvariantCulture))));
        Assert.Contains("random.seed", Corrupt(EditJson(json, n => n["random"]!["seed"] = "-1")));
        Assert.Contains("algorithmVersion", Corrupt(EditJson(json, n => n["model"]!["algorithmVersion"] = 0)));
        Assert.Contains("algorithmVersion", Corrupt(EditJson(json, n => n["random"]!["algorithmVersion"] = 0)));
        Assert.Contains("plan.highTemperatureK does not follow", Corrupt(EditJson(json, n => n["plan"]!["highTemperatureK"] = Math.BitIncrement(source.Plan.HighTemperatureK))));
        Assert.Contains("plan.latticeConstantA does not follow", Corrupt(EditJson(json, n => n["plan"]!["latticeConstantA"] = Math.BitIncrement(source.Plan.LatticeConstantA))));
        Assert.Contains("are out of order", Corrupt(EditJson(json, n => n["run"]!["lastObservedStep"] = 89)));
        foreach (var section in (string[])["model", "random", "constants", "observation", "results"])
            Assert.Contains($"has no {section}", Corrupt(EditJson(json, n => n.AsObject().Remove(section))));
        Assert.Throws<NotSupportedException>(() => TrajectoryManifestReader.Read(new MemoryStream(EditJson(json, n =>
            n["constants"]!["boltzmannEvPerK"] = Math.BitIncrement(PhysicalConstants.BoltzmannEvPerK)))));
        Assert.Throws<NotSupportedException>(() => TrajectoryManifestReader.Read(new MemoryStream(EditJson(json, n => n["constants"]!["codata"] = "CODATA 2018"))));
        // 261217Cl 追加 (I51-D D290・D291・I51-P P248): 窓の件数・世代・重なり・捕捉の上限・標本数・ā・最後の歩・実行の歩の順 (D265: 窓は b 0・7・45・52、終わり 7・45・52・90)
        Assert.Contains("keeps 5 frames", Corrupt(EditJson(json, n => n["segments"]![1]!["throughStep"] = 52)));
        //Assert.Contains("high_equilibration has base 45", Corrupt(EditJson(json, n => n["segments"]![1]!["throughStep"] = 48))); // 261217Cl 変更前 (I52)
        // 261217Cl 変更 (I52-P P257): 終わり 48 の窓の標本数 (⌊41/5⌋ = 8・⌊41/10⌋ = 4) もそろえて、次の窓との重なりで拒む
        Assert.Contains("high_equilibration has base 45", Corrupt(EditJson(json, n =>
        {
            var s = n["segments"]![1]!;
            (s["throughStep"], s["thermodynamicSamples"], s["structuralSamples"]) = (48, 8, 4);
        })));
        Assert.Contains("capture limit 90", Corrupt(EditJson(json, n => n["segments"]![3]!["throughStep"] = 94)));
        Assert.Contains("at generation 1", Corrupt(EditJson(json, n => n["segments"]![1]!["generation"] = 1)));
        Assert.Contains("at generation -1", Corrupt(EditJson(json, n => n["segments"]![1]!["generation"] = -1)));
        Assert.Contains("-1 thermodynamic", Corrupt(EditJson(json, n => n["segments"]![1]!["thermodynamicSamples"] = -1)));
        Assert.Contains("-1 structural", Corrupt(EditJson(json, n => n["segments"]![1]!["structuralSamples"] = -1)));
        Assert.Contains("mean lattice constant null", Corrupt(EditJson(json, n => n["segments"]![1]!["meanLatticeConstantA"] = null)));
        Assert.Contains("mean lattice constant 0", Corrupt(EditJson(json, n => n["segments"]![1]!["meanLatticeConstantA"] = 0)));
        Assert.Contains("export.lastStep", Corrupt(EditJson(json, n => n["export"]!["lastStep"] = 0)));
        Assert.Contains("capture limit none", Corrupt(EditJson(json, n => n["run"]!["throughStep"] = null)));
        Assert.Contains("capture limit 6", Corrupt(EditJson(json, n => n["run"]!["throughStep"] = 6)));
        Assert.Contains("run.completedStep", Corrupt(EditJson(json, n => n["run"]!["completedStep"] = 80)));
        Assert.Contains("keeps 123", Corrupt(EditJson(earlyJson, n => n["segments"]![3]!["retained"] = 123)));
        Assert.Contains("keeps 2 frames", Corrupt(EditJson(earlyJson, n =>
        {
            n["segments"]![3]!["generation"] = 1;
            n["segments"]![3]!["effectiveStride"] = 14;
            n["segments"]![3]!["retained"] = 2;
        })));
        Assert.Contains("strides 4611686018427387904", Corrupt(EditJson(earlyJson, n =>
        {
            n["segments"]![0]!["initialStride"] = 1L << 62;
            n["segments"]![0]!["effectiveStride"] = 1L << 62;
        })));
        // 捕捉の上限ちょうど (歩 52) から始まる 0 件の窓は捕捉に入らない (TrajectoryExportSource と同じ。件数・番号・最後の歩は整合させても)
        Assert.Contains("has base 52, through 52", Corrupt(EditJson(json, n =>
        {
            n["run"]!["throughStep"] = 52;
            var s = n["segments"]![3]!;
            (s["throughStep"], s["retained"], s["written"]) = (52, 0, 0);
            s["firstFrame"] = null;
            s["lastFrame"] = null;
            s["firstStep"] = null;
            s["lastStep"] = null;
            (n["export"]!["frameCount"], n["export"]!["lastStep"]) = (8, 52);
        })));
        // 世代 40 の実効の間隔 7·2^40 は形として正しく (Int128 で求める)、件数で拒む
        Assert.Contains("keeps 5 frames", Corrupt(EditJson(json, n =>
        {
            (n["segments"]![1]!["generation"], n["segments"]![1]!["effectiveStride"]) = (40, 7L << 40);
        })));
        Assert.Contains("A result of the manifest is not an object", Corrupt(EditJson(json, n => n["results"] = new JsonArray(1))));
        // 261219Cl 追加 (A3a、I84-D D594): 結果の要約の確定・版・歩の食い違いを拒む
        static JsonObject Summary(long through, long end, bool complete, long? version) => new()
        {
            ["segment"] = "low_statistics", ["baseStep"] = 10, ["throughStep"] = through, ["endStep"] = end, ["complete"] = complete, ["version"] = version, ["beyondCapture"] = false,
        };
        Assert.Contains("through 20, end 30, complete True", Corrupt(EditJson(json, n => n["results"] = new JsonArray(Summary(20, 30, true, 1)))));
        Assert.Contains("complete True and version none", Corrupt(EditJson(json, n => n["results"] = new JsonArray(Summary(30, 30, true, null)))));
        Assert.Contains("complete False and version 2", Corrupt(EditJson(json, n => n["results"] = new JsonArray(Summary(20, 30, false, 2)))));
        Assert.Contains("through 40, end 30", Corrupt(EditJson(json, n => n["results"] = new JsonArray(Summary(40, 30, false, null)))));
        // 261217Cl 追加 (I51-D D292・I51-P P251): 不正な UTF-8 と孤立したサロゲート (未知の項目・キーでも)
        Assert.Contains("not valid UTF-8", Corrupt([.. json[..1], .. "\n  \"x\": \""u8, 0xFF, .. "\","u8, .. json[1..]]));
        Assert.Contains("not valid Unicode", Corrupt(Replace(json, "\"format\": \"ReciPro", "\"x\": \"\\uD800\",\n  \"format\": \"ReciPro")));
        Assert.Contains("not valid Unicode", Corrupt(Replace(json, "\"format\": \"ReciPro", "\"\\uDC00\": 1,\n  \"format\": \"ReciPro")));

        var frames = SplitFrames(Encoding.ASCII.GetString(bytes));
        Assert.Throws<ExtxyzFormatException>(() => Pair(Encoding.ASCII.GetBytes(Join(frames.Take(12))), json));
    }

    /// <summary>失敗を差し込むファイルの操作 (Fail = "create:extxyz" など。名前に .extxyz を含むものが extxyz、ほかが JSON)</summary>
    sealed class InjectedFiles : TrajectoryFileOperations
    {
        public string? Fail { get; init; }
        public bool FailDelete { get; init; }
        public Action<string>? OnCreate { get; init; }
        public Action<string>? OnClosed { get; init; } // 261218Cl 追加 (I67-D D454): 閉じた直後 (Flush・Dispose が成功した後)
        public List<string> Deleted { get; } = [];
        public List<string> CreatedPaths { get; } = [];
        public Action<string, string>? BeforeMove { get; init; }
        public List<(string From, string To)> Moved { get; } = [];
        //public bool FailRead { get; init; } // 261217Cl 変更前 (I52-D D299): 取り下げ (中身の確認) を使わない
        //public override bool HasContent(string path, long bytes, byte[] sha256) => FailRead ? throw new IOException("Injected read failure.") : base.HasContent(path, bytes, sha256);
        public int Created { get; private set; }

        /// <summary>Fail はコンマで区切って複数を指定できる (例: "write:json,dispose:json")</summary>
        bool Fails(string what) => Fail?.Split(',').Contains(what) == true;

        //static string Kind(string path) => Path.GetFileName(path).Contains(".extxyz") ? "extxyz" : "json"; // 261218Cl 変更前 (I67-D D455: 実際の名前 run.extxyz.json を extxyz と見ていた)
        static string Kind(string path) => Path.GetFileName(path).Contains(".json") ? "json" : "extxyz";

        public override Stream CreateNew(string path)
        {
            OnCreate?.Invoke(Kind(path));
            Created++;
            CreatedPaths.Add(path);
            if (Fails("create:" + Kind(path))) throw new IOException("Injected create failure.");
            return new Tracked(base.CreateNew(path), Kind(path), this);
        }

        public override void Flush(Stream stream)
        {
            var tracked = (Tracked)stream;
            if (Fails("flush:" + tracked.Kind)) throw new IOException("Injected flush failure.");
            base.Flush(tracked.Inner);
        }

        public override void Move(string from, string to)
        {
            BeforeMove?.Invoke(from, to);
            if (Fails("move:" + Kind(to))) throw new IOException("Injected move failure.");
            base.Move(from, to);
            Moved.Add((from, to));
        }

        public override void Delete(string path)
        {
            Deleted.Add(path);
            if (FailDelete) throw new IOException("Injected delete failure.");
            base.Delete(path);
        }

        public sealed class Tracked(Stream inner, string kind, InjectedFiles owner) : Stream
        {
            public Stream Inner => inner;
            public string Kind => kind;
            public override bool CanRead => false;
            public override bool CanSeek => false;
            public override bool CanWrite => true;
            public override long Length => inner.Length;
            public override long Position { get => inner.Position; set => throw new NotSupportedException(); }
            public override void Flush() => inner.Flush();
            public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();
            public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
            public override void SetLength(long value) => throw new NotSupportedException();
            public override void Write(byte[] buffer, int offset, int count) => Write(buffer.AsSpan(offset, count));

            public override void Write(ReadOnlySpan<byte> buffer)
            {
                if (owner.Fails("write:" + kind)) throw new IOException("Injected write failure.");
                inner.Write(buffer);
            }

            protected override void Dispose(bool disposing)
            {
                base.Dispose(disposing);
                if (!disposing) return;
                inner.Dispose();
                if (owner.Fails("dispose:" + kind)) throw new IOException("Injected dispose failure.");
                owner.OnClosed?.Invoke(kind); // 261218Cl 追加 (I67-D D454)
            }
        }
    }

    /// <summary>I48-D D260・I48-P P234・I49-D §5: 公開は 2 つのファイル (中身は Stream に書いたものとバイトで同じ、JSON のファイル名は extxyz の名前) を作り、照合が通る。
    /// 既にある名前は上書きせずに IOException、同じパス・フレームの無い書き出しは何も作らない。作る・出す・閉じる・名前を変えるの各段の失敗と、JSON を作る間の取り消しの後は、
    /// 一時ファイルも公開した extxyz も残らない。片付けの失敗は元の例外を隠さない。
    /// 261217Cl 変更 (I52-D D299・I52-P P255・I53-D D305・I53-P P260): ただし JSON の公開 (名前の変更) に失敗したときは、公開した extxyz を消さずに残し、
    /// 元の例外の Data[LeftPathsKey] で知らせる (別の公開が同じ名前に置いた組や、外の処理が入れ替えたファイルにも触れない)</summary>
    [Fact]
    //public void PublishLeavesBothFilesOrNothing() // 261217Cl 変更前 (I53)
    public void PublishLeavesBothFilesOrReportsWhatRemains()
    {
        var (_, source, layout, bytes, _, json) = Completed();
        var dir = Directory.CreateTempSubdirectory("recipro-md-export-").FullName;
        string[] Names() => Directory.GetFiles(dir).Select(f => Path.GetFileName(f)).Order(StringComparer.Ordinal).ToArray();
        try
        {
            var (x, j) = (Path.Combine(dir, "run.extxyz"), Path.Combine(dir, "run.json"));
            var published = TrajectoryExportFiles.Publish(layout, x, j, Created);
            Assert.Equal((x, j, (long)bytes.Length, (long)json.Length, Created.UtcDateTime), (published.ExtxyzPath, published.ManifestPath, published.Extxyz.Bytes,
                published.ManifestBytes, published.CreatedUtc));
            Assert.Equal(bytes, File.ReadAllBytes(x));
            Assert.Equal(json, File.ReadAllBytes(j));
            Assert.Equal(["run.extxyz", "run.json"], Names());
            Assert.Equal(ExportA, TrajectoryExportFiles.Verify(x, j).ExportId);
            Assert.True(Assert.Throws<TrajectoryManifestException>(() => TrajectoryExportFiles.Verify(x, j, maxManifestBytes: json.Length - 1)).ExceedsLimit); // 261217Cl 追加 (I51-D D293)

            Assert.Throws<IOException>(() => TrajectoryExportFiles.Publish(layout, Path.Combine(dir, "other.extxyz"), j, Created));
            Assert.Throws<IOException>(() => TrajectoryExportFiles.Publish(layout, x, Path.Combine(dir, "other.json"), Created));
            Assert.Throws<ArgumentException>(() => TrajectoryExportFiles.Publish(layout, Path.Combine(dir, "same"), Path.Combine(dir, "SAME"), Created));
            var empty = TrajectoryExportLayout.Create(source, [], includeInitial: false, exportId: ExportA);
            var counting = new InjectedFiles();
            Assert.Throws<InvalidOperationException>(() => TrajectoryExportFiles.Publish(empty, Path.Combine(dir, "e.extxyz"), Path.Combine(dir, "e.json"), Created, files: counting));
            Assert.Throws<IOException>(() => TrajectoryExportFiles.Publish(layout, Path.Combine(dir, "other.extxyz"), j, Created, files: counting));
            Assert.Throws<IOException>(() => TrajectoryExportFiles.Publish(layout, x, Path.Combine(dir, "other.json"), Created, files: counting));
            Assert.Equal(0, counting.Created);
            Assert.Equal(json, File.ReadAllBytes(j));
            Assert.Equal(["run.extxyz", "run.json"], Names());

            // 失敗の段・出る例外 (書き込みの失敗の後の閉じる失敗は飲んで、書き込みの失敗を出す)・片付けで消すもの (自分の一時ファイルと、JSON の公開に失敗したときの公開した extxyz。
            // 名前を変えた一時ファイルは消さない)
            // 261217Cl 変更 (I53-D D305): 片付けで消すのは名前を変える前の自分の一時ファイルだけ (公開した extxyz は消さない)
            // 261217Cl 変更前 (I52): 「JSON の公開に失敗したら、公開した extxyz は自分専用の名前へ移してから消す」(I51) の段ごとの試験
            //foreach (var (fail, message, deleted) in ((string, string, int)[])[("create:extxyz", "create", 0), ("create:json", "create", 1), ("write:extxyz", "write", 1),
            //    ("write:json", "write", 2), ("write:json,dispose:json", "write", 2), ("flush:extxyz", "flush", 1), ("flush:json", "flush", 2), ("dispose:extxyz", "dispose", 1),
            //    ("dispose:json", "dispose", 2), ("move:extxyz", "move", 2), ("move:json", "move", 2)])
            //{
            //    var files = new InjectedFiles { Fail = fail };
            //    var e = Assert.Throws<IOException>(() => TrajectoryExportFiles.Publish(layout, Path.Combine(dir, "f.extxyz"), Path.Combine(dir, "f.json"), Created, files: files));
            //    Assert.StartsWith($"Injected {message}", e.Message);
            //    Assert.Equal(["run.extxyz", "run.json"], Names());
            //    Assert.Equal(deleted, files.Deleted.Count);
            //    Assert.Equal(fail == "move:json", files.Moved.Any(m => m.From == Path.Combine(dir, "f.extxyz")));
            //    Assert.DoesNotContain(Path.Combine(dir, "f.extxyz"), files.Deleted);
            //}
            // 261217Cl 変更 (I52-D D299・I52-P P255): JSON の公開に失敗したら、公開した extxyz は消さずに残し、例外の Data で知らせる (ほかの段では何も残らない)
            foreach (var (fail, message, deleted) in ((string, string, int)[])[("create:extxyz", "create", 0), ("create:json", "create", 1), ("write:extxyz", "write", 1),
                ("write:json", "write", 2), ("write:json,dispose:json", "write", 2), ("flush:extxyz", "flush", 1), ("flush:json", "flush", 2), ("dispose:extxyz", "dispose", 1),
                ("dispose:json", "dispose", 2), ("move:extxyz", "move", 2), ("move:json", "move", 1)])
            {
                var files = new InjectedFiles { Fail = fail };
                var f = Path.Combine(dir, "f.extxyz");
                var e = Assert.Throws<IOException>(() => TrajectoryExportFiles.Publish(layout, f, Path.Combine(dir, "f.json"), Created, files: files));
                Assert.StartsWith($"Injected {message}", e.Message);
                Assert.Equal(deleted, files.Deleted.Count);
                Assert.DoesNotContain(f, files.Deleted);
                Assert.DoesNotContain(files.Moved, m => m.From == f);
                if (fail == "move:json")
                {
                    Assert.Equal([f], Assert.IsType<string[]>(e.Data[TrajectoryExportFiles.LeftPathsKey]));
                    Assert.Equal(bytes, File.ReadAllBytes(f));
                    File.Delete(f);
                }
                else Assert.Null(e.Data[TrajectoryExportFiles.LeftPathsKey]);
                Assert.Equal(["run.extxyz", "run.json"], Names());
            }
            using (var cancel = new CancellationTokenSource())
            {
                var cancelling = new InjectedFiles { OnCreate = kind => { if (kind == "json") cancel.Cancel(); } };
                Assert.Throws<OperationCanceledException>(() => TrajectoryExportFiles.Publish(layout, Path.Combine(dir, "c.extxyz"), Path.Combine(dir, "c.json"), Created, cancel.Token, cancelling));
                Assert.Equal(["run.extxyz", "run.json"], Names());
                Assert.Equal(2, cancelling.Deleted.Count);
            }
            var stubborn = new InjectedFiles { Fail = "move:json", FailDelete = true };
            //Assert.StartsWith("Injected move", Assert.Throws<IOException>(() => TrajectoryExportFiles.Publish(layout, Path.Combine(dir, "g.extxyz"), Path.Combine(dir, "g.json"), Created, // 261217Cl 変更前 (I51)
            //    files: stubborn)).Message);
            //Assert.Contains(Path.Combine(dir, "g.extxyz"), stubborn.Deleted);
            // 261217Cl 変更 (I51-D D288): 消せなかった 2 つ (JSON の一時ファイルと、自分専用の名前へ移した extxyz) は例外の Data で知らせる
            // 261217Cl 変更 (I52-D D299): 2 つは消せなかった JSON の一時ファイルと、消さずに残した公開済みの extxyz
            var stubbornError = Assert.Throws<IOException>(() => TrajectoryExportFiles.Publish(layout, Path.Combine(dir, "g.extxyz"), Path.Combine(dir, "g.json"), Created,
                files: stubborn));
            Assert.StartsWith("Injected move", stubbornError.Message);
            var left = Assert.IsType<string[]>(stubbornError.Data[TrajectoryExportFiles.LeftPathsKey]);
            Assert.Equal(2, left.Length);
            Assert.All(left, p => Assert.True(File.Exists(p)));
            Assert.Contains(Path.Combine(dir, "g.extxyz"), left);
            Assert.DoesNotContain(Path.Combine(dir, "g.extxyz"), stubborn.Deleted);

            // 変異試験で足した (A2a-2): 始める前の取り消しは何も作らない。公開先の名前のフォルダも既にある名前。一時ファイルは公開先と同じフォルダの . で始まる名前
            using (var cancelled = new CancellationTokenSource())
            {
                cancelled.Cancel();
                var idle = new InjectedFiles();
                Assert.Throws<OperationCanceledException>(() => TrajectoryExportFiles.Publish(layout, Path.Combine(dir, "k.extxyz"), Path.Combine(dir, "k.json"), Created, cancelled.Token, idle));
                Assert.Equal(0, idle.Created);
            }
            Directory.CreateDirectory(Path.Combine(dir, "d.extxyz"));
            var blocked = new InjectedFiles();
            Assert.Contains("already exists", Assert.Throws<IOException>(() => TrajectoryExportFiles.Publish(layout, Path.Combine(dir, "d.extxyz"), Path.Combine(dir, "d.json"), Created,
                files: blocked)).Message);
            Assert.Equal(0, blocked.Created);
            var tracking = new InjectedFiles();
            TrajectoryExportFiles.Publish(layout, Path.Combine(dir, "t.extxyz"), Path.Combine(dir, "t.json"), Created, files: tracking);
            Assert.All(tracking.CreatedPaths, p => Assert.Equal(dir, Path.GetDirectoryName(p)));
            Assert.Equal([".t.extxyz.", ".t.json."], tracking.CreatedPaths.Select(p => Path.GetFileName(p)[..^36]));
            Assert.Equal(bytes, File.ReadAllBytes(Path.Combine(dir, "t.extxyz")));

            // 261217Cl 追加 (I51-D D288・I51-P P250): JSON の公開の直前に、別の処理が公開した extxyz を別の名前へ移し、同じ名前に別のファイルを置いた。
            // 取り下げはそのファイルを消さない (中身が違うので元の名前へ戻す)。自分の extxyz は移された先に残る
            // 261217Cl 変更 (I52-D D299・I52-P P255): 公開した名前のファイルには触れず、その名前を Data で知らせる
            var race = Directory.CreateDirectory(Path.Combine(dir, "race")).FullName;
            // 割り込んだファイルは自分の extxyz と同じ長さで中身が 1 バイト違う (長さでなく SHA-256 で見分ける)
            var (raceExtxyz, raceJson, moved) = (Path.Combine(race, "r.extxyz"), Path.Combine(race, "r.json"), Path.Combine(race, "own.moved"));
            var intruder = (byte[])bytes.Clone();
            intruder[0] ^= 1;
            var intruding = new InjectedFiles
            {
                Fail = "move:json",
                BeforeMove = (_, to) =>
                {
                    if (to != raceJson) return;
                    File.Move(raceExtxyz, moved);
                    File.WriteAllBytes(raceExtxyz, intruder);
                },
            };
            //Assert.StartsWith("Injected move", Assert.Throws<IOException>(() => TrajectoryExportFiles.Publish(layout, raceExtxyz, raceJson, Created, files: intruding)).Message); // 261217Cl 変更前 (I52)
            var raceError = Assert.Throws<IOException>(() => TrajectoryExportFiles.Publish(layout, raceExtxyz, raceJson, Created, files: intruding));
            Assert.StartsWith("Injected move", raceError.Message);
            Assert.Equal([raceExtxyz], Assert.IsType<string[]>(raceError.Data[TrajectoryExportFiles.LeftPathsKey]));
            Assert.Equal(intruder, File.ReadAllBytes(raceExtxyz));
            Assert.Equal(bytes, File.ReadAllBytes(moved));
            Assert.Equal(["own.moved", "r.extxyz"], Directory.GetFiles(race).Select(f => Path.GetFileName(f)).Order(StringComparer.Ordinal));

            // 261217Cl 変更前 (I52-D D299・I52-P P255): 取り下げ (元の名前へ戻せない・自分専用の名前へ移せない・移したファイルを読めない) の試験。取り下げは使わない
            //var back = Directory.CreateDirectory(Path.Combine(dir, "back")).FullName;
            //var (backExtxyz, backJson) = (Path.Combine(back, "b.extxyz"), Path.Combine(back, "b.json"));
            //var intruded = false;
            //var unreturned = new InjectedFiles
            //{
            //    Fail = "move:json",
            //    BeforeMove = (_, to) =>
            //    {
            //        if (to == backJson)
            //        {
            //            File.Move(backExtxyz, Path.Combine(back, "own.moved"));
            //            File.WriteAllBytes(backExtxyz, intruder);
            //            intruded = true;
            //        }
            //        else if (intruded && to == backExtxyz) throw new IOException("Injected move-back failure.");
            //    },
            //};
            //var backError = Assert.Throws<IOException>(() => TrajectoryExportFiles.Publish(layout, backExtxyz, backJson, Created, files: unreturned));
            //var backLeft = Assert.Single(Assert.IsType<string[]>(backError.Data[TrajectoryExportFiles.LeftPathsKey]));
            //Assert.Equal(intruder, File.ReadAllBytes(backLeft));
            //Assert.False(File.Exists(backExtxyz));
            //Assert.Equal(bytes, File.ReadAllBytes(Path.Combine(back, "own.moved")));
            //var stuckDir = Directory.CreateDirectory(Path.Combine(dir, "stuck")).FullName;
            //var stuckExtxyz = Path.Combine(stuckDir, "s.extxyz");
            //var stuck = new InjectedFiles
            //{
            //    Fail = "move:json",
            //    BeforeMove = (from, _) =>
            //    {
            //        if (from == stuckExtxyz) throw new IOException("Injected move-aside failure.");
            //    },
            //};
            //var stuckError = Assert.Throws<IOException>(() => TrajectoryExportFiles.Publish(layout, stuckExtxyz, Path.Combine(stuckDir, "s.json"), Created, files: stuck));
            //Assert.StartsWith("Injected move", stuckError.Message);
            //Assert.Equal([stuckExtxyz], Assert.IsType<string[]>(stuckError.Data[TrajectoryExportFiles.LeftPathsKey]));
            //Assert.Equal(["s.extxyz"], Directory.GetFiles(stuckDir).Select(f => Path.GetFileName(f)));
            //var unreadDir = Directory.CreateDirectory(Path.Combine(dir, "unread")).FullName;
            //var unread = new InjectedFiles { Fail = "move:json", FailRead = true };
            //var unreadError = Assert.Throws<IOException>(() => TrajectoryExportFiles.Publish(layout, Path.Combine(unreadDir, "u.extxyz"), Path.Combine(unreadDir, "u.json"), Created,
            //    files: unread));
            //var unreadLeft = Assert.Single(Assert.IsType<string[]>(unreadError.Data[TrajectoryExportFiles.LeftPathsKey]));
            //Assert.EndsWith(".tmp", unreadLeft);
            //Assert.Equal(bytes, File.ReadAllBytes(unreadLeft));
            //Assert.Equal([Path.GetFileName(unreadLeft)], Directory.GetFiles(unreadDir).Select(f => Path.GetFileName(f)));

            // 261217Cl 追加 (I52-D D299・I52-P P255): JSON の公開の直前に、別の処理が公開した extxyz を移し、別の公開 (同じ layout・同じ時刻 = 同じ中身) が同じ名前に
            // 2 つとも公開した。自分の JSON の公開は失敗する (名前がある) が、同じ中身の他者の extxyz は消さない (その組は照合が通る)。公開した名前は Data で知らせる
            var twin = Directory.CreateDirectory(Path.Combine(dir, "twin")).FullName;
            var (twinExtxyz, twinJson) = (Path.Combine(twin, "w.extxyz"), Path.Combine(twin, "w.json"));
            var twinning = new InjectedFiles
            {
                BeforeMove = (_, to) =>
                {
                    if (to != twinJson) return;
                    File.Move(twinExtxyz, Path.Combine(twin, "own.moved"));
                    TrajectoryExportFiles.Publish(layout, twinExtxyz, twinJson, Created);
                },
            };
            var twinError = Assert.Throws<IOException>(() => TrajectoryExportFiles.Publish(layout, twinExtxyz, twinJson, Created, files: twinning));
            Assert.Equal([twinExtxyz], Assert.IsType<string[]>(twinError.Data[TrajectoryExportFiles.LeftPathsKey]));
            Assert.Equal(ExportA, TrajectoryExportFiles.Verify(twinExtxyz, twinJson).ExportId);
            Assert.Equal(bytes, File.ReadAllBytes(Path.Combine(twin, "own.moved")));
            Assert.Equal(["own.moved", "w.extxyz", "w.json"], Directory.GetFiles(twin).Select(f => Path.GetFileName(f)).Order(StringComparer.Ordinal));

            // 261217Cl 追加 (I51-D D296): 230 文字の名前 (一時ファイルの名前は公開先の名前の先頭 64 文字まで)
            var longName = new string('n', 230);
            TrajectoryExportFiles.Publish(layout, Path.Combine(dir, longName + ".extxyz"), Path.Combine(dir, longName + ".json"), Created);
            Assert.Equal(bytes, File.ReadAllBytes(Path.Combine(dir, longName + ".extxyz")));
            // 切る位置がサロゲートの対の間なら 1 文字手前で切る (一時ファイルの名前に孤立したサロゲートを作らない)
            var surrogateName = new string('s', 63) + "\U0001F600x";
            var named = new InjectedFiles();
            TrajectoryExportFiles.Publish(layout, Path.Combine(dir, surrogateName + ".extxyz"), Path.Combine(dir, surrogateName + ".json"), Created, files: named);
            var strict = new UTF8Encoding(false, throwOnInvalidBytes: true);
            Assert.Equal(2, named.CreatedPaths.Count);
            Assert.All(named.CreatedPaths, p =>
            {
                strict.GetByteCount(p);
                Assert.StartsWith("." + new string('s', 63) + ".", Path.GetFileName(p));
            });
        }
        finally
        {
            Directory.Delete(dir, recursive: true);
        }
    }

    /// <summary>区間の一部 (低温と高温の統計) だけを歩 0 なしで選んだ書き出し: 選ばない窓も保持件数とともに JSON に載り、書いた件数 0・番号と歩は null、
    /// 選んだ窓の番号は 0 から続く。照合は通る。選ばない窓 (番号なし) と選んだ窓の順を入れ替えた JSON は区間の順の誤り</summary>
    [Fact]
    public void ManifestOfASelectionWithoutTheInitialFrame()
    {
        var (_, source, _, _, _, _) = Completed();
        var layout = TrajectoryExportLayout.Create(source, [RunSegment.HighStatistics, RunSegment.LowStatistics], includeInitial: false, exportId: ExportA);
        var (bytes, result) = Write(layout);
        var json = Manifest(layout, result);
        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;
        var export = root.GetProperty("export");
        Assert.Equal((false, 10L, 87L), (export.GetProperty("includesInitial").GetBoolean(), export.GetProperty("frameCount").GetInt64(), export.GetProperty("lastStep").GetInt64()));
        Assert.Equal(["low_statistics", "high_statistics"], export.GetProperty("selectedSegments").EnumerateArray().Select(e => e.GetString()!));
        var segments = root.GetProperty("segments").EnumerateArray().ToArray();
        Assert.Equal(["low_equilibration 0 1 - -", "low_statistics 5 5 0 4", "high_equilibration 0 1 - -", "high_statistics 5 5 5 9"], segments.Select(s =>
            $"{s.GetProperty("name").GetString()} {s.GetProperty("written").GetInt32()} {s.GetProperty("retained").GetInt32()} "
            + $"{(s.GetProperty("firstFrame").ValueKind == JsonValueKind.Null ? "-" : s.GetProperty("firstFrame").GetInt64())} "
            + $"{(s.GetProperty("lastFrame").ValueKind == JsonValueKind.Null ? "-" : s.GetProperty("lastFrame").GetInt64())}"));
        Assert.All(segments.Where(s => s.GetProperty("written").GetInt32() == 0), s => Assert.Equal((JsonValueKind.Null, JsonValueKind.Null, false),
            (s.GetProperty("firstStep").ValueKind, s.GetProperty("lastStep").ValueKind, s.GetProperty("selected").GetBoolean())));
        var m = Pair(bytes, json);
        Assert.Equal([RunSegment.LowStatistics, RunSegment.HighStatistics], m.SelectedSegments);
        Assert.Contains("segment order", Mismatch(bytes, EditJson(json, n =>
        {
            var list = n["segments"]!.AsArray();
            var first = list[0]!.DeepClone();
            list[0] = list[1]!.DeepClone();
            list[1] = first;
        })));
        // 変異試験で足した (A2a-2): 選ばない窓 (低温の平衡化) の重複・負の保持件数・負の b・番号と歩
        Assert.Contains("segment order", Mismatch(bytes, EditJson(json, n => n["segments"]!.AsArray().Insert(1, n["segments"]![0]!.DeepClone()))));
        Assert.Contains("writes 0 of -1", Mismatch(bytes, EditJson(json, n => n["segments"]![0]!["retained"] = -1)));
        Assert.Contains("has base -1", Mismatch(bytes, EditJson(json, n => n["segments"]![0]!["baseStep"] = -1)));
        foreach (var key in (string[])["firstFrame", "lastFrame", "firstStep", "lastStep"])
            Assert.Contains("no frame but", Mismatch(bytes, EditJson(json, n => n["segments"]![0]![key] = 7)));
    }

    /// <summary>JSON に非有限の値は書かない (合成の入力で格子定数が NaN の熱力学の標本 → ā が NaN): InvalidOperationException</summary>
    [Fact]
    public void ManifestRefusesNonFiniteValues()
    {
        var synthetic = Synthetic();
        var t = synthetic.Thermodynamic[0];
        var log = new SampleLog<TimelineThermodynamic>();
        log.Add(t with { Sample = t.Sample with { LatticeConstantA = double.NaN } });
        var source = new TrajectoryExportSource(RunA, synthetic.Plan, synthetic.Observation, null, null, HeatingPhase.LowStatistics, null, null, 2, 2, 2, null, null,
            synthetic.InitialConfiguration, synthetic.Configurations, log.View, default, [], []);
        var layout = TrajectoryExportLayout.Create(source, exportId: ExportA);
        var (_, result) = Write(layout);
        Assert.Contains("meanLatticeConstantA is non-finite", Assert.Throws<InvalidOperationException>(() => Manifest(layout, result)).Message);
    }

    /// <summary>変異試験で足した (A2a-2): 窓の標本の数と ā は窓の終わりまで (合成の入力: 窓は歩 2 まで、捕捉の上限と標本は歩 3 まで → 歩 3 の熱力学と構造の標本は数えない)。
    /// 熱力学の標本の無い窓の ā は null。ファイル名を渡さない JSON の fileName は null で、読み手も null を返す。どちらも照合は通る</summary>
    [Fact]
    public void ManifestCountsSamplesUpToTheWindowEnd()
    {
        var synthetic = Synthetic();
        var t = synthetic.Thermodynamic[0];
        var thermodynamic = new SampleLog<TimelineThermodynamic>();
        thermodynamic.Add(t);
        thermodynamic.Add(t with { Sample = t.Sample with { Step = 3, LatticeConstantA = 9.5 } });
        var structural = new SampleLog<TimelineStructural>();
        structural.Add(new TimelineStructural(RunSegment.LowStatistics, 0, new StructuralSample(2, 0.01, 2.5, 1, 1, 1)));
        structural.Add(new TimelineStructural(RunSegment.LowStatistics, 0, new StructuralSample(3, 0.02, 2.6, 1, 1, 1)));
        //var source = new TrajectoryExportSource(RunA, synthetic.Plan, synthetic.Observation, null, null, HeatingPhase.LowStatistics, null, null, 3, 3, 3, null, null, // 261217Cl 変更前 (I52)
        // 261217Cl 変更 (I52-P P257): 構造の標本 (歩 2) があるので、構造の間隔 2 の観測の条件で (窓 b = 0〜2 で熱力学・構造とも 1 件)
        var observed = new ObservationPlan(1, thermodynamicStride: 2, structuralStride: 2, configurationStride: 1, configurationBudgetBytes: 1 << 20);
        var source = new TrajectoryExportSource(RunA, synthetic.Plan, observed, null, null, HeatingPhase.LowStatistics, null, null, 3, 3, 3, null, null,
            synthetic.InitialConfiguration, synthetic.Configurations, thermodynamic.View, structural.View, [], []);
        var layout = TrajectoryExportLayout.Create(source, exportId: ExportA);
        var (bytes, result) = Write(layout);
        var json = Manifest(layout, result);
        using (var document = JsonDocument.Parse(json))
        {
            var w = Assert.Single(document.RootElement.GetProperty("segments").EnumerateArray().ToArray());
            Assert.Equal((2L, 1L, 1L), (w.GetProperty("throughStep").GetInt64(), w.GetProperty("thermodynamicSamples").GetInt64(), w.GetProperty("structuralSamples").GetInt64()));
            Assert.Equal(BitConverter.DoubleToInt64Bits(t.Sample.LatticeConstantA), DoubleBits(w.GetProperty("meanLatticeConstantA")));
        }
        Pair(bytes, json);

        //var bare = new TrajectoryExportSource(RunA, synthetic.Plan, synthetic.Observation, null, null, HeatingPhase.LowStatistics, null, null, 2, 2, 2, null, null, // 261217Cl 変更前 (I52)
        //    synthetic.InitialConfiguration, synthetic.Configurations, new SampleLog<TimelineThermodynamic>().View, default, [], []);
        // 261217Cl 変更 (I52-P P257): 標本の無い窓は、観測の間隔 3 (窓 b = 0〜2 で 0 件) の条件で
        var sparse = new ObservationPlan(1, thermodynamicStride: 3, structuralStride: 3, configurationStride: 1, configurationBudgetBytes: 1 << 20);
        var bare = new TrajectoryExportSource(RunA, synthetic.Plan, sparse, null, null, HeatingPhase.LowStatistics, null, null, 2, 2, 2, null, null,
            synthetic.InitialConfiguration, synthetic.Configurations, new SampleLog<TimelineThermodynamic>().View, default, [], []);
        var bareLayout = TrajectoryExportLayout.Create(bare, exportId: ExportA);
        var (bareBytes, bareResult) = Write(bareLayout);
        var bareJson = Manifest(bareLayout, bareResult, fileName: null);
        using (var document = JsonDocument.Parse(bareJson))
        {
            var w = Assert.Single(document.RootElement.GetProperty("segments").EnumerateArray().ToArray());
            Assert.Equal((0L, JsonValueKind.Null), (w.GetProperty("thermodynamicSamples").GetInt64(), w.GetProperty("meanLatticeConstantA").ValueKind));
            Assert.Equal(JsonValueKind.Null, document.RootElement.GetProperty("export").GetProperty("extxyz").GetProperty("fileName").ValueKind);
        }
        Assert.Null(Pair(bareBytes, bareJson).ExtxyzFileName);
    }

    /// <summary>261217Cl 追加 (I51-D D290・I51-P P248): 間引いた窓 (配置の間隔 1・上限 64 枚、平衡化 10 歩・統計 150 歩 → 統計の窓は世代 2・実効の間隔 4・37 枚) の JSON は、
    /// 件数の式 ⌊(終わり − b)/実効⌋ と最小の世代を満たし、照合が通る</summary>
    [Fact]
    public void ManifestOfThinnedWindows()
    {
        var plan = new StandardHeatingPlan(cellsPerEdge: 4, equilibrationSteps: 10, statisticsSteps: 150, extensionSteps: 11);
        var observation = new ObservationPlan(4, configurationStride: 1, configurationBudgetBytes: Budget(64));
        var x = new HeatingExperiment(plan, runId: RunA, observation: observation);
        RunToCompletion(x);
        var layout = TrajectoryExportLayout.Create(TrajectoryExportSource.Capture(x), exportId: ExportA);
        var (bytes, result) = Write(layout);
        var json = Manifest(layout, result);
        using (var document = JsonDocument.Parse(json))
            Assert.Equal(["0 1 10", "2 4 37", "0 1 10", "2 4 37"], document.RootElement.GetProperty("segments").EnumerateArray().Select(s =>
                $"{s.GetProperty("generation").GetInt32()} {s.GetProperty("effectiveStride").GetInt64()} {s.GetProperty("retained").GetInt32()}"));
        Pair(bytes, json);
        // 世代 0 のまま上限 K = 64 を超えて保持した窓は拒む (件数の式は満たしても)
        Assert.Contains("keeps 150 frames; from base 10 through 160 at stride 1 the window holds 150, at most 64", Corrupt(EditJson(json, n =>
        {
            var s = n["segments"]![1]!;
            (s["generation"], s["effectiveStride"], s["retained"], s["written"]) = (0, 1, 150, 150);
        })));
        // 世代 1 で 64 歩の窓 (32 枚) は、世代 0 でもちょうど K = 64 枚に収まるので最小の世代でない
        Assert.Contains("keeps 32 frames", Corrupt(EditJson(json, n =>
        {
            var s = n["segments"]![1]!;
            (s["throughStep"], s["generation"], s["effectiveStride"], s["retained"], s["written"]) = (74, 1, 2, 32, 32);
        })));
    }

    /// <summary>261217Cl 追加 (I52-P P257): 平衡化・統計とも 10 歩、配置と熱力学の間隔 5 では、熱力学の値は配置のフレームのすべて (区間内の歩 5・10) にある。
    /// JSON の熱力学の間隔を 4 にすると、各窓の件数は同じ 2 件 (⌊10/4⌋) で読み手は通るが、照合は区間内の歩 5 のフレームが熱力学の値を持つことで拒む</summary>
    [Fact]
    public void ManifestSamplesFollowTheObservationStrides()
    {
        var plan = new StandardHeatingPlan(cellsPerEdge: 4, equilibrationSteps: 10, statisticsSteps: 10, extensionSteps: 11);
        var observation = new ObservationPlan(4, thermodynamicStride: 5, structuralStride: 10, configurationStride: 5, configurationBudgetBytes: Budget(64));
        var x = new HeatingExperiment(plan, runId: RunA, observation: observation);
        RunToCompletion(x);
        var layout = TrajectoryExportLayout.Create(TrajectoryExportSource.Capture(x), exportId: ExportA);
        var (bytes, result) = Write(layout);
        var json = Manifest(layout, result);
        using (var document = JsonDocument.Parse(json))
            Assert.All(document.RootElement.GetProperty("segments").EnumerateArray(), s =>
                Assert.Equal((2L, 2L, 1L), (s.GetProperty("retained").GetInt64(), s.GetProperty("thermodynamicSamples").GetInt64(), s.GetProperty("structuralSamples").GetInt64())));
        Pair(bytes, json);
        var shifted = EditJson(json, n => n["observation"]!["thermodynamicStride"] = 4);
        TrajectoryManifestReader.Read(new MemoryStream(shifted));
        Assert.Contains("Frame 1 (step 5) has thermodynamic values", Mismatch(bytes, shifted));
    }

    /// <summary>261217Cl 追加 (I51-D D293・D294): 最初の書き込みが失敗し Flush も失敗する Stream では、最初の書き込みの失敗が出る (閉じる時の Flush の失敗に置き換わらない)。
    /// 取り消した書き出しは何も書かない</summary>
    [Fact]
    public void ManifestWriterKeepsTheFirstFailure()
    {
        var (_, _, layout, _, result, _) = Completed();
        Assert.Equal("write", Assert.Throws<IOException>(() => TrajectoryManifestWriter.Write(new FailingStream(), layout, result, Created)).Message);
        var output = new MemoryStream();
        Assert.Throws<OperationCanceledException>(() => TrajectoryManifestWriter.Write(output, layout, result, Created, cancellation: new CancellationToken(true)));
        Assert.Equal(0, output.Length);
    }

    /// <summary>最初の書き込みだけが失敗し、Flush は毎回失敗する</summary>
    sealed class FailingStream : MemoryStream
    {
        int writes;

        public override void Write(byte[] buffer, int offset, int count) => Write(buffer.AsSpan(offset, count));

        public override void Write(ReadOnlySpan<byte> buffer)
        {
            if (writes++ == 0) throw new IOException("write");
            base.Write(buffer);
        }

        public override void Flush() => throw new IOException("flush");
    }

    /// <summary>I48-P P230・I49-P P239: Ar 以外の尺度 (Ne) の書き出しの JSON は元素 Ne・質量 20.1797 u・質量の列あり。照合は通り、JSON の質量が 1 ulp 違えば食い違い</summary>
    [Fact]
    public void ManifestOfAnotherElementGivesTheMassColumn()
    {
        var neon = new LennardJonesScale(2.75, 0.0031, 20.1797);
        var layout = TrajectoryExportLayout.Create(Synthetic(neon), species: "Ne", exportId: ExportA);
        var (bytes, result) = Write(layout);
        var json = Manifest(layout, result);
        using var document = JsonDocument.Parse(json);
        var extxyz = document.RootElement.GetProperty("export").GetProperty("extxyz");
        // 261218Cl 変更 (多元素化 E4): 種と質量は配列。模型の記号も書き出しの記号 Ne (旧い尺度だけの入口は記号 Ar の模型を作る。I76-D D546)
        Assert.Equal(("Ne", true, BitConverter.DoubleToInt64Bits(20.1797)), (extxyz.GetProperty("species")[0].GetString(), extxyz.GetProperty("massesWritten").GetBoolean(),
            DoubleBits(extxyz.GetProperty("massesU")[0])));
        Assert.Equal("Ne", document.RootElement.GetProperty("model").GetProperty("species")[0].GetProperty("symbol").GetString());
        Assert.Equal(("Ne", true), (string.Join(",", Pair(bytes, json).Species), Pair(bytes, json).MassesWritten));
        Assert.Equal("Ne", Pair(bytes, json).Plan.Model.SpeciesAt(0).Symbol);
        //Assert.Contains("mass column", Mismatch(bytes, EditJson(json, n => n["export"]!["extxyz"]!["massU"] = Math.BitIncrement(20.1797)))); // 261217Cl 変更前 (I51)
        //Assert.Contains("mass column", Mismatch(bytes, EditJson(json, n => n["export"]!["extxyz"]!["massesWritten"] = false))); // 261217Cl 変更前 (I51)
        // 261217Cl 変更 (I51-D D289・I51-P P246): JSON の質量と質量の列の有無の書き換えは読み手が拒む。照合の質量の検査は extxyz の質量の列を 1 ulp 上げて
        // (JSON の質量は計画の刻みにも効くので、JSON の側だけでは整合を保って食い違わせられない)
        //Assert.Contains("massU is not model.massU", Mismatch(bytes, EditJson(json, n => n["export"]!["extxyz"]!["massU"] = Math.BitIncrement(20.1797)))); // 261218Cl 変更前 (E4)
        Assert.Contains("massesU are not the masses", Mismatch(bytes, EditJson(json, n => n["export"]!["extxyz"]!["massesU"] = new JsonArray(Math.BitIncrement(20.1797)))));
        Assert.Contains("massesWritten", Mismatch(bytes, EditJson(json, n => n["export"]!["extxyz"]!["massesWritten"] = false)));
        foreach (var symbol in (string[])["ne", "Xx", ""])
            Assert.Contains($"species '{symbol}' is not an element symbol", Mismatch(bytes, EditJson(json, n => n["export"]!["extxyz"]!["species"] = new JsonArray(symbol)))); // 261218Cl 変更 (E4): 配列
        var text = Encoding.ASCII.GetString(bytes);
        var mass = $" {20.1797.ToString(CultureInfo.InvariantCulture)}\n";
        Assert.Contains(mass, text);
        //Assert.Contains("mass column", Mismatch(Encoding.ASCII.GetBytes(text.Replace(mass, $" {Math.BitIncrement(20.1797).ToString(CultureInfo.InvariantCulture)}\n")), json)); // 261218Cl 変更前 (E4: ここから 2 行)
        //Assert.Contains("elements", Mismatch(bytes, EditJson(json, n => n["export"]!["extxyz"]!["species"] = "Ar")));
        // 261218Cl 変更 (多元素化 E4): 照合は ID ごと。JSON の記号を模型ごと Ar にすると (Ne の尺度なので質量の列は要る) extxyz の原子との不一致で拒む
        Assert.Contains("The mass of atom 1", Mismatch(Encoding.ASCII.GetBytes(text.Replace(mass, $" {Math.BitIncrement(20.1797).ToString(CultureInfo.InvariantCulture)}\n")), json));
        Assert.Contains("Atom 1 of the extxyz is Ne; the manifest gives Ar", Mismatch(bytes, EditJson(json, n => { n["model"]!["species"]![0]!["symbol"] = "Ar"; n["export"]!["extxyz"]!["species"] = new JsonArray("Ar"); })));
    }

    /// <summary>I49-D §7 (ThroughStep = null): 背景実行の最初の転記 (歩 1 の構造の標本) が失敗すると、上限は null で歩 0 の 1 枚だけを書き、窓は無い。照合は通る。
    /// 上限が null で発行済みの結果 (D265 の低温の平衡化、歩 7 まで) を持つ合成の入力では、結果に上限を越える印</summary>
    [Fact]
    public void ManifestOfACaptureWithoutTransferredSteps()
    {
        var plan = new StandardHeatingPlan(cellsPerEdge: 4, equilibrationSteps: 7, statisticsSteps: 30, extensionSteps: 11);
        var observation = new ObservationPlan(4, structuralStride: 1, configurationStride: 1, configurationBudgetBytes: Budget(64));
        using var s = new MdSession(plan, double.PositiveInfinity, double.PositiveInfinity, beforeStructuralTransfer: _ => throw new InjectedException("Transfer failed."),
            observation: observation);
        s.Start();
        WaitFor(s, z => z.State == SessionState.Faulted);
        var source = TrajectoryExportSource.Capture(s);
        Assert.Null(source.ThroughStep);
        var layout = TrajectoryExportLayout.Create(source, exportId: ExportA);
        var (bytes, result) = Write(layout);
        var json = Manifest(layout, result);
        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;
        Assert.Equal((JsonValueKind.Null, 1L, 0L), (root.GetProperty("run").GetProperty("throughStep").ValueKind, root.GetProperty("export").GetProperty("frameCount").GetInt64(),
            root.GetProperty("export").GetProperty("lastStep").GetInt64()));
        Assert.Empty(root.GetProperty("segments").EnumerateArray());
        Assert.Equal(source.CompletedResults.Count, root.GetProperty("results").GetArrayLength());
        Pair(bytes, json);
        // 261217Cl 追加 (I52-D D301・I52-P P258・I52-D D300): 上限 null でも観測の歩は負でない。歩 0 だけの JSON でも配置の間隔 0 は拒む
        Assert.Contains("are out of order", Corrupt(EditJson(json, n => n["run"]!["lastObservedStep"] = -1)));
        Assert.Contains("observation.configurationStride is 0", Corrupt(EditJson(json, n =>
        {
            (n["observation"]!["configurationStride"], n["observation"]!["configurationFramesPerSegment"]) = (0, 0);
        })));

        var completed = Completed().Source;
        var r = completed.CompletedResults[0];
        Assert.Equal((RunSegment.LowEquilibration, 7L), (r.Segment, r.ThroughStep));
        var synthetic = new TrajectoryExportSource(RunA, completed.Plan, completed.Observation, null, null, HeatingPhase.LowStatistics, null, null, 7, 7, null, null, null,
            completed.InitialConfiguration, [], new SampleLog<TimelineThermodynamic>().View, default, [], [r]);
        var layout7 = TrajectoryExportLayout.Create(synthetic, exportId: ExportA);
        var (bytes7, result7) = Write(layout7);
        var json7 = Manifest(layout7, result7);
        using var document7 = JsonDocument.Parse(json7);
        var r7 = Assert.Single(document7.RootElement.GetProperty("results").EnumerateArray().ToArray());
        Assert.Equal((7L, true), (r7.GetProperty("throughStep").GetInt64(), r7.GetProperty("beyondCapture").GetBoolean()));
        Pair(bytes7, json7);
        // 261218Cl 追加 (I71-D D492): 開いたときの説明は、歩 0 だけを写して実験は歩 7 まで観測したことを示す
        Assert.EndsWith("Only the initial configuration was captured; the run was observed through step 7.", ReciPro.Atomistics.Presentation.SandboxSaveText.Describe(Open(layout7)));
    }

    /// <summary>I50-D D285: 読み手の上限の超過は ExceedsLimit (原子数・フレーム数・保持の総量・注釈の行の長さ・キーの数・原子の行の長さ・保持する注釈の量)、
    /// 破損 (最後のフレームの欠け・総数 0) は ExceedsLimit でない。全部を持つ読み手の注釈の予算を超える正常なファイルも、1 枚ずつ読む照合は通る</summary>
    [Fact]
    public void LimitsAreToldFromCorruption()
    {
        var (_, _, _, bytes, _, json) = Completed();
        foreach (var limits in (ExtxyzReadLimits[])[new(maxAtoms: 255), new(maxFrames: 12), new(maxRetainedBytes: 12 * Frame256), new(maxCommentBytes: 100),
            new(maxCommentKeys: 10), new(maxAtomLineBytes: 64), new(maxRetainedCommentBytes: 1000)])
            Assert.True(Assert.Throws<ExtxyzFormatException>(() => Read(bytes, limits)).ExceedsLimit, limits.ToString());
        Assert.Equal(ExportA, Pair(bytes, json, new ExtxyzReadLimits(maxRetainedCommentBytes: 1000)).ExportId);
        var frames = SplitFrames(Encoding.ASCII.GetString(bytes));
        var wide = SplitFrames(Encoding.ASCII.GetString(bytes));
        wide[0][1] = Set(wide[0][1], "Properties", "species:S:1:pos:R:3:id:I:1:map_shift:I:3:a:R:9:b:R:9:c:R:9");
        Assert.True(Assert.Throws<ExtxyzFormatException>(() => Read(Encoding.ASCII.GetBytes(Join(wide)), new ExtxyzReadLimits(maxAtomLineBytes: 64))).ExceedsLimit);
        Assert.True(Assert.Throws<ExtxyzFormatException>(() => Read(Encoding.ASCII.GetBytes("4\n" + new string('a', 70_000) + "\n"), new ExtxyzReadLimits(maxCommentBytes: 100))).ExceedsLimit);
        Assert.False(Assert.Throws<ExtxyzFormatException>(() => Read(Encoding.ASCII.GetBytes(Join(frames.Take(12))))).ExceedsLimit);
        frames[0][1] = Set(frames[0][1], "rp_frame_count", "0");
        Assert.False(Assert.Throws<ExtxyzFormatException>(() => Read(Encoding.ASCII.GetBytes(Join(frames)))).ExceedsLimit);
    }
}
