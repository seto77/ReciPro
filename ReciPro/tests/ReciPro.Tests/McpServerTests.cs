using System.Text.Json.Nodes;
using Xunit;

namespace ReciPro.Tests;

/// <summary>261211Cl 追加: MCP サーバー (ReciPro.exe --mcp) の受入試験 (設計 §9.6 の 1〜3)。完成した exe を子プロセスで起動する</summary>
public class McpServerTests
{
    static JsonArray A(params int[] v) => [.. v.Select(x => (JsonNode)x)];

    static JsonObject Range(double start, double stop, double step) => new() { ["start"] = start, ["stop"] = stop, ["step"] = step };

    /// <summary>§9.6 の 1: 空の一時領域で tools/list → resolve_crystal("石英") → simulate_saed → 状態 → 図と表 → EOF。
    /// managed・Win32・CRT の 3 経路から雑音を出しても、親が受ける stdout は全行 MCP</summary>
    [Fact]
    public void StdoutCarriesOnlyMcpMessages()
    {
        using var s = new McpServerProcess(new Dictionary<string, string> { ["RECIPRO_MCP_TEST_NOISE"] = "1" });
        var init = s.Initialize();
        Assert.Equal("recipro", (string)init["serverInfo"]!["name"]);
        var tools = s.Request("tools/list")["tools"]!.AsArray().Select(t => (string)t!["name"]).ToList();
        Assert.Contains("resolve_crystal", tools);
        Assert.Contains("simulate_saed", tools);
        Assert.Contains("job_result", tools);

        var resolved = s.CallOk("resolve_crystal", new JsonObject { ["query"] = "石英" });
        Assert.Equal("exact", (string)resolved["resolution"]);
        var c = resolved["candidates"]![0]!;
        Assert.Equal("amcsd:0006362", (string)c["record_key"]);
        Assert.Equal("right", (string)c["handedness"]);
        Assert.Equal("anisotropic", (string)c["adp"]);
        Assert.Contains(resolved["notes"]!.AsArray(), n => (string)n!["code"] == "HANDEDNESS_CHOSEN");

        var jobId = (string)s.CallOk("simulate_saed", new JsonObject { ["crystal_id"] = (string)c["crystal_id"], ["zone"] = A(0, 0, 0, 1), ["thickness_nm"] = Range(10, 200, 10) })["job_id"];
        Assert.Equal("succeeded", (string)s.Wait(jobId)["state"]);
        var r = s.Call("job_result", new JsonObject { ["job_id"] = jobId });
        Assert.NotEqual(true, r["isError"]?.GetValue<bool>());
        var images = r["content"]!.AsArray().Where(x => (string)x!["type"] == "image").ToList();
        Assert.Equal(2, images.Count); // 回折図と厚さの曲線
        Assert.All(images, i => Assert.Equal("image/png", (string)i!["mimeType"]));
        var sc = r["structuredContent"]!;
        Assert.Equal("full", (string)sc["disclosure"]);
        Assert.Equal(20, (int)sc["summary"]!["thickness_points"]!);
        Assert.Contains(sc["notes"]!.AsArray(), n => (string)n!["code"] == "ZONE_CONVERTED");
        var dir = (string)sc["result_directory"]!;
        Assert.StartsWith(s.Home, dir);
        Assert.True(File.Exists(Path.Combine(dir, "manifest.json")));

        Assert.Equal(0, s.CloseAndWait());
        Assert.Empty(s.BadStdoutLines);
        // 雑音は stderr に出ている (経路が生きていて、行き先だけが変わった)
        foreach (var path in new[] { "managed Console.Out", "Win32 STD_OUTPUT_HANDLE", "CRT stdout" })
            Assert.Contains(s.StderrLines, l => l.Contains("recipro-mcp-test-noise: " + path));
    }

    /// <summary>§9.6 の 2: [0001] と [001] が同じ方位・同じ強度</summary>
    [Fact]
    public void FourIndexZoneEqualsThreeIndex()
    {
        using var s = new McpServerProcess();
        s.Initialize();
        var id = s.ResolveId("quartz");
        var (a, ra) = s.Saed(new JsonObject { ["crystal_id"] = id, ["zone"] = A(0, 0, 0, 1), ["beams"] = 120, ["thickness_nm"] = 80 });
        var (b, rb) = s.Saed(new JsonObject { ["crystal_id"] = id, ["zone"] = A(0, 0, 1), ["beams"] = 120, ["thickness_nm"] = 80 });
        Assert.Equal(rb["summary"]!["rotation_row_major"]!.ToJsonString(), ra["summary"]!["rotation_row_major"]!.ToJsonString());
        Assert.Equal(A(0, 0, 1).ToJsonString(), ra["summary"]!["zone_used"]!.ToJsonString());
        Assert.Equal(b.Count, a.Count);
        foreach (var kv in a) Assert.Equal(b[kv.Key], kv.Value, 12);
    }

    /// <summary>§9.6 の 2: 系列の各行が単独の厚さの計算と一致・厚さで強度が変わる・再規格化しない</summary>
    [Fact]
    public void ThicknessSeriesMatchesSingleThicknesses()
    {
        using var s = new McpServerProcess();
        s.Initialize();
        var id = s.ResolveId("石英");
        var (series, r) = s.Saed(new JsonObject { ["crystal_id"] = id, ["zone"] = A(0, 0, 0, 1), ["beams"] = 120, ["thickness_nm"] = Range(0, 200, 10) });
        Assert.Equal(21, (int)r["summary"]!["thickness_points"]!);
        var max = series.Values.Max();
        foreach (var t in new[] { 10.0, 100, 200 })
        {
            var (single, _) = s.Saed(new JsonObject { ["crystal_id"] = id, ["zone"] = A(0, 0, 0, 1), ["beams"] = 120, ["thickness_nm"] = t });
            foreach (var kv in single)
                Assert.True(Math.Abs(series[kv.Key] - kv.Value) <= 1e-9 * max, $"{kv.Key}: series {series[kv.Key]} single {kv.Value}");
        }
        var hkls = series.Keys.Select(k => (k.H, k.K, k.L)).Distinct().ToList();
        // 厚さ 0 では透過波だけ (入射振幅 1)
        Assert.Equal(1.0, series[(0, 0, 0, 0.0)], 12);
        Assert.All(hkls.Where(h => h != (0, 0, 0)), h => Assert.True(series[(h.H, h.K, h.L, 0.0)] < 1e-20));
        // 2 つの厚さで違う反射がある
        Assert.Contains(hkls, h => h != (0, 0, 0) && Math.Abs(series[(h.H, h.K, h.L, 50.0)] - series[(h.H, h.K, h.L, 150.0)]) > 1e-3);
        // 規格化しない: 吸収があるので 200 nm の総和は 1 より小さい
        var total200 = hkls.Sum(h => series[(h.H, h.K, h.L, 200.0)]);
        Assert.InRange(total200, 0.1, 0.999);

        // 261212Ch 追加。1 + 3 × 1.1 nm が終点。十進で割り切れ、表示と同じ 4 点になる。
        var (fractional, _) = s.Saed(new JsonObject { ["crystal_id"] = id, ["beams"] = 30, ["thickness_nm"] = Range(1, 4.3, 1.1) });
        Assert.Equal(new[] { 1.0, 2.1, 3.2, 4.3 }, fractional.Keys.Select(k => k.Item4).Distinct().Order().ToArray());
    }

    /// <summary>§9.6 の 3: CRYSTALLOGRAPHY_NATIVE_FLAVOR=none で managed の計算が通り、manifest が managed を記録し、強度が native と合う</summary>
    [Fact]
    public void ManagedBackendGivesSameIntensities()
    {
        Dictionary<(int, int, int, double), double> Run(Dictionary<string, string> env, out JsonNode native)
        {
            using var s = new McpServerProcess(env);
            s.Initialize();
            var (rows, r) = s.Saed(new JsonObject { ["crystal_id"] = s.ResolveId("quartz"), ["beams"] = 120, ["thickness_nm"] = Range(20, 100, 40) });
            var manifest = JsonNode.Parse(File.ReadAllText(Path.Combine((string)r["result_directory"]!, "manifest.json")))!;
            native = manifest["software"]!["native"]!.DeepClone();
            // 261212Ch 変更。通常版は管理 DLL と exe、単一ファイル版は格納の印と exe の SHA-256 を検査する。
            if (File.Exists(Path.Combine(Path.GetDirectoryName(McpServerProcess.ExePath)!, "ReciPro.dll")))
            {
                // 261212Cl 追加: 管理 DLL と exe の SHA-256
                Assert.Matches("^[0-9a-f]{64}$", (string)manifest["software"]!["app"]!["sha256"]!);
                Assert.Matches("^[0-9a-f]{64}$", (string)manifest["software"]!["core"]!["sha256"]!);
            }
            else
            {
                foreach (var assembly in new[] { "app", "core" })
                {
                    Assert.True((bool)manifest["software"]![assembly]!["bundled"]!);
                    Assert.Null(manifest["software"]![assembly]!["sha256"]);
                }
            }
            Assert.Matches("^[0-9a-f]{64}$", (string)manifest["software"]!["executable"]!["sha256"]!);
            return rows;
        }
        var managed = Run(new() { ["CRYSTALLOGRAPHY_NATIVE_FLAVOR"] = "none" }, out var nm);
        Assert.False((bool)nm["enabled"]!);
        Assert.Equal("managed", (string)nm["backend"]);
        var dflt = Run(null, out _);
        var max = dflt.Values.Max();
        Assert.Equal(dflt.Count, managed.Count);
        foreach (var kv in dflt) Assert.True(Math.Abs(managed[kv.Key] - kv.Value) <= 1e-8 * max, $"{kv.Key}");
    }

    [Fact]
    public void InputErrorsCarryCodeAndField()
    {
        using var s = new McpServerProcess();
        s.Initialize();
        var id = s.ResolveId("石英");
        JsonNode Err(string tool, JsonObject a)
        {
            var r = s.Call(tool, a);
            Assert.True(r["isError"]!.GetValue<bool>(), r.ToJsonString());
            return r["structuredContent"]!["error"]!;
        }
        var e = Err("simulate_saed", new() { ["crystal_id"] = id, ["zone"] = A(1, 0, 0, 0) });
        Assert.Equal("INVALID_ZONE_AXIS", (string)e["code"]); Assert.Equal("/zone", (string)e["field"]); Assert.Equal("U+V+T=0", (string)e["expected"]);
        e = Err("simulate_saed", new() { ["crystal_id"] = id, ["thickness_nm"] = Range(10, 205, 10) });
        Assert.Equal("THICKNESS_STEP_MISMATCH", (string)e["code"]);
        e = Err("simulate_saed", new() { ["crystal_id"] = id, ["thickness_nm"] = Range(0, 2000, 1) });
        Assert.Equal("TOO_MANY_POINTS", (string)e["code"]);
        e = Err("simulate_saed", new() { ["crystal_id"] = id, ["bogus"] = 1 });
        Assert.Equal("UNKNOWN_ARGUMENT", (string)e["code"]); Assert.Equal("/bogus", (string)e["field"]);
        e = Err("simulate_saed", new() { ["crystal_id"] = id, ["up_hkl"] = A(0, 0, 1) });
        Assert.Equal("INVALID_UP_PLANE", (string)e["code"]);
        e = Err("simulate_saed", new() { ["crystal_id"] = "amcsd:9999999@0" });
        Assert.Equal("UNKNOWN_CRYSTAL_ID", (string)e["code"]);
        e = Err("simulate_saed", new() { ["crystal_id"] = id.Split('@')[0] + "@0000000000000000" });
        Assert.Equal("CRYSTAL_VERSION_MISMATCH", (string)e["code"]);

        // 基底の外の反射は強度 0 を返さず、仕事が REFLECTION_OUTSIDE_BASIS で失敗する
        var jobId = (string)s.CallOk("simulate_saed", new() { ["crystal_id"] = id, ["beams"] = 40, ["reflections"] = new JsonArray(A(1, 0, 0), A(9, 9, 0)) })["job_id"];
        var st = s.Wait(jobId);
        Assert.Equal("failed", (string)st["state"]);
        Assert.Equal("REFLECTION_OUTSIDE_BASIS", (string)st["error"]!["code"]);
        e = Err("job_result", new() { ["job_id"] = jobId });
        Assert.Equal("REFLECTION_OUTSIDE_BASIS", (string)e["code"]);
        Assert.Equal("/reflections/1", (string)e["field"]);

        // 261211Cl 追加 (codex2 査読): 系列も単値と同じ上下限 (HAADF 1000 nm・CBED は正)、刻みは 1e-6 nm 以上、CBED の容量の拒否
        // e = Err("simulate_haadf", new() { ["crystal_id"] = id, ["thickness_nm"] = Range(1500, 1500, 1) }); // 261218Cl 変更前 (改名)
        e = Err("simulate_stem", new() { ["crystal_id"] = id, ["thickness_nm"] = Range(1500, 1500, 1) });
        Assert.Equal("/thickness_nm/start", (string)e["field"]);
        e = Err("simulate_saed", new() { ["crystal_id"] = id, ["thickness_nm"] = A(10, 20) }); // 261220Cl 追加: 配列は使えない。使える形を知らせる
        Assert.Equal(("INVALID_ARGUMENT", "/thickness_nm"), ((string)e["code"], (string)e["field"])); Assert.Contains("start", e.ToJsonString());
        e = Err("simulate_saed", new() { ["crystal_id"] = id, ["thickness_nm"] = Range(1, 2, 1e-30) });
        Assert.Equal("/thickness_nm/step", (string)e["field"]);
        e = Err("simulate_cbed", new() { ["crystal_id"] = id, ["thickness_nm"] = 0 });
        Assert.Equal("/thickness_nm", (string)e["field"]);
        e = Err("simulate_cbed", new() { ["crystal_id"] = id, ["thickness_nm"] = Range(0, 50, 50) });
        Assert.Equal("/thickness_nm/start", (string)e["field"]);
        e = Err("simulate_cbed", new() { ["crystal_id"] = id, ["convergence_mrad"] = 30, ["angular_step_mrad"] = 0.1, ["beams"] = 1000, ["thickness_nm"] = Range(10, 50, 10) });
        Assert.Equal("TOO_LARGE", (string)e["code"]);
    }

    [Fact]
    public void ResolveCrystalNamesAndFormula()
    {
        using var s = new McpServerProcess();
        s.Initialize();
        var r = s.CallOk("resolve_crystal", new JsonObject { ["query"] = "左水晶" });
        Assert.Equal("exact", (string)r["resolution"]);
        Assert.Equal("amcsd:0011007", (string)r["candidates"]![0]!["record_key"]);
        Assert.Equal("left", (string)r["candidates"]![0]!["handedness"]);
        r = s.CallOk("resolve_crystal", new JsonObject { ["query"] = "  Quartz " });
        Assert.Equal("amcsd:0006362", (string)r["candidates"]![0]!["record_key"]);
        r = s.CallOk("resolve_crystal", new JsonObject { ["query"] = "SiO2" });
        Assert.Equal("ambiguous", (string)r["resolution"]);
        Assert.True(r["candidates"]!.AsArray().Count >= 2);
        // Si は二出典の標準 (構造 AMCSD 0012843 + Flensburg–Stewart の B)。補ったことを notes で伝える
        r = s.CallOk("resolve_crystal", new JsonObject { ["query"] = "シリコン" });
        Assert.Equal("exact", (string)r["resolution"]);
        Assert.StartsWith("builtin:si-room-adp@", (string)r["candidates"]![0]!["crystal_id"]);
        Assert.Equal("isotropic", (string)r["candidates"]![0]!["adp"]);
        Assert.Contains(r["notes"]!.AsArray(), n => (string)n!["code"] == "ADP_FROM_SECOND_SOURCE");
        r = s.CallOk("resolve_crystal", new JsonObject { ["query"] = "unobtainium" });
        Assert.Equal("not_found", (string)r["resolution"]);
        // 同じ結晶は同じ ID (別のプロセスでも、内容が同じなら同じ)
        using var s2 = new McpServerProcess();
        s2.Initialize();
        Assert.Equal(s.ResolveId("石英"), s2.ResolveId("quartz"));
    }

    /// <summary>261211Cl 追加: 同梱の AMCSD 全体の検索 (鉱物名・化学式・住所・条件の指定・綴りの誤り)。
    /// 温度因子の無いレコードは注記 ADP_MISSING を付け、SAED の結果にも同じ注記が届く</summary>
    [Fact]
    public void ResolveSearchesWholeAmcsd()
    {
        using var s = new McpServerProcess();
        s.Initialize();
        // 鉱物名: 1 つの相に多くのレコード。推すのは変位パラメータのある測定の構造で、選んだ理由を notes で伝える
        var r = s.CallOk("resolve_crystal", new JsonObject { ["query"] = "Corundum" });
        Assert.Equal("exact", (string)r["resolution"]);
        Assert.Equal("name", (string)r["match"]);
        Assert.True((int)r["records_in_phase"]! > 10);
        Assert.All(r["candidates"]!.AsArray(), c => Assert.Equal("Corundum", (string)c!["name"]));
        Assert.NotEqual("none", (string)r["candidates"]![0]!["adp"]);
        Assert.Contains(r["notes"]!.AsArray(), n => (string)n!["code"] == "RECORD_CHOSEN");
        // 化学式: 複数の相 (多形) は ambiguous で、相ごとに 1 件
        r = s.CallOk("resolve_crystal", new JsonObject { ["query"] = "Mg2SiO4" });
        Assert.Equal("ambiguous", (string)r["resolution"]);
        var names = r["candidates"]!.AsArray().Select(c => (string)c!["name"]).ToList();
        Assert.Contains("Forsterite", names);
        Assert.Contains("Ringwoodite", names);
        Assert.Equal(names.Count, names.Distinct().Count());
        // 化学式の標準 (石英) は相の代表で先頭に立つ
        r = s.CallOk("resolve_crystal", new JsonObject { ["query"] = "SiO2", ["limit"] = 10 });
        Assert.Equal("amcsd:0006362", (string)r["candidates"]![0]!["record_key"]);
        Assert.Contains(r["candidates"]!.AsArray(), c => (string)c!["name"] == "Coesite");
        // 住所
        r = s.CallOk("resolve_crystal", new JsonObject { ["query"] = "amcsd:0000501" });
        Assert.Equal("exact", (string)r["resolution"]);
        Assert.Equal("Periclase", (string)r["candidates"]![0]!["name"]);
        // 温度の指定: 近い条件のレコードが先
        r = s.CallOk("resolve_crystal", new JsonObject { ["query"] = "periclase", ["temperature_k"] = 1000 });
        Assert.InRange((double)r["candidates"]![0]!["temperature_k"]!, 900, 1100);
        // 同じ名前の高圧相 (Silicon の Ia-3 など) は、相で多い空間群の後ろ
        r = s.CallOk("resolve_crystal", new JsonObject { ["query"] = "Si", ["limit"] = 3 });
        Assert.All(r["candidates"]!.AsArray(), c => Assert.Equal(227, (int)c!["space_group_number"]!));
        // 綴りの誤り
        r = s.CallOk("resolve_crystal", new JsonObject { ["query"] = "corrundum" });
        Assert.Equal("not_found", (string)r["resolution"]);
        Assert.Contains("Corundum", r["did_you_mean"]!.AsArray().Select(x => (string)x!));

        // 温度因子の無いレコード (Si の構造の元 AMCSD 0012843) → 解決と SAED の両方に ADP_MISSING
        r = s.CallOk("resolve_crystal", new JsonObject { ["query"] = "amcsd:0012843" });
        Assert.Equal("none", (string)r["candidates"]![0]!["adp"]);
        Assert.Contains(r["notes"]!.AsArray(), n => (string)n!["code"] == "ADP_MISSING");
        var jobId = (string)s.CallOk("simulate_saed", new JsonObject { ["crystal_id"] = (string)r["candidates"]![0]!["crystal_id"], ["beams"] = 60 })["job_id"];
        Assert.Equal("succeeded", (string)s.Wait(jobId)["state"]);
        var sc = s.CallOk("job_result", new JsonObject { ["job_id"] = jobId });
        Assert.Contains(sc["notes"]!.AsArray(), n => (string)n!["code"] == "ADP_MISSING");

        // 261225Cl 追加: Y と V が同じ位置に占有率 1 で重なるレコード (原本の誤り) → 解決の注記に席と占有率
        r = s.CallOk("resolve_crystal", new JsonObject { ["query"] = "amcsd:0018037" });
        Assert.Contains("(V 1)", (string)Assert.Single(r["notes"]!.AsArray(), n => (string)n!["code"] == "SITES_OVERLAP")!["message"]);
    }

    /// <summary>261211Cl 追加: crystal_structure と運動学の SAED (Si [110]: 禁制の 002 は無く、最強は {111} の 4 本で同じ強度)</summary>
    [Fact]
    public void KinematicalSaedAndStructure()
    {
        using var s = new McpServerProcess();
        s.Initialize();
        var si = (string)s.CallOk("resolve_crystal", new JsonObject { ["query"] = "Si" })["candidates"]![0]!["crystal_id"];
        var st = s.CallOk("crystal_structure", new JsonObject { ["crystal_id"] = si });
        Assert.Equal(227, (int)st["space_group"]!["number"]!);
        Assert.Single(st["atoms"]!.AsArray());
        Assert.Equal(8, (int)st["atoms"]![0]!["multiplicity"]!);
        Assert.True(System.IO.File.Exists((string)st["files"]!["cif"]));

        var jobId = (string)s.CallOk("simulate_saed", new JsonObject { ["crystal_id"] = si, ["zone"] = new JsonArray(1, 1, 0), ["model"] = "kinematical" })["job_id"];
        Assert.Equal("succeeded", (string)s.Wait(jobId)["state"]);
        var r = s.CallOk("job_result", new JsonObject { ["job_id"] = jobId });
        var top = r["summary"]!["strongest_reflections"]![0]!;
        Assert.Equal([1, 1, 1], top["hkl"]!.AsArray().Select(x => Math.Abs((int)x!)).ToArray());
        Assert.Equal(4, (int)top["equivalents"]!);
        Assert.True((int)r["summary"]!["forbidden_reflections_omitted"]! > 0);
        var rows = r["table"]!["rows"]!.AsArray();
        Assert.DoesNotContain(rows, x => Math.Abs((int)x![0]!) == 0 && Math.Abs((int)x[1]!) == 0 && Math.Abs((int)x[2]!) == 2);
    }

