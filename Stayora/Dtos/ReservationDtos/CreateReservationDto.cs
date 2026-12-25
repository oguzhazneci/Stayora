using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Stayora.Dtos.ReservationDtos;

public class CreateReservationDto
{
    public const int MaxNights = 30;
    public const int MaxDaysAhead = 365;

    [Required(ErrorMessage = "Reservation.CustomerRequired")]
    public string? CustomerId { get; set; }

    [Required(ErrorMessage = "Reservation.HouseRequired")]
    public string? HouseId { get; set; }

    [Required(ErrorMessage = "Reservation.CheckInRequired")]
    public DateOnly? CheckInDate { get; set; }

    [Required(ErrorMessage = "Reservation.CheckOutRequired")]
    public DateOnly? CheckOutDate { get; set; }

    [Required(ErrorMessage = "Validation.ValueRequired")]
    [Range(1, 16, ErrorMessage = "Reservation.GuestRange")]
    public int? GuestCount { get; set; }

    [StringLength(1000)]
    public string? Note { get; set; }

    [BindNever]
    public string? Language { get; set; }
}