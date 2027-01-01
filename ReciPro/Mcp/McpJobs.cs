using ModelContextProtocol.Protocol;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel; // 261211Cl 追加: RunWorkerCompletedEventArgs
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace ReciPro.Mcp;

// 261218Cl 変更: McpJob のクラスは McpJob.cs へ移した (本文は変えていない)
/// <summary>261211Cl 追加: 仕事の開始・照会・取消・結果 (job_status / job_cancel / job_result)。
/// 261212Ch 計算は同じ利用者・保存先で各列 1 本ずつ。接続終了後も実行し、保存先から照会する</summary>
internal static class McpJobs
{
    // 261212Ch 変更前: static readonly ConcurrentDictionary<string, McpJob> jobs = new();
    // 261212Ch 変更前: static readonly SemaphoreSlim oneAtATime = new(1, 1);

    /// <summary>仕事の本体が返すもの</summary>
    // internal sealed record Output(JsonObject Summary, List<McpArtifact> Artifacts, McpTable Table, List<McpNote> Notes); // 261211Cl 変更前 (codex2 査読 #5)
    /// <summary>261212Ch 変更。Manifest はワーカーが取消と同じ鍵の中で成功時に確定する。</summary>
    // internal sealed record Output(JsonObject Summary, List<McpArtifact> Artifacts, McpTable Table, List<McpNote> Notes, JsonObject Manifest = null); // 261212Ch 変更前
    internal sealed record Output(JsonObject Summary, List<McpArtifact> Artifacts, McpTable Table, List<McpNote> Notes, JsonObject Manifest);

    // public static McpJob Start(string tool, string origin, Func<McpJob, CancellationToken, Output> work)
    // {
    //     var job = new McpJob { Id = "job_" + Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(6)), Tool = tool, Origin = origin };
    //     jobs[job.Id] = job;
    //     _ = Task.Factory.StartNew(() =>
    //     {
    //         var ct = job.Cts.Token;
    //         try
    //         {
    //             oneAtATime.Wait(ct);
    //             try
    //             {
    //                 ct.ThrowIfCancellationRequested();
    //                 job.MarkRunning();
    //                 var o = work(job, ct);
    //                 ct.ThrowIfCancellationRequested();
    //                 var arts = o.Artifacts;
    //                 if (!job.TrySucceed(o.Summary, arts, o.Table, o.Notes, o.Manifest == null ? null : () =>
    //                     {
    //                         ResultStore.CommitManifest(job.Directory, o.Manifest);
    //                         arts.Add(new McpArtifact("manifest", "manifest", "application/json", "manifest.json", new FileInfo(Path.Combine(job.Directory, "manifest.json")).Length, null));
    //                     }))
    //                     throw new OperationCanceledException(ct);
    //             }
    //             finally { oneAtATime.Release(); }
    //         }
    //         catch (OperationCanceledException) { job.MarkCancelled(); }
    //         catch (McpToolException e) { Failed(job, e.Error); } // 261211Cl 変更: 失敗の全文を仕事のフォルダー (ローカル) にも書く
    //         catch (NumericFailureException e) { Failed(job, new McpError("NUMERIC_FAILURE", e.Message, Retryable: false)); }
    //         catch (Exception e)
    //         {
    //             Console.Error.WriteLine($"[recipro-mcp] job {job.Id} ({tool}): {e}");
    //             Failed(job, new McpError("INTERNAL_ERROR", $"{e.GetType().Name}: {e.Message}"));
    //         }
    //     }, CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default);
    //     return job;
    // }
    // 261212Ch 変更。上のプロセス内キューを独立ワーカーに移した。
    // public static McpJob Start(string tool, ResolvedCrystal crystal, Func<McpJob, CancellationToken, Output> work, JsonNode arguments = null) // 261220Cl 変更前 (2 行)
    //     => JobWorker.Start(tool, crystal, work, arguments);
    // public static McpJob Start(string tool, ResolvedCrystal crystal, Func<McpJob, CancellationToken, Output> work, JsonNode arguments = null, string macroSha = null) // 261220Cl 変更 変更前
    public static McpJob Start(string tool, ResolvedCrystal crystal, Func<McpJob, CancellationToken, Output> work, JsonNode arguments = null, string macroSha = null, CancellationToken requestToken = default, string imageSha = null) // 261220Ch。270101Cl imageSha を追加
        // => JobWorker.Start(tool, crystal, work, arguments, macroSha); 変更前
        => JobWorker.Start(tool, crystal, work, arguments, macroSha, requestToken, imageSha); // 261220Ch

