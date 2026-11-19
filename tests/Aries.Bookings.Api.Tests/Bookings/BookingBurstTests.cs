using System.Net;
using Aries.Bookings.Api.Tests.Support;
using Aries.Bookings.Domain.Users;

namespace Aries.Bookings.Api.Tests.Bookings;

/// <summary>
/// BOOK-1's burst (testing C6, T1b; F4's acceptance line): 10 <c>HttpClient</c>s, each a separately signed-in Member,
/// send the same booking at once with <c>Task.WhenAll</c>. Exactly one 201, nine 409 BOOK-1, none 500; one active row.
/// Its own class: the 10 sign-ins are exactly the 10 a minute one client may make (api-contract C3.8).
/// </summary>
public sealed class BookingBurstTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const int Members = 10;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static DateTimeOffset At(int hour) => new(2026, 11, 25, hour, 0, 0, TimeSpan.Zero);

    [Fact]
    [Trait("Rule", "BOOK-1")]
    public async Task Ten_Members_booking_the_same_slot_at_once_get_one_201_and_nine_409_BOOK_1_and_leave_one_row()
    {
        await factory.AssertTableExistsAsync("bookings", Ct);
        var room = await BookingApi.InsertRoomAsync(factory, BookingApi.Id(51, 1), "Room A", 6, null, Ct);
        var members = new List<SignedInUser>();
        for (var i = 0; i < Members; i++)
        {
            members.Add(await factory.SignInAs(Role.Member));
        }

        var body = BookingApi.CreateBody(room.Id, "2026-11-25T10:00:00Z", "2026-11-25T11:00:00Z");
        var responses = await Task.WhenAll(members.Select(member => Http.PostAsync(member.Client, "/api/bookings", body, Ct)));

        Assert.DoesNotContain(responses, response => (int)response.StatusCode >= 500);
        Assert.Single(responses, response => response.StatusCode == HttpStatusCode.Created);
        var refused = responses.Where(response => response.StatusCode != HttpStatusCode.Created).ToList();
        Assert.Equal(Members - 1, refused.Count);
        foreach (var response in refused)
        {
            await Problem.AssertRuleAsync(response, HttpStatusCode.Conflict, "BOOK-1", Ct);
        }

        Assert.Equal(1, await BookingRows.CountActiveAsync(factory, room.Id, At(10), At(11), Ct));
    }
}
