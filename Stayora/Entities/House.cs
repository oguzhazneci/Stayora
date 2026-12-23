using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Stayora.Entities;

public class House
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? HouseId { get; set; }
    public LocalizedText Title { get; set; } = new();
    public LocalizedText Description { get; set; } = new();
    [BsonRepresentation(BsonType.ObjectId)]
    public string CategoryId { get; set; } = string.Empty;
    [BsonRepresentation(BsonType.ObjectId)]
    public string DistrictId { get; set; } = string.Empty;
    [BsonRepresentation(BsonType.ObjectId)]
    public List<string> AmenityIds { get; set; } = new(); public string Address { get; set; } = string.Empty;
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
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
}