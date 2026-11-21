namespace Aries.Bookings.Api.Contracts;

/// <summary><c>POST /api/assistant/proposals/{id}/confirmation</c> (assistant C5.4): the confirmed proposal and the booking it made, changed or cancelled.</summary>
public sealed record ConfirmationResponse(ProposalResponse Proposal, BookingResponse Booking, IReadOnlyList<UiActionResponse> UiActions);
