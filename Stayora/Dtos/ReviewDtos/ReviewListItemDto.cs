using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Stayora.Entities;

namespace Stayora.Dtos.ReviewDtos;

public class ReviewListItemDto
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string ReviewId { get; set; } = string.Empty;

    [BsonRepresentation(BsonType.ObjectId)]
    public string HouseId { get; set; } = string.Empty;

    [BsonRepresentation(BsonType.ObjectId)]
    public string CustomerId { get; set; } = string.Empty;

    public LocalizedText? HouseTitle { get; set; }
    public string? CustomerFirstName { get; set; }
    public string? CustomerLastName { get; set; }
    public string Comment { get; set; } = string.Empty;
    public int Rating { get; set; }
    public DateTime CreatedDate { get; set; }
    public bool IsActive { get; set; }

    [BsonRepresentation(BsonType.String)]
    public ReviewStatus Status { get; set; }

    [BsonIgnore]
    public string? CustomerName => CustomerFirstName is null ? null : $"{CustomerFirstName} {CustomerLastName}".Trim();
}