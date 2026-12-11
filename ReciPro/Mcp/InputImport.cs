using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ReciPro.Mcp;

/// <summary>261211Cl 追加: import_input (利用者のファイルの読み込み)。第 1 版は CIF。由来は user (設計 §9.3)。
/// 読む範囲は任意のローカルパス (作者の回答 12-11): UNC・ネットワークのドライブ・UNC を指すリンクは拒み、8 MiB まで。
/// 返す中身は settings.json の return_policy で決まる (all = 全部、by_origin = 化学式・空間群・格子まで、strict = 席の数・ADP の有無・注記の符号だけ)。
/// ファイルの中身・パス・読めなかった理由の文面は返さない (CIF でないファイルを読まされても中身が外へ出ない)</summary>
internal static class InputImport
{
    const long MaxBytes = 8L << 20;

    public static readonly McpToolEntry ImportInputTool = new(
        McpToolCatalog.MakeTool("import_input", "Import a user file",
            "Read a crystal structure from a CIF file on this computer and return a crystal_id that every other tool accepts (simulate_saed, simulate_cbed, simulate_haadf, crystal_structure). " +
            "file_ref is an absolute local path (network paths are refused). If the file has several data blocks, pass block_index (1 = first). " +
            "Data from user files stay private by the user's setting: depending on it, this tool and the results computed from the crystal return everything, " +
            "only the formula, space group and cell, or only the id and counts. Tell the user where the full results are when they are not returned.",
            """
            {
              "type": "object",
              "properties": {
                "file_ref": { "type": "string", "minLength": 3, "maxLength": 1024, "description": "Absolute path of the file on this computer, e.g. C:\\Users\\me\\Desktop\\sample.cif." },
                "kind": { "type": "string", "enum": ["auto", "cif"], "default": "auto", "description": "auto: decide by the extension (.cif)." },
                "block_index": { "type": "integer", "minimum": 1, "maximum": 1000, "description": "Which data block of a CIF with several blocks (1 = first)." }
              },
              "required": ["file_ref"],
              "additionalProperties": false
            }
            """, readOnly: false, idempotent: true),
        (args, ct) => ValueTask.FromResult(Import(args)),
        ["file_ref", "kind", "block_index"]);

    static McpToolException Fail(string code, string message, string field = "/file_ref", string suggestion = null) =>
        new(new McpError(code, message, field, Suggestion: suggestion, Retryable: false));

    /// <summary>パスを確かめて実体のファイルを返す。拒むときは理由だけ (パスは返さない)</summary>
    static FileInfo CheckPath(string path)
    {
        if (!Path.IsPathFullyQualified(path))
            throw Fail("INPUT_NOT_ALLOWED", "file_ref must be an absolute local path (for example C:\\Users\\me\\sample.cif).");
        if (path.StartsWith(@"\\", StringComparison.Ordinal) || path.StartsWith("//", StringComparison.Ordinal))
            throw Fail("INPUT_NOT_ALLOWED", "Network paths (\\\\server\\share) and device paths are not read.", suggestion: "Copy the file to a local folder first.");
        FileInfo fi;
        try { fi = new FileInfo(path); }
        catch (Exception) { throw Fail("INPUT_NOT_ALLOWED", "file_ref is not a valid path."); }
        // リンクは実体で判定する (途中のフォルダーのリンクも)。UNC を指すものとネットワークのドライブは拒む
        static bool Remote(string p) => p.StartsWith(@"\\", StringComparison.Ordinal) || p.StartsWith("//", StringComparison.Ordinal)
            || (Path.GetPathRoot(p) is { Length: > 0 } root && new DriveInfo(root).DriveType == DriveType.Network);
        for (var d = fi.Directory; d != null; d = d.Parent)
            if (d.Exists && d.LinkTarget is { } lt && Remote(lt))
                throw Fail("INPUT_NOT_ALLOWED", "The path goes through a link to a network location.", suggestion: "Copy the file to a local folder first.");
        if (!fi.Exists) throw Fail("INPUT_NOT_FOUND", "No file at file_ref.", suggestion: "Check the path; ask the user for the full path of the file.");
        var target = fi.LinkTarget != null ? fi.ResolveLinkTarget(returnFinalTarget: true) as FileInfo : fi;
        if (target == null || !target.Exists) throw Fail("INPUT_NOT_FOUND", "file_ref is a link whose target does not exist.");
        if (Remote(target.FullName) || Remote(fi.FullName))
            throw Fail("INPUT_NOT_ALLOWED", "Files on network drives are not read.", suggestion: "Copy the file to a local folder first.");
        if (target.Length > MaxBytes)
            throw Fail("INPUT_TOO_LARGE", $"The file is larger than {MaxBytes >> 20} MiB.");
        return target;
    }

