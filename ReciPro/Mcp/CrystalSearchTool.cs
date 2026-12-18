using ModelContextProtocol.Protocol;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text; // 261218Cl 追加: GroupRuleText.Describe
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace ReciPro.Mcp;

/// <summary>261217Cl 追加: search_crystals (同梱の AMCSD を条件で絞り、件数と一覧を返す。CO₃ などの基の判定・つながり・ケイ酸塩の分類つき)。
/// 発端: 「炭酸塩鉱物は何個？」に、AI が自分で AMCSD を全件読む C# を書き始めた (12-17)。設計は codex2 と相談した
/// (.project-guidance/reports/codex2_261217_mcp_search/)。元素の条件は化学式で、基は原子の座標で見る。結晶 ID は作らない (続けて計算するなら resolve_crystal に住所を渡す)。
/// 対象は同梱の AMCSD だけ (利用者の CIF は含めない)。名前つきの基の判定の結果は接続の間だけ覚える (自由な指定は覚えない)。
/// 絞り込みの順: 名前・空間群・元素 → 基 → モデル・温度・圧力 (除いた数は、基に合った記録の中で数える)
/// 261218Cl 変更: 検索の判定は核へ移った (Crystallography の CrystalSearch・CrystalGroupSearch)。基の判定の呼び名を CrystalSearch.X から CrystalGroupSearch.X に (中身は不変)</summary>
internal static class CrystalSearchTool
{
    const int MaxLimit = 500, MaxOffset = 1_000_000;
    static readonly string[] Systems = ["triclinic", "monoclinic", "orthorhombic", "tetragonal", "trigonal", "hexagonal", "cubic"];
    static readonly string[] Linkages = ["isolated", "linked"];
    static readonly string[] Networks = ["Si+Al", "Si"];
    static readonly string[] Classes = [.. Enum.GetValues<SilicateClass>().Select(CrystalGroupSearch.Name)];
    static readonly (string Name, int Max)[] ElementArgs = [("elements_all", 30), ("elements_any", 30), ("elements_none", 30), ("elements_only", 103)];

    /// <summary>名前つきの基の判定の表 (候補 = 原子の一覧に中心と配位子の元素を含むレコード、全件を 1 回で判定する)。SiO4 は網 (Si+Al / Si) ごとに別の表</summary>
    sealed record GroupTable(Dictionary<string, GroupMatch> Matches, HashSet<string> Unassessed);
    static readonly Dictionary<string, GroupTable> tables = [];
    static readonly object tableLock = new();

