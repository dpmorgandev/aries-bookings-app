namespace Aries.Bookings.Api.Contracts;

/// <summary>CON-6 on the wire (data-model C3): the roles that may book and/or the flag the <b>for</b> user must carry.</summary>
public sealed record WhoMayBookBody(IReadOnlyList<UserRole>? AllowedRoles, string? RequiredFlag);
