using Aries.Bookings.Domain.Constraints;
using Aries.Bookings.Domain.Tests.Builders;

namespace Aries.Bookings.Domain.Tests.Constraints;

/// <summary>
/// CON-10: <see cref="ConstraintSet.Describe"/> gives the plain words for each constraint that applies, in rule order,
/// read from the same typed constraints <see cref="ConstraintSet.Check"/> enforces (the signed fixture's words:
/// "Max 4 h", "Catering: order 24 h ahead", "Book up to 60 days ahead", "Mon–Fri 08:00–19:00", "Up to 6 people").
/// </summary>
public sealed class ConstraintDescribeTests
{
    private static IReadOnlyList<RuleText> Words(params (string RuleId, string Text)[] rules) =>
        [.. rules.Select(rule => new RuleText(rule.RuleId, rule.Text))];

    [Fact]
    [Trait("Rule", "CON-10")]
    public void A_room_under_the_room_defaults_shows_its_max_notice_horizon_window_and_seats()
    {
        var room = new ResourceBuilder().WithSeats(6).Build();

        var rules = ConstraintSets.RoomDefaults().Describe(room, ConstraintSets.CateringDefaults());

        Assert.Equal(
            Words(
                ("CON-1", "Max 4 h"),
                ("CON-2", "Catering: order 24 h ahead"),
                ("CON-3", "Book up to 60 days ahead"),
                ("CON-4", "Mon–Fri 08:00–19:00"),
                ("CON-5", "Up to 6 people")),
            rules);
    }

    [Fact]
    [Trait("Rule", "CON-10")]
    [Trait("Rule", "CON-9")]
    public void A_room_that_needs_approval_says_so_last()
    {
        var room = new ResourceBuilder().WithSeats(12).Build();
        var rules = ConstraintSet.Effective(ConstraintSets.Of(new RequiresApproval()), ConstraintSets.RoomDefaults());

        var words = rules.Describe(room, ConstraintSets.CateringDefaults());

        Assert.Equal(new RuleText("CON-9", "Needs an admin’s approval"), words[^1]);
        Assert.Contains(new RuleText("CON-5", "Up to 12 people"), words);
    }

    [Fact]
    [Trait("Rule", "CON-10")]
    public void A_car_under_the_car_defaults_shows_days_drivers_turnaround_and_quota_and_no_catering()
    {
        var car = new ResourceBuilder().AsCar("TE26 WRD").Build();

        var rules = ConstraintSets.CarDefaults().Describe(car, ConstraintSets.CateringDefaults());

        Assert.Equal(
            Words(
                ("CON-1", "Max 3 days"),
                ("CON-3", "Book up to 60 days ahead"),
                ("CON-5", "Up to 4 people"),
                ("CON-6", "Drivers only"),
                ("CON-7", "30 min turnaround"),
                ("CON-8", "Up to 2 future car bookings each")),
            rules);
    }

    [Fact]
    [Trait("Rule", "CON-10")]
    public void A_room_s_own_2_h_limit_reads_Max_2_h_the_same_limit_the_check_enforces()
    {
        var room = new ResourceBuilder().Build();
        var rules = ConstraintSet.Effective(ConstraintSets.Of(new MaxDuration(120)), ConstraintSets.RoomDefaults());

        var words = rules.Describe(room, ConstraintSet.None);

        Assert.Equal(new RuleText("CON-1", "Max 2 h"), words[0]);
    }

    [Fact]
    [Trait("Rule", "CON-10")]
    public void A_resource_with_no_constraints_shows_only_its_seats()
    {
        var room = new ResourceBuilder().WithSeats(8).Build();

        Assert.Equal(Words(("CON-5", "Up to 8 people")), ConstraintSet.None.Describe(room, ConstraintSet.None));
    }

    [Fact]
    [Trait("Rule", "CON-10")]
    [Trait("Rule", "CON-2")]
    public void A_room_s_own_booking_notice_is_worded_as_booking_ahead_not_as_catering()
    {
        var room = new ResourceBuilder().Build();

        var words = ConstraintSets.Of(new MinNotice(1440)).Describe(room, ConstraintSet.None);

        var notice = Assert.Single(words, rule => rule.RuleId == "CON-2");
        Assert.Contains("24 h ahead", notice.Text, StringComparison.Ordinal);
        Assert.DoesNotContain("Catering", notice.Text, StringComparison.Ordinal);
    }
}
