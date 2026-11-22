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
/// Bug 3, item 13 (BOOK-7; api-contract C8.6.1.3, data-model C7, architecture C8): the auto-release is the system's
/// job, actor <see cref="Actor.System"/> (channel <c>System</c>, no user behind it). The use case never checked who ran
/// it, so any actor's call released due bookings in that actor's name. Any other actor, a Member, an Admin, or a user
/// who claims the System channel, is refused for its role (403 USER-2, as every role refusal is) before anything is
/// read or written: the due booking stays Confirmed, no entry is written and nothing is saved. The clock is Tue
/// 24/11/2026 09:00; Larch 08:30–10:00 is due (start + 15 min = 08:45 &lt; 09:00 &lt; 10:00), never checked in.
/// </summary>
public sealed class BookingServiceReleaseActorTests
{
    private static readonly Guid Due = new("0193b2c0-0000-7000-8000-000000000d01");

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static ServiceHarness Harness()
    {
        var due = new BookingBuilder().WithId(Due).OnResource(LarchId)
            .From(new DateTimeOffset(2026, 11, 24, 8, 30, 0, TimeSpan.Zero), new DateTimeOffset(2026, 11, 24, 10, 0, 0, TimeSpan.Zero))
            .For(BookingPeople.MemberId).Build();
        var harness = ServiceHarness.ForBookings(All(), due);
        harness.CateringItems.With(ConstraintWorld.Sandwiches());
        return harness;
    }

    private static async Task AssertRefusedAndNothingWrittenAsync(Actor actor)
    {
        var harness = Harness();

        var result = await harness.ConstrainedBookingService().ReleaseDueAsync(actor, Ct);

        Assert.False(result.IsSuccess, $"A release run by {actor} must be refused; only Actor.System runs it.");
        var refusal = Assert.Single(result.Violations);
        Assert.Equal(ViolationKind.Forbidden, refusal.Kind);
        Assert.Equal(RuleIds.User2, refusal.RuleId);
        Assert.Equal(BookingStatus.Confirmed, harness.Bookings.Committed.Single(booking => booking.Id == Due).Status);
        Assert.Empty(harness.AuditLog.Committed);
        Assert.Equal(0, harness.UnitOfWork.SaveCount);
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public async Task A_Member_running_the_release_is_refused_and_nothing_is_released_or_written() =>
        await AssertRefusedAndNothingWrittenAsync(BookingPeople.Member);

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public async Task An_Admin_running_the_release_is_refused_and_nothing_is_released_or_written() =>
        await AssertRefusedAndNothingWrittenAsync(ServiceHarness.Admin);

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public async Task A_user_claiming_the_System_channel_is_not_Actor_System_and_is_refused_with_nothing_written() =>
        await AssertRefusedAndNothingWrittenAsync(new Actor(BookingPeople.MemberId, Role.Member, Channel.System, null));
}
