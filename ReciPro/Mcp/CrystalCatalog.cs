using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace ReciPro.Mcp;

/// <summary>261211Cl 追加: MCP の標準の結晶 (standard-crystals.json の 1 項目)</summary>
internal sealed record StandardMaterial(string Key, string[] Aliases, string Formula, string PreferredRecord,
    double? TemperatureK, double? PressureGpa, string Handedness, string Citation, McpNote[] Notes, Builtin Builtin = null);

/// <summary>261211Cl 追加: 同梱のレコードを元に、出典を合わせて作る標準 (builtin:)。いまは等方の B を全原子に入れるだけ</summary>
internal sealed record Builtin(string BaseRecord, double BisoAngstrom2);

/// <summary>261211Cl 追加: AMCSD の 1 レコードの索引 (全件の本体は持たずに探すため。原子・粉末線は持たない)。
/// 温度・圧力は sect の文面 ("T = 24 C", "P = 20.7 kbar" など) から読めたときだけ入る</summary>
// internal sealed record AmcsdEntry(string Key, string Name, string NameKey, string Formula, string FormulaKey, int Year, string Title,
//     string RecordNotes, double? TemperatureK, double? PressureGpa, bool IsModel, bool HasAdp, bool Stoichiometric, int Elements, string Journal, string Authors,
//     int SpaceGroupNumber); // 261217Cl 変更前 (search_crystals のために元素の集合を足した)
// 261217Cl 変更: FormulaElements = 化学式の元素の集合 (読めなければ null)、AtomElements = 原子の一覧の元素の集合 (CrystalSearch.Bit のビット)、
// PressureUpperBound = 圧力が上限だけの記載 ("P = <0.5 GPa")
// internal sealed record AmcsdEntry(string Key, string Name, string NameKey, string Formula, string FormulaKey, int Year, string Title,
//     string RecordNotes, double? TemperatureK, double? PressureGpa, bool IsModel, bool HasAdp, bool Stoichiometric, int Elements, string Journal, string Authors,
//     int SpaceGroupNumber, UInt128? FormulaElements = null, UInt128 AtomElements = default, bool PressureUpperBound = false); // 261217Cl 変更前 (2)
// 261217Cl 変更: Cell = 格子定数 (Å・度。登録の設定のまま。読めなければ null)、Density = 登録の密度 (g/cm³。無ければ null)、
// StrongLines = Cu Kα で強い粉末線 16 本の d (Å。GUI の d 値の検索と同じ Crystal2.GetStrongLines)、Lines = 登録の粉末線の d の符号 (Crystal2.lineD。d の大きい順)
internal sealed record AmcsdEntry(string Key, string Name, string NameKey, string Formula, string FormulaKey, int Year, string Title,
    string RecordNotes, double? TemperatureK, double? PressureGpa, bool IsModel, bool HasAdp, bool Stoichiometric, int Elements, string Journal, string Authors,
    int SpaceGroupNumber, UInt128? FormulaElements = null, UInt128 AtomElements = default, bool PressureUpperBound = false,
    (double A, double B, double C, double Alpha, double Beta, double Gamma)? Cell = null, double? Density = null, float[] StrongLines = null, ushort[] Lines = null);

/// <summary>261211Cl 追加: 解決した結晶。CrystalId = 住所 (RecordKey) + 計算に使う値の版 (ContentHash の先頭 16 桁)</summary>
// internal sealed record ResolvedCrystal(string CrystalId, string RecordKey, string ContentSha256, Crystal2 Record, StandardMaterial Material, string Origin) // 261211Cl 変更前 (AMCSD 全体の検索で索引と注記を持たせた)
// internal sealed record ResolvedCrystal(string CrystalId, string RecordKey, string ContentSha256, Crystal2 Record, StandardMaterial Material, string Origin, // 261211Cl 変更前 (利用者の CIF の出所を足した)
//     AmcsdEntry Entry, McpNote[] Notes)
/// <param name="Source">261211Cl 追加: 入力の出所 (manifest の inputs.source)。null は同梱の AMCSD。利用者のファイルはパス (manifest はローカルに残るだけ)</param>
/// <param name="SourceSha256">261211Cl 追加: 利用者のファイルのバイト列の SHA-256</param>
internal sealed record ResolvedCrystal(string CrystalId, string RecordKey, string ContentSha256, Crystal2 Record, StandardMaterial Material, string Origin,
    // AmcsdEntry Entry, McpNote[] Notes, string Source = null, string SourceSha256 = null) // 261212Ch 変更前
    AmcsdEntry Entry, McpNote[] Notes, string Source = null, string SourceSha256 = null, string InputBlock = null, int BlockNumber = 0) // 261212Ch
{
    /// <summary>261211Cl 追加: manifest の inputs.source</summary>
    public string SourceText => Source ?? "AMCSD.cdb4 (bundled)";

    /// <summary>計算ごとに新しい Crystal を作る (仕事どうしで状態を共有しない)</summary>
    public Crystal CreateCrystal() => Record.ToCrystal();

    /// <summary>261211Cl 追加: 出典・条件は、標準の表にあればそれを、無ければ AMCSD のレコードから</summary>
    public string Citation => Material?.Citation ?? (Entry == null ? null : $"{Entry.Authors}, {Entry.Journal} (AMCSD {Entry.Key[6..]})");
    public double? TemperatureK => Material?.TemperatureK ?? Entry?.TemperatureK;
    public double? PressureGpa => Material?.PressureGpa ?? Entry?.PressureGpa;
}

/// <summary>261211Cl 追加: 結晶の名前の解決 (resolve_crystal)。標準の表を先に引き、無ければ同梱の AMCSD 全体 (約 2 万 2 千件) を
/// 住所・化学式・英語の鉱物名で探す (261211Cl 午後に広げた。ローカルの COD は後で)。由来 (origin) は同梱の公開 DB なので public</summary>
internal static class CrystalCatalog
{
    static readonly Lazy<StandardMaterial[]> standards = new(LoadStandards);
    // static readonly Lazy<Dictionary<string, Crystal2>> records = new(LoadRecords, LazyThreadSafetyMode.ExecutionAndPublication); // 261211Cl 変更前 (標準の表のレコードだけを持っていた)
    static readonly Lazy<(AmcsdEntry[] All, Dictionary<string, AmcsdEntry> ByKey)> index = new(BuildIndex, LazyThreadSafetyMode.ExecutionAndPublication); // 261211Cl 追加
    static readonly ConcurrentDictionary<string, Crystal2> recordCache = new(); // 261211Cl 追加: 本体を読んだレコード (住所 → レコード)
    static readonly object scanLock = new();
    static readonly ConcurrentDictionary<string, ResolvedCrystal> resolved = new();

    static string DatabasePath => Path.Combine(AppContext.BaseDirectory, "AMCSD.cdb4");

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

