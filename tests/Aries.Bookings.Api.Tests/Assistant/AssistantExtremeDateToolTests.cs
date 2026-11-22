using System.Collections.Concurrent;
using System.Net;
using System.Text.Json;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;
using Aries.Bookings.Domain.Audit;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Users;
using Aries.Bookings.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Aries.Bookings.Api.Tests.Assistant;

/// <summary>
/// Bug 3, finding 4 (AGENT-1, API-3; assistant C2, C12): a tool argument at the calendar's edge gets the same safe answer
/// as any other date, a listing or a refusal the model can read, never a 500. <c>list_my_bookings</c> with
/// <c>toDate 9999-12-31</c> reached the bookings repository, which adds a day to <c>To</c>; only the REST controller
/// refused that date, so the assistant turn ended in a 500. The guard belongs on the shared line, so
/// <see cref="IBookingService.ListAsync"/> is also called directly. The other date tools' guards (activity in its
/// repository, utilisation in Services, availability in Services and Domain) already hold and are pinned here on the
/// tool path. Sam Okafor holds one Confirmed booking of Room 3 on Tue 01/12/2026 10:00–11:00 London (GMT).
/// </summary>
public sealed class AssistantExtremeDateToolTests(AssistantApiFactory factory) : IClassFixture<AssistantApiFactory>
{
    private const int Class = 97;

    private static readonly ConcurrentDictionary<AssistantApiFactory, Lazy<Task<SamsBooking>>> Seeded = new();

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private sealed record SamsBooking(SignedInUser Sam, TestResource Room, Guid BookingId);

    /// <summary>Sam Okafor (Member), signed in through the real sessions route, and his one booking: made once per class.</summary>
    private Task<SamsBooking> SamsBookingAsync() =>
        Seeded.GetOrAdd(factory, created => new Lazy<Task<SamsBooking>>(() => SeedAsync(created))).Value;

    private static async Task<SamsBooking> SeedAsync(AssistantApiFactory app)
    {
        var sam = await app.SignInAs(app.NewUser(Role.Member) with { Name = "Sam Okafor" });
        var room = await BookingApi.InsertRoomAsync(app, BookingApi.Id(Class, 1), "Room 3", 6, null, Ct);
        var booking = new TestBookingBuilder().WithId(BookingApi.Id(Class, 2)).OnResource(room.Id)
            .From(new DateTimeOffset(2026, 12, 1, 10, 0, 0, TimeSpan.Zero), new DateTimeOffset(2026, 12, 1, 11, 0, 0, TimeSpan.Zero))
            .For(sam.User.Id).WithTitle("Supplier review").Build();
        await BookingRows.InsertAsync(app, booking, Ct);
        return new SamsBooking(sam, room, booking.Id);
    }

