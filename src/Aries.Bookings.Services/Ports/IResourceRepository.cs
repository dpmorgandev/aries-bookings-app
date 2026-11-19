using Aries.Bookings.Domain.Resources;

namespace Aries.Bookings.Services.Ports;

public interface IResourceRepository
{
    Task<Page<Resource>> ListAsync(ResourceQuery query, CancellationToken ct);

    Task<Resource?> GetByIdAsync(Guid id, CancellationToken ct);

    /// <summary>The <c>resource_types</c> row for <paramref name="code"/>, or null for an unknown type.</summary>
    Task<ResourceType?> GetTypeAsync(string code, CancellationToken ct);

    /// <summary>The resource of this type whose name key (<see cref="Resource.NormaliseName"/>) matches, if any (RES-1).</summary>
    Task<Resource?> FindByNameAsync(string typeCode, string nameKey, CancellationToken ct);

    /// <summary>Every resource of this type that is not retired (RES-3's search, BOOK-9's other resources).</summary>
    Task<IReadOnlyList<Resource>> ListActiveOfTypeAsync(string typeCode, CancellationToken ct);

    /// <summary>Stages the insert; the use case's one <c>IUnitOfWork.SaveChangesAsync</c> writes it.</summary>
    void Add(Resource resource);

    /// <summary>Stages the change onto the stored row; the use case's one save writes it.</summary>
    void Update(Resource resource);
}
