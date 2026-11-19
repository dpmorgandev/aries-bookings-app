namespace Aries.Bookings.Api.Contracts;

/// <summary>
/// One RES-3 result (api-contract C8.4): a resource free and allowed for the slot. <c>Rules</c> (CON-10) and
/// <c>SmallerAlternative</c> (UTIL-4) fill in with their own nodes.
/// </summary>
public sealed record AvailabilityResultResponse(
    ResourceResponse Resource, IReadOnlyList<RuleTextResponse> Rules, ResourceSummaryResponse? SmallerAlternative);
