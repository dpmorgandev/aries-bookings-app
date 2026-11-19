using System.Globalization;
using System.Net;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Bookings;

/// <summary>
/// BOOK-9 on <c>POST /api/bookings</c> (api-contract C2.5, testing C6): a 409 BOOK-1 carries <c>alternatives[]</c>,
/// at least one free slot on the same room and the other rooms of the same type that fit. Its own class (and so its
/// own database), because every free room in the database is a candidate.
/// </summary>
public sealed class BookingAlternativesEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const int Class = 53;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Guid Id(int n) => BookingApi.Id(Class, n);

    private static DateTimeOffset Tomorrow(int hour) => new(2026, 11, 25, hour, 0, 0, TimeSpan.Zero);

    [Fact]
    [Trait("Rule", "BOOK-9")]
    [Trait("Rule", "BOOK-1")]
    public async Task The_409_offers_a_free_time_on_the_same_room_and_the_room_of_the_same_type_that_fits()
    {
        var member = await factory.SharedMemberAsync();
        var asked = await BookingApi.InsertRoomAsync(factory, Id(1), "Quince", 6, null, Ct);
        var fits = await BookingApi.InsertRoomAsync(factory, Id(2), "Rosemary", 8, null, Ct);
        var tooSmall = await BookingApi.InsertRoomAsync(factory, Id(3), "Sorrel", 2, null, Ct);
        var retired = new TestResourceBuilder().WithId(Id(4)).WithName("Tansy").WithSeats(8).Retired(TestClock.Now.AddDays(-3)).Build();
        await factory.InsertResourceAsync(retired, Ct);
        var car = new TestResourceBuilder().WithId(Id(5)).WithName("Test Estate 53").AsCar("TE53 CAR", 5).Build();
        await factory.InsertResourceAsync(car, Ct);
        var other = await BookingApi.InsertMemberAsync(factory, Ct);
        await BookingRows.InsertAsync(
            factory, new TestBookingBuilder().WithId(Id(6)).OnResource(asked.Id).From(Tomorrow(10), Tomorrow(11)).For(other.Id).Build(), Ct);

        var response = await Http.PostAsync(member.Client, "/api/bookings", BookingApi.CreateBody(asked.Id, "2026-11-25T10:00:00Z", "2026-11-25T11:00:00Z"), Ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.Conflict, "BOOK-1", Ct);
        var alternatives = BookingApi.Alternatives(problem);
        var sameRoom = alternatives.Where(alternative => Json.String(alternative, "kind") == "SameResourceOtherTime").ToList();
        Assert.InRange(sameRoom.Count, 1, 3);
        Assert.All(sameRoom, alternative =>
        {
            Assert.Equal(asked.Id, Json.Property(alternative, "resourceId").GetGuid());
            Assert.Equal("Quince", Json.String(alternative, "resourceName"));
            Assert.Equal(6, Json.Property(alternative, "seats").GetInt32());
            var start = DateTimeOffset.Parse(Json.String(alternative, "start")!, CultureInfo.InvariantCulture);
            var end = DateTimeOffset.Parse(Json.String(alternative, "end")!, CultureInfo.InvariantCulture);
            Assert.Equal(TimeSpan.FromHours(1), end - start);
            Assert.True(end <= Tomorrow(10) || start >= Tomorrow(11), $"{start:HH:mm}–{end:HH:mm} overlaps the taken 10:00–11:00.");
            Assert.EndsWith("Z", Json.String(alternative, "start"), StringComparison.Ordinal);
        });
        var otherRoom = Assert.Single(alternatives, alternative => Json.String(alternative, "kind") == "OtherResourceSameTime");
        Assert.Equal(fits.Id, Json.Property(otherRoom, "resourceId").GetGuid());
        Assert.Equal("Rosemary", Json.String(otherRoom, "resourceName"));
        Assert.Equal("2026-11-25T10:00:00Z", Json.String(otherRoom, "start"));
        Assert.Equal("2026-11-25T11:00:00Z", Json.String(otherRoom, "end"));
        Assert.Equal(8, Json.Property(otherRoom, "seats").GetInt32());
        Assert.DoesNotContain(alternatives, alternative => Json.Property(alternative, "resourceId").GetGuid() == tooSmall.Id);
        Assert.DoesNotContain(alternatives, alternative => Json.Property(alternative, "resourceId").GetGuid() == retired.Id);
        Assert.DoesNotContain(alternatives, alternative => Json.Property(alternative, "resourceId").GetGuid() == car.Id);
    }
}
