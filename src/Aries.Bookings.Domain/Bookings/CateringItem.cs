using Aries.Bookings.Domain.Common;

namespace Aries.Bookings.Domain.Bookings;

/// <summary>
/// RES-4's menu item (data-model C2, C6 <c>catering_items</c>): admins manage it; members order only active ones.
/// Retired, never deleted.
/// </summary>
public sealed class CateringItem
{
    private CateringItem(Guid id, string name, string description, bool isRetired) => throw new NotImplementedException();

    public Guid Id => throw new NotImplementedException();

    public string Name => throw new NotImplementedException();

    public string Description => throw new NotImplementedException();

    public bool IsRetired => throw new NotImplementedException();

    /// <summary>The <c>name_key</c>: the name trimmed and lower-cased (data-model C1).</summary>
    public static string NormaliseName(string name) => throw new NotImplementedException();

    /// <summary>RES-4: a new active item.</summary>
    public static Result<CateringItem> Create(Guid id, string name, string description) => throw new NotImplementedException();

    /// <summary>RES-4: the name and description replaced; id and retirement stay.</summary>
    public Result<CateringItem> Update(string name, string description) => throw new NotImplementedException();

    /// <summary>RES-4: retired, so it can no longer be ordered; a second retirement is a 409 RES-4 conflict.</summary>
    public Result<CateringItem> Retire() => throw new NotImplementedException();

    public static CateringItem Restore(Guid id, string name, string description, bool isRetired) => throw new NotImplementedException();
}
