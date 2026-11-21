namespace Aries.Bookings.Api.Contracts;

/// <summary>Outline this slot on the search or resource screen.</summary>
public sealed record HighlightSlotActionResponse(Guid ResourceId, DateTimeOffset Start, DateTimeOffset End, Guid ProposalId) : UiActionResponse;
