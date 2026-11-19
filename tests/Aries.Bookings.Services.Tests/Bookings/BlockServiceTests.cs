using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Services.Tests.Builders;
using Aries.Bookings.Services.Tests.Support;
using static Aries.Bookings.Services.Tests.Bookings.BookingWorld;

namespace Aries.Bookings.Services.Tests.Bookings;

/// <summary>
/// <c>POST /api/resources/{id}/blocks</c>'s use case (RES-5, data-model C5): a block is a booking of kind Block. Clashes
/// with <c>CancelClashes</c> false are a BOOK-1 conflict and nothing is written; with true they are cancelled with the
/// block's reason, an entry each, and the block inserted, all in one save.
/// </summary>
public sealed class BlockServiceTests
{
    private const string Refit = "Refit: new carpet";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static BlockDetails NineToOne(bool cancelClashes = false) => new(Tomorrow(9), Tomorrow(13), Refit, cancelClashes);

    [Fact]
    [Trait("Rule", "RES-5")]
    public async Task An_Admin_blocks_a_free_period_and_the_block_is_stored_as_a_booking_of_kind_Block()
    {
        var harness = ServiceHarness.ForBookings(All());

        var result = await harness.BookingService().CreateBlockAsync(ServiceHarness.Admin, LarchId, NineToOne(), Ct);

        Assert.True(result.IsSuccess);
        Assert.Empty(result.Value.ClashingBookings);
        var stored = Assert.Single(harness.Bookings.Committed);
        Assert.Equal(result.Value.Block.Booking.Id, stored.Id);
        Assert.Equal(BookingKind.Block, stored.Kind);
        Assert.Equal(BookingStatus.Confirmed, stored.Status);
        Assert.Equal(LarchId, stored.ResourceId);
        Assert.Equal(Tomorrow(9), stored.Start);
        Assert.Equal(Tomorrow(13), stored.End);
        Assert.Equal(Refit, stored.Reason);
        Assert.Null(stored.ForUserId);
        Assert.Equal(ServiceHarness.AdminId, stored.MadeByUserId);
        Assert.Equal(0, stored.BufferMinutes);
        Assert.Equal(1, harness.UnitOfWork.SaveCount);
    }

    [Fact]
    [Trait("Rule", "RES-5")]
    [Trait("Rule", "AUDIT-1")]
    public async Task A_block_records_one_block_created_entry_with_the_reason()
    {
        var harness = ServiceHarness.ForBookings(All());

        var result = await harness.BookingService().CreateBlockAsync(ServiceHarness.Admin, LarchId, NineToOne(), Ct);

        Assert.True(result.IsSuccess);
        var entry = Assert.Single(harness.AuditLog.Committed);
        Assert.Equal("block.created", entry.Action);
        Assert.Equal("Block", entry.EntityType);
        Assert.Equal(result.Value.Block.Booking.Id, entry.EntityId);
        Assert.Equal(LarchId, entry.ResourceId);
        Assert.Equal(ServiceHarness.AdminId, entry.ActorUserId);
        Assert.Equal(TestClock.Now, entry.OccurredAt);
        Assert.Equal(Refit, entry.Reason);
    }

    [Fact]
    [Trait("Rule", "RES-5")]
    [Trait("Rule", "BOOK-1")]
    public async Task With_cancelClashes_false_a_clashing_booking_is_a_BOOK_1_conflict_listing_it_and_nothing_is_written()
    {
        var harness = ServiceHarness.ForBookings(All(), ExistingOnLarch());

        var result = await harness.BookingService().CreateBlockAsync(ServiceHarness.Admin, LarchId, NineToOne(), Ct);

        Assert.False(result.IsSuccess);
        var violation = Assert.Single(result.Violations);
        Assert.Equal("BOOK-1", violation.RuleId);
        Assert.Equal(ViolationKind.Conflict, violation.Kind);
        Assert.NotNull(violation.Extensions);
        Assert.True(violation.Extensions.ContainsKey("clashingBookings"), "The 409 lists clashingBookings[] (api-contract C8.3).");
        var kept = Assert.Single(harness.Bookings.Committed);
        Assert.Equal(BookingStatus.Confirmed, kept.Status);
        Assert.Equal(0, harness.UnitOfWork.SaveCount);
        Assert.Empty(harness.AuditLog.Committed);
    }

