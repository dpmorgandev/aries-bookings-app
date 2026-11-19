using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Tests.Builders;

namespace Aries.Bookings.Domain.Tests.Bookings;

/// <summary>
/// RES-5 (<see cref="Booking.CreateBlock"/>): a block is a confirmed booking of kind Block, for nobody, with a reason
/// and no buffer, so BOOK-1's constraint covers it; its interval follows BOOK-2's shape rules.
/// </summary>
public sealed class BlockTests
{
    private static readonly Guid BlockId = new("0193b2c0-0000-7000-8000-000000000071");
    private static readonly Guid AdminId = new("0193b2c0-0000-7000-8000-000000000042");

    private static DateTimeOffset Tomorrow(int hour, int minute = 0) => new(2026, 11, 25, hour, minute, 0, TimeSpan.Zero);

    private static Result<Booking> Block(DateTimeOffset start, DateTimeOffset end) =>
        Booking.CreateBlock(BlockId, new ResourceBuilder().Build(), AdminId, start, end, "Refit: new carpet", TestClock.Now);

    [Fact]
    [Trait("Rule", "RES-5")]
    public void A_block_is_a_confirmed_booking_of_kind_Block_for_nobody_with_its_reason_and_no_buffer()
    {
        var result = Block(Tomorrow(9), Tomorrow(13));

        Assert.True(result.IsSuccess);
        var block = result.Value;
        Assert.Equal(BlockId, block.Id);
        Assert.Equal(BookingKind.Block, block.Kind);
        Assert.Equal(BookingStatus.Confirmed, block.Status);
        Assert.True(block.IsActive);
        Assert.Equal(BookingBuilder.DefaultResourceId, block.ResourceId);
        Assert.Equal(Tomorrow(9), block.Start);
        Assert.Equal(Tomorrow(13), block.End);
        Assert.Equal(0, block.BufferMinutes);
        Assert.Equal(Tomorrow(13), block.OccupiedUntil);
        Assert.Null(block.ForUserId);
        Assert.Equal(AdminId, block.MadeByUserId);
        Assert.Null(block.Attendees);
        Assert.Equal("Refit: new carpet", block.Reason);
        Assert.Equal(TestClock.Now, block.CreatedAt);
    }

    [Fact]
    [Trait("Rule", "RES-5")]
    [Trait("Rule", "BOOK-1")]
    public void A_booking_inside_a_block_clashes_with_it()
    {
        var block = Block(Tomorrow(9), Tomorrow(13)).Value;

        Assert.Equal(BlockId, new BookingBuilder().Build().FindClash([block])?.Id);
    }

    [Fact]
    [Trait("Rule", "RES-5")]
    [Trait("Rule", "BOOK-2")]
    public void A_block_ending_before_it_starts_fails_with_BOOK_2()
    {
        var result = Block(Tomorrow(13), Tomorrow(9));

        Assert.False(result.IsSuccess);
        Assert.NotEmpty(result.Violations);
        Assert.All(result.Violations, violation =>
        {
            Assert.Equal("BOOK-2", violation.RuleId);
            Assert.Equal(ViolationKind.BusinessRule, violation.Kind);
        });
    }

    [Fact]
    [Trait("Rule", "RES-5")]
    [Trait("Rule", "BOOK-2")]
    public void A_block_off_the_15_minute_grid_fails_with_BOOK_2()
    {
        var result = Block(Tomorrow(9, 10), Tomorrow(13));

        Assert.False(result.IsSuccess);
        Assert.All(result.Violations, violation => Assert.Equal("BOOK-2", violation.RuleId));
    }
}