    // 261218Cl 変更: Schema の any_axis_order の説明を「軸の並べ替えと反転 (反転した軸を挟む 2 つの角が 180° − 角)」に (旧: 角を 180° − 角に置き換えて)
    public static readonly McpToolEntry Tool = new(
        McpToolCatalog.MakeTool("search_crystals", "Search crystals",
            "Counts and lists records of the bundled AMCSD database (about 22,000 published crystal structures) that meet all the given conditions: " +
            "elements in the chemical formula (all / any / none / only, number of elements), part of the mineral name, part of the reference (authors, journal, title, locality), publication year, " +
            "space group or crystal system, lattice parameters or cell volume (optionally in any axis order), density, d-spacings matched to the powder lines (to identify an unknown phase), temperature and pressure of the study, " +
            "and a structural group judged from the atomic coordinates: named groups such as \"CO3\" (carbonate groups) or \"SiO4\" (silicate tetrahedra), " +
            "whether the group is isolated or linked to others through shared oxygen (e.g. orthophosphate PO4 versus P2O7), " +
            "the silicate class (nesosilicate, sorosilicate, cyclosilicate, inosilicate, phyllosilicate, tectosilicate) from the topology of the network of Si and tetrahedral Al, " +
            "or a free coordination test. Use this, not code of your own, to answer questions such as \"how many carbonates are in the database\". Use limit = 0 for counts only. " +
            "Returns total_records and distinct_names (different registered names; not a count of mineral species) and, page by page, the records (record key, name, formula, space group, cell, density); " +
            "one_per_name lists one record per name instead. " +
            "Pass a record key to resolve_crystal for calculations. Answers in the same call (no job); the first search with a named group takes a few seconds.",
            $$"""
            {
              "type": "object",
              "properties": {
                "elements_all": { "type": "array", "minItems": 1, "maxItems": 30, "items": { "type": "string", "minLength": 1, "maxLength": 3 }, "description": "Element symbols (H to Lr) that must all be in the chemical formula, e.g. [\"Ca\", \"C\", \"O\"]." },
                "elements_any": { "type": "array", "minItems": 1, "maxItems": 30, "items": { "type": "string", "minLength": 1, "maxLength": 3 }, "description": "At least one of these elements is in the formula." },
                "elements_none": { "type": "array", "minItems": 1, "maxItems": 30, "items": { "type": "string", "minLength": 1, "maxLength": 3 }, "description": "None of these elements is in the formula." },
                "elements_only": { "type": "array", "minItems": 1, "maxItems": 103, "items": { "type": "string", "minLength": 1, "maxLength": 3 }, "description": "The formula has no element outside this list (not all need be present). Give the same list to elements_all for an exact element set." },
                "name_contains": { "type": "string", "minLength": 1, "maxLength": 64, "description": "Part of the English name in the record (case and repeated spaces ignored). Group names such as \"garnet\" do not find pyrope; use the mineral name." },
                "space_group": { "type": "integer", "minimum": 1, "maximum": 230 },
                "crystal_system": { "type": "string", "enum": ["triclinic", "monoclinic", "orthorhombic", "tetragonal", "trigonal", "hexagonal", "cubic"] },
                "group": {
                  "description": "A structural group judged from the atomic coordinates. A name ({{string.Join(", ", CrystalGroupSearch.Named.Select(r => r.Name))}}) uses a tested geometric rule; an object asks for a center atom with exactly count ligand atoms within max_distance_angstrom (none closer than min_distance_angstrom).",
                  "oneOf": [
                    { "type": "string", "enum": [{{string.Join(", ", CrystalGroupSearch.Named.Select(r => $"\"{r.Name}\""))}}] },
                    { "type": "object",
                      "properties": {
                        "center": { "type": "string", "minLength": 1, "maxLength": 3 },
                        "ligand": { "type": "string", "minLength": 1, "maxLength": 3, "default": "O" },
                        "count": { "type": "integer", "minimum": 1, "maximum": 32 },
                        "max_distance_angstrom": { "type": "number", "exclusiveMinimum": 0, "maximum": 5 },
                        "min_distance_angstrom": { "type": "number", "minimum": 0, "maximum": 5, "default": 0 }
                      },
                      "required": ["center", "count", "max_distance_angstrom"],
                      "additionalProperties": false }
                  ]
                },
                "linkage": { "type": "string", "enum": ["isolated", "linked"], "description": "With a named group: isolated = at least one matching site shares none of its oxygens with another center of the network (orthoanions such as SiO4 in olivine or PO4 in apatite); linked = at least one site shares an oxygen (Si2O7, P2O7, rings, chains, sheets, frameworks). A record with both kinds of sites matches both." },
                "silicate_class": { "type": "string", "enum": [{{string.Join(", ", Classes.Select(c => $"\"{c}\""))}}], "description": "The main silicate class of the record, from the topology of the tetrahedral network (implies group SiO4). The order neso < soro < cyclo < ino < phyllo < tecto picks the main class when several units occur." },
                "network": { "type": "string", "enum": ["Si+Al", "Si"], "description": "For group SiO4 (implied if group is omitted; default Si+Al): the tetrahedral network used for linkage and silicate_class. Si+Al also links SiO4 through tetrahedral AlO4 (feldspars, micas, zeolites); Si uses SiO4 only." },
                "exclude_models": { "type": "boolean", "default": false, "description": "Leave out records whose text calls them hypothetical or computed models." },
                "temperature_k_min": { "type": "number", "minimum": 0, "maximum": 10000 },
                "temperature_k_max": { "type": "number", "minimum": 0, "maximum": 10000 },
                "pressure_gpa_min": { "type": "number", "minimum": 0, "maximum": 10000 },
                "pressure_gpa_max": { "type": "number", "minimum": 0, "maximum": 10000, "description": "Temperature and pressure ranges keep only records that state the value." },
                "reference_contains": { "type": "string", "minLength": 1, "maxLength": 64, "description": "Part of the authors, journal, title or notes (locality, sample) of the record (case ignored), e.g. \"Hazen\" or \"American Mineralogist\"." },
                "year_min": { "type": "integer", "minimum": 1800, "maximum": 2200, "description": "Publication year range (records with no year are left out)." },
                "year_max": { "type": "integer", "minimum": 1800, "maximum": 2200 },
                "element_count_min": { "type": "integer", "minimum": 1, "maximum": 103, "description": "Number of different elements in the formula, e.g. 2 and 2 for binary compounds." },
                "element_count_max": { "type": "integer", "minimum": 1, "maximum": 103 },
                "cell": { "type": "object", "description": "Lattice parameters as given in the record (its own setting). Give any of a, b, c (Å), alpha, beta, gamma (degrees), volume (Å³).",
                  "properties": {
                    "a": { "type": "number", "exclusiveMinimum": 0, "maximum": 1000 }, "b": { "type": "number", "exclusiveMinimum": 0, "maximum": 1000 }, "c": { "type": "number", "exclusiveMinimum": 0, "maximum": 1000 },
                    "alpha": { "type": "number", "exclusiveMinimum": 0, "exclusiveMaximum": 180 }, "beta": { "type": "number", "exclusiveMinimum": 0, "exclusiveMaximum": 180 }, "gamma": { "type": "number", "exclusiveMinimum": 0, "exclusiveMaximum": 180 },
                    "volume": { "type": "number", "exclusiveMinimum": 0, "maximum": 1000000000 },
                    "length_tolerance_percent": { "type": "number", "minimum": 0, "maximum": 20, "default": 1, "description": "Relative tolerance of lengths (the volume uses three times this)." },
                    "angle_tolerance_deg": { "type": "number", "minimum": 0, "maximum": 30, "default": 1 },
                    "any_axis_order": { "type": "boolean", "default": false, "description": "Also match with the axes permuted or reversed (other settings of the same lattice; reversing an axis turns the two angles at that axis into 180° − angle); still not a reduced-cell comparison." }
                  },
                  "additionalProperties": false },
                "density_min": { "type": "number", "minimum": 0, "maximum": 30, "description": "Density range in g/cm³ (the density stated in the record)." },
                "density_max": { "type": "number", "minimum": 0, "maximum": 30 },
                "d_spacings_angstrom": { "type": "array", "minItems": 1, "maxItems": 10, "items": { "type": "number", "minimum": 0.5, "maximum": 100 }, "description": "Measured d-spacings (Å); every one must match a powder line of the record. Results are ranked by the mean deviation." },
                "d_tolerance_percent": { "type": "number", "exclusiveMinimum": 0, "maximum": 10, "default": 1 },
                "d_lines": { "type": "string", "enum": ["strong", "listed"], "default": "strong", "description": "strong = the 16 strongest X-ray powder lines (Cu Kα, 2θ ≤ 150°), as in ReciPro's database search; listed = all lines stored in the database (up to 12 strongest per interval of d, down to 0.8 Å), better for electron diffraction, where intensities differ." },
                "one_per_name": { "type": "boolean", "default": false, "description": "List one record per registered name (the first in the order) with records_with_this_name; totals stay record counts." },
                "limit": { "type": "integer", "minimum": 0, "maximum": {{MaxLimit}}, "default": 50, "description": "Records to list (0 = counts only)." },
                "offset": { "type": "integer", "minimum": 0, "maximum": {{MaxOffset}}, "default": 0 }
              },
              "additionalProperties": false
            }
            """, readOnly: true, idempotent: true),
        async (args, ct) => await Task.Run(() => Run(args, ct), ct).ConfigureAwait(false),
        [.. ElementArgs.Select(e => e.Name), "name_contains", "space_group", "crystal_system", "group", "linkage", "silicate_class", "network", "exclude_models",
            "temperature_k_min", "temperature_k_max", "pressure_gpa_min", "pressure_gpa_max", "limit", "offset",
            "reference_contains", "year_min", "year_max", "element_count_min", "element_count_max", "cell", "density_min", "density_max", // 261217Cl 追加
            "d_spacings_angstrom", "d_tolerance_percent", "d_lines", "one_per_name"]);

    static McpToolException Bad(string field, string expected, string message = null) =>
        new(new McpError("INVALID_ARGUMENT", message ?? $"Argument '{field.TrimStart('/')}' is invalid.", field, Expected: expected));

