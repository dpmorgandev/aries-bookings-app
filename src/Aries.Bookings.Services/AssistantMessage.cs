namespace Aries.Bookings.Services;

/// <summary>One user message to the assistant (data-model C6 <c>assistant_messages</c>): the text behind an assistant change (AUDIT-4) and what the daily caps count (assistant C9).</summary>
public sealed record AssistantMessage(Guid Id, Guid UserId, Guid ConversationId, string Text, DateTimeOffset CreatedAt);
