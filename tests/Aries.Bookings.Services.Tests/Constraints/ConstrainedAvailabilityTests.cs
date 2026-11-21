using Aries.Bookings.Domain.Constraints;
using Aries.Bookings.Domain.Resources;
using Aries.Bookings.Services.Tests.Builders;
using static Aries.Bookings.Services.Tests.Bookings.BookingWorld;
using static Aries.Bookings.Services.Tests.Constraints.ConstraintWorld;

namespace Aries.Bookings.Services.Tests.Constraints;

/// <summary>
/// RES-3 under F5 (api-contract C8.4): only resources free <b>and allowed</b> for this user (every CON rule passes,
/// CON-7's buffer included), each carrying CON-10's words from the same effective set.
/// </summary>
public sealed class ConstrainedAvailabilityTests
{
    private static readonly Guid HeldId = new("0193b2c0-0000-7000-8000-000000000851");
    private static readonly Guid SecondHeldId = new("0193b2c0-0000-7000-8000-000000000852");

    private static readonly IReadOnlySet<RoomFeature> NoFeatures = new HashSet<RoomFeature>();

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static AvailabilityQuery Cars(DateTimeOffset start, DateTimeOffset end) => new("Car", start, end, 2, NoFeatures);

    private static AvailabilityQuery Rooms(DateTimeOffset start, DateTimeOffset end, int attendees = 4) => new("Room", start, end, attendees, NoFeatures);

    [Fact]
    [Trait("Rule", "RES-3")]
    [Trait("Rule", "CON-6")]
    public async Task A_Member_without_the_driver_flag_finds_no_car()
    {
        var harness = Harness();

        var result = await harness.ConstrainedBookingService().SearchAvailabilityAsync(BookingPeople.Member, Cars(Tomorrow(10), Tomorrow(12)), Ct);

        Assert.True(result.IsSuccess);
        Assert.Empty(result.Value);
    }

    [Fact]
    [Trait("Rule", "RES-3")]
    [Trait("Rule", "CON-6")]
    public async Task A_driver_finds_both_cars()
    {
        var harness = Harness();

        var result = await harness.ConstrainedBookingService().SearchAvailabilityAsync(Driver, Cars(Tomorrow(10), Tomorrow(12)), Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal([CarId, SecondCarId], result.Value.Select(available => available.Resource.Id).Order());
    }

    [Fact]
    [Trait("Rule", "RES-3")]
    [Trait("Rule", "CON-7")]
    public async Task A_car_whose_next_booking_starts_inside_the_asked_slot_s_buffer_is_not_offered()
    {
        var harness = Harness(Held(HeldId, CarId, BookingPeople.OtherMemberId, Tomorrow(12, 15), Tomorrow(14)));

        var result = await harness.ConstrainedBookingService().SearchAvailabilityAsync(Driver, Cars(Tomorrow(10), Tomorrow(12)), Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal([SecondCarId], result.Value.Select(available => available.Resource.Id));
    }

    [Fact]
    [Trait("Rule", "RES-3")]
    [Trait("Rule", "CON-8")]
    public async Task A_driver_at_the_car_quota_finds_no_car()
    {
        var harness = Harness(
            Held(HeldId, CarId, DriverId, Day(26, 10), Day(26, 12)),
            Held(SecondHeldId, SecondCarId, DriverId, Day(27, 10), Day(27, 12)));

        var result = await harness.ConstrainedBookingService().SearchAvailabilityAsync(Driver, Cars(Day(30, 10), Day(30, 12)), Ct);

        Assert.True(result.IsSuccess);
        Assert.Empty(result.Value);
    }

    [Fact]
    [Trait("Rule", "RES-3")]
    [Trait("Rule", "CON-4")]
    public async Task A_Saturday_room_search_finds_nothing_because_rooms_open_Mon_to_Fri()
    {
        var harness = Harness();
        var saturday = new DateTimeOffset(2026, 11, 28, 10, 0, 0, TimeSpan.Zero);

        var result = await harness.ConstrainedBookingService().SearchAvailabilityAsync(BookingPeople.Member, Rooms(saturday, saturday.AddHours(1)), Ct);

        Assert.True(result.IsSuccess);
        Assert.Empty(result.Value);
    }

    [Fact]
    [Trait("Rule", "RES-3")]
    [Trait("Rule", "CON-1")]
    public async Task A_3_h_search_drops_the_room_whose_own_limit_is_2_h()
    {
        var harness = Harness();
        harness.Constraints.ForResource(LarchId, Set(new MaxDuration(120)));

        var result = await harness.ConstrainedBookingService().SearchAvailabilityAsync(BookingPeople.Member, Rooms(Tomorrow(10), Tomorrow(13), 2), Ct);

        Assert.True(result.IsSuccess);
        Assert.DoesNotContain(LarchId, result.Value.Select(available => available.Resource.Id));
        Assert.Contains(RowanId, result.Value.Select(available => available.Resource.Id));
    }

    [Fact]
    [Trait("Rule", "RES-3")]
    [Trait("Rule", "CON-10")]
    public async Task Each_result_carries_the_rules_of_its_own_effective_set()
    {
        var harness = Harness();
        harness.Constraints.ForResource(LarchId, Set(new MaxDuration(120)));

        var result = await harness.ConstrainedBookingService().SearchAvailabilityAsync(BookingPeople.Member, Rooms(Tomorrow(10), Tomorrow(11), 2), Ct);

        Assert.True(result.IsSuccess);
        var larch = Assert.Single(result.Value, available => available.Resource.Id == LarchId);
        var rowan = Assert.Single(result.Value, available => available.Resource.Id == RowanId);
        Assert.Equal(new RuleText("CON-1", "Max 2 h"), larch.Rules?[0]);
        Assert.Equal(new RuleText("CON-1", "Max 4 h"), rowan.Rules?[0]);
        Assert.Contains(new RuleText("CON-5", "Up to 8 people"), rowan.Rules ?? []);
    }
}
