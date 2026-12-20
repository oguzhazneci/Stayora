namespace Stayora.Dtos.HouseDtos;

public class UpdateHouseDto : CreateHouseDto
{
    public string HouseId { get; set; } = string.Empty;
}