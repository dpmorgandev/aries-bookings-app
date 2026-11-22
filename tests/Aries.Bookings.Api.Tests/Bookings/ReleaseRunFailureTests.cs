using System.Diagnostics;
using System.Globalization;
using System.Net;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Aries.Bookings.Api.Tests.Bookings;

/// <summary>Shared steps for the F8/2 classes: a due booking of the test's own and the host's health.</summary>
internal static class ReleaseRunSteps
{
    public static CancellationToken Ct => TestContext.Current.CancellationToken;

    public static string Wire(DateTimeOffset instant) =>
        instant.ToUniversalTime().ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture);

    /// <summary>The first quarter-hour at or after the app's now: a booking starting there is on BOOK-2's grid.</summary>
    public static DateTimeOffset NextQuarter(ApiFactory factory)
    {
        var quarter = TimeSpan.FromMinutes(15).Ticks;
        var now = factory.Clock.GetUtcNow();
        return new DateTimeOffset((now.UtcTicks + quarter - 1) / quarter * quarter, TimeSpan.Zero);
    }

    /// <summary>A room of the test's own with one Confirmed, unchecked, hour-long booking on it from <paramref name="start"/>, by SQL.</summary>
    public static async Task<(TestResource Room, TestBooking Booking)> BookedAsync(
        ApiFactory factory, Guid id, string roomName, Guid forUserId, DateTimeOffset start, string title)
    {
        var room = await BookingApi.InsertRoomAsync(factory, id, roomName, 6, null, Ct);
        var booking = new TestBookingBuilder().WithId(id).OnResource(room.Id).From(start, start.AddHours(1)).For(forUserId)
            .WithTitle(title).Build();
        await BookingRows.InsertAsync(factory, booking, Ct);
        return (room, booking);
    }

    /// <summary>The host is still up: <c>ApplicationStopping</c> has not fired and <c>GET /health</c> is 200.</summary>
    public static async Task AssertHostStillRunningAsync(ApiFactory factory)
    {
        var lifetime = factory.Services.GetRequiredService<IHostApplicationLifetime>();
        Assert.False(
            lifetime.ApplicationStopping.IsCancellationRequested,
            "A failed release run stopped the host (BackgroundServiceExceptionBehavior.StopHost); one run's failure must be caught and logged (F8/2).");
        var health = await factory.CreateClient().GetAsync("/health", Ct);
        Assert.Equal(HttpStatusCode.OK, health.StatusCode);
    }

    /// <summary>Texts no log line may hold: the class's connection string, its password, the signing key and a live token.</summary>
    public static IEnumerable<string> Secrets(ApiFactory factory, SignedInUser signedIn)
    {
        yield return factory.DatabaseConnectionString;
        if (new NpgsqlConnectionStringBuilder(factory.DatabaseConnectionString).Password is { Length: > 0 } password)
        {
            yield return password;
        }

        yield return ApiFactory.TestSigningKey;
        yield return signedIn.AccessToken;
    }
}

/// <summary>
/// F8-2.1, F8-2.2 (BOOK-7, api-contract C8.6.1.3: the job "runs once a minute", so one failed run never stops the host
/// or the job). The app's <see cref="Aries.Bookings.Services.IBookingService"/> is wrapped so the first release run at the booking's
/// start + 16 min throws <see cref="InvalidOperationException"/> (a dropped connection); every other run is the real one.
/// The clock moves a minute at a time, one run per tick, so the next run is at start + 17 min and releases there.
/// F8-5.1, F8-5.2 (architecture C10 Redaction): the thrown message holds the whole Migrations connection string, the signing key and an
/// <c>sk-</c> value made at run time; the job's one Error entry attaches no exception object, carries the exception text
/// through SecretRedactor, and no captured line, message or exception text shows any of those secrets.
/// </summary>
public sealed class ReleaseRunThatThrowsTests(ThrowingReleaseRunApiFactory factory) : IClassFixture<ThrowingReleaseRunApiFactory>
{
    private const int Class = 88;

    private static CancellationToken Ct => ReleaseRunSteps.Ct;

    private static Guid Id(int n) => BookingApi.Id(Class, n);

