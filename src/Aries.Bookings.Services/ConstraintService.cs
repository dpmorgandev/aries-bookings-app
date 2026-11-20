using Aries.Bookings.Domain.Audit;
using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Constraints;
using Aries.Bookings.Domain.Resources;
using Aries.Bookings.Domain.Users;
using Aries.Bookings.Services.Ports;

namespace Aries.Bookings.Services;

/// <summary>The constraint use cases (CON-1..11); each write follows architecture C7.</summary>
public sealed class ConstraintService(
    IConstraintRepository store,
    IResourceRepository resources,
    IBookingRepository bookings,
    IUserRepository users,
    IAuditLog auditLog,
    IUnitOfWork unitOfWork,
    TimeProvider clock) : IConstraintService
{
    public async Task<Result<ConstraintSet>> GetForResourceAsync(Actor actor, Guid resourceId, CancellationToken ct) =>
        await resources.GetByIdAsync(resourceId, ct) is { } resource
            ? Result<ConstraintSet>.Success(await store.GetForResourceAsync(resource.Id, ct))
            : UnknownResource<ConstraintSet>(resourceId);

    public async Task<Result<ConstraintSet>> SetForResourceAsync(
        Actor actor, Guid resourceId, IReadOnlyList<Constraint> constraints, CancellationToken ct)
    {
        var now = clock.GetUtcNow();
        if (await users.ForbiddenWriteAsync(actor, ct) is { } forbidden)
        {
            return Result<ConstraintSet>.Failure(forbidden);
        }

        if (await resources.GetByIdAsync(resourceId, ct) is not { } resource)
        {
            return UnknownResource<ConstraintSet>(resourceId);
        }

        var proposed = ConstraintSet.Create(constraints);
        if (!proposed.IsSuccess)
        {
            return proposed;
        }

        var before = await store.GetForResourceAsync(resource.Id, ct);
        var written = Stage(actor, now, new AuditTarget("constraint", "Constraint", resource.Id, resource.Id), resource.TypeCode, before, proposed.Value);
        if (written > 0)
        {
            store.SetForResource(resource.Id, proposed.Value);
            await unitOfWork.SaveChangesAsync(ct);
        }

        return proposed;
    }

    public async Task<Result<ConstraintSet>> GetForTypeAsync(Actor actor, string typeCode, CancellationToken ct) =>
        IsKnownType(typeCode)
            ? Result<ConstraintSet>.Success(await store.GetForTypeAsync(typeCode, ct))
            : UnknownType<ConstraintSet>(typeCode);

    public async Task<Result<ConstraintSet>> SetForTypeAsync(
        Actor actor, string typeCode, IReadOnlyList<Constraint> constraints, CancellationToken ct)
    {
        var now = clock.GetUtcNow();
        if (await users.ForbiddenWriteAsync(actor, ct) is { } forbidden)
        {
            return Result<ConstraintSet>.Failure(forbidden);
        }

        if (!IsKnownType(typeCode))
        {
            return UnknownType<ConstraintSet>(typeCode);
        }

        var proposed = ConstraintSet.Create(constraints);
        if (!proposed.IsSuccess)
        {
            return proposed;
        }

        var before = await store.GetForTypeAsync(typeCode, ct);
        var written = Stage(actor, now, new AuditTarget("constraint", "Constraint", Guid.CreateVersion7(now)), typeCode, before, proposed.Value);
        if (written > 0)
        {
            store.SetForType(typeCode, proposed.Value);
            await unitOfWork.SaveChangesAsync(ct);
        }

        return proposed;
    }

    public async Task<Result<IReadOnlyList<RuleText>>> GetRulesAsync(Actor actor, Guid resourceId, CancellationToken ct)
    {
        if (await resources.GetByIdAsync(resourceId, ct) is not { } resource)
        {
            return UnknownResource<IReadOnlyList<RuleText>>(resourceId);
        }

        var effective = await store.EffectiveForAsync(resource, ct);
        return Result<IReadOnlyList<RuleText>>.Success(effective.Describe(resource, await store.GetForTypeAsync(ResourceTypeCodes.Catering, ct)));
    }

    public async Task<Result<IReadOnlyList<RuleText>>> GetTypeRulesAsync(Actor actor, string typeCode, CancellationToken ct) =>
        IsKnownType(typeCode)
            ? Result<IReadOnlyList<RuleText>>.Success((await store.GetForTypeAsync(typeCode, ct)).Describe(typeCode))
            : UnknownType<IReadOnlyList<RuleText>>(typeCode);

    public async Task<Result<IReadOnlyList<BrokenBooking>>> PreviewAsync(
        Actor actor, Guid resourceId, IReadOnlyList<Constraint> proposed, CancellationToken ct)
    {
        if (await resources.GetByIdAsync(resourceId, ct) is not { } resource)
        {
            return UnknownResource<IReadOnlyList<BrokenBooking>>(resourceId);
        }

        var asked = ConstraintSet.Create(proposed);
        if (!asked.IsSuccess)
        {
            return Result<IReadOnlyList<BrokenBooking>>.Failure([.. asked.Violations]);
        }

        var effective = ConstraintSet.Effective(asked.Value, await store.GetForTypeAsync(resource.TypeCode, ct));
        return Result<IReadOnlyList<BrokenBooking>>.Success(await BrokenByAsync(resource, effective, clock.GetUtcNow(), ct));
    }

    public async Task<Result<IReadOnlyList<BrokenBooking>>> PreviewForTypeAsync(
        Actor actor, string typeCode, IReadOnlyList<Constraint> proposed, CancellationToken ct)
    {
        if (!IsKnownType(typeCode))
        {
            return UnknownType<IReadOnlyList<BrokenBooking>>(typeCode);
        }

        var asked = ConstraintSet.Create(proposed);
        if (!asked.IsSuccess)
        {
            return Result<IReadOnlyList<BrokenBooking>>.Failure([.. asked.Violations]);
        }

        var now = clock.GetUtcNow();
        var ofType = await resources.ListActiveOfTypeAsync(typeCode, ct);
        var own = await store.GetForResourcesAsync([.. ofType.Select(resource => resource.Id)], ct);
        var broken = new List<BrokenBooking>();
        foreach (var resource in ofType)
        {
            var takingDefault = TakingTheDefault(asked.Value, own.GetValueOrDefault(resource.Id, ConstraintSet.None));
            broken.AddRange(await BrokenByAsync(resource, takingDefault, now, ct));
        }

        return Result<IReadOnlyList<BrokenBooking>>.Success(broken);
    }

    /// <summary>The proposed defaults of the kinds this resource has no row of its own for (data-model C3).</summary>
    private static ConstraintSet TakingTheDefault(ConstraintSet proposedDefaults, ConstraintSet own) =>
        ConstraintSet.Create(proposedDefaults.Items.Where(item => own.Items.All(row => row.GetType() != item.GetType()))).Value;

    /// <summary>CON-11: the resource's future active bookings that <paramref name="rules"/> would refuse, each with why.</summary>
    private async Task<IReadOnlyList<BrokenBooking>> BrokenByAsync(Resource resource, ConstraintSet rules, DateTimeOffset now, CancellationToken ct)
    {
        var broken = new List<BrokenBooking>();
        var held = new Dictionary<Guid, (User User, IReadOnlyList<Booking> OfType)>();
        foreach (var view in (await bookings.ListFutureActiveAsync(resource.Id, now, ct)).Where(view => view.Booking.Kind == BookingKind.Booking))
        {
            var booking = view.Booking;
            if (await HeldByAsync(booking.ForUserId!.Value, resource.TypeCode, rules, held, now, ct) is not { } person)
            {
                continue;
            }

            var (user, ofType) = person;
            var violations = rules.Check(new BookingRequest(booking.Id, resource, user, booking.Start, booking.End, booking.Attendees, ofType, now));
            if (violations.Count > 0)
            {
                broken.Add(new BrokenBooking(view, violations));
            }
        }

        return broken;
    }

    /// <summary>The for user and, when CON-8 is in the rules, their active future bookings of the type; each read once per user.</summary>
    private async Task<(User User, IReadOnlyList<Booking> OfType)?> HeldByAsync(
        Guid userId,
        string typeCode,
        ConstraintSet rules,
        Dictionary<Guid, (User User, IReadOnlyList<Booking> OfType)> held,
        DateTimeOffset now,
        CancellationToken ct)
    {
        if (held.TryGetValue(userId, out var known))
        {
            return known;
        }

        if (await users.GetByIdAsync(userId, ct) is not { } user)
        {
            return null;
        }

        var ofType = rules.Find<Quota>() is null ? [] : await bookings.ListActiveFutureForUserOfTypeAsync(userId, typeCode, now, ct);
        return held[userId] = (user, ofType);
    }

    /// <summary>Stages one <c>constraint.set</c> or <c>constraint.removed</c> entry per kind that changed; returns how many.</summary>
    private int Stage(Actor actor, DateTimeOffset now, AuditTarget scope, string typeCode, ConstraintSet before, ConstraintSet after)
    {
        var was = before.Describe(typeCode).ToDictionary(rule => rule.RuleId, rule => rule.Text);
        var isNow = after.Describe(typeCode).ToDictionary(rule => rule.RuleId, rule => rule.Text);
        var changed = was.Keys.Union(isNow.Keys).Order(StringComparer.Ordinal)
            .Where(ruleId => was.GetValueOrDefault(ruleId) != isNow.GetValueOrDefault(ruleId))
            .ToList();
        foreach (var ruleId in changed)
        {
            var verb = isNow.ContainsKey(ruleId) ? "set" : "removed";
            var change = new FieldChange(ruleId, was.GetValueOrDefault(ruleId), isNow.GetValueOrDefault(ruleId));
            auditLog.Add(AuditEntries.For(actor, now, scope with { Action = $"constraint.{verb}" }, [change]));
        }

        return changed.Count;
    }

    private static bool IsKnownType(string typeCode) => ResourceTypeCodes.WithConstraints.Contains(typeCode, StringComparer.Ordinal);

    private static Result<T> UnknownResource<T>(Guid id) => Result<T>.Failure(new RuleViolation(
        RuleIds.Res1,
        ViolationKind.NotFound,
        $"No resource {id} exists. Check the id, or pick the resource from the resources list."));

    private static Result<T> UnknownType<T>(string typeCode) => Result<T>.Failure(new RuleViolation(
        RuleIds.Res1,
        ViolationKind.NotFound,
        $"There is no resource type \"{typeCode}\". Use Room, Car or Catering."));
}