    static readonly Regex rxBlock = new(@"^data_", RegexOptions.Multiline | RegexOptions.Compiled);

    static ModelContextProtocol.Protocol.CallToolResult Import(McpArgs args)
    {
        var path = args.String("file_ref", 3, 1024, required: true);
        var kind = args.String("kind", 1, 8, "auto");
        if (kind is not ("auto" or "cif"))
            throw new McpToolException(new McpError("INVALID_ARGUMENT", $"Unknown kind '{kind}'.", "/kind", Expected: "auto or cif"));
        var blockIndex = args.Int("block_index", 1, 1000, 0);
        var file = CheckPath(path);
        if (kind == "auto" && !file.Extension.Equals(".cif", StringComparison.OrdinalIgnoreCase))
            throw Fail("UNSUPPORTED_INPUT_KIND", "Only CIF files (.cif) can be imported in this version.", suggestion: "If the file is a CIF with another extension, pass kind \"cif\".");

        var bytes = File.ReadAllBytes(file.FullName);
        var fileSha = Convert.ToHexStringLower(SHA256.HashData(bytes));
        var text = Encoding.UTF8.GetString(bytes).TrimStart('\uFEFF');
        var notes = new List<McpNote>();

        // データブロック (data_ で始まる行) に分ける。1 つだけ原子の席を持つなら、それを選ぶ
        var starts = rxBlock.Matches(text).Select(m => m.Index).ToList();
        var blocks = starts.Count == 0 ? [text] : starts.Select((s, i) => text[s..(i + 1 < starts.Count ? starts[i + 1] : text.Length)]).ToList();
        string block;
        if (blockIndex > 0)
        {
            if (blockIndex > blocks.Count)
                throw Fail("INVALID_ARGUMENT", $"The file has {blocks.Count} data block(s).", "/block_index");
            block = blocks[blockIndex - 1];
        }
        else if (blocks.Count == 1) block = blocks[0];
        else
        {
            var withAtoms = blocks.Select((b, i) => (b, i)).Where(x => x.b.Contains("_atom_site_fract_x", StringComparison.Ordinal) && x.b.Contains("_cell_length_a", StringComparison.Ordinal)).ToList();
            if (withAtoms.Count != 1)
                throw Fail("MULTIPLE_DATA_BLOCKS", $"The file has {blocks.Count} data blocks, {withAtoms.Count} of them with a cell and atom sites.", "/block_index",
                    $"Pass block_index (1 to {blocks.Count}); ask the user which structure to use.");
            block = withAtoms[0].b;
            notes.Add(new McpNote("CIF_BLOCK_CHOSEN",
                $"The file has {blocks.Count} data blocks; block {withAtoms[0].i + 1}, the only one with a cell and atom sites, was read.",
                $"ファイルにはデータブロックが {blocks.Count} 個あり、セルと原子の席を持つ唯一のブロック {withAtoms[0].i + 1} を読みました。"));
        }

        Crystal2 c2;
        try { c2 = ConvertCrystalData.ConvertFromCifText(block); }
        catch (Exception e) { Console.Error.WriteLine($"[recipro-mcp] import_input: {e.GetType().Name}"); c2 = null; } // 文面は外へ出さない (中身を含みうる)
        Crystal crystal = null;
        try { crystal = c2?.ToCrystal(); } catch (Exception e) { Console.Error.WriteLine($"[recipro-mcp] import_input: {e.GetType().Name}"); }
        if (c2 == null || crystal == null)
            throw Fail("CIF_PARSE_FAILED", "The file could not be read as a CIF crystal structure.", suggestion: "Open it in ReciPro (drag the file onto the main window) to see the problem.");
        var (A, B, C, Alpha, Beta, Gamma) = c2.CellOnlyValue;
        if (!new[] { A, B, C, Alpha, Beta, Gamma }.All(x => double.IsFinite(x) && x > 0) || !(crystal.Volume > 0))
            throw Fail("CIF_INVALID_CELL", "The CIF has no valid unit cell (_cell_length_a/b/c and _cell_angle_alpha/beta/gamma).");
        if (crystal.Atoms.Length == 0)
            throw Fail("CIF_NO_ATOMS", "The CIF has no atom sites (_atom_site_fract_x/y/z).");

        var r = CrystalCatalog.RegisterUser(c2, crystal, $"user file: {file.FullName}", fileSha, notes);
        return Respond(r, crystal);
    }

