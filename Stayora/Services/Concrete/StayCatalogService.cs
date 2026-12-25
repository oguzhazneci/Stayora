using System.Globalization;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using Stayora.Dtos.ReservationDtos;
using Stayora.Dtos.ReviewDtos;
using Stayora.Dtos.SiteDtos;
using Stayora.Entities;
using Stayora.Infrastructure;
using Stayora.Services.Abstract;
using Stayora.Settings;

namespace Stayora.Services.Concrete;

public class StayCatalogService : IStayCatalogService
{
    public const int FeaturedCount = 6;
    public const int ReviewQuoteCount = 3;
    public const int SimilarCount = 3;
    public const int MaxFavorites = 50;

    private readonly IMongoCollection<House> _houseCollection;
    private readonly IMongoCollection<District> _districtCollection;
    private readonly IMongoCollection<Category> _categoryCollection;
    private readonly IMongoCollection<Amenity> _amenityCollection;
    private readonly IMongoCollection<Review> _reviewCollection;
    private readonly IMongoCollection<Reservation> _reservationCollection;
    private readonly IMongoCollection<ReviewInsight> _insightCollection;
    private readonly string _customerCollectionName;

    public StayCatalogService(IMongoDatabase database, IOptions<MongoDbSettings> settings)
    {
        _houseCollection = database.GetCollection<House>(settings.Value.HouseCollectionName);
        _districtCollection = database.GetCollection<District>(settings.Value.DistrictCollectionName);
        _categoryCollection = database.GetCollection<Category>(settings.Value.CategoryCollectionName);
        _amenityCollection = database.GetCollection<Amenity>(settings.Value.AmenityCollectionName);
        _reviewCollection = database.GetCollection<Review>(settings.Value.ReviewCollectionName);
        _reservationCollection = database.GetCollection<Reservation>(settings.Value.ReservationCollectionName);
        _insightCollection = database.GetCollection<ReviewInsight>(settings.Value.ReviewInsightCollectionName);
        _customerCollectionName = settings.Value.AppUserCollectionName;
    }

    public async Task<HomePageDto> GetHomeAsync()
    {
        var staysTask = LoadCardsAsync(Builders<House>.Filter.Eq(x => x.IsActive, true));
        var districtsTask = _districtCollection.Find(x => x.IsActive).SortBy(x => x.DisplayOrder).ToListAsync();
        var categoriesTask = _categoryCollection.Find(x => x.IsActive && x.IsFeatured).SortBy(x => x.DisplayOrder).ToListAsync();
        var reviewsTask = LoadReviewQuotesAsync(ReviewQuoteCount);
        await Task.WhenAll(staysTask, districtsTask, categoriesTask, reviewsTask);

        var stays = staysTask.Result;
        var allDistricts = districtsTask.Result;
        var tiles = allDistricts.Where(d => d.IsFeatured).Select(d => (District: d, Stays: stays.Where(s => s.DistrictId == d.DistrictId).ToList())).Where(x => x.Stays.Count > 0).Select(x => new DistrictTileDto(x.District.DistrictId!, x.District.DistrictName, x.District.ImageUrl, x.Stays.Count, x.Stays.Min(s => s.PricePerNight))).ToList();
        var categories = categoriesTask.Result.Select(c => new CategoryTileDto(c.CategoryId!, c.CategoryName, c.Icon, stays.Count(s => s.CategoryId == c.CategoryId))).Where(x => x.StayCount > 0).ToList();

        return new HomePageDto(ToOptions(allDistricts.Select(d => new FilterOption(d.DistrictId!, d.DistrictName))), tiles, categories, Order(stays.Where(s => s.IsFeatured).ToList(), StaySort.Rating).Take(FeaturedCount).ToList(), reviewsTask.Result);
    }

