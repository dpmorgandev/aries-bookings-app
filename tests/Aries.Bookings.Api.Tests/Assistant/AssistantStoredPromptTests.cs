using System.Net;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Assistant;

/// <summary>
/// AUDIT-4 (assistant C11, data-model C8) with AUDIT-1: a change the assistant made is written by the confirmation in
/// the same save as its entry, with <c>channel = Assistant</c>, the signed-in user as the actor, and
/// <c>assistant_message_id</c> naming the message of the turn that produced the proposal, not a later one. The activity
/// read shows that message's text as <c>assistantPrompt</c>.
/// </summary>
public sealed class AssistantStoredPromptTests(AssistantApiFactory factory) : IClassFixture<AssistantApiFactory>
{
    private const int Class = 79;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    [Trait("Rule", "AUDIT-4")]
    [Trait("Rule", "AUDIT-1")]
    public async Task A_confirmed_proposals_entry_has_channel_Assistant_the_caller_and_the_prompt_of_the_turn_that_made_it()
    {
        var member = await factory.SharedMemberAsync();
        var room = await BookingApi.InsertRoomAsync(factory, BookingApi.Id(Class, 1), "Heather", 8, ["Screen"], Ct);
        const string prompt = "Book Heather for six tomorrow 2-3pm, it's for the vendor demo";
        factory.Model.Script(
            Turn.Call("resp_79_1", "call_79_1", "propose_booking", new
            {
                resourceId = room.Id,
                startLocal = "2026-11-25T14:00",
                endLocal = "2026-11-25T15:00",
                attendees = 6,
                title = "Vendor demo",
                catering = (object?)null,
            }),
            Turn.Text("resp_79_2", "Press Confirm to book Heather."));
        var conversationId = await AssistantApi.StartAsync(member.Client, Ct);
        var proposal = Assert.Single((await AssistantApi.TurnAsync(member.Client, conversationId, prompt, Ct)).Proposals);
        factory.Model.Script(Turn.Text("resp_79_3", "Whenever you are ready."));
        await AssistantApi.TurnAsync(member.Client, conversationId, "Let me check with the team first", Ct);

        var confirmed = await AssistantApi.ConfirmAsync(member.Client, proposal.Id, Ct, "confirm-79-1");

        Assert.Equal(HttpStatusCode.OK, confirmed.StatusCode);
        var bookingId = Json.Property(Json.Property(await Json.ReadAsync(confirmed, Ct), "booking"), "id").GetGuid();
        var entry = await AuditRows.AssertSingleAsync(factory, bookingId, "booking.created", "Booking", member.User.Id, "Assistant", Ct);
        Assert.Equal(room.Id, entry.ResourceId);
        var origin = Assert.Single(await AssistantRows.MessagesOfAsync(factory, member.User.Id, Ct), row => row.Text == prompt);
        Assert.Equal([origin.Id], await AssistantRows.MessageIdsOfEntriesAsync(factory, bookingId, "booking.created", Ct));
        var page = await ActivityApi.ReadAsync(member.Client, $"{ActivityApi.Path}?entityId={bookingId}", Ct);
        var shown = Assert.Single(page.Items, item => item.Action == "booking.created");
        Assert.Equal("Assistant", shown.Channel);
        Assert.Equal(prompt, shown.AssistantPrompt);
        Assert.Equal(member.User.Id, shown.ActorId);
    }

    [Fact]
    [Trait("Rule", "AUDIT-4")]
    public async Task A_booking_made_by_REST_has_no_prompt_and_its_entry_names_no_message()
    {
        var member = await factory.SharedMemberAsync();
        var room = await BookingApi.InsertRoomAsync(factory, BookingApi.Id(Class, 2), "Ivy", 6, null, Ct);
        factory.Model.Script();
        await AssistantApi.AskAsync(member.Client, "Just saying hello before I book by hand", Ct);

        var booking = await BookingApi.CreateAsync(
            member.Client, BookingApi.CreateBody(room.Id, "2026-11-25T09:00:00Z", "2026-11-25T10:00:00Z", 2, "Hand-made booking"), Ct);

        var bookingId = Json.Property(booking, "id").GetGuid();
        Assert.Equal([(Guid?)null], await AssistantRows.MessageIdsOfEntriesAsync(factory, bookingId, "booking.created", Ct));
        var page = await ActivityApi.ReadAsync(member.Client, $"{ActivityApi.Path}?entityId={bookingId}", Ct);
        var shown = Assert.Single(page.Items);
        Assert.Equal("Api", shown.Channel);
        Assert.Null(shown.AssistantPrompt);
    }
}
