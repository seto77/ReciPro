using System.Text.Json;
using System.Text.Json.Nodes;
using Crystallography.Mcp;
using Crystallography.Mcp.Setup;
using Xunit;

namespace ReciPro.Tests;

// 261220Ch 追加
public class PublicationTests
{
    sealed class TempFolder : IDisposable // 261220Ch 追加
    {
        readonly DirectoryInfo dir = Directory.CreateTempSubdirectory();
        public string FullName => dir.FullName; // 261220Ch 追加
        public void Dispose() => dir.Delete(true); // 261220Ch 追加
    }

    [Fact] // 261220Ch 追加
    public void MacroDialogReadsApprovalsAfterSavingMacros()
    {
        using var dir = new TempFolder();
        var file = Path.Combine(dir.FullName, "macros.json");
        var app = new McpRegistration("test", "Test", "test.exe", [])
        {
            MacroApprovalFile = file,
            Macros = () =>
            {
                File.WriteAllText(file, """{"enabled":true,"macros":[]}""");
                return [];
            }
        };
        using var dialog = new FormMcpMacros();
        dialog.RefreshMacros(app);
        Assert.True(((System.Windows.Forms.CheckBox)dialog.Controls.Find("enable", true).Single()).Checked);
    }

    [Theory] // 261220Ch 追加
    [InlineData(true)]
    [InlineData(false)]
    public void FailedWritePreservesOtherPartialFiles(bool npy)
    {
        using var dir = new TempFolder();
        var name = npy ? "grid.npy" : "settings.json";
        var path = Path.Combine(dir.FullName, name);
        Directory.CreateDirectory(path);
        if (!npy) File.WriteAllText(path + ".partial", "other");
        try
        {
            if (npy) ResultStore.WriteNpy(dir.FullName, "grid", "data", name, new float[] { 1 }, [1]);
            else ResultStore.Replace(path, [42], retry: false);
            Assert.Fail("Move into an existing directory succeeded");
        }
        catch (Exception e) when (e is UnauthorizedAccessException or IOException) { }
        if (!npy) Assert.Equal("other", File.ReadAllText(path + ".partial"));
        Assert.Equal(npy ? 0 : 1, Directory.GetFiles(dir.FullName, "*.partial").Length);
    }

    [Fact] // 261220Ch 追加
    public void ReimportInAnotherServerChangesTheNextJobSource()
    {
        using var s = new McpServerProcess();
        s.Initialize();
        var path = (string)s.CallOk("crystal_structure", new() { ["crystal_id"] = s.ResolveId("Si") })["files"]["cif"];
        var first = Path.Combine(s.Home, "first.cif");
        var second = Path.Combine(s.Home, "second.cif");
        File.Copy(path, first);
        File.Copy(path, second);
        var id = (string)s.CallOk("import_input", new() { ["file_ref"] = first })["crystal_id"];
        using var other = new McpServerProcess(new Dictionary<string, string> { ["RECIPRO_MCP_HOME"] = s.Home });
        other.Initialize();
        other.CallOk("forget_imported_crystal", new() { ["crystal_id"] = id });
        Assert.Equal(id, (string)other.CallOk("import_input", new() { ["file_ref"] = second })["crystal_id"]);
        var job = (string)s.CallOk("simulate_saed", new() { ["crystal_id"] = id, ["beams"] = 30 })["job_id"];
        Assert.Equal("succeeded", (string)s.Wait(job)["state"]);
        var manifest = JsonNode.Parse(File.ReadAllText(Path.Combine(s.Home, "jobs", job, "manifest.json")));
        Assert.Contains("second.cif", (string)manifest["inputs"]["source"]);
        Assert.DoesNotContain("first.cif", manifest.ToJsonString());
    }

    [Fact] // 261220Ch 追加
    public void FailedTableStillRecordsTheCif()
    {
        using var s = new McpServerProcess();
        s.Initialize();
        var path = (string)s.CallOk("crystal_structure", new() { ["crystal_id"] = s.ResolveId("Si") })["files"]["cif"];
        var id = (string)s.CallOk("import_input", new() { ["file_ref"] = path })["crystal_id"];
        var dir = Path.Combine(s.Home, "structures", "user_" + id[5..]);
        Directory.CreateDirectory(Path.Combine(dir, "atoms.csv"));
        Assert.True((bool)s.Call("crystal_structure", new() { ["crystal_id"] = id })["isError"]);
        var cif = Path.Combine(dir, "structure.cif");
        Assert.True(File.Exists(cif));
        Assert.Contains("structure.cif", File.ReadAllText(Path.Combine(dir, "written.json")));
        Assert.Empty(Directory.GetFiles(dir, "*.partial"));
        s.CallOk("forget_imported_crystal", new() { ["crystal_id"] = id });
        Assert.False(File.Exists(cif));
    }

