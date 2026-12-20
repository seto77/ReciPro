using System.Text;
using System.Text.Json;
using Crystallography.Mcp;
using Crystallography.Mcp.Setup; // 261218Cl 変更: 旧 ReciPro.Mcp.Setup
using Xunit;

namespace ReciPro.Tests;

// 261213Ch 追加。クライアントの実設定を参照しない。テストごとに独立したルートを渡す。
public sealed class McpSetupTests : IDisposable
{
    /// <summary>261218Cl 追加: 登録の処理はアプリの設定を受ける (ReciPro と同じ値)</summary>
    static readonly McpRegistration App = new("recipro", "ReciPro", "ReciPro.exe", ["AMCSD.cdb4"]);

    private const string Old = @"D:\旧版\ReciPro.exe";
    private const string New = @"D:\実験 🧪\O'Brien\ReciPro.exe";
    private readonly DirectoryInfo root = Directory.CreateTempSubdirectory("recipro_setup_");
    private readonly string exe = McpServerProcess.ExePath;

    // 261213Ch 追加
    public void Dispose() => root.Delete(true);

    // 261213Ch 追加
    private string Fixture(string relative, string value)
    {
        string file = Path.GetFullPath(relative, root.FullName);
        Directory.CreateDirectory(Path.GetDirectoryName(file));
        File.WriteAllText(file, value);
        return file;
    }

    // 261213Ch 追加。適用しなければ控えも残さない。控えから一字一句復元できる。
    [Theory]
    [InlineData(0, ".claude.json", "{\"projects\":{\"x\":{\"mcpServers\":{}}}}")]
    [InlineData(1, ".codex/config.toml", "")]
    [InlineData(1, ".codex/config.toml", "# secret\n[mcp_servers.other]\ncommand='other'\n")]
    [InlineData(2, "AppData/Roaming/Claude/claude_desktop_config.json", "{}")]
    [InlineData(2, "AppData/Local/Packages/Claude_test/LocalCache/Roaming/Claude/claude_desktop_config.json", "{}")]
    [InlineData(2, "AppData/Local/Claude-Data/claude_test/claude_desktop_config.json", "{}")]
    [InlineData(3, ".gemini/config/mcp_config.json", "{\n  \"mcpServers\": {}\n}\n")] // 261220Cl 追加: Google Antigravity
    [InlineData(3, ".gemini/config/mcp_config.json", "")] // 261220Cl 追加: 空のファイル
    public void Lifecycle(int id, string relative, string value)
    {
        var client = (Client)id;
        var file = Fixture(relative, value);
        var home = root.FullName;
        var add = McpSetup.Plan(App, client, exe, home: home);
        Assert.Equal(SetupState.Add, add.State);
        Assert.Equal(file, add.FileName);
        Assert.True(add.CanRegister);
        Assert.Equal(value, File.ReadAllText(file));
        Assert.Single(Directory.GetFiles(Path.GetDirectoryName(file)));
        Assert.True(McpSetup.Apply(add, out var backup, home));
        Assert.Matches(@"\.recipro-backup-\d{8}-\d{6}$", backup);
        Assert.Equal(value, File.ReadAllText(backup));
        Assert.Equal(add.Proposed, File.ReadAllBytes(file));
        var same = McpSetup.Plan(App, client, exe, home: home);
        Assert.Equal(SetupState.Registered, same.State);
        Assert.True(same.CanRemove);
        Assert.True(McpSetup.Apply(same, out var none, home));
        Assert.Null(none);
        File.Delete(backup);
        File.WriteAllBytes(file, Registration.Edit(App, same.Original, id == 1, Old, out _));
        var update = McpSetup.Plan(App, client, exe, home: home);
        Assert.Equal(SetupState.Update, update.State);
        Assert.True(update.CanRemove);
        Assert.Equal(Old, update.Current);
        Assert.True(McpSetup.Apply(update, out backup, home));
        Assert.Equal(update.Original, File.ReadAllBytes(backup));
        File.Delete(backup);
        var remove = McpSetup.Plan(App, client, exe, true, home);
        Assert.True(McpSetup.Apply(remove, out backup, home));
        var missing = McpSetup.Plan(App, client, exe, true, home);
        Assert.Equal(SetupState.Add, missing.State);
        Assert.True(McpSetup.Apply(missing, out none, home));
        Assert.Null(none);
        Assert.Equal(remove.Original, File.ReadAllBytes(backup));
        Assert.Empty(Directory.GetFiles(Path.GetDirectoryName(file), "*.tmp"));
    }

