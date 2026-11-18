using Aries.Bookings.Domain.Users;
using Aries.Bookings.Persistence.Mappers;
using Aries.Bookings.Persistence.Records;
using Aries.Bookings.Services.Ports;
using Microsoft.EntityFrameworkCore;

namespace Aries.Bookings.Persistence.Repositories;

internal sealed class DemoAccountRepository(BookingsDbContext db) : IDemoAccountRepository
{
    public async Task<IReadOnlyList<User>> ListAsync(CancellationToken ct)
    {
        var records = await db.Set<UserRecord>()
            .AsNoTracking()
            .Where(user => user.IsActive && user.Flags.Contains(User.DemoFlag))
            .OrderBy(user => user.Role)
            .ThenBy(user => user.Name)
            .ToListAsync(ct);
        return [.. records.Select(UserMapper.ToDomain)];
    }
}
