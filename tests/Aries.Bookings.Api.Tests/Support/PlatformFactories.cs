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
/// resources exist. The demo password is a test-only value; sign-in goes through the demo picker, never a password.
/// </summary>
public sealed class SeededApiFactory(PostgresFixture postgres) : ApiFactory(postgres)
{
    /// <summary>Not a secret: it protects only the demo accounts of this test run's throwaway database.</summary>
    public const string TestDemoPassword = "aries-api-tests-only-demo-pass-0001";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.UseSetting("Seed:Enabled", "true");
        builder.UseSetting("Seed:DemoPassword", TestDemoPassword);
    }
}
