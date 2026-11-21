namespace Aries.Bookings.Domain.Constraints;

/// <summary>A constraint in plain words (CON-10, api-contract C8.5), for example <c>("CON-1", "Max 4 h")</c>.</summary>
public sealed record RuleText(string RuleId, string Text);
