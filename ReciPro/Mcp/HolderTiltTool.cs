using ModelContextProtocol.Protocol;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace ReciPro.Mcp;

/// <summary>261211Cl 追加: holder_tilt (二軸傾斜ホルダーの傾斜の案内)。今の図形の 2 つの斑点 (指数と画面での向き) か回転行列で今の方位を受け、
/// 目標の晶帯軸 (既定で等価な軸も) へ行く Tilt X・Tilt Y を返す。目標が無ければ、届く低指数の晶帯軸を近い順に。計算は <see cref="HolderTilt"/> (マクロ・画面と共有)。
/// その場で返す。私有の結晶は strict で断る (格子と空間群だけで決まる幾何なので by_origin では返す。index_spot_pattern と同じ)</summary>
internal static class HolderTiltTool
{
    const int MaxTargets = 16;
    /// <summary>参照の斑点の角度の残差の閾値 (度)。超えたら REFERENCE_MISFIT</summary>
    const double MaxMisfitDeg = 3;

    public static readonly McpToolEntry Tool = new(
        McpTools.MakeTool("holder_tilt", "Tilt to a zone axis",
            "Double-tilt holder guide: the Tilt X and Tilt Y that bring a target zone axis along the beam, from the current orientation. Give the current orientation by two spots of the current pattern: their indices (e.g. from index_spot_pattern) and their directions measured on the screen " +
            "(index_spot_pattern returns only the angle between the two spots, not these directions), or by rotation_row_major from the job_result of simulate_saed, together with the current tilts. " +
            "The current pattern should be at (or near) a zone axis, with its spot directions measured on an unmirrored screen frame as in ReciPro (a mirrored camera image reverses the sign of the zone axis, which no residual can detect). " +
            "With targets, each target (as 'requested') and, by default, its equivalent axes under the Laue class (inversion included, so [uvw] and [-u -v -w] both) are listed, reachable ones first, nearest first; " +
            "without targets, the reachable zone axes up to search_max_index (three-index), nearest first. " +
            "Each solution has check spots (up to two non-parallel reflections of that zone not forbidden by the space group, with where they should appear on the screen) to confirm the arrival; intensities are not judged. " +
            "The holder model is that of the TEM holder window of ReciPro's diffraction simulator (Tilt X primary, Tilt Y secondary). tilt_x_direction_deg is the screen direction toward which a positive Tilt X moves the beam over the crystal " +
            "(crystal directions lying that way come onto the beam axis); the Tilt X rotation axis is 90 degrees from it. Calibrate it and tilt_y_polarity for your microscope and camera length. Answers at once (no job).",
            """
            {
              "type": "object",
              "properties": {
                "crystal_id": { "type": "string", "minLength": 1, "maxLength": 160 },
                "reference_spots": { "type": "array", "minItems": 2, "maxItems": 2,
                  "description": "Two spots of the current pattern, 10 to 170 degrees apart: indices and direction on the screen (degrees counterclockwise from +X = right, +Y = up, viewed as in ReciPro's pattern, not mirrored). Their turning sense fixes the sign of the zone axis. If the image is rotated, rotate the spot angles and tilt_x_direction_deg alike.",
                  "items": { "type": "object", "properties": {
                    "hkl": { "type": "array", "minItems": 3, "maxItems": 4, "items": { "type": "integer", "minimum": -99, "maximum": 99 } },
                    "angle_deg": { "type": "number", "minimum": -360, "maximum": 360 } },
                    "required": ["hkl", "angle_deg"], "additionalProperties": false } },
                "current_rotation_row_major": { "type": "array", "minItems": 9, "maxItems": 9, "items": { "type": "number" },
                  "description": "Instead of reference_spots: the crystal orientation (crystal to screen frame) as returned by simulate_saed." },
                "current_tilt_x_deg": { "type": "number", "minimum": -90, "maximum": 90, "default": 0, "description": "Tilt X at which the current orientation holds." },
                "current_tilt_y_deg": { "type": "number", "minimum": -90, "maximum": 90, "default": 0 },
                "tilt_x_direction_deg": { "type": "number", "minimum": -360, "maximum": 360, "default": -29, "description": "Screen direction (degrees counterclockwise from +X) toward which a positive Tilt X moves the beam over the crystal, as 'Direction of Tilt X' in the TEM holder window. The rotation axis of Tilt X is 90 degrees from it." },
                "tilt_y_polarity": { "type": "string", "enum": ["+", "-"], "default": "+", "description": "'+': a positive Tilt Y moves the beam toward tilt_x_direction_deg + 90; '-': toward tilt_x_direction_deg - 90." },
                "tilt_x_limit_deg": { "type": "number", "minimum": 0, "maximum": 90, "default": 30, "description": "Guide value; give your holder's limit." },
                "tilt_y_limit_deg": { "type": "number", "minimum": 0, "maximum": 90, "default": 30 },
                "targets": { "type": "array", "minItems": 1, "maxItems": 16, "description": "Target zone axes [u v w], or [u v t w] for hexagonal axes.",
                  "items": { "type": "array", "minItems": 3, "maxItems": 4, "items": { "type": "integer", "minimum": -99, "maximum": 99 } } },
                "include_equivalent": { "type": "boolean", "default": true, "description": "Also list the axes equivalent under the Laue class (inversion included). Use false when the sign of the axis matters (polar crystals)." },
                "search_max_index": { "type": "integer", "minimum": 1, "maximum": 6, "default": 3, "description": "Without targets: largest |u|, |v|, |w| of the zone axes searched." },
                "max_results": { "type": "integer", "minimum": 1, "maximum": 50, "default": 10, "description": "Per target, or in total without targets." }
              },
              "required": ["crystal_id"],
              "additionalProperties": false
            }
            """, readOnly: true, idempotent: true),
        (args, ct) => ValueTask.FromResult(Run(args)),
        ["crystal_id", "reference_spots", "current_rotation_row_major", "current_tilt_x_deg", "current_tilt_y_deg", "tilt_x_direction_deg", "tilt_y_polarity",
         "tilt_x_limit_deg", "tilt_y_limit_deg", "targets", "include_equivalent", "search_max_index", "max_results"]);

