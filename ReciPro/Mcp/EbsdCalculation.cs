using System.Collections.Generic;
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

/// <summary>261220Cl 追加: simulate_ebsd (動力学的 EBSD パターン)。計算は <see cref="EbsdSimulation"/> (モンテカルロ → マスターパターン → 検出器への投影)、
/// 既定は EBSD の画面の起動時の値と同じ (261223Cl: 電子の数と分割数だけは、速さのために画面より小さい)。マスターパターンは方位に依存しないので、1 つの仕事で方位を 12 個まで描ける</summary>
internal static class EbsdCalculation
{
    const double DefaultVoltageKv = 20, DefaultSampleTiltDeg = -70;
    const int DefaultBeams = 32, DefaultGrid = 256, DefaultElectrons = 2_000_000, MaxOrientations = 12, MinPixels = 32, MaxPixels = 1024;

    public static readonly McpToolEntry SimulateEbsdTool = new(
        McpTools.MakeTool("simulate_ebsd", "Simulate EBSD",
            "Start a dynamical EBSD pattern calculation (backscattered Kikuchi pattern in an SEM) for a crystal_id from resolve_crystal: a Monte Carlo calculation of the backscattered electrons, " +
            "a Bloch-wave master pattern for their energies and depths, and its projection onto the detector - the same calculation steps as ReciPro's EBSD window. " +
            "The master pattern does not depend on the orientation, so give all orientations of interest (up to 12) in one job; each extra one costs little. " +
            "Each orientation is a surface plane and the direction in it that points down the tilted slope, or a rotation matrix. " +
            "Returns a job_id at once: call job_status, which waits for the end, then job_result (typically a minute or a few; longer for large cells). " +
            "Results: each pattern as it is and with the smooth background subtracted (which shows the bands more clearly, like a processed camera image; one figure for all orientations when there are several, the single figures by artifact_id), " +
            "the zone axes in the pattern with their pixel positions, the pattern center, and every pattern without background subtraction as a NumPy array (patterns.npy). " +
            "Intensities are in arbitrary units, without simulated camera noise or phosphor blur. Defaults the server fills in are reported in notes[]; pass them on to the user.",
            """
            {
              "type": "object",
              "properties": {
                "crystal_id": { "type": "string", "minLength": 1, "maxLength": 160 },
                "orientations": {
                  "type": "array", "minItems": 1, "maxItems": 12,
                  "description": "Crystal orientations. Omitted: the plane (001) parallel to the surface.",
                  "items": {
                    "oneOf": [
                      { "type": "object",
                        "properties": {
                          "surface_hkl": { "type": "array", "items": { "type": "integer", "minimum": -99, "maximum": 99 }, "minItems": 3, "maxItems": 4,
                                           "description": "Plane (hkl), or (hkil) with i = -(h+k) for hexagonal axes, parallel to the specimen surface; its normal points out of the specimen." },
                          "down_tilt_uvw": { "type": "array", "items": { "type": "integer", "minimum": -99, "maximum": 99 }, "minItems": 3, "maxItems": 4,
                                             "description": "Direction [uvw], or [UVTW] with U+V+T = 0 for hexagonal axes, in the surface (hu+kv+lw=0): the Y axis of the specimen frame, which points down the slope of the tilted specimen. Omitted: the shortest [uvw] in the surface (among equally short ones, the simplest indices); give it whenever the rotation about the surface normal matters." }
                        },
                        "required": ["surface_hkl"], "additionalProperties": false },
                      { "type": "object",
                        "properties": {
                          "rotation_row_major": { "type": "array", "items": { "type": "number", "minimum": -1.001, "maximum": 1.001 }, "minItems": 9, "maxItems": 9,
                                                  "description": "Rotation from the crystal's Cartesian frame (c along Z, b in the YZ plane) to the specimen frame (Z = outward surface normal, Y = down the slope, X = Y x Z = tilt axis), as returned by this tool. Not the rotation of simulate_saed, whose Z points to the viewer." }
                        },
                        "required": ["rotation_row_major"], "additionalProperties": false }
                    ]
                  }
                },
                "voltage_kv": { "type": "number", "minimum": 5, "maximum": 30, "default": 20 },
                "sample_tilt_deg": { "type": "number", "minimum": -80, "maximum": 0, "default": -70, "description": "Specimen tilt with the sign of ReciPro's EBSD window: a usual 70 degree tilt towards the detector is -70 (tilt_deg 70 in electron_trajectory)." },
                "detector": {
                  "type": "object",
                  "description": "Detector geometry as in ReciPro's EBSD window. The origin is the beam spot on the specimen; z runs along the electron beam (positive = beyond the specimen) and the tilted surface faces negative y.",
                  "properties": {
                    "tilt_deg": { "type": "number", "minimum": 0, "maximum": 180, "default": 90, "description": "Angle of the detector plane from the horizontal: 90 is vertical (parallel to the beam), less than 90 if the screen faces slightly upward." },
                    "x_mm": { "type": "number", "minimum": -1000, "maximum": 1000, "default": 0, "description": "Detector center." },
                    "y_mm": { "type": "number", "minimum": -1000, "maximum": 1000, "default": -35 },
                    "z_mm": { "type": "number", "minimum": -1000, "maximum": 1000, "default": 30 },
                    "pixel_mm": { "type": "number", "exclusiveMinimum": 0, "maximum": 10, "default": 0.1 },
                    "width_px": { "type": "integer", "minimum": 32, "maximum": 1024, "default": 400 },
                    "height_px": { "type": "integer", "minimum": 32, "maximum": 1024, "default": 400 },
                    "flip_left_right": { "type": "boolean", "default": false, "description": "false: seen from the detector towards the specimen. true: mirrored horizontally. Positions of the pattern center and of zone axes follow the image." }
                  },
                  "additionalProperties": false
                },
                "beams": { "type": "integer", "minimum": 16, "maximum": 128, "default": 32, "description": "Number of Bloch waves (beams) for each direction of the master pattern." },
                "master_grid": { "type": "integer", "enum": [128, 256, 384, 512], "default": 256, "description": "Points along one side of the master pattern. 128 is quick and blurred; 384 (the default of ReciPro's window) shows finer lines; its master pattern takes about twice the time of 256, and that of 512 three to four times." },
                "incident_electrons": { "type": "integer", "minimum": 100000, "maximum": 20000000, "default": 2000000, "description": "Electrons of the Monte Carlo calculation; they set the smooth weights of energy, depth and direction, not the counts in the pattern. In our tests at 20 kV the default differed from 10000000 by about 0.5 % rms in the pattern without background subtraction, mostly in the smooth brightness; increase it to check (ReciPro's window uses 5000000)." },
                "labels": { "type": "boolean", "default": true, "description": "Mark zone axes and the pattern center in the figures." }
              },
              "required": ["crystal_id"],
              "additionalProperties": false
            }
            """, readOnly: false, idempotent: false),
        // (args, ct) => ValueTask.FromResult(Start(args)), 変更前
        (args, ct) => ValueTask.FromResult(Start(args, ct)), // 261220Ch
        ["crystal_id", "orientations", "voltage_kv", "sample_tilt_deg", "detector", "beams", "master_grid", "incident_electrons", "labels"]);

