namespace Stayora.Dtos.HouseDtos;

public enum HouseStatusFilter { All, Active, Passive, Featured }

public class HouseListQuery
{
    public string? CategoryId { get; set; }
    public string? DistrictId { get; set; }
    public HouseStatusFilter Status { get; set; }
}