using System.Diagnostics;
using Aries.Bookings.Api.Mappers;
using Aries.Bookings.Domain.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Aries.Bookings.Api.Errors;

/// <summary>The one place a rule ID gets its title and type, and a kind its status (api-contract C2.2).</summary>
internal static class ProblemCatalog
{
    public const string MediaType = "application/problem+json";

    private const string AlternativesKey = "alternatives";

    public const string UnauthenticatedType = "/problems/unauthenticated";
    public const string RateLimitedType = "/problems/rate-limited";
    public const string ConcurrencyType = "/problems/concurrency";
    public const string IdempotencyKeyReusedType = "/problems/idempotency-key-reused";
    public const string IdempotencyKeyInProgressType = "/problems/idempotency-key-in-progress";
    public const string AssistantUnavailableType = "/problems/assistant-unavailable";
    public const string AssistantTurnLimitType = "/problems/assistant-turn-limit";
    public const string AssistantDailyCapType = "/problems/assistant-daily-cap";

    private static readonly Dictionary<string, string> RuleTitles = new(StringComparer.Ordinal)
    {
        [RuleIds.Book1] = "Resource already booked",
        [RuleIds.Con1] = "Booking too long",
        [RuleIds.Con2] = "Too little notice",
        [RuleIds.Con3] = "Too far ahead",
        [RuleIds.Con4] = "Outside booking hours",
        [RuleIds.Con5] = "Too many people",
        [RuleIds.Con6] = "Drivers only",
        [RuleIds.Con8] = "Booking limit reached",
    };

    /// <summary>C2.8: these titles belong to the 409 only, so the same rule's 404 or 422 keeps its kind's title.</summary>
    private static readonly Dictionary<string, string> ConflictTitles = new(StringComparer.Ordinal)
    {
        [RuleIds.User1] = "Email already used",
        [RuleIds.Res1] = "Name already used",
        [RuleIds.Book4] = "Booking already cancelled",
    };

    public static int StatusFor(ViolationKind kind) => kind switch
    {
        ViolationKind.NotFound => StatusCodes.Status404NotFound,
        ViolationKind.Forbidden => StatusCodes.Status403Forbidden,
        ViolationKind.Conflict => StatusCodes.Status409Conflict,
        ViolationKind.BusinessRule => StatusCodes.Status422UnprocessableEntity,
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Every violation kind has a status."),
    };

    public static string TypeFor(string ruleId) => "/problems/" + ruleId.ToLowerInvariant();

    public static string TitleFor(RuleViolation violation)
    {
        if (violation.RuleId == RuleIds.Book1 && violation.Extensions?.ContainsKey("clashingBookings") == true)
        {
            return "Bookings clash with the block";
        }

        if (violation.Title is { } own)
        {
            return own;
        }

        if (RuleTitles.TryGetValue(violation.RuleId, out var title))
        {
            return title;
        }

        if (violation.Kind == ViolationKind.Conflict && ConflictTitles.TryGetValue(violation.RuleId, out var conflictTitle))
        {
            return conflictTitle;
        }

        return violation.Kind switch
        {
            ViolationKind.NotFound => "Not found",
            ViolationKind.Forbidden => "Not allowed",
            ViolationKind.Conflict => "Conflict",
            _ => "Rule not met",
        };
    }

    /// <summary>Status from the first violation's kind; a 422 lists every violation, a single violation's extensions go on the body.</summary>
    public static ProblemDetails FromViolations(IReadOnlyList<RuleViolation> violations)
    {
        var first = violations[0];
        var problem = new ProblemDetails
        {
            Type = TypeFor(first.RuleId),
            Title = TitleFor(first),
            Status = StatusFor(first.Kind),
            Detail = violations.Count == 1 ? first.Message : $"{violations.Count} rules failed.",
        };
        problem.Extensions["ruleId"] = first.RuleId;
        if (first.Kind == ViolationKind.BusinessRule)
        {
            problem.Extensions["violations"] = violations.Select(violation => new { ruleId = violation.RuleId, detail = violation.Message }).ToList();
        }

        foreach (var (name, value) in ExtensionsOnTheBody(violations))
        {
            problem.Extensions[name] = BookingContractMapper.ToWire(value);
        }

        return problem;
    }

