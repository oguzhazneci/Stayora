using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Stayora.Entities;

namespace Stayora.Dtos.SiteDtos;

public class ReviewQuoteDto
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string ReviewId { get; set; } = string.Empty;

    public string Comment { get; set; } = string.Empty;
    public LocalizedText? Translation { get; set; }

    [BsonIgnore]
    public string DisplayComment => Translation?.ToString() is { Length: > 0 } text ? text : Comment;

    [BsonIgnore]
    public bool IsTranslated => DisplayComment != Comment;
    public int Rating { get; set; }
    public LocalizedText? HouseTitle { get; set; }
    public string? CustomerFirstName { get; set; }
    public string? CustomerLastName { get; set; }
    public string? CustomerCountry { get; set; }

    // First name and last-name initial only: reviewers did not agree to have their full name published.
    [BsonIgnore]
    public string? DisplayName => CustomerFirstName is null ? null : string.IsNullOrEmpty(CustomerLastName) ? CustomerFirstName : $"{CustomerFirstName} {CustomerLastName[0]}.";
}