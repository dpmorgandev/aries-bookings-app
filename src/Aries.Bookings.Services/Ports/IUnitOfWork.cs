namespace Aries.Bookings.Services.Ports;

/// <summary>The one save per use case (architecture C7): the change and its audit entry commit together.</summary>
public interface IUnitOfWork
{
    /// <summary>Opens the transaction first when a use case must lock rows before it reads (CON-8).</summary>
    Task BeginAsync(CancellationToken ct);

    Task SaveChangesAsync(CancellationToken ct);
}
