using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Constraints;
using Aries.Bookings.Domain.Resources;
using Aries.Bookings.Domain.Tests.Builders;
using Aries.Bookings.Domain.Users;

namespace Aries.Bookings.Domain.Tests.Constraints;

/// <summary>
/// <see cref="Booking.Create(Guid, Resource, User, Guid, DateTimeOffset, DateTimeOffset, int?, string?, ConstraintSet, IReadOnlyList{Booking}, DateTimeOffset)"/>
/// under the effective set: CON-7's buffer sets <c>OccupiedUntil = End + BufferMinutes</c> and enters BOOK-1's range;
/// CON-9 starts the booking <c>Pending</c>; BOOK-10 checks the rules for the <b>for</b> user; BOOK-3 collects every
/// 422 rule (BOOK-2, RES-2, CON-1..8) together; BOOK-5 re-checks them on a change.
/// </summary>
public sealed class BookingUnderConstraintsTests
{
    private static readonly Guid NewId = new("0193b2c0-0000-7000-8000-000000000a11");
    private static readonly Guid ExistingId = new("0193b2c0-0000-7000-8000-000000000a12");
    private static readonly Guid AdminId = new("0193b2c0-0000-7000-8000-000000000a13");
    private static readonly Guid CarId = new("0193b2c0-0000-7000-8000-000000000a14");

    private static DateTimeOffset Tomorrow(int hour, int minute = 0) => new(2026, 11, 25, hour, minute, 0, TimeSpan.Zero);

    private static Resource Car() => new ResourceBuilder().WithId(CarId).AsCar("TE26 BUF").WithName("Test Estate").Build();

    private static User Driver() => new UserBuilder().WithFlags("driver").Build();

    private static Result<Booking> Book(
        Resource resource, User forUser, DateTimeOffset start, DateTimeOffset end, ConstraintSet rules, Guid? madeBy = null, int attendees = 2) =>
        Booking.Create(NewId, resource, forUser, madeBy ?? forUser.Id, start, end, attendees, "Site visit", rules, [], TestClock.Now);

    private static Booking ExistingCarBooking(int fromHour, int toHour, int bufferMinutes) =>
        new BookingBuilder().WithId(ExistingId).OnResource(CarId).From(Tomorrow(fromHour), Tomorrow(toHour)).WithBuffer(bufferMinutes).Build();

    [Fact]
    [Trait("Rule", "CON-7")]
    public void A_car_booking_under_a_30_min_buffer_holds_its_slot_until_30_min_after_it_ends()
    {
        var created = Book(Car(), Driver(), Tomorrow(10), Tomorrow(13), ConstraintSets.Of(new BookingBuffer(30)));

        Assert.True(created.IsSuccess);
        Assert.Equal(30, created.Value.BufferMinutes);
        Assert.Equal(Tomorrow(13), created.Value.End);
        Assert.Equal(Tomorrow(13, 30), created.Value.OccupiedUntil);
    }

    [Fact]
    [Trait("Rule", "CON-7")]
    public void A_booking_with_no_buffer_holds_its_slot_until_it_ends()
    {
        var created = Book(Car(), Driver(), Tomorrow(10), Tomorrow(13), ConstraintSet.None);

        Assert.True(created.IsSuccess);
        Assert.Equal(0, created.Value.BufferMinutes);
        Assert.Equal(Tomorrow(13), created.Value.OccupiedUntil);
    }

    [Fact]
    [Trait("Rule", "CON-7")]
    [Trait("Rule", "BOOK-1")]
    public void A_13_15_car_start_after_a_10_00_to_13_00_booking_with_a_30_min_buffer_clashes()
    {
        var existing = ExistingCarBooking(10, 13, 30);

        var created = Book(Car(), Driver(), Tomorrow(13, 15), Tomorrow(15), ConstraintSets.Of(new BookingBuffer(30)));

        Assert.True(created.IsSuccess);
        Assert.Equal(ExistingId, created.Value.FindClash([existing])?.Id);
    }

