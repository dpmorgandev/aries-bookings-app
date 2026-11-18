namespace Aries.Bookings.Api.Configuration;

public static class RateLimitPolicies
{
    /// <summary>Sign-in routes: 10 a minute per client IP (api-contract C3.8).</summary>
    public const string SignIn = "sign-in";
}
