using Aries.Bookings.Services;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Aries.Bookings.Api.Errors;

/// <summary>
/// The one global handler (architecture C5.4, C5.5): a stale xmin is a 409, anything else a generic 500. The exception
/// goes to the log only, redacted, and never into the body.
/// </summary>
public sealed partial class UnexpectedExceptionHandler(SecretRedactor redactor, ILogger<UnexpectedExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var problem = exception is PersistenceConflictException { Reason: ConflictReason.Concurrency }
            ? ProblemCatalog.Concurrency()
            : Unexpected(httpContext, exception);

        return await httpContext.TryWriteProblemAsync(problem);
    }

    private ProblemDetails Unexpected(HttpContext httpContext, Exception exception)
    {
        LogUnexpected(httpContext.Request.Method, httpContext.Request.Path, redactor.Redact(exception.ToString()));
        return new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Title = "Something went wrong",
            Detail = "The request failed unexpectedly. Try again, and quote the traceId if it keeps happening.",
        };
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "Unhandled exception on {Method} {Path}: {Details}")]
    private partial void LogUnexpected(string method, PathString path, string details);
}
