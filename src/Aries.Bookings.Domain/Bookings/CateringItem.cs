using Aries.Bookings.Domain.Common;

namespace Aries.Bookings.Domain.Bookings;

/// <summary>
/// RES-4's menu item (data-model C2, C6 <c>catering_items</c>): admins manage it; members order only active ones.
/// Retired, never deleted.
/// </summary>
public sealed class CateringItem
{
    private CateringItem(Guid id, string name, string description, bool isRetired)
    {
        Id = id;
        Name = name;
        Description = description;
        IsRetired = isRetired;
    }

    public Guid Id { get; }

    public string Name { get; }

    public string Description { get; }

    public bool IsRetired { get; }

    /// <summary>The <c>name_key</c>: the name trimmed and lower-cased (data-model C1).</summary>
    public static string NormaliseName(string name) => name.Trim().ToLowerInvariant();

    /// <summary>RES-4: a new active item.</summary>
    public static Result<CateringItem> Create(Guid id, string name, string description) =>
        Result<CateringItem>.Success(new CateringItem(id, name, description, isRetired: false));

    /// <summary>RES-4: the name and description replaced; id and retirement stay.</summary>
    public Result<CateringItem> Update(string name, string description) =>
        Result<CateringItem>.Success(new CateringItem(Id, name, description, IsRetired));

    /// <summary>RES-4: retired, so it can no longer be ordered; a second retirement is a 409 RES-4 conflict.</summary>
    public Result<CateringItem> Retire() => IsRetired
        ? Result<CateringItem>.Failure(new RuleViolation(
            RuleIds.Res4,
            ViolationKind.Conflict,
            $"{Name} is already retired, so nothing changed."))
        : Result<CateringItem>.Success(new CateringItem(Id, Name, Description, isRetired: true));

    public static CateringItem Restore(Guid id, string name, string description, bool isRetired) =>
        new(id, name, description, isRetired);
}
