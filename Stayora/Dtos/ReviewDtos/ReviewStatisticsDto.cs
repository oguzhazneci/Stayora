namespace Stayora.Dtos.ReviewDtos;

public class ReviewStatisticsDto
{
    public const int RecentDays = 30;

    public long TotalCount { get; init; }
    public long PendingCount { get; init; }
    public long HiddenCount { get; init; }
    public long NewInRecentDays { get; init; }
    public RatingSummary Published { get; init; } = RatingSummary.From([]);
    public RatingSummary PublishedInRecentDays { get; init; } = RatingSummary.From([]);
}