using System.Net;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Bookings;

/// <summary>
/// BOOK-9 (testing C6): every offer in a 409's <c>alternatives[]</c> is re-checked before it is offered, so booking it
/// is a 201. One class (one database) where the only free room besides the taken ones is Umbrella.
/// </summary>
public sealed class BookAnAlternativeEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const int Class = 54;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Guid Id(int n) => BookingApi.Id(Class, n);

    private static DateTimeOffset Tomorrow(int hour) => new(2026, 11, 25, hour, 0, 0, TimeSpan.Zero);

    private async Task TakeTenToElevenAsync(int n, Guid roomId)
    {
        var other = await BookingApi.InsertMemberAsync(factory, Ct);
        await BookingRows.InsertAsync(
            factory, new TestBookingBuilder().WithId(Id(n)).OnResource(roomId).From(Tomorrow(10), Tomorrow(11)).For(other.Id).Build(), Ct);
    }

    [Fact]
    [Trait("Rule", "BOOK-9")]
    public async Task Booking_the_offered_other_room_is_201()
    {
        var member = await factory.SharedMemberAsync();
        var asked = await BookingApi.InsertRoomAsync(factory, Id(1), "Thyme", 6, null, Ct);
        await BookingApi.InsertRoomAsync(factory, Id(2), "Umbrella", 8, null, Ct);
        await TakeTenToElevenAsync(3, asked.Id);
        var refused = await Http.PostAsync(member.Client, "/api/bookings", BookingApi.CreateBody(asked.Id, "2026-11-25T10:00:00Z", "2026-11-25T11:00:00Z"), Ct);
        var problem = await Problem.AssertRuleAsync(refused, HttpStatusCode.Conflict, "BOOK-1", Ct);
        var offer = Assert.Single(BookingApi.Alternatives(problem), alternative => Json.String(alternative, "kind") == "OtherResourceSameTime");

        var body = await BookingApi.CreateAsync(
            member.Client,
            BookingApi.CreateBody(Json.Property(offer, "resourceId").GetGuid(), Json.String(offer, "start")!, Json.String(offer, "end")!),
            Ct);

        Assert.Equal(Id(2), Json.Property(Json.Property(body, "resource"), "id").GetGuid());
        Assert.Equal("2026-11-25T10:00:00Z", Json.String(body, "start"));
    }

    [Fact]
    [Trait("Rule", "BOOK-9")]
    public async Task Booking_the_nearest_offered_time_on_the_same_room_is_201()
    {
        var member = await factory.SharedMemberAsync();
        var asked = await BookingApi.InsertRoomAsync(factory, Id(11), "Verbena", 6, null, Ct);
        await TakeTenToElevenAsync(12, asked.Id);
        var refused = await Http.PostAsync(member.Client, "/api/bookings", BookingApi.CreateBody(asked.Id, "2026-11-25T10:00:00Z", "2026-11-25T11:00:00Z"), Ct);
        var problem = await Problem.AssertRuleAsync(refused, HttpStatusCode.Conflict, "BOOK-1", Ct);
        var offer = BookingApi.Alternatives(problem).First(alternative => Json.String(alternative, "kind") == "SameResourceOtherTime");

        var body = await BookingApi.CreateAsync(member.Client, BookingApi.CreateBody(asked.Id, Json.String(offer, "start")!, Json.String(offer, "end")!), Ct);

        Assert.Equal(asked.Id, Json.Property(Json.Property(body, "resource"), "id").GetGuid());
        Assert.Equal(Json.String(offer, "start"), Json.String(body, "start"));
    }
}
