using Aries.Bookings.Domain.Common;

namespace Aries.Bookings.Services;

/// <summary>The assistant's stored prompts (assistant C3.1, C9, C11): what each user asked, and how many messages a day has seen.</summary>
public interface IAssistantMessagesService
{
    /// <summary>Saves the user's message and returns its id, which the turn's <c>Actor</c> carries into every change it leads to (AUDIT-4). A deactivated user is <c>Forbidden</c> USER-3.</summary>
    Task<Result<Guid>> RecordAsync(Actor actor, Guid conversationId, string text, CancellationToken ct);

    /// <summary>Assistant C9: the messages at or after <paramref name="since"/> (the start of the office day), the actor's and everyone's.</summary>
    Task<Result<AssistantUsage>> CountSinceAsync(Actor actor, DateTimeOffset since, CancellationToken ct);
}
