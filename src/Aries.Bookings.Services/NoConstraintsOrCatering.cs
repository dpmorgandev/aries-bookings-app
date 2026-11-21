using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Domain.Constraints;
using Aries.Bookings.Services.Ports;

namespace Aries.Bookings.Services;

/// <summary>
/// The ports of constraints and catering for a <see cref="BookingService"/> built without them (the F4 constructor):
/// no resource has a constraint and there is no menu, so only BOOK-2, RES-2 and CON-5's seats apply. It writes nothing.
/// </summary>
internal sealed class NoConstraintsOrCatering : IConstraintRepository, ICateringItemRepository, ICateringOrderRepository
{
    public static NoConstraintsOrCatering Instance { get; } = new();

    public Task<ConstraintSet> GetForResourceAsync(Guid resourceId, CancellationToken ct) => Task.FromResult(ConstraintSet.None);

    public Task<IReadOnlyDictionary<Guid, ConstraintSet>> GetForResourcesAsync(IReadOnlyCollection<Guid> resourceIds, CancellationToken ct) =>
        Task.FromResult<IReadOnlyDictionary<Guid, ConstraintSet>>(new Dictionary<Guid, ConstraintSet>());

    public Task<ConstraintSet> GetForTypeAsync(string typeCode, CancellationToken ct) => Task.FromResult(ConstraintSet.None);

    public Task<IReadOnlyList<ConstraintRow>> GetRowsForResourceAsync(Guid resourceId, CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<ConstraintRow>>([]);

    public Task<IReadOnlyList<ConstraintRow>> GetRowsForTypeAsync(string typeCode, CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<ConstraintRow>>([]);

    public void SetForResource(Guid resourceId, IReadOnlyList<ConstraintRow> rows, DateTimeOffset now) => throw ReadOnly();

    public void SetForType(string typeCode, IReadOnlyList<ConstraintRow> rows, DateTimeOffset now) => throw ReadOnly();

    public Task<IReadOnlyList<CateringItem>> ListAsync(bool includeRetired, CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<CateringItem>>([]);

    public Task<CateringItem?> GetByIdAsync(Guid id, CancellationToken ct) => Task.FromResult<CateringItem?>(null);

    public void Add(CateringItem item) => throw ReadOnly();

    public void Update(CateringItem item) => throw ReadOnly();

    public Task<CateringOrder?> GetActiveForBookingAsync(Guid bookingId, CancellationToken ct) => Task.FromResult<CateringOrder?>(null);

    public void Add(CateringOrder order) => throw ReadOnly();

    public void Update(CateringOrder order) => throw ReadOnly();

    private static InvalidOperationException ReadOnly() => new("A booking service built without constraints and catering writes neither.");
}
