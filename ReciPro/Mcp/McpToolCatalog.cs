using ModelContextProtocol.Protocol;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace ReciPro.Mcp;

/// <summary>261211Cl 追加: 利用者が直せる入力・計算のエラー。MCP の isError:true と {error:{code,message,field,expected,suggestion,retryable}} で返す。
/// field は JSON Pointer (例 "/zone")</summary>
internal sealed record McpError(string Code, string Message, string Field = null, string Expected = null, string Suggestion = null, bool Retryable = false);

/// <summary>261211Cl 追加: 道具の中で投げると <see cref="McpError"/> の結果になる</summary>
internal sealed class McpToolException(McpError error) : Exception(error.Message)
{
    public McpError Error { get; } = error;
}

/// <summary>261211Cl 追加: 補った条件・選んだ出典など、利用者に伝える定型の文 (作者の決定 12-11 §9.8 の 4)。
/// 中身の数値・像を含まないので、由来が user の結果でも返してよい</summary>
internal sealed record McpNote(string Code, string Message, string MessageJa = null, string Field = null)
{
    public JsonObject ToJson()
    {
        var o = new JsonObject { ["code"] = Code, ["message"] = Message };
        if (MessageJa != null) o["message_ja"] = MessageJa;
        if (Field != null) o["field"] = Field;
        return o;
    }
}

/// <summary>261211Cl 追加: 道具の 1 項目 (名前・説明・入力の Schema・実行先)</summary>
internal sealed record McpToolEntry(Tool Tool, Func<McpArgs, CancellationToken, ValueTask<CallToolResult>> Run, string[] Allowed);

/// <summary>261211Cl 追加: MCP の道具の登録表 (手書き。属性走査は使わない)。tools/list と tools/call は同じ表を引く</summary>
internal static class McpToolCatalog
{
    public const string ServerInstructions =
        // "ReciPro computes electron diffraction of crystals. Typical flow: resolve_crystal (a name such as \"quartz\" or \"石英\") -> simulate_saed with the returned crystal_id -> job_status until the job ends -> job_result. " + // 261211Cl 変更前
        // "ReciPro computes electron diffraction of crystals. Typical flow: resolve_crystal (a name such as \"quartz\" or \"石英\") -> crystal_structure for the cell and atoms, or simulate_saed (model dynamical or kinematical) with the returned crystal_id -> job_status until the job ends -> job_result. " + // 261211Cl 変更前 (CBED の前)
        // "ReciPro computes electron diffraction of crystals. Typical flow: resolve_crystal (a name such as \"quartz\" or \"石英\") -> crystal_structure for the cell and atoms, or simulate_saed (model dynamical or kinematical) or simulate_cbed or simulate_haadf with the returned crystal_id -> job_status until the job ends -> job_result. " + // 261211Cl CBED・HAADF を足した // 261211Cl 変更前 (利用者の CIF)
        // "ReciPro computes electron diffraction of crystals. Typical flow: resolve_crystal (a name such as \"quartz\" or \"石英\"), or import_input (the user's own CIF file) -> crystal_structure for the cell and atoms, or simulate_saed (model dynamical or kinematical) or simulate_cbed or simulate_haadf with the returned crystal_id -> job_status until the job ends -> job_result. " + // 261211Cl 変更 // 261211Cl 変更前 (結晶の幾何の前)
        "ReciPro computes electron diffraction of crystals. Typical flow: resolve_crystal (a name such as \"quartz\" or \"石英\"), or import_input (the user's own CIF file) -> crystal_structure for the cell and atoms, crystal_geometry for d-spacings, angles, zone axes and structure factors, or simulate_saed (model dynamical or kinematical) or simulate_cbed or simulate_haadf with the returned crystal_id -> job_status until the job ends -> job_result. " + // 261211Cl 変更
        // "Keep each job_id. Calculations continue after disconnection. Use job_status, job_result or job_cancel with the same id after reconnecting. " + // 261212Ch // 261212Cl 変更前
        "Calculations continue after a normal disconnection: use job_status, job_result or job_cancel with the same job_id after reconnecting, and job_list to find the jobs of earlier sessions or whatever is still running. " + // 261212Cl
        "To count or list crystals of the bundled AMCSD database by elements, name, space group or a structural group, search_crystals (limit=0 for counts only; group=\"CO3\" for carbonate groups); pass a returned record to resolve_crystal for calculations. " + // 261217Cl 追加
        "To index a measured spot pattern or identify the phase, index_spot_pattern with the candidate crystal_ids. " + // 261211Cl 追加
        "To tilt a double-tilt holder to a zone axis from the current pattern, holder_tilt. " + // 261211Cl 追加
        "For powder (polycrystal) diffraction peaks with X-rays, neutrons or electrons, powder_pattern. " + // 261211Cl 追加
        "For high-resolution TEM images (thickness-defocus maps included), simulate_hrtem. " + // 261211Cl 追加
        "To let the user look at a finished job in ReciPro's own window (and go on there), show_result. " + // 261211Cl 追加 (機能 6)
        "Crystals imported from the user's files are kept on this computer for later sessions: list_imported_crystals shows their crystal_ids, forget_imported_crystal deletes one. " + // 261211Cl 追加 (機能 6)
        "Results computed from the user's files may be returned only in part, by the user's privacy setting; then tell the user where the full results are. " + // 261211Cl 追加
        "Every result may carry notes[] (conditions the server filled in, the record or source it chose). Always pass these notes on to the user, in the user's language.";

