using System.ComponentModel.DataAnnotations;

namespace Aries.Bookings.Api.Contracts;

/// <summary><c>POST /api/resources/{id}/retirement</c>: AUDIT-1 requires a reason for a retirement.</summary>
public sealed record RetirementRequest([Required] string Reason);
