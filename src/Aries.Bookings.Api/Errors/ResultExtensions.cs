using Aries.Bookings.Domain.Common;
using Microsoft.AspNetCore.Mvc;

namespace Aries.Bookings.Api.Errors;

public static class ResultExtensions
{
    public static ObjectResult ToProblem(this ControllerBase controller, IReadOnlyList<RuleViolation> violations) => throw new NotImplementedException();
}
