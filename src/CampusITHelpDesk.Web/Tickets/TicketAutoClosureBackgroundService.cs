using CampusITHelpDesk.Application.Tickets;

namespace CampusITHelpDesk.Web.Tickets;

public sealed class TicketAutoClosureBackgroundService(
    IServiceScopeFactory scopeFactory,
    TimeProvider clock,
    IConfiguration configuration,
    ILogger<TicketAutoClosureBackgroundService> logger) : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromSeconds(60);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!configuration.GetValue("AutomaticClosure:Enabled", true))
            return;

        // The host starts after database initialization. Run once immediately, then every 60 seconds.
        await SweepAsync(stoppingToken);
        using var timer = new PeriodicTimer(Interval, clock);
        while (await timer.WaitForNextTickAsync(stoppingToken))
            await SweepAsync(stoppingToken);
    }

    private async Task SweepAsync(CancellationToken cancellationToken)
    {
        try
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var service = scope.ServiceProvider.GetRequiredService<TicketAutoClosureService>();
            var result = await service.RunOnceAsync(cancellationToken);
            if (result.Failures > 0)
                logger.LogWarning("Automatic closure sweep encountered {FailureCount} persistence failures; retry on a subsequent sweep.", result.Failures);
            if (result.Closed > 0)
                logger.LogInformation("Automatic closure sweep closed {ClosedCount} tickets.", result.Closed);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Automatic closure sweep failed; retry on a subsequent sweep.");
        }
    }
}
