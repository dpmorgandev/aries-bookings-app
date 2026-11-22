using System.Net;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;
using Aries.Bookings.Domain.Users;

namespace Aries.Bookings.Api.Tests.Idempotency;

/// <summary>
/// Bug 3, finding 8 (API-5; api-contract C11.7, architecture C16.3) on <c>POST /api/bookings</c>: a first request that
/// fails with a 500, or that the client cancels, stores nothing, so its <c>Idempotency-Key</c> row is deleted and the
/// same key sent again is checked afresh. The write fails for real, as testing C6's T1a: the test holds Sam's
/// <c>users</c> row with <c>FOR NO KEY UPDATE</c> (it blocks the create's CON-8 <c>FOR UPDATE</c>, architecture C7),
/// waits until the create is a lock waiter, then ends that backend (<c>pg_terminate_backend</c>) or cancels the
/// client's request. Each create books a 6-seat room on Fri 27/11/2026 11:00–12:30 London (GMT) for 4, "Vendor demo".
/// </summary>
public sealed class BookingWriteFailureIdempotencyTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const int Class = 99;

    private const string InProgressType = "/problems/idempotency-key-in-progress";

    private static readonly DateTimeOffset SlotStart = new(2026, 11, 27, 11, 0, 0, TimeSpan.Zero);

    private static readonly DateTimeOffset SlotEnd = new(2026, 11, 27, 12, 30, 0, TimeSpan.Zero);

    private static readonly DateTimeOffset DayStart = new(2026, 11, 27, 0, 0, 0, TimeSpan.Zero);

    private static readonly DateTimeOffset DayEnd = new(2026, 11, 28, 0, 0, 0, TimeSpan.Zero);

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    /// <summary>Sam Okafor (Member), his own user per test, so no test's held row touches another's.</summary>
    private Task<SignedInUser> SamAsync() => factory.SignInAs(factory.NewUser(Role.Member) with { Name = "Sam Okafor" });

    private Task<TestResource> RoomAsync(int n, string name) => BookingApi.InsertRoomAsync(factory, BookingApi.Id(Class, n), name, 6, null, Ct);

    private static object VendorDemo(Guid roomId) =>
        BookingApi.CreateBody(roomId, "2026-11-27T11:00:00Z", "2026-11-27T12:30:00Z", 4, "Vendor demo");

    private static Task<HttpResponseMessage> CreateAsync(SignedInUser sam, object body, string key, CancellationToken ct) =>
        Http.PostAsync(sam.Client, "/api/bookings", body, ct, key);

    /// <summary>
    /// A 201 create, status first with the body in the message (so a 409 shows whether the key is still in progress),
    /// then the <c>Location</c> of the new booking and no <c>Idempotent-Replayed</c>: the retry ran the write. Returns its id.
    /// </summary>
    private static async Task<Guid> AssertFreshCreatedAsync(HttpResponseMessage response)
    {
        var text = await response.Content.ReadAsStringAsync(Ct);
        Assert.True(response.StatusCode == HttpStatusCode.Created, $"Expected 201, got {(int)response.StatusCode}: {text}");
        Assert.DoesNotContain(InProgressType, text, StringComparison.Ordinal);
        var id = Json.Property(await Json.ReadAsync(response, Ct), "id").GetGuid();
        Assert.Equal($"/api/bookings/{id}", Http.LocationPath(response));
        Assert.False(Http.IsReplay(response), "The retry ran the write; it is not a replay (api-contract C11.7).");
        return id;
    }

    /// <summary>Exactly one booking row on the room, active over the slot, and it is <paramref name="bookingId"/>, read back in full.</summary>
    private async Task AssertTheOneVendorDemoAsync(SignedInUser sam, TestResource room, Guid bookingId)
    {
        Assert.Equal(1, await BookingRows.CountOnResourceAsync(factory, room.Id, Ct));
        Assert.Equal(1, await BookingRows.CountActiveAsync(factory, room.Id, SlotStart, SlotEnd, Ct));
        await BookingReadBack.AssertBookingAsync(sam.Client, BookingReadBack.Active(
            bookingId, room, "2026-11-27T11:00:00Z", "2026-11-27T12:30:00Z", 4, "Vendor demo", Person.Of(sam)), Ct);
    }

    [Fact]
    [Trait("Rule", "API-5")]
    public async Task Bug3_8_1_a_create_whose_backend_is_ended_is_500_frees_its_key_and_the_retry_with_the_same_key_books_once()
    {
        var sam = await SamAsync();
        var room = await RoomAsync(1, "Larkspur");
        const string key = "bug3-99-b1";

        var first = await LockWaits.SendWhileItsBackendIsEndedAsync(
            factory, sam.User.Id, () => CreateAsync(sam, VendorDemo(room.Id), key, Ct), Ct);

        await Problem.AssertGenericServerErrorAsync(first, Ct);
        Assert.Empty(await IdempotencyRows.StatusCodesAsync(factory, sam.User.Id, key, Ct));
        Assert.Equal(0, await BookingRows.CountOnResourceAsync(factory, room.Id, Ct));
        Assert.Equal(0, await BookingRows.CountActiveAsync(factory, room.Id, DayStart, DayEnd, Ct));
        Assert.Empty(await AuditRows.OnResourceAsync(factory, room.Id, "booking.created", Ct));

        var second = await CreateAsync(sam, VendorDemo(room.Id), key, Ct);

        var bookingId = await AssertFreshCreatedAsync(second);
        await AssertTheOneVendorDemoAsync(sam, room, bookingId);
        var entry = Assert.Single(await AuditRows.OnResourceAsync(factory, room.Id, "booking.created", Ct));
        Assert.Equal(bookingId, entry.EntityId);
        Assert.Equal(sam.User.Id, entry.ActorUserId);
        Assert.Equal([201], await IdempotencyRows.StatusCodesAsync(factory, sam.User.Id, key, Ct));
    }

    [Fact]
    [Trait("Rule", "API-5")]
    public async Task Bug3_8_2_a_create_cancelled_by_the_client_while_it_waits_frees_its_key_and_the_retry_with_the_same_key_books_once()
    {
        var sam = await SamAsync();
        var room = await RoomAsync(2, "Meadowsweet");
        const string key = "bug3-99-b2";

        await LockWaits.CancelWhileItWaitsAsync(
            factory,
            sam.User.Id,
            hangUp => CreateAsync(sam, VendorDemo(room.Id), key, hangUp),
            () => IdempotencyRows.AwaitFreedAsync(factory, sam.User.Id, key, Ct),
            Ct);

        Assert.Equal(0, await BookingRows.CountOnResourceAsync(factory, room.Id, Ct));

        var retry = await CreateAsync(sam, VendorDemo(room.Id), key, Ct);

        var bookingId = await AssertFreshCreatedAsync(retry);
        await AssertTheOneVendorDemoAsync(sam, room, bookingId);
        Assert.Equal([201], await IdempotencyRows.StatusCodesAsync(factory, sam.User.Id, key, Ct));
    }

    [Fact]
    [Trait("Rule", "API-5")]
    [Trait("Rule", "BOOK-1")]
    public async Task Bug3_8_3_a_create_refused_409_BOOK_1_under_the_user_lock_frees_its_key_so_the_same_key_books_13_00_to_14_00()
    {
        var sam = await SamAsync();
        var room = await RoomAsync(3, "Nightshade");
        const string key = "bug3-99-b3";
        var held = new TestBookingBuilder()
            .WithId(BookingApi.Id(Class, 31)).OnResource(room.Id).From(SlotStart, SlotEnd).For(sam.User.Id).Build();
        await BookingRows.InsertAsync(factory, held, Ct);

        var refused = await CreateAsync(
            sam, BookingApi.CreateBody(room.Id, "2026-11-27T11:30:00Z", "2026-11-27T12:30:00Z", 4, "Vendor demo"), key, Ct);

        await Problem.AssertRuleAsync(refused, HttpStatusCode.Conflict, "BOOK-1", Ct);
        Assert.Empty(await IdempotencyRows.StatusCodesAsync(factory, sam.User.Id, key, Ct));
        Assert.Equal(1, await BookingRows.CountOnResourceAsync(factory, room.Id, Ct));

        var afresh = await CreateAsync(
            sam, BookingApi.CreateBody(room.Id, "2026-11-27T13:00:00Z", "2026-11-27T14:00:00Z", 4, "Vendor demo"), key, Ct);

        var bookingId = await AssertFreshCreatedAsync(afresh);
        Assert.Equal(2, await BookingRows.CountOnResourceAsync(factory, room.Id, Ct));
        Assert.Equal(1, await BookingRows.CountActiveAsync(
            factory, room.Id, new DateTimeOffset(2026, 11, 27, 13, 0, 0, TimeSpan.Zero), new DateTimeOffset(2026, 11, 27, 14, 0, 0, TimeSpan.Zero), Ct));
        await BookingReadBack.AssertBookingAsync(sam.Client, BookingReadBack.Active(
            bookingId, room, "2026-11-27T13:00:00Z", "2026-11-27T14:00:00Z", 4, "Vendor demo", Person.Of(sam)), Ct);
        Assert.Equal([201], await IdempotencyRows.StatusCodesAsync(factory, sam.User.Id, key, Ct));
    }
}
