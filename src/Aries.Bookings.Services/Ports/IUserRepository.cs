using Aries.Bookings.Domain.Users;

namespace Aries.Bookings.Services.Ports;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id, CancellationToken ct);

    Task<User?> FindByEmailAsync(string normalisedEmail, CancellationToken ct);

    /// <summary>
    /// CON-8 (Q14, architecture C7): <c>SELECT 1 FROM users WHERE id = @id FOR UPDATE</c> inside the transaction
    /// <c>IUnitOfWork.BeginAsync</c> opened, so a second booking for the same user waits for the first commit.
    /// </summary>
    Task LockAsync(Guid id, CancellationToken ct);

    /// <summary>Filters and pages in the database (USER-1's admin list).</summary>
    Task<Page<User>> ListAsync(UserQuery query, CancellationToken ct);

    /// <summary>Stages the insert; the use case's one <c>IUnitOfWork.SaveChangesAsync</c> writes it.</summary>
    void Add(User user);

    /// <summary>Stages the change onto the stored row; the use case's one save writes it.</summary>
    void Update(User user);
}