    // 261213Ch 追加。改行、BOM、コメント、非 BMP 文字を含む元の書式。
    [Theory]
    [InlineData(false, "\n", false)]
    [InlineData(false, "\r\n", true)]
    [InlineData(true, "\n", true)]
    [InlineData(true, "\r\n", false)]
    public void Preserve(bool toml, string nl, bool bom)
    {
        var other = toml ? "# 日本語 🧪\n[mcp_servers.other]\ncommand='unchanged' # fake-secret\n" :
            "  {\n\t\"mcpServers\": {\n\t\t\"other\" : { \"env\": { \"key\":\"fake-secret\" } }\n\t}\n}\n";
        byte[] original = [.. bom ? Encoding.UTF8.GetPreamble() : Array.Empty<byte>(), .. Encoding.UTF8.GetBytes(other.Replace("\n", nl))];
        var added = Registration.Edit(App, original, toml, Old, out var first);
        Assert.Null(first.Command);
        var updated = Registration.Edit(App, added, toml, New, out var before);
        Assert.Equal(Old, before.Command);
        Assert.Same(updated, Registration.Edit(App, updated, toml, New, out var current));
        Assert.Equal(New, current.Command);
        var removed = Registration.Edit(App, updated, toml, null, out _, true);
        Assert.True(toml ? removed.AsSpan().StartsWith(original) : removed.SequenceEqual(original));
        Assert.DoesNotContain("recipro", Encoding.UTF8.GetString(removed));
        Assert.DoesNotContain("\r\r", Encoding.UTF8.GetString(updated));
    }

    // 261213Ch 追加
    [Fact]
    public void TomlComments()
    {
        const string start = "# 🧪\r\n[mcp_servers.recipro] # keep\r\n# about this\r\ncommand = ";
        const string end = " # path\r\nargs = [\r\n  '--mcp', # embedded\r\n] # args\r\n# next\r\n[b]\r\nkey = 'secret'";
        var original = Encoding.UTF8.GetBytes(start + "'" + Old + "'" + end);
        var changed = Registration.Edit(App, original, true, New, out _);
        Assert.StartsWith(start, Encoding.UTF8.GetString(changed));
        Assert.EndsWith(end, Encoding.UTF8.GetString(changed));
        var removed = Encoding.UTF8.GetString(Registration.Edit(App, changed, true, null, out _, true));
        Assert.EndsWith("# next\r\n[b]\r\nkey = 'secret'", removed);
        Assert.Contains("# keep", removed);
        Assert.Contains("# path", removed);
        Assert.Contains("# args", removed);
        Assert.Contains("# embedded", removed);
    }

    // 261213Ch 追加
    [Theory]
    [InlineData("", "")]
    [InlineData("\"a\":1,", "")]
    [InlineData("", ",\"b\":2")]
    [InlineData("\"a\":1,", ",\"b\":2")]
    public void ClaudeCliShape(string left, string right)
    {
        var s = "{\"mcpServers\":{" + left + "\"recipro\":{\"type\":\"stdio\",\"command\":\"D:\\\\ReciPro.exe\",\"args\":[\"--mcp\"],\"env\":{}}" + right + "}}";
        var updated = Registration.Edit(App, Encoding.UTF8.GetBytes(s), false, New, out _);
        var removed = Registration.Edit(App, updated, false, null, out _, true);
        using var doc = JsonDocument.Parse(removed);
        Assert.Equal((left.Length > 0 ? 1 : 0) + (right.Length > 0 ? 1 : 0), doc.RootElement.GetProperty("mcpServers").EnumerateObject().Count());
    }

