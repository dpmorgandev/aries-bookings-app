using Aries.Bookings.Api.Assistant;
using Aries.Bookings.Api.Contracts;

namespace Aries.Bookings.Api.Mappers;

/// <summary>The assistant's proposals: domain ↔ contract (assistant C6).</summary>
internal static class AssistantContractMapper
{
    public static ProposalResponse ToResponse(Proposal proposal) => new(
        proposal.Id,
        proposal.Command.Kind.ToString(),
        proposal.Summary,
        proposal.ResourceId,
        proposal.Start,
        proposal.End,
        proposal.Attendees,
        proposal.BookingId,
        proposal.Status.ToString(),
        proposal.ExpiresAt);
}
