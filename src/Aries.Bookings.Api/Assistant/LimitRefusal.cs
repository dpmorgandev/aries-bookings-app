using Microsoft.AspNetCore.Mvc;

namespace Aries.Bookings.Api.Assistant;

/// <summary>A message the assistant's limits refuse (assistant C9): the problem to answer, and the <c>Retry-After</c> seconds when waiting helps.</summary>
public sealed record LimitRefusal(ProblemDetails Problem, int? RetryAfterSeconds);
