using System.ComponentModel.DataAnnotations;
using Aries.Bookings.Api.Auth;
using Aries.Bookings.Api.Contracts;
using Aries.Bookings.Api.Errors;
using Aries.Bookings.Api.Mappers;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Resources;
using Aries.Bookings.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Aries.Bookings.Api.Controllers;

/// <summary>UTIL-1, UTIL-3, UTIL-4 (api-contract C8.7): an admin's reads of how much the resources are used.</summary>
[ApiController]
[Route("api/utilisation")]
[Authorize(Roles = "Admin")]
public sealed class UtilisationController(IUtilisationService utilisation, HttpActorAccessor actors) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<UtilisationRowResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemCatalog.MediaType)]
    public async Task<IActionResult> List(
        [FromQuery] string? from,
        [FromQuery] string? to,
        [FromQuery, AllowedValues(ResourceTypeCodes.Room, ResourceTypeCodes.Car, null)] string? type,
        [FromQuery] Guid? resourceId,
        CancellationToken ct)
    {
        if (!TryReadRange(from, to, out var query, type, resourceId))
        {
            return ValidationProblems.ForWireKeys(ControllerContext, ModelState);
        }

        var result = await utilisation.GetAsync(actors.Current, query, ct);
        return result.IsSuccess
            ? Ok(result.Value.Select(UtilisationContractMapper.ToResponse).ToList())
            : RangeOrProblem(result.Violations);
    }

    [HttpGet("insights")]
    [ProducesResponseType<InsightsResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, ProblemCatalog.MediaType)]
    public async Task<IActionResult> Insights(
        [FromQuery] string? from,
        [FromQuery] string? to,
        [FromQuery, AllowedValues(ResourceTypeCodes.Room, ResourceTypeCodes.Car, null)] string? type,
        CancellationToken ct)
    {
        if (!TryReadRange(from, to, out var query, type, null))
        {
            return ValidationProblems.ForWireKeys(ControllerContext, ModelState);
        }

        var result = await utilisation.GetInsightsAsync(actors.Current, query, ct);
        return result.IsSuccess ? Ok(UtilisationContractMapper.ToResponse(result.Value)) : RangeOrProblem(result.Violations);
    }

    private bool TryReadRange(string? from, string? to, out UtilisationQuery query, string? type, Guid? resourceId)
    {
        var fromDate = QueryDates.Read(ModelState, nameof(from), from, isRequired: true);
        var toDate = QueryDates.Read(ModelState, nameof(to), to, isRequired: true);
        query = ModelState.IsValid
            ? UtilisationContractMapper.ToQuery(fromDate!.Value, toDate!.Value, type, resourceId)
            : null!;
        return ModelState.IsValid;
    }

    /// <summary>A range the service refuses is a 400 shape error naming the range (api-contract C2.6); any other failure keeps its own status.</summary>
    private IActionResult RangeOrProblem(IReadOnlyList<RuleViolation> violations)
    {
        if (violations[0].Kind != ViolationKind.BusinessRule)
        {
            return this.ToProblem(violations);
        }

        var modelState = new ModelStateDictionary();
        modelState.AddModelError("to", violations[0].Message);
        return ValidationProblems.ForWireKeys(ControllerContext, modelState);
    }
}
