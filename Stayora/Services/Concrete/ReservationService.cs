using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using Stayora.Dtos;
using Stayora.Dtos.ReservationDtos;
using Stayora.Entities;
using Stayora.Infrastructure;
using Stayora.Services.Abstract;
using Stayora.Settings;

namespace Stayora.Services.Concrete;

public class ReservationService : IReservationService
{
    private readonly IMongoCollection<Reservation> _reservationCollection;
    private readonly IMongoCollection<House> _houseCollection;
    private readonly IMongoCollection<AppUser> _customerCollection;
    private readonly string _reviewCollectionName;
    private readonly string _districtCollectionName;
    private readonly IReservationNotifier _notifier;

    public ReservationService(IMongoDatabase database, IOptions<MongoDbSettings> settings, IReservationNotifier notifier)
    {
        _notifier = notifier;
        _reservationCollection = database.GetCollection<Reservation>(settings.Value.ReservationCollectionName);
        _houseCollection = database.GetCollection<House>(settings.Value.HouseCollectionName);
        _customerCollection = database.GetCollection<AppUser>(settings.Value.AppUserCollectionName);
        _reviewCollectionName = settings.Value.ReviewCollectionName;
        _districtCollectionName = settings.Value.DistrictCollectionName;
    }

    public async Task<List<ReservationListItemDto>> GetReservationListAsync(ReservationListQuery query)
    {
        var builder = Builders<Reservation>.Filter;
        var filter = builder.Empty;
        if (query.Status is { } status) filter &= builder.Eq(x => x.Status, status);
        if (ObjectId.TryParse(query.HouseId, out _)) filter &= builder.Eq(x => x.HouseId, query.HouseId);
        if (query.AwaitingCompletion) filter &= AwaitingCompletionFilter();

        var (from, to) = (query.From, query.To);
        if (from > to) (from, to) = (to, from);
        // A stay occupies [check-in, check-out): it overlaps the range if it starts on or before the last day and ends after the first day.
        if (from is { } first) filter &= builder.Gt(x => x.CheckOutDate, ToUtc(first));
        if (to is { } last) filter &= builder.Lte(x => x.CheckInDate, ToUtc(last));

        return await QueryAsync(filter);
    }

    public async Task<List<ReservationListItemDto>> GetMovementsAsync(DateOnly first, DateOnly last)
    {
        var builder = Builders<Reservation>.Filter;
        var (start, end) = (ToUtc(first), ToUtc(last));
        var checksIn = builder.Gte(x => x.CheckInDate, start) & builder.Lte(x => x.CheckInDate, end);
        var checksOut = builder.Gte(x => x.CheckOutDate, start) & builder.Lte(x => x.CheckOutDate, end);
        return await QueryAsync(builder.Ne(x => x.Status, ReservationStatus.Cancelled) & (checksIn | checksOut));
    }

    public async Task<ReservationListItemDto?> GetReservationAsync(string id)
    {
        if (!ObjectId.TryParse(id, out _)) return null;
        return (await QueryAsync(Builders<Reservation>.Filter.Eq(x => x.ReservationId, id))).FirstOrDefault();
    }

    public async Task<ReservationDocumentDto?> GetDocumentAsync(string id)
    {
        if (!ObjectId.TryParse(id, out _)) return null;

        var houseLookup = $"{{ $lookup: {{ from: '{_houseCollection.CollectionNamespace.CollectionName}', localField: 'HouseId', foreignField: '_id', as: 'House' }} }}";
        var districtLookup = $"{{ $lookup: {{ from: '{_districtCollectionName}', localField: 'House.DistrictId', foreignField: '_id', as: 'District' }} }}";
        var customerLookup = $"{{ $lookup: {{ from: '{_customerCollection.CollectionNamespace.CollectionName}', localField: 'AppUserId', foreignField: '_id', as: 'Customer' }} }}";
        const string project = "{ $project: { CheckInDate: 1, CheckOutDate: 1, GuestCount: 1, PricePerNight: 1, TotalPrice: 1, Status: 1, PaymentStatus: 1, CreatedDate: 1, Language: 1, HouseTitle: { $first: '$House.Title' }, HouseAddress: { $first: '$House.Address' }, DistrictName: { $first: '$District.DistrictName' }, CustomerFirstName: { $first: '$Customer.FirstName' }, CustomerLastName: { $first: '$Customer.LastName' }, CustomerEmail: { $first: '$Customer.Email' }, CustomerCountry: { $first: '$Customer.Country' } } }";

        return await _reservationCollection.Aggregate().Match(x => x.ReservationId == id).AppendStage<BsonDocument>(houseLookup).AppendStage<BsonDocument>(districtLookup).AppendStage<BsonDocument>(customerLookup).AppendStage<ReservationDocumentDto>(project).FirstOrDefaultAsync();
    }

