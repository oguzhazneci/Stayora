using System.ComponentModel.DataAnnotations;
using Stayora.Entities;

namespace Stayora.Dtos.SiteDtos;

public record BookingSummaryDto(string HouseId, LocalizedText Title, LocalizedText? DistrictName, string? ImageUrl, decimal PricePerNight, int GuestCapacity, int Guests, StayQuoteDto? Quote);

public record BookingConfirmation(string Reference, string HouseTitle, DateOnly CheckIn, DateOnly CheckOut, int Guests, int Nights, decimal Total);

public class BookingRequestDto
{
    public const int MaxNoteLength = 500;

    [Required(ErrorMessage = "Reservation.CheckInRequired")]
    public DateOnly? CheckIn { get; set; }

    [Required(ErrorMessage = "Reservation.CheckOutRequired")]
    public DateOnly? CheckOut { get; set; }

    [Required(ErrorMessage = "Validation.ValueRequired")]
    [Range(1, 16, ErrorMessage = "Reservation.GuestRange")]
    public int? Guests { get; set; }

    [Required(ErrorMessage = "Customer.FirstNameRequired")]
    [StringLength(50, ErrorMessage = "Customer.FirstNameLength")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Customer.LastNameRequired")]
    [StringLength(50, ErrorMessage = "Customer.LastNameLength")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Customer.EmailRequired")]
    [EmailAddress(ErrorMessage = "Customer.EmailInvalid")]
    [StringLength(254, ErrorMessage = "Customer.EmailLength")]
    public string Email { get; set; } = string.Empty;

    [RegularExpression(@"^\+?[0-9 ()\-]{6,20}$", ErrorMessage = "Customer.PhoneInvalid")]
    public string? PhoneNumber { get; set; }

    [Required(ErrorMessage = "Customer.CountryRequired")]
    public string Country { get; set; } = string.Empty;

    [StringLength(MaxNoteLength, ErrorMessage = "Booking.NoteLength")]
    public string? Note { get; set; }

    public string? Website { get; set; }
}
