namespace Aries.Bookings.Persistence.Records;

/// <summary>A row of <c>catering_items</c> (data-model C6): RES-4's menu item.</summary>
internal sealed class CateringItemRecord
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string NameKey { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public bool IsRetired { get; set; }
}
