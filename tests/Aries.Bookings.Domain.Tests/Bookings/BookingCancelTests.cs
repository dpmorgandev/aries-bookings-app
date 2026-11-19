using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Tests.Builders;
using Aries.Bookings.Domain.Users;

namespace Aries.Bookings.Domain.Tests.Bookings;

/// <summary>
/// BOOK-4 (<see cref="Booking.Cancel"/>): the booker cancels their own; an admin cancels anyone's, with a reason when
/// it is someone else's; a Member can't cancel another's (403, before the 409); twice is a conflict. A cancelled row
/// frees its slot and keeps its history.
/// </summary>
public sealed class BookingCancelTests
{
    private static readonly Guid AdminId = new("0193b2c0-0000-7000-8000-000000000042");
    private static readonly Guid OtherMemberId = new("0193b2c0-0000-7000-8000-000000000043");
    private static readonly DateTimeOffset EarlierCancellation = new(2026, 11, 24, 7, 0, 0, TimeSpan.Zero);

    private static Booking Active() => new BookingBuilder().Build();

    private static Booking AlreadyCancelled() =>
        new BookingBuilder().Cancelled(BookingBuilder.OwnerId, EarlierCancellation, "Plans changed").Build();

    private static void AssertSingle(Result<Booking> result, string ruleId, ViolationKind kind)
    {
        Assert.False(result.IsSuccess);
        var violation = Assert.Single(result.Violations);
        Assert.Equal(ruleId, violation.RuleId);
        Assert.Equal(kind, violation.Kind);
        Assert.False(string.IsNullOrWhiteSpace(violation.Message));
    }

    [Fact]
    [Trait("Rule", "BOOK-4")]
    public void The_booker_cancels_their_own_booking_without_a_reason()
    {
        var result = Active().Cancel(BookingBuilder.OwnerId, Role.Member, null, TestClock.Now);

        Assert.True(result.IsSuccess);
        Assert.Equal(BookingStatus.Cancelled, result.Value.Status);
        Assert.False(result.Value.IsActive);
        Assert.Equal(TestClock.Now, result.Value.CancelledAt);
        Assert.Equal(BookingBuilder.OwnerId, result.Value.CancelledByUserId);
        Assert.Null(result.Value.CancellationReason);
    }

    [Fact]
    [Trait("Rule", "BOOK-4")]
    public void The_booker_cancelling_with_a_reason_keeps_the_reason()
    {
        var result = Active().Cancel(BookingBuilder.OwnerId, Role.Member, "Meeting moved to Thursday", TestClock.Now);

        Assert.True(result.IsSuccess);
        Assert.Equal("Meeting moved to Thursday", result.Value.CancellationReason);
    }

    [Fact]
    [Trait("Rule", "BOOK-4")]
    public void A_cancelled_booking_keeps_its_slot_people_and_title_as_history()
    {
        var result = Active().Cancel(BookingBuilder.OwnerId, Role.Member, null, TestClock.Now);

        Assert.True(result.IsSuccess);
        var cancelled = result.Value;
        Assert.Equal(new DateTimeOffset(2026, 11, 25, 10, 0, 0, TimeSpan.Zero), cancelled.Start);
        Assert.Equal(new DateTimeOffset(2026, 11, 25, 11, 0, 0, TimeSpan.Zero), cancelled.End);
        Assert.Equal(BookingBuilder.OwnerId, cancelled.ForUserId);
        Assert.Equal("Design review", cancelled.Title);
        Assert.Equal(new DateTimeOffset(2026, 11, 23, 9, 0, 0, TimeSpan.Zero), cancelled.CreatedAt);
    }

    [Fact]
    [Trait("Rule", "BOOK-4")]
    [Trait("Rule", "BOOK-1")]
    public void A_cancelled_booking_frees_its_slot()
    {
        var cancelled = Active().Cancel(BookingBuilder.OwnerId, Role.Member, null, TestClock.Now).Value;
        var again = new BookingBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000062")).Build();

        Assert.Null(again.FindClash([cancelled]));
    }

    [Fact]
    [Trait("Rule", "BOOK-4")]
    public void An_Admin_cancels_another_users_booking_with_a_reason()
    {
        var result = Active().Cancel(AdminId, Role.Admin, "Room needed for the board", TestClock.Now);

        Assert.True(result.IsSuccess);
        Assert.Equal(BookingStatus.Cancelled, result.Value.Status);
        Assert.Equal(AdminId, result.Value.CancelledByUserId);
        Assert.Equal("Room needed for the board", result.Value.CancellationReason);
    }

    [Fact]
    [Trait("Rule", "BOOK-4")]
    public void An_Admin_cancelling_another_users_booking_without_a_reason_fails()
    {
        AssertSingle(Active().Cancel(AdminId, Role.Admin, null, TestClock.Now), "BOOK-4", ViolationKind.BusinessRule);
    }

    [Fact]
    [Trait("Rule", "BOOK-4")]
    public void An_Admin_cancelling_another_users_booking_with_a_blank_reason_fails()
    {
        AssertSingle(Active().Cancel(AdminId, Role.Admin, "   ", TestClock.Now), "BOOK-4", ViolationKind.BusinessRule);
    }

    [Fact]
    [Trait("Rule", "BOOK-4")]
    public void An_Admin_cancels_their_own_booking_without_a_reason()
    {
        var own = new BookingBuilder().For(AdminId).Build();

        var result = own.Cancel(AdminId, Role.Admin, null, TestClock.Now);

        Assert.True(result.IsSuccess);
        Assert.Equal(BookingStatus.Cancelled, result.Value.Status);
    }

    [Fact]
    [Trait("Rule", "BOOK-4")]
    public void A_Member_cancelling_another_users_booking_is_forbidden()
    {
        AssertSingle(Active().Cancel(OtherMemberId, Role.Member, "Not mine", TestClock.Now), "BOOK-4", ViolationKind.Forbidden);
    }

    [Fact]
    [Trait("Rule", "BOOK-4")]
    public void Cancelling_a_cancelled_booking_is_a_conflict()
    {
        AssertSingle(AlreadyCancelled().Cancel(BookingBuilder.OwnerId, Role.Member, null, TestClock.Now), "BOOK-4", ViolationKind.Conflict);
    }

    [Fact]
    [Trait("Rule", "BOOK-4")]
    public void A_Member_cancelling_another_users_cancelled_booking_is_forbidden_before_the_conflict()
    {
        AssertSingle(AlreadyCancelled().Cancel(OtherMemberId, Role.Member, null, TestClock.Now), "BOOK-4", ViolationKind.Forbidden);
    }

    [Fact]
    [Trait("Rule", "BOOK-4")]
    public void An_Admin_cancelling_a_cancelled_booking_without_a_reason_is_the_conflict_before_the_missing_reason()
    {
        AssertSingle(AlreadyCancelled().Cancel(AdminId, Role.Admin, null, TestClock.Now), "BOOK-4", ViolationKind.Conflict);
    }
}
