namespace Aries.Bookings.Services;

public sealed record ResourceQuery(string? TypeCode, string? Location, bool IncludeRetired, int PageNumber, int PageSize);
