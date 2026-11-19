using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Domain.Tests.Builders;

namespace Aries.Bookings.Domain.Tests.Bookings;

/// <summary>
/// BOOK-1 in the domain (<see cref="Booking.FindClash"/>), testing C4: half-open <c>[Start, OccupiedUntil)</c>
/// intervals on the same resource; only active rows clash; a block clashes; a trailing buffer (CON-7) counts; a
/// booking never clashes with itself (BOOK-5). Each row is its own test.
/// </summary>
public sealed class BookingClashTests
{
    private static readonly Guid ExistingId = new("0193b2c0-0000-7000-8000-000000000091");
    private static readonly Guid AskedId = new("0193b2c0-0000-7000-8000-000000000092");
    private static readonly Guid OtherRoomId = new("0193b2c0-0000-7000-8000-000000000052");
    private static readonly Guid AdminId = new("0193b2c0-0000-7000-8000-000000000042");

    private static DateTimeOffset Tomorrow(int hour, int minute = 0) => new(2026, 11, 25, hour, minute, 0, TimeSpan.Zero);

    private static Booking Existing(int fromHour, int fromMinute, int toHour, int toMinute, int bufferMinutes = 0) =>
        new BookingBuilder().WithId(ExistingId).From(Tomorrow(fromHour, fromMinute), Tomorrow(toHour, toMinute)).WithBuffer(bufferMinutes).Build();

    private static Booking Asked(int fromHour, int fromMinute, int toHour, int toMinute, int bufferMinutes = 0) =>
        new BookingBuilder().WithId(AskedId).From(Tomorrow(fromHour, fromMinute), Tomorrow(toHour, toMinute)).WithBuffer(bufferMinutes).Build();

    [Fact]
    [Trait("Rule", "BOOK-1")]
    public void Asking_10_00_to_11_00_over_an_existing_10_30_to_11_30_clashes_with_it()
    {
        var existing = Existing(10, 30, 11, 30);

        var clash = Asked(10, 0, 11, 0).FindClash([existing]);

        Assert.NotNull(clash);
        Assert.Equal(ExistingId, clash.Id);
    }

    [Fact]
    [Trait("Rule", "BOOK-1")]
    public void Asking_10_00_to_11_00_over_an_existing_09_30_to_10_30_clashes()
    {
        Assert.Equal(ExistingId, Asked(10, 0, 11, 0).FindClash([Existing(9, 30, 10, 30)])?.Id);
    }

    [Fact]
    [Trait("Rule", "BOOK-1")]
    public void Asking_10_00_to_11_00_around_an_existing_10_15_to_10_45_clashes()
    {
        Assert.Equal(ExistingId, Asked(10, 0, 11, 0).FindClash([Existing(10, 15, 10, 45)])?.Id);
    }

    [Fact]
    [Trait("Rule", "BOOK-1")]
    public void Asking_the_exact_slot_of_an_existing_booking_clashes()
    {
        Assert.Equal(ExistingId, Asked(10, 0, 11, 0).FindClash([Existing(10, 0, 11, 0)])?.Id);
    }

    [Fact]
    [Trait("Rule", "BOOK-1")]
    public void Asking_11_00_to_12_00_after_an_existing_10_00_to_11_00_does_not_clash_because_intervals_are_half_open()
    {
        Assert.Null(Asked(11, 0, 12, 0).FindClash([Existing(10, 0, 11, 0)]));
    }

    [Fact]
    [Trait("Rule", "BOOK-1")]
    public void Asking_09_00_to_10_00_before_an_existing_10_00_to_11_00_does_not_clash()
    {
        Assert.Null(Asked(9, 0, 10, 0).FindClash([Existing(10, 0, 11, 0)]));
    }

    [Fact]
    [Trait("Rule", "BOOK-1")]
    public void Asking_10_45_to_11_45_over_the_last_quarter_of_an_existing_10_00_to_11_00_clashes()
    {
        Assert.Equal(ExistingId, Asked(10, 45, 11, 45).FindClash([Existing(10, 0, 11, 0)])?.Id);
    }

