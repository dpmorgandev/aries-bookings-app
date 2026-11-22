using System.ComponentModel.DataAnnotations;
using Aries.Bookings.Api.Auth;
using Aries.Bookings.Api.Contracts;
using Aries.Bookings.Api.Errors;
using Aries.Bookings.Api.Filters;
using Aries.Bookings.Api.Mappers;
using Aries.Bookings.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aries.Bookings.Api.Controllers;

[ApiController]
[Route("api/users")]
[Authorize(Roles = "Admin")]
public sealed class UsersController(IUserService users, HttpActorAccessor actors) : ControllerBase
{
    private const int DefaultPageSize = 25;
    private const int MaxPageSize = 100;

    /// <summary>The last page whose offset, (page - 1) × pageSize, still fits an int (API-4).</summary>
    private const int MaxPage = int.MaxValue / MaxPageSize;

    [HttpGet]
    [ProducesResponseType<PageResponse<UserResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, ProblemCatalog.MediaType)]
    public async Task<IActionResult> List(
        [FromQuery] string? search,
        [FromQuery, AllowedValues(nameof(UserRole.Admin), nameof(UserRole.Member), null)] string? role,
        [FromQuery] bool? active,
        [FromQuery, Range(1, MaxPage)] int page = 1,
        [FromQuery, Range(1, MaxPageSize)] int pageSize = DefaultPageSize,
        CancellationToken ct = default)
    {
        var result = await users.ListAsync(actors.Current, ContractMapper.ToQuery(search, role, active, page, pageSize), ct);
        return result.IsSuccess ? Ok(ContractMapper.ToResponse(result.Value)) : this.ToProblem(result.Violations);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType<UserResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemCatalog.MediaType)]
    public async Task<IActionResult> Get(Guid id, CancellationToken ct)
    {
        var result = await users.GetAsync(actors.Current, id, ct);
        return result.IsSuccess ? Ok(ContractMapper.ToResponse(result.Value)) : this.ToProblem(result.Violations);
    }

    [HttpPost]
    [Idempotent]
    [ProducesResponseType<UserResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity, ProblemCatalog.MediaType)]
    public async Task<IActionResult> Create(
        UserRequest request,
        [FromHeader(Name = IdempotencyFilter.KeyHeader)] string? idempotencyKey,
        CancellationToken ct)
    {
        var result = await users.CreateAsync(actors.Current, ContractMapper.ToDetails(request), ct);
        return result.IsSuccess
            ? Created($"/api/users/{result.Value.Id}", ContractMapper.ToResponse(result.Value))
            : this.ToProblem(result.Violations);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType<UserResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity, ProblemCatalog.MediaType)]
    public async Task<IActionResult> Update(Guid id, UserRequest request, CancellationToken ct)
    {
        var result = await users.UpdateAsync(actors.Current, id, ContractMapper.ToDetails(request), ct);
        return result.IsSuccess ? Ok(ContractMapper.ToResponse(result.Value)) : this.ToProblem(result.Violations);
    }

    [HttpPost("{id:guid}/deactivation")]
    [ProducesResponseType<UserResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity, ProblemCatalog.MediaType)]
    public async Task<IActionResult> Deactivate(Guid id, DeactivationRequest request, CancellationToken ct)
    {
        var result = await users.DeactivateAsync(actors.Current, id, request.Reason, ct);
        return result.IsSuccess ? Ok(ContractMapper.ToResponse(result.Value)) : this.ToProblem(result.Violations);
    }
}
