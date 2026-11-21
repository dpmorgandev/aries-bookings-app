using System.ComponentModel.DataAnnotations;

namespace Aries.Bookings.Api.Contracts;

/// <summary>
/// <c>PUT /api/bookings/{id}</c> (api-contract C8.6): the create body minus <c>resourceId</c> and <c>forUserId</c>, which
/// are unknown fields here. <c>Catering</c> replaces the booking's order; null removes it.
/// </summary>
public sealed record ChangeBookingRequest(
    [Required] DateTimeOffset? Start,
    [Required] DateTimeOffset? End,
    [Required, Range(1, int.MaxValue)] int? Attendees,
    [Required] string Title,
    CateringRequest? Catering = null);
