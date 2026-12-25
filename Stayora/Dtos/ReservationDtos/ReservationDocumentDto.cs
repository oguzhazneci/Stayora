using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Stayora.Entities;
using Stayora.Services;

namespace Stayora.Dtos.ReservationDtos;

public class ReservationDocumentDto
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string ReservationId { get; set; } = string.Empty;

    public LocalizedText? HouseTitle { get; set; }
    public string? HouseAddress { get; set; }
    public LocalizedText? DistrictName { get; set; }
    public string? CustomerFirstName { get; set; }
    public string? CustomerLastName { get; set; }
    public string? CustomerEmail { get; set; }
    public string? CustomerCountry { get; set; }
    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate { get; set; }
    public int GuestCount { get; set; }
    public decimal PricePerNight { get; set; }
    public decimal TotalPrice { get; set; }

    [BsonRepresentation(BsonType.String)]
    public ReservationStatus Status { get; set; }

    [BsonRepresentation(BsonType.String)]
    public PaymentStatus PaymentStatus { get; set; }

    public DateTime CreatedDate { get; set; }
    public string? Language { get; set; }

    [BsonIgnore]
    public string? CustomerName => CustomerFirstName is null ? null : $"{CustomerFirstName} {CustomerLastName}".Trim();

    [BsonIgnore]
    public int Nights => (CheckOutDate.Date - CheckInDate.Date).Days;

    [BsonIgnore]
    public string Reference => ReservationReference.For(ReservationId);

    [BsonIgnore]
    public string MailLanguage => GuestLanguage.Resolve(Language, CustomerCountry);
}
