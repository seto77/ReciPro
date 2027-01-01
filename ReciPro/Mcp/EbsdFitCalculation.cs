using System.Buffers.Binary;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace ReciPro.Mcp;

/// <summary>270101Cl 追加: fit_ebsd_orientation (実測の EBSD 像に最も合う結晶の方位)。マスターパターンは <see cref="EbsdCalculation"/> と同じ計算、
/// 当てはめは <see cref="EbsdOrientationFit"/>。結果は利用者の画像から求めるので、公開の結晶でも由来は user にする</summary>
internal static class EbsdFitCalculation
{
    internal const string ToolName = "fit_ebsd_orientation";
    const int DefaultGrid = 384, MinPixels = 64, MaxPixels = 2048, MaxBytes = 32 << 20;

    public static readonly McpToolEntry Tool = new(
        McpTools.MakeTool(ToolName, "Fit EBSD orientation",
            "Find the crystal orientation that best explains a measured EBSD pattern (an image file on this computer) from one grain of a known phase. " +
            "Calculates a dynamical master pattern for the crystal_id, looks for orientations by the Kikuchi bands, and refines the best ones, by default together with the detector position, " +
            "by least squares on the raw pixels: measured = gain x calculated + smooth background. No background correction is needed beforehand; corrected images work too. " +
            "Ask the user for the phase, voltage, specimen tilt, detector tilt, left-right flip, pixel size and pattern center; do not guess. " +
            "One pattern may not reveal an error in them: with another phase (above all a similar one), a wrong tilt or a mirrored image the status can be found although the orientation is wrong. " +
            "Only the detector position is refined (within 4 mm sideways and in distance, 13 mm vertically). " +
            "Returns a job_id at once: call job_status until the job ends (a few minutes), then job_result. " +
            "status: found (one of the orientations examined stands out), ambiguous (not settled: others, often related by a near-symmetry, fit almost as well, the detector position reached its limit, or the fit is not clear enough to confirm it), " +
            "not_found (wrong phase, geometry or flip, or too weak a pattern or too small a part of it). " +
            "To compare phases run the tool for each on the same image: the right one normally has the lowest rmse, even if only slightly lower; this is no proof. " +
            "Results: the rotation matrix, usable in simulate_ebsd; the indices of the surface normal and of the direction down the slope; rmse in gray levels; the refined detector position; figures (all but the first comparison only by artifact_id); and arrays to recompute the residual. " +
            "As they come from the user's image, by default only the status and the best orientation with its rmse and detector position are returned; the user's privacy setting can allow more, or withhold even these. " +
            "The image as read and all results are kept in the job folder on this computer.",
            """
            {
              "type": "object",
              "properties": {
                "crystal_id": { "type": "string", "minLength": 1, "maxLength": 160 },
                "image_path": { "type": "string", "minLength": 3, "maxLength": 1024, "description": "Absolute local path of the pattern: grayscale TIFF (8, 16 or 32 bits), or PNG, BMP or JPEG (8 bits), 64 to 2048 pixels on each side, up to 32 MB. TIFF keeps all gray levels." },
                "detector": {
                  "type": "object",
                  "description": "Geometry as in simulate_ebsd and ReciPro's EBSD window. Needs pixel_mm and either x_mm, y_mm and z_mm (detector center) or pattern_center.",
                  "properties": {
                    "pixel_mm": { "type": "number", "exclusiveMinimum": 0, "maximum": 10, "description": "Size on the detector of one pixel of this image (detector width / image width)." },
                    "pattern_center": {
                      "type": "object",
                      "description": "Foot of the perpendicular from the beam spot to the detector. EBSD programs differ in units and origin (y often from the bottom, lengths in units of the image width or height); convert first.",
                      "properties": {
                        "x_fraction": { "type": "number", "minimum": -5, "maximum": 6, "description": "From the left edge, as a fraction of the image width." },
                        "y_fraction": { "type": "number", "minimum": -5, "maximum": 6, "description": "From the top edge, as a fraction of the image height." },
                        "distance_mm": { "type": "number", "exclusiveMinimum": 0, "maximum": 1000, "description": "Distance from the beam spot to the detector plane." }
                      },
                      "required": ["x_fraction", "y_fraction", "distance_mm"], "additionalProperties": false
                    },
                    "x_mm": { "type": "number", "minimum": -1000, "maximum": 1000 },
                    "y_mm": { "type": "number", "minimum": -1000, "maximum": 1000 },
                    "z_mm": { "type": "number", "minimum": -1000, "maximum": 1000 },
                    "tilt_deg": { "type": "number", "minimum": 0, "maximum": 180, "default": 90, "description": "Angle of the detector plane from the horizontal: 90 is vertical (parallel to the beam), less than 90 if the screen faces slightly upward." },
                    "flip_left_right": { "type": "boolean", "default": false, "description": "false: the image is seen from the detector towards the specimen. true: it is mirrored horizontally." }
                  },
                  "required": ["pixel_mm"], "additionalProperties": false
                },
                "voltage_kv": { "type": "number", "minimum": 5, "maximum": 30, "default": 20 },
                "sample_tilt_deg": { "type": "number", "minimum": -80, "maximum": 0, "default": -70, "description": "Specimen tilt; a usual 70 degree tilt towards the detector is -70." },
                "refine_detector": { "type": "boolean", "default": true, "description": "Also refine the position of the detector (three lengths; its tilt is kept). false: use the given position as it is, which is faster." },
                "mask_circle": {
                  "type": "object", "description": "Use only the pixels inside this circle, for images with dark corners around a round screen. Pixel (0, 0) is the top-left one.",
                  "properties": { "col_px": { "type": "number" }, "row_px": { "type": "number" }, "radius_px": { "type": "number", "exclusiveMinimum": 0 } },
                  "required": ["col_px", "row_px", "radius_px"], "additionalProperties": false
                },
                "beams": { "type": "integer", "minimum": 16, "maximum": 128, "default": 32, "description": "Number of Bloch waves (beams) for each direction of the master pattern." },
                "master_grid": { "type": "integer", "enum": [128, 256, 384, 512], "default": 384, "description": "Points along one side of the master pattern." },
                "incident_electrons": { "type": "integer", "minimum": 100000, "maximum": 20000000, "default": 2000000, "description": "Electrons of the Monte Carlo calculation." }
              },
              "required": ["crystal_id", "image_path", "detector"],
              "additionalProperties": false
            }
            """, readOnly: false, idempotent: false),
        (args, ct) => ValueTask.FromResult(Start(args, ct)),
        ["crystal_id", "image_path", "detector", "voltage_kv", "sample_tilt_deg", "refine_detector", "mask_circle", "beams", "master_grid", "incident_electrons"]);

