using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using Stayora.Entities;
using Stayora.Settings;

namespace Stayora.Infrastructure;

public class MongoIndexes(IMongoDatabase database, IOptions<MongoDbSettings> options, ILogger<MongoIndexes> logger)
{
    private readonly MongoDbSettings _settings = options.Value;

    public async Task EnsureAsync()
    {
        var reservationKeys = Builders<Reservation>.IndexKeys;
        await CreateAsync(_settings.ReservationCollectionName,
            new CreateIndexModel<Reservation>(reservationKeys.Ascending(x => x.HouseId).Ascending(x => x.CheckInDate), new CreateIndexOptions { Name = "ix_house_checkin" }),
            new CreateIndexModel<Reservation>(reservationKeys.Ascending(x => x.AppUserId).Descending(x => x.CheckInDate), new CreateIndexOptions { Name = "ix_customer_checkin" }),
            new CreateIndexModel<Reservation>(reservationKeys.Ascending(x => x.Status).Descending(x => x.CheckInDate), new CreateIndexOptions { Name = "ix_status_checkin" }));

        await CreateAsync(_settings.AppUserCollectionName,
            new CreateIndexModel<AppUser>(Builders<AppUser>.IndexKeys.Ascending(x => x.Email), new CreateIndexOptions { Name = "ux_email", Unique = true }));

        var reviewKeys = Builders<Review>.IndexKeys;
        // Partial rather than sparse: a null ReservationId is still stored as a field, and sparse would index every null as a duplicate.
        await CreateAsync(_settings.ReviewCollectionName,
            new CreateIndexModel<Review>(reviewKeys.Ascending(x => x.ReservationId), new CreateIndexOptions<Review> { Name = "ux_reservation", Unique = true, PartialFilterExpression = Builders<Review>.Filter.Type(x => x.ReservationId, BsonType.ObjectId) }),
            new CreateIndexModel<Review>(reviewKeys.Ascending(x => x.HouseId).Ascending(x => x.Status).Ascending(x => x.IsActive), new CreateIndexOptions { Name = "ix_house_status_active" }),
            new CreateIndexModel<Review>(reviewKeys.Ascending(x => x.AppUserId), new CreateIndexOptions { Name = "ix_customer" }));
    }

    // A failing index (for example duplicate data blocking a unique index) is logged; the site keeps working without it.
    private async Task CreateAsync<T>(string collectionName, params CreateIndexModel<T>[] models)
    {
        try
        {
            await database.GetCollection<T>(collectionName).Indexes.CreateManyAsync(models);
        }
        catch (MongoException e)
        {
            logger.LogError(e, "Indexes could not be created on {Collection}.", collectionName);
        }
    }
}