    public async Task<StayFilterCatalog> GetFilterCatalogAsync()
    {
        var districtsTask = _districtCollection.Find(x => x.IsActive).ToListAsync();
        var categoriesTask = _categoryCollection.Find(x => x.IsActive).ToListAsync();
        var amenitiesTask = _amenityCollection.Find(x => x.IsActive).ToListAsync();
        await Task.WhenAll(districtsTask, categoriesTask, amenitiesTask);

        var districts = ToOptions(districtsTask.Result.Select(d => new FilterOption(d.DistrictId!, d.DistrictName, Description: d.Description)));
        var categories = ToOptions(categoriesTask.Result.Select(c => new FilterOption(c.CategoryId!, c.CategoryName, c.Icon)));
        var amenities = ToOptions(amenitiesTask.Result.Select(a => new FilterOption(a.AmenityId!, a.AmenityName, a.Icon)));
        return new StayFilterCatalog(districts, categories, amenities);
    }

    public async Task<StayListResult> GetStayListAsync(StayListQuery query)
    {
        var (districts, categories, amenities) = await GetFilterCatalogAsync();

        var (checkIn, checkOut, dateProblem) = StayDateRules.Validate(query.CheckIn, query.CheckOut, MilanTime.Today);
        var dateError = dateProblem is { } problem ? $"Stay.Dates{problem}" : null;
        var (minPrice, maxPrice) = (query.MinPrice is > 0 ? query.MinPrice : null, query.MaxPrice is > 0 ? query.MaxPrice : null);
        if (minPrice > maxPrice) (minPrice, maxPrice) = (maxPrice, minPrice);

        // Values that do not match an available option are dropped, so the form and the results always agree.
        var normalized = query with
        {
            DistrictId = districts.Any(x => x.Id == query.DistrictId) ? query.DistrictId : null,
            CategoryId = categories.Any(x => x.Id == query.CategoryId) ? query.CategoryId : null,
            AmenityIds = query.AmenityIds.Where(id => amenities.Any(x => x.Id == id)).Distinct().ToList(),
            CheckIn = checkIn,
            CheckOut = checkOut,
            Guests = query.Guests is >= 1 and <= StayListQuery.MaxGuests ? query.Guests : null,
            MinPrice = minPrice,
            MaxPrice = maxPrice,
            MinRating = query.MinRating is 4 or 4.5 ? query.MinRating : null,
            Sort = Enum.IsDefined(query.Sort) ? query.Sort : StaySort.Recommended
        };

        var builder = Builders<House>.Filter;
        var filter = builder.Eq(x => x.IsActive, true);
        if (normalized.DistrictId is { } districtId) filter &= builder.Eq(x => x.DistrictId, districtId);
        if (normalized.CategoryId is { } categoryId) filter &= builder.Eq(x => x.CategoryId, categoryId);
        if (normalized.Guests is { } guests) filter &= builder.Gte(x => x.GuestCapacity, guests);
        if (normalized.MinPrice is { } min) filter &= builder.Gte(x => x.PricePerNight, min);
        if (normalized.MaxPrice is { } max) filter &= builder.Lte(x => x.PricePerNight, max);
        if (normalized.AmenityIds.Count > 0) filter &= builder.All(x => x.AmenityIds, normalized.AmenityIds);
        if (checkIn is { } from && checkOut is { } to)
        {
            var booked = await FindBookedHouseIdsAsync(from, to);
            if (booked.Count > 0) filter &= builder.Nin(x => x.HouseId, booked);
        }

        var stays = await LoadCardsAsync(filter);
        if (normalized.MinRating is { } minRating) stays = stays.Where(s => s.RatingAverage >= minRating).ToList();

        var ordered = Order(stays, normalized.Sort).ToList();
        var pageCount = Math.Max(1, (int)Math.Ceiling(ordered.Count / (double)StayListQuery.PageSize));
        normalized = normalized with { Page = Math.Clamp(normalized.Page, 1, pageCount) };
        var page = ordered.Skip((normalized.Page - 1) * StayListQuery.PageSize).Take(StayListQuery.PageSize).ToList();
        int? nights = checkIn is { } start && checkOut is { } end ? end.DayNumber - start.DayNumber : null;
        var map = normalized.Map ? await LoadMapPointsAsync(ordered) : (Points: new List<StayMapPoint>(), Missing: 0);

        return new StayListResult(normalized, page, ordered.Count, pageCount, nights, dateError, districts, categories, amenities, map.Points, map.Missing);
    }

