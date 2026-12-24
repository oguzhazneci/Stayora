using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Stayora.Entities;

namespace Stayora.Dtos.SiteDtos;

public class StayCardDto
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string HouseId { get; set; } = string.Empty;

    [BsonRepresentation(BsonType.ObjectId)]
    public string DistrictId { get; set; } = string.Empty;

    [BsonRepresentation(BsonType.ObjectId)]
    public string CategoryId { get; set; } = string.Empty;

    public LocalizedText Title { get; set; } = new();
    public LocalizedText? DistrictName { get; set; }
    public LocalizedText? CategoryName { get; set; }
    public decimal PricePerNight { get; set; }
    public int GuestCapacity { get; set; }
    public int BedroomCount { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsFeatured { get; set; }
    public DateTime CreatedDate { get; set; }
    public double? RatingAverage { get; set; }
    public int ReviewCount { get; set; }
}