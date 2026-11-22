using System.Collections.Concurrent;
using System.Net;
using Aries.Bookings.Api.Assistant;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;
using Aries.Bookings.Domain.Users;

namespace Aries.Bookings.Api.Tests.Assistant;

/// <summary>
/// Bug 3, finding 6 (AGENT-3; assistant C5.4, C5.6, api-contract C11.7): a confirmation whose booking write throws (a
/// 500, or the client hangs up so the request is cancelled) wrote nothing, so the proposal stays open and a retry runs
/// the write again. The claim was a one-way flag, so every later confirmation or dismissal answered 409 AGENT-3, "no
/// longer open", although nothing was written. The write fails for real, as testing C6's T1a: the test holds Sam's
/// <c>users</c> row with <c>FOR NO KEY UPDATE</c> (it blocks the booking write's <c>FOR UPDATE</c>, architecture C7),
/// waits until the confirmation is a lock waiter, then ends that waiting backend (<c>pg_terminate_backend</c>) or
/// cancels the client's request, and lets the row go. Each proposal books a 6-seat room on Fri 27/11/2026
/// 11:00–12:30 London (GMT) for 4, titled "Vendor demo".
/// </summary>
public sealed class AssistantConfirmationWriteFailureTests(AssistantApiFactory factory) : IClassFixture<AssistantApiFactory>
{
    private const int Class = 98;

    private static readonly DateTimeOffset SlotStart = new(2026, 11, 27, 11, 0, 0, TimeSpan.Zero);

    private static readonly DateTimeOffset SlotEnd = new(2026, 11, 27, 12, 30, 0, TimeSpan.Zero);

    private static readonly ConcurrentDictionary<AssistantApiFactory, Lazy<Task<SignedInUser>>> Sams = new();

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private sealed record Proposed(Guid ConversationId, WireProposal Proposal, TestResource Room, string Text);

    /// <summary>Sam Okafor (Member), signed in once per class through the real sessions route.</summary>
    private Task<SignedInUser> SamAsync() =>
        Sams.GetOrAdd(factory, app => new Lazy<Task<SignedInUser>>(() => app.SignInAs(app.NewUser(Role.Member) with { Name = "Sam Okafor" }))).Value;

    private async Task<Proposed> ProposeAsync(SignedInUser sam, int n, string name)
    {
        var room = await BookingApi.InsertRoomAsync(factory, BookingApi.Id(Class, n), name, 6, null, Ct);
        factory.Model.Script(
            Turn.Call($"resp_98_{n}_1", $"call_98_{n}_1", "propose_booking", new
            {
                resource = room.Id,
                startLocal = "2026-11-27T11:00",
                endLocal = "2026-11-27T12:30",
                attendees = 4,
                title = "Vendor demo",
                catering = (object?)null,
            }),
            Turn.Text($"resp_98_{n}_2", "Press Confirm to book it."));
        var text = $"{name} Friday 11:00 to 12:30 for 4, Vendor demo";
        var conversationId = await AssistantApi.StartAsync(sam.Client, Ct);
        var turn = await AssistantApi.TurnAsync(sam.Client, conversationId, text, Ct);
        return new Proposed(conversationId, Assert.Single(turn.Proposals), room, text);
    }

    /// <summary>
    /// Sam's confirmation with <paramref name="key"/>, while the test holds his row: once it waits on the lock, the test
    /// ends its backend (waiting at most 5 s for it to go), then commits the hold. Returns the confirmation's answer.
    /// </summary>
    private Task<HttpResponseMessage> ConfirmWhileItsBackendIsEndedAsync(SignedInUser sam, Guid proposalId, string key) =>
        LockWaits.SendWhileItsBackendIsEndedAsync(factory, sam.User.Id, () => AssistantApi.ConfirmAsync(sam.Client, proposalId, Ct, key), Ct);

    /// <summary>The 500 C2.7 gives any unexpected failure: generic, a traceId, no ruleId, nothing of the exception.</summary>
    private static Task AssertGeneric500Async(HttpResponseMessage response) => Problem.AssertGenericServerErrorAsync(response, Ct);

