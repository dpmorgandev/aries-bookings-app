using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Users;

namespace Aries.Bookings.Services;

public interface IAuthService
{
    Task<Result<User>> SignInAsync(string email, string password, CancellationToken ct);

    Task<Result<User>> SignInDemoAsync(Guid userId, CancellationToken ct);
}
