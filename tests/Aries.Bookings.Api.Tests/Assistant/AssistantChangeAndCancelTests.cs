using System.Net;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Assistant;

/// <summary>
/// AGENT-7 (assistant C2, C5): "move my 2pm to Thursday" and "cancel tomorrow's car" become <c>ChangeBooking</c> and
/// <c>CancelBooking</c> proposals through BOOK-5's and BOOK-4's previews; nothing changes until the owner confirms,
/// and then the REST route's own use case runs, with an entry on channel <c>Assistant</c> (AUDIT-4). A refusal comes
/// back by rule ID with the REST words (AGENT-2). Tomorrow is Wed 25 Nov 2026 (GMT); no constraints are set.
/// </summary>
public sealed class AssistantChangeAndCancelTests(AssistantApiFactory factory) : IClassFixture<AssistantApiFactory>
{
    private const int Class = 84;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static DateTimeOffset Tomorrow(int hour) => new(2026, 11, 25, hour, 0, 0, TimeSpan.Zero);

    private async Task<(TestResource Room, TestBooking Booking)> BookingOfAsync(Guid userId, int n, string roomName)
    {
        var room = await BookingApi.InsertRoomAsync(factory, BookingApi.Id(Class, n), roomName, 6, null, Ct);
        var booking = new TestBookingBuilder().WithId(BookingApi.Id(Class, n + 50)).OnResource(room.Id)
            .From(Tomorrow(14), Tomorrow(15)).For(userId).WithTitle("Supplier call").WithAttendees(3, 6).Build();
        await BookingRows.InsertAsync(factory, booking, Ct);
        return (room, booking);
    }

    [Fact]
    [Trait("Rule", "AGENT-7")]
    [Trait("Rule", "AGENT-3")]
    [Trait("Rule", "AUDIT-4")]
    public async Task Moving_my_2pm_to_Thursday_is_a_change_proposal_that_moves_it_only_on_confirmation()
    {
        var member = await factory.SharedMemberAsync();
        var (room, booking) = await BookingOfAsync(member.User.Id, 1, "Acacia");
        const string prompt = "Move my 2pm tomorrow to Thursday, same time";
        factory.Model.Script(
            Turn.Call("resp_84_1", "call_84_1", "propose_booking_change",
                new { bookingId = booking.Id, startLocal = "2026-11-26T14:00", endLocal = "2026-11-26T15:00", attendees = 3, title = "Supplier call" }),
            Turn.Text("resp_84_2", "Press Confirm to move it to Thursday."));

        var turn = await AssistantApi.AskAsync(member.Client, prompt, Ct);

        var proposal = Assert.Single(turn.Proposals);
        Assert.Equal("ChangeBooking", proposal.Kind);
        Assert.Equal(booking.Id, proposal.BookingId);
        Assert.Equal(room.Id, proposal.ResourceId);
        Assert.Equal("2026-11-26T14:00:00Z", proposal.Start);
        Assert.Equal("2026-11-26T15:00:00Z", proposal.End);
        Assert.Contains("Acacia", proposal.Summary, StringComparison.Ordinal);
        Assert.Contains("Thu 26 Nov 14:00–15:00", proposal.Summary, StringComparison.Ordinal);
        var unchanged = BookingReadBack.Active(booking.Id, room, "2026-11-25T14:00:00Z", "2026-11-25T15:00:00Z", 3, "Supplier call", Person.Of(member))
            with { CreatedAt = "2026-11-23T09:00:00Z" };
        await BookingReadBack.AssertBookingAsync(member.Client, unchanged, Ct);

        var confirmed = await AssistantApi.ConfirmAsync(member.Client, proposal.Id, Ct, "confirm-84-1");

        Assert.Equal(HttpStatusCode.OK, confirmed.StatusCode);
        await BookingReadBack.AssertBookingAsync(member.Client, unchanged with { Start = "2026-11-26T14:00:00Z", End = "2026-11-26T15:00:00Z" }, Ct);
        var entry = await AuditRows.AssertSingleAsync(factory, booking.Id, "booking.changed", "Booking", member.User.Id, "Assistant", Ct);
        Assert.Equal("2026-11-26T14:00:00Z", entry.After("start"));
        var page = await ActivityApi.ReadAsync(member.Client, $"{ActivityApi.Path}?entityId={booking.Id}&action=booking.changed", Ct);
        Assert.Equal(prompt, Assert.Single(page.Items).AssistantPrompt);
    }

