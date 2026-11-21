using Aries.Bookings.Domain.Resources;

namespace Aries.Bookings.Domain.Utilisation;

/// <summary>
/// UTIL-1, UTIL-3 and UTIL-4 as pure arithmetic (data-model C9). The period <c>[from, to)</c> is UTC, made by Services
/// from London dates. Open time is read per London date, so 23 h and 25 h days count right.
/// </summary>
public static class UtilisationCalculator
{
    /// <summary>Data-model C9 steps 1-5 for one resource.</summary>
    public static UtilisationReport Report(ResourceUsage usage, DateTimeOffset from, DateTimeOffset to) =>
        throw new NotImplementedException();

    /// <summary>Data-model C9 step 6 over the resources asked, and api-contract C8.7's half-empty list.</summary>
    public static UtilisationInsights Insights(IReadOnlyList<ResourceUsage> usages, DateTimeOffset from, DateTimeOffset to) =>
        throw new NotImplementedException();

    /// <summary>
    /// UTIL-4's right-size nudge (data-model C9 step 5): from the <paramref name="free"/> resources (free and allowed for
    /// the slot), the one of the same type with the fewest seats that still seats <paramref name="attendees"/> and has
    /// every feature asked, when the asked resource is mostly empty; else null.
    /// </summary>
    public static Resource? SmallerAlternative(
        Resource resource, int attendees, IReadOnlySet<RoomFeature> features, IReadOnlyList<Resource> free) =>
        throw new NotImplementedException();
}
