using Aries.Bookings.Domain.Resources;

namespace Aries.Bookings.Domain.Utilisation;

/// <summary>
/// One resource over a period (data-model C9 steps 1-5, api-contract C8.7): available hours A, booked hours H, UTIL-1's
/// H ÷ A (null when A = 0), UTIL-4's seat utilisation (null with no booked hours) and how many bookings were counted.
/// </summary>
public sealed record UtilisationReport(
    Resource Resource,
    double AvailableHours,
    double BookedHours,
    double? Utilisation,
    double? SeatUtilisation,
    int BookingCount);

/// <summary>UTIL-3's peak hours: booked hours in one London weekday × hour bucket (data-model C9 step 6).</summary>
public sealed record PeakHour(DayOfWeek Day, int Hour, double BookedHours);

/// <summary>
/// UTIL-3 and UTIL-4 (api-contract C8.7): the most and least used resources by UTIL-1, the peak hours, and the
/// "always booked, half empty" resources (utilisation ≥ 0.5 and seat utilisation &lt; 0.5). Each list holds up to 5.
/// </summary>
public sealed record UtilisationInsights(
    IReadOnlyList<UtilisationReport> MostUsed,
    IReadOnlyList<UtilisationReport> LeastUsed,
    IReadOnlyList<PeakHour> PeakHours,
    IReadOnlyList<UtilisationReport> HalfEmpty);