    sealed record Request(ResolvedCrystal Crystal, double[] Image, bool[] Valid, string ImageFile, string ImageSha, EbsdSimulationConditions Conditions, double SampleTiltDeg, double DetectorTiltDeg, double ShadowedFraction, bool RefineDetector, JsonObject RawArguments);

    static ModelContextProtocol.Protocol.CallToolResult Start(McpArgs args, CancellationToken requestToken)
    {
        var resolved = CrystalCatalog.Get(args.String("crystal_id", 1, 160, required: true));
        var crystal = resolved.CreateCrystal();
        var bytes = InputImport.ReadLocalFile(args.String("image_path", 3, 1024, required: true), out var file, "image_path", MaxBytes);
        var sha = Convert.ToHexStringLower(SHA256.HashData(bytes));
        if (JobWorker.ImageSha != null && JobWorker.ImageSha != sha) // 待っている間に、同じ名前の別の画像に置き換わった
            throw new McpToolException(new McpError("IMAGE_CHANGED", "The image file was changed after the job was requested.", "/image_path", Suggestion: "Start the job again."));
        var (image, width, height) = Decode(bytes);

        var notes = EbsdCalculation.AdpNotes(resolved, crystal);
        var defaults = new List<(string En, string Ja)>();
        void addDefault(string en, string ja) => defaults.Add((en, ja));
        if (!args.Has("detector")) throw new McpToolException(new McpError("MISSING_ARGUMENT", "Argument 'detector' is required.", "/detector", Suggestion: "Ask the user for the pattern center, the detector distance and the pixel size."));
        var c = EbsdCalculation.ReadConditions(args, crystal, addDefault, notes, (width, height), DefaultGrid);
        bool flag(string name, bool def) => !args.Has(name) ? def : args.Raw(name).ValueKind is JsonValueKind.True or JsonValueKind.False ? args.Raw(name).GetBoolean() : throw EbsdCalculation.Bad("/" + name, $"{name} is true or false.");
        var refine = flag("refine_detector", true);
        var valid = Mask(args, width, height);
        if (defaults.Count > 0)
            notes.Add(new McpNote("DEFAULT_APPLIED", "Defaults used: " + string.Join(", ", defaults.Select(d => d.En)) + ".", "次の項目には既定値を使用しました: " + string.Join("、", defaults.Select(d => d.Ja)) + "。"));

        var request = new Request(resolved, image, valid, file, sha, c.Conditions, c.SampleTiltDeg, c.DetectorTiltDeg, c.ShadowedFraction, refine, args.ToJson());
        var job = McpJobs.Start(ToolName, resolved, (job, ct) => Run(request, notes, job, ct), request.RawArguments, requestToken: requestToken, imageSha: sha);
        return McpJobs.Started(job, new JsonObject { ["job_id"] = job.Id, ["state"] = job.State }, $"Started job {job.Id} (EBSD orientation, image of {width} x {height} pixels). Call job_status, which waits for the end, then job_result.");
    }

