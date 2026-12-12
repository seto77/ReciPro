using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace ReciPro.Mcp;

/// <summary>261211Cl 追加: simulate_haadf (環状の検出器の STEM 像、Bloch 波法の弾性 + TDS)。画面 (FormImageSimulator の STEM) と同じ入射の方向の格子
/// (一辺 ceil(2 × 1.05 α / 刻み)) で <see cref="BetheMethod.RunSTEM"/> を呼び、終わりを仕事の糸で待つ。既定は版つきのプリセット 1 つ
/// (収束 25 mrad・環 80〜250 mrad・理想の補正プローブ = Cs 0・デフォーカス 0・色収差なし・光源の大きさ 0。設計 §9.2)</summary>
internal static class HaadfCalculation
{
    const string Preset = "haadf-261211"; // 既定の条件の版 (結果に必ず表示する)
    const double DefaultVoltageKv = 200, DefaultThicknessNm = 20, DefaultConvergenceMrad = 25, DefaultInnerMrad = 80, DefaultOuterMrad = 250,
        DefaultStepMrad = 0.4, DefaultFieldNm = 2, DefaultPixelNm = 0.01, SliceNm = 1;
    const int DefaultBeams = 80, MaxThicknessPoints = 21, MaxImagePixels = 512, MaxDivision = 400;

