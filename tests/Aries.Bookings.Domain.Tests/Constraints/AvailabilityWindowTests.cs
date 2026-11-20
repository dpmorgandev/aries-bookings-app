using Aries.Bookings.Domain.Constraints;
using Aries.Bookings.Domain.Tests.Builders;

namespace Aries.Bookings.Domain.Tests.Constraints;

/// <summary>
/// CON-4 at its boundary (testing C4): <c>[start, end)</c> inside the union of each open London day's
/// <c>[opens, closes)</c>. Inside, touching the edges, across closing, a closed weekday, BST, and both 2027 clock-change
/// days (each a Sunday, so those tests open every day). Each row its own test.
/// </summary>
public sealed class AvailabilityWindowTests
{
    private static ConstraintSet OfficeHours() => ConstraintSets.Of(ConstraintSets.OfficeHours());

    private static ConstraintSet EveryDay(int opensHour, int closesHour) =>
        ConstraintSets.Of(new AvailabilityWindow(ConstraintSets.EveryDay, new TimeOnly(opensHour, 0), new TimeOnly(closesHour, 0)));

    private static BookingRequest Slot(DateTimeOffset start, DateTimeOffset end) => new BookingRequestBuilder().From(start, end).Build();

    /// <summary>Monday 30 Nov 2026, GMT (UTC = London).</summary>
    private static DateTimeOffset Monday(int hour, int minute = 0) => new(2026, 11, 30, hour, minute, 0, TimeSpan.Zero);

    private static DateTimeOffset Utc(int year, int month, int day, int hour, int minute = 0) => new(year, month, day, hour, minute, 0, TimeSpan.Zero);

    [Fact]
    [Trait("Rule", "CON-4")]
    public void Monday_08_00_to_09_00_touching_the_opening_passes()
    {
        Assert.Empty(OfficeHours().Check(Slot(Monday(8), Monday(9))));
    }

    [Fact]
    [Trait("Rule", "CON-4")]
    public void Monday_18_00_to_19_00_touching_the_closing_passes()
    {
        Assert.Empty(OfficeHours().Check(Slot(Monday(18), Monday(19))));
    }

    [Fact]
    [Trait("Rule", "CON-4")]
    public void Monday_12_00_to_13_00_well_inside_passes()
    {
        Assert.Empty(OfficeHours().Check(Slot(Monday(12), Monday(13))));
    }

    [Fact]
    [Trait("Rule", "CON-4")]
    public void A_Monday_07_45_start_before_opening_fails_CON_4()
    {
        ConstraintAssert.Only(OfficeHours().Check(Slot(Monday(7, 45), Monday(9))), "CON-4");
    }

    [Fact]
    [Trait("Rule", "CON-4")]
    public void Monday_18_30_to_19_15_across_closing_fails_CON_4()
    {
        ConstraintAssert.Only(OfficeHours().Check(Slot(Monday(18, 30), Monday(19, 15))), "CON-4");
    }

    [Fact]
    [Trait("Rule", "CON-4")]
    public void Saturday_10_00_on_a_closed_weekday_fails_CON_4()
    {
        ConstraintAssert.Only(OfficeHours().Check(Slot(Utc(2026, 11, 28, 10), Utc(2026, 11, 28, 11))), "CON-4");
    }

    [Fact]
    [Trait("Rule", "CON-4")]
    public void Friday_18_00_to_Monday_09_00_across_the_weekend_fails_CON_4()
    {
        ConstraintAssert.Only(OfficeHours().Check(Slot(Utc(2026, 11, 27, 18), Monday(9))), "CON-4");
    }

    [Fact]
    [Trait("Rule", "CON-4")]
    public void In_BST_06_45_UTC_is_07_45_London_and_fails_CON_4()
    {
        ConstraintAssert.Only(OfficeHours().Check(Slot(Utc(2027, 6, 15, 6, 45), Utc(2027, 6, 15, 8))), "CON-4");
    }

    [Fact]
    [Trait("Rule", "CON-4")]
    public void In_BST_07_00_UTC_is_08_00_London_and_passes()
    {
        Assert.Empty(OfficeHours().Check(Slot(Utc(2027, 6, 15, 7), Utc(2027, 6, 15, 8))));
    }

    [Fact]
    [Trait("Rule", "CON-4")]
    public void In_BST_18_00_UTC_is_19_00_London_so_a_17_30_UTC_to_18_15_UTC_slot_fails_CON_4()
    {
        ConstraintAssert.Only(OfficeHours().Check(Slot(Utc(2027, 6, 15, 17, 30), Utc(2027, 6, 15, 18, 15))), "CON-4");
    }

    [Fact]
    [Trait("Rule", "CON-4")]
    public void On_the_spring_clock_change_28_March_2027_the_window_opens_at_08_00_BST_which_is_07_00_UTC()
    {
        Assert.Empty(EveryDay(8, 19).Check(Slot(Utc(2027, 3, 28, 7), Utc(2027, 3, 28, 8))));
    }

    [Fact]
    [Trait("Rule", "CON-4")]
    public void On_the_spring_clock_change_28_March_2027_06_45_UTC_is_07_45_BST_and_fails_CON_4()
    {
        ConstraintAssert.Only(EveryDay(8, 19).Check(Slot(Utc(2027, 3, 28, 6, 45), Utc(2027, 3, 28, 8))), "CON-4");
    }

    [Fact]
    [Trait("Rule", "CON-4")]
    public void On_the_autumn_clock_change_31_October_2027_the_window_opens_at_08_00_GMT_which_is_08_00_UTC()
    {
        Assert.Empty(EveryDay(8, 19).Check(Slot(Utc(2027, 10, 31, 8), Utc(2027, 10, 31, 9))));
    }

    [Fact]
    [Trait("Rule", "CON-4")]
    public void On_the_autumn_clock_change_31_October_2027_07_45_UTC_is_07_45_GMT_and_fails_CON_4()
    {
        ConstraintAssert.Only(EveryDay(8, 19).Check(Slot(Utc(2027, 10, 31, 7, 45), Utc(2027, 10, 31, 9))), "CON-4");
    }

    [Fact]
    [Trait("Rule", "CON-4")]
    public void A_window_closing_at_midnight_joins_the_next_open_day_so_22_00_to_02_00_passes()
    {
        var allDay = ConstraintSets.Of(new AvailabilityWindow(ConstraintSets.EveryDay, new TimeOnly(0, 0), new TimeOnly(0, 0)));

        Assert.Empty(allDay.Check(Slot(Utc(2026, 11, 25, 22), Utc(2026, 11, 26, 2))));
    }

    [Fact]
    [Trait("Rule", "CON-4")]
    public void A_window_closing_at_midnight_does_not_cover_the_next_morning_before_it_opens()
    {
        ConstraintAssert.Only(EveryDay(8, 0).Check(Slot(Utc(2026, 11, 25, 23), Utc(2026, 11, 26, 1))), "CON-4");
    }

    [Fact]
    [Trait("Rule", "CON-4")]
    public void A_slot_ending_outside_the_window_names_the_window_and_the_slot_in_London_time()
    {
        var violation = ConstraintAssert.Only(OfficeHours().Check(Slot(Utc(2026, 11, 25, 16), Utc(2026, 11, 25, 21))), "CON-4");

        Assert.Equal("Larch can be booked Mon–Fri 08:00–19:00; 16:00–21:00 ends outside it. Move it inside those hours.", violation.Message);
    }
}
