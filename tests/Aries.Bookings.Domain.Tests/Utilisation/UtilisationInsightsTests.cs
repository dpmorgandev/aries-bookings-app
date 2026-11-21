using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Domain.Constraints;
using Aries.Bookings.Domain.Resources;
using Aries.Bookings.Domain.Tests.Builders;
using Aries.Bookings.Domain.Utilisation;

namespace Aries.Bookings.Domain.Tests.Utilisation;

/// <summary>
/// UTIL-3 and UTIL-4's half-empty list (data-model C9 step 6, api-contract C8.7): most and least used ranked by UTIL-1,
/// up to 5 each; a resource with no available hours ranks in neither; half empty = utilisation ≥ 0.5 and seat
/// utilisation &lt; 0.5, each edge tested; peak hours = booked hours by London weekday × hour, buffers and cancelled
/// bookings left out. The ranking week is Mon 30 Nov to Sun 6 Dec 2026 (GMT), each room open Mon–Fri 08:00–19:00 (55 h).
/// </summary>
public sealed class UtilisationInsightsTests
{
    private static readonly DateTimeOffset WeekStart = new(2026, 11, 30, 0, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset WeekEnd = new(2026, 12, 7, 0, 0, 0, TimeSpan.Zero);

    private static int sequence;

    private static Guid NextId(string prefix) => new($"{prefix}-0000-7000-8000-{Interlocked.Increment(ref sequence):x12}");

    private static DateTimeOffset Day(int day, int hour, int minute = 0) =>
        day >= 30 ? new(2026, 11, day, hour, minute, 0, TimeSpan.Zero) : new(2026, 12, day, hour, minute, 0, TimeSpan.Zero);

    private static DateTimeOffset Utc(int year, int month, int day, int hour, int minute = 0) => new(year, month, day, hour, minute, 0, TimeSpan.Zero);

    private static Resource Room(string name, int seats) => new ResourceBuilder().WithId(NextId("0193b2c7")).WithName(name).WithSeats(seats).Build();

    private static Booking Booked(Resource resource, DateTimeOffset start, DateTimeOffset end, int attendees) =>
        new BookingBuilder().WithId(NextId("0193b2c8")).OnResource(resource.Id).From(start, end)
            .WithAttendees(attendees).WithSeatsAtBooking(resource.Seats!.Value).Build();

    /// <summary>The room booked 08:00 to <paramref name="endHour"/>:<paramref name="endMinute"/> on each of these days of the week.</summary>
    private static ResourceUsage Used(string name, int seats, int attendees, int[] days, int endHour, int endMinute = 0)
    {
        var room = Room(name, seats);
        return new ResourceUsage(
            room, ConstraintSets.OfficeHours(), [.. days.Select(day => Booked(room, Day(day, 8), Day(day, endHour, endMinute), attendees))]);
    }

    /// <summary>
    /// Pod A 44 h (0.8, full), Pod B 33 h (0.6, seats exactly half), Board 27.5 h (0.5 exactly, 3 in 12), Thames 22 h
    /// (0.4, 2 in 8), Kew 11 h (0.2), Hampstead 5.5 h (0.1), and Closed with no open day (no available hours).
    /// </summary>
    private static IReadOnlyList<ResourceUsage> Week()
    {
        var thames = Room("Thames Test", 8);
        var closed = Room("Closed Test", 6);
        return
        [
            Used("Pod A Test", 2, 2, [30, 1, 2, 3], 19),
            Used("Pod B Test", 2, 1, [30, 1, 2], 19),
            Used("Board Test", 12, 3, [30, 1, 2, 3, 4], 13, 30),
            new ResourceUsage(
                thames,
                ConstraintSets.OfficeHours(),
                [
                    Booked(thames, Day(30, 8), Day(30, 12), 2),
                    Booked(thames, Day(1, 8), Day(1, 12), 2),
                    Booked(thames, Day(2, 8), Day(2, 12), 2),
                    Booked(thames, Day(3, 8), Day(3, 12), 2),
                    Booked(thames, Day(4, 8), Day(4, 14), 2),
                ]),
            Used("Kew Test", 6, 6, [30], 19),
            Used("Hampstead Test", 4, 3, [30], 13, 30),
            new ResourceUsage(closed, new AvailabilityWindow(new HashSet<DayOfWeek>(), new TimeOnly(8, 0), new TimeOnly(19, 0)), []),
        ];
    }

    private static UtilisationInsights WeekInsights() => UtilisationCalculator.Insights(Week(), WeekStart, WeekEnd);

    [Fact]
    [Trait("Rule", "UTIL-3")]
    public void Most_used_lists_five_resources_by_utilisation_highest_first()
    {
        var insights = WeekInsights();

        Assert.Equal(
            ["Pod A Test", "Pod B Test", "Board Test", "Thames Test", "Kew Test"],
            insights.MostUsed.Select(report => report.Resource.Name));
        Assert.Equal(0.8, insights.MostUsed[0].Utilisation!.Value, 3);
        Assert.Equal(44.0, insights.MostUsed[0].BookedHours);
    }

    [Fact]
    [Trait("Rule", "UTIL-3")]
    public void Least_used_lists_five_resources_by_utilisation_lowest_first()
    {
        var insights = WeekInsights();

        Assert.Equal(
            ["Hampstead Test", "Kew Test", "Thames Test", "Board Test", "Pod B Test"],
            insights.LeastUsed.Select(report => report.Resource.Name));
        Assert.Equal(0.1, insights.LeastUsed[0].Utilisation!.Value, 3);
    }

    [Fact]
    [Trait("Rule", "UTIL-3")]
    public void A_resource_with_no_available_hours_is_in_neither_ranking()
    {
        var insights = WeekInsights();

        Assert.DoesNotContain(insights.MostUsed, report => report.Resource.Name == "Closed Test");
        Assert.DoesNotContain(insights.LeastUsed, report => report.Resource.Name == "Closed Test");
    }

    [Fact]
    [Trait("Rule", "UTIL-4")]
    [Trait("Rule", "UTIL-3")]
    public void Half_empty_holds_a_room_exactly_half_booked_with_a_quarter_of_its_seats_used()
    {
        var insights = WeekInsights();

        var board = Assert.Single(insights.HalfEmpty);
        Assert.Equal("Board Test", board.Resource.Name);
        Assert.Equal(0.5, board.Utilisation!.Value, 3);
        Assert.Equal(0.25, board.SeatUtilisation!.Value, 3);
    }

    [Fact]
    [Trait("Rule", "UTIL-4")]
    public void A_room_with_exactly_half_its_seats_used_is_not_half_empty()
    {
        var insights = WeekInsights();

        Assert.DoesNotContain(insights.HalfEmpty, report => report.Resource.Name == "Pod B Test");
    }

    [Fact]
    [Trait("Rule", "UTIL-4")]
    public void A_room_under_half_booked_is_not_half_empty_however_empty_its_seats()
    {
        var insights = WeekInsights();

        Assert.DoesNotContain(insights.HalfEmpty, report => report.Resource.Name == "Thames Test");
    }

    [Fact]
    [Trait("Rule", "UTIL-3")]
    public void Peak_hours_bucket_booked_hours_by_London_weekday_and_hour_in_BST()
    {
        // Mon 7 Jun 2027 (BST): 09:30Z–11:00Z is 10:30–12:00 London; Tue 8 Jun 09:00Z–10:00Z is 10:00–11:00 London.
        var room = Room("Larch Peak", 6);
        var cancelled = new BookingBuilder().WithId(NextId("0193b2c8")).OnResource(room.Id)
            .From(Utc(2027, 6, 7, 12), Utc(2027, 6, 7, 13)).Cancelled(BookingBuilder.OwnerId, Utc(2027, 6, 1, 9), "Meeting moved online").Build();
        var usage = new ResourceUsage(
            room,
            ConstraintSets.OfficeHours(),
            [Booked(room, Utc(2027, 6, 7, 9, 30), Utc(2027, 6, 7, 11), 4), Booked(room, Utc(2027, 6, 8, 9), Utc(2027, 6, 8, 10), 4), cancelled]);

        var insights = UtilisationCalculator.Insights([usage], Utc(2027, 6, 6, 23), Utc(2027, 6, 13, 23));

        Assert.Equal(
            [(DayOfWeek.Monday, 10, 0.5), (DayOfWeek.Monday, 11, 1.0), (DayOfWeek.Tuesday, 10, 1.0)],
            insights.PeakHours.Where(peak => peak.BookedHours > 0).Select(peak => (peak.Day, peak.Hour, peak.BookedHours)).Order());
    }

    [Fact]
    [Trait("Rule", "UTIL-3")]
    public void Peak_hours_add_up_the_same_hour_across_weeks_and_resources()
    {
        // Mondays 7 and 14 Jun 2027, 10:00–11:00 London (09:00Z), on two rooms the first week and one the second.
        var larch = Room("Larch Peak", 6);
        var rowan = Room("Rowan Peak", 8);
        IReadOnlyList<ResourceUsage> usages =
        [
            new(larch, ConstraintSets.OfficeHours(),
                [Booked(larch, Utc(2027, 6, 7, 9), Utc(2027, 6, 7, 10), 2), Booked(larch, Utc(2027, 6, 14, 9), Utc(2027, 6, 14, 10), 2)]),
            new(rowan, ConstraintSets.OfficeHours(), [Booked(rowan, Utc(2027, 6, 7, 9), Utc(2027, 6, 7, 10), 2)]),
        ];

        var insights = UtilisationCalculator.Insights(usages, Utc(2027, 6, 6, 23), Utc(2027, 6, 20, 23));

        var monday10 = Assert.Single(insights.PeakHours, peak => peak.Day == DayOfWeek.Monday && peak.Hour == 10);
        Assert.Equal(3.0, monday10.BookedHours);
    }

    [Fact]
    [Trait("Rule", "UTIL-3")]
    [Trait("Rule", "CON-7")]
    public void Peak_hours_leave_out_a_cars_turnaround_buffer()
    {
        // Mon 7 Jun 2027, 10:00–11:00 London with a 30 min buffer: nothing falls in the 11:00 bucket.
        var car = new ResourceBuilder().WithId(NextId("0193b2c7")).WithName("Test Peak Car").AsCar("TE27 PKC").WithSeats(5).Build();
        var trip = new BookingBuilder().WithId(NextId("0193b2c8")).OnResource(car.Id).From(Utc(2027, 6, 7, 9), Utc(2027, 6, 7, 10))
            .WithBuffer(30).WithAttendees(2).WithSeatsAtBooking(5).Build();

        var insights = UtilisationCalculator.Insights([new ResourceUsage(car, null, [trip])], Utc(2027, 6, 6, 23), Utc(2027, 6, 13, 23));

        Assert.Equal(
            [(DayOfWeek.Monday, 10, 1.0)],
            insights.PeakHours.Where(peak => peak.BookedHours > 0).Select(peak => (peak.Day, peak.Hour, peak.BookedHours)));
    }
}
