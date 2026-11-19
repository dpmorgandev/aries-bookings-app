using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Services.Tests.Bookings;
using Aries.Bookings.Services.Tests.Builders;
using Aries.Bookings.Services.Tests.Support;
using static Aries.Bookings.Services.Tests.Bookings.BookingWorld;

namespace Aries.Bookings.Services.Tests.Resources;

/// <summary>
/// RES-2 (F4): retiring lists the resource's future active bookings for the admin to cancel or keep
/// (<c>affectedBookings</c>, api-contract C8.3); they stay active, and past, cancelled and other resources' bookings
/// are not listed.
/// </summary>
public sealed class ResourceServiceRetireAffectedBookingsTests
{
    private static readonly Guid CancelledBookingId = new("0193b2c0-0000-7000-8000-000000000831");
    private static readonly Guid OtherRoomBookingId = new("0193b2c0-0000-7000-8000-000000000832");

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static ServiceHarness Harness() => ServiceHarness.ForBookings(
        All(),
        ExistingOnLarch(),
        new BookingBuilder().WithId(PastBookingId).OnResource(LarchId)
            .From(new DateTimeOffset(2026, 11, 10, 10, 0, 0, TimeSpan.Zero), new DateTimeOffset(2026, 11, 10, 11, 0, 0, TimeSpan.Zero))
            .For(BookingPeople.MemberId).Build(),
        new BookingBuilder().WithId(CancelledBookingId).OnResource(LarchId).From(Tomorrow(14), Tomorrow(15))
            .For(BookingPeople.MemberId).Cancelled(BookingPeople.MemberId, TestClock.Now.AddHours(-1), null).Build(),
        new BookingBuilder().WithId(OtherRoomBookingId).OnResource(RowanId).From(Tomorrow(10), Tomorrow(11))
            .For(BookingPeople.MemberId).Build());

    [Fact]
    [Trait("Rule", "RES-2")]
    public async Task Retirement_lists_the_future_active_bookings_on_the_resource_as_affected()
    {
        var harness = Harness();

        var result = await harness.ResourceServiceWithBookings().RetireAsync(ServiceHarness.Admin, LarchId, "Floor closing", Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal(ExistingBookingId, Assert.Single(result.Value.AffectedBookings).Booking.Id);
    }

    [Fact]
    [Trait("Rule", "RES-2")]
    public async Task Retirement_keeps_the_affected_bookings_active_for_the_admin_to_decide()
    {
        var harness = Harness();

        var result = await harness.ResourceServiceWithBookings().RetireAsync(ServiceHarness.Admin, LarchId, "Floor closing", Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal(BookingStatus.Confirmed, Assert.Single(harness.Bookings.Committed, booking => booking.Id == ExistingBookingId).Status);
        Assert.Equal("resource.retired", Assert.Single(harness.AuditLog.Committed).Action);
    }

    [Fact]
    [Trait("Rule", "RES-2")]
    public async Task Retiring_a_resource_with_no_future_bookings_lists_none()
    {
        var harness = Harness();

        var result = await harness.ResourceServiceWithBookings().RetireAsync(ServiceHarness.Admin, BirchId, "Too small to keep", Ct);

        Assert.True(result.IsSuccess);
        Assert.Empty(result.Value.AffectedBookings);
    }
}
