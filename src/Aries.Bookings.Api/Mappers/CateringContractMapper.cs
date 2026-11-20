using Aries.Bookings.Api.Contracts;
using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Services;

namespace Aries.Bookings.Api.Mappers;

/// <summary>RES-4's menu items: domain ↔ contract (api-contract C8.3, C9 amendment AC).</summary>
internal static class CateringContractMapper
{
    public static CateringItemResponse ToResponse(CateringItem item) => new(item.Id, item.Name, item.Description, item.IsRetired);

    public static CateringItemDetails ToDetails(CateringItemRequest request) => new(request.Name, request.Description);
}
