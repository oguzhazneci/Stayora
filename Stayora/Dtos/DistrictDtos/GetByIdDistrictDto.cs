using Stayora.Entities;
namespace Stayora.Dtos.DistrictDtos;

public class GetByIdDistrictDto
{
    public string DistrictId { get; set; } = string.Empty;
    public LocalizedText DistrictName { get; set; } = new();
    public LocalizedText Description { get; set; } = new();
    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; }
    public bool IsFeatured { get; set; }
    public int DisplayOrder { get; set; }
}