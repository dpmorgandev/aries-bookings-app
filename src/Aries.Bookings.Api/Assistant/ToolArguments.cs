using Aries.Bookings.Domain.Audit;
using Aries.Bookings.Domain.Resources;

namespace Aries.Bookings.Api.Assistant;

// Assistant C2: each tool's arguments exactly as its strict schema sends them (every property present, optional ones
// null). A property the schema does not name, a missing one or a wrong type fails to bind.

public sealed record SearchAvailabilityArguments(
    string Type, OfficeInstant StartLocal, OfficeInstant EndLocal, int Attendees, IReadOnlyList<RoomFeature> Features);

public sealed record FindResourcesArguments(string? Name, string? Type);

public sealed record ListMyBookingsArguments(DateOnly FromDate, DateOnly ToDate, bool IncludeCancelled);

public sealed record CateringArguments(Guid ItemId, int Headcount, string? Notes);

public sealed record ProposeBookingArguments(
    Guid ResourceId, OfficeInstant StartLocal, OfficeInstant EndLocal, int Attendees, string Title, CateringArguments? Catering);

public sealed record ProposeBookingChangeArguments(
    Guid BookingId, OfficeInstant StartLocal, OfficeInstant EndLocal, int Attendees, string Title);

public sealed record ProposeCancellationArguments(Guid BookingId, string? Reason);

/// <summary>Shared by <c>get_utilisation</c> and <c>get_utilisation_insights</c>.</summary>
public sealed record UtilisationArguments(DateOnly FromDate, DateOnly ToDate, string? Type);

public sealed record FindUsersArguments(string Name);

public sealed record SearchActivityArguments(
    Guid? UserId, string? EntityType, Guid? EntityId, string? Action, Channel? Channel, DateOnly FromDate, DateOnly ToDate);
