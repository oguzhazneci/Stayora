using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Stayora.Entities;

public class Review
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? ReviewId { get; set; }
    [BsonRepresentation(BsonType.ObjectId)]
    public string HouseId { get; set; } = string.Empty;
    [BsonRepresentation(BsonType.ObjectId)]
    public string AppUserId { get; set; } = string.Empty;
    [BsonRepresentation(BsonType.ObjectId)]
    public string? ReservationId { get; set; }
    public string Comment { get; set; } = string.Empty;
    public int Rating { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;

    [BsonRepresentation(BsonType.String)]
    public ReviewStatus Status { get; set; } = ReviewStatus.Pending;

    [BsonIgnoreIfNull]
    public LocalizedText? Translation { get; set; }
}