    static readonly McpToolEntry[] entries =
    [
        CrystalCatalog.ResolveCrystalTool,
        CrystalSearchTool.Tool, // 261217Cl 追加 (同梱の AMCSD を条件で絞って数える。基の判定つき)
        InputImport.ImportInputTool, // 261211Cl 追加
        UserCrystals.ListTool, // 261211Cl 追加 (機能 6: 読み込んだ結晶を接続をまたいで覚える)
        UserCrystals.ForgetTool, // 261211Cl 追加 (機能 6)
        CrystalStructure.CrystalStructureTool, // 261211Cl 追加
        CrystalGeometryTool.Tool, // 261211Cl 追加 (結晶の幾何)
        IndexSpotPatternTool.Tool, // 261211Cl 追加 (斑点の図形の指数づけ・相の同定)
        HolderTiltTool.Tool, // 261211Cl 追加 (二軸傾斜ホルダーの傾斜の案内)
        PowderPatternTool.Tool, // 261211Cl 追加 (粉末回折のピーク)
        SaedCalculation.SimulateSaedTool,
        CbedCalculation.SimulateCbedTool, // 261211Cl 追加
        HaadfCalculation.SimulateHaadfTool, // 261211Cl 追加
        HrtemCalculation.SimulateHrtemTool, // 261211Cl 追加 (HRTEM)
        McpJobs.JobStatusTool,
        McpJobs.JobListTool, // 261212Cl 追加 (job_id を控えていない仕事を探す)
        McpJobs.JobCancelTool,
        McpJobs.JobResultTool,
        ShowResult.Tool, // 261211Cl 追加 (機能 6: 終わった仕事を ReciPro の画面で開く)
    ];

    static readonly Dictionary<string, McpToolEntry> byName = entries.ToDictionary(e => e.Tool.Name);

    public static IList<Tool> Tools => [.. entries.Select(e => e.Tool)];

    /// <summary>261211Cl 追加: Schema の JSON 文字列から道具を作る。入力は additionalProperties:false (未知の引数は拒む)</summary>
    public static Tool MakeTool(string name, string title, string description, string inputSchemaJson, bool readOnly, bool idempotent) => new()
    {
        Name = name,
        Title = title,
        Description = description,
        InputSchema = JsonDocument.Parse(inputSchemaJson).RootElement.Clone(),
        Annotations = new ToolAnnotations { Title = title, ReadOnlyHint = readOnly, DestructiveHint = false, IdempotentHint = idempotent, OpenWorldHint = false },
    };

    public static async ValueTask<CallToolResult> CallAsync(CallToolRequestParams p, CancellationToken ct)
    {
        if (p?.Name == null || !byName.TryGetValue(p.Name, out var entry))
            return Error(new McpError("UNKNOWN_TOOL", $"Unknown tool '{p?.Name}'.", Suggestion: $"Use one of: {string.Join(", ", byName.Keys)}."));
        try
        {
            var args = new McpArgs(p.Arguments, entry.Allowed);
            return await entry.Run(args, ct).ConfigureAwait(false);
        }
        catch (McpToolException e) { return Error(e.Error); }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
        catch (Exception e)
        {
            // 予期しない例外: 型名と短い文だけ返す (スタックやパスは stderr へ)
            Console.Error.WriteLine($"[recipro-mcp] {p.Name}: {e}");
            // return Error(new McpError("INTERNAL_ERROR", $"{e.GetType().Name}: {e.Message}", Retryable: false)); // 261211Cl 変更前 (codex 査読 r_usability: ファイルの例外の文はパスを含む)
            return Error(new McpError("INTERNAL_ERROR", e is System.IO.IOException or UnauthorizedAccessException ? $"{e.GetType().Name} (a file could not be read or written; details are in the server log)." : $"{e.GetType().Name}: {e.Message}", Retryable: false)); // 261211Cl 変更
        }
    }

