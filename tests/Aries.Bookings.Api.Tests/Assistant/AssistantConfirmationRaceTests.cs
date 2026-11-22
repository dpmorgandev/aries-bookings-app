using System.Diagnostics;
using System.Net;
using Aries.Bookings.Api.Assistant;
using Aries.Bookings.Api.Tests.Support;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace Aries.Bookings.Api.Tests.Assistant;

/// <summary>
/// Bug 3, item 6 (AGENT-3; assistant C5.4, C5.5, C9): one proposal is confirmed at most once. The confirmation checked
/// <c>Pending</c>, wrote, then set the status, so two confirmations at once both ran the write, and the loser's BOOK-1
/// turned the winner's Confirmed proposal into Failed; a dismissal arriving while a confirmation was writing still
/// answered 200. Deterministic, as testing C6's T1a: the test holds the owner's <c>users</c> row with
/// <c>FOR NO KEY UPDATE</c> (it blocks the booking write's <c>FOR UPDATE</c>, architecture C7, but not the idempotency
/// row's foreign-key check), so a confirmation that got past the open check waits on that lock until the test commits.
/// </summary>
public sealed class AssistantConfirmationRaceTests(AssistantApiFactory factory) : IClassFixture<AssistantApiFactory>
{
    private const int Class = 94;

    private static readonly TimeSpan Limit = TimeSpan.FromSeconds(10);

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private async Task<(WireProposal Proposal, Guid RoomId)> ProposeAsync(SignedInUser member, int n, string name)
    {
        var room = await BookingApi.InsertRoomAsync(factory, BookingApi.Id(Class, n), name, 6, null, Ct);
        factory.Model.Script(
            Turn.Call($"resp_94_{n}_1", $"call_94_{n}_1", "propose_booking", new
            {
                resourceId = room.Id,
                startLocal = "2026-11-27T11:00",
                endLocal = "2026-11-27T12:30",
                attendees = 4,
                title = "Vendor demo",
                catering = (object?)null,
            }),
            Turn.Text($"resp_94_{n}_2", "Press Confirm to book it."));
        var turn = await AssistantApi.AskAsync(member.Client, $"{name} Friday 11:00 to 12:30 for 4", Ct);
        return (Assert.Single(turn.Proposals), room.Id);
    }

    /// <summary>Holds the owner's row in an open transaction: the booking write's <c>FOR UPDATE</c> waits on it.</summary>
    private static async Task HoldUserRowAsync(NpgsqlConnection holder, NpgsqlTransaction transaction, Guid userId)
    {
        await using var command = new NpgsqlCommand("SELECT 1 FROM users WHERE id = @id FOR NO KEY UPDATE", holder, transaction);
        command.Parameters.AddWithValue("id", userId);
        Assert.Equal(1, await command.ExecuteScalarAsync(Ct));
    }

    private async Task<long> LockWaitersAsync(NpgsqlConnection probe)
    {
        await using var command = new NpgsqlCommand(
            "SELECT count(*) FROM pg_stat_activity WHERE datname = current_database() AND wait_event_type = 'Lock'", probe);
        return (long)(await command.ExecuteScalarAsync(Ct))!;
    }

    /// <summary>
    /// Waits (at most 10 s) until both confirmations wait on the lock, or one has answered while the other waits: either
    /// way, no confirmation still waits to reach the write when the test lets the lock go.
    /// </summary>
    private async Task AwaitBothSettledAsync(Task<HttpResponseMessage> first, Task<HttpResponseMessage> second)
    {
        await using var probe = await factory.OpenDatabaseAsync(Ct);
        var clock = Stopwatch.StartNew();
        while (clock.Elapsed < Limit)
        {
            var waiting = await LockWaitersAsync(probe);
            var answered = (first.IsCompleted ? 1 : 0) + (second.IsCompleted ? 1 : 0);
            if (waiting + answered >= 2 && waiting >= 1)
            {
                return;
            }

            await Task.Delay(50, Ct);
        }

        Assert.Fail("Within 10 s neither both confirmations waited on the owner's row nor did one answer while the other waited.");
    }

    private ProposalStatus StatusOf(Guid proposalId, Guid ownerId)
    {
        var proposal = factory.Services.GetRequiredService<AssistantStore>().FindProposal(proposalId, ownerId);
        Assert.NotNull(proposal);
        return proposal.Status;
    }

    [Fact]
    [Trait("Rule", "AGENT-3")]
    public async Task Two_confirmations_of_one_proposal_at_once_are_one_200_and_one_409_AGENT_3_with_one_booking_and_the_proposal_Confirmed()
    {
        var member = await factory.SharedMemberAsync();
        var (proposal, roomId) = await ProposeAsync(member, 1, "Tamarind");
        await using var holder = await factory.OpenDatabaseAsync(Ct);
        await using var transaction = await holder.BeginTransactionAsync(Ct);
        await HoldUserRowAsync(holder, transaction, member.User.Id);

        var first = AssistantApi.ConfirmAsync(member.Client, proposal.Id, Ct, "race-94-1a");
        var second = AssistantApi.ConfirmAsync(member.Client, proposal.Id, Ct, "race-94-1b");
        await AwaitBothSettledAsync(first, second);
        await transaction.CommitAsync(Ct);
        var responses = await Task.WhenAll(first, second);

        Assert.Equal([HttpStatusCode.OK, HttpStatusCode.Conflict], responses.Select(response => response.StatusCode).Order());
        var loser = Assert.Single(responses, response => response.StatusCode != HttpStatusCode.OK);
        var problem = await Problem.AssertRuleAsync(loser, HttpStatusCode.Conflict, "AGENT-3", Ct);
        Assert.StartsWith(AssistantApi.NoLongerOpen, Json.String(problem, "detail"), StringComparison.Ordinal);
        Assert.Single(await AssistantRows.ActiveBookingIdsAsync(factory, roomId, Ct));
        Assert.Equal(ProposalStatus.Confirmed, StatusOf(proposal.Id, member.User.Id));
    }

    [Fact]
    [Trait("Rule", "AGENT-3")]
    public async Task A_dismissal_while_the_confirmation_is_writing_is_409_AGENT_3_and_the_confirmation_books_once()
    {
        var member = await factory.SharedMemberAsync();
        var (proposal, roomId) = await ProposeAsync(member, 2, "Umbrella Pine");
        await using var holder = await factory.OpenDatabaseAsync(Ct);
        await using var transaction = await holder.BeginTransactionAsync(Ct);
        await HoldUserRowAsync(holder, transaction, member.User.Id);

        var confirmation = AssistantApi.ConfirmAsync(member.Client, proposal.Id, Ct, "race-94-2");
        await LockWaits.AssertApiWaitsOnALockAsync(factory, confirmation, Ct);
        var dismissal = AssistantApi.RejectAsync(member.Client, proposal.Id, Ct);
        await Task.WhenAny(dismissal, Task.Delay(TimeSpan.FromSeconds(3), Ct));
        await transaction.CommitAsync(Ct);
        var confirmed = await confirmation;
        var dismissed = await dismissal;

        Assert.Equal(HttpStatusCode.OK, confirmed.StatusCode);
        var problem = await Problem.AssertRuleAsync(dismissed, HttpStatusCode.Conflict, "AGENT-3", Ct);
        Assert.StartsWith(AssistantApi.NoLongerOpen, Json.String(problem, "detail"), StringComparison.Ordinal);
        Assert.Single(await AssistantRows.ActiveBookingIdsAsync(factory, roomId, Ct));
        Assert.Equal(ProposalStatus.Confirmed, StatusOf(proposal.Id, member.User.Id));
    }
}