    [Fact]
    [Trait("Rule", "CON-7")]
    [Trait("Rule", "BOOK-1")]
    public void A_13_30_car_start_after_a_10_00_to_13_00_booking_with_a_30_min_buffer_does_not_clash()
    {
        var existing = ExistingCarBooking(10, 13, 30);

        var created = Book(Car(), Driver(), Tomorrow(13, 30), Tomorrow(15), ConstraintSets.Of(new BookingBuffer(30)));

        Assert.True(created.IsSuccess);
        Assert.Null(created.Value.FindClash([existing]));
    }

    [Fact]
    [Trait("Rule", "CON-7")]
    [Trait("Rule", "BOOK-1")]
    public void A_car_booked_first_that_ends_15_min_before_an_existing_one_clashes_through_its_own_buffer()
    {
        var existing = ExistingCarBooking(10, 12, 30);

        var created = Book(Car(), Driver(), Tomorrow(8), Tomorrow(9, 45), ConstraintSets.Of(new BookingBuffer(30)));

        Assert.True(created.IsSuccess);
        Assert.Equal(Tomorrow(10, 15), created.Value.OccupiedUntil);
        Assert.Equal(ExistingId, created.Value.FindClash([existing])?.Id);
    }

    [Fact]
    [Trait("Rule", "CON-7")]
    public void The_buffer_is_not_a_422_rule_on_its_own()
    {
        var request = new BookingRequestBuilder().On(Car()).For(Driver()).WithAttendees(2).Build();

        Assert.Empty(ConstraintSets.Of(new BookingBuffer(30)).Check(request));
    }

    [Fact]
    [Trait("Rule", "CON-9")]
    public void A_booking_on_a_resource_that_requires_approval_starts_Pending_and_holds_its_slot()
    {
        var created = Book(new ResourceBuilder().Build(), new UserBuilder().Build(), Tomorrow(10), Tomorrow(11), ConstraintSets.Of(new RequiresApproval()));

        Assert.True(created.IsSuccess);
        Assert.Equal(BookingStatus.Pending, created.Value.Status);
        Assert.True(created.Value.IsActive);
    }

    [Fact]
    [Trait("Rule", "CON-9")]
    public void A_booking_without_an_approval_rule_starts_Confirmed()
    {
        var created = Book(new ResourceBuilder().Build(), new UserBuilder().Build(), Tomorrow(10), Tomorrow(11), ConstraintSets.RoomDefaults());

        Assert.True(created.IsSuccess);
        Assert.Equal(BookingStatus.Confirmed, created.Value.Status);
    }

    [Fact]
    [Trait("Rule", "BOOK-10")]
    [Trait("Rule", "CON-6")]
    public void An_admin_without_the_driver_flag_books_a_car_for_a_driver_and_the_rules_apply_to_the_driver()
    {
        var driver = Driver();

        var created = Book(Car(), driver, Tomorrow(10), Tomorrow(12), ConstraintSets.Of(new WhoMayBook(null, "driver")), madeBy: AdminId);

        Assert.True(created.IsSuccess);
        Assert.Equal(driver.Id, created.Value.ForUserId);
        Assert.Equal(AdminId, created.Value.MadeByUserId);
    }

    [Fact]
    [Trait("Rule", "BOOK-10")]
    [Trait("Rule", "CON-6")]
    public void An_admin_booking_a_car_for_a_non_driver_fails_CON_6_for_the_for_user()
    {
        var created = Book(Car(), new UserBuilder().Build(), Tomorrow(10), Tomorrow(12), ConstraintSets.Of(new WhoMayBook(null, "driver")), madeBy: AdminId);

        Assert.False(created.IsSuccess);
        ConstraintAssert.Only(created.Violations, "CON-6");
    }

