using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Resources;
using Aries.Bookings.Domain.Tests.Builders;

namespace Aries.Bookings.Domain.Tests.Bookings;

/// <summary>
/// BOOK-7's auto-release (api-contract C8.6.1.3, amended 2026-11-21): a <c>Confirmed</c> room booking not checked in is
/// due only while it is still running, start + 15 minutes &lt; now &lt; end, strictly on both sides. It then becomes
/// <c>Released</c> and frees its slot (data-model C2). At exactly start + 15 minutes it is not yet due (a check-in then
/// still wins); at its end instant and after, it is history and is never released. A checked-in booking, a car booking,
/// a block and any booking that is not <c>Confirmed</c> are never released. The booking runs Wed 25/11/2026 10:00–11:00
/// (GMT).
/// </summary>
public sealed class BookingReleaseTests
{
    private static readonly DateTimeOffset Start = new(2026, 11, 25, 10, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset End = new(2026, 11, 25, 11, 0, 0, TimeSpan.Zero);
    private static readonly Guid AdminId = new("0193b2c0-0000-7000-8000-000000000a72");

    /// <summary>The first whole minute the booking is due: one minute past start + 15.</summary>
    private static readonly DateTimeOffset Due = Start.AddMinutes(16);

    private static Resource Room() => new ResourceBuilder().Build();

    private static void AssertRefused(Result<Booking> result)
    {
        Assert.False(result.IsSuccess);
        Assert.Equal("BOOK-7", Assert.Single(result.Violations).RuleId);
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public void Exactly_15_minutes_after_the_start_the_booking_is_not_due_yet_and_a_check_in_then_still_wins()
    {
        var booking = new BookingBuilder().Build();
        Assert.Equal(End, booking.End);

        AssertRefused(booking.Release(Room(), Start.AddMinutes(15)));

        var checkedIn = booking.CheckIn(Room(), Start.AddMinutes(15));
        Assert.True(checkedIn.IsSuccess);
        Assert.Equal(Start.AddMinutes(15), checkedIn.Value.CheckedInAt);
        AssertRefused(checkedIn.Value.Release(Room(), Due));
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public void Fourteen_minutes_after_the_start_the_booking_is_not_released_yet()
    {
        var released = new BookingBuilder().Build().Release(Room(), Start.AddMinutes(14));

        AssertRefused(released);
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public void Sixteen_minutes_after_the_start_the_booking_is_released()
    {
        var released = new BookingBuilder().Build().Release(Room(), Due);

        Assert.True(released.IsSuccess);
        Assert.Equal(BookingStatus.Released, released.Value.Status);
        Assert.False(released.Value.IsActive);
        Assert.Null(released.Value.CheckedInAt);
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public void A_minute_before_its_end_the_booking_is_still_running_and_is_released()
    {
        var released = new BookingBuilder().Build().Release(Room(), End.AddMinutes(-1));

        Assert.True(released.IsSuccess);
        Assert.Equal(BookingStatus.Released, released.Value.Status);
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public void At_its_end_instant_the_booking_is_not_due()
    {
        var booking = new BookingBuilder().Build();
        Assert.Equal(End, booking.End);

        AssertRefused(booking.Release(Room(), End));
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public void A_booking_that_has_ended_without_a_check_in_is_history_and_is_never_released()
    {
        var booking = new BookingBuilder().Build();

        AssertRefused(booking.Release(Room(), Start.AddHours(3)));
        Assert.Equal(BookingStatus.Confirmed, booking.Status);
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public void Releasing_keeps_the_booking_itself_in_history()
    {
        var booking = new BookingBuilder().WithAttendees(5).Build();

        var released = booking.Release(Room(), Due);

        Assert.True(released.IsSuccess);
        Assert.Equal(booking.Id, released.Value.Id);
        Assert.Equal(Start, released.Value.Start);
        Assert.Equal(booking.End, released.Value.End);
        Assert.Equal(5, released.Value.Attendees);
        Assert.Equal(BookingBuilder.OwnerId, released.Value.ForUserId);
        Assert.Null(released.Value.CancelledByUserId);
        Assert.Null(released.Value.CancellationReason);
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    [Trait("Rule", "BOOK-1")]
    public void A_released_booking_frees_its_slot()
    {
        var released = new BookingBuilder().Build().Release(Room(), Due);
        Assert.True(released.IsSuccess);
        var rest = new BookingBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000a73"))
            .From(Start.AddMinutes(15), Start.AddHours(1)).Build();

        Assert.Null(rest.FindClash([released.Value]));
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public void A_checked_in_booking_is_never_released()
    {
        var checkedIn = new BookingBuilder().CheckedIn(Start.AddMinutes(-5)).Build();

        AssertRefused(checkedIn.Release(Room(), Due));
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public void A_car_booking_is_never_released()
    {
        var car = new ResourceBuilder().WithId(BookingBuilder.DefaultResourceId).AsCar("TE26 REL").Build();

        AssertRefused(new BookingBuilder().Build().Release(car, Due));
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    [Trait("Rule", "RES-5")]
    public void A_block_is_never_released()
    {
        var block = new BookingBuilder().AsBlock(AdminId, "Refit: new blinds").Build();

        AssertRefused(block.Release(Room(), Due));
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public void A_pending_booking_is_not_released()
    {
        var pending = new BookingBuilder().WithStatus(BookingStatus.Pending).Build();

        AssertRefused(pending.Release(Room(), Due));
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public void A_cancelled_booking_is_not_released()
    {
        var cancelled = new BookingBuilder().Cancelled(BookingBuilder.OwnerId, Start.AddHours(-3), "Plans changed").Build();

        AssertRefused(cancelled.Release(Room(), Due));
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public void A_booking_released_once_is_never_released_again()
    {
        var once = new BookingBuilder().Build().Release(Room(), Due);
        Assert.True(once.IsSuccess);

        AssertRefused(once.Value.Release(Room(), Due.AddMinutes(1)));
    }
}
