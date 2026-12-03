using System.Linq.Expressions;
using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Stayora.Dtos.ReviewDtos;
using Stayora.Entities;
using Stayora.Services.Abstract;
using Stayora.Settings;

namespace Stayora.Services.Concrete;

public class ReviewService : IReviewService
{
    // Sekme tanımları: liste ve istatistikler aynı ifadeleri kullanır
    private static readonly Expression<Func<Review, bool>> PublishedFilter =
        x => x.IsActive && x.Status == ReviewStatus.Approved;

    private static readonly Expression<Func<Review, bool>> PendingFilter =
        x => x.IsActive && x.Status == ReviewStatus.Pending;

    private static readonly Expression<Func<Review, bool>> HiddenFilter =
        x => !x.IsActive || x.Status == ReviewStatus.Rejected;

    private readonly IMongoCollection<Review> _reviewCollection;
    private readonly IMapper _mapper;

    public ReviewService(IMongoDatabase database, IOptions<MongoDbSettings> settings, IMapper mapper)
    {
        _reviewCollection = database.GetCollection<Review>(settings.Value.ReviewCollectionName);
        _mapper = mapper;
    }

    public async Task<List<ResultReviewDto>> GetAllReviewsAsync(ReviewFilter filter = ReviewFilter.All)
    {
        Expression<Func<Review, bool>> predicate = filter switch
        {
            ReviewFilter.Published => PublishedFilter,
            ReviewFilter.Pending => PendingFilter,
            ReviewFilter.Hidden => HiddenFilter,
            _ => x => true
        };

        var values = await _reviewCollection.Find(predicate)
            .SortByDescending(x => x.CreatedDate)
            .ToListAsync();
        return _mapper.Map<List<ResultReviewDto>>(values);
    }

    public async Task<GetByIdReviewDto?> GetByIdReviewAsync(string id)
    {
        var value = await _reviewCollection.Find(x => x.ReviewId == id).FirstOrDefaultAsync();
        return _mapper.Map<GetByIdReviewDto?>(value);
    }

    public async Task CreateReviewAsync(CreateReviewDto createReviewDto)
    {
        // Status (Pending), IsActive (true) ve CreatedDate (şimdi) entity varsayılanlarından gelir
        var review = _mapper.Map<Review>(createReviewDto);
        await _reviewCollection.InsertOneAsync(review);
    }

    public async Task<bool> DeleteReviewAsync(string id)
    {
        var result = await _reviewCollection.DeleteOneAsync(x => x.ReviewId == id);
        return result.DeletedCount > 0;
    }

    public async Task<bool> SetStatusAsync(string id, ReviewStatus status)
    {
        var update = Builders<Review>.Update.Set(x => x.Status, status);
        var result = await _reviewCollection.UpdateOneAsync(x => x.ReviewId == id, update);
        return result.MatchedCount > 0;
    }

    public async Task<bool> SetActiveAsync(string id, bool isActive)
    {
        var update = Builders<Review>.Update.Set(x => x.IsActive, isActive);
        var result = await _reviewCollection.UpdateOneAsync(x => x.ReviewId == id, update);
        return result.MatchedCount > 0;
    }

    public async Task<ReviewStatisticsDto> GetStatisticsAsync()
    {
        // 1) Yayındaki yorumları puana göre grupla: en fazla 5 satır döner
        var groups = await _reviewCollection.Aggregate()
            .Match(PublishedFilter)
            .Group(x => x.Rating, g => new { Rating = g.Key, Count = g.Count() })
            .ToListAsync();

        var distribution = Enumerable.Range(1, 5).ToDictionary(r => r, r => 0L);
        foreach (var g in groups)
        {
            distribution[g.Rating] = g.Count;
        }

        var publishedCount = distribution.Values.Sum();
        var ratingSum = distribution.Sum(d => d.Key * d.Value);
        var average = publishedCount == 0
            ? 0
            : Math.Round((double)ratingSum / publishedCount, 1, MidpointRounding.AwayFromZero);

        // 2) Diğer sayılar
        var last30Days = DateTime.UtcNow.AddDays(-30);

        return new ReviewStatisticsDto
        {
            TotalCount = await _reviewCollection.CountDocumentsAsync(x => true),
            PublishedCount = publishedCount,
            PendingCount = await _reviewCollection.CountDocumentsAsync(PendingFilter),
            HiddenCount = await _reviewCollection.CountDocumentsAsync(HiddenFilter),
            Last30DaysCount = await _reviewCollection.CountDocumentsAsync(x => x.CreatedDate >= last30Days),
            AverageRating = average,
            RatingDistribution = distribution
        };
    }
}