    /// <summary>One turn whose scripted model calls <paramref name="tool"/> once; asserts the 200 and returns the tool's output.</summary>
    private async Task<JsonElement> ToolTurnAsync(SignedInUser user, int n, string tool, object arguments, string text)
    {
        var callId = $"call_97_{n}";
        factory.Model.Script(
            Turn.Call($"resp_97_{n}_1", callId, tool, arguments),
            Turn.Text($"resp_97_{n}_2", "Here is what I found."));

        var response = await AssistantApi.SendAsync(user.Client, await AssistantApi.StartAsync(user.Client, Ct), text, Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return factory.Model.ToolOutputFor(callId);
    }

    /// <summary>What <see cref="IBookingService.ListAsync"/> gave when called with no controller in between, or the exception that escaped it.</summary>
    private sealed record DirectList(Result<Page<BookingView>>? Result, Exception? Escaped);

    private static async Task<DirectList> ListDirectlyAsync(AssistantApiFactory app, Guid samId, DateOnly? from, DateOnly to)
    {
        using var scope = app.Services.CreateScope();
        var bookings = scope.ServiceProvider.GetRequiredService<IBookingService>();
        var query = new BookingQuery(null, null, null, null, null, from, to, false, 1, 25);
        Result<Page<BookingView>>? result = null;
        var escaped = await Record.ExceptionAsync(async () =>
            result = await bookings.ListAsync(new Actor(samId, Role.Member, Channel.Ui, null), query, Ct));
        return new DirectList(result, escaped);
    }

    private static void AssertOnlyTheBooking(DirectList listed, Guid bookingId)
    {
        Assert.Null(listed.Escaped);
        Assert.NotNull(listed.Result);
        Assert.True(listed.Result.IsSuccess);
        Assert.Equal([bookingId], listed.Result.Value.Items.Select(view => view.Booking.Id));
        Assert.Equal(1, listed.Result.Value.TotalCount);
    }

    [Fact]
    [Trait("Rule", "AGENT-1")]
    public async Task Bug3_4_1_list_my_bookings_to_the_calendars_last_day_answers_200_and_lists_Sams_one_booking()
    {
        var (sam, room, bookingId) = await SamsBookingAsync();

        var output = await ToolTurnAsync(sam, 1, "list_my_bookings",
            new { fromDate = "2026-11-22", toDate = "9999-12-31", includeCancelled = false }, "Show me all my future bookings");

        Assert.True(Json.Property(output, "ok").GetBoolean(), $"Expected ok: true in {output}.");
        var item = Assert.Single(AssistantApi.Items(output));
        Assert.Equal(bookingId, Json.Property(item, "id").GetGuid());
        Assert.Equal(room.Id, Json.Property(item, "resourceId").GetGuid());
        Assert.Equal("Room 3", Json.String(item, "resource"));
        Assert.Equal("2026-12-01T10:00", Json.String(item, "startLocal"));
        Assert.Equal("2026-12-01T11:00", Json.String(item, "endLocal"));
        Assert.False(Json.Property(output, "truncated").GetBoolean(), "One booking of one is the whole list (assistant C9).");
    }

    [Fact]
    [Trait("Rule", "API-3")]
    public async Task Bug3_4_2_the_booking_list_use_case_from_the_calendars_first_day_to_its_last_returns_Sams_one_booking()
    {
        var (sam, _, bookingId) = await SamsBookingAsync();

        var listed = await ListDirectlyAsync(factory, sam.User.Id, DateOnly.MinValue, DateOnly.MaxValue);

        AssertOnlyTheBooking(listed, bookingId);
    }

    [Fact]
    [Trait("Rule", "API-3")]
    public async Task Bug3_4_2_the_booking_list_use_case_with_no_from_and_to_the_calendars_last_day_returns_Sams_one_booking()
    {
        var (sam, _, bookingId) = await SamsBookingAsync();

        var listed = await ListDirectlyAsync(factory, sam.User.Id, null, DateOnly.MaxValue);

        AssertOnlyTheBooking(listed, bookingId);
    }

    [Fact]
    [Trait("Rule", "AGENT-1")]
    public async Task Bug3_4_3_search_activity_to_the_calendars_last_day_answers_200_with_a_listing()
    {
        var admin = await factory.SharedAdminAsync();
        var room = await BookingApi.InsertRoomAsync(factory, BookingApi.Id(Class, 31), "Kingfisher", 6, null, Ct);
        var entryId = await AuditEntryRows.InsertAsync(factory, new AuditEntryRow(
            new DateTimeOffset(2026, 11, 20, 15, 0, 0, TimeSpan.Zero), admin.User.Id, null, "Ui", "booking.created", "Booking",
            BookingApi.Id(Class, 32), room.Id, [("status", null, "Confirmed")], null), Ct);

        var output = await ToolTurnAsync(admin, 31, "search_activity", new
        {
            userId = (Guid?)null,
            entityType = (string?)null,
            entityId = (Guid?)null,
            action = (string?)null,
            channel = (string?)null,
            fromDate = "2026-11-01",
            toDate = "9999-12-31",
        }, "What happened this month?");

        Assert.True(Json.Property(output, "ok").GetBoolean(), $"Expected ok: true in {output}.");
        Assert.Contains(entryId.ToString(System.Globalization.CultureInfo.InvariantCulture),
            AssistantApi.Items(output).Select(item => AssistantApi.IdText(Json.Property(item, "id"))));
    }

    [Fact]
    [Trait("Rule", "AGENT-1")]
    public async Task Bug3_4_3_get_utilisation_in_the_calendars_last_year_answers_200_with_UTIL_1_in_the_REST_routes_words()
    {
        var admin = await factory.SharedAdminAsync();

        var output = await ToolTurnAsync(admin, 33, "get_utilisation",
            new { fromDate = "9999-01-01", toDate = "9999-12-31", type = (string?)null }, "How used were the rooms in 9999?");

        var (ruleId, detail) = Assert.Single(AssistantApi.Violations(output));
        Assert.Equal("UTIL-1", ruleId);
        Assert.Equal(await RestRangeDetailAsync(admin, UtilisationApi.Path("9999-01-01", "9999-12-31")), detail);
    }

    [Fact]
    [Trait("Rule", "AGENT-1")]
    public async Task Bug3_4_3_get_utilisation_insights_in_the_calendars_last_year_answers_200_with_UTIL_3_in_the_REST_routes_words()
    {
        var admin = await factory.SharedAdminAsync();

        var output = await ToolTurnAsync(admin, 34, "get_utilisation_insights",
            new { fromDate = "9999-01-01", toDate = "9999-12-31", type = (string?)null }, "What were the busiest rooms in 9999?");

        var (ruleId, detail) = Assert.Single(AssistantApi.Violations(output));
        Assert.Equal("UTIL-3", ruleId);
        Assert.Equal(await RestRangeDetailAsync(admin, UtilisationApi.InsightsPath("9999-01-01", "9999-12-31")), detail);
    }

    /// <summary>The REST route's refusal of the same range: its one <c>errors.to</c> message (UtilisationController answers the range as a 400 keyed <c>to</c>).</summary>
    private static async Task<string?> RestRangeDetailAsync(SignedInUser admin, string path)
    {
        var errors = await Problem.AssertValidationAsync(await admin.Client.GetAsync(path, Ct), Ct);
        Problem.AssertKeys(errors, "to");
        return Assert.Single(errors.GetProperty("to").EnumerateArray()).GetString();
    }

    [Fact]
    [Trait("Rule", "AGENT-1")]
    public async Task Bug3_4_4_search_availability_in_the_calendars_last_hour_answers_200_with_a_listing()
    {
        var (sam, _, _) = await SamsBookingAsync();

        var output = await ToolTurnAsync(sam, 41, "search_availability", new
        {
            type = "Room",
            startLocal = "9999-12-31T23:00",
            endLocal = "9999-12-31T23:45",
            attendees = 2,
            features = Array.Empty<string>(),
        }, "Is a room free for 2 at 23:00 on 31/12/9999?");

        Assert.True(Json.Property(output, "ok").GetBoolean(), $"Expected ok: true in {output}.");
        _ = AssistantApi.Items(output);
    }

    [Fact]
    [Trait("Rule", "AGENT-1")]
    public async Task Bug3_4_4_search_availability_in_the_calendars_first_hour_answers_200_with_a_listing()
    {
        var (sam, _, _) = await SamsBookingAsync();

        var output = await ToolTurnAsync(sam, 42, "search_availability", new
        {
            type = "Room",
            startLocal = "0001-01-01T00:00",
            endLocal = "0001-01-01T01:00",
            attendees = 2,
            features = Array.Empty<string>(),
        }, "Is a room free for 2 at midnight on 01/01/0001?");

        Assert.True(Json.Property(output, "ok").GetBoolean(), $"Expected ok: true in {output}.");
        _ = AssistantApi.Items(output);
    }
}
