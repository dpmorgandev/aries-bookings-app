using Aries.Bookings.Domain.Users;

namespace Aries.Bookings.Services.Ports;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id, CancellationToken ct);

    Task<User?> FindByEmailAsync(string normalisedEmail, CancellationToken ct);
}
