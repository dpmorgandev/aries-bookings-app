using System.Net;
using System.Text.Json;
using Aries.Bookings.Api.Tests.Support;
using Npgsql;

namespace Aries.Bookings.Api.Tests.Bookings;

/// <summary>
/// Finding F4/1 (DATA-2 brought into F4, data-model C10): the seeded app as e2e C1 runs it holds seed.json's
/// bookings, with their fixed ids, and their audit entries. Reads only: nothing here writes, so the class shares one
/// seeded database. The expected rows come from <c>docs/design/fixture/seed.json</c> (<see cref="DesignSeed"/>).
/// </summary>
public sealed class SeededBookingsTests(DesignSeedApiFactory factory) : IClassFixture<DesignSeedApiFactory>
{
    private const string SamOkafor = "Sam Okafor";
    private const string PriyaShah = "Priya Shah";
    private const string BoardRoom = "Board Room";

    /// <summary>F4-1.3's row: Board Room, 03/12/2026 10:00–12:00, for Jordan Lee, made by Priya Shah.</summary>
    private static readonly Guid BoardMeeting = new("00000000-0000-4000-8000-400000000820");

    /// <summary>F4-4.1's row: Board Room, Pending, 'Design review', 26/11/2026 14:00–16:00.</summary>
    private static readonly Guid DesignReview = new("00000000-0000-4000-8000-400000000821");

    /// <summary>Monday 23/11/2026 00:00 in London (GMT in November): where <c>from=2026-11-23</c> starts and <c>to=2026-11-22</c> ends (api-contract C1.4).</summary>
    private static readonly DateTimeOffset StartOfSeedDay = new(2026, 11, 23, 0, 0, 0, TimeSpan.Zero);

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    /// <summary>
    /// The listed rows equal <paramref name="expected"/> in order: the starts in the listed order, then each row's id,
    /// kind, resource, start, end, wire status and title. Rows that share a start may come in either order (the
    /// contract sorts by start only).
    /// </summary>
    private static void AssertListed(IReadOnlyList<SeedBookingRow> expected, IReadOnlyList<JsonElement> listed)
    {
        Assert.Equal(expected.Select(row => row.Start), listed.Select(booking => Json.String(booking, "start")));
        var want = expected.OrderBy(row => row.Start, StringComparer.Ordinal).ThenBy(row => row.Id)
            .Select(row => (row.Id, row.Kind, row.ResourceId, row.Start, row.End, row.WireStatus, row.Title))
            .ToList();
        var got = listed
            .Select(booking => (
                Id: Json.Property(booking, "id").GetGuid(),
                Kind: Json.String(booking, "kind"),
                ResourceId: Json.Property(Json.Property(booking, "resource"), "id").GetGuid(),
                Start: Json.String(booking, "start"),
                End: Json.String(booking, "end"),
                Status: Json.String(booking, "status"),
                Title: Json.String(booking, "title")))
            .OrderBy(row => row.Start, StringComparer.Ordinal).ThenBy(row => row.Id)
            .ToList();
        Assert.Equal(want.Count, got.Count);
        for (var i = 0; i < want.Count; i++)
        {
            Assert.Equal(want[i], got[i]);
        }
    }

    private static void AssertPerson(JsonElement person, Guid? id)
    {
        if (id is not { } expectedId)
        {
            Assert.Equal(JsonValueKind.Null, person.ValueKind);
            return;
        }

        var user = DesignSeed.User(expectedId);
        Assert.Equal(user.Id, Json.Property(person, "id").GetGuid());
        Assert.Equal(user.Name, Json.String(person, "name"));
    }

