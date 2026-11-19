using System.Globalization;
using System.Text.Json;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Persistence.Records;

namespace Aries.Bookings.Persistence.Seed;

/// <summary>
/// DATA-2's bookings (data-model C10): <see cref="SeedBookingData"/>'s rows, shifted by whole weeks so the demo
/// stays around the start's week, with the audit entries AUDIT-1 would hold for them. Written as records, so past
/// rows need not pass BOOK-2; the C4 constraint still guards them.
/// </summary>
internal static class SeedBookings
{
    private const string CreatedReason = "Seeded demo data";
    private const string DateFormat = "yyyy-MM-dd'T'HH:mm";
    private const string AuditInstantFormat = "yyyy-MM-dd'T'HH:mm:ss'Z'";
    private const int ColumnCount = 17;
    private static readonly DateTimeOffset SeedNow = new(2026, 11, 23, 10, 0, 0, TimeSpan.Zero);
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    private sealed record Change(string? Before, string? After);

    public static (IReadOnlyList<BookingRecord> Bookings, IReadOnlyList<AuditEntryRecord> Audit) Build(DateTimeOffset now)
    {
        var shiftDays = WholeWeeksFromSeedNow(now) * 7;
        var bookings = SeedBookingData.Rows
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(line => ToRecord(line.Split('|'), shiftDays))
            .ToList();
        var audit = bookings.SelectMany(AuditOf).OrderBy(entry => entry.OccurredAt).ToList();
        return (bookings, audit);
    }

    /// <summary>The whole weeks between seed.json's London week (Monday to Sunday) and the start's.</summary>
    private static int WholeWeeksFromSeedNow(DateTimeOffset now) =>
        (MondayOf(OfficeTime.DateOf(now)).DayNumber - MondayOf(OfficeTime.DateOf(SeedNow)).DayNumber) / 7;

    private static DateOnly MondayOf(DateOnly date) => date.AddDays(-(((int)date.DayOfWeek + 6) % 7));

    /// <summary>
    /// Moves an instant by whole days and corrects for a clock change in between, so London's wall time (and the
    /// 15-minute grid) holds in both GMT and BST.
    /// </summary>
    private static DateTimeOffset Shift(DateTimeOffset instant, int days)
    {
        var shifted = instant.AddDays(days);
        return shifted + (LondonOffset(instant) - LondonOffset(shifted));
    }

    private static TimeSpan LondonOffset(DateTimeOffset instant) => OfficeTime.ToLocal(instant) - instant.UtcDateTime;

    private static BookingRecord ToRecord(string[] columns, int shiftDays)
    {
        if (columns.Length != ColumnCount)
        {
            throw new InvalidOperationException($"Seed booking row has {columns.Length} columns, expected {ColumnCount}.");
        }

        var end = Instant(columns[4], shiftDays);
        var buffer = int.Parse(columns[5], CultureInfo.InvariantCulture);
        return new BookingRecord
        {
            Id = DemoSeed.SeedId(4, Number(columns[0])),
            Kind = columns[1],
            ResourceId = DemoSeed.SeedId(2, Number(columns[2])),
            StartsAt = Instant(columns[3], shiftDays),
            EndsAt = end,
            OccupiedUntil = end.AddMinutes(buffer),
            BufferMinutes = buffer,
            Status = columns[6],
            ForUserId = UserId(columns[7]),
            MadeByUserId = DemoSeed.SeedId(1, Number(columns[8])),
            Attendees = OptionalNumber(columns[9]),
            SeatsAtBooking = OptionalNumber(columns[10]),
            Title = Text(columns[11]),
            Reason = Text(columns[12]),
            CreatedAt = Instant(columns[13], shiftDays),
            CancelledAt = OptionalInstant(columns[14], shiftDays),
            CancelledByUserId = UserId(columns[15]),
            CancellationReason = Text(columns[16]),
        };
    }

    private static int Number(string column) => int.Parse(column, CultureInfo.InvariantCulture);

    private static int? OptionalNumber(string column) => column.Length == 0 ? null : Number(column);

    private static string? Text(string column) => column.Length == 0 ? null : column;

    private static Guid? UserId(string column) => OptionalNumber(column) is { } number ? DemoSeed.SeedId(1, number) : null;

    private static DateTimeOffset Instant(string column, int shiftDays) => Shift(
        DateTimeOffset.ParseExact(column, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal), shiftDays);

    private static DateTimeOffset? OptionalInstant(string column, int shiftDays) =>
        column.Length == 0 ? null : Instant(column, shiftDays);

    /// <summary>A <c>booking.created</c> (or <c>block.created</c>) entry, and a <c>booking.cancelled</c> one for a cancelled booking (AUDIT-1).</summary>
    private static IEnumerable<AuditEntryRecord> AuditOf(BookingRecord booking)
    {
        var isBlock = booking.Kind == "Block";
        yield return new AuditEntryRecord
        {
            OccurredAt = booking.CreatedAt,
            ActorUserId = booking.MadeByUserId,
            Channel = "System",
            Action = isBlock ? "block.created" : "booking.created",
            EntityType = isBlock ? "Block" : "Booking",
            EntityId = booking.Id,
            ResourceId = booking.ResourceId,
            Changes = ChangesJson(CreatedChanges(booking)),
            Reason = isBlock ? booking.Reason : CreatedReason,
        };

        if (booking.Status == "Cancelled")
        {
            yield return new AuditEntryRecord
            {
                OccurredAt = booking.CancelledAt!.Value,
                ActorUserId = booking.CancelledByUserId,
                Channel = "System",
                Action = "booking.cancelled",
                EntityType = "Booking",
                EntityId = booking.Id,
                ResourceId = booking.ResourceId,
                Changes = ChangesJson(CancelledChanges(booking)),
                Reason = booking.CancellationReason,
            };
        }
    }

    private static Dictionary<string, Change> CreatedChanges(BookingRecord booking)
    {
        var changes = new Dictionary<string, Change>
        {
            ["status"] = new(null, booking.Status == "Pending" ? "Pending" : "Confirmed"),
            ["start"] = new(null, booking.StartsAt.ToString(AuditInstantFormat, CultureInfo.InvariantCulture)),
            ["end"] = new(null, booking.EndsAt.ToString(AuditInstantFormat, CultureInfo.InvariantCulture)),
        };
        AddIfSet(changes, "attendees", booking.Attendees?.ToString(CultureInfo.InvariantCulture));
        AddIfSet(changes, "title", booking.Title);
        AddIfSet(changes, "reason", booking.Reason);
        return changes;
    }

    private static Dictionary<string, Change> CancelledChanges(BookingRecord booking) => new()
    {
        ["status"] = new("Confirmed", "Cancelled"),
        ["cancelledAt"] = new(null, booking.CancelledAt!.Value.ToString(AuditInstantFormat, CultureInfo.InvariantCulture)),
        ["cancelledBy"] = new(null, booking.CancelledByUserId?.ToString()),
        ["cancellationReason"] = new(null, booking.CancellationReason),
    };

    private static void AddIfSet(Dictionary<string, Change> changes, string field, string? after)
    {
        if (after is not null)
        {
            changes[field] = new Change(null, after);
        }
    }

    private static string ChangesJson(Dictionary<string, Change> changes) => JsonSerializer.Serialize(changes, Json);
}
