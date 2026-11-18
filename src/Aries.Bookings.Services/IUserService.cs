using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Users;

namespace Aries.Bookings.Services;

public interface IUserService
{
    Task<Result<User>> GetCurrentUserAsync(Actor actor, CancellationToken ct);
}
