namespace Aries.Bookings.Services.Ports;

/// <summary>The <c>assistant_messages</c> table (data-model C6): one row per user message, counted by the daily caps (assistant C9).</summary>
public interface IAssistantMessageRepository
{
    /// <summary>Stages the insert; the use case's one <c>IUnitOfWork.SaveChangesAsync</c> writes it.</summary>
    void Add(AssistantMessage message);

    /// <summary>The rows at or after <paramref name="since"/>: this user's, and every user's, counted in the database.</summary>
    Task<AssistantUsage> CountSinceAsync(Guid userId, DateTimeOffset since, CancellationToken ct);
}
