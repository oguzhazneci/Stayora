namespace Stayora.Dtos.CustomerDtos;

public enum CustomerStatusFilter { All, Active, Passive }

public enum CustomerSort { Name, TotalSpent, LastStay, Registered }

public class CustomerListQuery
{
    public string? Search { get; set; }
    public string? Country { get; set; }
    public CustomerSegment? Segment { get; set; }
    public CustomerStatusFilter Status { get; set; }
    public CustomerSort Sort { get; set; }

    public bool HasFilters => !string.IsNullOrWhiteSpace(Search) || Country is not null || Segment is not null || Status != CustomerStatusFilter.All;
}