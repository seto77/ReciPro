using System.Buffers.Binary;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;

namespace ReciPro;

/// <summary>270101Cl 追加: 実測の EBSD 像を読めない理由と直し方</summary>
internal sealed class EbsdImageException(string code, string message, string suggestion, Exception inner) : Exception(message, inner)
{
    public string Code { get; } = code;
    public string Suggestion { get; } = suggestion;
}

/// <summary>270101Cl 追加: 実測の EBSD 像への方位の当てはめ (<see cref="EbsdOrientationFit"/>) の入力と結果の扱い。MCP の fit_ebsd_orientation とマクロの EBSD.FitOrientation が共に使う</summary>
internal static class EbsdMeasuredPattern
{
    const int MinPixels = 64, MaxPixels = 2048;
    /// <summary>画像ファイルの大きさの上限</summary>
    public const int MaxBytes = 32 << 20;

    /// <summary>画像ファイルの中身から画素の値 (行優先、左上から)。TIFF は元のビット数のまま、ほかは 8 ビットの灰色。画素を展開する前に大きさを確かめ、
    /// 黙って読むと別の像になるもの (複数ページ・明暗の逆・向きの指定・透明・色付き・中身の壊れたもの) は断る</summary>
    public static (double[] Values, int Width, int Height) Decode(byte[] bytes)
    {
        static EbsdImageException fail(string code, string message, string suggestion = null, Exception inner = null) => new(code, message, suggestion, inner);
        static EbsdImageException format(string what) => fail("IMAGE_FORMAT", $"The image {what}.", "Save the pattern alone as an upright grayscale TIFF (8 or 16 bits, black is zero) or 8-bit PNG, and use that file.");
        static void check(long w, long h)
        {
            if (Math.Min(w, h) < MinPixels || Math.Max(w, h) > MaxPixels)
                throw fail("IMAGE_SIZE", $"Each side of the image must have {MinPixels} to {MaxPixels} pixels.", Math.Max(w, h) > MaxPixels ? "Bin the image, and give the pixel size of the binned image." : null); // 大きさは返さない (利用者のファイルの中身)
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
        catch (Exception e) when (e is not EbsdImageException) // 壊れたファイル (GDI+ は OutOfMemoryException で知らせることがある)・読めない圧縮
        {
            throw fail("IMAGE_UNREADABLE", "The image cannot be read: the file is damaged, or its type or compression is not supported.", inner: e);
        }
    }

    /// <summary>円の中の画素 (左上の画素の中心が (0, 0))。像の 1 割に満たなければ null</summary>
    public static bool[] Circle(int width, int height, double col, double row, double radius)
    {
        var inside = new bool[width * height];
        for (int i = 0; i < inside.Length; i++) inside[i] = Math.Pow(i % width - col, 2) + Math.Pow(i / width - row, 2) <= radius * radius;
        return inside.Count(v => v) < inside.Length / 10 ? null : inside;
    }

    /// <summary>パターン中心 (像の左端・上端からの割合) と距離から、検出器の中心の位置 [mm] を求める</summary>
    /// <param name="flip">false = 検出器から試料を見た向きの像、true = その左右を反転した像</param>
    public static (double X, double Y, double Z) DetectorCenter(double xFraction, double yFraction, double distanceMm, double pixelMm, int width, int height, double detectorTiltDeg, bool flip)
    {
        double u = (xFraction - 0.5) * width * pixelMm, v = (yFraction - 0.5) * height * pixelMm;
        return EbsdDetectorGeometry.FromPatternCenter(flip ? u : -u, v, distanceMm, detectorTiltDeg * Math.PI / 180); // EbsdDetectorGeometry.GetPatternCenter の逆
    }

    /// <summary><see cref="DetectorCenter"/> の逆: パターン中心 (像の左端・上端からの割合) と距離 [mm]</summary>
    public static (double XFraction, double YFraction, double DistanceMm) PatternCenter(EbsdDetectorGeometry d)
        => d.GetPatternCenter() is var (col, row, distance) ? ((col + 0.5) / d.WidthPx, (row + 0.5) / d.HeightPx, distance) : default;

    /// <summary>結果を使う前に利用者が知っておくべきこと。MCP は説明の文にして返し、マクロは記号のまま返す</summary>
    public static IEnumerable<string> Warnings(EbsdOrientationFit fit, double[] image)
    {
        if (fit.Status != EbsdOrientationFitStatus.NotFound)
        {
            if (fit.Lead < EbsdOrientationFit.MinLead) yield return "EBSD_ORIENTATION_AMBIGUOUS";
            if (fit.Significance <= fit.RequiredSignificance) yield return "EBSD_FIT_NOT_CLEAR";
            if (fit.Candidates[0].AtLimit) yield return "EBSD_DETECTOR_AT_LIMIT";
        }
        var mask = fit.Residual.Used; // 呼ぶたびに全部の画素の配列を作るので、1 回だけ
        var used = image.Where((_, i) => mask[i]).ToArray();
        var top = used.Max();
        if (used.Count(x => x == top) > 0.01 * used.Length) yield return "IMAGE_SATURATED";
    }
}
