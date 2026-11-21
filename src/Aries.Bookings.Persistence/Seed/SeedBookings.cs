using System.Globalization;
using System.Text.RegularExpressions;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Persistence.Records;

namespace Aries.Bookings.Persistence.Seed;

/// <summary>
/// DATA-2's bookings, catering orders and audit log (data-model C10): <see cref="SeedBookingData"/>'s rows, shifted by
/// whole weeks so the demo stays around the start's week. Written as records, so past rows need not pass BOOK-2; the C4
/// constraint still guards them.
/// </summary>
internal static partial class SeedBookings
{
    private const string DateFormat = "yyyy-MM-dd'T'HH:mm";
    private const string AuditInstantFormat = "yyyy-MM-dd'T'HH:mm:ss'Z'";
    private const int ColumnCount = 17;
    private const int CateringColumnCount = 8;
    private const int ActivityColumnCount = 11;
    private const int AssistantMessageColumnCount = 5;
    private static readonly DateTimeOffset SeedNow = new(2026, 11, 23, 10, 0, 0, TimeSpan.Zero);

    public static (
        IReadOnlyList<BookingRecord> Bookings,
        IReadOnlyList<CateringOrderRecord> Catering,
        IReadOnlyList<AuditEntryRecord> Audit,
        IReadOnlyList<AssistantMessageRecord> Messages) Build(DateTimeOffset now)
    {
        var shiftDays = WholeWeeksFromSeedNow(now) * 7;
        var bookings = Columns(SeedBookingData.Rows).Select(columns => ToRecord(columns, shiftDays)).ToList();
        var catering = Columns(SeedBookingData.CateringRows).Select(columns => ToCateringRecord(columns, shiftDays)).ToList();
        var audit = Columns(SeedBookingData.ActivityRows).Select(columns => ToAuditRecord(columns, shiftDays)).ToList();
        var messages = Columns(SeedBookingData.AssistantMessageRows).Select(columns => ToMessageRecord(columns, shiftDays)).ToList();
        return (bookings, catering, audit, messages);
    }

    private static IEnumerable<string[]> Columns(string rows) => rows
        .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
        .Select(line => line.Split('|'));

    [GeneratedRegex(@"\d{4}-\d\d-\d\dT\d\d:\d\d:\d\dZ")]
    private static partial Regex AuditInstant();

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

    private static void RequireColumns(string[] columns, int expected, string what)
    {
        if (columns.Length != expected)
        {
            throw new InvalidOperationException($"Seed {what} row has {columns.Length} columns, expected {expected}.");
        }
    }

    private static CateringOrderRecord ToCateringRecord(string[] columns, int shiftDays)
    {
        RequireColumns(columns, CateringColumnCount, "catering");
        return new CateringOrderRecord
        {
            Id = DemoSeed.SeedId(6, Number(columns[0])),
            BookingId = DemoSeed.SeedId(4, Number(columns[1])),
            CateringItemId = DemoSeed.SeedId(3, Number(columns[2])),
            Headcount = Number(columns[3]),
            Notes = Text(columns[4]),
            Status = columns[5],
            CreatedAt = Instant(columns[6], shiftDays),
            CancelledAt = OptionalInstant(columns[7], shiftDays),
        };
    }

    /// <summary>The prompt behind the seed's assistant entry (AUDIT-4); it moves with the week like the entry does.</summary>
    private static AssistantMessageRecord ToMessageRecord(string[] columns, int shiftDays)
    {
        RequireColumns(columns, AssistantMessageColumnCount, "assistant message");
        return new AssistantMessageRecord
        {
            Id = DemoSeed.SeedId(7, Number(columns[0])),
            UserId = DemoSeed.SeedId(1, Number(columns[1])),
            ConversationId = DemoSeed.SeedId(7, Number(columns[2])),
            CreatedAt = Instant(columns[3], shiftDays),
            Text = columns[4],
        };
    }

    private static AuditEntryRecord ToAuditRecord(string[] columns, int shiftDays)
    {
        RequireColumns(columns, ActivityColumnCount, "activity");
        return new AuditEntryRecord
        {
            OccurredAt = Instant(columns[0], shiftDays),
            ActorUserId = UserId(columns[1]),
            OnBehalfOfUserId = UserId(columns[2]),
            Channel = columns[3],
            Action = columns[4],
            EntityType = columns[5],
            EntityId = Guid.Parse(columns[6]),
            ResourceId = Text(columns[7]) is { } resource ? Guid.Parse(resource) : null,
            Reason = Text(columns[8]),
            AssistantMessageId = Text(columns[9]) is { } message ? Guid.Parse(message) : null,
            Changes = ShiftInstants(columns[10], shiftDays),
        };
    }

    /// <summary>The instants inside an entry's <c>changes</c> JSON move with their booking.</summary>
    private static string ShiftInstants(string changes, int shiftDays) => AuditInstant().Replace(changes, match => Shift(
        DateTimeOffset.ParseExact(match.Value, AuditInstantFormat, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal),
        shiftDays).ToString(AuditInstantFormat, CultureInfo.InvariantCulture));

    private static BookingRecord ToRecord(string[] columns, int shiftDays)
    {
        RequireColumns(columns, ColumnCount, "booking");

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
}
