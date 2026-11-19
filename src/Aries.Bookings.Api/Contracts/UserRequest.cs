using System.ComponentModel.DataAnnotations;

namespace Aries.Bookings.Api.Contracts;

/// <summary><c>POST /api/users</c> and <c>PUT /api/users/{id}</c> (api-contract C8.2). No password and no <c>active</c>: an unknown field is a 400.</summary>
public sealed record UserRequest([Required] string Name, [Required] string Email, [Required] UserRole? Role, bool IsDriver);
