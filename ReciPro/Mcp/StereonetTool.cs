using ModelContextProtocol.Protocol;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using Kind = Crystallography.StereonetProjection.Kind;

namespace ReciPro.Mcp;

/// <summary>261218Cl 追加: stereonet (結晶のステレオ投影)。面の極・方向を Wulff (等角) か Schmidt (等積) で投影し、図 (PNG) と座標を返す。
/// 計算は <see cref="StereonetProjection"/> (核、マクロ Dir.StereonetPosition と共有)。その場で返す。
/// 開示: 格子と空間群だけで決まる幾何なので、私有の結晶でも by_origin なら座標は返す (holder_tilt と同じ)。図は説明書の約束 (by_origin では図を返さない) に従い all のときだけ。strict は断る。
/// 設計の査読: .project-guidance/reports/codex2_261218_mcp_stereo_traj/a1.md</summary>
internal static class StereonetTool
{
    const int MaxItems = 16, MaxPoles = 1000, MaxGreatCircles = 12, MaxAnglePoles = 8;

    static string IndexSchema(string what) =>
        $$"""{ "type": "object", "description": {{JsonSerializer.Serialize(what)}}, "properties": { "direction": { "type": "array", "minItems": 3, "maxItems": 4, "items": { "type": "integer", "minimum": -99, "maximum": 99 } }, "plane": { "type": "array", "minItems": 3, "maxItems": 4, "items": { "type": "integer", "minimum": -99, "maximum": 99 } } }, "additionalProperties": false }""";

    public static readonly McpToolEntry Tool = new(
        McpTools.MakeTool("stereonet", "Stereographic projection",
            "Stereographic projection (stereonet) of a crystal_id: poles of planes (h k l) and directions [u v w] projected on a Wulff net (equal-angle, default) or a Schmidt net (equal-area), " +
            "returned as a picture with labels and as coordinates. Choose the center of the projection (a direction or a plane normal; default [0 0 1]) and, optionally, which direction points up. " +
            "Give planes and/or directions to plot (include_equivalent adds the symmetry-equivalent ones), and/or max_index to plot every plane (or direction) with indices up to that value, as in a standard projection; " +
            "great_circles draws the zone circle of a direction (the planes of that zone lie on it) or the trace of a plane. " +
            "Without planes, directions, max_index or great_circles, the planes up to index 2 are plotted. Hexagonal crystals also accept (h k i l) and [u v t w], and are labelled that way. " +
            "Answers at once (no job). Use crystal_geometry for d-spacings, structure factors and forbidden reflections (a pole is a direction, not a reflection: (1 0 0) and (2 0 0) share one pole).",
            $$"""
            {
              "type": "object",
              "properties": {
                "crystal_id": { "type": "string", "minLength": 1, "maxLength": 160 },
                "center": {{IndexSchema("The direction (\"direction\": [u v w]) or plane normal (\"plane\": [h k l]) at the center of the projection, pointing to the viewer. Default {\"direction\": [0, 0, 1]}.")}},
                "up": {{IndexSchema("Which way is up in the picture (a direction or a plane normal; its component perpendicular to the center is used). Default: the c axis [0 0 1] projected on the picture, or the b axis [0 1 0] when the center is along c.")}},
                "planes": { "type": "array", "maxItems": 16, "description": "Planes (h k l) whose poles to plot, or (h k i l) for hexagonal crystals.",
                  "items": { "type": "array", "minItems": 3, "maxItems": 4, "items": { "type": "integer", "minimum": -99, "maximum": 99 } } },
                "directions": { "type": "array", "maxItems": 16, "description": "Directions [u v w] to plot, or [u v t w] for hexagonal crystals.",
                  "items": { "type": "array", "minItems": 3, "maxItems": 4, "items": { "type": "integer", "minimum": -99, "maximum": 99 } } },
                "include_equivalent": { "type": "boolean", "default": false, "description": "Also plot the planes and directions equivalent under the Laue class (inversion included, so (h k l) and (-h -k -l) both)." },
                "max_index": { "type": "integer", "minimum": 0, "maximum": 4, "description": "Plot every plane (or direction, by fill) whose three indices are within ±max_index (irreducible indices only). 0 = none." },
                "fill": { "type": "string", "enum": ["planes", "directions"], "default": "planes", "description": "What max_index fills." },
                "great_circles": { "type": "array", "maxItems": 12, "description": "Great circles to draw: {\"direction\": [u v w]} = the zone circle of that direction (planes of the zone lie on it); {\"plane\": [h k l]} = the trace of that plane (directions in the plane lie on it).",
                  "items": {{IndexSchema("A direction or a plane.")}} },
                "projection": { "type": "string", "enum": ["wulff", "schmidt"], "default": "wulff", "description": "wulff: stereographic (equal-angle) projection; schmidt: equal-area projection." },
                "hemisphere": { "type": "string", "enum": ["upper", "both"], "default": "upper", "description": "upper: only poles on the viewer's side (requested ones on the far side are listed as omitted); both: far-side poles too, drawn as open symbols at their mirror position (z reversed), as in ReciPro's stereonet window." },
                "net": { "type": "boolean", "default": true, "description": "Draw the net (10° grid) behind the poles." },
                "labels": { "type": "string", "enum": ["auto", "all", "requested", "none"], "default": "auto", "description": "auto: requested poles always, the others where they do not overlap." }
              },
              "required": ["crystal_id"],
              "additionalProperties": false
            }
            """, readOnly: true, idempotent: true),
        (args, ct) => ValueTask.FromResult(Run(args)),
        ["crystal_id", "center", "up", "planes", "directions", "include_equivalent", "max_index", "fill", "great_circles", "projection", "hemisphere", "net", "labels"]);

