using System.Globalization;
using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using Stayora.Dtos;
using Stayora.Dtos.CustomerDtos;
using Stayora.Entities;
using Stayora.Infrastructure;
using Stayora.Localization;
using Stayora.Services.Abstract;
using Stayora.Settings;

namespace Stayora.Services.Concrete;

public class CustomerService : ICustomerService
{
    private readonly IMongoCollection<AppUser> _customerCollection;
    private readonly IMongoCollection<Reservation> _reservationCollection;
    private readonly IMongoCollection<Review> _reviewCollection;
    private readonly string _houseCollectionName;
    private readonly CustomerSegmentRules _segmentRules;
    private readonly IMapper _mapper;

    public CustomerService(IMongoDatabase database, IOptions<MongoDbSettings> settings, CustomerSegmentRules segmentRules, IMapper mapper)
    {
        _customerCollection = database.GetCollection<AppUser>(settings.Value.AppUserCollectionName);
        _reservationCollection = database.GetCollection<Reservation>(settings.Value.ReservationCollectionName);
        _reviewCollection = database.GetCollection<Review>(settings.Value.ReviewCollectionName);
        _houseCollectionName = settings.Value.HouseCollectionName;
        _segmentRules = segmentRules;
        _mapper = mapper;
    }

    public async Task<CustomerListResult> GetCustomerListAsync(CustomerListQuery query)
    {
        var builder = Builders<AppUser>.Filter;
        var filter = builder.Empty;
        if (Countries.IsValid(query.Country)) filter &= builder.Eq(x => x.Country, query.Country);
        filter &= query.Status switch { CustomerStatusFilter.Active => builder.Eq(x => x.IsActive, true), CustomerStatusFilter.Passive => builder.Eq(x => x.IsActive, false), _ => builder.Empty };

        var customers = await LoadCustomersAsync(filter);

        var culture = CultureInfo.CurrentCulture;
        var terms = (query.Search ?? string.Empty).Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (terms.Length > 0) customers = customers.Where(c => terms.All(term => Contains(culture, c.FullName, term) || Contains(culture, c.Email, term))).ToList();

        // Counted before the segment filter so each card shows how many rows clicking it will return.
        var segmentCounts = customers.CountBy(x => x.Segment).ToDictionary();
        if (query.Segment is { } segment) customers = customers.Where(x => x.Segment == segment).ToList();

        var nameComparer = StringComparer.Create(culture, ignoreCase: true);
        var sorted = query.Sort switch
        {
            CustomerSort.TotalSpent => customers.OrderByDescending(x => x.TotalSpent),
            CustomerSort.LastStay => customers.OrderByDescending(x => x.LastStayDate),
            CustomerSort.Registered => customers.OrderByDescending(x => x.CreatedDate),
            _ => customers.OrderBy(x => x.FullName, nameComparer)
        };

        return new CustomerListResult(sorted.ThenBy(x => x.FullName, nameComparer).ToList(), segmentCounts);
    }

    public async Task<CustomerDetailDto?> GetCustomerDetailAsync(string id)
    {
        if (!ObjectId.TryParse(id, out _)) return null;

        var customer = (await LoadCustomersAsync(Builders<AppUser>.Filter.Eq(x => x.AppUserId, id))).FirstOrDefault();
        if (customer is null) return null;

        var houseLookup = $"{{ $lookup: {{ from: '{_houseCollectionName}', localField: 'HouseId', foreignField: '_id', as: 'House' }} }}";
        const string project = "{ $project: { HouseId: 1, CheckInDate: 1, CheckOutDate: 1, GuestCount: 1, PricePerNight: 1, TotalPrice: 1, Status: 1, PaymentStatus: 1, HouseTitle: { $first: '$House.Title' } } }";

        var reservations = await _reservationCollection.Aggregate().Match(x => x.AppUserId == id).SortByDescending(x => x.CheckInDate).AppendStage<BsonDocument>(houseLookup).AppendStage<CustomerReservationDto>(project).ToListAsync();
        return new CustomerDetailDto(customer, reservations);
    }

    public async Task<UpdateCustomerDto?> GetCustomerForUpdateAsync(string id)
    {
        if (!ObjectId.TryParse(id, out _)) return null;
        var customer = await _customerCollection.Find(x => x.AppUserId == id).FirstOrDefaultAsync();
        return customer is null ? null : _mapper.Map<UpdateCustomerDto>(customer);
    }

