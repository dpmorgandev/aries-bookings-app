using System.Net;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Constraints;

/// <summary>
/// RES-4 catering on a room booking (api-contract C8.6 <c>catering = {itemId, headcount, notes}</c>, C9 amendment AC
/// <c>Booking.catering = {itemId, itemName, headcount, notes, status}</c>): ordered with the booking in one save
/// (<c>booking.created</c> and <c>catering.ordered</c>), changed with it, cancelled with it (data-model C5). The order
/// is checked against the Catering type's CON-2 (24 h notice), CON-5 (headcount ≤ the room's seats) and RES-4 (an
/// active item, a room); its violations join the booking's in one 422, and a refusal writes nothing (AUDIT-1).
/// </summary>
public sealed class BookingCateringEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const int Class = 65;

    private static readonly Guid SandwichesId = BookingApi.Id(Class, 901);
    private static readonly Guid RetiredId = BookingApi.Id(Class, 902);

    private static readonly SemaphoreSlim MenuGate = new(1, 1);
    private static ApiFactory? menuFor;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Guid Id(int n) => BookingApi.Id(Class, n);

    private static DateTimeOffset Day(int day, int hour) => new(2026, 11, day, hour, 0, 0, TimeSpan.Zero);

    /// <summary>The type defaults and a two-item menu (one retired), once per database.</summary>
    private async Task MenuAsync()
    {
        await MenuGate.WaitAsync(Ct);
        try
        {
            if (menuFor == factory)
            {
                return;
            }

            await ConstraintRows.InsertSeedTypeDefaultsAsync(factory, Ct);
            await CateringRows.InsertItemAsync(factory, SandwichesId, "Sandwich platter 65", "Mixed sandwiches", false, Ct);
            await CateringRows.InsertItemAsync(factory, RetiredId, "Fruit bowl 65", "Seasonal fruit", true, Ct);
            menuFor = factory;
        }
        finally
        {
            MenuGate.Release();
        }
    }

    private async Task<TestResource> RoomAsync(int n, string name, int seats = 6)
    {
        await MenuAsync();
        return await BookingApi.InsertRoomAsync(factory, Id(n), name, seats, null, Ct);
    }

    private static Task<HttpResponseMessage> BookAsync(HttpClient client, Guid resourceId, string start, string end, object catering, int attendees = 4) =>
        Http.PostAsync(client, "/api/bookings", BookingApi.CreateBodyWith(resourceId, start, end, attendees, "Team lunch", catering), Ct);

    private async Task AssertNothingWrittenAsync(Guid resourceId, long ordersBefore, long entriesBefore)
    {
        Assert.Equal(0, await BookingRows.CountOnResourceAsync(factory, resourceId, Ct));
        Assert.Equal(ordersBefore, await CateringRows.CountOrdersAsync(factory, Ct));
        Assert.Equal(entriesBefore, await AuditRows.CountAsync(factory, Ct));
    }

    [Fact]
    [Trait("Rule", "RES-4")]
    [Trait("Rule", "AUDIT-1")]
    public async Task A_room_booking_with_catering_is_201_with_the_order_read_back_and_both_entries_written()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(1, "Akeake");

        var response = await BookAsync(
            member.Client, room.Id, "2026-11-26T12:00:00Z", "2026-11-26T13:00:00Z", BookingApi.Catering(SandwichesId, 5, "Two vegetarian"));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await Json.ReadAsync(response, Ct);
        var id = Json.Property(body, "id").GetGuid();
        var expected = BookingReadBack.Active(id, room, "2026-11-26T12:00:00Z", "2026-11-26T13:00:00Z", 4, "Team lunch", Person.Of(member))
            with { Catering = new ExpectedCatering(SandwichesId, "Sandwich platter 65", 5, "Two vegetarian", "Active") };
        BookingReadBack.AssertBooking(body, expected);
        await BookingReadBack.AssertBookingAsync(member.Client, expected, Ct);
        var order = Assert.Single(await CateringRows.OrdersForBookingAsync(factory, id, Ct));
        Assert.Equal((SandwichesId, 5, "Two vegetarian", "Active", (DateTimeOffset?)null), (order.CateringItemId, order.Headcount, order.Notes, order.Status, order.CancelledAt));
        await AuditRows.AssertSingleAsync(factory, id, "booking.created", "Booking", member.User.Id, "Api", Ct);
        await AuditRows.AssertSingleAsync(factory, order.Id, "catering.ordered", "CateringOrder", member.User.Id, "Api", Ct);
    }

    [Fact]
    [Trait("Rule", "RES-4")]
    [Trait("Rule", "CON-2")]
    [Trait("Rule", "AUDIT-1")]
    public async Task Catering_for_a_meeting_23_h_away_is_422_CON_2_and_neither_booking_nor_order_is_written()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(2, "Beech");
        var ordersBefore = await CateringRows.CountOrdersAsync(factory, Ct);
        var entriesBefore = await AuditRows.CountAsync(factory, Ct);

        var response = await BookAsync(member.Client, room.Id, "2026-11-25T08:00:00Z", "2026-11-25T09:00:00Z", BookingApi.Catering(SandwichesId, 4, null));

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.UnprocessableEntity, "CON-2", Ct);
        Problem.AssertSingleViolation(problem, "CON-2", SignedWords.TooLittleNoticeTitle, SignedWords.CateringTooLittleNotice(24, 23));
        await AssertNothingWrittenAsync(room.Id, ordersBefore, entriesBefore);
    }

    [Fact]
    [Trait("Rule", "RES-4")]
    [Trait("Rule", "CON-2")]
    public async Task Catering_ordered_exactly_24_h_ahead_is_201()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(3, "Cabbage Tree");

        var response = await BookAsync(member.Client, room.Id, "2026-11-25T09:00:00Z", "2026-11-25T10:00:00Z", BookingApi.Catering(SandwichesId, 4, null));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    [Trait("Rule", "RES-4")]
    [Trait("Rule", "BOOK-3")]
    [Trait("Rule", "CON-1")]
    [Trait("Rule", "CON-5")]
    public async Task A_5_h_booking_with_catering_for_9_in_a_6_seat_room_is_one_422_listing_CON_1_and_CON_5()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(4, "Doublewood");
        var ordersBefore = await CateringRows.CountOrdersAsync(factory, Ct);
        var entriesBefore = await AuditRows.CountAsync(factory, Ct);

        var response = await BookAsync(member.Client, room.Id, "2026-11-30T10:00:00Z", "2026-11-30T15:00:00Z", BookingApi.Catering(SandwichesId, 9, null));

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.UnprocessableEntity, "CON-1", Ct);
        Problem.AssertWords(problem, SignedWords.BookingTooLongTitle, SignedWords.RulesFailed(2));
        Assert.Equal(["CON-1", "CON-5"], Problem.ViolationRuleIds(problem));
        Assert.Equal(
            [SignedWords.BookingTooLong(5, "Doublewood", 4), SignedWords.TooManyPeople(9, "Doublewood", 6)],
            Problem.ViolationDetails(problem));
        await AssertNothingWrittenAsync(room.Id, ordersBefore, entriesBefore);
    }

    [Fact]
    [Trait("Rule", "RES-4")]
    public async Task Catering_of_a_retired_item_is_422_RES_4()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(5, "Elm Grove");

        var response = await BookAsync(member.Client, room.Id, "2026-11-30T12:00:00Z", "2026-11-30T13:00:00Z", BookingApi.Catering(RetiredId, 4, null));

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.UnprocessableEntity, "RES-4", Ct);
        Problem.AssertSingleViolation(problem, "RES-4", SignedWords.RuleNotMet, SignedWords.NoLongerOnTheMenu("Fruit bowl 65"));
    }

    [Fact]
    [Trait("Rule", "RES-4")]
    public async Task Catering_of_an_unknown_item_is_404()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(6, "Five Finger");

        var response = await BookAsync(member.Client, room.Id, "2026-11-30T12:00:00Z", "2026-11-30T13:00:00Z", BookingApi.Catering(Id(999), 4, null));

        await ConstraintApi.AssertNotFoundAsync(response, Ct);
        Assert.Equal(0, await BookingRows.CountOnResourceAsync(factory, room.Id, Ct));
    }

    [Fact]
    [Trait("Rule", "RES-4")]
    [Trait("Rule", "API-3")]
    public async Task A_catering_headcount_of_zero_is_422_and_an_unknown_catering_field_is_400_keyed_by_its_path()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(7, "Gum");

        var zero = await BookAsync(member.Client, room.Id, "2026-11-30T12:00:00Z", "2026-11-30T13:00:00Z", BookingApi.Catering(SandwichesId, 0, null));
        var unknown = await BookAsync(
            member.Client, room.Id, "2026-11-30T12:00:00Z", "2026-11-30T13:00:00Z", new { itemId = SandwichesId, headcount = 4, notes = (string?)null, diet = "vegan" });

        var problem = await Problem.AssertRuleAsync(zero, HttpStatusCode.UnprocessableEntity, "RES-4", Ct);
        Assert.Equal(["RES-4"], Problem.ViolationRuleIds(problem));
        var errors = await Problem.AssertValidationAsync(unknown, Ct);
        Problem.AssertKeys(errors, "$.catering.diet");
    }

    [Fact]
    [Trait("Rule", "RES-4")]
    [Trait("Rule", "BOOK-5")]
    [Trait("Rule", "AUDIT-1")]
    public async Task Changing_a_booking_s_catering_headcount_is_200_and_reads_back_the_new_order()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(8, "Houhere");
        var created = await BookingApi.CreateAsync(
            member.Client,
            BookingApi.CreateBodyWith(room.Id, "2026-11-30T12:00:00Z", "2026-11-30T13:00:00Z", 4, "Team lunch", BookingApi.Catering(SandwichesId, 4, null)),
            Ct);
        var id = Json.Property(created, "id").GetGuid();

        var response = await Http.PutAsync(
            member.Client,
            $"/api/bookings/{id}",
            BookingApi.ChangeBodyWith("2026-11-30T12:00:00Z", "2026-11-30T13:00:00Z", 6, "Team lunch", BookingApi.Catering(SandwichesId, 6, "One gluten free")),
            Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var expected = BookingReadBack.Active(id, room, "2026-11-30T12:00:00Z", "2026-11-30T13:00:00Z", 6, "Team lunch", Person.Of(member))
            with { Catering = new ExpectedCatering(SandwichesId, "Sandwich platter 65", 6, "One gluten free", "Active") };
        BookingReadBack.AssertBooking(await Json.ReadAsync(response, Ct), expected);
        await BookingReadBack.AssertBookingAsync(member.Client, expected, Ct);
        var active = Assert.Single(await CateringRows.OrdersForBookingAsync(factory, id, Ct), order => order.Status == "Active");
        Assert.Equal(6, active.Headcount);
    }

    [Fact]
    [Trait("Rule", "RES-4")]
    [Trait("Rule", "BOOK-4")]
    [Trait("Rule", "AUDIT-1")]
    public async Task Cancelling_a_catered_booking_cancels_its_order_in_the_same_save_with_a_catering_cancelled_entry()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(9, "Ironbark");
        var created = await BookingApi.CreateAsync(
            member.Client,
            BookingApi.CreateBodyWith(room.Id, "2026-11-30T12:00:00Z", "2026-11-30T13:00:00Z", 4, "Team lunch", BookingApi.Catering(SandwichesId, 4, null)),
            Ct);
        var id = Json.Property(created, "id").GetGuid();

        var response = await Http.PostAsync(member.Client, $"/api/bookings/{id}/cancellation", new { reason = (string?)null }, Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await Json.ReadAsync(response, Ct);
        BookingReadBack.AssertCatering(Json.Property(body, "catering"), new ExpectedCatering(SandwichesId, "Sandwich platter 65", 4, null, "Cancelled"));
        var order = Assert.Single(await CateringRows.OrdersForBookingAsync(factory, id, Ct));
        Assert.Equal("Cancelled", order.Status);
        Assert.Equal(TestClock.Now, order.CancelledAt);
        await AuditRows.AssertSingleAsync(factory, order.Id, "catering.cancelled", "CateringOrder", member.User.Id, "Api", Ct);
    }

    [Fact]
    [Trait("Rule", "RES-4")]
    public async Task Catering_on_a_car_booking_is_422_RES_4()
    {
        var driver = await factory.SignInAs(Domain.Users.Role.Member, "driver");
        await MenuAsync();
        var car = new TestResourceBuilder().WithId(Id(10)).WithName("Test Hatch 65").AsCar("TE65 HAT", 4).Build();
        await factory.InsertResourceAsync(car, Ct);

        var response = await BookAsync(driver.Client, car.Id, "2026-11-30T12:00:00Z", "2026-11-30T13:00:00Z", BookingApi.Catering(SandwichesId, 2, null), attendees: 2);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.UnprocessableEntity, "RES-4", Ct);
        Problem.AssertSingleViolation(problem, "RES-4", SignedWords.RuleNotMet, SignedWords.CateringNeedsARoom("Car"));
    }
}
