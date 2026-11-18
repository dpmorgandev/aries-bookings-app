namespace Aries.Bookings.Persistence.Records;

internal sealed class ResourceRecord
{
    public Guid Id { get; set; }

    public string TypeCode { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string NameKey { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public int? Seats { get; set; }

    public string[] Features { get; set; } = [];

    public string? Plate { get; set; }

    public bool IsRetired { get; set; }

    public DateTimeOffset? RetiredAt { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public uint Version { get; set; }
}
