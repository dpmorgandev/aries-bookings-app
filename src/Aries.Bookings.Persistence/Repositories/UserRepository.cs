using Aries.Bookings.Domain.Users;
using Aries.Bookings.Persistence.Mappers;
using Aries.Bookings.Persistence.Records;
using Aries.Bookings.Services;
using Aries.Bookings.Services.Ports;
using Microsoft.EntityFrameworkCore;

namespace Aries.Bookings.Persistence.Repositories;

internal sealed class UserRepository(BookingsDbContext db) : IUserRepository
{
    public async Task<User?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var record = await db.Set<UserRecord>().AsNoTracking().SingleOrDefaultAsync(user => user.Id == id, ct);
        return record is null ? null : UserMapper.ToDomain(record);
    }

    public async Task<User?> FindByEmailAsync(string normalisedEmail, CancellationToken ct)
    {
        var record = await db.Set<UserRecord>().AsNoTracking().SingleOrDefaultAsync(user => user.Email == normalisedEmail, ct);
        return record is null ? null : UserMapper.ToDomain(record);
    }

    public Task<Page<User>> ListAsync(UserQuery query, CancellationToken ct) => throw new NotImplementedException();

    public void Add(User user) => throw new NotImplementedException();

    public void Update(User user) => throw new NotImplementedException();
}
