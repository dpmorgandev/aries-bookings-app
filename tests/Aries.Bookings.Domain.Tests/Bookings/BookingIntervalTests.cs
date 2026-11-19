using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Resources;
using Aries.Bookings.Domain.Tests.Builders;

namespace Aries.Bookings.Domain.Tests.Bookings;

/// <summary>
/// BOOK-2 (valid interval) on <see cref="Booking.Create"/> at its edges, testing C4: end after start, both on the
/// 15-minute grid, start not in the past by the test clock. Also RES-2 (a retired resource refuses new bookings) and
/// what a new booking holds. Each row is its own test.
/// </summary>
public sealed class BookingIntervalTests
{
    private static readonly Guid NewId = new("0193b2c0-0000-7000-8000-000000000081");
    private static readonly Guid MemberId = BookingBuilder.OwnerId;

    private static DateTimeOffset Tomorrow(int hour, int minute = 0, int second = 0) => new(2026, 11, 25, hour, minute, second, TimeSpan.Zero);

    private static Result<Booking> Create(
        DateTimeOffset start, DateTimeOffset end, DateTimeOffset? now = null, Resource? resource = null, int bufferMinutes = 0) =>
        Booking.Create(NewId, resource ?? new ResourceBuilder().Build(), MemberId, MemberId, start, end, 4, "Quarterly planning", bufferMinutes, now ?? TestClock.Now);

    private static void AssertOnlyBook2(Result<Booking> result)
    {
        Assert.False(result.IsSuccess);
        Assert.NotEmpty(result.Violations);
        Assert.All(result.Violations, violation =>
        {
            Assert.Equal("BOOK-2", violation.RuleId);
            Assert.Equal(ViolationKind.BusinessRule, violation.Kind);
            Assert.False(string.IsNullOrWhiteSpace(violation.Message));
        });
    }

    [Fact]
    [Trait("Rule", "BOOK-2")]
    public void An_end_equal_to_the_start_fails()
    {
        AssertOnlyBook2(Create(Tomorrow(10), Tomorrow(10)));
    }

    [Fact]
    [Trait("Rule", "BOOK-2")]
    public void An_end_before_the_start_fails()
    {
        AssertOnlyBook2(Create(Tomorrow(11), Tomorrow(10)));
    }

    [Fact]
    [Trait("Rule", "BOOK-2")]
    public void An_end_one_grid_step_after_the_start_10_00_to_10_15_passes()
    {
        Assert.True(Create(Tomorrow(10), Tomorrow(10, 15)).IsSuccess);
    }

    [Fact]
    [Trait("Rule", "BOOK-2")]
    public void A_start_at_10_05_off_the_grid_fails()
    {
        AssertOnlyBook2(Create(Tomorrow(10, 5), Tomorrow(11)));
    }

    [Fact]
    [Trait("Rule", "BOOK-2")]
    public void A_start_at_10_14_just_before_the_grid_fails()
    {
        AssertOnlyBook2(Create(Tomorrow(10, 14), Tomorrow(11)));
    }

    [Fact]
    [Trait("Rule", "BOOK-2")]
    public void An_end_at_10_50_off_the_grid_fails()
    {
        AssertOnlyBook2(Create(Tomorrow(10), Tomorrow(10, 50)));
    }

    [Fact]
    [Trait("Rule", "BOOK-2")]
    public void A_start_30_seconds_past_the_grid_fails()
    {
        AssertOnlyBook2(Create(Tomorrow(10, 0, 30), Tomorrow(11)));
    }

    [Fact]
    [Trait("Rule", "BOOK-2")]
    public void A_start_15_minutes_before_now_fails()
    {
        AssertOnlyBook2(Create(TestClock.Now.AddMinutes(-15), TestClock.Now.AddMinutes(45)));
    }

    [Fact]
    [Trait("Rule", "BOOK-2")]
    public void A_start_exactly_now_on_the_grid_passes()
    {
        Assert.True(Create(TestClock.Now, TestClock.Now.AddHours(1)).IsSuccess);
    }

    [Fact]
    [Trait("Rule", "BOOK-2")]
    public void A_start_at_now_rounded_up_to_the_grid_passes()
    {
        var now = TestClock.Now.AddMinutes(7);

        Assert.True(Create(TestClock.Now.AddMinutes(15), TestClock.Now.AddMinutes(75), now).IsSuccess);
    }

