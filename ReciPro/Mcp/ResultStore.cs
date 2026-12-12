using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace ReciPro.Mcp;

/// <summary>261211Cl 追加: 成果物 1 つ (manifest の artifacts の 1 行)</summary>
internal sealed record McpArtifact(string Id, string Role, string Mime, string RelativePath, long Bytes, string Sha256, JsonObject Meta = null)
{
    public JsonObject ToJson()
    {
        var o = new JsonObject { ["id"] = Id, ["role"] = Role, ["mime"] = Mime, ["relative_path"] = RelativePath, ["bytes"] = Bytes, ["sha256"] = Sha256 };
        if (Meta != null) foreach (var kv in Meta) o[kv.Key] = kv.Value?.DeepClone();
        return o;
    }
}

/// <summary>261211Cl 追加: 数表 (job_result でページに分けて返す)。列は {name,type,unit}</summary>
internal sealed record McpTable((string Name, string Type, string Unit)[] Columns, List<object[]> Rows);

/// <summary>261211Cl 追加: 仕事の成果物の保存先と manifest の確定 (設計 §9.2)。
/// 既定は %LOCALAPPDATA%\ReciPro\Mcp\jobs\&lt;job_id&gt;\ (環境変数 RECIPRO_MCP_HOME で変えられる。試験が空の一時領域を使うため)。
/// 書いている間は「.partial」の名で、全部を閉じてハッシュを取ってから正式の名にし、manifest を最後に書く</summary>
internal static class ResultStore
{
    internal const string HomeEnv = "RECIPRO_MCP_HOME";

    public static string Home
    {
        get
        {
            var env = Environment.GetEnvironmentVariable(HomeEnv);
            // return !string.IsNullOrEmpty(env) ? env // 261211Cl 変更前 (codex 査読 r_usability2: 相対パスだと、show_result が起こす窓が別の作業フォルダーから読もうとした)
            return !string.IsNullOrEmpty(env) ? Path.GetFullPath(env) // 261211Cl 変更
                : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ReciPro", "Mcp");
        }
    }

    public static string JobDirectory(string jobId) => Path.Combine(Home, "jobs", jobId);

    /// <summary>return_policy (by_origin / all / strict)。設定ファイル (RECIPRO_MCP_HOME\settings.json) だけで変える (MCP からは変えられない)。応答ごとに 1 回読む (呼ぶ側が値を渡し回す)。
    /// 261211Cl 変更 (作者の回答 12-11): strict を足した。利用者のファイルから作ったものについて、all = 全部、by_origin (既定) = 化学式・空間群・格子と計算の条件・寸法まで、
    /// strict = ID・由来・席の数・ADP の有無・注記の符号だけ。公開のデータだけの結果はどれでも全部</summary>
    public static string ReturnPolicy
    {
        get
        {
            // 261211Cl 変更前 (codex2 査読 r_import: 読めないときは by_origin に戻っていた。strict の設定を書き換え中に読むと、その瞬間だけ化学式・格子が出る)
            // try
            // {
            //     var path = Path.Combine(Home, "settings.json");
            //     if (File.Exists(path) && JsonNode.Parse(File.ReadAllText(path))?["return_policy"]?.GetValue<string>() is var v && v is "all" or "strict") return v;
            // }
            // catch (Exception e) { Console.Error.WriteLine($"[recipro-mcp] settings.json: {e.Message}"); }
            // return "by_origin";
            // 261211Cl 変更: ファイルが無い・項目が無いときだけ既定 (by_origin)。ファイルが読めない・知らない値のときは安全側 (strict)
            var path = Path.Combine(Home, "settings.json");
            try
            {
                if (!File.Exists(path) || JsonNode.Parse(File.ReadAllText(path))?["return_policy"] is not { } node) return "by_origin";
                if (node.GetValue<string>() is var v && v is "all" or "strict" or "by_origin") return v;
                Console.Error.WriteLine("[recipro-mcp] settings.json: unknown return_policy; using strict.");
            }
            catch (Exception e) { Console.Error.WriteLine($"[recipro-mcp] settings.json could not be read ({e.GetType().Name}); using strict."); }
            return "strict";
        }
    }

