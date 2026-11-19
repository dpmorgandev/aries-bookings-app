using System.ComponentModel.DataAnnotations;

namespace Aries.Bookings.Api.Contracts;

/// <summary><c>POST /api/bookings</c> (api-contract C8.6). Catering and <c>forUserId</c> join in their own nodes.</summary>
public sealed record CreateBookingRequest(
    [Required] Guid? ResourceId,
    [Required] DateTimeOffset? Start,
    [Required] DateTimeOffset? End,
    [Required, Range(1, int.MaxValue)] int? Attendees,
    [Required] string Title);