    /// <summary>261211Cl 追加: 失敗を記録する。全文 (field・expected・suggestion も) を仕事のフォルダーの error.json に書く (私有の結果では外へ返さない文面を、利用者がローカルで読めるように)</summary>
    // static void Failed(McpJob job, McpError e) // 261212Ch 変更前
    internal static void Failed(McpJob job, McpError e)
    {
        try
        {
            Directory.CreateDirectory(job.Directory);
            // File.WriteAllText(Path.Combine(job.Directory, "error.json"), new JsonObject // 261212Ch 変更前
            ResultStore.Replace(Path.Combine(job.Directory, "error.json"), System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(new JsonObject // 261212Ch: 失敗の確定も原子的に
            {
                ["job_id"] = job.Id, ["tool"] = job.Tool, ["code"] = e.Code, ["message"] = e.Message, ["field"] = e.Field, ["expected"] = e.Expected, ["suggestion"] = e.Suggestion, ["retryable"] = e.Retryable, // 261220Cl 変更: retryable も
            // }.ToJsonString(new System.Text.Json.JsonSerializerOptions { WriteIndented = true, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping })); // 261212Ch 変更前
            }, new System.Text.Json.JsonSerializerOptions { WriteIndented = true, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping }));
        }
        catch (Exception x) { Console.Error.WriteLine($"[recipro-mcp] job {job.Id}: error.json not written ({x.GetType().Name})"); }
        job.Fail(e);
    }

    /// <summary>261211Cl 追加: 計算を始めたときの応答。由来が user で strict なら、仕事の ID と状態だけ (計算の条件・寸法の数も返さない)</summary>
    internal static CallToolResult Started(McpJob job, JsonObject o, string text) =>
        job.Origin == "user" && ResultStore.ReturnPolicy == "strict"
            ? McpTools.Ok(new JsonObject { ["job_id"] = job.Id, ["state"] = job.State }, $"Started job {job.Id}. Call job_status, which waits for the end, then job_result.")
            : McpTools.Ok(o, text);

    // 261212Ch 変更前: public static void CancelAll() { foreach (var j in jobs.Values) j.RequestCancel(); }

    /// <summary>261211Cl 追加: 1 つの仕事が使う並列の本数の上限 (設計 §4 の初期案 max(1, min(4, 論理 CPU 数 / 2)))。
    /// 環境変数 RECIPRO_MCP_THREADS (正の整数) で変えられる。作者は複数の計算を並行して走らせるので、既定は控えめにする。
    /// 効かない段もある (270101Cl 追記): CBED の円盤の組み立て、fit_ebsd_orientation の方位の探索と当てはめ。優先度 Idle のまま全部の CPU を使う</summary>
    // public static int ThreadCap => int.TryParse(Environment.GetEnvironmentVariable("RECIPRO_MCP_THREADS"), out var n) && n > 0 ? n // 261211Cl 変更前 (codex2 査読 #8: 513 で STEM の PLINQ が落ちる)
    //     : Math.Max(1, Math.Min(4, Environment.ProcessorCount / 2));
    public static int ThreadCap => int.TryParse(Environment.GetEnvironmentVariable("RECIPRO_MCP_THREADS"), out var n) && n > 0 ? Math.Min(n, Environment.ProcessorCount) // 261211Cl 変更: 論理 CPU の数まで
        : Math.Max(1, Math.Min(4, Environment.ProcessorCount / 2));

    /// <summary>261211Cl 追加: BackgroundWorker で走る核の計算 (CBED・STEM) を始めて、仕事の糸で終わるまで待つ。取消は cancel を呼び、核が止まるのを待ってから
    /// OperationCanceledException を投げる (止まる前に戻ると、次の仕事と核の計算が重なる)。核の例外はそのまま投げ直す (NumericFailureException を失敗の符号に写すため)。
    /// 仕事の糸には SynchronizationContext が無いので、完了の通知はスレッドプールで来る</summary>
    internal static void RunWorker(Action<RunWorkerCompletedEventHandler> add, Action<RunWorkerCompletedEventHandler> remove, Action start, Action cancel, CancellationToken ct)
    {
        using var done = new ManualResetEventSlim();
        RunWorkerCompletedEventArgs result = null;
        void Completed(object s, RunWorkerCompletedEventArgs e) { result = e; done.Set(); }
        ct.ThrowIfCancellationRequested();
        add(Completed);
        try
        {
            start();
            using (ct.Register(cancel)) done.Wait();
        }
        finally { remove(Completed); }
        if (result.Error != null) System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(result.Error).Throw();
        if (result.Cancelled || ct.IsCancellationRequested) throw new OperationCanceledException(ct);
    }

    static McpJob Get(McpArgs args, int wait = 5000) // 261220Cl 変更: wait = 記録が使用中のときに待つ上限 (ミリ秒)
    {
        var id = args.String("job_id", 1, 64, required: true);
        // return jobs.TryGetValue(id, out var j) ? j : throw ...; // 261212Ch 変更前
        return McpJob.Read(id, wait: wait);
    }

