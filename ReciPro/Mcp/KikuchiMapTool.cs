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

namespace ReciPro.Mcp;

/// <summary>261218Cl 追加: kikuchi_map (TEM の菊池図)。晶帯軸のまわりの菊池帯を平らなスクリーンへの心射投影で描き、近くの晶帯軸と、中心と共通の面 (どの帯に沿って傾けるか) を返す。
/// 計算は核の <see cref="KikuchiMap"/>。向きは simulate_saed と同じ (zone が見る人の方、up_hkl の法線が上)。その場で返す。
/// 開示: 公開の結晶と all は運動学の |F|² で選び、図も返す。私有の結晶の by_origin は格子と空間群だけの経路 (構造因子を計算しない) で数値だけ返す。strict は断る。
/// 設計の査読: .project-guidance/reports/codex2_261218_mcp_stereo_traj/a4.md</summary>
internal static class KikuchiMapTool
{
    const double DefaultVoltageKv = 200, DefaultFieldDeg = 10, DefaultGMax = 10;
    const int DefaultFamilies = 12, MaxRequestedZones = 12, ZoneLabels = 10;

    public static readonly McpToolEntry Tool = new(
        McpTools.MakeTool("kikuchi_map", "Kikuchi map",
            "Kikuchi map of a crystal_id for TEM orientation work: the Kikuchi bands around a zone axis, drawn as on the flat screen (gnomonic projection; same orientation as simulate_saed: zone toward the viewer, up_hkl's normal up), " +
            "with the nearby zone axes, the angle and direction to each, and the plane it shares with the center (tilt along that band to reach it). " +
            "Bands are the reflections ±g; each band is chosen by its family (equivalent under the Laue class). weighting 'kinematical' picks the families with the largest kinematical |F|² and shades the lines by it; " +
            "'geometry' uses only the lattice and the space-group extinctions (smallest |g| first); 'auto' (default) is kinematical, or geometry for a crystal from a user file under the user's privacy setting. " +
            "Line intensity and bright/dark contrast of real Kikuchi bands (dynamical, thickness, absorption) are not computed. " +
            "Pass rotation_row_major (and a target zone) to holder_tilt as current_rotation_row_major to get the holder tilts, after matching the in-plane rotation to the real pattern. " +
            "Answers at once (no job).",
            """
            {
              "type": "object",
              "properties": {
                "crystal_id": { "type": "string", "minLength": 1, "maxLength": 160 },
                "zone": { "type": "array", "items": { "type": "integer", "minimum": -999, "maximum": 999 }, "minItems": 3, "maxItems": 4, "default": [0, 0, 1],
                          "description": "Zone axis at the center [u,v,w], or [U,V,T,W] for hexagonal axes (U+V+T=0). Points to the viewer; electrons travel along -Z." },
                "up_hkl": { "type": "array", "items": { "type": "integer", "minimum": -999, "maximum": 999 }, "minItems": 3, "maxItems": 3,
                            "description": "Plane (hkl) whose normal points up in the map; must satisfy hu+kv+lw=0. Omitted: the same rule as simulate_saed and the ReciPro window." },
                "voltage_kv": { "type": "number", "minimum": 10, "maximum": 1000, "default": 200 },
                "field_deg": { "type": "number", "minimum": 1, "maximum": 40, "default": 10, "description": "Half width of the square map: the angle from the center to the middle of an edge (the corners are farther)." },
                "g_max_nm_inv": { "type": "number", "minimum": 2, "maximum": 20, "default": 10, "description": "Largest |g| (1/nm) of the reflections considered (d ≥ 1/g_max)." },
                "max_families": { "type": "integer", "minimum": 0, "maximum": 60, "default": 12, "description": "Number of band families drawn (0 = every family within g_max); all bands of a chosen family that reach the map are drawn." },
                "weighting": { "type": "string", "enum": ["auto", "kinematical", "geometry"], "default": "auto" },
                "zones": { "type": "array", "maxItems": 12, "description": "Zone axes to mark and report in any case (target zones), [u,v,w] or [U,V,T,W].",
                           "items": { "type": "array", "minItems": 3, "maxItems": 4, "items": { "type": "integer", "minimum": -99, "maximum": 99 } } },
                "labels": { "type": "string", "enum": ["auto", "all", "none"], "default": "auto", "description": "auto: the center, given zones and the nearest zones, and band indices where they do not overlap." }
              },
              "required": ["crystal_id"],
              "additionalProperties": false
            }
            """, readOnly: true, idempotent: true),
        (args, ct) => ValueTask.FromResult(Run(args, ct)),
        ["crystal_id", "zone", "up_hkl", "voltage_kv", "field_deg", "g_max_nm_inv", "max_families", "weighting", "zones", "labels"]);

