using Aries.Bookings.Domain.Audit;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Resources;

namespace Aries.Bookings.Domain.Constraints;

/// <summary>
/// The constraints of one scope (a resource's own rows, or a type's defaults), or the effective set for one resource
/// (data-model C2, C3): at most one constraint per kind. <see cref="Check"/> returns every violation (BOOK-3) and
/// <see cref="Describe(Resource, ConstraintSet)"/> gives CON-10's words, both from the same typed constraints.
/// </summary>
public sealed class ConstraintSet
{
    /// <summary>CON-3: a horizon past the calendar's own length can never refuse a start, and an int of days would overflow a date.</summary>
    private static readonly int MaxHorizonDays = DateOnly.MaxValue.DayNumber;

    private ConstraintSet(IReadOnlyList<Constraint> items) => Items = items;

    /// <summary>No constraint of any kind.</summary>
    public static ConstraintSet None { get; } = new([]);

    /// <summary>The constraints, one per kind, in rule order (CON-1 first).</summary>
    public IReadOnlyList<Constraint> Items { get; }

    /// <summary>CON-7: the effective buffer in minutes, 0 when there is none.</summary>
    public int BufferMinutes => Find<BookingBuffer>()?.Minutes ?? 0;

    /// <summary>CON-9: a new booking under this set starts <c>Pending</c>.</summary>
    public bool NeedsApproval => Find<RequiresApproval>() is not null;

    /// <summary>
    /// A set from the given constraints. Every invalid value (a non-positive minutes, days or count; a window with no
    /// day, or that does not open before it closes; a who-may-book with neither roles nor flag) is its own
    /// business-rule violation under that kind's rule, all returned together (api-contract C8.5's 422).
    /// </summary>
    public static Result<ConstraintSet> Create(IEnumerable<Constraint> constraints) => Build(constraints, InvalidValue);

    /// <summary>
    /// The write path's set (a PUT or its preview): as <see cref="Create"/>, with CON-6's value made canonical first
    /// (F5/5) and a horizon capped at the calendar's length (CON-3). Reads use <see cref="Create"/>, so a stored value
    /// is never normalised or refused on read.
    /// </summary>
    public static Result<ConstraintSet> Proposed(IEnumerable<Constraint> constraints) =>
        Build(
            constraints.Select(constraint => constraint is WhoMayBook who ? who.Canonical() : constraint),
            constraint => InvalidValue(constraint) ?? HorizonBeyondCalendar(constraint));

    private static Result<ConstraintSet> Build(IEnumerable<Constraint> constraints, Func<Constraint, RuleViolation?> invalidValue)
    {
        var onePerKind = constraints.GroupBy(constraint => constraint.GetType()).Select(kind => kind.Last()).ToList();
        var violations = onePerKind.Select(invalidValue).OfType<RuleViolation>().ToArray();
        return violations.Length > 0
            ? Result<ConstraintSet>.Failure(violations)
            : Result<ConstraintSet>.Success(new ConstraintSet(InRuleOrder(onePerKind)));
    }

    /// <summary>Data-model C3: per kind, the resource's own constraint if it has one, else the type's default, else none.</summary>
    public static ConstraintSet Effective(ConstraintSet resourceOwn, ConstraintSet typeDefaults) =>
        new(InRuleOrder(resourceOwn.Items.Concat(typeDefaults.Items.Where(typeDefault => resourceOwn.Items.All(own => own.GetType() != typeDefault.GetType())))));

    /// <summary>The constraint of this kind, or null.</summary>
    public TConstraint? Find<TConstraint>()
        where TConstraint : Constraint => Items.OfType<TConstraint>().FirstOrDefault();

    /// <summary>
    /// AUDIT-1: one change per kind in only one of the two sets or whose stored typed values differ (a window's days and
    /// the allowed roles compared by contents), keyed by rule ID in ordinal order. A kind this set lacks has a null
    /// after; one it gains has a null before. Never compares CON-10's words.
    /// </summary>
    public IReadOnlyList<FieldChange> ChangesFrom(ConstraintSet before)
    {
        var was = before.Items.ToDictionary(item => item.GetType());
        var isNow = Items.ToDictionary(item => item.GetType());
        return
        [.. was.Keys.Union(isNow.Keys)
            .Select(kind => (Before: was.GetValueOrDefault(kind), After: isNow.GetValueOrDefault(kind)))
            .Where(pair => pair.Before is null || pair.After is null || !pair.Before.SameValueAs(pair.After))
            .Select(pair => new FieldChange((pair.After ?? pair.Before)!.RuleId, pair.Before?.StoredValue, pair.After?.StoredValue))
            .OrderBy(change => change.Field, StringComparer.Ordinal)];
    }

