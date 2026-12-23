using Stayora.Dtos;
using Stayora.Dtos.ReservationDtos;
using Stayora.Entities;

namespace Stayora.Services.Abstract;

public interface IReservationService
{
    Task<List<ReservationListItemDto>> GetReservationListAsync(ReservationListQuery query);
    Task<ReservationListItemDto?> GetReservationAsync(string id);
    Task<long> CountAwaitingCompletionAsync();
    Task<List<ReservationListItemDto>> GetMovementsAsync(DateOnly first, DateOnly last);
    Task<IReadOnlyList<RuleViolation>> CreateReservationAsync(CreateReservationDto dto);
    Task<StatusChangeOutcome> ChangeStatusAsync(string id, ReservationStatus target);
}