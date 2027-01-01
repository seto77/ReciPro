using MathNet.Numerics; // Complex.MagnitudeSquared
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace ReciPro.Mcp;

/// <summary>261211Cl 追加: simulate_saed (動力学の制限視野電子回折、Bloch 波法)。厚さの系列は固有解を 1 回だけ作り、
/// 各厚さで HKL と |ψg|² を数値の行に写してから次の厚さへ進む (核は Beams[i].Psi を厚さごとに上書きするので、Beam の配列を時系列として持たない)</summary>
internal static class SaedCalculation
{
    const double DefaultVoltageKv = 200, DefaultThicknessNm = 50;
    const int DefaultBeams = 240, MaxThicknessPoints = 1001;
    const double DefaultGMax = 10; // 261211Cl 追加: 運動学の |g| の上限 (1/nm)

    public static readonly McpToolEntry SimulateSaedTool = new(
        // McpTools.MakeTool("simulate_saed", "Simulate SAED (dynamical)", // 261211Cl 変更前
        //     "Start a dynamical selected-area electron diffraction calculation (Bloch-wave method) for a crystal_id from resolve_crystal. " +
        McpTools.MakeTool("simulate_saed", "Simulate SAED", // 261211Cl 変更: 運動学のモデルを足した
            "Start a selected-area electron diffraction calculation for a crystal_id from resolve_crystal. model 'dynamical' (default) uses the Bloch-wave method; " +
            "model 'kinematical' gives |F_g|^2 of the zero-order Laue zone reflections up to g_max_nm_inv with their excitation errors (no thickness dependence, no double diffraction: forbidden reflections stay absent). " +
            "zone is a zone axis [u,v,w] or, for hexagonal axes, [U,V,T,W] with U+V+T=0 (e.g. [0,0,0,1]). " +
            "thickness_nm is one value or a series {start, stop, step} (end points included, up to 1001 points); a series is computed from one eigen solution. " +
            "intensity is |psi_g|^2 for a unit incident amplitude (not normalized per thickness). Returns a job_id at once: call job_status, which waits for the end, then job_result. " +
            "Defaults the server fills in are reported in notes[]; pass them on to the user.",
            """
            {
              "type": "object",
              "properties": {
                "crystal_id": { "type": "string", "minLength": 1, "maxLength": 160 },
                "zone": { "type": "array", "items": { "type": "integer", "minimum": -999, "maximum": 999 }, "minItems": 3, "maxItems": 4, "default": [0, 0, 1],
                          "description": "Zone axis [u,v,w], or [U,V,T,W] (hexagonal axes, U+V+T=0). Points to the viewer; electrons travel along -Z." },
                "up_hkl": { "type": "array", "items": { "type": "integer", "minimum": -999, "maximum": 999 }, "minItems": 3, "maxItems": 3,
                            "description": "Plane (hkl) whose normal points up (+Y) in the pattern; must satisfy hu+kv+lw=0. Omitted: the same rule as the ReciPro window ([001] -> (100))." },
                "voltage_kv": { "type": "number", "minimum": 1, "maximum": 1000, "default": 200 },
                "model": { "type": "string", "enum": ["dynamical", "kinematical"], "default": "dynamical" },
                "g_max_nm_inv": { "type": "number", "minimum": 1, "maximum": 50, "description": "Kinematical only: largest |g| (1/nm) of the reflections listed (default 10). Not with model dynamical." },
                "beams": { "type": "integer", "minimum": 8, "maximum": 1000, "default": 240, "description": "Number of Bloch waves (beams) in the basis." },
                "thickness_nm": {
                  "oneOf": [
                    { "type": "number", "minimum": 0, "maximum": 10000 },
                    { "type": "object",
                      "properties": { "start": { "type": "number", "minimum": 0, "maximum": 10000 }, "stop": { "type": "number", "minimum": 0, "maximum": 10000 }, "step": { "type": "number", "minimum": 0.000001, "maximum": 10000 } },
                      "required": ["start", "stop", "step"], "additionalProperties": false }
                  ],
                  "default": 50
                },
                "reflections": { "type": "array", "minItems": 1, "maxItems": 64,
                                 "items": { "type": "array", "items": { "type": "integer" }, "minItems": 3, "maxItems": 3 },
                                 "description": "Only these reflections (h,k,l) in the table and the curves. A reflection outside the basis is an error, never intensity 0." }
              },
              "required": ["crystal_id"],
              "additionalProperties": false
            }
            """, readOnly: false, idempotent: false),
        // (args, ct) => ValueTask.FromResult(Start(args)), 変更前
        (args, ct) => ValueTask.FromResult(Start(args, ct)), // 261220Ch
        // ["crystal_id", "zone", "up_hkl", "voltage_kv", "model", "beams", "thickness_nm", "reflections"]); // 261211Cl 変更前
        ["crystal_id", "zone", "up_hkl", "voltage_kv", "model", "g_max_nm_inv", "beams", "thickness_nm", "reflections"]); // 261211Cl

