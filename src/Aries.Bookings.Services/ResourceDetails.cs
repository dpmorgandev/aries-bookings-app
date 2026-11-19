using Aries.Bookings.Domain.Resources;

namespace Aries.Bookings.Services;

/// <summary>A resource's editable fields (api-contract C8.3, C9); the type is set once, on create.</summary>
public sealed record ResourceDetails(
    string Name,
    string Location,
    string Description,
    int? Seats,
    IReadOnlySet<RoomFeature> Features,
    string? Plate);
