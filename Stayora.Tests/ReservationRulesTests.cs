using Stayora.Entities;
using Stayora.Services;

namespace Stayora.Tests;

public class ReservationRulesTests
{
    [Theory]
    [InlineData(ReservationStatus.Pending, ReservationStatus.Confirmed, true)]
    [InlineData(ReservationStatus.Pending, ReservationStatus.Cancelled, true)]
    [InlineData(ReservationStatus.Pending, ReservationStatus.Completed, false)]
    [InlineData(ReservationStatus.Confirmed, ReservationStatus.Completed, true)]
    [InlineData(ReservationStatus.Confirmed, ReservationStatus.Pending, false)]
    [InlineData(ReservationStatus.Completed, ReservationStatus.Cancelled, false)]
    [InlineData(ReservationStatus.Cancelled, ReservationStatus.Confirmed, false)]
    public void CanChange_follows_the_status_flow(ReservationStatus current, ReservationStatus target, bool expected)
    {
        Assert.Equal(expected, ReservationRules.CanChange(current, target));
    }

    [Fact]
    public void AwaitsCompletion_counts_the_check_out_day_itself()
    {
        var today = new DateOnly(2027, 3, 10);

        Assert.True(ReservationRules.AwaitsCompletion(ReservationStatus.Confirmed, new DateTime(2027, 3, 10), today));
        Assert.True(ReservationRules.AwaitsCompletion(ReservationStatus.Confirmed, new DateTime(2027, 3, 9), today));
        Assert.False(ReservationRules.AwaitsCompletion(ReservationStatus.Confirmed, new DateTime(2027, 3, 11), today));
        Assert.False(ReservationRules.AwaitsCompletion(ReservationStatus.Pending, new DateTime(2027, 3, 9), today));
    }

    [Theory]
    [InlineData("2027-03-01", "2027-03-05", "2027-03-03", "2027-03-10", 2)]
    [InlineData("2027-03-01", "2027-03-05", "2027-03-01", "2027-03-31", 4)]
    [InlineData("2027-02-27", "2027-03-03", "2027-03-01", "2027-03-31", 2)]
    [InlineData("2027-03-01", "2027-03-05", "2027-03-05", "2027-03-31", 0)]
    [InlineData("2027-03-10", "2027-03-12", "2027-03-01", "2027-03-05", 0)]
    public void NightsWithin_counts_only_nights_inside_the_range(string checkIn, string checkOut, string first, string last, int expected)
    {
        Assert.Equal(expected, ReservationRules.NightsWithin(DateOnly.Parse(checkIn), DateOnly.Parse(checkOut), DateOnly.Parse(first), DateOnly.Parse(last)));
    }

    [Theory]
    [InlineData(ReservationStatus.Pending, PaymentStatus.Unpaid, PaymentStatus.Unpaid)]
    [InlineData(ReservationStatus.Confirmed, PaymentStatus.Unpaid, PaymentStatus.Paid)]
    [InlineData(ReservationStatus.Completed, PaymentStatus.Paid, PaymentStatus.Paid)]
    [InlineData(ReservationStatus.Cancelled, PaymentStatus.Paid, PaymentStatus.Refunded)]
    [InlineData(ReservationStatus.Cancelled, PaymentStatus.Unpaid, PaymentStatus.Unpaid)]
    public void PaymentFor_refunds_only_what_was_paid(ReservationStatus status, PaymentStatus current, PaymentStatus expected)
    {
        Assert.Equal(expected, ReservationRules.PaymentFor(status, current));
    }
}
