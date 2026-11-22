using Aries.Bookings.Api.Errors;
using Aries.Bookings.Services;

namespace Aries.Bookings.Api.Background;

/// <summary>
/// BOOK-7's auto-release (api-contract C8.6.1.3): once a minute on the app's <see cref="TimeProvider"/>, the first run one
/// interval after the host starts and never at start-up, each run in a scope of its own releasing what is due as the
/// <see cref="Actor.System"/>.
/// </summary>
internal sealed class BookingReleaseService(
    IServiceScopeFactory scopes, TimeProvider clock, SecretRedactor redactor, ILogger<BookingReleaseService> logger)
    : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromMinutes(1);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(Interval, clock);
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            await RunAsync(stoppingToken);
        }
    }

    /// <summary>
    /// One run, isolated: whatever it throws is logged and the loop goes on to the next tick, so one failure (a dropped
    /// connection) never stops the job or the host. Shutdown is not a failure and is left to end the loop.
    /// </summary>
    private async Task RunAsync(CancellationToken ct)
    {
        try
        {
            await ReleaseDueAsync(ct);
        }
        catch (Exception exception) when (!ct.IsCancellationRequested)
        {
            // Architecture C10: the redacted text only, never the exception object, whose message could carry a secret.
            logger.LogError("Release run failed: nothing was released, the next run tries again. {Details}", redactor.Redact(exception.ToString()));
        }
    }

    private async Task ReleaseDueAsync(CancellationToken ct)
    {
        using var scope = scopes.CreateScope();
        var result = await scope.ServiceProvider.GetRequiredService<IBookingService>().ReleaseDueAsync(Actor.System, ct);
        if (!result.IsSuccess)
        {
            logger.LogWarning("Release run refused by {RuleId}: nothing was released, the next run tries again", result.Violations[0].RuleId);
        }
        else if (result.Value.Count > 0)
        {
            logger.LogInformation("Release run released {Count} booking(s) that were not checked in", result.Value.Count);
        }
    }
}
