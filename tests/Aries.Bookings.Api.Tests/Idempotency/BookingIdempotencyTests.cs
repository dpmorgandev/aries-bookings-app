using System.Net;
using System.Text.Json;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Idempotency;

/// <summary>
/// API-5 on <c>POST /api/bookings</c> and <c>POST /api/resources/{id}/blocks</c> (api-contract C11.1, C11.10): a repeat
/// with the same key and body returns the first 201 with <c>Idempotent-Replayed: true</c> and the table holds one row
/// and one entry; a different body is 422 key reused; a refused first request stores nothing. Keys are fixed per test.
/// </summary>
public sealed class BookingIdempotencyTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const int Class = 46;
    private const string ReusedType = "/problems/idempotency-key-reused";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Guid Id(int n) => BookingApi.Id(Class, n);

    private static DateTimeOffset Tomorrow(int hour) => new(2026, 11, 25, hour, 0, 0, TimeSpan.Zero);

    private static async Task AssertReplayOfAsync(HttpResponseMessage first, HttpResponseMessage second)
    {
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        Assert.False(Http.IsReplay(first), "The first response is not a replay.");
        Assert.True(Http.IsReplay(second), "The repeat carries Idempotent-Replayed: true (api-contract C11.4).");
        Assert.Equal(Http.LocationPath(first), Http.LocationPath(second));
        Assert.True(
            JsonElement.DeepEquals(await Json.ReadAsync(first, Ct), await Json.ReadAsync(second, Ct)),
            "The repeat returns the first response's body.");
    }

    private static async Task AssertKeyReusedAsync(HttpResponseMessage response)
    {
        var problem = await Problem.AssertAsync(response, HttpStatusCode.UnprocessableEntity, Ct);
        Assert.Equal(ReusedType, Json.String(problem, "type"));
        Assert.Equal("Idempotency key reused", Json.String(problem, "title"));
        Assert.Equal("This Idempotency-Key was already used for a different request. Send a new key.", Json.String(problem, "detail"));
        Assert.Equal("API-5", Json.String(problem, "ruleId"));
    }

    [Fact]
    [Trait("Rule", "API-5")]
    [Trait("Rule", "BOOK-1")]
    public async Task Same_key_and_body_on_POST_bookings_replays_the_first_201_and_writes_one_booking_and_one_entry()
    {
        var member = await factory.SharedMemberAsync();
        var room = await BookingApi.InsertRoomAsync(factory, Id(1), "Acorn", 6, null, Ct);
        var body = BookingApi.CreateBody(room.Id, "2026-11-25T10:00:00Z", "2026-11-25T11:00:00Z");

        var first = await Http.PostAsync(member.Client, "/api/bookings", body, Ct, "f4-booking-replay-1");
        var second = await Http.PostAsync(member.Client, "/api/bookings", body, Ct, "f4-booking-replay-1");

        await AssertReplayOfAsync(first, second);
        Assert.Equal(1, await BookingRows.CountOnResourceAsync(factory, room.Id, Ct));
        var id = Json.Property(await Json.ReadAsync(first, Ct), "id").GetGuid();
        Assert.Single(await AuditRows.ForEntityAsync(factory, id, Ct));
    }

    [Fact]
    [Trait("Rule", "API-5")]
    [Trait("Rule", "BOOK-1")]
    public async Task Same_key_with_a_different_body_on_POST_bookings_is_422_key_reused_and_writes_nothing()
    {
        var member = await factory.SharedMemberAsync();
        var room = await BookingApi.InsertRoomAsync(factory, Id(2), "Bluebell", 6, null, Ct);
        var first = await Http.PostAsync(
            member.Client, "/api/bookings", BookingApi.CreateBody(room.Id, "2026-11-25T10:00:00Z", "2026-11-25T11:00:00Z"), Ct, "f4-booking-reused-2");
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        var before = await AuditRows.CountAsync(factory, Ct);

        var second = await Http.PostAsync(
            member.Client, "/api/bookings", BookingApi.CreateBody(room.Id, "2026-11-25T14:00:00Z", "2026-11-25T15:00:00Z"), Ct, "f4-booking-reused-2");

        await AssertKeyReusedAsync(second);
        Assert.Equal(1, await BookingRows.CountOnResourceAsync(factory, room.Id, Ct));
        Assert.Equal(before, await AuditRows.CountAsync(factory, Ct));
    }

    [Fact]
    [Trait("Rule", "API-5")]
    [Trait("Rule", "BOOK-1")]
    public async Task A_first_booking_refused_409_stores_nothing_so_the_same_key_on_a_free_slot_is_201()
    {
        var member = await factory.SharedMemberAsync();
        var room = await BookingApi.InsertRoomAsync(factory, Id(3), "Clover", 6, null, Ct);
        var other = await BookingApi.InsertMemberAsync(factory, Ct);
        await BookingRows.InsertAsync(
            factory, new Builders.TestBookingBuilder().WithId(Id(3)).OnResource(room.Id).From(Tomorrow(10), Tomorrow(11)).For(other.Id).Build(), Ct);
        var refused = await Http.PostAsync(
            member.Client, "/api/bookings", BookingApi.CreateBody(room.Id, "2026-11-25T10:00:00Z", "2026-11-25T11:00:00Z"), Ct, "f4-booking-refused-3");
        await Problem.AssertRuleAsync(refused, HttpStatusCode.Conflict, "BOOK-1", Ct);

        var corrected = await Http.PostAsync(
            member.Client, "/api/bookings", BookingApi.CreateBody(room.Id, "2026-11-25T11:00:00Z", "2026-11-25T12:00:00Z"), Ct, "f4-booking-refused-3");

        Assert.Equal(HttpStatusCode.Created, corrected.StatusCode);
        Assert.False(Http.IsReplay(corrected));
        Assert.Equal(2, await BookingRows.CountOnResourceAsync(factory, room.Id, Ct));
    }

    [Fact]
    [Trait("Rule", "API-5")]
    [Trait("Rule", "BOOK-1")]
    public async Task Without_a_key_POST_bookings_still_creates_201()
    {
        var member = await factory.SharedMemberAsync();
        var room = await BookingApi.InsertRoomAsync(factory, Id(4), "Daisy", 6, null, Ct);

        var response = await Http.PostAsync(member.Client, "/api/bookings", BookingApi.CreateBody(room.Id, "2026-11-25T10:00:00Z", "2026-11-25T11:00:00Z"), Ct);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.False(Http.IsReplay(response));
        Assert.Equal(1, await BookingRows.CountOnResourceAsync(factory, room.Id, Ct));
    }

    [Fact]
    [Trait("Rule", "API-5")]
    [Trait("Rule", "BOOK-1")]
    public async Task A_malformed_key_on_POST_bookings_is_400_naming_the_header_and_writes_nothing()
    {
        var member = await factory.SharedMemberAsync();
        var room = await BookingApi.InsertRoomAsync(factory, Id(5), "Eyebright", 6, null, Ct);

        var response = await Http.PostAsync(
            member.Client, "/api/bookings", BookingApi.CreateBody(room.Id, "2026-11-25T10:00:00Z", "2026-11-25T11:00:00Z"), Ct, "not a key!");

        var errors = await Problem.AssertValidationAsync(response, Ct);
        Problem.AssertKeys(errors, Http.IdempotencyKey);
        Assert.Equal(0, await BookingRows.CountOnResourceAsync(factory, room.Id, Ct));
    }

    [Fact]
    [Trait("Rule", "API-5")]
    [Trait("Rule", "RES-5")]
    public async Task Same_key_and_body_on_POST_blocks_replays_the_first_201_and_writes_one_block_and_one_entry()
    {
        var admin = await factory.SharedAdminAsync();
        var room = await BookingApi.InsertRoomAsync(factory, Id(6), "Foxglove", 6, null, Ct);
        var body = BookingApi.BlockBody("2026-11-26T08:00:00Z", "2026-11-26T18:00:00Z");

        var first = await Http.PostAsync(admin.Client, $"/api/resources/{room.Id}/blocks", body, Ct, "f4-block-replay-6");
        var second = await Http.PostAsync(admin.Client, $"/api/resources/{room.Id}/blocks", body, Ct, "f4-block-replay-6");

        await AssertReplayOfAsync(first, second);
        Assert.Equal(1, await BookingRows.CountOnResourceAsync(factory, room.Id, Ct));
        var blockId = Json.Property(Json.Property(await Json.ReadAsync(first, Ct), "block"), "id").GetGuid();
        Assert.Single(await AuditRows.ForEntityAsync(factory, blockId, Ct));
    }

    [Fact]
    [Trait("Rule", "API-5")]
    [Trait("Rule", "RES-5")]
    public async Task Same_key_with_a_different_body_on_POST_blocks_is_422_key_reused_and_writes_nothing()
    {
        var admin = await factory.SharedAdminAsync();
        var room = await BookingApi.InsertRoomAsync(factory, Id(7), "Gentian", 6, null, Ct);
        var first = await Http.PostAsync(
            admin.Client, $"/api/resources/{room.Id}/blocks", BookingApi.BlockBody("2026-11-26T08:00:00Z", "2026-11-26T12:00:00Z"), Ct, "f4-block-reused-7");
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        var before = await AuditRows.CountAsync(factory, Ct);

        var second = await Http.PostAsync(
            admin.Client, $"/api/resources/{room.Id}/blocks", BookingApi.BlockBody("2026-11-26T13:00:00Z", "2026-11-26T18:00:00Z"), Ct, "f4-block-reused-7");

        await AssertKeyReusedAsync(second);
        Assert.Equal(1, await BookingRows.CountOnResourceAsync(factory, room.Id, Ct));
        Assert.Equal(before, await AuditRows.CountAsync(factory, Ct));
    }

    [Fact]
    [Trait("Rule", "API-5")]
    [Trait("Rule", "RES-5")]
    public async Task The_booking_key_sent_again_on_the_blocks_route_is_422_key_reused()
    {
        var admin = await factory.SharedAdminAsync();
        var room = await BookingApi.InsertRoomAsync(factory, Id(8), "Heather", 6, null, Ct);
        var booked = await Http.PostAsync(
            admin.Client, "/api/bookings", BookingApi.CreateBody(room.Id, "2026-11-25T10:00:00Z", "2026-11-25T11:00:00Z"), Ct, "f4-cross-route-8");
        Assert.Equal(HttpStatusCode.Created, booked.StatusCode);

        var blocked = await Http.PostAsync(
            admin.Client, $"/api/resources/{room.Id}/blocks", BookingApi.BlockBody("2026-11-26T08:00:00Z", "2026-11-26T18:00:00Z"), Ct, "f4-cross-route-8");

        await AssertKeyReusedAsync(blocked);
        Assert.Equal(0, await BookingRows.CountActiveAsync(factory, room.Id, Tomorrow(0).AddDays(1), Tomorrow(23).AddDays(1), Ct, "Block"));
    }
}
