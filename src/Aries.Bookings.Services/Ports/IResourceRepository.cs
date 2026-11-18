using Aries.Bookings.Domain.Resources;

namespace Aries.Bookings.Services.Ports;

public interface IResourceRepository
{
    Task<Page<Resource>> ListAsync(ResourceQuery query, CancellationToken ct);
}