    // 261213Ch 追加。別の command / args は追加の設定の有無によらず競合。
    [Theory]
    [InlineData(false, "other.exe", "--mcp")]
    [InlineData(true, "other.exe", "--mcp")]
    [InlineData(false, "ReciPro.exe", "--other")]
    [InlineData(true, "ReciPro.exe", "--other")]
    public void ForeignSettings(bool toml, string command, string arg)
    {
        string text = toml
            ? $"[mcp_servers.recipro]\ncommand='D:\\{command}'\nargs=['{arg}']\nenabled=true"
            : "{\"mcpServers\":{\"recipro\":{\"command\":\"D:\\\\" + command + "\",\"args\":[\"" + arg + "\"],\"disabled\":true}}}";
        var file = Fixture(toml ? ".codex/config.toml" : ".claude.json", text);
        foreach (var remove in new[] { false, true })
        {
            var plan = McpSetup.Plan(App, toml ? Client.Codex : Client.ClaudeCode, exe, remove, root.FullName);
            Assert.Equal(SetupState.Conflict, plan.State);
            Assert.Null(plan.Current);
            Assert.False(McpSetup.Apply(plan, out _, root.FullName));
        }
        Assert.Equal(text, File.ReadAllText(file));
    }

    // 261213Ch 追加。更新前後とも解除不可。元の値と同じ文字列を別の欄にも入れて置換範囲を検査する。
    [Theory]
    [InlineData(0, "\"env\":{\"RECIPRO_MCP_HOME\":\"D:\\\\data\"}")]
    [InlineData(2, "\"env\":{\"TOKEN\":\"fake-secret\"}, \"disabled\":true")]
    [InlineData(0, "\"type\":\"http\"")]
    [InlineData(1, "enabled = false\nstartup_timeout_sec = 60\n")]
    [InlineData(1, "[mcp_servers.recipro.env]\nRECIPRO_MCP_HOME = 'D:\\data'\n")]
    [InlineData(1, "[mcp_servers.recipro.env]\nRECIPRO_MCP_HOME = 'D:\\data'\n", true)]
    [InlineData(1, "[mcp_servers.recipro.tools.x]\napproval_mode = 'approve'\n")]
    [InlineData(1, "[mcp_servers.recipro.tools.x]\napproval_mode = 'approve'\n", true)]
    public void ExtraSettings(int id, string extra, bool childFirst = false)
    {
        var client = (Client)id;
        string prefix, suffix, originalCommand, newCommand;
        if (client == Client.Codex)
        {
            prefix = "# 🧪 日本語\n" + (childFirst ? extra : "") + "[mcp_servers.recipro]\ncommand  = ";
            suffix = "  # keep\nargs = ['--mcp']\n" + (childFirst ? "" : extra) +
                "[mcp_servers.other]\ncommand = '" + Old + "'\n";
            originalCommand = "'" + Old + "'";
            newCommand = "\"" + exe.Replace("\\", "\\\\") + "\"";
        }
        else
        {
            originalCommand = JsonSerializer.Serialize(Old);
            newCommand = JsonSerializer.Serialize(exe);
            prefix = "{ \"mcpServers\": {\"other\":{\"command\":" + originalCommand + "},\n\"recipro\": {" + extra + ",\n\"command\" : ";
            suffix = ", \"args\" : [\"--mcp\"]}}}\n";
        }
        string relative = id switch { 0 => ".claude.json", 1 => ".codex/config.toml", _ => "AppData/Roaming/Claude/claude_desktop_config.json" };
        var file = Fixture(relative, "");
        byte[] original = [.. Encoding.UTF8.Preamble, .. Encoding.UTF8.GetBytes((prefix + originalCommand + suffix).Replace("\n", "\r\n"))];
        byte[] expected = [.. Encoding.UTF8.Preamble, .. Encoding.UTF8.GetBytes((prefix + newCommand + suffix).Replace("\n", "\r\n"))];
        File.WriteAllBytes(file, original);
        foreach (var state in new[] { SetupState.Update, SetupState.Registered })
        {
            var plan = McpSetup.Plan(App, client, exe, home: root.FullName);
            Assert.Equal(state, plan.State);
            Assert.Equal(state == SetupState.Update ? Old : exe, plan.Current);
            Assert.False(plan.CanRemove);
            Assert.Equal(expected, plan.Proposed);
            var remove = McpSetup.Plan(App, client, exe, true, root.FullName);
            Assert.Equal(state, remove.State);
            Assert.Same(remove.Original, remove.Proposed);
            Assert.False(McpSetup.Apply(remove, out var none, root.FullName));
            Assert.Null(none);
            Assert.Equal(plan.Original, File.ReadAllBytes(file));
            Assert.True(McpSetup.Apply(plan, out var backup, root.FullName));
            if (state == SetupState.Update) Assert.Equal(original, File.ReadAllBytes(backup));
            else Assert.Null(backup);
            Assert.Equal(expected, File.ReadAllBytes(file));
        }
    }

