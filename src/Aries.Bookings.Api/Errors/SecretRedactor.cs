using System.Text.RegularExpressions;

namespace Aries.Bookings.Api.Errors;

/// <summary>
/// Replaces the configured secret values and anything shaped like an OpenAI key with <c>[redacted]</c>, so no log line
/// carries one (architecture C10).
/// </summary>
public sealed partial class SecretRedactor(IEnumerable<string?> secrets)
{
    private const string Replacement = "[redacted]";

    private readonly string[] secrets = [.. secrets.OfType<string>().Where(secret => secret.Length > 0)];

    [GeneratedRegex("sk-[A-Za-z0-9_-]{8,}")]
    private static partial Regex ApiKeyShape();

    public string Redact(string text)
    {
        var redacted = secrets.Aggregate(text, (current, secret) => current.Replace(secret, Replacement, StringComparison.Ordinal));
        return ApiKeyShape().Replace(redacted, Replacement);
    }
}