    /// <summary>261211Cl 追加: 小さな CBED (Si [111]) と HAADF (Si [110])。native が無くても走る大きさ。ADP の無いレコードの HAADF は断る</summary>
    [Fact]
    public void CbedAndHaadfSmall()
    {
        // using var s = new McpServerProcess(); // 261218Cl 変更前
        using var s = new McpServerProcess(new Dictionary<string, string> { ["RECIPRO_MCP_NO_LAUNCH"] = "1" }); // 261218Cl 変更: show_result のマクロも見る (ReciPro は起こさない)
        s.Initialize();
        var si = s.ResolveId("Si");

        // CBED: {220} が最も強く、6 枚が同じ強度。各厚さで円盤の平均の和は 1 以下 (入射の振幅 1、吸収あり)。disks.npy の大きさ
        var jobId = (string)s.CallOk("simulate_cbed", new JsonObject
        {
            ["crystal_id"] = si, ["zone"] = A(1, 1, 1), ["beams"] = 24, ["convergence_mrad"] = 3, ["angular_step_mrad"] = 0.25, ["thickness_nm"] = Range(50, 100, 50),
        })["job_id"];
        Assert.Equal("succeeded", (string)s.Wait(jobId)["state"]);
        var r = s.CallOk("job_result", new JsonObject { ["job_id"] = jobId, ["limit"] = 1000 });
        var top = r["summary"]!["strongest_disks"]![0]!;
        Assert.Equal([0, 2, 2], top["hkl"]!.AsArray().Select(x => Math.Abs((int)x!)).Order().ToArray());
        Assert.Equal(5, top["same_intensity_hkl"]!.AsArray().Count);
        var rows = r["table"]!["rows"]!.AsArray();
        foreach (var t in new[] { 50.0, 100.0 })
        {
            var sum = rows.Where(x => (double)x![7]! == t).Sum(x => (double)x![8]!);
            Assert.InRange(sum, 0.5, 1.0 + 1e-9);
        }
        int nB = (int)r["summary"]!["beams_used"]!, div = (int)r["summary"]!["disk_pixels_across"]!;
        Assert.Equal(24, div);
        var npy = Path.Combine((string)r["result_directory"], "disks.npy");
        var bytes = File.ReadAllBytes(npy);
        var headerLength = BitConverter.ToUInt16(bytes, 8);
        Assert.Equal(0, (10 + headerLength) % 64);
        Assert.Equal(10 + headerLength + 2L * nB * div * div * 4, bytes.Length);
        // 261211Cl 追加 (codex2 査読): disks.csv は全行が 10 列 (単位の欄のコンマは引用する)。省いた上向きの面は注記に指数で
        foreach (var line in File.ReadAllLines(Path.Combine((string)r["result_directory"], "disks.csv")))
        {
            int fields = 1; var quoted = false;
            foreach (var ch in line) { if (ch == '"') quoted = !quoted; else if (ch == ',' && !quoted) fields++; }
            Assert.Equal(10, fields);
        }
        Assert.Contains(r["notes"]!.AsArray(), n => (string)n!["code"] == "DEFAULT_APPLIED" && ((string)n["message"]).Contains("up plane ("));

        // HAADF: 全体 = 弾性 + TDS、原子の柱で明るい (最大 > 最小の 5 倍)
        // jobId = (string)s.CallOk("simulate_haadf", new JsonObject // 261218Cl 変更前 (改名)
        jobId = (string)s.CallOk("simulate_stem", new JsonObject
        {
            ["crystal_id"] = si, ["zone"] = A(1, 1, 0), ["method"] = "per_direction", ["beams"] = 40, ["angular_step_mrad"] = 2, ["field_nm"] = 0.8, ["pixel_nm"] = 0.02, ["thickness_nm"] = 5, // 261219Cl method
        })["job_id"];
        Assert.Equal("succeeded", (string)s.Wait(jobId, 600)["state"]);
        r = s.CallOk("job_result", new JsonObject { ["job_id"] = jobId });
        // var row = r["table"]!["rows"]![0]!.AsArray().Select(x => (double)x!).ToArray(); // thickness, total_mean, total_min, total_max, elastic_mean, tds_mean // 261218Cl 変更前 (列を足した)
        // Assert.Equal(5, row[0]);
        // Assert.Equal(row[1], row[4] + row[5], 1e-12);
        // Assert.True(row[3] > 5 * row[2], $"contrast {row[2]}-{row[3]}");
        // Assert.Equal("haadf-261211", (string)r["summary"]!["preset"]);
        // Assert.True(File.Exists(Path.Combine((string)r["result_directory"], "haadf.npy")));
        // 261218Cl 変更: thickness, defocus, total_mean, total_min, total_max, total_std, elastic_mean, tds_mean, tds_fraction, rms_contrast, total_mean_over_vacuum (ADF では空)
        var cells = r["table"]!["rows"]![0]!.AsArray();
        Assert.Null(cells[10]);
        var row = cells.Take(10).Select(x => (double)x!).ToArray();
        Assert.Equal(5, row[0]);
        Assert.Equal(0, row[1]);
        Assert.Equal(row[2], row[6] + row[7], 1e-12);
        Assert.True(row[4] > 5 * row[3], $"contrast {row[3]}-{row[4]}");
        Assert.Equal(row[7] / row[2], row[8], 1e-12);
        Assert.Equal(row[5] / row[2], row[9], 1e-12);
        Assert.Equal("stem-261225", (string)r["summary"]!["preset"]);
        Assert.Equal("per_direction", (string)r["summary"]!["method"]); // 261219Cl 追加
        // 261221Ch 追加
        Assert.Equal("P row scaling", (string)r["summary"]!["approximation"]);
        Assert.True((double)r["summary"]!["angular_step_mrad_used"]! > 0);
        var perDirection = JsonNode.Parse(File.ReadAllText(Path.Combine((string)r["result_directory"], "manifest.json")))!["effective"]!;
        Assert.Equal("P row scaling", (string)perDirection["approximation"]);
        Assert.Equal((string)r["summary"]!["tds_kernel"], (string)perDirection["calculation"]!["tds_kernel"]);
        Assert.Contains("directions on the projected reciprocal lattice", (string)perDirection["incident_direction_grid"]); // 261222Cl 追加: 晶帯軸の入射方向別は、逆格子にそろえた格子 (正方格子と答えない)
        Assert.Equal((string)perDirection["incident_direction_grid"], (string)r["summary"]!["incident_direction_grid"]); // 261222Cl 追加: 要約にも同じ文
        Assert.True((int)r["summary"]!["beams_used"]! > 0); // 261219Cl 追加
        Assert.Null(r["summary"]!["matrix_dimension_max"]);
        Assert.DoesNotContain(r["notes"]!.AsArray(), n => (string)n!["code"] is "PER_DIRECTION_METHOD_USED" or "PIXEL_SIZE_COARSE"); // 自分で選んだときは知らせない。261220Cl 追加: 20 pm の画素は足りている
        Assert.Equal("HAADF-STEM", (string)r["summary"]!["detector_label"]);
        Assert.Equal("outside", (string)r["summary"]!["detector_relation_to_probe"]);
        Assert.Equal(0, (double)r["summary"]!["vacuum_fraction"]!);
        Assert.Null(r["summary"]!["total_mean_over_vacuum_last"]);
        Assert.True(r["summary"]!["reference_quality"]!["elastic_hermitian_max"] is JsonValue);
        Assert.True(File.Exists(Path.Combine((string)r["result_directory"], "haadf.npy")));
        // 261212Cl 追加: 要約の文の平均は有効 4 桁 (小数 4 桁では、薄い試料や弾性の小さい値が 0 と出た)
        var means = System.Text.RegularExpressions.Regex.Match((string)r["summary"]!["text"], @"receives (\S+) of .*\(elastic (\S+), TDS ([^\s)]+)\)");
        Assert.True(means.Success);
        // foreach (var (group, column) in new[] { (1, 1), (2, 4), (3, 5) }) // 261218Cl 変更前 (列を足した)
        foreach (var (group, column) in new[] { (1, 2), (2, 6), (3, 7) })
            Assert.Equal(row[column], double.Parse(means.Groups[group].Value, System.Globalization.CultureInfo.InvariantCulture), Math.Abs(row[column]) * 1e-3);

        // 261218Cl 追加: BF (円盤の中の検出器)。厚さ 2 点 × デフォーカス 3 点、Cc と幅。真空の基準は 0 と 1 の間、行ごとの比、npy の形 [厚さ][焦点][成分][行][列]
        jobId = (string)s.CallOk("simulate_stem", new JsonObject
        {
            ["crystal_id"] = si, ["zone"] = A(1, 1, 0), ["method"] = "per_direction", ["beams"] = 40, ["angular_step_mrad"] = 2, ["field_nm"] = 0.8, ["pixel_nm"] = 0.04, ["detector"] = "bf", // 261219Cl method
            ["thickness_nm"] = Range(5, 10, 5), ["defocus_nm"] = Range(-4, 4, 4), ["cc_mm"] = 1.4, ["energy_spread_ev"] = 0.8,
        })["job_id"];
        Assert.Equal("succeeded", (string)s.Wait(jobId, 600)["state"]);
        r = s.CallOk("job_result", new JsonObject { ["job_id"] = jobId });
        var bfSum = r["summary"]!;
        Assert.Equal("BF-STEM", (string)bfSum["detector_label"]);
        Assert.Equal("inside", (string)bfSum["detector_relation_to_probe"]);
        var vac = (double)bfSum["vacuum_fraction"]!;
        Assert.InRange(vac, 0.02, 0.06); // 連続の極限 (5/25)² = 0.04
        Assert.Equal(2.378, (double)bfSum["chromatic_delta_nm"]!, 0.01); // 1.4 mm × 0.8 eV / 2.3548 / 200 kV
        Assert.Equal(0, (double)bfSum["representative"]!["defocus_nm"]!);
        var bfRows = r["table"]!["rows"]!.AsArray();
        Assert.Equal(6, bfRows.Count);
        foreach (var x in bfRows)
            Assert.Equal((double)x![2]! / vac, (double)x[10]!, 1e-9);
        Assert.Equal([-4.0, 0.0, 4.0, -4.0, 0.0, 4.0], bfRows.Select(x => (double)x![1]!).ToArray());
        Assert.Contains(r["notes"]!.AsArray(), n => (string)n!["code"] == "LOW_ANGLE_TDS");
        Assert.Contains(r["notes"]!.AsArray(), n => (string)n!["code"] == "PIXEL_SIZE_COARSE"); // 261220Cl 追加: λ/(4 sin α) = 25 pm (200 kV・25 mrad) より大きい 40 pm
        var bfNpy = File.ReadAllBytes(Path.Combine((string)r["result_directory"], "bf.npy"));
        Assert.Contains("'shape': (2, 3, 3, 20, 20)", System.Text.Encoding.ASCII.GetString(bfNpy, 10, BitConverter.ToUInt16(bfNpy, 8)));
        Assert.Equal(1, (int)bfSum["representative"]!["defocus_index"]!);
        Assert.True((int)bfSum["vacuum_directions"]! > 0);
        Assert.True(bfSum["negative_pixels"]!["tds"]!["min_before_clamp"] is JsonValue);
        // show_result のマクロ: 厚さ × 焦点の系列 (個数をいったん 1 にして一覧を作り直させる)、Cc・幅、EDX は切る
        s.CallOk("show_result", new JsonObject { ["job_id"] = jobId });
        var mcr = File.ReadAllText(Directory.GetFiles((string)r["result_directory"], "show_*.mcr").Single());
        foreach (var line in new[] { "s.SerialImageMode(True, True)", "s.SerialImageDefocusNum = 1", "_set(s, 'SerialImageDefocusStart', -4)", "_set(s, 'SerialImageDefocusNum', 3)",
                     "_set(s, 'SerialImageThicknessNum', 2)", "_set(s, 'Cc', 1.4)", "_set(s, 'DeltaV', 0.8)", "s.EdxEnabled = False", "_set(s, 'DetectorOuterAngle', 5)" })
            Assert.Contains(line, mcr);

        // 261218Cl 追加 (codex2 a3 §B-2): 収束 20 mrad の ABF (12〜24 mrad) は円錐の縁をまたぐ → 見出しは角度、注記
        var straddle = s.CallOk("simulate_stem", new JsonObject { ["crystal_id"] = si, ["method"] = "per_direction", ["detector"] = "abf", ["convergence_mrad"] = 20, ["angular_step_mrad"] = 2, ["beams"] = 20, ["field_nm"] = 0.4, ["pixel_nm"] = 0.04 });
        // Assert.Equal("STEM (12–24 mrad)", (string)straddle["detector"]); // 261220Cl 変更前: detector は引数と同じ名前、表示名は detector_label
        Assert.Equal(("abf", "STEM (12–24 mrad)"), ((string)straddle["detector"], (string)straddle["detector_label"]));
        // Assert.Equal(21, (int)straddle["probe_grid_across"]!); // 261219Cl 追加。261222Cl 変更前
        Assert.Null(straddle["probe_grid_across"]); // 261222Cl 変更: 晶帯軸の入射方向別は、逆格子にそろえた格子なので正方の格子の分割は出さない (正方の格子で出ることは ImportUserCifPrivacy の [1 0 25])
        Assert.Equal("succeeded", (string)s.Wait((string)straddle["job_id"], 600)["state"]);
        r = s.CallOk("job_result", new JsonObject { ["job_id"] = (string)straddle["job_id"] });
        Assert.Equal("straddling", (string)r["summary"]!["detector_relation_to_probe"]);
        Assert.Contains(r["notes"]!.AsArray(), n => (string)n!["code"] == "DETECTOR_GEOMETRY" && ((string)n["message"]).Contains("straddles"));
        // 261218Cl 追加 (codex2 a5 §2-2): 刻み 2 mrad (21 分割、周期の箱 1.19 nm) に対し 20 nm での探針の広がり 0.8 nm → R 1.49 < 1.5 で「粗すぎる可能性が高い」
        // Assert.Contains(r["notes"]!.AsArray(), n => (string)n!["code"] == "ANGULAR_SAMPLING_FOR_THICKNESS" && ((string)n["message"]).Contains("likely too coarse")); // 261222Cl 変更前
        // 261222Cl 変更: 晶帯軸の入射方向別は逆格子にそろえた格子で計算し、補間が無いので、補間の誤差の注記は出さない (正方の格子で出ることは ImportUserCifPrivacy の [1 0 25])
        Assert.DoesNotContain(r["notes"]!.AsArray(), n => (string)n!["code"] == "ANGULAR_SAMPLING_FOR_THICKNESS");
        Assert.DoesNotContain(r["notes"]!.AsArray(), n => (string)n!["code"] == "PROBE_ALIASING"); // 261222Cl 追加: Cs 0・焦点 0 では R = t α = 0.4 nm、周期 λ/Δθ = 1.25 nm で重ならない
        // 261222Cl 追加 (作者の判断 12-22「警告を出す」): 同じ条件に Cs 1 mm・Scherzer に近い焦点を足すと、R = max |Cs α³ + (f + z) α| ≈ |8 − 0.76| = 7.2 nm (z = 20 nm) が周期 1.25 nm の半分を超える → PROBE_ALIASING
        var aliased = s.CallOk("simulate_stem", new JsonObject { ["crystal_id"] = si, ["method"] = "per_direction", ["detector"] = "abf", ["convergence_mrad"] = 20, ["angular_step_mrad"] = 2, ["beams"] = 20, ["field_nm"] = 0.4, ["pixel_nm"] = 0.04, ["cs_mm"] = 1, ["defocus_nm"] = -57.8 });
        Assert.Equal("succeeded", (string)s.Wait((string)aliased["job_id"], 600)["state"]);
        var aliasNote = s.CallOk("job_result", new JsonObject { ["job_id"] = (string)aliased["job_id"] })["notes"]!.AsArray().Single(n => (string)n!["code"] == "PROBE_ALIASING")!;
        Assert.Contains("radius of about 7.2 nm", (string)aliasNote["message"]!);
        // Assert.Contains("convergence_mrad of", (string)aliasNote["message"]!); // 261222Cl 変更前
        // 261222Cl 変更 (作者の指摘 12-22): 直し方は計算の刻み (R = 8 − 0.756 = 7.244 nm なので必要 λ/(2R) = 0.173 mrad ≥ 最小 0.105) と、実験で変えられる収束半角 (200 kV・Cs 1 mm で最も細いのは約 10 mrad < 20 mrad)。Cs を下げる案は出さない
        Assert.Contains("angular_step_mrad is only a calculation setting: 0.173 or smaller", (string)aliasNote["message"]!);
        Assert.Contains("finest at about 10 mrad", (string)aliasNote["message"]!);
        Assert.DoesNotContain("smaller |cs_mm|", (string)aliasNote["message"]!);

        // 261219Cl 追加: 計算の方法の既定 (auto) は、晶帯軸に平行な入射では行列共有の方法。基底は弾性の角で決まり、beams は使わない (注記)。要約・manifest・show_result のマクロに方法が残る
        var sharedStart = s.CallOk("simulate_stem", new JsonObject
        {
            ["crystal_id"] = si, ["zone"] = A(1, 1, 0), ["beams"] = 40, ["angular_step_mrad"] = 3, ["field_nm"] = 0.8, ["pixel_nm"] = 0.04, ["detector_mrad"] = A(0, 100), ["thickness_nm"] = Range(5, 10, 5),
        });
        // 261225Cl 変更: 行列共有の新しい計算は native が無くても使えるので、CI でも同じ試験を流す
        {
            Assert.Equal("shared_matrix", (string)sharedStart["method_forecast"]);
            Assert.Null(sharedStart["probe_grid_across"]); // 261219Cl: 入射方向別の正方格子の分割
            jobId = (string)sharedStart["job_id"];
            Assert.Equal("succeeded", (string)s.Wait(jobId, 600)["state"]);
            r = s.CallOk("job_result", new JsonObject { ["job_id"] = jobId });
            var cosetSum = r["summary"]!;
            Assert.Equal("shared_matrix", (string)cosetSum["method"]);
            Assert.Null(cosetSum["method_reason"]);
            Assert.Null(cosetSum["beams_requested"]);
            // 261219Cl 追加 (codex2 a26 §A-3 ②): 鍵の意味を固定する。beams_* は入射方向別だけ、matri* は行列共有だけ。manifest の effective も同じ鍵
            Assert.Null(cosetSum["beams_used"]);
            Assert.Equal("auto", (string)cosetSum["method_requested"]);
            Assert.Equal(3, (double)cosetSum["angular_step_mrad"]!);
            Assert.Equal("entrance surface of the specimen", (string)cosetSum["defocus_reference"]); // 261225Cl 変更
            Assert.False((bool)cosetSum["interpolated_between_directions"]!); // 刻みを指定したときは、すべての方向を解く
            var stemEff = JsonNode.Parse(File.ReadAllText(Path.Combine((string)r["result_directory"], "manifest.json")))!["effective"]!;
        // 261221Ch 追加
        Assert.Equal((string)cosetSum["approximation"], (string)stemEff["approximation"]);
        Assert.Equal((string)cosetSum["tds_kernel"], (string)stemEff["calculation"]!["tds_kernel"]);
            foreach (var key in new[] { "method", "method_requested", "defocus_reference", "directions_solved", "solved_direction_step_mrad", "interpolated_between_directions", "angular_step_mrad", "preset" }) // 261225Cl 変更
                Assert.True(JsonNode.DeepEquals(cosetSum[key], stemEff[key]) && stemEff[key] != null, $"{key}: summary {cosetSum[key]}, manifest {stemEff[key]}");
            Assert.Null(stemEff["beams_used"]);
            // 261219Cl 追加 (codex2 a27 §7-3): 使わない鍵は null で残す。丸めた値と、manifest の計算の欄の値も合う
            foreach (var key in new[] { "method_reason", "beams_requested", "beams_used" }) Assert.True(cosetSum.AsObject().ContainsKey(key) && stemEff.AsObject().ContainsKey(key), key);
            Assert.Equal((double)stemEff["angular_step_mrad_used"]!, (double)cosetSum["angular_step_mrad_used"]!, 1e-4);
            Assert.Equal((int)stemEff["calculation"]!["incident_directions_used"]!, (int)cosetSum["incident_directions_used"]!);
            Assert.StartsWith($"{(int)cosetSum["incident_directions_used"]!} directions on the reciprocal lattice of the layers", (string)stemEff["incident_direction_grid"]); // 261222Cl 追加
            Assert.Null(stemEff["tds_slice_nm"]);
            Assert.InRange((double)cosetSum["angular_step_mrad_used"]!, 1, 3);
            Assert.InRange((double)cosetSum["total_mean_last"]!, 0.97, 1.0); // 100 mrad までの検出器にほぼ全部の電子が入る (外は高角の TDS)
            Assert.Contains("shared-matrix method", (string)cosetSum["text"]);
            Assert.Null(cosetSum["reference_quality"]!["elastic_hermitian_max"]); // 測っていない値は null
            string[] codes = [.. r["notes"]!.AsArray().Select(n => (string)n!["code"])];
            Assert.Contains("BEAMS_NOT_USED", codes);
            Assert.DoesNotContain("LOW_ANGLE_TDS", codes); // 261225Cl 変更: 新しい計算は、散漫散乱のあとの回折も含む
            Assert.DoesNotContain("LOW_ANGLE_BEAM_CONVERGENCE", codes);
            Assert.DoesNotContain("ANGULAR_SAMPLING_FOR_THICKNESS", codes);
            s.CallOk("show_result", new JsonObject { ["job_id"] = jobId });
            mcr = File.ReadAllText(Directory.GetFiles((string)r["result_directory"], "show_*.mcr").Single());
            foreach (var line in new[] { "s.Method = 'shared_matrix'", "s.Method = 'auto'", "s.TdsKernel = 'default'", "_set(s, 'AngularResolution', 3)" }) // 261225Cl 変更
                Assert.Contains(line, mcr);
            foreach (var line in new[] { "HolzBothSides", "NumberOfDiffractedWaves", "SliceThickness", "'momentum'" }) Assert.DoesNotContain(line, mcr); // 行列共有の方法が使わない設定は書かない
            // 261219Cl 追加 (codex2 a27 §7-1): 鍵の名前が stem_method だった仕事 (261219 の途中まで) も、行列共有の方法として開ける
            var oldManifest = Path.Combine((string)r["result_directory"], "manifest.json"); var saved = File.ReadAllText(oldManifest);
            var edited = JsonNode.Parse(saved)!.AsObject(); edited["effective"]!["stem_method"] = "shared_matrix"; edited["effective"]!.AsObject().Remove("method");
            File.WriteAllText(oldManifest, edited.ToJsonString());
            s.CallOk("show_result", new JsonObject { ["job_id"] = jobId });
            Assert.Contains(Directory.GetFiles((string)r["result_directory"], "show_*.mcr"), f => File.ReadAllText(f).Contains("s.Method = 'shared_matrix'"));
            // 261225Cl 追加: 角度分解能を省いた仕事は、自動 (0) で開く。無くなった引数は断る
            edited = JsonNode.Parse(saved)!.AsObject(); edited["effective"]!["angular_step_mrad"] = "automatic";
            File.WriteAllText(oldManifest, edited.ToJsonString());
            s.CallOk("show_result", new JsonObject { ["job_id"] = jobId });
            Assert.Contains(Directory.GetFiles((string)r["result_directory"], "show_*.mcr"), f => File.ReadAllText(f).Contains("_set(s, 'AngularResolution', 0)"));
            File.WriteAllText(oldManifest, saved);
        }
        // 無くなった引数は、仕事を始める前に断る (261230Cl 訂正)
        foreach (var gone in new[] { "elastic_limit_mrad", "holz_layers" }) // 261225Cl 変更: 行列共有の以前の設定は無くなった
            Assert.NotNull(s.Call("simulate_stem", new JsonObject { ["crystal_id"] = si, [gone] = 1 })["structuredContent"]!["error"]);

        // 261218Cl 追加: 検出器の名前と角度は片方だけ。名前が無い値は断る
        Assert.Equal("INVALID_ARGUMENT", (string)s.Call("simulate_stem", new JsonObject { ["crystal_id"] = si, ["detector"] = "bf", ["detector_mrad"] = A(0, 5) })["structuredContent"]!["error"]!["code"]);
        Assert.Equal("INVALID_ARGUMENT", (string)s.Call("simulate_stem", new JsonObject { ["crystal_id"] = si, ["detector"] = "adf" })["structuredContent"]!["error"]!["code"]);

        // 変位パラメータの無いレコード (岩塩 AMCSD 0007956)
        var halite = s.ResolveId("amcsd:0007956");
        // var e = s.Call("simulate_haadf", new JsonObject { ["crystal_id"] = halite }); // 261218Cl 変更前 (改名)
        var e = s.Call("simulate_stem", new JsonObject { ["crystal_id"] = halite });
        Assert.True(e["isError"]!.GetValue<bool>());
        Assert.Equal("MISSING_ADP", (string)e["structuredContent"]!["error"]!["code"]);
        // 261218Cl 追加: 収束 10 mrad の ABF (12〜24 mrad) は円盤の外 = 暗視野なので、ADP が無ければ断る。BF は静止格子で計算し注記
        e = s.Call("simulate_stem", new JsonObject { ["crystal_id"] = halite, ["detector"] = "abf", ["convergence_mrad"] = 10 });
        Assert.Equal("MISSING_ADP", (string)e["structuredContent"]!["error"]!["code"]);
        jobId = (string)s.CallOk("simulate_stem", new JsonObject
        {
            ["crystal_id"] = halite, ["angular_step_mrad"] = 2.5, ["field_nm"] = 0.56, ["pixel_nm"] = 0.04, ["detector"] = "bf", ["thickness_nm"] = 5,
        })["job_id"];
        Assert.Equal("succeeded", (string)s.Wait(jobId, 600)["state"]);
        r = s.CallOk("job_result", new JsonObject { ["job_id"] = jobId });
        Assert.True((bool)r["summary"]!["static_lattice"]!);
        Assert.True((double)r["summary"]!["tds_mean_last"]! < 1e-10, $"static lattice TDS {(double)r["summary"]!["tds_mean_last"]!}");
        Assert.Contains(r["notes"]!.AsArray(), n => (string)n!["code"] == "STATIC_LATTICE");
        Assert.DoesNotContain(r["notes"]!.AsArray(), n => (string)n!["code"] == "LOW_ANGLE_TDS");
    }

    /// <summary>261211Cl 追加: 利用者の CIF (import_input)。由来は user、return_policy (既定 by_origin・strict・all) で返す中身が変わる。
    /// 公開の CIF を利用者のファイルとして入れ直しても user (設計 §9.6 の 4)。読めないファイルの中身はエラー文に出ない</summary>
    [Fact]
    public void ImportUserCif()
    {
        using var s = new McpServerProcess();
        s.Initialize();
        var cif = (string)s.CallOk("crystal_structure", new JsonObject { ["crystal_id"] = s.ResolveId("石英") })["files"]!["cif"];
        var work = Path.Combine(s.Home, "work");
        Directory.CreateDirectory(work);
        var mine = Path.Combine(work, "mine.cif");
        File.Copy(cif, mine);
        void Policy(string v) => File.WriteAllText(Path.Combine(s.Home, "settings.json"), v == null ? "{}" : $"{{\"return_policy\":\"{v}\"}}");

        // 既定 (by_origin): 化学式・空間群・格子まで、名前は返さない
        var r = s.CallOk("import_input", new JsonObject { ["file_ref"] = mine });
        var id = (string)r["crystal_id"];
        Assert.StartsWith("user:", id);
        Assert.Equal("user", (string)r["origin"]);
        Assert.Equal("basic", (string)r["disclosure"]);
        Assert.Equal(154, (int)r["space_group_number"]);
        Assert.Null(r["name"]);
        Assert.Equal(2, (int)r["atom_sites"]);
        // crystal_structure も原子の表を返さない
        Assert.Null(s.CallOk("crystal_structure", new JsonObject { ["crystal_id"] = id })["atoms"]);

        // 計算の結果は白リストの要約だけ (図・表・強度・結果の場所なし)。manifest はローカルに出所を持つ
        var job = (string)s.CallOk("simulate_saed", new JsonObject { ["crystal_id"] = id, ["beams"] = 40 })["job_id"];
        Assert.Equal("succeeded", (string)s.Wait(job)["state"]);
        var full = s.Call("job_result", new JsonObject { ["job_id"] = job });
        var sc = full["structuredContent"]!;
        Assert.Equal("summary", (string)sc["disclosure"]);
        Assert.Null(sc["table"]); Assert.Null(sc["artifacts"]); Assert.Null(sc["result_directory"]);
        Assert.Null(sc["summary"]!["strongest_reflections"]); Assert.Null(sc["summary"]!["text"]);
        Assert.DoesNotContain(full["content"]!.AsArray(), c => (string)c!["type"] == "image");
        var manifest = JsonNode.Parse(File.ReadAllText(Path.Combine(s.Home, "jobs", job, "manifest.json")))!;
        Assert.Equal("user", (string)manifest["provenance"]!["origin"]);
        Assert.Contains("mine.cif", (string)manifest["inputs"]!["source"]);

        // strict: 化学式も返さない。注記は符号だけ
        Policy("strict");
        r = s.CallOk("import_input", new JsonObject { ["file_ref"] = mine });
        Assert.Equal("minimal", (string)r["disclosure"]);
        Assert.Null(r["formula"]); Assert.Null(r["space_group"]);
        // all: 全部 (結果の図と表も)。設定は返すたびに読む
        Policy("all");
        sc = s.CallOk("job_result", new JsonObject { ["job_id"] = job });
        Assert.Equal("full", (string)sc["disclosure"]);
        Assert.NotNull(sc["table"]);
        Policy(null);
        Assert.Equal("summary", (string)s.CallOk("job_result", new JsonObject { ["job_id"] = job })["disclosure"]);

        // 誤り: CIF でない中身は文に出さない・相対パス・UNC・知らない user の ID
        var secret = Path.Combine(work, "secret.cif");
        File.WriteAllText(secret, "password = hunter2\n");
        var e = s.Call("import_input", new JsonObject { ["file_ref"] = secret });
        Assert.True(e["isError"]!.GetValue<bool>());
        Assert.Equal("CIF_PARSE_FAILED", (string)e["structuredContent"]!["error"]!["code"]);
        Assert.DoesNotContain("hunter2", e.ToJsonString());
        foreach (var (path, code) in new[] { ("mine.cif", "INPUT_NOT_ALLOWED"), (@"\\server\share\a.cif", "INPUT_NOT_ALLOWED"), (Path.Combine(work, "none.cif"), "INPUT_NOT_FOUND") })
            Assert.Equal(code, (string)s.Call("import_input", new JsonObject { ["file_ref"] = path })["structuredContent"]!["error"]!["code"]);
        Assert.Equal("UNKNOWN_CRYSTAL_ID", (string)s.Call("simulate_saed", new JsonObject { ["crystal_id"] = "user:0123456789abcdef" })["structuredContent"]!["error"]!["code"]);
    }

