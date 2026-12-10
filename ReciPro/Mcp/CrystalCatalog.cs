using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace ReciPro.Mcp;

/// <summary>261211Cl 追加: MCP の標準の結晶 (standard-crystals.json の 1 項目)</summary>
internal sealed record StandardMaterial(string Key, string[] Aliases, string Formula, string PreferredRecord,
    double? TemperatureK, double? PressureGpa, string Handedness, string Citation, McpNote[] Notes, Builtin Builtin = null);

/// <summary>261211Cl 追加: 同梱のレコードを元に、出典を合わせて作る標準 (builtin:)。いまは等方の B を全原子に入れるだけ</summary>
internal sealed record Builtin(string BaseRecord, double BisoAngstrom2);

/// <summary>261211Cl 追加: 解決した結晶。CrystalId = 住所 (RecordKey) + 計算に使う値の版 (ContentHash の先頭 16 桁)</summary>
internal sealed record ResolvedCrystal(string CrystalId, string RecordKey, string ContentSha256, Crystal2 Record, StandardMaterial Material, string Origin)
{
    /// <summary>計算ごとに新しい Crystal を作る (仕事どうしで状態を共有しない)</summary>
    public Crystal CreateCrystal() => Record.ToCrystal();
}

/// <summary>261211Cl 追加: 結晶の名前の解決 (resolve_crystal)。P0 は標準の表だけを引く (P1 で同梱 AMCSD・ローカルの COD へ広げる)。
/// 由来 (origin) は同梱の公開 DB なので public</summary>
internal static class CrystalCatalog
{
    static readonly Lazy<StandardMaterial[]> standards = new(LoadStandards);
    static readonly Lazy<Dictionary<string, Crystal2>> records = new(LoadRecords, LazyThreadSafetyMode.ExecutionAndPublication);
    static readonly ConcurrentDictionary<string, ResolvedCrystal> resolved = new();

    #region 読み込み
    static StandardMaterial[] LoadStandards()
    {
        using var s = typeof(CrystalCatalog).Assembly.GetManifestResourceStream("ReciPro.Mcp.standard-crystals.json")
            ?? throw new InvalidOperationException("standard-crystals.json is not embedded.");
        var root = JsonNode.Parse(s)!;
        return [.. root["materials"]!.AsArray().Select(m => new StandardMaterial(
            (string)m["key"], [.. m["aliases"]!.AsArray().Select(x => (string)x)], (string)m["formula"], (string)m["preferred_record"],
            (double?)m["temperature_k"], (double?)m["pressure_gpa"], (string)m["handedness"], (string)m["citation"],
            [.. (m["notes"]?.AsArray() ?? []).Select(n => new McpNote((string)n["code"], (string)n["message"], (string)n["message_ja"]))],
            m["builtin"] is JsonObject b ? new Builtin((string)b["base_record"], (double)b["biso_angstrom2"]) : null))];
    }

    /// <summary>同梱の AMCSD.cdb4 から、標準の表が名指すレコードだけを取り出す (鍵 = "amcsd:0006362")。初回の解決のときに読む (接続・道具の一覧を待たせない)</summary>
    static Dictionary<string, Crystal2> LoadRecords()
    {
        var wanted = standards.Value.Select(m => m.Builtin?.BaseRecord ?? m.PreferredRecord).Where(k => k.StartsWith("amcsd:", StringComparison.Ordinal)).ToHashSet();
        var path = Path.Combine(AppContext.BaseDirectory, "AMCSD.cdb4");
        var dict = new Dictionary<string, Crystal2>();
        foreach (var c in CrystalDatabaseReader.ReadRecords(path))
        {
            var key = RecordKeyOf(c);
            if (key != null && wanted.Contains(key) && !dict.ContainsKey(key))
                dict[key] = c;
        }
        return dict;
    }

    /// <summary>AMCSD のレコードの住所。fileName は「Quartz__0006362」の形 (AmcsdBuild が原本のファイル名から付ける)</summary>
    static string RecordKeyOf(Crystal2 c)
    {
        if (c.fileName == null || c.datatype != (byte)Crystal2.DataType.AMCSD) return null;
        var i = c.fileName.LastIndexOf("__", StringComparison.Ordinal);
        var num = i >= 0 ? c.fileName[(i + 2)..] : c.fileName;
        return num.Length > 0 && num.All(char.IsAsciiDigit) ? "amcsd:" + num : null;
    }
    #endregion

