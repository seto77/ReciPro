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
    }
}
