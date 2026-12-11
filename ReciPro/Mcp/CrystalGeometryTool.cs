using ModelContextProtocol.Protocol;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace ReciPro.Mcp;

/// <summary>261211Cl 追加: crystal_geometry (面と方向の幾何: 面間隔・Bragg 角・消滅則・等価な面と方向・構造因子・角度・晶帯軸)。計算は <see cref="CrystalGeometry"/> (マクロと共有)。
/// 軽いので仕事にせず、その場で返す。私有の結晶では、構造因子は all のときだけ。strict では何も返さない (格子から決まる値も結晶の中身)</summary>
internal static class CrystalGeometryTool
{
    const int MaxItems = 16;

    public static readonly McpToolEntry Tool = new(
        McpToolCatalog.MakeTool("crystal_geometry", "Crystal geometry",
            "Geometry of planes and directions of a crystal_id. For each plane (hkl): d-spacing, |g|, electron Bragg angle, whether the space group forbids the reflection (and the rule), " +
            "the planes equivalent under the Laue class (multiplicity), and the kinematical structure factor F for electrons and X-rays. For each direction [uvw]: repeat length and equivalent directions. " +
            "For every pair: the angle (between plane normals and/or directions; 0° parallel, 180° antiparallel), the zone axis [uvw] of two planes, the plane (hkl) containing two directions, " +
            "and whether a direction lies in a plane. Hexagonal crystals also accept four-index (h k i l) and [u v t w]. Answers at once (no job). " +
            "For crystals from user files, structure factors are returned only if the user's setting allows everything.",
            """
            {
              "type": "object",
              "properties": {
                "crystal_id": { "type": "string", "minLength": 1, "maxLength": 160 },
                "planes": { "type": "array", "maxItems": 16, "description": "Planes (h k l), or (h k i l) for hexagonal crystals.",
                  "items": { "type": "array", "minItems": 3, "maxItems": 4, "items": { "type": "integer", "minimum": -99, "maximum": 99 } } },
                "directions": { "type": "array", "maxItems": 16, "description": "Directions [u v w], or [u v t w] for hexagonal crystals.",
                  "items": { "type": "array", "minItems": 3, "maxItems": 4, "items": { "type": "integer", "minimum": -99, "maximum": 99 } } },
                "voltage_kv": { "type": "number", "minimum": 1, "maximum": 3000, "default": 200, "description": "Accelerating voltage for the electron wavelength and the Bragg angles." }
              },
              "required": ["crystal_id"],
              "additionalProperties": false
            }
            """, readOnly: true, idempotent: true),
        (args, ct) => ValueTask.FromResult(Run(args)),
        ["crystal_id", "planes", "directions", "voltage_kv"]);

    /// <summary>入力の 1 項目。Index3 は計算に使う 3 指数、Four は 4 指数で受けたか (返すときも 4 指数にする)</summary>
    readonly record struct Item(bool IsPlane, (int X, int Y, int Z) Index3, bool Four)
    {
        public int[] Index
        {
            get
            {
                if (!Four) return [Index3.X, Index3.Y, Index3.Z];
                if (IsPlane) { var p = CrystalGeometry.PlaneTo4(Index3); return [p.H, p.K, p.I, p.L]; }
                var d = CrystalGeometry.AxisTo4(Index3);
                return [d.U, d.V, d.T, d.W];
            }
        }
        public string Label => IsPlane ? $"({string.Join(" ", Index)})" : $"[{string.Join(" ", Index)}]";
    }

