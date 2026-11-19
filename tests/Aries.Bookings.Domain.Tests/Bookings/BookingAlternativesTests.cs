using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Domain.Resources;
using Aries.Bookings.Domain.Tests.Builders;

namespace Aries.Bookings.Domain.Tests.Bookings;

/// <summary>
/// BOOK-9 (<see cref="BookingAlternatives.Find"/>, api-contract C2.5): at most 3 nearest free slots of the same length
/// on the same resource that office day (Europe/London), nearest first, then at most 3 free resources of the same type
/// with the seats and every feature asked. Larch (6 seats, Screen and Whiteboard) is asked 10:00–11:00 tomorrow for 4
/// people and is taken.
/// </summary>
public sealed class BookingAlternativesTests
{
    private static readonly Guid LarchId = BookingBuilder.DefaultResourceId;
    private static readonly Guid RowanId = new("0193b2c0-0000-7000-8000-000000000052");
    private static readonly Guid BirchId = new("0193b2c0-0000-7000-8000-000000000053");
    private static readonly Guid CedarId = new("0193b2c0-0000-7000-8000-000000000054");
    private static readonly Guid ElmId = new("0193b2c0-0000-7000-8000-000000000055");
    private static readonly Guid FirId = new("0193b2c0-0000-7000-8000-000000000056");
    private static readonly Guid CarId = new("0193b2c0-0000-7000-8000-000000000057");
    private static readonly Guid GorseId = new("0193b2c0-0000-7000-8000-000000000058");
    private static readonly Guid HazelId = new("0193b2c0-0000-7000-8000-000000000059");
    private static readonly Guid AdminId = new("0193b2c0-0000-7000-8000-000000000042");

    private static readonly IReadOnlySet<RoomFeature> ScreenAndWhiteboard = new HashSet<RoomFeature> { RoomFeature.Screen, RoomFeature.Whiteboard };

    private static int nextBookingId = 0x100;

    private static DateTimeOffset Tomorrow(int hour, int minute = 0) => new(2026, 11, 25, hour, minute, 0, TimeSpan.Zero);

    private static Guid NextBookingId() => new($"0193b2c0-0000-7000-8000-000000000{Interlocked.Increment(ref nextBookingId):x3}");

    private static Resource Larch() => new ResourceBuilder().WithId(LarchId).WithName("Larch").WithSeats(6)
        .WithFeatures(RoomFeature.Screen, RoomFeature.Whiteboard).Build();

    private static Resource Room(Guid id, string name, int seats, params RoomFeature[] features) =>
        new ResourceBuilder().WithId(id).WithName(name).WithSeats(seats).WithFeatures(features).Build();

    private static Booking On(Guid resourceId, DateTimeOffset start, DateTimeOffset end) =>
        new BookingBuilder().WithId(NextBookingId()).OnResource(resourceId).From(start, end).Build();

    private static IReadOnlyList<Alternative> Find(
        DateTimeOffset start,
        DateTimeOffset end,
        IReadOnlyList<Booking> bookings,
        IReadOnlyList<Resource>? candidates = null,
        Guid? ignoreBookingId = null) =>
        BookingAlternatives.Find(Larch(), start, end, 4, ScreenAndWhiteboard, candidates ?? [Larch()], bookings, ignoreBookingId, TestClock.Now);

    private static List<Alternative> SameResource(IReadOnlyList<Alternative> alternatives) =>
        [.. alternatives.Where(alternative => alternative.Kind == AlternativeKind.SameResourceOtherTime)];

    private static List<Alternative> OtherResources(IReadOnlyList<Alternative> alternatives) =>
        [.. alternatives.Where(alternative => alternative.Kind == AlternativeKind.OtherResourceSameTime)];

    [Fact]
    [Trait("Rule", "BOOK-9")]
    public void The_nearest_free_hours_either_side_09_00_and_11_00_come_first_on_the_same_resource()
    {
        var alternatives = Find(Tomorrow(10), Tomorrow(11), [On(LarchId, Tomorrow(10), Tomorrow(11))]);

        var sameResource = SameResource(alternatives);
        Assert.True(sameResource.Count >= 2, $"Expected at least the two nearest free hours, got {sameResource.Count}.");
        Assert.Equal(
            [Tomorrow(9), Tomorrow(11)],
            sameResource.Take(2).Select(alternative => alternative.Start).Order());
    }

    [Fact]
    [Trait("Rule", "BOOK-9")]
    public void Same_resource_offers_are_on_Larch_the_same_length_on_the_grid_and_at_most_three()
    {
        var alternatives = Find(Tomorrow(10), Tomorrow(11), [On(LarchId, Tomorrow(10), Tomorrow(11))]);

        var sameResource = SameResource(alternatives);
        Assert.InRange(sameResource.Count, 1, BookingAlternatives.MaxPerKind);
        Assert.All(sameResource, alternative =>
        {
            Assert.Equal(LarchId, alternative.ResourceId);
            Assert.Equal("Larch", alternative.ResourceName);
            Assert.Equal(6, alternative.Seats);
            Assert.Equal(TimeSpan.FromHours(1), alternative.End - alternative.Start);
            Assert.Equal(0, alternative.Start.Minute % 15);
            Assert.Equal(0, alternative.Start.Second);
        });
    }

