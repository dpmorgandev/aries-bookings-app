namespace Aries.Bookings.Api.Tests.Builders;

/// <summary>One <c>bookings</c> row as data-model C6 defines it; <c>occupied_until</c> is <c>End + BufferMinutes</c>.</summary>
public sealed record TestBooking(
    Guid Id,
    string Kind,
    Guid ResourceId,
    DateTimeOffset Start,
    DateTimeOffset End,
    int BufferMinutes,
    string Status,
    Guid? ForUserId,
    Guid MadeByUserId,
    int? Attendees,
    int? SeatsAtBooking,
    string? Title,
    string? Reason,
    DateTimeOffset CreatedAt,
    DateTimeOffset? CancelledAt,
    Guid? CancelledByUserId,
    string? CancellationReason)
{
    public DateTimeOffset OccupiedUntil => End.AddMinutes(BufferMinutes);
}

/// <summary>
/// A confirmed booking by default: tomorrow (Wed 25 Nov 2026) 10:00–11:00 on <see cref="TestResourceBuilder"/>'s default
/// room, for and by <see cref="TestUserBuilder"/>'s default user, 4 attendees, no buffer. Tests set the resource and user.
/// </summary>
public sealed class TestBookingBuilder
{
    private Guid id = new("0193b2c0-0000-7000-8000-000000000901");
    private string kind = "Booking";
    private Guid resourceId = new("0193b2c0-0000-7000-8000-000000000401");
    private DateTimeOffset start = new(2026, 11, 25, 10, 0, 0, TimeSpan.Zero);
    private DateTimeOffset end = new(2026, 11, 25, 11, 0, 0, TimeSpan.Zero);
    private int bufferMinutes;
    private string status = "Confirmed";
    private Guid? forUserId = new Guid("0193b2c0-0000-7000-8000-000000000301");
    private Guid madeByUserId = new("0193b2c0-0000-7000-8000-000000000301");
    private int? attendees = 4;
    private int? seatsAtBooking = 6;
    private string? title = "Design review";
    private string? reason;
    private DateTimeOffset createdAt = new(2026, 11, 23, 9, 0, 0, TimeSpan.Zero);
    private DateTimeOffset? cancelledAt;
    private Guid? cancelledByUserId;
    private string? cancellationReason;

    public TestBookingBuilder WithId(Guid value)
    {
        id = value;
        return this;
    }

    public TestBookingBuilder OnResource(Guid value)
    {
        resourceId = value;
        return this;
    }

    public TestBookingBuilder From(DateTimeOffset startsAt, DateTimeOffset endsAt)
    {
        start = startsAt;
        end = endsAt;
        return this;
    }

    public TestBookingBuilder WithBuffer(int minutes)
    {
        bufferMinutes = minutes;
        return this;
    }

    public TestBookingBuilder For(Guid userId)
    {
        forUserId = userId;
        madeByUserId = userId;
        return this;
    }

    public TestBookingBuilder WithTitle(string value)
    {
        title = value;
        return this;
    }

    /// <summary>A booking with no title (data-model C6: <c>title</c> is nullable), as BOOK-8's invite summary meets it.</summary>
    public TestBookingBuilder WithoutTitle()
    {
        title = null;
        return this;
    }

    /// <summary>BOOK-10: made by <paramref name="userId"/> for the booking's for user (an admin booking on someone's behalf).</summary>
    public TestBookingBuilder MadeBy(Guid userId)
    {
        madeByUserId = userId;
        return this;
    }

    public TestBookingBuilder WithStatus(string value)
    {
        status = value;
        return this;
    }

    /// <summary>The people booked for and the resource's seats copied when it was made (data-model C6), which UTIL-4 divides by.</summary>
    public TestBookingBuilder WithAttendees(int people, int seatsWhenBooked)
    {
        attendees = people;
        seatsAtBooking = seatsWhenBooked;
        return this;
    }

    public TestBookingBuilder Cancelled(Guid byUserId, DateTimeOffset at, string? why)
    {
        status = "Cancelled";
        cancelledByUserId = byUserId;
        cancelledAt = at;
        cancellationReason = why;
        return this;
    }

    /// <summary>A block (RES-5): for nobody, no attendees or title, a reason, made by <paramref name="adminId"/>.</summary>
    public TestBookingBuilder AsBlock(Guid adminId, string why)
    {
        kind = "Block";
        forUserId = null;
        madeByUserId = adminId;
        attendees = null;
        seatsAtBooking = null;
        title = null;
        reason = why;
        return this;
    }

    public TestBooking Build() => new(
        id, kind, resourceId, start, end, bufferMinutes, status, forUserId, madeByUserId, attendees, seatsAtBooking, title, reason,
        createdAt, cancelledAt, cancelledByUserId, cancellationReason);
}
