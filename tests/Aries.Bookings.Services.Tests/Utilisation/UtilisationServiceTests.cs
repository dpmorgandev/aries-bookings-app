using Aries.Bookings.Domain.Audit;
using Aries.Bookings.Domain.Constraints;
using Aries.Bookings.Domain.Resources;
using Aries.Bookings.Domain.Users;
using Aries.Bookings.Services.Tests.Builders;
using Aries.Bookings.Services.Tests.Constraints;
using Aries.Bookings.Services.Tests.Support;

namespace Aries.Bookings.Services.Tests.Utilisation;

/// <summary>
/// The utilisation use cases over fake ports (api-contract C8.7, data-model C9): the London dates become one UTC period,
/// the booking rows are read with <b>one</b> load for every resource asked, a resource's own CON-4 window replaces its
/// type's, and a range over 366 days (or ending before it starts) is refused before anything is read (lesson F5/2: no
/// per-day work bounded by a client's range). The week asked is Mon 7 to Sun 13 Jun 2027, in BST.
/// </summary>
public sealed class UtilisationServiceTests
{
    private static readonly Guid LarchId = new("0193b2c0-0000-7000-8000-000000000661");
    private static readonly Guid RowanId = new("0193b2c0-0000-7000-8000-000000000662");
    private static readonly Guid EstateId = new("0193b2c0-0000-7000-8000-000000000663");

    private static readonly DateOnly WeekFrom = new(2027, 6, 7);
    private static readonly DateOnly WeekTo = new(2027, 6, 13);

