namespace Stayora.Dtos.AmenityDtos;

public class GetByIdAmenityDto
{
    public string AmenityId { get; set; } = string.Empty;
    public string AmenityName { get; set; } = string.Empty;
    public string? Icon { get; set; }
    public bool IsActive { get; set; }
}