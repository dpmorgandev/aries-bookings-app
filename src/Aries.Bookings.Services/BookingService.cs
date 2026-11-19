using Aries.Bookings.Domain.Common;
using Aries.Bookings.Services.Ports;

namespace Aries.Bookings.Services;

public sealed class BookingService : IBookingService
{
    /// <summary>The F4 use cases' dependencies: bookings, resources, users (the actor reloaded, USER-3), the audit log, the one save and the clock.</summary>
    public BookingService(
        IBookingRepository bookings,
        IResourceRepository resources,
        IUserRepository users,
        IAuditLog auditLog,
        IUnitOfWork unitOfWork,
        TimeProvider clock) =>
        throw new NotImplementedException();

    public Task<Result<Page<BookingView>>> ListAsync(Actor actor, BookingQuery query, CancellationToken ct) =>
        throw new NotImplementedException();

    public Task<Result<BookingView>> GetAsync(Actor actor, Guid id, CancellationToken ct) =>
        throw new NotImplementedException();

    public Task<Result<BookingView>> CreateAsync(Actor actor, Guid resourceId, BookingDetails details, CancellationToken ct) =>
        throw new NotImplementedException();

    public Task<Result<BookingView>> ChangeAsync(Actor actor, Guid id, BookingDetails details, CancellationToken ct) =>
        throw new NotImplementedException();

    public Task<Result<BookingView>> CancelAsync(Actor actor, Guid id, string? reason, CancellationToken ct) =>
        throw new NotImplementedException();

    public Task<Result<IReadOnlyList<AvailableResource>>> SearchAvailabilityAsync(
        Actor actor, AvailabilityQuery query, CancellationToken ct) =>
        throw new NotImplementedException();

    public Task<Result<BlockCreation>> CreateBlockAsync(Actor actor, Guid resourceId, BlockDetails details, CancellationToken ct) =>
        throw new NotImplementedException();
}
