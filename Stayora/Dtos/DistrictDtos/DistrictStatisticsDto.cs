using MongoDB.Bson.Serialization.Attributes;

namespace Stayora.Dtos.DistrictDtos;

public class DistrictStatisticsDto
{
    [BsonId]
    public string DistrictId { get; set; } = string.Empty;
    public int HouseCount { get; set; }
    public decimal AveragePrice { get; set; }
    public decimal Revenue { get; set; }
}