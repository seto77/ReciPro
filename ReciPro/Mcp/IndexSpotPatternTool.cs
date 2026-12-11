using ModelContextProtocol.Protocol;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace ReciPro.Mcp;

/// <summary>261211Cl 追加: index_spot_pattern (実測の単結晶の回折図形の指数づけと相の同定)。透過波から 2 つの斑点への d と、その 2 本のなす角から、
/// 晶帯軸と斑点の指数を誤差の小さい順に返す。結晶を複数渡せば、どの相が最もよく当てはまるかの順も返す。計算は <see cref="SpotIndexing"/> (マクロと共有)。
/// その場で返す (仕事にしない)。私有の結晶は strict で断る (crystal_geometry と同じ扱い)</summary>
internal static class IndexSpotPatternTool
{
    const int MaxCrystals = 8;

    public static readonly McpToolEntry Tool = new(
        McpToolCatalog.MakeTool("index_spot_pattern", "Index a spot pattern",
            "Index a measured single-crystal diffraction pattern (SAED or similar) and identify the phase. Give the d-spacings of two spots (from the direct beam) and the angle between them; " +
            "optionally the d-spacing of the spot pair's difference vector (g1 - g2) as a check. For each crystal_id, returns candidate zone axes [uvw] with the indices of the two spots, " +
            "the calculated d-spacings and angle, and a score (root mean square of the errors divided by the tolerances; 1 or less means all within the tolerances). " +
            "Solutions related by the Laue-class symmetry are listed once. With several crystal_ids, also ranks the crystals by their best score. " +
            "Spots forbidden by the space group are excluded unless include_forbidden is true (double diffraction can make them appear). " +
            "To convert a measured distance r on the pattern (camera constant L*lambda): d = L*lambda / r. Answers at once (no job).",
            """
            {
              "type": "object",
              "properties": {
                "crystal_ids": { "type": "array", "minItems": 1, "maxItems": 8, "items": { "type": "string", "minLength": 1, "maxLength": 160 }, "description": "Candidate phases." },
                "d1_angstrom": { "type": "number", "exclusiveMinimum": 0, "maximum": 100, "description": "d-spacing of the first spot." },
                "d2_angstrom": { "type": "number", "exclusiveMinimum": 0, "maximum": 100, "description": "d-spacing of the second spot." },
                "angle_deg": { "type": "number", "minimum": 0, "maximum": 180, "description": "Angle between the two spots, seen from the direct beam." },
                "d3_angstrom": { "type": "number", "exclusiveMinimum": 0, "maximum": 100, "description": "Optional: d-spacing of the difference vector g1 - g2 (the distance between the two spots)." },
                "d_tolerance_percent": { "type": "number", "minimum": 0.1, "maximum": 20, "default": 2 },
                "angle_tolerance_deg": { "type": "number", "minimum": 0.1, "maximum": 20, "default": 2 },
                "include_forbidden": { "type": "boolean", "default": false },
                "max_results": { "type": "integer", "minimum": 1, "maximum": 50, "default": 10, "description": "Per crystal." }
              },
              "required": ["crystal_ids", "d1_angstrom", "d2_angstrom", "angle_deg"],
              "additionalProperties": false
            }
            """, readOnly: true, idempotent: true),
        (args, ct) => ValueTask.FromResult(Run(args, ct)),
        ["crystal_ids", "d1_angstrom", "d2_angstrom", "angle_deg", "d3_angstrom", "d_tolerance_percent", "angle_tolerance_deg", "include_forbidden", "max_results"]);

