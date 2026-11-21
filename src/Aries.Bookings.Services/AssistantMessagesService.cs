using Aries.Bookings.Domain.Common;
using Aries.Bookings.Services.Ports;

namespace Aries.Bookings.Services;

public sealed class AssistantMessagesService(
    IAssistantMessageRepository messages, IUserRepository users, IUnitOfWork unitOfWork, TimeProvider clock) : IAssistantMessagesService
{
    public async Task<Result<Guid>> RecordAsync(Actor actor, Guid conversationId, string text, CancellationToken ct)
    {
        var now = clock.GetUtcNow();
        if (await users.ForbiddenWriteAsync(actor, ct) is { } forbidden)
        {
            return Result<Guid>.Failure(forbidden);
        }

        var id = MonotonicGuid.Create(now);
        messages.Add(new AssistantMessage(id, actor.UserId, conversationId, text, now));
        await unitOfWork.SaveChangesAsync(ct);
        return Result<Guid>.Success(id);
    }

    public async Task<Result<AssistantUsage>> CountSinceAsync(Actor actor, DateTimeOffset since, CancellationToken ct) =>
        Result<AssistantUsage>.Success(await messages.CountSinceAsync(actor.UserId, since, ct));
}
