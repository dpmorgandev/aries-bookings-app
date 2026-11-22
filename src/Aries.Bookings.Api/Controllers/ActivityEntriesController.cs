using System.ComponentModel.DataAnnotations;
using Aries.Bookings.Api.Auth;
using Aries.Bookings.Api.Contracts;
using Aries.Bookings.Api.Errors;
using Aries.Bookings.Api.Mappers;
using Aries.Bookings.Services;
using Microsoft.AspNetCore.Mvc;

namespace Aries.Bookings.Api.Controllers;

/// <summary>AUDIT-2 (api-contract C8.8): an admin browses everyone's activity; a Member reads their own.</summary>
[ApiController]
[Route("api/activity-entries")]
public sealed class ActivityEntriesController(IActivityService activity, HttpActorAccessor actors) : ControllerBase
{
    private const int DefaultPageSize = 25;
    private const int MaxPageSize = 100;

    /// <summary>The last page whose offset, (page - 1) × pageSize, still fits an int (API-4).</summary>
    private const int MaxPage = int.MaxValue / MaxPageSize;

    [HttpGet]
    [ProducesResponseType<PageResponse<ActivityEntryResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, ProblemCatalog.MediaType)]
    public async Task<IActionResult> List(
        [FromQuery] Guid? userId,
        [FromQuery, AllowedValues("User", "Resource", "Constraint", "Booking", "Block", "CateringOrder", "CateringItem", null)] string? entityType,
        [FromQuery] Guid? entityId,
        [FromQuery] string? action,
        [FromQuery, AllowedValues("Ui", "Api", "Assistant", "System", null)] string? channel,
        [FromQuery] string? from,
        [FromQuery] string? to,
        [FromQuery, Range(1, MaxPage)] int page = 1,
        [FromQuery, Range(1, MaxPageSize)] int pageSize = DefaultPageSize,
        CancellationToken ct = default)
    {
        var fromDate = QueryDates.Read(ModelState, nameof(from), from, isRequired: false);
        var toDate = QueryDates.Read(ModelState, nameof(to), to, isRequired: false);
        if (!ModelState.IsValid)
        {
            return ValidationProblems.ForWireKeys(ControllerContext, ModelState);
        }

        var query = ActivityContractMapper.ToQuery(userId, entityType, entityId, action, channel, fromDate, toDate, page, pageSize);
        var result = await activity.ListAsync(actors.Current, query, ct);
        return result.IsSuccess ? Ok(ActivityContractMapper.ToResponse(result.Value)) : this.ToProblem(result.Violations);
    }
}
