using Aries.Bookings.Domain.Constraints;
using Aries.Bookings.Domain.Tests.Builders;

namespace Aries.Bookings.Domain.Tests.Constraints;

/// <summary>CON-1 at its boundary (testing C4): <c>end − start ≤ minutes</c>, on the 15-minute grid. Each row its own test.</summary>
public sealed class MaxDurationTests
{
    private static DateTimeOffset Tomorrow(int hour, int minute = 0) => new(2026, 11, 25, hour, minute, 0, TimeSpan.Zero);

    private static ConstraintSet FourHours() => ConstraintSets.Of(new MaxDuration(240));

    [Fact]
    [Trait("Rule", "CON-1")]
    public void A_room_booking_of_exactly_4_h_passes()
    {
        var request = new BookingRequestBuilder().From(Tomorrow(10), Tomorrow(14)).Build();

        Assert.Empty(FourHours().Check(request));
    }

    [Fact]
    [Trait("Rule", "CON-1")]
    public void A_room_booking_of_3_h_45_min_passes()
    {
        var request = new BookingRequestBuilder().From(Tomorrow(10), Tomorrow(13, 45)).Build();

        Assert.Empty(FourHours().Check(request));
    }

    [Fact]
    [Trait("Rule", "CON-1")]
    public void A_room_booking_of_4_h_15_min_fails_CON_1()
    {
        var request = new BookingRequestBuilder().From(Tomorrow(10), Tomorrow(14, 15)).Build();

        ConstraintAssert.Only(FourHours().Check(request), "CON-1");
    }

    [Fact]
    [Trait("Rule", "CON-1")]
    public void A_5_h_room_booking_says_how_long_was_asked_and_the_room_s_maximum()
    {
        var request = new BookingRequestBuilder().From(Tomorrow(10), Tomorrow(15)).Build();

        var violation = ConstraintAssert.Only(FourHours().Check(request), "CON-1");

        Assert.Equal("5 h asked; Larch allows at most 4 h. Shorten the booking or pick another room.", violation.Message);
    }

    [Fact]
    [Trait("Rule", "CON-1")]
    public void A_car_booking_of_exactly_3_days_passes()
    {
        var car = new ResourceBuilder().AsCar("TE26 DAY").Build();
        var request = new BookingRequestBuilder().On(car).WithAttendees(2)
            .From(Tomorrow(8), new DateTimeOffset(2026, 11, 28, 8, 0, 0, TimeSpan.Zero)).Build();

        Assert.Empty(ConstraintSets.Of(new MaxDuration(4320)).Check(request));
    }

    [Fact]
    [Trait("Rule", "CON-1")]
    public void A_car_booking_of_3_days_and_15_min_fails_CON_1()
    {
        var car = new ResourceBuilder().AsCar("TE26 DAY").Build();
        var request = new BookingRequestBuilder().On(car).WithAttendees(2)
            .From(Tomorrow(8), new DateTimeOffset(2026, 11, 28, 8, 15, 0, TimeSpan.Zero)).Build();

        ConstraintAssert.Only(ConstraintSets.Of(new MaxDuration(4320)).Check(request), "CON-1");
    }

    [Fact]
    [Trait("Rule", "CON-1")]
    public void With_no_max_duration_a_9_h_booking_passes()
    {
        var request = new BookingRequestBuilder().From(Tomorrow(8), Tomorrow(17)).Build();

        Assert.Empty(ConstraintSet.None.Check(request));
    }
}
