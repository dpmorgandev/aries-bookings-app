using Aries.Bookings.Domain.Resources;

namespace Aries.Bookings.Services;

/// <summary><c>GET /api/availability?type=&amp;start=&amp;end=&amp;attendees=&amp;features=</c> (api-contract C8.4, RES-3).</summary>
public sealed record AvailabilityQuery(
    string TypeCode,
    DateTimeOffset Start,
    DateTimeOffset End,
    int? Attendees,
    IReadOnlySet<RoomFeature> Features);
