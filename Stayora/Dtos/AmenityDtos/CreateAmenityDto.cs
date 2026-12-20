using System.ComponentModel.DataAnnotations;
using Stayora.Entities;

namespace Stayora.Dtos.AmenityDtos;

public class CreateAmenityDto
{
    [Required(ErrorMessage = "Amenity.NameRequired")]
    [StringLength(40, ErrorMessage = "Amenity.NameLength")]
    public string AmenityNameTr { get; set; } = string.Empty;

    [StringLength(40, ErrorMessage = "Amenity.NameLength")]
    public string? AmenityNameEn { get; set; }

    [StringLength(40, ErrorMessage = "Amenity.NameLength")]
    public string? AmenityNameIt { get; set; }

    [Required(ErrorMessage = "Amenity.IconRequired")]
    public string? Icon { get; set; }

    public bool IsActive { get; set; } = true;

    public LocalizedText LocalizedName => LocalizedText.From(AmenityNameTr, AmenityNameEn, AmenityNameIt);
}