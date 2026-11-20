using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Services.Ports;

namespace Aries.Bookings.Services;

/// <summary>The catering-item use cases (RES-4); each write follows architecture C7.</summary>
public sealed class CateringService : ICateringService
{
    public CateringService(
        ICateringItemRepository items,
        IUserRepository users,
        IAuditLog auditLog,
        IUnitOfWork unitOfWork,
        TimeProvider clock) => throw new NotImplementedException();

    public Task<Result<IReadOnlyList<CateringItem>>> ListItemsAsync(Actor actor, CancellationToken ct) =>
        throw new NotImplementedException();

    public Task<Result<CateringItem>> CreateItemAsync(Actor actor, CateringItemDetails details, CancellationToken ct) =>
        throw new NotImplementedException();

    public Task<Result<CateringItem>> UpdateItemAsync(Actor actor, Guid id, CateringItemDetails details, CancellationToken ct) =>
        throw new NotImplementedException();

    public Task<Result<CateringItem>> RetireItemAsync(Actor actor, Guid id, string? reason, CancellationToken ct) =>
        throw new NotImplementedException();
}
