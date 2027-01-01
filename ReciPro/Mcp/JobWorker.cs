using ModelContextProtocol.Protocol;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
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
    // sealed record Request(Dictionary<string, JsonElement> Args, string Block, int BlockNumber, string Source, string Sha, McpNote[] Notes); // 270101Cl 変更前
    sealed record Request(Dictionary<string, JsonElement> Args, string Block, int BlockNumber, string Source, string Sha, McpNote[] Notes, string ImageSha = null); // 270101Cl 変更
    static McpJob current;
    /// <summary>261220Cl 追加: ワーカーの側で、run_saved_macro を受け付けたときのマクロの本文の SHA-256 (ほかの仕事とサーバーの側では null)</summary>
    internal static string MacroSha { get; private set; }
    /// <summary>270101Cl 追加: ワーカーの側で、fit_ebsd_orientation を受け付けたときの画像ファイルの SHA-256 (ほかの仕事とサーバーの側では null)</summary>
    internal static string ImageSha { get; private set; }
    static Func<McpJob, CancellationToken, McpJobs.Output> calculate;

    /// <summary>261220Cl 追加: 待機中と実行中の仕事の数の上限 (保存先ごと)</summary>
    const int MaxActiveJobs = 32;

    // 261212Ch 追加
    // internal static McpJob Start(string tool, ResolvedCrystal crystal, Func<McpJob, CancellationToken, McpJobs.Output> work, JsonNode arguments) // 261220Cl 変更前
    // internal static McpJob Start(string tool, ResolvedCrystal crystal, Func<McpJob, CancellationToken, McpJobs.Output> work, JsonNode arguments, string macroSha = null) // 261220Cl 変更 変更前
    internal static McpJob Start(string tool, ResolvedCrystal crystal, Func<McpJob, CancellationToken, McpJobs.Output> work, JsonNode arguments, string macroSha = null, CancellationToken requestToken = default, string imageSha = null) // 261220Ch。270101Cl imageSha を追加
    {
        requestToken.ThrowIfCancellationRequested(); // 261220Ch
        // var origin = crystal?.Origin ?? "macro"; // 261220Cl 追加: 結晶を持たない仕事は、利用者のマクロの実行 (run_saved_macro) だけ // 270101Cl 変更前
        var origin = imageSha != null ? "user" : crystal?.Origin ?? "macro"; // 270101Cl 変更: 利用者の画像から求めた結果は、結晶が公開のものでも利用者のデータとして扱う
        if (current != null)
        {
            // if (current.Tool != tool || current.Origin != crystal.Origin) throw new InvalidDataException(); // 261220Cl 変更前
            if (current.Tool != tool || current.Origin != origin) throw new InvalidDataException(); // 261220Cl 変更
            calculate = work;
            return current;
        }

        var record = arguments as JsonObject;
        if (imageSha != null) { record = (JsonObject)record.DeepClone(); record.Remove("image_path"); } // 270101Cl 追加: 利用者のファイルの場所は、ほかの接続からも読める記録 (job_list) に残さない
        var job = new McpJob
        {
            Id = "job_" + Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(6)), Tool = tool, Origin = origin, // 261220Cl 変更: 旧 crystal.Origin
            Arguments = record, CrystalName = origin == "public" ? crystal.Record.name : null // 261212Cl 追加 (job_list)
        };
        Process child = null; // 261220Ch: 引き渡す前に失敗した場合だけ、ここで起動したワーカーを終了させる。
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
            // Directory.CreateDirectory(job.Directory); // 261220Cl 変更前 (4 行)
            // created = true;
            // using var child = Process.Start(start);
            // job.SaveStatus(child);
            // 261220Cl 変更 (codex2 a32 §1-6・a34 §B-7): 待っている仕事も 1 つずつプロセスを持つので、際限なく積ませない。
            //  数えてから記録を残すまでを 1 つずつ行い、複数の接続から同時に頼まれても上限を超えないようにする
            // using var child = ResultStore.Locked(Path.GetDirectoryName(job.Directory), () =>
            ResultStore.Locked(Path.GetDirectoryName(job.Directory), () =>
            {
                var busy = new List<string>(); // 261220Cl 追加 (codex2 a46 #7): 記録が使用中で読めないジョブも、動いているものとして数える (以前は数えず、上限を超えて受け付けうる)
                if (McpJobs.Find(true, MaxActiveJobs, out _, busy: busy).Count + busy.Count >= MaxActiveJobs)
                    throw new McpToolException(new McpError("TOO_MANY_JOBS", $"{MaxActiveJobs} calculations are already queued or running on this computer.",
                        Suggestion: "Wait for them (job_list with state active) or cancel those that are no longer needed. A thickness, defocus or orientation series is one calculation."));
                requestToken.ThrowIfCancellationRequested(); // 261220Ch
                Directory.CreateDirectory(job.Directory);
                created = true;
                requestToken.ThrowIfCancellationRequested(); // 261220Ch
                // var p = Process.Start(start);
                var p = child = Process.Start(start); // 261220Ch
                // 261220Cl 追加: 子はサーバーの優先度 (通常以下) を継ぐので、混んだ機械では起動が 30 秒の期限に間に合わなかった。要求を受け取ると、自分で Idle に下げる (Run)
                try { p.PriorityClass = ProcessPriorityClass.Normal; } catch (Exception e) when (e is InvalidOperationException or System.ComponentModel.Win32Exception) { }
                job.SaveStatus(p);
                return p;
            });
            // using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(30));
            using var deadline = CancellationTokenSource.CreateLinkedTokenSource(requestToken); // 261220Ch
            deadline.CancelAfter(TimeSpan.FromSeconds(30));
            pipe.WaitForConnectionAsync(deadline.Token).GetAwaiter().GetResult();
            requestToken.ThrowIfCancellationRequested(); // 261220Ch
            JsonSerializer.SerializeAsync(pipe, new Request(arguments.Deserialize<Dictionary<string, JsonElement>>(),
                // crystal.InputBlock, crystal.BlockNumber, crystal.Source, crystal.SourceSha256, crystal.Origin == "user" ? crystal.Notes : null), cancellationToken: deadline.Token).GetAwaiter().GetResult(); // 261220Cl 変更前
                crystal?.InputBlock, crystal?.BlockNumber ?? 0, crystal?.Source, crystal?.SourceSha256 ?? macroSha, crystal?.Origin == "user" ? crystal.Notes : null, imageSha), cancellationToken: deadline.Token).GetAwaiter().GetResult(); // 261220Cl 変更。270101Cl 変更: 旧 origin == "user"、imageSha を追加
            return job;
        }
        catch (McpToolException) when (!created) { throw; } // 261220Ch 追加: 上限の断り (まだ何も作っていない)
        catch (Exception e)
        {
            Console.Error.WriteLine($"[recipro-mcp] worker launch: {e.GetType().Name}");
            // 261220Ch: 接続前に親がパイプを閉じるだけでは、子が 30 秒間接続を待つ。
            try
            {
                if (child is { HasExited: false })
                {
                    child.Kill();
                    child.WaitForExit(5000);
                }
            }
            catch (Exception x) when (x is InvalidOperationException or System.ComponentModel.Win32Exception) { }
            try { if (created) Directory.Delete(job.Directory, true); } catch (Exception x) when (x is IOException or UnauthorizedAccessException) { }
            requestToken.ThrowIfCancellationRequested(); // 261220Ch
            throw new McpToolException(new McpError("LAUNCH_FAILED", "Could not start the calculation or write its job record.", Retryable: true));
        }
        finally { child?.Dispose(); } // 261220Ch
    }

    /// <summary>261212Cl 追加: 計算の列。SAED と HRTEM (作業量の上限で長くても 1〜2 分) を、何時間もかかりうる CBED・HAADF の後ろで待たせない</summary>
    // internal static string Lane(string tool) => tool is "simulate_saed" or "simulate_hrtem" ? "quick" : "long"; // 261220Cl 変更前
    internal static string Lane(string tool) => tool is "simulate_saed" or "simulate_hrtem" ? "quick" : tool == SavedMacroTools.RunName ? "macro" : "long"; // 261220Cl 変更: マクロは自分の列 (同時に 1 つ)

    /// <summary>261212Cl 追加: 列ごとの mutex の名前。1 つの列は 1 件ずつ。保存先 (RECIPRO_MCP_HOME) ごとに分けるので、試験の計算が利用者の計算を待つことも、その逆もない</summary>
    static string LaneName(string tool)
    {
        var key = System.Security.Principal.WindowsIdentity.GetCurrent().User.Value + "|" + Path.TrimEndingDirectorySeparator(ResultStore.Home).ToUpperInvariant();
        return $"ReciPro.Mcp.Calculate.{Lane(tool)}." + Convert.ToHexStringLower(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(key)))[..16];
    }

    /// <summary>261212Cl 追加: 同じ利用者の全部のプロセスで共有する mutex。Windows のセッションが違っても (SSH・タスク スケジューラなど) 同じものになる</summary>
    static Mutex Shared(string name) => new(false, name, new NamedWaitHandleOptions { CurrentUserOnly = true, CurrentSessionOnly = false });

    // 261212Ch 追加。終了・取消の競合時に、先に確定した方を全接続に返す。
    // internal static T Locked<T>(string id, Func<T> action) // 261220Cl 変更前
    /// <param name="wait">261220Cl 追加 (codex2 a43 #7): 待つ上限 (ミリ秒)。問い合わせに答える側が使い、過ぎれば JOB_BUSY。計算する側は期限なし</param>
    internal static T Locked<T>(string id, Func<T> action, int wait = Timeout.Infinite)
    {
        // using var mutex = new Mutex(false, @"Local\ReciPro.Mcp." + id); // 261212Cl 変更前
        using var mutex = Shared("ReciPro.Mcp." + id); // 261212Cl
        // 261220Cl 追加: 計算の側は優先度が Idle なので、記録を持ったまま混んだ CPU の順番を待つと、問い合わせの側が待ちきれず JOB_BUSY になる (全テストを混んだ機械で走らせて起きた)。持っている間だけ普通に戻す
        using var idle = loweredPriority ? Process.GetCurrentProcess() : null;
        idle?.PriorityClass = ProcessPriorityClass.Normal;
        try { return LockedCore(mutex, action, wait); }
        finally { idle?.PriorityClass = ProcessPriorityClass.Idle; }
    }

    /// <summary>261220Cl 追加: 記録が使用中で、いまは読めない (もう一度呼べる)</summary>
    internal static McpToolException Busy() =>
        new(new McpError("JOB_BUSY", "The record of this job is in use by another process at the moment.", "/job_id", Suggestion: "Call the tool again in a few seconds.", Retryable: true));

    /// <summary>261220Cl 追加: このプロセスが計算の側で、優先度を Idle に下げた後か</summary>
    static volatile bool loweredPriority;

    /// <summary>261220Cl 追加: Locked の本体 (優先度の上げ下げの内側)</summary>
    static T LockedCore<T>(Mutex mutex, Func<T> action, int wait)
    {
        // try { mutex.WaitOne(); } catch (AbandonedMutexException) { } // 261220Cl 変更前
        try
        {
            if (!mutex.WaitOne(wait))
                throw Busy();
        }
        catch (AbandonedMutexException) { }
        try { return action(); }
        finally { mutex.ReleaseMutex(); }
    }

    // 261212Ch 追加
    internal static int Run(string id, string pipeName)
    {
        Console.SetOut(TextWriter.Null);
        // Console.SetError(TextWriter.Null); // 261220Cl 変更前
        Console.SetError(log); // 261220Cl 変更 (codex2 a46 #11): 引数の再検査の中の予想外の例外は、ここにだけ書かれる
        ReciProMcp.Initialize(); // 261218Cl 追加: ワーカーは McpHost を通らないので、ここで同じ設定 (保存先・道具の表) を作る (codex2 a4 §2.3)
        try
        {
            using var self = Process.GetCurrentProcess();
            // self.PriorityClass = ProcessPriorityClass.Idle; // 261212Cl 変更前: 混んだ機械では要求を受け取る前に親の 30 秒の期限が切れうる
            using var pipe = new NamedPipeClientStream(".", pipeName, PipeDirection.In, PipeOptions.CurrentUserOnly);
            pipe.Connect(30000);
            var request = JsonSerializer.Deserialize<Request>(pipe);
            self.PriorityClass = ProcessPriorityClass.Idle; // 261212Cl 移動: 要求を受け取ってから下げる
            loweredPriority = true; // 261220Cl 追加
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
            catch (Exception e) { failure = Classify(e, job.Directory); } // 261220Cl 変更: 分類は Classify へ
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
        // catch (Exception) { return 1; } // 261220Cl 変更前
        catch (Exception e) // 死んだワーカーは次の照会時に WORKER_EXITED になる。261220Cl 変更: 理由を残す
        {
            if (current != null) Classify(e, current.Directory);
            else // 261230Cl 追加: ジョブを読む前 (要求の受け取り・記録の読み込み) の失敗も残す。親が片付けてフォルダーが無いときは書かない
                try { File.WriteAllText(Path.Combine(ResultStore.JobDirectory(id), "exception.txt"), $"{Version.VersionAndDate}\r\n{e}\r\n{log}"); } catch (Exception io) when (io is IOException or UnauthorizedAccessException) { }
            return 1;
        }
    }

    /// <summary>261220Cl 追加: ワーカーの標準エラーの行き先。予想外の例外のときだけ exception.txt に写す</summary>
    static readonly StringWriter log = new();

    /// <summary>261220Cl 追加 (codex2 a43 #8・a46 #8・#11): 計算の例外を、返す誤りに写す。予想外のものは型だけを返し、詳しい内容 (利用者のデータを含みうる) はこの PC のジョブのフォルダーだけに残す</summary>
    internal static McpError Classify(Exception e, string directory)
    {
        var thrown = e; // 261230Cl 追加: exception.txt には、選んだ 1 件でなく元の例外を書く (並列のループで同時に出たほかの例外も残る)
        if (e is AggregateException a) // 並列のループの中の例外。原因の分かるものを選ぶ
        {
            var inner = a.Flatten().InnerExceptions;
            // e = inner.FirstOrDefault(x => x is OutOfMemoryException) ?? inner.FirstOrDefault(x => x is McpToolException or NumericFailureException or NotFiniteNumberException) ?? inner.FirstOrDefault() ?? e; // 261221Ch 変更前
            e = inner.FirstOrDefault(x => x is OutOfMemoryException) ?? inner.FirstOrDefault(x => x is McpToolException or NumericFailureException or NotFiniteNumberException or StemEdxResidualException) ?? inner.FirstOrDefault() ?? e;
        }
        switch (e)
        {
            case McpToolException x: return x.Error;
            // 261221Ch 追加: 殻別の検査の情報を INTERNAL_ERROR に丸めない。simulate_stem 自体は現在 EDX を要求しない。
            case StemEdxResidualException:
            case NumericFailureException or NotFiniteNumberException: return new McpError("NUMERIC_FAILURE", e.Message);
            case OutOfMemoryException: // 核が計算の前に断ったとき (InsufficientMemoryException、必要な量が文にある) と、確保に失敗したとき
                return new McpError("TOO_LARGE", e is InsufficientMemoryException ? e.Message : "The calculation ran out of memory.", Suggestion: "Close other programs, or make the calculation smaller.");
        }
        var kept = " Details are in exception.txt in the folder of the job on this computer.";
        // try { File.WriteAllText(Path.Combine(directory, "exception.txt"), $"{Version.VersionAndDate}\r\n{e}\r\n{log}"); } catch (Exception io) when (io is IOException or UnauthorizedAccessException) { kept = ""; } // 261230Cl 変更前
        try { File.WriteAllText(Path.Combine(directory, "exception.txt"), $"{Version.VersionAndDate}\r\n{thrown}\r\n{log}"); } catch (Exception io) when (io is IOException or UnauthorizedAccessException) { kept = ""; } // 261230Cl 変更
        return new McpError("INTERNAL_ERROR", $"The calculation could not be completed ({e.GetType().Name}).{kept}");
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
            if (job.Origin == "macro") MacroSha = request.Sha; // 261220Cl 追加
            ImageSha = request.ImageSha; // 270101Cl 追加
            // if (job.Origin == "user") // 270101Cl 変更前 (公開の結晶と利用者の画像の仕事もある)
            if (request.Block != null)
            {
                var (record, crystal) = InputImport.ParseBlock(request.Block, []);
                var resolved = CrystalCatalog.RegisterUser(record, crystal, request.Source, request.Sha, request.BlockNumber, [], request.Block, request.Notes);
                if (resolved.CrystalId != request.Args["crystal_id"].GetString()) throw new InvalidDataException();
            }
            var result = McpTools.CallAsync(new CallToolRequestParams { Name = job.Tool, Arguments = request.Args }, job.Cts.Token).AsTask().GetAwaiter().GetResult();
            // 261220Cl 追加: 断った理由をそのままジョブの失敗にする。マクロは、待っている間に許可が取り消された・本文が変わったことがある。計算も、待っている間に空きメモリが変わる (codex2 a43 #8)
            if (result.IsError == true && result.StructuredContent?.GetProperty("error") is JsonElement e)
            {
                string field(string name) => e.TryGetProperty(name, out var v) ? v.GetString() : null;
                if (field("code") == "INTERNAL_ERROR") throw new InvalidOperationException(field("message")); // 予想外の例外。exception.txt に記録する
                throw new McpToolException(new McpError(field("code"), field("message"), field("field"), field("expected"), field("suggestion"), e.TryGetProperty("retryable", out var r) && r.GetBoolean())); // 261220Cl 変更 (codex2 a46 #8): 直し方も渡す
            }
            if (result.IsError == true || calculate == null) throw new InvalidDataException();
            job.Cts.Token.ThrowIfCancellationRequested();
            return calculate(job, job.Cts.Token);
        }
        finally { timer.DisposeAsync().AsTask().GetAwaiter().GetResult(); }
    }
}
