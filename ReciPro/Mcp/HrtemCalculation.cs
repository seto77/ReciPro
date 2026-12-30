using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace ReciPro.Mcp;

/// <summary>261211Cl 追加: simulate_hrtem (高分解能 TEM 像、Bloch 波法 + 対物レンズの伝達関数・部分コヒーレンス)。計算は <see cref="HrtemImaging"/> (画面・マクロと共有)。
/// 既定は版つきのプリセット 1 つ (画面の既定: Cs 1 mm・Cc 1.4 mm・ΔV 0.8 eV・β 0・絞り 12 mrad・Scherzer デフォーカス・80 本・準コヒーレント。視野は simulate_stem (261218Cl 旧 simulate_haadf) と同じ 2 nm・0.01 nm)。
/// 厚さとデフォーカスの格子 (合わせて 64 枚まで) を仕事で計算する</summary>
internal static class HrtemCalculation
{
    const string Preset = "hrtem-261211"; // 既定の条件の版 (結果に必ず表示する)
    const double DefaultVoltageKv = 200, DefaultThicknessNm = 20, DefaultCsMm = 1, DefaultCcMm = 1.4, DefaultEnergySpreadEv = 0.8, DefaultBetaMrad = 0, DefaultApertureMrad = 12,
        DefaultFieldNm = 2, DefaultPixelNm = 0.01;
    const int DefaultBeams = 80, MaxSeriesPoints = 21, MaxPanels = 64, MaxImagePixels = 512;
    const long MaxImageValues = 1L << 22; // 261211Cl 追加 (codex 査読): 画素 × 像の上限 (像と npy の写しが 32 MiB ずつ)
    const double MaxWork = 5e10; // 261211Cl 追加 (codex 査読): 画素 × 像 × 項 (線形像はビーム、TCC はビームの対の差) の上限 (並列 4 本で約 1.7 ns/項 → 1.5 分ほど)

