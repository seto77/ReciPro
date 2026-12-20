using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Crystallography.Mcp;
using Xunit;

namespace ReciPro.Tests;

/// <summary>261220Cl 追加: list_saved_macros と run_saved_macro。マクロはレジストリの代わりに一時ファイルから読ませ、許可の記録も試験の保存先に書く (利用者の登録マクロと許可には触らない)</summary>
[Collection("Macro CLI")]
public class SavedMacroTests
{
    static readonly Dictionary<string, string> NoGl = new() { ["CRYSTALLOGRAPHY_DISABLE_OPENGL"] = "1" };

    /// <summary>試験用のサーバーと、登録マクロ・許可の置き場所</summary>
    sealed class Host : IDisposable
    {
        public readonly McpServerProcess S;
        readonly string macroFile = Path.GetTempFileName();
        public Host() => S = new McpServerProcess(new Dictionary<string, string>(NoGl) { ["RECIPRO_MCP_MACROS"] = macroFile });
        public string Approvals => Path.Combine(S.Home, "macros.json");
        public string JobFile(string id, string name) => Path.Combine(S.Home, "jobs", id, name);
        /// <summary>マクロが相対パスで保存したファイル</summary>
        public string WorkFile(string id, string name) => JobFile(id, Path.Combine("work", name));
        public void Save(params (string Name, string Body)[] macros) => File.WriteAllBytes(macroFile, JsonSerializer.SerializeToUtf8Bytes(macros.Select(m => KeyValuePair.Create(m.Name, m.Body))));
        public List<McpMacro> Candidates => McpMacro.Candidates(JsonSerializer.Deserialize<KeyValuePair<string, string>[]>(File.ReadAllBytes(macroFile)));
        /// <summary>登録の窓で、名前を挙げたマクロだけに印を付けたのと同じ</summary>
        public void Allow(bool enabled, params string[] names) => MacroApprovals.Change(Approvals, enabled, Candidates.Select(m => (m, names.Contains(m.Name))));
        public string[] Listed() => [.. S.CallOk("list_saved_macros", [])["macros"]!.AsArray().Select(m => (string)m["name"])];
        public string Start(string name, JsonObject arguments = null, double? minutes = null)
        {
            var a = new JsonObject { ["name"] = name };
            if (arguments != null) a["arguments"] = arguments;
            if (minutes != null) a["timeout_minutes"] = minutes;
            return (string)S.CallOk("run_saved_macro", a)["job_id"];
        }
        public JsonObject Refuse(JsonObject args)
        {
            var r = S.Call("run_saved_macro", args);
            Assert.True(r["isError"]?.GetValue<bool>(), r.ToJsonString());
            return r["structuredContent"]!["error"]!.AsObject();
        }
        public void Dispose() { S.Dispose(); File.Delete(macroFile); }
    }

    const string Echo = """
        # mcp: Echo the arguments
        # mcp-arg: x number 1 A number
        # mcp-arg: n integer 3 A count
        # mcp-arg: flag boolean false
        # mcp-arg: s string "def \"ault\"" A text
        # mcp-return: output
        import sys
        sys.stderr.write("to stderr")
        assert [type(mcp_args[k]).__name__ for k in ["x", "n", "flag", "s"]] == ["float", "int", "bool", "str"]
        print(repr(mcp_args["x"]), mcp_args["n"] + 1, mcp_args["flag"])
        print(mcp_args["s"], end="")
        for name in ["made.txt", "output.txt", "error.json", "manifest.json", "cancel", "macro_done.json"]: # the names of the job's own files must not matter
            with open(name, "w") as f: f.write("made")
        ReciPro.CrystalList.ClearAll()
        """;

