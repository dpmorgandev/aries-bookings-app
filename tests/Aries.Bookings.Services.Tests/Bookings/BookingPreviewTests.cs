using Aries.Bookings.Domain.Audit;
using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Users;
using Aries.Bookings.Services.Tests.Builders;
using Aries.Bookings.Services.Tests.Constraints;
using Aries.Bookings.Services.Tests.Support;
using static Aries.Bookings.Services.Tests.Bookings.BookingWorld;

namespace Aries.Bookings.Services.Tests.Bookings;

/// <summary>
/// The assistant's previews (assistant C2, C5; AGENT-2, AGENT-3, AGENT-7): <c>PreviewCreateAsync</c>,
/// <c>PreviewChangeAsync</c> and <c>PreviewCancelAsync</c> run every check the write they stand for runs, as the same
/// actor, and return the same violations word for word (BOOK-1 with BOOK-9's alternatives included). A passing preview
/// returns the booking as it would be. A preview never saves, stages or audits anything: only the confirmation route
/// writes (C5.7).
/// </summary>
public sealed class BookingPreviewTests
{
    private static readonly Guid MineId = new("0193b2c0-0000-7000-8000-000000000871");
    private static readonly Guid TheirsId = new("0193b2c0-0000-7000-8000-000000000872");

    /// <summary>The booker, through the assistant (AUDIT-1's channel <c>Assistant</c>, the turn's message id).</summary>
    private static readonly Actor MemberByAssistant =
        new(BookingPeople.MemberId, Role.Member, Channel.Assistant, new Guid("0193b2c0-0000-7000-8000-000000000881"));

    private static readonly Actor AdminByAssistant =
        new(ServiceHarness.AdminId, Role.Admin, Channel.Assistant, new Guid("0193b2c0-0000-7000-8000-000000000882"));

    private static readonly Actor DeactivatedAdminByAssistant =
        new(ServiceHarness.DeactivatedAdminId, Role.Admin, Channel.Assistant, new Guid("0193b2c0-0000-7000-8000-000000000883"));

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Booking Mine() => new BookingBuilder().WithId(MineId).OnResource(LarchId)
        .From(Tomorrow(10), Tomorrow(11)).For(BookingPeople.MemberId).WithAttendees(3).Build();

    private static Booking Theirs() => new BookingBuilder().WithId(TheirsId).OnResource(RowanId)
        .From(Tomorrow(14), Tomorrow(15)).For(BookingPeople.OtherMemberId).Build();

    private static Booking MineCancelled() => new BookingBuilder().WithId(MineId).OnResource(LarchId)
        .From(Tomorrow(10), Tomorrow(11)).For(BookingPeople.MemberId)
        .Cancelled(BookingPeople.MemberId, new DateTimeOffset(2026, 11, 23, 16, 0, 0, TimeSpan.Zero), "Client postponed").Build();

    /// <summary>Nothing saved, nothing staged, no entry, the bookings as they were (assistant C5.7).</summary>
    private static void AssertNothingWritten(ServiceHarness harness, IReadOnlyList<Booking> before)
    {
        Assert.Equal(0, harness.UnitOfWork.SaveCount);
        Assert.Equal(0, harness.UnitOfWork.StagedCount);
        Assert.Empty(harness.AuditLog.Committed);
        Assert.Equal(Snapshot(before), Snapshot(harness.Bookings.Committed));
    }

    /// <summary>What a booking holds, field by field (entities compare by reference).</summary>
    private static IReadOnlyList<(Guid Id, BookingStatus Status, DateTimeOffset Start, DateTimeOffset End, int? Attendees, string? Title)> Snapshot(
        IEnumerable<Booking> bookings) =>
        [.. bookings.Select(booking => (booking.Id, booking.Status, booking.Start, booking.End, booking.Attendees, booking.Title))];

    private static IReadOnlyList<(string RuleId, ViolationKind Kind, string Message)> Words<T>(Result<T> result)
    {
        Assert.False(result.IsSuccess, "Expected a refusal.");
        return [.. result.Violations.Select(violation => (violation.RuleId, violation.Kind, violation.Message))];
    }

