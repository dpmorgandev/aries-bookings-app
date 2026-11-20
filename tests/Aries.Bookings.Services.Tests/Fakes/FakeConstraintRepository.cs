using Aries.Bookings.Domain.Constraints;
using Aries.Bookings.Services.Ports;

namespace Aries.Bookings.Services.Tests.Fakes;

/// <summary>
/// In-memory <c>constraints</c> by scope (data-model C3): a resource's own set and each type's defaults. A scope with
/// no rows reads as <see cref="ConstraintSet.None"/>. Sets are staged on <see cref="UnitOfWork"/> and show only after
/// its save.
/// </summary>
public sealed class FakeConstraintRepository : IConstraintRepository
{
    private readonly Dictionary<Guid, ConstraintSet> byResource = [];
    private readonly Dictionary<string, ConstraintSet> byType = new(StringComparer.Ordinal);

    public FakeUnitOfWork UnitOfWork { get; init; } = new();

    /// <summary>A resource's own set as committed (null when it has none).</summary>
    public ConstraintSet? CommittedForResource(Guid resourceId) => byResource.GetValueOrDefault(resourceId);

    /// <summary>A type's defaults as committed (null when it has none).</summary>
    public ConstraintSet? CommittedForType(string typeCode) => byType.GetValueOrDefault(typeCode);

    /// <summary>Rows that exist before the use case runs.</summary>
    public FakeConstraintRepository ForResource(Guid resourceId, ConstraintSet constraints)
    {
        byResource[resourceId] = constraints;
        return this;
    }

    /// <summary>Type defaults that exist before the use case runs (the seed's, data-model C10).</summary>
    public FakeConstraintRepository ForType(string typeCode, ConstraintSet constraints)
    {
        byType[typeCode] = constraints;
        return this;
    }

    public Task<ConstraintSet> GetForResourceAsync(Guid resourceId, CancellationToken ct) =>
        Task.FromResult(byResource.TryGetValue(resourceId, out var set) ? set : ConstraintSet.None);

    public Task<IReadOnlyDictionary<Guid, ConstraintSet>> GetForResourcesAsync(IReadOnlyCollection<Guid> resourceIds, CancellationToken ct) =>
        Task.FromResult<IReadOnlyDictionary<Guid, ConstraintSet>>(
            resourceIds.Distinct().ToDictionary(id => id, id => byResource.TryGetValue(id, out var set) ? set : ConstraintSet.None));

    public Task<ConstraintSet> GetForTypeAsync(string typeCode, CancellationToken ct) =>
        Task.FromResult(byType.TryGetValue(typeCode, out var set) ? set : ConstraintSet.None);

    public void SetForResource(Guid resourceId, ConstraintSet constraints) => UnitOfWork.Stage(() => byResource[resourceId] = constraints);

    public void SetForType(string typeCode, ConstraintSet constraints) => UnitOfWork.Stage(() => byType[typeCode] = constraints);
}