    /// <summary>画像ファイルの中身から画素の値 (行優先、左上から)。TIFF は元のビット数のまま、ほかは 8 ビットの灰色。画素を展開する前に大きさを確かめ、
    /// 黙って読むと別の像になるもの (複数ページ・明暗の逆・向きの指定・透明・色付き・中身の壊れたもの) は断る</summary>
    internal static (double[] Values, int Width, int Height) Decode(byte[] bytes)
    {
        static McpToolException fail(string code, string message, string suggestion = null) => new(new McpError(code, message, "/image_path", Suggestion: suggestion));
        static McpToolException format(string what) => fail("IMAGE_FORMAT", $"The image {what}.", "Save the pattern alone as an upright grayscale TIFF (8 or 16 bits, black is zero) or 8-bit PNG, and use that file.");
        static void check(long w, long h)
        {
            if (Math.Min(w, h) < MinPixels || Math.Max(w, h) > MaxPixels)
                throw fail("IMAGE_SIZE", $"Each side of the image must have {MinPixels} to {MaxPixels} pixels.", Math.Max(w, h) > MaxPixels ? "Bin the image, and give the pixel_mm of the binned image." : null); // 大きさは返さない (利用者のファイルの中身)
        }
        try
        {
            if (bytes.Length > 8 && (bytes[0], bytes[1]) is ((byte)'I', (byte)'I') or ((byte)'M', (byte)'M'))
            {
                // 先頭の画像の項目だけを調べる
                uint u16(long at) => bytes[0] == 'M' ? BinaryPrimitives.ReadUInt16BigEndian(bytes.AsSpan(checked((int)at))) : BinaryPrimitives.ReadUInt16LittleEndian(bytes.AsSpan(checked((int)at)));
                uint u32(long at) => bytes[0] == 'M' ? BinaryPrimitives.ReadUInt32BigEndian(bytes.AsSpan(checked((int)at))) : BinaryPrimitives.ReadUInt32LittleEndian(bytes.AsSpan(checked((int)at)));
                long table = u32(4) + 2, count = u16(table - 2);
                var tags = new Dictionary<uint, (uint Count, uint Value)>();
                long total = 0;
                for (long e = table; e < table + 12 * count; e += 12)
                {
                    uint id = u16(e), n = u32(e + 4);
                    if ((total += n) > 1 << 20) throw format("has too much additional data");
                    if (n != 1 && id is 256 or 257 or 259 or 262 or 274 or 277) throw new InvalidDataException(); // 値が 1 つのはずの項目。下の検査と本読みで別の値になり得る
                    tags.Add(id, (n, u16(e + 2) == 3 ? u16(e + 8) : u32(e + 8)));
                }
                uint tag(uint id, uint missing) => tags.TryGetValue(id, out var t) ? t.Value : missing;
                check(tag(256, 0), tag(257, 0));
                if (table + 12 * count + 4 <= bytes.Length && u32(table + 12 * count) != 0) throw format("file has more than one page");
                if (tag(262, 1) is not (0 or 1 or 3) || tag(277, 1) != 1 || tags.TryGetValue(258, out var bits) && bits.Count != 1) throw format("is a color TIFF");
                if (tag(262, 1) == 0) throw format("is marked as white-is-zero, so its bright and dark sides may be reversed");
                if (tag(274, 1) != 1) throw format("is marked to be shown rotated or mirrored");
                if (tag(258, 1) is not (8 or 16 or 32 or 64) || tag(258, 1) == 8 && tag(339, 1) == 2) throw format($"has an unsupported type of pixels");
                var tiff = new Tiff.Loader(new MemoryStream(bytes)).Images[0];
                if (tag(262, 1) == 3 && (tiff.ColorMapRed is not { } red || red.Length != 1 << (int)tag(258, 1) || red.Max() < 256 /* 目盛りが 0〜255 の色表 (規格外) */ || Enumerable.Range(0, red.Length).Any(i => Math.Max(red[i], Math.Max(tiff.ColorMapGreen[i], tiff.ColorMapBlue[i])) - Math.Min(red[i], Math.Min(tiff.ColorMapGreen[i], tiff.ColorMapBlue[i])) > 8 * 257)))
                    throw format("is a color TIFF"); // 灰色の色表 (Windows のソフトが 8 ビットの灰色を保存するときの形) は通す
                return (tiff.Value, tiff.ImageWidth, tiff.ImageLength);
            }
            using var stream = new MemoryStream(bytes);
            using var source = Image.FromStream(stream, false, false);
            if (!new[] { ImageFormat.Png, ImageFormat.Jpeg, ImageFormat.Bmp }.Contains(source.RawFormat)) throw fail("IMAGE_UNREADABLE", "The file is not a TIFF, PNG, BMP or JPEG image.");
            int w = source.Width, h = source.Height;
            check(w, h);
            if (source.RawFormat.Equals(ImageFormat.Png) && bytes[24] == 16) throw format("is a 16-bit PNG, of which only the upper 8 bits can be read here"); // IHDR のビット数
            // PNG では GDI+ が向きを見つけず、付加情報を全部展開するだけなので調べない
            if (source.RawFormat.Equals(ImageFormat.Jpeg) && source.PropertyIdList.Contains(0x0112) && source.GetPropertyItem(0x0112).Value is [not (0 or 1), ..]) throw format("is marked to be shown rotated or mirrored"); // EXIF の向き
            // GDI+ は壊れたファイルや途中で切れたファイルも、欠けた所を黒や透明や別の値にして読む。PNG は区画ごとの CRC、JPEG は終わりの印 (最後の走査の後の EOI)、BMP は画素の大きさで見分ける (RLE 圧縮の BMP は見分けられないので読まない)
            var span = bytes.AsSpan();
            static bool intact(ReadOnlySpan<byte> png)
            {
                for (var rest = png[8..]; rest.Length >= 12;)
                {
                    int n = BinaryPrimitives.ReadInt32BigEndian(rest);
                    if (n < 0 || n > rest.Length - 12 || MasterPatternFile.Crc32(rest.Slice(4, 4 + n)) != BinaryPrimitives.ReadUInt32BigEndian(rest[(8 + n)..])) return false;
                    if (rest.Slice(4, 4).SequenceEqual("IEND"u8)) return true;
                    rest = rest[(12 + n)..];
                }
                return false;
            }
            var whole = source.RawFormat.Equals(ImageFormat.Png) ? intact(span)
                : source.RawFormat.Equals(ImageFormat.Jpeg) ? span.LastIndexOf((ReadOnlySpan<byte>)[0xFF, 0xD9]) > span.LastIndexOf((ReadOnlySpan<byte>)[0xFF, 0xDA])
                : BinaryPrimitives.ReadUInt32LittleEndian(span[30..]) is 0 or 3 && BinaryPrimitives.ReadUInt32LittleEndian(span[10..]) + (BinaryPrimitives.ReadUInt16LittleEndian(span[28..]) * (long)w + 31) / 32 * 4 * h <= bytes.Length;
            if (!whole) throw new EndOfStreamException();
            using var bmp = new Bitmap(w, h, PixelFormat.Format32bppArgb);
            bmp.SetResolution(source.HorizontalResolution, source.VerticalResolution); // 解像度の違いで拡大・縮小されないように
            using (var g = Graphics.FromImage(bmp)) g.DrawImageUnscaled(source, 0, 0);
            var data = bmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            var values = new double[w * h];
            var row = new byte[4 * w];
            int colored = 0;
            for (int y = 0; y < h; y++)
            {
                Marshal.Copy(data.Scan0 + y * data.Stride, row, 0, row.Length);
                for (int x = 0; x < w; x++)
                {
                    int b = row[4 * x], g = row[4 * x + 1], r = row[4 * x + 2];
                    values[y * w + x] = row[4 * x + 3] == 255 ? (r + g + b) / 3.0 : throw format("has transparent pixels");
                    if (Math.Max(r, Math.Max(g, b)) - Math.Min(r, Math.Min(g, b)) > 8) colored++;
                }
            }
            bmp.UnlockBits(data);
            if (colored > 0.001 * w * h) throw format("is in color (false colors, or lines and labels drawn on it)"); // JPEG の丸めで出るわずかな色は通す
            return (values, w, h);
        }
        catch (Exception e) when (e is not McpToolException) // 壊れたファイル (GDI+ は OutOfMemoryException で知らせることがある)・読めない圧縮
        {
            Console.Error.WriteLine($"[recipro-mcp] {ToolName}: {e.GetType().Name}");
            throw fail("IMAGE_UNREADABLE", "The image cannot be read: the file is damaged, or its type or compression is not supported.");
        }
    }

