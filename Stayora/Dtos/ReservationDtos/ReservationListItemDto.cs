using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Stayora.Entities;

namespace Stayora.Dtos.ReservationDtos;

public class ReservationListItemDto
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string ReservationId { get; set; } = string.Empty;

    [BsonRepresentation(BsonType.ObjectId)]
    public string HouseId { get; set; } = string.Empty;

    [BsonRepresentation(BsonType.ObjectId)]
    public string CustomerId { get; set; } = string.Empty;

    public LocalizedText? HouseTitle { get; set; }
    public string? CustomerFirstName { get; set; }
    public string? CustomerLastName { get; set; }
    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate { get; set; }
    public int GuestCount { get; set; }
    public decimal PricePerNight { get; set; }
    public decimal TotalPrice { get; set; }

    [BsonRepresentation(BsonType.String)]
    public ReservationStatus Status { get; set; }

    [BsonRepresentation(BsonType.String)]
    public PaymentStatus PaymentStatus { get; set; }

    public bool HasReview { get; set; }
    public string? Note { get; set; }

    [BsonIgnore]
    public string? CustomerName => CustomerFirstName is null ? null : $"{CustomerFirstName} {CustomerLastName}".Trim();

    [BsonIgnore]
    public int Nights => (CheckOutDate.Date - CheckInDate.Date).Days;
}