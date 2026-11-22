using System.Globalization;
using System.Text.Json.Nodes;
using Aries.Bookings.Api.Contracts;
using Aries.Bookings.Api.Mappers;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Users;
using Aries.Bookings.Services;

namespace Aries.Bookings.Api.Assistant;

/// <summary>
/// The read-only tools of AGENT-5 and AUDIT-3: utilisation, insights, people and activity. Each runs one use case as the
/// signed-in user, so a Member's call meets the use case's own refusal (USER-2, AUDIT-2). What they return is cited by
/// <c>ref</c> and opens the page the answer can be checked on (AGENT-4).
/// </summary>
public sealed class OversightTools(
    IUtilisationService utilisation, IUserService users, IActivityService activity)
{
    private const string ActivityRefPrefix = "A";
    private const string UtilisationRefPrefix = "U";
    private const int MaxUsers = 10;

    /// <summary>AUDIT-2: the use case gives a Member their own entries only, whatever was asked; the model must not present them as everyone's.</summary>
    private const string OwnActivityOnlyNote =
        "This search was narrowed to the person's own entries, because a Member can read only your own activity (AUDIT-2). "
        + "Say so in your answer: it covers only their own activity, not everyone's.";

    public async Task<string> GetUtilisationAsync(UtilisationArguments arguments, ToolContext context, CancellationToken ct)
    {
        var query = ToQuery(arguments);
        var result = await utilisation.GetAsync(context.Actor, query, ct);
        if (!result.IsSuccess)
        {
            return ToolOutputs.Refused(result.Violations);
        }

        var rows = result.Value.Select(UtilisationContractMapper.ToResponse).ToList();
        var items = rows.Select(row => ToolJson.Object(row)).ToList();
        var listing = ToolOutputs.Listing(items, rows.Count, () => context.Effects.NextRef(UtilisationRefPrefix));
        for (var index = 0; index < listing.Kept; index++)
        {
            context.Effects.Citations.Add(new CitationResponse(RefOf(items[index]), "UtilisationRow", rows[index].ResourceId, Label(rows[index])));
        }

        context.Effects.UiActions.Add(UiActions.Utilisation(query));
        return listing.Json;
    }

    public async Task<string> GetUtilisationInsightsAsync(UtilisationArguments arguments, ToolContext context, CancellationToken ct)
    {
        var query = ToQuery(arguments);
        var result = await utilisation.GetInsightsAsync(context.Actor, query, ct);
        if (!result.IsSuccess)
        {
            return ToolOutputs.Refused(result.Violations);
        }

        context.Effects.UiActions.Add(UiActions.Utilisation(query));
        return ToolOutputs.Insights(ToolJson.Object(UtilisationContractMapper.ToResponse(result.Value)));
    }

    public async Task<string> FindUsersAsync(FindUsersArguments arguments, ToolContext context, CancellationToken ct)
    {
        var result = await users.ListAsync(context.Actor, new UserQuery(arguments.Name, null, null, 1, MaxUsers), ct);
        if (!result.IsSuccess)
        {
            return ToolOutputs.Refused(result.Violations);
        }

        var items = result.Value.Items.Select(ToolItems.User).ToList();
        return ToolOutputs.Listing(items, result.Value.TotalCount).Json;
    }

    public async Task<string> SearchActivityAsync(SearchActivityArguments arguments, ToolContext context, CancellationToken ct)
    {
        var query = new ActivityQuery(
            arguments.UserId, arguments.EntityType, arguments.EntityId, arguments.Action, arguments.Channel, arguments.FromDate, arguments.ToDate, 1, ToolOutputs.MaxItems);
        var result = await activity.ListAsync(context.Actor, query, ct);
        if (!result.IsSuccess)
        {
            return ToolOutputs.Refused(result.Violations);
        }

        var entries = result.Value.Items;
        var items = entries.Select(Item).ToList();
        var narrowed = context.Actor.Role != Role.Admin && arguments.UserId is null;
        var listing = ToolOutputs.Listing(
            items, result.Value.TotalCount, () => context.Effects.NextRef(ActivityRefPrefix), narrowed ? OwnActivityOnlyNote : null);
        for (var index = 0; index < listing.Kept; index++)
        {
            context.Effects.Citations.Add(new CitationResponse(RefOf(items[index]), "ActivityEntry", entries[index].Id, Label(entries[index])));
        }

        context.Effects.UiActions.Add(UiActions.Activity(query));
        return listing.Json;
    }

    private static UtilisationQuery ToQuery(UtilisationArguments arguments) => new(arguments.FromDate, arguments.ToDate, arguments.Type, null);

    private static string RefOf(JsonObject item) => item["ref"]!.GetValue<string>();

    /// <summary>The entry as the model reads it: free text (reason, prompt) sits in its own fields, as data (assistant C10.3).</summary>
    private static JsonObject Item(ActivityEntryView view) => ToolJson.Object(new
    {
        id = view.Id,
        at = OfficeTime.Describe(view.Entry.OccurredAt),
        actor = view.Actor?.Name,
        action = view.Entry.Action,
        entityType = view.Entry.EntityType,
        entityId = view.Entry.EntityId,
        entity = view.EntityLabel,
        reason = view.Entry.Reason,
        channel = view.Entry.Channel.ToString(),
        prompt = view.AssistantPrompt,
    });

    /// <summary>Server-written (assistant C6): <c>Sam Patel cancelled Room 3 03/12/2026 10:00–12:00 — 'room needed for interviews'</c>.</summary>
    private static string Label(ActivityEntryView view)
    {
        var who = view.Actor?.Name ?? "The system";
        var verb = view.Entry.Action[(view.Entry.Action.IndexOf('.', StringComparison.Ordinal) + 1)..].Replace('_', ' ');
        var label = $"{who} {verb} {view.EntityLabel ?? view.Entry.EntityType}";
        return view.Entry.Reason is { Length: > 0 } reason ? $"{label} — '{reason}'" : label;
    }

    private static string Label(UtilisationRowResponse row) => row.Utilisation is { } used
        ? $"{row.ResourceName} ({row.Type}): {Number(used * 100)}% used, {Number(row.BookedHours)} of {Number(row.AvailableHours)} hours"
        : $"{row.ResourceName} ({row.Type}): not open in this period";

    private static string Number(double value) => value.ToString("0.##", CultureInfo.InvariantCulture);
}