    /// <summary>261211Cl 追加: 成功の結果。structured は structuredContent、text は短い文 (notes の文を後ろに付ける)</summary>
    public static CallToolResult Ok(JsonObject structured, string text, IEnumerable<McpNote> notes = null, IEnumerable<ContentBlock> extra = null)
    {
        var noteList = notes?.ToList() ?? [];
        if (noteList.Count > 0)
        {
            structured["notes"] = new JsonArray([.. noteList.Select(n => (JsonNode)n.ToJson())]);
            text += "\nNotes for the user:\n" + string.Join("\n", noteList.Select(n => "- " + n.Message));
        }
        var content = new List<ContentBlock> { new TextContentBlock { Text = text } };
        if (extra != null) content.AddRange(extra);
        return new CallToolResult { Content = content, StructuredContent = JsonSerializer.SerializeToElement(structured), IsError = false };
    }

    public static CallToolResult Error(McpError e)
    {
        var err = new JsonObject { ["code"] = e.Code, ["message"] = e.Message, ["retryable"] = e.Retryable };
        if (e.Field != null) err["field"] = e.Field;
        if (e.Expected != null) err["expected"] = e.Expected;
        if (e.Suggestion != null) err["suggestion"] = e.Suggestion;
        var text = $"{e.Code}: {e.Message}" + (e.Suggestion != null ? " " + e.Suggestion : "");
        return new CallToolResult
        {
            Content = [new TextContentBlock { Text = text }],
            StructuredContent = JsonSerializer.SerializeToElement(new JsonObject { ["error"] = err }),
            IsError = true,
        };
    }
}

/// <summary>261211Cl 追加: 道具の引数。未知の名前を拒み、型・範囲を検査する (クライアントが Schema を守るとは限らないので、サーバーでも確かめる)</summary>
internal sealed class McpArgs
{
    readonly IDictionary<string, JsonElement> a;

    public McpArgs(IDictionary<string, JsonElement> args, string[] allowed)
    {
        a = args ?? new Dictionary<string, JsonElement>();
        foreach (var key in a.Keys)
            if (!allowed.Contains(key))
                throw new McpToolException(new McpError("UNKNOWN_ARGUMENT", $"Unknown argument '{key}'.", "/" + key,
                    Expected: "one of: " + string.Join(", ", allowed)));
    }

    /// <summary>受け取った引数の写し (manifest の requested に残す)</summary>
    public JsonObject ToJson() => new([.. a.Select(kv => KeyValuePair.Create(kv.Key, JsonNode.Parse(kv.Value.GetRawText())))]);

    public bool Has(string name) => a.TryGetValue(name, out var v) && v.ValueKind != JsonValueKind.Null;

    public JsonElement Raw(string name) => a[name];

    static McpToolException Bad(string name, string expected, string message = null) =>
        new(new McpError("INVALID_ARGUMENT", message ?? $"Argument '{name}' is invalid.", "/" + name, Expected: expected));

    public string String(string name, int minLength, int maxLength, string def = null, bool required = false)
    {
        if (!Has(name))
            return required ? throw new McpToolException(new McpError("MISSING_ARGUMENT", $"Argument '{name}' is required.", "/" + name)) : def;
        var v = a[name];
        if (v.ValueKind != JsonValueKind.String) throw Bad(name, "string");
        var s = v.GetString();
        if (s.Length < minLength || s.Length > maxLength) throw Bad(name, $"string of length {minLength}..{maxLength}");
        return s;
    }

    public int Int(string name, int min, int max, int def)
    {
        if (!Has(name)) return def;
        var v = a[name];
        if (v.ValueKind != JsonValueKind.Number || !v.TryGetInt32(out var i)) throw Bad(name, "integer");
        if (i < min || i > max) throw Bad(name, $"integer in {min}..{max}");
        return i;
    }

    /// <summary>有限の数。minExclusive なら min を含まない</summary>
    public double Number(string name, double min, double max, double def, bool minExclusive = false) =>
        Has(name) ? NumberOf(a[name], name, min, max, minExclusive) : def;

    public static double NumberOf(JsonElement v, string pointerName, double min, double max, bool minExclusive = false)
    {
        if (v.ValueKind != JsonValueKind.Number || !v.TryGetDouble(out var d) || !double.IsFinite(d)) throw Bad(pointerName, "finite number");
        if ((minExclusive ? d <= min : d < min) || d > max) throw Bad(pointerName, $"number in {(minExclusive ? "(" : "[")}{min}, {max}]");
        return d;
    }

    /// <summary>整数の配列 (長さは lengths のどれか、各値は min..max)</summary>
    public int[] IntArray(string name, int[] lengths, int min, int max, int[] def = null)
    {
        if (!Has(name)) return def;
        var v = a[name];
        var expected = $"array of {string.Join(" or ", lengths)} integers in {min}..{max}";
        if (v.ValueKind != JsonValueKind.Array) throw Bad(name, expected);
        var arr = v.EnumerateArray().ToArray();
        if (!lengths.Contains(arr.Length)) throw Bad(name, expected);
        var r = new int[arr.Length];
        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i].ValueKind != JsonValueKind.Number || !arr[i].TryGetInt32(out r[i]) || r[i] < min || r[i] > max)
                throw Bad($"{name}/{i}", expected);
        }
        return r;
    }
}
