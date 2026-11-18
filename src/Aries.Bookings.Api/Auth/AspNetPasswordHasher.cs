using Aries.Bookings.Services.Ports;
using Microsoft.AspNetCore.Identity;

namespace Aries.Bookings.Api.Auth;

/// <summary>The <see cref="IPasswordHasher"/> adapter over ASP.NET Core's PBKDF2 hasher (no Identity stores).</summary>
public sealed class AspNetPasswordHasher : IPasswordHasher
{
    private static readonly PasswordHasher<string> Hasher = new();

    public string Hash(string password) => Hasher.HashPassword(string.Empty, password);

    public bool Verify(string passwordHash, string password) =>
        Hasher.VerifyHashedPassword(string.Empty, passwordHash, password) != PasswordVerificationResult.Failed;
}
