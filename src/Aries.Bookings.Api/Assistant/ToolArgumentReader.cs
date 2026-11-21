using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aries.Bookings.Api.Assistant;

/// <summary>Assistant C2.3: binds a tool call's JSON to its arguments, strictly; what fails to bind is described, never echoed.</summary>
public static class ToolArgumentReader
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        RespectRequiredConstructorParameters = true,
        RespectNullableAnnotations = true,
        Converters = { new JsonStringEnumConverter(allowIntegerValues: false) },
    };

    public static bool TryRead<T>(string json, [NotNullWhen(true)] out T? arguments, [NotNullWhen(false)] out string? problem)
    {
        try
        {
            arguments = JsonSerializer.Deserialize<T>(json, Options);
            problem = arguments is null ? "The arguments were empty. Send an object with every property of the schema." : null;
            return arguments is not null;
        }
        catch (JsonException failure)
        {
            arguments = default;
            problem = failure.Path is { Length: > 0 } path && path != "$"
                ? $"The arguments do not match the schema at {path}. Send every property, with the type the schema gives."
                : "The arguments do not match the schema. Send every property, with the type the schema gives.";
            return false;
        }
    }
}
