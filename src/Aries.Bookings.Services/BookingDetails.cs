namespace Aries.Bookings.Services;

/// <summary>
/// A booking's own fields, sent on create (with the resource) and replaced on change (api-contract C8.6).
/// <c>Catering</c> is RES-4's add-on (null for none); <c>ForUserId</c> is BOOK-10's "for" user on create (Admin only;
/// null books for the actor), never changed by <c>PUT</c>.
/// </summary>
public sealed record BookingDetails(
    DateTimeOffset Start,
    DateTimeOffset End,
    int? Attendees,
    string? Title,
    CateringDetails? Catering = null,
    Guid? ForUserId = null);

/// <summary>RES-4's <c>catering</c> = <c>{itemId, headcount, notes}</c> on a room booking (api-contract C8.6).</summary>
public sealed record CateringDetails(Guid ItemId, int Headcount, string? Notes);
