using Stayora.Dtos.ReservationDtos;
using Stayora.Dtos.SiteDtos;

namespace Stayora.Services.Abstract;

public interface IBookingService
{
    Task<CreateReservationResult> RequestAsync(string houseId, BookingRequestDto dto);
}
