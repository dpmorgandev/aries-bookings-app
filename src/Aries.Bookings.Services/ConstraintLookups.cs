using Aries.Bookings.Domain.Constraints;
using Aries.Bookings.Domain.Resources;
using Aries.Bookings.Services.Ports;

namespace Aries.Bookings.Services;

/// <summary>Data-model C3's effective set, read from the two scopes: a resource's own rows over its type's defaults.</summary>
internal static class ConstraintLookups
{
    public static async Task<ConstraintSet> EffectiveForAsync(this IConstraintRepository constraints, Resource resource, CancellationToken ct) =>
        ConstraintSet.Effective(
            await constraints.GetForResourceAsync(resource.Id, ct),
            await constraints.GetForTypeAsync(resource.TypeCode, ct));

    /// <summary>The effective set of each resource of one type, from two reads however many resources there are.</summary>
    public static async Task<IReadOnlyDictionary<Guid, ConstraintSet>> EffectiveForAsync(
        this IConstraintRepository constraints, IReadOnlyList<Resource> resources, string typeCode, CancellationToken ct)
    {
        var own = await constraints.GetForResourcesAsync([.. resources.Select(resource => resource.Id)], ct);
        var defaults = await constraints.GetForTypeAsync(typeCode, ct);
        return resources.ToDictionary(
            resource => resource.Id,
            resource => ConstraintSet.Effective(own.GetValueOrDefault(resource.Id, ConstraintSet.None), defaults));
    }
}
