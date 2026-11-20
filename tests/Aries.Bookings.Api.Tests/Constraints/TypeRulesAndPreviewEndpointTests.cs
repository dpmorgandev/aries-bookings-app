using System.Net;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;
using Aries.Bookings.Domain.Users;

namespace Aries.Bookings.Api.Tests.Constraints;

/// <summary>
/// The type-level routes of api-contract C8.5 (F5, David 2026-11-20). CON-10 <c>GET /api/resource-types/{type}/rules</c>
/// (Any): 200 <c>RuleText[]</c> of the type defaults, the same words a resource that takes them shows; 401; 404 an
/// unknown type. CON-11 <c>POST /api/resource-types/{type}/constraint-previews</c> (Admin): 200 <c>{brokenBookings}</c>,
/// every future active booking on a resource of the type whose effective set takes the type default for a kind,
/// checked with the proposed set; nothing saved; 400 shape; 401; 403 for a Member; 404 an unknown type; 422 an
/// invalid value. The type defaults are data-model C10's, inserted by SQL (the seed is off).
/// </summary>
public sealed class TypeRulesAndPreviewEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const int Class = 69;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Guid Id(int n) => BookingApi.Id(Class, n);

    private static DateTimeOffset Day(int day, int hour) => new(2026, 11, day, hour, 0, 0, TimeSpan.Zero);

    /// <summary>Data-model C10's room defaults with CON-1 tightened to <paramref name="maxMinutes"/>.</summary>
    private static WireConstraintSet RoomDefaultsWithMax(int maxMinutes) =>
        new(MaxDurationMinutes: maxMinutes, HorizonDays: 60, AvailabilityWindow: ConstraintApi.OfficeHours());

    private async Task<TestResource> RoomAsync(int n, string name, int seats = 6)
    {
        await ConstraintRows.InsertSeedTypeDefaultsAsync(factory, Ct);
        return await BookingApi.InsertRoomAsync(factory, Id(n), name, seats, null, Ct);
    }

    [Fact]
    [Trait("Rule", "CON-10")]
    [Trait("Rule", "CON-4")]
    public async Task A_Member_reads_the_Room_type_rules_in_rule_order_from_its_defaults()
    {
        var member = await factory.SharedMemberAsync();
        await ConstraintRows.InsertSeedTypeDefaultsAsync(factory, Ct);

        var rules = await ConstraintApi.ReadTypeRulesAsync(member.Client, "Room", Ct);

        Assert.Equal(
            [
                ("CON-1", "Max 4 h"),
                ("CON-3", "Book up to 60 days ahead"),
                ("CON-4", "Mon–Fri 08:00–19:00"),
            ],
            rules);
    }

    [Fact]
    [Trait("Rule", "CON-10")]
    [Trait("Rule", "CON-6")]
    [Trait("Rule", "CON-7")]
    [Trait("Rule", "CON-8")]
    public async Task A_driver_reads_the_Car_type_rules_in_rule_order_from_its_defaults()
    {
        var driver = await factory.SignInAs(Role.Member, "driver");
        await ConstraintRows.InsertSeedTypeDefaultsAsync(factory, Ct);

        var rules = await ConstraintApi.ReadTypeRulesAsync(driver.Client, "Car", Ct);

        Assert.Equal(
            [
                ("CON-1", "Max 3 days"),
                ("CON-3", "Book up to 60 days ahead"),
                ("CON-6", "Drivers only"),
                ("CON-7", "30 min turnaround"),
                ("CON-8", "Up to 2 future car bookings each"),
            ],
            rules);
    }

    [Fact]
    [Trait("Rule", "CON-10")]
    public async Task The_type_rules_carry_exactly_the_words_of_a_room_that_takes_the_defaults()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(1, "Kanuka");

        var fromType = await ConstraintApi.ReadTypeRulesAsync(member.Client, "Room", Ct);
        var fromRoom = await ConstraintApi.ReadRulesAsync(member.Client, room.Id, Ct);

        Assert.NotEmpty(fromType);
        Assert.All(fromType, rule => Assert.Contains(rule, fromRoom));
    }

    [Fact]
    [Trait("Rule", "CON-10")]
    public async Task The_rules_of_an_unknown_type_are_404()
    {
        var member = await factory.SharedMemberAsync();

        var response = await member.Client.GetAsync(ConstraintApi.TypeRulesPath("Boat"), Ct);

        await ConstraintApi.AssertNotFoundAsync(response, Ct);
    }

    [Fact]
    [Trait("Rule", "CON-10")]
    [Trait("Rule", "USER-2")]
    public async Task Without_a_token_the_type_rules_are_401()
    {
        await ConstraintRows.InsertSeedTypeDefaultsAsync(factory, Ct);

        var response = await factory.CreateClient().GetAsync(ConstraintApi.TypeRulesPath("Room"), Ct);

        await Problem.AssertRuleAsync(response, HttpStatusCode.Unauthorized, "USER-2", Ct, "/problems/unauthenticated");
    }

    [Fact]
    [Trait("Rule", "CON-11")]
    [Trait("Rule", "CON-1")]
    [Trait("Rule", "AUDIT-1")]
    public async Task The_preview_of_a_2_h_Room_default_lists_only_the_booking_on_a_room_taking_the_default_and_saves_nothing()
    {
        var admin = await factory.SharedAdminAsync();
        var member = await BookingApi.InsertMemberAsync(factory, Ct);
        var takesDefault = await RoomAsync(2, "Lancewood");
        var ownLimit = await RoomAsync(3, "Mahoe Grove");
        await ConstraintRows.InsertResourceAsync(factory, ownLimit.Id, "MaxDuration", new ConstraintRows.Values(Minutes: 240), Ct);
        var car = new TestResourceBuilder().WithId(Id(4)).WithName("Test Hatch 69").AsCar("TE69 HAT", 4).Build();
        await factory.InsertResourceAsync(car, Ct);
        var broken = new TestBookingBuilder().WithId(Id(61)).OnResource(takesDefault.Id).From(Day(30, 10), Day(30, 13)).For(member.Id).Build();
        await BookingRows.InsertAsync(factory, broken, Ct);
        await BookingRows.InsertAsync(
            factory, new TestBookingBuilder().WithId(Id(62)).OnResource(ownLimit.Id).From(Day(30, 10), Day(30, 13)).For(member.Id).Build(), Ct);
        await BookingRows.InsertAsync(
            factory,
            new TestBookingBuilder().WithId(Id(63)).OnResource(car.Id).From(Day(30, 10), Day(30, 13)).WithBuffer(30).For(member.Id).Build(),
            Ct);
        var entriesBefore = await AuditRows.CountAsync(factory, Ct);

        var response = await Http.PostAsync(admin.Client, ConstraintApi.TypePreviewPath("Room"), RoomDefaultsWithMax(120).Body(), Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await Json.ReadAsync(response, Ct);
        var item = Assert.Single(Json.Array(body, "brokenBookings"));
        var expected = BookingReadBack.Active(broken.Id, takesDefault, "2026-11-30T10:00:00Z", "2026-11-30T13:00:00Z", 4, "Design review", Person.Of(member))
            with { CreatedAt = "2026-11-23T09:00:00Z" };
        BookingReadBack.AssertBooking(Json.Property(item, "booking"), expected);
        var violation = Assert.Single(Json.Array(item, "violations"));
        Assert.Equal("CON-1", Json.String(violation, "ruleId"));
        Assert.Equal(SignedWords.BookingTooLong(3, "Lancewood", 2), Json.String(violation, "detail"));
        Assert.Equal(entriesBefore, await AuditRows.CountAsync(factory, Ct));
        await ConstraintApi.AssertSetAsync(admin.Client, ConstraintApi.TypePath("Room"), RoomDefaultsWithMax(240), Ct);
    }

    [Fact]
    [Trait("Rule", "CON-11")]
    public async Task A_Room_default_preview_that_breaks_nothing_is_200_with_an_empty_list()
    {
        var admin = await factory.SharedAdminAsync();
        await RoomAsync(5, "Neinei");

        var response = await Http.PostAsync(admin.Client, ConstraintApi.TypePreviewPath("Room"), RoomDefaultsWithMax(480).Body(), Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Empty(Json.Array(await Json.ReadAsync(response, Ct), "brokenBookings"));
    }

    [Fact]
    [Trait("Rule", "CON-11")]
    [Trait("Rule", "USER-2")]
    public async Task A_Member_previewing_a_type_default_is_403_USER_2()
    {
        var member = await factory.SharedMemberAsync();
        await ConstraintRows.InsertSeedTypeDefaultsAsync(factory, Ct);

        var response = await Http.PostAsync(member.Client, ConstraintApi.TypePreviewPath("Room"), RoomDefaultsWithMax(120).Body(), Ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.Forbidden, "USER-2", Ct);
        Problem.AssertWords(problem, SignedWords.NotAllowed, SignedWords.WrongRole);
    }

    [Fact]
    [Trait("Rule", "CON-11")]
    [Trait("Rule", "USER-2")]
    public async Task Without_a_token_a_type_default_preview_is_401()
    {
        await ConstraintRows.InsertSeedTypeDefaultsAsync(factory, Ct);

        var response = await Http.PostAsync(factory.CreateClient(), ConstraintApi.TypePreviewPath("Room"), RoomDefaultsWithMax(120).Body(), Ct);

        await Problem.AssertRuleAsync(response, HttpStatusCode.Unauthorized, "USER-2", Ct, "/problems/unauthenticated");
    }

    [Fact]
    [Trait("Rule", "CON-11")]
    public async Task A_preview_for_an_unknown_type_is_404()
    {
        var admin = await factory.SharedAdminAsync();

        var response = await Http.PostAsync(admin.Client, ConstraintApi.TypePreviewPath("Boat"), RoomDefaultsWithMax(120).Body(), Ct);

        await ConstraintApi.AssertNotFoundAsync(response, Ct);
    }

    [Fact]
    [Trait("Rule", "CON-11")]
    [Trait("Rule", "CON-1")]
    [Trait("Rule", "AUDIT-1")]
    public async Task A_type_default_preview_of_an_invalid_limit_is_422_CON_1_and_saves_nothing()
    {
        var admin = await factory.SharedAdminAsync();
        await ConstraintRows.InsertSeedTypeDefaultsAsync(factory, Ct);
        var entriesBefore = await AuditRows.CountAsync(factory, Ct);

        var response = await Http.PostAsync(admin.Client, ConstraintApi.TypePreviewPath("Room"), RoomDefaultsWithMax(-30).Body(), Ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.UnprocessableEntity, "CON-1", Ct);
        Assert.Equal(["CON-1"], Problem.ViolationRuleIds(problem));
        Assert.Equal(entriesBefore, await AuditRows.CountAsync(factory, Ct));
        await ConstraintApi.AssertSetAsync(admin.Client, ConstraintApi.TypePath("Room"), RoomDefaultsWithMax(240), Ct);
    }

    [Fact]
    [Trait("Rule", "CON-11")]
    [Trait("Rule", "API-3")]
    public async Task An_unknown_field_in_a_type_default_preview_is_400_keyed_by_its_path()
    {
        var admin = await factory.SharedAdminAsync();
        await ConstraintRows.InsertSeedTypeDefaultsAsync(factory, Ct);

        var response = await Http.PostAsync(admin.Client, ConstraintApi.TypePreviewPath("Room"), new { maxHours = 2 }, Ct);

        var errors = await Problem.AssertValidationAsync(response, Ct);
        Problem.AssertKeys(errors, "$.maxHours");
    }
}