    const string JobIdSchema = """
        {
          "type": "object",
          "properties": { "job_id": { "type": "string", "minLength": 1, "maxLength": 64 } },
          "required": ["job_id"],
          "additionalProperties": false
        }
        """;

    public static readonly McpToolEntry JobStatusTool = new(
        McpTools.MakeTool("job_status", "Job status",
            // "Progress of a calculation started by a simulate_* tool: state (queued, running, cancelling, succeeded, failed, cancelled), stage, completed/total (total is null when unknown), elapsed_s, and error when it failed.", // 261212Cl 変更前
            // "Progress of a calculation started by a simulate_* tool: state (queued, running, cancelling, succeeded, failed, cancelled), stage, completed/total (total is null when unknown), elapsed_s, and error when it failed. " + // 261220Cl 変更前
            "Progress of a job started by a simulate_* tool, fit_ebsd_orientation or run_saved_macro: state (queued, running, cancelling, succeeded, failed, cancelled), stage, completed/total (total is null when unknown), elapsed_s, and error when it failed. " + // 270101Cl 変更: fit_ebsd_orientation を足した
            "Waits until the job ends, but no longer than wait_s (10 s by default), so there is no need to sleep between calls; wait_s = 0 answers at once. " + // 261220Cl 追加
            "For a queued job, waiting_for lists jobs in the same queue that appear to be running or finishing, including those stopping after cancellation. It may be empty.", // 261212Ch
            // JobIdSchema, readOnly: true, idempotent: true), // 261220Cl 変更前
            """
            {
              "type": "object",
              "properties": {
                "job_id": { "type": "string", "minLength": 1, "maxLength": 64 },
                "wait_s": { "type": "number", "minimum": 0, "maximum": 50, "default": 10, "description": "Longest time to wait for the end of the job, in seconds. Use a larger value for long calculations. Many clients end a tool call after 60 s, so the limit is 50." }
              },
              "required": ["job_id"],
              "additionalProperties": false
            }
            """, readOnly: true, idempotent: true), // 261220Cl 変更
        // (args, ct) => // 261220Cl 変更前
        async (args, ct) => // 261220Cl 変更
        {
            // 261220Cl 追加: 待つ手段が無いと、AI は自分で sleep して何度も問い合わせる (試用で確かめた)。待っても他の呼び出しは止まらない
            var wait = args.Number("wait_s", 0, 50, 10);
            var clock = Stopwatch.StartNew(); // 記録が使用中で待つ時間も wait_s に含める (codex2 a46 #7)
            // int patience() => (int)Math.Clamp(wait * 1000 - clock.ElapsedMilliseconds, 500, 5000); // 261230Cl 変更前
            int patience() => (int)Math.Clamp(wait * 1000 - clock.ElapsedMilliseconds, wait == 0 ? 50 : 500, 5000); // 261230Cl 変更: wait_s = 0 では、使用中の記録をほとんど待たない (マニュアルの約束)。計算の側が 0.25 秒ごとに書く数ミリ秒に重なっただけで JOB_BUSY を返さないよう、50 ミリ秒だけ待つ
            var j = Get(args, patience());
            for (; j.State is "queued" or "running" or "cancelling" && clock.Elapsed.TotalSeconds < wait && !McpHost.InputEnded; j = Get(args, patience()))
                await Task.Delay(Math.Clamp((int)(wait * 1000 - clock.ElapsedMilliseconds), 1, 300), ct).ConfigureAwait(false);
            // var s = j.StatusJson(); // 261211Cl 変更前 (3 行。本文は j.Error.Message をそのまま足していた → strict の私有でも核の文面 (結晶の名前など) が出た)
            // return ValueTask.FromResult(McpTools.Ok(s, $"Job {j.Id} ({j.Tool}): {s["state"]}, {s["stage"]} {s["completed"]}/{s["total"]?.ToString() ?? "?"}, {s["elapsed_s"]} s."
            //     + (j.Error != null ? $" Error {j.Error.Code}: {j.Error.Message}" : "")));
            var s = j.StatusJson(ResultStore.ReturnPolicy); // 261211Cl 変更: 本文も構造化の応答 (私有の形に直した後) から作る
            var progress = s.ContainsKey("completed") ? $" {s["completed"]}/{s["total"]?.ToString() ?? "?"}" : "";
            // 261212Cl 追加: 待っている仕事には、同じ列で先に走っている仕事を返す (忘れた長い計算に気づけるように)
            var waiting = "";
            if (j.State == "queued")
            {
                var before = Find(true, int.MaxValue, out _, wait: 50).Where(x => x.Id != j.Id && x.State != "queued" && x.Stage != "queued" && JobWorker.Lane(x.Tool) == JobWorker.Lane(j.Tool)).ToList(); // 261212Ch: 待機中の取消は stage が queued
                s["waiting_for"] = new JsonArray([.. before.Select(x => (JsonNode)new JsonObject { ["job_id"] = x.Id, ["tool"] = x.Tool, ["state"] = x.State, ["elapsed_s"] = x.ElapsedSeconds })]);
                if (before.Count > 0) waiting = " Waiting for " + string.Join(", ", before.Select(x => $"{x.Id} ({x.Tool}, {x.State} for {x.ElapsedSeconds} s)")) + ".";
            }
            // return ValueTask.FromResult(McpTools.Ok(s, $"Job {j.Id} ({j.Tool}): {s["state"]}, {s["stage"]}{progress}, {s["elapsed_s"]} s." + waiting // 261220Cl 変更前 (2 行)
            //     + (s["error"] is JsonObject e ? $" Error {e["code"]}: {e["message"]}" : "")));
            return McpTools.Ok(s, $"Job {j.Id} ({j.Tool}): {s["state"]}, {s["stage"]}{progress}, {s["elapsed_s"]} s." + waiting
                + (s["error"] is JsonObject e ? $" Error {e["code"]}: {e["message"]}" : "")
                + (j.State == "succeeded" ? " Call job_result." : "")); // 261220Cl 変更
        },
        // ["job_id"]); // 261220Cl 変更前
        ["job_id", "wait_s"]); // 261220Cl 変更

