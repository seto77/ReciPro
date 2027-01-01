using ModelContextProtocol.Protocol;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel; // 261211Cl 追加: RunWorkerCompletedEventArgs
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace ReciPro.Mcp;

// 261218Cl 変更: 作者のスタイル (意味の近い型は 1 つのファイルに) に合わせ、McpJobs.cs の McpJob (状態・進捗・取消・成功・失敗) と
// JobRecord.cs の McpJob (保存と読み直し) をこのファイルにまとめた。本文は変えていない
/// <summary>261211Cl 追加: 計算の仕事 1 つ。状態は queued → running → succeeded / failed / cancelled (取消の受付中は cancelling)</summary>
internal sealed partial class McpJob
{
    public required string Id { get; init; }
    public required string Tool { get; init; }
    /// <summary>入力の由来。1 つでも user なら user (設計 §9.3)。結果を作るときに固定する</summary>
    public required string Origin { get; init; }
    public string Directory => ResultStore.JobDirectory(Id);
    public readonly CancellationTokenSource Cts = new();
    public readonly Stopwatch Watch = new();

    readonly Lock gate = new();
    public string State { get; private set; } = "queued";
    public string Stage { get; private set; } = "queued";
    public int Completed { get; private set; }
    public int? Total { get; private set; }
    public McpError Error { get; private set; }

    // 成功したときだけ入る (取消・失敗の仕事は前の成功の結果を返さない。仕事ごとに別のフォルダー)
    public JsonObject Summary { get; private set; }
    public IReadOnlyList<McpArtifact> Artifacts { get; private set; } = [];
    public McpTable Table { get; private set; }
    public IReadOnlyList<McpNote> Notes { get; private set; } = [];

    /// <summary>261212Cl 追加: 経過の秒。保存先から読んだ仕事では記録された値</summary>
    internal double ElapsedSeconds => Elapsed ?? Math.Round(Watch.Elapsed.TotalSeconds, 2);

    public void Progress(string stage, int completed, int? total) { lock (gate) (Stage, Completed, Total) = (stage, completed, total); }
    public void MarkRunning() { lock (gate) { if (State == "queued") State = "running"; } Watch.Start(); }
    // public void Succeed(JsonObject summary, IReadOnlyList<McpArtifact> artifacts, McpTable table, IReadOnlyList<McpNote> notes) // 261211Cl 変更前 (codex2 査読 #5)
    // { lock (gate) (Summary, Artifacts, Table, Notes, State, Stage) = (summary, artifacts, table, notes, "succeeded", "done"); Watch.Stop(); }
    /// <summary>261211Cl 追加 (codex2 査読 #5): 成功の確定。取消の受付 (RequestCancel) と同じ鍵の中で、まだ running のときだけ commit (manifest を正式の名で書く) を呼んで成功にする。
    /// 取消が先に来ていれば何も公開せず false (取消済みの仕事のフォルダーに成功の manifest を残さない)</summary>
    public bool TrySucceed(JsonObject summary, IReadOnlyList<McpArtifact> artifacts, McpTable table, IReadOnlyList<McpNote> notes, Action commit)
    {
        lock (gate)
        {
            if (State != "running" || Cts.IsCancellationRequested) return false;
            commit?.Invoke();
            (Summary, Artifacts, Table, Notes, State, Stage) = (summary, artifacts, table, notes, "succeeded", "done");
            if (Total is int total) Completed = total; // 261220Cl 追加: 最後の段階を 0/1 と知らせて終わる計算 (EBSD) でも、済んだ仕事は満了にする
        }
        Watch.Stop();
        return true;
    }
    public void Fail(McpError e) { lock (gate) (Error, State, Stage) = (e, "failed", "failed"); Watch.Stop(); }
    public void MarkCancelled() { lock (gate) (State, Stage) = ("cancelled", "cancelled"); Watch.Stop(); }
    public void RequestCancel()
    {
        // lock (gate) { if (State is "queued" or "running") State = "cancelling"; } // 261211Cl 変更前 (codex2 査読 #5)
        // Cts.Cancel();
        lock (gate) // 261211Cl 変更: 確定 (TrySucceed) と同じ鍵の中で取消を受ける。確定した後の取消は何もしない
        {
            if (State is not ("queued" or "running")) return;
            State = "cancelling";
            Cts.Cancel();
        }
    }