    public async Task<StayDetailDto?> GetStayDetailAsync(string id, StayDetailQuery query)
    {
        if (!ObjectId.TryParse(id, out _)) return null;

        var house = await _houseCollection.Find(x => x.HouseId == id && x.IsActive).FirstOrDefaultAsync();
        if (house is null) return null;

        var today = MilanTime.Today;
        var districtTask = _districtCollection.Find(x => x.DistrictId == house.DistrictId).FirstOrDefaultAsync();
        var categoryTask = _categoryCollection.Find(x => x.CategoryId == house.CategoryId).FirstOrDefaultAsync();
        var amenitiesTask = _amenityCollection.Find(Builders<Amenity>.Filter.In(x => x.AmenityId, house.AmenityIds) & Builders<Amenity>.Filter.Eq(x => x.IsActive, true)).ToListAsync();
        var reviewsTask = LoadStayReviewsAsync(id);
        var similarTask = LoadSimilarAsync(house);
        var bookedTask = LoadBookedRangesAsync(id, today);
        var summaryTask = LoadReviewSummaryAsync(id);
        await Task.WhenAll(districtTask, categoryTask, amenitiesTask, reviewsTask, similarTask, bookedTask, summaryTask);

        var district = districtTask.Result;
        var images = house.Images.Where(url => !string.IsNullOrWhiteSpace(url)).ToList();
        if (images.Count == 0 && !string.IsNullOrWhiteSpace(house.ImageUrl)) images.Add(house.ImageUrl);
        var amenities = ToOptions(amenitiesTask.Result.Select(a => new FilterOption(a.AmenityId!, a.AmenityName, a.Icon)));

        var booked = bookedTask.Result;
        var (quote, quoteError) = BuildQuote(house.PricePerNight, query, booked, today);

        var availability = BuildAvailability(today, query.Month, quote?.CheckIn, booked);
        var normalized = query with
        {
            Guests = NormalizeGuests(query.Guests, house.GuestCapacity),
            Month = query.Month is null ? null : availability.Month.ToString("yyyy-MM", CultureInfo.InvariantCulture)
        };

        return new StayDetailDto(house.HouseId!, house.Title, house.Description, house.DistrictId, district?.DistrictName, district?.Description, categoryTask.Result?.CategoryName, house.Address, house.Latitude, house.Longitude, house.PricePerNight, house.GuestCapacity, house.BedroomCount, house.BedCount, house.BathroomCount, house.SquareMeters, images, amenities, reviewsTask.Result, similarTask.Result, normalized, availability, quote, quoteError, summaryTask.Result);
    }

    public async Task<BookingSummaryDto?> GetBookingSummaryAsync(string id, StayDetailQuery query)
    {
        if (!ObjectId.TryParse(id, out _)) return null;

        var house = await _houseCollection.Find(x => x.HouseId == id && x.IsActive).FirstOrDefaultAsync();
        if (house is null) return null;

        var today = MilanTime.Today;
        var districtTask = _districtCollection.Find(x => x.DistrictId == house.DistrictId).FirstOrDefaultAsync();
        var bookedTask = LoadBookedRangesAsync(id, today);
        await Task.WhenAll(districtTask, bookedTask);

        var (quote, _) = BuildQuote(house.PricePerNight, query, bookedTask.Result, today);
        var image = house.Images.FirstOrDefault(url => !string.IsNullOrWhiteSpace(url)) ?? house.ImageUrl;
        return new BookingSummaryDto(house.HouseId!, house.Title, districtTask.Result?.DistrictName, image, house.PricePerNight, house.GuestCapacity, NormalizeGuests(query.Guests, house.GuestCapacity) ?? 1, quote);
    }

    public async Task<IReadOnlyList<StayCardDto>> GetStayCardsAsync(IReadOnlyList<string> ids)
    {
        var valid = ids.Where(id => ObjectId.TryParse(id, out _)).Distinct().Take(MaxFavorites).ToList();
        if (valid.Count == 0) return [];

        var cards = await LoadCardsAsync(Builders<House>.Filter.In(x => x.HouseId, valid) & Builders<House>.Filter.Eq(x => x.IsActive, true));
        return cards.OrderBy(card => valid.IndexOf(card.HouseId)).ToList();
    }

