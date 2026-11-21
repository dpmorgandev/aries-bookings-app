using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Domain.Constraints;
using Aries.Bookings.Domain.Resources;
using Aries.Bookings.Domain.Tests.Builders;
using Aries.Bookings.Domain.Utilisation;

namespace Aries.Bookings.Domain.Tests.Utilisation;

/// <summary>
/// UTIL-1 and UTIL-4's seat ratio at their boundaries (data-model C9 steps 1-5, testing C4): open time read per London
/// date (23 h and 25 h days, BST), blocks off the available hours, only <c>Confirmed</c> bookings counted, buffers left
/// out, bookings clipped at <c>from</c> and <c>to</c>, no CON-4 meaning the whole period, and A = 0 giving null. Every
/// derived value is a literal. The default week is Mon 30 Nov to Sun 6 Dec 2026, GMT (UTC = London).
/// </summary>
public sealed class UtilisationCalculatorTests
{
    private static readonly Guid RoomId = new("0193b2c0-0000-7000-8000-000000000651");
    private static readonly Guid CarId = new("0193b2c0-0000-7000-8000-000000000652");
    private static readonly Guid AdminId = new("0193b2c0-0000-7000-8000-000000000653");

    /// <summary>Monday 30 Nov 2026 00:00 London (GMT).</summary>
    private static readonly DateTimeOffset WeekStart = new(2026, 11, 30, 0, 0, 0, TimeSpan.Zero);

    /// <summary>Monday 7 Dec 2026 00:00 London: the end of the default week.</summary>
    private static readonly DateTimeOffset WeekEnd = new(2026, 12, 7, 0, 0, 0, TimeSpan.Zero);

    private static int sequence;

    private static Resource Room(int seats = 12) => new ResourceBuilder().WithId(RoomId).WithName("Larch Hall").WithSeats(seats).Build();

    private static Resource Car() => new ResourceBuilder().WithId(CarId).WithName("Test Pool Car").AsCar("TE26 UTL").WithSeats(5).Build();

    /// <summary>A day of the default week (30 = Monday … 6 Dec = Sunday) at a UTC hour, which is London's in GMT.</summary>
    private static DateTimeOffset Day(int day, int hour, int minute = 0) =>
        day >= 30 ? new(2026, 11, day, hour, minute, 0, TimeSpan.Zero) : new(2026, 12, day, hour, minute, 0, TimeSpan.Zero);

    private static DateTimeOffset Utc(int year, int month, int day, int hour, int minute = 0) => new(year, month, day, hour, minute, 0, TimeSpan.Zero);

    private static BookingBuilder Row(Guid resourceId, DateTimeOffset start, DateTimeOffset end) =>
        new BookingBuilder().WithId(new Guid($"0193b2c6-0000-7000-8000-{Interlocked.Increment(ref sequence):x12}")).OnResource(resourceId).From(start, end);

    private static Booking Confirmed(Guid resourceId, DateTimeOffset start, DateTimeOffset end) => Row(resourceId, start, end).Build();

    private static Booking Block(Guid resourceId, DateTimeOffset start, DateTimeOffset end) =>
        Row(resourceId, start, end).AsBlock(AdminId, "Refit: new carpet").Build();

    /// <summary>Mon–Fri 08:00–19:00 London, the rooms' window: 55 h a week.</summary>
    private static AvailabilityWindow OfficeHours() => ConstraintSets.OfficeHours();

    private static AvailabilityWindow EveryDay(int opensHour, int closesHour) =>
        new(ConstraintSets.EveryDay, new TimeOnly(opensHour, 0), new TimeOnly(closesHour, 0));

    private static UtilisationReport RoomWeek(params Booking[] rows) =>
        UtilisationCalculator.Report(new ResourceUsage(Room(), OfficeHours(), rows), WeekStart, WeekEnd);

    /// <summary>Mon–Thu 08:00–12:00 and Fri 08:00–14:00: 22 booked hours in five bookings.</summary>
    private static Booking[] TwentyTwoHours() =>
    [
        Confirmed(RoomId, Day(30, 8), Day(30, 12)),
        Confirmed(RoomId, Day(1, 8), Day(1, 12)),
        Confirmed(RoomId, Day(2, 8), Day(2, 12)),
        Confirmed(RoomId, Day(3, 8), Day(3, 12)),
        Confirmed(RoomId, Day(4, 8), Day(4, 14)),
    ];

    [Fact]
    [Trait("Rule", "UTIL-1")]
    public void A_room_open_Mon_to_Fri_08_00_to_19_00_has_55_available_hours_in_a_week()
    {
        var report = RoomWeek();

        Assert.Equal(55.0, report.AvailableHours);
        Assert.Equal(0.0, report.BookedHours);
        Assert.Equal(0.0, report.Utilisation);
        Assert.Equal(0, report.BookingCount);
    }

