using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Utilisation;

namespace Aries.Bookings.Services;

public interface IUtilisationService
{
    /// <summary>UTIL-1 and UTIL-4 per resource over the period; the rows read with one query (data-model C9).</summary>
    Task<Result<IReadOnlyList<UtilisationReport>>> GetAsync(Actor actor, UtilisationQuery query, CancellationToken ct);

    /// <summary>UTIL-3 over the period: most and least used, peak hours, half empty (api-contract C8.7).</summary>
    Task<Result<UtilisationInsights>> GetInsightsAsync(Actor actor, UtilisationQuery query, CancellationToken ct);
}
