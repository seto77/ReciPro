using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace ReciPro.Mcp;

/// <summary>261211Cl 追加: crystal_structure (単位胞・空間群・原子の表・CIF)。計算は軽いので仕事にせず、その場で返す。
/// CIF と原子の表 (CSV) は結晶の内容のハッシュごとのフォルダ (RECIPRO_MCP_HOME\structures\&lt;sha16&gt;) に保存する</summary>
internal static class CrystalStructure
{
    public static readonly McpToolEntry CrystalStructureTool = new(
        McpToolCatalog.MakeTool("crystal_structure", "Crystal structure",
            "Describe a crystal_id from resolve_crystal: unit cell (Å, degrees), volume, density, space group, and the atom sites " +
            "(fractional coordinates, occupancy, Wyckoff letter, multiplicity, site symmetry, displacement parameters in Å²). " +
            "Also writes the structure as a CIF file and the atom table as CSV; their paths are returned. Answers at once (no job).",
            """
            {
              "type": "object",
              "properties": {
                "crystal_id": { "type": "string", "minLength": 1, "maxLength": 160 }
              },
              "required": ["crystal_id"],
              "additionalProperties": false
            }
            """, readOnly: true, idempotent: true),
        (args, ct) => ValueTask.FromResult(Describe(args)),
        ["crystal_id"]);