    public async Task<IReadOnlyList<string>> GetActiveStayIdsAsync()
    {
        return await _houseCollection.Find(x => x.IsActive).Project(x => x.HouseId!).ToListAsync();
    }

    private static (StayQuoteDto? Quote, string? ErrorKey) BuildQuote(decimal pricePerNight, StayDetailQuery query, IReadOnlyList<BookedRange> booked, DateOnly today)
    {
        var (checkIn, checkOut, problem) = StayDateRules.Validate(query.CheckIn, query.CheckOut, today);
        if (problem is { } dateProblem) return (null, $"Detail.Dates{dateProblem}");
        if (checkIn is not { } from || checkOut is not { } to) return (null, null);
        if (StayDateRules.Overlaps(from, to, booked)) return (null, "Detail.DatesBooked");

        var nights = to.DayNumber - from.DayNumber;
        return (new StayQuoteDto(from, to, nights, nights * pricePerNight), null);
    }

    private static int? NormalizeGuests(int? guests, int capacity) => guests is { } count && count >= 1 && count <= capacity ? count : null;

    private static List<FilterOption> ToOptions(IEnumerable<FilterOption> options)
    {
        var comparer = StringComparer.Create(CultureInfo.CurrentCulture, ignoreCase: true);
        return options.OrderBy(x => x.Name.ToString(), comparer).ToList();
    }

    private static IEnumerable<StayCardDto> Order(IReadOnlyList<StayCardDto> stays, StaySort sort)
    {
        var reviewCount = stays.Sum(s => s.ReviewCount);
        var overall = reviewCount == 0 ? 0 : stays.Sum(s => (s.RatingAverage ?? 0) * s.ReviewCount) / reviewCount;
        double Score(StayCardDto stay) => RatingSummary.Weighted(stay.RatingAverage, stay.ReviewCount, overall);
        var title = StringComparer.Create(CultureInfo.CurrentCulture, ignoreCase: true);

        var ordered = sort switch
        {
            StaySort.PriceLow => stays.OrderBy(s => s.PricePerNight).ThenByDescending(Score),
            StaySort.PriceHigh => stays.OrderByDescending(s => s.PricePerNight).ThenByDescending(Score),
            StaySort.Rating => stays.OrderByDescending(Score),
            StaySort.Newest => stays.OrderByDescending(s => s.CreatedDate),
            _ => stays.OrderByDescending(s => s.IsFeatured).ThenByDescending(Score)
        };
        return ordered.ThenBy(s => s.Title.ToString(), title);
    }

    private static StayAvailabilityDto BuildAvailability(DateOnly today, string? month, DateOnly? selected, IReadOnlyList<BookedRange> booked)
    {
        var first = new DateOnly(today.Year, today.Month, 1);
        var lastDay = today.AddDays(CreateReservationDto.MaxDaysAhead);
        var last = new DateOnly(lastDay.Year, lastDay.Month, 1);

        var requested = DateOnly.TryParseExact(month, "yyyy-MM", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed) ? parsed : selected is { } day ? new DateOnly(day.Year, day.Month, 1) : first;
        var start = requested < first ? first : requested > last.AddMonths(-1) ? last.AddMonths(-1) : requested;
        return new StayAvailabilityDto(today, start, first, last, booked);
    }

    private async Task<List<BookedRange>> LoadBookedRangesAsync(string houseId, DateOnly today)
    {
        var builder = Builders<Reservation>.Filter;
        var filter = builder.Eq(x => x.HouseId, houseId) & builder.Ne(x => x.Status, ReservationStatus.Cancelled) & builder.Gt(x => x.CheckOutDate, ToUtc(today));
        var reservations = await _reservationCollection.Find(filter).SortBy(x => x.CheckInDate).Project(x => new { x.CheckInDate, x.CheckOutDate }).ToListAsync();
        return reservations.Select(r => new BookedRange(DateOnly.FromDateTime(r.CheckInDate), DateOnly.FromDateTime(r.CheckOutDate))).ToList();
    }

