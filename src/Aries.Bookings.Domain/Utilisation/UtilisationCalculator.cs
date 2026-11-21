using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Constraints;
using Aries.Bookings.Domain.Resources;

namespace Aries.Bookings.Domain.Utilisation;

/// <summary>
/// UTIL-1, UTIL-3 and UTIL-4 as pure arithmetic (data-model C9). The period <c>[from, to)</c> is UTC, made by Services
/// from London dates. Open time is read per London date, so 23 h and 25 h days count right.
/// </summary>
public static class UtilisationCalculator
{
    private const int RankedCount = 5;

    /// <summary>UTIL-4: a booking leaves most seats empty when attendees ÷ seats is under this (data-model C9 step 5).</summary>
    private const double HalfFull = 0.5;

    private readonly record struct Span(DateTimeOffset Start, DateTimeOffset End);

    private sealed record Measured(UtilisationReport Report, IReadOnlyList<Span> BookedSpans);

    /// <summary>Data-model C9 steps 1-5 for one resource.</summary>
    public static UtilisationReport Report(ResourceUsage usage, DateTimeOffset from, DateTimeOffset to) =>
        Measure(usage, from, to).Report;

    /// <summary>Data-model C9 step 6 over the resources asked, and api-contract C8.7's half-empty list.</summary>
    public static UtilisationInsights Insights(IReadOnlyList<ResourceUsage> usages, DateTimeOffset from, DateTimeOffset to)
    {
        var measured = usages.Select(usage => Measure(usage, from, to)).ToList();
        var ranked = measured.Select(item => item.Report).Where(report => report.Utilisation is not null).ToList();
        return new UtilisationInsights(
            [.. ranked.OrderByDescending(report => report.Utilisation).ThenBy(report => report.Resource.Name, StringComparer.Ordinal).Take(RankedCount)],
            [.. ranked.OrderBy(report => report.Utilisation).ThenBy(report => report.Resource.Name, StringComparer.Ordinal).Take(RankedCount)],
            PeakHours(measured.SelectMany(item => item.BookedSpans)),
            [.. ranked
                .Where(report => report.Utilisation >= HalfFull && report.SeatUtilisation < HalfFull)
                .OrderByDescending(report => report.Utilisation)
                .ThenBy(report => report.Resource.Name, StringComparer.Ordinal)
                .Take(RankedCount)]);
    }

    /// <summary>
    /// UTIL-4's right-size nudge (data-model C9 step 5): from the <paramref name="free"/> resources (free and allowed for
    /// the slot), the one of the same type with the fewest seats that still seats <paramref name="attendees"/> and has
    /// every feature asked, when the asked resource is mostly empty; else null.
    /// </summary>
    public static Resource? SmallerAlternative(
        Resource resource, int attendees, IReadOnlySet<RoomFeature> features, IReadOnlyList<Resource> free)
    {
        if (resource.Seats is not { } seats || (double)attendees / seats >= HalfFull)
        {
            return null;
        }

        return free
            .Where(other => other.Id != resource.Id && other.TypeCode == resource.TypeCode)
            .Where(other => other.Seats >= attendees && other.Seats < seats && features.IsSubsetOf(other.Features))
            .OrderBy(other => other.Seats)
            .ThenBy(other => other.Name, StringComparer.Ordinal)
            .FirstOrDefault();
    }

    private static Measured Measure(ResourceUsage usage, DateTimeOffset from, DateTimeOffset to)
    {
        var open = OpenSpans(usage.Window, from, to);
        var blockedHours = usage.Rows
            .Where(row => row is { Kind: BookingKind.Block, Status: BookingStatus.Confirmed })
            .Sum(block => Hours(Inside(open, block.Start, block.End)));
        var booked = usage.Rows
            .Where(row => row is { Kind: BookingKind.Booking, Status: BookingStatus.Confirmed })
            .Select(booking => (Booking: booking, Spans: Inside(open, booking.Start, booking.End)))
            .Where(counted => counted.Spans.Count > 0)
            .ToList();

        var availableHours = Hours(open) - blockedHours;
        var bookedHours = booked.Sum(counted => Hours(counted.Spans));
        var attendeeHours = booked.Sum(counted => (counted.Booking.Attendees ?? 0) * Hours(counted.Spans));
        var seatHours = booked.Sum(counted => (counted.Booking.SeatsAtBooking ?? 0) * Hours(counted.Spans));
        var report = new UtilisationReport(
            usage.Resource,
            availableHours,
            bookedHours,
            availableHours > 0 ? bookedHours / availableHours : null,
            seatHours > 0 ? attendeeHours / seatHours : null,
            booked.Count);
        return new Measured(report, [.. booked.SelectMany(counted => counted.Spans)]);
    }

    /// <summary>
    /// Step 1: each London date's open interval converted on its own, clipped to the period. With no window the whole
    /// period is open. The dates walked are the period's own, which Services bounds (api-contract C8.7).
    /// </summary>
    private static List<Span> OpenSpans(AvailabilityWindow? window, DateTimeOffset from, DateTimeOffset to)
    {
        if (to <= from)
        {
            return [];
        }

        if (window is null)
        {
            return [new Span(from, to)];
        }

        var spans = new List<Span>();
        var last = OfficeTime.DateOf(to.AddTicks(-1));
        for (var date = OfficeTime.DateOf(from); date <= last; date = date.AddDays(1))
        {
            if (!window.Days.Contains(date.DayOfWeek))
            {
                continue;
            }

            var opens = OfficeTime.ToUtc(date, window.Opens);
            var closes = window.Closes == TimeOnly.MinValue ? OfficeTime.StartOfDay(date.AddDays(1)) : OfficeTime.ToUtc(date, window.Closes);
            if (Clip(new Span(opens, closes), from, to) is { } span)
            {
                spans.Add(span);
            }
        }

        return spans;
    }

    private static Span? Clip(Span span, DateTimeOffset start, DateTimeOffset end)
    {
        var clippedStart = span.Start > start ? span.Start : start;
        var clippedEnd = span.End < end ? span.End : end;
        return clippedStart < clippedEnd ? new Span(clippedStart, clippedEnd) : null;
    }

    /// <summary>The parts of <c>[start, end)</c> that fall inside the open spans (which never overlap each other).</summary>
    private static List<Span> Inside(List<Span> open, DateTimeOffset start, DateTimeOffset end) =>
        [.. open.Select(span => Clip(span, start, end)).OfType<Span>()];

    private static double Hours(IEnumerable<Span> spans) => spans.Sum(span => (span.End - span.Start).TotalHours);

    /// <summary>Booked hours by London weekday × hour. London's offset is always whole hours, so UTC hour edges are London's.</summary>
    private static List<PeakHour> PeakHours(IEnumerable<Span> bookedSpans)
    {
        var buckets = new Dictionary<(DayOfWeek Day, int Hour), double>();
        foreach (var span in bookedSpans)
        {
            for (var cursor = span.Start; cursor < span.End;)
            {
                var next = cursor.AddTicks(TimeSpan.TicksPerHour - (cursor.UtcTicks % TimeSpan.TicksPerHour));
                var edge = next < span.End ? next : span.End;
                var local = OfficeTime.ToLocal(cursor);
                var key = (local.DayOfWeek, local.Hour);
                buckets[key] = buckets.GetValueOrDefault(key) + (edge - cursor).TotalHours;
                cursor = edge;
            }
        }

        return [.. buckets.Select(bucket => new PeakHour(bucket.Key.Day, bucket.Key.Hour, bucket.Value))];
    }
}
