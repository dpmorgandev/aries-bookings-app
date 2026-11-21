using Aries.Bookings.Api.Auth;
using Aries.Bookings.Api.Contracts;
using Aries.Bookings.Api.Errors;
using Aries.Bookings.Api.Mappers;
using Aries.Bookings.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aries.Bookings.Api.Controllers;

/// <summary>
/// A resource's constraints (api-contract C8.5): CON-10's rules for anyone, the admin's own set and CON-11's preview
/// before a tightened constraint is saved.
/// </summary>
[ApiController]
[Route("api/resources/{id:guid}")]
public sealed class ResourceConstraintsController(IConstraintService constraints, HttpActorAccessor actors) : ControllerBase
{
    [HttpGet("rules")]
    [ProducesResponseType<IReadOnlyList<RuleTextResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemCatalog.MediaType)]
    public async Task<IActionResult> Rules(Guid id, CancellationToken ct)
    {
        var result = await constraints.GetRulesAsync(actors.Current, id, ct);
        return result.IsSuccess ? Ok(ConstraintContractMapper.ToResponse(result.Value)) : this.ToProblem(result.Violations);
    }

    [HttpGet("constraints")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType<ConstraintSetBody>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemCatalog.MediaType)]
    public async Task<IActionResult> Get(Guid id, CancellationToken ct)
    {
        var result = await constraints.GetForResourceAsync(actors.Current, id, ct);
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
    public async Task<IActionResult> Put(Guid id, ConstraintSetBody request, CancellationToken ct)
    {
        var result = await constraints.SetForResourceAsync(actors.Current, id, ConstraintContractMapper.ToConstraints(request), ct);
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
    public async Task<IActionResult> Preview(Guid id, ConstraintSetBody request, CancellationToken ct)
    {
        var result = await constraints.PreviewAsync(actors.Current, id, ConstraintContractMapper.ToConstraints(request), ct);
        return result.IsSuccess ? Ok(ConstraintContractMapper.ToResponse(result.Value)) : this.ToProblem(result.Violations);
    }
}
