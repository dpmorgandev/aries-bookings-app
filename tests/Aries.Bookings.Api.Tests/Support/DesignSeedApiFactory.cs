using System.Collections.Concurrent;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Time.Testing;

namespace Aries.Bookings.Api.Tests.Support;

/// <summary>
/// The app as e2e C1 runs it: a fresh database, <c>Seed:Enabled=true</c>, and the clock at seed.json's <c>now</c>
/// (2026-11-23T10:00:00Z, e2e C1's <c>Clock:FixedNow</c>). <see cref="DesignClock"/> is the app's
/// <see cref="TimeProvider"/> here, read by the seed at start and by every use case after it; the base class's
/// <see cref="ApiFactory.Clock"/> (at <see cref="TestClock.Now"/>, a day later) is not the app's clock in this factory.
/// The seed password is made at run time; seeded users sign in through the real <c>POST /api/sessions</c>.
/// </summary>
public sealed class DesignSeedApiFactory(PostgresFixture postgres) : ApiFactory(postgres)
{
    private readonly ConcurrentDictionary<string, Lazy<Task<HttpClient>>> signedIn = new();

    public FakeTimeProvider DesignClock { get; } = new(DesignSeed.Now);

    /// <summary>Made at run time, one per factory: it protects only this test run's throwaway database.</summary>
    public string TestDemoPassword { get; } = TestSecrets.NewPassword();

    /// <summary>
    /// A client signed in as the seeded user of that name, once per factory (sign-in allows 10 a minute per client,
    /// api-contract C3.8). Testing C5: the real sign-in route with the seed password, never a forged token.
    /// </summary>
    public Task<HttpClient> SignedInAsAsync(string seededName) =>
        signedIn.GetOrAdd(seededName, name => new Lazy<Task<HttpClient>>(() => SignInAsync(DesignSeed.User(name).Email))).Value;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.UseSetting("Seed:Enabled", "true");
        builder.UseSetting("Seed:DemoPassword", TestDemoPassword);
    }

    protected override void ConfigureExtraTestServices(IServiceCollection services)
    {
        services.RemoveAll<TimeProvider>();
        services.AddSingleton<TimeProvider>(DesignClock);
    }

    private async Task<HttpClient> SignInAsync(string email)
    {
        var ct = TestContext.Current.CancellationToken;
        var response = await CreateClient().PostAsJsonAsync("/api/sessions", new { email, password = TestDemoPassword }, ct);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var token = Json.String(await Json.ReadAsync(response, ct), "accessToken");
        Assert.False(string.IsNullOrWhiteSpace(token));
        return CreateClientWithToken(token!);
    }

    /// <summary>Every item of <c>GET {path}</c> across its pages (api-contract C9 <c>Page&lt;T&gt;</c>, pageSize at its max of 100).</summary>
    public static async Task<IReadOnlyList<JsonElement>> AllPagesAsync(HttpClient client, string path, CancellationToken ct)
    {
        var items = new List<JsonElement>();
        var separator = path.Contains('?') ? '&' : '?';
        for (var page = 1; ; page++)
        {
            var response = await client.GetAsync($"{path}{separator}page={page}&pageSize=100", ct);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var body = await Json.ReadAsync(response, ct);
            var pageItems = Json.Array(body, "items");
            items.AddRange(pageItems);
            var totalCount = Json.Property(body, "totalCount").GetInt32();
            if (pageItems.Count == 0 || items.Count >= totalCount)
            {
                return items;
            }
        }
    }
}
