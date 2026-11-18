using System.Net;
using System.Net.Http.Json;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Platform;

/// <summary>
/// F2-2.2 (API-1: standard verbs and status codes; api-contract C5.4 offers no DELETE, C2.1 makes every 4xx a
/// problem). A verb the contract does not offer on a real collection is 405 with <c>Allow</c>, and changes nothing.
/// </summary>
public sealed class UnofferedVerbTests(SeededApiFactory factory) : IClassFixture<SeededApiFactory>
{
    private async Task<HttpClient> SignInAsTheSeededDemoMemberAsync(CancellationToken ct)
    {
        var accounts = await factory.CreateClient().GetAsync("/api/demo-accounts", ct);
        Assert.Equal(HttpStatusCode.OK, accounts.StatusCode);
        var member = Assert.Single(
            (await Json.ReadAsync(accounts, ct)).EnumerateArray(),
            account => Json.String(account, "role") == "Member");

        var response = await factory.CreateClient().PostAsJsonAsync(
            "/api/demo-sessions", new { userId = Json.Property(member, "userId").GetGuid() }, ct);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var token = Json.String(await Json.ReadAsync(response, ct), "accessToken");
        Assert.False(string.IsNullOrWhiteSpace(token));
        return factory.CreateClientWithToken(token!);
    }

    private static async Task<List<string>> ResourceItemsAsync(HttpClient client, CancellationToken ct)
    {
        var response = await client.GetAsync("/api/resources", ct);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return [.. Json.Array(await Json.ReadAsync(response, ct), "items").Select(item => item.GetRawText())];
    }

    [Fact]
    [Trait("Rule", "API-1")]
    public async Task Member_DELETE_on_the_resources_collection_is_405_allowing_GET_and_changes_nothing()
    {
        var ct = TestContext.Current.CancellationToken;
        var member = await SignInAsTheSeededDemoMemberAsync(ct);
        var before = await ResourceItemsAsync(member, ct);
        Assert.NotEmpty(before);

        var response = await member.DeleteAsync("/api/resources", ct);

        var problem = await Problem.AssertAsync(response, HttpStatusCode.MethodNotAllowed, ct);
        Assert.Equal("/api/resources", Json.String(problem, "instance"));
        var allowed = response.Content.Headers.Allow.Concat(
            response.Headers.TryGetValues("Allow", out var values) ? values : []);
        Assert.Contains(
            "GET",
            allowed.SelectMany(value => value.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)));
        Assert.Equal(before, await ResourceItemsAsync(member, ct));
    }
}
