using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Constraints;
using Aries.Bookings.Domain.Resources;
using Aries.Bookings.Domain.Tests.Builders;
using Aries.Bookings.Domain.Tests.Constraints;

namespace Aries.Bookings.Domain.Tests.Bookings;

/// <summary>
/// RES-4 (ruled D2): catering is an add-on to a room booking. Its own notice (CON-2, from the room booking's start, by
/// the test clock), headcount ≤ the room's seats (CON-5), a retired item refused, a car refused, all collected; it is
/// cancelled with its booking. Menu items are created, updated and retired, never deleted.
/// </summary>
public sealed class CateringTests
{
    private static readonly Guid OrderId = new("0193b2c0-0000-7000-8000-000000000a51");
    private static readonly Guid BookingId = new("0193b2c0-0000-7000-8000-000000000a52");

    private static Resource Room() => new ResourceBuilder().WithSeats(6).Build();

    private static Result<CateringOrder> Order(
        DateTimeOffset bookingStart, int headcount = 5, CateringItem? item = null, Resource? room = null) =>
        CateringOrder.Create(
            OrderId, BookingId, room ?? Room(), bookingStart, item ?? new CateringItemBuilder().Build(), headcount, "Two vegan",
            ConstraintSets.CateringDefaults(), TestClock.Now);

    [Fact]
    [Trait("Rule", "RES-4")]
    public void An_order_for_a_room_booking_is_active_with_its_item_headcount_and_notes()
    {
        var created = Order(TestClock.Now.AddDays(2));

        Assert.True(created.IsSuccess);
        var order = created.Value;
        Assert.Equal(OrderId, order.Id);
        Assert.Equal(BookingId, order.BookingId);
        Assert.Equal(CateringItemBuilder.DefaultId, order.CateringItemId);
        Assert.Equal(5, order.Headcount);
        Assert.Equal("Two vegan", order.Notes);
        Assert.Equal(CateringOrderStatus.Active, order.Status);
        Assert.Equal(TestClock.Now, order.CreatedAt);
        Assert.Null(order.CancelledAt);
    }

    [Fact]
    [Trait("Rule", "RES-4")]
    [Trait("Rule", "CON-2")]
    public void Catering_ordered_exactly_24_h_before_the_meeting_starts_passes()
    {
        Assert.True(Order(TestClock.Now.AddHours(24)).IsSuccess);
    }

    [Fact]
    [Trait("Rule", "RES-4")]
    [Trait("Rule", "CON-2")]
    public void Catering_ordered_23_h_45_min_before_the_meeting_starts_fails_CON_2()
    {
        var created = Order(TestClock.Now.AddMinutes(1425));

        Assert.False(created.IsSuccess);
        ConstraintAssert.Only(created.Violations, "CON-2");
    }

    [Fact]
    [Trait("Rule", "RES-4")]
    [Trait("Rule", "CON-5")]
    public void A_headcount_equal_to_the_room_s_seats_passes()
    {
        Assert.True(Order(TestClock.Now.AddDays(2), headcount: 6).IsSuccess);
    }

    [Fact]
    [Trait("Rule", "RES-4")]
    [Trait("Rule", "CON-5")]
    public void A_headcount_over_the_room_s_seats_fails_CON_5()
    {
        var created = Order(TestClock.Now.AddDays(2), headcount: 7);

        Assert.False(created.IsSuccess);
        ConstraintAssert.Only(created.Violations, "CON-5");
    }

    [Fact]
    [Trait("Rule", "RES-4")]
    public void A_retired_item_is_refused_under_RES_4()
    {
        var created = Order(TestClock.Now.AddDays(2), item: new CateringItemBuilder().Retired().Build());

        Assert.False(created.IsSuccess);
        ConstraintAssert.Only(created.Violations, "RES-4");
    }

    [Fact]
    [Trait("Rule", "RES-4")]
    public void Catering_on_a_car_booking_is_refused_under_RES_4()
    {
        var created = Order(TestClock.Now.AddDays(2), headcount: 2, room: new ResourceBuilder().AsCar("TE26 FOD").Build());

        Assert.False(created.IsSuccess);
        ConstraintAssert.Only(created.Violations, "RES-4");
    }

