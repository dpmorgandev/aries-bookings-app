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
    public static string NormaliseName(string name) => name.Trim().ToLowerInvariant();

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
        string? plate)
    {
        var violations = AttributeViolations(type, seats, features, plate);
        return violations.Length > 0
            ? Result<Resource>.Failure(violations)
            : Result<Resource>.Success(
                new Resource(id, type.Code, name, location, description, seats, features, plate, isRetired: false, retiredAt: null));
    }

    /// <summary>RES-2 (edit): the editable fields replaced, checked against the resource's own type as on create.</summary>
    public Result<Resource> Update(
        ResourceType type,
        string name,
        string location,
        string description,
        int? seats,
        IReadOnlySet<RoomFeature> features,
        string? plate)
    {
        var violations = AttributeViolations(type, seats, features, plate);
        return violations.Length > 0
            ? Result<Resource>.Failure(violations)
            : Result<Resource>.Success(
                new Resource(Id, TypeCode, name, location, description, seats, features, plate, IsRetired, RetiredAt));
    }

    /// <summary>RES-2: retired at <paramref name="now"/>, never deleted; a second retirement is a 409 conflict.</summary>
    public Result<Resource> Retire(DateTimeOffset now) => IsRetired
        ? Result<Resource>.Failure(new RuleViolation(
            RuleIds.Res2,
            ViolationKind.Conflict,
            $"{Name} is already retired, so nothing changed. Pick a resource that is still active."))
        : Result<Resource>.Success(
            new Resource(Id, TypeCode, Name, Location, Description, Seats, Features, Plate, isRetired: true, retiredAt: now));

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

    private static RuleViolation[] AttributeViolations(
        ResourceType type, int? seats, IReadOnlySet<RoomFeature> features, string? plate)
    {
        var violations = new List<RuleViolation>();
        if (type.HasSeats && seats is not > 0)
        {
            violations.Add(Res1($"A {type.Name} needs at least 1 seat; {(seats is null ? "none was given" : $"{seats} was given")}. Give its seats as a whole number of 1 or more."));
        }

        if (!type.HasSeats && seats is not null)
        {
            violations.Add(Res1($"A {type.Name} has no seats, but {seats} was given. Remove the seats."));
        }

        if (!type.HasFeatures && features.Count > 0)
        {
            violations.Add(Res1($"A {type.Name} has no features, but {string.Join(", ", features.Order())} was given. Remove the features."));
        }

        if (type.HasPlate && string.IsNullOrWhiteSpace(plate))
        {
            violations.Add(Res1($"A {type.Name} needs a plate. Give its number plate."));
        }

        if (!type.HasPlate && plate is not null)
        {
            violations.Add(Res1($"A {type.Name} has no plate, but \"{plate}\" was given. Remove the plate."));
        }

        return [.. violations];
    }

    private static RuleViolation Res1(string message) => new(RuleIds.Res1, ViolationKind.BusinessRule, message);
}
