using Aries.Bookings.Api.Errors;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aries.Bookings.Api.Tests.Support;

/// <summary>
/// A test-only controller, added to the app only by <see cref="ProbeApiFactory"/>. F2 has no Admin-only route and
/// no route that returns each violation kind, so this drives the real pipeline (auth handler, ToProblem,
/// ProblemCatalog, exception handler, JSON options) with fixed inputs.
/// </summary>
[ApiController]
[Route("api/test-probe")]
public sealed class ProbeController : ControllerBase
{
    public const string SecretInException = "sk-probe12345678";
    public const string ExceptionText = "Probe failure with database password text";

    [HttpGet("admin-only")]
    [Authorize(Roles = "Admin")]
    public IActionResult AdminOnly() => Ok(new { reached = "admin-only" });

    [HttpGet("violations/not-found")]
    [AllowAnonymous]
    public IActionResult NotFoundViolation() => this.ToProblem(
        [new RuleViolation("USER-2", ViolationKind.NotFound, "No user 0193b2c0 exists. Check the id and try again.")]);

    [HttpGet("violations/forbidden")]
    [AllowAnonymous]
    public IActionResult ForbiddenViolation() => this.ToProblem(
        [new RuleViolation("USER-2", ViolationKind.Forbidden, "Members can't do this. Ask an Admin.")]);

    [HttpGet("violations/conflict")]
    [AllowAnonymous]
    public IActionResult ConflictViolation() => this.ToProblem(
    [
        new RuleViolation(
            "BOOK-1",
            ViolationKind.Conflict,
            "Larch is booked 10:00-11:00 on Tue 24 Nov. Pick another time or another room.",
            new Dictionary<string, object?>
            {
                ["conflict"] = new Dictionary<string, object?> { ["start"] = "2026-11-24T10:00:00Z", ["end"] = "2026-11-24T11:00:00Z" },
            }),
    ]);

    [HttpGet("violations/one-business-rule")]
    [AllowAnonymous]
    public IActionResult OneBusinessRuleViolation() => this.ToProblem(
        [new RuleViolation("CON-1", ViolationKind.BusinessRule, "5 h asked; Larch allows at most 4 h. Shorten the booking.")]);

    [HttpGet("violations/two-business-rules")]
    [AllowAnonymous]
    public IActionResult TwoBusinessRuleViolations() => this.ToProblem(
    [
        new RuleViolation("CON-1", ViolationKind.BusinessRule, "5 h asked; Larch allows at most 4 h. Shorten the booking."),
        new RuleViolation("CON-4", ViolationKind.BusinessRule, "Larch opens Mon-Fri 08:00-19:00; 18:00-23:00 ends outside it."),
    ]);

    [HttpGet("exceptions/unexpected")]
    [AllowAnonymous]
    public IActionResult Unexpected() => throw new InvalidOperationException($"{ExceptionText} {SecretInException}");

    [HttpGet("exceptions/concurrency")]
    [AllowAnonymous]
    public IActionResult Concurrency() => throw new PersistenceConflictException(ConflictReason.Concurrency);
}
