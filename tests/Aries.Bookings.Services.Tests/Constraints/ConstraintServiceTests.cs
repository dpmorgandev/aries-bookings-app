using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Constraints;
using Aries.Bookings.Services.Tests.Builders;
using Aries.Bookings.Services.Tests.Support;
using static Aries.Bookings.Services.Tests.Bookings.BookingWorld;
using static Aries.Bookings.Services.Tests.Constraints.ConstraintWorld;

namespace Aries.Bookings.Services.Tests.Constraints;

/// <summary>
/// The constraint use cases (api-contract C8.5): get and put per resource and per type, 422 on an invalid value with
/// nothing written, one audit entry per kind set (AUDIT-1); CON-10's rules read from the effective set, writing
/// nothing; CON-11's preview lists the future active bookings the proposed set would break and writes nothing.
/// </summary>
public sealed class ConstraintServiceTests
{
    private static readonly Guid LongId = new("0193b2c0-0000-7000-8000-000000000841");
    private static readonly Guid ShortId = new("0193b2c0-0000-7000-8000-000000000842");
    private static readonly Guid CancelledId = new("0193b2c0-0000-7000-8000-000000000843");
    private static readonly Guid PastId = new("0193b2c0-0000-7000-8000-000000000844");
    private static readonly Guid OwnLimitId = new("0193b2c0-0000-7000-8000-000000000845");
    private static readonly Guid CarTripId = new("0193b2c0-0000-7000-8000-000000000846");

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static void AssertNothingWritten(ServiceHarness harness)
    {
        Assert.Equal(0, harness.UnitOfWork.SaveCount);
        Assert.Equal(0, harness.UnitOfWork.StagedCount);
        Assert.Empty(harness.AuditLog.Committed);
    }

