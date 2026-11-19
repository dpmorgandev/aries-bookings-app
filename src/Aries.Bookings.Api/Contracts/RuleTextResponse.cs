namespace Aries.Bookings.Api.Contracts;

/// <summary>A constraint in words (api-contract C8.5, CON-10), for example <c>{ "ruleId": "CON-1", "text": "Max 4 h" }</c>.</summary>
public sealed record RuleTextResponse(string RuleId, string Text);