    [Theory] // 261220Ch 追加
    [InlineData("simulate_saed")]
    [InlineData("crystal_structure")]
    [InlineData("forget_imported_crystal")]
    public void CancelWhileWaitingForFiles(string tool)
    {
        using var s = new McpServerProcess();
        s.Initialize();
        string si = s.ResolveId("Si");
        var path = (string)s.CallOk("crystal_structure", new() { ["crystal_id"] = si })["files"]["cif"];
        var id = (string)s.CallOk("import_input", new() { ["file_ref"] = path })["crystal_id"];
        bool job = tool == "simulate_saed";
        var jobs = Path.Combine(s.Home, "jobs");
        string key = job ? jobs : Path.Combine(s.Home, "crystals") + "|" + id;
        ResultStore.Locked(key, () =>
        {
            s.CancelPending(tool, new() { ["crystal_id"] = job ? si : id }, job ? jobs : null);
            return true;
        });
        s.Request("ping", new JsonObject());
        Assert.Equal(0, s.CloseAndWait(30));
        if (Directory.Exists(jobs)) Assert.Empty(Directory.GetDirectories(jobs));
        Assert.True(File.Exists(Path.Combine(s.Home, "crystals", id[5..] + ".json")));
        Assert.False(File.Exists(Path.Combine(s.Home, "structures", "user_" + id[5..], "structure.cif")));
    }

    [Fact] // 261220Ch 追加
    public void MacroDialogReportsUnreadableApprovals()
    {
        using var dir = new TempFolder();
        var file = Path.Combine(dir.FullName, "macros.json");
        var app = new McpRegistration("test", "Test", "test.exe", []) { Macros = () => [], MacroApprovalFile = file };
        using var dialog = new FormMcpMacros();
        dialog.RefreshMacros(app);
        File.WriteAllText(file, "{");
        Assert.Throws<InvalidDataException>(() => dialog.RefreshMacros(app));
        using var held = File.Open(file, FileMode.Open, FileAccess.Read, FileShare.None);
        Assert.ThrowsAny<IOException>(() => dialog.RefreshMacros(app));
    }

    [Fact] // 261220Ch 追加
    public void ArtifactWriteFailureLeavesNoPrivateData()
    {
        using var dir = new TempFolder();
        var path = Path.Combine(dir.FullName, "atoms.csv");
        File.WriteAllText(path, "keep");
        Assert.ThrowsAny<IOException>(() => ResultStore.Write(dir.FullName, "atoms", "table", "text/csv", "atoms.csv", [42]));
        Assert.Equal("keep", File.ReadAllText(path));
        Assert.Empty(Directory.GetFiles(dir.FullName, "*.partial"));
        File.WriteAllText(path + ".partial", "other writer");
        Assert.ThrowsAny<IOException>(() => ResultStore.Write(dir.FullName, "atoms", "table", "text/csv", "atoms.csv", [43]));
        Assert.Equal("other writer", File.ReadAllText(path + ".partial"));
    }

    [Fact] // 261220Ch 追加
    public void CanceledForgetDoesNotExecute()
    {
        var tool = UserCrystals.ForgetTool;
        var args = new McpArgs(new Dictionary<string, JsonElement> { ["crystal_id"] = JsonSerializer.SerializeToElement("test:0123456789abcdef") }, tool.Allowed);
        Assert.ThrowsAny<OperationCanceledException>(() => { _ = tool.Run(args, new CancellationToken(true)); });
    }

    [Fact] // 261220Ch 追加
    public void UnknownToolReturnsInvalidParams()
    {
        using var s = new McpServerProcess();
        s.Initialize();
        Assert.Contains("-32602", Assert.Throws<InvalidOperationException>(() => s.Call("does_not_exist", new())).Message);
    }

    [Fact] // 261220Ch 追加
    public void StructureWritesFiles()
    {
        using var s = new McpServerProcess();
        s.Initialize();
        var tool = s.Request("tools/list")["tools"].AsArray().Single(t => (string)t["name"] == "crystal_structure");
        Assert.False((bool)tool["annotations"]["readOnlyHint"]);
    }

    [Fact] // 261220Ch 追加
    public void UpperBoundIsNotAMeasuredPressure()
    {
        using var s = new McpServerProcess();
        s.Initialize();
        var r = s.CallOk("resolve_crystal", new() { ["query"] = "amcsd:0009861" })["candidates"][0];
        var info = s.CallOk("crystal_structure", new() { ["crystal_id"] = (string)r["crystal_id"] });
        Assert.Null(r["pressure_gpa"]);
        Assert.Null(info["pressure_gpa"]);
    }

