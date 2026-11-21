namespace Aries.Bookings.Domain.Resources;

/// <summary>The <c>resource_types</c> codes (data-model C6). Catering is not a bookable resource type.</summary>
public static class ResourceTypeCodes
{
    public const string Room = "Room";
    public const string Car = "Car";

    /// <summary>RES-4's row: it holds only catering's constraint defaults (CON-2), no resource is of it.</summary>
    public const string Catering = "Catering";

    /// <summary>Every type that can carry constraint defaults (data-model C6).</summary>
    public static IReadOnlyList<string> WithConstraints { get; } = [Room, Car, Catering];
}
