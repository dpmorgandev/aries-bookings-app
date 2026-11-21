using Aries.Bookings.Domain.Constraints;
using Aries.Bookings.Services.Ports;

namespace Aries.Bookings.Services.Tests.Fakes;

/// <summary>
/// In-memory <c>constraints</c> rows by scope (data-model C3, C8): a resource's own rows and each type's defaults, each
/// row its id beside its constraint. A scope with no rows reads as <see cref="ConstraintSet.None"/>. Seeded rows get
/// stable ids in seed order; sets are staged on <see cref="UnitOfWork"/> and show only after its save.
/// </summary>
public sealed class FakeConstraintRepository : IConstraintRepository
{
    private readonly Dictionary<Guid, IReadOnlyList<ConstraintRow>> byResource = [];
    private readonly Dictionary<string, IReadOnlyList<ConstraintRow>> byType = new(StringComparer.Ordinal);
    private int seeded;

    public FakeUnitOfWork UnitOfWork { get; init; } = new();

    /// <summary>A resource's own set as committed (null when it has none).</summary>
    public ConstraintSet? CommittedForResource(Guid resourceId) =>
        byResource.TryGetValue(resourceId, out var rows) ? SetOf(rows) : null;

    /// <summary>A type's defaults as committed (null when it has none).</summary>
    public ConstraintSet? CommittedForType(string typeCode) =>
        byType.TryGetValue(typeCode, out var rows) ? SetOf(rows) : null;

    /// <summary>Rows that exist before the use case runs, each given the next stable seed id.</summary>
    public FakeConstraintRepository ForResource(Guid resourceId, ConstraintSet constraints)
    {
        byResource[resourceId] = Seed(constraints);
        return this;
    }

    /// <summary>Type defaults that exist before the use case runs (the seed's, data-model C10), each given the next stable seed id.</summary>
    public FakeConstraintRepository ForType(string typeCode, ConstraintSet constraints)
    {
        byType[typeCode] = Seed(constraints);
        return this;
    }

    public Task<ConstraintSet> GetForResourceAsync(Guid resourceId, CancellationToken ct) =>
        Task.FromResult(byResource.TryGetValue(resourceId, out var rows) ? SetOf(rows) : ConstraintSet.None);

    public Task<IReadOnlyDictionary<Guid, ConstraintSet>> GetForResourcesAsync(IReadOnlyCollection<Guid> resourceIds, CancellationToken ct) =>
        Task.FromResult<IReadOnlyDictionary<Guid, ConstraintSet>>(
            resourceIds.Distinct().ToDictionary(id => id, id => byResource.TryGetValue(id, out var rows) ? SetOf(rows) : ConstraintSet.None));

    public Task<ConstraintSet> GetForTypeAsync(string typeCode, CancellationToken ct) =>
        Task.FromResult(byType.TryGetValue(typeCode, out var rows) ? SetOf(rows) : ConstraintSet.None);

    public Task<IReadOnlyList<ConstraintRow>> GetRowsForResourceAsync(Guid resourceId, CancellationToken ct) =>
        Task.FromResult(byResource.GetValueOrDefault(resourceId) ?? []);

    public Task<IReadOnlyList<ConstraintRow>> GetRowsForTypeAsync(string typeCode, CancellationToken ct) =>
        Task.FromResult(byType.GetValueOrDefault(typeCode) ?? []);

    public void SetForResource(Guid resourceId, IReadOnlyList<ConstraintRow> rows, DateTimeOffset now)
    {
        IReadOnlyList<ConstraintRow> committed = [.. rows];
        UnitOfWork.Stage(() => byResource[resourceId] = committed);
    }

    public void SetForType(string typeCode, IReadOnlyList<ConstraintRow> rows, DateTimeOffset now)
    {
        IReadOnlyList<ConstraintRow> committed = [.. rows];
        UnitOfWork.Stage(() => byType[typeCode] = committed);
    }

    private static ConstraintSet SetOf(IEnumerable<ConstraintRow> rows) => ConstraintSet.Create(rows.Select(row => row.Constraint)).Value;

    /// <summary>The seed's rows: ids 00000000-0000-0000-0000-c0050000NNNN, numbered in seed order, so every run reads the same ids.</summary>
    private List<ConstraintRow> Seed(ConstraintSet constraints) =>
        [.. constraints.Items.Select(constraint => new ConstraintRow(Guid.Parse($"00000000-0000-0000-0000-c0050000{++seeded:D4}"), constraint))];
}