    /// <summary>3 指数か (六方軸なら) 4 指数を 3 指数に。零は誤り</summary>
    static (int, int, int) Index(JsonElement x, string field, bool plane, bool hex)
    {
        if (x.ValueKind != JsonValueKind.Array || x.GetArrayLength() is not (3 or 4) || !x.EnumerateArray().All(v => v.ValueKind == JsonValueKind.Number && v.TryGetInt32(out var n) && n is >= -99 and <= 99))
            throw new McpToolException(new McpError("INVALID_ARGUMENT", "Each index is three (or, for hexagonal axes, four) integers from -99 to 99.", field));
        var v = x.EnumerateArray().Select(e => e.GetInt32()).ToArray();
        (int, int, int) idx;
        if (v.Length == 4)
        {
            if (!hex) throw new McpToolException(new McpError("INVALID_ARGUMENT", "Four-index notation is for hexagonal axes (a = b, α = β = 90°, γ = 120°).", field));
            var three = plane ? CrystalGeometry.PlaneFrom4((v[0], v[1], v[2], v[3])) : CrystalGeometry.AxisFrom4((v[0], v[1], v[2], v[3]));
            idx = three ?? throw new McpToolException(new McpError("INVALID_ARGUMENT", plane ? "In (h k i l), i must be −(h + k)." : "In [u v t w], u + v + t must be 0.", field));
        }
        else idx = (v[0], v[1], v[2]);
        if (idx == (0, 0, 0)) throw new McpToolException(new McpError("INVALID_ARGUMENT", "The index 0 0 0 has no direction.", field));
        return idx;
    }

