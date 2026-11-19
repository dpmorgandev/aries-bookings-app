using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Services.Tests.Builders;
using Aries.Bookings.Services.Tests.Support;
using static Aries.Bookings.Services.Tests.Bookings.BookingWorld;

namespace Aries.Bookings.Services.Tests.Bookings;

/// <summary>
/// <c>PUT /api/bookings/{id}</c>'s use case (BOOK-5): owner or admin; every rule re-checked as if new, the booking
/// itself ignored in the overlap; one <c>booking.changed</c> entry (AUDIT-1).
/// </summary>
public sealed class BookingServiceChangeTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Booking MineOnLarch() => new BookingBuilder().WithId(SecondBookingId).OnResource(LarchId)
        .From(Tomorrow(10), Tomorrow(11)).For(BookingPeople.MemberId).Build();

    private static Booking OthersOnLarchAt(int hour) => new BookingBuilder().WithId(ExistingBookingId).OnResource(LarchId)
        .From(Tomorrow(hour), Tomorrow(hour + 1)).For(BookingPeople.OtherMemberId).Build();

    [Fact]
    [Trait("Rule", "BOOK-5")]
    public async Task The_owner_moves_their_booking_and_keeps_its_id_and_people()
    {
        var harness = ServiceHarness.ForBookings(All(), MineOnLarch());

        var result = await harness.BookingService().ChangeAsync(
            BookingPeople.Member, SecondBookingId, new BookingDetails(Tomorrow(14), Tomorrow(15, 30), 5, "Moved review"), Ct);

        Assert.True(result.IsSuccess);
        var stored = Assert.Single(harness.Bookings.Committed);
        Assert.Equal(SecondBookingId, stored.Id);
        Assert.Equal(Tomorrow(14), stored.Start);
        Assert.Equal(Tomorrow(15, 30), stored.End);
        Assert.Equal(5, stored.Attendees);
        Assert.Equal("Moved review", stored.Title);
        Assert.Equal(BookingPeople.MemberId, stored.ForUserId);
        Assert.Equal(BookingStatus.Confirmed, stored.Status);
        Assert.Equal(1, harness.UnitOfWork.SaveCount);
    }

    [Fact]
    [Trait("Rule", "BOOK-5")]
    [Trait("Rule", "BOOK-1")]
    public async Task A_change_overlapping_its_own_old_slot_succeeds_because_the_booking_ignores_itself()
    {
        var harness = ServiceHarness.ForBookings(All(), MineOnLarch());

        var result = await harness.BookingService().ChangeAsync(
            BookingPeople.Member, SecondBookingId, new BookingDetails(Tomorrow(10, 30), Tomorrow(11, 30), 4, "Half an hour later"), Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal(Tomorrow(10, 30), Assert.Single(harness.Bookings.Committed).Start);
    }

    [Fact]
    [Trait("Rule", "BOOK-5")]
    [Trait("Rule", "BOOK-1")]
    [Trait("Rule", "BOOK-9")]
    public async Task A_change_onto_another_booking_is_a_BOOK_1_conflict_with_alternatives_and_nothing_changes()
    {
        var harness = ServiceHarness.ForBookings(All(), MineOnLarch(), OthersOnLarchAt(14));

        var result = await harness.BookingService().ChangeAsync(
            BookingPeople.Member, SecondBookingId, new BookingDetails(Tomorrow(14), Tomorrow(15), 4, "Clash"), Ct);

        Assert.False(result.IsSuccess);
        var violation = Assert.Single(result.Violations);
        Assert.Equal("BOOK-1", violation.RuleId);
        Assert.Equal(ViolationKind.Conflict, violation.Kind);
        Assert.NotNull(violation.Extensions);
        Assert.True(violation.Extensions.ContainsKey("alternatives"), "A 409 BOOK-1 on PUT carries alternatives[] (api-contract C2.5).");
        Assert.Equal(Tomorrow(10), Assert.Single(harness.Bookings.Committed, booking => booking.Id == SecondBookingId).Start);
        Assert.Equal(0, harness.UnitOfWork.SaveCount);
    }

    [Fact]
    [Trait("Rule", "BOOK-5")]
    [Trait("Rule", "BOOK-2")]
    public async Task A_change_into_the_past_is_a_BOOK_2_business_rule_as_if_new()
    {
        var harness = ServiceHarness.ForBookings(All(), MineOnLarch());

        var result = await harness.BookingService().ChangeAsync(
            BookingPeople.Member, SecondBookingId, new BookingDetails(TestClock.Now.AddMinutes(-15), TestClock.Now.AddMinutes(45), 4, "Too late"), Ct);

        Assert.False(result.IsSuccess);
        Assert.NotEmpty(result.Violations);
        Assert.All(result.Violations, violation => Assert.Equal("BOOK-2", violation.RuleId));
        Assert.Equal(0, harness.UnitOfWork.SaveCount);
    }

    [Fact]
    [Trait("Rule", "BOOK-5")]
    [Trait("Rule", "BOOK-2")]
    public async Task A_change_off_the_15_minute_grid_is_a_BOOK_2_business_rule()
    {
        var harness = ServiceHarness.ForBookings(All(), MineOnLarch());

        var result = await harness.BookingService().ChangeAsync(
            BookingPeople.Member, SecondBookingId, new BookingDetails(Tomorrow(10), Tomorrow(11, 10), 4, "Off grid"), Ct);

        Assert.False(result.IsSuccess);
        Assert.All(result.Violations, violation => Assert.Equal("BOOK-2", violation.RuleId));
    }

    [Fact]
    [Trait("Rule", "BOOK-5")]
    public async Task A_Member_changing_another_users_booking_is_forbidden_and_nothing_changes()
    {
        var harness = ServiceHarness.ForBookings(All(), OthersOnLarchAt(10));

        var result = await harness.BookingService().ChangeAsync(
            BookingPeople.Member, ExistingBookingId, new BookingDetails(Tomorrow(14), Tomorrow(15), 4, "Not mine"), Ct);

        Assert.False(result.IsSuccess);
        Assert.Equal(ViolationKind.Forbidden, Assert.Single(result.Violations).Kind);
        Assert.Equal(Tomorrow(10), Assert.Single(harness.Bookings.Committed).Start);
        Assert.Empty(harness.AuditLog.Committed);
    }

    [Fact]
    [Trait("Rule", "BOOK-5")]
    public async Task An_Admin_changes_another_users_booking()
    {
        var harness = ServiceHarness.ForBookings(All(), OthersOnLarchAt(10));

        var result = await harness.BookingService().ChangeAsync(
            ServiceHarness.Admin, ExistingBookingId, new BookingDetails(Tomorrow(14), Tomorrow(15), 3, "Moved by the office"), Ct);

        Assert.True(result.IsSuccess);
        var stored = Assert.Single(harness.Bookings.Committed);
        Assert.Equal(Tomorrow(14), stored.Start);
        Assert.Equal(BookingPeople.OtherMemberId, stored.ForUserId);
    }

    [Fact]
    [Trait("Rule", "BOOK-5")]
    public async Task Changing_an_unknown_booking_is_not_found()
    {
        var harness = ServiceHarness.ForBookings(All(), MineOnLarch());

        var result = await harness.BookingService().ChangeAsync(BookingPeople.Member, UnknownId, TenToEleven(), Ct);

        Assert.False(result.IsSuccess);
        Assert.Equal(ViolationKind.NotFound, Assert.Single(result.Violations).Kind);
    }

    [Fact]
    [Trait("Rule", "AUDIT-1")]
    [Trait("Rule", "BOOK-5")]
    public async Task A_change_records_one_booking_changed_entry_with_the_start_before_and_after()
    {
        var harness = ServiceHarness.ForBookings(All(), MineOnLarch());

        var result = await harness.BookingService().ChangeAsync(
            BookingPeople.Member, SecondBookingId, new BookingDetails(Tomorrow(14), Tomorrow(15), 4, "Design review"), Ct);

        Assert.True(result.IsSuccess);
        var entry = Assert.Single(harness.AuditLog.Committed);
        Assert.Equal("booking.changed", entry.Action);
        Assert.Equal("Booking", entry.EntityType);
        Assert.Equal(SecondBookingId, entry.EntityId);
        Assert.Equal(LarchId, entry.ResourceId);
        Assert.Equal(BookingPeople.MemberId, entry.ActorUserId);
        Assert.Equal(TestClock.Now, entry.OccurredAt);
        var start = Assert.Single(entry.Changes, change => change.Field == "start");
        Assert.NotNull(start.Before);
        Assert.NotNull(start.After);
        Assert.NotEqual(start.Before, start.After);
    }
}
