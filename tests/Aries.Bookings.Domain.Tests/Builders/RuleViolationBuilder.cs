using Aries.Bookings.Domain.Common;

namespace Aries.Bookings.Domain.Tests.Builders;

/// <summary>A valid violation by default; a test overrides only the field under test.</summary>
public sealed class RuleViolationBuilder
{
    private string ruleId = "USER-2";
    private ViolationKind kind = ViolationKind.Forbidden;
    private string message = "Rowan Pike is a Member; this needs an Admin. Ask an Admin to do it.";
    private IReadOnlyDictionary<string, object?>? extensions;

    public RuleViolationBuilder WithRuleId(string value)
    {
        ruleId = value;
        return this;
    }

    public RuleViolationBuilder WithKind(ViolationKind value)
    {
        kind = value;
        return this;
    }

    public RuleViolationBuilder WithMessage(string value)
    {
        message = value;
        return this;
    }

    public RuleViolationBuilder WithExtensions(IReadOnlyDictionary<string, object?> value)
    {
        extensions = value;
        return this;
    }

    public RuleViolation Build() => new(ruleId, kind, message, extensions);
}
