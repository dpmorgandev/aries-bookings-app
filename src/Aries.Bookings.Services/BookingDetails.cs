namespace Aries.Bookings.Services;

/// <summary>
/// A booking's own fields, sent on create (with the resource) and replaced on change (api-contract C8.6). Catering
/// (RES-4) and <c>forUserId</c> (BOOK-10) join in their own nodes.
/// </summary>
public sealed record BookingDetails(DateTimeOffset Start, DateTimeOffset End, int? Attendees, string? Title);
