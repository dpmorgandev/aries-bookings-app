using System.Net;
using System.Net.Http.Json;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Domain.Users;
using Microsoft.AspNetCore.Hosting;
using Npgsql;

namespace Aries.Bookings.Api.Tests.Support;

/// <summary>
/// F2-2.1 (DATA-1, architecture C10): set up as <see cref="ApiFactory"/> (Testing, <c>ConnectionStrings:Migrations</c>
/// on the class's database, <c>Auth:SigningKey</c> set), but with <c>ConnectionStrings:Bookings</c> removed. The app
/// must refuse to start.
/// </summary>
public sealed class MissingAppConnectionStringApiFactory(PostgresFixture postgres) : ApiFactory(postgres)
{
    // Null: the setting is not written at all (UseSetting(key, null) would leave an empty string behind).
    protected override string? AppConnectionString => null;

    /// <summary>Text that would leak a connection string: the one configured string, its parts, and its keys.</summary>
    public IReadOnlyList<string> ConnectionStringTexts()
    {
        var parts = new NpgsqlConnectionStringBuilder(DatabaseConnectionString);
        return [DatabaseConnectionString, parts.Database!, "Host=", "Database=", "Username="];
    }
}

/// <summary>
/// F2-2.2 (API-1): the real demo seed (data-model C10) runs at start, so the seeded demo Member and the seeded
/// resources exist. The demo password is made at run time; sign-in goes through the demo picker, never a password.
/// </summary>
public sealed class SeededApiFactory(PostgresFixture postgres) : ApiFactory(postgres)
{
    /// <summary>The seeded admin Priya Shah's fixed id (data-model C10; DemoSeed's user 1).</summary>
    public static readonly Guid PriyaShahId = new("00000000-0000-4000-8000-100000000001");

    private readonly SemaphoreSlim seededSignIn = new(1, 1);
    private SignedInUser? seededAdmin;

    /// <summary>Made at run time, one per factory: it protects only this test run's throwaway database.</summary>
    public string TestDemoPassword { get; } = TestSecrets.NewPassword();

    /// <summary>The seeded admin as the seed writes her: active, flag <c>demo</c>, not a driver; the run's seed password.</summary>
    public TestUser PriyaShah => new TestUserBuilder()
        .WithId(PriyaShahId)
        .WithName("Priya Shah")
        .WithEmail("priya.shah@example.com")
        .WithPassword(TestDemoPassword)
        .WithRole(Role.Admin)
        .WithFlags(User.DemoFlag)
        .Build();

    /// <summary>
    /// Priya Shah, signed in once per factory through the real <c>POST /api/sessions</c> with the seed password
    /// (testing C5: never a forged token).
    /// </summary>
    public async Task<SignedInUser> SeededAdminAsync()
    {
        await seededSignIn.WaitAsync(TestContext.Current.CancellationToken);
        try
        {
            if (seededAdmin is null)
            {
                var ct = TestContext.Current.CancellationToken;
                var priya = PriyaShah;
                var response = await CreateClient().PostAsJsonAsync(
                    "/api/sessions", new { email = priya.Email, password = priya.Password }, ct);
                Assert.Equal(HttpStatusCode.Created, response.StatusCode);
                var token = Json.String(await Json.ReadAsync(response, ct), "accessToken");
                Assert.False(string.IsNullOrWhiteSpace(token));
                seededAdmin = new SignedInUser(CreateClientWithToken(token!), priya, token!);
            }

            return seededAdmin;
        }
        finally
        {
            seededSignIn.Release();
        }
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.UseSetting("Seed:Enabled", "true");
        builder.UseSetting("Seed:DemoPassword", TestDemoPassword);
    }
}