    // 261213Ch 追加
    [Theory]
    [InlineData(false, "{")]
    [InlineData(false, "{\"mcpServers\":{},\"mcpServers\":{}}")]
    [InlineData(false, "{\"mcpServers\":null}")]
    [InlineData(false, "{\"mcpServers\":{\"recipro\":{\"command\":\"D:\\\\other.exe\",\"args\":[\"--mcp\"]}}}")]
    [InlineData(false, "{\"mcpServers\":{\"recipro\":{\"command\":\"D:\\\\ReciPro.exe\",\"args\":[\"--mcp\",\"extra\"]}}}")]
    [InlineData(true, "[broken")]
    [InlineData(true, "a=1\na=2")]
    [InlineData(true, "mcp_servers.recipro.command='D:\\ReciPro.exe'\nmcp_servers.recipro.args=['--mcp']")]
    [InlineData(true, "mcp_servers.recipro={command='D:\\ReciPro.exe',args=['--mcp']}")]
    public void Refuse(bool toml, string text)
    {
        var file = Fixture(toml ? ".codex/config.toml" : ".claude.json", text);
        var plan = McpSetup.Plan(App, toml ? Client.Codex : Client.ClaudeCode, exe, home: root.FullName);
        Assert.True(plan.State is SetupState.Conflict or SetupState.Invalid);
        Assert.False(McpSetup.Apply(plan, out _, root.FullName));
        Assert.Equal(text, File.ReadAllText(file));
    }

    // 261213Ch 追加
    [Fact]
    public void ConcurrentEdit()
    {
        var file = Fixture(".claude.json", "{}");
        var plan = McpSetup.Plan(App, Client.ClaudeCode, exe, home: root.FullName);
        File.WriteAllText(file, "{\"external\":true}");
        Assert.False(McpSetup.Apply(plan, out var backup, root.FullName));
        Assert.Null(backup);
        Assert.Equal("{\"external\":true}", File.ReadAllText(file));
        Assert.Single(root.GetFiles());
    }

    // 261213Ch 追加
    [Fact]
    public void BlockedReplace()
    {
        var file = Fixture(".claude.json", "{}");
        var plan = McpSetup.Plan(App, Client.ClaudeCode, exe, home: root.FullName);
        using var locked = File.Open(file, FileMode.Open, FileAccess.Read, FileShare.Read);
        Assert.False(McpSetup.Apply(plan, out _, root.FullName));
        Assert.Equal("{}", File.ReadAllText(file));
        Assert.Single(root.GetFiles());
    }

    // 261213Ch 追加
    [Fact]
    public void TempOnlyRemoval()
    {
        var temp = Fixture("ReciPro.exe", "");
        Fixture("AMCSD.cdb4", "");
        Assert.False(McpSetup.CanRegister(App, temp));
        var file = Fixture(".claude.json", "{}");
        Assert.False(McpSetup.Apply(McpSetup.Plan(App, Client.ClaudeCode, temp, home: root.FullName), out _, root.FullName));
        File.WriteAllBytes(file, Registration.Edit(App, "{}"u8.ToArray(), false, Old, out _));
        Assert.True(McpSetup.Apply(McpSetup.Plan(App, Client.ClaudeCode, temp, true, root.FullName), out _, root.FullName));
    }

