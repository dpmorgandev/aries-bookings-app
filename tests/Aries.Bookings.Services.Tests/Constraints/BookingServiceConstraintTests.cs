using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Constraints;
using Aries.Bookings.Services.Tests.Builders;
using Aries.Bookings.Services.Tests.Support;
using static Aries.Bookings.Services.Tests.Bookings.BookingWorld;
using static Aries.Bookings.Services.Tests.Constraints.ConstraintWorld;

namespace Aries.Bookings.Services.Tests.Constraints;

/// <summary>
/// <c>POST /api/bookings</c>'s use case under F5 (architecture C4, C7): every constraint of the effective set checked
/// and every violation returned together with BOOK-2, RES-2 and RES-4 (BOOK-3), before BOOK-1's overlap; CON-7's
/// buffer stored; CON-8 counted after the transaction began and the for user's row was locked; CON-9 starting
/// <c>Pending</c>; BOOK-10 for another user (Admin only); RES-4 catering ordered in the same save. A refused booking
/// writes nothing (AUDIT-1).
/// </summary>
public sealed class BookingServiceConstraintTests
{
    private static readonly Guid FirstCarBookingId = new("0193b2c0-0000-7000-8000-000000000821");
    private static readonly Guid SecondCarBookingId = new("0193b2c0-0000-7000-8000-000000000822");

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static void AssertNothingWritten(ServiceHarness harness, int bookingsBefore)
    {
        Assert.Equal(0, harness.UnitOfWork.SaveCount);
        Assert.Empty(harness.AuditLog.Committed);
        Assert.Equal(bookingsBefore, harness.Bookings.Committed.Count);
        Assert.Empty(harness.CateringOrders.Committed);
    }

    private static IReadOnlyList<string> RuleIds<T>(Result<T> result)
    {
        Assert.False(result.IsSuccess);
        return [.. result.Violations.Select(violation => violation.RuleId)];
    }

    private static BookingDetails Slot(DateTimeOffset start, DateTimeOffset end, int attendees = 4, CateringDetails? catering = null, Guid? forUserId = null) =>
        new(start, end, attendees, "Team lunch", catering, forUserId);

    [Fact]
    [Trait("Rule", "BOOK-3")]
    [Trait("Rule", "CON-1")]
    [Trait("Rule", "CON-4")]
    public async Task A_booking_breaking_CON_1_and_CON_4_at_once_is_refused_with_both_and_nothing_written()
    {
        var harness = Harness();

        var result = await harness.ConstrainedBookingService().CreateAsync(BookingPeople.Member, LarchId, Slot(Tomorrow(16), Tomorrow(21)), Ct);

        Assert.Equal(["CON-1", "CON-4"], RuleIds(result));
        Assert.All(result.Violations, violation => Assert.Equal(ViolationKind.BusinessRule, violation.Kind));
        AssertNothingWritten(harness, 0);
    }

    [Fact]
    [Trait("Rule", "BOOK-3")]
    [Trait("Rule", "CON-1")]
    public async Task The_resource_s_own_2_h_limit_wins_over_the_room_default()
    {
        var harness = Harness();
        harness.Constraints.ForResource(LarchId, Set(new MaxDuration(120)));

        var result = await harness.ConstrainedBookingService().CreateAsync(BookingPeople.Member, LarchId, Slot(Tomorrow(10), Tomorrow(12, 15)), Ct);

        Assert.Equal(["CON-1"], RuleIds(result));
    }

    [Fact]
    [Trait("Rule", "CON-5")]
    public async Task Seven_attendees_in_the_6_seat_room_are_refused_under_CON_5()
    {
        var harness = Harness();

        var result = await harness.ConstrainedBookingService().CreateAsync(BookingPeople.Member, LarchId, Slot(Tomorrow(10), Tomorrow(11), 7), Ct);

        Assert.Equal(["CON-5"], RuleIds(result));
        AssertNothingWritten(harness, 0);
    }

