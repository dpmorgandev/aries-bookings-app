namespace Aries.Bookings.Api.Contracts;

/// <summary><c>POST /api/assistant/conversations</c> (assistant C6): the conversation's id and when it expires if left idle.</summary>
public sealed record ConversationResponse(Guid Id, DateTimeOffset ExpiresAt);