    /// <summary>方位 1 つ。面と方向で渡されたときは Surface・DownTilt (3 指数)、行列で渡されたときは null</summary>
    sealed record Orientation(Matrix3D Rotation, (int H, int K, int L)? Surface, (int U, int V, int W)? DownTilt);

    sealed record Request(ResolvedCrystal Crystal, Orientation[] Orientations, EbsdSimulationConditions Conditions, double SampleTiltDeg, double DetectorTiltDeg, double ShadowedFraction, bool Hex, bool Labels, JsonObject RawArguments);

    internal static McpToolException Bad(string field, string message, string suggestion = null) => new(new McpError("INVALID_ARGUMENT", message, field, Suggestion: suggestion));

    /// <summary>入力を確かめ、既定を補って、仕事を始める</summary>
    // static ModelContextProtocol.Protocol.CallToolResult Start(McpArgs args) 変更前
    static ModelContextProtocol.Protocol.CallToolResult Start(McpArgs args, CancellationToken requestToken = default) // 261220Ch
    {
        var resolved = CrystalCatalog.Get(args.String("crystal_id", 1, 160, required: true));
        var crystal = resolved.CreateCrystal();
        var hex = CrystalGeometry.IsHexagonalAxes(crystal);

        var notes = AdpNotes(resolved, crystal); // 270101Cl 変更: 同上
        var defaults = new List<(string En, string Ja)>();
        void addDefault(string en, string ja) { if (!defaults.Contains((en, ja))) defaults.Add((en, ja)); } // 方位ごとに同じ既定が続くので 1 回だけ
        var orientations = ReadOrientations(args, crystal, hex, hex && resolved.Origin == "public", addDefault); // 私有の結晶では、六方の軸であることを既定の注記に出さない
        var c = ReadConditions(args, crystal, addDefault, notes); // 270101Cl 変更: fit_ebsd_orientation と共用するので、関数へ移した
        if (args.Has("labels") && args.Raw("labels").ValueKind is not (JsonValueKind.True or JsonValueKind.False)) throw Bad("/labels", "labels is true or false.");
        var labels = !args.Has("labels") || args.Raw("labels").ValueKind == JsonValueKind.True;

        if (defaults.Count > 0)
            notes.Add(new McpNote("DEFAULT_APPLIED", "Defaults used: " + string.Join(", ", defaults.Select(d => d.En)) + ".",
                "次の項目には既定値を使用しました: " + string.Join("、", defaults.Select(d => d.Ja)) + "。"));

        var request = new Request(resolved, orientations, c.Conditions, c.SampleTiltDeg, c.DetectorTiltDeg, c.ShadowedFraction, hex, labels, args.ToJson());
        // var job = McpJobs.Start("simulate_ebsd", resolved, (job, ct) => Run(request, notes, job, ct), request.RawArguments); 変更前
        var job = McpJobs.Start("simulate_ebsd", resolved, (job, ct) => Run(request, notes, job, ct), request.RawArguments, requestToken: requestToken); // 261220Ch
        return McpJobs.Started(job, new JsonObject { ["job_id"] = job.Id, ["state"] = job.State, ["orientation_count"] = orientations.Length },
            $"Started job {job.Id} (EBSD, {orientations.Length} orientation(s)). Call job_status, which waits for the end, then job_result.");
    }

    /// <summary>270101Cl 追加 (Start から移した): 結晶の注記</summary>
    internal static List<McpNote> AdpNotes(ResolvedCrystal resolved, Crystal crystal)
    {
        // 原子変位の無い席は、計算の中で B = 0.5 Å² にする (EBSD の画面と同じ)。「B = 0 で計算する」という結晶の注記は EBSD では正しくないので差し替える
        var notes = new List<McpNote>(resolved.Notes.Where(n => n.Code is not ("ADP_MISSING" or "ADP_PARTIAL")));
        var (missing, sites) = (crystal.Atoms.Count(a => DiffuseScatteringFactor.IsMissing(a.Dsf)), crystal.Atoms.Length); // 計算の中の補い方 (Crystal.FillMissingB) と同じ判定
        if (missing > 0)
            notes.Add(new McpNote("EBSD_ADP_ASSUMED",
                $"{(missing == sites ? "None" : $"{missing}")} of the {sites} atom sites {(missing == sites ? "has" : "have no")} atomic displacement parameters (Debye–Waller factors); an isotropic B = 0.5 Å² is assumed {(missing == sites ? "for all of them" : "for these")}, as in ReciPro's EBSD window. It affects the contrast of the bands.",
                $"原子サイト {sites} 個のうち {missing} 個には有効な原子変位パラメータがありません。EBSD シミュレータと同様に、該当するサイトには等方性の B = 0.5 Å² を仮定します。菊池バンドのコントラストに影響することがあります。"));
        return notes;
    }

