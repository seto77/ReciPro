using Microsoft.Win32.SafeHandles;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace ReciPro.Mcp;

/// <summary>261211Cl 追加: ReciPro.exe --mcp。画面を出さずに stdio の MCP サーバーとして動き、核を直接呼ぶ (作者の決定 12-11)。
/// stdout は MCP の通信だけに使う。起動直後に親から継いだ stdout のハンドルを複製して SDK 専用にし、
/// それ以外の 3 つの経路 (.NET の Console.Out・Win32 の標準出力・C ランタイムの fd 1) はすべて stderr へ向ける。</summary>
internal static partial class McpHost
{
    /// <summary>261211Cl 追加: 試験用。この環境変数が 1 なら、起動の後に 3 つの経路から 1 行ずつ雑音を出す (stdout に混ざらないことを確かめる)</summary>
    internal const string TestNoiseEnv = "RECIPRO_MCP_TEST_NOISE";

    /// <summary>261211Cl 追加: 入口。終了コード 0 = 正常 (stdin の終わり)、2 = 標準入出力が無い</summary>
    public static int Run(string[] args)
    {
        if (!TryOpenProtocolStreams(out var input, out var output, out var why))
        {
            try { Console.Error.WriteLine($"ReciPro --mcp: {why}. Start it from an MCP client (stdio)."); } catch { }
            return 2;
        }
        MathNetProviderManager.Initialize(); // 通常の起動と同じ provider の条件 (Program.Main を参照)
        // 計算は利用者の作業の邪魔をしない優先度で (設計 §4)。Idle だと混んだ機械で job_status の応答まで止まりうるので BelowNormal
        try { Process.GetCurrentProcess().PriorityClass = ProcessPriorityClass.BelowNormal; } catch (Exception e) { Console.Error.WriteLine($"[recipro-mcp] priority: {e.Message}"); }

        if (Environment.GetEnvironmentVariable(TestNoiseEnv) == "1")
            EmitTestNoise();

        var options = new McpServerOptions
        {
            ServerInfo = new Implementation { Name = "recipro", Title = "ReciPro", Version = Version.VersionAndDate },
            Capabilities = new ServerCapabilities { Tools = new ToolsCapability() },
            ServerInstructions = McpToolCatalog.ServerInstructions,
            Handlers = new McpServerHandlers
            {
                ListToolsHandler = (request, ct) => ValueTask.FromResult(new ListToolsResult { Tools = McpToolCatalog.Tools }),
                CallToolHandler = (request, ct) => McpToolCatalog.CallAsync(request.Params, ct),
            },
        };
        using var cts = new CancellationTokenSource();
        var transport = new StreamServerTransport(input, output, "recipro");
        var server = McpServer.Create(transport, options);
        // try { server.RunAsync(cts.Token).GetAwaiter().GetResult(); } // 261212Ch 変更前
        server.RunAsync(cts.Token).GetAwaiter().GetResult(); // 261212Ch
        // finally { McpJobs.CancelAll(); } // 261212Ch 接続終了後もワーカーは計算を続ける。
        return 0;
    }

    #region 標準入出力
    const int StdInput = -10, StdOutput = -11, StdError = -12;
    const uint DuplicateSameAccess = 2;

    [LibraryImport("kernel32.dll", SetLastError = true)]
    private static partial nint GetStdHandle(int nStdHandle);

    [LibraryImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool SetStdHandle(int nStdHandle, nint hHandle);

    [LibraryImport("kernel32.dll")]
    private static partial nint GetCurrentProcess();

    [LibraryImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool DuplicateHandle(nint hSourceProcessHandle, nint hSourceHandle, nint hTargetProcessHandle,
        out nint lpTargetHandle, uint dwDesiredAccess, [MarshalAs(UnmanagedType.Bool)] bool bInheritHandle, uint dwOptions);

    // C ランタイム (ucrtbase)。.NET の実行時と、動的に CRT を結ぶ native DLL が共有する
    [LibraryImport("ucrtbase.dll")]
    private static partial int _dup2(int fd1, int fd2);

    [LibraryImport("ucrtbase.dll", StringMarshalling = StringMarshalling.Utf8)]
    private static partial int _open(string filename, int oflag);

    [LibraryImport("ucrtbase.dll", StringMarshalling = StringMarshalling.Utf8)]
    private static partial int puts(string s);

    [LibraryImport("ucrtbase.dll")]
    private static partial int fflush(nint stream);

    /// <summary>stderr が無いときの行き先 (NUL)。プロセスの終わりまで閉じない</summary>
    static SafeFileHandle nulHandle;

    /// <summary>261211Cl 追加: 親から継いだ stdout を複製して MCP 専用の出力にし、ほかの経路をすべて stderr (無ければ NUL) へ向ける。
    /// native の DLL を読み込む前に呼ぶこと (静的に CRT を結んだ DLL は、読み込まれたときの Win32 の標準出力を使う)。</summary>
    static bool TryOpenProtocolStreams(out Stream input, out Stream output, out string why)
    {
        (input, output, why) = (null, null, null);
        var hOut = GetStdHandle(StdOutput);
        var hIn = GetStdHandle(StdInput);
        if (hOut is 0 or -1 || hIn is 0 or -1) { why = "no standard input/output handles"; return false; }

        // 1. MCP 専用の出力 = stdout の複製 (この後で fd 1 が元のハンドルを閉じても生きている)
        var proc = GetCurrentProcess();
        if (!DuplicateHandle(proc, hOut, proc, out var hProto, 0, false, DuplicateSameAccess))
        { why = $"DuplicateHandle failed ({Marshal.GetLastPInvokeError()})"; return false; }

        // 2. Win32 の標準出力 → stderr (無ければ NUL)
        var hErr = GetStdHandle(StdError);
        if (hErr is 0 or -1)
        {
            nulHandle = File.OpenHandle("NUL", FileMode.Open, FileAccess.Write, FileShare.ReadWrite);
            hErr = nulHandle.DangerousGetHandle();
        }
        SetStdHandle(StdOutput, hErr);

        // 3. C ランタイムの fd 1 → fd 2 (fd 2 が開いていなければ NUL)
        try
        {
            if (_dup2(2, 1) != 0)
            {
                var fd = _open("NUL", 1 /* _O_WRONLY */);
                if (fd >= 0) _dup2(fd, 1);
            }
        }
        catch (Exception e) when (e is DllNotFoundException or EntryPointNotFoundException) { }

        // 4. .NET の Console.Out と、Console へ書く Trace の聞き手 → stderr
        Console.SetOut(Console.Error);
        foreach (var l in Trace.Listeners.OfType<ConsoleTraceListener>().ToArray())
            Trace.Listeners.Remove(l);

        input = new FileStream(new SafeFileHandle(hIn, false), FileAccess.Read, 1);
        output = new FileStream(new SafeFileHandle(hProto, true), FileAccess.Write, 1);
        return true;
    }

    /// <summary>261211Cl 追加: 試験用の雑音。どれも stdout に出てはいけない</summary>
    static void EmitTestNoise()
    {
        Console.WriteLine("recipro-mcp-test-noise: managed Console.Out");
        using (var fs = new FileStream(new SafeFileHandle(GetStdHandle(StdOutput), false), FileAccess.Write, 1))
            fs.Write("recipro-mcp-test-noise: Win32 STD_OUTPUT_HANDLE\n"u8);
        try { puts("recipro-mcp-test-noise: CRT stdout"); fflush(0); }
        catch (Exception e) when (e is DllNotFoundException or EntryPointNotFoundException) { }
    }
    #endregion
}
