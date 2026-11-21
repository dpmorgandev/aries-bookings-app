using Aries.Bookings.Api.Errors;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Services;

namespace Aries.Bookings.Api.Assistant;

/// <summary>
/// Assistant C9: the limits a message meets before anything is recorded or OpenAI is called. In this order: the
/// conversation's 20 turns (409), the 20 messages per 10 minutes per user (429, rate-limited), then the daily caps
/// (429), counted in Postgres on the office's local day so a restart doesn't reset them. None is a rule: no <c>ruleId</c>.
/// </summary>
public sealed class AssistantLimits(
    AssistantOptions options, AssistantRateLimiter rateLimiter, IAssistantMessagesService messages, TimeProvider clock)
{
    /// <summary>Assistant C9: user turns in one conversation.</summary>
    public const int TurnsPerConversation = 20;

    public async Task<LimitRefusal?> RefuseAsync(Actor actor, Conversation conversation, CancellationToken ct)
    {
        if (conversation.UserTurns >= TurnsPerConversation)
        {
            return TurnLimit();
        }

        if (rateLimiter.TryAcquire(actor.UserId) is { } wait)
        {
            var seconds = (int)Math.Ceiling(wait.TotalSeconds);
            return new LimitRefusal(
                ProblemCatalog.RateLimited($"You've sent too many assistant messages. Wait {seconds} seconds and try again; the rest of the app works."),
                seconds);
        }

        if (await DailyCapAsync(actor, ct) is { } capped)
        {
            return capped;
        }

        // The checks above keep their order; this is the one that takes the turn, so a second message sent at the same
        // moment sees the first one's turn and the conversation stays at 20.
        return conversation.TryTakeTurn(TurnsPerConversation) ? null : TurnLimit();
    }

    private static LimitRefusal TurnLimit() => new(
        ProblemCatalog.AssistantTurnLimit(
            $"This conversation has reached its {TurnsPerConversation} messages. Start a new conversation; the rest of the app works."),
        null);

    private async Task<LimitRefusal?> DailyCapAsync(Actor actor, CancellationToken ct)
    {
        var now = clock.GetUtcNow();
        var today = OfficeTime.DateOf(now);
        var used = await messages.CountSinceAsync(actor, OfficeTime.StartOfDay(today), ct);
        var detail = used switch
        {
            { ByUser: var byUser } when byUser >= options.DailyCapPerUser =>
                $"You've used today's {options.DailyCapPerUser} assistant messages. It resets at midnight; the rest of the app works.",
            { ByEveryone: var byEveryone } when byEveryone >= options.DailyCapGlobal =>
                "The assistant has reached today's limit for everyone. It resets at midnight; the rest of the app works.",
            _ => null,
        };

        return detail is null
            ? null
            : new LimitRefusal(
                ProblemCatalog.AssistantDailyCap(detail),
                (int)Math.Ceiling((OfficeTime.StartOfDay(today.AddDays(1)) - now).TotalSeconds));
    }
}
