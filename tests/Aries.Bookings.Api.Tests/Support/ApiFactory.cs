using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Domain.Users;
using Aries.Bookings.Services.Ports;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Time.Testing;
using Npgsql;

namespace Aries.Bookings.Api.Tests.Support;

public sealed record SignedInUser(HttpClient Client, TestUser User, string AccessToken);

/// <summary>
/// Testing C5: one factory (and one database, <c>t_&lt;class&gt;_&lt;8 hex&gt;</c>) per test class. App start runs the
/// real migrations against it. The clock is a <see cref="FakeTimeProvider"/> at <see cref="TestClock.Now"/>.
/// </summary>
public class ApiFactory(PostgresFixture postgres) : WebApplicationFactory<Program>, IAsyncLifetime
{
    /// <summary>A test-only HS256 key (≥ 32 bytes). Not a secret: it signs nothing outside this test run.</summary>
    public const string TestSigningKey = "aries-bookings-api-tests-only-signing-key-0123456789";

    private int sequence;

    public FakeTimeProvider Clock { get; } = new(TestClock.Now);

    /// <summary>The class's own database; also <c>ConnectionStrings:Migrations</c>.</summary>
    public string DatabaseConnectionString { get; private set; } = string.Empty;

    protected virtual bool DemoPickerEnabled => true;

    /// <summary>
    /// <c>ConnectionStrings:Bookings</c> (app traffic). The health tests point it at a closed port; null leaves the key
    /// out of configuration altogether (F2-2.1).
    /// </summary>
    protected virtual string? AppConnectionString => DatabaseConnectionString;

    public async ValueTask InitializeAsync()
    {
        var className = TestContext.Current.TestClass?.TestClassSimpleName ?? "class";
        var safe = new string(className.ToLowerInvariant().Where(char.IsAsciiLetterOrDigit).ToArray());
        var name = $"t_{safe[..Math.Min(safe.Length, 40)]}_{Guid.NewGuid().ToString("N")[..8]}";
        DatabaseConnectionString = await postgres.CreateDatabaseAsync(name, TestContext.Current.CancellationToken);
    }

