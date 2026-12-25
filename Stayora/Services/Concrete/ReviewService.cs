using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using Stayora.Dtos;
using Stayora.Dtos.ReviewDtos;
using Stayora.Entities;
using Stayora.Infrastructure;
using Stayora.Services.Abstract;
using Stayora.Settings;

namespace Stayora.Services.Concrete;

public class ReviewService : IReviewService
{
    // The list tabs and the statistics share these definitions so their counts always agree.
    private static readonly FilterDefinition<Review> PublishedFilter = Builders<Review>.Filter.Where(x => x.IsActive && x.Status == ReviewStatus.Approved);
    private static readonly FilterDefinition<Review> PendingFilter = Builders<Review>.Filter.Where(x => x.IsActive && x.Status == ReviewStatus.Pending);
    private static readonly FilterDefinition<Review> HiddenFilter = Builders<Review>.Filter.Where(x => !x.IsActive || x.Status == ReviewStatus.Rejected);

    private readonly IMongoCollection<Review> _reviewCollection;
    private readonly IMongoCollection<Reservation> _reservationCollection;
    private readonly string _houseCollectionName;
    private readonly string _customerCollectionName;

    public ReviewService(IMongoDatabase database, IOptions<MongoDbSettings> settings)
    {
        _reviewCollection = database.GetCollection<Review>(settings.Value.ReviewCollectionName);
        _reservationCollection = database.GetCollection<Reservation>(settings.Value.ReservationCollectionName);
        _houseCollectionName = settings.Value.HouseCollectionName;
        _customerCollectionName = settings.Value.AppUserCollectionName;
    }

    public async Task<List<ReviewListItemDto>> GetReviewListAsync(ReviewListQuery query)
    {
        var builder = Builders<Review>.Filter;
        var filter = query.Filter switch { ReviewFilter.Published => PublishedFilter, ReviewFilter.Pending => PendingFilter, ReviewFilter.Hidden => HiddenFilter, _ => builder.Empty };
        if (ObjectId.TryParse(query.HouseId, out _)) filter &= builder.Eq(x => x.HouseId, query.HouseId);
        if (query.Rating is >= 1 and <= 5) filter &= builder.Eq(x => x.Rating, query.Rating.Value);

        var houseLookup = $"{{ $lookup: {{ from: '{_houseCollectionName}', localField: 'HouseId', foreignField: '_id', as: 'House' }} }}";
        var customerLookup = $"{{ $lookup: {{ from: '{_customerCollectionName}', localField: 'AppUserId', foreignField: '_id', as: 'Customer' }} }}";
        const string project = "{ $project: { HouseId: 1, CustomerId: '$AppUserId', Comment: 1, Rating: 1, CreatedDate: 1, IsActive: 1, Status: 1, HouseTitle: { $first: '$House.Title' }, CustomerFirstName: { $first: '$Customer.FirstName' }, CustomerLastName: { $first: '$Customer.LastName' } } }";

        return await _reviewCollection.Aggregate().Match(filter).SortByDescending(x => x.CreatedDate).AppendStage<BsonDocument>(houseLookup).AppendStage<BsonDocument>(customerLookup).AppendStage<ReviewListItemDto>(project).ToListAsync();
    }

    public async Task<ReviewStatisticsDto> GetStatisticsAsync()
    {
        var since = DateTime.UtcNow.AddDays(-ReviewStatisticsDto.RecentDays);
        var byRating = new BsonDocument("$group", new BsonDocument { { "_id", "$Rating" }, { "count", new BsonDocument("$sum", 1) } });
        var recent = new BsonDocument("$match", new BsonDocument("CreatedDate", new BsonDocument("$gte", since)));

        // One round trip: both distributions come from the same snapshot of published reviews.
        var facet = new BsonDocument("$facet", new BsonDocument { { "all", new BsonArray { byRating } }, { "recent", new BsonArray { recent, byRating } } });
        var result = await _reviewCollection.Aggregate().Match(PublishedFilter).AppendStage<BsonDocument>(facet).FirstAsync();

        return new ReviewStatisticsDto
        {
            TotalCount = await _reviewCollection.CountDocumentsAsync(FilterDefinition<Review>.Empty),
            PendingCount = await _reviewCollection.CountDocumentsAsync(PendingFilter),
            HiddenCount = await _reviewCollection.CountDocumentsAsync(HiddenFilter),
            NewInRecentDays = await _reviewCollection.CountDocumentsAsync(x => x.CreatedDate >= since),
            Published = ToSummary(result["all"]),
            PublishedInRecentDays = ToSummary(result["recent"])
        };
    }
    
