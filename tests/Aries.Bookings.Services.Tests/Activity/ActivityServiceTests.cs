using Aries.Bookings.Domain.Audit;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Users;
using Aries.Bookings.Services.Tests.Builders;
using Aries.Bookings.Services.Tests.Fakes;
using Aries.Bookings.Services.Tests.Support;

namespace Aries.Bookings.Services.Tests.Activity;

/// <summary>
/// The activity read (AUDIT-2, api-contract C8.8, data-model C8): an admin's filters reach the store exactly as sent
/// (user, entity type, entity id, action, channel, London dates, page); a Member reads only their own entries, and
/// another <c>userId</c> is <c>Forbidden</c> with nothing read. The store's page (newest first, paged in the database)
/// comes back as it is.
/// </summary>
public sealed class ActivityServiceTests
{
    private static readonly Guid BookingId = new("0193b2c0-0000-7000-8000-000000000681");

    private static readonly Actor Admin = new(ServiceHarness.AdminId, Role.Admin, Channel.Ui, null);

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static ActivityEntryView Entry(long id, DateTimeOffset at) => new(
        id,
        new AuditEntry(
            at, BookingPeople.MemberId, null, Channel.Ui, "booking.cancelled", "Booking", BookingId, null, null,
            [new FieldChange("status", "Confirmed", "Cancelled")], "Client postponed", null),
        new UserSummary(BookingPeople.MemberId, "Rowan Pike"),
        null,
        "Larch",
        null);

    /// <summary>Three entries, newest first, as the store answers page 1 of 3 with 2 more on later pages.</summary>
    private static Page<ActivityEntryView> StorePage() => new(
        [
            Entry(43, new DateTimeOffset(2026, 11, 23, 15, 0, 0, TimeSpan.Zero)),
            Entry(42, new DateTimeOffset(2026, 11, 23, 11, 0, 0, TimeSpan.Zero)),
            Entry(41, new DateTimeOffset(2026, 11, 20, 9, 30, 0, TimeSpan.Zero)),
        ],
        1,
        3,
        5);

    private static ActivityQuery Query(Guid? userId = null) => new(userId, null, null, null, null, null, null, 1, 25);

    [Fact]
    [Trait("Rule", "AUDIT-2")]
    [Trait("Rule", "API-4")]
    public async Task An_admins_filters_reach_the_store_exactly_as_sent()
    {
        var store = new FakeActivityRepository(StorePage());
        var query = new ActivityQuery(
            BookingPeople.OtherMemberId, "Booking", BookingId, "booking.cancelled", Channel.Ui,
            new DateOnly(2026, 11, 2), new DateOnly(2026, 11, 22), 2, 10);

        var result = await new ActivityService(store).ListAsync(Admin, query, Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal(query, Assert.Single(store.Queries));
    }

    [Fact]
    [Trait("Rule", "AUDIT-2")]
    public async Task An_admin_with_no_userId_reads_everyones_entries()
    {
        var store = new FakeActivityRepository(StorePage());

        var result = await new ActivityService(store).ListAsync(Admin, Query(), Ct);

        Assert.True(result.IsSuccess);
        Assert.Null(Assert.Single(store.Queries).UserId);
    }

    [Fact]
    [Trait("Rule", "AUDIT-2")]
    [Trait("Rule", "API-4")]
    public async Task The_stores_page_comes_back_newest_first_with_its_page_size_and_total()
    {
        var store = new FakeActivityRepository(StorePage());

        var result = await new ActivityService(store).ListAsync(Admin, Query(), Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal([43L, 42L, 41L], result.Value.Items.Select(view => view.Id));
        Assert.Equal(1, result.Value.PageNumber);
        Assert.Equal(3, result.Value.PageSize);
        Assert.Equal(5, result.Value.TotalCount);
    }

    [Fact]
    [Trait("Rule", "AUDIT-2")]
    public async Task A_Member_with_no_userId_reads_only_their_own_entries()
    {
        var store = new FakeActivityRepository(StorePage());

        var result = await new ActivityService(store).ListAsync(BookingPeople.Member, Query(), Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal(BookingPeople.MemberId, Assert.Single(store.Queries).UserId);
    }

    [Fact]
    [Trait("Rule", "AUDIT-2")]
    public async Task A_Member_keeps_their_other_filters_while_reading_only_their_own_entries()
    {
        var store = new FakeActivityRepository(StorePage());
        var query = new ActivityQuery(null, "Booking", BookingId, "booking.created", Channel.Api, new DateOnly(2026, 11, 1), null, 3, 5);

        var result = await new ActivityService(store).ListAsync(BookingPeople.Member, query, Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal(query with { UserId = BookingPeople.MemberId }, Assert.Single(store.Queries));
    }

    [Fact]
    [Trait("Rule", "AUDIT-2")]
    public async Task A_Member_naming_their_own_userId_reads_their_entries()
    {
        var store = new FakeActivityRepository(StorePage());

        var result = await new ActivityService(store).ListAsync(BookingPeople.Member, Query(BookingPeople.MemberId), Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal(BookingPeople.MemberId, Assert.Single(store.Queries).UserId);
        Assert.Equal(5, result.Value.TotalCount);
    }

    [Fact]
    [Trait("Rule", "AUDIT-2")]
    public async Task A_Member_asking_for_another_users_entries_is_forbidden_by_AUDIT_2_and_nothing_is_read()
    {
        var store = new FakeActivityRepository(StorePage());

        var result = await new ActivityService(store).ListAsync(BookingPeople.Member, Query(BookingPeople.OtherMemberId), Ct);

        Assert.False(result.IsSuccess);
        var violation = Assert.Single(result.Violations);
        Assert.Equal("AUDIT-2", violation.RuleId);
        Assert.Equal(ViolationKind.Forbidden, violation.Kind);
        Assert.Empty(store.Queries);
    }
}
