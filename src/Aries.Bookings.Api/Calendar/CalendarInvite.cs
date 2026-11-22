using System.Globalization;
using System.Text;
using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Services;

namespace Aries.Bookings.Api.Calendar;

/// <summary>
/// BOOK-8's mocked calendar invite (api-contract C8.6.2): one <c>VCALENDAR</c> holding one <c>VEVENT</c>, CRLF line
/// endings, every line folded at 75 octets, instants in UTC and text escaped per RFC 5545. Nothing is sent anywhere.
/// </summary>
internal static class CalendarInvite
{
    public const string MediaType = "text/calendar";

    private const int MaxLineOctets = 75;
    private const string LineEnd = "\r\n";
    private const string InstantFormat = "yyyyMMdd'T'HHmmss'Z'";

    private static readonly char[] LineBreaks = ['\n', '\r', '\u000B', '\u000C', '\u0085', (char)0x2028, (char)0x2029];

    public static string FileName(Guid bookingId) => $"aries-booking-{bookingId}.ics";

    public static string Write(BookingView view, DateTimeOffset now)
    {
        var booking = view.Booking;
        var name = view.Resource.Name;
        string[] lines =
        [
            "BEGIN:VCALENDAR",
            "VERSION:2.0",
            "PRODID:-//Aries bookings//EN",
            "METHOD:PUBLISH",
            "BEGIN:VEVENT",
            $"UID:{booking.Id}@aries-bookings",
            $"DTSTAMP:{Instant(now)}",
            $"DTSTART:{Instant(booking.Start)}",
            $"DTEND:{Instant(booking.End)}",
            $"SUMMARY:{Escape(string.IsNullOrEmpty(booking.Title) ? name : $"{booking.Title} · {name}")}",
            $"LOCATION:{Escape($"{name}, {view.Resource.Location}")}",
            $"STATUS:{StatusOf(booking.Status)}",
            "END:VEVENT",
            "END:VCALENDAR",
        ];
        return string.Concat(lines.Select(line => Fold(line) + LineEnd));
    }

    private static string Instant(DateTimeOffset instant) => instant.ToUniversalTime().ToString(InstantFormat, CultureInfo.InvariantCulture);

    private static string StatusOf(BookingStatus status) => status switch
    {
        BookingStatus.Confirmed => "CONFIRMED",
        BookingStatus.Pending => "TENTATIVE",
        _ => "CANCELLED",
    };

    /// <summary>
    /// RFC 5545 3.3.11: backslash, semicolon and comma are escaped, a line break becomes <c>\n</c>. Besides CR and LF,
    /// VT, FF, NEL, U+2028 and U+2029 are line breaks to a reader, so they become <c>\n</c> too and never appear raw.
    /// </summary>
    private static string Escape(string text) => string.Join(
        "\\n",
        text
            .Replace("\\", "\\\\", StringComparison.Ordinal)
            .Replace(";", "\\;", StringComparison.Ordinal)
            .Replace(",", "\\,", StringComparison.Ordinal)
            .Replace("\r\n", "\n", StringComparison.Ordinal)
            .Split(LineBreaks));

    /// <summary>RFC 5545 3.1: a line over 75 octets continues on the next line after a space, never inside a UTF-8 character.</summary>
    private static string Fold(string line)
    {
        var folded = new StringBuilder();
        var octetsOnLine = 0;
        foreach (var rune in line.EnumerateRunes())
        {
            if (octetsOnLine + rune.Utf8SequenceLength > MaxLineOctets)
            {
                folded.Append(LineEnd).Append(' ');
                octetsOnLine = 1;
            }

            folded.Append(rune.ToString());
            octetsOnLine += rune.Utf8SequenceLength;
        }

        return folded.ToString();
    }
}
