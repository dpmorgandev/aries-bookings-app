namespace Aries.Bookings.Api.Assistant;

/// <summary>
/// Assistant C3, C9: one person's conversation, in memory. <c>LastResponseId</c> is where the model continues from;
/// <c>Notes</c> are the outcomes of proposals since the last turn, sent first with the next message (C5.6).
/// </summary>
public sealed class Conversation(Guid id, Guid ownerUserId, DateTimeOffset expiresAt)
{
    private readonly Lock gate = new();
    private const string ResourceRefPrefix = "R";

    private readonly List<string> notes = [];
    private readonly Dictionary<Guid, string> refByResource = [];
    private readonly Dictionary<string, Guid> resourceByRef = new(StringComparer.OrdinalIgnoreCase);
    private int userTurns;

    public Guid Id { get; } = id;

    public Guid OwnerUserId { get; } = ownerUserId;

    /// <summary>30 idle minutes after the last message (C9); a message slides it.</summary>
    public DateTimeOffset ExpiresAt { get; set; } = expiresAt;

    public string? LastResponseId { get; set; }

    /// <summary>The user messages taken in this conversation (C9: at most 20).</summary>
    public int UserTurns
    {
        get
        {
            lock (gate)
            {
                return userTurns;
            }
        }
    }

    /// <summary>Checks the turn limit and takes a turn as one step, so two simultaneous messages can't both take the last one.</summary>
    public bool TryTakeTurn(int limit)
    {
        lock (gate)
        {
            if (userTurns >= limit)
            {
                return false;
            }

            userTurns++;
            return true;
        }
    }

    /// <summary>Gives back a turn taken for a message that was then not recorded.</summary>
    public void ReleaseTurn()
    {
        lock (gate)
        {
            userTurns--;
        }
    }

    /// <summary>
    /// The ref (<c>R1</c>, <c>R2</c>…) this conversation gave the resource, the same one every time it is listed; a new
    /// resource takes the next number.
    /// </summary>
    public string RefFor(Guid resourceId)
    {
        lock (gate)
        {
            if (!refByResource.TryGetValue(resourceId, out var reference))
            {
                reference = $"{ResourceRefPrefix}{refByResource.Count + 1}";
                refByResource[resourceId] = reference;
                resourceByRef[reference] = resourceId;
            }

            return reference;
        }
    }

    /// <summary>The resource a ref of this conversation names; null for a ref it never gave (another conversation's, or made up).</summary>
    public Guid? ResourceOf(string reference)
    {
        lock (gate)
        {
            return resourceByRef.TryGetValue(reference, out var resourceId) ? resourceId : null;
        }
    }

    public void QueueNote(string note)
    {
        lock (gate)
        {
            notes.Add(note);
        }
    }

    public IReadOnlyList<string> PendingNotes()
    {
        lock (gate)
        {
            return [.. notes];
        }
    }

    /// <summary>Forgets the notes a successful turn has sent, and only those: one queued meanwhile waits for the next.</summary>
    public void Sent(int count)
    {
        lock (gate)
        {
            notes.RemoveRange(0, Math.Min(count, notes.Count));
        }
    }
}
