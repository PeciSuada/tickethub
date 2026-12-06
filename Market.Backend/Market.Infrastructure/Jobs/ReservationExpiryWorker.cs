using Market.Application.Abstractions;
using Market.Application.Modules.Sales.Reservations;
using Market.Shared.Options;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Market.Infrastructure.Jobs;

/// <summary>
/// Background job: every ReservationExpiry:IntervalSeconds it marks the expired active reservations as Expired
/// and frees their seats (the same code that runs before every new reservation).
/// The job is a singleton, but the database context is scoped, so every run creates its own scope.
/// </summary>
public sealed class ReservationExpiryWorker(
    IServiceScopeFactory scopeFactory,
    IOptions<ReservationExpiryOptions> options,
    TimeProvider clock,
    ILogger<ReservationExpiryWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var seconds = options.Value.IntervalSeconds;
        logger.LogInformation("Reservation expiry job started (every {Seconds} s).", seconds);

        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(seconds));

        try
        {
            do
            {
                await ReleaseOnceAsync(stoppingToken);
            }
            while (await timer.WaitForNextTickAsync(stoppingToken));
        }
        catch (OperationCanceledException)
        {
            // the application is shutting down: normal end of the job
        }

        logger.LogInformation("Reservation expiry job stopped.");
    }

    private async Task ReleaseOnceAsync(CancellationToken ct)
    {
        try
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var ctx = scope.ServiceProvider.GetRequiredService<IAppDbContext>();

            int released = await ReservationExpiry.ReleaseExpiredAsync(ctx, clock.GetUtcNow().UtcDateTime, null, ct);

            if (released > 0)
                logger.LogInformation("Released {Count} expired reservation(s).", released);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            // One failed run (e.g. the database is restarting) must not stop the job: the next run tries again.
            logger.LogError(ex, "Releasing expired reservations failed. The next run will try again.");
        }
    }
}