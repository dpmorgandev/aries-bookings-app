using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Utilisation;
using Aries.Bookings.Services.Ports;

namespace Aries.Bookings.Services;

/// <summary>The utilisation reads (UTIL-1, UTIL-3, UTIL-4): load once, then <see cref="UtilisationCalculator"/>.</summary>
public sealed class UtilisationService : IUtilisationService
{
    public UtilisationService(IResourceRepository resources, IConstraintRepository constraints, IBookingRepository bookings) =>
        throw new NotImplementedException();

    public Task<Result<IReadOnlyList<UtilisationReport>>> GetAsync(Actor actor, UtilisationQuery query, CancellationToken ct) =>
        throw new NotImplementedException();

    public Task<Result<UtilisationInsights>> GetInsightsAsync(Actor actor, UtilisationQuery query, CancellationToken ct) =>
        throw new NotImplementedException();
}
