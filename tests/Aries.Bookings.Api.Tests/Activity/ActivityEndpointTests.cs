using System.Net;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Activity;

/// <summary>
/// <c>GET /api/activity-entries?userId=&amp;entityType=&amp;entityId=&amp;action=&amp;channel=&amp;from=&amp;to=&amp;page=&amp;pageSize=</c>
/// on real Postgres (AUDIT-2, API-4; api-contract C8.8, C9; data-model C8). Newest first, paged; <c>from</c> and
/// <c>to</c> are London dates, inclusive. A Member reads their own entries (as actor or on whose behalf), and another
/// <c>userId</c> is 403. The class's history is written by SQL, all in November 2026 (GMT) but two in June (BST), so a
/// query bounded to 1–22 Nov sees exactly <see cref="History"/>'s six entries whatever else the class writes later.
/// </summary>
public sealed class ActivityEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const int Class = 83;
    private const string November = "from=2026-11-01&to=2026-11-22";

    private static readonly SemaphoreSlim SeedGate = new(1, 1);
    private static World? world;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Guid Id(int n) => BookingApi.Id(Class, n);

    private static DateTimeOffset At(int month, int day, int hour, int minute = 0) => new(2026, month, day, hour, minute, 0, TimeSpan.Zero);

    /// <summary>The class's entries by name, with their ids once inserted.</summary>
    private sealed record History(long E1, long E2, long E3, long E4, long E5, long E6, long June2230, long June2330);

    private sealed record World(
        ApiFactory Factory, SignedInUser Admin, SignedInUser Member, TestUser Other, TestResource Larch, TestResource Rowan,
        Guid B1, Guid B2, Guid B3, History History);

    /// <summary>
    /// June: two entries by Other at 15 Jun 22:30Z (London 23:30 on the 15th) and 23:30Z (London 00:30 on the 16th).
    /// November: e1 Member creates B1 on Larch (2 Nov, Ui); e2 Other creates B2 on Rowan (3 Nov, Api); e3 the admin creates
    /// B3 on Larch for Member (5 Nov 23:30, Ui); e4 the admin cancels B2 "Client postponed" (6 Nov 00:00, Ui); e5 the
    /// admin updates Larch (10 Nov, Api); e6 the system releases B1 (12 Nov, System, no actor).
    /// </summary>
    private async Task<World> WorldAsync()
    {
        await SeedGate.WaitAsync(Ct);
        try
        {
            if (world?.Factory == factory)
            {
                return world;
            }

            await factory.AssertTableExistsAsync("audit_entries", Ct);
            var admin = await factory.SharedAdminAsync();
            var member = await factory.SharedMemberAsync();
            var other = await BookingApi.InsertMemberAsync(factory, Ct);
            var larch = await BookingApi.InsertRoomAsync(factory, Id(1), "Activity Larch", 6, null, Ct);
            var rowan = await BookingApi.InsertRoomAsync(factory, Id(2), "Activity Rowan", 8, null, Ct);
            Guid b1 = Id(11), b2 = Id(12), b3 = Id(13), b4 = Id(14), b5 = Id(15);
            (string, string?, string?)[] created = [("status", null, "Confirmed")];

            async Task<long> InsertAsync(
                DateTimeOffset at, Guid? actor, Guid? onBehalfOf, string channel, string action, string entityType, Guid entityId, Guid? resourceId,
                (string, string?, string?)[] changes, string? reason) =>
                await AuditEntryRows.InsertAsync(
                    factory, new AuditEntryRow(at, actor, onBehalfOf, channel, action, entityType, entityId, resourceId, changes, reason), Ct);

            var june2230 = await InsertAsync(At(6, 15, 22, 30), other.Id, null, "Api", "booking.created", "Booking", b4, rowan.Id, created, null);
            var june2330 = await InsertAsync(At(6, 15, 23, 30), other.Id, null, "Api", "booking.created", "Booking", b5, rowan.Id, created, null);
            var e1 = await InsertAsync(At(11, 2, 9), member.User.Id, null, "Ui", "booking.created", "Booking", b1, larch.Id, created, null);
            var e2 = await InsertAsync(At(11, 3, 10), other.Id, null, "Api", "booking.created", "Booking", b2, rowan.Id, created, null);
            var e3 = await InsertAsync(At(11, 5, 23, 30), admin.User.Id, member.User.Id, "Ui", "booking.created", "Booking", b3, larch.Id, created, null);
            var e4 = await InsertAsync(
                At(11, 6, 0), admin.User.Id, null, "Ui", "booking.cancelled", "Booking", b2, rowan.Id, [("status", "Confirmed", "Cancelled")], "Client postponed");
            var e5 = await InsertAsync(
                At(11, 10, 8), admin.User.Id, null, "Api", "resource.updated", "Resource", larch.Id, larch.Id,
                [("name", "Activity Larch Old", "Activity Larch")], null);
            var e6 = await InsertAsync(At(11, 12, 12), null, null, "System", "booking.released", "Booking", b1, larch.Id, [("status", "Confirmed", "Released")], null);

            world = new World(factory, admin, member, other, larch, rowan, b1, b2, b3, new History(e1, e2, e3, e4, e5, e6, june2230, june2330));
            return world;
        }
        finally
        {
            SeedGate.Release();
        }
    }

    private static string Query(string filters) => $"{ActivityApi.Path}?{filters}";

    private static IReadOnlyList<long> Ids(WireActivityPage page) => [.. page.Items.Select(entry => entry.Id)];

    [Fact]
    [Trait("Rule", "AUDIT-2")]
    public async Task An_admin_lists_Novembers_entries_newest_first()
    {
        var w = await WorldAsync();
        var h = w.History;

        var page = await ActivityApi.ReadAsync(w.Admin.Client, Query(November), Ct);

        Assert.Equal([h.E6, h.E5, h.E4, h.E3, h.E2, h.E1], Ids(page));
        Assert.Equal(6, page.TotalCount);
    }

    [Fact]
    [Trait("Rule", "AUDIT-2")]
    [Trait("Rule", "UTIL-2")]
    public async Task An_entry_reads_as_an_ActivityEntry_with_who_when_what_why_and_how()
    {
        var w = await WorldAsync();

        var page = await ActivityApi.ReadAsync(w.Admin.Client, Query(November), Ct);

        var cancelled = Assert.Single(page.Items, entry => entry.Id == w.History.E4);
        Assert.Equal(ActivityApi.EntryFields, cancelled.Fields.Order(StringComparer.Ordinal));
        Assert.Equal("2026-11-06T00:00:00Z", cancelled.At);
        Assert.Equal(w.Admin.User.Id, cancelled.ActorId);
        Assert.Equal(w.Admin.User.Name, cancelled.ActorName);
        Assert.Null(cancelled.OnBehalfOfId);
        Assert.Equal("booking.cancelled", cancelled.Action);
        Assert.Equal("Booking", cancelled.EntityType);
        Assert.Equal(w.B2, cancelled.EntityId);
        Assert.Equal([new WireChange("status", "Confirmed", "Cancelled")], cancelled.Changes);
        Assert.Equal("Client postponed", cancelled.Reason);
        Assert.Equal("Ui", cancelled.Channel);
        Assert.Null(cancelled.AssistantPrompt);
    }

    [Fact]
    [Trait("Rule", "AUDIT-2")]
    public async Task An_entry_made_on_someones_behalf_names_them_in_onBehalfOf()
    {
        var w = await WorldAsync();

        var page = await ActivityApi.ReadAsync(w.Admin.Client, Query(November), Ct);

        var forMember = Assert.Single(page.Items, entry => entry.Id == w.History.E3);
        Assert.Equal(w.Admin.User.Id, forMember.ActorId);
        Assert.Equal(w.Member.User.Id, forMember.OnBehalfOfId);
        Assert.Equal(w.Member.User.Name, forMember.OnBehalfOfName);
    }

    [Fact]
    [Trait("Rule", "AUDIT-2")]
    public async Task A_system_entry_has_no_actor_and_channel_System()
    {
        var w = await WorldAsync();

        var page = await ActivityApi.ReadAsync(w.Admin.Client, Query($"{November}&channel=System"), Ct);

        var released = Assert.Single(page.Items);
        Assert.Equal(w.History.E6, released.Id);
        Assert.Null(released.ActorId);
        Assert.Equal("System", released.Channel);
    }

    [Fact]
    [Trait("Rule", "AUDIT-2")]
    public async Task Filtering_by_userId_lists_that_users_entries_and_not_others()
    {
        var w = await WorldAsync();
        var h = w.History;

        var page = await ActivityApi.ReadAsync(w.Admin.Client, Query($"{November}&userId={w.Other.Id}"), Ct);

        Assert.Equal([h.E2], Ids(page));
    }

    [Fact]
    [Trait("Rule", "AUDIT-2")]
    public async Task Filtering_by_entityType_Resource_lists_the_resource_entries_only()
    {
        var w = await WorldAsync();

        var page = await ActivityApi.ReadAsync(w.Admin.Client, Query($"{November}&entityType=Resource"), Ct);

        Assert.Equal([w.History.E5], Ids(page));
    }

    [Fact]
    [Trait("Rule", "AUDIT-2")]
    [Trait("Rule", "UTIL-2")]
    public async Task Filtering_by_a_bookings_entityId_lists_its_history_newest_first()
    {
        var w = await WorldAsync();
        var h = w.History;

        var page = await ActivityApi.ReadAsync(w.Admin.Client, Query($"entityId={w.B2}"), Ct);

        Assert.Equal([h.E4, h.E2], Ids(page));
    }

    [Fact]
    [Trait("Rule", "AUDIT-2")]
    public async Task Filtering_by_action_lists_that_action_only()
    {
        var w = await WorldAsync();
        var h = w.History;

        var page = await ActivityApi.ReadAsync(w.Admin.Client, Query($"{November}&action=booking.created"), Ct);

        Assert.Equal([h.E3, h.E2, h.E1], Ids(page));
    }

    [Fact]
    [Trait("Rule", "AUDIT-2")]
    public async Task Filtering_by_channel_Api_lists_the_api_entries_only()
    {
        var w = await WorldAsync();
        var h = w.History;

        var page = await ActivityApi.ReadAsync(w.Admin.Client, Query($"{November}&channel=Api"), Ct);

        Assert.Equal([h.E5, h.E2], Ids(page));
    }

    [Fact]
    [Trait("Rule", "AUDIT-2")]
    public async Task A_one_day_range_holds_23_30_that_day_and_not_00_00_the_next()
    {
        var w = await WorldAsync();

        var fifth = await ActivityApi.ReadAsync(w.Admin.Client, Query("from=2026-11-05&to=2026-11-05"), Ct);
        var sixth = await ActivityApi.ReadAsync(w.Admin.Client, Query("from=2026-11-06&to=2026-11-06"), Ct);

        Assert.Equal([w.History.E3], Ids(fifth));
        Assert.Equal([w.History.E4], Ids(sixth));
    }

    [Fact]
    [Trait("Rule", "AUDIT-2")]
    public async Task In_BST_an_entry_at_23_30Z_belongs_to_the_next_London_date()
    {
        var w = await WorldAsync();

        var fifteenth = await ActivityApi.ReadAsync(w.Admin.Client, Query("from=2026-06-15&to=2026-06-15"), Ct);
        var sixteenth = await ActivityApi.ReadAsync(w.Admin.Client, Query("from=2026-06-16&to=2026-06-16"), Ct);

        Assert.Equal([w.History.June2230], Ids(fifteenth));
        Assert.Equal([w.History.June2330], Ids(sixteenth));
    }

    [Fact]
    [Trait("Rule", "AUDIT-2")]
    [Trait("Rule", "API-4")]
    public async Task Page_2_of_size_2_holds_the_third_and_fourth_newest_with_the_total()
    {
        var w = await WorldAsync();
        var h = w.History;

        var page = await ActivityApi.ReadAsync(w.Admin.Client, Query($"{November}&page=2&pageSize=2"), Ct);

        Assert.Equal([h.E4, h.E3], Ids(page));
        Assert.Equal(2, page.Page);
        Assert.Equal(2, page.PageSize);
        Assert.Equal(6, page.TotalCount);
    }

    [Fact]
    [Trait("Rule", "AUDIT-2")]
    [Trait("Rule", "API-4")]
    public async Task Without_paging_the_first_page_holds_25()
    {
        var w = await WorldAsync();

        var page = await ActivityApi.ReadAsync(w.Admin.Client, Query(November), Ct);

        Assert.Equal(1, page.Page);
        Assert.Equal(25, page.PageSize);
    }

    [Fact]
    [Trait("Rule", "API-4")]
    [Trait("Rule", "API-3")]
    public async Task A_pageSize_of_101_is_400_naming_pageSize_and_100_lists()
    {
        var w = await WorldAsync();

        var response = await w.Admin.Client.GetAsync(Query($"{November}&pageSize=101"), Ct);

        var errors = await Problem.AssertValidationAsync(response, Ct);
        Problem.AssertKeys(errors, "pageSize");
        Assert.Equal(100, (await ActivityApi.ReadAsync(w.Admin.Client, Query($"{November}&pageSize=100"), Ct)).PageSize);
    }

    [Fact]
    [Trait("Rule", "API-4")]
    [Trait("Rule", "API-3")]
    public async Task Page_0_is_400_naming_page()
    {
        var w = await WorldAsync();

        var response = await w.Admin.Client.GetAsync(Query($"{November}&page=0"), Ct);

        var errors = await Problem.AssertValidationAsync(response, Ct);
        Problem.AssertKeys(errors, "page");
    }

    [Fact]
    [Trait("Rule", "AUDIT-2")]
    [Trait("Rule", "API-3")]
    public async Task An_unknown_channel_is_400_naming_channel()
    {
        var w = await WorldAsync();

        var response = await w.Admin.Client.GetAsync(Query("channel=Fax"), Ct);

        var errors = await Problem.AssertValidationAsync(response, Ct);
        Problem.AssertKeys(errors, "channel");
    }

    [Fact]
    [Trait("Rule", "AUDIT-2")]
    [Trait("Rule", "API-3")]
    public async Task An_entityType_data_model_C8_does_not_list_is_400_naming_entityType()
    {
        var w = await WorldAsync();

        var response = await w.Admin.Client.GetAsync(Query("entityType=Invoice"), Ct);

        var errors = await Problem.AssertValidationAsync(response, Ct);
        Problem.AssertKeys(errors, "entityType");
    }

    [Fact]
    [Trait("Rule", "AUDIT-2")]
    [Trait("Rule", "API-3")]
    public async Task A_from_date_not_in_YYYY_MM_DD_form_is_400_naming_from()
    {
        var w = await WorldAsync();

        var response = await w.Admin.Client.GetAsync(Query("from=05/11/2026"), Ct);

        var errors = await Problem.AssertValidationAsync(response, Ct);
        Problem.AssertKeys(errors, "from");
    }

    [Fact]
    [Trait("Rule", "AUDIT-2")]
    [Trait("Rule", "API-3")]
    public async Task An_unknown_query_parameter_is_400_naming_it()
    {
        var w = await WorldAsync();

        var response = await w.Admin.Client.GetAsync(Query("colour=red"), Ct);

        var errors = await Problem.AssertValidationAsync(response, Ct);
        Problem.AssertKeys(errors, "colour");
    }

    [Fact]
    [Trait("Rule", "AUDIT-2")]
    public async Task A_Member_reads_only_their_own_entries_and_those_made_on_their_behalf()
    {
        var w = await WorldAsync();
        var h = w.History;

        var page = await ActivityApi.ReadAsync(w.Member.Client, Query(November), Ct);

        Assert.Equal([h.E3, h.E1], Ids(page));
        Assert.Equal(2, page.TotalCount);
    }

    [Fact]
    [Trait("Rule", "AUDIT-2")]
    public async Task A_Member_naming_their_own_userId_reads_the_same_entries()
    {
        var w = await WorldAsync();
        var h = w.History;

        var page = await ActivityApi.ReadAsync(w.Member.Client, Query($"{November}&userId={w.Member.User.Id}"), Ct);

        Assert.Equal([h.E3, h.E1], Ids(page));
    }

    [Fact]
    [Trait("Rule", "AUDIT-2")]
    public async Task A_Member_asking_for_another_users_entries_is_403_AUDIT_2()
    {
        var w = await WorldAsync();

        var response = await w.Member.Client.GetAsync(Query($"userId={w.Other.Id}"), Ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.Forbidden, "AUDIT-2", Ct);
        Assert.False(string.IsNullOrWhiteSpace(Json.String(problem, "detail")), "The 403 says what went wrong and how to fix it (C2.4).");
        Assert.Equal(HttpStatusCode.OK, (await w.Member.Client.GetAsync(Query(November), Ct)).StatusCode);
    }

    [Fact]
    [Trait("Rule", "AUDIT-2")]
    [Trait("Rule", "USER-2")]
    public async Task Activity_without_a_token_is_401_USER_2_and_signed_in_is_200()
    {
        var w = await WorldAsync();

        var response = await factory.CreateClient().GetAsync(ActivityApi.Path, Ct);

        await Problem.AssertRuleAsync(response, HttpStatusCode.Unauthorized, "USER-2", Ct, type: "/problems/unauthenticated");
        Assert.Equal(HttpStatusCode.OK, (await w.Admin.Client.GetAsync(ActivityApi.Path, Ct)).StatusCode);
    }

    [Fact]
    [Trait("Rule", "AUDIT-2")]
    [Trait("Rule", "AUDIT-1")]
    public async Task Reading_activity_writes_no_activity_entry()
    {
        var w = await WorldAsync();
        var before = await AuditRows.CountAsync(factory, Ct);

        await ActivityApi.ReadAsync(w.Admin.Client, Query(November), Ct);

        Assert.Equal(before, await AuditRows.CountAsync(factory, Ct));
    }

    /// <summary>
    /// UTIL-2's "cancelled ones with who and why" through the real write: an admin cancels a Member's booking with a
    /// reason, and the booking's own history (<c>entityId</c> = the booking, as a booking page links, C8.8) shows the
    /// cancellation with the admin, the reason, the API's clock and the status change.
    /// </summary>
    [Fact]
    [Trait("Rule", "UTIL-2")]
    [Trait("Rule", "AUDIT-2")]
    [Trait("Rule", "BOOK-4")]
    public async Task A_booking_cancelled_by_an_admin_shows_in_its_history_with_who_and_why()
    {
        var w = await WorldAsync();
        var booking = new TestBookingBuilder().WithId(Id(31)).OnResource(w.Rowan.Id).For(w.Member.User.Id).WithTitle("Supplier visit").Build();
        await BookingRows.InsertAsync(factory, booking, Ct);

        var cancel = await Http.PostAsync(w.Admin.Client, $"/api/bookings/{booking.Id}/cancellation", new { reason = "Room needed for interviews" }, Ct);
        Assert.Equal(HttpStatusCode.OK, cancel.StatusCode);

        var page = await ActivityApi.ReadAsync(w.Admin.Client, Query($"entityId={booking.Id}"), Ct);

        var entry = Assert.Single(page.Items, item => item.Action == "booking.cancelled");
        Assert.Equal(w.Admin.User.Id, entry.ActorId);
        Assert.Equal(w.Admin.User.Name, entry.ActorName);
        Assert.Equal("Room needed for interviews", entry.Reason);
        Assert.Equal("2026-11-24T09:00:00Z", entry.At);
        Assert.Equal("Api", entry.Channel);
        Assert.Equal("Booking", entry.EntityType);
        Assert.Equal(booking.Id, entry.EntityId);
        Assert.Contains(new WireChange("status", "Confirmed", "Cancelled"), entry.Changes);
    }

    /// <summary>
    /// A room's own constraint change found from the room (data-model C8 since F5/6): its <c>constraint.set</c> entry's
    /// <c>entityId</c> is the <c>constraints</c> row's id and its <c>resource_id</c> the room. C8.8 has a resource page link
    /// here with <c>entityId</c> = the resource, so that link must find the room's constraint changes too.
    /// </summary>
    [Fact]
    [Trait("Rule", "AUDIT-2")]
    [Trait("Rule", "CON-1")]
    public async Task A_rooms_own_constraint_change_is_found_from_the_rooms_page_link()
    {
        var w = await WorldAsync();
        var room = await BookingApi.InsertRoomAsync(factory, Id(3), "Activity Cedar", 6, null, Ct);

        var put = await Http.PutAsync(w.Admin.Client, ConstraintApi.ResourcePath(room.Id), new WireConstraintSet(MaxDurationMinutes: 150).Body(), Ct);
        Assert.Equal(HttpStatusCode.OK, put.StatusCode);
        var row = await ConstraintRows.IdForResourceAsync(factory, room.Id, "MaxDuration", Ct);
        Assert.NotNull(row);

        var page = await ActivityApi.ReadAsync(w.Admin.Client, Query($"entityId={room.Id}"), Ct);

        var entry = Assert.Single(page.Items, item => item.Action == "constraint.set");
        Assert.Equal("Constraint", entry.EntityType);
        Assert.Equal(row.Value, entry.EntityId);
        Assert.Equal(w.Admin.User.Id, entry.ActorId);
        Assert.DoesNotContain(page.Items, item => item.EntityId == w.B1 || item.EntityId == w.B2);
    }

    [Fact]
    [Trait("Rule", "AUDIT-2")]
    public async Task A_rooms_page_link_does_not_list_another_rooms_history()
    {
        var w = await WorldAsync();
        var h = w.History;

        var page = await ActivityApi.ReadAsync(w.Admin.Client, Query($"{November}&entityId={w.Larch.Id}"), Ct);

        Assert.Contains(h.E5, Ids(page));
        Assert.DoesNotContain(h.E2, Ids(page));
        Assert.DoesNotContain(h.E4, Ids(page));
    }

    [Fact]
    [Trait("Rule", "AUDIT-2")]
    public async Task An_admin_reads_a_members_activity_but_a_member_cannot_read_the_admins()
    {
        var w = await WorldAsync();
        var h = w.History;

        var forAdmin = await ActivityApi.ReadAsync(w.Admin.Client, Query($"{November}&userId={w.Member.User.Id}"), Ct);
        var refused = await w.Member.Client.GetAsync(Query($"userId={w.Admin.User.Id}"), Ct);

        Assert.Contains(h.E1, Ids(forAdmin));
        Assert.DoesNotContain(h.E2, Ids(forAdmin));
        await Problem.AssertRuleAsync(refused, HttpStatusCode.Forbidden, "AUDIT-2", Ct);
    }
}
