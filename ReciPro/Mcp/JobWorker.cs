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

        var job = new McpJob { Id = "job_" + Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(6)), Tool = tool, Origin = crystal.Origin };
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
                ArgumentList = { "--mcp-worker", job.Id, pipeName }, UseShellExecute = true, WindowStyle = ProcessWindowStyle.Hidden,
                WorkingDirectory = Environment.CurrentDirectory
            };
            Directory.CreateDirectory(Path.GetDirectoryName(job.Directory));
            using var claim = new FileStream(job.Directory + ".claim", FileMode.CreateNew, FileAccess.Write, FileShare.None, 1, FileOptions.DeleteOnClose);
            if (Directory.Exists(job.Directory)) throw new IOException();
            Directory.CreateDirectory(job.Directory);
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
            throw new McpToolException(new McpError("LAUNCH_FAILED", "Could not start the calculation or write its job record.", Retryable: true));
        }
    }

    // 261212Ch 追加。終了・取消の競合時に、先に確定した方を全接続に返す。
    internal static T Locked<T>(string id, Func<T> action)
    {
        using var mutex = new Mutex(false, @"Local\ReciPro.Mcp." + id);
        try { mutex.WaitOne(); } catch (AbandonedMutexException) { }
        try { return action(); }
        finally { mutex.ReleaseMutex(); }
    }

    // 261212Ch 追加
    internal static int Run(string id, string pipeName)
    {
        Console.SetOut(TextWriter.Null);
        Console.SetError(TextWriter.Null);
        try
        {
            using var self = Process.GetCurrentProcess();
            self.PriorityClass = ProcessPriorityClass.Idle;
            using var pipe = new NamedPipeClientStream(".", pipeName, PipeDirection.In, PipeOptions.CurrentUserOnly);
            pipe.Connect(30000);
            var request = JsonSerializer.Deserialize<Request>(pipe);
            var job = current = McpJob.Read(id, worker: self);
            using var serial = new Mutex(false, @"Local\ReciPro.Mcp.Calculate." + System.Security.Principal.WindowsIdentity.GetCurrent().User.Value);
            // STA でも WaitOne 単独なら使える。待ち行列にある間も取消を受ける。
            try
            {
                while (!serial.WaitOne(100))
                    if (File.Exists(job.CancelFile)) { job.MarkCancelled(); job.SaveStatus(self); return 0; }
            }
            catch (AbandonedMutexException) { }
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
        var timer = new Timer(_ =>
        {
            try
            {
                if (File.Exists(job.CancelFile)) job.RequestCancel();
                job.SaveStatus(self);
            }
            // 261212Ch 進捗の一時的な書込失敗は取消ではない。次の tick で再試行し、最後の確定は必ず別に行う。
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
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
            var result = McpToolCatalog.CallAsync(new CallToolRequestParams { Name = job.Tool, Arguments = request.Args }, job.Cts.Token).AsTask().GetAwaiter().GetResult();
            if (result.IsError == true || calculate == null) throw new InvalidDataException();
            job.Cts.Token.ThrowIfCancellationRequested();
            return calculate(job, job.Cts.Token);
        }
        finally { timer.DisposeAsync().AsTask().GetAwaiter().GetResult(); }
    }
}