    // public JsonObject StatusJson() // 261211Cl 変更前
    /// <summary>261211Cl 変更 (codex2 査読 r_import): policy は応答ごとに 1 回読んだ return_policy。私有の失敗は McpJobs.PublicError の形で、strict の私有は進捗の数も返さない</summary>
    public JsonObject StatusJson(string policy)
    {
        lock (gate)
        {
            // var o = new JsonObject // 261211Cl 変更前 (4 行)
            // {
            //     ["job_id"] = Id, ["tool"] = Tool, ["state"] = State, ["stage"] = Stage,
            //     ["completed"] = Completed, ["total"] = Total, ["elapsed_s"] = Math.Round(Watch.Elapsed.TotalSeconds, 2),
            // };
            var o = new JsonObject { ["job_id"] = Id, ["tool"] = Tool, ["state"] = State, ["stage"] = Stage };
            if (!(Origin == "user" && policy == "strict")) (o["completed"], o["total"]) = (Completed, Total);
            else o["stage"] = State; // 261212Ch 追加。段階名にも厚さの通し番号を含むことがある。
            // o["elapsed_s"] = Elapsed ?? Math.Round(Watch.Elapsed.TotalSeconds, 2); // 261212Ch 変更前は Watch のみ // 261212Cl 変更前
            o["elapsed_s"] = ElapsedSeconds; // 261212Cl
            // if (Error != null) o["error"] = new JsonObject { ["code"] = Error.Code, ["message"] = Error.Message, ["field"] = Error.Field, ["retryable"] = Error.Retryable }; // 261211Cl 変更前
            // if (Error != null) o["error"] = new JsonObject { ["code"] = Error.Code, ["message"] = McpJobs.ErrorMessageFor(this, Error), ["field"] = Error.Field, ["retryable"] = Error.Retryable }; // 261211Cl 変更前
            if (McpJobs.PublicError(this, Error, policy) is { } e)
                o["error"] = new JsonObject { ["code"] = e.Code, ["message"] = e.Message, ["field"] = e.Field, ["retryable"] = e.Retryable };
            return o;
        }
    }

    #region 保存と読み直し (261218Cl: 旧 JobRecord.cs)
    // 261212Ch 追加。仕事の状態はワーカーだけが書き換える。取消要求は別のファイルに置く。
    // 結果は manifest から読み、私有の結果を外に返す判断は従来通り ReadForClient に集める。
    // 261212Ch 追加
    internal string CancelFile => Path.Combine(Directory, "cancel");
    internal int TotalRows;
    double? Elapsed;
    JsonObject manifest;
    /// <summary>261220Cl 追加: 保存した記録 (成功した仕事だけ。Read の検査を通ったもの)</summary>
    internal JsonObject Manifest => manifest;

    /// <summary>261212Cl 追加 (job_list): AI が渡した引数 (crystal_id を含む)</summary>
    internal JsonObject Arguments { get; init; }
    /// <summary>261212Cl 追加 (job_list): 公開の結晶の名前。利用者の結晶では記録しない</summary>
    internal string CrystalName { get; init; }
    /// <summary>261212Cl 追加 (job_list): 受け付けた時刻 (UTC)</summary>
    internal DateTime Submitted { get; private init; }

    // 261212Ch 追加
    sealed record Snapshot(string Id, string Tool, string Origin, int Pid, long Start, string State, string Stage,
        // int Completed, int? Total, double Seconds, McpError Error); // 261212Cl 変更前
        int Completed, int? Total, double Seconds, McpError Error, JsonNode Arguments = null, string CrystalName = null); // 261212Cl

    // 261212Ch 追加
    internal void SaveStatus(Process worker) => JobWorker.Locked(Id, () =>
    {
        lock (gate)
        {
            var s = new Snapshot(Id, Tool, Origin, worker.Id, worker.StartTime.ToUniversalTime().Ticks,
                State, Stage, Completed, Total, Math.Round(Watch.Elapsed.TotalSeconds, 2), Error, Arguments, CrystalName); // 261212Cl 2 つ追加
            var path = Path.Combine(Directory, "job.json");
            // File.WriteAllBytes(path + ".partial", JsonSerializer.SerializeToUtf8Bytes(s)); // 261212Cl 変更前 (2 行)
            // File.Move(path + ".partial", path, true);
            // 261212Ch: 最終状態だけ再試行する。途中の進捗を保存できなくても計算を続ける。
            var progress = State is "running" or "cancelling";
            try { ResultStore.Replace(path, JsonSerializer.SerializeToUtf8Bytes(s), retry: State is "succeeded" or "failed" or "cancelled"); }
            catch (Exception e) when (progress && e is IOException or UnauthorizedAccessException) { }
        }
        return true;
    });

