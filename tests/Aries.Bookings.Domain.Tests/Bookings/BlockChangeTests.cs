using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Tests.Builders;
using Aries.Bookings.Domain.Users;

namespace Aries.Bookings.Domain.Tests.Bookings;

/// <summary>
/// Finding F4/8, F4-8.2 (RES-5, api-contract C2.8, C8.3): a block is lifted by cancelling it and is never changed.
/// <see cref="Booking.Change"/> on a row of kind Block, active or cancelled, is one <c>Conflict</c> under RES-5 with
/// the pinned words naming the resource, refused before the inactive-booking check and before every BOOK-2 or RES-2 rule.
/// </summary>
public sealed class BlockChangeTests
{
    private const string Refit = "Refit: new carpet";

    private const string BlockNeverChangedOnLarch =
        "This is a block on Larch, so it can't be changed. Cancel the block to lift it, then add a new block for the new period.";

    private static readonly Guid BlockId = new("0193b2c0-0000-7000-8000-000000000081");
    private static readonly Guid AdminId = new("0193b2c0-0000-7000-8000-000000000042");

    /// <summary>Mon 23/11/2026 10:00 London (GMT): the criterion's clock, 23 hours before <see cref="TestClock.Now"/>.</summary>
    private static readonly DateTimeOffset Now = TestClock.Now.AddHours(-23);

    private static DateTimeOffset Thursday(int hour) => new(2026, 11, 26, hour, 0, 0, TimeSpan.Zero);

    /// <summary>The block of F4-8.1 on <see cref="ResourceBuilder"/>'s default room, Larch: Thu 26/11/2026 09:00–13:00.</summary>
    private static Booking ActiveBlock()
    {
        var created = Booking.CreateBlock(BlockId, new ResourceBuilder().Build(), AdminId, Thursday(9), Thursday(13), Refit, Now);
        Assert.True(created.IsSuccess);
        return created.Value;
    }

    private static Result<Booking> MoveToTenUntilNoon(Booking block) =>
        block.Change(new ResourceBuilder().Build(), Thursday(10), Thursday(12), 4, "Moved", 0, Now);

    private static void AssertOnlyTheBlockRefusal(Result<Booking> result)
    {
        Assert.False(result.IsSuccess, "A block is never changed (api-contract C8.3, F4/8).");
        var violation = Assert.Single(result.Violations);
        Assert.Equal(RuleIds.Res5, violation.RuleId);
        Assert.Equal(ViolationKind.Conflict, violation.Kind);
        Assert.Equal(BlockNeverChangedOnLarch, violation.Message);
    }

    [Fact]
    [Trait("Rule", "RES-5")]
    [Trait("Finding", "F4/8")]
    public void Changing_an_active_block_is_one_RES_5_conflict_naming_the_room()
    {
        var result = MoveToTenUntilNoon(ActiveBlock());

        AssertOnlyTheBlockRefusal(result);
    }

    [Fact]
    [Trait("Rule", "RES-5")]
    [Trait("Finding", "F4/8")]
    public void Changing_a_cancelled_block_is_the_RES_5_conflict_not_BOOK_5s_cancelled_booking_words()
    {
        var lifted = ActiveBlock().Cancel(AdminId, Role.Admin, "Refit postponed", Now);
        Assert.True(lifted.IsSuccess);

        var result = MoveToTenUntilNoon(lifted.Value);

        AssertOnlyTheBlockRefusal(result);
    }

    [Fact]
    [Trait("Rule", "RES-5")]
    [Trait("Finding", "F4/8")]
    public void Changing_a_block_into_the_past_off_the_grid_is_still_only_the_RES_5_conflict()
    {
        // 23/11/2026 09:10–09:40 is both in the past at Now and off the 15-minute grid: BOOK-2 would refuse it as a booking.
        var result = ActiveBlock().Change(
            new ResourceBuilder().Build(), Now.AddMinutes(-50), Now.AddMinutes(-20), 4, "Moved", 0, Now);

        AssertOnlyTheBlockRefusal(result);
    }
}
