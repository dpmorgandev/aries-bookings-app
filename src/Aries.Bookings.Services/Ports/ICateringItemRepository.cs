using Aries.Bookings.Domain.Bookings;

namespace Aries.Bookings.Services.Ports;

/// <summary>The <c>catering_items</c> table (RES-4's menu, data-model C6).</summary>
public interface ICateringItemRepository
{
    /// <summary>Every item by name, retired ones only when <paramref name="includeRetired"/>.</summary>
    Task<IReadOnlyList<CateringItem>> ListAsync(bool includeRetired, CancellationToken ct);

    Task<CateringItem?> GetByIdAsync(Guid id, CancellationToken ct);

    /// <summary>Stages the insert; the use case's one <c>IUnitOfWork.SaveChangesAsync</c> writes it.</summary>
    void Add(CateringItem item);

    /// <summary>Stages the change onto the stored row; the use case's one save writes it.</summary>
    void Update(CateringItem item);
}
