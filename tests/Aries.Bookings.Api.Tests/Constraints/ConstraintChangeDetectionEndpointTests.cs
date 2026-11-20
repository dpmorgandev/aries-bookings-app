using System.Net;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Constraints;

/// <summary>
/// Finding F5/3 over HTTP (CON-1, CON-2, AUDIT-1; api-contract C8.5, data-model C3, C8): a constraint <c>PUT</c>
/// decides what changed by the stored typed values, never by CON-10's words. A value whose words stay the same
/// (1440 and 1441 min are both "24 h"; 100 and 102 min both "1.7 h") is still saved, read back and audited, and a
/// window whose days come in another order has not changed. Its own class and database: it changes the Catering
/// type default. The type defaults are data-model C10's, inserted by SQL (the seed is off).
/// </summary>
public sealed class ConstraintChangeDetectionEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const int Class = 71;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Guid Id(int n) => BookingApi.Id(Class, n);

    /// <summary>F5-3.2: the Catering notice from 1440 to 1441 min is 200, read back, stored and one constraint.set entry.</summary>
    [Fact]
    [Trait("Rule", "CON-2")]
    [Trait("Rule", "AUDIT-1")]
    [Trait("Finding", "F5/3")]
    public async Task F5_3_2_Moving_the_Catering_notice_from_1440_to_1441_min_is_saved_read_back_and_audited_once()
    {
        var admin = await factory.SharedAdminAsync();
        await ConstraintRows.InsertSeedTypeDefaultsAsync(factory, Ct);
        var setBefore = await ActivityRows.CountActionAsync(factory, "constraint.set", Ct);
        var asked = new WireConstraintSet(MinNoticeMinutes: 1441);

        var response = await Http.PutAsync(admin.Client, ConstraintApi.TypePath("Catering"), new { minNoticeMinutes = 1441 }, Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        ConstraintApi.AssertSet(await Json.ReadAsync(response, Ct), asked);
        await ConstraintApi.AssertSetAsync(admin.Client, ConstraintApi.TypePath("Catering"), asked, Ct);
        Assert.Equal(1441, await ConstraintRows.MinutesForTypeAsync(factory, "Catering", "MinNotice", Ct));
        Assert.Equal(setBefore + 1, await ActivityRows.CountActionAsync(factory, "constraint.set", Ct));
    }

    /// <summary>
    /// F5-3.3: a room's own CON-1 from 100 to 102 min with its own window sent again as days [5,4,3,2,1] is 200, read
    /// back, stored, and one constraint.set entry for CON-1 only (the window has not changed).
    /// </summary>
    [Fact]
    [Trait("Rule", "CON-1")]
    [Trait("Rule", "CON-4")]
    [Trait("Rule", "AUDIT-1")]
    [Trait("Finding", "F5/3")]
    public async Task F5_3_3_A_room_s_own_limit_from_100_to_102_min_is_saved_and_audited_for_CON_1_and_a_reordered_window_is_not_a_change()
    {
        var admin = await factory.SharedAdminAsync();
        await ConstraintRows.InsertSeedTypeDefaultsAsync(factory, Ct);
        var room = await BookingApi.InsertRoomAsync(factory, Id(1), "Test Rimu 71", 6, null, Ct);
        await ConstraintRows.InsertResourceAsync(factory, room.Id, "MaxDuration", new ConstraintRows.Values(Minutes: 100), Ct);
        await ConstraintRows.InsertResourceAsync(factory, room.Id, "AvailabilityWindow", ConstraintRows.Weekdays(8, 19), Ct);
        var sent = new WireConstraintSet(MaxDurationMinutes: 102, AvailabilityWindow: new WireWindow([5, 4, 3, 2, 1], "08:00", "19:00"));
        var stored = new WireConstraintSet(MaxDurationMinutes: 102, AvailabilityWindow: ConstraintApi.OfficeHours());
        var entriesBefore = (await ActivityRows.ChangesForResourceAsync(factory, room.Id, Ct)).Count;

        var response = await Http.PutAsync(admin.Client, ConstraintApi.ResourcePath(room.Id), sent.Body(), Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        ConstraintApi.AssertSet(await Json.ReadAsync(response, Ct), stored);
        await ConstraintApi.AssertSetAsync(admin.Client, ConstraintApi.ResourcePath(room.Id), stored, Ct);
        Assert.Equal(102, await ConstraintRows.MinutesForResourceAsync(factory, room.Id, "MaxDuration", Ct));
        var entry = Assert.Single((await ActivityRows.ChangesForResourceAsync(factory, room.Id, Ct)).Skip(entriesBefore));
        Assert.Equal("constraint.set", entry.Action);
        Assert.Equal(["CON-1"], entry.Fields);
    }
}
