using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Stayora.Entities
{
    public class Amenity
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? AmenityId { get; set; }
        public LocalizedText AmenityName { get; set; } = new();
        public string? Icon { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
