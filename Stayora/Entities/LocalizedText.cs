using System.Globalization;
using MongoDB.Bson.Serialization.Attributes;

namespace Stayora.Entities;

public class LocalizedText
{
    public string Tr { get; set; } = string.Empty;

    [BsonIgnoreIfNull]
    public string? En { get; set; }

    [BsonIgnoreIfNull]
    public string? It { get; set; }

    public bool NeedsTranslation => !string.IsNullOrWhiteSpace(Tr) && (string.IsNullOrWhiteSpace(En) || string.IsNullOrWhiteSpace(It));

    public string Get(string language)
    {
        var value = language switch { "en" => En, "it" => It, _ => Tr };
        return string.IsNullOrWhiteSpace(value) ? Tr : value;
    }

    public override string ToString() => Get(CultureInfo.CurrentUICulture.TwoLetterISOLanguageName);

    public static LocalizedText From(string? tr, string? en, string? it) => new() { Tr = tr?.Trim() ?? string.Empty, En = Clean(en), It = Clean(it) };

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}