    /// <summary>270101Cl 追加 (Start から移した): 電圧・試料の傾斜・検出器・マスターパターンの条件を読み、試料の陰とメモリを確かめる</summary>
    /// <param name="image">実測の像の大きさ (fit_ebsd_orientation)。null なら検出器の画素の数も引数から</param>
    internal static (EbsdSimulationConditions Conditions, double SampleTiltDeg, double DetectorTiltDeg, double ShadowedFraction) ReadConditions(
        McpArgs args, Crystal crystal, Action<string, string> addDefault, List<McpNote> notes, (int Width, int Height)? image = null, int defaultGrid = DefaultGrid)
    {
        double number(string name, double min, double max, double def, string en, string ja)
        {
            if (args.Has(name)) return args.Number(name, min, max, def);
            addDefault(en, ja);
            return def;
        }
        var voltage = number("voltage_kv", 5, 30, DefaultVoltageKv, $"accelerating voltage {DefaultVoltageKv} kV", $"加速電圧 {DefaultVoltageKv} kV");
        if (args.Has("sample_tilt_deg") && args.Raw("sample_tilt_deg") is { ValueKind: JsonValueKind.Number } st && st.GetDouble() > 0)
            throw Bad("/sample_tilt_deg", "sample_tilt_deg is negative or 0: it has the sign of ReciPro's EBSD window.", "For the usual 70 degree tilt towards the detector, use -70.");
        var sampleTilt = number("sample_tilt_deg", -80, 0, DefaultSampleTiltDeg, $"sample tilt {DefaultSampleTiltDeg}°", $"試料傾斜角 {DefaultSampleTiltDeg}°");
        var (detector, detectorTilt) = ReadDetector(args, sampleTilt, addDefault, image);
        var beams = args.Int("beams", 16, 128, -1);
        if (beams < 0) { beams = DefaultBeams; addDefault($"{DefaultBeams} beams (Bloch waves)", $"回折波の数 {DefaultBeams}"); }
        var grid = args.Int("master_grid", 128, 512, -1);
        if (grid < 0) { grid = defaultGrid; addDefault($"master pattern of {defaultGrid} x {defaultGrid} points", $"マスターパターン {defaultGrid} × {defaultGrid} 点"); }
        // if (grid is not (128 or 256 or 512)) throw new McpToolException(new McpError("INVALID_ARGUMENT", "Argument 'master_grid' is invalid.", "/master_grid", Expected: "128, 256 or 512")); // 261223Cl 変更前
        if (grid is not (128 or 256 or 384 or 512)) throw new McpToolException(new McpError("INVALID_ARGUMENT", "Argument 'master_grid' is invalid.", "/master_grid", Expected: "128, 256, 384 or 512")); // 261223Cl 変更: 画面の既定の 384 も選べる
        var electrons = args.Int("incident_electrons", 100_000, 20_000_000, -1);
        if (electrons < 0) { electrons = DefaultElectrons; addDefault($"{DefaultElectrons / 1_000_000} million incident electrons (Monte Carlo)", $"モンテカルロ計算の入射電子数 {DefaultElectrons / 10_000} 万個"); }

        // 試料の陰に入らない画素があること
        int shadowed = ShadowedPixels(detector), pixels = detector.WidthPx * detector.HeightPx; // 270102Cl 変更: 数え方はマクロ (EBSD.SimulatePattern) と共通
        if (shadowed == pixels)
            throw Bad("/detector", "The whole detector lies below the plane of the specimen surface, so no backscattered electron can reach it.", "Use a steeper sample tilt (such as -70) or move the detector; ReciPro's defaults are y -35 and z 30 mm.");
        if (shadowed > 0)
            notes.Add(new McpNote("SPECIMEN_SHADOW", $"{100.0 * shadowed / pixels:0.#} % of the detector pixels lie below the plane of the specimen surface and receive no electrons (black in the figure).",
                $"検出器のピクセルの {100.0 * shadowed / pixels:0.#} % は試料表面の延長面より下にあるため、電子が到達しません (図では黒で表示します)。"));

        // メモリの見積もり: マスターパターンは 格子² × 2 半球 × エネルギー 16 × 深さ 40、1 点あたり計算の途中の 16 バイト + 結果の 4 バイト // 261223Cl 変更前 (2 行)
        // var bytes = (long)grid * grid * 2 * 16 * 40 * 20;
        // 261223Cl 変更: 強度を float の平面へ直接書くようになったので、結果の平面・1 エネルギー分の作業領域・前計算の塊で見積もる (エネルギー 16 × 深さ 40)
        var bytes = EBSD.EstimateBuildMemory(crystal, beams, grid, 16, 40, new EbsdSimulationConditions().IncludeTDSBackground);
        var available = GC.GetGCMemoryInfo().TotalAvailableMemoryBytes;
        // 261220Cl 追加 (codex2 a43 #5): モンテカルロ計算の後方散乱電子の記録。
        // 集めている間は、伸ばしながら使うリスト (最大で中身の 2 倍) と最後の 1 本の配列で 3 倍、マスターパターンの計算中は配列と、分布の計算に使う写し (64 バイト)
        // var records = (long)(0.7 * electrons); // 261223Cl 変更前: 「後方散乱の割合は重い元素・大きな傾斜でも 0.7 を超えない」としていたが、Au・30 kV・−70° で 71.5 % あった
        var records = (long)electrons; // 261223Cl 変更: 上限として、入射電子の数をそのまま使う
        int record = System.Runtime.CompilerServices.Unsafe.SizeOf<EbsdBackscatteredElectron>();
        var monteCarlo = 3 * records * record;
        // if (monteCarlo > 0.7 * available || records * (record + 64L) + bytes > 0.7 * available && bytes <= 0.7 * available) // 261223Cl 変更前
        var total = Math.Max(monteCarlo, records * (record + 64L) + bytes); // 261223Cl 変更: 案内する引数は、多くを占める方にする
        if (total > 0.7 * available && (monteCarlo > 0.7 * available || records * (record + 64L) > bytes))
            throw new McpToolException(new McpError("TOO_LARGE", $"Up to about {total / (1 << 20):#,0} MiB of memory is needed for {electrons:#,0} incident electrons and a {grid} x {grid} master pattern; this computer has {available / (1 << 20):#,0} MiB.",
                "/incident_electrons", Suggestion: $"Use fewer incident_electrons (default {DefaultElectrons:#,0})."));
        // if (bytes > 0.7 * available) // 261223Cl 変更前
        if (total > 0.7 * available) // 261223Cl 変更
            throw new McpToolException(new McpError("TOO_LARGE", $"Up to about {total / (1 << 20):#,0} MiB of memory is needed for a {grid} x {grid} master pattern; this computer has {available / (1 << 20):#,0} MiB.",
                // "/master_grid", Suggestion: "Use master_grid 128 or 256.")); // 261223Cl 変更前
                "/master_grid", Suggestion: grid > 128 ? "Use a smaller master_grid." : "Use fewer beams.")); // 261223Cl 変更
        return (new EbsdSimulationConditions { Detector = detector, VoltageKeV = voltage, Beams = beams, GridSize = grid, IncidentElectrons = electrons }, sampleTilt, detectorTilt, (double)shadowed / pixels);
    }

    /// <summary>270102Cl 追加 (ReadConditions から移した): 試料の表面の延長面より下にあって、電子の届かない画素の数</summary>
    internal static int ShadowedPixels(EbsdDetectorGeometry detector)
    {
        int shadowed = 0;
        for (int row = 0; row < detector.HeightPx; row++)
            for (int col = 0; col < detector.WidthPx; col++)
                if (-detector.PixelToSampleDirection(col, row).Z <= 0) shadowed++; // 試料から画素へ向かう向きが、表面より下
        return shadowed;
    }

