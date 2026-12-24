using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Stayora.Entities;
using Stayora.Services;
using Stayora.Settings;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Stayora.Seeding;

public class DataSeeder(IMongoDatabase database, IOptions<MongoDbSettings> options, IWebHostEnvironment environment, IConfiguration configuration, IPasswordHasher<Admin> passwordHasher, ILogger<DataSeeder> logger)
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true, Converters = { new JsonStringEnumConverter() } };
    private readonly MongoDbSettings _settings = options.Value;

    public async Task SeedAsync(bool reset)
    {
        await SeedAdminAsync();
        if (reset) await DropCollectionsAsync();
        else if (await database.GetCollection<Category>(_settings.CategoryCollectionName).CountDocumentsAsync(x => true) > 0) return;

        var categoryIds = await SeedCategoriesAsync();
        var districtIds = await SeedDistrictsAsync();
        var amenityIds = await SeedAmenitiesAsync();
        var houses = await SeedHousesAsync(categoryIds, districtIds, amenityIds);
        var customers = await SeedCustomersAsync();
        var reservations = await SeedReservationsAsync(houses, customers);
        await SeedReviewsAsync(reservations);
    }

    private async Task SeedAdminAsync()
    {
        var admins = database.GetCollection<Admin>(_settings.AdminCollectionName);
        if (await admins.CountDocumentsAsync(x => true) > 0) return;

        var userName = configuration["Seed:AdminUserName"];
        var password = configuration["Seed:AdminPassword"];
        if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning("Admin seed skipped: Seed:AdminUserName and Seed:AdminPassword must be set in user secrets.");
            return;
        }

        var admin = new Admin { UserName = userName, FullName = configuration["Seed:AdminFullName"] ?? userName };
        admin.PasswordHash = passwordHasher.HashPassword(admin, password);
        await admins.InsertOneAsync(admin);
        logger.LogInformation("Admin account created.");
    }

    private async Task DropCollectionsAsync()
    {
        string[] names = [_settings.CategoryCollectionName, _settings.DistrictCollectionName, _settings.AmenityCollectionName, _settings.HouseCollectionName, _settings.AppUserCollectionName, _settings.ReservationCollectionName, _settings.ReviewCollectionName, _settings.ReviewInsightCollectionName];
        foreach (var name in names) await database.DropCollectionAsync(name);
    }

    private async Task<Dictionary<string, string>> SeedCategoriesAsync()
    {
        var seeds = await ReadAsync<CategorySeed>("categories.json");
        var entities = seeds.Select(s => new Category { CategoryName = s.CategoryName, Description = s.Description, Icon = s.Icon , IsFeatured = s.IsFeatured, DisplayOrder = s.DisplayOrder }).ToList();
        await database.GetCollection<Category>(_settings.CategoryCollectionName).InsertManyAsync(entities);
        return seeds.Zip(entities).ToDictionary(p => p.First.Key, p => p.Second.CategoryId!);
    }

    private async Task<Dictionary<string, string>> SeedDistrictsAsync()
    {
        var seeds = await ReadAsync<DistrictSeed>("districts.json");
        var images = (await ReadAsync<DistrictImageSeed>("district-images.json")).ToDictionary(i => i.Key, i => i.Url);
        var entities = seeds.Select(s => new District { DistrictName = s.DistrictName, Description = s.Description, ImageUrl = images.GetValueOrDefault(s.Key), IsFeatured = s.IsFeatured, DisplayOrder = s.DisplayOrder }).ToList(); await database.GetCollection<District>(_settings.DistrictCollectionName).InsertManyAsync(entities);
        return seeds.Zip(entities).ToDictionary(p => p.First.Key, p => p.Second.DistrictId!);
    }

    private async Task<Dictionary<string, string>> SeedAmenitiesAsync()
    {
        var seeds = await ReadAsync<AmenitySeed>("amenities.json");
        var entities = seeds.Select(s => new Amenity { AmenityName = s.AmenityName, Icon = s.Icon }).ToList();
        await database.GetCollection<Amenity>(_settings.AmenityCollectionName).InsertManyAsync(entities);
        return seeds.Zip(entities).ToDictionary(p => p.First.Key, p => p.Second.AmenityId!);
    }

    private async Task<Dictionary<string, House>> SeedHousesAsync(Dictionary<string, string> categoryIds, Dictionary<string, string> districtIds, Dictionary<string, string> amenityIds)
    {
        var seeds = await ReadAsync<HouseSeed>("houses.json");
        var images = (await ReadAsync<HouseImageSeed>("house-images.json")).ToDictionary(i => i.Key, i => i.Images.Select(x => x.Url).ToList());
        var entities = seeds.Select(s => new House { Title = s.Title, Description = s.Description, CategoryId = categoryIds[s.Category], DistrictId = districtIds[s.District], AmenityIds = s.Amenities.Select(a => amenityIds[a]).ToList(), Address = s.Address, Latitude = s.Latitude, Longitude = s.Longitude, PricePerNight = s.PricePerNight, GuestCapacity = s.GuestCapacity, BedroomCount = s.BedroomCount, BedCount = s.BedCount, BathroomCount = s.BathroomCount, SquareMeters = s.SquareMeters, IsActive = s.IsActive, IsFeatured = s.IsFeatured, Images = images.GetValueOrDefault(s.Key) ?? [], ImageUrl = images.GetValueOrDefault(s.Key)?.FirstOrDefault() }).ToList();
        await database.GetCollection<House>(_settings.HouseCollectionName).InsertManyAsync(entities);
        return seeds.Zip(entities).ToDictionary(p => p.First.Key, p => p.Second);
    }

    private async Task<Dictionary<string, AppUser>> SeedCustomersAsync()
    {
        var seeds = await ReadAsync<CustomerSeed>("customers.json");
        var now = DateTime.UtcNow;
        var entities = seeds.Select(s => new AppUser { FirstName = s.FirstName, LastName = s.LastName, Email = s.Email, PhoneNumber = s.PhoneNumber, Country = s.Country, CreatedDate = now.AddDays(-s.CreatedDaysAgo), IsActive = s.IsActive }).ToList();
        await database.GetCollection<AppUser>(_settings.AppUserCollectionName).InsertManyAsync(entities);
        return seeds.Zip(entities).ToDictionary(p => p.First.Key, p => p.Second);
    }

    private async Task<Dictionary<string, Reservation>> SeedReservationsAsync(Dictionary<string, House> houses, Dictionary<string, AppUser> customers)
    {
        var seeds = await ReadAsync<ReservationSeed>("reservations.json");
        var today = DateTime.UtcNow.Date;
        var pairs = seeds.Select(s => (Seed: s, Entity: CreateReservation(s, houses[s.House], customers[s.Customer], today))).ToList();
        var clash = pairs.Where(p => p.Entity.Status != ReservationStatus.Cancelled).GroupBy(p => p.Entity.HouseId).SelectMany(g => { var ordered = g.OrderBy(p => p.Entity.CheckInDate).ToList(); return ordered.Zip(ordered.Skip(1)); }).FirstOrDefault(p => p.Second.Entity.CheckInDate < p.First.Entity.CheckOutDate);
        if (clash.First.Seed is not null) throw new InvalidOperationException($"Overlapping reservations: {clash.First.Seed.Key} and {clash.Second.Seed.Key}");
        await database.GetCollection<Reservation>(_settings.ReservationCollectionName).InsertManyAsync(pairs.Select(p => p.Entity));
        return pairs.ToDictionary(p => p.Seed.Key, p => p.Entity);
    }

    private static Reservation CreateReservation(ReservationSeed s, House house, AppUser customer, DateTime today)
    {
        var checkIn = today.AddDays(s.CheckInOffset);
        var checkOut = checkIn.AddDays(s.Nights);
        var created = checkIn.AddDays(-s.BookedDaysBefore);
        var statusMatchesDates = s.Status switch { ReservationStatus.Completed => checkOut <= today, ReservationStatus.Pending => checkIn > today, ReservationStatus.Confirmed => checkOut > today, _ => true };
        if (s.Nights < 1 || s.GuestCount < 1 || s.GuestCount > house.GuestCapacity || !house.IsActive || (!customer.IsActive && checkOut > today) || created < customer.CreatedDate || created > today || !statusMatchesDates) throw new InvalidOperationException($"Invalid reservation seed: {s.Key}");
        var price = s.PricePerNight ?? house.PricePerNight;
        var payment = ReservationRules.PaymentFor(s.Status, PaymentStatus.Paid); return new Reservation { HouseId = house.HouseId!, AppUserId = customer.AppUserId!, CheckInDate = checkIn, CheckOutDate = checkOut, GuestCount = s.GuestCount, PricePerNight = price, TotalPrice = price * s.Nights, Status = s.Status, PaymentStatus = payment, CreatedDate = created };
    }

    private async Task<List<T>> ReadAsync<T>(string fileName)
    {
        await using var stream = File.OpenRead(Path.Combine(environment.ContentRootPath, "SeedData", fileName));
        return await JsonSerializer.DeserializeAsync<List<T>>(stream, JsonOptions) ?? [];
    }

    private async Task SeedReviewsAsync(Dictionary<string, Reservation> reservations)
    {
        var seeds = await ReadAsync<ReviewSeed>("reviews.json");
        var duplicate = seeds.GroupBy(s => s.Reservation).FirstOrDefault(g => g.Count() > 1);
        if (duplicate is not null) throw new InvalidOperationException($"More than one review for reservation: {duplicate.Key}");
        var now = DateTime.UtcNow;
        var entities = seeds.Select(s => CreateReview(s, reservations[s.Reservation], now)).ToList();
        await database.GetCollection<Review>(_settings.ReviewCollectionName).InsertManyAsync(entities);
    }

    private static Review CreateReview(ReviewSeed s, Reservation reservation, DateTime now)
    {
        var created = reservation.CheckOutDate.AddDays(s.DaysAfterCheckout);
        if (reservation.Status != ReservationStatus.Completed || s.Rating is < 1 or > 5 || s.DaysAfterCheckout < 0 || created > now) throw new InvalidOperationException($"Invalid review seed: {s.Reservation}");
        return new Review { ReservationId = reservation.ReservationId, HouseId = reservation.HouseId, AppUserId = reservation.AppUserId, Rating = s.Rating, Comment = s.Comment, Status = s.Status, CreatedDate = created };
    }
}