    static CallToolResult Run(McpArgs args)
    {
        var r = CrystalCatalog.Get(args.String("crystal_id", 1, 160, required: true));
        var policy = ResultStore.ReturnPolicy;
        if (r.Origin == "user" && policy == "strict")
            throw new McpToolException(new McpError("WITHHELD_BY_SETTING", "By the user's setting (return_policy strict), values derived from a crystal in a user file stay on this computer.", "/crystal_id",
                Suggestion: "Tell the user; the same guide is in the ReciPro macro (Dir.HolderTilts) and the TEM holder window."));
        var c = r.CreateCrystal();
        var hex = CrystalGeometry.IsHexagonalAxes(c);
        var inv = CultureInfo.InvariantCulture;
        string F(double x, string f = "0.#") => x.ToString(f, inv);
        static JsonArray Arr(params int[] v) => [.. v.Select(x => (JsonNode)x)];
        int[] axisOut((int U, int V, int W) z) { if (!hex) return [z.U, z.V, z.W]; var a = CrystalGeometry.AxisTo4(z); return [a.U, a.V, a.T, a.W]; }
        int[] planeOut((int H, int K, int L) p) { if (!hex) return [p.H, p.K, p.L]; var a = CrystalGeometry.PlaneTo4(p); return [a.H, a.K, a.I, a.L]; }
        var defaults = new List<(string En, string Ja)>();
        var notes = new List<McpNote>();

        // 今の方位
        var hasSpots = args.Has("reference_spots");
        var hasRot = args.Has("current_rotation_row_major");
        if (hasSpots == hasRot)
            throw new McpToolException(new McpError(hasSpots ? "INVALID_ARGUMENT" : "MISSING_ARGUMENT", "Give the current orientation by either reference_spots or current_rotation_row_major (one of them).", "/reference_spots"));
        Matrix3D current;
        var currentJson = new JsonObject();
        var text = new StringBuilder();
        if (hasSpots)
        {
            var a = args.Raw("reference_spots");
            if (a.ValueKind != JsonValueKind.Array || a.GetArrayLength() != 2)
                throw new McpToolException(new McpError("INVALID_ARGUMENT", "reference_spots is an array of two spots.", "/reference_spots"));
            var spots = a.EnumerateArray().Select((s, i) =>
            {
                var field = $"/reference_spots/{i}";
                if (s.ValueKind != JsonValueKind.Object || !s.TryGetProperty("hkl", out var hkl) || !s.TryGetProperty("angle_deg", out var ang) || s.EnumerateObject().Count() != 2)
                    throw new McpToolException(new McpError("INVALID_ARGUMENT", "Each reference spot is { \"hkl\": [h, k, l], \"angle_deg\": number }.", field));
                return (Hkl: Index(hkl, field + "/hkl", true, hex), Angle: McpArgs.NumberOf(ang, field[1..] + "/angle_deg", -360, 360));
            }).ToArray();
            (Matrix3D Rotation, (int U, int V, int W) Zone, double MisfitDeg) fit;
            try { fit = HolderTilt.FromTwoSpots(c, spots[0].Hkl, spots[0].Angle, spots[1].Hkl, spots[1].Angle); }
            catch (ArgumentException e) { throw new McpToolException(new McpError("INVALID_ARGUMENT", e.Message, "/reference_spots")); }
            current = fit.Rotation;
            currentJson["zone_axis"] = Arr(axisOut(fit.Zone));
            currentJson["reference_misfit_deg"] = fit.MisfitDeg;
            text.Append($"Current zone axis [{string.Join(" ", axisOut(fit.Zone))}] (from the two spots; their measured angle differs from the calculated one by {F(fit.MisfitDeg, "0.##")}°).\n");
            if (Math.Abs(fit.MisfitDeg) > MaxMisfitDeg)
            {
                text.Append("The misfit is large: check the indices of the reference spots (or whether they belong to the same zone pattern) before tilting.\n");
                notes.Add(new McpNote("REFERENCE_MISFIT", $"The measured angle between the reference spots differs from the calculated one by {F(fit.MisfitDeg, "0.##")}° (more than {MaxMisfitDeg}°): the indices or the screen directions may be wrong.",
                    $"基準にした 2 つの回折スポットのなす角は、測定値と計算値の差が {F(fit.MisfitDeg, "0.##")}° で、許容値の {MaxMisfitDeg}° を超えています。スポットの指数と画面上の方向を確認してください。", "/reference_spots"));
            }
        }
        else
        {
            var a = args.Raw("current_rotation_row_major");
            if (a.ValueKind != JsonValueKind.Array || a.GetArrayLength() != 9)
                throw new McpToolException(new McpError("INVALID_ARGUMENT", "current_rotation_row_major is nine numbers.", "/current_rotation_row_major"));
            var e = a.EnumerateArray().Select((x, i) => McpArgs.NumberOf(x, $"current_rotation_row_major/{i}", -1.01, 1.01)).ToArray();
            try { current = HolderTilt.ProperRotation(e); }
            catch (ArgumentException ex) { throw new McpToolException(new McpError("INVALID_ARGUMENT", ex.Message, "/current_rotation_row_major")); }
        }
        // 今のビームの向き (結晶の [uvw]、最大の成分を 1 に)
        var beam = current.Inverse() * new Vector3DBase(0, 0, 1);
        double[] uvw = [c.A_Star * beam, c.B_Star * beam, c.C_Star * beam];
        var m = uvw.Max(Math.Abs);
        currentJson["beam_direction_uvw"] = new JsonArray([.. uvw.Select(x => (JsonNode)Math.Round(x / m, 4))]);

        // ホルダー
        double number(string name, double min, double max, double def, string en, string ja)
        {
            if (!args.Has(name)) defaults.Add((en, ja));
            return args.Number(name, min, max, def);
        }
        var tx0 = number("current_tilt_x_deg", -90, 90, 0, "current Tilt X 0°", "現在の Tilt X 0°");
        var ty0 = number("current_tilt_y_deg", -90, 90, 0, "current Tilt Y 0°", "現在の Tilt Y 0°");
        var dir = number("tilt_x_direction_deg", -360, 360, HolderTilt.DefaultTiltXDirectionDeg,
            $"Tilt X direction {HolderTilt.DefaultTiltXDirectionDeg}° (the TEM holder window's default)", $"Tilt X の方向 {HolderTilt.DefaultTiltXDirectionDeg}° (TEM ホルダーシミュレーションの既定値)");
        var polarity = args.String("tilt_y_polarity", 1, 1, "+");
        if (polarity is not ("+" or "-")) throw new McpToolException(new McpError("INVALID_ARGUMENT", "tilt_y_polarity is \"+\" or \"-\".", "/tilt_y_polarity", Expected: "\"+\" or \"-\""));
        if (!args.Has("tilt_y_polarity")) defaults.Add(("Tilt Y polarity +", "Tilt Y の極性 +"));
        var limX = number("tilt_x_limit_deg", 0, 90, HolderTilt.DefaultLimitDeg, $"Tilt X limit ±{HolderTilt.DefaultLimitDeg}°", $"Tilt X の可動範囲 ±{HolderTilt.DefaultLimitDeg}°");
        var limY = number("tilt_y_limit_deg", 0, 90, HolderTilt.DefaultLimitDeg, $"Tilt Y limit ±{HolderTilt.DefaultLimitDeg}°", $"Tilt Y の可動範囲 ±{HolderTilt.DefaultLimitDeg}°");
        var settings = new HolderTilt.Settings(dir, polarity == "+", limX, limY);
        if (Math.Abs(tx0) > limX || Math.Abs(ty0) > limY)
            notes.Add(new McpNote("CURRENT_TILT_BEYOND_LIMITS", $"The current tilts ({F(tx0)}°, {F(ty0)}°) are beyond the limits (±{F(limX)}°, ±{F(limY)}°); check the limits.",
                $"現在の傾斜角 (Tilt X = {F(tx0)}°、Tilt Y = {F(ty0)}°) が可動範囲 (±{F(limX)}°、±{F(limY)}°) を超えています。ホルダーの可動範囲を確認してください。", "/current_tilt_x_deg"));
        currentJson["tilt_deg"] = new JsonArray(tx0, ty0);
        currentJson["rotation_row_major"] = new JsonArray([.. current.ToArrayRowMajorOrder().Select(x => (JsonNode)x)]);

        if (args.Has("include_equivalent") && args.Raw("include_equivalent").ValueKind is not (JsonValueKind.True or JsonValueKind.False))
            throw new McpToolException(new McpError("INVALID_ARGUMENT", "include_equivalent is true or false.", "/include_equivalent", Expected: "boolean"));
        var equivalent = !args.Has("include_equivalent") || args.Raw("include_equivalent").ValueKind == JsonValueKind.True;
        var max = args.Int("max_results", 1, 50, 10);

        JsonObject sol(HolderTilt.Solution s)
        {
            var o = new JsonObject
            {
                ["zone_axis"] = Arr(axisOut(s.Zone)), ["tilt_deg"] = new JsonArray(s.TiltXDeg, s.TiltYDeg), ["change_deg"] = new JsonArray(s.ChangeXDeg, s.ChangeYDeg),
                ["angle_from_current_deg"] = s.AngleFromCurrentDeg, ["reachable"] = s.Reachable,
            };
            o["check_spots"] = new JsonArray([.. HolderTilt.CheckSpots(c, s.Rotation, s.Zone).Select(k => (JsonNode)new JsonObject
                { ["hkl"] = Arr(planeOut(k.Hkl)), ["d_angstrom"] = k.DNm * 10, ["screen_angle_deg"] = k.ScreenAngleDeg })]);
            o["rotation_row_major"] = new JsonArray([.. s.Rotation.ToArrayRowMajorOrder().Select(x => (JsonNode)x)]);
            return o;
        }
        string line(HolderTilt.Solution s)
        {
            var k = HolderTilt.CheckSpots(c, s.Rotation, s.Zone);
            return $"  [{string.Join(" ", axisOut(s.Zone))}]: Tilt X {F(s.TiltXDeg)}°, Tilt Y {F(s.TiltYDeg)}° (change {F(s.ChangeXDeg)}°, {F(s.ChangeYDeg)}°), {F(s.AngleFromCurrentDeg)}° away" +
                (s.Reachable ? "" : ", beyond the limits") + (k.Count > 0 ? "; check " + string.Join(" and ", k.Select(q => $"({string.Join(" ", planeOut(q.Hkl))}) at {F(q.ScreenAngleDeg)}°")) + " on the screen" : "") + "\n";
        }
        static IEnumerable<HolderTilt.Solution> order(IEnumerable<HolderTilt.Solution> x) => x.OrderBy(s => !s.Reachable).ThenBy(s => s.AngleFromCurrentDeg).ThenBy(s => Math.Abs(s.ChangeXDeg) + Math.Abs(s.ChangeYDeg));

        var result = new JsonObject { ["current"] = currentJson };
        if (args.Has("targets"))
        {
            if (args.Has("search_max_index"))
                throw new McpToolException(new McpError("INVALID_ARGUMENT", "search_max_index is for a search without targets; give one of them.", "/search_max_index"));
            var a = args.Raw("targets");
            if (a.ValueKind != JsonValueKind.Array || a.GetArrayLength() is < 1 or > MaxTargets)
                throw new McpToolException(new McpError("INVALID_ARGUMENT", $"targets is an array of 1 to {MaxTargets} zone axes.", "/targets"));
            var targets = new JsonArray();
            foreach (var (x, i) in a.EnumerateArray().Select((x, i) => (x, i)))
            {
                var (u, v, w) = Index(x, $"/targets/{i}", false, hex);
                var t = CrystalOrientation.Reduce(u, v, w);
                var zones = equivalent ? CrystalGeometry.EquivalentAxes(c, t) : [t];
                var sols = order(HolderTilt.Solve(c, current, tx0, ty0, settings, zones)).ToList();
                var requested = sols.First(x => x.Zone == t); // 261211Cl 追加 (codex 査読): 指定した符号の軸の解は件数の上限に関わらず返す
                var reach = sols.Count(s => s.Reachable);
                text.Append($"Target [{string.Join(" ", axisOut(t))}]" + (equivalent ? $" and equivalents ({zones.Length} axes, {reach} reachable)" : reach > 0 ? "" : " (beyond the limits)") + ":\n");
                foreach (var s in sols.Take(Math.Min(max, 5))) text.Append(line(s));
                targets.Add(new JsonObject
                {
                    ["target"] = Arr(axisOut(t)), ["requested"] = sol(requested), ["equivalent_axes"] = zones.Length, ["reachable"] = reach,
                    ["solutions"] = new JsonArray([.. sols.Take(max).Select(s => (JsonNode)sol(s))]),
                });
            }
            result["targets"] = targets;
        }
        else
        {
            var n = args.Int("search_max_index", 1, 6, 3);
            if (!args.Has("search_max_index")) defaults.Add(("search_max_index 3", "検索する晶帯軸の指数の上限 3"));
            var all = HolderTilt.Solve(c, current, tx0, ty0, settings, HolderTilt.LowIndexAxes(n));
            var sols = order(all.Where(s => s.Reachable)).ToList();
            text.Append($"Reachable zone axes with indices up to {n}: {sols.Count} of {all.Count}, nearest first:\n");
            foreach (var s in sols.Take(Math.Min(max, 10))) text.Append(line(s));
            if (sols.Count == 0) text.Append("  none within the limits.\n");
            result["zone_axes"] = new JsonArray([.. sols.Take(max).Select(s => (JsonNode)sol(s))]);
            result["reachable"] = sols.Count;
        }
        result["holder"] = new JsonObject { ["tilt_x_direction_deg"] = dir, ["tilt_y_polarity"] = polarity, ["tilt_x_limit_deg"] = limX, ["tilt_y_limit_deg"] = limY };
        text.Append("Tilt in small steps and confirm with the check spot; the result is only as good as the calibration of the Tilt X direction (it depends on the camera length) and the Tilt Y polarity.");
        result["conventions"] = "Screen frame: +X right, +Y up, +Z toward the viewer (electrons travel along -Z); angles on the screen are counterclockwise from +X. " +
            "Holder rotation H = Rz(phi) Ry(tilt_x) Rx(s tilt_y) Rz(phi)^-1 with phi = tilt_x_direction_deg and s = -1 for polarity '+', +1 for '-' (the TEM holder window of ReciPro); " +
            "the crystal orientation is H^-1 N, N being the orientation at zero tilt. A zone axis is reached when it points along +Z (toward the viewer); [uvw] and [-u -v -w] are different targets. " +
            "With reference_spots, the zone axis pointing to the viewer is g1 x g2 if g2 is counterclockwise from g1 (else g2 x g1), and the in-plane rotation is the circular mean of the rotations each spot requires. " +
            "tilt_x_direction_deg is where a positive Tilt X moves the beam over the crystal (the Tilt X rotation axis is 90 degrees from it); a positive Tilt Y moves it toward tilt_x_direction_deg + 90 for polarity '+' and - 90 for '-'. " +
            "angle_from_current_deg is the angle between the current beam direction (beam_direction_uvw, pointing to the viewer) and the target axis in the crystal; solutions are ordered by it, then by the tilt change. " +
            "reachable means the target tilts lie within the given limits in this ideal model (eucentric holder, no lens rotation between the stage and the screen beyond tilt_x_direction_deg). " +
            "check_spots are the shortest reflections of the zone not forbidden by the space group (indices up to 6), not judged for intensity. Spot angles from a mirrored image give the opposite zone-axis sign; rotating the spot angles and tilt_x_direction_deg alike leaves the answer unchanged.";

        if (defaults.Count > 0)
            notes.Add(new McpNote("DEFAULT_APPLIED", "Defaults used: " + string.Join(", ", defaults.Select(d => d.En)) + ".", "次の項目には既定値を使用しました: " + string.Join("、", defaults.Select(d => d.Ja)) + "。"));
        notes.AddRange(Disclosure.PrivateNotes(r.Notes, r.Origin, policy));
        return McpTools.Ok(result, text.ToString().TrimEnd(), [.. notes.Distinct()]);
    }
}
