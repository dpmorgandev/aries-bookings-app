using Aries.Bookings.Domain.Resources;

namespace Aries.Bookings.Services.Tests.Builders;

/// <summary>An active room by default.</summary>
public sealed class ResourceBuilder
{
    private Guid id = new("0193b2c0-0000-7000-8000-000000000201");
    private string typeCode = "Room";
    private string name = "Larch";
    private string location = "Test floor 2";
    private string description = "Corner room by the lifts";
    private int? seats = 6;
    private HashSet<RoomFeature> features = [RoomFeature.Screen, RoomFeature.Whiteboard];
    private string? plate;
    private bool isRetired;
    private DateTimeOffset? retiredAt;

    public ResourceBuilder WithId(Guid value)
    {
        id = value;
        return this;
    }

    public ResourceBuilder WithName(string value)
    {
        name = value;
        return this;
    }

    public ResourceBuilder WithLocation(string value)
    {
        location = value;
        return this;
    }

    public ResourceBuilder WithDescription(string value)
    {
        description = value;
        return this;
    }

    public ResourceBuilder WithSeats(int value)
    {
        seats = value;
        return this;
    }

    public ResourceBuilder WithFeatures(params RoomFeature[] values)
    {
        features = [.. values];
        return this;
    }

    public ResourceBuilder AsCar(string carPlate)
    {
        typeCode = "Car";
        seats = 4;
        features = [];
        plate = carPlate;
        return this;
    }

    public ResourceBuilder Retired(DateTimeOffset at)
    {
        isRetired = true;
        retiredAt = at;
        return this;
    }

    public Resource Build() =>
        Resource.Restore(id, typeCode, name, location, description, seats, features, plate, isRetired, retiredAt);
}
