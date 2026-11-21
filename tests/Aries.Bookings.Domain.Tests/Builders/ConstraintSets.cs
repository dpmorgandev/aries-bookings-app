using Aries.Bookings.Domain.Constraints;

namespace Aries.Bookings.Domain.Tests.Builders;

/// <summary>
/// Constraint sets built through <see cref="ConstraintSet.Create"/>, as Services would. The type defaults mirror
/// data-model C10's seed (rooms 4 h, 60 days, Mon–Fri 08:00–19:00; cars 3 days, 60 days, drivers, 30 min, 2; catering
/// 24 h), so a boundary test reads as the rule's own example.
/// </summary>
public static class ConstraintSets
{
    public static readonly IReadOnlySet<DayOfWeek> Weekdays =
        new HashSet<DayOfWeek> { DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday };

    public static readonly IReadOnlySet<DayOfWeek> EveryDay =
        new HashSet<DayOfWeek>(Enum.GetValues<DayOfWeek>());

    /// <summary>Mon–Fri 08:00–19:00, the rooms' window (CON-4).</summary>
    public static AvailabilityWindow OfficeHours() => new(Weekdays, new TimeOnly(8, 0), new TimeOnly(19, 0));

    public static ConstraintSet Of(params Constraint[] constraints)
    {
        var created = ConstraintSet.Create(constraints);
        Assert.True(created.IsSuccess, $"A valid set was refused: {string.Join("; ", created.Violations.Select(violation => violation.Message))}");
        return created.Value;
    }

    public static ConstraintSet RoomDefaults() => Of(new MaxDuration(240), new Horizon(60), OfficeHours());

    public static ConstraintSet CarDefaults() => Of(
        new MaxDuration(4320), new Horizon(60), new WhoMayBook(null, "driver"), new BookingBuffer(30), new Quota(2));

    public static ConstraintSet CateringDefaults() => Of(new MinNotice(1440));
}