    // 貼り付けただけ・スイッチが切・本文を変えた・宣言の誤り・同じ名前では、一覧にも出ず実行もできない
    [Fact]
    public void OnlyAllowedMacros()
    {
        using var h = new Host();
        h.S.Initialize();
        h.Save(("A", Echo), ("B", "# mcp: B\nprint(1)"), ("plain", "print(2)"), ("bad", "# mcp: x\n# mcp-arg: n integer x y"), ("twin", "# mcp: 1"), ("twin", "# mcp: 2"));
        Assert.Equal(["A", "B", "bad", "twin", "twin"], h.Candidates.Select(m => m.Name));
        Assert.Empty(h.Listed());
        Assert.Equal("MACRO_NOT_ALLOWED", (string)h.Refuse(new() { ["name"] = "A" })["code"]);
        h.Allow(false, "A");
        Assert.Empty(h.Listed());
        Assert.Equal("MACRO_NOT_ALLOWED", (string)h.Refuse(new() { ["name"] = "A" })["code"]);
        h.Allow(true, "A", "bad", "twin");
        Assert.Equal(["A"], h.Listed());
        // 名前の長さは 200 字まで (run_saved_macro の引数の上限と同じ)。長いものは許可できない
        h.Save((new string('n', 200), Echo), (new string('m', 201), Echo));
        h.Allow(true, new string('n', 200), new string('m', 201));
        Assert.Equal([new string('n', 200)], h.Listed());
        File.Delete(h.Approvals);
        h.Save(("A", Echo), ("B", "# mcp: B\nprint(1)"), ("plain", "print(2)"), ("bad", "# mcp: x\n# mcp-arg: n integer x y"), ("twin", "# mcp: 1"), ("twin", "# mcp: 2"));
        h.Allow(true, "A", "bad", "twin");
        // 許可していないマクロと、無いマクロの答えは同じ (名前のほか)
        Assert.Equal(h.Refuse(new() { ["name"] = "B" }).ToJsonString().Replace("\\u0027B\\u0027", "\\u0027Z\\u0027"), h.Refuse(new() { ["name"] = "Z" }).ToJsonString());
        foreach (var name in new[] { "bad", "twin", "plain", "a" })
            Assert.Equal("MACRO_NOT_ALLOWED", (string)h.Refuse(new() { ["name"] = name })["code"]);
        h.Save(("A", Echo + "\n"));
        Assert.Empty(h.Listed());
        h.Save(("renamed", Echo));
        Assert.Empty(h.Listed());
        h.Save(("A", Echo));
        Assert.Equal(["A"], h.Listed());
        // 壊れた許可の記録は、何も許可していないのと同じ
        File.WriteAllText(h.Approvals, """{ "enabled": true, "macros": [ """);
        Assert.Empty(h.Listed());
        File.WriteAllText(h.Approvals, """{ "enabled": "yes", "macros": [] }""");
        Assert.Empty(h.Listed());
        // 壊れた記録の上には書かない (読めなかった許可が消えるので)。消せば、初めから許可し直せる
        Assert.Throws<InvalidDataException>(() => h.Allow(true, "A"));
        File.Delete(h.Approvals);
        // 引数の誤り
        h.Allow(true, "A");
        JsonObject args(JsonNode a) => new() { ["name"] = "A", ["arguments"] = a };
        Assert.Equal(("UNKNOWN_ARGUMENT", "/arguments/y"), Error(h.Refuse(args(new JsonObject { ["y"] = 1 }))));
        Assert.Equal(("INVALID_ARGUMENT", "/arguments/x"), Error(h.Refuse(args(new JsonObject { ["x"] = "1" }))));
        Assert.Equal(("INVALID_ARGUMENT", "/arguments/n"), Error(h.Refuse(args(new JsonObject { ["n"] = 1.5 }))));
        Assert.Equal(("INVALID_ARGUMENT", "/arguments/flag"), Error(h.Refuse(args(new JsonObject { ["flag"] = 1 }))));
        Assert.Equal(("INVALID_ARGUMENT", "/arguments/s"), Error(h.Refuse(args(new JsonObject { ["s"] = null }))));
        Assert.Equal(("INVALID_ARGUMENT", "/arguments"), Error(h.Refuse(args(new JsonArray(1)))));
        Assert.Equal(("INVALID_ARGUMENT", "/timeout_minutes"), Error(h.Refuse(new() { ["name"] = "A", ["timeout_minutes"] = 61 })));
        Assert.False(Directory.Exists(Path.Combine(h.S.Home, "jobs"))); // 断ったものは仕事にならない
        var tool = h.S.Request("tools/list")["tools"]!.AsArray().Single(t => (string)t["name"] == "run_saved_macro")["annotations"]!;
        Assert.Equal((false, true, false, true), ((bool)tool["readOnlyHint"], (bool)tool["destructiveHint"], (bool)tool["idempotentHint"], (bool)tool["openWorldHint"]));
        static (string, string) Error(JsonObject e) => ((string)e["code"], (string)e["field"]);
    }

