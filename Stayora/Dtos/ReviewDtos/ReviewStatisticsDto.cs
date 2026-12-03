namespace Stayora.Dtos.ReviewDtos;

public class ReviewStatisticsDto
{
    public long TotalCount { get; set; }
    public long PublishedCount { get; set; }
    public long PendingCount { get; set; }
    public long HiddenCount { get; set; }
    public long Last30DaysCount { get; set; }

    // Yayındaki yorumların ortalaması; yayında yorum yoksa 0
    public double AverageRating { get; set; }

    // Puan → yayındaki yorum sayısı (1..5 hepsi bulunur, olmayanlar 0)
    public Dictionary<int, long> RatingDistribution { get; set; } = new();
}