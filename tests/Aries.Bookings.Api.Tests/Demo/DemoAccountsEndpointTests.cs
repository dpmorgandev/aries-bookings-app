using System.Net;
using System.Net.Http.Json;
using System.Text;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;
using Aries.Bookings.Domain.Users;
using Npgsql;

namespace Aries.Bookings.Api.Tests.Demo;

/// <summary>
/// The demo picker with <c>Demo:PickerEnabled=true</c> (architecture C9, api-contract C8.1): <c>GET /api/demo-accounts</c>
/// and <c>POST /api/demo-sessions</c>, both anonymous. Seeding is off in tests, so each test inserts its users;
/// a demo user is one flagged <c>demo</c>. At most 6 demo sign-in requests in this class (rate limit 10 a minute).
/// </summary>
public sealed class DemoAccountsEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static StringContent RawJson(string json) => new(json, Encoding.UTF8, "application/json");

    private async Task<HashSet<Guid>> DemoUserIdsInTheDatabaseAsync(CancellationToken ct)
    {
        await using var connection = await factory.OpenDatabaseAsync(ct);
        await using var command = new NpgsqlCommand("SELECT id FROM users WHERE 'demo' = ANY(flags)", connection);
        await using var reader = await command.ExecuteReaderAsync(ct);
        var ids = new HashSet<Guid>();
        while (await reader.ReadAsync(ct))
        {
            ids.Add(reader.GetGuid(0));
        }

        return ids;
    }

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Demo_accounts_list_exactly_the_demo_flagged_users_without_a_token()
    {
        var ct = TestContext.Current.CancellationToken;
        var demoAdmin = new TestUserBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000601"))
            .WithName("Greta Vale").WithEmail("greta.vale@example.org").WithRole(Role.Admin).WithFlags("demo").Build();
        var demoMember = new TestUserBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000602"))
            .WithName("Theo Marsh").WithEmail("theo.marsh@example.org").WithFlags("driver", "demo").Build();
        var plainMember = new TestUserBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000603"))
            .WithName("Wren Adler").WithEmail("wren.adler@example.org").WithFlags("driver").Build();
        await factory.InsertUserAsync(demoAdmin, ct);
        await factory.InsertUserAsync(demoMember, ct);
        await factory.InsertUserAsync(plainMember, ct);

        var response = await factory.CreateClient().GetAsync("/api/demo-accounts", ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var accounts = (await Json.ReadAsync(response, ct)).EnumerateArray().ToList();
        var listed = accounts.ToDictionary(account => Json.Property(account, "userId").GetGuid());
        Assert.Equal(await DemoUserIdsInTheDatabaseAsync(ct), listed.Keys.ToHashSet());
        Assert.DoesNotContain(plainMember.Id, listed.Keys);
        Assert.Equal("Greta Vale", Json.String(listed[demoAdmin.Id], "name"));
        Assert.Equal("Admin", Json.String(listed[demoAdmin.Id], "role"));
        Assert.Equal("Theo Marsh", Json.String(listed[demoMember.Id], "name"));
        Assert.Equal("Member", Json.String(listed[demoMember.Id], "role"));
    }

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Demo_sign_in_as_the_demo_member_is_201_with_a_member_session()
    {
        var ct = TestContext.Current.CancellationToken;
        var demoMember = new TestUserBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000611"))
            .WithName("Odile Frey").WithEmail("odile.frey@example.org").WithFlags("demo").Build();
        await factory.InsertUserAsync(demoMember, ct);

        var response = await factory.CreateClient().PostAsJsonAsync("/api/demo-sessions", new { userId = demoMember.Id }, ct);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var session = await Json.ReadAsync(response, ct);
        Assert.Equal("2026-11-24T17:00:00Z", Json.String(session, "expiresAt"));
        ReadBack.AssertUser(Json.Property(session, "user"), demoMember);
        await ReadBack.AssertMeAsync(factory.CreateClientWithToken(Json.String(session, "accessToken")!), demoMember, ct);
    }

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Demo_sign_in_as_the_demo_admin_is_201_with_an_admin_session()
    {
        var ct = TestContext.Current.CancellationToken;
        var demoAdmin = new TestUserBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000612"))
            .WithName("Pell Garner").WithEmail("pell.garner@example.org").WithRole(Role.Admin).WithFlags("demo").Build();
        await factory.InsertUserAsync(demoAdmin, ct);

        var response = await factory.CreateClient().PostAsJsonAsync("/api/demo-sessions", new { userId = demoAdmin.Id }, ct);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var session = await Json.ReadAsync(response, ct);
        Assert.Equal("Admin", Json.String(Json.Property(session, "user"), "role"));
        await ReadBack.AssertMeAsync(factory.CreateClientWithToken(Json.String(session, "accessToken")!), demoAdmin, ct);
    }

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Demo_sign_in_for_a_user_without_the_demo_flag_is_404()
    {
        var ct = TestContext.Current.CancellationToken;
        var plainMember = new TestUserBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000613"))
            .WithEmail("ula.brandt@example.org").WithFlags("driver").Build();
        await factory.InsertUserAsync(plainMember, ct);

        var response = await factory.CreateClient().PostAsJsonAsync("/api/demo-sessions", new { userId = plainMember.Id }, ct);

        await Problem.AssertRuleAsync(response, HttpStatusCode.NotFound, "USER-2", ct);
    }

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Demo_sign_in_for_an_unknown_user_is_404()
    {
        var ct = TestContext.Current.CancellationToken;
        await factory.AssertTableExistsAsync("users", ct);

        var response = await factory.CreateClient().PostAsJsonAsync(
            "/api/demo-sessions", new { userId = new Guid("0193b2c0-0000-7000-8000-0000000006ff") }, ct);

        await Problem.AssertRuleAsync(response, HttpStatusCode.NotFound, "USER-2", ct);
    }

    [Fact]
    [Trait("Rule", "API-3")]
    public async Task Demo_sign_in_with_a_userId_that_is_not_a_guid_is_400()
    {
        var ct = TestContext.Current.CancellationToken;

        var response = await factory.CreateClient().PostAsync("/api/demo-sessions", RawJson("""{"userId":"theo"}"""), ct);

        var errors = await Problem.AssertValidationAsync(response, ct);
        Assert.True(Problem.NamesField(errors, "userId"), $"errors{{}} should name userId: {errors}");
    }

    [Fact]
    [Trait("Rule", "API-3")]
    public async Task Demo_sign_in_with_an_unknown_field_is_400()
    {
        var ct = TestContext.Current.CancellationToken;

        var response = await factory.CreateClient().PostAsync(
            "/api/demo-sessions", RawJson("""{"userId":"0193b2c0-0000-7000-8000-000000000611","role":"Admin"}"""), ct);

        var errors = await Problem.AssertValidationAsync(response, ct);
        Assert.True(Problem.NamesField(errors, "role"), $"errors{{}} should name role: {errors}");
    }
}
