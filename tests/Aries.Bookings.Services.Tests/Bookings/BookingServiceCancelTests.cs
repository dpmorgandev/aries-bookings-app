using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Services.Tests.Builders;
using Aries.Bookings.Services.Tests.Support;
using static Aries.Bookings.Services.Tests.Bookings.BookingWorld;

namespace Aries.Bookings.Services.Tests.Bookings;

/// <summary>
/// <c>POST /api/bookings/{id}/cancellation</c>'s use case (BOOK-4; a block is lifted the same way, RES-5): own, or an
/// admin's with a reason; twice is a conflict; the slot is freed and the row stays; one entry with the reason (AUDIT-1).
/// </summary>
public sealed class BookingServiceCancelTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Booking MineOnLarch() => new BookingBuilder().WithId(SecondBookingId).OnResource(LarchId)
        .From(Tomorrow(10), Tomorrow(11)).For(BookingPeople.MemberId).Build();

    [Fact]
    [Trait("Rule", "BOOK-4")]
    public async Task The_booker_cancels_their_own_booking_and_it_stays_with_who_and_when()
    {
        var harness = ServiceHarness.ForBookings(All(), MineOnLarch());

        var result = await harness.BookingService().CancelAsync(BookingPeople.Member, SecondBookingId, null, Ct);

        Assert.True(result.IsSuccess);
        var stored = Assert.Single(harness.Bookings.Committed);
        Assert.Equal(BookingStatus.Cancelled, stored.Status);
        Assert.Equal(TestClock.Now, stored.CancelledAt);
        Assert.Equal(BookingPeople.MemberId, stored.CancelledByUserId);
        Assert.Null(stored.CancellationReason);
        Assert.Equal(Tomorrow(10), stored.Start);
        Assert.Equal(new UserSummary(BookingPeople.MemberId, "Rowan Pike"), result.Value.CancelledBy);
    }

    [Fact]
    [Trait("Rule", "BOOK-4")]
    public async Task An_Admin_cancels_another_users_booking_with_a_reason()
    {
        var harness = ServiceHarness.ForBookings(All(), MineOnLarch());

        var result = await harness.BookingService().CancelAsync(ServiceHarness.Admin, SecondBookingId, "Room needed for the board", Ct);

        Assert.True(result.IsSuccess);
        var stored = Assert.Single(harness.Bookings.Committed);
        Assert.Equal(BookingStatus.Cancelled, stored.Status);
        Assert.Equal(ServiceHarness.AdminId, stored.CancelledByUserId);
        Assert.Equal("Room needed for the board", stored.CancellationReason);
    }

    [Fact]
    [Trait("Rule", "BOOK-4")]
    public async Task An_Admin_cancelling_another_users_booking_without_a_reason_is_a_BOOK_4_business_rule()
    {
        var harness = ServiceHarness.ForBookings(All(), MineOnLarch());

        var result = await harness.BookingService().CancelAsync(ServiceHarness.Admin, SecondBookingId, null, Ct);

        Assert.False(result.IsSuccess);
        var violation = Assert.Single(result.Violations);
        Assert.Equal("BOOK-4", violation.RuleId);
        Assert.Equal(ViolationKind.BusinessRule, violation.Kind);
        Assert.Equal(BookingStatus.Confirmed, Assert.Single(harness.Bookings.Committed).Status);
        Assert.Equal(0, harness.UnitOfWork.SaveCount);
    }

    [Fact]
    [Trait("Rule", "BOOK-4")]
    public async Task A_Member_cancelling_another_users_booking_is_forbidden_with_BOOK_4()
    {
        var harness = ServiceHarness.ForBookings(All(), MineOnLarch());

        var result = await harness.BookingService().CancelAsync(BookingPeople.OtherMember, SecondBookingId, "Not mine", Ct);

        Assert.False(result.IsSuccess);
        var violation = Assert.Single(result.Violations);
        Assert.Equal("BOOK-4", violation.RuleId);
        Assert.Equal(ViolationKind.Forbidden, violation.Kind);
        Assert.Equal(BookingStatus.Confirmed, Assert.Single(harness.Bookings.Committed).Status);
    }

    [Fact]
    [Trait("Rule", "BOOK-4")]
    public async Task Cancelling_a_cancelled_booking_is_a_BOOK_4_conflict_and_keeps_the_first_cancellation()
    {
        var earlier = TestClock.Now.AddHours(-2);
        var cancelled = new BookingBuilder().WithId(SecondBookingId).OnResource(LarchId).From(Tomorrow(10), Tomorrow(11))
            .For(BookingPeople.MemberId).Cancelled(BookingPeople.MemberId, earlier, "Plans changed").Build();
        var harness = ServiceHarness.ForBookings(All(), cancelled);

        var result = await harness.BookingService().CancelAsync(BookingPeople.Member, SecondBookingId, null, Ct);

        Assert.False(result.IsSuccess);
        var violation = Assert.Single(result.Violations);
        Assert.Equal("BOOK-4", violation.RuleId);
        Assert.Equal(ViolationKind.Conflict, violation.Kind);
        var stored = Assert.Single(harness.Bookings.Committed);
        Assert.Equal(earlier, stored.CancelledAt);
        Assert.Equal("Plans changed", stored.CancellationReason);
        Assert.Empty(harness.AuditLog.Committed);
    }

    [Fact]
    [Trait("Rule", "BOOK-4")]
    public async Task Cancelling_an_unknown_booking_is_not_found()
    {
        var harness = ServiceHarness.ForBookings(All(), MineOnLarch());

        var result = await harness.BookingService().CancelAsync(BookingPeople.Member, UnknownId, null, Ct);

        Assert.False(result.IsSuccess);
        Assert.Equal(ViolationKind.NotFound, Assert.Single(result.Violations).Kind);
    }

    [Fact]
    [Trait("Rule", "BOOK-4")]
    [Trait("Rule", "BOOK-1")]
    public async Task A_cancelled_booking_frees_its_slot_for_a_new_booking()
    {
        var harness = ServiceHarness.ForBookings(All(), MineOnLarch());
        var service = harness.BookingService();
        var cancelled = await service.CancelAsync(BookingPeople.Member, SecondBookingId, null, Ct);
        Assert.True(cancelled.IsSuccess);

        var rebooked = await service.CreateAsync(BookingPeople.OtherMember, LarchId, TenToEleven("Took the freed slot"), Ct);

        Assert.True(rebooked.IsSuccess);
        Assert.Equal(2, harness.Bookings.Committed.Count);
    }

    [Fact]
    [Trait("Rule", "AUDIT-1")]
    [Trait("Rule", "BOOK-4")]
    public async Task A_cancellation_records_one_booking_cancelled_entry_with_the_reason()
    {
        var harness = ServiceHarness.ForBookings(All(), MineOnLarch());

        var result = await harness.BookingService().CancelAsync(ServiceHarness.Admin, SecondBookingId, "Room needed for the board", Ct);

        Assert.True(result.IsSuccess);
        var entry = Assert.Single(harness.AuditLog.Committed);
        Assert.Equal("booking.cancelled", entry.Action);
        Assert.Equal("Booking", entry.EntityType);
        Assert.Equal(SecondBookingId, entry.EntityId);
        Assert.Equal(LarchId, entry.ResourceId);
        Assert.Equal(ServiceHarness.AdminId, entry.ActorUserId);
        Assert.Equal(TestClock.Now, entry.OccurredAt);
        Assert.Equal("Room needed for the board", entry.Reason);
        Assert.Equal("Cancelled", Assert.Single(entry.Changes, change => change.Field == "status").After);
    }

    [Fact]
    [Trait("Rule", "RES-5")]
    [Trait("Rule", "AUDIT-1")]
    public async Task Lifting_a_block_by_cancellation_records_one_block_cancelled_entry()
    {
        var block = new BookingBuilder().WithId(ExistingBookingId).OnResource(LarchId).From(Tomorrow(9), Tomorrow(13))
            .AsBlock(ServiceHarness.AdminId, "Refit: new carpet").Build();
        var harness = ServiceHarness.ForBookings(All(), block);

        var result = await harness.BookingService().CancelAsync(ServiceHarness.Admin, ExistingBookingId, "Refit finished early", Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal(BookingStatus.Cancelled, Assert.Single(harness.Bookings.Committed).Status);
        var entry = Assert.Single(harness.AuditLog.Committed);
        Assert.Equal("block.cancelled", entry.Action);
        Assert.Equal("Block", entry.EntityType);
        Assert.Equal(ExistingBookingId, entry.EntityId);
        Assert.Equal("Refit finished early", entry.Reason);
    }
}
