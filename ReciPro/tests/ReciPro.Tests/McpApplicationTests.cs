using Crystallography.Mcp;
using Xunit;

namespace ReciPro.Tests;

/// <summary>261218Cl 追加 (codex2 査読 a5): 共有の MCP の基盤の、アプリの設定の検査と開示の規則 (プロセスの中で)</summary>
public sealed class McpApplicationTests
{
    static McpToolEntry Entry(string name) => new(McpTools.MakeTool(name, name, name, """{"type":"object","additionalProperties":false}""", true, true),
        (_, _) => ValueTask.FromResult(McpTools.Ok(new System.Text.Json.Nodes.JsonObject(), "ok")), []);

    static McpApplication App(McpToolEntry[] tools) => new("test", "Test", "0", typeof(McpApplicationTests).Assembly, "", tools);

    [Fact]
    public void InitializeRejectsDuplicateTools()
    {
        var e = Assert.Throws<InvalidOperationException>(() => McpApplication.Initialize(App([Entry("a"), Entry("a")])));
        Assert.Contains("listed twice", e.Message);
    }

    [Fact]
    public void InitializeRejectsOverlappingDisclosureRules()
    {
        // アプリの原文の符号が共通の符号 (DEFAULT_APPLIED) と重なる・アプリの中で原文と定型の文の両方にある
        var e = Assert.Throws<InvalidOperationException>(() => McpApplication.Initialize(App([Entry("a")]) with { PlainNoteCodes = ["DEFAULT_APPLIED"] }));
        Assert.Contains("DEFAULT_APPLIED", e.Message);
        e = Assert.Throws<InvalidOperationException>(() => McpApplication.Initialize(App([Entry("a")]) with
            { PlainNoteCodes = ["X_NOTE"], GenericNotes = new Dictionary<string, (string, string)> { ["X_NOTE"] = ("x", "x") } }));
        Assert.Contains("X_NOTE", e.Message);
    }

    static readonly McpApplication current = App([Entry("a")]) with { StrictNoteCodes = ["X_OPEN"] }; // 261220Cl 追加
    [Theory]
    [InlineData(null)]
    [InlineData("mixed")]
    [InlineData("User")]
    public void UnknownOriginIsNotDisclosedUnderStrict(string origin)
    {
        McpApplication.Initialize(current); // 261220Cl 追加: strict の判定はアプリのコードの一覧も見る
        Assert.Equal("X_OPEN", Assert.Single(Disclosure.PrivateNotes([new McpNote("X_OPEN", "Site O1")], origin, "strict")).Message);
        var note = new McpNote("ADP_SYMMETRIZED", "Site O1 was averaged.", "席 O1 を平均しました。");
        var shown = Assert.Single(Disclosure.PrivateNotes([note], origin, "strict"));
        // Assert.Equal("ADP_SYMMETRIZED", shown.Message); // 261220Cl 変更前: strict はコードも返さない (codex2 a43 #6)
        Assert.Equal("NOTES_WITHHELD", shown.Code); Assert.DoesNotContain("O1", shown.Message + shown.MessageJa);
        Assert.Same(note, Assert.Single(Disclosure.PrivateNotes([note], "public", "strict")));
        Assert.Same(note, Assert.Single(Disclosure.PrivateNotes([note], origin, "all")));
        // 261225Cl 追加: 席の名前と占有率を書く SITES_OVERLAP も、by_origin では定型の文、strict では符号も返さない
        note = new McpNote("SITES_OVERLAP", "Zr1 (Zr 1) + Si1 (Si 1)", "Zr1 (Zr 1) + Si1 (Si 1)");
        shown = Assert.Single(Disclosure.PrivateNotes([note], origin, "by_origin"));
        Assert.Equal("SITES_OVERLAP", shown.Code); Assert.DoesNotContain("Zr1", shown.Message + shown.MessageJa);
        Assert.Equal("NOTES_WITHHELD", Assert.Single(Disclosure.PrivateNotes([note], origin, "strict")).Code);
    }
}