    /// <summary>利用者の設定・登録マクロ・結晶リストの今の姿</summary>
    static string UserState()
    {
        var sb = new StringBuilder();
        using var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Software\Crystallography\ReciPro");
        foreach (var n in (key?.GetValueNames() ?? []).Order(StringComparer.Ordinal))
            sb.Append(n).Append('=').AppendLine(key.GetValue(n) is byte[] b ? Convert.ToHexString(SHA256.HashData(b)) : key.GetValue(n)?.ToString());
        var root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ReciPro");
        foreach (var f in (Directory.Exists(root) ? Directory.GetFiles(root, "default*.xml", SearchOption.AllDirectories) : []).Order(StringComparer.Ordinal))
            sb.Append(f).Append('=').AppendLine(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(f))));
        return sb.ToString();
    }

    // 引数は本文として解釈されず型どおりに届く。出力の返し方。結晶の一覧を消すマクロを走らせても、利用者の設定・結晶の一覧・登録マクロは変わらない
    [Fact]
    public void RunsWithArguments()
    {
        using var h = new Host();
        h.S.Initialize();
        h.Save(("Écho 日本", Echo), ("Quiet", "# mcp: Prints a secret\nprint('SECRET-1')"), ("Fail", "# mcp: Fails\n# mcp-return: output\nprint('SECRET-2')\nraise Exception('SECRET-3')"),
            ("Long", "# mcp: Long\n# mcp-return: output\nprint('😀' * 600000)"));
        h.Allow(true, "Écho 日本", "Quiet", "Fail", "Long");
        var before = UserState();
        var text = "it's \"q\" \\ \n'''); import os # 日本😀";
        var first = h.Start("Écho 日本", new() { ["x"] = 2, ["n"] = 4294967296, ["flag"] = true, ["s"] = text });
        var second = h.Start("Écho 日本");
        var (quiet, fail, @long) = (h.Start("Quiet"), h.Start("Fail"), h.Start("Long"));
        JsonObject result(string id) => h.S.CallOk("job_result", new() { ["job_id"] = id });
        Assert.Equal("succeeded", (string)h.S.Wait(first)["state"]);
        var r = result(first);
        Assert.Equal("2.0 4294967297 True\n" + text, ((string)r["output"])!.ReplaceLineEndings("\n"));
        Assert.True((bool)r["output_complete"]);
        Assert.Equal(("full", "macro", "Écho 日本"), ((string)r["disclosure"], (string)r["origin"], (string)r["summary"]!["macro"]));
        foreach (var file in new[] { "made.txt", "output.txt", "error.json", "manifest.json", "cancel", "macro_done.json" })
            Assert.Equal("made", File.ReadAllText(h.WorkFile(first, file)));
        Assert.Contains("in the folder work", (string)h.S.Call("job_result", new() { ["job_id"] = first })["content"]![0]!["text"]);
        Assert.Equal("to stderr", File.ReadAllText(h.JobFile(first, "stderr.txt")));
        Assert.Equal("succeeded", (string)h.S.Wait(second)["state"]);
        Assert.Equal("1.0 4 False\ndef \"ault\"", ((string)result(second)["output"])!.ReplaceLineEndings("\n"));

        // 出力を返すと書いていないマクロと、失敗したマクロ: 中身はどこにも出ない
        Assert.Equal("succeeded", (string)h.S.Wait(quiet)["state"]);
        Assert.Contains("SECRET-1", File.ReadAllText(h.JobFile(quiet, "output.txt")));
        Assert.Contains("what it prints is not returned", (string)h.S.Call("list_saved_macros", [])["content"]![0]!["text"]);
        var q = h.S.Call("job_result", new() { ["job_id"] = quiet }).ToJsonString();
        Assert.Contains("stays on this computer", q);
        var failed = h.S.Wait(fail);
        Assert.Equal(("failed", "MACRO_FAILED"), ((string)failed["state"], (string)failed["error"]!["code"]));
        Assert.Contains("SECRET-3", File.ReadAllText(h.JobFile(fail, "macro_error.txt")));
        Assert.DoesNotContain("SECRET", q + failed.ToJsonString() + h.S.Call("job_result", new() { ["job_id"] = fail }).ToJsonString() + h.S.Call("job_list", []).ToJsonString());
        // 一覧には引数の値を出さない
        var jobs = h.S.CallOk("job_list", [])["jobs"]!.AsArray();
        Assert.Equal(5, jobs.Count);
        Assert.All(jobs, j => Assert.True(j["arguments"] == null && j["crystal_id"] == null && j["macro"] != null, j.ToJsonString()));
        // 長い出力: 返すのは先頭の 2 万字まで (サロゲートの対を割らない)、手元に残すのは 100 万字まで
        Assert.Equal("succeeded", (string)h.S.Wait(@long)["state"]);
        r = result(@long);
        Assert.Equal((20000, false), (((string)r["output"])!.Length, (bool)r["output_complete"]));
        Assert.Equal(string.Concat(Enumerable.Repeat("😀", 10000)), (string)r["output"]);
        Assert.Equal(1_000_000, File.ReadAllText(h.JobFile(@long, "output.txt")).Length);
        var shown = h.S.Call("show_result", new() { ["job_id"] = first });
        Assert.Equal("UNSUPPORTED_JOB", (string)shown["structuredContent"]!["error"]!["code"]);

        // 後から書き換えられた出力は返さない
        var original = File.ReadAllBytes(h.JobFile(second, "output.txt"));
        File.WriteAllText(h.JobFile(second, "output.txt"), Encoding.UTF8.GetString(original).Replace('4', '5'));
        var tampered = h.S.Call("job_result", new() { ["job_id"] = second })["structuredContent"]!;
        Assert.Equal("RESULT_INVALID", (string)tampered["error"]!["code"]);

        // 設定を strict にする・許可を取り消す・マクロを編集すると、前の仕事の出力も返さない。接続をまたいでも同じ
        void hidden(McpServerProcess s, bool name)
        {
            var j = s.Call("job_result", new() { ["job_id"] = first }).ToJsonString();
            Assert.DoesNotContain("4294967297", j);
            Assert.Equal(name, JsonNode.Parse(j)["structuredContent"]!["summary"]!["macro"] != null);
        }
        File.WriteAllText(Path.Combine(h.S.Home, "settings.json"), """{ "return_policy": "strict" }""");
        hidden(h.S, false);
        Assert.All(h.S.CallOk("job_list", [])["jobs"]!.AsArray(), j => Assert.Null(j["macro"]));
        foreach (var tool in new[] { "job_status", "job_result" })
            Assert.DoesNotContain("'Fail'", h.S.Call(tool, new() { ["job_id"] = fail }).ToJsonString().Replace("\\u0027", "'"));
        File.WriteAllText(Path.Combine(h.S.Home, "settings.json"), """{ "return_policy": "all" }""");
        Assert.Contains("4294967297", (string)result(first)["output"]);
        Assert.DoesNotContain("SECRET", h.S.Call("job_result", new() { ["job_id"] = quiet }).ToJsonString()); // all でも、書いていないマクロの出力は返さない
        h.Save(("Écho 日本", Echo + "\n# edited"));
        hidden(h.S, true);
        h.Save(("Écho 日本", Echo), ("Quiet", "# mcp: Prints a secret\nprint('SECRET-1')"));
        Assert.Contains("4294967297", (string)result(first)["output"]);
        h.Allow(true, "Quiet");
        hidden(h.S, true);
        h.Allow(false, "Écho 日本");
        using (var other = new McpServerProcess(new Dictionary<string, string>(NoGl) { ["RECIPRO_MCP_HOME"] = h.S.Home }))
        {
            other.Initialize();
            hidden(other, true);
        }
        // 記録の本文の SHA が欠けている・要求したマクロと食い違う記録は、許可の有無によらず誤りにする。返すと書いていないマクロの記録を書き換えても返さない
        void invalid()
        {
            var j = h.S.Call("job_result", new() { ["job_id"] = first });
            Assert.DoesNotContain("4294967297", j.ToJsonString());
            Assert.Equal("RESULT_INVALID", (string)j["structuredContent"]!["error"]!["code"]);
        }
        void change(string id, Action<JsonNode> edit)
        {
            var file = h.JobFile(id, "manifest.json");
            var m = JsonNode.Parse(File.ReadAllText(file))!;
            edit(m["summary"]!);
            File.WriteAllText(file, m.ToJsonString());
        }
        change(first, s => s.AsObject().Remove("macro_sha256"));
        invalid();
        h.Allow(true, "Écho 日本", "Quiet");
        invalid();
        change(quiet, s => s["returns_output"] = true);
        Assert.DoesNotContain("SECRET", h.S.Call("job_result", new() { ["job_id"] = quiet }).ToJsonString());
        Assert.Equal(before, UserState());
    }

    // 終わらないマクロの時間切れと取消、途中で消えた ReciPro、待っている間の許可の取り消し
    [Fact]
    public void StopsAndRechecks()
    {
        using var h = new Host();
        h.S.Initialize();
        const string forever = "# mcp: Never ends\nimport System\nf = open('started.txt', 'w'); f.write(str(System.Environment.ProcessId)); f.close()\nwhile True: pass";
        const string edited = "# mcp: Edited\nopen('ran.txt', 'w').close()";
        (string, string)[] macros = [("Forever", forever), ("Exit", "# mcp: Ends ReciPro\nimport System\nSystem.Environment.Exit(0)"), ("Later", "# mcp: Later\nopen('ran.txt', 'w').close()")];
        h.Save([.. macros, ("Edited", edited)]);
        h.Allow(true, "Forever", "Exit", "Later", "Edited");
        // 1 つ目が走っている間に、待っている 2 つ目の許可を取り消し、3 つ目は書き換えて許可し直す
        var cancelled = h.Start("Forever");
        using var window = Process.GetProcessById(int.Parse(ReadShared(h.WorkFile(cancelled, "started.txt"))));
        var later = h.Start("Later");
        var changed = h.Start("Edited");
        Assert.Equal(cancelled, (string)h.S.CallOk("job_status", new() { ["job_id"] = later, ["wait_s"] = 0 })["waiting_for"]![0]!["job_id"]);
        h.Save([.. macros, ("Edited", edited + "\nprint(1)")]);
        h.Allow(true, "Forever", "Exit", "Edited");
        h.S.CallOk("job_cancel", new() { ["job_id"] = cancelled });
        Assert.Equal("cancelled", (string)h.S.Wait(cancelled)["state"]);
        Assert.True(window.WaitForExit(10000), "The ReciPro started for the macro is still running.");
        // できて、書き終わるのを待って読む
        static string ReadShared(string path)
        {
            for (var sw = Stopwatch.StartNew(); sw.Elapsed.TotalSeconds < 240; Thread.Sleep(50))
                try { if (File.ReadAllText(path) is { Length: > 0 } s) return s; }
                catch (IOException) { }
            throw new TimeoutException(path);
        }
        var refused = h.S.Wait(later);
        Assert.Equal(("failed", "MACRO_NOT_ALLOWED"), ((string)refused["state"], (string)refused["error"]!["code"]));
        var other = h.S.Wait(changed);
        Assert.Equal(("failed", "MACRO_CHANGED"), ((string)other["state"], (string)other["error"]!["code"]));
        Assert.False(File.Exists(h.WorkFile(later, "ran.txt")) || File.Exists(h.WorkFile(changed, "ran.txt")));

        var late = h.Start("Forever", minutes: 0.2);
        var exit = h.Start("Exit");
        var timeout = h.S.Wait(late);
        Assert.Equal(("failed", "MACRO_TIMEOUT"), ((string)timeout["state"], (string)timeout["error"]!["code"]));
        var ended = h.S.Wait(exit);
        Assert.Equal(("failed", "MACRO_FAILED"), ((string)ended["state"], (string)ended["error"]!["code"]));

        // ワーカーが途中で消えると、マクロの ReciPro も残らず、仕事は失敗になる
        var orphan = h.Start("Forever");
        using var left = Process.GetProcessById(int.Parse(ReadShared(h.WorkFile(orphan, "started.txt"))));
        using (var worker = Process.GetProcessById((int)JsonNode.Parse(ReadShared(h.JobFile(orphan, "job.json")))!["Pid"]!)) worker.Kill();
        Assert.True(left.WaitForExit(10000), "The ReciPro started for the macro outlived its worker.");
        var exited = h.S.Wait(orphan)["error"]!;
        Assert.Equal(("WORKER_EXITED", false), ((string)exited["code"], (bool)exited["retryable"])); // もう走った分があるので、やり直しを勧めない
        Assert.Contains("without asking the user", (string)exited["message"]);

        // マクロが終わった後の取消は受け付けず、結果が残る
        var finished = h.Start("Edited");
        ReadShared(h.JobFile(finished, "macro_done.json"));
        h.S.CallOk("job_cancel", new() { ["job_id"] = finished });
        Assert.Equal("succeeded", (string)h.S.Wait(finished)["state"]);
        Assert.True(File.Exists(h.WorkFile(finished, "ran.txt")));
    }

    // 開いたままの窓が、よそで取り消された許可を書き戻さない。書き直したマクロを許可すると、前の本文への許可は消える
    [Fact]
    public void PermissionsChangeOneAtATime()
    {
        var file = Path.GetTempFileName();
        File.Delete(file);
        try
        {
            McpMacro macro(string name, string body) => McpMacro.Candidates([KeyValuePair.Create(name, body)]).Single();
            McpMacro a = macro("A", "# mcp: a"), b = macro("B", "# mcp: b"), a2 = macro("A", "# mcp: a, second version");
            var now = MacroApprovals.Change(file, null, (a, true), (b, true));
            Assert.False(now.Enabled || now.Allows(a)); // 全体のスイッチは、触るまで切
            Assert.True(MacroApprovals.Change(file, true).Allows(a));
            MacroApprovals.Change(file, null, (a, false)); // 1 つ目の窓
            now = MacroApprovals.Change(file, null, (b, true)); // 先に開いていた 2 つ目の窓
            Assert.Equal((false, true), (now.Allows(a), now.Allows(b)));
            MacroApprovals.Change(file, false);
            Assert.False(MacroApprovals.Change(file, null, (a, true)).Enabled);
            now = MacroApprovals.Change(file, true, (a2, true));
            Assert.Equal((false, true, true), (now.Allows(a), now.Allows(a2), now.Allows(b)));
            var text = File.ReadAllText(file);
            using (File.Open(file, FileMode.Open, FileAccess.Read, FileShare.None)) // よそが使っていて開けない間は、変えずに知らせる (空の記録から書き直すと、ほかの許可が消える)
            {
                Assert.Throws<IOException>(() => MacroApprovals.Change(file, null, (a, true)));
                Assert.False(MacroApprovals.Load(file).Enabled);
            }
            Assert.Equal(text, File.ReadAllText(file));
            foreach (var broken in new[] { "{", "null", "[]", "{\"enabled\":true}", "{\"enabled\":true,\"macros\":[{\"name\":1}]}" }) // 壊れた記録も、空の記録で置き換えない
            {
                File.WriteAllText(file, broken);
                Assert.Throws<InvalidDataException>(() => MacroApprovals.Change(file, true, (a, true)));
                Assert.Equal(broken, File.ReadAllText(file));
                Assert.False(MacroApprovals.Load(file).Enabled);
            }
            File.WriteAllText(file, text);
            Parallel.For(0, 40, i => MacroApprovals.Change(file, null, (macro("M" + i, "# mcp: " + i), true)));
            now = MacroApprovals.Load(file);
            Assert.True(now.Allows(a2) && Enumerable.Range(0, 40).All(i => now.Allows(macro("M" + i, "# mcp: " + i))));
        }
        finally { File.Delete(file); }
    }
}
