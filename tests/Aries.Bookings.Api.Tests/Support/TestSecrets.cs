using System.Security.Cryptography;

namespace Aries.Bookings.Api.Tests.Support;

/// <summary>
/// Passwords made at run time (David's ruling on S2: no password in the repository). Each call gives a fresh
/// 24-character value. No test asserts the value itself; tests only send back what they stored. The value always
/// holds an upper-case letter, so <c>ToLowerInvariant()</c> of it is a different, wrong password.
/// </summary>
public static class TestSecrets
{
    private const string Upper = "ABCDEFGHJKLMNPQRSTUVWXYZ";
    private const string Lower = "abcdefghijkmnopqrstuvwxyz";
    private const string Digits = "23456789";
    private const string Any = Upper + Lower + Digits;

    public static string NewPassword() =>
        string.Concat(
            RandomNumberGenerator.GetString(Upper, 1),
            RandomNumberGenerator.GetString(Lower, 1),
            RandomNumberGenerator.GetString(Digits, 1),
            RandomNumberGenerator.GetString(Any, 21));

    /// <summary>
    /// A fake OpenAI key in the real key's shape (<c>sk-…</c>), made at run time: never a real key, never in the
    /// repository (assistant C8). It opens nothing; tests use it only to look for it where it must not appear.
    /// </summary>
    public static string NewApiKey() => "sk-test-" + RandomNumberGenerator.GetString(Any, 40);
}