    // 261213Ch 追加
    [Fact]
    public void Links()
    {
        var target = Fixture("real/config.toml", "# private");
        var link = Path.Combine(root.FullName, ".codex");
        try { Directory.CreateSymbolicLink(link, Path.GetDirectoryName(target)); }
        catch (IOException e) when ((e.HResult & 0xffff) == 1314) { return; } // リンクの作成権限のない PC
        try
        {
            Assert.Equal(SetupState.Invalid, McpSetup.Plan(App, Client.Codex, exe, home: root.FullName).State);
            File.CreateSymbolicLink(Path.Combine(root.FullName, ".claude.json"), target);
            Assert.Equal(SetupState.Invalid, McpSetup.Plan(App, Client.ClaudeCode, exe, home: root.FullName).State);
            Assert.Equal("# private", File.ReadAllText(target));
        }
        finally { Directory.Delete(link); }
    }

    // 261217Cl 追加。exe のパスの途中のリンク (OneDrive のデスクトップ・C:\tmp のジャンクションなど) では登録を拒まない。
    // 以前は 3 つのクライアントすべてが Invalid になった。試験用の置き場は一時フォルダーの中なので、ジャンクションは exe の隣に作る。
    [Fact]
    public void ExeBehindJunction()
    {
        var link = Junction(Path.GetDirectoryName(exe));
        if (link == null) return;
        try
        {
            Assert.NotEqual(0, (int)(File.GetAttributes(link) & FileAttributes.ReparsePoint));
            var viaLink = Path.Combine(link, Path.GetFileName(exe));
            Assert.True(McpSetup.CanRegister(App, viaLink));
            var file = Fixture("AppData/Roaming/Claude/claude_desktop_config.json", "{}");
            var add = McpSetup.Plan(App, Client.Desktop, viaLink, home: root.FullName);
            Assert.Equal(SetupState.Add, add.State);
            Assert.True(add.CanRegister);
            Assert.True(McpSetup.Apply(add, out _, root.FullName));
            Assert.Contains(JsonSerializer.Serialize(viaLink), File.ReadAllText(file)); // 書くのはリンクを解かない元のパス
        }
        finally { Directory.Delete(link); } // ジャンクションだけを消す (先は消さない)
    }

    // 261217Cl 追加。一時フォルダーの外のジャンクションでも、先が一時フォルダーなら登録しない (リンクを解いた実体でも見る)。
    [Fact]
    public void JunctionIntoTemp()
    {
        Fixture("ReciPro.exe", "");
        Fixture("AMCSD.cdb4", "");
        var link = Junction(root.FullName);
        if (link == null) return;
        try
        {
            var viaLink = Path.Combine(link, "ReciPro.exe");
            Assert.True(File.Exists(viaLink));
            Assert.False(McpSetup.CanRegister(App, viaLink));
            Fixture(".claude.json", "{}");
            var plan = McpSetup.Plan(App, Client.ClaudeCode, viaLink, home: root.FullName);
            Assert.Equal(SetupState.Add, plan.State);
            Assert.False(plan.CanRegister);
        }
        finally { Directory.Delete(link); }
    }