    [Fact]
    [Trait("Rule", "BOOK-1")]
    [Trait("Rule", "BOOK-4")]
    public void An_overlapping_cancelled_booking_does_not_clash()
    {
        var cancelled = new BookingBuilder().WithId(ExistingId).From(Tomorrow(10, 30), Tomorrow(11, 30))
            .Cancelled(BookingBuilder.OwnerId, TestClock.Now, null).Build();

        Assert.Null(Asked(10, 0, 11, 0).FindClash([cancelled]));
    }

    [Fact]
    [Trait("Rule", "BOOK-1")]
    public void An_overlapping_rejected_booking_does_not_clash()
    {
        var rejected = new BookingBuilder().WithId(ExistingId).From(Tomorrow(10, 30), Tomorrow(11, 30)).WithStatus(BookingStatus.Rejected).Build();

        Assert.Null(Asked(10, 0, 11, 0).FindClash([rejected]));
    }

    [Fact]
    [Trait("Rule", "BOOK-1")]
    public void An_overlapping_pending_booking_clashes_because_pending_holds_its_slot()
    {
        var pending = new BookingBuilder().WithId(ExistingId).From(Tomorrow(10, 30), Tomorrow(11, 30)).WithStatus(BookingStatus.Pending).Build();

        Assert.Equal(ExistingId, Asked(10, 0, 11, 0).FindClash([pending])?.Id);
    }

    [Fact]
    [Trait("Rule", "BOOK-1")]
    [Trait("Rule", "RES-5")]
    public void An_overlapping_block_clashes()
    {
        var block = new BookingBuilder().WithId(ExistingId).From(Tomorrow(8), Tomorrow(18)).AsBlock(AdminId, "Refit: new carpet").Build();

        Assert.Equal(ExistingId, Asked(10, 0, 11, 0).FindClash([block])?.Id);
    }

    [Fact]
    [Trait("Rule", "BOOK-1")]
    public void An_overlapping_booking_on_another_resource_does_not_clash()
    {
        var elsewhere = new BookingBuilder().WithId(ExistingId).OnResource(OtherRoomId).From(Tomorrow(10), Tomorrow(11)).Build();

        Assert.Null(Asked(10, 0, 11, 0).FindClash([elsewhere]));
    }

    [Fact]
    [Trait("Rule", "BOOK-1")]
    public void Starting_inside_an_existing_bookings_30_minute_buffer_clashes()
    {
        Assert.Equal(ExistingId, Asked(11, 15, 12, 15).FindClash([Existing(10, 0, 11, 0, bufferMinutes: 30)])?.Id);
    }

    [Fact]
    [Trait("Rule", "BOOK-1")]
    public void Starting_where_an_existing_bookings_30_minute_buffer_ends_does_not_clash()
    {
        Assert.Null(Asked(11, 30, 12, 30).FindClash([Existing(10, 0, 11, 0, bufferMinutes: 30)]));
    }

    [Fact]
    [Trait("Rule", "BOOK-1")]
    public void A_new_bookings_own_buffer_reaching_into_an_existing_booking_clashes()
    {
        Assert.Equal(ExistingId, Asked(9, 0, 10, 0, bufferMinutes: 30).FindClash([Existing(10, 15, 11, 0)])?.Id);
    }

    [Fact]
    [Trait("Rule", "BOOK-1")]
    [Trait("Rule", "BOOK-5")]
    public void A_booking_never_clashes_with_its_own_stored_row()
    {
        var stored = new BookingBuilder().WithId(AskedId).From(Tomorrow(10), Tomorrow(11)).Build();
        var moved = new BookingBuilder().WithId(AskedId).From(Tomorrow(10, 30), Tomorrow(11, 30)).Build();

        Assert.Null(moved.FindClash([stored]));
    }

    [Fact]
    [Trait("Rule", "BOOK-1")]
    public void With_no_other_bookings_there_is_no_clash()
    {
        Assert.Null(Asked(10, 0, 11, 0).FindClash([]));
    }
}