    static List<Item> Read(McpArgs args, string name, bool isPlane, bool hex)
    {
        var list = new List<Item>();
        if (!args.Has(name)) return list;
        var a = args.Raw(name);
        if (a.ValueKind != JsonValueKind.Array || a.GetArrayLength() > MaxItems)
            throw new McpToolException(new McpError("INVALID_ARGUMENT", $"{name} is an array of at most {MaxItems} indices.", "/" + name));
        foreach (var (x, i) in a.EnumerateArray().Select((x, i) => (x, i)))
        {
            var field = $"/{name}/{i}";
            if (x.ValueKind != JsonValueKind.Array || x.GetArrayLength() is not (3 or 4) || !x.EnumerateArray().All(v => v.ValueKind == JsonValueKind.Number && v.TryGetInt32(out var n) && n is >= -99 and <= 99))
                throw new McpToolException(new McpError("INVALID_ARGUMENT", "Each index is three (or, for hexagonal crystals, four) integers from -99 to 99.", field));
            var v = x.EnumerateArray().Select(e => e.GetInt32()).ToArray();
            (int, int, int) idx;
            if (v.Length == 4)
            {
                if (!hex)
                    throw new McpToolException(new McpError("INVALID_ARGUMENT", "Four-index notation is for hexagonal axes (a = b, α = β = 90°, γ = 120°).", field)); // 261211Cl 変更: a = b も
                var three = isPlane ? CrystalGeometry.PlaneFrom4((v[0], v[1], v[2], v[3])) : CrystalGeometry.AxisFrom4((v[0], v[1], v[2], v[3]));
                idx = three ?? throw new McpToolException(new McpError("INVALID_ARGUMENT",
                    isPlane ? "In (h k i l), i must be −(h + k)." : "In [u v t w], u + v + t must be 0.", field));
            }
            else idx = (v[0], v[1], v[2]);
            if (idx == (0, 0, 0)) throw new McpToolException(new McpError("INVALID_ARGUMENT", "The index 0 0 0 has no direction.", field));
            list.Add(new Item(isPlane, idx, v.Length == 4));
        }
        return list;
    }