    public static readonly McpToolEntry SimulateHrtemTool = new(
        McpTools.MakeTool("simulate_hrtem", "Simulate HRTEM",
            "Start a high-resolution TEM image calculation (Bloch-wave exit wave, then the objective lens: spherical aberration, defocus, objective aperture and partial coherence; " +
            "the same calculation as the ReciPro HRTEM window) for a crystal_id from resolve_crystal. Partial coherence: \"linear\" multiplies each beam by the spatial and temporal envelopes " +
            "before the waves are summed and squared; \"tcc\" applies the envelopes to each pair of beams (transmission cross coefficient). " +
            "Defaults are one versioned preset (hrtem-261211, based on the window's optical defaults): Cs 1 mm, Cc 1.4 mm, energy spread 0.8 eV (FWHM), illumination semi-angle 0, objective aperture 12 mrad, " +
            "Scherzer defocus, 80 beams, 20 nm, a 2 nm x 2 nm field at 0.01 nm per pixel. thickness_nm and defocus_nm are each one value or {start, stop, step} (up to 21 points, 64 images in all), " +
            "so a thickness-defocus map is one call. Defocus < 0 is underfocus (Scherzer = -sqrt(4/3 Cs lambda) for Cs > 0, +sqrt(4/3 |Cs| lambda) for Cs < 0). " +
            "The image is periodic; its center is the center of the unit cell projected along the zone axis; +Y is the normal of up_hkl. Intensity is relative to the incident beam (1); " +
            "the beams stopped by the aperture and the absorbed electrons are not put back. The summary gives the Scherzer defocus, point resolution 0.66 |Cs|^(1/4) lambda^(3/4) and " +
            "information limit (where the temporal envelope falls to e^-2; not a frequency limit of the TCC image as a whole). Returns a job_id at once: call job_status, which waits for the end, then job_result. Pass notes[] on to the user.",
            """
            {
              "type": "object",
              "properties": {
                "crystal_id": { "type": "string", "minLength": 1, "maxLength": 160 },
                "zone": { "type": "array", "items": { "type": "integer", "minimum": -999, "maximum": 999 }, "minItems": 3, "maxItems": 4, "default": [0, 0, 1],
                          "description": "Zone axis [u,v,w], or [U,V,T,W] (hexagonal axes, U+V+T=0). Points to the viewer; electrons travel along -Z." },
                "up_hkl": { "type": "array", "items": { "type": "integer", "minimum": -999, "maximum": 999 }, "minItems": 3, "maxItems": 3,
                            "description": "Plane (hkl) whose normal points up (+Y) in the image; must satisfy hu+kv+lw=0. Omitted: the same rule as the ReciPro window ([001] -> (100))." },
                "voltage_kv": { "type": "number", "minimum": 1, "maximum": 1000, "default": 200 },
                "beams": { "type": "integer", "minimum": 8, "maximum": 1000, "default": 80, "description": "Number of Bloch waves (beams)." },
                "thickness_nm": {
                  "oneOf": [
                    { "type": "number", "exclusiveMinimum": 0, "maximum": 1000 },
                    { "type": "object", "properties": { "start": { "type": "number" }, "stop": { "type": "number" }, "step": { "type": "number" } }, "required": ["start", "stop", "step"], "additionalProperties": false }
                  ],
                  "default": 20
                },
                "defocus_nm": {
                  "oneOf": [
                    { "type": "number", "minimum": -10000, "maximum": 10000 },
                    { "type": "string", "enum": ["scherzer"] },
                    { "type": "object", "properties": { "start": { "type": "number" }, "stop": { "type": "number" }, "step": { "type": "number" } }, "required": ["start", "stop", "step"], "additionalProperties": false }
                  ],
                  "default": "scherzer", "description": "Defocus (nm); negative = underfocus. \"scherzer\" (default) = -sqrt(4/3 Cs lambda) for Cs > 0, +sqrt(4/3 |Cs| lambda) for Cs < 0, 0 for Cs = 0."
                },
                "cs_mm": { "type": "number", "minimum": -10, "maximum": 10, "default": 1, "description": "Spherical aberration (mm); 0 for a corrected microscope." },
                "cc_mm": { "type": "number", "minimum": 0, "maximum": 10, "default": 1.4, "description": "Chromatic aberration (mm)." },
                "energy_spread_ev": { "type": "number", "minimum": 0, "maximum": 10, "default": 0.8, "description": "Energy spread of the beam (FWHM, eV)." },
                "beta_mrad": { "type": "number", "minimum": 0, "maximum": 10, "default": 0, "description": "Illumination semi-angle (mrad), for the spatial-coherence envelope." },
                "aperture_mrad": { "oneOf": [ { "type": "number", "minimum": 0.5, "maximum": 500 }, { "type": "string", "enum": ["open"] } ], "default": 12,
                                   "description": "Objective-aperture semi-angle (mrad), centered on the optic axis, or \"open\"." },
                "coherence_model": { "type": "string", "enum": ["linear", "tcc"], "default": "linear",
                                     "description": "\"linear\": linear image (quasi-coherent) with envelope functions; \"tcc\": transmission cross coefficient (includes the non-linear terms)." },
                "field_nm": { "type": "number", "exclusiveMinimum": 0, "maximum": 20, "default": 2, "description": "Width and height of the square image (nm)." },
                "pixel_nm": { "type": "number", "minimum": 0.001, "maximum": 0.1, "default": 0.01, "description": "Pixel size (nm). The image is field_nm / pixel_nm pixels across (at most 512)." }
              },
              "required": ["crystal_id"],
              "additionalProperties": false
            }
            """, readOnly: false, idempotent: false),
        // (args, ct) => ValueTask.FromResult(Start(args)), 変更前
        (args, ct) => ValueTask.FromResult(Start(args, ct)), // 261220Ch
        ["crystal_id", "zone", "up_hkl", "voltage_kv", "beams", "thickness_nm", "defocus_nm", "cs_mm", "cc_mm", "energy_spread_ev", "beta_mrad", "aperture_mrad", "coherence_model", "field_nm", "pixel_nm"]);

    sealed record Request(ResolvedCrystal Crystal, int[] ZoneInput, (int U, int V, int W) Axis, (int H, int K, int L) Up, HrtemImaging.Settings Settings,
        double CsMm, double CcMm, double EnergySpreadEv, double BetaMrad, double ApertureMrad, bool DefocusIsScherzer, JsonNode RawArguments);

