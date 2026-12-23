using Stayora.Entities;

namespace Stayora.Services;

public static class ReviewRules
{
    private static readonly Dictionary<ReviewStatus, ReviewStatus[]> Transitions = new()
    {
        [ReviewStatus.Pending] = [ReviewStatus.Approved, ReviewStatus.Rejected],
        // A rejection can be reversed; an approved review is hidden instead of rejected.
        [ReviewStatus.Rejected] = [ReviewStatus.Approved],
        [ReviewStatus.Approved] = []
    };

    public static IReadOnlyList<ReviewStatus> NextStatuses(ReviewStatus current) => Transitions.TryGetValue(current, out var next) ? next : [];

    public static bool CanChange(ReviewStatus current, ReviewStatus target) => NextStatuses(current).Contains(target);

    public static bool CanChangeVisibility(ReviewStatus status) => status == ReviewStatus.Approved;

    public static bool CanBeReviewed(ReservationStatus status, bool hasReview) => status == ReservationStatus.Completed && !hasReview;
}