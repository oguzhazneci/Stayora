namespace Stayora.Infrastructure;

public static class TextExcerpt
{
    // Search engines show roughly 155-160 characters of a meta description; cutting at a word keeps it readable.
    public static string Create(string text, int maxLength = 160)
    {
        var plain = string.Join(' ', text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        if (plain.Length <= maxLength) return plain;

        var cut = plain.LastIndexOf(' ', maxLength - 1);
        return $"{plain[..(cut > 0 ? cut : maxLength - 1)]}…";
    }
}
