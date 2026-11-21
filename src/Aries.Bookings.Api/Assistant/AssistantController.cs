using System.Globalization;
using Aries.Bookings.Api.Auth;
using Aries.Bookings.Api.Contracts;
using Aries.Bookings.Api.Errors;
using Aries.Bookings.Api.Filters;
using Aries.Bookings.Domain.Common;
using Microsoft.AspNetCore.Mvc;

namespace Aries.Bookings.Api.Assistant;

/// <summary>
/// The assistant's routes (assistant C6, AGENT-1..7). Messages never write; only a confirmation does, and only for the
/// owner of the proposal. Without an OpenAI key every route that needs the model is a 503 and the rest of the app works.
/// </summary>
[ApiController]
[Route("api/assistant")]
public sealed class AssistantController(
    AssistantOptions options,
    AssistantStore store,
    AssistantOrchestrator orchestrator,
    AssistantLimits limits,
    AssistantProposals proposals,
    HttpActorAccessor actors) : ControllerBase
{
    private const string NoKeyDetail = "The assistant is off because no OpenAI key is set. Everything else works.";
    private const string OpenAiFailedDetail = "The assistant couldn't reach OpenAI just now; the rest of the app works.";

    [HttpGet("status")]
    [ProducesResponseType<AssistantStatusResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemCatalog.MediaType)]
    public IActionResult Status() =>
        Ok(new AssistantStatusResponse(options.IsEnabled, options.Model, options.IsEnabled ? null : "NoKey"));

    [HttpPost("conversations")]
    [ProducesResponseType<ConversationResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable, ProblemCatalog.MediaType)]
    public IActionResult Start()
    {
        if (!options.IsEnabled)
        {
            return Unavailable(NoKeyDetail);
        }

        var conversation = store.Start(actors.Current.UserId);
        return StatusCode(StatusCodes.Status201Created, new ConversationResponse(conversation.Id, conversation.ExpiresAt));
    }

    [HttpPost("conversations/{id:guid}/messages")]
    [ProducesResponseType<AssistantTurnResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status429TooManyRequests, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable, ProblemCatalog.MediaType)]
    public async Task<IActionResult> Send(Guid id, SendMessageRequest request, CancellationToken ct)
    {
        if (!options.IsEnabled)
        {
            return Unavailable(NoKeyDetail);
        }

        var actor = actors.Current;
        if (store.FindConversation(id, actor.UserId) is not { } conversation)
        {
            return this.ToProblem([ConversationNotFound(id)]);
        }

        if (await limits.RefuseAsync(actor, conversation, ct) is { } refusal)
        {
            return Refuse(refusal);
        }

        var caller = new AssistantCaller(actor.UserId, User.FindFirst("name")!.Value, actor.Role);
        try
        {
            var turn = await orchestrator.SendAsync(caller, conversation, request.Text, ct);
            return turn.IsSuccess ? Ok(turn.Value) : this.ToProblem(turn.Violations);
        }
        catch (AssistantUnavailableException)
        {
            return Unavailable(OpenAiFailedDetail);
        }
    }

    [HttpPost("proposals/{id:guid}/confirmation")]
    [Idempotent]
    [ProducesResponseType<ConfirmationResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity, ProblemCatalog.MediaType)]
    public async Task<IActionResult> Confirm(
        Guid id, [FromHeader(Name = IdempotencyFilter.KeyHeader)] string? idempotencyKey, CancellationToken ct)
    {
        var result = await proposals.ConfirmAsync(actors.Current, id, ct);
        return result.IsSuccess ? Ok(result.Value) : this.ToProblem(result.Violations);
    }

    [HttpPost("proposals/{id:guid}/rejection")]
    [ProducesResponseType<RejectionResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, ProblemCatalog.MediaType)]
    public IActionResult Reject(Guid id)
    {
        var result = proposals.Reject(actors.Current, id);
        return result.IsSuccess ? Ok(result.Value) : this.ToProblem(result.Violations);
    }

    private static RuleViolation ConversationNotFound(Guid id) => new(
        RuleIds.Agent1,
        ViolationKind.NotFound,
        $"No open conversation {id} exists for you. It may have expired after 30 idle minutes; start a new conversation.");

    private ObjectResult Unavailable(string detail) => HttpContext.ToProblemResult(ProblemCatalog.AssistantUnavailable(detail));

    /// <summary>A limit's problem, with <c>Retry-After</c> when waiting helps (assistant C9).</summary>
    private ObjectResult Refuse(LimitRefusal refusal)
    {
        if (refusal.RetryAfterSeconds is { } seconds)
        {
            Response.Headers.RetryAfter = seconds.ToString(CultureInfo.InvariantCulture);
        }

        return HttpContext.ToProblemResult(refusal.Problem);
    }
}
