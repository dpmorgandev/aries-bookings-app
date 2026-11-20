namespace Aries.Bookings.Api.Contracts;

/// <summary>
/// A <c>ConstraintSet</c> (api-contract C8.5, data-model C3): one optional field per CON rule, null for a kind the
/// scope has no row for. A <c>PUT</c> replaces the scope's whole set, so a null removes that kind's row; an invalid
/// value is the kind's 422. It is the body of the preview routes too.
/// </summary>
public sealed record ConstraintSetBody(
    int? MaxDurationMinutes = null,
    int? MinNoticeMinutes = null,
    int? HorizonDays = null,
    AvailabilityWindowBody? AvailabilityWindow = null,
    WhoMayBookBody? WhoMayBook = null,
    int? BufferMinutes = null,
    int? Quota = null,
    bool RequiresApproval = false);
