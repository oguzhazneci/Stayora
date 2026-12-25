using Stayora.Dtos;
using Stayora.Services;

namespace Stayora.Tests;

public class TranslationRulesTests
{
    [Fact]
    public void Normalize_keeps_only_safe_keys_with_text()
    {
        var sources = TranslationRules.Normalize(
        [
            new("Title", "  Kanal manzaralı loft  ", 80),
            new("Title", "Tekrar", 80),
            new("Description", "   ", null),
            new("Bad-Key", "Metin", null),
            new("<script>", "Metin", null),
            new(null, "Metin", null),
            new("Long", new string('a', TranslationRules.MaxTextLength + 1), null),
            new("Name", "Brera", 5000)
        ]);

        Assert.Equal(2, sources.Count);
        Assert.Equal(new TranslationSource("Title", "Kanal manzaralı loft", 80), sources[0]);
        Assert.Equal(new TranslationSource("Name", "Brera", TranslationRules.MaxTextLength), sources[1]);
    }

    [Fact]
    public void Normalize_limits_the_number_of_items()
    {
        var items = Enumerable.Range(1, 15).Select(i => new TranslationRequestItem($"Field{(char)('A' + i)}", "Metin", null));

        Assert.Equal(TranslationRules.MaxItems, TranslationRules.Normalize(items).Count);
    }

    [Fact]
    public void Accept_drops_answers_for_unknown_keys_and_incomplete_answers()
    {
        TranslationSource[] sources = [new("Title", "Loft", 80), new("Description", "Açıklama", 1000)];

        var accepted = TranslationRules.Accept(sources, [new("Title", " Loft ", " Loft "), new("Description", "Description", ""), new("Other", "x", "y")]);

        Assert.Equal(new TranslatedText("Title", "Loft", "Loft"), Assert.Single(accepted));
    }
}
