using System.ComponentModel.DataAnnotations;

namespace Aries.Bookings.Api.Contracts;

/// <summary><c>PUT /api/resources/{id}</c> (api-contract C8.3): the editable fields; the type is set once, on create.</summary>
public sealed record UpdateResourceRequest(
    [Required] string Name,
    [Required] string Location,
    [Required(AllowEmptyStrings = true)] string Description,
    int? Seats,
    IReadOnlyList<ResourceFeature>? Features,
    string? Plate);
