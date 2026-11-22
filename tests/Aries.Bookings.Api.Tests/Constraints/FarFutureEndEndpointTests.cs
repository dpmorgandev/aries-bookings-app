using System.Diagnostics;
using System.Net;
using System.Text.Json;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Constraints;

/// <summary>
/// Finding F5/2 over HTTP (BOOK-3, RES-3; api-contract C8.4, C8.6): a year-9999 end is answered promptly. A booking
/// is one 422 listing CON-1 and CON-4 with nothing written; an availability search is 200 with an empty array, never a
/// 500. The rooms take data-model C10's type defaults (4 h, 60 days, Mon–Fri 08:00–19:00), inserted by SQL, and hold
/// no bookings, so every room is free and reaches the CON-4 check (the seed's rooms all hold future bookings, which
/// the search's free test drops before any rule runs). Each timed test warms the route up first, then times the one
/// request it asserts on.
/// </summary>
public sealed class FarFutureEndEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const int Class = 70;
    private const string Year9999 = "9999-12-30T00:00:00Z";
    private const string WednesdayMorning = "2026-11-25T09:00:00Z";

    private static readonly TimeSpan Limit = TimeSpan.FromSeconds(2);

    /// <summary>Data-model C10's six rooms, by name and seats.</summary>
    private static readonly (string Name, int Seats)[] Rooms =
        [("Test Board Room", 12), ("Test Thames", 8), ("Test Kew", 6), ("Test Hampstead", 4), ("Test Pod 1", 2), ("Test Pod 2", 2)];

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Guid Id(int n) => BookingApi.Id(Class, n);

    private static async Task<(HttpResponseMessage Response, TimeSpan Elapsed)> TimedAsync(Func<Task<HttpResponseMessage>> send)
    {
        var watch = Stopwatch.StartNew();
        var response = await send();
        watch.Stop();
        return (response, watch.Elapsed);
    }

    /// <summary>F5-2.4: Wed 25/11/2026 09:00 to 30/12/9999 00:00 on a room is 422 CON-1 and CON-4, nothing written, in under 2 s.</summary>
    [Fact]
    [Trait("Rule", "BOOK-3")]
    [Trait("Rule", "CON-1")]
    [Trait("Rule", "CON-4")]
    [Trait("Rule", "AUDIT-1")]
    [Trait("Finding", "F5/2")]
    public async Task F5_2_4_A_booking_ending_in_year_9999_is_one_422_listing_CON_1_and_CON_4_with_nothing_written_in_under_2_s()
    {
        var member = await factory.SharedMemberAsync();
        await ConstraintRows.InsertSeedTypeDefaultsAsync(factory, Ct);
        var room = await BookingApi.InsertRoomAsync(factory, Id(1), "Test Aspen 70", 6, null, Ct);
        var warmUp = await Http.PostAsync(
            member.Client, "/api/bookings", BookingApi.CreateBody(room.Id, "2026-11-25T16:00:00Z", "2026-11-25T21:00:00Z", 4, "Warm-up"), Ct);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, warmUp.StatusCode);
        var entriesBefore = await AuditRows.CountAsync(factory, Ct);

        var (response, elapsed) = await TimedAsync(() => Http.PostAsync(
            member.Client, "/api/bookings", BookingApi.CreateBody(room.Id, WednesdayMorning, Year9999, 4, "Year planning"), Ct));

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.UnprocessableEntity, "CON-1", Ct);
        Problem.AssertWords(problem, SignedWords.BookingTooLongTitle, SignedWords.RulesFailed(2));
        Assert.Equal(["CON-1", "CON-4"], Problem.ViolationRuleIds(problem));
        Assert.Equal(0, await BookingRows.CountOnResourceAsync(factory, room.Id, Ct));
        Assert.Equal(entriesBefore, await AuditRows.CountAsync(factory, Ct));
        Assert.True(
            elapsed < Limit,
            $"POST /api/bookings with a year-9999 end took {elapsed.TotalMilliseconds:F0} ms; it must answer in under {Limit.TotalMilliseconds:F0} ms.");
    }

    /// <summary>F5-2.5: a Room search from Wed 25/11/2026 09:00 to 30/12/9999 00:00 is 200 with no result, in under 2 s.</summary>
    [Fact]
    [Trait("Rule", "RES-3")]
    [Trait("Rule", "CON-4")]
    [Trait("Finding", "F5/2")]
    public async Task F5_2_5_A_Room_search_ending_in_year_9999_is_200_with_an_empty_array_in_under_2_s()
    {
        var member = await factory.SharedMemberAsync();
        await ConstraintRows.InsertSeedTypeDefaultsAsync(factory, Ct);
        for (var n = 0; n < Rooms.Length; n++)
        {
            await BookingApi.InsertRoomAsync(factory, Id(10 + n), Rooms[n].Name, Rooms[n].Seats, null, Ct);
        }

        var warmUp = await member.Client.GetAsync("/api/availability?type=Room&start=2026-11-25T10:00:00Z&end=2026-11-25T11:00:00Z", Ct);
        Assert.Equal(HttpStatusCode.OK, warmUp.StatusCode);
        // The class shares one database (IClassFixture<ApiFactory>), so F5_2_4's room may be listed too: find this
        // test's own six rooms by id, never by a total count (F8/1).
        var warmUpBody = await Json.ReadAsync(warmUp, Ct);
        Assert.Equal(JsonValueKind.Array, warmUpBody.ValueKind);
        var warmUpIds = warmUpBody.EnumerateArray()
            .Select(result => Json.Property(Json.Property(result, "resource"), "id").GetGuid())
            .ToList();
        for (var n = 0; n < Rooms.Length; n++)
        {
            Assert.Contains(Id(10 + n), warmUpIds);
        }

        var (response, elapsed) = await TimedAsync(() =>
            member.Client.GetAsync($"/api/availability?type=Room&start={WednesdayMorning}&end={Year9999}", Ct));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await Json.ReadAsync(response, Ct);
        Assert.Equal(JsonValueKind.Array, body.ValueKind);
        Assert.Equal(0, body.GetArrayLength());
        Assert.True(
            elapsed < Limit,
            $"GET /api/availability with a year-9999 end over {Rooms.Length} rooms took {elapsed.TotalMilliseconds:F0} ms; it must answer in under {Limit.TotalMilliseconds:F0} ms.");
    }
}
