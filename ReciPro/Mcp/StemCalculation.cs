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
/// (収束 25 mrad・環 80〜250 mrad・理想の補正プローブ = Cs 0・デフォーカス 0・色収差なし・光源の大きさ 0。設計 §9.2)。
/// 261218Cl 変更 (作者 12-18「BF や ADF の指定、試料厚みや収差も」、codex2 261218 a2): simulate_stem に改名 (旧 HaadfCalculation・simulate_haadf)。
/// 検出器の名前 (bf・abf・laadf・haadf = 画面のプリセットの角度) か任意の角度、デフォーカスの系列 (厚さとの格子)、色収差 (Cc・エネルギーの幅)、
/// BF・ABF の ADP の無い結晶は静止格子で警告つき、真空の基準・RMS コントラスト・TDS の割合・数値の診断を返す。核の物理は変えない</summary>
// internal static class HaadfCalculation // 261218Cl 変更前
internal static class StemCalculation
{
    // const string Preset = "haadf-261211"; // 261218Cl 変更前
    // const string Preset = "stem-261218"; // 既定の条件の版 (結果に必ず表示する)。261218Cl: 既定の値は haadf-261211 と同じ (色収差 0 を明示した) // 261219Cl 変更前
    const string Preset = "stem-261219"; // 既定の条件の版 (結果に必ず表示する)。261219Cl: 計算の方法が auto (晶帯軸に平行な入射では行列共有の方法) になった。収束・検出器・厚さ・画素は同じ
    // const double DefaultVoltageKv = 200, DefaultThicknessNm = 20, DefaultConvergenceMrad = 25, DefaultInnerMrad = 80, DefaultOuterMrad = 250, // 261218Cl 変更前 (検出器は下の表へ)
    //     DefaultStepMrad = 0.4, DefaultFieldNm = 2, DefaultPixelNm = 0.01, SliceNm = 1;
    const double DefaultVoltageKv = 200, DefaultThicknessNm = 20, DefaultConvergenceMrad = 25, DefaultStepMrad = 0.4, DefaultFieldNm = 2, DefaultPixelNm = 0.01, SliceNm = 1, MaxDefocusNm = 1000;
    // const int DefaultBeams = 80, MaxThicknessPoints = 21, MaxImagePixels = 512, MaxDivision = 400; // 261218Cl 変更前
    const int DefaultBeams = 80, MaxSeriesPoints = 21, MaxPanels = 64, MaxImagePixels = 512, MaxDivision = 400;
    const long MaxImageValues = 1L << 22; // 261218Cl 追加: 画素 × 像の上限 (simulate_hrtem と同じ。核の 3 成分と npy の写しで 200 MB ほど)

    /// <summary>261218Cl 追加: 検出器の名前 (画面 FormImageSimulator の STEM のプリセットと同じ角度。収束 25 mrad 用で、収束角に合わせて伸び縮みしない)</summary>
    static readonly (string Name, string Label, double Inner, double Outer)[] Detectors =
        [("bf", "BF", 0, 5), ("abf", "ABF", 12, 24), ("laadf", "LAADF", 26, 60), ("haadf", "HAADF", 80, 250)];