    /// <summary>261211Cl 追加 (codex2 査読 r_import): 私有の結晶の失敗・注記・strict の欄・保存先・パスと CIF の検査。応答は本文と構造化の両方と stderr を見る</summary>
    [Fact]
    public void ImportUserCifPrivacy()
    {
        using var s = new McpServerProcess();
        s.Initialize();
        var work = Path.Combine(s.Home, "work");
        Directory.CreateDirectory(work);
        void Policy(string v) => File.WriteAllText(Path.Combine(s.Home, "settings.json"), v == null ? "{}" : $"{{\"return_policy\":\"{v}\"}}");
        const string nacl = "data_SecretBlock\n_chemical_name_mineral 'SecretName123'\n_cell_length_a 5.64\n_cell_length_b 5.64\n_cell_length_c 5.64\n" +
            "_cell_angle_alpha 90\n_cell_angle_beta 90\n_cell_angle_gamma 90\n_symmetry_space_group_name_H-M 'F m -3 m'\n" +
            "loop_\n_atom_site_label\n_atom_site_type_symbol\n_atom_site_fract_x\n_atom_site_fract_y\n_atom_site_fract_z\n_atom_site_U_iso_or_equiv\n" +
            "SecretNa Na 0 0 0 0.01\nSecretCl Cl 0.5 0.5 0.5 0.01\n";
        string W(string name, string text) { var f = Path.Combine(work, name); File.WriteAllText(f, text); return f; }
        string Code(JsonNode r) => (string)r["structuredContent"]!["error"]!["code"];
        var mine = W("nacl.cif", nacl);

        // CIF の検査: ブロックの分け方 (複数行の文字列の中の data_・大文字・CR だけの改行)・空間群・元素・座標・格子
        var multi = s.CallOk("import_input", new JsonObject { ["file_ref"] = W("multi.cif", ("data_first\n_publ_section_title\n;\ndata_fake\n_atom_site_fract_x\n_cell_length_a\n;\n\n" +
            nacl.Replace("data_SecretBlock", "  DATA_SecretBlock")).Replace("\n", "\r")) });
        Assert.Equal("CIF_BLOCK_CHOSEN", (string)multi["notes"]![0]!["code"]);
        foreach (var (text, code) in new[]
        {
            ("global_\n" + nacl, "CIF_PARSE_FAILED"),
            (nacl.Replace("_symmetry_space_group_name_H-M 'F m -3 m'", "_symmetry_Int_Tables_number 225"), "CIF_UNKNOWN_SPACE_GROUP"),
            (nacl.Replace("SecretCl Cl", "Qq1 Qq"), "CIF_UNKNOWN_ELEMENT"),
            (nacl.Replace("SecretCl Cl 0.5 0.5 0.5", "SecretCl Cl ? 0.5 0.5"), "CIF_INVALID_SITE"),
            (nacl.Replace("_cell_angle_alpha 90", "_cell_angle_alpha 200"), "CIF_INVALID_CELL"),
            (nacl.Replace("SecretCl Cl 0.5 0.5 0.5", "SecretCl 0.5 0.5 0.5"), "CIF_ATOM_TABLE_UNREADABLE"), // 261231Cl 追加: 値の数が列の数と合わない
        })
            Assert.Equal(code, Code(s.Call("import_input", new JsonObject { ["file_ref"] = W("bad.cif", text) })));
        var cub = s.CallOk("import_input", new JsonObject { ["file_ref"] = W("cub.cif", nacl.Replace("_cell_length_b 5.64", "_cell_length_b 5.70")) });
        Assert.Equal("CELL_ADJUSTED", (string)cub["notes"]![0]!["code"]);
        Assert.Equal(5.64, (double)cub["cell_angstrom_degree"]![1]!, 6); // 計算に使う格子を返す

        // 261231Cl 追加 (作者の決定): 対称操作を確かめられない・占有率が不明、を知らせる (既定の by_origin でも文をそのまま返す。書くのは個数だけ)
        var unsure = s.CallOk("import_input", new JsonObject { ["file_ref"] = W("unsure.cif", nacl.Replace("_atom_site_U_iso_or_equiv\n", "_atom_site_U_iso_or_equiv\n_atom_site_occupancy\n")
            .Replace("0 0 0 0.01", "0 0 0 0.01 1").Replace("0.5 0.5 0.5 0.01", "0.5 0.5 0.5 0.01 ?")) })["notes"]!.AsArray();
        Assert.Contains("Only 0 of the 192 symmetry operations", (string)unsure.Single(n => (string)n!["code"] == "CIF_SYMMETRY_UNCONFIRMED")!["message"]);
        Assert.Contains("1 of the 2 atom sites", (string)unsure.Single(n => (string)n!["code"] == "CIF_OCCUPANCY_UNKNOWN")!["message"]);

        // パス: 別のデータの流れ・フォルダー・8 MiB を超えるファイル
        Assert.Equal("INPUT_NOT_ALLOWED", Code(s.Call("import_input", new JsonObject { ["file_ref"] = mine + ":stream", ["kind"] = "cif" })));
        Assert.Equal("INPUT_READ_FAILED", Code(s.Call("import_input", new JsonObject { ["file_ref"] = work, ["kind"] = "cif" })));
        var big = Path.Combine(work, "big.cif");
        File.WriteAllBytes(big, new byte[(8 << 20) + 1]);
        Assert.Equal("INPUT_TOO_LARGE", Code(s.Call("import_input", new JsonObject { ["file_ref"] = big })));

        // ID はファイルとブロックごと: 同じ中身の写しは同じ ID、1 行違うファイルは別の ID (先の ID の出所は変わらない)
        var id = (string)s.CallOk("import_input", new JsonObject { ["file_ref"] = mine })["crystal_id"];
        Assert.Equal(id, (string)s.CallOk("import_input", new JsonObject { ["file_ref"] = W("copy.cif", nacl) })["crystal_id"]);
        Assert.NotEqual(id, (string)s.CallOk("import_input", new JsonObject { ["file_ref"] = W("other.cif", "# edited\n" + nacl) })["crystal_id"]);

        // 失敗の文面: 全部を返す設定でなければ、本文・構造化の応答とも符号と定型の文だけ (反射の指数・基底の本数・field を返さない)。全文はローカルの error.json
        foreach (var policy in new[] { null, "strict", "all" })
        {
            Policy(policy);
            var start = s.CallOk("simulate_saed", new JsonObject { ["crystal_id"] = id, ["beams"] = 20, ["reflections"] = new JsonArray(A(9, 9, 9)) });
            var job = (string)start["job_id"];
            Assert.Equal(policy == "strict", start["model"] == null); // strict は開始の応答も ID と状態だけ
            s.Wait(job);
            var status = s.Call("job_status", new JsonObject { ["job_id"] = job });
            var result = s.Call("job_result", new JsonObject { ["job_id"] = job });
            foreach (var r in new[] { status, result })
                Assert.Equal(policy == "all", r.ToJsonString().Contains("9 9 9"));
            Assert.Equal(policy == "strict", status["structuredContent"]!["completed"] == null);
            Assert.Equal(policy == "all", result["structuredContent"]!["error"]!["field"] != null);
            Assert.Contains("9 9 9", File.ReadAllText(Path.Combine(s.Home, "jobs", job, "error.json")));
            // 261212Ch: 私有の名前・原子・パスと strict の引数を、本文と構造化データの両方で調べる
            var listing = s.Call("job_list", new());
            Assert.Contains(job, listing["content"].ToJsonString());
            Assert.DoesNotContain("Secret", listing.ToJsonString());
            Assert.DoesNotContain("nacl.cif", listing.ToJsonString());
            Assert.Equal(policy != "strict", listing["content"].ToJsonString().Contains("reflections"));
        }

        // 注記: by_origin では計算で選んだ指数・間隔を書かない。strict は許した符号だけで、ほかは NOTES_WITHHELD にまとめる。要約の欄は strict で ID と経過の秒だけ (261230Cl 訂正)
        foreach (var policy in new[] { null, "strict", "all" })
        {
            Policy(policy);
            var job = (string)s.CallOk("simulate_cbed", new JsonObject { ["crystal_id"] = id, ["zone"] = A(0, 0, 1), ["convergence_mrad"] = 12, ["thickness_nm"] = 50, ["beams"] = 30 })["job_id"];
            Assert.Equal("succeeded", (string)s.Wait(job)["state"]);
            var res = s.Call("job_result", new JsonObject { ["job_id"] = job });
            // 261220Cl 変更 (codex2 a43 #6): strict では、円盤が重なることを示すコードも返さない (格子の大きさの手がかりになる)。ほかに注記があることだけを知らせる
            Assert.Equal(policy == "all", res.ToJsonString().Contains("mrad apart")); // 本文にも出ない
            Assert.Equal(policy != "strict", res.ToJsonString().Contains("DISKS_OVERLAP"));
            if (policy == "strict")
            {
                Assert.Equal("NOTES_WITHHELD", (string)Assert.Single(res["structuredContent"]!["notes"]!.AsArray())!["code"]);
                Assert.Equal(new[] { "crystal_id", "elapsed_s" }, res["structuredContent"]!["summary"]!.AsObject().Select(kv => kv.Key).Order());
            }
            else Assert.Equal(policy == "all", ((string)res["structuredContent"]!["notes"]!.AsArray().Single(n => (string)n!["code"] == "DISKS_OVERLAP")!["message"]!).Contains("mrad apart"));
        }

        // 261218Cl 追加 (codex2 a6 §2-2 A): 刻みの注記は電圧・厚さ・収束角・刻みだけから → by_origin でも原文を返す
        Policy(null);
        // var stemJob = (string)s.CallOk(...)["job_id"]; // 261222Cl 変更前
        var stemStart = s.CallOk("simulate_stem", new JsonObject { ["crystal_id"] = id, ["method"] = "per_direction", ["detector"] = "abf", ["convergence_mrad"] = 20, ["angular_step_mrad"] = 2, ["beams"] = 20, ["field_nm"] = 0.4, ["pixel_nm"] = 0.04,
            ["zone"] = A(1, 0, 25) }); // 261222Cl 変更: 成分の比が 24 を超える軸は、逆格子にそろえた格子の対象外 (StemDirectionGrid.FindZone) → 正方の格子で補間し、刻みの注記が出る
        Assert.Equal(21, (int)stemStart["probe_grid_across"]!); // 261222Cl 追加: 正方の格子の分割
        var stemJob = (string)stemStart["job_id"];
        Assert.Equal("succeeded", (string)s.Wait(stemJob, 600)["state"]);
        var stemRes = s.Call("job_result", new JsonObject { ["job_id"] = stemJob })["structuredContent"]!;
        Assert.Contains(stemRes["notes"]!.AsArray(), n => (string)n!["code"] == "ANGULAR_SAMPLING_FOR_THICKNESS" && ((string)n["message"]).Contains("likely too coarse"));
        Assert.Contains(stemRes["notes"]!.AsArray(), n => (string)n!["code"] == "LOW_ANGLE_BEAM_CONVERGENCE" && ((string)n["message"]).Contains("do not guarantee convergence")); // 261219Cl 追加

        // 261219Cl 追加 (codex2 a27): 私有の結晶では、実際の本数・自動で決まる層の数・行列の次元 (格子の大きさを推せる) を返さない
        var stemSum = stemRes["summary"]!.AsObject();
        Assert.Equal(20, (int)stemSum["beams_requested"]!);
        foreach (var key in new[] { "beams_used", "solved_direction_step_mrad", "directions_solved", "angular_step_mrad_used", "incident_direction_grid", "incident_directions_used", "text" }) Assert.False(stemSum.ContainsKey(key), key); // 261222Cl 変更: 格子の文と方向の数も
        // 261225Cl 削除: 行列の次元の上限で断る試験 (新しい計算には、その上限が無い)
        // 占有率 0 の席だけに変位パラメータがある結晶は、静止格子として扱う (暗視野は断る)
        var emptySite = (string)s.CallOk("import_input", new JsonObject { ["file_ref"] = W("empty.cif", nacl.Replace("_atom_site_U_iso_or_equiv\n", "_atom_site_U_iso_or_equiv\n_atom_site_occupancy\n")
            .Replace("SecretNa Na 0 0 0 0.01", "SecretNa Na 0 0 0 0 1").Replace("SecretCl Cl 0.5 0.5 0.5 0.01", "SecretCl Cl 0.5 0.5 0.5 0.01 0")) })["crystal_id"];
        Assert.Equal("MISSING_ADP", Code(s.Call("simulate_stem", new JsonObject { ["crystal_id"] = emptySite })));

        // 保存先: 私有の結晶の CIF は公開の結晶と別のフォルダー。公開のファイルに私有の名前・ラベルは入らない
        Policy("all");
        var pub = (string)s.CallOk("crystal_structure", new JsonObject { ["crystal_id"] = s.ResolveId("halite") })["files"]!["cif"];
        var priv = (string)s.CallOk("crystal_structure", new JsonObject { ["crystal_id"] = id })["files"]!["cif"];
        Assert.NotEqual(Path.GetDirectoryName(pub), Path.GetDirectoryName(priv));
        Assert.DoesNotContain("Secret", File.ReadAllText(pub));
        Assert.Contains("SecretNa", File.ReadAllText(priv));

        // 261220Cl 追加 (codex2 a32 §1-2): 既定 (by_origin) になるのは、設定のファイルが無いときと、中身が空のオブジェクトのときだけ。null・型違い・知らない値・壊れた中身と、項目名の誤り (codex2 a44) は strict
        var settings = Path.Combine(s.Home, "settings.json");
        JsonObject Structure() => s.CallOk("crystal_structure", new JsonObject { ["crystal_id"] = id });
        foreach (var (text, strict) in new[] { ("{}", false), ("{\"return_polcy\":\"strict\"}", true), ("null", true), ("[]", true), ("{\"return_policy\":null}", true), ("{\"return_policy\":5}", true),
            ("{\"return_policy\":\"All\"}", true), ("{\"return_policy\":", true), ("", true), ("{\"return_policy\":\"by_origin\"}", false) })
        {
            File.WriteAllText(settings, text);
            Assert.True(strict == (Structure()["formula"] == null), text);
        }
        File.Delete(settings);
        Assert.NotNull(Structure()["formula"]);

        // 261220Cl 追加 (codex2 a32 §1-1): その場で答える道具も、by_origin では私有の名前・ラベル・ファイル名を、本文と構造化データのどちらにも書かない
        // 261230Cl 変更前
        // JsonArray Ref(int[] hkl, double deg) => [new JsonObject { ["hkl"] = A(hkl), ["angle_deg"] = deg }];
        // var spots = Ref([2, 0, 0], 0); spots.Add(Ref([0, 2, 0], 90)[0]!.DeepClone());
        JsonArray spots = [new JsonObject { ["hkl"] = A(2, 0, 0), ["angle_deg"] = 0 }, new JsonObject { ["hkl"] = A(0, 2, 0), ["angle_deg"] = 90 }]; // 261230Cl 変更
        foreach (var (tool, args) in new (string, JsonObject)[]
        {
            ("crystal_structure", new() { ["crystal_id"] = id }),
            ("crystal_geometry", new() { ["crystal_id"] = id, ["planes"] = new JsonArray(A(1, 1, 1)) }),
            ("powder_pattern", new() { ["crystal_id"] = id }),
            ("stereonet", new() { ["crystal_id"] = id, ["planes"] = new JsonArray(A(1, 1, 1)) }),
            ("electron_trajectory", new() { ["crystal_id"] = id, ["electrons"] = 500 }),
            ("index_spot_pattern", new() { ["crystal_ids"] = new JsonArray(id), ["d1_angstrom"] = 2.82, ["d2_angstrom"] = 2.82, ["angle_deg"] = 90 }),
            ("holder_tilt", new() { ["crystal_id"] = id, ["reference_spots"] = spots, ["tilt_x_direction_deg"] = 0, ["tilt_y_polarity"] = "+", ["tilt_x_limit_deg"] = 45, ["tilt_y_limit_deg"] = 45, ["targets"] = new JsonArray(A(1, 0, 1)) }),
            ("list_imported_crystals", []),
            ("import_input", new() { ["file_ref"] = mine }),
        })
        {
            var all = s.Call(tool, args);
            Assert.False(all["isError"]?.GetValue<bool>() == true, tool + ": " + all.ToJsonString());
            foreach (var secret in new[] { "Secret", "nacl.cif" })
                Assert.False(all.ToJsonString().Contains(secret), tool + " " + secret);
        }

        // 261220Cl 追加 (codex2 a32 §2-4): 忘れると、crystal_structure が書いた構造の写しも消える
        // 261220Cl 変更 (codex2 a34 §B-6): 利用者が編集したファイルは残して、そう答える。元に戻せば、次に消える
        Assert.True(File.Exists(priv));
        var written = File.ReadAllBytes(priv);
        File.AppendAllText(priv, "# edited by the user\n");
        var forget = s.CallOk("forget_imported_crystal", new JsonObject { ["crystal_id"] = id });
        Assert.Equal((true, "[\"structure.cif\"]"), ((bool)forget["forgotten"]!, forget["files_left"]!.ToJsonString()));
        Assert.EndsWith("# edited by the user\n", File.ReadAllText(priv));
        Assert.False(File.Exists(Path.Combine(Path.GetDirectoryName(priv)!, "atoms.csv")));
        File.WriteAllBytes(priv, written);
        Assert.True((bool)s.CallOk("forget_imported_crystal", new JsonObject { ["crystal_id"] = id })["forgotten"]!);
        Assert.False(Directory.Exists(Path.GetDirectoryName(priv)));
        Assert.False((bool)s.CallOk("forget_imported_crystal", new JsonObject { ["crystal_id"] = id })["forgotten"]!);
        Assert.True(File.Exists(pub));

        // stderr にも私有の中身を書かない
        Assert.DoesNotContain(s.StderrLines, l => l.Contains("Secret"));
    }

    /// <summary>261211Cl 追加: crystal_geometry (面間隔・角度・晶帯軸・等価な面・消滅則・構造因子、六方の 4 指数、私有の結晶の扱い)</summary>
    [Fact]
    public void CrystalGeometry()
    {
        using var s = new McpServerProcess();
        s.Initialize();
        var si = s.ResolveId("silicon");
        var r = s.CallOk("crystal_geometry", new JsonObject
        {
            ["crystal_id"] = si, ["planes"] = new JsonArray(A(1, 1, 1), A(1, -1, 1), A(2, 0, 0), A(-1, -1, -1)), ["directions"] = new JsonArray(A(1, 1, 0), A(0, 0, 1)),
        });
        var p = r["planes"]!.AsArray();
        Assert.Equal(5.43094 / Math.Sqrt(3), (double)p[0]!["d_angstrom"]!, 3);
        Assert.Equal(8, (int)p[0]!["multiplicity"]!);
        Assert.Null(p[0]!["forbidden_by"]);
        Assert.NotNull(p[2]!["forbidden_by"]); // Fd-3m の (200)
        Assert.Equal(18.2, (double)p[0]!["f_electron"]!["amplitude_angstrom"]!, 1); // Si (111): 4√2 f_e (Å)
        Assert.Equal(58.9, (double)p[0]!["f_xray"]!["amplitude_electrons"]!, 1); // 4√2 f_x (電子)
        Assert.True((double)p[2]!["f_electron"]!["amplitude_angstrom"]! < 1e-9);
        JsonNode Pair(string a, string b) => r["pairs"]!.AsArray().Single(x => (string)x!["a"] == a && (string)x!["b"] == b)!;
        Assert.Equal(70.5288, (double)Pair("(1 1 1)", "(1 -1 1)")["angle_deg"]!, 3);
        Assert.Equal([1, 0, -1], Pair("(1 1 1)", "(1 -1 1)")["zone_axis"]!.AsArray().Select(x => (int)x!));
        Assert.Equal(180, (double)Pair("(1 1 1)", "(-1 -1 -1)")["angle_deg"]!, 6); // 反平行は 180°
        Assert.True((bool)Pair("(1 -1 1)", "[1 1 0]")["direction_in_plane"]!);
        Assert.Equal([1, -1, 0], Pair("[1 1 0]", "[0 0 1]")["common_plane"]!.AsArray().Select(x => (int)x!));
        // 261211Cl 追加 (codex 査読): 消滅則で禁制なら F は厳密に 0 で位相は null、周期は格子心を考える (F 格子の [110] は a/√2)、範囲の外では F を返さない
        Assert.Equal(0, (double)p[2]!["f_electron"]!["amplitude_angstrom"]!);
        Assert.Null(p[2]!["f_electron"]!["phase_deg"]);
        Assert.Equal(5.43094 / Math.Sqrt(2), (double)r["directions"]![0]!["repeat_angstrom"]!, 3);
        var far = s.CallOk("crystal_geometry", new JsonObject { ["crystal_id"] = si, ["planes"] = new JsonArray(A(99, 99, 99)), ["directions"] = new JsonArray(A(2, 2, 0)) });
        Assert.Null(far["planes"]![0]!["f_electron"]);
        Assert.NotNull(far["planes"]![0]!["f_omitted"]);
        Assert.Equal(5.43094 / Math.Sqrt(2), (double)far["directions"]![0]!["repeat_angstrom"]!, 3);

        // 六方の 4 指数: 返す指数も 4 指数
        var q = s.CallOk("crystal_geometry", new JsonObject
        {
            ["crystal_id"] = s.ResolveId("石英"), ["planes"] = new JsonArray(A(1, 0, -1, 1), A(0, 1, -1, 1)), ["directions"] = new JsonArray(A(2, -1, -1, 0), A(0, 0, 0, 1)),
        });
        Assert.Equal(4, q["planes"]![0]!["equivalents"]![0]!.AsArray().Count);
        Assert.Equal([-1, -1, 2, 3], q["pairs"]!.AsArray().Single(x => (string)x!["a"] == "(1 0 -1 1)" && (string)x!["b"] == "(0 1 -1 1)")!["zone_axis"]!.AsArray().Select(x => (int)x!)); // 261211Cl 追加 (codex 査読)
        Assert.Equal(90, (double)q["pairs"]!.AsArray().Single(x => (string)x!["a"] == "[2 -1 -1 0]")!["angle_deg"]!, 6);
        foreach (var (args, field) in new[]
        {
            (new JsonObject { ["crystal_id"] = si }, "/planes"),
            (new JsonObject { ["crystal_id"] = si, ["planes"] = new JsonArray(A(0, 0, 0)) }, "/planes/0"),
            (new JsonObject { ["crystal_id"] = si, ["planes"] = new JsonArray(A(1, 0, -1, 1)) }, "/planes/0"), // 立方晶に 4 指数
        })
            Assert.Equal(field, (string)s.Call("crystal_geometry", args)["structuredContent"]!["error"]!["field"]);

        // 私有の結晶: by_origin は構造因子を返さない、strict は何も返さない
        var cif = (string)s.CallOk("crystal_structure", new JsonObject { ["crystal_id"] = si })["files"]!["cif"];
        var id = (string)s.CallOk("import_input", new JsonObject { ["file_ref"] = cif })["crystal_id"];
        var u = s.CallOk("crystal_geometry", new JsonObject { ["crystal_id"] = id, ["planes"] = new JsonArray(A(1, 1, 1)) });
        Assert.Equal(5.43094 / Math.Sqrt(3), (double)u["planes"]![0]!["d_angstrom"]!, 3);
        Assert.Null(u["planes"]![0]!["f_electron"]);
        File.WriteAllText(Path.Combine(s.Home, "settings.json"), "{\"return_policy\":\"strict\"}");
        Assert.Equal("WITHHELD_BY_SETTING", (string)s.Call("crystal_geometry", new JsonObject { ["crystal_id"] = id, ["planes"] = new JsonArray(A(1, 1, 1)) })["structuredContent"]!["error"]!["code"]);
    }

    /// <summary>261211Cl 追加: index_spot_pattern (2 つの斑点の d となす角から晶帯軸、複数の結晶の順位、六方の 4 指数、誤りと私有の結晶の扱い)</summary>
    [Fact]
    public void IndexSpotPattern()
    {
        using var s = new McpServerProcess();
        s.Initialize();
        var si = s.ResolveId("silicon");
        var qz = s.ResolveId("石英");
        // Si の (111) と (-111) は 70.53° で晶帯軸 <110>。石英には当てはまらない
        var r = s.CallOk("index_spot_pattern", new JsonObject { ["crystal_ids"] = new JsonArray(qz, si), ["d1_angstrom"] = 3.1355, ["d2_angstrom"] = 3.1355, ["angle_deg"] = 70.53 });
        Assert.Equal(si, (string)r["ranking"]![0]!["crystal_id"]);
        Assert.Null(r["ranking"]![1]!["best_score"]);
        var sol = r["crystals"]!.AsArray().Single(c => (string)c!["crystal_id"] == si)!["solutions"]!.AsArray();
        Assert.Single(sol); // 対称で移り合う解は 1 つ
        var zone = sol[0]!["zone_axis"]!.AsArray().Select(x => Math.Abs((int)x!)).OrderBy(x => x).ToArray();
        Assert.Equal(new[] { 0, 1, 1 }, zone);
        Assert.True((double)sol[0]!["score"]! < 0.1);
        Assert.Equal(5.43094 / 2, (double)sol[0]!["d3_angstrom"]!, 3); // g1 − g2 = {200}
        // d3 は照合: 合えば残り、合わなければ解なし
        JsonObject Ask(JsonNode ids, double d1, double d2, double angle, Action<JsonObject> more = null)
        {
            var o = new JsonObject { ["crystal_ids"] = ids.DeepClone(), ["d1_angstrom"] = d1, ["d2_angstrom"] = d2, ["angle_deg"] = angle };
            more?.Invoke(o);
            return o;
        }
        JsonArray Sols(JsonObject args) => s.CallOk("index_spot_pattern", args)["crystals"]![0]!["solutions"]!.AsArray();
        var siIds = new JsonArray(si);
        Assert.Single(Sols(Ask(siIds, 3.1355, 3.1355, 70.53, o => o["d3_angstrom"] = 2.7155)));
        Assert.Empty(Sols(Ask(siIds, 3.1355, 3.1355, 70.53, o => o["d3_angstrom"] = 2.0)));
        // 261211Cl 追加 (codex 査読 r_index): 二重回折の (200) は既定では除き、include_forbidden で許して禁制の則を示す。格子心 (F) の消滅は許しても除く
        Assert.Empty(Sols(Ask(siIds, 2.7155, 3.1356, 54.74)));
        var dd = Sols(Ask(siIds, 2.7155, 3.1356, 54.74, o => o["include_forbidden"] = true));
        Assert.NotEmpty(dd);
        Assert.NotNull(dd[0]!["g1_forbidden_by"]);
        Assert.Null(dd[0]!["g2_forbidden_by"]);
        Assert.Empty(Sols(Ask(siIds, 5.43094, 5.43094, 90, o => o["include_forbidden"] = true))); // {100} は F で禁制
        // 石英の (10-10) 2 つが 60° なら [0001]、4 指数も返す
        var q = s.CallOk("index_spot_pattern", new JsonObject { ["crystal_ids"] = new JsonArray(qz), ["d1_angstrom"] = 4.255, ["d2_angstrom"] = 4.255, ["angle_deg"] = 60 });
        var qs = q["crystals"]![0]!["solutions"]![0]!;
        Assert.Equal(new[] { 0, 0, 1 }, qs["zone_axis"]!.AsArray().Select(x => Math.Abs((int)x!)));
        Assert.Equal(4, qs["zone_axis_4"]!.AsArray().Count);
        // 誤り: 必須の欠け、小さすぎる d (探索が大きすぎる・極小で溢れない)、一直線、型の違い
        string Code(JsonObject args) => (string)s.Call("index_spot_pattern", args)["structuredContent"]!["error"]!["code"];
        Assert.Equal("MISSING_ARGUMENT", Code(new JsonObject { ["crystal_ids"] = new JsonArray(si), ["d2_angstrom"] = 3.0, ["angle_deg"] = 60 }));
        Assert.Equal("MISSING_ARGUMENT", Code(new JsonObject { ["d1_angstrom"] = 3.0, ["d2_angstrom"] = 3.0, ["angle_deg"] = 60 }));
        Assert.Equal("INVALID_ARGUMENT", Code(Ask(siIds, 0.05, 0.05, 60)));
        Assert.Equal("INVALID_ARGUMENT", Code(Ask(siIds, 5e-6, 5e-6, 60)));
        Assert.Equal("INVALID_ARGUMENT", Code(Ask(siIds, 3.1355, 3.1355, 180)));
        Assert.Equal("INVALID_ARGUMENT", Code(Ask(siIds, 3.1355, 3.1355, 70.53, o => o["include_forbidden"] = "true")));
        // 私有の結晶: by_origin は指数づけを返す、strict は断る
        var cif = (string)s.CallOk("crystal_structure", new JsonObject { ["crystal_id"] = si })["files"]!["cif"];
        var id = (string)s.CallOk("import_input", new JsonObject { ["file_ref"] = cif })["crystal_id"];
        var u = new JsonObject { ["crystal_ids"] = new JsonArray(id), ["d1_angstrom"] = 3.1355, ["d2_angstrom"] = 3.1355, ["angle_deg"] = 70.53 };
        Assert.Single(s.CallOk("index_spot_pattern", (JsonObject)u.DeepClone())["crystals"]![0]!["solutions"]!.AsArray());

        // 261211Cl 追加 (codex 査読 r_index): P1 (a=4, b=5, c=6 Å、直交) の (100)(010) と (100)(0-10) は同じ操作では移らない別の割り当て → 2 件。
        // 型の記号の電荷 (O2-) は中性として読み、注記で知らせる (作者の判断 12-11)
        var work = Path.Combine(s.Home, "work");
        Directory.CreateDirectory(work);
        var p1File = Path.Combine(work, "p1.cif");
        File.WriteAllText(p1File, "data_p1\n_cell_length_a 4\n_cell_length_b 5\n_cell_length_c 6\n_cell_angle_alpha 90\n_cell_angle_beta 90\n_cell_angle_gamma 90\n" +
            "_symmetry_space_group_name_H-M 'P 1'\nloop_\n_atom_site_label\n_atom_site_type_symbol\n_atom_site_fract_x\n_atom_site_fract_y\n_atom_site_fract_z\n_atom_site_U_iso_or_equiv\n" +
            "O1 O2- 0.1 0.2 0.3 0.01\n");
        var p1 = s.CallOk("import_input", new JsonObject { ["file_ref"] = p1File });
        Assert.Contains(p1["notes"]!.AsArray(), n => (string)n!["code"] == "CIF_CHARGES_IGNORED");
        var p1Id = (string)p1["crystal_id"];
        var two = Sols(Ask(new JsonArray(p1Id), 4, 5, 90));
        Assert.Equal(2, two.Count);
        Assert.All(two, x => Assert.Equal(new[] { 0, 0, 1 }, x!["zone_axis"]!.AsArray().Select(v => Math.Abs((int)v!))));

        File.WriteAllText(Path.Combine(s.Home, "settings.json"), "{\"return_policy\":\"strict\"}");
        Assert.Equal("WITHHELD_BY_SETTING", (string)s.Call("index_spot_pattern", (JsonObject)u.DeepClone())["structuredContent"]!["error"]!["code"]);
        // 断るときの欄は元の配列の添字 (同じ ID の重複を除く前)
        Assert.Equal("/crystal_ids/2", (string)s.Call("index_spot_pattern", Ask(new JsonArray(si, si, id), 3.1355, 3.1355, 70.53))["structuredContent"]!["error"]!["field"]);
    }

