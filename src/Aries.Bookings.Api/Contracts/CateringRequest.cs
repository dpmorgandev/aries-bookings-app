using System.ComponentModel.DataAnnotations;

namespace Aries.Bookings.Api.Contracts;

/// <summary>
/// RES-4's <c>catering</c> on a room booking (api-contract C8.6): <c>{itemId, headcount, notes}</c>. A headcount below 1
/// is the rule's 422, not a shape error.
/// </summary>
public sealed record CateringRequest([Required] Guid? ItemId, [Required] int? Headcount, string? Notes);