    /// <summary>元素記号の配列 → 元素の集合。省略なら null。配列の長さと各記号の長さは Schema と同じに検査する</summary>
    static UInt128? ReadElements(McpArgs args, string name, int maxItems)
    {
        if (!args.Has(name)) return null;
        var expected = $"array of 1..{maxItems} element symbols (H to Lr) such as [\"Ca\", \"C\", \"O\"]";
        var v = args.Raw(name);
        if (v.ValueKind != JsonValueKind.Array || v.GetArrayLength() is 0 || v.GetArrayLength() > maxItems) throw Bad("/" + name, expected);
        var set = UInt128.Zero;
        int i = 0;
        foreach (var e in v.EnumerateArray())
        {
            var s = e.ValueKind == JsonValueKind.String ? e.GetString() : null;
            var z = s is { Length: >= 1 and <= 3 } ? CrystalSearch.ElementNumber(s) : 0;
            if (z == 0) throw Bad($"/{name}/{i}", expected, $"'{s ?? e.GetRawText()}' is not an element symbol.");
            set |= CrystalSearch.Bit(z);
            i++;
        }
        return set;
    }

    /// <summary>group の引数 → 規則と、名前つきか</summary>
    static (GroupRule Rule, bool Named) ReadGroup(McpArgs args)
    {
        var v = args.Raw("group");
        var names = string.Join(", ", CrystalGroupSearch.Named.Select(r => r.Name));
        var expected = $"one of {names}, or an object {{center, ligand, count, max_distance_angstrom}}";
        if (v.ValueKind == JsonValueKind.String)
            return CrystalGroupSearch.FindNamed(v.GetString() ?? "") is { } named ? (named, true) : throw Bad("/group", expected, $"Unknown group '{v.GetString()}'.");
        if (v.ValueKind != JsonValueKind.Object) throw Bad("/group", expected);

        string[] allowed = ["center", "ligand", "count", "max_distance_angstrom", "min_distance_angstrom"];
        foreach (var p in v.EnumerateObject())
            if (!allowed.Contains(p.Name)) throw Bad("/group/" + p.Name, "one of: " + string.Join(", ", allowed), $"Unknown property '{p.Name}' in group.");
        int element(string name, string def)
        {
            if (!v.TryGetProperty(name, out var e) || e.ValueKind == JsonValueKind.Null)
                return def != null ? CrystalSearch.ElementNumber(def) : throw new McpToolException(new McpError("MISSING_ARGUMENT", $"group.{name} is required.", "/group/" + name));
            var s = e.ValueKind == JsonValueKind.String ? e.GetString() : null;
            var z = s is { Length: >= 1 and <= 3 } ? CrystalSearch.ElementNumber(s) : 0;
            return z != 0 ? z : throw Bad("/group/" + name, "element symbol such as \"C\"");
        }
        var center = element("center", null);
        var ligand = element("ligand", "O");
        if (!v.TryGetProperty("count", out var ce) || ce.ValueKind != JsonValueKind.Number || !ce.TryGetInt32(out var count) || count < 1 || count > 32)
            throw Bad("/group/count", "integer in 1..32");
        if (!v.TryGetProperty("max_distance_angstrom", out var mx)) throw new McpToolException(new McpError("MISSING_ARGUMENT", "group.max_distance_angstrom is required.", "/group/max_distance_angstrom"));
        var max = McpArgs.NumberOf(mx, "group/max_distance_angstrom", 0, 5, minExclusive: true);
        var min = v.TryGetProperty("min_distance_angstrom", out var mn) && mn.ValueKind != JsonValueKind.Null ? McpArgs.NumberOf(mn, "group/min_distance_angstrom", 0, 5) : 0;
        if (min >= max) throw Bad("/group/min_distance_angstrom", "less than max_distance_angstrom");
        return (new GroupRule($"{AtomStatic.AtomicName(center)}{AtomStatic.AtomicName(ligand)}{count}", center, ligand, count, min, max), false);
    }

    /// <summary>候補のレコードを 1 回の走査で判定する。候補の本体はその場で捨てる (codex2 の直す点 7: 全件の本体を覚えない)。
    /// 走査が終わっても読めなかった候補があれば、不完全な表として例外にする</summary>
    static GroupTable Evaluate(GroupRule rule, HashSet<string> candidates, bool connect, bool siliconOnly, CancellationToken ct)
    {
        var matches = new Dictionary<string, GroupMatch>();
        var unassessed = new HashSet<string>();
        var left = candidates.Count;
        if (left == 0) return new(matches, unassessed);
        foreach (var (key, rec) in CrystalCatalog.ScanRecords())
        {
            ct.ThrowIfCancellationRequested();
            if (!candidates.Contains(key)) continue;
            Crystal crystal = null;
            try { crystal = rec.ToCrystal(); }
            catch (Exception e) when (e is not OperationCanceledException) { Console.Error.WriteLine($"[recipro-mcp] search_crystals: {key} could not be read: {e.Message}"); }
            (bool ok, GroupMatch? m) = (false, null);
            // 1 件の壊れた結晶で検索全体を誤りにしない (判定できなかった記録として数える。codex2 a5 §4)
            try { if (crystal != null) (ok, m) = CrystalGroupSearch.Evaluate(crystal, rule, connect, siliconOnly); }
            catch (Exception e) when (e is not OperationCanceledException) { Console.Error.WriteLine($"[recipro-mcp] search_crystals: {key} could not be assessed: {e.Message}"); }
            if (!ok) unassessed.Add(key);
            else if (m is { } mm) matches[key] = mm;
            if (--left == 0) break;
        }
        if (left != 0) throw new InvalidOperationException($"The database scan ended with {left} of {candidates.Count} candidate records unread.");
        return new(matches, unassessed);
    }

    static bool HasBoth(AmcsdEntry e, GroupRule r) =>
        (e.AtomElements & CrystalSearch.Bit(r.Center)) != 0 && (e.AtomElements & CrystalSearch.Bit(r.Ligand)) != 0;

    /// <summary>名前つきの基の表 (全件の候補で 1 回だけ作る。つながりも調べ、SiO4 はケイ酸塩の分類も)</summary>
    static GroupTable NamedTable(GroupRule rule, bool siliconOnly, CancellationToken ct)
    {
        var key = rule.Name + (siliconOnly ? "/Si" : "");
        lock (tableLock)
        {
            ct.ThrowIfCancellationRequested();
            if (tables.TryGetValue(key, out var t)) return t;
            var candidates = CrystalCatalog.Entries.Where(e => HasBoth(e, rule)).Select(e => e.Key).ToHashSet();
            t = Evaluate(rule, candidates, true, siliconOnly, ct);
            ct.ThrowIfCancellationRequested();
            tables[key] = t;
            return t;
        }
    }

