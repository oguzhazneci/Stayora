using Stayora.Services.Abstract;

namespace Stayora.Services.Concrete;

public class ReservationEmailWorker(ReservationNotifier notifier, IServiceScopeFactory scopeFactory, ILogger<ReservationEmailWorker> logger) : BackgroundService
{
    private static readonly TimeSpan[] RetryDelays = [TimeSpan.FromSeconds(5), TimeSpan.FromSeconds(30)];

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var job in notifier.Reader.ReadAllAsync(stoppingToken)) await ProcessAsync(job, stoppingToken);
    }

    // Only the exception type is logged: SMTP error texts can contain the recipient's address.
    private async Task ProcessAsync(ReservationEmailJob job, CancellationToken stoppingToken)
    {
        for (var attempt = 0; ; attempt++)
        {
            try
            {
                using var scope = scopeFactory.CreateScope();
                var message = await scope.ServiceProvider.GetRequiredService<ReservationEmailComposer>().ComposeAsync(job);
                if (message is null) return;

                await scope.ServiceProvider.GetRequiredService<IEmailSender>().SendAsync(message, stoppingToken);
                logger.LogInformation("E-mail {Kind} sent for reservation {ReservationId}.", job.Kind, job.ReservationId);
                return;
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception e) when (attempt < RetryDelays.Length)
            {
                logger.LogWarning("E-mail {Kind} for reservation {ReservationId} failed ({Error}); retry {Attempt}.", job.Kind, job.ReservationId, e.GetType().Name, attempt + 1);
                await Task.Delay(RetryDelays[attempt], stoppingToken);
            }
            catch (Exception e)
            {
                logger.LogError("E-mail {Kind} for reservation {ReservationId} could not be sent ({Error}).", job.Kind, job.ReservationId, e.GetType().Name);
                return;
            }
        }
    }
}
