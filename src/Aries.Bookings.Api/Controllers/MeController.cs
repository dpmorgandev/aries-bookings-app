using Aries.Bookings.Api.Auth;
using Aries.Bookings.Api.Contracts;
using Aries.Bookings.Api.Errors;
using Aries.Bookings.Api.Mappers;
using Aries.Bookings.Services;
using Microsoft.AspNetCore.Mvc;

namespace Aries.Bookings.Api.Controllers;

[ApiController]
[Route("api/me")]
public sealed class MeController(IUserService users, HttpActorAccessor actors) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<UserResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemCatalog.MediaType)]
    public async Task<IActionResult> Get(CancellationToken ct)
    {
        var result = await users.GetCurrentUserAsync(actors.Current, ct);
        return result.IsSuccess ? Ok(ContractMapper.ToResponse(result.Value)) : this.ToProblem(result.Violations);
    }
}
