using Stayora.Dtos.SiteDtos;
using Stayora.Services;

namespace Stayora.Tests;

public class StayDateRulesTests
{
    private static readonly DateOnly Today = new(2027, 3, 10);

    [Fact]
    public void No_dates_is_not_a_problem()
    {
        var result = StayDateRules.Validate(null, null, Today);

        Assert.Null(result.Problem);
        Assert.Null(result.CheckIn);
        Assert.Null(result.CheckOut);
    }

    [Theory]
    [InlineData(0, null, DateProblem.Incomplete)]
    [InlineData(-1, 2, DateProblem.Past)]
    [InlineData(5, 5, DateProblem.Order)]
    [InlineData(5, 4, DateProblem.Order)]
    [InlineData(0, 31, DateProblem.TooLong)]
    [InlineData(366, 368, DateProblem.TooFar)]
    public void Invalid_dates_report_the_first_problem(int checkInOffset, int? checkOutOffset, DateProblem expected)
    {
        var result = StayDateRules.Validate(Today.AddDays(checkInOffset), checkOutOffset is { } offset ? Today.AddDays(offset) : null, Today);

        Assert.Equal(expected, result.Problem);
        Assert.Null(result.CheckIn);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(0, 30)]
    [InlineData(365, 367)]
    public void Valid_dates_are_returned_unchanged(int checkInOffset, int checkOutOffset)
    {
        var result = StayDateRules.Validate(Today.AddDays(checkInOffset), Today.AddDays(checkOutOffset), Today);

        Assert.Null(result.Problem);
        Assert.Equal(Today.AddDays(checkInOffset), result.CheckIn);
        Assert.Equal(Today.AddDays(checkOutOffset), result.CheckOut);
    }

    [Theory]
    [InlineData(15, 17, false)]
    [InlineData(8, 10, false)]
    [InlineData(14, 16, true)]
    [InlineData(9, 11, true)]
    [InlineData(11, 13, true)]
    public void Overlaps_uses_half_open_stays(int checkInDay, int checkOutDay, bool expected)
    {
        BookedRange[] booked = [new(new DateOnly(2027, 3, 10), new DateOnly(2027, 3, 15))];

        Assert.Equal(expected, StayDateRules.Overlaps(new DateOnly(2027, 3, checkInDay), new DateOnly(2027, 3, checkOutDay), booked));
    }
}
