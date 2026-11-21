using System.Net;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Assistant;

/// <summary>
/// API-5 on <c>POST /api/assistant/proposals/{id}/confirmation</c> (api-contract C11, assistant C5.4): the Confirm
/// button's <c>Idempotency-Key</c> makes a retried confirmation return the first 200 with
/// <c>Idempotent-Replayed: true</c> instead of 409 AGENT-3, and it never books twice; a malformed key is 400 naming the
/// header; the same key on another proposal is 422 <c>/problems/idempotency-key-reused</c> and confirms nothing.
/// </summary>
public sealed class AssistantConfirmationIdempotencyTests(AssistantApiFactory factory) : IClassFixture<AssistantApiFactory>
{
    private const int Class = 78;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private async Task<(WireProposal Proposal, Guid RoomId)> ProposeAsync(SignedInUser member, int n, string name)
    {
        var room = await BookingApi.InsertRoomAsync(factory, BookingApi.Id(Class, n), name, 6, null, Ct);
        factory.Model.Script(
            Turn.Call($"resp_78_{n}_1", $"call_78_{n}_1", "propose_booking", new
            {
                resourceId = room.Id,
                startLocal = "2026-11-26T09:15",
                endLocal = "2026-11-26T10:45",
                attendees = 3,
                title = "Hiring panel",
                catering = (object?)null,
            }),
            Turn.Text($"resp_78_{n}_2", "Press Confirm to book it."));
        var turn = await AssistantApi.AskAsync(member.Client, $"{name} Thursday 9:15 to 10:45 for 3", Ct);
        return (Assert.Single(turn.Proposals), room.Id);
    }

    [Fact]
    [Trait("Rule", "API-5")]
    [Trait("Rule", "AGENT-3")]
    [Trait("Rule", "AUDIT-1")]
    public async Task Confirming_twice_with_the_same_key_replays_the_first_200_and_books_once_with_one_entry()
    {
        var member = await factory.SharedMemberAsync();
        var (proposal, roomId) = await ProposeAsync(member, 1, "Dogwood");

        var first = await AssistantApi.ConfirmAsync(member.Client, proposal.Id, Ct, "confirm-78-1");
        var second = await AssistantApi.ConfirmAsync(member.Client, proposal.Id, Ct, "confirm-78-1");

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.False(Http.IsReplay(first));
        Assert.True(Http.IsReplay(second), "The retried confirmation carries Idempotent-Replayed: true (api-contract C11.4).");
        Assert.Equal(await first.Content.ReadAsStringAsync(Ct), await second.Content.ReadAsStringAsync(Ct));
        var bookingId = Assert.Single(await AssistantRows.ActiveBookingIdsAsync(factory, roomId, Ct));
        Assert.Single(await AuditRows.ForEntityAsync(factory, bookingId, Ct), entry => entry.Action == "booking.created");
    }

    [Fact]
    [Trait("Rule", "API-5")]
    public async Task A_malformed_Idempotency_Key_on_confirmation_is_400_naming_the_header_and_books_nothing()
    {
        var member = await factory.SharedMemberAsync();
        var (proposal, roomId) = await ProposeAsync(member, 2, "Eucalyptus");

        var response = await AssistantApi.ConfirmAsync(member.Client, proposal.Id, Ct, "not a key!");

        var errors = await Problem.AssertValidationAsync(response, Ct);
        Problem.AssertKeys(errors, "Idempotency-Key");
        Assert.Empty(await AssistantRows.ActiveBookingIdsAsync(factory, roomId, Ct));
    }

    [Fact]
    [Trait("Rule", "API-5")]
    public async Task The_same_key_on_another_proposal_is_422_idempotency_key_reused_and_confirms_nothing()
    {
        var member = await factory.SharedMemberAsync();
        var (first, _) = await ProposeAsync(member, 3, "Foxglove");
        var (second, secondRoomId) = await ProposeAsync(member, 4, "Gorse");
        Assert.Equal(HttpStatusCode.OK, (await AssistantApi.ConfirmAsync(member.Client, first.Id, Ct, "confirm-78-3")).StatusCode);

        var response = await AssistantApi.ConfirmAsync(member.Client, second.Id, Ct, "confirm-78-3");

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.UnprocessableEntity, "API-5", Ct, "/problems/idempotency-key-reused");
        Problem.AssertWords(problem, "Idempotency key reused", "This Idempotency-Key was already used for a different request. Send a new key.");
        Assert.Empty(await AssistantRows.ActiveBookingIdsAsync(factory, secondRoomId, Ct));
    }
}
