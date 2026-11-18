using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Users;

namespace Aries.Bookings.Services;

public interface IDemoAccountService
{
    Task<Result<IReadOnlyList<User>>> ListAsync(CancellationToken ct);
}
