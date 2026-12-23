namespace Stayora.Dtos.CustomerDtos;

public record CustomerDetailDto(CustomerListItemDto Customer, List<CustomerReservationDto> Reservations);