namespace Aries.Bookings.Persistence.Records;

internal sealed class ResourceTypeRecord
{
    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public bool IsTimeExclusive { get; set; }

    public bool HasSeats { get; set; }

    public bool HasFeatures { get; set; }

    public bool HasPlate { get; set; }
}
