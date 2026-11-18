using Microsoft.AspNetCore.Mvc;

namespace Aries.Bookings.Api.Filters;

/// <summary>API-5: marks a create action whose <c>Idempotency-Key</c> header makes a retry return the first result (architecture C16).</summary>
[AttributeUsage(AttributeTargets.Method)]
public sealed class IdempotentAttribute() : TypeFilterAttribute(typeof(IdempotencyFilter));
