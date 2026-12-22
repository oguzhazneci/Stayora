using Stayora.Entities;
namespace Stayora.Dtos.DistrictDtos;

public class ResultDistrictDto
{
    public string DistrictId { get; set; } = string.Empty;
    public LocalizedText DistrictName { get; set; } = new();
    public LocalizedText Description { get; set; } = new();
    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; }
    public bool IsFeatured { get; set; }
    public int DisplayOrder { get; set; }
    public int HouseCount { get; set; }
    public decimal AveragePrice { get; set; }
    public decimal Revenue { get; set; }
}