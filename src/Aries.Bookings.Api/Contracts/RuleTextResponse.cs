using System.Text.Json.Serialization;

namespace Aries.Bookings.Api.Contracts;

/// <summary>
/// A constraint in words (api-contract C8.5, CON-10), for example <c>{ "ruleId": "CON-1", "text": "Max 4 h" }</c>. On the
/// type rules read with a slot the CON-4 item is a <see cref="WindowRuleTextResponse"/>.
/// </summary>
[JsonDerivedType(typeof(WindowRuleTextResponse))]
public record RuleTextResponse(string RuleId, string Text);