    [Fact]
    [Trait("Rule", "CON-1")]
    public async Task An_admin_reads_a_resource_s_own_constraints_and_not_its_type_defaults()
    {
        var harness = Harness();
        harness.Constraints.ForResource(LarchId, Set(new MaxDuration(120)));

        var result = await harness.ConstraintService().GetForResourceAsync(ServiceHarness.Admin, LarchId, Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal(["CON-1"], result.Value.Items.Select(item => item.RuleId));
        Assert.Equal(120, result.Value.Find<MaxDuration>()?.Minutes);
    }

    [Fact]
    [Trait("Rule", "CON-1")]
    [Trait("Rule", "AUDIT-1")]
    public async Task An_admin_sets_a_2_h_limit_on_a_room_and_one_constraint_set_entry_is_written_in_the_same_save()
    {
        var harness = Harness();

        var result = await harness.ConstraintService().SetForResourceAsync(ServiceHarness.Admin, LarchId, [new MaxDuration(120)], Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal(120, harness.Constraints.CommittedForResource(LarchId)?.Find<MaxDuration>()?.Minutes);
        Assert.Equal(1, harness.UnitOfWork.SaveCount);
        var entry = Assert.Single(harness.AuditLog.Committed);
        Assert.Equal("constraint.set", entry.Action);
        Assert.Equal("Constraint", entry.EntityType);
        Assert.Equal(LarchId, entry.ResourceId);
        Assert.Equal(ServiceHarness.AdminId, entry.ActorUserId);
        Assert.Equal(TestClock.Now, entry.OccurredAt);
        Assert.NotEmpty(entry.Changes);
    }

    [Fact]
    [Trait("Rule", "CON-1")]
    [Trait("Rule", "AUDIT-1")]
    public async Task Removing_a_room_s_own_limit_writes_one_constraint_removed_entry()
    {
        var harness = Harness();
        harness.Constraints.ForResource(LarchId, Set(new MaxDuration(120)));

        var result = await harness.ConstraintService().SetForResourceAsync(ServiceHarness.Admin, LarchId, [], Ct);

        Assert.True(result.IsSuccess);
        Assert.Empty(harness.Constraints.CommittedForResource(LarchId)!.Items);
        Assert.Equal("constraint.removed", Assert.Single(harness.AuditLog.Committed).Action);
    }

    [Fact]
    [Trait("Rule", "CON-1")]
    [Trait("Rule", "CON-8")]
    public async Task Invalid_values_are_refused_together_under_each_kind_s_rule_and_nothing_is_written()
    {
        var harness = Harness();

        var result = await harness.ConstraintService().SetForResourceAsync(ServiceHarness.Admin, LarchId, [new MaxDuration(0), new Quota(0)], Ct);

        Assert.False(result.IsSuccess);
        Assert.Equal(["CON-1", "CON-8"], result.Violations.Select(violation => violation.RuleId));
        Assert.All(result.Violations, violation => Assert.Equal(ViolationKind.BusinessRule, violation.Kind));
        AssertNothingWritten(harness);
        Assert.Null(harness.Constraints.CommittedForResource(LarchId));
    }

    [Fact]
    [Trait("Rule", "CON-1")]
    public async Task Setting_constraints_on_an_unknown_resource_is_not_found()
    {
        var harness = Harness();

        var result = await harness.ConstraintService().SetForResourceAsync(ServiceHarness.Admin, UnknownId, [new MaxDuration(120)], Ct);

        Assert.Equal(ViolationKind.NotFound, Assert.Single(result.Violations).Kind);
        AssertNothingWritten(harness);
    }

    [Fact]
    [Trait("Rule", "CON-7")]
    public async Task An_admin_reads_the_car_type_defaults()
    {
        var harness = Harness();

        var result = await harness.ConstraintService().GetForTypeAsync(ServiceHarness.Admin, "Car", Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal(["CON-1", "CON-3", "CON-6", "CON-7", "CON-8"], result.Value.Items.Select(item => item.RuleId));
        Assert.Equal(30, result.Value.BufferMinutes);
    }

    [Fact]
    [Trait("Rule", "CON-2")]
    [Trait("Rule", "AUDIT-1")]
    public async Task An_admin_changes_the_catering_notice_to_48_h_for_every_room()
    {
        var harness = Harness();

        var result = await harness.ConstraintService().SetForTypeAsync(ServiceHarness.Admin, "Catering", [new MinNotice(2880)], Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal(2880, harness.Constraints.CommittedForType("Catering")?.Find<MinNotice>()?.Minutes);
        var entry = Assert.Single(harness.AuditLog.Committed);
        Assert.Equal("constraint.set", entry.Action);
        Assert.Null(entry.ResourceId);
    }

    [Fact]
    [Trait("Rule", "CON-1")]
    public async Task An_unknown_type_is_not_found()
    {
        var harness = Harness();

        var result = await harness.ConstraintService().GetForTypeAsync(ServiceHarness.Admin, "Boat", Ct);

        Assert.Equal(ViolationKind.NotFound, Assert.Single(result.Violations).Kind);
    }

    [Fact]
    [Trait("Rule", "CON-10")]
    public async Task A_Member_reads_a_room_s_rules_from_its_effective_set_and_nothing_is_written()
    {
        var harness = Harness();
        harness.Constraints.ForResource(LarchId, Set(new MaxDuration(120)));

        var result = await harness.ConstraintService().GetRulesAsync(BookingPeople.Member, LarchId, Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal(
            [
                new RuleText("CON-1", "Max 2 h"),
                new RuleText("CON-2", "Catering: order 24 h ahead"),
                new RuleText("CON-3", "Book up to 60 days ahead"),
                new RuleText("CON-4", "Mon–Fri 08:00–19:00"),
                new RuleText("CON-5", "Up to 6 people"),
            ],
            result.Value);
        AssertNothingWritten(harness);
    }

    [Fact]
    [Trait("Rule", "CON-10")]
    public async Task A_driver_reads_the_car_s_rules_without_catering()
    {
        var harness = Harness();

        var result = await harness.ConstraintService().GetRulesAsync(Driver, CarId, Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal(
            ["Max 3 days", "Book up to 60 days ahead", "Up to 4 people", "Drivers only", "30 min turnaround", "Up to 2 future car bookings each"],
            result.Value.Select(rule => rule.Text));
    }

    [Fact]
    [Trait("Rule", "CON-10")]
    public async Task The_rules_of_an_unknown_resource_are_not_found()
    {
        var harness = Harness();

        var result = await harness.ConstraintService().GetRulesAsync(BookingPeople.Member, UnknownId, Ct);

        Assert.Equal(ViolationKind.NotFound, Assert.Single(result.Violations).Kind);
    }

    [Fact]
    [Trait("Rule", "CON-11")]
    public async Task The_preview_lists_the_future_active_booking_a_2_h_limit_would_break_and_writes_nothing()
    {
        var harness = Harness(
            Held(LongId, LarchId, BookingPeople.MemberId, Day(30, 10), Day(30, 13)),
            Held(ShortId, LarchId, BookingPeople.OtherMemberId, Day(30, 14), Day(30, 15)));

        var result = await harness.ConstraintService().PreviewAsync(ServiceHarness.Admin, LarchId, [new MaxDuration(120)], Ct);

        Assert.True(result.IsSuccess);
        var broken = Assert.Single(result.Value);
        Assert.Equal(LongId, broken.Booking.Booking.Id);
        Assert.Equal(["CON-1"], broken.Violations.Select(violation => violation.RuleId));
        AssertNothingWritten(harness);
        Assert.Null(harness.Constraints.CommittedForResource(LarchId));
    }

    [Fact]
    [Trait("Rule", "CON-11")]
    public async Task The_preview_ignores_cancelled_and_past_bookings()
    {
        var cancelled = new BookingBuilder().WithId(CancelledId).OnResource(LarchId).From(Day(30, 10), Day(30, 13))
            .For(BookingPeople.MemberId).Cancelled(BookingPeople.MemberId, TestClock.Now, null).Build();
        var past = new BookingBuilder().WithId(PastId).OnResource(LarchId)
            .From(TestClock.Now.AddDays(-1), TestClock.Now.AddDays(-1).AddHours(3)).For(BookingPeople.MemberId).Build();
        var harness = Harness(cancelled, past);

        var result = await harness.ConstraintService().PreviewAsync(ServiceHarness.Admin, LarchId, [new MaxDuration(120)], Ct);

        Assert.True(result.IsSuccess);
        Assert.Empty(result.Value);
    }

    [Fact]
    [Trait("Rule", "CON-11")]
    public async Task A_preview_of_an_invalid_value_is_refused_under_its_rule()
    {
        var harness = Harness();

        var result = await harness.ConstraintService().PreviewAsync(ServiceHarness.Admin, LarchId, [new MaxDuration(0)], Ct);

        Assert.Equal(["CON-1"], result.Violations.Select(violation => violation.RuleId));
        AssertNothingWritten(harness);
    }

    // --- The type-level routes (api-contract C8.5; F5, David 2026-11-20) ---------------------------------------------

    private static Constraint[] RoomDefaultsWithMax(int maxMinutes) =>
        [new MaxDuration(maxMinutes), new Horizon(60), new AvailabilityWindow(Weekdays, new TimeOnly(8, 0), new TimeOnly(19, 0))];

    [Fact]
    [Trait("Rule", "CON-10")]
    public async Task A_Member_reads_the_Room_type_rules_from_its_defaults_and_nothing_is_written()
    {
        var harness = Harness();

        var result = await harness.ConstraintService().GetTypeRulesAsync(BookingPeople.Member, "Room", Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal(
            [
                new RuleText("CON-1", "Max 4 h"),
                new RuleText("CON-3", "Book up to 60 days ahead"),
                new RuleText("CON-4", "Mon–Fri 08:00–19:00"),
            ],
            result.Value);
        AssertNothingWritten(harness);
    }

    [Fact]
    [Trait("Rule", "CON-10")]
    public async Task A_driver_reads_the_Car_type_rules_from_its_defaults()
    {
        var harness = Harness();

        var result = await harness.ConstraintService().GetTypeRulesAsync(Driver, "Car", Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal(
            ["Max 3 days", "Book up to 60 days ahead", "Drivers only", "30 min turnaround", "Up to 2 future car bookings each"],
            result.Value.Select(rule => rule.Text));
    }

    [Fact]
    [Trait("Rule", "CON-10")]
    public async Task The_rules_of_an_unknown_type_are_not_found()
    {
        var harness = Harness();

        var result = await harness.ConstraintService().GetTypeRulesAsync(BookingPeople.Member, "Boat", Ct);

        Assert.Equal(ViolationKind.NotFound, Assert.Single(result.Violations).Kind);
    }

    [Fact]
    [Trait("Rule", "CON-11")]
    [Trait("Rule", "CON-1")]
    public async Task The_type_preview_lists_only_the_booking_on_a_room_taking_the_default_and_writes_nothing()
    {
        var harness = Harness(
            Held(LongId, LarchId, BookingPeople.MemberId, Day(30, 10), Day(30, 13)),
            Held(OwnLimitId, RowanId, BookingPeople.OtherMemberId, Day(30, 10), Day(30, 13)),
            Held(CarTripId, CarId, DriverId, Day(30, 10), Day(30, 13), 30));
        harness.Constraints.ForResource(RowanId, Set(new MaxDuration(240)));

        var result = await harness.ConstraintService().PreviewForTypeAsync(ServiceHarness.Admin, "Room", RoomDefaultsWithMax(120), Ct);

        Assert.True(result.IsSuccess);
        var broken = Assert.Single(result.Value);
        Assert.Equal(LongId, broken.Booking.Booking.Id);
        var violation = Assert.Single(broken.Violations);
        Assert.Equal("CON-1", violation.RuleId);
        Assert.Equal("3 h asked; Larch allows at most 2 h. Shorten the booking or pick another room.", violation.Message);
        AssertNothingWritten(harness);
        Assert.Equal(240, harness.Constraints.CommittedForType("Room")?.Find<MaxDuration>()?.Minutes);
    }

    [Fact]
    [Trait("Rule", "CON-11")]
    public async Task The_type_preview_ignores_cancelled_and_past_bookings()
    {
        var cancelled = new BookingBuilder().WithId(CancelledId).OnResource(LarchId).From(Day(30, 10), Day(30, 13))
            .For(BookingPeople.MemberId).Cancelled(BookingPeople.MemberId, TestClock.Now, null).Build();
        var past = new BookingBuilder().WithId(PastId).OnResource(LarchId)
            .From(TestClock.Now.AddDays(-1), TestClock.Now.AddDays(-1).AddHours(3)).For(BookingPeople.MemberId).Build();
        var harness = Harness(cancelled, past);

        var result = await harness.ConstraintService().PreviewForTypeAsync(ServiceHarness.Admin, "Room", RoomDefaultsWithMax(120), Ct);

        Assert.True(result.IsSuccess);
        Assert.Empty(result.Value);
    }

    [Fact]
    [Trait("Rule", "CON-11")]
    public async Task A_type_preview_for_an_unknown_type_is_not_found_and_writes_nothing()
    {
        var harness = Harness();

        var result = await harness.ConstraintService().PreviewForTypeAsync(ServiceHarness.Admin, "Boat", RoomDefaultsWithMax(120), Ct);

        Assert.Equal(ViolationKind.NotFound, Assert.Single(result.Violations).Kind);
        AssertNothingWritten(harness);
    }

    [Fact]
    [Trait("Rule", "CON-11")]
    [Trait("Rule", "CON-1")]
    public async Task A_type_preview_of_an_invalid_value_is_refused_under_its_rule_and_writes_nothing()
    {
        var harness = Harness();

        var result = await harness.ConstraintService().PreviewForTypeAsync(ServiceHarness.Admin, "Room", RoomDefaultsWithMax(0), Ct);

        var violation = Assert.Single(result.Violations);
        Assert.Equal("CON-1", violation.RuleId);
        Assert.Equal(ViolationKind.BusinessRule, violation.Kind);
        AssertNothingWritten(harness);
    }
}