    static bool[] Mask(McpArgs args, int width, int height)
    {
        if (!args.Has("mask_circle")) return null;
        var o = args.Raw("mask_circle");
        if (o.ValueKind != JsonValueKind.Object) throw EbsdCalculation.Bad("/mask_circle", "mask_circle is an object with col_px, row_px and radius_px.");
        foreach (var p in o.EnumerateObject())
            if (p.Name is not ("col_px" or "row_px" or "radius_px")) throw new McpToolException(new McpError("UNKNOWN_ARGUMENT", $"Unknown argument '{p.Name}'.", "/mask_circle/" + p.Name, Expected: "col_px, row_px and radius_px"));
        double part(string name, bool positive = false) => o.TryGetProperty(name, out var v) ? McpArgs.NumberOf(v, "mask_circle/" + name, positive ? 0 : -10000, 10000, positive) : throw EbsdCalculation.Bad("/mask_circle/" + name, "mask_circle needs col_px, row_px and radius_px.");
        double col = part("col_px"), row = part("row_px"), r = part("radius_px", true);
        var valid = new bool[width * height];
        for (int i = 0; i < valid.Length; i++) valid[i] = Math.Pow(i % width - col, 2) + Math.Pow(i / width - row, 2) <= r * r;
        if (valid.Count(v => v) < valid.Length / 10) throw EbsdCalculation.Bad("/mask_circle", "Less than a tenth of the image lies inside mask_circle.");
        return valid;
    }

