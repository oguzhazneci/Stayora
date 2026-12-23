using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Microsoft.Extensions.Localization;

namespace Stayora.Localization;

public static class Countries
{
    public static readonly IReadOnlyList<string> Codes = ["TR", "IT", "DE", "GB", "FR", "ES", "NL", "BE", "CH", "AT", "PT", "GR", "IE", "SE", "NO", "DK", "PL", "US", "CA", "JP"];

    public static bool IsValid([NotNullWhen(true)] string? code) => code is not null && Codes.Contains(code);

    public static string Name(IStringLocalizer localizer, string? code)
    {
        if (string.IsNullOrWhiteSpace(code)) return "—";
        var name = localizer[$"Country.{code}"];
        return name.ResourceNotFound ? code : name.Value;
    }

    public static IEnumerable<(string Code, string Name)> Options(IStringLocalizer localizer) => Codes.Select(code => (Code: code, Name: Name(localizer, code))).OrderBy(x => x.Name, StringComparer.Create(CultureInfo.CurrentCulture, ignoreCase: true));
}