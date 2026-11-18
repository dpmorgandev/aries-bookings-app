using Aries.Bookings.Api.Auth;
using Aries.Bookings.Api.Configuration;
using Aries.Bookings.Api.Contracts;
using Aries.Bookings.Api.Errors;
using Aries.Bookings.Api.Mappers;
using Aries.Bookings.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Aries.Bookings.Api.Controllers;

[ApiController]
[Route("api/sessions")]
public sealed class SessionsController(IAuthService auth, TokenIssuer tokens) : ControllerBase
{
    [HttpPost]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitPolicies.SignIn)]
    [ProducesResponseType<SessionResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status429TooManyRequests, ProblemCatalog.MediaType)]
    public async Task<IActionResult> Create(SessionRequest request, CancellationToken ct)
    {
        var result = await auth.SignInAsync(request.Email, request.Password, ct);
        if (!result.IsSuccess)
        {
            return this.ToUnauthenticated(result.Violations[0].Message);
        }

        var response = ContractMapper.ToResponse(tokens.Issue(result.Value), result.Value);
        return StatusCode(StatusCodes.Status201Created, response);
    }
}
