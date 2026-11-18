using Aries.Bookings.Api.Auth;
using Aries.Bookings.Api.Configuration;
using Aries.Bookings.Api.Contracts;
using Aries.Bookings.Api.Errors;
using Aries.Bookings.Api.Mappers;
using Aries.Bookings.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;

namespace Aries.Bookings.Api.Controllers;

/// <summary>The "sign in as" demo picker (architecture C9); with <c>Demo:PickerEnabled</c> false both routes are 404.</summary>
[ApiController]
[Route("api")]
[AllowAnonymous]
public sealed class DemoController(
    IDemoAccountService demoAccounts, IAuthService auth, TokenIssuer tokens, IOptions<DemoOptions> demo) : ControllerBase
{
    [HttpGet("demo-accounts")]
    [ProducesResponseType<DemoAccountResponse[]>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemCatalog.MediaType)]
    public async Task<IActionResult> ListAccounts(CancellationToken ct)
    {
        if (!demo.Value.PickerEnabled)
        {
            return NotFound();
        }

        var result = await demoAccounts.ListAsync(ct);
        return result.IsSuccess ? Ok(result.Value.Select(ContractMapper.ToDemoAccount)) : this.ToProblem(result.Violations);
    }

    [HttpPost("demo-sessions")]
    [EnableRateLimiting(RateLimitPolicies.SignIn)]
    [ProducesResponseType<SessionResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status429TooManyRequests, ProblemCatalog.MediaType)]
    public async Task<IActionResult> CreateSession(DemoSessionRequest request, CancellationToken ct)
    {
        if (!demo.Value.PickerEnabled)
        {
            return NotFound();
        }

        var result = await auth.SignInDemoAsync(request.UserId, ct);
        if (!result.IsSuccess)
        {
            return this.ToProblem(result.Violations);
        }

        var response = ContractMapper.ToResponse(tokens.Issue(result.Value), result.Value);
        return StatusCode(StatusCodes.Status201Created, response);
    }
}
