using Aries.Bookings.Domain.Constraints;
using Aries.Bookings.Domain.Tests.Builders;

namespace Aries.Bookings.Domain.Tests.Constraints;

/// <summary>
/// CON-2 (<c>start − now ≥ minutes</c>) and CON-3 (<c>start ≤ now + days</c>) at their boundaries, by the test clock
/// (testing C4; <see cref="TestClock.Now"/> is Tue 24 Nov 2026 09:00 UTC). Each row its own test.
/// </summary>
public sealed class NoticeAndHorizonTests
{
    private static readonly TimeSpan Hour = TimeSpan.FromHours(1);

    private static BookingRequest StartingIn(TimeSpan fromNow) =>
        new BookingRequestBuilder().From(TestClock.Now + fromNow, TestClock.Now + fromNow + Hour).Build();

    private static ConstraintSet OneDayNotice() => ConstraintSets.Of(new MinNotice(1440));

    private static ConstraintSet SixtyDays() => ConstraintSets.Of(new Horizon(60));

    [Fact]
    [Trait("Rule", "CON-2")]
    public void A_start_exactly_24_h_from_now_passes_a_24_h_notice()
    {
        Assert.Empty(OneDayNotice().Check(StartingIn(TimeSpan.FromHours(24))));
    }

    [Fact]
    [Trait("Rule", "CON-2")]
    public void A_start_24_h_15_min_from_now_passes_a_24_h_notice()
    {
        Assert.Empty(OneDayNotice().Check(StartingIn(TimeSpan.FromMinutes(1455))));
    }

    [Fact]
    [Trait("Rule", "CON-2")]
    public void A_start_23_h_45_min_from_now_fails_CON_2()
    {
        ConstraintAssert.Only(OneDayNotice().Check(StartingIn(TimeSpan.FromMinutes(1425))), "CON-2");
    }

    [Fact]
    [Trait("Rule", "CON-2")]
    public void A_start_15_min_from_now_fails_a_24_h_notice()
    {
        ConstraintAssert.Only(OneDayNotice().Check(StartingIn(TimeSpan.FromMinutes(15))), "CON-2");
    }

    [Fact]
    [Trait("Rule", "CON-3")]
    public void A_start_exactly_60_days_from_now_passes()
    {
        Assert.Empty(SixtyDays().Check(StartingIn(TimeSpan.FromDays(60))));
    }

    [Fact]
    [Trait("Rule", "CON-3")]
    public void A_start_59_days_23_h_45_min_from_now_passes()
    {
        Assert.Empty(SixtyDays().Check(StartingIn(TimeSpan.FromDays(60) - TimeSpan.FromMinutes(15))));
    }

    [Fact]
    [Trait("Rule", "CON-3")]
    public void A_start_60_days_and_15_min_from_now_fails_CON_3()
    {
        ConstraintAssert.Only(SixtyDays().Check(StartingIn(TimeSpan.FromDays(60) + TimeSpan.FromMinutes(15))), "CON-3");
    }
}
