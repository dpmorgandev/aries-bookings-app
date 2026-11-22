using Aries.Bookings.Services;

namespace Aries.Bookings.Api.Assistant;

/// <summary>Who a tool runs for and where its effects go: the turn's actor (with its message id), the conversation the proposals and resource refs belong to, and the turn's effects.</summary>
public sealed record ToolContext(Actor Actor, Conversation Conversation, TurnEffects Effects)
{
    public Guid ConversationId => Conversation.Id;
}
