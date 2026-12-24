using Stayora.Entities;

namespace Stayora.Dtos.ReviewDtos;

public enum InsightStatus { NoReviews, Missing, Outdated, Current }

public enum AnalysisOutcome { Analyzed, NotFound, NoReviews, Failed }

public record AnalysisResult(AnalysisOutcome Outcome, AiFailure? Failure = null);

public record BulkAnalysisResult(int Analyzed, int Remaining, AiFailure? StoppedBy);

public record ReviewInsightRow(string HouseId, LocalizedText Title, bool IsActive, int ReviewCount, double? Average, InsightStatus Status, DateTime? GeneratedAt);

public record ReviewInsightReviewItem(int Rating, string Comment, DateTime CreatedDate, InsightSentiment? Sentiment);

public record ReviewInsightDetail(string HouseId, LocalizedText Title, InsightStatus Status, ReviewInsight? Insight, IReadOnlyList<ReviewInsightReviewItem> Reviews);

// Shape of Gemini's answer; validated before anything is stored.
public class ReviewAnalysisAnswer
{
    public List<ReviewSentimentAnswer>? Reviews { get; set; }
    public List<TopicAnswer>? Topics { get; set; }
    public SummaryAnswer? Summary { get; set; }
}

public class ReviewSentimentAnswer
{
    public string? Id { get; set; }
    public string? Sentiment { get; set; }
}

public class TopicAnswer
{
    public string? Topic { get; set; }
    public string? Sentiment { get; set; }
    public int? Mentions { get; set; }
}

public class SummaryAnswer
{
    public string? Tr { get; set; }
    public string? En { get; set; }
    public string? It { get; set; }
}