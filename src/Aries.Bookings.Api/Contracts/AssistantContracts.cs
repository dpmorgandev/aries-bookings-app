using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Aries.Bookings.Api.Contracts;

/// <summary><c>GET /api/assistant/status</c> (assistant C6, C8): only whether the assistant is on, its model and why not; never the key.</summary>
public sealed record AssistantStatusResponse(bool Enabled, string Model, string? Reason);

/// <summary><c>POST /api/assistant/conversations</c> (assistant C6): the conversation's id and when it expires if left idle.</summary>
public sealed record ConversationResponse(Guid Id, DateTimeOffset ExpiresAt);

/// <summary><c>POST /api/assistant/conversations/{id}/messages</c> (assistant C6, C9): 1 to 1,000 characters.</summary>
public sealed record SendMessageRequest([Required, StringLength(1000, MinimumLength = 1)] string Text);

/// <summary>
/// A proposal on the wire (assistant C6). <c>Status</c> is <c>Pending</c>, <c>Confirmed</c>, <c>Rejected</c> or
/// <c>Failed</c>; <c>BookingId</c> is null for a new booking, and the slot is the new one for a change.
/// </summary>
public sealed record ProposalResponse(
    Guid Id,
    string Kind,
    string Summary,
    Guid ResourceId,
    DateTimeOffset Start,
    DateTimeOffset End,
    int? Attendees,
    Guid? BookingId,
    string Status,
    DateTimeOffset ExpiresAt);

/// <summary>
/// An entry or row the reply used (assistant C6): <c>Ref</c> is <c>A1…</c> or <c>U1…</c>; <c>Id</c> is an activity
/// entry's number or a utilisation row's resource id.
/// </summary>
public sealed record CitationResponse(string Ref, string Kind, object Id, string Label);

/// <summary>A UI action the server derived from the tools that ran (assistant C7), typed by <c>type</c>.</summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(NavigateActionResponse), "navigate")]
[JsonDerivedType(typeof(HighlightSlotActionResponse), "highlightSlot")]
[JsonDerivedType(typeof(OpenBookingActionResponse), "openBooking")]
public abstract record UiActionResponse;

/// <summary>Go to <c>Route</c> with these query parameters (<c>/search</c>, <c>/activity</c>, <c>/utilisation</c>).</summary>
public sealed record NavigateActionResponse(string Route, IReadOnlyDictionary<string, object?> Query) : UiActionResponse;

/// <summary>Outline this slot on the search or resource screen.</summary>
public sealed record HighlightSlotActionResponse(Guid ResourceId, DateTimeOffset Start, DateTimeOffset End, Guid ProposalId) : UiActionResponse;

/// <summary>Open this booking's card.</summary>
public sealed record OpenBookingActionResponse(Guid BookingId) : UiActionResponse;

/// <summary>One answer of the assistant (assistant C6): its words, and what it proposed, did to the UI and cited.</summary>
public sealed record AssistantTurnResponse(
    Guid ConversationId,
    string Reply,
    IReadOnlyList<ProposalResponse> Proposals,
    IReadOnlyList<UiActionResponse> UiActions,
    IReadOnlyList<CitationResponse> Citations);

/// <summary><c>POST /api/assistant/proposals/{id}/confirmation</c> (assistant C5.4): the confirmed proposal and the booking it made, changed or cancelled.</summary>
public sealed record ConfirmationResponse(ProposalResponse Proposal, BookingResponse Booking, IReadOnlyList<UiActionResponse> UiActions);

/// <summary><c>POST /api/assistant/proposals/{id}/rejection</c> (assistant C5.5).</summary>
public sealed record RejectionResponse(ProposalResponse Proposal);
