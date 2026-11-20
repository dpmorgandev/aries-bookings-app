using Aries.Bookings.Api.Auth;
using Aries.Bookings.Api.Contracts;
using Aries.Bookings.Api.Errors;
using Aries.Bookings.Api.Mappers;
using Aries.Bookings.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aries.Bookings.Api.Controllers;

/// <summary>
/// A resource type's default constraints (api-contract C8.5): the words the find screen shows for a type, the admin's
/// defaults and CON-11's preview across every resource of the type that takes them.
/// </summary>
[ApiController]
[Route("api/resource-types/{type}")]
public sealed class ResourceTypeConstraintsController(IConstraintService constraints, HttpActorAccessor actors) : ControllerBase
{
    [HttpGet("rules")]
    [ProducesResponseType<IReadOnlyList<RuleTextResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemCatalog.MediaType)]
    public async Task<IActionResult> Rules(string type, CancellationToken ct)
    {
        var result = await constraints.GetTypeRulesAsync(actors.Current, type, ct);
        return result.IsSuccess ? Ok(ConstraintContractMapper.ToResponse(result.Value)) : this.ToProblem(result.Violations);
    }

    [HttpGet("constraints")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType<ConstraintSetBody>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemCatalog.MediaType)]
    public async Task<IActionResult> Get(string type, CancellationToken ct)
    {
        var result = await constraints.GetForTypeAsync(actors.Current, type, ct);
        return result.IsSuccess ? Ok(ConstraintContractMapper.ToResponse(result.Value)) : this.ToProblem(result.Violations);
    }

    [HttpPut("constraints")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType<ConstraintSetBody>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity, ProblemCatalog.MediaType)]
    public async Task<IActionResult> Put(string type, ConstraintSetBody request, CancellationToken ct)
    {
        var result = await constraints.SetForTypeAsync(actors.Current, type, ConstraintContractMapper.ToConstraints(request), ct);
        return result.IsSuccess ? Ok(ConstraintContractMapper.ToResponse(result.Value)) : this.ToProblem(result.Violations);
    }

    [HttpPost("constraint-previews")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType<ConstraintPreviewResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity, ProblemCatalog.MediaType)]
    public async Task<IActionResult> Preview(string type, ConstraintSetBody request, CancellationToken ct)
    {
        var result = await constraints.PreviewForTypeAsync(actors.Current, type, ConstraintContractMapper.ToConstraints(request), ct);
        return result.IsSuccess ? Ok(ConstraintContractMapper.ToResponse(result.Value)) : this.ToProblem(result.Violations);
    }
}
