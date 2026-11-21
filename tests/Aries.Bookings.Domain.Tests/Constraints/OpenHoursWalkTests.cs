using System.Diagnostics;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Constraints;
using Aries.Bookings.Domain.Tests.Builders;

namespace Aries.Bookings.Domain.Tests.Constraints;

/// <summary>
/// Finding F5/2 (CON-4, data-model C3): one CON-4 check costs about the same whatever the request's end is, so a
/// year-9999 end gets a prompt answer. A run of open time never lasts more than 7 days unless the window is open every
/// day all day, so the walk needs a fixed number of London days, not one per day up to the end. Each timed test warms
/// the check up on an ordinary slot first, then times the one call it asserts on.
/// </summary>
public sealed class OpenHoursWalkTests
{
    private static readonly TimeSpan Limit = TimeSpan.FromMilliseconds(100);

    /// <summary>Wednesday 25 Nov 2026 09:00 UTC (GMT), the day after <see cref="TestClock.Now"/>.</summary>
    private static readonly DateTimeOffset WednesdayMorning = new(2026, 11, 25, 9, 0, 0, TimeSpan.Zero);

    private static readonly DateTimeOffset Year9999 = new(9999, 12, 30, 0, 0, 0, TimeSpan.Zero);

    private static readonly IReadOnlySet<DayOfWeek> MondayToSaturday = new HashSet<DayOfWeek>
    {
        DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday, DayOfWeek.Saturday,
    };

    private static BookingRequest Slot(DateTimeOffset start, DateTimeOffset end) => new BookingRequestBuilder().From(start, end).Build();

    private static DateTimeOffset Utc(int year, int month, int day, int hour, int minute = 0) => new(year, month, day, hour, minute, 0, TimeSpan.Zero);

    /// <summary>Checks <paramref name="request"/> against <paramref name="set"/> once, timed, after one untimed warm-up on a one-hour slot.</summary>
    private static (IReadOnlyList<RuleViolation> Violations, TimeSpan Elapsed) TimedCheck(ConstraintSet set, BookingRequest request)
    {
        _ = set.Check(Slot(WednesdayMorning, WednesdayMorning.AddHours(1)));

        var watch = Stopwatch.StartNew();
        var violations = set.Check(request);
        watch.Stop();
        return (violations, watch.Elapsed);
    }

    /// <summary>F5-2.1: Mon–Fri 08:00–19:00, Wed 25/11/2026 09:00 to 30/12/9999 00:00 is CON-4 alone, in under 100 ms.</summary>
    [Fact]
    [Trait("Rule", "CON-4")]
    [Trait("Finding", "F5/2")]
    public void F5_2_1_A_year_9999_end_on_office_hours_is_exactly_one_CON_4_violation_in_under_100_ms()
    {
        var officeHours = ConstraintSets.Of(ConstraintSets.OfficeHours());

        var (violations, elapsed) = TimedCheck(officeHours, Slot(WednesdayMorning, Year9999));

        ConstraintAssert.Only(violations, "CON-4");
        Assert.True(
            elapsed < Limit,
            $"One CON-4 check of a year-9999 end took {elapsed.TotalMilliseconds:F0} ms; it must finish in under {Limit.TotalMilliseconds:F0} ms whatever the end is.");
    }

    /// <summary>F5-2.2: open every day 00:00 to midnight, the same range is inside one joined run, in under 100 ms.</summary>
    [Fact]
    [Trait("Rule", "CON-4")]
    [Trait("Finding", "F5/2")]
    public void F5_2_2_A_year_9999_end_on_a_window_open_every_day_all_day_passes_in_under_100_ms()
    {
        var allDay = ConstraintSets.Of(new AvailabilityWindow(ConstraintSets.EveryDay, new TimeOnly(0, 0), new TimeOnly(0, 0)));

        var (violations, elapsed) = TimedCheck(allDay, Slot(WednesdayMorning, Year9999));

        Assert.DoesNotContain(violations, violation => violation.RuleId == "CON-4");
        Assert.True(
            elapsed < Limit,
            $"One CON-4 check of a year-9999 end took {elapsed.TotalMilliseconds:F0} ms; it must finish in under {Limit.TotalMilliseconds:F0} ms whatever the end is.");
    }

    /// <summary>F5-2.3: Mon–Sat 00:00 to midnight, Mon 30/11/2026 00:00 to Sun 06/12/2026 00:00 is six joined days and passes.</summary>
    [Fact]
    [Trait("Rule", "CON-4")]
    [Trait("Finding", "F5/2")]
    public void F5_2_3_Monday_to_Saturday_all_day_from_Monday_00_00_to_Sunday_00_00_is_the_longest_run_and_passes()
    {
        var mondayToSaturday = ConstraintSets.Of(new AvailabilityWindow(MondayToSaturday, new TimeOnly(0, 0), new TimeOnly(0, 0)));

        Assert.Empty(mondayToSaturday.Check(Slot(Utc(2026, 11, 30, 0), Utc(2026, 12, 6, 0))));
    }

    /// <summary>F5-2.3: the same run, ending Sun 06/12/2026 00:15, runs 15 minutes into closed Sunday and fails CON-4 alone.</summary>
    [Fact]
    [Trait("Rule", "CON-4")]
    [Trait("Finding", "F5/2")]
    public void F5_2_3_Monday_to_Saturday_all_day_from_Monday_00_00_to_Sunday_00_15_fails_CON_4()
    {
        var mondayToSaturday = ConstraintSets.Of(new AvailabilityWindow(MondayToSaturday, new TimeOnly(0, 0), new TimeOnly(0, 0)));

        ConstraintAssert.Only(mondayToSaturday.Check(Slot(Utc(2026, 11, 30, 0), Utc(2026, 12, 6, 0, 15))), "CON-4");
    }
}