    // 261211Cl 変更前: 標準の表が名指すレコードだけを取り出していた (AMCSD 全体の索引 BuildIndex と Prefetch に置き換え)
    // static Dictionary<string, Crystal2> LoadRecords()
    // {
    //     var wanted = standards.Value.Select(m => m.Builtin?.BaseRecord ?? m.PreferredRecord).Where(k => k.StartsWith("amcsd:", StringComparison.Ordinal)).ToHashSet();
    //     var path = Path.Combine(AppContext.BaseDirectory, "AMCSD.cdb4");
    //     var dict = new Dictionary<string, Crystal2>();
    //     foreach (var c in CrystalDatabaseReader.ReadRecords(path))
    //     {
    //         var key = RecordKeyOf(c);
    //         if (key != null && wanted.Contains(key) && !dict.ContainsKey(key))
    //             dict[key] = c;
    //     }
    //     return dict;
    // }

    /// <summary>261211Cl 追加: 同梱の AMCSD.cdb4 の全件の索引を作る (初回の解決のときに 1 回、約 0.5 s)。本体は持たない (全件で 150 MB を超えるため)。
    /// 標準の表が名指すレコードだけは、ついでに本体を持っておく</summary>
    static (AmcsdEntry[], Dictionary<string, AmcsdEntry>) BuildIndex()
    {
        var wanted = standards.Value.Select(m => m.Builtin?.BaseRecord ?? m.PreferredRecord).ToHashSet();
        var list = new List<AmcsdEntry>(22000);
        var byKey = new Dictionary<string, AmcsdEntry>();
        foreach (var c in CrystalDatabaseReader.ReadRecords(DatabasePath))
        {
            if (RecordKeyOf(c) is not { } key || byKey.ContainsKey(key)) continue;
            var e = MakeEntry(key, c);
            list.Add(e);
            byKey[key] = e;
            if (wanted.Contains(key)) recordCache.TryAdd(key, c);
        }
        return ([.. list], byKey);
    }

    static readonly Regex rxTemperature = new(@"\bT\s*=\s*(-?\d*\.?\d+)\s*(?:\(\d+\)\s*)?(K|°\s*C|deg\.?\s*C|C)\b", RegexOptions.Compiled);
    // static readonly Regex rxPressure = new(@"\bP\s*=\s*<?\s*(\d*\.?\d+)\s*(?:\(\d+\)\s*)?(GPa|kbar|kb|atm|MPa|bar)\b", RegexOptions.Compiled | RegexOptions.IgnoreCase); // 261217Cl 変更前
    static readonly Regex rxPressure = new(@"\bP\s*=\s*(<?)\s*(\d*\.?\d+)\s*(?:\(\d+\)\s*)?(GPa|kbar|kb|atm|MPa|bar)\b", RegexOptions.Compiled | RegexOptions.IgnoreCase); // 261217Cl 変更: 上限だけの記載 (<) を区別する
    static readonly Regex rxYear = new(@"\((\d{4})\)", RegexOptions.Compiled);

    /// <summary>261211Cl 追加: 索引の 1 項目。sect は「題 / Locality / Note / Sample (T・P) / AMCSD: 番号」の行からなる</summary>
    static AmcsdEntry MakeEntry(string key, Crystal2 c)
    {
        var lines = (c.sect ?? "").Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        var title = lines.FirstOrDefault() ?? "";
        var notes = string.Join("; ", lines.Skip(1).Where(l => !l.StartsWith("AMCSD:", StringComparison.Ordinal)));
        var sect = c.sect ?? "";
        double? t = null, p = null;
        if (rxTemperature.Match(sect) is { Success: true } mt)
        {
            var v = double.Parse(mt.Groups[1].Value, CultureInfo.InvariantCulture);
            t = mt.Groups[2].Value == "K" ? v : v + 273.15;
        }
        var pUpper = false; // 261217Cl 追加
        if (rxPressure.Match(sect) is { Success: true } mp)
        {
            // var v = double.Parse(mp.Groups[1].Value, CultureInfo.InvariantCulture); // 261217Cl 変更前
            // p = mp.Groups[2].Value.ToLowerInvariant() switch { "gpa" => v, "kbar" or "kb" => v * 0.1, "atm" => v * 1.01325e-4, "mpa" => v * 1e-3, _ => v * 1e-4 }; // 261217Cl 変更前 (17 kbar が 1.7000000000000002 GPa になり、1.7 ちょうどの範囲から落ちた。codex2 a3 ③)
            var v = double.Parse(mp.Groups[2].Value, CultureInfo.InvariantCulture); // 261217Cl 変更
            p = mp.Groups[3].Value.ToLowerInvariant() switch { "gpa" => v, "kbar" or "kb" => v / 10, "atm" => v * 1.01325e-4, "mpa" => v / 1000, _ => v / 10000 }; // 261217Cl 変更: 割れる換算は割り算で
            pUpper = mp.Groups[1].Value == "<"; // 261217Cl 追加
        }
        var counts = FormulaCounts(c.formula ?? "");
        var year = rxYear.Matches(c.jour ?? "") is { Count: > 0 } my ? int.Parse(my[^1].Groups[1].Value, CultureInfo.InvariantCulture) : 0;
        var isModel = new[] { "hypothetical", "mathematical model", "computer-simulated" }.Any(w => sect.Contains(w, StringComparison.OrdinalIgnoreCase));
        return new AmcsdEntry(key, c.name, NormalizeName(c.name ?? ""), c.formula, counts == null ? null : FormulaKeyOf(counts), year, title,
            notes.Length > 300 ? notes[..300] + "…" : notes, t, p, isModel, HasAdp(c),
            counts != null && counts.Values.All(x => Math.Abs(x - Math.Round(x)) < 1e-6), counts?.Count ?? 0, c.jour, c.auth,
            // SymmetryStatic.Symmetries[c.sym].SpaceGroupNumber); // 261217Cl 変更前
            // SymmetryStatic.Symmetries[c.sym].SpaceGroupNumber, CrystalSearch.FormulaElements(c.formula), CrystalSearch.AtomElements(c), pUpper); // 261217Cl 変更前 (2)
            SymmetryStatic.Symmetries[c.sym].SpaceGroupNumber, CrystalSearch.FormulaElements(c.formula), CrystalSearch.AtomElements(c), pUpper, // 261217Cl 変更
            CellOf(c), c.density is > 0 and < 100 ? c.density : null, [.. c.GetStrongLines().Select(d => d * 10)], c.lineD); // 261217Cl 追加: 格子定数・密度・粉末線
    }

