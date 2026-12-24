namespace Stayora.Dtos.ReviewDtos;

public record RatingSummary(IReadOnlyDictionary<int, long> Distribution)
{
    public const int PositiveMinRating = 4;
    public const int WeightedPriorCount = 5;

    // Bayesian average: pulls items with few reviews towards the overall average, so one 5-star review does not outrank many good ones.
    public static double Weighted(double? average, long count, double overallAverage) => (count * (average ?? 0) + WeightedPriorCount * overallAverage) / (count + WeightedPriorCount);
    public static RatingSummary From(IEnumerable<(int Rating, long Count)> groups)
    {
        var distribution = Enumerable.Range(1, 5).ToDictionary(rating => rating, _ => 0L);
        foreach (var (rating, count) in groups) if (distribution.ContainsKey(rating)) distribution[rating] = count;
        return new RatingSummary(distribution);
    }

    public long Count => Distribution.Values.Sum();

    public long PositiveCount => Distribution.Where(x => x.Key >= PositiveMinRating).Sum(x => x.Value);

    public double? Average => Count == 0 ? null : Math.Round(Distribution.Sum(x => x.Key * (double)x.Value) / Count, 1, MidpointRounding.AwayFromZero);

    public double? PositiveRatio => Count == 0 ? null : (double)PositiveCount / Count;
}