    /// <summary>The <c>idempotency_keys</c> rows for Sam's key: (status_code) each, null while in progress (data-model C12).</summary>
    private Task<IReadOnlyList<int?>> KeyRowsAsync(Guid userId, string key) => IdempotencyRows.StatusCodesAsync(factory, userId, key, Ct);

    /// <summary>The <c>booking.created</c> entries on the room (AUDIT-1), oldest first.</summary>
    private Task<IReadOnlyList<AuditRow>> CreatedEntriesOnAsync(Guid roomId) => AuditRows.OnResourceAsync(factory, roomId, "booking.created", Ct);

    /// <summary>Status first, with the body in the message, so a 409 shows whether it is AGENT-3 or the key still in progress (C11).</summary>
    private static async Task AssertOkAsync(HttpResponseMessage response)
    {
        var text = await response.Content.ReadAsStringAsync(Ct);
        Assert.True(response.StatusCode == HttpStatusCode.OK, $"Expected 200, got {(int)response.StatusCode}: {text}");
    }

    /// <summary>A 200 confirmation: <c>proposal.status</c> Confirmed; returns the booking's id.</summary>
    private static async Task<Guid> AssertConfirmedAsync(HttpResponseMessage response)
    {
        await AssertOkAsync(response);
        var body = await Json.ReadAsync(response, Ct);
        Assert.Equal("Confirmed", Json.String(Json.Property(body, "proposal"), "status"));
        return Json.Property(Json.Property(body, "booking"), "id").GetGuid();
    }

    /// <summary>Exactly one booking row on the room, the slot's, and it is <paramref name="bookingId"/>, read back in full.</summary>
    private async Task AssertTheOneBookingAsync(SignedInUser sam, TestResource room, Guid bookingId)
    {
        Assert.Equal(1, await BookingRows.CountOnResourceAsync(factory, room.Id, Ct));
        Assert.Equal(1, await BookingRows.CountActiveAsync(factory, room.Id, SlotStart, SlotEnd, Ct));
        Assert.Equal([bookingId], await AssistantRows.ActiveBookingIdsAsync(factory, room.Id, Ct));
        await BookingReadBack.AssertBookingAsync(sam.Client, BookingReadBack.Active(
            bookingId, room, "2026-11-27T11:00:00Z", "2026-11-27T12:30:00Z", 4, "Vendor demo", Person.Of(sam.User)), Ct);
    }

    [Fact]
    [Trait("Rule", "AGENT-3")]
    public async Task Bug3_6_1_a_confirmation_whose_write_is_ended_is_500_and_the_retry_with_the_same_key_books_once()
    {
        var sam = await SamAsync();
        var proposed = await ProposeAsync(sam, 1, "Wisteria");

        var first = await ConfirmWhileItsBackendIsEndedAsync(sam, proposed.Proposal.Id, "fail-98-k1");

        await AssertGeneric500Async(first);
        Assert.Equal(0, await BookingRows.CountOnResourceAsync(factory, proposed.Room.Id, Ct));
        Assert.Empty(await CreatedEntriesOnAsync(proposed.Room.Id));

        var second = await AssistantApi.ConfirmAsync(sam.Client, proposed.Proposal.Id, Ct, "fail-98-k1");

        var bookingId = await AssertConfirmedAsync(second);
        Assert.False(Http.IsReplay(second), "The retry ran the write; it is not a replay (api-contract C11.7).");
        await AssertTheOneBookingAsync(sam, proposed.Room, bookingId);
        var entry = Assert.Single(await CreatedEntriesOnAsync(proposed.Room.Id));
        Assert.Equal(bookingId, entry.EntityId);
        Assert.Equal("Assistant", entry.Channel);
        Assert.Equal(sam.User.Id, entry.ActorUserId);
        var origin = Assert.Single(await AssistantRows.MessagesOfAsync(factory, sam.User.Id, Ct),
            message => message.ConversationId == proposed.ConversationId && message.Text == proposed.Text);
        Assert.Equal([origin.Id], await AssistantRows.MessageIdsOfEntriesAsync(factory, bookingId, "booking.created", Ct));
    }