    [Fact]
    [Trait("Rule", "BOOK-9")]
    public void Same_resource_offers_are_nearest_first()
    {
        var alternatives = Find(Tomorrow(10), Tomorrow(11), [On(LarchId, Tomorrow(10), Tomorrow(11)), On(LarchId, Tomorrow(11), Tomorrow(13))]);

        var distances = SameResource(alternatives).Select(alternative => (alternative.Start - Tomorrow(10)).Duration()).ToList();
        Assert.NotEmpty(distances);
        Assert.Equal(distances.Order(), distances);
        Assert.Equal(Tomorrow(9), SameResource(alternatives)[0].Start);
    }

    [Fact]
    [Trait("Rule", "BOOK-9")]
    [Trait("Rule", "BOOK-1")]
    public void No_same_resource_offer_overlaps_an_active_booking_on_it()
    {
        Booking[] taken = [On(LarchId, Tomorrow(9), Tomorrow(10)), On(LarchId, Tomorrow(10), Tomorrow(11)), On(LarchId, Tomorrow(12), Tomorrow(13))];

        var sameResource = SameResource(Find(Tomorrow(10), Tomorrow(11), taken));

        Assert.NotEmpty(sameResource);
        Assert.All(sameResource, alternative => Assert.All(taken, booking => Assert.True(
            alternative.End <= booking.Start || alternative.Start >= booking.OccupiedUntil,
            $"{alternative.Start:HH:mm}–{alternative.End:HH:mm} overlaps {booking.Start:HH:mm}–{booking.End:HH:mm}.")));
    }

    [Fact]
    [Trait("Rule", "BOOK-9")]
    [Trait("Rule", "BOOK-1")]
    public void A_slot_held_only_by_a_cancelled_booking_is_offered()
    {
        var cancelled = new BookingBuilder().WithId(NextBookingId()).OnResource(LarchId).From(Tomorrow(11), Tomorrow(12))
            .Cancelled(BookingBuilder.OwnerId, TestClock.Now, null).Build();

        var sameResource = SameResource(Find(Tomorrow(10), Tomorrow(11), [On(LarchId, Tomorrow(10), Tomorrow(11)), cancelled]));

        Assert.Contains(sameResource, alternative => alternative.Start == Tomorrow(11) && alternative.End == Tomorrow(12));
    }

    [Fact]
    [Trait("Rule", "BOOK-9")]
    [Trait("Rule", "BOOK-2")]
    public void No_same_resource_offer_starts_before_now()
    {
        var today = TestClock.Now;

        var sameResource = SameResource(Find(today, today.AddHours(1), [On(LarchId, today, today.AddHours(1))]));

        Assert.NotEmpty(sameResource);
        Assert.All(sameResource, alternative => Assert.True(alternative.Start >= TestClock.Now, $"{alternative.Start:HH:mm} is before now (09:00)."));
        Assert.Equal(today.AddHours(1), sameResource[0].Start);
    }

    [Fact]
    [Trait("Rule", "BOOK-9")]
    public void Same_resource_offers_stay_on_the_asked_office_day_and_never_cross_midnight()
    {
        var lastHour = new DateTimeOffset(2026, 11, 25, 23, 0, 0, TimeSpan.Zero);
        var midnight = new DateTimeOffset(2026, 11, 26, 0, 0, 0, TimeSpan.Zero);

        var sameResource = SameResource(Find(lastHour, midnight, [On(LarchId, lastHour, midnight)]));

        Assert.NotEmpty(sameResource);
        Assert.All(sameResource, alternative =>
        {
            Assert.True(alternative.Start >= new DateTimeOffset(2026, 11, 25, 0, 0, 0, TimeSpan.Zero), $"{alternative.Start:O} is before 25 Nov.");
            Assert.True(alternative.End <= midnight, $"{alternative.End:O} is after 25 Nov.");
        });
    }

    [Fact]
    [Trait("Rule", "BOOK-9")]
    public void On_a_BST_day_the_office_day_is_read_in_London_time()
    {
        var asked = new DateTimeOffset(2027, 6, 16, 0, 0, 0, TimeSpan.Zero);
        var londonMidnight = new DateTimeOffset(2027, 6, 15, 23, 0, 0, TimeSpan.Zero);

        var sameResource = SameResource(Find(asked, asked.AddHours(1), [On(LarchId, asked, asked.AddHours(1))]));

        Assert.Contains(sameResource, alternative => alternative.Start == londonMidnight && alternative.End == asked);
        Assert.All(sameResource, alternative =>
        {
            Assert.True(alternative.Start >= londonMidnight, $"{alternative.Start:O} is on 15 June in London.");
            Assert.True(alternative.End <= londonMidnight.AddDays(1), $"{alternative.End:O} is on 17 June in London.");
        });
    }

