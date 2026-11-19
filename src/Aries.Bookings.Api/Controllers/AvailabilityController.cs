using System.ComponentModel.DataAnnotations;
using Aries.Bookings.Api.Auth;
using Aries.Bookings.Api.Contracts;
using Aries.Bookings.Api.Errors;
using Aries.Bookings.Api.Mappers;
using Aries.Bookings.Domain.Resources;
using Aries.Bookings.Services;
using Microsoft.AspNetCore.Mvc;

namespace Aries.Bookings.Api.Controllers;

[ApiController]
[Route("api/availability")]
public sealed class AvailabilityController(IBookingService bookings, HttpActorAccessor actors) : ControllerBase
{
    /// <summary>RES-3: the resources of a type that are free and allowed for <c>[start, end)</c>, by seats ascending.</summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<AvailabilityResultResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemCatalog.MediaType)]
    public async Task<IActionResult> Search(
        [FromQuery, Required, AllowedValues(ResourceTypeCodes.Room, ResourceTypeCodes.Car)] string type,
        [FromQuery, Required] DateTimeOffset? start,
        [FromQuery, Required] DateTimeOffset? end,
        [FromQuery, Range(1, int.MaxValue)] int? attendees,
        [FromQuery] string? features,
        CancellationToken ct)
    {
        if (!BookingContractMapper.TryParseFeatures(features, out var asked))
        {
            ModelState.AddModelError(
                nameof(features), $"'{features}' names a feature that does not exist. Use Screen, VideoConference or Whiteboard, comma-separated.");
            return ValidationProblems.Response(ControllerContext);
        }

        var query = BookingContractMapper.ToQuery(type, start!.Value, end!.Value, attendees, asked);
        var result = await bookings.SearchAvailabilityAsync(actors.Current, query, ct);
        return result.IsSuccess
            ? Ok(result.Value.Select(BookingContractMapper.ToResponse).ToList())
            : this.ToProblem(result.Violations);
    }
}
