namespace Aries.Bookings.Services;

/// <summary>A catering item's editable fields (RES-4, api-contract C8.3, C9 <c>CateringItem</c>).</summary>
public sealed record CateringItemDetails(string Name, string Description);
