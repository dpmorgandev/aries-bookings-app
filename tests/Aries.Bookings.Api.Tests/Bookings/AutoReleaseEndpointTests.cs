using System.Diagnostics;
using System.Globalization;
using System.Net;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;
using Aries.Bookings.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Aries.Bookings.Api.Tests.Bookings;

/// <summary>
/// BOOK-7's auto-release on real Postgres (api-contract C8.6.1.3 as amended 2026-11-21, C8.6.1.4): the hosted service
/// runs once a minute on <see cref="TimeProvider"/>, so advancing the app's <see cref="ApiFactory.Clock"/> runs it. A
/// <c>Confirmed</c> room booking not checked in and still running (start + 15 min &lt; now &lt; end) is released: the
/// rest of its slot is bookable again, its open catering is cancelled with it, one <c>booking.released</c> entry is
/// written on channel <c>System</c> with no actor, and it reads back as <c>status: Cancelled</c> with <c>releasedAt</c>
/// set and no cancellation fields. A checked-in booking, a car booking, a block and a booking still inside its window
/// stay. Each test's booking starts at the next quarter-hour (BOOK-2's grid); the clock is moved to exactly its start +
/// 15 min (not yet due) and then one minute on, to start + 16 min, inside the booking, so the release instant is start
/// + 16 min.
/// </summary>
public sealed class AutoReleaseEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const int Class = 87;

    private static readonly TimeSpan Limit = TimeSpan.FromSeconds(10);

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Guid Id(int n) => BookingApi.Id(Class, n);

    private static string Wire(DateTimeOffset instant) =>
        instant.ToUniversalTime().ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture);

    /// <summary>A room of the test's own with one Confirmed booking on it from <paramref name="start"/>, by SQL.</summary>
    private async Task<(TestResource Room, TestBooking Booking)> BookedAsync(
        int n, string roomName, Guid forUserId, DateTimeOffset start, TimeSpan length, string title = "Sprint review")
    {
        var room = await BookingApi.InsertRoomAsync(factory, Id(n), roomName, 6, null, Ct);
        var booking = new TestBookingBuilder().WithId(Id(n)).OnResource(room.Id).From(start, start.Add(length)).For(forUserId)
            .WithTitle(title).Build();
        await BookingRows.InsertAsync(factory, booking, Ct);
        return (room, booking);
    }

    /// <summary>The first quarter-hour at or after the app's now: a booking starting there is on BOOK-2's grid.</summary>
    private DateTimeOffset NextQuarter()
    {
        var quarter = TimeSpan.FromMinutes(15).Ticks;
        var now = factory.Clock.GetUtcNow();
        return new DateTimeOffset((now.UtcTicks + quarter - 1) / quarter * quarter, TimeSpan.Zero);
    }

    /// <summary>The instant the job releases a booking starting at <paramref name="start"/> here: its start + 16 min.</summary>
    private static DateTimeOffset ReleaseInstant(DateTimeOffset start) => start.AddMinutes(16);

    /// <summary>
    /// Moves the app's clock to exactly <paramref name="start"/> + 15 min (not yet due, C8.6.1.3) and then one minute on,
    /// inside the still-running booking, which runs the once-a-minute job; then waits (at most 10 s) until it has released
    /// <paramref name="due"/>. A job that never runs fails here, on an assertion.
    /// </summary>
    private async Task AdvancePastWindowAndAwaitReleaseAsync(Guid due, DateTimeOffset start)
    {
        var edge = start.AddMinutes(15);
        Assert.True(edge > factory.Clock.GetUtcNow(), $"The booking from {start:o} must still be inside its check-in window.");
        factory.Clock.Advance(edge - factory.Clock.GetUtcNow());
        factory.Clock.Advance(TimeSpan.FromMinutes(1));
        var watch = Stopwatch.StartNew();
        while (watch.Elapsed < Limit)
        {
            if (await BookingRows.StatusAsync(factory, due, Ct) == "Released")
            {
                return;
            }

            await Task.Delay(50, Ct);
        }

        Assert.Fail($"The release job did not release booking {due} within 10 s of the clock reaching its start + 16 min, inside the booking (api-contract C8.6.1.3).");
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    [Trait("Rule", "BOOK-6")]
    public async Task A_room_booking_not_checked_in_by_start_plus_15_min_is_released_and_reads_back_Cancelled_with_releasedAt()
    {
        var member = await factory.SharedMemberAsync();
        var start = NextQuarter();
        var (room, booking) = await BookedAsync(1, "Aspen", member.User.Id, start, TimeSpan.FromHours(1), "Release check");

        await AdvancePastWindowAndAwaitReleaseAsync(booking.Id, start);

        var expected = new ExpectedBooking(
            booking.Id, "Booking", "Cancelled", room, Wire(start), Wire(start.AddHours(1)), 4, "Release check",
            Person.Of(member), Person.Of(member), null, null, null, "2026-11-23T09:00:00Z", ReleasedAt: Wire(ReleaseInstant(start)));
        await BookingReadBack.AssertBookingAsync(member.Client, expected, Ct);
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    [Trait("Rule", "BOOK-1")]
    public async Task After_the_release_the_rest_of_its_slot_is_bookable_again_201()
    {
        var member = await factory.SharedMemberAsync();
        var start = NextQuarter();
        var (room, booking) = await BookedAsync(2, "Banksia", member.User.Id, start, TimeSpan.FromHours(2));
        await AdvancePastWindowAndAwaitReleaseAsync(booking.Id, start);

        var rebooked = await BookingApi.CreateAsync(
            member.Client, BookingApi.CreateBody(room.Id, Wire(start.AddMinutes(30)), Wire(start.AddHours(2)), 3, "Took the freed room"), Ct);

        Assert.Equal("Active", Json.String(rebooked, "status"));
        Assert.Equal(Wire(start.AddMinutes(30)), Json.String(rebooked, "start"));
        Assert.Equal(1, await BookingRows.CountActiveAsync(factory, room.Id, start, start.AddHours(2), Ct));
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    [Trait("Rule", "RES-4")]
    public async Task The_release_cancels_the_bookings_open_catering_order()
    {
        var member = await factory.SharedMemberAsync();
        var start = NextQuarter();
        var (_, booking) = await BookedAsync(3, "Cypress", member.User.Id, start, TimeSpan.FromHours(1));
        var itemId = Id(53);
        await CateringRows.InsertItemAsync(factory, itemId, "Release-test pastries", "Pastries for the release test", false, Ct);
        await CateringRows.InsertActiveOrderAsync(factory, Id(63), booking.Id, itemId, 4, TestClock.Now.AddDays(-2), Ct);

        await AdvancePastWindowAndAwaitReleaseAsync(booking.Id, start);

        var order = Assert.Single(await CateringRows.OrdersForBookingAsync(factory, booking.Id, Ct));
        Assert.Equal("Cancelled", order.Status);
        Assert.Equal(ReleaseInstant(start), order.CancelledAt);
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    [Trait("Rule", "AUDIT-1")]
    public async Task The_release_writes_one_booking_released_entry_on_channel_System_with_no_actor()
    {
        var member = await factory.SharedMemberAsync();
        var start = NextQuarter();
        var (room, booking) = await BookedAsync(4, "Dacrydium", member.User.Id, start, TimeSpan.FromHours(1));

        await AdvancePastWindowAndAwaitReleaseAsync(booking.Id, start);

        var entry = Assert.Single(await AuditRows.ForEntityAsync(factory, booking.Id, Ct));
        Assert.Equal("booking.released", entry.Action);
        Assert.Equal("Booking", entry.EntityType);
        Assert.Null(entry.ActorUserId);
        Assert.Null(entry.OnBehalfOfUserId);
        Assert.Equal("System", entry.Channel);
        Assert.Equal(ReleaseInstant(start), entry.OccurredAt);
        Assert.Equal(room.Id, entry.ResourceId);
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    [Trait("Rule", "AUDIT-2")]
    public async Task The_activity_route_shows_the_booking_released_entry_with_no_actor()
    {
        var admin = await factory.SharedAdminAsync();
        var member = await factory.SharedMemberAsync();
        var start = NextQuarter();
        var (_, booking) = await BookedAsync(5, "Eucalypt", member.User.Id, start, TimeSpan.FromHours(1));

        await AdvancePastWindowAndAwaitReleaseAsync(booking.Id, start);

        var page = await ActivityApi.ReadAsync(admin.Client, $"{ActivityApi.Path}?entityId={booking.Id}", Ct);
        var entry = Assert.Single(page.Items);
        Assert.Equal("booking.released", entry.Action);
        Assert.Equal("Booking", entry.EntityType);
        Assert.Equal(booking.Id, entry.EntityId);
        Assert.Equal("System", entry.Channel);
        Assert.Null(entry.ActorId);
        Assert.Equal(Wire(ReleaseInstant(start)), entry.At);
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    [Trait("Rule", "BOOK-6")]
    public async Task The_released_booking_stays_in_its_owners_list_as_Cancelled_with_releasedAt()
    {
        var member = await factory.SharedMemberAsync();
        var start = NextQuarter();
        var (_, booking) = await BookedAsync(6, "Feijoa", member.User.Id, start, TimeSpan.FromHours(1));

        await AdvancePastWindowAndAwaitReleaseAsync(booking.Id, start);

        var listed = await DesignSeedApiFactory.AllPagesAsync(member.Client, "/api/bookings?status=Cancelled", Ct);
        var item = Assert.Single(listed, row => Json.Property(row, "id").GetGuid() == booking.Id);
        Assert.Equal("Cancelled", Json.String(item, "status"));
        Assert.Equal(Wire(ReleaseInstant(start)), Json.String(item, "releasedAt"));
        Assert.Null(Json.String(item, "cancelledAt"));
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public async Task A_checked_in_booking_is_not_released()
    {
        var member = await factory.SharedMemberAsync();
        var start = NextQuarter();
        var (_, due) = await BookedAsync(7, "Gum", member.User.Id, start, TimeSpan.FromHours(1));
        var (_, checkedIn) = await BookedAsync(8, "Horoeka", member.User.Id, start.AddMinutes(-15), TimeSpan.FromHours(1));
        await BookingRows.SetCheckedInAtAsync(factory, checkedIn.Id, start.AddMinutes(-20), Ct);

        await AdvancePastWindowAndAwaitReleaseAsync(due.Id, start);

        Assert.Equal("Confirmed", await BookingRows.StatusAsync(factory, checkedIn.Id, Ct));
        var body = await Json.ReadAsync(await member.Client.GetAsync($"/api/bookings/{checkedIn.Id}", Ct), Ct);
        Assert.Equal("Active", Json.String(body, "status"));
        Assert.Equal(Wire(start.AddMinutes(-20)), Json.String(body, "checkedInAt"));
        Assert.Null(Json.String(body, "releasedAt"));
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public async Task A_car_booking_is_never_released()
    {
        var member = await factory.SharedMemberAsync();
        var start = NextQuarter();
        var (_, due) = await BookedAsync(9, "Ironbark", member.User.Id, start, TimeSpan.FromHours(1));
        var car = new TestResourceBuilder().WithId(Id(10)).WithName("Test Wagon").AsCar("TE26 REL", 5).Build();
        await factory.InsertResourceAsync(car, Ct);
        var trip = new TestBookingBuilder().WithId(Id(10)).OnResource(car.Id).From(start.AddMinutes(-15), start.AddHours(4)).For(member.User.Id)
            .WithTitle("Client visit").Build();
        await BookingRows.InsertAsync(factory, trip, Ct);

        await AdvancePastWindowAndAwaitReleaseAsync(due.Id, start);

        Assert.Equal("Confirmed", await BookingRows.StatusAsync(factory, trip.Id, Ct));
        Assert.Empty(await AuditRows.ForEntityAsync(factory, trip.Id, Ct));
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    [Trait("Rule", "RES-5")]
    public async Task A_block_is_never_released()
    {
        var admin = await factory.SharedAdminAsync();
        var member = await factory.SharedMemberAsync();
        var start = NextQuarter();
        var (_, due) = await BookedAsync(11, "Jarrah", member.User.Id, start, TimeSpan.FromHours(1));
        var room = await BookingApi.InsertRoomAsync(factory, Id(12), "Karri", 6, null, Ct);
        var block = new TestBookingBuilder().WithId(Id(12)).OnResource(room.Id).From(start.AddMinutes(-15), start.AddHours(3))
            .AsBlock(admin.User.Id, "Refit: new lights").Build();
        await BookingRows.InsertAsync(factory, block, Ct);

        await AdvancePastWindowAndAwaitReleaseAsync(due.Id, start);

        Assert.Equal("Confirmed", await BookingRows.StatusAsync(factory, block.Id, Ct));
        Assert.Empty(await AuditRows.ForEntityAsync(factory, block.Id, Ct));
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public async Task A_booking_still_inside_its_check_in_window_is_not_released()
    {
        var member = await factory.SharedMemberAsync();
        var start = NextQuarter();
        var (_, due) = await BookedAsync(13, "Kanuka", member.User.Id, start, TimeSpan.FromHours(1));
        var (_, open) = await BookedAsync(14, "Lacebark", member.User.Id, start.AddMinutes(15), TimeSpan.FromHours(1));

        await AdvancePastWindowAndAwaitReleaseAsync(due.Id, start);

        Assert.Equal("Confirmed", await BookingRows.StatusAsync(factory, open.Id, Ct));
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public async Task A_booking_released_once_is_not_released_again_by_the_next_run()
    {
        var member = await factory.SharedMemberAsync();
        var start = NextQuarter();
        var (_, booking) = await BookedAsync(15, "Manuka", member.User.Id, start, TimeSpan.FromHours(1));
        await AdvancePastWindowAndAwaitReleaseAsync(booking.Id, start);

        IReadOnlyList<Guid> released;
        using (var scope = factory.Services.CreateScope())
        {
            var run = await scope.ServiceProvider.GetRequiredService<IBookingService>().ReleaseDueAsync(Actor.System, Ct);
            Assert.True(run.IsSuccess);
            released = run.Value;
        }

        Assert.DoesNotContain(booking.Id, released);
        Assert.Single(await AuditRows.ForEntityAsync(factory, booking.Id, Ct));
        var response = await member.Client.GetAsync($"/api/bookings/{booking.Id}", Ct);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(Wire(ReleaseInstant(start)), Json.String(await Json.ReadAsync(response, Ct), "releasedAt"));
    }
}
