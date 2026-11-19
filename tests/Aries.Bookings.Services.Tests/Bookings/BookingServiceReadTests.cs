using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Services.Tests.Builders;
using Aries.Bookings.Services.Tests.Support;
using static Aries.Bookings.Services.Tests.Bookings.BookingWorld;

namespace Aries.Bookings.Services.Tests.Bookings;

/// <summary>
/// <c>GET /api/bookings</c> and <c>GET /api/bookings/{id}</c> (BOOK-6, api-contract C8.6): a Member gets their own
/// only, upcoming and past; another <c>userId</c> is refused; an admin reads anyone's.
/// </summary>
public sealed class BookingServiceReadTests
{
    private static readonly Guid OthersBookingId = new("0193b2c0-0000-7000-8000-000000000814");

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static BookingQuery Query(Guid? userId = null) => new(null, userId, null, null, null, null, null, false, 1, 25);

    private static Booking[] Bookings() =>
    [
        new BookingBuilder().WithId(PastBookingId).OnResource(LarchId)
            .From(new DateTimeOffset(2026, 11, 10, 10, 0, 0, TimeSpan.Zero), new DateTimeOffset(2026, 11, 10, 11, 0, 0, TimeSpan.Zero))
            .For(BookingPeople.MemberId).Build(),
        new BookingBuilder().WithId(SecondBookingId).OnResource(LarchId).From(Tomorrow(10), Tomorrow(11)).For(BookingPeople.MemberId).Build(),
        new BookingBuilder().WithId(OthersBookingId).OnResource(RowanId).From(Tomorrow(10), Tomorrow(11)).For(BookingPeople.OtherMemberId).Build(),
    ];

    [Fact]
    [Trait("Rule", "BOOK-6")]
    public async Task A_Member_lists_their_own_upcoming_and_past_bookings_and_no_one_elses()
    {
        var harness = ServiceHarness.ForBookings(All(), Bookings());

        var result = await harness.BookingService().ListAsync(BookingPeople.Member, Query(), Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal(
            new[] { PastBookingId, SecondBookingId }.Order(),
            result.Value.Items.Select(view => view.Booking.Id).Order());
        Assert.Equal(BookingPeople.MemberId, harness.Bookings.LastQuery?.UserId);
    }

    [Fact]
    [Trait("Rule", "BOOK-6")]
    public async Task A_Member_naming_their_own_userId_lists_their_bookings()
    {
        var harness = ServiceHarness.ForBookings(All(), Bookings());

        var result = await harness.BookingService().ListAsync(BookingPeople.Member, Query(BookingPeople.MemberId), Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal(2, result.Value.TotalCount);
    }

    [Fact]
    [Trait("Rule", "BOOK-6")]
    public async Task A_Member_asking_for_another_users_bookings_is_forbidden_and_nothing_is_read()
    {
        var harness = ServiceHarness.ForBookings(All(), Bookings());

        var result = await harness.BookingService().ListAsync(BookingPeople.Member, Query(BookingPeople.OtherMemberId), Ct);

        Assert.False(result.IsSuccess);
        Assert.Equal(ViolationKind.Forbidden, Assert.Single(result.Violations).Kind);
        Assert.Null(harness.Bookings.LastQuery);
    }

    [Fact]
    [Trait("Rule", "BOOK-6")]
    public async Task An_Admin_lists_another_users_bookings_by_userId()
    {
        var harness = ServiceHarness.ForBookings(All(), Bookings());

        var result = await harness.BookingService().ListAsync(ServiceHarness.Admin, Query(BookingPeople.OtherMemberId), Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal(OthersBookingId, Assert.Single(result.Value.Items).Booking.Id);
    }

    [Fact]
    [Trait("Rule", "BOOK-6")]
    public async Task An_Admin_with_no_userId_lists_everyones_bookings()
    {
        var harness = ServiceHarness.ForBookings(All(), Bookings());

        var result = await harness.BookingService().ListAsync(ServiceHarness.Admin, Query(), Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal(3, result.Value.TotalCount);
        Assert.Null(harness.Bookings.LastQuery?.UserId);
    }

    [Fact]
    [Trait("Rule", "BOOK-6")]
    public async Task The_owner_reads_their_booking_with_its_resource_and_people()
    {
        var harness = ServiceHarness.ForBookings(All(), Bookings());

        var result = await harness.BookingService().GetAsync(BookingPeople.Member, SecondBookingId, Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal(SecondBookingId, result.Value.Booking.Id);
        Assert.Equal("Larch", result.Value.Resource.Name);
        Assert.Equal("Rowan Pike", result.Value.BookedFor?.Name);
    }

    [Fact]
    [Trait("Rule", "BOOK-6")]
    public async Task A_Member_reading_another_users_booking_is_forbidden()
    {
        var harness = ServiceHarness.ForBookings(All(), Bookings());

        var result = await harness.BookingService().GetAsync(BookingPeople.Member, OthersBookingId, Ct);

        Assert.False(result.IsSuccess);
        Assert.Equal(ViolationKind.Forbidden, Assert.Single(result.Violations).Kind);
    }

    [Fact]
    [Trait("Rule", "BOOK-6")]
    public async Task An_Admin_reads_another_users_booking()
    {
        var harness = ServiceHarness.ForBookings(All(), Bookings());

        var result = await harness.BookingService().GetAsync(ServiceHarness.Admin, OthersBookingId, Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal("Iris Moss", result.Value.BookedFor?.Name);
    }

    [Fact]
    [Trait("Rule", "BOOK-6")]
    public async Task Reading_an_unknown_booking_is_not_found()
    {
        var harness = ServiceHarness.ForBookings(All(), Bookings());

        var result = await harness.BookingService().GetAsync(BookingPeople.Member, UnknownId, Ct);

        Assert.False(result.IsSuccess);
        Assert.Equal(ViolationKind.NotFound, Assert.Single(result.Violations).Kind);
    }

    [Fact]
    [Trait("Rule", "BOOK-6")]
    public async Task Reads_write_no_activity_entry()
    {
        var harness = ServiceHarness.ForBookings(All(), Bookings());
        var service = harness.BookingService();

        await service.ListAsync(BookingPeople.Member, Query(), Ct);
        await service.GetAsync(BookingPeople.Member, SecondBookingId, Ct);

        Assert.Empty(harness.AuditLog.Committed);
        Assert.Equal(0, harness.UnitOfWork.SaveCount);
    }
}
