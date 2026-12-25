using Microsoft.Extensions.Options;
using Stayora.Services.Abstract;
using Stayora.Services.Concrete;
using Stayora.Settings;

namespace Stayora.Seeding;

public class ReviewTranslationWarmup(IServiceScopeFactory scopeFactory, IOptions<GeminiSettings> geminiOptions, ILogger<ReviewTranslationWarmup> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!geminiOptions.Value.IsConfigured) return;

        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using var scope = scopeFactory.CreateScope();
                var result = await scope.ServiceProvider.GetRequiredService<IReviewTranslationService>().TranslatePendingAsync(ReviewTranslationService.BatchSize, stoppingToken);
                if (result.Failure is { } failure)
                {
                    logger.LogWarning("Review translation stopped ({Failure}); {Remaining} reviews can be translated from the admin panel.", failure, result.Remaining);
                    return;
                }

                if (result.Translated > 0) logger.LogInformation("{Translated} reviews translated, {Remaining} remaining.", result.Translated, result.Remaining);
                if (result.Remaining == 0) return;
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
        }
        catch (Exception e)
        {
            logger.LogError("Review translation failed ({Error}).", e.GetType().Name);
        }
    }
}