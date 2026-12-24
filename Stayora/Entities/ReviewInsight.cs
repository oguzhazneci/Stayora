using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Stayora.Entities;

public enum InsightSentiment { Positive, Neutral, Negative, Mixed }

public enum InsightTopic { Cleanliness, Location, Comfort, Host, Value, Noise, Amenities, CheckIn, Other }

public class ReviewInsight
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string HouseId { get; set; } = string.Empty;

    public string Fingerprint { get; set; } = string.Empty;
    public int ReviewCount { get; set; }
    public LocalizedText Summary { get; set; } = new();
    public List<InsightTopicItem> Topics { get; set; } = [];
    public List<ReviewSentimentItem> Reviews { get; set; } = [];
    public string Model { get; set; } = string.Empty;
    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
}

public class InsightTopicItem
{
    [BsonRepresentation(BsonType.String)]
    public InsightTopic Topic { get; set; }

    [BsonRepresentation(BsonType.String)]
    public InsightSentiment Sentiment { get; set; }

    public int Mentions { get; set; }
}

public class ReviewSentimentItem
{
    [BsonRepresentation(BsonType.ObjectId)]
    public string ReviewId { get; set; } = string.Empty;

    [BsonRepresentation(BsonType.String)]
    public InsightSentiment Sentiment { get; set; }
}