    public async Task<bool> EmailExistsAsync(string email, string? excludeCustomerId)
    {
        var filter = Builders<AppUser>.Filter.Eq(x => x.Email, email);
        if (ObjectId.TryParse(excludeCustomerId, out _)) filter &= Builders<AppUser>.Filter.Ne(x => x.AppUserId, excludeCustomerId);
        return await _customerCollection.Find(filter).AnyAsync();
    }

    // EmailExistsAsync runs before saving; the unique index catches a duplicate that slips in between the check and the write.
    public async Task<CustomerSaveResult> CreateCustomerAsync(CreateCustomerDto dto)
    {
        try
        {
            await _customerCollection.InsertOneAsync(_mapper.Map<AppUser>(dto));
            return CustomerSaveResult.Saved;
        }
        catch (MongoWriteException e) when (e.IsDuplicateKey())
        {
            return CustomerSaveResult.EmailTaken;
        }
    }

    public async Task<CustomerSaveResult> UpdateCustomerAsync(UpdateCustomerDto dto)
    {
        if (!ObjectId.TryParse(dto.CustomerId, out _)) return CustomerSaveResult.NotFound;

        var existing = await _customerCollection.Find(x => x.AppUserId == dto.CustomerId).FirstOrDefaultAsync();
        if (existing is null) return CustomerSaveResult.NotFound;

        _mapper.Map(dto, existing);
        try
        {
            var result = await _customerCollection.ReplaceOneAsync(x => x.AppUserId == existing.AppUserId, existing);
            return result.MatchedCount > 0 ? CustomerSaveResult.Saved : CustomerSaveResult.NotFound;
        }
        catch (MongoWriteException e) when (e.IsDuplicateKey())
        {
            return CustomerSaveResult.EmailTaken;
        }
    }

    public async Task<DeletionResult> DeleteCustomerAsync(string id)
    {
        if (!ObjectId.TryParse(id, out _)) return DeletionResult.NotFound;

        var usage = await _reservationCollection.CountDocumentsAsync(x => x.AppUserId == id) + await _reviewCollection.CountDocumentsAsync(x => x.AppUserId == id);
        if (usage > 0) return DeletionResult.InUse(usage);

        var result = await _customerCollection.DeleteOneAsync(x => x.AppUserId == id);
        return result.DeletedCount > 0 ? DeletionResult.Deleted : DeletionResult.NotFound;
    }

    public async Task<bool> SetActiveAsync(string id, bool isActive)
    {
        if (!ObjectId.TryParse(id, out _)) return false;
        var result = await _customerCollection.UpdateOneAsync(x => x.AppUserId == id, Builders<AppUser>.Update.Set(x => x.IsActive, isActive));
        return result.MatchedCount > 0;
    }

    private async Task<List<CustomerListItemDto>> LoadCustomersAsync(FilterDefinition<AppUser> filter)
    {
        var reservationLookup = $"{{ $lookup: {{ from: '{_reservationCollection.CollectionNamespace.CollectionName}', localField: '_id', foreignField: 'AppUserId', as: 'Reservations' }} }}";
        var reviewLookup = $"{{ $lookup: {{ from: '{_reviewCollection.CollectionNamespace.CollectionName}', localField: '_id', foreignField: 'AppUserId', as: 'Reviews' }} }}";
        const string completed = "{ $addFields: { Completed: { $filter: { input: '$Reservations', cond: { $eq: ['$$this.Status', 'Completed'] } } } } }";
        const string project = "{ $project: { FirstName: 1, LastName: 1, Email: 1, PhoneNumber: 1, Country: 1, CreatedDate: 1, IsActive: 1, ReservationCount: { $size: { $filter: { input: '$Reservations', cond: { $ne: ['$$this.Status', 'Cancelled'] } } } }, TotalSpent: { $toDecimal: { $sum: '$Completed.TotalPrice' } }, LastStayDate: { $max: '$Completed.CheckOutDate' }, RecordCount: { $add: [{ $size: '$Reservations' }, { $size: '$Reviews' }] } } }";

        var customers = await _customerCollection.Aggregate().Match(filter).AppendStage<BsonDocument>(reservationLookup).AppendStage<BsonDocument>(reviewLookup).AppendStage<BsonDocument>(completed).AppendStage<CustomerListItemDto>(project).ToListAsync();

        var today = DateTime.UtcNow.Date;
        foreach (var customer in customers) customer.Segment = _segmentRules.Classify(customer.TotalSpent, customer.LastStayDate, today);
        return customers;
    }

    private static bool Contains(CultureInfo culture, string source, string value) => culture.CompareInfo.IndexOf(source, value, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0;
}