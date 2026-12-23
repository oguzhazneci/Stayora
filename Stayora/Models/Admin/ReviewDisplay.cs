using Stayora.Dtos.ReviewDtos;
using Stayora.Entities;

namespace Stayora.Models.Admin;

public static class ReviewDisplay
{

    // Hidden takes precedence over the approval status.
    public static (string LabelKey, string CssClass) Status(ReviewListItemDto review) => review switch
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