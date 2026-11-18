namespace Aries.Bookings.Api.Tests.Builders;

public sealed record TestResource(
    Guid Id,
    string Type,
    string Name,
    string Location,
    string Description,
    int? Seats,
    IReadOnlyList<string> Features,
    string? Plate,
    bool IsRetired,
    DateTimeOffset? RetiredAt);

/// <summary>An active room by default (names distinct from the seed's and api-contract's examples).</summary>
public sealed class TestResourceBuilder
{
    private Guid id = new("0193b2c0-0000-7000-8000-000000000401");
    private string type = "Room";
    private string name = "Larch";
    private string location = "Test floor 2";
    private string description = "Corner room by the lifts";
    private int? seats = 6;
    private string[] features = ["Screen", "Whiteboard"];
    private string? plate;
    private bool isRetired;
    private DateTimeOffset? retiredAt;

    public TestResourceBuilder WithId(Guid value)
    {
        id = value;
        return this;
    }

    public TestResourceBuilder WithName(string value)
    {
        name = value;
        return this;
    }

    public TestResourceBuilder WithLocation(string value)
    {
        location = value;
        return this;
    }

    public TestResourceBuilder WithDescription(string value)
    {
        description = value;
        return this;
    }

    public TestResourceBuilder WithSeats(int value)
    {
        seats = value;
        return this;
    }

    public TestResourceBuilder WithFeatures(params string[] values)
    {
        features = values;
        return this;
    }

    public TestResourceBuilder AsCar(string carPlate, int carSeats)
    {
        type = "Car";
        seats = carSeats;
        features = [];
        plate = carPlate;
        return this;
    }

    public TestResourceBuilder Retired(DateTimeOffset at)
    {
        isRetired = true;
        retiredAt = at;
        return this;
    }

    public TestResource Build() => new(id, type, name, location, description, seats, features, plate, isRetired, retiredAt);
}