    [Fact]
    [Trait("Rule", "UTIL-1")]
    public void Twenty_two_booked_hours_in_the_55_hour_week_is_a_utilisation_of_0_400()
    {
        var report = RoomWeek(TwentyTwoHours());

        Assert.Equal(55.0, report.AvailableHours);
        Assert.Equal(22.0, report.BookedHours);
        Assert.NotNull(report.Utilisation);
        Assert.Equal(0.400, report.Utilisation.Value, 3);
        Assert.Equal(5, report.BookingCount);
        Assert.Equal(RoomId, report.Resource.Id);
    }

    [Fact]
    [Trait("Rule", "UTIL-1")]
    [Trait("Rule", "BOOK-4")]
    public void A_cancelled_bookings_hours_are_not_counted()
    {
        var cancelled = Row(RoomId, Day(30, 14), Day(30, 18)).Cancelled(BookingBuilder.OwnerId, Day(30, 9), "Meeting moved online").Build();

        var report = RoomWeek([.. TwentyTwoHours(), cancelled]);

        Assert.Equal(22.0, report.BookedHours);
        Assert.Equal(5, report.BookingCount);
    }

    [Fact]
    [Trait("Rule", "UTIL-1")]
    [Trait("Rule", "CON-9")]
    public void A_pending_bookings_hours_are_not_counted()
    {
        var pending = Row(RoomId, Day(30, 14), Day(30, 18)).WithStatus(BookingStatus.Pending).Build();

        var report = RoomWeek([.. TwentyTwoHours(), pending]);

        Assert.Equal(22.0, report.BookedHours);
    }

    [Fact]
    [Trait("Rule", "UTIL-1")]
    [Trait("Rule", "CON-9")]
    public void A_rejected_bookings_hours_are_not_counted()
    {
        var rejected = Row(RoomId, Day(30, 14), Day(30, 18)).WithStatus(BookingStatus.Rejected).Build();

        var report = RoomWeek([.. TwentyTwoHours(), rejected]);

        Assert.Equal(22.0, report.BookedHours);
    }

    [Fact]
    [Trait("Rule", "UTIL-1")]
    public void A_released_bookings_hours_are_not_counted()
    {
        var released = Row(RoomId, Day(30, 14), Day(30, 18)).WithStatus(BookingStatus.Released).Build();

        var report = RoomWeek([.. TwentyTwoHours(), released]);

        Assert.Equal(22.0, report.BookedHours);
    }

    [Fact]
    [Trait("Rule", "UTIL-1")]
    [Trait("Rule", "CON-7")]
    public void A_cars_turnaround_buffer_is_not_counted_as_booked_time()
    {
        var trip = Row(CarId, Day(30, 10), Day(30, 12)).WithBuffer(30).Build();

        var report = UtilisationCalculator.Report(new ResourceUsage(Car(), null, [trip]), WeekStart, Day(1, 0));

        Assert.Equal(2.0, report.BookedHours);
        Assert.Equal(24.0, report.AvailableHours);
        Assert.NotNull(report.Utilisation);
        Assert.Equal(0.083, report.Utilisation.Value, 3);
    }

    [Fact]
    [Trait("Rule", "UTIL-1")]
    [Trait("Rule", "RES-5")]
    public void A_block_inside_the_window_is_taken_off_the_available_hours()
    {
        var report = RoomWeek([.. TwentyTwoHours(), Block(RoomId, Day(2, 14), Day(2, 18))]);

        Assert.Equal(51.0, report.AvailableHours);
        Assert.Equal(22.0, report.BookedHours);
        Assert.NotNull(report.Utilisation);
        Assert.Equal(0.431, report.Utilisation.Value, 3);
    }

    [Fact]
    [Trait("Rule", "UTIL-1")]
    [Trait("Rule", "RES-5")]
    public void Only_the_part_of_a_block_inside_the_window_is_taken_off()
    {
        var report = RoomWeek(Block(RoomId, Day(2, 6), Day(2, 9)));

        Assert.Equal(54.0, report.AvailableHours);
    }

    [Fact]
    [Trait("Rule", "UTIL-1")]
    [Trait("Rule", "RES-5")]
    public void A_lifted_block_is_not_taken_off_the_available_hours()
    {
        var lifted = Row(RoomId, Day(2, 8), Day(2, 19)).AsBlock(AdminId, "Refit: new carpet")
            .Cancelled(AdminId, Day(1, 9), "Refit postponed").Build();

        var report = RoomWeek(lifted);

        Assert.Equal(55.0, report.AvailableHours);
    }

