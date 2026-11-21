using System.Globalization;
using Aries.Bookings.Domain.Common;

namespace Aries.Bookings.Api.Assistant;

/// <summary>Assistant C4: the stored instructions (<c>instructions.md</c>, an embedded resource), filled on every call with the caller's name and role and now in Europe/London.</summary>
public static class AssistantInstructions
{
    private const string ResourceName = "Aries.Bookings.Api.Assistant.instructions.md";

    private static readonly string Template = ReadTemplate();

    public static string For(AssistantCaller caller, DateTimeOffset now) => Template
        .Replace("{{now}}", OfficeTime.ToLocal(now).ToString("ddd dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture), StringComparison.Ordinal)
        .Replace("{{role}}", caller.Role.ToString(), StringComparison.Ordinal)
        .Replace("{{name}}", caller.Name, StringComparison.Ordinal);

    private static string ReadTemplate()
    {
        using var stream = typeof(AssistantInstructions).Assembly.GetManifestResourceStream(ResourceName)
            ?? throw new InvalidOperationException($"The embedded resource {ResourceName} is missing from the Api assembly.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
