using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Persistence.Mappers;
using Aries.Bookings.Persistence.Records;
using Aries.Bookings.Services.Ports;
using Microsoft.EntityFrameworkCore;

namespace Aries.Bookings.Persistence.Repositories;

/// <summary>The <c>catering_items</c> table (RES-4's menu, data-model C6).</summary>
internal sealed class CateringItemRepository(BookingsDbContext db) : ICateringItemRepository
{
    public async Task<IReadOnlyList<CateringItem>> ListAsync(bool includeRetired, CancellationToken ct)
    {
        var records = await db.Set<CateringItemRecord>()
            .AsNoTracking()
            .Where(item => includeRetired || !item.IsRetired)
            .OrderBy(item => item.Name)
            .ThenBy(item => item.Id)
            .ToListAsync(ct);
        return [.. records.Select(CateringMapper.ToDomain)];
    }

    /// <summary>Tracked, so a later <see cref="Update"/> changes this very record.</summary>
    public async Task<CateringItem?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var record = await db.Set<CateringItemRecord>().SingleOrDefaultAsync(item => item.Id == id, ct);
        return record is null ? null : CateringMapper.ToDomain(record);
    }

    public void Add(CateringItem item)
    {
        var record = CateringMapper.ToRecord(item);
        record.NameKey = CateringItem.NormaliseName(item.Name);
        db.Set<CateringItemRecord>().Add(record);
    }

    public void Update(CateringItem item)
    {
        var record = db.Set<CateringItemRecord>().Local.Single(stored => stored.Id == item.Id);
        CateringMapper.Apply(item, record);
        record.NameKey = CateringItem.NormaliseName(item.Name);
    }
}
