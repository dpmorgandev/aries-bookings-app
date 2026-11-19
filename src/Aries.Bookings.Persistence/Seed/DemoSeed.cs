using Aries.Bookings.Domain.Resources;
using Aries.Bookings.Domain.Users;
using Aries.Bookings.Persistence.Records;
using Aries.Bookings.Services.Ports;
using Microsoft.EntityFrameworkCore;

namespace Aries.Bookings.Persistence.Seed;

/// <summary>
/// DATA-2, the part that exists so far: demo users, resources and bookings (data-model C10). Writes records directly and only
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
        var (bookings, audit) = SeedBookings.Build(now);
        db.Set<BookingRecord>().AddRange(bookings);
        db.Set<AuditEntryRecord>().AddRange(audit);
        await db.SaveChangesAsync(ct);
    }

    /// <summary>Fixed ids, so every fresh database looks the same and the design fixtures line up.</summary>
    internal static Guid SeedId(int kind, int number) => new($"00000000-0000-4000-8000-{kind}{number:D11}");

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
