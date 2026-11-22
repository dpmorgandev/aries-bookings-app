using System.Text.Json.Nodes;
using Aries.Bookings.Api.Contracts;
using Aries.Bookings.Api.Mappers;
using Aries.Bookings.Domain.Resources;
using Aries.Bookings.Domain.Users;
using Aries.Bookings.Services;

namespace Aries.Bookings.Api.Assistant;

/// <summary>The items a list tool gives the model (assistant C2): only the fields it needs to choose and to cite.</summary>
public static class ToolItems
{
    public static JsonObject Availability(AvailableResource available)
    {
        var resource = available.Resource;
        return ToolJson.Object(new
        {
            id = resource.Id,
            name = resource.Name,
            seats = resource.Seats,
            features = resource.Features.Select(feature => feature.ToString()).Order(StringComparer.Ordinal),
            rules = available.Rules?.Select(rule => new { ruleId = rule.RuleId, text = rule.Text }),
            smallerAlternative = available.SmallerAlternative is { } smaller ? new { id = smaller.Id, name = smaller.Name, seats = smaller.Seats } : null,
        });
    }

    public static JsonObject Booking(BookingResponse booking) => ToolJson.Object(new
    {
        id = booking.Id,
        resourceId = booking.Resource.Id,
        resource = booking.Resource.Name,
        type = booking.Resource.Type,
        startLocal = OfficeInstant.LocalText(booking.Start),
        endLocal = OfficeInstant.LocalText(booking.End),
        attendees = booking.Attendees,
        title = booking.Title,
        status = booking.Status,
    });

    public static JsonObject Resource(Resource resource) => ToolJson.Object(new
    {
        id = resource.Id,
        name = resource.Name,
        type = resource.TypeCode,
        seats = resource.Seats,
        location = resource.Location,
        features = ContractMapper.FeaturesOf(resource),
    });

    public static JsonObject User(User user) => ToolJson.Object(new
    {
        id = user.Id,
        name = user.Name,
        role = user.Role.ToString(),
        active = user.IsActive,
    });
}
