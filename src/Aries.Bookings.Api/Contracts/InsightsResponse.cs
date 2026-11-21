namespace Aries.Bookings.Api.Contracts;

/// <summary>UTIL-3's peak hour (api-contract C8.7): <c>DayOfWeek</c> is ISO, 1 = Monday to 7 = Sunday.</summary>
public sealed record PeakHourResponse(int DayOfWeek, int Hour, double BookedHours);

/// <summary>UTIL-3 and UTIL-4's insights (api-contract C8.7): up to 5 rows in each list.</summary>
public sealed record InsightsResponse(
    IReadOnlyList<UtilisationRowResponse> MostUsed,
    IReadOnlyList<UtilisationRowResponse> LeastUsed,
    IReadOnlyList<PeakHourResponse> PeakHours,
    IReadOnlyList<UtilisationRowResponse> HalfEmpty);
