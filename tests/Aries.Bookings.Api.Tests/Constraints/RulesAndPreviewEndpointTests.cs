using System.Net;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;
using Aries.Bookings.Domain.Users;

namespace Aries.Bookings.Api.Tests.Constraints;

/// <summary>
/// CON-10 <c>GET /api/resources/{id}/rules</c> (Any): 200 <c>RuleText[]</c> read from the effective set the domain
/// checks (<c>ConstraintSet.Describe()</c>), the same words the availability search carries in <c>rules</c>; 401; 404.
/// CON-11 <c>POST /api/resources/{id}/constraint-previews</c> (Admin): 200 <c>{brokenBookings}</c> listing the future
/// active bookings the proposed set would break, nothing saved; 403 for a Member; 422 on an invalid value.
/// </summary>
public sealed class RulesAndPreviewEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const int Class = 62;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Guid Id(int n) => BookingApi.Id(Class, n);

    private static DateTimeOffset Day(int day, int hour) => new(2026, 11, day, hour, 0, 0, TimeSpan.Zero);

    private async Task<TestResource> RoomAsync(int n, string name, int seats = 6)
    {
        await ConstraintRows.InsertSeedTypeDefaultsAsync(factory, Ct);
        return await BookingApi.InsertRoomAsync(factory, Id(n), name, seats, null, Ct);
    }

    [Fact]
    [Trait("Rule", "CON-10")]
    public async Task A_Member_reads_a_room_s_rules_in_rule_order_from_the_room_type_defaults_and_its_seats()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(1, "Alder");

        var rules = await ConstraintApi.ReadRulesAsync(member.Client, room.Id, Ct);

        Assert.Equal(
            [
                ("CON-1", "Max 4 h"),
                ("CON-2", "Catering: order 24 h ahead"),
                ("CON-3", "Book up to 60 days ahead"),
                ("CON-4", "Mon–Fri 08:00–19:00"),
                ("CON-5", "Up to 6 people"),
            ],
            rules);
    }

    [Fact]
    [Trait("Rule", "CON-10")]
    [Trait("Rule", "CON-1")]
    [Trait("Rule", "CON-9")]
    public async Task A_room_s_own_2_h_limit_and_approval_show_in_its_rules()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(2, "Blackthorn", 8);
        await ConstraintRows.InsertResourceAsync(factory, room.Id, "MaxDuration", new ConstraintRows.Values(Minutes: 120), Ct);
        await ConstraintRows.InsertResourceAsync(factory, room.Id, "RequiresApproval", new ConstraintRows.Values(), Ct);

        var rules = await ConstraintApi.ReadRulesAsync(member.Client, room.Id, Ct);

        Assert.Equal(("CON-1", "Max 2 h"), rules[0]);
        Assert.Contains(("CON-5", "Up to 8 people"), rules);
        Assert.Equal(("CON-9", "Needs an admin’s approval"), rules[^1]);
    }

    [Fact]
    [Trait("Rule", "CON-10")]
    [Trait("Rule", "CON-7")]
    [Trait("Rule", "CON-8")]
    public async Task A_driver_reads_the_car_s_rules_without_catering()
    {
        var driver = await factory.SignInAs(Role.Member, "driver");
        await ConstraintRows.InsertSeedTypeDefaultsAsync(factory, Ct);
        var car = new TestResourceBuilder().WithId(Id(3)).WithName("Test Hatch 62").AsCar("TE62 HAT", 4).Build();
        await factory.InsertResourceAsync(car, Ct);

        var rules = await ConstraintApi.ReadRulesAsync(driver.Client, car.Id, Ct);

        Assert.Equal(
            [
                ("CON-1", "Max 3 days"),
                ("CON-3", "Book up to 60 days ahead"),
                ("CON-5", "Up to 4 people"),
                ("CON-6", "Drivers only"),
                ("CON-7", "30 min turnaround"),
                ("CON-8", "Up to 2 future car bookings each"),
            ],
            rules);
    }

    [Fact]
    [Trait("Rule", "CON-10")]
    [Trait("Rule", "RES-3")]
    public async Task The_availability_result_carries_exactly_the_words_of_the_rules_route()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(4, "Coprosma");
        await ConstraintRows.InsertResourceAsync(factory, room.Id, "MaxDuration", new ConstraintRows.Values(Minutes: 180), Ct);
        var fromRoute = await ConstraintApi.ReadRulesAsync(member.Client, room.Id, Ct);

        var response = await member.Client.GetAsync(
            "/api/availability?type=Room&start=2026-11-26T10:00:00Z&end=2026-11-26T11:00:00Z&attendees=2", Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var results = (await Json.ReadAsync(response, Ct)).EnumerateArray().ToList();
        var result = Assert.Single(results, candidate => Json.Property(Json.Property(candidate, "resource"), "id").GetGuid() == room.Id);
        Assert.Equal(fromRoute, ConstraintApi.Rules(Json.Array(result, "rules")));
        Assert.Equal(("CON-1", "Max 3 h"), fromRoute[0]);
    }

    [Fact]
    [Trait("Rule", "CON-10")]
    public async Task The_rules_of_an_unknown_resource_are_404()
    {
        var member = await factory.SharedMemberAsync();

        var response = await member.Client.GetAsync(ConstraintApi.RulesPath(Id(99)), Ct);

        await ConstraintApi.AssertNotFoundAsync(response, Ct);
    }

    [Fact]
    [Trait("Rule", "CON-10")]
    [Trait("Rule", "USER-2")]
    public async Task Without_a_token_the_rules_are_401()
    {
        var room = await RoomAsync(5, "Dogwood");

        var response = await factory.CreateClient().GetAsync(ConstraintApi.RulesPath(room.Id), Ct);

        await Problem.AssertRuleAsync(response, HttpStatusCode.Unauthorized, "USER-2", Ct, "/problems/unauthenticated");
    }

    [Fact]
    [Trait("Rule", "CON-11")]
    [Trait("Rule", "AUDIT-1")]
    public async Task The_preview_of_a_2_h_limit_lists_the_3_h_booking_it_would_break_and_saves_nothing()
    {
        var admin = await factory.SharedAdminAsync();
        var member = await BookingApi.InsertMemberAsync(factory, Ct);
        var room = await RoomAsync(6, "Eucryphia");
        var broken = new TestBookingBuilder().WithId(Id(61)).OnResource(room.Id).From(Day(30, 10), Day(30, 13)).For(member.Id).Build();
        await BookingRows.InsertAsync(factory, broken, Ct);
        await BookingRows.InsertAsync(
            factory, new TestBookingBuilder().WithId(Id(62)).OnResource(room.Id).From(Day(30, 14), Day(30, 15)).For(member.Id).Build(), Ct);
        await BookingRows.InsertAsync(
            factory,
            new TestBookingBuilder().WithId(Id(63)).OnResource(room.Id).From(Day(27, 10), Day(27, 13)).For(member.Id)
                .Cancelled(member.Id, TestClock.Now.AddHours(-1), null).Build(),
            Ct);
        var entriesBefore = await AuditRows.CountAsync(factory, Ct);

        var response = await Http.PostAsync(admin.Client, ConstraintApi.PreviewPath(room.Id), new WireConstraintSet(MaxDurationMinutes: 120).Body(), Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await Json.ReadAsync(response, Ct);
        var item = Assert.Single(Json.Array(body, "brokenBookings"));
        var expected = BookingReadBack.Active(broken.Id, room, "2026-11-30T10:00:00Z", "2026-11-30T13:00:00Z", 4, "Design review", Person.Of(member))
            with { CreatedAt = "2026-11-23T09:00:00Z" };
        BookingReadBack.AssertBooking(Json.Property(item, "booking"), expected);
        var violation = Assert.Single(Json.Array(item, "violations"));
        Assert.Equal("CON-1", Json.String(violation, "ruleId"));
        Assert.Equal(SignedWords.BookingTooLong(3, "Eucryphia", 2), Json.String(violation, "detail"));
        Assert.Empty(await ConstraintRows.KindsForResourceAsync(factory, room.Id, Ct));
        Assert.Equal(entriesBefore, await AuditRows.CountAsync(factory, Ct));
        await ConstraintApi.AssertSetAsync(admin.Client, ConstraintApi.ResourcePath(room.Id), new WireConstraintSet(), Ct);
    }

    [Fact]
    [Trait("Rule", "CON-11")]
    public async Task A_preview_that_breaks_nothing_is_200_with_an_empty_list()
    {
        var admin = await factory.SharedAdminAsync();
        var room = await RoomAsync(7, "Feijoa");

        var response = await Http.PostAsync(admin.Client, ConstraintApi.PreviewPath(room.Id), new WireConstraintSet(MaxDurationMinutes: 60).Body(), Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Empty(Json.Array(await Json.ReadAsync(response, Ct), "brokenBookings"));
    }

    [Fact]
    [Trait("Rule", "CON-11")]
    [Trait("Rule", "USER-2")]
    public async Task A_Member_previewing_is_403_USER_2()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(8, "Griselinia");

        var response = await Http.PostAsync(member.Client, ConstraintApi.PreviewPath(room.Id), new WireConstraintSet(MaxDurationMinutes: 60).Body(), Ct);

        await Problem.AssertRuleAsync(response, HttpStatusCode.Forbidden, "USER-2", Ct);
    }

    [Fact]
    [Trait("Rule", "CON-11")]
    [Trait("Rule", "CON-1")]
    public async Task A_preview_of_an_invalid_limit_is_422_CON_1()
    {
        var admin = await factory.SharedAdminAsync();
        var room = await RoomAsync(9, "Horopito");

        var response = await Http.PostAsync(admin.Client, ConstraintApi.PreviewPath(room.Id), new WireConstraintSet(MaxDurationMinutes: -30).Body(), Ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.UnprocessableEntity, "CON-1", Ct);
        Assert.Equal(["CON-1"], Problem.ViolationRuleIds(problem));
    }

    [Fact]
    [Trait("Rule", "CON-11")]
    public async Task A_preview_for_an_unknown_resource_is_404()
    {
        var admin = await factory.SharedAdminAsync();

        var response = await Http.PostAsync(admin.Client, ConstraintApi.PreviewPath(Id(98)), new WireConstraintSet(MaxDurationMinutes: 60).Body(), Ct);

        await ConstraintApi.AssertNotFoundAsync(response, Ct);
    }
}
