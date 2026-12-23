using Microsoft.Extensions.Options;
using Stayora.Dtos.CustomerDtos;
using Stayora.Settings;

namespace Stayora.Services;

public class CustomerSegmentRules(IOptions<CustomerSegmentSettings> options)
{
    public CustomerSegment Classify(decimal totalSpent, DateTime? lastStayDate, DateTime today)
    {
        if (lastStayDate is not { } lastStay) return CustomerSegment.New;

        var settings = options.Value;
        var daysSinceStay = (today.Date - lastStay.Date).Days;

        // VIP wins over Dormant: a high spender keeps VIP status until the VIP window closes.
        if (totalSpent >= settings.VipMinSpent && daysSinceStay <= settings.VipMaxDaysSinceStay) return CustomerSegment.Vip;
        return daysSinceStay > settings.DormantDaysSinceStay ? CustomerSegment.Dormant : CustomerSegment.Regular;
    }
}