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
            "A copy of the data block read is kept on this computer, so the crystal_id also works in later sessions (list_imported_crystals; forget_imported_crystal deletes it). " + // 261211Cl 追加 (機能 6)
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

    // 261211Cl 変更前 (codex2 査読 r_import: 途中のリンクの先を辿らず、検査した実体と読む実体が別に開かれていた。CheckPath と rxBlock は ReadLocalFile と SplitBlocks へ)
    // /// <summary>パスを確かめて実体のファイルを返す。拒むときは理由だけ (パスは返さない)</summary>
    // static FileInfo CheckPath(string path)
    // {
    //     if (!Path.IsPathFullyQualified(path))
    //         throw Fail("INPUT_NOT_ALLOWED", "file_ref must be an absolute local path (for example C:\\Users\\me\\sample.cif).");
    //     if (path.StartsWith(@"\\", StringComparison.Ordinal) || path.StartsWith("//", StringComparison.Ordinal))
    //         throw Fail("INPUT_NOT_ALLOWED", "Network paths (\\\\server\\share) and device paths are not read.", suggestion: "Copy the file to a local folder first.");
    //     FileInfo fi;
    //     try { fi = new FileInfo(path); }
    //     catch (Exception) { throw Fail("INPUT_NOT_ALLOWED", "file_ref is not a valid path."); }
    //     // リンクは実体で判定する (途中のフォルダーのリンクも)。UNC を指すものとネットワークのドライブは拒む
    //     static bool Remote(string p) => p.StartsWith(@"\\", StringComparison.Ordinal) || p.StartsWith("//", StringComparison.Ordinal)
    //         || (Path.GetPathRoot(p) is { Length: > 0 } root && new DriveInfo(root).DriveType == DriveType.Network);
    //     for (var d = fi.Directory; d != null; d = d.Parent)
    //         if (d.Exists && d.LinkTarget is { } lt && Remote(lt))
    //             throw Fail("INPUT_NOT_ALLOWED", "The path goes through a link to a network location.", suggestion: "Copy the file to a local folder first.");
    //     if (!fi.Exists) throw Fail("INPUT_NOT_FOUND", "No file at file_ref.", suggestion: "Check the path; ask the user for the full path of the file.");
    //     var target = fi.LinkTarget != null ? fi.ResolveLinkTarget(returnFinalTarget: true) as FileInfo : fi;
    //     if (target == null || !target.Exists) throw Fail("INPUT_NOT_FOUND", "file_ref is a link whose target does not exist.");
    //     if (Remote(target.FullName) || Remote(fi.FullName))
    //         throw Fail("INPUT_NOT_ALLOWED", "Files on network drives are not read.", suggestion: "Copy the file to a local folder first.");
    //     if (target.Length > MaxBytes)
    //         throw Fail("INPUT_TOO_LARGE", $"The file is larger than {MaxBytes >> 20} MiB.");
    //     return target;
    // }
    //
    // static readonly Regex rxBlock = new(@"^data_", RegexOptions.Multiline | RegexOptions.Compiled);

    [System.Runtime.InteropServices.DllImport("kernel32.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode, SetLastError = true)]
    static extern uint GetFinalPathNameByHandleW(Microsoft.Win32.SafeHandles.SafeFileHandle file, StringBuilder path, uint length, uint flags);

    /// <summary>261211Cl 追加: ネットワークの場所か (UNC・\\?\ などの装置のパス・ネットワークのドライブ・種類の分からないドライブ)</summary>
    static bool Remote(string p)
    {
        if (p.StartsWith(@"\\", StringComparison.Ordinal) || p.StartsWith("//", StringComparison.Ordinal)) return true;
        try { return Path.GetPathRoot(p) is not { Length: > 0 } root || new DriveInfo(root).DriveType is DriveType.Network or DriveType.Unknown; }
        catch (Exception) { return true; }
    }

    /// <summary>261211Cl 追加: パスの各段 (根から順に) がネットワークへ行かないか。リンクの段は、その先のパスも同じように根から確かめる (深さ 32 まで)。
    /// 根から順に見るので、ある段の属性を読むときに通るリンクは確かめ済み (確かめる途中でネットワークに触れない)</summary>
    static bool LocalChain(string full, int depth = 0)
    {
        if (depth > 32 || Remote(full)) return false;
        var root = Path.GetPathRoot(full);
        var cur = root;
        foreach (var part in full[root.Length..].Split(['\\', '/'], StringSplitOptions.RemoveEmptyEntries))
        {
            cur = Path.Combine(cur, part);
            FileSystemInfo info = new FileInfo(cur);
            if (!info.Exists && !(info = new DirectoryInfo(cur)).Exists) return true; // 無い段から先は開くときに「無い」になる
            if (info.LinkTarget is { } lt && !LocalChain(Path.GetFullPath(lt, Path.GetDirectoryName(cur) ?? root), depth + 1)) return false;
        }
        return true;
    }

    /// <summary>261211Cl 追加: ローカルのファイルを 1 つのハンドルで開いて読む。開いたハンドルの最終のパスでもネットワークでないことを確かめ、8 MiB + 1 バイトまでしか読まない
    /// (確かめた後にファイルを差し替えられても、確かめていないものは読まない)。拒むときは理由だけ (パス・例外の文面は返さない)</summary>
    static byte[] ReadLocalFile(string path, out string full)
    {
        if (!Path.IsPathFullyQualified(path))
            throw Fail("INPUT_NOT_ALLOWED", "file_ref must be an absolute local path (for example C:\\Users\\me\\sample.cif).");
        if (path.StartsWith(@"\\", StringComparison.Ordinal) || path.StartsWith("//", StringComparison.Ordinal))
            throw Fail("INPUT_NOT_ALLOWED", "Network paths (\\\\server\\share) and device paths are not read.", suggestion: "Copy the file to a local folder first.");
        if (path.IndexOf(':', 2) >= 0)
            throw Fail("INPUT_NOT_ALLOWED", "Alternate data streams (file:stream) are not read.");
        try { full = Path.GetFullPath(path); }
        catch (Exception) { throw Fail("INPUT_NOT_ALLOWED", "file_ref is not a valid path."); }
        if (Remote(full) || !LocalChain(full))
            throw Fail("INPUT_NOT_ALLOWED", "The path is on a network drive or goes through a link to a network location.", suggestion: "Copy the file to a local folder first.");
        try
        {
            using var fs = new FileStream(full, FileMode.Open, FileAccess.Read, FileShare.Read, 1, FileOptions.SequentialScan);
            var sb = new StringBuilder(2048);
            var n = GetFinalPathNameByHandleW(fs.SafeFileHandle, sb, (uint)sb.Capacity, 0); // 0 = FILE_NAME_NORMALIZED | VOLUME_NAME_DOS
            if (n == 0 || n >= sb.Capacity)
                throw Fail("INPUT_NOT_ALLOWED", "The location of the file could not be confirmed as local.", suggestion: "Copy the file to a local folder first.");
            var final = sb.ToString();
            if (final.StartsWith(@"\\?\UNC\", StringComparison.OrdinalIgnoreCase) || Remote(final.StartsWith(@"\\?\", StringComparison.Ordinal) ? final[4..] : final))
                throw Fail("INPUT_NOT_ALLOWED", "Files on network drives are not read.", suggestion: "Copy the file to a local folder first.");
            var buf = new byte[MaxBytes + 1];
            int read = 0, k;
            while (read < buf.Length && (k = fs.Read(buf, read, buf.Length - read)) > 0) read += k;
            if (read > MaxBytes) throw Fail("INPUT_TOO_LARGE", $"The file is larger than {MaxBytes >> 20} MiB.");
            return buf[..read];
        }
        catch (Exception e) when (e is FileNotFoundException or DirectoryNotFoundException)
        { throw Fail("INPUT_NOT_FOUND", "No file at file_ref.", suggestion: "Check the path; ask the user for the full path of the file."); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or NotSupportedException or System.Security.SecurityException)
        {
            Console.Error.WriteLine($"[recipro-mcp] import_input: {e.GetType().Name}"); // 文面にはパスが入りうる
            throw Fail("INPUT_READ_FAILED", "The file could not be read (it may be a folder, locked by another program, or not permitted).");
        }
    }

    /// <summary>261211Cl 追加: CIF をデータブロックに分ける。行頭の ';' で始まる複数行の文字列の中は見ない。data_ は大文字小文字・行頭の空白を問わない。
    /// 改行は CRLF・CR・LF のどれでもよい。各ブロックのタグ (小文字) も返す。global_ は CIF 1.1 で使えないので拒む</summary>
    static List<(string Text, HashSet<string> Tags)> SplitBlocks(string text)
    {
        var blocks = new List<(StringBuilder Text, HashSet<string> Tags)>();
        var head = new StringBuilder(); // 最初の data_ より前 (注釈など)
        var inText = false;
        foreach (var line in text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n'))
        {
            if (line.StartsWith(';')) inText = !inText;
            else if (!inText)
            {
                var s = line.TrimStart();
                if (s.StartsWith("data_", StringComparison.OrdinalIgnoreCase)) blocks.Add((new StringBuilder(), new HashSet<string>(StringComparer.Ordinal)));
                else if (s.StartsWith("global_", StringComparison.OrdinalIgnoreCase))
                    throw Fail("CIF_PARSE_FAILED", "The file has a global_ block, which CIF 1.1 does not allow.");
                else if (s.StartsWith('_') && blocks.Count > 0)
                    blocks[^1].Tags.Add(s.Split([' ', '\t'], 2)[0].ToLowerInvariant());
            }
            (blocks.Count > 0 ? blocks[^1].Text : head).Append(line).Append('\n');
        }
        return blocks.Count == 0 ? [(head.ToString(), null)] : [.. blocks.Select(b => (b.Text.ToString(), b.Tags))];
    }

    static ModelContextProtocol.Protocol.CallToolResult Import(McpArgs args)
    {
        var path = args.String("file_ref", 3, 1024, required: true);
        var kind = args.String("kind", 1, 8, "auto");
        if (kind is not ("auto" or "cif"))
            throw new McpToolException(new McpError("INVALID_ARGUMENT", $"Unknown kind '{kind}'.", "/kind", Expected: "auto or cif"));
        var blockIndex = args.Int("block_index", 1, 1000, 0);
        // var file = CheckPath(path); // 261211Cl 変更前 (3 行。拡張子は開く前に見る)
        // if (kind == "auto" && !file.Extension.Equals(".cif", StringComparison.OrdinalIgnoreCase))
        //     throw Fail(...);
        if (kind == "auto" && !Path.GetExtension(path).Equals(".cif", StringComparison.OrdinalIgnoreCase)) // 261211Cl 変更
            throw Fail("UNSUPPORTED_INPUT_KIND", "Only CIF files (.cif) can be imported in this version.", suggestion: "If the file is a CIF with another extension, pass kind \"cif\".");

        // var bytes = File.ReadAllBytes(file.FullName); // 261211Cl 変更前
        var bytes = ReadLocalFile(path, out var full); // 261211Cl 変更: 確かめたハンドルのまま読む
        var fileSha = Convert.ToHexStringLower(SHA256.HashData(bytes));
        var text = Encoding.UTF8.GetString(bytes).TrimStart('﻿');
        var notes = new List<McpNote>();

        // データブロックに分ける。1 つだけセルと原子の席を持つなら、それを選ぶ
        // var starts = rxBlock.Matches(text).Select(m => m.Index).ToList(); // 261211Cl 変更前 (2 行)
        // var blocks = starts.Count == 0 ? [text] : starts.Select((s, i) => text[s..(i + 1 < starts.Count ? starts[i + 1] : text.Length)]).ToList();
        var blocks = SplitBlocks(text); // 261211Cl 変更
        string block;
        int blockNumber; // 261211Cl 追加: 1 から (crystal_id の材料)
        if (blockIndex > 0)
        {
            if (blockIndex > blocks.Count)
                throw Fail("INVALID_ARGUMENT", $"The file has {blocks.Count} data block(s).", "/block_index");
            // block = blocks[blockIndex - 1]; // 261211Cl 変更前
            (block, blockNumber) = (blocks[blockIndex - 1].Text, blockIndex);
        }
        // else if (blocks.Count == 1) block = blocks[0]; // 261211Cl 変更前
        else if (blocks.Count == 1) (block, blockNumber) = (blocks[0].Text, 1);
        else
        {
            // var withAtoms = blocks.Select((b, i) => (b, i)).Where(x => x.b.Contains("_atom_site_fract_x", StringComparison.Ordinal) && x.b.Contains("_cell_length_a", StringComparison.Ordinal)).ToList(); // 261211Cl 変更前
            var withAtoms = blocks.Select((b, i) => (b, i)).Where(x => x.b.Tags.Contains("_atom_site_fract_x") && x.b.Tags.Contains("_cell_length_a")).ToList(); // 261211Cl 変更: 本当のタグだけで (文字列・注釈の中は数えない)
            if (withAtoms.Count != 1)
                throw Fail("MULTIPLE_DATA_BLOCKS", $"The file has {blocks.Count} data blocks, {withAtoms.Count} of them with a cell and atom sites.", "/block_index",
                    $"Pass block_index (1 to {blocks.Count}); ask the user which structure to use.");
            // block = withAtoms[0].b; // 261211Cl 変更前
            (block, blockNumber) = (withAtoms[0].b.Text, withAtoms[0].i + 1);
            notes.Add(new McpNote("CIF_BLOCK_CHOSEN",
                $"The file has {blocks.Count} data blocks; block {withAtoms[0].i + 1}, the only one with a cell and atom sites, was read.",
                $"ファイルにはデータブロックが {blocks.Count} 個あり、セルと原子の席を持つ唯一のブロック {withAtoms[0].i + 1} を読みました。"));
        }

        var (c2, crystal) = ParseBlock(block, notes); // 261211Cl 変更: 読み込みと検査は ParseBlock へ (保存した結晶を次の接続で読み直すときも同じ検査を通す)

        // var r = CrystalCatalog.RegisterUser(c2, crystal, $"user file: {file.FullName}", fileSha, notes); // 261211Cl 変更前
        // return Respond(r, crystal);
        // var r = CrystalCatalog.RegisterUser(c2, crystal, $"user file: {full} (data block {blockNumber})", fileSha, blockNumber, notes); // 261211Cl 変更 // 261212Ch 変更前
        var r = CrystalCatalog.RegisterUser(c2, crystal, $"user file: {full} (data block {blockNumber})", fileSha, blockNumber, notes, block); // 261211Cl 変更 // 261212Ch
        // 261211Cl 追加 (機能 6): 接続をまたいで使えるよう、読んだブロックの写しをローカルに残す。残せなければ注記 (この接続だけで使える)
        if (!UserCrystals.Save(r, crystal, block, blockNumber))
            r = r with { Notes = [.. r.Notes, new McpNote("CRYSTAL_NOT_KEPT", "A copy of the crystal could not be kept on this computer; this crystal_id works only in this session.",
                "結晶の写しをこのコンピューターに残せませんでした。この crystal_id はこの接続の間だけ使えます。")] };
        return Respond(r, crystal, ResultStore.ReturnPolicy);
    }

    /// <summary>261211Cl 追加 (機能 6、Import から移した): CIF のデータブロック 1 つを読み、計算に渡せるかを確かめる。
    /// 読めないときは McpToolException (文面にファイルの中身を含めない)。注記 (格子の補正・電荷) は notes に足す</summary>
    internal static (Crystal2, Crystal) ParseBlock(string block, List<McpNote> notes)
    {
        Crystal2 c2;
        var skipped = new List<string>(); // 261211Cl 追加: 元素を決められずに落ちた席
        // try { c2 = ConvertCrystalData.ConvertFromCifText(block); } // 261211Cl 変更前
        try { c2 = ConvertCrystalData.ConvertFromCifText(block, skipped); }
        catch (Exception e) { Console.Error.WriteLine($"[recipro-mcp] import_input: {e.GetType().Name}"); c2 = null; } // 文面は外へ出さない (中身を含みうる)
        Crystal crystal = null;
        try { crystal = c2?.ToCrystal(); } catch (Exception e) { Console.Error.WriteLine($"[recipro-mcp] import_input: {e.GetType().Name}"); }
        if (c2 == null || crystal == null)
            throw Fail("CIF_PARSE_FAILED", "The file could not be read as a CIF crystal structure.", suggestion: "Open it in ReciPro (drag the file onto the main window) to see the problem.");
        var (A, B, C, Alpha, Beta, Gamma) = c2.CellOnlyValue;
        // if (!new[] { A, B, C, Alpha, Beta, Gamma }.All(x => double.IsFinite(x) && x > 0) || !(crystal.Volume > 0)) // 261211Cl 変更前 (角度の上限・体積の有限を見ていなかった)
        if (!new[] { A, B, C, Alpha, Beta, Gamma }.All(x => double.IsFinite(x) && x > 0) || !new[] { Alpha, Beta, Gamma }.All(x => x < 180)
            || !double.IsFinite(crystal.Volume) || !(crystal.Volume > 0)) // 261211Cl 変更
            throw Fail("CIF_INVALID_CELL", "The CIF has no valid unit cell (_cell_length_a/b/c and _cell_angle_alpha/beta/gamma).");
        // 261211Cl 追加 (codex2 査読 r_import): 空間群を決められない (番号だけ等)・元素を決められない席・座標や占有率の無い席は、黙って計算に渡さない
        if (crystal.SymmetrySeriesNumber <= 0)
            throw Fail("CIF_UNKNOWN_SPACE_GROUP", "The space group could not be identified.",
                suggestion: "The file needs _space_group_name_H-M_alt (or _symmetry_space_group_name_H-M) or _space_group_name_Hall; a number alone does not fix the setting.");
        if (skipped.Count > 0)
            throw Fail("CIF_UNKNOWN_ELEMENT", $"The element of {skipped.Count} atom site(s) could not be identified from _atom_site_type_symbol or the label.",
                suggestion: "Fix the type symbols in the file (for example Fe2+ or Fe), or open it in ReciPro to check.");
        if (crystal.Atoms.Length == 0)
            throw Fail("CIF_NO_ATOMS", "The CIF has no atom sites (_atom_site_fract_x/y/z).");
        if (crystal.Atoms.Count(a => !double.IsFinite(a.X) || !double.IsFinite(a.Y) || !double.IsFinite(a.Z) || !double.IsFinite(a.Occ) || a.Occ < 0) is var bad and > 0)
            throw Fail("CIF_INVALID_SITE", $"{bad} atom site(s) have missing or invalid coordinates or occupancy.");
        // 261211Cl 追加: 対称性に合わせて格子を直したとき (立方晶で a, b, c が違う等) は知らせる。返す格子は計算に使う値
        const double deg = 180 / Math.PI;
        if (Math.Abs(crystal.A * 10 - A) > 1e-6 * A || Math.Abs(crystal.B * 10 - B) > 1e-6 * B || Math.Abs(crystal.C * 10 - C) > 1e-6 * C
            || Math.Abs(crystal.Alpha * deg - Alpha) > 1e-6 || Math.Abs(crystal.Beta * deg - Beta) > 1e-6 || Math.Abs(crystal.Gamma * deg - Gamma) > 1e-6)
            notes.Add(new McpNote("CELL_ADJUSTED",
                $"The cell in the file (a = {A:0.####}, b = {B:0.####}, c = {C:0.####} Å, α = {Alpha:0.###}, β = {Beta:0.###}, γ = {Gamma:0.###}°) does not fit the space group; the calculations use the cell adjusted to it (returned in cell_angstrom_degree).",
                $"ファイルの格子 (a = {A:0.####}, b = {B:0.####}, c = {C:0.####} Å, α = {Alpha:0.###}, β = {Beta:0.###}, γ = {Gamma:0.###}°) が空間群に合わないため、空間群に合わせた格子で計算します (cell_angstrom_degree の値)。"));
        // 261211Cl 追加 (作者の判断 12-11、codex 査読 r_geom): 型の記号の電荷 (Na1+・O2- など) は読み込みで捨て、全ての原子に中性原子の散乱因子を使う (以前からの仕様のまま)。黙らずに知らせる
        if (System.Text.RegularExpressions.Regex.IsMatch(block, @"(?m)(?:^|\s)[A-Z][a-z]?\d*[+-](?=\s|$)"))
            notes.Add(new McpNote("CIF_CHARGES_IGNORED",
                "Some atom types in the file carry charges (such as Fe3+ or O2-); ReciPro reads every atom as neutral and uses neutral-atom scattering factors.",
                "ファイルの原子の型に電荷 (Fe3+ や O2- など) があります。ReciPro は全ての原子を中性として読み、中性原子の散乱因子を使います。"));

        return (c2, crystal);
    }

    /// <summary>return_policy に従って返す。crystal_structure も私有の結晶ではこれを返す (extra は文の後ろに足す)。
    /// 261211Cl 変更 (codex2 査読 r_import): 設定は呼ぶ側が応答ごとに 1 回だけ読んで渡す。格子は計算に使う値 (対称性で直した後)。strict は ADP の有無だけ</summary>
    // internal static ModelContextProtocol.Protocol.CallToolResult Respond(ResolvedCrystal r, Crystal crystal, string extra = null) // 261211Cl 変更前
    internal static ModelContextProtocol.Protocol.CallToolResult Respond(ResolvedCrystal r, Crystal crystal, string policy, string extra = null)
    {
        // var policy = ResultStore.ReturnPolicy; // 261211Cl 変更前
        var (missing, total, aniso) = CrystalCatalog.AdpStats(crystal);
        var adp = missing == total ? "none" : aniso ? "anisotropic" : "isotropic";
        var o = new JsonObject
        {
            ["input_id"] = r.CrystalId, ["crystal_id"] = r.CrystalId, ["kind"] = "cif", ["origin"] = r.Origin,
            ["disclosure"] = policy switch { "all" => "full", "strict" => "minimal", _ => "basic" },
            // ["atom_sites"] = total, ["adp"] = adp, ["adp_missing_sites"] = missing > 0 && missing < total ? missing : null, // 261211Cl 変更前
            ["atom_sites"] = total,
        };
        string text;
        if (policy == "strict")
        {
            // text = $"Imported a crystal structure as {r.CrystalId} ({total} atom sites, displacement parameters: {adp}). The user's setting keeps its details on this computer."; // 261211Cl 変更前
            o["adp"] = missing == total ? "none" : "present"; // 261211Cl 変更: 有無だけ (等方・異方・一部の欠けは返さない)
            text = $"Imported a crystal structure as {r.CrystalId} ({total} atom sites, displacement parameters: {o["adp"]}). The user's setting keeps its details on this computer.";
        }
        else
        {
            const double deg = 180 / Math.PI;
            var sym = crystal.Symmetry;
            // var (A, B, C, Alpha, Beta, Gamma) = r.Record.CellOnlyValue; // 261211Cl 変更前 (ファイルの値。立方晶の補正などの前)
            var (A, B, C, Alpha, Beta, Gamma) = (crystal.A * 10, crystal.B * 10, crystal.C * 10, crystal.Alpha * deg, crystal.Beta * deg, crystal.Gamma * deg);
            (o["adp"], o["adp_missing_sites"]) = (adp, missing > 0 && missing < total ? missing : null);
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
        // return McpToolCatalog.Ok(o, text + extra, PrivateNotes(r.Notes, r.Origin)); // 261211Cl 変更前
        return McpToolCatalog.Ok(o, text + extra, PrivateNotes(r.Notes, r.Origin, policy));
    }

    /// <summary>261211Cl 追加: by_origin でも文面をそのまま返してよい注記 (AI が渡した条件か、by_origin で返す量だけを書く)</summary>
    static readonly HashSet<string> plainNoteCodes =
        ["DEFAULT_APPLIED", "ZONE_CONVERTED", "ARGUMENT_IGNORED", "ADP_MISSING", "ADP_PARTIAL", "CIF_BLOCK_CHOSEN", "CELL_ADJUSTED", "CIF_CHARGES_IGNORED", "NO_SCHERZER_DEFOCUS", "CRYSTAL_NOT_KEPT"]; // 261211Cl CRYSTAL_NOT_KEPT (機能 6、定型の文) も。 CIF_CHARGES_IGNORED を足した (文はファイルの中身を含まない)。NO_SCHERZER_DEFOCUS (HRTEM、入力だけの文) も

    /// <summary>261211Cl 追加: by_origin で定型の文に替える注記 (席のラベル・計算で選んだ指数・基底の内訳などを書くもの)</summary>
    static readonly Dictionary<string, (string En, string Ja)> genericNotes = new()
    {
        ["ADP_SYMMETRIZED"] = ("The anisotropic displacement parameters of some sites break the site symmetry in the file and were averaged over the site-symmetry operations.",
            "いくつかの席の異方性変位パラメータがファイルで席の対称性を破っているため、席の対称操作で平均しました。"),
        ["DISKS_OVERLAP"] = ("Some disks overlap (closer than twice the convergence semi-angle); where they overlap, pattern.png shows the sum of their intensities.",
            "円盤が重なっています (中心の間隔が収束半角の 2 倍より近い)。重なる所の pattern.png は各円盤の強度の和です。"),
        ["IMAGE_UNDERSAMPLED"] = ("Beams passing the aperture can make fringes finer than twice the pixel size; such fringes may appear with a wrong period (aliasing). Use a smaller pixel_nm.", // 261211Cl 追加 (HRTEM)
            "絞りを通るビームが画素の 2 倍より細かい格子縞を作りうるため、違う周期で写ることがあります (折り返し)。pixel_nm を小さくしてください。"),
        ["HOLZ_RING_UNDERCOVERED"] = ("Few beams of the HOLZ ring reaching the detector are in the basis; the elastic and TDS parts can both be off. Raise beams until the result stops changing.",
            "検出器に届く HOLZ の環のビームが基底にあまり入っていません。弾性と TDS の両方がずれることがあります。結果が変わらなくなるまでビームの数を増やして確かめてください。"),
    };

    /// <summary>私有の入力の注記。全部を返す設定でなければ、席の名前・計算で選んだ指数などを書く注記を定型の文に替える。strict では符号だけ。
    /// 261211Cl 変更 (codex2 査読 r_import): by_origin でも ADP_SYMMETRIZED (ラベル)・DISKS_OVERLAP (指数と間隔)・HOLZ_RING_UNDERCOVERED (内訳) が出ていた。
    /// 設定は呼ぶ側が応答ごとに 1 回読んで渡す。詳しい文は manifest.json (ローカル) に残る</summary>
    // internal static IEnumerable<McpNote> PrivateNotes(IEnumerable<McpNote> notes, string origin) => // 261211Cl 変更前 (3 行)
    //     origin == "user" && ResultStore.ReturnPolicy == "strict"
    //         ? notes.Select(n => new McpNote(n.Code, $"{n.Code} (details stay on this computer).", $"{n.Code} (詳細はこのコンピューターに残しています)。"))
    //         : notes;
    internal static IEnumerable<McpNote> PrivateNotes(IEnumerable<McpNote> notes, string origin, string policy) =>
        origin != "user" || policy == "all" ? notes
        : notes.Select(n => policy == "strict" ? new McpNote(n.Code, n.Code)
            : plainNoteCodes.Contains(n.Code) ? n
            : genericNotes.TryGetValue(n.Code, out var g) ? new McpNote(n.Code, g.En + " Details stay on this computer.", g.Ja + "詳細はこのコンピューターに残しています。")
            : new McpNote(n.Code, $"{n.Code} (details stay on this computer).", $"{n.Code} (詳細はこのコンピューターに残しています)。"));
}
