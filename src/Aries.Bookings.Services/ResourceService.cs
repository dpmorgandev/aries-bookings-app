using System.Globalization;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Resources;
using Aries.Bookings.Domain.Users;
using Aries.Bookings.Services.Ports;

namespace Aries.Bookings.Services;

public sealed class ResourceService(
    IResourceRepository resources, IUserRepository users, IAuditLog auditLog, IUnitOfWork unitOfWork, TimeProvider clock)
    : IResourceService
{
    private static readonly IReadOnlyDictionary<string, string?> NoFields = new Dictionary<string, string?>();

    /// <summary>Null for the services built without bookings (the read-only and pre-F4 constructors): nothing is affected.</summary>
    private readonly IBookingRepository? bookings;

    /// <summary>The read-only use cases need only the repository; the write use cases need the wider constructor.</summary>
    public ResourceService(IResourceRepository resources)
        : this(resources, null!, null!, null!, TimeProvider.System)
    {
    }

    /// <summary>F4: retirement also lists the resource's future active bookings (RES-2's <c>affectedBookings</c>).</summary>
    public ResourceService(
        IResourceRepository resources, IBookingRepository bookings, IUserRepository users, IAuditLog auditLog, IUnitOfWork unitOfWork, TimeProvider clock)
        : this(resources, users, auditLog, unitOfWork, clock) =>
        this.bookings = bookings;

    public async Task<Result<Page<Resource>>> ListAsync(Actor actor, ResourceQuery query, CancellationToken ct)
    {
        // Members never see retired resources, whatever they ask for (api-contract C8.3).
        var allowed = query with { IncludeRetired = query.IncludeRetired && actor.Role == Role.Admin };
        return Result<Page<Resource>>.Success(await resources.ListAsync(allowed, ct));
    }

    public async Task<Result<Resource>> GetAsync(Actor actor, Guid id, CancellationToken ct)
    {
        var resource = await resources.GetByIdAsync(id, ct);
        return resource is null ? NotFound<Resource>(RuleIds.Res1, id) : Result<Resource>.Success(resource);
    }

    public async Task<Result<Resource>> CreateAsync(Actor actor, string typeCode, ResourceDetails details, CancellationToken ct)
    {
        var now = clock.GetUtcNow();
        if (await users.ForbiddenWriteAsync(actor, ct) is { } forbidden)
        {
            return Result<Resource>.Failure(forbidden);
        }

        var type = await resources.GetTypeAsync(typeCode, ct);
        if (type is null)
        {
            return UnknownType(typeCode);
        }

        if (await resources.FindByNameAsync(typeCode, Resource.NormaliseName(details.Name), ct) is not null)
        {
            return DuplicateName(details.Name);
        }

        var created = Resource.Create(
            Guid.CreateVersion7(now), type, details.Name, details.Location, details.Description, details.Seats, details.Features, details.Plate);
        if (!created.IsSuccess)
        {
            return created;
        }

        resources.Add(created.Value);
        var changes = AuditEntries.Diff(NoFields, Fields(created.Value));
        auditLog.Add(AuditEntries.For(actor, now, Target("resource.created", created.Value), changes));
        return await SaveAsync(created.Value, ct);
    }

    public async Task<Result<Resource>> UpdateAsync(Actor actor, Guid id, ResourceDetails details, CancellationToken ct)
    {
        var now = clock.GetUtcNow();
        if (await users.ForbiddenWriteAsync(actor, ct) is { } forbidden)
        {
            return Result<Resource>.Failure(forbidden);
        }

        var resource = await resources.GetByIdAsync(id, ct);
        if (resource is null)
        {
            return NotFound<Resource>(RuleIds.Res1, id);
        }

        var type = await resources.GetTypeAsync(resource.TypeCode, ct);
        if (type is null)
        {
            return UnknownType(resource.TypeCode);
        }

        if (await resources.FindByNameAsync(resource.TypeCode, Resource.NormaliseName(details.Name), ct) is { } holder && holder.Id != id)
        {
            return DuplicateName(details.Name);
        }

        var updated = resource.Update(type, details.Name, details.Location, details.Description, details.Seats, details.Features, details.Plate);
        if (!updated.IsSuccess)
        {
            return updated;
        }

        resources.Update(updated.Value);
        var changes = AuditEntries.Diff(Fields(resource), Fields(updated.Value));
        auditLog.Add(AuditEntries.For(actor, now, Target("resource.updated", resource), changes));
        return await SaveAsync(updated.Value, ct);
    }

    public async Task<Result<ResourceRetirement>> RetireAsync(Actor actor, Guid id, string reason, CancellationToken ct)
    {
        var now = clock.GetUtcNow();
        if (await users.ForbiddenWriteAsync(actor, ct) is { } forbidden)
        {
            return Result<ResourceRetirement>.Failure(forbidden);
        }

        var resource = await resources.GetByIdAsync(id, ct);
        if (resource is null)
        {
            return NotFound<ResourceRetirement>(RuleIds.Res2, id);
        }

        var retired = resource.Retire(now);
        if (!retired.IsSuccess)
        {
            return Result<ResourceRetirement>.Failure([.. retired.Violations]);
        }

        resources.Update(retired.Value);
        var changes = AuditEntries.Diff(Fields(resource), Fields(retired.Value));
        auditLog.Add(AuditEntries.For(actor, now, Target("resource.retired", resource), changes, reason));
        var saved = await SaveAsync(retired.Value, ct);
        return saved.IsSuccess
            ? Result<ResourceRetirement>.Success(new ResourceRetirement(saved.Value, await AffectedBookingsAsync(saved.Value, now, ct)))
            : Result<ResourceRetirement>.Failure([.. saved.Violations]);
    }

    private async Task<IReadOnlyList<BookingView>> AffectedBookingsAsync(Resource resource, DateTimeOffset now, CancellationToken ct) =>
        bookings is null ? [] : await bookings.ListFutureActiveAsync(resource.Id, now, ct);

    private static AuditTarget Target(string action, Resource resource) => new(action, "Resource", resource.Id, resource.Id);

    private static Dictionary<string, string?> Fields(Resource resource) => new()
    {
        ["name"] = resource.Name,
        ["location"] = resource.Location,
        ["description"] = resource.Description,
        ["seats"] = resource.Seats?.ToString(CultureInfo.InvariantCulture),
        ["features"] = string.Join(',', resource.Features.Order()),
        ["plate"] = resource.Plate,
        ["retired"] = AuditEntries.Text(resource.IsRetired),
        ["retiredAt"] = resource.RetiredAt?.ToString("O", CultureInfo.InvariantCulture),
    };

    private static Result<T> NotFound<T>(string ruleId, Guid id) => Result<T>.Failure(new RuleViolation(
        ruleId,
        ViolationKind.NotFound,
        $"No resource {id} exists. Check the id, or pick the resource from the resources list."));

    private static Result<Resource> UnknownType(string typeCode) => Result<Resource>.Failure(new RuleViolation(
        RuleIds.Res1,
        ViolationKind.BusinessRule,
        $"There is no resource type \"{typeCode}\". Use Room or Car."));

    private static Result<Resource> DuplicateName(string requestName) => Result<Resource>.Failure(new RuleViolation(
        RuleIds.Res1, ViolationKind.Conflict, SignedDetails.NameAlreadyUsed(requestName)));

    /// <summary>The one save: the resource and its audit entry commit together; the unique (type, name) index is the backstop for a race (23505).</summary>
    private async Task<Result<Resource>> SaveAsync(Resource resource, CancellationToken ct)
    {
        try
        {
            await unitOfWork.SaveChangesAsync(ct);
            return Result<Resource>.Success(resource);
        }
        catch (PersistenceConflictException conflict) when (conflict.Reason == ConflictReason.DuplicateName)
        {
            return DuplicateName(resource.Name);
        }
    }
}
