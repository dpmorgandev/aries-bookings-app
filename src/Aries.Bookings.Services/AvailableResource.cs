using Aries.Bookings.Domain.Resources;

namespace Aries.Bookings.Services;

/// <summary>
/// One RES-3 result (api-contract C8.4): a resource free and allowed for the slot. <c>SmallerAlternative</c> is
/// UTIL-4's right-size nudge, null until that node.
/// </summary>
public sealed record AvailableResource(Resource Resource, Resource? SmallerAlternative);