    /// <summary>261212Cl 追加: 保存先の仕事を新しい順に max 件まで読む。activeOnly なら待ち・実行中・取消中だけ。読めない記録は数だけ返す</summary>
    // static List<McpJob> Find(bool activeOnly, int max, out int unreadable) // 261212Ch 変更前
    /// <param name="wait">261220Cl 追加: 1 件が使用中のときに待つ上限 (ミリ秒)</param><param name="busy">261220Cl 追加: 使用中で読めなかったジョブの ID を足す先</param>
    internal static List<McpJob> Find(bool activeOnly, int max, out int unreadable, int offset = 0, int wait = 500, List<string> busy = null) // 261212Ch // 261220Cl 変更: 旧 private
    {
        var found = new List<McpJob>();
        unreadable = 0;
        var root = new DirectoryInfo(Path.GetDirectoryName(ResultStore.JobDirectory("x")));
        if (!root.Exists) return found;
        foreach (var d in root.EnumerateDirectories("job_*").OrderByDescending(d => d.CreationTimeUtc).ThenBy(d => d.Name, StringComparer.Ordinal)) // 261212Ch: 同時刻でもページ間の順序を固定
        {
            if (found.Count >= max) break;
            // 成功と失敗は印のファイルで分かるので、中身を読まずに飛ばす
            if (activeOnly && (File.Exists(Path.Combine(d.FullName, "manifest.json")) || File.Exists(Path.Combine(d.FullName, "error.json")))) continue;
            try
            {
                // var j = McpJob.Read(d.Name); // 261220Cl 変更前
                var j = McpJob.Read(d.Name, wait: wait); // 261220Cl 変更: 1 件が使用中でも、一覧の全体を待たせない (読めない記録として数える)
                if (activeOnly && j.State is not ("queued" or "running" or "cancelling")) continue;
                if (offset > 0) { offset--; continue; } // 261212Ch: 条件に合う仕事だけ数える
                found.Add(j);
            }
            catch (McpToolException e) when (e.Error.Code is "UNKNOWN_JOB_ID" or "INVALID_ARGUMENT") { } // 始まる途中の仕事・記録を残す前の版の失敗のフォルダー・仕事でないフォルダーは数えない
            catch (McpToolException e) when (e.Error.Code == "JOB_BUSY") { unreadable++; busy?.Add(d.Name); } // 261220Cl 追加
            // catch (Exception) { unreadable++; } // 1 件が開けなくても、残りは返す // 261230Cl 変更前
            catch (Exception e) // 1 件が開けなくても、残りは返す
            {
                unreadable++;
                if (e is not McpToolException) busy?.Add(d.Name); // 261230Cl 追加: 記録の鍵を開けないときも、動いているかもしれないので上限の数に入れる。中身の壊れた記録 (RESULT_INVALID) は、入れると枠を永久にふさぐので数えない
            }
        }
        return found;
    }