    static Orientation[] ReadOrientations(McpArgs args, Crystal crystal, bool hex, bool fourIndexNote, Action<string, string> addDefault)
    {
        Orientation fromSurface((int H, int K, int L) surface, (int U, int V, int W)? down, string field)
        {
            if (down == null) // 面の中の最も短い格子の方向
            {
                down = CrystalOrientation.ShortestInPlane(crystal, surface);
                addDefault("the shortest [uvw] in the surface points down the slope", "傾斜した試料表面を下る方向は、表面内で最も短い格子ベクトル [uvw] の方向");
            }
            else if ((long)surface.H * down.Value.U + (long)surface.K * down.Value.V + (long)surface.L * down.Value.W != 0)
                throw Bad(field + "/down_tilt_uvw", "down_tilt_uvw does not lie in the surface plane (hu + kv + lw must be 0).", "Omit it to use the shortest [uvw] in the surface.");
            return new(CrystalOrientation.FromSurface(crystal, surface, down.Value), surface, down);
        }

        if (!args.Has("orientations"))
        {
            addDefault(fourIndexNote ? "the plane (0001) parallel to the surface" : "the plane (001) parallel to the surface", fourIndexNote ? "試料表面に平行な結晶面 (0001)" : "試料表面に平行な結晶面 (001)");
            return [fromSurface((0, 0, 1), null, "/orientations/0")];
        }
        var raw = args.Raw("orientations");
        if (raw.ValueKind != JsonValueKind.Array || raw.GetArrayLength() is < 1 or > MaxOrientations)
            throw Bad("/orientations", $"orientations is an array of 1 to {MaxOrientations} objects.");
        var list = new List<Orientation>();
        foreach (var o in raw.EnumerateArray())
        {
            var field = $"/orientations/{list.Count}";
            if (o.ValueKind != JsonValueKind.Object) throw Bad(field, "Each orientation is an object with surface_hkl (and down_tilt_uvw), or with rotation_row_major.");
            foreach (var p in o.EnumerateObject())
                if (p.Name is not ("surface_hkl" or "down_tilt_uvw" or "rotation_row_major"))
                    throw new McpToolException(new McpError("UNKNOWN_ARGUMENT", $"Unknown argument '{p.Name}'.", $"{field}/{p.Name}", Expected: "surface_hkl, down_tilt_uvw or rotation_row_major"));
            bool surface = o.TryGetProperty("surface_hkl", out var s), down = o.TryGetProperty("down_tilt_uvw", out var d), matrix = o.TryGetProperty("rotation_row_major", out var m);
            if (surface == matrix || down && matrix) throw Bad(field, "Give either surface_hkl (with an optional down_tilt_uvw) or rotation_row_major.");
            list.Add(surface ? fromSurface(StereonetTool.Index(s, field + "/surface_hkl", true, hex), down ? StereonetTool.Index(d, field + "/down_tilt_uvw", false, hex) : null, field)
                : new(ReadRotation(m, field + "/rotation_row_major"), null, null));
        }
        return [.. list];
    }

    /// <summary>回転行列 (行優先 9 個) を読む。丸めた値も受けるので、直交のずれ 1e-3 まで許し、直交に直したものを使う</summary>
    static Matrix3D ReadRotation(JsonElement x, string field)
    {
        if (x.ValueKind != JsonValueKind.Array || x.GetArrayLength() != 9) throw Bad(field, "rotation_row_major has 9 numbers (row by row).");
        var r = x.EnumerateArray().Select((v, i) => McpArgs.NumberOf(v, $"{field[1..]}/{i}", -1.001, 1.001)).ToArray();
        Vector3DBase rx = new(r[0], r[1], r[2]), ry = new(r[3], r[4], r[5]), rz = new(r[6], r[7], r[8]);
        const double tol = 1e-3;
        if (Math.Abs(rx.Length - 1) > tol || Math.Abs(ry.Length - 1) > tol || Math.Abs(rz.Length - 1) > tol ||
            Math.Abs(rx * ry) > tol || Math.Abs(ry * rz) > tol || Math.Abs(rz * rx) > tol)
            throw Bad(field, "rotation_row_major is not a rotation matrix (its rows must be unit vectors at right angles, within 0.001).", "Give at least four decimals, or use surface_hkl and down_tilt_uvw.");
        if (Vector3DBase.VectorProduct(rx, ry) * rz < 0) throw Bad(field, "rotation_row_major is a reflection (determinant -1), not a rotation.");
        rz.NormarizeThis();
        ry -= (ry * rz) * rz; ry.NormarizeThis();
        rx = Vector3DBase.VectorProduct(ry, rz);
        return new Matrix3D(rx.X, ry.X, rz.X, rx.Y, ry.Y, rz.Y, rx.Z, ry.Z, rz.Z); // 引数は列の順
    }

