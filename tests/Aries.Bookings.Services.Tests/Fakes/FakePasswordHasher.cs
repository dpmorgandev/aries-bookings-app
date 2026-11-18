using Aries.Bookings.Services.Ports;
using Aries.Bookings.Services.Tests.Builders;

namespace Aries.Bookings.Services.Tests.Fakes;

public sealed class FakePasswordHasher : IPasswordHasher
{
    public string Hash(string password) => UserBuilder.FakePasswordHasherForm(password);

    public bool Verify(string passwordHash, string password) =>
        string.Equals(passwordHash, UserBuilder.FakePasswordHasherForm(password), StringComparison.Ordinal);
}
