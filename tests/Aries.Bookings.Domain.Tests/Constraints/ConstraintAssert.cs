using Aries.Bookings.Domain.Common;

namespace Aries.Bookings.Domain.Tests.Constraints;

/// <summary>What a constraint check returned: nothing, or exactly these rules as 422 business-rule violations.</summary>
public static class ConstraintAssert
{
    /// <summary>Exactly one violation, of <paramref name="ruleId"/>, a business rule with a message that says how to fix it.</summary>
    public static RuleViolation Only(IReadOnlyList<RuleViolation> violations, string ruleId)
    {
        var violation = Assert.Single(violations);
        Assert.Equal(ruleId, violation.RuleId);
        Assert.Equal(ViolationKind.BusinessRule, violation.Kind);
        Assert.False(string.IsNullOrWhiteSpace(violation.Message));
        return violation;
    }

    /// <summary>These rules, in this (rule-ID) order, each a business rule (BOOK-3: every violation, not the first).</summary>
    public static void Exactly(IReadOnlyList<RuleViolation> violations, params string[] ruleIds)
    {
        Assert.Equal(ruleIds, violations.Select(violation => violation.RuleId));
        Assert.All(violations, violation => Assert.Equal(ViolationKind.BusinessRule, violation.Kind));
    }
}
