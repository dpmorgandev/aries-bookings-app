using Microsoft.EntityFrameworkCore;

namespace Aries.Bookings.Persistence;

/// <summary>The one context: repositories, the audit log and the unit of work share it per request (architecture C7).</summary>
public sealed class BookingsDbContext(DbContextOptions<BookingsDbContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(BookingsDbContext).Assembly);
}
