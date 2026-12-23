using Stayora.Entities;

namespace Stayora.Dtos.ReservationDtos;

public class ReservationListQuery
{
    public ReservationStatus? Status { get; set; }
    public string? HouseId { get; set; }
    public DateOnly? From { get; set; }
    public DateOnly? To { get; set; }
    public bool AwaitingCompletion { get; set; }

    public bool HasFilters => Status is not null || HouseId is not null || From is not null || To is not null || AwaitingCompletion;
}