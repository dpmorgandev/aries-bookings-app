using Aries.Bookings.Domain.Constraints;
using Aries.Bookings.Persistence.Mappers;
using Aries.Bookings.Persistence.Records;
using Aries.Bookings.Services.Ports;
using Microsoft.EntityFrameworkCore;

namespace Aries.Bookings.Persistence.Repositories;

/// <summary>
/// The <c>constraints</c> table (data-model C3, C6). A write reads its scope's rows tracked
/// (<see cref="GetRowsForResourceAsync"/>, <see cref="GetRowsForTypeAsync"/>), so the later
/// <see cref="SetForResource"/> or <see cref="SetForType"/> reconciles those very rows by the ids the use case chose,
/// stamped with the use case's now, and the one save writes the lot.
/// </summary>
internal sealed class ConstraintRepository(BookingsDbContext db) : IConstraintRepository
{
    public async Task<ConstraintSet> GetForResourceAsync(Guid resourceId, CancellationToken ct) =>
        ConstraintMapper.ToDomain(await db.Set<ConstraintRecord>().AsNoTracking().Where(row => row.ResourceId == resourceId).ToListAsync(ct));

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
        ConstraintMapper.ToDomain(await db.Set<ConstraintRecord>().AsNoTracking().Where(row => row.ResourceTypeCode == typeCode).ToListAsync(ct));

    public async Task<IReadOnlyList<ConstraintRow>> GetRowsForResourceAsync(Guid resourceId, CancellationToken ct) =>
        [.. (await db.Set<ConstraintRecord>().Where(row => row.ResourceId == resourceId).ToListAsync(ct)).Select(ConstraintMapper.ToRow)];

    public async Task<IReadOnlyList<ConstraintRow>> GetRowsForTypeAsync(string typeCode, CancellationToken ct) =>
        [.. (await db.Set<ConstraintRecord>().Where(row => row.ResourceTypeCode == typeCode).ToListAsync(ct)).Select(ConstraintMapper.ToRow)];

    public void SetForResource(Guid resourceId, IReadOnlyList<ConstraintRow> rows, DateTimeOffset now) =>
        Replace(
            db.Set<ConstraintRecord>().Local.Where(row => row.ResourceId == resourceId).ToList(),
            rows,
            now,
            row => row.ResourceId = resourceId);

    public void SetForType(string typeCode, IReadOnlyList<ConstraintRow> rows, DateTimeOffset now) =>
        Replace(
            db.Set<ConstraintRecord>().Local.Where(row => row.ResourceTypeCode == typeCode).ToList(),
            rows,
            now,
            row => row.ResourceTypeCode = typeCode);

    private void Replace(List<ConstraintRecord> existing, IReadOnlyList<ConstraintRow> rows, DateTimeOffset now, Action<ConstraintRecord> scope)
    {
        var ids = rows.Select(row => row.Id).ToHashSet();
        db.Set<ConstraintRecord>().RemoveRange(existing.Where(record => !ids.Contains(record.Id)));
        foreach (var row in rows)
        {
            var record = existing.SingleOrDefault(stored => stored.Id == row.Id);
            if (record is null)
            {
                record = new ConstraintRecord { Id = row.Id };
                scope(record);
                db.Set<ConstraintRecord>().Add(record);
            }

            ConstraintMapper.Apply(row.Constraint, record);
            record.UpdatedAt = now;
        }
    }
}