    // static (EbsdDetectorGeometry Geometry, double TiltDeg) ReadDetector(McpArgs args, double sampleTiltDeg, Action<string, string> addDefault) // 270101Cl 旧シグネチャ
    /// <param name="image">270101Cl 追加: 実測の像の大きさ。渡すと画素の数は引数で受けず、検出器の位置を必ず求める (中心の座標か、パターン中心で)</param>
    static (EbsdDetectorGeometry Geometry, double TiltDeg) ReadDetector(McpArgs args, double sampleTiltDeg, Action<string, string> addDefault, (int Width, int Height)? image = null)
    {
        var o = args.Has("detector") ? args.Raw("detector") : default;
        if (o.ValueKind is not (JsonValueKind.Undefined or JsonValueKind.Object)) throw Bad("/detector", "detector is an object.");
        // string[] names = ["tilt_deg", "x_mm", "y_mm", "z_mm", "pixel_mm", "width_px", "height_px", "flip_left_right"]; // 270101Cl 変更前
        string[] names = image == null ? ["tilt_deg", "x_mm", "y_mm", "z_mm", "pixel_mm", "width_px", "height_px", "flip_left_right"]
            : ["tilt_deg", "x_mm", "y_mm", "z_mm", "pattern_center", "pixel_mm", "flip_left_right"]; // 270101Cl 変更
        if (o.ValueKind == JsonValueKind.Object)
            foreach (var p in o.EnumerateObject())
                if (!names.Contains(p.Name)) throw new McpToolException(new McpError("UNKNOWN_ARGUMENT", $"Unknown argument '{p.Name}'.", "/detector/" + p.Name, Expected: "one of: " + string.Join(", ", names)));
        var used = new List<string>();
        double number(string name, double min, double max, double def, bool positive = false)
        {
            if (o.ValueKind == JsonValueKind.Object && o.TryGetProperty(name, out var v)) return McpArgs.NumberOf(v, "detector/" + name, min, max, positive);
            used.Add(FormattableString.Invariant($"{name} {def}"));
            return def;
        }
        int pixels(string name)
        {
            var v = number(name, MinPixels, MaxPixels, 400);
            return v == Math.Floor(v) ? (int)v : throw Bad("/detector/" + name, $"{name} is an integer from {MinPixels} to {MaxPixels}.");
        }
        // 270101Cl 追加: 実測の像では、検出器の位置と画素の大きさを既定値で補わない (違う位置で計算すると、違う方位が合う)
        var center = default(JsonElement);
        if (image != null)
        {
            bool has(string name) => o.ValueKind == JsonValueKind.Object && o.TryGetProperty(name, out _);
            var position = new[] { "x_mm", "y_mm", "z_mm" }.Count(has);
            if (has("pattern_center")) center = o.GetProperty("pattern_center");
            if (!has("pixel_mm") || (has("pattern_center") ? position != 0 : position != 3))
                throw Bad("/detector", "For a measured pattern, detector needs pixel_mm and the position: either x_mm, y_mm and z_mm, or pattern_center.", "Ask the user for the pattern center and the detector distance (from the EBSD software), or for the values in ReciPro's EBSD window.");
            if (has("pattern_center") && center.ValueKind != JsonValueKind.Object) throw Bad("/detector/pattern_center", "pattern_center is an object with x_fraction, y_fraction and distance_mm.");
        }
        double tilt = number("tilt_deg", 0, 180, 90), x, y, z, pixel;
        int width, height;
        if (center.ValueKind == JsonValueKind.Object)
        {
            string[] parts = ["x_fraction", "y_fraction", "distance_mm"];
            foreach (var p in center.EnumerateObject())
                if (!parts.Contains(p.Name)) throw new McpToolException(new McpError("UNKNOWN_ARGUMENT", $"Unknown argument '{p.Name}'.", "/detector/pattern_center/" + p.Name, Expected: "x_fraction, y_fraction and distance_mm"));
            double part(string name, double min, double max, bool positive = false) => center.TryGetProperty(name, out var v) ? McpArgs.NumberOf(v, "detector/pattern_center/" + name, min, max, positive)
                : throw Bad("/detector/pattern_center/" + name, "pattern_center needs x_fraction, y_fraction and distance_mm.");
            pixel = number("pixel_mm", 0, 10, 0.1, positive: true);
            (width, height) = image!.Value;
            (x, y, z) = EbsdMeasuredPattern.DetectorCenter(part("x_fraction", -5, 6), part("y_fraction", -5, 6), part("distance_mm", 0, 1000, positive: true), pixel, width, height, tilt,
                o.TryGetProperty("flip_left_right", out var mirrored) && mirrored.ValueKind == JsonValueKind.True); // 270101Cl 変更: 換算の式は EbsdMeasuredPattern へ移した (マクロと共用)
        }
        else
        {
            x = number("x_mm", -1000, 1000, 0); y = number("y_mm", -1000, 1000, -35); z = number("z_mm", -1000, 1000, 30); pixel = number("pixel_mm", 0, 10, 0.1, positive: true);
            (width, height) = image ?? (pixels("width_px"), pixels("height_px"));
        }
        var flip = false;
        if (o.ValueKind == JsonValueKind.Object && o.TryGetProperty("flip_left_right", out var f))
            flip = f.ValueKind is JsonValueKind.True or JsonValueKind.False ? f.GetBoolean() : throw Bad("/detector/flip_left_right", "flip_left_right is true or false.");
        else if (image != null) used.Add("flip_left_right false"); // 270101Cl 追加: 実測の像では、反転の取り違えが方位の誤りになるので知らせる
        if (Math.Abs(y * Math.Sin(tilt * Math.PI / 180) - z * Math.Cos(tilt * Math.PI / 180)) < pixel) // ビームの当たる点から検出器の面までの距離
            throw Bad("/detector", "The detector plane passes through the beam spot on the specimen.", "Check tilt_deg, y_mm and z_mm; ReciPro's defaults are tilt 90, y -35, z 30.");
        if (used.Count > 0) addDefault("detector " + string.Join(", ", used), "検出器 " + string.Join("、", used));
        return (new(tilt * Math.PI / 180, x, y, z, pixel, width, height, flip ? 1 : -1, sampleTiltDeg * Math.PI / 180), tilt);
    }

