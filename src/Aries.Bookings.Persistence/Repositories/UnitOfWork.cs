using Aries.Bookings.Services;
using Aries.Bookings.Services.Ports;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Npgsql;

namespace Aries.Bookings.Persistence.Repositories;

internal sealed class UnitOfWork(BookingsDbContext db) : IUnitOfWork
{
    private const string UniqueViolation = "23505";

    /// <summary>23P01: BOOK-1's exclusion constraint refused an overlapping active booking.</summary>
    private const string ExclusionViolation = "23P01";

    private IDbContextTransaction? transaction;

    public async Task BeginAsync(CancellationToken ct) => transaction ??= await db.Database.BeginTransactionAsync(ct);

    /// <summary>
    /// Architecture C5: a unique index's or the exclusion constraint's refusal, or a stale <c>xmin</c> becomes a
    /// <see cref="PersistenceConflictException"/>. A transaction a failed save leaves is rolled back first, because
    /// Postgres refuses every statement after one in an aborted transaction and the use case reads again to answer.
    /// </summary>
    public async Task SaveChangesAsync(CancellationToken ct)
    {
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException exception)
        {
            await RollbackAsync(ct);
            throw new PersistenceConflictException(ConflictReason.Concurrency, exception);
        }
        catch (DbUpdateException exception) when (UniqueConflictOf(exception) is { } reason)
        {
            await RollbackAsync(ct);
            throw new PersistenceConflictException(reason, exception);
        }

        if (transaction is not null)
        {
            await transaction.CommitAsync(ct);
            await transaction.DisposeAsync();
            transaction = null;
        }
    }

    public async Task RollbackAsync(CancellationToken ct)
    {
        if (transaction is null)
        {
            return;
        }

        var dying = transaction;
        transaction = null;
        try
        {
            await dying.RollbackAsync(ct);
        }
        finally
        {
            await dying.DisposeAsync();
        }
    }

    private static ConflictReason? UniqueConflictOf(DbUpdateException exception) => exception.InnerException switch
    {
        PostgresException { SqlState: UniqueViolation } violation => violation.ConstraintName switch
        {
            "ux_users_email" => ConflictReason.DuplicateEmail,
            "ux_resources_type_name" or "ux_catering_items_name_key" => ConflictReason.DuplicateName,
            _ => null,
        },
        PostgresException { SqlState: ExclusionViolation, ConstraintName: "ex_bookings_no_overlap" } => ConflictReason.Overlap,
        _ => null,
    };
}
