using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Users;
using Aries.Bookings.Services.Ports;

namespace Aries.Bookings.Services;

/// <summary>The catering-item use cases (RES-4); each write follows architecture C7.</summary>
public sealed class CateringService(
    ICateringItemRepository items,
    IUserRepository users,
    IAuditLog auditLog,
    IUnitOfWork unitOfWork,
    TimeProvider clock) : ICateringService
{
    private static readonly IReadOnlyDictionary<string, string?> NoFields = new Dictionary<string, string?>();

    public async Task<Result<IReadOnlyList<CateringItem>>> ListItemsAsync(Actor actor, CancellationToken ct) =>
        Result<IReadOnlyList<CateringItem>>.Success(await items.ListAsync(includeRetired: actor.Role == Role.Admin, ct));

    public async Task<Result<CateringItem>> CreateItemAsync(Actor actor, CateringItemDetails details, CancellationToken ct)
    {
        var now = clock.GetUtcNow();
        if (await users.ForbiddenWriteAsync(actor, ct) is { } forbidden)
        {
            return Result<CateringItem>.Failure(forbidden);
        }

        var created = CateringItem.Create(Guid.CreateVersion7(now), details.Name, details.Description);
        if (!created.IsSuccess)
        {
            return created;
        }

        items.Add(created.Value);
        auditLog.Add(AuditEntries.For(actor, now, Target("created", created.Value), AuditEntries.Diff(NoFields, Fields(created.Value))));
        return await SaveAsync(created.Value, ct);
    }

    public async Task<Result<CateringItem>> UpdateItemAsync(Actor actor, Guid id, CateringItemDetails details, CancellationToken ct)
    {
        var now = clock.GetUtcNow();
        if (await users.ForbiddenWriteAsync(actor, ct) is { } forbidden)
        {
            return Result<CateringItem>.Failure(forbidden);
        }

        if (await items.GetByIdAsync(id, ct) is not { } item)
        {
            return UnknownItem(id);
        }

        var updated = item.Update(details.Name, details.Description);
        if (!updated.IsSuccess)
        {
            return updated;
        }

        items.Update(updated.Value);
        auditLog.Add(AuditEntries.For(actor, now, Target("updated", item), AuditEntries.Diff(Fields(item), Fields(updated.Value))));
        return await SaveAsync(updated.Value, ct);
    }

    public async Task<Result<CateringItem>> RetireItemAsync(Actor actor, Guid id, string? reason, CancellationToken ct)
    {
        var now = clock.GetUtcNow();
        if (await users.ForbiddenWriteAsync(actor, ct) is { } forbidden)
        {
            return Result<CateringItem>.Failure(forbidden);
        }

        if (await items.GetByIdAsync(id, ct) is not { } item)
        {
            return UnknownItem(id);
        }

        var retired = item.Retire();
        if (!retired.IsSuccess)
        {
            return retired;
        }

        items.Update(retired.Value);
        var changes = AuditEntries.Diff(Fields(item), Fields(retired.Value));
        auditLog.Add(AuditEntries.For(actor, now, Target("retired", item), changes, string.IsNullOrWhiteSpace(reason) ? null : reason));
        return await SaveAsync(retired.Value, ct);
    }

    private static AuditTarget Target(string verb, CateringItem item) => new($"catering_item.{verb}", "CateringItem", item.Id);

    private static Dictionary<string, string?> Fields(CateringItem item) => new()
    {
        ["name"] = item.Name,
        ["description"] = item.Description,
        ["retired"] = AuditEntries.Text(item.IsRetired),
    };

    private static Result<CateringItem> UnknownItem(Guid id) => Result<CateringItem>.Failure(new RuleViolation(
        RuleIds.Res4,
        ViolationKind.NotFound,
        $"No catering item {id} exists. Check the id, or pick the item from the menu."));

    /// <summary>The one save; the unique name index is the backstop for two items with one name (23505).</summary>
    private async Task<Result<CateringItem>> SaveAsync(CateringItem item, CancellationToken ct)
    {
        try
        {
            await unitOfWork.SaveChangesAsync(ct);
            return Result<CateringItem>.Success(item);
        }
        catch (PersistenceConflictException conflict) when (conflict.Reason == ConflictReason.DuplicateName)
        {
            return Result<CateringItem>.Failure(new RuleViolation(
                RuleIds.Res4,
                ViolationKind.Conflict,
                $"A menu item called {item.Name.Trim()} already exists. Choose another name."));
        }
    }
}
