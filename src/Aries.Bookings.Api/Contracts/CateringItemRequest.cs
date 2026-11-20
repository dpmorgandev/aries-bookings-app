using System.ComponentModel.DataAnnotations;

namespace Aries.Bookings.Api.Contracts;

/// <summary><c>POST</c> and <c>PUT /api/catering-items</c> (api-contract C8.3): RES-4's menu item's editable fields.</summary>
public sealed record CateringItemRequest([Required] string Name, [Required(AllowEmptyStrings = true)] string Description);
