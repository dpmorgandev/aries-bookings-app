using System.Net;
using System.Text.Json;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Constraints;

/// <summary>
/// RES-4's menu (api-contract C8.3, C9 amendment AC): <c>GET /api/catering-items</c> (Any; members see active items
/// only) as <c>CateringItem[]</c> = <c>{id, name, description, retired}</c>; <c>POST</c> 201, <c>PUT</c> 200 and
/// <c>POST …/retirement</c> <c>{reason?}</c> 200 (Admin; the reason optional, C8.3), each read back and each one
/// <c>catering_item.*</c> entry (AUDIT-1); a second retirement 409 RES-4; 400 shape; 401; 403 for a Member; 404 unknown id.
/// </summary>
public sealed class CateringItemsEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const int Class = 64;
    private const string Path = "/api/catering-items";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Guid Id(int n) => BookingApi.Id(Class, n);

    private static void AssertItem(JsonElement item, Guid id, string name, string description, bool retired)
    {
        Assert.All(["id", "name", "description", "retired"], field => Assert.True(Json.Has(item, field), $"A CateringItem carries '{field}': {item}."));
        Assert.Equal(id, Json.Property(item, "id").GetGuid());
        Assert.Equal(name, Json.String(item, "name"));
        Assert.Equal(description, Json.String(item, "description"));
        Assert.Equal(retired, Json.Property(item, "retired").GetBoolean());
    }

    private static async Task<IReadOnlyList<JsonElement>> ListAsync(HttpClient client)
    {
        var response = await client.GetAsync(Path, Ct);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await Json.ReadAsync(response, Ct);
        Assert.Equal(JsonValueKind.Array, body.ValueKind);
        return [.. body.EnumerateArray()];
    }

    private static JsonElement Find(IReadOnlyList<JsonElement> items, Guid id) =>
        Assert.Single(items, item => Json.Property(item, "id").GetGuid() == id);

    [Fact]
    [Trait("Rule", "RES-4")]
    public async Task An_admin_lists_every_item_and_a_Member_only_the_active_ones()
    {
        var admin = await factory.SharedAdminAsync();
        var member = await factory.SharedMemberAsync();
        await CateringRows.InsertItemAsync(factory, Id(1), "Scones 64", "Plain and fruit scones", false, Ct);
        await CateringRows.InsertItemAsync(factory, Id(2), "Soup 64", "Soup of the day", true, Ct);

        var all = await ListAsync(admin.Client);
        var active = await ListAsync(member.Client);

        AssertItem(Find(all, Id(1)), Id(1), "Scones 64", "Plain and fruit scones", false);
        AssertItem(Find(all, Id(2)), Id(2), "Soup 64", "Soup of the day", true);
        AssertItem(Find(active, Id(1)), Id(1), "Scones 64", "Plain and fruit scones", false);
        Assert.DoesNotContain(active, item => Json.Property(item, "id").GetGuid() == Id(2));
        Assert.All(active, item => Assert.False(Json.Property(item, "retired").GetBoolean()));
    }

    [Fact]
    [Trait("Rule", "RES-4")]
    [Trait("Rule", "AUDIT-1")]
    public async Task An_admin_adds_an_item_201_reads_it_back_and_one_catering_item_created_entry_is_written()
    {
        var admin = await factory.SharedAdminAsync();

        var response = await Http.PostAsync(admin.Client, Path, new { name = "Cheese board", description = "Three cheeses with crackers" }, Ct);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await Json.ReadAsync(response, Ct);
        var id = Json.Property(body, "id").GetGuid();
        AssertItem(body, id, "Cheese board", "Three cheeses with crackers", false);
        AssertItem(Find(await ListAsync(admin.Client), id), id, "Cheese board", "Three cheeses with crackers", false);
        await AuditRows.AssertSingleAsync(factory, id, "catering_item.created", "CateringItem", admin.User.Id, "Api", Ct);
    }

    [Fact]
    [Trait("Rule", "RES-4")]
    [Trait("Rule", "AUDIT-1")]
    public async Task An_admin_renames_an_item_200_reads_it_back_and_the_entry_records_before_and_after()
    {
        var admin = await factory.SharedAdminAsync();
        await CateringRows.InsertItemAsync(factory, Id(3), "Wraps 64", "Chicken and falafel wraps", false, Ct);

        var response = await Http.PutAsync(admin.Client, $"{Path}/{Id(3)}", new { name = "Deli wraps", description = "Mixed deli wraps" }, Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        AssertItem(await Json.ReadAsync(response, Ct), Id(3), "Deli wraps", "Mixed deli wraps", false);
        AssertItem(Find(await ListAsync(admin.Client), Id(3)), Id(3), "Deli wraps", "Mixed deli wraps", false);
        var entry = await AuditRows.AssertSingleAsync(factory, Id(3), "catering_item.updated", "CateringItem", admin.User.Id, "Api", Ct);
        Assert.Equal("Wraps 64", entry.Before("name"));
        Assert.Equal("Deli wraps", entry.After("name"));
    }

    [Fact]
    [Trait("Rule", "RES-4")]
    [Trait("Rule", "AUDIT-1")]
    public async Task An_admin_retires_an_item_200_members_stop_seeing_it_and_the_entry_carries_the_reason()
    {
        var admin = await factory.SharedAdminAsync();
        var member = await factory.SharedMemberAsync();
        await CateringRows.InsertItemAsync(factory, Id(4), "Muffins 64", "Blueberry muffins", false, Ct);

        var response = await Http.PostAsync(admin.Client, $"{Path}/{Id(4)}/retirement", new { reason = "Supplier stopped making them" }, Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        AssertItem(await Json.ReadAsync(response, Ct), Id(4), "Muffins 64", "Blueberry muffins", true);
        AssertItem(Find(await ListAsync(admin.Client), Id(4)), Id(4), "Muffins 64", "Blueberry muffins", true);
        Assert.DoesNotContain(await ListAsync(member.Client), item => Json.Property(item, "id").GetGuid() == Id(4));
        var entry = await AuditRows.AssertSingleAsync(factory, Id(4), "catering_item.retired", "CateringItem", admin.User.Id, "Api", Ct);
        Assert.Equal("Supplier stopped making them", entry.Reason);
    }

    [Fact]
    [Trait("Rule", "RES-4")]
    [Trait("Rule", "AUDIT-1")]
    public async Task Retiring_a_retired_item_is_409_RES_4_and_writes_no_entry()
    {
        var admin = await factory.SharedAdminAsync();
        await CateringRows.InsertItemAsync(factory, Id(5), "Flapjacks 64", "Oat flapjacks", true, Ct);
        var entriesBefore = await AuditRows.CountAsync(factory, Ct);

        var response = await Http.PostAsync(admin.Client, $"{Path}/{Id(5)}/retirement", new { reason = "Again" }, Ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.Conflict, "RES-4", Ct);
        Problem.AssertWords(problem, SignedWords.Conflict, SignedWords.ItemAlreadyRetired("Flapjacks 64"));
        Assert.Equal(entriesBefore, await AuditRows.CountAsync(factory, Ct));
    }

    [Fact]
    [Trait("Rule", "RES-4")]
    [Trait("Rule", "API-3")]
    public async Task An_unknown_field_on_create_is_400_keyed_by_its_path()
    {
        var admin = await factory.SharedAdminAsync();

        var response = await Http.PostAsync(admin.Client, Path, new { name = "Crisps", description = "Ready salted", price = 2 }, Ct);

        var errors = await Problem.AssertValidationAsync(response, Ct);
        Problem.AssertKeys(errors, "$.price");
    }

    [Fact]
    [Trait("Rule", "RES-4")]
    [Trait("Rule", "AUDIT-1")]
    public async Task A_retirement_without_a_reason_is_200_and_its_entry_has_no_reason()
    {
        var admin = await factory.SharedAdminAsync();
        await CateringRows.InsertItemAsync(factory, Id(6), "Brownies 64", "Chocolate brownies", false, Ct);

        var response = await Http.PostAsync(admin.Client, $"{Path}/{Id(6)}/retirement", new { reason = (string?)null }, Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        AssertItem(await Json.ReadAsync(response, Ct), Id(6), "Brownies 64", "Chocolate brownies", true);
        AssertItem(Find(await ListAsync(admin.Client), Id(6)), Id(6), "Brownies 64", "Chocolate brownies", true);
        var entry = await AuditRows.AssertSingleAsync(factory, Id(6), "catering_item.retired", "CateringItem", admin.User.Id, "Api", Ct);
        Assert.Null(entry.Reason);
    }

    [Fact]
    [Trait("Rule", "RES-4")]
    [Trait("Rule", "USER-2")]
    public async Task A_Member_adding_renaming_or_retiring_an_item_is_403_USER_2()
    {
        var member = await factory.SharedMemberAsync();
        await CateringRows.InsertItemAsync(factory, Id(7), "Biscuits 64", "Assorted biscuits", false, Ct);

        var create = await Http.PostAsync(member.Client, Path, new { name = "Crisps", description = "Ready salted" }, Ct);
        var update = await Http.PutAsync(member.Client, $"{Path}/{Id(7)}", new { name = "Cookies", description = "Cookies" }, Ct);
        var retire = await Http.PostAsync(member.Client, $"{Path}/{Id(7)}/retirement", new { reason = "Not mine to retire" }, Ct);

        await Problem.AssertRuleAsync(create, HttpStatusCode.Forbidden, "USER-2", Ct);
        await Problem.AssertRuleAsync(update, HttpStatusCode.Forbidden, "USER-2", Ct);
        await Problem.AssertRuleAsync(retire, HttpStatusCode.Forbidden, "USER-2", Ct);
    }

    [Fact]
    [Trait("Rule", "RES-4")]
    [Trait("Rule", "USER-2")]
    public async Task Without_a_token_the_menu_a_Member_reads_is_401()
    {
        var member = await factory.SharedMemberAsync();
        Assert.NotNull(await ListAsync(member.Client));

        var response = await factory.CreateClient().GetAsync(Path, Ct);

        await Problem.AssertRuleAsync(response, HttpStatusCode.Unauthorized, "USER-2", Ct, "/problems/unauthenticated");
    }

    [Fact]
    [Trait("Rule", "RES-4")]
    public async Task Renaming_or_retiring_an_unknown_item_is_404()
    {
        var admin = await factory.SharedAdminAsync();

        var update = await Http.PutAsync(admin.Client, $"{Path}/{Id(99)}", new { name = "Anything", description = "Anything" }, Ct);
        var retire = await Http.PostAsync(admin.Client, $"{Path}/{Id(99)}/retirement", new { reason = "Gone" }, Ct);

        await ConstraintApi.AssertNotFoundAsync(update, Ct);
        await ConstraintApi.AssertNotFoundAsync(retire, Ct);
    }
}
