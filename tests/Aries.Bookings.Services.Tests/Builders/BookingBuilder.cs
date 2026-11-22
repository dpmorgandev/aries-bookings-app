using Aries.Bookings.Domain.Bookings;

namespace Aries.Bookings.Services.Tests.Builders;

/// <summary>
/// A confirmed booking by default, rebuilt as Persistence would (no rule runs): tomorrow (Wed 25 Nov) 10:00–11:00 on
/// <see cref="ResourceBuilder"/>'s default room, for and by <see cref="BookingPeople.MemberId"/>, no buffer.
/// </summary>
public sealed class BookingBuilder
{
    private Guid id = new("0193b2c0-0000-7000-8000-000000000801");
    private BookingKind kind = BookingKind.Booking;
    private Guid resourceId = new("0193b2c0-0000-7000-8000-000000000201");
    private DateTimeOffset start = new(2026, 11, 25, 10, 0, 0, TimeSpan.Zero);
    private DateTimeOffset end = new(2026, 11, 25, 11, 0, 0, TimeSpan.Zero);
    private int bufferMinutes;
    private BookingStatus status = BookingStatus.Confirmed;
    private Guid? forUserId = BookingPeople.MemberId;
    private Guid madeByUserId = BookingPeople.MemberId;
    private int? attendees = 4;
    private int? seatsAtBooking = 6;
    private string? title = "Design review";
    private string? reason;
    private DateTimeOffset createdAt = new(2026, 11, 23, 9, 0, 0, TimeSpan.Zero);
    private DateTimeOffset? cancelledAt;
    private Guid? cancelledByUserId;
    private string? cancellationReason;
    private DateTimeOffset? checkedInAt;

    public BookingBuilder WithId(Guid value)
    {
        id = value;
        return this;
    }

    public BookingBuilder OnResource(Guid value)
    {
        resourceId = value;
        return this;
    }

    public BookingBuilder From(DateTimeOffset startsAt, DateTimeOffset endsAt)
    {
        start = startsAt;
        end = endsAt;
        return this;
    }

    public BookingBuilder WithBuffer(int minutes)
    {
        bufferMinutes = minutes;
        return this;
    }

    public BookingBuilder For(Guid userId)
    {
        forUserId = userId;
        madeByUserId = userId;
        return this;
    }

    public BookingBuilder WithStatus(BookingStatus value)
    {
        status = value;
        return this;
    }

    public BookingBuilder WithAttendees(int value)
    {
        attendees = value;
        return this;
    }

    public BookingBuilder Cancelled(Guid byUserId, DateTimeOffset at, string? why)
    {
        status = BookingStatus.Cancelled;
        cancelledByUserId = byUserId;
        cancelledAt = at;
        cancellationReason = why;
        return this;
    }

    /// <summary>BOOK-10: made by <paramref name="userId"/> for the booking's for user (an admin booking on someone's behalf).</summary>
    public BookingBuilder MadeBy(Guid userId)
    {
        madeByUserId = userId;
        return this;
    }

    /// <summary>BOOK-7: checked in at <paramref name="at"/> (api-contract C8.6.1).</summary>
    public BookingBuilder CheckedIn(DateTimeOffset at)
    {
        checkedInAt = at;
        return this;
    }

    /// <summary>A block (RES-5): for nobody, no attendees or title, a reason, made by <paramref name="adminId"/>.</summary>
    public BookingBuilder AsBlock(Guid adminId, string why)
    {
        kind = BookingKind.Block;
        forUserId = null;
        madeByUserId = adminId;
        attendees = null;
        seatsAtBooking = null;
        title = null;
        reason = why;
        return this;
    }

    public Booking Build() => Booking.Restore(
        id,
        kind,
        resourceId,
        start,
        end,
        bufferMinutes,
        end.AddMinutes(bufferMinutes),
        status,
        forUserId,
        madeByUserId,
        attendees,
        seatsAtBooking,
        title,
        reason,
        createdAt,
        cancelledAt,
        cancelledByUserId,
        cancellationReason,
        decidedAt: null,
        decidedByUserId: null,
        checkedInAt);
}
