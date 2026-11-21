using System.Globalization;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Services;

namespace Aries.Bookings.Api.Assistant;

/// <summary>
/// Assistant C5.2: the sentence the person confirms, written by the server from the booking the preview returned and
/// never by the model, in London dates and times (UX-1): <c>Room 3 · 20/11/2026 14:00–15:00 · 6 people · catering:
/// sandwiches ×6</c>. A change or a cancellation says so first.
/// </summary>
public static class ProposalSummary
{
    private const string Separator = " · ";

    public static string For(ProposalKind kind, BookingView view)
    {
        var booking = view.Booking;
        List<string> parts = [view.Resource.Name, Slot(booking.Start, booking.End)];
        if (booking.Attendees is { } attendees)
        {
            parts.Add(attendees == 1 ? "1 person" : $"{attendees} people");
        }

        if (view.Catering is { } catering)
        {
            parts.Add($"catering: {catering.ItemName} ×{catering.Order.Headcount}");
        }

        return kind switch
        {
            ProposalKind.ChangeBooking => "Change " + string.Join(Separator, parts),
            ProposalKind.CancelBooking => "Cancel " + string.Join(Separator, parts),
            _ => string.Join(Separator, parts),
        };
    }

    private static string Slot(DateTimeOffset start, DateTimeOffset end) => OfficeTime.DateOf(start) == OfficeTime.DateOf(end)
        ? $"{Format(start, "dd/MM/yyyy HH:mm")}–{Format(end, "HH:mm")}"
        : $"{OfficeTime.Describe(start)}–{OfficeTime.Describe(end)}";

    private static string Format(DateTimeOffset instant, string format) => OfficeTime.ToLocal(instant).ToString(format, CultureInfo.InvariantCulture);
}