    [Fact]
    [Trait("Rule", "BOOK-3")]
    public void One_booking_breaking_CON_1_CON_3_and_CON_5_returns_all_three_violations_in_rule_order()
    {
        var farAndLong = TestClock.Now.AddDays(61);
        var request = new BookingRequestBuilder().From(farAndLong, farAndLong.AddHours(5)).WithAttendees(7).Build();

        var violations = ConstraintSets.Of(new MaxDuration(240), new Horizon(60)).Check(request);

        ConstraintAssert.Exactly(violations, "CON-1", "CON-3", "CON-5");
    }

    [Fact]
    [Trait("Rule", "BOOK-3")]
    public void Create_collects_BOOK_2_RES_2_and_the_constraints_together()
    {
        var retired = new ResourceBuilder().Retired(new DateTimeOffset(2026, 11, 2, 12, 0, 0, TimeSpan.Zero)).Build();

        var created = Booking.Create(
            NewId, retired, new UserBuilder().Build(), new UserBuilder().Build().Id, Tomorrow(10, 5), Tomorrow(15), 7, "Offsite",
            ConstraintSets.RoomDefaults(), [], TestClock.Now);

        Assert.False(created.IsSuccess);
        ConstraintAssert.Exactly(created.Violations, "RES-2", "CON-1", "CON-5", "BOOK-2");
    }

    [Fact]
    [Trait("Rule", "BOOK-3")]
    [Trait("Rule", "CON-1")]
    [Trait("Rule", "CON-4")]
    public void A_booking_breaking_CON_1_and_CON_4_at_once_returns_both()
    {
        var created = Book(new ResourceBuilder().Build(), new UserBuilder().Build(), Tomorrow(16), Tomorrow(21), ConstraintSets.RoomDefaults(), attendees: 4);

        Assert.False(created.IsSuccess);
        ConstraintAssert.Exactly(created.Violations, "CON-1", "CON-4");
    }

    [Fact]
    [Trait("Rule", "BOOK-5")]
    [Trait("Rule", "BOOK-3")]
    public void A_change_to_5_h_is_re_checked_as_if_new_and_fails_CON_1()
    {
        var booking = new BookingBuilder().Build();
        var room = new ResourceBuilder().Build();

        var changed = booking.Change(room, new UserBuilder().Build(), Tomorrow(10), Tomorrow(15), 4, "Design review", ConstraintSets.RoomDefaults(), [], TestClock.Now);

        Assert.False(changed.IsSuccess);
        ConstraintAssert.Only(changed.Violations, "CON-1");
    }

    [Fact]
    [Trait("Rule", "BOOK-5")]
    [Trait("Rule", "CON-7")]
    public void A_rescheduled_car_booking_takes_the_buffer_in_force_at_the_change()
    {
        var booking = ExistingCarBooking(10, 12, 0);

        var changed = booking.Change(Car(), Driver(), Tomorrow(14), Tomorrow(16), 2, "Site visit", ConstraintSets.Of(new BookingBuffer(30)), [], TestClock.Now);

        Assert.True(changed.IsSuccess);
        Assert.Equal(30, changed.Value.BufferMinutes);
        Assert.Equal(Tomorrow(16, 30), changed.Value.OccupiedUntil);
    }

    [Fact]
    [Trait("Rule", "BOOK-5")]
    [Trait("Rule", "CON-8")]
    public void A_change_at_the_quota_does_not_count_the_booking_against_itself()
    {
        var mine = new BookingBuilder().WithId(ExistingId).OnResource(CarId).From(Tomorrow(10), Tomorrow(12)).Build();
        var other = new BookingBuilder().WithId(NewId).OnResource(CarId).From(Tomorrow(14), Tomorrow(15)).Build();

        var changed = mine.Change(Car(), Driver(), Tomorrow(9), Tomorrow(12), 2, "Site visit", ConstraintSets.Of(new Quota(2)), [mine, other], TestClock.Now);

        Assert.True(changed.IsSuccess);
    }
}
