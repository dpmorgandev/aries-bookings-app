using System.Text.RegularExpressions;
using Aries.Bookings.Architecture.Tests.Support;
using Aries.Bookings.Domain.Common;

namespace Aries.Bookings.Architecture.Tests;

/// <summary>Architecture C3: <c>RuleIds.Order</c> is every rule ID in requirements.md, in document order.</summary>
public sealed partial class RuleIdsTests
{
    [GeneratedRegex(@"^\|\s*([A-Z][A-Z0-9]*-\d+)\s*\|", RegexOptions.Multiline)]
    private static partial Regex RuleRow();

    [Fact]
    public void RuleIds_Order_is_every_requirements_rule_id_in_document_order()
    {
        var text = File.ReadAllText(Path.Combine(Solution.Root, "requirements.md"));
        var expected = RuleRow().Matches(text).Select(match => match.Groups[1].Value).Distinct(StringComparer.Ordinal).ToList();
        Assert.NotEmpty(expected);

        Assert.Equal(expected, RuleIds.Order);
    }
}
