using Aries.Bookings.Api.Auth;
using Aries.Bookings.Api.Contracts;
using Aries.Bookings.Api.Errors;
using Aries.Bookings.Api.Mappers;
using Aries.Bookings.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aries.Bookings.Api.Controllers;

/// <summary>RES-4's catering menu (api-contract C8.3): anyone reads the items they may order, admins manage them.</summary>
[ApiController]
[Route("api/catering-items")]
public sealed class CateringItemsController(ICateringService catering, HttpActorAccessor actors) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<CateringItemResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemCatalog.MediaType)]
    public async Task<IActionResult> List(CancellationToken ct)
    {
        var result = await catering.ListItemsAsync(actors.Current, ct);
        return result.IsSuccess ? Ok(result.Value.Select(CateringContractMapper.ToResponse).ToList()) : this.ToProblem(result.Violations);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType<CateringItemResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, ProblemCatalog.MediaType)]
    public async Task<IActionResult> Create(CateringItemRequest request, CancellationToken ct)
    {
        var result = await catering.CreateItemAsync(actors.Current, CateringContractMapper.ToDetails(request), ct);
        return result.IsSuccess
            ? Created($"/api/catering-items/{result.Value.Id}", CateringContractMapper.ToResponse(result.Value))
            : this.ToProblem(result.Violations);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType<CateringItemResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, ProblemCatalog.MediaType)]
    public async Task<IActionResult> Update(Guid id, CateringItemRequest request, CancellationToken ct)
    {
        var result = await catering.UpdateItemAsync(actors.Current, id, CateringContractMapper.ToDetails(request), ct);
        return result.IsSuccess ? Ok(CateringContractMapper.ToResponse(result.Value)) : this.ToProblem(result.Violations);
    }

    [HttpPost("{id:guid}/retirement")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType<CateringItemResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, ProblemCatalog.MediaType)]
    public async Task<IActionResult> Retire(Guid id, CateringRetirementRequest request, CancellationToken ct)
    {
        var result = await catering.RetireItemAsync(actors.Current, id, request.Reason, ct);
        return result.IsSuccess ? Ok(CateringContractMapper.ToResponse(result.Value)) : this.ToProblem(result.Violations);
    }
}
