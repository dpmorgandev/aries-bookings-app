using System.ComponentModel.DataAnnotations;

namespace Aries.Bookings.Api.Contracts;

/// <summary>
/// CON-4 on the wire (data-model C3): ISO weekdays (1 = Monday … 7 = Sunday) and local <c>HH:mm</c> times; <c>00:00</c>
/// as the closing time means midnight. Whether the window opens before it closes is CON-4's 422, not a shape error.
/// </summary>
public sealed record AvailabilityWindowBody(
    [Required, IsoWeekdays] int[] Days,
    [Required, RegularExpression(TimeOfDay.Pattern)] string Opens,
    [Required, RegularExpression(TimeOfDay.Pattern)] string Closes);
