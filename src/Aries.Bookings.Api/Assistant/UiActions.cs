using System.Globalization;
using Aries.Bookings.Api.Contracts;
using Aries.Bookings.Services;

namespace Aries.Bookings.Api.Assistant;

/// <summary>Assistant C7: the UI actions, made by the server from what a tool did, with their routes from <see cref="UiRoutes"/>.</summary>
public static class UiActions
{
    private const string DateFormat = "yyyy-MM-dd";

    public static UiActionResponse Search(AvailabilityQuery query) => new NavigateActionResponse(
        UiRoutes.Search,
        new Dictionary<string, object?>
        {
            ["type"] = query.TypeCode,
            ["start"] = query.Start,
            ["end"] = query.End,
            ["attendees"] = query.Attendees,
            ["features"] = query.Features.Select(feature => feature.ToString()).Order(StringComparer.Ordinal).ToList(),
        });

    public static UiActionResponse HighlightSlot(Proposal proposal) =>
        new HighlightSlotActionResponse(proposal.ResourceId, proposal.Start, proposal.End, proposal.Id);

    public static UiActionResponse OpenBooking(Guid bookingId) => new OpenBookingActionResponse(bookingId);

    /// <summary>The activity page with the filters the tool used, and only those that were set (AUDIT-3).</summary>
    public static UiActionResponse Activity(ActivityQuery query)
    {
        var filters = new Dictionary<string, object?>
        {
            ["userId"] = query.UserId,
            ["entityType"] = query.EntityType,
            ["entityId"] = query.EntityId,
            ["action"] = query.Action,
            ["channel"] = query.Channel?.ToString(),
            ["from"] = query.From?.ToString(DateFormat, CultureInfo.InvariantCulture),
            ["to"] = query.To?.ToString(DateFormat, CultureInfo.InvariantCulture),
        };
        return new NavigateActionResponse(UiRoutes.Activity, filters.Where(filter => filter.Value is not null).ToDictionary());
    }

    public static UiActionResponse Utilisation(UtilisationQuery query) => new NavigateActionResponse(
        UiRoutes.Utilisation,
        new Dictionary<string, object?>
        {
            ["from"] = query.From.ToString(DateFormat, CultureInfo.InvariantCulture),
            ["to"] = query.To.ToString(DateFormat, CultureInfo.InvariantCulture),
            ["type"] = query.TypeCode,
        });
}
