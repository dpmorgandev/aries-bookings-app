namespace Aries.Bookings.Services;

/// <summary>A BOOK-1 409's <c>conflict</c> (api-contract C2): the clashing row's own slot, a block's included.</summary>
public sealed record ConflictSlot(DateTimeOffset Start, DateTimeOffset End);
