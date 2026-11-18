using Aries.Bookings.Domain.Resources;
using Aries.Bookings.Persistence.Mappers;
using Aries.Bookings.Persistence.Records;
using Aries.Bookings.Services;
using Aries.Bookings.Services.Ports;
using Microsoft.EntityFrameworkCore;

namespace Aries.Bookings.Persistence.Repositories;

internal sealed class ResourceRepository(BookingsDbContext db) : IResourceRepository
{
    public async Task<Page<Resource>> ListAsync(ResourceQuery query, CancellationToken ct)
    {
        var matching = db.Set<ResourceRecord>()
            .AsNoTracking()
            .Where(resource => query.IncludeRetired || !resource.IsRetired)
            .Where(resource => query.TypeCode == null || resource.TypeCode == query.TypeCode)
            .Where(resource => query.Location == null || resource.Location == query.Location);

        var totalCount = await matching.CountAsync(ct);
        var records = await matching
            .OrderBy(resource => resource.Name)
            .ThenBy(resource => resource.Id)
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(ct);

        return new Page<Resource>([.. records.Select(ResourceMapper.ToDomain)], query.PageNumber, query.PageSize, totalCount);
    }

    public Task<Resource?> GetByIdAsync(Guid id, CancellationToken ct) => throw new NotImplementedException();

    public Task<ResourceType?> GetTypeAsync(string code, CancellationToken ct) => throw new NotImplementedException();

    public Task<Resource?> FindByNameAsync(string typeCode, string nameKey, CancellationToken ct) => throw new NotImplementedException();

    public void Add(Resource resource) => throw new NotImplementedException();

    public void Update(Resource resource) => throw new NotImplementedException();
}
