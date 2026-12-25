using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Stayora.Entities;

public class Reservation
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? ReservationId { get; set; }
    [BsonRepresentation(BsonType.ObjectId)]
    public string HouseId { get; set; } = string.Empty;
    [BsonRepresentation(BsonType.ObjectId)]
    public string AppUserId { get; set; } = string.Empty;
    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate { get; set; }
    public int GuestCount { get; set; }
    public decimal PricePerNight { get; set; }
    public decimal TotalPrice { get; set; }

    [BsonRepresentation(BsonType.String)]
    public ReservationStatus Status { get; set; } = ReservationStatus.Pending;

    [BsonRepresentation(BsonType.String)]
    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Unpaid;

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    [BsonIgnoreIfNull]
    public string? Note { get; set; }

    // The language the visitor booked in; e-mails to the guest use it.
    [BsonIgnoreIfNull]
    public string? Language { get; set; }
}