    /// <summary>261212Cl 追加: 仕事の一覧。job_id を控えていなくても、以前の接続の計算を探して結果の取得・取消ができる。
    /// 利用者の結晶の仕事は、既定 (by_origin) では AI が渡した引数まで、strict では ID・状態・時刻だけ</summary>
    public static readonly McpToolEntry JobListTool = new(
        McpTools.MakeTool("job_list", "List jobs",
            "Calculations kept on this computer, newest first, including those started in earlier sessions: job_id, tool, state, submitted time, elapsed_s, crystal ID, public crystal name and arguments when allowed by return_policy and available. " + // 261212Ch
            "Use it when a job_id is lost, or with state = active to see what is running or queued. Continue with job_status, job_result or job_cancel.",
            """
            {
              "type": "object",
              "properties": {
                "state": { "type": "string", "enum": ["all", "active"], "default": "all", "description": "active: only queued, running or cancelling jobs." },
                "offset": { "type": "integer", "minimum": 0, "default": 0, "description": "Skip this many matching jobs, newest first." },
                "limit": { "type": "integer", "minimum": 1, "maximum": 100, "default": 20 }
              },
              "additionalProperties": false
            }
            """, readOnly: true, idempotent: true),
        (args, ct) =>
        {
            var state = args.String("state", 1, 16, "all");
            if (state is not ("all" or "active")) throw new McpToolException(new McpError("INVALID_ARGUMENT", "Argument 'state' is invalid.", "/state", Expected: "all or active"));
            var offset = args.Int("offset", 0, int.MaxValue, 0); // 261212Ch
            var limit = args.Int("limit", 1, 100, 20);
            var policy = ResultStore.ReturnPolicy;
            var found = Find(state == "active", limit + 1, out var unreadable, offset); // 1 件多く読んで、続きの有無を知る
            var list = found.Take(limit).Select(j =>
            {
                var o = new JsonObject
                {
                    ["job_id"] = j.Id, ["tool"] = j.Tool, ["state"] = j.State, ["submitted"] = j.Submitted.ToLocalTime().ToString("yyyy-MM-ddTHH:mm:sszzz", System.Globalization.CultureInfo.InvariantCulture),
                    // ["elapsed_s"] = j.ElapsedSeconds, ["crystal_id"] = j.Arguments?["crystal_id"]?.DeepClone(), ["origin"] = j.Origin, // 261220Cl 変更前
                    ["elapsed_s"] = j.ElapsedSeconds, ["origin"] = j.Origin,
                };
                if (j.Origin == "macro") // 261220Cl 追加: マクロの仕事は名前だけ (引数の値は返さない)
                {
                    if (policy != "strict") o["macro"] = j.Arguments?["name"]?.DeepClone();
                    if (j.Error != null) o["error_code"] = j.Error.Code;
                    return o;
                }
                o["crystal_id"] = j.Arguments?["crystal_id"]?.DeepClone(); // 261220Cl 移動
                if (j.Origin == "public" && j.CrystalName != null) o["crystal"] = j.CrystalName; // 261212Ch
                if (j.Origin == "public" || policy != "strict")
                    o["arguments"] = j.Arguments == null ? null : new JsonObject([.. j.Arguments.Where(kv => kv.Key != "crystal_id").Select(kv => KeyValuePair.Create(kv.Key, kv.Value?.DeepClone()))]);
                if (j.Error != null) o["error_code"] = j.Error.Code;
                return o;
            }).ToList();
            var r = new JsonObject { ["jobs"] = new JsonArray([.. list]), ["more"] = found.Count > limit };
            if (unreadable > 0) r["unreadable"] = unreadable;
            return ValueTask.FromResult(McpTools.Ok(r, (list.Count == 0 ? (offset > 0 ? "No more matching jobs." : state == "active" ? "No calculation is queued or running." : "No jobs are kept.")
                : string.Join("\n", list.Select(o => $"{o["job_id"]}: {o["tool"]}, {o["state"]}, {o["submitted"]}, {o["elapsed_s"]} s, {o["crystal"] ?? o["crystal_id"] ?? o["macro"]}{(o["arguments"] is JsonObject a && a.Count > 0 ? " " + a.ToJsonString() : "")}")))
                + (found.Count > limit ? $"\nOlder jobs are not shown. Use offset = {offset + limit} with the same state to see the next page." : "") + (unreadable > 0 ? $"\n{unreadable} job record(s) could not be read." : "")));
        },
        ["state", "offset", "limit"]); // 261212Ch

