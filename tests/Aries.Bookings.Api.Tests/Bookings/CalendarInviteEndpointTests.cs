using System.Net;
using System.Text;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Bookings;

/// <summary>
/// <c>GET /api/bookings/{id}/calendar-invite</c> (BOOK-8, api-contract C8.6, C8.6.2): mocked, nothing is sent anywhere.
/// The owner or an admin gets 200 <c>text/calendar; charset=utf-8</c> as the attachment
/// <c>aries-booking-&lt;id&gt;.ics</c>: one <c>VCALENDAR</c> (<c>VERSION:2.0</c>, <c>PRODID:-//Aries bookings//EN</c>,
/// <c>METHOD:PUBLISH</c>, CRLF line endings, lines folded at 75 octets) holding one <c>VEVENT</c> with <c>UID</c>,
/// <c>DTSTAMP</c> (now), <c>DTSTART</c> and <c>DTEND</c> in UTC, <c>SUMMARY</c>, <c>LOCATION</c> and <c>STATUS</c>, text
/// escaped per RFC 5545. Another member's booking is 403 BOOK-4; a block and an unknown id are 404. The app's clock stays
/// at Tue 24/11/2026 09:00 in this class.
/// </summary>
public sealed class CalendarInviteEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const int Class = 86;
    private const string Dot = "·";

    private static readonly DateTimeOffset Tomorrow10 = new(2026, 11, 25, 10, 0, 0, TimeSpan.Zero);

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Guid Id(int n) => BookingApi.Id(Class, n);

    private static Task<HttpResponseMessage> InviteAsync(HttpClient client, Guid id) =>
        client.GetAsync($"/api/bookings/{id}/calendar-invite", Ct);

    /// <summary>A room of the test's own (name and location its own) and one booking on it for <paramref name="forUserId"/>, by SQL.</summary>
    private async Task<(TestResource Room, TestBooking Booking)> BookedAsync(
        int n, string roomName, Guid forUserId, Func<TestBookingBuilder, TestBookingBuilder>? shape = null, string location = "Test floor 3")
    {
        var room = new TestResourceBuilder().WithId(Id(n)).WithName(roomName).WithLocation(location).WithSeats(6).Build();
        await factory.InsertResourceAsync(room, Ct);
        var builder = new TestBookingBuilder().WithId(Id(n)).OnResource(room.Id).From(Tomorrow10, Tomorrow10.AddHours(1)).For(forUserId)
            .WithTitle("Supplier visit");
        var booking = (shape is null ? builder : shape(builder)).Build();
        await BookingRows.InsertAsync(factory, booking, Ct);
        return (room, booking);
    }

    /// <summary>The owner's 200 invite for a booking of the test's own, read as RFC 5545 content lines.</summary>
    private async Task<Ics> OwnersInviteAsync(int n, string roomName, Func<TestBookingBuilder, TestBookingBuilder>? shape = null, string location = "Test floor 3")
    {
        var member = await factory.SharedMemberAsync();
        var (_, booking) = await BookedAsync(n, roomName, member.User.Id, shape, location);
        var response = await InviteAsync(member.Client, booking.Id);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return Ics.Read(await response.Content.ReadAsByteArrayAsync(Ct));
    }

    [Fact]
    [Trait("Rule", "BOOK-8")]
    public async Task The_owner_gets_200_text_calendar_in_utf_8_as_the_attachment_aries_booking_id_ics()
    {
        var member = await factory.SharedMemberAsync();
        var (_, booking) = await BookedAsync(1, "Alder Court", member.User.Id);

        var response = await InviteAsync(member.Client, booking.Id);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var contentType = response.Content.Headers.ContentType;
        Assert.Equal("text/calendar", contentType?.MediaType);
        Assert.Equal("utf-8", contentType?.CharSet, ignoreCase: true);
        var disposition = response.Content.Headers.ContentDisposition;
        Assert.NotNull(disposition);
        Assert.Equal("attachment", disposition.DispositionType);
        Assert.Equal($"aries-booking-{booking.Id}.ics", disposition.FileName?.Trim('"'));
    }

    [Fact]
    [Trait("Rule", "BOOK-8")]
    public async Task The_body_is_one_VCALENDAR_version_2_0_from_Aries_bookings_published_holding_one_VEVENT()
    {
        var ics = await OwnersInviteAsync(2, "Birch Court");

        Assert.Equal("BEGIN:VCALENDAR", ics.Lines[0]);
        Assert.Equal("END:VCALENDAR", ics.Lines[^1]);
        Assert.Equal(1, ics.Lines.Count(line => line == "BEGIN:VCALENDAR"));
        Assert.Equal(1, ics.Lines.Count(line => line == "BEGIN:VEVENT"));
        Assert.Equal(1, ics.Lines.Count(line => line == "END:VEVENT"));
        Assert.Equal("2.0", ics.CalendarValue("VERSION"));
        Assert.Equal("-//Aries bookings//EN", ics.CalendarValue("PRODID"));
        Assert.Equal("PUBLISH", ics.CalendarValue("METHOD"));
    }

    [Fact]
    [Trait("Rule", "BOOK-8")]
    public async Task Every_line_ends_in_CRLF_and_none_is_longer_than_75_octets()
    {
        var ics = await OwnersInviteAsync(3, "Cherry Court");

        ics.AssertCrlfOnly();
        Assert.All(ics.PhysicalLineOctets, octets => Assert.True(octets <= 75, $"A content line of {octets} octets is not folded at 75 (RFC 5545 3.1)."));
    }

    [Fact]
    [Trait("Rule", "BOOK-8")]
    public async Task UID_is_the_booking_id_at_aries_bookings()
    {
        var ics = await OwnersInviteAsync(4, "Dogwood Court");

        Assert.Equal($"{Id(4)}@aries-bookings", ics.EventValue("UID"));
    }

    [Fact]
    [Trait("Rule", "BOOK-8")]
    public async Task DTSTAMP_is_the_apis_now_in_UTC()
    {
        var ics = await OwnersInviteAsync(5, "Elder Court");

        Assert.Equal("20261124T090000Z", ics.EventValue("DTSTAMP"));
    }

    [Fact]
    [Trait("Rule", "BOOK-8")]
    public async Task DTSTART_and_DTEND_are_the_bookings_start_and_end_in_UTC()
    {
        var ics = await OwnersInviteAsync(6, "Fig Court", builder => builder.From(Tomorrow10.AddMinutes(30), Tomorrow10.AddHours(2)));

        Assert.Equal("20261125T103000Z", ics.EventValue("DTSTART"));
        Assert.Equal("20261125T120000Z", ics.EventValue("DTEND"));
    }

    [Fact]
    [Trait("Rule", "BOOK-8")]
    [Trait("Rule", "UX-1")]
    public async Task In_British_Summer_Time_DTSTART_and_DTEND_stay_in_UTC_not_London_time()
    {
        var summer = new DateTimeOffset(2027, 6, 15, 9, 0, 0, TimeSpan.Zero);

        var ics = await OwnersInviteAsync(7, "Gorse Court", builder => builder.From(summer, summer.AddMinutes(90)));

        Assert.Equal("20270615T090000Z", ics.EventValue("DTSTART"));
        Assert.Equal("20270615T103000Z", ics.EventValue("DTEND"));
    }

    [Fact]
    [Trait("Rule", "BOOK-8")]
    public async Task SUMMARY_is_the_title_then_the_resource_name()
    {
        var ics = await OwnersInviteAsync(8, "Hazel Court", builder => builder.WithTitle("Quarterly supplier review"));

        Assert.Equal($"Quarterly supplier review {Dot} Hazel Court", ics.EventValue("SUMMARY"));
    }

    [Fact]
    [Trait("Rule", "BOOK-8")]
    public async Task SUMMARY_of_a_booking_with_no_title_is_just_the_resource_name()
    {
        var ics = await OwnersInviteAsync(9, "Holly Court", builder => builder.WithoutTitle());

        Assert.Equal("Holly Court", ics.EventValue("SUMMARY"));
    }

    [Fact]
    [Trait("Rule", "BOOK-8")]
    public async Task LOCATION_is_the_resource_name_then_its_location()
    {
        var ics = await OwnersInviteAsync(10, "Ivy Court", location: "Test floor 7");

        Assert.Equal("Ivy Court, Test floor 7", Ics.Unescape(ics.EventValue("LOCATION")));
    }

    [Fact]
    [Trait("Rule", "BOOK-8")]
    public async Task A_confirmed_booking_is_STATUS_CONFIRMED()
    {
        var ics = await OwnersInviteAsync(11, "Juniper Court");

        Assert.Equal("CONFIRMED", ics.EventValue("STATUS"));
    }

    [Fact]
    [Trait("Rule", "BOOK-8")]
    [Trait("Rule", "CON-9")]
    public async Task A_pending_booking_is_STATUS_TENTATIVE()
    {
        var ics = await OwnersInviteAsync(12, "Kauri Court", builder => builder.WithStatus("Pending"));

        Assert.Equal("TENTATIVE", ics.EventValue("STATUS"));
    }

    [Fact]
    [Trait("Rule", "BOOK-8")]
    [Trait("Rule", "BOOK-4")]
    public async Task A_cancelled_booking_is_STATUS_CANCELLED()
    {
        var member = await factory.SharedMemberAsync();

        var ics = await OwnersInviteAsync(
            13, "Larch Court", builder => builder.Cancelled(member.User.Id, TestClock.Now.AddHours(-1), "Plans changed"));

        Assert.Equal("CANCELLED", ics.EventValue("STATUS"));
    }

    [Fact]
    [Trait("Rule", "BOOK-8")]
    [Trait("Rule", "BOOK-7")]
    public async Task A_released_booking_is_STATUS_CANCELLED()
    {
        var ics = await OwnersInviteAsync(14, "Maple Court", builder => builder.WithStatus("Released"));

        Assert.Equal("CANCELLED", ics.EventValue("STATUS"));
    }

    [Fact]
    [Trait("Rule", "BOOK-8")]
    [Trait("Rule", "CON-9")]
    public async Task A_rejected_booking_is_STATUS_CANCELLED()
    {
        var ics = await OwnersInviteAsync(15, "Nikau Court", builder => builder.WithStatus("Rejected"));

        Assert.Equal("CANCELLED", ics.EventValue("STATUS"));
    }

    [Fact]
    [Trait("Rule", "BOOK-8")]
    public async Task Text_in_SUMMARY_is_escaped_per_RFC_5545()
    {
        var ics = await OwnersInviteAsync(16, "Oak Court", builder => builder.WithTitle("Budget, Q1; plan\\draft\nday two"));

        Assert.Equal($"Budget\\, Q1\\; plan\\\\draft\\nday two {Dot} Oak Court", ics.EventValue("SUMMARY"));
    }

    [Fact]
    [Trait("Rule", "BOOK-8")]
    public async Task Text_in_LOCATION_is_escaped_per_RFC_5545()
    {
        var ics = await OwnersInviteAsync(17, "Poplar Court", location: "Floor 4; east wing");

        var raw = ics.EventValue("LOCATION");
        Assert.Contains("Floor 4\\; east wing", raw, StringComparison.Ordinal);
        Assert.Equal("Poplar Court, Floor 4; east wing", Ics.Unescape(raw));
    }

    [Fact]
    [Trait("Rule", "BOOK-8")]
    public async Task A_long_SUMMARY_is_folded_at_75_octets_and_unfolds_to_the_whole_text()
    {
        const string title = "Cross-team planning for the spring release with the delivery leads, the support desk and finance";

        var ics = await OwnersInviteAsync(18, "Quince Court", builder => builder.WithTitle(title));

        Assert.Equal($"{title.Replace(",", "\\,", StringComparison.Ordinal)} {Dot} Quince Court", ics.EventValue("SUMMARY"));
        Assert.All(ics.PhysicalLineOctets, octets => Assert.True(octets <= 75, $"A content line of {octets} octets is not folded at 75."));
        Assert.True(ics.FoldCount > 0, "A SUMMARY over 75 octets must be folded onto a continuation line (RFC 5545 3.1).");
    }

    [Fact]
    [Trait("Rule", "BOOK-8")]
    [Trait("Rule", "BOOK-4")]
    public async Task Another_members_booking_is_403_BOOK_4()
    {
        var member = await factory.SharedMemberAsync();
        var other = await BookingApi.InsertMemberAsync(factory, Ct);
        var (_, booking) = await BookedAsync(19, "Rata Court", other.Id);

        var response = await InviteAsync(member.Client, booking.Id);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.Forbidden, "BOOK-4", Ct);
        Problem.AssertWords(
            problem,
            "Not allowed",
            "This booking belongs to someone else, so only its booker or an admin can download the invite for it. Sign in as the booker, or as an Admin.");
    }

    [Fact]
    [Trait("Rule", "BOOK-8")]
    public async Task An_admin_may_download_another_users_invite_200()
    {
        var admin = await factory.SharedAdminAsync();
        var other = await BookingApi.InsertMemberAsync(factory, Ct);
        var (_, booking) = await BookedAsync(20, "Sycamore Court", other.Id, builder => builder.WithTitle("Board prep"));

        var response = await InviteAsync(admin.Client, booking.Id);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/calendar", response.Content.Headers.ContentType?.MediaType);
        var ics = Ics.Read(await response.Content.ReadAsByteArrayAsync(Ct));
        Assert.Equal($"{booking.Id}@aries-bookings", ics.EventValue("UID"));
        Assert.Equal($"Board prep {Dot} Sycamore Court", ics.EventValue("SUMMARY"));
    }

    [Fact]
    [Trait("Rule", "BOOK-8")]
    [Trait("Rule", "RES-5")]
    public async Task A_block_has_no_invite_404()
    {
        var admin = await factory.SharedAdminAsync();
        var room = await BookingApi.InsertRoomAsync(factory, Id(21), "Tawa Court", 6, null, Ct);
        var block = new TestBookingBuilder().WithId(Id(21)).OnResource(room.Id).From(Tomorrow10, Tomorrow10.AddHours(3))
            .AsBlock(admin.User.Id, "Refit: new carpet").Build();
        await BookingRows.InsertAsync(factory, block, Ct);

        var response = await InviteAsync(admin.Client, block.Id);

        var problem = await Problem.AssertAsync(response, HttpStatusCode.NotFound, Ct);
        Assert.False(string.IsNullOrWhiteSpace(Json.String(problem, "ruleId")), "The 404 names its rule (C2.4).");
        Assert.Equal("BOOK-8", Json.String(problem, "ruleId"));
        Assert.Equal("/problems/book-8", Json.String(problem, "type"));
    }

    /// <summary>F8/4: Admin <paramref name="maker"/>'s Block on a room of the test's own, tomorrow 10:00–13:00 London.</summary>
    private async Task<TestBooking> BlockAsync(int n, string roomName, Guid maker)
    {
        var room = await BookingApi.InsertRoomAsync(factory, Id(n), roomName, 6, null, Ct);
        var block = new TestBookingBuilder().WithId(Id(n)).OnResource(room.Id).From(Tomorrow10, Tomorrow10.AddHours(3))
            .AsBlock(maker, "Refit: new carpet").Build();
        await BookingRows.InsertAsync(factory, block, Ct);
        return block;
    }

    [Fact]
    [Trait("Rule", "BOOK-8")]
    [Trait("Rule", "RES-5")]
    public async Task A_member_asking_for_a_blocks_invite_is_404_BOOK_8_not_403_BOOK_4()
    {
        var admin = await factory.SharedAdminAsync();
        var member = await factory.SharedMemberAsync();
        var block = await BlockAsync(23, "Totara Court", admin.User.Id);

        var response = await InviteAsync(member.Client, block.Id);

        await Problem.AssertRuleAsync(response, HttpStatusCode.NotFound, "BOOK-8", Ct);
    }

    [Fact]
    [Trait("Rule", "BOOK-8")]
    [Trait("Rule", "RES-5")]
    public async Task An_admin_who_did_not_make_the_block_asking_for_its_invite_is_404_BOOK_8()
    {
        var maker = await factory.SharedAdminAsync();
        var otherAdmin = await factory.SignInAs(Domain.Users.Role.Admin);
        var block = await BlockAsync(24, "Tanekaha Court", maker.User.Id);

        var response = await InviteAsync(otherAdmin.Client, block.Id);

        await Problem.AssertRuleAsync(response, HttpStatusCode.NotFound, "BOOK-8", Ct);
    }

    [Fact]
    [Trait("Rule", "BOOK-8")]
    [Trait("Rule", "BOOK-4")]
    public async Task A_member_asking_for_an_unknown_bookings_invite_is_404_BOOK_4()
    {
        var member = await factory.SharedMemberAsync();

        var response = await InviteAsync(member.Client, Id(97));

        await Problem.AssertRuleAsync(response, HttpStatusCode.NotFound, "BOOK-4", Ct);
    }

    [Fact]
    [Trait("Rule", "BOOK-8")]
    public async Task An_unknown_booking_has_no_invite_404()
    {
        var admin = await factory.SharedAdminAsync();

        var response = await InviteAsync(admin.Client, Id(99));

        var problem = await Problem.AssertAsync(response, HttpStatusCode.NotFound, Ct);
        Assert.False(string.IsNullOrWhiteSpace(Json.String(problem, "ruleId")), "The 404 names its rule (C2.4).");
        Assert.Equal("BOOK-4", Json.String(problem, "ruleId"));
    }

    [Fact]
    [Trait("Rule", "BOOK-8")]
    [Trait("Rule", "AUDIT-1")]
    public async Task Downloading_an_invite_writes_nothing()
    {
        var member = await factory.SharedMemberAsync();
        var (_, booking) = await BookedAsync(22, "Ulmus Court", member.User.Id);
        var entriesBefore = await AuditRows.CountAsync(factory, Ct);

        var response = await InviteAsync(member.Client, booking.Id);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(entriesBefore, await AuditRows.CountAsync(factory, Ct));
        Assert.Equal("Confirmed", await BookingRows.StatusAsync(factory, booking.Id, Ct));
    }

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task An_invite_without_a_token_is_401_USER_2()
    {
        var response = await InviteAsync(factory.CreateClient(), Id(98));

        await Problem.AssertRuleAsync(response, HttpStatusCode.Unauthorized, "USER-2", Ct, "/problems/unauthenticated");
    }

    /// <summary>The owner's 200 invite body, as the octets the API sent, for a booking of the test's own.</summary>
    private async Task<byte[]> OwnersInviteBodyAsync(int n, string roomName, Func<TestBookingBuilder, TestBookingBuilder>? shape = null, string location = "Test floor 3")
    {
        var member = await factory.SharedMemberAsync();
        var (_, booking) = await BookedAsync(n, roomName, member.User.Id, shape, location);
        var response = await InviteAsync(member.Client, booking.Id);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return await response.Content.ReadAsByteArrayAsync(Ct);
    }

    /// <summary>
    /// Bug 3, item 12: the body still reads as one calendar holding one event, with CRLF lines only, and the character
    /// appears nowhere in it raw (a reader would take VT, FF, NEL, U+2028 or U+2029 as a break or reject the file).
    /// </summary>
    private static Ics AssertNoRawControl(byte[] body, char control)
    {
        var text = Encoding.UTF8.GetString(body);
        Assert.False(
            text.Contains(control, StringComparison.Ordinal),
            $"U+{(int)control:X4} appears raw in the invite; RFC 5545 TEXT carries no control character.");
        var ics = Ics.Read(body);
        ics.AssertCrlfOnly();
        Assert.Single(ics.Lines, line => line == "BEGIN:VCALENDAR");
        Assert.Single(ics.Lines, line => line == "BEGIN:VEVENT");
        Assert.Single(ics.Lines, line => line == "END:VEVENT");
        Assert.Equal("END:VCALENDAR", ics.Lines[^1]);
        return ics;
    }

    [Theory]
    [Trait("Rule", "BOOK-8")]
    [InlineData(101, 0x000B)]
    [InlineData(102, 0x000C)]
    [InlineData(103, 0x0085)]
    [InlineData(104, 0x2028)]
    [InlineData(105, 0x2029)]
    public async Task A_control_character_in_the_title_never_reaches_SUMMARY_raw_and_the_invite_stays_one_VEVENT(int n, int codePoint)
    {
        var control = (char)codePoint;

        var body = await OwnersInviteBodyAsync(n, $"Tansy Court {n}", builder => builder.WithTitle($"Stand-up{control}notes"));

        var summary = AssertNoRawControl(body, control).EventValue("SUMMARY");
        Assert.StartsWith("Stand-up", summary, StringComparison.Ordinal);
        Assert.EndsWith($"notes {Dot} Tansy Court {n}", summary, StringComparison.Ordinal);
    }

    [Theory]
    [Trait("Rule", "BOOK-8")]
    [InlineData(111, 0x000B)]
    [InlineData(112, 0x000C)]
    [InlineData(113, 0x0085)]
    [InlineData(114, 0x2028)]
    [InlineData(115, 0x2029)]
    public async Task A_control_character_in_the_location_never_reaches_LOCATION_raw_and_the_invite_stays_one_VEVENT(int n, int codePoint)
    {
        var control = (char)codePoint;

        var body = await OwnersInviteBodyAsync(n, $"Teasel Court {n}", location: $"Floor 2{control}east wing");

        var location = Ics.Unescape(AssertNoRawControl(body, control).EventValue("LOCATION"));
        Assert.StartsWith($"Teasel Court {n}, Floor 2", location, StringComparison.Ordinal);
        Assert.EndsWith("east wing", location, StringComparison.Ordinal);
    }

    /// <summary>
    /// "SUMMARY:" is 8 octets; 66 letters take the line to 74, so the next character's octets would run from 75 past the
    /// 75-octet limit: the fold goes before the character, never inside it (RFC 5545 3.1).
    /// </summary>
    [Theory]
    [Trait("Rule", "BOOK-8")]
    [InlineData(121, "é")]
    [InlineData(122, "🌿")]
    public async Task A_multi_octet_character_on_the_75_octet_boundary_is_never_split_by_the_fold(int n, string character)
    {
        var title = new string('a', 66) + character + " herb planning";

        var body = await OwnersInviteBodyAsync(n, $"Thyme Court {n}", builder => builder.WithTitle(title));

        var strict = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);
        var start = 0;
        foreach (var octets in Ics.Read(body).PhysicalLineOctets)
        {
            var line = body.AsSpan(start, octets).ToArray();
            Assert.True(octets <= 75, $"A content line of {octets} octets is not folded at 75.");
            var decoded = Record.Exception(() => strict.GetString(line));
            Assert.True(decoded is null, $"A physical line ending at octet {start + octets} splits a UTF-8 character: {decoded?.Message}");
            start += octets + 2;
        }

        Assert.Equal($"{title} {Dot} Thyme Court {n}", Ics.Read(body).EventValue("SUMMARY"));
    }

    /// <summary>
    /// An RFC 5545 body: its physical lines (octets each, CRLF excluded), how many folds it has, and its content lines
    /// unfolded at the octet level (a CRLF followed by a space or a tab removed before UTF-8 decoding, so a fold inside a
    /// multi-octet character still unfolds to the right text; RFC 5545 3.1).
    /// </summary>
    private sealed class Ics
    {
        private readonly byte[] body;

        private Ics(byte[] body, IReadOnlyList<int> physicalLineOctets, int foldCount, IReadOnlyList<string> lines)
        {
            this.body = body;
            PhysicalLineOctets = physicalLineOctets;
            FoldCount = foldCount;
            Lines = lines;
        }

        public IReadOnlyList<int> PhysicalLineOctets { get; }

        public int FoldCount { get; }

        public IReadOnlyList<string> Lines { get; }

        public static Ics Read(byte[] body)
        {
            Assert.NotEmpty(body);
            var octets = new List<int>();
            var unfolded = new List<byte>();
            var folds = 0;
            var lineLength = 0;
            for (var i = 0; i < body.Length; i++)
            {
                if (body[i] == '\r' && i + 1 < body.Length && body[i + 1] == '\n')
                {
                    octets.Add(lineLength);
                    lineLength = 0;
                    if (i + 2 < body.Length && body[i + 2] is (byte)' ' or (byte)'\t')
                    {
                        folds++;
                        i += 2;
                        lineLength = 1;
                        continue;
                    }

                    unfolded.Add((byte)'\r');
                    unfolded.Add((byte)'\n');
                    i++;
                    continue;
                }

                unfolded.Add(body[i]);
                lineLength++;
            }

            if (lineLength > 0)
            {
                octets.Add(lineLength);
            }

            var text = Encoding.UTF8.GetString([.. unfolded]);
            var lines = text.Split("\r\n").ToList();
            if (lines.Count > 0 && lines[^1].Length == 0)
            {
                lines.RemoveAt(lines.Count - 1);
            }

            Assert.NotEmpty(lines);
            return new Ics(body, octets, folds, lines);
        }

        /// <summary>RFC 5545's TEXT unescaping: <c>\\</c>, <c>\;</c>, <c>\,</c>, <c>\n</c> or <c>\N</c>.</summary>
        public static string Unescape(string value)
        {
            var text = new StringBuilder();
            for (var i = 0; i < value.Length; i++)
            {
                if (value[i] == '\\' && i + 1 < value.Length)
                {
                    var next = value[++i];
                    text.Append(next is 'n' or 'N' ? '\n' : next);
                    continue;
                }

                text.Append(value[i]);
            }

            return text.ToString();
        }

        /// <summary>Every line break is CRLF (no bare LF, no bare CR) and the body ends with one.</summary>
        public void AssertCrlfOnly()
        {
            for (var i = 0; i < body.Length; i++)
            {
                if (body[i] == '\n')
                {
                    Assert.True(i > 0 && body[i - 1] == '\r', $"A bare LF at octet {i}: RFC 5545 lines end in CRLF.");
                }

                if (body[i] == '\r')
                {
                    Assert.True(i + 1 < body.Length && body[i + 1] == '\n', $"A bare CR at octet {i}: RFC 5545 lines end in CRLF.");
                }
            }

            Assert.True(body.Length >= 2 && body[^2] == '\r' && body[^1] == '\n', "The body's last line ends in CRLF.");
        }

        /// <summary>The value of the one <c>NAME:value</c> line outside the VEVENT.</summary>
        public string CalendarValue(string name) => ValueIn(Lines.TakeWhile(line => line != "BEGIN:VEVENT"), name, "VCALENDAR");

        /// <summary>The value of the one <c>NAME:value</c> line inside the VEVENT.</summary>
        public string EventValue(string name) =>
            ValueIn(Lines.SkipWhile(line => line != "BEGIN:VEVENT").TakeWhile(line => line != "END:VEVENT"), name, "VEVENT");

        private static string ValueIn(IEnumerable<string> lines, string name, string component)
        {
            var matches = lines.Where(line => line.StartsWith(name + ":", StringComparison.Ordinal)).ToList();
            Assert.True(matches.Count == 1, $"Expected one {name}: line in the {component}, found {matches.Count}.");
            return matches[0][(name.Length + 1)..];
        }
    }
}
