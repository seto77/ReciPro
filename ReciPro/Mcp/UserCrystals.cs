using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ReciPro.Mcp;

/// <summary>261211Cl 追加 (機能 6 使い勝手): 利用者の結晶を接続をまたいで覚える。
/// import_input が読んだデータブロックの写し (&lt;id&gt;.cif) と要約 (&lt;id&gt;.json) を RECIPRO_MCP_HOME\crystals\ に残し、
/// 次の接続で知らない user: の ID が来たら、そこから同じ検査 (InputImport.ParseBlock) を通して読み直す。
/// 写しはこのコンピューターの中だけに置く (返す量は return_policy に従う)。forget_imported_crystal で消せる</summary>
internal static class UserCrystals
{
    static string Dir => Path.Combine(ResultStore.Home, "crystals");
    static readonly Regex rxId = new(@"^user:([0-9a-f]{16})$", RegexOptions.CultureInvariant);
    static readonly Regex rxSha = new(@"^[0-9a-f]{64}$", RegexOptions.CultureInvariant);
    static readonly object gate = new();
    /// <summary>このプロセスで、写しがあると分かっている ID (保存した・写しから読み直した)。別の接続が忘れたかを Get のたびに確かめる対象</summary>
    static readonly ConcurrentDictionary<string, byte> kept = new();

    static string Stem(Match m) => Path.Combine(Dir, m.Groups[1].Value);

    /// <summary>書き終えてから正式の名にする (別の ReciPro --mcp と同時に書いても、読む側が半端なファイルを見ない)</summary>
    static void WriteAtomic(string path, byte[] bytes)
    {
        var partial = $"{path}.{Environment.ProcessId}.partial";
        try
        {
            File.WriteAllBytes(partial, bytes);
            File.Move(partial, path, overwrite: true);
        }
        finally { try { File.Delete(partial); } catch (Exception) { } }
    }

    static string Str(JsonNode n) => n is JsonValue v && v.TryGetValue<string>(out var s) ? s : null;

    /// <summary>import_input の後で呼ぶ。保存できなければ false (読み込みは失敗にしない。この接続では使える)。
    /// 写しが先・要約が後 (要約があれば写しもある)。要約を書けなかったら、今回書いた写しは消す</summary>
    internal static bool Save(ResolvedCrystal r, Crystal crystal, string block, int blockNumber)
    {
        if (rxId.Match(r.CrystalId) is not { Success: true } m) return false;
        var stem = Stem(m);
        try
        {
            const double deg = 180 / Math.PI;
            var (missing, total, aniso) = CrystalCatalog.AdpStats(crystal);
            var cif = Encoding.UTF8.GetBytes(block);
            var now = DateTime.UtcNow.ToString("O");
            lock (gate)
            {
                Directory.CreateDirectory(Dir);
                var hadSummary = File.Exists(stem + ".json");
                string first = null;
                try { first = Str(JsonNode.Parse(File.ReadAllText(stem + ".json"))?["imported_utc"]); } catch (Exception) { } // 初めてなら無い
                var meta = new JsonObject
                {
                    ["schema_version"] = 1,
                    ["crystal_id"] = r.CrystalId,
                    ["file_sha256"] = r.SourceSha256, ["block_number"] = blockNumber,
                    ["block_sha256"] = Convert.ToHexStringLower(SHA256.HashData(cif)),
                    ["content_sha256"] = r.ContentSha256,
                    ["source"] = r.Source,
                    ["imported_utc"] = first ?? now, ["last_imported_utc"] = now,
                    ["name"] = r.Record.name?.Trim() is { Length: > 0 } n ? n : null,
                    ["formula"] = string.IsNullOrWhiteSpace(crystal.ChemicalFormulaSum) ? null : crystal.ChemicalFormulaSum,
                    ["space_group"] = CrystalCatalog.PlainHM(crystal.Symmetry.SpaceGroupHMStr),
                    ["space_group_number"] = crystal.Symmetry.SpaceGroupNumber,
                    ["cell_angstrom_degree"] = new JsonArray(crystal.A * 10, crystal.B * 10, crystal.C * 10, crystal.Alpha * deg, crystal.Beta * deg, crystal.Gamma * deg),
                    ["atom_sites"] = total,
                    ["adp"] = missing == total ? "none" : aniso ? "anisotropic" : "isotropic",
                };
                WriteAtomic(stem + ".cif", cif);
                try { WriteAtomic(stem + ".json", Encoding.UTF8.GetBytes(meta.ToJsonString())); }
                catch (Exception) { if (!hadSummary) try { File.Delete(stem + ".cif"); } catch (Exception) { } throw; }
                if (!File.Exists(stem + ".cif")) // 写しと要約の間に別の接続が forget した。要約だけを残さない
                {
                    try { File.Delete(stem + ".json"); } catch (Exception) { }
                    return false;
                }
            }
            kept[r.CrystalId] = 0;
            return true;
        }
        catch (Exception e) { Console.Error.WriteLine($"[recipro-mcp] could not keep the imported crystal ({e.GetType().Name})."); return false; }
    }

