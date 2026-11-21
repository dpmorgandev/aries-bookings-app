using System.Text.Json.Nodes;
using Aries.Bookings.Api.Contracts;
using Aries.Bookings.Api.Mappers;
using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Services;

namespace Aries.Bookings.Api.Assistant;

/// <summary>
/// Assistant C1, C2: the tools and their dispatch, one Services call per case, run as the caller (AGENT-2). No tool
/// writes: the propose tools only preview, and the person's Confirm runs the stored command (AGENT-3).
/// </summary>
public sealed class AssistantToolbox(
    IBookingService bookings,
    IResourceService resources,
    OversightTools oversight,
    AssistantStore store,
    TimeProvider clock)
{
    private const int MaxAvailabilityResults = 10;

    public Task<string> RunAsync(ToolCall call, ToolContext context, CancellationToken ct) => call.Name switch
    {
        ToolCatalog.SearchAvailability => Run<SearchAvailabilityArguments>(call, arguments => SearchAvailabilityAsync(arguments, context, ct)),
        ToolCatalog.FindResources => Run<FindResourcesArguments>(call, arguments => FindResourcesAsync(arguments, context, ct)),
        ToolCatalog.ListMyBookings => Run<ListMyBookingsArguments>(call, arguments => ListMyBookingsAsync(arguments, context, ct)),
        ToolCatalog.ProposeBooking => Run<ProposeBookingArguments>(call, arguments => ProposeBookingAsync(arguments, context, ct)),
        ToolCatalog.ProposeBookingChange => Run<ProposeBookingChangeArguments>(call, arguments => ProposeChangeAsync(arguments, context, ct)),
        ToolCatalog.ProposeCancellation => Run<ProposeCancellationArguments>(call, arguments => ProposeCancellationAsync(arguments, context, ct)),
        ToolCatalog.GetUtilisation => Run<UtilisationArguments>(call, arguments => oversight.GetUtilisationAsync(arguments, context, ct)),
        ToolCatalog.GetUtilisationInsights => Run<UtilisationArguments>(call, arguments => oversight.GetUtilisationInsightsAsync(arguments, context, ct)),
        ToolCatalog.FindUsers => Run<FindUsersArguments>(call, arguments => oversight.FindUsersAsync(arguments, context, ct)),
        ToolCatalog.SearchActivity => Run<SearchActivityArguments>(call, arguments => oversight.SearchActivityAsync(arguments, context, ct)),
        _ => Task.FromResult(ToolOutputs.UnknownTool(call.Name)),
    };

    private static Task<string> Run<TArguments>(ToolCall call, Func<TArguments, Task<string>> run) =>
        ToolArgumentReader.TryRead<TArguments>(call.ArgumentsJson, out var arguments, out var problem)
            ? run(arguments)
            : Task.FromResult(ToolOutputs.InvalidArguments(problem));

    private async Task<string> SearchAvailabilityAsync(SearchAvailabilityArguments arguments, ToolContext context, CancellationToken ct)
    {
        var query = new AvailabilityQuery(
            arguments.Type, arguments.StartLocal.Utc, arguments.EndLocal.Utc, arguments.Attendees, arguments.Features.ToHashSet());
        var result = await bookings.SearchAvailabilityAsync(context.Actor, query, ct);
        if (!result.IsSuccess)
        {
            return ToolOutputs.Refused(result.Violations);
        }

        context.Effects.UiActions.Add(UiActions.Search(query));
        var items = result.Value.Take(MaxAvailabilityResults).Select(AvailabilityItem).ToList();
        return ToolOutputs.Listing(items, result.Value.Count).Json;
    }

    private async Task<string> FindResourcesAsync(FindResourcesArguments arguments, ToolContext context, CancellationToken ct)
    {
        var query = new ResourceQuery(arguments.Type, null, false, 1, ToolOutputs.MaxItems, arguments.Name);
        var result = await resources.ListAsync(context.Actor, query, ct);
        if (!result.IsSuccess)
        {
            return ToolOutputs.Refused(result.Violations);
        }

        var items = result.Value.Items
            .Select(resource => ToolJson.Object(new { id = resource.Id, name = resource.Name, type = resource.TypeCode, seats = resource.Seats, location = resource.Location }))
            .ToList();
        return ToolOutputs.Listing(items, result.Value.TotalCount).Json;
    }

    private async Task<string> ListMyBookingsAsync(ListMyBookingsArguments arguments, ToolContext context, CancellationToken ct)
    {
        IReadOnlySet<BookingStatus>? statuses = arguments.IncludeCancelled ? null : new HashSet<BookingStatus> { BookingStatus.Confirmed, BookingStatus.Pending };
        var query = new BookingQuery(
            null, context.Actor.UserId, null, statuses, null, arguments.FromDate, arguments.ToDate, false, 1, ToolOutputs.MaxItems);
        var result = await bookings.ListAsync(context.Actor, query, ct);
        if (!result.IsSuccess)
        {
            return ToolOutputs.Refused(result.Violations);
        }

        var items = result.Value.Items.Select(view => BookingItem(BookingContractMapper.ToResponse(view))).ToList();
        return ToolOutputs.Listing(items, result.Value.TotalCount).Json;
    }

    private async Task<string> ProposeBookingAsync(ProposeBookingArguments arguments, ToolContext context, CancellationToken ct)
    {
        var catering = arguments.Catering is { } asked ? new CateringDetails(asked.ItemId, asked.Headcount, asked.Notes) : null;
        var details = new BookingDetails(arguments.StartLocal.Utc, arguments.EndLocal.Utc, arguments.Attendees, arguments.Title, catering);
        var previewed = await bookings.PreviewCreateAsync(context.Actor, arguments.ResourceId, details, ct);
        return previewed.IsSuccess
            ? Propose(new CreateBookingAction(arguments.ResourceId, details), previewed.Value, context)
            : ToolOutputs.Refused(previewed.Violations);
    }

    private async Task<string> ProposeChangeAsync(ProposeBookingChangeArguments arguments, ToolContext context, CancellationToken ct)
    {
        var details = new BookingDetails(arguments.StartLocal.Utc, arguments.EndLocal.Utc, arguments.Attendees, arguments.Title);
        var previewed = await bookings.PreviewChangeAsync(context.Actor, arguments.BookingId, details, ct);
        if (previewed.IsSuccess && previewed.Value.Catering is { Order.Status: CateringOrderStatus.Cancelled } dropped)
        {
            // The tool has no catering argument, and a change without one cancels the booking's order: keep the order instead.
            details = details with { Catering = new CateringDetails(dropped.Order.CateringItemId, dropped.Order.Headcount, dropped.Order.Notes) };
            previewed = await bookings.PreviewChangeAsync(context.Actor, arguments.BookingId, details, ct);
        }

        return previewed.IsSuccess
            ? Propose(new ChangeBookingAction(arguments.BookingId, details), previewed.Value, context)
            : ToolOutputs.Refused(previewed.Violations);
    }

    private async Task<string> ProposeCancellationAsync(ProposeCancellationArguments arguments, ToolContext context, CancellationToken ct)
    {
        var previewed = await bookings.PreviewCancelAsync(context.Actor, arguments.BookingId, arguments.Reason, ct);
        return previewed.IsSuccess
            ? Propose(new CancelBookingAction(arguments.BookingId, arguments.Reason), previewed.Value, context)
            : ToolOutputs.Refused(previewed.Violations);
    }

    /// <summary>
    /// Assistant C5.1, C5.3: stores the proposal with its server-written summary, and shows it in the turn: a new booking
    /// outlines its slot, a change or cancellation opens the booking's card (C7).
    /// </summary>
    private string Propose(ProposedAction command, BookingView view, ToolContext context)
    {
        var now = clock.GetUtcNow();
        var booking = view.Booking;
        var proposal = new Proposal
        {
            Id = Guid.CreateVersion7(now),
            ConversationId = context.ConversationId,
            OwnerUserId = context.Actor.UserId,
            Command = command,
            Summary = ProposalSummary.For(command.Kind, view),
            OriginMessageId = context.Actor.AssistantMessageId!.Value,
            ResourceId = view.Resource.Id,
            Start = booking.Start,
            End = booking.End,
            Attendees = booking.Attendees,
            BookingId = command is CreateBookingAction ? null : booking.Id,
            CreatedAt = now,
            ExpiresAt = now + AssistantStore.ProposalLife,
        };
        store.Add(proposal);
        context.Effects.Proposals.Add(AssistantContractMapper.ToResponse(proposal));
        context.Effects.UiActions.Add(command is CreateBookingAction ? UiActions.HighlightSlot(proposal) : UiActions.OpenBooking(booking.Id));
        return ToolOutputs.Proposed(proposal.Id, proposal.Summary);
    }

    private static JsonObject AvailabilityItem(AvailableResource available)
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

    private static JsonObject BookingItem(BookingResponse booking) => ToolJson.Object(new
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
}
