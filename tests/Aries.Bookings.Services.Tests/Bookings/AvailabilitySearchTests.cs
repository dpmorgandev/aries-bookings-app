using Aries.Bookings.Domain.Resources;
using Aries.Bookings.Services.Tests.Builders;
using Aries.Bookings.Services.Tests.Support;
using static Aries.Bookings.Services.Tests.Bookings.BookingWorld;

namespace Aries.Bookings.Services.Tests.Bookings;

/// <summary>
/// <c>GET /api/availability</c>'s use case (RES-3, api-contract C8.4): only resources of the type that are free for
/// <c>[start, end)</c> and allowed (not retired, seats for the attendees, every feature asked), by seats ascending.
/// </summary>
public sealed class AvailabilitySearchTests
{
    private static readonly Guid CedarId = new("0193b2c0-0000-7000-8000-000000000206");
    private static readonly Guid DamsonId = new("0193b2c0-0000-7000-8000-000000000207");
    private static readonly Guid HollyId = new("0193b2c0-0000-7000-8000-000000000208");
    private static readonly Guid IvyId = new("0193b2c0-0000-7000-8000-000000000209");
    private static readonly Guid AlderId = new("0193b2c0-0000-7000-8000-000000000210");

    private static readonly IReadOnlySet<RoomFeature> ScreenAndWhiteboard = new HashSet<RoomFeature> { RoomFeature.Screen, RoomFeature.Whiteboard };

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Resource Room(Guid id, string name, int seats, params RoomFeature[] features) =>
        new ResourceBuilder().WithId(id).WithName(name).WithSeats(seats).WithFeatures(features).Build();

    /// <summary>
    /// Larch (6) is booked 10–11; Rowan (8) is free; Birch (2) is too small; Elm is retired; Cedar (10) is blocked;
    /// Damson (12) has a cancelled booking 10–11; Holly (4) is booked 09–10 (touching); Ivy (6) is booked 10:30–11:30;
    /// Alder (5) has no whiteboard; the car is another type.
    /// </summary>
    private static ServiceHarness Harness()
    {
        Resource[] resources =
        [
            .. All(),
            Room(CedarId, "Cedar", 10, RoomFeature.Screen, RoomFeature.Whiteboard),
            Room(DamsonId, "Damson", 12, RoomFeature.Screen, RoomFeature.Whiteboard, RoomFeature.VideoConference),
            Room(HollyId, "Holly", 4, RoomFeature.Screen, RoomFeature.Whiteboard),
            Room(IvyId, "Ivy", 6, RoomFeature.Screen, RoomFeature.Whiteboard),
            Room(AlderId, "Alder", 5, RoomFeature.Screen),
        ];
        return ServiceHarness.ForBookings(
            resources,
            ExistingOnLarch(),
            new BookingBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000821")).OnResource(CedarId)
                .From(Tomorrow(8), Tomorrow(18)).AsBlock(ServiceHarness.AdminId, "Refit: new screen").Build(),
            new BookingBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000822")).OnResource(DamsonId)
                .From(Tomorrow(10), Tomorrow(11)).For(BookingPeople.OtherMemberId)
                .Cancelled(BookingPeople.OtherMemberId, TestClock.Now.AddHours(-1), null).Build(),
            new BookingBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000823")).OnResource(HollyId)
                .From(Tomorrow(9), Tomorrow(10)).For(BookingPeople.OtherMemberId).Build(),
            new BookingBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000824")).OnResource(IvyId)
                .From(Tomorrow(10, 30), Tomorrow(11, 30)).For(BookingPeople.OtherMemberId).Build());
    }

    private static async Task<IReadOnlyList<AvailableResource>> SearchAsync(ServiceHarness harness, string type = "Room", int attendees = 3)
    {
        var result = await harness.BookingService().SearchAvailabilityAsync(
            BookingPeople.Member, new AvailabilityQuery(type, Tomorrow(10), Tomorrow(11), attendees, type == "Room" ? ScreenAndWhiteboard : new HashSet<RoomFeature>()), Ct);
        Assert.True(result.IsSuccess);
        return result.Value;
    }

    [Fact]
    [Trait("Rule", "RES-3")]
    public async Task Only_free_allowed_rooms_with_the_seats_and_features_asked_are_listed()
    {
        var found = await SearchAsync(Harness());

        Assert.Equal(["Damson", "Holly", "Rowan"], found.Select(result => result.Resource.Name).Order(StringComparer.Ordinal));
    }

    [Fact]
    [Trait("Rule", "RES-3")]
    public async Task Results_are_sorted_by_seats_ascending()
    {
        var found = await SearchAsync(Harness());

        Assert.Equal([4, 8, 12], found.Select(result => result.Resource.Seats ?? 0));
    }

    [Fact]
    [Trait("Rule", "RES-3")]
    [Trait("Rule", "BOOK-1")]
    public async Task A_room_booked_in_or_across_the_slot_is_not_listed()
    {
        var names = (await SearchAsync(Harness())).Select(result => result.Resource.Name).ToList();

        Assert.DoesNotContain("Larch", names);
        Assert.DoesNotContain("Ivy", names);
    }

    [Fact]
    [Trait("Rule", "RES-3")]
    [Trait("Rule", "RES-5")]
    public async Task A_blocked_room_is_not_listed()
    {
        Assert.DoesNotContain("Cedar", (await SearchAsync(Harness())).Select(result => result.Resource.Name));
    }

    [Fact]
    [Trait("Rule", "RES-3")]
    [Trait("Rule", "RES-2")]
    public async Task A_retired_room_is_not_listed()
    {
        Assert.DoesNotContain("Elm", (await SearchAsync(Harness())).Select(result => result.Resource.Name));
    }

    [Fact]
    [Trait("Rule", "RES-3")]
    public async Task A_room_too_small_for_the_attendees_or_missing_a_feature_is_not_listed()
    {
        var names = (await SearchAsync(Harness())).Select(result => result.Resource.Name).ToList();

        Assert.DoesNotContain("Birch", names);
        Assert.DoesNotContain("Alder", names);
    }

    [Fact]
    [Trait("Rule", "RES-3")]
    [Trait("Rule", "BOOK-4")]
    public async Task A_room_whose_only_booking_in_the_slot_is_cancelled_is_listed()
    {
        Assert.Contains("Damson", (await SearchAsync(Harness())).Select(result => result.Resource.Name));
    }

    [Fact]
    [Trait("Rule", "RES-3")]
    [Trait("Rule", "BOOK-1")]
    public async Task A_room_booked_until_the_slot_starts_is_listed_because_intervals_are_half_open()
    {
        Assert.Contains("Holly", (await SearchAsync(Harness())).Select(result => result.Resource.Name));
    }

    [Fact]
    [Trait("Rule", "RES-3")]
    public async Task A_search_for_cars_lists_cars_only()
    {
        var found = await SearchAsync(Harness(), type: "Car", attendees: 2);

        Assert.Equal(CarId, Assert.Single(found).Resource.Id);
    }

    [Fact]
    [Trait("Rule", "RES-3")]
    public async Task A_search_writes_nothing()
    {
        var harness = Harness();

        await SearchAsync(harness);

        Assert.Equal(0, harness.UnitOfWork.SaveCount);
        Assert.Empty(harness.AuditLog.Committed);
    }
}
