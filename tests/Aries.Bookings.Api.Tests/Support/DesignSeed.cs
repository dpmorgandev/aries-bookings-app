using System.Text.Json;

namespace Aries.Bookings.Api.Tests.Support;

/// <summary>A user row of <c>docs/design/fixture/seed.json</c> (data-model C10).</summary>
public sealed record SeedUserRow(Guid Id, string Name, string Email, string Role);

/// <summary>A resource row of seed.json, the fields api-contract C9's <c>ResourceSummary</c> carries.</summary>
public sealed record SeedResourceRow(Guid Id, string TypeCode, string Name, int? Seats, string? Plate);

/// <summary>
/// A booking row of seed.json (data-model C4 and C10). Instants are seed.json's own text, which is the wire's
/// form (UTC, <c>Z</c>, whole seconds). <c>Status</c> is the stored status (<c>Confirmed</c>, <c>Pending</c>, …).
/// </summary>
public sealed record SeedBookingRow(
    Guid Id,
    string Kind,
    Guid ResourceId,
    string Start,
    string End,
    string Status,
    Guid? ForUserId,
    Guid MadeByUserId,
    int? Attendees,
    string? Title,
    string CreatedAt,
    string? CancelledAt,
    Guid? CancelledByUserId,
    string? CancellationReason)
{
    public DateTimeOffset StartsAt => DateTimeOffset.Parse(Start, System.Globalization.CultureInfo.InvariantCulture);

    public DateTimeOffset EndsAt => DateTimeOffset.Parse(End, System.Globalization.CultureInfo.InvariantCulture);

    /// <summary>
    /// Api-contract C9's wire status (<c>Active | Pending | Cancelled</c>) for the stored one. Only the three the
    /// contract names map; a test that meets another (BOOK-7's <c>Released</c>, CON-9's <c>Rejected</c>) is reading
    /// rows it does not mean to.
    /// </summary>
    public string WireStatus => Status switch
    {
        "Confirmed" => "Active",
        "Pending" => "Pending",
        "Cancelled" => "Cancelled",
        _ => throw new InvalidOperationException($"seed.json booking {Id} has status {Status}, which api-contract C9 does not name."),
    };

    /// <summary>Holds its slot (BOOK-1's active rows: <c>Pending</c> or <c>Confirmed</c>).</summary>
    public bool IsActive => Status is "Confirmed" or "Pending";
}

/// <summary>An entry of seed.json's <c>activity</c> (data-model C8, C10).</summary>
public sealed record SeedActivityRow(string Action, string EntityType, Guid EntityId, Guid? ActorUserId, string Channel, string? Reason);

/// <summary>
/// An entry of seed.json's <c>activity</c> with every field api-contract C8.8's <c>ActivityEntry</c> reads (data-model C8,
/// C10): its <c>id</c> (seed.json's order, oldest first), <c>occurredAt</c> as seed.json's own text, and the people.
/// </summary>
public sealed record SeedActivityEntryRow(
    long Id,
    string OccurredAt,
    Guid? ActorUserId,
    Guid? OnBehalfOfUserId,
    string Channel,
    string Action,
    string EntityType,
    Guid EntityId,
    string? Reason);

/// <summary>
/// The design fixture the seeded app must equal (data-model C10, e2e C1 check 6): <c>docs/design/fixture/seed.json</c>
/// and its variants, read from the solution root once per run. Tests take expected rows from here, never from
/// copied literals, so the fixture and the tests cannot drift apart.
/// </summary>
public static class DesignSeed
{
    private static readonly Lazy<JsonElement> Seed = new(() => ReadJson("docs", "design", "fixture", "seed.json"));

    /// <summary>seed.json's <c>now</c>: e2e C1's <c>Clock:FixedNow</c>, the instant the seeded app runs at.</summary>
    public static DateTimeOffset Now =>
        DateTimeOffset.Parse(Seed.Value.GetProperty("now").GetString()!, System.Globalization.CultureInfo.InvariantCulture);

    private static readonly Lazy<IReadOnlyList<SeedUserRow>> CachedUsers = new(() => ReadUsers());

    public static IReadOnlyList<SeedUserRow> Users => CachedUsers.Value;

    private static IReadOnlyList<SeedUserRow> ReadUsers() =>
    [
        .. Seed.Value.GetProperty("users").EnumerateArray().Select(user => new SeedUserRow(
            user.GetProperty("id").GetGuid(),
            user.GetProperty("name").GetString()!,
            user.GetProperty("email").GetString()!,
            user.GetProperty("role").GetString()!)),
    ];

    private static readonly Lazy<IReadOnlyList<SeedResourceRow>> CachedResources = new(() => ReadResources());

    public static IReadOnlyList<SeedResourceRow> Resources => CachedResources.Value;

