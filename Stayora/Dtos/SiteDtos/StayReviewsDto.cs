using MongoDB.Bson.Serialization.Attributes;
using Stayora.Entities;

namespace Stayora.Dtos.SiteDtos;

public class StayReviewDto
{
    public string Comment { get; init; } = string.Empty;
    public LocalizedText? Translation { get; init; }

    [BsonIgnore]
    public string DisplayComment => Translation?.ToString() is { Length: > 0 } text ? text : Comment;

    [BsonIgnore]
    public bool IsTranslated => DisplayComment != Comment;
    public int Rating { get; init; }
    public DateTime CreatedDate { get; init; }
    public string? CustomerFirstName { get; init; }
    public string? CustomerLastName { get; init; }

    [BsonIgnore]
    public string? DisplayName => string.IsNullOrWhiteSpace(CustomerFirstName) ? null : string.IsNullOrWhiteSpace(CustomerLastName) ? CustomerFirstName : $"{CustomerFirstName} {CustomerLastName[0]}.";
}

public record StayReviewsDto(IReadOnlyList<int> Distribution, IReadOnlyList<StayReviewDto> Latest)
{
    public const int LatestCount = 6;

    public int Count => Distribution.Sum();
    public double? Average => Count == 0 ? null : Distribution.Select((count, index) => count * (index + 1)).Sum() / (double)Count;
}