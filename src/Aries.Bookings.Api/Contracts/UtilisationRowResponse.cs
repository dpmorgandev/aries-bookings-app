namespace Aries.Bookings.Api.Contracts;

/// <summary>
/// One resource over a period (api-contract C8.7): the ratios are 0–1 to 3 dp, <c>Utilisation</c> null when nothing was
/// open and <c>SeatUtilisation</c> null with no booked hours.
/// </summary>
public sealed record UtilisationRowResponse(
    Guid ResourceId,
    string ResourceName,
    string Type,
    double AvailableHours,
    double BookedHours,
    double? Utilisation,
    double? SeatUtilisation,
    int BookingCount);
