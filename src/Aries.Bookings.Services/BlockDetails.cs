namespace Aries.Bookings.Services;

/// <summary><c>POST /api/resources/{id}/blocks</c> <c>{start, end, reason, cancelClashes}</c> (api-contract C8.3, RES-5).</summary>
public sealed record BlockDetails(DateTimeOffset Start, DateTimeOffset End, string Reason, bool CancelClashes);