    // 261212Ch 追加
    // static McpToolException Broken() => new(new McpError("RESULT_INVALID", "The saved job is incomplete or inconsistent. Run the calculation again.", "/job_id")); // 261220Cl 変更前
    static McpToolException Broken() => new(new McpError("RESULT_INVALID", "The saved job is incomplete or inconsistent.", "/job_id", // 261220Cl 変更: マクロをもう一度走らせる案内にしない
        Suggestion: "Run a calculation again. If the job was a macro, it may already have changed files: ask the user before running it again."));

    // 261212Ch 追加。worker は起動した当人だけ。PID 再利用は開始時刻で区別する。
    // internal static McpJob Read(string id, Process worker = null) // 261220Cl 変更前
    /// <param name="wait">261220Cl 追加: ほかのプロセスが記録を使っているときに待つ上限 (ミリ秒)</param>
    internal static McpJob Read(string id, Process worker = null, int wait = 5000)
    {
        if (!Regex.IsMatch(id, @"\Ajob_[a-f0-9]{12}\z", RegexOptions.CultureInvariant))
            throw new McpToolException(new McpError("INVALID_ARGUMENT", "Expected job_ followed by 12 lowercase hexadecimal digits.", "/job_id"));
        // return JobWorker.Locked(id, () => ReadLocked(id, worker)); // 261220Cl 変更前
        return JobWorker.Locked(id, () => ReadLocked(id, worker), worker == null ? wait : Timeout.Infinite); // 261220Cl 変更
    }

