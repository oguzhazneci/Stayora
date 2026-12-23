using Stayora.Dtos.CustomerDtos;

namespace Stayora.Models.Admin;

public static class CustomerSegmentDisplay
{
    public static readonly CustomerSegment[] All = [CustomerSegment.Vip, CustomerSegment.Regular, CustomerSegment.New, CustomerSegment.Dormant];

    public static string LabelKey(CustomerSegment segment) => $"Customer.Segment.{segment}";

    public static string HintKey(CustomerSegment segment) => $"Customer.SegmentHint.{segment}";

    public static string CssClass(CustomerSegment segment) => segment switch
    {
        CustomerSegment.Vip => "st-badge-vip",
        CustomerSegment.New => "st-badge-active",
        CustomerSegment.Dormant => "st-badge-warning",
        _ => "st-badge-passive"
    };
}