    public async Task<IReadOnlyList<RuleViolation>> CreateReviewAsync(CreateReviewDto dto)
    {
        var reservation = ObjectId.TryParse(dto.ReservationId, out _) ? await _reservationCollection.Find(x => x.ReservationId == dto.ReservationId).FirstOrDefaultAsync() : null;
        if (reservation is null) return [RuleViolation.Of(string.Empty, "Review.ReservationNotFound")];

        var hasReview = await _reviewCollection.Find(x => x.ReservationId == dto.ReservationId).AnyAsync();
        if (!ReviewRules.CanBeReviewed(reservation.Status, hasReview)) return [RuleViolation.Of(string.Empty, "Review.ReservationNotEligible")];

        // House and customer come from the reservation, never from the form.
        try
        {
            await _reviewCollection.InsertOneAsync(new Review { ReservationId = reservation.ReservationId, HouseId = reservation.HouseId, AppUserId = reservation.AppUserId, Rating = dto.Rating!.Value, Comment = dto.Comment!.Trim(), Status = ReviewStatus.Pending, IsActive = true, CreatedDate = DateTime.UtcNow });
            return [];
        }
        catch (MongoWriteException e) when (e.IsDuplicateKey())
        {
            return [RuleViolation.Of(string.Empty, "Review.ReservationNotEligible")];
        }
    }

    public async Task<ModerationOutcome> ChangeStatusAsync(string id, ReviewStatus target)
    {
        var review = await FindAsync(id);
        if (review is null) return ModerationOutcome.NotFound;
        if (!ReviewRules.CanChange(review.Status, target)) return ModerationOutcome.NotAllowed;

        var result = await _reviewCollection.UpdateOneAsync(x => x.ReviewId == id && x.Status == review.Status, Builders<Review>.Update.Set(x => x.Status, target));
        return result.ModifiedCount > 0 ? ModerationOutcome.Changed : ModerationOutcome.Conflict;
    }

    public async Task<ModerationOutcome> SetVisibilityAsync(string id, bool isActive)
    {
        var review = await FindAsync(id);
        if (review is null) return ModerationOutcome.NotFound;
        if (!ReviewRules.CanChangeVisibility(review.Status)) return ModerationOutcome.NotAllowed;

        var result = await _reviewCollection.UpdateOneAsync(x => x.ReviewId == id && x.Status == ReviewStatus.Approved, Builders<Review>.Update.Set(x => x.IsActive, isActive));
        return result.MatchedCount > 0 ? ModerationOutcome.Changed : ModerationOutcome.Conflict;
    }

    private async Task<Review?> FindAsync(string id) => ObjectId.TryParse(id, out _) ? await _reviewCollection.Find(x => x.ReviewId == id).FirstOrDefaultAsync() : null;
    public async Task<bool> DeleteReviewAsync(string id)
    {
        if (!ObjectId.TryParse(id, out _)) return false;
        var result = await _reviewCollection.DeleteOneAsync(x => x.ReviewId == id);
        return result.DeletedCount > 0;
    }
    private static RatingSummary ToSummary(BsonValue groups) => RatingSummary.From(groups.AsBsonArray.Where(x => x["_id"].IsNumeric).Select(x => (x["_id"].ToInt32(), x["count"].ToInt64())));

}