    public async Task<long> CountAwaitingCompletionAsync()
    {
        return await _reservationCollection.CountDocumentsAsync(AwaitingCompletionFilter());
    }

    public async Task<CreateReservationResult> CreateReservationAsync(CreateReservationDto dto)
    {
        var violations = new List<RuleViolation>();

        var customer = ObjectId.TryParse(dto.CustomerId, out _) ? await _customerCollection.Find(x => x.AppUserId == dto.CustomerId).FirstOrDefaultAsync() : null;
        if (customer is null) violations.Add(RuleViolation.Of(nameof(dto.CustomerId), "Reservation.CustomerInvalid"));
        else if (!customer.IsActive) violations.Add(RuleViolation.Of(nameof(dto.CustomerId), "Reservation.CustomerPassive"));

        var house = ObjectId.TryParse(dto.HouseId, out _) ? await _houseCollection.Find(x => x.HouseId == dto.HouseId).FirstOrDefaultAsync() : null;
        if (house is null) violations.Add(RuleViolation.Of(nameof(dto.HouseId), "Reservation.HouseInvalid"));
        else if (!house.IsActive) violations.Add(RuleViolation.Of(nameof(dto.HouseId), "Reservation.HousePassive"));

        var checkIn = dto.CheckInDate!.Value;
        var checkOut = dto.CheckOutDate!.Value;
        var nights = checkOut.DayNumber - checkIn.DayNumber;
        var today = MilanTime.Today;

        if (checkIn < today) violations.Add(RuleViolation.Of(nameof(dto.CheckInDate), "Reservation.CheckInPast"));
        else if (checkIn > today.AddDays(CreateReservationDto.MaxDaysAhead)) violations.Add(RuleViolation.Of(nameof(dto.CheckInDate), "Reservation.CheckInTooFar", CreateReservationDto.MaxDaysAhead));

        if (nights < 1) violations.Add(RuleViolation.Of(nameof(dto.CheckOutDate), "Reservation.CheckOutBeforeCheckIn"));
        else if (nights > CreateReservationDto.MaxNights) violations.Add(RuleViolation.Of(nameof(dto.CheckOutDate), "Reservation.TooManyNights", CreateReservationDto.MaxNights));

        if (house is not null && dto.GuestCount > house.GuestCapacity) violations.Add(RuleViolation.Of(nameof(dto.GuestCount), "Reservation.OverCapacity", house.GuestCapacity));

        if (house is not null && nights >= 1 && await FindOverlapAsync(house.HouseId!, ToUtc(checkIn), ToUtc(checkOut)) is { } overlap) violations.Add(RuleViolation.Of(nameof(dto.CheckInDate), "Reservation.Overlap", overlap.CheckInDate, overlap.CheckOutDate));

        if (violations.Count > 0) return new CreateReservationResult(null, violations);

        // The nightly price is copied onto the reservation so later price changes do not alter it.
        var price = house!.PricePerNight;
        var reservation = new Reservation { HouseId = house.HouseId!, AppUserId = customer!.AppUserId!, CheckInDate = ToUtc(checkIn), CheckOutDate = ToUtc(checkOut), GuestCount = dto.GuestCount!.Value, PricePerNight = price, TotalPrice = price * nights, Status = ReservationStatus.Pending, PaymentStatus = ReservationRules.PaymentFor(ReservationStatus.Pending, PaymentStatus.Unpaid), CreatedDate = DateTime.UtcNow, Note = string.IsNullOrWhiteSpace(dto.Note) ? null : dto.Note.Trim(), Language = dto.Language };
        await _reservationCollection.InsertOneAsync(reservation);
        return new CreateReservationResult(reservation.ReservationId, []);
    }