    static CallToolResult Run(McpArgs args)
    {
        var r = CrystalCatalog.Get(args.String("crystal_id", 1, 160, required: true));
        var policy = ResultStore.ReturnPolicy;
        if (r.Origin == "user" && policy == "strict")
            throw new McpToolException(new McpError("WITHHELD_BY_SETTING", "By the user's setting (return_policy strict), values derived from a crystal in a user file stay on this computer.", "/crystal_id",
                Suggestion: "Tell the user; the same values are in the ReciPro window (or the Crystal functions of the ReciPro macro)."));
        var withF = r.Origin == "public" || policy == "all";
        var c = r.CreateCrystal();
        const double deg = 180 / Math.PI;
        // var hex = Math.Abs(c.Alpha * deg - 90) < 1e-6 && Math.Abs(c.Beta * deg - 90) < 1e-6 && Math.Abs(c.Gamma * deg - 120) < 1e-6; // 261211Cl 変更前 (codex 査読: a = b を見ていなかった)
        var hex = CrystalGeometry.IsHexagonalAxes(c); // 261211Cl 変更
        var kv = args.Number("voltage_kv", 1, 3000, 200);
        List<Item> items = [.. Read(args, "planes", true, hex), .. Read(args, "directions", false, hex)];
        if (items.Count == 0)
            throw new McpToolException(new McpError("INVALID_ARGUMENT", "Give planes and/or directions.", "/planes"));
        var lambdaNm = UniversalConstants.Convert.EnergyToElectronWaveLength(kv);
        var inv = CultureInfo.InvariantCulture;
        string F(double x, string f = "0.#####") => x.ToString(f, inv);
        static JsonArray Arr(IEnumerable<int> v) => [.. v.Select(x => (JsonNode)x)];
        var text = new StringBuilder();
        text.Append($"{r.CrystalId}, electron wavelength {F(lambdaNm * 1000, "0.####")} pm at {F(kv, "0.###")} kV.\n");

        var planes = new JsonArray();
        var dirs = new JsonArray();
        foreach (var it in items)
        {
            if (it.IsPlane)
            {
                var p = it.Index3;
                var g = CrystalGeometry.G(c, p).Length; // 1/nm
                var d = 1 / g;
                var theta = lambdaNm / (2 * d) <= 1 ? Math.Asin(lambdaNm / (2 * d)) : double.NaN;
                var rule = CrystalGeometry.ExtinctionRule(c, p);
                var eq = CrystalGeometry.EquivalentPlanes(c, p);
                var o = new JsonObject
                {
                    ["plane"] = Arr(it.Index), ["d_angstrom"] = d * 10, ["g_nm_inv"] = g, ["bragg_angle_mrad"] = double.IsFinite(theta) ? theta * 1000 : null,
                    ["forbidden_by"] = rule, ["multiplicity"] = eq.Length,
                    ["equivalents"] = new JsonArray([.. eq.Select(e => (JsonNode)Arr(new Item(true, e, it.Four).Index))]),
                };
                var line = $"{it.Label}: d = {F(d * 10)} Å, |g| = {F(g, "0.####")} nm⁻¹, Bragg angle {(double.IsFinite(theta) ? F(theta * 1000, "0.###") + " mrad" : "none (λ > 2d)")}, multiplicity {eq.Length}" + (rule != null ? $", forbidden ({rule})" : "");
                // if (withF) // 261211Cl 変更前
                if (withF && !CrystalGeometry.InScatteringFactorRange(c, p)) // 261211Cl 追加 (codex 査読): 散乱因子の当てはめの範囲の外では F を返さない
                {
                    o["f_omitted"] = $"sin(theta)/lambda = {F(g / 20, "0.##")} 1/Å is beyond the range of the scattering-factor fits ({CrystalGeometry.MaxS} 1/Å).";
                    line += ", no F (beyond the range of the scattering-factor fits)";
                }
                else if (withF)
                {
                    var fe = CrystalGeometry.StructureFactor(c, p, WaveSource.Electron);
                    var fx = CrystalGeometry.StructureFactor(c, p, WaveSource.Xray);
                    // o["f_electron"] = new JsonObject { ["amplitude_angstrom"] = fe.Magnitude, ["phase_deg"] = fe.Magnitude > 1e-10 ? fe.Phase * deg : 0 }; // 261211Cl 変更前
                    // o["f_xray"] = new JsonObject { ["amplitude_electrons"] = fx.Magnitude, ["phase_deg"] = fx.Magnitude > 1e-10 ? fx.Phase * deg : 0 };
                    o["f_electron"] = new JsonObject { ["amplitude_angstrom"] = fe.Magnitude, ["phase_deg"] = fe.Magnitude > 1e-10 ? fe.Phase * deg : null }; // 261211Cl 変更 (codex 査読): 振幅 0 の位相は決まらないので null
                    o["f_xray"] = new JsonObject { ["amplitude_electrons"] = fx.Magnitude, ["phase_deg"] = fx.Magnitude > 1e-10 ? fx.Phase * deg : null };
                    line += $", |F| electron {F(fe.Magnitude, "0.####")} Å, X-ray {F(fx.Magnitude, "0.###")} e";
                }
                planes.Add(o);
                text.Append(line).Append(".\n");
            }
            else
            {
                var u = it.Index3;
                // var len = CrystalGeometry.R(c, u).Length * 10; // Å // 261211Cl 変更前 (codex 査読: 格子心と約分を考えていなかった。Si [110] で 2 倍)
                var len = CrystalGeometry.RepeatNm(c, u) * 10; // Å。261211Cl 変更: その向きの最短の格子の並進
                var eq = CrystalGeometry.EquivalentAxes(c, u);
                dirs.Add(new JsonObject
                {
                    ["direction"] = Arr(it.Index), ["repeat_angstrom"] = len, ["multiplicity"] = eq.Length,
                    ["equivalents"] = new JsonArray([.. eq.Select(e => (JsonNode)Arr(new Item(false, e, it.Four).Index))]),
                });
                text.Append($"{it.Label}: repeat {F(len)} Å, multiplicity {eq.Length}.\n");
            }
        }

        var pairs = new JsonArray();
        for (int i = 0; i < items.Count; i++)
            for (int j = i + 1; j < items.Count; j++)
            {
                Item a = items[i], b = items[j];
                Vector3DBase va = a.IsPlane ? CrystalGeometry.G(c, a.Index3) : CrystalGeometry.R(c, a.Index3), vb = b.IsPlane ? CrystalGeometry.G(c, b.Index3) : CrystalGeometry.R(c, b.Index3);
                var angle = CrystalGeometry.AngleDeg(va, vb);
                var o = new JsonObject { ["a"] = a.Label, ["b"] = b.Label, ["angle_deg"] = angle };
                var line = $"{a.Label} – {b.Label}: {F(angle, "0.###")}°";
                if (a.IsPlane == b.IsPlane)
                {
                    var x = CrystalGeometry.Cross(a.Index3, b.Index3);
                    if (x != (0, 0, 0))
                    {
                        var common = new Item(!a.IsPlane, x, a.Four || b.Four); // 2 面 → 晶帯軸 (方向)、2 方向 → 面
                        o[a.IsPlane ? "zone_axis" : "common_plane"] = Arr(common.Index);
                        line += a.IsPlane ? $", zone axis {common.Label}" : $", both in plane {common.Label}";
                    }
                }
                else
                {
                    var (p, u) = a.IsPlane ? (a.Index3, b.Index3) : (b.Index3, a.Index3);
                    var inPlane = p.X * u.X + p.Y * u.Y + p.Z * u.Z == 0;
                    o["direction_in_plane"] = inPlane;
                    if (inPlane) line += ", the direction lies in the plane";
                }
                pairs.Add(o);
                text.Append(line).Append(".\n");
            }

        var result = new JsonObject
        {
            ["crystal_id"] = r.CrystalId, ["voltage_kv"] = kv, ["electron_wavelength_pm"] = lambdaNm * 1000,
            ["planes"] = planes, ["directions"] = dirs, ["pairs"] = pairs,
            // ["conventions"] = "Angles between plane normals (reciprocal vectors) and/or directions (lattice vectors); zone axis = (h1 k1 l1) x (h2 k2 l2). Equivalents under the Laue class (point group plus inversion). " +
            //     "F is kinematical, with displacement parameters: electron = sum of electron scattering factors (Kirkland for neutral atoms, Peng for ions), X-ray = sum of X-ray scattering factors without anomalous dispersion.", // 261211Cl 変更前
            ["conventions"] = "Angles between plane normals (reciprocal vectors) and/or directions (lattice vectors); zone axis = (h1 k1 l1) x (h2 k2 l2). Equivalents under the Laue class (point group plus inversion). " +
                "repeat_angstrom = the shortest lattice translation along [uvw], including lattice centring. forbidden_by = the identifier of the space-group extinction rule (e.g. 'F' for the lattice, '4sub1//[100]' for a screw axis). " +
                "F is kinematical, with displacement parameters, the phase for exp(-2 pi i (hx+ky+lz)) with the crystal's origin, and exactly 0 for systematic absences (phase null when |F| = 0): " +
                "electron = sum of electron scattering factors (Kirkland for neutral atoms; Peng's fit for ions, without the 1/s^2 charge term), X-ray = sum of X-ray scattering factors (Waasmaier-Kirfel) without anomalous dispersion. " +
                "F is omitted beyond sin(theta)/lambda = 6 1/Å, the range of the fits.", // 261211Cl 変更 (codex 査読): 周期・消滅則の識別子・位相・イオン・範囲
        };
        if (!withF) text.Append("Structure factors are not returned for crystals from user files (user's setting).");
        return McpToolCatalog.Ok(result, text.ToString().TrimEnd(), InputImport.PrivateNotes(r.Notes, r.Origin, policy));
    }
}
