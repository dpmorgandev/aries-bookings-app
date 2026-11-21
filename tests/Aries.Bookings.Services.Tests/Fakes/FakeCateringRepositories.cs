using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Services.Ports;

namespace Aries.Bookings.Services.Tests.Fakes;

/// <summary>In-memory <c>catering_items</c> (RES-4), by name; adds and updates staged on <see cref="UnitOfWork"/>.</summary>
public sealed class FakeCateringItemRepository : ICateringItemRepository
{
    private readonly List<CateringItem> items = [];

    public FakeUnitOfWork UnitOfWork { get; init; } = new();

    /// <summary>The items as committed by the last save.</summary>
    public IReadOnlyList<CateringItem> Committed => items;

    /// <summary>Items that exist before the use case runs.</summary>
    public FakeCateringItemRepository With(params CateringItem[] existing)
    {
        items.AddRange(existing);
        return this;
    }

    public Task<IReadOnlyList<CateringItem>> ListAsync(bool includeRetired, CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<CateringItem>>(
            [.. items.Where(item => includeRetired || !item.IsRetired).OrderBy(item => item.Name, StringComparer.Ordinal)]);

    public Task<CateringItem?> GetByIdAsync(Guid id, CancellationToken ct) => Task.FromResult(items.SingleOrDefault(item => item.Id == id));

    public void Add(CateringItem item) => UnitOfWork.Stage(() => items.Add(item));

    public void Update(CateringItem item) => UnitOfWork.Stage(() => items[items.FindIndex(stored => stored.Id == item.Id)] = item);
}

/// <summary>In-memory <c>catering_orders</c> (RES-4), each a child of its booking; staged on <see cref="UnitOfWork"/>.</summary>
public sealed class FakeCateringOrderRepository : ICateringOrderRepository
{
    private readonly List<CateringOrder> orders = [];

    public FakeUnitOfWork UnitOfWork { get; init; } = new();

    /// <summary>The orders as committed by the last save.</summary>
    public IReadOnlyList<CateringOrder> Committed => orders;

    /// <summary>Orders that exist before the use case runs.</summary>
    public FakeCateringOrderRepository With(params CateringOrder[] existing)
    {
        orders.AddRange(existing);
        return this;
    }

    public Task<CateringOrder?> GetActiveForBookingAsync(Guid bookingId, CancellationToken ct) =>
        Task.FromResult(orders.SingleOrDefault(order => order.BookingId == bookingId && order.Status == CateringOrderStatus.Active));

    public void Add(CateringOrder order) => UnitOfWork.Stage(() => orders.Add(order));

    public void Update(CateringOrder order) => UnitOfWork.Stage(() => orders[orders.FindIndex(stored => stored.Id == order.Id)] = order);
}