    /// <summary>計算の本体 (仕事の糸で動く)</summary>
    static McpJobs.Output Run(Request q, List<McpNote> notes, McpJob job, CancellationToken ct)
    {
        var started = DateTime.UtcNow;
        var sw = System.Diagnostics.Stopwatch.StartNew();
        var crystal = q.Crystal.CreateCrystal();
        var threads = McpJobs.ThreadCap;
        EbsdSimulation sim;
        try
        {
            sim = EbsdSimulation.Run(crystal, q.Conditions, threads, (stage, percent) => job.Progress(stage == "Monte Carlo" ? "backscattered electrons (Monte Carlo)" : "master pattern", percent, 100), "ReciPro MCP " + Version.VersionAndDate, ct);
        }
        catch (InvalidOperationException e) when (e.Message.StartsWith("No backscattered", StringComparison.Ordinal))
        {
            throw new McpToolException(new McpError("NO_BACKSCATTERING", e.Message));
        }
        var d = sim.Conditions.Detector;
        int n = q.Orientations.Length, w = d.WidthPx, h = d.HeightPx;
        var cube = new float[(long)n * w * h];
        var flat = new float[cube.Length]; // 図だけに使う
        var flattenFwhm = 0.25 * Math.Max(w, h); // 画面の既定 (400 画素に 100 画素) と同じ割合
        var axes = new List<((int U, int V, int W) Index, double Col, double Row)>[n];
        var ranges = new (double Min, double Max)[n];
        for (int i = 0; i < n; i++)
        {
            ct.ThrowIfCancellationRequested();
            job.Progress("patterns", i, n);
            var v = sim.Pattern(q.Orientations[i].Rotation);
            if (v.Any(x => !double.IsFinite(x))) throw new McpToolException(new McpError("NUMERIC_FAILURE", "EBSD: some pattern values are not finite."));
            ranges[i] = (v.Min(), v.Max());
            for (int k = 0; k < v.Length; k++) cube[(long)i * w * h + k] = (float)v[k];
            var f = sim.Pattern(q.Orientations[i].Rotation, flattenFwhm);
            for (int k = 0; k < f.Length; k++) flat[(long)i * w * h + k] = v[k] > 0 ? (float)f[k] : float.NaN; // 電子の届かない画素は黒
            axes[i] = EbsdSimulation.ZoneAxes(crystal, q.Orientations[i].Rotation, d);
        }
        job.Progress("writing results", 0, 1);

        // 文字
        var inv = CultureInfo.InvariantCulture;
        string plane((int H, int K, int L) p) => q.Hex ? CrystalGeometry.PlaneTo4(p) is var (a, b, c, e) ? $"({a} {b} {c} {e})" : "" : $"({p.H} {p.K} {p.L})";
        string axis((int U, int V, int W) p) => q.Hex ? CrystalGeometry.AxisTo4(p) is var (a, b, c, e) ? $"[{a} {b} {c} {e}]" : "" : $"[{p.U} {p.V} {p.W}]";
        string caption(Orientation o) => o.Surface is { } s ? $"{plane(s)} on the surface, {axis(o.DownTilt!.Value)} down" : "given rotation";
        string tile(int i) => q.Orientations[i] is { Surface: { } s } o ? $"{plane(s)}, {axis(o.DownTilt!.Value)} ↓" : "given rotation"; // 並べた図の短い見出し
        var name = q.Crystal.Record.name?.Trim();
        var title = string.Create(inv, $"{name}  {sim.Conditions.VoltageKeV:0.###} kV  sample tilt {q.SampleTiltDeg:0.###}°");
        var (pcCol, pcRow, dd) = d.GetPatternCenter();

        // 成果物
        var dir = job.Directory;
        var artifacts = new List<McpArtifact>();
        const string figureText = "linear gray scale from the 0.5th to the 99.5th percentile of the pixels that receive electrons";
        foreach (var (data, suffix, what) in new[] { (Array.ConvertAll(cube, x => x == 0 ? float.NaN : x), "", "EBSD pattern as calculated"), (flat, "_flattened", string.Create(inv, $"EBSD pattern after subtracting the smooth background (blur FWHM {flattenFwhm:0.#} px, as Flatten background in ReciPro's window)")) })
        {
            if (n > 1)
                artifacts.Add(ResultStore.Write(dir, "overview" + suffix, "figure", "image/png", $"overview{suffix}.png", DrawOverview(data, n, w, h, title + (suffix == "" ? "" : "  background subtracted"), tile),
                    new JsonObject { ["description"] = $"{what}: all orientations in their order, each with its own {figureText}." }));
            for (int i = 0; i < n; i++)
            {
                var meta = new JsonObject { ["orientation"] = i + 1, ["description"] = $"{what}, {figureText}" + (q.Labels ? "; circles: zone axes, cross: pattern center." : ".") };
                if (n > 1) meta[McpJobs.OnRequest] = true; // 既定では全方位を並べた図だけを返す
                var id = (n == 1 ? "pattern" : $"pattern_{i + 1}") + suffix;
                artifacts.Add(ResultStore.Write(dir, id, "figure", "image/png", id + ".png", DrawPattern(data.AsSpan(i * w * h, w * h), w, h, d, axes[i], axis, q.Labels, title, caption(q.Orientations[i]) + (suffix == "" ? "" : "; background subtracted")), meta));
            }
        }
        artifacts.Add(ResultStore.WriteNpy(dir, "patterns", "data", "patterns.npy", cube, [n, h, w], new JsonObject
        {
            ["shape"] = new JsonArray(n, h, w), ["dtype"] = "float32",
            ["description"] = "Pattern intensity [orientation][row][column] in arbitrary units (common to all orientations); row 0 is the top, column 0 the left of the figure.",
        }));
        var table = new McpTable([("orientation", "integer", ""), ("u", "integer", ""), ("v", "integer", ""), ("w", "integer", ""), ("col", "number", "px"), ("row", "number", "px")],
            [.. Enumerable.Range(0, n).SelectMany(i => axes[i].Select(a => new object[] { i + 1, a.Index.U, a.Index.V, a.Index.W, a.Col, a.Row }))]);
        artifacts.Add(ResultStore.WriteCsv(dir, "zone_axes", table, "zone_axes.csv"));

        // 要約
        static JsonArray numbers(params double[] v) => new([.. v.Select(x => (JsonNode)x)]);
        static JsonArray rotation(Matrix3D r) => numbers(r.E11, r.E12, r.E13, r.E21, r.E22, r.E23, r.E31, r.E32, r.E33);
        var summary = new JsonObject
        {
            ["crystal_id"] = q.Crystal.CrystalId,
            ["crystal_name"] = name,
            ["voltage_kv"] = sim.Conditions.VoltageKeV,
            ["sample_tilt_deg"] = q.SampleTiltDeg,
            ["detector_geometry"] = new JsonObject
            {
                ["tilt_deg"] = q.DetectorTiltDeg, ["x_mm"] = d.DetX, ["y_mm"] = d.DetY, ["z_mm"] = d.DetZ, ["pixel_mm"] = d.PixelSize, ["width_px"] = w, ["height_px"] = h, ["flip_left_right"] = d.XMirror > 0,
            },
            ["pattern_center"] = new JsonObject
            {
                ["col_px"] = pcCol, ["row_px"] = pcRow, ["x_fraction"] = (pcCol + 0.5) / w, ["y_fraction"] = (pcRow + 0.5) / h, ["distance_mm"] = dd,
                ["definition"] = "Foot of the perpendicular from the beam spot to the detector. Pixel centers are integers, (0, 0) is the top-left pixel; x_fraction (of the width) and y_fraction (of the height, downwards) run from the top-left corner. It is often outside the image. distance_mm is perpendicular to the detector.",
            },
            ["shadowed_fraction"] = q.ShadowedFraction,
            ["beams_requested"] = q.Conditions.Beams,
            ["master_grid"] = q.Conditions.GridSize,
            ["incident_electrons"] = sim.Conditions.IncidentElectrons,
            ["orientation_count"] = n,
            ["backscattered_fraction"] = (double)sim.Electrons.Length / sim.Conditions.IncidentElectrons,
            ["backscattered_fraction_definition"] = $"Electrons leaving the surface with more than {sim.Conditions.CutOffKeV} keV, in any direction, per incident electron.",
            ["orientations"] = new JsonArray([.. q.Orientations.Select((o, i) => (JsonNode)new JsonObject
            {
                ["orientation"] = i + 1,
                ["surface_hkl"] = o.Surface is { } s ? new JsonArray(s.H, s.K, s.L) : null,
                ["down_tilt_uvw"] = o.DownTilt is { } t ? new JsonArray(t.U, t.V, t.W) : null,
                ["rotation_row_major"] = rotation(o.Rotation),
                ["prominent_zone_axes"] = new JsonArray([.. axes[i].Take(5).Select(a => (JsonNode)new JsonObject { ["uvw"] = new JsonArray(a.Index.U, a.Index.V, a.Index.W), ["label"] = axis(a.Index), ["col_px"] = Math.Round(a.Col, 2), ["row_px"] = Math.Round(a.Row, 2) })]),
                ["intensity_min"] = ranges[i].Min, ["intensity_max"] = ranges[i].Max,
            })]),
            ["axes"] = "rotation_row_major maps the crystal's Cartesian frame (c along Z, b in the YZ plane) to the specimen frame: Z = outward surface normal, Y = down the slope of the tilted specimen, X = Y x Z = tilt axis. Zone axes are given with the sign that points from the specimen to the detector, ordered by the summed strengths of the reflections of each zone (not measured in the image).",
            ["intensity_definition"] = "Sum over energy and depth of the master pattern weighted by the Monte Carlo electrons leaving in each direction and by the phosphor response (energy above 2 keV); arbitrary units, no camera noise, no detector blur; background not subtracted in patterns.npy.",
            ["elapsed_s"] = Math.Round(sw.Elapsed.TotalSeconds, 2),
        };
        summary["text"] = $"EBSD of {name} ({q.Crystal.RecordKey}), {sim.Conditions.VoltageKeV.ToString(inv)} kV, sample tilt {q.SampleTiltDeg.ToString(inv)}°, {w} x {h} pixels of {d.PixelSize.ToString(inv)} mm; pattern center at column {pcCol.ToString("0.##", inv)}, row {pcRow.ToString("0.##", inv)}, detector distance {dd.ToString("0.###", inv)} mm. "
            + string.Join(" ", q.Orientations.Select((o, i) => $"Orientation {i + 1} ({caption(o)}): zone axes " + (axes[i].Count == 0 ? "none in the pattern." : string.Join(", ", axes[i].Take(5).Select(a => $"{axis(a.Index)} at ({(int)Math.Round(a.Col)}, {(int)Math.Round(a.Row)})")) + ".")));

        // manifest (最後に確定)
        var m = sim.MasterPattern;
        var manifest = new JsonObject
        {
            ["schema_version"] = 1,
            ["job_id"] = job.Id,
            ["tool"] = "simulate_ebsd",
            ["state"] = "succeeded",
            ["started_utc"] = started.ToString("O"),
            ["finished_utc"] = DateTime.UtcNow.ToString("O"),
            ["software"] = ResultStore.Software(),
            ["inputs"] = new JsonObject
            {
                ["crystal_id"] = q.Crystal.CrystalId, ["record_key"] = q.Crystal.RecordKey, ["content_sha256"] = q.Crystal.ContentSha256,
                ["source"] = q.Crystal.SourceText, ["source_sha256"] = q.Crystal.SourceSha256, ["citation"] = q.Crystal.Citation,
                ["temperature_k"] = q.Crystal.TemperatureK, ["pressure_gpa"] = q.Crystal.PressureGpa, ["handedness"] = q.Crystal.Handedness,
            },
            ["provenance"] = new JsonObject { ["origin"] = q.Crystal.Origin },
            ["requested"] = q.RawArguments,
            ["effective"] = new JsonObject
            {
                ["voltage_kv"] = sim.Conditions.VoltageKeV, ["sample_tilt_deg"] = q.SampleTiltDeg, ["detector_geometry"] = summary["detector_geometry"]!.DeepClone(), ["pattern_center"] = summary["pattern_center"]!.DeepClone(),
                ["orientations"] = summary["orientations"]!.DeepClone(), ["rotation_row_major"] = rotation(q.Orientations[0].Rotation), ["axes"] = summary["axes"]!.DeepClone(),
                ["beams_requested"] = q.Conditions.Beams,
                ["calculation"] = new JsonObject
                {
                    ["monte_carlo"] = new JsonObject
                    {
                        ["elastic_scattering"] = MonteCarlo.ElasticScatteringModels.MottNistSampler2023.ToString(), ["inelastic_scattering"] = MonteCarlo.InelasticScatteringModels.DiscreteBulkDiimfpApproximation.ToString(),
                        ["incident_electrons"] = sim.Conditions.IncidentElectrons, ["backscattered_electrons"] = sim.Electrons.Length, ["cut_off_kev"] = sim.Conditions.CutOffKeV, ["random_seed"] = "not fixed (two runs agree within statistics)",
                    },
                    ["master_pattern"] = new JsonObject
                    {
                        ["method"] = "Bloch wave, one eigen solution per direction and energy", ["grid_requested"] = q.Conditions.GridSize, ["grid"] = m.GridSize, ["grid_type"] = m.GridType.ToString(),
                        ["energies_kev"] = numbers(m.Energies), ["depths_nm"] = numbers(m.Depths), ["thermal_diffuse_background"] = sim.Conditions.IncludeTDSBackground, ["nonlocal_absorption"] = sim.Conditions.UseNonLocalAbsorption,
                        ["solver"] = BetheMethod.EigenEnabled ? "Eigen_Eigen" : "managed", ["threads"] = threads,
                        ["elastic_ion_model"] = BetheMethod.ElasticIonModel.ToString(), ["elastic_factor_table"] = BetheMethod.ElasticFactorTable.ToString(), ["absorption_model"] = BetheMethod.AbsorptionElasticModel.ToString(),
                        ["assumed_displacements"] = string.IsNullOrEmpty(m.AssumedB) ? null : m.AssumedB,
                    },
                    ["weights"] = new JsonObject { ["source_depth"] = "last inelastic event of each electron", ["phosphor_dead_energy_kev"] = sim.Conditions.PhosphorDeadKeV, ["contrast_decay_with_energy_loss_kev"] = sim.Conditions.CoherenceLossDecayKeV },
                },
            },
            ["quantity"] = new JsonObject { ["intensity"] = summary["intensity_definition"]!.DeepClone() },
            ["notes"] = new JsonArray([.. notes.Select(x => (JsonNode)x.ToJson())]),
            ["artifacts"] = new JsonArray([.. artifacts.Select(a => (JsonNode)a.ToJson())]),
        };
        return new McpJobs.Output(summary, artifacts, table, notes, manifest);
    }

