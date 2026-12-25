using System.Text.RegularExpressions;
using Stayora.Dtos;

namespace Stayora.Services;

public record TranslationSource(string Key, string Text, int MaxLength);

public static partial class TranslationRules
{
    public const int MaxItems = 10;
    public const int MaxTextLength = 1000;

    // Keys are form field names sent by the browser; anything else is dropped before it reaches the prompt.
    public static IReadOnlyList<TranslationSource> Normalize(IEnumerable<TranslationRequestItem>? items)
    {
        if (items is null) return [];
        return items.Where(x => x.Key is not null && KeyPattern().IsMatch(x.Key) && !string.IsNullOrWhiteSpace(x.Text) && x.Text.Trim().Length <= MaxTextLength).DistinctBy(x => x.Key).Take(MaxItems).Select(x => new TranslationSource(x.Key!, x.Text!.Trim(), Math.Clamp(x.MaxLength ?? MaxTextLength, 1, MaxTextLength))).ToList();
    }

    // Only answers for requested keys, with both languages filled, are passed on to the form.
    public static IReadOnlyList<TranslatedText> Accept(IReadOnlyList<TranslationSource> sources, IEnumerable<TranslatedText>? answers)
    {
        if (answers is null) return [];
        var requested = sources.Select(x => x.Key).ToHashSet();
        return answers.Where(x => requested.Contains(x.Key) && !string.IsNullOrWhiteSpace(x.En) && !string.IsNullOrWhiteSpace(x.It)).DistinctBy(x => x.Key).Select(x => x with { En = x.En.Trim(), It = x.It.Trim() }).ToList();
    }

    [GeneratedRegex("^[A-Za-z]{1,40}$")]
    private static partial Regex KeyPattern();
}
