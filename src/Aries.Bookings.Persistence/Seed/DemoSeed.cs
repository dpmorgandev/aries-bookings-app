using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Domain.Constraints;
using Aries.Bookings.Domain.Resources;
using Aries.Bookings.Domain.Users;
using Aries.Bookings.Persistence.Mappers;
using Aries.Bookings.Persistence.Records;
using Aries.Bookings.Services.Ports;
using Microsoft.EntityFrameworkCore;

namespace Aries.Bookings.Persistence.Seed;

/// <summary>
/// DATA-2, the part that exists so far: demo users, resources, bookings, catering orders and the audit log (data-model C10). Writes records directly and only
/// into an empty <c>users</c> table, so a restart never duplicates anything. Every account shares one password,
/// stored hashed; later features add their own seed rows beside these.
/// </summary>
internal static class DemoSeed
{
    private const string Office = "London office";

    private sealed record SeedUser(int Number, string Name, string Email, Role Role, string[] Flags, bool IsActive);

    private sealed record SeedResource(
        int Number, string Type, string Name, string Description, int Seats, RoomFeature[] Features, string? Plate);

    private static readonly SeedUser[] Users =
    [
        new(1, "Priya Shah", "priya.shah@example.com", Role.Admin, [User.DemoFlag], true),
        new(2, "Sam Okafor", "sam.okafor@example.com", Role.Member, [User.DriverFlag, User.DemoFlag], true),
        new(3, "Maya Chen", "maya.chen@example.com", Role.Member, [User.DriverFlag], true),
        new(4, "Jordan Lee", "jordan.lee@example.com", Role.Member, [], true),
        new(5, "Tom Hughes", "tom.hughes@example.com", Role.Member, [], true),
        new(6, "Aisha Rahman", "aisha.rahman@example.com", Role.Member, [], true),
        new(7, "Ben Carter", "ben.carter@example.com", Role.Member, [], true),
        new(8, "Lucy Evans", "lucy.evans@example.com", Role.Member, [], false),
    ];

    private static readonly SeedResource[] Resources =
    [
        new(1, "Room", "Board Room", "L5, 12 seats", 12, [RoomFeature.Screen, RoomFeature.VideoConference, RoomFeature.Whiteboard], null),
        new(2, "Room", "Thames", "L4, 8 seats", 8, [RoomFeature.Screen, RoomFeature.VideoConference], null),
        new(3, "Room", "Kew", "L4, 6 seats", 6, [RoomFeature.Screen, RoomFeature.Whiteboard], null),
        new(4, "Room", "Hampstead", "L3, 4 seats", 4, [RoomFeature.Screen], null),
        new(5, "Room", "Focus Pod 1", "L3, 2 seats", 2, [], null),
        new(6, "Room", "Focus Pod 2", "L3, 2 seats", 2, [], null),
        new(7, "Car", "Pool Car 1", "5 seats", 5, [], "AR24 BKA"),
        new(8, "Car", "Pool Car 2", "5 seats", 5, [], "AR24 BKB"),
        new(9, "Car", "Van", "3 seats", 3, [], "AR73 VAN"),
    ];

    private static readonly IReadOnlySet<DayOfWeek> Weekdays =
        new HashSet<DayOfWeek> { DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday };

    /// <summary>Data-model C10's type defaults: rooms 4 h, 60 days, Mon–Fri 08:00–19:00; cars 3 days, 60 days, drivers, 30 min, 2; catering 24 h.</summary>
    private static readonly (string Type, Constraint Constraint)[] TypeDefaults =
    [
        (ResourceTypeCodes.Room, new MaxDuration(240)),
        (ResourceTypeCodes.Room, new Horizon(60)),
        (ResourceTypeCodes.Room, new AvailabilityWindow(Weekdays, new TimeOnly(8, 0), new TimeOnly(19, 0))),
        (ResourceTypeCodes.Car, new MaxDuration(4320)),
        (ResourceTypeCodes.Car, new Horizon(60)),
        (ResourceTypeCodes.Car, new WhoMayBook(null, User.DriverFlag)),
        (ResourceTypeCodes.Car, new BookingBuffer(30)),
        (ResourceTypeCodes.Car, new Quota(2)),
        (ResourceTypeCodes.Catering, new MinNotice(1440)),
    ];

