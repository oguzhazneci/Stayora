using System.ComponentModel.DataAnnotations;
using Stayora.Entities;

namespace Stayora.Dtos.DistrictDtos;

public class CreateDistrictDto
{
    [Required(ErrorMessage = "District.NameRequired")]
    [StringLength(60, ErrorMessage = "District.NameLength")]
    public string DistrictNameTr { get; set; } = string.Empty;

    [StringLength(60, ErrorMessage = "District.NameLength")]
    public string? DistrictNameEn { get; set; }

    [StringLength(60, ErrorMessage = "District.NameLength")]
    public string? DistrictNameIt { get; set; }

    [StringLength(500, ErrorMessage = "Common.DescriptionLength")]
    public string? DescriptionTr { get; set; }

    [StringLength(500, ErrorMessage = "Common.DescriptionLength")]
    public string? DescriptionEn { get; set; }

    [StringLength(500, ErrorMessage = "Common.DescriptionLength")]
    public string? DescriptionIt { get; set; }

    [Url(ErrorMessage = "Validation.Url")]
    [RegularExpression("^https://.+", ErrorMessage = "Validation.Https")]
    [StringLength(500, ErrorMessage = "Validation.UrlLength")]
    public string? ImageUrl { get; set; }

    public bool IsActive { get; set; } = true;

    public bool IsFeatured { get; set; }

    [Required(ErrorMessage = "Validation.ValueRequired")]
    [Range(0, 99, ErrorMessage = "Validation.DisplayOrderRange")]
    public int DisplayOrder { get; set; }

    public LocalizedText LocalizedName => LocalizedText.From(DistrictNameTr, DistrictNameEn, DistrictNameIt);

    public LocalizedText LocalizedDescription => LocalizedText.From(DescriptionTr, DescriptionEn, DescriptionIt);
}