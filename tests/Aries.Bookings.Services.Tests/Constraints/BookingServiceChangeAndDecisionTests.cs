using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Constraints;
using Aries.Bookings.Services.Tests.Builders;
using Aries.Bookings.Services.Tests.Support;
using static Aries.Bookings.Services.Tests.Bookings.BookingWorld;
using static Aries.Bookings.Services.Tests.Constraints.ConstraintWorld;

namespace Aries.Bookings.Services.Tests.Constraints;

/// <summary>
/// BOOK-5 under F5: a change re-checks every constraint as if new, the booking never counting against itself (CON-8,
/// counted after the lock). CON-9: an admin approves or rejects a pending booking, one entry each. RES-4: cancelling a
/// booking cancels its catering in the same save.
/// </summary>
public sealed class BookingServiceChangeAndDecisionTests
{
    private static readonly Guid MineId = new("0193b2c0-0000-7000-8000-000000000831");
    private static readonly Guid OtherId = new("0193b2c0-0000-7000-8000-000000000832");
    private static readonly Guid OrderId = new("0193b2c0-0000-7000-8000-000000000833");

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Booking PendingOnRowan() =>
        new BookingBuilder().WithId(MineId).OnResource(RowanId).From(Tomorrow(10), Tomorrow(11)).WithStatus(BookingStatus.Pending).Build();

    [Fact]
    [Trait("Rule", "BOOK-5")]
    [Trait("Rule", "CON-1")]
    public async Task Changing_a_room_booking_to_5_h_is_re_checked_and_refused_under_CON_1()
    {
        var harness = Harness(Held(MineId, LarchId, BookingPeople.MemberId, Tomorrow(10), Tomorrow(11)));

        var result = await harness.ConstrainedBookingService().ChangeAsync(
            BookingPeople.Member, MineId, new BookingDetails(Tomorrow(10), Tomorrow(15), 2, "Longer"), Ct);

        Assert.False(result.IsSuccess);
        Assert.Equal(["CON-1"], result.Violations.Select(violation => violation.RuleId));
        Assert.Equal(0, harness.UnitOfWork.SaveCount);
        Assert.Equal(Tomorrow(11), Assert.Single(harness.Bookings.Committed).End);
    }

    [Fact]
    [Trait("Rule", "BOOK-5")]
    [Trait("Rule", "CON-8")]
    public async Task A_driver_at_the_quota_moves_one_of_their_two_car_bookings_because_it_does_not_count_against_itself()
    {
        var harness = Harness(
            Held(MineId, CarId, DriverId, Day(26, 10), Day(26, 12)),
            Held(OtherId, SecondCarId, DriverId, Day(27, 10), Day(27, 12)));

        var result = await harness.ConstrainedBookingService().ChangeAsync(
            Driver, MineId, new BookingDetails(Day(26, 14), Day(26, 16), 2, "Moved"), Ct);

        Assert.True(result.IsSuccess);
        var events = harness.UnitOfWork.Events;
        Assert.True(
            events.IndexOf("begin") >= 0 && events.IndexOf($"lock:{DriverId}") > events.IndexOf("begin")
                && events.IndexOf($"count:{DriverId}") > events.IndexOf($"lock:{DriverId}"),
            $"A change counts CON-8 after begin and lock too (architecture C7): {string.Join(", ", events)}");
    }

    [Fact]
    [Trait("Rule", "BOOK-5")]
    [Trait("Rule", "CON-7")]
    public async Task A_rescheduled_car_booking_holds_its_new_slot_with_the_car_s_30_min_buffer()
    {
        var harness = Harness(Held(MineId, CarId, DriverId, Day(26, 10), Day(26, 12)));

        var result = await harness.ConstrainedBookingService().ChangeAsync(
            Driver, MineId, new BookingDetails(Day(26, 13), Day(26, 14), 2, "Moved"), Ct);

        Assert.True(result.IsSuccess);
        var stored = Assert.Single(harness.Bookings.Committed);
        Assert.Equal(30, stored.BufferMinutes);
        Assert.Equal(Day(26, 14, 30), stored.OccupiedUntil);
    }

    [Fact]
    [Trait("Rule", "CON-9")]
    [Trait("Rule", "AUDIT-1")]
    public async Task An_admin_approves_a_pending_booking_which_becomes_confirmed_with_one_booking_approved_entry()
    {
        var harness = Harness(PendingOnRowan());

        var result = await harness.ConstrainedBookingService().ApproveAsync(ServiceHarness.Admin, MineId, null, Ct);

        Assert.True(result.IsSuccess);
        var stored = Assert.Single(harness.Bookings.Committed);
        Assert.Equal(BookingStatus.Confirmed, stored.Status);
        Assert.Equal(ServiceHarness.AdminId, stored.DecidedByUserId);
        Assert.Equal(TestClock.Now, stored.DecidedAt);
        var entry = Assert.Single(harness.AuditLog.Committed);
        Assert.Equal("booking.approved", entry.Action);
        Assert.Equal(ServiceHarness.AdminId, entry.ActorUserId);
        Assert.Equal(1, harness.UnitOfWork.SaveCount);
    }

