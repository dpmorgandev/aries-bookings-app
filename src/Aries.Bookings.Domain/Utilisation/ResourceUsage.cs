using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Domain.Constraints;
using Aries.Bookings.Domain.Resources;

namespace Aries.Bookings.Domain.Utilisation;

/// <summary>
/// One resource's input to <see cref="UtilisationCalculator"/> (data-model C9): the resource, its effective CON-4 window
/// (null when it has none, so the whole period is open), and the rows loaded for the period, bookings and blocks.
/// </summary>
public sealed record ResourceUsage(Resource Resource, AvailabilityWindow? Window, IReadOnlyList<Booking> Rows);