    /// <summary>成果物を書く。書き終えてから正式の名にする</summary>
    public static McpArtifact Write(string dir, string id, string role, string mime, string fileName, byte[] bytes, JsonObject meta = null)
    {
        Directory.CreateDirectory(dir);
        var final = Path.Combine(dir, fileName);
        var partial = final + ".partial";
        File.WriteAllBytes(partial, bytes);
        File.Move(partial, final, overwrite: false);
        return new McpArtifact(id, role, mime, fileName, bytes.Length, Convert.ToHexStringLower(SHA256.HashData(bytes)), meta);
    }

    public static McpArtifact WriteCsv(string dir, string id, McpTable table, string fileName)
    {
        var inv = System.Globalization.CultureInfo.InvariantCulture;
        var sb = new StringBuilder();
        // sb.AppendJoin(',', table.Columns.Select(c => string.IsNullOrEmpty(c.Unit) ? c.Name : $"{c.Name} ({c.Unit})")).Append('\n'); // 261211Cl 変更前 (codex2 査読: コンマを含む欄を引用していなかった)
        // foreach (var r in table.Rows)
        //     sb.AppendJoin(',', r.Select(v => v switch { double d => d.ToString("R", inv), IFormattable f => f.ToString(null, inv), _ => v?.ToString() })).Append('\n');
        // 261211Cl 変更: RFC 4180 の引用 (コンマ・二重引用符・改行を含む欄は "…" で囲み、" は "" に)
        static string quote(string s) => s != null && s.AsSpan().IndexOfAny(",\"\r\n") >= 0 ? "\"" + s.Replace("\"", "\"\"") + "\"" : s;
        sb.AppendJoin(',', table.Columns.Select(c => quote(string.IsNullOrEmpty(c.Unit) ? c.Name : $"{c.Name} ({c.Unit})"))).Append('\n');
        foreach (var r in table.Rows)
            sb.AppendJoin(',', r.Select(v => quote(v switch { double d => d.ToString("R", inv), IFormattable f => f.ToString(null, inv), _ => v?.ToString() }))).Append('\n');
        var meta = new JsonObject { ["columns"] = new JsonArray([.. table.Columns.Select(c => (JsonNode)new JsonObject { ["name"] = c.Name, ["type"] = c.Type, ["unit"] = c.Unit })]), ["rows"] = table.Rows.Count };
        return Write(dir, id, "table", "text/csv", fileName, Encoding.UTF8.GetBytes(sb.ToString()), meta);
    }

    // 261211Cl 変更前 (codex2 査読 #6: 配列全体のバイト列の写しを作っていた。WriteNpy へ)
    // /// <summary>261211Cl 追加: NumPy の .npy (版 1.0、little-endian、C の順) のバイト列。data は float[] か double[]</summary>
    // public static byte[] Npy(Array data, int[] shape)
    // {
    //     var (descr, size) = data switch { float[] => ("<f4", 4), double[] => ("<f8", 8), _ => throw new ArgumentException("float[] or double[]", nameof(data)) };
    //     if (shape.Aggregate(1L, (a, b) => a * b) != data.Length) throw new ArgumentException("shape does not match the data length", nameof(shape));
    //     if (!BitConverter.IsLittleEndian) throw new PlatformNotSupportedException("big-endian");
    //     var header = $"{{'descr': '{descr}', 'fortran_order': False, 'shape': ({string.Join(", ", shape)}{(shape.Length == 1 ? "," : "")}), }}";
    //     header += new string(' ', (64 - (10 + header.Length + 1) % 64) % 64) + "\n"; // 頭の長さ (改行まで) を 64 の倍数に
    //     var head = Encoding.ASCII.GetBytes(header);
    //     var bytes = new byte[10 + head.Length + (long)data.Length * size];
    //     bytes[0] = 0x93; "NUMPY"u8.CopyTo(bytes.AsSpan(1)); bytes[6] = 1; bytes[7] = 0;
    //     BitConverter.TryWriteBytes(bytes.AsSpan(8), (ushort)head.Length);
    //     head.CopyTo(bytes, 10);
    //     Buffer.BlockCopy(data, 0, bytes, 10 + head.Length, data.Length * size);
    //     return bytes;
    // }