    [Fact]
    [Trait("Rule", "CON-6")]
    public async Task A_Member_without_the_driver_flag_is_refused_the_car_under_CON_6()
    {
        var harness = Harness();

        var result = await harness.ConstrainedBookingService().CreateAsync(BookingPeople.Member, CarId, Slot(Tomorrow(10), Tomorrow(12), 2), Ct);

        Assert.Equal(["CON-6"], RuleIds(result));
        AssertNothingWritten(harness, 0);
    }

    [Fact]
    [Trait("Rule", "CON-6")]
    [Trait("Rule", "CON-7")]
    public async Task A_driver_books_the_car_and_it_holds_the_slot_30_min_past_its_end()
    {
        var harness = Harness();

        var result = await harness.ConstrainedBookingService().CreateAsync(Driver, CarId, Slot(Tomorrow(10), Tomorrow(12), 2), Ct);

        Assert.True(result.IsSuccess);
        var stored = Assert.Single(harness.Bookings.Committed);
        Assert.Equal(30, stored.BufferMinutes);
        Assert.Equal(Tomorrow(12), stored.End);
        Assert.Equal(Tomorrow(12, 30), stored.OccupiedUntil);
        Assert.Equal(BookingStatus.Confirmed, stored.Status);
    }

    [Fact]
    [Trait("Rule", "CON-7")]
    [Trait("Rule", "BOOK-1")]
    public async Task A_car_start_inside_the_previous_booking_s_buffer_is_a_BOOK_1_conflict_naming_the_buffer()
    {
        var harness = Harness(Held(FirstCarBookingId, CarId, BookingPeople.OtherMemberId, Tomorrow(10), Tomorrow(13), 30));

        var result = await harness.ConstrainedBookingService().CreateAsync(Driver, CarId, Slot(Tomorrow(13, 15), Tomorrow(15), 2), Ct);

        var violation = Assert.Single(result.Violations);
        Assert.Equal("BOOK-1", violation.RuleId);
        Assert.Equal(ViolationKind.Conflict, violation.Kind);
        Assert.Equal(
            "Test Hatch is booked 10:00–13:00 on 25/11/2026 (including a 30 min buffer). Pick another time or another room.",
            violation.Message);
        AssertNothingWritten(harness, 1);
    }

    [Fact]
    [Trait("Rule", "CON-8")]
    public async Task A_third_future_car_booking_is_refused_under_CON_8()
    {
        var harness = Harness(
            Held(FirstCarBookingId, CarId, DriverId, Day(26, 10), Day(26, 12)),
            Held(SecondCarBookingId, SecondCarId, DriverId, Day(27, 10), Day(27, 12)));

        var result = await harness.ConstrainedBookingService().CreateAsync(Driver, CarId, Slot(Day(30, 10), Day(30, 12), 2), Ct);

        Assert.Equal(["CON-8"], RuleIds(result));
        AssertNothingWritten(harness, 2);
    }

