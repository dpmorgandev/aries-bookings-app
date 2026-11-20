using Aries.Bookings.Domain.Constraints;

namespace Aries.Bookings.Services;

/// <summary>A type's default rules in words (CON-10) and, for an asked slot, CON-4's verdict on it (null when the type has no window; api-contract C8.5).</summary>
public sealed record TypeRules(IReadOnlyList<RuleText> Rules, WindowVerdict? Window);
