using Aries.Bookings.Domain.Common;
using Microsoft.AspNetCore.Mvc;

namespace Aries.Bookings.Api.Errors;

public static class ResultExtensions
{
    /// <summary>The one way a controller answers a failed <see cref="Result{T}"/> (architecture C5.3).</summary>
    public static ObjectResult ToProblem(this ControllerBase controller, IReadOnlyList<RuleViolation> violations) =>
        controller.ProblemResult(ProblemCatalog.FromViolations(violations));

    /// <summary>The 401 of a refused sign-in: the same body whatever the reason (api-contract C3.5).</summary>
    internal static ObjectResult ToUnauthenticated(this ControllerBase controller, string detail) =>
        controller.ProblemResult(ProblemCatalog.Unauthenticated(detail));

    /// <summary>Answers a problem from an action filter, stamped and typed as a controller's would be.</summary>
    internal static ObjectResult ToProblemResult(this HttpContext http, ProblemDetails problem)
    {
        ProblemCatalog.Stamp(http, problem);
        return new ObjectResult(problem) { StatusCode = problem.Status, ContentTypes = { ProblemCatalog.MediaType } };
    }

    private static ObjectResult ProblemResult(this ControllerBase controller, ProblemDetails problem) =>
        controller.HttpContext.ToProblemResult(problem);
}
