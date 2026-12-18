using ModelContextProtocol.Protocol;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Pipes;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;

namespace ReciPro.Mcp;

// 261212Ch 追加。1 仕事 = 1 子プロセス。要求 (私有 CIF を含む) はコマンド行やファイルに残さず
// 同一ユーザー専用の名前付きパイプへ。MCP ホストと独立に動き、接続をまたぐ取消と成功の確定は同じ mutex で直列化する。
internal static class JobWorker
{
    // 261212Ch 追加
    sealed record Request(Dictionary<string, JsonElement> Args, string Block, int BlockNumber, string Source, string Sha, McpNote[] Notes);
    static McpJob current;
    static Func<McpJob, CancellationToken, McpJobs.Output> calculate;

    // 261212Ch 追加
    internal static McpJob Start(string tool, ResolvedCrystal crystal, Func<McpJob, CancellationToken, McpJobs.Output> work, JsonNode arguments)
    {
        if (current != null)
        {
            if (current.Tool != tool || current.Origin != crystal.Origin) throw new InvalidDataException();
            calculate = work;
            return current;
        }

        var job = new McpJob
        {
            Id = "job_" + Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(6)), Tool = tool, Origin = crystal.Origin,
            Arguments = arguments as JsonObject, CrystalName = crystal.Origin == "public" ? crystal.Record.name : null // 261212Cl 追加 (job_list)
        };
        var created = false; // 261212Cl 追加
        try
        {
            var exe = Environment.ProcessPath;
            if (exe == null || Path.GetFileNameWithoutExtension(exe).Equals("dotnet", StringComparison.OrdinalIgnoreCase))
                exe = Path.Combine(AppContext.BaseDirectory, "ReciPro.exe");
            var pipeName = "ReciPro.Mcp." + Guid.NewGuid().ToString("N");
            using var pipe = new NamedPipeServerStream(pipeName, PipeDirection.Out, 1, PipeTransmissionMode.Byte,
                PipeOptions.CurrentUserOnly | PipeOptions.Asynchronous);
            var start = new ProcessStartInfo(exe)
            {
                // シェル経由では親のパイプ (CRT が複製した stderr なども) を継承しない。
                // ArgumentList = { "--mcp-worker", job.Id, pipeName }, UseShellExecute = true, WindowStyle = ProcessWindowStyle.Hidden, // 261212Cl 変更前
                // 261212Cl 変更: シェルはダウンロードの印 (Zone.Identifier) の付いた exe で安全の確認の窓を出し、答えるまで応答が止まった。
                //   直接起こし、標準入出力を渡さず (StartDetached)、ほかのハンドルも継がせない (InheritedHandles が空)
                ArgumentList = { "--mcp-worker", job.Id, pipeName }, UseShellExecute = false, StartDetached = true, InheritedHandles = [],
                WorkingDirectory = Environment.CurrentDirectory
            };
            Directory.CreateDirectory(Path.GetDirectoryName(job.Directory));
            using var claim = new FileStream(job.Directory + ".claim", FileMode.CreateNew, FileAccess.Write, FileShare.None, 1, FileOptions.DeleteOnClose);
            if (Directory.Exists(job.Directory)) throw new IOException();
            Directory.CreateDirectory(job.Directory);
            created = true;
            using var child = Process.Start(start);
            job.SaveStatus(child);
            using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(30));
            pipe.WaitForConnectionAsync(deadline.Token).GetAwaiter().GetResult();
            JsonSerializer.SerializeAsync(pipe, new Request(arguments.Deserialize<Dictionary<string, JsonElement>>(),
                crystal.InputBlock, crystal.BlockNumber, crystal.Source, crystal.SourceSha256, crystal.Origin == "user" ? crystal.Notes : null), cancellationToken: deadline.Token).GetAwaiter().GetResult();
            return job;
        }
        catch (Exception e)
        {
            Console.Error.WriteLine($"[recipro-mcp] worker launch: {e.GetType().Name}");
            // 261212Cl 追加: 始まらなかった仕事を job_list に残さない (要求を受け取れなかった子は、パイプか記録が無いので自分で終わる)
            try { if (created) Directory.Delete(job.Directory, true); } catch (Exception x) when (x is IOException or UnauthorizedAccessException) { }
            throw new McpToolException(new McpError("LAUNCH_FAILED", "Could not start the calculation or write its job record.", Retryable: true));
        }
    }

    /// <summary>261212Cl 追加: 計算の列。SAED と HRTEM (作業量の上限で長くても 1〜2 分) を、何時間もかかりうる CBED・HAADF の後ろで待たせない</summary>
    internal static string Lane(string tool) => tool is "simulate_saed" or "simulate_hrtem" ? "quick" : "long";

    /// <summary>261212Cl 追加: 列ごとの mutex の名前。1 つの列は 1 件ずつ。保存先 (RECIPRO_MCP_HOME) ごとに分けるので、試験の計算が利用者の計算を待つことも、その逆もない</summary>
    static string LaneName(string tool)
    {
        var key = System.Security.Principal.WindowsIdentity.GetCurrent().User.Value + "|" + Path.TrimEndingDirectorySeparator(ResultStore.Home).ToUpperInvariant();
        return $"ReciPro.Mcp.Calculate.{Lane(tool)}." + Convert.ToHexStringLower(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(key)))[..16];
    }

    /// <summary>261212Cl 追加: 同じ利用者の全部のプロセスで共有する mutex。Windows のセッションが違っても (SSH・タスク スケジューラなど) 同じものになる</summary>
    static Mutex Shared(string name) => new(false, name, new NamedWaitHandleOptions { CurrentUserOnly = true, CurrentSessionOnly = false });

    // 261212Ch 追加。終了・取消の競合時に、先に確定した方を全接続に返す。
    internal static T Locked<T>(string id, Func<T> action)
    {
        // using var mutex = new Mutex(false, @"Local\ReciPro.Mcp." + id); // 261212Cl 変更前
        using var mutex = Shared("ReciPro.Mcp." + id); // 261212Cl
        try { mutex.WaitOne(); } catch (AbandonedMutexException) { }
        try { return action(); }
        finally { mutex.ReleaseMutex(); }
    }

    // 261212Ch 追加
    internal static int Run(string id, string pipeName)
    {
        Console.SetOut(TextWriter.Null);
        Console.SetError(TextWriter.Null);
        ReciProMcp.Initialize(); // 261218Cl 追加: ワーカーは McpHost を通らないので、ここで同じ設定 (保存先・道具の表) を作る (codex2 a4 §2.3)
        try
        {
            using var self = Process.GetCurrentProcess();
            // self.PriorityClass = ProcessPriorityClass.Idle; // 261212Cl 変更前: 混んだ機械では要求を受け取る前に親の 30 秒の期限が切れうる
            using var pipe = new NamedPipeClientStream(".", pipeName, PipeDirection.In, PipeOptions.CurrentUserOnly);
            pipe.Connect(30000);
            var request = JsonSerializer.Deserialize<Request>(pipe);
            self.PriorityClass = ProcessPriorityClass.Idle; // 261212Cl 移動: 要求を受け取ってから下げる
            var job = current = McpJob.Read(id, worker: self);
            // using var serial = new Mutex(false, @"Local\ReciPro.Mcp.Calculate." + System.Security.Principal.WindowsIdentity.GetCurrent().User.Value); // 261212Cl 変更前
            using var serial = Shared(LaneName(job.Tool)); // 261212Cl
            // STA でも WaitOne 単独なら使える。待ち行列にある間も取消を受ける。
            // try // 261212Cl 変更前 (5 行): 100 ms ごとに待ちを抜けて並び直すので、受け付けた順に始まらなかった
            // {
            //     while (!serial.WaitOne(100))
            //         if (File.Exists(job.CancelFile)) { job.MarkCancelled(); job.SaveStatus(self); return 0; }
            // }
            // 261212Ch: おおむね受け付けた順に始まる。取消の記録中に次の通知が来ても重ねて実行しない。
            int watching = 0;
            var watch = new Timer(_ =>
            {
                if (Interlocked.Exchange(ref watching, 1) != 0) return;
                if (!File.Exists(job.CancelFile)) { Volatile.Write(ref watching, 0); return; }
                try
                {
                    job.MarkCancelled();
                    job.SaveStatus(self);
                }
                catch (Exception) { } // 書けなくても cancel のファイルがあるので、読む側は取消と分かる
                Environment.Exit(0);
            }, null, 100, 200);
            try { serial.WaitOne(); }
            catch (AbandonedMutexException) { }
            finally { watch.DisposeAsync().AsTask().GetAwaiter().GetResult(); } // 見張りが動いている途中なら、その終わりを待つ
            McpJobs.Output output = null;
            McpError failure = null;
            try
            {
                if (!File.Exists(job.CancelFile)) output = Compute(job, request, self);
            }
            catch (OperationCanceledException) { }
            catch (McpToolException e) { failure = e.Error; }
            catch (NumericFailureException e) { failure = new McpError("NUMERIC_FAILURE", e.Message); }
            catch (Exception) { failure = new McpError("INTERNAL_ERROR", "The calculation could not be completed."); }
            finally { serial.ReleaseMutex(); }

            Locked(id, () =>
            {
                if (File.Exists(job.CancelFile)) job.MarkCancelled();
                else if (failure != null) McpJobs.Failed(job, failure);
                else
                {
                    try
                    {
                        if (output == null || !job.TrySucceed(output.Summary, output.Artifacts, output.Table, output.Notes, () =>
                        {
                            output.Manifest["summary"] = output.Summary;
                            ResultStore.CommitManifest(job.Directory, output.Manifest);
                        })) job.MarkCancelled();
                    }
                    catch (Exception) { McpJobs.Failed(job, new McpError("RESULT_WRITE_FAILED", "Could not save the calculation record.")); }
                }
                job.SaveStatus(self);
                return true;
            });
            return 0;
        }
        catch (Exception) { return 1; } // 死んだワーカーは次の照会時に WORKER_EXITED になる。
    }

    // 261212Ch 追加。親と同じ入力検査から計算を組み立てる。取消監視は結果の確定前に必ず止める。
    static McpJobs.Output Compute(McpJob job, Request request, Process self)
    {
        job.MarkRunning();
        job.Progress("preparing", 0, null);
        job.SaveStatus(self);
        int saving = 0; // 261212Ch: 進捗を保存中なら次の通知を飛ばす
        var timer = new Timer(_ =>
        {
            if (Interlocked.Exchange(ref saving, 1) != 0) return;
            try
            {
                if (File.Exists(job.CancelFile)) job.RequestCancel();
                job.SaveStatus(self);
            }
            // 261212Ch 進捗の一時的な書込失敗は取消ではない。次の tick で再試行し、最後の確定は必ず別に行う。
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
            finally { Volatile.Write(ref saving, 0); } // 261212Ch
        }, null, 100, 250);
        try
        {
            MathNetProviderManager.Initialize();
            if (job.Origin == "user")
            {
                var (record, crystal) = InputImport.ParseBlock(request.Block, []);
                var resolved = CrystalCatalog.RegisterUser(record, crystal, request.Source, request.Sha, request.BlockNumber, [], request.Block, request.Notes);
                if (resolved.CrystalId != request.Args["crystal_id"].GetString()) throw new InvalidDataException();
            }
            var result = McpTools.CallAsync(new CallToolRequestParams { Name = job.Tool, Arguments = request.Args }, job.Cts.Token).AsTask().GetAwaiter().GetResult();
            if (result.IsError == true || calculate == null) throw new InvalidDataException();
            job.Cts.Token.ThrowIfCancellationRequested();
            return calculate(job, job.Cts.Token);
        }
        finally { timer.DisposeAsync().AsTask().GetAwaiter().GetResult(); }
    }
}