    static CallToolResult Run(McpArgs args, System.Threading.CancellationToken ct)
    {
        var r = CrystalCatalog.Get(args.String("crystal_id", 1, 160, required: true));
        var policy = ResultStore.ReturnPolicy;
        if (r.Origin != "public" && policy == "strict") // 由来が増えても公開のもの以外は断る (codex2 a5 §1-4)
            throw new McpToolException(new McpError("WITHHELD_BY_SETTING", "By the user's setting (return_policy strict), values derived from a crystal in a user file stay on this computer.", "/crystal_id",
                Suggestion: "Tell the user; the Kikuchi lines can be drawn in ReciPro's diffraction simulator."));
        var full = r.Origin == "public" || policy == "all";
        var notes = new List<McpNote>();
        var defaults = new List<(string En, string Ja)>();
        var inv = CultureInfo.InvariantCulture;
        string F(double x, string f = "0.##") => x.ToString(f, inv);

        // 条件
        var (zoneIn, axis, upIn) = SaedCalculation.ReadOrientation(args, r, notes, (en, ja) => defaults.Add((en, ja)));
        var voltage = args.Number("voltage_kv", 10, 1000, double.NaN);
        if (double.IsNaN(voltage)) { voltage = DefaultVoltageKv; defaults.Add(($"accelerating voltage {DefaultVoltageKv} kV", $"加速電圧 {DefaultVoltageKv} kV")); }
        var field = args.Number("field_deg", 1, 40, double.NaN);
        if (double.IsNaN(field)) { field = DefaultFieldDeg; defaults.Add(($"field ±{DefaultFieldDeg}°", $"視野 ±{DefaultFieldDeg}°")); }
        var gMax = args.Number("g_max_nm_inv", 2, 20, DefaultGMax);
        var maxFamilies = args.Int("max_families", 0, 60, -1);
        if (maxFamilies < 0) { maxFamilies = DefaultFamilies; defaults.Add(($"{DefaultFamilies} band families", $"菊池バンドを表示する面族の数 {DefaultFamilies}")); }
        var weightingIn = args.String("weighting", 1, 16, "auto");
        if (weightingIn is not ("auto" or "kinematical" or "geometry"))
            throw new McpToolException(new McpError("INVALID_ARGUMENT", "weighting is \"auto\", \"kinematical\" or \"geometry\".", "/weighting"));
        if (weightingIn == "kinematical" && !full)
            throw new McpToolException(new McpError("WITHHELD_BY_SETTING", "By the user's setting (return_policy by_origin), structure factors of a crystal in a user file are not used for a returned result.", "/weighting",
                Suggestion: "Use weighting \"geometry\" (lattice and space group only), or tell the user."));
        var kinematical = weightingIn == "kinematical" || (weightingIn == "auto" && full);
        var labelMode = args.String("labels", 1, 8, "auto");
        if (labelMode is not ("auto" or "all" or "none"))
            throw new McpToolException(new McpError("INVALID_ARGUMENT", "labels is \"auto\", \"all\" or \"none\".", "/labels"));

        var c = r.CreateCrystal();
        var hex = CrystalGeometry.IsHexagonalAxes(c);
        var requested = new List<(int U, int V, int W)>();
        if (args.Has("zones"))
        {
            var a = args.Raw("zones");
            if (a.ValueKind != JsonValueKind.Array || a.GetArrayLength() > MaxRequestedZones)
                throw new McpToolException(new McpError("INVALID_ARGUMENT", $"zones is an array of at most {MaxRequestedZones} directions.", "/zones"));
            foreach (var (x, i) in a.EnumerateArray().Select((x, i) => (x, i)))
                requested.Add(StereonetTool.Index(x, $"/zones/{i}", false, hex));
        }

        var (rotation, up) = CrystalOrientation.FromZoneAxis(c, axis, upIn == null ? default : (upIn[0], upIn[1], upIn[2]));
        var lambda = UniversalConstants.Convert.EnergyToElectronWaveLength(voltage);
        KikuchiMap.Result res;
        try
        {
            res = KikuchiMap.Compute(c, rotation, new KikuchiMap.Options(lambda, field, gMax, maxFamilies, kinematical ? KikuchiMap.Weighting.Kinematical : KikuchiMap.Weighting.Geometry,
                CenterZone: axis, RequestedZones: requested), ct);
        }
        catch (ArgumentException e)
        {
            throw new McpToolException(new McpError("TOO_MANY_REFLECTIONS", e.Message, "/g_max_nm_inv", Suggestion: "Lower g_max_nm_inv or field_deg, or use weighting \"geometry\" (the unit cell is large)."));
        }

        // 指数の書き方 (六方軸は 4 指数)
        string P((int H, int K, int L) p) => hex ? $"({p.H} {p.K} {-(p.H + p.K)} {p.L})" : $"({p.H} {p.K} {p.L})";
        string D((int U, int V, int W) d) { if (!hex) return $"[{d.U} {d.V} {d.W}]"; var q = CrystalGeometry.AxisTo4(d); return $"[{q.U} {q.V} {q.T} {q.W}]"; }
        static JsonArray Arr(params int[] v) => [.. v.Select(x => (JsonNode)x)];
        JsonArray PA((int H, int K, int L) p) => hex ? Arr(p.H, p.K, -(p.H + p.K), p.L) : Arr(p.H, p.K, p.L);
        JsonArray DA((int U, int V, int W) d) { if (!hex) return Arr(d.U, d.V, d.W); var q = CrystalGeometry.AxisTo4(d); return Arr(q.U, q.V, q.T, q.W); }
        static string Toward(double? az) => az is not { } a ? "at the center" : ((int)Math.Round(((a % 360) + 360) % 360 / 45) % 8) switch
        {
            0 => "right", 1 => "upper right", 2 => "up", 3 => "upper left", 4 => "left", 5 => "lower left", 6 => "down", _ => "lower right",
        };

        var bands = new JsonArray([.. res.Bands.Select(b =>
        {
            var o = new JsonObject
            {
                ["hkl"] = PA(b.Index), ["family_hkl"] = PA(b.Family), ["d_nm"] = Math.Round(b.DNm, 6), ["g_nm_inv"] = Math.Round(b.GNmInv, 5),
                ["bragg_mrad"] = Math.Round(b.BraggRad * 1000, 4), ["band_width_deg"] = Math.Round(2 * b.BraggRad * 180 / Math.PI, 4),
                ["normal_xyz"] = new JsonArray(Math.Round(b.Normal.X, 9), Math.Round(b.Normal.Y, 9), Math.Round(b.Normal.Z, 9)),
                ["trace_distance_deg"] = Math.Round(b.TraceDistanceDeg, 4), ["trace_in_frame"] = b.TraceInFrame, ["visible_edges"] = b.VisibleEdges,
            };
            if (b.RelativeF2 is { } rel) o["relative_f2"] = double.Parse(rel.ToString("G6", inv), inv); // 有効 6 桁 (小数 6 桁では弱い帯が 0 になる。codex2 a5 §1-3)
            return (JsonNode)o;
        })]);
        var zones = new JsonArray([.. res.Zones.Select(z =>
        {
            var o = new JsonObject
            {
                ["uvw"] = DA(z.Index), ["kind"] = z.Kind,
                ["gnomonic_x"] = double.IsNaN(z.X) ? null : Math.Round(z.X, 7), ["gnomonic_y"] = double.IsNaN(z.Y) ? null : Math.Round(z.Y, 7), // 画面と平行なら null
                ["angle_from_center_deg"] = Math.Round(z.AngleFromCenterDeg, 4), ["azimuth_deg"] = z.AzimuthDeg is { } az ? Math.Round(az, 3) : null, ["in_frame"] = z.InFrame,
                ["trace_count"] = z.Traces.Length, ["band_hkls"] = new JsonArray([.. z.Bands.Select(b => (JsonNode)PA(b))]),
            };
            if (z.CommonPlane is { } cp) { o["common_plane_hkl"] = PA(cp); o["common_band_hkls"] = new JsonArray([.. z.CommonBands.Select(b => (JsonNode)PA(b))]); }
            if (z.Requested is { } rq) { o["requested_uvw"] = DA(rq); o["antipode_used"] = z.AntipodeUsed; } // 指定どおりの指数と、反対の向きを描いたか (codex2 a5 §1-2)
            return (JsonNode)o;
        })]);
        var rot = new[] { rotation.E11, rotation.E12, rotation.E13, rotation.E21, rotation.E22, rotation.E23, rotation.E31, rotation.E32, rotation.E33 };
        var result = new JsonObject
        {
            ["crystal_id"] = r.CrystalId, ["zone_used"] = DA(axis), ["up_hkl_used"] = Arr(up.H, up.K, up.L),
            ["voltage_kv"] = voltage, ["wavelength_nm"] = Math.Round(lambda, 8), ["field_deg"] = field, ["g_max_nm_inv"] = gMax, ["max_families"] = maxFamilies,
            ["weighting"] = kinematical ? "kinematical" : "geometry",
            ["rotation_row_major"] = new JsonArray([.. rot.Select(x => (JsonNode)Math.Round(x, 12))]),
            ["candidate_families"] = res.CandidateFamilies, ["selected_families"] = res.SelectedFamilies,
            ["bands_truncated"] = res.BandsTruncated, ["zones_truncated"] = res.ZonesTruncated,
            ["bands"] = bands, ["zones"] = zones,
            ["conventions"] = "Map frame: x right, y up, the zone axis toward the viewer; electrons travel along -z to a flat screen at unit distance (camera length 1). " +
                "gnomonic_x, gnomonic_y are the screen coordinates (tan of the angle along each axis); the map is the square |x|, |y| <= tan(field_deg). " +
                "A zone axis r (rotated, r_z > 0) is at (-r_x/r_z, -r_y/r_z), the same side as in simulate_saed. For a band with unit normal n (normal_xyz, rotated): trace n_x x + n_y y - n_z = 0 (a straight line), " +
                "edges n_x x + n_y y - n_z = ±sin(theta_B) sqrt(1 + x^2 + y^2), sin(theta_B) = lambda |g| / 2 (lambda in nm, |g| in 1/nm, no 2 pi). " +
                "A band is ±g; a family is the bands equivalent under the Laue class; (2 0 0) and (4 0 0) share the trace but not the width. A zone axis lies on the trace of every plane with h u + k v + l w = 0. " +
                "kind: center, requested, intersection (traces of two or more chosen bands meet there), along_center_trace (one chosen trace, shared with the center). " +
                // "A requested zone axis keeps the indices as given in requested_uvw; antipode_used true means the given direction points away from the viewer and uvw (its opposite) is drawn; a requested axis parallel to the screen has null coordinates and angle_from_center_deg 90. " + // 261218Cl 変更前
                "requested_uvw is the requested direction, written in this map's index notation (reduced; four indices for hexagonal axes); antipode_used true means it points away from the viewer and the map coordinates use uvw, its opposite. " + // 261218Cl 変更 (codex2 a6 §1-2 B・C)
                "angle_from_center_deg and azimuth_deg always refer to uvw. A requested axis parallel to the screen has null coordinates and angle_from_center_deg 90. " +
                "common_plane_hkl contains both the center and that zone axis (tilting along its trace moves from one to the other); common_band_hkls are the chosen bands on that trace (an extinct lowest order is not drawn). " +
                "azimuth_deg is counterclockwise from right. relative_f2 = kinematical |F|^2 / the largest one (kinematical weighting only; used to choose and shade, not the Kikuchi intensity). " +
                "rotation_row_major maps the crystal's Cartesian frame to the map frame, as in simulate_saed.",
        };

        // 本文
        var name = full ? c.Name?.Trim() : "the crystal";
        var text = new StringBuilder();
        text.Append($"Kikuchi map of {name} around {D(axis)} (up {P(up)}), {F(voltage, "0.#")} kV (λ = {F(lambda * 1000, "0.###")} pm), field ±{F(field, "0.#")}°: " +
            $"{res.Bands.Length} band(s) of {res.SelectedFamilies} famil{(res.SelectedFamilies == 1 ? "y" : "ies")}, chosen by {(kinematical ? "kinematical |F|²" : "lattice and space group only (smallest |g| first)")}.\n");
        var famOrder = res.Bands.Select(b => b.Family).Distinct().Take(8).ToList();
        if (famOrder.Count > 0)
            text.Append("  Families: " + string.Join(", ", famOrder.Select(f =>
            {
                var b = res.Bands.First(x => x.Family == f);
                return "{" + P(f)[1..^1] + "}" + $" (width {F(2 * b.BraggRad * 180 / Math.PI, "0.###")}°" + (b.RelativeF2 is { } rr ? $", relative |F|² {F(rr, "G3")}" : "") + ")";
            })) + (res.SelectedFamilies > famOrder.Count ? ", …" : "") + ".\n");
        // 図に届く族が求めた数より少ないとき (例: Si [001] ±10° に届くのは 4 族だけ)。黙っていると取りこぼしに見える
        if (maxFamilies > 0 && res.SelectedFamilies < maxFamilies && !res.BandsTruncated)
            text.Append($"  All {res.SelectedFamilies} eligible famil{(res.SelectedFamilies == 1 ? "y" : "ies")} within |g| ≤ {F(gMax, "0.#")} nm⁻¹ {(res.SelectedFamilies == 1 ? "is" : "are")} shown (the limit is {maxFamilies}); raise field_deg or g_max_nm_inv to include more.\n");
        var near = res.Zones.Where(z => z.Kind != "center" && z.InFrame).OrderBy(z => z.AngleFromCenterDeg).Take(6).ToList();
        foreach (var z in res.Zones.Where(z => z.Requested != null && !near.Contains(z))) near.Add(z); // 指定は必ず (中心と同じ軸の指定も)
        foreach (var z in near)
        {
            var asked = z.Requested is { } rq && (z.AntipodeUsed || z.Kind == "center") ? $"{D(rq)} (requested): " : "";
            if (z.Kind == "center") { text.Append($"  {asked}this is the center axis{(z.AntipodeUsed ? $" (its opposite direction {D(z.Index)} faces the viewer)" : "")}.\n"); continue; }
            if (double.IsNaN(z.X)) { text.Append($"  {D(z.Index)}: 90° from the center, perpendicular to the beam (parallel to the screen); not on the map.\n"); continue; }
            text.Append($"  {asked}{D(z.Index)}{(z.AntipodeUsed ? " (map coordinates use the opposite direction)" : "")}: {F(z.AngleFromCenterDeg)}° {Toward(z.AzimuthDeg)}" + (z.InFrame ? "" : " (outside the map)"));
            if (z.CommonPlane is { } cp)
                text.Append($"; shares the plane {P(cp)} with the center" + (z.CommonBands.Length > 0 ? $", along band {string.Join(" / ", z.CommonBands.Select(P))}" : " (no chosen band on that trace)"));
            text.Append(z.Traces.Length switch { 0 => "; no chosen trace passes through it.\n", 1 => "; one chosen trace passes through it.\n", var k => $"; {k} chosen traces meet there.\n" });
        }

        IEnumerable<ContentBlock> extra = null;
        if (full)
        {
            var title = $"{name}  Kikuchi map  {D(axis)}";
            var sub = $"{F(voltage, "0.#")} kV  ±{F(field, "0.#")}°  up {P(up)}  {res.SelectedFamilies} families ({(kinematical ? "contrast scaled by |F|" : "geometry")})";
            extra = [ImageContentBlock.FromBytes(Draw(res, labelMode, P, D, title, sub, kinematical), "image/png")];
        }
        else
            notes.Add(new McpNote("IMAGE_WITHHELD", "The map is not returned for a crystal from a user file under the user's setting (return_policy by_origin); the band and zone-axis geometry is returned. ReciPro's diffraction simulator draws Kikuchi lines on this computer.",
                "自分の CIF ファイルから読み込んだ結晶なので、return_policy (by_origin) の設定により、図は AI アシスタントに渡していません (菊池バンドと晶帯軸の位置は渡しています)。菊池線は ReciPro の回折シミュレータで表示できます。"));
        notes.Add(kinematical
            ? new McpNote("KINEMATICAL_ONLY", "Bands were chosen from the largest kinematical |F|², and the lines are darker for larger |F| (weak bands are kept visible); the intensity and bright/dark contrast of real Kikuchi bands (dynamical, thickness, absorption) are not computed. Some bands absent kinematically can appear weakly by multiple scattering.",
                "運動学的な |F|² が大きい面族から菊池バンドを選び、|F| が大きいほど線を濃く表示しています (弱いバンドも見えるように調整しています)。動力学的回折、試料厚さ、吸収による実際のバンドの強度や明暗は計算していません。運動学的に禁制となる反射のバンドが、多重散乱によって弱く見えることがあります。")
            : new McpNote("GEOMETRY_ONLY", "Bands were chosen from the lattice and the space-group extinctions only (smallest |g| first); bands whose structure factor vanishes for the actual atom positions can be included.",
                "格子定数と空間群の消滅則だけに基づき、|g| の小さい順に菊池バンドを選びました。原子配列によって構造因子が 0 になる反射のバンドも含まれることがあります。"));
        foreach (var z in res.Zones.Where(z => z.Requested != null))
        {
            if (double.IsNaN(z.X))
                notes.Add(new McpNote("REQUESTED_ZONE_PARALLEL", $"The requested zone axis {D(z.Requested!.Value)} is perpendicular to the beam (parallel to the screen), 90° from the center; it is listed without map coordinates.",
                    $"指定した晶帯軸 {D(z.Requested!.Value)} は入射ビームに垂直で、図の中心から 90° の方向にあります。図の平面に投影できないため、座標を付けずに一覧に載せています。"));
            else if (z.AntipodeUsed)
                notes.Add(new McpNote("REQUESTED_ZONE_REVERSED", $"The requested zone axis {D(z.Requested!.Value)} points away from the viewer; the map coordinates and the angles use the opposite direction {D(z.Index)} (the same zone; the sign matters for polar crystals and for holder_tilt).",
                    $"指定した晶帯軸 {D(z.Requested!.Value)} は観察者と反対側を向いているため、座標と角度は逆方向の {D(z.Index)} について示しています (晶帯としては同じです)。極性をもつ結晶を扱う場合や holder_tilt を使う場合は、方向の符号に注意してください。"));
        }
        // 261218Cl 追加 (codex2 a6 §1-2 A): 同じ軸を二度 (同じ向き・反対の向き・倍の指数で) 指定したとき。図では一つにまとめ、最初の指定を採る
        for (int j = 1; j < requested.Count; j++)
            if (requested.Take(j).Where(q => q != (0, 0, 0) && requested[j] != (0, 0, 0)).FirstOrDefault(q => CrystalGeometry.Cross(q, requested[j]) == (0, 0, 0)) is var first && first != default)
                notes.Add(new McpNote("DUPLICATE_ZONE_AXIS", $"The zone axes {D(first)} and {D(requested[j])} are the same axis; it is listed once, with the first one as requested_uvw.",
                    $"{D(first)} と {D(requested[j])} は同じ晶帯軸を表すため、1 件にまとめました。requested_uvw には、最初に指定された指数を記録しています。"));
        if (res.BandsTruncated)
            notes.Add(new McpNote("BANDS_TRUNCATED", "Some families were left out to keep the number of bands within the limit; lower max_families or field_deg.", "菊池バンドの表示数が上限に達したため、一部の面族を省略しました。max_families または field_deg を小さくしてください。"));
        if (res.ZonesTruncated)
            notes.Add(new McpNote("ZONES_TRUNCATED", "More zone axes meet in the map than are listed; the ones with more traces and nearer the center are listed.", "図の範囲には、一覧に載せたもの以外にも晶帯軸があります。交差する菊池バンドが多く、図の中心に近いものを優先して載せました。"));
        if (defaults.Count > 0)
            notes.Add(new McpNote("DEFAULT_APPLIED", "Defaults used: " + string.Join(", ", defaults.Select(d => d.En)) + ".", "次の項目には既定値を使用しました: " + string.Join("、", defaults.Select(d => d.Ja)) + "。"));
        // 変位パラメータの注記は運動学の |F|² のときだけ関わる。幾何だけのときは渡さない
        notes.AddRange(Disclosure.PrivateNotes(r.Notes.Where(x => kinematical || !x.Code.StartsWith("ADP_")), r.Origin, policy));
        return McpTools.Ok(result, text.ToString().TrimEnd(), [.. notes.Distinct()], extra);
    }

    #region 図
    /// <summary>図 (論理 340×376、3 倍で描く)。度の目盛り・帯の両縁 (濃淡 ∝ |F|)・面の跡 (破線)・晶帯軸 (丸、中心は十字)・指数</summary>
    static byte[] Draw(KikuchiMap.Result res, string labelMode, Func<(int H, int K, int L), string> P, Func<(int U, int V, int W), string> D, string title, string subtitle, bool kinematical)
    {
        const float W = 340, H = 376, top = 34, R = 150;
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
        double T = res.Tan;
        PointF Pt(double x, double y) => new(cx + (float)(x / T * R), cy - (float)(y / T * R));
        var frame = new RectangleF(cx - R, cy - R, 2 * R, 2 * R);
        g.SetClip(frame);

        // 度の目盛り (軸の上で正確な tan の位置)
        var field = Math.Atan(T) * 180 / Math.PI;
        var stepDeg = field <= 4 ? 1 : field <= 10 ? 2 : field <= 20 ? 5 : 10;
        using (var gridPen = new Pen(SaedCalculation.Grid, 0.5f))
            for (int k = -(int)(field / stepDeg); k <= (int)(field / stepDeg); k++)
            {
                var t = Math.Tan(k * stepDeg * Math.PI / 180);
                g.DrawLine(gridPen, Pt(t, -T), Pt(t, T)); g.DrawLine(gridPen, Pt(-T, t), Pt(T, t));
            }

        // 面の跡 (破線) と帯の両縁
        var blue = ColorTranslator.FromHtml("#257de0");
        using (var tracePen = new Pen(Color.FromArgb(110, blue), 0.45f) { DashStyle = DashStyle.Dash })
            foreach (var b in res.Bands.DistinctBy(b => b.TraceIndex)) // 同じ跡 ((400) と (800) など) は 1 回だけ (重ね描きで濃くならないように。codex2 a5 §1-5)
                foreach (var line in b.Trace) if (line.Length > 1) g.DrawLines(tracePen, [.. line.Select(p => Pt(p.X, p.Y))]);
        foreach (var b in Enumerable.Reverse(res.Bands)) // 弱い帯を先に (強い帯が上に)
        {
            var shade = kinematical && b.RelativeF2 is { } rel ? 0.25 + 0.75 * Math.Sqrt(Math.Max(0, rel)) : 0.85;
            using var pen = new Pen(Color.FromArgb((int)(255 * shade), SaedCalculation.Ink), 0.75f);
            foreach (var line in b.PlusEdge.Concat(b.MinusEdge)) if (line.Length > 1) g.DrawLines(pen, [.. line.Select(p => Pt(p.X, p.Y))]);
        }

        // 晶帯軸
        var orange = ColorTranslator.FromHtml("#d9531e");
        var used = new List<RectangleF>();
        using (var zpen = new Pen(orange, 0.8f))
        using (var cpen = new Pen(orange, 1f))
            foreach (var z in res.Zones.Where(z => z.InFrame))
            {
                var q = Pt(z.X, z.Y);
                if (z.Kind == "center") { g.DrawLine(cpen, q.X - 4, q.Y, q.X + 4, q.Y); g.DrawLine(cpen, q.X, q.Y - 4, q.X, q.Y + 4); }
                else g.DrawEllipse(zpen, q.X - 2.2f, q.Y - 2.2f, 4.4f, 4.4f);
                used.Add(new RectangleF(q.X - 2.5f, q.Y - 2.5f, 5, 5));
            }
        g.ResetClip();
        using (var border = new Pen(SaedCalculation.Ink, 0.8f)) g.DrawRectangle(border, frame.X, frame.Y, frame.Width, frame.Height);

        if (labelMode != "none")
        {
            using var ob = new SolidBrush(orange);
            int nonCenter = 0;
            foreach (var z in res.Zones.Where(z => z.InFrame).OrderBy(z => z.Kind == "center" ? 0 : z.Kind == "requested" ? 1 : 2).ThenBy(z => z.AngleFromCenterDeg))
            {
                var must = z.Kind is "center" or "requested";
                if (labelMode == "auto" && !must && nonCenter >= ZoneLabels) continue;
                var q = Pt(z.X, z.Y);
                var size = StereonetTool.MeasureIndex(g, D(z.Index), fontLabel);
                // 右上・左上・右下・左下の順に、枠に収まり他と重ならない位置を探す (上の縁の近くでも収まるように。codex2 a5 §1-5)
                RectangleF[] tries = [new(q.X + 3, q.Y - size.Height - 1, size.Width, size.Height), new(q.X - 3 - size.Width, q.Y - size.Height - 1, size.Width, size.Height),
                    new(q.X + 3, q.Y + 1, size.Width, size.Height), new(q.X - 3 - size.Width, q.Y + 1, size.Width, size.Height)];
                var fits = tries.Where(t => frame.Contains(t)).ToList();
                var rect = fits.FirstOrDefault(t => !used.Any(u => u.IntersectsWith(t)), fits.Count > 0 ? fits[0] : tries[0]);
                if (labelMode == "auto" && !must && used.Any(u => u.IntersectsWith(rect))) continue;
                used.Add(rect);
                if (!must) nonCenter++;
                using (var bg = new SolidBrush(Color.FromArgb(200, Color.White))) g.FillRectangle(bg, rect);
                StereonetTool.DrawIndex(g, D(z.Index), fontLabel, ob, rect.X, rect.Y);
            }
            // 帯の指数: 縁の線の中ほど (図の中)
            foreach (var b in res.Bands)
            {
                var line = b.PlusEdge.Concat(b.MinusEdge).OrderByDescending(l => l.Length).FirstOrDefault();
                if (line == null || line.Length < 2) continue;
                var p = line[line.Length * 3 / 10];
                var q = Pt(p.X, p.Y);
                var size = StereonetTool.MeasureIndex(g, P(b.Index), fontLabel);
                var rect = new RectangleF(q.X + 1, q.Y + 1, size.Width, size.Height);
                if (!frame.Contains(rect)) continue;
                if (labelMode == "auto" && used.Any(u => u.IntersectsWith(rect))) continue;
                used.Add(rect);
                using (var bg = new SolidBrush(Color.FromArgb(190, Color.White))) g.FillRectangle(bg, rect);
                StereonetTool.DrawIndex(g, P(b.Index), fontLabel, ink, rect.X, rect.Y);
            }
        }

        // 縁の目盛りの数字と凡例
        for (int k = -(int)(field / stepDeg); k <= (int)(field / stepDeg); k++)
        {
            var q = Pt(Math.Tan(k * stepDeg * Math.PI / 180), -T);
            var s = $"{k * stepDeg}°";
            var w = g.MeasureString(s, fontSmall).Width;
            g.DrawString(s, fontSmall, ink2, q.X - w / 2, q.Y + 1);
        }
        var ly = cy + R + 12;
        using (var lp = new Pen(SaedCalculation.Ink, 0.75f)) g.DrawLine(lp, 8, ly + 4, 20, ly + 4);
        g.DrawString("band edges", fontSmall, ink2, 22, ly - 1);
        using (var tp = new Pen(blue, 0.6f) { DashStyle = DashStyle.Dash }) g.DrawLine(tp, 76, ly + 4, 88, ly + 4);
        g.DrawString("plane traces", fontSmall, ink2, 90, ly - 1);
        using (var zp = new Pen(orange, 0.8f)) g.DrawEllipse(zp, 146, ly + 2, 4.4f, 4.4f);
        g.DrawString("zone axes (+ center)", fontSmall, ink2, 153, ly - 1);
        return SaedCalculation.Png(bmp);
    }
    #endregion
}
