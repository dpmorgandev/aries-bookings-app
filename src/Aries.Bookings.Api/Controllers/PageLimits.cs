namespace Aries.Bookings.Api.Controllers;

/// <summary>API-4: the paging every list route shares (api-contract C9): <c>page</c> from 1, <c>pageSize</c> default 25, at most 100.</summary>
internal static class PageLimits
{
    public const int DefaultPageSize = 25;
    public const int MaxPageSize = 100;

    /// <summary>The last page whose offset, (page - 1) × pageSize, still fits an int.</summary>
    public const int MaxPage = int.MaxValue / MaxPageSize;
}
