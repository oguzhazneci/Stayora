using Stayora.Dtos.CustomerDtos;
using Stayora.Dtos.HouseDtos;

namespace Stayora.Models.Admin;

public record ReservationFormOptions(List<HouseListItemDto> Houses, List<CustomerListItemDto> Customers);