using System.Net;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Constraints;

/// <summary>
/// Finding F5/4, F5-4.4 (CON-4; api-contract C8.5 as changed 2026-11-20, David; data-model C3): with the Room
/// default closing at midnight, a slot running to 23:45 London is inside, never "outside" because 00:00 sorts before
/// 23:45. Its own class and database: it changes the Room type default through the admin route.
/// </summary>
public sealed class TypeRulesMidnightCloseEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    /// <summary>F5-4.4: Room default Mon–Fri 08:00 to midnight; Tue 24/11/2026 London 22:00–23:45 is inside.</summary>
    [Fact]
    [Trait("Rule", "CON-4")]
    [Trait("Finding", "F5/4")]
    public async Task F5_4_4_With_a_midnight_close_Tuesday_22_00_to_23_45_is_inside_the_Room_window()
    {
        var admin = await factory.SharedAdminAsync();
        var member = await factory.SharedMemberAsync();
        await ConstraintRows.InsertSeedTypeDefaultsAsync(factory, Ct);
        var midnightClose = new WireConstraintSet(
            MaxDurationMinutes: 240, HorizonDays: 60, AvailabilityWindow: new WireWindow([1, 2, 3, 4, 5], "08:00", "00:00"));
        var put = await Http.PutAsync(admin.Client, ConstraintApi.TypePath("Room"), midnightClose.Body(), Ct);
        Assert.Equal(HttpStatusCode.OK, put.StatusCode);

        var con4 = await ConstraintApi.ReadTypeWindowVerdictAsync(member.Client, "Room", "2026-11-24T22:00:00Z", "2026-11-24T23:45:00Z", Ct);

        Assert.False(con4.Outside, $"The CON-4 item says outside: {con4}.");
    }
}
