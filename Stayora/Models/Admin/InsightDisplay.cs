using Stayora.Dtos.ReviewDtos;
using Stayora.Entities;

namespace Stayora.Models.Admin;

public static class InsightDisplay
{
    public static (string LabelKey, string CssClass) Status(InsightStatus status) => status switch
    {
        InsightStatus.Current => ("ReviewInsight.Status.Current", "st-badge-active"),
        InsightStatus.Outdated => ("ReviewInsight.Status.Outdated", "st-badge-warning"),
        InsightStatus.Missing => ("ReviewInsight.Status.Missing", "st-badge-passive"),
        _ => ("ReviewInsight.Status.NoReviews", "st-badge-passive")
    };

    public static string SentimentClass(InsightSentiment sentiment) => sentiment switch
    {
        InsightSentiment.Positive => "st-badge-active",
        InsightSentiment.Negative => "st-badge-danger",
        _ => "st-badge-passive"
    };
}