    static CallToolResult Run(McpArgs args, CancellationToken ct)
    {
        var a = args.Raw("crystal_ids");
        if (a.ValueKind != JsonValueKind.Array || a.GetArrayLength() is < 1 or > MaxCrystals || !a.EnumerateArray().All(x => x.ValueKind == JsonValueKind.String))
            throw new McpToolException(new McpError("INVALID_ARGUMENT", $"crystal_ids is an array of 1 to {MaxCrystals} crystal ids.", "/crystal_ids"));
        var ids = a.EnumerateArray().Select(x => x.GetString()).ToList();
        var records = ids.Select((id, i) => CrystalCatalog.Get(id, $"/crystal_ids/{i}")).DistinctBy(r => r.CrystalId).ToList();
        var policy = ResultStore.ReturnPolicy;
        if (policy == "strict" && records.FirstOrDefault(r => r.Origin == "user") is { } u)
            throw new McpToolException(new McpError("WITHHELD_BY_SETTING", "By the user's setting (return_policy strict), values derived from a crystal in a user file stay on this computer.",
                $"/crystal_ids/{records.IndexOf(u)}", Suggestion: "Tell the user; the same search is in the ReciPro macro (Crystal.FindZoneAxes)."));

        foreach (var name in new[] { "d1_angstrom", "d2_angstrom", "angle_deg" })
            if (!args.Has(name)) throw new McpToolException(new McpError("MISSING_ARGUMENT", $"Argument '{name}' is required.", "/" + name));
        double d1 = args.Number("d1_angstrom", 0, 100, double.NaN, minExclusive: true), d2 = args.Number("d2_angstrom", 0, 100, double.NaN, minExclusive: true), angle = args.Number("angle_deg", 0, 180, double.NaN);
        var d3 = args.Has("d3_angstrom") ? args.Number("d3_angstrom", 0, 100, double.NaN, minExclusive: true) : double.NaN;
        var dTol = args.Number("d_tolerance_percent", 0.1, 20, 2) / 100;
        var aTol = args.Number("angle_tolerance_deg", 0.1, 20, 2);
        var forbidden = args.Has("include_forbidden") && args.Raw("include_forbidden").ValueKind == JsonValueKind.True;
        var max = args.Int("max_results", 1, 50, 10);

        var inv = CultureInfo.InvariantCulture;
        string F(double x, string f = "0.###") => x.ToString(f, inv);
        static JsonArray Arr(params int[] v) => [.. v.Select(x => (JsonNode)x)];
        var text = new StringBuilder($"Spots: d1 = {F(d1, "0.####")} Å, d2 = {F(d2, "0.####")} Å, angle {F(angle, "0.##")}°" + (double.IsNaN(d3) ? "" : $", d3 = {F(d3, "0.####")} Å") +
            $"; tolerances {F(dTol * 100, "0.##")} % and {F(aTol, "0.##")}°.\n");
        var crystals = new JsonArray();
        var ranking = new List<(string Id, double Best, int Count)>();
        var notes = new List<McpNote>();
        foreach (var r in records)
        {
            var c = r.CreateCrystal();
            var hex = CrystalGeometry.IsHexagonalAxes(c);
            List<SpotIndexing.Solution> sols;
            try { sols = SpotIndexing.Search(c, d1, d2, angle, dTol, aTol, d3, forbidden, max, ct); }
            catch (ArgumentException e)
            {
                throw new McpToolException(new McpError("INVALID_ARGUMENT", e.Message, "/d1_angstrom", Suggestion: "Check that the d-spacings are in angstrom (not 1/nm or pixels); use spots with larger d-spacings."));
            }
            var list = new JsonArray();
            text.Append($"{r.CrystalId}: ").Append(sols.Count == 0 ? "no solution within the tolerances.\n" : $"{sols.Count} solution(s), best score {F(sols[0].Score, "0.00")}.\n");
            foreach (var s in sols.Take(5))
                text.Append($"  [{s.Zone.U} {s.Zone.V} {s.Zone.W}]: ({s.G1.H} {s.G1.K} {s.G1.L}) {F(s.D1, "0.####")} Å, ({s.G2.H} {s.G2.K} {s.G2.L}) {F(s.D2, "0.####")} Å, {F(s.AngleDeg, "0.##")}°, score {F(s.Score, "0.00")}\n");
            foreach (var s in sols)
            {
                var g3 = (s.G1.H - s.G2.H, s.G1.K - s.G2.K, s.G1.L - s.G2.L);
                var o = new JsonObject
                {
                    ["zone_axis"] = Arr(s.Zone.U, s.Zone.V, s.Zone.W), ["g1"] = Arr(s.G1.H, s.G1.K, s.G1.L), ["g2"] = Arr(s.G2.H, s.G2.K, s.G2.L),
                    ["g1_minus_g2"] = Arr(g3.Item1, g3.Item2, g3.Item3),
                    ["d1_angstrom"] = s.D1, ["d2_angstrom"] = s.D2, ["angle_deg"] = s.AngleDeg, ["d3_angstrom"] = s.D3, ["score"] = s.Score,
                };
                if (hex)
                {
                    var z4 = CrystalGeometry.AxisTo4(s.Zone);
                    var (p1, p2) = (CrystalGeometry.PlaneTo4(s.G1), CrystalGeometry.PlaneTo4(s.G2));
                    o["zone_axis_4"] = Arr(z4.U, z4.V, z4.T, z4.W);
                    o["g1_4"] = Arr(p1.H, p1.K, p1.I, p1.L);
                    o["g2_4"] = Arr(p2.H, p2.K, p2.I, p2.L);
                }
                list.Add(o);
            }
            crystals.Add(new JsonObject { ["crystal_id"] = r.CrystalId, ["solutions"] = list });
            ranking.Add((r.CrystalId, sols.Count > 0 ? sols[0].Score : double.PositiveInfinity, sols.Count));
            notes.AddRange(InputImport.PrivateNotes(r.Notes, r.Origin, policy));
        }
        var ranked = ranking.OrderBy(x => x.Best).ToList();
        if (records.Count > 1)
            text.Append("Ranking by best score: ").Append(string.Join(", ", ranked.Select(x => double.IsFinite(x.Best) ? $"{x.Id} {F(x.Best, "0.00")}" : $"{x.Id} none"))).Append(".\n");
        text.Append("A score is not a proof: check other spots (or a second zone) before concluding; similar cells can fit equally well.");

        var result = new JsonObject
        {
            ["crystals"] = crystals,
            ["ranking"] = new JsonArray([.. ranked.Select(x => (JsonNode)new JsonObject { ["crystal_id"] = x.Id, ["best_score"] = double.IsFinite(x.Best) ? x.Best : null, ["solutions"] = x.Count })]),
            ["conventions"] = "zone_axis = g1 x g2 (indices reduced). Score = sqrt(mean of squared (error / tolerance)) over d1, d2, the angle (and d3 if given); d errors are relative. " +
                "Solutions equivalent under the Laue class (point group plus inversion) are listed once; one representative is shown. Kinematically forbidden spots are excluded unless include_forbidden.",
        };
        return McpToolCatalog.Ok(result, text.ToString().TrimEnd(), [.. notes.Distinct()]);
    }
}