    /// <summary>261217Cl 追加: 登録の格子定数 (Å・度)。読めない・正でない値があれば null</summary>
    static (double A, double B, double C, double Alpha, double Beta, double Gamma)? CellOf(Crystal2 c)
    {
        try
        {
            var v = c.CellOnlyValue;
            double[] all = [v.A, v.B, v.C, v.Alpha, v.Beta, v.Gamma];
            return all.All(x => double.IsFinite(x) && x > 0) ? v : null;
        }
        // catch (Exception e) when (e is FormatException or IndexOutOfRangeException or NullReferenceException) { return null; } // 261218Cl 変更前
        catch (Exception e) when (e is FormatException or IndexOutOfRangeException or NullReferenceException or System.IO.InvalidDataException) { return null; } // 261218Cl 変更 (codex2 の指摘): 核は 12-17 から格子定数の無いレコードで InvalidDataException を投げる
    }

    /// <summary>261211Cl 追加: どれかの原子に 0 でない変位パラメータ (等方か異方性) があるか</summary>
    static bool HasAdp(Crystal2 c)
    {
        bool nonzero(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return false;
            try { return Crystal2.Decompose(text, c.sym).Value != 0; } catch { return false; }
        }
        return (c.atoms ?? []).Any(a => nonzero(a.IsoText) || (a.AnisoTexts ?? []).Any(nonzero));
    }

    /// <summary>261211Cl 追加: 変位パラメータの無い席の数・席の数・異方性の席があるか。計算と同じ規則 (Dsf.BisoEffective: 値の無い B = NaN と負の B は 0) で数える</summary>
    // static (int Missing, int Total, bool Aniso) AdpStats(Crystal crystal) // 261211Cl 変更前
    internal static (int Missing, int Total, bool Aniso) AdpStats(Crystal crystal) // 261211Cl 変更: HAADF が変位パラメータの有無を見る
    {
        var atoms = crystal.Atoms;
        return (atoms.Count(a => a.Dsf.BisoEffective == 0), atoms.Length, atoms.Any(a => !a.Dsf.UseIso && a.Dsf.BisoEffective > 0));
    }

    /// <summary>261211Cl 追加: 住所のレコードの本体を読む。足りないものは 1 回の走査でまとめて読む (1 回 約 0.4 s)</summary>
    static void Prefetch(IEnumerable<string> keys)
    {
        var missing = keys.Where(k => k.StartsWith("amcsd:", StringComparison.Ordinal) && !recordCache.ContainsKey(k)).ToHashSet();
        if (missing.Count == 0) return;
        lock (scanLock)
        {
            missing.RemoveWhere(recordCache.ContainsKey);
            if (missing.Count == 0) return;
            foreach (var c in CrystalDatabaseReader.ReadRecords(DatabasePath))
                if (RecordKeyOf(c) is { } k && missing.Remove(k))
                {
                    recordCache.TryAdd(k, c);
                    if (missing.Count == 0) break;
                }
        }
    }

    /// <summary>261217Cl 追加: 全件の索引 (search_crystals が使う。初回は索引を作る)</summary>
    internal static AmcsdEntry[] Entries => index.Value.All;

