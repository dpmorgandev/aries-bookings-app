using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Constraints;

namespace Aries.Bookings.Services;

/// <summary>CON-1..11's admin use cases and CON-10's rules read (api-contract C8.5).</summary>
public interface IConstraintService
{
    /// <summary>The resource's own constraints (its overrides; a kind it has none of falls back to the type default).</summary>
    Task<Result<ConstraintSet>> GetForResourceAsync(Actor actor, Guid resourceId, CancellationToken ct);

    /// <summary>
    /// Replaces the resource's own constraints; 422 under each kind's rule for every invalid value, nothing written.
    /// One <c>constraint.set</c> entry per kind set or changed and one <c>constraint.removed</c> per kind removed, in
    /// the same save (AUDIT-1). A tightened constraint never rewrites stored bookings.
    /// </summary>
    Task<Result<ConstraintSet>> SetForResourceAsync(Actor actor, Guid resourceId, IReadOnlyList<Constraint> constraints, CancellationToken ct);

    /// <summary>The type's default constraints (<c>Room</c>, <c>Car</c>, <c>Catering</c>).</summary>
    Task<Result<ConstraintSet>> GetForTypeAsync(Actor actor, string typeCode, CancellationToken ct);

    /// <summary>Replaces the type's default constraints, as <see cref="SetForResourceAsync"/>.</summary>
    Task<Result<ConstraintSet>> SetForTypeAsync(Actor actor, string typeCode, IReadOnlyList<Constraint> constraints, CancellationToken ct);

    /// <summary>CON-10: the words of the resource's effective constraints (<see cref="ConstraintSet.Describe"/>); reads write nothing.</summary>
    Task<Result<IReadOnlyList<RuleText>>> GetRulesAsync(Actor actor, Guid resourceId, CancellationToken ct);

    /// <summary>
    /// CON-11: the resource's future active bookings that <paramref name="proposed"/> (as its own set, over the type
    /// defaults) would break, each with its violations. Nothing is saved and no audit entry is written.
    /// </summary>
    Task<Result<IReadOnlyList<BrokenBooking>>> PreviewAsync(Actor actor, Guid resourceId, IReadOnlyList<Constraint> proposed, CancellationToken ct);

    /// <summary>CON-10: the words of the type's default constraints (api-contract C8.5, <c>GET /api/resource-types/{type}/rules</c>); reads write nothing.</summary>
    Task<Result<IReadOnlyList<RuleText>>> GetTypeRulesAsync(Actor actor, string typeCode, CancellationToken ct);

    /// <summary>
    /// CON-10 with an asked slot (api-contract C8.5): the type's words plus CON-4's verdict on <c>[start, end)</c>
    /// against the type's default window, null when the type has none; reads write nothing.
    /// </summary>
    Task<Result<TypeRules>> GetTypeRulesForSlotAsync(Actor actor, string typeCode, DateTimeOffset start, DateTimeOffset end, CancellationToken ct);

    /// <summary>
    /// CON-11: the future active bookings on every resource of the type whose effective set takes the type default for
    /// a kind, checked with <paramref name="proposed"/> as the type's defaults (api-contract C8.5,
    /// <c>POST /api/resource-types/{type}/constraint-previews</c>). Nothing is saved and no audit entry is written.
    /// </summary>
    Task<Result<IReadOnlyList<BrokenBooking>>> PreviewForTypeAsync(
        Actor actor, string typeCode, IReadOnlyList<Constraint> proposed, CancellationToken ct);
}
