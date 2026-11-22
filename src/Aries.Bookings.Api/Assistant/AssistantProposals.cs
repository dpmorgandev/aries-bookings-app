using Aries.Bookings.Api.Contracts;
using Aries.Bookings.Api.Mappers;
using Aries.Bookings.Domain.Audit;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Services;

namespace Aries.Bookings.Api.Assistant;

/// <summary>
/// Assistant C5.4, C5.5: the only way a proposal becomes a write. The person's Confirm runs the stored command through
/// the same Services method the REST route calls, as the owner on the assistant channel with the message that led to it
/// (AUDIT-4), so every rule is checked again now. A dismissal writes nothing. Each outcome is queued as a note for the
/// model's next turn (C5.6).
/// </summary>
public sealed class AssistantProposals(AssistantStore store, IBookingService bookings, TimeProvider clock)
{
    public async Task<Result<ConfirmationResponse>> ConfirmAsync(Actor caller, Guid proposalId, CancellationToken ct)
    {
        var opened = Claim(caller, proposalId);
        if (!opened.IsSuccess)
        {
            return Result<ConfirmationResponse>.Failure([.. opened.Violations]);
        }

        var proposal = opened.Value;
        var actor = caller with { Channel = Channel.Assistant, AssistantMessageId = proposal.OriginMessageId };
        var made = await RunAsync(actor, proposal, ct);
        if (!made.IsSuccess)
        {
            var broken = string.Join("; ", made.Violations.Select(violation => $"{violation.RuleId} {violation.Message}"));
            Close(proposal, ProposalStatus.Failed, $"The person pressed Confirm on proposal {proposal.Id} ({proposal.Summary}) but it failed: {broken}");
            return Result<ConfirmationResponse>.Failure([.. made.Violations]);
        }

        var bookingId = made.Value.Booking.Id;
        Close(proposal, ProposalStatus.Confirmed, $"The person confirmed proposal {proposal.Id} ({proposal.Summary}); booking {bookingId} {Done(proposal.Command)}.");
        return Result<ConfirmationResponse>.Success(new ConfirmationResponse(
            AssistantContractMapper.ToResponse(proposal), BookingContractMapper.ToResponse(made.Value), [UiActions.OpenBooking(bookingId)]));
    }

    public Result<RejectionResponse> Reject(Actor caller, Guid proposalId)
    {
        var opened = Claim(caller, proposalId);
        if (!opened.IsSuccess)
        {
            return Result<RejectionResponse>.Failure([.. opened.Violations]);
        }

        var proposal = opened.Value;
        Close(proposal, ProposalStatus.Rejected, $"The person declined proposal {proposal.Id} ({proposal.Summary}); nothing was changed.");
        return Result<RejectionResponse>.Success(new RejectionResponse(AssistantContractMapper.ToResponse(proposal)));
    }

    /// <summary>
    /// The owner's proposal, claimed for this one confirmation or dismissal: another user's is not found (404); one that is closed,
    /// expired or already claimed (a confirmation still writing, or a second press) is AGENT-3 (409), so exactly one caller wins.
    /// The claim is held until the confirmation ends, and released if its write throws.
    /// </summary>
    private Result<Proposal> Claim(Actor caller, Guid proposalId)
    {
        if (store.FindProposal(proposalId, caller.UserId) is not { } proposal)
        {
            return Result<Proposal>.Failure(new RuleViolation(
                RuleIds.Agent3,
                ViolationKind.NotFound,
                $"No proposal {proposalId} exists for you. It may have expired or the assistant may have restarted; ask the assistant again."));
        }

        return proposal.IsOpen(clock.GetUtcNow()) && proposal.TryClaim()
            ? Result<Proposal>.Success(proposal)
            : Result<Proposal>.Failure(new RuleViolation(
                RuleIds.Agent3,
                ViolationKind.Conflict,
                "This proposal is no longer open: it was already confirmed or dismissed, or it expired after 10 minutes. Ask the assistant again."));
    }

    /// <summary>
    /// The write. When it throws (a dropped connection, a cancelled request), nothing was stored, so the claim is released and
    /// the proposal stays Pending for a retry (assistant C5.4); the exception goes on unchanged to the 500 path. No note is queued.
    /// </summary>
    private async Task<Result<BookingView>> RunAsync(Actor actor, Proposal proposal, CancellationToken ct)
    {
        try
        {
            return await RunAsync(actor, proposal.Command, ct);
        }
        catch
        {
            proposal.ReleaseClaim();
            throw;
        }
    }

    private Task<Result<BookingView>> RunAsync(Actor actor, ProposedAction command, CancellationToken ct) => command switch
    {
        CreateBookingAction create => bookings.CreateAsync(actor, create.ResourceId, create.Details, ct),
        ChangeBookingAction change => bookings.ChangeAsync(actor, change.BookingId, change.Details, ct),
        CancelBookingAction cancel => bookings.CancelAsync(actor, cancel.BookingId, cancel.Reason, ct),
        _ => throw new ArgumentOutOfRangeException(nameof(command), command, "Every proposed action is a create, a change or a cancellation."),
    };

    private static string Done(ProposedAction command) => command switch
    {
        CreateBookingAction => "was made",
        ChangeBookingAction => "was changed",
        _ => "was cancelled",
    };

    private void Close(Proposal proposal, ProposalStatus status, string note)
    {
        proposal.Status = status;
        store.QueueNote(proposal.ConversationId, note);
    }
}
