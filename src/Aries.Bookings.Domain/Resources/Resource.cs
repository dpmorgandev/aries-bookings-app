namespace Aries.Bookings.Domain.Resources;

public sealed class Resource
{
    public Guid Id => throw new NotImplementedException();

    public string TypeCode => throw new NotImplementedException();

    public string Name => throw new NotImplementedException();

    public string Location => throw new NotImplementedException();

    public string Description => throw new NotImplementedException();

    public int? Seats => throw new NotImplementedException();

    public IReadOnlySet<RoomFeature> Features => throw new NotImplementedException();

    public string? Plate => throw new NotImplementedException();

    public bool IsRetired => throw new NotImplementedException();

    public DateTimeOffset? RetiredAt => throw new NotImplementedException();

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
        DateTimeOffset? retiredAt) => throw new NotImplementedException();
}
