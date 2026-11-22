using System.Diagnostics;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Aries.Bookings.Api.Tests.Support;

/// <summary>How the one armed release run fails (F8/2): it throws, or it is refused as a stale save.</summary>
public enum ReleaseRunFailure
{
    /// <summary>The run throws <see cref="InvalidOperationException"/>, standing in for a dropped database connection.</summary>
    Throws,

    /// <summary>The run returns a BOOK-7 <c>Conflict</c>, the use case's own refusal of a stale save (C8.6.1.3).</summary>
    RefusedAsStale,
}

/// <summary>
/// Counts the release job's runs (each call of <see cref="IBookingService.ReleaseDueAsync"/>) and fails the first one
/// at or after an armed instant on the app's clock; every other run goes to the real service.
/// </summary>
public sealed class ReleaseRunGate(TimeProvider clock, ReleaseRunFailure failure, string thrownMessage)
{
    /// <summary>The plain marker text at the start of the throwing run's message (F8-5.2).</summary>
    public const string ProbeMarker = "Release run probe failure";

    /// <summary>
    /// What the throwing run throws, made at run time by the factory (F8/5, architecture C10): <see cref="ProbeMarker"/>,
    /// then secrets the job's Error entry must never show.
    /// </summary>
    public string ThrownMessage => thrownMessage;

    private readonly Lock gate = new();
    private DateTimeOffset failFrom = DateTimeOffset.MaxValue;
    private bool failed;
    private int completed;

    public ReleaseRunFailure Failure => failure;

    /// <summary>Runs finished so far (the failed one included).</summary>
    public int Completed => Volatile.Read(ref completed);

    /// <summary>The instant of the run that failed, once it has.</summary>
    public DateTimeOffset? FailedAt { get; private set; }

    /// <summary>The next run whose clock reading is at or after <paramref name="instant"/> fails, once.</summary>
    public void FailFirstRunFrom(DateTimeOffset instant)
    {
        lock (gate)
        {
            failFrom = instant;
            failed = false;
            FailedAt = null;
        }
    }

    public async Task<Result<IReadOnlyList<Guid>>> RunAsync(IBookingService real, Actor actor, CancellationToken ct)
    {
        try
        {
            var now = clock.GetUtcNow();
            bool failThis;
            lock (gate)
            {
                failThis = !failed && now >= failFrom;
                if (failThis)
                {
                    failed = true;
                    FailedAt = now;
                }
            }

            if (!failThis)
            {
                return await real.ReleaseDueAsync(actor, ct);
            }

            return failure == ReleaseRunFailure.Throws
                ? throw new InvalidOperationException(ThrownMessage)
                : Result<IReadOnlyList<Guid>>.Failure(new RuleViolation(
                    RuleIds.Book7,
                    ViolationKind.Conflict,
                    "A booking changed while the release ran, so nothing was released. The next run tries again."));
        }
        finally
        {
            Interlocked.Increment(ref completed);
        }
    }
}

/// <summary>The app's <see cref="IBookingService"/> with its release runs passed through a <see cref="ReleaseRunGate"/>.</summary>
public sealed class GatedReleaseBookingService(IBookingService real, ReleaseRunGate gate) : IBookingService
{
    public Task<Result<IReadOnlyList<Guid>>> ReleaseDueAsync(Actor actor, CancellationToken ct) => gate.RunAsync(real, actor, ct);

    public Task<Result<Page<BookingView>>> ListAsync(Actor actor, BookingQuery query, CancellationToken ct) => real.ListAsync(actor, query, ct);

    public Task<Result<BookingView>> GetAsync(Actor actor, Guid id, CancellationToken ct) => real.GetAsync(actor, id, ct);

    public Task<Result<BookingView>> GetForInviteAsync(Actor actor, Guid id, CancellationToken ct) => real.GetForInviteAsync(actor, id, ct);

    public Task<Result<BookingView>> CreateAsync(Actor actor, Guid resourceId, BookingDetails details, CancellationToken ct) =>
        real.CreateAsync(actor, resourceId, details, ct);

