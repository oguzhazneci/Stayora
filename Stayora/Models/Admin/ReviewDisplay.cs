using Stayora.Dtos.ReviewDtos;
using Stayora.Entities;

namespace Stayora.Models.Admin;

public static class ReviewDisplay
{

    // Rozet metni ve CSS sınıfı. Gizlilik onay durumundan önce gelir.
    public static (string LabelKey, string CssClass) Status(ResultReviewDto review) => review switch
    {
        { IsActive: false } => ("Review.Status.Hidden", "st-badge-passive"),
        { Status: ReviewStatus.Approved } => ("Review.Status.Published", "st-badge-active"),
        { Status: ReviewStatus.Pending } => ("Review.Status.Pending", "st-badge-warning"),
        { Status: ReviewStatus.Rejected } => ("Review.Status.Rejected", "st-badge-danger"),
        _ => ("Review.Status.Unknown", "st-badge-passive")
    };

    public static string Date(DateTime utc)
    {
        var local = TurkeyTime.FromUtc(utc);
        return $"{local:d MMM yyyy}, {local:t}";
    }
}