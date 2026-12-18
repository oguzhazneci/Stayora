using System.ComponentModel.DataAnnotations;

namespace Stayora.Dtos.AmenityDtos;

public class UpdateAmenityDto
{
    [Required]
    public string AmenityId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Olanak adı zorunludur.")]
    [StringLength(40, ErrorMessage = "Olanak adı en fazla {1} karakter olabilir.")]
    public string AmenityName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Lütfen bir ikon seçin.")]
    public string? Icon { get; set; }

    public bool IsActive { get; set; }
}