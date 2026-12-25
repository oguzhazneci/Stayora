using Stayora.Dtos.CustomerDtos;
using Stayora.Dtos.ReservationDtos;

namespace Stayora.Services.Abstract;

public interface IExcelExportService
{
    byte[] CreateReservationWorkbook(IReadOnlyList<ReservationListItemDto> reservations);
    byte[] CreateCustomerWorkbook(IReadOnlyList<CustomerListItemDto> customers);
}