    /// <summary>入力を確かめ、既定を補って、仕事を始める</summary>
    // static ModelContextProtocol.Protocol.CallToolResult Start(McpArgs args) 変更前
    static ModelContextProtocol.Protocol.CallToolResult Start(McpArgs args, CancellationToken requestToken = default) // 261220Ch
    {
        var crystal = CrystalCatalog.Get(args.String("crystal_id", 1, 160, required: true));
        // var notes = new List<McpNote>(crystal.Material?.Notes ?? []); // 261211Cl 変更前
        var notes = new List<McpNote>(crystal.Notes); // 261211Cl: 標準の表の注記に加え、AMCSD のレコードの注記 (変位パラメータ無し・モデルの構造)
        var defaults = new List<string>();

        // 方位 (261211Cl 移動: 読み取りの本体を ReadOrientation へ。CBED・HAADF と共有する)
        var (zoneIn, axis, upIn) = ReadOrientation(args, crystal, notes, (en, ja) => defaults.Add(en));

        // 条件
        var voltage = args.Number("voltage_kv", 1, 1000, double.NaN);
        if (double.IsNaN(voltage)) { voltage = DefaultVoltageKv; defaults.Add($"accelerating voltage {DefaultVoltageKv} kV"); }
        // model は "dynamical" だけ (Schema の enum)。P1 で kinematical を足す // 261211Cl 変更前 (3 行)
        // if (args.Has("model") && args.String("model", 1, 32) != "dynamical")
        //     throw new McpToolException(new McpError("INVALID_ARGUMENT", "Only model 'dynamical' is available in this version.", "/model", Expected: "dynamical"));
        // 261211Cl 変更: 運動学 (kinematical) を足した。運動学では厚さとビームの数を使わない
        var model = args.String("model", 1, 32, "dynamical");
        if (model is not ("dynamical" or "kinematical"))
            throw new McpToolException(new McpError("INVALID_ARGUMENT", $"Unknown model '{model}'.", "/model", Expected: "dynamical or kinematical"));
        var kinematical = model == "kinematical";
        if (!kinematical && args.Has("g_max_nm_inv"))
            throw new McpToolException(new McpError("INVALID_ARGUMENT", "g_max_nm_inv is for model 'kinematical' only; the dynamical basis is set by beams.", "/g_max_nm_inv"));
        var gMax = args.Number("g_max_nm_inv", 1, 50, double.NaN);
        if (kinematical && double.IsNaN(gMax)) { gMax = DefaultGMax; defaults.Add($"g_max {DefaultGMax} nm⁻¹"); }
        if (kinematical && (args.Has("thickness_nm") || args.Has("beams")))
            notes.Add(new McpNote("ARGUMENT_IGNORED", "The kinematical model does not use thickness_nm or beams; they were ignored.",
                "運動学計算では試料厚さ (thickness_nm) と回折波の数 (beams) を使用しないため、これらの指定は計算に反映されていません。"));
        var beams = args.Int("beams", 8, 1000, -1);
        // if (beams < 0) { beams = DefaultBeams; defaults.Add($"{DefaultBeams} beams (Bloch waves)"); } // 261211Cl 変更前
        if (beams < 0) { beams = DefaultBeams; if (!kinematical) defaults.Add($"{DefaultBeams} beams (Bloch waves)"); } // 261211Cl

        double[] thicknesses;
        JsonNode thicknessRequest;
        // if (!args.Has("thickness_nm")) { thicknesses = [DefaultThicknessNm]; thicknessRequest = null; defaults.Add($"thickness {DefaultThicknessNm} nm"); } // 261211Cl 変更前
        // if (kinematical) { thicknesses = [DefaultThicknessNm]; thicknessRequest = null; } // 261211Cl: 運動学では使わない // 261212Cl 変更前
        if (kinematical) // 261211Cl: 運動学では使わない
        {
            // 261212Cl 追加: 使わない値も形は検査する (引数は manifest と job_list に残るので、数でないものを受け取らない)
            if (args.Has("thickness_nm") && args.Raw("thickness_nm") is var unused)
                _ = unused.ValueKind == JsonValueKind.Object ? ThicknessSeries(unused) : [McpArgs.NumberOf(unused, "thickness_nm", 0, 10000, expected: SaedCalculation.NumberOrSeries)];
            thicknesses = [DefaultThicknessNm]; thicknessRequest = null;
        }
        else if (!args.Has("thickness_nm")) { thicknesses = [DefaultThicknessNm]; thicknessRequest = null; defaults.Add($"thickness {DefaultThicknessNm} nm"); }
        else
        {
            var t = args.Raw("thickness_nm");
            thicknessRequest = JsonNode.Parse(t.GetRawText());
            thicknesses = t.ValueKind == JsonValueKind.Object ? ThicknessSeries(t) : [McpArgs.NumberOf(t, "thickness_nm", 0, 10000, expected: SaedCalculation.NumberOrSeries)];
        }

        int[][] reflections = null;
        if (args.Has("reflections"))
        {
            var r = args.Raw("reflections");
            if (r.ValueKind != JsonValueKind.Array) throw new McpToolException(new McpError("INVALID_ARGUMENT", "reflections must be an array of [h,k,l].", "/reflections"));
            if (r.GetArrayLength() is < 1 or > 64) throw new McpToolException(new McpError("INVALID_ARGUMENT", "1 to 64 reflections.", "/reflections")); // 261220Cl 移動: 中身を読む前に数を見る
            reflections = [.. r.EnumerateArray().Select((x, i) =>
                x.ValueKind == JsonValueKind.Array && x.GetArrayLength() == 3 && x.EnumerateArray().All(v => v.ValueKind == JsonValueKind.Number && v.TryGetInt32(out _))
                    ? x.EnumerateArray().Select(v => v.GetInt32()).ToArray()
                    : throw new McpToolException(new McpError("INVALID_ARGUMENT", "Each reflection is [h,k,l] (three integers).", $"/reflections/{i}")))];
            if (reflections.Select(x => (x[0], x[1], x[2])).Distinct().Count() != reflections.Length)
                throw new McpToolException(new McpError("INVALID_ARGUMENT", "reflections has duplicates.", "/reflections"));
        }

        if (defaults.Count > 0)
            notes.Add(new McpNote("DEFAULT_APPLIED", "Defaults used: " + string.Join(", ", defaults) + ".",
                "次の項目には既定値を使用しました: " + string.Join("、", defaults.Select(JapaneseDefault)) + "。"));

        // var request = new Request(crystal, zoneIn, axis, upIn == null ? default : (upIn[0], upIn[1], upIn[2]), voltage, beams, thicknesses, thicknessRequest, reflections, // 261211Cl 変更前 (5 行)
        //     args.ToJson());
        // var job = McpJobs.Start("simulate_saed", crystal.Origin, (job, ct) => Run(request, notes, job, ct));
        // var o = new JsonObject { ["job_id"] = job.Id, ["state"] = job.State, ["thickness_points"] = thicknesses.Length };
        // return McpTools.Ok(o, $"Started job {job.Id} (SAED, {thicknesses.Length} thickness point(s)). Poll job_status, then call job_result.");
        var request = new Request(crystal, zoneIn, axis, upIn == null ? default : (upIn[0], upIn[1], upIn[2]), voltage, beams, thicknesses, thicknessRequest, reflections,
            args.ToJson(), model, gMax); // 261211Cl
        // var job = McpJobs.Start("simulate_saed", crystal.Origin, (job, ct) => kinematical ? RunKinematical(request, notes, job, ct) : Run(request, notes, job, ct)); // 261211Cl // 261212Ch 変更前
        // var job = McpJobs.Start("simulate_saed", crystal, (job, ct) => kinematical ? RunKinematical(request, notes, job, ct) : Run(request, notes, job, ct), request.RawArguments); // 261211Cl // 261212Ch 変更前
        var job = McpJobs.Start("simulate_saed", crystal, (job, ct) => kinematical ? RunKinematical(request, notes, job, ct) : Run(request, notes, job, ct), request.RawArguments, requestToken: requestToken); // 261220Ch
        var o = new JsonObject { ["job_id"] = job.Id, ["state"] = job.State, ["model"] = model };
        if (!kinematical) o["thickness_points"] = thicknesses.Length;
        // return McpTools.Ok(o, kinematical ? $"Started job {job.Id} (kinematical SAED). Poll job_status, then call job_result." // 261211Cl 変更前 (2 行)
        //     : $"Started job {job.Id} (SAED, {thicknesses.Length} thickness point(s)). Poll job_status, then call job_result.");
        return McpJobs.Started(job, o, kinematical ? $"Started job {job.Id} (kinematical SAED). Call job_status, which waits for the end, then job_result." // 261211Cl 変更: strict の私有は ID だけ
            : $"Started job {job.Id} (SAED, {thicknesses.Length} thickness point(s)). Call job_status, which waits for the end, then job_result.");
    }

    /// <summary>261211Cl 追加 (Start から移した): zone と up_hkl を読み、4 指数の晶帯軸を 3 指数に直す (ZONE_CONVERTED の注記を足す)。SAED・CBED・HAADF で共有。
    /// addDefault は既定で補った条件 (英語, 日本語)</summary>
    internal static (int[] ZoneInput, (int U, int V, int W) Axis, int[] UpInput) ReadOrientation(McpArgs args, ResolvedCrystal crystal, List<McpNote> notes, Action<string, string> addDefault)
    {
            var zoneIn = args.IntArray("zone", [3, 4], -999, 999);
            if (zoneIn == null) { zoneIn = [0, 0, 1]; addDefault("zone axis [001]", "晶帯軸 [001]"); }
            if (zoneIn.All(x => x == 0))
                throw new McpToolException(new McpError("INVALID_ZONE_AXIS", "The zone axis must not be zero.", "/zone"));
            (int U, int V, int W) axis;
            if (zoneIn.Length == 4)
            {
                // var (a, b, _, _, _, g) = crystal.Record.CellOnlyValue; // 261211Cl 変更前 (codex2 査読: α・β を見ていなかった)
                // if (Math.Abs(a - b) > 1e-6 * a || Math.Abs(g - 120) > 1e-6)
                // var (a, b, _, al, be, g) = crystal.Record.CellOnlyValue; // 261211Cl 変更前 (codex 査読: 計算に使う格子 (補正後) でなく、ファイルの格子で判定していた)
                // if (Math.Abs(a - b) > 1e-6 * a || Math.Abs(g - 120) > 1e-6 || Math.Abs(al - 90) > 1e-6 || Math.Abs(be - 90) > 1e-6)
                var c = crystal.CreateCrystal();
                if (Math.Abs(c.A - c.B) > 1e-6 * c.A || Math.Abs(c.Gamma - 2 * Math.PI / 3) > 1e-8 || Math.Abs(c.Alpha - Math.PI / 2) > 1e-8 || Math.Abs(c.Beta - Math.PI / 2) > 1e-8)
                    throw new McpToolException(new McpError("INVALID_ZONE_AXIS", "Four-index directions need hexagonal axes (a = b, alpha = beta = 90°, gamma = 120°).", "/zone",
                        Expected: "[u,v,w]"));
                if (zoneIn[0] + zoneIn[1] + zoneIn[2] != 0)
                {
                    var t = -(zoneIn[0] + zoneIn[1]);
                    throw new McpToolException(new McpError("INVALID_ZONE_AXIS", $"[{string.Join(",", zoneIn)}] is not a four-index direction.", "/zone",
                        Expected: "U+V+T=0", Suggestion: $"Did you mean [{zoneIn[0]},{zoneIn[1]},{t},{zoneIn[3]}]?"));
                }
                axis = CrystalOrientation.FromFourIndex(zoneIn[0], zoneIn[1], zoneIn[2], zoneIn[3]);
                notes.Add(new McpNote("ZONE_CONVERTED",
                    $"The four-index zone axis [{string.Join(" ", zoneIn)}] was converted to the three-index direction [{axis.U} {axis.V} {axis.W}].",
                    $"4 指数で指定された晶帯軸 [{string.Join(" ", zoneIn)}] を 3 指数の [{axis.U} {axis.V} {axis.W}] に変換して計算しました。", "/zone"));
            }
            else
                axis = CrystalOrientation.Reduce(zoneIn[0], zoneIn[1], zoneIn[2]);

            var upIn = args.IntArray("up_hkl", [3], -999, 999);
            if (upIn != null && (upIn.All(x => x == 0) || upIn[0] * axis.U + upIn[1] * axis.V + upIn[2] * axis.W != 0))
                throw new McpToolException(new McpError("INVALID_UP_PLANE", $"The plane ({string.Join(" ", upIn)}) does not contain the zone axis [{axis.U} {axis.V} {axis.W}].", "/up_hkl",
                    Expected: "non-zero (hkl) with hu+kv+lw=0"));
            if (upIn == null) // 261211Cl 追加 (codex2 査読): 自動で選んだ面を注記に指数で
            {
                var (_, upAuto) = CrystalOrientation.FromZoneAxis(crystal.CreateCrystal(), axis, default);
                addDefault($"up plane ({upAuto.H} {upAuto.K} {upAuto.L}) by the rule of the ReciPro window", $"図の上方向は ({upAuto.H} {upAuto.K} {upAuto.L}) 面の法線 (回折シミュレータと同じ規則)");
            }
        return (zoneIn, axis, upIn);
    }