    #region 内容の版 (crystal_id)
    /// <summary>261211Cl 追加: 計算に使う値の正準な表現の SHA-256。表示名・文献・DB の並び・粉末線は材料にしない。
    /// 数値は往復できる書式 ("R")、原子は正準な文字列の順に並べる (重複は保つ)</summary>
    internal static string ContentSha256(Crystal2 c)
    {
        var inv = CultureInfo.InvariantCulture;
        string val(string text) => text == null ? "-" : Crystal2.Decompose(text, c.sym).Value.ToString("R", inv);
        var sym = SymmetryStatic.Symmetries[c.sym];
        var sb = new StringBuilder();
        sb.Append("recipro-crystal-v1\n");
        sb.Append("cell:").AppendJoin(',', c.CellTexts.Select(val)).Append('\n');
        sb.Append("sg:").Append(sym.SpaceGroupHallStr).Append('|').Append(sym.SpaceGroupHMfullStr).Append('\n');
        var atoms = (c.atoms ?? []).Select(a => string.Join(';',
            $"Z={a.AtomNo}", $"sx={a.SubXray}", $"se={a.SubElectron}",
            "pos=" + string.Join(',', (a.PositionTexts ?? []).Select(val)),
            "occ=" + val(a.OccText), $"iso={a.IsIso}", $"U={a.IsU}", "b=" + val(a.IsoText),
            "aniso=" + (a.AnisoTexts == null ? "-" : string.Join(',', a.AnisoTexts.Select(val)))))
            .OrderBy(s => s, StringComparer.Ordinal);
        foreach (var a in atoms) sb.Append("atom:").Append(a).Append('\n');
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(sb.ToString())));
    }

    static ResolvedCrystal Register(string recordKey, StandardMaterial m)
    {
        var baseKey = m?.Builtin?.BaseRecord ?? recordKey;
        if (!records.Value.TryGetValue(baseKey, out var c))
            throw new McpToolException(new McpError("RECORD_NOT_FOUND", $"The record {baseKey} is not in the bundled database.", Retryable: false));
        if (m?.Builtin is { } b)
        {
            // 元のレコードの写しに等方の B (Å²) を入れる (元のレコードは書き換えない)
            c = Crystal2.Deserialize(Crystal2.Serialize(c));
            foreach (var a in c.atoms)
            {
                (a.IsIso, a.IsU, a.AnisoTexts) = (true, false, null);
                a.IsoText = b.BisoAngstrom2.ToString("R", CultureInfo.InvariantCulture);
            }
        }
        var sha = ContentSha256(c);
        var r = new ResolvedCrystal($"{recordKey}@{sha[..16]}", recordKey, sha, c, m, "public");
        resolved.TryAdd(r.CrystalId, r);
        return r;
    }

    /// <summary>261211Cl 追加: crystal_id から結晶を引く。このプロセスで解決していなくても、住所から読み直して版 (ハッシュ) が合えば受ける (クライアントが前の接続の ID を使う場合)</summary>
    public static ResolvedCrystal Get(string crystalId, string field = "/crystal_id")
    {
        if (resolved.TryGetValue(crystalId, out var r)) return r;
        var at = crystalId.IndexOf('@');
        var key = at > 0 ? crystalId[..at] : crystalId;
        var m = standards.Value.FirstOrDefault(s => s.PreferredRecord == key);
        if (m == null)
            throw new McpToolException(new McpError("UNKNOWN_CRYSTAL_ID", $"Unknown crystal_id '{crystalId}'.", field,
                Expected: "an id returned by resolve_crystal", Suggestion: "Call resolve_crystal first."));
        r = Register(key, m);
        if (r.CrystalId != crystalId)
            throw new McpToolException(new McpError("CRYSTAL_VERSION_MISMATCH",
                $"The record {key} has changed since the id '{crystalId}' was issued; its current id is '{r.CrystalId}'.", field,
                Suggestion: "Call resolve_crystal again and use the new crystal_id."));
        return r;
    }
    #endregion

    #region resolve_crystal
    static string Normalize(string s) => s.Normalize(NormalizationForm.FormKC).Trim().ToLowerInvariant();

    /// <summary>化学式の正準形 (元素記号の大文字小文字は保つ。並びは元素ごとの数の表)</summary>
    static string FormulaKey(string s)
    {
        s = s.Normalize(NormalizationForm.FormKC).Replace(" ", "");
        var m = System.Text.RegularExpressions.Regex.Matches(s, @"([A-Z][a-z]?)(\d*\.?\d*)");
        if (m.Count == 0 || m.Sum(x => x.Length) != s.Length) return null;
        var d = new SortedDictionary<string, double>(StringComparer.Ordinal);
        foreach (System.Text.RegularExpressions.Match x in m)
            d[x.Groups[1].Value] = d.GetValueOrDefault(x.Groups[1].Value) + (x.Groups[2].Value.Length > 0 ? double.Parse(x.Groups[2].Value, CultureInfo.InvariantCulture) : 1);
        return string.Join(" ", d.Select(kv => $"{kv.Key}{kv.Value.ToString(CultureInfo.InvariantCulture)}"));
    }

    /// <summary>ReciPro の HM 記号の書き方 ("P3sub221" = P3₂21) を Unicode の下付きに</summary>
    static string PlainHM(string s) => System.Text.RegularExpressions.Regex.Replace(s ?? "", @"sub(\d)", m => ((char)('₀' + (m.Groups[1].Value[0] - '0'))).ToString());

    static JsonObject Describe(ResolvedCrystal r)
    {
        var c = r.Record;
        var sym = SymmetryStatic.Symmetries[c.sym];
        var crystal = r.CreateCrystal();
        var adp = crystal.Atoms.All(a => a.Dsf.IsZero) ? "none"
            : crystal.Atoms.Any(a => !a.Dsf.UseIso && !a.Dsf.IsZero) ? "anisotropic" : "isotropic";
        var (A, B, C, Alpha, Beta, Gamma) = c.CellOnlyValue;
        return new JsonObject
        {
            ["crystal_id"] = r.CrystalId,
            ["record_key"] = r.RecordKey,
            ["name"] = c.name,
            ["formula"] = crystal.ChemicalFormulaSum,
            ["space_group"] = PlainHM(sym.SpaceGroupHMStr),
            ["space_group_number"] = sym.SpaceGroupNumber,
            ["space_group_full"] = PlainHM(sym.SpaceGroupHMfullStr),
            ["setting_hall"] = sym.SpaceGroupHallStr, // 設定 (軸の取り方・原点) を一意に表す
            ["cell_angstrom_degree"] = new JsonArray(A, B, C, Alpha, Beta, Gamma),
            ["temperature_k"] = r.Material?.TemperatureK,
            ["pressure_gpa"] = r.Material?.PressureGpa,
            ["adp"] = adp,
            ["handedness"] = r.Material?.Handedness,
            ["citation"] = r.Material?.Citation,
            ["record_authors"] = c.auth,
            ["record_journal"] = c.jour,
            ["origin"] = r.Origin,
        };
    }

    public static readonly McpToolEntry ResolveCrystalTool = new(
        McpToolCatalog.MakeTool("resolve_crystal", "Resolve a crystal",
            "Find a crystal by name or formula (English or Japanese, e.g. \"quartz\", \"石英\", \"SiO2\") and return candidate crystal_ids. " +
            "resolution is exact, ambiguous (several candidates: ask the user or pick with care) or not_found. " +
            "The first version knows a small table of standard crystals; pass notes[] on to the user.",
            """
            {
              "type": "object",
              "properties": {
                "query": { "type": "string", "minLength": 1, "maxLength": 128, "description": "Name, alias, formula or record key (e.g. amcsd:0006362)." },
                "limit": { "type": "integer", "minimum": 1, "maximum": 20, "default": 5 }
              },
              "required": ["query"],
              "additionalProperties": false
            }
            """, readOnly: true, idempotent: true),
        (args, ct) => ValueTask.FromResult(Resolve(args.String("query", 1, 128, required: true), args.Int("limit", 1, 20, 5))),
        ["query", "limit"]);

    static ModelContextProtocol.Protocol.CallToolResult Resolve(string query, int limit)
    {
        var q = Normalize(query);
        var std = standards.Value;
        List<StandardMaterial> hits;
        var byAlias = std.Where(m => m.Key == q || m.PreferredRecord == q || m.Aliases.Any(a => Normalize(a) == q)).ToList();
        if (byAlias.Count > 0) hits = byAlias;
        else
        {
            var fk = FormulaKey(query);
            hits = fk == null ? [] : [.. std.Where(m => FormulaKey(m.Formula) == fk)];
        }
        var candidates = hits.Take(limit).Select(m => Register(m.PreferredRecord, m)).ToList();
        var resolution = candidates.Count == 0 ? "not_found" : hits.Count == 1 ? "exact" : "ambiguous";
        var structured = new JsonObject
        {
            ["query"] = query,
            ["resolution"] = resolution,
            ["candidates"] = new JsonArray([.. candidates.Select(c => (JsonNode)Describe(c))]),
        };
        var notes = resolution == "exact" ? candidates[0].Material.Notes : [];
        string text = resolution switch
        {
            "exact" => $"Resolved '{query}' to {candidates[0].Record.name} ({candidates[0].RecordKey}), crystal_id {candidates[0].CrystalId}.",
            "ambiguous" => $"'{query}' matches {hits.Count} crystals: " + string.Join("; ", candidates.Select(c => $"{c.Record.name} {c.Material.Handedness} ({c.CrystalId})")) + ". Ask the user which one is meant.",
            _ => $"No standard crystal matches '{query}'. Known: " + string.Join(", ", std.Select(m => m.Aliases.FirstOrDefault(a => a.All(char.IsAscii)) ?? m.Key)) + ".",
        };
        return McpToolCatalog.Ok(structured, text, notes);
    }
    #endregion
}
