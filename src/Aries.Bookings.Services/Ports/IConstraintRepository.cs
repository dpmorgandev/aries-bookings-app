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

    /// <summary>Stages the resource's rows replaced by <paramref name="constraints"/> (a kind left out is removed); the use case's one save writes it.</summary>
    void SetForResource(Guid resourceId, ConstraintSet constraints);

    /// <summary>Stages the type's default rows replaced by <paramref name="constraints"/>; the use case's one save writes it.</summary>
    void SetForType(string typeCode, ConstraintSet constraints);
}
