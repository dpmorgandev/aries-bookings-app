using Aries.Bookings.Domain.Audit;
using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Domain.Resources;
using Aries.Bookings.Services.Tests.Builders;
using Aries.Bookings.Services.Tests.Constraints;
using Aries.Bookings.Services.Tests.Support;
using static Aries.Bookings.Services.Tests.Bookings.BookingWorld;

namespace Aries.Bookings.Services.Tests.Bookings;

/// <summary>
/// BOOK-7's auto-release, one run of the use case at the clock's now (api-contract C8.6.1.3, amended 2026-11-21): every
/// <c>Confirmed</c> room booking not checked in that is still running (start + 15 minutes &lt; now &lt; end, strictly) is
/// set to <c>Released</c>, its open catering cancelled with it, and one <c>booking.released</c> entry written for it on
/// channel <c>System</c> with no actor (AUDIT-1). Not-yet-due, ended, checked-in, car, block, pending and cancelled rows
/// stay as they are; a second run finds nothing and writes nothing. The clock is Tue 24/11/2026 09:00.
/// </summary>
public sealed class BookingServiceReleaseTests
{
    private static readonly Guid DueOnLarch = new("0193b2c0-0000-7000-8000-000000000c01");
    private static readonly Guid DueOnRowan = new("0193b2c0-0000-7000-8000-000000000c02");
    private static readonly Guid NotYetDue = new("0193b2c0-0000-7000-8000-000000000c03");
    private static readonly Guid CheckedIn = new("0193b2c0-0000-7000-8000-000000000c04");
    private static readonly Guid CarTrip = new("0193b2c0-0000-7000-8000-000000000c05");
    private static readonly Guid Block = new("0193b2c0-0000-7000-8000-000000000c06");
    private static readonly Guid Pending = new("0193b2c0-0000-7000-8000-000000000c07");
    private static readonly Guid Cancelled = new("0193b2c0-0000-7000-8000-000000000c08");
    private static readonly Guid EndedUnchecked = new("0193b2c0-0000-7000-8000-000000000c09");
    private static readonly Guid OrderId = new("0193b2c0-0000-7000-8000-000000000c11");

    private static readonly Guid HazelId = new("0193b2c0-0000-7000-8000-000000000c21");
    private static readonly Guid HollyId = new("0193b2c0-0000-7000-8000-000000000c22");
    private static readonly Guid JuniperId = new("0193b2c0-0000-7000-8000-000000000c23");

    /// <summary>
    /// The booking world's rooms and car, plus three rooms of this class's own so every row that would be due but for
    /// what it is (checked in, a block, pending) is running at 09:00 on a room of its own.
    /// </summary>
    private static Resource[] Rooms() =>
    [
        .. All(),
        new ResourceBuilder().WithId(HazelId).WithName("Hazel").WithSeats(6).Build(),
        new ResourceBuilder().WithId(HollyId).WithName("Holly").WithSeats(6).Build(),
        new ResourceBuilder().WithId(JuniperId).WithName("Juniper").WithSeats(6).Build(),
    ];

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static DateTimeOffset Today(int hour, int minute = 0) => new(2026, 11, 24, hour, minute, 0, TimeSpan.Zero);

    private static Booking Row(Guid id, Guid resourceId, DateTimeOffset start, DateTimeOffset end, Guid? forUserId = null) =>
        new BookingBuilder().WithId(id).OnResource(resourceId).From(start, end).For(forUserId ?? BookingPeople.MemberId).Build();