    /// <summary>
    /// A single violation's extensions sit on the body (C2.4). Several violations share one list of BOOK-9 alternatives
    /// (C2.5), so that is the one extension a 422 listing them carries.
    /// </summary>
    private static IEnumerable<KeyValuePair<string, object?>> ExtensionsOnTheBody(IReadOnlyList<RuleViolation> violations)
    {
        IEnumerable<KeyValuePair<string, object?>> extensions = violations[0].Extensions is { } own ? own : [];
        return violations.Count == 1 ? extensions : extensions.Where(extension => extension.Key == AlternativesKey);
    }

    public static ProblemDetails Unauthenticated(string detail) => RuleProblem(
        StatusCodes.Status401Unauthorized, UnauthenticatedType, "Not signed in", detail);

    public static ProblemDetails RoleNotAllowed() => RuleProblem(
        StatusCodes.Status403Forbidden,
        TypeFor(RuleIds.User2),
        "Not allowed",
        "Your role can't use this route. Sign in as an Admin to continue.");

    public static ProblemDetails RateLimited(string detail) => new()
    {
        Type = RateLimitedType,
        Title = "Too many requests",
        Status = StatusCodes.Status429TooManyRequests,
        Detail = detail,
    };

    /// <summary>Assistant C8.2, C8.3: no key, or OpenAI failed; carries <c>ruleId</c> AGENT-6.</summary>
    public static ProblemDetails AssistantUnavailable(string detail)
    {
        var problem = new ProblemDetails
        {
            Type = AssistantUnavailableType,
            Title = "Assistant unavailable",
            Status = StatusCodes.Status503ServiceUnavailable,
            Detail = detail,
        };
        problem.Extensions["ruleId"] = RuleIds.Agent6;
        return problem;
    }

    /// <summary>Assistant C9: 20 user turns in one conversation. Spend protection, not a rule: no <c>ruleId</c>.</summary>
    public static ProblemDetails AssistantTurnLimit(string detail) => new()
    {
        Type = AssistantTurnLimitType,
        Title = "Conversation limit reached",
        Status = StatusCodes.Status409Conflict,
        Detail = detail,
    };

    /// <summary>Assistant C9: a daily cap of messages, per user or for everyone. Spend protection, not a rule: no <c>ruleId</c>.</summary>
    public static ProblemDetails AssistantDailyCap(string detail) => new()
    {
        Type = AssistantDailyCapType,
        Title = "Daily assistant limit reached",
        Status = StatusCodes.Status429TooManyRequests,
        Detail = detail,
    };

    /// <summary>Api-contract C11.5: carries <c>ruleId</c> API-5.</summary>
    public static ProblemDetails IdempotencyKeyReused()
    {
        var problem = new ProblemDetails
        {
            Type = IdempotencyKeyReusedType,
            Title = "Idempotency key reused",
            Status = StatusCodes.Status422UnprocessableEntity,
            Detail = "This Idempotency-Key was already used for a different request. Send a new key.",
        };
        problem.Extensions["ruleId"] = RuleIds.Api5;
        return problem;
    }

    /// <summary>Api-contract C11.6, sent with <c>Retry-After: 2</c>.</summary>
    public static ProblemDetails IdempotencyKeyInProgress() => new()
    {
        Type = IdempotencyKeyInProgressType,
        Title = "Idempotency key in progress",
        Status = StatusCodes.Status409Conflict,
        Detail = "A request with this Idempotency-Key is still running. Wait 2 seconds and send the same request again.",
    };

    public static ProblemDetails Concurrency() => new()
    {
        Type = ConcurrencyType,
        Title = "Changed meanwhile",
        Status = StatusCodes.Status409Conflict,
        Detail = "This record changed while you were working on it. Reload it and try again.",
    };

    /// <summary>Every problem carries <c>traceId</c> and <c>instance</c> (the request path); api-contract C2.1.</summary>
    public static void Stamp(HttpContext http, ProblemDetails problem)
    {
        problem.Instance = http.Request.Path;
        problem.Extensions["traceId"] = Activity.Current?.Id ?? http.TraceIdentifier;
    }

    private static ProblemDetails RuleProblem(int status, string type, string title, string detail)
    {
        var problem = new ProblemDetails { Type = type, Title = title, Status = status, Detail = detail };
        problem.Extensions["ruleId"] = RuleIds.User2;
        return problem;
    }
}
