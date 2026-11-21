using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Persistence.Mappers;
using Aries.Bookings.Persistence.Records;
using Aries.Bookings.Services.Ports;
using Microsoft.EntityFrameworkCore;

namespace Aries.Bookings.Persistence.Repositories;

/// <summary>The <c>catering_orders</c> table (RES-4, data-model C6): each order a child of its room booking.</summary>
internal sealed class CateringOrderRepository(BookingsDbContext db) : ICateringOrderRepository
{
    private static readonly string Active = nameof(CateringOrderStatus.Active);

    /// <summary>Tracked, so a later <see cref="Update"/> changes this very record.</summary>
    public async Task<CateringOrder?> GetActiveForBookingAsync(Guid bookingId, CancellationToken ct)
    {
        var record = await db.Set<CateringOrderRecord>()
            .Where(order => order.BookingId == bookingId && order.Status == Active)
            .OrderByDescending(order => order.CreatedAt)
            .FirstOrDefaultAsync(ct);
        return record is null ? null : CateringMapper.ToDomain(record);
    }

    public void Add(CateringOrder order) => db.Set<CateringOrderRecord>().Add(CateringMapper.ToRecord(order));

    public void Update(CateringOrder order) =>
        CateringMapper.Apply(order, db.Set<CateringOrderRecord>().Local.Single(record => record.Id == order.Id));
}
