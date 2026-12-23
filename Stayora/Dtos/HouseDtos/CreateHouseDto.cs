using System.ComponentModel.DataAnnotations;
using Stayora.Entities;

namespace Stayora.Dtos.HouseDtos;

public class CreateHouseDto
{
    public const int MaxImages = 10;
    [Required(ErrorMessage = "House.TitleRequired")]
    [StringLength(80, ErrorMessage = "House.TitleLength")]
    public string TitleTr { get; set; } = string.Empty;

    [StringLength(80, ErrorMessage = "House.TitleLength")]
    public string? TitleEn { get; set; }

    [StringLength(80, ErrorMessage = "House.TitleLength")]
    public string? TitleIt { get; set; }

    [StringLength(1000, ErrorMessage = "Common.DescriptionLength")]
    public string? DescriptionTr { get; set; }

    [StringLength(1000, ErrorMessage = "Common.DescriptionLength")]
    public string? DescriptionEn { get; set; }

    [StringLength(1000, ErrorMessage = "Common.DescriptionLength")]
    public string? DescriptionIt { get; set; }

    [Required(ErrorMessage = "House.CategoryRequired")]
    public string CategoryId { get; set; } = string.Empty;

    [Required(ErrorMessage = "House.DistrictRequired")]
    public string DistrictId { get; set; } = string.Empty;

    public List<string> AmenityIds { get; set; } = new();

    [Required(ErrorMessage = "House.AddressRequired")]
    [StringLength(150, ErrorMessage = "House.AddressLength")]
    public string Address { get; set; } = string.Empty;

    [Range(-90, 90, ErrorMessage = "Validation.Range")]
    public double? Latitude { get; set; }

    [Range(-180, 180, ErrorMessage = "Validation.Range")]
    public double? Longitude { get; set; }

    [Required(ErrorMessage = "Validation.ValueRequired")]
    [Range(10, 10000, ErrorMessage = "Validation.Range")]
    public decimal? PricePerNight { get; set; }

    [Required(ErrorMessage = "Validation.ValueRequired")]
    [Range(1, 16, ErrorMessage = "Validation.Range")]
    public int? GuestCapacity { get; set; }

    [Required(ErrorMessage = "Validation.ValueRequired")]
    [Range(1, 10, ErrorMessage = "Validation.Range")]
    public int? BedroomCount { get; set; }

    [Required(ErrorMessage = "Validation.ValueRequired")]
    [Range(1, 20, ErrorMessage = "Validation.Range")]
    public int? BedCount { get; set; }

    [Required(ErrorMessage = "Validation.ValueRequired")]
    [Range(1, 10, ErrorMessage = "Validation.Range")]
    public int? BathroomCount { get; set; }

    [Required(ErrorMessage = "Validation.ValueRequired")]
    [Range(10, 1000, ErrorMessage = "Validation.Range")]
    public int? SquareMeters { get; set; }

    public List<string> Images { get; set; } = new();
    public bool IsActive { get; set; } = true;
    public bool IsFeatured { get; set; }

    public LocalizedText LocalizedTitle => LocalizedText.From(TitleTr, TitleEn, TitleIt);

    public LocalizedText LocalizedDescription => LocalizedText.From(DescriptionTr, DescriptionEn, DescriptionIt);
}