    /// <summary>この接続で使っている利用者の結晶を、別の接続が忘れたか (写しがあったのに、もう要約が無い)</summary>
    internal static bool Forgotten(string crystalId) =>
        kept.ContainsKey(crystalId) && rxId.Match(crystalId) is { Success: true } m && !(File.Exists(Stem(m) + ".json") && File.Exists(Stem(m) + ".cif"));

    /// <summary>このプロセスで知らない user: の ID を、残した写しから読み直す。写しが無い・壊れている・ID が合わないときは null。
    /// 登録する前に、要約の型・ID の作り方 (ファイルの SHA-256 とブロックの番号から)・写しの SHA-256 を確かめる</summary>
    internal static ResolvedCrystal Restore(string crystalId, string field = "/crystal_id")
    {
        if (rxId.Match(crystalId) is not { Success: true } m) return null;
        var stem = Stem(m);
        JsonNode meta;
        byte[] cif;
        lock (gate)
        {
            try
            {
                meta = JsonNode.Parse(File.ReadAllText(stem + ".json"));
                cif = File.ReadAllBytes(stem + ".cif");
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException or System.Text.Json.JsonException) { return null; }
        }
        if (meta is not JsonObject o || !Valid(o))
        {
            Console.Error.WriteLine("[recipro-mcp] a kept crystal has a broken record; it is ignored.");
            return null;
        }
        var fileSha = Str(o["file_sha256"]);
        var block = o["block_number"] is JsonValue bv && bv.TryGetValue<int>(out var b) && b >= 1 ? b : 0;
        if (Str(o["crystal_id"]) != crystalId || fileSha == null || !rxSha.IsMatch(fileSha) || block == 0
            || CrystalCatalog.UserId(fileSha, block) != crystalId
            || Str(o["block_sha256"]) != Convert.ToHexStringLower(SHA256.HashData(cif)))
        {
            Console.Error.WriteLine("[recipro-mcp] a kept crystal does not match its record; it is ignored.");
            return null;
        }
        var notes = new List<McpNote>();
        Crystal2 c2;
        Crystal crystal;
        try { (c2, crystal) = InputImport.ParseBlock(Encoding.UTF8.GetString(cif), notes); }
        catch (McpToolException e) // この版の検査を通らない (版が上がって厳しくなった等)。ファイルの中身は文に出さない
        {
            throw new McpToolException(new McpError("CRYSTAL_RESTORE_FAILED", $"The copy kept for '{crystalId}' cannot be read by this version of ReciPro ({e.Error.Code}).", field,
                Suggestion: "Call import_input with the file again.", Retryable: false));
        }
        if (!File.Exists(stem + ".json")) return null; // 読んでいる間に別の接続が forget した
        // var r = CrystalCatalog.RegisterUser(c2, crystal, Str(o["source"]), fileSha, block, notes); // 261212Ch 変更前
        var r = CrystalCatalog.RegisterUser(c2, crystal, Str(o["source"]), fileSha, block, notes, Encoding.UTF8.GetString(cif)); // 261212Ch
        kept[crystalId] = 0;
        return r;
    }

    /// <summary>要約の型 (読み直しと一覧で共通)。文字列の欄・数の欄・格子の 6 個の数。null を許す欄は null か正しい型</summary>
    static bool Valid(JsonObject o)
    {
        static bool str(JsonNode n, bool required = false) => n is null ? !required : n is JsonValue v && v.TryGetValue<string>(out _);
        static bool integer(JsonNode n) => n is null || (n is JsonValue v && v.TryGetValue<int>(out _));
        return str(o["crystal_id"], true) && rxId.IsMatch(Str(o["crystal_id"])!) && str(o["last_imported_utc"], true) && str(o["imported_utc"])
            && str(o["file_sha256"]) && str(o["block_sha256"]) && str(o["source"]) && str(o["name"]) && str(o["formula"]) && str(o["space_group"]) && str(o["adp"])
            && integer(o["block_number"]) && integer(o["space_group_number"]) && integer(o["atom_sites"])
            && (o["cell_angstrom_degree"] is null || (o["cell_angstrom_degree"] is JsonArray a && a.Count == 6 && a.All(x => x is JsonValue v && v.TryGetValue<double>(out _))));
    }

    /// <summary>残した結晶の要約 (新しく読んだ順)。型の合わない要約・写しの無い要約は飛ばす</summary>
    static List<JsonObject> Entries()
    {
        var list = new List<JsonObject>();
        lock (gate)
        {
            if (!Directory.Exists(Dir)) return list;
            foreach (var f in Directory.EnumerateFiles(Dir, "*.json"))
                try
                {
                    if (JsonNode.Parse(File.ReadAllText(f)) is JsonObject o && Valid(o) && Path.GetFileNameWithoutExtension(f) == Str(o["crystal_id"])![5..]
                        && File.Exists(Path.ChangeExtension(f, ".cif")))
                        list.Add(o);
                }
                catch (Exception) { } // 読めない要約は飛ばす
        }
        return [.. list.OrderByDescending(o => Str(o["last_imported_utc"]), StringComparer.Ordinal)];
    }

