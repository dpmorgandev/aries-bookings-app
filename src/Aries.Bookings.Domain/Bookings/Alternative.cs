namespace Aries.Bookings.Domain.Bookings;

/// <summary>One BOOK-9 offer, shaped as api-contract C2.5's <c>alternatives[]</c> item.</summary>
public sealed record Alternative(
    AlternativeKind Kind,
    Guid ResourceId,
    string ResourceName,
    DateTimeOffset Start,
    DateTimeOffset End,
    int? Seats);