    /// <summary>261211Cl 追加: holder_tilt (二軸傾斜ホルダーの傾斜の案内)。Si の [001] で (200) が右・(020) が上なら、φ = 0 で [101] は Tilt X 45°・[011] は Tilt Y 45° (極性 +)。
    /// φ を回して斑点も同じだけ回せば答えは同じ・晶帯軸の符号は斑点の回る向き・今の傾きから戻る・回転行列の往復・六方の 4 指数・誤り・私有の結晶</summary>
    [Fact]
    public void HolderTilt()
    {
        using var s = new McpServerProcess();
        s.Initialize();
        var si = s.ResolveId("silicon");
        static JsonArray A(params int[] v) => [.. v.Select(x => (JsonNode)x)];
        JsonObject Ask(string id, double a1, double a2, Action<JsonObject> more = null, int[] g1 = null, int[] g2 = null)
        {
            var o = new JsonObject
            {
                ["crystal_id"] = id,
                ["reference_spots"] = new JsonArray(new JsonObject { ["hkl"] = A(g1 ?? [2, 0, 0]), ["angle_deg"] = a1 }, new JsonObject { ["hkl"] = A(g2 ?? [0, 2, 0]), ["angle_deg"] = a2 }),
                ["tilt_x_direction_deg"] = 0, ["tilt_y_polarity"] = "+", ["tilt_x_limit_deg"] = 45, ["tilt_y_limit_deg"] = 45,
            };
            more?.Invoke(o);
            return o;
        }
        JsonNode First(JsonObject r) => r["targets"]![0]!["solutions"]![0]!;
        double[] Tilt(JsonNode sol) => [.. sol["tilt_deg"]!.AsArray().Select(x => (double)x!)];

        var r = s.CallOk("holder_tilt", Ask(si, 0, 90, o => { o["targets"] = new JsonArray(A(1, 0, 1), A(0, 1, 1), A(0, 0, 1)); o["include_equivalent"] = false; }));
        Assert.Equal(new[] { 0, 0, 1 }, r["current"]!["zone_axis"]!.AsArray().Select(x => (int)x!));
        Assert.Equal(0, (double)r["current"]!["reference_misfit_deg"]!, 6);
        var t = r["targets"]!.AsArray();
        Assert.Equal(new[] { 45.0, 0 }, Tilt(t[0]!["solutions"]![0]!), new Tol(1e-6));
        Assert.Equal(new[] { 0, 45.0 }, Tilt(t[1]!["solutions"]![0]!), new Tol(1e-6));
        Assert.Equal(new[] { 0.0, 0 }, Tilt(t[2]!["solutions"]![0]!), new Tol(1e-6));
        Assert.True((bool)t[0]!["solutions"]![0]!["reachable"]!);
        Assert.Equal(45, (double)t[0]!["solutions"]![0]!["angle_from_current_deg"]!, 6);
        // 目印: [001] で最も短い許された反射は {220} ((200) は禁制)、最も小さい向きは (220) の 45°、平行でない次は (-220) の 135°
        var checks = t[2]!["solutions"]![0]!["check_spots"]!.AsArray();
        Assert.Equal(2, checks.Count);
        Assert.Equal(new[] { 2, 2, 0 }, checks[0]!["hkl"]!.AsArray().Select(x => (int)x!));
        Assert.Equal(45, (double)checks[0]!["screen_angle_deg"]!, 6);
        Assert.Equal(new[] { -2, 2, 0 }, checks[1]!["hkl"]!.AsArray().Select(x => (int)x!));
        Assert.Equal(135, (double)checks[1]!["screen_angle_deg"]!, 6);
        // 261211Cl 追加 (codex 査読 r_tilt): φ は正の Tilt X でビームが動く向き。φ = 90° なら上の [011] は Tilt X +45°、右の [101] は Tilt Y −45° (極性 + は φ + 90° = 左へ)
        var up = s.CallOk("holder_tilt", Ask(si, 0, 90, o => { o["tilt_x_direction_deg"] = 90; o["targets"] = new JsonArray(A(0, 1, 1), A(1, 0, 1)); o["include_equivalent"] = false; }))["targets"]!.AsArray();
        Assert.Equal(new[] { 45.0, 0 }, Tilt(up[0]!["solutions"]![0]!), new Tol(1e-6));
        Assert.Equal(new[] { 0, -45.0 }, Tilt(up[1]!["solutions"]![0]!), new Tol(1e-6));
        // Tilt Y = −90° の特異点: [0-10] へは Tilt X は任意なので今の Tilt X のまま、限界 90° なら届く
        var pole = s.CallOk("holder_tilt", Ask(si, 0, 90, o => { o["tilt_x_limit_deg"] = 90; o["tilt_y_limit_deg"] = 90; o["targets"] = new JsonArray(A(0, -1, 0)); o["include_equivalent"] = false; }));
        Assert.Equal(new[] { 0, -90.0 }, Tilt(First(pole)), new Tol(1e-6));
        Assert.True((bool)First(pole)["reachable"]!);
        // 目標の方位では [011] が +Z (回転行列の 3 行目と (0,1,1)/√2 の内積が 1)
        var rot = t[1]!["solutions"]![0]!["rotation_row_major"]!.AsArray().Select(x => (double)x!).ToArray();
        Assert.Equal(1, (rot[7] + rot[8]) / Math.Sqrt(2), 9);
        // 極性 − なら Tilt Y の符号が反転
        var minus = s.CallOk("holder_tilt", Ask(si, 0, 90, o => { o["tilt_y_polarity"] = "-"; o["targets"] = new JsonArray(A(0, 1, 1)); o["include_equivalent"] = false; }));
        Assert.Equal(new[] { 0, -45.0 }, Tilt(First(minus)), new Tol(1e-6));
        // φ を −29° にして斑点も −29° 回せば同じ答え (画面の TEM holder 窓の既定)
        var rotated = s.CallOk("holder_tilt", Ask(si, -29, 61, o => { o["tilt_x_direction_deg"] = -29; o["targets"] = new JsonArray(A(1, 0, 1)); o["include_equivalent"] = false; }));
        Assert.Equal(new[] { 45.0, 0 }, Tilt(First(rotated)), new Tol(1e-6));
        // 等価な <110> は 12 本、限界 45° で届くのは [001] から 45° の 4 本
        var eq = s.CallOk("holder_tilt", Ask(si, 0, 90, o => o["targets"] = new JsonArray(A(1, 0, 1))))["targets"]![0]!;
        Assert.Equal(12, (int)eq["equivalent_axes"]!);
        Assert.Equal(4, (int)eq["reachable"]!);
        // 件数の上限 1 でも、指定した符号の軸 [00-1] の解は requested に (等価な [001] が先に並ぶ)
        var req = s.CallOk("holder_tilt", Ask(si, 0, 90, o => { o["targets"] = new JsonArray(A(0, 0, -1)); o["max_results"] = 1; }))["targets"]![0]!;
        Assert.Equal(new[] { 0, 0, 1 }, req["solutions"]![0]!["zone_axis"]!.AsArray().Select(x => (int)x!));
        Assert.Equal(new[] { 0, 0, -1 }, req["requested"]!["zone_axis"]!.AsArray().Select(x => (int)x!));
        Assert.False((bool)req["requested"]!["reachable"]!);
        // 今の傾きが限界の外なら注記
        var beyond = s.CallOk("holder_tilt", Ask(si, 0, 90, o => { o["current_tilt_x_deg"] = 50; o["targets"] = new JsonArray(A(0, 0, 1)); }));
        Assert.Contains(beyond["notes"]!.AsArray(), n => (string)n!["code"] == "CURRENT_TILT_BEYOND_LIMITS");
        // 今の傾きのもとでの方位なら、今の晶帯軸へはその傾きのまま
        var back = s.CallOk("holder_tilt", Ask(si, 0, 90, o => { o["current_tilt_x_deg"] = 10; o["current_tilt_y_deg"] = 5; o["targets"] = new JsonArray(A(0, 0, 1)); o["include_equivalent"] = false; }));
        Assert.Equal(new[] { 10.0, 5 }, Tilt(First(back)), new Tol(1e-6));
        Assert.Equal(new[] { 0.0, 0 }, First(back)["change_deg"]!.AsArray().Select(x => (double)x!).ToArray(), new Tol(1e-6));
        // 回転行列で渡しても同じ
        var viaRot = s.CallOk("holder_tilt", new JsonObject
        {
            ["crystal_id"] = si, ["current_rotation_row_major"] = r["current"]!["rotation_row_major"]!.DeepClone(), ["tilt_x_direction_deg"] = 0, ["tilt_y_polarity"] = "+",
            ["tilt_x_limit_deg"] = 45, ["tilt_y_limit_deg"] = 45, ["targets"] = new JsonArray(A(1, 0, 1)), ["include_equivalent"] = false,
        });
        Assert.Equal(new[] { 45.0, 0 }, Tilt(First(viaRot)), new Tol(1e-6));
        // 斑点が時計回りなら晶帯軸は [00-1]、[001] は 180° 先で届かない
        var flip = s.CallOk("holder_tilt", Ask(si, 0, -90, o => { o["targets"] = new JsonArray(A(0, 0, 1)); o["include_equivalent"] = false; }));
        Assert.Equal(new[] { 0, 0, -1 }, flip["current"]!["zone_axis"]!.AsArray().Select(x => (int)x!));
        Assert.False((bool)First(flip)["reachable"]!);
        Assert.Equal(180, (double)First(flip)["angle_from_current_deg"]!, 6);
        // 目標なし: 届く晶帯軸を近い順に (先頭は今の [001])。既定の注記
        var search = s.CallOk("holder_tilt", new JsonObject { ["crystal_id"] = si, ["reference_spots"] = Ask(si, 0, 90)["reference_spots"]!.DeepClone(), ["search_max_index"] = 2 });
        Assert.Equal(new[] { 0, 0, 1 }, search["zone_axes"]![0]!["zone_axis"]!.AsArray().Select(x => (int)x!));
        Assert.All(search["zone_axes"]!.AsArray(), z => Assert.True((bool)z!["reachable"]!));
        Assert.Contains(search["notes"]!.AsArray(), n => (string)n!["code"] == "DEFAULT_APPLIED");
        Assert.Equal(-29, (double)search["holder"]!["tilt_x_direction_deg"]!);
        // 測った角度が計算と 10° 違えば知らせる
        var mis = s.Call("holder_tilt", Ask(si, 0, 80, o => o["targets"] = new JsonArray(A(1, 0, 1))));
        Assert.Equal(-10, (double)mis["structuredContent"]!["current"]!["reference_misfit_deg"]!, 6);
        Assert.Contains("misfit is large", (string)mis["content"]![0]!["text"]);
        Assert.Contains(mis["structuredContent"]!["notes"]!.AsArray(), n => (string)n!["code"] == "REFERENCE_MISFIT");

        // 六方: 石英の (10-10) と (01-10) が 60° なら [0001]。目標も 4 指数で
        var qz = s.ResolveId("石英");
        var q = s.CallOk("holder_tilt", Ask(qz, 0, 60, o => o["targets"] = new JsonArray(A(2, -1, -1, 0)), g1: [1, 0, -1, 0], g2: [0, 1, -1, 0]));
        Assert.Equal(new[] { 0, 0, 0, 1 }, q["current"]!["zone_axis"]!.AsArray().Select(x => (int)x!));
        Assert.Equal(4, First(q)["zone_axis"]!.AsArray().Count);
        Assert.Equal(0, (double)q["current"]!["reference_misfit_deg"]!, 6);

        // 誤り
        string Code(JsonObject args) => (string)s.Call("holder_tilt", args)["structuredContent"]!["error"]!["code"];
        Assert.Equal("MISSING_ARGUMENT", Code(new JsonObject { ["crystal_id"] = si }));
        Assert.Equal("INVALID_ARGUMENT", Code(Ask(si, 0, 90, o => o["current_rotation_row_major"] = new JsonArray(1, 0, 0, 0, 1, 0, 0, 0, 1))));
        Assert.Equal("INVALID_ARGUMENT", Code(Ask(si, 0, 90, g2: [4, 0, 0]))); // 平行な面
        Assert.Equal("INVALID_ARGUMENT", Code(Ask(si, 30, 30))); // 同じ向き
        Assert.Equal("INVALID_ARGUMENT", Code(Ask(si, 0, 5))); // 測った開きが 10° 未満
        Assert.Equal("INVALID_ARGUMENT", Code(Ask(si, 0, 90, g1: [8, 0, 0], g2: [8, 1, 0]))); // 計算の開きが 7°
        Assert.Equal("INVALID_ARGUMENT", Code(new JsonObject { ["crystal_id"] = si, ["current_rotation_row_major"] = new JsonArray(1, 0, 0, 0, 1, 0, 0, 0, -1) })); // 鏡映
        Assert.Equal("INVALID_ARGUMENT", Code(Ask(si, 0, 90, o => o["tilt_y_polarity"] = "x")));
        Assert.Equal("INVALID_ARGUMENT", Code(Ask(si, 0, 90, o => { o["targets"] = new JsonArray(A(0, 0, 1)); o["search_max_index"] = 2; })));
        Assert.Equal("INVALID_ARGUMENT", Code(Ask(si, 0, 90, o => o["targets"] = new JsonArray(A(1, 0, -1, 0))))); // 立方に 4 指数
        Assert.Equal("INVALID_ARGUMENT", Code(new JsonObject { ["crystal_id"] = si, ["reference_spots"] = new JsonArray(new JsonObject { ["hkl"] = A(2, 0, 0) }, new JsonObject { ["hkl"] = A(0, 2, 0), ["angle_deg"] = 90 }) }));

        // 私有の結晶: by_origin は返す、strict は断る
        var cif = (string)s.CallOk("crystal_structure", new JsonObject { ["crystal_id"] = si })["files"]!["cif"];
        var id = (string)s.CallOk("import_input", new JsonObject { ["file_ref"] = cif })["crystal_id"];
        Assert.Equal(new[] { 45.0, 0 }, Tilt(First(s.CallOk("holder_tilt", Ask(id, 0, 90, o => { o["targets"] = new JsonArray(A(1, 0, 1)); o["include_equivalent"] = false; })))), new Tol(1e-6));
        File.WriteAllText(Path.Combine(s.Home, "settings.json"), "{\"return_policy\":\"strict\"}");
        Assert.Equal("WITHHELD_BY_SETTING", Code(Ask(id, 0, 90)));
    }

    /// <summary>261211Cl 追加: powder_pattern (X 線・電子・中性子の粉末のピーク、強度の比を crystal_geometry の |F| と角度の因子から独立に、面間隔の等しい反射の結合、
    /// 六方の 4 指数、極性の結晶の Friedel の対、打ち切り、誤りと私有の結晶の扱い)</summary>
    [Fact]
    public void PowderPattern()
    {
        using var s = new McpServerProcess();
        s.Initialize();
        var si = s.ResolveId("silicon");
        string Code(JsonObject a) => (string)s.Call("powder_pattern", a)["structuredContent"]!["error"]!["code"];
        static int[] Hkl(JsonNode x) => [.. x["hkl"]!.AsArray().Select(v => (int)v!)];

        // Si、Cu Kα1、2θ ≤ 140°: 11 本。(200) は空間群で禁制、(222) は空間群では許されるが原子の位置で強度 0 なので出ない。(511) と (333) は 1 本 (多重度 24 + 8)
        var r = s.CallOk("powder_pattern", new JsonObject { ["crystal_id"] = si, ["two_theta_max_deg"] = 140, ["anomalous_dispersion"] = false });
        var p = r["peaks"]!.AsArray();
        Assert.Equal(11, p.Count);
        Assert.Equal(1.540593, (double)r["wavelength_angstrom"]!, 5);
        Assert.Equal([1, 1, 1], Hkl(p[0]!["reflections"]![0]!));
        Assert.Equal(8, (int)p[0]!["multiplicity"]!);
        Assert.Equal(100, (double)p[0]!["relative_intensity"]!, 9);
        Assert.Equal(2 * Math.Asin((double)r["wavelength_angstrom"]! / 2 / (double)p[0]!["d_angstrom"]!) * 180 / Math.PI, (double)p[0]!["two_theta_deg"]!, 9);
        Assert.Equal(28.44, (double)p[0]!["two_theta_deg"]!, 2);
        Assert.DoesNotContain(p, x => x!["reflections"]!.AsArray().Any(q => Hkl(q!).SequenceEqual([2, 0, 0]) || Hkl(q!).SequenceEqual([2, 2, 2])));
        var p6 = p[6]!["reflections"]!.AsArray();
        Assert.Equal(2, p6.Count);
        Assert.Equal(32, (int)p[6]!["multiplicity"]!);
        Assert.Equal((double)p[6]!["relative_intensity"]!, p6.Sum(x => (double)x!["relative_intensity"]!), 9);
        // 強度の比 (220)/(111) = |F|² × 多重度 × (1 + cos²2θ)/(sin2θ sinθ) の比 (|F| は crystal_geometry の X 線、異常分散なし)
        var g = s.CallOk("crystal_geometry", new JsonObject { ["crystal_id"] = si, ["planes"] = new JsonArray(A(1, 1, 1), A(2, 2, 0)) })["planes"]!.AsArray();
        double Lp(double tt) { var t = tt * Math.PI / 180; return (1 + Math.Cos(t) * Math.Cos(t)) / Math.Sin(t) / Math.Sin(t / 2); }
        double I(int i, int m) => Math.Pow((double)g[i]!["f_xray"]!["amplitude_electrons"]!, 2) * m * Lp((double)p[i]!["two_theta_deg"]!);
        Assert.Equal(I(1, 12) / I(0, 8) * 100, (double)p[1]!["relative_intensity"]!, 6);
        Assert.False((bool)r["anomalous_dispersion_applied"]!);

        // 電子 (既定の 200 kV・d ≥ 0.8 Å): 2θ は mrad でも、強度は 1/(sin2θ sinθ) で (220) が X 線より弱い
        var e = s.CallOk("powder_pattern", new JsonObject { ["crystal_id"] = si, ["radiation"] = "electron" });
        var ep = e["peaks"]!.AsArray();
        Assert.Equal(11, ep.Count);
        Assert.Equal(1000 * 2 * Math.Asin((double)e["wavelength_angstrom"]! / 2 / 3.1356), (double)ep[0]!["two_theta_mrad"]!, 2);
        Assert.InRange((double)ep[1]!["relative_intensity"]!, 20, 50);
        Assert.Contains(e["notes"]!.AsArray(), n => (string)n!["code"] == "DEFAULT_APPLIED");

        // 並べ方と絞り込み
        var si2 = s.CallOk("powder_pattern", new JsonObject { ["crystal_id"] = si, ["sort_by"] = "intensity", ["min_relative_intensity"] = 15, ["max_peaks"] = 3 });
        Assert.Equal(3, (int)si2["returned_peaks"]!);
        // Assert.True(si2["peaks"]!.AsArray().Select(x => (double)x!["relative_intensity"]!).Zip(si2["peaks"]!.AsArray().Skip(1).Select(x => (double)x!["relative_intensity"]!)).All(t => t.First >= t.Second)); // 261230Cl 変更前
        double[] sorted = [.. si2["peaks"]!.AsArray().Select(x => (double)x!["relative_intensity"]!)]; // 261230Cl 変更
        Assert.True(sorted.Zip(sorted.Skip(1)).All(t => t.First >= t.Second));

        // 石英: 4 指数で、d の等しい (1 0 -1 1) と (0 1 -1 1) (Laue 群 -3m1 で非等価) を 1 本に、最強
        var q = s.CallOk("powder_pattern", new JsonObject { ["crystal_id"] = s.ResolveId("石英"), ["two_theta_max_deg"] = 30 })["peaks"]!.AsArray();
        Assert.Equal(2, q.Count);
        Assert.Equal(4, q[0]!["reflections"]![0]!["hkl"]!.AsArray().Count);
        Assert.Equal(2, q[1]!["reflections"]!.AsArray().Count);
        Assert.Equal(12, (int)q[1]!["multiplicity"]!);
        Assert.Equal(100, (double)q[1]!["relative_intensity"]!, 9);
        // 極性の GaAs (-43m): (111) と (-1-1-1) は 1 つの反射 (多重度 8)。異常分散は入る
        var ga = s.CallOk("powder_pattern", new JsonObject { ["crystal_id"] = s.ResolveId("GaAs"), ["two_theta_max_deg"] = 30 });
        Assert.Equal(8, (int)ga["peaks"]![0]!["reflections"]![0]!["multiplicity"]!);
        Assert.Single(ga["peaks"]![0]!["reflections"]!.AsArray());
        // 極性の ZnO (6mm): (1 0 -1 1) と (-1 0 1 -1) は別の点群の軌道だが 1 つの反射 (多重度 12)
        var zn = s.CallOk("powder_pattern", new JsonObject { ["crystal_id"] = s.ResolveId("zincite"), ["two_theta_max_deg"] = 37 })["peaks"]!.AsArray();
        Assert.Equal([1, 0, -1, 1], Hkl(zn[^1]!["reflections"]![0]!));
        Assert.Equal(12, (int)zn[^1]!["multiplicity"]!);
        // 範囲は両端を含む ((111) の d ちょうど)、大文字小文字によらない線の名前、高いエネルギーの X 線の既定の範囲は散乱因子の範囲の端で止める
        var d111 = (double)p[0]!["d_angstrom"]!;
        var one = s.CallOk("powder_pattern", new JsonObject { ["crystal_id"] = si, ["xray_line"] = "cu kα1", ["d_min_angstrom"] = d111, ["d_max_angstrom"] = d111 })["peaks"]!.AsArray();
        Assert.Equal([1, 1, 1], Hkl(Assert.Single(one)!["reflections"]![0]!));
        var hard = s.CallOk("powder_pattern", new JsonObject { ["crystal_id"] = si, ["energy_kev"] = 100 });
        Assert.Equal(1 / 12.0, (double)hard["d_min_angstrom"]!, 6);
        Assert.Contains(hard["notes"]!.AsArray(), x => (string)x!["code"] == "DEFAULT_APPLIED" && ((string)x!["message"]!).Contains("scattering-factor"));
        // 中性子の散乱長は s によらないので、1/12 Å より小さい d も
        Assert.Contains(s.CallOk("powder_pattern", new JsonObject { ["crystal_id"] = si, ["radiation"] = "neutron", ["wavelength_angstrom"] = 0.1, ["d_min_angstrom"] = 0.07, ["d_max_angstrom"] = 0.08 })["peaks"]!.AsArray(), x => (double)x!["d_angstrom"]! < 1 / 12.0);
        // 中性子は波長が要る。範囲の打ち切り (ざくろ石の小さい d)
        Assert.Equal("MISSING_ARGUMENT", Code(new JsonObject { ["crystal_id"] = si, ["radiation"] = "neutron" }));
        var n = s.CallOk("powder_pattern", new JsonObject { ["crystal_id"] = si, ["radiation"] = "neutron", ["wavelength_angstrom"] = 1.5 });
        Assert.Equal([1, 1, 1], Hkl(n["peaks"]![0]!["reflections"]![0]!));
        var big = s.CallOk("powder_pattern", new JsonObject { ["crystal_id"] = s.ResolveId("pyrope"), ["radiation"] = "electron", ["d_min_angstrom"] = 0.0834, ["max_peaks"] = 1 });
        Assert.Contains(big["notes"]!.AsArray(), x => (string)x!["code"] == "RANGE_TRUNCATED");

        foreach (var a in new[]
        {
            new JsonObject { ["crystal_id"] = si, ["two_theta_max_deg"] = 60, ["d_min_angstrom"] = 1 }, // 範囲を 2 通りで
            new JsonObject { ["crystal_id"] = si, ["xray_line"] = "CuKa1", ["energy_kev"] = 8 }, // 波長を 2 通りで
            new JsonObject { ["crystal_id"] = si, ["xray_line"] = "XxKa1" },
            new JsonObject { ["crystal_id"] = si, ["radiation"] = "electron", ["energy_kev"] = 10 },
            new JsonObject { ["crystal_id"] = si, ["radiation"] = "neutron", ["wavelength_angstrom"] = 1.5, ["anomalous_dispersion"] = true },
            new JsonObject { ["crystal_id"] = si, ["two_theta_min_deg"] = 50, ["two_theta_max_deg"] = 40 },
            new JsonObject { ["crystal_id"] = si, ["radiation"] = "electron", ["d_min_angstrom"] = 0.05 }, // 散乱因子の範囲の外
            new JsonObject { ["crystal_id"] = si, ["radiation"] = "gamma" },
        })
            Assert.Equal("INVALID_ARGUMENT", Code(a));
        string Field(JsonObject a) => (string)s.Call("powder_pattern", a)["structuredContent"]!["error"]!["field"];
        Assert.Equal("/two_theta_min_deg", Field(new JsonObject { ["crystal_id"] = si, ["radiation"] = "electron", ["two_theta_min_deg"] = 10 })); // 電子の既定 d ≥ 0.8 Å (2θ ≲ 1.8°) より上
        Assert.Equal("/d_max_angstrom", Field(new JsonObject { ["crystal_id"] = s.ResolveId("pyrope"), ["radiation"] = "neutron", ["wavelength_angstrom"] = 0.2, ["d_min_angstrom"] = 0.14, ["d_max_angstrom"] = 0.145 })); // 範囲の内側の格子点が多すぎる

        // 私有の結晶: by_origin は位置・指数・多重度だけ、all は強度も、strict は断る
        var cif = (string)s.CallOk("crystal_structure", new JsonObject { ["crystal_id"] = si })["files"]!["cif"];
        var id = (string)s.CallOk("import_input", new JsonObject { ["file_ref"] = cif })["crystal_id"];
        var u = s.CallOk("powder_pattern", new JsonObject { ["crystal_id"] = id, ["two_theta_max_deg"] = 140 });
        Assert.False((bool)u["intensities_returned"]!);
        Assert.Equal(13, u["peaks"]!.AsArray().Count); // 強度を見ないので、原子の位置で強度 0 の (222)・(442) も並ぶ (空間群では許される)
        Assert.Contains(u["peaks"]!.AsArray(), x => Hkl(x!["reflections"]![0]!).SequenceEqual([2, 2, 2]));
        Assert.Null(u["peaks"]![0]!["relative_intensity"]);
        Assert.Null(u["peaks"]![0]!["reflections"]![0]!["relative_intensity"]);
        File.WriteAllText(Path.Combine(s.Home, "settings.json"), "{\"return_policy\":\"all\"}");
        Assert.Equal(100, (double)s.CallOk("powder_pattern", new JsonObject { ["crystal_id"] = id })["peaks"]![0]!["relative_intensity"]!, 9);
        File.WriteAllText(Path.Combine(s.Home, "settings.json"), "{\"return_policy\":\"strict\"}");
        Assert.Equal("WITHHELD_BY_SETTING", Code(new JsonObject { ["crystal_id"] = id }));
    }