    [Fact]
    [Trait("Rule", "AGENT-3")]
    public async Task Bug3_6_2_a_confirmation_cancelled_by_the_client_while_it_waits_leaves_the_retry_with_the_same_key_to_book_once()
    {
        var sam = await SamAsync();
        var proposed = await ProposeAsync(sam, 2, "Xanthe");
        const string key = "cancel-98-k2";
        await LockWaits.CancelWhileItWaitsAsync(
            factory,
            sam.User.Id,
            hangUp => AssistantApi.ConfirmAsync(sam.Client, proposed.Proposal.Id, hangUp, key),
            () => IdempotencyRows.AwaitFreedAsync(factory, sam.User.Id, key, Ct),
            Ct);

        Assert.Equal(0, await BookingRows.CountOnResourceAsync(factory, proposed.Room.Id, Ct));

        var retry = await AssistantApi.ConfirmAsync(sam.Client, proposed.Proposal.Id, Ct, key);

        var bookingId = await AssertConfirmedAsync(retry);
        await AssertTheOneBookingAsync(sam, proposed.Room, bookingId);
        Assert.Equal([200], await KeyRowsAsync(sam.User.Id, key));
    }

    [Fact]
    [Trait("Rule", "AGENT-3")]
    public async Task Bug3_6_3_after_a_500_confirmation_a_dismissal_is_200_Rejected_and_a_later_confirmation_is_409_AGENT_3()
    {
        var sam = await SamAsync();
        var proposed = await ProposeAsync(sam, 3, "Yarrow");
        await AssertGeneric500Async(await ConfirmWhileItsBackendIsEndedAsync(sam, proposed.Proposal.Id, "fail-98-k3"));

        var dismissal = await AssistantApi.RejectAsync(sam.Client, proposed.Proposal.Id, Ct);

        await AssertOkAsync(dismissal);
        Assert.Equal("Rejected", Json.String(Json.Property(await Json.ReadAsync(dismissal, Ct), "proposal"), "status"));
        Assert.Equal(0, await BookingRows.CountOnResourceAsync(factory, proposed.Room.Id, Ct));

        var confirmation = await AssistantApi.ConfirmAsync(sam.Client, proposed.Proposal.Id, Ct, "fail-98-k4");

        var problem = await Problem.AssertRuleAsync(confirmation, HttpStatusCode.Conflict, "AGENT-3", Ct);
        Assert.StartsWith(AssistantApi.NoLongerOpen, Json.String(problem, "detail"), StringComparison.Ordinal);
        Assert.Equal(0, await BookingRows.CountOnResourceAsync(factory, proposed.Room.Id, Ct));
    }

    [Fact]
    [Trait("Rule", "AGENT-3")]
    public async Task Bug3_6_4_after_a_500_confirmation_a_new_key_books_once_and_the_next_turn_hears_only_confirmed()
    {
        var sam = await SamAsync();
        var proposed = await ProposeAsync(sam, 4, "Zelkova");
        await AssertGeneric500Async(await ConfirmWhileItsBackendIsEndedAsync(sam, proposed.Proposal.Id, "fail-98-k5"));

        var retry = await AssistantApi.ConfirmAsync(sam.Client, proposed.Proposal.Id, Ct, "fail-98-k6");

        var bookingId = await AssertConfirmedAsync(retry);
        await AssertTheOneBookingAsync(sam, proposed.Room, bookingId);

        factory.Model.Script(Turn.Text("resp_98_4_3", "It is booked."));
        await AssistantApi.TurnAsync(sam.Client, proposed.ConversationId, "Is it booked now?", Ct);

        var request = Assert.Single(factory.Model.Requests);
        var notes = request.Input.OfType<DeveloperNote>().Select(note => note.Text).ToList();
        var confirmed = Assert.Single(notes, note => note.Contains(proposed.Proposal.Id.ToString(), StringComparison.OrdinalIgnoreCase));
        Assert.Contains("confirmed", confirmed, StringComparison.OrdinalIgnoreCase);
        Assert.Contains(bookingId.ToString(), confirmed, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(notes, note => note.Contains("failed", StringComparison.OrdinalIgnoreCase));
    }
}
