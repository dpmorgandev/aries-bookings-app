using Aries.Bookings.Domain.Users;
using Aries.Bookings.Persistence.Mappers;
using Aries.Bookings.Persistence.Records;
using Aries.Bookings.Services;
using Aries.Bookings.Services.Ports;
using Microsoft.EntityFrameworkCore;

namespace Aries.Bookings.Persistence.Repositories;

internal sealed class UserRepository(BookingsDbContext db, TimeProvider clock) : IUserRepository
{
    /// <summary>Tracked, so a later <see cref="Update"/> changes this very record and the <c>xmin</c> check sees what was read.</summary>
    public async Task<User?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var record = await db.Set<UserRecord>().SingleOrDefaultAsync(user => user.Id == id, ct);
        return record is null ? null : UserMapper.ToDomain(record);
    }

    public async Task<User?> FindByEmailAsync(string normalisedEmail, CancellationToken ct)
    {
        var record = await db.Set<UserRecord>().AsNoTracking().SingleOrDefaultAsync(user => user.Email == normalisedEmail, ct);
        return record is null ? null : UserMapper.ToDomain(record);
    }

    public async Task<Page<User>> ListAsync(UserQuery query, CancellationToken ct)
    {
        var pattern = query.Search is null ? null : $"%{LikeEscaped(query.Search)}%";
        var role = query.Role?.ToString();
        var matching = db.Set<UserRecord>()
            .AsNoTracking()
            .Where(user => pattern == null || EF.Functions.ILike(user.Name, pattern) || EF.Functions.ILike(user.Email, pattern))
            .Where(user => role == null || user.Role == role)
            .Where(user => query.Active == null || user.IsActive == query.Active);

        var totalCount = await matching.CountAsync(ct);
        var records = await matching
            .OrderBy(user => user.Name)
            .ThenBy(user => user.Id)
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(ct);

        return new Page<User>([.. records.Select(UserMapper.ToDomain)], query.PageNumber, query.PageSize, totalCount);
    }

    /// <summary>CON-8 (Q14): the row lock inside the transaction <c>BeginAsync</c> opened; the commit releases it.</summary>
    public async Task LockAsync(Guid id, CancellationToken ct) =>
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT 1 FROM users WHERE id = {id} FOR UPDATE", ct);

    public void Add(User user)
    {
        var record = UserMapper.ToRecord(user);
        record.CreatedAt = clock.GetUtcNow();
        db.Set<UserRecord>().Add(record);
    }

    public void Update(User user) => UserMapper.Apply(user, db.Set<UserRecord>().Local.Single(record => record.Id == user.Id));

    private static string LikeEscaped(string text) =>
        text.Replace("\\", "\\\\", StringComparison.Ordinal).Replace("%", "\\%", StringComparison.Ordinal).Replace("_", "\\_", StringComparison.Ordinal);
}