    // public static readonly McpToolEntry SimulateHaadfTool = new( // 261218Cl 変更前
    //     McpTools.MakeTool("simulate_haadf", "Simulate HAADF-STEM", ...
    public static readonly McpToolEntry SimulateStemTool = new(
        McpTools.MakeTool("simulate_stem", "Simulate STEM (BF, ABF, ADF)",
            // "Start a dynamical STEM image calculation (Bloch-wave method; elastic scattering plus thermal diffuse scattering (TDS), the same method and incident-direction grid as the ReciPro STEM window) " + // 261219Cl 変更前
            // "Start a dynamical STEM image calculation (elastic scattering plus thermal diffuse scattering (TDS), the same calculation as the ReciPro STEM window) " +
            // "for a crystal_id from resolve_crystal, with a bright-field (BF), annular bright-field (ABF) or annular dark-field (ADF: LAADF, HAADF) detector. " +
            // "detector names a preset: bf 0-5, abf 12-24, laadf 26-60, haadf 80-250 mrad (default haadf; the angles are fixed, chosen for convergence 25 mrad); or give detector_mrad [inner, outer] instead (not both). One detector per job. " +
            // "Defaults are one versioned preset (stem-261218): convergence 25 mrad, an ideal corrected probe (Cs 0, defocus 0, no chromatic focus spread, point source), 80 beams, 20 nm, a 2 nm x 2 nm field at 0.01 nm per pixel. " + // 261219Cl 変更前
            // "Defaults are one versioned preset (stem-261219): convergence 25 mrad, an ideal corrected probe (Cs 0, defocus 0, no chromatic focus spread, point source), 20 nm, a 2 nm x 2 nm field at 0.01 nm per pixel. " +
            // 261219Cl 追加: 計算の方法 (codex2 a17 §9)
            // "method auto (default) uses the shared-matrix method whenever it applies: incident waves whose transverse wavevectors differ by a reciprocal-lattice vector are solved together with one matrix (the translational symmetry of the crystal makes the problem block-diagonal), so nothing is interpolated between incident directions. " +
            // "Its basis is controlled by elastic_limit_mrad and holz_layers; for quantitative work, check convergence with respect to these and angular_step_mrad. With automatic holz_layers it falls back to the projected potential when higher-order Laue zones cannot be included. " +
            // "When the shared-matrix method itself is unavailable (for example anisotropic displacement parameters, or matrices that would be too large), auto uses the per-direction method, which solves a matrix for each incident direction with the given number of beams and interpolates the amplitudes between directions; notes[] says so with the reason. " +
            // "thickness_nm and defocus_nm are each one value or {start, stop, step} (up to 21 points each, 64 images in all), so a thickness-defocus map is one call; defocus < 0 is underfocus. " +
            // "Chromatic focus spread needs both cc_mm and energy_spread_ev. " +
            // "The image is periodic; its center is the center of the unit cell projected along the zone axis; +Y is the normal of up_hkl. " +
            // "Intensity is the fraction of incident electrons that reach the detector (1 = every electron); vacuum_fraction is the same quantity without a specimen (the bright-field background). " +
            // "TDS is a large part of the dark-field signal and needs displacement parameters: with a detector outside the probe cone (laadf and haadf at convergence 25 mrad), a record without them is refused (MISSING_ADP); with a detector that reaches into the probe cone (bf, abf) it is computed as a static lattice, with a note. " +
            // "At low angles (BF, ABF) the TDS part is an approximation and 80 beams is for a first look: raise beams (300 or more) until the result stops changing. " + // 261219Cl 変更前
            // "At low angles (BF, ABF) the TDS part is an approximation and 80 beams is for a first look: raise beams step by step (several hundred or more) until the result stops changing; for thick specimens the BF and ABF mean intensity can keep changing over that range. " + // 261219Cl 変更 (codex2 a7 §6-1): 300 本を精度の保証と読ませない // 261219Cl 変更前
            // "The TDS model omits diffraction after diffuse scattering, which can affect the distribution of intensity between detector angles; it can substantially underestimate the diffuse contribution in a narrow bright-field detector. " + // 261219Cl 追加 (codex2 a9 §5-2、xq の凍結フォノンとの比べ)
            // "With the per-direction method, 80 beams is for a first look: raise beams step by step (several hundred or more) until the result stops changing; for thick specimens the BF and ABF mean intensity can keep changing over that range. " + // 261219Cl 変更: 入射方向別の方法だけの話に
            // "With a narrow bright-field or annular detector, the intensity can depend on how many incident directions fall near the detector edge; for quantitative work, change angular_step_mrad and check both vacuum_fraction and the image. " + // 261219Cl 追加 (codex2 a11 §8-5): 検出器の縁の量子化 (BF 0-5 mrad、Δ 0.58 mrad で真空 +1.8 %・像 5〜7 %)
            // 261219Cl 変更 (codex2 a26 §A-3 ③): 公開の前に短くした。細かい既定・単位・方法の選び方は引数の説明に、実際に使った条件は要約と notes に置く
            "Start a dynamical STEM image simulation (the same calculation as the ReciPro STEM window) for a crystal_id from resolve_crystal, with one bright-field (BF), annular bright-field (ABF) or annular dark-field (LAADF, HAADF) detector, or a custom angular range. " +
            "detector names a preset (the angles are fixed, chosen for convergence 25 mrad); detector_mrad gives the range instead (not both). One detector per job. " +
            "Omitted arguments take one versioned preset (stem-261219): HAADF, 200 kV, convergence 25 mrad, an ideal corrected probe, thickness 20 nm, a 2 nm x 2 nm field. " +
            "thickness_nm and defocus_nm are each one value or {start, stop, step}, so a thickness-defocus map is one call (up to 21 points each, 64 images in all). " +
            // "Keep method auto unless the user asks for a particular method. For quantitative work, check convergence: repeat with a smaller angular_step_mrad and a larger elastic_limit_mrad (beams for method per_direction). " + // 261219Cl 変更前 (codex2 a27 §10-1: auto のまま上限を大きくすると、方法そのものが替わることがある)
            "Keep method auto unless the user asks for a particular method. For quantitative work, check convergence with the same method in every run (give method the value of summary.method): reduce angular_step_mrad, then for shared_matrix increase elastic_limit_mrad and compare holz_layers, or for per_direction increase beams. " +
            "Intensity is the fraction of incident electrons that reach the detector (1 = every electron); the elastic and thermal diffuse scattering (TDS) parts are also given separately, and vacuum_fraction is the same quantity without a specimen. " +
            // "TDS needs atomic displacement parameters: with a detector outside the probe cone (laadf and haadf at convergence 25 mrad) a record without them is refused (MISSING_ADP); with bf or abf it is computed as a static lattice, with a note. " + // 261219Cl 変更前 (§10-2: 検出器の名前では決まらない)
            "TDS needs atomic displacement parameters. Without them, a detector entirely outside the probe cone is refused (MISSING_ADP); if the detector overlaps the cone, the image of a static lattice is computed, with a note. " +
            "The TDS model omits diffraction after diffuse scattering, so it can underestimate the diffuse part in a narrow bright-field detector. " +
            "The image is periodic; its center is the center of the unit cell projected along the zone axis; +Y is the normal of up_hkl. " +
            "Returns a job_id at once: call job_status, which waits for the end, then job_result. Pass notes[] on to the user.",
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
                "detector": { "type": "string", "enum": ["bf", "abf", "laadf", "haadf"],
                              "description": "Preset detector: bf 0-5, abf 12-24, laadf 26-60, haadf 80-250 mrad (semi-angles). Default haadf when neither this nor detector_mrad is given. Not with detector_mrad." },
                "detector_mrad": { "type": "array", "items": { "type": "number", "minimum": 0, "maximum": 1000 }, "minItems": 2, "maxItems": 2,
                                   "description": "Inner and outer semi-angles of the detector (mrad), instead of detector; inner 0 is a disc (bright field)." },
                "angular_step_mrad": { "type": "number", "exclusiveMinimum": 0, "maximum": 10, "default": 0.4,
                                       "description": "Requested sampling step between incident directions in the probe cone (mrad); at most 400 steps across the cone (2 x 1.05 x convergence / step). Along a low-index zone axis the directions normally lie on a grid aligned with the reciprocal lattice, so the step used can be smaller than this (angular_step_mrad_used in the result). Otherwise a square grid is used, and the intensity of a narrow detector can depend on how many directions fall near its edge." },
                "method": { "type": "string", "enum": ["auto", "shared_matrix", "per_direction"], "default": "auto",
                            "description": "Calculation method. shared_matrix: incident waves whose transverse wavevectors differ by a reciprocal-lattice vector share one scattering matrix, so nothing is interpolated between directions; refused when it does not apply (for example when the beam is not along a low-index zone axis). Both methods use the displacement tensor of each site for anisotropic displacement parameters. per_direction: one matrix for each incident direction with the given number of beams; the amplitudes are interpolated between directions only when a grid aligned with the reciprocal lattice cannot be used (incident_direction_grid in the result). auto: shared_matrix when it applies, else per_direction (notes[] gives the reason)." },
                "holz_layers": { "type": "integer", "minimum": 0, "maximum": 8, "description": "Shared-matrix method: highest order of Laue zones included. Omit for automatic selection: normally 0 (projected potential); higher orders, for most crystals 1, are attempted when the ring of a Laue zone is estimated to matter (strong scattering into the zone and weak thermal damping). Higher orders take much longer. The result reports the order used." },
                "elastic_limit_mrad": { "type": "number", "exclusiveMinimum": 0, "maximum": 250,
                                        "description": "Shared-matrix method: largest elastic scattering angle included (mrad), at least convergence_mrad; it is independent of the outer angle of the detector. Omitted: chosen automatically (about 75 mrad at 200 kV and 25 mrad convergence; wider when the ring of a higher-order Laue zone has to be included). A larger limit includes more beams, so it takes more time and memory; raise it to include elastic scattering in a HAADF ring. TDS, when included, always covers the whole detector." },
                "beams": { "type": "integer", "minimum": 8, "maximum": 1000, "default": 80, "description": "Per-direction method only: requested number of beams (Bloch waves) in the matrix (beams_used in the result is the actual number). 80 is for a first look; raise it step by step (several hundred or more) until the result stops changing." },
                "thickness_nm": {
                  "oneOf": [
                    { "type": "number", "exclusiveMinimum": 0, "maximum": 1000 },
                    { "type": "object",
                      "properties": { "start": { "type": "number", "exclusiveMinimum": 0, "maximum": 1000 }, "stop": { "type": "number", "exclusiveMinimum": 0, "maximum": 1000 }, "step": { "type": "number", "minimum": 0.000001, "maximum": 1000 } },
                      "required": ["start", "stop", "step"], "additionalProperties": false }
                  ],
                  "default": 20
                },
                "defocus_nm": {
                  "oneOf": [
                    { "type": "number", "minimum": -1000, "maximum": 1000 },
                    { "type": "object",
                      "properties": { "start": { "type": "number", "minimum": -1000, "maximum": 1000 }, "stop": { "type": "number", "minimum": -1000, "maximum": 1000 }, "step": { "type": "number", "minimum": 0.000001, "maximum": 2000 } },
                      "required": ["start", "stop", "step"], "additionalProperties": false }
                  ],
                  "default": 0, "description": "Probe defocus (nm); < 0 is underfocus." },
                "field_nm": { "type": "number", "exclusiveMinimum": 0, "maximum": 20, "default": 2, "description": "Width and height of the square image (nm)." },
                "pixel_nm": { "type": "number", "minimum": 0.001, "maximum": 0.1, "default": 0.01, "description": "Pixel size (nm). The image is field_nm / pixel_nm pixels across (at most 512)." },
                "cs_mm": { "type": "number", "minimum": -10, "maximum": 10, "default": 0, "description": "Spherical aberration (mm)." },
                "cc_mm": { "type": "number", "minimum": 0, "maximum": 10, "default": 0, "description": "Chromatic aberration (mm); with energy_spread_ev it gives a Gaussian focus spread." },
                "energy_spread_ev": { "type": "number", "minimum": 0, "maximum": 10, "default": 0, "description": "Energy spread of the beam (FWHM, eV)." },
                "source_fwhm_nm": { "type": "number", "minimum": 0, "maximum": 1, "default": 0, "description": "Effective source size (FWHM, nm); the image is blurred by this Gaussian." }
              },
              "required": ["crystal_id"],
              "additionalProperties": false
            }
            """, readOnly: false, idempotent: false),
        // (args, ct) => ValueTask.FromResult(Start(args)), 変更前
        (args, ct) => ValueTask.FromResult(Start(args, ct)), // 261220Ch
        // ["crystal_id", "zone", "up_hkl", "voltage_kv", "convergence_mrad", "detector_mrad", "angular_step_mrad", "beams", "thickness_nm", "field_nm", "pixel_nm", "defocus_nm", "cs_mm", "source_fwhm_nm"]); // 261218Cl 変更前
        ["crystal_id", "zone", "up_hkl", "voltage_kv", "convergence_mrad", "detector", "detector_mrad", "angular_step_mrad", "method", "holz_layers", "elastic_limit_mrad", "beams", "thickness_nm", "defocus_nm", "field_nm", "pixel_nm",
         "cs_mm", "cc_mm", "energy_spread_ev", "source_fwhm_nm"]);

    // sealed record Request(ResolvedCrystal Crystal, int[] ZoneInput, (int U, int V, int W) Axis, (int H, int K, int L) Up, double VoltageKv, // 261218Cl 変更前
    //     double ConvergenceMrad, double InnerMrad, double OuterMrad, double StepMrad, int Division, int Beams, double[] Thicknesses,
    //     int ImagePixels, double PixelNm, double DefocusNm, double CsMm, double SourceFwhmNm, JsonNode RawArguments);
    sealed record Request(ResolvedCrystal Crystal, int[] ZoneInput, (int U, int V, int W) Axis, (int H, int K, int L) Up, double VoltageKv,
        double ConvergenceMrad, string Detector, string Label, string Relation, double InnerMrad, double OuterMrad, double StepMrad, int Division, int Beams,
        double[] Thicknesses, double[] Defocuses, int ImagePixels, double PixelNm, double CsMm, double CcMm, double EnergySpreadEv, double DeltaNm, double SourceFwhmNm,
        bool StaticLattice, JsonNode RawArguments, StemCalculationOptions Options, List<McpNote> CosetNotes, List<McpNote> ConventionalNotes); // 261219Cl 追加: 計算の方法の指定と、使った方法が決まってから足す注記

    /// <summary>入力を確かめ、既定を補って、仕事を始める</summary>
    // static ModelContextProtocol.Protocol.CallToolResult Start(McpArgs args) 変更前
    static ModelContextProtocol.Protocol.CallToolResult Start(McpArgs args, CancellationToken requestToken = default) // 261220Ch
    {
        var inv = CultureInfo.InvariantCulture;
        var crystal = CrystalCatalog.Get(args.String("crystal_id", 1, 160, required: true));
        // var (missing, total, _) = CrystalCatalog.AdpStats(crystal.CreateCrystal()); // 261219Cl 変更前
        // 261218Cl 移動: 変位パラメータの無い結晶の拒否は、検出器を読んだ後へ (BF・ABF では静止格子で計算する)
        // if (missing == total)
        //     throw new McpToolException(crystal.Origin == "user" ? ... : ...);
        var notes = new List<McpNote>(crystal.Notes);
        var defaults = new List<(string En, string Ja)>();
        void addDefault(string en, string ja) => defaults.Add((en, ja));
        var (zoneIn, axis, upIn) = SaedCalculation.ReadOrientation(args, crystal, notes, addDefault);

        var voltage = args.Number("voltage_kv", 1, 1000, double.NaN);
        if (double.IsNaN(voltage)) { voltage = DefaultVoltageKv; addDefault($"accelerating voltage {DefaultVoltageKv} kV", $"加速電圧 {DefaultVoltageKv} kV"); }
        var conv = args.Number("convergence_mrad", 0, 100, double.NaN, minExclusive: true);
        if (double.IsNaN(conv)) { conv = DefaultConvergenceMrad; addDefault($"convergence semi-angle {DefaultConvergenceMrad} mrad", $"収束半角 {DefaultConvergenceMrad} mrad"); }

        // 261218Cl 変更: 検出器は名前 (detector) か角度 (detector_mrad) のどちらか
        string detector = null;
        double inner, outer;
        if (args.Has("detector") && args.Has("detector_mrad"))
            throw new McpToolException(new McpError("INVALID_ARGUMENT", "Give detector or detector_mrad, not both.", "/detector_mrad", Expected: "detector (bf, abf, laadf, haadf) or detector_mrad [inner, outer]"));
        // if (!args.Has("detector_mrad")) { (inner, outer) = (DefaultInnerMrad, DefaultOuterMrad); addDefault($"detector {DefaultInnerMrad}-{DefaultOuterMrad} mrad", $"検出器 {DefaultInnerMrad}〜{DefaultOuterMrad} mrad"); } // 261218Cl 変更前
        if (!args.Has("detector_mrad"))
        {
            detector = args.String("detector", 1, 10, "haadf");
            var p = Detectors.FirstOrDefault(x => x.Name == detector);
            if (p.Name == null)
                throw new McpToolException(new McpError("INVALID_ARGUMENT", "detector is \"bf\", \"abf\", \"laadf\" or \"haadf\".", "/detector", Suggestion: "Or give the angles as detector_mrad [inner, outer]."));
            (inner, outer) = (p.Inner, p.Outer);
            if (!args.Has("detector")) addDefault($"HAADF detector {p.Inner}-{p.Outer} mrad", $"HAADF 検出器 {p.Inner}〜{p.Outer} mrad");
        }
        else
        {
            var d = args.Raw("detector_mrad");
            if (d.ValueKind != JsonValueKind.Array || d.GetArrayLength() != 2)
                throw new McpToolException(new McpError("INVALID_ARGUMENT", "detector_mrad is [inner, outer].", "/detector_mrad"));
            inner = McpArgs.NumberOf(d[0], "detector_mrad/0", 0, 1000);
            outer = McpArgs.NumberOf(d[1], "detector_mrad/1", 0, 1000);
            if (!(outer > inner)) throw new McpToolException(new McpError("INVALID_ARGUMENT", "The outer angle must be larger than the inner angle.", "/detector_mrad", Expected: "[inner, outer] with inner < outer"));
        }
        // 261218Cl 追加: 直進の円盤 (収束の円錐) との位置。検出器は [inner, outer)、円盤は収束半角まで
        var relation = outer <= conv ? "inside" : inner >= conv ? "outside" : "straddling";
        string mrad(double a, double b) => $"{a.ToString("0.###", inv)}–{b.ToString("0.###", inv)} mrad";
        var label = detector != null ? Detectors.First(x => x.Name == detector).Label + "-STEM" : $"STEM ({mrad(inner, outer)})";
        // 名前と幾何が合わなければ注記し、見出しは角度に (codex2 a3 §B-2: BF・ABF は検出器が円錐の内にあるとき、LAADF・HAADF は外にあるときだけその名で呼ぶ)
        if (detector is "bf" or "abf" && relation != "inside" || detector is "laadf" or "haadf" && relation != "outside")
        {
            var named = Detectors.First(x => x.Name == detector).Label;
            var (en, ja) = relation switch
            {
                "outside" => ($"lies outside the probe cone: the image is a dark-field image, not {named}", $"の範囲はすべて収束半角の外側にあるため、像は {named} ではなく暗視野像になります"),
                "inside" => ($"lies inside the probe cone: the image is a bright-field image, not {named}", $"の範囲はすべて収束半角の内側にあるため、像は {named} ではなく明視野像になります"),
                _ => ("straddles the edge of the probe cone: the image contains both bright-field and dark-field signal", "の範囲は収束半角をまたぐため、像には明視野と暗視野の両方の信号が含まれます"),
            };
            notes.Add(new McpNote("DETECTOR_GEOMETRY",
                $"With convergence {conv.ToString(inv)} mrad, the {named} detector ({mrad(inner, outer)}) {en}. Use convergence 25 mrad for the preset, or give detector_mrad.",
                $"収束半角 {conv.ToString(inv)} mrad では、{named} 検出器 ({mrad(inner, outer)}) {ja}。収束半角 25 mrad でプリセットを使うか、detector_mrad で検出角を指定してください。",
                "/convergence_mrad"));
            label = $"STEM ({mrad(inner, outer)})";
        }

        // 261218Cl 変更 (codex2 a2 §B-3、a3 §B-3 の案 1): 変位パラメータの無い結晶は、検出器の幾何だけで決める (名前で指定しても角度で指定しても同じ)。
        //  円錐の外 (暗視野だけ) は拒否、円錐に掛かる検出器は静止格子の弾性像として計算して注記
        // var staticLattice = missing == total; // 261219Cl 変更前 (codex2 a27 §5: 占有率 0 の席も数えたので、そこだけに変位パラメータがあると、TDS の無い計算を断らなかった)
        // var staticLattice = !crystal.CreateCrystal().Atoms.Any(a => a.Occ != 0 && a.Dsf.BisoEffective > 0); // 計算と同じ条件 // 261220Cl 変更前
        var staticLattice = crystal.CreateCrystal().IsStaticLattice; // 261220Cl 変更: 画面の案内と共通の判定 (計算と同じ条件)
        if (staticLattice && relation == "outside")
            throw new McpToolException(crystal.Origin == "user"
                ? new McpError("MISSING_ADP", "The imported structure has no atomic displacement parameters; a detector outside the probe cone (dark field) needs them (thermal diffuse scattering is a large part of the signal).", "/crystal_id",
                    Suggestion: "Add displacement parameters (_atom_site_U_iso_or_equiv or B_iso, or the aniso loop) to the CIF and import it again.")
                : new McpError("MISSING_ADP",
                    $"{crystal.Record.name?.Trim()} ({crystal.RecordKey}) has no atomic displacement parameters; a detector outside the probe cone (dark field) needs them (thermal diffuse scattering is a large part of the signal).", "/crystal_id",
                    Suggestion: "Choose a record of the same phase with displacement parameters (resolve_crystal reports adp for each candidate)."));
        // 261219Cl 変更 (codex2 a9 §5-1): 静止格子を低温の結果と混同させない。BF でも大きく違う (Si [001] 40 nm の BF/BF₀ のセル平均は、ReciPro の収束した値で B 0 が約 0.93、B 0.5 Å² が 0.81)。
        //  BisoEffective が 0 かどうかを見るので、明示の 0 と欠損を区別しない言い方に
        if (staticLattice)
            notes.Add(new McpNote("STATIC_LATTICE",
                // "The crystal has no atomic displacement parameters, so the elastic image of a static lattice (B = 0) was computed: no thermal diffuse scattering, and the absorption and Debye–Waller damping are those of a static lattice. Signal from outside the bright-field disc, in particular, can differ much from reality; for numbers, use a record with displacement parameters.",
                // "結晶に原子変位パラメータが無いため、静止した格子 (B = 0) の弾性像を計算しました。熱散漫散乱 (TDS) は無く、吸収と Debye–Waller の減衰も静止格子のものです。特に明視野の円盤の外の信号は、実際と大きく違うことがあります。数値を使うなら変位パラメータのあるレコードを選んでください。", // 261219Cl 変更前
                "No nonzero atomic displacement parameters are available. The image was calculated for a static lattice (B = 0), without thermal diffuse scattering or Debye–Waller damping. This is an idealized reference, even at low temperatures. Both bright-field and dark-field intensities can differ substantially from those of a real specimen. For quantitative work, use displacement parameters appropriate to the material and temperature.",
                "有効な原子変位パラメータがないため、静止格子 (B = 0) を仮定して計算しました。熱散漫散乱と、原子の熱振動による散乱の減衰は含まれません。低温でも原子の振動は残るため、明視野像、暗視野像ともに、実際の試料とは強度が大きく異なることがあります。定量的に比較する場合は、物質と温度に合った原子変位パラメータを使用してください。",
                "/crystal_id"));

        var step = args.Number("angular_step_mrad", 0, 10, double.NaN, minExclusive: true);
        if (double.IsNaN(step)) { step = DefaultStepMrad; addDefault($"angular step {DefaultStepMrad} mrad", $"角度分解能 {DefaultStepMrad} mrad"); }
        var division = (int)Math.Ceiling(conv * 2 * 1.05 / step); // 画面 (FormImageSimulator.StemProbeDivision) と同じ式
        if (division < 4)
            throw new McpToolException(new McpError("INVALID_ARGUMENT", $"angular_step_mrad {step} is too coarse for convergence {conv} mrad.", "/angular_step_mrad",
                Suggestion: $"Use a step of at most {conv * 2 * 1.05 / 4:0.###} mrad."));
        if (division > MaxDivision)
            throw new McpToolException(new McpError("TOO_MANY_POINTS", $"{division} points across the probe cone; at most {MaxDivision}.", "/angular_step_mrad",
                Suggestion: $"Use angular_step_mrad of at least {Math.Ceiling(conv * 2 * 1.05 / MaxDivision * 1000) / 1000:0.###} mrad."));
        var beams = args.Int("beams", 8, 1000, -1);
        // if (beams < 0) { beams = DefaultBeams; addDefault($"{DefaultBeams} beams (Bloch waves)", $"ビーム (Bloch 波) {DefaultBeams} 本"); } // 261219Cl 変更前 (知らせるのは入射方向別の方法のときだけ。下)
        if (beams < 0) beams = DefaultBeams;

        // 261219Cl 追加: 計算の方法
        var methodText = args.String("method", 1, 20, "auto");
        StemMethod method = methodText switch
        {
            "auto" => StemMethod.Auto, "shared_matrix" => StemMethod.Coset, "per_direction" => StemMethod.Conventional,
            _ => throw new McpToolException(new McpError("INVALID_ARGUMENT", "method is \"auto\", \"shared_matrix\" or \"per_direction\".", "/method")),
        };
        int? layers = args.Has("holz_layers") ? args.Int("holz_layers", 0, StemCalculationOptions.MaxHolzLayers, 1) : null; // null = 自動
        var limit = args.Number("elastic_limit_mrad", 0, 250, double.NaN, minExclusive: true);
        if (limit < conv)
            throw new McpToolException(new McpError("INVALID_ARGUMENT", $"elastic_limit_mrad {limit.ToString(inv)} is smaller than the convergence semi-angle {conv.ToString(inv)} mrad.", "/elastic_limit_mrad"));
        var options = new StemCalculationOptions { Method = method, AngularStep = step / 1000, HolzLayers = layers, PMax = Math.Sin(limit / 1000) / UniversalConstants.Convert.EnergyToElectronWaveLength(voltage) };
        var cosetNotes = new List<McpNote>(); var conventionalNotes = new List<McpNote>();

        double[] thicknesses;
        if (!args.Has("thickness_nm")) { thicknesses = [DefaultThicknessNm]; addDefault($"thickness {DefaultThicknessNm} nm", $"試料厚さ {DefaultThicknessNm} nm"); }
        else
        {
            var t = args.Raw("thickness_nm");
            // thicknesses = t.ValueKind == JsonValueKind.Object ? SaedCalculation.ThicknessSeries(t, MaxThicknessPoints, 1000, positive: true) : [McpArgs.NumberOf(t, "thickness_nm", 0, 1000, minExclusive: true)]; // 261218Cl 変更前
            thicknesses = t.ValueKind == JsonValueKind.Object ? SaedCalculation.ThicknessSeries(t, MaxSeriesPoints, 1000, positive: true) : [McpArgs.NumberOf(t, "thickness_nm", 0, 1000, minExclusive: true, expected: SaedCalculation.NumberOrSeries)];
        }
        // 261218Cl 追加 (codex2 a2 §B-4): デフォーカスの系列 (核は焦点ごとに固有値を解き直さない)。HRTEM と同じ読み方
        // var defocus = args.Number("defocus_nm", -1000, 1000, 0); // 261218Cl 変更前
        double[] defocuses = [0];
        if (args.Has("defocus_nm"))
        {
            var d = args.Raw("defocus_nm");
            defocuses = d.ValueKind == JsonValueKind.Object ? HrtemCalculation.DefocusSeries(d, MaxDefocusNm) : [McpArgs.NumberOf(d, "defocus_nm", -MaxDefocusNm, MaxDefocusNm, expected: SaedCalculation.NumberOrSeries)];
        }
        if (thicknesses.Length * defocuses.Length > MaxPanels)
            throw new McpToolException(new McpError("TOO_MANY_POINTS", $"{thicknesses.Length} thicknesses x {defocuses.Length} defocuses = {thicknesses.Length * defocuses.Length} images; at most {MaxPanels}.", "/defocus_nm",
                Suggestion: "Use larger steps for thickness_nm or defocus_nm."));

        var field = args.Number("field_nm", 0, 20, double.NaN, minExclusive: true);
        var pixel = args.Number("pixel_nm", 0.001, 0.1, double.NaN);
        if (double.IsNaN(field)) { field = DefaultFieldNm; addDefault($"field {DefaultFieldNm} nm", $"視野 {DefaultFieldNm} nm"); }
        if (double.IsNaN(pixel)) { pixel = DefaultPixelNm; addDefault($"pixel {DefaultPixelNm} nm", $"ピクセルサイズ {DefaultPixelNm} nm"); }
        var pixels = (int)Math.Round(field / pixel);
        if (pixels < 8 || pixels > MaxImagePixels)
            throw new McpToolException(new McpError("INVALID_ARGUMENT", $"field_nm / pixel_nm = {pixels} pixels; 8 to {MaxImagePixels}.", "/field_nm",
                // Suggestion: $"Use pixel_nm of at least {field / MaxImagePixels:0.####} nm, or a smaller field.")); // 261220Cl 変更前: 少なすぎるときも同じ案内だった
                Suggestion: pixels < 8 ? "Use a smaller pixel_nm or a larger field_nm." : $"Use pixel_nm of at least {field / MaxImagePixels:0.####} nm, or a smaller field.")); // 261220Cl 変更
        // 261220Cl 追加 (codex2 a31 §5): 像の最も細かい空間周波数 (円盤の端どうしの干渉 = 2 sin α / λ) を表せない画素。渡された条件だけで決まる
        if (UniversalConstants.Convert.EnergyToElectronWaveLength(voltage) / (4 * Math.Sin(conv / 1000)) is var finest && pixel > finest * (1 + 1e-9))
            notes.Add(new McpNote("PIXEL_SIZE_COARSE",
                $"The probe can make image details finer than these pixels can show (at this voltage and convergence angle, up to {finest * 1000:0.#} pm per pixel is needed). The intensity is evaluated at each pixel position, but fine details are lost or appear with a wrong period (aliasing), and the mean over the image can be off. Use a smaller pixel_nm.",
                $"この収束半角と加速電圧では、像の細かな構造を表すために {finest * 1000:0.#} pm 以下のピクセルサイズが必要です。現在の設定では、細部が失われたり、実際とは異なる周期の模様が現れたりすることがあり (エイリアシング)、平均強度にも影響します。pixel_nm を小さくしてください。", "/pixel_nm"));
        var images = thicknesses.Length * defocuses.Length;
        if ((long)pixels * pixels * images > MaxImageValues) // 261218Cl 追加
            throw new McpToolException(new McpError("TOO_LARGE", $"{images} images of {pixels} x {pixels} pixels; at most {MaxImageValues:#,0} pixels in all.", "/field_nm",
                Suggestion: "Use fewer thickness or defocus points, a smaller field or a larger pixel_nm."));
        // var defocus = args.Number("defocus_nm", -1000, 1000, 0); // 261218Cl 移動: 上の系列へ
        var cs = args.Number("cs_mm", -10, 10, 0);
        var cc = args.Number("cc_mm", 0, 10, 0); // 261218Cl 追加 (codex2 a2 §C-2: 既定は両方 0 = 焦点ぶれ無し)
        var spread = args.Number("energy_spread_ev", 0, 10, 0); // 261218Cl 追加
        var source = args.Number("source_fwhm_nm", 0, 1, 0);
        var delta = HrtemImaging.FocusSpreadNm(cc * 1e6, spread / 1000, voltage); // 261218Cl 追加: 画面の Delta と同じ式 (焦点ぶれの標準偏差、nm)
        if ((cc > 0) != (spread > 0))
            notes.Add(new McpNote("CHROMATIC_INCOMPLETE",
                cc > 0 ? "cc_mm is given but energy_spread_ev is 0, so there is no chromatic focus spread. Give both." : "energy_spread_ev is given but cc_mm is 0, so there is no chromatic focus spread. Give both.",
                cc > 0 ? "cc_mm を指定していますが、energy_spread_ev が 0 のため、色収差による焦点広がりは計算に含まれません。焦点広がりを考慮するには、両方に 0 より大きい値を指定してください。" : "energy_spread_ev を指定していますが、cc_mm が 0 のため、色収差による焦点広がりは計算に含まれません。焦点広がりを考慮するには、両方に 0 より大きい値を指定してください。",
                cc > 0 ? "/energy_spread_ev" : "/cc_mm"));
        // if (!args.Has("defocus_nm") && !args.Has("cs_mm") && !args.Has("source_fwhm_nm")) // 261218Cl 変更前 (色収差の 2 つを足した)
        //     addDefault("an ideal corrected probe (Cs 0, defocus 0, point source)", "理想の補正プローブ (Cs 0・デフォーカス 0・点光源)");
        if (!args.Has("defocus_nm") && !args.Has("cs_mm") && !args.Has("source_fwhm_nm") && !args.Has("cc_mm") && !args.Has("energy_spread_ev"))
            addDefault("an ideal corrected probe (Cs 0, defocus 0, no chromatic focus spread, point source)", "理想的な収差補正プローブ (Cs = 0、デフォーカス 0 nm、色収差による焦点広がりなし、点光源)");
        else // 261211Cl 追加: 省いたものを 1 つずつ
        {
            if (!args.Has("cs_mm")) addDefault("Cs 0 mm", "Cs 0 mm");
            if (!args.Has("defocus_nm")) addDefault("defocus 0 nm", "デフォーカス 0 nm");
            if (!args.Has("cc_mm") && !args.Has("energy_spread_ev")) addDefault("no chromatic focus spread (Cc 0, energy spread 0)", "色収差による焦点広がりなし (Cc = 0、エネルギー幅 0 eV)"); // 261218Cl 追加
            if (!args.Has("source_fwhm_nm")) addDefault("point source (source size 0)", "点光源 (実効光源サイズ 0 nm)");
        }
        // 261218Cl 追加 (codex2 a2 §A-3): 低角の TDS は近似 (入射の方向の広がりを平均の位置で代表させる局所の核)
        // 261218Cl 変更 (codex2 a5 §6-1): Si [110] の BF で、局所の検出の核が小角で半定値を破ること (q = 0 の 2×2 小行列の比 2.9。261218Cl 回転を直した試験では 3.16) と、中点の核との TDS の差 2.7 倍を見た。
        //  独立の参照に対する誤差はまだ分からないので倍率は書かない。狭い明視野で TDS の量と割合が大きくずれうることを伝える
        if (relation != "outside" && !staticLattice)
        { // 261219Cl 変更: 行列共有の方法は生成の角度分布を近似しない (運動量に依る核) が、生成後の回折の省略は同じ (Si [001] 40 nm の散漫成分 / 凍結フォノン: BF 0.39・ABF 0.92・LAADF 1.07)
            cosetNotes.Add(new McpNote("LOW_ANGLE_TDS",
                "The thermal diffuse scattering (TDS) model omits the subsequent diffraction of diffusely scattered electrons. This can substantially underestimate the diffuse contribution in a narrow bright-field detector. Treat the TDS intensity and tds_fraction as estimates. Agreement of the total intensity does not establish the accuracy of the separate elastic and diffuse components.",
                "熱散漫散乱 (TDS) の計算では、散乱後の電子の回折を省略しています。特に検出角の狭い明視野像では、TDS 成分を大幅に過小評価することがあります。全体の強度が実測とよく一致しても、弾性散乱成分と TDS 成分がそれぞれ正確とは限りません。TDS の強度と割合 (tds_fraction) は参考値として扱ってください。")); // 261219Cl 変更 (codex2 a18 §C-6 ⑤): 比べの数値は説明書に置く
            conventionalNotes.Add(new McpNote("LOW_ANGLE_TDS",
                // "The detector takes in part of the probe cone (bright field). The elastic part is computed with full interference; the thermal diffuse scattering part is an approximation at these low angles. Both are given separately (tds_fraction).",
                // "検出器が収束の円錐の一部を受けています (明視野)。弾性の部分は干渉を含めて計算していますが、低角の熱散漫散乱 (TDS) の部分は近似です。両者は別々に返します (tds_fraction)。")); // 261218Cl 変更前
                // "The detector takes in part of the probe cone (bright field). The elastic image is computed with the interference of the diffracted waves. The thermal diffuse scattering (TDS) at these low angles uses an approximate detection model; especially for a narrow bright-field detector, the TDS intensity and its share of the total can have large errors. The elastic and TDS parts are given separately (tds_fraction).",
                // "検出器が収束の円錐の一部を受けています (明視野)。弾性像は回折波の干渉を含めて計算しています。低角の熱散漫散乱 (TDS) は検出の過程を近似しており、特に狭い明視野の検出器では、TDS の強度や全体に占める割合に大きな誤差が生じることがあります。弾性と TDS の成分は別々に返しています (tds_fraction)。")); // 261219Cl 変更前
                // 261219Cl 変更 (codex2 a9 §5-2、xq の凍結フォノン 64 配置との比べ (Si [001]・B 0.5 Å²・BF 0–5)): 散漫成分は FP の 0.15〜0.3 倍 (列の上は負で 0 に)。
                //  生成時の角度分布の近似と、生成後の回折の省略の両方。過小評価の向きを書く
                "The elastic image includes interference between diffracted waves. At low detection angles, the thermal diffuse scattering (TDS) model approximates the angular distribution at the scattering event and omits subsequent diffraction of the scattered electrons. In particular, a narrow bright-field detector can receive substantially more diffuse intensity than predicted. Treat the TDS intensity and tds_fraction as estimates. Increasing the beam count alone cannot remove this limitation.",
                "弾性散乱成分は、回折波の干渉を含めて計算しています。低角の熱散漫散乱 (TDS) については、散乱時の角度分布を近似し、その後の回折による強度の再分配を省略しています。特に検出角の狭い明視野像では、TDS 成分を大幅に過小評価することがあります。TDS の強度と割合 (tds_fraction) は参考値として扱ってください。この近似による誤差は、回折波の数を増やすだけでは解消しません。"));
        }

        // 261222Cl 追加: 入射方向別の暗視野像の強度 (行列共有との差。数値はマニュアルの「精度と限界」)
        if (relation == "outside" && !staticLattice)
            conventionalNotes.Add(new McpNote("DARK_FIELD_INTENSITY",
                "Dark-field intensities of the per-direction method can be off by tens of percent, because the detector response to thermal diffuse scattering is approximated locally and the number of beams is limited. HAADF is usually too low; LAADF can be too low or too high. More beams reduce only part of the error for HAADF; for LAADF they do not always reduce it and can even increase it. Do not compare absolute intensities with images from the shared-matrix method.",
                "入射方向別の暗視野像では、強度が数割ずれることがあります。熱散漫散乱に対する検出器の応答を局所近似で扱うことと、回折波の数が限られることが原因です。HAADF はたいてい低めに、LAADF は低めにも高めにもなります。回折波の数を増やすと、HAADF では誤差の一部が減りますが、LAADF では減るとは限らず、増えることもあります。行列共有で計算した像と、強度の絶対値を比べないでください。", "/method"));

        // 261219Cl 追加 (codex2 a7 §6-2、abTEM との比べ (Si [001] 静止格子 BF 0–5、bfabf_261218)): 厚さ 40 nm の BF/真空 が abTEM 0.920 に対し
        //  ReciPro 既定の基底 N200 0.987・N400 0.983・N800 0.949・N1200 0.946。検出器の外 (HOLZ) へ散乱するビームが足りないと明視野の平均が高く出る。
        //  方向の刻みでは直らない。境目の厚さ・本数は決められないので、円錐に届く検出器には常に出す (HOLZ_RING_UNDERCOVERED は検出器に入る環だけを見るので拾えない)
        if (relation != "outside")
            conventionalNotes.Add(new McpNote("LOW_ANGLE_BEAM_CONVERGENCE", // 261219Cl 変更: 入射方向別の方法だけ (行列共有の方法は基底の半径で決まり、本数の指定が無い)
                // "BF and ABF mean intensities and contrast can be sensitive to the number and selection of beams, especially for thicker specimens: missing scattering paths outside the detector (for example to the higher-order Laue zones) can make the bright-field mean intensity too high. For quantitative comparisons, check convergence at several increasing beam counts; a finer angular step alone does not resolve this.",
                // "BF・ABF の平均の強度やコントラストは、特に厚い試料で、計算に含めるビームの数と選び方に左右されます。検出器の外 (高次ラウエ帯など) へ散乱するビームが足りないと、明視野の平均の強度が高めに出ることがあります。定量的に比べるときは、ビーム数を段階的に増やして確かめてください。角度の刻みを細かくするだけでは、この影響は解消しません。")); // 261219Cl 変更前
                // 261219Cl 変更 (codex2 a8 §7): N800 と N1200 が近いのに abTEM と約 3 % 違った → 「2 条件が近くても収束とは限らない」を足す
                // "BF and ABF mean intensities and contrast can be sensitive to beam selection, especially for thicker specimens. Missing scattering paths to higher-order Laue zones can make the bright-field mean intensity too high. For quantitative work, compare several substantially different beam counts. Similar results at two beam counts do not guarantee convergence. A finer angular step alone cannot correct an incomplete beam basis.",
                // "BF・ABF の平均強度やコントラストは、特に厚い試料で、計算に含めるビームの選び方に左右されます。高次ラウエ帯への散乱経路が不足すると、明視野の平均強度が高めに出ることがあります。定量的に比較するときは、ビーム数を大きく変えて複数の条件で確かめてください。2 条件の結果が近くても、収束しているとは限りません。角度の刻みを細かくするだけでは、ビームの不足は解消しません。")); // 261219Cl 変更前
                // 261219Cl 変更 (codex2 a9 §5-3): HOLZ の不足で BF が高く出るのは静止格子・小さな変位で目立つ (Si [001] 40 nm の N80→N800: B 0.5 Å² −0.1 %、0.25 −0.5 %、0.1 −2.2 %、0 は数千本まで動く)。
                //  熱振動ありでも重い元素・大きい胞ではビーム数が効く (SrTiO₃・Au) ので、出す条件は変えない
                "BF and ABF intensities and contrast can depend on the number and selection of beams, especially for thick specimens. For a static lattice or small atomic displacements, missing scattering paths to higher-order Laue zones can make the bright-field mean intensity too high. For quantitative work, compare several substantially different beam counts. Similar results at two beam counts do not guarantee convergence. A finer angular step alone cannot correct an incomplete beam basis.",
                "BF・ABF 像の強度とコントラストは、特に厚い試料で、計算に含める回折波の数と選び方に依存します。静止格子や原子の変位が小さい条件では、高次ラウエ帯への散乱を十分に計算に含められず、明視野像の平均強度を過大評価することがあります。定量的に比較する場合は、回折波の数を広い範囲で変えて収束を確かめてください。2 条件の結果が近いだけでは、収束したとは限りません。角度分解能を細かくするだけでは、回折波の不足は解消しません。"));

        // 261218Cl 追加 (codex2 a5 §2-2、abTEM との比べ (Si、bfabf_261218)): 入射の方向の格子の周期の箱 L = 1/Δk (Δk = 2 sin(1.05α)/(λ (N_div − 1))、格子の端の点は ±sin(1.05α)) が、
        //  探針の広がり 2 t_max tan α に比べて小さいと、厚い試料で像のコントラストが変わる (Si の 40 nm・25 mrad で R = 1.15 → 20 %、2.3 → 6 %、3.1 → 2 %)。
        //  R = L / (2 t_max tan α) が 3 未満なら知らせる (経験の目安で、精度の保証ではない)。既定の刻みは変えない (自動で細かくすると時間とメモリが黙って増える)
        //  261219Cl: 境目は 5 未満、案内の目標は R = 6 に変えた (codex2 a10 §6、下の if)
        {
            var lambdaNm = UniversalConstants.Convert.EnergyToElectronWaveLength(voltage);
            double alpha = conv / 1000, tMax = thicknesses.Max(), sinEdge = Math.Sin(alpha * 1.05);
            double box = lambdaNm * (division - 1) / (2 * sinEdge), probeSpread = 2 * tMax * Math.Tan(alpha), ratio = box / probeSpread;
            // if (ratio < 3) // 261219Cl 変更前
            // 261219Cl 変更 (codex2 a10 §6): R < 5 に広げ、案内の目標も R = 6 へ。Si [001] 25 mrad 40 nm の分割 96→192→384 (R 2.3→4.6→9.2) で、
            //  静止格子の全角度の弾性像の画素ごとのずれ (流束は 1 のはず) の最大が 4.3→2.1→1.6 %、熱振動ありの列上の ABF の弾性が凍結フォノン比 +8.6→+3.2→+1.8 %。
            //  平均はほとんど変わらないまま局所の強度が動く。主因は K+q の振幅の双線形補間 (逆格子に合わせた格子で最大のずれ 3.9→0.6 %)
            // 261219Cl 追加: 行列共有の方法は補間が無いので、知らせるのは探針の繰り返しが広がりより狭いときだけ (Si [001] の 120 nm・比 0.73 でも ABF の平均はよく合ったが、像の形は保証できない)
            // if (ratio < 1) // 261222Cl 変更前 (4 行): 下の PROBE_ALIASING へ置き換えた
            // cosetNotes.Add(new McpNote("ANGULAR_SAMPLING_FOR_THICKNESS",
            // $"The requested angular step may be too coarse for this specimen. Because the incident directions are sampled, the probe repeats at a finite distance, which may be less than its spread of about {probeSpread.ToString("0.#", inv)} nm at {tMax.ToString("0.#", inv)} nm thickness. Repeat the calculation with a smaller angular_step_mrad and compare the mean and the contrast of the image.",
            // $"指定した角度分解能は、この試料には粗すぎる可能性があります。入射方向を有限の間隔で分けて計算すると、プローブが計算上、一定の周期で繰り返されます。この周期が、厚さ {tMax.ToString("0.#", inv)} nm でのプローブの広がり (約 {probeSpread.ToString("0.#", inv)} nm) より短い可能性があります。angular_step_mrad を小さくして再計算し、平均強度とコントラストを比較してください。"));
            // 261222Cl 変更 (作者の判断 12-22「警告を出す」): 行列共有の方法だけの上の注意 (探針の広がり 2 t tan α だけを見る) を、球面収差・デフォーカスも入れた
            //  プローブの半径 R で両方の方法に出す PROBE_ALIASING に置き換えた。式は画面・マクロと同じ StemSimulationResult.EstimateProbeRadius。刻みは受け付けた値を使う
            //  (実際の刻みは格子で少し変わるが、注意を渡された条件だけで決める)。Cs 0・デフォーカス 0 なら R = t α で、上の ratio < 1 とほぼ同じ
            {
                double radius = StemSimulationResult.EstimateProbeRadius(cs * 1e6, alpha, defocuses, tMax), period = lambdaNm / (step / 1000);
                if (period < 2 * radius)
                {
                    string S(double v) => v.ToString("0.###", inv);
                    double needed = Math.Floor(lambdaNm / (2 * radius) * 1e6) / 1e3, minStep = Math.Ceiling(conv * 2 * 1.05 / MaxDivision * 1000) / 1000;
                    // double aFix = Math.Floor(StemSimulationResult.EstimateAliasFreeConvergence(cs * 1e6, alpha, defocuses, tMax, period) * 1e4) / 10;  // 261222Cl 変更前
                    // // Cs を 0 にすれば重ならないときだけ、Cs を下げる直し方も挙げる (厚さだけで広がるなら Cs では直らない)
                    // bool csHelps = cs != 0 && 2 * StemSimulationResult.EstimateProbeRadius(0, alpha, defocuses, tMax) <= period;
                    // bool stepAllowed = needed >= minStep;
                    // var remedyEn = (stepAllowed ? $"angular_step_mrad of {S(needed)} or smaller, " : "") + $"convergence_mrad of {aFix.ToString("0.#", inv)} or smaller" + (csHelps ? ", or a smaller |cs_mm|" : "") +
                    // (stepAllowed ? "" : $" (the angular step needed, {S(needed)} mrad, is finer than the smallest allowed, {S(minStep)} mrad)");
                    // var remedyJa = (stepAllowed ? $"angular_step_mrad を {S(needed)} 以下にする、" : "") + $"convergence_mrad を {aFix.ToString("0.#", inv)} 以下にする" + (csHelps ? "、cs_mm の絶対値を小さくする" : "") +
                    // "のいずれかで解消します" + (stepAllowed ? "" : $" (必要な角度分解能 {S(needed)} mrad は、指定できる最小値 {S(minStep)} mrad より細かいため、刻みでは解消できません)");
                    // 261222Cl 変更 (作者の指摘 12-22「Cs は実験者が変えられない。実験者の工夫でどうにかなる部分と、そうでない部分を切り分ける」): 直し方を、計算の設定
                    //  (angular_step_mrad。条件を変えずに直る) と、実験で変えられる収束半角 (この Cs で最も細いプローブの角より大きいときだけ) に分けた。Cs を下げる案と、
                    //  今の刻みのまま重ならない収束半角 (二分法) は外した。画面の注意 (StemSimulationResult.ProbeAliasingNote) と同じ考え方
                    bool stepAllowed = needed >= minStep;
                    double aOpt = StemSimulationResult.OptimumProbeConvergence(cs * 1e6, lambdaNm) * 1000;
                    bool wide = conv > 1.05 * aOpt;
                    string best = aOpt.ToString("0.#", inv), focus = StemSimulationResult.OptimumProbeDefocus(cs * 1e6, lambdaNm).ToString("0", inv), csText = cs.ToString("0.###", inv);
                    var remedyEn = (stepAllowed ? $" angular_step_mrad is only a calculation setting: {S(needed)} or smaller removes the overlap without changing the conditions."
                            : $" The angular step needed, {S(needed)} mrad, is finer than the smallest allowed at this convergence_mrad, {S(minStep)} mrad, so the step alone cannot remove the overlap.") +
                        (wide ? $" convergence_mrad can be changed in the experiment: with cs_mm = {csText} at this voltage the probe is finest at about {best} mrad (defocus about {focus} nm), and at {S(conv)} mrad it is spread in the experiment as well. Check that convergence_mrad matches the experiment." : "");
                    var remedyJa = (stepAllowed ? $"angular_step_mrad は計算だけの設定なので、{S(needed)} 以下にすれば条件を変えずに重なりを解消できます。"
                            : $"必要な角度分解能 {S(needed)} mrad は、この convergence_mrad で指定できる最小値 {S(minStep)} mrad より細かいため、刻みだけでは解消できません。") +
                        (wide ? $"収束半角は実験で変えられます。この加速電圧で cs_mm = {csText} なら、プローブが最も細くなるのは約 {best} mrad (デフォーカス約 {focus} nm) で、{S(conv)} mrad では実験でもプローブが広がります。convergence_mrad が実験と合っているか確かめてください。" : "");
                    var note = new McpNote("PROBE_ALIASING",
                        $"The angular step ({S(step)} mrad) is too coarse for this probe. Because the incident directions are sampled at this step, the calculated probe repeats every {period.ToString("0.#", inv)} nm, " +
                        $"but spherical aberration, defocus and the specimen thickness (up to {tMax.ToString("0.#", inv)} nm) spread it to a radius of about {radius.ToString("0.#", inv)} nm. " +
                        // $"The repeated probes overlap and interfere, so the image contrast can be wrong by up to tens of percent. Remedies: {remedyEn}.", // 261222Cl 変更前
                        $"The repeated probes overlap and interfere, so the image contrast can be wrong by up to tens of percent.{remedyEn}",
                        $"角度分解能 ({S(step)} mrad) が、このプローブには粗すぎます。入射方向をこの間隔で分けて計算するため、プローブは計算上 {period.ToString("0.#", inv)} nm ごとに繰り返されます。" +
                        $"一方、球面収差・デフォーカス・試料の厚さ (最大 {tMax.ToString("0.#", inv)} nm) により、プローブは半径約 {radius.ToString("0.#", inv)} nm まで広がっています。" +
                        // $"繰り返されたプローブどうしが重なって干渉するため、像のコントラストが最大で数十 % 狂うことがあります。{remedyJa}。", // 261222Cl 変更前
                        $"繰り返されたプローブどうしが重なって干渉するため、像のコントラストが最大で数十 % 狂うことがあります。{remedyJa}",
                        "/angular_step_mrad");
                    cosetNotes.Add(note); conventionalNotes.Add(note);
                }
            }
            if (ratio < 5)
            {
                // var divNeeded = (int)Math.Ceiling(3 * probeSpread * 2 * sinEdge / lambdaNm) + 1; // 261219Cl 変更前
                var divNeeded = (int)Math.Ceiling(6 * probeSpread * 2 * sinEdge / lambdaNm) + 1;
                // var stepNeeded = Math.Floor(conv * 2 * 1.05 / divNeeded * 1000) / 1000; // 261218Cl 変更前 (4 行)
                // var hint = divNeeded <= MaxDivision
                //     ? ($"angular_step_mrad of about {stepNeeded.ToString("0.###", CultureInfo.InvariantCulture)} or smaller", $"angular_step_mrad を {stepNeeded.ToString("0.###", CultureInfo.InvariantCulture)} 程度以下")
                //     : ("a smaller angular_step_mrad (the finest allowed may still not be enough; consider thinner thicknesses)", "angular_step_mrad を小さく (許される最も細かい刻みでも足りないかもしれません。厚さを薄くすることも考えてください)");
                // 261218Cl 変更 (codex2 a6 §2-2 B): 切り下げた刻みが上限の分割数を超えないよう、許される最も細かい刻み (TOO_MANY_POINTS の案内と同じ式) で抑え、その値も添える
                var minStep = Math.Ceiling(conv * 2 * 1.05 / MaxDivision * 1000) / 1000;
                var stepNeeded = Math.Max(Math.Floor(conv * 2 * 1.05 / divNeeded * 1000) / 1000, minStep);
                string S(double v) => v.ToString("0.###", CultureInfo.InvariantCulture);
                var hint = divNeeded <= MaxDivision
                    ? ($"angular_step_mrad of about {S(stepNeeded)} or smaller (the finest allowed is {S(minStep)})", $"定量的に比較する場合は、angular_step_mrad を {S(stepNeeded)} 程度以下にして再計算し、平均強度とコントラストの両方を確かめてください (指定できる最小値は {S(minStep)})。")
                    : ($"a smaller angular_step_mrad (the finest allowed, {S(minStep)}, may still not be enough; consider thinner thicknesses)", $"定量的に比較する場合は、angular_step_mrad を小さくして再計算し、平均強度とコントラストの両方を確かめてください。指定できる最小値 ({S(minStep)}) でも十分な精度が得られない場合は、より薄い試料での計算も検討してください。");
                conventionalNotes.Add(new McpNote("ANGULAR_SAMPLING_FOR_THICKNESS",
                    // (ratio < 1.5 ? "The incident-direction step is likely too coarse for this thickness and convergence angle" : "The incident-direction step may be coarse for this thickness and convergence angle") + // 261219Cl 変更前
                    // 261219Cl 変更 (codex2 a10 §6): 補間で局所の強度が動くこと、平均とコントラストの両方を確かめることを書く
                    (ratio < 1.5 ? "The incident-direction grid is likely too coarse for this thickness and convergence angle" : "The incident-direction grid may be too coarse for this thickness and convergence angle") +
                    $" (the probe repeats every {box.ToString("0.#", CultureInfo.InvariantCulture)} nm, against a probe spread of about {probeSpread.ToString("0.#", CultureInfo.InvariantCulture)} nm at {tMax.ToString("0.#", CultureInfo.InvariantCulture)} nm). " +
                    // $"The image contrast of thick samples can change. Check by rerunning with {hint.Item1} and comparing.", // 261219Cl 変更前
                    "Interpolation of the propagated waves can affect local intensities and image contrast, even when the mean intensity changes little. " +
                    $"For quantitative comparisons, repeat the calculation with {hint.Item1} and check both the mean intensity and the image contrast.",
                    // (ratio < 1.5 ? "この厚さと収束角に対して、入射の方向の刻みが粗すぎる可能性が高いです" : "この厚さと収束角に対して、入射の方向の刻みが粗い可能性があります") + // 261219Cl 変更前
                    (ratio < 1.5 ? "この試料厚さと収束半角に対して、角度分解能が粗すぎる可能性が高いです" : "この試料厚さと収束半角に対して、角度分解能が粗い可能性があります") +
                    $" (計算上のプローブの繰り返し周期は {box.ToString("0.#", CultureInfo.InvariantCulture)} nm、厚さ {tMax.ToString("0.#", CultureInfo.InvariantCulture)} nm でのプローブの広がりは約 {probeSpread.ToString("0.#", CultureInfo.InvariantCulture)} nm)。" +
                    // $"厚い試料では像のコントラストが変わることがあります。{hint.Item2} にして計算し直し、結果の変化を確かめてください。")); // 261219Cl 変更前
                    "波動関数の補間の影響により、平均強度の変化が小さくても、局所的な強度や像のコントラストが変わることがあります。" +
                    hint.Item2));
            }
        }

        // 261219Cl 追加: どの方法で計算するか (計算せずに調べる)。coset の指定で使えなければここで断る
        var model = crystal.CreateCrystal();
        var (rotation, _) = CrystalOrientation.FromZoneAxis(model, axis, upIn == null ? default : (upIn[0], upIn[1], upIn[2]));
        model.RotationMatrix = new Matrix3D(rotation);
        var forecast = new BetheMethod(model).ForecastStemMethod(options, voltage, rotation, conv / 1000, images, pixels * pixels, thread: McpJobs.ThreadCap);
        if (method == StemMethod.Coset && forecast.Method != StemMethod.Coset)
            throw new McpToolException(crystal.Origin != "public" && ResultStore.ReturnPolicy != "all" // 261219Cl 変更 (codex2 a27 §1): 理由には行列の次元など、格子の大きさを推せる値が入る
                ? new McpError("METHOD_UNAVAILABLE", "The shared-matrix method cannot be used for this structure with these settings.", "/method", Suggestion: "Use method auto or per_direction.")
                : new McpError("METHOD_UNAVAILABLE", $"The shared-matrix method cannot be used: {forecast.Reason}.", "/method",
                Suggestion: forecast.Obstacle == StemCosetObstacle.HolzOffGrid ? "Use holz_layers 0 (projected potential), or method per_direction." : "Use method auto or per_direction."));
        if (forecast.Method == StemMethod.Conventional && !args.Has("beams")) addDefault($"{DefaultBeams} beams (Bloch waves)", $"回折波の数 {DefaultBeams}");
        if (args.Has("beams"))
            cosetNotes.Add(new McpNote("BEAMS_NOT_USED", "beams applies to the per-direction method only; the shared-matrix method chose its own basis (elastic_limit_mrad and holz_layers). Give method per_direction to use beams.",
                "beams は入射方向別の計算で使う設定です。今回は行列共有で計算したため、計算に含める回折波は弾性散乱角の上限 (elastic_limit_mrad) と HOLZ の最高次数 (holz_layers) から決まっています。beams を使う場合は、method に per_direction を指定してください。", "/beams"));
        // if (method != StemMethod.Conventional && (args.Has("holz_layers") || args.Has("elastic_limit_mrad"))) // 261220Cl 変更前 (per_direction を指定したときは黙って無視していた)
        if (args.Has("holz_layers") || args.Has("elastic_limit_mrad")) // 261220Cl 変更 (codex2 a43)
            conventionalNotes.Add(new McpNote("SHARED_MATRIX_OPTIONS_NOT_USED", "holz_layers and elastic_limit_mrad apply to the shared-matrix method only and were not used.", "holz_layers と elastic_limit_mrad は行列共有で使う設定です。今回は入射方向別で計算したため、反映されていません。", "/method"));

        // 261211Cl 追加 (codex2 査読 #7): 核の作業域の下限の見積もり。核は全スライスの透過係数 16·S·K·N と、固有ベクトル 16·K'·N² (K' = 対称で減らした代表の方向) の
        //   小さい方の経路を選べる。K' は最大で 1/48 まで減るので、それでも物理メモリの半分を超える要求は走らせても終わらない
        var dirsInCone = Enumerable.Range(0, division * division).Count(i => { double r = division / 2.0, x = i % division - r + 0.5, y = i / division - r + 0.5; return x * x + y * y <= r * r; });
        // var slices = thicknesses.Sum(t => Math.Ceiling(t / SliceNm)); // 261218Cl 変更前 (codex2 a2 §B-4: 核は直前の厚さとの差を切る。系列では数え過ぎた)
        var slices = (double)thicknesses.Select((t, i) => Math.Max(1, (int)((t - (i == 0 ? 0 : thicknesses[i - 1])) / SliceNm))).Sum(); // BetheMethod の _thick と同じ数
        // var lowerBound = 16.0 * Math.Min(slices * dirsInCone * beams, dirsInCone / 48.0 * beams * beams); // 261218Cl 変更前
        var lowerBound = 16.0 * Math.Min(slices * dirsInCone * beams, dirsInCone / 48.0 * beams * beams) + 16.0 * 3 * images * pixels * pixels; // 261218Cl 変更: 像 (核の 3 成分と写し)
        var physical = (double)GC.GetGCMemoryInfo().TotalAvailableMemoryBytes;
        // 261222Cl 追記: dirsInCone は正方の格子で数えた方向の数。逆格子にそろえた格子でも刻みは指定以下なので桁は同じ。文では「about」とし、そろえた格子の実際の数は出さない (私有の結晶の格子の大きさを推せる)
        if (forecast.Method == StemMethod.Conventional && lowerBound > physical / 2) // 261219Cl 変更: 行列共有の方法は RunSTEM が空きメモリから並列を決める
            throw new McpToolException(new McpError("TOO_LARGE", $"The calculation needs at least about {lowerBound / (1 << 30):0.#} GiB of working memory (about {dirsInCone:#,0} incident directions, {beams} beams, {slices:#,0} slices); this computer has {physical / (1 << 30):0.#} GiB.",
                "/angular_step_mrad", Suggestion: "Use a larger angular_step_mrad, fewer beams, or fewer or thinner thicknesses."));

        if (defaults.Count > 0)
            notes.Add(new McpNote("DEFAULT_APPLIED", $"Defaults used (preset {Preset}): " + string.Join(", ", defaults.Select(d => d.En)) + ".",
                $"次の項目には既定値 (プリセット {Preset}) を使用しました: " + string.Join("、", defaults.Select(d => d.Ja)) + "。"));

        // var request = new Request(crystal, zoneIn, axis, upIn == null ? default : (upIn[0], upIn[1], upIn[2]), voltage, conv, inner, outer, step, division, beams, thicknesses, // 261218Cl 変更前
        //     pixels, pixel, defocus, cs, source, args.ToJson());
        var request = new Request(crystal, zoneIn, axis, upIn == null ? default : (upIn[0], upIn[1], upIn[2]), voltage, conv, detector, label, relation, inner, outer, step, division, beams,
            thicknesses, defocuses, pixels, pixel, cs, cc, spread, delta, source, staticLattice, args.ToJson(), options, cosetNotes, conventionalNotes); // 261219Cl 変更
        // var job = McpJobs.Start("simulate_haadf", crystal, (job, ct) => Run(request, notes, job, ct), request.RawArguments); // 261218Cl 変更前
        // var job = McpJobs.Start("simulate_stem", crystal, (job, ct) => Run(request, notes, job, ct), request.RawArguments); 変更前
        var job = McpJobs.Start("simulate_stem", crystal, (job, ct) => Run(request, notes, job, ct), request.RawArguments, requestToken: requestToken); // 261220Ch
        var o = new JsonObject { ["job_id"] = job.Id, ["state"] = job.State, ["detector"] = detector ?? "custom", ["detector_label"] = label, ["image_pixels"] = new JsonArray(pixels, pixels), // 261219Cl 変更 (codex2 a26 §A-3 ②): probe_grid_across (入射方向別の正方格子の分割) は下へ
            ["thickness_points"] = thicknesses.Length, ["defocus_points"] = defocuses.Length, ["method_forecast"] = forecast.Method == StemMethod.Coset ? "shared_matrix" : "per_direction" }; // 261219Cl 追加。codex2 a27 §7-2: 計算を始めるときの空きメモリで替わりうるので見込み (確定は要約の method)
        // if (forecast.Method == StemMethod.Conventional) o["probe_grid_across"] = division; // 261219Cl 変更: 行列共有の格子は逆格子に合わせるので、この分割は使わない。261222Cl 変更前
        if (forecast is { Method: StemMethod.Conventional, LatticeAligned: false }) o["probe_grid_across"] = division; // 261222Cl 変更: 入射方向別でも、逆格子にそろえた格子を使う見込みなら出さない
        // return McpJobs.Started(job, o, $"Started job {job.Id} (HAADF-STEM, {pixels} x {pixels} pixels, {thicknesses.Length} thickness point(s)). This may take minutes. Poll job_status, then call job_result."); // 261218Cl 変更前
        return McpJobs.Started(job, o, $"Started job {job.Id} ({label}, {pixels} x {pixels} pixels, {thicknesses.Length} thickness and {defocuses.Length} defocus point(s)). This may take minutes. Call job_status, which waits for the end, then job_result.");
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
                StemStage.CosetMatrix => "propagation of the incident waves (elastic and thermal diffuse)", // 261219Cl 変更: FFT の伝播に (行列を作らない)
                _ => p.Stage.ToString(),
            };
            job.Progress(stage, (int)Math.Round(Math.Clamp(p.Fraction, 0, 1) * 1000), 1000);
        }
        bethe.StemProgressChanged += progress;
        var sw = System.Diagnostics.Stopwatch.StartNew();
        // 261221Ch 変更前
        // 261211Cl 追加 (codex 査読 r_usability): HOLZ の基底と TDS の核は、核と同じ規則 (研究用の環境変数、無ければ既定) でここで決めて渡し、manifest に残す (show_result が画面に同じ値を渡す)
        // var holzBothSides = Environment.GetEnvironmentVariable("RECIPRO_STEM_HOLZ_BOTHSIDES") != "0";
        // var tdsKernel = Environment.GetEnvironmentVariable("RECIPRO_STEM_TDS_NONLOCAL") == "1" ? StemTdsKernel.Midpoint : StemTdsKernel.Local;
        // 261221Ch 変更: この 2 値は RunSTEM へ渡していなかった。実効値は結果から読み、下の環境変数の記録はそのままにする。
        try
        {
            McpJobs.RunWorker(h => bethe.StemCompleted += h, h => bethe.StemCompleted -= h,
                // () => bethe.RunSTEM(q.Beams, q.VoltageKv, q.CsMm * 1e6, 0, SliceNm, new Size(q.ImagePixels, q.ImagePixels), q.PixelNm, q.SourceFwhmNm, // 261218Cl 変更前 (焦点ぶれ 0・デフォーカス 1 点)
                //     rotation, q.Thicknesses, [q.DefocusNm], dirs, q.ConvergenceMrad / 1000, q.InnerMrad / 1000, q.OuterMrad / 1000, thread: threads,
                //     holzBothSides: holzBothSides, tdsKernel: tdsKernel),
                () => bethe.RunSTEM(q.Beams, q.VoltageKv, q.CsMm * 1e6, q.DeltaNm, SliceNm, new Size(q.ImagePixels, q.ImagePixels), q.PixelNm, q.SourceFwhmNm,
                    rotation, q.Thicknesses, q.Defocuses, dirs, q.ConvergenceMrad / 1000, q.InnerMrad / 1000, q.OuterMrad / 1000, thread: threads,
                    // holzBothSides: holzBothSides, tdsKernel: tdsKernel), // 261218Cl 変更 // 261219Cl 変更前 (入射方向別の方法だけの設定を渡すと、Auto が必ず従来になる。渡さなければ核が同じ環境変数と既定を読む)
                    options: q.Options),
                bethe.CancelSTEM, ct);
        }
        finally { bethe.StemProgressChanged -= progress; }
        var seconds = sw.Elapsed.TotalSeconds;
        var r = bethe.ResultStem ?? throw new InvalidOperationException("The STEM calculation finished without a result.");
        job.Progress("writing results", 1, 1);
        // 261219Cl 追加: 使った方法の注記
        var coset = r.Coset;
        // notes.AddRange(coset != null ? q.CosetNotes : q.ConventionalNotes); // 261222Cl 変更前
        // 261222Cl 変更: 補間の誤差についての注記は、正方の格子で計算したときだけ (逆格子にそろえた格子には補間が無い。刻みが粗すぎてプローブが重なるときは PROBE_ALIASING が別に出る)
        notes.AddRange(coset != null ? q.CosetNotes : q.ConventionalNotes.Where(n => !r.LatticeAligned || n.Code != "ANGULAR_SAMPLING_FOR_THICKNESS"));
        if (r.MethodObstacle != StemCosetObstacle.None)
            notes.Add(new McpNote("PER_DIRECTION_METHOD_USED", $"The per-direction method was used because {r.MethodReason}. Its result depends on the number of beams and on the angular step; check the convergence for quantitative work.",
                $"行列共有を使用できないため、入射方向別で計算しました (理由: {ObstacleJa(r.MethodObstacle)})。定量的に使う場合は、回折波の数と角度分解能を変えて、結果が収束していることを確かめてください。", "/method"));
        if (coset is { ElasticTruncated: true })
        {
            // 261219Cl 変更 (codex2 a18 §C-6 ⑥): 検出器の全体が上限の外にあるときは、像が TDS だけから成ることをはっきり言う
            string lim = (coset.ElasticMaxAngle * 1e3).ToString("0.#", CultureInfo.InvariantCulture), inner = (coset.DetectorInner * 1e3).ToString("0.#", CultureInfo.InvariantCulture);
            notes.Add(coset.DetectorInner > coset.ElasticMaxAngle
                ? new McpNote("ELASTIC_ANGLE_LIMIT",
                    $"The elastic scattering limit is {lim} mrad, below the inner angle of the detector ({inner} mrad). The calculated image therefore contains only the modeled thermal diffuse scattering; elastic scattering into this detector is omitted, and tds_fraction = 1 is not evidence that the real signal is all diffuse. Raise elastic_limit_mrad to include the elastic part.", // 261219Cl 変更: holz_layers の案内は PROJECTED_POTENTIAL・FOLZ_NOT_INCLUDED に任せる
                    $"弾性散乱角の上限 ({lim} mrad) が検出器の内角 ({inner} mrad) より小さいため、計算結果には熱散漫散乱 (TDS) 成分だけが含まれています。tds_fraction = 1 でも、実際の検出信号がすべて TDS によるとは限りません。弾性散乱も含めるには、elastic_limit_mrad を大きくしてください。", "/elastic_limit_mrad")
                : new McpNote("ELASTIC_ANGLE_LIMIT",
                    $"Elastic scattering is included up to {lim} mrad, so the elastic signal on the part of this detector beyond it is missing{(coset.HasTds ? "; thermal diffuse scattering covers the whole detector" : "")}. Raise elastic_limit_mrad to include it.",
                    $"弾性散乱角の上限は {lim} mrad です。検出器のうち、この角度より外側に入る弾性散乱は計算に含まれていません{(coset.HasTds ? " (熱散漫散乱は検出器の全範囲で計算しています)" : "")}。含めるには、elastic_limit_mrad を大きくしてください。", "/elastic_limit_mrad"));
        }
        if (coset != null && !double.IsNaN(coset.MissingFolzAngle))
        {
            var ring = (coset.MissingFolzAngle * 1e3).ToString("0", CultureInfo.InvariantCulture);
            // bool projected = coset.HolzLayers == 0, automatic = q.Options.HolzLayers == null; // 261220Cl 変更前
            bool projected = coset.HolzLayers < coset.FirstLaueZone, automatic = q.Options.HolzLayers == null; // 261220Cl 変更 (codex2 a31 §1-2): 帯の手前の層までしか入っていない (ふつうは 0)
            int zone = coset.FirstLaueZone; // くり返しの単位胞では、散乱のある最初の帯は 2 番目以降
            string zoneEn = zone == 1 ? "first-order Laue zone ring" : $"ring of Laue zone {zone}, the lowest one with noticeable scattering", zoneJa = zone == 1 ? "第 1 ラウエ帯のリング" : $"第 {zone} ラウエ帯 (散乱が無視できない最も低次のラウエ帯) のリング";
            string hintEn = zone <= StemCalculationOptions.MaxHolzLayers ? $" Omit holz_layers, or give {zone}, to include it." : $" ReciPro includes at most {StemCalculationOptions.MaxHolzLayers} layers, so this ring cannot be included.", hintJa = zone <= StemCalculationOptions.MaxHolzLayers ? $"含めるには、holz_layers の指定を省くか、{zone} を指定してください。" : $"ReciPro で扱える層は {StemCalculationOptions.MaxHolzLayers} までなので、このリングは含められません。"; // 261220Cl 変更 (codex2 a48): 自動でも MaxHolzLayers まで
            // 261219Cl 変更 (codex2 a18 §C-2): 自動で入れられなかったときは、その理由を書く
            bool partly = coset.FolzPartlyIncluded; // 261219Cl 追加 (codex2 a20 §2-3): 環の一部は入っているとき
            string whyEn = !projected ? partly ? " (its outer part is beyond elastic_limit_mrad)" : " (it is outside elastic_limit_mrad)" : automatic ? coset.HolzReason == "" ? "" : $" ({coset.HolzReason})" : $" (holz_layers is {coset.HolzLayers})";
            string whyJa = !projected ? partly ? " (リングの外側の部分が elastic_limit_mrad を超えるため)" : " (elastic_limit_mrad を超えるため)" : automatic ? coset.HolzObstacle == StemCosetObstacle.None ? "" : $" (理由: {ObstacleJa(coset.HolzObstacle)})" : $" (holz_layers が {coset.HolzLayers} のため)";
            notes.Add(new McpNote("FOLZ_NOT_INCLUDED",
                $"The estimated thermal damping of the {zoneEn} ({(partly ? "up to " : "")}{ring} mrad) is weak, but the ring is {(partly ? "only partly" : "not")} included{whyEn}. {(partly ? "Part of the" : "The")} scattering of electrons into it is missing, so bright-field intensities of thick specimens can be several percent too high.{(projected ? automatic ? "" : hintEn : " Raise elastic_limit_mrad beyond the ring if the time allows.")}",
                $"{zoneJa} ({ring} mrad{(partly ? " まで" : "")}) では、熱振動による散乱の減衰が小さいと見積もられますが、このリングへの散乱は{(partly ? "一部しか" : "")}計算に含まれていません{whyJa}。そのため、厚い試料では明視野像の強度を数 % 過大評価することがあります。{(projected ? automatic ? "" : hintJa : "計算時間に余裕がある場合は、elastic_limit_mrad をこのリングの角度より大きくしてください。")}",
                projected ? "/holz_layers" : "/elastic_limit_mrad"));
        }
        else if (coset is { FaintFolzNotable: true }) // 261222Cl 追加: 弱いとみなした輪が検出器の中にある
        {
            string ring = (coset.FolzAngle * 1e3).ToString("0", CultureInfo.InvariantCulture), damping = coset.FolzDamping.ToString("0.00", CultureInfo.InvariantCulture), limit = Math.Ceiling(coset.FaintFolzLimit * 1e3).ToString("0", CultureInfo.InvariantCulture); int zone = coset.FirstLaueZone;
            notes.Add(new McpNote("FAINT_FOLZ_NOT_INCLUDED",
                $"The ring of Laue zone {zone} ({ring} mrad, estimated thermal damping {damping}) lies within this detector, but it was treated as weak and is not included. The intensity can therefore be too low: in a test at 200 kV (30 nm), the mean was 4 % too low at a damping of 0.1 and 10 % too low at 0.19. To include the ring, set holz_layers to {zone} and elastic_limit_mrad to {limit}; the calculation takes much longer.",
                $"第 {zone} ラウエ帯のリング ({ring} mrad、熱振動による減衰の見積もり {damping}) はこの検出器の範囲内にありますが、弱いとみなして計算に含めていません。そのため、強度を過小評価することがあります (200 kV・厚さ 30 nm の試験では、平均強度が、減衰 0.1 で 4 %、0.19 で 10 % 低くなりました)。リングを含めるには、holz_layers に {zone}、elastic_limit_mrad に {limit} を指定してください。計算時間は大幅に長くなります。", "/holz_layers"));
        }
        else if (coset is { HolzLayers: 0 }) // 261219Cl 変更 (codex2 a18 §C-6 ④): 0 を指定したときも同じ注意。比べの数値は説明書に置く
            notes.Add(new McpNote("PROJECTED_POTENTIAL",
                "The projected potential was used (holz_layers 0), without higher-order Laue zones. This can change the contrast, and the mean intensity by several percent (often higher in high-angle dark field). For quantitative work, compare with enough holz_layers to include the lowest Laue zone with noticeable scattering (1 for most crystals), and raise elastic_limit_mrad to contain its ring.",
                "投影ポテンシャルを使用し、0 次ラウエ帯だけで計算しました (holz_layers = 0)。高次ラウエ帯を含めると、像のコントラストが変わったり、平均強度が数 % 変わったりすることがあります (高角の暗視野像では、平均強度を過大評価しやすくなります)。定量的に比較する場合は、散乱が無視できない最も低次のラウエ帯までを含む holz_layers (多くの結晶では 1) と、その環の角度より大きい elastic_limit_mrad を指定した結果とも比較してください。", "/holz_layers")); // 261219Cl 変更: 短く

        if (coset is { FluxNotable: true }) // 261220Cl 追加 (codex2 a31 §1-1): 有限の層の数のために、全体の強度が保存しない
        {
            var deviation = (coset.FluxError * 100).ToString("0.0", CultureInfo.InvariantCulture);
            notes.Add(new McpNote("FEW_HOLZ_LAYERS",
                $"With holz_layers {coset.HolzLayers}, the total elastic intensity {(coset.HasTds ? "exceeds" : "differs from")} the incident intensity by up to {deviation} %. This shows a limitation of the finite set of HOLZ layers; it does not tell how large the error of the detector intensity is." +
                (coset.HolzLayers < StemCalculationOptions.MaxHolzLayers ? $" Compare with a larger holz_layers (at most {StemCalculationOptions.MaxHolzLayers}) before using the intensities quantitatively." : " Use the intensities quantitatively with caution."),
                $"holz_layers {coset.HolzLayers} では、弾性散乱の全強度が入射強度{(coset.HasTds ? "を最大" : "から最大")} {deviation} % {(coset.HasTds ? "超えています" : "ずれています")}。計算に含めた HOLZ の層の数が有限であることによるもので、検出器の強度の誤差の大きさを表す値ではありません。" +
                (coset.HolzLayers < StemCalculationOptions.MaxHolzLayers ? $"定量的に使う前に、holz_layers を増やした結果 (最大 {StemCalculationOptions.MaxHolzLayers}) と比較してください。" : "定量的に使うときは注意してください。"), "/holz_layers"));
        }

        // int nT = q.Thicknesses.Length, n = q.ImagePixels; // 261218Cl 変更前
        // double[] plane(StemImageStack s, int t) => s.Planes[t][0];
        int nT = q.Thicknesses.Length, nD = q.Defocuses.Length, n = q.ImagePixels;
        double[] plane(StemImageStack s, int t, int d) => s.Planes[t][d];
        // var cube = new double[(long)nT * 3 * n * n]; // 261218Cl 変更前 ([thickness][component])
        var cube = new double[(long)nT * nD * 3 * n * n];
        for (int t = 0; t < nT; t++)
            for (int d = 0; d < nD; d++)
            {
                var o = (long)(t * nD + d) * 3 * n * n;
                Array.Copy(plane(r.ImageBoth, t, d), 0, cube, o, n * n);
                Array.Copy(plane(r.ImageEla, t, d), 0, cube, o + n * n, n * n);
                Array.Copy(plane(r.ImageTDS, t, d), 0, cube, o + 2L * n * n, n * n);
            }
        if (cube.Any(v => !double.IsFinite(v)))
            throw new McpToolException(new McpError("NUMERIC_FAILURE", "STEM: some image values are not finite."));

        // 261218Cl 追加 (codex2 a2 §D-1): 真空の基準 (核と同じ離散化)、標準偏差・RMS コントラスト・TDS の割合
        var vacuum = r.VacuumFraction;
        double? overVacuum(double mean) => vacuum > 0 ? mean / vacuum : null;
        static double std(double[] p) { var m = p.Average(); return Math.Sqrt(p.Sum(v => (v - m) * (v - m)) / p.Length); }
        // var table = new McpTable( // 261218Cl 変更前 (厚さごとの 6 列)
        //     [("thickness", "number", "nm"), ("total_mean", ...), ("total_min", ...), ("total_max", ...), ("elastic_mean", ...), ("tds_mean", ...)],
        //     [.. Enumerable.Range(0, nT).Select(t => new object[] { q.Thicknesses[t], plane(r.ImageBoth, t).Average(), ... })]);
        const string frac = "fraction of incident electrons";
        var table = new McpTable(
            [("thickness", "number", "nm"), ("defocus", "number", "nm"), ("total_mean", "number", frac), ("total_min", "number", frac), ("total_max", "number", frac),
             ("total_std", "number", frac), ("elastic_mean", "number", frac), ("tds_mean", "number", frac), ("tds_fraction", "number", "TDS mean / total mean"),
             ("rms_contrast", "number", "total std / total mean"), ("total_mean_over_vacuum", "number", "total mean / vacuum_fraction")],
            [.. Enumerable.Range(0, nT * nD).Select(i =>
            {
                int t = i / nD, d = i % nD;
                var both = plane(r.ImageBoth, t, d);
                double mean = both.Average(), sd = std(both), tds = plane(r.ImageTDS, t, d).Average();
                return new object[] { q.Thicknesses[t], q.Defocuses[d], mean, both.Min(), both.Max(), sd, plane(r.ImageEla, t, d).Average(), tds,
                    mean > 0 ? tds / mean : null, mean > 0 ? sd / mean : null, overVacuum(mean) }; // 平均 0 では比は定まらない (空)
            })]);

        // 基底の開示 (検出器の中の HOLZ の環の帯が基底に半分も入っていない)
        if (r.Basis is { HolzRingUndercovered: true } basis)
            notes.Add(new McpNote("HOLZ_RING_UNDERCOVERED",
                $"Few beams of the HOLZ ring reaching the detector are in the basis ({basis.HolzRingText}); that ring's elastic intensity is missing and the elastic and TDS parts can both be off (often by a few percent, in either direction). Raise beams until the result stops changing.",
                $"検出器に入る HOLZ リングの回折波が、計算に十分に含まれていません ({basis.HolzRingText})。弾性散乱成分と TDS 成分の両方に数 % 程度の誤差が生じることがあります (増えるか減るかは条件によります)。回折波の数を増やして、結果が収束していることを確かめてください。"));

        // 261218Cl 追加 (codex2 a2 §D-2、a3 §G): 核は負の画素を 0 にする。0 にする直前 (光源のぼかしの後) の像ごとの最小・最大 (核の ClampStats) を比べ、
        //  最小が同じ像の最大の 5 % より深く (かつ 1e-8 より深く) 負なら、その成分で最も悪い像を知らせる。原因は断定しない
        //  (低角の検出の核の近似・ビームの数・角度の刻みなど。Si [110] の BF で TDS の最小 −1.3e-3・最大 2e-4 を見た)
        var inv = CultureInfo.InvariantCulture;
        var negative = new JsonObject();
        foreach (var (part, partJa, tds) in new[] { ("elastic", "弾性散乱成分", false), ("TDS", "TDS 成分", true) })
        {
            // var worst = r.ClampStats.Where(c => c.Tds == tds).MaxBy(c => -c.MinBeforeClamp / Math.Max(c.MaxBeforeClamp, 1e-300)); // 261218Cl 変更前
            // 261218Cl 変更 (codex2 a5 §6-3): 注記の対象 (絶対の深さ 1e-8 と最大の 5 %) を先に選んでから最悪を取る。以前は比だけで最悪を選んでから絶対の条件を見たので、
            //  ごく浅い負の像 (例 −1e−10 / 1e−11) が選ばれると、本来知らせるべき別の像 (−1e−4 / 1e−3) の注記が出なかった。JSON の最悪は全体から
            // bool flagged(StemClampStats c) => c.MinBeforeClamp < -1e-8 && c.MinBeforeClamp < -0.05 * c.MaxBeforeClamp; // 261220Cl 変更前 (4 行)
            // double depth(StemClampStats c) => -c.MinBeforeClamp / Math.Max(c.MaxBeforeClamp, 1e-300);
            // var ofPart = r.ClampStats.Where(c => c.Tds == tds).ToList();
            // var worst = ofPart.Where(flagged).MaxBy(depth) ?? ofPart.MaxBy(depth);
            var worst = r.WorstNegative(tds) ?? r.ClampStats.Where(c => c.Tds == tds).MaxBy(c => c.RelativeDepth); // 261220Cl 変更: 判定は画面・マクロと共通 (StemClampStats.Significant。平均が 1 % より増えたときも知らせる)
            if (worst == null) continue;
            negative[tds ? "tds" : "elastic"] = new JsonObject
            {
                ["min_before_clamp"] = worst.MinBeforeClamp, ["max_before_clamp"] = worst.MaxBeforeClamp, ["negative_pixel_fraction"] = worst.NegativeFraction,
                ["clamped_mean_increment"] = worst.MeanIncrement, ["thickness_nm"] = q.Thicknesses[worst.ThicknessIndex], ["defocus_nm"] = q.Defocuses[worst.DefocusIndex] + 0.0,
            };
            if (worst.Significant) // 261220Cl 変更 (旧 flagged(worst))
                notes.Add(new McpNote("NEGATIVE_PIXELS_CLAMPED",
                    $"Physically impossible negative intensities appeared in the {part} part and were set to 0 (worst at thickness {q.Thicknesses[worst.ThicknessIndex].ToString(inv)} nm, defocus {(q.Defocuses[worst.DefocusIndex] + 0.0).ToString(inv)} nm: " +
                    $"down to {worst.MinBeforeClamp.ToString("G3", inv)} against a largest pixel of {worst.MaxBeforeClamp.ToString("G3", inv)}, {(worst.NegativeFraction * 100).ToString("0.#", inv)} % of the pixels; setting them to 0 raised the mean by {worst.MeanIncrement.ToString("G3", inv)}). " +
                    // $"Treat the quantitative values of the {part} part" + (tds ? " and its share of the total" : "") + " with caution. Possible causes include " +
                    // (tds ? "the approximation of the detector kernel at low angles, " : "") + "too few beams and a coarse angular_step_mrad.", // 261218Cl 変更前
                    // 261218Cl 変更 (codex2 a5 §6-2): 原因を成分で分ける。TDS の負値は低角の検出の近似で生じ、ビームの数・刻みでは消えないことがある (Si [110] の BF で N 125→300・分割 64→128 は効かなかった)
                    // (tds ? "At low angles this can come from the approximation of the detection process, and may not go away with more beams or a finer angular step. Treat the TDS intensity and its share of the total with caution." // 261219Cl 変更前
                    // 261219Cl 変更 (codex2 a10 §7-2): 0 にした画素に散漫散乱が無いとは限らない (Si [001] の BF の原子列の上で、凍結フォノンには散漫成分がある)
                    // (tds ? "At low angles ... " : "Check the convergence of the calculation, such as the number of beams and the incident-direction step (angular_step_mrad)."), // 261220Cl 変更前
                    (coset != null ? "Check the convergence of the calculation: compare with a larger elastic_limit_mrad" + (coset.HolzLayers < StemCalculationOptions.MaxHolzLayers ? " and holz_layers" : "") + ", and with a smaller angular_step_mrad." // 261220Cl 追加 (codex2 a34 B-1): 行列共有の方法はビームの数を使わない
                         : tds ? "At low angles this can come from the approximation of the detection process, and may not go away with more beams or a finer angular step. Treat the TDS intensity and its share of the total with caution. A reported zero at a clamped pixel does not establish that diffuse scattering is absent there."
                         : "Check the convergence of the calculation, such as the number of beams and the incident-direction step (angular_step_mrad)."),
                    $"{partJa}の計算で負の強度が生じたため、0 に補正しました (影響が最も大きいのは、試料厚さ {q.Thicknesses[worst.ThicknessIndex].ToString(inv)} nm、デフォーカス {(q.Defocuses[worst.DefocusIndex] + 0.0).ToString(inv)} nm の像です。" +
                    $"補正前の最小値は {worst.MinBeforeClamp.ToString("G3", inv)}、最大値は {worst.MaxBeforeClamp.ToString("G3", inv)} で、全ピクセルの {(worst.NegativeFraction * 100).ToString("0.#", inv)} % が負の値でした。補正により、平均強度は {worst.MeanIncrement.ToString("G3", inv)} 増えています)。" +
                    // $"{partJa}の部分の定量値" + (tds ? "と、全体に対する TDS の寄与" : "") + "には注意が必要です。" +
                    // (tds ? "低角での検出の核の近似、" : "") + "ビームの数、角度の刻みなどが原因となることがあります。")); // 261218Cl 変更前
                    // (tds ? "低角では検出の過程の近似によってこの現象が生じることがあり、ビームの数を増やしたり角度の刻みを細かくしたりしても解消しない場合があります。TDS の強度と全体に占める割合の定量評価には注意してください。" // 261219Cl 変更前
                    (coset != null ? (coset.HolzLayers < StemCalculationOptions.MaxHolzLayers ? "holz_layers と " : "") + "elastic_limit_mrad を大きくした結果や、angular_step_mrad を小さくした結果と比較して、計算の収束を確かめてください。" // 261220Cl 追加
                         : tds ? "低角では、TDS の検出モデルに含まれる近似が原因になることがあり、回折波の数や角度分解能を変えても解消しない場合があります。TDS の強度と全体に占める割合の定量評価には注意してください。0 に補正したピクセルでも、実際の TDS 強度が 0 とは限りません。"
                         : "回折波の数や角度分解能 (angular_step_mrad) を変えて、計算の収束を確かめてください。")));
        }
        // 261218Cl 追加 (codex2 a3 §F-2): 検出器が円錐に掛かるのに、真空で検出器に入る入射方向が格子に 1 つも無い (直進波を取り逃がした)
        // 261219Cl 変更 (codex2 a27 §2): 行列共有の格子は逆格子に合わせるので、実際に入ったかどうかは格子の大きさの手掛かりになる。私有の結晶では、渡された角度だけで決める (検出器の幅が刻みの 2 倍より狭い)
        if (q.Crystal.Origin != "public")
        {
            if (q.Relation != "outside" && q.OuterMrad - q.InnerMrad < 2 * q.StepMrad)
                notes.Add(new McpNote("DETECTOR_UNDERSAMPLED",
                    "The detector is narrower than twice the angular step, so the direct beam on it may be poorly sampled. Use a smaller angular_step_mrad.",
                    "検出器の角度幅が角度分解能の 2 倍より狭いため、検出器に入る透過波を十分に計算できていない可能性があります。angular_step_mrad を小さくしてください。", "/angular_step_mrad"));
        }
        else if (q.Relation != "outside" && r.VacuumDirectionCount == 0)
            notes.Add(new McpNote("DETECTOR_UNDERSAMPLED",
                "The detector reaches into the probe cone, but no incident direction of the grid falls on it without a specimen (vacuum_fraction 0): the direct beam on the detector is not sampled. Use a smaller angular_step_mrad.",
                "検出器の角度範囲は収束ビームと重なっていますが、計算に使った入射方向の中に、試料がない状態で検出器に入る方向が 1 つもありません (vacuum_fraction = 0)。透過波を正しく計算するため、angular_step_mrad を小さくしてください。",
                "/angular_step_mrad"));

        // 成果物 (261218Cl 変更: 名前は検出器の種類 = bf・abf・laadf・haadf、任意の角度は stem)
        var dir = job.Directory;
        var zoneText = "[" + string.Join(" ", q.ZoneInput) + "]";
        var name = q.Crystal.Record.name?.Trim();
        var artifacts = new List<McpArtifact>();
        var file = q.Label.EndsWith("-STEM") ? q.Detector : "stem";
        // 代表の像 = 最後の厚さと、0 に最も近いデフォーカス (要約の *_last はこの像)
        int last = nT - 1, rd = Enumerable.Range(0, nD).MinBy(d => (Math.Abs(q.Defocuses[d]), d));
        string tText(int t) => $"{q.Thicknesses[t].ToString("0.###", inv)} nm";
        string dText(int d) => $"{(q.Defocuses[d] + 0.0).ToString("0.###", inv)} nm";
        string panelLabel(int t, int d) => nD == 1 ? $"t = {tText(t)}" : nT == 1 ? $"Δf = {dText(d)}" : $"t {tText(t)}, Δf {dText(d)}";
        // var condition = $"{q.VoltageKv:0.###} kV  α {q.ConvergenceMrad:0.##} mrad  {q.InnerMrad:0.##}–{q.OuterMrad:0.##} mrad"; // 261218Cl 変更前
        // 261218Cl 変更 (codex2 a3 §C-2): 図だけを取り出しても検出器・厚さ・デフォーカス・収差が分かるよう、副題に条件
        var optics = (q.CsMm != 0 ? $"  Cs {q.CsMm.ToString("0.###", inv)} mm" : "") + (q.DeltaNm > 0 ? $"  Cc {q.CcMm.ToString("0.###", inv)} mm, ΔE {q.EnergySpreadEv.ToString("0.###", inv)} eV (σ_f {q.DeltaNm.ToString("0.##", inv)} nm)" : "")
            + (q.SourceFwhmNm > 0 ? $"  source {q.SourceFwhmNm.ToString("0.###", inv)} nm" : "");
        var condition = $"{q.VoltageKv.ToString("0.###", inv)} kV  α {q.ConvergenceMrad.ToString("0.##", inv)} mrad  detector {q.InnerMrad.ToString("0.##", inv)}–{q.OuterMrad.ToString("0.##", inv)} mrad"
            + (nT == 1 ? $"  t = {tText(0)}" : "") + (nD == 1 ? $"  Δf = {dText(0)}" : "") + optics;
        // artifacts.Add(ResultStore.Write(dir, "image", "figure", "image/png", "haadf.png", ... // 261218Cl 変更前 (各像を自分の範囲に伸ばした)
        artifacts.Add(ResultStore.Write(dir, "image", "figure", "image/png", file + ".png",
            DrawImages([.. Enumerable.Range(0, nT * nD).Select(i => (plane(r.ImageBoth, i / nD, i % nD), panelLabel(i / nD, i % nD)))], n, q.PixelNm,
                $"{name}  {zoneText}  {q.Label}  (total)", maxCols: nT > 1 && nD > 1 ? nD : 4, minTile: nT > 1 && nD > 1 ? 76 : 0, commonRange: true, subtitle: condition),
            new JsonObject { ["description"] = $"{q.Label} image (elastic + TDS) at each thickness and defocus; all panels share one intensity scale (black = the lowest, white = the highest value of all panels; given under each panel is its own range)." }));
        artifacts.Add(ResultStore.Write(dir, "components", "figure", "image/png", "components.png",
            DrawImages([(plane(r.ImageBoth, last, rd), "total"), (plane(r.ImageEla, last, rd), "elastic"), (plane(r.ImageTDS, last, rd), "TDS")], n, q.PixelNm,
                $"{name}  {zoneText}  {q.Label}", subtitle: $"t = {tText(last)}  Δf = {dText(rd)}  {q.VoltageKv.ToString("0.###", inv)} kV  α {q.ConvergenceMrad.ToString("0.##", inv)} mrad" + optics),
            new JsonObject { ["thickness_nm"] = q.Thicknesses[last], ["defocus_nm"] = q.Defocuses[rd], ["description"] = "Total, elastic and TDS parts at the last thickness (and the defocus closest to 0); each panel has its own minimum-maximum stretch." }));
        // artifacts.Add(ResultStore.WriteNpy(dir, "images", "data", "haadf.npy", cube, [nT, 3, n, n], ... // 261218Cl 変更前
        artifacts.Add(ResultStore.WriteNpy(dir, "images", "data", file + ".npy", cube, [nT, nD, 3, n, n],
            new JsonObject
            {
                ["shape"] = new JsonArray(nT, nD, 3, n, n), ["dtype"] = "float64",
                ["description"] = "[thickness][defocus][component][row][column]; component 0 = total, 1 = elastic, 2 = TDS; fraction of incident electrons reaching the detector; row 0 is the top (+Y), column 0 the left (-X).",
            }));
        // artifacts.Add(ResultStore.WriteCsv(dir, "table", table, "thickness.csv")); // 261218Cl 変更前
        artifacts.Add(ResultStore.WriteCsv(dir, "table", table, "series.csv"));

        // 要約
        var rot = new[] { rotation.E11, rotation.E12, rotation.E13, rotation.E21, rotation.E22, rotation.E23, rotation.E31, rotation.E32, rotation.E33 };
        var b = r.Basis;
        // double mean(StemImageStack s) => plane(s, last).Average(); // 261218Cl 変更前
        double mean(StemImageStack s) => plane(s, last, rd).Average();
        double contrast(StemImageStack s) { var p = plane(s, last, rd); var (mn, mx) = (p.Min(), p.Max()); return mx + mn > 0 ? (mx - mn) / (mx + mn) : 0; }
        double meanBoth = mean(r.ImageBoth), sdBoth = std(plane(r.ImageBoth, last, rd));
        var rq = r.ReferenceQuality;
        // 261218Cl 追加 (codex2 a2 §D-2): 数値の診断 (補間の残差・clamp の前の最小の画素)。大きいほど角度の刻みが粗い
        static double? finite(double v) => double.IsFinite(v) ? v : null; // 261219Cl 追加: 測っていない値 (行列共有の方法の NaN) は null
        JsonObject quality() => rq == null ? null : new JsonObject
        {
            ["elastic_hermitian_max"] = finite(rq.ElasticHermitianMax), ["elastic_q0_imag_max"] = finite(rq.ElasticQZeroImagMax), ["elastic_imag_over_real_max"] = rq.ElasticImagOverRealMax,
            ["elastic_min_pixel_before_clamp"] = rq.ElasticMinPixelBeforeClamp,
            ["tds_hermitian_max"] = finite(rq.TdsHermitianMax), ["tds_q0_imag_max"] = finite(rq.TdsQZeroImagMax), ["tds_imag_over_real_max"] = rq.TdsImagOverRealMax,
            ["tds_min_pixel_before_clamp"] = rq.TdsMinPixelBeforeClamp,
            // ["meaning"] = "Interpolation residuals of the incident-direction grid (relative), and the most negative pixels before the source blur and before negatives were set to 0. Large residuals suggest a too coarse angular_step_mrad; negative pixels can also come from too few beams or, for TDS, the approximation of the detector kernel (see negative_pixels).", // 261218Cl 変更前
            ["meaning"] = coset != null ? "Largest imaginary part of the synthesized images relative to the real part (elastic and TDS together), and the lowest pixel before negatives were set to 0. The shared-matrix method does not interpolate between directions; null = not measured." // 261219Cl 追加
                : (r.LatticeAligned ? "Deviations from I(-q) = I(q)* (relative; at the rounding level, because the incident directions lie on a grid aligned with the reciprocal lattice and nothing is interpolated), and the most negative pixels before negatives were set to 0. " // 261222Cl 追加
                    : "Interpolation residuals of the incident-direction grid (relative), and the most negative pixels before negatives were set to 0. Large residuals suggest a too coarse angular_step_mrad. ")
                    + "Negative elastic pixels call for checking convergence (beams, angular_step_mrad); negative TDS pixels at low angles can come from the approximation of the detection process and may not go away with more beams or a finer step (see negative_pixels).", // 261218Cl 変更 (codex2 a5 §6-2)
        };
        JsonArray nums(double[] xs) => new([.. xs.Select(x => (JsonNode)(x + 0.0))]);
        // 261221Ch 変更前
        // var methodRequested = q.Options.Method switch { StemMethod.Coset => "shared_matrix", StemMethod.Conventional => "per_direction", _ => "auto" }; // 261219Cl 追加
        // 261221Ch 変更: 予測時の情報と混ぜず、summary と manifest で受理後の記録を共有する。
        var methodRequested = r.MethodRequested switch { StemMethod.Coset => "shared_matrix", StemMethod.Conventional => "per_direction", _ => "auto" };
        var method = r.Method == StemMethod.Coset ? "shared_matrix" : "per_direction";
        var reason = r.MethodReason == "" ? null : r.MethodReason;
        var kernel = r.TdsKernel?.ToString().ToLowerInvariant();
        var summary = new JsonObject
        {
            ["crystal_id"] = q.Crystal.CrystalId,
            ["crystal_name"] = name,
            ["preset"] = Preset,
            ["detector"] = q.Detector ?? "custom", ["detector_label"] = q.Label, // 261218Cl 追加
            ["detector_relation_to_probe"] = q.Relation, // 261218Cl 追加: inside・straddling・outside (直進の円盤に対して)
            ["zone_input"] = new JsonArray([.. q.ZoneInput.Select(x => (JsonNode)x)]),
            ["zone_used"] = new JsonArray(q.Axis.U, q.Axis.V, q.Axis.W),
            ["up_hkl_used"] = new JsonArray(up.H, up.K, up.L),
            ["rotation_row_major"] = new JsonArray([.. rot.Select(x => (JsonNode)x)]),
            ["voltage_kv"] = q.VoltageKv,
            ["convergence_mrad"] = q.ConvergenceMrad,
            ["detector_mrad"] = new JsonArray(q.InnerMrad, q.OuterMrad),
            // ["defocus_nm"] = q.DefocusNm, ["cs_mm"] = q.CsMm, ["source_fwhm_nm"] = q.SourceFwhmNm, // 261218Cl 変更前
            ["defocus_nm"] = nums(q.Defocuses), ["cs_mm"] = q.CsMm, ["cc_mm"] = q.CcMm, ["energy_spread_ev_fwhm"] = q.EnergySpreadEv, ["chromatic_delta_nm"] = q.DeltaNm,
            ["source_fwhm_nm"] = q.SourceFwhmNm,
            ["static_lattice"] = q.StaticLattice, // 261218Cl 追加
            ["image_pixels"] = new JsonArray(n, n), ["pixel_nm"] = q.PixelNm, ["field_nm"] = n * q.PixelNm,
            ["image_center"] = "center of the unit cell projected along the zone axis",
            ["thickness_points"] = nT,
            ["thickness_nm_first"] = q.Thicknesses[0],
            ["thickness_nm_last"] = q.Thicknesses[^1],
            ["defocus_points"] = nD, // 261218Cl 追加
            ["intensity_definition"] = "Fraction of incident electrons that reach the detector (elastic + thermal diffuse scattering); 1 = every incident electron.",
            ["vacuum_fraction"] = vacuum, // 261218Cl 追加
            ["representative"] = new JsonObject { ["thickness_nm"] = q.Thicknesses[last], ["defocus_nm"] = q.Defocuses[rd] + 0.0, ["thickness_index"] = last, ["defocus_index"] = rd,
                ["selection"] = "last_thickness_nearest_zero_defocus", ["meaning"] = "the *_last values are for this image: the last thickness and the defocus closest to 0 (the earlier one on a tie)" }, // 261218Cl 追加
            ["total_mean_last"] = meanBoth, ["elastic_mean_last"] = mean(r.ImageEla), ["tds_mean_last"] = mean(r.ImageTDS),
            ["total_contrast_last"] = contrast(r.ImageBoth),
            ["total_std_last"] = sdBoth, ["rms_contrast_last"] = meanBoth > 0 ? sdBoth / meanBoth : null, // 261218Cl 追加 (平均 0 では null)
            ["tds_fraction_last"] = meanBoth > 0 ? mean(r.ImageTDS) / meanBoth : null, // 261218Cl 追加
            ["negative_pixels"] = negative, // 261218Cl 追加 (codex2 a3 §G-2: 成分ごとに最も負の深い像)
            ["vacuum_directions"] = r.VacuumDirectionCount, // 261218Cl 追加 (codex2 a3 §F-2)
            ["total_mean_over_vacuum_last"] = overVacuum(meanBoth), // 261218Cl 追加 (ADF では null)
            ["reference_quality"] = quality(), // 261218Cl 追加
            // ["beams_requested"] = q.Beams, ["beams_used"] = b?.BeamCount, // 261219Cl 変更前 (2 行)
            // ["basis"] = b?.ShortText,
            // 261219Cl 変更 (codex2 a26 §A-3 ②): 公開の前に意味を 1 つに。method = 使った方法、method_requested = 指定、beams_* は入射方向別だけ、matri* は行列共有だけ (もう一方は null)。manifest の effective も同じ鍵
            // 261221Ch 変更前
            // ["method"] = coset != null ? "shared_matrix" : "per_direction", ["method_requested"] = methodRequested, ["method_reason"] = r.MethodReason == "" ? null : r.MethodReason,
            // ["beams_requested"] = coset != null ? null : q.Beams, ["beams_used"] = b?.BeamCount,
            ["method"] = method, ["method_requested"] = methodRequested, ["method_reason"] = reason, // 261221Ch
            ["approximation"] = r.Approximation, ["tds_kernel"] = kernel,
            ["beams_requested"] = b?.RequestedBeams, ["beams_used"] = b?.BeamCount,
            ["matrices_solved"] = coset?.EigenCount, ["matrix_dimension_min"] = coset?.MatrixMin, ["matrix_dimension_max"] = coset?.MatrixMax, // 261219Cl 追加 (codex2 a20 §4-2): 行列の個数と次元 (次元 = 1 つの行列に入るビームの数)
            // 261221Ch 変更前
            // ["basis"] = coset?.ShortText ?? b?.ShortText,
            // ["holz_layers"] = coset?.HolzLayers, ["elastic_limit_mrad"] = coset != null ? Math.Round(coset.ElasticMaxAngle * 1e3, 2) : null, ["angular_step_mrad"] = q.StepMrad, ["angular_step_mrad_used"] = coset != null ? Math.Round(coset.AngularStep * 1e3, 4) : null,
            ["basis"] = r.BasisText, ["angular_step_mrad"] = q.StepMrad, ["angular_step_mrad_used"] = Math.Round(r.AngularStep * 1e3, 4), // 261221Ch
            ["holz_layers"] = coset?.HolzLayers, ["elastic_limit_mrad"] = coset != null ? Math.Round(coset.ElasticMaxAngle * 1e3, 2) : null,
            ["incident_directions_used"] = r.IncidentDirectionCount,
            ["incident_direction_grid"] = $"{r.DirectionGrid}, step {(r.AngularStep * 1e3).ToString("0.####", inv)} mrad", // 261222Cl 追加: 使った格子 (manifest の effective と同じ鍵・同じ文)。引数 method の説明が「結果にある」と述べている
            ["symmetry_used"] = string.IsNullOrEmpty(r.SymmetryDetail) ? null : r.SymmetryDetail,
            ["elapsed_s"] = Math.Round(seconds, 2),
        };
        // summary["text"] = $"HAADF-STEM of {name} ... // 261218Cl 変更前
        summary["text"] = $"{q.Label} of {name} ({q.Crystal.RecordKey}) along {zoneText}" + (q.ZoneInput.Length == 4 ? $" (= [{q.Axis.U} {q.Axis.V} {q.Axis.W}])" : "")
            + $", {q.VoltageKv.ToString(inv)} kV, convergence {q.ConvergenceMrad.ToString(inv)} mrad, detector {q.InnerMrad.ToString(inv)}–{q.OuterMrad.ToString(inv)} mrad ({q.Relation} the probe cone), " + (coset != null ? $"shared-matrix method ({coset.EigenCount} matrices, up to {coset.MatrixMax} beams each), " : $"per-direction method with {b?.BeamCount} beams, ") // 261219Cl 変更: 方法
            + (q.CsMm != 0 ? $"Cs {q.CsMm.ToString(inv)} mm, " : "")
            + (q.DeltaNm > 0 ? $"Cc {q.CcMm.ToString(inv)} mm with an energy spread of {q.EnergySpreadEv.ToString(inv)} eV (FWHM), i.e. a focus spread σ of {q.DeltaNm.ToString("0.###", inv)} nm, " : "")
            + (q.SourceFwhmNm > 0 ? $"source size {q.SourceFwhmNm.ToString(inv)} nm (FWHM), " : "")
            + $"{n} x {n} pixels of {q.PixelNm.ToString(inv)} nm, "
            + (nT == 1 ? $"thickness {q.Thicknesses[0].ToString(inv)} nm" : $"{nT} thicknesses from {q.Thicknesses[0].ToString(inv)} to {q.Thicknesses[^1].ToString(inv)} nm")
            + (nD == 1 ? (q.Defocuses[0] != 0 ? $", defocus {q.Defocuses[0].ToString(inv)} nm." : ".") : $", {nD} defocuses from {q.Defocuses[0].ToString(inv)} to {q.Defocuses[^1].ToString(inv)} nm.")
            + $" At {q.Thicknesses[last].ToString(inv)} nm" + (nD > 1 ? $" and defocus {(q.Defocuses[rd] + 0.0).ToString(inv)} nm" : "")
            + $" the detector receives {meanBoth.ToString("G4", inv)} of the incident electrons on average"
            + $" (elastic {mean(r.ImageEla).ToString("G4", inv)}, TDS {mean(r.ImageTDS).ToString("G4", inv)}); image range {plane(r.ImageBoth, last, rd).Min().ToString("G4", inv)}–{plane(r.ImageBoth, last, rd).Max().ToString("G4", inv)}"
            + (vacuum > 0 ? $"; without a specimen (vacuum) it would receive {vacuum.ToString("G4", inv)}, so sample / vacuum = {(meanBoth / vacuum).ToString("G4", inv)}." : ".");

        // manifest (最後に確定)
        var manifest = new JsonObject
        {
            ["schema_version"] = 1,
            ["job_id"] = job.Id,
            // ["tool"] = "simulate_haadf", // 261218Cl 変更前
            ["tool"] = "simulate_stem",
            ["state"] = "succeeded",
            ["started_utc"] = started.ToString("O"),
            ["finished_utc"] = DateTime.UtcNow.ToString("O"),
            ["software"] = ResultStore.Software(),
            ["inputs"] = new JsonObject
            {
                ["crystal_id"] = q.Crystal.CrystalId, ["record_key"] = q.Crystal.RecordKey, ["content_sha256"] = q.Crystal.ContentSha256,
                ["source"] = q.Crystal.SourceText, ["source_sha256"] = q.Crystal.SourceSha256, ["citation"] = q.Crystal.Citation, // 261211Cl 変更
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
                ["voltage_kv"] = q.VoltageKv, ["convergence_mrad"] = q.ConvergenceMrad, ["detector_mrad"] = new JsonArray(q.InnerMrad, q.OuterMrad),
                ["detector"] = q.Detector ?? "custom", ["detector_label"] = q.Label, ["detector_relation_to_probe"] = q.Relation, // 261218Cl 追加
                ["angular_step_mrad"] = q.StepMrad,
                // ["incident_direction_grid"] = $"{div} x {div} square grid of tilts out to 1.05 x the convergence semi-angle (the ReciPro STEM window's grid)", // 261219Cl 変更前
                // ["incident_direction_grid"] = coset != null ? $"lattice-aligned grid inside the probe cone, step {(coset.AngularStep * 1e3).ToString("0.####", inv)} mrad, {coset.IncidentCount} directions"
                //     : $"{div} x {div} square grid of tilts out to 1.05 x the convergence semi-angle (the ReciPro STEM window's grid)", // 261222Cl 変更前: 入射方向別でも、晶帯軸では逆格子にそろえた格子を使う
                ["incident_direction_grid"] = summary["incident_direction_grid"]!.DeepClone(), // 261222Cl 変更: 計算の記録から
                // ["stem_method"] = ..., // 261219Cl 変更前: 鍵の名前を要約・引数と同じ method に
                // 261221Ch 変更前
                // ["method"] = coset != null ? "shared_matrix" : "per_direction", ["method_requested"] = methodRequested, ["method_reason"] = r.MethodReason == "" ? null : r.MethodReason, // 261219Cl 追加
                // ["angular_step_mrad_used"] = coset != null ? coset.AngularStep * 1e3 : null, // 261219Cl 追加
                ["method"] = method, ["method_requested"] = methodRequested, ["method_reason"] = reason, // 261221Ch
                ["approximation"] = r.Approximation, ["angular_step_mrad_used"] = r.AngularStep * 1e3,
                ["matrices_solved"] = coset?.EigenCount, ["matrix_dimension_min"] = coset?.MatrixMin, ["matrix_dimension_max"] = coset?.MatrixMax, // 261219Cl 追加
                ["holz_layers"] = coset?.HolzLayers, ["elastic_limit_mrad"] = coset != null ? coset.ElasticMaxAngle * 1e3 : null, // 261219Cl 追加
                // ["defocus_nm"] = q.DefocusNm, ["cs_mm"] = q.CsMm, ["chromatic_delta_nm"] = 0, ["source_fwhm_nm"] = q.SourceFwhmNm, // 261218Cl 変更前
                ["defocus_nm"] = nums(q.Defocuses), ["cs_mm"] = q.CsMm, ["cc_mm"] = q.CcMm, ["energy_spread_ev_fwhm"] = q.EnergySpreadEv, ["chromatic_delta_nm"] = q.DeltaNm,
                ["source_fwhm_nm"] = q.SourceFwhmNm,
                ["static_lattice"] = q.StaticLattice, // 261218Cl 追加
                ["image_pixels"] = new JsonArray(n, n), ["pixel_nm"] = q.PixelNm,
                // ["tds_slice_nm"] = SliceNm, // 261219Cl 変更前
                // ["beams_requested"] = q.Beams, ["beams_used"] = b?.BeamCount,
                ["tds_slice_nm"] = coset != null ? null : SliceNm, // 261219Cl 変更 (codex2 a18 §C-5): 入射方向別の方法だけの条件
                // 261221Ch 変更前
                // ["beams_requested"] = coset != null ? null : q.Beams, ["beams_used"] = b?.BeamCount,
                ["beams_requested"] = b?.RequestedBeams, ["beams_used"] = b?.BeamCount, // 261221Ch
                ["thickness_nm"] = new JsonArray([.. q.Thicknesses.Select(x => (JsonNode)x)]),
                ["vacuum_fraction"] = vacuum, // 261218Cl 追加
                ["calculation"] = new JsonObject
                {
                    // ["method"] = "Bloch wave (BetheMethod.RunSTEM): elastic image plus thermal diffuse scattering (TDS) from the absorptive potential, integrated over the detector", // 261219Cl 変更前
                    ["method"] = coset != null ? "Scattering matrices shared by incident directions, propagated with FFTs (BetheMethod.RunSTEM, StemMethod.Coset): elastic image plus single thermal diffuse scattering (TDS), integrated over the detector"
                        : "Bloch wave (BetheMethod.RunSTEM): elastic image plus thermal diffuse scattering (TDS) from the absorptive potential, integrated over the detector",
                    ["threads"] = threads,
                    // ["holz_both_sides"] = holzBothSides, ["tds_kernel"] = tdsKernel == StemTdsKernel.Midpoint ? "midpoint" : "local", // 261211Cl 追加 (codex 査読 r_usability) // 261219Cl 変更前
                    // 261221Ch 変更前
                    // ["holz_both_sides"] = coset != null ? null : holzBothSides, ["tds_kernel"] = coset != null ? (coset.HasTds ? coset.TdsKernel.ToString().ToLowerInvariant() : null) : tdsKernel == StemTdsKernel.Midpoint ? "midpoint" : "local",
                    ["holz_both_sides"] = b?.HolzBothSides, ["tds_kernel"] = kernel, // 261221Ch
                    ["shared_matrix_detail"] = coset?.Detail, // 261219Cl 追加: 基底・格子・対称・収支の詳しい 1 行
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
                    // 261221Ch 変更前
                    // ["basis"] = coset?.DetailText ?? b?.DetailText, // 261219Cl 変更
                ["basis"] = r.BasisDetail, // 261221Ch
                    ["incident_directions_used"] = r.IncidentDirectionCount,
                    ["holz_layers_automatic"] = coset?.AutoHolzLayers, ["holz_layers_reason"] = string.IsNullOrEmpty(coset?.HolzReason) ? null : coset.HolzReason, // 261219Cl 追加 (codex2 a18 §C-2)
                    ["first_laue_zone"] = coset?.FirstLaueZone, // 261220Cl 追加 (codex2 a34 A-4): 下の 2 つの値は、この番号の帯の輪 (ふつうは 1)
                    ["first_significant_ring_mrad"] = coset != null ? finite(coset.FolzAngle * 1e3) : null, ["first_significant_ring_damping"] = coset != null ? finite(coset.FolzDamping) : null,
                    ["zone_axis_symmetry"] = coset != null ? $"{coset.SymmetryOrder} operations" : string.IsNullOrEmpty(r.SymmetryDetail) ? "not used" : r.SymmetryDetail,
                    ["path"] = r.PathDetail,
                    ["absorption_detail"] = string.IsNullOrEmpty(r.AbsorptionDetail) ? null : r.AbsorptionDetail,
                    // ["reference_quality"] = r.ReferenceQuality?.ToString(), // 261218Cl 変更前 (文字列)
                    ["reference_quality"] = quality(), // 261218Cl 変更: 数値の JSON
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
        return new McpJobs.Output(summary, artifacts, table, notes, manifest); // 261211Cl 変更
    }

    /// <summary>261219Cl 追加: 行列共有の方法が使えない理由の日本語 (英語は核の MethodReason)</summary>
    static string ObstacleJa(StemCosetObstacle o) => o switch
    {
        StemCosetObstacle.NoNativeLibrary => "ネイティブライブラリを使用できない",
        StemCosetObstacle.NonLocalAbsorption => "非局所吸収が設定されている",
        StemCosetObstacle.TiltedSurface => "試料表面が入射ビームに垂直でない",
        // StemCosetObstacle.AnisotropicDisplacement => "異方性原子変位パラメータに対応していない", // 261222Cl 変更前
        StemCosetObstacle.AnisotropicDisplacement => "異方性原子変位パラメータの成分が欠けているか、負の主値がある",
        StemCosetObstacle.NotZoneAxis => "入射方向が低指数の晶帯軸に平行でない",
        StemCosetObstacle.HolzOffGrid => "この晶帯軸では、高次ラウエ帯の反射に共通する入射方向の格子を設定できない",
        StemCosetObstacle.LowVoltage => "加速電圧が低すぎる",
        StemCosetObstacle.TooManyBeams => "1 つの行列に含まれる回折波の数が上限を超える",
        StemCosetObstacle.Memory => "空きメモリが不足している",
        _ => "入射方向別の計算に固有の設定が指定されている",
    };

    #region 図
    /// <summary>像を横に並べる (論理 幅 400、最大 4 列)。各像は自分の最小 (黒) 〜 最大 (白) に伸ばし、下に名前と値の範囲。1 枚目の下に目盛り。
    /// 261218Cl 変更 (codex2 a2 §D-3): commonRange なら全部の像を同じ濃淡 (全体の最小〜最大) で描く (コントラストの消えた焦点を強い模様に見せない)。下の値は各像の範囲</summary>
    // static byte[] DrawImages((double[] Image, string Label)[] panels, int n, double pixelNm, string title) // 261211Cl 変更前
    // internal static byte[] DrawImages((double[] Image, string Label)[] panels, int n, double pixelNm, string title, int maxCols = 4, float minTile = 0) // 261218Cl 変更前
    internal static byte[] DrawImages((double[] Image, string Label)[] panels, int n, double pixelNm, string title, int maxCols = 4, float minTile = 0, bool commonRange = false, string subtitle = null) // 261211Cl 変更: simulate_hrtem と共有 (厚さ × デフォーカスの格子は列の数を変える。minTile は像の最小の幅で、足りなければ図を広げる)。261218Cl: subtitle = 題の下の条件の行
    {
        // int count = panels.Length, cols = Math.Min(4, count), rows = (count + cols - 1) / cols; // 261211Cl 変更前
        int count = panels.Length, cols = Math.Min(maxCols, count), rows = (count + cols - 1) / cols;
        // const float W = 400, top = 24, pad = 6, caption = 20; // 261211Cl 変更前
        const float pad = 6, caption = 20;
        var lines2 = new[] { subtitle, commonRange && count > 1 ? "" : null }.Count(x => x != null); // 261218Cl 追加: 題の下の行の数 (副題・共通の濃淡)
        float top = 24 + 10 * lines2; // 261218Cl 変更 (旧 const 24)
        var W = Math.Max(400f, pad + cols * (minTile + pad));
        var tile = Math.Min(count == 1 ? 260f : 190f, (W - pad * (cols + 1)) / cols);
        var H = top + rows * (tile + caption + pad) + 6;
        var S = SaedCalculation.Scale;
        int bw = (int)(W * S), bh = (int)(H * S), ts = (int)(tile * S);
        var px32 = new int[bw * bh];
        Array.Fill(px32, unchecked((int)0xFFFFFFFF));
        var ranges = new (double Min, double Max)[count];
        for (int i = 0; i < count; i++) ranges[i] = (panels[i].Image.Min(), panels[i].Image.Max()); // 261218Cl 変更: 先に全部の範囲を
        var (allMin, allMax) = (ranges.Min(x => x.Min), ranges.Max(x => x.Max)); // 261218Cl 追加
        for (int i = 0; i < count; i++)
        {
            var img = panels[i].Image;
            // var (mn, mx) = (img.Min(), img.Max()); // 261218Cl 変更前
            // ranges[i] = (mn, mx);
            var (mn, mx) = commonRange ? (allMin, allMax) : ranges[i];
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
        float y2 = 19; // 261218Cl 追加: 副題と共通の濃淡の範囲を 1 行ずつ
        if (subtitle != null) { g.DrawString(subtitle, fontSmall, ink2, 8, y2); y2 += 10; }
        if (commonRange && count > 1) g.DrawString($"one scale for all panels: {allMin.ToString("G4", inv)} (black) – {allMax.ToString("G4", inv)} (white)", fontSmall, ink2, 8, y2);
        for (int i = 0; i < count; i++)
        {
            float ox = pad + i % cols * (tile + pad), oy = top + i / cols * (tile + caption + pad);
            g.DrawString(panels[i].Label, fontSmall, ink, ox, oy + tile + 1);
            g.DrawString($"{ranges[i].Min.ToString("G4", inv)}–{ranges[i].Max.ToString("G4", inv)}", fontSmall, ink2, ox, oy + tile + 9); // 261212Cl 変更
        }
        // 目盛り (1 枚目の左下、白地の線の上に黒)
        var fieldNm = n * pixelNm;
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
