using System.Net;
using System.Text.Json;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;
using Aries.Bookings.Domain.Users;

namespace Aries.Bookings.Api.Tests.Constraints;

/// <summary>
/// RES-3 under F5 (api-contract C8.4): <c>GET /api/availability</c> returns only resources free <b>and allowed for this
/// user</b>: every CON rule passes, CON-7's buffer included; a resource a CON rule refuses is dropped.
/// </summary>
public sealed class ConstrainedAvailabilityEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const int Class = 68;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Guid Id(int n) => BookingApi.Id(Class, n);

    private static DateTimeOffset Tomorrow(int hour, int minute = 0) => new(2026, 11, 25, hour, minute, 0, TimeSpan.Zero);

    private async Task<TestResource> CarAsync(int n, string name, string plate)
    {
        await ConstraintRows.InsertSeedTypeDefaultsAsync(factory, Ct);
        var car = new TestResourceBuilder().WithId(Id(n)).WithName(name).AsCar(plate, 4).Build();
        await factory.InsertResourceAsync(car, Ct);
        return car;
    }

    private async Task<TestResource> RoomAsync(int n, string name)
    {
        await ConstraintRows.InsertSeedTypeDefaultsAsync(factory, Ct);
        return await BookingApi.InsertRoomAsync(factory, Id(n), name, 6, null, Ct);
    }

    private static async Task<IReadOnlyList<Guid>> SearchAsync(HttpClient client, string type, string start, string end, int attendees = 2)
    {
        var response = await client.GetAsync($"/api/availability?type={type}&start={start}&end={end}&attendees={attendees}", Ct);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await Json.ReadAsync(response, Ct);
        Assert.Equal(JsonValueKind.Array, body.ValueKind);
        return [.. body.EnumerateArray().Select(result => Json.Property(Json.Property(result, "resource"), "id").GetGuid())];
    }

    [Fact]
    [Trait("Rule", "RES-3")]
    [Trait("Rule", "CON-6")]
    public async Task A_Member_without_the_driver_flag_is_offered_no_car_and_a_driver_is_offered_it()
    {
        var member = await factory.SharedMemberAsync();
        var driver = await factory.SignInAs(Role.Member, "driver");
        var car = await CarAsync(1, "Test Hatch 68", "TE68 HAT");

        var forMember = await SearchAsync(member.Client, "Car", "2026-11-25T10:00:00Z", "2026-11-25T12:00:00Z");
        var forDriver = await SearchAsync(driver.Client, "Car", "2026-11-25T10:00:00Z", "2026-11-25T12:00:00Z");

        Assert.DoesNotContain(car.Id, forMember);
        Assert.Contains(car.Id, forDriver);
    }

    [Fact]
    [Trait("Rule", "RES-3")]
    [Trait("Rule", "CON-7")]
    public async Task A_car_whose_next_booking_starts_inside_the_asked_slot_s_30_min_buffer_is_not_offered()
    {
        var driver = await factory.SignInAs(Role.Member, "driver");
        var tight = await CarAsync(2, "Test Estate 68", "TE68 EST");
        var free = await CarAsync(3, "Test Van 68", "TE68 VAN");
        var other = await BookingApi.InsertMemberAsync(factory, Ct);
        await BookingRows.InsertAsync(
            factory,
            new TestBookingBuilder().WithId(Id(31)).OnResource(tight.Id).From(Tomorrow(14, 15), Tomorrow(16)).WithBuffer(30).For(other.Id).Build(),
            Ct);

        var offered = await SearchAsync(driver.Client, "Car", "2026-11-25T12:00:00Z", "2026-11-25T14:00:00Z");

        Assert.DoesNotContain(tight.Id, offered);
        Assert.Contains(free.Id, offered);
    }

    [Fact]
    [Trait("Rule", "RES-3")]
    [Trait("Rule", "CON-4")]
    public async Task A_Saturday_room_search_offers_no_room_because_rooms_open_Mon_to_Fri()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(4, "Rata");

        var saturday = await SearchAsync(member.Client, "Room", "2026-11-28T10:00:00Z", "2026-11-28T11:00:00Z");
        var friday = await SearchAsync(member.Client, "Room", "2026-11-27T10:00:00Z", "2026-11-27T11:00:00Z");

        Assert.DoesNotContain(room.Id, saturday);
        Assert.Contains(room.Id, friday);
    }

    [Fact]
    [Trait("Rule", "RES-3")]
    [Trait("Rule", "CON-1")]
    public async Task A_3_h_room_search_drops_the_room_whose_own_limit_is_2_h()
    {
        var member = await factory.SharedMemberAsync();
        var limited = await RoomAsync(5, "Tawa");
        var open = await RoomAsync(6, "Totara");
        await ConstraintRows.InsertResourceAsync(factory, limited.Id, "MaxDuration", new ConstraintRows.Values(Minutes: 120), Ct);

        var offered = await SearchAsync(member.Client, "Room", "2026-11-26T10:00:00Z", "2026-11-26T13:00:00Z");

        Assert.DoesNotContain(limited.Id, offered);
        Assert.Contains(open.Id, offered);
    }
}
