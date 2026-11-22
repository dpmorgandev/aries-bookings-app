using System.ComponentModel.DataAnnotations;
using System.Text;
using Aries.Bookings.Api.Auth;
using Aries.Bookings.Api.Calendar;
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
[Route("api/bookings")]
public sealed class BookingsController(IBookingService bookings, HttpActorAccessor actors, TimeProvider clock) : ControllerBase
{
    private const int DefaultPageSize = 25;
    private const int MaxPageSize = 100;

    /// <summary>The last page whose offset, (page - 1) × pageSize, still fits an int (API-4).</summary>
    private const int MaxPage = int.MaxValue / MaxPageSize;

    [HttpGet]
    [ProducesResponseType<PageResponse<BookingResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, ProblemCatalog.MediaType)]
    public async Task<IActionResult> List(
        [FromQuery] Guid? resourceId,
        [FromQuery] Guid? userId,
        [FromQuery, AllowedValues(ResourceTypeCodes.Room, ResourceTypeCodes.Car, null)] string? type,
        [FromQuery] string? status,
        [FromQuery, AllowedValues(nameof(Domain.Bookings.BookingKind.Booking), nameof(Domain.Bookings.BookingKind.Block), null)] string? kind,
        [FromQuery] string? from,
        [FromQuery] string? to,
        [FromQuery, AllowedValues(BookingContractMapper.SortByStart, BookingContractMapper.SortByNewest, null)] string? sort,
        [FromQuery] bool startsAfterNow = false,
        [FromQuery, Range(1, MaxPage)] int page = 1,
        [FromQuery, Range(1, MaxPageSize)] int pageSize = DefaultPageSize,
        CancellationToken ct = default)
    {
        var fromDate = QueryDates.Read(ModelState, nameof(from), from, isRequired: false);
        var toDate = QueryDates.Read(ModelState, nameof(to), to, isRequired: false);
        if (toDate == DateOnly.MaxValue)
        {
            // 'to' is inclusive, so the day after the calendar's last day does not exist.
            ModelState.AddModelError(nameof(to), $"'{to}' is the calendar's last day, so nothing can follow it. Send a 'to' before 9999-12-31.");
        }

        if (!BookingContractMapper.TryParseStatuses(status, out var statuses))
        {
            ModelState.AddModelError(
                nameof(status), $"status '{status}' is not a list of Active, Pending and Cancelled. Send them comma-separated, for example Active,Pending.");
        }

        if (!ModelState.IsValid)
        {
            return ValidationProblems.ForWireKeys(ControllerContext, ModelState);
        }

        var query = BookingContractMapper.ToQuery(resourceId, userId, type, statuses, kind, fromDate, toDate, sort, page, pageSize, startsAfterNow);
        var result = await bookings.ListAsync(actors.Current, query, ct);
        return result.IsSuccess ? Ok(BookingContractMapper.ToResponse(result.Value)) : this.ToProblem(result.Violations);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType<BookingResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemCatalog.MediaType)]
    public async Task<IActionResult> Get(Guid id, CancellationToken ct)
    {
        var result = await bookings.GetAsync(actors.Current, id, ct);
        return result.IsSuccess ? Ok(BookingContractMapper.ToResponse(result.Value)) : this.ToProblem(result.Violations);
    }

    [HttpPost]
    [Idempotent]
    [ProducesResponseType<BookingResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity, ProblemCatalog.MediaType)]
    public async Task<IActionResult> Create(
        CreateBookingRequest request,
        [FromHeader(Name = IdempotencyFilter.KeyHeader)] string? idempotencyKey,
        CancellationToken ct)
    {
        var result = await bookings.CreateAsync(actors.Current, request.ResourceId!.Value, BookingContractMapper.ToDetails(request), ct);
        return result.IsSuccess
            ? Created($"/api/bookings/{result.Value.Booking.Id}", BookingContractMapper.ToResponse(result.Value))
            : this.ToProblem(result.Violations);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType<BookingResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity, ProblemCatalog.MediaType)]
    public async Task<IActionResult> Change(Guid id, ChangeBookingRequest request, CancellationToken ct)
    {
        var result = await bookings.ChangeAsync(actors.Current, id, BookingContractMapper.ToDetails(request), ct);
        return result.IsSuccess ? Ok(BookingContractMapper.ToResponse(result.Value)) : this.ToProblem(result.Violations);
    }

    [HttpPost("{id:guid}/cancellation")]
    [ProducesResponseType<BookingResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity, ProblemCatalog.MediaType)]
    public async Task<IActionResult> Cancel(Guid id, CancelBookingRequest request, CancellationToken ct)
    {
        var result = await bookings.CancelAsync(actors.Current, id, request.Reason, ct);
        return result.IsSuccess ? Ok(BookingContractMapper.ToResponse(result.Value)) : this.ToProblem(result.Violations);
    }

    /// <summary>BOOK-7: the booking's owner checks in from 15 minutes before its start to 15 minutes after it.</summary>
    [HttpPost("{id:guid}/check-in")]
    [ProducesResponseType<BookingResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity, ProblemCatalog.MediaType)]
    public async Task<IActionResult> CheckIn(Guid id, CancellationToken ct)
    {
        var result = await bookings.CheckInAsync(actors.Current, id, ct);
        return result.IsSuccess ? Ok(BookingContractMapper.ToResponse(result.Value)) : this.ToProblem(result.Violations);
    }

    /// <summary>BOOK-8: the mocked calendar invite, an <c>.ics</c> download of the booking.</summary>
    [HttpGet("{id:guid}/calendar-invite")]
    [ProducesResponseType<string>(StatusCodes.Status200OK, CalendarInvite.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemCatalog.MediaType)]
    public async Task<IActionResult> CalendarInviteFor(Guid id, CancellationToken ct)
    {
        var now = clock.GetUtcNow();
        var result = await bookings.GetForInviteAsync(actors.Current, id, ct);
        return result.IsSuccess
            ? File(Encoding.UTF8.GetBytes(CalendarInvite.Write(result.Value, now)), $"{CalendarInvite.MediaType}; charset=utf-8", CalendarInvite.FileName(id))
            : this.ToProblem(result.Violations);
    }

    /// <summary>CON-9: an admin approves a pending booking, which becomes Active.</summary>
    [HttpPost("{id:guid}/approval")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType<BookingResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, ProblemCatalog.MediaType)]
    public async Task<IActionResult> Approve(Guid id, ApprovalRequest request, CancellationToken ct)
    {
        var result = await bookings.ApproveAsync(actors.Current, id, request.Reason, ct);
        return result.IsSuccess ? Ok(BookingContractMapper.ToResponse(result.Value)) : this.ToProblem(result.Violations);
    }

    /// <summary>CON-9: an admin rejects a pending booking with a reason; it frees its slot and reads as Cancelled.</summary>
    [HttpPost("{id:guid}/rejection")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType<BookingResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemCatalog.MediaType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, ProblemCatalog.MediaType)]
    public async Task<IActionResult> Reject(Guid id, RejectionRequest request, CancellationToken ct)
    {
        var result = await bookings.RejectAsync(actors.Current, id, request.Reason, ct);
        return result.IsSuccess ? Ok(BookingContractMapper.ToResponse(result.Value)) : this.ToProblem(result.Violations);
    }
}
