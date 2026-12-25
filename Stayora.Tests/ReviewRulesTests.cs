using Stayora.Entities;
using Stayora.Services;

namespace Stayora.Tests;

public class ReviewRulesTests
{
    [Theory]
    [InlineData(ReviewStatus.Pending, ReviewStatus.Approved, true)]
    [InlineData(ReviewStatus.Pending, ReviewStatus.Rejected, true)]
    [InlineData(ReviewStatus.Rejected, ReviewStatus.Approved, true)]
    [InlineData(ReviewStatus.Approved, ReviewStatus.Rejected, false)]
    [InlineData(ReviewStatus.Approved, ReviewStatus.Pending, false)]
    public void CanChange_allows_reversing_a_rejection_but_not_an_approval(ReviewStatus current, ReviewStatus target, bool expected)
    {
        Assert.Equal(expected, ReviewRules.CanChange(current, target));
    }

    [Fact]
    public void Only_approved_reviews_can_be_hidden_or_shown()
    {
        Assert.True(ReviewRules.CanChangeVisibility(ReviewStatus.Approved));
        Assert.False(ReviewRules.CanChangeVisibility(ReviewStatus.Pending));
        Assert.False(ReviewRules.CanChangeVisibility(ReviewStatus.Rejected));
    }

    [Theory]
    [InlineData(ReservationStatus.Completed, false, true)]
    [InlineData(ReservationStatus.Completed, true, false)]
    [InlineData(ReservationStatus.Confirmed, false, false)]
    [InlineData(ReservationStatus.Cancelled, false, false)]
    public void A_reservation_gets_one_review_after_the_stay(ReservationStatus status, bool hasReview, bool expected)
    {
        Assert.Equal(expected, ReviewRules.CanBeReviewed(status, hasReview));
    }
}
