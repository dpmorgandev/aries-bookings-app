using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Constraints;
using Aries.Bookings.Services.Ports;

namespace Aries.Bookings.Services;

/// <summary>The constraint use cases (CON-1..11); each write follows architecture C7.</summary>
public sealed class ConstraintService : IConstraintService
{
    public ConstraintService(
        IConstraintRepository constraints,
        IResourceRepository resources,
        IBookingRepository bookings,
        IUserRepository users,
        IAuditLog auditLog,
        IUnitOfWork unitOfWork,
        TimeProvider clock) => throw new NotImplementedException();

    public Task<Result<ConstraintSet>> GetForResourceAsync(Actor actor, Guid resourceId, CancellationToken ct) =>
        throw new NotImplementedException();

    public Task<Result<ConstraintSet>> SetForResourceAsync(
        Actor actor, Guid resourceId, IReadOnlyList<Constraint> constraints, CancellationToken ct) =>
        throw new NotImplementedException();

    public Task<Result<ConstraintSet>> GetForTypeAsync(Actor actor, string typeCode, CancellationToken ct) =>
        throw new NotImplementedException();

    public Task<Result<ConstraintSet>> SetForTypeAsync(
        Actor actor, string typeCode, IReadOnlyList<Constraint> constraints, CancellationToken ct) =>
        throw new NotImplementedException();

    public Task<Result<IReadOnlyList<RuleText>>> GetRulesAsync(Actor actor, Guid resourceId, CancellationToken ct) =>
        throw new NotImplementedException();

    public Task<Result<IReadOnlyList<BrokenBooking>>> PreviewAsync(
        Actor actor, Guid resourceId, IReadOnlyList<Constraint> proposed, CancellationToken ct) =>
        throw new NotImplementedException();

    public Task<Result<IReadOnlyList<RuleText>>> GetTypeRulesAsync(Actor actor, string typeCode, CancellationToken ct) =>
        throw new NotImplementedException();

    public Task<Result<IReadOnlyList<BrokenBooking>>> PreviewForTypeAsync(
        Actor actor, string typeCode, IReadOnlyList<Constraint> proposed, CancellationToken ct) =>
        throw new NotImplementedException();
}
