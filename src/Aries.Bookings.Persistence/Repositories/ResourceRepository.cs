using Aries.Bookings.Domain.Resources;
using Aries.Bookings.Persistence.Mappers;
using Aries.Bookings.Persistence.Records;
using Aries.Bookings.Services;
using Aries.Bookings.Services.Ports;
using Microsoft.EntityFrameworkCore;

namespace Aries.Bookings.Persistence.Repositories;

internal sealed class ResourceRepository(BookingsDbContext db, TimeProvider clock) : IResourceRepository
{
    public async Task<Page<Resource>> ListAsync(ResourceQuery query, CancellationToken ct)
    {
        var nameKey = query.Name is { Length: > 0 } name ? Resource.NormaliseName(name) : null;
        var matching = db.Set<ResourceRecord>()
            .AsNoTracking()
            .Where(resource => query.IncludeRetired || !resource.IsRetired)
            .Where(resource => query.TypeCode == null || resource.TypeCode == query.TypeCode)
            .Where(resource => query.Location == null || resource.Location == query.Location)
            .Where(resource => nameKey == null || resource.NameKey.Contains(nameKey));

        var totalCount = await matching.CountAsync(ct);
        var records = await matching
            .OrderBy(resource => resource.Name)
            .ThenBy(resource => resource.Id)
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(ct);

        return new Page<Resource>([.. records.Select(ResourceMapper.ToDomain)], query.PageNumber, query.PageSize, totalCount);
    }

    /// <summary>Tracked, so a later <see cref="Update"/> changes this very record and the <c>xmin</c> check sees what was read.</summary>
    public async Task<Resource?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var record = await db.Set<ResourceRecord>().SingleOrDefaultAsync(resource => resource.Id == id, ct);
        return record is null ? null : ResourceMapper.ToDomain(record);
    }

    public async Task<ResourceType?> GetTypeAsync(string code, CancellationToken ct)
    {
        var record = await db.Set<ResourceTypeRecord>().AsNoTracking().SingleOrDefaultAsync(type => type.Code == code, ct);
        return record is null
            ? null
            : new ResourceType(record.Code, record.Name, record.IsTimeExclusive, record.HasSeats, record.HasFeatures, record.HasPlate);
    }

    public async Task<Resource?> FindByNameAsync(string typeCode, string nameKey, CancellationToken ct)
    {
        var record = await db.Set<ResourceRecord>().AsNoTracking()
            .SingleOrDefaultAsync(resource => resource.TypeCode == typeCode && resource.NameKey == nameKey, ct);
        return record is null ? null : ResourceMapper.ToDomain(record);
    }

    public async Task<IReadOnlyList<Resource>> ListActiveOfTypeAsync(string typeCode, CancellationToken ct)
    {
        var records = await db.Set<ResourceRecord>()
            .AsNoTracking()
            .Where(resource => resource.TypeCode == typeCode && !resource.IsRetired)
            .OrderBy(resource => resource.Name)
            .ThenBy(resource => resource.Id)
            .ToListAsync(ct);
        return [.. records.Select(ResourceMapper.ToDomain)];
    }

    public void Add(Resource resource)
    {
        var record = ResourceMapper.ToRecord(resource);
        record.NameKey = Resource.NormaliseName(resource.Name);
        record.CreatedAt = clock.GetUtcNow();
        db.Set<ResourceRecord>().Add(record);
    }

    public void Update(Resource resource)
    {
        var record = db.Set<ResourceRecord>().Local.Single(stored => stored.Id == resource.Id);
        ResourceMapper.Apply(resource, record);
        record.NameKey = Resource.NormaliseName(resource.Name);
    }
}