    // 261212Ch 追加。同じ区間で状態と manifest を読み、成功確定中に両者が食い違わないようにする。
    static McpJob ReadLocked(string id, Process worker)
    {
        var dir = ResultStore.JobDirectory(id);
        var path = Path.Combine(dir, "job.json");
        var result = Path.Combine(dir, "manifest.json");
        try
        {
            Snapshot s = null;
            if (File.Exists(path))
            {
                using var fs = File.Open(path, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete);
                s = JsonSerializer.Deserialize<Snapshot>(fs) ?? throw Broken();
            }
            JsonObject m = null;
            if (worker == null && File.Exists(result))
            {
                m = JsonNode.Parse(File.ReadAllText(result)).AsObject();
                var origin = (string)m["provenance"]?["origin"];
                var cid = (string)m["inputs"]?["crystal_id"];
                // if ((string)m["job_id"] != id || (string)m["state"] != "succeeded" || cid == null || // 261220Cl 変更前
                if ((string)m["job_id"] != id || (string)m["state"] != "succeeded" || (cid == null) != (origin == "macro") || // 261220Cl 変更: マクロの仕事は結晶を持たない
                    origin != "macro" && (origin == "public" ? !(cid.StartsWith("builtin:", StringComparison.Ordinal) || cid.StartsWith("amcsd:", StringComparison.Ordinal))
                                        // : origin != "user" || !cid.StartsWith("user:", StringComparison.Ordinal))) throw Broken(); // 270101Cl 変更前
                                        : origin != "user" || !cid.StartsWith("user:", StringComparison.Ordinal) && (string)m["tool"] != EbsdFitCalculation.ToolName)) throw Broken(); // 270101Cl 変更: 利用者の画像から求めた結果は、公開の結晶でも user
                s ??= new Snapshot(id, (string)m["tool"], origin, 0, 0, "succeeded", "done", 0, null, 0, null);
                // if (s.Tool != (string)m["tool"] || s.Origin != origin || s.State is not ("running" or "succeeded") || s.Error != null) throw Broken(); // 261212Ch 変更前
                if (s.Tool != (string)m["tool"] || s.Origin != origin || s.State is not ("queued" or "running" or "succeeded") || s.Error != null) throw Broken(); // 261212Ch: 進捗を一度も保存できなかった場合
                s = s with { State = "succeeded", Stage = "done" };
            }
            if (s == null)
                throw new McpToolException(new McpError("UNKNOWN_JOB_ID", "No such job is kept on this computer.", "/job_id", Suggestion: "job_list shows the jobs kept here.")); // 261212Cl Suggestion を追加
            // if (s.Id != id || s.Origin is not ("user" or "public") || // 261220Cl 変更前
            if (s.Id != id || s.Origin is not ("user" or "public" or "macro") || (s.Origin == "macro") != (s.Tool == SavedMacroTools.RunName) || // 261220Cl 変更
                // s.Tool is not ("simulate_saed" or "simulate_cbed" or "simulate_hrtem" or "simulate_haadf") || // 261218Cl 変更前
                // s.Tool is not ("simulate_saed" or "simulate_cbed" or "simulate_hrtem" or "simulate_stem" or "simulate_haadf") || // 261218Cl 変更: simulate_stem (旧名 simulate_haadf の仕事も読む) // 261220Cl 変更前
                s.Tool is not ("simulate_saed" or "simulate_cbed" or "simulate_hrtem" or "simulate_stem" or "simulate_haadf" or "simulate_ebsd" or EbsdFitCalculation.ToolName or SavedMacroTools.RunName) || // 261220Cl 変更: simulate_ebsd・run_saved_macro。270101Cl fit_ebsd_orientation を追加
                s.Tool == EbsdFitCalculation.ToolName && s.Origin != "user" || // 270101Cl 追加: 利用者の画像の結果が公開のものとして返らないように
                s.State is not ("queued" or "running" or "cancelling" or "cancelled" or "failed" or "succeeded") ||
                s.State == "succeeded" && m == null || (s.State == "failed") != (s.Error != null)) throw Broken();
            var job = new McpJob { Id = id, Origin = s.Origin, Tool = s.Tool, State = s.State, Stage = s.Stage,
                Completed = s.Completed, Total = s.Total, Elapsed = s.Seconds, Error = s.Error, manifest = m,
                Arguments = s.Arguments as JsonObject, CrystalName = s.CrystalName, // 261212Ch: 旧 manifest の未検査の引数は返さない
                Submitted = s.Start > 0 ? new DateTime(s.Start, DateTimeKind.Utc) : System.IO.Directory.GetCreationTimeUtc(dir) };
            if (worker != null)
            {
                if (worker.Id != s.Pid || worker.StartTime.ToUniversalTime().Ticks != s.Start || s.State != "queued") throw Broken();
                job.Elapsed = null;
            }
            else if (job.State is "running" or "queued" or "cancelling")
            {
                // 261212Ch: error.json の確定後は、子がまだ生きていても取消を受け付けない。
                var error = Path.Combine(dir, "error.json");
                if (File.Exists(error))
                {
                    var e = JsonNode.Parse(File.ReadAllText(error)).AsObject();
                    job.Fail(new McpError((string)e["code"], (string)e["message"], (string)e["field"], (string)e["expected"], (string)e["suggestion"], (bool?)e["retryable"] ?? false)); // 261220Cl 変更: retryable も
                    return job;
                }
                var alive = false;
                try
                {
                    using var p = Process.GetProcessById(s.Pid);
                    alive = p.StartTime.ToUniversalTime().Ticks == s.Start && !p.HasExited;
                }
                catch (Exception e) when (e is ArgumentException or InvalidOperationException or System.ComponentModel.Win32Exception) { }
                if (!alive)
                {
                    // job.Fail(new McpError("WORKER_EXITED", "The calculation process stopped unexpectedly. Run it again.", Retryable: true)); // 261212Cl 変更前
                    if (File.Exists(job.CancelFile)) job.MarkCancelled(); // 261212Ch: 失敗の確定を先に確認済み
                    else if (job.Origin == "macro") // 261220Cl 追加: マクロはもう仕事をしたかもしれない (ファイルの追記や削除を 2 度させない)
                        job.Fail(new McpError("WORKER_EXITED", "The process that ran the macro stopped before it recorded the result. The macro may already have done some or all of its work, including changes to files. Do not run it again without asking the user."));
                    else job.Fail(new McpError("WORKER_EXITED", "The calculation process stopped before it finished (the computer restarted, or the MCP client also ended its child processes). Run it again.", Retryable: true));
                }
                else if (File.Exists(job.CancelFile)) job.State = "cancelling";
            }
            return job;
        }
        catch (McpToolException) { throw; }
        catch (Exception e) when (e is IOException and not (FileNotFoundException or DirectoryNotFoundException) or UnauthorizedAccessException) { throw JobWorker.Busy(); } // 261220Cl 追加 (codex2 a48 #7-A): ほかのソフト (ウイルス対策など) がファイルを開いている。壊れた記録とは分け、動いているジョブの数にも入れる
        catch (Exception) { throw Broken(); }
    }

