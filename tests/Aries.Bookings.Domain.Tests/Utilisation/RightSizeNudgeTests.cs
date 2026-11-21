using Aries.Bookings.Domain.Resources;
using Aries.Bookings.Domain.Tests.Builders;
using Aries.Bookings.Domain.Utilisation;

namespace Aries.Bookings.Domain.Tests.Utilisation;

/// <summary>
/// UTIL-4's right-size nudge (data-model C9 step 5, api-contract C8.4): when a booking leaves most seats empty, the free
/// resource of the same type with the fewest seats that still seats everyone and has every feature asked. The edge is
/// decided: C8.4 and C9 step 5 agree on "attendees ÷ seats &lt; 0.5", so exactly half gets no nudge. 5 in 12 is just
/// inside, 6 in 12 (and 2 in 4) sits on the edge and 7 in 12 is just outside; all three are pinned here.
/// </summary>
public sealed class RightSizeNudgeTests
{
    private static readonly IReadOnlySet<RoomFeature> NoFeatures = new HashSet<RoomFeature>();

    private static readonly Resource Board = Room(1, "Board Test", 12, RoomFeature.Screen, RoomFeature.VideoConference, RoomFeature.Whiteboard);
    private static readonly Resource Pod = Room(2, "Pod Test", 2);
    private static readonly Resource Hampstead = Room(3, "Hampstead Test", 4, RoomFeature.Screen);
    private static readonly Resource Kew = Room(4, "Kew Test", 6, RoomFeature.Screen, RoomFeature.Whiteboard);
    private static readonly Resource Thames = Room(5, "Thames Test", 8, RoomFeature.Screen, RoomFeature.VideoConference);

    private static Resource Room(int n, string name, int seats, params RoomFeature[] features) =>
        new ResourceBuilder().WithId(new Guid($"0193b2c9-0000-7000-8000-{n:x12}")).WithName(name).WithSeats(seats).WithFeatures(features).Build();

    /// <summary>The free, allowed rooms of the slot, the asked one among them, in no particular order.</summary>
    private static IReadOnlyList<Resource> Free() => [Thames, Board, Kew, Pod, Hampstead];

    [Fact]
    [Trait("Rule", "UTIL-4")]
    public void Two_people_in_the_12_seat_room_are_offered_the_2_seat_pod()
    {
        var offered = UtilisationCalculator.SmallerAlternative(Board, 2, NoFeatures, Free());

        Assert.Equal(Pod.Id, offered?.Id);
    }

    [Fact]
    [Trait("Rule", "UTIL-4")]
    public void Three_people_are_offered_the_4_seat_room_because_the_pod_seats_only_2()
    {
        var offered = UtilisationCalculator.SmallerAlternative(Board, 3, NoFeatures, Free());

        Assert.Equal(Hampstead.Id, offered?.Id);
    }

    [Fact]
    [Trait("Rule", "UTIL-4")]
    public void Asking_for_a_whiteboard_skips_the_smaller_rooms_without_one()
    {
        var offered = UtilisationCalculator.SmallerAlternative(Board, 3, new HashSet<RoomFeature> { RoomFeature.Whiteboard }, Free());

        Assert.Equal(Kew.Id, offered?.Id);
    }

    [Fact]
    [Trait("Rule", "UTIL-4")]
    public void A_free_resource_of_another_type_is_never_offered()
    {
        var van = new ResourceBuilder().WithId(new Guid("0193b2c9-0000-7000-8000-000000000009")).WithName("Test Van").AsCar("TE26 VAN").WithSeats(3).Build();

        var offered = UtilisationCalculator.SmallerAlternative(Board, 3, NoFeatures, [.. Free(), van]);

        Assert.Equal(Hampstead.Id, offered?.Id);
    }

    [Fact]
    [Trait("Rule", "UTIL-4")]
    public void Five_people_in_12_seats_leave_most_seats_empty_and_are_offered_the_6_seat_room()
    {
        var offered = UtilisationCalculator.SmallerAlternative(Board, 5, NoFeatures, Free());

        Assert.Equal(Kew.Id, offered?.Id);
    }

    [Fact]
    [Trait("Rule", "UTIL-4")]
    public void Seven_people_in_12_seats_fill_most_seats_and_get_no_nudge()
    {
        var offered = UtilisationCalculator.SmallerAlternative(Board, 7, NoFeatures, Free());

        Assert.Null(offered);
    }

    [Fact]
    [Trait("Rule", "UTIL-4")]
    public void F6_7_1_Six_people_in_12_seats_fill_exactly_half_and_get_no_nudge()
    {
        var offered = UtilisationCalculator.SmallerAlternative(Board, 6, NoFeatures, Free());

        Assert.Null(offered);
    }

    [Fact]
    [Trait("Rule", "UTIL-4")]
    public void F6_7_2_Two_people_in_the_4_seat_room_fill_exactly_half_and_are_not_offered_the_2_seat_pod()
    {
        var offered = UtilisationCalculator.SmallerAlternative(Hampstead, 2, NoFeatures, [Hampstead, Pod]);

        Assert.Null(offered);
    }

    [Fact]
    [Trait("Rule", "UTIL-4")]
    public void No_nudge_when_no_smaller_free_room_is_left()
    {
        var offered = UtilisationCalculator.SmallerAlternative(Hampstead, 1, NoFeatures, [Hampstead, Kew, Thames]);

        Assert.Null(offered);
    }

    [Fact]
    [Trait("Rule", "UTIL-4")]
    public void A_free_room_with_as_many_seats_is_not_smaller()
    {
        var twin = Room(6, "Board Twin Test", 12);

        var offered = UtilisationCalculator.SmallerAlternative(Board, 2, NoFeatures, [Board, twin]);

        Assert.Null(offered);
    }
}
