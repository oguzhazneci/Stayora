using System.ComponentModel.DataAnnotations;

namespace Stayora.Dtos.DistrictDtos;

public class UpdateDistrictDto : CreateDistrictDto
{
    [Required]
    public string DistrictId { get; set; } = string.Empty;
}