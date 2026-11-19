using System.ComponentModel.DataAnnotations;

namespace Aries.Bookings.Api.Contracts;

/// <summary><c>POST /api/resources/{id}/blocks</c> (api-contract C8.3, RES-5); <c>cancelClashes</c> defaults to false.</summary>
public sealed record CreateBlockRequest(
    [Required] DateTimeOffset? Start,
    [Required] DateTimeOffset? End,
    [Required] string Reason,
    bool CancelClashes = false);
