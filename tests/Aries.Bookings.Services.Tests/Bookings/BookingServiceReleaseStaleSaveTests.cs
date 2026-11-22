using Aries.Bookings.Domain.Audit;
using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Services.Tests.Builders;
using Aries.Bookings.Services.Tests.Constraints;
using Aries.Bookings.Services.Tests.Support;
using static Aries.Bookings.Services.Tests.Bookings.BookingWorld;

namespace Aries.Bookings.Services.Tests.Bookings;

/// <summary>
/// F8-2.3 (BOOK-7, api-contract C8.6.1.3: the job "runs once a minute", so each run decides again): a release run whose
/// one save is stale (a <see cref="PersistenceConflictException"/> with <see cref="ConflictReason.Concurrency"/>, a
/// changed <c>xmin</c>) is refused with a BOOK-7 <c>Conflict</c> and commits nothing; the next run, with the save
/// working again, releases both bookings. The bookings are Larch and Rowan, Wed 25/11/2026 10:00–11:00 London (GMT).
/// </summary>
public sealed class BookingServiceReleaseStaleSaveTests
{
    private static readonly Guid OnLarch = new("0193b2c0-0000-7000-8000-000000000c31");
    private static readonly Guid OnRowan = new("0193b2c0-0000-7000-8000-000000000c32");
    private static readonly Guid LarchOrderId = new("0193b2c0-0000-7000-8000-000000000c33");

    private static readonly DateTimeOffset Tomorrow10 = new(2026, 11, 25, 10, 0, 0, TimeSpan.Zero);

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static ServiceHarness Harness()
    {
        var harness = ServiceHarness.ForBookings(
            All(),
            new BookingBuilder().WithId(OnLarch).OnResource(LarchId).From(Tomorrow10, Tomorrow10.AddHours(1)).For(BookingPeople.MemberId).Build(),
            new BookingBuilder().WithId(OnRowan).OnResource(RowanId).From(Tomorrow10, Tomorrow10.AddHours(1)).For(BookingPeople.OtherMemberId).Build());
        harness.CateringItems.With(ConstraintWorld.Sandwiches());
        harness.CateringOrders.With(CateringOrder.Restore(
            LarchOrderId, OnLarch, ConstraintWorld.SandwichesId, 4, "No nuts", CateringOrderStatus.Active, TestClock.Now.AddDays(-2), null));
        harness.Clock.SetUtcNow(Tomorrow10.AddMinutes(16));
        return harness;
    }

    private static BookingStatus StatusOf(ServiceHarness harness, Guid id) => harness.Bookings.Committed.Single(booking => booking.Id == id).Status;

    private static IReadOnlyList<AuditEntry> Releases(ServiceHarness harness) =>
        [.. harness.AuditLog.Committed.Where(entry => entry.Action == "booking.released")];

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public async Task A_run_whose_save_is_stale_is_a_BOOK_7_conflict_and_commits_nothing()
    {
        var harness = Harness();
        harness.UnitOfWork.FailSaveWith = new PersistenceConflictException(ConflictReason.Concurrency);

        var result = await harness.ConstrainedBookingService().ReleaseDueAsync(Actor.System, Ct);

        Assert.False(result.IsSuccess);
        var violation = Assert.Single(result.Violations);
        Assert.Equal("BOOK-7", violation.RuleId);
        Assert.Equal(ViolationKind.Conflict, violation.Kind);
        Assert.Equal(BookingStatus.Confirmed, StatusOf(harness, OnLarch));
        Assert.Equal(BookingStatus.Confirmed, StatusOf(harness, OnRowan));
        Assert.Empty(Releases(harness));
        Assert.Equal(CateringOrderStatus.Active, Assert.Single(harness.CateringOrders.Committed).Status);
        Assert.Equal(0, harness.UnitOfWork.StagedCount);
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    [Trait("Rule", "AUDIT-1")]
    [Trait("Rule", "RES-4")]
    public async Task After_a_stale_save_the_next_run_one_minute_later_releases_both_bookings_and_cancels_the_order()
    {
        var harness = Harness();
        var service = harness.ConstrainedBookingService();
        harness.UnitOfWork.FailSaveWith = new PersistenceConflictException(ConflictReason.Concurrency);
        var stale = await service.ReleaseDueAsync(Actor.System, Ct);
        Assert.False(stale.IsSuccess);
        harness.UnitOfWork.FailSaveWith = null;
        harness.Clock.Advance(TimeSpan.FromMinutes(1));
        var nextRun = Tomorrow10.AddMinutes(17);

        var result = await service.ReleaseDueAsync(Actor.System, Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal([OnLarch, OnRowan], result.Value.Order());
        Assert.Equal(BookingStatus.Released, StatusOf(harness, OnLarch));
        Assert.Equal(BookingStatus.Released, StatusOf(harness, OnRowan));
        var entries = Releases(harness);
        Assert.Equal([OnLarch, OnRowan], entries.Select(entry => entry.EntityId).Order());
        Assert.All(entries, entry =>
        {
            Assert.Equal(Channel.System, entry.Channel);
            Assert.Null(entry.ActorUserId);
            Assert.Equal(nextRun, entry.OccurredAt);
        });
        var order = Assert.Single(harness.CateringOrders.Committed);
        Assert.Equal(CateringOrderStatus.Cancelled, order.Status);
        Assert.Equal(nextRun, order.CancelledAt);
    }
}
