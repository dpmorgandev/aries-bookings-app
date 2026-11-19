using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Services.Tests.Builders;
using Aries.Bookings.Services.Tests.Support;
using static Aries.Bookings.Services.Tests.Bookings.BookingWorld;

namespace Aries.Bookings.Services.Tests.Bookings;

/// <summary>
/// Finding F4/8, F4-8.2 (RES-5, api-contract C8.3): <c>PUT /api/bookings/{id}</c>'s use case on a block. An admin
/// passes ownership (C4's order), then the block refusal comes back alone: nothing staged, no audit entry, no save.
/// </summary>
public sealed class BookingServiceBlockChangeTests
{
    private const string BlockNeverChangedOnLarch =
        "This is a block on Larch, so it can't be changed. Cancel the block to lift it, then add a new block for the new period.";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static DateTimeOffset Thursday(int hour) => new(2026, 11, 26, hour, 0, 0, TimeSpan.Zero);

    /// <summary>F4-8.1's block on Larch, Thu 26/11/2026 09:00–13:00, made by the harness's admin.</summary>
    private static Booking BlockOnLarch() => new BookingBuilder().WithId(ExistingBookingId).OnResource(LarchId)
        .From(Thursday(9), Thursday(13)).AsBlock(ServiceHarness.AdminId, "Refit: new carpet").Build();

    [Fact]
    [Trait("Rule", "RES-5")]
    [Trait("Finding", "F4/8")]
    public async Task An_Admin_changing_a_block_gets_the_one_RES_5_conflict_and_nothing_is_staged_audited_or_saved()
    {
        var block = BlockOnLarch();
        var harness = ServiceHarness.ForBookings(All(), block);

        var result = await harness.BookingService().ChangeAsync(
            ServiceHarness.Admin, ExistingBookingId, new BookingDetails(Thursday(10), Thursday(12), 4, "Moved"), Ct);

        Assert.False(result.IsSuccess, "A block is never changed (api-contract C8.3, F4/8).");
        var violation = Assert.Single(result.Violations);
        Assert.Equal(RuleIds.Res5, violation.RuleId);
        Assert.Equal(ViolationKind.Conflict, violation.Kind);
        Assert.Equal(BlockNeverChangedOnLarch, violation.Message);
        Assert.False(
            violation.Extensions?.ContainsKey("alternatives") ?? false, "The block refusal carries no alternatives (api-contract C8.3).");
        Assert.Equal(0, harness.UnitOfWork.StagedCount);
        Assert.Equal(0, harness.UnitOfWork.SaveCount);
        Assert.Empty(harness.AuditLog.Committed);
        Assert.Same(block, Assert.Single(harness.Bookings.Committed));
    }
}
