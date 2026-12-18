using Stayora.Entities;
namespace Stayora.Seeding;

public record CategorySeed(string Key, string CategoryName, string Description, string Icon);

public record DistrictSeed(string Key, string DistrictName, string Description);

public record ImageSeed(string Url, string Credit);

public record DistrictImageSeed(string Key, string Url, string Credit);

public record HouseImageSeed(string Key, List<ImageSeed> Images);

public record AmenitySeed(string Key, string AmenityName, string Icon);

public record HouseSeed(string Key, string Title, string Description, string Category, string District, List<string> Amenities, string Address, double Latitude, double Longitude, decimal PricePerNight, int GuestCapacity, int BedroomCount, int BedCount, int BathroomCount, int SquareMeters, bool IsActive, bool IsFeatured);

public record CustomerSeed(string Key, string FirstName, string LastName, string Email, string? PhoneNumber, string Country, int CreatedDaysAgo, bool IsActive);

public record ReservationSeed(string Key, string House, string Customer, int CheckInOffset, int Nights, int GuestCount, ReservationStatus Status, int BookedDaysBefore, decimal? PricePerNight);

public record ReviewSeed(string Reservation, int Rating, string Comment, int DaysAfterCheckout, ReviewStatus Status);