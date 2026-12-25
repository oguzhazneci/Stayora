using Stayora.Infrastructure;

namespace Stayora.Tests;

public class TextExcerptTests
{
    [Fact]
    public void Short_text_is_returned_with_whitespace_collapsed()
    {
        Assert.Equal("a b c", TextExcerpt.Create("a  b\n c", 160));
    }

    [Fact]
    public void Long_text_is_cut_at_a_word_and_marked()
    {
        Assert.Equal("one two…", TextExcerpt.Create("one two three four", 10));
    }

    [Fact]
    public void A_single_long_word_is_cut_to_the_limit()
    {
        var excerpt = TextExcerpt.Create("abcdefghijklmno", 10);

        Assert.Equal("abcdefghi…", excerpt);
        Assert.Equal(10, excerpt.Length);
    }
}
