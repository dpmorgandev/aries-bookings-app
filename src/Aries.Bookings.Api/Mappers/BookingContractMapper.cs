using Aries.Bookings.Api.Contracts;
using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Domain.Resources;
using Aries.Bookings.Services;

namespace Aries.Bookings.Api.Mappers;

/// <summary>Bookings, blocks and availability: domain ↔ contract (api-contract C8.3, C8.4, C8.6, C9).</summary>
internal static class BookingContractMapper
{
    public const string ActiveStatus = "Active";
    public const string PendingStatus = "Pending";
    public const string CancelledStatus = "Cancelled";

    public const string SortByStart = "start";
    public const string SortByNewest = "-start";

    public static BookingResponse ToResponse(BookingView view)
    {
        var booking = view.Booking;
        return new BookingResponse(
            booking.Id,
            booking.Kind.ToString(),
            StatusOf(booking.Status),
            ToSummary(view.Resource),
            booking.Start,
            booking.End,
            booking.Attendees,
            booking.Title,
            null,
            ToPerson(view.BookedFor),
            ToPerson(view.BookedBy)!,
            booking.CancelledAt,
            ToPerson(view.CancelledBy),
            booking.CancellationReason,
            booking.CreatedAt);
    }

    public static PageResponse<BookingResponse> ToResponse(Page<BookingView> page) =>
        new([.. page.Items.Select(ToResponse)], page.PageNumber, page.PageSize, page.TotalCount);

    public static BlockResponse ToResponse(BlockCreation creation) =>
        new(ToResponse(creation.Block), [.. creation.ClashingBookings.Select(ToResponse)]);

    public static AvailabilityResultResponse ToResponse(AvailableResource available) => new(
        ContractMapper.ToResponse(available.Resource),
        [],
        available.SmallerAlternative is { } smaller ? ToSummary(smaller) : null);

    public static ResourceSummaryResponse ToSummary(Resource resource) =>
        new(resource.Id, resource.Name, resource.TypeCode, resource.Seats, resource.Plate);

    public static BookingDetails ToDetails(CreateBookingRequest request) =>
        new(request.Start!.Value, request.End!.Value, request.Attendees, request.Title);

    public static BookingDetails ToDetails(ChangeBookingRequest request) =>
        new(request.Start!.Value, request.End!.Value, request.Attendees, request.Title);

    public static BlockDetails ToDetails(CreateBlockRequest request) =>
        new(request.Start!.Value, request.End!.Value, request.Reason, request.CancelClashes);

    public static BookingQuery ToQuery(
        Guid? resourceId, Guid? userId, string? type, string? status, string? kind, DateOnly? from, DateOnly? to, string? sort, int page, int pageSize) =>
        new(
            resourceId,
            userId,
            type,
            status is null ? null : StatusFilter(status),
            kind is null ? null : Enum.Parse<BookingKind>(kind),
            from,
            to,
            sort == SortByNewest,
            page,
            pageSize);

    public static AvailabilityQuery ToQuery(string type, DateTimeOffset start, DateTimeOffset end, int? attendees, IReadOnlySet<RoomFeature> features) =>
        new(type, start, end, attendees, features);

    /// <summary>The comma-separated <c>features</c> of C8.4 (<c>Screen,Whiteboard</c>); false when a name is not a feature.</summary>
    public static bool TryParseFeatures(string? text, out HashSet<RoomFeature> features)
    {
        features = [];
        var names = (text ?? string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var known = Enum.GetNames<RoomFeature>();
        if (names.Any(name => !known.Contains(name, StringComparer.Ordinal)))
        {
            return false;
        }

        features = [.. names.Select(Enum.Parse<RoomFeature>)];
        return true;
    }

    /// <summary>A value a violation carries for the wire: a list of bookings becomes the contract's <c>Booking[]</c>.</summary>
    public static object? ToWire(object? value) =>
        value is IReadOnlyList<BookingView> views ? views.Select(ToResponse).ToList() : value;

    private static string StatusOf(BookingStatus status) => status switch
    {
        BookingStatus.Confirmed => ActiveStatus,
        BookingStatus.Pending => PendingStatus,
        _ => CancelledStatus,
    };

    private static BookingStatus StatusFilter(string status) => status switch
    {
        ActiveStatus => BookingStatus.Confirmed,
        PendingStatus => BookingStatus.Pending,
        _ => BookingStatus.Cancelled,
    };

    private static PersonResponse? ToPerson(UserSummary? person) => person is null ? null : new PersonResponse(person.Id, person.Name);
}