    public async Task<StatusChangeOutcome> ChangeStatusAsync(string id, ReservationStatus target)
    {
        if (!ObjectId.TryParse(id, out _)) return StatusChangeOutcome.NotFound;

        var reservation = await _reservationCollection.Find(x => x.ReservationId == id).FirstOrDefaultAsync();
        if (reservation is null) return StatusChangeOutcome.NotFound;
        if (!ReservationRules.CanChange(reservation.Status, target)) return StatusChangeOutcome.NotAllowed;
        if (target == ReservationStatus.Completed && !ReservationRules.AwaitsCompletion(reservation.Status, reservation.CheckOutDate, MilanTime.Today)) return StatusChangeOutcome.TooEarly;

        var update = Builders<Reservation>.Update.Set(x => x.Status, target).Set(x => x.PaymentStatus, ReservationRules.PaymentFor(target, reservation.PaymentStatus));

        // The status we validated against is part of the filter: if it changed in the meantime, nothing is updated.
        var result = await _reservationCollection.UpdateOneAsync(x => x.ReservationId == id && x.Status == reservation.Status, update);
        if (result.ModifiedCount == 0) return StatusChangeOutcome.Conflict;

        if (target == ReservationStatus.Confirmed) _notifier.Notify(ReservationEmail.Confirmed, id);
        else if (target == ReservationStatus.Cancelled) _notifier.Notify(ReservationEmail.Cancelled, id);
        return StatusChangeOutcome.Changed;
    }

    private async Task<List<ReservationListItemDto>> QueryAsync(FilterDefinition<Reservation> filter)
    {
        var houseLookup = $"{{ $lookup: {{ from: '{_houseCollection.CollectionNamespace.CollectionName}', localField: 'HouseId', foreignField: '_id', as: 'House' }} }}";
        var customerLookup = $"{{ $lookup: {{ from: '{_customerCollection.CollectionNamespace.CollectionName}', localField: 'AppUserId', foreignField: '_id', as: 'Customer' }} }}";
        var reviewLookup = $"{{ $lookup: {{ from: '{_reviewCollectionName}', localField: '_id', foreignField: 'ReservationId', as: 'Reviews' }} }}";
        const string project = "{ $project: { HouseId: 1, CustomerId: '$AppUserId', CheckInDate: 1, CheckOutDate: 1, GuestCount: 1, PricePerNight: 1, TotalPrice: 1, Status: 1, PaymentStatus: 1, Note: 1, HouseTitle: { $first: '$House.Title' }, CustomerFirstName: { $first: '$Customer.FirstName' }, CustomerLastName: { $first: '$Customer.LastName' }, HasReview: { $gt: [{ $size: '$Reviews' }, 0] } } }";

        return await _reservationCollection.Aggregate().Match(filter).SortByDescending(x => x.CheckInDate).AppendStage<BsonDocument>(houseLookup).AppendStage<BsonDocument>(customerLookup).AppendStage<BsonDocument>(reviewLookup).AppendStage<ReservationListItemDto>(project).ToListAsync();
    }

    private async Task<Reservation?> FindOverlapAsync(string houseId, DateTime checkIn, DateTime checkOut)
    {
        var builder = Builders<Reservation>.Filter;
        // Half-open stays: a reservation that checks out on the new check-in day does not overlap.
        var filter = builder.Eq(x => x.HouseId, houseId) & builder.Ne(x => x.Status, ReservationStatus.Cancelled) & builder.Lt(x => x.CheckInDate, checkOut) & builder.Gt(x => x.CheckOutDate, checkIn);
        return await _reservationCollection.Find(filter).SortBy(x => x.CheckInDate).FirstOrDefaultAsync();
    }

    // Same rule as ReservationRules.AwaitsCompletion, expressed as a query.
    private static FilterDefinition<Reservation> AwaitingCompletionFilter() => Builders<Reservation>.Filter.Eq(x => x.Status, ReservationStatus.Confirmed) & Builders<Reservation>.Filter.Lte(x => x.CheckOutDate, ToUtc(MilanTime.Today));

    private static DateTime ToUtc(DateOnly date) => date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
}