    public static readonly McpToolEntry JobCancelTool = new(
        McpTools.MakeTool("job_cancel", "Cancel a job",
            "Cancel a calculation. Repeatable. state cancelling means the request was accepted; cancelled means it has stopped. A cancelled job never returns results. A cancelled macro is stopped where it is: files that it has already changed stay changed.",
            JobIdSchema, readOnly: false, idempotent: true),
        (args, ct) =>
        {
            var j = Get(args);
            // j.RequestCancel(); // 261212Ch 変更前
            j = JobWorker.Locked(j.Id, () =>
            {
                var latest = Get(args);
                // if (latest.State is "running" or "queued") // 261220Cl 変更前
                if (latest.State is "running" or "queued" && !(latest.Origin == "macro" && SavedMacroTools.Finished(latest))) // 261220Cl 変更: し終えたマクロは取り消せない (結果の記録だけが残っている)
                {
                    ct.ThrowIfCancellationRequested(); // 261220Ch: ロック待ちの間に取り消された要求は反映しない。
                    File.WriteAllBytes(latest.CancelFile, []);
                    latest.RequestCancel();
                }
                return latest;
            }, 5000); // 261220Cl 変更: 待つ上限
            // return ValueTask.FromResult(McpTools.Ok(new JsonObject { ["job_id"] = j.Id, ["state"] = j.State }, $"Job {j.Id}: {j.State}.")); // 261220Cl 変更前
            return ValueTask.FromResult(McpTools.Ok(new JsonObject { ["job_id"] = j.Id, ["state"] = j.State }, $"Job {j.Id}: {j.State}." +
                (j.State is "running" or "queued" ? " The macro had already finished, so it was not cancelled; its result follows shortly." : ""))); // 261220Cl 変更
        },
        ["job_id"]);

    public static readonly McpToolEntry JobResultTool = new(
        McpTools.MakeTool("job_result", "Job result",
            "Results of a finished calculation: summary, artifacts (figures as PNG, tables as CSV, manifest.json with every condition), and the table page by page (offset/limit). " +
            "Figures come as image content. Results computed from user files return only a summary unless the user changed the server setting. Pass notes[] on to the user.",
            """
            {
              "type": "object",
              "properties": {
                "job_id": { "type": "string", "minLength": 1, "maxLength": 64 },
                "artifact_id": { "type": "string", "minLength": 1, "maxLength": 64, "description": "Return the content of only this artifact: a figure as an image, or the table. Other files (NumPy arrays, manifest.json) are listed with their paths, not returned." },
                "offset": { "type": "integer", "minimum": 0, "default": 0, "description": "First table row." },
                "limit": { "type": "integer", "minimum": 1, "maximum": 1000, "default": 200, "description": "Number of table rows." }
              },
              "required": ["job_id"],
              "additionalProperties": false
            }
            """, readOnly: true, idempotent: true),
        (args, ct) => ValueTask.FromResult(ReadForClient(Get(args), args.String("artifact_id", 1, 64), args.Int("offset", 0, int.MaxValue, 0), args.Int("limit", 1, 1000, 200))),
        ["job_id", "artifact_id", "offset", "limit"]);

    // /// <summary>261211Cl 追加: 失敗の文面。由来が user で return_policy が strict なら符号だけ (核の文面に反射や原子の名前が入る)</summary> // 261211Cl 変更前 (PublicError へ)
    // internal static string ErrorMessageFor(McpJob j, McpError e) =>
    //     j.Origin == "user" && ResultStore.ReturnPolicy == "strict" ? $"The calculation failed ({e.Code}); details stay on this computer." : e.Message;

    /// <summary>261211Cl 追加 (codex2 査読 r_import): 外へ返す失敗。由来が user で全部を返す設定でなければ、符号と定型の文だけ
    /// (核の文面には結晶の名前・反射の指数・基底の本数が入り、field・expected・suggestion も結晶から決まることがある)。全文は仕事のフォルダーの error.json</summary>
    internal static McpError PublicError(McpJob j, McpError e, string policy) =>
        e == null || j.Origin != "user" || policy == "all" ? e
        : new McpError(e.Code, $"The calculation failed ({e.Code}). It was computed from a user file, so by the user's setting the details stay on this computer" +
            (File.Exists(Path.Combine(j.Directory, "error.json")) ? $" ({ResultStore.HomeLabel}\\jobs\\{j.Id}\\error.json)." : "."), Retryable: e.Retryable); // 261220Cl 変更: 無いファイルを案内しない

