using System.ComponentModel.DataAnnotations;
using Aries.Bookings.Api.Auth;
using Aries.Bookings.Api.Contracts;
using Aries.Bookings.Api.Errors;
using Aries.Bookings.Api.Filters;
using Aries.Bookings.Api.Mappers;
using Aries.Bookings.Domain.Resources;
using Aries.Bookings.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aries.Bookings.Api.Controllers;

[ApiController]
[Route("api/resources")]
public sealed class ResourcesController(IResourceService resources, HttpActorAccessor actors) : ControllerBase
{
    private const int DefaultPageSize = 25;
    private const int MaxPageSize = 100;

    /// <summary>The last page whose offset, (page - 1) × pageSize, still fits an int (API-4).</summary>
    private const int MaxPage = int.MaxValue / MaxPageSize;

    [HttpGet]
    [ProducesResponseType<PageResponse<ResourceResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemCatalog.MediaType)]
    public async Task<IActionResult> List(
        [FromQuery, AllowedValues(ResourceTypeCodes.Room, ResourceTypeCodes.Car, null)] string? type,
        [FromQuery] string? location,
        [FromQuery] bool includeRetired = false,
        [FromQuery, Range(1, MaxPage)] int page = 1,
        [FromQuery, Range(1, MaxPageSize)] int pageSize = DefaultPageSize,
        CancellationToken ct = default)
    {
        var query = new ResourceQuery(type, location, includeRetired, page, pageSize);
        var result = await resources.ListAsync(actors.Current, query, ct);
        return result.IsSuccess ? Ok(ContractMapper.ToResponse(result.Value)) : this.ToProblem(result.Violations);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType<ResourceResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemCatalog.MediaType)]
    public async Task<IActionResult> Get(Guid id, CancellationToken ct)
    {
        var result = await resources.GetAsync(actors.Current, id, ct);
        return result.IsSuccess ? Ok(ContractMapper.ToResponse(result.Value)) : this.ToProblem(result.Violations);
    }

    [HttpPost]
    [Idempotent]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType<ResourceResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity, ProblemCatalog.MediaType)]
    public async Task<IActionResult> Create(
        CreateResourceRequest request,
        [FromHeader(Name = IdempotencyFilter.KeyHeader)] string? idempotencyKey,
        CancellationToken ct)
    {
        var result = await resources.CreateAsync(actors.Current, ContractMapper.TypeCodeOf(request), ContractMapper.ToDetails(request), ct);
        return result.IsSuccess
            ? Created($"/api/resources/{result.Value.Id}", ContractMapper.ToResponse(result.Value))
            : this.ToProblem(result.Violations);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType<ResourceResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity, ProblemCatalog.MediaType)]
    public async Task<IActionResult> Update(Guid id, UpdateResourceRequest request, CancellationToken ct)
    {
        var result = await resources.UpdateAsync(actors.Current, id, ContractMapper.ToDetails(request), ct);
        return result.IsSuccess ? Ok(ContractMapper.ToResponse(result.Value)) : this.ToProblem(result.Violations);
    }

    [HttpPost("{id:guid}/retirement")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType<ResourceRetirementResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, ProblemCatalog.MediaType)]
    public async Task<IActionResult> Retire(Guid id, RetirementRequest request, CancellationToken ct)
    {
        var result = await resources.RetireAsync(actors.Current, id, request.Reason, ct);
        return result.IsSuccess ? Ok(ContractMapper.ToResponse(result.Value)) : this.ToProblem(result.Violations);
    }
}
