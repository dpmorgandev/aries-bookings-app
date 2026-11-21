using Aries.Bookings.Services;

namespace Aries.Bookings.Api.Assistant;

/// <summary>Who a tool runs for and where its effects go: the turn's actor (with its message id) and the conversation the proposals belong to.</summary>
public sealed record ToolContext(Actor Actor, Guid ConversationId, TurnEffects Effects);