    /// <summary>デフォーカスの系列 {start, stop, step} (負も可)。厚さの系列 (SaedCalculation.ThicknessSeries) と同じ検査。
    /// 261218Cl 変更: simulate_stem と共有 (internal)。limit は start・stop の絶対値の上限 (刻みは 2 × limit まで)</summary>
    // static double[] DefocusSeries(JsonElement t) // 261218Cl 変更前
    internal static double[] DefocusSeries(JsonElement t, double limit = 10000)
    {
        foreach (var p in t.EnumerateObject())
            if (p.Name is not ("start" or "stop" or "step"))
                throw new McpToolException(new McpError("UNKNOWN_ARGUMENT", $"Unknown field '{p.Name}' in defocus_nm.", "/defocus_nm/" + p.Name, Expected: "start, stop, step"));
        // double get(string n) => t.TryGetProperty(n, out var v) ? (n == "step" ? McpArgs.NumberOf(v, "defocus_nm/step", 1e-6, 20000) : McpArgs.NumberOf(v, "defocus_nm/" + n, -10000, 10000)) // 261218Cl 変更前
        double get(string n) => t.TryGetProperty(n, out var v) ? (n == "step" ? McpArgs.NumberOf(v, "defocus_nm/step", 1e-6, 2 * limit) : McpArgs.NumberOf(v, "defocus_nm/" + n, -limit, limit))
            : throw new McpToolException(new McpError("MISSING_ARGUMENT", $"defocus_nm.{n} is required.", "/defocus_nm/" + n));
        // decimal start = (decimal)get("start"), stop = (decimal)get("stop"), step = (decimal)get("step"); // 261212Ch 変更前
        decimal start = ParameterSeries.AsDecimal(get("start")), stop = ParameterSeries.AsDecimal(get("stop")), step = ParameterSeries.AsDecimal(get("step"));
        if (stop < start) throw new McpToolException(new McpError("INVALID_ARGUMENT", "defocus_nm.stop must not be smaller than start.", "/defocus_nm/stop"));
        var n = (stop - start) / step;
        if (n != decimal.Truncate(n))
            throw new McpToolException(new McpError("INVALID_ARGUMENT", $"({stop} - {start}) is not a multiple of the step {step}.", "/defocus_nm", Expected: "stop = start + k·step"));
        if (n + 1 > MaxSeriesPoints)
            throw new McpToolException(new McpError("TOO_MANY_POINTS", $"{n + 1} defocus points; at most {MaxSeriesPoints}.", "/defocus_nm", Suggestion: "Use a larger step."));
        return [.. Enumerable.Range(0, (int)n + 1).Select(i => (double)(start + i * step) + 0.0)]; // + 0.0: decimal の −0 を +0 に (図の名前が "-0" にならない)
    }

