using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using Aries.Bookings.Domain.Common;

namespace Aries.Bookings.Api.Assistant;

/// <summary>
/// Assistant C2: a time in a tool's arguments, written in office time (Europe/London) as <c>YYYY-MM-DDTHH:mm</c>; it
/// holds the UTC instant, converted with the same office-time helper Services uses.
/// </summary>
[JsonConverter(typeof(OfficeInstantConverter))]
public readonly record struct OfficeInstant(DateTimeOffset Utc)
{
    internal const string LocalFormat = "yyyy-MM-dd'T'HH:mm";

    /// <summary>An instant as the model reads and writes times: office time, <c>YYYY-MM-DDTHH:mm</c>.</summary>
    public static string LocalText(DateTimeOffset utc) => OfficeTime.ToLocal(utc).ToString(LocalFormat, CultureInfo.InvariantCulture);
}

/// <summary>Reads exactly <c>YYYY-MM-DDTHH:mm</c>; anything else is a binding failure the model hears as <c>invalid_arguments</c>.</summary>
public sealed class OfficeInstantConverter : JsonConverter<OfficeInstant>
{
    public override OfficeInstant Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.String
            || !DateTime.TryParseExact(reader.GetString(), OfficeInstant.LocalFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var local))
        {
            throw new JsonException("A time must be a string in office time as YYYY-MM-DDTHH:mm.");
        }

        return new OfficeInstant(OfficeTime.ToUtc(DateOnly.FromDateTime(local), TimeOnly.FromDateTime(local)));
    }

    public override void Write(Utf8JsonWriter writer, OfficeInstant value, JsonSerializerOptions options) =>
        writer.WriteStringValue(OfficeInstant.LocalText(value.Utc));
}