    /// <summary>計算の本体 (仕事の糸で動く)</summary>
    static McpJobs.Output Run(Request q, List<McpNote> notes, McpJob job, CancellationToken ct)
    {
        var started = DateTime.UtcNow;
        var sw = System.Diagnostics.Stopwatch.StartNew();
        var crystal = q.Crystal.CreateCrystal();
        EbsdSimulation sim;
        EbsdOrientationFit fit;
        try
        {
            sim = EbsdSimulation.Run(crystal, q.Conditions, McpJobs.ThreadCap, (stage, percent) => job.Progress(stage == "Monte Carlo" ? "backscattered electrons (Monte Carlo)" : "master pattern", percent, 100), "ReciPro MCP " + Version.VersionAndDate, ct);
            fit = EbsdOrientationFit.Run(sim, crystal, q.Image, q.Valid, q.RefineDetector, ct, (stage, percent) => job.Progress(stage, percent, 100));
        }
        catch (InvalidOperationException e) when (e.Message.StartsWith("No backscattered", StringComparison.Ordinal)) { throw new McpToolException(new McpError("NO_BACKSCATTERING", e.Message)); }
        catch (ArgumentException e) when (e.ParamName is "measured" or "valid") { throw new McpToolException(new McpError("IMAGE_WITHOUT_PATTERN", "The image is uniform, or too few of its pixels can be used.", "/image_path")); }
        job.Progress("writing results", 0, 1);

        int w = fit.Residual.Width, h = fit.Residual.Height, n = fit.Candidates.Count;
        var inv = CultureInfo.InvariantCulture;
        var hex = CrystalGeometry.IsHexagonalAxes(crystal);
        string axis((int U, int V, int W) p) => hex ? CrystalGeometry.AxisTo4(p) is var (a, b, c, e) ? $"[{a} {b} {c} {e}]" : "" : $"[{p.U} {p.V} {p.W}]";
        static JsonArray numbers(params double[] v) => new([.. v.Select(x => (JsonNode)x)]);
        static double[] rows(Matrix3D r) => [r.E11, r.E12, r.E13, r.E21, r.E22, r.E23, r.E31, r.E32, r.E33];
        static double[] direction(Vector3DBase v) { var m = Math.Max(Math.Abs(v.X), Math.Max(Math.Abs(v.Y), Math.Abs(v.Z))); return [v.X / m, v.Y / m, v.Z / m]; } // 一番大きい指数を ±1 に
        double[] normal(Matrix3D r) => direction(crystal.MatrixReal.Transpose() * new Vector3DBase(r.E31, r.E32, r.E33)); // 表面の法線を結晶の座標で表し、a・b・c との内積 = h・k・l
        double[] down(Matrix3D r) => direction(crystal.MatrixInverse * new Vector3DBase(r.E21, r.E22, r.E23));
        JsonObject detector(EbsdDetectorGeometry d)
        {
            var (col, row, distance) = d.GetPatternCenter();
            return new()
            {
                ["x_mm"] = d.DetX, ["y_mm"] = d.DetY, ["z_mm"] = d.DetZ,
                ["pattern_center"] = new JsonObject { ["x_fraction"] = (col + 0.5) / w, ["y_fraction"] = (row + 0.5) / h, ["distance_mm"] = distance, ["col_px"] = col, ["row_px"] = row },
            };
        }
        JsonObject candidate(EbsdOrientationFitCandidate x) => new() // 既定の設定でも返す (best_orientation)。相関は candidates にだけ入れる
        {
            ["rotation_row_major"] = numbers(rows(x.Rotation)), ["surface_normal_hkl"] = numbers(normal(x.Rotation)), ["down_tilt_uvw"] = numbers(down(x.Rotation)),
            ["rmse"] = x.Residual.Rmse, ["detector"] = detector(x.Detector),
        };

        // 注記
        if (fit.Status == EbsdOrientationFitStatus.NotFound)
            notes.Add(new McpNote("EBSD_ORIENTATION_NOT_FOUND", "No orientation of this crystal was found that explains the pattern clearly better than arbitrary orientations do. Check the phase, the detector geometry (pattern center, distance, pixel size), the left-right flip and the quality of the pattern. If only a small part of the image was used, use a larger part.",
                "この結晶のどの方位でも、任意の方位と比べてはっきりよく合う結果は得られませんでした。結晶相、検出器の条件 (パターン中心・距離・ピクセルの大きさ)、左右反転の有無、像の質を確かめてください。画像の一部だけを使ったときは、範囲を広げてください。"));
        else if (fit.Lead < EbsdOrientationFit.MinLead)
            notes.Add(new McpNote("EBSD_ORIENTATION_AMBIGUOUS", "Other orientations fit the pattern almost as well as the best one, so the orientation is not settled. Compare the candidates with the user (figures comparison.png, comparison_2.png and so on in the folder of the results).",
                "最もよく合う方位とほぼ同じくらい合う別の方位があるため、方位は 1 つに決まっていません。結果のフォルダーの図 (comparison.png、comparison_2.png など) で候補を見比べてください。"));
        if (fit.Status != EbsdOrientationFitStatus.NotFound && fit.Significance <= fit.RequiredSignificance)
            notes.Add(new McpNote("EBSD_FIT_NOT_CLEAR", "The fit is not clear enough to confirm the orientation: a wrong orientation or another phase can fit about as well as this. Fit the other phases that are possible to the same image and compare the rmse, use a larger part of the image or one with less noise, or check with the user that the zone axes in indexed.png lie on the crossings of the bands.",
                "合い方がはっきりしないので、方位が正しいかを確かめられません (間違った方位や別の結晶相でも、同じくらい合うことがあります)。ほかに考えられる結晶相でも同じ画像で求めて残差 (RMSE) を比べるか、使う範囲を広げるか雑音の少ない画像を使うか、図 indexed.png で晶帯軸が菊池バンドの交点に乗っているかを確かめてください。"));
        if (fit.Status != EbsdOrientationFitStatus.NotFound && fit.Candidates[0].AtLimit)
            notes.Add(new McpNote("EBSD_DETECTOR_AT_LIMIT", "The refined detector position reached the limit of the allowed range, so the given geometry is probably wrong. Check it before using the orientation.",
                "検出器の位置が、動かしてよい範囲の端に達しました。入力した検出器の条件が正しくない可能性があります。方位を使う前に確かめてください。"));

        // 成果物
        var dir = job.Directory;
        var artifacts = new List<McpArtifact>();
        var name = q.Crystal.Record.name?.Trim();
        var title = string.Create(inv, $"{name}  {sim.Conditions.VoltageKeV:0.###} kV  sample tilt {q.SampleTiltDeg:0.###}°");
        var mask = fit.Residual.Used;
        float[] raw(double[] v) => [.. v.Select((x, i) => mask[i] ? (float)x : float.NaN)];
        var top = q.Image.Where((x, i) => mask[i]).Max();
        if (q.Image.Where((x, i) => mask[i] && x == top).Count() is var saturated && saturated > 0.01 * fit.Residual.PixelCount)
            notes.Add(new McpNote("IMAGE_SATURATED", "More than 1 % of the pixels have the largest value of the image, so the image is probably saturated there. Saturated pixels disturb the fit; use an image that is not saturated, or leave them out with mask_circle.",
                "ピクセルの 1 % 以上が画像の最大値になっていて、そこでは飽和している可能性があります。飽和したピクセルは当てはめを乱すので、飽和していない画像を使うか、mask_circle で除いてください。"));
        double[] shown(double[] v) => ImageProcess.GaussianBlurFast(v, w, Math.Max(w, h) / 240.0); // 背景で割った像は、雑音の中の帯が見えるように少しぼかす (図だけ)
        var flat = shown(fit.Residual.Flattened());
        var fitted = new double[(long)n * w * h];
        for (int i = 0; i < n; i++)
        {
            var x = fit.Candidates[i];
            var f = fit.Residual.Fitted(fit.Simulated(x));
            f.CopyTo(fitted, (long)i * w * h);
            var suffix = i == 0 ? "" : $"_{i + 1}";
            var caption = string.Create(inv, $"candidate {i + 1} of {n}: RMSE {x.Residual.Rmse:0.####} (background only {fit.Residual.BackgroundRmse:0.####}), correlation {x.Residual.Correlation:0.###}");
            JsonObject meta(string description, bool onRequest = true) { var m = new JsonObject { ["candidate"] = i + 1, ["description"] = description }; if (onRequest) m[McpJobs.OnRequest] = true; return m; } // 応答が 1 MB を超えないよう、頼まれなくても返すのは最良の方位の比較の図だけ
            var flatFit = shown(fit.Residual.Flattened(f));
            artifacts.Add(ResultStore.Write(dir, "comparison" + suffix, "figure", "image/png", $"comparison{suffix}.png", DrawComparison(raw(q.Image), raw(f), raw(flat), raw(flatFit), w, h, title, caption),
                meta("Measured image and fitted image (gain x calculated + smooth background) with the same gray scale; below, both divided by the smooth background of the measured image and slightly blurred, each with its own gray scale.", i > 0)));
            artifacts.Add(ResultStore.Write(dir, "indexed" + suffix, "figure", "image/png", $"indexed{suffix}.png", EbsdCalculation.DrawPattern(raw(flat), w, h, x.Detector, EbsdSimulation.ZoneAxes(crystal, x.Rotation, x.Detector), axis, true, title, $"measured / smooth background, slightly blurred; zone axes of candidate {i + 1}", FigureScale),
                meta("Measured image divided by its smooth background and slightly blurred, with the zone axes of the fitted orientation: they must lie on the crossings of the bands.")));
        }
        artifacts.Add(ResultStore.WriteNpy(dir, "measured", "data", "measured.npy", q.Image, [h, w], new JsonObject { ["shape"] = new JsonArray(h, w), ["dtype"] = "float64", ["description"] = "The image as read, [row][column] from the top left." }));
        artifacts.Add(ResultStore.WriteNpy(dir, "fitted", "data", "fitted.npy", fitted, [n, h, w], new JsonObject { ["shape"] = new JsonArray(n, h, w), ["dtype"] = "float64", ["description"] = "Fitted image of each candidate, in the units of the measured image. RMSE = sqrt(mean((measured - fitted)^2)) over the pixels where mask is 1." }));
        artifacts.Add(ResultStore.WriteNpy(dir, "mask", "data", "mask.npy", Array.ConvertAll(mask, x => x ? 1f : 0f), [h, w], new JsonObject { ["shape"] = new JsonArray(h, w), ["dtype"] = "float32", ["description"] = "1: pixel used in the residual, 0: not used (outside mask_circle, in the shadow of the specimen, or not a finite number)." }));
        string[] r9 = ["r11", "r12", "r13", "r21", "r22", "r23", "r31", "r32", "r33"];
        var table = new McpTable([("candidate", "integer", ""), ("rmse", "number", ""), ("correlation", "number", ""), ("gain", "number", ""), .. r9.Select(x => (x, "number", "")), ("x_mm", "number", "mm"), ("y_mm", "number", "mm"), ("z_mm", "number", "mm"), ("at_limit", "integer", "")],
            [.. fit.Candidates.Select((x, i) => (object[])[i + 1, x.Residual.Rmse, x.Residual.Correlation, x.Residual.Gain, .. rows(x.Rotation).Cast<object>(), x.Detector.DetX, x.Detector.DetY, x.Detector.DetZ, x.AtLimit ? 1 : 0])]);
        artifacts.Add(ResultStore.WriteCsv(dir, "candidates", table, "candidates.csv"));

        // 要約
        var status = fit.Status switch { EbsdOrientationFitStatus.Found => "found", EbsdOrientationFitStatus.Ambiguous => "ambiguous", _ => "not_found" };
        var summary = new JsonObject
        {
            ["crystal_id"] = q.Crystal.CrystalId,
            ["crystal_name"] = name,
            ["status"] = status,
            ["best_orientation"] = fit.Status == EbsdOrientationFitStatus.NotFound ? null : candidate(fit.Candidates[0]),
            ["background_rmse"] = fit.Residual.BackgroundRmse,
            ["pixel_count"] = fit.Residual.PixelCount,
            ["correlation_of_arbitrary_orientations"] = double.IsFinite(fit.Chance) ? fit.Chance : null,
            ["candidates"] = new JsonArray([.. fit.Candidates.Select(x => { var o = candidate(x); o["correlation"] = x.Residual.Correlation; return (JsonNode)o; })]),
            ["image_pixels"] = new JsonArray(w, h),
            ["voltage_kv"] = sim.Conditions.VoltageKeV,
            ["sample_tilt_deg"] = q.SampleTiltDeg,
            ["refine_detector"] = q.RefineDetector,
            ["detector_geometry"] = new JsonObject { ["tilt_deg"] = q.DetectorTiltDeg, ["x_mm"] = q.Conditions.Detector.DetX, ["y_mm"] = q.Conditions.Detector.DetY, ["z_mm"] = q.Conditions.Detector.DetZ, ["pixel_mm"] = q.Conditions.Detector.PixelSize, ["width_px"] = w, ["height_px"] = h, ["flip_left_right"] = q.Conditions.Detector.XMirror > 0 },
            ["shadowed_fraction"] = q.ShadowedFraction,
            ["beams_requested"] = q.Conditions.Beams, ["master_grid"] = q.Conditions.GridSize, ["incident_electrons"] = sim.Conditions.IncidentElectrons,
            ["axes"] = "rotation_row_major maps the crystal's Cartesian frame (c along Z, b in the YZ plane) to the specimen frame: Z = outward surface normal, Y = down the slope of the tilted specimen, X = Y x Z = tilt axis. surface_normal_hkl and down_tilt_uvw are the crystal plane parallel to the surface and the crystal direction down the slope, as real numbers scaled to a largest index of 1. Of the symmetrically equivalent orientations, the one with the smallest rotation angle is given.",
            ["residual_definition"] = "rmse: root mean square of measured - (gain x P x calculated + Q) over pixel_count pixels, in the gray levels of the image; P and Q are smooth functions of the position (polynomials of degree 6 and the calculated smooth background times such polynomials), P fixed by the measured image alone. background_rmse: the same without the calculated pattern. correlation: of the two images after removing their smooth parts; rmse = background_rmse x sqrt(1 - correlation^2). correlation_of_arbitrary_orientations: root mean square for random orientations. detector_geometry is the input, detector in each candidate the refined position.",
            ["elapsed_s"] = Math.Round(sw.Elapsed.TotalSeconds, 2),
        };
        string indices(double[] v) => string.Join(" ", v.Select(x => x.ToString("0.000", inv)));
        summary["text"] = $"EBSD orientation of {name} ({q.Crystal.RecordKey}): {status}. " + (fit.Status == EbsdOrientationFitStatus.NotFound ? "" : fit.Candidates[0] is var best
            ? string.Create(inv, $"Surface normal ({indices(normal(best.Rotation))}), down the slope [{indices(down(best.Rotation))}]; RMSE {best.Residual.Rmse:0.####} against {fit.Residual.BackgroundRmse:0.####} without the calculated pattern ({fit.Residual.PixelCount} pixels), correlation {best.Residual.Correlation:0.###}")
                + (n > 1 ? string.Create(inv, $", next candidate {fit.Candidates[1].Residual.Correlation:0.###}.") : ".")
                + (q.RefineDetector ? string.Create(inv, $" Detector moved by ({best.Detector.DetX - q.Conditions.Detector.DetX:0.###}, {best.Detector.DetY - q.Conditions.Detector.DetY:0.###}, {best.Detector.DetZ - q.Conditions.Detector.DetZ:0.###}) mm.") : "") : "");

        var m2 = sim.MasterPattern;
        var manifest = new JsonObject
        {
            ["schema_version"] = 1, ["job_id"] = job.Id, ["tool"] = ToolName, ["state"] = "succeeded",
            ["started_utc"] = started.ToString("O"), ["finished_utc"] = DateTime.UtcNow.ToString("O"), ["software"] = ResultStore.Software(),
            ["inputs"] = new JsonObject
            {
                ["crystal_id"] = q.Crystal.CrystalId, ["record_key"] = q.Crystal.RecordKey, ["content_sha256"] = q.Crystal.ContentSha256,
                ["source"] = q.Crystal.SourceText, ["source_sha256"] = q.Crystal.SourceSha256, ["citation"] = q.Crystal.Citation,
                ["temperature_k"] = q.Crystal.TemperatureK, ["pressure_gpa"] = q.Crystal.PressureGpa, ["handedness"] = q.Crystal.Handedness,
                ["crystal_origin"] = q.Crystal.Origin, ["image_file"] = q.ImageFile, ["image_sha256"] = q.ImageSha,
            },
            ["provenance"] = new JsonObject { ["origin"] = "user" }, // 画像は利用者のもの
            ["requested"] = q.RawArguments,
            ["effective"] = new JsonObject
            {
                ["detector_geometry"] = summary["detector_geometry"]!.DeepClone(), ["refine_detector"] = q.RefineDetector,
                ["detector_range_mm"] = new JsonObject { ["sideways"] = EbsdOrientationFit.MaxShiftX, ["vertical"] = EbsdOrientationFit.MaxShiftY, ["distance"] = Math.Min(EbsdOrientationFit.MaxShiftDistance, q.Conditions.Detector.CameraLength / 2) },
                ["voltage_kv"] = sim.Conditions.VoltageKeV, ["sample_tilt_deg"] = q.SampleTiltDeg,
                ["master_pattern"] = new JsonObject
                {
                    ["beams"] = q.Conditions.Beams, ["grid"] = m2.GridSize, ["grid_type"] = m2.GridType.ToString(), ["energies_kev"] = numbers(m2.Energies), ["depths_nm"] = numbers(m2.Depths),
                    ["incident_electrons"] = sim.Conditions.IncidentElectrons, ["thermal_diffuse_background"] = sim.Conditions.IncludeTDSBackground, ["assumed_displacements"] = string.IsNullOrEmpty(m2.AssumedB) ? null : m2.AssumedB,
                },
            },
            ["quantity"] = new JsonObject { ["residual"] = summary["residual_definition"]!.DeepClone(), ["axes"] = summary["axes"]!.DeepClone() },
            ["notes"] = new JsonArray([.. notes.Select(x => (JsonNode)x.ToJson())]),
            ["artifacts"] = new JsonArray([.. artifacts.Select(a => (JsonNode)a.ToJson())]),
        };
        return new McpJobs.Output(summary, artifacts, table, notes, manifest);
    }