    #region 図
    /// <summary>検出器の画素の値を灰色の画像に。電子の届く画素 (NaN でない) の 0.5 % 点から 99.5 % 点までを線形に</summary>
    /// <param name="range">270101Cl 追加: 濃淡の範囲を決める値 (null なら v 自身)</param>
    internal static Bitmap Gray(ReadOnlySpan<float> v, int w, int h, float[] range = null)
    {
        var sorted = (range ?? v.ToArray()).Where(x => !float.IsNaN(x)).Order().ToArray();
        float lo = sorted.Length > 0 ? sorted[(int)(0.005 * (sorted.Length - 1))] : 0, hi = sorted.Length > 0 ? sorted[(int)(0.995 * (sorted.Length - 1))] : 1;
        var px = new int[w * h];
        for (int i = 0; i < px.Length; i++)
        {
            var c = hi > lo && !float.IsNaN(v[i]) ? (int)Math.Round(255 * Math.Clamp((v[i] - lo) / (hi - lo), 0, 1)) : 0;
            px[i] = unchecked((int)0xFF000000) | (c << 16) | (c << 8) | c;
        }
        var bmp = new Bitmap(w, h, PixelFormat.Format32bppArgb);
        var data = bmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
        Marshal.Copy(px, 0, data.Scan0, px.Length);
        bmp.UnlockBits(data);
        return bmp;
    }

