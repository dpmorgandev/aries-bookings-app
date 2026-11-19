using Aries.Bookings.Domain.Audit;
using Aries.Bookings.Services.Ports;

namespace Aries.Bookings.Services.Tests.Fakes;

/// <summary>Append-only; an entry is staged on the unit of work and shows in <see cref="Committed"/> only after its save.</summary>
public sealed class FakeAuditLog(FakeUnitOfWork unitOfWork) : IAuditLog
{
    private readonly List<AuditEntry> committed = [];

    public IReadOnlyList<AuditEntry> Committed => committed;

    public void Add(AuditEntry entry) => unitOfWork.Stage(() => committed.Add(entry));
}