    [Fact]
    [Trait("Rule", "UTIL-1")]
    [Trait("Rule", "RES-5")]
    public void A_block_is_not_counted_as_booked_hours_or_as_a_booking()
    {
        var report = RoomWeek(Block(RoomId, Day(2, 8), Day(2, 12)));

        Assert.Equal(0.0, report.BookedHours);
        Assert.Equal(0, report.BookingCount);
        Assert.Equal(51.0, report.AvailableHours);
    }

    [Fact]
    [Trait("Rule", "UTIL-1")]
    public void A_booking_across_the_periods_start_counts_only_its_hours_after_from()
    {
        var trip = Confirmed(CarId, Utc(2026, 11, 29, 22), Day(30, 2));

        var report = UtilisationCalculator.Report(new ResourceUsage(Car(), null, [trip]), WeekStart, Day(1, 0));

        Assert.Equal(2.0, report.BookedHours);
        Assert.Equal(1, report.BookingCount);
    }

    [Fact]
    [Trait("Rule", "UTIL-1")]
    public void A_booking_across_the_periods_end_counts_only_its_hours_before_to()
    {
        var trip = Confirmed(CarId, Day(30, 23), Day(1, 1));

        var report = UtilisationCalculator.Report(new ResourceUsage(Car(), null, [trip]), WeekStart, Day(1, 0));

        Assert.Equal(1.0, report.BookedHours);
    }

    [Fact]
    [Trait("Rule", "UTIL-1")]
    public void Open_time_starts_at_from_when_from_falls_inside_the_window()
    {
        var report = UtilisationCalculator.Report(new ResourceUsage(Room(), OfficeHours(), []), Day(30, 12), Day(1, 0));

        Assert.Equal(7.0, report.AvailableHours);
    }

    [Fact]
    [Trait("Rule", "UTIL-1")]
    public void Open_time_ends_at_to_when_to_falls_inside_the_window()
    {
        var report = UtilisationCalculator.Report(new ResourceUsage(Room(), OfficeHours(), []), WeekStart, Day(30, 10));

        Assert.Equal(2.0, report.AvailableHours);
    }

    [Fact]
    [Trait("Rule", "UTIL-1")]
    public void Without_a_CON_4_window_the_whole_week_is_open()
    {
        var report = UtilisationCalculator.Report(new ResourceUsage(Car(), null, []), WeekStart, WeekEnd);

        Assert.Equal(168.0, report.AvailableHours);
    }

    [Fact]
    [Trait("Rule", "UTIL-1")]
    public void A_weekend_with_a_Mon_to_Fri_window_has_no_available_hours_and_a_null_utilisation()
    {
        var report = UtilisationCalculator.Report(new ResourceUsage(Room(), OfficeHours(), []), Day(5, 0), WeekEnd);

        Assert.Equal(0.0, report.AvailableHours);
        Assert.Null(report.Utilisation);
    }

    [Fact]
    [Trait("Rule", "UTIL-1")]
    [Trait("Rule", "RES-5")]
    public void A_block_over_every_open_hour_leaves_no_available_hours_and_a_null_utilisation()
    {
        var report = UtilisationCalculator.Report(
            new ResourceUsage(Room(), OfficeHours(), [Block(RoomId, Day(30, 8), Day(30, 19))]), WeekStart, Day(1, 0));

        Assert.Equal(0.0, report.AvailableHours);
        Assert.Null(report.Utilisation);
    }

    [Fact]
    [Trait("Rule", "UTIL-1")]
    public void On_the_spring_clock_change_day_a_round_the_clock_window_is_23_open_hours()
    {
        // Sun 28 Mar 2027: London 00:00 is 00:00Z, the next midnight is 23:00Z (BST). Closes 00:00 means midnight.
        var report = UtilisationCalculator.Report(
            new ResourceUsage(Car(), EveryDay(0, 0), []), Utc(2027, 3, 28, 0), Utc(2027, 3, 28, 23));

        Assert.Equal(23.0, report.AvailableHours);
    }

    [Fact]
    [Trait("Rule", "UTIL-1")]
    public void On_the_autumn_clock_change_day_a_round_the_clock_window_is_25_open_hours()
    {
        // Sun 31 Oct 2027: London 00:00 is 23:00Z the day before (BST), the next midnight is 00:00Z on 1 Nov (GMT).
        var report = UtilisationCalculator.Report(
            new ResourceUsage(Car(), EveryDay(0, 0), []), Utc(2027, 10, 30, 23), Utc(2027, 11, 1, 0));

        Assert.Equal(25.0, report.AvailableHours);
    }

    [Fact]
    [Trait("Rule", "UTIL-1")]
    public void On_the_spring_clock_change_day_a_00_00_to_06_00_window_is_5_open_hours()
    {
        // 00:00 GMT is 00:00Z; 06:00 BST is 05:00Z. Reading the window as one 6 h span would be wrong.
        var report = UtilisationCalculator.Report(
            new ResourceUsage(Car(), EveryDay(0, 6), []), Utc(2027, 3, 28, 0), Utc(2027, 3, 28, 23));

        Assert.Equal(5.0, report.AvailableHours);
    }

