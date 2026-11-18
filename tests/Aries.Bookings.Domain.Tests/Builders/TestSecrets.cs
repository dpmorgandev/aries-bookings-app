using System.Security.Cryptography;

namespace Aries.Bookings.Domain.Tests.Builders;

/// <summary>
/// Stored password hashes made at run time (David's ruling on S2: no password or hash in the repository). The domain
/// never reads a hash, it only carries it, so each call gives a fresh opaque value. No test asserts the value
/// itself; tests only check that the hash they stored comes back unchanged.
/// </summary>
public static class TestSecrets
{
    private const string Any = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz23456789";

    public static string NewPasswordHash() => string.Concat("hash-", RandomNumberGenerator.GetString(Any, 32));
}