    // 261217Cl 追加。試験用の置き場 (一時フォルダー) の外、exe のフォルダーの隣にジャンクションを作る。
    // 作れなければ null (手元の事情)。CI では失敗にする (黙って合格させない)。
    private string Junction(string target)
    {
        var link = Path.Combine(Path.GetDirectoryName(Path.GetDirectoryName(exe)), "recipro_junction_" + Guid.NewGuid().ToString("N"));
        using var mk = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("cmd.exe", $"/c mklink /J \"{link}\" \"{target}\"")
            { UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true });
        string output = mk.StandardOutput.ReadToEnd() + mk.StandardError.ReadToEnd();
        mk.WaitForExit();
        if (mk.ExitCode == 0) return link;
        Assert.True(Environment.GetEnvironmentVariable("CI") == null, "mklink /J failed: " + output);
        return null;
    }

    // 261218Cl 追加 (codex2 査読 a5): 2 つのアプリ (ReciPro と PDIndexer を模したもの) が同じ設定ファイルに登録しても、
    // 一方の追加・移動・解除がもう一方の登録を壊さない。同じ原本から作った 2 つの計画は、先に書いた方の後では拒まれる
    [Theory]
    [InlineData(0, ".claude.json", "{\"projects\":{}}")]
    [InlineData(1, ".codex/config.toml", "# keep\n[mcp_servers.other]\ncommand='other'\n")]
    [InlineData(2, "AppData/Roaming/Claude/claude_desktop_config.json", "{}")]
    public void TwoApplicationsShareOneFile(int id, string relative, string value)
    {
        var client = (Client)id;
        var file = Fixture(relative, value);
        var home = root.FullName;
        var pdi = new McpRegistration("pdindexer", "PDIndexer", "PDIndexer.exe", []);
        // 一時フォルダーの外 (exe のフォルダーの隣) に、偽の PDIndexer.exe を 2 か所置く (CanRegister は一時フォルダーの中を拒む)
        var dir = Path.Combine(Path.GetDirectoryName(Path.GetDirectoryName(exe)), "pdindexer_setup_" + Guid.NewGuid().ToString("N"));
        string pdiA = Path.Combine(dir, "a", "PDIndexer.exe"), pdiB = Path.Combine(dir, "b", "PDIndexer.exe");
        try
        {
            foreach (var p in new[] { pdiA, pdiB }) { Directory.CreateDirectory(Path.GetDirectoryName(p)); File.WriteAllBytes(p, []); }
            void State(McpRegistration app, string path, SetupState expected) => Assert.Equal(expected, McpSetup.Plan(app, client, path, home: home).State);
            // 控えの名前は秒単位で、同じ秒の 2 回目は既存の控えを守って拒む。Lifecycle と同じく適用ごとに控えを消す
            bool Apply(SetupPlan plan) { bool ok = McpSetup.Apply(plan, out var backup, home); if (backup != null) File.Delete(backup); return ok; }

            Assert.True(Apply(McpSetup.Plan(App, client, exe, home: home)));
            Assert.True(Apply(McpSetup.Plan(pdi, client, pdiA, home: home)));
            State(App, exe, SetupState.Registered);
            State(pdi, pdiA, SetupState.Registered);

            var move = McpSetup.Plan(pdi, client, pdiB, home: home);
            Assert.Equal(SetupState.Update, move.State);
            Assert.Equal(pdiA, move.Current);
            Assert.True(Apply(move));
            State(App, exe, SetupState.Registered);
            State(pdi, pdiB, SetupState.Registered);

            Assert.True(Apply(McpSetup.Plan(pdi, client, pdiB, true, home)));
            State(App, exe, SetupState.Registered);
            State(pdi, pdiB, SetupState.Add);

            var addPdi = McpSetup.Plan(pdi, client, pdiA, home: home);
            var removeReciPro = McpSetup.Plan(App, client, exe, true, home);
            Assert.True(Apply(addPdi));
            Assert.False(Apply(removeReciPro));
            State(App, exe, SetupState.Registered);
            State(pdi, pdiA, SetupState.Registered);
            if (id == 1) Assert.Contains("# keep", File.ReadAllText(file));
        }
        finally { Directory.Delete(dir, true); }
    }

    // 261220Cl 追加: 設定ファイルがまだ無くても、アプリのフォルダーがあれば作って登録する。控えは作らず、解除すると空の表が残る
    [Theory]
    [InlineData(1, ".codex", ".codex/config.toml")]
    [InlineData(2, "AppData/Roaming/Claude", "AppData/Roaming/Claude/claude_desktop_config.json")]
    [InlineData(2, "AppData/Local/Packages/Claude_test/LocalCache/Roaming/Claude", "AppData/Local/Packages/Claude_test/LocalCache/Roaming/Claude/claude_desktop_config.json")]
    [InlineData(3, ".gemini/config", ".gemini/config/mcp_config.json")]
    [InlineData(3, ".gemini/antigravity-cli", ".gemini/config/mcp_config.json")]
    public void CreatesMissingFile(int id, string folder, string expected)
    {
        var client = (Client)id;
        var home = root.FullName;
        string path = Path.GetFullPath(expected, home);
        Assert.Equal(SetupState.Missing, McpSetup.Plan(App, client, exe, home: home).State); // アプリが入っていない
        Directory.CreateDirectory(Path.GetFullPath(folder, home));
        var add = McpSetup.Plan(App, client, exe, home: home);
        Assert.Equal((SetupState.Add, true, path), (add.State, add.Create, add.FileName));
        Assert.False(add.CanRemove);
        Assert.False(File.Exists(path)); // 適用するまで何も作らない
        Assert.True(McpSetup.Apply(add, out var backup, home));
        Assert.Null(backup);
        Assert.Equal([path], Directory.GetFiles(Path.GetDirectoryName(path)));
        Assert.Contains("--mcp", File.ReadAllText(path));
        var same = McpSetup.Plan(App, client, exe, home: home);
        Assert.Equal((SetupState.Registered, false), (same.State, same.Create));
        Assert.True(McpSetup.Apply(McpSetup.Plan(App, client, exe, true, home), out _, home));
        Assert.Equal(SetupState.Add, McpSetup.Plan(App, client, exe, home: home).State);
        Assert.DoesNotContain("recipro", File.ReadAllText(path));
    }

    // 261220Cl 追加: 確認している間に別のプログラムが設定ファイルを作ったら、上書きしない
    [Fact]
    public void DoesNotOverwriteFileCreatedMeanwhile()
    {
        Directory.CreateDirectory(Path.Combine(root.FullName, ".codex"));
        var add = McpSetup.Plan(App, Client.Codex, exe, home: root.FullName);
        var file = Fixture(".codex/config.toml", "model = 'x'\n");
        Assert.False(McpSetup.Apply(add, out var backup, root.FullName));
        Assert.Null(backup);
        Assert.Equal("model = 'x'\n", File.ReadAllText(file));
        Assert.Single(Directory.GetFiles(Path.GetDirectoryName(file)));
    }

    // 261220Cl 追加: Gemini CLI だけの PC (.gemini はあるが Antigravity のフォルダーが無い) には作らない。.claude.json はこちらからは作らない
    [Fact]
    public void DoesNotCreateForAbsentClients()
    {
        Fixture(".gemini/settings.json", "{}");
        Directory.CreateDirectory(Path.Combine(root.FullName, ".claude"));
        Assert.Equal(SetupState.Missing, McpSetup.Plan(App, Client.Antigravity, exe, home: root.FullName).State);
        Assert.Equal(SetupState.Missing, McpSetup.Plan(App, Client.ClaudeCode, exe, home: root.FullName).State);
    }

    // 261220Cl 追加: 1 行にまとめた Claude Desktop と Claude Code の状態。入っていない方は数えない。問題があればそれを先に示す
    [Theory]
    [InlineData("Missing,Missing", "Missing")]
    [InlineData("Missing,Add", "Add")]
    [InlineData("Registered,Missing", "Registered")]
    [InlineData("Registered,Registered", "Registered")]
    [InlineData("Registered,Add", "Partial")]
    [InlineData("Update,Registered", "Update")]
    [InlineData("Add,Invalid", "Invalid")]
    [InlineData("Conflict,Registered", "Conflict")]
    public void CombinesClaudeStates(string states, string expected) => Assert.Equal(Enum.Parse<SetupState>(expected),
        McpSetup.Combine(states.Split(',').Select(s => new SetupPlan(Client.Desktop, Enum.Parse<SetupState>(s)))));

    // 261213Ch 追加
    [Fact]
    public void AmbiguousOrMissing()
    {
        foreach (var client in Enum.GetValues<Client>())
            Assert.Equal(SetupState.Missing, McpSetup.Plan(App, client, exe, home: root.FullName).State);
        Fixture("AppData/Roaming/Claude/claude_desktop_config.json", "{}");
        Fixture("AppData/Local/Packages/Claude_test/LocalCache/Roaming/Claude/claude_desktop_config.json", "{}");
        Assert.Equal(SetupState.Multiple, McpSetup.Plan(App, Client.Desktop, exe, home: root.FullName).State);
        Assert.Equal(SetupState.Invalid, McpSetup.Plan(App, Client.Codex, exe, home: "").State);
        File.WriteAllBytes(Fixture(".claude.json", ""), [0xff, 0xfe, 123, 0, 125, 0]);
        Assert.Equal(SetupState.Invalid, McpSetup.Plan(App, Client.ClaudeCode, exe, home: root.FullName).State);
    }
}