    private async Task<LocalizedText?> LoadReviewSummaryAsync(string houseId)
    {
        var builder = Builders<Review>.Filter;
        // "Published" here must match ReviewService.PublishedFilter: approved and visible.
        var published = builder.Eq(x => x.HouseId, houseId) & builder.Eq(x => x.Status, ReviewStatus.Approved) & builder.Eq(x => x.IsActive, true);
        var insightTask = _insightCollection.Find(x => x.HouseId == houseId).FirstOrDefaultAsync();
        var idsTask = _reviewCollection.Find(published).Project(x => x.ReviewId!).ToListAsync();
        await Task.WhenAll(insightTask, idsTask);

        var insight = insightTask.Result;
        if (insight is null || idsTask.Result.Count < ReviewInsightRules.MinReviewsForPublicSummary) return null;
        return ReviewInsightRules.Status(idsTask.Result, insight.Fingerprint) == InsightStatus.Current ? insight.Summary : null;
    }

    private async Task<StayReviewsDto> LoadStayReviewsAsync(string houseId)
    {
        var builder = Builders<Review>.Filter;
        // "Published" here must match ReviewService.PublishedFilter: approved and visible.
        var published = builder.Eq(x => x.HouseId, houseId) & builder.Eq(x => x.Status, ReviewStatus.Approved) & builder.Eq(x => x.IsActive, true);
        var customerLookup = $"{{ $lookup: {{ from: '{_customerCollectionName}', localField: 'AppUserId', foreignField: '_id', as: 'Customer' }} }}";
        const string project = "{ $project: { _id: 0, Comment: 1, Translation: 1, Rating: 1, CreatedDate: 1, CustomerFirstName: { $first: '$Customer.FirstName' }, CustomerLastName: { $first: '$Customer.LastName' } } }";
        var countsTask = _reviewCollection.Aggregate().Match(published).Group(x => x.Rating, g => new { Rating = g.Key, Count = g.Count() }).ToListAsync();
        var latestTask = _reviewCollection.Aggregate().Match(published).SortByDescending(x => x.CreatedDate).Limit(StayReviewsDto.LatestCount).AppendStage<BsonDocument>(customerLookup).AppendStage<StayReviewDto>(project).ToListAsync();
        await Task.WhenAll(countsTask, latestTask);

        var distribution = new int[5];
        foreach (var item in countsTask.Result)
        {
            if (item.Rating is >= 1 and <= 5) distribution[item.Rating - 1] = item.Count;
        }
        return new StayReviewsDto(distribution, latestTask.Result);
    }

    private async Task<List<StayCardDto>> LoadSimilarAsync(House house)
    {
        var builder = Builders<House>.Filter;
        var filter = builder.Eq(x => x.IsActive, true) & builder.Ne(x => x.HouseId, house.HouseId) & (builder.Eq(x => x.DistrictId, house.DistrictId) | builder.Eq(x => x.CategoryId, house.CategoryId));
        var candidates = await LoadCardsAsync(filter);

        // OrderBy is stable, so stays with the same closeness keep their rating order.
        return Order(candidates, StaySort.Rating).OrderByDescending(s => (s.DistrictId == house.DistrictId ? 2 : 0) + (s.CategoryId == house.CategoryId ? 1 : 0)).Take(SimilarCount).ToList();
    }

    private async Task<(List<StayMapPoint> Points, int Missing)> LoadMapPointsAsync(IReadOnlyList<StayCardDto> stays)
    {
        if (stays.Count == 0) return ([], 0);

        var builder = Builders<House>.Filter;
        var filter = builder.In(x => x.HouseId, stays.Select(s => s.HouseId)) & builder.Ne(x => x.Latitude, null) & builder.Ne(x => x.Longitude, null);
        var locations = await _houseCollection.Find(filter).Project(x => new { x.HouseId, x.Latitude, x.Longitude }).ToListAsync();
        var byId = locations.ToDictionary(x => x.HouseId!, x => (Latitude: x.Latitude!.Value, Longitude: x.Longitude!.Value));

        var points = new List<StayMapPoint>();
        foreach (var stay in stays)
        {
            if (byId.TryGetValue(stay.HouseId!, out var location)) points.Add(new StayMapPoint(stay, location.Latitude, location.Longitude));
        }
        return (points, stays.Count - points.Count);
    }

