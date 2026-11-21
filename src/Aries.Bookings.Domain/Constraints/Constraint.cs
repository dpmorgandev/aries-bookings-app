using Aries.Bookings.Domain.Common;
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

    /// <summary>The stored values in plain digits and names (<c>100 min</c>, <c>Mon–Fri 08:00–19:00</c>), so a change of any value reads differently (AUDIT-1).</summary>
    public abstract string StoredValue { get; }

    /// <summary>The same stored values as <paramref name="other"/> (a set by its contents, not its reference); kinds with a set override this.</summary>
    public virtual bool SameValueAs(Constraint other) => Equals(other);
}

/// <summary>CON-1, kind <c>MaxDuration</c>: <c>end − start ≤ Minutes</c>.</summary>
public sealed record MaxDuration(int Minutes) : Constraint
{
    public override string RuleId => RuleIds.Con1;

    public override string StoredValue => $"{Minutes} min";
}

/// <summary>CON-2, kind <c>MinNotice</c>: <c>start − now ≥ Minutes</c> (catering: the room booking's start − the order time).</summary>
public sealed record MinNotice(int Minutes) : Constraint
{
    public override string RuleId => RuleIds.Con2;

    public override string StoredValue => $"{Minutes} min";
}

/// <summary>CON-3, kind <c>Horizon</c>: <c>start ≤ now + Days</c>.</summary>
public sealed record Horizon(int Days) : Constraint
{
    public override string RuleId => RuleIds.Con3;

    public override string StoredValue => $"{Days} days";
}

/// <summary>
/// CON-4, kind <c>AvailabilityWindow</c>: <c>[start, end)</c> lies inside the union of each open London day's
/// <c>[Opens, Closes)</c>; <c>Closes = 00:00</c> means midnight, and a midnight close joins the next open day.
/// </summary>
public sealed record AvailabilityWindow(IReadOnlySet<DayOfWeek> Days, TimeOnly Opens, TimeOnly Closes) : Constraint
{
    public override string RuleId => RuleIds.Con4;

    public override string StoredValue => ConstraintWords.Window(this);

    public override bool SameValueAs(Constraint other) =>
        other is AvailabilityWindow window && Days.SetEquals(window.Days) && Opens == window.Opens && Closes == window.Closes;

    /// <summary>
    /// CON-4's own check of <c>[start, end)</c> against this window, and the hours it has on the start's London day
    /// (null when that day is closed), for api-contract C8.5's type rules read.
    /// </summary>
    public WindowVerdict VerdictFor(DateTimeOffset start, DateTimeOffset end)
    {
        var isOpenOnStartDay = Days.Contains(OfficeTime.DateOf(start).DayOfWeek);
        return new WindowVerdict(
            !ConstraintChecks.IsInsideOpenHours(this, start, end),
            isOpenOnStartDay ? Opens : null,
            isOpenOnStartDay ? Closes : null);
    }
}

/// <summary>
/// CON-6, kind <c>WhoMayBook</c>: the <b>for</b> user (BOOK-10) has an allowed role and carries the flag. The value is
/// made canonical once, on write (<see cref="Canonical"/>); every reader then uses the flag exactly as stored.
/// </summary>
public sealed record WhoMayBook(IReadOnlySet<Role>? AllowedRoles, string? RequiredFlag) : Constraint
{
    public override string RuleId => RuleIds.Con6;

    public override string StoredValue
    {
        get
        {
            var roles = AllowedRoles is { Count: > 0 } allowed ? $"roles {string.Join(", ", allowed.Order())}" : null;
            var flag = RequiredFlag is { } required ? $"flag {required}" : null;
            return string.Join("; ", new[] { roles, flag }.OfType<string>());
        }
    }

    /// <summary>The value as the write path stores it (F5/5): the flag trimmed, a blank flag null, an empty role set null.</summary>
    public WhoMayBook Canonical() => new(
        AllowedRoles is { Count: > 0 } ? AllowedRoles : null,
        string.IsNullOrWhiteSpace(RequiredFlag) ? null : RequiredFlag.Trim());

    /// <summary>The roles by their contents (null and empty alike, as the row stores both as null) and the flag ordinally, as stored.</summary>
    public override bool SameValueAs(Constraint other) =>
        other is WhoMayBook who
        && Roles.SetEquals(who.Roles)
        && string.Equals(RequiredFlag, who.RequiredFlag, StringComparison.Ordinal);

    private HashSet<Role> Roles => AllowedRoles is null ? [] : [.. AllowedRoles];
}

/// <summary>
/// CON-7, kind <c>Buffer</c>: a trailing turnaround that enters BOOK-1's range (data-model C4). Named so it does not
/// collide with <see cref="System.Buffer"/>.
/// </summary>
public sealed record BookingBuffer(int Minutes) : Constraint
{
    public override string RuleId => RuleIds.Con7;

    public override string StoredValue => $"{Minutes} min";
}

/// <summary>CON-8, kind <c>Quota</c>: the for user's active bookings starting after now on this resource type, this one excluded, <c>&lt; Count</c>.</summary>
public sealed record Quota(int Count) : Constraint
{
    public override string RuleId => RuleIds.Con8;

    public override string StoredValue => $"{Count} bookings";
}

/// <summary>CON-9, kind <c>RequiresApproval</c>: a new booking starts <c>Pending</c>.</summary>
public sealed record RequiresApproval : Constraint
{
    public override string RuleId => RuleIds.Con9;

    public override string StoredValue => "required";
}
