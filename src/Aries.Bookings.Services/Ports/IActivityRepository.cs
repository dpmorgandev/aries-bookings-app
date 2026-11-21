namespace Aries.Bookings.Services.Ports;

/// <summary>
/// AUDIT-2's read of <c>audit_entries</c> (data-model C8), apart from <see cref="IAuditLog"/>, which only appends (A11).
/// Filters, newest first and paging run in the database; <c>UserId</c> matches the actor or the on-behalf-of user.
/// </summary>
public interface IActivityRepository
{
    Task<Page<ActivityEntryView>> ListAsync(ActivityQuery query, CancellationToken ct);
}
