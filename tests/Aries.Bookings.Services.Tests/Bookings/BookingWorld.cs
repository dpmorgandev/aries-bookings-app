using Aries.Bookings.Domain.Resources;
using Aries.Bookings.Services.Tests.Builders;

namespace Aries.Bookings.Services.Tests.Bookings;

/// <summary>
/// The rooms and car the booking use cases run against, and tomorrow's times (Wed 25 Nov 2026, GMT, so UTC = London).
/// Larch is the room asked for; Rowan fits instead; Birch is too small; Elm is retired; the car is another type.
/// </summary>
public static class BookingWorld
{
    public static readonly Guid LarchId = new("0193b2c0-0000-7000-8000-000000000201");
    public static readonly Guid RowanId = new("0193b2c0-0000-7000-8000-000000000202");
    public static readonly Guid BirchId = new("0193b2c0-0000-7000-8000-000000000203");
    public static readonly Guid ElmId = new("0193b2c0-0000-7000-8000-000000000204");
    public static readonly Guid CarId = new("0193b2c0-0000-7000-8000-000000000205");
    public static readonly Guid UnknownId = new("0193b2c0-0000-7000-8000-000000000299");

    public static readonly Guid ExistingBookingId = new("0193b2c0-0000-7000-8000-000000000811");
    public static readonly Guid SecondBookingId = new("0193b2c0-0000-7000-8000-000000000812");
    public static readonly Guid PastBookingId = new("0193b2c0-0000-7000-8000-000000000813");

    /// <summary>Tomorrow at <paramref name="hour"/>:<paramref name="minute"/> UTC.</summary>
    public static DateTimeOffset Tomorrow(int hour, int minute = 0) => new(2026, 11, 25, hour, minute, 0, TimeSpan.Zero);

    public static Resource Larch() => new ResourceBuilder().WithId(LarchId).WithName("Larch").WithSeats(6)
        .WithFeatures(RoomFeature.Screen, RoomFeature.Whiteboard).Build();

    public static Resource Rowan() => new ResourceBuilder().WithId(RowanId).WithName("Rowan").WithSeats(8)
        .WithFeatures(RoomFeature.Screen, RoomFeature.Whiteboard).Build();

    public static Resource Birch() => new ResourceBuilder().WithId(BirchId).WithName("Birch").WithSeats(2)
        .WithFeatures(RoomFeature.Screen, RoomFeature.Whiteboard).Build();

    public static Resource Elm() => new ResourceBuilder().WithId(ElmId).WithName("Elm").WithSeats(8)
        .WithFeatures(RoomFeature.Screen, RoomFeature.Whiteboard).Retired(new DateTimeOffset(2026, 11, 2, 12, 0, 0, TimeSpan.Zero)).Build();

    public static Resource Car() => new ResourceBuilder().WithId(CarId).WithName("Test Hatch").AsCar("TE26 HAT").Build();

    public static Resource[] All() => [Larch(), Rowan(), Birch(), Elm(), Car()];

    /// <summary>The booking a test asks for: tomorrow 10:00–11:00, 4 attendees, its own title.</summary>
    public static BookingDetails TenToEleven(string title = "Quarterly planning") => new(Tomorrow(10), Tomorrow(11), 4, title);

    /// <summary>An active booking already on Larch tomorrow 10:00–11:00, for the other Member.</summary>
    public static Domain.Bookings.Booking ExistingOnLarch() => new BookingBuilder().WithId(ExistingBookingId).OnResource(LarchId)
        .From(Tomorrow(10), Tomorrow(11)).For(BookingPeople.OtherMemberId).Build();
}