    private static IReadOnlyList<SeedResourceRow> ReadResources() =>
    [
        .. Seed.Value.GetProperty("resources").EnumerateArray().Select(resource => new SeedResourceRow(
            resource.GetProperty("id").GetGuid(),
            resource.GetProperty("typeCode").GetString()!,
            resource.GetProperty("name").GetString()!,
            OptionalInt(resource, "seats"),
            OptionalString(resource, "plate"))),
    ];

    private static readonly Lazy<IReadOnlyList<SeedBookingRow>> CachedBookings = new(() => ReadBookings());

    public static IReadOnlyList<SeedBookingRow> Bookings => CachedBookings.Value;

    private static IReadOnlyList<SeedBookingRow> ReadBookings() =>
    [
        .. Seed.Value.GetProperty("bookings").EnumerateArray().Select(booking => new SeedBookingRow(
            booking.GetProperty("id").GetGuid(),
            booking.GetProperty("kind").GetString()!,
            booking.GetProperty("resourceId").GetGuid(),
            booking.GetProperty("start").GetString()!,
            booking.GetProperty("end").GetString()!,
            booking.GetProperty("status").GetString()!,
            OptionalGuid(booking, "forUserId"),
            booking.GetProperty("madeByUserId").GetGuid(),
            OptionalInt(booking, "attendees"),
            OptionalString(booking, "title"),
            booking.GetProperty("createdAt").GetString()!,
            OptionalString(booking, "cancelledAt"),
            OptionalGuid(booking, "cancelledByUserId"),
            OptionalString(booking, "cancellationReason"))),
    ];

    private static readonly Lazy<IReadOnlyList<SeedActivityRow>> CachedActivity = new(() => ReadActivity());

    public static IReadOnlyList<SeedActivityRow> Activity => CachedActivity.Value;

    private static IReadOnlyList<SeedActivityRow> ReadActivity() =>
    [
        .. Seed.Value.GetProperty("activity").EnumerateArray().Select(entry => new SeedActivityRow(
            entry.GetProperty("action").GetString()!,
            entry.GetProperty("entityType").GetString()!,
            entry.GetProperty("entityId").GetGuid(),
            OptionalGuid(entry, "actorUserId"),
            entry.GetProperty("channel").GetString()!,
            OptionalString(entry, "reason"))),
    ];

    private static readonly Lazy<IReadOnlyList<SeedActivityEntryRow>> CachedActivityEntries = new(() => ReadActivityEntries());

    /// <summary>seed.json's <c>activity</c> in its own order (ids ascending, oldest first), every field the wire reads.</summary>
    public static IReadOnlyList<SeedActivityEntryRow> ActivityEntries => CachedActivityEntries.Value;

    private static IReadOnlyList<SeedActivityEntryRow> ReadActivityEntries() =>
    [
        .. Seed.Value.GetProperty("activity").EnumerateArray().Select(entry => new SeedActivityEntryRow(
            entry.GetProperty("id").GetInt64(),
            entry.GetProperty("occurredAt").GetString()!,
            OptionalGuid(entry, "actorUserId"),
            OptionalGuid(entry, "onBehalfOfUserId"),
            entry.GetProperty("channel").GetString()!,
            entry.GetProperty("action").GetString()!,
            entry.GetProperty("entityType").GetString()!,
            entry.GetProperty("entityId").GetGuid(),
            OptionalString(entry, "reason"))),
    ];

    public static SeedUserRow User(string name) => Users.Single(user => user.Name == name);

    public static SeedUserRow User(Guid id) => Users.Single(user => user.Id == id);

    public static SeedResourceRow Resource(string name) => Resources.Single(resource => resource.Name == name);

    public static SeedResourceRow Resource(Guid id) => Resources.Single(resource => resource.Id == id);

    public static SeedBookingRow Booking(Guid id) => Bookings.Single(booking => booking.Id == id);

    /// <summary>A fixture variant, <c>docs/design/fixture/variants/{name}.json</c>.</summary>
    public static JsonElement Variant(string name) => ReadJson("docs", "design", "fixture", "variants", name + ".json");

    private static JsonElement ReadJson(params string[] relativePath)
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "Aries.Bookings.sln")))
        {
            directory = directory.Parent;
        }

        Assert.NotNull(directory);
        var path = Path.Combine([directory.FullName, .. relativePath]);
        Assert.True(File.Exists(path), $"Expected {string.Join('/', relativePath)} under the solution root.");
        using var document = JsonDocument.Parse(File.ReadAllText(path));
        return document.RootElement.Clone();
    }

    private static string? OptionalString(JsonElement element, string name) =>
        element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;

    private static int? OptionalInt(JsonElement element, string name) =>
        element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.Number ? value.GetInt32() : null;

    private static Guid? OptionalGuid(JsonElement element, string name) =>
        element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetGuid() : null;
}
