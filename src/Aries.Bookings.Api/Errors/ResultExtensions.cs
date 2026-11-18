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

    private static ObjectResult ProblemResult(this ControllerBase controller, ProblemDetails problem)
    {
        ProblemCatalog.Stamp(controller.HttpContext, problem);
        return new ObjectResult(problem) { StatusCode = problem.Status, ContentTypes = { ProblemCatalog.MediaType } };
    }
}
