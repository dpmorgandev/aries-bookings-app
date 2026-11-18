using Aries.Bookings.Domain.Audit;

namespace Aries.Bookings.Services.Ports;

/// <summary>Append-only: the one method is the whole port (architecture C7, A11).</summary>
public interface IAuditLog
{
    void Add(AuditEntry entry);
}
