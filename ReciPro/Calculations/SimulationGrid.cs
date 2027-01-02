using MathNet.Numerics; // Complex.MagnitudeSquared (270102Cl)
using System.Globalization;

namespace ReciPro;

// 261218Cl 変更: 作者のスタイルに合わせ、計算の点の集まり (CBED の入射方向の格子と、厚さ・デフォーカスの系列) を 1 つのファイルに。
// 旧 CbedGrid.cs と ParameterSeries.cs。本文は変えていない

// 261212Ch 追加。画面、マクロ、MCP で格子点と入射方向の符号を統一する。
internal static class CbedGrid
{
    internal const int MaxDivision = 600;
    internal const long MaxAmplitudeBytes = 2L << 30;

    // 261212Ch 追加。結晶座標は X 右、Y 上、Z 手前。画像の行番号は下向き。
    internal static Vector3DBase[] Directions(int division, double semiAngleRad)
    {
        double sin = Math.Sin(semiAngleRad), radius = division / 2.0;
        var dirs = new Vector3DBase[checked(division * division)];
        for (int h = 0; h < division; h++)
            for (int w = 0; w < division; w++)
            {
                var x = (w - radius + 0.5) / (radius - 0.5) * sin;
                var y = -(h - radius + 0.5) / (radius - 0.5) * sin;
                dirs[h * division + w] = new Vector3DBase(x, y, -Math.Sqrt(1 - x * x - y * y));
            }
        return dirs;
    }

    /// <summary>方向の正方格子 (一辺 div) の i 番目が円の中か (<see cref="BetheMethod"/> の CbedInside と同じ式)</summary>
    // 270102Cl 移動: ReciPro/Mcp/CbedCalculation.cs から (本文は不変)
    internal static bool Inside(int i, int div)
    {
        double r = div / 2.0, x = i % div - r + 0.5, y = i / div - r + 0.5;
        return x * x + y * y <= r * r;
    }

    // 270102Cl 追加。円盤 1 枚の強度 |ψ_g|² (ほかの円盤との重なりを足す前)。並びは Directions と同じで、円の外は NaN。平均と最大は円の中だけ。マクロと MCP で共通。
    internal static (double[] Values, double Mean, double Max) Intensity(BetheMethod.CBED_Disk disk, int div)
    {
        var values = new double[div * div];
        double sum = 0, max = 0;
        int count = 0;
        for (int i = 0; i < values.Length; i++)
        {
            if (!Inside(i, div)) { values[i] = double.NaN; continue; }
            var v = values[i] = disk.RawAmplitudes[i].MagnitudeSquared();
            sum += v; count++;
            if (v > max) max = v;
        }
        return (values, sum / count, max);
    }

    // 261212Ch 追加。方向ごとの振幅、円盤の生の振幅と重なりを足した振幅、出力用 float32。
    internal static long AmplitudeBytes(int beams, int points, int directions, int division) =>
        16L * beams * points * (directions + 2L * division * division) + 4L * beams * points * division * division;
}

// 261212Ch 追加。CBED、SAED、HAADF の厚さ、HRTEM の厚さとデフォーカスに共通。
internal static class ParameterSeries
{
    // 261212Ch 追加。.NET 11 の (decimal)4.3d には二進の端数が残る。入力を再現する最短の十進表記を使う。
    internal static decimal AsDecimal(double value) =>
        decimal.Parse(value.ToString("R", CultureInfo.InvariantCulture), NumberStyles.Float, CultureInfo.InvariantCulture);
}