    public static readonly McpToolEntry ListTool = new(
        McpToolCatalog.MakeTool("list_imported_crystals", "List imported crystals",
            "List the crystals imported from the user's files with import_input, in this or earlier sessions (newest first). " +
            "Their crystal_ids work in every tool without importing the file again. What is returned for each follows the user's privacy setting: " +
            "the id, import time and counts only, or also the formula, space group and cell, or everything including the name and the file path.",
            """
            {
              "type": "object",
              "properties": {
                "limit": { "type": "integer", "minimum": 1, "maximum": 200, "default": 50, "description": "How many to list." }
              },
              "additionalProperties": false
            }
            """, readOnly: true, idempotent: true),
        (args, ct) => ValueTask.FromResult(List(args.Int("limit", 1, 200, 50))),
        ["limit"]);

    static ModelContextProtocol.Protocol.CallToolResult List(int limit)
    {
        var policy = ResultStore.ReturnPolicy;
        var all = Entries();
        var items = new JsonArray();
        var lines = new StringBuilder();
        foreach (var e in all.Take(limit))
        {
            var o = new JsonObject
            {
                ["crystal_id"] = e["crystal_id"]?.DeepClone(), ["imported_utc"] = e["imported_utc"]?.DeepClone(), ["last_imported_utc"] = e["last_imported_utc"]?.DeepClone(),
                ["atom_sites"] = e["atom_sites"]?.DeepClone(),
                ["adp"] = policy == "strict" ? (Str(e["adp"]) == "none" ? "none" : "present") : e["adp"]?.DeepClone(),
            };
            if (policy != "strict")
                foreach (var k in new[] { "formula", "space_group", "space_group_number", "cell_angstrom_degree" }) o[k] = e[k]?.DeepClone();
            if (policy == "all")
                foreach (var k in new[] { "name", "source" }) o[k] = e[k]?.DeepClone();
            items.Add(o);
            lines.Append($"\n- {Str(o["crystal_id"])}" + (policy == "strict" ? "" : $": {Str(o["formula"]) ?? "?"} ({Str(o["space_group"])})")
                + (policy == "all" && Str(o["name"]) is { } nm ? $", {nm}" : "") + $", imported {Str(o["last_imported_utc"])}");
        }
        var text = all.Count == 0 ? "No crystals have been imported from the user's files yet (import_input)."
            : $"{all.Count} imported crystal(s){(all.Count > limit ? $", the newest {limit} listed" : "")}:{lines}";
        return McpToolCatalog.Ok(new JsonObject { ["total"] = all.Count, ["disclosure"] = policy switch { "all" => "full", "strict" => "minimal", _ => "basic" }, ["crystals"] = items }, text);
    }

    public static readonly McpToolEntry ForgetTool = new(
        McpToolCatalog.MakeTool("forget_imported_crystal", "Forget an imported crystal",
            "Delete the copy of an imported crystal that ReciPro keeps on this computer for later sessions, and stop accepting its crystal_id. " +
            "Results already computed from it (job folders, including the files written by show_result) are not deleted. Other sessions stop accepting the id at their next use. Use it when the user asks to remove a structure.",
            """
            {
              "type": "object",
              "properties": {
                "crystal_id": { "type": "string", "minLength": 21, "maxLength": 21, "description": "A user: id from import_input or list_imported_crystals." }
              },
              "required": ["crystal_id"],
              "additionalProperties": false
            }
            """, readOnly: false, idempotent: true),
        (args, ct) => ValueTask.FromResult(Forget(args.String("crystal_id", 21, 21, required: true))),
        ["crystal_id"]);

    static ModelContextProtocol.Protocol.CallToolResult Forget(string crystalId)
    {
        if (rxId.Match(crystalId) is not { Success: true } m)
            throw new McpToolException(new McpError("INVALID_ARGUMENT", "Only crystals imported from the user's files (user: ids) can be forgotten.", "/crystal_id",
                Expected: "user: followed by 16 hexadecimal digits"));
        var stem = Path.Combine(Dir, m.Groups[1].Value);
        bool existed;
        lock (gate)
        {
            existed = File.Exists(stem + ".json") || File.Exists(stem + ".cif");
            if (existed) File.Delete(stem + ".json"); // 要約を先に消す (写しだけ残っても一覧・読み直しの対象にならない)
            if (existed) File.Delete(stem + ".cif");
        }
        kept.TryRemove(crystalId, out _);
        var known = CrystalCatalog.ForgetUser(crystalId);
        return McpToolCatalog.Ok(new JsonObject { ["crystal_id"] = crystalId, ["forgotten"] = existed || known },
            existed || known ? $"Forgot {crystalId}: its kept copy was deleted and the id is no longer accepted. Results already computed from it were kept."
                : $"{crystalId} was not kept on this computer; nothing to forget.");
    }
}