    [Fact]
    [Trait("Rule", "CON-8")]
    public async Task A_second_future_car_booking_is_allowed()
    {
        var harness = Harness(Held(FirstCarBookingId, CarId, DriverId, Day(26, 10), Day(26, 12)));

        var result = await harness.ConstrainedBookingService().CreateAsync(Driver, SecondCarId, Slot(Day(30, 10), Day(30, 12), 2), Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal(2, harness.Bookings.Committed.Count);
    }

    [Fact]
    [Trait("Rule", "CON-8")]
    public async Task Room_bookings_do_not_count_towards_the_car_quota()
    {
        var harness = Harness(
            Held(FirstCarBookingId, LarchId, DriverId, Day(26, 10), Day(26, 12)),
            Held(SecondCarBookingId, RowanId, DriverId, Day(27, 10), Day(27, 12)));

        var result = await harness.ConstrainedBookingService().CreateAsync(Driver, CarId, Slot(Day(30, 10), Day(30, 12), 2), Ct);

        Assert.True(result.IsSuccess);
    }

    [Fact]
    [Trait("Rule", "CON-8")]
    public async Task The_quota_is_counted_only_after_the_transaction_began_and_the_for_user_s_row_was_locked()
    {
        var harness = Harness();

        var result = await harness.ConstrainedBookingService().CreateAsync(Driver, CarId, Slot(Day(30, 10), Day(30, 12), 2), Ct);

        Assert.True(result.IsSuccess);
        var events = harness.UnitOfWork.Events;
        var begin = events.IndexOf("begin");
        var locked = events.IndexOf($"lock:{DriverId}");
        var counted = events.IndexOf($"count:{DriverId}");
        Assert.True(begin >= 0 && locked > begin && counted > locked, $"CON-8 needs begin, lock, then count (Q14): {string.Join(", ", events)}");
        Assert.Equal("save", events[^1]);
        Assert.Equal(1, harness.UnitOfWork.BeginCount);
        Assert.Equal(1, harness.UnitOfWork.SaveCount);
    }

    [Fact]
    [Trait("Rule", "CON-9")]
    public async Task A_booking_on_a_room_that_requires_approval_is_stored_Pending()
    {
        var harness = Harness();
        harness.Constraints.ForResource(RowanId, Set(new RequiresApproval()));

        var result = await harness.ConstrainedBookingService().CreateAsync(BookingPeople.Member, RowanId, Slot(Tomorrow(10), Tomorrow(11)), Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal(BookingStatus.Pending, Assert.Single(harness.Bookings.Committed).Status);
        Assert.Equal("booking.created", Assert.Single(harness.AuditLog.Committed).Action);
    }

    [Fact]
    [Trait("Rule", "BOOK-10")]
    [Trait("Rule", "AUDIT-1")]
    public async Task An_admin_books_for_a_Member_who_is_recorded_as_for_and_on_whose_behalf()
    {
        var harness = Harness();

        var result = await harness.ConstrainedBookingService().CreateAsync(
            ServiceHarness.Admin, LarchId, Slot(Tomorrow(10), Tomorrow(11), forUserId: BookingPeople.MemberId), Ct);

        Assert.True(result.IsSuccess);
        var stored = Assert.Single(harness.Bookings.Committed);
        Assert.Equal(BookingPeople.MemberId, stored.ForUserId);
        Assert.Equal(ServiceHarness.AdminId, stored.MadeByUserId);
        Assert.Equal(new UserSummary(BookingPeople.MemberId, "Rowan Pike"), result.Value.BookedFor);
        Assert.Equal(new UserSummary(ServiceHarness.AdminId, "Greta Vale"), result.Value.BookedBy);
        var entry = Assert.Single(harness.AuditLog.Committed);
        Assert.Equal(ServiceHarness.AdminId, entry.ActorUserId);
        Assert.Equal(BookingPeople.MemberId, entry.OnBehalfOfUserId);
    }

    [Fact]
    [Trait("Rule", "BOOK-10")]
    [Trait("Rule", "CON-6")]
    public async Task An_admin_booking_the_car_for_a_non_driver_is_refused_under_CON_6_for_that_Member()
    {
        var harness = Harness();

        var result = await harness.ConstrainedBookingService().CreateAsync(
            ServiceHarness.Admin, CarId, Slot(Tomorrow(10), Tomorrow(12), 2, forUserId: BookingPeople.MemberId), Ct);

        Assert.Equal(["CON-6"], RuleIds(result));
        AssertNothingWritten(harness, 0);
    }

    [Fact]
    [Trait("Rule", "BOOK-10")]
    public async Task A_Member_booking_for_someone_else_is_forbidden_and_nothing_is_written()
    {
        var harness = Harness();

        var result = await harness.ConstrainedBookingService().CreateAsync(
            BookingPeople.Member, LarchId, Slot(Tomorrow(10), Tomorrow(11), forUserId: BookingPeople.OtherMemberId), Ct);

        var violation = Assert.Single(result.Violations);
        Assert.Equal("BOOK-10", violation.RuleId);
        Assert.Equal(ViolationKind.Forbidden, violation.Kind);
        AssertNothingWritten(harness, 0);
    }

    [Fact]
    [Trait("Rule", "RES-4")]
    [Trait("Rule", "AUDIT-1")]
    public async Task A_room_booking_with_catering_stores_the_order_and_both_entries_in_one_save()
    {
        var harness = Harness();
        var start = TestClock.Now.AddDays(2).AddHours(3);

        var result = await harness.ConstrainedBookingService().CreateAsync(
            BookingPeople.Member, LarchId, Slot(start, start.AddHours(1), catering: new CateringDetails(SandwichesId, 5, "Two vegetarian")), Ct);

        Assert.True(result.IsSuccess);
        var order = Assert.Single(harness.CateringOrders.Committed);
        Assert.Equal(result.Value.Booking.Id, order.BookingId);
        Assert.Equal(SandwichesId, order.CateringItemId);
        Assert.Equal(5, order.Headcount);
        Assert.Equal("Two vegetarian", order.Notes);
        Assert.Equal(CateringOrderStatus.Active, order.Status);
        Assert.Equal(1, harness.UnitOfWork.SaveCount);
        Assert.Equal(["booking.created", "catering.ordered"], harness.AuditLog.Committed.Select(entry => entry.Action).Order(StringComparer.Ordinal));
    }

    [Fact]
    [Trait("Rule", "RES-4")]
    [Trait("Rule", "CON-2")]
    public async Task Catering_for_a_meeting_tomorrow_morning_is_inside_the_24_h_notice_and_refused_under_CON_2()
    {
        var harness = Harness();

        var result = await harness.ConstrainedBookingService().CreateAsync(
            BookingPeople.Member, LarchId, Slot(Tomorrow(8), Tomorrow(9), catering: new CateringDetails(SandwichesId, 4, null)), Ct);

        Assert.Equal(["CON-2"], RuleIds(result));
        AssertNothingWritten(harness, 0);
    }

    [Fact]
    [Trait("Rule", "RES-4")]
    public async Task Catering_of_a_retired_item_is_refused_under_RES_4()
    {
        var harness = Harness();

        var result = await harness.ConstrainedBookingService().CreateAsync(
            BookingPeople.Member, LarchId, Slot(Day(30, 10), Day(30, 11), catering: new CateringDetails(RetiredItemId, 4, null)), Ct);

        Assert.Equal(["RES-4"], RuleIds(result));
        AssertNothingWritten(harness, 0);
    }

    [Fact]
    [Trait("Rule", "RES-4")]
    [Trait("Rule", "BOOK-3")]
    public async Task A_too_long_booking_with_too_much_catering_lists_the_booking_s_and_the_order_s_violations_together()
    {
        var harness = Harness();

        var result = await harness.ConstrainedBookingService().CreateAsync(
            BookingPeople.Member, LarchId, Slot(Day(30, 10), Day(30, 15), catering: new CateringDetails(SandwichesId, 9, null)), Ct);

        Assert.Equal(["CON-1", "CON-5"], RuleIds(result));
        AssertNothingWritten(harness, 0);
    }

    [Fact]
    [Trait("Rule", "BOOK-3")]
    [Trait("Rule", "CON-4")]
    public async Task A_slot_that_is_taken_and_outside_the_window_is_refused_by_the_rule_not_the_overlap()
    {
        var harness = Harness(Held(FirstCarBookingId, LarchId, BookingPeople.OtherMemberId, Tomorrow(18), Tomorrow(20)));

        var result = await harness.ConstrainedBookingService().CreateAsync(BookingPeople.Member, LarchId, Slot(Tomorrow(18), Tomorrow(20)), Ct);

        Assert.Equal(["CON-4"], RuleIds(result));
        Assert.Equal(ViolationKind.BusinessRule, Assert.Single(result.Violations).Kind);
    }
}