    [Fact]
    [Trait("Rule", "AGENT-3")]
    [Trait("Rule", "AGENT-1")]
    public async Task A_preview_of_a_free_slot_returns_the_booking_it_would_make_and_writes_nothing()
    {
        var harness = ServiceHarness.ForBookings(All());
        var details = new BookingDetails(Tomorrow(14), Tomorrow(15, 30), 5, "Vendor demo");

        var result = await harness.BookingService().PreviewCreateAsync(MemberByAssistant, LarchId, details, Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal(LarchId, result.Value.Booking.ResourceId);
        Assert.Equal("Larch", result.Value.Resource.Name);
        Assert.Equal(Tomorrow(14), result.Value.Booking.Start);
        Assert.Equal(Tomorrow(15, 30), result.Value.Booking.End);
        Assert.Equal(5, result.Value.Booking.Attendees);
        Assert.Equal("Vendor demo", result.Value.Booking.Title);
        Assert.Equal(new UserSummary(BookingPeople.MemberId, "Rowan Pike"), result.Value.BookedFor);
        AssertNothingWritten(harness, []);
    }

    [Fact]
    [Trait("Rule", "AGENT-2")]
    [Trait("Rule", "BOOK-3")]
    [Trait("Rule", "CON-1")]
    [Trait("Rule", "CON-4")]
    public async Task A_preview_breaking_CON_1_and_CON_4_returns_both_violations_word_for_word_as_create_does()
    {
        var details = new BookingDetails(Tomorrow(16), Tomorrow(21), 4, "Late workshop");
        var created = await ConstraintWorld.Harness().ConstrainedBookingService().CreateAsync(MemberByAssistant, LarchId, details, Ct);
        var harness = ConstraintWorld.Harness();

        var previewed = await harness.ConstrainedBookingService().PreviewCreateAsync(MemberByAssistant, LarchId, details, Ct);

        Assert.Equal(["CON-1", "CON-4"], Words(previewed).Select(words => words.RuleId));
        Assert.Equal(Words(created), Words(previewed));
        AssertNothingWritten(harness, []);
    }

    [Fact]
    [Trait("Rule", "AGENT-2")]
    [Trait("Rule", "BOOK-1")]
    [Trait("Rule", "BOOK-9")]
    public async Task A_preview_of_a_taken_slot_returns_BOOK_1_with_the_alternatives_create_would_offer()
    {
        var created = await ServiceHarness.ForBookings(All(), ExistingOnLarch()).BookingService()
            .CreateAsync(MemberByAssistant, LarchId, TenToEleven(), Ct);
        var harness = ServiceHarness.ForBookings(All(), ExistingOnLarch());

        var previewed = await harness.BookingService().PreviewCreateAsync(MemberByAssistant, LarchId, TenToEleven(), Ct);

        Assert.Equal([("BOOK-1", ViolationKind.Conflict)], Words(previewed).Select(words => (words.RuleId, words.Kind)));
        Assert.Equal(Words(created), Words(previewed));
        var offered = Assert.IsAssignableFrom<IEnumerable<Alternative>>(previewed.Violations[0].Extensions!["alternatives"]).ToList();
        Assert.NotEmpty(offered);
        Assert.Equal(Assert.IsAssignableFrom<IEnumerable<Alternative>>(created.Violations[0].Extensions!["alternatives"]), offered);
        AssertNothingWritten(harness, [ExistingOnLarch()]);
    }

    [Fact]
    [Trait("Rule", "AGENT-2")]
    [Trait("Rule", "CON-6")]
    public async Task A_preview_runs_as_the_signed_in_member_so_a_car_without_the_driver_flag_is_CON_6()
    {
        var harness = ConstraintWorld.Harness();

        var previewed = await harness.ConstrainedBookingService()
            .PreviewCreateAsync(MemberByAssistant, CarId, new BookingDetails(Tomorrow(10), Tomorrow(12), 2, "Site visit"), Ct);

        Assert.Equal([("CON-6", ViolationKind.BusinessRule)], Words(previewed).Select(words => (words.RuleId, words.Kind)));
        AssertNothingWritten(harness, []);
    }

    [Fact]
    [Trait("Rule", "AGENT-2")]
    [Trait("Rule", "USER-3")]
    public async Task A_preview_by_a_deactivated_admin_is_refused_USER_3_as_any_write_is()
    {
        var harness = ServiceHarness.ForBookings(All());

        var previewed = await harness.BookingService().PreviewCreateAsync(DeactivatedAdminByAssistant, LarchId, TenToEleven(), Ct);

        Assert.Equal([("USER-3", ViolationKind.Forbidden)], Words(previewed).Select(words => (words.RuleId, words.Kind)));
        AssertNothingWritten(harness, []);
    }

    [Fact]
    [Trait("Rule", "AGENT-7")]
    [Trait("Rule", "AGENT-3")]
    public async Task A_change_preview_of_the_own_booking_returns_it_moved_and_leaves_it_where_it_is()
    {
        var harness = ServiceHarness.ForBookings(All(), Mine());

        var previewed = await harness.BookingService()
            .PreviewChangeAsync(MemberByAssistant, MineId, new BookingDetails(Tomorrow(15), Tomorrow(16, 15), 4, "Moved retro"), Ct);

        Assert.True(previewed.IsSuccess);
        Assert.Equal(MineId, previewed.Value.Booking.Id);
        Assert.Equal(Tomorrow(15), previewed.Value.Booking.Start);
        Assert.Equal(Tomorrow(16, 15), previewed.Value.Booking.End);
        Assert.Equal("Moved retro", previewed.Value.Booking.Title);
        AssertNothingWritten(harness, [Mine()]);
    }

    [Fact]
    [Trait("Rule", "AGENT-7")]
    [Trait("Rule", "BOOK-5")]
    public async Task A_change_preview_ignores_the_booking_itself_in_the_overlap()
    {
        var harness = ServiceHarness.ForBookings(All(), Mine());

        var previewed = await harness.BookingService()
            .PreviewChangeAsync(MemberByAssistant, MineId, new BookingDetails(Tomorrow(10, 30), Tomorrow(11, 30), 3, "Design review"), Ct);

        Assert.True(previewed.IsSuccess);
        Assert.Equal(Tomorrow(10, 30), previewed.Value.Booking.Start);
        AssertNothingWritten(harness, [Mine()]);
    }

    [Fact]
    [Trait("Rule", "AGENT-7")]
    [Trait("Rule", "AGENT-2")]
    [Trait("Rule", "BOOK-4")]
    public async Task A_change_preview_of_another_members_booking_is_Forbidden_BOOK_4_word_for_word_as_change()
    {
        var details = new BookingDetails(Tomorrow(16), Tomorrow(17), 4, "Taken over");
        var changed = await ServiceHarness.ForBookings(All(), Theirs()).BookingService().ChangeAsync(MemberByAssistant, TheirsId, details, Ct);
        var harness = ServiceHarness.ForBookings(All(), Theirs());

        var previewed = await harness.BookingService().PreviewChangeAsync(MemberByAssistant, TheirsId, details, Ct);

        Assert.Equal([("BOOK-4", ViolationKind.Forbidden)], Words(previewed).Select(words => (words.RuleId, words.Kind)));
        Assert.Equal(Words(changed), Words(previewed));
        AssertNothingWritten(harness, [Theirs()]);
    }

    [Fact]
    [Trait("Rule", "AGENT-7")]
    [Trait("Rule", "AGENT-3")]
    public async Task A_cancel_preview_of_the_own_booking_returns_it_and_leaves_it_active()
    {
        var harness = ServiceHarness.ForBookings(All(), Mine());

        var previewed = await harness.BookingService().PreviewCancelAsync(MemberByAssistant, MineId, "Moved online", Ct);

        Assert.True(previewed.IsSuccess);
        Assert.Equal(MineId, previewed.Value.Booking.Id);
        Assert.Equal(Tomorrow(10), previewed.Value.Booking.Start);
        Assert.Equal("Larch", previewed.Value.Resource.Name);
        Assert.Equal(BookingStatus.Confirmed, Assert.Single(harness.Bookings.Committed).Status);
        AssertNothingWritten(harness, [Mine()]);
    }

    [Fact]
    [Trait("Rule", "AGENT-7")]
    [Trait("Rule", "BOOK-4")]
    public async Task A_cancel_preview_of_a_cancelled_booking_is_the_BOOK_4_conflict_cancel_would_give()
    {
        var cancelled = await ServiceHarness.ForBookings(All(), MineCancelled()).BookingService().CancelAsync(MemberByAssistant, MineId, null, Ct);
        var harness = ServiceHarness.ForBookings(All(), MineCancelled());

        var previewed = await harness.BookingService().PreviewCancelAsync(MemberByAssistant, MineId, null, Ct);

        Assert.Equal([("BOOK-4", ViolationKind.Conflict)], Words(previewed).Select(words => (words.RuleId, words.Kind)));
        Assert.Equal(Words(cancelled), Words(previewed));
        AssertNothingWritten(harness, [MineCancelled()]);
    }

    [Fact]
    [Trait("Rule", "AGENT-7")]
    [Trait("Rule", "AGENT-2")]
    [Trait("Rule", "BOOK-4")]
    public async Task A_cancel_preview_of_another_members_booking_is_Forbidden_BOOK_4()
    {
        var harness = ServiceHarness.ForBookings(All(), Theirs());

        var previewed = await harness.BookingService().PreviewCancelAsync(MemberByAssistant, TheirsId, null, Ct);

        Assert.Equal([("BOOK-4", ViolationKind.Forbidden)], Words(previewed).Select(words => (words.RuleId, words.Kind)));
        AssertNothingWritten(harness, [Theirs()]);
    }

    [Fact]
    [Trait("Rule", "AGENT-7")]
    [Trait("Rule", "BOOK-4")]
    public async Task An_admins_cancel_preview_of_another_members_booking_without_a_reason_is_the_BOOK_4_business_rule()
    {
        var harness = ServiceHarness.ForBookings(All(), Theirs());

        var previewed = await harness.BookingService().PreviewCancelAsync(AdminByAssistant, TheirsId, null, Ct);

        Assert.Equal([("BOOK-4", ViolationKind.BusinessRule)], Words(previewed).Select(words => (words.RuleId, words.Kind)));
        AssertNothingWritten(harness, [Theirs()]);
    }
}