    /// <summary>261211Cl 追加: simulate_hrtem (高分解能 TEM 像)。既定 (Scherzer・光学の値)、薄い位相物体 (Cs 0・焦点 0 でほぼ一様、±Δf で明暗が反転)、
    /// 厚さ × デフォーカスの系列が単発と一致、入力の誤り</summary>
    [Fact]
    public void HrtemImage()
    {
        using var s = new McpServerProcess();
        s.Initialize();
        var si = s.ResolveId("Si");
        JsonNode Run(JsonObject args)
        {
            var job = (string)s.CallOk("simulate_hrtem", args)["job_id"];
            Assert.Equal("succeeded", (string)s.Wait(job, 600)["state"]);
            return s.CallOk("job_result", new JsonObject { ["job_id"] = job, ["limit"] = 1000 });
        }
        double[] Npy(JsonNode r)
        {
            var b = File.ReadAllBytes(Path.Combine((string)r["result_directory"]!, "hrtem.npy"));
            var off = 10 + BitConverter.ToUInt16(b, 8);
            return [.. Enumerable.Range(0, (b.Length - off) / 8).Select(i => BitConverter.ToDouble(b, off + 8 * i))];
        }

        // 既定: 200 kV・Cs 1 mm の Scherzer = −√(4/3 Cs λ) ≈ −57.83 nm、点分解能 0.66 Cs^¼ λ^¾ ≈ 0.234 nm、12 mrad の絞りで Si [110] は 000・111×4・002×2 の 7 本
        var r = Run(new JsonObject { ["crystal_id"] = si, ["zone"] = A(1, 1, 0), ["field_nm"] = 0.8, ["pixel_nm"] = 0.02 });
        var sum = r["summary"]!;
        Assert.Equal("hrtem-261211", (string)sum["preset"]);
        Assert.Equal(-57.83, (double)sum["optics"]!["scherzer_defocus_nm"]!, 2);
        Assert.Equal(-57.83, (double)sum["defocus_nm"]![0]!, 2);
        Assert.Equal(0.234, (double)sum["optics"]!["point_resolution_nm"]!, 3);
        Assert.Equal(7, (int)sum["beams_in_aperture"]!);
        Assert.Contains(r["notes"]!.AsArray(), n => (string)n!["code"] == "DEFAULT_APPLIED" && ((string)n["message"]).Contains("Scherzer defocus -57.83 nm"));

        // 261212Ch 追加。負のデフォーカスの小数刻みも終点を含む。
        var fractional = Run(new JsonObject { ["crystal_id"] = si, ["zone"] = A(1, 1, 0), ["defocus_nm"] = Range(-4.3, -1, 1.1), ["field_nm"] = 0.8, ["pixel_nm"] = 0.02 });
        Assert.Equal(new[] { -4.3, -3.2, -2.1, -1.0 }, fractional["summary"]["defocus_nm"].AsArray().Select(v => (double)v).ToArray());

        // 薄い位相物体 (0.5 nm・Cs 0・広がり 0・絞り開放): 焦点 0 ではほぼ一様 (平均 ≈ 1)、±10 nm では縞が出て、明暗が反転する (I(+Δf) − 1 ≈ −(I(−Δf) − 1))
        r = Run(new JsonObject
        {
            ["crystal_id"] = si, ["zone"] = A(1, 1, 0), ["aperture_mrad"] = "open", ["cs_mm"] = 0, ["energy_spread_ev"] = 0, ["thickness_nm"] = 0.5,
            ["defocus_nm"] = Range(-10, 10, 10), ["field_nm"] = 0.8, ["pixel_nm"] = 0.02,
        });
        var rows = r["table"]!["rows"]!.AsArray().Select(x => x!.AsArray().Select(v => (double)v!).ToArray()).ToArray(); // thickness, defocus, mean, min, max, contrast
        Assert.Equal(new double[] { -10, 0, 10 }, rows.Select(x => x[1]).ToArray());
        Assert.Equal(1, rows[1][2], 0.01);
        Assert.True(rows[1][5] < 0.06, $"in-focus contrast {rows[1][5]}");
        Assert.True(rows[0][5] > 2 * rows[1][5] && rows[2][5] > 2 * rows[1][5], $"contrast {rows[0][5]} {rows[1][5]} {rows[2][5]}");
        var img = Npy(r);
        int px = 40 * 40;
        Assert.Equal(3 * px, img.Length);
        double dot = 0, norm = 0;
        for (int i = 0; i < px; i++) { dot += (img[i] - 1) * (img[2 * px + i] - 1); norm += (img[i] - 1) * (img[i] - 1); }
        Assert.True(dot < -0.5 * norm, $"over/under-focus correlation {dot / norm}");

        // 厚さ × デフォーカスの系列は単発と同じ像
        var grid = Run(new JsonObject { ["crystal_id"] = si, ["zone"] = A(1, 1, 0), ["thickness_nm"] = Range(5, 10, 5), ["defocus_nm"] = Range(-60, -40, 20), ["field_nm"] = 0.8, ["pixel_nm"] = 0.02, ["coherence_model"] = "tcc" });
        var one = Run(new JsonObject { ["crystal_id"] = si, ["zone"] = A(1, 1, 0), ["thickness_nm"] = 10, ["defocus_nm"] = -40, ["field_nm"] = 0.8, ["pixel_nm"] = 0.02, ["coherence_model"] = "tcc" });
        var g = Npy(grid); var o = Npy(one);
        Assert.Equal(4 * px, g.Length);
        Assert.Equal(o, g[(3 * px)..], new Tol(1e-9));
        // 261211Cl 追加 (codex 査読): npy の形 [厚さ, デフォーカス, 行, 列] と、4 面とも単発と同じ (面の順の取り違えを見る)
        var header = System.Text.Encoding.ASCII.GetString(File.ReadAllBytes(Path.Combine((string)grid["result_directory"]!, "hrtem.npy")), 10, 100);
        Assert.Contains("'shape': (2, 2, 40, 40)", header);
        // 261220Ch: 大きな配列を別の場所に移しても、明示した画像・表は読める。欠けた配列自体、壊れた画像は返さない。
        var npyPath = Path.Combine((string)grid["result_directory"], "hrtem.npy");
        var pngPath = Path.Combine((string)grid["result_directory"], "hrtem.png");
        var pngBytes = File.ReadAllBytes(pngPath);
        var gridId = (string)grid["job_id"]; // 261220Ch
        var imagePage = s.CallOk("job_result", new() { ["job_id"] = gridId, ["artifact_id"] = "image" });
        var ids = imagePage["artifacts"].AsArray().Select(a => (string)a["id"]).ToArray();
        Assert.Equal(new[] { "image", "images", "manifest", "table" }, ids.Order().ToArray());
        var unknown = s.Call("job_result", new() { ["job_id"] = gridId, ["artifact_id"] = "imagee" })["structuredContent"]["error"];
        Assert.Equal("UNKNOWN_ARTIFACT_ID", (string)unknown["code"]);
        Assert.Equal(string.Join(", ", ids), (string)unknown["expected"]);
        File.Move(npyPath, npyPath + ".moved");
        try
        {
            Assert.Contains(s.Call("job_result", new() { ["job_id"] = gridId, ["artifact_id"] = "image" })["content"].AsArray(), x => (string)x["type"] == "image");
            Assert.NotNull(s.CallOk("job_result", new() { ["job_id"] = gridId, ["artifact_id"] = "table" })["table"]);
            Assert.Equal("RESULT_INVALID", (string)s.Call("job_result", new() { ["job_id"] = gridId, ["artifact_id"] = "images" })["structuredContent"]["error"]["code"]);
            File.Move(npyPath + ".moved", npyPath); // 261220Ch: 壊れた画像だけで失敗すること
            File.WriteAllBytes(pngPath, [1, 2]);
            Assert.Equal("RESULT_INVALID", (string)s.Call("job_result", new() { ["job_id"] = gridId, ["artifact_id"] = "image" })["structuredContent"]["error"]["code"]);
        }
        finally
        {
            File.WriteAllBytes(pngPath, pngBytes);
            if (File.Exists(npyPath + ".moved")) File.Move(npyPath + ".moved", npyPath); // 261220Ch
        }
        foreach (var (t, d, k) in new[] { (5.0, -60.0, 0), (5.0, -40.0, 1), (10.0, -60.0, 2) })
            Assert.Equal(Npy(Run(new JsonObject { ["crystal_id"] = si, ["zone"] = A(1, 1, 0), ["thickness_nm"] = t, ["defocus_nm"] = d, ["field_nm"] = 0.8, ["pixel_nm"] = 0.02, ["coherence_model"] = "tcc" })),
                g[(k * px)..((k + 1) * px)], new Tol(1e-9));

        // 261211Cl 追加 (codex 査読): 光学の量 (既定の Δ = Cc σ/V ≈ 2.3781 nm、情報限界 √(πλΔ/2) ≈ 0.09679 nm)、Cs 0・ΔE 0 で null と注記、粗い画素で折り返しの注記
        Assert.Equal(2.3781, (double)sum["optics"]!["focus_spread_nm"]!, 4);
        Assert.Equal(0.09679, (double)sum["optics"]!["information_limit_nm"]!, 5);
        r = Run(new JsonObject { ["crystal_id"] = si, ["zone"] = A(1, 1, 0), ["cs_mm"] = 0, ["energy_spread_ev"] = 0, ["defocus_nm"] = "scherzer", ["field_nm"] = 0.8, ["pixel_nm"] = 0.02 });
        Assert.Null(r["summary"]!["optics"]!["scherzer_defocus_nm"]);
        Assert.Null(r["summary"]!["optics"]!["point_resolution_nm"]);
        Assert.Null(r["summary"]!["optics"]!["information_limit_nm"]);
        Assert.Equal(0, (double)r["summary"]!["defocus_nm"]![0]!);
        Assert.Contains(r["notes"]!.AsArray(), n => (string)n!["code"] == "NO_SCHERZER_DEFOCUS");
        Assert.DoesNotContain(r["notes"]!.AsArray(), n => (string)n!["code"] == "IMAGE_UNDERSAMPLED");
        r = Run(new JsonObject { ["crystal_id"] = si, ["zone"] = A(1, 1, 0), ["aperture_mrad"] = "open", ["field_nm"] = 0.8, ["pixel_nm"] = 0.05 });
        Assert.Contains(r["notes"]!.AsArray(), n => (string)n!["code"] == "IMAGE_UNDERSAMPLED");

        // 261211Cl 追加 (codex 査読): デフォーカスの符号と像の中心。単位胞 (0.4 nm) の中心に Au を 1 つ置いた結晶の [001] (薄い・Cs 0・開放) では、
        // 像の中心 (行 20・列 20) が原子の柱。不足焦点 (−10 nm) で暗く、過焦点 (+10 nm) で明るい (弱位相物体の像 1 + 2σV sin χ、χ = πλΔf q²)
        File.WriteAllText(Path.Combine(s.Home, "settings.json"), "{\"return_policy\":\"all\"}");
        var cif = Path.Combine(s.Home, "au_center.cif");
        File.WriteAllText(cif, "data_center\n_cell_length_a 4.0\n_cell_length_b 4.0\n_cell_length_c 4.0\n_cell_angle_alpha 90\n_cell_angle_beta 90\n_cell_angle_gamma 90\n" +
            "_symmetry_space_group_name_H-M 'P 1'\nloop_\n_atom_site_label\n_atom_site_type_symbol\n_atom_site_fract_x\n_atom_site_fract_y\n_atom_site_fract_z\n_atom_site_U_iso_or_equiv\nAu1 Au 0.5 0.5 0.5 0.005\n");
        var au = (string)s.CallOk("import_input", new JsonObject { ["file_ref"] = cif })["crystal_id"];
        img = Npy(Run(new JsonObject
        {
            ["crystal_id"] = au, ["zone"] = A(0, 0, 1), ["aperture_mrad"] = "open", ["cs_mm"] = 0, ["energy_spread_ev"] = 0, ["thickness_nm"] = 0.5,
            ["defocus_nm"] = Range(-10, 10, 20), ["field_nm"] = 0.8, ["pixel_nm"] = 0.02,
        }));
        double centre(int k) => img[k * px + 20 * 40 + 20];
        double mean(int k) => img[(k * px)..((k + 1) * px)].Average();
        Assert.True(centre(0) < mean(0) - 0.1, $"underfocus: column {centre(0)}, mean {mean(0)}");
        Assert.True(centre(1) > mean(1) + 0.1, $"overfocus: column {centre(1)}, mean {mean(1)}");
        // 261211Cl 追加 (codex 査読): 4 指数の可否は計算に使う格子 (補正後) で判定する。b がわずかに違う六方の CIF でも [1 0 -1 0] を受ける
        var hexCif = Path.Combine(s.Home, "hex.cif");
        File.WriteAllText(hexCif, "data_hex\n_cell_length_a 2.46\n_cell_length_b 2.47\n_cell_length_c 6.7\n_cell_angle_alpha 90\n_cell_angle_beta 90\n_cell_angle_gamma 120\n" +
            "_symmetry_space_group_name_H-M 'P 6/m m m'\nloop_\n_atom_site_label\n_atom_site_type_symbol\n_atom_site_fract_x\n_atom_site_fract_y\n_atom_site_fract_z\n_atom_site_U_iso_or_equiv\nC1 C 0 0 0 0.005\n");
        var hex = s.CallOk("import_input", new JsonObject { ["file_ref"] = hexCif });
        Assert.Contains(hex["notes"]!.AsArray(), n => (string)n!["code"] == "CELL_ADJUSTED");
        r = Run(new JsonObject { ["crystal_id"] = (string)hex["crystal_id"], ["zone"] = new JsonArray(1, 0, -1, 0), ["field_nm"] = 0.5, ["pixel_nm"] = 0.02 });
        Assert.Equal(new[] { 2, 1, 0 }, r["summary"]!["zone_used"]!.AsArray().Select(x => (int)x!).ToArray());
        File.WriteAllText(Path.Combine(s.Home, "settings.json"), "{}");

        // 入力の誤り
        string Code(JsonObject a) { var e = s.Call("simulate_hrtem", a); Assert.True(e["isError"]!.GetValue<bool>()); return (string)e["structuredContent"]!["error"]!["code"]; }
        Assert.Equal("TOO_MANY_POINTS", Code(new JsonObject { ["crystal_id"] = si, ["thickness_nm"] = Range(1, 21, 1), ["defocus_nm"] = Range(-100, 0, 10) }));
        Assert.Equal("TOO_MANY_POINTS", Code(new JsonObject { ["crystal_id"] = si, ["defocus_nm"] = Range(-1000, 1000, 10) }));
        Assert.Equal("INVALID_ARGUMENT", Code(new JsonObject { ["crystal_id"] = si, ["defocus_nm"] = "gaussian" }));
        Assert.Equal("INVALID_ARGUMENT", Code(new JsonObject { ["crystal_id"] = si, ["field_nm"] = 10, ["pixel_nm"] = 0.01 }));
        Assert.Equal("INVALID_ARGUMENT", Code(new JsonObject { ["crystal_id"] = si, ["coherence_model"] = "full" }));
        // 261211Cl 追加 (codex 査読): 画素が少なすぎるときの案内、0 に丸まる厚さ、画素 × 像の上限
        var few = s.Call("simulate_hrtem", new JsonObject { ["crystal_id"] = si, ["field_nm"] = 0.07, ["pixel_nm"] = 0.01 });
        Assert.Contains("at most", (string)few["structuredContent"]!["error"]!["suggestion"]);
        Assert.Equal("INVALID_ARGUMENT", Code(new JsonObject { ["crystal_id"] = si, ["thickness_nm"] = Range(1e-30, 1e-30, 1) }));
        Assert.Equal("TOO_MANY_POINTS", Code(new JsonObject { ["crystal_id"] = si, ["field_nm"] = 5.12, ["thickness_nm"] = Range(10, 50, 10), ["defocus_nm"] = Range(-60, 0, 20) }));
        // 261211Cl 追加 (codex 再査読): 仕事量 (画素 × 像 × 項) の上限 5e10。512² × 16 枚 (画素 × 像の上限ちょうど) × TCC の 1 万 6 千項 → 仕事が TOO_MANY_POINTS で失敗
        var heavy = (string)s.CallOk("simulate_hrtem", new JsonObject
        {
            ["crystal_id"] = si, ["zone"] = A(1, 1, 0), ["beams"] = 400, ["aperture_mrad"] = "open", ["coherence_model"] = "tcc", ["field_nm"] = 5.12,
            ["thickness_nm"] = Range(10, 40, 10), ["defocus_nm"] = Range(-60, 0, 20),
        })["job_id"];
        var hs = s.Wait(heavy, 600);
        Assert.Equal("failed", (string)hs["state"]);
        Assert.Equal("TOO_MANY_POINTS", (string)hs["error"]!["code"]);
        // 絞りを通るのが 000 だけ → 仕事が INVALID_ARGUMENT で失敗
        var failed = (string)s.CallOk("simulate_hrtem", new JsonObject { ["crystal_id"] = si, ["zone"] = A(1, 1, 0), ["aperture_mrad"] = 2 })["job_id"];
        var st = s.Wait(failed);
        Assert.Equal("failed", (string)st["state"]);
        Assert.Equal("INVALID_ARGUMENT", (string)st["error"]!["code"]);
    }

    /// <summary>261211Cl 追加 (機能 6 使い勝手): 読み込んだ結晶を接続をまたいで覚える (写しから読み直す・一覧・忘れる)、show_result のマクロ (ReciPro は起こさない)</summary>
    [Fact]
    public void KeepCrystalsAndShowResult()
    {
        var noLaunch = new Dictionary<string, string> { ["RECIPRO_MCP_NO_LAUNCH"] = "1" };
        using var s = new McpServerProcess(noLaunch);
        s.Initialize();
        string Code(JsonNode r) => (string)r["structuredContent"]!["error"]!["code"];
        void Policy(string v) => File.WriteAllText(Path.Combine(s.Home, "settings.json"), v == null ? "{}" : $"{{\"return_policy\":\"{v}\"}}");
        var work = Path.Combine(s.Home, "work");
        Directory.CreateDirectory(work);
        var mine = Path.Combine(work, "mine.cif");
        File.Copy((string)s.CallOk("crystal_structure", new JsonObject { ["crystal_id"] = s.ResolveId("Si") })["files"]!["cif"]!, mine);
        Assert.Equal(0, (int)s.CallOk("list_imported_crystals", new JsonObject())["total"]!);
        var id = (string)s.CallOk("import_input", new JsonObject { ["file_ref"] = mine })["crystal_id"];
        s.CallOk("import_input", new JsonObject { ["file_ref"] = mine }); // 2 回目は同じ ID・1 件のまま

        // 一覧: 既定 (by_origin) は化学式・空間群まで、strict は ID と数だけ、all は名前とパスも
        var l = s.CallOk("list_imported_crystals", new JsonObject());
        Assert.Equal(1, (int)l["total"]!);
        var e0 = l["crystals"]![0]!;
        Assert.Equal(id, (string)e0["crystal_id"]);
        Assert.Equal(227, (int)e0["space_group_number"]!);
        Assert.Null(e0["source"]); Assert.Null(e0["name"]);
        Policy("strict");
        e0 = s.CallOk("list_imported_crystals", new JsonObject())["crystals"]![0]!;
        Assert.Null(e0["formula"]); Assert.Null(e0["space_group"]);
        Assert.Equal("present", (string)e0["adp"]);
        Policy("all");
        Assert.Contains("mine.cif", (string)s.CallOk("list_imported_crystals", new JsonObject())["crystals"]![0]!["source"]!);
        Policy(null);

        // HRTEM の仕事 → show_result のマクロ (結晶の CIF・向き・条件・計算)
        var job = (string)s.CallOk("simulate_hrtem", new JsonObject
        {
            ["crystal_id"] = id, ["zone"] = A(1, 1, 0), ["field_nm"] = 0.4, ["pixel_nm"] = 0.02, ["beams"] = 30, ["thickness_nm"] = Range(5, 10, 5), ["defocus_nm"] = -40,
        })["job_id"];
        Assert.Equal("succeeded", (string)s.Wait(job, 600)["state"]);
        // 261212Ch 追加。計算した接続と違う設定で、同じ結果を開く。
        using (var reader = new McpServerProcess(new Dictionary<string, string> { ["RECIPRO_MCP_HOME"] = s.Home }))
        {
            reader.Initialize();
            Policy("strict");
            var request = new JsonObject { ["job_id"] = job };
            var limited = reader.Call("job_result", request);
            Assert.DoesNotContain("mine.cif", limited.ToJsonString());
            Assert.Null(limited["structuredContent"]["artifacts"]);
            Assert.Null(limited["structuredContent"]["summary"]["image_pixels"]);
            Assert.Null(reader.CallOk("job_status", request.DeepClone().AsObject())["completed"]);
            Policy("all");
            Assert.NotNull(reader.CallOk("job_result", request.DeepClone().AsObject())["table"]);
            Policy(null);
            Assert.Null(reader.CallOk("job_result", request.DeepClone().AsObject())["table"]);
        }
        var shown = s.CallOk("show_result", new JsonObject { ["job_id"] = job });
        Assert.False((bool)shown["launched"]!);
        Assert.DoesNotContain(".mcr", shown.ToJsonString()); // 応答にパスを出さない
        Assert.DoesNotContain(".cif", shown.ToJsonString());
        Assert.DoesNotContain(Path.GetFileName(s.Home), shown.ToJsonString());
        string Macro(string j) => File.ReadAllText(Directory.GetFiles(Path.Combine(s.Home, "jobs", j), "show_*.mcr").OrderBy(x => File.GetLastWriteTimeUtc(x)).Last());
        var macro = Macro(job);
        Assert.Contains("ReciPro.File.ReadCrystal(", macro);
        Assert.Contains("ReciPro.Dir.SetRotationMatrix(", macro);
        Assert.Contains("h.SerialImageMode(True, False)", macro);
        Assert.Contains("_set(h, 'SerialImageThicknessStep', 5)", macro);
        Assert.Contains("_set(h, 'Defocus', -40)", macro);
        Assert.Contains("h.ImageSize(20, 20)", macro);
        Assert.Contains("MessageBox.Show(", macro); // 窓が値を受け付けなかったら知らせる
        Assert.EndsWith("h.Open()\nif _bad:", macro[..(macro.IndexOf("if _bad:") + 8)]);
        Assert.EndsWith("h.Simulate()\n", macro);
        Assert.Single(Directory.GetFiles(Path.Combine(s.Home, "jobs", job), "show_*.cif"));
        s.CallOk("show_result", new JsonObject { ["job_id"] = job }); // 2 回目は別の名 (上書きしない)
        Assert.Equal(2, Directory.GetFiles(Path.Combine(s.Home, "jobs", job), "show_*.mcr").Length);

        // 次の接続 (同じ保存先): 元のファイルを消しても、写しから同じ ID で計算でき、前の仕事も開ける
        File.Delete(mine);
        using var s2 = new McpServerProcess(new Dictionary<string, string>(noLaunch) { ["RECIPRO_MCP_HOME"] = s.Home });
        s2.Initialize();
        var j2 = (string)s2.CallOk("simulate_saed", new JsonObject { ["crystal_id"] = id, ["beams"] = 30, ["thickness_nm"] = Range(10, 20, 10) })["job_id"];
        Assert.Equal("succeeded", (string)s2.Wait(j2)["state"]);
        Assert.Equal(id, (string)s2.CallOk("list_imported_crystals", new JsonObject())["crystals"]![0]!["crystal_id"]);
        s2.CallOk("show_result", new JsonObject { ["job_id"] = job });
        s2.CallOk("show_result", new JsonObject { ["job_id"] = j2 });
        Assert.Contains("d.Calc_Dynamical()", Macro(j2));
        Assert.Contains("_set(d, 'Thickness', 20)", Macro(j2)); // 図 (pattern.png) と同じ最後の厚さ

        // 写しが書き換えられていたら受けない
        var kept = Path.Combine(s.Home, "crystals", id[5..] + ".cif");
        var original = File.ReadAllBytes(kept);
        File.AppendAllText(kept, "\n# edited\n");
        using (var s3 = new McpServerProcess(new Dictionary<string, string>(noLaunch) { ["RECIPRO_MCP_HOME"] = s.Home }))
        {
            s3.Initialize();
            Assert.Equal("UNKNOWN_CRYSTAL_ID", Code(s3.Call("simulate_saed", new JsonObject { ["crystal_id"] = id })));
        }
        File.WriteAllBytes(kept, original);
        var summary = Path.ChangeExtension(kept, ".json"); // 要約が壊れていても (配列) 内部の誤りにしない
        var summaryText = File.ReadAllText(summary);
        File.WriteAllText(summary, "[]");
        using (var s3 = new McpServerProcess(new Dictionary<string, string>(noLaunch) { ["RECIPRO_MCP_HOME"] = s.Home }))
        {
            s3.Initialize();
            Assert.Equal("UNKNOWN_CRYSTAL_ID", Code(s3.Call("simulate_saed", new JsonObject { ["crystal_id"] = id })));
            Assert.Equal(0, (int)s3.CallOk("list_imported_crystals", new JsonObject())["total"]!);
        }
        File.WriteAllText(summary, summaryText);

        // 型の壊れた要約は一覧を壊さない
        File.WriteAllText(Path.Combine(s.Home, "crystals", "0123456789abcdef.json"), "{\"crystal_id\": 5, \"last_imported_utc\": []}");
        Assert.Equal(1, (int)s2.CallOk("list_imported_crystals", new JsonObject())["total"]!);

        // 忘れる: 写しが消え、ID は受けない (すでに使っている別の接続でも)。前の仕事は開けない。2 回目は何もしない
        Assert.Equal(227, (int)s.CallOk("crystal_structure", new JsonObject { ["crystal_id"] = id })["space_group_number"]!);
        Assert.True((bool)s2.CallOk("forget_imported_crystal", new JsonObject { ["crystal_id"] = id })["forgotten"]!);
        Assert.Equal("UNKNOWN_CRYSTAL_ID", Code(s.Call("crystal_structure", new JsonObject { ["crystal_id"] = id })));
        Assert.False(File.Exists(kept));
        Assert.Equal(0, (int)s2.CallOk("list_imported_crystals", new JsonObject())["total"]!);
        Assert.Equal("UNKNOWN_CRYSTAL_ID", Code(s2.Call("simulate_saed", new JsonObject { ["crystal_id"] = id })));
        Assert.Equal("UNKNOWN_CRYSTAL_ID", Code(s2.Call("show_result", new JsonObject { ["job_id"] = job })));
        Assert.False((bool)s2.CallOk("forget_imported_crystal", new JsonObject { ["crystal_id"] = id })["forgotten"]!);
        Assert.Equal("INVALID_ARGUMENT", Code(s2.Call("forget_imported_crystal", new JsonObject { ["crystal_id"] = "pub:0123456789abcdef" })));

        // show_result の誤り
        Assert.Equal("INVALID_ARGUMENT", Code(s2.Call("show_result", new JsonObject { ["job_id"] = "job_../../xxxxx" })));
        Assert.Equal("UNKNOWN_JOB_ID", Code(s2.Call("show_result", new JsonObject { ["job_id"] = "job_0123456789ab" })));

        // 写しを残せないとき (保存先がファイル): 読み込みは成功し、この接続だけで使えると注記する
        using var s4 = new McpServerProcess(noLaunch);
        s4.Initialize();
        File.WriteAllText(Path.Combine(s4.Home, "crystals"), "");
        var copy = Path.Combine(s4.Home, "si.cif");
        File.Copy((string)s4.CallOk("crystal_structure", new JsonObject { ["crystal_id"] = s4.ResolveId("Si") })["files"]!["cif"]!, copy);
        var r4 = s4.CallOk("import_input", new JsonObject { ["file_ref"] = copy });
        Assert.Contains(r4["notes"]!.AsArray(), n => (string)n!["code"] == "CRYSTAL_NOT_KEPT");
        Assert.Equal(227, (int)s4.CallOk("crystal_structure", new JsonObject { ["crystal_id"] = (string)r4["crystal_id"] })["space_group_number"]!);
    }

    /// <summary>261211Cl 追加: 数の配列を許容幅で比べる (261230Cl 訂正)</summary>
    sealed class Tol(double eps) : IEqualityComparer<double>
    {
        public bool Equals(double x, double y) => Math.Abs(x - y) <= eps;
        public int GetHashCode(double x) => 0;
    }

    /// <summary>261220Cl 追加: AI に届く案内。Claude Code は案内文とツールの説明を 2048 字で切り、構造化の応答があると text を AI に渡さない (どちらも試用で分かった)</summary>
    [Fact]
    public void GuidanceReachesTheAssistant()
    {
        using var s = new McpServerProcess();
        var instructions = (string)s.Initialize()["instructions"];
        Assert.InRange(instructions.Length, 500, 2048);
        var tools = s.Request("tools/list")["tools"]!.AsArray();
        Assert.All(tools, t => Assert.InRange(((string)t!["description"]).Length, 50, 2048));
        Assert.All(tools, t => Assert.Contains((string)t!["name"], instructions + " job_cancel")); // どのツールも案内文に名前がある
        // 説明文は構造化の応答の message にも入る。注記は notes にあるので message には書かない
        var r = s.Call("resolve_crystal", new() { ["query"] = "quartz" });
        Assert.StartsWith((string)r["structuredContent"]!["message"], (string)r["content"]![0]!["text"]);
        Assert.Contains("\nNotes for the user:\n", (string)r["content"]![0]!["text"]);
        Assert.DoesNotContain("Notes for the user", (string)r["structuredContent"]!["message"]);
        Assert.Contains("Macros...", (string)s.CallOk("list_saved_macros", [])["message"]); // 許可のしかた
        // 利用者の結晶: 全部を返さないことと、設定を変えられるのは利用者だけであることを伝える
        var cif = (string)s.CallOk("crystal_structure", new() { ["crystal_id"] = (string)r["structuredContent"]!["candidates"]![0]!["crystal_id"] })["files"]!["cif"];
        var copy = Path.Combine(s.Home, "mine.cif");
        File.Copy(cif, copy);
        var mine = s.CallOk("import_input", new() { ["file_ref"] = copy });
        Assert.Contains("only the user can change it", (string)mine["message"]);
        var id = (string)s.CallOk("simulate_saed", new() { ["crystal_id"] = (string)mine["crystal_id"], ["beams"] = 30 })["job_id"];
        Assert.Contains("job_result", (string)s.Wait(id)["message"]);
        var result = s.CallOk("job_result", new() { ["job_id"] = id });
        Assert.Contains("only the user can change it", (string)result["message"]);
        Assert.Contains("show_result", (string)result["message"]);
    }

    /// <summary>261231Cl 追加: 新しい版の有無。GitHub につながらない環境では、つながらないことを答える</summary>
    [Fact]
    public void CheckForUpdatesAnswersOnly()
    {
        using var s = new McpServerProcess();
        s.Initialize();
        var r = s.Call("check_for_updates", [])["structuredContent"]!;
        if (r["error"] is { } error)
            Assert.Equal("UPDATE_CHECK_FAILED", (string)error["code"]);
        else
        {
            Assert.Matches(@"^\d\.\d{3}$", (string)r["current_version"]);
            Assert.Equal((bool)r["update_available"], r["latest_version"] != null && r["release_page"] != null);
        }
    }

    /// <summary>261220Cl 追加: job_status は仕事の終わりを待って答える。待っている間も他の呼び出しは動き、接続が切れれば待つのをやめる</summary>
    [Fact]
    public void JobStatusWaitsForTheEnd()
    {
        using var s = new McpServerProcess();
        s.Initialize();
        const string id = "job_0123456789ab";
        var dir = Directory.CreateDirectory(Path.Combine(s.Home, "jobs", id)).FullName;
        using (var me = System.Diagnostics.Process.GetCurrentProcess()) // 走っている仕事の記録 (この試験のプロセスを計算の担い手に見せる)
            File.WriteAllText(Path.Combine(dir, "job.json"), new JsonObject
            {
                ["Id"] = id, ["Tool"] = "simulate_saed", ["Origin"] = "public", ["State"] = "running", ["Stage"] = "x",
                ["Pid"] = me.Id, ["Start"] = me.StartTime.ToUniversalTime().Ticks, ["Seconds"] = 1,
            }.ToJsonString());
        var clock = System.Diagnostics.Stopwatch.StartNew();
        Assert.Equal("running", (string)s.CallOk("job_status", new() { ["job_id"] = id, ["wait_s"] = 0 })["state"]);
        Assert.InRange(clock.Elapsed.TotalSeconds, 0, 5);
        clock.Restart();
        Assert.Equal("running", (string)s.CallOk("job_status", new() { ["job_id"] = id, ["wait_s"] = 2 })["state"]);
        Assert.InRange(clock.Elapsed.TotalSeconds, 1.9, 8);
        foreach (var bad in new JsonNode[] { -1, 51, "10" })
            Assert.Equal("INVALID_ARGUMENT", (string)s.Call("job_status", new() { ["job_id"] = id, ["wait_s"] = bad })["structuredContent"]!["error"]!["code"]);

        var waiting = System.Threading.Tasks.Task.Run(() => s.CallOk("job_status", new() { ["job_id"] = id, ["wait_s"] = 50 }));
        Thread.Sleep(500);
        clock.Restart();
        Assert.Single(s.CallOk("job_list", [])["jobs"]!.AsArray()); // 待っている間の別の呼び出し
        Assert.InRange(clock.Elapsed.TotalSeconds, 0, 5);
        Assert.False(waiting.IsCompleted);
        File.WriteAllText(Path.Combine(dir, "error.json"), """{ "code": "NUMERIC_FAILURE", "message": "x" }"""); // 仕事が (失敗で) 終わった
        Assert.True(waiting.Wait(5000));
        Assert.Equal("failed", (string)waiting.Result["state"]);

        File.Delete(Path.Combine(dir, "error.json"));
        _ = System.Threading.Tasks.Task.Run(() => { try { s.Call("job_status", new() { ["job_id"] = id, ["wait_s"] = 50 }); } catch (Exception) { } });
        Thread.Sleep(500);
        Assert.Equal(0, s.CloseAndWait(10));
    }

    /// <summary>261220Cl 追加 (codex2 a43 #7・a46 #7): 記録が別のプロセスで使用中のジョブは JOB_BUSY (もう一度呼べる) になり、同時に動かせる数の上限にも数える</summary>
    [Fact]
    public void BusyRecordsAndTheLimitOfJobs()
    {
        using var s = new McpServerProcess();
        s.Initialize();
        var si = s.ResolveId("Si");
        var ids = Enumerable.Range(0, 32).Select(i => $"job_0123456789{i:x2}").ToArray();
        using (var me = System.Diagnostics.Process.GetCurrentProcess()) // 走っている計算の記録 32 件 (この試験のプロセスを計算の担い手に見せる)
            foreach (var id in ids)
                File.WriteAllText(Path.Combine(Directory.CreateDirectory(Path.Combine(s.Home, "jobs", id)).FullName, "job.json"), new JsonObject
                {
                    ["Id"] = id, ["Tool"] = "simulate_saed", ["Origin"] = "public", ["State"] = "running", ["Stage"] = "x",
                    ["Pid"] = me.Id, ["Start"] = me.StartTime.ToUniversalTime().Ticks, ["Seconds"] = 1,
                }.ToJsonString());
        JsonNode start() => s.Call("simulate_saed", new() { ["crystal_id"] = si, ["beams"] = 20 })["structuredContent"]!;
        Assert.Equal("TOO_MANY_JOBS", (string)start()["error"]!["code"]);
        using (var record = new Mutex(false, "ReciPro.Mcp." + ids[0], new NamedWaitHandleOptions { CurrentUserOnly = true, CurrentSessionOnly = false }))
        {
            record.WaitOne();
            try
            {
                var clock = System.Diagnostics.Stopwatch.StartNew();
                var e = s.Call("job_status", new() { ["job_id"] = ids[0], ["wait_s"] = 0 })["structuredContent"]!["error"]!;
                Assert.Equal(("JOB_BUSY", true), ((string)e["code"], (bool)e["retryable"]!));
                Assert.InRange(clock.Elapsed.TotalSeconds, 0, 5);
                Assert.Equal("TOO_MANY_JOBS", (string)start()["error"]!["code"]); // 31 件 + 使用中の 1 件
            }
            finally { record.ReleaseMutex(); }
        }
        using (File.Open(Path.Combine(s.Home, "jobs", ids[1], "job.json"), FileMode.Open, FileAccess.Read, FileShare.None)) // ほかのソフトがファイルだけを開いている (codex2 a48 #7-A)
        {
            Assert.Equal("JOB_BUSY", (string)s.Call("job_status", new() { ["job_id"] = ids[1], ["wait_s"] = 0 })["structuredContent"]!["error"]!["code"]);
            Assert.Equal("TOO_MANY_JOBS", (string)start()["error"]!["code"]);
        }
        Assert.Equal("running", (string)s.CallOk("job_status", new() { ["job_id"] = ids[0], ["wait_s"] = 0 })["state"]);
        Directory.Delete(Path.Combine(s.Home, "jobs", ids[0]), true);
        Assert.Equal("succeeded", (string)s.Wait((string)start()["job_id"]!, 120)["state"]); // 1 件空けば受け付ける
    }