    /// <summary>261211Cl 追加 (利用者の CIF): 由来が user で全部を返さないときに返す要約の欄 (計算の条件・寸法・点数。AI が渡した値か、結晶の中身を含まない量)</summary>
    // 261211Cl 追記 (codex2 査読 r_import): strict は下の strictSummaryKeys だけ
    static readonly string[] privateSummaryKeys =
    [
        "crystal_id", "model", "preset", "zone_input", "zone_used", "up_hkl_used", "voltage_kv", "convergence_mrad", "angular_step_mrad", "detector_mrad",
        "beams_requested", "beams_used", "thickness_points", "thickness_nm_first", "thickness_nm_last", "incident_directions", "disk_pixels_across",
        "image_pixels", "pixel_nm", "field_nm", "reflections", "elapsed_s",
        // 261218Cl 追加 (codex2 a3 §F-4): simulate_stem の計算の条件 (入力と、入力から決まる値。static_lattice は ADP_MISSING と同じ事実)
        "detector", "detector_label", "detector_relation_to_probe", "defocus_nm", "defocus_points", "cs_mm", "cc_mm", "energy_spread_ev_fwhm", "chromatic_delta_nm",
        "source_fwhm_nm", "static_lattice", "representative",
        // "method", "holz_layers", // 261219Cl 変更前
        // 261220Cl 追加: simulate_ebsd の条件 (どれも入力か、入力だけから決まる幾何)。方位の行列・晶帯軸・後方散乱の割合・エネルギーと深さの格子は返さない
        "sample_tilt_deg", "detector_geometry", "pattern_center", "shadowed_fraction", "master_grid", "incident_electrons", "orientation_count",
        // 261220Cl 追加 (codex2 a32 §3-6): 入力か、入力だけから決まる条件 (HRTEM の光学・運動学の SAED の範囲・CBED の実際の刻み)
        "g_max_nm_inv", "direction_spacing_mrad", "energy_spread_ev", "beta_mrad", "aperture_mrad", "coherence_model", "thickness_nm", "optics", "wavelength_pm",
        "status", "best_orientation", "pixel_count", "refine_detector", // 270101Cl 追加 (作者の決定): fit_ebsd_orientation は、最もよく合う方位 1 つと RMSE・画素数まで返す
        "method", "method_requested", // 261219Cl 追加: STEM の計算の方法。angular_step_mrad_used は逆格子の間隔の整数分の 1 で、格子の形で決まるので返さない (codex2 a27 §2。261225Cl 変更)
    ];

    /// <summary>261211Cl 追加 (codex2 査読 r_import): strict の私有の結果で返す要約の欄 (ID と経過の秒だけ)</summary>
    static readonly string[] strictSummaryKeys = ["crystal_id", "elapsed_s"];

    /// <summary>261220Cl 追加: 成果物の説明 (<see cref="McpArtifact.Meta"/>) の印。true の図は、artifact_id で名指しされたときだけ返す (simulate_ebsd の方位ごとの図。既定では全方位を並べた図だけ)</summary>
    internal const string OnRequest = "on_request";