    /// <summary>261211Cl 追加: NumPy の .npy (版 1.0、little-endian、C の順) を書く。data は float[] か double[]。頭と本体を少しずつ書き、ハッシュも書きながら取る
    /// (配列全体の写しを作らない)。書き終えてから正式の名にする</summary>
    public static McpArtifact WriteNpy(string dir, string id, string role, string fileName, Array data, int[] shape, JsonObject meta = null)
    {
        var descr = data switch { float[] => "<f4", double[] => "<f8", _ => throw new ArgumentException("float[] or double[]", nameof(data)) };
        if (shape.Aggregate(1L, (a, b) => a * b) != data.LongLength) throw new ArgumentException("shape does not match the data length", nameof(shape));
        if (!BitConverter.IsLittleEndian) throw new PlatformNotSupportedException("big-endian");
        var header = $"{{'descr': '{descr}', 'fortran_order': False, 'shape': ({string.Join(", ", shape)}{(shape.Length == 1 ? "," : "")}), }}";
        header += new string(' ', (64 - (10 + header.Length + 1) % 64) % 64) + "\n"; // 頭の長さ (改行まで) を 64 の倍数に
        var head = Encoding.ASCII.GetBytes(header);
        var pre = new byte[10];
        pre[0] = 0x93; "NUMPY"u8.CopyTo(pre.AsSpan(1)); pre[6] = 1; pre[7] = 0;
        BitConverter.TryWriteBytes(pre.AsSpan(8), (ushort)head.Length);

        Directory.CreateDirectory(dir);
        var final = Path.Combine(dir, fileName);
        var partial = final + ".partial";
        using var sha = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        long length;
        using (var fs = new FileStream(partial, FileMode.CreateNew, FileAccess.Write, FileShare.None, 1 << 20))
        {
            void put(ReadOnlySpan<byte> s) { fs.Write(s); sha.AppendData(s); }
            put(pre); put(head);
            const int chunk = 1 << 22; // 要素の数
            for (long o = 0; o < data.LongLength; o += chunk)
            {
                var n = (int)Math.Min(chunk, data.LongLength - o);
                if (data is float[] f) put(MemoryMarshal.AsBytes(f.AsSpan((int)o, n)));
                else put(MemoryMarshal.AsBytes(((double[])data).AsSpan((int)o, n)));
            }
            length = fs.Length;
        }
        File.Move(partial, final, overwrite: false);
        return new McpArtifact(id, role, "application/x-npy", fileName, length, Convert.ToHexStringLower(sha.GetHashAndReset()), meta);
    }

    /// <summary>manifest.json を最後に確定する</summary>
    public static void CommitManifest(string dir, JsonObject manifest)
    {
        var path = Path.Combine(dir, "manifest.json");
        // File.WriteAllText(path + ".partial", manifest.ToJsonString(new JsonSerializerOptions { WriteIndented = true, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping })); // 261212Cl 変更前 (2 行)
        // File.Move(path + ".partial", path, overwrite: true);
        Replace(path, Encoding.UTF8.GetBytes(manifest.ToJsonString(new JsonSerializerOptions { WriteIndented = true, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping }))); // 261212Cl
    }

    /// <summary>261212Cl 追加: 「.partial」に書いてから置き換える。ほかのプログラム (ウイルス対策・閲覧) が一瞬開いているだけで計算の結果や状態を失わないよう、2 秒ほどやり直す</summary>
    // internal static void Replace(string path, byte[] bytes) // 261212Ch 変更前
    internal static void Replace(string path, byte[] bytes, bool retry = true) // 261212Ch: 進捗は次回の通知に任せる
    {
        for (int i = 0; ; i++)
            try
            {
                File.WriteAllBytes(path + ".partial", bytes);
                File.Move(path + ".partial", path, overwrite: true);
                return;
            }
            catch (Exception e) when (retry && i < 20 && e is IOException or UnauthorizedAccessException) { System.Threading.Thread.Sleep(100); }
    }