    /// <summary>261220Cl 追加 (codex2 a43 #5): メモリの少ない PC を、.NET のヒープの上限で再現する</summary>
    [Fact]
    public void EbsdRefusesWhenMemoryIsShort()
    {
        using var s = new McpServerProcess(new Dictionary<string, string> { ["DOTNET_GCHeapHardLimit"] = "0x40000000" }); // 1 GiB
        s.Initialize();
        var si = s.ResolveId("silicon");
        JsonNode err(int grid, int electrons) => s.Call("simulate_ebsd", new() { ["crystal_id"] = si, ["beams"] = 16, ["master_grid"] = grid, ["incident_electrons"] = electrons })["structuredContent"]!["error"]!;
        var e = err(512, 100_000);
        Assert.Equal(("TOO_LARGE", "/master_grid"), ((string)e["code"], (string)e["field"]));
        e = err(384, 100_000); // 261223Cl 追加: 画面の既定の 384 も受け付ける (受け付けないと INVALID_ARGUMENT になる)
        Assert.Equal(("TOO_LARGE", "/master_grid"), ((string)e["code"], (string)e["field"]));
        e = err(128, 20_000_000);
        Assert.Equal(("TOO_LARGE", "/incident_electrons"), ((string)e["code"], (string)e["field"]));
        Assert.Empty(s.CallOk("job_list", new())["jobs"]!.AsArray());
        // 261223Cl 追加: 小さな計算は断らず、同じ 1 GiB の上限の中で終わる
        var job = s.CallOk("simulate_ebsd", new() { ["crystal_id"] = si, ["beams"] = 16, ["master_grid"] = 128, ["incident_electrons"] = 100_000 });
        Assert.Equal("succeeded", (string)s.Wait((string)job["job_id"]!, 300)["state"]);
    }

    // 261212Ch 追加。実プロセスは止めず、PID が再利用された記録と壊れた記録を再現する。
    [Fact]
    public void InterruptedJobDoesNotStayRunning()
    {
        using var s = new McpServerProcess();
        s.Initialize();
        const string id = "job_123456abcdef";
        var dir = Directory.CreateDirectory(Path.Combine(s.Home, "jobs", id));
        var path = Path.Combine(dir.FullName, "job.json");
        File.WriteAllText(path, new JsonObject
        {
            ["Id"] = id, ["Tool"] = "simulate_saed", ["Origin"] = "user", ["State"] = "running",
            ["Stage"] = "preparing", ["Pid"] = Environment.ProcessId, ["Start"] = 1,
        }.ToJsonString());
        var status = s.CallOk("job_status", new() { ["job_id"] = id });
        Assert.Equal("failed", (string)status["state"]);
        Assert.Equal("WORKER_EXITED", (string)status["error"]["code"]);
        // 261212Cl 追加: 最後の状態を書けずに終わっても、失敗の理由と取消は残ったファイルから分かる (私有なので文面は返さない)
        File.WriteAllText(Path.Combine(dir.FullName, "error.json"), """{ "code": "NUMERIC_FAILURE", "message": "secret phase" }""");
        status = s.CallOk("job_status", new() { ["job_id"] = id });
        Assert.Equal("NUMERIC_FAILURE", (string)status["error"]["code"]);
        Assert.DoesNotContain("secret", status.ToJsonString());
        File.WriteAllBytes(Path.Combine(dir.FullName, "cancel"), []);
        Assert.Equal("failed", (string)s.CallOk("job_status", new() { ["job_id"] = id })["state"]); // 261212Ch: 確定した失敗を優先
        File.Delete(Path.Combine(dir.FullName, "error.json"));
        Assert.Equal("cancelled", (string)s.CallOk("job_status", new() { ["job_id"] = id })["state"]);
        File.WriteAllText(path, "{");
        Assert.Equal("RESULT_INVALID", (string)s.Call("job_result", new() { ["job_id"] = id })["structuredContent"]["error"]["code"]);
    }

    // 261212Ch 追加。計算枠を取っておき、開始元が終了してから動き出すようにする。
    [Fact]
    public void ReconnectToJobs()
    {
        using var first = new McpServerProcess();
        first.Initialize();
        var cid = first.ResolveId("Si");
        var input = Path.Combine(first.Home, "mine.cif");
        File.Copy((string)first.CallOk("crystal_structure", new() { ["crystal_id"] = cid })["files"]["cif"], input);
        var mine = (string)first.CallOk("import_input", new() { ["file_ref"] = input })["crystal_id"];
        using var second = new McpServerProcess(new Dictionary<string, string> { ["RECIPRO_MCP_HOME"] = first.Home });
        second.Initialize();
        // using var serial = new Mutex(false, @"Local\ReciPro.Mcp.Calculate." + System.Security.Principal.WindowsIdentity.GetCurrent().User.Value); // 261212Cl 変更前
        using var serial = LaneMutex(first.Home, "quick"); // 261212Cl: 列は 2 つ、保存先ごと
        string id, privateId;
        serial.WaitOne();
        try
        {
            id = (string)first.CallOk("simulate_saed", new() { ["crystal_id"] = cid, ["beams"] = 30, ["thickness_nm"] = 0 })["job_id"];
            var cancel = (string)first.CallOk("simulate_saed", new() { ["crystal_id"] = cid })["job_id"];
            privateId = (string)first.CallOk("simulate_saed", new() { ["crystal_id"] = mine, ["beams"] = 30 })["job_id"];
            File.Delete(input);
            first.CallOk("forget_imported_crystal", new() { ["crystal_id"] = mine });
            Assert.Equal(0, first.CloseAndWait(10));
            Assert.Equal("queued", (string)second.CallOk("job_status", new() { ["job_id"] = id, ["wait_s"] = 0 })["state"]); // 261220Cl 変更: wait_s (既定は 10 秒まで待つ)
            second.CallOk("job_cancel", new() { ["job_id"] = cancel });
            Assert.Equal("cancelled", (string)second.Wait(cancel, 15)["state"]);
            Assert.Equal("cancelled", (string)second.CallOk("job_cancel", new() { ["job_id"] = cancel })["state"]);
            Assert.False(File.Exists(Path.Combine(first.Home, "jobs", cancel, "manifest.json")));
        }
        finally { serial.ReleaseMutex(); }
        Assert.Equal("succeeded", (string)second.Wait(privateId)["state"]);
        var restricted = second.CallOk("job_result", new() { ["job_id"] = privateId });
        Assert.Equal("summary", (string)restricted["disclosure"]);
        Assert.Null(restricted["table"]);
        Assert.Equal(mine, (string)restricted["summary"]["crystal_id"]);
        Assert.Equal("succeeded", (string)second.Wait(id)["state"]);
        var page = second.CallOk("job_result", new() { ["job_id"] = id, ["limit"] = 1 });
        Assert.Equal(1, (int)page["next_offset"]);
        Assert.Equal(1, (double)page["table"]["rows"][0][7], 8);
        Assert.Null(page["table"]["rows"][0][3]);
        Assert.Equal("succeeded", (string)second.CallOk("job_cancel", new() { ["job_id"] = id })["state"]);
        using var third = new McpServerProcess(new Dictionary<string, string> { ["RECIPRO_MCP_HOME"] = first.Home });
        third.Initialize();
        var args = new JsonObject { ["job_id"] = id, ["artifact_id"] = "table", ["offset"] = 1, ["limit"] = 1 };
        var shown = third.Call("job_result", args.DeepClone().AsObject()); // 261220Ch
        Assert.Contains(shown["structuredContent"]["table"]["rows"].ToJsonString(), (string)shown["content"][0]["text"]);
        Assert.Equal(2, (int)shown["structuredContent"]["next_offset"]); // 261220Ch
        Assert.Contains("next_offset: 2", (string)shown["content"][0]["text"]);
        Assert.Equal(0, (double)third.CallOk("job_result", args)["table"]["rows"][0][7], 8);
        var dir = Path.Combine(first.Home, "jobs", id);
        // job.json や新しい要約が無い既存の manifest からもページを復元する。
        var manifestPath = Path.Combine(dir, "manifest.json");
        var manifest = JsonNode.Parse(File.ReadAllText(manifestPath)).AsObject();
        manifest.Remove("summary");
        File.Delete(Path.Combine(dir, "job.json"));
        File.WriteAllText(manifestPath, manifest.ToJsonString());
        Assert.Equal(1, (int)third.CallOk("job_result", args.DeepClone().AsObject())["table"]["offset"]);
        File.AppendAllText(Path.Combine(dir, "reflections.csv"), "bad");
        Assert.Equal("RESULT_INVALID", (string)third.Call("job_result", args.DeepClone().AsObject())["structuredContent"]["error"]["code"]);
        Assert.Equal("INVALID_ARGUMENT", (string)third.Call("job_status", new() { ["job_id"] = "../other" })["structuredContent"]["error"]["code"]);
    }

