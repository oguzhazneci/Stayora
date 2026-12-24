using System.ComponentModel.DataAnnotations;

namespace Stayora.Settings;

public class MongoDbSettings
{
    [Required] public string ConnectionString { get; set; } = string.Empty;
    [Required] public string DatabaseName { get; set; } = string.Empty;
    [Required] public string CategoryCollectionName { get; set; } = string.Empty;
    [Required] public string DistrictCollectionName { get; set; } = string.Empty;
    [Required] public string AmenityCollectionName { get; set; } = string.Empty;
    [Required] public string HouseCollectionName { get; set; } = string.Empty;
    [Required] public string AppUserCollectionName { get; set; } = string.Empty;
    [Required] public string ReservationCollectionName { get; set; } = string.Empty;
    [Required] public string ReviewCollectionName { get; set; } = string.Empty;
    [Required] public string AdminCollectionName { get; set; } = string.Empty;
    [Required] public string ReviewInsightCollectionName { get; set; } = string.Empty;
}