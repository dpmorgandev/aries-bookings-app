using System.Net;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Constraints;

/// <summary>
/// <c>GET</c>/<c>PUT /api/resources/{id}/constraints</c> and <c>GET</c>/<c>PUT /api/resource-types/{type}/constraints</c>
/// (api-contract C8.5; Admin): 200 <c>ConstraintSet</c>, read back in full; 422 on an invalid value under each kind's
/// rule, nothing written; 400 shape; 401; 403 for a Member; 404 unknown id or type. Each kind set or removed is one
/// <c>constraint.set</c> or <c>constraint.removed</c> entry in the same save (AUDIT-1, data-model C8).
/// </summary>
public sealed class ConstraintsEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const int Class = 61;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private Task<TestResource> RoomAsync(int n, string name, int seats = 6) =>
        BookingApi.InsertRoomAsync(factory, BookingApi.Id(Class, n), name, seats, null, Ct);

    [Fact]
    [Trait("Rule", "CON-1")]
    [Trait("Rule", "CON-3")]
    [Trait("Rule", "CON-4")]
    [Trait("Rule", "CON-9")]
    public async Task An_admin_puts_a_room_s_own_constraints_200_and_reads_every_field_back()
    {
        var admin = await factory.SharedAdminAsync();
        var room = await RoomAsync(1, "Sycamore");
        var asked = new WireConstraintSet(
            MaxDurationMinutes: 90, HorizonDays: 30, AvailabilityWindow: new WireWindow([1, 2, 3, 4], "09:00", "17:30"), RequiresApproval: true);

        var response = await Http.PutAsync(admin.Client, ConstraintApi.ResourcePath(room.Id), asked.Body(), Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        ConstraintApi.AssertSet(await Json.ReadAsync(response, Ct), asked);
        await ConstraintApi.AssertSetAsync(admin.Client, ConstraintApi.ResourcePath(room.Id), asked, Ct);
        Assert.Equal(["AvailabilityWindow", "Horizon", "MaxDuration", "RequiresApproval"], await ConstraintRows.KindsForResourceAsync(factory, room.Id, Ct));
    }

    [Fact]
    [Trait("Rule", "CON-6")]
    [Trait("Rule", "CON-7")]
    [Trait("Rule", "CON-8")]
    public async Task An_admin_puts_who_may_book_a_buffer_and_a_quota_and_reads_them_back()
    {
        var admin = await factory.SharedAdminAsync();
        var room = await RoomAsync(2, "Tamarind");
        var asked = new WireConstraintSet(WhoMayBook: new WireWhoMayBook(["Admin"], "driver"), BufferMinutes: 15, Quota: 3, MinNoticeMinutes: 120);

        var response = await Http.PutAsync(admin.Client, ConstraintApi.ResourcePath(room.Id), asked.Body(), Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        await ConstraintApi.AssertSetAsync(admin.Client, ConstraintApi.ResourcePath(room.Id), asked, Ct);
    }

    [Fact]
    [Trait("Rule", "CON-1")]
    public async Task A_room_with_no_rows_of_its_own_reads_back_every_field_null()
    {
        var admin = await factory.SharedAdminAsync();
        var room = await RoomAsync(3, "Umbrella Pine");

        await ConstraintApi.AssertSetAsync(admin.Client, ConstraintApi.ResourcePath(room.Id), new WireConstraintSet(), Ct);
    }

    [Fact]
    [Trait("Rule", "CON-7")]
    [Trait("Rule", "AUDIT-1")]
    public async Task Setting_one_kind_writes_one_constraint_set_entry_for_the_resource_by_the_admin()
    {
        var admin = await factory.SharedAdminAsync();
        var room = await RoomAsync(4, "Viburnum");

        var response = await Http.PutAsync(admin.Client, ConstraintApi.ResourcePath(room.Id), new WireConstraintSet(BufferMinutes: 15).Body(), Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(["constraint.set"], await ActivityRows.ActionsForResourceAsync(factory, room.Id, Ct));
        var who = Assert.Single(await ActivityRows.WhoForResourceAsync(factory, room.Id, "constraint.set", Ct));
        Assert.Equal(admin.User.Id, who.Actor);
        Assert.Equal("Constraint", who.EntityType);
    }

    [Fact]
    [Trait("Rule", "CON-1")]
    [Trait("Rule", "AUDIT-1")]
    public async Task A_put_with_the_kind_left_null_removes_the_room_s_own_row_with_one_constraint_removed_entry()
    {
        var admin = await factory.SharedAdminAsync();
        var room = await RoomAsync(5, "Wisteria");
        await ConstraintRows.InsertResourceAsync(factory, room.Id, "MaxDuration", new ConstraintRows.Values(Minutes: 120), Ct);

        var response = await Http.PutAsync(admin.Client, ConstraintApi.ResourcePath(room.Id), new WireConstraintSet().Body(), Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Empty(await ConstraintRows.KindsForResourceAsync(factory, room.Id, Ct));
        Assert.Equal(["constraint.removed"], await ActivityRows.ActionsForResourceAsync(factory, room.Id, Ct));
    }

    [Fact]
    [Trait("Rule", "CON-1")]
    [Trait("Rule", "CON-8")]
    [Trait("Rule", "AUDIT-1")]
    public async Task Invalid_values_are_one_422_listing_each_kind_s_rule_and_nothing_is_written()
    {
        var admin = await factory.SharedAdminAsync();
        var room = await RoomAsync(6, "Xanthorrhoea");
        var entriesBefore = await AuditRows.CountAsync(factory, Ct);

        var response = await Http.PutAsync(admin.Client, ConstraintApi.ResourcePath(room.Id), new WireConstraintSet(MaxDurationMinutes: 0, Quota: 0).Body(), Ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.UnprocessableEntity, "CON-1", Ct);
        Assert.Equal(["CON-1", "CON-8"], Problem.ViolationRuleIds(problem));
        Assert.Empty(await ConstraintRows.KindsForResourceAsync(factory, room.Id, Ct));
        Assert.Equal(entriesBefore, await AuditRows.CountAsync(factory, Ct));
    }

    [Fact]
    [Trait("Rule", "CON-4")]
    public async Task A_window_that_closes_before_it_opens_is_422_CON_4()
    {
        var admin = await factory.SharedAdminAsync();
        var room = await RoomAsync(7, "Yellowwood");

        var response = await Http.PutAsync(
            admin.Client, ConstraintApi.ResourcePath(room.Id), new WireConstraintSet(AvailabilityWindow: new WireWindow([1, 2, 3, 4, 5], "19:00", "08:00")).Body(), Ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.UnprocessableEntity, "CON-4", Ct);
        Assert.Equal(["CON-4"], Problem.ViolationRuleIds(problem));
    }

    [Fact]
    [Trait("Rule", "CON-1")]
    [Trait("Rule", "API-3")]
    public async Task An_unknown_field_is_400_keyed_by_its_path_and_nothing_is_written()
    {
        var admin = await factory.SharedAdminAsync();
        var room = await RoomAsync(8, "Zelkova");

        var response = await Http.PutAsync(admin.Client, ConstraintApi.ResourcePath(room.Id), new { maxHours = 4 }, Ct);

        var errors = await Problem.AssertValidationAsync(response, Ct);
        Problem.AssertKeys(errors, "$.maxHours");
        Assert.Empty(await ConstraintRows.KindsForResourceAsync(factory, room.Id, Ct));
    }

    [Fact]
    [Trait("Rule", "CON-1")]
    [Trait("Rule", "USER-2")]
    public async Task A_Member_reading_or_putting_a_room_s_constraints_is_403_USER_2()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(9, "Acacia");

        var read = await member.Client.GetAsync(ConstraintApi.ResourcePath(room.Id), Ct);
        var write = await Http.PutAsync(member.Client, ConstraintApi.ResourcePath(room.Id), new WireConstraintSet(MaxDurationMinutes: 60).Body(), Ct);

        await Problem.AssertRuleAsync(read, HttpStatusCode.Forbidden, "USER-2", Ct);
        await Problem.AssertRuleAsync(write, HttpStatusCode.Forbidden, "USER-2", Ct);
        Assert.Empty(await ConstraintRows.KindsForResourceAsync(factory, room.Id, Ct));
    }

    [Fact]
    [Trait("Rule", "CON-1")]
    [Trait("Rule", "USER-2")]
    public async Task Without_a_token_the_constraints_an_admin_reads_are_401()
    {
        var admin = await factory.SharedAdminAsync();
        var room = await RoomAsync(10, "Buckthorn");
        var signedIn = await admin.Client.GetAsync(ConstraintApi.ResourcePath(room.Id), Ct);
        Assert.Equal(HttpStatusCode.OK, signedIn.StatusCode);

        var response = await factory.CreateClient().GetAsync(ConstraintApi.ResourcePath(room.Id), Ct);

        await Problem.AssertRuleAsync(response, HttpStatusCode.Unauthorized, "USER-2", Ct, "/problems/unauthenticated");
    }

    [Fact]
    [Trait("Rule", "CON-1")]
    public async Task An_unknown_resource_s_constraints_are_404()
    {
        var admin = await factory.SharedAdminAsync();
        var unknown = BookingApi.Id(Class, 99);

        var read = await admin.Client.GetAsync(ConstraintApi.ResourcePath(unknown), Ct);
        var write = await Http.PutAsync(admin.Client, ConstraintApi.ResourcePath(unknown), new WireConstraintSet(MaxDurationMinutes: 60).Body(), Ct);

        await ConstraintApi.AssertNotFoundAsync(read, Ct);
        await ConstraintApi.AssertNotFoundAsync(write, Ct);
    }

    [Fact]
    [Trait("Rule", "CON-6")]
    [Trait("Rule", "CON-7")]
    [Trait("Rule", "CON-8")]
    public async Task An_admin_reads_the_car_type_defaults()
    {
        var admin = await factory.SharedAdminAsync();
        await ConstraintRows.InsertSeedTypeDefaultsAsync(factory, Ct);

        await ConstraintApi.AssertSetAsync(
            admin.Client,
            ConstraintApi.TypePath("Car"),
            new WireConstraintSet(MaxDurationMinutes: 4320, HorizonDays: 60, WhoMayBook: new WireWhoMayBook(null, "driver"), BufferMinutes: 30, Quota: 2),
            Ct);
    }

    [Fact]
    [Trait("Rule", "CON-2")]
    [Trait("Rule", "RES-4")]
    public async Task An_admin_reads_the_catering_notice_from_the_Catering_type()
    {
        var admin = await factory.SharedAdminAsync();
        await ConstraintRows.InsertSeedTypeDefaultsAsync(factory, Ct);

        await ConstraintApi.AssertSetAsync(admin.Client, ConstraintApi.TypePath("Catering"), new WireConstraintSet(MinNoticeMinutes: 1440), Ct);
    }

    [Fact]
    [Trait("Rule", "CON-3")]
    [Trait("Rule", "AUDIT-1")]
    public async Task An_admin_puts_the_room_type_defaults_200_reads_them_back_and_one_entry_per_changed_kind_is_written()
    {
        var admin = await factory.SharedAdminAsync();
        await ConstraintRows.InsertSeedTypeDefaultsAsync(factory, Ct);
        var setBefore = await ActivityRows.CountActionAsync(factory, "constraint.set", Ct);
        var asked = new WireConstraintSet(MaxDurationMinutes: 240, HorizonDays: 90, AvailabilityWindow: ConstraintApi.OfficeHours());

        var response = await Http.PutAsync(admin.Client, ConstraintApi.TypePath("Room"), asked.Body(), Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        ConstraintApi.AssertSet(await Json.ReadAsync(response, Ct), asked);
        await ConstraintApi.AssertSetAsync(admin.Client, ConstraintApi.TypePath("Room"), asked, Ct);
        Assert.Equal(setBefore + 1, await ActivityRows.CountActionAsync(factory, "constraint.set", Ct));
    }

    [Fact]
    [Trait("Rule", "CON-1")]
    public async Task An_unknown_resource_type_is_404()
    {
        var admin = await factory.SharedAdminAsync();

        var response = await admin.Client.GetAsync(ConstraintApi.TypePath("Boat"), Ct);

        await ConstraintApi.AssertNotFoundAsync(response, Ct);
    }

    [Fact]
    [Trait("Rule", "CON-1")]
    [Trait("Rule", "USER-2")]
    public async Task A_Member_putting_the_type_defaults_is_403_USER_2()
    {
        var member = await factory.SharedMemberAsync();

        var response = await Http.PutAsync(member.Client, ConstraintApi.TypePath("Room"), new WireConstraintSet(MaxDurationMinutes: 600).Body(), Ct);

        await Problem.AssertRuleAsync(response, HttpStatusCode.Forbidden, "USER-2", Ct);
    }
}
