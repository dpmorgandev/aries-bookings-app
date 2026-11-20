using System.ComponentModel.DataAnnotations;

namespace Aries.Bookings.Api.Contracts;

/// <summary>
/// <c>POST /api/bookings</c> (api-contract C8.6). <c>Catering</c> is RES-4's add-on to a room booking; <c>ForUserId</c> is
/// BOOK-10's "for" user, an Admin's to send.
/// </summary>
public sealed record CreateBookingRequest(
    [Required] Guid? ResourceId,
    [Required] DateTimeOffset? Start,
    [Required] DateTimeOffset? End,
    [Required, Range(1, int.MaxValue)] int? Attendees,
    [Required] string Title,
    CateringRequest? Catering = null,
    Guid? ForUserId = null);
