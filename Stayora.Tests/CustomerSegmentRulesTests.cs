using Microsoft.Extensions.Options;
using Stayora.Dtos.CustomerDtos;
using Stayora.Services;
using Stayora.Settings;

namespace Stayora.Tests;

public class CustomerSegmentRulesTests
{
    private static readonly DateTime Today = new(2027, 3, 10);
    private readonly CustomerSegmentRules _rules = new(Options.Create(new CustomerSegmentSettings { VipMinSpent = 3000, VipMaxDaysSinceStay = 365, DormantDaysSinceStay = 180 }));

    [Fact]
    public void A_customer_without_a_completed_stay_is_new()
    {
        Assert.Equal(CustomerSegment.New, _rules.Classify(0, null, Today));
    }

    [Theory]
    [InlineData(3000, 200, CustomerSegment.Vip)]
    [InlineData(3000, 365, CustomerSegment.Vip)]
    [InlineData(3000, 366, CustomerSegment.Dormant)]
    [InlineData(2999, 200, CustomerSegment.Dormant)]
    [InlineData(100, 180, CustomerSegment.Regular)]
    [InlineData(100, 181, CustomerSegment.Dormant)]
    [InlineData(100, 10, CustomerSegment.Regular)]
    public void Classify_lets_vip_win_over_dormant_inside_the_vip_window(int totalSpent, int daysSinceStay, CustomerSegment expected)
    {
        Assert.Equal(expected, _rules.Classify(totalSpent, Today.AddDays(-daysSinceStay), Today));
    }
}
