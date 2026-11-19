using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Tests.Builders;

namespace Aries.Bookings.Domain.Tests.Bookings;

/// <summary>
/// BOOK-5 (<see cref="Booking.Change"/>): a reschedule or a change of attendees and title, every rule re-checked as if
/// the booking were new (BOOK-2 here), while it keeps its id, people and history and ignores its own old slot.
/// </summary>
public sealed class BookingChangeTests
{
    private static DateTimeOffset Tomorrow(int hour, int minute = 0) => new(2026, 11, 25, hour, minute, 0, TimeSpan.Zero);

    private static Result<Booking> Change(DateTimeOffset start, DateTimeOffset end, int bufferMinutes = 0) =>
        new BookingBuilder().Build().Change(new ResourceBuilder().Build(), start, end, 5, "Moved review", bufferMinutes, TestClock.Now);

    private static void AssertOnlyBook2(Result<Booking> result)
    {
        Assert.False(result.IsSuccess);
        Assert.NotEmpty(result.Violations);
        Assert.All(result.Violations, violation =>
        {
            Assert.Equal("BOOK-2", violation.RuleId);
            Assert.Equal(ViolationKind.BusinessRule, violation.Kind);
        });
    }

    [Fact]
    [Trait("Rule", "BOOK-5")]
    public void A_reschedule_moves_the_slot_and_keeps_the_id_people_and_creation_time()
    {
        var result = Change(Tomorrow(14), Tomorrow(15, 30));

        Assert.True(result.IsSuccess);
        var changed = result.Value;
        Assert.Equal(new Guid("0193b2c0-0000-7000-8000-000000000061"), changed.Id);
        Assert.Equal(Tomorrow(14), changed.Start);
        Assert.Equal(Tomorrow(15, 30), changed.End);
        Assert.Equal(Tomorrow(15, 30), changed.OccupiedUntil);
        Assert.Equal(5, changed.Attendees);
        Assert.Equal("Moved review", changed.Title);
        Assert.Equal(BookingBuilder.OwnerId, changed.ForUserId);
        Assert.Equal(BookingBuilder.OwnerId, changed.MadeByUserId);
        Assert.Equal(BookingStatus.Confirmed, changed.Status);
        Assert.Equal(new DateTimeOffset(2026, 11, 23, 9, 0, 0, TimeSpan.Zero), changed.CreatedAt);
    }

    [Fact]
    [Trait("Rule", "BOOK-5")]
    public void A_reschedule_takes_the_buffer_in_force_at_the_change()
    {
        var result = Change(Tomorrow(14), Tomorrow(15), bufferMinutes: 30);

        Assert.True(result.IsSuccess);
        Assert.Equal(Tomorrow(15, 30), result.Value.OccupiedUntil);
    }

    [Fact]
    [Trait("Rule", "BOOK-5")]
    [Trait("Rule", "BOOK-2")]
    public void A_change_to_an_end_before_the_start_fails_as_if_new()
    {
        AssertOnlyBook2(Change(Tomorrow(15), Tomorrow(14)));
    }

    [Fact]
    [Trait("Rule", "BOOK-5")]
    [Trait("Rule", "BOOK-2")]
    public void A_change_off_the_15_minute_grid_fails_as_if_new()
    {
        AssertOnlyBook2(Change(Tomorrow(14, 10), Tomorrow(15)));
    }

    [Fact]
    [Trait("Rule", "BOOK-5")]
    [Trait("Rule", "BOOK-2")]
    public void A_change_to_a_start_15_minutes_before_now_fails_as_if_new()
    {
        AssertOnlyBook2(Change(TestClock.Now.AddMinutes(-15), TestClock.Now.AddMinutes(45)));
    }

    [Fact]
    [Trait("Rule", "BOOK-5")]
    [Trait("Rule", "BOOK-2")]
    public void A_change_to_a_start_exactly_now_passes()
    {
        Assert.True(Change(TestClock.Now, TestClock.Now.AddHours(1)).IsSuccess);
    }

    [Fact]
    [Trait("Rule", "BOOK-5")]
    [Trait("Rule", "RES-2")]
    public void A_change_on_a_retired_resource_fails_with_RES_2_as_if_new()
    {
        var retired = new ResourceBuilder().Retired(new DateTimeOffset(2026, 11, 2, 12, 0, 0, TimeSpan.Zero)).Build();

        var result = new BookingBuilder().Build().Change(retired, Tomorrow(14), Tomorrow(15), 4, "Design review", 0, TestClock.Now);

        Assert.False(result.IsSuccess);
        Assert.Equal("RES-2", Assert.Single(result.Violations).RuleId);
    }

    [Fact]
    [Trait("Rule", "BOOK-5")]
    [Trait("Rule", "BOOK-1")]
    public void A_change_half_an_hour_later_ignores_its_own_old_slot()
    {
        var stored = new BookingBuilder().Build();

        var moved = stored.Change(new ResourceBuilder().Build(), Tomorrow(10, 30), Tomorrow(11, 30), 4, "Design review", 0, TestClock.Now);

        Assert.True(moved.IsSuccess);
        Assert.Null(moved.Value.FindClash([stored]));
    }

    [Fact]
    [Trait("Rule", "BOOK-5")]
    [Trait("Rule", "BOOK-1")]
    public void A_change_onto_another_booking_clashes_with_it()
    {
        var other = new BookingBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000063")).From(Tomorrow(14), Tomorrow(15)).Build();

        var moved = new BookingBuilder().Build().Change(new ResourceBuilder().Build(), Tomorrow(14, 30), Tomorrow(15, 30), 4, "Design review", 0, TestClock.Now);

        Assert.True(moved.IsSuccess);
        Assert.Equal(other.Id, moved.Value.FindClash([other])?.Id);
    }
}
