namespace Aries.Bookings.Services.Ports;

/// <summary>The one save per use case (architecture C7): the change and its audit entry commit together.</summary>
public interface IUnitOfWork
{
    /// <summary>Opens the transaction first when a use case must lock rows before it reads (CON-8).</summary>
    Task BeginAsync(CancellationToken ct);

    Task SaveChangesAsync(CancellationToken ct);

    /// <summary>
    /// Lets go of a transaction <see cref="BeginAsync"/> opened that no save committed, so a refused use case does not
    /// keep its row locks or swallow the bookkeeping that follows it. Nothing to do when there is none.
    /// </summary>
    Task RollbackAsync(CancellationToken ct) => Task.CompletedTask;
}
