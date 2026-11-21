using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Domain.Constraints;
using Aries.Bookings.Domain.Tests.Builders;

namespace Aries.Bookings.Domain.Tests.Constraints;

/// <summary>
/// CON-8 at its boundary (testing C4): the for user's active bookings starting after now on this type, this one
/// excluded, must be fewer than the quota (2 cars). Cancelled and past bookings don't count; pending ones do.
/// </summary>
public sealed class QuotaTests
{
    private static readonly Guid CarId = new("0193b2c0-0000-7000-8000-000000000a21");

    private static DateTimeOffset Day(int day, int hour) => new(2026, 11, day, hour, 0, 0, TimeSpan.Zero);

    private static ConstraintSet TwoCars() => ConstraintSets.Of(new Quota(2));

    private static Booking Held(int n, int day, BookingStatus status = BookingStatus.Confirmed) =>
        new BookingBuilder().WithId(new Guid($"0193b2c0-0000-7000-8000-000000000a3{n}")).OnResource(CarId)
            .From(Day(day, 10), Day(day, 12)).WithStatus(status).Build();

    private static BookingRequest Asking(params Booking[] held) =>
        new BookingRequestBuilder().On(new ResourceBuilder().WithId(CarId).AsCar("TE26 QTA").Build()).WithAttendees(2)
            .From(Day(30, 10), Day(30, 12)).Holding(held).Build();

    [Fact]
    [Trait("Rule", "CON-8")]
    public void A_first_car_booking_passes()
    {
        Assert.Empty(TwoCars().Check(Asking()));
    }

    [Fact]
    [Trait("Rule", "CON-8")]
    public void A_second_active_future_car_booking_passes()
    {
        Assert.Empty(TwoCars().Check(Asking(Held(1, 26))));
    }

    [Fact]
    [Trait("Rule", "CON-8")]
    public void A_third_active_future_car_booking_fails_CON_8()
    {
        ConstraintAssert.Only(TwoCars().Check(Asking(Held(1, 26), Held(2, 27))), "CON-8");
    }

    [Fact]
    [Trait("Rule", "CON-8")]
    public void A_third_after_one_of_the_two_was_cancelled_passes()
    {
        var cancelled = new BookingBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000a39")).OnResource(CarId)
            .From(Day(27, 10), Day(27, 12)).Cancelled(BookingBuilder.OwnerId, TestClock.Now, null).Build();

        Assert.Empty(TwoCars().Check(Asking(Held(1, 26), cancelled)));
    }

    [Fact]
    [Trait("Rule", "CON-8")]
    public void A_booking_that_already_started_does_not_count()
    {
        var started = new BookingBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000a38")).OnResource(CarId)
            .From(TestClock.Now.AddHours(-1), TestClock.Now.AddHours(2)).Build();

        Assert.Empty(TwoCars().Check(Asking(Held(1, 26), started)));
    }

    [Fact]
    [Trait("Rule", "CON-8")]
    public void A_pending_booking_counts_because_it_holds_its_slot()
    {
        ConstraintAssert.Only(TwoCars().Check(Asking(Held(1, 26), Held(2, 27, BookingStatus.Pending))), "CON-8");
    }

    [Fact]
    [Trait("Rule", "CON-8")]
    public void The_booking_being_changed_is_not_counted_against_itself()
    {
        var mine = Held(1, 26);
        var request = Asking(mine, Held(2, 27)) with { BookingId = mine.Id };

        Assert.Empty(TwoCars().Check(request));
    }
}
