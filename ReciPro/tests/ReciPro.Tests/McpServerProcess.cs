using System.Collections.Concurrent;
using System.Diagnostics;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace ReciPro.Tests;

/// <summary>261211Cl 追加: ReciPro.exe --mcp を子プロセスで起動し、stdio の JSON-RPC (1 行 1 通) で話す。
/// stdout の全行を記録し、JSON-RPC でない行を <see cref="BadStdoutLines"/> に集める (SDK は使わない: SDK の読み手は壊れた行を黙って捨てうるため)</summary>
public sealed class McpServerProcess : IDisposable
{
    public static string ExePath
    {
        get
        {
            // RECIPRO_EXE は絶対パスか、リポジトリの根 (この試験の出力から上へたどる) からの相対パス。無ければ ReciPro\bin\Release\ReciPro.exe
            // (261211Cl: CI の相対パスが試験の作業フォルダーから解釈され、7 件とも exe が見つからなかった)
            var env = Environment.GetEnvironmentVariable("RECIPRO_EXE");
            if (!string.IsNullOrEmpty(env) && Path.IsPathFullyQualified(env)) return env;
            var relative = string.IsNullOrEmpty(env) ? Path.Combine("ReciPro", "bin", "Release", "ReciPro.exe") : env;
            for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir != null; dir = dir.Parent)
            {
                var p = Path.Combine(dir.FullName, relative);
                if (File.Exists(p)) return p;
            }
            throw new FileNotFoundException($"ReciPro.exe not found ({relative}); build ReciPro (Release, x64) or set RECIPRO_EXE.");
        }
    }

    /// <summary>261220Cl 追加: 試す exe が native ライブラリ (Crystallography.Native) を使えるか。CI は native を組まずに試験するので、行列共有の STEM は使えない。
    /// 単一ファイルの ZIP 版は DLL を exe の中に持つので、exe の大きさで見分ける</summary>
    public static bool HasNative => Environment.GetEnvironmentVariable("CRYSTALLOGRAPHY_NATIVE_FLAVOR") != "none"
        && (File.Exists(Path.Combine(Path.GetDirectoryName(ExePath), "Crystallography.Native.dll")) || new FileInfo(ExePath).Length > 50_000_000);

    readonly Process p;
    readonly ConcurrentDictionary<long, TaskCompletionSource<JsonObject>> pending = new();
    readonly Task reader;
    readonly ManualResetEventSlim stderrClosed = new(); // 261212Ch 追加
    long nextId;
    public string Home { get; }
    public ConcurrentQueue<string> BadStdoutLines { get; } = new();
    public ConcurrentQueue<string> StderrLines { get; } = new();

    public McpServerProcess(IDictionary<string, string> env = null)
    {
        Home = Path.Combine(Path.GetTempPath(), "recipro_mcp_test_" + Guid.NewGuid().ToString("N")[..12]);
        Directory.CreateDirectory(Home);
        var psi = new ProcessStartInfo(ExePath, "--mcp")
        {
            RedirectStandardInput = true, RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false,
            StandardOutputEncoding = new UTF8Encoding(false), StandardErrorEncoding = new UTF8Encoding(false), StandardInputEncoding = new UTF8Encoding(false),
        };
        psi.Environment["RECIPRO_MCP_HOME"] = Home;
        if (env != null) foreach (var kv in env) psi.Environment[kv.Key] = kv.Value;
        p = Process.Start(psi)!;
        // p.ErrorDataReceived += (_, e) => { if (e.Data != null) StderrLines.Enqueue(e.Data); }; // 261212Ch 変更前
        p.ErrorDataReceived += (_, e) => { if (e.Data != null) StderrLines.Enqueue(e.Data); else stderrClosed.Set(); };
        p.BeginErrorReadLine();
        reader = Task.Run(ReadLoop);
    }

    async Task ReadLoop()
    {
        string line;
        while ((line = await p.StandardOutput.ReadLineAsync()) != null)
        {
            JsonObject m = null;
            try { m = JsonNode.Parse(line) as JsonObject; } catch (JsonException) { }
            if (m == null || (string)m["jsonrpc"] != "2.0") { BadStdoutLines.Enqueue(line); continue; }
            if (m["id"] is JsonValue id && (m.ContainsKey("result") || m.ContainsKey("error")) && pending.TryRemove(id.GetValue<long>(), out var tcs))
                tcs.TrySetResult(m);
        }
        foreach (var t in pending.Values) t.TrySetException(new EndOfStreamException("The server closed stdout."));
    }

    public JsonObject Request(string method, JsonNode @params = null, int timeoutSeconds = 120)
    {
        var id = Interlocked.Increment(ref nextId);
        var tcs = new TaskCompletionSource<JsonObject>(TaskCreationOptions.RunContinuationsAsynchronously);
        pending[id] = tcs;
        var msg = new JsonObject { ["jsonrpc"] = "2.0", ["id"] = id, ["method"] = method };
        if (@params != null) msg["params"] = @params;
        p.StandardInput.WriteLine(msg.ToJsonString());
        p.StandardInput.Flush();
        if (!tcs.Task.Wait(TimeSpan.FromSeconds(timeoutSeconds)))
            throw new TimeoutException($"{method}: no answer in {timeoutSeconds} s. stderr: {string.Join("\n", StderrLines)}");
        var r = tcs.Task.Result;
        if (r["error"] != null) throw new InvalidOperationException($"{method}: JSON-RPC error {r["error"]!.ToJsonString()}");
        return r["result"]!.AsObject();
    }

    // 261220Ch 追加: 呼び出し側がファイルの mutex を所有している間に要求を取り消す。取り消した要求には応答がなくてもよい。
    public void CancelPending(string tool, JsonObject args, string jobs)
    {
        var id = Interlocked.Increment(ref nextId);
        p.StandardInput.WriteLine(JsonSerializer.Serialize(new { jsonrpc = "2.0", id, method = "tools/call", @params = new { name = tool, arguments = args } }));
        p.StandardInput.Flush();
        if (jobs != null && !SpinWait.SpinUntil(() => Directory.Exists(jobs) && Directory.EnumerateFiles(jobs, "*.claim").Any(), 5000))
            throw new TimeoutException("The server did not reach the job queue.");
        if (jobs == null) Thread.Sleep(800);
        p.StandardInput.WriteLine(JsonSerializer.Serialize(new { jsonrpc = "2.0", method = "notifications/cancelled", @params = new { requestId = id, reason = "test" } }));
        p.StandardInput.Flush();
        Thread.Sleep(800);
    }

    public void Notify(string method)
    {
        p.StandardInput.WriteLine(new JsonObject { ["jsonrpc"] = "2.0", ["method"] = method }.ToJsonString());
        p.StandardInput.Flush();
    }

    public JsonObject Initialize()
    {
        var r = Request("initialize", new JsonObject
        {
            ["protocolVersion"] = "2025-06-18", ["capabilities"] = new JsonObject(),
            ["clientInfo"] = new JsonObject { ["name"] = "ReciPro.Tests", ["version"] = "1" },
        });
        Notify("notifications/initialized");
        return r;
    }

    /// <summary>tools/call の結果 (isError も含めてそのまま)</summary>
    public JsonObject Call(string tool, JsonObject args, int timeoutSeconds = 120) =>
        Request("tools/call", new JsonObject { ["name"] = tool, ["arguments"] = args }, timeoutSeconds);

    /// <summary>成功を前提に structuredContent を返す</summary>
    public JsonObject CallOk(string tool, JsonObject args, int timeoutSeconds = 120)
    {
        var r = Call(tool, args, timeoutSeconds);
        if (r["isError"]?.GetValue<bool>() == true) throw new InvalidOperationException($"{tool} failed: {r.ToJsonString()}");
        return r["structuredContent"]!.AsObject();
    }

    public string ResolveId(string query) => (string)CallOk("resolve_crystal", new JsonObject { ["query"] = query })["candidates"]![0]!["crystal_id"];

    /// <summary>仕事の終わりまで待って最後の状態を返す</summary>
    public JsonObject Wait(string jobId, int timeoutSeconds = 300)
    {
        var sw = Stopwatch.StartNew();
        while (true)
        {
            // var s = CallOk("job_status", new JsonObject { ["job_id"] = jobId }); // 261220Cl 変更前
            // 261220Cl 変更: 混んだ機械では「ほかのプロセスが記録を使っている」が返ることがある。案内のとおり、少し待ってもう一度聞く
            var r = Call("job_status", new JsonObject { ["job_id"] = jobId });
            if ((string)r["structuredContent"]?["error"]?["code"] == "JOB_BUSY" && sw.Elapsed.TotalSeconds <= timeoutSeconds) { Thread.Sleep(2000); continue; }
            if (r["isError"]?.GetValue<bool>() == true) throw new InvalidOperationException($"job_status failed: {r.ToJsonString()}");
            var s = r["structuredContent"]!.AsObject();
            if ((string)s["state"] is "succeeded" or "failed" or "cancelled") return s;
            if (sw.Elapsed.TotalSeconds > timeoutSeconds) throw new TimeoutException($"job {jobId}: {s.ToJsonString()}");
            Thread.Sleep(100);
        }
    }

    /// <summary>simulate_saed を走らせ、表の全行 (h,k,l,thickness → intensity) と最後の結果を返す</summary>
    public (Dictionary<(int H, int K, int L, double T), double> Rows, JsonObject Result) Saed(JsonObject args)
    {
        var jobId = (string)CallOk("simulate_saed", args)["job_id"];
        var st = Wait(jobId);
        if ((string)st["state"] != "succeeded") throw new InvalidOperationException($"job failed: {st.ToJsonString()}");
        var rows = new Dictionary<(int, int, int, double), double>();
        JsonObject first = null;
        int offset = 0;
        while (true)
        {
            var r = CallOk("job_result", new JsonObject { ["job_id"] = jobId, ["offset"] = offset, ["limit"] = 1000 });
            first ??= r;
            var t = r["table"]!;
            var cols = t["columns"]!.AsArray().Select(c => (string)c!["name"]).ToList();
            int ih = cols.IndexOf("h"), ik = cols.IndexOf("k"), il = cols.IndexOf("l"), it = cols.IndexOf("thickness"), ii = cols.IndexOf("intensity");
            foreach (var row in t["rows"]!.AsArray())
            {
                var a = row!.AsArray();
                rows[((int)a[ih]!, (int)a[ik]!, (int)a[il]!, (double)a[it]!)] = (double)a[ii]!;
            }
            if (r["next_offset"] is JsonValue n) offset = n.GetValue<int>(); else break;
        }
        return (rows, first);
    }

    /// <summary>stdin を閉じ、終了を待って終了コードを返す</summary>
    public int CloseAndWait(int timeoutSeconds = 60)
    {
        p.StandardInput.Close();
        if (!p.WaitForExit(timeoutSeconds * 1000)) { p.Kill(true); throw new TimeoutException("The server did not exit after stdin closed."); }
        // reader.Wait(TimeSpan.FromSeconds(10)); // 261212Ch 変更前。ワーカーへのパイプ継承も検出する。
        if (!reader.Wait(TimeSpan.FromSeconds(10)) || !stderrClosed.Wait(TimeSpan.FromSeconds(10)))
            throw new TimeoutException("A worker kept the server's output pipe open.");
        p.WaitForExit(); // 非同期の stderr の読み取りを終わらせる
        return p.ExitCode;
    }

    public void Dispose()
    {
        try { if (!p.HasExited) { p.StandardInput.Close(); if (!p.WaitForExit(10000)) p.Kill(true); } } catch { }
        p.Dispose();
        try { Directory.Delete(Home, true); } catch { }
    }
}

/// <summary>261220Cl 追加: native ライブラリの無い exe (CI) では走らせない試験 (行列共有の STEM など)</summary>
public sealed class NativeExeFactAttribute : Xunit.FactAttribute
{
    public NativeExeFactAttribute() { if (!McpServerProcess.HasNative) Skip = "Crystallography.Native is required (shared-matrix STEM)"; }
}

/// <summary>261220Cl 追加: <see cref="NativeExeFactAttribute"/> の Theory 版</summary>
public sealed class NativeExeTheoryAttribute : Xunit.TheoryAttribute
{
    public NativeExeTheoryAttribute() { if (!McpServerProcess.HasNative) Skip = "Crystallography.Native is required (shared-matrix STEM)"; }
}
