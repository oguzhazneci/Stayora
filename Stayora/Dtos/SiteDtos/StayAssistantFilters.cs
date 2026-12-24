namespace Stayora.Dtos.SiteDtos;

// Shape of Gemini's answer; every value is checked again when the stay list loads.
public class StayAssistantFilters
{
    public string? DistrictId { get; set; }
    public string? CategoryId { get; set; }
    public int? Guests { get; set; }
    public int? MinPrice { get; set; }
    public int? MaxPrice { get; set; }
    public List<string>? AmenityIds { get; set; }
    public string? CheckIn { get; set; }
    public string? CheckOut { get; set; }
    public double? MinRating { get; set; }
    public string? Sort { get; set; }
}