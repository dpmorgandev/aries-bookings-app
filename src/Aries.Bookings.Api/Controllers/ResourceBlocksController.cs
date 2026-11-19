using Aries.Bookings.Api.Auth;
using Aries.Bookings.Api.Contracts;
using Aries.Bookings.Api.Errors;
using Aries.Bookings.Api.Filters;
using Aries.Bookings.Api.Mappers;
using Aries.Bookings.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aries.Bookings.Api.Controllers;

/// <summary>RES-5: an admin closes a resource for a period; the block is a booking of kind Block, lifted by its cancellation.</summary>
[ApiController]
[Route("api/resources/{id:guid}/blocks")]
[Authorize(Roles = "Admin")]
public sealed class ResourceBlocksController(IBookingService bookings, HttpActorAccessor actors) : ControllerBase
{
    [HttpPost]
    [Idempotent]
    [ProducesResponseType<BlockResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity, ProblemCatalog.MediaType)]
    public async Task<IActionResult> Create(
        Guid id,
        CreateBlockRequest request,
        [FromHeader(Name = IdempotencyFilter.KeyHeader)] string? idempotencyKey,
        CancellationToken ct)
    {
        var result = await bookings.CreateBlockAsync(actors.Current, id, BookingContractMapper.ToDetails(request), ct);
        return result.IsSuccess
            ? Created($"/api/bookings/{result.Value.Block.Booking.Id}", BookingContractMapper.ToResponse(result.Value))
            : this.ToProblem(result.Violations);
    }
}
