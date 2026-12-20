using Stayora.Entities;

namespace Stayora.Dtos.HouseDtos;

public class CreateHouseDto
{
    public string TitleTr { get; set; } = string.Empty;
    public string? TitleEn { get; set; }
    public string? TitleIt { get; set; }
    public string? DescriptionTr { get; set; }
    public string? DescriptionEn { get; set; }
    public string? DescriptionIt { get; set; }
    public string CategoryId { get; set; } = string.Empty;
    public string DistrictId { get; set; } = string.Empty;
    public List<string> AmenityIds { get; set; } = new();
    public string Address { get; set; } = string.Empty;
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public decimal PricePerNight { get; set; }
    public int GuestCapacity { get; set; }
    public int BedroomCount { get; set; }
    public int BedCount { get; set; }
    public int BathroomCount { get; set; }
    public int SquareMeters { get; set; }
    public string? ImageUrl { get; set; }
    public List<string> Images { get; set; } = new();
    public bool IsActive { get; set; } = true;
    public bool IsFeatured { get; set; }

    public LocalizedText LocalizedTitle => LocalizedText.From(TitleTr, TitleEn, TitleIt);

    public LocalizedText LocalizedDescription => LocalizedText.From(DescriptionTr, DescriptionEn, DescriptionIt);
}