using Aries.Bookings.Domain.Audit;
using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Domain.Constraints;
using Aries.Bookings.Domain.Users;
using Aries.Bookings.Services.Tests.Bookings;
using Aries.Bookings.Services.Tests.Builders;
using Aries.Bookings.Services.Tests.Support;

namespace Aries.Bookings.Services.Tests.Constraints;

/// <summary>
/// F5's world: <see cref="BookingWorld"/>'s rooms and car, <see cref="BookingPeople"/>'s Members plus a driver, and
/// the seed's type defaults (data-model C10): rooms 4 h, 60 days, Mon–Fri 08:00–19:00; cars 3 days, 60 days, drivers
/// only, 30 min buffer, 2 each; catering 24 h. Tomorrow is Wed 25 Nov 2026 (GMT).
/// </summary>
public static class ConstraintWorld
{
    public static readonly Guid DriverId = new("0193b2c0-0000-7000-8000-000000000513");
    public static readonly Guid SecondCarId = new("0193b2c0-0000-7000-8000-000000000206");
    public static readonly Guid SandwichesId = new("0193b2c0-0000-7000-8000-000000000301");
    public static readonly Guid RetiredItemId = new("0193b2c0-0000-7000-8000-000000000302");

    public static readonly IReadOnlySet<DayOfWeek> Weekdays =
        new HashSet<DayOfWeek> { DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday };

    /// <summary>A Member who carries the driver flag (CON-6), calling from the web app.</summary>
    public static Actor Driver { get; } = new(DriverId, Role.Member, Channel.Ui, null);

    public static ConstraintSet Set(params Constraint[] constraints)
    {
        var created = ConstraintSet.Create(constraints);
        Assert.True(created.IsSuccess, "A valid constraint set was refused.");
        return created.Value;
    }

    public static ConstraintSet RoomDefaults() =>
        Set(new MaxDuration(240), new Horizon(60), new AvailabilityWindow(Weekdays, new TimeOnly(8, 0), new TimeOnly(19, 0)));

    public static ConstraintSet CarDefaults() =>
        Set(new MaxDuration(4320), new Horizon(60), new WhoMayBook(null, "driver"), new BookingBuffer(30), new Quota(2));

    public static ConstraintSet CateringDefaults() => Set(new MinNotice(1440));

    public static Domain.Resources.Resource SecondCar() =>
        new ResourceBuilder().WithId(SecondCarId).WithName("Test Estate").AsCar("TE26 EST").Build();

    public static CateringItem Sandwiches() => CateringItem.Restore(SandwichesId, "Club sandwiches", "Mixed club sandwiches", false);

    public static CateringItem RetiredItem() => CateringItem.Restore(RetiredItemId, "Fruit skewers", "Seasonal fruit on sticks", true);

    /// <summary>The world with the type defaults, the menu, and these bookings already stored.</summary>
    public static ServiceHarness Harness(params Booking[] bookings)
    {
        User[] users =
        [
            .. BookingPeople.Users(),
            new UserBuilder().WithId(DriverId).WithName("Sol Reyes").WithEmail("sol.reyes@example.org").WithFlags("driver").Build(),
        ];
        var harness = new ServiceHarness(users, [.. BookingWorld.All(), SecondCar()], bookings);
        harness.Constraints.ForType("Room", RoomDefaults()).ForType("Car", CarDefaults()).ForType("Catering", CateringDefaults());
        harness.CateringItems.With(Sandwiches(), RetiredItem());
        return harness;
    }

    /// <summary>An active booking for <paramref name="forUserId"/> on <paramref name="resourceId"/>, stored before the use case.</summary>
    public static Booking Held(Guid id, Guid resourceId, Guid forUserId, DateTimeOffset start, DateTimeOffset end, int bufferMinutes = 0) =>
        new BookingBuilder().WithId(id).OnResource(resourceId).From(start, end).For(forUserId).WithAttendees(2).WithBuffer(bufferMinutes).Build();

    /// <summary>A day of next week (Mon 30 Nov 2026 is day 30), at an hour, UTC = London (GMT).</summary>
    public static DateTimeOffset Day(int day, int hour, int minute = 0) =>
        day <= 30 ? new(2026, 11, day, hour, minute, 0, TimeSpan.Zero) : new(2026, 12, day - 30, hour, minute, 0, TimeSpan.Zero);
}
