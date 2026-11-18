using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Aries.Bookings.Persistence;

/// <summary>Design time only (<c>dotnet ef migrations add</c>); it never connects, but the connection string must still be set.</summary>
internal sealed class BookingsDbContextFactory : IDesignTimeDbContextFactory<BookingsDbContext>
{
    private const string SettingName = "ConnectionStrings__Migrations";

    public BookingsDbContext CreateDbContext(string[] args)
    {
        var connection = Environment.GetEnvironmentVariable(SettingName);
        if (string.IsNullOrWhiteSpace(connection))
        {
            throw new InvalidOperationException($"{SettingName} is not set. Set it as an environment variable before running dotnet ef.");
        }

        var options = new DbContextOptionsBuilder<BookingsDbContext>();
        PersistenceServiceCollectionExtensions.Configure(options, connection);
        return new BookingsDbContext(options.Options);
    }
}