    // 261212Ch 追加。表は全件をメモリに戻さず、要求された数値行だけを復元する。
    internal void LoadResult(bool full, string artifactId, int offset, int limit)
    {
        try
        {
            var m = manifest;
            var cid = (string)m["inputs"]["crystal_id"];
            Summary = m["summary"]?.AsObject() ?? new JsonObject { ["crystal_id"] = cid };
            if ((string)Summary["crystal_id"] != cid) throw Broken();
            if (Origin == "macro" && ((string)Summary["macro"] != (string)m["inputs"]["macro"] || (string)Summary["macro_sha256"] is not { } sha || sha != (string)m["inputs"]["macro_sha256"])) throw Broken(); // 261220Cl 追加
            Notes = [.. m["notes"].AsArray().Select(n => new McpNote((string)n["code"], (string)n["message"], (string)n["message_ja"], (string)n["field"]))];
            if (!full) return;
            var artifacts = new List<McpArtifact>();
            foreach (var a in m["artifacts"].AsArray())
            {
                var name = (string)a["relative_path"];
                // 261220Ch: 全件のパスを検証し、明示した成果物の読み出しを別の配列の移動で妨げない。
                if (!Regex.IsMatch(name, @"\A[a-z0-9_]+\.(png|csv|npy)\z")) throw Broken();
                var art = new McpArtifact((string)a["id"], (string)a["role"], (string)a["mime"], name, (long)a["bytes"], (string)a["sha256"], a.AsObject());
                artifacts.Add(art);
                // 261220Ch: 一覧は全件を保ち、内容を取得するファイルだけ実体を検査する。
                if (artifactId != null && art.Id != artifactId) continue;
                if ((File.GetAttributes(Path.Combine(Directory, name)) & FileAttributes.ReparsePoint) != 0) throw Broken();
                if (art.Role != "table") continue; // 261220Ch
                var columns = a["columns"].AsArray().Select(c => (Name: (string)c["name"], Type: (string)c["type"], Unit: (string)c["unit"])).ToArray();
                TotalRows = (int)a["rows"];
                Table = new McpTable(columns, []);
                using var stream = File.OpenRead(Path.Combine(Directory, name));
                if (stream.Length != art.Bytes || Convert.ToHexStringLower(SHA256.HashData(stream)) != art.Sha256) throw Broken();
                stream.Position = 0;
                using var reader = new StreamReader(stream);
                reader.ReadLine(); // 単位にコンマを含むヘッダーは manifest の列定義を使う。
                for (int i = 0; i < TotalRows && Table.Rows.Count < limit; i++)
                {
                    var line = reader.ReadLine() ?? throw Broken();
                    if (i < offset) continue;
                    var cells = line.Split(',');
                    if (cells.Length != columns.Length) throw Broken();
                    var row = new object[cells.Length];
                    for (int k = 0; k < cells.Length; k++)
                        if (cells[k].Length != 0)
                            row[k] = columns[k].Type == "integer" ? (object)int.Parse(cells[k], CultureInfo.InvariantCulture)
                                : double.Parse(cells[k], CultureInfo.InvariantCulture);
                    Table.Rows.Add(row);
                }
            }
            artifacts.Add(new McpArtifact("manifest", "manifest", "application/json", "manifest.json", new FileInfo(Path.Combine(Directory, "manifest.json")).Length, null));
            Artifacts = artifacts;
        }
        catch (Exception) { throw Broken(); }
    }

    // 261212Ch 追加
    internal byte[] Image(McpArtifact art)
    {
        try
        {
            var bytes = File.ReadAllBytes(Path.Combine(Directory, art.RelativePath));
            if (bytes.Length != art.Bytes || Convert.ToHexStringLower(SHA256.HashData(bytes)) != art.Sha256) throw Broken();
            return bytes;
        }
        catch (Exception) { throw Broken(); }
    }
    #endregion
}
