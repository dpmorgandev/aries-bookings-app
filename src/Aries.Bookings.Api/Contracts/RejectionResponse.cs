namespace Aries.Bookings.Api.Contracts;

/// <summary><c>POST /api/assistant/proposals/{id}/rejection</c> (assistant C5.5).</summary>
public sealed record RejectionResponse(ProposalResponse Proposal);
