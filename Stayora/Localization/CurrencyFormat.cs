using System.Globalization;

namespace Stayora.Localization;

public static class CurrencyFormat
{
    public static string Euro(decimal amount)
    {
        var format = (NumberFormatInfo)CultureInfo.CurrentCulture.NumberFormat.Clone();
        format.CurrencySymbol = "€";
        return amount.ToString("C0", format);
    }
}