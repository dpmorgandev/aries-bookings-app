using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Domain.Common;

namespace Aries.Bookings.Services;

/// <summary>RES-4's catering menu (api-contract C8.3): admins manage the items; members see the active ones.</summary>
public interface ICateringService
{
    /// <summary>Every item by name for an admin; the active ones only for a member.</summary>
    Task<Result<IReadOnlyList<CateringItem>>> ListItemsAsync(Actor actor, CancellationToken ct);

    /// <summary>One <c>catering_item.created</c> entry in the same save (AUDIT-1).</summary>
    Task<Result<CateringItem>> CreateItemAsync(Actor actor, CateringItemDetails details, CancellationToken ct);

    /// <summary>One <c>catering_item.updated</c> entry in the same save (AUDIT-1).</summary>
    Task<Result<CateringItem>> UpdateItemAsync(Actor actor, Guid id, CateringItemDetails details, CancellationToken ct);

    /// <summary>
    /// One <c>catering_item.retired</c> entry with the reason, which is optional (api-contract C8.3), in the same save
    /// (AUDIT-1); twice is a 409 RES-4.
    /// </summary>
    Task<Result<CateringItem>> RetireItemAsync(Actor actor, Guid id, string? reason, CancellationToken ct);
}
