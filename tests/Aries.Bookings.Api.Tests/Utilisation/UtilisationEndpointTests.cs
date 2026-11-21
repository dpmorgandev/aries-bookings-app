using System.Net;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Utilisation;

/// <summary>
/// <c>GET /api/utilisation?from=&amp;to=&amp;type=&amp;resourceId=</c> and <c>GET /api/utilisation/insights</c> on real
/// Postgres (UTIL-1, UTIL-3, UTIL-4; api-contract C8.7, data-model C9). Admin only. The week is Mon 16 to Sun 22 Nov 2026
/// (GMT); the rooms carry the seed's Mon–Fri 08:00–19:00 default (55 h), the car none (168 h). Every number is a literal.
/// </summary>
public sealed class UtilisationEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const int Class = 81;
    private const string From = "2026-11-16";
    private const string To = "2026-11-22";

    private static readonly SemaphoreSlim SeedGate = new(1, 1);
    private static World? world;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Guid Id(int n) => BookingApi.Id(Class, n);

    /// <summary>A day of the week of 16 Nov 2026 at a UTC time, which is London's in GMT.</summary>
    private static DateTimeOffset Nov(int day, int hour, int minute = 0) => new(2026, 11, day, hour, minute, 0, TimeSpan.Zero);

    private sealed record World(ApiFactory Factory, TestResource Board, TestResource Larch, TestResource Rowan, TestResource Elm, TestResource Estate);

    /// <summary>
    /// Board (12 seats) Mon–Fri 08:00–13:30 for 3: 27.5 h, 0.5, seats 0.25. Larch (12) Mon–Thu 08:00–12:00 and Fri
    /// 08:00–14:00 for 2: 22 h, 0.4, seats 0.167, plus a cancelled Mon 14:00–18:00 and a pending Tue 14:00–16:00 that
    /// don't count. Rowan (4) Mon 10:00–11:00 for 3 and a block all Wednesday: 1 h of 44, 0.023, seats 0.75. Elm (6)
    /// nothing. The car Estate (5) Tue 09:00–13:00 for 2 with a 30 min buffer: 4 h of 168, 0.024, seats 0.4.
    /// </summary>
    private async Task<World> WorldAsync()
    {
        await SeedGate.WaitAsync(Ct);
        try
        {
            if (world?.Factory == factory)
            {
                return world;
            }

            await factory.AssertTableExistsAsync("bookings", Ct);
            await ConstraintRows.InsertSeedTypeDefaultsAsync(factory, Ct);
            var booker = await BookingApi.InsertMemberAsync(factory, Ct);
            var blocker = await BookingApi.InsertMemberAsync(factory, Ct);
            var board = await BookingApi.InsertRoomAsync(factory, Id(1), "Util Board", 12, null, Ct);
            var larch = await BookingApi.InsertRoomAsync(factory, Id(2), "Util Larch", 12, null, Ct);
            var rowan = await BookingApi.InsertRoomAsync(factory, Id(3), "Util Rowan", 4, null, Ct);
            var elm = await BookingApi.InsertRoomAsync(factory, Id(4), "Util Elm", 6, null, Ct);
            var estate = new TestResourceBuilder().WithId(Id(5)).WithName("Util Estate").AsCar("TE81 UTL", 5).Build();
            await factory.InsertResourceAsync(estate, Ct);

            var n = 10;
            TestBookingBuilder Row(TestResource resource, DateTimeOffset start, DateTimeOffset end) =>
                new TestBookingBuilder().WithId(Id(++n)).OnResource(resource.Id).From(start, end).For(booker.Id).WithTitle("Utilisation row");

            List<TestBooking> rows = [];
            foreach (var day in new[] { 16, 17, 18, 19, 20 })
            {
                rows.Add(Row(board, Nov(day, 8), Nov(day, 13, 30)).WithAttendees(3, 12).Build());
                rows.Add(Row(larch, Nov(day, 8), Nov(day, day == 20 ? 14 : 12)).WithAttendees(2, 12).Build());
            }

            rows.Add(Row(larch, Nov(16, 14), Nov(16, 18)).WithAttendees(2, 12).Cancelled(booker.Id, Nov(13, 9), "Meeting moved online").Build());
            rows.Add(Row(larch, Nov(17, 14), Nov(17, 16)).WithAttendees(2, 12).WithStatus("Pending").Build());
            rows.Add(Row(rowan, Nov(16, 10), Nov(16, 11)).WithAttendees(3, 4).Build());
            rows.Add(new TestBookingBuilder().WithId(Id(++n)).OnResource(rowan.Id).From(Nov(18, 8), Nov(18, 19)).AsBlock(blocker.Id, "Refit: new carpet").Build());
            rows.Add(Row(estate, Nov(17, 9), Nov(17, 13)).WithBuffer(30).WithAttendees(2, 5).Build());
            foreach (var row in rows)
            {
                await BookingRows.InsertAsync(factory, row, Ct);
            }

            world = new World(factory, board, larch, rowan, elm, estate);
            return world;
        }
        finally
        {
            SeedGate.Release();
        }
    }

    private async Task<IReadOnlyList<WireUtilisationRow>> AdminReadAsync(string path)
    {
        await WorldAsync();
        var admin = await factory.SharedAdminAsync();
        return await UtilisationApi.ReadAsync(admin.Client, path, Ct);
    }

    [Fact]
    [Trait("Rule", "UTIL-1")]
    public async Task Twenty_two_booked_hours_in_Larchs_55_hour_week_read_as_0_4_with_the_cancelled_and_pending_hours_left_out()
    {
        var w = await WorldAsync();

        var rows = await AdminReadAsync(UtilisationApi.Path(From, To, "Room"));

        UtilisationApi.AssertRow(Assert.Single(rows, row => row.ResourceId == w.Larch.Id), w.Larch.Id, "Util Larch", "Room", 55, 22, 0.4, 0.167, 5);
    }

    [Fact]
    [Trait("Rule", "UTIL-1")]
    [Trait("Rule", "UTIL-4")]
    public async Task Board_booked_27_5_of_55_hours_for_3_in_12_seats_reads_as_0_5_and_seats_0_25()
    {
        var w = await WorldAsync();

        var rows = await AdminReadAsync(UtilisationApi.Path(From, To, "Room"));

        UtilisationApi.AssertRow(Assert.Single(rows, row => row.ResourceId == w.Board.Id), w.Board.Id, "Util Board", "Room", 55, 27.5, 0.5, 0.25, 5);
    }

    [Fact]
    [Trait("Rule", "UTIL-1")]
    [Trait("Rule", "RES-5")]
    public async Task Rowans_block_comes_off_its_available_hours_and_the_ratio_is_rounded_to_3_dp()
    {
        var w = await WorldAsync();

        var rows = await AdminReadAsync(UtilisationApi.Path(From, To, "Room"));

        UtilisationApi.AssertRow(Assert.Single(rows, row => row.ResourceId == w.Rowan.Id), w.Rowan.Id, "Util Rowan", "Room", 44, 1, 0.023, 0.75, 1);
    }

    [Fact]
    [Trait("Rule", "UTIL-1")]
    [Trait("Rule", "UTIL-4")]
    public async Task A_room_with_no_bookings_reads_as_0_with_a_null_seatUtilisation()
    {
        var w = await WorldAsync();

        var rows = await AdminReadAsync(UtilisationApi.Path(From, To, "Room"));

        UtilisationApi.AssertRow(Assert.Single(rows, row => row.ResourceId == w.Elm.Id), w.Elm.Id, "Util Elm", "Room", 55, 0, 0, null, 0);
    }

    [Fact]
    [Trait("Rule", "UTIL-1")]
    public async Task Type_Room_lists_every_room_and_no_car()
    {
        var w = await WorldAsync();

        var rows = await AdminReadAsync(UtilisationApi.Path(From, To, "Room"));

        Assert.Equal(new[] { w.Board.Id, w.Larch.Id, w.Rowan.Id, w.Elm.Id }.Order(), rows.Select(row => row.ResourceId).Order());
    }

    [Fact]
    [Trait("Rule", "UTIL-1")]
    [Trait("Rule", "CON-7")]
    public async Task Type_Car_reads_the_cars_whole_week_as_open_with_its_buffer_left_out()
    {
        var w = await WorldAsync();

        var rows = await AdminReadAsync(UtilisationApi.Path(From, To, "Car"));

        UtilisationApi.AssertRow(Assert.Single(rows), w.Estate.Id, "Util Estate", "Car", 168, 4, 0.024, 0.4, 1);
    }

    [Fact]
    [Trait("Rule", "UTIL-1")]
    public async Task Without_a_type_the_rooms_and_the_car_are_listed()
    {
        var w = await WorldAsync();

        var rows = await AdminReadAsync(UtilisationApi.Path(From, To));

        Assert.Equal(new[] { w.Board.Id, w.Larch.Id, w.Rowan.Id, w.Elm.Id, w.Estate.Id }.Order(), rows.Select(row => row.ResourceId).Order());
    }

    [Fact]
    [Trait("Rule", "UTIL-1")]
    public async Task A_resourceId_lists_that_resource_alone()
    {
        var w = await WorldAsync();

        var rows = await AdminReadAsync(UtilisationApi.Path(From, To, resourceId: w.Rowan.Id));

        Assert.Equal(w.Rowan.Id, Assert.Single(rows).ResourceId);
    }

    [Fact]
    [Trait("Rule", "UTIL-1")]
    public async Task A_range_of_366_London_dates_is_read()
    {
        var w = await WorldAsync();

        var rows = await AdminReadAsync(UtilisationApi.Path("2025-11-23", "2026-11-23", resourceId: w.Larch.Id));

        Assert.Equal(22.0, Assert.Single(rows).BookedHours);
    }

    [Fact]
    [Trait("Rule", "UTIL-1")]
    public async Task A_range_of_367_London_dates_is_400_naming_the_range()
    {
        await WorldAsync();
        var admin = await factory.SharedAdminAsync();

        var response = await admin.Client.GetAsync(UtilisationApi.Path("2025-11-22", "2026-11-23"), Ct);

        var errors = await Problem.AssertValidationAsync(response, Ct);
        Assert.All(Problem.Keys(errors), key => Assert.Contains(key, new[] { "from", "to" }));
    }

    [Fact]
    [Trait("Rule", "UTIL-1")]
    public async Task A_to_date_in_9999_is_400_naming_the_range()
    {
        await WorldAsync();
        var admin = await factory.SharedAdminAsync();

        var response = await admin.Client.GetAsync(UtilisationApi.Path("2026-11-16", "9999-12-31"), Ct);

        var errors = await Problem.AssertValidationAsync(response, Ct);
        Assert.All(Problem.Keys(errors), key => Assert.Contains(key, new[] { "from", "to" }));
    }

    [Fact]
    [Trait("Rule", "UTIL-1")]
    public async Task A_to_date_before_the_from_date_is_400_naming_the_range()
    {
        await WorldAsync();
        var admin = await factory.SharedAdminAsync();

        var response = await admin.Client.GetAsync(UtilisationApi.Path(To, From), Ct);

        var errors = await Problem.AssertValidationAsync(response, Ct);
        Assert.All(Problem.Keys(errors), key => Assert.Contains(key, new[] { "from", "to" }));
    }

    [Fact]
    [Trait("Rule", "UTIL-1")]
    [Trait("Rule", "API-3")]
    public async Task A_from_date_not_in_YYYY_MM_DD_form_is_400_naming_from()
    {
        await WorldAsync();
        var admin = await factory.SharedAdminAsync();

        var response = await admin.Client.GetAsync(UtilisationApi.Path("16/11/2026", To), Ct);

        var errors = await Problem.AssertValidationAsync(response, Ct);
        Problem.AssertKeys(errors, "from");
    }

    [Fact]
    [Trait("Rule", "UTIL-1")]
    [Trait("Rule", "API-3")]
    public async Task A_type_other_than_Room_or_Car_is_400_naming_type()
    {
        await WorldAsync();
        var admin = await factory.SharedAdminAsync();

        var response = await admin.Client.GetAsync(UtilisationApi.Path(From, To, "Boat"), Ct);

        var errors = await Problem.AssertValidationAsync(response, Ct);
        Problem.AssertKeys(errors, "type");
    }

    [Fact]
    [Trait("Rule", "UTIL-1")]
    [Trait("Rule", "API-3")]
    public async Task An_unknown_query_parameter_is_400_naming_it()
    {
        await WorldAsync();
        var admin = await factory.SharedAdminAsync();

        var response = await admin.Client.GetAsync($"{UtilisationApi.Path(From, To)}&colour=red", Ct);

        var errors = await Problem.AssertValidationAsync(response, Ct);
        Problem.AssertKeys(errors, "colour");
    }

    [Fact]
    [Trait("Rule", "UTIL-1")]
    [Trait("Rule", "USER-2")]
    public async Task Utilisation_without_a_token_is_401_USER_2_and_an_admin_gets_200()
    {
        await WorldAsync();

        var response = await factory.CreateClient().GetAsync(UtilisationApi.Path(From, To), Ct);

        await Problem.AssertRuleAsync(response, HttpStatusCode.Unauthorized, "USER-2", Ct, type: "/problems/unauthenticated");
        Assert.NotEmpty(await AdminReadAsync(UtilisationApi.Path(From, To)));
    }

    [Fact]
    [Trait("Rule", "UTIL-1")]
    [Trait("Rule", "USER-2")]
    public async Task A_Member_reading_utilisation_is_403_USER_2_and_an_admin_with_the_same_query_gets_200()
    {
        await WorldAsync();
        var member = await factory.SharedMemberAsync();

        var response = await member.Client.GetAsync(UtilisationApi.Path(From, To), Ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.Forbidden, "USER-2", Ct);
        Problem.AssertWords(problem, SignedWords.NotAllowed, SignedWords.WrongRole);
        Assert.NotEmpty(await AdminReadAsync(UtilisationApi.Path(From, To)));
    }

    [Fact]
    [Trait("Rule", "UTIL-1")]
    [Trait("Rule", "AUDIT-1")]
    public async Task Reading_utilisation_and_insights_writes_no_activity_entry()
    {
        await WorldAsync();
        var admin = await factory.SharedAdminAsync();
        var before = await AuditRows.CountAsync(factory, Ct);

        await UtilisationApi.ReadAsync(admin.Client, UtilisationApi.Path(From, To), Ct);
        await UtilisationApi.ReadInsightsAsync(admin.Client, UtilisationApi.InsightsPath(From, To), Ct);

        Assert.Equal(before, await AuditRows.CountAsync(factory, Ct));
    }

    [Fact]
    [Trait("Rule", "UTIL-3")]
    public async Task Insights_rank_the_rooms_most_used_first_and_least_used_first()
    {
        var w = await WorldAsync();
        var admin = await factory.SharedAdminAsync();

        var insights = await UtilisationApi.ReadInsightsAsync(admin.Client, UtilisationApi.InsightsPath(From, To, "Room"), Ct);

        Assert.Equal([w.Board.Id, w.Larch.Id, w.Rowan.Id, w.Elm.Id], insights.MostUsed.Select(row => row.ResourceId));
        Assert.Equal([w.Elm.Id, w.Rowan.Id, w.Larch.Id, w.Board.Id], insights.LeastUsed.Select(row => row.ResourceId));
        UtilisationApi.AssertRow(insights.MostUsed[0], w.Board.Id, "Util Board", "Room", 55, 27.5, 0.5, 0.25, 5);
    }

    [Fact]
    [Trait("Rule", "UTIL-4")]
    [Trait("Rule", "UTIL-3")]
    public async Task Insights_list_Board_as_half_empty_booked_half_its_hours_with_a_quarter_of_its_seats()
    {
        var w = await WorldAsync();
        var admin = await factory.SharedAdminAsync();

        var insights = await UtilisationApi.ReadInsightsAsync(admin.Client, UtilisationApi.InsightsPath(From, To, "Room"), Ct);

        UtilisationApi.AssertRow(Assert.Single(insights.HalfEmpty), w.Board.Id, "Util Board", "Room", 55, 27.5, 0.5, 0.25, 5);
    }

    [Fact]
    [Trait("Rule", "UTIL-3")]
    public async Task Insights_peak_hours_are_booked_hours_by_ISO_weekday_and_London_hour_with_cancelled_and_pending_left_out()
    {
        await WorldAsync();
        var admin = await factory.SharedAdminAsync();

        var insights = await UtilisationApi.ReadInsightsAsync(admin.Client, UtilisationApi.InsightsPath(From, To, "Room"), Ct);

        double Hours(int day, int hour) => insights.PeakHours.Where(peak => peak.DayOfWeek == day && peak.Hour == hour).Sum(peak => peak.BookedHours);
        Assert.All(insights.PeakHours, peak => Assert.Single(insights.PeakHours, other => other.DayOfWeek == peak.DayOfWeek && other.Hour == peak.Hour));
        Assert.Equal(2.0, Hours(1, 8));
        Assert.Equal(3.0, Hours(1, 10));
        Assert.Equal(1.0, Hours(1, 12));
        Assert.Equal(0.5, Hours(1, 13));
        Assert.Equal(0.0, Hours(1, 14));
        Assert.Equal(0.0, Hours(2, 14));
        Assert.Equal(1.5, Hours(5, 13));
    }

    [Fact]
    [Trait("Rule", "UTIL-3")]
    public async Task Insights_for_type_Car_hold_only_the_car()
    {
        var w = await WorldAsync();
        var admin = await factory.SharedAdminAsync();

        var insights = await UtilisationApi.ReadInsightsAsync(admin.Client, UtilisationApi.InsightsPath(From, To, "Car"), Ct);

        Assert.Equal([w.Estate.Id], insights.MostUsed.Select(row => row.ResourceId));
        Assert.Equal([w.Estate.Id], insights.LeastUsed.Select(row => row.ResourceId));
        Assert.Empty(insights.HalfEmpty);
    }

    [Fact]
    [Trait("Rule", "UTIL-3")]
    public async Task Insights_over_367_London_dates_are_400_naming_the_range()
    {
        await WorldAsync();
        var admin = await factory.SharedAdminAsync();

        var response = await admin.Client.GetAsync(UtilisationApi.InsightsPath("2025-11-22", "2026-11-23"), Ct);

        var errors = await Problem.AssertValidationAsync(response, Ct);
        Assert.All(Problem.Keys(errors), key => Assert.Contains(key, new[] { "from", "to" }));
    }

    [Fact]
    [Trait("Rule", "UTIL-3")]
    [Trait("Rule", "USER-2")]
    public async Task A_Member_reading_insights_is_403_USER_2_and_an_admin_gets_200()
    {
        await WorldAsync();
        var member = await factory.SharedMemberAsync();
        var admin = await factory.SharedAdminAsync();

        var response = await member.Client.GetAsync(UtilisationApi.InsightsPath(From, To), Ct);

        await Problem.AssertRuleAsync(response, HttpStatusCode.Forbidden, "USER-2", Ct);
        Assert.NotEmpty((await UtilisationApi.ReadInsightsAsync(admin.Client, UtilisationApi.InsightsPath(From, To), Ct)).MostUsed);
    }

    [Fact]
    [Trait("Rule", "UTIL-3")]
    [Trait("Rule", "USER-2")]
    public async Task Insights_without_a_token_are_401_USER_2_and_an_admin_gets_200()
    {
        await WorldAsync();
        var admin = await factory.SharedAdminAsync();

        var response = await factory.CreateClient().GetAsync(UtilisationApi.InsightsPath(From, To), Ct);

        await Problem.AssertRuleAsync(response, HttpStatusCode.Unauthorized, "USER-2", Ct, type: "/problems/unauthenticated");
        Assert.NotEmpty((await UtilisationApi.ReadInsightsAsync(admin.Client, UtilisationApi.InsightsPath(From, To), Ct)).MostUsed);
    }
}