    /// <summary>入力を確かめ、既定を補って、仕事を始める</summary>
    // static ModelContextProtocol.Protocol.CallToolResult Start(McpArgs args) 変更前
    static ModelContextProtocol.Protocol.CallToolResult Start(McpArgs args, CancellationToken requestToken = default) // 261220Ch
    {
        var crystal = CrystalCatalog.Get(args.String("crystal_id", 1, 160, required: true));
        var notes = new List<McpNote>(crystal.Notes);
        var defaults = new List<(string En, string Ja)>();
        void addDefault(string en, string ja) => defaults.Add((en, ja));
        var (zoneIn, axis, upIn) = SaedCalculation.ReadOrientation(args, crystal, notes, addDefault);
        double number(string name, double min, double max, double def, string en, string ja, bool minExclusive = false)
        {
            if (!args.Has(name)) addDefault(en, ja);
            return args.Number(name, min, max, def, minExclusive);
        }
        var voltage = number("voltage_kv", 1, 1000, DefaultVoltageKv, $"accelerating voltage {DefaultVoltageKv} kV", $"加速電圧 {DefaultVoltageKv} kV");
        var beams = args.Int("beams", 8, 1000, DefaultBeams);
        if (!args.Has("beams")) addDefault($"{DefaultBeams} beams (Bloch waves)", $"回折波の数 {DefaultBeams}");
        var cs = number("cs_mm", -10, 10, DefaultCsMm, $"Cs {DefaultCsMm} mm", $"Cs {DefaultCsMm} mm");
        var cc = number("cc_mm", 0, 10, DefaultCcMm, $"Cc {DefaultCcMm} mm", $"Cc {DefaultCcMm} mm");
        var spread = number("energy_spread_ev", 0, 10, DefaultEnergySpreadEv, $"energy spread {DefaultEnergySpreadEv} eV (FWHM)", $"電子線のエネルギー幅 {DefaultEnergySpreadEv} eV (半値全幅)");
        var beta = number("beta_mrad", 0, 10, DefaultBetaMrad, $"illumination semi-angle {DefaultBetaMrad} mrad", $"照射半角 {DefaultBetaMrad} mrad");
        double aperture;
        if (!args.Has("aperture_mrad")) { aperture = DefaultApertureMrad; addDefault($"objective aperture {DefaultApertureMrad} mrad", $"対物絞り {DefaultApertureMrad} mrad"); }
        else if (args.Raw("aperture_mrad") is { ValueKind: JsonValueKind.String } a)
            aperture = a.GetString() == "open" ? double.PositiveInfinity : throw new McpToolException(new McpError("INVALID_ARGUMENT", "aperture_mrad is a number (mrad) or \"open\".", "/aperture_mrad"));
        else aperture = args.Number("aperture_mrad", 0.5, 500, 0);
        var model = args.String("coherence_model", 1, 10, "linear");
        if (model is not ("linear" or "tcc")) throw new McpToolException(new McpError("INVALID_ARGUMENT", "coherence_model is \"linear\" or \"tcc\".", "/coherence_model"));
        if (!args.Has("coherence_model")) addDefault("linear-image (quasi-coherent) model", "線形像モデル (準コヒーレント近似)");

        double[] thicknesses;
        if (!args.Has("thickness_nm")) { thicknesses = [DefaultThicknessNm]; addDefault($"thickness {DefaultThicknessNm} nm", $"試料厚さ {DefaultThicknessNm} nm"); }
        else
        {
            var t = args.Raw("thickness_nm");
            thicknesses = t.ValueKind == JsonValueKind.Object ? SaedCalculation.ThicknessSeries(t, MaxSeriesPoints, 1000, positive: true) : [McpArgs.NumberOf(t, "thickness_nm", 0, 1000, minExclusive: true, expected: SaedCalculation.NumberOrSeries)];
        }
        var lambda = UniversalConstants.Convert.EnergyToElectronWaveLength(voltage);
        var scherzer = cs == 0 ? 0 : HrtemImaging.ScherzerNm(cs * 1e6, lambda); // Cs 0 では Scherzer の条件が無い → 0 (−0 を出さない)
        double[] defocuses;
        var isScherzer = false;
        if (!args.Has("defocus_nm")) { defocuses = [scherzer]; isScherzer = true; if (cs == 0) addDefault("defocus 0 nm (Cs 0: no Scherzer defocus)", "デフォーカス 0 nm (Cs = 0 のため)"); else addDefault($"Scherzer defocus {scherzer:0.##} nm", $"シェルツァーデフォーカス {scherzer:0.##} nm"); }
        else
        {
            var d = args.Raw("defocus_nm");
            if (d.ValueKind == JsonValueKind.String)
            {
                if (d.GetString() != "scherzer") throw new McpToolException(new McpError("INVALID_ARGUMENT", "defocus_nm is a number, {start, stop, step} or \"scherzer\".", "/defocus_nm"));
                defocuses = [scherzer];
                isScherzer = true;
                if (cs == 0) // 261211Cl 追加 (codex 査読): 要約を返さない設定でも伝わるよう注記に
                    notes.Add(new McpNote("NO_SCHERZER_DEFOCUS", "Cs is 0, so there is no Scherzer defocus; defocus 0 nm was used.", "Cs = 0 ではシェルツァーデフォーカスを定義できないため、デフォーカス 0 nm で計算しました。", "/defocus_nm"));
            }
            else defocuses = d.ValueKind == JsonValueKind.Object ? DefocusSeries(d) : [McpArgs.NumberOf(d, "defocus_nm", -10000, 10000, expected: SaedCalculation.NumberOrSeries)];
        }
        if (thicknesses.Length * defocuses.Length > MaxPanels)
            throw new McpToolException(new McpError("TOO_MANY_POINTS", $"{thicknesses.Length} thicknesses x {defocuses.Length} defocuses = {thicknesses.Length * defocuses.Length} images; at most {MaxPanels}.", "/defocus_nm",
                Suggestion: "Use larger steps for thickness_nm or defocus_nm."));

        var field = number("field_nm", 0, 20, DefaultFieldNm, $"field {DefaultFieldNm} nm", $"視野 {DefaultFieldNm} nm", minExclusive: true);
        var pixel = number("pixel_nm", 0.001, 0.1, DefaultPixelNm, $"pixel {DefaultPixelNm} nm", $"ピクセルサイズ {DefaultPixelNm} nm");
        var pixels = (int)Math.Round(field / pixel);
        if (pixels < 8 || pixels > MaxImagePixels)
            throw new McpToolException(new McpError("INVALID_ARGUMENT", $"field_nm / pixel_nm = {pixels} pixels; 8 to {MaxImagePixels}.", "/field_nm",
                // Suggestion: $"Use pixel_nm of at least {field / MaxImagePixels:0.####} nm, or a smaller field.")); // 261211Cl 変更前 (codex 査読: 少なすぎるときも同じ案内)
                Suggestion: pixels < 8 ? $"Use pixel_nm of at most {field / 8:0.####} nm, or a larger field." : $"Use pixel_nm of at least {field / MaxImagePixels:0.####} nm, or a smaller field."));
        if ((long)pixels * pixels * thicknesses.Length * defocuses.Length > MaxImageValues) // 261211Cl 追加 (codex 査読)
            throw new McpToolException(new McpError("TOO_MANY_POINTS", $"{pixels} x {pixels} pixels x {thicknesses.Length * defocuses.Length} images = {(long)pixels * pixels * thicknesses.Length * defocuses.Length} values; at most {MaxImageValues}.", "/field_nm",
                Suggestion: "Use fewer thickness or defocus points, a smaller field or a larger pixel_nm."));

        if (defaults.Count > 0)
            notes.Add(new McpNote("DEFAULT_APPLIED", $"Defaults used (preset {Preset}): " + string.Join(", ", defaults.Select(d => d.En)) + ".",
                $"次の項目には既定値 (プリセット {Preset}) を使用しました: " + string.Join("、", defaults.Select(d => d.Ja)) + "。"));

        var settings = new HrtemImaging.Settings(beams, voltage, cs * 1e6, cc * 1e6, spread / 1000, beta / 1000, aperture / 1000, thicknesses, defocuses, pixels, pixel, model == "linear");
        var request = new Request(crystal, zoneIn, axis, upIn == null ? default : (upIn[0], upIn[1], upIn[2]), settings, cs, cc, spread, beta, aperture, isScherzer, args.ToJson());
        // var job = McpJobs.Start("simulate_hrtem", crystal.Origin, (job, ct) => Run(request, notes, job, ct)); // 261212Ch 変更前
        // var job = McpJobs.Start("simulate_hrtem", crystal, (job, ct) => Run(request, notes, job, ct), request.RawArguments); // 261212Ch 変更前
        var job = McpJobs.Start("simulate_hrtem", crystal, (job, ct) => Run(request, notes, job, ct), request.RawArguments, requestToken: requestToken); // 261220Ch
        var o = new JsonObject { ["job_id"] = job.Id, ["state"] = job.State, ["image_pixels"] = new JsonArray(pixels, pixels), ["thickness_points"] = thicknesses.Length, ["defocus_points"] = defocuses.Length };
        return McpJobs.Started(job, o, $"Started job {job.Id} (HRTEM, {pixels} x {pixels} pixels, {thicknesses.Length} thickness x {defocuses.Length} defocus image(s)). Call job_status, which waits for the end, then job_result.");
    }

