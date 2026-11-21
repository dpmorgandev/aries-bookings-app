namespace Aries.Bookings.Api.Contracts;

/// <summary>One answer of the assistant (assistant C6): its words, and what it proposed, did to the UI and cited.</summary>
public sealed record AssistantTurnResponse(
    Guid ConversationId,
    string Reply,
    IReadOnlyList<ProposalResponse> Proposals,
    IReadOnlyList<UiActionResponse> UiActions,
    IReadOnlyList<CitationResponse> Citations);
