using System.Globalization;

namespace Aries.Bookings.Domain.Common;

/// <summary>
/// The office's clock face (architecture C6): rules about days, hours and the 15-minute grid are read in
/// Europe/London, so BST and GMT both count. Stored instants stay UTC.
/// </summary>
public static class OfficeTime
{
    private static readonly TimeZoneInfo Zone = TimeZoneInfo.FindSystemTimeZoneById("Europe/London");

    /// <summary>BOOK-2's grid: bookings start and end on a quarter of an hour.</summary>
    public static readonly TimeSpan Grid = TimeSpan.FromMinutes(15);

    /// <summary>
    /// London's wall clock at <paramref name="instant"/>. The offset is added to the UTC ticks directly, held inside the
    /// calendar: converting a <see cref="DateTimeOffset"/> builds one with the zone's offset, and on Linux London's
    /// offset before 1847 (LMT, −00:01:15) is not whole minutes, which a <see cref="DateTimeOffset"/> refuses.
    /// </summary>
    public static DateTime ToLocal(DateTimeOffset instant)
    {
        var utc = instant.UtcDateTime;
        var localTicks = utc.Ticks + Zone.GetUtcOffset(utc).Ticks;
        return new DateTime(Math.Clamp(localTicks, DateTime.MinValue.Ticks, DateTime.MaxValue.Ticks));
    }

    public static DateOnly DateOf(DateTimeOffset instant) => DateOnly.FromDateTime(ToLocal(instant));

    /// <summary>The UTC instant London's <paramref name="date"/> begins at, so a 23 h or 25 h day is measured right.</summary>
    public static DateTimeOffset StartOfDay(DateOnly date) =>
        new(TimeZoneInfo.ConvertTimeToUtc(date.ToDateTime(TimeOnly.MinValue), Zone), TimeSpan.Zero);

    /// <summary>The UTC instant London's day after <paramref name="date"/> begins at; the last instant the calendar holds after its last day.</summary>
    public static DateTimeOffset StartOfNextDay(DateOnly date) =>
        date == DateOnly.MaxValue ? DateTimeOffset.MaxValue : StartOfDay(date.AddDays(1));

    /// <summary>
    /// The UTC instant of London's wall clock <paramref name="time"/> on <paramref name="date"/>. A time the spring clock
    /// change skips is read an hour on, as the clock itself does.
    /// </summary>
    public static DateTimeOffset ToUtc(DateOnly date, TimeOnly time)
    {
        var local = date.ToDateTime(time);
        if (Zone.IsInvalidTime(local))
        {
            local = local.AddHours(1);
        }

        return new DateTimeOffset(TimeZoneInfo.ConvertTimeToUtc(local, Zone), TimeSpan.Zero);
    }

    /// <summary>BOOK-2: on a quarter of an hour exactly, seconds included.</summary>
    public static bool IsOnGrid(DateTimeOffset instant) => ToLocal(instant).TimeOfDay.Ticks % Grid.Ticks == 0;

    /// <summary>An instant as a message shows it (UX-1): London time, for example <c>25/11/2026 10:00</c>.</summary>
    /// <summary>The clock time in Europe/London as <c>HH:mm</c> (api-contract C2.8's <c>{at}</c>, <c>{opens}</c>, <c>{closes}</c>).</summary>
    public static string DescribeTime(DateTimeOffset instant) => ToLocal(instant).ToString("HH:mm", CultureInfo.InvariantCulture);

    public static string Describe(DateTimeOffset instant) => ToLocal(instant).ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);

    /// <summary>A slot as a message shows it (UX-1): <c>14:00–15:00 on 24/11/2026</c>, or both ends in full when it spans days.</summary>
    public static string DescribeSlot(DateTimeOffset start, DateTimeOffset end) => DateOf(start) == DateOf(end)
        ? $"{Format(start, "HH:mm")}–{Format(end, "HH:mm")} on {Format(start, "dd/MM/yyyy")}"
        : $"{Describe(start)}–{Describe(end)}";

    private static string Format(DateTimeOffset instant, string format) => ToLocal(instant).ToString(format, CultureInfo.InvariantCulture);
}