    /// <summary>計算の本体 (仕事の糸で動く)</summary>
    static McpJobs.Output Run(Request q, List<McpNote> notes, McpJob job, CancellationToken ct)
    {
        var started = DateTime.UtcNow;
        var s = q.Settings;
        var crystal = q.Crystal.CreateCrystal();
        var (rotation, up) = CrystalOrientation.FromZoneAxis(crystal, q.Axis, q.Up);
        // job.Progress("exit wave and lens transfer", 0, 1); // 261211Cl 変更前
        job.Progress("exit wave and lens transfer", 0, s.ThicknessesNm.Length); // 261211Cl 変更 (codex 査読): 厚さごとに進む・取消を受ける
        ct.ThrowIfCancellationRequested();
        var sw = System.Diagnostics.Stopwatch.StartNew();
        var threads = McpJobs.ThreadCap;
        HrtemImaging.Result r;
        // try { r = HrtemImaging.Simulate(crystal, rotation, s); } // 261211Cl 変更前 (codex 査読: 並列の上限・取消・仕事量)
        // catch (ArgumentException e) { throw new McpToolException(new McpError("INVALID_ARGUMENT", e.Message, "/aperture_mrad", Suggestion: "Use a larger aperture_mrad or \"open\".")); }
        try { r = HrtemImaging.Simulate(crystal, rotation, s, threads, ct, (done, all) => job.Progress("exit wave and lens transfer", done, all), MaxWork); }
        catch (HrtemImaging.LimitException e) when (e.Kind == "work")
        { throw new McpToolException(new McpError("TOO_MANY_POINTS", e.Message, Suggestion: "Use a smaller aperture_mrad, fewer beams, fewer images or fewer pixels" + (s.QuasiCoherent ? "." : ", or coherence_model \"linear\"."))); } // 積の上限なので field を付けない
        catch (HrtemImaging.LimitException e) when (e.Kind == "Beams")
        { throw new McpToolException(new McpError("INVALID_ARGUMENT", e.Message, "/beams", Suggestion: "Use more beams.")); }
        catch (HrtemImaging.LimitException e)
        { throw new McpToolException(new McpError("INVALID_ARGUMENT", e.Message, "/aperture_mrad", Suggestion: "Use a larger aperture_mrad or \"open\".")); }
        catch (ArithmeticException e) { throw new McpToolException(new McpError("NUMERIC_FAILURE", e.Message)); } // 261211Cl 追加 (codex 再査読)
        var seconds = sw.Elapsed.TotalSeconds;
        ct.ThrowIfCancellationRequested();
        job.Progress("writing results", 1, 1);

        int nT = s.ThicknessesNm.Length, nD = s.DefocusesNm.Length, n = s.Pixels;
        var cube = new double[(long)nT * nD * n * n];
        for (int t = 0; t < nT; t++)
            for (int d = 0; d < nD; d++)
                Array.Copy(r.Images[t][d], 0, cube, (long)(t * nD + d) * n * n, n * n);
        // static double contrast(double[] p) { var (mn, mx) = (p.Min(), p.Max()); return mx + mn > 0 ? (mx - mn) / (mx + mn) : 0; } // 261230Cl 変更前 (下の表に展開)
        var table = new McpTable(
            [("thickness", "number", "nm"), ("defocus", "number", "nm"), ("mean", "number", "incident = 1"), ("min", "number", "incident = 1"), ("max", "number", "incident = 1"), ("contrast", "number", "(max-min)/(max+min)")],
            [.. from t in Enumerable.Range(0, nT) from d in Enumerable.Range(0, nD)
                let p = r.Images[t][d]
                // select new object[] { s.ThicknessesNm[t], s.DefocusesNm[d], p.Average(), p.Min(), p.Max(), contrast(p) }]); // 261230Cl 変更前
                let min = p.Min()
                let max = p.Max()
                select new object[] { s.ThicknessesNm[t], s.DefocusesNm[d], p.Average(), min, max, max + min > 0 ? (max - min) / (max + min) : 0 }]); // 261230Cl 変更

        var lambda = UniversalConstants.Convert.EnergyToElectronWaveLength(s.VoltageKv);
        var focusSpread = HrtemImaging.FocusSpreadNm(s.CcNm, s.EnergySpreadFwhmKv, s.VoltageKv);
        double? finite(double x) => double.IsFinite(x) ? x : null;
        var scherzer = s.CsNm == 0 ? double.NaN : HrtemImaging.ScherzerNm(s.CsNm, lambda); // Cs 0 では無い (null)
        var pointRes = HrtemImaging.PointResolutionNm(s.CsNm, lambda);
        var infoLimit = HrtemImaging.InformationLimitNm(focusSpread, lambda);
        var apertureRes = double.IsFinite(s.ApertureRad) ? lambda / (2 * Math.Sin(s.ApertureRad / 2)) : double.NaN; // 絞りを通る最大の空間周波数 2 sin(α/2) / λ (ExtractInsideBeams と同じ) の逆数

        // 261211Cl 追加 (codex 査読): 像の画素で表せる最大の空間周波数 1/(2 画素) より細かい縞 (通るビームの差) は折り返して違う周期で写る
        var fMax = Math.Max(r.MaxFrequencyXNmInv, r.MaxFrequencyYNmInv);
        if (fMax > 1 / (2 * s.PixelNm) * (1 + 1e-9))
            notes.Add(new McpNote("IMAGE_UNDERSAMPLED",
                $"Beams passing the aperture can make fringes (up to {fMax:0.##} /nm) finer than twice the pixel size (Nyquist {1 / (2 * s.PixelNm):0.##} /nm); such fringes may appear with a wrong period (aliasing). Use pixel_nm of at most {Math.Floor(1 / (2 * fMax) * 1e4) / 1e4} nm.",
                $"対物絞りを通過する回折波がつくる格子縞の最大空間周波数は {fMax:0.##} nm⁻¹ で、現在のピクセルサイズのナイキスト周波数 ({1 / (2 * s.PixelNm):0.##} nm⁻¹) を超えています。実際とは異なる周期の縞が現れることがあります (エイリアシング)。pixel_nm を {Math.Floor(1 / (2 * fMax) * 1e4) / 1e4} nm 以下にしてください。", "/pixel_nm"));

        // 成果物
        var dir = job.Directory;
        var zoneText = "[" + string.Join(" ", q.ZoneInput) + "]";
        var name = q.Crystal.Record.name?.Trim();
        var inv = CultureInfo.InvariantCulture;
        var artifacts = new List<McpArtifact>();
        var panels = (from t in Enumerable.Range(0, nT) from d in Enumerable.Range(0, nD)
                      select (r.Images[t][d], nT > 1 && nD > 1 ? $"t {s.ThicknessesNm[t].ToString("0.###", inv)}, Δf {s.DefocusesNm[d].ToString("0.#", inv)} nm" // 格子では短く
                          : $"t {s.ThicknessesNm[t].ToString("0.###", inv)} nm, Δf {s.DefocusesNm[d].ToString("0.#", inv)} nm")).ToArray();
        var condition = $"{s.VoltageKv:0.###} kV  Cs {q.CsMm:0.###} mm  aperture {(double.IsFinite(q.ApertureMrad) ? q.ApertureMrad.ToString("0.#", inv) + " mrad" : "open")}";
        artifacts.Add(ResultStore.Write(dir, "image", "figure", "image/png", "hrtem.png",
            // HaadfCalculation.DrawImages(panels, n, s.PixelNm, $"{name}  {zoneText}  {condition}", maxCols: nD > 1 ? Math.Min(nD, 8) : 4), // 261211Cl 変更前 (codex 査読: デフォーカスが 9 点以上で格子が崩れた)
            // HaadfCalculation.DrawImages(panels, n, s.PixelNm, $"{name}  {zoneText}  {condition}", maxCols: nT > 1 && nD > 1 ? nD : 4, minTile: nT > 1 && nD > 1 ? 76 : 0), // 261218Cl 変更前 (改名)
            StemCalculation.DrawImages(panels, n, s.PixelNm, $"{name}  {zoneText}  {condition}", maxCols: nT > 1 && nD > 1 ? nD : 4, minTile: nT > 1 && nD > 1 ? 76 : 0),
            new JsonObject { ["description"] = "HRTEM images; when both thickness and defocus vary, rows are thicknesses and columns defocuses, otherwise the images run in reading order. Each panel is stretched from its own minimum (black) to maximum (white), given under the panel." }));
        artifacts.Add(ResultStore.WriteNpy(dir, "images", "data", "hrtem.npy", cube, [nT, nD, n, n],
            new JsonObject
            {
                ["shape"] = new JsonArray(nT, nD, n, n), ["dtype"] = "float64",
                ["description"] = "[thickness][defocus][row][column]; intensity relative to the incident beam (1); row 0 is the top (+Y), column 0 the left (-X).",
            }));
        artifacts.Add(ResultStore.WriteCsv(dir, "table", table, "images.csv"));

        // 要約
        var rot = new[] { rotation.E11, rotation.E12, rotation.E13, rotation.E21, rotation.E22, rotation.E23, rotation.E31, rotation.E32, rotation.E33 };
        var first = r.Images[0][0];
        var summary = new JsonObject
        {
            ["crystal_id"] = q.Crystal.CrystalId,
            ["crystal_name"] = name,
            ["preset"] = Preset,
            ["zone_input"] = new JsonArray([.. q.ZoneInput.Select(x => (JsonNode)x)]),
            ["zone_used"] = new JsonArray(q.Axis.U, q.Axis.V, q.Axis.W),
            ["up_hkl_used"] = new JsonArray(up.H, up.K, up.L),
            ["rotation_row_major"] = new JsonArray([.. rot.Select(x => (JsonNode)x)]),
            ["voltage_kv"] = s.VoltageKv, ["wavelength_pm"] = lambda * 1000,
            ["cs_mm"] = q.CsMm, ["cc_mm"] = q.CcMm, ["energy_spread_ev"] = q.EnergySpreadEv, ["beta_mrad"] = q.BetaMrad,
            ["aperture_mrad"] = double.IsFinite(q.ApertureMrad) ? q.ApertureMrad : null, ["coherence_model"] = s.QuasiCoherent ? "linear" : "tcc",
            ["thickness_nm"] = new JsonArray([.. s.ThicknessesNm.Select(x => (JsonNode)x)]),
            ["defocus_nm"] = new JsonArray([.. s.DefocusesNm.Select(x => (JsonNode)x)]),
            ["image_pixels"] = new JsonArray(n, n), ["pixel_nm"] = s.PixelNm, ["field_nm"] = n * s.PixelNm,
            ["image_center"] = "center of the unit cell projected along the zone axis",
            ["optics"] = new JsonObject
            {
                ["scherzer_defocus_nm"] = finite(scherzer), ["point_resolution_nm"] = finite(pointRes), ["information_limit_nm"] = finite(infoLimit),
                ["aperture_cutoff_nm"] = finite(apertureRes), ["focus_spread_nm"] = focusSpread,
            },
            ["intensity_definition"] = "Image intensity relative to the incident beam (1 = the intensity without a specimen and without an aperture).",
            ["beams_requested"] = s.Beams, ["beams_in_aperture"] = r.BeamsInAperture,
            ["elapsed_s"] = Math.Round(seconds, 2),
        };
        summary["text"] = $"HRTEM of {name} ({q.Crystal.RecordKey}) along {zoneText}" + (q.ZoneInput.Length == 4 ? $" (= [{q.Axis.U} {q.Axis.V} {q.Axis.W}])" : "")
            + $", {s.VoltageKv.ToString(inv)} kV, Cs {q.CsMm.ToString(inv)} mm, aperture {(double.IsFinite(q.ApertureMrad) ? q.ApertureMrad.ToString(inv) + " mrad" : "open")} ({r.BeamsInAperture} beams pass), "
            + $"{(s.QuasiCoherent ? "linear-image" : "TCC")} model, {n} x {n} pixels of {s.PixelNm.ToString(inv)} nm, "
            + (nT == 1 ? $"thickness {s.ThicknessesNm[0].ToString(inv)} nm" : $"{nT} thicknesses {s.ThicknessesNm[0].ToString(inv)}–{s.ThicknessesNm[^1].ToString(inv)} nm") + ", "
            + (q.DefocusIsScherzer ? (s.CsNm == 0 ? "defocus 0 nm (Cs 0, so no Scherzer defocus)." : $"Scherzer defocus {scherzer.ToString("0.##", inv)} nm.") : nD == 1 ? $"defocus {s.DefocusesNm[0].ToString(inv)} nm." : $"{nD} defocuses {s.DefocusesNm[0].ToString(inv)}–{s.DefocusesNm[^1].ToString(inv)} nm.")
            + $" Point resolution {(double.IsFinite(pointRes) ? pointRes.ToString("0.###", inv) + " nm" : "not defined (Cs 0)")}, information limit {(double.IsFinite(infoLimit) ? infoLimit.ToString("0.###", inv) + " nm" : "none (no energy spread or Cc)")}"
            + (double.IsFinite(apertureRes) ? $", aperture cut-off {apertureRes.ToString("0.###", inv)} nm" : "") + "."
            + $" First image: mean {first.Average().ToString("0.####", inv)}, range {first.Min().ToString("0.####", inv)}–{first.Max().ToString("0.####", inv)}.";

        var manifest = new JsonObject
        {
            ["schema_version"] = 1,
            ["job_id"] = job.Id,
            ["tool"] = "simulate_hrtem",
            ["state"] = "succeeded",
            ["started_utc"] = started.ToString("O"),
            ["finished_utc"] = DateTime.UtcNow.ToString("O"),
            ["software"] = ResultStore.Software(),
            ["inputs"] = new JsonObject
            {
                ["crystal_id"] = q.Crystal.CrystalId, ["record_key"] = q.Crystal.RecordKey, ["content_sha256"] = q.Crystal.ContentSha256,
                ["source"] = q.Crystal.SourceText, ["source_sha256"] = q.Crystal.SourceSha256, ["citation"] = q.Crystal.Citation,
                ["temperature_k"] = q.Crystal.TemperatureK, ["pressure_gpa"] = q.Crystal.PressureGpa,
                // ["handedness"] = q.Crystal.Material?.Handedness, // 261218Cl 変更前
                ["handedness"] = q.Crystal.Handedness, // 261218Cl 変更 (codex2 repo_structure a4 §3.2: Material を直接読まない)
            },
            ["provenance"] = new JsonObject { ["origin"] = q.Crystal.Origin },
            ["requested"] = q.RawArguments,
            ["effective"] = new JsonObject
            {
                ["preset"] = Preset,
                ["zone_input"] = summary["zone_input"]!.DeepClone(), ["zone_used"] = summary["zone_used"]!.DeepClone(),
                ["up_hkl_used"] = summary["up_hkl_used"]!.DeepClone(), ["rotation_row_major"] = summary["rotation_row_major"]!.DeepClone(),
                ["axes"] = "+Z = zone axis toward the viewer (electrons travel along -Z), +Y = normal of up_hkl, +X = Y x Z; image row 0 is the top (+Y)",
                ["voltage_kv"] = s.VoltageKv, ["cs_mm"] = q.CsMm, ["cc_mm"] = q.CcMm, ["energy_spread_ev_fwhm"] = q.EnergySpreadEv, ["beta_mrad"] = q.BetaMrad,
                ["aperture_mrad"] = double.IsFinite(q.ApertureMrad) ? q.ApertureMrad : null, ["aperture_center"] = "optic axis",
                ["coherence_model"] = summary["coherence_model"]!.DeepClone(),
                ["thickness_nm"] = summary["thickness_nm"]!.DeepClone(), ["defocus_nm"] = summary["defocus_nm"]!.DeepClone(),
                ["image_pixels"] = new JsonArray(n, n), ["pixel_nm"] = s.PixelNm,
                ["beams_requested"] = s.Beams, ["beams_in_aperture"] = r.BeamsInAperture,
                ["beams_in_basis"] = r.BeamsUsed, ["terms_per_pixel"] = r.Terms, ["threads"] = threads, ["threads_applies_to"] = "image synthesis (the exit wave uses the core's own parallelism, as in simulate_saed)", // 261211Cl 追加 (codex 査読)
                ["max_fringe_frequency_nm_inv"] = fMax,
                ["calculation"] = new JsonObject
                {
                    ["method"] = "Bloch wave exit wave (BetheMethod.GetHRTEMImage) with the objective-lens phase chi(q) = pi lambda q^2 (Cs lambda^2 q^2 / 2 + defocus), the objective aperture, " +
                        "and partial coherence: linear image with the spatial (beta) and temporal (focus spread) envelopes, or the transmission cross coefficient",
                    ["focus_spread_nm"] = focusSpread,
                    ["elastic_ion_model"] = BetheMethod.ElasticIonModel.ToString(),
                    ["elastic_factor_table"] = BetheMethod.ElasticFactorTable.ToString(),
                    ["absorption_model"] = BetheMethod.AbsorptionElasticModel.ToString(),
                    ["anisotropic_absorption"] = BetheMethod.AnisotropicAbsorption.ToString(), // 261211Cl 追加 (codex 査読)
                },
            },
            ["quantity"] = new JsonObject { ["intensity"] = summary["intensity_definition"]!.DeepClone() },
            ["notes"] = new JsonArray([.. notes.Select(x => (JsonNode)x.ToJson())]),
            ["artifacts"] = new JsonArray([.. artifacts.Select(a => (JsonNode)a.ToJson())]),
        };
        return new McpJobs.Output(summary, artifacts, table, notes, manifest);
    }
}
