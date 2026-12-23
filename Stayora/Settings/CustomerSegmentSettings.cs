using System.ComponentModel.DataAnnotations;

namespace Stayora.Settings;

public class CustomerSegmentSettings
{
    [Range(1, 1_000_000)] public int VipMinSpent { get; set; }
    [Range(1, 3650)] public int VipMaxDaysSinceStay { get; set; }
    [Range(1, 3650)] public int DormantDaysSinceStay { get; set; }
}