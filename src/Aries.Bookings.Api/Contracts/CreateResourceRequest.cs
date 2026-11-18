using System.ComponentModel.DataAnnotations;

namespace Aries.Bookings.Api.Contracts;

/// <summary><c>POST /api/resources</c> (api-contract C8.3). Which of seats, features and plate the type allows is RES-1's rule, not a shape error.</summary>
public sealed record CreateResourceRequest(
    [Required] string Name,
    [Required] ResourceKind? Type,
    [Required] string Location,
    [Required(AllowEmptyStrings = true)] string Description,
    int? Seats,
    IReadOnlyList<ResourceFeature>? Features,
    string? Plate);