    [Fact]
    [Trait("Rule", "AGENT-7")]
    [Trait("Rule", "AGENT-3")]
    public async Task Cancelling_tomorrows_booking_is_a_cancel_proposal_that_cancels_it_only_on_confirmation()
    {
        var member = await factory.SharedMemberAsync();
        var (room, booking) = await BookingOfAsync(member.User.Id, 2, "Bramble");
        factory.Model.Script(
            Turn.Call("resp_84_3", "call_84_3", "propose_cancellation", new { bookingId = booking.Id, reason = "Supplier postponed" }),
            Turn.Text("resp_84_4", "Press Confirm to cancel it."));

        var turn = await AssistantApi.AskAsync(member.Client, "Cancel tomorrow's supplier call", Ct);

        var proposal = Assert.Single(turn.Proposals);
        Assert.Equal("CancelBooking", proposal.Kind);
        Assert.Equal(booking.Id, proposal.BookingId);
        Assert.Equal(room.Id, proposal.ResourceId);
        Assert.Equal("2026-11-25T14:00:00Z", proposal.Start);
        Assert.Contains("Bramble", proposal.Summary, StringComparison.Ordinal);
        Assert.Equal("Confirmed", await BookingRows.StatusAsync(factory, booking.Id, Ct));

        var confirmed = await AssistantApi.ConfirmAsync(member.Client, proposal.Id, Ct, "confirm-84-3");

        Assert.Equal(HttpStatusCode.OK, confirmed.StatusCode);
        var body = Json.Property(await Json.ReadAsync(confirmed, Ct), "booking");
        Assert.Equal("Cancelled", Json.String(body, "status"));
        Assert.Equal("Supplier postponed", Json.String(body, "cancelReason"));
        Assert.Equal("Cancelled", await BookingRows.StatusAsync(factory, booking.Id, Ct));
        var entry = await AuditRows.AssertSingleAsync(factory, booking.Id, "booking.cancelled", "Booking", member.User.Id, "Assistant", Ct);
        Assert.Equal("Supplier postponed", entry.Reason);
    }

    [Fact]
    [Trait("Rule", "AGENT-7")]
    [Trait("Rule", "AGENT-2")]
    [Trait("Rule", "BOOK-4")]
    public async Task Moving_another_members_booking_gets_the_REST_403_BOOK_4_words_and_no_proposal()
    {
        var member = await factory.SharedMemberAsync();
        var other = await BookingApi.InsertMemberAsync(factory, Ct);
        var (_, booking) = await BookingOfAsync(other.Id, 3, "Clover");
        factory.Model.Script(
            Turn.Call("resp_84_5", "call_84_5", "propose_booking_change",
                new { bookingId = booking.Id, startLocal = "2026-11-26T14:00", endLocal = "2026-11-26T15:00", attendees = 3, title = "Mine now" }),
            Turn.Text("resp_84_6", "That booking isn't yours."));

        var turn = await AssistantApi.AskAsync(member.Client, "Move that booking to Thursday", Ct);

        Assert.Equal([("BOOK-4", SignedWords.NotYourBooking("change"))], AssistantApi.Violations(factory.Model.ToolOutputFor("call_84_5")));
        Assert.Empty(turn.Proposals);
        Assert.Empty(turn.Actions("openBooking"));
    }

    [Fact]
    [Trait("Rule", "AGENT-7")]
    [Trait("Rule", "AGENT-2")]
    [Trait("Rule", "BOOK-4")]
    public async Task Cancelling_a_booking_already_cancelled_gets_the_REST_409_BOOK_4_words_and_no_proposal()
    {
        var member = await factory.SharedMemberAsync();
        var (_, booking) = await BookingOfAsync(member.User.Id, 4, "Daphne");
        var cancel = await Http.PostAsync(member.Client, $"/api/bookings/{booking.Id}/cancellation", new { reason = (string?)null }, Ct);
        Assert.Equal(HttpStatusCode.OK, cancel.StatusCode);
        var again = await Http.PostAsync(member.Client, $"/api/bookings/{booking.Id}/cancellation", new { reason = (string?)null }, Ct);
        var problem = await Problem.AssertRuleAsync(again, HttpStatusCode.Conflict, "BOOK-4", Ct);
        factory.Model.Script(
            Turn.Call("resp_84_7", "call_84_7", "propose_cancellation", new { bookingId = booking.Id, reason = (string?)null }),
            Turn.Text("resp_84_8", "It was already cancelled."));

        var turn = await AssistantApi.AskAsync(member.Client, "Cancel my Daphne booking", Ct);

        Assert.Equal([("BOOK-4", Json.String(problem, "detail"))], AssistantApi.Violations(factory.Model.ToolOutputFor("call_84_7")));
        Assert.Empty(turn.Proposals);
    }
}