    [Fact]
    [Trait("Rule", "RES-5")]
    [Trait("Rule", "BOOK-4")]
    public async Task With_cancelClashes_true_the_clash_is_cancelled_with_the_blocks_reason_and_the_block_is_stored_in_one_save()
    {
        var harness = ServiceHarness.ForBookings(All(), ExistingOnLarch());

        var result = await harness.BookingService().CreateBlockAsync(ServiceHarness.Admin, LarchId, NineToOne(cancelClashes: true), Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal(ExistingBookingId, Assert.Single(result.Value.ClashingBookings).Booking.Id);
        var cancelled = Assert.Single(harness.Bookings.Committed, booking => booking.Id == ExistingBookingId);
        Assert.Equal(BookingStatus.Cancelled, cancelled.Status);
        Assert.Equal(Refit, cancelled.CancellationReason);
        Assert.Equal(ServiceHarness.AdminId, cancelled.CancelledByUserId);
        Assert.Equal(TestClock.Now, cancelled.CancelledAt);
        Assert.Single(harness.Bookings.Committed, booking => booking.Kind == BookingKind.Block);
        Assert.Equal(1, harness.UnitOfWork.SaveCount);
    }

    [Fact]
    [Trait("Rule", "RES-5")]
    [Trait("Rule", "AUDIT-1")]
    public async Task With_cancelClashes_true_each_cancelled_clash_records_a_booking_cancelled_entry_with_the_blocks_reason()
    {
        var harness = ServiceHarness.ForBookings(All(), ExistingOnLarch());

        var result = await harness.BookingService().CreateBlockAsync(ServiceHarness.Admin, LarchId, NineToOne(cancelClashes: true), Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal(2, harness.AuditLog.Committed.Count);
        var cancelledEntry = Assert.Single(harness.AuditLog.Committed, entry => entry.Action == "booking.cancelled");
        Assert.Equal(ExistingBookingId, cancelledEntry.EntityId);
        Assert.Equal(Refit, cancelledEntry.Reason);
        Assert.Single(harness.AuditLog.Committed, entry => entry.Action == "block.created");
    }

    [Fact]
    [Trait("Rule", "RES-5")]
    [Trait("Rule", "BOOK-1")]
    public async Task A_booking_ending_when_the_block_starts_is_not_a_clash()
    {
        var before = new BookingBuilder().WithId(ExistingBookingId).OnResource(LarchId).From(Tomorrow(8), Tomorrow(9))
            .For(BookingPeople.OtherMemberId).Build();
        var harness = ServiceHarness.ForBookings(All(), before);

        var result = await harness.BookingService().CreateBlockAsync(ServiceHarness.Admin, LarchId, NineToOne(), Ct);

        Assert.True(result.IsSuccess);
        Assert.Empty(result.Value.ClashingBookings);
        Assert.Equal(BookingStatus.Confirmed, Assert.Single(harness.Bookings.Committed, booking => booking.Id == ExistingBookingId).Status);
    }

    [Fact]
    [Trait("Rule", "RES-5")]
    [Trait("Rule", "BOOK-2")]
    public async Task A_block_ending_before_it_starts_is_a_BOOK_2_business_rule()
    {
        var harness = ServiceHarness.ForBookings(All());

        var result = await harness.BookingService().CreateBlockAsync(
            ServiceHarness.Admin, LarchId, new BlockDetails(Tomorrow(13), Tomorrow(9), Refit, false), Ct);

        Assert.False(result.IsSuccess);
        Assert.NotEmpty(result.Violations);
        Assert.All(result.Violations, violation =>
        {
            Assert.Equal("BOOK-2", violation.RuleId);
            Assert.Equal(ViolationKind.BusinessRule, violation.Kind);
        });
        Assert.Empty(harness.Bookings.Committed);
    }

    [Fact]
    [Trait("Rule", "RES-5")]
    public async Task A_block_on_an_unknown_resource_is_not_found()
    {
        var harness = ServiceHarness.ForBookings(All());

        var result = await harness.BookingService().CreateBlockAsync(ServiceHarness.Admin, UnknownId, NineToOne(), Ct);

        Assert.False(result.IsSuccess);
        Assert.Equal(ViolationKind.NotFound, Assert.Single(result.Violations).Kind);
    }

    [Fact]
    [Trait("Rule", "USER-3")]
    public async Task A_deactivated_admin_blocking_a_resource_is_forbidden_with_USER_3()
    {
        var harness = ServiceHarness.ForBookings(All());

        var result = await harness.BookingService().CreateBlockAsync(ServiceHarness.DeactivatedAdmin, LarchId, NineToOne(), Ct);

        Assert.False(result.IsSuccess);
        var violation = Assert.Single(result.Violations);
        Assert.Equal("USER-3", violation.RuleId);
        Assert.Equal(ViolationKind.Forbidden, violation.Kind);
        Assert.Empty(harness.Bookings.Committed);
    }
}
