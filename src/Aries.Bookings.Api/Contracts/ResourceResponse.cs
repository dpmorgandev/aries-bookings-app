namespace Aries.Bookings.Api.Contracts;

/// <summary><c>Features</c> are rooms only and <c>Plate</c> cars only; the other is null (api-contract C9).</summary>
public sealed record ResourceResponse(
    Guid Id,
    string Name,
    string Type,
    string Location,
    string Description,
    int? Seats,
    IReadOnlyList<string>? Features,
    string? Plate,
    bool Retired);
