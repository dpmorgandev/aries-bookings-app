using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Domain.Constraints;
using Aries.Bookings.Domain.Resources;
using Aries.Bookings.Domain.Users;

namespace Aries.Bookings.Domain.Tests.Builders;

/// <summary>
/// What <see cref="ConstraintSet.Check"/> is asked by default: <see cref="ResourceBuilder"/>'s room (Larch, 6 seats),
/// for <see cref="UserBuilder"/>'s Member (Rowan Pike, no flags), tomorrow (Wed 25 Nov 2026) 10:00–11:00 UTC, 4
/// attendees, no other bookings, at <see cref="TestClock.Now"/>. A test overrides only the field under test.
/// </summary>
public sealed class BookingRequestBuilder
{
    public static readonly Guid AskedId = new("0193b2c0-0000-7000-8000-000000000a01");

    private Guid bookingId = AskedId;
    private Resource resource = new ResourceBuilder().Build();
    private User forUser = new UserBuilder().Build();
    private DateTimeOffset start = new(2026, 11, 25, 10, 0, 0, TimeSpan.Zero);
    private DateTimeOffset end = new(2026, 11, 25, 11, 0, 0, TimeSpan.Zero);
    private int? attendees = 4;
    private IReadOnlyList<Booking> forUserBookingsOfType = [];
    private DateTimeOffset now = TestClock.Now;

    public BookingRequestBuilder WithId(Guid value)
    {
        bookingId = value;
        return this;
    }

    public BookingRequestBuilder On(Resource value)
    {
        resource = value;
        return this;
    }

    public BookingRequestBuilder For(User value)
    {
        forUser = value;
        return this;
    }

    public BookingRequestBuilder From(DateTimeOffset startsAt, DateTimeOffset endsAt)
    {
        start = startsAt;
        end = endsAt;
        return this;
    }

    public BookingRequestBuilder WithAttendees(int? value)
    {
        attendees = value;
        return this;
    }

    public BookingRequestBuilder Holding(params Booking[] bookings)
    {
        forUserBookingsOfType = bookings;
        return this;
    }

    public BookingRequest Build() => new(bookingId, resource, forUser, start, end, attendees, forUserBookingsOfType, now);
}