    [Fact]
    [Trait("Rule", "CON-9")]
    [Trait("Rule", "AUDIT-1")]
    public async Task An_admin_rejects_a_pending_booking_with_a_reason_which_frees_the_slot_and_records_the_reason()
    {
        var harness = Harness(PendingOnRowan());

        var result = await harness.ConstrainedBookingService().RejectAsync(
            ServiceHarness.Admin, MineId, "Rowan is held for the auditors that morning.", Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal(BookingStatus.Rejected, Assert.Single(harness.Bookings.Committed).Status);
        var entry = Assert.Single(harness.AuditLog.Committed);
        Assert.Equal("booking.rejected", entry.Action);
        Assert.Equal("Rowan is held for the auditors that morning.", entry.Reason);
    }

    [Fact]
    [Trait("Rule", "CON-9")]
    public async Task Approving_a_confirmed_booking_is_a_CON_9_conflict_and_nothing_is_written()
    {
        var harness = Harness(Held(MineId, RowanId, BookingPeople.MemberId, Tomorrow(10), Tomorrow(11)));

        var result = await harness.ConstrainedBookingService().ApproveAsync(ServiceHarness.Admin, MineId, null, Ct);

        var violation = Assert.Single(result.Violations);
        Assert.Equal("CON-9", violation.RuleId);
        Assert.Equal(ViolationKind.Conflict, violation.Kind);
        Assert.Equal(0, harness.UnitOfWork.SaveCount);
        Assert.Empty(harness.AuditLog.Committed);
    }

    [Fact]
    [Trait("Rule", "CON-9")]
    public async Task Approving_an_unknown_booking_is_not_found()
    {
        var harness = Harness();

        var result = await harness.ConstrainedBookingService().ApproveAsync(ServiceHarness.Admin, UnknownId, null, Ct);

        Assert.Equal(ViolationKind.NotFound, Assert.Single(result.Violations).Kind);
    }

    [Fact]
    [Trait("Rule", "CON-9")]
    [Trait("Rule", "USER-3")]
    public async Task A_deactivated_admin_cannot_approve()
    {
        var harness = Harness(PendingOnRowan());

        var result = await harness.ConstrainedBookingService().ApproveAsync(ServiceHarness.DeactivatedAdmin, MineId, null, Ct);

        var violation = Assert.Single(result.Violations);
        Assert.Equal("USER-3", violation.RuleId);
        Assert.Equal(ViolationKind.Forbidden, violation.Kind);
        Assert.Equal(BookingStatus.Pending, Assert.Single(harness.Bookings.Committed).Status);
    }

    [Fact]
    [Trait("Rule", "RES-4")]
    [Trait("Rule", "AUDIT-1")]
    public async Task Cancelling_a_room_booking_cancels_its_catering_in_the_same_save()
    {
        var harness = Harness(Held(MineId, LarchId, BookingPeople.MemberId, Day(30, 12), Day(30, 13)));
        harness.CateringOrders.With(CateringOrder.Restore(
            OrderId, MineId, SandwichesId, 4, null, CateringOrderStatus.Active, TestClock.Now.AddDays(-1), null));

        var result = await harness.ConstrainedBookingService().CancelAsync(BookingPeople.Member, MineId, null, Ct);

        Assert.True(result.IsSuccess);
        var order = Assert.Single(harness.CateringOrders.Committed);
        Assert.Equal(CateringOrderStatus.Cancelled, order.Status);
        Assert.Equal(TestClock.Now, order.CancelledAt);
        Assert.Equal(1, harness.UnitOfWork.SaveCount);
        Assert.Equal(["booking.cancelled", "catering.cancelled"], harness.AuditLog.Committed.Select(entry => entry.Action).Order(StringComparer.Ordinal));
    }

    [Fact]
    [Trait("Rule", "RES-4")]
    [Trait("Rule", "BOOK-5")]
    [Trait("Rule", "CON-2")]
    public async Task Moving_a_catered_meeting_to_tomorrow_morning_re_checks_the_catering_notice()
    {
        var harness = Harness(Held(MineId, LarchId, BookingPeople.MemberId, Day(30, 12), Day(30, 13)));
        harness.CateringOrders.With(CateringOrder.Restore(
            OrderId, MineId, SandwichesId, 4, null, CateringOrderStatus.Active, TestClock.Now.AddDays(-1), null));

        var result = await harness.ConstrainedBookingService().ChangeAsync(
            BookingPeople.Member, MineId, new BookingDetails(Tomorrow(8), Tomorrow(9), 4, "Earlier", new CateringDetails(SandwichesId, 4, null)), Ct);

        Assert.False(result.IsSuccess);
        Assert.Equal(["CON-2"], result.Violations.Select(violation => violation.RuleId));
        Assert.Equal(0, harness.UnitOfWork.SaveCount);
    }
}