    private async Task<List<string>> FindBookedHouseIdsAsync(DateOnly checkIn, DateOnly checkOut)
    {
        var builder = Builders<Reservation>.Filter;
        // Same overlap rule as ReservationService.FindOverlapAsync: half-open stays, cancellations ignored.
        var filter = builder.Ne(x => x.Status, ReservationStatus.Cancelled) & builder.Lt(x => x.CheckInDate, ToUtc(checkOut)) & builder.Gt(x => x.CheckOutDate, ToUtc(checkIn));
        var cursor = await _reservationCollection.DistinctAsync(x => x.HouseId, filter);
        return await cursor.ToListAsync();
    }

    private async Task<List<StayCardDto>> LoadCardsAsync(FilterDefinition<House> filter)
    {
        var districtLookup = $"{{ $lookup: {{ from: '{_districtCollection.CollectionNamespace.CollectionName}', localField: 'DistrictId', foreignField: '_id', as: 'District' }} }}";
        var categoryLookup = $"{{ $lookup: {{ from: '{_categoryCollection.CollectionNamespace.CollectionName}', localField: 'CategoryId', foreignField: '_id', as: 'Category' }} }}";
        // "Published" here must match ReviewService.PublishedFilter: approved and visible.
        var ratingLookup = $"{{ $lookup: {{ from: '{_reviewCollection.CollectionNamespace.CollectionName}', let: {{ houseId: '$_id' }}, pipeline: [ {{ $match: {{ $expr: {{ $and: [ {{ $eq: ['$HouseId', '$$houseId'] }}, {{ $eq: ['$Status', 'Approved'] }}, {{ $eq: ['$IsActive', true] }} ] }} }} }}, {{ $group: {{ _id: null, average: {{ $avg: '$Rating' }}, count: {{ $sum: 1 }} }} }} ], as: 'Rating' }} }}";
        const string project = "{ $project: { DistrictId: 1, CategoryId: 1, Title: 1, PricePerNight: 1, GuestCapacity: 1, BedroomCount: 1, ImageUrl: 1, IsFeatured: 1, CreatedDate: 1, DistrictName: { $first: '$District.DistrictName' }, CategoryName: { $first: '$Category.CategoryName' }, RatingAverage: { $first: '$Rating.average' }, ReviewCount: { $ifNull: [{ $first: '$Rating.count' }, 0] } } }";

        return await _houseCollection.Aggregate().Match(filter).AppendStage<BsonDocument>(districtLookup).AppendStage<BsonDocument>(categoryLookup).AppendStage<BsonDocument>(ratingLookup).AppendStage<StayCardDto>(project).ToListAsync();
    }

    private async Task<List<ReviewQuoteDto>> LoadReviewQuotesAsync(int count)
    {
        var houseLookup = $"{{ $lookup: {{ from: '{_houseCollection.CollectionNamespace.CollectionName}', localField: 'HouseId', foreignField: '_id', as: 'House' }} }}";
        var customerLookup = $"{{ $lookup: {{ from: '{_customerCollectionName}', localField: 'AppUserId', foreignField: '_id', as: 'Customer' }} }}";
        const string project = "{ $project: { Comment: 1, Translation: 1, Rating: 1, HouseTitle: { $first: '$House.Title' }, CustomerFirstName: { $first: '$Customer.FirstName' }, CustomerLastName: { $first: '$Customer.LastName' }, CustomerCountry: { $first: '$Customer.Country' } } }";
        return await _reviewCollection.Aggregate().Match(x => x.IsActive && x.Status == ReviewStatus.Approved && x.Rating >= RatingSummary.PositiveMinRating).SortByDescending(x => x.CreatedDate).Limit(count).AppendStage<BsonDocument>(houseLookup).AppendStage<BsonDocument>(customerLookup).AppendStage<ReviewQuoteDto>(project).ToListAsync();
    }

    private static DateTime ToUtc(DateOnly date) => date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
}