    public Task<Result<BookingView>> ChangeAsync(Actor actor, Guid id, BookingDetails details, CancellationToken ct) =>
        real.ChangeAsync(actor, id, details, ct);

    public Task<Result<BookingView>> CancelAsync(Actor actor, Guid id, string? reason, CancellationToken ct) => real.CancelAsync(actor, id, reason, ct);

    public Task<Result<BookingView>> ApproveAsync(Actor actor, Guid id, string? reason, CancellationToken ct) => real.ApproveAsync(actor, id, reason, ct);

    public Task<Result<BookingView>> RejectAsync(Actor actor, Guid id, string reason, CancellationToken ct) => real.RejectAsync(actor, id, reason, ct);

    public Task<Result<BookingView>> CheckInAsync(Actor actor, Guid id, CancellationToken ct) => real.CheckInAsync(actor, id, ct);

    public Task<Result<BookingView>> PreviewCreateAsync(Actor actor, Guid resourceId, BookingDetails details, CancellationToken ct) =>
        real.PreviewCreateAsync(actor, resourceId, details, ct);

    public Task<Result<BookingView>> PreviewChangeAsync(Actor actor, Guid id, BookingDetails details, CancellationToken ct) =>
        real.PreviewChangeAsync(actor, id, details, ct);

    public Task<Result<BookingView>> PreviewCancelAsync(Actor actor, Guid id, string? reason, CancellationToken ct) =>
        real.PreviewCancelAsync(actor, id, reason, ct);

    public Task<Result<IReadOnlyList<AvailableResource>>> SearchAvailabilityAsync(Actor actor, AvailabilityQuery query, CancellationToken ct) =>
        real.SearchAvailabilityAsync(actor, query, ct);

    public Task<Result<BlockCreation>> CreateBlockAsync(Actor actor, Guid resourceId, BlockDetails details, CancellationToken ct) =>
        real.CreateBlockAsync(actor, resourceId, details, ct);
}

/// <summary>
/// F8/2 (api-contract C8.6.1.3): the app with its <see cref="IBookingService"/> wrapped in a
/// <see cref="GatedReleaseBookingService"/> and its log lines captured. The real service is still the app's own
/// registration, resolved per scope. The job's timer starts at the host's start on <see cref="ApiFactory.Clock"/>, at a
/// whole minute, so each <see cref="StepOneMinuteAsync"/> fires exactly one tick and so exactly one run.
/// </summary>
public abstract class ReleaseRunApiFactory(PostgresFixture postgres, ReleaseRunFailure failure) : ApiFactory(postgres)
{
    /// <summary><c>ILogger&lt;BookingReleaseService&gt;</c>'s category (the type is internal to the Api).</summary>
    public const string ReleaseJobCategory = "Aries.Bookings.Api.Background.BookingReleaseService";

    private static readonly TimeSpan Limit = TimeSpan.FromSeconds(10);

    private ReleaseRunGate? gate;

    public CapturingLoggerProvider Logs { get; } = new();

    public ReleaseRunGate Gate => gate ??= new ReleaseRunGate(Clock, failure, ProbeMessage());

    /// <summary>
    /// A secret-shaped value made at run time (<c>sk-</c> and 16 hex characters from a new Guid), never a literal, so
    /// SecretRedactor's <c>sk-</c> pattern is what must hide it (architecture C10). It is only ever asserted absent.
    /// </summary>
    public string ProbeApiKey { get; } = "sk-" + Guid.NewGuid().ToString("N")[..16];

    /// <summary>
    /// The class's whole <c>ConnectionStrings:Migrations</c> value, one of SecretRedactor's configured secret values
    /// (architecture C10; the orchestrator's ruling on F8-5.1, option b: the whole value, not its bare password).
    /// </summary>
    public string ProbeConnectionString
    {
        get
        {
            Assert.False(string.IsNullOrEmpty(DatabaseConnectionString), "The class's Migrations connection string is not set yet.");
            return DatabaseConnectionString;
        }
    }

