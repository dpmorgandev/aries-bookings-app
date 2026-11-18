using System.ComponentModel.DataAnnotations;

namespace Aries.Bookings.Api.Auth;

/// <summary>Section <c>Auth</c> (architecture C9, C10). A missing or short key stops the app at boot.</summary>
public sealed class AuthOptions
{
    public const string Issuer = "aries-bookings";
    public const string Audience = "aries-bookings";

    [Required(ErrorMessage = "Auth:SigningKey is not set. Set it as an environment variable (Auth__SigningKey) or a user secret.")]
    [MinLength(32, ErrorMessage = "Auth:SigningKey must be at least 32 characters.")]
    public string SigningKey { get; init; } = string.Empty;

    [Range(1, 168)]
    public int TokenHours { get; init; } = 8;
}
