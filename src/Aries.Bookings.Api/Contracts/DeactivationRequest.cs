using System.ComponentModel.DataAnnotations;

namespace Aries.Bookings.Api.Contracts;

/// <summary><c>POST /api/users/{id}/deactivation</c>: AUDIT-1 requires a reason for a deactivation.</summary>
public sealed record DeactivationRequest([Required] string Reason);