    static string JapaneseDefault(string en) => en switch
    {
        "zone axis [001]" => "晶帯軸 [001]",
        _ when en.StartsWith("accelerating voltage") => $"加速電圧 {DefaultVoltageKv} kV",
        _ when en.EndsWith("beams (Bloch waves)") => $"回折波の数 {DefaultBeams}",
        _ when en.StartsWith("thickness") => $"試料厚さ {DefaultThicknessNm} nm",
        _ when en.StartsWith("g_max") => $"|g| の上限 {DefaultGMax} nm⁻¹", // 261211Cl
        _ when en.StartsWith("up plane") => "図の上方向は " + en[9..(en.IndexOf(')') + 1)] + " 面の法線 (回折シミュレータと同じ規則)", // 261211Cl 追加
        _ => en,
    };

    /// <summary>261220Cl 追加: 厚さ・デフォーカスの引数の形の案内 (配列などを渡されたとき)</summary>
    internal const string NumberOrSeries = "a finite number, or an object {start, stop, step} for equally spaced values";

    /// <summary>{start, stop, step} の各点 (端を含む)。点の数は 10 進の値で決める (2 進の丸めで 1 点ずれない)</summary>
    // static double[] ThicknessSeries(JsonElement t) // 261211Cl 変更前
    // internal static double[] ThicknessSeries(JsonElement t, int maxPoints = MaxThicknessPoints) // 261211Cl 変更: CBED・HAADF と共有し、点の上限を道具ごとに // 261211Cl 変更前 (codex2 査読)
    /// <summary>261211Cl 変更 (codex2 査読): 厚さの上限 maxNm と、0 を許すか (positive) を道具ごとに単値と同じにする。刻みは 1e-6 nm 以上 (decimal で 0 にならない)</summary>
    internal static double[] ThicknessSeries(JsonElement t, int maxPoints = MaxThicknessPoints, double maxNm = 10000, bool positive = false)
    {
        foreach (var p in t.EnumerateObject())
            if (p.Name is not ("start" or "stop" or "step"))
                throw new McpToolException(new McpError("UNKNOWN_ARGUMENT", $"Unknown field '{McpTools.Short(p.Name)}' in thickness_nm.", "/thickness_nm/" + McpTools.Short(p.Name), Expected: "start, stop, step"));
        // double get(string n) => t.TryGetProperty(n, out var v) ? McpArgs.NumberOf(v, "thickness_nm/" + n, 0, 10000, minExclusive: n == "step") // 261211Cl 変更前
        double get(string n) => t.TryGetProperty(n, out var v) ? (n == "step" ? McpArgs.NumberOf(v, "thickness_nm/step", 1e-6, maxNm) : McpArgs.NumberOf(v, "thickness_nm/" + n, 0, maxNm, minExclusive: positive))
            : throw new McpToolException(new McpError("MISSING_ARGUMENT", $"thickness_nm.{n} is required.", "/thickness_nm/" + n));
        // decimal start = (decimal)get("start"), stop = (decimal)get("stop"), step = (decimal)get("step"); // 261212Ch 変更前
        decimal start = ParameterSeries.AsDecimal(get("start")), stop = ParameterSeries.AsDecimal(get("stop")), step = ParameterSeries.AsDecimal(get("step"));
        if (stop < start) throw new McpToolException(new McpError("INVALID_ARGUMENT", "thickness_nm.stop must not be smaller than start.", "/thickness_nm/stop"));
        if (positive && start <= 0) // 261211Cl 追加 (codex 査読): 1e-30 のような正の値は decimal で 0 になり、厚さ 0 を通していた
            throw new McpToolException(new McpError("INVALID_ARGUMENT", "thickness_nm.start is too small.", "/thickness_nm/start", Expected: "> 0"));
        var n = (stop - start) / step;
        if (n != decimal.Truncate(n))
        {
            var fixedStop = start + decimal.Truncate(n) * step;
            throw new McpToolException(new McpError("THICKNESS_STEP_MISMATCH", $"({stop} - {start}) is not a multiple of the step {step}.", "/thickness_nm",
                Expected: "stop = start + k·step", Suggestion: $"Use stop {fixedStop} or {fixedStop + step}, or another step."));
        }
        // if (n + 1 > MaxThicknessPoints) // 261211Cl 変更前 (2 行)
        //     throw new McpToolException(new McpError("TOO_MANY_POINTS", $"{n + 1} thickness points; at most {MaxThicknessPoints}.", "/thickness_nm", Suggestion: "Use a larger step."));
        if (n + 1 > maxPoints)
            throw new McpToolException(new McpError("TOO_MANY_POINTS", $"{n + 1} thickness points; at most {maxPoints}.", "/thickness_nm", Suggestion: "Use a larger step."));
        return [.. Enumerable.Range(0, (int)n + 1).Select(i => (double)(start + i * step))];
    }

    // sealed record Request(ResolvedCrystal Crystal, int[] ZoneInput, (int U, int V, int W) Axis, (int H, int K, int L) Up, double VoltageKv, int Beams, // 261211Cl 変更前 (2 行)
    //     double[] Thicknesses, JsonNode ThicknessRequest, int[][] Reflections, JsonNode RawArguments);
    sealed record Request(ResolvedCrystal Crystal, int[] ZoneInput, (int U, int V, int W) Axis, (int H, int K, int L) Up, double VoltageKv, int Beams,
        double[] Thicknesses, JsonNode ThicknessRequest, int[][] Reflections, JsonNode RawArguments, string Model = "dynamical", double GMax = double.NaN); // 261211Cl

