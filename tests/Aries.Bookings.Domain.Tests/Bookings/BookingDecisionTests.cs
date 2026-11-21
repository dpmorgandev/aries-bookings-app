using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Tests.Builders;

namespace Aries.Bookings.Domain.Tests.Bookings;

/// <summary>CON-9: an admin approves or rejects a <c>Pending</c> booking; any other status is a 409 conflict.</summary>
public sealed class BookingDecisionTests
{
    private static readonly Guid AdminId = new("0193b2c0-0000-7000-8000-000000000a41");

    private static Booking Pending() => new BookingBuilder().WithStatus(BookingStatus.Pending).Build();

    [Fact]
    [Trait("Rule", "CON-9")]
    public void Approving_a_pending_booking_confirms_it_and_records_who_decided_and_when()
    {
        var approved = Pending().Approve(AdminId, TestClock.Now);

        Assert.True(approved.IsSuccess);
        Assert.Equal(BookingStatus.Confirmed, approved.Value.Status);
        Assert.Equal(TestClock.Now, approved.Value.DecidedAt);
        Assert.Equal(AdminId, approved.Value.DecidedByUserId);
        Assert.True(approved.Value.IsActive);
    }

    [Fact]
    [Trait("Rule", "CON-9")]
    public void Rejecting_a_pending_booking_frees_its_slot_and_records_who_decided_and_when()
    {
        var rejected = Pending().Reject(AdminId, TestClock.Now);

        Assert.True(rejected.IsSuccess);
        Assert.Equal(BookingStatus.Rejected, rejected.Value.Status);
        Assert.False(rejected.Value.IsActive);
        Assert.Equal(TestClock.Now, rejected.Value.DecidedAt);
        Assert.Equal(AdminId, rejected.Value.DecidedByUserId);
    }

    [Fact]
    [Trait("Rule", "CON-9")]
    public void Approving_a_confirmed_booking_is_a_CON_9_conflict()
    {
        var approved = new BookingBuilder().Build().Approve(AdminId, TestClock.Now);

        Assert.False(approved.IsSuccess);
        var violation = Assert.Single(approved.Violations);
        Assert.Equal("CON-9", violation.RuleId);
        Assert.Equal(ViolationKind.Conflict, violation.Kind);
    }

    [Fact]
    [Trait("Rule", "CON-9")]
    public void Rejecting_a_cancelled_booking_is_a_CON_9_conflict()
    {
        var cancelled = new BookingBuilder().Cancelled(BookingBuilder.OwnerId, TestClock.Now, null).Build();

        var rejected = cancelled.Reject(AdminId, TestClock.Now);

        Assert.False(rejected.IsSuccess);
        Assert.Equal(ViolationKind.Conflict, Assert.Single(rejected.Violations).Kind);
    }

    [Fact]
    [Trait("Rule", "CON-9")]
    public void Approving_twice_is_a_CON_9_conflict()
    {
        var once = Pending().Approve(AdminId, TestClock.Now);
        Assert.True(once.IsSuccess);

        var twice = once.Value.Approve(AdminId, TestClock.Now);

        Assert.False(twice.IsSuccess);
        Assert.Equal("CON-9", Assert.Single(twice.Violations).RuleId);
    }
}