    [Fact]
    [Trait("Rule", "RES-4")]
    [Trait("Rule", "BOOK-3")]
    public void A_late_oversized_order_of_a_retired_item_lists_all_three_violations()
    {
        var created = Order(TestClock.Now.AddHours(2), headcount: 9, item: new CateringItemBuilder().Retired().Build());

        Assert.False(created.IsSuccess);
        ConstraintAssert.Exactly(created.Violations, "RES-4", "CON-2", "CON-5");
    }

    [Fact]
    [Trait("Rule", "RES-4")]
    public void An_order_is_cancelled_with_its_booking_and_stays_in_history()
    {
        var order = Order(TestClock.Now.AddDays(2)).Value;
        var at = TestClock.Now.AddHours(3);

        var cancelled = order.Cancel(at);

        Assert.Equal(CateringOrderStatus.Cancelled, cancelled.Status);
        Assert.Equal(at, cancelled.CancelledAt);
        Assert.Equal(order.Id, cancelled.Id);
        Assert.Equal(5, cancelled.Headcount);
    }

    [Fact]
    [Trait("Rule", "RES-4")]
    [Trait("Rule", "BOOK-5")]
    [Trait("Rule", "CON-2")]
    public void Moving_the_meeting_inside_the_catering_notice_fails_CON_2_on_the_change()
    {
        var order = Order(TestClock.Now.AddDays(2)).Value;

        var changed = order.Change(
            Room(), TestClock.Now.AddHours(20), new CateringItemBuilder().Build(), 5, "Two vegan", ConstraintSets.CateringDefaults(), TestClock.Now);

        Assert.False(changed.IsSuccess);
        ConstraintAssert.Only(changed.Violations, "CON-2");
    }

    [Fact]
    [Trait("Rule", "RES-4")]
    public void A_new_menu_item_is_active_with_its_name_and_description()
    {
        var created = CateringItem.Create(CateringItemBuilder.DefaultId, "Cheese board", "Three cheeses with crackers");

        Assert.True(created.IsSuccess);
        Assert.Equal(CateringItemBuilder.DefaultId, created.Value.Id);
        Assert.Equal("Cheese board", created.Value.Name);
        Assert.Equal("Three cheeses with crackers", created.Value.Description);
        Assert.False(created.Value.IsRetired);
    }

    [Fact]
    [Trait("Rule", "RES-4")]
    public void Updating_a_menu_item_replaces_its_name_and_description_and_keeps_its_id()
    {
        var updated = new CateringItemBuilder().Build().Update("Soup of the day", "One soup with sourdough");

        Assert.True(updated.IsSuccess);
        Assert.Equal(CateringItemBuilder.DefaultId, updated.Value.Id);
        Assert.Equal("Soup of the day", updated.Value.Name);
        Assert.Equal("One soup with sourdough", updated.Value.Description);
    }

    [Fact]
    [Trait("Rule", "RES-4")]
    public void Retiring_a_menu_item_keeps_it_but_marks_it_retired()
    {
        var retired = new CateringItemBuilder().Build().Retire();

        Assert.True(retired.IsSuccess);
        Assert.True(retired.Value.IsRetired);
        Assert.Equal("Soup and rolls", retired.Value.Name);
    }

    [Fact]
    [Trait("Rule", "RES-4")]
    public void Retiring_a_retired_menu_item_is_a_RES_4_conflict()
    {
        var retired = new CateringItemBuilder().Retired().Build().Retire();

        Assert.False(retired.IsSuccess);
        var violation = Assert.Single(retired.Violations);
        Assert.Equal("RES-4", violation.RuleId);
        Assert.Equal(ViolationKind.Conflict, violation.Kind);
    }

    [Fact]
    [Trait("Rule", "RES-4")]
    public void A_menu_item_s_name_key_is_trimmed_and_lower_cased()
    {
        Assert.Equal("cheese board", CateringItem.NormaliseName("  Cheese Board "));
    }
}
