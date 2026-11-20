using Aries.Bookings.Domain.Bookings;

namespace Aries.Bookings.Domain.Tests.Builders;

/// <summary>An active menu item by default (RES-4), rebuilt as Persistence would (no rule runs).</summary>
public sealed class CateringItemBuilder
{
    public static readonly Guid DefaultId = new("0193b2c0-0000-7000-8000-000000000b01");

    private Guid id = DefaultId;
    private string name = "Soup and rolls";
    private string description = "Two soups of the day with bread rolls";
    private bool isRetired;

    public CateringItemBuilder WithName(string value)
    {
        name = value;
        return this;
    }

    public CateringItemBuilder Retired()
    {
        isRetired = true;
        return this;
    }

    public CateringItem Build() => CateringItem.Restore(id, name, description, isRetired);
}
