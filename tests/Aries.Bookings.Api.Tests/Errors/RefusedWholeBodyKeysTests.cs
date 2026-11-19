using System.Net;
using System.Text.Json;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;
using Npgsql;

namespace Aries.Bookings.Api.Tests.Errors;

/// <summary>
/// Finding F3/14 (api-contract C2.6): a body that is not a JSON object (an empty body, the text <c>null</c>, <c>[]</c>,
/// <c>"x"</c>, blanks) is a refused whole body. Its 400 is keyed exactly <c>$</c>, the JSON path of the document root:
/// never <c>$.</c> (not a JSON path) and never <c>request</c> (the body parameter's name). Every body is sent raw with
/// <c>Content-Type: application/json</c>. Each refused write leaves the data as it was. Runs on the demo seed (data-model C10).
/// </summary>
public sealed class RefusedWholeBodyKeysTests(SeededApiFactory factory) : IClassFixture<SeededApiFactory>
{
    private const string EmptyBody = "";
    private const string NullBody = "null";

    /// <summary>The seed's third room (data-model C10, DemoSeed's resource 3): active at start.</summary>
    private static readonly Guid SeededRoomId = new("00000000-0000-4000-8000-200000000003");

    private static readonly Guid RichmondId = new("0193b2c3-0000-7000-8000-000000014201");

    private static string DeactivationOf(Guid id) => $"/api/users/{id}/deactivation";

    private static string RetirementOf(Guid id) => $"/api/resources/{id}/retirement";

    private static TestResource Richmond => new TestResourceBuilder().WithId(RichmondId)
        .WithName("Richmond").WithLocation("Test floor 3").WithDescription("L3, 8 seats").WithSeats(8)
        .WithFeatures("Screen", "VideoConference").Build();

    private async Task<TestUser> InsertMemberAsync(int n, string name, string email)
    {
        var user = new TestUserBuilder().WithId(new Guid($"0193b2c3-0000-7000-8000-0000000141{n:d2}"))
            .WithName(name).WithEmail(email).Build();
        await factory.InsertUserAsync(user, TestContext.Current.CancellationToken);
        return user;
    }

    /// <summary>
    /// Richmond is inserted once per class (names are unique per type); the class's tests run in turn. Call it after
    /// the host has started (the shared Admin's sign-in starts it and runs the migrations).
    /// </summary>
    private async Task<TestResource> RichmondAsync(CancellationToken ct)
    {
        if (await factory.CountResourcesNamedAsync("Room", "Richmond", ct) == 0)
        {
            await factory.InsertResourceAsync(Richmond, ct);
        }

        return Richmond;
    }

    private const string CountUsersSql = "SELECT count(*) FROM users";
    private const string CountResourcesSql = "SELECT count(*) FROM resources";

    private async Task<long> CountAsync(string sql, CancellationToken ct)
    {
        await using var connection = await factory.OpenDatabaseAsync(ct);
        await using var command = new NpgsqlCommand(sql, connection);
        return (long)(await command.ExecuteScalarAsync(ct))!;
    }

