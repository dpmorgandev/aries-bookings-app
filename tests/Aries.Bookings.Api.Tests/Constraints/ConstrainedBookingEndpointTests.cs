using System.Net;
using System.Text.Json;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;
using Aries.Bookings.Domain.Users;

namespace Aries.Bookings.Api.Tests.Constraints;

/// <summary>
/// <c>POST /api/bookings</c> and <c>PUT /api/bookings/{id}</c> under F5's constraints (api-contract C2.4, C2.5, C8.6;
/// BOOK-3): one 422 listing every violated rule in rule-ID order, top-level <c>ruleId</c> the first and
/// <c>detail</c> "N rules failed."; C2.5's <c>alternatives</c> only when every violation is CON-4..7; CON-7's buffer
/// stored and enforced by the database; CON-9 <c>Pending</c>; BOOK-10 for another user (Admin only). A refusal writes
/// no booking and no entry (AUDIT-1). The type defaults are data-model C10's, inserted by SQL (the seed is off).
/// </summary>
public sealed class ConstrainedBookingEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const int Class = 63;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Guid Id(int n) => BookingApi.Id(Class, n);

    private static DateTimeOffset Tomorrow(int hour, int minute = 0) => new(2026, 11, 25, hour, minute, 0, TimeSpan.Zero);

    private async Task<TestResource> RoomAsync(int n, string name, int seats = 6)
    {
        await ConstraintRows.InsertSeedTypeDefaultsAsync(factory, Ct);
        return await BookingApi.InsertRoomAsync(factory, Id(n), name, seats, null, Ct);
    }

    private async Task<TestResource> CarAsync(int n, string name, string plate)
    {
        await ConstraintRows.InsertSeedTypeDefaultsAsync(factory, Ct);
        var car = new TestResourceBuilder().WithId(Id(n)).WithName(name).AsCar(plate, 4).Build();
        await factory.InsertResourceAsync(car, Ct);
        return car;
    }

    private static Task<HttpResponseMessage> BookAsync(HttpClient client, Guid resourceId, string start, string end, int attendees = 4, Guid? forUserId = null) =>
        Http.PostAsync(client, "/api/bookings", BookingApi.CreateBodyWith(resourceId, start, end, attendees, "Quarterly planning", forUserId: forUserId), Ct);

    private async Task AssertNothingWrittenAsync(Guid resourceId, long rowsBefore, long entriesBefore)
    {
        Assert.Equal(rowsBefore, await BookingRows.CountOnResourceAsync(factory, resourceId, Ct));
        Assert.Equal(entriesBefore, await AuditRows.CountAsync(factory, Ct));
    }

    [Fact]
    [Trait("Rule", "BOOK-3")]
    [Trait("Rule", "CON-1")]
    [Trait("Rule", "CON-4")]
    [Trait("Rule", "AUDIT-1")]
    public async Task A_5_h_booking_ending_at_21_00_is_one_422_listing_CON_1_and_CON_4_with_their_signed_words_and_nothing_written()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(1, "Aspen");
        var entriesBefore = await AuditRows.CountAsync(factory, Ct);

        var response = await BookAsync(member.Client, room.Id, "2026-11-25T16:00:00Z", "2026-11-25T21:00:00Z");

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.UnprocessableEntity, "CON-1", Ct);
        Problem.AssertWords(problem, SignedWords.BookingTooLongTitle, SignedWords.RulesFailed(2));
        Assert.Equal(["CON-1", "CON-4"], Problem.ViolationRuleIds(problem));
        Assert.Equal(
            [SignedWords.BookingTooLong(5, "Aspen", 4), SignedWords.OutsideHours("Aspen", "Mon–Fri 08:00–19:00", "16:00–21:00")],
            Problem.ViolationDetails(problem));
        Assert.False(Json.Has(problem, "alternatives"), "CON-1 is not in C2.5's list, so this 422 has no alternatives.");
        await AssertNothingWrittenAsync(room.Id, 0, entriesBefore);
    }

    [Fact]
    [Trait("Rule", "CON-4")]
    [Trait("Rule", "BOOK-9")]
    public async Task A_booking_ending_after_19_00_is_422_CON_4_alone_with_alternatives()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(2, "Balsam");

        var response = await BookAsync(member.Client, room.Id, "2026-11-25T18:00:00Z", "2026-11-25T19:30:00Z");

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.UnprocessableEntity, "CON-4", Ct);
        Problem.AssertSingleViolation(
            problem, "CON-4", SignedWords.OutsideHoursTitle, SignedWords.OutsideHours("Balsam", "Mon–Fri 08:00–19:00", "18:00–19:30"));
        Assert.True(Json.Has(problem, "alternatives"), "A 422 whose violations are all CON-4..7 carries alternatives (api-contract C2.5).");
    }

    [Fact]
    [Trait("Rule", "CON-4")]
    public async Task A_booking_ending_exactly_at_19_00_is_201()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(3, "Catalpa");

        var response = await BookAsync(member.Client, room.Id, "2026-11-25T17:00:00Z", "2026-11-25T19:00:00Z");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    [Trait("Rule", "CON-1")]
    public async Task A_room_s_own_2_h_limit_wins_and_a_3_h_booking_is_422_CON_1_naming_2_h()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(4, "Deodar");
        await ConstraintRows.InsertResourceAsync(factory, room.Id, "MaxDuration", new ConstraintRows.Values(Minutes: 120), Ct);

        var response = await BookAsync(member.Client, room.Id, "2026-11-25T10:00:00Z", "2026-11-25T13:00:00Z");

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.UnprocessableEntity, "CON-1", Ct);
        Problem.AssertSingleViolation(problem, "CON-1", SignedWords.BookingTooLongTitle, SignedWords.BookingTooLong(3, "Deodar", 2));
    }

    [Fact]
    [Trait("Rule", "CON-5")]
    [Trait("Rule", "BOOK-9")]
    public async Task Seven_attendees_in_a_6_seat_room_is_422_CON_5_with_alternatives()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(5, "Elder");
        var entriesBefore = await AuditRows.CountAsync(factory, Ct);

        var response = await BookAsync(member.Client, room.Id, "2026-11-25T10:00:00Z", "2026-11-25T11:00:00Z", attendees: 7);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.UnprocessableEntity, "CON-5", Ct);
        Problem.AssertSingleViolation(problem, "CON-5", SignedWords.TooManyPeopleTitle, SignedWords.TooManyPeople(7, "Elder", 6));
        Assert.True(Json.Has(problem, "alternatives"));
        await AssertNothingWrittenAsync(room.Id, 0, entriesBefore);
    }

    [Fact]
    [Trait("Rule", "CON-3")]
    public async Task A_start_63_days_ahead_is_422_CON_3_with_its_signed_words()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(6, "Fig");

        var response = await BookAsync(member.Client, room.Id, "2027-01-26T10:00:00Z", "2027-01-26T11:00:00Z");

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.UnprocessableEntity, "CON-3", Ct);
        Problem.AssertSingleViolation(problem, "CON-3", SignedWords.TooFarAheadTitle, SignedWords.TooFarAhead("Fig", 60, "26/01/2027"));
        Assert.False(Json.Has(problem, "alternatives"), "CON-3 is not in C2.5's list, so this 422 has no alternatives.");
    }

    [Fact]
    [Trait("Rule", "CON-2")]
    [Trait("Rule", "AUDIT-1")]
    public async Task A_room_needing_48_h_notice_booked_25_h_ahead_is_422_CON_2_with_its_signed_words_and_nothing_written()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(17, "Nothofagus");
        await ConstraintRows.InsertResourceAsync(factory, room.Id, "MinNotice", new ConstraintRows.Values(Minutes: 2880), Ct);
        var entriesBefore = await AuditRows.CountAsync(factory, Ct);

        var response = await BookAsync(member.Client, room.Id, "2026-11-25T10:00:00Z", "2026-11-25T11:00:00Z");

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.UnprocessableEntity, "CON-2", Ct);
        Problem.AssertSingleViolation(problem, "CON-2", SignedWords.TooLittleNoticeTitle, SignedWords.TooLittleNotice("Nothofagus", 48, 25));
        Assert.False(Json.Has(problem, "alternatives"), "CON-2 is not in C2.5's list, so this 422 has no alternatives.");
        await AssertNothingWrittenAsync(room.Id, 0, entriesBefore);
    }

    [Fact]
    [Trait("Rule", "CON-6")]
    [Trait("Rule", "AUDIT-1")]
    public async Task A_Member_without_the_driver_flag_booking_a_car_is_422_CON_6_with_its_signed_words()
    {
        var member = await factory.SharedMemberAsync();
        var car = await CarAsync(7, "Test Hatch 63", "TE63 HAT");
        var entriesBefore = await AuditRows.CountAsync(factory, Ct);

        var response = await BookAsync(member.Client, car.Id, "2026-11-25T10:00:00Z", "2026-11-25T12:00:00Z", attendees: 2);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.UnprocessableEntity, "CON-6", Ct);
        Problem.AssertSingleViolation(problem, "CON-6", SignedWords.DriversOnlyTitle, SignedWords.DriversOnly("Test Hatch 63", member.User.Name));
        Assert.True(Json.Has(problem, "alternatives"));
        await AssertNothingWrittenAsync(car.Id, 0, entriesBefore);
    }

    [Fact]
    [Trait("Rule", "CON-7")]
    [Trait("Rule", "CON-6")]
    [Trait("Rule", "BOOK-1")]
    public async Task A_driver_s_car_booking_stores_a_30_min_buffer_which_the_database_and_the_API_both_enforce()
    {
        var driver = await factory.SignInAs(Role.Member, "driver");
        var car = await CarAsync(8, "Test Estate 63", "TE63 EST");

        var created = await BookingApi.CreateAsync(
            driver.Client, BookingApi.CreateBodyWith(car.Id, "2026-11-25T10:00:00Z", "2026-11-25T12:00:00Z", 2, "Site visit"), Ct);
        var id = Json.Property(created, "id").GetGuid();

        Assert.Equal((30, Tomorrow(12, 30)), await BookingRows.BufferAsync(factory, id, Ct));
        var other = await BookingApi.InsertMemberAsync(factory, Ct);
        var raw = new TestBookingBuilder().WithId(Id(81)).OnResource(car.Id).From(Tomorrow(12, 15), Tomorrow(13)).For(other.Id).Build();
        var refused = await BookingRows.TryInsertAsync(factory, raw, Ct);
        Assert.NotNull(refused);
        Assert.Equal(BookingRows.ExclusionViolation, refused.SqlState);

        var response = await BookAsync(driver.Client, car.Id, "2026-11-25T12:15:00Z", "2026-11-25T13:00:00Z", attendees: 2);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.Conflict, "BOOK-1", Ct);
        Problem.AssertWords(
            problem, SignedWords.ResourceAlreadyBookedTitle, SignedWords.BookingClash("Test Estate 63", "10:00–12:00 on 25/11/2026", 30));
        Assert.Equal(1, await BookingRows.CountOnResourceAsync(factory, car.Id, Ct));
    }

    [Fact]
    [Trait("Rule", "CON-9")]
    public async Task A_booking_on_a_room_that_requires_approval_is_201_Pending_and_reads_back_Pending()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(9, "Gean");
        await ConstraintRows.InsertResourceAsync(factory, room.Id, "RequiresApproval", new ConstraintRows.Values(), Ct);

        var response = await BookAsync(member.Client, room.Id, "2026-11-25T10:00:00Z", "2026-11-25T11:00:00Z");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await Json.ReadAsync(response, Ct);
        var id = Json.Property(body, "id").GetGuid();
        var expected = BookingReadBack.Active(id, room, "2026-11-25T10:00:00Z", "2026-11-25T11:00:00Z", 4, "Quarterly planning", Person.Of(member))
            with { Status = "Pending" };
        BookingReadBack.AssertBooking(body, expected);
        await BookingReadBack.AssertBookingAsync(member.Client, expected, Ct);
        Assert.Equal("Pending", await BookingRows.StatusAsync(factory, id, Ct));
    }

    [Fact]
    [Trait("Rule", "BOOK-10")]
    [Trait("Rule", "AUDIT-1")]
    public async Task An_admin_books_for_a_Member_201_booked_for_them_by_the_admin_with_the_entry_on_their_behalf()
    {
        var admin = await factory.SharedAdminAsync();
        var member = await BookingApi.InsertMemberAsync(factory, Ct);
        var room = await RoomAsync(10, "Hazel");

        var response = await BookAsync(admin.Client, room.Id, "2026-11-25T10:00:00Z", "2026-11-25T11:00:00Z", forUserId: member.Id);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await Json.ReadAsync(response, Ct);
        var id = Json.Property(body, "id").GetGuid();
        var expected = BookingReadBack.Active(id, room, "2026-11-25T10:00:00Z", "2026-11-25T11:00:00Z", 4, "Quarterly planning", Person.Of(member))
            with { BookedBy = Person.Of(admin) };
        BookingReadBack.AssertBooking(body, expected);
        await BookingReadBack.AssertBookingAsync(admin.Client, expected, Ct);
        var entry = Assert.Single(await AuditRows.ForEntityAsync(factory, id, Ct), row => row.Action == "booking.created");
        Assert.Equal(admin.User.Id, entry.ActorUserId);
        Assert.Equal(member.Id, entry.OnBehalfOfUserId);
    }

    [Fact]
    [Trait("Rule", "BOOK-10")]
    [Trait("Rule", "AUDIT-1")]
    public async Task A_Member_sending_forUserId_for_someone_else_is_403_BOOK_10_and_nothing_written()
    {
        var member = await factory.SharedMemberAsync();
        var other = await BookingApi.InsertMemberAsync(factory, Ct);
        var room = await RoomAsync(11, "Ironwood");
        var entriesBefore = await AuditRows.CountAsync(factory, Ct);

        var response = await BookAsync(member.Client, room.Id, "2026-11-25T10:00:00Z", "2026-11-25T11:00:00Z", forUserId: other.Id);

        await Problem.AssertRuleAsync(response, HttpStatusCode.Forbidden, "BOOK-10", Ct);
        await AssertNothingWrittenAsync(room.Id, 0, entriesBefore);
    }

    [Fact]
    [Trait("Rule", "BOOK-10")]
    public async Task An_admin_booking_for_an_unknown_user_is_404()
    {
        var admin = await factory.SharedAdminAsync();
        var room = await RoomAsync(12, "Jacaranda");

        var response = await BookAsync(admin.Client, room.Id, "2026-11-25T10:00:00Z", "2026-11-25T11:00:00Z", forUserId: Id(99));

        await ConstraintApi.AssertNotFoundAsync(response, Ct);
        Assert.Equal(0, await BookingRows.CountOnResourceAsync(factory, room.Id, Ct));
    }

    [Fact]
    [Trait("Rule", "BOOK-10")]
    [Trait("Rule", "CON-6")]
    public async Task An_admin_booking_a_car_for_a_non_driver_is_422_CON_6_naming_that_Member()
    {
        var admin = await factory.SharedAdminAsync();
        var member = await BookingApi.InsertMemberAsync(factory, Ct);
        var car = await CarAsync(13, "Test Van 63", "TE63 VAN");

        var response = await BookAsync(admin.Client, car.Id, "2026-11-25T10:00:00Z", "2026-11-25T12:00:00Z", attendees: 2, forUserId: member.Id);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.UnprocessableEntity, "CON-6", Ct);
        Problem.AssertSingleViolation(problem, "CON-6", SignedWords.DriversOnlyTitle, SignedWords.DriversOnly("Test Van 63", member.Name));
    }

    [Fact]
    [Trait("Rule", "BOOK-3")]
    [Trait("Rule", "CON-4")]
    public async Task A_taken_slot_outside_the_window_is_422_CON_4_not_409_because_rules_come_before_the_overlap()
    {
        var member = await factory.SharedMemberAsync();
        var other = await BookingApi.InsertMemberAsync(factory, Ct);
        var room = await RoomAsync(14, "Kowhai");
        await BookingRows.InsertAsync(
            factory, new TestBookingBuilder().WithId(Id(82)).OnResource(room.Id).From(Tomorrow(18), Tomorrow(20)).For(other.Id).Build(), Ct);

        var response = await BookAsync(member.Client, room.Id, "2026-11-25T18:00:00Z", "2026-11-25T20:00:00Z");

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.UnprocessableEntity, "CON-4", Ct);
        Problem.AssertSingleViolation(
            problem, "CON-4", SignedWords.OutsideHoursTitle, SignedWords.OutsideHours("Kowhai", "Mon–Fri 08:00–19:00", "18:00–20:00"));
    }

    [Fact]
    [Trait("Rule", "BOOK-5")]
    [Trait("Rule", "CON-1")]
    [Trait("Rule", "AUDIT-1")]
    public async Task Changing_a_booking_to_5_h_is_422_CON_1_and_the_booking_is_unchanged()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(15, "Linden");
        var booking = new TestBookingBuilder().WithId(Id(83)).OnResource(room.Id).From(Tomorrow(10), Tomorrow(11)).For(member.User.Id).Build();
        await BookingRows.InsertAsync(factory, booking, Ct);
        var entriesBefore = await AuditRows.CountAsync(factory, Ct);

        var response = await Http.PutAsync(
            member.Client, $"/api/bookings/{booking.Id}", BookingApi.ChangeBodyWith("2026-11-25T10:00:00Z", "2026-11-25T15:00:00Z", 4, "Longer", null), Ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.UnprocessableEntity, "CON-1", Ct);
        Problem.AssertSingleViolation(problem, "CON-1", SignedWords.BookingTooLongTitle, SignedWords.BookingTooLong(5, "Linden", 4));
        var unchanged = BookingReadBack.Active(booking.Id, room, "2026-11-25T10:00:00Z", "2026-11-25T11:00:00Z", 4, "Design review", Person.Of(member))
            with { CreatedAt = "2026-11-23T09:00:00Z" };
        await BookingReadBack.AssertBookingAsync(member.Client, unchanged, Ct);
        Assert.Equal(entriesBefore, await AuditRows.CountAsync(factory, Ct));
    }

    [Fact]
    [Trait("Rule", "BOOK-10")]
    [Trait("Rule", "API-3")]
    public async Task A_change_body_with_forUserId_is_400_keyed_by_its_path()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(16, "Mahoe");
        var booking = new TestBookingBuilder().WithId(Id(84)).OnResource(room.Id).From(Tomorrow(10), Tomorrow(11)).For(member.User.Id).Build();
        await BookingRows.InsertAsync(factory, booking, Ct);

        var response = await Http.PutAsync(
            member.Client,
            $"/api/bookings/{booking.Id}",
            new { start = "2026-11-25T10:00:00Z", end = "2026-11-25T11:00:00Z", attendees = 4, title = "Same", forUserId = member.User.Id },
            Ct);

        var errors = await Problem.AssertValidationAsync(response, Ct);
        Problem.AssertKeys(errors, "$.forUserId");
    }
}