    /// <summary>警告の名前 (英語。MCP の出力)</summary>
    static readonly (NetworkWarning Flag, string Name, string Text)[] Warnings =
    [
        (NetworkWarning.MinorityNetworkSite, "minority_network_site", "a network position whose network atoms add up to less than half occupancy (e.g. 1 % Al on the Be site of beryl)"),
        (NetworkWarning.PartialBridgeOxygen, "partial_bridge_oxygen", "a bridging oxygen position that is only partly occupied"),
        (NetworkWarning.SharedPolyhedronEdge, "shared_polyhedron_edge", "two centers share two or more oxygen positions (edge or face sharing, or overlapping disordered positions)"),
        (NetworkWarning.OxygenSharedByThreeOrMoreCenters, "oxygen_shared_by_three_or_more_centers", "one oxygen shared by three or more centers"),
        (NetworkWarning.TwoCenterRing, "two_center_ring", "a finite ring of only two centers (edge sharing, not an ordinary ring)"),
        (NetworkWarning.ComplexRing, "complex_ring", "a finite ring system of three or more centers that is not a single ring (may be genuine, e.g. osumilite double rings)"),
    ];

    /// <summary>範囲の比較 (索引の値は文面からの単位の換算で丸めの誤差を含むので、相対 1e-9 の余裕を持たせる)</summary>
    static bool InRange(double v, double min, double max)
    {
        var tol = 1e-9 * Math.Max(1, Math.Abs(v));
        return v >= min - tol && v <= max + tol;
    }

    /// <summary>261217Cl 追加: cell の引数 → 条件。省略なら null</summary>
    static CrystalSearch.CellQuery ReadCell(McpArgs args)
    {
        if (!args.Has("cell")) return null;
        var v = args.Raw("cell");
        string[] allowed = ["a", "b", "c", "alpha", "beta", "gamma", "volume", "length_tolerance_percent", "angle_tolerance_deg", "any_axis_order"];
        if (v.ValueKind != JsonValueKind.Object) throw Bad("/cell", "object with any of: " + string.Join(", ", allowed));
        foreach (var p in v.EnumerateObject())
            if (!allowed.Contains(p.Name)) throw Bad("/cell/" + p.Name, "one of: " + string.Join(", ", allowed), $"Unknown property '{p.Name}' in cell.");
        double? num(string name, double min, double max, bool minExclusive = true, bool maxExclusive = false)
        {
            if (!v.TryGetProperty(name, out var e) || e.ValueKind == JsonValueKind.Null) return null;
            var x = McpArgs.NumberOf(e, "cell/" + name, min, max, minExclusive: minExclusive);
            return maxExclusive && x >= max ? throw Bad("/cell/" + name, $"number less than {max}") : x;
        }
        var any = false;
        if (v.TryGetProperty("any_axis_order", out var ao) && ao.ValueKind != JsonValueKind.Null)
            any = ao.ValueKind switch { JsonValueKind.True => true, JsonValueKind.False => false, _ => throw Bad("/cell/any_axis_order", "boolean") };
        var q = new CrystalSearch.CellQuery(num("a", 0, 1000), num("b", 0, 1000), num("c", 0, 1000),
            num("alpha", 0, 180, maxExclusive: true), num("beta", 0, 180, maxExclusive: true), num("gamma", 0, 180, maxExclusive: true), num("volume", 0, 1e9),
            (num("length_tolerance_percent", 0, 20, minExclusive: false) ?? 1) / 100, num("angle_tolerance_deg", 0, 30, minExclusive: false) ?? 1, any);
        if (q is { A: null, B: null, C: null, Alpha: null, Beta: null, Gamma: null, Volume: null })
            throw Bad("/cell", "at least one of a, b, c, alpha, beta, gamma, volume", "cell has no lattice parameter.");
        return q;
    }

    static bool ReadBool(McpArgs args, string name) => args.Has(name) && args.Raw(name).ValueKind switch
    {
        JsonValueKind.True => true,
        JsonValueKind.False => false,
        _ => throw Bad("/" + name, "boolean"),
    };

