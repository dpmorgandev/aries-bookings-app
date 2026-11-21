using System.Net;
using System.Text.Json;

namespace Aries.Bookings.Api.Tests.Support;

/// <summary>
/// One utilisation row on the wire (api-contract C8.7): <c>{resourceId, resourceName, type, availableHours, bookedHours,
/// utilisation, seatUtilisation, bookingCount}</c>; the ratios 0–1 to 3 dp, <c>seatUtilisation</c> null with no bookings.
/// <see cref="Fields"/> is every property the row carries.
/// </summary>
public sealed record WireUtilisationRow(
    Guid ResourceId,
    string? ResourceName,
    string? Type,
    double AvailableHours,
    double BookedHours,
    double? Utilisation,
    double? SeatUtilisation,
    int BookingCount,
    IReadOnlyList<string> Fields)
{
    public static WireUtilisationRow From(JsonElement row) => new(
        Json.Property(row, "resourceId").GetGuid(),
        Json.String(row, "resourceName"),
        Json.String(row, "type"),
        Json.Property(row, "availableHours").GetDouble(),
        Json.Property(row, "bookedHours").GetDouble(),
        UtilisationApi.NumberOrNull(row, "utilisation"),
        UtilisationApi.NumberOrNull(row, "seatUtilisation"),
        Json.Property(row, "bookingCount").GetInt32(),
        [.. row.EnumerateObject().Select(property => property.Name)]);
}

/// <summary>UTIL-3's peak hour on the wire: <c>{dayOfWeek, hour, bookedHours}</c>, <c>dayOfWeek</c> ISO (1 = Mon … 7 = Sun) as the design fixture has it.</summary>
public sealed record WirePeakHour(int DayOfWeek, int Hour, double BookedHours);

/// <summary>UTIL-3's insights on the wire (api-contract C8.7): <c>{mostUsed, leastUsed, peakHours, halfEmpty}</c>.</summary>
public sealed record WireInsights(
    IReadOnlyList<WireUtilisationRow> MostUsed,
    IReadOnlyList<WireUtilisationRow> LeastUsed,
    IReadOnlyList<WirePeakHour> PeakHours,
    IReadOnlyList<WireUtilisationRow> HalfEmpty);

/// <summary>Testing C2's shared read helper for <c>GET /api/utilisation</c> and <c>GET /api/utilisation/insights</c>.</summary>
public static class UtilisationApi
{
    public static readonly string[] RowFields =
        ["availableHours", "bookedHours", "bookingCount", "resourceId", "resourceName", "seatUtilisation", "type", "utilisation"];

    public static string Path(string from, string to, string? type = null, Guid? resourceId = null) =>
        $"/api/utilisation?from={from}&to={to}{(type is null ? string.Empty : $"&type={type}")}{(resourceId is null ? string.Empty : $"&resourceId={resourceId}")}";

    public static string InsightsPath(string from, string to, string? type = null) =>
        $"/api/utilisation/insights?from={from}&to={to}{(type is null ? string.Empty : $"&type={type}")}";

    public static double? NumberOrNull(JsonElement element, string name)
    {
        var value = Json.Property(element, name);
        return value.ValueKind == JsonValueKind.Null ? null : value.GetDouble();
    }

    /// <summary><c>GET {path}</c>: 200 and a JSON array of utilisation rows.</summary>
    public static async Task<IReadOnlyList<WireUtilisationRow>> ReadAsync(HttpClient client, string path, CancellationToken ct)
    {
        var response = await client.GetAsync(path, ct);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await Json.ReadAsync(response, ct);
        Assert.Equal(JsonValueKind.Array, body.ValueKind);
        return [.. body.EnumerateArray().Select(WireUtilisationRow.From)];
    }

    /// <summary><c>GET {path}</c> on the insights route: 200 and its four lists.</summary>
    public static async Task<WireInsights> ReadInsightsAsync(HttpClient client, string path, CancellationToken ct)
    {
        var response = await client.GetAsync(path, ct);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await Json.ReadAsync(response, ct);
        return new WireInsights(
            [.. Json.Array(body, "mostUsed").Select(WireUtilisationRow.From)],
            [.. Json.Array(body, "leastUsed").Select(WireUtilisationRow.From)],
            [
                .. Json.Array(body, "peakHours").Select(peak => new WirePeakHour(
                    Json.Property(peak, "dayOfWeek").GetInt32(), Json.Property(peak, "hour").GetInt32(), Json.Property(peak, "bookedHours").GetDouble())),
            ],
            [.. Json.Array(body, "halfEmpty").Select(WireUtilisationRow.From)]);
    }

    /// <summary>Every field of one row, each exact: the contract's eight and no other, then the values.</summary>
    public static void AssertRow(
        WireUtilisationRow row, Guid resourceId, string name, string type, double availableHours, double bookedHours,
        double? utilisation, double? seatUtilisation, int bookingCount)
    {
        Assert.Equal(RowFields, row.Fields.Order(StringComparer.Ordinal));
        Assert.Equal(resourceId, row.ResourceId);
        Assert.Equal(name, row.ResourceName);
        Assert.Equal(type, row.Type);
        Assert.Equal(availableHours, row.AvailableHours);
        Assert.Equal(bookedHours, row.BookedHours);
        Assert.Equal(utilisation, row.Utilisation);
        Assert.Equal(seatUtilisation, row.SeatUtilisation);
        Assert.Equal(bookingCount, row.BookingCount);
    }
}
