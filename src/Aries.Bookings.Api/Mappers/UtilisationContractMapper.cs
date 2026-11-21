using Aries.Bookings.Api.Contracts;
using Aries.Bookings.Domain.Utilisation;
using Aries.Bookings.Services;

namespace Aries.Bookings.Api.Mappers;

/// <summary>Utilisation and insights: domain ↔ contract (api-contract C8.7). Ratios go out to 3 dp.</summary>
internal static class UtilisationContractMapper
{
    private const int RatioDecimals = 3;

    public static UtilisationQuery ToQuery(DateOnly from, DateOnly to, string? type, Guid? resourceId) => new(from, to, type, resourceId);

    public static UtilisationRowResponse ToResponse(UtilisationReport report) => new(
        report.Resource.Id,
        report.Resource.Name,
        report.Resource.TypeCode,
        report.AvailableHours,
        report.BookedHours,
        Ratio(report.Utilisation),
        Ratio(report.SeatUtilisation),
        report.BookingCount);

    public static InsightsResponse ToResponse(UtilisationInsights insights) => new(
        [.. insights.MostUsed.Select(ToResponse)],
        [.. insights.LeastUsed.Select(ToResponse)],
        [.. insights.PeakHours.OrderBy(peak => IsoDay(peak.Day)).ThenBy(peak => peak.Hour).Select(peak => new PeakHourResponse(IsoDay(peak.Day), peak.Hour, peak.BookedHours))],
        [.. insights.HalfEmpty.Select(ToResponse)]);

    private static double? Ratio(double? ratio) => ratio is { } value ? Math.Round(value, RatioDecimals, MidpointRounding.AwayFromZero) : null;

    /// <summary>The design fixture's weekday: 1 = Monday … 7 = Sunday.</summary>
    private static int IsoDay(DayOfWeek day) => day == DayOfWeek.Sunday ? 7 : (int)day;
}
