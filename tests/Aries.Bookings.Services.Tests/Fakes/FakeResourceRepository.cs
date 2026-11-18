using Aries.Bookings.Domain.Resources;
using Aries.Bookings.Services.Ports;

namespace Aries.Bookings.Services.Tests.Fakes;

/// <summary>In-memory resources that honour the query exactly as given, as the database query would.</summary>
public sealed class FakeResourceRepository(params Resource[] resources) : IResourceRepository
{
    private readonly List<Resource> resources = [.. resources];

    public ResourceQuery? LastQuery { get; private set; }

    public Task<Page<Resource>> ListAsync(ResourceQuery query, CancellationToken ct)
    {
        LastQuery = query;
        var matching = resources
            .Where(resource => query.IncludeRetired || !resource.IsRetired)
            .Where(resource => query.TypeCode is null || resource.TypeCode == query.TypeCode)
            .Where(resource => query.Location is null || resource.Location == query.Location)
            .OrderBy(resource => resource.Name, StringComparer.Ordinal)
            .ToList();
        var items = matching.Skip((query.PageNumber - 1) * query.PageSize).Take(query.PageSize).ToList();
        return Task.FromResult(new Page<Resource>(items, query.PageNumber, query.PageSize, matching.Count));
    }
}
