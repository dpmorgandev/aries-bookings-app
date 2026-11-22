using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Persistence.Records;
using Riok.Mapperly.Abstractions;

namespace Aries.Bookings.Persistence.Mappers;

[Mapper]
internal static partial class BookingMapper
{
    /// <summary>For an add. <c>Version</c> (xmin) belongs to the database.</summary>
    [MapProperty(nameof(Booking.Start), nameof(BookingRecord.StartsAt))]
    [MapProperty(nameof(Booking.End), nameof(BookingRecord.EndsAt))]
    [MapperIgnoreSource(nameof(Booking.IsActive))]
    [MapperIgnoreSource(nameof(Booking.ReleasedAt))]
    [MapperIgnoreTarget(nameof(BookingRecord.Version))]
    public static partial BookingRecord ToRecord(Booking booking);

    [MapProperty(nameof(Booking.Start), nameof(BookingRecord.StartsAt))]
    [MapProperty(nameof(Booking.End), nameof(BookingRecord.EndsAt))]
    [MapperIgnoreSource(nameof(Booking.IsActive))]
    [MapperIgnoreSource(nameof(Booking.ReleasedAt))]
    [MapperIgnoreTarget(nameof(BookingRecord.Version))]
    public static partial void Apply(Booking booking, BookingRecord record);

    public static Booking ToDomain(BookingRecord record) => Booking.Restore(
        record.Id,
        Enum.Parse<BookingKind>(record.Kind),
        record.ResourceId,
        record.StartsAt,
        record.EndsAt,
        record.BufferMinutes,
        record.OccupiedUntil,
        Enum.Parse<BookingStatus>(record.Status),
        record.ForUserId,
        record.MadeByUserId,
        record.Attendees,
        record.SeatsAtBooking,
        record.Title,
        record.Reason,
        record.CreatedAt,
        record.CancelledAt,
        record.CancelledByUserId,
        record.CancellationReason,
        record.DecidedAt,
        record.DecidedByUserId,
        record.CheckedInAt);
}
