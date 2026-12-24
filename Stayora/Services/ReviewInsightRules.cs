using System.Security.Cryptography;
using System.Text;
using Stayora.Dtos.ReviewDtos;

namespace Stayora.Services;

public static class ReviewInsightRules
{
    public const int MinReviewsForPublicSummary = 2;
    public const int MaxReviewsPerAnalysis = 50;
    public const int MaxHousesPerBatch = 10;
    public const int MaxSummaryLength = 400;

    // Identifies the set of published reviews an analysis was made from; any approval, hiding or deletion changes it.
    public static string Fingerprint(IEnumerable<string> reviewIds)
    {
        var joined = string.Join(',', reviewIds.Order(StringComparer.Ordinal));
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(joined)))[..16];
    }

    public static InsightStatus Status(IReadOnlyCollection<string> publishedReviewIds, string? fingerprint)
    {
        if (fingerprint is null) return publishedReviewIds.Count == 0 ? InsightStatus.NoReviews : InsightStatus.Missing;
        return publishedReviewIds.Count > 0 && Fingerprint(publishedReviewIds) == fingerprint ? InsightStatus.Current : InsightStatus.Outdated;
    }
}