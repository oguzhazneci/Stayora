using System.ComponentModel.DataAnnotations;

namespace Stayora.Dtos.AmenityDtos;

public class UpdateAmenityDto : CreateAmenityDto
{
    [Required]
    public string AmenityId { get; set; } = string.Empty;
}