using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Users;
using Aries.Bookings.Services.Ports;

namespace Aries.Bookings.Services;

public sealed class AuthService : IAuthService
{
    public AuthService(IUserRepository users, IPasswordHasher passwordHasher)
    {
        throw new NotImplementedException();
    }

    public Task<Result<User>> SignInAsync(string email, string password, CancellationToken ct) => throw new NotImplementedException();

    public Task<Result<User>> SignInDemoAsync(Guid userId, CancellationToken ct) => throw new NotImplementedException();
}
