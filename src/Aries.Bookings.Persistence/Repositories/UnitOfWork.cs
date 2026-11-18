using Aries.Bookings.Services.Ports;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Aries.Bookings.Persistence.Repositories;

internal sealed class UnitOfWork(BookingsDbContext db) : IUnitOfWork
{
    private IDbContextTransaction? transaction;

    public async Task BeginAsync(CancellationToken ct) => transaction ??= await db.Database.BeginTransactionAsync(ct);

    public async Task SaveChangesAsync(CancellationToken ct)
    {
        await db.SaveChangesAsync(ct);
        if (transaction is not null)
        {
            await transaction.CommitAsync(ct);
            await transaction.DisposeAsync();
            transaction = null;
        }
    }
}
