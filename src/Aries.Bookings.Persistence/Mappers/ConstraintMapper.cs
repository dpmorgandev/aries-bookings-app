using Aries.Bookings.Domain.Constraints;
using Aries.Bookings.Domain.Users;
using Aries.Bookings.Persistence.Records;
using Aries.Bookings.Services.Ports;

namespace Aries.Bookings.Persistence.Mappers;

/// <summary>
/// <c>constraints</c> rows ↔ typed constraints (data-model C3). Written by hand: one row shape holds eight kinds, each
/// using only the value columns it needs, which a generated mapper can't express. A stored row is valid by its checks,
/// so reading a scope's rows back through <see cref="ConstraintSet.Create"/> cannot fail.
/// </summary>
internal static class ConstraintMapper
{
    private const string MaxDurationKind = "MaxDuration";
    private const string MinNoticeKind = "MinNotice";
    private const string HorizonKind = "Horizon";
    private const string AvailabilityWindowKind = "AvailabilityWindow";
    private const string WhoMayBookKind = "WhoMayBook";
    private const string BufferKind = "Buffer";
    private const string QuotaKind = "Quota";
    private const string RequiresApprovalKind = "RequiresApproval";

    private const int IsoSunday = 7;

    public static ConstraintSet ToDomain(IEnumerable<ConstraintRecord> records) =>
        ConstraintSet.Create(records.Select(ToConstraint)).Value;

    /// <summary>A row's id beside its typed value, exactly as stored.</summary>
    public static ConstraintRow ToRow(ConstraintRecord record) => new(record.Id, ToConstraint(record));

    public static string KindOf(Constraint constraint) => constraint switch
    {
        MaxDuration => MaxDurationKind,
        MinNotice => MinNoticeKind,
        Horizon => HorizonKind,
        AvailabilityWindow => AvailabilityWindowKind,
        WhoMayBook => WhoMayBookKind,
        BookingBuffer => BufferKind,
        Quota => QuotaKind,
        RequiresApproval => RequiresApprovalKind,
        _ => throw new ArgumentOutOfRangeException(nameof(constraint), constraint, "Every constraint kind has a row kind."),
    };

    /// <summary>Writes the constraint's value columns onto the row and clears the ones its kind does not use.</summary>
    public static void Apply(Constraint constraint, ConstraintRecord record)
    {
        record.Kind = KindOf(constraint);
        record.Minutes = constraint switch
        {
            MaxDuration max => max.Minutes,
            MinNotice notice => notice.Minutes,
            BookingBuffer buffer => buffer.Minutes,
            _ => null,
        };
        record.Days = (constraint as Horizon)?.Days;
        record.Count = (constraint as Quota)?.Count;
        record.WindowDays = (constraint as AvailabilityWindow)?.Days.Select(ToIsoDay).Order().ToArray();
        record.WindowOpens = (constraint as AvailabilityWindow)?.Opens;
        record.WindowCloses = (constraint as AvailabilityWindow)?.Closes;
        var who = constraint as WhoMayBook;
        record.AllowedRoles = who?.AllowedRoles is { Count: > 0 } roles ? [.. roles.Select(role => role.ToString()).Order()] : null;
        record.RequiredFlag = who?.RequiredFlag;
    }

    private static Constraint ToConstraint(ConstraintRecord record) => record.Kind switch
    {
        MaxDurationKind => new MaxDuration(record.Minutes!.Value),
        MinNoticeKind => new MinNotice(record.Minutes!.Value),
        HorizonKind => new Horizon(record.Days!.Value),
        AvailabilityWindowKind => new AvailabilityWindow(
            record.WindowDays!.Select(ToDayOfWeek).ToHashSet(), record.WindowOpens!.Value, record.WindowCloses!.Value),
        WhoMayBookKind => new WhoMayBook(record.AllowedRoles?.Select(Enum.Parse<Role>).ToHashSet(), record.RequiredFlag),
        BufferKind => new BookingBuffer(record.Minutes!.Value),
        QuotaKind => new Quota(record.Count!.Value),
        RequiresApprovalKind => new RequiresApproval(),
        _ => throw new InvalidOperationException($"The constraints row {record.Id} has the unknown kind '{record.Kind}'."),
    };

    /// <summary>ISO 1 = Monday … 7 = Sunday (data-model C3).</summary>
    private static int ToIsoDay(DayOfWeek day) => day == DayOfWeek.Sunday ? IsoSunday : (int)day;

    private static DayOfWeek ToDayOfWeek(int isoDay) => isoDay == IsoSunday ? DayOfWeek.Sunday : (DayOfWeek)isoDay;
}
