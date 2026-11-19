using Aries.Bookings.Domain.Resources;
using Aries.Bookings.Services.Ports;
using Aries.Bookings.Services.Tests.Builders;

namespace Aries.Bookings.Services.Tests.Fakes;

/// <summary>
/// In-memory resources that honour the query exactly as given, as the database query would. The type rows are the
/// migration's Room and Car. Adds and updates are staged on <see cref="UnitOfWork"/> and show only after its save.
/// </summary>
public sealed class FakeResourceRepository(params Resource[] resources) : IResourceRepository
{
    private readonly List<Resource> resources = [.. resources];

    public FakeUnitOfWork UnitOfWork { get; init; } = new();

    /// <summary>The resources as committed by the last save.</summary>
    public IReadOnlyList<Resource> Committed => resources;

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

    public Task<Resource?> GetByIdAsync(Guid id, CancellationToken ct) =>
        Task.FromResult(resources.SingleOrDefault(resource => resource.Id == id));

    public Task<ResourceType?> GetTypeAsync(string code, CancellationToken ct) =>
        Task.FromResult(ResourceTypes.All.SingleOrDefault(type => type.Code == code));

    /// <summary>As the <c>name_key</c> column: the stored name trimmed and lower-cased (data-model C1).</summary>
    public Task<Resource?> FindByNameAsync(string typeCode, string nameKey, CancellationToken ct) =>
        Task.FromResult(resources.FirstOrDefault(resource =>
            resource.TypeCode == typeCode && resource.Name.Trim().ToLowerInvariant() == nameKey));

    public Task<IReadOnlyList<Resource>> ListActiveOfTypeAsync(string typeCode, CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<Resource>>(
            [.. resources.Where(resource => resource.TypeCode == typeCode && !resource.IsRetired).OrderBy(resource => resource.Name, StringComparer.Ordinal)]);

    public void Add(Resource resource) => UnitOfWork.Stage(() => resources.Add(resource));

    public void Update(Resource resource) =>
        UnitOfWork.Stage(() => resources[resources.FindIndex(stored => stored.Id == resource.Id)] = resource);
}