    /// <summary>261212Cl 追加: 計算の列の mutex (JobWorker.LaneName と同じ名前)</summary>
    static Mutex LaneMutex(string home, string lane) => new(false, $"ReciPro.Mcp.Calculate.{lane}." + Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData(
        System.Text.Encoding.UTF8.GetBytes(System.Security.Principal.WindowsIdentity.GetCurrent().User.Value + "|" + Path.GetFullPath(home).ToUpperInvariant())))[..16], new NamedWaitHandleOptions { CurrentUserOnly = true, CurrentSessionOnly = false });

    /// <summary>261212Cl 追加: 長い計算の列が塞がっていても SAED は終わる。待つ仕事は先の仕事を示し、job_list は別の接続の仕事も見せる (strict の私有は引数を返さない)</summary>
    [Fact]
    public void JobListAndLanes()
    {
        using var first = new McpServerProcess();
        first.Initialize();
        Assert.Empty(first.CallOk("job_list", new())["jobs"].AsArray());
        var cid = first.ResolveId("Si");
        var input = Path.Combine(first.Home, "mine.cif");
        File.Copy((string)first.CallOk("crystal_structure", new() { ["crystal_id"] = cid })["files"]["cif"], input);
        var mine = (string)first.CallOk("import_input", new() { ["file_ref"] = input })["crystal_id"];
        using var second = new McpServerProcess(new Dictionary<string, string> { ["RECIPRO_MCP_HOME"] = first.Home });
        second.Initialize();
        List<JsonObject> list(JsonObject a) => [.. second.CallOk("job_list", a)["jobs"].AsArray().Select(x => x.AsObject())];
        string cbed, saed;
        using var busy = LaneMutex(first.Home, "long");
        busy.WaitOne();
        try
        {
            // 走っている長い計算の記録 (この試験のプロセスを計算の担い手に見せる)
            const string running = "job_0123456789ab";
            var dir = Directory.CreateDirectory(Path.Combine(first.Home, "jobs", running)).FullName;
            using (var me = System.Diagnostics.Process.GetCurrentProcess())
                File.WriteAllText(Path.Combine(dir, "job.json"), new JsonObject
                {
                    ["Id"] = running, ["Tool"] = "simulate_haadf", ["Origin"] = "public", ["State"] = "running", ["Stage"] = "x",
                    ["Pid"] = me.Id, ["Start"] = me.StartTime.ToUniversalTime().Ticks, ["Seconds"] = 12.5,
                }.ToJsonString());

            cbed = (string)first.CallOk("simulate_cbed", new() { ["crystal_id"] = mine, ["zone"] = A(1, 1, 0), ["beams"] = 10, ["convergence_mrad"] = 2, ["angular_step_mrad"] = 0.5 })["job_id"];
            saed = (string)first.CallOk("simulate_saed", new() { ["crystal_id"] = cid, ["zone"] = A(1, 1, 0), ["beams"] = 30 })["job_id"];
            Assert.Equal("succeeded", (string)second.Wait(saed, 60)["state"]);

            var status = second.CallOk("job_status", new() { ["job_id"] = cbed, ["wait_s"] = 0 }); // 261220Cl 変更: wait_s
            Assert.Equal("queued", (string)status["state"]);
            var before = Assert.Single(status["waiting_for"].AsArray());
            Assert.Equal(running, (string)before["job_id"]);
            Assert.Equal(12.5, (double)before["elapsed_s"]);

            Assert.Equal(new[] { cbed, running }.Order(), list(new() { ["state"] = "active" }).Select(o => (string)o["job_id"]).Order());
            var all = list([]);
            Assert.Equal(3, all.Count);
            var pub = all.Single(o => (string)o["job_id"] == saed);
            Assert.Equal("succeeded", (string)pub["state"]);
            Assert.Equal(cid, (string)pub["crystal_id"]);
            Assert.Equal("Silicon", (string)pub["crystal"], ignoreCase: true);
            Assert.Equal(30, (int)pub["arguments"]["beams"]);
            var priv = all.Single(o => (string)o["job_id"] == cbed);
            Assert.Equal(mine, (string)priv["crystal_id"]);
            Assert.Equal(2, (double)priv["arguments"]["convergence_mrad"]);
            Assert.Null(priv["crystal"]);
            File.WriteAllText(Path.Combine(first.Home, "settings.json"), """{ "return_policy": "strict" }""");
            all = list([]);
            Assert.False(all.Single(o => (string)o["job_id"] == cbed).ContainsKey("arguments"));
            Assert.Equal(30, (int)all.Single(o => (string)o["job_id"] == saed)["arguments"]["beams"]);

            // 新しい順・件数の上限・続きの有無・読めない記録の数
            var one = second.CallOk("job_list", new() { ["limit"] = 1 });
            Assert.Equal(saed, (string)one["jobs"][0]["job_id"]);
            Assert.True((bool)one["more"]);
            // 261212Ch: 絞り込んだ後で offset 件飛ばす。最大値でも件数に加算してあふれない
            Assert.Equal(cbed, (string)Assert.Single(list(new() { ["limit"] = 1, ["offset"] = 1 }))["job_id"]);
            Assert.Equal(running, (string)Assert.Single(list(new() { ["state"] = "active", ["offset"] = 1 }))["job_id"]);
            Assert.Empty(list(new() { ["offset"] = int.MaxValue }));
            Assert.Equal("INVALID_ARGUMENT", (string)second.Call("job_list", new() { ["offset"] = -1 })["structuredContent"]["error"]["code"]);
            // 261212Ch: 待ちのまま取り消された子は実行枠を占めていない
            var record = JsonNode.Parse(File.ReadAllText(Path.Combine(dir, "job.json")));
            record["State"] = "queued";
            record["Stage"] = "queued";
            File.WriteAllText(Path.Combine(dir, "job.json"), record.ToJsonString());
            second.CallOk("job_cancel", new() { ["job_id"] = running });
            Assert.Empty(second.CallOk("job_status", new() { ["job_id"] = cbed, ["wait_s"] = 0 })["waiting_for"].AsArray()); // 261220Cl 変更: wait_s
            File.WriteAllText(Path.Combine(dir, "job.json"), "{");
            Assert.Equal(1, (int)second.CallOk("job_list", [])["unreadable"]);
            Assert.Equal("INVALID_ARGUMENT", (string)second.Call("job_list", new() { ["state"] = "done" })["structuredContent"]["error"]["code"]);
        }
        finally { busy.ReleaseMutex(); }
        Assert.Equal("succeeded", (string)second.Wait(cbed, 120)["state"]);
        Assert.Empty(list(new() { ["state"] = "active" }));

        // 261212Ch: 古い manifest から未検査の引数を拾わず、私有の記録に名前が残っていても表示しない
        var jobDir = Path.Combine(first.Home, "jobs", cbed);
        var path = Path.Combine(jobDir, "job.json");
        var saved = JsonNode.Parse(File.ReadAllText(path)).AsObject();
        saved.Remove("Arguments");
        saved["CrystalName"] = "SecretName";
        File.WriteAllText(path, saved.ToJsonString());
        var manifestPath = Path.Combine(jobDir, "manifest.json");
        var m = JsonNode.Parse(File.ReadAllText(manifestPath));
        m["requested"]["thickness_nm"] = "SecretPath.cif";
        File.WriteAllText(manifestPath, m.ToJsonString());
        File.Delete(Path.Combine(first.Home, "settings.json"));
        var result = second.Call("job_list", new());
        Assert.Contains(cbed, result["content"].ToJsonString());
        Assert.DoesNotContain("Secret", result.ToJsonString());
        Assert.Null(result["structuredContent"]["jobs"].AsArray().Single(o => (string)o["job_id"] == cbed)["arguments"]);
    }

    /// <summary>261212Ch 追加: 最終状態の置換が妨げられたことを確認してから解放する。cancel からの復元だけでは合格しない。</summary>
    [Fact]
    public void QueuedCancellationRetriesStatusWrite()
    {
        using var s = new McpServerProcess();
        s.Initialize();
        var id = s.ResolveId("Si");
        using var serial = LaneMutex(s.Home, "quick");
        serial.WaitOne();
        try
        {
            var job = (string)s.CallOk("simulate_saed", new() { ["crystal_id"] = id, ["beams"] = 30 })["job_id"];
            var dir = Path.Combine(s.Home, "jobs", job);
            var path = Path.Combine(dir, "job.json");
            using (new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            {
                // 261220Ch: 失敗ごとに一時ファイルを消すので、作成通知で別名の再試行まで確認する。
                // Assert.True(SpinWait.SpinUntil(() => File.Exists(path + ".partial"), 15000));
                var attempts = new System.Collections.Concurrent.ConcurrentDictionary<Guid, byte>();
                using var watcher = new FileSystemWatcher(dir, "job.json.*.partial");
                watcher.Created += (_, e) =>
                {
                    if (Guid.TryParseExact(e.Name["job.json.".Length..^".partial".Length], "N", out var id))
                        attempts.TryAdd(id, 0);
                };
                watcher.EnableRaisingEvents = true;
                s.CallOk("job_cancel", new() { ["job_id"] = job });
                Assert.True(SpinWait.SpinUntil(() => attempts.Count >= 2, 15000));
                Thread.Sleep(250); // 最初の置換を確実に妨げる
            }
            Assert.Equal("cancelled", (string)s.Wait(job, 15)["state"]);
            Assert.Equal("cancelled", (string)JsonNode.Parse(File.ReadAllText(path))["State"]);
            Assert.Empty(Directory.EnumerateFiles(dir, "job.json*.partial")); // 261220Ch
            Assert.False(File.Exists(Path.Combine(dir, "error.json")));
        }
        finally { serial.ReleaseMutex(); }

        // 使わない引数も、数でないものは受け取らない (manifest と job_list に残るため)
        var bad = s.Call("simulate_saed", new() { ["crystal_id"] = id, ["model"] = "kinematical", ["thickness_nm"] = "C:\\private\\phase.cif" });
        Assert.Equal("INVALID_ARGUMENT", (string)bad["structuredContent"]["error"]["code"]);
    }

    /// <summary>261212Ch 追加: error.json を確定し job.json の置換に失敗した直後。まだ生きている子を試験プロセスで代用する。</summary>
    [Fact]
    public void CommittedFailureRejectsCancellation()
    {
        using var s = new McpServerProcess();
        s.Initialize();
        const string id = "job_0123456789ab";
        var dir = Directory.CreateDirectory(Path.Combine(s.Home, "jobs", id)).FullName;
        using var me = System.Diagnostics.Process.GetCurrentProcess();
        File.WriteAllText(Path.Combine(dir, "job.json"), new JsonObject
        {
            ["Id"] = id, ["Tool"] = "simulate_saed", ["Origin"] = "user", ["State"] = "running",
            ["Pid"] = me.Id, ["Start"] = me.StartTime.ToUniversalTime().Ticks,
        }.ToJsonString());
        File.WriteAllText(Path.Combine(dir, "error.json"), """{ "code": "NUMERIC_FAILURE", "message": "secret phase" }""");
        Assert.Equal("failed", (string)s.CallOk("job_cancel", new() { ["job_id"] = id })["state"]);
        Assert.False(File.Exists(Path.Combine(dir, "cancel")));
        var status = s.Call("job_status", new() { ["job_id"] = id });
        Assert.Equal("NUMERIC_FAILURE", (string)status["structuredContent"]["error"]["code"]);
        Assert.DoesNotContain("secret", status.ToJsonString());
    }

    /// <summary>261212Ch 追加: 両列の子を起こしてから一緒に解放し、計算時間の重なりと SAED 全反射の強度を確認する。</summary>
    [Fact]
    public void SaedMatchesSoloRunWhileCbedRuns()
    {
        using var s = new McpServerProcess();
        s.Initialize();
        var id = s.ResolveId("Si");
        var args = new JsonObject { ["crystal_id"] = id, ["zone"] = A(1, 1, 0), ["beams"] = 160, ["thickness_nm"] = 80 };
        var (solo, _) = s.Saed(args.DeepClone().AsObject());
        Assert.NotEmpty(solo);
        using var quick = LaneMutex(s.Home, "quick");
        using var slow = LaneMutex(s.Home, "long");
        string saed, cbed;
        bool overlap = false; // 261220Cl 変更: 混んだ PC では片方の子の起動が遅れ、重ならずに終わることがあった → CBED を重く (40 本・0.2 mrad → 100 本・0.1 mrad) し、3 回まで試す
        for (int attempt = 0; ; attempt++)
        {
            quick.WaitOne();
            slow.WaitOne();
            try
            {
                cbed = (string)s.CallOk("simulate_cbed", new() { ["crystal_id"] = id, ["zone"] = A(1, 1, 1), ["beams"] = 100, ["convergence_mrad"] = 4, ["angular_step_mrad"] = 0.1 })["job_id"];
                // saed = (string)s.CallOk("simulate_saed", args)["job_id"];
                // 261220Ch: Call が要求の子にするので、重ならなかった場合の再試行にも独立した引数を渡す。
                saed = (string)s.CallOk("simulate_saed", args.DeepClone().AsObject())["job_id"];
            }
            finally { slow.ReleaseMutex(); quick.ReleaseMutex(); }
            Assert.Equal("succeeded", (string)s.Wait(saed, 240)["state"]);
            Assert.Equal("succeeded", (string)s.Wait(cbed, 240)["state"]);
            var a = JsonNode.Parse(File.ReadAllText(Path.Combine(s.Home, "jobs", saed, "manifest.json")));
            var b = JsonNode.Parse(File.ReadAllText(Path.Combine(s.Home, "jobs", cbed, "manifest.json")));
            overlap = a["started_utc"].GetValue<DateTime>() < b["finished_utc"].GetValue<DateTime>() && b["started_utc"].GetValue<DateTime>() < a["finished_utc"].GetValue<DateTime>();
            if (overlap || attempt == 2) break;
        }
        Assert.True(overlap, "SAED and CBED did not overlap.");
        var rows = s.CallOk("job_result", new() { ["job_id"] = saed, ["limit"] = 1000 })["table"]["rows"].AsArray();
        var tolerance = 1e-9 * solo.Values.Max();
        foreach (var row in rows)
        {
            var key = ((int)row[0], (int)row[1], (int)row[2], (double)row[6]);
            Assert.True(solo.Remove(key, out var value), $"Unexpected reflection {key}");
            Assert.InRange(Math.Abs(value - (double)row[7]), 0, tolerance);
        }
        Assert.Empty(solo);
    }

    /// <summary>取り消した仕事は結果を返さない (前の成功の像も返さない)</summary>
    [Fact]
    public void CancelledJobReturnsNoResults()
    {
        using var s = new McpServerProcess();
        s.Initialize();
        var id = s.ResolveId("石英");
        var jobId = (string)s.CallOk("simulate_saed", new() { ["crystal_id"] = id, ["beams"] = 1000, ["thickness_nm"] = Range(0, 1000, 1) })["job_id"];
        var c = s.CallOk("job_cancel", new JsonObject { ["job_id"] = jobId });
        Assert.Contains((string)c["state"], new[] { "cancelling", "cancelled" });
        var st = s.Wait(jobId);
        Assert.Equal("cancelled", (string)st["state"]);
        var r = s.CallOk("job_result", new JsonObject { ["job_id"] = jobId });
        Assert.Null(r["artifacts"]);
        Assert.Null(r["table"]);
        Assert.False(File.Exists(Path.Combine(s.Home, "jobs", jobId, "manifest.json")));
        Assert.False(File.Exists(Path.Combine(s.Home, "jobs", jobId, "error.json"))); // 261212Ch
    }

    /// <summary>261218Cl 追加: stereonet (ステレオ投影)。立方の [001] 中心で右が [100]・上が [010] (中心が c 軸なので b 軸)、(111) は 54.74° (Wulff は tan(θ/2)、Schmidt は √2 sin(θ/2))。
    /// [111] 中心の上は c 軸の射影 [-1 -1 2]・右は [-1 1 0]。(100) と (200) は 1 つの極、既定の範囲は上半球の 57 極、向こう側の極 (upper は省いて知らせる・both は白抜き)、
    /// 晶帯の大円、六方の 4 指数、誤り、私有の結晶 (by_origin は座標だけ・strict は断る)</summary>
    [Fact]
    public void Stereonet()
    {
        using var s = new McpServerProcess();
        s.Initialize();
        var si = s.ResolveId("silicon");
        static JsonArray A(params int[] v) => [.. v.Select(x => (JsonNode)x)];
        static JsonObject D(params int[] v) => new() { ["direction"] = A(v) };
        static JsonObject P(params int[] v) => new() { ["plane"] = A(v) };
        static int[] I(JsonNode n, string key = "plane") => [.. n[key]!.AsArray().Select(x => (int)x!)];
        static double[] Row(JsonObject r) => [.. r["rotation_row_major"]!.AsArray().Select(x => (double)x!)];
        var t = 1e-6;

        // 既定: [001] 中心、上は b 軸 (中心が c 軸)、指数 2 までのすべての面の上半球 57 極、図つき
        var full = s.Call("stereonet", new JsonObject { ["crystal_id"] = si });
        var r = full["structuredContent"]!.AsObject();
        Assert.Equal(57, r["poles"]!.AsArray().Count);
        Assert.Equal("auto_b_axis", (string)r["up_source"]);
        Assert.Equal(new[] { 1.0, 0, 0, 0, 1, 0, 0, 0, 1 }, Row(r), new Tol(t));
        Assert.Single(full["content"]!.AsArray(), c => (string)c!["type"] == "image");
        Assert.Contains(r["notes"]!.AsArray(), n => (string)n!["code"] == "DEFAULT_APPLIED");

        // 指定の面: (100) は右の外周、(111) は 54.74°、(100) と (200) は 1 つの極、角度
        var w = s.CallOk("stereonet", new JsonObject { ["crystal_id"] = si, ["planes"] = new JsonArray(A(1, 0, 0), A(2, 0, 0), A(1, 1, 1)) });
        var poles = w["poles"]!.AsArray();
        Assert.Equal(2, poles.Count);
        var p100 = poles.First(x => I(x!).SequenceEqual([1, 0, 0]))!;
        Assert.Equal(new[] { 1.0, 0 }, new[] { (double)p100["x"]!, (double)p100["y"]! }, new Tol(t));
        Assert.Equal("equator", (string)p100["hemisphere"]);
        Assert.Equal(2, p100["requested"]!.AsArray().Count);
        var p111 = poles.First(x => I(x!).SequenceEqual([1, 1, 1]))!;
        var th = Math.Acos(1 / Math.Sqrt(3));
        Assert.Equal(th * 180 / Math.PI, (double)p111["angle_from_center_deg"]!, 1e-4);
        Assert.Equal(Math.Tan(th / 2) / Math.Sqrt(2), (double)p111["x"]!, 2e-6);
        Assert.Equal(45, (double)p111["azimuth_deg"]!, 1e-4);
        Assert.Contains(w["angles"]!.AsArray(), a => Math.Abs((double)a!["angle_deg"]! - th * 180 / Math.PI) < 1e-3);
        var sc = s.CallOk("stereonet", new JsonObject { ["crystal_id"] = si, ["planes"] = new JsonArray(A(1, 1, 1)), ["projection"] = "schmidt" });
        Assert.Equal(Math.Sqrt(2) * Math.Sin(th / 2) / Math.Sqrt(2), (double)sc["poles"]![0]!["x"]!, 2e-6);

        // [111] 中心: 上は c 軸の射影 [-1 -1 2]、右は [-1 1 0]
        var c111 = s.CallOk("stereonet", new JsonObject { ["crystal_id"] = si, ["center"] = D(1, 1, 1), ["directions"] = new JsonArray(A(-1, 1, 0), A(-1, -1, 2)) });
        Assert.Equal("auto_c_axis", (string)c111["up_source"]);
        var row = Row(c111);
        Assert.Equal(new[] { -1 / Math.Sqrt(2), 1 / Math.Sqrt(2), 0, -1 / Math.Sqrt(6), -1 / Math.Sqrt(6), 2 / Math.Sqrt(6), 1 / Math.Sqrt(3), 1 / Math.Sqrt(3), 1 / Math.Sqrt(3) }, row, new Tol(t));
        var dirs = c111["poles"]!.AsArray();
        Assert.Equal(0, (double)dirs.First(x => I(x!, "direction").SequenceEqual([-1, 1, 0]))!["azimuth_deg"]!, 1e-4);
        Assert.Equal(90, (double)dirs.First(x => I(x!, "direction").SequenceEqual([-1, -1, 2]))!["azimuth_deg"]!, 1e-4);
        // 上を指定
        var up = s.CallOk("stereonet", new JsonObject { ["crystal_id"] = si, ["up"] = P(1, 0, 0), ["planes"] = new JsonArray(A(1, 0, 0)) });
        Assert.Equal("given", (string)up["up_source"]);
        Assert.Equal(90, (double)up["poles"]![0]!["azimuth_deg"]!, 1e-4);

        // 等価な面: {100} は 6 極、上半球では 5 (赤道 4 + 中心 1)、(0 0 -1) は向こう側
        var eq = s.CallOk("stereonet", new JsonObject { ["crystal_id"] = si, ["planes"] = new JsonArray(A(1, 0, 0)), ["include_equivalent"] = true });
        Assert.Equal(5, eq["poles"]!.AsArray().Count);
        Assert.Single(eq["omitted_poles"]!.AsArray());
        Assert.Contains(eq["notes"]!.AsArray(), n => (string)n!["code"] == "POLES_ON_FAR_SIDE");
        var both = s.CallOk("stereonet", new JsonObject { ["crystal_id"] = si, ["planes"] = new JsonArray(A(0, 0, -1)), ["hemisphere"] = "both" });
        var far = both["poles"]![0]!;
        Assert.Equal("lower", (string)far["hemisphere"]);
        Assert.Equal(180, (double)far["angle_from_center_deg"]!, 1e-6);
        Assert.Null(far["azimuth_deg"]);
        Assert.Null(both["omitted_poles"]);

        // 晶帯の大円: [001] の晶帯に (100)・(110) は乗り、(111) は乗らない
        var gc = s.CallOk("stereonet", new JsonObject { ["crystal_id"] = si, ["planes"] = new JsonArray(A(1, 0, 0), A(1, 1, 0), A(1, 1, 1)), ["great_circles"] = new JsonArray(D(0, 0, 1)) });
        foreach (var x in gc["poles"]!.AsArray())
            Assert.Equal(!I(x!).SequenceEqual([1, 1, 1]), x!["on_great_circles"] != null);
        // 大円だけなら範囲の極を足さない
        Assert.Empty(s.CallOk("stereonet", new JsonObject { ["crystal_id"] = si, ["great_circles"] = new JsonArray(D(1, 1, 0)) })["poles"]!.AsArray());
        // 方向の範囲
        Assert.Equal(57, s.CallOk("stereonet", new JsonObject { ["crystal_id"] = si, ["max_index"] = 2, ["fill"] = "directions" })["poles"]!.AsArray().Count(x => x!["direction"] != null));

        // 六方の 4 指数: 石英の [0001] 中心で (1 0 -1 0) は右 (上は b 軸 = [-1 2 -1 0])
        var qz = s.ResolveId("quartz");
        var q = s.CallOk("stereonet", new JsonObject { ["crystal_id"] = qz, ["center"] = D(0, 0, 0, 1), ["planes"] = new JsonArray(A(1, 0, -1, 0), A(0, 1, -1, 1)) });
        Assert.Equal(new[] { -1, 2, -1, 0 }, I(q["up_reference"]!, "index4"));
        var q1 = q["poles"]!.AsArray().First(x => I(x!).SequenceEqual([1, 0, 0]))!;
        Assert.Equal(new[] { 1, 0, -1, 0 }, I(q1, "index4"));
        Assert.Equal(0, (double)q1["azimuth_deg"]!, 1e-4);
        Assert.Equal(90, (double)q1["angle_from_center_deg"]!, 1e-6);

        // 誤り
        string Code(JsonObject a) => (string)s.Call("stereonet", a)["structuredContent"]!["error"]!["code"];
        Assert.Equal("MISSING_ARGUMENT", Code(new JsonObject()));
        Assert.Equal("INVALID_ARGUMENT", Code(new JsonObject { ["crystal_id"] = si, ["center"] = D(0, 0, 0) }));
        Assert.Equal("INVALID_ARGUMENT", Code(new JsonObject { ["crystal_id"] = si, ["planes"] = new JsonArray(A(1, 0, -1, 0)) })); // 立方に 4 指数
        Assert.Equal("INVALID_ARGUMENT", Code(new JsonObject { ["crystal_id"] = qz, ["planes"] = new JsonArray(A(1, 0, 0, 0)) })); // i ≠ −(h + k)
        Assert.Equal("INVALID_ARGUMENT", Code(new JsonObject { ["crystal_id"] = si, ["up"] = D(0, 0, 2) })); // 中心と平行
        Assert.Equal("INVALID_ARGUMENT", Code(new JsonObject { ["crystal_id"] = si, ["center"] = new JsonObject { ["direction"] = A(0, 0, 1), ["plane"] = A(0, 0, 1) } }));
        Assert.Equal("INVALID_ARGUMENT", Code(new JsonObject { ["crystal_id"] = si, ["fill"] = "directions" }));
        Assert.Equal("INVALID_ARGUMENT", Code(new JsonObject { ["crystal_id"] = si, ["projection"] = "lambert" }));
        Assert.Equal("INVALID_ARGUMENT", Code(new JsonObject { ["crystal_id"] = si, ["max_index"] = 5 }));

        // 私有の結晶: by_origin は座標を返し図は返さない、all は図も、strict は断る
        var cif = (string)s.CallOk("crystal_structure", new JsonObject { ["crystal_id"] = si })["files"]!["cif"];
        var id = (string)s.CallOk("import_input", new JsonObject { ["file_ref"] = cif })["crystal_id"];
        var mine = s.Call("stereonet", new JsonObject { ["crystal_id"] = id, ["planes"] = new JsonArray(A(1, 1, 1)) });
        Assert.DoesNotContain(mine["content"]!.AsArray(), c => (string)c!["type"] == "image");
        Assert.Contains(mine["structuredContent"]!["notes"]!.AsArray(), n => (string)n!["code"] == "IMAGE_WITHHELD");
        Assert.Equal((double)p111["x"]!, (double)mine["structuredContent"]!["poles"]![0]!["x"]!, 9);
        File.WriteAllText(Path.Combine(s.Home, "settings.json"), "{\"return_policy\":\"all\"}");
        Assert.Single(s.Call("stereonet", new JsonObject { ["crystal_id"] = id })["content"]!.AsArray(), c => (string)c!["type"] == "image");
        File.WriteAllText(Path.Combine(s.Home, "settings.json"), "{\"return_policy\":\"strict\"}");
        Assert.Equal("WITHHELD_BY_SETTING", Code(new JsonObject { ["crystal_id"] = id }));
    }

    /// <summary>261218Cl 追加: kikuchi_map (菊池図)。Si [001] の既定 (運動学・図つき)、指定の晶帯軸 [0 1 6] は右 9.46° で中心と (1 0 0) を共有し (4 0 0) 帯に沿う、
    /// 回転行列は holder_tilt にそのまま渡せる (目標まで 9.46°)、石英の 4 指数、誤り、私有の結晶 (by_origin は幾何だけで図なし・kinematical は断る・all は図・strict は断る)</summary>
    [Fact]
    public void KikuchiMap()
    {
        using var s = new McpServerProcess();
        s.Initialize();
        var si = s.ResolveId("silicon");
        static JsonArray A(params int[] v) => [.. v.Select(x => (JsonNode)x)];
        static int[] I(JsonNode n) => [.. n.AsArray().Select(x => (int)x!)];

        var full = s.Call("kikuchi_map", new JsonObject { ["crystal_id"] = si, ["zones"] = new JsonArray(A(0, 1, 6)) });
        var r = full["structuredContent"]!.AsObject();
        Assert.Single(full["content"]!.AsArray(), c => (string)c!["type"] == "image");
        Assert.Equal("kinematical", (string)r["weighting"]);
        // ±10° の [001] に届くのは {220}{400}{331}{511} の 4 族だけ ({111} の跡は 35° 先)。届いた族は全部描く
        Assert.Equal(4, (int)r["selected_families"]!);
        Assert.Equal((int)r["candidate_families"]!, (int)r["selected_families"]!);
        Assert.Contains("All 4 eligible families", (string)full["content"]![0]!["text"]);
        Assert.All(r["bands"]!.AsArray(), b => Assert.True((double)b!["relative_f2"]! > 0));
        Assert.DoesNotContain(r["bands"]!.AsArray(), b => I(b!["hkl"]!).SequenceEqual([2, 0, 0])); // Si の (200) は禁制
        var center = r["zones"]!.AsArray().Single(z => (string)z!["kind"] == "center")!;
        Assert.Equal(new[] { 0, 0, 1 }, I(center["uvw"]!));
        Assert.Equal(0, (double)center["angle_from_center_deg"]!, 9);
        var z016 = r["zones"]!.AsArray().Single(z => I(z!["uvw"]!).SequenceEqual([0, 1, 6]))!;
        Assert.Equal("requested", (string)z016["kind"]);
        Assert.Equal(1.0 / 6, (double)z016["gnomonic_x"]!, 6);
        Assert.Equal(9.4623, (double)z016["angle_from_center_deg"]!, 3);
        Assert.Equal(new[] { 1, 0, 0 }, I(z016["common_plane_hkl"]!));
        Assert.Contains(z016["common_band_hkls"]!.AsArray(), b => I(b!).SequenceEqual([4, 0, 0]));
        var notes = r["notes"]!.AsArray();
        Assert.Contains(notes, n => (string)n!["code"] == "KINEMATICAL_ONLY");
        Assert.Contains(notes, n => (string)n!["code"] == "DEFAULT_APPLIED");
        Assert.Contains("[0 1 6]: 9.46° right", (string)full["content"]![0]!["text"]);

        // 指定の晶帯軸は黙って落とさない・向きを取り違えない (codex2 a5 §1-2): [1 0 0] は画面と平行 (座標なし・90°)、[0 0 -1] は中心、[0 1 -6] は反対の [0 -1 6] を描く
        var rq = s.Call("kikuchi_map", new JsonObject { ["crystal_id"] = si, ["zones"] = new JsonArray(A(1, 0, 0), A(0, 0, -1), A(0, 1, -6), A(0, -2, 12)) }); // 261218Cl 変更: 最後は [0 1 -6] と同じ軸 (codex2 a6 §1-2 A)
        var rqs = rq["structuredContent"]!.AsObject();
        var z100 = rqs["zones"]!.AsArray().Single(z => z!["requested_uvw"] is { } q && I(q).SequenceEqual([1, 0, 0]))!;
        Assert.Null(z100["gnomonic_x"]); Assert.False((bool)z100["in_frame"]!); Assert.Equal(90, (double)z100["angle_from_center_deg"]!, 9);
        var zc = rqs["zones"]!.AsArray().Single(z => (string)z!["kind"] == "center")!;
        Assert.Equal(new[] { 0, 0, -1 }, I(zc["requested_uvw"]!)); Assert.True((bool)zc["antipode_used"]!);
        var zr = rqs["zones"]!.AsArray().Single(z => z!["requested_uvw"] is { } q && I(q).SequenceEqual([0, 1, -6]))!;
        Assert.Equal(new[] { 0, -1, 6 }, I(zr["uvw"]!)); Assert.True((bool)zr["antipode_used"]!);
        Assert.Equal(-1.0 / 6, (double)zr["gnomonic_x"]!, 6);
        var rqNotes = rqs["notes"]!.AsArray().Select(n => (string)n!["code"]).ToList();
        Assert.Contains("REQUESTED_ZONE_PARALLEL", rqNotes); Assert.Contains("REQUESTED_ZONE_REVERSED", rqNotes);
        Assert.Contains("DUPLICATE_ZONE_AXIS", rqNotes); // 261218Cl 追加: 同じ軸は一つにまとめ、最初の指定を残す
        Assert.Single(rqs["zones"]!.AsArray(), z => I(z!["uvw"]!).SequenceEqual([0, -1, 6]));

        // holder_tilt へ: 中心から [0 1 6] へ 9.46°
        var tilt = s.CallOk("holder_tilt", new JsonObject { ["crystal_id"] = si, ["current_rotation_row_major"] = r["rotation_row_major"]!.DeepClone(), ["targets"] = new JsonArray(A(0, 1, 6)), ["include_equivalent"] = false });
        Assert.Equal(9.4623, (double)tilt["targets"]![0]!["solutions"]![0]!["angle_from_current_deg"]!, 3);

        // 六方: 石英 [0 0 0 1] は 4 指数で返す
        var q = s.CallOk("kikuchi_map", new JsonObject { ["crystal_id"] = s.ResolveId("quartz"), ["zone"] = A(0, 0, 0, 1), ["field_deg"] = 15 });
        Assert.Equal(new[] { 0, 0, 0, 1 }, I(q["zone_used"]!));
        Assert.All(q["bands"]!.AsArray(), b => Assert.Equal(4, b!["hkl"]!.AsArray().Count));
        Assert.Contains(q["notes"]!.AsArray(), n => (string)n!["code"] == "ZONE_CONVERTED");

        // 誤り
        string Code(JsonObject a) => (string)s.Call("kikuchi_map", a)["structuredContent"]!["error"]!["code"];
        Assert.Equal("MISSING_ARGUMENT", Code(new JsonObject()));
        Assert.Equal("INVALID_ARGUMENT", Code(new JsonObject { ["crystal_id"] = si, ["weighting"] = "dynamical" }));
        Assert.Equal("INVALID_ARGUMENT", Code(new JsonObject { ["crystal_id"] = si, ["zones"] = new JsonArray(A(1, 0, -1, 0)) })); // 立方に 4 指数
        Assert.Equal("INVALID_ARGUMENT", Code(new JsonObject { ["crystal_id"] = si, ["field_deg"] = 50 }));
        Assert.Equal("INVALID_UP_PLANE", Code(new JsonObject { ["crystal_id"] = si, ["up_hkl"] = A(0, 0, 1) }));

        // 私有の結晶
        var geo = s.CallOk("kikuchi_map", new JsonObject { ["crystal_id"] = si, ["weighting"] = "geometry" });
        var cif = (string)s.CallOk("crystal_structure", new JsonObject { ["crystal_id"] = si })["files"]!["cif"];
        var id = (string)s.CallOk("import_input", new JsonObject { ["file_ref"] = cif })["crystal_id"];
        var mine = s.Call("kikuchi_map", new JsonObject { ["crystal_id"] = id });
        Assert.DoesNotContain(mine["content"]!.AsArray(), c => (string)c!["type"] == "image");
        var m = mine["structuredContent"]!;
        Assert.Equal("geometry", (string)m["weighting"]);
        Assert.Contains(m["notes"]!.AsArray(), n => (string)n!["code"] == "IMAGE_WITHHELD");
        Assert.Contains(m["notes"]!.AsArray(), n => (string)n!["code"] == "GEOMETRY_ONLY");
        Assert.DoesNotContain(m["notes"]!.AsArray(), n => ((string)n!["code"]).StartsWith("ADP_"));
        Assert.All(m["bands"]!.AsArray(), b => Assert.Null(b!["relative_f2"]));
        Assert.Equal(geo["bands"]!.AsArray().Select(b => string.Join(",", I(b!["hkl"]!))), m["bands"]!.AsArray().Select(b => string.Join(",", I(b!["hkl"]!))));
        Assert.Equal("WITHHELD_BY_SETTING", Code(new JsonObject { ["crystal_id"] = id, ["weighting"] = "kinematical" }));
        File.WriteAllText(Path.Combine(s.Home, "settings.json"), "{\"return_policy\":\"all\"}");
        Assert.Single(s.Call("kikuchi_map", new JsonObject { ["crystal_id"] = id })["content"]!.AsArray(), c => (string)c!["type"] == "image");
        File.WriteAllText(Path.Combine(s.Home, "settings.json"), "{\"return_policy\":\"strict\"}");
        Assert.Equal("WITHHELD_BY_SETTING", Code(new JsonObject { ["crystal_id"] = id }));
    }

    /// <summary>261218Cl 追加: electron_trajectory (SEM の電子の軌跡のモンテカルロ)。Si 20 kV の η・侵入深さ・Kanaya–Okayama (式どおり)、エネルギーの収支が 1、分位の順、
    /// Au は η が大きく浅く損失モデルの飽和を知らせる、70° 傾斜で η が増え損失の中心が下りへずれる、5 kV で打ち切りの残りを知らせる、誤り、私有の結晶 (by_origin は数値だけ・strict は断る)。
    /// 乱数で値が揺れるので、範囲は η の標準誤差の 5 倍以上の幅で取る</summary>
    [Fact]
    public void ElectronTrajectory()
    {
        using var s = new McpServerProcess();
        s.Initialize();
        var si = s.ResolveId("silicon");
        static double[] Q(JsonNode q) => [(double)q["p50"]!, (double)q["p90"]!, (double)q["p95"]!];
        static bool HasNote(JsonObject r, string code) => r["notes"]?.AsArray().Any(n => (string)n!["code"] == code) == true;

        // Si 20 kV 垂直: η ≈ 0.16、侵入深さの p90 ≈ 3.1 µm、Kanaya–Okayama 4.73 µm
        var full = s.Call("electron_trajectory", new JsonObject { ["crystal_id"] = si, ["electrons"] = 3000 });
        var r = full["structuredContent"]!.AsObject();
        Assert.Single(full["content"]!.AsArray(), c => (string)c!["type"] == "image");
        Assert.Equal(20, (double)r["voltage_kv"]!);
        Assert.Equal(3000, (int)r["electrons"]!);
        Assert.False((bool)r["reproducible"]!);
        var eta = (double)r["backscatter"]!["coefficient"]!;
        Assert.InRange(eta, 0.12, 0.21);
        var ci = r["backscatter"]!["coefficient_95_interval"]!.AsArray().Select(x => (double)x!).ToArray();
        Assert.True(ci[0] < eta && eta < ci[1]);
        var pen = Q(r["penetration_depth_nm"]!);
        Assert.InRange(pen[1], 2600, 3700);
        var lossD = Q(r["energy_loss_depth_nm"]!);
        var lossR = Q(r["energy_loss_radius_nm"]!);
        foreach (var q in new[] { pen, lossD, lossR, Q(r["backscatter"]!["max_depth_nm"]!) })
            Assert.True(0 < q[0] && q[0] <= q[1] && q[1] <= q[2]);
        Assert.True(lossD[1] < pen[2]);
        var m = r["material"]!;
        var ko = 0.0276 * (double)m["mean_atomic_weight"]! * Math.Pow(20, 1.67) / (Math.Pow((double)m["mean_atomic_number"]!, 0.89) * (double)m["density_g_cm3"]!) * 1000;
        Assert.Equal(ko, (double)r["reference_ranges_nm"]!["kanaya_okayama"]!, ko * 1e-3);
        Assert.InRange(ko, 4700, 4760);
        var bal = r["energy_balance"]!;
        Assert.Equal(1, (double)bal["deposited_fraction"]! + (double)bal["backscattered_fraction"]! + (double)bal["cutoff_residual_fraction"]!, 1e-3);
        Assert.InRange((double)r["backscatter"]!["mean_energy_kev"]!, 9, 16);
        Assert.True(HasNote(r, "DEFAULT_APPLIED"));
        Assert.DoesNotContain(r["notes"]!.AsArray(), n => ((string)n!["code"]).StartsWith("ADP_")); // 温度因子の注記は渡さない
        Assert.False(HasNote(r, "LOSS_MODEL_SATURATED"));

        // Au 30 kV: η ≈ 0.5、Si より浅い、損失モデルの飽和
        var au = s.CallOk("electron_trajectory", new JsonObject { ["crystal_id"] = s.ResolveId("gold"), ["voltage_kv"] = 30, ["electrons"] = 2000 });
        Assert.InRange((double)au["backscatter"]!["coefficient"]!, 0.44, 0.57);
        Assert.InRange(Q(au["penetration_depth_nm"]!)[1], 500, 1000);
        Assert.True(HasNote(au, "LOSS_MODEL_SATURATED"));

        // 70° 傾斜: η が増え (≈ 0.5)、損失の中心は下りへずれる
        var tilt = s.CallOk("electron_trajectory", new JsonObject { ["crystal_id"] = si, ["tilt_deg"] = 70, ["electrons"] = 2000 });
        Assert.InRange((double)tilt["backscatter"]!["coefficient"]!, 0.42, 0.58);
        Assert.True((double)tilt["energy_loss_mean_shift_nm"]! > 300);
        Assert.True(Q(tilt["penetration_depth_nm"]!)[0] < pen[0]);

        // 5 kV: 打ち切りの残りが大きい
        var low = s.CallOk("electron_trajectory", new JsonObject { ["crystal_id"] = si, ["voltage_kv"] = 5, ["electrons"] = 1000 });
        Assert.True(HasNote(low, "CUTOFF_RESIDUAL_LARGE"));
        Assert.InRange(Q(low["penetration_depth_nm"]!)[1], 180, 380);

        // 誤り
        string Code(JsonObject a) => (string)s.Call("electron_trajectory", a)["structuredContent"]!["error"]!["code"];
        Assert.Equal("MISSING_ARGUMENT", Code(new JsonObject()));
        Assert.Equal("INVALID_ARGUMENT", Code(new JsonObject { ["crystal_id"] = si, ["voltage_kv"] = 4 }));
        Assert.Equal("INVALID_ARGUMENT", Code(new JsonObject { ["crystal_id"] = si, ["voltage_kv"] = 31 }));
        Assert.Equal("INVALID_ARGUMENT", Code(new JsonObject { ["crystal_id"] = si, ["tilt_deg"] = -10 }));
        Assert.Equal("INVALID_ARGUMENT", Code(new JsonObject { ["crystal_id"] = si, ["electrons"] = 50 }));
        Assert.Equal("INVALID_ARGUMENT", Code(new JsonObject { ["crystal_id"] = si, ["electrons"] = 20001 }));

        // 私有の結晶: by_origin は数値を返し図は返さない、strict は断る
        var cif = (string)s.CallOk("crystal_structure", new JsonObject { ["crystal_id"] = si })["files"]!["cif"];
        var id = (string)s.CallOk("import_input", new JsonObject { ["file_ref"] = cif })["crystal_id"];
        var mine = s.Call("electron_trajectory", new JsonObject { ["crystal_id"] = id, ["electrons"] = 500 });
        Assert.DoesNotContain(mine["content"]!.AsArray(), c => (string)c!["type"] == "image");
        Assert.True(HasNote(mine["structuredContent"]!.AsObject(), "IMAGE_WITHHELD"));
        Assert.InRange((double)mine["structuredContent"]!["backscatter"]!["coefficient"]!, 0.09, 0.25);
        File.WriteAllText(Path.Combine(s.Home, "settings.json"), "{\"return_policy\":\"strict\"}");
        Assert.Equal("WITHHELD_BY_SETTING", Code(new JsonObject { ["crystal_id"] = id }));
    }

    /// <summary>261220Cl 追加: simulate_ebsd。入力の誤り (計算を始めない)、Si の (001) で晶帯軸の位置が手計算の式と一致・左右対称・4 回対称で同じ像・行列で渡しても同じ、
    /// 既定で返す図は全方位を並べた 2 枚だけ (方位ごとの図は名指しで)、変位パラメータの無い席の注記、私有の結晶で返す欄。画面との一致は tools/EbsdScreenCheck で見る</summary>
    [Fact]
    public void Ebsd()
    {
        using var s = new McpServerProcess();
        s.Initialize();
        var si = s.ResolveId("silicon");
        static JsonObject Surface(JsonArray hkl, JsonArray uvw = null) => uvw == null ? new() { ["surface_hkl"] = hkl } : new() { ["surface_hkl"] = hkl, ["down_tilt_uvw"] = uvw };
        static JsonObject Rotation(params double[] r) => new() { ["rotation_row_major"] = new JsonArray([.. r.Select(x => (JsonNode)x)]) };
        JsonObject Quick(string id, JsonObject more) // 小さい条件
        {
            var a = new JsonObject { ["crystal_id"] = id, ["beams"] = 16, ["master_grid"] = 128, ["incident_electrons"] = 100000 };
            foreach (var kv in more) a[kv.Key] = kv.Value?.DeepClone();
            return a;
        }

        // 誤り: どれも仕事を始めない
        foreach (var (args, code, field) in new (JsonObject, string, string)[]
        {
            (new() { ["orientations"] = new JsonArray(Surface(A(0, 0, 1), A(1, 0, 1))) }, "INVALID_ARGUMENT", "/orientations/0/down_tilt_uvw"), // 面の中に無い
            (new() { ["orientations"] = new JsonArray(Surface(A(0, 0, 1)), Surface(A(0, 0, 0))) }, "INVALID_ARGUMENT", "/orientations/1/surface_hkl"),
            (new() { ["orientations"] = new JsonArray(Surface(A(1, 0, -1, 0))) }, "INVALID_ARGUMENT", "/orientations/0/surface_hkl"), // 立方晶に 4 指数
            (new() { ["orientations"] = new JsonArray(Rotation(1, 0, 0, 0, 1, 0, 0, 0, -1)) }, "INVALID_ARGUMENT", "/orientations/0/rotation_row_major"), // 鏡映
            (new() { ["orientations"] = new JsonArray(Rotation(1, 0.1, 0, 0, 1, 0, 0, 0, 1)) }, "INVALID_ARGUMENT", "/orientations/0/rotation_row_major"), // 直交していない
            (new() { ["orientations"] = new JsonArray() }, "INVALID_ARGUMENT", "/orientations"),
            (new() { ["orientations"] = new JsonArray(new JsonObject { ["surface"] = A(0, 0, 1) }) }, "UNKNOWN_ARGUMENT", "/orientations/0/surface"),
            (new() { ["sample_tilt_deg"] = 70 }, "INVALID_ARGUMENT", "/sample_tilt_deg"), // 符号は画面と同じ (黙って直さない)
            (new() { ["detector"] = new JsonObject { ["distance_mm"] = 20 } }, "UNKNOWN_ARGUMENT", "/detector/distance_mm"),
            (new() { ["detector"] = new JsonObject { ["width_px"] = 100.5 } }, "INVALID_ARGUMENT", "/detector/width_px"),
            (new() { ["detector"] = new JsonObject { ["y_mm"] = 0 } }, "INVALID_ARGUMENT", "/detector"), // 検出器の面がビームの当たる点を通る
            (new() { ["detector"] = new JsonObject { ["y_mm"] = 35 } }, "INVALID_ARGUMENT", "/detector"), // 全部が試料の陰
            (new() { ["master_grid"] = 200 }, "INVALID_ARGUMENT", "/master_grid"),
        })
        {
            var e = s.Call("simulate_ebsd", Quick(si, args))["structuredContent"]!["error"]!;
            Assert.Equal((code, field), ((string)e["code"], (string)e["field"]));
        }
        Assert.Empty(s.CallOk("job_list", new())["jobs"]!.AsArray());

        // Si (001)、[100] が斜面の下向き。検出器の中心はビームの当たる点の高さ (z = 0)
        const int W = 200, H = 160;
        const double pixel = 0.25, dist = 35;
        var detector = new JsonObject { ["z_mm"] = 0, ["width_px"] = W, ["height_px"] = H, ["pixel_mm"] = pixel };
        var job = (string)s.CallOk("simulate_ebsd", Quick(si, new()
        {
            ["detector"] = detector, ["orientations"] = new JsonArray(Surface(A(0, 0, 1)), Surface(A(0, 0, 1), A(0, 1, 0)), Rotation(0, -1, 0, 1, 0, 0, 0, 0, 1)),
        }))["job_id"];
        Assert.Equal("succeeded", (string)s.Wait(job)["state"]);
        var full = s.Call("job_result", new JsonObject { ["job_id"] = job });
        Assert.Equal(2, full["content"]!.AsArray().Count(c => (string)c!["type"] == "image")); // 並べた図 (そのまま・背景を引いたもの)
        var r = full["structuredContent"]!;
        Assert.Equal(1 * 2 + 3 * 2 + 1 + 1 + 1, r["artifacts"]!.AsArray().Count); // 並べた図・方位ごと・npy・csv・manifest
        Assert.Equal(1, s.Call("job_result", new JsonObject { ["job_id"] = job, ["artifact_id"] = "pattern_2_flattened" })["content"]!.AsArray().Count(c => (string)c!["type"] == "image"));
        var sum = r["summary"]!;
        Assert.Equal(A(1, 0, 0).ToJsonString(), sum["orientations"]![0]!["down_tilt_uvw"]!.ToJsonString()); // 省いたら最も短い方向
        Assert.Equal((99.5, 79.5, dist), ((double)sum["pattern_center"]!["col_px"]!, Math.Round((double)sum["pattern_center"]!["row_px"]!, 9), (double)sum["pattern_center"]!["distance_mm"]!));
        Assert.InRange((double)sum["backscattered_fraction"]!, 0.42, 0.58);
        // 試料の陰: 表面を延ばした面は、検出器の面をビームの点より 35·tan70° = 96 mm 下で切る → この検出器には陰が無い
        Assert.Equal(0, (double)sum["shadowed_fraction"]!);

        // 晶帯軸の位置: 立方晶なので [uvw] を手で試料 → 実験室の向きに直す (X = −[010]、Y = [100]、Z = [001]。傾斜 70° で Y は下向き 70°、Z は検出器の側へ 70°)。
        // 検出器の側から見た像なので、試料の +X は左
        var (sin, cos) = Math.SinCos(70 * Math.PI / 180);
        var rows = r["table"]!["rows"]!.AsArray().Where(x => (int)x![0]! == 1).ToArray();
        Assert.True(rows.Length >= 3);
        foreach (var x in rows)
        {
            double u = (int)x![1]!, v = (int)x[2]!, w = (int)x[3]!;
            double lx = -v, ly = u * cos + w * sin, lz = -u * sin + w * cos; // ly = 検出器へ、lz = 上
            Assert.Equal(99.5 - lx / ly * dist / pixel, (double)x[4]!, 6);
            Assert.Equal(79.5 - lz / ly * dist / pixel, (double)x[5]!, 6);
        }
        Assert.Contains(rows, x => ((int)x![1]!, (int)x[2]!, (int)x[3]!) == (0, 0, 1));

        // 像: [100] を含む鏡面で左右対称、4 回対称で方位 2 も同じ、方位 3 は方位 1 と同じ行列
        var npy = File.ReadAllBytes(Path.Combine((string)r["result_directory"], "patterns.npy"));
        Assert.Equal((10 + BitConverter.ToUInt16(npy, 8)) + 4L * 3 * H * W, npy.Length);
        var data = System.Runtime.InteropServices.MemoryMarshal.Cast<byte, float>(npy.AsSpan(npy.Length - 4 * 3 * H * W)).ToArray();
        var max = data.Max();
        Assert.True(data.Min() > 0);
        double mirror = 0, fourfold = 0, same = 0;
        for (int row = 0; row < H; row++)
            for (int col = 0; col < W; col++)
            {
                int k = row * W + col;
                mirror = Math.Max(mirror, Math.Abs(data[k] - data[row * W + W - 1 - col]) / max);
                fourfold = Math.Max(fourfold, Math.Abs(data[k] - data[H * W + k]) / max);
                same = Math.Max(same, Math.Abs(data[k] - data[2 * H * W + k]) / max);
            }
        Assert.InRange(mirror, 0, 0.15); // モンテカルロの統計で左右の重みが違う (最大で 10 万個 9 %、200 万個 1.9 %、1000 万個 0.3 %。1/√N で減る)
        Assert.InRange(fourfold, 0, 0.01);
        Assert.InRange(same, 0, 1e-6);

        // 変位パラメータの無い Si: 「B = 0 で計算する」という結晶の注記でなく、B = 0.5 Å² を仮定したと知らせる。左右反転で像が裏返る
        var noAdp = s.ResolveId("amcsd:0011243");
        job = (string)s.CallOk("simulate_ebsd", Quick(noAdp, new() { ["detector"] = new JsonObject { ["z_mm"] = 0, ["flip_left_right"] = true }, ["orientations"] = new JsonArray(Surface(A(0, 0, 1))) }))["job_id"];
        Assert.Equal("succeeded", (string)s.Wait(job)["state"]);
        full = s.Call("job_result", new JsonObject { ["job_id"] = job });
        Assert.Equal(2, full["content"]!.AsArray().Count(c => (string)c!["type"] == "image")); // 1 方位なら、その図を 2 枚
        r = full["structuredContent"]!;
        var codes = r["notes"]!.AsArray().Select(n => (string)n!["code"]).ToArray();
        Assert.Contains("EBSD_ADP_ASSUMED", codes);
        Assert.DoesNotContain("ADP_MISSING", codes);
        var side = r["table"]!["rows"]!.AsArray().First(x => (int)x![2]! != 0)!; // v ≠ 0 の晶帯軸: 反転すると v > 0 が左
        Assert.Equal((int)side[2]! > 0, (double)side[4]! < 199.5);

        // 私有の結晶: by_origin は入力と幾何だけ、strict は ID だけ。方位の行列・晶帯軸・後方散乱の割合・図は返さない
        var cif = Path.Combine(s.Home, "mine.cif");
        File.WriteAllText(cif, "data_SecretBlock\n_chemical_name_mineral 'SecretName123'\n_cell_length_a 5.64\n_cell_length_b 5.64\n_cell_length_c 7.1\n_cell_angle_alpha 90\n_cell_angle_beta 90\n_cell_angle_gamma 90\n" +
            "_symmetry_space_group_name_H-M 'P 4/m m m'\nloop_\n_atom_site_label\n_atom_site_type_symbol\n_atom_site_fract_x\n_atom_site_fract_y\n_atom_site_fract_z\nSecretNa Na 0 0 0\nSecretCl Cl 0.5 0.5 0.5\n");
        var id = (string)s.CallOk("import_input", new JsonObject { ["file_ref"] = cif })["crystal_id"];
        job = (string)s.CallOk("simulate_ebsd", Quick(id, new() { ["orientations"] = new JsonArray(Surface(A(1, 0, 1))) }))["job_id"];
        Assert.Equal("succeeded", (string)s.Wait(job)["state"]);
        foreach (var policy in new[] { "by_origin", "strict", "all" })
        {
            File.WriteAllText(Path.Combine(s.Home, "settings.json"), $"{{\"return_policy\":\"{policy}\"}}");
            full = s.Call("job_result", new JsonObject { ["job_id"] = job });
            Assert.Equal(policy == "all" ? 2 : 0, full["content"]!.AsArray().Count(c => (string)c!["type"] == "image"));
            var text = full.ToJsonString();
            foreach (var secret in new[] { "SecretName123", "rotation_row_major", "prominent_zone_axes", "backscattered_fraction", "intensity_max" })
                Assert.Equal(policy == "all", text.Contains(secret));
            var summary = full["structuredContent"]!["summary"]!.AsObject();
            if (policy == "strict") Assert.Equal(new[] { "crystal_id", "elapsed_s" }, summary.Select(kv => kv.Key).Order());
            else
            {
                Assert.Equal(-70, (double)summary["sample_tilt_deg"]!);
                Assert.Equal(35, (double)summary["pattern_center"]!["distance_mm"]!);
                // 仮定した B は知らせる。席の数は by_origin では返さない
                var adp = (string)full["structuredContent"]!["notes"]!.AsArray().Single(n => (string)n!["code"] == "EBSD_ADP_ASSUMED")!["message"];
                Assert.Contains("0.5 Å²", adp);
                Assert.Equal(policy == "all", adp.Contains("2 atom sites"));
            }
        }
    }

    /// <summary>270101Cl 追加: fit_ebsd_orientation。入力の誤り (計算を始めない)、simulate_ebsd の像に背景と雑音を足した画像から元の方位と検出器の位置が戻る、
    /// 残した配列から RMSE を計算し直せる、結晶の像でなければ確定しない、画像のパスを一覧に出さない、開示は利用者の画像の結果として扱う (公開の結晶でも)</summary>
    [Fact]
    public void EbsdFit()
    {
        using var s = new McpServerProcess();
        s.Initialize();
        var si = s.ResolveId("silicon");
        const int W = 160, H = 120;
        const double Pixel = 0.25;
        static bool HasNote(JsonNode r, string code) => r["notes"]!.AsArray().Any(n => (string)n!["code"] == code);
        static JsonObject Detector(double x = 1, double y = -30, double z = 18) => new() { ["pixel_mm"] = Pixel, ["tilt_deg"] = 80, ["x_mm"] = x, ["y_mm"] = y, ["z_mm"] = z };
        JsonObject Quick(string image, JsonObject detector, JsonObject more = null)
        {
            var a = new JsonObject { ["crystal_id"] = si, ["image_path"] = image, ["detector"] = detector, ["beams"] = 16, ["master_grid"] = 128, ["incident_electrons"] = 300000 }; // 小さい条件
            if (more != null) foreach (var kv in more) a[kv.Key] = kv.Value?.DeepClone();
            return a;
        }
        var random = new Random(4);
        double Gauss() => Math.Sqrt(-2 * Math.Log(1 - random.NextDouble())) * Math.Cos(2 * Math.PI * random.NextDouble());
        string Tiff(string name, double[] v, int change = 0, int to = 0, int next = 0, int cut = 0) // 16 ビット・無圧縮の TIFF。change の項目を to に変える、次のページを示す、末尾を切る
        {
            var path = Path.Combine(s.Home, name);
            using var w = new BinaryWriter(File.Create(path));
            w.Write((ushort)0x4949); w.Write((ushort)42); w.Write(8);
            (int Tag, int Value)[] tags = [(256, W), (257, H), (258, 16), (259, 1), (262, 1), (273, 8 + 2 + 10 * 12 + 4), (274, 1), (277, 1), (278, H), (279, 2 * W * H)];
            w.Write((ushort)tags.Length);
            foreach (var (tag, value) in tags) { w.Write((ushort)tag); w.Write((ushort)4); w.Write(1); w.Write(tag == change ? to : value); }
            w.Write(next);
            foreach (var x in v) w.Write((ushort)Math.Clamp(Math.Round(x), 0, 65535));
            w.Flush();
            w.BaseStream.SetLength(w.BaseStream.Length - cut);
            return path;
        }
        double[] grains = [.. Enumerable.Range(0, W * H).Select(_ => 20000 + 500 * Gauss())];
        var noise = Tiff("noise.tif", grains);

        // 誤り: どれも仕事を始めない
        var text = Path.Combine(s.Home, "text.png");
        File.WriteAllText(text, "not an image");
        var tiny = Path.Combine(s.Home, "tiny.png");
        using (var b = new System.Drawing.Bitmap(40, 41)) b.Save(tiny);
        string clear = Path.Combine(s.Home, "clear.png"), cutPng = Path.Combine(s.Home, "cut.png"), cutJpg = Path.Combine(s.Home, "cut.jpg"), cutBmp = Path.Combine(s.Home, "cut.bmp");
        using (var b = new System.Drawing.Bitmap(W, H))
        {
            for (int i = 0; i < W * H; i++) { var v = (int)Math.Clamp(grains[i] / 200, 0, 255); b.SetPixel(i % W, i / W, System.Drawing.Color.FromArgb(v, v, v)); }
            b.Save(cutPng); b.Save(cutJpg, System.Drawing.Imaging.ImageFormat.Jpeg); b.Save(cutBmp, System.Drawing.Imaging.ImageFormat.Bmp);
            b.SetPixel(3, 5, System.Drawing.Color.FromArgb(128, 90, 90, 90));
            b.Save(clear);
        }
        foreach (var f in new[] { cutPng, cutJpg, cutBmp }) { using var open = File.OpenWrite(f); open.SetLength(open.Length / 2); }
        string damaged = Path.Combine(s.Home, "damaged.png"), falseColor = Path.Combine(s.Home, "false_color.png"), lines = Path.Combine(s.Home, "lines.jpg"), turnedJpg = Path.Combine(s.Home, "turned.jpg"), deepPng = Path.Combine(s.Home, "deep.png"), colorTif = Path.Combine(s.Home, "color.tif");
        using (var b = new System.Drawing.Bitmap(W, H))
        {
            for (int i = 0; i < W * H; i++) { var v = (int)Math.Clamp(grains[i] / 200, 0, 255); b.SetPixel(i % W, i / W, System.Drawing.Color.FromArgb(v, v, v)); }
            b.Save(damaged);
            var bytes = File.ReadAllBytes(damaged);
            bytes[bytes.Length / 2] ^= 4; // 画素の途中の 1 ビット。終わりの印は残る
            File.WriteAllBytes(damaged, bytes);
            bytes[24] = 16; // 16 ビットと名乗る PNG
            System.Buffers.Binary.BinaryPrimitives.WriteUInt32BigEndian(bytes.AsSpan(29), Crystallography.MasterPatternFile.Crc32(bytes.AsSpan(12, 17)));
            File.WriteAllBytes(deepPng, bytes);
            var orientation = (System.Drawing.Imaging.PropertyItem)System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(typeof(System.Drawing.Imaging.PropertyItem));
            (orientation.Id, orientation.Type, orientation.Len, orientation.Value) = (0x0112, 3, 2, [6, 0]); // EXIF の向き: 90° 回して見せる
            b.SetPropertyItem(orientation);
            b.Save(turnedJpg, System.Drawing.Imaging.ImageFormat.Jpeg);
            b.RemovePropertyItem(0x0112);
            for (int x = 0; x < W; x++) b.SetPixel(x, x * H / W, System.Drawing.Color.Red); // 帯の線を描き込んだ像
            b.Save(lines, System.Drawing.Imaging.ImageFormat.Jpeg);
            for (int i = 0; i < W * H; i++) { var v = (int)Math.Clamp(grains[i] / 200, 0, 255); b.SetPixel(i % W, i / W, System.Drawing.Color.FromArgb(v, 0, 255 - v)); }
            b.Save(falseColor);
        }
        string Patch(string file, int at, int value) { var b = File.ReadAllBytes(file); BitConverter.GetBytes(value).CopyTo(b, at); File.WriteAllBytes(file, b); return file; }
        string PaletteTiff(string path, Func<int, System.Drawing.Color> color) // 色表を持つ 8 ビットの TIFF
        {
            using var b = new System.Drawing.Bitmap(W, H, System.Drawing.Imaging.PixelFormat.Format8bppIndexed);
            var palette = b.Palette;
            for (int i = 0; i < 256; i++) palette.Entries[i] = color(i);
            b.Palette = palette;
            var bits = b.LockBits(new System.Drawing.Rectangle(0, 0, W, H), System.Drawing.Imaging.ImageLockMode.WriteOnly, b.PixelFormat);
            System.Runtime.InteropServices.Marshal.Copy(Array.ConvertAll(grains, v => (byte)Math.Clamp(v / 200, 0, 255)), 0, bits.Scan0, W * H); // 幅が 4 の倍数なので、行の間に隙間が無い
            b.UnlockBits(bits);
            b.Save(path, System.Drawing.Imaging.ImageFormat.Tiff);
            return path;
        }
        PaletteTiff(colorTif, i => System.Drawing.Color.FromArgb(i, 0, 255 - i));
        JsonObject without = Detector(), half = Detector(), sized = Detector(), both = Detector();
        without.Remove("pixel_mm"); half.Remove("z_mm"); sized["width_px"] = W;
        both["pattern_center"] = new JsonObject { ["x_fraction"] = 0.5, ["y_fraction"] = 0.4, ["distance_mm"] = 33 };
        foreach (var (args, code, field) in new (JsonObject, string, string)[]
        {
            (Quick(Path.Combine(s.Home, "none.tif"), Detector()), "INPUT_NOT_FOUND", "/image_path"),
            (Quick("noise.tif", Detector()), "INPUT_NOT_ALLOWED", "/image_path"), // 相対パス
            (Quick(text, Detector()), "IMAGE_UNREADABLE", "/image_path"),
            (Quick(tiny, Detector()), "IMAGE_SIZE", "/image_path"),
            (Quick(Tiff("huge.tif", [], 256, 100000), Detector()), "IMAGE_SIZE", "/image_path"), // 画素を展開する前に断る
            (Quick(Tiff("cut.tif", grains, cut: 64), Detector()), "IMAGE_UNREADABLE", "/image_path"), // 途中で切れたファイル
            (Quick(cutPng, Detector()), "IMAGE_UNREADABLE", "/image_path"),
            (Quick(cutJpg, Detector()), "IMAGE_UNREADABLE", "/image_path"),
            (Quick(cutBmp, Detector()), "IMAGE_UNREADABLE", "/image_path"),
            (Quick(Tiff("pages.tif", grains, next: 8), Detector()), "IMAGE_FORMAT", "/image_path"), // 次のページが自分自身
            (Quick(Tiff("white.tif", grains, 262, 0), Detector()), "IMAGE_FORMAT", "/image_path"),
            (Quick(Tiff("turned.tif", grains, 274, 2), Detector()), "IMAGE_FORMAT", "/image_path"),
            (Quick(clear, Detector()), "IMAGE_FORMAT", "/image_path"),
            (Quick(falseColor, Detector()), "IMAGE_FORMAT", "/image_path"),
            (Quick(lines, Detector()), "IMAGE_FORMAT", "/image_path"),
            (Quick(turnedJpg, Detector()), "IMAGE_FORMAT", "/image_path"),
            (Quick(damaged, Detector()), "IMAGE_UNREADABLE", "/image_path"),
            (Quick(Tiff("bits12.tif", grains, 258, 12), Detector()), "IMAGE_FORMAT", "/image_path"),
            (Quick(Patch(Tiff("width2.tif", [.. grains[..13], W, 0, .. grains[15..]]), 14, 2), Detector()), "IMAGE_UNREADABLE", "/image_path"), // 幅の値が 2 個 (下見と本読みで別の所を読む。位置 160 の画素にも 160 を置き、個数の検査が無ければ通る形)
            (Quick(Patch(Tiff("long.tif", grains), 122, (1 << 20) + 1), Detector()), "IMAGE_FORMAT", "/image_path"), // 付加情報が多すぎる
            (Quick(deepPng, Detector()), "IMAGE_FORMAT", "/image_path"),
            (Quick(colorTif, Detector()), "IMAGE_FORMAT", "/image_path"),
            (Quick(noise, without), "INVALID_ARGUMENT", "/detector"),
            (Quick(noise, half), "INVALID_ARGUMENT", "/detector"),
            (Quick(noise, sized), "UNKNOWN_ARGUMENT", "/detector/width_px"),
            (Quick(noise, both), "INVALID_ARGUMENT", "/detector"),
            (Quick(noise, Detector(), new() { ["refine_detector"] = "no" }), "INVALID_ARGUMENT", "/refine_detector"),
            (Quick(noise, Detector(), new() { ["mask_circle"] = new JsonObject { ["col_px"] = 80, ["row_px"] = 60 } }), "INVALID_ARGUMENT", "/mask_circle/radius_px"),
            (Quick(noise, Detector(), new() { ["mask_circle"] = new JsonObject { ["col_px"] = 80, ["row_px"] = 60, ["radius_px"] = 5 } }), "INVALID_ARGUMENT", "/mask_circle"),
            (Quick(noise, Detector(), new() { ["orientations"] = new JsonArray() }), "UNKNOWN_ARGUMENT", "/orientations"),
        })
        {
            var e = s.Call("fit_ebsd_orientation", args)["structuredContent"]!["error"]!;
            Assert.True((code, field) == ((string)e["code"], (string)e["field"]), $"{args["image_path"]}: {e}");
            Assert.DoesNotContain("41", (string)e["message"]); // 利用者の画像の大きさは返さない
        }
        Assert.Empty(s.CallOk("job_list", new())["jobs"]!.AsArray());

        // 「実測の像」: simulate_ebsd の像に、中央の明るい背景と雑音を足す。方位は [123] のまわりの 20°
        // (等価な方位のうち回転角が一番小さいもの。マスターパターンの格子が粗いと、等価な方位でも像が少し違うので、返る書き方とそろえる)
        JsonObject simulated = Detector(2, -31, 19.5);
        (simulated["width_px"], simulated["height_px"]) = (W, H);
        var job = (string)s.CallOk("simulate_ebsd", new()
        {
            ["crystal_id"] = si, ["beams"] = 16, ["master_grid"] = 128, ["incident_electrons"] = 300000, ["detector"] = simulated,
            ["orientations"] = new JsonArray(new JsonObject { ["rotation_row_major"] = new JsonArray(0.94400029, -0.26561084, 0.19574047, 0.28284152, 0.95692330, -0.06556271, -0.16989445, 0.11725475, 0.97846165) }),
        })["job_id"];
        // その計算を待つ間に画像が置き換わったら、置き換わった画像で計算しない。初めの画像は、灰色の色表を持つ TIFF (Windows のソフトが 8 ビットの灰色を保存するときの形)
        var swapped = PaletteTiff(Path.Combine(s.Home, "swapped.tif"), i => System.Drawing.Color.FromArgb(i, i, i));
        var swap = (string)s.CallOk("fit_ebsd_orientation", Quick(swapped, Detector()))["job_id"];
        File.Copy(noise, swapped, true);
        Assert.Equal("succeeded", (string)s.Wait(job)["state"]);
        var failed = s.Wait(swap);
        Assert.Equal(("failed", "IMAGE_CHANGED"), ((string)failed["state"], (string)failed["error"]!["code"]));

        static T[] Npy<T>(string path, int count) where T : unmanaged
        {
            var b = File.ReadAllBytes(path);
            int bytes = System.Runtime.InteropServices.Marshal.SizeOf<T>() * count;
            Assert.Equal(10 + BitConverter.ToUInt16(b, 8) + bytes, b.Length);
            return System.Runtime.InteropServices.MemoryMarshal.Cast<byte, T>(b.AsSpan(b.Length - bytes)).ToArray();
        }
        var result = s.Call("job_result", new JsonObject { ["job_id"] = job })["structuredContent"]!;
        var pattern = Npy<float>(Path.Combine((string)result["result_directory"], "patterns.npy"), W * H);
        double[] truth = [.. result["summary"]!["orientations"]![0]!["rotation_row_major"]!.AsArray().Select(x => (double)x!)];
        var mean = pattern.Average();
        double[] camera = [.. pattern.Select((v, i) => 20000 * v / mean * Math.Exp(-Math.Pow((i % W - 70) / 130.0, 2) - Math.Pow((i / W - 50) / 110.0, 2)) + 3000 + 100 * Gauss())];

        // 結晶の対称 (立方晶の 24 個の回転) で等価なものを除いた、方位の違い [°]
        double Misorientation(JsonNode got)
        {
            double[] r = [.. got.AsArray().Select(x => (double)x!)];
            double best = 180;
            int[][] orders = [[0, 1, 2], [0, 2, 1], [1, 0, 2], [1, 2, 0], [2, 0, 1], [2, 1, 0]];
            for (int k = 0; k < 6; k++)
                for (int sign = 0; sign < 8; sign++)
                {
                    var odd = k is 1 or 2 or 5; // 互換
                    if ((System.Numerics.BitOperations.PopCount((uint)sign) % 2 == 1) != odd) continue; // 行列式 +1 だけ
                    double trace = 0; // tr(truthᵀ·r·S)
                    for (int row = 0; row < 3; row++)
                        for (int col = 0; col < 3; col++) trace += truth[3 * row + col] * r[3 * row + orders[k][col]] * ((sign >> col & 1) == 1 ? -1 : 1);
                    best = Math.Min(best, Math.Acos(Math.Clamp((trace - 1) / 2, -1, 1)) * 180 / Math.PI);
                }
            return best;
        }

        // ① 検出器の位置が正しく、動かさない。TIFF 16 ビット。既定の開示では最良の方位と残差だけ
        var tif = Tiff("secret_sample.tif", camera);
        job = (string)s.CallOk("fit_ebsd_orientation", Quick(tif, Detector(2, -31, 19.5), new() { ["refine_detector"] = false }))["job_id"];
        Assert.Equal("succeeded", (string)s.Wait(job)["state"]);
        Assert.DoesNotContain("secret_sample", s.CallOk("job_list", new()).ToJsonString());
        JsonObject Result(string policy, string id)
        {
            File.WriteAllText(Path.Combine(s.Home, "settings.json"), $"{{\"return_policy\":\"{policy}\"}}");
            return s.Call("job_result", new JsonObject { ["job_id"] = id });
        }
        var limited = Result("by_origin", job);
        Assert.DoesNotContain(limited["content"]!.AsArray(), c => (string)c!["type"] == "image");
        var summary = limited["structuredContent"]!["summary"]!.AsObject();
        Assert.Equal("found", (string)summary["status"]);
        Assert.InRange(Misorientation(summary["best_orientation"]!["rotation_row_major"]), 0, 0.1);
        Assert.Equal(W * H, (int)summary["pixel_count"]!);
        Assert.DoesNotContain("candidates", summary.Select(kv => kv.Key));
        Assert.DoesNotContain("background_rmse", summary.Select(kv => kv.Key));
        Assert.Contains(limited["structuredContent"]!["notes"]!.AsArray(), x => (string)x!["code"] == "DEFAULT_APPLIED" && ((string)x["message"]).Contains("flip_left_right false"));
        Assert.Equal(new[] { "detector", "down_tilt_uvw", "rmse", "rotation_row_major", "surface_normal_hkl" }, summary["best_orientation"]!.AsObject().Select(kv => kv.Key).Order());
        Assert.DoesNotContain("secret_sample", limited.ToJsonString());
        Assert.Equal(new[] { "crystal_id", "elapsed_s" }, Result("strict", job)["structuredContent"]!["summary"]!.AsObject().Select(kv => kv.Key).Order());

        var all = Result("all", job);
        Assert.Single(all["content"]!.AsArray(), c => (string)c!["type"] == "image"); // 最良の方位の比較の図だけ
        var r = all["structuredContent"]!;
        int n = r["summary"]!["candidates"]!.AsArray().Count;
        var dir = (string)r["result_directory"];
        Assert.Equal(2 * n + 5, r["artifacts"]!.AsArray().Count); // 図 2 枚ずつ・npy 3 つ・csv・manifest
        double[] measured = Npy<double>(Path.Combine(dir, "measured.npy"), W * H), fitted = Npy<double>(Path.Combine(dir, "fitted.npy"), n * W * H);
        var mask = Npy<float>(Path.Combine(dir, "mask.npy"), W * H);
        Assert.All(measured.Zip(camera), x => Assert.Equal(x.Second, x.First, 0.51)); // ビット数を落とさずに読めている
        for (int k = 0; k < n; k++)
        {
            double sum = 0;
            for (int i = 0; i < W * H; i++) if (mask[i] == 1) sum += Math.Pow(measured[i] - fitted[k * W * H + i], 2);
            var rmse = (double)r["summary"]!["candidates"]![k]!["rmse"]!;
            Assert.Equal(Math.Sqrt(sum / mask.Sum()), rmse, 1e-9 * rmse);
        }
        // 面と方向の指数は、方位の行列の 3 行目・2 行目 (立方晶なので比が同じ)
        var bestOne = r["summary"]!["best_orientation"]!;
        double[] m9 = [.. bestOne["rotation_row_major"]!.AsArray().Select(x => (double)x!)];
        foreach (var (key, row) in new[] { ("surface_normal_hkl", 2), ("down_tilt_uvw", 1) })
        {
            double[] v = [.. bestOne[key]!.AsArray().Select(x => (double)x!)], want = m9[(3 * row)..(3 * row + 3)];
            var scale = want.Max(Math.Abs);
            Assert.Equal(1, v.Max(Math.Abs), 9);
            for (int i = 0; i < 3; i++) Assert.Equal(want[i] / scale, v[i], 6);
        }
        var manifest = JsonNode.Parse(File.ReadAllText(Path.Combine(dir, "manifest.json")))!;
        Assert.Equal(Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(tif))), (string)manifest["inputs"]!["image_sha256"]);
        Assert.Equal(tif, (string)manifest["inputs"]!["image_file"]);
        // 記録が「公開の結晶の結果」に書き換わっていたら、中身を返さない
        manifest["provenance"]!["origin"] = "public";
        foreach (var f in new[] { "job.json", "manifest.json" })
        {
            var (path, old) = (Path.Combine(dir, f), File.ReadAllText(Path.Combine(dir, f)));
            File.WriteAllText(path, f == "manifest.json" ? manifest.ToJsonString() : old.Replace("\"user\"", "\"public\""));
            Assert.NotEqual(old, File.ReadAllText(path));
        }
        Assert.Equal("RESULT_INVALID", (string)Result("strict", job)["structuredContent"]!["error"]!["code"]);

        // ② PNG (8 ビット)、円の外を使わない、位置を少し間違えて渡し (パターン中心で)、合わせ直す
        var png = Path.Combine(s.Home, "pattern.png");
        using (var b = new System.Drawing.Bitmap(W, H))
        {
            for (int i = 0; i < camera.Length; i++) { var v = Math.Pow(i % W - 79.5, 2) + Math.Pow(i / W - 59.5, 2) > 70 * 70 ? 0 : (int)Math.Clamp(camera[i] / 110, 0, 255); b.SetPixel(i % W, i / W, System.Drawing.Color.FromArgb(v, v, v)); }
            b.Save(png);
        }
        var center = r["summary"]!["best_orientation"]!["detector"]!["pattern_center"]!; // ① では渡した位置のまま
        var moved = new JsonObject
        {
            ["pixel_mm"] = Pixel, ["tilt_deg"] = 80,
            ["pattern_center"] = new JsonObject { ["x_fraction"] = (double)center["x_fraction"]! + 1 / (W * Pixel), ["y_fraction"] = (double)center["y_fraction"]! - 2 / (H * Pixel), ["distance_mm"] = (double)center["distance_mm"]! - 1.5 },
        };
        job = (string)s.CallOk("fit_ebsd_orientation", Quick(png, moved, new() { ["mask_circle"] = new JsonObject { ["col_px"] = 79.5, ["row_px"] = 59.5, ["radius_px"] = 69 } }))["job_id"];
        Assert.Equal("succeeded", (string)s.Wait(job, 900)["state"]); // CPU の少ない CI では数分かかる
        r = Result("all", job)["structuredContent"]!;
        Assert.Equal("found", (string)r["summary"]!["status"]);
        bestOne = r["summary"]!["best_orientation"]!;
        Assert.InRange(Misorientation(bestOne["rotation_row_major"]), 0, 0.3);
        Assert.InRange(Math.Abs((double)bestOne["detector"]!["x_mm"]! - 2), 0, 0.25);
        Assert.InRange(Math.Abs((double)bestOne["detector"]!["pattern_center"]!["y_fraction"]! - (double)center["y_fraction"]!) * H * Pixel, 0, 0.25);
        Assert.InRange(Math.Abs((double)bestOne["detector"]!["pattern_center"]!["distance_mm"]! - (double)center["distance_mm"]!), 0, 0.25);
        Assert.Equal(Enumerable.Range(0, W * H).Count(i => Math.Pow(i % W - 79.5, 2) + Math.Pow(i / W - 59.5, 2) <= 69 * 69), (int)r["summary"]!["pixel_count"]!);

        // ③ 結晶の像でないもの・一様な像
        job = (string)s.CallOk("fit_ebsd_orientation", Quick(noise, Detector(), new() { ["refine_detector"] = false }))["job_id"];
        Assert.Equal("succeeded", (string)s.Wait(job)["state"]);
        r = Result("all", job)["structuredContent"]!;
        Assert.Equal("not_found", (string)r["summary"]!["status"]);
        Assert.Null(r["summary"]!["best_orientation"]);
        Assert.True(HasNote(r, "EBSD_ORIENTATION_NOT_FOUND"));
        Assert.False(HasNote(r, "IMAGE_SATURATED"));
        job = (string)s.CallOk("fit_ebsd_orientation", Quick(Tiff("flat.tif", new double[W * H]), Detector()))["job_id"];
        failed = s.Wait(job);
        Assert.Equal(("failed", "IMAGE_WITHOUT_PATTERN"), ((string)failed["state"], (string)failed["error"]!["code"]));
    }
}
