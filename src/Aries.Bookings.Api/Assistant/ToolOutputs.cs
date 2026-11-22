using System.Text.Json.Nodes;
using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Domain.Common;

namespace Aries.Bookings.Api.Assistant;

/// <summary>A list tool's output, and how many of the items it kept after the size limit.</summary>
public sealed record ToolListing(string Json, int Kept);

/// <summary>What a tool answers the model (assistant C2, C9): <c>{ok: true, …}</c>, or <c>{ok: false, …}</c> naming the rule or the argument at fault.</summary>
public static class ToolOutputs
{
    /// <summary>Assistant C9: a tool result is at most 20 items and 8 KB of JSON.</summary>
    public const int MaxItems = 20;

    private const int MaxJsonChars = 8 * 1024;

    /// <summary>The characters a citation's <c>"ref":"A20",</c> adds to an item.</summary>
    private const int RefChars = 12;

    public static string InvalidArguments(string detail) =>
        Write(new JsonObject { ["ok"] = false, ["error"] = "invalid_arguments", ["detail"] = detail });

    public static string UnknownTool(string name) =>
        Write(new JsonObject { ["ok"] = false, ["error"] = "unknown_tool", ["detail"] = $"There is no tool called {name}." });

    public static string Proposed(Guid proposalId, string summary) =>
        Write(new JsonObject { ["ok"] = true, ["proposalId"] = proposalId, ["summary"] = summary });

    /// <summary>
    /// A use case's refusal (AGENT-2, C2.1): each violation's rule ID and the detail text the REST route gives, and any
    /// BOOK-9 alternatives with their times in office time as well.
    /// </summary>
    public static string Refused(IReadOnlyList<RuleViolation> violations) => Write(new JsonObject
    {
        ["ok"] = false,
        ["violations"] = new JsonArray([.. violations.Select(violation => (JsonNode)new JsonObject { ["ruleId"] = violation.RuleId, ["detail"] = violation.Message })]),
        ["alternatives"] = new JsonArray([.. AlternativesOf(violations).Select(AlternativeNode)]),
    });

    /// <summary>
    /// <c>{ok: true, items, truncated}</c>: at most 20 items and 8 KB, cut from the end. With <paramref name="nextRef"/>
    /// each kept item gets a <c>ref</c> first, from <paramref name="nextRef"/> given the item's index. A <paramref name="note"/> tells the
    /// model something about how the list was made.
    /// </summary>
    public static ToolListing Listing(IReadOnlyList<JsonObject> items, int total, Func<int, string>? nextRef = null, string? note = null)
    {
        var kept = Math.Min(items.Count, MaxItems);
        var sizes = items.Select(item => item.ToJsonString().Length + (nextRef is null ? 0 : RefChars)).ToList();
        while (kept > 0 && sizes.Take(kept).Sum() > MaxJsonChars)
        {
            kept--;
        }

        var shown = items.Take(kept).ToList();
        if (nextRef is not null)
        {
            for (var index = 0; index < shown.Count; index++)
            {
                shown[index].Insert(0, "ref", nextRef(index));
            }
        }

        var output = new JsonObject { ["ok"] = true, ["items"] = new JsonArray([.. shown]), ["truncated"] = total > kept };
        if (note is not null)
        {
            output["note"] = note;
        }

        return new ToolListing(Write(output), kept);
    }

    /// <summary>
    /// UTIL-3's insights as the REST route gives them, with <c>ok: true</c>; over 8 KB the quietest peak hours are dropped
    /// first and <c>truncated</c> says so (C9).
    /// </summary>
    public static string Insights(JsonObject insights)
    {
        var output = new JsonObject { ["ok"] = true };
        foreach (var (name, value) in insights)
        {
            output[name] = value!.DeepClone();
        }

        output["truncated"] = false;
        var peakHours = output["peakHours"]!.AsArray();
        while (peakHours.Count > 0 && output.ToJsonString().Length > MaxJsonChars)
        {
            peakHours.RemoveAt(QuietestIndex(peakHours));
            output["truncated"] = true;
        }

        return Write(output);
    }

    private static int QuietestIndex(JsonArray peakHours)
    {
        var hours = peakHours.Select(hour => hour!["bookedHours"]!.GetValue<double>()).ToList();
        return hours.IndexOf(hours.Min());
    }

    private static IEnumerable<Alternative> AlternativesOf(IReadOnlyList<RuleViolation> violations) =>
        violations.Select(violation => violation.Extensions?.GetValueOrDefault("alternatives")).OfType<IEnumerable<Alternative>>().FirstOrDefault() ?? [];

    private static JsonNode AlternativeNode(Alternative alternative)
    {
        var node = ToolJson.Object(alternative);
        node["startLocal"] = OfficeInstant.LocalText(alternative.Start);
        node["endLocal"] = OfficeInstant.LocalText(alternative.End);
        return node;
    }

    private static string Write(JsonObject output) => output.ToJsonString();
}