    const float FigureScale = 2; // ほかの道具の図 (3) より粗く: 実測の像は雑音で PNG が縮まず、3 では図 1 枚で 1 MB を超える

    /// <summary>上の段に実測と当てはめた像 (同じ濃淡の範囲)、下の段にどちらも背景で割ったもの (それぞれの範囲)</summary>
    static byte[] DrawComparison(float[] measured, float[] fitted, float[] flat, float[] flatFitted, int w, int h, string title, string caption)
    {
        const float W = 400, pad = 6, top = 32, line = 10;
        float tw = (W - 3 * pad) / 2, k = tw / Math.Max(w, h), pw = w * k, ph = h * k;
        const float S = FigureScale;
        using var bmp = new Bitmap((int)(W * S), (int)((top + 2 * (ph + line + pad) + 14) * S), PixelFormat.Format32bppArgb);
        using var g = SaedCalculation.Begin(bmp, S);
        using var font = new Font("Segoe UI", 7.5f, GraphicsUnit.Point);
        using var small = new Font("Segoe UI", 5.5f, GraphicsUnit.Point);
        using var ink = new SolidBrush(SaedCalculation.Ink);
        using var ink2 = new SolidBrush(SaedCalculation.Ink2);
        g.DrawString(title, font, ink, 8, 5);
        g.DrawString(caption, small, ink2, 8, 19);
        void panel(int i, float[] v, string text, float[] range = null)
        {
            float x = pad + i % 2 * (tw + pad), y = top + i / 2 * (ph + line + pad);
            using (var image = EbsdCalculation.Gray(v, w, h, range)) EbsdCalculation.DrawInto(g, image, new RectangleF(x + (tw - pw) / 2, y, pw, ph));
            g.DrawString(text, small, ink2, x - 2, y + ph);
        }
        panel(0, measured, "measured");
        panel(1, fitted, "fitted", measured);
        panel(2, flat, "measured / smooth background, slightly blurred");
        panel(3, flatFitted, "fitted / smooth background, slightly blurred");
        g.DrawString("linear gray (0.5–99.5 %); fitted: the same range as measured", small, ink2, 8, bmp.Height / S - 13);
        return SaedCalculation.Png(bmp);
    }
}