    [Fact]
    [Trait("Rule", "BOOK-7")]
    [Trait("Rule", "BOOK-6")]
    public async Task After_a_release_run_that_throws_the_host_stays_up_and_the_next_run_releases_the_booking_at_start_plus_17()
    {
        var member = await factory.SharedMemberAsync();
        var start = ReleaseRunSteps.NextQuarter(factory);
        var (room, booking) = await ReleaseRunSteps.BookedAsync(factory, Id(1), "Akeake", member.User.Id, start, "Throwing-run check");
        factory.Gate.FailFirstRunFrom(start.AddMinutes(16));

        await factory.StepToAsync(start.AddMinutes(16), Ct);
        Assert.Equal(start.AddMinutes(16), factory.Gate.FailedAt);
        await factory.StepToAsync(start.AddMinutes(17), Ct);

        await ReleaseRunSteps.AssertHostStillRunningAsync(factory);
        Assert.Equal("Released", await BookingRows.StatusAsync(factory, booking.Id, Ct));
        var expected = new ExpectedBooking(
            booking.Id, "Booking", "Cancelled", room, ReleaseRunSteps.Wire(start), ReleaseRunSteps.Wire(start.AddHours(1)), 4,
            "Throwing-run check", Person.Of(member), Person.Of(member), null, null, null, "2026-11-23T09:00:00Z",
            ReleasedAt: ReleaseRunSteps.Wire(start.AddMinutes(17)));
        await BookingReadBack.AssertBookingAsync(member.Client, expected, Ct);
        var entry = Assert.Single(await AuditRows.ForEntityAsync(factory, booking.Id, Ct));
        Assert.Equal("booking.released", entry.Action);
        Assert.Equal(start.AddMinutes(17), entry.OccurredAt);
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public async Task A_release_run_that_throws_logs_one_Error_with_its_exception_and_no_secret_and_releases_nothing()
    {
        var member = await factory.SharedMemberAsync();
        var start = ReleaseRunSteps.NextQuarter(factory);
        var (_, booking) = await ReleaseRunSteps.BookedAsync(factory, Id(2), "Akiraho", member.User.Id, start, "Logged-run check");
        var logsFrom = factory.Logs.Entries.Count;
        factory.Gate.FailFirstRunFrom(start.AddMinutes(16));

        await factory.StepToAsync(start.AddMinutes(16), Ct);

        Assert.Equal(start.AddMinutes(16), factory.Gate.FailedAt);
        Assert.True(
            await factory.AwaitJobEntryAsync(LogLevel.Error, logsFrom, Ct),
            $"The release run that threw logged no Error entry under {ReleaseRunApiFactory.ReleaseJobCategory} within 10 s (F8/2).");
        Assert.Equal("Confirmed", await BookingRows.StatusAsync(factory, booking.Id, Ct));
        Assert.DoesNotContain(await AuditRows.ForEntityAsync(factory, booking.Id, Ct), entry => entry.Action == "booking.released");

        await factory.StepToAsync(start.AddMinutes(17), Ct);

        Assert.Equal("Released", await BookingRows.StatusAsync(factory, booking.Id, Ct));
        var error = Assert.Single(factory.JobEntries(LogLevel.Error, logsFrom));
        Assert.Null(error.Exception);
        Assert.False(string.IsNullOrWhiteSpace(error.Message));
        foreach (var secret in ReleaseRunSteps.Secrets(factory, member).Concat(factory.ProbeSecrets))
        {
            Assert.DoesNotContain(secret, error.Message, StringComparison.Ordinal);
        }
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public async Task A_release_run_that_throws_leaves_no_secret_in_any_captured_line_or_exception_text()
    {
        var member = await factory.SharedMemberAsync();
        var start = ReleaseRunSteps.NextQuarter(factory);
        await ReleaseRunSteps.BookedAsync(factory, Id(3), "Akepiro", member.User.Id, start, "Redacted-run check");
        var linesFrom = factory.Logs.Lines.Count;
        var entriesFrom = factory.Logs.Entries.Count;
        factory.Gate.FailFirstRunFrom(start.AddMinutes(16));

        await factory.StepToAsync(start.AddMinutes(16), Ct);

        Assert.Equal(start.AddMinutes(16), factory.Gate.FailedAt);
        Assert.True(
            await factory.AwaitJobEntryAsync(LogLevel.Error, entriesFrom, Ct),
            $"The release run that threw logged no Error entry under {ReleaseRunApiFactory.ReleaseJobCategory} within 10 s (F8/2).");
        var lines = factory.LinesSince(linesFrom);
        var entries = factory.Logs.Entries.Skip(entriesFrom).ToList();
        Assert.NotEmpty(lines);
        foreach (var secret in factory.ProbeSecrets)
        {
            Assert.DoesNotContain(lines, line => line.Contains(secret, StringComparison.Ordinal));
            Assert.DoesNotContain(entries, entry => entry.Message.Contains(secret, StringComparison.Ordinal));
            Assert.DoesNotContain(entries, entry => entry.Exception?.ToString().Contains(secret, StringComparison.Ordinal) == true);
        }
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public async Task A_release_run_that_throws_logs_one_Error_with_no_exception_attached_and_the_redacted_exception_text()
    {
        var member = await factory.SharedMemberAsync();
        var start = ReleaseRunSteps.NextQuarter(factory);
        var (_, booking) = await ReleaseRunSteps.BookedAsync(factory, Id(4), "Akatea", member.User.Id, start, "Diagnosable-run check");
        var entriesFrom = factory.Logs.Entries.Count;
        factory.Gate.FailFirstRunFrom(start.AddMinutes(16));

        await factory.StepToAsync(start.AddMinutes(16), Ct);

        Assert.Equal(start.AddMinutes(16), factory.Gate.FailedAt);
        Assert.True(
            await factory.AwaitJobEntryAsync(LogLevel.Error, entriesFrom, Ct),
            $"The release run that threw logged no Error entry under {ReleaseRunApiFactory.ReleaseJobCategory} within 10 s (F8/2).");
        Assert.Equal("Confirmed", await BookingRows.StatusAsync(factory, booking.Id, Ct));

        await factory.StepToAsync(start.AddMinutes(17), Ct);

        Assert.Equal("Released", await BookingRows.StatusAsync(factory, booking.Id, Ct));
        var error = Assert.Single(factory.JobEntries(LogLevel.Error, entriesFrom));
        Assert.Null(error.Exception);
        Assert.Contains(ReleaseRunGate.ProbeMarker, error.Message, StringComparison.Ordinal);
        Assert.Contains(nameof(InvalidOperationException), error.Message, StringComparison.Ordinal);
        Assert.Contains("[redacted]", error.Message, StringComparison.Ordinal);
    }
}

/// <summary>
/// F8-2.4 (BOOK-7, api-contract C8.6.1.3): the first release run at start + 16 min is refused with a BOOK-7
/// <c>Conflict</c>, the use case's answer to a stale save. The job logs one Warning naming BOOK-7 and no Error, the host
/// stays up, and the next run, at start + 17 min, releases the booking.
/// </summary>
public sealed class ReleaseRunRefusedAsStaleTests(RefusedReleaseRunApiFactory factory) : IClassFixture<RefusedReleaseRunApiFactory>
{
    private const int Class = 89;

    private static CancellationToken Ct => ReleaseRunSteps.Ct;

    private static Guid Id(int n) => BookingApi.Id(Class, n);

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public async Task A_release_run_refused_as_stale_logs_one_BOOK_7_Warning_and_no_Error_and_the_next_run_releases_at_start_plus_17()
    {
        var member = await factory.SharedMemberAsync();
        var start = ReleaseRunSteps.NextQuarter(factory);
        var (_, booking) = await ReleaseRunSteps.BookedAsync(factory, Id(1), "Kahikatea", member.User.Id, start, "Stale-run check");
        var logsFrom = factory.Logs.Entries.Count;
        factory.Gate.FailFirstRunFrom(start.AddMinutes(16));

        await factory.StepToAsync(start.AddMinutes(16), Ct);

        Assert.Equal(start.AddMinutes(16), factory.Gate.FailedAt);
        Assert.True(
            await factory.AwaitJobEntryAsync(LogLevel.Warning, logsFrom, Ct),
            $"The refused release run logged no Warning under {ReleaseRunApiFactory.ReleaseJobCategory} within 10 s.");
        Assert.Equal("Confirmed", await BookingRows.StatusAsync(factory, booking.Id, Ct));

        await factory.StepToAsync(start.AddMinutes(17), Ct);

        var warning = Assert.Single(factory.JobEntries(LogLevel.Warning, logsFrom));
        Assert.Contains("BOOK-7", warning.Message, StringComparison.Ordinal);
        Assert.Empty(factory.JobEntries(LogLevel.Error, logsFrom));
        await ReleaseRunSteps.AssertHostStillRunningAsync(factory);
        Assert.Equal("Released", await BookingRows.StatusAsync(factory, booking.Id, Ct));
        var read = await member.Client.GetAsync($"/api/bookings/{booking.Id}", Ct);
        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
        var body = await Json.ReadAsync(read, Ct);
        Assert.Equal("Cancelled", Json.String(body, "status"));
        Assert.Equal(ReleaseRunSteps.Wire(start.AddMinutes(17)), Json.String(body, "releasedAt"));
    }
}

/// <summary>
/// F8-2.5 (BOOK-7): stopping the host ends the release job cleanly. The cancelled <c>stoppingToken</c> is not a failed
/// run: no Error is logged, the host stops within 5 s, and no run comes after it. The class builds and disposes its own
/// factory, since disposing it is the act under test.
/// </summary>
public sealed class ReleaseJobShutdownTests(PostgresFixture postgres)
{
    private static readonly TimeSpan StopLimit = TimeSpan.FromSeconds(5);

    private static CancellationToken Ct => ReleaseRunSteps.Ct;

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public async Task Stopping_the_host_ends_the_release_job_within_5_s_with_no_Error_and_no_later_run()
    {
        var factory = new ThrowingReleaseRunApiFactory(postgres);
        await factory.InitializeAsync();
        try
        {
            await factory.StepOneMinuteAsync(Ct);
        }
        catch
        {
            await factory.DisposeAsync();
            throw;
        }

        var runsBeforeStop = factory.Gate.Completed;
        var watch = Stopwatch.StartNew();

        await factory.DisposeAsync();

        watch.Stop();
        Assert.True(watch.Elapsed < StopLimit, $"The host took {watch.Elapsed.TotalSeconds:0.0} s to stop; the release job must end on stoppingToken.");
        Assert.Empty(factory.JobEntries(LogLevel.Error));
        factory.Clock.Advance(TimeSpan.FromMinutes(1));
        await Task.Delay(500, Ct);
        Assert.Equal(runsBeforeStop, factory.Gate.Completed);
    }
}
