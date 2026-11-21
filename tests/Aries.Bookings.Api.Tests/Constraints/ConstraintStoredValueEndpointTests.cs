using System.Net;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;
using Aries.Bookings.Domain.Users;

namespace Aries.Bookings.Api.Tests.Constraints;

/// <summary>
/// Finding F5/5 over HTTP (CON-6, AUDIT-1; api-contract C8.5, data-model C3, C8): CON-6's who-may-book is made
/// canonical once on write (the flag trimmed, an empty role list null), compared exactly as stored, and a constraint
/// <c>PUT</c> answers with the set it stores, never the request echoed back. The 200 body, the row and <c>GET</c>
/// read the same value, and the CON-6 check reads it too. The type defaults are data-model C10's, inserted by SQL
/// (the seed is off).
/// </summary>
public sealed class ConstraintStoredValueEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const int Class = 72;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Guid Id(int n) => BookingApi.Id(Class, n);

    private async Task<TestResource> CarAsync(int n, string name, string plate)
    {
        await ConstraintRows.InsertSeedTypeDefaultsAsync(factory, Ct);
        var car = new TestResourceBuilder().WithId(Id(n)).WithName(name).AsCar(plate, 4).Build();
        await factory.InsertResourceAsync(car, Ct);
        return car;
    }

    private async Task<int> ConstraintSetCountAsync(Guid resourceId) =>
        (await ActivityRows.ActionsForResourceAsync(factory, resourceId, Ct)).Count(action => action == "constraint.set");

    /// <summary>
    /// F5-5.1: a car's own flag stored as <c>'driver '</c> (trailing space), put as <c>'driver'</c>, is 200, stored
    /// exactly as <c>'driver'</c>, read back, and one <c>constraint.set</c> entry whose CON-6 before and after differ.
    /// </summary>
    [Fact]
    [Trait("Rule", "CON-6")]
    [Trait("Rule", "AUDIT-1")]
    [Trait("Finding", "F5/5")]
    public async Task F5_5_1_A_car_s_stored_flag_driver_with_a_trailing_space_put_as_driver_is_stored_exactly_read_back_and_audited_once()
    {
        var admin = await factory.SharedAdminAsync();
        var car = await CarAsync(1, "Test Coupe 72", "TC72 CPE");
        await ConstraintRows.InsertResourceAsync(factory, car.Id, "WhoMayBook", new ConstraintRows.Values(RequiredFlag: "driver "), Ct);
        var setBefore = await ConstraintSetCountAsync(car.Id);
        var lastEntry = await ActivityRows.LastIdAsync(factory, Ct);
        var asked = new WireConstraintSet(WhoMayBook: new WireWhoMayBook(null, "driver"));

        var response = await Http.PutAsync(admin.Client, ConstraintApi.ResourcePath(car.Id), asked.Body(), Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        ConstraintApi.AssertSet(await Json.ReadAsync(response, Ct), asked);
        var row = await ConstraintRows.WhoMayBookForResourceAsync(factory, car.Id, Ct);
        Assert.NotNull(row);
        Assert.Equal("driver", row.RequiredFlag);
        await ConstraintApi.AssertSetAsync(admin.Client, ConstraintApi.ResourcePath(car.Id), asked, Ct);
        Assert.Equal(setBefore + 1, await ConstraintSetCountAsync(car.Id));
        var entry = Assert.Single(
            await ActivityRows.ConstraintEntriesAfterAsync(factory, lastEntry, Ct),
            candidate => candidate.Action == "constraint.set" && candidate.ResourceId == car.Id);
        Assert.True(entry.Records("CON-6"), $"The constraint.set entry records no CON-6 change: {entry.Changes}.");
        Assert.NotEqual(entry.Before("CON-6"), entry.After("CON-6"));
    }

    /// <summary>
    /// F5-5.2: a car's flag put as <c>' driver '</c> reads <c>'driver'</c> in the 200 body, the row and <c>GET</c>, and a
    /// Member carrying the flag <c>driver</c> then books the car 25/11/2026 10:00–12:00 (GMT) for 2: 201, no CON-6.
    /// </summary>
    [Fact]
    [Trait("Rule", "CON-6")]
    [Trait("Finding", "F5/5")]
    public async Task F5_5_2_A_flag_put_as_space_driver_space_is_stored_as_driver_and_a_driver_then_books_the_car_201()
    {
        var admin = await factory.SharedAdminAsync();
        var driver = await factory.SignInAs(Role.Member, "driver");
        var car = await CarAsync(2, "Test Roadster 72", "TR72 RDS");
        var sent = new WireConstraintSet(WhoMayBook: new WireWhoMayBook(null, " driver "));

        var response = await Http.PutAsync(admin.Client, ConstraintApi.ResourcePath(car.Id), sent.Body(), Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var putFlag = Json.String(Json.Property(await Json.ReadAsync(response, Ct), "whoMayBook"), "requiredFlag");
        var row = await ConstraintRows.WhoMayBookForResourceAsync(factory, car.Id, Ct);
        Assert.NotNull(row);
        var read = await admin.Client.GetAsync(ConstraintApi.ResourcePath(car.Id), Ct);
        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
        var getFlag = Json.String(Json.Property(await Json.ReadAsync(read, Ct), "whoMayBook"), "requiredFlag");
        Assert.Equal(("driver", "driver", "driver"), (putFlag, row.RequiredFlag, getFlag));

        var booked = await Http.PostAsync(
            driver.Client, "/api/bookings", BookingApi.CreateBodyWith(car.Id, "2026-11-25T10:00:00Z", "2026-11-25T12:00:00Z", 2, "Depot run"), Ct);

        var body = await booked.Content.ReadAsStringAsync(Ct);
        Assert.True(booked.StatusCode == HttpStatusCode.Created, $"Expected 201 for a driver's booking, got {(int)booked.StatusCode}: {body}");
    }

    /// <summary>
    /// F5-5.4: a room's who-may-book put with <c>allowedRoles []</c> answers 200 with the same <c>allowedRoles</c> that
    /// <c>GET</c> reads back, both null, as the row's <c>allowed_roles</c> holds.
    /// </summary>
    [Fact]
    [Trait("Rule", "CON-6")]
    [Trait("Finding", "F5/5")]
    public async Task F5_5_4_An_empty_role_list_put_on_a_room_answers_null_as_GET_reads_and_the_row_holds()
    {
        var admin = await factory.SharedAdminAsync();
        var room = await BookingApi.InsertRoomAsync(factory, Id(3), "Test Kowhai 72", 6, null, Ct);
        var sent = new WireConstraintSet(WhoMayBook: new WireWhoMayBook([], "driver"));

        var response = await Http.PutAsync(admin.Client, ConstraintApi.ResourcePath(room.Id), sent.Body(), Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var putRoles = Json.Property(Json.Property(await Json.ReadAsync(response, Ct), "whoMayBook"), "allowedRoles").GetRawText();
        var read = await admin.Client.GetAsync(ConstraintApi.ResourcePath(room.Id), Ct);
        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
        var getRoles = Json.Property(Json.Property(await Json.ReadAsync(read, Ct), "whoMayBook"), "allowedRoles").GetRawText();
        Assert.Equal(("null", "null"), (putRoles, getRoles));
        var row = await ConstraintRows.WhoMayBookForResourceAsync(factory, room.Id, Ct);
        Assert.NotNull(row);
        Assert.Null(row.AllowedRoles);
    }
}