    [Fact]
    [Trait("Rule", "UTIL-1")]
    public void On_the_autumn_clock_change_day_a_00_00_to_06_00_window_is_7_open_hours()
    {
        // 00:00 BST is 23:00Z the day before; 06:00 GMT is 06:00Z.
        var report = UtilisationCalculator.Report(
            new ResourceUsage(Car(), EveryDay(0, 6), []), Utc(2027, 10, 30, 23), Utc(2027, 11, 1, 0));

        Assert.Equal(7.0, report.AvailableHours);
    }

    [Fact]
    [Trait("Rule", "UTIL-1")]
    public void In_BST_the_window_opens_at_07_00_UTC_so_a_06_00_to_08_00_UTC_booking_counts_one_hour()
    {
        // Mon 14 Jun 2027 (BST): 08:00 London is 07:00Z, 19:00 London is 18:00Z, so the day is still 11 open hours.
        var booking = Confirmed(RoomId, Utc(2027, 6, 14, 6), Utc(2027, 6, 14, 8));

        var report = UtilisationCalculator.Report(
            new ResourceUsage(Room(), OfficeHours(), [booking]), Utc(2027, 6, 13, 23), Utc(2027, 6, 14, 23));

        Assert.Equal(11.0, report.AvailableHours);
        Assert.Equal(1.0, report.BookedHours);
    }

    [Fact]
    [Trait("Rule", "UTIL-4")]
    public void Seat_utilisation_is_attendees_times_hours_over_seats_times_hours()
    {
        // (2 × 2 h + 6 × 1 h) ÷ (12 × 2 h + 12 × 1 h) = 10 ÷ 36; a plain mean of 2/12 and 6/12 would be 0.333.
        var report = RoomWeek(
            Row(RoomId, Day(30, 10), Day(30, 12)).WithAttendees(2).WithSeatsAtBooking(12).Build(),
            Row(RoomId, Day(1, 10), Day(1, 11)).WithAttendees(6).WithSeatsAtBooking(12).Build());

        Assert.NotNull(report.SeatUtilisation);
        Assert.Equal(0.278, report.SeatUtilisation.Value, 3);
    }

    [Fact]
    [Trait("Rule", "UTIL-4")]
    public void Seat_utilisation_divides_by_the_seats_at_booking_not_the_resources_seats_now()
    {
        var booking = Row(RoomId, Day(30, 10), Day(30, 11)).WithAttendees(3).WithSeatsAtBooking(12).Build();

        var report = UtilisationCalculator.Report(new ResourceUsage(Room(seats: 6), OfficeHours(), [booking]), WeekStart, WeekEnd);

        Assert.NotNull(report.SeatUtilisation);
        Assert.Equal(0.250, report.SeatUtilisation.Value, 3);
    }

    [Fact]
    [Trait("Rule", "UTIL-4")]
    public void Seat_utilisation_weighs_each_booking_by_its_hours_inside_the_period()
    {
        // 1 person for 2 of 4 h inside, then 5 for 1 h: (1 × 2 + 5 × 1) ÷ (5 × 2 + 5 × 1) = 7 ÷ 15.
        var acrossFrom = Row(CarId, Utc(2026, 11, 29, 22), Day(30, 2)).WithAttendees(1).WithSeatsAtBooking(5).Build();
        var full = Row(CarId, Day(30, 10), Day(30, 11)).WithAttendees(5).WithSeatsAtBooking(5).Build();

        var report = UtilisationCalculator.Report(new ResourceUsage(Car(), null, [acrossFrom, full]), WeekStart, Day(1, 0));

        Assert.NotNull(report.SeatUtilisation);
        Assert.Equal(0.467, report.SeatUtilisation.Value, 3);
    }

    [Fact]
    [Trait("Rule", "UTIL-4")]
    public void Seat_utilisation_leaves_out_cancelled_bookings()
    {
        var kept = Row(RoomId, Day(30, 10), Day(30, 11)).WithAttendees(9).WithSeatsAtBooking(12).Build();
        var cancelled = Row(RoomId, Day(1, 10), Day(1, 14)).WithAttendees(1).WithSeatsAtBooking(12)
            .Cancelled(BookingBuilder.OwnerId, Day(30, 9), "Client postponed").Build();

        var report = RoomWeek(kept, cancelled);

        Assert.NotNull(report.SeatUtilisation);
        Assert.Equal(0.750, report.SeatUtilisation.Value, 3);
    }

    [Fact]
    [Trait("Rule", "UTIL-4")]
    public void With_no_booked_hours_seat_utilisation_is_null()
    {
        var report = RoomWeek();

        Assert.Null(report.SeatUtilisation);
    }
}