    /// <summary>261211Cl 追加: 外へ返すところはここだけ (由来と設定で返す中身を決める。設計 §9.3)。261211Cl: 設定は応答ごとに 1 回だけ読む</summary>
    static CallToolResult ReadForClient(McpJob j, string artifactId, int offset, int limit)
    {
        var policy = ResultStore.ReturnPolicy; // 261211Cl 追加
        if (j.State != "succeeded")
        {
            // var s = j.StatusJson(); // 261211Cl 変更前
            var s = j.StatusJson(policy);
            if (j.State is "failed" && j.Error != null)
                // return McpTools.Error(j.Error with { Message = $"Job {j.Id} failed: {j.Error.Message}" }); // 261211Cl 変更前
                // return McpTools.Error(j.Error with { Message = $"Job {j.Id} failed: {ErrorMessageFor(j, j.Error)}" }); // 261211Cl 変更前 (field・suggestion は元のまま返っていた)
                return McpTools.Error(PublicError(j, j.Error, policy) is var e ? e with { Message = $"Job {j.Id} failed: {e.Message}" } : null); // 261211Cl 変更
            return McpTools.Ok(s, $"Job {j.Id} is {j.State}; no results" + (j.State is "queued" or "running" or "cancelling" ? " yet. Call job_status until it ends." : "."));
        }
        // var full = j.Origin == "public" || ResultStore.ReturnPolicy == "all"; // 261211Cl 変更前
        var full = j.Origin == "public" || policy == "all";
        j.LoadResult(full, artifactId, offset, limit); // 261212Ch 追加
        if (j.Origin == "macro") return SavedMacroTools.Result(j, policy); // 261220Cl 追加: 返してよいものの決まりが違う (出力だけ、マクロの宣言と今の許可による)
        // var o = new JsonObject // 261211Cl 変更前 (私有の結果も要約を全部返していた)
        // {
        //     ["job_id"] = j.Id, ["state"] = j.State, ["disclosure"] = full ? "full" : "summary",
        //     ["origin"] = j.Origin, ["summary"] = j.Summary.DeepClone(), ["result_directory"] = full ? j.Directory : null,
        // };
        // 261211Cl 変更 (利用者の CIF): 私有の結果は要約を白リストの欄だけにする (強度・指数・像の統計は返さない)
        var summary = full ? (JsonObject)j.Summary.DeepClone()
            // : new JsonObject([.. privateSummaryKeys.Where(k => j.Summary.ContainsKey(k)).Select(k => KeyValuePair.Create(k, j.Summary[k]?.DeepClone()))]); // 261211Cl 変更前
            : new JsonObject([.. (policy == "strict" ? strictSummaryKeys : privateSummaryKeys).Where(k => j.Summary.ContainsKey(k) && !(j.Tool == "simulate_stem" && k == "beams_used")).Select(k => KeyValuePair.Create(k, j.Summary[k]?.DeepClone()))]); // 261211Cl 変更。261219Cl 変更 (codex2 a27 §2): STEM の実際の本数は返さない (消滅則と等しい長さの反射の数で決まる。261219 の途中までの仕事では行列の次元)
        var o = new JsonObject
        {
            ["job_id"] = j.Id, ["state"] = j.State, ["disclosure"] = full ? "full" : "summary",
            ["origin"] = j.Origin, ["summary"] = summary, ["result_directory"] = full ? j.Directory : null,
        };
        var images = new List<ContentBlock>();
        if (full)
        {
            var arts = artifactId == null ? j.Artifacts : [.. j.Artifacts.Where(a => a.Id == artifactId)];
            if (artifactId != null && arts.Count == 0)
                return McpTools.Error(new McpError("UNKNOWN_ARTIFACT_ID", $"Job {j.Id} has no artifact '{artifactId}'.", "/artifact_id",
                    Expected: string.Join(", ", j.Artifacts.Select(a => a.Id))));
            o["artifacts"] = new JsonArray([.. j.Artifacts.Select(a => (JsonNode)a.ToJson())]);
            // foreach (var a in arts.Where(a => a.Mime == "image/png")) // 261220Cl 変更前
            foreach (var a in arts.Where(a => a.Mime == "image/png" && (artifactId != null || (bool?)a.Meta?[OnRequest] != true))) // 261220Cl 変更
                // images.Add(ImageContentBlock.FromBytes(File.ReadAllBytes(Path.Combine(j.Directory, a.RelativePath)), "image/png")); // 261212Ch 変更前
                images.Add(ImageContentBlock.FromBytes(j.Image(a), "image/png"));
            if (j.Table != null && (artifactId == null || arts.Any(a => a.Role == "table")))
            {
                // var rows = j.Table.Rows.Skip(offset).Take(limit).ToList(); // 261212Ch 変更前
                var rows = j.Table.Rows; // 読み込み時にページを選んだ
                o["table"] = new JsonObject
                {
                    ["columns"] = new JsonArray([.. j.Table.Columns.Select(c => (JsonNode)new JsonObject { ["name"] = c.Name, ["type"] = c.Type, ["unit"] = c.Unit })]),
                    ["rows"] = new JsonArray([.. rows.Select(r => (JsonNode)new JsonArray([.. r.Select(v => JsonValue.Create(v))]))]),
                    ["offset"] = offset, ["total_rows"] = j.TotalRows,
                };
                if (offset + rows.Count < j.TotalRows) o["next_offset"] = offset + rows.Count;
            }
        }
        // var text = (string)j.Summary["text"] ?? $"Job {j.Id} succeeded."; // 261211Cl 変更前
        // if (!full) text += " The detailed results stay on this computer (computed from user files).";
        // return McpTools.Ok(o, text, j.Notes, images);
        // 261211Cl 変更: 私有の結果は要約の文 (強度・指数を含む) を返さず、置き場所を案内する
        var text = full ? (string)j.Summary["text"] ?? $"Job {j.Id} succeeded."
            : $"Job {j.Id} ({j.Tool}) succeeded. It was computed from a user file, so by the user's setting the images, tables and intensities stay on this computer, " +
              $"in the ReciPro MCP results folder ({ResultStore.HomeLabel}\\jobs\\{j.Id})." +
              (j.Tool is "simulate_saed" or "simulate_stem" or "simulate_hrtem" or "simulate_cbed" ? " show_result opens it in ReciPro for the user." : "") + Disclosure.SettingHint; // 261220Cl 追加: 見る手段と、設定を変えられるのは利用者だけであること
        // return McpTools.Ok(o, text, Disclosure.PrivateNotes(j.Notes, j.Origin), images); // 261211Cl 変更前
        // return McpTools.Ok(o, text, Disclosure.PrivateNotes(j.Notes, j.Origin, policy), images); // 261220Cl 変更前
        // 261220Ch: 明示されたページだけ、テキストのみのクライアントにも返す。非公開の表には触れない。
        if (full && artifactId != null && o["table"] is JsonObject page)
            text += "\ntable: " + page.ToJsonString() + (o["next_offset"] is { } next ? $"\nnext_offset: {next}" : "");
        return McpTools.Ok(o, text, Disclosure.PrivateNotes(j.Notes, j.Origin, policy), images, message: !summary.ContainsKey("text") && o["table"] == null); // 261220Cl 変更: 全部返すときの文は summary.text にある
    }
}
