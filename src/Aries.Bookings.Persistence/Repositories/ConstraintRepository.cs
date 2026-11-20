using Aries.Bookings.Domain.Constraints;
using Aries.Bookings.Persistence.Mappers;
using Aries.Bookings.Persistence.Records;
using Aries.Bookings.Services.Ports;
using Microsoft.EntityFrameworkCore;

namespace Aries.Bookings.Persistence.Repositories;

/// <summary>
/// The <c>constraints</c> table (data-model C3, C6). A scope's rows are read tracked, so the use case's later
/// <see cref="SetForResource"/> or <see cref="SetForType"/> reconciles those very rows (update a kind, add one, remove
/// one) and the one save writes the lot.
/// </summary>
internal sealed class ConstraintRepository(BookingsDbContext db, TimeProvider clock) : IConstraintRepository
{
    public async Task<ConstraintSet> GetForResourceAsync(Guid resourceId, CancellationToken ct) =>
        ConstraintMapper.ToDomain(await db.Set<ConstraintRecord>().Where(row => row.ResourceId == resourceId).ToListAsync(ct));

    public async Task<IReadOnlyDictionary<Guid, ConstraintSet>> GetForResourcesAsync(IReadOnlyCollection<Guid> resourceIds, CancellationToken ct)
    {
        var rows = await db.Set<ConstraintRecord>().AsNoTracking()
            .Where(row => row.ResourceId != null && resourceIds.Contains(row.ResourceId.Value))
            .ToListAsync(ct);
        return resourceIds.Distinct().ToDictionary(
            id => id,
            id => ConstraintMapper.ToDomain(rows.Where(row => row.ResourceId == id)));
    }

    public async Task<ConstraintSet> GetForTypeAsync(string typeCode, CancellationToken ct) =>
        ConstraintMapper.ToDomain(await db.Set<ConstraintRecord>().Where(row => row.ResourceTypeCode == typeCode).ToListAsync(ct));

    public void SetForResource(Guid resourceId, ConstraintSet constraints) =>
        Replace(
            db.Set<ConstraintRecord>().Local.Where(row => row.ResourceId == resourceId).ToList(),
            constraints,
            row => row.ResourceId = resourceId);

    public void SetForType(string typeCode, ConstraintSet constraints) =>
        Replace(
            db.Set<ConstraintRecord>().Local.Where(row => row.ResourceTypeCode == typeCode).ToList(),
            constraints,
            row => row.ResourceTypeCode = typeCode);

    private void Replace(List<ConstraintRecord> existing, ConstraintSet constraints, Action<ConstraintRecord> scope)
    {
        var now = clock.GetUtcNow();
        var kinds = constraints.Items.Select(ConstraintMapper.KindOf).ToHashSet(StringComparer.Ordinal);
        db.Set<ConstraintRecord>().RemoveRange(existing.Where(row => !kinds.Contains(row.Kind)));
        foreach (var constraint in constraints.Items)
        {
            var row = existing.SingleOrDefault(stored => stored.Kind == ConstraintMapper.KindOf(constraint));
            if (row is null)
            {
                row = new ConstraintRecord { Id = Guid.CreateVersion7(now) };
                scope(row);
                db.Set<ConstraintRecord>().Add(row);
            }

            ConstraintMapper.Apply(constraint, row);
            row.UpdatedAt = now;
        }
    }
}