    /// <summary>計算の本体 (仕事の糸で動く)</summary>
    static McpJobs.Output Run(Request q, List<McpNote> notes, McpJob job, CancellationToken ct)
    {
        var started = DateTime.UtcNow;
        var crystal = q.Crystal.CreateCrystal();
        var (rotation, up) = CrystalOrientation.FromZoneAxis(crystal, q.Axis, q.Up);
        var bethe = new BetheMethod(crystal);
        var nT = q.Thicknesses.Length;

        (int H, int K, int L)[] hkl = null;
        double[][] gxy = null; // 画面の座標の逆格子ベクトル (1/nm): X, Y
        double?[] dNm = null; // 透過波 000 は null (d = ∞ は JSON にできない)
        double[][] intensity = null; // [beam][thickness]
        for (int i = 0; i < nT; i++)
        {
            ct.ThrowIfCancellationRequested();
            job.Progress(i == 0 ? "eigen solution and thickness 1" : $"thickness {i + 1}", i, nT);
            var beams = bethe.GetDifractedBeamAmpriltudes(q.Beams, q.VoltageKv, rotation, q.Thicknesses[i]);
            if (i == 0)
            {
                hkl = [.. beams.Select(b => b.Index)];
                gxy = [.. beams.Select(b => new[] { b.Vec.X, b.Vec.Y })];
                dNm = [.. beams.Select(b => b.Vec.Length > 0 ? 1 / b.Vec.Length : (double?)null)];
                intensity = [.. beams.Select(_ => new double[nT])];
            }
            else if (beams.Length != hkl.Length || beams.Where((b, j) => b.Index != hkl[j]).Any())
                throw new InvalidOperationException("The beam basis changed within a thickness series."); // 同じ固有解のはず (起きれば核の不具合)
            for (int j = 0; j < beams.Length; j++)
                intensity[j][i] = beams[j].Psi.MagnitudeSquared(); // ここで写す (次の厚さで Psi は上書きされる)
        }
        job.Progress("writing results", nT, nT);
        if (hkl == null || hkl.Length == 0)
            throw new McpToolException(new McpError("NO_REFLECTIONS", "No beams were found for this orientation."));

        // 表に載せる反射
        var index = hkl.Select((x, j) => (x, j)).ToDictionary(p => p.x, p => p.j);
        int[] selected;
        if (q.Reflections != null)
        {
            selected = new int[q.Reflections.Length];
            for (int r = 0; r < q.Reflections.Length; r++)
            {
                var key = (q.Reflections[r][0], q.Reflections[r][1], q.Reflections[r][2]);
                if (!index.TryGetValue(key, out selected[r]))
                    throw new McpToolException(new McpError("REFLECTION_OUTSIDE_BASIS",
                        $"Reflection ({key.Item1} {key.Item2} {key.Item3}) is not in the basis of {hkl.Length} beams for this orientation.", $"/reflections/{r}",
                        Suggestion: "Raise beams, or ask for a reflection of the zone (h·u + k·v + l·w = 0)."));
            }
        }
        else
            selected = [.. Enumerable.Range(0, hkl.Length)];
        // 並び: 透過波 000 を先頭に、系列の中の最大の強度の大きい順 (同じなら h,k,l の辞書順)
        var maxOf = intensity.Select(x => x.Max()).ToArray();
        var order = selected.OrderBy(j => hkl[j] == (0, 0, 0) ? 0 : 1).ThenByDescending(j => maxOf[j]).ThenBy(j => hkl[j]).ToArray();
        // 曲線図と要約の上位 5 組: 透過以外を最大の強度の順に並べ、全厚さで同じ曲線 (対称で等価な反射) は 1 組にまとめる (線が重なって見えないため)。
        //   許容は回折波の最大の強度の 0.1 % (非中心対称の結晶では吸収で Friedel 対が 1e-4 程度ずれるが、図では見分けられない)。表には全部の値が残る
        var groups = new List<List<int>>();
        const double curveTolerance = 1e-3;
        var tol = curveTolerance * Math.Max(1e-300, Enumerable.Range(0, hkl.Length).Where(j => hkl[j] != (0, 0, 0)).Select(j => maxOf[j]).DefaultIfEmpty(0).Max());
        // foreach (var j in Enumerable.Range(0, hkl.Length).Where(j => selected.Contains(j) && hkl[j] != (0, 0, 0)).OrderByDescending(j => maxOf[j]).ThenBy(j => hkl[j])) // 261230Cl 変更前
        foreach (var j in order.Where(j => hkl[j] != (0, 0, 0))) // 261230Cl 変更: 上の order と同じ並び (最大の強度の順、同じなら h,k,l)
        {
            var g = groups.FirstOrDefault(g => Enumerable.Range(0, nT).All(i => Math.Abs(intensity[g[0]][i] - intensity[j][i]) <= tol));
            if (g != null) g.Add(j);
            else if (groups.Count < 5) groups.Add([j]);
            else if (maxOf[j] < maxOf[groups[^1][0]] - tol) break;
        }
        // var top5 = groups.Select(g => g[0]).ToArray(); // 261230Cl 変更前 (有無を見るだけだった)

        var table = new McpTable(
            [("h", "integer", ""), ("k", "integer", ""), ("l", "integer", ""), ("d", "number", "nm"), ("g_x", "number", "1/nm"), ("g_y", "number", "1/nm"),
             ("thickness", "number", "nm"), ("intensity", "number", "|psi_g|^2 for unit incident amplitude")],
            [.. order.SelectMany(j => Enumerable.Range(0, nT).Select(i => new object[]
                { hkl[j].H, hkl[j].K, hkl[j].L, dNm[j], gxy[j][0], gxy[j][1], q.Thicknesses[i], intensity[j][i] }))]);

        // 成果物
        var dir = job.Directory;
        var hexLabels = q.ZoneInput.Length == 4;
        string label((int H, int K, int L) x) => hexLabels ? $"{x.H} {x.K} {-(x.H + x.K)} {x.L}" : $"{x.H} {x.K} {x.L}";
        var zoneText = "[" + string.Join(" ", q.ZoneInput) + "]";
        var name = q.Crystal.Record.name?.Trim();
        var artifacts = new List<McpArtifact>();
        var patternThicknessIndex = nT - 1;
        artifacts.Add(ResultStore.Write(dir, "pattern", "figure", "image/png", "pattern.png",
            DrawPattern(hkl, gxy, intensity.Select(x => x[patternThicknessIndex]).ToArray(), label, x => x.H * q.Axis.U + x.K * q.Axis.V + x.L * q.Axis.W == 0,
                $"{name}  {zoneText}  {q.VoltageKv:0.###} kV  t = {q.Thicknesses[patternThicknessIndex]:0.###} nm"),
            new JsonObject { ["thickness_nm"] = q.Thicknesses[patternThicknessIndex], ["description"] = "Diffraction pattern; spot area proportional to intensity^0.5, labels on the strongest spots." }));
        // if (nT > 1 && top5.Length > 0) // 261230Cl 変更前
        if (nT > 1 && groups.Count > 0) // 261230Cl 変更
            artifacts.Add(ResultStore.Write(dir, "curves", "figure", "image/png", "thickness_curves.png",
                DrawCurves(q.Thicknesses, [.. groups.Select(g => (label(hkl[g[0]]) + (g.Count > 1 ? $") ×{g.Count}" : ")"), intensity[g[0]]))], $"{name}  {zoneText}  {q.VoltageKv:0.###} kV"),
                new JsonObject { ["description"] = "Intensity versus thickness of the five strongest non-transmitted reflections; reflections with the same curve (such as symmetry equivalents) share one line, marked ×n." }));
        artifacts.Add(ResultStore.WriteCsv(dir, "table", table, "reflections.csv"));

        // 要約
        var inv = CultureInfo.InvariantCulture;
        var rot = new[] { rotation.E11, rotation.E12, rotation.E13, rotation.E21, rotation.E22, rotation.E23, rotation.E31, rotation.E32, rotation.E33 };
        var summary = new JsonObject
        {
            ["crystal_id"] = q.Crystal.CrystalId,
            ["crystal_name"] = name,
            ["model"] = "dynamical", // 261220Cl 追加
            ["zone_input"] = new JsonArray([.. q.ZoneInput.Select(x => (JsonNode)x)]),
            ["zone_used"] = new JsonArray(q.Axis.U, q.Axis.V, q.Axis.W),
            ["up_hkl_used"] = new JsonArray(up.H, up.K, up.L),
            ["rotation_row_major"] = new JsonArray([.. rot.Select(x => (JsonNode)x)]),
            ["voltage_kv"] = q.VoltageKv,
            ["beams_requested"] = q.Beams,
            ["beams_used"] = hkl.Length,
            ["thickness_points"] = nT,
            ["thickness_nm_first"] = q.Thicknesses[0],
            ["thickness_nm_last"] = q.Thicknesses[^1],
            ["intensity_definition"] = "|psi_g|^2 for unit incident amplitude at the exit surface; not normalized per thickness.",
            ["index_note"] = hexLabels ? "Table indices are (h k l); the four-index form is (h k i l) with i = -(h+k)." : null,
            ["curve_grouping"] = $"Reflections whose intensities agree at every thickness within {curveTolerance:P1} of the strongest diffracted intensity share one entry (same_curve_hkl); the table keeps every reflection.",
            ["strongest_reflections"] = new JsonArray([.. groups.Select(g => g[0]).Select((j, gi) => (JsonNode)new JsonObject
            {
                ["hkl"] = new JsonArray(hkl[j].H, hkl[j].K, hkl[j].L), ["label"] = label(hkl[j]), ["d_nm"] = dNm[j],
                ["same_curve_hkl"] = new JsonArray([.. groups[gi].Skip(1).Select(x => (JsonNode)new JsonArray(hkl[x].H, hkl[x].K, hkl[x].L))]),
                ["max_intensity"] = maxOf[j], ["thickness_nm_at_max"] = q.Thicknesses[Array.IndexOf(intensity[j], maxOf[j])],
                ["intensity_last"] = intensity[j][^1],
            })]),
            ["transmitted_intensity_last"] = index.TryGetValue((0, 0, 0), out var t0) ? intensity[t0][^1] : null,
        };
        summary["text"] = $"SAED of {name} ({q.Crystal.RecordKey}) along {zoneText}" + (hexLabels ? $" (= [{q.Axis.U} {q.Axis.V} {q.Axis.W}])" : "")
            + $", {q.VoltageKv.ToString(inv)} kV, {hkl.Length} beams, "
            + (nT == 1 ? $"thickness {q.Thicknesses[0].ToString(inv)} nm." : $"{nT} thicknesses {q.Thicknesses[0].ToString(inv)}–{q.Thicknesses[^1].ToString(inv)} nm.")
            // + " Strongest diffracted beams: " + string.Join(", ", groups.Select(g => $"({label(hkl[g[0]])})" + (g.Count > 1 ? $" and {g.Count - 1} equivalent" : "") + $" max {maxOf[g[0]].ToString("0.####", inv)} at {q.Thicknesses[Array.IndexOf(intensity[g[0]], maxOf[g[0]])].ToString(inv)} nm")) + "."; // 261212Cl 変更前 (小さい値が 0 と出た)
            + " Strongest diffracted beams: " + string.Join(", ", groups.Select(g => $"({label(hkl[g[0]])})" + (g.Count > 1 ? $" and {g.Count - 1} with the same curve" : "") + $" max {maxOf[g[0]].ToString("G4", inv)} at {q.Thicknesses[Array.IndexOf(intensity[g[0]], maxOf[g[0]])].ToString(inv)} nm")) + "."; // 261212Cl 変更

        // manifest (最後に確定)
        var bethSettings = new JsonObject
        {
            ["method"] = "Bloch wave (BetheMethod.GetDifractedBeamAmpriltudes)",
            ["elastic_ion_model"] = BetheMethod.ElasticIonModel.ToString(),
            ["elastic_factor_table"] = BetheMethod.ElasticFactorTable.ToString(),
            ["absorption_model"] = BetheMethod.AbsorptionElasticModel.ToString(),
            ["anisotropic_absorption"] = BetheMethod.AnisotropicAbsorption.ToString(),
            ["beam_candidate_multiplier"] = BetheMethod.BeamCandidateMultiplier,
            ["surface_normal"] = new JsonArray(bethe.Surface.X, bethe.Surface.Y, bethe.Surface.Z),
        };
        var manifest = new JsonObject
        {
            ["schema_version"] = 1,
            ["job_id"] = job.Id,
            ["tool"] = "simulate_saed",
            ["state"] = "succeeded",
            ["started_utc"] = started.ToString("O"),
            ["finished_utc"] = DateTime.UtcNow.ToString("O"),
            ["software"] = ResultStore.Software(),
            ["inputs"] = new JsonObject
            {
                ["crystal_id"] = q.Crystal.CrystalId, ["record_key"] = q.Crystal.RecordKey, ["content_sha256"] = q.Crystal.ContentSha256,
                // ["source"] = "AMCSD.cdb4 (bundled)", ["citation"] = q.Crystal.Material?.Citation, // 261211Cl 変更前
                // ["temperature_k"] = q.Crystal.Material?.TemperatureK, ["pressure_gpa"] = q.Crystal.Material?.PressureGpa,
                // ["source"] = "AMCSD.cdb4 (bundled)", ["citation"] = q.Crystal.Citation, // 261211Cl: AMCSD のレコードは著者・誌名から // 261211Cl 変更前 (利用者の CIF)
                ["source"] = q.Crystal.SourceText, ["source_sha256"] = q.Crystal.SourceSha256, ["citation"] = q.Crystal.Citation, // 261211Cl 変更
                ["temperature_k"] = q.Crystal.TemperatureK, ["pressure_gpa"] = q.Crystal.PressureGpa,
                // ["handedness"] = q.Crystal.Material?.Handedness, // 261218Cl 変更前
                ["handedness"] = q.Crystal.Handedness, // 261218Cl 変更 (codex2 repo_structure a4 §3.2: Material を直接読まない)
            },
            ["provenance"] = new JsonObject { ["origin"] = q.Crystal.Origin },
            ["requested"] = q.RawArguments,
            ["effective"] = new JsonObject
            {
                ["zone_input"] = summary["zone_input"]!.DeepClone(), ["zone_used"] = summary["zone_used"]!.DeepClone(),
                ["up_hkl_used"] = summary["up_hkl_used"]!.DeepClone(), ["rotation_row_major"] = summary["rotation_row_major"]!.DeepClone(),
                ["axes"] = "+Z = zone axis toward the viewer (electrons travel along -Z), +Y = normal of up_hkl, +X = Y x Z",
                ["voltage_kv"] = q.VoltageKv, ["beams_requested"] = q.Beams, ["beams_used"] = hkl.Length,
                ["thickness_nm"] = new JsonArray([.. q.Thicknesses.Select(x => (JsonNode)x)]),
                ["model"] = "dynamical", ["calculation"] = bethSettings,
            },
            ["quantity"] = new JsonObject { ["intensity"] = summary["intensity_definition"]!.DeepClone(), ["g"] = "reciprocal vector in the screen frame (1/nm)" },
            ["notes"] = new JsonArray([.. notes.Select(n => (JsonNode)n.ToJson())]),
            ["artifacts"] = new JsonArray([.. artifacts.Select(a => (JsonNode)a.ToJson())]),
        };
        // ResultStore.CommitManifest(dir, manifest); // 261211Cl 変更前 (codex2 査読 #5: manifest は取消の受付と同じ鍵の中で McpJobs が確定する)
        // artifacts.Add(new McpArtifact("manifest", "manifest", "application/json", "manifest.json", new FileInfo(Path.Combine(dir, "manifest.json")).Length, null));
        // return new McpJobs.Output(summary, artifacts, table, notes); // 261211Cl 変更前
        return new McpJobs.Output(summary, artifacts, table, notes, manifest); // 261211Cl 変更
    }

