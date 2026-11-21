using Aries.Bookings.Api.Contracts;
using Aries.Bookings.Domain.Audit;
using Aries.Bookings.Services;

namespace Aries.Bookings.Api.Mappers;

/// <summary>The activity read: domain ↔ contract (api-contract C8.8, C9).</summary>
internal static class ActivityContractMapper
{
    public static ActivityQuery ToQuery(
        Guid? userId, string? entityType, Guid? entityId, string? action, string? channel, DateOnly? from, DateOnly? to, int page, int pageSize) =>
        new(userId, entityType, entityId, action, channel is null ? null : Enum.Parse<Channel>(channel), from, to, page, pageSize);

    public static PageResponse<ActivityEntryResponse> ToResponse(Page<ActivityEntryView> page) =>
        new([.. page.Items.Select(ToResponse)], page.PageNumber, page.PageSize, page.TotalCount);

    private static ActivityEntryResponse ToResponse(ActivityEntryView view) => new(
        view.Id,
        view.Entry.OccurredAt,
        BookingContractMapper.ToPerson(view.Actor),
        BookingContractMapper.ToPerson(view.OnBehalfOf),
        view.Entry.Action,
        view.Entry.EntityType,
        view.Entry.EntityId,
        view.EntityLabel,
        [.. view.Entry.Changes.Select(change => new ActivityChangeResponse(change.Field, change.Before, change.After))],
        view.Entry.Reason,
        view.Entry.Channel.ToString(),
        view.AssistantPrompt);
}