    /// <summary>
    /// Due now, still running: Larch 08:30–10:00 (start + 15 = 08:45) and Rowan 08:15–09:30 (08:30). Not due: Birch
    /// 09:00–10:00 (start + 15 = 09:15, not yet), Rowan 06:30–07:45 never checked in but ended, Hazel 08:30–09:45 checked
    /// in at 08:25, the car 08:00–12:00, a block on Holly 08:00–12:00, a pending Juniper 08:15–09:45 and a Larch 08:30–09:30
    /// cancelled at 05:00.
    /// </summary>
    private static Booking[] Morning() =>
    [
        Row(DueOnLarch, LarchId, Today(8, 30), Today(10)),
        Row(DueOnRowan, RowanId, Today(8, 15), Today(9, 30), BookingPeople.OtherMemberId),
        Row(NotYetDue, BirchId, Today(9), Today(10)),
        Row(EndedUnchecked, RowanId, Today(6, 30), Today(7, 45)),
        new BookingBuilder().WithId(CheckedIn).OnResource(HazelId).From(Today(8, 30), Today(9, 45)).For(BookingPeople.MemberId)
            .CheckedIn(Today(8, 25)).Build(),
        Row(CarTrip, CarId, Today(8), Today(12)),
        new BookingBuilder().WithId(Block).OnResource(HollyId).From(Today(8), Today(12)).AsBlock(ServiceHarness.AdminId, "Deep clean").Build(),
        new BookingBuilder().WithId(Pending).OnResource(JuniperId).From(Today(8, 15), Today(9, 45)).For(BookingPeople.MemberId)
            .WithStatus(BookingStatus.Pending).Build(),
        new BookingBuilder().WithId(Cancelled).OnResource(LarchId).From(Today(8, 30), Today(9, 30)).For(BookingPeople.MemberId)
            .Cancelled(BookingPeople.MemberId, Today(5), "Plans changed").Build(),
    ];

    private static ServiceHarness Harness(params Booking[] bookings)
    {
        var harness = ServiceHarness.ForBookings(Rooms(), bookings);
        harness.CateringItems.With(ConstraintWorld.Sandwiches());
        return harness;
    }

    private static BookingStatus StatusOf(ServiceHarness harness, Guid id) => harness.Bookings.Committed.Single(booking => booking.Id == id).Status;

