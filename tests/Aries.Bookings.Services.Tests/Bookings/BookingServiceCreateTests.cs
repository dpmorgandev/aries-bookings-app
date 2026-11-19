using Aries.Bookings.Domain.Audit;
using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Services.Tests.Builders;
using Aries.Bookings.Services.Tests.Support;
using static Aries.Bookings.Services.Tests.Bookings.BookingWorld;

namespace Aries.Bookings.Services.Tests.Bookings;

/// <summary>
/// <c>POST /api/bookings</c>'s use case (api-contract C8.6, architecture C4): the 422 rules collected first (BOOK-2,
/// RES-2), then BOOK-1's overlap (a conflict carrying BOOK-9's alternatives), then one save with one
/// <c>booking.created</c> entry (AUDIT-1).
/// </summary>
public sealed class BookingServiceCreateTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static void AssertNothingWritten(ServiceHarness harness, int bookingsBefore)
    {
        Assert.Equal(0, harness.UnitOfWork.SaveCount);
        Assert.Empty(harness.AuditLog.Committed);
        Assert.Equal(bookingsBefore, harness.Bookings.Committed.Count);
    }

    private static RuleViolation SingleViolation<T>(Result<T> result, string ruleId, ViolationKind kind)
    {
        Assert.False(result.IsSuccess);
        var violation = Assert.Single(result.Violations);
        Assert.Equal(ruleId, violation.RuleId);
        Assert.Equal(kind, violation.Kind);
        Assert.False(string.IsNullOrWhiteSpace(violation.Message));
        return violation;
    }

    [Fact]
    [Trait("Rule", "BOOK-1")]
    public async Task A_Member_books_a_free_slot_and_it_is_stored_confirmed_for_and_by_them()
    {
        var harness = ServiceHarness.ForBookings(All());

        var result = await harness.BookingService().CreateAsync(BookingPeople.Member, LarchId, TenToEleven(), Ct);

        Assert.True(result.IsSuccess);
        var stored = Assert.Single(harness.Bookings.Committed);
        Assert.Equal(result.Value.Booking.Id, stored.Id);
        Assert.Equal(BookingKind.Booking, stored.Kind);
        Assert.Equal(BookingStatus.Confirmed, stored.Status);
        Assert.Equal(LarchId, stored.ResourceId);
        Assert.Equal(Tomorrow(10), stored.Start);
        Assert.Equal(Tomorrow(11), stored.End);
        Assert.Equal(4, stored.Attendees);
        Assert.Equal("Quarterly planning", stored.Title);
        Assert.Equal(BookingPeople.MemberId, stored.ForUserId);
        Assert.Equal(BookingPeople.MemberId, stored.MadeByUserId);
        Assert.Equal(TestClock.Now, stored.CreatedAt);
        ServiceHarness.AssertVersion7From(TestClock.Now, stored.Id);
        Assert.Equal(1, harness.UnitOfWork.SaveCount);
    }

    [Fact]
    [Trait("Rule", "BOOK-1")]
    public async Task The_created_booking_comes_back_with_its_resource_and_people()
    {
        var harness = ServiceHarness.ForBookings(All());

        var result = await harness.BookingService().CreateAsync(BookingPeople.Member, LarchId, TenToEleven(), Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal("Larch", result.Value.Resource.Name);
        Assert.Equal(new UserSummary(BookingPeople.MemberId, "Rowan Pike"), result.Value.BookedFor);
        Assert.Equal(new UserSummary(BookingPeople.MemberId, "Rowan Pike"), result.Value.BookedBy);
        Assert.Null(result.Value.CancelledBy);
    }

    [Fact]
    [Trait("Rule", "AUDIT-1")]
    [Trait("Rule", "BOOK-1")]
    public async Task A_booking_records_one_booking_created_entry_with_who_when_what_and_channel_in_the_same_save()
    {
        var harness = ServiceHarness.ForBookings(All());

        var result = await harness.BookingService().CreateAsync(BookingPeople.Member, LarchId, TenToEleven(), Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal(1, harness.UnitOfWork.SaveCount);
        var entry = Assert.Single(harness.AuditLog.Committed);
        Assert.Equal("booking.created", entry.Action);
        Assert.Equal("Booking", entry.EntityType);
        Assert.Equal(result.Value.Booking.Id, entry.EntityId);
        Assert.Equal(LarchId, entry.ResourceId);
        Assert.Equal(BookingPeople.MemberId, entry.ActorUserId);
        Assert.Equal(TestClock.Now, entry.OccurredAt);
        Assert.Equal(Channel.Api, entry.Channel);
        Assert.Null(entry.Reason);
        var start = Assert.Single(entry.Changes, change => change.Field == "start");
        Assert.Null(start.Before);
        Assert.NotNull(start.After);
    }

    [Fact]
    [Trait("Rule", "BOOK-1")]
    public async Task The_same_slot_as_an_active_booking_is_a_BOOK_1_conflict_and_nothing_is_written()
    {
        var harness = ServiceHarness.ForBookings(All(), ExistingOnLarch());

        var result = await harness.BookingService().CreateAsync(BookingPeople.Member, LarchId, TenToEleven(), Ct);

        var violation = SingleViolation(result, "BOOK-1", ViolationKind.Conflict);
        Assert.NotNull(violation.Extensions);
        Assert.True(violation.Extensions.ContainsKey("conflict"), "A BOOK-1 409 names the conflicting slot (api-contract C2).");
        AssertNothingWritten(harness, 1);
    }

    [Fact]
    [Trait("Rule", "BOOK-1")]
    public async Task A_slot_overlapping_the_second_half_of_an_active_booking_is_a_BOOK_1_conflict()
    {
        var harness = ServiceHarness.ForBookings(All(), ExistingOnLarch());

        var result = await harness.BookingService().CreateAsync(
            BookingPeople.Member, LarchId, new BookingDetails(Tomorrow(10, 30), Tomorrow(11, 30), 4, "Overlap"), Ct);

        SingleViolation(result, "BOOK-1", ViolationKind.Conflict);
        AssertNothingWritten(harness, 1);
    }

    [Fact]
    [Trait("Rule", "BOOK-1")]
    public async Task A_slot_starting_when_an_active_booking_ends_is_booked_because_intervals_are_half_open()
    {
        var harness = ServiceHarness.ForBookings(All(), ExistingOnLarch());

        var result = await harness.BookingService().CreateAsync(
            BookingPeople.Member, LarchId, new BookingDetails(Tomorrow(11), Tomorrow(12), 4, "Straight after"), Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal(2, harness.Bookings.Committed.Count);
    }

    [Fact]
    [Trait("Rule", "BOOK-1")]
    [Trait("Rule", "BOOK-4")]
    public async Task A_slot_held_only_by_a_cancelled_booking_is_booked()
    {
        var cancelled = new BookingBuilder().WithId(ExistingBookingId).OnResource(LarchId).From(Tomorrow(10), Tomorrow(11))
            .For(BookingPeople.OtherMemberId).Cancelled(BookingPeople.OtherMemberId, TestClock.Now.AddHours(-1), null).Build();
        var harness = ServiceHarness.ForBookings(All(), cancelled);

        var result = await harness.BookingService().CreateAsync(BookingPeople.Member, LarchId, TenToEleven(), Ct);

        Assert.True(result.IsSuccess);
    }

    [Fact]
    [Trait("Rule", "BOOK-1")]
    [Trait("Rule", "RES-5")]
    public async Task A_slot_inside_a_block_is_a_BOOK_1_conflict()
    {
        var block = new BookingBuilder().WithId(ExistingBookingId).OnResource(LarchId).From(Tomorrow(9), Tomorrow(13))
            .AsBlock(ServiceHarness.AdminId, "Refit: new carpet").Build();
        var harness = ServiceHarness.ForBookings(All(), block);

        var result = await harness.BookingService().CreateAsync(BookingPeople.Member, LarchId, TenToEleven(), Ct);

        SingleViolation(result, "BOOK-1", ViolationKind.Conflict);
        AssertNothingWritten(harness, 1);
    }

    [Fact]
    [Trait("Rule", "BOOK-9")]
    [Trait("Rule", "BOOK-1")]
    public async Task The_BOOK_1_conflict_offers_another_time_on_Larch_and_Rowan_at_the_same_time()
    {
        var harness = ServiceHarness.ForBookings(All(), ExistingOnLarch());

        var result = await harness.BookingService().CreateAsync(BookingPeople.Member, LarchId, TenToEleven(), Ct);

        var violation = SingleViolation(result, "BOOK-1", ViolationKind.Conflict);
        Assert.NotNull(violation.Extensions);
        var alternatives = Assert.IsAssignableFrom<IEnumerable<Alternative>>(violation.Extensions["alternatives"]).ToList();
        Assert.Contains(alternatives, alternative => alternative.Kind == AlternativeKind.SameResourceOtherTime
            && alternative.ResourceId == LarchId && alternative.End - alternative.Start == TimeSpan.FromHours(1));
        var other = Assert.Single(alternatives, alternative => alternative.Kind == AlternativeKind.OtherResourceSameTime);
        Assert.Equal(RowanId, other.ResourceId);
        Assert.Equal("Rowan", other.ResourceName);
        Assert.Equal(Tomorrow(10), other.Start);
        Assert.Equal(Tomorrow(11), other.End);
        Assert.Equal(8, other.Seats);
    }

    [Fact]
    [Trait("Rule", "BOOK-9")]
    public async Task No_offered_time_on_Larch_overlaps_the_booking_that_holds_it()
    {
        var harness = ServiceHarness.ForBookings(All(), ExistingOnLarch());

        var result = await harness.BookingService().CreateAsync(BookingPeople.Member, LarchId, TenToEleven(), Ct);

        var violation = SingleViolation(result, "BOOK-1", ViolationKind.Conflict);
        var alternatives = Assert.IsAssignableFrom<IEnumerable<Alternative>>(violation.Extensions!["alternatives"]).ToList();
        var sameResource = alternatives.Where(alternative => alternative.Kind == AlternativeKind.SameResourceOtherTime).ToList();
        Assert.NotEmpty(sameResource);
        Assert.InRange(sameResource.Count, 1, 3);
        Assert.All(sameResource, alternative => Assert.True(
            alternative.End <= Tomorrow(10) || alternative.Start >= Tomorrow(11),
            $"{alternative.Start:HH:mm}–{alternative.End:HH:mm} overlaps the 10:00–11:00 booking."));
    }

    [Fact]
    [Trait("Rule", "BOOK-1")]
    [Trait("Rule", "AUDIT-1")]
    public async Task A_create_refused_by_the_database_overlap_at_save_is_a_BOOK_1_conflict_with_alternatives_and_records_no_entry()
    {
        var harness = ServiceHarness.ForBookings(All());
        harness.Bookings.RaceWith(ExistingOnLarch());

        var result = await harness.BookingService().CreateAsync(BookingPeople.Member, LarchId, TenToEleven(), Ct);

        var violation = SingleViolation(result, "BOOK-1", ViolationKind.Conflict);
        Assert.NotNull(violation.Extensions);
        Assert.True(violation.Extensions.ContainsKey("conflict"), "The service reloads the clashing booking (architecture C5.2).");
        Assert.True(violation.Extensions.ContainsKey("alternatives"), "The service reloads BOOK-9's alternatives (architecture C5.2).");
        Assert.Empty(harness.AuditLog.Committed);
        Assert.Equal(ExistingBookingId, Assert.Single(harness.Bookings.Committed).Id);
    }

    [Fact]
    [Trait("Rule", "BOOK-2")]
    public async Task An_end_before_the_start_is_a_BOOK_2_business_rule_and_nothing_is_written()
    {
        var harness = ServiceHarness.ForBookings(All());

        var result = await harness.BookingService().CreateAsync(
            BookingPeople.Member, LarchId, new BookingDetails(Tomorrow(11), Tomorrow(10), 4, "Backwards"), Ct);

        Assert.False(result.IsSuccess);
        Assert.NotEmpty(result.Violations);
        Assert.All(result.Violations, violation =>
        {
            Assert.Equal("BOOK-2", violation.RuleId);
            Assert.Equal(ViolationKind.BusinessRule, violation.Kind);
        });
        AssertNothingWritten(harness, 0);
    }

    [Fact]
    [Trait("Rule", "BOOK-2")]
    public async Task A_start_in_the_past_is_a_BOOK_2_business_rule()
    {
        var harness = ServiceHarness.ForBookings(All());

        var result = await harness.BookingService().CreateAsync(
            BookingPeople.Member, LarchId, new BookingDetails(TestClock.Now.AddMinutes(-15), TestClock.Now.AddMinutes(45), 4, "Too late"), Ct);

        Assert.False(result.IsSuccess);
        Assert.All(result.Violations, violation => Assert.Equal("BOOK-2", violation.RuleId));
        AssertNothingWritten(harness, 0);
    }

    [Fact]
    [Trait("Rule", "BOOK-2")]
    [Trait("Rule", "BOOK-1")]
    public async Task An_off_grid_slot_over_an_active_booking_is_BOOK_2_only_because_rules_come_before_the_overlap()
    {
        var harness = ServiceHarness.ForBookings(All(), ExistingOnLarch());

        var result = await harness.BookingService().CreateAsync(
            BookingPeople.Member, LarchId, new BookingDetails(Tomorrow(10, 5), Tomorrow(11), 4, "Off grid"), Ct);

        Assert.False(result.IsSuccess);
        Assert.NotEmpty(result.Violations);
        Assert.All(result.Violations, violation =>
        {
            Assert.Equal("BOOK-2", violation.RuleId);
            Assert.Equal(ViolationKind.BusinessRule, violation.Kind);
        });
    }

    [Fact]
    [Trait("Rule", "RES-2")]
    public async Task Booking_a_retired_resource_is_a_RES_2_business_rule()
    {
        var harness = ServiceHarness.ForBookings(All());

        var result = await harness.BookingService().CreateAsync(BookingPeople.Member, ElmId, TenToEleven(), Ct);

        SingleViolation(result, "RES-2", ViolationKind.BusinessRule);
        AssertNothingWritten(harness, 0);
    }

    [Fact]
    [Trait("Rule", "BOOK-1")]
    public async Task Booking_an_unknown_resource_is_not_found()
    {
        var harness = ServiceHarness.ForBookings(All());

        var result = await harness.BookingService().CreateAsync(BookingPeople.Member, UnknownId, TenToEleven(), Ct);

        Assert.False(result.IsSuccess);
        Assert.Equal(ViolationKind.NotFound, Assert.Single(result.Violations).Kind);
        AssertNothingWritten(harness, 0);
    }

    [Fact]
    [Trait("Rule", "USER-3")]
    public async Task A_deactivated_user_booking_is_forbidden_with_USER_3()
    {
        var harness = ServiceHarness.ForBookings(All());

        var result = await harness.BookingService().CreateAsync(ServiceHarness.DeactivatedAdmin, LarchId, TenToEleven(), Ct);

        SingleViolation(result, "USER-3", ViolationKind.Forbidden);
        AssertNothingWritten(harness, 0);
    }
}
