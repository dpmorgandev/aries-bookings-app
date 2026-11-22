using System.Net;
using System.Text.Json;
using Aries.Bookings.Api.Tests.Builders;

namespace Aries.Bookings.Api.Tests.Support;

/// <summary>Someone named on a booking: api-contract C9's <c>{id, name}</c>.</summary>
public sealed record Person(Guid Id, string Name)
{
    public static Person Of(SignedInUser user) => new(user.User.Id, user.User.Name);

    public static Person Of(TestUser user) => new(user.Id, user.Name);
}

/// <summary>
/// What a booking must read back as (api-contract C9 <c>Booking</c>, amendment AC). Instants are the exact wire text,
/// UTC with <c>Z</c> (C1.3, UX-1). <c>Status</c> is the wire's <c>Active | Pending | Cancelled</c>.
/// </summary>
public sealed record ExpectedBooking(
    Guid Id,
    string Kind,
    string Status,
    TestResource Resource,
    string Start,
    string End,
    int? Attendees,
    string? Title,
    Person? BookedFor,
    Person BookedBy,
    string? CancelledAt,
    Person? CancelledBy,
    string? CancelReason,
    string CreatedAt,
    ExpectedCatering? Catering = null,
    string? CheckedInAt = null,
    string? ReleasedAt = null);

/// <summary>Api-contract C9 amendment AC's <c>Booking.catering</c> = <c>{itemId, itemName, headcount, notes, status}</c> (RES-4).</summary>
public sealed record ExpectedCatering(Guid ItemId, string ItemName, int Headcount, string? Notes, string Status);

/// <summary>Testing C2's shared read-back helper for bookings and blocks.</summary>
public static class BookingReadBack
{
    /// <summary>
    /// Every field api-contract C9 gives a <c>Booking</c>, BOOK-7's <c>checkedInAt</c> and <c>releasedAt</c> included
    /// (amendment AC; C8.6.1.4): null on a booking never checked in or released, but always on the wire.
    /// </summary>
    public static readonly string[] BookingFields =
    [
        "id", "kind", "status", "resource", "start", "end", "attendees", "title", "catering", "bookedFor", "bookedBy",
        "cancelledAt", "cancelledBy", "cancelReason", "createdAt", "checkedInAt", "releasedAt",
    ];

    /// <summary>A Member's booking made at the test clock and not cancelled.</summary>
    public static ExpectedBooking Active(
        Guid id, TestResource resource, string start, string end, int attendees, string title, Person bookedFor) =>
        new(id, "Booking", "Active", resource, start, end, attendees, title, bookedFor, bookedFor, null, null, null, "2026-11-24T09:00:00Z");

    public static void AssertPerson(JsonElement element, Person? expected)
    {
        if (expected is null)
        {
            Assert.Equal(JsonValueKind.Null, element.ValueKind);
            return;
        }

        Assert.Equal(expected.Id, Json.Property(element, "id").GetGuid());
        Assert.Equal(expected.Name, Json.String(element, "name"));
    }

    /// <summary>Api-contract C9 amendment AC's <c>ResourceSummary</c>: <c>{id, name, type, seats, plate}</c>.</summary>
    public static void AssertResourceSummary(JsonElement resource, TestResource expected)
    {
        Assert.Equal(expected.Id, Json.Property(resource, "id").GetGuid());
        Assert.Equal(expected.Name, Json.String(resource, "name"));
        Assert.Equal(expected.Type, Json.String(resource, "type"));
        var seats = Json.Property(resource, "seats");
        Assert.Equal(expected.Seats, seats.ValueKind == JsonValueKind.Null ? (int?)null : seats.GetInt32());
        Assert.Equal(expected.Plate, Json.String(resource, "plate"));
    }

    public static void AssertBooking(JsonElement booking, ExpectedBooking expected)
    {
        Assert.All(BookingFields, field => Assert.True(Json.Has(booking, field), $"A Booking carries '{field}' (api-contract C9): {booking}."));
        Assert.Equal(expected.Id, Json.Property(booking, "id").GetGuid());
        Assert.Equal(expected.Kind, Json.String(booking, "kind"));
        Assert.Equal(expected.Status, Json.String(booking, "status"));
        AssertResourceSummary(Json.Property(booking, "resource"), expected.Resource);
        Assert.Equal(expected.Start, Json.String(booking, "start"));
        Assert.Equal(expected.End, Json.String(booking, "end"));
        var attendees = Json.Property(booking, "attendees");
        Assert.Equal(expected.Attendees, attendees.ValueKind == JsonValueKind.Null ? (int?)null : attendees.GetInt32());
        if (expected.Kind == "Booking")
        {
            Assert.Equal(expected.Title, Json.String(booking, "title"));
        }

        AssertCatering(Json.Property(booking, "catering"), expected.Catering);
        AssertPerson(Json.Property(booking, "bookedFor"), expected.BookedFor);
        AssertPerson(Json.Property(booking, "bookedBy"), expected.BookedBy);
        Assert.Equal(expected.CancelledAt, Json.String(booking, "cancelledAt"));
        AssertPerson(Json.Property(booking, "cancelledBy"), expected.CancelledBy);
        Assert.Equal(expected.CancelReason, Json.String(booking, "cancelReason"));
        Assert.Equal(expected.CreatedAt, Json.String(booking, "createdAt"));
        Assert.Equal(expected.CheckedInAt, Json.String(booking, "checkedInAt"));
        Assert.Equal(expected.ReleasedAt, Json.String(booking, "releasedAt"));
    }

    /// <summary>The booking's catering order (RES-4), or null when it has none.</summary>
    public static void AssertCatering(JsonElement catering, ExpectedCatering? expected)
    {
        if (expected is null)
        {
            Assert.Equal(JsonValueKind.Null, catering.ValueKind);
            return;
        }

        Assert.Equal(expected.ItemId, Json.Property(catering, "itemId").GetGuid());
        Assert.Equal(expected.ItemName, Json.String(catering, "itemName"));
        Assert.Equal(expected.Headcount, Json.Property(catering, "headcount").GetInt32());
        Assert.Equal(expected.Notes, Json.String(catering, "notes"));
        Assert.Equal(expected.Status, Json.String(catering, "status"));
    }

    /// <summary>Reads <c>GET /api/bookings/{id}</c> with the client's token and compares it (testing C2's full read-back).</summary>
    public static async Task AssertBookingAsync(HttpClient client, ExpectedBooking expected, CancellationToken ct)
    {
        var response = await client.GetAsync($"/api/bookings/{expected.Id}", ct);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        AssertBooking(await Json.ReadAsync(response, ct), expected);
    }

    /// <summary>The ids of a page's or a list's bookings.</summary>
    public static IReadOnlyList<Guid> Ids(IEnumerable<JsonElement> bookings) =>
        [.. bookings.Select(booking => Json.Property(booking, "id").GetGuid())];
}
