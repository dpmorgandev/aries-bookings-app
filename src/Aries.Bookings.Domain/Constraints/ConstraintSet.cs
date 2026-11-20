using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Resources;

namespace Aries.Bookings.Domain.Constraints;

/// <summary>
/// The constraints of one scope (a resource's own rows, or a type's defaults), or the effective set for one resource
/// (data-model C2, C3): at most one constraint per kind. <see cref="Check"/> returns every violation (BOOK-3) and
/// <see cref="Describe"/> gives CON-10's words, both from the same typed constraints.
/// </summary>
public sealed class ConstraintSet
{
    /// <summary>No constraint of any kind.</summary>
    public static ConstraintSet None => throw new NotImplementedException();

    /// <summary>The constraints, one per kind, in rule order (CON-1 first).</summary>
    public IReadOnlyList<Constraint> Items => throw new NotImplementedException();

    /// <summary>CON-7: the effective buffer in minutes, 0 when there is none.</summary>
    public int BufferMinutes => throw new NotImplementedException();

    /// <summary>CON-9: a new booking under this set starts <c>Pending</c>.</summary>
    public bool NeedsApproval => throw new NotImplementedException();

    /// <summary>
    /// A set from the given constraints. Every invalid value (a non-positive minutes, days or count; a window with no
    /// day, or that does not open before it closes; a who-may-book with neither roles nor flag) is its own
    /// business-rule violation under that kind's rule, all returned together (api-contract C8.5's 422).
    /// </summary>
    public static Result<ConstraintSet> Create(IEnumerable<Constraint> constraints) => throw new NotImplementedException();

    /// <summary>Data-model C3: per kind, the resource's own constraint if it has one, else the type's default, else none.</summary>
    public static ConstraintSet Effective(ConstraintSet resourceOwn, ConstraintSet typeDefaults) => throw new NotImplementedException();

    /// <summary>The constraint of this kind, or null.</summary>
    public TConstraint? Find<TConstraint>()
        where TConstraint : Constraint => throw new NotImplementedException();

    /// <summary>
    /// BOOK-3: every CON-1..8 violation of the request, each a business-rule violation in rule-ID order, its message
    /// saying what is wrong and how to fix it with the request's own values. CON-5 reads the resource's seats. CON-7 is
    /// not a violation here: the buffer enters BOOK-1's range (<see cref="BufferMinutes"/>).
    /// </summary>
    public IReadOnlyList<RuleViolation> Check(BookingRequest request) => throw new NotImplementedException();

    /// <summary>
    /// CON-10: the words for each constraint that applies to <paramref name="resource"/>, in rule-ID order, for
    /// example "Max 4 h", "Book up to 60 days ahead", "Mon–Fri 08:00–19:00", "Up to 6 people" (from its seats).
    /// <paramref name="catering"/> is the Catering type's set: a room shows its notice as "Catering: order 24 h ahead".
    /// </summary>
    public IReadOnlyList<RuleText> Describe(Resource resource, ConstraintSet catering) => throw new NotImplementedException();
}