    /// <summary>Api-contract C9's <c>Booking</c> of a seed row, every field but <c>catering</c> (catering lines belong to a later node).</summary>
    private static void AssertSeedRow(JsonElement booking, SeedBookingRow expected)
    {
        Assert.Equal(expected.Id, Json.Property(booking, "id").GetGuid());
        Assert.Equal(expected.Kind, Json.String(booking, "kind"));
        Assert.Equal(expected.WireStatus, Json.String(booking, "status"));
        var resource = Json.Property(booking, "resource");
        var seededResource = DesignSeed.Resource(expected.ResourceId);
        Assert.Equal(seededResource.Id, Json.Property(resource, "id").GetGuid());
        Assert.Equal(seededResource.Name, Json.String(resource, "name"));
        Assert.Equal(seededResource.TypeCode, Json.String(resource, "type"));
        var seats = Json.Property(resource, "seats");
        Assert.Equal(seededResource.Seats, seats.ValueKind == JsonValueKind.Null ? (int?)null : seats.GetInt32());
        Assert.Equal(seededResource.Plate, Json.String(resource, "plate"));
        Assert.Equal(expected.Start, Json.String(booking, "start"));
        Assert.Equal(expected.End, Json.String(booking, "end"));
        var attendees = Json.Property(booking, "attendees");
        Assert.Equal(expected.Attendees, attendees.ValueKind == JsonValueKind.Null ? (int?)null : attendees.GetInt32());
        Assert.Equal(expected.Title, Json.String(booking, "title"));
        AssertPerson(Json.Property(booking, "bookedFor"), expected.ForUserId);
        AssertPerson(Json.Property(booking, "bookedBy"), expected.MadeByUserId);
        Assert.Equal(expected.CancelledAt, Json.String(booking, "cancelledAt"));
        AssertPerson(Json.Property(booking, "cancelledBy"), expected.CancelledByUserId);
        Assert.Equal(expected.CancellationReason, Json.String(booking, "cancelReason"));
        Assert.Equal(expected.CreatedAt, Json.String(booking, "createdAt"));
    }

    [Fact]
    [Trait("Rule", "BOOK-6")]
    [Trait("Rule", "DATA-2")]
    public async Task Sam_Okafors_upcoming_list_on_the_seeded_app_is_seed_jsons_bookings_for_him_from_today_soonest_first()
    {
        var sam = await factory.SignedInAsAsync(SamOkafor);
        var samId = DesignSeed.User(SamOkafor).Id;
        var expected = DesignSeed.Bookings
            .Where(row => row.ForUserId == samId && row.StartsAt >= StartOfSeedDay)
            .OrderBy(row => row.StartsAt)
            .ToList();

        var upcoming = await DesignSeedApiFactory.AllPagesAsync(sam, "/api/bookings?from=2026-11-23&sort=start", Ct);

        Assert.NotEmpty(expected);
        AssertListed(expected, upcoming);
        Assert.Equal("Interview prep", Json.String(upcoming[0], "title"));
    }

    [Fact]
    [Trait("Rule", "BOOK-6")]
    [Trait("Rule", "DATA-2")]
    public async Task Sam_Okafors_past_list_on_the_seeded_app_is_seed_jsons_bookings_for_him_before_today_newest_first()
    {
        var sam = await factory.SignedInAsAsync(SamOkafor);
        var samId = DesignSeed.User(SamOkafor).Id;
        var expected = DesignSeed.Bookings
            .Where(row => row.ForUserId == samId && row.StartsAt < StartOfSeedDay)
            .OrderByDescending(row => row.StartsAt)
            .ToList();

        var past = await DesignSeedApiFactory.AllPagesAsync(sam, "/api/bookings?to=2026-11-22&sort=-start", Ct);

        Assert.NotEmpty(expected);
        AssertListed(expected, past);
        Assert.Contains(past, booking => Json.String(booking, "title") == "Retrospective" && Json.String(booking, "status") == "Cancelled");
    }

    [Fact]
    [Trait("Rule", "BOOK-4")]
    [Trait("Rule", "DATA-2")]
    public async Task Sam_Okafor_reading_seed_booking_820_made_for_Jordan_Lee_is_403_BOOK_4_not_404()
    {
        var sam = await factory.SignedInAsAsync(SamOkafor);

        var response = await sam.GetAsync($"/api/bookings/{BoardMeeting}", Ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.Forbidden, "BOOK-4", Ct);
        Problem.AssertWords(problem, SignedWords.NotAllowed, SignedWords.NotYourBooking("view"));
    }

