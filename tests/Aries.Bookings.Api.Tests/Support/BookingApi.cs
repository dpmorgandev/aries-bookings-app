using System.Net;
using System.Text.Json;
using Aries.Bookings.Api.Tests.Builders;

namespace Aries.Bookings.Api.Tests.Support;

/// <summary>
/// The F4 routes' request bodies (api-contract C8.3, C8.6), each field pinned, and the fixtures the booking tests share.
/// Ids are fixed per class (<c>0193b2c4-…-0000000&lt;class&gt;&lt;n&gt;</c>), never random.
/// </summary>
public static class BookingApi
{
    /// <summary>A fixed id: <paramref name="classNumber"/> keeps one test class's rows apart from another's.</summary>
    public static Guid Id(int classNumber, int n) => new($"0193b2c4-0000-7000-8000-0000000{classNumber:d2}{n:d3}");

    /// <summary><c>POST /api/bookings</c> <c>{resourceId, start, end, attendees, title}</c>; catering and forUserId belong to later nodes.</summary>
    public static object CreateBody(Guid resourceId, string start, string end, int attendees = 4, string title = "Quarterly planning") =>
        new { resourceId, start, end, attendees, title };

    /// <summary>
    /// F5's <c>POST /api/bookings</c> <c>{resourceId, start, end, attendees, title, catering?, forUserId?}</c> (api-contract
    /// C8.6): <c>catering</c> is RES-4's <c>{itemId, headcount, notes}</c>; <c>forUserId</c> is BOOK-10's (Admin only).
    /// </summary>
    public static object CreateBodyWith(
        Guid resourceId, string start, string end, int attendees, string title, object? catering = null, Guid? forUserId = null) =>
        new { resourceId, start, end, attendees, title, catering, forUserId };

    /// <summary>F5's <c>PUT /api/bookings/{id}</c>: the create body minus <c>resourceId</c> and <c>forUserId</c>, <c>catering</c> included.</summary>
    public static object ChangeBodyWith(string start, string end, int attendees, string title, object? catering) =>
        new { start, end, attendees, title, catering };

    /// <summary>RES-4's <c>catering</c> = <c>{itemId, headcount, notes}</c>.</summary>
    public static object Catering(Guid itemId, int headcount, string? notes) => new { itemId, headcount, notes };

    /// <summary><c>PUT /api/bookings/{id}</c>: the create body minus <c>resourceId</c> (and <c>forUserId</c>).</summary>
    public static object ChangeBody(string start, string end, int attendees = 4, string title = "Quarterly planning") =>
        new { start, end, attendees, title };

    /// <summary><c>POST /api/resources/{id}/blocks</c> <c>{start, end, reason, cancelClashes}</c>.</summary>
    public static object BlockBody(string start, string end, string reason = "Refit: new carpet", bool cancelClashes = false) =>
        new { start, end, reason, cancelClashes };

    /// <summary>A room of the class's own, inserted by SQL: its id and name are the test's.</summary>
    public static async Task<TestResource> InsertRoomAsync(
        ApiFactory factory, Guid id, string name, int seats = 6, string[]? features = null, CancellationToken ct = default)
    {
        var room = new TestResourceBuilder().WithId(id).WithName(name).WithSeats(seats).WithFeatures(features ?? ["Screen", "Whiteboard"]).Build();
        await factory.InsertResourceAsync(room, ct);
        return room;
    }

    /// <summary>A user who never signs in (another Member's bookings are inserted for them by SQL).</summary>
    public static async Task<TestUser> InsertMemberAsync(ApiFactory factory, CancellationToken ct)
    {
        var member = factory.NewUser(Domain.Users.Role.Member);
        await factory.InsertUserAsync(member, ct);
        return member;
    }

    /// <summary>Books through the API and asserts the 201; returns the created booking.</summary>
    public static async Task<JsonElement> CreateAsync(HttpClient client, object body, CancellationToken ct, string? idempotencyKey = null)
    {
        var response = await Http.PostAsync(client, "/api/bookings", body, ct, idempotencyKey);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return await Json.ReadAsync(response, ct);
    }

    /// <summary>A 409 BOOK-1's <c>alternatives[]</c> (api-contract C2.5): always present on that 409, maybe empty.</summary>
    public static IReadOnlyList<JsonElement> Alternatives(JsonElement problem) => Json.Array(problem, "alternatives");

    /// <summary>The 409 BOOK-1's <c>conflict</c> slot, as the wire's two instants.</summary>
    public static (string? Start, string? End) Conflict(JsonElement problem)
    {
        var conflict = Json.Property(problem, "conflict");
        return (Json.String(conflict, "start"), Json.String(conflict, "end"));
    }
}
