using System.Net;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Bookings;

/// <summary>
/// Finding F6/1, F6-1.3 (DATA-2; data-model C10, api-contract C9 amendment AC): the seeded app writes each seeded room
/// booking's catering lines as seed.json's <c>bookings[].catering</c> has them, with the same ids (kind 6). On e2e C1's
/// clock (2026-11-23T10:00:00Z) the seed's shift is zero. Reads only: the class shares one freshly seeded database.
/// </summary>
public sealed class SeededCateringTests(DesignSeedApiFactory factory) : IClassFixture<DesignSeedApiFactory>
{
    private const string PriyaShah = "Priya Shah";

    /// <summary>Board Room, 03/12/2026 10:00–12:00 London, for Jordan Lee, made by Priya Shah.</summary>
    private static readonly Guid BoardMeeting = new("00000000-0000-4000-8000-400000000820");

    private static readonly Guid SandwichPlatterOrder = new("00000000-0000-4000-8000-600000000052");
    private static readonly Guid SandwichPlatter = new("00000000-0000-4000-8000-300000000003");

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    [Trait("Rule", "DATA-2")]
    [Trait("Finding", "F6/1")]
    public async Task F6_1_3_Seed_booking_820_reads_back_with_its_Sandwich_platter_order_for_10_Active()
    {
        var priya = await factory.SignedInAsAsync(PriyaShah);

        var response = await priya.GetAsync($"/api/bookings/{BoardMeeting}", Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var booking = await Json.ReadAsync(response, Ct);
        Assert.Equal(BoardMeeting, Json.Property(booking, "id").GetGuid());
        BookingReadBack.AssertCatering(
            Json.Property(booking, "catering"), new ExpectedCatering(SandwichPlatter, "Sandwich platter", 10, null, "Active"));
    }

    [Fact]
    [Trait("Rule", "DATA-2")]
    [Trait("Finding", "F6/1")]
    public async Task F6_1_3_Seed_booking_820_holds_one_catering_order_with_seed_jsons_id_600000000052()
    {
        var orders = await CateringRows.OrdersForBookingAsync(factory, BoardMeeting, Ct);

        var order = Assert.Single(orders);
        Assert.Equal(SandwichPlatterOrder, order.Id);
        Assert.Equal(SandwichPlatter, order.CateringItemId);
        Assert.Equal(10, order.Headcount);
        Assert.Null(order.Notes);
        Assert.Equal("Active", order.Status);
        Assert.Null(order.CancelledAt);
    }
}
