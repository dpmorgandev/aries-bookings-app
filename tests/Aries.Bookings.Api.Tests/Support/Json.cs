using System.Text.Json;

namespace Aries.Bookings.Api.Tests.Support;

/// <summary>Reads response bodies as raw JSON, so the tests check the wire contract and not the Api's DTO types.</summary>
public static class Json
{
    public static async Task<JsonElement> ReadAsync(HttpResponseMessage response, CancellationToken ct)
    {
        var text = await response.Content.ReadAsStringAsync(ct);
        Assert.False(string.IsNullOrWhiteSpace(text), $"Expected a JSON body, got an empty one ({(int)response.StatusCode}).");
        using var document = JsonDocument.Parse(text);
        return document.RootElement.Clone();
    }

    public static JsonElement Property(JsonElement element, string name)
    {
        Assert.Equal(JsonValueKind.Object, element.ValueKind);
        Assert.True(element.TryGetProperty(name, out var value), $"Expected property '{name}' in {element}.");
        return value;
    }

    public static bool Has(JsonElement element, string name) =>
        element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out _);

    public static string? String(JsonElement element, string name)
    {
        var value = Property(element, name);
        return value.ValueKind == JsonValueKind.Null ? null : value.GetString();
    }

    public static IReadOnlyList<JsonElement> Array(JsonElement element, string name)
    {
        var value = Property(element, name);
        Assert.Equal(JsonValueKind.Array, value.ValueKind);
        return [.. value.EnumerateArray()];
    }
}
