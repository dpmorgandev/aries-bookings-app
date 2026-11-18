using Aries.Bookings.Domain.Common;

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

    /// <summary>RES-1's per-type uniqueness key: the name trimmed and lower-cased (data-model C1, <c>name_key</c>).</summary>
    public static string NormaliseName(string name) => throw new NotImplementedException();

    /// <summary>
    /// RES-1: a new active resource. Every attribute the type's <c>Has*</c> flags don't allow, and every required one
    /// missing, is its own RES-1 business-rule violation, all returned together (data-model C2).
    /// </summary>
    public static Result<Resource> Create(
        Guid id,
        ResourceType type,
        string name,
        string location,
        string description,
        int? seats,
        IReadOnlySet<RoomFeature> features,
        string? plate) =>
        throw new NotImplementedException();

    /// <summary>RES-2 (edit): the editable fields replaced, checked against the resource's own type as on create.</summary>
    public Result<Resource> Update(
        ResourceType type,
        string name,
        string location,
        string description,
        int? seats,
        IReadOnlySet<RoomFeature> features,
        string? plate) =>
        throw new NotImplementedException();

    /// <summary>RES-2: retired at <paramref name="now"/>, never deleted; a second retirement is a 409 conflict.</summary>
    public Result<Resource> Retire(DateTimeOffset now) => throw new NotImplementedException();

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
