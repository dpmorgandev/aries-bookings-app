using Aries.Bookings.Domain.Common;

namespace Aries.Bookings.Services;

/// <summary>CON-11: one future active booking a proposed constraint set would break, and how (api-contract C8.5).</summary>
public sealed record BrokenBooking(BookingView Booking, IReadOnlyList<RuleViolation> Violations);
