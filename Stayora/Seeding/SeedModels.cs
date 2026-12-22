using Stayora.Entities;
namespace Stayora.Seeding;

public record CategorySeed(string Key, LocalizedText CategoryName, LocalizedText Description, string Icon, bool IsFeatured, int DisplayOrder);
public record DistrictSeed(string Key, LocalizedText DistrictName, LocalizedText Description, bool IsFeatured, int DisplayOrder);

public record ImageSeed(string Url, string Credit);

public record DistrictImageSeed(string Key, string Url, string Credit);

public record HouseImageSeed(string Key, List<ImageSeed> Images);

public record AmenitySeed(string Key, LocalizedText AmenityName, string Icon);

public record HouseSeed(string Key, LocalizedText Title, LocalizedText Description, string Category, string District, List<string> Amenities, string Address, double Latitude, double Longitude, decimal PricePerNight, int GuestCapacity, int BedroomCount, int BedCount, int BathroomCount, int SquareMeters, bool IsActive, bool IsFeatured);

public record CustomerSeed(string Key, string FirstName, string LastName, string Email, string? PhoneNumber, string Country, int CreatedDaysAgo, bool IsActive);

public record ReservationSeed(string Key, string House, string Customer, int CheckInOffset, int Nights, int GuestCount, ReservationStatus Status, int BookedDaysBefore, decimal? PricePerNight);

public record ReviewSeed(string Reservation, int Rating, string Comment, int DaysAfterCheckout, ReviewStatus Status);