using System.Globalization;

namespace ReciPro;

// 261212Ch 追加。CBED、SAED、HAADF の厚さ、HRTEM の厚さとデフォーカスに共通。
internal static class ParameterSeries
{
    // 261212Ch 追加。.NET 11 の (decimal)4.3d には二進の端数が残る。入力を再現する最短の十進表記を使う。
    internal static decimal AsDecimal(double value) =>
        decimal.Parse(value.ToString("R", CultureInfo.InvariantCulture), NumberStyles.Float, CultureInfo.InvariantCulture);
}
