using Aries.Bookings.Domain.Bookings;

namespace Aries.Bookings.Services.Ports;

/// <summary>The <c>catering_orders</c> table (RES-4, data-model C6): each order a child of its room booking.</summary>
public interface ICateringOrderRepository
{
    /// <summary>The booking's active order, or null.</summary>
    Task<CateringOrder?> GetActiveForBookingAsync(Guid bookingId, CancellationToken ct);

    /// <summary>Stages the insert; the use case's one <c>IUnitOfWork.SaveChangesAsync</c> writes it.</summary>
    void Add(CateringOrder order);

    /// <summary>Stages the change onto the stored row; the use case's one save writes it.</summary>
    void Update(CateringOrder order);
}
