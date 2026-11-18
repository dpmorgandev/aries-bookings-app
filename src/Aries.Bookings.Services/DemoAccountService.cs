using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Users;
using Aries.Bookings.Services.Ports;

namespace Aries.Bookings.Services;

public sealed class DemoAccountService(IDemoAccountRepository demoAccounts) : IDemoAccountService
{
    public async Task<Result<IReadOnlyList<User>>> ListAsync(CancellationToken ct) =>
        Result<IReadOnlyList<User>>.Success(await demoAccounts.ListAsync(ct));
}
