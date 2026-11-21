using Aries.Bookings.Domain.Constraints;

namespace Aries.Bookings.Services.Ports;

/// <summary>
/// The <c>constraints</c> table (data-model C3, C6): one row per (scope, kind), the scope a resource or a resource type
/// (<c>Room</c>, <c>Car</c>, <c>Catering</c>). A scope with no rows reads as <see cref="ConstraintSet.None"/>.
/// </summary>
public interface IConstraintRepository
{
    /// <summary>The resource's own rows only (not its type's defaults).</summary>
    Task<ConstraintSet> GetForResourceAsync(Guid resourceId, CancellationToken ct);

    /// <summary>The own rows of each resource asked for, in one query (RES-3's search); a resource with none maps to <see cref="ConstraintSet.None"/>.</summary>
    Task<IReadOnlyDictionary<Guid, ConstraintSet>> GetForResourcesAsync(IReadOnlyCollection<Guid> resourceIds, CancellationToken ct);

    /// <summary>The type's default rows.</summary>
    Task<ConstraintSet> GetForTypeAsync(string typeCode, CancellationToken ct);

    /// <summary>The resource's own rows with their ids, read for a write: <see cref="SetForResource"/> reconciles these rows.</summary>
    Task<IReadOnlyList<ConstraintRow>> GetRowsForResourceAsync(Guid resourceId, CancellationToken ct);

    /// <summary>The type's default rows with their ids, read for a write: <see cref="SetForType"/> reconciles these rows.</summary>
    Task<IReadOnlyList<ConstraintRow>> GetRowsForTypeAsync(string typeCode, CancellationToken ct);

    /// <summary>
    /// Stages the resource's rows replaced by <paramref name="rows"/>: a read row whose id is given is updated, a new id
    /// is added, a read row left out is removed. <paramref name="now"/> stamps <c>updated_at</c>. The ids and now are
    /// the use case's (data-model C8); the use case's one save writes it.
    /// </summary>
    void SetForResource(Guid resourceId, IReadOnlyList<ConstraintRow> rows, DateTimeOffset now);

    /// <summary>Stages the type's default rows replaced by <paramref name="rows"/>, as <see cref="SetForResource"/>.</summary>
    void SetForType(string typeCode, IReadOnlyList<ConstraintRow> rows, DateTimeOffset now);
}
