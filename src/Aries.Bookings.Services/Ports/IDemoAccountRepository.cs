using Aries.Bookings.Domain.Users;

namespace Aries.Bookings.Services.Ports;

public interface IDemoAccountRepository
{
    /// <summary>The active users flagged <see cref="User.DemoFlag"/>, in a stable order.</summary>
    Task<IReadOnlyList<User>> ListAsync(CancellationToken ct);
}
