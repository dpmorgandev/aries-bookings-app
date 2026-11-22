using Aries.Bookings.Domain.Audit;
using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Services.Tests.Builders;
using Aries.Bookings.Services.Tests.Support;
using static Aries.Bookings.Services.Tests.Bookings.BookingWorld;

namespace Aries.Bookings.Services.Tests.Bookings;

/// <summary>
/// <c>POST /api/bookings/{id}/check-in</c>'s use case (BOOK-7, api-contract C8.6.1): only the owner, the booking's for
/// user or its booker, may check in; anyone else, an admin included, is <c>Forbidden</c> with BOOK-4. A check-in sets
/// <c>CheckedInAt</c> to now and writes one <c>booking.checked_in</c> entry on the actor's channel in the same save
/// (AUDIT-1). The clock is Tue 24/11/2026 09:00; the booking starts at 09:15, so its window is open.
/// </summary>
public sealed class BookingServiceCheckInTests
{
    private static readonly DateTimeOffset QuarterPast = TestClock.Now.AddMinutes(15);

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Booking Soon(Guid forUserId) => new BookingBuilder().WithId(SecondBookingId).OnResource(LarchId)
        .From(QuarterPast, QuarterPast.AddHours(1)).For(forUserId).Build();

    private static void AssertForbiddenBook4(Result<BookingView> result)
    {
        Assert.False(result.IsSuccess);
        var violation = Assert.Single(result.Violations);
        Assert.Equal("BOOK-4", violation.RuleId);
        Assert.Equal(ViolationKind.Forbidden, violation.Kind);
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public async Task The_for_user_checks_in_inside_the_window_and_the_instant_is_saved()
    {
        var harness = ServiceHarness.ForBookings(All(), Soon(BookingPeople.MemberId));

        var result = await harness.BookingService().CheckInAsync(BookingPeople.Member, SecondBookingId, Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal(TestClock.Now, result.Value.Booking.CheckedInAt);
        var stored = Assert.Single(harness.Bookings.Committed);
        Assert.Equal(TestClock.Now, stored.CheckedInAt);
        Assert.Equal(BookingStatus.Confirmed, stored.Status);
        Assert.Equal(QuarterPast, stored.Start);
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    [Trait("Rule", "BOOK-10")]
    public async Task The_admin_who_booked_it_for_a_member_is_its_booker_and_may_check_in()
    {
        var onBehalf = new BookingBuilder().WithId(SecondBookingId).OnResource(LarchId).From(QuarterPast, QuarterPast.AddHours(1))
            .For(BookingPeople.MemberId).MadeBy(ServiceHarness.AdminId).Build();
        var harness = ServiceHarness.ForBookings(All(), onBehalf);

        var result = await harness.BookingService().CheckInAsync(ServiceHarness.Admin, SecondBookingId, Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal(TestClock.Now, Assert.Single(harness.Bookings.Committed).CheckedInAt);
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    [Trait("Rule", "BOOK-4")]
    public async Task Another_member_checking_in_is_forbidden_with_BOOK_4_and_nothing_is_written()
    {
        var harness = ServiceHarness.ForBookings(All(), Soon(BookingPeople.MemberId));

        var result = await harness.BookingService().CheckInAsync(BookingPeople.OtherMember, SecondBookingId, Ct);

        AssertForbiddenBook4(result);
        Assert.Null(Assert.Single(harness.Bookings.Committed).CheckedInAt);
        Assert.Empty(harness.AuditLog.Committed);
        Assert.Equal(0, harness.UnitOfWork.SaveCount);
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    [Trait("Rule", "BOOK-4")]
    public async Task An_admin_who_is_neither_for_user_nor_booker_is_forbidden_with_BOOK_4()
    {
        var harness = ServiceHarness.ForBookings(All(), Soon(BookingPeople.MemberId));

        var result = await harness.BookingService().CheckInAsync(ServiceHarness.Admin, SecondBookingId, Ct);

        AssertForbiddenBook4(result);
        Assert.Null(Assert.Single(harness.Bookings.Committed).CheckedInAt);
        Assert.Empty(harness.AuditLog.Committed);
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public async Task Checking_in_an_unknown_booking_is_not_found()
    {
        var harness = ServiceHarness.ForBookings(All(), Soon(BookingPeople.MemberId));

        var result = await harness.BookingService().CheckInAsync(BookingPeople.Member, UnknownId, Ct);

        Assert.False(result.IsSuccess);
        Assert.Equal(ViolationKind.NotFound, Assert.Single(result.Violations).Kind);
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    [Trait("Rule", "USER-3")]
    public async Task A_deactivated_owner_checking_in_is_forbidden_with_USER_3()
    {
        var harness = ServiceHarness.ForBookings(All(), Soon(ServiceHarness.DeactivatedAdminId));

        var result = await harness.BookingService().CheckInAsync(ServiceHarness.DeactivatedAdmin, SecondBookingId, Ct);

        Assert.False(result.IsSuccess);
        var violation = Assert.Single(result.Violations);
        Assert.Equal("USER-3", violation.RuleId);
        Assert.Equal(ViolationKind.Forbidden, violation.Kind);
        Assert.Null(Assert.Single(harness.Bookings.Committed).CheckedInAt);
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    [Trait("Rule", "AUDIT-1")]
    public async Task A_check_in_writes_one_booking_checked_in_entry_in_the_same_save()
    {
        var harness = ServiceHarness.ForBookings(All(), Soon(BookingPeople.MemberId));

        var result = await harness.BookingService().CheckInAsync(BookingPeople.Member, SecondBookingId, Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal(1, harness.UnitOfWork.SaveCount);
        Assert.Equal(0, harness.UnitOfWork.StagedCount);
        var entry = Assert.Single(harness.AuditLog.Committed);
        Assert.Equal("booking.checked_in", entry.Action);
        Assert.Equal("Booking", entry.EntityType);
        Assert.Equal(SecondBookingId, entry.EntityId);
        Assert.Equal(LarchId, entry.ResourceId);
        Assert.Equal(BookingPeople.MemberId, entry.ActorUserId);
        Assert.Equal(Channel.Api, entry.Channel);
        Assert.Equal(TestClock.Now, entry.OccurredAt);
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    [Trait("Rule", "AUDIT-1")]
    public async Task The_entry_carries_the_channel_the_owner_used()
    {
        var onBehalf = new BookingBuilder().WithId(SecondBookingId).OnResource(LarchId).From(QuarterPast, QuarterPast.AddHours(1))
            .For(BookingPeople.MemberId).MadeBy(ServiceHarness.AdminId).Build();
        var harness = ServiceHarness.ForBookings(All(), onBehalf);

        var result = await harness.BookingService().CheckInAsync(ServiceHarness.Admin, SecondBookingId, Ct);

        Assert.True(result.IsSuccess);
        var entry = Assert.Single(harness.AuditLog.Committed);
        Assert.Equal(Channel.Ui, entry.Channel);
        Assert.Equal(ServiceHarness.AdminId, entry.ActorUserId);
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public async Task A_second_check_in_is_a_BOOK_7_conflict_and_writes_nothing()
    {
        var first = TestClock.Now.AddMinutes(-5);
        var checkedIn = new BookingBuilder().WithId(SecondBookingId).OnResource(LarchId).From(QuarterPast, QuarterPast.AddHours(1))
            .For(BookingPeople.MemberId).CheckedIn(first).Build();
        var harness = ServiceHarness.ForBookings(All(), checkedIn);

        var result = await harness.BookingService().CheckInAsync(BookingPeople.Member, SecondBookingId, Ct);

        Assert.False(result.IsSuccess);
        var violation = Assert.Single(result.Violations);
        Assert.Equal("BOOK-7", violation.RuleId);
        Assert.Equal(ViolationKind.Conflict, violation.Kind);
        Assert.Equal(first, Assert.Single(harness.Bookings.Committed).CheckedInAt);
        Assert.Empty(harness.AuditLog.Committed);
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public async Task Checking_in_too_early_is_a_BOOK_7_business_rule_and_writes_nothing()
    {
        var later = new BookingBuilder().WithId(SecondBookingId).OnResource(LarchId)
            .From(TestClock.Now.AddMinutes(30), TestClock.Now.AddMinutes(90)).For(BookingPeople.MemberId).Build();
        var harness = ServiceHarness.ForBookings(All(), later);

        var result = await harness.BookingService().CheckInAsync(BookingPeople.Member, SecondBookingId, Ct);

        Assert.False(result.IsSuccess);
        var violation = Assert.Single(result.Violations);
        Assert.Equal("BOOK-7", violation.RuleId);
        Assert.Equal(ViolationKind.BusinessRule, violation.Kind);
        Assert.Null(Assert.Single(harness.Bookings.Committed).CheckedInAt);
        Assert.Equal(0, harness.UnitOfWork.SaveCount);
        Assert.Empty(harness.AuditLog.Committed);
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public async Task Checking_in_a_car_booking_is_a_BOOK_7_business_rule()
    {
        var car = new BookingBuilder().WithId(SecondBookingId).OnResource(CarId).From(QuarterPast, QuarterPast.AddHours(2))
            .For(BookingPeople.MemberId).Build();
        var harness = ServiceHarness.ForBookings(All(), car);

        var result = await harness.BookingService().CheckInAsync(BookingPeople.Member, SecondBookingId, Ct);

        Assert.False(result.IsSuccess);
        var violation = Assert.Single(result.Violations);
        Assert.Equal("BOOK-7", violation.RuleId);
        Assert.Equal(ViolationKind.BusinessRule, violation.Kind);
    }
}