    private static async Task<string> ReadRawAsync(HttpClient client, string path, CancellationToken ct)
    {
        var response = await client.GetAsync(path, ct);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await Json.ReadAsync(response, ct)).GetRawText();
    }

    /// <summary>A 400 ValidationProblemDetails with no ruleId whose errors{} keys are exactly [<c>$</c>].</summary>
    private static async Task<JsonElement> AssertRefusedWholeBodyAsync(HttpResponseMessage response, CancellationToken ct)
    {
        var errors = await Problem.AssertValidationAsync(response, ct);
        TestContext.Current.TestOutputHelper?.WriteLine($"errors{{}} keys: [{string.Join(", ", Problem.Keys(errors))}]");
        Problem.AssertKeys(errors, "$");
        return errors;
    }

    private async Task AssertDeactivationRefusedAsync(int n, string name, string email, string rawBody)
    {
        var ct = TestContext.Current.CancellationToken;
        var grace = await InsertMemberAsync(n, name, email);
        var admin = await factory.SharedAdminAsync();

        var response = await Http.SendRawJsonAsync(admin.Client, HttpMethod.Post, DeactivationOf(grace.Id), rawBody, ct);

        await AssertRefusedWholeBodyAsync(response, ct);
        await ReadBack.AssertUserAsync(admin.Client, grace, ct);
        Assert.Empty(await AuditRows.ForEntityAsync(factory, grace.Id, ct));
    }

    private async Task AssertRetirementRefusedAsync(string rawBody)
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await factory.SharedAdminAsync();
        var before = await ReadRawAsync(admin.Client, $"/api/resources/{SeededRoomId}", ct);

        var response = await Http.SendRawJsonAsync(admin.Client, HttpMethod.Post, RetirementOf(SeededRoomId), rawBody, ct);

        await AssertRefusedWholeBodyAsync(response, ct);
        Assert.Contains("\"retired\":false", before, StringComparison.Ordinal);
        Assert.Equal(before, await ReadRawAsync(admin.Client, $"/api/resources/{SeededRoomId}", ct));
        Assert.Empty(await AuditRows.ForEntityAsync(factory, SeededRoomId, ct));
    }

    private async Task AssertCreateUserRefusedAsync(string rawBody, string idempotencyKey)
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await factory.SharedAdminAsync();
        var usersBefore = await CountAsync(CountUsersSql, ct);
        var entriesBefore = await AuditRows.CountAsync(factory, ct);

        var response = await Http.SendRawJsonAsync(admin.Client, HttpMethod.Post, "/api/users", rawBody, ct, idempotencyKey);

        await AssertRefusedWholeBodyAsync(response, ct);
        Assert.Equal(usersBefore, await CountAsync(CountUsersSql, ct));
        Assert.Equal(entriesBefore, await AuditRows.CountAsync(factory, ct));
    }

    private async Task AssertUpdateUserRefusedAsync(int n, string name, string email, string rawBody)
    {
        var ct = TestContext.Current.CancellationToken;
        var fern = await InsertMemberAsync(n, name, email);
        var admin = await factory.SharedAdminAsync();
        var usersBefore = await CountAsync(CountUsersSql, ct);

        var response = await Http.SendRawJsonAsync(admin.Client, HttpMethod.Put, $"/api/users/{fern.Id}", rawBody, ct);

        await AssertRefusedWholeBodyAsync(response, ct);
        Assert.Equal(usersBefore, await CountAsync(CountUsersSql, ct));
        await ReadBack.AssertUserAsync(admin.Client, fern, ct);
        Assert.Empty(await AuditRows.ForEntityAsync(factory, fern.Id, ct));
    }

    private async Task AssertCreateResourceRefusedAsync(string rawBody, string idempotencyKey)
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await factory.SharedAdminAsync();
        var richmond = await RichmondAsync(ct);
        var resourcesBefore = await CountAsync(CountResourcesSql, ct);
        var entriesBefore = await AuditRows.CountAsync(factory, ct);

        var response = await Http.SendRawJsonAsync(admin.Client, HttpMethod.Post, "/api/resources", rawBody, ct, idempotencyKey);

        await AssertRefusedWholeBodyAsync(response, ct);
        Assert.Equal(resourcesBefore, await CountAsync(CountResourcesSql, ct));
        Assert.Equal(entriesBefore, await AuditRows.CountAsync(factory, ct));
        await ReadBack.AssertResourceAsync(admin.Client, richmond, ct);
    }

    private async Task AssertUpdateResourceRefusedAsync(string rawBody)
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await factory.SharedAdminAsync();
        var richmond = await RichmondAsync(ct);
        var resourcesBefore = await CountAsync(CountResourcesSql, ct);

        var response = await Http.SendRawJsonAsync(admin.Client, HttpMethod.Put, $"/api/resources/{richmond.Id}", rawBody, ct);

        await AssertRefusedWholeBodyAsync(response, ct);
        Assert.Equal(resourcesBefore, await CountAsync(CountResourcesSql, ct));
        await ReadBack.AssertResourceAsync(admin.Client, richmond, ct);
        Assert.Empty(await AuditRows.ForEntityAsync(factory, richmond.Id, ct));
    }

    // F3-14.1 (empty body)
    [Fact]
    [Trait("Rule", "USER-3")]
    public Task Deactivation_with_an_empty_body_is_400_keyed_exactly_dollar_and_Grace_stays_active_with_no_entry() =>
        AssertDeactivationRefusedAsync(1, "Grace Achterberg", "grace.achterberg@example.org", EmptyBody);

    // F3-14.1 (body null)
    [Fact]
    [Trait("Rule", "USER-3")]
    public Task Deactivation_with_the_body_null_is_400_keyed_exactly_dollar_and_Grace_stays_active_with_no_entry() =>
        AssertDeactivationRefusedAsync(2, "Grace Okonkwo", "grace.okonkwo@example.org", NullBody);

    // F3-14.2 (empty body)
    [Fact]
    [Trait("Rule", "RES-2")]
    public Task Retirement_of_the_seeded_room_with_an_empty_body_is_400_keyed_exactly_dollar_and_it_stays_active() =>
        AssertRetirementRefusedAsync(EmptyBody);

    // F3-14.2 (body null)
    [Fact]
    [Trait("Rule", "RES-2")]
    public Task Retirement_of_the_seeded_room_with_the_body_null_is_400_keyed_exactly_dollar_and_it_stays_active() =>
        AssertRetirementRefusedAsync(NullBody);

    // F3-14.3 (POST, empty body)
    [Fact]
    [Trait("Rule", "USER-1")]
    public Task Create_user_with_an_empty_body_is_400_keyed_exactly_dollar_and_the_user_count_is_unchanged() =>
        AssertCreateUserRefusedAsync(EmptyBody, "f3-14-3-create-user-empty-body");

    // F3-14.3 (POST, body null)
    [Fact]
    [Trait("Rule", "USER-1")]
    public Task Create_user_with_the_body_null_is_400_keyed_exactly_dollar_and_the_user_count_is_unchanged() =>
        AssertCreateUserRefusedAsync(NullBody, "f3-14-3-create-user-null-body");

    // F3-14.3 (PUT, empty body)
    [Fact]
    [Trait("Rule", "USER-1")]
    public Task Update_Fern_with_an_empty_body_is_400_keyed_exactly_dollar_and_Fern_is_unchanged() =>
        AssertUpdateUserRefusedAsync(3, "Fern Halvorsen", "fern.halvorsen@example.org", EmptyBody);

    // F3-14.3 (PUT, body null)
    [Fact]
    [Trait("Rule", "USER-1")]
    public Task Update_Fern_with_the_body_null_is_400_keyed_exactly_dollar_and_Fern_is_unchanged() =>
        AssertUpdateUserRefusedAsync(4, "Fern Castellanos", "fern.castellanos@example.org", NullBody);

    // F3-14.4 (POST, empty body)
    [Fact]
    [Trait("Rule", "RES-1")]
    public Task Create_resource_with_an_empty_body_is_400_keyed_exactly_dollar_and_creates_nothing() =>
        AssertCreateResourceRefusedAsync(EmptyBody, "f3-14-4-create-resource-empty-body");

    // F3-14.4 (POST, body null)
    [Fact]
    [Trait("Rule", "RES-1")]
    public Task Create_resource_with_the_body_null_is_400_keyed_exactly_dollar_and_creates_nothing() =>
        AssertCreateResourceRefusedAsync(NullBody, "f3-14-4-create-resource-null-body");

    // F3-14.4 (PUT, empty body)
    [Fact]
    [Trait("Rule", "RES-1")]
    public Task Edit_Richmond_with_an_empty_body_is_400_keyed_exactly_dollar_and_Richmond_is_unchanged() =>
        AssertUpdateResourceRefusedAsync(EmptyBody);

    // F3-14.4 (PUT, body null)
    [Fact]
    [Trait("Rule", "RES-1")]
    public Task Edit_Richmond_with_the_body_null_is_400_keyed_exactly_dollar_and_Richmond_is_unchanged() =>
        AssertUpdateResourceRefusedAsync(NullBody);

    // F3-14.5 ([]). Guard: the JSON formatter already keys an array body `$` on HEAD, so this passes at red.
    [Fact]
    [Trait("Rule", "USER-1")]
    public Task Guard_create_user_with_an_array_body_is_400_keyed_exactly_dollar() =>
        AssertCreateUserRefusedAsync("[]", "f3-14-5-create-user-array-body");

    // F3-14.5 ("x"). Guard: the JSON formatter already keys a string body `$` on HEAD, so this passes at red.
    [Fact]
    [Trait("Rule", "USER-1")]
    public Task Guard_create_user_with_a_string_body_is_400_keyed_exactly_dollar() =>
        AssertCreateUserRefusedAsync("\"x\"", "f3-14-5-create-user-string-body");

    // F3-14.5 (three spaces). Guard: measured at red, the JSON formatter already keys a blank body `$` on HEAD (it has
    // no JSON token, so it never reaches the binder's empty key), so this passes at red.
    [Fact]
    [Trait("Rule", "USER-1")]
    public Task Guard_create_user_with_a_body_of_three_spaces_is_400_keyed_exactly_dollar() =>
        AssertCreateUserRefusedAsync("   ", "f3-14-5-create-user-blank-body");
}
