using Stayora.Dtos.HouseDtos;
using Stayora.Dtos.ReservationDtos;

namespace Stayora.Models.Admin;

public record ReservationListViewModel(ReservationListQuery Query, List<ReservationListItemDto> Reservations, List<HouseListItemDto> Houses, long AwaitingCompletionCount);