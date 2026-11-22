namespace Aries.Bookings.Api.Assistant;

public enum ProposalStatus
{
    Pending,
    Confirmed,
    Rejected,
    Failed,
}

/// <summary>
/// Assistant C5.1: what the assistant proposed and the person may confirm. <c>Summary</c> is written by the server from
/// the command; the slot, resource and booking are what the wire shows. Only <c>Status</c> changes.
/// </summary>
public sealed class Proposal
{
    public required Guid Id { get; init; }

    public required Guid ConversationId { get; init; }

    public required Guid OwnerUserId { get; init; }

    public required ProposedAction Command { get; init; }

    public required string Summary { get; init; }

    /// <summary>The message of the turn that produced it: the confirmation's actor carries it (AUDIT-4).</summary>
    public required Guid OriginMessageId { get; init; }

    public required Guid ResourceId { get; init; }

    public required DateTimeOffset Start { get; init; }

    public required DateTimeOffset End { get; init; }

    public required int? Attendees { get; init; }

    public required Guid? BookingId { get; init; }

    public required DateTimeOffset CreatedAt { get; init; }

    public required DateTimeOffset ExpiresAt { get; init; }

    public ProposalStatus Status { get; set; } = ProposalStatus.Pending;

    private int claimed;

    /// <summary>
    /// AGENT-3: the one atomic step from open to being acted on. Exactly one confirmation or dismissal gets true, before
    /// anything is written, so a second press, or a dismissal during the write, finds the proposal taken. The claim is
    /// kept until the confirmation ends; a write that throws gives it back through <see cref="ReleaseClaim"/>.
    /// </summary>
    public bool TryClaim() => Interlocked.CompareExchange(ref claimed, 1, 0) == 0;

    /// <summary>Only for the confirmation that holds the claim, when its write threw: nothing was written, so the proposal stays Pending and a retry may run it.</summary>
    public void ReleaseClaim() => Volatile.Write(ref claimed, 0);

    /// <summary>Assistant C9: a proposal can be confirmed or dismissed only while pending and for 10 minutes.</summary>
    public bool IsOpen(DateTimeOffset now) => Status == ProposalStatus.Pending && now < ExpiresAt;
}