    /// <summary>3 指数か (六方軸なら) 4 指数を 3 指数に。零は誤り</summary>
    internal static (int, int, int) Index(JsonElement x, string field, bool plane, bool hex) // 261218Cl 変更: kikuchi_map も使う (旧 static)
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

    /// <summary>{"direction": [...]} か {"plane": [...]} の 1 つ</summary>
    static (Kind Kind, (int, int, int) Index) Ref(JsonElement x, string field, bool hex)
    {
        // 261230Cl 変更前
        // if (x.ValueKind != JsonValueKind.Object || x.EnumerateObject().Count() != 1)
        //     throw new McpToolException(new McpError("INVALID_ARGUMENT", "Give one of {\"direction\": [u, v, w]} or {\"plane\": [h, k, l]}.", field));
        // var p = x.EnumerateObject().First();
        // if (p.Name is not ("direction" or "plane"))
        //     throw new McpToolException(new McpError("INVALID_ARGUMENT", "Give one of {\"direction\": [u, v, w]} or {\"plane\": [h, k, l]}.", field));
        if (x.ValueKind != JsonValueKind.Object || x.EnumerateObject().ToArray() is not [{ Name: "direction" or "plane" } p]) // 261230Cl 変更
            throw new McpToolException(new McpError("INVALID_ARGUMENT", "Give one of {\"direction\": [u, v, w]} or {\"plane\": [h, k, l]}.", field));
        var plane = p.Name == "plane";
        return (plane ? Kind.Plane : Kind.Direction, Index(p.Value, $"{field}/{p.Name}", plane, hex));
    }

