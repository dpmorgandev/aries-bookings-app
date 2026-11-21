using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using Aries.Bookings.Api.Serialization;

namespace Aries.Bookings.Api.Assistant;

/// <summary>What the model reads back from a tool: JSON written the way the API writes it (camelCase, string enums, instants in UTC with <c>Z</c>).</summary>
public static class ToolJson
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter(), new UtcDateTimeOffsetConverter() },
    };

    public static JsonObject Object<T>(T value) => JsonSerializer.SerializeToNode(value, Options)!.AsObject();
}
