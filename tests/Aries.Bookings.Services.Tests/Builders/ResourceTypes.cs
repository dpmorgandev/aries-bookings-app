using Aries.Bookings.Domain.Resources;

namespace Aries.Bookings.Services.Tests.Builders;

/// <summary>The migration's bookable <c>resource_types</c> rows (data-model C6).</summary>
public static class ResourceTypes
{
    public static readonly ResourceType Room = new("Room", "Room", IsTimeExclusive: true, HasSeats: true, HasFeatures: true, HasPlate: false);

    public static readonly ResourceType Car = new("Car", "Car", IsTimeExclusive: true, HasSeats: true, HasFeatures: false, HasPlate: true);

    public static IReadOnlyList<ResourceType> All { get; } = [Room, Car];
}
