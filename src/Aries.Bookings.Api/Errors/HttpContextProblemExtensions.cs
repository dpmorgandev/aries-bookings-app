using Microsoft.AspNetCore.Mvc;

namespace Aries.Bookings.Api.Errors;

internal static class HttpContextProblemExtensions
{
    /// <summary>Answers outside a controller (auth handler, rate limiter, exception handler): status, stamp, write.</summary>
    public static async ValueTask<bool> TryWriteProblemAsync(this HttpContext http, ProblemDetails problem)
    {
        http.Response.StatusCode = problem.Status!.Value;
        ProblemCatalog.Stamp(http, problem);
        var service = http.RequestServices.GetRequiredService<IProblemDetailsService>();
        return await service.TryWriteAsync(new ProblemDetailsContext { HttpContext = http, ProblemDetails = problem });
    }
}
