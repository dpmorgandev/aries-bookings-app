using Aries.Bookings.Domain.Audit;
using Aries.Bookings.Domain.Users;
using Aries.Bookings.Services;

namespace Aries.Bookings.Api.Assistant;

/// <summary>The signed-in user the assistant works for, from their own token (AGENT-2): never anyone else, never another role.</summary>
public sealed record AssistantCaller(Guid UserId, string Name, Role Role)
{
    /// <summary>The actor of one turn: the caller, on the assistant channel, with the message of this turn once it is recorded (assistant C2, C11).</summary>
    public Actor ActorFor(Guid? messageId = null) => new(UserId, Role, Channel.Assistant, messageId);
}