    /// <summary>The Focus Pods override CON-1 to 120 min; the Board Room needs an admin's approval (CON-9).</summary>
    private static readonly (int Resource, Constraint Constraint)[] ResourceOverrides =
    [
        (5, new MaxDuration(120)),
        (6, new MaxDuration(120)),
        (1, new RequiresApproval()),
    ];

    private static readonly (string Name, string Description)[] CateringItems =
    [
        ("Coffee and tea", "Fresh coffee and a selection of teas"),
        ("Breakfast pastries", "Mixed croissants and pastries"),
        ("Sandwich platter", "Mixed sandwiches on a platter"),
        ("Fruit bowl", "Seasonal fruit"),
        ("Vegan lunch box", "A vegan lunch box each"),
    ];

    public static async Task RunAsync(
        BookingsDbContext db, string demoPassword, IPasswordHasher hasher, DateTimeOffset now, CancellationToken ct)
    {
        if (await db.Set<UserRecord>().AnyAsync(ct))
        {
            return;
        }

        var passwordHash = hasher.Hash(demoPassword);
        db.Set<UserRecord>().AddRange(Users.Select(user => ToRecord(user, passwordHash, now)));
        db.Set<ResourceRecord>().AddRange(Resources.Select(resource => ToRecord(resource, now)));
        db.Set<ConstraintRecord>().AddRange(ConstraintRows(now));
        db.Set<CateringItemRecord>().AddRange(CateringItems.Select((item, index) => ToRecord(index + 1, item.Name, item.Description)));
        var (bookings, catering, audit, messages) = SeedBookings.Build(now);
        db.Set<AssistantMessageRecord>().AddRange(messages);
        db.Set<BookingRecord>().AddRange(bookings);
        db.Set<CateringOrderRecord>().AddRange(catering);
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        await db.SaveChangesAsync(ct);

        // Saved alone, after the rows it points at, so EF inserts the entries in seed.json's order and the identity
        // ids come out as its activity ids (a batch that also held the users and bookings would reorder them by foreign key).
        db.Set<AuditEntryRecord>().AddRange(audit);
        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
    }

    /// <summary>Fixed ids, so every fresh database looks the same and the design fixtures line up.</summary>
    internal static Guid SeedId(int kind, int number) => new($"00000000-0000-4000-8000-{kind}{number:D11}");

    private static IEnumerable<ConstraintRecord> ConstraintRows(DateTimeOffset now)
    {
        var typeRows = TypeDefaults.Select((row, index) => ToRecord(
            SeedId(5, index + 1), row.Constraint, now, typeCode: row.Type, resourceId: null));
        var resourceRows = ResourceOverrides.Select((row, index) => ToRecord(
            SeedId(5, TypeDefaults.Length + index + 1), row.Constraint, now, typeCode: null, resourceId: SeedId(2, row.Resource)));
        return [.. typeRows, .. resourceRows];
    }

    private static ConstraintRecord ToRecord(Guid id, Constraint constraint, DateTimeOffset now, string? typeCode, Guid? resourceId)
    {
        var record = new ConstraintRecord { Id = id, ResourceTypeCode = typeCode, ResourceId = resourceId, UpdatedAt = now };
        ConstraintMapper.Apply(constraint, record);
        return record;
    }

    private static CateringItemRecord ToRecord(int number, string name, string description) => new()
    {
        Id = SeedId(3, number),
        Name = name,
        NameKey = CateringItem.NormaliseName(name),
        Description = description,
        IsRetired = false,
    };

    private static UserRecord ToRecord(SeedUser user, string passwordHash, DateTimeOffset now) => new()
    {
        Id = SeedId(1, user.Number),
        Name = user.Name,
        Email = user.Email,
        PasswordHash = passwordHash,
        Role = user.Role.ToString(),
        Flags = user.Flags,
        IsActive = user.IsActive,
        CreatedAt = now,
    };

    private static ResourceRecord ToRecord(SeedResource resource, DateTimeOffset now) => new()
    {
        Id = SeedId(2, resource.Number),
        TypeCode = resource.Type,
        Name = resource.Name,
        NameKey = resource.Name.Trim().ToLowerInvariant(),
        Location = Office,
        Description = resource.Description,
        Seats = resource.Seats,
        Features = [.. resource.Features.Select(feature => feature.ToString())],
        Plate = resource.Plate,
        IsRetired = false,
        CreatedAt = now,
    };
}
