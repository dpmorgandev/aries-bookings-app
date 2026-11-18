using System.Reflection;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Tests.Builders;

namespace Aries.Bookings.Domain.Tests.Common;

/// <summary>Architecture C3: Result, RuleViolation and RuleIds, ported from uInsure. Plumbing (no rule trait).</summary>
public sealed class ResultTests
{
    [Fact]
    public void Success_is_success_and_carries_its_value()
    {
        var result = Result<string>.Success("Larch room");

        Assert.True(result.IsSuccess);
        Assert.Equal("Larch room", result.Value);
    }

    [Fact]
    public void Success_has_no_violations()
    {
        var result = Result<int>.Success(41);

        Assert.Empty(result.Violations);
    }

    [Fact]
    public void Failure_with_one_violation_is_not_success()
    {
        var violation = new RuleViolationBuilder().Build();

        var result = Result<int>.Failure(violation);

        Assert.False(result.IsSuccess);
        Assert.Equal([violation], result.Violations);
    }

    [Fact]
    public void Failure_keeps_every_violation_it_is_given()
    {
        var order = RuleIds.Order;
        var first = new RuleViolationBuilder().WithRuleId(order[0]).WithKind(ViolationKind.BusinessRule).Build();
        var middle = new RuleViolationBuilder().WithRuleId(order[order.Count / 2]).WithKind(ViolationKind.BusinessRule).Build();
        var last = new RuleViolationBuilder().WithRuleId(order[^1]).WithKind(ViolationKind.BusinessRule).Build();

        var result = Result<int>.Failure(first, middle, last);

        Assert.Equal(3, result.Violations.Count);
    }

    [Fact]
    public void Failure_sorts_violations_by_RuleIds_Order()
    {
        var order = RuleIds.Order;
        var first = new RuleViolationBuilder().WithRuleId(order[0]).WithKind(ViolationKind.BusinessRule).Build();
        var middle = new RuleViolationBuilder().WithRuleId(order[order.Count / 2]).WithKind(ViolationKind.BusinessRule).Build();
        var last = new RuleViolationBuilder().WithRuleId(order[^1]).WithKind(ViolationKind.BusinessRule).Build();

        var result = Result<int>.Failure(last, first, middle);

        Assert.Equal([first, middle, last], result.Violations);
    }

    [Fact]
    public void Failure_with_no_violations_throws_ArgumentException()
    {
        Assert.Throws<ArgumentException>(() => Result<int>.Failure());
    }

    [Fact]
    public void Value_of_a_failure_throws_InvalidOperationException()
    {
        var violation = new RuleViolationBuilder().Build();

        Assert.Throws<InvalidOperationException>(() => Result<int>.Failure(violation).Value);
    }

    [Fact]
    public void Violation_keeps_its_extensions_for_the_problem_body()
    {
        var extensions = new Dictionary<string, object?> { ["conflictingSlot"] = "10:00-11:00" };
        var violation = new RuleViolationBuilder().WithKind(ViolationKind.Conflict).WithExtensions(extensions).Build();

        var result = Result<int>.Failure(violation);

        Assert.Equal("10:00-11:00", result.Violations[0].Extensions!["conflictingSlot"]);
    }

    [Fact]
    public void RuleIds_Order_lists_every_RuleIds_constant_once()
    {
        var constants = typeof(RuleIds)
            .GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(field => field.IsLiteral && field.FieldType == typeof(string))
            .Select(field => (string)field.GetRawConstantValue()!)
            .Order(StringComparer.Ordinal)
            .ToList();
        Assert.NotEmpty(constants);

        var order = RuleIds.Order;

        Assert.Equal(order.Count, order.Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(constants, order.Order(StringComparer.Ordinal).ToList());
    }
}