    [Theory] // 261220Ch 追加
    [InlineData(true)]
    [InlineData(false)]
    public void ForgetAndReimport(bool partial)
    {
        using var s = new McpServerProcess();
        s.Initialize();
        var source = (string)s.CallOk("crystal_structure", new() { ["crystal_id"] = s.ResolveId("Si") })["files"]["cif"];
        var a = Path.Combine(s.Home, "first.cif");
        var b = Path.Combine(s.Home, "second.cif");
        File.Copy(source, a);
        File.Copy(source, b);
        var id = (string)s.CallOk("import_input", new() { ["file_ref"] = a })["crystal_id"];
        var dir = Path.Combine(s.Home, "structures", "user_" + id[5..]);
        if (partial)
        {
            // 261220Ch: strict では利用者が付けた名前を返さない。どの写しも削除しない。
            File.WriteAllText(Path.Combine(s.Home, "settings.json"), """{"return_policy":"strict"}""");
            Directory.CreateDirectory(dir);
            File.WriteAllText(Path.Combine(dir, "structure.cif.未公表試料.partial"), "keep");
            File.WriteAllText(Path.Combine(s.Home, "crystals", id[5..] + ".json.private-name.partial"), "keep");
            File.WriteAllText(Path.Combine(dir, "structure.cif.partial"), "unknown");
            File.WriteAllText(Path.Combine(s.Home, "crystals", id[5..] + ".json.123.partial"), "unknown");
        }
        using var other = new McpServerProcess(new Dictionary<string, string> { ["RECIPRO_MCP_HOME"] = s.Home });
        other.Initialize();
        var response = other.Call("forget_imported_crystal", new() { ["crystal_id"] = id }); // 261220Ch
        var forgotten = response["structuredContent"];
        Assert.True((bool)forgotten["forgotten"]);
        if (partial)
        {
            Assert.Contains("structure.cif.partial", forgotten["files_left"].ToJsonString());
            Assert.Contains(id[5..] + ".json.123.partial", forgotten["files_left"].ToJsonString());
            Assert.Equal("unknown", File.ReadAllText(Path.Combine(dir, "structure.cif.partial")));
            Assert.DoesNotContain("private-name", response.ToJsonString()); // 261220Ch
            Assert.DoesNotContain("未公表試料", (string)response["content"][0]["text"]);
            Assert.Equal(2, (int)forgotten["unverified_partial_count"]);
            Assert.Equal("keep", File.ReadAllText(Path.Combine(dir, "structure.cif.未公表試料.partial")));
            return;
        }
        Assert.Equal(id, (string)s.CallOk("import_input", new() { ["file_ref"] = b })["crystal_id"]);
        var summary = File.ReadAllText(Path.Combine(s.Home, "crystals", id[5..] + ".json"));
        Assert.DoesNotContain("first.cif", summary);
        Assert.Contains("second.cif", summary);
    }

    [Fact] // 261220Ch 追加
    public void OldPresetKeepsCurrentStemMethod()
    {
        using var dir = new TempFolder();
        var file = Path.Combine(dir.FullName, "old.rpis");
        var app = System.Reflection.Assembly.LoadFrom(Path.ChangeExtension(McpServerProcess.ExePath, ".dll"));
        var type = app.GetType("ReciPro.ImageSimulatorSetting", throwOnError: true);
        var defaults = Activator.CreateInstance(type);
        var layers = type.GetField("StemHolzLayers");
        layers.SetValue(defaults, -1);
        File.WriteAllText(file, "<ImageSimulatorSetting />");
        var load = type.GetMethod("LoadXml");
        Assert.Null(layers.GetValue(load.Invoke(null, [file, defaults])));
        Assert.Equal(-1, layers.GetValue(defaults));
        File.WriteAllText(file, "<ImageSimulatorSetting><StemHolzLayers>3</StemHolzLayers></ImageSimulatorSetting>");
        Assert.Equal(3, layers.GetValue(load.Invoke(null, [file, defaults])));
    }

    [Theory] // 261220Ch 追加
    [InlineData(".svg")]
    [InlineData(".pdf")]
    [InlineData(".emf")]
    public void VectorSaveReplacesOnlyTheNamedFile(string extension)
    {
        using var dir = new TempFolder();
        var file = Path.Combine(dir.FullName, "old" + extension);
        var link = Path.Combine(dir.FullName, "copy" + extension);
        File.WriteAllText(file, "keep");
        File.CreateHardLink(link, file);
        Assert.True(Crystallography.ClipboardMetafileHelper.SaveOrCopyDrawingAsEnhMetafile(IntPtr.Zero,
            g => g.DrawLine(System.Drawing.Pens.Black, 0, 0, 10, 10), file));
        Assert.Equal("keep", File.ReadAllText(link));
        Assert.True(new FileInfo(file).Length > 10);
    }
}