    private static IReadOnlyList<AuditEntry> Releases(ServiceHarness harness) =>
        [.. harness.AuditLog.Committed.Where(entry => entry.Action == "booking.released")];

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public async Task A_run_releases_exactly_the_bookings_due_at_its_instant()
    {
        var harness = Harness(Morning());

        var result = await harness.ConstrainedBookingService().ReleaseDueAsync(Actor.System, Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal([DueOnLarch, DueOnRowan], result.Value.Order());
        Assert.Equal(BookingStatus.Released, StatusOf(harness, DueOnLarch));
        Assert.Equal(BookingStatus.Released, StatusOf(harness, DueOnRowan));
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public async Task A_run_leaves_the_not_yet_due_ended_checked_in_car_block_pending_and_cancelled_rows_as_they_are()
    {
        var harness = Harness(Morning());

        var result = await harness.ConstrainedBookingService().ReleaseDueAsync(Actor.System, Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal(BookingStatus.Confirmed, StatusOf(harness, NotYetDue));
        Assert.Equal(BookingStatus.Confirmed, StatusOf(harness, EndedUnchecked));
        Assert.Null(harness.Bookings.Committed.Single(booking => booking.Id == EndedUnchecked).CheckedInAt);
        Assert.Equal(BookingStatus.Confirmed, StatusOf(harness, CheckedIn));
        Assert.Equal(BookingStatus.Confirmed, StatusOf(harness, CarTrip));
        Assert.Equal(BookingStatus.Confirmed, StatusOf(harness, Block));
        Assert.Equal(BookingStatus.Pending, StatusOf(harness, Pending));
        Assert.Equal(BookingStatus.Cancelled, StatusOf(harness, Cancelled));
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    [Trait("Rule", "RES-4")]
    public async Task A_released_booking_has_its_open_catering_order_cancelled_with_it()
    {
        var harness = Harness(Morning());
        harness.CateringOrders.With(CateringOrder.Restore(
            OrderId, DueOnLarch, ConstraintWorld.SandwichesId, 4, "No nuts", CateringOrderStatus.Active, TestClock.Now.AddDays(-2), null));

        var result = await harness.ConstrainedBookingService().ReleaseDueAsync(Actor.System, Ct);

        Assert.True(result.IsSuccess);
        var order = Assert.Single(harness.CateringOrders.Committed);
        Assert.Equal(CateringOrderStatus.Cancelled, order.Status);
        Assert.Equal(TestClock.Now, order.CancelledAt);
        Assert.Equal("No nuts", order.Notes);
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    [Trait("Rule", "AUDIT-1")]
    public async Task Each_release_writes_one_booking_released_entry_on_channel_System_with_no_actor()
    {
        var harness = Harness(Morning());

        var result = await harness.ConstrainedBookingService().ReleaseDueAsync(Actor.System, Ct);

        Assert.True(result.IsSuccess);
        var entries = Releases(harness);
        Assert.Equal([DueOnLarch, DueOnRowan], entries.Select(entry => entry.EntityId).Order());
        Assert.All(entries, entry =>
        {
            Assert.Equal("Booking", entry.EntityType);
            Assert.Null(entry.ActorUserId);
            Assert.Null(entry.OnBehalfOfUserId);
            Assert.Null(entry.AssistantMessageId);
            Assert.Equal(Channel.System, entry.Channel);
            Assert.Equal(TestClock.Now, entry.OccurredAt);
        });
        Assert.Equal(LarchId, entries.Single(entry => entry.EntityId == DueOnLarch).ResourceId);
        Assert.Equal(RowanId, entries.Single(entry => entry.EntityId == DueOnRowan).ResourceId);
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    [Trait("Rule", "AUDIT-1")]
    public async Task Every_release_and_its_entry_are_committed_by_the_run()
    {
        var harness = Harness(Morning());

        var result = await harness.ConstrainedBookingService().ReleaseDueAsync(Actor.System, Ct);

        Assert.True(result.IsSuccess);
        Assert.True(harness.UnitOfWork.SaveCount >= 1, "The run saved nothing.");
        Assert.Equal(0, harness.UnitOfWork.StagedCount);
        Assert.Equal(2, Releases(harness).Count);
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public async Task A_second_run_at_the_same_instant_releases_nothing_and_writes_nothing()
    {
        var harness = Harness(Morning());
        var service = harness.ConstrainedBookingService();
        var first = await service.ReleaseDueAsync(Actor.System, Ct);
        Assert.True(first.IsSuccess);
        var entriesAfterFirst = harness.AuditLog.Committed.Count;

        var second = await service.ReleaseDueAsync(Actor.System, Ct);

        Assert.True(second.IsSuccess);
        Assert.Empty(second.Value);
        Assert.Equal(entriesAfterFirst, harness.AuditLog.Committed.Count);
        Assert.Equal(0, harness.UnitOfWork.StagedCount);
        Assert.Equal(2, Releases(harness).Count);
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public async Task A_run_at_exactly_start_plus_15_releases_nothing_and_a_run_one_minute_later_releases_only_that_booking()
    {
        var harness = Harness(Morning());
        var service = harness.ConstrainedBookingService();
        Assert.True((await service.ReleaseDueAsync(Actor.System, Ct)).IsSuccess);
        harness.Clock.Advance(TimeSpan.FromMinutes(15));

        var atTheEdge = await service.ReleaseDueAsync(Actor.System, Ct);

        Assert.True(atTheEdge.IsSuccess);
        Assert.Empty(atTheEdge.Value);
        Assert.Equal(BookingStatus.Confirmed, StatusOf(harness, NotYetDue));
        harness.Clock.Advance(TimeSpan.FromMinutes(1));

        var later = await service.ReleaseDueAsync(Actor.System, Ct);

        Assert.True(later.IsSuccess);
        Assert.Equal([NotYetDue], later.Value);
        Assert.Equal(BookingStatus.Released, StatusOf(harness, NotYetDue));
        Assert.Equal(BookingStatus.Confirmed, StatusOf(harness, CheckedIn));
        Assert.Equal(BookingStatus.Confirmed, StatusOf(harness, EndedUnchecked));
        Assert.Equal(3, Releases(harness).Count);
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public async Task A_run_that_finds_nothing_due_writes_nothing()
    {
        var harness = Harness(Row(NotYetDue, BirchId, Today(9), Today(10)));

        var result = await harness.ConstrainedBookingService().ReleaseDueAsync(Actor.System, Ct);

        Assert.True(result.IsSuccess);
        Assert.Empty(result.Value);
        Assert.Empty(harness.AuditLog.Committed);
        Assert.Equal(0, harness.UnitOfWork.StagedCount);
        Assert.Equal(BookingStatus.Confirmed, StatusOf(harness, NotYetDue));
    }
}
