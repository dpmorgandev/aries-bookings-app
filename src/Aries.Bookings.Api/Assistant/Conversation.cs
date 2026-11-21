namespace Aries.Bookings.Api.Assistant;

/// <summary>
/// Assistant C3, C9: one person's conversation, in memory. <c>LastResponseId</c> is where the model continues from;
/// <c>Notes</c> are the outcomes of proposals since the last turn, sent first with the next message (C5.6).
/// </summary>
public sealed class Conversation(Guid id, Guid ownerUserId, DateTimeOffset expiresAt)
{
    private readonly Lock gate = new();
    private readonly List<string> notes = [];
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
