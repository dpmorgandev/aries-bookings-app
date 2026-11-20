namespace Aries.Bookings.Api.Contracts;

/// <summary>One rule a booking breaks, as a preview lists it (api-contract C8.5): <c>{ruleId, detail}</c>.</summary>
public sealed record ViolationResponse(string RuleId, string Detail);