    /// <summary>return_policy に従って返す (返すたびに設定を読む)。crystal_structure も私有の結晶ではこれを返す (extra は文の後ろに足す)</summary>
    internal static ModelContextProtocol.Protocol.CallToolResult Respond(ResolvedCrystal r, Crystal crystal, string extra = null)
    {
        var policy = ResultStore.ReturnPolicy;
        var (missing, total, aniso) = CrystalCatalog.AdpStats(crystal);
        var adp = missing == total ? "none" : aniso ? "anisotropic" : "isotropic";
        var o = new JsonObject
        {
            ["input_id"] = r.CrystalId, ["crystal_id"] = r.CrystalId, ["kind"] = "cif", ["origin"] = r.Origin,
            ["disclosure"] = policy switch { "all" => "full", "strict" => "minimal", _ => "basic" },
            ["atom_sites"] = total, ["adp"] = adp, ["adp_missing_sites"] = missing > 0 && missing < total ? missing : null,
        };
        string text;
        if (policy == "strict")
            text = $"Imported a crystal structure as {r.CrystalId} ({total} atom sites, displacement parameters: {adp}). The user's setting keeps its details on this computer.";
        else
        {
            var sym = crystal.Symmetry;
            var (A, B, C, Alpha, Beta, Gamma) = r.Record.CellOnlyValue;
            o["formula"] = string.IsNullOrWhiteSpace(crystal.ChemicalFormulaSum) ? null : crystal.ChemicalFormulaSum;
            o["space_group"] = CrystalCatalog.PlainHM(sym.SpaceGroupHMStr);
            o["space_group_number"] = sym.SpaceGroupNumber;
            o["setting_hall"] = sym.SpaceGroupHallStr;
            o["cell_angstrom_degree"] = new JsonArray(A, B, C, Alpha, Beta, Gamma);
            if (policy == "all") o["name"] = r.Record.name?.Trim() is { Length: > 0 } n ? n : null;
            text = $"Imported {(string)o["formula"] ?? "a crystal"} ({o["space_group"]}, No. {sym.SpaceGroupNumber}) as {r.CrystalId}: " +
                $"a = {A:0.####}, b = {B:0.####}, c = {C:0.####} Å, α = {Alpha:0.###}, β = {Beta:0.###}, γ = {Gamma:0.###}°, {total} atom sites, displacement parameters: {adp}." +
                (policy == "all" ? "" : " Atom coordinates and computed images stay on this computer (user's setting).");
        }
        return McpToolCatalog.Ok(o, text + extra, PrivateNotes(r.Notes, r.Origin));
    }

    /// <summary>私有の入力の注記: strict では符号だけ (文面に席の名前などが入りうる)</summary>
    internal static IEnumerable<McpNote> PrivateNotes(IEnumerable<McpNote> notes, string origin) =>
        origin == "user" && ResultStore.ReturnPolicy == "strict"
            ? notes.Select(n => new McpNote(n.Code, $"{n.Code} (details stay on this computer).", $"{n.Code} (詳細はこのコンピューターに残しています)。"))
            : notes;
}