    protected virtual void ConfigureExtraTestServices(IServiceCollection services)
    {
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        if (AppConnectionString is { } appConnectionString)
        {
            builder.UseSetting("ConnectionStrings:Bookings", appConnectionString);
        }

        builder.UseSetting("ConnectionStrings:Migrations", DatabaseConnectionString);
        builder.UseSetting("Auth:SigningKey", TestSigningKey);
        builder.UseSetting("Seed:Enabled", "false");
        builder.UseSetting("Demo:PickerEnabled", DemoPickerEnabled ? "true" : "false");
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<TimeProvider>();
            services.AddSingleton<TimeProvider>(Clock);
            ConfigureExtraTestServices(services);
        });
    }

    public int NextNumber() => Interlocked.Increment(ref sequence);

    public async Task<NpgsqlConnection> OpenDatabaseAsync(CancellationToken ct)
    {
        var connection = new NpgsqlConnection(DatabaseConnectionString);
        await connection.OpenAsync(ct);
        return connection;
    }

    /// <summary>Fails on an assertion (not an SQL error) when the F2 migration has not created the table.</summary>
    public async Task AssertTableExistsAsync(string table, CancellationToken ct)
    {
        _ = Services; // start the host, so its start-up migrations have run
        await using var connection = await OpenDatabaseAsync(ct);
        await using var command = new NpgsqlCommand("SELECT to_regclass(@name) IS NOT NULL", connection);
        command.Parameters.AddWithValue("name", "public." + table);
        var exists = (bool)(await command.ExecuteScalarAsync(ct))!;
        Assert.True(exists, $"Table '{table}' does not exist: the migrations did not run at app start (DATA-1).");
    }

    /// <summary>
    /// A user unique within this factory (id, name and email from a counter, never random). Only the password is
    /// made at run time (<see cref="TestSecrets.NewPassword"/>), so none is written in the repository.
    /// </summary>
    public TestUser NewUser(Role role, params string[] flags)
    {
        var n = NextNumber();
        return new TestUserBuilder()
            .WithId(new Guid($"0193b2c1-0000-7000-8000-{n:x12}"))
            .WithName($"Test {role} {n}")
            .WithEmail($"test.{role.ToString().ToLowerInvariant()}.{n}@example.org")
            .WithPassword(TestSecrets.NewPassword())
            .WithRole(role)
            .WithFlags(flags)
            .Build();
    }

    /// <summary>Inserts a user row as data-model C6 defines it, its password hashed by the app's own hasher.</summary>
    public async Task InsertUserAsync(TestUser user, CancellationToken ct)
    {
        await AssertTableExistsAsync("users", ct);
        string hash;
        using (var scope = Services.CreateScope())
        {
            var hasher = scope.ServiceProvider.GetService<IPasswordHasher>();
            Assert.NotNull(hasher);
            hash = hasher.Hash(user.Password);
        }

        await using var connection = await OpenDatabaseAsync(ct);
        await using var command = new NpgsqlCommand(
            """
            INSERT INTO users (id, name, email, password_hash, role, flags, is_active, created_at)
            VALUES (@id, @name, @email, @hash, @role, @flags, @active, @created)
            """,
            connection);
        command.Parameters.AddWithValue("id", user.Id);
        command.Parameters.AddWithValue("name", user.Name);
        command.Parameters.AddWithValue("email", user.Email);
        command.Parameters.AddWithValue("hash", hash);
        command.Parameters.AddWithValue("role", user.Role.ToString());
        command.Parameters.AddWithValue("flags", user.Flags.ToArray());
        command.Parameters.AddWithValue("active", user.IsActive);
        command.Parameters.AddWithValue("created", TestClock.Now);
        await command.ExecuteNonQueryAsync(ct);
    }

    /// <summary>Inserts a resource row as data-model C6 defines it (the type rows come from the migration).</summary>
    public async Task InsertResourceAsync(TestResource resource, CancellationToken ct)
    {
        await AssertTableExistsAsync("resources", ct);
        await using var connection = await OpenDatabaseAsync(ct);
        await using var command = new NpgsqlCommand(
            """
            INSERT INTO resources (id, type_code, name, name_key, location, description, seats, features, plate,
                                   is_retired, retired_at, created_at)
            VALUES (@id, @type, @name, @nameKey, @location, @description, @seats, @features, @plate,
                    @retired, @retiredAt, @created)
            """,
            connection);
        command.Parameters.AddWithValue("id", resource.Id);
        command.Parameters.AddWithValue("type", resource.Type);
        command.Parameters.AddWithValue("name", resource.Name);
        command.Parameters.AddWithValue("nameKey", resource.Name.Trim().ToLowerInvariant());
        command.Parameters.AddWithValue("location", resource.Location);
        command.Parameters.AddWithValue("description", resource.Description);
        command.Parameters.Add(new NpgsqlParameter<int?>("seats", resource.Seats));
        command.Parameters.AddWithValue("features", resource.Features.ToArray());
        command.Parameters.Add(new NpgsqlParameter<string?>("plate", resource.Plate));
        command.Parameters.AddWithValue("retired", resource.IsRetired);
        command.Parameters.Add(new NpgsqlParameter<DateTimeOffset?>("retiredAt", resource.RetiredAt));
        command.Parameters.AddWithValue("created", TestClock.Now);
        await command.ExecuteNonQueryAsync(ct);
    }

    /// <summary>Testing C5: inserts a user and signs in through the real <c>POST /api/sessions</c>.</summary>
    public async Task<SignedInUser> SignInAs(Role role, params string[] flags)
    {
        var user = NewUser(role, flags);
        return await SignInAs(user);
    }

    public async Task<SignedInUser> SignInAs(TestUser user)
    {
        var ct = TestContext.Current.CancellationToken;
        await InsertUserAsync(user, ct);
        var response = await CreateClient().PostAsJsonAsync(
            "/api/sessions", new { email = user.Email, password = user.Password }, ct);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var session = await Json.ReadAsync(response, ct);
        var token = Json.String(session, "accessToken");
        Assert.False(string.IsNullOrWhiteSpace(token));
        return new SignedInUser(CreateClientWithToken(token!), user, token!);
    }

    public HttpClient CreateClientWithToken(string token)
    {
        var client = CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    private readonly SemaphoreSlim sharedSignIn = new(1, 1);
    private SignedInUser? sharedAdmin;
    private SignedInUser? sharedMember;

    /// <summary>
    /// One Admin per factory (one class), signed in once: sign-in allows 10 a minute per client (api-contract C3.8),
    /// so a class signs in fresh users only where a test needs its own.
    /// </summary>
    public async Task<SignedInUser> SharedAdminAsync()
    {
        await sharedSignIn.WaitAsync(TestContext.Current.CancellationToken);
        try
        {
            return sharedAdmin ??= await SignInAs(Role.Admin);
        }
        finally
        {
            sharedSignIn.Release();
        }
    }

    /// <summary>One Member per factory, signed in once (see <see cref="SharedAdminAsync"/>).</summary>
    public async Task<SignedInUser> SharedMemberAsync()
    {
        await sharedSignIn.WaitAsync(TestContext.Current.CancellationToken);
        try
        {
            return sharedMember ??= await SignInAs(Role.Member);
        }
        finally
        {
            sharedSignIn.Release();
        }
    }

    /// <summary>Signs an existing user in again through the real <c>POST /api/sessions</c> (e.g. after the clock moved past the token).</summary>
    public async Task<HttpClient> SignInAgainAs(TestUser user)
    {
        var ct = TestContext.Current.CancellationToken;
        var response = await CreateClient().PostAsJsonAsync(
            "/api/sessions", new { email = user.Email, password = user.Password }, ct);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var token = Json.String(await Json.ReadAsync(response, ct), "accessToken");
        Assert.False(string.IsNullOrWhiteSpace(token));
        return CreateClientWithToken(token!);
    }

    /// <summary>How many <c>users</c> rows hold this (normalised) email.</summary>
    public async Task<long> CountUsersWithEmailAsync(string email, CancellationToken ct)
    {
        await using var connection = await OpenDatabaseAsync(ct);
        await using var command = new NpgsqlCommand("SELECT count(*) FROM users WHERE email = @email", connection);
        command.Parameters.AddWithValue("email", email);
        return (long)(await command.ExecuteScalarAsync(ct))!;
    }

    /// <summary>How many <c>resources</c> rows of this type hold this name, in any case.</summary>
    public async Task<long> CountResourcesNamedAsync(string type, string name, CancellationToken ct)
    {
        await using var connection = await OpenDatabaseAsync(ct);
        await using var command = new NpgsqlCommand(
            "SELECT count(*) FROM resources WHERE type_code = @type AND lower(name) = lower(@name)", connection);
        command.Parameters.AddWithValue("type", type);
        command.Parameters.AddWithValue("name", name);
        return (long)(await command.ExecuteScalarAsync(ct))!;
    }
}