    static ModelContextProtocol.Protocol.CallToolResult Describe(McpArgs args)
    {
        var r = CrystalCatalog.Get(args.String("crystal_id", 1, 160, required: true));
        var c = r.CreateCrystal();
        var inv = CultureInfo.InvariantCulture;
        const double deg = 180 / Math.PI;
        var sym = c.Symmetry;

        // 原子の表 (Å²。内部は nm² なので 100 倍)
        var atoms = new JsonArray();
        var rows = new List<object[]>();
        foreach (var a in c.Atoms)
        {
            var d = a.Dsf;
            var aniso = d != null && !d.UseIso;
            var o = new JsonObject
            {
                ["label"] = a.Label, ["element"] = AtomStatic.AtomicName(a.AtomicNumber), ["atomic_number"] = a.AtomicNumber,
                ["x"] = a.X, ["y"] = a.Y, ["z"] = a.Z, ["occupancy"] = a.Occ,
                ["wyckoff"] = a.WyckoffLeter, ["multiplicity"] = a.Multiplicity, ["site_symmetry"] = a.SiteSymmetry,
                ["b_iso_equivalent_a2"] = d == null ? null : d.BisoEffective * 100,
            };
            if (aniso)
                o["u_aniso_a2"] = new JsonObject { ["U11"] = d.U11 * 100, ["U22"] = d.U22 * 100, ["U33"] = d.U33 * 100, ["U12"] = d.U12 * 100, ["U13"] = d.U31 * 100, ["U23"] = d.U23 * 100 };
            if (a.AdpSymmetrized) o["adp_symmetrized"] = true;
            atoms.Add(o);
            rows.Add([a.Label, AtomStatic.AtomicName(a.AtomicNumber), a.X, a.Y, a.Z, a.Occ, a.WyckoffLeter, a.Multiplicity, a.SiteSymmetry, d == null ? null : d.BisoEffective * 100,
                aniso ? d.U11 * 100 : null, aniso ? d.U22 * 100 : null, aniso ? d.U33 * 100 : null, aniso ? d.U12 * 100 : null, aniso ? d.U31 * 100 : null, aniso ? d.U23 * 100 : null]);
        }
        var table = new McpTable(
            [("label", "string", ""), ("element", "string", ""), ("x", "number", "fractional"), ("y", "number", "fractional"), ("z", "number", "fractional"),
             ("occupancy", "number", ""), ("wyckoff", "string", ""), ("multiplicity", "integer", ""), ("site_symmetry", "string", ""), ("B_iso_equivalent", "number", "Å^2"),
             ("U11", "number", "Å^2"), ("U22", "number", "Å^2"), ("U33", "number", "Å^2"), ("U12", "number", "Å^2"), ("U13", "number", "Å^2"), ("U23", "number", "Å^2")], rows);

        // ファイル (内容が同じなら同じフォルダ。既にあれば書かない)
        // var dir = Path.Combine(ResultStore.Home, "structures", r.ContentSha256[..16]); // 261211Cl 変更前 (codex2 査読 r_import: 計算の値が同じで名前・ラベルの違う公開と私有の結晶が同じフォルダーを使い、公開の応答が私有のファイルを指しえた)
        var dirName = r.Origin == "user" ? "user_" + r.CrystalId["user:".Length..] : r.ContentSha256[..16]; // 261211Cl 変更: 私有は別のフォルダー (crystal_id ごと)
        var dir = Path.Combine(ResultStore.Home, "structures", dirName);
        var cifPath = Path.Combine(dir, "structure.cif");
        var csvPath = Path.Combine(dir, "atoms.csv");
        if (!File.Exists(cifPath))
            ResultStore.Write(dir, "cif", "structure", "chemical/x-cif", "structure.cif", Encoding.UTF8.GetBytes(ConvertCrystalData.ConvertToCIF(c)));
        if (!File.Exists(csvPath))
            ResultStore.WriteCsv(dir, "atoms", table, "atoms.csv");

        // 261211Cl 追加 (利用者の CIF): 私有の結晶は、全部を返す設定でなければ原子の表・ファイルの場所を返さない (ファイルはローカルに書く)
        // if (r.Origin == "user" && ResultStore.ReturnPolicy != "all") // 261211Cl 変更前 (2 行)
        //     return InputImport.Respond(r, c, $" The atom table and a CIF are saved on this computer (ReciPro MCP folder, structures\\{r.ContentSha256[..16]}).");
        if (r.Origin == "user" && ResultStore.ReturnPolicy is var policy && policy != "all") // 261211Cl 変更: 設定は 1 回だけ読む
            return InputImport.Respond(r, c, policy, $" The atom table and a CIF are saved on this computer (ReciPro MCP folder, structures\\{dirName}).");

        var name = r.Record.name?.Trim();
        var o2 = new JsonObject
        {
            ["crystal_id"] = r.CrystalId,
            ["name"] = name,
            ["record_key"] = r.RecordKey,
            ["citation"] = r.Citation,
            ["temperature_k"] = r.TemperatureK,
            ["pressure_gpa"] = r.PressureGpa,
            ["cell"] = new JsonObject
            {
                ["a_angstrom"] = c.A * 10, ["b_angstrom"] = c.B * 10, ["c_angstrom"] = c.C * 10,
                ["alpha_deg"] = c.Alpha * deg, ["beta_deg"] = c.Beta * deg, ["gamma_deg"] = c.Gamma * deg,
                ["volume_angstrom3"] = c.Volume * 1000,
            },
            ["density_g_cm3"] = double.IsFinite(c.Density) && c.Density > 0 ? c.Density : null,
            ["formula_sum"] = string.IsNullOrWhiteSpace(c.ChemicalFormulaSum) ? null : c.ChemicalFormulaSum,
            ["formula_units_z"] = c.ChemicalFormulaZ > 0 ? c.ChemicalFormulaZ : null,
            ["space_group"] = new JsonObject
            {
                ["hermann_mauguin"] = CrystalCatalog.PlainHM(sym.SpaceGroupHMStr), ["full"] = CrystalCatalog.PlainHM(sym.SpaceGroupHMfullStr), ["number"] = sym.SpaceGroupNumber,
                ["hall"] = sym.SpaceGroupHallStr, ["point_group"] = sym.PointGroupHMStr, ["crystal_system"] = sym.CrystalSystemStr,
            },
            ["atoms"] = atoms,
            ["files"] = new JsonObject { ["cif"] = cifPath, ["atoms_csv"] = csvPath },
        };
        var text = $"{name} ({r.RecordKey}): {CrystalCatalog.PlainHM(sym.SpaceGroupHMStr)} (No. {sym.SpaceGroupNumber}), " +
            $"a = {(c.A * 10).ToString("0.####", inv)}, b = {(c.B * 10).ToString("0.####", inv)}, c = {(c.C * 10).ToString("0.####", inv)} Å, " +
            $"α = {(c.Alpha * deg).ToString("0.###", inv)}, β = {(c.Beta * deg).ToString("0.###", inv)}, γ = {(c.Gamma * deg).ToString("0.###", inv)}°, " +
            $"{c.Atoms.Length} atom sites. CIF: {cifPath}";
        return McpToolCatalog.Ok(o2, text, r.Notes);
    }
}
