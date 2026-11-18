using System.Text.RegularExpressions;
using Aries.Bookings.Architecture.Tests.Support;

namespace Aries.Bookings.Architecture.Tests;

/// <summary>
/// Testing C8: reads source text only. U = MUST and SHOULD rule IDs in requirements.md; T = rule traits in
/// tests/**/*.cs and "ID · " titles in the web specs; P = tests/rule-coverage.pending.txt; E = tests/rule-coverage.exempt.txt.
/// </summary>
public sealed partial class RuleCoverageTests
{
    [GeneratedRegex(@"^\|\s*([A-Z][A-Z0-9]*-\d+)\s*\|\s*(MUST|SHOULD)\s*\|", RegexOptions.Multiline)]
    private static partial Regex MustOrShouldRow();

    [GeneratedRegex(@"^\|\s*([A-Z][A-Z0-9]*-\d+)\s*\|", RegexOptions.Multiline)]
    private static partial Regex AnyRuleRow();

    [GeneratedRegex(@"\[\s*Trait\s*\(\s*""Rule""\s*,\s*""([^""]+)""\s*\)\s*\]")]
    private static partial Regex RuleTrait();

    [GeneratedRegex(@"\b(?:test|it|describe)(?:\.\w+)?\s*\(\s*['""`]([A-Z][A-Z0-9]*-\d+) · ")]
    private static partial Regex SpecTitle();

    private static string Requirements() => File.ReadAllText(Path.Combine(Solution.Root, "requirements.md"));

    private static HashSet<string> Universe() =>
        [.. MustOrShouldRow().Matches(Requirements()).Select(match => match.Groups[1].Value)];

    private static HashSet<string> EveryRequirementId() =>
        [.. AnyRuleRow().Matches(Requirements()).Select(match => match.Groups[1].Value)];

    private static HashSet<string> Tested()
    {
        var tested = new HashSet<string>(StringComparer.Ordinal);
        foreach (var path in Solution.SourceFiles("tests", "*.cs"))
        {
            tested.UnionWith(RuleTrait().Matches(File.ReadAllText(path)).Select(match => match.Groups[1].Value));
        }

        foreach (var folder in new[] { "src/Aries.Bookings.Web", "tests/Aries.Bookings.Web.UiCheck" })
        {
            if (!Directory.Exists(Path.Combine(Solution.Root, folder)))
            {
                continue;
            }

            foreach (var path in Solution.SourceFiles(folder, "*.spec.ts"))
            {
                tested.UnionWith(SpecTitle().Matches(File.ReadAllText(path)).Select(match => match.Groups[1].Value));
            }
        }

        return tested;
    }

    private static HashSet<string> ListFile(string name)
    {
        var path = Path.Combine(Solution.Root, "tests", name);
        Assert.True(File.Exists(path), $"tests/{name} is missing (testing C8).");
        return
        [
            .. File.ReadAllLines(path)
                .Select(line => line.Split(" · ", 2)[0].Trim())
                .Where(id => id.Length > 0 && !id.StartsWith('#')),
        ];
    }

    [Fact]
    public void Every_MUST_and_SHOULD_rule_has_a_test_unless_pending_or_exempt()
    {
        var pending = ListFile("rule-coverage.pending.txt");
        var exempt = ListFile("rule-coverage.exempt.txt");
        var universe = Universe();
        Assert.NotEmpty(universe);

        var untested = universe.Except(pending).Except(exempt).Except(Tested()).Order(StringComparer.Ordinal).ToList();

        Assert.True(untested.Count == 0, $"Rules with no test: {string.Join(", ", untested)}");
    }

    [Fact]
    public void Every_tested_rule_id_exists_in_requirements()
    {
        var known = EveryRequirementId();

        var unknown = Tested().Except(known).Order(StringComparer.Ordinal).ToList();

        Assert.True(unknown.Count == 0, $"Rule IDs in tests but not in requirements.md: {string.Join(", ", unknown)}");
    }

    [Fact]
    public void No_pending_rule_already_has_a_test()
    {
        var pending = ListFile("rule-coverage.pending.txt");

        var stale = pending.Intersect(Tested()).Order(StringComparer.Ordinal).ToList();

        Assert.True(stale.Count == 0, $"Pending rules that already have tests (remove them from pending): {string.Join(", ", stale)}");
    }
}
