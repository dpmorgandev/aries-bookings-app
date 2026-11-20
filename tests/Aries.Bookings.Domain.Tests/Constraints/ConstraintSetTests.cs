using Aries.Bookings.Domain.Constraints;
using Aries.Bookings.Domain.Tests.Builders;

namespace Aries.Bookings.Domain.Tests.Constraints;

/// <summary>
/// The set itself (data-model C3): each kind names its rule; an invalid value is a 422 under that kind's rule, all
/// collected (api-contract C8.5); the effective set is, per kind, the resource's own row over the type default over none.
/// </summary>
public sealed class ConstraintSetTests
{
    [Fact]
    [Trait("Rule", "CON-1")]
    [Trait("Rule", "CON-9")]
    public void Each_kind_names_the_rule_it_enforces()
    {
        Constraint[] kinds =
        [
            new MaxDuration(240), new MinNotice(1440), new Horizon(60), ConstraintSets.OfficeHours(),
            new WhoMayBook(null, "driver"), new BookingBuffer(30), new Quota(2), new RequiresApproval(),
        ];

        Assert.Equal(["CON-1", "CON-2", "CON-3", "CON-4", "CON-6", "CON-7", "CON-8", "CON-9"], kinds.Select(kind => kind.RuleId));
    }

    [Fact]
    [Trait("Rule", "CON-1")]
    public void A_valid_set_keeps_one_constraint_per_kind_in_rule_order()
    {
        var created = ConstraintSet.Create([new Quota(2), new MaxDuration(240), ConstraintSets.OfficeHours()]);

        Assert.True(created.IsSuccess);
        Assert.Equal(["CON-1", "CON-4", "CON-8"], created.Value.Items.Select(item => item.RuleId));
        Assert.Equal(240, created.Value.Find<MaxDuration>()?.Minutes);
        Assert.Null(created.Value.Find<Horizon>());
    }

    [Fact]
    [Trait("Rule", "CON-1")]
    public void A_max_duration_of_0_min_is_refused_under_CON_1()
    {
        var created = ConstraintSet.Create([new MaxDuration(0)]);

        Assert.False(created.IsSuccess);
        ConstraintAssert.Only(created.Violations, "CON-1");
    }

    [Fact]
    [Trait("Rule", "CON-3")]
    [Trait("Rule", "CON-8")]
    public void A_0_day_horizon_and_a_0_quota_are_both_refused_together()
    {
        var created = ConstraintSet.Create([new Quota(0), new Horizon(0)]);

        Assert.False(created.IsSuccess);
        ConstraintAssert.Exactly(created.Violations, "CON-3", "CON-8");
    }

    [Fact]
    [Trait("Rule", "CON-4")]
    public void A_window_that_opens_after_it_closes_is_refused_under_CON_4()
    {
        var created = ConstraintSet.Create([new AvailabilityWindow(ConstraintSets.Weekdays, new TimeOnly(19, 0), new TimeOnly(8, 0))]);

        Assert.False(created.IsSuccess);
        ConstraintAssert.Only(created.Violations, "CON-4");
    }

    [Fact]
    [Trait("Rule", "CON-4")]
    public void A_window_with_no_open_day_is_refused_under_CON_4()
    {
        var created = ConstraintSet.Create([new AvailabilityWindow(new HashSet<DayOfWeek>(), new TimeOnly(8, 0), new TimeOnly(19, 0))]);

        Assert.False(created.IsSuccess);
        ConstraintAssert.Only(created.Violations, "CON-4");
    }

    [Fact]
    [Trait("Rule", "CON-4")]
    public void A_window_closing_at_midnight_is_valid()
    {
        Assert.True(ConstraintSet.Create([new AvailabilityWindow(ConstraintSets.Weekdays, new TimeOnly(8, 0), new TimeOnly(0, 0))]).IsSuccess);
    }

    [Fact]
    [Trait("Rule", "CON-6")]
    public void A_who_may_book_with_neither_roles_nor_flag_is_refused_under_CON_6()
    {
        var created = ConstraintSet.Create([new WhoMayBook(null, null)]);

        Assert.False(created.IsSuccess);
        ConstraintAssert.Only(created.Violations, "CON-6");
    }

    [Fact]
    [Trait("Rule", "CON-7")]
    public void A_negative_buffer_is_refused_under_CON_7()
    {
        var created = ConstraintSet.Create([new BookingBuffer(-15)]);

        Assert.False(created.IsSuccess);
        ConstraintAssert.Only(created.Violations, "CON-7");
    }

    [Fact]
    [Trait("Rule", "CON-7")]
    public void The_set_s_buffer_is_its_buffer_constraint_s_minutes_or_0()
    {
        Assert.Equal(30, ConstraintSets.CarDefaults().BufferMinutes);
        Assert.Equal(0, ConstraintSets.RoomDefaults().BufferMinutes);
    }

    [Fact]
    [Trait("Rule", "CON-9")]
    public void The_set_needs_approval_only_with_a_requires_approval_constraint()
    {
        Assert.True(ConstraintSets.Of(new RequiresApproval()).NeedsApproval);
        Assert.False(ConstraintSets.RoomDefaults().NeedsApproval);
    }

    [Fact]
    [Trait("Rule", "CON-1")]
    public void In_the_effective_set_the_resource_s_own_row_wins_over_the_type_default()
    {
        var effective = ConstraintSet.Effective(ConstraintSets.Of(new MaxDuration(120)), ConstraintSets.RoomDefaults());

        Assert.Equal(120, effective.Find<MaxDuration>()?.Minutes);
    }

    [Fact]
    [Trait("Rule", "CON-3")]
    public void In_the_effective_set_the_type_default_applies_where_the_resource_has_no_row()
    {
        var effective = ConstraintSet.Effective(ConstraintSets.Of(new MaxDuration(120)), ConstraintSets.RoomDefaults());

        Assert.Equal(60, effective.Find<Horizon>()?.Days);
        Assert.Equal(["CON-1", "CON-3", "CON-4"], effective.Items.Select(item => item.RuleId));
    }

    [Fact]
    [Trait("Rule", "CON-8")]
    public void In_the_effective_set_a_kind_neither_scope_has_is_none()
    {
        var effective = ConstraintSet.Effective(ConstraintSet.None, ConstraintSets.RoomDefaults());

        Assert.Null(effective.Find<Quota>());
        Assert.Empty(ConstraintSet.Effective(ConstraintSet.None, ConstraintSet.None).Items);
    }

    [Fact]
    [Trait("Rule", "CON-1")]
    public void The_effective_set_checks_the_resource_s_own_limit_not_the_type_default()
    {
        var effective = ConstraintSet.Effective(ConstraintSets.Of(new MaxDuration(120)), ConstraintSets.RoomDefaults());
        var threeHours = new BookingRequestBuilder()
            .From(new DateTimeOffset(2026, 11, 25, 10, 0, 0, TimeSpan.Zero), new DateTimeOffset(2026, 11, 25, 13, 0, 0, TimeSpan.Zero)).Build();

        ConstraintAssert.Only(effective.Check(threeHours), "CON-1");
    }
}