    [Fact]
    [Trait("Rule", "BOOK-2")]
    public void A_grid_start_seven_minutes_before_now_fails()
    {
        var now = TestClock.Now.AddMinutes(7);

        AssertOnlyBook2(Create(TestClock.Now, TestClock.Now.AddHours(1), now));
    }

    [Fact]
    [Trait("Rule", "BOOK-2")]
    public void A_grid_slot_on_a_BST_day_passes_because_the_grid_is_read_in_London_time()
    {
        var start = new DateTimeOffset(2027, 6, 15, 9, 15, 0, TimeSpan.Zero);

        Assert.True(Create(start, start.AddMinutes(45)).IsSuccess);
    }

    [Fact]
    [Trait("Rule", "BOOK-2")]
    public void Every_BOOK_2_failure_is_returned_together()
    {
        var result = Create(Tomorrow(11, 5), Tomorrow(10, 50));

        AssertOnlyBook2(result);
        Assert.True(result.Violations.Count >= 2, "Backwards and off the grid are two BOOK-2 failures, all returned (BOOK-3's spirit, architecture C4).");
    }

    [Fact]
    [Trait("Rule", "RES-2")]
    public void Booking_a_retired_resource_fails_with_RES_2()
    {
        var retired = new ResourceBuilder().Retired(new DateTimeOffset(2026, 11, 2, 12, 0, 0, TimeSpan.Zero)).Build();

        var result = Create(Tomorrow(10), Tomorrow(11), resource: retired);

        Assert.False(result.IsSuccess);
        var violation = Assert.Single(result.Violations);
        Assert.Equal("RES-2", violation.RuleId);
        Assert.Equal(ViolationKind.BusinessRule, violation.Kind);
    }

    [Fact]
    [Trait("Rule", "BOOK-1")]
    public void A_new_booking_is_confirmed_holds_its_fields_and_was_created_now()
    {
        var result = Create(Tomorrow(10), Tomorrow(11));

        Assert.True(result.IsSuccess);
        var booking = result.Value;
        Assert.Equal(NewId, booking.Id);
        Assert.Equal(BookingKind.Booking, booking.Kind);
        Assert.Equal(BookingStatus.Confirmed, booking.Status);
        Assert.True(booking.IsActive);
        Assert.Equal(BookingBuilder.DefaultResourceId, booking.ResourceId);
        Assert.Equal(Tomorrow(10), booking.Start);
        Assert.Equal(Tomorrow(11), booking.End);
        Assert.Equal(MemberId, booking.ForUserId);
        Assert.Equal(MemberId, booking.MadeByUserId);
        Assert.Equal(4, booking.Attendees);
        Assert.Equal(6, booking.SeatsAtBooking);
        Assert.Equal("Quarterly planning", booking.Title);
        Assert.Null(booking.Reason);
        Assert.Equal(TestClock.Now, booking.CreatedAt);
        Assert.Null(booking.CancelledAt);
    }

    [Fact]
    [Trait("Rule", "BOOK-1")]
    public void A_new_booking_with_a_30_minute_buffer_holds_its_slot_until_30_minutes_after_its_end()
    {
        var result = Create(Tomorrow(10), Tomorrow(11), bufferMinutes: 30);

        Assert.True(result.IsSuccess);
        Assert.Equal(30, result.Value.BufferMinutes);
        Assert.Equal(Tomorrow(11, 30), result.Value.OccupiedUntil);
        Assert.Equal(Tomorrow(11), result.Value.End);
    }

    [Fact]
    [Trait("Rule", "BOOK-1")]
    public void A_new_booking_with_no_buffer_holds_its_slot_until_its_end()
    {
        var result = Create(Tomorrow(10), Tomorrow(11));

        Assert.True(result.IsSuccess);
        Assert.Equal(Tomorrow(11), result.Value.OccupiedUntil);
    }

    [Fact]
    [Trait("Rule", "BOOK-2")]
    public void A_start_given_with_a_plus_01_00_offset_is_stored_in_UTC()
    {
        var start = new DateTimeOffset(2026, 11, 25, 11, 0, 0, TimeSpan.FromHours(1));

        var result = Create(start, start.AddHours(1));

        Assert.True(result.IsSuccess);
        Assert.Equal(TimeSpan.Zero, result.Value.Start.Offset);
        Assert.Equal(Tomorrow(10), result.Value.Start);
    }
}
