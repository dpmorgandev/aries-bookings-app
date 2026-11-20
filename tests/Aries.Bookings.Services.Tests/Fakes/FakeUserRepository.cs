using Aries.Bookings.Domain.Users;
using Aries.Bookings.Services.Ports;

namespace Aries.Bookings.Services.Tests.Fakes;

/// <summary>
/// In-memory users. Email lookup is an exact match on the stored (normalised) email, as the database's. Adds and
/// updates are staged on <see cref="UnitOfWork"/> and show only after its save.
/// </summary>
public sealed class FakeUserRepository(params User[] users) : IUserRepository
{
    private readonly List<User> users = [.. users];

    public FakeUnitOfWork UnitOfWork { get; init; } = new();

    /// <summary>The users as committed by the last save.</summary>
    public IReadOnlyList<User> Committed => users;

    public UserQuery? LastQuery { get; private set; }

    public Task<User?> GetByIdAsync(Guid id, CancellationToken ct) =>
        Task.FromResult(users.SingleOrDefault(user => user.Id == id));

    public Task<User?> FindByEmailAsync(string normalisedEmail, CancellationToken ct) =>
        Task.FromResult(users.SingleOrDefault(user => string.Equals(user.Email, normalisedEmail, StringComparison.Ordinal)));

    /// <summary>CON-8's row lock (architecture C7): recorded on the unit of work as <c>lock:&lt;id&gt;</c>.</summary>
    public Task LockAsync(Guid id, CancellationToken ct)
    {
        UnitOfWork.Events.Add($"lock:{id}");
        return Task.CompletedTask;
    }

    public Task<Page<User>> ListAsync(UserQuery query, CancellationToken ct)
    {
        LastQuery = query;
        var matching = users
            .Where(user => query.Search is null
                || user.Name.Contains(query.Search, StringComparison.OrdinalIgnoreCase)
                || user.Email.Contains(query.Search, StringComparison.OrdinalIgnoreCase))
            .Where(user => query.Role is null || user.Role == query.Role)
            .Where(user => query.Active is null || user.IsActive == query.Active)
            .OrderBy(user => user.Name, StringComparer.Ordinal)
            .ToList();
        var items = matching.Skip((query.PageNumber - 1) * query.PageSize).Take(query.PageSize).ToList();
        return Task.FromResult(new Page<User>(items, query.PageNumber, query.PageSize, matching.Count));
    }

    public void Add(User user) => UnitOfWork.Stage(() => users.Add(user));

    public void Update(User user) => UnitOfWork.Stage(() => users[users.FindIndex(stored => stored.Id == user.Id)] = user);
}
