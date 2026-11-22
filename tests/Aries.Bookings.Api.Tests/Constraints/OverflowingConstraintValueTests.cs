using System.Net;
using System.Text.Json;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Constraints;

/// <summary>
/// Bug 3, item 5 (API-3, CON-3; api-contract C2.7, C8.5): a CON-3 horizon of <c>int.MaxValue</c> days can't be added to
/// a time (now + 2,147,483,647 days is past the calendar's end), and CON-3's check threw when it tried. The admin
/// constraint routes answer it as CON-3's 422 on an invalid value, with nothing written, and a row that already holds
/// such a value (written before this fix) never turns a booking or a search into a 500: a horizon that far ahead lets
/// every start through.
/// </summary>
public sealed class OverflowingConstraintValueTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const int Class = 93;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Guid Id(int n) => BookingApi.Id(Class, n);

    private static readonly WireConstraintSet EndlessHorizon = new(HorizonDays: int.MaxValue);

    [Fact]
    [Trait("Rule", "CON-3")]
    [Trait("Rule", "API-3")]
    public async Task Putting_a_horizon_of_int_MaxValue_days_on_a_resource_is_422_CON_3_and_nothing_is_written()
    {
        var admin = await factory.SharedAdminAsync();
        var room = await BookingApi.InsertRoomAsync(factory, Id(1), "Peony", 6, null, Ct);
        var entriesBefore = await AuditRows.CountAsync(factory, Ct);

        var response = await Http.PutAsync(admin.Client, ConstraintApi.ResourcePath(room.Id), EndlessHorizon.Body(), Ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.UnprocessableEntity, "CON-3", Ct);
        Assert.Equal(["CON-3"], Problem.ViolationRuleIds(problem));
        Assert.Empty(await ConstraintRows.KindsForResourceAsync(factory, room.Id, Ct));
        Assert.Equal(entriesBefore, await AuditRows.CountAsync(factory, Ct));
        await ConstraintApi.AssertSetAsync(admin.Client, ConstraintApi.ResourcePath(room.Id), new WireConstraintSet(), Ct);
    }

    [Fact]
    [Trait("Rule", "CON-3")]
    [Trait("Rule", "CON-11")]
    [Trait("Rule", "API-3")]
    public async Task Previewing_a_horizon_of_int_MaxValue_days_over_a_future_booking_is_422_CON_3_not_500()
    {
        var admin = await factory.SharedAdminAsync();
        var room = await BookingApi.InsertRoomAsync(factory, Id(2), "Quillwort", 6, null, Ct);
        var booker = await BookingApi.InsertMemberAsync(factory, Ct);
        await BookingRows.InsertAsync(factory, new TestBookingBuilder().WithId(Id(12)).OnResource(room.Id).For(booker.Id).Build(), Ct);

        var response = await Http.PostAsync(admin.Client, ConstraintApi.PreviewPath(room.Id), EndlessHorizon.Body(), Ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.UnprocessableEntity, "CON-3", Ct);
        Assert.Equal(["CON-3"], Problem.ViolationRuleIds(problem));
    }

    [Fact]
    [Trait("Rule", "CON-3")]
    [Trait("Rule", "API-3")]
    public async Task Under_a_stored_horizon_of_int_MaxValue_days_a_booking_tomorrow_is_201_not_500()
    {
        var member = await factory.SharedMemberAsync();
        var room = await BookingApi.InsertRoomAsync(factory, Id(3), "Rosemary", 6, null, Ct);
        await ConstraintRows.InsertResourceAsync(factory, room.Id, "Horizon", new ConstraintRows.Values(Days: int.MaxValue), Ct);

        var response = await Http.PostAsync(
            member.Client, "/api/bookings", BookingApi.CreateBody(room.Id, "2026-11-25T13:00:00Z", "2026-11-25T14:30:00Z", 5, "Herb garden"), Ct);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var id = Json.Property(await Json.ReadAsync(response, Ct), "id").GetGuid();
        await BookingReadBack.AssertBookingAsync(
            member.Client,
            BookingReadBack.Active(id, room, "2026-11-25T13:00:00Z", "2026-11-25T14:30:00Z", 5, "Herb garden", Person.Of(member)),
            Ct);
    }

    [Fact]
    [Trait("Rule", "CON-3")]
    [Trait("Rule", "RES-3")]
    [Trait("Rule", "API-3")]
    public async Task Under_a_stored_horizon_of_int_MaxValue_days_the_room_search_is_200_and_lists_the_room()
    {
        var member = await factory.SharedMemberAsync();
        var room = await BookingApi.InsertRoomAsync(factory, Id(4), "Saffron", 6, null, Ct);
        await ConstraintRows.InsertResourceAsync(factory, room.Id, "Horizon", new ConstraintRows.Values(Days: int.MaxValue), Ct);

        var response = await member.Client.GetAsync(
            "/api/availability?type=Room&start=2026-11-26T09:00:00Z&end=2026-11-26T10:00:00Z&attendees=2", Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var results = await Json.ReadAsync(response, Ct);
        Assert.Equal(JsonValueKind.Array, results.ValueKind);
        Assert.Contains(results.EnumerateArray(), result => Json.Property(Json.Property(result, "resource"), "id").GetGuid() == room.Id);
    }
}