    /// <summary>London's 7 Jun 2027 00:00 (BST) and the midnight after 13 Jun: the week's UTC period.</summary>
    private static readonly DateTimeOffset PeriodFrom = new(2027, 6, 6, 23, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset PeriodTo = new(2027, 6, 13, 23, 0, 0, TimeSpan.Zero);

    private static readonly Actor Admin = new(ServiceHarness.AdminId, Role.Admin, Channel.Ui, null);

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static DateTimeOffset Utc(int day, int hour) => new(2027, 6, day, hour, 0, 0, TimeSpan.Zero);

    private static Resource Larch() => new ResourceBuilder().WithId(LarchId).WithName("Larch Hall").WithSeats(8).Build();

    private static Resource Rowan() => new ResourceBuilder().WithId(RowanId).WithName("Rowan Hall").WithSeats(4).Build();

    private static Resource Estate() => new ResourceBuilder().WithId(EstateId).WithName("Test Estate Car").AsCar("TE27 UTL").Build();

    /// <summary>
    /// Larch booked Mon and Tue 09:00–13:00 London (08:00Z–12:00Z), 8 h; Rowan Mon 09:00–11:00 London, 2 h, and a
    /// cancelled Wed 4 h; the car one trip. The type defaults are the seed's (rooms Mon–Fri 08:00–19:00, 55 h a week).
    /// </summary>
    private static ServiceHarness World()
    {
        var harness = new ServiceHarness(
            BookingPeople.Users(),
            [Larch(), Rowan(), Estate()],
            [
                new BookingBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000671")).OnResource(LarchId).From(Utc(7, 8), Utc(7, 12)).Build(),
                new BookingBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000672")).OnResource(LarchId).From(Utc(8, 8), Utc(8, 12)).Build(),
                new BookingBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000673")).OnResource(RowanId).From(Utc(7, 8), Utc(7, 10)).Build(),
                new BookingBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000674")).OnResource(RowanId).From(Utc(9, 8), Utc(9, 12))
                    .Cancelled(BookingPeople.MemberId, Utc(1, 9), "Client postponed").Build(),
                new BookingBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000675")).OnResource(EstateId).From(Utc(8, 8), Utc(8, 14)).Build(),
            ]);
        harness.Constraints.ForType("Room", ConstraintWorld.RoomDefaults()).ForType("Car", ConstraintWorld.CarDefaults());
        return harness;
    }

    private static UtilisationService Service(ServiceHarness harness) => new(harness.Resources, harness.Constraints, harness.Bookings);

    private static UtilisationQuery Week(string? type = "Room", Guid? resourceId = null) => new(WeekFrom, WeekTo, type, resourceId);

    [Fact]
    [Trait("Rule", "UTIL-1")]
    public async Task A_room_week_in_BST_is_read_with_one_load_for_its_London_dates_in_UTC()
    {
        var harness = World();

        var result = await Service(harness).GetAsync(Admin, Week(), Ct);

        Assert.True(result.IsSuccess);
        var load = Assert.Single(harness.Bookings.ConfirmedLoads);
        Assert.Equal(PeriodFrom, load.From);
        Assert.Equal(PeriodTo, load.To);
        Assert.Equal(new[] { LarchId, RowanId }.Order(), load.ResourceIds);
    }

    [Fact]
    [Trait("Rule", "UTIL-1")]
    public async Task Each_room_reports_its_available_and_booked_hours_with_cancelled_hours_left_out()
    {
        var harness = World();

        var result = await Service(harness).GetAsync(Admin, Week(), Ct);

        Assert.True(result.IsSuccess);
        var larch = Assert.Single(result.Value, report => report.Resource.Id == LarchId);
        Assert.Equal(55.0, larch.AvailableHours);
        Assert.Equal(8.0, larch.BookedHours);
        Assert.Equal(0.145, larch.Utilisation!.Value, 3);
        var rowan = Assert.Single(result.Value, report => report.Resource.Id == RowanId);
        Assert.Equal(2.0, rowan.BookedHours);
        Assert.Equal(1, rowan.BookingCount);
        Assert.DoesNotContain(result.Value, report => report.Resource.Id == EstateId);
    }

    [Fact]
    [Trait("Rule", "UTIL-1")]
    public async Task Without_a_type_the_rooms_and_the_car_are_read_in_the_same_one_load()
    {
        var harness = World();

        var result = await Service(harness).GetAsync(Admin, Week(type: null), Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal(new[] { LarchId, RowanId, EstateId }.Order(), result.Value.Select(report => report.Resource.Id).Order());
        var load = Assert.Single(harness.Bookings.ConfirmedLoads);
        Assert.Equal(new[] { LarchId, RowanId, EstateId }.Order(), load.ResourceIds);
        var estate = Assert.Single(result.Value, report => report.Resource.Id == EstateId);
        Assert.Equal(168.0, estate.AvailableHours);
        Assert.Equal(6.0, estate.BookedHours);
    }

    [Fact]
    [Trait("Rule", "UTIL-1")]
    public async Task A_rooms_own_CON_4_window_replaces_the_room_types_default()
    {
        var harness = World();
        harness.Constraints.ForResource(
            LarchId, ConstraintWorld.Set(new AvailabilityWindow(ConstraintWorld.Weekdays, new TimeOnly(9, 0), new TimeOnly(17, 0))));

        var result = await Service(harness).GetAsync(Admin, Week(), Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal(40.0, Assert.Single(result.Value, report => report.Resource.Id == LarchId).AvailableHours);
        Assert.Equal(55.0, Assert.Single(result.Value, report => report.Resource.Id == RowanId).AvailableHours);
    }

    [Fact]
    [Trait("Rule", "UTIL-1")]
    public async Task A_resourceId_reports_that_resource_alone()
    {
        var harness = World();

        var result = await Service(harness).GetAsync(Admin, Week(type: null, resourceId: RowanId), Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal(RowanId, Assert.Single(result.Value).Resource.Id);
        Assert.Equal([RowanId], Assert.Single(harness.Bookings.ConfirmedLoads).ResourceIds);
    }

    [Fact]
    [Trait("Rule", "UTIL-1")]
    public async Task A_range_of_366_London_dates_is_read()
    {
        var harness = World();

        var result = await Service(harness).GetAsync(Admin, new UtilisationQuery(new DateOnly(2026, 1, 1), new DateOnly(2027, 1, 1), "Room", null), Ct);

        Assert.True(result.IsSuccess);
        var load = Assert.Single(harness.Bookings.ConfirmedLoads);
        Assert.Equal(new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero), load.From);
        Assert.Equal(new DateTimeOffset(2027, 1, 2, 0, 0, 0, TimeSpan.Zero), load.To);
    }

    [Fact]
    [Trait("Rule", "UTIL-1")]
    public async Task A_range_of_367_London_dates_is_refused_and_nothing_is_read()
    {
        var harness = World();

        var result = await Service(harness).GetAsync(Admin, new UtilisationQuery(new DateOnly(2025, 12, 31), new DateOnly(2027, 1, 1), "Room", null), Ct);

        Assert.False(result.IsSuccess);
        Assert.Equal("UTIL-1", Assert.Single(result.Violations).RuleId);
        Assert.Empty(harness.Bookings.ConfirmedLoads);
    }

    [Fact]
    [Trait("Rule", "UTIL-1")]
    public async Task A_range_ending_in_9999_is_refused_at_once_and_nothing_is_read()
    {
        var harness = World();

        var result = await Service(harness).GetAsync(Admin, new UtilisationQuery(new DateOnly(2026, 11, 24), new DateOnly(9999, 12, 30), null, null), Ct);

        Assert.False(result.IsSuccess);
        Assert.Equal("UTIL-1", Assert.Single(result.Violations).RuleId);
        Assert.Empty(harness.Bookings.ConfirmedLoads);
    }

    [Fact]
    [Trait("Rule", "UTIL-1")]
    public async Task A_to_date_before_the_from_date_is_refused_and_nothing_is_read()
    {
        var harness = World();

        var result = await Service(harness).GetAsync(Admin, new UtilisationQuery(WeekTo, WeekFrom, "Room", null), Ct);

        Assert.False(result.IsSuccess);
        Assert.Equal("UTIL-1", Assert.Single(result.Violations).RuleId);
        Assert.Empty(harness.Bookings.ConfirmedLoads);
    }

    [Fact]
    [Trait("Rule", "UTIL-3")]
    public async Task Insights_read_the_bookings_once_and_rank_the_rooms_by_utilisation()
    {
        var harness = World();

        var result = await Service(harness).GetInsightsAsync(Admin, Week(), Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal([LarchId, RowanId], result.Value.MostUsed.Select(report => report.Resource.Id));
        Assert.Equal([RowanId, LarchId], result.Value.LeastUsed.Select(report => report.Resource.Id));
        var load = Assert.Single(harness.Bookings.ConfirmedLoads);
        Assert.Equal(PeriodFrom, load.From);
        Assert.Equal(PeriodTo, load.To);
    }

    [Fact]
    [Trait("Rule", "UTIL-3")]
    public async Task Insights_bucket_the_peak_hours_in_London_time()
    {
        var harness = World();

        var result = await Service(harness).GetInsightsAsync(Admin, Week(), Ct);

        Assert.True(result.IsSuccess);
        // Mon 09:00–13:00 London on Larch plus 09:00–11:00 on Rowan: 2 booked hours at Monday 09:00.
        Assert.Equal(2.0, Assert.Single(result.Value.PeakHours, peak => peak.Day == DayOfWeek.Monday && peak.Hour == 9).BookedHours);
    }

    [Fact]
    [Trait("Rule", "UTIL-3")]
    public async Task Insights_over_367_London_dates_are_refused_and_nothing_is_read()
    {
        var harness = World();

        var result = await Service(harness).GetInsightsAsync(Admin, new UtilisationQuery(new DateOnly(2025, 12, 31), new DateOnly(2027, 1, 1), "Room", null), Ct);

        Assert.False(result.IsSuccess);
        Assert.Equal("UTIL-3", Assert.Single(result.Violations).RuleId);
        Assert.Empty(harness.Bookings.ConfirmedLoads);
    }
}
