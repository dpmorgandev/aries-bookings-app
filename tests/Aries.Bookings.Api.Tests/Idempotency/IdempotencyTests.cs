using System.Net;
using System.Text.Json;
using Aries.Bookings.Api.Tests.Support;
using Aries.Bookings.Domain.Users;
using Npgsql;

namespace Aries.Bookings.Api.Tests.Idempotency;

/// <summary>
/// API-5 on <c>POST /api/users</c> and <c>POST /api/resources</c> (api-contract C11, architecture C16, testing C6):
/// replay, key reuse, per-user scope, a refused first request, parallel retries, the key's shape and no key at all.
/// </summary>
public sealed class IdempotencyTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string ReusedType = "/problems/idempotency-key-reused";

    private static object UserBody(string name, string email) => new { name, email, role = "Member", isDriver = false };

    private static object RoomBody(string name) => new
    {
        name,
        type = "Room",
        location = "Test floor 8",
        description = "Bright room on the corner",
        seats = 6,
        features = new[] { "Whiteboard" },
        plate = (string?)null,
    };

    private async Task<Guid?> UserIdWithEmailAsync(string email, CancellationToken ct)
    {
        await using var connection = await factory.OpenDatabaseAsync(ct);
        await using var command = new NpgsqlCommand("SELECT id FROM users WHERE email = @email", connection);
        command.Parameters.AddWithValue("email", email);
        return await command.ExecuteScalarAsync(ct) as Guid?;
    }

    private static async Task AssertReplayOfAsync(HttpResponseMessage first, HttpResponseMessage second, CancellationToken ct)
    {
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(first.StatusCode, second.StatusCode);
        Assert.True(Http.IsReplay(second), "The repeat carries Idempotent-Replayed: true (api-contract C11.4).");
        Assert.False(Http.IsReplay(first), "The first response is not a replay.");
        Assert.Equal(Http.LocationPath(first), Http.LocationPath(second));
        Assert.True(
            JsonElement.DeepEquals(await Json.ReadAsync(first, ct), await Json.ReadAsync(second, ct)),
            "The repeat returns the first response's body.");
    }

    private static async Task AssertKeyReusedAsync(HttpResponseMessage response, CancellationToken ct)
    {
        var problem = await Problem.AssertAsync(response, HttpStatusCode.UnprocessableEntity, ct);
        Assert.Equal(ReusedType, Json.String(problem, "type"));
        Assert.Equal("Idempotency key reused", Json.String(problem, "title"));
        Assert.Equal("API-5", Json.String(problem, "ruleId"));
    }

    [Fact]
    [Trait("Rule", "API-5")]
    public async Task Same_key_and_body_on_POST_users_replays_the_first_201_and_writes_one_user_and_one_entry()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await factory.SharedAdminAsync();
        var body = UserBody("Ines Okoro", "ines.okoro@example.org");

        var first = await Http.PostAsync(admin.Client, "/api/users", body, ct, idempotencyKey: "f3-users-replay-1");
        var second = await Http.PostAsync(admin.Client, "/api/users", body, ct, idempotencyKey: "f3-users-replay-1");

        await AssertReplayOfAsync(first, second, ct);
        Assert.Equal(1, await factory.CountUsersWithEmailAsync("ines.okoro@example.org", ct));
        var id = await UserIdWithEmailAsync("ines.okoro@example.org", ct);
        Assert.Single(await AuditRows.ForEntityAsync(factory, id!.Value, ct));
    }

    [Fact]
    [Trait("Rule", "API-5")]
    public async Task Same_key_and_body_on_POST_resources_replays_the_first_201_and_writes_one_resource_and_one_entry()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await factory.SharedAdminAsync();

        var first = await Http.PostAsync(admin.Client, "/api/resources", RoomBody("Sycamore"), ct, idempotencyKey: "f3-resources-replay-1");
        var second = await Http.PostAsync(admin.Client, "/api/resources", RoomBody("Sycamore"), ct, idempotencyKey: "f3-resources-replay-1");

        await AssertReplayOfAsync(first, second, ct);
        Assert.Equal(1, await factory.CountResourcesNamedAsync("Room", "Sycamore", ct));
        var id = Json.Property(await Json.ReadAsync(first, ct), "id").GetGuid();
        Assert.Single(await AuditRows.ForEntityAsync(factory, id, ct));
    }

    [Fact]
    [Trait("Rule", "API-5")]
    public async Task Same_key_with_a_different_body_on_POST_users_is_422_key_reused_and_writes_nothing()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await factory.SharedAdminAsync();
        var first = await Http.PostAsync(admin.Client, "/api/users", UserBody("Petra Lind", "petra.lind@example.org"), ct, idempotencyKey: "f3-users-reuse-1");
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        var before = await AuditRows.CountAsync(factory, ct);

        var second = await Http.PostAsync(admin.Client, "/api/users", UserBody("Petra Lindqvist", "petra.lindqvist@example.org"), ct, idempotencyKey: "f3-users-reuse-1");

        await AssertKeyReusedAsync(second, ct);
        Assert.Equal(0, await factory.CountUsersWithEmailAsync("petra.lindqvist@example.org", ct));
        Assert.Equal(before, await AuditRows.CountAsync(factory, ct));
    }

    [Fact]
    [Trait("Rule", "API-5")]
    public async Task Same_key_with_a_different_body_on_POST_resources_is_422_key_reused_and_writes_nothing()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await factory.SharedAdminAsync();
        var first = await Http.PostAsync(admin.Client, "/api/resources", RoomBody("Tamarind"), ct, idempotencyKey: "f3-resources-reuse-1");
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        var before = await AuditRows.CountAsync(factory, ct);

        var second = await Http.PostAsync(admin.Client, "/api/resources", RoomBody("Tamarind West"), ct, idempotencyKey: "f3-resources-reuse-1");

        await AssertKeyReusedAsync(second, ct);
        Assert.Equal(0, await factory.CountResourcesNamedAsync("Room", "Tamarind West", ct));
        Assert.Equal(before, await AuditRows.CountAsync(factory, ct));
    }

    [Fact]
    [Trait("Rule", "API-5")]
    public async Task Same_key_on_another_route_is_422_key_reused()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await factory.SharedAdminAsync();
        var first = await Http.PostAsync(admin.Client, "/api/users", UserBody("Rafe Collins", "rafe.collins@example.org"), ct, idempotencyKey: "f3-cross-route-1");
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);

        var second = await Http.PostAsync(admin.Client, "/api/resources", RoomBody("Rafe Room"), ct, idempotencyKey: "f3-cross-route-1");

        await AssertKeyReusedAsync(second, ct);
        Assert.Equal(0, await factory.CountResourcesNamedAsync("Room", "Rafe Room", ct));
    }

    [Fact]
    [Trait("Rule", "API-5")]
    public async Task The_same_key_from_two_admins_gives_two_independent_results()
    {
        var ct = TestContext.Current.CancellationToken;
        var first = await factory.SharedAdminAsync();
        var second = await factory.SignInAs(Role.Admin);

        var mine = await Http.PostAsync(first.Client, "/api/users", UserBody("Sana Iqbal", "sana.iqbal@example.org"), ct, idempotencyKey: "f3-shared-key-1");
        var theirs = await Http.PostAsync(second.Client, "/api/users", UserBody("Tomas Ruiz", "tomas.ruiz@example.org"), ct, idempotencyKey: "f3-shared-key-1");

        Assert.Equal(HttpStatusCode.Created, mine.StatusCode);
        Assert.Equal(HttpStatusCode.Created, theirs.StatusCode);
        Assert.False(Http.IsReplay(theirs));
        Assert.Equal("Tomas Ruiz", Json.String(await Json.ReadAsync(theirs, ct), "name"));
        Assert.Equal(1, await factory.CountUsersWithEmailAsync("sana.iqbal@example.org", ct));
        Assert.Equal(1, await factory.CountUsersWithEmailAsync("tomas.ruiz@example.org", ct));
    }

    [Fact]
    [Trait("Rule", "API-5")]
    public async Task Refused_first_request_stores_nothing_so_the_same_key_with_a_corrected_body_is_201()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await factory.SharedAdminAsync();
        var taken = await Http.PostAsync(admin.Client, "/api/users", UserBody("Uma Patel", "uma.patel@example.org"), ct);
        Assert.Equal(HttpStatusCode.Created, taken.StatusCode);

        var refused = await Http.PostAsync(admin.Client, "/api/users", UserBody("Uma Patel", "UMA.PATEL@example.org"), ct, idempotencyKey: "f3-refused-first-1");
        var corrected = await Http.PostAsync(admin.Client, "/api/users", UserBody("Uma Patel", "uma.patel2@example.org"), ct, idempotencyKey: "f3-refused-first-1");

        var problem = await Problem.AssertRuleAsync(refused, HttpStatusCode.Conflict, "USER-1", ct);
        Problem.AssertWords(problem, SignedWords.EmailAlreadyUsedTitle, SignedWords.EmailAlreadyUsed("UMA.PATEL@example.org"));
        Assert.Equal(HttpStatusCode.Created, corrected.StatusCode);
        Assert.False(Http.IsReplay(corrected));
        Assert.Equal(1, await factory.CountUsersWithEmailAsync("uma.patel2@example.org", ct));
    }

    [Fact]
    [Trait("Rule", "API-5")]
    public async Task Ten_parallel_requests_with_one_key_write_one_user_and_one_entry_and_none_is_a_500()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await factory.SharedAdminAsync();
        var body = UserBody("Vera Holm", "vera.holm@example.org");

        var responses = await Task.WhenAll(Enumerable.Range(0, 10).Select(_ =>
            Http.PostAsync(admin.Client, "/api/users", body, ct, idempotencyKey: "f3-parallel-1")));

        Assert.All(responses, response => Assert.True((int)response.StatusCode < 500, $"A parallel retry answered {(int)response.StatusCode}."));
        Assert.Contains(responses, response => response.StatusCode == HttpStatusCode.Created);
        Assert.All(responses, response => Assert.Contains(response.StatusCode, new[] { HttpStatusCode.Created, HttpStatusCode.Conflict }));
        Assert.Equal(1, await factory.CountUsersWithEmailAsync("vera.holm@example.org", ct));
        var id = await UserIdWithEmailAsync("vera.holm@example.org", ct);
        Assert.Single(await AuditRows.ForEntityAsync(factory, id!.Value, ct));
    }

    [Fact]
    [Trait("Rule", "API-5")]
    public async Task Without_a_key_POST_users_still_creates_201()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await factory.SharedAdminAsync();

        var response = await Http.PostAsync(admin.Client, "/api/users", UserBody("Wes Turner", "wes.turner@example.org"), ct);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.False(Http.IsReplay(response));
        Assert.Equal(1, await factory.CountUsersWithEmailAsync("wes.turner@example.org", ct));
    }

    [Fact]
    [Trait("Rule", "API-5")]
    public async Task Without_a_key_POST_resources_still_creates_201()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await factory.SharedAdminAsync();

        var response = await Http.PostAsync(admin.Client, "/api/resources", RoomBody("Wisteria"), ct);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(1, await factory.CountResourcesNamedAsync("Room", "Wisteria", ct));
    }

    [Fact]
    [Trait("Rule", "API-5")]
    public async Task Key_of_64_allowed_characters_is_accepted()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await factory.SharedAdminAsync();
        var key = "f3-" + new string('K', 61);

        var response = await Http.PostAsync(admin.Client, "/api/users", UserBody("Xena Ford", "xena.ford@example.org"), ct, idempotencyKey: key);

        Assert.Equal(64, key.Length);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    [Trait("Rule", "API-5")]
    public async Task Key_of_65_characters_is_400_naming_the_header_and_writes_nothing()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await factory.SharedAdminAsync();
        var key = "f3-" + new string('K', 62);

        var response = await Http.PostAsync(admin.Client, "/api/users", UserBody("Yara Long", "yara.long@example.org"), ct, idempotencyKey: key);

        var errors = await Problem.AssertValidationAsync(response, ct);
        Assert.True(Problem.NamesField(errors, Http.IdempotencyKey), $"Expected an error naming Idempotency-Key: {errors}");
        Assert.Equal(0, await factory.CountUsersWithEmailAsync("yara.long@example.org", ct));
    }

    [Fact]
    [Trait("Rule", "API-5")]
    public async Task Key_with_a_character_outside_letters_digits_and_hyphen_is_400_naming_the_header()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await factory.SharedAdminAsync();

        var response = await Http.PostAsync(admin.Client, "/api/resources", RoomBody("Zelkova"), ct, idempotencyKey: "f3_resources_key");

        var errors = await Problem.AssertValidationAsync(response, ct);
        Assert.True(Problem.NamesField(errors, Http.IdempotencyKey), $"Expected an error naming Idempotency-Key: {errors}");
        Assert.Equal(0, await factory.CountResourcesNamedAsync("Room", "Zelkova", ct));
    }

    [Fact]
    [Trait("Rule", "API-5")]
    public async Task Update_ignores_the_header_so_two_different_PUTs_with_one_key_both_apply()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await factory.SharedAdminAsync();
        var created = await Http.PostAsync(admin.Client, "/api/users", UserBody("Abel Grant", "abel.grant@example.org"), ct);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var id = Json.Property(await Json.ReadAsync(created, ct), "id").GetGuid();

        var first = await Http.SendJsonAsync(admin.Client, HttpMethod.Put, $"/api/users/{id}", UserBody("Abel Grant-Rowe", "abel.grant@example.org"), ct, idempotencyKey: "f3-put-key-1");
        var second = await Http.SendJsonAsync(admin.Client, HttpMethod.Put, $"/api/users/{id}", UserBody("Abel Rowe", "abel.grant@example.org"), ct, idempotencyKey: "f3-put-key-1");

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.Equal("Abel Rowe", Json.String(await Json.ReadAsync(second, ct), "name"));
    }
}
