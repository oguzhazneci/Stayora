using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Stayora.Entities;

namespace Stayora.Dtos.HouseDtos;

public class HouseListItemDto
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string HouseId { get; set; } = string.Empty;
    public LocalizedText Title { get; set; } = new();
    public LocalizedText? CategoryName { get; set; }
    public LocalizedText? DistrictName { get; set; }
    public decimal PricePerNight { get; set; }
    public int GuestCapacity { get; set; }
    public int BedroomCount { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; }
    public bool IsFeatured { get; set; }
    public int ReservationCount { get; set; }
}