    static CallToolResult Run(McpArgs args, CancellationToken ct)
    {
        var sets = ElementArgs.Select(e => ReadElements(args, e.Name, e.Max)).ToArray();
        var (all, any, none, only) = (sets[0], sets[1], sets[2], sets[3]);
        string nameKey = null;
        if (args.Has("name_contains"))
        {
            nameKey = CrystalCatalog.NormalizeName(args.String("name_contains", 1, 64));
            if (nameKey.Length == 0) throw Bad("/name_contains", "a name with letters", "name_contains is blank.");
        }
        var sg = args.Int("space_group", 1, 230, 0);
        var system = args.Has("crystal_system") ? args.String("crystal_system", 1, 16).ToLowerInvariant() : null;
        if (system != null && !Systems.Contains(system)) throw Bad("/crystal_system", "one of: " + string.Join(", ", Systems));
        if (args.Has("exclude_models") && args.Raw("exclude_models").ValueKind is not (JsonValueKind.True or JsonValueKind.False))
            throw Bad("/exclude_models", "boolean");
        var excludeModels = args.Has("exclude_models") && args.Raw("exclude_models").ValueKind == JsonValueKind.True;
        bool hasT = args.Has("temperature_k_min") || args.Has("temperature_k_max"), hasP = args.Has("pressure_gpa_min") || args.Has("pressure_gpa_max");
        double tMin = args.Number("temperature_k_min", 0, 10000, 0), tMax = args.Number("temperature_k_max", 0, 10000, double.PositiveInfinity);
        double pMin = args.Number("pressure_gpa_min", 0, 10000, 0), pMax = args.Number("pressure_gpa_max", 0, 10000, double.PositiveInfinity);
        if (tMin > tMax) throw Bad("/temperature_k_max", "not less than temperature_k_min");
        if (pMin > pMax) throw Bad("/pressure_gpa_max", "not less than pressure_gpa_min");
        var limit = args.Int("limit", 0, MaxLimit, 50);
        var offset = args.Int("offset", 0, MaxOffset, 0);
        // 261217Cl 追加: 文献・年・元素の数・格子定数・密度・d 値・名前ごとに 1 件
        string refKey = null;
        if (args.Has("reference_contains"))
        {
            refKey = args.String("reference_contains", 1, 64).Trim();
            if (refKey.Length == 0) throw Bad("/reference_contains", "a text with letters", "reference_contains is blank.");
        }
        int yMin = args.Int("year_min", 1800, 2200, 0), yMax = args.Int("year_max", 1800, 2200, int.MaxValue);
        bool hasYear = args.Has("year_min") || args.Has("year_max");
        if (yMin > yMax) throw Bad("/year_max", "not less than year_min");
        int nMin = args.Int("element_count_min", 1, 103, 0), nMax = args.Int("element_count_max", 1, 103, int.MaxValue);
        bool hasCount = args.Has("element_count_min") || args.Has("element_count_max");
        if (nMin > nMax) throw Bad("/element_count_max", "not less than element_count_min");
        var cell = ReadCell(args);
        bool hasDensity = args.Has("density_min") || args.Has("density_max");
        double rhoMin = args.Number("density_min", 0, 30, 0), rhoMax = args.Number("density_max", 0, 30, double.PositiveInfinity);
        if (rhoMin > rhoMax) throw Bad("/density_max", "not less than density_min");
        double[] dQuery = null;
        if (args.Has("d_spacings_angstrom"))
        {
            var v = args.Raw("d_spacings_angstrom");
            if (v.ValueKind != JsonValueKind.Array || v.GetArrayLength() is 0 or > 10) throw Bad("/d_spacings_angstrom", "array of 1..10 numbers in 0.5..100 (Å)");
            dQuery = [.. v.EnumerateArray().Select((e, i) => McpArgs.NumberOf(e, $"d_spacings_angstrom/{i}", 0.5, 100))];
        }
        if (dQuery == null && (args.Has("d_tolerance_percent") || args.Has("d_lines"))) throw Bad("/d_spacings_angstrom", "d_spacings_angstrom as well", "d_tolerance_percent and d_lines need d_spacings_angstrom.");
        var dTol = args.Number("d_tolerance_percent", 0, 10, 1, minExclusive: true) / 100;
        var dLines = args.Has("d_lines") ? args.String("d_lines", 1, 16).ToLowerInvariant() : "strong";
        if (dLines is not ("strong" or "listed")) throw Bad("/d_lines", "strong or listed");
        var onePerName = ReadBool(args, "one_per_name");
        var (rule, named) = args.Has("group") ? ReadGroup(args) : (null, false);
        var linkage = args.Has("linkage") ? args.String("linkage", 1, 16).ToLowerInvariant() : null;
        if (linkage != null && !Linkages.Contains(linkage)) throw Bad("/linkage", "isolated or linked");
        SilicateClass? silicate = null;
        if (args.Has("silicate_class"))
        {
            var s = args.String("silicate_class", 1, 32).ToLowerInvariant();
            silicate = Enum.GetValues<SilicateClass>().FirstOrDefault(c => CrystalGroupSearch.Name(c) == s) is var c && CrystalGroupSearch.Name(c) == s ? c
                : throw Bad("/silicate_class", "one of: " + string.Join(", ", Classes));
            if (rule == null) (rule, named) = (CrystalGroupSearch.FindNamed("SiO4"), true);
            else if (rule.Name != "SiO4" || !named) throw Bad("/silicate_class", "group SiO4 (or no group)", "silicate_class applies to the group SiO4.");
        }
        string network = null;
        if (args.Has("network"))
        {
            var s = args.String("network", 1, 8);
            network = Networks.FirstOrDefault(n => n.Equals(s.Replace(" ", ""), StringComparison.OrdinalIgnoreCase)) ?? throw Bad("/network", "Si+Al or Si");
            if (rule == null) (rule, named) = (CrystalGroupSearch.FindNamed("SiO4"), true);
            else if (rule.Name != "SiO4" || !named) throw Bad("/network", "group SiO4 (or no group)", "network applies to the group SiO4.");
        }
        if (rule is { Name: "SiO4" } && named) network ??= "Si+Al";
        // linkage の検査は silicate_class・network による SiO4 の補完の後で (codex2 a5 §1)
        if (linkage != null && rule == null) throw Bad("/linkage", "a named group", "linkage needs a named group (or silicate_class or network, which imply SiO4).");
        if (linkage != null && !named) throw Bad("/linkage", "a named group", "linkage applies to named groups only.");

        // ① 索引で絞る: 名前・空間群・晶系・元素 (元素は化学式で。化学式が読めない記録は原子の一覧で見る)・文献・年・格子定数・密度・d 値
        var entries = CrystalCatalog.Entries;
        // var hasElements = all != null || any != null || none != null || only != null; // 261217Cl 変更前
        var hasElements = all != null || any != null || none != null || only != null || hasCount; // 261217Cl 変更: 元素の数も化学式で
        var passed = new List<AmcsdEntry>();
        var dMatches = new Dictionary<string, (double[] Lines, double MeanDeviation)>(); // 261217Cl 追加
        int noCell = 0, noDensity = 0, noLines = 0, noYear = 0; // 261217Cl 追加: 値の無い記録 (その条件で除いた数)
        foreach (var e in entries)
        {
            if (nameKey != null && !e.NameKey.Contains(nameKey, StringComparison.Ordinal)) continue;
            if (sg != 0 && e.SpaceGroupNumber != sg) continue;
            if (system != null && CrystalSearch.CrystalSystem(e.SpaceGroupNumber) != system) continue;
            if (refKey != null && !new[] { e.Authors, e.Journal, e.Title, e.RecordNotes }.Any(t => t?.Contains(refKey, StringComparison.OrdinalIgnoreCase) == true)) continue; // 261217Cl 追加
            if (hasElements)
            {
                var set = e.FormulaElements ?? e.AtomElements;
                if (set == 0) continue; // 化学式も原子の一覧も無い記録は、元素の条件に合うとも合わないとも言えない
                if (all is { } a1 && (set & a1) != a1) continue;
                if (any is { } a2 && (set & a2) == 0) continue;
                if (none is { } a3 && (set & a3) != 0) continue;
                if (only is { } a4 && (set & ~a4) != 0) continue;
                if (hasCount && (int)UInt128.PopCount(set) is var n && (n < nMin || n > nMax)) continue; // 261217Cl 追加
            }
            // 261217Cl 追加: 年・格子定数・密度・d 値 (値の無い記録は数えて除く)
            if (hasYear && e.Year == 0) { noYear++; continue; }
            if (hasYear && (e.Year < yMin || e.Year > yMax)) continue;
            if (cell != null && e.Cell is not { } ec) { noCell++; continue; }
            if (cell != null && !CrystalSearch.CellMatches(cell, e.Cell.Value)) continue;
            if (hasDensity && e.Density is not { } rho) { noDensity++; continue; }
            if (hasDensity && !InRange(e.Density.Value, rhoMin, rhoMax)) continue;
            if (dQuery != null)
            {
                IReadOnlyList<double> lines = dLines == "strong" ? e.StrongLines?.Select(x => (double)x).ToArray() : e.Lines?.Select(x => Crystal2.LineToD(x) * 10).ToArray();
                if (lines is not { Count: > 0 }) { noLines++; continue; }
                if (CrystalSearch.MatchLines(dQuery, lines, dTol) is not { } dm) continue;
                dMatches[e.Key] = dm;
            }
            passed.Add(e);
        }

        // ② 基の判定 (名前つきは全件の表から、自由な指定は ① の候補だけ)
        var grouped = new List<(AmcsdEntry E, GroupMatch? M)>();
        int unassessed = 0;
        if (rule == null) grouped.AddRange(passed.Select(e => (e, (GroupMatch?)null)));
        else
        {
            var table = named ? NamedTable(rule, network == "Si", ct) : Evaluate(rule, passed.Where(e => HasBoth(e, rule)).Select(e => e.Key).ToHashSet(), false, false, ct);
            foreach (var e in passed)
            {
                if (table.Matches.TryGetValue(e.Key, out var m))
                {
                    if (linkage == "isolated" && m.IsolatedSites == 0) continue;
                    if (linkage == "linked" && m.LinkedSites == 0) continue;
                    if (silicate is { } sc && m.Silicate != sc) continue;
                    grouped.Add((e, m));
                }
                else if (table.Unassessed.Contains(e.Key)) unassessed++;
            }
        }
        ct.ThrowIfCancellationRequested();

        // ③ モデル・温度・圧力 (除いた数は ② までに合った記録の中で数える)
        int unknownT = 0, unknownP = 0, models = 0;
        var hits = new List<(AmcsdEntry E, GroupMatch? M)>();
        foreach (var h in grouped)
        {
            var e = h.E;
            if (excludeModels && e.IsModel) { models++; continue; }
            if (hasT && e.TemperatureK is not { }) { unknownT++; continue; }
            if (hasT && !InRange(e.TemperatureK.Value, tMin, tMax)) continue;
            if (hasP && (e.PressureGpa is not { } || e.PressureUpperBound)) { unknownP++; continue; }
            if (hasP && !InRange(e.PressureGpa.Value, pMin, pMax)) continue;
            hits.Add(h);
        }
        hits.Sort((x, y) =>
        {
            if (dQuery != null && dMatches[x.E.Key].MeanDeviation.CompareTo(dMatches[y.E.Key].MeanDeviation) is var dc and not 0) return dc; // 261217Cl 追加: d 値の検索はずれの小さい順
            var c = string.CompareOrdinal(x.E.NameKey, y.E.NameKey);
            if (c == 0) c = x.E.Year.CompareTo(y.E.Year);
            return c != 0 ? c : string.CompareOrdinal(x.E.Key, y.E.Key);
        });
        var distinct = hits.Select(h => h.E.NameKey).Distinct().Count();
        var partialOnly = hits.Count(h => h.M is { PartialOnly: true });
        var fromAtoms = hasElements ? hits.Count(h => h.E.FormulaElements == null) : 0;
        var warned = hits.Count(h => h.M is { Warnings: not NetworkWarning.None });
        var present = hits.Aggregate(NetworkWarning.None, (a, h) => a | (h.M?.Warnings ?? NetworkWarning.None)); // 説明は条件に合った全件に現れた警告だけ
        var unmatchedSi = hits.Count(h => h.M is { UnmatchedSilicon: > 0 });

        // 261217Cl 追加: 名前ごとに 1 件 (並びの最初の記録を代表に、その名前の記録の数を添える)
        var perName = hits.GroupBy(h => h.E.NameKey).ToDictionary(g => g.Key, g => g.Count());
        var listed = onePerName ? hits.DistinctBy(h => h.E.NameKey).ToList() : hits;

        var items = new JsonArray();
        // foreach (var (e, m) in hits.Skip(offset).Take(limit)) // 261217Cl 変更前
        foreach (var (e, m) in listed.Skip(offset).Take(limit)) // 261217Cl 変更
        {
            var o = new JsonObject
            {
                ["record"] = e.Key,
                ["name"] = e.Name,
                ["formula"] = e.Formula,
                ["space_group"] = e.SpaceGroupNumber,
                ["crystal_system"] = CrystalSearch.CrystalSystem(e.SpaceGroupNumber),
                ["year"] = e.Year == 0 ? null : e.Year,
                ["temperature_k"] = e.TemperatureK,
                ["pressure_gpa"] = e.PressureGpa,
            };
            if (e.PressureUpperBound) o["pressure_is_upper_bound"] = true;
            if (e.IsModel) o["model"] = true;
            // 261217Cl 追加: 格子定数・密度・名前ごとの数・d 値の一致
            if (e.Cell is { } ce)
                o["cell"] = new JsonObject
                {
                    ["a"] = Math.Round(ce.A, 5), ["b"] = Math.Round(ce.B, 5), ["c"] = Math.Round(ce.C, 5),
                    ["alpha"] = Math.Round(ce.Alpha, 4), ["beta"] = Math.Round(ce.Beta, 4), ["gamma"] = Math.Round(ce.Gamma, 4),
                    ["volume"] = Math.Round(CrystalSearch.Volume(ce), 3),
                };
            if (e.Density is { } rho) o["density_g_cm3"] = Math.Round(rho, 3);
            if (onePerName) o["records_with_this_name"] = perName[e.NameKey];
            if (dQuery != null && dMatches.TryGetValue(e.Key, out var dm))
            {
                o["matched_lines_angstrom"] = new JsonArray([.. dm.Lines.Select(x => (JsonNode)Math.Round(x, 4))]);
                o["d_mean_deviation_percent"] = Math.Round(dm.MeanDeviation * 100, 3);
            }
            if (m is { } g)
            {
                o["matched_sites"] = g.Sites;
                o["matched_site_labels"] = new JsonArray([.. g.Labels.Select(l => (JsonNode)l)]);
                o["distance_min_angstrom"] = Math.Round(g.MinDistance, 3);
                o["distance_max_angstrom"] = Math.Round(g.MaxDistance, 3);
                if (g.PartialSites > 0) o["partially_occupied_matched_sites"] = g.PartialSites;
                if (g.PartialLinkedSites > 0) o["partially_occupied_linked_sites"] = g.PartialLinkedSites;
                if (g.Connected)
                {
                    o["bridge_counts"] = new JsonArray([.. g.Bridges.Select(n => (JsonNode)n)]);
                    o["isolated_sites"] = g.IsolatedSites;
                    o["linked_sites"] = g.LinkedSites;
                }
                if (g.Silicate is { } sc)
                {
                    o["silicate_class"] = CrystalGroupSearch.Name(sc);
                    o["silicate_units"] = new JsonArray([.. g.Units.Select(u => (JsonNode)CrystalGroupSearch.Name(u))]);
                }
                if (g.UnmatchedSilicon > 0) o["unmatched_si_sites"] = g.UnmatchedSilicon;
                if (g.Warnings != NetworkWarning.None)
                    o["network_warnings"] = new JsonArray([.. Warnings.Where(w => g.Warnings.HasFlag(w.Flag)).Select(w => (JsonNode)w.Name)]);
            }
            items.Add(o);
        }

        var result = new JsonObject
        {
            ["database"] = "AMCSD (bundled)",
            ["database_records"] = entries.Length,
            ["total_records"] = hits.Count,
            ["distinct_names"] = distinct,
            ["offset"] = offset,
            ["limit"] = limit,
            ["returned"] = items.Count,
        };
        if (onePerName) result["one_per_name"] = true; // 261217Cl 追加: offset・limit・returned は名前で数える
        if (rule != null)
        {
            var g = new JsonObject();
            if (named) g["name"] = rule.Name;
            g["center"] = AtomStatic.AtomicName(rule.Center);
            g["ligand"] = AtomStatic.AtomicName(rule.Ligand);
            g["count"] = rule.Count;
            g["min_distance_angstrom"] = rule.Min;
            g["max_distance_angstrom"] = rule.Max;
            if (rule.NextMin is { } nm) g["next_min_distance_angstrom"] = nm;
            if (rule.AngleMin is { } am) g["min_angle_deg"] = am;
            g["rule"] = rule.Describe(named);
            if (network != null) g["network"] = network;
            if (linkage != null) g["linkage"] = linkage;
            if (silicate is { } sc) g["silicate_class"] = CrystalGroupSearch.Name(sc);
            result["group"] = g;
            result["partial_occupancy_only_records"] = partialOnly;
            if (unassessed > 0) result["unassessed_records"] = unassessed;
        }
        result["items"] = items;

        var notes = new List<McpNote>
        {
            new("RECORDS_NOT_SPECIES",
                "Counts are of database records: AMCSD often has several records of one mineral (different studies, temperatures or pressures). " +
                "distinct_names counts different registered names (case and repeated spaces ignored); it is not the number of mineral species " +
                "(solid solutions, polymorphs and synthetic compounds are named in different ways)."),
        };
        if (rule != null)
        {
            var c = AtomStatic.AtomicName(rule.Center);
            var limits = "These are geometric candidates based on the atomic coordinates; the test does not determine oxidation states, protonation, or whether partially occupied atoms occur together. " +
                "Distorted or disordered groups may be missed, and other structures may match.";
            notes.Add(named
                ? new McpNote("GROUP_RULE",
                    $"Group {rule.Name}: at least one independent {c} site with {rule.Describe()} (periodic images included). " + limits +
                    (rule.Name == "CO3" ? " Bicarbonates and compounds containing other anions as well may also match." : "") +
                    " The distance and angle limits were set from the distribution in this database; they are search rules, not a validated classification.")
                : new McpNote("GROUP_RULE",
                    $"Group: at least one independent {c} site with {rule.Describe(false)} (periodic images included). This is a geometric coordination count within the given distances, not a chemical classification."));
            if (named)
            {
                var partners = rule.Name switch
                {
                    "SiO4" => network == "Si" ? "SiO4 centers" : "SiO4 or tetrahedral AlO4 centers (Al with 4 O)",
                    "BO3" or "BO4" => "BO3 or BO4 centers",
                    _ => $"{rule.Name} centers",
                };
                notes.Add(new McpNote("GROUP_LINKAGE",
                    $"A bridging oxygen is an oxygen position shared by two or more matching network centers ({partners}, each within its own bond limit), including periodic images. " +
                    "Partial occupancies and disordered positions can create apparent connections that may not coexist locally. " +
                    "bridge_counts is the sorted set of distinct numbers of bridging oxygens (n of Qn) observed at the matching independent sites; it is not aligned with matched_site_labels. " +
                    "isolated_sites counts sites with zero bridges and linked_sites sites with one or more; partially_occupied_linked_sites counts linked sites with a partially occupied center or oxygen. " +
                    "Only matching sites of the requested group contribute to these counts; other network centers may provide the bridges. " +
                    "Isolated and linked are site-based conditions. A record containing both types of sites matches both filters. " +
                    "matched_sites, partially_occupied_matched_sites and partial_occupancy_only_records cover all sites that match the group rule, including sites that do not satisfy the requested linkage."));
            }
            if (rule.Name == "SiO4" && named)
                notes.Add(new McpNote("SILICATE_CLASS",
                    $"Silicate classes are inferred from the topology of the selected tetrahedral network (network {network}). They may differ from conventional mineral classifications such as Strunz " +
                    "(e.g. sillimanite, cordierite, danburite, melilite). Each connected part of the network that contains Si is a unit: one tetrahedron (nesosilicate), a finite acyclic group of two or more tetrahedra such as Si2O7 (sorosilicate), " +
                    "a finite part containing a cycle (cyclosilicate; two-center cycles and complex rings are flagged in network_warnings), or periodic chains, sheets or frameworks (inosilicate, phyllosilicate, tectosilicate). " +
                    "silicate_class is the main class (the last present in that order) and is what the silicate_class filter matches; silicate_units lists every kind present." +
                    (unmatchedSi > 0 ? $" {unmatchedSi} of the matching records have Si sites that do not pass the SiO4 rule (unmatched_si_sites; e.g. higher coordination or distorted tetrahedra), which can cut the network." : "")));
            if (warned > 0)
                notes.Add(new McpNote("NETWORK_WARNINGS",
                    $"{warned} of the matching records carry network_warnings, which mark connections to check before relying on the linkage or class: " +
                    string.Join("; ", Warnings.Where(w => present.HasFlag(w.Flag)).Select(w => $"{w.Name} = {w.Text}")) +
                    ". minority_network_site and the ring warnings are judged in the parts of the network that contain matching sites; the others in the whole network."));
            if (partialOnly > 0)
                notes.Add(new McpNote("GROUP_PARTIAL_OCCUPANCY",
                    $"{partialOnly} of the matching records match only at sites with partially occupied atoms (disordered or split positions); partially_occupied_matched_sites gives the number per record. " +
                    "Occupancies of the same element at the same position are added; below 1 − 10⁻⁶ counts as partial."));
            if (unassessed > 0)
                notes.Add(new McpNote("GROUP_UNASSESSED", $"{unassessed} records could not be assessed for the group (unusable cell or coordinates) and are not counted."));
        }
        if (hasElements)
            notes.Add(new McpNote("ELEMENTS_FROM_FORMULA",
                "Element conditions use the chemical formula of each record (elements with a zero amount are ignored; the atom list may lack hydrogen)." +
                (fromAtoms > 0 ? $" {fromAtoms} of the matching records have a formula that could not be read and were judged by their atom list." : "")));
        // 261217Cl 追加: 格子定数・d 値・名前ごとの注記と、値の無い記録の数
        if (cell != null)
            notes.Add(new McpNote("CELL_SETTING",
                "Lattice parameters are compared as stored in each record, in its own setting and with its own axis order" +
                // (cell.AnyOrder ? " (any_axis_order also tries permuted axes and 180° − angle)" : "") + // 261218Cl 変更前
                (cell.AnyOrder ? " (any_axis_order also tries permuted and reversed axes; reversing an axis turns the two angles at that axis into 180° − angle)" : "") + // 261218Cl 変更 (補角は軸の反転の組でだけ)
                ". The same lattice can be described by other cells (other settings, centred or primitive, supercells); this is not a reduced-cell comparison, so try the volume or any_axis_order when a known phase is missing."));
        if (dQuery != null)
            notes.Add(new McpNote("D_SPACING_MATCH",
                (dLines == "strong"
                    ? "Each d-spacing was matched to the 16 strongest calculated X-ray powder lines of the record (Cu Kα, 2θ ≤ 150°, intensities without absorption or preferred orientation). "
                    : "Each d-spacing was matched to all calculated powder lines stored for the record (d ≥ 0.8 Å; up to the 12 strongest X-ray lines in each interval of d). ") +
                $"Every given d had to lie within {dTol * 100:G4} % of a line; items are ranked by the mean deviation. Electron-diffraction intensities differ from X-ray ones (use d_lines = listed for them), " +
                "and a match is only a candidate: check it with the other lines, the chemistry and, for electron diffraction, the angles between reflections."));
        if (onePerName)
            notes.Add(new McpNote("ONE_PER_NAME", "One record is listed per registered name (the first in the order); records_with_this_name gives how many matching records have that name. offset, limit and returned count names."));
        if (noYear > 0) notes.Add(new McpNote("YEAR_UNKNOWN", $"{noYear} records were excluded at the year filter because no publication year could be read."));
        if (noCell > 0) notes.Add(new McpNote("CELL_UNKNOWN", $"{noCell} records were excluded at the cell filter because their lattice parameters could not be read."));
        if (noDensity > 0) notes.Add(new McpNote("DENSITY_UNKNOWN", $"{noDensity} records were excluded at the density filter because they state no density."));
        if (noLines > 0) notes.Add(new McpNote("LINES_UNAVAILABLE", $"{noLines} records were excluded at the d-spacing filter because no powder lines are stored for them."));
        // 除いた数は、モデル → 温度 → 圧力の順に絞った各段で数える (codex2 a5 §5)
        if (models > 0) notes.Add(new McpNote("MODELS_EXCLUDED", $"{models} records were excluded before the temperature and pressure filters because their descriptions indicate hypothetical or computed models (judged by words in the record)."));
        if (unknownT > 0) notes.Add(new McpNote("TEMPERATURE_UNKNOWN", $"{unknownT} records were excluded at the temperature filter because no temperature is reported."));
        if (unknownP > 0) notes.Add(new McpNote("PRESSURE_UNKNOWN", $"{unknownP} records were excluded at the pressure filter (after the temperature filter, if any) because no pressure is reported, or only an upper bound."));

        var text = $"{hits.Count} of the {entries.Length} records in the bundled AMCSD match ({distinct} distinct names).";
        if (rule != null && partialOnly > 0) text += $" {partialOnly} match only at partially occupied sites.";
        // if (items.Count > 0) text += $" Listed: {offset + 1}–{offset + items.Count}. Pass a record to resolve_crystal for calculations."; // 261217Cl 変更前 (2 行)
        // else if (limit > 0 && offset >= hits.Count && hits.Count > 0) text += " The offset is past the last record.";
        if (dQuery != null && hits.Count > 0) text += " Ranked by the mean deviation of the d-spacings."; // 261217Cl 変更: d 値の並び・名前ごとの一覧
        if (items.Count > 0) text += $" Listed{(onePerName ? " (one per name)" : "")}: {offset + 1}–{offset + items.Count}. Pass a record to resolve_crystal for calculations.";
        else if (limit > 0 && offset >= listed.Count && listed.Count > 0) text += " The offset is past the last item.";
        return McpToolCatalog.Ok(result, text, notes);
    }
}

/// <summary>261218Cl 移動: 基の規則の短い説明 (英語。MCP の注記に使う)。旧 GroupRule.Describe (ReciPro/Calculations/CrystalSearch.cs)。規則は核へ移したが、英文は MCP の側に置く。
/// 名前つきの基は小数 2 桁、自由な指定は受けた値のまま</summary>
internal static class GroupRuleText
{
    public static string Describe(this GroupRule r, bool named = true)
    {
        var inv = CultureInfo.InvariantCulture;
        string f(double v) => named ? v.ToString("0.00", inv) : v.ToString("G", inv);
        string c = AtomStatic.AtomicName(r.Center), l = AtomStatic.AtomicName(r.Ligand);
        var sb = new StringBuilder($"exactly {r.Count} {l} within {f(r.Max)} Å of {c}");
        if (r.Min > 0) sb.Append($", none closer than {f(r.Min)} Å");
        if (r.Next > r.Max) sb.Append($", no further {l} within {f(r.Next)} Å");
        if (r.AngleMin is { } a) sb.Append($", every {l}–{c}–{l} angle ≥ {a.ToString("0", inv)}°");
        return sb.ToString();
    }
}
