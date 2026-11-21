namespace Aries.Bookings.Services;

/// <summary><c>Name</c> is a part of the name, in any case (the assistant's <c>find_resources</c>, assistant C2); null for any.</summary>
public sealed record ResourceQuery(string? TypeCode, string? Location, bool IncludeRetired, int PageNumber, int PageSize, string? Name = null);
