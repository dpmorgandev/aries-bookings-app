namespace Aries.Bookings.Domain.Resources;

public sealed class Resource
{
    private Resource(
        Guid id,
        string typeCode,
        string name,
        string location,
        string description,
        int? seats,
        IReadOnlySet<RoomFeature> features,
        string? plate,
        bool isRetired,
        DateTimeOffset? retiredAt)
    {
        Id = id;
        TypeCode = typeCode;
        Name = name;
        Location = location;
        Description = description;
        Seats = seats;
        Features = features;
        Plate = plate;
        IsRetired = isRetired;
        RetiredAt = retiredAt;
    }

    public Guid Id { get; }

    public string TypeCode { get; }

    public string Name { get; }

    public string Location { get; }

    public string Description { get; }

    public int? Seats { get; }

    public IReadOnlySet<RoomFeature> Features { get; }

    public string? Plate { get; }

    public bool IsRetired { get; }

    public DateTimeOffset? RetiredAt { get; }

    public static Resource Restore(
        Guid id,
        string typeCode,
        string name,
        string location,
        string description,
        int? seats,
        IReadOnlySet<RoomFeature> features,
        string? plate,
        bool isRetired,
        DateTimeOffset? retiredAt) =>
        new(id, typeCode, name, location, description, seats, features, plate, isRetired, retiredAt);
}