    /// <summary>261211Cl 追加: 運動学の SAED。0 次ラウエ帯 (hu+kv+lw = 0) の反射のうち |g| ≤ g_max のものについて、電子線の構造因子 |F_g|² と励起誤差を返す。
    /// 強度は ReciPro の画面の運動学 (Crystal.SetVectorOfG の RawIntensity = |F|²、最強の反射で規格化) と同じ定義。禁制の反射は含めない (多重回折を考えない)</summary>
    static McpJobs.Output RunKinematical(Request q, List<McpNote> notes, McpJob job, CancellationToken ct)
    {
        var started = DateTime.UtcNow;
        var crystal = q.Crystal.CreateCrystal();
        var (rotation, up) = CrystalOrientation.FromZoneAxis(crystal, q.Axis, q.Up);
        job.Progress("structure factors", 0, 1);
        Vector3DBase aStar = crystal.A_Star, bStar = crystal.B_Star, cStar = crystal.C_Star;
        // |h| ≤ g_max·|a| (h = g·a) で箱を決め、晶帯則で絞る
        int hMax = (int)Math.Ceiling(q.GMax * crystal.A_Axis.Length), kMax = (int)Math.Ceiling(q.GMax * crystal.B_Axis.Length), lMax = (int)Math.Ceiling(q.GMax * crystal.C_Axis.Length);
        var k0 = 1 / UniversalConstants.Convert.EnergyToElectronWaveLength(q.VoltageKv); // 波数 (1/nm、2π なし)
        var rows = new List<((int H, int K, int L) Hkl, double D, double Gx, double Gy, double S, double F2)>();
        int forbidden = 0;
        // 261220Cl 追加 (codex2 a32 §1-6): 大きな単位胞と大きな g_max で、速い仕事の列を長くふさがない
        McpToolException tooLarge() => new(new McpError("TOO_LARGE", "Too many reflections for this crystal and g_max_nm_inv.", "/g_max_nm_inv", Suggestion: "Lower g_max_nm_inv."));
        if ((2.0 * hMax + 1) * (2.0 * kMax + 1) * (2.0 * lMax + 1) > 5e8) throw tooLarge();
        for (int h = -hMax; h <= hMax; h++)
        {
            // ct.ThrowIfCancellationRequested(); // 261220Cl 変更前
            for (int k = -kMax; k <= kMax; k++)
            {
                ct.ThrowIfCancellationRequested(); // 261220Cl 移動
                for (int l = -lMax; l <= lMax; l++)
                {
                    if ((l & 0xFFFF) == 0) ct.ThrowIfCancellationRequested(); // 261220Cl 追加
                    if (h * q.Axis.U + k * q.Axis.V + l * q.Axis.W != 0 || (h == 0 && k == 0 && l == 0)) continue;
                    var g = h * aStar + k * bStar + l * cStar;
                    var len = g.Length;
                    if (len > q.GMax) continue;
                    if (crystal.Symmetry.GetFirstExtinctionRule(h, k, l) is not null) { forbidden++; continue; }
                    var f = Crystal.GetStructureFactor(WaveSource.Electron, crystal.Atoms, (h, k, l), len * len / 4);
                    var v = rotation * g; // 画面の座標 (+Z が観察者へ、電子は −Z へ進む)
                    // 励起誤差 s = (k² − |k0 + g|²) / 2k、k0 = (0, 0, −k)
                    var s = (k0 * k0 - (v.X * v.X + v.Y * v.Y + (v.Z - k0) * (v.Z - k0))) / (2 * k0);
                    if (rows.Count >= 100_000) throw tooLarge(); // 261220Cl 追加
                    rows.Add(((h, k, l), 1 / len, v.X, v.Y, s, f.Real * f.Real + f.Imaginary * f.Imaginary));
                }
            }
        }
        if (rows.Count == 0)
            throw new McpToolException(new McpError("NO_REFLECTIONS", $"No allowed reflections of the zone within |g| ≤ {q.GMax} nm⁻¹.", "/g_max_nm_inv", Suggestion: "Raise g_max_nm_inv."));
        var max = rows.Max(r => r.F2);
        if (!(max > 0)) max = 1;

        // 選んだ反射だけ (無ければ誤り)
        var list = rows;
        if (q.Reflections != null)
        {
            var byHkl = rows.ToDictionary(r => r.Hkl);
            list = [];
            for (int r = 0; r < q.Reflections.Length; r++)
            {
                var key = (q.Reflections[r][0], q.Reflections[r][1], q.Reflections[r][2]);
                if (!byHkl.TryGetValue(key, out var row))
                    throw new McpToolException(new McpError("REFLECTION_OUTSIDE_BASIS",
                        $"Reflection ({key.Item1} {key.Item2} {key.Item3}) is not an allowed reflection of the zone [{q.Axis.U} {q.Axis.V} {q.Axis.W}] within |g| ≤ {q.GMax} nm⁻¹.", $"/reflections/{r}",
                        Suggestion: "Check h·u + k·v + l·w = 0 and the extinction rules, or raise g_max_nm_inv."));
                list.Add(row);
            }
        }
        var ordered = list.OrderByDescending(r => r.F2).ThenBy(r => r.Hkl).ToList();

        var hexLabels = q.ZoneInput.Length == 4;
        string label((int H, int K, int L) x) => hexLabels ? $"{x.H} {x.K} {-(x.H + x.K)} {x.L}" : $"{x.H} {x.K} {x.L}";
        var zoneText = "[" + string.Join(" ", q.ZoneInput) + "]";
        var name = q.Crystal.Record.name?.Trim();
        var table = new McpTable(
            [("h", "integer", ""), ("k", "integer", ""), ("l", "integer", ""), ("d", "number", "nm"), ("g_x", "number", "1/nm"), ("g_y", "number", "1/nm"),
             ("excitation_error", "number", "1/nm"), ("F_squared", "number", "|F_g|^2, electron structure factor (relative units)"), ("relative_intensity", "number", "|F_g|^2 / strongest")],
            [.. ordered.Select(r => new object[] { r.Hkl.H, r.Hkl.K, r.Hkl.L, r.D, r.Gx, r.Gy, r.S, r.F2, r.F2 / max })]);

        // 図: 透過波を先頭に足して、動力学と同じ描き方 (斑点の面積 ∝ √I)
        var all = rows.OrderByDescending(r => r.F2).ToList();
        (int H, int K, int L)[] hkl = [(0, 0, 0), .. all.Select(r => r.Hkl)];
        double[][] gxy = [[0, 0], .. all.Select(r => new[] { r.Gx, r.Gy })];
        double[] I = [1, .. all.Select(r => r.F2 / max)];
        var dir = job.Directory;
        var artifacts = new List<McpArtifact>
        {
            ResultStore.Write(dir, "pattern", "figure", "image/png", "pattern.png",
                DrawPattern(hkl, gxy, I, label, _ => true, $"{name}  {zoneText}  kinematical  |g| ≤ {q.GMax:0.##} nm⁻¹"),
                new JsonObject { ["description"] = "Kinematical diffraction pattern; spot area proportional to (|F|^2)^0.5, labels on the strongest spots." }),
            ResultStore.WriteCsv(dir, "table", table, "reflections.csv"),
        };

        // 要約: 強い順、|F|² と面間隔の同じもの (対称で等価なものなど) はまとめる
        var groups = new List<List<int>>();
        // for (int i = 0; i < all.Count && groups.Count < 8; i++) // 261220Cl 変更前: 8 組目の残りを数えていなかった
        for (int i = 0; i < all.Count; i++) // 261220Cl 変更
        {
            var g = groups.FirstOrDefault(g => Math.Abs(all[g[0]].F2 - all[i].F2) <= 1e-6 * max && Math.Abs(all[g[0]].D - all[i].D) <= 1e-9 * all[i].D);
            // if (g != null) g.Add(i); else groups.Add([i]); // 261220Cl 変更前
            if (g != null) g.Add(i);
            else if (groups.Count < 8) groups.Add([i]);
            else if (all[i].F2 < all[groups[^1][0]].F2 - 1e-6 * max) break; // 261220Cl 変更
        }
        var inv = CultureInfo.InvariantCulture;
        var rot = new[] { rotation.E11, rotation.E12, rotation.E13, rotation.E21, rotation.E22, rotation.E23, rotation.E31, rotation.E32, rotation.E33 };
        var summary = new JsonObject
        {
            ["crystal_id"] = q.Crystal.CrystalId,
            ["crystal_name"] = name,
            ["model"] = "kinematical",
            ["zone_input"] = new JsonArray([.. q.ZoneInput.Select(x => (JsonNode)x)]),
            ["zone_used"] = new JsonArray(q.Axis.U, q.Axis.V, q.Axis.W),
            ["up_hkl_used"] = new JsonArray(up.H, up.K, up.L),
            ["rotation_row_major"] = new JsonArray([.. rot.Select(x => (JsonNode)x)]),
            ["voltage_kv"] = q.VoltageKv,
            ["g_max_nm_inv"] = q.GMax,
            ["reflections"] = rows.Count,
            ["forbidden_reflections_omitted"] = forbidden,
            ["intensity_definition"] = "|F_g|^2 of the electron structure factor with Debye-Waller factors, relative to the strongest reflection; no excitation-error or thickness weighting.",
            ["index_note"] = hexLabels ? "Table indices are (h k l); the four-index form is (h k i l) with i = -(h+k)." : null,
            ["grouping"] = "equivalents counts the reflections of the zone with the same |F|^2 and d-spacing (usually symmetry equivalents).", // 261220Cl 追加
            ["strongest_reflections"] = new JsonArray([.. groups.Select(g => (JsonNode)new JsonObject
            {
                ["hkl"] = new JsonArray(all[g[0]].Hkl.H, all[g[0]].Hkl.K, all[g[0]].Hkl.L), ["label"] = label(all[g[0]].Hkl), ["d_nm"] = all[g[0]].D,
                ["relative_intensity"] = all[g[0]].F2 / max, ["equivalents"] = g.Count,
            })]),
        };
        summary["text"] = $"Kinematical SAED of {name} ({q.Crystal.RecordKey}) along {zoneText}" + (hexLabels ? $" (= [{q.Axis.U} {q.Axis.V} {q.Axis.W}])" : "")
            + $", {rows.Count} allowed zero-order reflections with |g| ≤ {q.GMax.ToString(inv)} nm⁻¹ ({forbidden} forbidden omitted). Strongest: "
            + string.Join(", ", groups.Take(5).Select(g => $"({label(all[g[0]].Hkl)})" + (g.Count > 1 ? $" ×{g.Count}" : "") + $" d = {all[g[0]].D.ToString("0.####", inv)} nm, I = {(all[g[0]].F2 / max).ToString("0.###", inv)}")) + ".";

        var manifest = new JsonObject
        {
            ["schema_version"] = 1,
            ["job_id"] = job.Id,
            ["tool"] = "simulate_saed",
            ["state"] = "succeeded",
            ["started_utc"] = started.ToString("O"),
            ["finished_utc"] = DateTime.UtcNow.ToString("O"),
            ["software"] = ResultStore.Software(),
            ["inputs"] = new JsonObject
            {
                ["crystal_id"] = q.Crystal.CrystalId, ["record_key"] = q.Crystal.RecordKey, ["content_sha256"] = q.Crystal.ContentSha256,
                // ["source"] = "AMCSD.cdb4 (bundled)", ["citation"] = q.Crystal.Citation, // 261211Cl 変更前 (利用者の CIF)
                ["source"] = q.Crystal.SourceText, ["source_sha256"] = q.Crystal.SourceSha256, ["citation"] = q.Crystal.Citation, // 261211Cl 変更
                ["temperature_k"] = q.Crystal.TemperatureK, ["pressure_gpa"] = q.Crystal.PressureGpa,
                // ["handedness"] = q.Crystal.Material?.Handedness, // 261218Cl 変更前
                ["handedness"] = q.Crystal.Handedness, // 261218Cl 変更 (codex2 repo_structure a4 §3.2: Material を直接読まない)
            },
            ["provenance"] = new JsonObject { ["origin"] = q.Crystal.Origin },
            ["requested"] = q.RawArguments,
            ["effective"] = new JsonObject
            {
                ["zone_input"] = summary["zone_input"]!.DeepClone(), ["zone_used"] = summary["zone_used"]!.DeepClone(),
                ["up_hkl_used"] = summary["up_hkl_used"]!.DeepClone(), ["rotation_row_major"] = summary["rotation_row_major"]!.DeepClone(),
                ["axes"] = "+Z = zone axis toward the viewer (electrons travel along -Z), +Y = normal of up_hkl, +X = Y x Z",
                ["voltage_kv"] = q.VoltageKv, ["g_max_nm_inv"] = q.GMax, ["model"] = "kinematical",
                ["calculation"] = new JsonObject { ["method"] = "Crystal.GetStructureFactor (WaveSource.Electron), zero-order Laue zone, extinction rules applied" },
            },
            ["quantity"] = new JsonObject { ["intensity"] = summary["intensity_definition"]!.DeepClone(), ["excitation_error"] = "s = (k^2 - |k0 + g|^2) / 2k with k0 along -Z (1/nm)" },
            ["notes"] = new JsonArray([.. notes.Select(n => (JsonNode)n.ToJson())]),
            ["artifacts"] = new JsonArray([.. artifacts.Select(a => (JsonNode)a.ToJson())]),
        };
        // ResultStore.CommitManifest(dir, manifest); // 261211Cl 変更前 (codex2 査読 #5: manifest は取消の受付と同じ鍵の中で McpJobs が確定する)
        // artifacts.Add(new McpArtifact("manifest", "manifest", "application/json", "manifest.json", new FileInfo(Path.Combine(dir, "manifest.json")).Length, null));
        job.Progress("done", 1, 1);
        // return new McpJobs.Output(summary, artifacts, table, notes); // 261211Cl 変更前
        return new McpJobs.Output(summary, artifacts, table, notes, manifest); // 261211Cl 変更
    }

    #region 図 (論理 400×300 などの大きさを 3 倍で描く)
    internal const float Scale = 3; // 261211Cl 変更: 図の道具を CBED・HAADF と共有 (internal に。以下同じ)
    internal static readonly Color Ink = ColorTranslator.FromHtml("#191919"), Ink2 = ColorTranslator.FromHtml("#666666"),
        Grid = ColorTranslator.FromHtml("#e7e7e7"), Axis = ColorTranslator.FromHtml("#c2c2c2");
    /// <summary>系列の色 (固定の順。dataviz の既定の 1〜5、明るい面で検証済み。背景との対比が 3:1 未満の色があるので線の端に名前を書き、表も出す)</summary>
    static readonly Color[] Series = [.. new[] { "#257de0", "#f47230", "#00b894", "#f2a600", "#ee7fac" }.Select(ColorTranslator.FromHtml)];

    internal static byte[] Png(Bitmap bmp) { using var ms = new MemoryStream(); bmp.Save(ms, ImageFormat.Png); return ms.ToArray(); }

    // internal static Graphics Begin(Bitmap bmp) // 270101Cl 変更前
    internal static Graphics Begin(Bitmap bmp, float scale = Scale) // 270101Cl 変更: 倍率を選べるように (fit_ebsd_orientation)
    {
        var g = Graphics.FromImage(bmp);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
        g.Clear(Color.White);
        g.ScaleTransform(scale, scale); // 270101Cl 変更前: (Scale, Scale)
        return g;
    }

    /// <summary>回折図 (論理 320×340)。斑点の面積 ∝ 強度^0.5、強い斑点に指数</summary>
    static byte[] DrawPattern((int H, int K, int L)[] hkl, double[][] gxy, double[] I, Func<(int H, int K, int L), string> label, Func<(int H, int K, int L), bool> zolz, string title)
    {
        const float W = 320, H = 340, top = 24, size = 300;
        using var bmp = new Bitmap((int)(W * Scale), (int)(H * Scale));
        using var g = Begin(bmp);
        using var font = new Font("Segoe UI", 7.5f, GraphicsUnit.Point);
        using var fontSmall = new Font("Segoe UI", 6f, GraphicsUnit.Point);
        using var ink = new SolidBrush(Ink);
        using var ink2 = new SolidBrush(Ink2);
        g.DrawString(title, font, ink, 8, 6);

        var iMaxDiff = Enumerable.Range(0, I.Length).Where(j => hkl[j] != (0, 0, 0)).Select(j => I[j]).DefaultIfEmpty(0).Max();
        var shown = Enumerable.Range(0, I.Length).Where(j => hkl[j] == (0, 0, 0) || (iMaxDiff > 0 && I[j] >= 1e-4 * iMaxDiff)).ToArray();
        double gLen(int j) => Math.Sqrt(gxy[j][0] * gxy[j][0] + gxy[j][1] * gxy[j][1]);
        // 縮尺は 0 次ラウエ帯の強い 40 本の範囲で決める (遠い高次ラウエ帯の輪に引っ張られて中心が潰れないように)。外の斑点は描かない
        var gMax = 1.1 * shown.Where(j => hkl[j] != (0, 0, 0) && zolz(hkl[j])).OrderByDescending(j => I[j]).Take(40).Select(gLen).DefaultIfEmpty(0).Max();
        if (!(gMax > 0)) gMax = 1.1 * shown.Where(j => hkl[j] != (0, 0, 0)).OrderByDescending(j => I[j]).Take(40).Select(gLen).DefaultIfEmpty(1).Max();
        var hidden = shown.Count(j => gLen(j) > gMax);
        if (!(gMax > 0)) gMax = 1;
        shown = [.. shown.Where(j => gLen(j) <= gMax)];
        var cx = W / 2; var cy = top + size / 2; var k = (float)((size / 2 - 14) / gMax);
        using (var gridPen = new Pen(Grid, 0.5f)) { g.DrawLine(gridPen, cx - size / 2, cy, cx + size / 2, cy); g.DrawLine(gridPen, cx, top, cx, top + size); }
        float radius(double v) => (float)(0.8 + 5 * Math.Pow(Math.Clamp(iMaxDiff > 0 ? v / iMaxDiff : 0, 0, 1), 0.25)); // 面積 ∝ 強度^0.5
        foreach (var j in shown.OrderBy(j => I[j]))
        {
            var (x, y) = (cx + (float)gxy[j][0] * k, cy - (float)gxy[j][1] * k);
            var r = hkl[j] == (0, 0, 0) ? radius(iMaxDiff) : radius(I[j]);
            g.FillEllipse(ink, x - r, y - r, 2 * r, 2 * r);
        }
        // 指数は強い順に、ほかの指数・透過波と重ならない所にだけ書く (最大 12)
        var used = new List<RectangleF> { new(cx - radius(iMaxDiff), cy - radius(iMaxDiff), 2 * radius(iMaxDiff), 2 * radius(iMaxDiff)) };
        int labeled = 0;
        foreach (var j in shown.Where(j => hkl[j] != (0, 0, 0)).OrderByDescending(j => I[j]))
        {
            if (labeled >= 12) break;
            var (x, y) = (cx + (float)gxy[j][0] * k, cy - (float)gxy[j][1] * k);
            var text = label(hkl[j]);
            var sz = g.MeasureString(text, fontSmall);
            var rect = new RectangleF(x + radius(I[j]) + 0.5f, y - sz.Height / 2, sz.Width, sz.Height);
            if (rect.Right > W || used.Any(u => u.IntersectsWith(rect))) continue;
            used.Add(rect);
            g.DrawString(text, fontSmall, ink2, rect.X, rect.Y);
            labeled++;
        }
        // 目盛り (図の幅の 1/3 に収まる、いちばん長い切りのよい値) (261230Cl 訂正)
        var bar = new[] { 1, 2, 5, 10, 20, 50 }.Select(v => (double)v).LastOrDefault(v => v * k < size / 3, 1);
        using (var axisPen = new Pen(Ink2, 1)) g.DrawLine(axisPen, 12, top + size - 6, 12 + (float)(bar * k), top + size - 6);
        g.DrawString($"{bar} nm⁻¹", fontSmall, ink2, 12, top + size - 18);
        g.DrawString($"spot area ∝ √I; |g| ≤ {gMax:0.#} nm⁻¹ shown" + (hidden > 0 ? $"; {hidden} outer spots in the table" : ""), fontSmall, ink2, 8, H - 14);
        return Png(bmp);
    }

    /// <summary>厚さの曲線 (論理 400×300)。1 本の縦軸、線の端に名前、凡例</summary>
    internal static byte[] DrawCurves(double[] t, (string Label, double[] I)[] series, string title)
    {
        const float W = 400, H = 300, left = 46, right = 70, top = 30, bottom = 34;
        using var bmp = new Bitmap((int)(W * Scale), (int)(H * Scale));
        using var g = Begin(bmp);
        using var font = new Font("Segoe UI", 7.5f, GraphicsUnit.Point);
        using var fontSmall = new Font("Segoe UI", 6.5f, GraphicsUnit.Point);
        using var ink = new SolidBrush(Ink);
        using var ink2 = new SolidBrush(Ink2);
        g.DrawString("Intensity |ψg|² vs thickness — " + title, font, ink, 8, 6);
        var (x0, x1) = (t[0], t[^1]);
        var yMax = series.SelectMany(s => s.I).DefaultIfEmpty(1).Max();
        yMax = NiceCeiling(yMax > 0 ? yMax : 1);
        float px(double v) => left + (float)((v - x0) / (x1 - x0)) * (W - left - right);
        float py(double v) => H - bottom - (float)(v / yMax) * (H - top - bottom);
        using var gridPen = new Pen(Grid, 0.5f);
        using var axisPen = new Pen(Axis, 0.75f);
        var fmt = CultureInfo.InvariantCulture;
        for (int i = 0; i <= 4; i++)
        {
            var v = yMax * i / 4; var y = py(v);
            g.DrawLine(i == 0 ? axisPen : gridPen, left, y, W - right, y);
            var s = v.ToString(yMax < 0.01 ? "0.0E0" : "0.###", fmt);
            g.DrawString(s, fontSmall, ink2, left - 4 - g.MeasureString(s, fontSmall).Width, y - 5);
        }
        foreach (var v in NiceTicks(x0, x1))
        {
            var x = px(v); var s = v.ToString("0.###", fmt);
            g.DrawLine(axisPen, x, H - bottom, x, H - bottom + 3);
            g.DrawString(s, fontSmall, ink2, x - g.MeasureString(s, fontSmall).Width / 2, H - bottom + 4);
        }
        g.DrawString("thickness (nm)", fontSmall, ink2, (left + W - right) / 2 - 24, H - 14);
        // 線 (論理の座標で太さ 1.5)、端に名前 (重ならないよう縦にずらす) (261230Cl 訂正)
        var ends = new List<(float Y, int S)>();
        for (int s = 0; s < series.Length; s++)
        {
            using var pen = new Pen(Series[s], 1.5f / 1f) { LineJoin = LineJoin.Round };
            var pts = t.Select((v, i) => new PointF(px(v), py(series[s].I[i]))).ToArray();
            if (pts.Length >= 2) g.DrawLines(pen, pts);
            ends.Add((pts[^1].Y, s));
        }
        float last = float.NegativeInfinity;
        foreach (var (y, s) in ends.OrderBy(e => e.Y))
        {
            var yy = Math.Max(y - 5, last + 9); last = yy;
            using var b = new SolidBrush(Series[s]);
            g.FillRectangle(b, W - right + 4, yy + 3, 6, 3);
            g.DrawString($"({series[s].Label}", fontSmall, ink, W - right + 12, yy - 1);
        }
        return Png(bmp);
    }

    internal static double NiceCeiling(double v)
    {
        var e = Math.Pow(10, Math.Floor(Math.Log10(v)));
        foreach (var m in new[] { 1, 1.2, 1.5, 2, 2.5, 3, 4, 5, 6, 8, 10 })
            if (m * e >= v * (1 - 1e-12)) return m * e;
        return 10 * e;
    }

    internal static IEnumerable<double> NiceTicks(double a, double b)
    {
        var span = b - a; if (!(span > 0)) { yield return a; yield break; }
        var raw = span / 5; var e = Math.Pow(10, Math.Floor(Math.Log10(raw)));
        var step = new[] { 1, 2, 2.5, 5, 10 }.Select(m => m * e).First(s => s >= raw);
        for (var v = Math.Ceiling(a / step - 1e-9) * step; v <= b + 1e-9 * span; v += step) yield return Math.Round(v, 10);
    }
    #endregion
}
