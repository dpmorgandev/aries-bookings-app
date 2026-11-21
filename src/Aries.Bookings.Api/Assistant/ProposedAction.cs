using Aries.Bookings.Services;

namespace Aries.Bookings.Api.Assistant;

public enum ProposalKind
{
    CreateBooking,
    ChangeBooking,
    CancelBooking,
}

/// <summary>Assistant C5.1: the typed Services command a confirmation runs, exactly as the person's REST call would.</summary>
public abstract record ProposedAction(ProposalKind Kind);

public sealed record CreateBookingAction(Guid ResourceId, BookingDetails Details) : ProposedAction(ProposalKind.CreateBooking);

public sealed record ChangeBookingAction(Guid BookingId, BookingDetails Details) : ProposedAction(ProposalKind.ChangeBooking);

public sealed record CancelBookingAction(Guid BookingId, string? Reason) : ProposedAction(ProposalKind.CancelBooking);