    /// <summary>261217Cl 追加: 同梱の AMCSD を 1 回走査し、住所の付くレコードを順に返す (同じ住所の 2 件目以降は索引と同じく飛ばす)。本体は覚えない</summary>
    internal static IEnumerable<(string Key, Crystal2 Record)> ScanRecords()
    {
        var seen = new HashSet<string>();
        foreach (var c in CrystalDatabaseReader.ReadRecords(DatabasePath))
            if (RecordKeyOf(c) is { } key && seen.Add(key))
                yield return (key, c);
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
        // string val(string text) => text == null ? "-" : Crystal2.Decompose(text, c.sym).Value.ToString("R", inv); // 261211Cl 変更前 (codex2 査読 r_import: 六方晶の分数の近似を格子・占有率・ADP にも当てていた → 違う値が同じ ID になりえた)
        string val(string text) => text == null ? "-" : Crystal2.Decompose(text, false).Value.ToString("R", inv); // 261211Cl 変更: 分数の近似は座標だけ (計算と同じ)
        string pos(string text) => text == null ? "-" : Crystal2.Decompose(text, c.sym).Value.ToString("R", inv); // 261211Cl 追加
        var sym = SymmetryStatic.Symmetries[c.sym];
        var sb = new StringBuilder();
        sb.Append("recipro-crystal-v1\n");
        sb.Append("cell:").AppendJoin(',', c.CellTexts.Select(val)).Append('\n');
        sb.Append("sg:").Append(sym.SpaceGroupHallStr).Append('|').Append(sym.SpaceGroupHMfullStr).Append('\n');
        var atoms = (c.atoms ?? []).Select(a => string.Join(';',
            $"Z={a.AtomNo}", $"sx={a.SubXray}", $"se={a.SubElectron}",
            // "pos=" + string.Join(',', (a.PositionTexts ?? []).Select(val)), // 261211Cl 変更前
            "pos=" + string.Join(',', (a.PositionTexts ?? []).Select(pos)), // 261211Cl 変更
            "occ=" + val(a.OccText), $"iso={a.IsIso}", $"U={a.IsU}", "b=" + val(a.IsoText),
            "aniso=" + (a.AnisoTexts == null ? "-" : string.Join(',', a.AnisoTexts.Select(val)))))
            .OrderBy(s => s, StringComparer.Ordinal);
        foreach (var a in atoms) sb.Append("atom:").Append(a).Append('\n');
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(sb.ToString())));
    }

    /// <summary>住所のレコード (と標準の表の項目。無ければ null) を登録して crystal_id を発行する。
    /// 261211Cl: AMCSD の任意のレコードを受ける。温度因子が無い・計算モデルのレコードは注記を付ける (simulate_saed も同じ注記を伝える)</summary>
    static ResolvedCrystal Register(string recordKey, StandardMaterial m)
    {
        var baseKey = m?.Builtin?.BaseRecord ?? recordKey;
        // if (!records.Value.TryGetValue(baseKey, out var c)) // 261211Cl 変更前
        Prefetch([baseKey]);
        if (!recordCache.TryGetValue(baseKey, out var c))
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
        // var r = new ResolvedCrystal($"{recordKey}@{sha[..16]}", recordKey, sha, c, m, "public"); // 261211Cl 変更前
        var entry = index.Value.ByKey.GetValueOrDefault(baseKey);
        var notes = new List<McpNote>(m?.Notes ?? []);
        var num = baseKey.StartsWith("amcsd:", StringComparison.Ordinal) ? baseKey[6..] : baseKey;
        // if (c.ToCrystal().Atoms.All(a => a.Dsf.IsZero)) // 261211Cl 変更前: 値の無い B は NaN で、IsZero が false になり注記が出なかった
        // var (missing, total, _) = AdpStats(c.ToCrystal()); // 261211Cl 変更前
        var crystal = c.ToCrystal(); // 261211Cl 変更: 席の対称化の有無も見るので 1 回だけ作る
        var (missing, total, _) = AdpStats(crystal);
        if (missing == total)
            notes.Add(new McpNote("ADP_MISSING",
                // $"{c.name} (AMCSD {num}) has no atomic displacement parameters (Debye–Waller factors); dynamical intensities are computed for a static lattice (B = 0), which overestimates high-angle reflections.", // 261211Cl 変更前 (粉末・運動学の道具にも出る)
                // $"{c.name} (AMCSD {num}) には原子変位パラメータ (Debye–Waller 因子) がありません。動力学強度は静止した格子 (B = 0) で計算するため、高角の反射を強めに見積もります。"));
                $"{c.name} (AMCSD {num}) has no atomic displacement parameters (Debye–Waller factors); intensities (dynamical or kinematical) are computed for a static lattice (B = 0), which overestimates high-angle reflections.", // 261211Cl 変更
                $"{c.name} (AMCSD {num}) には原子変位パラメータ (Debye–Waller 因子) がありません。強度 (動力学・運動学とも) は静止した格子 (B = 0) で計算するため、高角の反射を強めに見積もります。"));
        else if (missing > 0)
            notes.Add(new McpNote("ADP_PARTIAL",
                $"{c.name} (AMCSD {num}): {missing} of {total} atom sites have no displacement parameters; B = 0 is used for them.",
                $"{c.name} (AMCSD {num}): {total} 席のうち {missing} 席に変位パラメータがありません。これらは B = 0 で計算します。"));
        if (entry?.IsModel == true)
            notes.Add(new McpNote("MODEL_STRUCTURE",
                $"{c.name} (AMCSD {num}) is a hypothetical or model structure, not a measured one: {entry.RecordNotes}",
                $"{c.name} (AMCSD {num}) は測定ではなく、仮想・モデルの構造です: {entry.RecordNotes}"));
        // 261211Cl 追加: 原本の異方性 ADP の誤りを読み込みで直した (列の順・0 と書かれた従属の成分・別の席の値)
        if (c.note?.Contains("ReciPro: ", StringComparison.Ordinal) == true)
            notes.Add(new McpNote("ADP_REPAIRED",
                $"{c.name} (AMCSD {num}): the anisotropic displacement parameters in the source record are inconsistent with the site symmetry and were repaired on reading. {c.note}",
                $"{c.name} (AMCSD {num}): 原本の異方性変位パラメータが席の対称性と合わないため、読み込みで直しました (列の順・0 と書かれた従属の成分・別の席の値のいずれか)。"));
        // 261211Cl 追加: 席の対称性を 5 % を超えて破る異方性 ADP を、席の対称操作で平均した
        if (crystal.Atoms.Where(a => a.AdpSymmetrized).Select(a => a.Label).ToArray() is { Length: > 0 } sym)
            notes.Add(new McpNote("ADP_SYMMETRIZED",
                $"{c.name} (AMCSD {num}): the anisotropic displacement parameters of {string.Join(", ", sym)} break the site symmetry in the source record and were averaged over the site-symmetry operations.",
                $"{c.name} (AMCSD {num}): {string.Join(", ", sym)} の異方性変位パラメータが原本で席の対称性を破っているため、席の対称操作で平均しました。"));
        var r = new ResolvedCrystal($"{recordKey}@{sha[..16]}", recordKey, sha, c, m, "public", entry, [.. notes]);
        resolved.TryAdd(r.CrystalId, r);
        return r;
    }

    /// <summary>261211Cl 追加: 利用者のファイルの結晶を登録する (import_input)。由来は user。
    /// このプロセスの間だけ持つ (読み直しは import_input をもう一度)。注記は名前・原本の番号を書かない。
    /// 261211Cl 変更 (codex2 査読 r_import): crystal_id = user:&lt;ファイルの SHA-256 とブロックの番号のハッシュの先頭 16 桁&gt;。
    /// 内容のハッシュで ID を作ると、同じ構造を別のファイルから読んだときに既存の ID の出所・注記が黙って入れ替わっていた。同じ ID の 2 回目は最初の登録を返す</summary>
    // internal static ResolvedCrystal RegisterUser(Crystal2 c, Crystal crystal, string source, string fileSha256, List<McpNote> notes) // 261211Cl 変更前
    // internal static ResolvedCrystal RegisterUser(Crystal2 c, Crystal crystal, string source, string fileSha256, int blockNumber, List<McpNote> notes) // 261212Ch 変更前
    internal static ResolvedCrystal RegisterUser(Crystal2 c, Crystal crystal, string source, string fileSha256, int blockNumber, List<McpNote> notes, string inputBlock = null, McpNote[] originalNotes = null) // 261212Ch
    {
        var sha = ContentSha256(c);
        var (missing, total, _) = AdpStats(crystal);
        if (missing == total)
            notes.Add(new McpNote("ADP_MISSING",
                // "The imported structure has no atomic displacement parameters (Debye–Waller factors); dynamical intensities are computed for a static lattice (B = 0), which overestimates high-angle reflections. simulate_haadf needs them.", // 261211Cl 変更前
                // "読み込んだ構造には原子変位パラメータ (Debye–Waller 因子) がありません。動力学強度は静止した格子 (B = 0) で計算するため、高角の反射を強めに見積もります。simulate_haadf には必要です。"));
                "The imported structure has no atomic displacement parameters (Debye–Waller factors); intensities (dynamical or kinematical) are computed for a static lattice (B = 0), which overestimates high-angle reflections. simulate_haadf needs them.", // 261211Cl 変更
                "読み込んだ構造には原子変位パラメータ (Debye–Waller 因子) がありません。強度 (動力学・運動学とも) は静止した格子 (B = 0) で計算するため、高角の反射を強めに見積もります。simulate_haadf には必要です。"));
        else if (missing > 0)
            notes.Add(new McpNote("ADP_PARTIAL",
                $"{missing} of {total} atom sites of the imported structure have no displacement parameters; B = 0 is used for them.",
                $"読み込んだ構造の {total} 席のうち {missing} 席に変位パラメータがありません。これらは B = 0 で計算します。"));
        if (crystal.Atoms.Where(a => a.AdpSymmetrized).Select(a => a.Label).ToArray() is { Length: > 0 } sym)
            notes.Add(new McpNote("ADP_SYMMETRIZED",
                $"The anisotropic displacement parameters of {string.Join(", ", sym)} break the site symmetry in the file and were averaged over the site-symmetry operations.",
                $"{string.Join(", ", sym)} の異方性変位パラメータがファイルで席の対称性を破っているため、席の対称操作で平均しました。"));
        // var id = $"user:{sha[..16]}"; // 261211Cl 変更前 (3 行)
        // var r = new ResolvedCrystal(id, "user", sha, c, null, "user", null, [.. notes], source, fileSha256);
        // resolved[id] = r; // 同じ内容をもう一度読んだら、新しい出所で置き換える
        // var id = "user:" + Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes($"{fileSha256}#{blockNumber}")))[..16]; // 261211Cl 変更 // 261211Cl 変更前 (機能 6: UserId へ。写しの読み直しも同じ式で確かめる)
        var id = UserId(fileSha256, blockNumber);
        // return resolved.GetOrAdd(id, _ => new ResolvedCrystal(id, "user", sha, c, null, "user", null, [.. notes], source, fileSha256)); // 261212Ch 変更前
        return resolved.GetOrAdd(id, _ => new ResolvedCrystal(id, "user", sha, c, null, "user", null, originalNotes ?? [.. notes], source, fileSha256, inputBlock, blockNumber)); // 261212Ch
    }

    /// <summary>261211Cl 追加 (機能 6): 利用者の結晶の ID = user:&lt;(ファイルの SHA-256, ブロックの番号) のハッシュの先頭 16 桁&gt;</summary>
    internal static string UserId(string fileSha256, int blockNumber) =>
        "user:" + Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes($"{fileSha256}#{blockNumber}")))[..16];

    /// <summary>261211Cl 追加 (機能 6): forget_imported_crystal。この接続で解決した利用者の結晶を忘れる (知っていたら true)</summary>
    internal static bool ForgetUser(string crystalId) => crystalId.StartsWith("user:", StringComparison.Ordinal) && resolved.TryRemove(crystalId, out _);

    /// <summary>261211Cl 追加: crystal_id から結晶を引く。このプロセスで解決していなくても、住所から読み直して版 (ハッシュ) が合えば受ける (クライアントが前の接続の ID を使う場合)</summary>
    public static ResolvedCrystal Get(string crystalId, string field = "/crystal_id")
    {
        // if (resolved.TryGetValue(crystalId, out var r)) return r; // 261211Cl 変更前 (機能 6: 別の接続が忘れた結晶を使い続けていた)
        if (resolved.TryGetValue(crystalId, out var r))
        {
            if (!UserCrystals.Forgotten(crystalId)) return r;
            ForgetUser(crystalId); // 別の接続が forget_imported_crystal で消した
            throw new McpToolException(new McpError("UNKNOWN_CRYSTAL_ID", $"The crystal '{crystalId}' has been forgotten (forget_imported_crystal).", field,
                Suggestion: "Call import_input with the file again if it is still needed."));
        }
        // if (crystalId.StartsWith("user:", StringComparison.Ordinal)) // 261211Cl 追加: 利用者の結晶はこのプロセスの間だけ // 261211Cl 変更前 (機能 6 の前)
        //     throw new McpToolException(new McpError("UNKNOWN_CRYSTAL_ID", $"Unknown crystal_id '{crystalId}'.", field,
        //         Expected: "an id returned by import_input in this session", Suggestion: "Crystals from user files live while this server runs; call import_input with the file again."));
        if (crystalId.StartsWith("user:", StringComparison.Ordinal)) // 261211Cl 変更 (機能 6): 前の接続で読んだ結晶は、残した写しから読み直す
            return UserCrystals.Restore(crystalId, field) ?? throw new McpToolException(new McpError("UNKNOWN_CRYSTAL_ID", $"Unknown crystal_id '{crystalId}'.", field,
                Expected: "an id returned by import_input or list_imported_crystals",
                Suggestion: "Call list_imported_crystals to see the crystals kept on this computer, or import_input with the file again."));
        var at = crystalId.IndexOf('@');
        var key = at > 0 ? crystalId[..at] : crystalId;
        var m = standards.Value.FirstOrDefault(s => s.PreferredRecord == key);
        // if (m == null) // 261211Cl 変更前 (標準の表の住所だけを受けていた)
        if (m == null && !index.Value.ByKey.ContainsKey(key))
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

    /// <summary>261211Cl 追加: 英語の鉱物名の比べ方 (大文字小文字・連続する空白を無視)</summary>
    // static string NormalizeName(string s) => Regex.Replace(Normalize(s), @"\s+", " "); // 261217Cl 変更前
    internal static string NormalizeName(string s) => Regex.Replace(Normalize(s), @"\s+", " ");

    // 261211Cl 変更前: 化学式の正準形を直接作っていた (元素ごとの数の表 FormulaCounts と、整数の組成を最大公約数で約す FormulaKeyOf に分けた)
    // static string FormulaKey(string s)
    // {
    //     s = s.Normalize(NormalizationForm.FormKC).Replace(" ", "");
    //     var m = System.Text.RegularExpressions.Regex.Matches(s, @"([A-Z][a-z]?)(\d*\.?\d*)");
    //     if (m.Count == 0 || m.Sum(x => x.Length) != s.Length) return null;
    //     var d = new SortedDictionary<string, double>(StringComparer.Ordinal);
    //     foreach (System.Text.RegularExpressions.Match x in m)
    //         d[x.Groups[1].Value] = d.GetValueOrDefault(x.Groups[1].Value) + (x.Groups[2].Value.Length > 0 ? double.Parse(x.Groups[2].Value, CultureInfo.InvariantCulture) : 1);
    //     return string.Join(" ", d.Select(kv => $"{kv.Key}{kv.Value.ToString(CultureInfo.InvariantCulture)}"));
    // }

    /// <summary>261211Cl 追加: 化学式 ("Mg2SiO4"、"Mg7.2 Fe0.8 Si4 O16") の元素ごとの数。化学式として読めなければ null</summary>
    static SortedDictionary<string, double> FormulaCounts(string s)
    {
        s = s.Normalize(NormalizationForm.FormKC).Replace(" ", "");
        var m = Regex.Matches(s, @"([A-Z][a-z]?)(\d*\.?\d*)");
        if (m.Count == 0 || m.Sum(x => x.Length) != s.Length) return null;
        var d = new SortedDictionary<string, double>(StringComparer.Ordinal);
        foreach (Match x in m)
            d[x.Groups[1].Value] = d.GetValueOrDefault(x.Groups[1].Value) + (x.Groups[2].Value.Length > 0 ? double.Parse(x.Groups[2].Value, CultureInfo.InvariantCulture) : 1);
        return d;
    }

    /// <summary>261211Cl 追加: 化学式の正準形。整数の組成は最大公約数で約す (AMCSD は Z 倍の式 "Si4 O8" のこともある)</summary>
    static string FormulaKeyOf(SortedDictionary<string, double> d)
    {
        var div = 1.0;
        if (d.Values.All(x => Math.Abs(x - Math.Round(x)) < 1e-6 && x >= 1))
        {
            static long gcd(long a, long b) => b == 0 ? a : gcd(b, a % b);
            div = d.Values.Select(x => (long)Math.Round(x)).Aggregate(gcd);
        }
        return string.Join(" ", d.Select(kv => $"{kv.Key}{(kv.Value / div).ToString(CultureInfo.InvariantCulture)}"));
    }

    static string FormulaKey(string s) => FormulaCounts(s) is { } d ? FormulaKeyOf(d) : null;

    /// <summary>ReciPro の HM 記号の書き方 ("P3sub221" = P3₂21) を Unicode の下付きに</summary>
    // static string PlainHM(string s) => System.Text.RegularExpressions.Regex.Replace(s ?? "", @"sub(\d)", m => ((char)('₀' + (m.Groups[1].Value[0] - '0'))).ToString()); // 261211Cl 変更前
    internal static string PlainHM(string s) => System.Text.RegularExpressions.Regex.Replace(s ?? "", @"sub(\d)", m => ((char)('₀' + (m.Groups[1].Value[0] - '0'))).ToString()); // 261211Cl 変更: crystal_structure からも使う

    static JsonObject Describe(ResolvedCrystal r)
    {
        var c = r.Record;
        var sym = SymmetryStatic.Symmetries[c.sym];
        var crystal = r.CreateCrystal();
        // var adp = crystal.Atoms.All(a => a.Dsf.IsZero) ? "none" // 261211Cl 変更前 (値の無い B = NaN を「あり」と数えていた)
        //     : crystal.Atoms.Any(a => !a.Dsf.UseIso && !a.Dsf.IsZero) ? "anisotropic" : "isotropic";
        var (missing, total, aniso) = AdpStats(crystal);
        var adp = missing == total ? "none" : aniso ? "anisotropic" : "isotropic";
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
            // ["temperature_k"] = r.Material?.TemperatureK, // 261211Cl 変更前 (標準の表の値だけ)
            // ["pressure_gpa"] = r.Material?.PressureGpa,
            ["temperature_k"] = r.TemperatureK, // 261211Cl: 標準の表に無ければレコードの文面から (読めなければ null)
            ["pressure_gpa"] = r.PressureGpa,
            ["adp"] = adp,
            ["adp_missing_sites"] = missing > 0 && missing < total ? missing : null, // 261211Cl 追加: 一部の席だけ変位パラメータが無い (H など)
            ["handedness"] = r.Material?.Handedness,
            // ["citation"] = r.Material?.Citation, // 261211Cl 変更前
            ["citation"] = r.Citation,
            ["record_title"] = r.Entry?.Title, // 261211Cl 追加
            ["record_notes"] = r.Entry?.RecordNotes is { Length: > 0 } rn ? rn : null, // 261211Cl 追加: 産地・試料・測定の条件など
            ["record_authors"] = c.auth,
            ["record_journal"] = c.jour,
            ["standard"] = r.Material != null, // 261211Cl 追加: ReciPro が出典を選んだ標準の結晶か
            ["model_structure"] = r.Entry?.IsModel == true ? true : null, // 261211Cl 追加
            ["origin"] = r.Origin,
        };
    }

    // 261211Cl 変更前: 標準の表だけを引いていた resolve_crystal (AMCSD 全体の検索に置き換え)
    // public static readonly McpToolEntry ResolveCrystalTool = new(
    //     McpToolCatalog.MakeTool("resolve_crystal", "Resolve a crystal",
    //         "Find a crystal by name or formula (English or Japanese, e.g. \"quartz\", \"石英\", \"SiO2\") and return candidate crystal_ids. " +
    //         "resolution is exact, ambiguous (several candidates: ask the user or pick with care) or not_found. " +
    //         "The first version knows a small table of standard crystals; pass notes[] on to the user.",
    //         """
    //         {
    //           "type": "object",
    //           "properties": {
    //             "query": { "type": "string", "minLength": 1, "maxLength": 128, "description": "Name, alias, formula or record key (e.g. amcsd:0006362)." },
    //             "limit": { "type": "integer", "minimum": 1, "maximum": 20, "default": 5 }
    //           },
    //           "required": ["query"],
    //           "additionalProperties": false
    //         }
    //         """, readOnly: true, idempotent: true),
    //     (args, ct) => ValueTask.FromResult(Resolve(args.String("query", 1, 128, required: true), args.Int("limit", 1, 20, 5))),
    //     ["query", "limit"]);
    //
    // static ModelContextProtocol.Protocol.CallToolResult Resolve(string query, int limit)
    // {
    //     var q = Normalize(query);
    //     var std = standards.Value;
    //     List<StandardMaterial> hits;
    //     var byAlias = std.Where(m => m.Key == q || m.PreferredRecord == q || m.Aliases.Any(a => Normalize(a) == q)).ToList();
    //     if (byAlias.Count > 0) hits = byAlias;
    //     else
    //     {
    //         var fk = FormulaKey(query);
    //         hits = fk == null ? [] : [.. std.Where(m => FormulaKey(m.Formula) == fk)];
    //     }
    //     var candidates = hits.Take(limit).Select(m => Register(m.PreferredRecord, m)).ToList();
    //     var resolution = candidates.Count == 0 ? "not_found" : hits.Count == 1 ? "exact" : "ambiguous";
    //     var structured = new JsonObject
    //     {
    //         ["query"] = query,
    //         ["resolution"] = resolution,
    //         ["candidates"] = new JsonArray([.. candidates.Select(c => (JsonNode)Describe(c))]),
    //     };
    //     var notes = resolution == "exact" ? candidates[0].Material.Notes : [];
    //     string text = resolution switch
    //     {
    //         "exact" => $"Resolved '{query}' to {candidates[0].Record.name} ({candidates[0].RecordKey}), crystal_id {candidates[0].CrystalId}.",
    //         "ambiguous" => $"'{query}' matches {hits.Count} crystals: " + string.Join("; ", candidates.Select(c => $"{c.Record.name} {c.Material.Handedness} ({c.CrystalId})")) + ". Ask the user which one is meant.",
    //         _ => $"No standard crystal matches '{query}'. Known: " + string.Join(", ", std.Select(m => m.Aliases.FirstOrDefault(a => a.All(char.IsAscii)) ?? m.Key)) + ".",
    //     };
    //     return McpToolCatalog.Ok(structured, text, notes);
    // }

    public static readonly McpToolEntry ResolveCrystalTool = new(
        McpToolCatalog.MakeTool("resolve_crystal", "Resolve a crystal",
            "Find a crystal and return candidate crystal_ids. Searches ReciPro's standard crystals (English or Japanese names, e.g. \"quartz\", \"石英\") " +
            "and the whole bundled AMCSD database (about 22,000 records) by record key (amcsd:0000501), chemical formula (\"Mg2SiO4\", \"Al2O3\") " +
            "or English mineral name (\"corundum\", \"forsterite\"). Translate other languages to the English mineral name. " +
            "resolution: exact (one phase; candidates[0] is the recommended record, the rest are other records of the same phase), " +
            "ambiguous (several phases, one candidate each: ask the user which is meant) or not_found (see did_you_mean). " +
            "Records are ranked: measured (not model) structures, near temperature_k/pressure_gpa (room conditions if omitted), standard crystals, " +
            "with displacement parameters, integer composition, fewer elements, newer. Pass notes[] on to the user.",
            """
            {
              "type": "object",
              "properties": {
                "query": { "type": "string", "minLength": 1, "maxLength": 128, "description": "Name, alias, formula or record key (e.g. amcsd:0006362)." },
                "limit": { "type": "integer", "minimum": 1, "maximum": 20, "default": 5 },
                "temperature_k": { "type": "number", "minimum": 0, "maximum": 5000, "description": "Prefer records measured near this temperature (default: room temperature)." },
                "pressure_gpa": { "type": "number", "minimum": 0, "maximum": 1000, "description": "Prefer records measured near this pressure (default: ambient)." }
              },
              "required": ["query"],
              "additionalProperties": false
            }
            """, readOnly: true, idempotent: true),
        (args, ct) => ValueTask.FromResult(Resolve(args.String("query", 1, 128, required: true), args.Int("limit", 1, 20, 5),
            args.Has("temperature_k") ? args.Number("temperature_k", 0, 5000, 298) : null, args.Has("pressure_gpa") ? args.Number("pressure_gpa", 0, 1000, 0) : null)),
        ["query", "limit", "temperature_k", "pressure_gpa"]);

    /// <summary>261211Cl 追加: 候補の 1 つ (標準の表の項目か AMCSD のレコード)。Phase は相の名前 (AMCSD の鉱物名)</summary>
    sealed record Hit(string RecordKey, StandardMaterial Material, AmcsdEntry Entry, string Phase);

    /// <summary>261211Cl 追加: 候補の順位。計算モデルでない → 条件 (温度 ±25 K・圧力 ±0.1 GPa の内か、外ならその遠さ) → 標準の表
    /// → 相の中で最も多い空間群 (AMCSD は高圧相も同じ鉱物名で収めることがある: Silicon の Ia-3・Imma など)
    /// (表の順) → 変位パラメータあり → 整数の組成 → 元素が少ない → 新しい → 番号の小さい。条件の書かれていないレコードは室温・常圧とみなす</summary>
    static IEnumerable<Hit> Rank(IEnumerable<Hit> hits, double? targetT, double? targetP)
    {
        double t0 = targetT ?? 298, p0 = targetP ?? 0;
        var list = hits.ToList();
        var majoritySg = list.Where(h => h.Entry != null).GroupBy(h => h.Entry.SpaceGroupNumber).OrderByDescending(g => g.Count()).ThenBy(g => g.Key).FirstOrDefault()?.Key ?? 0;
        double dist(Hit h)
        {
            var t = h.Material?.TemperatureK ?? h.Entry?.TemperatureK ?? 298;
            var p = h.Material?.PressureGpa ?? h.Entry?.PressureGpa ?? 0;
            var (dt, dp) = (Math.Abs(t - t0), Math.Abs(p - p0));
            return dt <= 25 && dp <= 0.1 ? 0 : 1 + dt / 100 + dp;
        }
        return list.OrderBy(h => h.Entry?.IsModel == true)
            .ThenBy(dist)
            .ThenBy(h => h.Material == null ? int.MaxValue : Array.IndexOf(standards.Value, h.Material)) // 標準の表どうしは表の順 (右水晶が左水晶より先)
            .ThenBy(h => h.Entry?.SpaceGroupNumber != majoritySg)
            .ThenBy(h => h.Material == null && h.Entry?.HasAdp != true)
            .ThenBy(h => h.Material == null && h.Entry?.Stoichiometric != true)
            .ThenBy(h => h.Entry?.Elements ?? 0)
            .ThenByDescending(h => h.Entry?.Year ?? 0)
            .ThenBy(h => h.RecordKey, StringComparer.Ordinal);
    }

    /// <summary>261211Cl 追加: 編集距離 (綴りの近い名前の案内)</summary>
    static int Levenshtein(string a, string b)
    {
        var d = new int[b.Length + 1];
        for (int j = 0; j <= b.Length; j++) d[j] = j;
        for (int i = 1; i <= a.Length; i++)
        {
            int prev = d[0]; d[0] = i;
            for (int j = 1; j <= b.Length; j++)
            {
                int tmp = d[j];
                d[j] = Math.Min(Math.Min(d[j] + 1, d[j - 1] + 1), prev + (a[i - 1] == b[j - 1] ? 0 : 1));
                prev = tmp;
            }
        }
        return d[b.Length];
    }

    /// <summary>261211Cl 変更: 標準の表 → 住所 → 化学式 → 英語の鉱物名 → 名前の一部、の順に探す。
    /// 1 つの相に絞れたら exact (候補は同じ相のレコードを順位の順に)、複数の相なら ambiguous (相ごとに推す 1 件)</summary>
    static ModelContextProtocol.Protocol.CallToolResult Resolve(string query, int limit, double? targetT = null, double? targetP = null)
    {
        var q = Normalize(query);
        var std = standards.Value;
        var (all, byKey) = index.Value;
        var baseOf = (StandardMaterial m) => m.Builtin?.BaseRecord ?? m.PreferredRecord;
        var phaseOf = (StandardMaterial m) => byKey.GetValueOrDefault(baseOf(m))?.Name ?? m.Key;
        // 標準の表が使う元のレコード (同じ相の候補から外す: 同じ構造を二度並べない)
        var standardBases = std.Select(baseOf).ToHashSet();
        Hit stdHit(StandardMaterial m) => new(m.PreferredRecord, m, byKey.GetValueOrDefault(baseOf(m)), phaseOf(m));
        Hit entryHit(AmcsdEntry e) => new(e.Key, std.FirstOrDefault(m => m.PreferredRecord == e.Key), e, e.Name);
        // 相の全レコード (標準の表 + AMCSD)
        IEnumerable<Hit> phaseHits(string phase) => std.Where(m => phaseOf(m) == phase).Select(stdHit)
            .Concat(all.Where(e => e.Name == phase && !standardBases.Contains(e.Key)).Select(entryHit));

        string match = null;
        List<Hit> hits = [];
        // 1. 標準の表の別名 (日本語の名前を含む)
        var byAlias = std.Where(m => m.Key == q || m.PreferredRecord == q || m.Aliases.Any(a => Normalize(a) == q)).ToList();
        // 2. 住所 (amcsd:0000501 か 7 桁の番号)
        var keyQuery = Regex.IsMatch(q, @"^(amcsd:)?\d{7}$") ? (q.StartsWith("amcsd:", StringComparison.Ordinal) ? q : "amcsd:" + q) : null;
        if (byAlias.Count > 0) { match = "standard"; hits = [.. byAlias.Select(stdHit)]; }
        else if (keyQuery != null && byKey.TryGetValue(keyQuery, out var ke)) { match = "record_key"; hits = [entryHit(ke)]; }
        else if (FormulaKey(query) is { } fk && (std.Any(m => FormulaKey(m.Formula) == fk) || all.Any(e => e.FormulaKey == fk)))
        {
            // 3. 化学式: 標準の表と AMCSD の両方から
            match = "formula";
            hits = [.. std.Where(m => FormulaKey(m.Formula) == fk).Select(stdHit)
                .Concat(all.Where(e => e.FormulaKey == fk && !standardBases.Contains(e.Key)).Select(entryHit))];
        }
        else
        {
            // 4. 英語の鉱物名 (完全一致) → 5. 名前の一部 (3 文字以上)
            var nq = NormalizeName(query);
            var names = all.Where(e => e.NameKey == nq).Select(e => e.Name).Distinct().ToList();
            if (names.Count > 0) match = "name";
            else if (nq.Length >= 3)
            {
                names = [.. all.Where(e => e.NameKey.Contains(nq, StringComparison.Ordinal)).Select(e => e.Name).Distinct()];
                if (names.Count > 0) match = "partial";
            }
            hits = [.. names.SelectMany(phaseHits)];
        }

        // 相ごとに並べる。exact = 1 つの相 (名前の一部の一致は確かめてもらうため、相が 1 つでも ambiguous)
        var phases = hits.GroupBy(h => h.Phase).Select(g => (Phase: g.Key, Ranked: Rank(g, targetT, targetP).ToList()))
            .OrderByDescending(p => p.Ranked.Any(h => h.Material != null)).ThenByDescending(p => p.Ranked.Count).ThenBy(p => p.Phase, StringComparer.Ordinal).ToList();
        // 標準の表の別名が 1 件に決まったときは、同じ相のほかのレコードを後ろに足す (右水晶を頼んで左水晶が先に来ないよう、別名の項目を先頭に固定)
        if (match == "standard" && byAlias.Count == 1)
            phases = [(phases[0].Phase, [phases[0].Ranked[0], .. Rank(phaseHits(phases[0].Phase).Where(h => h.RecordKey != phases[0].Ranked[0].RecordKey), targetT, targetP)])];
        var resolution = phases.Count == 0 ? "not_found"
            : phases.Count == 1 && match != "partial" && !(match == "standard" && byAlias.Count > 1) ? "exact" : "ambiguous";
        // 候補: exact は同じ相の上位 limit 件、ambiguous は相ごとの 1 件 (標準の表の別名が複数なら、その全部)
        var chosen = resolution == "exact" ? phases[0].Ranked.Take(limit).ToList()
            : match == "standard" ? [.. phases.SelectMany(p => p.Ranked.Where(h => h.Material != null)).Take(limit)]
            : [.. phases.Select(p => p.Ranked[0]).Take(limit)];
        Prefetch(chosen.Select(h => baseOf2(h)));
        static string baseOf2(Hit h) => h.Material?.Builtin?.BaseRecord ?? h.RecordKey;
        var candidates = chosen.Select(h => Register(h.RecordKey, h.Material)).ToList();

        var structured = new JsonObject
        {
            ["query"] = query,
            ["resolution"] = resolution,
            ["match"] = match,
            ["candidates"] = new JsonArray([.. candidates.Select(c => (JsonNode)Describe(c))]),
        };
        if (resolution == "exact") structured["records_in_phase"] = phases[0].Ranked.Count;
        if (resolution == "ambiguous")
            structured["phases"] = new JsonArray([.. phases.Take(30).Select(p => (JsonNode)new JsonObject { ["phase"] = p.Phase, ["records"] = p.Ranked.Count })]);
        if (targetT != null) structured["temperature_k_requested"] = targetT;
        if (targetP != null) structured["pressure_gpa_requested"] = targetP;
        List<string> didYouMean = [];
        if (resolution == "not_found" && q.Length >= 4)
        {
            var nq = NormalizeName(query);
            didYouMean = [.. all.Select(e => e.Name).Distinct().Select(n => (n, d: Levenshtein(nq, NormalizeName(n))))
                .Where(x => x.d <= Math.Max(2, nq.Length / 4)).OrderBy(x => x.d).ThenBy(x => x.n, StringComparer.Ordinal).Take(8).Select(x => x.n)];
            structured["did_you_mean"] = new JsonArray([.. didYouMean.Select(n => (JsonNode)n)]);
        }

        // 注記: exact は推したレコードの注記と、多くのレコードから選んだ理由
        var notes = new List<McpNote>();
        if (resolution == "exact")
        {
            var top = candidates[0];
            notes.AddRange(top.Notes);
            var n = phases[0].Ranked.Count;
            if (n > 1 && top.Material == null && top.Entry is { } e)
            {
                var cond = string.Join(", ", new[] { e.TemperatureK is { } t ? $"T = {t:0.#} K" : null, e.PressureGpa is { } p ? $"P = {p:0.####} GPa" : null }.Where(x => x != null));
                var why = $"{(e.IsModel ? "model structure" : "measured")}{(cond.Length > 0 ? ", " + cond : ", conditions not stated (taken as room conditions)")}{(e.HasAdp ? ", with displacement parameters" : ", no displacement parameters")}";
                var whyJa = $"{(e.IsModel ? "モデルの構造" : "測定の構造")}、{(cond.Length > 0 ? cond : "条件の記載なし (室温・常圧とみなした)")}、{(e.HasAdp ? "変位パラメータあり" : "変位パラメータなし")}";
                notes.Add(new McpNote("RECORD_CHOSEN",
                    $"{e.Name}: AMCSD {e.Key[6..]} ({e.Authors}, {e.Journal}) was chosen from {n} records of this phase ({why}). Ask for another record, or give a temperature or pressure, if needed.",
                    $"{e.Name}: この相の {n} 件のレコードから AMCSD {e.Key[6..]} ({e.Authors}, {e.Journal}) を選びました ({whyJa})。別のレコードや温度・圧力の指定が要れば伝えてください。"));
            }
        }
        string label(ResolvedCrystal c) => $"{c.Record.name}{(c.Material?.Handedness is { } hd ? " (" + hd + ")" : "")} [{c.RecordKey}]";
        string text = resolution switch
        {
            "exact" => $"Resolved '{query}' to {label(candidates[0])}, crystal_id {candidates[0].CrystalId}" +
                (phases[0].Ranked.Count > 1 ? $" ({phases[0].Ranked.Count} records of this phase; {candidates.Count} candidates listed)." : "."),
            "ambiguous" => $"'{query}' matches {phases.Count} phase(s)" + (match == "partial" ? " by part of the name" : "") + ": " +
                string.Join("; ", phases.Take(30).Select(p => $"{p.Phase} ({p.Ranked.Count})")) +
                ". Candidates: " + string.Join("; ", candidates.Select(c => $"{label(c)} {c.CrystalId}")) + ". Ask the user which one is meant.",
            _ => $"No crystal matches '{query}'. Use an English mineral name, a chemical formula or an AMCSD record key." +
                (didYouMean.Count > 0 ? " Did you mean: " + string.Join(", ", didYouMean) + "?" : ""),
        };
        return McpToolCatalog.Ok(structured, text, notes);
    }
    #endregion
}
