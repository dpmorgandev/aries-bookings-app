using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Constraints;
using Aries.Bookings.Domain.Resources;
using Aries.Bookings.Domain.Utilisation;
using Aries.Bookings.Services.Ports;

namespace Aries.Bookings.Services;

/// <summary>The utilisation reads (UTIL-1, UTIL-3, UTIL-4): load once, then <see cref="UtilisationCalculator"/>.</summary>
public sealed class UtilisationService(IResourceRepository resources, IConstraintRepository constraints, IBookingRepository bookings)
    : IUtilisationService
{
    /// <summary>Api-contract C8.7: a range is at most this many London dates, both ends included.</summary>
    private const int MaxRangeDays = 366;

    private static readonly string[] AllTypes = [ResourceTypeCodes.Room, ResourceTypeCodes.Car];

    public async Task<Result<IReadOnlyList<UtilisationReport>>> GetAsync(Actor actor, UtilisationQuery query, CancellationToken ct)
    {
        if (actor.ForbiddenAdminRead() is { } forbidden)
        {
            return Result<IReadOnlyList<UtilisationReport>>.Failure(forbidden);
        }

        var loaded = await LoadAsync(query, RuleIds.Util1, ct);
        return loaded.IsSuccess
            ? Result<IReadOnlyList<UtilisationReport>>.Success(
                [.. loaded.Value.Usages.Select(usage => UtilisationCalculator.Report(usage, loaded.Value.From, loaded.Value.To))])
            : Result<IReadOnlyList<UtilisationReport>>.Failure([.. loaded.Violations]);
    }

    public async Task<Result<UtilisationInsights>> GetInsightsAsync(Actor actor, UtilisationQuery query, CancellationToken ct)
    {
        if (actor.ForbiddenAdminRead() is { } forbidden)
        {
            return Result<UtilisationInsights>.Failure(forbidden);
        }

        var loaded = await LoadAsync(query, RuleIds.Util3, ct);
        return loaded.IsSuccess
            ? Result<UtilisationInsights>.Success(UtilisationCalculator.Insights(loaded.Value.Usages, loaded.Value.From, loaded.Value.To))
            : Result<UtilisationInsights>.Failure([.. loaded.Violations]);
    }

    private sealed record Loaded(IReadOnlyList<ResourceUsage> Usages, DateTimeOffset From, DateTimeOffset To);

    /// <summary>The range is checked first, so nothing is read for one that is too long (F5/2); then one load of the rows for every resource asked.</summary>
    private async Task<Result<Loaded>> LoadAsync(UtilisationQuery query, string ruleId, CancellationToken ct)
    {
        var days = query.To.DayNumber - query.From.DayNumber + 1;
        if (days < 1 || days > MaxRangeDays || query.To == DateOnly.MaxValue)
        {
            return Result<Loaded>.Failure(new RuleViolation(
                ruleId,
                ViolationKind.BusinessRule,
                $"The range {query.From:yyyy-MM-dd} to {query.To:yyyy-MM-dd} is not usable: 'to' must not be before 'from', and the range at most {MaxRangeDays} days. Send a shorter range."));
        }

        var from = OfficeTime.StartOfDay(query.From);
        var to = OfficeTime.StartOfDay(query.To.AddDays(1));
        var asked = await ResourcesAskedAsync(query, ct);
        if (!asked.IsSuccess)
        {
            return Result<Loaded>.Failure([.. asked.Violations]);
        }

        var windows = await WindowsAsync(asked.Value, ct);
        var rows = await bookings.ListConfirmedOverlappingAsync([.. asked.Value.Select(resource => resource.Id)], from, to, ct);
        var usages = asked.Value
            .Select(resource => new ResourceUsage(
                resource, windows[resource.Id], [.. rows.Where(row => row.ResourceId == resource.Id)]))
            .ToList();
        return Result<Loaded>.Success(new Loaded(usages, from, to));
    }

    private async Task<Result<IReadOnlyList<Resource>>> ResourcesAskedAsync(UtilisationQuery query, CancellationToken ct)
    {
        if (query.ResourceId is { } id)
        {
            var resource = await resources.GetByIdAsync(id, ct);
            return resource is null
                ? Result<IReadOnlyList<Resource>>.Failure(new RuleViolation(
                    RuleIds.Res1, ViolationKind.NotFound, $"No resource {id} exists. Check the id, or pick the resource from the resources list."))
                : Result<IReadOnlyList<Resource>>.Success(query.TypeCode is null || query.TypeCode == resource.TypeCode ? [resource] : []);
        }

        var found = new List<Resource>();
        foreach (var typeCode in query.TypeCode is null ? AllTypes : [query.TypeCode])
        {
            found.AddRange(await resources.ListActiveOfTypeAsync(typeCode, ct));
        }

        return Result<IReadOnlyList<Resource>>.Success(found);
    }

    /// <summary>Each resource's effective CON-4 window (its own rows over its type's): one read of the own rows for all, one of the defaults per type.</summary>
    private async Task<Dictionary<Guid, AvailabilityWindow?>> WindowsAsync(IReadOnlyList<Resource> asked, CancellationToken ct)
    {
        var windows = new Dictionary<Guid, AvailabilityWindow?>();
        if (asked.Count == 0)
        {
            return windows;
        }

        var own = await constraints.GetForResourcesAsync([.. asked.Select(resource => resource.Id)], ct);
        foreach (var ofType in asked.GroupBy(resource => resource.TypeCode))
        {
            var defaults = await constraints.GetForTypeAsync(ofType.Key, ct);
            foreach (var resource in ofType)
            {
                windows[resource.Id] = ConstraintSet
                    .Effective(own.GetValueOrDefault(resource.Id, ConstraintSet.None), defaults)
                    .Find<AvailabilityWindow>();
            }
        }

        return windows;
    }
}
