using Aries.Bookings.Persistence.Records;
using Aries.Bookings.Persistence.Repositories;
using Aries.Bookings.Persistence.Seed;
using Aries.Bookings.Services.Ports;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Aries.Bookings.Persistence;

public static class PersistenceServiceCollectionExtensions
{
    /// <summary>Registers the context on app traffic (<c>ConnectionStrings:Bookings</c>), the repositories and the readiness check.</summary>
    public static IServiceCollection AddPersistence(this IServiceCollection services)
    {
        services.AddDbContext<BookingsDbContext>((provider, options) =>
            Configure(options, ConnectionString(provider.GetRequiredService<IConfiguration>(), "Bookings")));
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IDemoAccountRepository, DemoAccountRepository>();
        services.AddScoped<IResourceRepository, ResourceRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddHealthChecks().AddDbContextCheck<BookingsDbContext>("database");
        return services;
    }

    /// <summary>
    /// Start-up (architecture C11): migrates on the direct connection, seeds an empty database when a demo password
    /// is given, and sweeps expired idempotency keys. The app does not listen until this returns.
    /// </summary>
    public static async Task MigrateDatabaseAsync(
        this IServiceProvider services, string? seedDemoPassword, CancellationToken ct)
    {
        var clock = services.GetRequiredService<TimeProvider>();
        var options = new DbContextOptionsBuilder<BookingsDbContext>();
        Configure(options, ConnectionString(services.GetRequiredService<IConfiguration>(), "Migrations"));
        if (seedDemoPassword is not null)
        {
            var hasher = services.GetRequiredService<IPasswordHasher>();
            options.UseAsyncSeeding((context, _, token) =>
                DemoSeed.RunAsync((BookingsDbContext)context, seedDemoPassword, hasher, clock.GetUtcNow(), token));
        }

        await using var db = new BookingsDbContext(options.Options);
        await db.Database.MigrateAsync(ct);
        var now = clock.GetUtcNow();
        await db.Set<IdempotencyKeyRecord>().Where(key => key.ExpiresAt <= now).ExecuteDeleteAsync(ct);
    }

    private static string ConnectionString(IConfiguration configuration, string name) =>
        configuration.GetConnectionString(name)
        ?? throw new InvalidOperationException($"ConnectionStrings:{name} is not set. Set it as an environment variable or a user secret.");

    internal static void Configure(DbContextOptionsBuilder options, string connectionString) =>
        options.UseNpgsql(connectionString).UseSnakeCaseNamingConvention();
}
