using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Resources;
using Aries.Bookings.Domain.Tests.Builders;

namespace Aries.Bookings.Domain.Tests.Bookings;

/// <summary>
/// BOOK-7's check-in (api-contract C8.6.1): open from 15 minutes before the start to 15 minutes after it, both
/// inclusive, for a <c>Confirmed</c> booking (not a block) on a room. A second check-in is the conflict kind (C5.2);
/// every other refusal is a business rule. The booking starts Wed 25/11/2026 10:00 (GMT, so UTC = London).
/// </summary>
public sealed class BookingCheckInTests
{
    private static readonly DateTimeOffset Start = new(2026, 11, 25, 10, 0, 0, TimeSpan.Zero);
    private static readonly Guid AdminId = new("0193b2c0-0000-7000-8000-000000000a71");

    private static Resource Room() => new ResourceBuilder().Build();

    private static Booking Confirmed() => new BookingBuilder().Build();

    private static RuleViolation SingleBook7(Result<Booking> result, ViolationKind kind)
    {
        Assert.False(result.IsSuccess);
        var violation = Assert.Single(result.Violations);
        Assert.Equal("BOOK-7", violation.RuleId);
        Assert.Equal(kind, violation.Kind);
        Assert.False(string.IsNullOrWhiteSpace(violation.Message), "Every violation says what went wrong and how to fix it.");
        return violation;
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public void Checking_in_exactly_15_minutes_before_the_start_is_allowed_and_records_the_instant()
    {
        var at = Start.AddMinutes(-15);

        var checkedIn = Confirmed().CheckIn(Room(), at);

        Assert.True(checkedIn.IsSuccess);
        Assert.Equal(at, checkedIn.Value.CheckedInAt);
        Assert.Equal(BookingStatus.Confirmed, checkedIn.Value.Status);
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public void Checking_in_14_minutes_before_the_start_is_allowed()
    {
        var at = Start.AddMinutes(-14);

        var checkedIn = Confirmed().CheckIn(Room(), at);

        Assert.True(checkedIn.IsSuccess);
        Assert.Equal(at, checkedIn.Value.CheckedInAt);
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public void Checking_in_16_minutes_before_the_start_is_too_early_a_BOOK_7_business_rule()
    {
        var checkedIn = Confirmed().CheckIn(Room(), Start.AddMinutes(-16));

        SingleBook7(checkedIn, ViolationKind.BusinessRule);
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public void Checking_in_exactly_15_minutes_after_the_start_is_allowed_and_records_the_instant()
    {
        var at = Start.AddMinutes(15);

        var checkedIn = Confirmed().CheckIn(Room(), at);

        Assert.True(checkedIn.IsSuccess);
        Assert.Equal(at, checkedIn.Value.CheckedInAt);
        Assert.Equal(BookingStatus.Confirmed, checkedIn.Value.Status);
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public void Checking_in_14_minutes_after_the_start_is_allowed()
    {
        var at = Start.AddMinutes(14);

        var checkedIn = Confirmed().CheckIn(Room(), at);

        Assert.True(checkedIn.IsSuccess);
        Assert.Equal(at, checkedIn.Value.CheckedInAt);
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public void Checking_in_16_minutes_after_the_start_is_too_late_a_BOOK_7_business_rule()
    {
        var checkedIn = Confirmed().CheckIn(Room(), Start.AddMinutes(16));

        SingleBook7(checkedIn, ViolationKind.BusinessRule);
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public void Too_early_and_too_late_say_different_things()
    {
        var early = SingleBook7(Confirmed().CheckIn(Room(), Start.AddMinutes(-16)), ViolationKind.BusinessRule);
        var late = SingleBook7(Confirmed().CheckIn(Room(), Start.AddMinutes(16)), ViolationKind.BusinessRule);

        Assert.NotEqual(early.Message, late.Message);
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public void Checking_in_a_car_booking_is_a_BOOK_7_business_rule()
    {
        var car = new ResourceBuilder().WithId(BookingBuilder.DefaultResourceId).AsCar("TE26 CHK").Build();

        var checkedIn = Confirmed().CheckIn(car, Start);

        SingleBook7(checkedIn, ViolationKind.BusinessRule);
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    [Trait("Rule", "RES-5")]
    public void Checking_in_a_block_is_a_BOOK_7_business_rule()
    {
        var block = new BookingBuilder().AsBlock(AdminId, "Refit: new blinds").Build();

        var checkedIn = block.CheckIn(Room(), Start);

        SingleBook7(checkedIn, ViolationKind.BusinessRule);
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public void Checking_in_a_pending_booking_is_a_BOOK_7_business_rule()
    {
        var pending = new BookingBuilder().WithStatus(BookingStatus.Pending).Build();

        var checkedIn = pending.CheckIn(Room(), Start);

        SingleBook7(checkedIn, ViolationKind.BusinessRule);
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public void Checking_in_a_cancelled_booking_is_a_BOOK_7_business_rule()
    {
        var cancelled = new BookingBuilder().Cancelled(BookingBuilder.OwnerId, Start.AddHours(-3), "Plans changed").Build();

        var checkedIn = cancelled.CheckIn(Room(), Start);

        SingleBook7(checkedIn, ViolationKind.BusinessRule);
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public void Checking_in_a_released_booking_is_a_BOOK_7_business_rule()
    {
        var released = new BookingBuilder().WithStatus(BookingStatus.Released).Build();

        var checkedIn = released.CheckIn(Room(), Start.AddMinutes(15));

        SingleBook7(checkedIn, ViolationKind.BusinessRule);
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public void A_second_check_in_is_a_BOOK_7_conflict_and_keeps_the_first_instant()
    {
        var first = Start.AddMinutes(-10);
        var checkedIn = new BookingBuilder().CheckedIn(first).Build();

        var again = checkedIn.CheckIn(Room(), Start);

        SingleBook7(again, ViolationKind.Conflict);
        Assert.Equal(first, checkedIn.CheckedInAt);
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public void A_second_check_in_after_the_window_closed_is_still_the_conflict()
    {
        var checkedIn = new BookingBuilder().CheckedIn(Start.AddMinutes(-10)).Build();

        var again = checkedIn.CheckIn(Room(), Start.AddMinutes(30));

        SingleBook7(again, ViolationKind.Conflict);
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public void Checking_in_keeps_the_booking_itself_and_its_slot()
    {
        var booking = Confirmed();

        var checkedIn = booking.CheckIn(Room(), Start);

        Assert.True(checkedIn.IsSuccess);
        Assert.Equal(booking.Id, checkedIn.Value.Id);
        Assert.Equal(Start, checkedIn.Value.Start);
        Assert.Equal(booking.End, checkedIn.Value.End);
        Assert.Equal(booking.OccupiedUntil, checkedIn.Value.OccupiedUntil);
        Assert.Equal(BookingBuilder.OwnerId, checkedIn.Value.ForUserId);
        Assert.Equal("Design review", checkedIn.Value.Title);
        Assert.True(checkedIn.Value.IsActive);
    }
}
