using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Stayora.Dtos.CustomerDtos;

public class CustomerListItemDto
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string CustomerId { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string Country { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
    public bool IsActive { get; set; }
    public int ReservationCount { get; set; }
    public decimal TotalSpent { get; set; }
    public DateTime? LastStayDate { get; set; }
    public int RecordCount { get; set; }

    [BsonIgnore]
    public CustomerSegment Segment { get; set; }

    [BsonIgnore]
    public string FullName => $"{FirstName} {LastName}".Trim();

    [BsonIgnore]
    public string Initials => $"{FirstName.FirstOrDefault(char.IsLetter)}{LastName.FirstOrDefault(char.IsLetter)}".Replace("\0", "");
}