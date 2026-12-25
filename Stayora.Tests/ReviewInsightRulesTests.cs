using Stayora.Dtos.ReviewDtos;
using Stayora.Services;

namespace Stayora.Tests;

public class ReviewInsightRulesTests
{
    [Fact]
    public void Fingerprint_does_not_depend_on_order()
    {
        var first = ReviewInsightRules.Fingerprint(["b", "a", "c"]);

        Assert.Equal(first, ReviewInsightRules.Fingerprint(["c", "b", "a"]));
        Assert.Equal(16, first.Length);
        Assert.NotEqual(first, ReviewInsightRules.Fingerprint(["a", "b"]));
    }

    [Fact]
    public void Status_compares_the_saved_fingerprint_with_the_published_reviews()
    {
        string[] published = ["r1", "r2"];
        var fingerprint = ReviewInsightRules.Fingerprint(published);

        Assert.Equal(InsightStatus.NoReviews, ReviewInsightRules.Status([], null));
        Assert.Equal(InsightStatus.Missing, ReviewInsightRules.Status(published, null));
        Assert.Equal(InsightStatus.Current, ReviewInsightRules.Status(published, fingerprint));
        Assert.Equal(InsightStatus.Outdated, ReviewInsightRules.Status(["r1", "r2", "r3"], fingerprint));
        Assert.Equal(InsightStatus.Outdated, ReviewInsightRules.Status([], fingerprint));
    }
}
