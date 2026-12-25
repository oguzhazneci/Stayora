using Stayora.Dtos.ReservationDtos;
using Stayora.Entities;
using Stayora.Services;

namespace Stayora.Tests;

public class ExportRulesTests
{
    private static ReservationListItemDto Stay(string checkIn, string checkOut, ReservationStatus status, decimal total) => new() { ReservationId = "665f1c2b9a1e4b0012345678", CheckInDate = DateTime.Parse(checkIn), CheckOutDate = DateTime.Parse(checkOut), Status = status, TotalPrice = total };

    [Fact]
    public void MonthlySummary_groups_by_check_out_month_in_order()
    {
        var rows = MonthlySummary.Build(
        [
            Stay("2027-04-03", "2027-04-06", ReservationStatus.Confirmed, 300),
            Stay("2027-02-27", "2027-03-02", ReservationStatus.Completed, 300),
            Stay("2027-03-10", "2027-03-14", ReservationStatus.Completed, 400),
            Stay("2027-03-20", "2027-03-22", ReservationStatus.Cancelled, 200),
            Stay("2027-03-25", "2027-03-27", ReservationStatus.Pending, 200)
        ]);

        Assert.Equal(2, rows.Count);
        Assert.Equal(new MonthlySummaryRow(new DateOnly(2027, 3, 1), 2, 7, 700, 0, 1), rows[0]);
        Assert.Equal(new MonthlySummaryRow(new DateOnly(2027, 4, 1), 0, 0, 0, 300, 0), rows[1]);
    }

    [Theory]
    [InlineData("665f1c2b9a1e4b0012345678", "SY-12345678")]
    [InlineData("665f1c2b9a1e4b00abcdef12", "SY-ABCDEF12")]
    public void Reference_uses_the_last_eight_characters_of_the_id(string id, string expected)
    {
        Assert.Equal(expected, ReservationReference.For(id));
    }

    [Theory]
    [InlineData("it", "TR", "it")]
    [InlineData("en", "IT", "en")]
    [InlineData(null, "TR", "tr")]
    [InlineData(null, "IT", "it")]
    [InlineData(null, "DE", "en")]
    [InlineData("de", null, "en")]
    public void GuestLanguage_prefers_the_booking_language_then_the_country(string? language, string? country, string expected)
    {
        Assert.Equal(expected, GuestLanguage.Resolve(language, country));
    }
}
