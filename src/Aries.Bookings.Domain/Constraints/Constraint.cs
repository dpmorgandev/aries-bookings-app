using Aries.Bookings.Domain.Users;

namespace Aries.Bookings.Domain.Constraints;

/// <summary>
/// One typed constraint (data-model C3): one <c>constraints</c> row per (scope, kind). Each kind names the CON rule it
/// enforces; CON-5 has no row (it reads the resource's seats).
/// </summary>
public abstract record Constraint
{
    /// <summary>The CON rule this kind enforces (<c>CON-1</c> for <see cref="MaxDuration"/>).</summary>
    public abstract string RuleId { get; }
}

/// <summary>CON-1, kind <c>MaxDuration</c>: <c>end − start ≤ Minutes</c>.</summary>
public sealed record MaxDuration(int Minutes) : Constraint
{
    public override string RuleId => throw new NotImplementedException();
}

/// <summary>CON-2, kind <c>MinNotice</c>: <c>start − now ≥ Minutes</c> (catering: the room booking's start − the order time).</summary>
public sealed record MinNotice(int Minutes) : Constraint
{
    public override string RuleId => throw new NotImplementedException();
}

/// <summary>CON-3, kind <c>Horizon</c>: <c>start ≤ now + Days</c>.</summary>
public sealed record Horizon(int Days) : Constraint
{
    public override string RuleId => throw new NotImplementedException();
}

/// <summary>
/// CON-4, kind <c>AvailabilityWindow</c>: <c>[start, end)</c> lies inside the union of each open London day's
/// <c>[Opens, Closes)</c>; <c>Closes = 00:00</c> means midnight, and a midnight close joins the next open day.
/// </summary>
public sealed record AvailabilityWindow(IReadOnlySet<DayOfWeek> Days, TimeOnly Opens, TimeOnly Closes) : Constraint
{
    public override string RuleId => throw new NotImplementedException();
}

/// <summary>CON-6, kind <c>WhoMayBook</c>: the <b>for</b> user (BOOK-10) has an allowed role and carries the flag.</summary>
public sealed record WhoMayBook(IReadOnlySet<Role>? AllowedRoles, string? RequiredFlag) : Constraint
{
    public override string RuleId => throw new NotImplementedException();
}

/// <summary>
/// CON-7, kind <c>Buffer</c>: a trailing turnaround that enters BOOK-1's range (data-model C4). Named so it does not
/// collide with <see cref="System.Buffer"/>.
/// </summary>
public sealed record BookingBuffer(int Minutes) : Constraint
{
    public override string RuleId => throw new NotImplementedException();
}

/// <summary>CON-8, kind <c>Quota</c>: the for user's active bookings starting after now on this resource type, this one excluded, <c>&lt; Count</c>.</summary>
public sealed record Quota(int Count) : Constraint
{
    public override string RuleId => throw new NotImplementedException();
}

/// <summary>CON-9, kind <c>RequiresApproval</c>: a new booking starts <c>Pending</c>.</summary>
public sealed record RequiresApproval : Constraint
{
    public override string RuleId => throw new NotImplementedException();
}