    static CallToolResult Run(McpArgs args)
    {
        var r = CrystalCatalog.Get(args.String("crystal_id", 1, 160, required: true));
        var policy = ResultStore.ReturnPolicy;
        if (r.Origin == "user" && policy == "strict")
            throw new McpToolException(new McpError("WITHHELD_BY_SETTING", "By the user's setting (return_policy strict), values derived from a crystal in a user file stay on this computer.", "/crystal_id",
                Suggestion: "Tell the user; the same projection is in ReciPro's stereonet window (or the macro Dir.StereonetPosition)."));
        var withImage = r.Origin == "public" || policy == "all";
        var c = r.CreateCrystal();
        var hex = CrystalGeometry.IsHexagonalAxes(c);
        var inv = CultureInfo.InvariantCulture;
        string F(double x, string f = "0.#") => x.ToString(f, inv);
        var notes = new List<McpNote>();
        var defaults = new List<(string En, string Ja)>();

        int[] out4(Kind k, (int X, int Y, int Z) i)
        {
            if (!hex) return [i.X, i.Y, i.Z];
            if (k == Kind.Plane) { var p = CrystalGeometry.PlaneTo4(i); return [p.H, p.K, p.I, p.L]; }
            var d = CrystalGeometry.AxisTo4(i); return [d.U, d.V, d.T, d.W];
        }
        string label(Kind k, (int, int, int) i) => (k == Kind.Plane ? "(" : "[") + string.Join(" ", out4(k, i)) + (k == Kind.Plane ? ")" : "]");
        static JsonArray Arr(IEnumerable<int> v) => [.. v.Select(x => (JsonNode)x)];
        JsonObject refJson(Kind k, (int X, int Y, int Z) i)
        {
            var o = new JsonObject { [k == Kind.Plane ? "plane" : "direction"] = Arr([i.X, i.Y, i.Z]) };
            if (hex) o["index4"] = Arr(out4(k, i));
            return o;
        }

        // 中心・上
        (Kind Kind, (int, int, int) Index) center = args.Has("center") ? Ref(args.Raw("center"), "/center", hex) : (Kind.Direction, (0, 0, 1));
        if (!args.Has("center")) defaults.Add(("center [0 0 1]", "投影の中心 [0 0 1]"));
        (Kind Kind, (int, int, int) Index)? upRef = args.Has("up") ? Ref(args.Raw("up"), "/up", hex) : null;
        StereonetProjection.Frame frame;
        (int U, int V, int W)? upAuto;
        try { (frame, upAuto) = StereonetProjection.MakeFrame(c, StereonetProjection.Vector(c, center.Kind, center.Index), upRef is { } u ? StereonetProjection.Vector(c, u.Kind, u.Index) : null); }
        catch (ArgumentException e) { throw new McpToolException(new McpError("INVALID_ARGUMENT", e.Message, "/up")); }

        var schmidt = args.String("projection", 1, 10, "wulff") switch
        {
            "wulff" => false, "schmidt" => true,
            _ => throw new McpToolException(new McpError("INVALID_ARGUMENT", "projection is \"wulff\" or \"schmidt\".", "/projection", Expected: "\"wulff\" or \"schmidt\"")),
        };
        var both = args.String("hemisphere", 1, 10, "upper") switch
        {
            "upper" => false, "both" => true,
            _ => throw new McpToolException(new McpError("INVALID_ARGUMENT", "hemisphere is \"upper\" or \"both\".", "/hemisphere", Expected: "\"upper\" or \"both\"")),
        };
        bool flag(string name, bool def)
        {
            if (!args.Has(name)) return def;
            var k = args.Raw(name).ValueKind;
            if (k is not (JsonValueKind.True or JsonValueKind.False)) throw new McpToolException(new McpError("INVALID_ARGUMENT", $"{name} is true or false.", "/" + name, Expected: "boolean"));
            return k == JsonValueKind.True;
        }
        var equivalent = flag("include_equivalent", false);
        var drawNet = flag("net", true);
        var labelMode = args.String("labels", 1, 10, "auto");
        if (labelMode is not ("auto" or "all" or "requested" or "none"))
            throw new McpToolException(new McpError("INVALID_ARGUMENT", "labels is \"auto\", \"all\", \"requested\" or \"none\".", "/labels"));

        // 極
        var requested = new List<(Kind, (int, int, int))>();
        foreach (var (arg, kind) in new[] { ("planes", Kind.Plane), ("directions", Kind.Direction) })
        {
            if (!args.Has(arg)) continue;
            var a = args.Raw(arg);
            if (a.ValueKind != JsonValueKind.Array || a.GetArrayLength() > MaxItems)
                throw new McpToolException(new McpError("INVALID_ARGUMENT", $"{arg} is an array of at most {MaxItems} indices.", "/" + arg));
            foreach (var (x, i) in a.EnumerateArray().Select((x, i) => (x, i)))
                requested.Add((kind, Index(x, $"/{arg}/{i}", kind == Kind.Plane, hex)));
        }
        var circles = new List<(Kind Kind, (int, int, int) Index)>();
        if (args.Has("great_circles"))
        {
            var a = args.Raw("great_circles");
            if (a.ValueKind != JsonValueKind.Array || a.GetArrayLength() > MaxGreatCircles)
                throw new McpToolException(new McpError("INVALID_ARGUMENT", $"great_circles is an array of at most {MaxGreatCircles} items.", "/great_circles"));
            foreach (var (x, i) in a.EnumerateArray().Select((x, i) => (x, i)))
                circles.Add(Ref(x, $"/great_circles/{i}", hex));
        }
        var fill = args.String("fill", 1, 12, "planes") switch
        {
            "planes" => Kind.Plane, "directions" => Kind.Direction,
            _ => throw new McpToolException(new McpError("INVALID_ARGUMENT", "fill is \"planes\" or \"directions\".", "/fill")),
        };
        if (args.Has("fill") && !args.Has("max_index"))
            throw new McpToolException(new McpError("INVALID_ARGUMENT", "fill selects what max_index plots; give max_index too.", "/fill"));
        int maxIndex;
        if (args.Has("max_index")) maxIndex = args.Int("max_index", 0, 4, 0);
        else if (requested.Count == 0 && circles.Count == 0) { maxIndex = 2; defaults.Add(("all planes up to index 2", "各指数の絶対値が 2 以下のすべての面")); }
        else maxIndex = 0;
        if (!args.Has("projection")) defaults.Add(("Wulff net (equal-angle)", "等角投影 (ウルフネット)"));
        if (!args.Has("hemisphere")) defaults.Add(("upper hemisphere", "上半球"));

        var poles = StereonetProjection.Collect(c, requested, equivalent, maxIndex, fill);
        if (poles.Count > MaxPoles)
            throw new McpToolException(new McpError("TOO_MANY_POLES", $"{poles.Count} poles exceed the limit of {MaxPoles}.", "/max_index", Suggestion: "Lower max_index or plot fewer planes and directions."));
        // var projected = poles.Select(p => (Pole: p, Vec: StereonetProjection.Vector(c, p.Kind, p.Index), Pt: StereonetProjection.Project(frame, StereonetProjection.Vector(c, p.Kind, p.Index), schmidt))).ToList(); // 261230Cl 変更前
        var projected = poles.Select(p => (Pole: p, Vec: StereonetProjection.Vector(c, p.Kind, p.Index)))
            .Select(x => (x.Pole, x.Vec, Pt: StereonetProjection.Project(frame, x.Vec, schmidt))).ToList(); // 261230Cl 変更: 同じベクトルを 2 度作らない
        var omitted = projected.Where(x => !x.Pt.Upper && x.Pole.Explicit).ToList();
        var shown = both ? projected : [.. projected.Where(x => x.Pt.Upper)];
        if (!both && omitted.Count > 0)
            notes.Add(new McpNote("POLES_ON_FAR_SIDE", $"{omitted.Count} requested pole(s) lie on the far hemisphere and are not drawn: {string.Join(", ", omitted.Take(8).Select(x => label(x.Pole.Kind, x.Pole.Index)))}{(omitted.Count > 8 ? ", …" : "")}. Use hemisphere \"both\" to show them as open symbols.",
                $"指定した極のうち {omitted.Count} 個は表示対象と反対側の半球にあるため、省略しました: {string.Join("、", omitted.Take(8).Select(x => label(x.Pole.Kind, x.Pole.Index)))}{(omitted.Count > 8 ? "、…" : "")}。hemisphere に \"both\" を指定すると、反対側の半球の極も白抜きで表示します。"));
        var circleVecs = circles.Select(x => StereonetProjection.Vector(c, x.Kind, x.Index)).ToList();
        // 大円の法線: 方向 [uvw] の晶帯の大円は [uvw] に垂直、面 (hkl) の跡は g に垂直
        // JsonArray onCircles(Vector3DBase v) => [.. circleVecs.Select((n, i) => (n, i)).Where(x => StereonetProjection.OnGreatCircle(v, x.n)).Select(x => (JsonNode)x.i)]; // 261230Cl 変更前: 呼び出しが 1 か所なので下へ展開した

        // 出力
        var poleJson = new JsonArray();
        foreach (var (p, v, pt) in shown)
        {
            var o = refJson(p.Kind, p.Index);
            o["x"] = Math.Round(pt.X, 6); o["y"] = Math.Round(pt.Y, 6);
            o["angle_from_center_deg"] = Math.Round(pt.AngleFromCenterDeg, 4);
            o["azimuth_deg"] = pt.AzimuthDeg is { } az ? Math.Round(az, 4) : null;
            o["hemisphere"] = Math.Abs(pt.AngleFromCenterDeg - 90) <= StereonetProjection.EquatorToleranceDeg ? "equator" : pt.Upper ? "upper" : "lower";
            if (p.Explicit) o["requested"] = new JsonArray([.. p.Requested.Select(q => (JsonNode)Arr(out4(p.Kind, q)))]);
            // var on = onCircles(v); // 261230Cl 変更前
            JsonArray on = [.. circleVecs.Select((n, i) => (n, i)).Where(x => StereonetProjection.OnGreatCircle(v, x.n)).Select(x => (JsonNode)x.i)]; // 261230Cl 変更: この極が載る大円の番号
            if (on.Count > 0) o["on_great_circles"] = on;
            poleJson.Add(o);
        }
        var circleJson = new JsonArray([.. circles.Select((x, i) =>
        {
            var o = refJson(x.Kind, x.Index);
            o["id"] = i;
            o["meaning"] = x.Kind == Kind.Direction ? "zone circle (planes of this zone)" : "trace of the plane (directions in it)";
            o["pole_angle_from_center_deg"] = Math.Round(StereonetProjection.Project(frame, circleVecs[i], schmidt).AngleFromCenterDeg, 4);
            return (JsonNode)o;
        })]);
        var explicitPoles = projected.Where(x => x.Pole.Explicit).ToList();
        var angles = new JsonArray();
        if (explicitPoles.Count is >= 2 and <= MaxAnglePoles)
            for (int i = 0; i < explicitPoles.Count; i++)
                for (int j = i + 1; j < explicitPoles.Count; j++)
                    angles.Add(new JsonObject
                    {
                        ["a"] = label(explicitPoles[i].Pole.Kind, explicitPoles[i].Pole.Index), ["b"] = label(explicitPoles[j].Pole.Kind, explicitPoles[j].Pole.Index),
                        ["angle_deg"] = Math.Round(CrystalGeometry.AngleDeg(explicitPoles[i].Vec, explicitPoles[j].Vec), 4),
                    });

        var upText = upRef is { } ur ? label(ur.Kind, ur.Index) + " (given)" : $"[{upAuto!.Value.U} {upAuto.Value.V} {upAuto.Value.W}] ({(upAuto == (0, 0, 1) ? "auto: the c axis" : "auto: the b axis, since the center is along c")})";
        var result = new JsonObject
        {
            ["projection"] = schmidt ? "schmidt" : "wulff",
            ["hemisphere"] = both ? "both" : "upper",
            ["center"] = refJson(center.Kind, center.Index),
            ["up_reference"] = upRef is { } u2 ? refJson(u2.Kind, u2.Index) : refJson(Kind.Direction, upAuto!.Value),
            ["up_source"] = upRef is null ? (upAuto == (0, 0, 1) ? "auto_c_axis" : "auto_b_axis") : "given",
            ["rotation_row_major"] = new JsonArray([.. frame.RotationRowMajor.Select(x => (JsonNode)Math.Round(x, 9))]),
            ["poles"] = poleJson,
            ["great_circles"] = circleJson,
        };
        if (angles.Count > 0) result["angles"] = angles;
        if (omitted.Count > 0 && !both) result["omitted_poles"] = new JsonArray([.. omitted.Select(x => (JsonNode)refJson(x.Pole.Kind, x.Pole.Index))]);
        result["conventions"] = "Picture frame: x right, y up, the center pointing to the viewer (right = up × center). x and y are on the unit circle of the projection (the primitive circle). " +
            "Wulff (stereographic, equal-angle): (x, y)/(1 + z); Schmidt (equal-area): (x, y)/sqrt(1 + z), for unit vectors (x, y, z) in the picture frame. " +
            "A plane is plotted by its normal (the reciprocal vector h a* + k b* + l c*), a direction by u a + v b + w c; indices are reduced to the smallest integers, keeping the sign. " +
            "Far-side poles (hemisphere both) are drawn at the position of (x, y, -z), open symbols. azimuth_deg is counterclockwise from right (null at the center). " +
            "rotation_row_major maps the crystal's Cartesian frame (as in simulate_saed's rotation) to the picture frame; note that simulate_saed chooses its in-plane rotation by another rule, so the same zone axis can appear rotated. " +
            "A pole lies on a great circle when perpendicular to the circle's axis: for a zone circle [u v w], planes with h u + k v + l w = 0.";

        // 本文
        // var name = c.Name?.Trim(); // 261220Cl 変更前: 利用者のファイルの結晶の名前が、図を返さない設定でも文に出ていた
        var name = withImage ? c.Name?.Trim() : "the crystal"; // 261220Cl 変更 (codex2 a32 §1-1)
        var text = new StringBuilder();
        text.Append($"Stereographic projection ({(schmidt ? "Schmidt net, equal-area" : "Wulff net, equal-angle")}) of {name}, {(both ? "both hemispheres" : "upper hemisphere")}: center {label(center.Kind, center.Index)}, up toward {upText}.\n");
        text.Append($"{shown.Count} pole(s) drawn" + (maxIndex > 0 ? $", including all {(fill == Kind.Plane ? "planes" : "directions")} with indices up to {maxIndex}" : "") + ".\n");
        foreach (var x in explicitPoles.Where(x => both || x.Pt.Upper).Take(12))
            text.Append($"  {label(x.Pole.Kind, x.Pole.Index)}: {F(x.Pt.AngleFromCenterDeg, "0.##")}° from the center" + (x.Pt.AzimuthDeg is { } az ? $", azimuth {F(az, "0.#")}°" : "") + (x.Pt.Upper ? "" : " (far side)") + "\n");
        foreach (var a in angles.Take(10))
            text.Append($"  Angle {a!["a"]}–{a["b"]}: {F((double)a["angle_deg"]!, "0.##")}°\n");
        for (int i = 0; i < circles.Count; i++)
        {
            var on = shown.Where(x => x.Pole.Explicit && StereonetProjection.OnGreatCircle(x.Vec, circleVecs[i])).Select(x => label(x.Pole.Kind, x.Pole.Index)).ToList();
            text.Append($"  Great circle {i} ({(circles[i].Kind == Kind.Direction ? "zone of " : "trace of ")}{label(circles[i].Kind, circles[i].Index)})" + (on.Count > 0 ? ": " + string.Join(", ", on) + " lie on it" : "") + "\n");
        }

        IEnumerable<ContentBlock> extra = null;
        if (withImage)
        {
            var title = $"{name}  {(schmidt ? "Schmidt (equal-area)" : "Wulff (equal-angle)")}  center {label(center.Kind, center.Index)}";
            var png = Draw(shown, circles, circleVecs, frame, schmidt, both, drawNet, labelMode, label, title, $"up {(upRef is { } u3 ? label(u3.Kind, u3.Index) : $"[{upAuto!.Value.U} {upAuto.Value.V} {upAuto.Value.W}]")}");
            extra = [ImageContentBlock.FromBytes(png, "image/png")];
        }
        else
            notes.Add(new McpNote("IMAGE_WITHHELD", "The picture is not returned for a crystal from a user file under the user's setting (return_policy by_origin); the coordinates are returned. ReciPro's stereonet window draws it on this computer.",
                "自分の CIF ファイルから読み込んだ結晶なので、return_policy (by_origin) の設定により、図は AI アシスタントに渡していません (極の投影座標は渡しています)。図は ReciPro のステレオネットで表示できます。"));
        if (defaults.Count > 0)
            notes.Add(new McpNote("DEFAULT_APPLIED", "Defaults used: " + string.Join(", ", defaults.Select(d => d.En)) + ".", "次の項目には既定値を使用しました: " + string.Join("、", defaults.Select(d => d.Ja)) + "。"));
        notes.AddRange(Disclosure.PrivateNotes(r.Notes.Where(x => !x.Code.StartsWith("ADP_")), r.Origin, policy)); // 変位パラメータ (温度因子) の注記は、この結果に関わらないので渡さない
        return McpTools.Ok(result, text.ToString().TrimEnd(), [.. notes.Distinct()], extra);
    }

    #region 図
    /// <summary>図 (論理 320×350、3 倍で描く)。網・大円・極 (面 = 丸、方向 = 四角、向こう側は白抜き)・指数 (負は数字の上に線)</summary>
    static byte[] Draw(List<(StereonetProjection.Pole Pole, Vector3DBase Vec, StereonetProjection.Point Pt)> shown, List<(Kind Kind, (int, int, int) Index)> circles, List<Vector3DBase> circleVecs,
        StereonetProjection.Frame frame, bool schmidt, bool both, bool drawNet, string labelMode, Func<Kind, (int, int, int), string> label, string title, string subtitle)
    {
        const float W = 320, H = 350, top = 34, R = 140;
        var S = SaedCalculation.Scale;
        using var bmp = new Bitmap((int)(W * S), (int)(H * S));
        using var g = SaedCalculation.Begin(bmp);
        using var font = new Font("Segoe UI", 7.5f, GraphicsUnit.Point);
        using var fontSmall = new Font("Segoe UI", 5.5f, GraphicsUnit.Point);
        using var fontLabel = new Font("Segoe UI", 5f, GraphicsUnit.Point);
        using var ink = new SolidBrush(SaedCalculation.Ink);
        using var ink2 = new SolidBrush(SaedCalculation.Ink2);
        g.DrawString(title, font, ink, 6, 4);
        g.DrawString(subtitle, fontSmall, ink2, 6, 18);
        float cx = W / 2, cy = top + R + 4;
        PointF P(double x, double y) => new(cx + (float)(x * R), cy - (float)(y * R));

        if (drawNet)
        {
            using var netPen = new Pen(SaedCalculation.Grid, 0.35f);
            foreach (var line in StereonetProjection.Net(schmidt))
                g.DrawLines(netPen, [.. line.Select(p => P(p.X, p.Y))]);
        }
        using (var primitive = new Pen(SaedCalculation.Ink, 0.8f)) g.DrawEllipse(primitive, cx - R, cy - R, 2 * R, 2 * R);
        using (var cross = new Pen(SaedCalculation.Ink2, 0.5f)) { g.DrawLine(cross, cx - 3, cy, cx + 3, cy); g.DrawLine(cross, cx, cy - 3, cx, cy + 3); }

        var blue = ColorTranslator.FromHtml("#257de0");
        using (var circlePen = new Pen(blue, 0.9f))
        using (var circlePenLower = new Pen(blue, 0.7f) { DashStyle = DashStyle.Dash })
            for (int i = 0; i < circles.Count; i++)
            {
                g.DrawLines(circlePen, [.. StereonetProjection.GreatCircle(frame, circleVecs[i], schmidt).Select(p => P(p.X, p.Y))]);
                if (both) g.DrawLines(circlePenLower, [.. StereonetProjection.GreatCircle(frame, circleVecs[i], schmidt, lower: true).Select(p => P(p.X, p.Y))]);
            }

        var orange = ColorTranslator.FromHtml("#d9531e");
        var used = new List<RectangleF>();
        // 指定の極を後に (上に) 描き、指数は指定の極から先に場所を取る
        var order = shown.OrderBy(x => x.Pole.Explicit).ThenBy(x => x.Pt.Upper).ToList();
        foreach (var (p, _, pt) in order)
        {
            var q = P(pt.X, pt.Y);
            var r = p.Explicit ? 2.6f : 1.7f;
            var col = p.Kind == Kind.Plane ? SaedCalculation.Ink : orange;
            using var brush = new SolidBrush(col);
            using var pen = new Pen(col, 0.7f);
            if (p.Kind == Kind.Plane)
            {
                if (pt.Upper) g.FillEllipse(brush, q.X - r, q.Y - r, 2 * r, 2 * r); else g.DrawEllipse(pen, q.X - r * 1.25f, q.Y - r * 1.25f, 2.5f * r, 2.5f * r);
            }
            else
            {
                if (pt.Upper) g.FillRectangle(brush, q.X - r, q.Y - r, 2 * r, 2 * r); else g.DrawRectangle(pen, q.X - r * 1.25f, q.Y - r * 1.25f, 2.5f * r, 2.5f * r);
            }
            used.Add(new RectangleF(q.X - r, q.Y - r, 2 * r, 2 * r));
        }
        if (labelMode != "none")
            foreach (var (p, _, pt) in shown.OrderByDescending(x => x.Pole.Explicit).ThenBy(x => x.Pt.AngleFromCenterDeg))
            {
                if (labelMode == "requested" && !p.Explicit) continue;
                var q = P(pt.X, pt.Y);
                var r = p.Explicit ? 2.6f : 1.7f;
                var size = MeasureIndex(g, label(p.Kind, p.Index), fontLabel);
                var rect = new RectangleF(q.X + r + 0.6f, q.Y - size.Height / 2, size.Width, size.Height);
                if (labelMode == "auto" && !p.Explicit && used.Any(u => u.IntersectsWith(rect))) continue;
                used.Add(rect);
                using var brush = new SolidBrush(p.Kind == Kind.Plane ? SaedCalculation.Ink : orange);
                DrawIndex(g, label(p.Kind, p.Index), fontLabel, brush, rect.X, rect.Y);
            }
        // 凡例
        var ly = cy + R + 8;
        g.FillEllipse(ink, 8, ly + 2, 4, 4); g.DrawString("plane (pole)", fontSmall, ink2, 14, ly - 1);
        using (var ob = new SolidBrush(orange)) g.FillRectangle(ob, 74, ly + 2, 4, 4);
        g.DrawString("direction", fontSmall, ink2, 80, ly - 1);
        if (both) g.DrawString("open: far side", fontSmall, ink2, 130, ly - 1);
        if (circles.Count > 0) using (var bp = new Pen(blue, 0.9f)) { g.DrawLine(bp, 200, ly + 4, 212, ly + 4); g.DrawString("great circle", fontSmall, ink2, 214, ly - 1); }
        return SaedCalculation.Png(bmp);
    }

    /// <summary>"(1 -1 0)" のような指数を、空白を詰め (10 以上の数があるときは空白を残す)、負の数は数字の上に線を引く形にする。線を引く文字の範囲も返す</summary>
    static (string Text, List<CharacterRange> Bars) Compact(string text)
    {
        var parts = text[1..^1].Split(' ');
        var wide = parts.Any(s => s.TrimStart('-').Length > 1);
        var sb = new StringBuilder(text[..1]);
        var bars = new List<CharacterRange>();
        for (int i = 0; i < parts.Length; i++)
        {
            if (wide && i > 0) sb.Append(' ');
            var digits = parts[i].TrimStart('-');
            if (parts[i].StartsWith('-')) bars.Add(new CharacterRange(sb.Length, digits.Length));
            sb.Append(digits);
        }
        return (sb.Append(text[^1..]).ToString(), bars);
    }

    /// <summary>指数を描く。線の位置は文字の範囲を測って決める (文字を 1 つずつ描いて足すと、測った幅と描いた幅がずれる)</summary>
    internal static void DrawIndex(Graphics g, string text, Font font, Brush brush, float x, float y) // 261218Cl 変更: kikuchi_map も使う (旧 static)
    {
        var (s, bars) = Compact(text);
        using var fmt = new StringFormat(StringFormat.GenericTypographic);
        g.DrawString(s, font, brush, x, y, fmt);
        if (bars.Count == 0) return;
        fmt.SetMeasurableCharacterRanges([.. bars]);
        var h = g.MeasureString(s, font, PointF.Empty, fmt).Height;
        using var pen = new Pen(brush, 0.4f);
        foreach (var region in g.MeasureCharacterRanges(s, font, new RectangleF(x, y, 1000, 100), fmt))
        {
            using (region)
            {
                var r = region.GetBounds(g);
                var by = y + h * 0.17f;
                g.DrawLine(pen, r.Left + 0.25f, by, r.Right - 0.25f, by);
            }
        }
    }

    internal static SizeF MeasureIndex(Graphics g, string text, Font font) // 261218Cl 変更: kikuchi_map も使う (旧 static)
    {
        var s = g.MeasureString(Compact(text).Text, font, PointF.Empty, StringFormat.GenericTypographic);
        return new SizeF(s.Width + 0.5f, s.Height);
    }
    #endregion
}
