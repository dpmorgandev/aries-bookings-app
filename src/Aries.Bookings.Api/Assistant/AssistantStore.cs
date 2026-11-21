using Microsoft.Extensions.Caching.Memory;

namespace Aries.Bookings.Api.Assistant;

/// <summary>
/// Assistant C1, C9: conversations and proposals, in memory on one instance (a restart forgets them; nothing written is
/// lost). Their expiry is judged on the injected <see cref="TimeProvider"/>, so a test can move it; the cache's own
/// eviction only keeps abandoned entries from piling up.
/// </summary>
public sealed class AssistantStore(IMemoryCache cache, TimeProvider clock)
{
    /// <summary>Assistant C9: how long a proposal stays open.</summary>
    public static readonly TimeSpan ProposalLife = TimeSpan.FromMinutes(10);

    private static readonly TimeSpan ConversationIdle = TimeSpan.FromMinutes(30);
    private static readonly TimeSpan EvictAfter = TimeSpan.FromHours(2);

    public Conversation Start(Guid ownerUserId)
    {
        var conversation = new Conversation(Guid.CreateVersion7(clock.GetUtcNow()), ownerUserId, clock.GetUtcNow() + ConversationIdle);
        cache.Set(ConversationKey(conversation.Id), conversation, EvictAfter);
        return conversation;
    }

    /// <summary>The owner's open conversation; null when it doesn't exist, is someone else's, or has been idle for 30 minutes.</summary>
    public Conversation? FindConversation(Guid id, Guid ownerUserId) =>
        cache.TryGetValue(ConversationKey(id), out Conversation? conversation)
        && conversation!.OwnerUserId == ownerUserId
        && clock.GetUtcNow() < conversation.ExpiresAt
            ? conversation
            : null;

    /// <summary>Slides the expiry: 30 minutes from this message.</summary>
    public void Touch(Conversation conversation) => conversation.ExpiresAt = clock.GetUtcNow() + ConversationIdle;

    public void Add(Proposal proposal) => cache.Set(ProposalKey(proposal.Id), proposal, EvictAfter);

    /// <summary>The owner's proposal; null when it doesn't exist or is someone else's (their existence is not revealed).</summary>
    public Proposal? FindProposal(Guid id, Guid ownerUserId) =>
        cache.TryGetValue(ProposalKey(id), out Proposal? proposal) && proposal!.OwnerUserId == ownerUserId ? proposal : null;

    /// <summary>Queues the outcome of a proposal for the model's next turn (C5.6); nothing to do once the conversation is gone.</summary>
    public void QueueNote(Guid conversationId, string note)
    {
        if (cache.TryGetValue(ConversationKey(conversationId), out Conversation? conversation))
        {
            conversation!.QueueNote(note);
        }
    }

    private static string ConversationKey(Guid id) => $"assistant:conversation:{id}";

    private static string ProposalKey(Guid id) => $"assistant:proposal:{id}";
}
