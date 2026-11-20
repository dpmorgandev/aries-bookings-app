using Aries.Bookings.Domain.Constraints;
using Aries.Bookings.Domain.Tests.Builders;
using Aries.Bookings.Domain.Users;

namespace Aries.Bookings.Domain.Tests.Constraints;

/// <summary>
/// CON-5 (<c>attendees ≤ seats</c>, from the resource, so any set checks it) and CON-6 (the <b>for</b> user has an
/// allowed role and carries the flag) at their boundaries (testing C4). Each row its own test.
/// </summary>
public sealed class CapacityAndWhoMayBookTests
{
    private static User Member(params string[] flags) => new UserBuilder().WithFlags(flags).Build();

    private static BookingRequest CarFor(User user) =>
        new BookingRequestBuilder().On(new ResourceBuilder().AsCar("TE26 HAT").WithName("Test Hatch").Build()).WithAttendees(2).For(user).Build();

    [Fact]
    [Trait("Rule", "CON-5")]
    public void Attendees_equal_to_the_room_s_6_seats_pass()
    {
        Assert.Empty(ConstraintSet.None.Check(new BookingRequestBuilder().WithAttendees(6).Build()));
    }

    [Fact]
    [Trait("Rule", "CON-5")]
    public void Attendees_one_under_the_seats_pass()
    {
        Assert.Empty(ConstraintSet.None.Check(new BookingRequestBuilder().WithAttendees(5).Build()));
    }

    [Fact]
    [Trait("Rule", "CON-5")]
    public void Attendees_one_over_the_room_s_6_seats_fail_CON_5()
    {
        ConstraintAssert.Only(ConstraintSet.None.Check(new BookingRequestBuilder().WithAttendees(7).Build()), "CON-5");
    }

    [Fact]
    [Trait("Rule", "CON-5")]
    public void Five_passengers_in_a_4_seat_car_fail_CON_5()
    {
        var car = new ResourceBuilder().AsCar("TE26 HAT").Build();

        ConstraintAssert.Only(ConstraintSet.None.Check(new BookingRequestBuilder().On(car).WithAttendees(5).Build()), "CON-5");
    }

    [Fact]
    [Trait("Rule", "CON-6")]
    public void A_Member_without_the_driver_flag_booking_a_car_fails_CON_6()
    {
        ConstraintAssert.Only(ConstraintSets.Of(new WhoMayBook(null, "driver")).Check(CarFor(Member())), "CON-6");
    }

    [Fact]
    [Trait("Rule", "CON-6")]
    public void A_Member_with_the_driver_flag_booking_a_car_passes()
    {
        Assert.Empty(ConstraintSets.Of(new WhoMayBook(null, "driver")).Check(CarFor(Member("driver"))));
    }

    [Fact]
    [Trait("Rule", "CON-6")]
    public void A_Member_with_only_another_flag_fails_CON_6()
    {
        ConstraintAssert.Only(ConstraintSets.Of(new WhoMayBook(null, "driver")).Check(CarFor(Member("demo"))), "CON-6");
    }

    [Fact]
    [Trait("Rule", "CON-6")]
    public void A_Member_on_a_resource_only_admins_may_book_fails_CON_6()
    {
        var adminsOnly = ConstraintSets.Of(new WhoMayBook(new HashSet<Role> { Role.Admin }, null));

        ConstraintAssert.Only(adminsOnly.Check(new BookingRequestBuilder().For(Member()).Build()), "CON-6");
    }

    [Fact]
    [Trait("Rule", "CON-6")]
    public void An_Admin_on_a_resource_only_admins_may_book_passes()
    {
        var adminsOnly = ConstraintSets.Of(new WhoMayBook(new HashSet<Role> { Role.Admin }, null));
        var admin = new UserBuilder().WithRole(Role.Admin).Build();

        Assert.Empty(adminsOnly.Check(new BookingRequestBuilder().For(admin).Build()));
    }

    [Fact]
    [Trait("Rule", "CON-6")]
    public void An_Admin_with_the_role_but_not_the_flag_fails_when_both_are_required()
    {
        var adminDrivers = ConstraintSets.Of(new WhoMayBook(new HashSet<Role> { Role.Admin }, "driver"));
        var admin = new UserBuilder().WithRole(Role.Admin).Build();

        ConstraintAssert.Only(adminDrivers.Check(CarFor(admin)), "CON-6");
    }

    [Fact]
    [Trait("Rule", "CON-6")]
    public void A_non_driver_on_a_drivers_only_car_is_told_who_may_book_and_how_to_fix_it()
    {
        var violation = ConstraintAssert.Only(ConstraintSets.Of(new WhoMayBook(null, "driver")).Check(CarFor(Member())), "CON-6");

        Assert.Equal(
            "Test Hatch can be booked by drivers only, and Rowan Pike is not marked as a driver. Ask an admin to mark you as a driver, or book a room.",
            violation.Message);
    }
}
