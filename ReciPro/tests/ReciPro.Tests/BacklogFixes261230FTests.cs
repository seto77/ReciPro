using System.Diagnostics;
using System.IO.Pipes;
using System.Text.Json.Nodes;
using Xunit;

namespace ReciPro.Tests;

/// <summary>261230Cl 追加: 小さな修正 (MCP の計算の受付と記録) の試験。計算はしないので native ライブラリは要らない</summary>
public class BacklogFixes261230FTests
{
    static readonly NamedWaitHandleOptions Options = new() { CurrentUserOnly = true, CurrentSessionOnly = false };

    /// <summary>走っている計算の記録を count 件作り、ID を返す (この試験のプロセスを計算の担い手に見せる)</summary>
    static string[] RunningJobs(string home, int count)
    {
        using var me = Process.GetCurrentProcess();
        var ids = Enumerable.Range(0, count).Select(i => $"job_0123456789{i:x2}").ToArray();
        foreach (var id in ids)
            File.WriteAllText(Path.Combine(Directory.CreateDirectory(Path.Combine(home, "jobs", id)).FullName, "job.json"), new JsonObject
            {
                ["Id"] = id, ["Tool"] = "simulate_saed", ["Origin"] = "public", ["State"] = "running", ["Stage"] = "x",
                ["Pid"] = me.Id, ["Start"] = me.StartTime.ToUniversalTime().Ticks, ["Seconds"] = 1,
            }.ToJsonString());
        return ids;
    }

    /// <summary>I414: wait_s = 0 の job_status は、記録が使用中のままなら 50 ミリ秒ほどで JOB_BUSY を返す (以前は 0.5 秒待った)</summary>
    [Fact]
    public void JobStatusWithoutWaitingAnswersAtOnce()
    {
        using var s = new McpServerProcess();
        s.Initialize();
        var id = RunningJobs(s.Home, 1)[0];
        JsonObject args() => new() { ["job_id"] = id, ["wait_s"] = 0 };
        using var record = new Mutex(false, "ReciPro.Mcp." + id, Options);
        record.WaitOne();
        try
        {
            var fastest = double.MaxValue; // 混んだ機械でも確かめられるように、5 回のうち一番速いもの
            for (int i = 0; i < 5; i++)
            {
                var clock = Stopwatch.StartNew();
                var e = s.Call("job_status", args())["structuredContent"]["error"];
                fastest = Math.Min(fastest, clock.Elapsed.TotalSeconds);
                Assert.Equal(("JOB_BUSY", true), ((string)e["code"], (bool)e["retryable"]));
            }
            Assert.InRange(fastest, 0, 0.4);
        }
        finally { record.ReleaseMutex(); }
        Assert.Equal("running", (string)s.CallOk("job_status", args())["state"]);
    }

    /// <summary>I419: 記録の鍵を開けないジョブも、同時に動かせる数の上限に数える (以前は数えず、33 件目を受け付けた)</summary>
    [Fact]
    public void JobsWithUnopenableLocksCountTowardTheLimit()
    {
        using var s = new McpServerProcess();
        s.Initialize();
        var si = s.ResolveId("Si");
        var ids = RunningJobs(s.Home, 32);
        using var other = new EventWaitHandle(false, EventResetMode.ManualReset, "ReciPro.Mcp." + ids[0], Options); // 同じ名前の別の種類のもの → サーバーは鍵を開けない
        Assert.Equal(1, (int)s.CallOk("job_list", new() { ["limit"] = 100 })["unreadable"]);
        Assert.Equal("TOO_MANY_JOBS", (string)s.Call("simulate_saed", new() { ["crystal_id"] = si, ["beams"] = 20 })["structuredContent"]["error"]?["code"]);
    }

    /// <summary>I415: 計算のプロセスがジョブを読む前に止まっても、理由を exception.txt に残す (ここでは、壊れた要求を渡す)</summary>
    [Fact]
    public void WorkerRecordsFailuresBeforeTheJobIsRead()
    {
        var home = Path.Combine(Path.GetTempPath(), "recipro_mcp_test_" + Guid.NewGuid().ToString("N")[..12]);
        const string id = "job_0123456789ab";
        var dir = Directory.CreateDirectory(Path.Combine(home, "jobs", id)).FullName;
        try
        {
            var name = "ReciPro.Tests." + Guid.NewGuid().ToString("N");
            var pipe = new NamedPipeServerStream(name, PipeDirection.Out, 1, PipeTransmissionMode.Byte, PipeOptions.CurrentUserOnly | PipeOptions.Asynchronous);
            var start = new ProcessStartInfo(McpServerProcess.ExePath) { ArgumentList = { "--mcp-worker", id, name }, UseShellExecute = false };
            start.Environment["RECIPRO_MCP_HOME"] = home;
            using var worker = Process.Start(start);
            try
            {
                using (pipe)
                {
                    Assert.True(pipe.WaitForConnectionAsync().Wait(60000));
                    pipe.Write("not json"u8);
                }
                Assert.True(worker.WaitForExit(60000));
                Assert.Equal(1, worker.ExitCode);
            }
            finally { if (!worker.HasExited) worker.Kill(); }
            Assert.Contains("JsonException", File.ReadAllText(Path.Combine(dir, "exception.txt")));
        }
        finally { try { Directory.Delete(home, true); } catch (IOException) { } }
    }
}