    /// <summary>画像を枠いっぱいに置く (画素の中心が枠の対応する位置に来る)</summary>
    internal static void DrawInto(Graphics g, Bitmap image, RectangleF to)
    {
        using var attributes = new ImageAttributes();
        attributes.SetWrapMode(WrapMode.TileFlipXY); // 縁の画素が白と混ざらないように
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        g.PixelOffsetMode = PixelOffsetMode.Half;
        g.DrawImage(image, [to.Location, new PointF(to.Right, to.Top), new PointF(to.Left, to.Bottom)], new RectangleF(0, 0, image.Width, image.Height), GraphicsUnit.Pixel, attributes);
        g.PixelOffsetMode = PixelOffsetMode.Default;
    }

    /// <summary>パターン 1 枚 (長い辺が論理 300)。晶帯軸に丸と指数、パターン中心に十字</summary>
    internal static byte[] DrawPattern(ReadOnlySpan<float> v, int w, int h, EbsdDetectorGeometry d, List<((int U, int V, int W) Index, double Col, double Row)> axes, Func<(int U, int V, int W), string> label, bool labels, string title, string caption, float scale = SaedCalculation.Scale) // 270101Cl 変更: scale を追加
    {
        const float size = 300, left = 10, top = 32, W = 320;
        float k = size / Math.Max(w, h), pw = w * k, ph = h * k, H = top + ph + 16, x0 = left + (size - pw) / 2;
        // var S = SaedCalculation.Scale; // 270101Cl 変更前
        using var bmp = new Bitmap((int)(W * scale), (int)(H * scale), PixelFormat.Format32bppArgb);
        using var g = SaedCalculation.Begin(bmp, scale);
        using var font = new Font("Segoe UI", 7.5f, GraphicsUnit.Point);
        using var small = new Font("Segoe UI", 6f, GraphicsUnit.Point);
        using var ink = new SolidBrush(SaedCalculation.Ink);
        using var ink2 = new SolidBrush(SaedCalculation.Ink2);
        g.DrawString(title, font, ink, 8, 5);
        g.DrawString(caption, small, ink2, 8, 18);
        var frame = new RectangleF(x0, top, pw, ph);
        using (var image = Gray(v, w, h)) DrawInto(g, image, frame);
        var (pcCol, pcRow, _) = d.GetPatternCenter();
        var pcInside = pcCol >= -0.5 && pcCol <= w - 0.5 && pcRow >= -0.5 && pcRow <= h - 0.5;
        if (labels)
        {
            g.SetClip(frame);
            using var yellow = new SolidBrush(ColorTranslator.FromHtml("#ffd43b"));
            using var circle = new Pen(yellow, 0.9f);
            using var shade = new SolidBrush(Color.FromArgb(0x90, 0, 0, 0));
            using var cross = new Pen(ColorTranslator.FromHtml("#4dd4ff"), 1f);
            PointF at(double col, double row) => new(x0 + (float)(col + 0.5) * k, top + (float)(row + 0.5) * k);
            var pc = at(pcCol, pcRow);
            g.DrawLine(cross, pc.X - 5, pc.Y, pc.X + 5, pc.Y);
            g.DrawLine(cross, pc.X, pc.Y - 5, pc.X, pc.Y + 5);
            var used = new List<RectangleF>();
            foreach (var (index, col, row) in axes)
            {
                var p = at(col, row);
                g.DrawEllipse(circle, p.X - 3, p.Y - 3, 6, 6);
                var text = label(index);
                var sz = StereonetTool.MeasureIndex(g, text, small);
                // 丸の右・左・上・下の順に、ほかの文字と重ならず枠に入る所
                foreach (var r in (RectangleF[])[new(p.X + 5, p.Y - sz.Height / 2, sz.Width, sz.Height), new(p.X - 5 - sz.Width, p.Y - sz.Height / 2, sz.Width, sz.Height),
                    new(p.X - sz.Width / 2, p.Y - 4 - sz.Height, sz.Width, sz.Height), new(p.X - sz.Width / 2, p.Y + 4, sz.Width, sz.Height)])
                {
                    if (!frame.Contains(r) || used.Any(u => u.IntersectsWith(r))) continue;
                    used.Add(r);
                    g.FillRectangle(shade, r);
                    StereonetTool.DrawIndex(g, text, small, yellow, r.X, r.Y);
                    break;
                }
            }
            g.ResetClip();
        }
        g.DrawString("linear gray (0.5–99.5 %)" + (labels ? "; circles: zone axes; " + (pcInside ? "cross: pattern center" : "pattern center outside") : ""), small, ink2, 8, H - 14);
        return SaedCalculation.Png(bmp);
    }

    /// <summary>全方位を並べた図 (幅は論理 400)。パターンごとに自分の範囲の灰色</summary>
    static byte[] DrawOverview(float[] cube, int n, int w, int h, string title, Func<int, string> caption)
    {
        int cols = Math.Min(n <= 4 ? 2 : n <= 9 ? 3 : 4, n), rows = (n + cols - 1) / cols;
        const float W = 400, top = 24, pad = 6, line = 10;
        float tw = (W - pad * (cols + 1)) / cols, k = tw / Math.Max(w, h), pw = w * k, th = h * k; // 縦長の検出器でも、図が縦に伸びすぎないように長い辺で合わせる
        var S = SaedCalculation.Scale;
        using var bmp = new Bitmap((int)(W * S), (int)((top + rows * (th + line + pad) + 14) * S), PixelFormat.Format32bppArgb);
        using var g = SaedCalculation.Begin(bmp);
        using var font = new Font("Segoe UI", 7.5f, GraphicsUnit.Point);
        using var small = new Font("Segoe UI", cols == 4 ? 4.5f : 5.5f, GraphicsUnit.Point);
        using var ink = new SolidBrush(SaedCalculation.Ink);
        using var ink2 = new SolidBrush(SaedCalculation.Ink2);
        g.DrawString(title, font, ink, 8, 6);
        for (int i = 0; i < n; i++)
        {
            float x = pad + i % cols * (tw + pad), y = top + i / cols * (th + line + pad);
            using (var image = Gray(cube.AsSpan(i * w * h, w * h), w, h)) DrawInto(g, image, new RectangleF(x + (tw - pw) / 2, y, pw, th));
            g.DrawString($"{i + 1}: {caption(i)}", small, ink2, new RectangleF(x - 2, y + th, tw + 6, line));
        }
        g.DrawString("linear gray (0.5–99.5 %) for each pattern", small, ink2, 8, bmp.Height / S - 13);
        return SaedCalculation.Png(bmp);
    }
    #endregion
}
