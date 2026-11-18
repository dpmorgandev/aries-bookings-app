using Aries.Bookings.Domain.Users;
using Aries.Bookings.Persistence.Records;
using Riok.Mapperly.Abstractions;

namespace Aries.Bookings.Persistence.Mappers;

[Mapper]
internal static partial class UserMapper
{
    /// <summary>For an add. The repository sets <c>CreatedAt</c>; <c>Version</c> (xmin) belongs to the database.</summary>
    [MapperIgnoreTarget(nameof(UserRecord.CreatedAt))]
    [MapperIgnoreTarget(nameof(UserRecord.Version))]
    public static partial UserRecord ToRecord(User user);

    [MapperIgnoreTarget(nameof(UserRecord.CreatedAt))]
    [MapperIgnoreTarget(nameof(UserRecord.Version))]
    public static partial void Apply(User user, UserRecord record);

    public static User ToDomain(UserRecord record) => User.Restore(
        record.Id,
        record.Name,
        record.Email,
        record.PasswordHash,
        Enum.Parse<Role>(record.Role),
        record.Flags.ToHashSet(StringComparer.Ordinal),
        record.IsActive);
}