    /// <summary>The secrets the throwing run's message holds; no captured log text may show any of them.</summary>
    public IReadOnlyList<string> ProbeSecrets => [ProbeConnectionString, TestSigningKey, ProbeApiKey];

    /// <summary>Every captured line written since line number <paramref name="from"/>.</summary>
    public IReadOnlyList<string> LinesSince(int from) => [.. Logs.Lines.Skip(from)];

    private string ProbeMessage() => $"{ReleaseRunGate.ProbeMarker}: {ProbeConnectionString} {TestSigningKey} {ProbeApiKey}";

    /// <summary>The release job's entries at <paramref name="level"/> written since entry number <paramref name="from"/>.</summary>
    public IReadOnlyList<CapturedLogEntry> JobEntries(LogLevel level, int from = 0) =>
        [.. Logs.Entries.Skip(from).Where(entry => entry.Category == ReleaseJobCategory && entry.Level == level)];

    /// <summary>
    /// Moves the app's clock on one minute and waits (at most 10 s) for the one run that tick starts to finish. A job
    /// that no longer runs fails here, on an assertion.
    /// </summary>
    public async Task StepOneMinuteAsync(CancellationToken ct)
    {
        _ = Services; // the host (and so the job's timer) has started
        var before = Gate.Completed;
        Clock.Advance(TimeSpan.FromMinutes(1));
        var watch = Stopwatch.StartNew();
        while (watch.Elapsed < Limit)
        {
            if (Gate.Completed > before)
            {
                return;
            }

            await Task.Delay(20, ct);
        }

        Assert.Fail(
            $"No release run came within 10 s of the clock reaching {Clock.GetUtcNow():o}: the job runs once a minute, so one failed run must not stop it (api-contract C8.6.1.3).");
    }

    /// <summary>Steps the clock a minute at a time, one run each, until it reads <paramref name="instant"/>.</summary>
    public async Task StepToAsync(DateTimeOffset instant, CancellationToken ct)
    {
        Assert.True(instant >= Clock.GetUtcNow(), $"The clock is already past {instant:o}.");
        while (Clock.GetUtcNow() < instant)
        {
            await StepOneMinuteAsync(ct);
        }

        Assert.Equal(instant, Clock.GetUtcNow());
    }

    /// <summary>Waits (at most 10 s) until the release job has written an entry at <paramref name="level"/> since <paramref name="from"/>.</summary>
    public async Task<bool> AwaitJobEntryAsync(LogLevel level, int from, CancellationToken ct)
    {
        var watch = Stopwatch.StartNew();
        while (watch.Elapsed < Limit)
        {
            if (JobEntries(level, from).Count > 0)
            {
                return true;
            }

            await Task.Delay(20, ct);
        }

        return false;
    }

    protected override void ConfigureExtraTestServices(IServiceCollection services)
    {
        var registered = services.Last(descriptor => descriptor.ServiceType == typeof(IBookingService));
        var implementation = registered.ImplementationType;
        Assert.NotNull(implementation);
        services.Remove(registered);
        services.Add(new ServiceDescriptor(implementation, implementation, registered.Lifetime));
        services.Add(new ServiceDescriptor(
            typeof(IBookingService),
            provider => new GatedReleaseBookingService((IBookingService)provider.GetRequiredService(implementation), Gate),
            registered.Lifetime));
        services.AddSingleton<ILoggerProvider>(Logs);
    }
}

/// <summary>F8-2.1, F8-2.2, F8-2.5: the armed run throws.</summary>
public sealed class ThrowingReleaseRunApiFactory(PostgresFixture postgres) : ReleaseRunApiFactory(postgres, ReleaseRunFailure.Throws);

/// <summary>F8-2.4: the armed run is refused with a BOOK-7 <c>Conflict</c>, as a stale save is.</summary>
public sealed class RefusedReleaseRunApiFactory(PostgresFixture postgres) : ReleaseRunApiFactory(postgres, ReleaseRunFailure.RefusedAsStale);
