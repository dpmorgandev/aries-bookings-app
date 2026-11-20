using System.ComponentModel.DataAnnotations;

namespace Aries.Bookings.Api.Contracts;

/// <summary><c>POST /api/bookings/{id}/rejection</c> (api-contract C8.6, CON-9): AUDIT-1 asks the admin's reason, so it is required.</summary>
public sealed record RejectionRequest([Required] string Reason);
