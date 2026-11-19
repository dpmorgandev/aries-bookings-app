namespace Aries.Bookings.Domain.Resources;

/// <summary>A <c>resource_types</c> row (data-model C2, C6): reference data that says which attributes a type has.</summary>
public sealed record ResourceType(
    string Code,
    string Name,
    bool IsTimeExclusive,
    bool HasSeats,
    bool HasFeatures,
    bool HasPlate);
