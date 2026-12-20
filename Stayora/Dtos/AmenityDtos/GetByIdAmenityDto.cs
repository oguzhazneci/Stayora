using Stayora.Entities;

namespace Stayora.Dtos.AmenityDtos;

public class GetByIdAmenityDto
{
    public string AmenityId { get; set; } = string.Empty;
    public LocalizedText AmenityName { get; set; } = new();
    public string? Icon { get; set; }
    public bool IsActive { get; set; }
}