    public static readonly McpToolEntry SimulateHaadfTool = new(
        McpToolCatalog.MakeTool("simulate_haadf", "Simulate HAADF-STEM",
            "Start a dynamical annular-detector STEM image calculation (Bloch-wave method; elastic scattering plus thermal diffuse scattering, the same method and incident-direction grid as the ReciPro STEM window) for a crystal_id from resolve_crystal. " +
            "Defaults are one versioned preset (haadf-261211): convergence 25 mrad, detector 80-250 mrad, an ideal corrected probe (Cs 0, defocus 0, no chromatic spread, point source), 80 beams, 20 nm, a 2 nm x 2 nm field at 0.01 nm per pixel. " +
            "The image is periodic; its center is the center of the unit cell projected along the zone axis; +Y is the normal of up_hkl. " +
            "Intensity is the fraction of incident electrons that reach the detector (1 = every electron). thickness_nm is one value or {start, stop, step} (up to 21 points). " +
            "Needs displacement parameters (TDS is the main HAADF signal): a record without them is refused (MISSING_ADP). " +
            "Returns a job_id at once: poll job_status, then call job_result. Pass notes[] on to the user.",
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
                "convergence_mrad": { "type": "number", "exclusiveMinimum": 0, "maximum": 100, "default": 25, "description": "Probe semi-angle (mrad)." },
                "detector_mrad": { "type": "array", "items": { "type": "number", "minimum": 0, "maximum": 1000 }, "minItems": 2, "maxItems": 2, "default": [80, 250],
                                   "description": "Inner and outer semi-angles of the annular detector (mrad)." },
                "angular_step_mrad": { "type": "number", "exclusiveMinimum": 0, "maximum": 10, "default": 0.4,
                                       "description": "Sampling of the probe cone (mrad); the grid is ceil(2 x 1.05 x convergence / step) points across (at most 400)." },
                "beams": { "type": "integer", "minimum": 8, "maximum": 1000, "default": 80, "description": "Number of Bloch waves (beams) in the basis." },
                "thickness_nm": {
                  "oneOf": [
                    { "type": "number", "exclusiveMinimum": 0, "maximum": 1000 },
                    { "type": "object",
                      "properties": { "start": { "type": "number", "exclusiveMinimum": 0, "maximum": 1000 }, "stop": { "type": "number", "exclusiveMinimum": 0, "maximum": 1000 }, "step": { "type": "number", "minimum": 0.000001, "maximum": 1000 } },
                      "required": ["start", "stop", "step"], "additionalProperties": false }
                  ],
                  "default": 20
                },
                "field_nm": { "type": "number", "exclusiveMinimum": 0, "maximum": 20, "default": 2, "description": "Width and height of the square image (nm)." },
                "pixel_nm": { "type": "number", "minimum": 0.001, "maximum": 0.1, "default": 0.01, "description": "Pixel size (nm). The image is field_nm / pixel_nm pixels across (at most 512)." },
                "defocus_nm": { "type": "number", "minimum": -1000, "maximum": 1000, "default": 0 },
                "cs_mm": { "type": "number", "minimum": -10, "maximum": 10, "default": 0, "description": "Spherical aberration (mm)." },
                "source_fwhm_nm": { "type": "number", "minimum": 0, "maximum": 1, "default": 0, "description": "Effective source size (FWHM, nm); the image is blurred by this Gaussian." }
              },
              "required": ["crystal_id"],
              "additionalProperties": false
            }
            """, readOnly: false, idempotent: false),
        (args, ct) => ValueTask.FromResult(Start(args)),
        ["crystal_id", "zone", "up_hkl", "voltage_kv", "convergence_mrad", "detector_mrad", "angular_step_mrad", "beams", "thickness_nm", "field_nm", "pixel_nm", "defocus_nm", "cs_mm", "source_fwhm_nm"]);

    sealed record Request(ResolvedCrystal Crystal, int[] ZoneInput, (int U, int V, int W) Axis, (int H, int K, int L) Up, double VoltageKv,
        double ConvergenceMrad, double InnerMrad, double OuterMrad, double StepMrad, int Division, int Beams, double[] Thicknesses,
        int ImagePixels, double PixelNm, double DefocusNm, double CsMm, double SourceFwhmNm, JsonNode RawArguments);

    /// <summary>入力を確かめ、既定を補って、仕事を始める</summary>
    static ModelContextProtocol.Protocol.CallToolResult Start(McpArgs args)
    {
        var crystal = CrystalCatalog.Get(args.String("crystal_id", 1, 160, required: true));
        var (missing, total, _) = CrystalCatalog.AdpStats(crystal.CreateCrystal());
        if (missing == total)
            // throw new McpToolException(new McpError("MISSING_ADP", // 261211Cl 変更前 (利用者の CIF: 名前を返さない・案内を分ける)
            //     $"{crystal.Record.name?.Trim()} ({crystal.RecordKey}) has no atomic displacement parameters; HAADF needs them (thermal diffuse scattering is most of the signal).", "/crystal_id",
            //     Suggestion: "Choose a record of the same phase with displacement parameters (resolve_crystal reports adp for each candidate)."));
            throw new McpToolException(crystal.Origin == "user"
                ? new McpError("MISSING_ADP", "The imported structure has no atomic displacement parameters; HAADF needs them (thermal diffuse scattering is most of the signal).", "/crystal_id",
                    Suggestion: "Add displacement parameters (_atom_site_U_iso_or_equiv or B_iso, or the aniso loop) to the CIF and import it again.")
                : new McpError("MISSING_ADP",
                    $"{crystal.Record.name?.Trim()} ({crystal.RecordKey}) has no atomic displacement parameters; HAADF needs them (thermal diffuse scattering is most of the signal).", "/crystal_id",
                    Suggestion: "Choose a record of the same phase with displacement parameters (resolve_crystal reports adp for each candidate)."));
        var notes = new List<McpNote>(crystal.Notes);
        var defaults = new List<(string En, string Ja)>();
        void addDefault(string en, string ja) => defaults.Add((en, ja));
        var (zoneIn, axis, upIn) = SaedCalculation.ReadOrientation(args, crystal, notes, addDefault);

        var voltage = args.Number("voltage_kv", 1, 1000, double.NaN);
        if (double.IsNaN(voltage)) { voltage = DefaultVoltageKv; addDefault($"accelerating voltage {DefaultVoltageKv} kV", $"加速電圧 {DefaultVoltageKv} kV"); }
        var conv = args.Number("convergence_mrad", 0, 100, double.NaN, minExclusive: true);
        if (double.IsNaN(conv)) { conv = DefaultConvergenceMrad; addDefault($"convergence semi-angle {DefaultConvergenceMrad} mrad", $"収束半角 {DefaultConvergenceMrad} mrad"); }
        double inner, outer;
        if (!args.Has("detector_mrad")) { (inner, outer) = (DefaultInnerMrad, DefaultOuterMrad); addDefault($"detector {DefaultInnerMrad}-{DefaultOuterMrad} mrad", $"検出器 {DefaultInnerMrad}〜{DefaultOuterMrad} mrad"); }
        else
        {
            var d = args.Raw("detector_mrad");
            if (d.ValueKind != JsonValueKind.Array || d.GetArrayLength() != 2)
                throw new McpToolException(new McpError("INVALID_ARGUMENT", "detector_mrad is [inner, outer].", "/detector_mrad"));
            inner = McpArgs.NumberOf(d[0], "detector_mrad/0", 0, 1000);
            outer = McpArgs.NumberOf(d[1], "detector_mrad/1", 0, 1000);
            if (!(outer > inner)) throw new McpToolException(new McpError("INVALID_ARGUMENT", "The outer angle must be larger than the inner angle.", "/detector_mrad", Expected: "[inner, outer] with inner < outer"));
        }
        var step = args.Number("angular_step_mrad", 0, 10, double.NaN, minExclusive: true);
        if (double.IsNaN(step)) { step = DefaultStepMrad; addDefault($"angular step {DefaultStepMrad} mrad", $"角度の刻み {DefaultStepMrad} mrad"); }
        var division = (int)Math.Ceiling(conv * 2 * 1.05 / step); // 画面 (FormImageSimulator.StemProbeDivision) と同じ式
        if (division < 4)
            throw new McpToolException(new McpError("INVALID_ARGUMENT", $"angular_step_mrad {step} is too coarse for convergence {conv} mrad.", "/angular_step_mrad",
                Suggestion: $"Use a step of at most {conv * 2 * 1.05 / 4:0.###} mrad."));
        if (division > MaxDivision)
            throw new McpToolException(new McpError("TOO_MANY_POINTS", $"{division} points across the probe cone; at most {MaxDivision}.", "/angular_step_mrad",
                Suggestion: $"Use angular_step_mrad of at least {Math.Ceiling(conv * 2 * 1.05 / MaxDivision * 1000) / 1000:0.###} mrad."));
        var beams = args.Int("beams", 8, 1000, -1);
        if (beams < 0) { beams = DefaultBeams; addDefault($"{DefaultBeams} beams (Bloch waves)", $"ビーム (Bloch 波) {DefaultBeams} 本"); }

        double[] thicknesses;
        if (!args.Has("thickness_nm")) { thicknesses = [DefaultThicknessNm]; addDefault($"thickness {DefaultThicknessNm} nm", $"厚さ {DefaultThicknessNm} nm"); }
        else
        {
            var t = args.Raw("thickness_nm");
            // thicknesses = t.ValueKind == JsonValueKind.Object ? SaedCalculation.ThicknessSeries(t, MaxThicknessPoints) : [McpArgs.NumberOf(t, "thickness_nm", 0, 1000, minExclusive: true)]; // 261211Cl 変更前 (codex2 査読: 系列だけ 1000 nm を超えられた)
            // if (thicknesses[0] <= 0) throw new McpToolException(new McpError("INVALID_ARGUMENT", "thickness_nm must be positive.", "/thickness_nm"));
            thicknesses = t.ValueKind == JsonValueKind.Object ? SaedCalculation.ThicknessSeries(t, MaxThicknessPoints, 1000, positive: true) : [McpArgs.NumberOf(t, "thickness_nm", 0, 1000, minExclusive: true)];
        }

        var field = args.Number("field_nm", 0, 20, double.NaN, minExclusive: true);
        var pixel = args.Number("pixel_nm", 0.001, 0.1, double.NaN);
        if (double.IsNaN(field)) { field = DefaultFieldNm; addDefault($"field {DefaultFieldNm} nm", $"視野 {DefaultFieldNm} nm"); }
        if (double.IsNaN(pixel)) { pixel = DefaultPixelNm; addDefault($"pixel {DefaultPixelNm} nm", $"画素 {DefaultPixelNm} nm"); }
        var pixels = (int)Math.Round(field / pixel);
        if (pixels < 8 || pixels > MaxImagePixels)
            throw new McpToolException(new McpError("INVALID_ARGUMENT", $"field_nm / pixel_nm = {pixels} pixels; 8 to {MaxImagePixels}.", "/field_nm",
                Suggestion: $"Use pixel_nm of at least {field / MaxImagePixels:0.####} nm, or a smaller field."));
        var defocus = args.Number("defocus_nm", -1000, 1000, 0);
        var cs = args.Number("cs_mm", -10, 10, 0);
        var source = args.Number("source_fwhm_nm", 0, 1, 0);
        // if (!args.Has("defocus_nm") && !args.Has("cs_mm") && !args.Has("source_fwhm_nm")) // 261211Cl 変更前 (codex2 査読: 1 つだけ指定すると残りの既定が注記から消えた)
        //     addDefault("an ideal corrected probe (Cs 0, defocus 0, point source)", "理想の補正プローブ (Cs 0・デフォーカス 0・点光源)");
        if (!args.Has("defocus_nm") && !args.Has("cs_mm") && !args.Has("source_fwhm_nm"))
            addDefault("an ideal corrected probe (Cs 0, defocus 0, point source)", "理想の補正プローブ (Cs 0・デフォーカス 0・点光源)");
        else // 261211Cl 追加: 省いたものを 1 つずつ
        {
            if (!args.Has("cs_mm")) addDefault("Cs 0 mm", "Cs 0 mm");
            if (!args.Has("defocus_nm")) addDefault("defocus 0 nm", "デフォーカス 0 nm");
            if (!args.Has("source_fwhm_nm")) addDefault("point source (source size 0)", "点光源 (光源の大きさ 0)");
        }

        // 261211Cl 追加 (codex2 査読 #7): 核の作業域の下限の見積もり。核は全スライスの透過係数 16·S·K·N と、固有ベクトル 16·K'·N² (K' = 対称で減らした代表の方向) の
        //   小さい方の経路を選べる。K' は最大で 1/48 まで減るので、それでも物理メモリの半分を超える要求は走らせても終わらない
        var dirsInCone = Enumerable.Range(0, division * division).Count(i => { double r = division / 2.0, x = i % division - r + 0.5, y = i / division - r + 0.5; return x * x + y * y <= r * r; });
        var slices = thicknesses.Sum(t => Math.Ceiling(t / SliceNm));
        var lowerBound = 16.0 * Math.Min(slices * dirsInCone * beams, dirsInCone / 48.0 * beams * beams);
        var physical = (double)GC.GetGCMemoryInfo().TotalAvailableMemoryBytes;
        if (lowerBound > physical / 2)
            throw new McpToolException(new McpError("TOO_LARGE", $"The calculation needs at least about {lowerBound / (1 << 30):0.#} GiB of working memory ({dirsInCone:#,0} incident directions, {beams} beams, {slices:#,0} slices); this computer has {physical / (1 << 30):0.#} GiB.",
                "/angular_step_mrad", Suggestion: "Use a larger angular_step_mrad, fewer beams, or fewer or thinner thicknesses."));

        if (defaults.Count > 0)
            notes.Add(new McpNote("DEFAULT_APPLIED", $"Defaults used (preset {Preset}): " + string.Join(", ", defaults.Select(d => d.En)) + ".",
                $"既定で補いました (プリセット {Preset}): " + string.Join("、", defaults.Select(d => d.Ja)) + "。"));

        var request = new Request(crystal, zoneIn, axis, upIn == null ? default : (upIn[0], upIn[1], upIn[2]), voltage, conv, inner, outer, step, division, beams, thicknesses,
            pixels, pixel, defocus, cs, source, args.ToJson());
        // var job = McpJobs.Start("simulate_haadf", crystal.Origin, (job, ct) => Run(request, notes, job, ct)); // 261212Ch 変更前
        var job = McpJobs.Start("simulate_haadf", crystal, (job, ct) => Run(request, notes, job, ct), request.RawArguments); // 261212Ch
        var o = new JsonObject { ["job_id"] = job.Id, ["state"] = job.State, ["probe_grid_across"] = division, ["image_pixels"] = new JsonArray(pixels, pixels), ["thickness_points"] = thicknesses.Length };
        // return McpToolCatalog.Ok(o, $"Started job {job.Id} (HAADF-STEM, ...)"); // 261211Cl 変更前
        return McpJobs.Started(job, o, $"Started job {job.Id} (HAADF-STEM, {pixels} x {pixels} pixels, {thicknesses.Length} thickness point(s)). This may take minutes. Poll job_status, then call job_result.");
    }

    /// <summary>計算の本体 (仕事の糸で動く)</summary>
    static McpJobs.Output Run(Request q, List<McpNote> notes, McpJob job, CancellationToken ct)
    {
        var started = DateTime.UtcNow;
        var crystal = q.Crystal.CreateCrystal();
        var (rotation, up) = CrystalOrientation.FromZoneAxis(crystal, q.Axis, q.Up);
        crystal.RotationMatrix = new Matrix3D(rotation); // 像の原点 (投影した単位胞の中心) は結晶の向きで決まる (画面と同じ)
        var bethe = new BetheMethod(crystal);

        // 入射の方向 (画面の simulateSTEM と同じ格子: 半角の 1.05 倍まで)
        int div = q.Division;
        double sin = Math.Sin(q.ConvergenceMrad * 1.05 / 1000), radius = div / 2.0;
        var dirs = new Vector3DBase[div * div];
        for (int h = 0; h < div; h++)
            for (int w = 0; w < div; w++)
            {
                var x = (w - radius + 0.5) / (radius - 0.5) * sin;
                var y = -(h - radius + 0.5) / (radius - 0.5) * sin;
                dirs[h * div + w] = new Vector3DBase(x, y, -Math.Sqrt(1 - x * x - y * y));
            }
        var threads = McpJobs.ThreadCap;
        void progress(object s, ProgressChangedEventArgs e)
        {
            if (e.UserState is not StemProgressInfo p) return;
            var stage = p.Stage switch
            {
                StemStage.EigenSolve => "eigen solutions (incident directions)",
                StemStage.ElasticQ => "elastic image",
                StemStage.PotentialMatrix => "absorptive potentials",
                StemStage.InelasticQ => "thermal diffuse scattering",
                _ => p.Stage.ToString(),
            };
            job.Progress(stage, (int)Math.Round(Math.Clamp(p.Fraction, 0, 1) * 1000), 1000);
        }
        bethe.StemProgressChanged += progress;
        var sw = System.Diagnostics.Stopwatch.StartNew();
        // 261211Cl 追加 (codex 査読 r_usability): HOLZ の基底と TDS の核は、核と同じ規則 (研究用の環境変数、無ければ既定) でここで決めて渡し、manifest に残す (show_result が画面に同じ値を渡す)
        var holzBothSides = Environment.GetEnvironmentVariable("RECIPRO_STEM_HOLZ_BOTHSIDES") != "0";
        var tdsKernel = Environment.GetEnvironmentVariable("RECIPRO_STEM_TDS_NONLOCAL") == "1" ? StemTdsKernel.Midpoint : StemTdsKernel.Local;
        try
        {
            McpJobs.RunWorker(h => bethe.StemCompleted += h, h => bethe.StemCompleted -= h,
                // () => bethe.RunSTEM(q.Beams, q.VoltageKv, q.CsMm * 1e6, 0, SliceNm, new Size(q.ImagePixels, q.ImagePixels), q.PixelNm, q.SourceFwhmNm, // 261211Cl 変更前
                //     rotation, q.Thicknesses, [q.DefocusNm], dirs, q.ConvergenceMrad / 1000, q.InnerMrad / 1000, q.OuterMrad / 1000, thread: threads),
                () => bethe.RunSTEM(q.Beams, q.VoltageKv, q.CsMm * 1e6, 0, SliceNm, new Size(q.ImagePixels, q.ImagePixels), q.PixelNm, q.SourceFwhmNm,
                    rotation, q.Thicknesses, [q.DefocusNm], dirs, q.ConvergenceMrad / 1000, q.InnerMrad / 1000, q.OuterMrad / 1000, thread: threads,
                    holzBothSides: holzBothSides, tdsKernel: tdsKernel), // 261211Cl 変更
                bethe.CancelSTEM, ct);
        }
        finally { bethe.StemProgressChanged -= progress; }
        var seconds = sw.Elapsed.TotalSeconds;
        var r = bethe.ResultStem ?? throw new InvalidOperationException("The STEM calculation finished without a result.");
        job.Progress("writing results", 1, 1);

        int nT = q.Thicknesses.Length, n = q.ImagePixels;
        double[] plane(StemImageStack s, int t) => s.Planes[t][0];
        var cube = new double[(long)nT * 3 * n * n];
        for (int t = 0; t < nT; t++)
        {
            Array.Copy(plane(r.ImageBoth, t), 0, cube, (long)(t * 3 + 0) * n * n, n * n);
            Array.Copy(plane(r.ImageEla, t), 0, cube, (long)(t * 3 + 1) * n * n, n * n);
            Array.Copy(plane(r.ImageTDS, t), 0, cube, (long)(t * 3 + 2) * n * n, n * n);
        }
        if (cube.Any(v => !double.IsFinite(v)))
            throw new McpToolException(new McpError("NUMERIC_FAILURE", "STEM: some image values are not finite."));

        var table = new McpTable(
            [("thickness", "number", "nm"), ("total_mean", "number", "fraction of incident electrons"), ("total_min", "number", "fraction of incident electrons"),
             ("total_max", "number", "fraction of incident electrons"), ("elastic_mean", "number", "fraction of incident electrons"), ("tds_mean", "number", "fraction of incident electrons")],
            [.. Enumerable.Range(0, nT).Select(t => new object[]
                { q.Thicknesses[t], plane(r.ImageBoth, t).Average(), plane(r.ImageBoth, t).Min(), plane(r.ImageBoth, t).Max(), plane(r.ImageEla, t).Average(), plane(r.ImageTDS, t).Average() })]);

        // 基底の開示 (検出器の中の HOLZ の環の帯が基底に半分も入っていない)
        if (r.Basis is { HolzRingUndercovered: true } basis)
            // notes.Add(new McpNote("HOLZ_RING_UNDERCOVERED", // 261211Cl 変更前 (codex2 査読: 誤差の向きと大きさは本数からは決まらない。Au で TDS が高めになった例がある)
            //     $"Few beams of the HOLZ ring reaching the detector are in the basis ({basis.HolzRingText}); the elastic intensity of that ring is missing and the image may be a few percent low. Check by raising beams.",
            //     $"検出器に届く HOLZ の環のビームが基底にあまり入っていません ({basis.HolzRingText})。その環の弾性の強度が欠け、像が数 % 低めになることがあります。ビームの数を増やして確かめてください。"));
            notes.Add(new McpNote("HOLZ_RING_UNDERCOVERED",
                $"Few beams of the HOLZ ring reaching the detector are in the basis ({basis.HolzRingText}); that ring's elastic intensity is missing and the elastic and TDS parts can both be off (often by a few percent, in either direction). Raise beams until the result stops changing.",
                $"検出器に届く HOLZ の環のビームが基底にあまり入っていません ({basis.HolzRingText})。その環の弾性の強度が欠け、弾性と TDS の両方がずれることがあります (多くは数 %、向きは場合による)。結果が変わらなくなるまでビームの数を増やして確かめてください。"));

        // 成果物
        var dir = job.Directory;
        var zoneText = "[" + string.Join(" ", q.ZoneInput) + "]";
        var name = q.Crystal.Record.name?.Trim();
        var inv = CultureInfo.InvariantCulture;
        var artifacts = new List<McpArtifact>();
        var last = nT - 1;
        var condition = $"{q.VoltageKv:0.###} kV  α {q.ConvergenceMrad:0.##} mrad  {q.InnerMrad:0.##}–{q.OuterMrad:0.##} mrad";
        artifacts.Add(ResultStore.Write(dir, "image", "figure", "image/png", "haadf.png",
            DrawImages([.. Enumerable.Range(0, nT).Select(t => (plane(r.ImageBoth, t), $"t = {q.Thicknesses[t].ToString("0.###", inv)} nm"))], n, q.PixelNm,
                $"{name}  {zoneText}  {condition}  (total)"),
            new JsonObject { ["description"] = "HAADF image (elastic + TDS) at each thickness; each panel is stretched from its own minimum (black) to maximum (white), given under the panel." }));
        artifacts.Add(ResultStore.Write(dir, "components", "figure", "image/png", "components.png",
            DrawImages([(plane(r.ImageBoth, last), "total"), (plane(r.ImageEla, last), "elastic"), (plane(r.ImageTDS, last), "TDS")], n, q.PixelNm,
                $"{name}  {zoneText}  t = {q.Thicknesses[last].ToString("0.###", inv)} nm"),
            new JsonObject { ["thickness_nm"] = q.Thicknesses[last], ["description"] = "Total, elastic and TDS parts at the last thickness; each panel has its own minimum-maximum stretch." }));
        // artifacts.Add(ResultStore.Write(dir, "images", "data", "application/x-npy", "haadf.npy", ResultStore.Npy(cube, [nT, 3, n, n]), // 261211Cl 変更前 (codex2 査読 #6)
        artifacts.Add(ResultStore.WriteNpy(dir, "images", "data", "haadf.npy", cube, [nT, 3, n, n],
            new JsonObject
            {
                ["shape"] = new JsonArray(nT, 3, n, n), ["dtype"] = "float64",
                ["description"] = "[thickness][component][row][column]; component 0 = total, 1 = elastic, 2 = TDS; fraction of incident electrons reaching the detector; row 0 is the top (+Y), column 0 the left (-X).",
            }));
        artifacts.Add(ResultStore.WriteCsv(dir, "table", table, "thickness.csv"));

        // 要約
        var rot = new[] { rotation.E11, rotation.E12, rotation.E13, rotation.E21, rotation.E22, rotation.E23, rotation.E31, rotation.E32, rotation.E33 };
        var b = r.Basis;
        double mean(StemImageStack s) => plane(s, last).Average();
        double contrast(StemImageStack s) { var p = plane(s, last); var (mn, mx) = (p.Min(), p.Max()); return mx + mn > 0 ? (mx - mn) / (mx + mn) : 0; }
        var summary = new JsonObject
        {
            ["crystal_id"] = q.Crystal.CrystalId,
            ["crystal_name"] = name,
            ["preset"] = Preset,
            ["zone_input"] = new JsonArray([.. q.ZoneInput.Select(x => (JsonNode)x)]),
            ["zone_used"] = new JsonArray(q.Axis.U, q.Axis.V, q.Axis.W),
            ["up_hkl_used"] = new JsonArray(up.H, up.K, up.L),
            ["rotation_row_major"] = new JsonArray([.. rot.Select(x => (JsonNode)x)]),
            ["voltage_kv"] = q.VoltageKv,
            ["convergence_mrad"] = q.ConvergenceMrad,
            ["detector_mrad"] = new JsonArray(q.InnerMrad, q.OuterMrad),
            ["defocus_nm"] = q.DefocusNm, ["cs_mm"] = q.CsMm, ["source_fwhm_nm"] = q.SourceFwhmNm,
            ["image_pixels"] = new JsonArray(n, n), ["pixel_nm"] = q.PixelNm, ["field_nm"] = n * q.PixelNm,
            ["image_center"] = "center of the unit cell projected along the zone axis",
            ["thickness_points"] = nT,
            ["thickness_nm_first"] = q.Thicknesses[0],
            ["thickness_nm_last"] = q.Thicknesses[^1],
            ["intensity_definition"] = "Fraction of incident electrons that reach the annular detector (elastic + thermal diffuse scattering); 1 = every incident electron.",
            ["total_mean_last"] = mean(r.ImageBoth), ["elastic_mean_last"] = mean(r.ImageEla), ["tds_mean_last"] = mean(r.ImageTDS),
            ["total_contrast_last"] = contrast(r.ImageBoth),
            ["beams_requested"] = q.Beams, ["beams_used"] = b?.BeamCount,
            ["basis"] = b?.ShortText,
            ["incident_directions_used"] = r.IncidentDirectionCount,
            ["symmetry_used"] = string.IsNullOrEmpty(r.SymmetryDetail) ? null : r.SymmetryDetail,
            ["elapsed_s"] = Math.Round(seconds, 2),
        };
        summary["text"] = $"HAADF-STEM of {name} ({q.Crystal.RecordKey}) along {zoneText}" + (q.ZoneInput.Length == 4 ? $" (= [{q.Axis.U} {q.Axis.V} {q.Axis.W}])" : "")
            + $", {q.VoltageKv.ToString(inv)} kV, convergence {q.ConvergenceMrad.ToString(inv)} mrad, detector {q.InnerMrad.ToString(inv)}–{q.OuterMrad.ToString(inv)} mrad, {b?.BeamCount} beams, "
            + $"{n} x {n} pixels of {q.PixelNm.ToString(inv)} nm, "
            + (nT == 1 ? $"thickness {q.Thicknesses[0].ToString(inv)} nm." : $"{nT} thicknesses {q.Thicknesses[0].ToString(inv)}–{q.Thicknesses[^1].ToString(inv)} nm.")
            // + $" At {q.Thicknesses[last].ToString(inv)} nm the detector receives {mean(r.ImageBoth).ToString("0.####", inv)} of the incident electrons on average" // 261212Cl 変更前 (小さい値が 0 と出た)
            + $" At {q.Thicknesses[last].ToString(inv)} nm the detector receives {mean(r.ImageBoth).ToString("G4", inv)} of the incident electrons on average" // 261212Cl 変更
            // + $" (elastic {mean(r.ImageEla).ToString("0.####", inv)}, TDS {mean(r.ImageTDS).ToString("0.####", inv)}); image range {plane(r.ImageBoth, last).Min().ToString("0.####", inv)}–{plane(r.ImageBoth, last).Max().ToString("0.####", inv)}."; // 261212Cl 変更前 (小さい値が 0 と出た)
            + $" (elastic {mean(r.ImageEla).ToString("G4", inv)}, TDS {mean(r.ImageTDS).ToString("G4", inv)}); image range {plane(r.ImageBoth, last).Min().ToString("G4", inv)}–{plane(r.ImageBoth, last).Max().ToString("G4", inv)}."; // 261212Cl 変更

        // manifest (最後に確定)
        var manifest = new JsonObject
        {
            ["schema_version"] = 1,
            ["job_id"] = job.Id,
            ["tool"] = "simulate_haadf",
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
                ["handedness"] = q.Crystal.Material?.Handedness,
            },
            ["provenance"] = new JsonObject { ["origin"] = q.Crystal.Origin },
            ["requested"] = q.RawArguments,
            ["effective"] = new JsonObject
            {
                ["preset"] = Preset,
                ["zone_input"] = summary["zone_input"]!.DeepClone(), ["zone_used"] = summary["zone_used"]!.DeepClone(),
                ["up_hkl_used"] = summary["up_hkl_used"]!.DeepClone(), ["rotation_row_major"] = summary["rotation_row_major"]!.DeepClone(),
                ["axes"] = "+Z = zone axis toward the viewer (electrons travel along -Z), +Y = normal of up_hkl, +X = Y x Z; image row 0 is the top (+Y)",
                ["voltage_kv"] = q.VoltageKv, ["convergence_mrad"] = q.ConvergenceMrad, ["detector_mrad"] = new JsonArray(q.InnerMrad, q.OuterMrad),
                ["angular_step_mrad"] = q.StepMrad,
                ["incident_direction_grid"] = $"{div} x {div} square grid of tilts out to 1.05 x the convergence semi-angle (the ReciPro STEM window's grid)",
                ["defocus_nm"] = q.DefocusNm, ["cs_mm"] = q.CsMm, ["chromatic_delta_nm"] = 0, ["source_fwhm_nm"] = q.SourceFwhmNm,
                ["image_pixels"] = new JsonArray(n, n), ["pixel_nm"] = q.PixelNm,
                ["tds_slice_nm"] = SliceNm,
                ["beams_requested"] = q.Beams, ["beams_used"] = b?.BeamCount,
                ["thickness_nm"] = new JsonArray([.. q.Thicknesses.Select(x => (JsonNode)x)]),
                ["calculation"] = new JsonObject
                {
                    ["method"] = "Bloch wave (BetheMethod.RunSTEM): elastic image plus thermal diffuse scattering (TDS) from the absorptive potential, integrated over the detector",
                    ["threads"] = threads,
                    ["holz_both_sides"] = holzBothSides, ["tds_kernel"] = tdsKernel == StemTdsKernel.Midpoint ? "midpoint" : "local", // 261211Cl 追加 (codex 査読 r_usability)
                    // 261211Cl 追加 (codex2 査読): 核の TDS の積分を変える研究用の環境変数 (空 = 既定。深さの位相あり・方位角 48 点の周期則)
                    ["environment"] = new JsonObject
                    {
                        ["RECIPRO_STEM_TDS_ZPHASE"] = Environment.GetEnvironmentVariable("RECIPRO_STEM_TDS_ZPHASE"),
                        ["RECIPRO_STEM_TDS_PHI"] = Environment.GetEnvironmentVariable("RECIPRO_STEM_TDS_PHI"),
                        ["RECIPRO_STEM_ALLSLICE"] = Environment.GetEnvironmentVariable("RECIPRO_STEM_ALLSLICE"),
                        ["RECIPRO_STEM_HOLZ_BOTHSIDES"] = Environment.GetEnvironmentVariable("RECIPRO_STEM_HOLZ_BOTHSIDES"), // 261211Cl 追加
                        ["RECIPRO_STEM_TDS_NONLOCAL"] = Environment.GetEnvironmentVariable("RECIPRO_STEM_TDS_NONLOCAL"), // 261211Cl 追加
                        ["RECIPRO_STEM_HOLZ_TOTAL"] = Environment.GetEnvironmentVariable("RECIPRO_STEM_HOLZ_TOTAL"), // 261211Cl 追加 (研究用の両側の本数の規則。show_result は引き継がない)
                    },
                    ["basis"] = b?.DetailText,
                    ["incident_directions_used"] = r.IncidentDirectionCount,
                    ["zone_axis_symmetry"] = string.IsNullOrEmpty(r.SymmetryDetail) ? "not used" : r.SymmetryDetail,
                    ["path"] = r.PathDetail,
                    ["absorption_detail"] = string.IsNullOrEmpty(r.AbsorptionDetail) ? null : r.AbsorptionDetail,
                    ["reference_quality"] = r.ReferenceQuality?.ToString(),
                    ["elastic_ion_model"] = BetheMethod.ElasticIonModel.ToString(),
                    ["elastic_factor_table"] = BetheMethod.ElasticFactorTable.ToString(),
                    ["absorption_model"] = BetheMethod.AbsorptionElasticModel.ToString(),
                    ["anisotropic_absorption"] = BetheMethod.AnisotropicAbsorption.ToString(),
                    ["surface_normal"] = new JsonArray(bethe.Surface.X, bethe.Surface.Y, bethe.Surface.Z),
                },
            },
            ["quantity"] = new JsonObject { ["intensity"] = summary["intensity_definition"]!.DeepClone() },
            ["notes"] = new JsonArray([.. notes.Select(x => (JsonNode)x.ToJson())]),
            ["artifacts"] = new JsonArray([.. artifacts.Select(a => (JsonNode)a.ToJson())]),
        };
        // ResultStore.CommitManifest(dir, manifest); // 261211Cl 変更前 (codex2 査読 #5: manifest は取消の受付と同じ鍵の中で McpJobs が確定する)
        // artifacts.Add(new McpArtifact("manifest", "manifest", "application/json", "manifest.json", new FileInfo(Path.Combine(dir, "manifest.json")).Length, null));
        // return new McpJobs.Output(summary, artifacts, table, notes); // 261211Cl 変更前
        return new McpJobs.Output(summary, artifacts, table, notes, manifest); // 261211Cl 変更
    }

    #region 図
    /// <summary>像を横に並べる (論理 幅 400、最大 4 列)。各像は自分の最小 (黒) 〜 最大 (白) に伸ばし、下に名前と値の範囲。1 枚目の下に目盛り</summary>
    // static byte[] DrawImages((double[] Image, string Label)[] panels, int n, double pixelNm, string title) // 261211Cl 変更前
    internal static byte[] DrawImages((double[] Image, string Label)[] panels, int n, double pixelNm, string title, int maxCols = 4, float minTile = 0) // 261211Cl 変更: simulate_hrtem と共有 (厚さ × デフォーカスの格子は列の数を変える。minTile は像の最小の幅で、足りなければ図を広げる)
    {
        // int count = panels.Length, cols = Math.Min(4, count), rows = (count + cols - 1) / cols; // 261211Cl 変更前
        int count = panels.Length, cols = Math.Min(maxCols, count), rows = (count + cols - 1) / cols;
        // const float W = 400, top = 24, pad = 6, caption = 20; // 261211Cl 変更前
        const float top = 24, pad = 6, caption = 20;
        var W = Math.Max(400f, pad + cols * (minTile + pad));
        var tile = Math.Min(count == 1 ? 260f : 190f, (W - pad * (cols + 1)) / cols);
        var H = top + rows * (tile + caption + pad) + 6;
        var S = SaedCalculation.Scale;
        int bw = (int)(W * S), bh = (int)(H * S), ts = (int)(tile * S);
        var px32 = new int[bw * bh];
        Array.Fill(px32, unchecked((int)0xFFFFFFFF));
        var ranges = new (double Min, double Max)[count];
        for (int i = 0; i < count; i++)
        {
            var img = panels[i].Image;
            var (mn, mx) = (img.Min(), img.Max());
            ranges[i] = (mn, mx);
            int ox = (int)((pad + i % cols * (tile + pad)) * S), oy = (int)((top + i / cols * (tile + caption + pad)) * S);
            for (int y = 0; y < ts; y++)
                for (int x = 0; x < ts; x++)
                {
                    var v = img[Math.Min(n - 1, y * n / ts) * n + Math.Min(n - 1, x * n / ts)];
                    var gray = mx > mn ? (int)Math.Round(255 * (v - mn) / (mx - mn)) : 128;
                    px32[(oy + y) * bw + ox + x] = unchecked((int)0xFF000000) | (gray << 16) | (gray << 8) | gray;
                }
        }
        using var bmp = new Bitmap(bw, bh, PixelFormat.Format32bppArgb);
        var data = bmp.LockBits(new Rectangle(0, 0, bw, bh), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
        Marshal.Copy(px32, 0, data.Scan0, px32.Length);
        bmp.UnlockBits(data);
        using var g = Graphics.FromImage(bmp);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
        g.ScaleTransform(S, S);
        using var font = new Font("Segoe UI", 7.5f, GraphicsUnit.Point);
        using var fontSmall = new Font("Segoe UI", 6f, GraphicsUnit.Point);
        using var ink = new SolidBrush(SaedCalculation.Ink);
        using var ink2 = new SolidBrush(SaedCalculation.Ink2);
        g.DrawString(title, font, ink, 8, 6);
        var inv = CultureInfo.InvariantCulture;
        for (int i = 0; i < count; i++)
        {
            float ox = pad + i % cols * (tile + pad), oy = top + i / cols * (tile + caption + pad);
            g.DrawString(panels[i].Label, fontSmall, ink, ox, oy + tile + 1);
            // g.DrawString($"{ranges[i].Min.ToString("0.####", inv)}–{ranges[i].Max.ToString("0.####", inv)}", fontSmall, ink2, ox, oy + tile + 9); // 261212Cl 変更前 (小さい値が 0 と出た)
            g.DrawString($"{ranges[i].Min.ToString("G4", inv)}–{ranges[i].Max.ToString("G4", inv)}", fontSmall, ink2, ox, oy + tile + 9); // 261212Cl 変更
        }
        // 目盛り (1 枚目の左下、白地の線の上に黒)
        var fieldNm = n * pixelNm;
        // var bar = new[] { 0.1, 0.2, 0.5, 1, 2, 5 }.LastOrDefault(v => v / fieldNm * tile < tile / 2.5, 0.1); // 261211Cl 変更前 (codex 査読: 0.1 nm より狭い視野で目盛りがはみ出た)
        var bar = new[] { 0.001, 0.002, 0.005, 0.01, 0.02, 0.05, 0.1, 0.2, 0.5, 1, 2, 5 }.LastOrDefault(v => v / fieldNm * tile < tile / 2.5, 0.001);
        var barLen = (float)(bar / fieldNm * tile);
        var barText = $"{bar.ToString(inv)} nm";
        using (var back = new SolidBrush(Color.FromArgb(0xc0, 255, 255, 255))) g.FillRectangle(back, pad + 3, top + tile - 17, Math.Max(barLen, g.MeasureString(barText, fontSmall).Width) + 4, 15);
        using (var barPen = new Pen(SaedCalculation.Ink, 1.5f)) g.DrawLine(barPen, pad + 5, top + tile - 4, pad + 5 + barLen, top + tile - 4);
        g.DrawString(barText, fontSmall, ink, pad + 4, top + tile - 17);
        return SaedCalculation.Png(bmp);
    }
    #endregion
}
