using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.RegularExpressions;
using Aries.Bookings.Api.Auth;
using Aries.Bookings.Api.Errors;
using Aries.Bookings.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Options;

namespace Aries.Bookings.Api.Filters;

/// <summary>
/// API-5 (architecture C16): with an <c>Idempotency-Key</c> header, a repeat of the same request returns the first
/// 2xx response instead of writing again. It runs after authorization and the <c>[ApiController]</c> 400 check, so a
/// bad shape or token never reserves a key; without the header it does nothing.
/// </summary>
public sealed partial class IdempotencyFilter(
    IIdempotencyService idempotency, HttpActorAccessor actors, IOptions<JsonOptions> json) : IAsyncActionFilter
{
    public const string KeyHeader = "Idempotency-Key";
    public const string ReplayedHeader = "Idempotent-Replayed";

    private const int InProgressRetryAfterSeconds = 2;

    /// <summary>The stored body is written the way the MVC formatter writes the first response (relaxed escaping), so a replay is the same text, "·" and "–" included.</summary>
    private readonly JsonSerializerOptions bodyOptions = new(json.Value.JsonSerializerOptions)
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    [GeneratedRegex("^[A-Za-z0-9-]{1,64}$")]
    private static partial Regex KeyShape();

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var http = context.HttpContext;
        if (!http.Request.Headers.TryGetValue(KeyHeader, out var values))
        {
            await next();
            return;
        }

        if (values.Count != 1 || !KeyShape().IsMatch(values[0]!))
        {
            context.Result = BadKey(context);
            return;
        }

        var key = values[0]!;
        var actor = actors.Current;
        var reservation = await idempotency.ReserveAsync(
            actor, key, http.Request.Method, http.Request.Path, RequestHash(context), http.RequestAborted);
        if (reservation is IdempotencyReservation.Reserved)
        {
            await RunAndRecordAsync(context, next, actor, key);
            return;
        }

        context.Result = Answer(http, reservation);
    }

    private async Task RunAndRecordAsync(ActionExecutingContext context, ActionExecutionDelegate next, Actor actor, string key)
    {
        var executed = await next();

        // The key's bookkeeping must outlive a client that hangs up after the write committed, so it ignores RequestAborted.
        if (executed.Exception is null && executed.Result is ObjectResult { StatusCode: >= 200 and < 300 or null } created)
        {
            var body = JsonSerializer.Serialize(created.Value, bodyOptions);
            var location = (created as CreatedResult)?.Location;
            await idempotency.CompleteAsync(actor, key, created.StatusCode ?? StatusCodes.Status200OK, location, body, CancellationToken.None);
            return;
        }

        // A refused or failed first request wrote nothing, so its key is free to be sent again (api-contract C11.7).
        await idempotency.ReleaseAsync(actor, key, CancellationToken.None);
    }

    private IActionResult Answer(HttpContext http, IdempotencyReservation reservation)
    {
        switch (reservation)
        {
            case IdempotencyReservation.Replay replay:
                http.Response.Headers[ReplayedHeader] = "true";
                if (replay.Location is not null)
                {
                    http.Response.Headers.Location = replay.Location;
                }

                return new ContentResult { StatusCode = replay.StatusCode, Content = replay.ResponseBody, ContentType = "application/json" };
            case IdempotencyReservation.InProgress:
                http.Response.Headers.RetryAfter = InProgressRetryAfterSeconds.ToString(CultureInfo.InvariantCulture);
                return http.ToProblemResult(ProblemCatalog.IdempotencyKeyInProgress());
            default:
                return http.ToProblemResult(ProblemCatalog.IdempotencyKeyReused());
        }
    }

    private static IActionResult BadKey(ActionExecutingContext context)
    {
        var modelState = new ModelStateDictionary();
        modelState.AddModelError(
            KeyHeader, $"{KeyHeader} must be 1 to 64 letters, digits or hyphens. Send a fresh UUID, or leave the header out.");
        return ValidationProblems.ForWireKeys(context, modelState);
    }

    /// <summary>SHA-256 of <c>METHOD path</c> and the body arguments in the app's own JSON, so whitespace and field order don't matter.</summary>
    private string RequestHash(ActionExecutingContext context)
    {
        var request = context.HttpContext.Request;
        var bodies = context.ActionDescriptor.Parameters
            .Where(parameter => parameter.BindingInfo?.BindingSource == BindingSource.Body)
            .Select(parameter => JsonSerializer.Serialize(context.ActionArguments[parameter.Name], json.Value.JsonSerializerOptions));
        var canonical = $"{request.Method} {request.Path}\n{string.Join('\n', bodies)}";
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(canonical)));
    }
}
