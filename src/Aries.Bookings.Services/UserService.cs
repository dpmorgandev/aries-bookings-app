using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Users;
using Aries.Bookings.Services.Ports;

namespace Aries.Bookings.Services;

public sealed class UserService : IUserService
{
    public UserService(IUserRepository users)
    {
        throw new NotImplementedException();
    }

    public Task<Result<User>> GetCurrentUserAsync(Actor actor, CancellationToken ct) => throw new NotImplementedException();
}
