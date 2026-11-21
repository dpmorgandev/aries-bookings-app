using Aries.Bookings.Persistence.Records;
using Aries.Bookings.Services;
using Aries.Bookings.Services.Ports;
using Microsoft.EntityFrameworkCore;

namespace Aries.Bookings.Persistence.Repositories;

internal sealed class AssistantMessageRepository(BookingsDbContext db) : IAssistantMessageRepository
{
    public void Add(AssistantMessage message) => db.Set<AssistantMessageRecord>().Add(new AssistantMessageRecord
    {
        Id = message.Id,
        UserId = message.UserId,
        ConversationId = message.ConversationId,
        Text = message.Text,
        CreatedAt = message.CreatedAt,
    });

    public async Task<AssistantUsage> CountSinceAsync(Guid userId, DateTimeOffset since, CancellationToken ct)
    {
        var today = db.Set<AssistantMessageRecord>().AsNoTracking().Where(message => message.CreatedAt >= since);
        var byEveryone = await today.CountAsync(ct);
        var byUser = await today.CountAsync(message => message.UserId == userId, ct);
        return new AssistantUsage(byUser, byEveryone);
    }
}