    /// <summary>261212Cl 追加: ファイルの SHA-256。プロセスの間はファイルが変わらない前提で 1 回だけ数える (単一ファイル版の exe は 200 MB を超える)。無ければ null</summary>
    static readonly System.Collections.Concurrent.ConcurrentDictionary<string, string> fileSha = new(StringComparer.OrdinalIgnoreCase);
    static string FileSha(string path) => string.IsNullOrEmpty(path) || !File.Exists(path) ? null
        : fileSha.GetOrAdd(path, p => { using var fs = File.OpenRead(p); return Convert.ToHexStringLower(SHA256.HashData(fs)); });

    /// <summary>manifest の software の欄: アプリ・核の版、native の DLL と SHA-256、OS・CPU・.NET・SDK</summary>
    /// <remarks>261212Cl: 管理 DLL の SHA-256 と exe の SHA-256 を足した。単一ファイル版では DLL が exe の中にあり
    /// Location が空なので、DLL の sha256 は書かず bundled = true とし、exe の sha256 が中身ごと特定する。</remarks>
    public static JsonObject Software()
    {
        // static JsonObject asm(Assembly a) => new()
        // {
        //     ["name"] = a.GetName().Name,
        //     ["file_version"] = a.GetCustomAttribute<AssemblyFileVersionAttribute>()?.Version,
        //     ["informational_version"] = a.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion,
        //     ["mvid"] = a.ManifestModule.ModuleVersionId.ToString(),
        // };
#pragma warning disable IL3000 // 単一ファイル版で Location が空になるのは承知の上 (bundled で区別する)
        static JsonObject asm(Assembly a)
        {
            var o = new JsonObject
            {
                ["name"] = a.GetName().Name,
                ["file_version"] = a.GetCustomAttribute<AssemblyFileVersionAttribute>()?.Version,
                ["informational_version"] = a.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion,
                ["mvid"] = a.ManifestModule.ModuleVersionId.ToString(),
            };
            if (string.IsNullOrEmpty(a.Location)) o["bundled"] = true;
            else if (FileSha(a.Location) is { } s) o["sha256"] = s;
            return o;
        }
#pragma warning restore IL3000
        var native = new JsonObject { ["enabled"] = NativeWrapper.Enabled };
        if (NativeWrapper.Enabled && NativeWrapper.LoadedNativeLibrary is { } lib)
        {
            native["library"] = lib;
            // var p = Path.Combine(AppContext.BaseDirectory, lib);
            // if (File.Exists(p)) native["sha256"] = Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(p)));
            if (FileSha(Path.Combine(AppContext.BaseDirectory, lib)) is { } s) native["sha256"] = s; // 261212Cl 1 回だけ数える
        }
        else
        {
            native["backend"] = "managed";
            native["reason"] = NativeWrapper.DisabledByRequest ? "disabled by CRYSTALLOGRAPHY_NATIVE_FLAVOR=none" : NativeWrapper.LastLoadError;
        }
        return new JsonObject
        {
            ["recipro"] = Version.VersionAndDate,
            ["app"] = asm(typeof(ResultStore).Assembly),
            ["core"] = asm(typeof(Crystal).Assembly),
            ["mcp_sdk"] = asm(typeof(ModelContextProtocol.Server.McpServer).Assembly),
            ["native"] = native,
            // 261212Cl 追加: 起動した exe (名前だけ。場所は書かない)
            ["executable"] = new JsonObject { ["name"] = Path.GetFileName(Environment.ProcessPath), ["sha256"] = FileSha(Environment.ProcessPath) },
            ["os"] = RuntimeInformation.OSDescription,
            ["arch"] = RuntimeInformation.ProcessArchitecture.ToString(),
            ["dotnet"] = RuntimeInformation.FrameworkDescription,
            ["processor_count"] = Environment.ProcessorCount,
            ["process_priority"] = Process.GetCurrentProcess().PriorityClass.ToString(),
        };
    }
}