    [Fact]
    [Trait("Rule", "BOOK-4")]
    [Trait("Rule", "DATA-2")]
    public async Task Priya_Shah_reads_seed_booking_820_as_seed_json_holds_it()
    {
        var priya = await factory.SignedInAsAsync(PriyaShah);
        var expected = DesignSeed.Booking(BoardMeeting);

        var response = await priya.GetAsync($"/api/bookings/{BoardMeeting}", Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        AssertSeedRow(await Json.ReadAsync(response, Ct), expected);
        Assert.Equal(DesignSeed.Resource(BoardRoom).Id, expected.ResourceId);
        Assert.Equal(DesignSeed.User("Jordan Lee").Id, expected.ForUserId);
        Assert.Equal(DesignSeed.User(PriyaShah).Id, expected.MadeByUserId);
    }

    [Fact]
    [Trait("Rule", "RES-2")]
    [Trait("Rule", "DATA-2")]
    public async Task The_retire_preview_read_of_Board_Room_from_today_lists_seed_jsons_five_future_bookings_soonest_first()
    {
        var priya = await factory.SignedInAsAsync(PriyaShah);
        var boardRoom = DesignSeed.Resource(BoardRoom);
        var expected = DesignSeed.Bookings
            .Where(row => row.ResourceId == boardRoom.Id && row.StartsAt >= StartOfSeedDay)
            .OrderBy(row => row.StartsAt)
            .ToList();

        var future = await DesignSeedApiFactory.AllPagesAsync(
            priya, $"/api/bookings?resourceId={boardRoom.Id}&from=2026-11-23&sort=start", Ct);

        Assert.Equal(5, expected.Count);
        AssertListed(expected, future);
    }

    /// <summary>
    /// Finding F4/4, F4-4.1 (RES-2, api-contract C8.6): <c>status</c> is a comma-separated list of C9 wire values.
    /// <c>Active,Pending</c> on Board Room from today is seed.json's five future bookings of kind Booking that hold
    /// their slot, Pending 821 'Design review' among them; <c>Active</c> alone is the four Confirmed ones, and
    /// <c>Pending</c> alone is 821 only.
    /// </summary>
    [Fact]
    [Trait("Rule", "RES-2")]
    [Trait("Finding", "F4/4")]
    public async Task Status_Active_Pending_on_Board_Room_from_today_lists_seed_jsons_five_future_bookings_with_Pending_821_and_each_value_alone_lists_its_own()
    {
        var priya = await factory.SignedInAsAsync(PriyaShah);
        var boardRoom = DesignSeed.Resource(BoardRoom);
        var expected = DesignSeed.Bookings
            .Where(row => row.ResourceId == boardRoom.Id && row.Kind == "Booking" && row.IsActive && row.StartsAt >= StartOfSeedDay)
            .OrderBy(row => row.StartsAt)
            .ToList();
        var query = $"/api/bookings?resourceId={boardRoom.Id}&from=2026-11-23&sort=start&pageSize=100";

        var both = await PageAsync(priya, $"{query}&status=Active,Pending");

        Assert.Equal(5, expected.Count);
        Assert.Equal(5, Json.Property(both, "totalCount").GetInt32());
        var items = Json.Array(both, "items");
        Assert.Equal(expected.Select(row => row.Id), items.Select(booking => Json.Property(booking, "id").GetGuid()));
        Assert.Equal(expected.Select(row => row.Start), items.Select(booking => Json.String(booking, "start")));
        Assert.Equal(expected.Select(row => row.Title), items.Select(booking => Json.String(booking, "title")));
        var designReview = Assert.Single(items, booking => Json.Property(booking, "id").GetGuid() == DesignReview);
        Assert.Equal("Pending", Json.String(designReview, "status"));
        Assert.Equal("Design review", Json.String(designReview, "title"));
        Assert.Equal("2026-11-26T14:00:00Z", Json.String(designReview, "start"));
        Assert.Equal("2026-11-26T16:00:00Z", Json.String(designReview, "end"));

        var active = await PageAsync(priya, $"{query}&status=Active");

        Assert.Equal(4, Json.Property(active, "totalCount").GetInt32());
        Assert.DoesNotContain(DesignReview, Json.Array(active, "items").Select(booking => Json.Property(booking, "id").GetGuid()));

        var pending = await PageAsync(priya, $"{query}&status=Pending");

        Assert.Equal(1, Json.Property(pending, "totalCount").GetInt32());
        Assert.Equal(DesignReview, Json.Property(Assert.Single(Json.Array(pending, "items")), "id").GetGuid());
    }

    /// <summary>
    /// Finding F4/4, F4-4.2 (RES-2, api-contract C8.6, C2.6; lesson F3/13): <c>Confirmed</c> is a stored status, not
    /// a C9 wire value, so a list holding it is 400 with <c>errors{}</c> keyed exactly <c>status</c> (the query's
    /// wire name). The refusal is the value's, not the list's: the same query with <c>Active,Pending</c> lists.
    /// </summary>
    [Fact]
    [Trait("Rule", "RES-2")]
    [Trait("Finding", "F4/4")]
    public async Task Status_Active_Confirmed_on_Board_Room_is_400_naming_status_because_Confirmed_is_not_a_wire_status()
    {
        var priya = await factory.SignedInAsAsync(PriyaShah);
        var boardRoom = DesignSeed.Resource(BoardRoom);

        var response = await priya.GetAsync($"/api/bookings?resourceId={boardRoom.Id}&status=Active,Confirmed", Ct);

        var errors = await Problem.AssertValidationAsync(response, Ct);
        Problem.AssertKeys(errors, "status");
        var listed = await priya.GetAsync($"/api/bookings?resourceId={boardRoom.Id}&status=Active,Pending", Ct);
        Assert.Equal(HttpStatusCode.OK, listed.StatusCode);
    }

    private static async Task<JsonElement> PageAsync(HttpClient client, string path)
    {
        var response = await client.GetAsync(path, Ct);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return await Json.ReadAsync(response, Ct);
    }

    [Fact]
    [Trait("Rule", "DATA-2")]
    [Trait("Rule", "AUDIT-1")]
    public async Task Every_seeded_booking_has_one_booking_created_entry_with_its_channel_and_reason_as_seed_json_lists_it()
    {
        var expected = DesignSeed.Bookings.Where(row => row.Kind == "Booking").ToList();
        var seeded = DesignSeed.Activity.Where(entry => entry.Action == "booking.created")
            .ToDictionary(entry => entry.EntityId);

        var entries = await EntriesAsync("booking.created", Ct);

        Assert.Equal(expected.Count, entries.Count);
        var byEntity = entries.GroupBy(entry => entry.EntityId).ToDictionary(group => group.Key, group => group.ToList());
        Assert.All(expected, row =>
        {
            Assert.True(byEntity.TryGetValue(row.Id, out var rows), $"Seeded booking {row.Id} has no booking.created entry.");
            var entry = Assert.Single(rows);
            var want = seeded[row.Id];
            Assert.Equal("Booking", entry.EntityType);
            Assert.Equal(row.MadeByUserId, entry.ActorUserId);
            Assert.Equal(want.Channel, entry.Channel);
            Assert.Equal(want.Reason, entry.Reason);
        });
        Assert.Equal(expected.Count - 2, entries.Count(entry => entry is { Channel: "System", Reason: "Seeded demo data" }));
    }

    [Fact]
    [Trait("Rule", "DATA-2")]
    [Trait("Rule", "AUDIT-1")]
    public async Task Every_seeded_cancellation_has_its_booking_cancelled_entry_with_its_reason_as_seed_json_lists_it()
    {
        var expected = DesignSeed.Activity.Where(entry => entry.Action == "booking.cancelled").ToList();

        var entries = await EntriesAsync("booking.cancelled", Ct);

        Assert.NotEmpty(expected);
        Assert.Equal(expected.Count, entries.Count);
        Assert.All(expected, want =>
        {
            var entry = Assert.Single(entries, candidate => candidate.EntityId == want.EntityId);
            Assert.Equal(want.EntityType, entry.EntityType);
            Assert.Equal(want.ActorUserId, entry.ActorUserId);
            Assert.Equal(want.Channel, entry.Channel);
            Assert.Equal(want.Reason, entry.Reason);
            Assert.Equal(DesignSeed.Booking(want.EntityId).CancellationReason, entry.Reason);
        });
    }

    private sealed record Entry(string EntityType, Guid EntityId, Guid? ActorUserId, string Channel, string? Reason);

    private async Task<IReadOnlyList<Entry>> EntriesAsync(string action, CancellationToken ct)
    {
        await factory.AssertTableExistsAsync("audit_entries", ct);
        await using var connection = await factory.OpenDatabaseAsync(ct);
        await using var command = new NpgsqlCommand(
            "SELECT entity_type, entity_id, actor_user_id, channel, reason FROM audit_entries WHERE action = @action",
            connection);
        command.Parameters.AddWithValue("action", action);
        var entries = new List<Entry>();
        await using var reader = await command.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            entries.Add(new Entry(
                reader.GetString(0),
                reader.GetGuid(1),
                reader.IsDBNull(2) ? null : reader.GetGuid(2),
                reader.GetString(3),
                reader.IsDBNull(4) ? null : reader.GetString(4)));
        }

        return entries;
    }
}
