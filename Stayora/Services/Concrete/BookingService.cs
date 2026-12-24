using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Stayora.Dtos;
using Stayora.Dtos.ReservationDtos;
using Stayora.Dtos.SiteDtos;
using Stayora.Entities;
using Stayora.Services.Abstract;
using Stayora.Settings;

namespace Stayora.Services.Concrete;

public class BookingService(IMongoDatabase database, IOptions<MongoDbSettings> settings, IReservationService reservationService) : IBookingService
{
    private readonly IMongoCollection<AppUser> _customerCollection = database.GetCollection<AppUser>(settings.Value.AppUserCollectionName);

    public async Task<CreateReservationResult> RequestAsync(string houseId, BookingRequestDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var notes = new List<string>();
        if (Clean(dto.Note) is { } note) notes.Add(note);

        // An unauthenticated form must not be able to overwrite an existing customer's details.
        var customer = await _customerCollection.Find(x => x.Email == email).FirstOrDefaultAsync();
        if (customer is null)
        {
            customer = new AppUser { FirstName = dto.FirstName.Trim(), LastName = dto.LastName.Trim(), Email = email, PhoneNumber = Clean(dto.PhoneNumber), Country = dto.Country, IsActive = true, CreatedDate = DateTime.UtcNow };
            await _customerCollection.InsertOneAsync(customer);
        }
        else if (Differs(customer, dto))
        {
            notes.Add($"[Form] {dto.FirstName.Trim()} {dto.LastName.Trim()}, {Clean(dto.PhoneNumber) ?? "-"}");
        }

        var result = await reservationService.CreateReservationAsync(new CreateReservationDto { CustomerId = customer.AppUserId, HouseId = houseId, CheckInDate = dto.CheckIn, CheckOutDate = dto.CheckOut, GuestCount = dto.Guests, Note = notes.Count > 0 ? string.Join("\n", notes) : null });
        return result with { Violations = result.Violations.Select(ForVisitor).ToList() };
    }

    private static RuleViolation ForVisitor(RuleViolation violation)
    {
        if (violation.Field == nameof(CreateReservationDto.CustomerId)) return RuleViolation.Of(string.Empty, "Booking.CustomerUnavailable");
        if (violation.MessageKey == "Reservation.Overlap") return RuleViolation.Of(string.Empty, "Detail.DatesBooked");
        return violation;
    }

    private static bool Differs(AppUser customer, BookingRequestDto dto) => !string.Equals(customer.FirstName, dto.FirstName.Trim(), StringComparison.OrdinalIgnoreCase) || !string.Equals(customer.LastName, dto.LastName.Trim(), StringComparison.OrdinalIgnoreCase) || (Clean(dto.PhoneNumber) is { } phone && phone != customer.PhoneNumber);

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
