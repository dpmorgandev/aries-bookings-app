using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net;
using Aries.Bookings.Api.Assistant;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;
using Aries.Bookings.Domain.Users;
using Npgsql;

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

    private static readonly TimeSpan Limit = TimeSpan.FromSeconds(10);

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

    /// <summary>Holds the owner's row in an open transaction: the booking write's <c>FOR UPDATE</c> waits on it.</summary>
    private static async Task HoldUserRowAsync(NpgsqlConnection holder, NpgsqlTransaction transaction, Guid userId)
    {
        await using var command = new NpgsqlCommand("SELECT 1 FROM users WHERE id = @id FOR NO KEY UPDATE", holder, transaction);
        command.Parameters.AddWithValue("id", userId);
        Assert.Equal(1, await command.ExecuteScalarAsync(Ct));
    }

    private async Task<IReadOnlyList<int>> LockWaiterPidsAsync(NpgsqlConnection probe)
    {
        await using var command = new NpgsqlCommand(
            "SELECT pid FROM pg_stat_activity WHERE datname = current_database() AND wait_event_type = 'Lock'", probe);
        var pids = new List<int>();
        await using var reader = await command.ExecuteReaderAsync(Ct);
        while (await reader.ReadAsync(Ct))
        {
            pids.Add(reader.GetInt32(0));
        }

        return pids;
    }

    /// <summary>
    /// Sam's confirmation with <paramref name="key"/>, while the test holds his row: once it waits on the lock, the test
    /// ends its backend (waiting at most 5 s for it to go), then commits the hold. Returns the confirmation's answer.
    /// </summary>
    private async Task<HttpResponseMessage> ConfirmWhileItsBackendIsEndedAsync(SignedInUser sam, Guid proposalId, string key)
    {
        await using var holder = await factory.OpenDatabaseAsync(Ct);
        await using var transaction = await holder.BeginTransactionAsync(Ct);
        await HoldUserRowAsync(holder, transaction, sam.User.Id);

        var confirmation = AssistantApi.ConfirmAsync(sam.Client, proposalId, Ct, key);
        await LockWaits.AssertApiWaitsOnALockAsync(factory, confirmation, Ct);
        await using (var probe = await factory.OpenDatabaseAsync(Ct))
        {
            var waiter = Assert.Single(await LockWaiterPidsAsync(probe));
            await using var terminate = new NpgsqlCommand("SELECT pg_terminate_backend(@pid, 5000)", probe);
            terminate.Parameters.AddWithValue("pid", waiter);
            Assert.True((bool)(await terminate.ExecuteScalarAsync(Ct))!, "The confirmation's waiting backend ended within 5 s.");
        }

        await transaction.CommitAsync(Ct);
        return await confirmation;
    }

    /// <summary>The 500 C2.7 gives any unexpected failure: generic, a traceId, no ruleId, nothing of the exception.</summary>
    private static async Task AssertGeneric500Async(HttpResponseMessage response)
    {
        var problem = await Problem.AssertAsync(response, HttpStatusCode.InternalServerError, Ct);
        Assert.False(Json.Has(problem, "ruleId"), $"An unexpected failure carries no ruleId (api-contract C2.7): {problem}.");
        Assert.DoesNotContain("Npgsql", problem.GetRawText(), StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("57P01", problem.GetRawText(), StringComparison.Ordinal);
    }

    /// <summary>Polls (at most 10 s) until no session on the class's database waits on a lock.</summary>
    private async Task AwaitNoLockWaiterAsync(string because)
    {
        await using var probe = await factory.OpenDatabaseAsync(Ct);
        var clock = Stopwatch.StartNew();
        while (clock.Elapsed < Limit)
        {
            if ((await LockWaiterPidsAsync(probe)).Count == 0)
            {
                return;
            }

            await Task.Delay(50, Ct);
        }

        Assert.Fail(because);
    }

    /// <summary>The <c>idempotency_keys</c> rows for Sam's key: (status_code) each, null while in progress (data-model C12).</summary>
    private async Task<IReadOnlyList<int?>> KeyRowsAsync(Guid userId, string key)
    {
        await factory.AssertTableExistsAsync("idempotency_keys", Ct);
        await using var connection = await factory.OpenDatabaseAsync(Ct);
        await using var command = new NpgsqlCommand(
            "SELECT status_code FROM idempotency_keys WHERE user_id = @user AND key = @key", connection);
        command.Parameters.AddWithValue("user", userId);
        command.Parameters.AddWithValue("key", key);
        var rows = new List<int?>();
        await using var reader = await command.ExecuteReaderAsync(Ct);
        while (await reader.ReadAsync(Ct))
        {
            rows.Add(reader.IsDBNull(0) ? null : reader.GetInt32(0));
        }

        return rows;
    }

    /// <summary>Polls (at most 10 s) until the failed first request's key is free again (api-contract C11.7: its row deleted).</summary>
    private async Task AwaitKeyFreedAsync(Guid userId, string key)
    {
        var clock = Stopwatch.StartNew();
        while (clock.Elapsed < Limit)
        {
            if ((await KeyRowsAsync(userId, key)).Count == 0)
            {
                return;
            }

            await Task.Delay(50, Ct);
        }

        Assert.Fail($"The cancelled confirmation's key {key} was never freed within 10 s (api-contract C11.7).");
    }

    /// <summary>The <c>booking.created</c> entries on the room (AUDIT-1), oldest first.</summary>
    private async Task<IReadOnlyList<AuditRow>> CreatedEntriesOnAsync(Guid roomId)
    {
        await factory.AssertTableExistsAsync("audit_entries", Ct);
        await using var connection = await factory.OpenDatabaseAsync(Ct);
        await using var command = new NpgsqlCommand(
            $"SELECT {AuditRows.Columns} FROM audit_entries WHERE resource_id = @resource AND action = 'booking.created' ORDER BY id",
            connection);
        command.Parameters.AddWithValue("resource", roomId);
        return await AuditRows.ReadAsync(command, Ct);
    }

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
        await using (var holder = await factory.OpenDatabaseAsync(Ct))
        {
            await using var transaction = await holder.BeginTransactionAsync(Ct);
            await HoldUserRowAsync(holder, transaction, sam.User.Id);
            using var hangUp = CancellationTokenSource.CreateLinkedTokenSource(Ct);

            var confirmation = AssistantApi.ConfirmAsync(sam.Client, proposed.Proposal.Id, hangUp.Token, key);
            await LockWaits.AssertApiWaitsOnALockAsync(factory, confirmation, Ct);
            await hangUp.CancelAsync();

            await Assert.ThrowsAnyAsync<OperationCanceledException>(() => confirmation);
            await AwaitNoLockWaiterAsync("The cancelled confirmation still waits on Sam's row after 10 s: its CancellationToken never reached the write.");
            await AwaitKeyFreedAsync(sam.User.Id, key);
            await transaction.CommitAsync(Ct);
        }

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