    /// <summary>The CON-4 verdict of <c>[start, end)</c> against this set's window, or null when the set has no CON-4.</summary>
    public WindowVerdict? WindowVerdictFor(DateTimeOffset start, DateTimeOffset end) =>
        Find<AvailabilityWindow>()?.VerdictFor(start, end);

    /// <summary>
    /// BOOK-3: every CON-1..8 violation of the request, each a business-rule violation in rule-ID order, its message
    /// saying what is wrong and how to fix it with the request's own values. CON-5 reads the resource's seats. CON-7 is
    /// not a violation here: the buffer enters BOOK-1's range (<see cref="BufferMinutes"/>).
    /// </summary>
    public IReadOnlyList<RuleViolation> Check(BookingRequest request) =>
        [.. Items
            .Select(item => ConstraintChecks.Violation(item, request))
            .Append(ConstraintChecks.TooManyPeople(request.Resource, request.Attendees))
            .OfType<RuleViolation>()
            .OrderBy(violation => RuleIds.PositionOf(violation.RuleId))];

    /// <summary>
    /// CON-10: the words for each constraint that applies to <paramref name="resource"/>, in rule-ID order, for
    /// example "Max 4 h", "Book up to 60 days ahead", "Mon–Fri 08:00–19:00", "Up to 6 people" (from its seats).
    /// <paramref name="catering"/> is the Catering type's set: a room shows its notice as "Catering: order 24 h ahead".
    /// </summary>
    public IReadOnlyList<RuleText> Describe(Resource resource, ConstraintSet catering)
    {
        var words = Describe(resource.TypeCode).ToList();
        if (resource.Seats is { } seats)
        {
            words.Add(ConstraintWords.Capacity(seats));
        }

        if (resource.TypeCode == ResourceTypeCodes.Room && catering.Find<MinNotice>() is { } notice)
        {
            words.Add(ConstraintWords.CateringNotice(notice));
        }

        return [.. words.OrderBy(rule => RuleIds.PositionOf(rule.RuleId))];
    }

    /// <summary>CON-10 for a type's defaults (api-contract C8.5): each constraint's words, with no seats and no catering line.</summary>
    public IReadOnlyList<RuleText> Describe(string typeCode) =>
        [.. Items.Select(item => ConstraintWords.Describe(item, typeCode))];

    private static List<Constraint> InRuleOrder(IEnumerable<Constraint> constraints) =>
        [.. constraints.OrderBy(constraint => RuleIds.PositionOf(constraint.RuleId))];

    private static RuleViolation? InvalidValue(Constraint constraint) => constraint switch
    {
        MaxDuration { Minutes: <= 0 } max => NotAllowed(max, "A maximum duration needs a whole number of minutes above 0."),
        MinNotice { Minutes: <= 0 } notice => NotAllowed(notice, "A minimum notice needs a whole number of minutes above 0."),
        Horizon { Days: <= 0 } horizon => NotAllowed(horizon, "A booking horizon needs a whole number of days above 0."),
        BookingBuffer { Minutes: <= 0 } buffer => NotAllowed(buffer, "A buffer needs a whole number of minutes above 0."),
        Quota { Count: <= 0 } quota => NotAllowed(quota, "A quota needs a whole number of bookings above 0."),
        AvailabilityWindow { Days.Count: 0 } window => NotAllowed(window, "An availability window needs at least one open day."),
        AvailabilityWindow window when window.Closes != TimeOnly.MinValue && window.Opens >= window.Closes =>
            NotAllowed(window, "An availability window needs to open before it closes. Choose an opening time earlier than the closing time."),
        WhoMayBook who when who.AllowedRoles is not { Count: > 0 } && who.RequiredFlag is null =>
            NotAllowed(who, "A who-may-book rule needs at least one allowed role or a required flag."),
        _ => null,
    };

    private static RuleViolation? HorizonBeyondCalendar(Constraint constraint) => constraint is Horizon { Days: var days } horizon && days > MaxHorizonDays
        ? NotAllowed(horizon, $"A booking horizon can reach at most {MaxHorizonDays} days ahead, as far as the calendar goes. Choose fewer days.")
        : null;

    private static RuleViolation NotAllowed(Constraint constraint, string message) =>
        new(constraint.RuleId, ViolationKind.BusinessRule, message);
}