    [Fact]
    [Trait("Rule", "BOOK-9")]
    [Trait("Rule", "BOOK-5")]
    public void The_booking_being_changed_does_not_block_its_own_alternatives()
    {
        var mine = On(LarchId, Tomorrow(13), Tomorrow(14));
        var theirs = On(LarchId, Tomorrow(14), Tomorrow(15));

        var sameResource = SameResource(Find(Tomorrow(14), Tomorrow(15), [mine, theirs], ignoreBookingId: mine.Id));

        Assert.Contains(sameResource, alternative => alternative.Start == Tomorrow(13) && alternative.End == Tomorrow(14));
    }

    [Fact]
    [Trait("Rule", "BOOK-9")]
    [Trait("Rule", "RES-3")]
    public void Other_rooms_offered_are_free_active_rooms_with_the_seats_and_every_feature_asked()
    {
        Resource[] candidates =
        [
            Larch(),
            Room(RowanId, "Rowan", 8, RoomFeature.Screen, RoomFeature.Whiteboard),
            Room(BirchId, "Birch", 2, RoomFeature.Screen, RoomFeature.Whiteboard),
            Room(CedarId, "Cedar", 8, RoomFeature.Screen),
            new ResourceBuilder().WithId(ElmId).WithName("Elm").WithSeats(8).WithFeatures(RoomFeature.Screen, RoomFeature.Whiteboard)
                .Retired(new DateTimeOffset(2026, 11, 2, 12, 0, 0, TimeSpan.Zero)).Build(),
            Room(FirId, "Fir", 8, RoomFeature.Screen, RoomFeature.Whiteboard),
            new ResourceBuilder().WithId(CarId).WithName("Test Hatch").AsCar("TE26 HAT").Build(),
            Room(GorseId, "Gorse", 10, RoomFeature.Screen, RoomFeature.Whiteboard, RoomFeature.VideoConference),
            Room(HazelId, "Hazel", 6, RoomFeature.Screen, RoomFeature.Whiteboard),
        ];
        Booking[] bookings =
        [
            On(LarchId, Tomorrow(10), Tomorrow(11)),
            On(FirId, Tomorrow(10, 30), Tomorrow(11, 30)),
            new BookingBuilder().WithId(NextBookingId()).OnResource(GorseId).From(Tomorrow(10), Tomorrow(11))
                .Cancelled(BookingBuilder.OwnerId, TestClock.Now, null).Build(),
            new BookingBuilder().WithId(NextBookingId()).OnResource(HazelId).From(Tomorrow(8), Tomorrow(18)).AsBlock(AdminId, "Refit: new screen").Build(),
        ];

        var others = OtherResources(Find(Tomorrow(10), Tomorrow(11), bookings, candidates));

        Assert.Equal(new[] { RowanId, GorseId }.Order(), others.Select(alternative => alternative.ResourceId).Order());
        Assert.All(others, alternative =>
        {
            Assert.Equal(Tomorrow(10), alternative.Start);
            Assert.Equal(Tomorrow(11), alternative.End);
        });
        var rowan = Assert.Single(others, alternative => alternative.ResourceId == RowanId);
        Assert.Equal("Rowan", rowan.ResourceName);
        Assert.Equal(8, rowan.Seats);
    }

    [Fact]
    [Trait("Rule", "BOOK-9")]
    public void At_most_three_other_rooms_are_offered()
    {
        Resource[] candidates =
        [
            Larch(),
            Room(RowanId, "Rowan", 8, RoomFeature.Screen, RoomFeature.Whiteboard),
            Room(FirId, "Fir", 8, RoomFeature.Screen, RoomFeature.Whiteboard),
            Room(GorseId, "Gorse", 10, RoomFeature.Screen, RoomFeature.Whiteboard),
            Room(HazelId, "Hazel", 6, RoomFeature.Screen, RoomFeature.Whiteboard),
        ];

        var others = OtherResources(Find(Tomorrow(10), Tomorrow(11), [On(LarchId, Tomorrow(10), Tomorrow(11))], candidates));

        Assert.Equal(BookingAlternatives.MaxPerKind, others.Count);
        Assert.DoesNotContain(others, alternative => alternative.ResourceId == LarchId);
    }

    [Fact]
    [Trait("Rule", "BOOK-9")]
    public void Same_resource_offers_come_before_other_rooms()
    {
        Resource[] candidates = [Larch(), Room(RowanId, "Rowan", 8, RoomFeature.Screen, RoomFeature.Whiteboard)];

        var alternatives = Find(Tomorrow(10), Tomorrow(11), [On(LarchId, Tomorrow(10), Tomorrow(11))], candidates);

        var kinds = alternatives.Select(alternative => alternative.Kind).ToList();
        Assert.Contains(AlternativeKind.SameResourceOtherTime, kinds);
        Assert.Contains(AlternativeKind.OtherResourceSameTime, kinds);
        Assert.True(
            kinds.LastIndexOf(AlternativeKind.SameResourceOtherTime) < kinds.IndexOf(AlternativeKind.OtherResourceSameTime),
            "The nearest slots on the same resource come first, then the other resources (api-contract C2.5).");
    }
}
